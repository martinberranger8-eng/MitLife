namespace BitLife.UI.Containers
{
	public class UIListContainer : MonoBehaviour // TypeDefIndex: 7254
	{
		// Fields
		private const float HIDE_DURATION = 0.17;
		private const float SHOW_DURATION = 0.3;
		private const float LIST_SHUFFLE_DURATION = 0.3;
		private const float TITLE_FADE_OUT_DURATION = 0.2;
		private const float TOOLBAR_BIG_BUTTON_SPACE = 100;
		private const float NEW_TITLE_SPACE = 60;
		private const float UNSCALED_LOCAL_HEIGHT_OF_LIST_TOPBAR = 153;
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private CandyText title; // 0x28
		[SerializeField]
		private CandyText shuffleTitle; // 0x30
		[SerializeField]
		private CandyImage titleBackground; // 0x38
		[SerializeField]
		private RectTransform titleAnimationGroup; // 0x40
		[SerializeField]
		private RectTransform shuffleTitleAnimationGroup; // 0x48
		[SerializeField]
		private CandyImage bottomBorder; // 0x50
		[SerializeField]
		private CandyButton navigationButton; // 0x58
		[SerializeField]
		private AccessibleCandyButton navigationButtonUAP; // 0x60
		[SerializeField]
		private CandyButton questionButton; // 0x68
		[SerializeField]
		private CandyImage background; // 0x70
		[SerializeField]
		private CandyText versionWatermark; // 0x78
		[SerializeField]
		private AccessibleUIGroupRoot uapGroupRoot; // 0x80
		[SerializeField]
		private UIHeroBar heroBar; // 0x88
		[SerializeField]
		private UINavBar navBar; // 0x90
		[SerializeField]
		private RectTransform listTopBar; // 0x98
		[SerializeField]
		private UIManager uiManager; // 0xA0
		[SerializeField]
		private RectTransform listHorizontalGroup; // 0xA8
		[SerializeField]
		private UIListManager listManager; // 0xB0
		[SerializeField]
		private UIList listTemplate; // 0xB8
		private List<UIList> lists; // 0xC0
		private List<int> indexPath; // 0xC8
		private float bottomY; // 0xD0
		private RectTransform currentListRect; // 0xD8
		private bool isShowing; // 0xE0
		[CompilerGenerated]
		private int <Type>k__BackingField; // 0xE4
		[SerializeField]
		private bool isMenuList; // 0xE8
		private int theme; // 0xEC
		private Color titleTop; // 0xF0
		private Color titleBottom; // 0x100
		private GameObject dailyRewardCatalogBalance; // 0x110
		private Vector2 dailyRewardTitleOffsetMin; // 0x118
		private Vector2 dailyRewardTitleOffsetMax; // 0x120
		private bool dailyRewardTitleAdjusted; // 0x128
		private int currentList; // 0x12C
		private GameObject seasonsShopButton; // 0x130
		private Vector2 titleOffsetMin; // 0x138
		private Vector2 titleOffsetMax; // 0x140
		private Vector2 titleOffsetMinMod; // 0x148
		private Vector2 titleOffsetMaxMod; // 0x150

		// Properties
		public int Type { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x486FFA0 Offset: 0x486FFA0 VA: 0x486FFA0
		public int get_Type() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x486FFA8 Offset: 0x486FFA8 VA: 0x486FFA8
		public void set_Type(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x486FFB0 Offset: 0x486FFB0 VA: 0x486FFB0
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x486FFB8 Offset: 0x486FFB8 VA: 0x486FFB8
		public List<UIList> GetLists() { throw new System.NotImplementedException(); }


		// RVA: 0x486FFC0 Offset: 0x486FFC0 VA: 0x486FFC0
		public List GetCurrentList() { throw new System.NotImplementedException(); }


		// RVA: 0x487004C Offset: 0x487004C VA: 0x487004C
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x487038C Offset: 0x487038C VA: 0x487038C
		public void SetDoStockMarketUpdate(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x4870488 Offset: 0x4870488 VA: 0x4870488
		public void SetDoPortfolioUpdate(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x487029C Offset: 0x487029C VA: 0x487029C
		public void UpdateScale() { throw new System.NotImplementedException(); }


		// RVA: 0x4870148 Offset: 0x4870148 VA: 0x4870148
		public void Reset() { throw new System.NotImplementedException(); }


		// RVA: 0x48708B4 Offset: 0x48708B4 VA: 0x48708B4
		public string GetCurrentListTitle() { throw new System.NotImplementedException(); }


		// RVA: 0x4870930 Offset: 0x4870930 VA: 0x4870930
		public int GetNumberOfListsInExistence() { throw new System.NotImplementedException(); }


		// RVA: 0x487097C Offset: 0x487097C VA: 0x487097C
		public List<UIList> GetAllLists() { throw new System.NotImplementedException(); }


		// RVA: 0x4870984 Offset: 0x4870984 VA: 0x4870984
		public int GetCurrentListSortState() { throw new System.NotImplementedException(); }


		// RVA: 0x4870A10 Offset: 0x4870A10 VA: 0x4870A10
		public void UpdateList(List data, bool doParentListItemUpdate = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4870CA8 Offset: 0x4870CA8 VA: 0x4870CA8
		public void UpdateListItemsForBitizenship() { throw new System.NotImplementedException(); }


		// RVA: 0x4870D08 Offset: 0x4870D08 VA: 0x4870D08
		public void UpdateListsForListItemsContainingEmojiAndTitle(string emojiString, string titleString, float barValue = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x48710F0 Offset: 0x48710F0 VA: 0x48710F0
		public void UpdateSubTitleForListsForListItemsContainingTitle(string titleString, string newSubTitle) { throw new System.NotImplementedException(); }


		// RVA: 0x487138C Offset: 0x487138C VA: 0x487138C
		private IEnumerator LerpColor(CandyImage image, Color fromColor, Color toColor) { throw new System.NotImplementedException(); }


		// RVA: 0x487147C Offset: 0x487147C VA: 0x487147C
		private IEnumerator SetColorAfterDelay(CandyImage image, Color toColor, float delay) { throw new System.NotImplementedException(); }


		// RVA: 0x487154C Offset: 0x487154C VA: 0x487154C
		private void SetupHeaderAndColors(List data, Color headerColor, bool isAnimated = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4872CDC Offset: 0x4872CDC VA: 0x4872CDC
		public void SetupListContainer(List data, Color headerColor, int parentListItemIndex = -1, int sortCategory = 0, bool isAnimated = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4873528 Offset: 0x4873528 VA: 0x4873528
		public void ShowDailyRewardCatalogBalance(long balance) { throw new System.NotImplementedException(); }


		// RVA: 0x487218C Offset: 0x487218C VA: 0x487218C
		private void ApplyDailyRewardCatalogBalance(long balance) { throw new System.NotImplementedException(); }


		// RVA: 0x4870750 Offset: 0x4870750 VA: 0x4870750
		private void ResetDailyRewardCatalogHeader() { throw new System.NotImplementedException(); }


		// RVA: 0x4873660 Offset: 0x4873660 VA: 0x4873660
		public void ShowSeasonsShopButton(string resourceName, Vector2 titleOffsetMinMod, Vector2 titleOffsetMaxMod) { throw new System.NotImplementedException(); }


		// RVA: 0x48705B4 Offset: 0x48705B4 VA: 0x48705B4
		private void SetupSeasonsShopButton(bool active) { throw new System.NotImplementedException(); }


		// RVA: 0x487337C Offset: 0x487337C VA: 0x487337C
		private void ShuffleListForwardHandler(List data, bool isAnimated) { throw new System.NotImplementedException(); }


		// RVA: 0x4873C28 Offset: 0x4873C28 VA: 0x4873C28
		private void ShuffleListBackHandler() { throw new System.NotImplementedException(); }


		// RVA: 0x48741D4 Offset: 0x48741D4 VA: 0x48741D4
		private void QuestionOnClick() { throw new System.NotImplementedException(); }


		// RVA: 0x48742E0 Offset: 0x48742E0 VA: 0x48742E0
		public void ShowListAlertCustomPeople(Action<int> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x48743A8 Offset: 0x48743A8 VA: 0x48743A8
		private void ShowListAlertCareers(Action<int> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x48744E4 Offset: 0x48744E4 VA: 0x48744E4
		private void ShowListAlertLeaderboards(Action<int> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x48745AC Offset: 0x48745AC VA: 0x48745AC
		private void ShowListAlertAccessories(Action<int> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4874674 Offset: 0x4874674 VA: 0x4874674
		private void ShowListAlertSavedLives() { throw new System.NotImplementedException(); }


		// RVA: 0x4874680 Offset: 0x4874680 VA: 0x4874680
		public void UpdateNavigationButton() { throw new System.NotImplementedException(); }


		// RVA: 0x4873340 Offset: 0x4873340 VA: 0x4873340
		public void UpdateNavigationButtonOrExculsion(bool ExcludeNavigationButton) { throw new System.NotImplementedException(); }


		// RVA: 0x4870584 Offset: 0x4870584 VA: 0x4870584
		private void SetupNavFor_Nothing() { throw new System.NotImplementedException(); }


		// RVA: 0x487471C Offset: 0x487471C VA: 0x487471C
		private void SetupNavFor_ByCount() { throw new System.NotImplementedException(); }


		// RVA: 0x4874A00 Offset: 0x4874A00 VA: 0x4874A00
		public void DismissAllLists() { throw new System.NotImplementedException(); }


		// RVA: 0x4874A08 Offset: 0x4874A08 VA: 0x4874A08
		public void DismissAllLists(bool recordBreadcrumbs) { throw new System.NotImplementedException(); }


		// RVA: 0x4874C30 Offset: 0x4874C30 VA: 0x4874C30
		public void RemoveList() { throw new System.NotImplementedException(); }


		// RVA: 0x487502C Offset: 0x487502C VA: 0x487502C
		private void DeleteSubList() { throw new System.NotImplementedException(); }


		// RVA: 0x4874B6C Offset: 0x4874B6C VA: 0x4874B6C
		private static void RecordBreadcrumbBeforeDismiss(UIList listBeingRemoved) { throw new System.NotImplementedException(); }


		// RVA: 0x4875130 Offset: 0x4875130 VA: 0x4875130
		private void ResetHorizGroupSize() { throw new System.NotImplementedException(); }


		// RVA: 0x4873FA8 Offset: 0x4873FA8 VA: 0x4873FA8
		public void ShuffleListBack() { throw new System.NotImplementedException(); }


		// RVA: 0x4873AE0 Offset: 0x4873AE0 VA: 0x4873AE0
		private void ShuffleListForwardImmediately() { throw new System.NotImplementedException(); }


		// RVA: 0x487394C Offset: 0x487394C VA: 0x487394C
		public void ShuffleListForward() { throw new System.NotImplementedException(); }


		// RVA: 0x4875630 Offset: 0x4875630 VA: 0x4875630
		private IEnumerator ShuffleTitleForwardAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x4875490 Offset: 0x4875490 VA: 0x4875490
		private IEnumerator ShuffleTitleBackAnimation(Color oldTitleColor) { throw new System.NotImplementedException(); }


		// RVA: 0x4875228 Offset: 0x4875228 VA: 0x4875228
		public void UpdateQuestionMark(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4875524 Offset: 0x4875524 VA: 0x4875524
		private IEnumerator ShuffleListBackAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x487569C Offset: 0x487569C VA: 0x487569C
		private IEnumerator ShuffleListForwardAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x48734B4 Offset: 0x48734B4 VA: 0x48734B4
		private void UAP_SelectFirstListItem(int index = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x48757B8 Offset: 0x48757B8 VA: 0x48757B8
		private IEnumerator UAP_SelectFirstItemAfterUnityUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x4875590 Offset: 0x4875590 VA: 0x4875590
		private void ShuffleListForwardNoAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x4875850 Offset: 0x4875850 VA: 0x4875850
		public IEnumerator ShowListPanel(float topSpace, bool isHidingNavBar) { throw new System.NotImplementedException(); }


		// RVA: 0x48758F0 Offset: 0x48758F0 VA: 0x48758F0
		public void ShowListPanelImmediately(float topSpace, bool isHidingNavBar) { throw new System.NotImplementedException(); }


		// RVA: 0x4875A64 Offset: 0x4875A64 VA: 0x4875A64
		public IEnumerator HideListPanel(float topSpace, bool isHidingNavBar, float duration = 0.3) { throw new System.NotImplementedException(); }

		// RVA: 0x4875B14 Offset: 0x4875B14 VA: 0x4875B14
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
