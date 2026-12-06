namespace BitLife.UI.Containers
{
	public class UIDarklySeasonsDailyReward : UIDarkly // TypeDefIndex: 7202
	{
		// Fields
		[SerializeField]
		private TextMeshProUGUI rewardText; // 0x60
		[SerializeField]
		private TextMeshProUGUI streakText; // 0x68
		[SerializeField]
		private TextMeshProUGUI balanceText; // 0x70
		[SerializeField]
		private TextMeshProUGUI todayAmount; // 0x78
		[SerializeField]
		private TextMeshProUGUI claimText; // 0x80
		[SerializeField]
		private TextMeshProUGUI pendingText; // 0x88
		[SerializeField]
		private TextMeshProUGUI storeText; // 0x90
		[SerializeField]
		private TextMeshProUGUI streakLabelText; // 0x98
		[SerializeField]
		private TextMeshProUGUI tomorrowIntroText; // 0xA0
		[SerializeField]
		private TextMeshProUGUI nextRewardText; // 0xA8
		[SerializeField]
		private TextMeshProUGUI catalogDateText; // 0xB0
		[SerializeField]
		private TextMeshProUGUI progressStateText; // 0xB8
		[SerializeField]
		private TextMeshProUGUI todayDayText; // 0xC0
		[SerializeField]
		private TextMeshProUGUI tomorrowRewardText; // 0xC8
		[SerializeField]
		private CandyButton claimButton; // 0xD0
		[SerializeField]
		private CandyButton storeButton; // 0xD8
		[SerializeField]
		private CandyButton closeButton; // 0xE0
		[SerializeField]
		private Animator claimCheckAnimator; // 0xE8
		[SerializeField]
		private Animator claimButtonTransitionAnimator; // 0xF0
		[SerializeField]
		private GameObject claimedStamp; // 0xF8
		[SerializeField]
		private GameObject pendingArea; // 0x100
		[SerializeField]
		private GameObject storePip; // 0x108
		[SerializeField]
		private UIDailyRewardDayBadge[] dayBadges; // 0x110
		[SerializeField]
		private Image nextRewardContour; // 0x118
		[SerializeField]
		private Image todayCardImage; // 0x120
		[SerializeField]
		private Image todayCoinImage; // 0x128
		[SerializeField]
		private Sprite nextRewardContourNormal; // 0x130
		[SerializeField]
		private Sprite nextRewardContourLast; // 0x138
		[SerializeField]
		private Sprite todayCardNormal; // 0x140
		[SerializeField]
		private Sprite todayCardClaimed; // 0x148
		[SerializeField]
		private Sprite todayCardBonus; // 0x150
		[SerializeField]
		private Sprite todayCoinNormal; // 0x158
		[SerializeField]
		private Sprite todayCoinClaimed; // 0x160
		[SerializeField]
		private Sprite todayCoinBonusClaimed; // 0x168
		[SerializeField]
		private GameObject bonusFlame; // 0x170
		[SerializeField]
		private GameObject bonusTierFlames; // 0x178
		[SerializeField]
		private GameObject bonusCardOuter; // 0x180
		[SerializeField]
		private GameObject todayClaimedBase; // 0x188
		[SerializeField]
		private GameObject tomorrowMessage; // 0x190
		[SerializeField]
		private CanvasGroup streakIconGroup; // 0x198
		[SerializeField]
		private CanvasGroup streakTextGroup; // 0x1A0
		[SerializeField]
		private CanvasGroup streakLabelGroup; // 0x1A8
		[SerializeField]
		private CanvasGroup todayGroup; // 0x1B0
		[SerializeField]
		private CanvasGroup claimGroup; // 0x1B8
		private bool presentationReady; // 0x1C0
		private bool presentationStarted; // 0x1C1
		private bool canClaim; // 0x1C2
		private bool claimAnimationInProgress; // 0x1C3
		private bool claimCheckStarted; // 0x1C4
		private SeasonsDailyRewardModel boundData; // 0x1C8
		private Coroutine reveal; // 0x1D0
		private CanvasGroup bonusCardOuterGroup; // 0x1D8
		private CanvasGroup bonusTierFlamesGroup; // 0x1E0
		private UIDailyRewardDayBadge bonusBadge; // 0x1E8
		private DateTime nextRefreshUtc; // 0x1F0
		private float nextCountdownUpdate; // 0x1F8
		private int nextRewardTier; // 0x1FC
		private AccessibleLabel overviewAccessibility; // 0x200
		private AccessibleLabel countdownAccessibility; // 0x208
		private bool presentationTimingStarted; // 0x210
		private double presentationCallStartedAt; // 0x218
		private Nullable<double> apiCallStartedAt; // 0x220

		// Properties
		public override bool ShouldTranslateUI { get; }

		// Methods

		// RVA: 0x48333B8 Offset: 0x48333B8 VA: 0x48333B8 Slot: 4
		public override bool get_ShouldTranslateUI() { throw new System.NotImplementedException(); }

		// RVA: 0x48333C0 Offset: 0x48333C0 VA: 0x48333C0
		public void BeginPresentationTiming(double openingStartedAt, Nullable<double> requestStartedAt) { throw new System.NotImplementedException(); }

		// RVA: 0x48334C4 Offset: 0x48334C4 VA: 0x48334C4
		private void LogPresentationTiming(string phase) { throw new System.NotImplementedException(); }

		// RVA: 0x4833754 Offset: 0x4833754 VA: 0x4833754 Slot: 5
		protected override void Awake() { throw new System.NotImplementedException(); }

		// RVA: 0x4833AD4 Offset: 0x4833AD4 VA: 0x4833AD4
		public static int GetNextRewardTier(SeasonsDailyRewardModel data) { throw new System.NotImplementedException(); }

		// RVA: 0x4833B90 Offset: 0x4833B90 VA: 0x4833B90
		public static bool IsBonusState(SeasonsDailyRewardModel data) { throw new System.NotImplementedException(); }

		// RVA: 0x4833C0C Offset: 0x4833C0C VA: 0x4833C0C
		public static int GetDisplayedRewardAmount(SeasonsDailyRewardModel data) { throw new System.NotImplementedException(); }

		// RVA: 0x4833D7C Offset: 0x4833D7C VA: 0x4833D7C
		public static string FormatCatalogDates(DailyMarketplaceModel marketplace) { throw new System.NotImplementedException(); }

		// RVA: 0x4833EDC Offset: 0x4833EDC VA: 0x4833EDC
		private static string FormatCatalogDate(DateTime date) { throw new System.NotImplementedException(); }

		// RVA: 0x483433C Offset: 0x483433C VA: 0x483433C
		private void RefreshNextRewardSelection() { throw new System.NotImplementedException(); }

		// RVA: 0x483460C Offset: 0x483460C VA: 0x483460C
		private void OnEnable() { throw new System.NotImplementedException(); }

		// RVA: 0x4836B94 Offset: 0x4836B94 VA: 0x4836B94
		private void OnDisable() { throw new System.NotImplementedException(); }

		// RVA: 0x4836C6C Offset: 0x4836C6C VA: 0x4836C6C
		private void Refresh() { throw new System.NotImplementedException(); }

		// RVA: 0x4834A80 Offset: 0x4834A80 VA: 0x4834A80
		private void RefreshStorePip() { throw new System.NotImplementedException(); }

		// RVA: 0x4836D30 Offset: 0x4836D30 VA: 0x4836D30
		private void Update() { throw new System.NotImplementedException(); }

		// RVA: 0x4836D84 Offset: 0x4836D84 VA: 0x4836D84
		private void RefreshCountdown() { throw new System.NotImplementedException(); }

		// RVA: 0x483701C Offset: 0x483701C VA: 0x483701C
		public static string FormatNextRewardCountdown(TimeSpan remaining) { throw new System.NotImplementedException(); }

		// RVA: 0x4837374 Offset: 0x4837374 VA: 0x4837374
		private void OpenStore() { throw new System.NotImplementedException(); }

		// RVA: 0x483745C Offset: 0x483745C VA: 0x483745C
		private void Close() { throw new System.NotImplementedException(); }

		// RVA: 0x483762C Offset: 0x483762C VA: 0x483762C
		private void Claim() { throw new System.NotImplementedException(); }

		// RVA: 0x4837888 Offset: 0x4837888 VA: 0x4837888
		private void ClaimFailed() { throw new System.NotImplementedException(); }

		// RVA: 0x48379C8 Offset: 0x48379C8 VA: 0x48379C8
		private void ShowMultipleRewards(IReadOnlyList<DailyPendingRewardModel> rewards) { throw new System.NotImplementedException(); }

		// RVA: 0x4837AD0 Offset: 0x4837AD0 VA: 0x4837AD0
		private void FinishClaimPresentation() { throw new System.NotImplementedException(); }

		// RVA: 0x4837E2C Offset: 0x4837E2C VA: 0x4837E2C
		private void BeginClaimCheckAnimation() { throw new System.NotImplementedException(); }

		// RVA: 0x4834DD8 Offset: 0x4834DD8 VA: 0x4834DD8
		public void SetData(SeasonsDailyRewardModel data) { throw new System.NotImplementedException(); }

		// RVA: 0x4838CC0 Offset: 0x4838CC0 VA: 0x4838CC0 Slot: 6
		public override void DoVirtualOverrideMethodForAfterTransitionOntoScreen() { throw new System.NotImplementedException(); }

		// RVA: 0x4838E1C Offset: 0x4838E1C VA: 0x4838E1C
		private IEnumerator RevealPresentation() { throw new System.NotImplementedException(); }

		// RVA: 0x4834B6C Offset: 0x4834B6C VA: 0x4834B6C
		private void EnsureRevealDecorations() { throw new System.NotImplementedException(); }

		// RVA: 0x4838A94 Offset: 0x4838A94 VA: 0x4838A94
		private static void AlignRevealPivot(CanvasGroup decoration, Component reward) { throw new System.NotImplementedException(); }

		// RVA: 0x4838E90 Offset: 0x4838E90 VA: 0x4838E90
		private static IEnumerator RevealGroups(float duration, CanvasGroup[] groups) { throw new System.NotImplementedException(); }

		// RVA: 0x4838074 Offset: 0x4838074 VA: 0x4838074
		private void CenterStreakRow() { throw new System.NotImplementedException(); }

		// RVA: 0x48383E8 Offset: 0x48383E8 VA: 0x48383E8
		private void ApplyTodayGeometry(bool bonus) { throw new System.NotImplementedException(); }

		// RVA: 0x4838F14 Offset: 0x4838F14 VA: 0x4838F14
		private static void SetDesignRect(RectTransform rect, float x, float y, float width, float height) { throw new System.NotImplementedException(); }

		// RVA: 0x483720C Offset: 0x483720C VA: 0x483720C
		private static void SetSingleLineValue(TextMeshProUGUI label, string value, float maximumSize, float minimumSize) { throw new System.NotImplementedException(); }

		// RVA: 0x4838F78 Offset: 0x4838F78 VA: 0x4838F78
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4838F80 Offset: 0x4838F80 VA: 0x4838F80
		private void <Claim>b__82_0(int amount, List<DailyPendingRewardModel> rewards) { throw new System.NotImplementedException(); }
	}

}
