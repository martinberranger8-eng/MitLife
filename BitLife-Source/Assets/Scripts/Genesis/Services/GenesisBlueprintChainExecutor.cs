namespace Genesis.Services
{
	public static class GenesisBlueprintChainExecutor // TypeDefIndex: 6419
	{
		// Fields
		private static readonly HashSet<Type> SupportedMutationBlueprintTypes; // 0x0
		private static readonly HashSet<Type> SupportedTerminalRoutingBlueprintTypes; // 0x8
		private static readonly HashSet<Type> SupportedCommitOnlyMutationBlueprintTypes; // 0x10
		private static readonly HashSet<Type> SupportedDeferredCommitBlueprintTypes; // 0x18
		private static readonly HashSet<Type> SupportedFireAndForgetDeferredBlueprintTypes; // 0x20

		// Methods

		// RVA: 0x45804B8 Offset: 0x45804B8 VA: 0x45804B8
		public static bool TryExecuteAtomic(string chain, string scenarioFile, ScenarioController controller, string followUpScenario, out GenesisBlueprintChainExecutor.Result result, Dictionary<string, BluePrintData> blueprintPayload) { throw new System.NotImplementedException(); }


		// RVA: 0x4581820 Offset: 0x4581820 VA: 0x4581820
		public static bool TryExecuteTransaction(string chain, string scenarioFile, ScenarioController controller, string followUpScenario, out GenesisBlueprintChainExecutor.Result result) { throw new System.NotImplementedException(); }


		// RVA: 0x4581968 Offset: 0x4581968 VA: 0x4581968
		internal static bool TryExecuteCommittedHeadlessTransaction(string chain, ScenarioController controller, Action completed, out GenesisBlueprintChainExecutor.Result result) { throw new System.NotImplementedException(); }


		// RVA: 0x4581AA0 Offset: 0x4581AA0 VA: 0x4581AA0
		private static bool RequiresHeroNegativeHappinessSnapshot(GenesisBlueprintChainExecutor.PreparedStep step) { throw new System.NotImplementedException(); }


		// RVA: 0x4581D1C Offset: 0x4581D1C VA: 0x4581D1C
		private static bool RequiresNativeRelationshipSnapshot(GenesisBlueprintChainExecutor.PreparedStep step) { throw new System.NotImplementedException(); }


		// RVA: 0x4581788 Offset: 0x4581788 VA: 0x4581788
		private static bool ExecutePrepared(string chain, List<GenesisBlueprintChainExecutor.PreparedStep> steps, string scenarioFile, ScenarioController controller, string followUpScenario, out GenesisBlueprintChainExecutor.Result result, Action engineCommitted) { throw new System.NotImplementedException(); }


		// RVA: 0x4582184 Offset: 0x4582184 VA: 0x4582184
		private static bool ExecutePreparedCore(string chain, List<GenesisBlueprintChainExecutor.PreparedStep> steps, string scenarioFile, ScenarioController controller, string followUpScenario, out GenesisBlueprintChainExecutor.Result result, Action engineCommitted) { throw new System.NotImplementedException(); }


		// RVA: 0x4584510 Offset: 0x4584510 VA: 0x4584510
		public static GenesisBlueprintChainExecutor.Result ValidateChainPreflight(string chain, ScenarioController controller, Dictionary<string, BluePrintData> blueprintPayload) { throw new System.NotImplementedException(); }


		// RVA: 0x4583F4C Offset: 0x4583F4C VA: 0x4583F4C
		private static void AppendCommittedMurderScenarios(GenesisConfirmedMurders.MutationScope scope, GenesisBlueprintChainExecutor.Result execution) { throw new System.NotImplementedException(); }


		// RVA: 0x4583ED4 Offset: 0x4583ED4 VA: 0x4583ED4
		private static bool ExecuteBlueprintStep(GenesisBlueprintChainExecutor.PreparedStep step, string followUpScenario, GenesisBlueprintChainExecutor.Result execution) { throw new System.NotImplementedException(); }


		// RVA: 0x4584608 Offset: 0x4584608 VA: 0x4584608
		private static bool ExecuteBlueprintStepCore(GenesisBlueprintChainExecutor.PreparedStep step, string followUpScenario, GenesisBlueprintChainExecutor.Result execution) { throw new System.NotImplementedException(); }


		// RVA: 0x4583BC4 Offset: 0x4583BC4 VA: 0x4583BC4
		private static GenesisBlueprintChainExecutor.Result FlushRollbackCapableDeferredSteps(List<GenesisBlueprintChainExecutor.PreparedStep> deferredSteps, GenesisBlueprintChainExecutor.StateSnapshot snapshot, string followUpScenario, GenesisBlueprintChainExecutor.Result execution, ref string currentSegment, Action<string> onStepSucceeded, Action<string, string> onRolledBack) { throw new System.NotImplementedException(); }


		// RVA: 0x4583FA0 Offset: 0x4583FA0 VA: 0x4583FA0
		private static void FlushFireAndForgetDeferredSteps(List<GenesisBlueprintChainExecutor.PreparedStep> deferredSteps, string followUpScenario, GenesisBlueprintChainExecutor.Result execution, ref string currentSegment) { throw new System.NotImplementedException(); }


		// RVA: 0x4580614 Offset: 0x4580614 VA: 0x4580614
		private static bool TryPrepare(string chain, ScenarioController controller, bool forceTransactional, out List<GenesisBlueprintChainExecutor.PreparedStep> steps, out bool isTransactional, out GenesisBlueprintChainExecutor.Result failure, Dictionary<string, BluePrintData> blueprintPayload) { throw new System.NotImplementedException(); }


		// RVA: 0x45839F4 Offset: 0x45839F4 VA: 0x45839F4
		private static GenesisBlueprintChainExecutor.Result RollBack(GenesisBlueprintChainExecutor.StateSnapshot snapshot, GenesisBlueprintChainExecutor.Result result, string segment, string reason, Action<string, string> onRolledBack) { throw new System.NotImplementedException(); }


		// RVA: 0x4583864 Offset: 0x4583864 VA: 0x4583864
		private static GenesisBlueprintChainExecutor.Result Failure(string segment, string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4584AA4 Offset: 0x4584AA4 VA: 0x4584AA4
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
