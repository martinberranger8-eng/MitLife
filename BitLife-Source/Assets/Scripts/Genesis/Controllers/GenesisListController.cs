namespace Genesis.Controllers
{
	public static class GenesisListController // TypeDefIndex: 6774
	{
		// Fields
		private static readonly Dictionary<string, List<Action<GenesisListDefinition, ScenarioController>>> PreBuildHooks; // 0x0
		private static readonly Dictionary<string, List<Action<GenesisListDefinition, ScenarioController>>> DataSourcePreBuildHooks; // 0x8

		// Methods

		// RVA: 0x4665238 Offset: 0x4665238 VA: 0x4665238
		public static void RegisterPreBuildHook(string listId, Action<GenesisListDefinition, ScenarioController> hook) { throw new System.NotImplementedException(); }


		// RVA: 0x4665420 Offset: 0x4665420 VA: 0x4665420
		public static void RegisterPreBuildHookForDataSource(string dataSourceKey, Action<GenesisListDefinition, ScenarioController> hook) { throw new System.NotImplementedException(); }


		// RVA: 0x4665608 Offset: 0x4665608 VA: 0x4665608
		public static bool ShowList(string resourceName, ScenarioController controller, bool dismissAllFirst = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4665684 Offset: 0x4665684 VA: 0x4665684
		public static bool ShowList(string resourceName, ScenarioController controller, GenesisListInvocationSource invocationSource, bool dismissAllFirst = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4665B04 Offset: 0x4665B04 VA: 0x4665B04
		public static List BuildList(string resourceName, ScenarioController controller, GenesisListInvocationSource invocationSource = 2) { throw new System.NotImplementedException(); }

		// RVA: 0x4665A08 Offset: 0x4665A08 VA: 0x4665A08
		internal static void ApplyPreBuildHooks(GenesisListDefinition definition, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4665CEC Offset: 0x4665CEC VA: 0x4665CEC
		private static void InvokeHooks(GenesisListDefinition definition, ScenarioController controller, string key, Dictionary<string, List<Action<GenesisListDefinition, ScenarioController>>> registry, HashSet<Action<GenesisListDefinition, ScenarioController>> invoked) { throw new System.NotImplementedException(); }


		// RVA: 0x4666028 Offset: 0x4666028 VA: 0x4666028
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
