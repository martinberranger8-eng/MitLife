namespace Genesis.Events
{
	public static class GenesisEventBus // TypeDefIndex: 6640
	{
		// Fields
		private static readonly Dictionary<string, List<GenesisEventBus.Registration>> _listeners; // 0x0
		private static long _sequenceCounter; // 0x8

		// Methods

		// RVA: 0x4617B38 Offset: 0x4617B38 VA: 0x4617B38
		public static void RegisterListener(IGenesisEventListener listener) { throw new System.NotImplementedException(); }


		// RVA: 0x4618064 Offset: 0x4618064 VA: 0x4618064
		public static void RemoveListener(IGenesisEventListener listener) { throw new System.NotImplementedException(); }


		// RVA: 0x46183A0 Offset: 0x46183A0 VA: 0x46183A0
		public static void ClearListeners() { throw new System.NotImplementedException(); }


		// RVA: 0x4618624 Offset: 0x4618624 VA: 0x4618624
		internal static bool HasListenerWithDedupKey(string eventName, string dedupKey) { throw new System.NotImplementedException(); }


		// RVA: 0x46187C4 Offset: 0x46187C4 VA: 0x46187C4
		public static int ListenerCount(string eventName) { throw new System.NotImplementedException(); }


		// RVA: 0x461889C Offset: 0x461889C VA: 0x461889C
		public static Scenario Deliver(GenesisEventPayload payload, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4618F34 Offset: 0x4618F34 VA: 0x4618F34
		private static void WritePayloadToMemory(GenesisEventPayload payload, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x461900C Offset: 0x461900C VA: 0x461900C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
