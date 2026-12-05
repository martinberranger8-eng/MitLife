namespace BitLife.UI.Containers
{
	public class UIList : MonoBehaviour // TypeDefIndex: 7244
	{
		// Fields
		private const int NUMBER_OF_BLANKS = 3;
		private const int BANNER_HEADER_HEIGHT = 58;
		private const int STOCK_HEADER_HEIGHT = 69;
		private const int LEADERBOARD_HEADER_HEIGHT = 150;
		private const int MULTISORT_HEADER_HEIGHT = 200;
		private const char STOCK_UP = '\x25b2';
		private const char STOCK_DOWN = '\x25bc';
		private const float STOCK_UPDATE_PERIOD_DURATION = 5;
		private const float PORTFOLIO_UPDATE_PERIOD_DURATION = 5;
		[SerializeField]
		private Transform listItemParent; // 0x20
		[SerializeField]
		private CandyText parentListTitleCandyText; // 0x28
		private string parentListTitle; // 0x30
		public UIListManager listManager; // 0x38
		public UIScenarioManager scenarioManager; // 0x40
		public UIListItem listItem; // 0x48
		public UIListItem listItemWebshop; // 0x50
		[SerializeField]
		private UIListItem subHeader7Cat; // 0x58
		[SerializeField]
		private UIListItem subHeader4Cat; // 0x60
		[SerializeField]
		private UIListItem subHeaderBanner; // 0x68
		[SerializeField]
		private UIListItem subHeaderStock; // 0x70
		[SerializeField]
		private UIListItem secondarySubHeader; // 0x78
		[SerializeField]
		private ScrollRect scrollRect; // 0x80
		[SerializeField]
		private ConstraintScaleBgUI scale; // 0x88
		public List data; // 0x90
		private List<GameObject> listItemObjects; // 0x98
		public List<UIListItem> listItems; // 0xA0
		public int selectedSortState; // 0xA8
		public int parentListItemIndex; // 0xAC
		public bool beingDeleted; // 0xB0
		public AccessibleUIGroupRoot uapRoot; // 0xB8
		private Coroutine liveStockUpdate; // 0xC0
		public bool doStockUpdate; // 0xC8
		private Coroutine livePortfolioUpdate; // 0xD0
		public bool doPortfolioUpdate; // 0xD8
		private Coroutine createListItemsCoroutine; // 0xE0
		private bool creatingListItems; // 0xE8
		private bool pendingGenesisVariantRefresh; // 0xE9
		private bool retainedGenesisHideComplete; // 0xEA
		private int retainedGenesisHideEpoch; // 0xEC
		private bool retryingGenesisObjectPresentations; // 0xF0
		private bool refreshingGenesisVariants; // 0xF1
		private readonly Dictionary<ListItem, UIListItem> hiddenGenesisRows; // 0xF8
		private readonly Dictionary<ListItem, UIList.PendingGenesisObjectPresentation> pendingGenesisObjectPresentations; // 0x100

		// Properties
		public string Title { get; }

		// Methods

		// RVA: 0x48675B8 Offset: 0x48675B8 VA: 0x48675B8
		public string get_Title() { throw new System.NotImplementedException(); }


		// RVA: 0x48675D0 Offset: 0x48675D0 VA: 0x48675D0
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x4867748 Offset: 0x4867748 VA: 0x4867748
		private void QueueGenesisStateVariantRefresh() { throw new System.NotImplementedException(); }


		// RVA: 0x4867E4C Offset: 0x4867E4C VA: 0x4867E4C
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x4867760 Offset: 0x4867760 VA: 0x4867760
		private void RefreshGenesisStateVariants() { throw new System.NotImplementedException(); }


		// RVA: 0x4869A80 Offset: 0x4869A80 VA: 0x4869A80
		private UIListItem CreateGenesisVisibilityCell(ListItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x4869154 Offset: 0x4869154 VA: 0x4869154
		private void RefreshGenesisAuthoredVisibility(Func<ListItem, UIListItem> create) { throw new System.NotImplementedException(); }


		// RVA: 0x4869DA8 Offset: 0x4869DA8 VA: 0x4869DA8
		private void RefreshGenesisRetainedVisibility(Func<ListItem, UIListItem> create, Action<UIListItem, ListItem> rebind) { throw new System.NotImplementedException(); }


		// RVA: 0x48686C4 Offset: 0x48686C4 VA: 0x48686C4
		private bool TryHideGenesisRetainedObjects(out HashSet<ListItem> pendingHides) { throw new System.NotImplementedException(); }


		// RVA: 0x486A030 Offset: 0x486A030 VA: 0x486A030
		private bool TryApplyGenesisAuthoredVisibility(GenesisAuthoredListVisibility.Change change, Func<ListItem, UIListItem> create, Action<UIListItem, ListItem> rebind) { throw new System.NotImplementedException(); }


		// RVA: 0x4869264 Offset: 0x4869264 VA: 0x4869264
		private bool TryReplaceGenesisStateVariant(ListItem previous, ListItem replacement, Action<UIListItem, ListItem> rebind) { throw new System.NotImplementedException(); }


		// RVA: 0x486B430 Offset: 0x486B430 VA: 0x486B430
		internal void RefreshGenesisObjectPresentation(IEnumerable<ListItem> rows) { throw new System.NotImplementedException(); }


		// RVA: 0x486B6B4 Offset: 0x486B6B4 VA: 0x486B6B4
		private bool TryRefreshGenesisObjectPresentation(IEnumerable<ListItem> rows, Action<UIListItem, ListItem> rebind) { throw new System.NotImplementedException(); }


		// RVA: 0x486BE14 Offset: 0x486BE14 VA: 0x486BE14
		private void QueueGenesisObjectPresentations(IEnumerable<ListItem> rows, Action<UIListItem, ListItem> rebind) { throw new System.NotImplementedException(); }


		// RVA: 0x486C3B8 Offset: 0x486C3B8 VA: 0x486C3B8
		private void DiscardStaleGenesisObjectPresentations() { throw new System.NotImplementedException(); }


		// RVA: 0x4867ED0 Offset: 0x4867ED0 VA: 0x4867ED0
		private void RetryGenesisObjectPresentations() { throw new System.NotImplementedException(); }


		// RVA: 0x486B320 Offset: 0x486B320 VA: 0x486B320
		private static bool SupportsGenesisStateVariantRebind(ListItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x486C6A0 Offset: 0x486C6A0 VA: 0x486C6A0
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x486C828 Offset: 0x486C828 VA: 0x486C828
		public void BeginLivePortfolioUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x486C8A8 Offset: 0x486C8A8 VA: 0x486C8A8
		private IEnumerator LivePortfolioUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x486C940 Offset: 0x486C940 VA: 0x486C940
		public void BeginLiveStockUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x486C9C0 Offset: 0x486C9C0 VA: 0x486C9C0
		private IEnumerator LiveStockUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x486CA58 Offset: 0x486CA58 VA: 0x486CA58
		public void UpdateListItemsForBitizenship() { throw new System.NotImplementedException(); }


		// RVA: 0x486CAF0 Offset: 0x486CAF0 VA: 0x486CAF0
		public string GetBreadcrumb() { throw new System.NotImplementedException(); }


		// RVA: 0x4868C40 Offset: 0x4868C40 VA: 0x4868C40
		public void CreateList(List data, int parentListItemIndex = -1, int sortCategory = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x486DA5C Offset: 0x486DA5C VA: 0x486DA5C
		private IEnumerator CreateListItems(List data) { throw new System.NotImplementedException(); }


		// RVA: 0x486DAF8 Offset: 0x486DAF8 VA: 0x486DAF8
		private void CompleteListItemCreation() { throw new System.NotImplementedException(); }


		// RVA: 0x486D8D0 Offset: 0x486D8D0 VA: 0x486D8D0
		private void DestroyAllListItems() { throw new System.NotImplementedException(); }


		// RVA: 0x486DB14 Offset: 0x486DB14 VA: 0x486DB14
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x486DBE4 Offset: 0x486DBE4 VA: 0x486DBE4
		private bool <TryHideGenesisRetainedObjects>b__53_0(int index) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x486DD34 Offset: 0x486DD34 VA: 0x486DD34
		private bool <RefreshGenesisObjectPresentation>b__56_0(ListItem row) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x486DD64 Offset: 0x486DD64 VA: 0x486DD64
		private bool <RetryGenesisObjectPresentations>b__60_1(KeyValuePair<ListItem, UIList.PendingGenesisObjectPresentation> entry) { throw new System.NotImplementedException(); }

	}

}
