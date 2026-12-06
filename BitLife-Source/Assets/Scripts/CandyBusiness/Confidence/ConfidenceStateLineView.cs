namespace CandyBusiness.Confidence
{
	public class ConfidenceStateLineView : MonoBehaviour // TypeDefIndex: 9321
	{
		// Fields
		[Tooltip("Shown inline. Holds the whole line when short, or the head slice when the line overflows.")]
		[SerializeField]
		private TMP_Text label; // 0x20
		[Tooltip("Foldout revealing the overflow text. Only enabled when the line exceeds the character limit.")]
		[SerializeField]
		private Toggle foldout; // 0x28
		[Tooltip("Optional label on the foldout summarising how many characters are hidden.")]
		[SerializeField]
		private TMP_Text foldoutLabel; // 0x30
		[Tooltip("Holds the remaining characters when a line overflows. Hidden until the foldout is expanded.")]
		[SerializeField]
		private TMP_Text overflow; // 0x38
		[Tooltip("The GameObject toggled on/off when the foldout is expanded. Defaults to the overflow's GameObject.")]
		[SerializeField]
		private GameObject overflowContent; // 0x40
		private float _currentFontSize; // 0x48

		// Methods

		// RVA: 0x4AE6D14 Offset: 0x4AE6D14 VA: 0x4AE6D14
		public void InitAsPlainText(string block) { throw new System.NotImplementedException(); }


		// RVA: 0x4AE70B0 Offset: 0x4AE70B0 VA: 0x4AE70B0
		public void InitAsTruncatedText(string line, int visibleChars) { throw new System.NotImplementedException(); }


		// RVA: 0x4AE74D0 Offset: 0x4AE74D0 VA: 0x4AE74D0
		private void SetExpanded(bool expanded) { throw new System.NotImplementedException(); }


		// RVA: 0x4AE75A0 Offset: 0x4AE75A0 VA: 0x4AE75A0
		public void SetFontSize(float size) { throw new System.NotImplementedException(); }


		// RVA: 0x4AE6FC0 Offset: 0x4AE6FC0 VA: 0x4AE6FC0
		private GameObject OverflowContentObject() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE7734 Offset: 0x4AE7734 VA: 0x4AE7734
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
