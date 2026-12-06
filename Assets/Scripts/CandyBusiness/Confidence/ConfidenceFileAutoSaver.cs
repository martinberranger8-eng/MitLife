namespace CandyBusiness.Confidence
{
	public class ConfidenceFileAutoSaver : IDisposable // TypeDefIndex: 9329
	{
		// Fields
		[CompilerGenerated]
		private string <Path>k__BackingField; // 0x10
		private readonly float saveIntervalMinutes; // 0x18
		private readonly int debounceMs; // 0x1C
		private readonly int maxRetries; // 0x20
		private readonly int retryDelayMs; // 0x24
		private readonly bool isValidPath; // 0x28
		private CancellationTokenSource cts; // 0x30
		private ConfidenceSnapshot snapshot; // 0x38
		private Action tick; // 0x40
		private bool disposed; // 0x48
		private bool dirty; // 0x49
		private bool debouncePending; // 0x4A
		private bool writeInProgress; // 0x4B
		private bool pendingSave; // 0x4C

		// Properties
		public string Path { get; set; }
		public bool IsDirty { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B0763C Offset: 0x4B0763C VA: 0x4B0763C
		public string get_Path() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B07644 Offset: 0x4B07644 VA: 0x4B07644
		private void set_Path(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0764C Offset: 0x4B0764C VA: 0x4B0764C
		public bool get_IsDirty() { throw new System.NotImplementedException(); }

		// RVA: 0x4B07670 Offset: 0x4B07670 VA: 0x4B07670
		public void .ctor(string path, float saveIntervalMinutes = 2, float debounceSeconds = 1, int maxRetries = 3, int retryDelayMs = 500) { throw new System.NotImplementedException(); }

		// RVA: 0x4B07C3C Offset: 0x4B07C3C VA: 0x4B07C3C Slot: 4
		public void Dispose() { throw new System.NotImplementedException(); }

		// RVA: 0x4B08360 Offset: 0x4B08360 VA: 0x4B08360
		public void Start(ConfidenceSnapshot toSave, bool saveNow, Action onTick) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0831C Offset: 0x4B0831C VA: 0x4B0831C
		public void Stop() { throw new System.NotImplementedException(); }

		// RVA: 0x4B08784 Offset: 0x4B08784 VA: 0x4B08784
		public void Save() { throw new System.NotImplementedException(); }

		// RVA: 0x4B0886C Offset: 0x4B0886C VA: 0x4B0886C
		public void QueueSave() { throw new System.NotImplementedException(); }

		// RVA: 0x4B089E8 Offset: 0x4B089E8 VA: 0x4B089E8
		private void OnAttributeValueChanged(ConfidenceAttribute attribute) { throw new System.NotImplementedException(); }

		// RVA: 0x4B089EC Offset: 0x4B089EC VA: 0x4B089EC
		private void OnApplicationFocusChanged(bool hasFocus) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0789C Offset: 0x4B0789C VA: 0x4B0789C
		private void SubscribeAttributes() { throw new System.NotImplementedException(); }

		// RVA: 0x4B07D34 Offset: 0x4B07D34 VA: 0x4B07D34
		private void UnsubscribeAttributes() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(ConfidenceFileAutoSaver.<DebouncedSaveAsync>d__29))]
		// RVA: 0x4B0894C Offset: 0x4B0894C VA: 0x4B0894C
		private Awaitable DebouncedSaveAsync(CancellationToken token) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0860C Offset: 0x4B0860C VA: 0x4B0860C
		private void RequestSave() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(ConfidenceFileAutoSaver.<TickLoopAsync>d__31))]
		// RVA: 0x4B086E8 Offset: 0x4B086E8 VA: 0x4B086E8
		private Awaitable TickLoopAsync(CancellationToken token) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(ConfidenceFileAutoSaver.<SaveOnceAsync>d__32))]
		// RVA: 0x4B08ACC Offset: 0x4B08ACC VA: 0x4B08ACC
		private Awaitable SaveOnceAsync(CancellationTokenSource source) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(ConfidenceFileAutoSaver.<WriteWithRetryAsync>d__33))]
		// RVA: 0x4B08B74 Offset: 0x4B08B74 VA: 0x4B08B74
		private Awaitable<bool> WriteWithRetryAsync(string json, CancellationToken token) { throw new System.NotImplementedException(); }

		// RVA: 0x4B080D4 Offset: 0x4B080D4 VA: 0x4B080D4
		private void FlushSynchronously() { throw new System.NotImplementedException(); }

		// RVA: 0x4B08F68 Offset: 0x4B08F68 VA: 0x4B08F68
		private void CommitTempFile(string tempPath, string backupPath) { throw new System.NotImplementedException(); }

		// RVA: 0x4B08FCC Offset: 0x4B08FCC VA: 0x4B08FCC
		private static void CleanupTempFiles(string tempPath, string backupPath) { throw new System.NotImplementedException(); }
	}

}
