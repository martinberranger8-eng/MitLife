namespace BitLife.UI.Containers
{
	public class UIDarklyPaywallChallengeVault : UIDarkly // TypeDefIndex: 7168
	{
		// Fields
		private const string BULLET_NAME = "challenge";
		private readonly Vector2 EMOJI_SIZE_LARGE; // 0x60
		private readonly Vector2 EMOJI_SIZE_SMALL; // 0x68
		private const float GAP_SIZE_LARGE = 45;
		private const float GAP_SIZE_SMALL = 33;
		private const float ITEM_HEIGHT_LARGE = 160;
		private const float ITEM_HEIGHT_SMALL = 91;
		private const float STACK_HEIGHT_LARGE = 1846;
		private const float ENTRY_TOTAL_MARGIN_VERTICAL = 60;
		[SerializeField]
		private RectTransform stack; // 0x70
		[SerializeField]
		private CandyImage roundedBackground; // 0x78
		[SerializeField]
		private RectTransform entryTemplate; // 0x80
		[SerializeField]
		private CandyImage entryTemplateBackground; // 0x88
		[SerializeField]
		private CandyText entryTemplateText; // 0x90
		[SerializeField]
		private CandyImage entryTemplateEmoji; // 0x98
		[SerializeField]
		private RectTransform entryTitleContainer; // 0xA0
		[SerializeField]
		private Color itemBgColor; // 0xA8
		[SerializeField]
		private RectTransform contentParent; // 0xB8
		[SerializeField]
		private RectTransform spacer5; // 0xC0
		[SerializeField]
		private CandyButton buyButton; // 0xC8
		[SerializeField]
		private CandyImage buyButtonEmoji; // 0xD0
		[SerializeField]
		private HorizontalLayoutGroup buyButtonTitleGroup; // 0xD8
		[SerializeField]
		private CandyButton restorePurchaseButton; // 0xE0
		[SerializeField]
		private UIAreaToggle singlePurchaseToggle; // 0xE8
		private bool isInitialDarkly; // 0xF0
		private int darklyType; // 0xF4
		private int IAP_Origin; // 0xF8
		private string price; // 0x100
		private Scenario followUpScenario; // 0x108
		private Scenario followUpChainedScenario; // 0x110

		// Methods

		// RVA: 0x481CCE4 Offset: 0x481CCE4 VA: 0x481CCE4
		public void ReSetup() { throw new System.NotImplementedException(); }

		// RVA: 0x481CCF4 Offset: 0x481CCF4 VA: 0x481CCF4
		public void Setup(bool isInitialDarkly, int darklyType, int IAP_Origin, Scenario scenario) { throw new System.NotImplementedException(); }

		// RVA: 0x481D9D0 Offset: 0x481D9D0 VA: 0x481D9D0
		private Dictionary<string, List<string>> GetPaywallBulletDictionary() { throw new System.NotImplementedException(); }

		// RVA: 0x481DDFC Offset: 0x481DDFC VA: 0x481DDFC
		private void RestoreButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x481DEA0 Offset: 0x481DEA0 VA: 0x481DEA0
		private void BuyButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x481E000 Offset: 0x481E000 VA: 0x481E000
		private void ExitPaywall() { throw new System.NotImplementedException(); }

		// RVA: 0x481E05C Offset: 0x481E05C VA: 0x481E05C
		public void LaunchFollowUpScenario() { throw new System.NotImplementedException(); }

		// RVA: 0x481E134 Offset: 0x481E134 VA: 0x481E134
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
