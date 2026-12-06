namespace Genesis.Entities.Bridge
{
	public static class GenesisSuppressionRegistry // TypeDefIndex: 6740
	{
		// Fields
		public const string KeyPrefix = "genesis.suppress.";
		public const string ScopeWhileSet = "while_set";
		public const string ScopeOnce = "once";
		public const string ScopeUntilAgePrefix = "until_age:";

		// Methods

		// RVA: 0x465547C Offset: 0x465547C VA: 0x465547C
		public static string BuildKey(string domain, string slot) { throw new System.NotImplementedException(); }


		// RVA: 0x465557C Offset: 0x465557C VA: 0x465557C
		public static bool IsSuppressed(SimPerson person, string domain, string slot) { throw new System.NotImplementedException(); }


		// RVA: 0x46556A4 Offset: 0x46556A4 VA: 0x46556A4
		private static GenesisPersonBridge ResolveExistingBridge(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x4655728 Offset: 0x4655728 VA: 0x4655728
		private static bool EvaluateScopeToken(GenesisPersonBridge bridge, string key, string token) { throw new System.NotImplementedException(); }


		// RVA: 0x4655914 Offset: 0x4655914 VA: 0x4655914
		private static void ClearClaim(GenesisPersonBridge bridge, string key) { throw new System.NotImplementedException(); }

	}

}
