namespace Game.Translation
{
	public class TranslationAnalytics // TypeDefIndex: 8466
	{
		// Fields
		private static readonly Stopwatch translationStopwatch; // 0x0
		private static long totalTranslationTimeMs; // 0x8
		private static int translationCount; // 0x10
		private static bool initialized; // 0x14
		private static int _localCacheHits; // 0x18
		private static int _localCacheMiss; // 0x1C
		private const int BEDROCK_ANALYTICS_TIMER = 3000;
		private static readonly Stopwatch bedRockTranslationStopwatch; // 0x20
		private static readonly Stopwatch cacheTranslationCompletedStopwatch; // 0x28
		private static int _bedRockCachedItems; // 0x30
		private static int _bedRockCacheHit; // 0x34
		private static int _bedRockDynamoDb; // 0x38
		private static int _bedRockLlm; // 0x3C
		private static int _bedRockInputTokens; // 0x40
		private static int _bedRockOutputTokens; // 0x44
		private static int _bedRockTotalTokens; // 0x48
		private static Dictionary<ulong, string> translationCompletedTracked; // 0x50
		private static int _translation_completed_server_count; // 0x58
		private static int _translation_completed_cache_count; // 0x5C
		private static int _translation_missed_server_count; // 0x60
		private static int _translation_missed_cache_count; // 0x64

		// Methods

		// RVA: 0x49C091C Offset: 0x49C091C VA: 0x49C091C
		public static void Initialize() { throw new System.NotImplementedException(); }


		// RVA: 0x49C0B58 Offset: 0x49C0B58 VA: 0x49C0B58
		public static void SubscribeEvents() { throw new System.NotImplementedException(); }


		// RVA: 0x49C0FFC Offset: 0x49C0FFC VA: 0x49C0FFC
		private static void OnCacheHit(string text, string translated) { throw new System.NotImplementedException(); }


		// RVA: 0x49C1864 Offset: 0x49C1864 VA: 0x49C1864
		private static void OnCacheMiss(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49C1A24 Offset: 0x49C1A24 VA: 0x49C1A24
		private static void OnServerTranslationCompleted(List<TranslationEntry> entries) { throw new System.NotImplementedException(); }


		// RVA: 0x49C1F70 Offset: 0x49C1F70 VA: 0x49C1F70
		private static void TrySendServerTranslationCompleted() { throw new System.NotImplementedException(); }


		// RVA: 0x49C13E8 Offset: 0x49C13E8 VA: 0x49C13E8
		private static void TrySendLocalCacheTranslationCompleted() { throw new System.NotImplementedException(); }


		// RVA: 0x49C2394 Offset: 0x49C2394 VA: 0x49C2394
		private static void OnLocalCacheHit(int count) { throw new System.NotImplementedException(); }


		// RVA: 0x49C2404 Offset: 0x49C2404 VA: 0x49C2404
		private static void OnLocalCacheMiss(int count) { throw new System.NotImplementedException(); }


		// RVA: 0x49C2474 Offset: 0x49C2474 VA: 0x49C2474
		private static void OnYearIncremented(int year) { throw new System.NotImplementedException(); }


		// RVA: 0x49C2544 Offset: 0x49C2544 VA: 0x49C2544
		public static void UnsubscribeEvents() { throw new System.NotImplementedException(); }


		// RVA: 0x49C29E0 Offset: 0x49C29E0 VA: 0x49C29E0
		private static void OnBedRockTranslationResponse(TranslationServerResult result) { throw new System.NotImplementedException(); }


		// RVA: 0x49C2E90 Offset: 0x49C2E90 VA: 0x49C2E90
		private static void ResetBedRockTranslationData() { throw new System.NotImplementedException(); }


		// RVA: 0x49C2F44 Offset: 0x49C2F44 VA: 0x49C2F44
		private static void OnTranslationIndicatorChanged(bool show) { throw new System.NotImplementedException(); }


		// RVA: 0x49C3530 Offset: 0x49C3530 VA: 0x49C3530
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x49C3538 Offset: 0x49C3538 VA: 0x49C3538
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
