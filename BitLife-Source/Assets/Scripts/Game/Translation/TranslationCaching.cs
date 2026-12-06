namespace Game.Translation
{
	public class TranslationCaching // TypeDefIndex: 8467
	{
		// Fields
		private static Dictionary<ulong, string> cache; // 0x0
		private static CachedTranslationsSet cachedTranslations; // 0x8
		private static List<string> englishMiss; // 0x10
		private const int SkippedAsTranslatedCapacity = 4096;
		private static HashSet<string> skippedAsTranslated; // 0x18
		private static HashSet<string> firstNameLookup; // 0x20
		private static HashSet<string> lastNameLookup; // 0x28
		private static bool nameLookupLoaded; // 0x30
		private static bool isLoaded; // 0x31
		private static TranslationDomains _domains; // 0x38
		public static UnityEvent<string, string> OnCacheHit; // 0x40
		public static UnityEvent<string> OnCacheMiss; // 0x48

		// Properties
		public static IReadOnlyCollection<string> SkippedAsTranslated { get; }
		public static int CacheSize { get; }

		// Methods

		// RVA: 0x49C3850 Offset: 0x49C3850 VA: 0x49C3850
		public static IReadOnlyCollection<string> get_SkippedAsTranslated() { throw new System.NotImplementedException(); }


		// RVA: 0x49C38CC Offset: 0x49C38CC VA: 0x49C38CC
		public static int get_CacheSize() { throw new System.NotImplementedException(); }


		// RVA: 0x49C3968 Offset: 0x49C3968 VA: 0x49C3968
		public static string GetTranslation(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C426C Offset: 0x49C426C VA: 0x49C426C
		private static void ReportAlreadyTranslated(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C3F28 Offset: 0x49C3F28 VA: 0x49C3F28
		private static bool TryGetTaggedTextTranslation(string text, out string translated) { throw new System.NotImplementedException(); }


		// RVA: 0x49C44F8 Offset: 0x49C44F8 VA: 0x49C44F8
		private static bool AppendTranslatedTextSegment(string segment, StringBuilder result, ref bool translatedAnySegment) { throw new System.NotImplementedException(); }


		// RVA: 0x49C4758 Offset: 0x49C4758 VA: 0x49C4758
		private static bool TryGetCachedTranslation(string text, out string translated) { throw new System.NotImplementedException(); }


		// RVA: 0x49C4898 Offset: 0x49C4898 VA: 0x49C4898
		private static bool ContainsLetterOrDigit(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C43A0 Offset: 0x49C43A0 VA: 0x49C43A0
		private static void TrackMiss(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C4938 Offset: 0x49C4938 VA: 0x49C4938
		public static bool HasTranslation(string text, out string translated) { throw new System.NotImplementedException(); }


		// RVA: 0x49C3CCC Offset: 0x49C3CCC VA: 0x49C3CCC
		private static bool IsIgnoreText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C4DD8 Offset: 0x49C4DD8 VA: 0x49C4DD8
		private static bool IsTaggedNumber(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C4F2C Offset: 0x49C4F2C VA: 0x49C4F2C
		private static bool IsNumberPair(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C50F8 Offset: 0x49C50F8 VA: 0x49C50F8
		private static bool IsCountryFirstLastName(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C54C8 Offset: 0x49C54C8 VA: 0x49C54C8
		private static void EnsureNameLookupLoaded() { throw new System.NotImplementedException(); }


		// RVA: 0x49C5BA8 Offset: 0x49C5BA8 VA: 0x49C5BA8
		private static void AddNamesToLookup(List<DataName> source, HashSet<string> target) { throw new System.NotImplementedException(); }


		// RVA: 0x49C52D8 Offset: 0x49C52D8 VA: 0x49C52D8
		private static bool TryExtractFirstAndLastName(string text, out string firstName, out string lastName) { throw new System.NotImplementedException(); }


		// RVA: 0x49C5D3C Offset: 0x49C5D3C VA: 0x49C5D3C
		private static bool IsPossibleNameToken(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C4AEC Offset: 0x49C4AEC VA: 0x49C4AEC
		private static bool IsNumber(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C4CD0 Offset: 0x49C4CD0 VA: 0x49C4CD0
		private static bool IsTemperature(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C5E14 Offset: 0x49C5E14 VA: 0x49C5E14
		public static void AddTranslation(string originalText, string translatedText) { throw new System.NotImplementedException(); }


		// RVA: 0x49C3DE4 Offset: 0x49C3DE4 VA: 0x49C3DE4
		private static void RegisterTranslated(string originalText, string translatedText, bool composed = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49C5F74 Offset: 0x49C5F74 VA: 0x49C5F74
		public static void TryAddTranslation(string originalText, string translatedText) { throw new System.NotImplementedException(); }


		// RVA: 0x49C6000 Offset: 0x49C6000 VA: 0x49C6000
		public static bool TryGetTranslation(string originalText, out string translatedText) { throw new System.NotImplementedException(); }


		// RVA: 0x49C61A4 Offset: 0x49C61A4 VA: 0x49C61A4
		public static List<string> GetTranslationList(List<string> list) { throw new System.NotImplementedException(); }


		// RVA: 0x49C129C Offset: 0x49C129C VA: 0x49C129C
		public static bool IsAlreadyTranslated(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C6418 Offset: 0x49C6418 VA: 0x49C6418
		public static void ResetCache() { throw new System.NotImplementedException(); }


		// RVA: 0x49C6568 Offset: 0x49C6568 VA: 0x49C6568
		public static void SaveCache(string language) { throw new System.NotImplementedException(); }


		// RVA: 0x49C66F0 Offset: 0x49C66F0 VA: 0x49C66F0
		public static void SaveENMissCache() { throw new System.NotImplementedException(); }


		// RVA: 0x49C6838 Offset: 0x49C6838 VA: 0x49C6838
		public static void LoadCache(string language) { throw new System.NotImplementedException(); }


		// RVA: 0x49C6C64 Offset: 0x49C6C64 VA: 0x49C6C64
		public static void LoadDomain(string language, string domainName) { throw new System.NotImplementedException(); }


		// RVA: 0x49C7154 Offset: 0x49C7154 VA: 0x49C7154
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x49C715C Offset: 0x49C715C VA: 0x49C715C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
