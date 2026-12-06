namespace BitLife.UI.Managers
{
	public class UIDarklyManager : MonoBehaviour // TypeDefIndex: 7003
	{
		// Fields
		private const string UAP_STRING_CLOSE = "Close window";
		private const string UAP_STRING_BACK = "Go to previous window";
		private const string UAP_STRING_RANDOMIZE = "Randomize all values";
		public static UIDarklyManager Inst; // 0x0
		public const UIDARKLY_BUTTON_COLOR_TYPE RibbonButtonColor = 18;
		public const string RibbonButtonRibbonIcon = "a16_ribbonButtonRibbon";
		public const string RibbonButtonPlusIcon = "a16_ribbonButtonPlus";
		private const float REVEAL_DARKLY_DURATION_PART_A = 0.2;
		private const float REVEAL_DARKLY_DURATION_PART_B = 0.1;
		private const float HIDE_DURATION = 0;
		private const float TRANSITION_DURATION = 0.35;
		private const float TITLE_TRANSITION_DURATION = 0.35;
		private const int MIN_DARKLY_COUNT_TO_CLOSE = 2;
		[SerializeField]
		private AccessibleUIGroupRoot uapGroup; // 0x20
		[SerializeField]
		private RectTransform rect; // 0x28
		[SerializeField]
		private ConstraintScaleBgUI scale; // 0x30
		[SerializeField]
		private CanvasGroup canvasGroup; // 0x38
		[SerializeField]
		private FadeCandyImage shade; // 0x40
		[SerializeField]
		private RectTransform controls; // 0x48
		[SerializeField]
		private CandyButton topLeftButton; // 0x50
		[SerializeField]
		private AccessibleCandyButton uapTopLeftButton; // 0x58
		[SerializeField]
		private CandyButton topRightButton; // 0x60
		[SerializeField]
		private AccessibleCandyButton uapTopRightButton; // 0x68
		[SerializeField]
		private RectTransform sharedTitleContainer; // 0x70
		[SerializeField]
		private CandyImage titleEmoji; // 0x78
		[SerializeField]
		private CandyText titleText; // 0x80
		[SerializeField]
		private AccessibleLabel uapTitleText; // 0x88
		private Color shadeColor; // 0x90
		private Vector2 shortButtonSize; // 0xA0
		private Vector2 smallButtonSize; // 0xA8
		private Vector2 largeButtonSize; // 0xB0
		private int initialDarklyType; // 0xB8
		private int currentDarklyType; // 0xBC
		private int previousDarklyType; // 0xC0
		private int currentDarklyIndex; // 0xC4
		private int previousDarklyIndex; // 0xC8
		private int customLifeSubGroupType; // 0xCC
		private List<UIDarkly> darklies; // 0xD0
		private float topY; // 0xD8
		private Vector2 top; // 0xDC
		private Vector2 bottom; // 0xE4
		private Vector2 size_Default; // 0xEC
		private Vector2 size_Large; // 0xF4
		private UIDarklyManager.UIDARKLY_ANIMATION_DIRECTION animDir; // 0xFC
		private Vector2 titleTop; // 0x100
		private Vector2 titleBottom; // 0x108
		private Scenario currentScenario; // 0x110
		private bool _translationPending; // 0x118
		private UIDarklyPromotion pendingPromotion; // 0x120
		private bool promotionTranslated; // 0x128
		private bool promotionVisible; // 0x129
		private bool promotionClosing; // 0x12A
		private int promotionResumeFrame; // 0x12C
		private Action promotionFirstShown; // 0x130
		private Coroutine promotionAnimation; // 0x138
		private Coroutine promotionControlsAnimation; // 0x140
		private bool retryPromotionsAfterOnboarding; // 0x148
		private UIDarklySeasonsDailyReward dailyMarketplaceOwner; // 0x150
		private Action dailyRewardClosed; // 0x158
		private bool dismissalInProgress; // 0x160
		private bool dailyMarketplacePresented; // 0x161
		private float dailyMarketplacePreviousAlpha; // 0x164
		private bool dailyMarketplacePreviousRaycasts; // 0x168
		private bool dailyMarketplacePreviousInteractable; // 0x169
		private int ribbonPopupCount; // 0x16C
		private GraphicRaycaster[] dailyMarketplaceSuspendedRaycasters; // 0x170
		private int translationGeneration; // 0x178
		private string pendingRibbonId; // 0x180
		private bool pendingRibbonEffects; // 0x188
		private Action<string> switchChildRibbonsClosed; // 0x190
		private Action lifeEndRibbonsReturn; // 0x198
		private int lifeEndRibbonsOrigin; // 0x1A0

		// Properties
		public RectTransform TopLeftButtonRect { get; }
		private bool IsIntroductoryLifeEndCustomLife { get; }
		private bool IsRibbonDetailRoot { get; }
		private UIDarklyRibbonDetail CurrentRibbonDetail { get; }
		private bool IsLifeEndRibbons { get; }
		private bool CanShowRibbonsFromLifeEnd { get; }
		public bool IsDailyRewardTombstoneReady { get; }
		private bool IsDailyRewardNestedAtTombstone { get; }

		// Methods

		// RVA: 0x46BBF68 Offset: 0x46BBF68 VA: 0x46BBF68
		public RectTransform get_TopLeftButtonRect() { throw new System.NotImplementedException(); }


		// RVA: 0x46BC050 Offset: 0x46BC050 VA: 0x46BC050
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x46BC158 Offset: 0x46BC158 VA: 0x46BC158
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x46BC440 Offset: 0x46BC440 VA: 0x46BC440
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x46BC10C Offset: 0x46BC10C VA: 0x46BC10C
		private void OnOnboardingActivityChanged() { throw new System.NotImplementedException(); }


		// RVA: 0x46BCB08 Offset: 0x46BCB08 VA: 0x46BCB08
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x46BCCAC Offset: 0x46BCCAC VA: 0x46BCCAC
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x46BCDB0 Offset: 0x46BCDB0 VA: 0x46BCDB0
		private void OnGameSystemStopRequested(GameSystem system, string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x46BF05C Offset: 0x46BF05C VA: 0x46BF05C
		private void OnGameSystemChanged(GameSystem system) { throw new System.NotImplementedException(); }


		// RVA: 0x46BF264 Offset: 0x46BF264 VA: 0x46BF264
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x46BF320 Offset: 0x46BF320 VA: 0x46BF320
		public void Setup() { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		public T GetDarkly<T>() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58BFED8 Offset: 0x58BFED8 VA: 0x58BFED8
		|-UIDarklyManager.GetDarkly<object>
		*/

		// RVA: 0x46BF554 Offset: 0x46BF554 VA: 0x46BF554
		public void UpdateDarklyLayout() { throw new System.NotImplementedException(); }


		// RVA: 0x46BF5F0 Offset: 0x46BF5F0 VA: 0x46BF5F0
		public void UpdateDarklyButtons() { throw new System.NotImplementedException(); }


		// RVA: 0x46BF16C Offset: 0x46BF16C VA: 0x46BF16C
		private bool CheckForDarkly(int type, out int index) { throw new System.NotImplementedException(); }


		// RVA: 0x46BF68C Offset: 0x46BF68C VA: 0x46BF68C
		private void SetTexture(CandyImage image, Texture2D texture) { throw new System.NotImplementedException(); }


		// RVA: 0x46BF764 Offset: 0x46BF764 VA: 0x46BF764
		public CandyButton SetDarklyButtonSizeToLarge(CandyButton button) { throw new System.NotImplementedException(); }


		// RVA: 0x46BF7F8 Offset: 0x46BF7F8 VA: 0x46BF7F8
		public CandyButton SetDarklyButtonSizeToSmall(CandyButton button) { throw new System.NotImplementedException(); }


		// RVA: 0x46BF88C Offset: 0x46BF88C VA: 0x46BF88C
		public void ApplyRibbonButtonLayout(CandyButton button) { throw new System.NotImplementedException(); }


		// RVA: 0x46C01E0 Offset: 0x46C01E0 VA: 0x46C01E0
		public CandyButton SetupDarklyButton(UIDarklyButton darklyButton, StuffItem item, string overrideName = "") { throw new System.NotImplementedException(); }

		// RVA: 0x46C03B8 Offset: 0x46C03B8 VA: 0x46C03B8
		public CandyButton SetupDarklyButton(CandyButton button, Transform parent, int sizeShape, int colorType, string firstLinePrimaryText, string firstLineSecondaryText, string emojiString, string secondLineText, string iconString, bool isIAPStyle = False, bool isSaveStyle = False, bool iconIsOnTheRight = False, string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x46C13AC Offset: 0x46C13AC VA: 0x46C13AC
		public void RecalculateDarklyButtonHorizontalLayout(UIDarklyButton darklyButton) { throw new System.NotImplementedException(); }


		// RVA: 0x46BD1A8 Offset: 0x46BD1A8 VA: 0x46BD1A8
		public void TransitionDarklies(int B, Action onShown) { throw new System.NotImplementedException(); }


		// RVA: 0x46C30B0 Offset: 0x46C30B0 VA: 0x46C30B0
		public void RefreshDarklyAfterTranslate(GameObject darklyGo) { throw new System.NotImplementedException(); }


		// RVA: 0x46C31A8 Offset: 0x46C31A8 VA: 0x46C31A8
		private IEnumerator RefreshUIAfterTranslate(GameObject darklyGo) { throw new System.NotImplementedException(); }


		// RVA: 0x46C2D00 Offset: 0x46C2D00 VA: 0x46C2D00
		private void UpdateCommonUIElements(int A, int B, Vector3 pos) { throw new System.NotImplementedException(); }


		// RVA: 0x46C36EC Offset: 0x46C36EC VA: 0x46C36EC
		private void UpdateSharedTitleContainerText(string name) { throw new System.NotImplementedException(); }


		// RVA: 0x46C3E9C Offset: 0x46C3E9C VA: 0x46C3E9C
		private void ClearSharedTitle() { throw new System.NotImplementedException(); }


		// RVA: 0x46C329C Offset: 0x46C329C VA: 0x46C329C
		private void UpdateSharedTitleContainer(int A, int B, Vector2 pos) { throw new System.NotImplementedException(); }


		// RVA: 0x46C2CF4 Offset: 0x46C2CF4 VA: 0x46C2CF4
		private void SetCurrentDarklyType(int type, int index) { throw new System.NotImplementedException(); }


		// RVA: 0x46C2CE8 Offset: 0x46C2CE8 VA: 0x46C2CE8
		private void SetPreviousDarklyType(int type, int index) { throw new System.NotImplementedException(); }


		// RVA: 0x46C3F94 Offset: 0x46C3F94 VA: 0x46C3F94
		private bool get_IsIntroductoryLifeEndCustomLife() { throw new System.NotImplementedException(); }


		// RVA: 0x46C3708 Offset: 0x46C3708 VA: 0x46C3708
		private void SetupTopLeftButton() { throw new System.NotImplementedException(); }


		// RVA: 0x46C3C78 Offset: 0x46C3C78 VA: 0x46C3C78
		private void SetupTopRightButton() { throw new System.NotImplementedException(); }


		// RVA: 0x46C4118 Offset: 0x46C4118 VA: 0x46C4118
		private void TopLeftButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x46C4B1C Offset: 0x46C4B1C VA: 0x46C4B1C
		private void TopLeftButtonPressTelemetry() { throw new System.NotImplementedException(); }


		// RVA: 0x46C5008 Offset: 0x46C5008 VA: 0x46C5008
		private void TopRightButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x46C51B8 Offset: 0x46C51B8 VA: 0x46C51B8
		public bool IsShowingDarkly() { throw new System.NotImplementedException(); }


		// RVA: 0x46C5274 Offset: 0x46C5274 VA: 0x46C5274
		public bool IsShowingNonPromotionDarkly() { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		public bool IsShowingDarkly<T>() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58C00C0 Offset: 0x58C00C0 VA: 0x58C00C0
		|-UIDarklyManager.IsShowingDarkly<object>
		*/

		// RVA: 0x46C539C Offset: 0x46C539C VA: 0x46C539C
		public void ReactivateCurrentContainerForAccessibility() { throw new System.NotImplementedException(); }


		// RVA: 0x46C4DD8 Offset: 0x46C4DD8 VA: 0x46C4DD8
		private void ConfirmDiscardRibbonPick(Action exit) { throw new System.NotImplementedException(); }


		// RVA: 0x46BCF50 Offset: 0x46BCF50 VA: 0x46BCF50
		public void Exit() { throw new System.NotImplementedException(); }


		// RVA: 0x46C5788 Offset: 0x46C5788 VA: 0x46C5788
		public void ReleaseRetainedScenario() { throw new System.NotImplementedException(); }


		// RVA: 0x46C5790 Offset: 0x46C5790 VA: 0x46C5790
		private void DismissAllDarklies() { throw new System.NotImplementedException(); }


		// RVA: 0x46C5A74 Offset: 0x46C5A74 VA: 0x46C5A74
		private void ResetTypes() { throw new System.NotImplementedException(); }


		// RVA: 0x46C5A80 Offset: 0x46C5A80 VA: 0x46C5A80
		public void ShowDarklySeasonsTrack(SeasonModel data) { throw new System.NotImplementedException(); }


		// RVA: 0x46C5B94 Offset: 0x46C5B94 VA: 0x46C5B94
		private IEnumerator ShowSeasonsTrack(UIDarklySeasonsTrack result, SeasonModel data) { throw new System.NotImplementedException(); }


		// RVA: 0x46C5C1C Offset: 0x46C5C1C VA: 0x46C5C1C
		public void ShowDarklySeasonsTrackInfo() { throw new System.NotImplementedException(); }


		// RVA: 0x46C6160 Offset: 0x46C6160 VA: 0x46C6160
		public void ShowDarklyRibbons() { throw new System.NotImplementedException(); }


		// RVA: 0x46C636C Offset: 0x46C636C VA: 0x46C636C
		public void ShowDarklyRibbonDetail(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x46C4018 Offset: 0x46C4018 VA: 0x46C4018
		private bool get_IsRibbonDetailRoot() { throw new System.NotImplementedException(); }


		// RVA: 0x46C6484 Offset: 0x46C6484 VA: 0x46C6484
		public void RefreshTopLeftButton() { throw new System.NotImplementedException(); }


		// RVA: 0x46C6488 Offset: 0x46C6488 VA: 0x46C6488
		public void ShowDarklyRibbonsForSwitchToChild(string parentRibbonId, Action<string> onClosed) { throw new System.NotImplementedException(); }


		// RVA: 0x46C6264 Offset: 0x46C6264 VA: 0x46C6264
		private void PlaceBelowControls(Transform darkly) { throw new System.NotImplementedException(); }


		// RVA: 0x46C2CD8 Offset: 0x46C2CD8 VA: 0x46C2CD8
		private bool TakePendingRibbonEffects() { throw new System.NotImplementedException(); }


		// RVA: 0x46C403C Offset: 0x46C403C VA: 0x46C403C
		private UIDarklyRibbonDetail get_CurrentRibbonDetail() { throw new System.NotImplementedException(); }


		// RVA: 0x46C65E4 Offset: 0x46C65E4 VA: 0x46C65E4
		public void ShowRibbonDetail(string ribbonId, bool showEffects = False) { throw new System.NotImplementedException(); }

		// RVA: 0x46BCE7C Offset: 0x46BCE7C VA: 0x46BCE7C
		private bool get_IsLifeEndRibbons() { throw new System.NotImplementedException(); }


		// RVA: 0x46C65F8 Offset: 0x46C65F8 VA: 0x46C65F8
		private bool get_CanShowRibbonsFromLifeEnd() { throw new System.NotImplementedException(); }


		// RVA: 0x46C6624 Offset: 0x46C6624 VA: 0x46C6624
		public bool ShowRibbonsFromLifeEnd(string ribbonId, Action onReturned, bool showEffects = False) { throw new System.NotImplementedException(); }

		// RVA: 0x46BCE8C Offset: 0x46BCE8C VA: 0x46BCE8C
		private void ReturnToLifeEnd() { throw new System.NotImplementedException(); }


		// RVA: 0x46C67A8 Offset: 0x46C67A8 VA: 0x46C67A8
		private static IEnumerator InvokeAfterRealtime(float seconds, Action action) { throw new System.NotImplementedException(); }


		// RVA: 0x46C682C Offset: 0x46C682C VA: 0x46C682C
		public bool ShowDarklyPromotion(TriggerPromotionVariant data, ConfidenceVisualPromoTelemetryContext telemetryContext, Action onShown) { throw new System.NotImplementedException(); }


		// RVA: 0x46C6B28 Offset: 0x46C6B28 VA: 0x46C6B28
		private void OnPromotionTranslated(UIDarklyPromotion promotion) { throw new System.NotImplementedException(); }


		// RVA: 0x46C55DC Offset: 0x46C55DC VA: 0x46C55DC
		private bool IsCurrentPromotion() { throw new System.NotImplementedException(); }


		// RVA: 0x46C49F0 Offset: 0x46C49F0 VA: 0x46C49F0
		public bool CanInteractWithPromotion(UIDarklyPromotion promotion) { throw new System.NotImplementedException(); }


		// RVA: 0x46BC8C0 Offset: 0x46BC8C0 VA: 0x46BC8C0
		private static bool IsPromotionInputReleased() { throw new System.NotImplementedException(); }


		// RVA: 0x46BC518 Offset: 0x46BC518 VA: 0x46BC518
		private void UpdatePromotionPresentation() { throw new System.NotImplementedException(); }


		// RVA: 0x46C6D5C Offset: 0x46C6D5C VA: 0x46C6D5C
		private void OnPromotionShown(UIDarklyPromotion promotion) { throw new System.NotImplementedException(); }


		// RVA: 0x46BC910 Offset: 0x46BC910 VA: 0x46BC910
		private void SuspendPromotion() { throw new System.NotImplementedException(); }


		// RVA: 0x46C5A18 Offset: 0x46C5A18 VA: 0x46C5A18
		private void ClearPromotionState() { throw new System.NotImplementedException(); }


		// RVA: 0x46BC200 Offset: 0x46BC200 VA: 0x46BC200
		private void CancelPendingPromotion() { throw new System.NotImplementedException(); }


		// RVA: 0x46C4D14 Offset: 0x46C4D14 VA: 0x46C4D14
		private void TrackCurrentPromotionDismissal() { throw new System.NotImplementedException(); }


		// RVA: 0x46C6DBC Offset: 0x46C6DBC VA: 0x46C6DBC
		public bool get_IsDailyRewardTombstoneReady() { throw new System.NotImplementedException(); }


		// RVA: 0x46C5598 Offset: 0x46C5598 VA: 0x46C5598
		private bool get_IsDailyRewardNestedAtTombstone() { throw new System.NotImplementedException(); }


		// RVA: 0x46C6EE4 Offset: 0x46C6EE4 VA: 0x46C6EE4
		public bool ShowDarklySeasonsDailyReward(SeasonsDailyRewardModel data, Nullable<double> apiCallStartedAt, Action onClosed) { throw new System.NotImplementedException(); }


		// RVA: 0x46C722C Offset: 0x46C722C VA: 0x46C722C
		public void ShowDailyRewardMarketplace() { throw new System.NotImplementedException(); }


		// RVA: 0x46C76A8 Offset: 0x46C76A8 VA: 0x46C76A8
		private void SuspendDailyRewardForMarketplace(UIDarklySeasonsDailyReward owner) { throw new System.NotImplementedException(); }


		// RVA: 0x46C78BC Offset: 0x46C78BC VA: 0x46C78BC
		private IEnumerator WaitForDailyRewardMarketplace(UIDarklySeasonsDailyReward owner, string account, string life) { throw new System.NotImplementedException(); }


		// RVA: 0x46C7948 Offset: 0x46C7948 VA: 0x46C7948
		private void CancelDailyRewardMarketplace(UIDarklySeasonsDailyReward owner) { throw new System.NotImplementedException(); }


		// RVA: 0x46C7A68 Offset: 0x46C7A68 VA: 0x46C7A68
		private void RestoreDailyRewardAfterMarketplace(UIDarklySeasonsDailyReward owner) { throw new System.NotImplementedException(); }


		// RVA: 0x46C7D48 Offset: 0x46C7D48 VA: 0x46C7D48
		public void ShowDarklySeasonsCommunityGoal(SeasonModel data) { throw new System.NotImplementedException(); }


		// RVA: 0x46C7E5C Offset: 0x46C7E5C VA: 0x46C7E5C
		private IEnumerator ShowSeasonsCommunityGoal(UIDarklySeasonsCommunityGoal result, SeasonModel data) { throw new System.NotImplementedException(); }


		// RVA: 0x46C7EE4 Offset: 0x46C7EE4 VA: 0x46C7EE4
		public void ShowDarklyCustomLife(StuffItem tokenLifeItem) { throw new System.NotImplementedException(); }


		// RVA: 0x46C7F68 Offset: 0x46C7F68 VA: 0x46C7F68
		public void ShowDarklyIsolatedReward() { throw new System.NotImplementedException(); }


		// RVA: 0x46C71B4 Offset: 0x46C71B4 VA: 0x46C71B4
		private IEnumerator InvokeAfterTransitionWhenRevealed(UIDarkly darkly) { throw new System.NotImplementedException(); }


		// RVA: 0x46C808C Offset: 0x46C808C VA: 0x46C808C
		public void ShowDarklyIsolated(UIDARKLY_TYPE darklyType) { throw new System.NotImplementedException(); }


		// RVA: 0x46C81E4 Offset: 0x46C81E4 VA: 0x46C81E4
		public void ShowDarklyWithScenario(Scenario scenario, int darklyType) { throw new System.NotImplementedException(); }


		// RVA: 0x46C8384 Offset: 0x46C8384 VA: 0x46C8384
		public void ShowDarklyWithChallenge(int challengeID) { throw new System.NotImplementedException(); }


		// RVA: 0x46C8408 Offset: 0x46C8408 VA: 0x46C8408
		public void ShowDarklyWithReleaseNotes(ArrayList releaseNotes) { throw new System.NotImplementedException(); }


		// RVA: 0x46C8488 Offset: 0x46C8488 VA: 0x46C8488
		public void ShowDarklyInformation(int infoType) { throw new System.NotImplementedException(); }


		// RVA: 0x46C8544 Offset: 0x46C8544 VA: 0x46C8544
		public void ShowDarklyPaywall(int paywallType, int IAP_Origin, Scenario followUpScenario, Scenario followUpChainedScenario, int jobType = 0, int exPackType = 0, int nestedIAPOrigin = -1, int bundleType = 0, int itemType = 0, IAP_TYPE iapType = 0, Action onShown) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1
		private bool TryGetCurrent<T>(Action<T> success) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58C0540 Offset: 0x58C0540 VA: 0x58C0540
		|-UIDarklyManager.TryGetCurrent<object>
		*/

		// RVA: -1 Offset: -1
		private bool TryCreate<T>(UIDARKLY_TYPE darklyType, string fileTitle, out T result, bool makeActive = True, bool moveTop = True, Scenario scenario) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58C027C Offset: 0x58C027C VA: 0x58C027C
		|-UIDarklyManager.TryCreate<object>
		*/

		// RVA: 0x46C1934 Offset: 0x46C1934 VA: 0x46C1934
		private void CreateNewDarkly(int darklyType, Scenario scenario, int IAP_Origin = -1, int challengeID = -1, Scenario followUpChainedScenario, int jobType = 0, int exPackType = 0, int expansionPackIAPOrigin = -1, int bundleType = 0, int itemType = 0, int infoType = 0, IAP_TYPE iapType = 0, StuffItem tokenLifeItem) { throw new System.NotImplementedException(); }

		// RVA: 0x46C9294 Offset: 0x46C9294 VA: 0x46C9294
		public int GetPreviousDarklyType() { throw new System.NotImplementedException(); }


		// RVA: 0x46C929C Offset: 0x46C929C VA: 0x46C929C
		public int GetCurrentDarklyType() { throw new System.NotImplementedException(); }


		// RVA: 0x46C92A4 Offset: 0x46C92A4 VA: 0x46C92A4
		public void ShowRibbonPopup(UIDarkly popup, Action onReady) { throw new System.NotImplementedException(); }


		// RVA: 0x46C945C Offset: 0x46C945C VA: 0x46C945C
		private void FinishRibbonPopupReveal(UIDarkly popup, Action onReady) { throw new System.NotImplementedException(); }


		// RVA: 0x46C95F4 Offset: 0x46C95F4 VA: 0x46C95F4
		public void ReleaseRibbonPopup() { throw new System.NotImplementedException(); }


		// RVA: 0x46C5CDC Offset: 0x46C5CDC VA: 0x46C5CDC
		private void RevealDarkly(Action onShown) { throw new System.NotImplementedException(); }


		// RVA: 0x46C6CE8 Offset: 0x46C6CE8 VA: 0x46C6CE8
		private IEnumerator RevealControlsAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x46C6C60 Offset: 0x46C6C60 VA: 0x46C6C60
		private IEnumerator RevealDarklyAnimation(RectTransform darklyRect, Action onShown) { throw new System.NotImplementedException(); }


		// RVA: 0x46C5714 Offset: 0x46C5714 VA: 0x46C5714
		private IEnumerator FadeOutDarklyAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x46C7C8C Offset: 0x46C7C8C VA: 0x46C7C8C
		private void CompleteDarklyDismissal() { throw new System.NotImplementedException(); }


		// RVA: 0x46C9678 Offset: 0x46C9678 VA: 0x46C9678
		private IEnumerator HideDarklyAnimation(RectTransform darklyRect) { throw new System.NotImplementedException(); }


		// RVA: 0x46C3130 Offset: 0x46C3130 VA: 0x46C3130
		private IEnumerator TransitionDarkliesAnimation(Action onShown) { throw new System.NotImplementedException(); }


		// RVA: 0x46C96F0 Offset: 0x46C96F0 VA: 0x46C96F0
		private IEnumerator RevealTitleAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x46C9764 Offset: 0x46C9764 VA: 0x46C9764
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
