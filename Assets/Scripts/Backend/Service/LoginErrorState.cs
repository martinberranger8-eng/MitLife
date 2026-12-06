namespace Backend.Service
{
	public enum LoginErrorState // TypeDefIndex: 9630
	{
		// Fields
		public int value__; // 0x0
		public const LoginErrorState RemoteData = 0;
		public const LoginErrorState NoLocalData = 1;
		public const LoginErrorState ErrorOnAutoReconnect = 2;
		public const LoginErrorState DataInconsistency = 3;
		public const LoginErrorState NewDataAvailable = 4;
	}

}
