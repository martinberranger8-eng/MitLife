namespace BitLife.UI.Containers
{
	public class UIDarklyPaywall : UIDarkly // TypeDefIndex: 7165
	{
		// Fields
		private readonly Vector2 LOGO_SIZE_GOD_MODE; // 0x60
		private readonly Vector2 LOGO_SIZE_BITIZENSHIP; // 0x68
		private readonly Vector2 EMOJI_SIZE_GOD_MODE; // 0x70
		private readonly Vector2 EMOJI_SIZE_BITIZENSHIP; // 0x78
		private const float GAP_SIZE_GOD_MODE = 45;
		private const float GAP_SIZE_BITIZENSHIP = 33;
		private const float ITEM_HEIGHT_GOD_MODE = 150;
		private const float ITEM_HEIGHT_BITIZENSHIP = 91;
		private readonly Color ITEM_BG_COLOR; // 0x80
		private readonly Vector2 BUY_BUTTON_SIZE_GOD_MODE; // 0x90
		private readonly Vector2 BUY_BUTTON_SIZE_BITIZENSHIP; // 0x98
		[SerializeField]
		private CandyImage roundedBackground; // 0xA0
		[SerializeField]
		private CandyImage logo; // 0xA8
		[SerializeField]
		private CandyText details; // 0xB0
		[SerializeField]
		private RectTransform entry; // 0xB8
		[SerializeField]
		private CandyImage entryTemplateBackground; // 0xC0
		[SerializeField]
		private CandyText entryTemplateText; // 0xC8
		[SerializeField]
		private CandyImage entryTemplateEmoji; // 0xD0
		[SerializeField]
		private RectTransform entryTitleContainer; // 0xD8
		[SerializeField]
		private RectTransform contentParent; // 0xE0
		[SerializeField]
		private CandyButton buyButton; // 0xE8
		[SerializeField]
		private CandyButton removeAdsButton; // 0xF0
		[SerializeField]
		private CandyButton restorePurchaseButton; // 0xF8
		[SerializeField]
		private GameObject removeAdsTopSpace; // 0x100
		[SerializeField]
		private GameObject restorePurchaseTopSpace; // 0x108
		[SerializeField]
		private CandyScroller scroller; // 0x110
		[SerializeField]
		private Transform buttonObjectStack; // 0x118
		[SerializeField]
		private Transform sperm; // 0x120
		[SerializeField]
		private CandyText price; // 0x128
		private bool isInitialDarkly; // 0x130
		private int darklyType; // 0x134
		private int IAP_Origin; // 0x138

		// Methods

		// RVA: 0x4813958 Offset: 0x4813958 VA: 0x4813958
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin) { throw new System.NotImplementedException(); }

		// RVA: 0x4814464 Offset: 0x4814464 VA: 0x4814464
		private Dictionary<string, List<string>> GetPaywallBulletDictionary() { throw new System.NotImplementedException(); }

		// RVA: 0x4815F30 Offset: 0x4815F30 VA: 0x4815F30
		private void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4816124 Offset: 0x4816124 VA: 0x4816124
		private void RemoveAdsButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x48161F4 Offset: 0x48161F4 VA: 0x48161F4
		private void RestorePurchasesButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x48160E0 Offset: 0x48160E0 VA: 0x48160E0
		private void ExitPaywall() { throw new System.NotImplementedException(); }

		// RVA: 0x48162C0 Offset: 0x48162C0 VA: 0x48162C0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
