namespace Genesis.Services
{
	public sealed class GenesisDataSheetImpacts // TypeDefIndex: 6436
	{
		// Fields
		private readonly Dictionary<string, GenesisContent> _pendingBySheet; // 0x10
		private readonly List<string> _pendingOrder; // 0x18

		// Properties
		public bool HasPending { get; }

		// Methods

		// RVA: 0x458CB48 Offset: 0x458CB48 VA: 0x458CB48
		private static string NormalizeSheetKey(string sheetName) { throw new System.NotImplementedException(); }


		// RVA: 0x458CB94 Offset: 0x458CB94 VA: 0x458CB94
		public void RegisterDraw(GenesisContent content) { throw new System.NotImplementedException(); }


		// RVA: 0x458CE24 Offset: 0x458CE24 VA: 0x458CE24
		public void ApplyPending(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x458D668 Offset: 0x458D668 VA: 0x458D668
		public void ApplyForSheet(string sheetName, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x458D218 Offset: 0x458D218 VA: 0x458D218
		private static void ApplyOne(GenesisContent content, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x458D87C Offset: 0x458D87C VA: 0x458D87C
		private static bool IsNormalizedRowFullyValid(string normalized, out string offendingToken) { throw new System.NotImplementedException(); }


		// RVA: 0x458D920 Offset: 0x458D920 VA: 0x458D920
		private static bool IsTokenValid(string token) { throw new System.NotImplementedException(); }


		// RVA: 0x458CD84 Offset: 0x458CD84 VA: 0x458CD84
		private void RemovePending(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x458DBEC Offset: 0x458DBEC VA: 0x458DBEC
		public void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x458DC84 Offset: 0x458DC84 VA: 0x458DC84
		public bool get_HasPending() { throw new System.NotImplementedException(); }


		// RVA: 0x458D78C Offset: 0x458D78C VA: 0x458D78C
		public static string NormalizeDataSheetImpacts(string impacts) { throw new System.NotImplementedException(); }


		// RVA: 0x458DCE4 Offset: 0x458DCE4 VA: 0x458DCE4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
