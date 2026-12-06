namespace BitLife.UI.Containers
{
	public class UIDarklyChildren : UIDarkly // TypeDefIndex: 7132
	{
		// Fields
		private const float TITLE_TO_DETAILES_SPACE = 25;
		[SerializeField]
		private RectTransform stack; // 0x60
		[SerializeField]
		private CandyText childrenDetails; // 0x68
		[SerializeField]
		private Transform contentParent; // 0x70
		[SerializeField]
		private GameObject separator; // 0x78
		[SerializeField]
		private GameObject blank; // 0x80
		[SerializeField]
		private ConstraintContentSizeFitter sizeFitter; // 0x88
		[SerializeField]
		private CandyScroller scroller; // 0x90
		private ArrayList childArray; // 0x98
		private float targetSharedTitleContainerVerticalPosition; // 0xA0
		private SimChild willedChild; // 0xA8
		private string detailsText; // 0xB0
		private ArrayList childDarklyButtons; // 0xB8
		private List<int> childDarklyIndices; // 0xC0
		private Dictionary<int, int> childArrayIndexToSiblingIndex; // 0xC8
		private List<Transform> buttonsForIndex; // 0xD0

		// Methods

		// RVA: 0x4800960 Offset: 0x4800960 VA: 0x4800960
		public float GetTopOfRect() { throw new System.NotImplementedException(); }


		// RVA: 0x4800ACC Offset: 0x4800ACC VA: 0x4800ACC
		public void Setup(ArrayList children) { throw new System.NotImplementedException(); }


		// RVA: 0x48016C0 Offset: 0x48016C0 VA: 0x48016C0 Slot: 10
		public override int GetChildIndex(int siblingIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x4801724 Offset: 0x4801724 VA: 0x4801724 Slot: 9
		public override void ChildPress(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x4801864 Offset: 0x4801864 VA: 0x4801864
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
