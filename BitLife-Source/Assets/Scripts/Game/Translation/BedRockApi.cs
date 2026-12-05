namespace Game.Translation
{
	public class BedRockApi // TypeDefIndex: 8427
	{
		// Fields
		private static string _bedrockUrl; // 0x0
		private const string HeroFirstNameTag = "<hero-first-name>";
		private const string HeroNameTag = "<hero-name>";
		private const string NpcFirstNameTag = "<npc-first-name>";
		private const string NpcNameTag = "<npc-name>";
		private const string NameBoundaryPattern = "[\\p{L}\\p{M}\\p{N}_]";
		public static readonly UnityEvent<TranslationServerResult> OnBedRockTranslationResponse; // 0x8

		// Methods

		// RVA: 0x4998004 Offset: 0x4998004 VA: 0x4998004
		private static string ToLanguageCode(string language) { throw new System.NotImplementedException(); }


		// RVA: 0x49980E8 Offset: 0x49980E8 VA: 0x49980E8
		public static void CallBedrockAPI(List<TranslationEntry> text, string language, Action<List<TranslationEntry>, bool, long> onLoad, int retryCount = 0, SimPerson focusPerson, TranslationRequestContext context) { throw new System.NotImplementedException(); }

		// RVA: 0x4998A1C Offset: 0x4998A1C VA: 0x4998A1C
		public static void Init(string modelBedRockUrl) { throw new System.NotImplementedException(); }


		// RVA: 0x4998AA8 Offset: 0x4998AA8 VA: 0x4998AA8
		public static string FormatOriginalForBedrockRequest(string original, SimPersonName heroName, SimPersonName npcName) { throw new System.NotImplementedException(); }


		// RVA: 0x4998C40 Offset: 0x4998C40 VA: 0x4998C40
		public static string ApplyNameTags(string text, SimPersonName heroName, SimPersonName npcName) { throw new System.NotImplementedException(); }


		// RVA: 0x4999018 Offset: 0x4999018 VA: 0x4999018
		public static string RestoreNameTags(string text, SimPersonName heroName, SimPersonName npcName) { throw new System.NotImplementedException(); }


		// RVA: 0x4998B48 Offset: 0x4998B48 VA: 0x4998B48
		private static string FormatOriginalForBedrockRequest(string original, BedRockApi.BedRockNameTagContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x4998CE0 Offset: 0x4998CE0 VA: 0x4998CE0
		private static string ApplyNameTags(string text, BedRockApi.BedRockNameTagContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x49990B8 Offset: 0x49990B8 VA: 0x49990B8
		private static string RestoreNameTags(string text, BedRockApi.BedRockNameTagContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x49999C0 Offset: 0x49999C0 VA: 0x49999C0
		private static void RestoreNameTags(TranslationServerResult results, BedRockApi.BedRockNameTagContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x499925C Offset: 0x499925C VA: 0x499925C
		private static IEnumerable<BedRockApi.NameTagReplacement> GetNameTagReplacements(BedRockApi.BedRockNameTagContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x4999B58 Offset: 0x4999B58 VA: 0x4999B58
		private static void AddNameTagReplacement(List<BedRockApi.NameTagReplacement> candidates, string name, string tag) { throw new System.NotImplementedException(); }


		// RVA: 0x4999894 Offset: 0x4999894 VA: 0x4999894
		private static string ReplaceName(string text, string name, string tag) { throw new System.NotImplementedException(); }


		// RVA: 0x4999958 Offset: 0x4999958 VA: 0x4999958
		private static string RestoreNameTag(string text, string tag, string name) { throw new System.NotImplementedException(); }


		// RVA: 0x4999C2C Offset: 0x4999C2C VA: 0x4999C2C
		private static string GetNormalizedName(string name) { throw new System.NotImplementedException(); }


		// RVA: 0x4999C74 Offset: 0x4999C74 VA: 0x4999C74
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4999C7C Offset: 0x4999C7C VA: 0x4999C7C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
