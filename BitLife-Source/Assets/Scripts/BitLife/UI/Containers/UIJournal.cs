namespace BitLife.UI.Containers
{
	public class UIJournal : MonoBehaviour // TypeDefIndex: 7226
	{
		// Fields
		private const float WIDTH_SPACE = 60;
		private const float REVEAL_DURATION_PART_A = 0.2;
		private const float REVEAL_DURATION_PART_B = 0.1;
		private const float HIDE_DURATION = 0.15;
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private CandyText journalLabel; // 0x28
		[SerializeField]
		private CandyText nameLabel; // 0x30
		[SerializeField]
		private CandyButton dismissButton; // 0x38
		[SerializeField]
		private CandyScroller logScroller; // 0x40
		[SerializeField]
		private RectTransform contentRect; // 0x48
		[SerializeField]
		private GameObject log; // 0x50
		[SerializeField]
		private CanvasGroup canvasGroup; // 0x58
		[SerializeField]
		private FadeCandyImage journalShade; // 0x60
		private List<string> ages; // 0x68
		private List<GameObject> entries; // 0x70
		private int currentAge; // 0x78
		private Grave _grave; // 0x80

		// Methods

		// RVA: 0x4847B18 Offset: 0x4847B18 VA: 0x4847B18
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4847B20 Offset: 0x4847B20 VA: 0x4847B20
		public void Setup(Grave grave) { throw new System.NotImplementedException(); }


		// RVA: 0x4847CB4 Offset: 0x4847CB4 VA: 0x4847CB4
		public void ConstructLog(ArrayList eventArray, ArrayList intraYearArray, int startAge = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4849360 Offset: 0x4849360 VA: 0x4849360
		private void Dismiss() { throw new System.NotImplementedException(); }


		// RVA: 0x4844BF0 Offset: 0x4844BF0 VA: 0x4844BF0
		public void RevealJournal(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x4849500 Offset: 0x4849500 VA: 0x4849500
		private IEnumerator RevealJournalAnimation(RectTransform rect) { throw new System.NotImplementedException(); }


		// RVA: 0x4849444 Offset: 0x4849444 VA: 0x4849444
		private IEnumerator FadeOutJournalAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x48494B0 Offset: 0x48494B0 VA: 0x48494B0
		private void SetJournalActiveInHierarchy(bool isActive) { throw new System.NotImplementedException(); }


		// RVA: 0x48494E4 Offset: 0x48494E4 VA: 0x48494E4
		private void SetCanvasGroupAlpha(float alpha) { throw new System.NotImplementedException(); }


		// RVA: 0x4847E2C Offset: 0x4847E2C VA: 0x4847E2C
		private void BuildAgeArray(int startAge, int eventCount, ArrayList intraYearArray) { throw new System.NotImplementedException(); }


		// RVA: 0x4848710 Offset: 0x4848710 VA: 0x4848710
		private void BuildLogEntries(int count, ArrayList eventArray) { throw new System.NotImplementedException(); }


		// RVA: 0x48495C4 Offset: 0x48495C4 VA: 0x48495C4
		private int GetFontSize() { throw new System.NotImplementedException(); }


		// RVA: 0x48495CC Offset: 0x48495CC VA: 0x48495CC
		private void AddEndSpace() { throw new System.NotImplementedException(); }


		// RVA: 0x4848DC0 Offset: 0x4848DC0 VA: 0x4848DC0
		private GameObject BuildLogEntryDisplayObject() { throw new System.NotImplementedException(); }


		// RVA: 0x4849250 Offset: 0x4849250 VA: 0x4849250
		private void SetupLogScroller(GameObject content) { throw new System.NotImplementedException(); }


		// RVA: 0x4849B8C Offset: 0x4849B8C VA: 0x4849B8C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
