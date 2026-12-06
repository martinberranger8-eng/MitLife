namespace Genesis.Services
{
	public static class GenesisPresentationCounter // TypeDefIndex: 6481
	{
		// Fields
		private const string LifePrefix = "__genesis_presented_v1_";
		private static readonly Regex Key; // 0x0
		private static readonly Regex Tag; // 0x8

		// Methods

		// RVA: 0x45A1A68 Offset: 0x45A1A68 VA: 0x45A1A68
		public static bool IsValidKey(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45A1AEC Offset: 0x45A1AEC VA: 0x45A1AEC
		public static bool TryRead(string scope, string key, out int value) { throw new System.NotImplementedException(); }


		// RVA: 0x45A1DD4 Offset: 0x45A1DD4 VA: 0x45A1DD4
		public static bool TryReadNumericTag(string token, out Decimal value) { throw new System.NotImplementedException(); }


		// RVA: 0x45A1FB8 Offset: 0x45A1FB8 VA: 0x45A1FB8
		public static string ResolveTags(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x45A2128 Offset: 0x45A2128 VA: 0x45A2128
		public static bool CommitShown(string key, Life owner) { throw new System.NotImplementedException(); }


		// RVA: 0x45A2494 Offset: 0x45A2494 VA: 0x45A2494
		public static Dictionary<string, int> LoadSaved(object saved) { throw new System.NotImplementedException(); }

		// RVA: 0x45A2A08 Offset: 0x45A2A08 VA: 0x45A2A08
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
