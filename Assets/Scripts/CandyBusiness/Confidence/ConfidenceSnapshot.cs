namespace CandyBusiness.Confidence
{
	public class ConfidenceSnapshot : IDisposable // TypeDefIndex: 9338
	{
		// Fields
		private const string AppsFlyerIdPlayerPrefsKey = "AppsFlyerID";
		[CompilerGenerated]
		private ConfidenceSnapshot.LocalState <State>k__BackingField; // 0x10
		private readonly CancellationTokenSource cts; // 0x18
		private const string Platform = "iOS";

		// Properties
		public ConfidenceSnapshot.LocalState State { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B0B8D4 Offset: 0x4B0B8D4 VA: 0x4B0B8D4
		public ConfidenceSnapshot.LocalState get_State() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B0B8DC Offset: 0x4B0B8DC VA: 0x4B0B8DC
		protected void set_State(ConfidenceSnapshot.LocalState value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0B8E4 Offset: 0x4B0B8E4 VA: 0x4B0B8E4
		public int HydrateAttributes() { throw new System.NotImplementedException(); }

		// RVA: 0x4B0BF20 Offset: 0x4B0BF20 VA: 0x4B0BF20
		public Dictionary<string, object> BuildEvaluationContext() { throw new System.NotImplementedException(); }

		// RVA: 0x4B0C2F0 Offset: 0x4B0C2F0 VA: 0x4B0C2F0
		public int RefreshAttributes(IEnumerable<ConfidencePurchaseReceipt> newReceipts) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0CEB8 Offset: 0x4B0CEB8 VA: 0x4B0CEB8
		private static void Collect(string name, Action collect) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0D020 Offset: 0x4B0D020 VA: 0x4B0D020
		private int ReconcileHistoricalReceipts() { throw new System.NotImplementedException(); }

		// RVA: 0x4B0DAF4 Offset: 0x4B0DAF4 VA: 0x4B0DAF4
		private static bool IsWebShopStateKnown() { throw new System.NotImplementedException(); }

		// RVA: 0x4B0DC34 Offset: 0x4B0DC34 VA: 0x4B0DC34
		private static void RefreshInstallTime() { throw new System.NotImplementedException(); }

		// RVA: 0x4B0DFD4 Offset: 0x4B0DFD4 VA: 0x4B0DFD4
		private static void RefreshSeason() { throw new System.NotImplementedException(); }

		// RVA: 0x4B0E250 Offset: 0x4B0E250 VA: 0x4B0E250
		private void RefreshTransactions() { throw new System.NotImplementedException(); }

		// RVA: 0x4B08C54 Offset: 0x4B08C54 VA: 0x4B08C54
		public bool TrySerialize(out string json) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0F018 Offset: 0x4B0F018 VA: 0x4B0F018
		public Awaitable<bool> LoadAsync(string path, int maxRetries = 3, int retryDelayMs = 500) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(ConfidenceSnapshot.<LoadRoutine>d__17))]
		// RVA: 0x4B0F104 Offset: 0x4B0F104 VA: 0x4B0F104
		private Awaitable<bool> LoadRoutine(string path, int maxRetries, int retryDelayMs) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0F1F0 Offset: 0x4B0F1F0 VA: 0x4B0F1F0 Slot: 4
		public void Dispose() { throw new System.NotImplementedException(); }

		// RVA: 0x4B0F234 Offset: 0x4B0F234 VA: 0x4B0F234
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
