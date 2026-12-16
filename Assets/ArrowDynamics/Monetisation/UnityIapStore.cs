#if ARROW_UNITY_IAP
using System;
using System.Collections.Generic;
using ArrowDynamics.Core;
using ArrowDynamics.Game;
using UnityEngine;
using UnityEngine.Purchasing;

namespace ArrowDynamics.Platform
{
    /// <summary>
    /// Google Play and App Store purchases through Unity IAP 5 (com.unity.purchasing, which ships Play Billing
    /// Library 9). Product ids and types come from Balance.Products: the Royal Warrant, Remove Adverts and the
    /// Patron's Wardrobe are non-consumable; coin purses are consumable.
    ///
    /// A purchase is granted when the store reports it pending, then confirmed. If the app stops in between,
    /// the store hands the order back on the next launch and it is granted then. Owned non-consumables are
    /// re-delivered at every start, so a reinstall on Android restores them without asking.
    /// </summary>
    public sealed class UnityIapStore : IStoreProvider
    {
        private StoreController _store;
        private bool _connected, _productsReady;
        private readonly Dictionary<string, Action<bool>> _waiting = new Dictionary<string, Action<bool>>();
        private Action<string> _restoredOne;
        private Action<bool> _restoreFinished;

        public bool Available => _connected && _productsReady;

        public async void Connect()
        {
            _store = UnityIAPServices.StoreController();
            _store.OnStoreDisconnected += failure => { _connected = false; Debug.LogWarning("[IAP] Store disconnected: " + failure); Main(Changed); };
            _store.OnProductsFetched += products => { _productsReady = true; _store.FetchPurchases(); Main(Changed); };
            _store.OnProductsFetchFailed += failure => Debug.LogWarning("[IAP] Products could not be fetched: " + failure);
            _store.OnPurchasesFetched += OnPurchasesFetched;
            _store.OnPurchasesFetchFailed += failure => { Debug.LogWarning("[IAP] Purchases could not be fetched: " + failure); FinishRestore(false); };
            _store.OnPurchasePending += OnPurchasePending;
            _store.OnPurchaseConfirmed += OnPurchaseConfirmed;
            _store.OnPurchaseFailed += OnPurchaseFailed;
            _store.OnPurchaseDeferred += OnPurchaseDeferred;

            try { await _store.Connect(); }
            catch (Exception e) { Debug.LogWarning("[IAP] Store connection failed: " + e.Message); return; }
            _connected = true;

            var definitions = new List<ProductDefinition>();
            foreach (var p in Balance.Products) definitions.Add(new ProductDefinition(p.id, p.consumable ? ProductType.Consumable : ProductType.NonConsumable));
            _store.FetchProducts(definitions);
        }

        private void OnPurchasesFetched(Orders orders)
        {
            var owned = new List<string>();
            // Confirmed non-consumables are what the player owns. (Consumed coin purses never come back here.)
            foreach (var order in orders.ConfirmedOrders)
                foreach (string id in ProductIds(order)) if (!IsConsumable(id)) owned.Add(id);
            // Pending orders were paid for but never granted (the app stopped mid-purchase): grant, then confirm.
            var unfinished = new List<string>();
            foreach (var order in orders.PendingOrders) { unfinished.AddRange(ProductIds(order)); _store.ConfirmPurchase(order); }
            Main(() =>
            {
                foreach (string id in owned) { Game.Game.Store.Deliver(id); _restoredOne?.Invoke(id); }
                foreach (string id in unfinished) Game.Game.Store.Deliver(id);
                FinishRestore(true);
            });
        }

        private void OnPurchasePending(PendingOrder order)
        {
            List<string> ids = ProductIds(order);
            Main(() =>
            {
                foreach (string id in ids)
                {
                    // Started from the game: StoreService grants it in the callback.
                    if (_waiting.TryGetValue(id, out Action<bool> done)) { _waiting.Remove(id); done?.Invoke(true); }
                    // Otherwise: Ask to Buy approved, a pending payment cleared, or a promoted purchase.
                    else Game.Game.Store.Deliver(id);
                }
            });
            _store.ConfirmPurchase(order);
        }

        private void OnPurchaseConfirmed(Order order)
        {
            if (order is FailedOrder failed) OnPurchaseFailed(failed);
            // Nothing else to do: everything was granted when the order was pending.
        }

        private void OnPurchaseFailed(FailedOrder order)
        {
            List<string> ids = ProductIds(order);
            Debug.Log("[IAP] Purchase not completed: " + order.FailureReason + " " + order.Details);
            Main(() =>
            {
                foreach (string id in ids)
                    if (_waiting.TryGetValue(id, out Action<bool> done)) { _waiting.Remove(id); done?.Invoke(false); }
            });
        }

        private void OnPurchaseDeferred(DeferredOrder order)
        {
            List<string> ids = ProductIds(order);
            Main(() =>
            {
                foreach (string id in ids)
                    if (_waiting.TryGetValue(id, out Action<bool> done))
                    {
                        _waiting.Remove(id);
                        UiKit.Toast("Waiting for the payment to be approved. It will arrive by itself.", "icon_info", 3.5f);
                        done?.Invoke(false);
                    }
            });
        }

        public string Price(string productId)
        {
            var p = Find(productId);
            return p != null ? p.metadata.localizedPriceString : null;
        }

        public bool TryGetPrice(string productId, out decimal amount, out string isoCurrency)
        {
            var p = Find(productId);
            amount = p != null ? p.metadata.localizedPrice : 0m;
            isoCurrency = p != null ? p.metadata.isoCurrencyCode : null;
            return p != null && amount > 0m && !string.IsNullOrEmpty(isoCurrency);
        }

        public void Purchase(string productId, Action<bool> done)
        {
            var p = Find(productId);
            if (!Available || p == null || _waiting.ContainsKey(productId)) { done?.Invoke(false); return; }
            _waiting[productId] = done;
            _store.PurchaseProduct(p);
        }

        public void Restore(Action<string> restored, Action<bool> finished)
        {
            if (!Available) { finished?.Invoke(false); return; }
            if (_restoreFinished != null) return;
            _restoredOne = restored;
            _restoreFinished = finished ?? (_ => { });
            // App Store: StoreKit syncs first. Google Play has nothing to sync; owned items come from FetchPurchases.
            _store.RestoreTransactions((ok, error) =>
            {
                if (!ok && !string.IsNullOrEmpty(error)) Debug.Log("[IAP] Restore: " + error);
                _store.FetchPurchases();
            });
        }

        private void FinishRestore(bool ok)
        {
            if (_restoreFinished == null) return;
            Action<bool> done = _restoreFinished;
            _restoreFinished = null; _restoredOne = null;
            Main(() => done(ok));
        }

        private UnityEngine.Purchasing.Product Find(string productId) => _store != null && _productsReady ? _store.GetProductById(productId) : null;

        private static bool IsConsumable(string productId) => Balance.Product(productId)?.consumable ?? false;

        private static List<string> ProductIds(Order order)
        {
            var ids = new List<string>();
            if (order?.CartOrdered == null) return ids;
            foreach (CartItem item in order.CartOrdered.Items())
                if (item?.Product?.definition != null && Balance.Product(item.Product.definition.id) != null) ids.Add(item.Product.definition.id);
            return ids;
        }

        private static void Changed() => Game.Game.Store.NotifyChanged();
        private static void Main(Action a) => MonetisationBootstrap.Main(a);
    }
}
#endif
