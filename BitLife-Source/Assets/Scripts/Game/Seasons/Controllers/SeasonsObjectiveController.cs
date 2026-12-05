namespace Game.Seasons.Controllers
{
	public class SeasonsObjectiveController // TypeDefIndex: 8620
	{
		// Fields
		private readonly List<string> _temporaryCompletedList; // 0x10
		private SeasonRewardModelItem _lastRewardedStory; // 0x18
		private static SeasonModel Data; // 0x0

		// Methods

		// RVA: 0x4A01500 Offset: 0x4A01500 VA: 0x4A01500
		public void SetData(SeasonModel data) { throw new System.NotImplementedException(); }


		// RVA: 0x4A01940 Offset: 0x4A01940 VA: 0x4A01940
		public bool AgeUpActivityCompletion(out List<string> objectives) { throw new System.NotImplementedException(); }


		// RVA: 0x4A01DAC Offset: 0x4A01DAC VA: 0x4A01DAC
		private static List<string> GetNewCompletedVipObjectives() { throw new System.NotImplementedException(); }


		// RVA: 0x4A023C0 Offset: 0x4A023C0 VA: 0x4A023C0
		private static bool CheckVipObjectCanBeCompleted(SeasonObjectiveModel vipObjective) { throw new System.NotImplementedException(); }


		// RVA: 0x4A02A50 Offset: 0x4A02A50 VA: 0x4A02A50
		private static bool IsObjectiveCompleted(string objectiveId, int currentSeasonStreak) { throw new System.NotImplementedException(); }


		// RVA: 0x4A02BC8 Offset: 0x4A02BC8 VA: 0x4A02BC8
		public void ForceAgeUpActivityCompletion() { throw new System.NotImplementedException(); }


		// RVA: 0x4A01584 Offset: 0x4A01584 VA: 0x4A01584
		private void CheckIfNeedToShowRewardIcon() { throw new System.NotImplementedException(); }


		// RVA: 0x4A02D14 Offset: 0x4A02D14 VA: 0x4A02D14
		public void CompleteObjectiveByType(ObjectiveType objectiveType, bool forceButton = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A03560 Offset: 0x4A03560 VA: 0x4A03560
		public bool CheckVipEventsCompletion() { throw new System.NotImplementedException(); }


		// RVA: 0x4A00ED0 Offset: 0x4A00ED0 VA: 0x4A00ED0
		public Scenario CompleteObjectiveByTypeWithScenario(List<ObjectiveType> objectives) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0365C Offset: 0x4A0365C VA: 0x4A0365C
		private Scenario ContributeToCommunityGoal(string goalType) { throw new System.NotImplementedException(); }


		// RVA: 0x4A03814 Offset: 0x4A03814 VA: 0x4A03814
		public Scenario ContributeToCommunityGoal(CommunityGoalType goalType) { throw new System.NotImplementedException(); }


		// RVA: 0x4A03880 Offset: 0x4A03880 VA: 0x4A03880
		public Scenario ContributeToCommunityGoal(TriggerEvent goalType) { throw new System.NotImplementedException(); }


		// RVA: 0x4A02F04 Offset: 0x4A02F04 VA: 0x4A02F04
		private Scenario GetScenarioOrButtonForObjectives(List<string> completed, bool forceButton = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A038F8 Offset: 0x4A038F8 VA: 0x4A038F8
		private bool AddButtonForObjectives(List<string> completed, bool forceButton) { throw new System.NotImplementedException(); }


		// RVA: 0x4A03A6C Offset: 0x4A03A6C VA: 0x4A03A6C
		public bool TryGetUnCompletedObjectiveByType(ObjectiveType objectiveType, out SeasonObjectiveModel result) { throw new System.NotImplementedException(); }


		// RVA: 0x4A03CB8 Offset: 0x4A03CB8 VA: 0x4A03CB8
		public bool IsObjectiveCompleted(ObjectiveType objectiveType) { throw new System.NotImplementedException(); }


		// RVA: 0x4A03E58 Offset: 0x4A03E58 VA: 0x4A03E58
		public List<string> GetLatestObjectives() { throw new System.NotImplementedException(); }


		// RVA: 0x4A03F34 Offset: 0x4A03F34 VA: 0x4A03F34
		public SeasonRewardModelItem GetLastCompletedCommunityGoal() { throw new System.NotImplementedException(); }


		// RVA: 0x4A03F3C Offset: 0x4A03F3C VA: 0x4A03F3C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
