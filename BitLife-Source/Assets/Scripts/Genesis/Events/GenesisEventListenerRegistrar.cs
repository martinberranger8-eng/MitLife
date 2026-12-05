namespace Genesis.Events
{
	public static class GenesisEventListenerRegistrar // TypeDefIndex: 6644
	{
		// Fields
		public static readonly string ListenFunctionName; // 0x0
		private static readonly HashSet<ScenarioController> _registeredControllers; // 0x8

		// Methods

		// RVA: 0x4618590 Offset: 0x4618590 VA: 0x4618590
		public static void ResetRegisteredControllers() { throw new System.NotImplementedException(); }


		// RVA: 0x461B8B8 Offset: 0x461B8B8 VA: 0x461B8B8
		public static bool IsRegistered(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x461B950 Offset: 0x461B950 VA: 0x461B950
		public static int RegisterFromController(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x461C248 Offset: 0x461C248 VA: 0x461C248
		public static bool TryParseListenerDeclaration(string filterString, out string eventName, out int priority) { throw new System.NotImplementedException(); }


		// RVA: 0x461C2E0 Offset: 0x461C2E0 VA: 0x461C2E0
		public static bool TryParseListenerDeclaration(string filterString, out string eventName, out int priority, out string payloadMatch) { throw new System.NotImplementedException(); }


		// RVA: 0x461C37C Offset: 0x461C37C VA: 0x461C37C
		public static bool TryParseListenerDeclaration(string filterString, out string eventName, out int priority, out string payloadMatch, out bool deferred) { throw new System.NotImplementedException(); }


		// RVA: 0x461BD5C Offset: 0x461BD5C VA: 0x461BD5C
		private static string ExtractListenedEvent(string filterString, out int priority, out string payloadMatch, out bool deferred) { throw new System.NotImplementedException(); }


		// RVA: 0x461C41C Offset: 0x461C41C VA: 0x461C41C
		private static bool IsTruthy(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x461C50C Offset: 0x461C50C VA: 0x461C50C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
