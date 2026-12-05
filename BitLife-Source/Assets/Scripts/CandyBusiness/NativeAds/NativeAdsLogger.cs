namespace CandyBusiness.NativeAds
{
	public static class NativeAdsLogger // TypeDefIndex: 9287
	{
		// Properties
		public static bool IsEnabled { get; }

		// Methods

		// RVA: 0x4AD882C Offset: 0x4AD882C VA: 0x4AD882C
		public static bool get_IsEnabled() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD14C8 Offset: 0x4AD14C8 VA: 0x4AD14C8
		public static void ReportException(Exception e, Dictionary<string, string> extraParams) { throw new System.NotImplementedException(); }


		[Conditional("CW_DEBUG")]
		// RVA: 0x4ADABFC Offset: 0x4ADABFC VA: 0x4ADABFC
		public static void Log(string message) { throw new System.NotImplementedException(); }


		[Conditional("CW_DEBUG")]
		// RVA: 0x4ADAC00 Offset: 0x4ADAC00 VA: 0x4ADAC00
		public static void LogLifecycle(string stage, string details, bool force = False) { throw new System.NotImplementedException(); }

		[Conditional("CW_DEBUG")]
		// RVA: 0x4ADAC04 Offset: 0x4ADAC04 VA: 0x4ADAC04
		public static void LogChatMessage(string message, string color = "yellow", bool force = False) { throw new System.NotImplementedException(); }
	}

}
