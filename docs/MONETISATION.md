# Monetisation

The design aims to be fair: everything that affects play can be earned in play, and adverts never
interrupt a contract.

| Offer | Where | Rules |
|---|---|---|
| Rewarded advert: double coins | Results screen | Optional. Pays the mission's coin reward again. |
| Rewarded advert: two more arrows | Failure screen, out of arrows | At most once per attempt. |
| Rewarded advert: coins | Armoury | Optional. Pays `Balance.RewardedAdCoins`. |
| Interstitial | Between contracts, after the results have finished animating | Only every `Balance.InterstitialEvery` (4) completed contracts. Never mid-mission, never on failure. Disabled by the ad-free purchase. |
| Uninterrupted Service (non-consumable) | Tailor & Trader | Removes interstitials permanently. Rewarded adverts stay available and optional. |
| The Patron's Wardrobe (non-consumable) | Tailor & Trader | Two outfits and two arrow trails. Purely cosmetic. |
| The Extended Warranty (non-consumable, £4.99) | Timeline, Tailor & Trader | Premium eras of 20 contracts each, starting with Pyramid Schemes. They open once the Medieval boss is beaten. Their bows are sidegrades and their trails are earned in play, so the pack sells more game, not more power. |
| Coin purses (consumable) | Tailor & Trader | Coins can always be earned by playing; purses only save time. |

Product ids and fallback prices are in `Balance.Products`.

## Connecting real SDKs

The game uses two interfaces in `Game/Services/Platform.cs`:

```csharp
public interface IAdsProvider   { bool RewardedReady { get; } bool InterstitialReady { get; }
                                  void ShowRewarded(string placement, Action<bool> done);
                                  void ShowInterstitial(string placement, Action done); }
public interface IStoreProvider { bool Available { get; } string Price(string productId);
                                  void Purchase(string productId, Action<bool> done);
                                  void Restore(Action<string> restored, Action<bool> finished); }
```

The defaults are `SimulatedAds` and `SimulatedStore`. They work in the editor and in development
builds, so every flow can be tested end to end. In release builds they report themselves
unavailable, and the game hides the offers.

To ship:

1. Add Unity IAP (`com.unity.purchasing`) and your advert mediation SDK through the Package
   Manager, and create the products in App Store Connect and Google Play Console with the ids
   above.
2. Write `UnityIapStore : IStoreProvider`:
   - initialise with the products from `Balance.Products`, marking `consumable` as given;
   - in the purchase callback call `done(true)`; the game grants the product and saves;
   - for `Restore`, call `restored(id)` for each owned non-consumable.
3. Write the advert adapter: call `done(true)` only when the SDK reports the reward as earned.
4. Assign both at start-up, for example in a small `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]`:
   `Game.Store.Provider = new UnityIapStore(); Game.Ads.Provider = new MyAds();`
5. Before the first advert, ask for consent where required (UMP / ATT). The game shows no
   adverts until the provider reports itself ready.

Purchases are recorded in the local save. For receipt validation, do it inside your
`IStoreProvider` before calling `done(true)`.
