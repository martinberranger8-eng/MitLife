namespace Genesis.Events
{
	public static class GenesisEventConstants // TypeDefIndex: 6641
	{
		// Fields
		public const string EmitEventMemoryKey = "lc_emit_event";
		public const string EmitPayloadMemoryKey = "lc_emit_payload";
		public const string ListenerPriorityFunctionName = "lc_emit_priority";
		public const string ListenerDeferFunctionName = "lc_emit_defer";
		public const int DefaultListenerPriority = 0;
		public const int MaxPayloadLength = 64;
		public const int MaxEventNameLength = 64;
		private static readonly Regex EventNameGrammar; // 0x0

		// Methods

		// RVA: 0x461934C Offset: 0x461934C VA: 0x461934C
		public static bool IsValidEventName(string eventName) { throw new System.NotImplementedException(); }


		// RVA: 0x46193EC Offset: 0x46193EC VA: 0x46193EC
		public static bool IsValidPayload(string payload) { throw new System.NotImplementedException(); }


		// RVA: 0x4619438 Offset: 0x4619438 VA: 0x4619438
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
