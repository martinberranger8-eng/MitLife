namespace BitLife.UI.Containers
{
	public class UIGravestone : MonoBehaviour // TypeDefIndex: 7221
	{
		// Fields
		private const float TABLE_VERTICAL_INSET = 0;
		private const float TABLE_HORIZONTAL_INSET = 60;
		private const float SHOW_DURATION = 0.2;
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private CandyImage background; // 0x28
		[SerializeField]
		private CandyButton dismiss; // 0x30
		[SerializeField]
		private CandyImage sash; // 0x38
		[SerializeField]
		private CandyButton shareButton; // 0x40
		[SerializeField]
		private CandyButton bulldozeButton; // 0x48
		[SerializeField]
		private CandyText name; // 0x50
		[SerializeField]
		private CandyText date; // 0x58
		[SerializeField]
		private CandyScroller scroller; // 0x60
		[SerializeField]
		private CandyTable table; // 0x68
		[SerializeField]
		private GameObject tableToObitSpace; // 0x70
		[SerializeField]
		private CandyText obituary; // 0x78
		[SerializeField]
		private GameObject obitToBarSpace; // 0x80
		[SerializeField]
		private UIScenarioBarGraphs barGraphs; // 0x88
		[SerializeField]
		private CandyButton journalButton; // 0x90
		[SerializeField]
		private CandyImage grass; // 0x98
		[SerializeField]
		private RectTransform contentRect; // 0xA0
		public Grave data; // 0xA8
		private Color fontColor; // 0xB0

		// Methods

		// RVA: 0x484290C Offset: 0x484290C VA: 0x484290C
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4842914 Offset: 0x4842914 VA: 0x4842914
		public void SetupGravestone(Grave data, bool doesIncludeJournal, bool doesIncludeBulldozer) { throw new System.NotImplementedException(); }


		// RVA: 0x4843424 Offset: 0x4843424 VA: 0x4843424
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x4843428 Offset: 0x4843428 VA: 0x4843428
		private List<TranslationEntry> GetTranslationEntries(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x48432C8 Offset: 0x48432C8 VA: 0x48432C8
		private void SetupHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x484325C Offset: 0x484325C VA: 0x484325C
		public void SetupDeathLog(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x4844294 Offset: 0x4844294 VA: 0x4844294
		private void SetupBarGraphs(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x4844310 Offset: 0x4844310 VA: 0x4844310
		private void SetupBarGraphsFromScratch(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x4844180 Offset: 0x4844180 VA: 0x4844180
		private void SetupObituary(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x4843564 Offset: 0x4843564 VA: 0x4843564
		private void SetupTable(Grave data) { throw new System.NotImplementedException(); }


		// RVA: 0x4844ABC Offset: 0x4844ABC VA: 0x4844ABC
		public void OpenJournal() { throw new System.NotImplementedException(); }


		// RVA: 0x4844CCC Offset: 0x4844CCC VA: 0x4844CCC
		public void ExitGrave() { throw new System.NotImplementedException(); }


		// RVA: 0x4844DB8 Offset: 0x4844DB8 VA: 0x4844DB8
		public void Share() { throw new System.NotImplementedException(); }


		// RVA: 0x4844DBC Offset: 0x4844DBC VA: 0x4844DBC
		public void Bulldoze() { throw new System.NotImplementedException(); }


		// RVA: 0x4844F24 Offset: 0x4844F24 VA: 0x4844F24
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4844F38 Offset: 0x4844F38 VA: 0x4844F38
		private void <Bulldoze>b__35_0(int index) { throw new System.NotImplementedException(); }

	}

}
