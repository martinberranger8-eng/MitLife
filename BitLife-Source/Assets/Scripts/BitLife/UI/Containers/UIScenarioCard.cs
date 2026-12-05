namespace BitLife.UI.Containers
{
	public class UIScenarioCard : MonoBehaviour // TypeDefIndex: 7287
	{
		// Fields
		private const float TAP_TEXT_ACTIVATE_DELAY = 5;
		private const float REVEAL_DROP_DURATION = 0.22;
		private const float REVEAL_DROP_BACK_DURATION = 0.14;
		private const float REVEAL_DROP_TO_POS = -40;
		private const float REVEAL_SCALE_DURATION = 0.16;
		private const float REVEAL_SCALE_BACK_DURATION = 0.14;
		private const float REVEAL_SCALE_UP_TO = 1.15;
		private const string TAP_ANYWHERE_TEXT = "Tap anywhere to continue";
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private CandyButton dismissButton; // 0x28
		[SerializeField]
		private CandyImage background; // 0x30
		[SerializeField]
		private CandyButton fullScreenButton; // 0x38
		[SerializeField]
		private GameObject TapAnywhereText; // 0x40
		private bool isFeedbackStyle; // 0x48
		public int damage; // 0x4C
		private bool isShowingFullScreenDismissButton; // 0x50
		public IguiObject[] guiObjects; // 0x58
		public Scenario scenario; // 0x60
		public List<CandyInputField> inputFields; // 0x68
		public List<CandyDropDown> dropDowns; // 0x70
		public List<CandySlider> sliders; // 0x78

		// Properties
		public Transform DismissButtonTransform { get; }
		public Image BackgroundImage { get; }

		// Methods

		// RVA: 0x488014C Offset: 0x488014C VA: 0x488014C
		public Transform get_DismissButtonTransform() { throw new System.NotImplementedException(); }


		// RVA: 0x4880168 Offset: 0x4880168 VA: 0x4880168
		public Image get_BackgroundImage() { throw new System.NotImplementedException(); }


		// RVA: 0x48801BC Offset: 0x48801BC VA: 0x48801BC
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x48801C4 Offset: 0x48801C4 VA: 0x48801C4
		public void Constructor(UIScenarioCardOptions options, IguiObject[] guiObjects, Scenario scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x48809B8 Offset: 0x48809B8 VA: 0x48809B8
		public void SetFullScreenButtonSizeAndScale() { throw new System.NotImplementedException(); }


		// RVA: 0x4880B1C Offset: 0x4880B1C VA: 0x4880B1C
		public void SetFullScreenButtonSizeDriver(RectTransform rect) { throw new System.NotImplementedException(); }


		// RVA: 0x4880904 Offset: 0x4880904 VA: 0x4880904
		public void SetDismissButtonVisibility(bool isShowingDimissButton) { throw new System.NotImplementedException(); }


		// RVA: 0x4880BA8 Offset: 0x4880BA8 VA: 0x4880BA8
		public void SetFullScreenDismissVisibility(bool isShowingFullScreenDismiss) { throw new System.NotImplementedException(); }


		// RVA: 0x4880C6C Offset: 0x4880C6C VA: 0x4880C6C
		private IEnumerator ActivateAfterTime(GameObject gameObject, float timeInSeconds) { throw new System.NotImplementedException(); }


		// RVA: 0x4880D14 Offset: 0x4880D14 VA: 0x4880D14
		public void SetDismissButtonMethod(Action delegateMethod) { throw new System.NotImplementedException(); }


		// RVA: 0x4880D40 Offset: 0x4880D40 VA: 0x4880D40
		public IEnumerator Reveal() { throw new System.NotImplementedException(); }


		// RVA: 0x4880DD8 Offset: 0x4880DD8 VA: 0x4880DD8
		public void SetToTop() { throw new System.NotImplementedException(); }


		// RVA: 0x4880E20 Offset: 0x4880E20 VA: 0x4880E20
		private IEnumerator RevealNormalAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x4880EB8 Offset: 0x4880EB8 VA: 0x4880EB8
		private IEnumerator RevealFeedbackAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x4880F50 Offset: 0x4880F50 VA: 0x4880F50
		public IEnumerator CardAnimation(float duration, int passedInDamage) { throw new System.NotImplementedException(); }


		// RVA: 0x4881000 Offset: 0x4881000 VA: 0x4881000
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
