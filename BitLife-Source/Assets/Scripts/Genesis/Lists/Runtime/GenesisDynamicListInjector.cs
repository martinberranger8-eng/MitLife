namespace Genesis.Lists.Runtime
{
	public static class GenesisDynamicListInjector // TypeDefIndex: 6309
	{
		// Fields
		private static readonly ConditionalWeakTable<List, GenesisDynamicListInjector.AppliedRows> Applied; // 0x0
		private static readonly HashSet<string> Warnings; // 0x8

		// Methods

		// RVA: 0x454E69C Offset: 0x454E69C VA: 0x454E69C
		public static void Apply(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x454FF20 Offset: 0x454FF20 VA: 0x454FF20
		internal static bool TryBuildStateVariantReplacement(List list, ListItem current, out ListItem replacement) { throw new System.NotImplementedException(); }


		// RVA: 0x45501D4 Offset: 0x45501D4 VA: 0x45501D4
		private static bool CanReplaceStateVariant(List list, ListItem current, string replacementTileId) { throw new System.NotImplementedException(); }


		// RVA: 0x45503D8 Offset: 0x45503D8 VA: 0x45503D8
		internal static bool TryBuildStateVariantReplacement(string listId, ListItem current, IReadOnlyList<GenesisDynamicListTileDefinition> definitions, Func<GenesisDynamicListTileDefinition, bool> visible, Func<GenesisDynamicListTileDefinition, ListItem> build, out ListItem replacement) { throw new System.NotImplementedException(); }


		// RVA: 0x455064C Offset: 0x455064C VA: 0x455064C
		internal static void ReplaceTrackedStateVariant(List list, ListItem previous, ListItem replacement) { throw new System.NotImplementedException(); }


		// RVA: 0x454FE20 Offset: 0x454FE20 VA: 0x454FE20
		private static void WarnOnce(string message) { throw new System.NotImplementedException(); }


		// RVA: 0x454EC58 Offset: 0x454EC58 VA: 0x454EC58
		internal static void ApplyDefinitions(List list, IReadOnlyList<GenesisDynamicListTileDefinition> definitions, Func<GenesisDynamicListTileDefinition, ListItem> build, Action<string> warn) { throw new System.NotImplementedException(); }


		// RVA: 0x45507D8 Offset: 0x45507D8 VA: 0x45507D8
		private static bool TryResolveIndex(List list, GenesisDynamicListTileDefinition definition, Action<string> warn, out int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4550F30 Offset: 0x4550F30 VA: 0x4550F30
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
