namespace Game.Seasons.Components
{
	public class UISeasons // TypeDefIndex: 8671
	{
		// Fields
		private static UISeasonsBar seasonsBar; // 0x0
		private static UISeasonsCommunityBar communityBar; // 0x8
		private static UISeasonsStreakBar streakBar; // 0x10
		private static UISeasonsDailyBar dailyRewardBar; // 0x18
		public static Action<UISeasonsBar, bool> OnShowSeasonsBar; // 0x20
		public static Action<UISeasonsCommunityBar, bool> OnShowCommunityBar; // 0x28
		public static Action<UISeasonsStreakBar, bool> OnShowStreakView; // 0x30
		public static Action<UISeasonsDailyBar, bool> OnShowDailyRewardView; // 0x38
		private static SeasonsViewController View; // 0x40
		private static Dictionary<SeasonsItemType, Action> SeasonsBarActions; // 0x48

		// Properties
		public static bool IsSeasonsBarVisible { get; }
		public static bool IsCommunityBarVisible { get; }
		public static bool IsStreakBarVisible { get; }
		public static bool IsDailyRewardBarVisible { get; }

		// Methods

		// RVA: 0x4A1A390 Offset: 0x4A1A390 VA: 0x4A1A390
		public static bool get_IsSeasonsBarVisible() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1A4AC Offset: 0x4A1A4AC VA: 0x4A1A4AC
		public static bool get_IsCommunityBarVisible() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1A5C8 Offset: 0x4A1A5C8 VA: 0x4A1A5C8
		public static bool get_IsStreakBarVisible() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1A6E4 Offset: 0x4A1A6E4 VA: 0x4A1A6E4
		public static bool get_IsDailyRewardBarVisible() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1A800 Offset: 0x4A1A800 VA: 0x4A1A800
		public static void ToggleSeasonsBar() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1AA38 Offset: 0x4A1AA38 VA: 0x4A1AA38
		public static void ToggleCommunityBar() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1ACA4 Offset: 0x4A1ACA4 VA: 0x4A1ACA4
		public static void ToggleStreakBar() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1AEE4 Offset: 0x4A1AEE4 VA: 0x4A1AEE4
		public static void ToggleDailyRewardBar() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B1C8 Offset: 0x4A1B1C8 VA: 0x4A1B1C8
		public static void SeasonsBarClicked(SeasonsItemType itemType) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B320 Offset: 0x4A1B320 VA: 0x4A1B320
		public static void StreakBarClicked(STREAK_STATUS streakStatus) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B450 Offset: 0x4A1B450 VA: 0x4A1B450
		public static void DailyRewardBarClicked() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B4C0 Offset: 0x4A1B4C0 VA: 0x4A1B4C0
		public static void TrackItemRedeemed(SeasonRedeemModel data, Action<bool> success) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B564 Offset: 0x4A1B564 VA: 0x4A1B564
		public static void Initialize(SeasonsViewController view) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B5F0 Offset: 0x4A1B5F0 VA: 0x4A1B5F0
		public static void Show() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B71C Offset: 0x4A1B71C VA: 0x4A1B71C
		public static void Hide() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B7D8 Offset: 0x4A1B7D8 VA: 0x4A1B7D8
		public static void ShowStreakOnly(bool show) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1A878 Offset: 0x4A1A878 VA: 0x4A1A878
		private static bool TryShowSeasonsBar(bool show) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1AAB0 Offset: 0x4A1AAB0 VA: 0x4A1AAB0
		private static bool TryShowCommunityBar(bool show) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1AD1C Offset: 0x4A1AD1C VA: 0x4A1AD1C
		private static bool TryShowStreakBar(bool show) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1C53C Offset: 0x4A1C53C VA: 0x4A1C53C
		public static void ShowDailyRewardBar(bool show) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1AF5C Offset: 0x4A1AF5C VA: 0x4A1AF5C
		private static bool TryShowDailyRewardBar(bool show) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1C82C Offset: 0x4A1C82C VA: 0x4A1C82C
		private static bool CanShowInSeason() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B848 Offset: 0x4A1B848 VA: 0x4A1B848
		private static bool CanShowSeasonsBar(bool show) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1BD1C Offset: 0x4A1BD1C VA: 0x4A1BD1C
		private static bool CanShowCommunityBar(bool show) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1B6AC Offset: 0x4A1B6AC VA: 0x4A1B6AC
		private static void Show(bool show) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		private static bool TryShow<T>(string resource, ref T result, bool show) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58C1EE8 Offset: 0x58C1EE8 VA: 0x58C1EE8
		|-UISeasons.TryShow<object>
		*/

		// RVA: 0x4A1C92C Offset: 0x4A1C92C VA: 0x4A1C92C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1C934 Offset: 0x4A1C934 VA: 0x4A1C934
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
