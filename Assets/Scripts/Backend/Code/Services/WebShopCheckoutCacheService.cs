namespace Backend.Code.Services
{
	public class WebShopCheckoutCacheService // TypeDefIndex: 9685
	{
		// Fields
		private const string CheckoutUrlKey = "checkout_url.cache";
		private Dictionary<string, WebShopCheckoutCacheItemModel> _cache; // 0x10
		private readonly string _pathUrl; // 0x18

		// Methods

		// RVA: 0x4B7AC58 Offset: 0x4B7AC58 VA: 0x4B7AC58
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B7AD68 Offset: 0x4B7AD68 VA: 0x4B7AD68
		private void Load() { throw new System.NotImplementedException(); }

		// RVA: 0x4B7AF08 Offset: 0x4B7AF08 VA: 0x4B7AF08
		public string GetLastCheckoutUrl(string bundleId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B7B210 Offset: 0x4B7B210 VA: 0x4B7B210
		private void Save() { throw new System.NotImplementedException(); }

		// RVA: 0x4B7B3A4 Offset: 0x4B7B3A4 VA: 0x4B7B3A4
		public void SetLastCheckoutUrl(string bundleId, string checkoutUrlData) { throw new System.NotImplementedException(); }
	}

}
