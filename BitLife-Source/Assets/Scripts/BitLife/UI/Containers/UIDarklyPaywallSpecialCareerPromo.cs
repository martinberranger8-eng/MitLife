namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallSpecialCareerPromo : UIDarkly // TypeDefIndex: 7189
	{
		// Fields
		private const string TITLE_ATHLETE = "Pro Athlete Job Pack";
		private const string TITLE_MAFIA = "Mafia Job Pack";
		private const string TITLE_MUSICIAN = "Musician Job Pack";
		private const string TITLE_POLITICIAN = "Politician Job Pack";
		private const string TITLE_ACTOR = "Actor Job Pack";
		private const string TITLE_HUSTLER = "Street Hustler Job Pack";
		private const string TITLE_BUSINESS = "Business Job Pack";
		private const string DETAILS_ATHLETE = "Are you a baller like LeBron?\nAre you the next Messi? Become the MVP of your favorite sport with this job pack!";
		private const string DETAILS_MAFIA = "Does being bad tempt you?\nDo you have the chops to dodge the cops and become Godfather? Rise to notoriety with this job pack!";
		private const string DETAILS_MUSICIAN = "Are you the next Beyoncé, just waiting to be discovered? Sing your way to the top of the charts with this job pack!";
		private const string DETAILS_POLITICIAN = "Are you a natural-born leader?\nDo you dream of being President? Your rise to power begins with this job pack!";
		private const string DETAILS_ACTOR = "Are you the center of attention?\nDo you live for drama? Hire an agent, book an acting gig, and rise to fame with this job pack!";
		private const string DETAILS_HUSTLER = "Do you dream in dollar signs? Does a good scam excite you? Swindle the masses out of their riches with this job pack!";
		private const string DETAILS_BUSINESS = "Are you a natural-born leader with a hunger for profit? Start up, acquire, or lead a company in this job pack!";
		private const string DOWNLOAD_BUTTON_TEXT = "Unlock on this life";
		private const string DOWNLOAD_BUTTON_IMAGE = "a16_alertButtonVideoIcon";
		private const string BUY_BUTTON_FORMAT_TEXT = "buy it for {0} instead";
		private const string PREFIX = "a16_darkBossMode_";
		private const string IMAGE_BLDG = "a16_darkBossMode_romanBldg";
		private const string IMAGE_GUN = "a16_darkBossMode_gun";
		private const string IMAGE_MUSIC = "a16_darkBossMode_music";
		private const string IMAGE_DRAMA = "a16_darkBossMode_drama";
		private const string IMAGE_BALL = "a16_darkBossMode_basketball";
		private const string IMAGE_HUSTLER = "a16_darkBossMode_hustler";
		private const string IMAGE_CHART = "a16_darkBossMode_chart";
		private const string IMAGE_BUSINESS = "a16_darkBossMode_suitcase";
		[SerializeField]
		private RectTransform layoutGroupRect; // 0x60
		[SerializeField]
		private CandyImage headerImage; // 0x68
		[SerializeField]
		private CandyText headerTitle; // 0x70
		[SerializeField]
		private CandyText headerDetails; // 0x78
		[SerializeField]
		private CandyText dealDetails; // 0x80
		[SerializeField]
		private CandyButton downloadButton; // 0x88
		[SerializeField]
		private CandyImage downloadButtonEmoji; // 0x90
		[SerializeField]
		private HorizontalLayoutGroup downloadButtonTitleGroup; // 0x98
		[SerializeField]
		private CandyButton buyButton; // 0xA0
		private bool isInitialDarkly; // 0xA8
		private int darklyType; // 0xAC
		private int IAP_Origin; // 0xB0
		private int jobType; // 0xB4

		// Methods

		// RVA: 0x482FE10 Offset: 0x482FE10 VA: 0x482FE10
		public void ReSetup() { throw new System.NotImplementedException(); }


		// RVA: 0x482FE20 Offset: 0x482FE20 VA: 0x482FE20
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, int jobType) { throw new System.NotImplementedException(); }


		// RVA: 0x4830494 Offset: 0x4830494 VA: 0x4830494
		private void DownloadButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x483058C Offset: 0x483058C VA: 0x483058C
		private void BuyButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x4830548 Offset: 0x4830548 VA: 0x4830548
		private void ExitPaywall() { throw new System.NotImplementedException(); }


		// RVA: 0x4830758 Offset: 0x4830758 VA: 0x4830758
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
