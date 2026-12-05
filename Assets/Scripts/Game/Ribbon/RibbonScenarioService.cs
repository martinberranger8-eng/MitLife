namespace Game.Ribbon
{
	public sealed class RibbonScenarioService : Service<RibbonScenarioService> // TypeDefIndex: 8790
	{
		// Fields
		private UIScenarioManager _scenarioManager; // 0x18
		private const int JobMilestoneMinYearsFamous = 1;
		private readonly int[] JobMilestoneFameTypes; // 0x20
		private const int MAX_LIST_XP_DEPTH = 4;

		// Methods

		// RVA: 0x4A4825C Offset: 0x4A4825C VA: 0x4A4825C Slot: 4
		public override IEnumerator Start(Action<bool> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x4A482F8 Offset: 0x4A482F8 VA: 0x4A482F8 Slot: 5
		public override IEnumerator Stop() { throw new System.NotImplementedException(); }

		// RVA: 0x4A48390 Offset: 0x4A48390 VA: 0x4A48390
		private void OnScenarioClosed(Scenario scenario) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4893C Offset: 0x4A4893C VA: 0x4A4893C
		private void OnYearIncremented(int age) { throw new System.NotImplementedException(); }

		// RVA: 0x4A48A50 Offset: 0x4A48A50 VA: 0x4A48A50
		private void AddJobMilestoneExperience() { throw new System.NotImplementedException(); }

		// RVA: 0x4A48DF4 Offset: 0x4A48DF4 VA: 0x4A48DF4
		private int GetOccupationFameType(SimOccupation occupation) { throw new System.NotImplementedException(); }

		// RVA: 0x4A48638 Offset: 0x4A48638 VA: 0x4A48638
		public static void AddScenarioExperience(string sourceId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4962C Offset: 0x4A4962C VA: 0x4A4962C
		public static void ApplyAgeExperience(int age) { throw new System.NotImplementedException(); }

		// RVA: 0x4A499C8 Offset: 0x4A499C8 VA: 0x4A499C8
		public static bool GivesXpToEquipped(string sourceId, out string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A49C18 Offset: 0x4A49C18 VA: 0x4A49C18
		private static bool IsXpMaxed(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A49DD8 Offset: 0x4A49DD8 VA: 0x4A49DD8
		public static bool ListItemGivesXp(ListItem item, out string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A49DE4 Offset: 0x4A49DE4 VA: 0x4A49DE4
		private static bool ListItemGivesXp(ListItem item, int depth, out string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A49EF8 Offset: 0x4A49EF8 VA: 0x4A49EF8
		private static bool AnyListItemGivesXp(List list, int depth) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4A21C Offset: 0x4A4A21C VA: 0x4A4A21C
		private static bool IsXpCountable(object entry, out ListItem item) { throw new System.NotImplementedException(); }

		// RVA: 0x4A48EF8 Offset: 0x4A48EF8 VA: 0x4A48EF8
		public static void AddExperience(int experience, string source, RibbonXpCategory category = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3C9A4 Offset: 0x4A3C9A4 VA: 0x4A3C9A4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
