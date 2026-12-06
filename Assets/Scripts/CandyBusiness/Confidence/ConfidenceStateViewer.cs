namespace CandyBusiness.Confidence
{
	public class ConfidenceStateViewer : MonoBehaviour // TypeDefIndex: 9323
	{
		// Fields
		[SerializeField]
		private TextMeshProUGUI textMeshPro; // 0x20
		[SerializeField]
		private Button buttonCopy; // 0x28
		[SerializeField]
		private TextMeshProUGUI buttonCopyLabel; // 0x30
		[SerializeField]
		private Button buttonCopyTruncated; // 0x38
		[SerializeField]
		private TextMeshProUGUI buttonCopyTruncatedLabel; // 0x40
		[SerializeField]
		private int truncateMaxTokenChars; // 0x48
		[SerializeField]
		private Button buttonClose; // 0x50
		[SerializeField]
		private Toggle toggleAttributes; // 0x58
		[SerializeField]
		private Toggle toggleProperties; // 0x60
		[SerializeField]
		private Toggle toggleState; // 0x68
		[Tooltip("Container the per-line rows are instantiated into. Should have a VerticalLayoutGroup + ContentSizeFitter.")]
		[SerializeField]
		private RectTransform lineContainer; // 0x70
		[Tooltip("Row prefab used for each line of the payload.")]
		[SerializeField]
		private ConfidenceStateLineView lineRowPrefab; // 0x78
		[Tooltip("Characters shown inline before the remainder is folded away behind a toggle.")]
		[SerializeField]
		private int maxLineChars; // 0x80
		[Tooltip("Maximum number of short lines concatenated into a single shared row before a new row is started. 0 or less means unbounded.")]
		[SerializeField]
		private int maxLinesPerBatch; // 0x84
		[SerializeField]
		private Scrollbar _fontSizeScrollBar; // 0x88
		[Tooltip("Smallest font size when the scrollbar is at its minimum.")]
		[SerializeField]
		private float minFontSize; // 0x90
		[Tooltip("Largest font size when the scrollbar is at its maximum.")]
		[SerializeField]
		private float maxFontSize; // 0x94
		[Tooltip("Font size the viewer starts at.")]
		[SerializeField]
		private float defaultFontSize; // 0x98
		private readonly List<ConfidenceStateLineView> _rows; // 0xA0
		private Coroutine _fontSizeRoutine; // 0xA8
		private float _targetFontSize; // 0xB0
		private bool _fontSizeDirty; // 0xB4
		private string attributesJson; // 0xB8
		private string propertiesJson; // 0xC0
		private string fullConfidenceDump; // 0xC8
		private ConfidenceStateViewer.Tab _activeTab; // 0xD0
		private const string CopyLabelCopied = "Copied!";
		private const float CopyFeedbackSeconds = 3;
		private Coroutine _copyFeedbackRoutine; // 0xD8
		private string _buttonCopyOriginalText; // 0xE0
		private string _buttonCopyTruncatedOriginalText; // 0xE8

		// Methods

		// RVA: 0x4AE7744 Offset: 0x4AE7744 VA: 0x4AE7744
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
