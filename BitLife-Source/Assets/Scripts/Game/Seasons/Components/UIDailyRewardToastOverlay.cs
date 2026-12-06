namespace Game.Seasons.Components
{
	public sealed class UIDailyRewardToastOverlay : MonoBehaviour // TypeDefIndex: 8669
	{
		// Fields
		private const string ResourcePath = "daily-reward/DailyRewardToastOverlay";
		[SerializeField]
		private CanvasGroup canvasGroup; // 0x20
		[SerializeField]
		private TextMeshProUGUI amountLabel; // 0x28
		[SerializeField]
		private CandyButton dismissButton; // 0x30
		[SerializeField]
		private Animator coinAnimator; // 0x38
		[SerializeField]
		private float coinDuration; // 0x40
		private static UIDailyRewardToastOverlay activeOverlay; // 0x0
		private Coroutine presentation; // 0x48
		private bool skipPresentation; // 0x50
		private bool accessiblePresentation; // 0x51
		private Action completed; // 0x58
		private Action coinFinished; // 0x60
		private float followingAnimationDuration; // 0x68

		// Methods

		// RVA: 0x4A19538 Offset: 0x4A19538 VA: 0x4A19538
		public static bool Show(int amount, Action onCompleted, Action onCoinFinished, float followingAnimationSeconds = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4A19D5C Offset: 0x4A19D5C VA: 0x4A19D5C
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4A19860 Offset: 0x4A19860 VA: 0x4A19860
		private void Present(int amount) { throw new System.NotImplementedException(); }


		// RVA: 0x4A19DE4 Offset: 0x4A19DE4 VA: 0x4A19DE4
		private IEnumerator PresentationRoutine() { throw new System.NotImplementedException(); }


		// RVA: 0x4A19E7C Offset: 0x4A19E7C VA: 0x4A19E7C
		private void SkipPresentation() { throw new System.NotImplementedException(); }


		// RVA: 0x4A19E88 Offset: 0x4A19E88 VA: 0x4A19E88
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x4A19EF4 Offset: 0x4A19EF4 VA: 0x4A19EF4
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4A19FF0 Offset: 0x4A19FF0 VA: 0x4A19FF0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
