namespace Tracking
{
	public abstract class GameTelemetry // TypeDefIndex: 9091
	{
		// Fields
		private static int _coolDown; // 0x0
		private static Dictionary<BitLifeEvents, Type> _events; // 0x8
		private static bool _initialized; // 0x10
		private static readonly GameTelemetryPreReadyEventDrain _preReadyEventDrain; // 0x18
		private static Dictionary<BitLifeUIClicks, DateTime> LastSentBitLifeUIClick; // 0x20
		private static TimeSpan BitLifeUIClickCooldown; // 0x28
		private static Dictionary<BitLifeEvents, GameTelemetryCoolDownTimer> ConditionalEvents; // 0x30
		private static Dictionary<string, DateTime> LastSentBitLifeUIView; // 0x38
		private static readonly TimeSpan BitLifeUIViewCooldown; // 0x40
		private static List<string> OtherWhiteListedBitLifeUIView; // 0x48

		// Properties
		public static bool IsReady { get; }

		// Methods

		// RVA: 0x4AB0654 Offset: 0x4AB0654 VA: 0x4AB0654
		public static bool get_IsReady() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(0)]
		// RVA: 0x4AB06D0 Offset: 0x4AB06D0 VA: 0x4AB06D0
		public static void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x4AB1E4C Offset: 0x4AB1E4C VA: 0x4AB1E4C
		private static void InitializeSession() { throw new System.NotImplementedException(); }


		// RVA: 0x4AB20FC Offset: 0x4AB20FC VA: 0x4AB20FC
		private static IEnumerator InitializeSystem() { throw new System.NotImplementedException(); }


		// RVA: 0x4AB20A0 Offset: 0x4AB20A0 VA: 0x4AB20A0
		private static IEnumerator HeartBeat() { throw new System.NotImplementedException(); }


		// RVA: 0x4AB21B0 Offset: 0x4AB21B0 VA: 0x4AB21B0
		public static bool SendEvent(BitLifeUIClicks clickType, string subCategory = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4AB24D0 Offset: 0x4AB24D0 VA: 0x4AB24D0
		public static void SendEvent(IGameTelemetryEvent telemetryEvent) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB2744 Offset: 0x4AB2744 VA: 0x4AB2744
		private static IEnumerator WaitOneSecond() { throw new System.NotImplementedException(); }


		// RVA: 0x4AB27CC Offset: 0x4AB27CC VA: 0x4AB27CC
		private static void DispatchEvent(IGameTelemetryEvent telemetryEvent) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB2FA0 Offset: 0x4AB2FA0 VA: 0x4AB2FA0
		private static void SendBitLifeEvent(BitLifeEvents bitLifeEvent, bool logBusinessManagerEvent = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4AB2DC0 Offset: 0x4AB2DC0 VA: 0x4AB2DC0
		private static void SendBitLifeEvent(BitLifeEvents bitLifeEvent, IGameTelemetryEvent telemetryEvent, bool logBusinessManagerEvent = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4AB3CCC Offset: 0x4AB3CCC VA: 0x4AB3CCC
		public static void TriggerUniqueEvent(IGameTelemetryEvent bitLifeEvent) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB3EE8 Offset: 0x4AB3EE8 VA: 0x4AB3EE8
		public static void TrackAgeEvents(int age) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB4114 Offset: 0x4AB4114 VA: 0x4AB4114
		public static void SendEventAfterCoolDown(int minutes, IGameTelemetryEvent bitLifeEvents) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB41E8 Offset: 0x4AB41E8 VA: 0x4AB41E8
		public static void SendIAPPurchaseTelemetry(string productID) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB4414 Offset: 0x4AB4414 VA: 0x4AB4414
		public static bool TrySendBitLifeUIView(BitLifeUIViews view) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB47C4 Offset: 0x4AB47C4 VA: 0x4AB47C4
		public static bool TrySendBitLifeUIViewWebShop(bool direct) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB48EC Offset: 0x4AB48EC VA: 0x4AB48EC
		public static bool TrySendBitLifeUIView(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB44D0 Offset: 0x4AB44D0 VA: 0x4AB44D0
		private static bool TrySendBitLifeUIView(string screenName) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB4BB0 Offset: 0x4AB4BB0 VA: 0x4AB4BB0
		private static void InitOtherUIViewEventNames() { throw new System.NotImplementedException(); }


		// RVA: 0x4AB4E38 Offset: 0x4AB4E38 VA: 0x4AB4E38
		protected void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4AB4E40 Offset: 0x4AB4E40 VA: 0x4AB4E40
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
