namespace Game.Seasons.Components
{
	public sealed class UIDailyRewardMultipleRewardsPopup : MonoBehaviour // TypeDefIndex: 8667
	{
		// Fields
		private const string ResourcePath = "daily-reward/DailyRewardMultipleRewardsPopup";
		private const float AutoScrollSeconds = 1;
		private const int VisibleRowCount = 2;
		[SerializeField]
		private ScrollRect rewardScroll; // 0x20
		[SerializeField]
		private RectTransform rewardContent; // 0x28
		[SerializeField]
		private GameObject rewardRowTemplate; // 0x30
		[SerializeField]
		private CandyButton gotItButton; // 0x38
		[SerializeField]
		private CandyButton closeButton; // 0x40
		[SerializeField]
		private TextMeshProUGUI descriptionText; // 0x48
		private static UIDailyRewardMultipleRewardsPopup activePopup; // 0x0
		private Action dismissed; // 0x50
		private Coroutine autoScroll; // 0x58
		private bool isAutomaticRecovery; // 0x60

		// Methods

		// RVA: 0x4A17510 Offset: 0x4A17510 VA: 0x4A17510
		public static bool Show(IReadOnlyList<DailyPendingRewardModel> rewards, Action onDismiss, bool automaticRecovery = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A18CD8 Offset: 0x4A18CD8 VA: 0x4A18CD8
		public static void CancelAutomaticRecovery() { throw new System.NotImplementedException(); }


		// RVA: 0x4A18EA4 Offset: 0x4A18EA4 VA: 0x4A18EA4
		public static string RewardLabel(DailyPendingRewardModel reward) { throw new System.NotImplementedException(); }


		// RVA: 0x4A19048 Offset: 0x4A19048 VA: 0x4A19048
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4A17B84 Offset: 0x4A17B84 VA: 0x4A17B84
		private void Present(IReadOnlyList<DailyPendingRewardModel> rewards) { throw new System.NotImplementedException(); }


		// RVA: 0x4A19100 Offset: 0x4A19100 VA: 0x4A19100
		private IEnumerator ScrollToBottom() { throw new System.NotImplementedException(); }


		// RVA: 0x4A19198 Offset: 0x4A19198 VA: 0x4A19198
		private void GotIt() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1929C Offset: 0x4A1929C VA: 0x4A1929C
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4A19374 Offset: 0x4A19374 VA: 0x4A19374
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
