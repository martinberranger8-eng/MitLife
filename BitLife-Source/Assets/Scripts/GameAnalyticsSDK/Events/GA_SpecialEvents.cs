namespace GameAnalyticsSDK.Events
{
	public class GA_SpecialEvents : MonoBehaviour // TypeDefIndex: 6867
	{
		// Fields
		private static int _frameCountAvg; // 0x0
		private static float _lastUpdateAvg; // 0x4
		private int _frameCountCrit; // 0x20
		private float _lastUpdateCrit; // 0x24
		private static int _criticalFpsCount; // 0x8
		private static int _fpsWaitTimeMultiplier; // 0xC
		private static float _lastPauseStartTime; // 0x10
		private static float _pauseDurationAvg; // 0x14
		private static float _pauseDurationCrit; // 0x18

		// Methods

		// RVA: 0x4698D80 Offset: 0x4698D80 VA: 0x4698D80
		public void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x4698F0C Offset: 0x4698F0C VA: 0x4698F0C
		private void OnApplicationPause(bool pauseStatus) { throw new System.NotImplementedException(); }


		// RVA: 0x4698E44 Offset: 0x4698E44 VA: 0x4698E44
		private IEnumerator SubmitFPSRoutine() { throw new System.NotImplementedException(); }


		// RVA: 0x4698EA0 Offset: 0x4698EA0 VA: 0x4698EA0
		private IEnumerator CheckCriticalFPSRoutine() { throw new System.NotImplementedException(); }


		// RVA: 0x4699474 Offset: 0x4699474 VA: 0x4699474
		public void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x4699868 Offset: 0x4699868 VA: 0x4699868
		public static void SubmitFPS() { throw new System.NotImplementedException(); }


		// RVA: 0x4699DF0 Offset: 0x4699DF0 VA: 0x4699DF0
		public void CheckCriticalFPS() { throw new System.NotImplementedException(); }


		// RVA: 0x469A160 Offset: 0x469A160 VA: 0x469A160
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x469A168 Offset: 0x469A168 VA: 0x469A168
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
