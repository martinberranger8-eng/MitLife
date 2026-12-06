namespace CandyBusiness
{
	public static class BusinessManager // TypeDefIndex: 9245
	{
		// Fields
		[CompilerGenerated]
		private static bool <SimulateOffline>k__BackingField; // 0x0

		// Properties
		public static bool SimulateOffline { get; set; }

		// Methods

		// RVA: 0x4AC8C28 Offset: 0x4AC8C28 VA: 0x4AC8C28
		public static void StartSDK(SDKInteraction _sdkInteraction, APP_PLATFORM platform, bool _devMode) { throw new System.NotImplementedException(); }

		// RVA: 0x4AC8D44 Offset: 0x4AC8D44 VA: 0x4AC8D44
		public static void StopSDKs() { throw new System.NotImplementedException(); }

		// RVA: 0x4AB3C00 Offset: 0x4AB3C00 VA: 0x4AB3C00
		public static void LogEvent(SDKInteraction _sdkInteraction, APP_PLATFORM _platform, string eventName, bool _devMode, Dictionary<string, string> eventParameters) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4AC8D48 Offset: 0x4AC8D48 VA: 0x4AC8D48
		public static bool get_SimulateOffline() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4AC8D94 Offset: 0x4AC8D94 VA: 0x4AC8D94
		public static void set_SimulateOffline(bool value) { throw new System.NotImplementedException(); }

		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4AC8DEC Offset: 0x4AC8DEC VA: 0x4AC8DEC
		private static void ResetSimulateOffline() { throw new System.NotImplementedException(); }

		// RVA: 0x4AC8E38 Offset: 0x4AC8E38 VA: 0x4AC8E38
		public static bool IsOnline() { throw new System.NotImplementedException(); }

		// RVA: 0x4AC8F04 Offset: 0x4AC8F04 VA: 0x4AC8F04
		public static LoginStatus IsSignedOn() { throw new System.NotImplementedException(); }

		// RVA: 0x4AC8F30 Offset: 0x4AC8F30 VA: 0x4AC8F30
		public static bool AreInAppPurchasesReady() { throw new System.NotImplementedException(); }

		// RVA: 0x4AC9064 Offset: 0x4AC9064 VA: 0x4AC9064
		public static void RunSemaphore(APP_PLATFORM _platform, string _appUrl, string _bundleID, string _appVersion, MonoBehaviour _obj) { throw new System.NotImplementedException(); }

		// RVA: 0x4AC907C Offset: 0x4AC907C VA: 0x4AC907C
		public static void SaveTextFile(string file, string filename) { throw new System.NotImplementedException(); }

		// RVA: 0x4AC9258 Offset: 0x4AC9258 VA: 0x4AC9258
		public static void LoadTextFile(string filename, out string fileContents) { throw new System.NotImplementedException(); }

		// RVA: 0x4AC9484 Offset: 0x4AC9484 VA: 0x4AC9484
		public static void SaveDictionary(Dictionary<string, object> theDictionary, string filename) { throw new System.NotImplementedException(); }

		// RVA: 0x4AC9D54 Offset: 0x4AC9D54 VA: 0x4AC9D54
		public static bool TrySaveDictionaryAtomic(Dictionary<string, object> dictionary, string filename) { throw new System.NotImplementedException(); }

		// RVA: 0x4AC9E30 Offset: 0x4AC9E30 VA: 0x4AC9E30
		internal static bool TrySaveDictionaryAtomicAtPath(Dictionary<string, object> dictionary, string finalPath, Action<string, string> commit) { throw new System.NotImplementedException(); }

		// RVA: 0x4ACA544 Offset: 0x4ACA544 VA: 0x4ACA544
		public static Dictionary<string, object> LoadDictionary(string filename) { throw new System.NotImplementedException(); }

		// RVA: 0x4ACADC8 Offset: 0x4ACADC8 VA: 0x4ACADC8
		public static void ToggleBannerVisibility(bool _isVisible) { throw new System.NotImplementedException(); }

		// RVA: 0x4ACAE30 Offset: 0x4ACAE30 VA: 0x4ACAE30
		public static void ShowRewardedAD(Scenario postPlayScenario, string postPlayLog, int origin, Action callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4ACAFB8 Offset: 0x4ACAFB8 VA: 0x4ACAFB8
		public static void ShowRewardedAD(Scenario postPlayScenario, string postPlayLog, string origin, Action callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4ACB140 Offset: 0x4ACB140 VA: 0x4ACB140
		public static void ShowInterstitial() { throw new System.NotImplementedException(); }

		// RVA: 0x4AC9B90 Offset: 0x4AC9B90 VA: 0x4AC9B90
		private static byte[] ObjectToByteArray(object obj) { throw new System.NotImplementedException(); }

		// RVA: 0x4ACABC4 Offset: 0x4ACABC4 VA: 0x4ACABC4
		private static object ByteArrayToObject(byte[] arrBytes) { throw new System.NotImplementedException(); }
	}

}
