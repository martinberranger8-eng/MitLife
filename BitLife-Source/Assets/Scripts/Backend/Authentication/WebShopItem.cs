namespace Backend.Authentication
{
	public class WebShopItem // TypeDefIndex: 9742
	{
		// Fields
		public string ShopUrl; // 0x10
		public string ShopUrlAndroid; // 0x18
		public int RolloutUSiOS; // 0x20
		public int RolloutOthers; // 0x24
		public int RolloutUSAndroid; // 0x28
		public List<string> AllowedRegions; // 0x30
		public Dictionary<string, string> AliasOverride; // 0x38
		public List<string> DisableIAPAndroid; // 0x40
		public List<string> DisableIAPiOS; // 0x48
		public string MinVersion; // 0x50
		public string MaxVersion; // 0x58
		public string MaxVersionAndroid; // 0x60
		public bool BannerEnabledUS; // 0x68
		public List<WebShopSettingsItem> WebShopUsSettings; // 0x70
		public Dictionary<string, string> BundleOverride; // 0x78
		public string OfferApiVersion; // 0x80

		// Methods

		// RVA: 0x4B84164 Offset: 0x4B84164 VA: 0x4B84164
		public WebShopSettingsItem GetWebShopSettings(bool isUS) { throw new System.NotImplementedException(); }


		// RVA: 0x4B84274 Offset: 0x4B84274 VA: 0x4B84274
		public bool IsValidGameVersion(string version) { throw new System.NotImplementedException(); }


		// RVA: 0x4B84398 Offset: 0x4B84398 VA: 0x4B84398
		public bool IsIAPDisabledForWebshop(IAP_TYPE iapType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B844AC Offset: 0x4B844AC VA: 0x4B844AC
		public bool IsIAPDisabledForWebshop(string bundle) { throw new System.NotImplementedException(); }


		// RVA: 0x4B8454C Offset: 0x4B8454C VA: 0x4B8454C
		public string GetWebShopUrl() { throw new System.NotImplementedException(); }


		// RVA: 0x4B84584 Offset: 0x4B84584 VA: 0x4B84584
		public string GetCatalogVersion() { throw new System.NotImplementedException(); }


		// RVA: 0x4B845E0 Offset: 0x4B845E0 VA: 0x4B845E0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
