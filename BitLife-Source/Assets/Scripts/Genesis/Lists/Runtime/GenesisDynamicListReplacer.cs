namespace Genesis.Lists.Runtime
{
	internal static class GenesisDynamicListReplacer // TypeDefIndex: 6316
	{
		// Fields
		private static readonly ConditionalWeakTable<List, GenesisDynamicListReplacer.ReplacementState> States; // 0x0

		// Methods

		// RVA: 0x4555054 Offset: 0x4555054 VA: 0x4555054
		public static bool IsInPlay(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x45551FC Offset: 0x45551FC VA: 0x45551FC
		public static bool TryApply(List list, ScenarioController controller, SimPerson menuPerson, Action<string> warn) { throw new System.NotImplementedException(); }


		// RVA: 0x4556C48 Offset: 0x4556C48 VA: 0x4556C48
		public static bool TryRefresh(List list, ScenarioController controller, SimPerson menuPerson, Action<string> warn) { throw new System.NotImplementedException(); }


		// RVA: 0x4555E9C Offset: 0x4555E9C VA: 0x4555E9C
		private static bool ApplyReplacement(List list, ScenarioController controller, SimPerson menuPerson, string resourceName, GenesisDynamicListReplacer.ReplacementState state, Action<string> warn) { throw new System.NotImplementedException(); }


		// RVA: 0x4555970 Offset: 0x4555970 VA: 0x4555970
		private static void RestoreIfActive(List list, GenesisDynamicListReplacer.ReplacementState state) { throw new System.NotImplementedException(); }


		// RVA: 0x4557874 Offset: 0x4557874 VA: 0x4557874
		private static bool IsGodModeEditItem(ListItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x4555B60 Offset: 0x4555B60 VA: 0x4555B60
		private static bool Holds(ScenarioController controller, SimPerson menuPerson, string isVisible) { throw new System.NotImplementedException(); }


		// RVA: 0x4557B40 Offset: 0x4557B40 VA: 0x4557B40
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
