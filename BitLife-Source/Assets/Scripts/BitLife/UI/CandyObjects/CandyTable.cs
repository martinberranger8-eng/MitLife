namespace BitLife.UI.CandyObjects
{
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(VerticalLayoutGroup))]
	public class CandyTable : MonoBehaviour, IguiObject // TypeDefIndex: 7097
	{
		// Fields
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private VerticalLayoutGroup verticalLayoutGroup; // 0x28
		private List<GameObject> entries; // 0x30
		private KeyValuePair<string, string> firstPair; // 0x38
		private CandyText countdownEntry; // 0x48
		private bool isCountdown; // 0x50
		private bool hasStarted; // 0x51
		private int count; // 0x54
		private Action<int> delegateCallbackMethodForInt; // 0x58
		private Action delegateCallbackMethod; // 0x60
		private CandyTableOptions cachedOptions; // 0x68
		private Coroutine timer; // 0x70

		// Methods

		// RVA: 0x47E40DC Offset: 0x47E40DC VA: 0x47E40DC
		public void UpdateWithoutAlignmentShift(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47E4DBC Offset: 0x47E4DBC VA: 0x47E4DBC
		private bool TryExtractHexColor(string text, out string hexColor) { throw new System.NotImplementedException(); }


		// RVA: 0x47E4508 Offset: 0x47E4508 VA: 0x47E4508
		private void ColorizeString(KeyValuePair<string, string> pair, bool recognizeNegativeCurrency, bool useValueColorForKeyColor, out string valueString, out string keyString, out bool wasRecognizedAsSignedCurrency) { throw new System.NotImplementedException(); }


		// RVA: 0x47E4EC8 Offset: 0x47E4EC8 VA: 0x47E4EC8
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x47E4FFC Offset: 0x47E4FFC VA: 0x47E4FFC
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47E5010 Offset: 0x47E5010 VA: 0x47E5010
		private void StopTimer() { throw new System.NotImplementedException(); }


		// RVA: 0x47E4F6C Offset: 0x47E4F6C VA: 0x47E4F6C
		private void LaunchTimer() { throw new System.NotImplementedException(); }


		// RVA: 0x47E5024 Offset: 0x47E5024 VA: 0x47E5024
		private IEnumerator Timer() { throw new System.NotImplementedException(); }


		// RVA: 0x47E50BC Offset: 0x47E50BC VA: 0x47E50BC Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47E630C Offset: 0x47E630C VA: 0x47E630C
		public void RebuildLayout() { throw new System.NotImplementedException(); }


		// RVA: 0x47E6A20 Offset: 0x47E6A20 VA: 0x47E6A20 Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47E6270 Offset: 0x47E6270 VA: 0x47E6270
		public void SetWidth(float width) { throw new System.NotImplementedException(); }


		// RVA: 0x47E62B8 Offset: 0x47E62B8 VA: 0x47E62B8
		public void SetInsets(int horizontalInset) { throw new System.NotImplementedException(); }


		// RVA: 0x47E6A3C Offset: 0x47E6A3C VA: 0x47E6A3C Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x47E6C00 Offset: 0x47E6C00 VA: 0x47E6C00 Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47E6C48 Offset: 0x47E6C48 VA: 0x47E6C48
		public void UpdateValues(Dictionary<string, string> tableEntryPairs) { throw new System.NotImplementedException(); }


		// RVA: 0x47E6C60 Offset: 0x47E6C60 VA: 0x47E6C60
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
