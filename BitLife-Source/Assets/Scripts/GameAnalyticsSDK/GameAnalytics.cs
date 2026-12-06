namespace GameAnalyticsSDK
{
	[RequireComponent(typeof(GA_SpecialEvents))]
	[ExecuteInEditMode]
	public class GameAnalytics : MonoBehaviour // TypeDefIndex: 6840
	{
		// Fields
		private static Settings _settings; // 0x0
		private static GameAnalytics _instance; // 0x8
		private static bool _hasInitializeBeenCalled; // 0x10
		[CompilerGenerated]
		private static EventHandler<bool> onInitialize; // 0x18
		[CompilerGenerated]
		private static Action OnRemoteConfigsUpdatedEvent; // 0x20

		// Properties
		public static Settings SettingsGA { get; set; }
		public static bool Initialized { get; }

		// Methods

		// RVA: 0x468A71C Offset: 0x468A71C VA: 0x468A71C
		public static Settings get_SettingsGA() { throw new System.NotImplementedException(); }


		// RVA: 0x468A9F4 Offset: 0x468A9F4 VA: 0x468A9F4
		private static void set_SettingsGA(Settings value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x468AA4C Offset: 0x468AA4C VA: 0x468AA4C
		public static void add_onInitialize(EventHandler<bool> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x468AB20 Offset: 0x468AB20 VA: 0x468AB20
		public static void remove_onInitialize(EventHandler<bool> value) { throw new System.NotImplementedException(); }


		// RVA: 0x468ABF4 Offset: 0x468ABF4 VA: 0x468ABF4
		public static bool get_Initialized() { throw new System.NotImplementedException(); }


		// RVA: 0x468AC40 Offset: 0x468AC40 VA: 0x468AC40
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x468ACFC Offset: 0x468ACFC VA: 0x468ACFC
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x468ADB8 Offset: 0x468ADB8 VA: 0x468ADB8
		public void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x468AF94 Offset: 0x468AF94 VA: 0x468AF94
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x468B0A0 Offset: 0x468B0A0 VA: 0x468B0A0
		private void OnApplicationQuit() { throw new System.NotImplementedException(); }


		// RVA: 0x468A7E8 Offset: 0x468A7E8 VA: 0x468A7E8
		private static void InitAPI() { throw new System.NotImplementedException(); }


		// RVA: 0x468B2B8 Offset: 0x468B2B8 VA: 0x468B2B8
		private static void InternalInitialize() { throw new System.NotImplementedException(); }


		// RVA: 0x468D2D8 Offset: 0x468D2D8 VA: 0x468D2D8
		public static void Initialize() { throw new System.NotImplementedException(); }


		// RVA: 0x468D7A0 Offset: 0x468D7A0 VA: 0x468D7A0
		public static void NewBusinessEvent(string currency, int amount, string itemType, string itemId, string cartType) { throw new System.NotImplementedException(); }


		// RVA: 0x468D920 Offset: 0x468D920 VA: 0x468D920
		public static void NewBusinessEvent(string currency, int amount, string itemType, string itemId, string cartType, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468DA40 Offset: 0x468DA40 VA: 0x468DA40
		public static void NewBusinessEventIOS(string currency, int amount, string itemType, string itemId, string cartType, string receipt) { throw new System.NotImplementedException(); }


		// RVA: 0x468DBE8 Offset: 0x468DBE8 VA: 0x468DBE8
		public static void NewBusinessEventIOS(string currency, int amount, string itemType, string itemId, string cartType, string receipt, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468DCFC Offset: 0x468DCFC VA: 0x468DCFC
		public static void NewBusinessEventIOSAutoFetchReceipt(string currency, int amount, string itemType, string itemId, string cartType) { throw new System.NotImplementedException(); }


		// RVA: 0x468DDF0 Offset: 0x468DDF0 VA: 0x468DDF0
		public static void NewBusinessEventIOSAutoFetchReceipt(string currency, int amount, string itemType, string itemId, string cartType, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468DEF8 Offset: 0x468DEF8 VA: 0x468DEF8
		public static void NewDesignEvent(string eventName) { throw new System.NotImplementedException(); }


		// RVA: 0x468DFE0 Offset: 0x468DFE0 VA: 0x468DFE0
		public static void NewDesignEvent(string eventName, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468E0B4 Offset: 0x468E0B4 VA: 0x468E0B4
		public static void NewDesignEvent(string eventName, float eventValue) { throw new System.NotImplementedException(); }


		// RVA: 0x468E264 Offset: 0x468E264 VA: 0x468E264
		public static void NewDesignEvent(string eventName, float eventValue, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468E390 Offset: 0x468E390 VA: 0x468E390
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01) { throw new System.NotImplementedException(); }


		// RVA: 0x468E490 Offset: 0x468E490 VA: 0x468E490
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468E574 Offset: 0x468E574 VA: 0x468E574
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02) { throw new System.NotImplementedException(); }


		// RVA: 0x468E668 Offset: 0x468E668 VA: 0x468E668
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468E75C Offset: 0x468E75C VA: 0x468E75C
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02, string progression03) { throw new System.NotImplementedException(); }


		// RVA: 0x468E850 Offset: 0x468E850 VA: 0x468E850
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02, string progression03, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468E948 Offset: 0x468E948 VA: 0x468E948
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, int score) { throw new System.NotImplementedException(); }


		// RVA: 0x468EB18 Offset: 0x468EB18 VA: 0x468EB18
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, int score, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468EC54 Offset: 0x468EC54 VA: 0x468EC54
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02, int score) { throw new System.NotImplementedException(); }


		// RVA: 0x468EE2C Offset: 0x468EE2C VA: 0x468EE2C
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02, int score, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468EF6C Offset: 0x468EF6C VA: 0x468EF6C
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02, string progression03, int score) { throw new System.NotImplementedException(); }


		// RVA: 0x468F160 Offset: 0x468F160 VA: 0x468F160
		public static void NewProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02, string progression03, int score, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468F2B0 Offset: 0x468F2B0 VA: 0x468F2B0
		public static void NewResourceEvent(GAResourceFlowType flowType, string currency, float amount, string itemType, string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x468F4BC Offset: 0x468F4BC VA: 0x468F4BC
		public static void NewResourceEvent(GAResourceFlowType flowType, string currency, float amount, string itemType, string itemId, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468F61C Offset: 0x468F61C VA: 0x468F61C
		public static void NewErrorEvent(GAErrorSeverity severity, string message) { throw new System.NotImplementedException(); }


		// RVA: 0x468F798 Offset: 0x468F798 VA: 0x468F798
		public static void NewErrorEvent(GAErrorSeverity severity, string message, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468F8A0 Offset: 0x468F8A0 VA: 0x468F8A0
		public static void NewAdEvent(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement, long duration) { throw new System.NotImplementedException(); }


		// RVA: 0x468FA84 Offset: 0x468FA84 VA: 0x468FA84
		public static void NewAdEvent(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement, long duration, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468FBD0 Offset: 0x468FBD0 VA: 0x468FBD0
		public static void NewAdEvent(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement, GAAdError noAdReason) { throw new System.NotImplementedException(); }


		// RVA: 0x468FDB4 Offset: 0x468FDB4 VA: 0x468FDB4
		public static void NewAdEvent(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement, GAAdError noAdReason, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x468FF00 Offset: 0x468FF00 VA: 0x468FF00
		public static void NewAdEvent(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement) { throw new System.NotImplementedException(); }


		// RVA: 0x46900C0 Offset: 0x46900C0 VA: 0x46900C0
		public static void NewAdEvent(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement, IDictionary<string, object> customFields, bool mergeFields = False) { throw new System.NotImplementedException(); }

		// RVA: 0x46901F8 Offset: 0x46901F8 VA: 0x46901F8
		public static void SetCustomId(string userId) { throw new System.NotImplementedException(); }


		// RVA: 0x46902C8 Offset: 0x46902C8 VA: 0x46902C8
		public static string GetUserId() { throw new System.NotImplementedException(); }


		// RVA: 0x46903CC Offset: 0x46903CC VA: 0x46903CC
		public static string GetExternalUserId() { throw new System.NotImplementedException(); }


		// RVA: 0x4690434 Offset: 0x4690434 VA: 0x4690434
		public static void SetExternalUserId(string externalUserId) { throw new System.NotImplementedException(); }


		// RVA: 0x468D2C4 Offset: 0x468D2C4 VA: 0x468D2C4
		public static void SetEnabledManualSessionHandling(bool enabled) { throw new System.NotImplementedException(); }


		// RVA: 0x4690488 Offset: 0x4690488 VA: 0x4690488
		public static void SetEnabledEventSubmission(bool enabled) { throw new System.NotImplementedException(); }


		// RVA: 0x4690490 Offset: 0x4690490 VA: 0x4690490
		public static void SetEnabledEventSubmission(bool enabled, bool doCache) { throw new System.NotImplementedException(); }


		// RVA: 0x4690498 Offset: 0x4690498 VA: 0x4690498
		public static void StartSession() { throw new System.NotImplementedException(); }


		// RVA: 0x4690580 Offset: 0x4690580 VA: 0x4690580
		public static void EndSession() { throw new System.NotImplementedException(); }


		// RVA: 0x4690668 Offset: 0x4690668 VA: 0x4690668
		public static void SetCustomDimension01(string customDimension) { throw new System.NotImplementedException(); }


		// RVA: 0x46906B8 Offset: 0x46906B8 VA: 0x46906B8
		public static void SetCustomDimension02(string customDimension) { throw new System.NotImplementedException(); }


		// RVA: 0x4690708 Offset: 0x4690708 VA: 0x4690708
		public static void SetCustomDimension03(string customDimension) { throw new System.NotImplementedException(); }


		// RVA: 0x4690758 Offset: 0x4690758 VA: 0x4690758
		public static void SetGlobalCustomEventFields(IDictionary<string, object> customFields) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46907B0 Offset: 0x46907B0 VA: 0x46907B0
		public static void add_OnRemoteConfigsUpdatedEvent(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4690874 Offset: 0x4690874 VA: 0x4690874
		public static void remove_OnRemoteConfigsUpdatedEvent(Action value) { throw new System.NotImplementedException(); }


		// RVA: 0x4690938 Offset: 0x4690938 VA: 0x4690938
		public void OnRemoteConfigsUpdated() { throw new System.NotImplementedException(); }


		// RVA: 0x46909A0 Offset: 0x46909A0 VA: 0x46909A0
		public static void RemoteConfigsUpdated() { throw new System.NotImplementedException(); }


		// RVA: 0x4690A08 Offset: 0x4690A08 VA: 0x4690A08
		public static string GetRemoteConfigsValueAsString(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x4690A70 Offset: 0x4690A70 VA: 0x4690A70
		public static string GetRemoteConfigsValueAsString(string key, string defaultValue) { throw new System.NotImplementedException(); }


		// RVA: 0x4690B48 Offset: 0x4690B48 VA: 0x4690B48
		public static bool IsRemoteConfigsReady() { throw new System.NotImplementedException(); }


		// RVA: 0x4690B80 Offset: 0x4690B80 VA: 0x4690B80
		public static string GetRemoteConfigsContentAsString() { throw new System.NotImplementedException(); }


		// RVA: 0x4690BE8 Offset: 0x4690BE8 VA: 0x4690BE8
		public static string GetRemoteConfigsContentAsJSON() { throw new System.NotImplementedException(); }


		// RVA: 0x4690C50 Offset: 0x4690C50 VA: 0x4690C50
		public static string GetABTestingId() { throw new System.NotImplementedException(); }


		// RVA: 0x4690CB8 Offset: 0x4690CB8 VA: 0x4690CB8
		public static string GetABTestingVariantId() { throw new System.NotImplementedException(); }


		// RVA: 0x4690D20 Offset: 0x4690D20 VA: 0x4690D20
		public static void StartTimer(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x4690D70 Offset: 0x4690D70 VA: 0x4690D70
		public static void PauseTimer(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x4690DC0 Offset: 0x4690DC0 VA: 0x4690DC0
		public static void ResumeTimer(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x4690E10 Offset: 0x4690E10 VA: 0x4690E10
		public static long StopTimer(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x468D2C8 Offset: 0x468D2C8 VA: 0x468D2C8
		public static void EnableSDKInitEvent(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x468D2CC Offset: 0x468D2CC VA: 0x468D2CC
		public static void EnableFpsHistogram(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x468D2D0 Offset: 0x468D2D0 VA: 0x468D2D0
		public static void EnableMemoryHistogram(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x468D2D4 Offset: 0x468D2D4 VA: 0x468D2D4
		public static void EnableHealthHardwareInfo(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x4690E88 Offset: 0x4690E88 VA: 0x4690E88
		public static void RequestTrackingAuthorization(IGameAnalyticsATTListener listener) { throw new System.NotImplementedException(); }


		// RVA: 0x4691220 Offset: 0x4691220 VA: 0x4691220
		public static void EnableAdvertisingIdTracking(bool flag) { throw new System.NotImplementedException(); }


		// RVA: 0x468CC4C Offset: 0x468CC4C VA: 0x468CC4C
		private static string GetUnityVersion() { throw new System.NotImplementedException(); }


		// RVA: 0x468C6C0 Offset: 0x468C6C0 VA: 0x468C6C0
		private static int GetPlatformIndex() { throw new System.NotImplementedException(); }


		// RVA: 0x4691224 Offset: 0x4691224 VA: 0x4691224
		public static void SetBuildAllPlatforms(string build) { throw new System.NotImplementedException(); }


		// RVA: 0x469141C Offset: 0x469141C VA: 0x469141C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
