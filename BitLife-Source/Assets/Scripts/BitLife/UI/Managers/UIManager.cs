namespace BitLife.UI.Managers
{
	public class UIManager : MonoBehaviour // TypeDefIndex: 7028
	{
		// Fields
		[SerializeField]
		private RectTransform mainCanvas; // 0x20
		[SerializeField]
		private ConstraintScaleBgUI bgUIScaleCon; // 0x28
		[SerializeField]
		private GameObject uapBlankStartOfChain; // 0x30
		[SerializeField]
		private UINavBar navBar; // 0x38
		[SerializeField]
		private UIHeroBar heroBar; // 0x40
		[SerializeField]
		private RectTransform lifeLogRect; // 0x48
		[SerializeField]
		private UILifeLog lifeLog; // 0x50
		[SerializeField]
		private RectTransform tslGroup; // 0x58
		[SerializeField]
		private UIListManager listManager; // 0x60
		[SerializeField]
		private UIToolbar toolbar; // 0x68
		[SerializeField]
		private UIStats stats; // 0x70
		[SerializeField]
		private UIAchievementBanner achievementBanner; // 0x78
		[SerializeField]
		private UIScenarioManager scenarioManager; // 0x80
		[SerializeField]
		private UITicker ticker; // 0x88
		[SerializeField]
		private UIAdBannerBacker adBannerBacker; // 0x90
		[SerializeField]
		private CandyDropDown themeSelection; // 0x98
		[SerializeField]
		private UIDarklyManager darklyManager; // 0xA0
		[SerializeField]
		private GameObject fullScreenBlocker; // 0xA8
		[SerializeField]
		private GameObject startSequence; // 0xB0
		[SerializeField]
		private CandyImage canvasBackground; // 0xB8
		[SerializeField]
		private RectTransform bgUIScale; // 0xC0
		[SerializeField]
		private RectTransform fgUIScale; // 0xC8
		[SerializeField]
		private UIBackButtonManager backButtonManager; // 0xD0
		[SerializeField]
		private UIMultiPurposeButtonManager multiPurposeButtonManager; // 0xD8
		[SerializeField]
		private UIRightButtonManager rightButtonManager; // 0xE0
		public GameObject loadingIndicator; // 0xE8
		public Hashtable supportObjectTable; // 0xF0
		public GameObject[] supportObjectPrefabs; // 0xF8
		private bool adBannerHasBeenStarted; // 0x100
		[SerializeField]
		private TextMeshPro textMeshProToTexture; // 0x108
		private bool toTexture2DHasFailed; // 0x110
		private bool toTexture2DPopHasFailed; // 0x111
		public bool playedAccessiblityNewLife; // 0x112

		// Properties
		public GameObject StartSequence { get; }
		public UIScenarioManager ScenarioManager { get; }
		public UIDarklyManager DarklyManager { get; }
		public UIListContainer CurrentListContainer { get; }
		public bool CanDismissAllLists { get; }
		public RectTransform VisibleAdBannerRect { get; }
		public bool IsAchievementBannerShowing { get; }
		public Transform BannerLayer { get; }

		// Methods

		// RVA: 0x47B6CEC Offset: 0x47B6CEC VA: 0x47B6CEC
		public GameObject get_StartSequence() { throw new System.NotImplementedException(); }


		// RVA: 0x47B6CF4 Offset: 0x47B6CF4 VA: 0x47B6CF4
		public UIScenarioManager get_ScenarioManager() { throw new System.NotImplementedException(); }


		// RVA: 0x47B6CFC Offset: 0x47B6CFC VA: 0x47B6CFC
		public UIDarklyManager get_DarklyManager() { throw new System.NotImplementedException(); }


		// RVA: 0x47B6D04 Offset: 0x47B6D04 VA: 0x47B6D04
		public UIListContainer get_CurrentListContainer() { throw new System.NotImplementedException(); }


		// RVA: 0x47B6D90 Offset: 0x47B6D90 VA: 0x47B6D90
		public bool get_CanDismissAllLists() { throw new System.NotImplementedException(); }


		// RVA: 0x47B6DFC Offset: 0x47B6DFC VA: 0x47B6DFC
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x47B729C Offset: 0x47B729C VA: 0x47B729C
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x47B734C Offset: 0x47B734C VA: 0x47B734C
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x47B76C8 Offset: 0x47B76C8 VA: 0x47B76C8
		private void OnShowSeasonsBar(UISeasonsBar view, bool visible) { throw new System.NotImplementedException(); }


		// RVA: 0x47B786C Offset: 0x47B786C VA: 0x47B786C
		private void OnShowCommunityBar(UISeasonsCommunityBar view, bool visible) { throw new System.NotImplementedException(); }


		// RVA: 0x47B7A10 Offset: 0x47B7A10 VA: 0x47B7A10
		public void InitWatermark() { throw new System.NotImplementedException(); }


		// RVA: 0x47B7A2C Offset: 0x47B7A2C VA: 0x47B7A2C
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x47B8228 Offset: 0x47B8228 VA: 0x47B8228
		public void ReInit() { throw new System.NotImplementedException(); }


		// RVA: 0x47B8270 Offset: 0x47B8270 VA: 0x47B8270
		public Texture2D ToTexture2D(string pString) { throw new System.NotImplementedException(); }


		// RVA: 0x47B5508 Offset: 0x47B5508 VA: 0x47B5508
		public void Activate_NavBar(bool isNowActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47B8D68 Offset: 0x47B8D68 VA: 0x47B8D68
		public void Activate_HeroBar(bool isNowActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47B55C8 Offset: 0x47B55C8 VA: 0x47B55C8
		public void Activate_LifeLog(bool isNowActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47B5644 Offset: 0x47B5644 VA: 0x47B5644
		public void Activate_ToolBar(bool isNowActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47B56C0 Offset: 0x47B56C0 VA: 0x47B56C0
		public void Activate_Stats(bool isNowActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47B5780 Offset: 0x47B5780 VA: 0x47B5780
		public void Activate_MultiPurpseButton(bool isNowActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47B5840 Offset: 0x47B5840 VA: 0x47B5840
		public void Activate_AdBannerBacker(bool isNowActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47B2ED8 Offset: 0x47B2ED8 VA: 0x47B2ED8
		public void Activate_All_BgUI_Groups(bool isNowActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47B8EF0 Offset: 0x47B8EF0 VA: 0x47B8EF0
		private void OnAccessibilityModeChanged(bool enabled) { throw new System.NotImplementedException(); }


		// RVA: 0x47B9124 Offset: 0x47B9124 VA: 0x47B9124
		public void SelectLastLogEntry() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9140 Offset: 0x47B9140 VA: 0x47B9140
		public void SetUAPBlankAtStartOfChainActive(bool isActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47B915C Offset: 0x47B915C VA: 0x47B915C
		public string GetLastLogEntry() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9178 Offset: 0x47B9178 VA: 0x47B9178
		public void StartLife() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9200 Offset: 0x47B9200 VA: 0x47B9200
		public void StartLife(SOUND sound) { throw new System.NotImplementedException(); }


		// RVA: 0x47B93D4 Offset: 0x47B93D4 VA: 0x47B93D4
		public void PlayAccessibilityNewLife() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9600 Offset: 0x47B9600 VA: 0x47B9600
		public void ContinuousReadingHasStoppedCallback() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9690 Offset: 0x47B9690 VA: 0x47B9690
		private IEnumerator SelectToolBar() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9728 Offset: 0x47B9728 VA: 0x47B9728
		public void ContinueLife() { throw new System.NotImplementedException(); }


		// RVA: 0x47B981C Offset: 0x47B981C VA: 0x47B981C
		public void UpdateMultiPurposeButtonVisibility() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9940 Offset: 0x47B9940 VA: 0x47B9940
		public void DisableMultiPurposeButtonVisibilityLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9960 Offset: 0x47B9960 VA: 0x47B9960
		public void EnableMultiPurposeButtonVisibilityLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x47B997C Offset: 0x47B997C VA: 0x47B997C
		private void UpdateMultiPurposeButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9A14 Offset: 0x47B9A14 VA: 0x47B9A14
		public void UpdateRightButtonVisibility(float delay = 0.35, float animTime = 0.35) { throw new System.NotImplementedException(); }

		// RVA: 0x47B9A48 Offset: 0x47B9A48 VA: 0x47B9A48
		public void UpdateRightButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9A64 Offset: 0x47B9A64 VA: 0x47B9A64
		public void HideRightButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9AC0 Offset: 0x47B9AC0 VA: 0x47B9AC0
		public void StartActiveChallengeTicker(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x47B9B44 Offset: 0x47B9B44 VA: 0x47B9B44
		private IEnumerator ActivateChallengeTickerAfterDelay(float delay) { throw new System.NotImplementedException(); }


		// RVA: 0x47B9BEC Offset: 0x47B9BEC VA: 0x47B9BEC
		public void StartUpcomingChallengeTicker() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9CF4 Offset: 0x47B9CF4 VA: 0x47B9CF4
		private void StartChallengeTickerWithType(int type) { throw new System.NotImplementedException(); }


		// RVA: 0x47B9D30 Offset: 0x47B9D30 VA: 0x47B9D30
		public void RemoveChallengeTicker() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9D50 Offset: 0x47B9D50 VA: 0x47B9D50
		public void ChallengeInterfaceGetNoActiveChallengeButNextChallengeStartsInSeconds(int seconds) { throw new System.NotImplementedException(); }


		// RVA: 0x47B9F04 Offset: 0x47B9F04 VA: 0x47B9F04
		private IEnumerator StartUpcomingChallengeTickerTimer() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9F9C Offset: 0x47B9F9C VA: 0x47B9F9C
		public void ChallengeInterfaceGetNoActiveChallenge() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9FB8 Offset: 0x47B9FB8 VA: 0x47B9FB8
		public void ChallengeInterfacePostSuccessWithGlobalPositionForChallenge(int globalPosition, int challengeID) { throw new System.NotImplementedException(); }


		// RVA: 0x47B54EC Offset: 0x47B54EC VA: 0x47B54EC
		public void PauseChallengeTicker() { throw new System.NotImplementedException(); }


		// RVA: 0x47B2EA0 Offset: 0x47B2EA0 VA: 0x47B2EA0
		public void ResumeChallengeTicker() { throw new System.NotImplementedException(); }


		// RVA: 0x47BA0D8 Offset: 0x47BA0D8 VA: 0x47BA0D8
		public void ShowPaywallChallengeVault(int IAP_Origin) { throw new System.NotImplementedException(); }


		// RVA: 0x47BA128 Offset: 0x47BA128 VA: 0x47BA128
		public void ShowPaywallThemePromo(int IAP_Origin) { throw new System.NotImplementedException(); }


		// RVA: 0x47BA178 Offset: 0x47BA178 VA: 0x47BA178
		public void ShowPaywallSpecialCareerPromoWithIAPOrigin(int IAP_Origin, int jobType) { throw new System.NotImplementedException(); }


		// RVA: 0x47BA1C8 Offset: 0x47BA1C8 VA: 0x47BA1C8
		public void ShowPaywallWithIAPOrigin(int IAP_Origin, int darklyType, Scenario followUpScenario, Scenario followUpChainedScenario, int jobType = 0, int exPackType = 0, int nestedIAPOrigin = -1, int bundleType = 0, int itemType = 0, bool isFeatured = False, IAP_TYPE iapType = 0, Action onShown) { throw new System.NotImplementedException(); }

		// RVA: 0x47BA208 Offset: 0x47BA208 VA: 0x47BA208
		public void ShowPaywallConsumableIAP(int IAP_Origin, int darklyType, Scenario followUpScenario, Scenario followUpChainedScenario, int nestedIAPOrigin = -1, int itemType = 0, bool isFeatured = False, IAP_TYPE iapType = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x47BA258 Offset: 0x47BA258 VA: 0x47BA258
		public void ShowPaywallGenericIAP(int IAP_Origin, IAP_TYPE iapType, Scenario followUpScenario, Scenario followUpChainedScenario, Action onShown) { throw new System.NotImplementedException(); }


		// RVA: 0x47BA2A4 Offset: 0x47BA2A4 VA: 0x47BA2A4
		public void ShowPaywallGenericIAP(int IAP_Origin, IAP_TYPE iapType, string paywallName, Scenario followUpScenario, Scenario followUpChainedScenario, Action onShown) { throw new System.NotImplementedException(); }


		// RVA: 0x47BA2F8 Offset: 0x47BA2F8 VA: 0x47BA2F8
		public void ShowBitizenshipPaywallWithIAPOrigin(int IAP_Origin) { throw new System.NotImplementedException(); }


		// RVA: 0x47BA3F4 Offset: 0x47BA3F4 VA: 0x47BA3F4
		public void ShowGodModePaywallWithIAPOrigin(int IAP_Origin) { throw new System.NotImplementedException(); }


		// RVA: 0x47BA444 Offset: 0x47BA444 VA: 0x47BA444
		public void LaunchBitizenshipPaywall() { throw new System.NotImplementedException(); }


		// RVA: 0x47BA494 Offset: 0x47BA494 VA: 0x47BA494
		public void LaunchBitizenshipPaywallFromAdDismiss() { throw new System.NotImplementedException(); }


		// RVA: 0x47BA4E4 Offset: 0x47BA4E4 VA: 0x47BA4E4
		public void ShowGDPRPolicy(Action _startSDKAction) { throw new System.NotImplementedException(); }


		// RVA: 0x47BA63C Offset: 0x47BA63C VA: 0x47BA63C
		private IEnumerator RevealGDPRPolicyNextFrame(Action _startSDKAction) { throw new System.NotImplementedException(); }


		// RVA: 0x47B7FB8 Offset: 0x47B7FB8 VA: 0x47B7FB8
		public void CheckMissionVarsAndUpdateAdBannerExistance() { throw new System.NotImplementedException(); }


		// RVA: 0x47BA6D4 Offset: 0x47BA6D4 VA: 0x47BA6D4
		public void TurnOffAdBannerBacker() { throw new System.NotImplementedException(); }


		// RVA: 0x47BA894 Offset: 0x47BA894 VA: 0x47BA894
		public void StartAdBannerBacker() { throw new System.NotImplementedException(); }


		// RVA: 0x47BA97C Offset: 0x47BA97C VA: 0x47BA97C
		public void UpdateAdBannerBackerScale() { throw new System.NotImplementedException(); }


		// RVA: 0x47BA980 Offset: 0x47BA980 VA: 0x47BA980
		public RectTransform get_VisibleAdBannerRect() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAA3C Offset: 0x47BAA3C VA: 0x47BAA3C
		public float GetAdBannerHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAA58 Offset: 0x47BAA58 VA: 0x47BAA58
		public void ShowAdBannerBacker() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAAF8 Offset: 0x47BAAF8 VA: 0x47BAAF8
		public void HideAdBannerBacker() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAB98 Offset: 0x47BAB98 VA: 0x47BAB98
		public string GetScenarioCustomSoundFileName() { throw new System.NotImplementedException(); }


		// RVA: 0x47BABB4 Offset: 0x47BABB4 VA: 0x47BABB4
		public void DoDamage(int damage, bool includeSound = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47BABD0 Offset: 0x47BABD0 VA: 0x47BABD0
		public void ShowScenario(Scenario scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47BABF4 Offset: 0x47BABF4 VA: 0x47BABF4
		public void UpdateDarklyButtons() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAC10 Offset: 0x47BAC10 VA: 0x47BAC10
		public void InjectScenario(Scenario scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47BAC84 Offset: 0x47BAC84 VA: 0x47BAC84
		public void ShowBoost(int attribute, ScenarioBoost boostScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47BACA0 Offset: 0x47BACA0 VA: 0x47BACA0
		public void HideBoosts() { throw new System.NotImplementedException(); }


		// RVA: 0x47BACBC Offset: 0x47BACBC VA: 0x47BACBC
		public void RemoveBoosts() { throw new System.NotImplementedException(); }


		// RVA: 0x47BACD8 Offset: 0x47BACD8 VA: 0x47BACD8
		public void UpdateChallengeButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47BACF4 Offset: 0x47BACF4 VA: 0x47BACF4
		public void UpdateBitizenBadges() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAD10 Offset: 0x47BAD10 VA: 0x47BAD10
		public void ShowFullScreenBlocker() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAD30 Offset: 0x47BAD30 VA: 0x47BAD30
		public void HideFullScreenBlocker() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAD50 Offset: 0x47BAD50 VA: 0x47BAD50
		public void ShowBannerForAchievementType(string achievement, int type) { throw new System.NotImplementedException(); }


		// RVA: 0x47BAD6C Offset: 0x47BAD6C VA: 0x47BAD6C
		public bool get_IsAchievementBannerShowing() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAE30 Offset: 0x47BAE30 VA: 0x47BAE30
		public Transform get_BannerLayer() { throw new System.NotImplementedException(); }


		// RVA: 0x47BAEF8 Offset: 0x47BAEF8 VA: 0x47BAEF8
		public bool IsOnHomeScreen() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB044 Offset: 0x47BB044 VA: 0x47BB044
		public void ShowCustomBanner(Sprite icon, string title, string description, Color titleColor, string accessibilityText) { throw new System.NotImplementedException(); }


		// RVA: 0x47BA038 Offset: 0x47BA038 VA: 0x47BA038
		public void ShowChallengeTakeoverForChallenge(int challengeID) { throw new System.NotImplementedException(); }


		// RVA: 0x47BB060 Offset: 0x47BB060 VA: 0x47BB060
		public LIFE_EVENT_THEME_NAME GetLifeEventTheme() { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		public T CreateSupportObject<T>(IguiOptions boxedOptions, Transform parent) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58C1574 Offset: 0x58C1574 VA: 0x58C1574
		|-UIManager.CreateSupportObject<object>
		|
		|-RVA: 0x58C1728 Offset: 0x58C1728 VA: 0x58C1728
		|-UIManager.CreateSupportObject<__Il2CppFullySharedGenericType>
		*/

		// RVA: 0x47BB27C Offset: 0x47BB27C VA: 0x47BB27C
		public float GetTopSafeAreaHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB298 Offset: 0x47BB298 VA: 0x47BB298
		public float GetBottomSafeAreaHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB2B4 Offset: 0x47BB2B4 VA: 0x47BB2B4
		public float GetNavBarHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB2DC Offset: 0x47BB2DC VA: 0x47BB2DC
		public void MainMenuButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9EE8 Offset: 0x47B9EE8 VA: 0x47B9EE8
		public void HideChallengeNavBarButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB470 Offset: 0x47BB470 VA: 0x47BB470
		public void ShowChallengeNavBarButton(int challengID = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x47BB500 Offset: 0x47BB500 VA: 0x47BB500
		public void UpdateChallengeNavBarButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB524 Offset: 0x47BB524 VA: 0x47BB524
		public void HideSnowWhenMenuOpensInTheWinter() { throw new System.NotImplementedException(); }


		// RVA: 0x47B2EBC Offset: 0x47B2EBC VA: 0x47B2EBC
		public void UnHideSnowWhenMenuClosesInWinter() { throw new System.NotImplementedException(); }


		// RVA: 0x47B2AFC Offset: 0x47B2AFC VA: 0x47B2AFC
		public float GetHeroBarHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB540 Offset: 0x47BB540 VA: 0x47BB540
		public void HeroBarButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB5B4 Offset: 0x47BB5B4 VA: 0x47BB5B4
		public void HeroBarSwap() { throw new System.NotImplementedException(); }


		// RVA: 0x47BA920 Offset: 0x47BA920 VA: 0x47BA920
		private IEnumerator ResetScrollViewOnNextFrame() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB708 Offset: 0x47BB708 VA: 0x47BB708
		public float GetLowerPanelHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB798 Offset: 0x47BB798 VA: 0x47BB798
		public void UpdateAgeDownButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB7B8 Offset: 0x47BB7B8 VA: 0x47BB7B8
		public bool IsTButtonActiveAndAvailable(int TIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x47BB7D4 Offset: 0x47BB7D4 VA: 0x47BB7D4
		public int GetT1ButtonState() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB7F0 Offset: 0x47BB7F0 VA: 0x47BB7F0
		private void DoBigButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB918 Offset: 0x47BB918 VA: 0x47BB918
		private void DoAgeDown() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB978 Offset: 0x47BB978 VA: 0x47BB978
		private void DoButton1() { throw new System.NotImplementedException(); }


		// RVA: 0x47BB9E0 Offset: 0x47BB9E0 VA: 0x47BB9E0
		private void DoButton2() { throw new System.NotImplementedException(); }


		// RVA: 0x47BBA48 Offset: 0x47BBA48 VA: 0x47BBA48
		private void DoButton3() { throw new System.NotImplementedException(); }


		// RVA: 0x47BBAB0 Offset: 0x47BBAB0 VA: 0x47BBAB0
		private void DoButton4() { throw new System.NotImplementedException(); }


		// RVA: 0x47BBB18 Offset: 0x47BBB18 VA: 0x47BBB18
		public void SetDoStockMarketUpdate(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x47BBBDC Offset: 0x47BBBDC VA: 0x47BBBDC
		public void SetDoPortfolioUpdate(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x47BBCA0 Offset: 0x47BBCA0 VA: 0x47BBCA0
		public void ShowList(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x47BBCCC Offset: 0x47BBCCC VA: 0x47BBCCC
		public void ShowList(List list, bool isAnimated = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47BBCF8 Offset: 0x47BBCF8 VA: 0x47BBCF8
		public void ShowList(List list, bool isAnimated, Action<bool> onPresentationCompleted, Func<bool> canPresent, int parentListItemIndex = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x47BBD28 Offset: 0x47BBD28 VA: 0x47BBD28
		public void DismissAllListsAndShowList(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x47BBDA8 Offset: 0x47BBDA8 VA: 0x47BBDA8
		public void DismissAllLists(bool isAnimated) { throw new System.NotImplementedException(); }


		// RVA: 0x47BBDB0 Offset: 0x47BBDB0 VA: 0x47BBDB0
		public void DismissAllLists(bool isAnimated, bool recordBreadcrumbs) { throw new System.NotImplementedException(); }


		// RVA: 0x47BBEDC Offset: 0x47BBEDC VA: 0x47BBEDC
		public void UpdateList(List list, bool doParentListItemUpdate) { throw new System.NotImplementedException(); }


		// RVA: 0x47BBF04 Offset: 0x47BBF04 VA: 0x47BBF04
		public void UpdateListItemsForBitizenship() { throw new System.NotImplementedException(); }


		// RVA: 0x47BBF2C Offset: 0x47BBF2C VA: 0x47BBF2C
		public void UpdateListsForListItemsContainingEmojiAndTitle(string emojiString, string titleString, float barValue = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x47BC018 Offset: 0x47BC018 VA: 0x47BC018
		public void UpdateSubTitleForListsForListItemsContainingTitle(string titleString, string newSubTitle) { throw new System.NotImplementedException(); }


		// RVA: 0x47B1938 Offset: 0x47B1938 VA: 0x47B1938
		public bool IsListOnScreen() { throw new System.NotImplementedException(); }


		// RVA: 0x47BC0F0 Offset: 0x47BC0F0 VA: 0x47BC0F0
		public bool IsListOnScreenAndIsThatListOfMenuType() { throw new System.NotImplementedException(); }


		// RVA: 0x47BC1B4 Offset: 0x47BC1B4 VA: 0x47BC1B4
		public int GetCurrentListSortState() { throw new System.NotImplementedException(); }


		// RVA: 0x47BC1DC Offset: 0x47BC1DC VA: 0x47BC1DC
		public string GetCurrentListTitle() { throw new System.NotImplementedException(); }


		// RVA: 0x47B58BC Offset: 0x47B58BC VA: 0x47B58BC
		public int GetNumberOfListsInExistence() { throw new System.NotImplementedException(); }


		// RVA: 0x47B5D64 Offset: 0x47B5D64 VA: 0x47B5D64
		public List<UIList> GetAllLists() { throw new System.NotImplementedException(); }


		// RVA: 0x47BC204 Offset: 0x47BC204 VA: 0x47BC204
		public void ShowListAlertCustomPeople() { throw new System.NotImplementedException(); }


		// RVA: 0x47BC230 Offset: 0x47BC230 VA: 0x47BC230
		public void ScrollCheckForBlindUserControls(bool isScrollingUp) { throw new System.NotImplementedException(); }


		// RVA: 0x47B692C Offset: 0x47B692C VA: 0x47B692C
		public void LifeLogScrollToBottom(bool isAnimated) { throw new System.NotImplementedException(); }


		// RVA: 0x47BC24C Offset: 0x47BC24C VA: 0x47BC24C
		public void ConstructLifeLogOnceAvailable(ArrayList LogArray, ArrayList IntraYears, int AgeAtLogStart = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x47BC2DC Offset: 0x47BC2DC VA: 0x47BC2DC
		private IEnumerator WaitForLifeLogToBeAvailable(ArrayList LogArray, ArrayList IntraYears, int AgeAtLogStart = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x47BC390 Offset: 0x47BC390 VA: 0x47BC390
		public void UpdateLifeLogTextSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47BC3AC Offset: 0x47BC3AC VA: 0x47BC3AC
		public bool ShouldShowMultiPurposeButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47B92FC Offset: 0x47B92FC VA: 0x47B92FC
		private void SetupLifeLog(bool newLife = True, bool serialization = False) { throw new System.NotImplementedException(); }

		// RVA: 0x47BC44C Offset: 0x47BC44C VA: 0x47BC44C
		public void AgeUp(LifeLogIntraYear intraYear) { throw new System.NotImplementedException(); }


		// RVA: 0x47BC468 Offset: 0x47BC468 VA: 0x47BC468
		public void AddEventToCurrentYear(string lifeEvent) { throw new System.NotImplementedException(); }


		// RVA: 0x47BC484 Offset: 0x47BC484 VA: 0x47BC484
		public float GetLifeLogBirthEntriesHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47B80BC Offset: 0x47B80BC VA: 0x47B80BC
		public void UpdateTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x47BC4A0 Offset: 0x47BC4A0 VA: 0x47BC4A0
		public void UpdateLanguage(string language) { throw new System.NotImplementedException(); }


		// RVA: 0x47BC4EC Offset: 0x47BC4EC VA: 0x47BC4EC
		public void ShowTranslationFailureWarning() { throw new System.NotImplementedException(); }


		// RVA: 0x47BC56C Offset: 0x47BC56C VA: 0x47BC56C
		public void UpdateOccupationString(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47BC588 Offset: 0x47BC588 VA: 0x47BC588
		public void RefreshUI(int T1ButtonState, string heroFullName, string occupationString, string bankBalanceString, Color bankBalanceColor, string heroCountryCode, Sprite occupationImage) { throw new System.NotImplementedException(); }


		// RVA: 0x47BC784 Offset: 0x47BC784 VA: 0x47BC784
		public void ShowGravestone() { throw new System.NotImplementedException(); }


		// RVA: 0x47BC830 Offset: 0x47BC830 VA: 0x47BC830
		public void ShowGravestone(Grave grave, bool includeJournal, bool includeBulldozer) { throw new System.NotImplementedException(); }


		// RVA: 0x47BC9FC Offset: 0x47BC9FC VA: 0x47BC9FC
		public void GravestonePostRemovalProcess() { throw new System.NotImplementedException(); }


		// RVA: 0x47BCA04 Offset: 0x47BCA04 VA: 0x47BCA04
		public void Challenge2XRewardOpen() { throw new System.NotImplementedException(); }


		// RVA: 0x47BCA64 Offset: 0x47BCA64 VA: 0x47BCA64
		private void Challenge2XRewardOpenCo() { throw new System.NotImplementedException(); }


		// RVA: 0x47BCADC Offset: 0x47BCADC VA: 0x47BCADC
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x47BCB48 Offset: 0x47BCB48 VA: 0x47BCB48
		private bool <WaitForLifeLogToBeAvailable>b__177_0() { throw new System.NotImplementedException(); }

	}

}
