namespace BitLife.UI.Containers
{
	public class UIDarklyRibbonDetail : UIDarkly // TypeDefIndex: 7103
	{
		// Fields
		public static UIDarklyRibbonDetail Screen; // 0x0
		private const float MAX_PANEL_WIDTH = 1123;
		private const float MIN_SIDE_MARGIN = 40;
		private static readonly Color LOCKED_NAME_COLOR; // 0x8
		[SerializeField]
		private RectTransform panel; // 0x60
		[SerializeField]
		private GameObject equippedPill; // 0x68
		[SerializeField]
		private CandyText equippedPillText; // 0x70
		[SerializeField]
		private CandyText nameText; // 0x78
		[SerializeField]
		private UIRibbonIcon icon; // 0x80
		[SerializeField]
		private UIRibbonProgressBar progressBar; // 0x88
		[SerializeField]
		private CandyText maxLevelText; // 0x90
		[SerializeField]
		private CandyText xpText; // 0x98
		[SerializeField]
		private CandyText taglineText; // 0xA0
		[SerializeField]
		private GameObject infoBox; // 0xA8
		[SerializeField]
		private CandyText effectText; // 0xB0
		[SerializeField]
		private CandyText getXpByText; // 0xB8
		[SerializeField]
		private GameObject infoDivider; // 0xC0
		[SerializeField]
		private CandyText xpSourcesHeaderText; // 0xC8
		[SerializeField]
		private CandyText xpSourcesText; // 0xD0
		[SerializeField]
		private CandyButton moreInfoButton; // 0xD8
		[SerializeField]
		private CandyText statusText; // 0xE0
		[SerializeField]
		private CandyButton equipButton; // 0xE8
		[SerializeField]
		private UIRibbonEffectsList effectsList; // 0xF0
		[SerializeField]
		private ScrollRect infoScroll; // 0xF8
		[SerializeField]
		private ScrollRect stackScroll; // 0x100
		private const int PANEL_BOTTOM_PADDING = 36;
		private const int PANEL_BOTTOM_PADDING_NO_INFO = 90;
		private const float INFO_FONT_SIZE = 46;
		private const float INFO_HEADER_FONT_SIZE = 50;
		private const float EFFECTS_HEADER_GAP_TRIM = 6;
		private const float XP_SOURCES_HEADER_GAP_TRIM = 12;
		private const float INFO_MIN_FONT_SIZE = 24;
		private const char BULLET = '\x2022';
		private const string BULLET_SIZE = "70%";
		private const string BULLET_INDENT = "0.9em";
		private const float INFO_LINE_SPACING = 0;
		private const float INFO_PARAGRAPH_SPACING = 0;
		private const float MORE_INFO_DOT_SIZE = 44;
		private static readonly Vector2 MORE_INFO_DOT_INSET; // 0x18
		private const float BACK_BUTTON_SPACING = 40;
		private const float SCREEN_BOTTOM_MARGIN = 40;
		private const float EFFECTS_TOP_INSET = 40;
		private const float EFFECTS_MIN_LIST_HEIGHT = 400;
		private const float INFO_MIN_HEIGHT = 400;
		private const int INFO_BOX_PADDING_BOTTOM = 50;
		private const int INFO_BOX_PADDING_BOTTOM_NO_MORE_INFO = 20;
		private const float STACK_MOVE_DURATION = 0.3;
		private string _ribbonId; // 0x108
		private string _infoSignature; // 0x110
		private Coroutine _layoutRoutine; // 0x118
		private bool _showMoreInfoDot; // 0x120
		private int _seenEffectLevel; // 0x124
		private Nullable<Color> _nameColor; // 0x128
		private bool _showingEffects; // 0x13C
		private Nullable<float> _iconBaseY; // 0x140
		private bool _openedOnEffects; // 0x148
		private Coroutine _stackRoutine; // 0x150
		private float _stackTarget; // 0x158
		private bool _animateStack; // 0x15C
		private Nullable<int> _cardPaddingBottom; // 0x160
		private bool _equipShown; // 0x168
		private static readonly Color MORE_INFO_BLUE; // 0x20

		// Properties
		public override bool ShouldTranslateUI { get; }
		public string RibbonId { get; }
		public bool HasEquiped { get; }
		public bool IsShowingSubview { get; }
		private bool IsStackScrolling { get; }
		private bool IsInfoScrolling { get; }
		private Transform InfoContent { get; }

		// Methods

		// RVA: 0x47E94F0 Offset: 0x47E94F0 VA: 0x47E94F0 Slot: 4
		public override bool get_ShouldTranslateUI() { throw new System.NotImplementedException(); }

