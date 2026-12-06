namespace Genesis.Lists.Runtime
{
	public static class GenesisDynamicListRegistry // TypeDefIndex: 6312
	{
		// Fields
		public const string ResourceName = "genesis_dynamic_lists";
		public static readonly IReadOnlyList<GenesisDynamicListRegistry.Surface> KnownSurfaces; // 0x0
		public static readonly IReadOnlyCollection<string> KnownSurfaceIds; // 0x8
		private static bool _loaded; // 0x10
		private static readonly Dictionary<string, List<string>> Tiles; // 0x18
		private static readonly Dictionary<string, List<string>> Replacements; // 0x20
		private static readonly HashSet<string> Observed; // 0x28

		// Methods

		// RVA: 0x4551588 Offset: 0x4551588 VA: 0x4551588
		public static void EnsureLoaded() { throw new System.NotImplementedException(); }


		// RVA: 0x4551D8C Offset: 0x4551D8C VA: 0x4551D8C
		public static GenesisDynamicListCatalog Parse(string json) { throw new System.NotImplementedException(); }


		// RVA: 0x4553C80 Offset: 0x4553C80 VA: 0x4553C80
		private static string RequiredId(JObject tile, string field) { throw new System.NotImplementedException(); }


		// RVA: 0x454EBD0 Offset: 0x454EBD0 VA: 0x454EBD0
		internal static IReadOnlyList<GenesisDynamicListTileDefinition> ForList(string listId) { throw new System.NotImplementedException(); }


		// RVA: 0x45540B4 Offset: 0x45540B4 VA: 0x45540B4
		internal static IReadOnlyList<GenesisDynamicListReplacementDefinition> ReplacementsForList(string listId) { throw new System.NotImplementedException(); }


		// RVA: 0x45542DC Offset: 0x45542DC VA: 0x45542DC
		internal static IReadOnlyList<GenesisDynamicListTileDefinition> ForValidation(string listId) { throw new System.NotImplementedException(); }


		// RVA: 0x4553E6C Offset: 0x4553E6C VA: 0x4553E6C
		private static IReadOnlyList<GenesisDynamicListTileDefinition> ReadList(string listId, bool observe) { throw new System.NotImplementedException(); }


		// RVA: 0x4554364 Offset: 0x4554364 VA: 0x4554364
		public static string[] UnobservedReferences() { throw new System.NotImplementedException(); }


		// RVA: 0x455464C Offset: 0x455464C VA: 0x455464C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
