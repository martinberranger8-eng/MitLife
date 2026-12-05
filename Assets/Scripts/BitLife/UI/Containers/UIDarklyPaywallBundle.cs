namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallBundle : UIDarklyMarketPlace // TypeDefIndex: 7167
	{
		// Fields
		private readonly Vector2 EMOJI_SIZE_IMAGES; // 0xE0
		private const float ENTRY_TOTAL_MARGIN_VERTICAL = 60;
		private const float ENTRY_TOTAL_MARGIN_VERTICAL_BIG_CONTENT = 30;
		private const float CONTENT_POS_Y_FROM_TOP = 640;
		private const float CONTENT_POS_Y_FROM_TOP_FAME = 650;
		private const float BOTTOM_SPACE = 100;
		private const float BOTTOM_SPACE_SMALL = 10;
		private const float EVEN_ENTRY_BG_COLOR_ALPHA = 0.28;
		private const float HEADER_POS_FAME = -498;
		private const string COLOR_WHITE = "FFFFFF";
		private const string COLOR_GREEN = "69DE1C";
		private const string COLOR_DARK_GREEN = "153B1C";
		private const string COLOR_DARK_BLUE = "000B1B";
		private const string COLOR_YELLOW = "FFF712";
		private const string COLOR_GOLDEN_YELLOW = "DA9700";
		private const string COLOR_GOLDEN_ORANGE = "813b1C";
		private const string COLOR_GOLDEN_YELLOW_ORANGE = "FFBA00";
		private const string COLOR_NEON_DARK_BLUE = "242AA3";
		private const string COLOR_NEON_DARK_PURPLE = "381A65";
		private const string COLOR_PARTY_PURPLE = "D994FF";
		private const string COLOR_RED = "FA0000";
		private const string BG_BILLIONAIRE = "a16_darkBundleBillionaireBg";
		private const string LOGO_BILLIONAIRE = "a16_darkBundleBillionaireLogo";
		private const string UAP_TITLE_BILLIONAIRE = "Billionaire Bundle";
		private const string BG_CRIME = "a16_darkBundleCrimeBg";
		private const string LOGO_CRIME = "a16_darkBundleCrimeLogo";
		private const string UAP_TITLE_CRIME = "Crime Pays Bundle";
		private const string BG_FAME = "a16_darkBundleFameBg";
		private const string LOGO_FAME = "a16_darkBundleFameLogo";
		private const string UAP_TITLE_FAME = "Fame And Fortune Bundle";
		private const string BG_PARTY = "a16_darkBundlePartyAnimalBg";
		private const string LOGO_PARTY = "a16_darkBundlePartyAnimalLogo";
		private const string UAP_TITLE_PARTY = "Party Animal Bundle";
		private const string UAP_TITLE_TIME = "Time is Money Bundle";
		private const string BG_TIME = "a16_darkBundleTimeBg";
		private const string LOGO_TIME = "a16_darkBundleTimeLogo";
		private const string UAP_TITLE_STARTER = "Blinged-Out Birthday Bundle";
		private const string BG_STARTER = "a16_darkBundleBlingedOutBdayBg";
		private const string LOGO_STARTER = "a16_darkBundleBlingedOutBday";
		private const string UAP_TITLE_LEGENDS = "Villain Era Birthday Bundle";
		private const string BG_LEGENDS = "a16_darkBundleVillainEraBg";
		private const string LOGO_LEGENDS = "a16_darkBundleVillainEra";
		private const string UAP_TITLE_STARTER1 = "Expansion Starter Set";
		private const string BG_STARTER1 = "a16_darkBundleStarterBg";
		private const string LOGO_STARTER1 = "a16_darkBundleStarter";
		private const string UAP_TITLE_STARTER2 = "Expansion Master Set";
		private const string BG_STARTER2 = "a16_darkBundleStarterMasterBg";
		private const string LOGO_STARTER2 = "a16_darkBundleStarterMaster";
		private const string UAP_TITLE_MD_BUNDLE = "Movie Director Bundle";
		private const string BG_MD_BUNDLE = "a16_darkBundleMDMasterBg";
		private const string LOGO_MD_BUNDLE = "a16_darkBundleMDLogo";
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
		private CandyText headerText; // 0x110
		[SerializeField]
		private UIDarklyContentStackEntryTemplate entryTemplate; // 0x118
		private List<UIDarklyContentStackEntryTemplate> instances; // 0x120
		[SerializeField]
		private RectTransform contentParent; // 0x128
		[SerializeField]
		private CandyText extraBenefit; // 0x130
		[SerializeField]
		private CandyImage bottomAccentFeature; // 0x138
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
		private int darklyType; // 0x170
		private int IAP_Origin; // 0x174
		private string price; // 0x178
		private int bundleType; // 0x180
		private bool _hasPurchasedAtLeastOne; // 0x184
		private float runningHeight; // 0x188
		private float margin; // 0x18C
		private string currentPriceText; // 0x190
		private float _bottomSpace; // 0x198
		private float runningHeightBeforeEntriesSetup; // 0x19C

		// Methods

		// RVA: 0x48162F0 Offset: 0x48162F0 VA: 0x48162F0
		public void ReSetup() { throw new System.NotImplementedException(); }

		// RVA: 0x481630C Offset: 0x481630C VA: 0x481630C
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, Scenario followUpScenario, Scenario followUpChainedScenario, int bundleType = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x481C088 Offset: 0x481C088 VA: 0x481C088
		private void UpdateEmojiPosition(float height) { throw new System.NotImplementedException(); }

		// RVA: 0x481931C Offset: 0x481931C VA: 0x481931C
		private Dictionary<string, List<string>> GetBulletPoints_Billionaire() { throw new System.NotImplementedException(); }

		// RVA: 0x4819770 Offset: 0x4819770 VA: 0x4819770
		private Dictionary<string, List<string>> GetBulletPoints_Crime() { throw new System.NotImplementedException(); }

		// RVA: 0x4819BC4 Offset: 0x4819BC4 VA: 0x4819BC4
		private Dictionary<string, List<string>> GetBulletPoints_FameAndFortune() { throw new System.NotImplementedException(); }

		// RVA: 0x481A7B0 Offset: 0x481A7B0 VA: 0x481A7B0
		private Dictionary<string, List<string>> GetBulletPoints_MovieDirectorHollywoodStar() { throw new System.NotImplementedException(); }

		// RVA: 0x481B144 Offset: 0x481B144 VA: 0x481B144
		private Dictionary<string, List<string>> GetBulletPoints_Starter() { throw new System.NotImplementedException(); }

		// RVA: 0x481B468 Offset: 0x481B468 VA: 0x481B468
		private Dictionary<string, List<string>> GetBulletPoints_StarterPack1() { throw new System.NotImplementedException(); }

		// RVA: 0x481B9E4 Offset: 0x481B9E4 VA: 0x481B9E4
		private Dictionary<string, List<string>> GetBulletPoints_StarterPack2() { throw new System.NotImplementedException(); }

		// RVA: 0x481ACF0 Offset: 0x481ACF0 VA: 0x481ACF0
		private Dictionary<string, List<string>> GetBulletPoints_Legends() { throw new System.NotImplementedException(); }

		// RVA: 0x481A018 Offset: 0x481A018 VA: 0x481A018
		private Dictionary<string, List<string>> GetBulletPoints_PartyAnimal() { throw new System.NotImplementedException(); }

		// RVA: 0x481A478 Offset: 0x481A478 VA: 0x481A478
		private Dictionary<string, List<string>> GetBulletPoints_TimeIsMoney() { throw new System.NotImplementedException(); }

		// RVA: 0x481C224 Offset: 0x481C224 VA: 0x481C224
		private void RestoreButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x481C2BC Offset: 0x481C2BC VA: 0x481C2BC Slot: 26
		protected override void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x481C5C0 Offset: 0x481C5C0 VA: 0x481C5C0 Slot: 25
		protected override void BuyWithBitLifeButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x481C6FC Offset: 0x481C6FC VA: 0x481C6FC Slot: 21
		public override void RebuildUI() { throw new System.NotImplementedException(); }

		// RVA: 0x481CA10 Offset: 0x481CA10 VA: 0x481CA10
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
