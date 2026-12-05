namespace Genesis.Lists.Runtime
{
	public static class GenesisFavoritesRegistry // TypeDefIndex: 6325
	{
		// Fields
		public const string ResourceName = "genesis_favorites";
		private const string SavedPrefix = "genesis:";
		private static IReadOnlyList<GenesisFavoriteDefinition> _items; // 0x0
		private static bool _loaded; // 0x8

		// Properties
		public static IReadOnlyList<GenesisFavoriteDefinition> Items { get; }

		// Methods

		// RVA: 0x4558384 Offset: 0x4558384 VA: 0x4558384
		public static IReadOnlyList<GenesisFavoriteDefinition> get_Items() { throw new System.NotImplementedException(); }


		// RVA: 0x4559224 Offset: 0x4559224 VA: 0x4559224
		public static void EnsureLoaded() { throw new System.NotImplementedException(); }


		// RVA: 0x4559558 Offset: 0x4559558 VA: 0x4559558
		public static IReadOnlyList<GenesisFavoriteDefinition> Parse(string json, IReadOnlyList<GenesisDynamicListTileDefinition> t4Tiles) { throw new System.NotImplementedException(); }


		// RVA: 0x455A7F0 Offset: 0x455A7F0 VA: 0x455A7F0
		private static string RequiredText(JObject row, string name, bool allowEmpty = False) { throw new System.NotImplementedException(); }

		// RVA: 0x455AA04 Offset: 0x455AA04 VA: 0x455AA04
		public static bool IsAvailable(GenesisFavoriteDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x455AA4C Offset: 0x455AA4C VA: 0x455AA4C
		public static string SavedKey(string tileId) { throw new System.NotImplementedException(); }


		// RVA: 0x4558D0C Offset: 0x4558D0C VA: 0x4558D0C
		public static bool IsSelected(ArrayList saved, string tileId) { throw new System.NotImplementedException(); }


		// RVA: 0x455AAAC Offset: 0x455AAAC VA: 0x455AAAC
		public static void Toggle(ArrayList saved, string tileId) { throw new System.NotImplementedException(); }


		// RVA: 0x455AC48 Offset: 0x455AC48 VA: 0x455AC48
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
