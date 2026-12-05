namespace BitLife.UI.Managers
{
	public class UIBackButtonManager : MonoBehaviour // TypeDefIndex: 6963
	{
		// Fields
		public static UIBackButtonManager Inst; // 0x0
		private const float TABLET_WIDTH = 433;
		private const float BOTTOM = -96;
		private const float ANIM_DUR = 0.35;
		internal const string TakeoverBreadcrumbSeparator = "**";
		private List<string> masterBreadcrumbs; // 0x20
		private bool isRestoringList; // 0x28
		private long restoreAttemptGeneration; // 0x30
		private bool isShowing; // 0x38
		public bool recordedBreadcrumbs; // 0x39
		[SerializeField]
		private CandyButton backButton; // 0x40

		// Properties
		public bool IsShowing { get; }

		// Methods

		// RVA: 0x46B7400 Offset: 0x46B7400 VA: 0x46B7400
		public bool get_IsShowing() { throw new System.NotImplementedException(); }


		// RVA: 0x46B7408 Offset: 0x46B7408 VA: 0x46B7408
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x46B7460 Offset: 0x46B7460 VA: 0x46B7460
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x46B7580 Offset: 0x46B7580 VA: 0x46B7580
		public void UpdateTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x46B7724 Offset: 0x46B7724 VA: 0x46B7724
		private void BackButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x46B772C Offset: 0x46B772C VA: 0x46B772C
		public bool ShouldShowBackButton() { throw new System.NotImplementedException(); }


		// RVA: 0x46B7728 Offset: 0x46B7728 VA: 0x46B7728
		public void RestoreList() { throw new System.NotImplementedException(); }


		// RVA: 0x46B7E14 Offset: 0x46B7E14 VA: 0x46B7E14
		public bool TryRestoreList() { throw new System.NotImplementedException(); }


		// RVA: 0x46B8828 Offset: 0x46B8828 VA: 0x46B8828
		private bool IsCurrentRestoreAttempt(long restoreAttempt) { throw new System.NotImplementedException(); }


		// RVA: 0x46B84DC Offset: 0x46B84DC VA: 0x46B84DC
		private static List ResolveRootList(LifeInterface lifeInterface, string breadcrumb) { throw new System.NotImplementedException(); }


		// RVA: 0x46B884C Offset: 0x46B884C VA: 0x46B884C
		private void ContinueRestoreAfterListShown(long restoreAttempt, List baseList, List<string> breadcrumbsToRestore, List<string> savedBreadcrumbs) { throw new System.NotImplementedException(); }


		// RVA: 0x46BA0A4 Offset: 0x46BA0A4 VA: 0x46BA0A4
		private void CompleteRestore(long restoreAttempt, bool restoredComplete, List<string> savedBreadcrumbs) { throw new System.NotImplementedException(); }


		// RVA: 0x46BA1D0 Offset: 0x46BA1D0 VA: 0x46BA1D0
		public string GetIndexAppendedBreadcrumb(string breadcrumb, int index) { throw new System.NotImplementedException(); }


		// RVA: 0x46B7C64 Offset: 0x46B7C64 VA: 0x46B7C64
		private string GetBreadcrumbStrippedOfIndex(string breadcrumb) { throw new System.NotImplementedException(); }


		// RVA: 0x46BA2D4 Offset: 0x46BA2D4 VA: 0x46BA2D4
		private int GetIndexOfBreadcrumb(string breadcrumb) { throw new System.NotImplementedException(); }


		// RVA: 0x46BA25C Offset: 0x46BA25C VA: 0x46BA25C
		private int BreadcrumbSeparatorIndex(string breadcrumb) { throw new System.NotImplementedException(); }


		// RVA: 0x46BA39C Offset: 0x46BA39C VA: 0x46BA39C
		private string BreadcrumbIndexSeparator() { throw new System.NotImplementedException(); }


		// RVA: 0x46BA254 Offset: 0x46BA254 VA: 0x46BA254
		private bool AdvancedBackButtonModeActive() { throw new System.NotImplementedException(); }


		// RVA: 0x46BA3E0 Offset: 0x46BA3E0 VA: 0x46BA3E0
		private bool BreadcrumbMatched(string theBreadcrumb, ListItem theItem, List theParentList, int theIndex, List resolvedList) { throw new System.NotImplementedException(); }


		// RVA: 0x46BA544 Offset: 0x46BA544 VA: 0x46BA544
		private static bool HasCompetingBreadcrumbMatch(string strippedBreadcrumb, ListItem candidate, List parentList) { throw new System.NotImplementedException(); }


		// RVA: 0x46BA900 Offset: 0x46BA900 VA: 0x46BA900
		private bool ShouldSkipDeferredCandidateBeforeResolution(string breadcrumb, ListItem candidate, List parentList, int candidateIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x46BA8A0 Offset: 0x46BA8A0 VA: 0x46BA8A0
		private static bool HasRestorableListTarget(ListItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x46BA9E4 Offset: 0x46BA9E4 VA: 0x46BA9E4
		private static bool TryResolveRestorableList(ListItem item, out List list, out bool isTakeoverList) { throw new System.NotImplementedException(); }


		// RVA: 0x46B8A14 Offset: 0x46B8A14 VA: 0x46B8A14
		private void ShowSubListForListWithBreadcrumbs(long restoreAttempt, List parentList, List<string> breadcrumbs, Action<bool> onComplete) { throw new System.NotImplementedException(); }


		// RVA: 0x46B7D08 Offset: 0x46B7D08 VA: 0x46B7D08
		private List<string> ExtractBreadcrumbsFromTakeoverListBreadcrumb(string breadcrumb) { throw new System.NotImplementedException(); }


		// RVA: 0x46BAA88 Offset: 0x46BAA88 VA: 0x46BAA88
		public bool GetIsRestoringList() { throw new System.NotImplementedException(); }


		// RVA: 0x46BAA90 Offset: 0x46BAA90 VA: 0x46BAA90
		public void UpdateBackButtonState(bool shouldAnimate) { throw new System.NotImplementedException(); }


		// RVA: 0x46BAFF4 Offset: 0x46BAFF4 VA: 0x46BAFF4
		public void InsertBreadcrumb(int positionIndex, string breadcrumb, int indexInParentList = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x46BB12C Offset: 0x46BB12C VA: 0x46BB12C
		public void AddBreadcrumb(List list, int indexInParentList = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x46BB2A8 Offset: 0x46BB2A8 VA: 0x46BB2A8
		public void RecordBreadcrumbBeforeDismiss(List list, int indexInParentList = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x46BB64C Offset: 0x46BB64C VA: 0x46BB64C
		public void AddCustomBreadcrumbString(string breadcrumbString) { throw new System.NotImplementedException(); }


		// RVA: 0x46BB76C Offset: 0x46BB76C VA: 0x46BB76C
		public void RemoveBreadcrumb(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x46BB948 Offset: 0x46BB948 VA: 0x46BB948
		public List<string> CurrentBreadcrumbListCopy() { throw new System.NotImplementedException(); }


		// RVA: 0x46BB9C8 Offset: 0x46BB9C8 VA: 0x46BB9C8
		public void OverrideBreadcrumbList(List<string> newBreadcrumbList) { throw new System.NotImplementedException(); }


		// RVA: 0x46BBA84 Offset: 0x46BBA84 VA: 0x46BBA84
		public void RemoveLastBreadcrumb() { throw new System.NotImplementedException(); }


		// RVA: 0x46BBB04 Offset: 0x46BBB04 VA: 0x46BBB04
		public bool TryRemoveLastBreadcrumb() { throw new System.NotImplementedException(); }


		// RVA: 0x46B83BC Offset: 0x46B83BC VA: 0x46B83BC
		private void UpdateBackButtonStateIfReady(bool shouldAnimate) { throw new System.NotImplementedException(); }


		// RVA: 0x46BBB90 Offset: 0x46BBB90 VA: 0x46BBB90
		public void ResetBackButton(bool shouldAnimate) { throw new System.NotImplementedException(); }


		// RVA: 0x46B7640 Offset: 0x46B7640 VA: 0x46B7640
		private void SetupText() { throw new System.NotImplementedException(); }


		// RVA: 0x46BAB1C Offset: 0x46BAB1C VA: 0x46BAB1C
		private void Reveal(bool isAnimated = True) { throw new System.NotImplementedException(); }

		// RVA: 0x46BAD98 Offset: 0x46BAD98 VA: 0x46BAD98
		public void Hide(bool isAnimated = True) { throw new System.NotImplementedException(); }

		// RVA: 0x46BBC84 Offset: 0x46BBC84 VA: 0x46BBC84
		private void SetIsShowingFalse() { throw new System.NotImplementedException(); }


		// RVA: 0x46BBCB8 Offset: 0x46BBCB8 VA: 0x46BBCB8
		private void SetIsShowingTrue() { throw new System.NotImplementedException(); }


		// RVA: 0x46BBCC4 Offset: 0x46BBCC4 VA: 0x46BBCC4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
