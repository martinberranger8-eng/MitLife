namespace Tracking
{
	public static class CrashReport // TypeDefIndex: 9077
	{
		// Fields
		private static readonly Queue<Action> AsyncLogs; // 0x0
		private static CrashReport.CoroutineRunner LogCoroutineHolder; // 0x8
		private const float TIME_BETWEEN_LOGS = 3;

		// Methods

		// RVA: 0x4A9456C Offset: 0x4A9456C VA: 0x4A9456C
		public static void FirebaseTracking(Exception e, Dictionary<string, string> extraParams, Func<bool> shouldSendFunc) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAF89C Offset: 0x4AAF89C VA: 0x4AAF89C
		private static void LogCrashException(Exception e, Dictionary<string, string> trackingParams) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAFB20 Offset: 0x4AAFB20 VA: 0x4AAFB20
		private static IEnumerator DequeueLogsAsync(float timeBetweenLogs) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAFC40 Offset: 0x4AAFC40 VA: 0x4AAFC40
		public static void FirebaseLog(string logMessage) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAFB94 Offset: 0x4AAFB94 VA: 0x4AAFB94
		private static void LogException(Exception ex) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAFE44 Offset: 0x4AAFE44 VA: 0x4AAFE44
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
