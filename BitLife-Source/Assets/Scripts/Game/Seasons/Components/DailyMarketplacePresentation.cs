namespace Game.Seasons.Components
{
	public static class DailyMarketplacePresentation // TypeDefIndex: 8643
	{
		// Methods

		// RVA: 0x49FC4DC Offset: 0x49FC4DC VA: 0x49FC4DC
		public static bool IsSupportedOffer(DailyMarketplaceOfferModel offer) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0A8E4 Offset: 0x4A0A8E4 VA: 0x4A0A8E4
		public static bool TryGetNativeProduct(DailyMarketplaceOfferModel offer, out ListItem product) { throw new System.NotImplementedException(); }


		// RVA: 0x49FBFA0 Offset: 0x49FBFA0 VA: 0x49FBFA0
		public static bool IsPermanentlyOwnedForPresentation(DailyMarketplaceOfferModel offer, Func<IAP_TYPE, bool> nativeOwnership) { throw new System.NotImplementedException(); }


		// RVA: 0x49FC648 Offset: 0x49FC648 VA: 0x49FC648
		public static bool CanPurchaseForPresentation(DailyMarketplaceOfferModel offer, Func<IAP_TYPE, bool> nativeOwnership) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0A944 Offset: 0x4A0A944 VA: 0x4A0A944
		public static bool TryResolveIapType(string bundleId, out IAP_TYPE type) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0AAA4 Offset: 0x4A0AAA4 VA: 0x4A0AAA4
		public static bool TryResolveIapType(string bundleId, Func<IAP_TYPE, string> bundleForType, out IAP_TYPE type) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0AF08 Offset: 0x4A0AF08 VA: 0x4A0AF08
		private static string NormalizeBundle(string bundleId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0AF90 Offset: 0x4A0AF90 VA: 0x4A0AF90
		public static string Title(DailyMarketplaceOfferModel offer, ListItem product) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0B57C Offset: 0x4A0B57C VA: 0x4A0B57C
		public static string CompactTitle(DailyMarketplaceOfferModel offer, ListItem product) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0B580 Offset: 0x4A0B580 VA: 0x4A0B580
		public static string AccessLabel(DailyMarketplaceOfferModel offer) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0B920 Offset: 0x4A0B920 VA: 0x4A0B920
		public static string UnlockLabel(DailyMarketplaceOfferModel offer) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0BC38 Offset: 0x4A0BC38 VA: 0x4A0BC38
		public static string Description(DailyMarketplaceOfferModel offer, ListItem product) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0C308 Offset: 0x4A0C308 VA: 0x4A0C308
		public static Sprite Icon(DailyMarketplaceOfferModel offer, ListItem product) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0C624 Offset: 0x4A0C624 VA: 0x4A0C624
		public static string PurchaseConfirmation(DailyMarketplaceOfferModel offer) { throw new System.NotImplementedException(); }


		// RVA: 0x49FE4E4 Offset: 0x49FE4E4 VA: 0x49FE4E4
		public static string PurchaseSuccess(DailyMarketplaceOfferModel offer) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0B204 Offset: 0x4A0B204 VA: 0x4A0B204
		private static string ProductName(DailyMarketplaceOfferModel offer, ListItem product) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0C764 Offset: 0x4A0C764 VA: 0x4A0C764
		private static string AccessDuration(DailyMarketplaceOfferModel offer) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0BF2C Offset: 0x4A0BF2C VA: 0x4A0BF2C
		public static string Duration(int minutes) { throw new System.NotImplementedException(); }

	}

}
