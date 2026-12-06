namespace Genesis.Telemetry
{
	public static class GenesisTelemetryNotifications // TypeDefIndex: 6272
	{
		// Fields
		private const string OutboxKey = "TelemetryOutbox";
		private const string OnceReceiptsKey = "TelemetryOnceReceipts";
		private static JObject _configuration; // 0x0
		private static ConditionalWeakTable<Life, GenesisTelemetryNotifications.Owner> _owners; // 0x8
		[ThreadStatic]
		private static int _transactionDepth; // 0x80000000
		[ThreadStatic]
		private static bool _flushing; // 0x80000004
		private static ConditionalWeakTable<GameVars, GenesisTelemetryNotifications.PersistenceRetry> _persistenceRetries; // 0x10
		internal static Func<long> UtcTicks; // 0x18

		// Properties
		private static JObject Configuration { get; }

		// Methods

		// RVA: 0x453C630 Offset: 0x453C630 VA: 0x453C630
		public static bool HasSignal(string signal) { throw new System.NotImplementedException(); }

		// RVA: 0x453F170 Offset: 0x453F170 VA: 0x453F170
		public static IDisposable BeginTransaction() { throw new System.NotImplementedException(); }

		// RVA: 0x453C73C Offset: 0x453C73C VA: 0x453C73C
		public static void Notify(Life life, string signal, Life relatedLife, IDictionary<string, string> context) { throw new System.NotImplementedException(); }

		// RVA: 0x4541158 Offset: 0x4541158 VA: 0x4541158
		public static void NotifyShown(string payload, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4541020 Offset: 0x4541020 VA: 0x4541020
		public static void FlushCurrentLife() { throw new System.NotImplementedException(); }

		// RVA: 0x4541330 Offset: 0x4541330 VA: 0x4541330
		internal static void FlushCurrentLife(bool ready, Action<IGameTelemetryEvent> send) { throw new System.NotImplementedException(); }

		// RVA: 0x4541470 Offset: 0x4541470 VA: 0x4541470
		internal static void FlushCurrentLife(bool ready, Action<IGameTelemetryEvent> send, Action<GameVars> persistAccount) { throw new System.NotImplementedException(); }

		// RVA: 0x453FF30 Offset: 0x453FF30 VA: 0x453FF30
		private static bool PrepareIdentity(JObject definition, GenesisFeatureContainer owner, GenesisFeatureContainer related, Dictionary<string, string> changes) { throw new System.NotImplementedException(); }

		// RVA: 0x4540580 Offset: 0x4540580 VA: 0x4540580
		private static string ReadDescriptor(JToken token, Life life, GenesisFeatureContainer owner, GenesisFeatureContainer related, IDictionary<string, string> changes, IDictionary<string, string> context) { throw new System.NotImplementedException(); }

		// RVA: 0x4542DB4 Offset: 0x4542DB4 VA: 0x4542DB4
		private static string ReadCollectionMetric(Life life, GenesisFeatureContainer owner, JArray names, string maxProperty) { throw new System.NotImplementedException(); }

		// RVA: 0x453F640 Offset: 0x453F640 VA: 0x453F640
		private static string ReadStored(GenesisFeatureContainer owner, string key, IDictionary<string, string> changes) { throw new System.NotImplementedException(); }

		// RVA: 0x453F878 Offset: 0x453F878 VA: 0x453F878
		private static List<GenesisTelemetryNotifications.Pending> ReadOutbox(string text, string lifeId, out int rejected) { throw new System.NotImplementedException(); }

		// RVA: 0x453FE84 Offset: 0x453FE84 VA: 0x453FE84
		private static void ReportRejected(int count) { throw new System.NotImplementedException(); }

		// RVA: 0x4540D6C Offset: 0x4540D6C VA: 0x4540D6C
		private static bool IsValidPayload(string eventName, IDictionary<string, string> payload) { throw new System.NotImplementedException(); }

		// RVA: 0x4543644 Offset: 0x4543644 VA: 0x4543644
		public static Dictionary<string, int> LoadSavedAccountLedger(object saved) { throw new System.NotImplementedException(); }

		// RVA: 0x4542A48 Offset: 0x4542A48 VA: 0x4542A48
		internal static bool TryCommitAccountCounter(GameVars variables, string key, string receipt, out int value, Action persist) { throw new System.NotImplementedException(); }

		// RVA: 0x454293C Offset: 0x454293C VA: 0x454293C
		private static string AccountReceipt(string key, string lifeId, int epoch) { throw new System.NotImplementedException(); }

		// RVA: 0x453F5B0 Offset: 0x453F5B0 VA: 0x453F5B0
		private static bool IsObservationKey(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x453F220 Offset: 0x453F220 VA: 0x453F220
		private static string ExpandContext(string value, IDictionary<string, string> context) { throw new System.NotImplementedException(); }

		// RVA: 0x453EF00 Offset: 0x453EF00 VA: 0x453EF00
		private static JObject get_Configuration() { throw new System.NotImplementedException(); }

		// RVA: 0x4543B98 Offset: 0x4543B98 VA: 0x4543B98
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
