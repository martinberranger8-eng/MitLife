namespace GameAnalyticsSDK.Events
{
	public static class GA_Debug // TypeDefIndex: 6859
	{
		// Fields
		public static int MaxErrorCount; // 0x0
		private static int _errorCount; // 0x4
		private static bool _showLogOnGUI; // 0x8
		public static List<string> Messages; // 0x10

		// Methods

		// RVA: 0x4698018 Offset: 0x4698018 VA: 0x4698018
		public static void HandleLog(string logString, string stackTrace, LogType type) { throw new System.NotImplementedException(); }


		// RVA: 0x469852C Offset: 0x469852C VA: 0x469852C
		private static void SubmitError(string message, LogType type) { throw new System.NotImplementedException(); }


		// RVA: 0x46985B0 Offset: 0x46985B0 VA: 0x46985B0
		public static void EnabledLog() { throw new System.NotImplementedException(); }


		// RVA: 0x4698634 Offset: 0x4698634 VA: 0x4698634
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
