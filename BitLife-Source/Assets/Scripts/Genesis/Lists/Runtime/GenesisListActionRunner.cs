namespace Genesis.Lists.Runtime
{
	public static class GenesisListActionRunner // TypeDefIndex: 6326
	{
		// Methods

		// RVA: 0x455B210 Offset: 0x455B210 VA: 0x455B210
		public static void Run(GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455B630 Offset: 0x455B630 VA: 0x455B630
		private static List<ScenarioAction> CopyActionConditions(IEnumerable<ScenarioAction> actions, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x455C060 Offset: 0x455C060 VA: 0x455C060
		private static BluePrintData CopyBluePrintData(BluePrintData source, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x455B368 Offset: 0x455B368 VA: 0x455B368
		private static void RunInternal(GenesisListItemRuntimeContext context, List<ScenarioAction> actions) { throw new System.NotImplementedException(); }


		// RVA: 0x455C1C0 Offset: 0x455C1C0 VA: 0x455C1C0
		internal static List BuildSelectionList(GenesisListItemRuntimeContext context, string listResourceName, IReadOnlyList<string> focusSetupRoutes) { throw new System.NotImplementedException(); }


		// RVA: 0x455C104 Offset: 0x455C104 VA: 0x455C104
		private static bool TryPrepareActionContext(GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455C804 Offset: 0x455C804 VA: 0x455C804
		private static bool TryApplyObjectDataFocus(GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455C9CC Offset: 0x455C9CC VA: 0x455C9CC
		private static bool TryApplyFocusEntityReference(GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455D3B0 Offset: 0x455D3B0 VA: 0x455D3B0
		public static bool TryApplyFocusEntityReferenceForTests(GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455D3B4 Offset: 0x455D3B4 VA: 0x455D3B4
		public static bool TryApplyObjectDataFocusForTests(GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455C1B8 Offset: 0x455C1B8 VA: 0x455C1B8
		private static bool ExecuteAction(ScenarioAction action, GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455D3B8 Offset: 0x455D3B8 VA: 0x455D3B8
		private static bool ExecuteActionInternal(ScenarioAction action, GenesisListItemRuntimeContext context, bool pureBlueprintChainIsTerminal) { throw new System.NotImplementedException(); }


		// RVA: 0x455D95C Offset: 0x455D95C VA: 0x455D95C
		private static bool ExecuteAdvancedLogicAction(AdvancedLogicBlock advancedLogic, GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455E548 Offset: 0x455E548 VA: 0x455E548
		private static ScenarioCondition BuildAdvancedRouteCondition(GenesisAdvancedLogicRouter.Selection selection, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x455E5F0 Offset: 0x455E5F0 VA: 0x455E5F0
		public static ScenarioCondition BuildAdvancedRouteConditionForTests(GenesisAdvancedLogicRouter.Selection selection, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x455DBE8 Offset: 0x455DBE8 VA: 0x455DBE8
		private static Scenario ResolveScenario(ScenarioController controller, ScenarioCondition condition, Scenario nextScenario, IBluePrint executedBlueprint, out bool chainAborted, out bool completedPureBlueprintChain, out bool deferred) { throw new System.NotImplementedException(); }


		// RVA: 0x455CDC4 Offset: 0x455CDC4 VA: 0x455CDC4
		private static void ApplySelectedFocus(GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455E698 Offset: 0x455E698 VA: 0x455E698
		private static void SetCurrentListNpc(ScenarioController controller, SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x455E7C4 Offset: 0x455E7C4 VA: 0x455E7C4
		private static void TryStageInjectedBridge(GenesisListItemRuntimeContext context, SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x455D12C Offset: 0x455D12C VA: 0x455D12C
		private static void ApplyFocusedEntityContext(GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455D318 Offset: 0x455D318 VA: 0x455D318
		private static void ApplyOwningContainer(GenesisListItemRuntimeContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x455E474 Offset: 0x455E474 VA: 0x455E474
		private static void ApplyOwningContainerToRenderedScenario(GenesisListItemRuntimeContext context, Scenario scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x455E7FC Offset: 0x455E7FC VA: 0x455E7FC
		public static void ApplyOwningContainerToRenderedScenarioForTests(GenesisListItemRuntimeContext context, Scenario scenario) { throw new System.NotImplementedException(); }

	}

}
