namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallComboCareer : UIDarklyMarketPlace // TypeDefIndex: 7175
	{
		// Fields
		[SerializeField]
		private RectTransform stack; // 0xE0
		[SerializeField]
		private GameObject lineBreak; // 0xE8
		[SerializeField]
		private GameObject lineBreakSpacer; // 0xF0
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
		private UIAreaToggle_Career singlePurchaseToggle; // 0x120
		[SerializeField]
		private UIAreaToggle_Career comboPurchaseToggle; // 0x128
		[SerializeField]
		private UIToggleSetManager_Career toggleSetManagerCareer; // 0x130
		[SerializeField]
		private GameObject bestValueBadge; // 0x138
		private int darklyType; // 0x140
		private int IAP_Origin; // 0x144
		private bool userIsBoss; // 0x148

		// Methods

		// RVA: 0x4823100 Offset: 0x4823100 VA: 0x4823100
		public void ReSetup() { throw new System.NotImplementedException(); }

		// RVA: 0x4823118 Offset: 0x4823118 VA: 0x4823118
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, Scenario followUpScenario, Scenario followUpChainedScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x4823A88 Offset: 0x4823A88 VA: 0x4823A88
		private string AddCurrency(string p1, string p2) { throw new System.NotImplementedException(); }

		// RVA: 0x4823C74 Offset: 0x4823C74 VA: 0x4823C74
		private void RestoreButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4823D0C Offset: 0x4823D0C VA: 0x4823D0C
		private void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x4823DC4 Offset: 0x4823DC4 VA: 0x4823DC4 Slot: 26
		protected override void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4824150 Offset: 0x4824150 VA: 0x4824150 Slot: 25
		protected override void BuyWithBitLifeButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4824370 Offset: 0x4824370 VA: 0x4824370
		private void CheckToggleSelection() { throw new System.NotImplementedException(); }

		// RVA: 0x4824770 Offset: 0x4824770 VA: 0x4824770
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
