namespace BitLife.UI.Containers
{
	public class UIDarklyMarketPlace : UIDarkly // TypeDefIndex: 7163
	{
		// Fields
		[SerializeField]
		protected CandyImage roundedBackground; // 0x60
		[SerializeField]
		protected GameObject newPaymentFlow; // 0x68
		[SerializeField]
		protected GameObject newPlaymentFlow_US; // 0x70
		[SerializeField]
		protected GameObject newPaymentFlow_Others; // 0x78
		[SerializeField]
		protected CandyButton buyWithBitLifeButton_iOS_US; // 0x80
		[SerializeField]
		protected CandyButton buyWithAppleButton_iOS_US; // 0x88
		[SerializeField]
		protected CandyText labelPriceApple_iOS_US; // 0x90
		[SerializeField]
		protected CandyText labelPriceBitLife_iOS_US; // 0x98
		[SerializeField]
		protected CandyButton buyWithBitLifeButton; // 0xA0
		[SerializeField]
		protected CandyButton buyWithAppleButton; // 0xA8
		[SerializeField]
		protected CandyText labelPriceApple; // 0xB0
		[SerializeField]
		protected UIMarketPlacePurchase purchaseFlowWebShopSolo; // 0xB8
		[CompilerGenerated]
		private bool <IsUSWebShop>k__BackingField; // 0xC0
		[CompilerGenerated]
		private bool <IsWebShopSolo>k__BackingField; // 0xC1
		[CompilerGenerated]
		private WebShopStatus <ShopStatus>k__BackingField; // 0xC4
		protected bool isInitialDarkly; // 0xC8
		protected Scenario followUpScenario; // 0xD0
		protected Scenario followUpChainedScenario; // 0xD8

		// Properties
		protected bool IsUSWebShop { get; set; }
		protected UIShopType ShopType { get; }
		protected bool IsWebShopSolo { get; set; }
		protected WebShopStatus ShopStatus { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x48120AC Offset: 0x48120AC VA: 0x48120AC
		protected bool get_IsUSWebShop() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x48120B4 Offset: 0x48120B4 VA: 0x48120B4
		private void set_IsUSWebShop(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x48120BC Offset: 0x48120BC VA: 0x48120BC
		protected UIShopType get_ShopType() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4812180 Offset: 0x4812180 VA: 0x4812180
		protected bool get_IsWebShopSolo() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4812188 Offset: 0x4812188 VA: 0x4812188
		private void set_IsWebShopSolo(bool value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4812190 Offset: 0x4812190 VA: 0x4812190
		protected WebShopStatus get_ShopStatus() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4812198 Offset: 0x4812198 VA: 0x4812198
		private void set_ShopStatus(WebShopStatus value) { throw new System.NotImplementedException(); }

		// RVA: 0x48121A0 Offset: 0x48121A0 VA: 0x48121A0 Slot: 22
		protected virtual bool SetupPurchaseFlow(Func<bool> enabled, Func<string> platformPrice, Func<string> webShopPrice) { throw new System.NotImplementedException(); }

		// RVA: 0x48128AC Offset: 0x48128AC VA: 0x48128AC
		protected static void SetUapLabel(CandyButton button, string label) { throw new System.NotImplementedException(); }

		// RVA: 0x4812828 Offset: 0x4812828 VA: 0x4812828
		protected static string BuildBuyUapLabel(string action, string price) { throw new System.NotImplementedException(); }

		// RVA: 0x48129C0 Offset: 0x48129C0 VA: 0x48129C0 Slot: 23
		protected virtual void ShowPaymentFlow(bool original, bool webShopSolo) { throw new System.NotImplementedException(); }

		// RVA: 0x4812AA4 Offset: 0x4812AA4 VA: 0x4812AA4 Slot: 24
		protected virtual void ExitPaywall() { throw new System.NotImplementedException(); }

		// RVA: 0x4812B0C Offset: 0x4812B0C VA: 0x4812B0C Slot: 25
		protected virtual void BuyWithBitLifeButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4812B10 Offset: 0x4812B10 VA: 0x4812B10 Slot: 26
		protected virtual void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4812B14 Offset: 0x4812B14 VA: 0x4812B14 Slot: 27
		public virtual void LaunchFollowUpScenario() { throw new System.NotImplementedException(); }

		// RVA: 0x4812BEC Offset: 0x4812BEC VA: 0x4812BEC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
