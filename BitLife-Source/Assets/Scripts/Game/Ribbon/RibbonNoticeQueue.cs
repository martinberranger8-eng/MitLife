namespace Game.Ribbon
{
	public static class RibbonNoticeQueue // TypeDefIndex: 8831
	{
		// Fields
		private const string LogTag = "[RibbonNoticeQueue]";
		private const float HomeScreenSettleSeconds = 0.35;
		private static readonly Queue<RibbonNoticeQueue.Notice> _notices; // 0x0
		private static Coroutine _routine; // 0x8

		// Methods

		// RVA: 0x4A3EE60 Offset: 0x4A3EE60 VA: 0x4A3EE60
		public static void Enqueue(string label, Action<Action> show, Func<bool> isReady) { throw new System.NotImplementedException(); }


		// RVA: 0x4A3F6E4 Offset: 0x4A3F6E4 VA: 0x4A3F6E4
		public static void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x4A55AF8 Offset: 0x4A55AF8 VA: 0x4A55AF8
		private static void Pump() { throw new System.NotImplementedException(); }


		// RVA: 0x4A55C80 Offset: 0x4A55C80 VA: 0x4A55C80
		private static IEnumerator Drain() { throw new System.NotImplementedException(); }


		// RVA: 0x4A55D08 Offset: 0x4A55D08 VA: 0x4A55D08
		private static IEnumerator WaitForHomeScreen() { throw new System.NotImplementedException(); }


		// RVA: 0x4A55D90 Offset: 0x4A55D90 VA: 0x4A55D90
		private static bool CanPresent() { throw new System.NotImplementedException(); }


		// RVA: 0x4A560C8 Offset: 0x4A560C8 VA: 0x4A560C8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
