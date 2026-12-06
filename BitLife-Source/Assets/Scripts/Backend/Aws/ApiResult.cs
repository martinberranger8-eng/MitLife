namespace Backend.Aws
{
	public sealed class ApiResult // TypeDefIndex: 9893
	{
		// Fields
		public const string NetworkError = "network_error";
		public const string RequestFailed = "request_failed";
		public const string Unauthorized = "unauthorized";
		public const string AccountChanged = "account_changed";
		public const string NotConfigured = "not_configured";
		public const string Timeout = "timeout";
		public const string Offline = "offline";
		public const string ClientException = "client_exception";
		[CompilerGenerated]
		private bool <Success>k__BackingField; // 0x10
		[CompilerGenerated]
		private long <StatusCode>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <Body>k__BackingField; // 0x20
		[CompilerGenerated]
		private string <ErrorCode>k__BackingField; // 0x28
		[CompilerGenerated]
		private string <Detail>k__BackingField; // 0x30

		// Properties
		public bool Success { get; set; }
		public long StatusCode { get; set; }
		public string Body { get; set; }
		public string ErrorCode { get; set; }
		public string Detail { get; set; }
		public bool IsPermanentFailure { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4BB0EAC Offset: 0x4BB0EAC VA: 0x4BB0EAC
		public bool get_Success() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4BB0EB4 Offset: 0x4BB0EB4 VA: 0x4BB0EB4
		private void set_Success(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4BB0EBC Offset: 0x4BB0EBC VA: 0x4BB0EBC
		public long get_StatusCode() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4BB0EC4 Offset: 0x4BB0EC4 VA: 0x4BB0EC4
		private void set_StatusCode(long value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4BB0ECC Offset: 0x4BB0ECC VA: 0x4BB0ECC
		public string get_Body() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4BB0ED4 Offset: 0x4BB0ED4 VA: 0x4BB0ED4
		private void set_Body(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4BB0EDC Offset: 0x4BB0EDC VA: 0x4BB0EDC
		public string get_ErrorCode() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4BB0EE4 Offset: 0x4BB0EE4 VA: 0x4BB0EE4
		private void set_ErrorCode(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4BB0EEC Offset: 0x4BB0EEC VA: 0x4BB0EEC
		public string get_Detail() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4BB0EF4 Offset: 0x4BB0EF4 VA: 0x4BB0EF4
		private void set_Detail(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4BB0EFC Offset: 0x4BB0EFC VA: 0x4BB0EFC
		public bool get_IsPermanentFailure() { throw new System.NotImplementedException(); }


		// RVA: 0x4B9B400 Offset: 0x4B9B400 VA: 0x4B9B400
		public static ApiResult Fail(string errorCode, string detail) { throw new System.NotImplementedException(); }


		// RVA: 0x4B9CBC0 Offset: 0x4B9CBC0 VA: 0x4B9CBC0
		public static ApiResult Create(bool success, long statusCode, string body, string fallbackErrorCode) { throw new System.NotImplementedException(); }


		// RVA: 0x4BB0F2C Offset: 0x4BB0F2C VA: 0x4BB0F2C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
