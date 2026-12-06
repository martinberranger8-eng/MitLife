namespace Genesis.Services
{
	public static class GenesisParentPermissionActivities // TypeDefIndex: 6478
	{
		// Fields
		private static List<GenesisParentPermissionActivities.Definition> _definitions; // 0x0

		// Properties
		public static IReadOnlyList<GenesisParentPermissionActivities.Definition> Definitions { get; }

		// Methods

		// RVA: 0x459F284 Offset: 0x459F284 VA: 0x459F284
		public static void ResetDefinitions() { throw new System.NotImplementedException(); }


		// RVA: 0x459F2D0 Offset: 0x459F2D0 VA: 0x459F2D0
		public static IReadOnlyList<GenesisParentPermissionActivities.Definition> get_Definitions() { throw new System.NotImplementedException(); }


		// RVA: 0x459F5C4 Offset: 0x459F5C4 VA: 0x459F5C4
		private static string Key(GenesisParentPermissionActivities.Definition d, string suffix) { throw new System.NotImplementedException(); }


		// RVA: 0x459F644 Offset: 0x459F644 VA: 0x459F644
		private static string Text(GenesisMemory memory, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x459F74C Offset: 0x459F74C VA: 0x459F74C
		private static int Integer(GenesisMemory memory, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x459F784 Offset: 0x459F784 VA: 0x459F784
		public static bool TryResolveEntry(ScenarioController controller, ref string id) { throw new System.NotImplementedException(); }


		// RVA: 0x45A0408 Offset: 0x45A0408 VA: 0x45A0408
		private static bool IsPreferred(Life life, SimPerson parent, GenesisParentPermissionActivities.Definition d) { throw new System.NotImplementedException(); }


		// RVA: 0x45A0298 Offset: 0x45A0298 VA: 0x45A0298
		private static void BindParent(ScenarioController controller, GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x45A0490 Offset: 0x45A0490 VA: 0x45A0490
		private static bool IsCurrent(GenesisParentPermissionActivities.Definition d, ScenarioController controller, string expectedToken, Life owner) { throw new System.NotImplementedException(); }


		// RVA: 0x45A07B8 Offset: 0x45A07B8 VA: 0x45A07B8
		public static void AttachGuard(Scenario scenario, ScenarioController controller, string id) { throw new System.NotImplementedException(); }


		// RVA: 0x45A0A38 Offset: 0x45A0A38 VA: 0x45A0A38
		public static bool Acknowledge(string activityId, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45A0D4C Offset: 0x45A0D4C VA: 0x45A0D4C
		public static List<Scenario> ProcessAgeUp(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x45A1294 Offset: 0x45A1294 VA: 0x45A1294
		private static Scenario BuildPendingPrompt(Life life, GenesisParentPermissionActivities.Definition d) { throw new System.NotImplementedException(); }


		// RVA: 0x45A14C8 Offset: 0x45A14C8 VA: 0x45A14C8
		public static void QueueAfterRelease(Life life) { throw new System.NotImplementedException(); }

	}

}
