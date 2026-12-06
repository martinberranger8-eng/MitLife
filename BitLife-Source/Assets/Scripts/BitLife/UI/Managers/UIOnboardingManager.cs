namespace BitLife.UI.Managers
{
	public class UIOnboardingManager : MonoBehaviour // TypeDefIndex: 7030
	{
		// Fields
		public static UIOnboardingManager Inst; // 0x0
		[SerializeField]
		private Transform onboardingSequenceParent; // 0x20
		private Action[] steps; // 0x28
		private bool isInit; // 0x30
		private bool isDestroyed; // 0x31
		public static bool ShouldShowOnboarding; // 0x8
		public static Action<GameObject> OnOnboardingCreated; // 0x10
		private GameObject onboardingInstance; // 0x38

		// Properties
		public bool IsShowing { get; }

		// Methods

		// RVA: 0x47BE2D8 Offset: 0x47BE2D8 VA: 0x47BE2D8
		public bool get_IsShowing() { throw new System.NotImplementedException(); }


		// RVA: 0x47BE564 Offset: 0x47BE564 VA: 0x47BE564
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x47BE5BC Offset: 0x47BE5BC VA: 0x47BE5BC
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47BE678 Offset: 0x47BE678 VA: 0x47BE678
		public void SelfDestruct() { throw new System.NotImplementedException(); }


		// RVA: 0x47BE820 Offset: 0x47BE820 VA: 0x47BE820
		public void DestroyOnboardingForSkip() { throw new System.NotImplementedException(); }


		// RVA: 0x47BE91C Offset: 0x47BE91C VA: 0x47BE91C
		public void Step5InitCheck() { throw new System.NotImplementedException(); }


		// RVA: 0x47BE92C Offset: 0x47BE92C VA: 0x47BE92C
		private void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x47BEC88 Offset: 0x47BEC88 VA: 0x47BEC88
		private void OnTranslated(bool obj) { throw new System.NotImplementedException(); }


		// RVA: 0x47BED1C Offset: 0x47BED1C VA: 0x47BED1C
		public void ShowStep(int step) { throw new System.NotImplementedException(); }


		// RVA: 0x47BED58 Offset: 0x47BED58 VA: 0x47BED58
		public bool ShouldShowOnboardingCheck(int forStepIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x47BEFD4 Offset: 0x47BEFD4 VA: 0x47BEFD4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
