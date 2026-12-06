namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallGenericIAP : UIDarklyMarketPlace // TypeDefIndex: 7185
	{
		// Fields
		public const string PAYWALL_NAME = "GenericContentPaywall";
		private static readonly Vector2 VISUAL_SIZE; // 0x0
		private static readonly Color DEFAULT_BLUE; // 0x8
		[SerializeField]
		private RectTransform stack; // 0xE0
		[SerializeField]
		private CandyImage backgroundImage; // 0xE8
		[SerializeField]
		private CandyButton buyButton; // 0xF0
		[SerializeField]
		private CandyImage buyButtonEmoji; // 0xF8
		[SerializeField]
		private HorizontalLayoutGroup buyButtonTitleGroup; // 0x100
		[SerializeField]
		private CandyButton restorePurchaseButton; // 0x108
		[SerializeField]
		private AccessibleCandyButton uapButton; // 0x110
		[SerializeField]
		private CandyText priceTag; // 0x118
		[SerializeField]
		private RectTransform parentPrefab; // 0x120
		[SerializeField]
		private RectTransform visualPlaceholderRect; // 0x128
		[SerializeField]
		private GameObject placeholderFallback; // 0x130
		private int darklyType; // 0x138
		private int iapOrigin; // 0x13C
		private string price; // 0x140
		private IAP_TYPE iapType; // 0x148
		private IGenericPaywall _genericPaywall; // 0x150
		private string _paywallName; // 0x158

		// Methods

		// RVA: 0x482CEBC Offset: 0x482CEBC VA: 0x482CEBC
		public void ReSetup() { throw new System.NotImplementedException(); }


		// RVA: 0x482CED8 Offset: 0x482CED8 VA: 0x482CED8
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, Scenario followUpScenario, Scenario followUpChainedScenario, IAP_TYPE iapType) { throw new System.NotImplementedException(); }


		// RVA: 0x482D578 Offset: 0x482D578 VA: 0x482D578
		private string GetUapTitle(IAP_TYPE type) { throw new System.NotImplementedException(); }


		// RVA: 0x482D374 Offset: 0x482D374 VA: 0x482D374
		private void SetupVisual() { throw new System.NotImplementedException(); }


		// RVA: 0x482D6EC Offset: 0x482D6EC VA: 0x482D6EC
		private void RestoreButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x482D784 Offset: 0x482D784 VA: 0x482D784 Slot: 26
		protected override void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482D9D8 Offset: 0x482D9D8 VA: 0x482D9D8 Slot: 25
		protected override void BuyWithBitLifeButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482DBC0 Offset: 0x482DBC0 VA: 0x482DBC0 Slot: 21
		public override void RebuildUI() { throw new System.NotImplementedException(); }

		// RVA: 0x482DC8C Offset: 0x482DC8C VA: 0x482DC8C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x482DCEC Offset: 0x482DCEC VA: 0x482DCEC
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
