namespace Genesis.Entities.Bridge
{
	public static class GenesisBridgeAliasResolver // TypeDefIndex: 6695
	{
		// Fields
		private static readonly Regex AliasTokenRegex; // 0x0

		// Methods

		// RVA: 0x46418A0 Offset: 0x46418A0 VA: 0x46418A0
		public static bool IsRelationRoot(string root) { throw new System.NotImplementedException(); }


		// RVA: 0x46419E0 Offset: 0x46419E0 VA: 0x46419E0
		public static bool TryParseAlias(string token, out GenesisBridgeAliasResolver.RelationKind kind, out int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4641C80 Offset: 0x4641C80 VA: 0x4641C80
		public static SimPerson ResolveCanonicalPerson(string aliasToken, Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4641D60 Offset: 0x4641D60 VA: 0x4641D60
		public static SimPerson ResolveCanonicalPerson(GenesisBridgeAliasResolver.RelationKind kind, int index, Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x46421DC Offset: 0x46421DC VA: 0x46421DC
		public static GenesisPersonBridge ResolveExistingBridge(string aliasToken, Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x46422A4 Offset: 0x46422A4 VA: 0x46422A4
		public static GenesisPersonBridge ResolveExistingBridge(GenesisBridgeAliasResolver.RelationKind kind, int index, Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4641F58 Offset: 0x4641F58 VA: 0x4641F58
		private static SimPerson ResolveSpouse(Life life) { throw new System.NotImplementedException(); }


		// RVA: 0x4641F88 Offset: 0x4641F88 VA: 0x4641F88
		private static SimPerson ElementAtOneBased(List<SimPerson> list, int oneBasedIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x4642018 Offset: 0x4642018 VA: 0x4642018
		private static SimPerson ElementAtOneBased(IList list, int oneBasedIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x4642384 Offset: 0x4642384 VA: 0x4642384
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
