namespace Genesis.Events
{
	public sealed class GenesisEventListener : IGenesisEventListener // TypeDefIndex: 6643
	{
		// Fields
		private readonly ScenarioController _controller; // 0x10
		private readonly string _scenarioId; // 0x18
		private readonly string _payloadMatch; // 0x20
		private readonly bool _deferred; // 0x28
		[CompilerGenerated]
		private readonly string <EventName>k__BackingField; // 0x30
		[CompilerGenerated]
		private readonly int <Priority>k__BackingField; // 0x38

		// Properties
		public string EventName { get; }
		public int Priority { get; }
		public string DedupKey { get; }

		// Methods

		// RVA: 0x46194D0 Offset: 0x46194D0 VA: 0x46194D0
		public void .ctor(ScenarioController controller, string scenarioId, string eventName, int priority = 0, string payloadMatch, bool deferred = False) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4619564 Offset: 0x4619564 VA: 0x4619564 Slot: 4
		public string get_EventName() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x461956C Offset: 0x461956C VA: 0x461956C Slot: 5
		public int get_Priority() { throw new System.NotImplementedException(); }


		// RVA: 0x4619574 Offset: 0x4619574 VA: 0x4619574 Slot: 6
		public string get_DedupKey() { throw new System.NotImplementedException(); }


		// RVA: 0x46196AC Offset: 0x46196AC VA: 0x46196AC
		private static bool IsDeclaredEntrySetupCurrent(ScenarioController controller, string scenarioId, bool requireExactObject = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4619D78 Offset: 0x4619D78 VA: 0x4619D78
		private bool TryGetPreparation(out AdvancedLogicBlock preparation) { throw new System.NotImplementedException(); }


		// RVA: 0x461A280 Offset: 0x461A280 VA: 0x461A280
		private static bool HasOnlyTransactionalRoutes(AdvancedLogicBlock block) { throw new System.NotImplementedException(); }


		// RVA: 0x461A788 Offset: 0x461A788 VA: 0x461A788
		private static Scenario PrepareEvent(AdvancedLogicBlock preparation, ScenarioController controller, out string selectedScenarioId) { throw new System.NotImplementedException(); }


		// RVA: 0x461AC80 Offset: 0x461AC80 VA: 0x461AC80 Slot: 7
		public Scenario BuildListenerScenario(GenesisEventPayload payload) { throw new System.NotImplementedException(); }


		// RVA: 0x461ACB0 Offset: 0x461ACB0 VA: 0x461ACB0
		private Scenario BuildListenerScenarioCore(GenesisEventPayload payload) { throw new System.NotImplementedException(); }

	}

}
