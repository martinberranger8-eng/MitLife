namespace Backend.Service
{
	public enum ResultCode // TypeDefIndex: 9635
	{
		// Fields
		public int value__; // 0x0
		public const ResultCode None = 0;
		public const ResultCode ErrorData = 1;
		public const ResultCode ErrorLife = 2;
		public const ResultCode ErrorUserId = 3;
		public const ResultCode Update = 4;
		public const ResultCode FinishDownload = 5;
		public const ResultCode ZipSuccess = 6;
		public const ResultCode ZipFailed = 7;
		public const ResultCode NoDataForFirstTimeDownload = 8;
	}

}
