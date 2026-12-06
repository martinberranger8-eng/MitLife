namespace BitLife.UI.Managers
{
	public class UIListManager : MonoBehaviour // TypeDefIndex: 7021
	{
		// Fields
		private const float HIDE_DURATION = 0.17;
		private const float TOOLBAR_BIG_BUTTON_SPACE = 100;
		private const float LIST_PRESENTATION_TIMEOUT_SECONDS = 60;
		[CompilerGenerated]
		private static UIListManager <Instance>k__BackingField; // 0x0
		[SerializeField]
		private RectTransform lowerPanelAnimationGroup; // 0x20
		[SerializeField]
		private CandyImage lowerPanelBackground; // 0x28
		[SerializeField]
		private UIListContainer normalListContainer; // 0x30
		[SerializeField]
		private UIListContainer menuListContainer; // 0x38
		[SerializeField]
		private CandyButton listDismissButton; // 0x40
		[SerializeField]
		private CandyImage safeBottom; // 0x48
		[SerializeField]
		private AccessibleUIGroupRoot menuListAccessibleUIGroupRoot; // 0x50
		[SerializeField]
		private AccessibleUIGroupRoot normalListAccessibleUIGroupRoot; // 0x58
		[SerializeField]
		private AccessibleUIGroupRoot tooblarUIGroupRoot; // 0x60
		[SerializeField]
		private AccessibleUIGroupRoot multiPurposeUIGroupRoot; // 0x68
		[SerializeField]
		private GameObject ageUpGameObject; // 0x70
		private UIListContainer currentContainer; // 0x78
		private bool isShowingList; // 0x80
		private bool isShowingLowerPanel; // 0x81
		private float heroBarHeight; // 0x84
		[CompilerGenerated]
		private List<string> <ListBreadcrumb>k__BackingField; // 0x88
		private int translationGeneration; // 0x90

		// Properties
		public static UIListManager Instance { get; set; }
		public UIListContainer CurrentContainer { get; }
		public List<string> ListBreadcrumb { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x47B26B8 Offset: 0x47B26B8 VA: 0x47B26B8
		public static UIListManager get_Instance() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x47B2704 Offset: 0x47B2704 VA: 0x47B2704
		private static void set_Instance(UIListManager value) { throw new System.NotImplementedException(); }


		// RVA: 0x47B275C Offset: 0x47B275C VA: 0x47B275C
		public UIListContainer get_CurrentContainer() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x47B2764 Offset: 0x47B2764 VA: 0x47B2764
		public List<string> get_ListBreadcrumb() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x47B276C Offset: 0x47B276C VA: 0x47B276C
		private void set_ListBreadcrumb(List<string> value) { throw new System.NotImplementedException(); }


		// RVA: 0x47B2774 Offset: 0x47B2774 VA: 0x47B2774
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47B2788 Offset: 0x47B2788 VA: 0x47B2788
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x47B27E0 Offset: 0x47B27E0 VA: 0x47B27E0
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x47B2A28 Offset: 0x47B2A28 VA: 0x47B2A28
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x47B2944 Offset: 0x47B2944 VA: 0x47B2944
		public void SetThemeColors() { throw new System.NotImplementedException(); }


		// RVA: 0x47B2B24 Offset: 0x47B2B24 VA: 0x47B2B24
		public void SetDoStockMarketUpdate(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x47B2BE4 Offset: 0x47B2BE4 VA: 0x47B2BE4
		public void SetDoPortfolioUpdate(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x47B2CA4 Offset: 0x47B2CA4 VA: 0x47B2CA4
		private void DismissAllLists(bool recordBreadcrumbs = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47B3134 Offset: 0x47B3134 VA: 0x47B3134
		public bool IsShowingList() { throw new System.NotImplementedException(); }


		// RVA: 0x47B313C Offset: 0x47B313C VA: 0x47B313C
		public bool IsListOnScreenAndIsThatListOfMenuType() { throw new System.NotImplementedException(); }


		// RVA: 0x47B31FC Offset: 0x47B31FC VA: 0x47B31FC
		public void ShowList(List data, int parentListItemIndex = -1, int sortCategory = 0, bool isAnimated = True, Action<bool> onPresentationCompleted, Func<bool> canPresent) { throw new System.NotImplementedException(); }

		// RVA: 0x47B35CC Offset: 0x47B35CC VA: 0x47B35CC
		public void ReactivateCurrentContainerForAccessibility() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3560 Offset: 0x47B3560 VA: 0x47B3560
		private static IEnumerator WaitForListPresentationTimeout(Action onTimeout) { throw new System.NotImplementedException(); }


		// RVA: 0x47B37D8 Offset: 0x47B37D8 VA: 0x47B37D8
		private static void RunListPresentationIfAllowed(Action presentation, Action<bool> onPresentationCompleted, Func<bool> canPresent) { throw new System.NotImplementedException(); }


		// RVA: 0x47B3840 Offset: 0x47B3840 VA: 0x47B3840
		private static void RunListPresentation(Action presentation, Action<bool> onPresentationCompleted) { throw new System.NotImplementedException(); }


		// RVA: 0x47B39D8 Offset: 0x47B39D8 VA: 0x47B39D8
		public float GetLowerPanelHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3A64 Offset: 0x47B3A64 VA: 0x47B3A64
		public string GetCurrentListTitle() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3A80 Offset: 0x47B3A80 VA: 0x47B3A80
		public int GetNumberOfListsInExistence() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3A9C Offset: 0x47B3A9C VA: 0x47B3A9C
		public List<UIList> GetAllLists() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3AB8 Offset: 0x47B3AB8 VA: 0x47B3AB8
		public List GetCurrentList() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3ACC Offset: 0x47B3ACC VA: 0x47B3ACC
		public int GetCurrentListSortState() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3AE8 Offset: 0x47B3AE8 VA: 0x47B3AE8
		public void UpdateList(List data, bool doParentListItemUpdate) { throw new System.NotImplementedException(); }


		// RVA: 0x47B3B04 Offset: 0x47B3B04 VA: 0x47B3B04
		public void UpdateListItemsForBitizenship() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3B20 Offset: 0x47B3B20 VA: 0x47B3B20
		public void UpdateListsForListItemsContainingEmojiAndTitle(string emojiString, string titleString, float barValue = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x47B3C08 Offset: 0x47B3C08 VA: 0x47B3C08
		public void UpdateSubTitleForListsForListItemsContainingTitle(string titleString, string newSubTitle) { throw new System.NotImplementedException(); }


		// RVA: 0x47B3CDC Offset: 0x47B3CDC VA: 0x47B3CDC
		public void ShowListAlertCustomPeople() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3790 Offset: 0x47B3790 VA: 0x47B3790
		public int GetCurrentListType() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3CFC Offset: 0x47B3CFC VA: 0x47B3CFC
		public void GoToList(int type, bool isAnimated = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47B3FD4 Offset: 0x47B3FD4 VA: 0x47B3FD4
		public void RemoveList(int type, bool isAnimated = False) { throw new System.NotImplementedException(); }

		// RVA: 0x47B40D8 Offset: 0x47B40D8 VA: 0x47B40D8
		public void RemoveList(int type, bool isAnimated, bool recordBreadcrumbs) { throw new System.NotImplementedException(); }


		// RVA: 0x47B43AC Offset: 0x47B43AC VA: 0x47B43AC
		public void DismissAllListsAndShowList(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x47B4424 Offset: 0x47B4424 VA: 0x47B4424
		private IEnumerator DismissAllListsAndShowListCoroutine(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x47B3F20 Offset: 0x47B3F20 VA: 0x47B3F20
		private IEnumerator GoToMenuListAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3F8C Offset: 0x47B3F8C VA: 0x47B3F8C
		private void GoToMenuListImmediately() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3E14 Offset: 0x47B3E14 VA: 0x47B3E14
		private IEnumerator GoToNormalListAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x47B3E80 Offset: 0x47B3E80 VA: 0x47B3E80
		private void GoToNormalListImmediately() { throw new System.NotImplementedException(); }


		// RVA: 0x47B4250 Offset: 0x47B4250 VA: 0x47B4250
		private IEnumerator RemoveMenuListAnimation(bool recordBreadcrumbs = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47B41DC Offset: 0x47B41DC VA: 0x47B41DC
		private IEnumerator RemoveNormalListAnimation(bool recordBreadcrumbs = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47B45EC Offset: 0x47B45EC VA: 0x47B45EC
		private IEnumerator RemoveNormalListAnimationNoReturn() { throw new System.NotImplementedException(); }


		// RVA: 0x47B4338 Offset: 0x47B4338 VA: 0x47B4338
		private IEnumerator RemoveMenuListNoAnimation(bool recordBreadcrumbs = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47B42C4 Offset: 0x47B42C4 VA: 0x47B42C4
		private IEnumerator RemoveNormalListNoAnimation(bool recordBreadcrumbs = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47B46DC Offset: 0x47B46DC VA: 0x47B46DC
		private IEnumerator RemoveNormalListNoAnimationNoReturn() { throw new System.NotImplementedException(); }


		// RVA: 0x47B4774 Offset: 0x47B4774 VA: 0x47B4774
		public IEnumerator ShowLowerPanel(float duration = 0.17) { throw new System.NotImplementedException(); }

		// RVA: 0x47B4518 Offset: 0x47B4518 VA: 0x47B4518
		public IEnumerator HideLowerPanel(float duration = 0.17) { throw new System.NotImplementedException(); }

		// RVA: 0x47B4848 Offset: 0x47B4848 VA: 0x47B4848
		private IEnumerator ResetLifeLogPosToBottom() { throw new System.NotImplementedException(); }


		// RVA: 0x47B48D0 Offset: 0x47B48D0 VA: 0x47B48D0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
