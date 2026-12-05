namespace Genesis.Achievements
{
	public static class GenesisAchievementRegistry // TypeDefIndex: 6833
	{
		// Fields
		private const string ResourcePath = "genesis/genesis_achievements";
		private const string EmojiAssetPrefix = "a16_emoji-";
		private const string AssetPrefix = "a16_";
		private static readonly Regex IdPattern; // 0x0
		private static Dictionary<string, GenesisAchievementDefinition> _byId; // 0x8
		private static List<GenesisAchievementDefinition> _ordered; // 0x10

		// Properties
		public static IReadOnlyList<GenesisAchievementDefinition> All { get; }

		// Methods

		// RVA: 0x468943C Offset: 0x468943C VA: 0x468943C
		public static IReadOnlyList<GenesisAchievementDefinition> get_All() { throw new System.NotImplementedException(); }


		// RVA: 0x4689C64 Offset: 0x4689C64 VA: 0x4689C64
		public static bool TryGet(string id, out GenesisAchievementDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x4689D58 Offset: 0x4689D58 VA: 0x4689D58
		public static bool IsEligible(GenesisAchievementDefinition definition, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4689FA0 Offset: 0x4689FA0 VA: 0x4689FA0
		public static IReadOnlyList<GenesisAchievementDefinition> ParseDefinitions(string json) { throw new System.NotImplementedException(); }


		// RVA: 0x468A578 Offset: 0x468A578 VA: 0x468A578
		private static string FormatEmojiKey(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x468949C Offset: 0x468949C VA: 0x468949C
		private static void EnsureLoaded() { throw new System.NotImplementedException(); }


		// RVA: 0x468A684 Offset: 0x468A684 VA: 0x468A684
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
