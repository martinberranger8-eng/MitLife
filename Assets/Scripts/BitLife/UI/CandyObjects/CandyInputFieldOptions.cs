namespace BitLife.UI.CandyObjects
{
	public class CandyInputFieldOptions : IguiOptions // TypeDefIndex: 7090
	{
		// Fields
		public Vector2 size; // 0x10
		public CandyTextOptions startingTextOptions; // 0x18
		public CandyTextOptions placeholderTextOptions; // 0x20
		public CandyTextOptions titleOptions; // 0x28
		public Color backgroundColor; // 0x30
		public Color frameColor; // 0x40
		public bool acceptsInput; // 0x50
		public Delegates.InputFieldEndEditDelegate delegateMethod; // 0x58
		public Delegates.InputFieldEndEditDelegateIndexed delegateMethodIndexed; // 0x60
		public Delegates.InputFieldSumbitEditDelegate delegateMethodSubmit; // 0x68
		public string[] randomContent; // 0x70
		public CandyTextOptions randomTitleOptions; // 0x78
		public bool isPlaceholder; // 0x80
		public int listIndex; // 0x84
		public ScenarioInputField scenarioInputField; // 0x88

		// Methods

		// RVA: 0x47E2AC0 Offset: 0x47E2AC0 VA: 0x47E2AC0
		public void .ctor(Vector2 size, CandyTextOptions startingText, CandyTextOptions placeholderTextOptions, CandyTextOptions titleOptions, Color backgroundColor, Color frameColor, string[] randomContent, CandyTextOptions randomTitleOptions, bool acceptsInput = False, Delegates.InputFieldEndEditDelegate delegateMethod, bool isPlaceholder = False, int listIndex = -1, Delegates.InputFieldEndEditDelegateIndexed delegateMethodIndexed, ScenarioInputField scenarioInputField, Delegates.InputFieldSumbitEditDelegate delegateMethodSubmit) { throw new System.NotImplementedException(); }

		// RVA: 0x47E2BAC Offset: 0x47E2BAC VA: 0x47E2BAC Slot: 4
		public Vector2 GetSize() { throw new System.NotImplementedException(); }

		// RVA: 0x47E2BB4 Offset: 0x47E2BB4 VA: 0x47E2BB4 Slot: 5
		public bool HasTexture() { throw new System.NotImplementedException(); }
	}

}
