namespace Game.Dynamic.Marketplace
{
	public static class MarketPlaceTypes // TypeDefIndex: 9044
	{
		// Fields
		private const int OriginalHeight = 300;
		private const int DefaultHeight = 90;
		private const int DefaultHeightWithBanner = 235;
		private const string FREE = "FREE";
		private static readonly Logger Log; // 0x0
		public static Nullable<ValueTuple<UIShopType, bool>> OverrideShopType; // 0x28
		private static Dictionary<LIST_ITEM_SELECTION_ACTION, Func<Price>> WebShopPrices; // 0x38

		// Properties
		public static ValueTuple<UIShopType, bool> DefaultShop { get; }

		// Methods

		// RVA: 0x4AA105C Offset: 0x4AA105C VA: 0x4AA105C
		public static ValueTuple<UIShopType, bool> get_DefaultShop() { throw new System.NotImplementedException(); }

		// RVA: 0x4AA10C0 Offset: 0x4AA10C0 VA: 0x4AA10C0
		public static int GetHeight() { throw new System.NotImplementedException(); }

		// RVA: 0x4AA140C Offset: 0x4AA140C VA: 0x4AA140C
		public static UIShopType GetUIShopType(out bool showBanner) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA1218 Offset: 0x4AA1218 VA: 0x4AA1218
		private static UIShopType GetUIShopType(WebShopStatus webShopType, out bool showBanner) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA14E0 Offset: 0x4AA14E0 VA: 0x4AA14E0
		public static void GetWebShopPricesForSale(int iapType, out string markOutPriceString, out string priceString) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA1C1C Offset: 0x4AA1C1C VA: 0x4AA1C1C
		public static string GetWebShopPrice(int action) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA1D18 Offset: 0x4AA1D18 VA: 0x4AA1D18
		private static string GetWebShopDiscountedString(int action, Price data, string fallback) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA2164 Offset: 0x4AA2164 VA: 0x4AA2164
		private static string AddCurrency(string p1, string p2) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA2348 Offset: 0x4AA2348 VA: 0x4AA2348
		private static Price GetWebShopPrice(IAP_TYPE itemType) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA23D0 Offset: 0x4AA23D0 VA: 0x4AA23D0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
