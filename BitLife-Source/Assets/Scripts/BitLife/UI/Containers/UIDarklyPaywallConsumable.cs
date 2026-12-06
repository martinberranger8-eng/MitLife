namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallConsumable : UIDarklyMarketPlace // TypeDefIndex: 7177
	{
		// Fields
		private const string UAP_TITLE_STREAKS = "Streak Saver";
		private const string UAP_TITLE_BATTLE_PASS = "Seasonal Battle Pass";
		private const string BG_STREAKS = "a16_darkSeasonsStreakBg";
		[SerializeField]
		private RectTransform stack; // 0xE0
		[SerializeField]
		private CandyImage backgroundImage; // 0xE8
		[SerializeField]
		private RectTransform contentParent; // 0xF0
		[SerializeField]
		private RectTransform spacer5; // 0xF8
		[SerializeField]
		private CandyButton buyButton; // 0x100
		[SerializeField]
		private CandyImage buyButtonEmoji; // 0x108
		[SerializeField]
		private HorizontalLayoutGroup buyButtonTitleGroup; // 0x110
		[SerializeField]
		private CandyButton restorePurchaseButton; // 0x118
		[SerializeField]
		private AccessibleCandyButton uapButton; // 0x120
		[SerializeField]
		private CandyText priceTag; // 0x128
		private int darklyType; // 0x130
		private int IAP_Origin; // 0x134
		private string price; // 0x138
		private IAP_TYPE _iapType; // 0x140

		// Methods

		// RVA: 0x48248F8 Offset: 0x48248F8 VA: 0x48248F8
		public void ReSetup() { throw new System.NotImplementedException(); }


		// RVA: 0x4824914 Offset: 0x4824914 VA: 0x4824914
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, Scenario followUpScenario, Scenario followUpChainedScenario, IAP_TYPE iapType) { throw new System.NotImplementedException(); }


		// RVA: 0x4824EE8 Offset: 0x4824EE8 VA: 0x4824EE8
		private void RestoreButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x4824F80 Offset: 0x4824F80 VA: 0x4824F80 Slot: 26
		protected override void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x48250EC Offset: 0x48250EC VA: 0x48250EC Slot: 25
		protected override void BuyWithBitLifeButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4825220 Offset: 0x4825220 VA: 0x4825220
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
