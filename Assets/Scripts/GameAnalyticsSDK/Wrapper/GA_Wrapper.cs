namespace GameAnalyticsSDK.Wrapper
{
	public class GA_Wrapper // TypeDefIndex: 6843
	{
		// Methods

		// RVA: 0x46922B0 Offset: 0x46922B0 VA: 0x46922B0
		private static extern void configureAvailableCustomDimensions01(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x46922D8 Offset: 0x46922D8 VA: 0x46922D8
		private static extern void configureAvailableCustomDimensions02(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x4692300 Offset: 0x4692300 VA: 0x4692300
		private static extern void configureAvailableCustomDimensions03(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x4692328 Offset: 0x4692328 VA: 0x4692328
		private static extern void configureAvailableResourceCurrencies(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x4692350 Offset: 0x4692350 VA: 0x4692350
		private static extern void configureAvailableResourceItemTypes(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x4692378 Offset: 0x4692378 VA: 0x4692378
		private static extern void configureSdkGameEngineVersion(string unitySdkVersion) { throw new System.NotImplementedException(); }

		// RVA: 0x46923A0 Offset: 0x46923A0 VA: 0x46923A0
		private static extern void configureGameEngineVersion(string unityEngineVersion) { throw new System.NotImplementedException(); }

		// RVA: 0x46923C8 Offset: 0x46923C8 VA: 0x46923C8
		private static extern void configureBuild(string build) { throw new System.NotImplementedException(); }

		// RVA: 0x46923F0 Offset: 0x46923F0 VA: 0x46923F0
		private static extern void configureUserId(string userId) { throw new System.NotImplementedException(); }

		// RVA: 0x4692418 Offset: 0x4692418 VA: 0x4692418
		private static extern void configureExternalUserId(string userId) { throw new System.NotImplementedException(); }

		// RVA: 0x4692440 Offset: 0x4692440 VA: 0x4692440
		private static extern void configureAutoDetectAppVersion(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4692444 Offset: 0x4692444 VA: 0x4692444
		private static extern void gaInitialize(string gamekey, string gamesecret, bool nativeErrorReporting) { throw new System.NotImplementedException(); }

		// RVA: 0x469249C Offset: 0x469249C VA: 0x469249C
		private static extern void setCustomDimension01(string customDimension) { throw new System.NotImplementedException(); }

		// RVA: 0x46924C4 Offset: 0x46924C4 VA: 0x46924C4
		private static extern void setCustomDimension02(string customDimension) { throw new System.NotImplementedException(); }

		// RVA: 0x46924EC Offset: 0x46924EC VA: 0x46924EC
		private static extern void setCustomDimension03(string customDimension) { throw new System.NotImplementedException(); }

		// RVA: 0x4692514 Offset: 0x4692514 VA: 0x4692514
		private static extern void setGlobalCustomEventFields(string customFields) { throw new System.NotImplementedException(); }

		// RVA: 0x469253C Offset: 0x469253C VA: 0x469253C
		private static extern void addBusinessEvent(string currency, int amount, string itemType, string itemId, string cartType, string receipt, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x469261C Offset: 0x469261C VA: 0x469261C
		private static extern void addBusinessEventAndAutoFetchReceipt(string currency, int amount, string itemType, string itemId, string cartType, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x46926E0 Offset: 0x46926E0 VA: 0x46926E0
		private static extern void addResourceEvent(int flowType, string currency, float amount, string itemType, string itemId, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4692794 Offset: 0x4692794 VA: 0x4692794
		private static extern void addProgressionEvent(int progressionStatus, string progression01, string progression02, string progression03, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4692838 Offset: 0x4692838 VA: 0x4692838
		private static extern void addProgressionEventWithScore(int progressionStatus, string progression01, string progression02, string progression03, int score, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x46928EC Offset: 0x46928EC VA: 0x46928EC
		private static extern void addDesignEvent(string eventId, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4692944 Offset: 0x4692944 VA: 0x4692944
		private static extern void addDesignEventWithValue(string eventId, float value, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x46929AC Offset: 0x46929AC VA: 0x46929AC
		private static extern void addErrorEvent(int severity, string message, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4692A10 Offset: 0x4692A10 VA: 0x4692A10
		private static extern void addAdEventWithDuration(int adAction, int adType, string adSdkName, string adPlacement, long duration, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4692AB0 Offset: 0x4692AB0 VA: 0x4692AB0
		private static extern void addAdEventWithReason(int adAction, int adType, string adSdkName, string adPlacement, int noAdReason, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4692B50 Offset: 0x4692B50 VA: 0x4692B50
		private static extern void addAdEvent(int adAction, int adType, string adSdkName, string adPlacement, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4692BE0 Offset: 0x4692BE0 VA: 0x4692BE0
		private static extern void addImpressionEvent(string adNetworkName, string adNetworkVersion, string impressionData, string fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4692C78 Offset: 0x4692C78 VA: 0x4692C78
		private static extern void setEnabledInfoLog(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4692C7C Offset: 0x4692C7C VA: 0x4692C7C
		private static extern void setEnabledVerboseLog(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4692C80 Offset: 0x4692C80 VA: 0x4692C80
		private static extern void setManualSessionHandling(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4692C84 Offset: 0x4692C84 VA: 0x4692C84
		private static extern void setEventSubmission(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4692C88 Offset: 0x4692C88 VA: 0x4692C88
		private static extern void setEventSubmission(bool enabled, bool doCache) { throw new System.NotImplementedException(); }

		// RVA: 0x4692C8C Offset: 0x4692C8C VA: 0x4692C8C
		private static extern void gameAnalyticsStartSession() { throw new System.NotImplementedException(); }

		// RVA: 0x4692C90 Offset: 0x4692C90 VA: 0x4692C90
		private static extern void gameAnalyticsEndSession() { throw new System.NotImplementedException(); }

		// RVA: 0x4692C94 Offset: 0x4692C94 VA: 0x4692C94
		private static extern string getRemoteConfigsValueAsString(string key, string defaultValue) { throw new System.NotImplementedException(); }

		// RVA: 0x4692D00 Offset: 0x4692D00 VA: 0x4692D00
		private static extern bool isRemoteConfigsReady() { throw new System.NotImplementedException(); }

		// RVA: 0x4692D1C Offset: 0x4692D1C VA: 0x4692D1C
		private static extern string getRemoteConfigsContentAsString() { throw new System.NotImplementedException(); }

		// RVA: 0x4692D50 Offset: 0x4692D50 VA: 0x4692D50
		private static extern string getRemoteConfigsContentAsJSON() { throw new System.NotImplementedException(); }

		// RVA: 0x4692D84 Offset: 0x4692D84 VA: 0x4692D84
		private static extern string getABTestingId() { throw new System.NotImplementedException(); }

		// RVA: 0x4692DB8 Offset: 0x4692DB8 VA: 0x4692DB8
		private static extern string getABTestingVariantId() { throw new System.NotImplementedException(); }

		// RVA: 0x4692DEC Offset: 0x4692DEC VA: 0x4692DEC
		private static extern void startTimer(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4692E14 Offset: 0x4692E14 VA: 0x4692E14
		private static extern void pauseTimer(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4692E3C Offset: 0x4692E3C VA: 0x4692E3C
		private static extern void resumeTimer(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4692E64 Offset: 0x4692E64 VA: 0x4692E64
		private static extern long stopTimer(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4690398 Offset: 0x4690398 VA: 0x4690398
		public static extern string getUserId() { throw new System.NotImplementedException(); }

		// RVA: 0x4692E98 Offset: 0x4692E98 VA: 0x4692E98
		public static extern string getExternalUserId() { throw new System.NotImplementedException(); }

		// RVA: 0x4692ECC Offset: 0x4692ECC VA: 0x4692ECC
		public static extern void useRandomizedId(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4692ED0 Offset: 0x4692ED0 VA: 0x4692ED0
		public static extern void enableSDKInitEvent(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4692ED4 Offset: 0x4692ED4 VA: 0x4692ED4
		public static extern void enableFpsHistogram(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4692ED8 Offset: 0x4692ED8 VA: 0x4692ED8
		public static extern void enableMemoryHistogram(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4692EDC Offset: 0x4692EDC VA: 0x4692EDC
		public static extern void enableHealthHardwareInfo(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4692EE0 Offset: 0x4692EE0 VA: 0x4692EE0
		private static void initialize(string gamekey, string gamesecret) { throw new System.NotImplementedException(); }

		// RVA: 0x4693008 Offset: 0x4693008 VA: 0x4693008
		public static void SetAvailableCustomDimensions01(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x4693030 Offset: 0x4693030 VA: 0x4693030
		public static void SetAvailableCustomDimensions02(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x4693058 Offset: 0x4693058 VA: 0x4693058
		public static void SetAvailableCustomDimensions03(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x4693080 Offset: 0x4693080 VA: 0x4693080
		public static void SetAvailableResourceCurrencies(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x46930A8 Offset: 0x46930A8 VA: 0x46930A8
		public static void SetAvailableResourceItemTypes(string list) { throw new System.NotImplementedException(); }

		// RVA: 0x468CC24 Offset: 0x468CC24 VA: 0x468CC24
		public static void SetUnitySdkVersion(string unitySdkVersion) { throw new System.NotImplementedException(); }

		// RVA: 0x468CEF8 Offset: 0x468CEF8 VA: 0x468CEF8
		public static void SetUnityEngineVersion(string unityEngineVersion) { throw new System.NotImplementedException(); }

		// RVA: 0x468CF24 Offset: 0x468CF24 VA: 0x468CF24
		public static void SetBuild(string build) { throw new System.NotImplementedException(); }

		// RVA: 0x46902A0 Offset: 0x46902A0 VA: 0x46902A0
		public static void SetCustomUserId(string userId) { throw new System.NotImplementedException(); }

		// RVA: 0x4690484 Offset: 0x4690484 VA: 0x4690484
		public static void SetEnabledManualSessionHandling(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x469048C Offset: 0x469048C VA: 0x469048C
		public static void SetEnabledEventSubmission(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4690494 Offset: 0x4690494 VA: 0x4690494
		public static void SetEnabledEventSubmission(bool enabled, bool doCache) { throw new System.NotImplementedException(); }

		// RVA: 0x468CF20 Offset: 0x468CF20 VA: 0x468CF20
		public static void SetAutoDetectAppVersion(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x469049C Offset: 0x469049C VA: 0x469049C
		public static void StartSession() { throw new System.NotImplementedException(); }

		// RVA: 0x4690584 Offset: 0x4690584 VA: 0x4690584
		public static void EndSession() { throw new System.NotImplementedException(); }

		// RVA: 0x468D79C Offset: 0x468D79C VA: 0x468D79C
		public static void Initialize(string gamekey, string gamesecret) { throw new System.NotImplementedException(); }

		// RVA: 0x4693128 Offset: 0x4693128 VA: 0x4693128
		public static void SetCustomDimension01(string customDimension) { throw new System.NotImplementedException(); }

		// RVA: 0x4693150 Offset: 0x4693150 VA: 0x4693150
		public static void SetCustomDimension02(string customDimension) { throw new System.NotImplementedException(); }

		// RVA: 0x4693178 Offset: 0x4693178 VA: 0x4693178
		public static void SetCustomDimension03(string customDimension) { throw new System.NotImplementedException(); }

		// RVA: 0x46931A0 Offset: 0x46931A0 VA: 0x46931A0
		public static void SetGlobalCustomEventFields(IDictionary<string, object> customFields) { throw new System.NotImplementedException(); }

		// RVA: 0x46934E0 Offset: 0x46934E0 VA: 0x46934E0
		public static void AddBusinessEvent(string currency, int amount, string itemType, string itemId, string cartType, string receipt, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4693554 Offset: 0x4693554 VA: 0x4693554
		public static void AddBusinessEventAndAutoFetchReceipt(string currency, int amount, string itemType, string itemId, string cartType, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4693628 Offset: 0x4693628 VA: 0x4693628
		public static void AddResourceEvent(GAResourceFlowType flowType, string currency, float amount, string itemType, string itemId, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x46936E8 Offset: 0x46936E8 VA: 0x46936E8
		public static void AddProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02, string progression03, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4693798 Offset: 0x4693798 VA: 0x4693798
		public static void AddProgressionEventWithScore(GAProgressionStatus progressionStatus, string progression01, string progression02, string progression03, int score, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4693858 Offset: 0x4693858 VA: 0x4693858
		public static void AddDesignEvent(string eventID, float eventValue, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x46938D0 Offset: 0x46938D0 VA: 0x46938D0
		public static void AddDesignEvent(string eventID, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4693938 Offset: 0x4693938 VA: 0x4693938
		public static void AddErrorEvent(GAErrorSeverity severity, string message, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x46939A8 Offset: 0x46939A8 VA: 0x46939A8
		public static void AddAdEventWithDuration(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement, long duration, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4693A54 Offset: 0x4693A54 VA: 0x4693A54
		public static void AddAdEventWithReason(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement, GAAdError noAdReason, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4693B00 Offset: 0x4693B00 VA: 0x4693B00
		public static void AddAdEvent(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement, IDictionary<string, object> fields, bool mergeFields) { throw new System.NotImplementedException(); }

		// RVA: 0x4693B9C Offset: 0x4693B9C VA: 0x4693B9C
		public static void SetInfoLog(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4693BA0 Offset: 0x4693BA0 VA: 0x4693BA0
		public static void SetVerboseLog(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4690ADC Offset: 0x4690ADC VA: 0x4690ADC
		public static string GetRemoteConfigsValueAsString(string key, string defaultValue) { throw new System.NotImplementedException(); }

		// RVA: 0x4690B64 Offset: 0x4690B64 VA: 0x4690B64
		public static bool IsRemoteConfigsReady() { throw new System.NotImplementedException(); }

		// RVA: 0x4690BB4 Offset: 0x4690BB4 VA: 0x4690BB4
		public static string GetRemoteConfigsContentAsString() { throw new System.NotImplementedException(); }

		// RVA: 0x4690C1C Offset: 0x4690C1C VA: 0x4690C1C
		public static string GetRemoteConfigsContentAsJSON() { throw new System.NotImplementedException(); }

		// RVA: 0x4690C84 Offset: 0x4690C84 VA: 0x4690C84
		public static string GetABTestingId() { throw new System.NotImplementedException(); }

		// RVA: 0x4690CEC Offset: 0x4690CEC VA: 0x4690CEC
		public static string GetABTestingVariantId() { throw new System.NotImplementedException(); }

		// RVA: 0x469045C Offset: 0x469045C VA: 0x469045C
		public static void SetExternalUserId(string userId) { throw new System.NotImplementedException(); }

		// RVA: 0x4690400 Offset: 0x4690400 VA: 0x4690400
		public static string GetExternalUserId() { throw new System.NotImplementedException(); }

		// RVA: 0x46931CC Offset: 0x46931CC VA: 0x46931CC
		private static string DictionaryToJsonString(IDictionary<string, object> dict) { throw new System.NotImplementedException(); }

		// RVA: 0x4690D48 Offset: 0x4690D48 VA: 0x4690D48
		public static void StartTimer(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4690D98 Offset: 0x4690D98 VA: 0x4690D98
		public static void PauseTimer(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4690DE8 Offset: 0x4690DE8 VA: 0x4690DE8
		public static void ResumeTimer(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4690E44 Offset: 0x4690E44 VA: 0x4690E44
		public static long StopTimer(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4693BA8 Offset: 0x4693BA8 VA: 0x4693BA8
		public static void EnableSDKInitEvent(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4693BAC Offset: 0x4693BAC VA: 0x4693BAC
		public static void EnableFpsHistogram(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4693BB0 Offset: 0x4693BB0 VA: 0x4693BB0
		public static void EnableMemoryHistogram(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4693BB4 Offset: 0x4693BB4 VA: 0x4693BB4
		public static void EnableHealthHardwareInfo(bool flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4693BB8 Offset: 0x4693BB8 VA: 0x4693BB8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
