namespace BitLife.UI.CandyObjects
{
	[RequireComponent(typeof(RectTransform))]
	public class CandyInputField : MonoBehaviour, IguiObject // TypeDefIndex: 7089
	{
		// Fields
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private ConstraintContentSizeFitter constraintContentSizeFitter; // 0x28
		[SerializeField]
		private CandyText title; // 0x30
		[SerializeField]
		private CandyText randomButtonText; // 0x38
		[SerializeField]
		private TMP_InputField inputField; // 0x40
		[SerializeField]
		private CandyImage background; // 0x48
		[SerializeField]
		private UIFontManager fontManager; // 0x50
		public string[] randomContent; // 0x58
		public Delegates.InputFieldEndEditDelegate delegateMethod; // 0x60
		public Delegates.InputFieldEndEditDelegateIndexed delegateMethodIndexed; // 0x68
		public int listIndex; // 0x70
		private string prevString; // 0x78
		public Delegates.InputFieldSumbitEditDelegate delegateMethodSubmit; // 0x80
		private bool forceOverride; // 0x88
		public ScenarioInputField scenarioInputField; // 0x90

		// Properties
		public bool AllowRawInput { get; }

		// Methods

		// RVA: 0x47E178C Offset: 0x47E178C VA: 0x47E178C
		public bool get_AllowRawInput() { throw new System.NotImplementedException(); }


		// RVA: 0x47E17A0 Offset: 0x47E17A0 VA: 0x47E17A0 Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47E23A8 Offset: 0x47E23A8 VA: 0x47E23A8
		public void SetFieldText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E2434 Offset: 0x47E2434 VA: 0x47E2434
		public void SetTitleText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E244C Offset: 0x47E244C VA: 0x47E244C
		public void OnEndEdit(string input) { throw new System.NotImplementedException(); }


		// RVA: 0x47E25C4 Offset: 0x47E25C4 VA: 0x47E25C4
		public void OnValueChange(string input) { throw new System.NotImplementedException(); }


		// RVA: 0x47E2744 Offset: 0x47E2744 VA: 0x47E2744 Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47E2760 Offset: 0x47E2760 VA: 0x47E2760 Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x47E1E3C Offset: 0x47E1E3C VA: 0x47E1E3C Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47E1E58 Offset: 0x47E1E58 VA: 0x47E1E58
		public void SetupInputFieldTMProText(CandyTextOptions options) { throw new System.NotImplementedException(); }


		// RVA: 0x47E1F08 Offset: 0x47E1F08 VA: 0x47E1F08
		public void SetupInputFieldPlaceholderTMProText(CandyTextOptions options) { throw new System.NotImplementedException(); }


		// RVA: 0x47E28BC Offset: 0x47E28BC VA: 0x47E28BC
		public TMP_FontAsset GetFont(FontsEnum fontName) { throw new System.NotImplementedException(); }


		// RVA: 0x47E29A0 Offset: 0x47E29A0 VA: 0x47E29A0
		public void PickRandom() { throw new System.NotImplementedException(); }


		// RVA: 0x47E251C Offset: 0x47E251C VA: 0x47E251C
		private void SetText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x47E25A8 Offset: 0x47E25A8 VA: 0x47E25A8
		public string GetText() { throw new System.NotImplementedException(); }


		// RVA: 0x47E2A60 Offset: 0x47E2A60 VA: 0x47E2A60
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
