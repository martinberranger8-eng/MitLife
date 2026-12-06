namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallItem : UIDarklyMarketPlace // TypeDefIndex: 7188
	{
		// Fields
		private readonly Vector2 EMOJI_SIZE_SMALL; // 0xE0
		private const float GAP_SIZE_PIGGY_BANK = 0;
		private const float ENTRY_TOTAL_MARGIN_VERTICAL = 60;
		private const float TOP_SPACE_PIGGY_BANK = 895;
		private const float BOTTOM_FEATURE_PIGGY_BANK = -73;
		private const string COLOR_WHITE = "FFFFFF";
		private const string COLOR_YELLOW_GOLD = "F0BD5E";
		private const string COLOR_DARK_MAGENTA = "592248";
		private const string BG_PIGGY = "a16_darkItemPiggyBankBg";
		private const string LOGO_PIGGY = "a16_darkItemPiggyBankLogo";
		private const string UAP_TITLE_PIGGY = "Piggy Bank Item";
		private const string BULLET_NAME_PIGGY = "";
		[SerializeField]
		private RectTransform stack; // 0xE8
		[SerializeField]
		private CandyImage backgroundBorder; // 0xF0
		[SerializeField]
		private CandyImage backgroundColor; // 0xF8
		[SerializeField]
		private CandyImage backgroundImage; // 0x100
		[SerializeField]
		private CandyImage logoImage; // 0x108
		[SerializeField]
		private RectTransform entryTemplate; // 0x110
		[SerializeField]
		private CandyImage entryTemplateBackground; // 0x118
		[SerializeField]
		private CandyText entryTemplateText; // 0x120
		[SerializeField]
		private CandyImage entryTemplateEmoji; // 0x128
		[SerializeField]
		private RectTransform entryTitleContainer; // 0x130
		[SerializeField]
		private Color itemBgColor; // 0x138
		[SerializeField]
		private RectTransform contentParent; // 0x148
		[SerializeField]
		private CandyImage bottomAccentFeature; // 0x150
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
		private int darklyType; // 0x188
		private int IAP_Origin; // 0x18C
		private string price; // 0x190
		private int itemType; // 0x198

		// Methods

		// RVA: 0x482E36C Offset: 0x482E36C VA: 0x482E36C
		public void ReSetup() { throw new System.NotImplementedException(); }

		// RVA: 0x482E388 Offset: 0x482E388 VA: 0x482E388
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, Scenario followUpScenario, Scenario followUpChainedScenario, int itemType = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x482F668 Offset: 0x482F668 VA: 0x482F668
		private Dictionary<string, List<string>> PiggyBankBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x482F864 Offset: 0x482F864 VA: 0x482F864
		private void RestoreButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482F8FC Offset: 0x482F8FC VA: 0x482F8FC Slot: 26
		protected override void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482FA98 Offset: 0x482FA98 VA: 0x482FA98 Slot: 25
		protected override void BuyWithBitLifeButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482FBCC Offset: 0x482FBCC VA: 0x482FBCC Slot: 21
		public override void RebuildUI() { throw new System.NotImplementedException(); }

		// RVA: 0x482FC84 Offset: 0x482FC84 VA: 0x482FC84
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
