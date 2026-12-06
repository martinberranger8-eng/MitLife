namespace BitLife.UI.Containers
{
	public class UIDarklyTimeMachine : UIDarkly // TypeDefIndex: 7216
	{
		// Fields
		[SerializeField]
		private CandyImage roundedBackground; // 0x60
		[SerializeField]
		private CandyImage titleEmoji; // 0x68
		[SerializeField]
		private RectTransform titleContainer; // 0x70
		[SerializeField]
		private CandyText details; // 0x78
		[SerializeField]
		private CandyButton yearButton; // 0x80
		[SerializeField]
		private Transform contentParent; // 0x88
		[SerializeField]
		private CandyButton moneyButton; // 0x90
		[SerializeField]
		private CandyButton unlimitedButton; // 0x98
		private CandyButton coinButton; // 0xA0
		[SerializeField]
		private ConstraintContentSizeFitter contentFitter; // 0xA8
		[SerializeField]
		private CandyScroller scroller; // 0xB0
		[SerializeField]
		private ConstraintContentSizeFitter scenarioStackFitter; // 0xB8
		private bool isInitialDarkly; // 0xC0
		private Scenario scenario; // 0xC8
		private int currentlyChosenYearIndex; // 0xD0
		private List<CandyButton> yearButtons; // 0xD8
		private List<string> yearToGoBack; // 0xE0
		private List<string> ageToGoBack; // 0xE8
		private Texture2D check; // 0xF0
		private Texture2D nocheck; // 0xF8

		// Methods

		// RVA: 0x483EAD4 Offset: 0x483EAD4 VA: 0x483EAD4
		public void Setup(bool isInitialDarkly, Scenario mScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x483FCCC Offset: 0x483FCCC VA: 0x483FCCC
		private void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x483FD7C Offset: 0x483FD7C VA: 0x483FD7C Slot: 21
		public override void RebuildUI() { throw new System.NotImplementedException(); }

		// RVA: 0x483FE74 Offset: 0x483FE74 VA: 0x483FE74 Slot: 8
		public override void UpdateDarklyLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x483FD80 Offset: 0x483FD80 VA: 0x483FD80
		private void UpdateCoinButtonLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x483F820 Offset: 0x483F820 VA: 0x483F820
		private void RefreshCoinButton() { throw new System.NotImplementedException(); }

		// RVA: 0x483FAC4 Offset: 0x483FAC4 VA: 0x483FAC4
		public static void ApplyMoneyButtonIconSize(CandyButton button) { throw new System.NotImplementedException(); }

		// RVA: 0x48400AC Offset: 0x48400AC VA: 0x48400AC
		private static void ApplyCoinButtonArt(CandyButton coinButton, int price) { throw new System.NotImplementedException(); }

		// RVA: 0x483FE78 Offset: 0x483FE78 VA: 0x483FE78
		private static void SetCoinButtonFirstLinePositions(UIDarklyButton buttonArt) { throw new System.NotImplementedException(); }

		// RVA: 0x484080C Offset: 0x484080C VA: 0x484080C
		private static void EnsurePriceCoin(Transform parent, Sprite sprite, float x) { throw new System.NotImplementedException(); }

		// RVA: 0x4840B2C Offset: 0x4840B2C VA: 0x4840B2C
		private void DoItCoinButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4841134 Offset: 0x4841134 VA: 0x4841134
		private static void ShowInsufficientCoinBalance() { throw new System.NotImplementedException(); }

		// RVA: 0x484157C Offset: 0x484157C VA: 0x484157C
		private void PurchaseCoinTrip(GameManager game, int years, string lifeId, int age, Life destination, int price) { throw new System.NotImplementedException(); }

		// RVA: 0x48417B0 Offset: 0x48417B0 VA: 0x48417B0
		public void OnInteractCallback(AccessibleCandyButton button) { throw new System.NotImplementedException(); }

		// RVA: 0x4841B24 Offset: 0x4841B24 VA: 0x4841B24 Slot: 10
		public override int GetChildIndex(int siblingIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x4841B2C Offset: 0x4841B2C VA: 0x4841B2C Slot: 9
		public override void ChildPress(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x4841BD8 Offset: 0x4841BD8 VA: 0x4841BD8
		private void DoItButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4841D28 Offset: 0x4841D28 VA: 0x4841D28
		private void UnlimitedButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x4841FC8 Offset: 0x4841FC8 VA: 0x4841FC8
		private void DoItUnlimitedButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x48413D4 Offset: 0x48413D4 VA: 0x48413D4
		private int GetYears() { throw new System.NotImplementedException(); }

		// RVA: 0x4842074 Offset: 0x4842074 VA: 0x4842074
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
