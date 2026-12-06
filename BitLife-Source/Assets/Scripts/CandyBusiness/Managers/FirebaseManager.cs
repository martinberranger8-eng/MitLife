namespace CandyBusiness.Managers
{
	public static class FirebaseManager // TypeDefIndex: 9290
	{
		// Fields
		[CompilerGenerated]
		private static FirebaseApp <FirebaseApplication>k__BackingField; // 0x0
		[CompilerGenerated]
		private static bool <FirebaseIsReady>k__BackingField; // 0x8
		private static bool _loading; // 0x9

		// Properties
		public static FirebaseApp FirebaseApplication { get; set; }
		public static bool FirebaseIsReady { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4ADB3E4 Offset: 0x4ADB3E4 VA: 0x4ADB3E4
		public static FirebaseApp get_FirebaseApplication() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4ADB430 Offset: 0x4ADB430 VA: 0x4ADB430
		private static void set_FirebaseApplication(FirebaseApp value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4ADB488 Offset: 0x4ADB488 VA: 0x4ADB488
		public static bool get_FirebaseIsReady() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4ADB4D4 Offset: 0x4ADB4D4 VA: 0x4ADB4D4
		private static void set_FirebaseIsReady(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADB52C Offset: 0x4ADB52C VA: 0x4ADB52C
		public static void StartFirebase() { throw new System.NotImplementedException(); }


		// RVA: 0x4ADB884 Offset: 0x4ADB884 VA: 0x4ADB884
		private static void CompleteInitialization(Task<DependencyStatus> task, Func<FirebaseApp> createApp) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADB778 Offset: 0x4ADB778 VA: 0x4ADB778
		private static void InitializationFailed(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADBBF4 Offset: 0x4ADBBF4 VA: 0x4ADBBF4
		private static void OnRegistrationReceived(object sender, RegistrationReceivedEventArgs token) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADBBF8 Offset: 0x4ADBBF8 VA: 0x4ADBBF8
		public static void LogEvent(string eventName, APP_PLATFORM _platform, bool _devMode, Dictionary<string, string> eventParameters) { throw new System.NotImplementedException(); }

	}

}
