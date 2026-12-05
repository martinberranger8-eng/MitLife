namespace CandyBusiness.Managers
{
	public class OfflineAdManager : MonoBehaviour // TypeDefIndex: 9307
	{
		// Fields
		public static OfflineAdManager Inst; // 0x0
		[FormerlySerializedAs("m_background")]
		[SerializeField]
		private GameObject Background; // 0x20
		[FormerlySerializedAs("m_skipButtonObj")]
		[SerializeField]
		private GameObject SkipButtonObj; // 0x28
		[FormerlySerializedAs("m_progressMeterObj")]
		[SerializeField]
		private GameObject ProgressMeterObj; // 0x30
		[FormerlySerializedAs("m_offlineADPlayer")]
		[SerializeField]
		private VideoPlayer OfflineAdPlayer; // 0x38
		[FormerlySerializedAs("m_availableOfflineAds")]
		[SerializeField]
		private VideoClip[] AvailableOfflineAds; // 0x40
		[FormerlySerializedAs("m_progressBarFill")]
		[SerializeField]
		private Image ProgressBarFill; // 0x48
		[FormerlySerializedAs("m_skipButton")]
		[SerializeField]
		private Button SkipButton; // 0x50
		private bool IsPlayingAD; // 0x58
		private float ElapsedTime; // 0x5C
		private double AdDuration; // 0x60
		private float PercComplete; // 0x68
		private bool IsRewarded; // 0x6C
		public static Scenario NextScenario; // 0x8
		public static string LogString; // 0x10
		public static int Origin; // 0x18
		public static Action Callback; // 0x20

		// Methods

		// RVA: 0x4AE2908 Offset: 0x4AE2908 VA: 0x4AE2908
		public void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE2960 Offset: 0x4AE2960 VA: 0x4AE2960
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE2A20 Offset: 0x4AE2A20 VA: 0x4AE2A20
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE2ADC Offset: 0x4AE2ADC VA: 0x4AE2ADC
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE2CC8 Offset: 0x4AE2CC8 VA: 0x4AE2CC8
		public void ShowInterstitial() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE2E80 Offset: 0x4AE2E80 VA: 0x4AE2E80
		public void ShowRewarded(Scenario postPlayScenario, string postPlayLog, int origin, Action callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4AE2F78 Offset: 0x4AE2F78 VA: 0x4AE2F78
		public void ShowRewarded(Scenario postPlayScenario, string postPlayLog, Action callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4AE306C Offset: 0x4AE306C VA: 0x4AE306C
		private void DeactivateDisplay() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE317C Offset: 0x4AE317C VA: 0x4AE317C
		private void OnAdComplete() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE2C34 Offset: 0x4AE2C34 VA: 0x4AE2C34
		private void UpdateElapsedTime() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE32E8 Offset: 0x4AE32E8 VA: 0x4AE32E8
		private void OnAdSkipped() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE32EC Offset: 0x4AE32EC VA: 0x4AE32EC
		private IEnumerator SkipButtonWait() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE2E0C Offset: 0x4AE2E0C VA: 0x4AE2E0C
		private IEnumerator PlayLocalAD(int adType) { throw new System.NotImplementedException(); }


		// RVA: 0x4AE33B0 Offset: 0x4AE33B0 VA: 0x4AE33B0
		private void EndReached(VideoPlayer pVP) { throw new System.NotImplementedException(); }


		// RVA: 0x4AE3444 Offset: 0x4AE3444 VA: 0x4AE3444
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
