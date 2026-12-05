namespace GameAnalyticsSDK.iOS
{
	public class GameAnalyticsATTClient // TypeDefIndex: 6869
	{
		// Fields
		[CompilerGenerated]
		private static readonly GameAnalyticsATTClient <Instance>k__BackingField; // 0x0
		private static IGameAnalyticsATTListener _attListener; // 0x8

		// Properties
		public static GameAnalyticsATTClient Instance { get; }

		// Methods

		// RVA: 0x469CDF4 Offset: 0x469CDF4 VA: 0x469CDF4
		private void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x469CDFC Offset: 0x469CDFC VA: 0x469CDFC
		public static GameAnalyticsATTClient get_Instance() { throw new System.NotImplementedException(); }


		[MonoPInvokeCallback(typeof(GameAnalyticsATTObjCBridge.GameAnalyticsATTListenerNotDetermined))]
		// RVA: 0x469C9F8 Offset: 0x469C9F8 VA: 0x469C9F8
		private static void GameAnalyticsATTListenerNotDetermined() { throw new System.NotImplementedException(); }


		[MonoPInvokeCallback(typeof(GameAnalyticsATTObjCBridge.GameAnalyticsATTListenerRestricted))]
		// RVA: 0x469CAF4 Offset: 0x469CAF4 VA: 0x469CAF4
		private static void GameAnalyticsATTListenerRestricted() { throw new System.NotImplementedException(); }


		[MonoPInvokeCallback(typeof(GameAnalyticsATTObjCBridge.GameAnalyticsATTListenerDenied))]
		// RVA: 0x469CBF4 Offset: 0x469CBF4 VA: 0x469CBF4
		private static void GameAnalyticsATTListenerDenied() { throw new System.NotImplementedException(); }


		[MonoPInvokeCallback(typeof(GameAnalyticsATTObjCBridge.GameAnalyticsATTListenerAuthorized))]
		// RVA: 0x469CCF4 Offset: 0x469CCF4 VA: 0x469CCF4
		private static void GameAnalyticsATTListenerAuthorized() { throw new System.NotImplementedException(); }


		// RVA: 0x4690F5C Offset: 0x4690F5C VA: 0x4690F5C
		public void RequestTrackingAuthorization(IGameAnalyticsATTListener listener) { throw new System.NotImplementedException(); }


		// RVA: 0x469D12C Offset: 0x469D12C VA: 0x469D12C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
