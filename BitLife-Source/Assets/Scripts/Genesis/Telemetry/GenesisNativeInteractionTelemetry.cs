namespace Genesis.Telemetry
{
	public static class GenesisNativeInteractionTelemetry // TypeDefIndex: 6259
	{
		// Fields
		private static JObject _configuration; // 0x0
		private static ConditionalWeakTable<Scenario, GenesisNativeInteractionTelemetry.Observation> _observations; // 0x8
		private static ConditionalWeakTable<Scenario, GenesisNativeInteractionTelemetry.Completion> _earlyCompletions; // 0x10

		// Properties
		private static JObject Configuration { get; }

		// Methods

		// RVA: 0x453A230 Offset: 0x453A230 VA: 0x453A230
		public static Scenario Bind(Scenario scenario, ScenarioController controller, SimPerson person, string action) { throw new System.NotImplementedException(); }


		// RVA: 0x453B458 Offset: 0x453B458 VA: 0x453B458
		public static void Complete(Scenario scenario, SimPerson person, string result, bool requiresCurrentCard = True) { throw new System.NotImplementedException(); }

		// RVA: 0x453B528 Offset: 0x453B528 VA: 0x453B528
		internal static void CompleteAtBoundary(Scenario scenario, SimPerson person, string result, Scenario currentCard, bool requiresCurrentCard) { throw new System.NotImplementedException(); }


		// RVA: 0x453BE58 Offset: 0x453BE58 VA: 0x453BE58
		public static void Shown(Scenario scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x453BF1C Offset: 0x453BF1C VA: 0x453BF1C
		internal static void ShownAtBoundary(Scenario scenario, Scenario currentCard) { throw new System.NotImplementedException(); }


		// RVA: 0x453C15C Offset: 0x453C15C VA: 0x453C15C
		public static void Transfer(Scenario source, Scenario continuation) { throw new System.NotImplementedException(); }


		// RVA: 0x453C214 Offset: 0x453C214 VA: 0x453C214
		internal static void TransferAtBoundary(Scenario source, Scenario continuation, Scenario currentCard) { throw new System.NotImplementedException(); }


		// RVA: 0x453BAE8 Offset: 0x453BAE8 VA: 0x453BAE8
		private static void Publish(GenesisNativeInteractionTelemetry.Observation observation, GenesisNativeInteractionTelemetry.Completion completion) { throw new System.NotImplementedException(); }


		// RVA: 0x453C534 Offset: 0x453C534 VA: 0x453C534
		private static bool IsCurrentOwner(GenesisNativeInteractionTelemetry.Observation observation) { throw new System.NotImplementedException(); }


		// RVA: 0x453B274 Offset: 0x453B274 VA: 0x453B274
		private static bool IsControllerPerson(ScenarioController controller, SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x453A950 Offset: 0x453A950 VA: 0x453A950
		private static bool TryMembership(Life life, SimPerson person, JObject definition, out string entityType, out string role) { throw new System.NotImplementedException(); }


		// RVA: 0x453A7E4 Offset: 0x453A7E4 VA: 0x453A7E4
		private static bool Contains(JToken values, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x453A6BC Offset: 0x453A6BC VA: 0x453A6BC
		private static JObject get_Configuration() { throw new System.NotImplementedException(); }


		// RVA: 0x453B394 Offset: 0x453B394 VA: 0x453B394
		private static void Warn(Exception error) { throw new System.NotImplementedException(); }


		// RVA: 0x453E328 Offset: 0x453E328 VA: 0x453E328
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
