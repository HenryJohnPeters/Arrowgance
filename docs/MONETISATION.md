# Monetisation

Arrow Dynamics is free to play, with a one-off **Royal Warrant** that turns it into the full game. The
free game is generous enough to fall in love with and short enough that the full game is the obvious
next step. The sell is honest: one payment, no subscription, no fake timers, prices straight from the
store, and Restore purchases on every screen that sells something.

## Free game vs the Royal Warrant

| | Free | Royal Warrant |
|---|---|---|
| Eras and contracts | Medieval Mayhem and Prehistoric Problems in full (40 contracts), plus the first 3 contracts of every later era | All 6 eras, all 120 contracts, bosses and endings |
| Adverts | Interstitial every 4th completed contract; optional rewarded adverts | None. Every "watch to earn" offer pays out instantly |
| Coins | Normal payouts; "double it" with an advert | Every payout doubled automatically |
| The Sovereign (gilded bow, +12% power, steering and focus, +1 arrow) | Shown as a teaser | Yours |
| The Patron's Wardrobe (2 outfits, 2 arrow trails) | Sold separately | Included |
| Welcome purse | — | 5,000 coins, once |
| Royal stipend | Watch adverts for coins | 300 coins to collect every day |
| Out of arrows mid-contract | Watch an advert for two more | Two more, free |

Contracts a free player has already completed are never locked again. Erasing progress keeps every
purchase (and never pays the welcome purse twice).

All of this is enforced in Core (`Profile.IsPremium`, `RequiresPremium`, `CanPlay`, `ClaimStipend`,
`GrantProduct`) and covered by `Tests/EditMode/PremiumTests.cs`. The numbers are constants in
`Core/Data/Balance.cs`; the pitch text is built from them, so it cannot drift from the rules:

| Knob | Default | Effect |
|---|---|---|
| `Balance.FreeEras` | 2 | Eras that are free in full |
| `Balance.TasterContracts` | 3 | Free contracts at the start of every later era |
| `Balance.PremiumCoinMultiplier` | 2 | Coin multiplier with the Royal Warrant |
| `Balance.PremiumWelcomeCoins` | 5,000 | One-time purse |
| `Balance.PremiumDailyStipend` | 300 | Coins per day |
| `Balance.InterstitialEvery` | 4 | Completed contracts between interstitials (free game) |
| `Balance.RewardedAdCoins` | 150 | Armoury "watch for coins" reward |

## The Extended Warranty (premium eras)

Premium eras are a second, separate purchase: **The Extended Warranty** (`arrowdynamics.warranty`,
non-consumable, £4.99). It is not part of the Royal Warrant, which is the six-era launch campaign. The
pack opens premium eras of 20 contracts each, starting with Pyramid Schemes on the Nile. They sit on
their own track on the timeline, open once the Medieval boss is beaten, and chain to one another
rather than to the launch eras. Their bows are sidegrades and their trails are earned in play, so the
pack sells more game, not more power. The Royal Warrant's free-game limits (`FreeEras`,
`TasterContracts`) never apply to premium eras; the pack opens them whole. See
[PREMIUM_ERAS.md](PREMIUM_ERAS.md) for the eras and their contracts.

## Products

Create these in Google Play Console and App Store Connect with exactly these ids. Fallback prices are
only shown while the store has not answered; real, localised prices always come from the store.

| Id | Type | Suggested price | Grants |
|---|---|---|---|
| `arrowdynamics.royalwarrant` | Non-consumable | £4.99 / $4.99 | The full game (table above), including the two items below |
| `arrowdynamics.removeads` | Non-consumable | £2.99 / $2.99 | No interstitials (rewarded adverts become instant) |
| `arrowdynamics.wardrobe` | Non-consumable | £3.99 / $3.99 | The Patron's Wardrobe |
| `arrowdynamics.warranty` | Non-consumable | £4.99 / $4.99 | The Extended Warranty: every premium era (not included in the Royal Warrant) |
| `arrowdynamics.coins.purse` | Consumable | £0.99 / $0.99 | 2,500 coins |
| `arrowdynamics.coins.chest` | Consumable | £3.99 / $3.99 | 12,000 coins |
| `arrowdynamics.coins.hoard` | Consumable | £8.99 / $8.99 | 32,000 coins |

On Google Play, non-consumables and consumables are both "one-time products"; the game consumes the
coin purses and keeps the rest. The "save x%" line on the Warrant screen only appears when the store
reports real prices for the Warrant and everything it includes in one currency.

## Where the offer appears

- **The wall**: a sealed contract (crown badge) on the timeline, "Next contract" on the results screen
  and "Continue" on the main menu all lead to the Warrant screen, headlined with the contract the
  player wanted to play. Buying it there offers to start that contract straight away.