		// RVA: 0x47E94F8 Offset: 0x47E94F8 VA: 0x47E94F8
		public string get_RibbonId() { throw new System.NotImplementedException(); }

		// RVA: 0x47E9500 Offset: 0x47E9500 VA: 0x47E9500
		public bool get_HasEquiped() { throw new System.NotImplementedException(); }

		// RVA: 0x47E9574 Offset: 0x47E9574 VA: 0x47E9574
		public void Setup(string ribbonId, bool openEffects = False) { throw new System.NotImplementedException(); }

		// RVA: 0x47E9960 Offset: 0x47E9960 VA: 0x47E9960
		private void StyleMoreInfoButton() { throw new System.NotImplementedException(); }

		// RVA: 0x47E9DCC Offset: 0x47E9DCC VA: 0x47E9DCC
		public void RefreshData() { throw new System.NotImplementedException(); }

		// RVA: 0x47EC038 Offset: 0x47EC038 VA: 0x47EC038
		private void CenterIconWithoutBar(bool maxLevel) { throw new System.NotImplementedException(); }

		// RVA: 0x47EC384 Offset: 0x47EC384 VA: 0x47EC384
		private void ApplyBottomPadding() { throw new System.NotImplementedException(); }

		// RVA: 0x47EB5DC Offset: 0x47EB5DC VA: 0x47EB5DC
		private void SetMoreInfoVisible(bool visible) { throw new System.NotImplementedException(); }

		// RVA: 0x47EB9F4 Offset: 0x47EB9F4 VA: 0x47EB9F4
		private static void StyleInfoText(CandyText text, bool singleLine = False) { throw new System.NotImplementedException(); }

