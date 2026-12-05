namespace Backend
{
	public class WebShopController // TypeDefIndex: 9578
	{
		// Fields
		[CompilerGenerated]
		private static Action<TransactionItemModel> OnSetRedeemed; // 0x0
		[CompilerGenerated]
		private static Action OnCatalogData; // 0x8
		[CompilerGenerated]
		private static Action<TransactionItemModel> OnRestoredWebShopPurchase; // 0x10
		private static readonly Logger Log; // 0x18
		private static string _setBundleToStartPurchase; // 0x40
		private static string _currentUserGuid; // 0x48
		private static int _countCheckPurchases; // 0x50
		private static bool _isBanned; // 0x54
		public static WebShopStatus OverrideWebShopType; // 0x58
		private static int _currentCatalogVersion; // 0x5C
		private static List<string> _restoredIapType; // 0x60
		private static bool _isLoading; // 0x68
		private static ProductCatalogWebShop _catalog; // 0x70
		private static GetConfigResponse _serverConfigData; // 0x78
		private static WebShopCheckoutCacheService _checkoutCacheService; // 0x80

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B57D50 Offset: 0x4B57D50 VA: 0x4B57D50
		public static void add_OnSetRedeemed(Action<TransactionItemModel> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B57E60 Offset: 0x4B57E60 VA: 0x4B57E60
		public static void remove_OnSetRedeemed(Action<TransactionItemModel> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B57F70 Offset: 0x4B57F70 VA: 0x4B57F70
		public static void add_OnCatalogData(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B58060 Offset: 0x4B58060 VA: 0x4B58060
		public static void remove_OnCatalogData(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B58150 Offset: 0x4B58150 VA: 0x4B58150
		public static void add_OnRestoredWebShopPurchase(Action<TransactionItemModel> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B58264 Offset: 0x4B58264 VA: 0x4B58264
		public static void remove_OnRestoredWebShopPurchase(Action<TransactionItemModel> value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4A998 Offset: 0x4B4A998 VA: 0x4B4A998
		public static void Init(GetConfigResponse serverConfigData) { throw new System.NotImplementedException(); }


		// RVA: 0x4B58378 Offset: 0x4B58378 VA: 0x4B58378
		private static IEnumerator RetryCatalog() { throw new System.NotImplementedException(); }


		// RVA: 0x4B58400 Offset: 0x4B58400 VA: 0x4B58400
		private static void GetCatalog(Action<ProductCatalogWebShop> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B585B8 Offset: 0x4B585B8 VA: 0x4B585B8
		private static void CheckPurchasePendingAtRestart() { throw new System.NotImplementedException(); }


		// RVA: 0x4B58754 Offset: 0x4B58754 VA: 0x4B58754
		private static void RecoverWebShopPurchases(Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B58A3C Offset: 0x4B58A3C VA: 0x4B58A3C
		private static void SetPurchasePendingAtRestart() { throw new System.NotImplementedException(); }


		// RVA: 0x4B58AAC Offset: 0x4B58AAC VA: 0x4B58AAC
		public static void SetRedeemedProduct(string productId, TransactionItemModel product) { throw new System.NotImplementedException(); }


		// RVA: 0x4B58C64 Offset: 0x4B58C64 VA: 0x4B58C64
		private static void SetRedeemed(TransactionItemModel product) { throw new System.NotImplementedException(); }


		// RVA: 0x4B58DD0 Offset: 0x4B58DD0 VA: 0x4B58DD0
		public static List<string> GetText() { throw new System.NotImplementedException(); }


		// RVA: 0x4B58E94 Offset: 0x4B58E94 VA: 0x4B58E94
		public static void GoToWebShopById(string productId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5932C Offset: 0x4B5932C VA: 0x4B5932C
		private static void CheckPurchasesTryAgain() { throw new System.NotImplementedException(); }


		// RVA: 0x4B591E8 Offset: 0x4B591E8 VA: 0x4B591E8
		private static void ResetCheckPurchases() { throw new System.NotImplementedException(); }


		// RVA: 0x4B594C0 Offset: 0x4B594C0 VA: 0x4B594C0
		public static WebShopStatus GetWebShopType() { throw new System.NotImplementedException(); }


		// RVA: 0x4B59E04 Offset: 0x4B59E04 VA: 0x4B59E04
		private static bool IsUSPlayer() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5A24C Offset: 0x4B5A24C VA: 0x4B5A24C
		private static bool ShouldWebShopGetCatalog() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5A1A4 Offset: 0x4B5A1A4 VA: 0x4B5A1A4
		private static bool RolloutCheck(int rolloutValue) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5A6EC Offset: 0x4B5A6EC VA: 0x4B5A6EC
		public static bool IsWebShopTablet() { throw new System.NotImplementedException(); }


		// RVA: 0x4B59A3C Offset: 0x4B59A3C VA: 0x4B59A3C
		public static bool IsCatalogAvailable() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5A7D8 Offset: 0x4B5A7D8 VA: 0x4B5A7D8
		private static string GetClenBundleVersion(string bundle) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5AB84 Offset: 0x4B5AB84 VA: 0x4B5AB84
		private static ProductItem GetWebShopPriceForBundle(string bundle, bool isWebBundle = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4B5ADB0 Offset: 0x4B5ADB0 VA: 0x4B5ADB0
		private static string GetAliasBundleVersion(string bundle) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5AF00 Offset: 0x4B5AF00 VA: 0x4B5AF00
		public static void StartPurchase(string productId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5B2E4 Offset: 0x4B5B2E4 VA: 0x4B5B2E4
		public static string GetWebShopPrice(MINI_PAYWALL_TYPE paywallType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5B468 Offset: 0x4B5B468 VA: 0x4B5B468
		public static string GetWebShopPrice(DARKLY_ITEM_TYPE itemType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5B54C Offset: 0x4B5B54C VA: 0x4B5B54C
		public static string GetWebShopPrice(EXPANSION_PACK_TYPE exPackType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5B3C8 Offset: 0x4B5B3C8 VA: 0x4B5B3C8
		public static string GetWebShopPrice(ProductItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5B630 Offset: 0x4B5B630 VA: 0x4B5B630
		private static string WebShopCurrencyTranslation(string isoCurrency) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5B870 Offset: 0x4B5B870 VA: 0x4B5B870
		private static string GetReturnPrice(string currency, int amount, bool withCurrency = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4B5B9C0 Offset: 0x4B5B9C0 VA: 0x4B5B9C0
		public static string GetWebShopPrice(IAP_TYPE itemType, string fallback = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B5BB40 Offset: 0x4B5BB40 VA: 0x4B5BB40
		public static Price GetWebShopProductPrice(IAP_TYPE itemType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5BC18 Offset: 0x4B5BC18 VA: 0x4B5BC18
		public static string GetWebShopPrice(Price price, string fallback = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B5BCEC Offset: 0x4B5BCEC VA: 0x4B5BCEC
		public static string GetWebShopPrice(BUNDLE_TYPE bundleType, bool isSecondTier) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5BE6C Offset: 0x4B5BE6C VA: 0x4B5BE6C
		public static void SetBannedState(bool isBanned) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5BEF8 Offset: 0x4B5BEF8 VA: 0x4B5BEF8
		public static bool BannerEnabled() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5C0E0 Offset: 0x4B5C0E0 VA: 0x4B5C0E0
		public static string GetRolloutPercentage() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5C1EC Offset: 0x4B5C1EC VA: 0x4B5C1EC
		public static void ResetWebshopListPurchasedItems() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5C2A4 Offset: 0x4B5C2A4 VA: 0x4B5C2A4
		public static void StartCatalogRefresh(string getUserGuid) { throw new System.NotImplementedException(); }


		// RVA: 0x4B59BC4 Offset: 0x4B59BC4 VA: 0x4B59BC4
		private static bool IsGameReadyForWebShop() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5C438 Offset: 0x4B5C438 VA: 0x4B5C438
		public static bool BannerEnabledForUS() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5C53C Offset: 0x4B5C53C VA: 0x4B5C53C
		public static bool IsIAPEnabled(IAP_TYPE iapType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5C644 Offset: 0x4B5C644 VA: 0x4B5C644
		public static bool IsIAPEnabled(EXPANSION_PACK_TYPE exPackType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5C7A0 Offset: 0x4B5C7A0 VA: 0x4B5C7A0
		public static bool IsWebShopTag(TagItem tag) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5C7B4 Offset: 0x4B5C7B4 VA: 0x4B5C7B4
		public static void OpenShopById(string tagId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5C9AC Offset: 0x4B5C9AC VA: 0x4B5C9AC
		private static void ShowPayWall(string bundleName) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5CB9C Offset: 0x4B5CB9C VA: 0x4B5CB9C
		public static void SetOpenShopById(string tagId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5CC28 Offset: 0x4B5CC28 VA: 0x4B5CC28
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B5CC30 Offset: 0x4B5CC30 VA: 0x4B5CC30
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
