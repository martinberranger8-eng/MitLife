namespace Genesis.Entities
{
	public static class GenesisNpcNamePool // TypeDefIndex: 6682
	{
		// Fields
		public const string SourceProperty = "name_pool_source";
		private static readonly Dictionary<string, List<GenesisNpcNamePool.NameRow>> Pools; // 0x0

		// Methods

		// RVA: 0x462D670 Offset: 0x462D670 VA: 0x462D670
		public static bool TryApplyOverride(SimEntity npc, GenesisEntityDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x46388D8 Offset: 0x46388D8 VA: 0x46388D8
		public static bool TryApplyOverride(SimEntity npc, GenesisEntityDefinition definition, IEnumerable<SimEntity> existingNpcs) { throw new System.NotImplementedException(); }


		// RVA: 0x4639FA4 Offset: 0x4639FA4 VA: 0x4639FA4
		private static bool TryDraw(List<GenesisNpcNamePool.NameRow> firstNames, List<GenesisNpcNamePool.NameRow> surnames, HashSet<string> avoid, out GenesisNpcNamePool.NameRow chosenFirst, out GenesisNpcNamePool.NameRow chosenLast) { throw new System.NotImplementedException(); }


		// RVA: 0x4639EE4 Offset: 0x4639EE4 VA: 0x4639EE4
		private static string FullNameKey(string first, string last) { throw new System.NotImplementedException(); }


		// RVA: 0x4639E3C Offset: 0x4639E3C VA: 0x4639E3C
		private static bool MatchesAlignment(string row, string requested) { throw new System.NotImplementedException(); }


		// RVA: 0x46398C0 Offset: 0x46398C0 VA: 0x46398C0
		private static List<GenesisNpcNamePool.NameRow> Parse(string csv) { throw new System.NotImplementedException(); }


		// RVA: 0x463A2D0 Offset: 0x463A2D0 VA: 0x463A2D0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
