namespace BitLife.UI.Containers
{
	public class UIDarklyEditPersonSubGroup : UIDarkly // TypeDefIndex: 7155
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
		private List<string> subGroupItems; // 0xA8
		private int chosenSpecialTalent; // 0xB0
		private List<Transform> buttonsForIndex; // 0xB8
		private Dictionary<int, int> childArrayIndexToSiblingIndex; // 0xC0
		private List<GameObject> contents; // 0xC8
		private GodModePersonConfig personConfig; // 0xD0

		// Methods

		// RVA: 0x480B090 Offset: 0x480B090 VA: 0x480B090
		private void Reset() { throw new System.NotImplementedException(); }

		// RVA: 0x480B1D4 Offset: 0x480B1D4 VA: 0x480B1D4
		private void DestroyContents() { throw new System.NotImplementedException(); }

		// RVA: 0x480B310 Offset: 0x480B310 VA: 0x480B310 Slot: 7
		public override void UpdateDarklyButtons() { throw new System.NotImplementedException(); }

		// RVA: 0x480B318 Offset: 0x480B318 VA: 0x480B318
		public void Setup(GodModePersonConfig personConfig) { throw new System.NotImplementedException(); }

		// RVA: 0x480BEFC Offset: 0x480BEFC VA: 0x480BEFC Slot: 10
		public override int GetChildIndex(int siblingIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x480BF60 Offset: 0x480BF60 VA: 0x480BF60 Slot: 9
		public override void ChildPress(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x480C188 Offset: 0x480C188 VA: 0x480C188
		public int GetChosenSpecialTalent() { throw new System.NotImplementedException(); }

		// RVA: 0x480C190 Offset: 0x480C190 VA: 0x480C190
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