		// RVA: 0x47EAF34 Offset: 0x47EAF34 VA: 0x47EAF34
		private static void SetInfoText(CandyText text, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x47EB038 Offset: 0x47EB038 VA: 0x47EB038
		private void SetXpSources(string description, bool hasTextAbove) { throw new System.NotImplementedException(); }

		// RVA: 0x47ECBE0 Offset: 0x47ECBE0 VA: 0x47ECBE0
		private static string TranslateXpSources(string description) { throw new System.NotImplementedException(); }

		// RVA: 0x47EB88C Offset: 0x47EB88C VA: 0x47EB88C
		private static void StyleHeaderText(CandyText text, float gapTrim) { throw new System.NotImplementedException(); }

		// RVA: 0x47ECDF4 Offset: 0x47ECDF4 VA: 0x47ECDF4
		private static void FitHeaderHeight(CandyText text, float gapTrim) { throw new System.NotImplementedException(); }

		// RVA: 0x47EADF8 Offset: 0x47EADF8 VA: 0x47EADF8
		private static string HowToUnlockHeader() { throw new System.NotImplementedException(); }

		// RVA: 0x47EBB84 Offset: 0x47EBB84 VA: 0x47EBB84
		private static void StyleBulletText(CandyText text) { throw new System.NotImplementedException(); }

		// RVA: 0x47EC51C Offset: 0x47EC51C VA: 0x47EC51C
		private void RefreshInfoLayout(string signature) { throw new System.NotImplementedException(); }

		// RVA: 0x47ED428 Offset: 0x47ED428 VA: 0x47ED428
		private IEnumerator RebuildInfoLayoutDeferred() { throw new System.NotImplementedException(); }

		// RVA: 0x47ED02C Offset: 0x47ED02C VA: 0x47ED02C
		private void RebuildInfoLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x47ED4C0 Offset: 0x47ED4C0 VA: 0x47ED4C0
		private static void ForceMesh(CandyText text) { throw new System.NotImplementedException(); }

		// RVA: 0x47ED6E4 Offset: 0x47ED6E4 VA: 0x47ED6E4 Slot: 21
		public override void RebuildUI() { throw new System.NotImplementedException(); }

		// RVA: 0x47ED6E8 Offset: 0x47ED6E8 VA: 0x47ED6E8
		private void OnMoreInfoPressed() { throw new System.NotImplementedException(); }

		// RVA: 0x47ED72C Offset: 0x47ED72C VA: 0x47ED72C
		public bool get_IsShowingSubview() { throw new System.NotImplementedException(); }

		// RVA: 0x47ED750 Offset: 0x47ED750 VA: 0x47ED750
		public bool HandleBack() { throw new System.NotImplementedException(); }

		// RVA: 0x47EAC80 Offset: 0x47EAC80 VA: 0x47EAC80
		private void ShowEffects(bool show, bool animate = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47EBCBC Offset: 0x47EBCBC VA: 0x47EBCBC
		private void ApplyEffectsMode() { throw new System.NotImplementedException(); }

		// RVA: 0x47ED808 Offset: 0x47ED808 VA: 0x47ED808
		private void SetCardPaddingBottom(bool effects) { throw new System.NotImplementedException(); }

		// RVA: 0x47EDDE0 Offset: 0x47EDDE0 VA: 0x47EDDE0
		private void FitEffectsHeight() { throw new System.NotImplementedException(); }

		// RVA: 0x47EC6E0 Offset: 0x47EC6E0 VA: 0x47EC6E0
		private void CenterStack() { throw new System.NotImplementedException(); }

		// RVA: 0x47EE81C Offset: 0x47EE81C VA: 0x47EE81C
		private bool get_IsStackScrolling() { throw new System.NotImplementedException(); }

		// RVA: 0x47EEA90 Offset: 0x47EEA90 VA: 0x47EEA90
		private bool get_IsInfoScrolling() { throw new System.NotImplementedException(); }

		// RVA: 0x47ED5A4 Offset: 0x47ED5A4 VA: 0x47ED5A4
		private Transform get_InfoContent() { throw new System.NotImplementedException(); }

		// RVA: 0x47EE428 Offset: 0x47EE428 VA: 0x47EE428
		private void FitInfoHeight(float room) { throw new System.NotImplementedException(); }

		// RVA: 0x47EDBE8 Offset: 0x47EDBE8 VA: 0x47EDBE8
		private void SetInfoScrolling(bool scrolling) { throw new System.NotImplementedException(); }

		// RVA: 0x47EE8D4 Offset: 0x47EE8D4 VA: 0x47EE8D4
		private void FitScrollViewport(RectTransform space, float top, float bottom) { throw new System.NotImplementedException(); }

		// RVA: 0x47EDA10 Offset: 0x47EDA10 VA: 0x47EDA10
		private void SetStackScrolling(bool scrolling) { throw new System.NotImplementedException(); }

		// RVA: 0x47EEB48 Offset: 0x47EEB48 VA: 0x47EEB48
		private void UpdateScrollParents() { throw new System.NotImplementedException(); }

		// RVA: 0x47EE310 Offset: 0x47EE310 VA: 0x47EE310
		private void MoveStackTopTo(float top) { throw new System.NotImplementedException(); }

		// RVA: 0x47EE008 Offset: 0x47EE008 VA: 0x47EE008
		private float CardTop(float spacing) { throw new System.NotImplementedException(); }

		// RVA: 0x47EED28 Offset: 0x47EED28 VA: 0x47EED28
		private float ControlsY(Transform backButton) { throw new System.NotImplementedException(); }

		// RVA: 0x47EEC28 Offset: 0x47EEC28 VA: 0x47EEC28
		private void MoveStack(float y) { throw new System.NotImplementedException(); }

		// RVA: 0x47EEEB4 Offset: 0x47EEEB4 VA: 0x47EEEB4
		private IEnumerator AnimateStack() { throw new System.NotImplementedException(); }

		// RVA: 0x47EEE6C Offset: 0x47EEE6C VA: 0x47EEE6C
		private void SetStackY(float y) { throw new System.NotImplementedException(); }

		// RVA: 0x47EEF4C Offset: 0x47EEF4C VA: 0x47EEF4C
		private void OnEquipPressed() { throw new System.NotImplementedException(); }

		// RVA: 0x47E9C54 Offset: 0x47E9C54 VA: 0x47E9C54
		private void ApplyTabletLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x47E9804 Offset: 0x47E9804 VA: 0x47E9804
		private void Subscribe() { throw new System.NotImplementedException(); }

		// RVA: 0x47EEF94 Offset: 0x47EEF94 VA: 0x47EEF94
		private void Unsubscribe() { throw new System.NotImplementedException(); }

		// RVA: 0x47EF0E8 Offset: 0x47EF0E8 VA: 0x47EF0E8
		private void HandleRibbonChanged(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x47EF0EC Offset: 0x47EF0EC VA: 0x47EF0EC
		private void HandleRibbonsChanged() { throw new System.NotImplementedException(); }

		// RVA: 0x47EF1B4 Offset: 0x47EF1B4 VA: 0x47EF1B4
		private void OnDisable() { throw new System.NotImplementedException(); }

		// RVA: 0x47EF234 Offset: 0x47EF234 VA: 0x47EF234
		private void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x47EF2A0 Offset: 0x47EF2A0 VA: 0x47EF2A0
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x47EF2A8 Offset: 0x47EF2A8 VA: 0x47EF2A8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
