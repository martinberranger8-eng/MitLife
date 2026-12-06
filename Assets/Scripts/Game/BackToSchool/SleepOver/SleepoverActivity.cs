namespace Game.BackToSchool.SleepOver
{
	public class SleepoverActivity // TypeDefIndex: 8713
	{
		// Fields
		private const int ParentsRelationshipImpactOnLoverRefusal = -1;
		private const int FriendRejectionImpact = -2;
		private const int FriendRejectionImpactBelievabilityThreshold = 3;
		private const int DumbScenarioChance = 40;
		private const int MinAgeForRandomPush = 7;
		private const int MaxAgeForRandomPush = 17;
		private const int MinRelationshipScoreForRandomPush = 50;
		private const int YearsBetweenRandomPush = 3;
		private const int HeroRefusalInviteImpact = -3;
		private static readonly int[] EnjoymentScoreImpacts; // 0x0
		private readonly SimHero _hero; // 0x10
		[CompilerGenerated]
		private SimPerson <Friend>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <ChosenActivity>k__BackingField; // 0x20
		[CompilerGenerated]
		private string[] <ActivityList>k__BackingField; // 0x28
		private readonly List<string> _shuffledActivitySentences; // 0x30
		private readonly List<DataBacktoSchoolSleepoverActivitie> _activitySet; // 0x38
		[CompilerGenerated]
		private string <RejectionColorText>k__BackingField; // 0x40
		[CompilerGenerated]
		private bool <InvitedByHero>k__BackingField; // 0x48
		[CompilerGenerated]
		private float <HeroEnjoyment>k__BackingField; // 0x4C
		[CompilerGenerated]
		private float <FriendEnjoyment>k__BackingField; // 0x50
		private string _sleepoverAcceptanceFeedbackStringText; // 0x58
		public readonly BracketParser BracketParser; // 0x60
		private readonly Dictionary<string, string> _pastTensesByActivity; // 0x68

		// Properties
		public SimPerson Friend { get; set; }
		public string ChosenActivity { get; set; }
		public string[] ActivityList { get; set; }
		public string RejectionColorText { get; set; }
		public bool InvitedByHero { get; set; }
		public float HeroEnjoyment { get; set; }
		public float FriendEnjoyment { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A27804 Offset: 0x4A27804 VA: 0x4A27804
		public SimPerson get_Friend() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A2780C Offset: 0x4A2780C VA: 0x4A2780C
		private void set_Friend(SimPerson value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A27814 Offset: 0x4A27814 VA: 0x4A27814
		public string get_ChosenActivity() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A2781C Offset: 0x4A2781C VA: 0x4A2781C
		public void set_ChosenActivity(string value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A27824 Offset: 0x4A27824 VA: 0x4A27824
		public string[] get_ActivityList() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A2782C Offset: 0x4A2782C VA: 0x4A2782C
		private void set_ActivityList(string[] value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A27834 Offset: 0x4A27834 VA: 0x4A27834
		public string get_RejectionColorText() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A2783C Offset: 0x4A2783C VA: 0x4A2783C
		private void set_RejectionColorText(string value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A27844 Offset: 0x4A27844 VA: 0x4A27844
		public bool get_InvitedByHero() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A2784C Offset: 0x4A2784C VA: 0x4A2784C
		private void set_InvitedByHero(bool value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A27854 Offset: 0x4A27854 VA: 0x4A27854
		public float get_HeroEnjoyment() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A2785C Offset: 0x4A2785C VA: 0x4A2785C
		private void set_HeroEnjoyment(float value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A27864 Offset: 0x4A27864 VA: 0x4A27864
		public float get_FriendEnjoyment() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A2786C Offset: 0x4A2786C VA: 0x4A2786C
		private void set_FriendEnjoyment(float value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A27874 Offset: 0x4A27874 VA: 0x4A27874
		public void .ctor(SimPerson friend, bool invitedByHero) { throw new System.NotImplementedException(); }

		// RVA: 0x4A27E28 Offset: 0x4A27E28 VA: 0x4A27E28
		public ArrayList ShuffleCapitalizedActivityList() { throw new System.NotImplementedException(); }

		// RVA: 0x4A27EB4 Offset: 0x4A27EB4 VA: 0x4A27EB4
		public bool IsOrphan() { throw new System.NotImplementedException(); }

		// RVA: 0x4A27F1C Offset: 0x4A27F1C VA: 0x4A27F1C
		public void SleepoverWithLoverRefusalImpactParentsRelationship() { throw new System.NotImplementedException(); }

		// RVA: 0x4A2604C Offset: 0x4A2604C VA: 0x4A2604C
		public bool ShowDumbScenario() { throw new System.NotImplementedException(); }

		// RVA: 0x4A270D0 Offset: 0x4A270D0 VA: 0x4A270D0
		public static void LogToConsole(string message) { throw new System.NotImplementedException(); }

		// RVA: 0x4A28208 Offset: 0x4A28208 VA: 0x4A28208
		public bool InviteFriendToSleepover() { throw new System.NotImplementedException(); }

		// RVA: 0x4A27B04 Offset: 0x4A27B04 VA: 0x4A27B04
		private static List<string> CapitalizeFirstLetterOfEach(string[] activitySentenceArray) { throw new System.NotImplementedException(); }

		// RVA: 0x4A28404 Offset: 0x4A28404 VA: 0x4A28404
		private void FetchFriendRejection(bool impactRelationship) { throw new System.NotImplementedException(); }

		// RVA: 0x4A283E4 Offset: 0x4A283E4 VA: 0x4A283E4
		private void OnFriendAcceptedSleepover() { throw new System.NotImplementedException(); }

		// RVA: 0x4A28700 Offset: 0x4A28700 VA: 0x4A28700
		public void OnHeroAcceptedSleepover() { throw new System.NotImplementedException(); }

		// RVA: 0x4A285A4 Offset: 0x4A285A4 VA: 0x4A285A4
		private void CalculateSleepoverResult() { throw new System.NotImplementedException(); }

		// RVA: 0x4A28570 Offset: 0x4A28570 VA: 0x4A28570
		private void CalculateFriendRejectionImpact(int rejectionBelievabilityScore) { throw new System.NotImplementedException(); }

		// RVA: 0x4A28760 Offset: 0x4A28760 VA: 0x4A28760
		public string GetSleepOverActivityFeedbackText() { throw new System.NotImplementedException(); }

		// RVA: 0x4A26EB8 Offset: 0x4A26EB8 VA: 0x4A26EB8
		public void ImpactHeroSleepover(int relationship, int looks, int smarts, int happiness, int karma) { throw new System.NotImplementedException(); }

		// RVA: 0x4A274C0 Offset: 0x4A274C0 VA: 0x4A274C0
		public string GetSleepoverAcceptanceFeedbackString() { throw new System.NotImplementedException(); }

		// RVA: 0x4A28888 Offset: 0x4A28888 VA: 0x4A28888
		public bool FriendAlreadyInvitedRejection() { throw new System.NotImplementedException(); }

		// RVA: 0x4A288A4 Offset: 0x4A288A4 VA: 0x4A288A4
		public static bool ScenarioIsEligibleForRandomPush() { throw new System.NotImplementedException(); }

		// RVA: 0x4A289A4 Offset: 0x4A289A4 VA: 0x4A289A4
		public static List<SimPerson> GetEligibleFriendList() { throw new System.NotImplementedException(); }

		// RVA: 0x4A28E08 Offset: 0x4A28E08 VA: 0x4A28E08
		public void HeroRejectInvitationMakeExcuse() { throw new System.NotImplementedException(); }

		// RVA: 0x4A28EF8 Offset: 0x4A28EF8 VA: 0x4A28EF8
		public void HeroRejectInvitation() { throw new System.NotImplementedException(); }

		// RVA: 0x4A26314 Offset: 0x4A26314 VA: 0x4A26314
		public Dictionary<string, string> GetBracketParserDictionary(bool isBody) { throw new System.NotImplementedException(); }

		// RVA: 0x4A28F20 Offset: 0x4A28F20 VA: 0x4A28F20
		public string GetPastTenseByActivity() { throw new System.NotImplementedException(); }

		// RVA: 0x4A27C30 Offset: 0x4A27C30 VA: 0x4A27C30
		private Dictionary<string, string> MapToPastTense(List<string> capitalizedActivities) { throw new System.NotImplementedException(); }

		// RVA: 0x4A28F90 Offset: 0x4A28F90 VA: 0x4A28F90
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A29028 Offset: 0x4A29028 VA: 0x4A29028
		private bool <CalculateSleepoverResult>b__55_0(DataBacktoSchoolSleepoverAcceptanceFeedbackString activity) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A290A8 Offset: 0x4A290A8 VA: 0x4A290A8
		private bool <GetSleepOverActivityFeedbackText>b__57_0(DataBacktoSchoolSleepoverActivitie activity) { throw new System.NotImplementedException(); }
	}

}
