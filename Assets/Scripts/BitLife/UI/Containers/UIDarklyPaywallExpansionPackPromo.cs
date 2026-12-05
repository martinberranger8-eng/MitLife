namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallExpansionPackPromo : UIDarkly // TypeDefIndex: 7182
	{
		// Fields
		private const string TITLE_CASINO = "Casino Expansion Pack";
		private const string TITLE_LUXURY = "Luxury Lifestyle";
		private const string TITLE_INVESTOR = "Investor Expansion Pack";
		private const string TITLE_LANDLORD = "Land Lord Expansion Pack";
		private const string TITLE_OUTDOOR_LIFESTYLE = "Outdoor Lifestyle";
		private const string DETAILS_INVESTOR = "Are you a whale with cash to burn? Make (or lose) tons of money in stocks, bonds, crypto, and more in this expansion pack!";
		private const string DETAILS_CASINO = "Calling all high rollers! Bet it all on BitLife with the Casino Expansion Pack!!";
		private const string DETAILS_LUXURY = "#wip";
		private const string DETAILS_OUTDOOR_LIFESTYLE = "#wip";
		private const string DETAILS_LANDLORD = "";
		private const string DOWNLOAD_BUTTON_TEXT = "Unlock on this life";
		private const string DOWNLOAD_BUTTON_IMAGE = "a16_alertButtonVideoIcon";
		private const string BUY_BUTTON_FORMAT_TEXT = "buy it for {0} instead";
		private const string PREFIX = "a16_darkExPackPromo_";
		private const string IMAGE_INVESTOR = "a16_darkExPackPromo_Investor";
		private const string IMAGE_CASINO = "a16_darkExPackPromo_Casino";
		private const string IMAGE_LUXURY = "a16_darkExPackPromo_Casino";
		private const string IMAGE_OUTDOOR_LIFESTYLE = "a16_darkExPackPromo_OutdoorLifestyle";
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
		private int exPackType; // 0xB4

		// Methods

		// RVA: 0x482C3DC Offset: 0x482C3DC VA: 0x482C3DC
		public void ReSetup() { throw new System.NotImplementedException(); }

		// RVA: 0x482C3EC Offset: 0x482C3EC VA: 0x482C3EC
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, int exPackType) { throw new System.NotImplementedException(); }

		// RVA: 0x482C854 Offset: 0x482C854 VA: 0x482C854 Slot: 8
		public override void UpdateDarklyLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x482C97C Offset: 0x482C97C VA: 0x482C97C
		private IEnumerator UpdateLayoutRoutine() { throw new System.NotImplementedException(); }

		// RVA: 0x482CA14 Offset: 0x482CA14 VA: 0x482CA14
		private void DownloadButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482CB64 Offset: 0x482CB64 VA: 0x482CB64
		private void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x482CB20 Offset: 0x482CB20 VA: 0x482CB20
		private void ExitPaywall() { throw new System.NotImplementedException(); }

		// RVA: 0x482CCF0 Offset: 0x482CCF0 VA: 0x482CCF0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