- **Main menu**: a Royal Warrant card (free) or the stipend / seal (owned).
- **Tailor & Trader**: the Warrant as the hero card, "Best value", with what it includes.
- **Armoury**: The Sovereign shown in full colour with a crown; the stipend replaces "watch for coins".
- **The Extended Warranty**: the "Extended Warranty" track on the timeline (an unowned premium era shows
  the offer in place of its contracts), and its own card on Tailor & Trader beneath the Warrant.
- **After an interstitial**: a short toast that the Warrant ends them.

## Adverts

| Advert | Where | Rules |
|---|---|---|
| Rewarded: double coins | Results | Optional. Instant and automatic with the Warrant. |
| Rewarded: two more arrows | Out of arrows | At most once per attempt. Free with the Warrant. |
| Rewarded: coins | Armoury | Optional. Replaced by the stipend with the Warrant. |
| Interstitial | Between contracts, after results | Every 4th completed contract. Never mid-contract or on failure. Never with the Warrant or Uninterrupted Service. |

## The SDKs

`Packages/manifest.json` adds:

- **Unity IAP 5.6.2** (`com.unity.purchasing`, Unity registry). It ships Google Play Billing Library 9.
  Google Play only accepts new apps and updates built with Billing Library 8 or later, so Unity IAP
  4.13 and older can no longer be published; do not downgrade below 5.x.
- **Google Mobile Ads 11.7.0** (`com.google.ads.mobile`, from OpenUPM via the scoped registry) with
  Google's User Messaging Platform for consent. It pulls in `com.unity.external-dependency-manager`.

The adapters live in their own assembly, `Assets/ArrowDynamics/Monetisation`, which only compiles its
code when the packages are present (`versionDefines` set `ARROW_UNITY_IAP` and `ARROW_ADMOB`):

- `UnityIapStore` — the Unity IAP 5 `StoreController` API. Grants on *pending*, then confirms, so a
  crash between the two re-delivers the order next launch. Owned non-consumables are re-delivered at
  every start (reinstalls on Android restore themselves); Restore runs the App Store sync first.
  "Ask to Buy" / pending payments arrive by themselves when they clear.
- `AdMobAds` — rewarded and interstitial adverts with exponential back-off on load failures. Consent
  is gathered with UMP before any request; if consent applies, Settings shows "Ad privacy choices".
- `MonetisationBootstrap` — registers both once the game has booted, never starts the advert SDK
  for players who own the Warrant or Uninterrupted Service, and runs every SDK callback on the main
  thread.

Without the packages the game keeps `SimulatedAds` / `SimulatedStore`, which work in the Editor and
development builds and report themselves unavailable in release builds (offers hide).

## Before release: checklist

1. **AdMob ids.** `Assets/ArrowDynamics/Game/Services/AdConfig.cs` ships with Google's sample ids,
   which only serve test adverts. Create the app (Android and iOS) and one rewarded and one
   interstitial unit per platform in AdMob and paste the ids in. *Arrow Dynamics → Configure
   Project* (and every build) writes the app ids into the plugin's `GoogleMobileAdsSettings`; the
   build log warns if a release build still has sample ids.
2. **Consent messages.** In AdMob → Privacy & messaging, publish a GDPR message (EEA/UK) and a US
   state regulations message. Optionally an IDFA explainer for iOS; the build adds the required
   `NSUserTrackingUsageDescription` text to Info.plist.
3. **Store products.** Create the six products above. Google Play: upload a build with the billing
   library to an internal track first, then add licence testers. App Store: agree the Paid Apps
   agreement, add the products, test with a Sandbox account.
4. **Store listings.** Declare "Contains ads" and "In-app purchases". Google Play Data safety and
   the App Store privacy label must list the advertising ID / device identifiers collected by AdMob.
5. **Receipt validation** (optional, recommended for coin purses): validate `Order.Info.Receipt`
   on your server inside `UnityIapStore.OnPurchasePending` before granting.

## Paid "Royal Edition" (optional)

Some studios also publish a paid, ad-free listing. *Arrow Dynamics → Build → Royal Edition* (or
`-executeMethod ArrowDynamics.EditorTools.Builds.AndroidRoyal` / `IOSRoyal`) builds the same game with
`ARROW_PREMIUM_EDITION`: the Royal Warrant is granted at first launch (welcome purse included), no
advert provider is ever created, and the app id is `com.arrowgance.arrowdynamics.royal`. The AdMob
package is still linked unless you remove it from the manifest for that build. Most games only need
the free build with the in-app Warrant.

## What has and has not been verified

- Verified here: the entitlement rules (`dotnet test tools/Tests`), mission validation, and a type
  check of the game and the adapters (`tools/verify/Game.csproj -p:Sdk=true`) against
  signature stand-ins for the two SDKs in `tools/verify/sdk/SdkStubs.cs`, written from the packages'
  public APIs.
- Not verified: a Unity Editor import with the real packages, a device build, real purchases or
  adverts. Expect to fix small API differences on first import; the stand-ins mark exactly which
  calls the adapters rely on.
