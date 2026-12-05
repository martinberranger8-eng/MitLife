namespace Game.GameSystems
{
	public abstract class MockApiClient : IApiClient // TypeDefIndex: 8947
	{
		// Fields
		private const float OfflineTimeoutSeconds = 6;
		private const int MaxAppliedRequestIds = 100;
		private readonly string _folder; // 0x10
		private readonly string _fileName; // 0x18
		[CompilerGenerated]
		private float <LatencySeconds>k__BackingField; // 0x20
		public const float MinLatencySeconds = 0.2;
		public const float MaxLatencySeconds = 1.2;
		private string _accountPath; // 0x28

		// Properties
		public float LatencySeconds { get; set; }
		private string Folder { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A89F78 Offset: 0x4A89F78 VA: 0x4A89F78
		public float get_LatencySeconds() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A89F80 Offset: 0x4A89F80 VA: 0x4A89F80
		public void set_LatencySeconds(float value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A76898 Offset: 0x4A76898 VA: 0x4A76898
		protected void .ctor(string folder, string fileName) { throw new System.NotImplementedException(); }

		// RVA: 0x4A89F88 Offset: 0x4A89F88 VA: 0x4A89F88
		private string get_Folder() { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1 Slot: 5
		protected abstract string Handle(ApiRequest request, string state);

		// RVA: 0x4A8A0D8 Offset: 0x4A8A0D8 VA: 0x4A8A0D8 Slot: 6
		protected virtual string Reply(ApiRequest request, string state) { throw new System.NotImplementedException(); }

		// RVA: 0x4A8A0E0 Offset: 0x4A8A0E0 VA: 0x4A8A0E0 Slot: 7
		protected virtual bool ClearsAppliedRequests(ApiRequest request) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7898C Offset: 0x4A7898C VA: 0x4A7898C
		protected string ReadTable(string table) { throw new System.NotImplementedException(); }

		// RVA: 0x4A788DC Offset: 0x4A788DC VA: 0x4A788DC
		protected void WriteTable(string table, string json) { throw new System.NotImplementedException(); }

		// RVA: 0x4A8A0E8 Offset: 0x4A8A0E8 VA: 0x4A8A0E8 Slot: 4
		public IEnumerator Send(ApiRequest request, AccountScope scope, Action<ApiResult> done) { throw new System.NotImplementedException(); }

		// RVA: 0x4A8A1A8 Offset: 0x4A8A1A8 VA: 0x4A8A1A8
		private static List<string> ReadAppliedRequestIds(string path) { throw new System.NotImplementedException(); }
	}

}
