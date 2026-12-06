namespace BitLife.UI.Managers
{
	public class UIOnboardingSequenceManager : MonoBehaviour // TypeDefIndex: 7039
	{
		// Fields
		public static Action OnOnboardingFinished; // 0x0
		private static bool onboardingFinishedDispatched; // 0x8
		[CompilerGenerated]
		private static Action OnActivityChanged; // 0x10
		private static UIOnboardingSequenceManager activeSequence; // 0x18
		private const float STEP0_PARTIAL_FADEIN_DUR = 0.2;
		private const float STEP1_ANIM_DUR = 0.35;
		private const int STAT_THREASHOLD = 50;
		private const float ALPHA_THREASHOLD_FOR_CLICK_THROUGH = 0.001;
		private const float TOP_BUFFER_HEIGHT = 179.16;
		private const float BOT_BUFFER_HEIGHT = 60;
		private const float BORDER_BUFFER_HEIGHT = 26.7;
		[SerializeField]
		private GameObject inputBlocker; // 0x20
		[SerializeField]
		private CandyImage bgShade; // 0x28
		[SerializeField]
		private GameObject bgShadeWideGroup; // 0x30
		[SerializeField]
		private CandyImage bgShadeWideLt; // 0x38
		[SerializeField]
		private CandyImage bgShadeWideRt; // 0x40
		[SerializeField]
		private GameObject bgShadeDynamicGroup; // 0x48
		[SerializeField]
		private GameObject[] stepGameObjects; // 0x50
		[SerializeField]
		private CandyImage step0Emoji; // 0x58
		[SerializeField]
		private CandyButton male; // 0x60
		[SerializeField]
		private CandyButton female; // 0x68
		[SerializeField]
		private CanvasGroup row1CanvasGroup; // 0x70
		[SerializeField]
		private CanvasGroup row2CanvasGroup; // 0x78
		[SerializeField]
		private CanvasGroup maleCanvasGroup; // 0x80
		[SerializeField]
		private CanvasGroup femaleCanvasGroup; // 0x88
		[SerializeField]
		private CandyButton person1; // 0x90
		[SerializeField]
		private CandyButton person2; // 0x98
		[SerializeField]
		private CandyButton person3; // 0xA0
		[SerializeField]
		private CandyImage step2Shade; // 0xA8
		[SerializeField]
		private CandyImage step2Emoji; // 0xB0
		[SerializeField]
		private RectTransform step2HolePunchBorder; // 0xB8
		[SerializeField]
		private CanvasGroup step2CanvasGroup; // 0xC0
		[SerializeField]
		private CandyButtonNoEventSystem step2FullScreenButton; // 0xC8
		[SerializeField]
		private CandyText step3Info; // 0xD0
		[SerializeField]
		private CandyImage step3Emoji; // 0xD8
		[SerializeField]
		private CandyButtonNoEventSystem step3FullScreenButton; // 0xE0
		[SerializeField]
		private CandyImage step4Emoji; // 0xE8
		[SerializeField]
		private CandyImage step4HolePunchBorderLtCI; // 0xF0
		[SerializeField]
		private CandyImage step4HolePunchBorderRtCI; // 0xF8
		[SerializeField]
		private CanvasGroup step4Row2CanvasGroup; // 0x100
		[SerializeField]
		private CanvasGroup step4Row3CanvasGroup; // 0x108
		[SerializeField]
		private CandyButtonNoEventSystem step4FullScreenButton; // 0x110
		[SerializeField]
		private CandyImage step5EmojiLt; // 0x118
		[SerializeField]
		private CandyImage step5EmojiRt; // 0x120
		[SerializeField]
		private CandyButtonNoEventSystem step5FullScreenButton; // 0x128
		private bool step1IsReleased; // 0x130
		private bool step2IsReleased; // 0x131
		private bool step3IsReleased; // 0x132
		private bool step4IsReleased; // 0x133
		private List<GodModePersonConfig> personConfigs; // 0x138
		private ArrayList candidates; // 0x140
		private AGE_VARIANT _ageVariant; // 0x148
		private List<string> candidateEmojis; // 0x150
		private bool step5Requested; // 0x158
		private bool step5Visible; // 0x159
		private int step5ShownFrame; // 0x15C
		private Life step5Life; // 0x160
		private UIOnboardingManager step5Owner; // 0x168

		// Properties
		public static bool IsOnboardingActive { get; }
		public bool IsShowing { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x47BEFDC Offset: 0x47BEFDC VA: 0x47BEFDC
		public static void add_OnActivityChanged(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x47BF0A0 Offset: 0x47BF0A0 VA: 0x47BF0A0
		public static void remove_OnActivityChanged(Action value) { throw new System.NotImplementedException(); }


		// RVA: 0x47BF164 Offset: 0x47BF164 VA: 0x47BF164
		public static bool get_IsOnboardingActive() { throw new System.NotImplementedException(); }


		// RVA: 0x47BF244 Offset: 0x47BF244 VA: 0x47BF244
		private void SetOnboardingActive(bool active) { throw new System.NotImplementedException(); }


		// RVA: 0x47BE3B4 Offset: 0x47BE3B4 VA: 0x47BE3B4
		public bool get_IsShowing() { throw new System.NotImplementedException(); }


		// RVA: 0x47BF370 Offset: 0x47BF370 VA: 0x47BF370
		public static void CompleteOnboarding() { throw new System.NotImplementedException(); }


		// RVA: 0x47BEF5C Offset: 0x47BEF5C VA: 0x47BEF5C
		public static void DispatchOnboardingFinished() { throw new System.NotImplementedException(); }


		// RVA: 0x47BF464 Offset: 0x47BF464 VA: 0x47BF464
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x47BF558 Offset: 0x47BF558 VA: 0x47BF558
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47BFBE4 Offset: 0x47BFBE4 VA: 0x47BFBE4
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x47BFD00 Offset: 0x47BFD00 VA: 0x47BFD00
		private void CheckForConfidenceFlag() { throw new System.NotImplementedException(); }


		// RVA: 0x47BFDC4 Offset: 0x47BFDC4 VA: 0x47BFDC4
		private void ShowStepGameObject(int step) { throw new System.NotImplementedException(); }


		// RVA: 0x47BFEE4 Offset: 0x47BFEE4 VA: 0x47BFEE4
		private void ReleaseStep1() { throw new System.NotImplementedException(); }


		// RVA: 0x47BFF3C Offset: 0x47BFF3C VA: 0x47BFF3C
		private void ReleaseStep2() { throw new System.NotImplementedException(); }


		// RVA: 0x47BFF70 Offset: 0x47BFF70 VA: 0x47BFF70
		private void ReleaseStep3() { throw new System.NotImplementedException(); }


		// RVA: 0x47BFFA4 Offset: 0x47BFFA4 VA: 0x47BFFA4
		private void ReleaseStep4() { throw new System.NotImplementedException(); }


		// RVA: 0x47C00BC Offset: 0x47C00BC VA: 0x47C00BC
		private void ReleaseStep5() { throw new System.NotImplementedException(); }


		// RVA: 0x47C01FC Offset: 0x47C01FC VA: 0x47C01FC
		private IEnumerator FinishRelease() { throw new System.NotImplementedException(); }


		// RVA: 0x47C0294 Offset: 0x47C0294 VA: 0x47C0294
		private void HideStepGameObject(int step) { throw new System.NotImplementedException(); }


		// RVA: 0x47C06F4 Offset: 0x47C06F4 VA: 0x47C06F4
		public void Step0() { throw new System.NotImplementedException(); }


		// RVA: 0x47C0BC0 Offset: 0x47C0BC0 VA: 0x47C0BC0
		private IEnumerator Step0FadeInSequence() { throw new System.NotImplementedException(); }


		// RVA: 0x47C0C58 Offset: 0x47C0C58 VA: 0x47C0C58
		public void Step1(int gender) { throw new System.NotImplementedException(); }


		// RVA: 0x47C1678 Offset: 0x47C1678 VA: 0x47C1678
		private void GetCandidatesFromData(AGE_VARIANT ageVariant, int gender) { throw new System.NotImplementedException(); }


		// RVA: 0x47C1B18 Offset: 0x47C1B18 VA: 0x47C1B18
		private IEnumerator TransitionFromStep0ToStep1() { throw new System.NotImplementedException(); }


		// RVA: 0x47C20A4 Offset: 0x47C20A4 VA: 0x47C20A4
		private void CreateLifeWithPersonIndex(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x47C190C Offset: 0x47C190C VA: 0x47C190C
		private ArrayList GetCandidateArrayForGender(int gender) { throw new System.NotImplementedException(); }


		// RVA: 0x47C2264 Offset: 0x47C2264 VA: 0x47C2264
		public void Step2() { throw new System.NotImplementedException(); }


		// RVA: 0x47C2398 Offset: 0x47C2398 VA: 0x47C2398
		private IEnumerator Step2FadeInSequence() { throw new System.NotImplementedException(); }


		// RVA: 0x47C2430 Offset: 0x47C2430 VA: 0x47C2430
		public void Step3() { throw new System.NotImplementedException(); }


		// RVA: 0x47C2870 Offset: 0x47C2870 VA: 0x47C2870
		private IEnumerator Step3FadeInSequence() { throw new System.NotImplementedException(); }


		// RVA: 0x47C27B0 Offset: 0x47C27B0 VA: 0x47C27B0
		private string GetStatsDescription() { throw new System.NotImplementedException(); }


		// RVA: 0x47C2908 Offset: 0x47C2908 VA: 0x47C2908
		public void Step4() { throw new System.NotImplementedException(); }


		// RVA: 0x47C2BA4 Offset: 0x47C2BA4 VA: 0x47C2BA4
		private IEnumerator Step4FadeInSequence() { throw new System.NotImplementedException(); }


		// RVA: 0x47C2C3C Offset: 0x47C2C3C VA: 0x47C2C3C
		public void Step5() { throw new System.NotImplementedException(); }


		// RVA: 0x47C2ECC Offset: 0x47C2ECC VA: 0x47C2ECC
		private bool IsStep5Eligible() { throw new System.NotImplementedException(); }


		// RVA: 0x47C3118 Offset: 0x47C3118 VA: 0x47C3118
		private bool CanPresentStep5() { throw new System.NotImplementedException(); }


		// RVA: 0x47BF474 Offset: 0x47BF474 VA: 0x47BF474
		private void UpdateStep5Presentation() { throw new System.NotImplementedException(); }


		// RVA: 0x47C3488 Offset: 0x47C3488 VA: 0x47C3488
		private bool CanInteractWithStep5() { throw new System.NotImplementedException(); }


		// RVA: 0x47BF900 Offset: 0x47BF900 VA: 0x47BF900
		private void HideStep5Presentation() { throw new System.NotImplementedException(); }


		// RVA: 0x47BF724 Offset: 0x47BF724 VA: 0x47BF724
		private void StopStep5() { throw new System.NotImplementedException(); }


		// RVA: 0x47C357C Offset: 0x47C357C VA: 0x47C357C
		private void DismissStep5() { throw new System.NotImplementedException(); }


		// RVA: 0x47C32EC Offset: 0x47C32EC VA: 0x47C32EC
		private void ShowStep5Presentation() { throw new System.NotImplementedException(); }


		// RVA: 0x47C35BC Offset: 0x47C35BC VA: 0x47C35BC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
