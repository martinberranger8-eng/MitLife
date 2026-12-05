namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallCombo : UIDarklyMarketPlace // TypeDefIndex: 7172
	{
		// Fields
		private readonly Vector2 LOGO_SIZE_BITIZENSHIP; // 0xE0
		private readonly Vector2 BUY_BUTTON_SIZE_BITIZENSHIP; // 0xE8
		private readonly Vector2 EMOJI_SIZE_LARGE; // 0xF0
		private readonly Vector2 EMOJI_SIZE_SMALL; // 0xF8
		private const float GAP_SIZE_LARGE = 45;
		private const float GAP_SIZE_SMALL = 33;
		private const float ITEM_HEIGHT_LARGE = 160;
		private const float ITEM_HEIGHT_SMALL = 91;
		private const float STACK_HEIGHT_LARGE = 1846;
		private const float CONTENT_POS_BITIZEN_ONLY = -350;
		private const float CONTENT_POS_GODMODE_ONLY = -366;
		private const float LOGO_POS_BITIZEN_ONLY = -186;
		private const float LOGO_POS_GODMODE_ONLY = -196;
		[SerializeField]
		private RectTransform stack; // 0x100
		[SerializeField]
		private RectTransform entryTemplate; // 0x108
		[SerializeField]
		private CandyImage entryTemplateBackground; // 0x110
		[SerializeField]
		private CandyText entryTemplateText; // 0x118
		[SerializeField]
		private CandyImage entryTemplateEmoji; // 0x120
		[SerializeField]
		private RectTransform entryTitleContainer; // 0x128
		[SerializeField]
		private Color itemBgColor; // 0x130
		[SerializeField]
		private RectTransform contentParent; // 0x140
		[SerializeField]
		private GameObject lineBreak; // 0x148
		[SerializeField]
		private GameObject lineBreakSpacer; // 0x150
		[SerializeField]
		private RectTransform spacer5; // 0x158
		[SerializeField]
		private CandyButton buyButton; // 0x160
		[SerializeField]
		private CandyImage buyButtonEmoji; // 0x168
		[SerializeField]
		private HorizontalLayoutGroup buyButtonTitleGroup; // 0x170
		[SerializeField]
		private CandyButton restorePurchaseButton; // 0x178
		[SerializeField]
		private UIAreaToggle singlePurchaseToggle; // 0x180
		[SerializeField]
		private UIAreaToggle comboPurchaseToggle; // 0x188
		[SerializeField]
		private UIToggleSetManager toggleSetManager; // 0x190
		[SerializeField]
		private GameObject bestValueBadge; // 0x198
		[SerializeField]
		private CandyText bitizenshipClarifier; // 0x1A0
		[SerializeField]
		private CandyText bundleClarifier; // 0x1A8
		private const string RewardedVideoClarifier = "You can still watch videos for rewards";
		private CandyText adRemovalBenefit; // 0x1B0
		private bool wordingLayoutReady; // 0x1B8
		private bool isComboOffer; // 0x1B9
		private float originalStackHeight; // 0x1BC
		private float originalSingleHeight; // 0x1C0
		private float originalComboHeight; // 0x1C4
		private string singlePurchaseLabel; // 0x1C8
		private string comboPurchaseLabel; // 0x1D0
		private int darklyType; // 0x1D8
		private int IAP_Origin; // 0x1DC
		private bool isBitizenIAP; // 0x1E0
		private string priceBitizen; // 0x1E8
		private string priceGodMode; // 0x1F0
		private string priceCombo; // 0x1F8

		// Methods

		// RVA: 0x481E1A0 Offset: 0x481E1A0 VA: 0x481E1A0
		public void ReSetup() { throw new System.NotImplementedException(); }

		// RVA: 0x481F8B4 Offset: 0x481F8B4 VA: 0x481F8B4
		private void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x481F9E4 Offset: 0x481F9E4 VA: 0x481F9E4
		public void UAP_FeaturedToggleCallbackOnSelection() { throw new System.NotImplementedException(); }

		// RVA: 0x481FAEC Offset: 0x481FAEC VA: 0x481FAEC
		public void UAP_ComboToggleCallbackOnSelection() { throw new System.NotImplementedException(); }

		// RVA: 0x481E1B4 Offset: 0x481E1B4 VA: 0x481E1B4
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, Scenario scenario) { throw new System.NotImplementedException(); }

		// RVA: 0x481FBE8 Offset: 0x481FBE8 VA: 0x481FBE8
		private void RestoreAdWordingLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x48220E0 Offset: 0x48220E0 VA: 0x48220E0
		private void ApplyAdWording() { throw new System.NotImplementedException(); }

		// RVA: 0x4821D18 Offset: 0x4821D18 VA: 0x4821D18
		private string AddCurrency(string p1, string p2) { throw new System.NotImplementedException(); }

		// RVA: 0x4821EFC Offset: 0x4821EFC VA: 0x4821EFC
		private string SubtractCurrency(string p1, string p2) { throw new System.NotImplementedException(); }

		// RVA: 0x481FD10 Offset: 0x481FD10 VA: 0x481FD10
		private Dictionary<string, List<string>> GetPaywallBulletDictionary(bool forceSingleLayoutOnBitizenPaywall, bool forceSingleLayoutOnGodModePaywall) { throw new System.NotImplementedException(); }

		// RVA: 0x48225B8 Offset: 0x48225B8 VA: 0x48225B8
		private void RestoreButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4822650 Offset: 0x4822650 VA: 0x4822650 Slot: 26
		protected override void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x48228AC Offset: 0x48228AC VA: 0x48228AC Slot: 24
		protected override void ExitPaywall() { throw new System.NotImplementedException(); }

		// RVA: 0x4822A1C Offset: 0x4822A1C VA: 0x4822A1C Slot: 25
		protected override void BuyWithBitLifeButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4822C20 Offset: 0x4822C20 VA: 0x4822C20
		private void CheckToggleSelection() { throw new System.NotImplementedException(); }

		// RVA: 0x4822F7C Offset: 0x4822F7C VA: 0x4822F7C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
