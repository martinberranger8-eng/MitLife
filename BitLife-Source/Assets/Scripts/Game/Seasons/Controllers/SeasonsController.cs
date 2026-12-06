namespace Game.Seasons.Controllers
{
	public class SeasonsController // TypeDefIndex: 8587
	{
		// Fields
		public const string NoSeason = "noseason";
		private const string SeasonsCurrentStreakKey = "SEASONS_CURRENT_STREAK_DAY";
		private const string SeasonsPlayerCurrencyKey = "PREVIOUS_SEASONS_PLAYER_CURRENCY";
		public static Action<SeasonsItemType, SeasonPanelAnimationAction> OnPanelAnimationAction; // 0x0
		[CompilerGenerated]
		private static Action OnSeasionsDataAvailable; // 0x8
		private static SeasonsSettings _settings; // 0x10
		private static string _loadedSeason; // 0x18
		private static List<SeasonsController.SeasonsLoadMode> _loadMode; // 0x20
		private static IDisposable _rewardSubscription; // 0x28
		private static int _rewardGeneration; // 0x30
		private static string _rewardMode; // 0x38
		private static string _rewardAccount; // 0x40
		private static bool _gameReady; // 0x48
		private static bool _onboardingReady; // 0x49
		private static bool _rewardStartupStarted; // 0x4A
		public static SeasonsGameSettings SeasonsGameSettings; // 0x50
		public static SeasonsInfoButtonController SeasonsInfoButtonController; // 0x58
		[CompilerGenerated]
		private static SeasonModel <Data>k__BackingField; // 0x60
		[CompilerGenerated]
		private static SeasonsViewController <ViewController>k__BackingField; // 0x68
		[CompilerGenerated]
		private static SeasonsNarrativeController <NarrativeController>k__BackingField; // 0x70
		[CompilerGenerated]
		private static SeasonsObjectiveController <ObjectiveController>k__BackingField; // 0x78
		[CompilerGenerated]
		private static SeasonsAssetsController <SeasonsAssetsController>k__BackingField; // 0x80
		[CompilerGenerated]
		private static SeasonsBarMessageController <BarMessageController>k__BackingField; // 0x88
		public static bool DebugOverrideSeasonalCommunityGoalsEnabled; // 0x90
		public static bool DebugOverrideShopEnabled; // 0x91
		[CompilerGenerated]
		private static Action<SeasonTimeInfo> OnSeasonTimeChanged; // 0x98
		public const string ItemActionShowHuntList = "Show Hunt List";
		public const string ItemActionShowCommunityFromMain = "Show Community From Main";
		[CompilerGenerated]
		private static Action<SeasonModel> OnUserUpdatedData; // 0xA0
		private static Coroutine streakTimerCoroutine; // 0xA8
		[CompilerGenerated]
		private static SeasonTimeInfo <TimeElapsed>k__BackingField; // 0xB0

		// Properties
		public static bool OnboardingReady { get; }
		public static string NextSeasonName { get; }
		public static string SeasonName { get; }
		public static string SeasonShortName { get; }
		public static string NextSeasonShortName { get; }
		public static string SeasonDescription { get; }
		public static SeasonModel Data { get; set; }
		public static SeasonsViewController ViewController { get; set; }
		public static SeasonsNarrativeController NarrativeController { get; set; }
		public static SeasonsObjectiveController ObjectiveController { get; set; }
		public static SeasonsAssetsController SeasonsAssetsController { get; set; }
		public static SeasonsBarMessageController BarMessageController { get; set; }
		private static bool HasRewardAssignment { get; }
		public static bool RewardExperienceResolved { get; }
		public static bool HasActiveLife { get; }
		public static SeasonTimeInfo TimeElapsed { get; set; }
		public static bool CanStartDailyRewards { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49E6004 Offset: 0x49E6004 VA: 0x49E6004
		public static void add_OnSeasionsDataAvailable(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E60F4 Offset: 0x49E60F4 VA: 0x49E60F4
		public static void remove_OnSeasionsDataAvailable(Action value) { throw new System.NotImplementedException(); }


		// RVA: 0x49E61E4 Offset: 0x49E61E4 VA: 0x49E61E4
		public static bool get_OnboardingReady() { throw new System.NotImplementedException(); }


		// RVA: 0x49E6260 Offset: 0x49E6260 VA: 0x49E6260
		public static string get_NextSeasonName() { throw new System.NotImplementedException(); }


		// RVA: 0x49E62E0 Offset: 0x49E62E0 VA: 0x49E62E0
		public static string get_SeasonName() { throw new System.NotImplementedException(); }


		// RVA: 0x49E6360 Offset: 0x49E6360 VA: 0x49E6360
		public static string get_SeasonShortName() { throw new System.NotImplementedException(); }


		// RVA: 0x49E63E0 Offset: 0x49E63E0 VA: 0x49E63E0
		public static string get_NextSeasonShortName() { throw new System.NotImplementedException(); }


		// RVA: 0x49E6460 Offset: 0x49E6460 VA: 0x49E6460
		public static string get_SeasonDescription() { throw new System.NotImplementedException(); }


		// RVA: 0x49E5A94 Offset: 0x49E5A94 VA: 0x49E5A94
		public static bool IsActive() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6948 Offset: 0x49E6948 VA: 0x49E6948
		public static SeasonModel get_Data() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E69C4 Offset: 0x49E69C4 VA: 0x49E69C4
		private static void set_Data(SeasonModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6A50 Offset: 0x49E6A50 VA: 0x49E6A50
		public static SeasonsViewController get_ViewController() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6ACC Offset: 0x49E6ACC VA: 0x49E6ACC
		private static void set_ViewController(SeasonsViewController value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6B58 Offset: 0x49E6B58 VA: 0x49E6B58
		public static SeasonsNarrativeController get_NarrativeController() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6BD4 Offset: 0x49E6BD4 VA: 0x49E6BD4
		private static void set_NarrativeController(SeasonsNarrativeController value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6C60 Offset: 0x49E6C60 VA: 0x49E6C60
		public static SeasonsObjectiveController get_ObjectiveController() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6CDC Offset: 0x49E6CDC VA: 0x49E6CDC
		private static void set_ObjectiveController(SeasonsObjectiveController value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6D68 Offset: 0x49E6D68 VA: 0x49E6D68
		public static SeasonsAssetsController get_SeasonsAssetsController() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6DE4 Offset: 0x49E6DE4 VA: 0x49E6DE4
		private static void set_SeasonsAssetsController(SeasonsAssetsController value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6E70 Offset: 0x49E6E70 VA: 0x49E6E70
		public static SeasonsBarMessageController get_BarMessageController() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E6EEC Offset: 0x49E6EEC VA: 0x49E6EEC
		private static void set_BarMessageController(SeasonsBarMessageController value) { throw new System.NotImplementedException(); }


		// RVA: 0x49DF88C Offset: 0x49DF88C VA: 0x49DF88C
		public static bool IsSeasonalCommunityGoalsEnabled() { throw new System.NotImplementedException(); }


		// RVA: 0x49E6F78 Offset: 0x49E6F78 VA: 0x49E6F78
		public static bool IsShopEnabled() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x49E7108 Offset: 0x49E7108 VA: 0x49E7108
		private static void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x49E77A0 Offset: 0x49E77A0 VA: 0x49E77A0
		private static void SubscribeRewardExperience() { throw new System.NotImplementedException(); }


		// RVA: 0x49E7BD0 Offset: 0x49E7BD0 VA: 0x49E7BD0
		private static void TryStartRewardExperience() { throw new System.NotImplementedException(); }


		// RVA: 0x49E7D64 Offset: 0x49E7D64 VA: 0x49E7D64
		private static bool get_HasRewardAssignment() { throw new System.NotImplementedException(); }


		// RVA: 0x49E8240 Offset: 0x49E8240 VA: 0x49E8240
		public static bool get_RewardExperienceResolved() { throw new System.NotImplementedException(); }


		// RVA: 0x49E7ED0 Offset: 0x49E7ED0 VA: 0x49E7ED0
		private static void StartSeasons() { throw new System.NotImplementedException(); }


		// RVA: 0x49E83E4 Offset: 0x49E83E4 VA: 0x49E83E4
		private static void StartSeasonsLoader() { throw new System.NotImplementedException(); }


		// RVA: 0x49E8748 Offset: 0x49E8748 VA: 0x49E8748
		public static List<SeasonsController.SeasonsLoadMode> GetLoadMode() { throw new System.NotImplementedException(); }


		// RVA: 0x49E8EE0 Offset: 0x49E8EE0 VA: 0x49E8EE0
		private static void LoadConfiguredSeason(Action finished) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E90F8 Offset: 0x49E90F8 VA: 0x49E90F8
		public static void add_OnSeasonTimeChanged(Action<SeasonTimeInfo> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E920C Offset: 0x49E920C VA: 0x49E920C
		public static void remove_OnSeasonTimeChanged(Action<SeasonTimeInfo> value) { throw new System.NotImplementedException(); }


		// RVA: 0x49E9320 Offset: 0x49E9320 VA: 0x49E9320
		public static void ItemActionPerformed(ListItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x49EA24C Offset: 0x49EA24C VA: 0x49EA24C
		private static void DebugItemActionPerformed(ListItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x49E9A50 Offset: 0x49E9A50 VA: 0x49E9A50
		private static void ShowFirstOpenObjectOrNone() { throw new System.NotImplementedException(); }


		// RVA: 0x49E9D14 Offset: 0x49E9D14 VA: 0x49E9D14
		private static void ShowObjectLocation(string location) { throw new System.NotImplementedException(); }


		// RVA: 0x49EA590 Offset: 0x49EA590 VA: 0x49EA590
		public static void ItemActionPerformedForShop(ListItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x49E552C Offset: 0x49E552C VA: 0x49E552C
		public static void AddTimeElapsedListener(Action<SeasonTimeInfo> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x49EA9E8 Offset: 0x49EA9E8 VA: 0x49EA9E8
		public static void RemoveTimeElapsedListener(Action<SeasonTimeInfo> callback) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49EAA68 Offset: 0x49EAA68 VA: 0x49EAA68
		public static void add_OnUserUpdatedData(Action<SeasonModel> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49EAB7C Offset: 0x49EAB7C VA: 0x49EAB7C
		public static void remove_OnUserUpdatedData(Action<SeasonModel> value) { throw new System.NotImplementedException(); }


		// RVA: 0x49DEEF4 Offset: 0x49DEEF4 VA: 0x49DEEF4
		public static void NotifyUserUpdatedData() { throw new System.NotImplementedException(); }


		// RVA: 0x49EAC90 Offset: 0x49EAC90 VA: 0x49EAC90
		public static SeasonObjectiveModel GetObjective(string objectiveId) { throw new System.NotImplementedException(); }


		// RVA: 0x49EAE20 Offset: 0x49EAE20 VA: 0x49EAE20
		private static void LoadSeasonsData(string seasonId, Action<SeasonModel, SeasonModelError> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x49E8B9C Offset: 0x49E8B9C VA: 0x49E8B9C
		public static void LoadSeason(string seasonId, bool loadAssets = True, Action finished) { throw new System.NotImplementedException(); }

		// RVA: 0x49EB024 Offset: 0x49EB024 VA: 0x49EB024
		private static bool IsCurrentSeasonEnded(SeasonModel data, out string nextSeasonId) { throw new System.NotImplementedException(); }


		// RVA: 0x49EB28C Offset: 0x49EB28C VA: 0x49EB28C
		private static void Retry(int delay = 30, bool checkForActiveSeason = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49EB424 Offset: 0x49EB424 VA: 0x49EB424
		public static void RefreshSeason(Action callback) { throw new System.NotImplementedException(); }


		// RVA: 0x49EB584 Offset: 0x49EB584 VA: 0x49EB584
		private static void SetData(SeasonModel data) { throw new System.NotImplementedException(); }


		// RVA: 0x49EBC54 Offset: 0x49EBC54 VA: 0x49EBC54
		public static void ShowWelcomeBadge() { throw new System.NotImplementedException(); }


		// RVA: 0x49EBF74 Offset: 0x49EBF74 VA: 0x49EBF74
		public static void ShowActivateBattlePass() { throw new System.NotImplementedException(); }


		// RVA: 0x49EC0E4 Offset: 0x49EC0E4 VA: 0x49EC0E4
		public static bool get_HasActiveLife() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49EC164 Offset: 0x49EC164 VA: 0x49EC164
		public static SeasonTimeInfo get_TimeElapsed() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49EC1E0 Offset: 0x49EC1E0 VA: 0x49EC1E0
		private static void set_TimeElapsed(SeasonTimeInfo value) { throw new System.NotImplementedException(); }


		// RVA: 0x49EC26C Offset: 0x49EC26C VA: 0x49EC26C
		private static void StopTimer() { throw new System.NotImplementedException(); }


		// RVA: 0x49EC3E4 Offset: 0x49EC3E4 VA: 0x49EC3E4
		private static void StartTimer(Action action) { throw new System.NotImplementedException(); }


		// RVA: 0x49EC594 Offset: 0x49EC594 VA: 0x49EC594
		private static IEnumerator RunTimer() { throw new System.NotImplementedException(); }


		// RVA: 0x49EC61C Offset: 0x49EC61C VA: 0x49EC61C
		private static bool NotifyTime() { throw new System.NotImplementedException(); }


		// RVA: 0x49EA750 Offset: 0x49EA750 VA: 0x49EA750
		private static bool NotifyTime(Action<SeasonTimeInfo> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x49EA15C Offset: 0x49EA15C VA: 0x49EA15C
		public static void LoadNarrative(string narrativeId, bool watchedRv, Action<LoadNarrativeState> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x49EA4B0 Offset: 0x49EA4B0 VA: 0x49EA4B0
		public static bool IsPremiumRewardAvailable() { throw new System.NotImplementedException(); }


		// RVA: 0x49EC698 Offset: 0x49EC698 VA: 0x49EC698
		public static bool IsStreakJeopardy() { throw new System.NotImplementedException(); }


		// RVA: 0x49EA374 Offset: 0x49EA374 VA: 0x49EA374
		public static STREAK_STATUS GetStreakState() { throw new System.NotImplementedException(); }


		// RVA: 0x49EC7D0 Offset: 0x49EC7D0 VA: 0x49EC7D0
		public static string GetCurrentSeasonId() { throw new System.NotImplementedException(); }


		// RVA: 0x49EC84C Offset: 0x49EC84C VA: 0x49EC84C
		public static bool IsCurrentLifeTimedOut() { throw new System.NotImplementedException(); }


		// RVA: 0x49EC938 Offset: 0x49EC938 VA: 0x49EC938
		public static bool IsNextSeasonLoaded() { throw new System.NotImplementedException(); }


		// RVA: 0x49EC9EC Offset: 0x49EC9EC VA: 0x49EC9EC
		public static DateTime GetNextSeasonDate() { throw new System.NotImplementedException(); }


		// RVA: 0x49E5CB0 Offset: 0x49E5CB0 VA: 0x49E5CB0
		public static bool TryGetNextSeasonTimeUntilStart(out Nullable<TimeSpan> time, out string name) { throw new System.NotImplementedException(); }


		// RVA: 0x49ECAF4 Offset: 0x49ECAF4 VA: 0x49ECAF4
		public static void AddExtraCreditsToPlayer(int extraCredits) { throw new System.NotImplementedException(); }


		// RVA: 0x49ECC2C Offset: 0x49ECC2C VA: 0x49ECC2C
		public static int GetTotalTasksCompletedForDay() { throw new System.NotImplementedException(); }


		// RVA: 0x49ECED0 Offset: 0x49ECED0 VA: 0x49ECED0
		public static int GetTotalTasksForDay() { throw new System.NotImplementedException(); }


		// RVA: 0x49ED0A8 Offset: 0x49ED0A8 VA: 0x49ED0A8
		public static int GetTotalBonusTasksCompletedForDay() { throw new System.NotImplementedException(); }


		// RVA: 0x49ED34C Offset: 0x49ED34C VA: 0x49ED34C
		public static int GetTotalBonusTasksForDay() { throw new System.NotImplementedException(); }


		// RVA: 0x49EBEB8 Offset: 0x49EBEB8 VA: 0x49EBEB8
		public static SeasonsSettingsWelcome GetWelcomeData() { throw new System.NotImplementedException(); }


		// RVA: 0x49ED524 Offset: 0x49ED524 VA: 0x49ED524
		public static void GetSeasonalActivities(ArrayList listItems) { throw new System.NotImplementedException(); }


		// RVA: 0x49ED728 Offset: 0x49ED728 VA: 0x49ED728
		public static List GetCommunityGoalRewardsList() { throw new System.NotImplementedException(); }


		// RVA: 0x49EDCE8 Offset: 0x49EDCE8 VA: 0x49EDCE8
		public static bool IsSeasonalActivityUnlocked(REWARD_TYPES itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x49EDEB4 Offset: 0x49EDEB4 VA: 0x49EDEB4
		public static SeasonsSettings GetSettings() { throw new System.NotImplementedException(); }


		// RVA: 0x49EDF30 Offset: 0x49EDF30 VA: 0x49EDF30
		public static bool IsInvalidGameStateForCustomLife() { throw new System.NotImplementedException(); }


		// RVA: 0x49EE068 Offset: 0x49EE068 VA: 0x49EE068
		public static bool IsStreaksUIHidden() { throw new System.NotImplementedException(); }


		// RVA: 0x49EE118 Offset: 0x49EE118 VA: 0x49EE118
		public static void Logout() { throw new System.NotImplementedException(); }


		// RVA: 0x49EE4E8 Offset: 0x49EE4E8 VA: 0x49EE4E8
		public static void SetCurrentStreakDayInfoButton() { throw new System.NotImplementedException(); }


		// RVA: 0x49EE688 Offset: 0x49EE688 VA: 0x49EE688
		private static void CheckTimedData() { throw new System.NotImplementedException(); }


		// RVA: 0x49DE9B4 Offset: 0x49DE9B4 VA: 0x49DE9B4
		public static bool IsNoSeason() { throw new System.NotImplementedException(); }


		// RVA: 0x49EBBBC Offset: 0x49EBBBC VA: 0x49EBBBC
		public static bool IsStreakOnly() { throw new System.NotImplementedException(); }


		// RVA: 0x49EEA7C Offset: 0x49EEA7C VA: 0x49EEA7C
		public static bool IsSeasonLoadedMode() { throw new System.NotImplementedException(); }


		// RVA: 0x49DFFD0 Offset: 0x49DFFD0 VA: 0x49DFFD0
		public static bool IsSeasonUnlockedForPlayer() { throw new System.NotImplementedException(); }


		// RVA: 0x49DEA2C Offset: 0x49DEA2C VA: 0x49DEA2C
		public static void AddCreditsToPlayer(int extraCredits) { throw new System.NotImplementedException(); }


		// RVA: 0x49DE6C8 Offset: 0x49DE6C8 VA: 0x49DE6C8
		public static void AddObjectiveCompleted(PlayerObjectivesCompletion objective, bool isVip) { throw new System.NotImplementedException(); }


		// RVA: 0x49EEB14 Offset: 0x49EEB14 VA: 0x49EEB14
		public static string GetCurrentDailyAdventureName() { throw new System.NotImplementedException(); }


		// RVA: 0x49EEC10 Offset: 0x49EEC10 VA: 0x49EEC10
		public static List<CommunityGoalDataModel> GetCommunityGoals() { throw new System.NotImplementedException(); }


		// RVA: 0x49EECF0 Offset: 0x49EECF0 VA: 0x49EECF0
		public static bool HasClaimItems() { throw new System.NotImplementedException(); }


		// RVA: 0x49E6554 Offset: 0x49E6554 VA: 0x49E6554
		public static bool IsLoadedSeasonWithinTime() { throw new System.NotImplementedException(); }


		// RVA: 0x49EF06C Offset: 0x49EF06C VA: 0x49EF06C
		public static int GetBitsMarginal(TrackItemModel itemData) { throw new System.NotImplementedException(); }


		// RVA: 0x49EF3EC Offset: 0x49EF3EC VA: 0x49EF3EC
		public static void SaveNewPlayerCurrencyBalance() { throw new System.NotImplementedException(); }


		// RVA: 0x49EF6C8 Offset: 0x49EF6C8 VA: 0x49EF6C8
		public static void CheckOldPlayerCurrencyBalance() { throw new System.NotImplementedException(); }


		// RVA: 0x49DF414 Offset: 0x49DF414 VA: 0x49DF414
		public static bool IsStreakActive() { throw new System.NotImplementedException(); }


		// RVA: 0x49E7E28 Offset: 0x49E7E28 VA: 0x49E7E28
		public static bool IsDailyRewardsActive() { throw new System.NotImplementedException(); }


		// RVA: 0x49EFA94 Offset: 0x49EFA94 VA: 0x49EFA94
		public static bool get_CanStartDailyRewards() { throw new System.NotImplementedException(); }


		// RVA: 0x49EFBBC Offset: 0x49EFBBC VA: 0x49EFBBC
		public static string GetLastSeasonOrEmpty() { throw new System.NotImplementedException(); }


		// RVA: 0x49EFCF8 Offset: 0x49EFCF8 VA: 0x49EFCF8
		public static string GetEmojiStringForData(DataMyStuffCatalog itemData) { throw new System.NotImplementedException(); }


		// RVA: 0x49EFE64 Offset: 0x49EFE64 VA: 0x49EFE64
		public static bool IsDateCompatibleWithBattlePass(string createdAt) { throw new System.NotImplementedException(); }


		// RVA: 0x49F014C Offset: 0x49F014C VA: 0x49F014C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x49F0154 Offset: 0x49F0154 VA: 0x49F0154
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
