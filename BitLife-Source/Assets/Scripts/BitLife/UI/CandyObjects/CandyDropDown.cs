namespace BitLife.UI.CandyObjects
{
	public class CandyDropDown : MonoBehaviour, IguiObject // TypeDefIndex: 7084
	{
		// Fields
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private ConstraintContentSizeFitter constraintContentSizeFitter; // 0x28
		[SerializeField]
		private CandyText title; // 0x30
		[SerializeField]
		private Image primaryBoxFrame; // 0x38
		[SerializeField]
		private CandyDropDownEntry primaryBoxEntry; // 0x40
		[SerializeField]
		private CandyImage primaryBoxBackground; // 0x48
		[SerializeField]
		private CandyImage dropDownArrow; // 0x50
		[SerializeField]
		private CandyScroller menu; // 0x58
		[SerializeField]
		private CandyImage menuBackground; // 0x60
		[SerializeField]
		private CandyButton fullScreenMenuToggleButton; // 0x68
		[SerializeField]
		private GameObject menuShadow; // 0x70
		[SerializeField]
		private GameObject contentParent; // 0x78
		[SerializeField]
		private GameObject dropDownEntry; // 0x80
		[SerializeField]
		private CandyImage overlay; // 0x88
		[SerializeField]
		private List<CandyDropDownEntry> dropDownEntries; // 0x90
		private UnityAction<int> delegateMethod; // 0x98
		private Color highlightColor; // 0xA0

		// Methods

		// RVA: 0x47DE0C0 Offset: 0x47DE0C0 VA: 0x47DE0C0 Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47DFC70 Offset: 0x47DFC70 VA: 0x47DFC70
		public void OnDropDownSelection(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x47DFE08 Offset: 0x47DFE08 VA: 0x47DFE08
		public string GetCurrentSelection() { throw new System.NotImplementedException(); }


		// RVA: 0x47DFEBC Offset: 0x47DFEBC VA: 0x47DFEBC
		public string GetCurrentSelectionOriginal() { throw new System.NotImplementedException(); }


		// RVA: 0x47DFF20 Offset: 0x47DFF20 VA: 0x47DFF20 Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47DFF3C Offset: 0x47DFF3C VA: 0x47DFF3C Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x47E00C4 Offset: 0x47E00C4 VA: 0x47E00C4 Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47DEF38 Offset: 0x47DEF38 VA: 0x47DEF38
		public void SetWidth(float width) { throw new System.NotImplementedException(); }


		// RVA: 0x47DFDA8 Offset: 0x47DFDA8 VA: 0x47DFDA8
		public void ToggleMenu() { throw new System.NotImplementedException(); }


		// RVA: 0x47E010C Offset: 0x47E010C VA: 0x47E010C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
