namespace CandyBusiness.Managers
{
	public class FlurryManager // TypeDefIndex: 9291
	{
		// Fields
		public static Flurry.EventRecordStatus LastEventLoggingStatus; // 0x0
		public static bool startedUp; // 0x4
		private static string FLURRY_API_KEY; // 0x8

		// Methods

		// RVA: 0x4ADC18C Offset: 0x4ADC18C VA: 0x4ADC18C
		public static void StartFlurry(APP_PLATFORM _platform, bool _devMode) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADC3F4 Offset: 0x4ADC3F4 VA: 0x4ADC3F4
		public static void StopFlurry() { throw new System.NotImplementedException(); }


		// RVA: 0x4ADC3F8 Offset: 0x4ADC3F8 VA: 0x4ADC3F8
		public static void LogEvent(string eventName, APP_PLATFORM _platform, bool _devMode, Dictionary<string, string> eventParameters) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADC4CC Offset: 0x4ADC4CC VA: 0x4ADC4CC
		public static void LogStandardEventAdClick() { throw new System.NotImplementedException(); }


		// RVA: 0x4ADC5A4 Offset: 0x4ADC5A4 VA: 0x4ADC5A4
		public static void LogStandardEventLevelStart() { throw new System.NotImplementedException(); }


		// RVA: 0x4ADC710 Offset: 0x4ADC710 VA: 0x4ADC710
		public static void LogStandardEventLevelUp() { throw new System.NotImplementedException(); }


		// RVA: 0x4ADC880 Offset: 0x4ADC880 VA: 0x4ADC880
		public static void LogStandardEventLevelCompleted() { throw new System.NotImplementedException(); }


		// RVA: 0x4ADC9EC Offset: 0x4ADC9EC VA: 0x4ADC9EC
		public static void LogStandardEventPurchaseEventForProduct(Product aProduct, Decimal adjustedPrice) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADC31C Offset: 0x4ADC31C VA: 0x4ADC31C
		public static void SetFlurryKey(APP_PLATFORM _platform, bool _devMode) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADCC60 Offset: 0x4ADCC60 VA: 0x4ADCC60
		private static void SetAndroidFlurryKey(bool _devMode) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADCBCC Offset: 0x4ADCBCC VA: 0x4ADCBCC
		private static void SetIOSFlurryKey(bool _devMode) { throw new System.NotImplementedException(); }


		// RVA: 0x4ADCCF4 Offset: 0x4ADCCF4 VA: 0x4ADCCF4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
