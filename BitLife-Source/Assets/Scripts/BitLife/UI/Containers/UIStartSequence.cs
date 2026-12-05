namespace BitLife.UI.Containers
{
	public class UIStartSequence : MonoBehaviour // TypeDefIndex: 7296
	{
		// Fields
		public static Action OnFinishStartSequence; // 0x0
		public static UIStartSequence Inst; // 0x8
		private const float START_FADE_OUT_DELAY = 2.1;
		private const float FADE_OUT_TIME_ELOTED = 0.3;
		private const float SPERM_ANIM_DURATION = 1.1;
		private const float PAUSE_DURATION = 0.1;
		private const float NOTICE_DURATION = 2;
		private const float FADE_DURATION = 0.3;
		[SerializeField]
		private CanvasGroup startSequenceCanvasGroup; // 0x20
		[SerializeField]
		private FadeCandyImage colorBackground; // 0x28
		[SerializeField]
		private FadeCandyImage startImage; // 0x30
		[SerializeField]
		private RectTransform giantSpermRect; // 0x38
		[SerializeField]
		private AnimationImageSequence animControler; // 0x40
		[SerializeField]
		private FadeCandyText noticeText; // 0x48
		[SerializeField]
		private FadeCandyImage redBackground; // 0x50
		private bool hasStarted; // 0x58
		private bool shouldPlayVideo; // 0x59
		private Coroutine swim; // 0x60
		private bool _waitingStart; // 0x68

		// Methods

		// RVA: 0x4881C58 Offset: 0x4881C58 VA: 0x4881C58
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4881CB0 Offset: 0x4881CB0 VA: 0x4881CB0
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4881CB8 Offset: 0x4881CB8 VA: 0x4881CB8
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x4881F40 Offset: 0x4881F40 VA: 0x4881F40
		private IEnumerator CheckForDeepLinkReward() { throw new System.NotImplementedException(); }


		// RVA: 0x4881E48 Offset: 0x4881E48 VA: 0x4881E48
		private IEnumerator Welcome() { throw new System.NotImplementedException(); }


		// RVA: 0x4882004 Offset: 0x4882004 VA: 0x4882004
		private void FixedUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x4881EA4 Offset: 0x4881EA4 VA: 0x4881EA4
		private IEnumerator AnimateGiantSperm() { throw new System.NotImplementedException(); }


		// RVA: 0x48820DC Offset: 0x48820DC VA: 0x48820DC
		private IEnumerator FinishUp() { throw new System.NotImplementedException(); }


		// RVA: 0x48821A0 Offset: 0x48821A0 VA: 0x48821A0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
