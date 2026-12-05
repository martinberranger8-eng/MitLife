namespace BitLife.UI.Containers
{
	public class UILifeLog : MonoBehaviour // TypeDefIndex: 7230
	{
		// Fields
		private const float NEW_ENTRY_BOUNCE_DURATION = 0.2;
		private const float AVENIR_FONT_TO_PIXEL_MULTIPLIER = 1.225;
		private const float BOTTOM_SPACE_FOR_MULTIPURPOSE_BUTTON = 120;
		private const float END_SPACE_LINE_HEIGHT_MULTIPLIER = 3;
		private const float NAV_BAR_HEIGHT = 153;
		private const float HERO_BAR_HEIGHT = 153;
		private const float TOOL_BAR_HEIGHT = 252;
		private const float STATS_AREA_HEIGHT = 520;
		private const float AD_BANNER_HEIGHT = 190;
		private const float CULL_LOG_WAIT_TIME_ALLOTED = 3;
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private UIScenarioManager candyObjectManager; // 0x28
		[SerializeField]
		private CandyScroller logCandyScroller; // 0x30
		[SerializeField]
		private RectTransform contentRect; // 0x38
		[SerializeField]
		private VerticalLayoutGroup contentLayoutGroup; // 0x40
		[SerializeField]
		private GameObject log; // 0x48
		[SerializeField]
		private RectTransform TopSpacer; // 0x50
		[SerializeField]
		private RectTransform BottomSpacer; // 0x58
		[SerializeField]
		private RectTransform EndSpace; // 0x60
		[SerializeField]
		private AccessibleUIGroupRoot uapGroup; // 0x68
		private List<string> ages; // 0x70
		private int currentAge; // 0x78
		private float totalHeight; // 0x7C
		private float bottomSpacerHeight; // 0x80
		private List<float> entryHeights; // 0x88
		private List<UIPoolObject> poolObjects; // 0x90
		private int eventIndex; // 0x98
		private List<CandyTextOptions> entryOptionsList; // 0xA0
		private List<CandyText> poolObjectsCandyText; // 0xA8
		private List<AccessibleLabel> poolObjectsLabels; // 0xB0
		private readonly List<int> currentlyShowingLogEntryIndices; // 0xB8
		private readonly List<int> usedPoolObjectIndices; // 0xC0
		private readonly List<int> freePoolObjectIndices; // 0xC8
		private int topEntryIndexVisibleInView; // 0xD0
		private int bottomEntryIndexVisibleInView; // 0xD4
		private List<int> ageToEventLookUp; // 0xD8
		private float TopTop; // 0xE0
		private float TopBottom; // 0xE4
		private float BottomTop; // 0xE8
		private float BottomBottom; // 0xEC
		private float logWidth; // 0xF0
		private bool isInitiated; // 0xF4
		private Coroutine animateScroll; // 0xF8
		private int endOfBirthEventsIndex; // 0x100
		private Coroutine cullingLifeLog; // 0x108
		private bool forceCullEvenThoughLogWindowHeightDoesNotMatchExpected; // 0x110
		private string ageKey; // 0x118
		private string yearKey; // 0x120
		private string yearsKey; // 0x128
		private string monthKey; // 0x130
		private string monthsKey; // 0x138

		// Properties
		public AccessibleUIGroupRoot UAPGroup { get; }
		public bool IsInitiated { get; }

		// Methods

		// RVA: 0x4849ECC Offset: 0x4849ECC VA: 0x4849ECC
		public AccessibleUIGroupRoot get_UAPGroup() { throw new System.NotImplementedException(); }


		// RVA: 0x4849ED4 Offset: 0x4849ED4 VA: 0x4849ED4
		public bool get_IsInitiated() { throw new System.NotImplementedException(); }


		// RVA: 0x4849EDC Offset: 0x4849EDC VA: 0x4849EDC
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4849EE4 Offset: 0x4849EE4 VA: 0x4849EE4
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x484A048 Offset: 0x484A048 VA: 0x484A048
		public IEnumerator Start() { throw new System.NotImplementedException(); }


		// RVA: 0x484A0BC Offset: 0x484A0BC VA: 0x484A0BC
		public void ConstructLog(ArrayList eventArray, ArrayList intraYearArray, int startAge = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x484B314 Offset: 0x484B314 VA: 0x484B314
		public string GetLastLogEntry() { throw new System.NotImplementedException(); }


		// RVA: 0x484B40C Offset: 0x484B40C VA: 0x484B40C
		public void SelectLastLogEntry() { throw new System.NotImplementedException(); }


		// RVA: 0x484B53C Offset: 0x484B53C VA: 0x484B53C
		public void ScrollCheckForBlindUserControls(bool isScrollingUp) { throw new System.NotImplementedException(); }


		// RVA: 0x484BAD4 Offset: 0x484BAD4 VA: 0x484BAD4
		private int GetSiblingIndexOfLogEntryIndex(int logEntryIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x4849FDC Offset: 0x4849FDC VA: 0x4849FDC
		private IEnumerator AddOnScrollListener() { throw new System.NotImplementedException(); }


		// RVA: 0x484BC58 Offset: 0x484BC58 VA: 0x484BC58
		public float GetLifeLogBirthEntriesHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x484BD24 Offset: 0x484BD24 VA: 0x484BD24
		public void AddToCurrentYear(string newEvent) { throw new System.NotImplementedException(); }


		// RVA: 0x484D3C8 Offset: 0x484D3C8 VA: 0x484D3C8
		public void AddYearToLog(LifeLogIntraYear intraYear) { throw new System.NotImplementedException(); }


		// RVA: 0x484C2D4 Offset: 0x484C2D4 VA: 0x484C2D4
		private void AddYear(LifeLogIntraYear intraYear) { throw new System.NotImplementedException(); }


		// RVA: 0x484D458 Offset: 0x484D458 VA: 0x484D458
		public bool ShouldShowMultiPurposeButton() { throw new System.NotImplementedException(); }


		// RVA: 0x484D4B8 Offset: 0x484D4B8 VA: 0x484D4B8
		public void UpdateLifeLogTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x484D4BC Offset: 0x484D4BC VA: 0x484D4BC
		private void UpdateTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x484D660 Offset: 0x484D660 VA: 0x484D660
		public void UpdateLifeLogTextSize() { throw new System.NotImplementedException(); }


		// RVA: 0x484D740 Offset: 0x484D740 VA: 0x484D740
		private void RecordAllNewEntryHeights() { throw new System.NotImplementedException(); }


		// RVA: 0x484AC30 Offset: 0x484AC30 VA: 0x484AC30
		public void ScrollToBottom(bool isAnimated) { throw new System.NotImplementedException(); }


		// RVA: 0x484DAAC Offset: 0x484DAAC VA: 0x484DAAC
		private IEnumerator AnimateToContentPosition(bool isAnimated) { throw new System.NotImplementedException(); }


		// RVA: 0x484D9FC Offset: 0x484D9FC VA: 0x484D9FC
		private void ScrollToPosition(float percentValue) { throw new System.NotImplementedException(); }


		// RVA: 0x484BA00 Offset: 0x484BA00 VA: 0x484BA00
		private void AddToScrollPosition(float pixels) { throw new System.NotImplementedException(); }


		// RVA: 0x484A2D8 Offset: 0x484A2D8 VA: 0x484A2D8
		private void BuildAgeArray(int startAge, int eventCount, ArrayList intraYearArray) { throw new System.NotImplementedException(); }


		// RVA: 0x484AB58 Offset: 0x484AB58 VA: 0x484AB58
		private void BuildLogEntryPool(ArrayList eventArray) { throw new System.NotImplementedException(); }


		// RVA: 0x484DB28 Offset: 0x484DB28 VA: 0x484DB28
		private void FillLogEntryPool() { throw new System.NotImplementedException(); }


		// RVA: 0x484EAE4 Offset: 0x484EAE4 VA: 0x484EAE4
		private void AddPoolObject() { throw new System.NotImplementedException(); }


		// RVA: 0x484E044 Offset: 0x484E044 VA: 0x484E044
		private void RecordAllEntryHeightsAndStrings(ArrayList eventArray) { throw new System.NotImplementedException(); }


		// RVA: 0x484F220 Offset: 0x484F220 VA: 0x484F220
		private void StopScrolling() { throw new System.NotImplementedException(); }


		// RVA: 0x484ACB4 Offset: 0x484ACB4 VA: 0x484ACB4
		private bool CullLifeLog() { throw new System.NotImplementedException(); }


		// RVA: 0x484F250 Offset: 0x484F250 VA: 0x484F250
		private void OnScroll(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x484D31C Offset: 0x484D31C VA: 0x484D31C
		private int GetFontSize() { throw new System.NotImplementedException(); }


		// RVA: 0x484F16C Offset: 0x484F16C VA: 0x484F16C
		private void AddFreePoolObjectIndex(int i) { throw new System.NotImplementedException(); }


		// RVA: 0x484F368 Offset: 0x484F368 VA: 0x484F368
		private void RemoveFreePoolObjectIndex(int i) { throw new System.NotImplementedException(); }


		// RVA: 0x484F3CC Offset: 0x484F3CC VA: 0x484F3CC
		private void AddUsedPoolObjectIndex(int i, bool addToTop = False) { throw new System.NotImplementedException(); }

		// RVA: 0x484F4BC Offset: 0x484F4BC VA: 0x484F4BC
		private void RemoveUsedPoolObjectIndex(int i) { throw new System.NotImplementedException(); }


		// RVA: 0x484F520 Offset: 0x484F520 VA: 0x484F520
		private void AddIndexToCurrenltyShowingLogEntryIndices(int i, bool addToTop = False) { throw new System.NotImplementedException(); }

		// RVA: 0x484F610 Offset: 0x484F610 VA: 0x484F610
		private void RemoveIndexFromCurrenltyShowingLogEntryIndices(int i) { throw new System.NotImplementedException(); }


		// RVA: 0x484F674 Offset: 0x484F674 VA: 0x484F674
		private void ScrollTask_RemoveTop() { throw new System.NotImplementedException(); }


		// RVA: 0x484F8E8 Offset: 0x484F8E8 VA: 0x484F8E8
		private void ScrollTask_AddTop() { throw new System.NotImplementedException(); }


		// RVA: 0x484FB2C Offset: 0x484FB2C VA: 0x484FB2C
		private void ScrollTask_RemoveBottom() { throw new System.NotImplementedException(); }


		// RVA: 0x484FD94 Offset: 0x484FD94 VA: 0x484FD94
		private void ScrollTask_AddBottom() { throw new System.NotImplementedException(); }


		// RVA: 0x48500A4 Offset: 0x48500A4 VA: 0x48500A4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
