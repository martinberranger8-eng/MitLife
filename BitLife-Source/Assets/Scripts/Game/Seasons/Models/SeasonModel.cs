namespace Game.Seasons.Models
{
	public class SeasonModel // TypeDefIndex: 8526
	{
		// Fields
		[CompilerGenerated]
		private SeasonsPlayerDataModel <SeasonsPlayerData>k__BackingField; // 0x10
		[CompilerGenerated]
		private SeasonsDataModel <SeasonsData>k__BackingField; // 0x18
		[CompilerGenerated]
		private SeasonsStreakModel <StreakPlayerData>k__BackingField; // 0x20
		[CompilerGenerated]
		private List<SeasonRewardModelItem> <Rewards>k__BackingField; // 0x28
		public List<StuffItem> MyStuffItems; // 0x30

		// Properties
		public SeasonsPlayerDataModel SeasonsPlayerData { get; set; }
		public SeasonsDataModel SeasonsData { get; set; }
		public SeasonsStreakModel StreakPlayerData { get; set; }
		public List<SeasonRewardModelItem> Rewards { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49DDD10 Offset: 0x49DDD10 VA: 0x49DDD10
		public SeasonsPlayerDataModel get_SeasonsPlayerData() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49DDD18 Offset: 0x49DDD18 VA: 0x49DDD18
		public void set_SeasonsPlayerData(SeasonsPlayerDataModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49DDD20 Offset: 0x49DDD20 VA: 0x49DDD20
		public SeasonsDataModel get_SeasonsData() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49DDD28 Offset: 0x49DDD28 VA: 0x49DDD28
		public void set_SeasonsData(SeasonsDataModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49DDD30 Offset: 0x49DDD30 VA: 0x49DDD30
		public SeasonsStreakModel get_StreakPlayerData() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49DDD38 Offset: 0x49DDD38 VA: 0x49DDD38
		public void set_StreakPlayerData(SeasonsStreakModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49DDD40 Offset: 0x49DDD40 VA: 0x49DDD40
		public List<SeasonRewardModelItem> get_Rewards() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49DDD48 Offset: 0x49DDD48 VA: 0x49DDD48
		public void set_Rewards(List<SeasonRewardModelItem> value) { throw new System.NotImplementedException(); }


		// RVA: 0x49DDD50 Offset: 0x49DDD50 VA: 0x49DDD50
		public bool TryCompleteObjective(ObjectiveType objectiveType, out string objectiveId) { throw new System.NotImplementedException(); }


		// RVA: 0x49DDDD4 Offset: 0x49DDDD4 VA: 0x49DDDD4
		public bool CompleteObjective(string objectiveId) { throw new System.NotImplementedException(); }


		// RVA: 0x49DEFF4 Offset: 0x49DEFF4 VA: 0x49DEFF4
		public bool ForceCompleteStreakObjective(string objectiveId) { throw new System.NotImplementedException(); }


		// RVA: 0x49DEBB4 Offset: 0x49DEBB4 VA: 0x49DEBB4
		public void AwardStreakToPlayer(Action<bool> onResult) { throw new System.NotImplementedException(); }


		// RVA: 0x49DF500 Offset: 0x49DF500 VA: 0x49DF500
		public bool ContributeToCommunityGoal(string goalId) { throw new System.NotImplementedException(); }


		// RVA: 0x49DF4BC Offset: 0x49DF4BC VA: 0x49DF4BC
		private void FixStreakUI() { throw new System.NotImplementedException(); }


		// RVA: 0x49DFA24 Offset: 0x49DFA24 VA: 0x49DFA24
		public bool IsObjectiveCompleted(string objectiveId, bool vip = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49DFC10 Offset: 0x49DFC10 VA: 0x49DFC10
		public bool TryGetObjectivesProgress(out int completed, out int possible, bool vip = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49DFE10 Offset: 0x49DFE10 VA: 0x49DFE10
		public bool IsPremiumRewardAvailable() { throw new System.NotImplementedException(); }


		// RVA: 0x49DFE24 Offset: 0x49DFE24 VA: 0x49DFE24
		public void SetBattlePassPurchased() { throw new System.NotImplementedException(); }


		// RVA: 0x49E01CC Offset: 0x49E01CC VA: 0x49E01CC
		public int GetCompletionForNarrative() { throw new System.NotImplementedException(); }


		// RVA: 0x49E02A8 Offset: 0x49E02A8 VA: 0x49E02A8
		public void GetProgress(SeasonsItemType itemType, Action<SeasonProgressModel> result, int initialCredits = 0, float progression = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x49E0728 Offset: 0x49E0728 VA: 0x49E0728
		private SeasonProgressModel GetTrackProgress(int initialCredits, float progression) { throw new System.NotImplementedException(); }


		// RVA: 0x49E0740 Offset: 0x49E0740 VA: 0x49E0740
		public SeasonProgressModel GetTrackProgress(bool clampBits = True, bool local = True, int initialCredits = 0, float progression = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x49E0A24 Offset: 0x49E0A24 VA: 0x49E0A24
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49E0A2C Offset: 0x49E0A2C VA: 0x49E0A2C
		private bool <GetCompletionForNarrative>b__27_0(SeasonNarrativeCompletionModel t) { throw new System.NotImplementedException(); }

	}

}
