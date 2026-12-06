namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallExpansionPack : UIDarklyMarketPlace // TypeDefIndex: 7180
	{
		// Fields
		private readonly Vector2 EMOJI_SIZE_LARGE; // 0xE0
		private readonly Vector2 EMOJI_SIZE_SMALL; // 0xE8
		public const float GAP_SIZE_LARGE = 45;
		public const float GAP_SIZE_SMALL = 33;
		private const float ITEM_HEIGHT_LARGE = 160;
		private const float ITEM_HEIGHT_SMALL = 91;
		private const float STACK_HEIGHT_LARGE = 1846;
		public const float ENTRY_TOTAL_MARGIN_VERTICAL = 60;
		private const float CONTENT_POSY_BLACKMARKET = -520;
		public const float ENTRY_TEMPLATE_TEXT_MAX_SIZE = 750;
		private const string COLOR_WHITE = "FFFFFF";
		private const string COLOR_GREEN = "2C9B42";
		private const string COLOR_DARK_GREEN = "19221D";
		private const string COLOR_YELLOW = "FFEE00";
		private const string COLOR_YELLOW_ORANGE = "FFC73A";
		private const string COLOR_SKY_BLUE = "3EBCFF";
		private const string COLOR_DARK_GRAY_BLUE = "1D495E";
		private const string COLOR_ORANGE = "CB5D2B";
		private const string COLOR_DARK_ORANGE = "45342B";
		private const string COLOR_BORDER_RED = "97100E";
		private const string COLOR_ENTRY_RED = "650000";
		private const string COLOR_DARK_RED = "2F0A09";
		private const string COLOR_MUTED_PURPLE = "2E1E2C";
		private const string COLOR_BLACK = "000000";
		private const string COLOR_MUTED_GOLD = "F4CA20";
		private const string COLOR_LIME_YELLOW = "F7EB53";
		private const string COLOR_LIME = "D5FF00";
		private const string COLOR_MIDNIGHT_LIME = "030A00";
		private const string BG_INVESTOR = "a16_darkExpansionPackInvestorBg";
		private const string LOGO_INVESTOR = "a16_darkExpansionPackInvestorLogo";
		private const string UAP_TITLE_INVESTOR = "Investor Expansion Pack";
		private const string BULLET_NAME_INVESTOR = "chart-bar";
		private const string BG_LANDLORD = "a16_darkExpansionPackLandLordBg";
		private const string LOGO_LANDLORD = "a16_darkExpansionPackLandLordLogo0";
		private const string UAP_TITLE_LANDLORD = "LandLord Expansion Pack";
		private const string BULLET_NAME_LANDLORD = "house";
		private const string BG_BLACKMARKET = "a16_darkExpansionPackBlackMarketBg";
		private const string LOGO_BLACKMARKET = "a16_darkExpansionPackBlackMarketLogo";
		private const string UAP_TITLE_BLACKMARKET = "Black Market Expansion Pack";
		private const string BULLET_NAME_BLACKMARKET = "BlackMarket-dot1";
		private const string BG_CULT = "a16_darkExpansionPackCultBg";
		private const string LOGO_CULT = "a16_darkExpansionPackCultLogo";
		private const string UAP_TITLE_CULT = "Cult Expansion Pack";
		private const string BULLET_NAME_CULT = "a16_darkBullet";
		private const string BG_SECRET_AGENT = "a16_darkExpansionPackSecretAgentBg";
		private const string LOGO_SECRET_AGENT = "a16_darkExpansionPackSecretAgentLogo";
		private const string UAP_TITLE_SECRET_AGENT = "Secret Agent Expansion Pack";
		private const string BULLET_NAME_SECRET_AGENT = "a16_darkExpansionPackSecretAgentBullet";
		private const string BG_ZOO = "a16_darkExpansionPackZooBg";
		private const string LOGO_ZOO = "a16_darkExpansionPackZooLogo";
		private const string UAP_TITLE_ZOO = "Zoo Expansion Pack";
		private const string BULLET_NAME_ZOO = "a16_darkExpansionPackZooBullet";
		private const string BG_CASINO = "a16_darkExpansionPackCasinoBg";
		private const string LOGO_CASINO = "a16_darkExpansionPackCasinoLogo";
		private const string UAP_TITLE_CASINO = "Casino Expansion Pack";
		private const string BULLET_NAME_CASINO = "a16_darkExpansionPackCasinoBullet";
		private const string BG_LUXURY = "a16_darkExpansionPackLuxuryBg";
		private const string LOGO_LUXURY = "a16_darkExpansionPackLuxuryLogo";
		private const string UAP_TITLE_LUXURY = "Luxury LifeStyle";
		private const string BULLET_NAME_LUXURY = "a16_darkExpansionPackLuxuryBullet";
		private const string BG_RACING = "a16_darkExpansionPackRacingBg";
		private const string LOGO_RACING = "a16_darkExpansionPackRacingLogo";
		private const string UAP_TITLE_RACING = "Racing Expansion Pack";
		private const string BULLET_NAME_RACING = "a16_darkExpansionPackRacingBullet";
		private const string BG_OUTDOOR = "a16_darkExpansionPackOutdoorBg";
		private const string LOGO_OUTDOOR = "a16_darkExpansionPackOutdoorLogo";
		private const string UAP_TITLE_OUTDOOR = "Outdoor Lifestyle";
		private const string BULLET_NAME_OUTDOOR = "a16_darkExpansionPackOutdoorBullet";
		private const string BG_VAMPIRE = "a16_darkExpansionPackVampireBg";
		private const string LOGO_VAMPIRE = "a16_darkExpansionPackVampireLogo";
		private const string UAP_TITLE_VAMPIRE = "Vampire Mode";
		private const string BULLET_NAME_VAMPIRE = "a16_darkExpansionPackVampireBullet";
		[SerializeField]
		private RectTransform stack; // 0xF0
		[SerializeField]
		private CandyImage backgroundBorder; // 0xF8
		[SerializeField]
		private CandyImage backgroundColor; // 0x100
		[SerializeField]
		private CandyImage backgroundImage; // 0x108
		[SerializeField]
		private CandyImage logoImage; // 0x110
		[SerializeField]
		private UIDarklyPaywallEntry entryTemplate; // 0x118
		[SerializeField]
		private Color itemBgColor; // 0x120
		[SerializeField]
		private RectTransform contentParent; // 0x130
		[SerializeField]
		private CandyText extraBenefit; // 0x138
		[SerializeField]
		private RectTransform spacer5; // 0x140
		[SerializeField]
		private CandyButton buyButton; // 0x148
		[SerializeField]
		private CandyImage buyButtonEmoji; // 0x150
		[SerializeField]
		private HorizontalLayoutGroup buyButtonTitleGroup; // 0x158
		[SerializeField]
		private CandyButton restorePurchaseButton; // 0x160
		[SerializeField]
		private UIAreaToggle singlePurchaseToggle; // 0x168
		private List<UIDarklyPaywallEntry> entryInstances; // 0x170
		private int darklyType; // 0x178
		private int IAP_Origin; // 0x17C
		private string price; // 0x180
		private string currentPrice; // 0x188
		private int exPackType; // 0x190
		private int expansionPackIAPOrigin; // 0x194
		private float runningHeight; // 0x198
		private float runningHeightBeforeEntriesSetup; // 0x19C

		// Methods

		// RVA: 0x4825598 Offset: 0x4825598 VA: 0x4825598
		public void ReSetup() { throw new System.NotImplementedException(); }

		// RVA: 0x48255D0 Offset: 0x48255D0 VA: 0x48255D0
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, Scenario followUpScenario, Scenario followUpChainedScenario, int exPackType = 0, int expansionPackIAPOrigin = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x482B72C Offset: 0x482B72C VA: 0x482B72C
		private void OutdoorSetup() { throw new System.NotImplementedException(); }

		// RVA: 0x4827D48 Offset: 0x4827D48 VA: 0x4827D48
		private Dictionary<string, List<string>> InvestorBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x4828288 Offset: 0x4828288 VA: 0x4828288
		private Dictionary<string, List<string>> LandLordBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x48287C8 Offset: 0x48287C8 VA: 0x48287C8
		private Dictionary<string, List<string>> BlackMarketBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x4828D08 Offset: 0x4828D08 VA: 0x4828D08
		private Dictionary<string, List<string>> CultBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x482935C Offset: 0x482935C VA: 0x482935C
		private Dictionary<string, List<string>> SecretAgentBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x482989C Offset: 0x482989C VA: 0x482989C
		private Dictionary<string, List<string>> ZooBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x4829DDC Offset: 0x4829DDC VA: 0x4829DDC
		private Dictionary<string, List<string>> CasinoBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x482A31C Offset: 0x482A31C VA: 0x482A31C
		private Dictionary<string, List<string>> VampireBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x482AA84 Offset: 0x482AA84 VA: 0x482AA84
		private Dictionary<string, List<string>> LuxuryBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x482B0D8 Offset: 0x482B0D8 VA: 0x482B0D8
		private Dictionary<string, List<string>> RacingBulletPoints() { throw new System.NotImplementedException(); }

		// RVA: 0x482B9C8 Offset: 0x482B9C8 VA: 0x482B9C8
		private void RestoreButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482BA60 Offset: 0x482BA60 VA: 0x482BA60 Slot: 25
		protected override void BuyWithBitLifeButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482BB94 Offset: 0x482BB94 VA: 0x482BB94 Slot: 26
		protected override void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482BEC8 Offset: 0x482BEC8 VA: 0x482BEC8 Slot: 21
		public override void RebuildUI() { throw new System.NotImplementedException(); }

		// RVA: 0x482C1EC Offset: 0x482C1EC VA: 0x482C1EC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
