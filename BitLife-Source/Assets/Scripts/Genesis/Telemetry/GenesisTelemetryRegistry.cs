namespace Genesis.Telemetry
{
	public static class GenesisTelemetryRegistry // TypeDefIndex: 6276
	{
		// Fields
		private const string CsvResourceName = "genesis_telemetry_registry";
		private const string ResourcePath = "genesis/genesis_telemetry_registry";
		private const int ColEventName = 0;
		private const int ColProperties = 1;
		private const int ColCooldown = 2;
		private const int ColActiveFrom = 3;
		private const int ColActiveUntil = 4;
		private const int ColOwner = 5;
		private const int ColStatus = 6;
		private const int MinColumnCount = 7;
		private static readonly Dictionary<string, GenesisTelemetryRegistryEntry> _entries; // 0x0
		private static bool _loaded; // 0x8
		private static bool _warnedLoadFailure; // 0x9
		[CompilerGenerated]
		private static int <MalformedRowWarningCount>k__BackingField; // 0xC
		[CompilerGenerated]
		private static int <DroppedExpiredCount>k__BackingField; // 0x10

		// Properties
		public static int MalformedRowWarningCount { get; set; }
		public static int DroppedExpiredCount { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x45447B8 Offset: 0x45447B8 VA: 0x45447B8
		public static int get_MalformedRowWarningCount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4544834 Offset: 0x4544834 VA: 0x4544834
		private static void set_MalformedRowWarningCount(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45448C0 Offset: 0x45448C0 VA: 0x45448C0
		public static int get_DroppedExpiredCount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x454493C Offset: 0x454493C VA: 0x454493C
		private static void set_DroppedExpiredCount(int value) { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x45449C8 Offset: 0x45449C8 VA: 0x45449C8
		private static void BootLoad() { throw new System.NotImplementedException(); }


		// RVA: 0x4544B28 Offset: 0x4544B28 VA: 0x4544B28
		public static void EnsureLoaded() { throw new System.NotImplementedException(); }


		// RVA: 0x4544A9C Offset: 0x4544A9C VA: 0x4544A9C
		public static void LoadFromResources() { throw new System.NotImplementedException(); }


		// RVA: 0x4544C30 Offset: 0x4544C30 VA: 0x4544C30
		private static void LoadFromResourcePath(string resourcePath) { throw new System.NotImplementedException(); }


		// RVA: 0x4544E38 Offset: 0x4544E38 VA: 0x4544E38
		public static void LoadFromText(string csvText) { throw new System.NotImplementedException(); }


		// RVA: 0x45456C8 Offset: 0x45456C8 VA: 0x45456C8
		public static void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x45403E4 Offset: 0x45403E4 VA: 0x45403E4
		public static bool TryGetEntry(string eventName, out GenesisTelemetryRegistryEntry entry) { throw new System.NotImplementedException(); }


		// RVA: 0x45404B8 Offset: 0x45404B8 VA: 0x45404B8
		public static bool IsAuthorableEvent(string eventName) { throw new System.NotImplementedException(); }


		// RVA: 0x453EA20 Offset: 0x453EA20 VA: 0x453EA20
		public static GenesisTelemetrySendDecision EvaluateSend(string eventName) { throw new System.NotImplementedException(); }


		// RVA: 0x4545038 Offset: 0x4545038 VA: 0x4545038
		private static void TryParseRow(string line, int lineNumber) { throw new System.NotImplementedException(); }


		// RVA: 0x4545CD0 Offset: 0x4545CD0 VA: 0x4545CD0
		private static void WarnMalformed(int lineNumber, string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4545E88 Offset: 0x4545E88 VA: 0x4545E88
		private static bool TryParseStatus(string raw, out GenesisTelemetryStatus status) { throw new System.NotImplementedException(); }


		// RVA: 0x4545FC0 Offset: 0x4545FC0 VA: 0x4545FC0
		private static bool TryParseUtc(string raw, out Nullable<DateTime> value) { throw new System.NotImplementedException(); }


		// RVA: 0x4546148 Offset: 0x4546148 VA: 0x4546148
		private static HashSet<string> ParsePropertyNames(string rawProperties, out Dictionary<string, string> propertyTypes) { throw new System.NotImplementedException(); }


		// RVA: 0x454591C Offset: 0x454591C VA: 0x454591C
		internal static string[] SplitCsvLine(string line) { throw new System.NotImplementedException(); }


		// RVA: 0x4546450 Offset: 0x4546450 VA: 0x4546450
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
