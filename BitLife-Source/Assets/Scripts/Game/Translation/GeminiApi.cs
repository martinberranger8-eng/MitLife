namespace Game.Translation
{
	public class GeminiApi // TypeDefIndex: 8443
	{
		// Fields
		private static string apiKey; // 0x0
		private static string modelName; // 0x8
		private const int ERROR_503_RETRY_COUNT = 3;
		private const string PROHIBITED_CONTENT = "PROHIBITED_CONTENT";
		public const string UNAUTHORIZE_TRANSLATION = "(Unauthorized translation)";
		public static GeminiTokenDetail totaltokenDetails; // 0x10

		// Methods

		// RVA: 0x49B83DC Offset: 0x49B83DC VA: 0x49B83DC
		public static void CallGeminiAPI(List<TranslationEntry> text, string language, Action<List<TranslationEntry>, bool, long> onLoad, TranslationRequestContext context) { throw new System.NotImplementedException(); }


		// RVA: 0x49B967C Offset: 0x49B967C VA: 0x49B967C
		private static bool ApplyPositionalTranslations(List<TranslationEntry> text, string generatedText) { throw new System.NotImplementedException(); }


		// RVA: 0x49B9A9C Offset: 0x49B9A9C VA: 0x49B9A9C
		public static void Init(string modelGeminiApiKey, string modelGeminiUrl, string modelGeminiModel) { throw new System.NotImplementedException(); }


		// RVA: 0x49B9BEC Offset: 0x49B9BEC VA: 0x49B9BEC
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x49B9BF4 Offset: 0x49B9BF4 VA: 0x49B9BF4
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
