namespace Tracking
{
	public enum TrackingBackendFlow // TypeDefIndex: 9080
	{
		// Fields
		public int value__; // 0x0
		public const TrackingBackendFlow LoginStart = 0;
		public const TrackingBackendFlow LoginStartWithApple = 1;
		public const TrackingBackendFlow LoginStartWithGoogle = 2;
		public const TrackingBackendFlow LoginFailed = 3;
		public const TrackingBackendFlow LoginSuccess = 4;
		public const TrackingBackendFlow LoginExpired = 5;
		public const TrackingBackendFlow Logout = 6;
		public const TrackingBackendFlow LoginAtStart = 7;
		public const TrackingBackendFlow LoginProfile = 8;
		public const TrackingBackendFlow LoginRefreshDataWarning = 9;
		public const TrackingBackendFlow LoginDisconnectedWarning = 10;
		public const TrackingBackendFlow NewDataOverwrite = 11;
		public const TrackingBackendFlow NewDataIgnore = 12;
		public const TrackingBackendFlow LoginGuest = 13;
	}

}
