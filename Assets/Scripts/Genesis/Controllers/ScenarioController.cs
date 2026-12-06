namespace Genesis.Controllers
{
	public class ScenarioController // TypeDefIndex: 6817
	{
		// Fields
		private ScenarioCSVData _csvData; // 0x10
		private GenesisMemory _memory; // 0x18
		private BracketParser _parser; // 0x20
		public List<List<GenesisContent>> SelectedContent; // 0x28

		// Properties
		public ScenarioCSVData CsvData { get; }
		public GenesisMemory GenesisMemory { get; }
		public BracketParser Parser { get; }

		// Methods

		// RVA: 0x4683448 Offset: 0x4683448 VA: 0x4683448
		public ScenarioCSVData get_CsvData() { throw new System.NotImplementedException(); }

		// RVA: 0x4683450 Offset: 0x4683450 VA: 0x4683450
		internal void PublishCsvDataDuringLoad(ScenarioCSVData csvData) { throw new System.NotImplementedException(); }

		// RVA: 0x4683458 Offset: 0x4683458 VA: 0x4683458
		public GenesisMemory get_GenesisMemory() { throw new System.NotImplementedException(); }

		// RVA: 0x4683460 Offset: 0x4683460 VA: 0x4683460
		public BracketParser get_Parser() { throw new System.NotImplementedException(); }

		// RVA: 0x4683468 Offset: 0x4683468 VA: 0x4683468
		public void .ctor(Dictionary<string, object> dataSource) { throw new System.NotImplementedException(); }

		// RVA: 0x4683560 Offset: 0x4683560 VA: 0x4683560
		public static List<string> SplitBluePrintChain(string scenarioId) { throw new System.NotImplementedException(); }

		// RVA: 0x46837F0 Offset: 0x46837F0 VA: 0x46837F0
		public static bool ChainContainsAbortOnFailureBlueprint(string scenarioId, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4683AF0 Offset: 0x4683AF0 VA: 0x4683AF0
		public void LoadAndShowScenario(string csvContent, bool show, Action<string, Scenario> giveItemAction) { throw new System.NotImplementedException(); }

		// RVA: 0x4684B54 Offset: 0x4684B54 VA: 0x4684B54
		internal ScenarioController CreateEventDeliveryController() { throw new System.NotImplementedException(); }

		// RVA: 0x4684C54 Offset: 0x4684C54 VA: 0x4684C54
		internal ScenarioController CreateResourceRoutingController() { throw new System.NotImplementedException(); }

		// RVA: 0x468497C Offset: 0x468497C VA: 0x468497C
		public Scenario LoadScenario(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x4684D6C Offset: 0x4684D6C VA: 0x4684D6C
		public string GetScenarioIdForFilter(GENESIS_FILTER filter) { throw new System.NotImplementedException(); }
	}

}
