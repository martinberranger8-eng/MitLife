namespace BitLife.UI.Containers
{
	public class UIStartVideo : MonoBehaviour // TypeDefIndex: 7299
	{
		// Fields
		public static UIStartVideo Inst; // 0x0
		private const float FADE_DURATION = 1;
		[SerializeField]
		private CanvasGroup canvasGroup; // 0x20
		[SerializeField]
		private VideoPlayer videoPlayer; // 0x28
		[SerializeField]
		private CandyButton dismissButton; // 0x30
		[SerializeField]
		private CandyButton videoPlayerButton; // 0x38
		private Coroutine videoPlayback; // 0x40
		private float timeAllowedBeforeVideoClick; // 0x48
		private float timePassed; // 0x4C
		private bool videoClickIsAllowed; // 0x50

		// Methods

		// RVA: 0x4881F10 Offset: 0x4881F10 VA: 0x4881F10
		public bool ShouldPlayValidation() { throw new System.NotImplementedException(); }


		// RVA: 0x48847A8 Offset: 0x48847A8 VA: 0x48847A8
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4884898 Offset: 0x4884898 VA: 0x4884898
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x48848A0 Offset: 0x48848A0 VA: 0x48848A0
		public void Launch() { throw new System.NotImplementedException(); }


		// RVA: 0x4884A58 Offset: 0x4884A58 VA: 0x4884A58
		private IEnumerator Timer() { throw new System.NotImplementedException(); }


		// RVA: 0x4884AC4 Offset: 0x4884AC4 VA: 0x4884AC4
		private IEnumerator VideoSequence() { throw new System.NotImplementedException(); }


		// RVA: 0x4884B88 Offset: 0x4884B88 VA: 0x4884B88
		private void DismissButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x4884BF4 Offset: 0x4884BF4 VA: 0x4884BF4
		private void VideoClick() { throw new System.NotImplementedException(); }


		// RVA: 0x4881F18 Offset: 0x4881F18 VA: 0x4881F18
		public void TurnOff() { throw new System.NotImplementedException(); }


		// RVA: 0x4884234 Offset: 0x4884234 VA: 0x4884234
		public void FinishUp() { throw new System.NotImplementedException(); }


		// RVA: 0x4884C70 Offset: 0x4884C70 VA: 0x4884C70
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
