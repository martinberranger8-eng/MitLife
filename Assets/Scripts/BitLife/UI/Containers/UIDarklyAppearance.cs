namespace BitLife.UI.Containers
{
	public class UIDarklyAppearance : UIDarkly // TypeDefIndex: 7119
	{
		// Fields
		private const float SCROLL_SLIDE_DURATION = 0.25;
		[SerializeField]
		private CandyImage titleEmoji; // 0x60
		[SerializeField]
		private RectTransform titleContainer; // 0x68
		[SerializeField]
		private CandyText details; // 0x70
		[SerializeField]
		private CandyScroller featureScroller; // 0x78
		[SerializeField]
		private Transform featureScrollerContentParent; // 0x80
		[SerializeField]
		private CandyButton featureButtonTemplate; // 0x88
		[SerializeField]
		private CandyButton saveButton; // 0x90
		[SerializeField]
		private CandyButton left; // 0x98
		[SerializeField]
		private CandyButton right; // 0xA0
		[SerializeField]
		private CandyScroller colorScroller; // 0xA8
		[SerializeField]
		private Transform colorScrollerContentParent; // 0xB0
		[SerializeField]
		private CandyButton colorButtonTemplate; // 0xB8
		[SerializeField]
		private CandyImage blackBox; // 0xC0
		[SerializeField]
		private GameObject colorScrollerSpacer; // 0xC8
		private GodModePersonConfig personConfig; // 0xD0
		private List<CandyButton> featureButtons; // 0xD8
		private List<CandyButton> colorButtons; // 0xE0
		private int currentColorIndex; // 0xE8
		private int currentFeatureIndex; // 0xEC
		private Color highlightColor; // 0xF0
		private UIDarklyAppearanceVoltron voltronFace; // 0x100
		private bool appearanceSaved; // 0x108
		private bool firstRead; // 0x109

		// Methods

		// RVA: 0x47F5EB4 Offset: 0x47F5EB4 VA: 0x47F5EB4
		private void OnDisable() { throw new System.NotImplementedException(); }

		// RVA: 0x47F5EBC Offset: 0x47F5EBC VA: 0x47F5EBC
		public void Setup(GodModePersonConfig personConfig) { throw new System.NotImplementedException(); }

		// RVA: 0x47F6EE8 Offset: 0x47F6EE8 VA: 0x47F6EE8
		private void SaveButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x47F72E8 Offset: 0x47F72E8 VA: 0x47F72E8 Slot: 18
		public override GodModePersonConfig GetPersonConfig() { throw new System.NotImplementedException(); }

		// RVA: 0x47F72F0 Offset: 0x47F72F0 VA: 0x47F72F0
		public bool GetAppearanceSaved() { throw new System.NotImplementedException(); }

		// RVA: 0x47F72F8 Offset: 0x47F72F8 VA: 0x47F72F8
		public void UpdateSetup(GodModePersonConfig personConfig) { throw new System.NotImplementedException(); }

		// RVA: 0x47F81B8 Offset: 0x47F81B8 VA: 0x47F81B8
		public void UpdateStyleButtons(bool shouldShow) { throw new System.NotImplementedException(); }

		// RVA: 0x47F825C Offset: 0x47F825C VA: 0x47F825C
		public void UpdateFaceAndColorPicker() { throw new System.NotImplementedException(); }

		// RVA: 0x47F8554 Offset: 0x47F8554 VA: 0x47F8554
		public void Randomize() { throw new System.NotImplementedException(); }

		// RVA: 0x47F89E4 Offset: 0x47F89E4 VA: 0x47F89E4
		public void BackButtonProcessing(bool shouldClearEmojiScript) { throw new System.NotImplementedException(); }

		// RVA: 0x47F8A1C Offset: 0x47F8A1C VA: 0x47F8A1C
		private void LeftButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x47F8E9C Offset: 0x47F8E9C VA: 0x47F8E9C
		private void RightButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x47F68B4 Offset: 0x47F68B4 VA: 0x47F68B4
		private void UpdateFeatures(ArrayList features) { throw new System.NotImplementedException(); }

		// RVA: 0x47F8EB8 Offset: 0x47F8EB8 VA: 0x47F8EB8
		private void DestroyFeatureButtons() { throw new System.NotImplementedException(); }

		// RVA: 0x47F9018 Offset: 0x47F9018 VA: 0x47F9018
		private int DetermineNearestFeature() { throw new System.NotImplementedException(); }

		// RVA: 0x47F90F4 Offset: 0x47F90F4 VA: 0x47F90F4
		private void GoToNearestFeature() { throw new System.NotImplementedException(); }

		// RVA: 0x47F6E7C Offset: 0x47F6E7C VA: 0x47F6E7C
		private void FeatureIndexedButtonPressed(int index, bool updateFace = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47F9158 Offset: 0x47F9158 VA: 0x47F9158
		private void HighlightNearestFeature(int index = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x47F924C Offset: 0x47F924C VA: 0x47F924C
		private void UpdateFeatureScroller(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F7BD8 Offset: 0x47F7BD8 VA: 0x47F7BD8
		private void UpdateColors(List<Color> colors) { throw new System.NotImplementedException(); }

		// RVA: 0x47F9374 Offset: 0x47F9374 VA: 0x47F9374
		private void DestroyColorButtons() { throw new System.NotImplementedException(); }

		// RVA: 0x47F94D4 Offset: 0x47F94D4 VA: 0x47F94D4
		private int DetermineNearestColor() { throw new System.NotImplementedException(); }

		// RVA: 0x47F95B0 Offset: 0x47F95B0 VA: 0x47F95B0
		private void GoToNearestColor() { throw new System.NotImplementedException(); }

		// RVA: 0x47F813C Offset: 0x47F813C VA: 0x47F813C
		private void ColorIndexedButtonPressed(int index, bool updateFace = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47F97A4 Offset: 0x47F97A4 VA: 0x47F97A4
		private void UpdateColorScroller(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F9614 Offset: 0x47F9614 VA: 0x47F9614
		private void HighlightNearestColor(int index = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x47F98CC Offset: 0x47F98CC VA: 0x47F98CC
		private IEnumerator SelectElementAfterDelay(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F996C Offset: 0x47F996C VA: 0x47F996C Slot: 10
		public override int GetChildIndex(int siblingIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x47F9974 Offset: 0x47F9974 VA: 0x47F9974 Slot: 9
		public override void ChildPress(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F99CC Offset: 0x47F99CC VA: 0x47F99CC Slot: 12
		public override int GetChildIndexMenu2(int siblingIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x47F99D4 Offset: 0x47F99D4 VA: 0x47F99D4 Slot: 11
		public override void ChildPressMenu2(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47F9A2C Offset: 0x47F9A2C VA: 0x47F9A2C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
