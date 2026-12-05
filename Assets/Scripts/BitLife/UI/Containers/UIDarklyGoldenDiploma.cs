namespace BitLife.UI.Containers
{
	public class UIDarklyGoldenDiploma : UIDarkly // TypeDefIndex: 7160
	{
		// Fields
		[SerializeField]
		private CandyImage titleEmoji; // 0x60
		[SerializeField]
		private CandyText details; // 0x68
		[SerializeField]
		private Transform contentParent; // 0x70
		[SerializeField]
		private CandyButton darklyButton; // 0x78
		[SerializeField]
		private GameObject separator; // 0x80
		[SerializeField]
		private GameObject endSpace; // 0x88
		[SerializeField]
		private ConstraintContentSizeFitter fitter; // 0x90
		[SerializeField]
		private RectTransform titleContainer; // 0x98
		[SerializeField]
		private CandyScroller scroller; // 0xA0
		private List<string> degreeTitles; // 0xA8
		private string chosenDegree; // 0xB0
		private List<Transform> buttonsForIndex; // 0xB8
		private Dictionary<int, int> childArrayIndexToSiblingIndex; // 0xC0
		private List<GameObject> contents; // 0xC8
		private SCHOOL_MAJOR currentMajor; // 0xD0
		private ScenarioGoldenDiploma scenario; // 0xD8

		// Methods

		// RVA: 0x480D03C Offset: 0x480D03C VA: 0x480D03C
		private void Reset() { throw new System.NotImplementedException(); }

		// RVA: 0x480D180 Offset: 0x480D180 VA: 0x480D180
		private void DestroyContents() { throw new System.NotImplementedException(); }

		// RVA: 0x480D2BC Offset: 0x480D2BC VA: 0x480D2BC
		public void Setup(ScenarioGoldenDiploma scenario) { throw new System.NotImplementedException(); }

		// RVA: 0x480EC0C Offset: 0x480EC0C VA: 0x480EC0C Slot: 10
		public override int GetChildIndex(int siblingIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x480EC70 Offset: 0x480EC70 VA: 0x480EC70 Slot: 9
		public override void ChildPress(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x480F824 Offset: 0x480F824 VA: 0x480F824
		public string GetChosenDegree() { throw new System.NotImplementedException(); }

		// RVA: 0x480F82C Offset: 0x480F82C VA: 0x480F82C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
