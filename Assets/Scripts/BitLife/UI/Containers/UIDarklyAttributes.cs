namespace BitLife.UI.Containers
{
	public class UIDarklyAttributes : UIDarkly // TypeDefIndex: 7122
	{
		// Fields
		[SerializeField]
		private CandyImage roundedBackground; // 0x60
		[SerializeField]
		private CandyImage titleEmoji; // 0x68
		[SerializeField]
		private RectTransform titleContainer; // 0x70
		[SerializeField]
		private CandyText details; // 0x78
		[SerializeField]
		private CandySlider attributeSlider; // 0x80
		[SerializeField]
		private Transform contentParent; // 0x88
		[SerializeField]
		private CandyButton saveButton; // 0x90
		[SerializeField]
		private ConstraintContentSizeFitter contentFitter; // 0x98
		[SerializeField]
		private CandyScroller scroller; // 0xA0
		[SerializeField]
		private ConstraintContentSizeFitter scenarioStackFitter; // 0xA8
		private List<CandySlider> sliders; // 0xB0
		private GodModePersonConfig personConfig; // 0xB8
		private Dictionary<int, int> sliderSiblingIndexToKeyID; // 0xC0
		private bool attributesSaved; // 0xC8
		private bool edited; // 0xC9

		// Methods

		// RVA: 0x47FA72C Offset: 0x47FA72C VA: 0x47FA72C
		private void DestroyAll() { throw new System.NotImplementedException(); }

		// RVA: 0x47FA8B4 Offset: 0x47FA8B4 VA: 0x47FA8B4
		public void Setup(GodModePersonConfig personConfig) { throw new System.NotImplementedException(); }

		// RVA: 0x47FB24C Offset: 0x47FB24C VA: 0x47FB24C
		public void UpdateSetup(GodModePersonConfig personConfig) { throw new System.NotImplementedException(); }

		// RVA: 0x47FB19C Offset: 0x47FB19C VA: 0x47FB19C
		private string SexualityOverrideForValue(float value) { throw new System.NotImplementedException(); }

		// RVA: 0x47FB26C Offset: 0x47FB26C VA: 0x47FB26C Slot: 10
		public override int GetChildIndex(int siblingIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x47FB274 Offset: 0x47FB274 VA: 0x47FB274 Slot: 9
		public override void ChildPress(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47FB278 Offset: 0x47FB278 VA: 0x47FB278 Slot: 13
		public override void ChildSlide(float value, int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47FB550 Offset: 0x47FB550 VA: 0x47FB550 Slot: 18
		public override GodModePersonConfig GetPersonConfig() { throw new System.NotImplementedException(); }

		// RVA: 0x47FB558 Offset: 0x47FB558 VA: 0x47FB558
		private void SaveButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x47FB7A8 Offset: 0x47FB7A8 VA: 0x47FB7A8
		public bool GetAttributesSaved() { throw new System.NotImplementedException(); }

		// RVA: 0x47FB7B0 Offset: 0x47FB7B0 VA: 0x47FB7B0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
