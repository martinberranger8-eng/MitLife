namespace BitLife.UI.Containers
{
	public class UIDarklyEmigrate : UIDarkly // TypeDefIndex: 7157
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
		private List<string> items; // 0xA8
		private List<Transform> buttonsForIndex; // 0xB0
		private Dictionary<int, int> childArrayIndexToSiblingIndex; // 0xB8
		private List<GameObject> contents; // 0xC0

		// Methods

		// RVA: 0x480C2A0 Offset: 0x480C2A0 VA: 0x480C2A0
		private void Reset() { throw new System.NotImplementedException(); }

		// RVA: 0x480C3E4 Offset: 0x480C3E4 VA: 0x480C3E4
		private void DestroyContents() { throw new System.NotImplementedException(); }

		// RVA: 0x480C520 Offset: 0x480C520 VA: 0x480C520 Slot: 7
		public override void UpdateDarklyButtons() { throw new System.NotImplementedException(); }

		// RVA: 0x480C524 Offset: 0x480C524 VA: 0x480C524
		public void Setup() { throw new System.NotImplementedException(); }

		// RVA: 0x480CCE8 Offset: 0x480CCE8 VA: 0x480CCE8 Slot: 10
		public override int GetChildIndex(int siblingIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x480CD4C Offset: 0x480CD4C VA: 0x480CD4C Slot: 9
		public override void ChildPress(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x480CFF8 Offset: 0x480CFF8 VA: 0x480CFF8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
