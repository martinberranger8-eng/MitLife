namespace Genesis.Controllers
{
	public class ScenarioAction // TypeDefIndex: 6825
	{
		// Fields
		[ThreadStatic]
		private static ScenarioBase _executingSourceScenario; // 0x80000000
		private ScenarioBase _sourceScenario; // 0x10
		private ScenarioDefinitionModel _model; // 0x18
		[CompilerGenerated]
		private List<ScenarioCondition> <ConditionList>k__BackingField; // 0x20
		[CompilerGenerated]
		private int <Index>k__BackingField; // 0x28
		[CompilerGenerated]
		private bool <PreAction>k__BackingField; // 0x2C
		[CompilerGenerated]
		private AdvancedLogicBlock <AdvancedLogic>k__BackingField; // 0x30

		// Properties
		internal static ScenarioBase ExecutingSourceScenario { get; }
		public List<ScenarioCondition> ConditionList { get; set; }
		public int Index { get; set; }
		public bool PreAction { get; set; }
		public AdvancedLogicBlock AdvancedLogic { get; set; }

		// Methods

		// RVA: 0x4686F10 Offset: 0x4686F10 VA: 0x4686F10
		internal static ScenarioBase get_ExecutingSourceScenario() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4686F5C Offset: 0x4686F5C VA: 0x4686F5C
		public List<ScenarioCondition> get_ConditionList() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4686F64 Offset: 0x4686F64 VA: 0x4686F64
		public void set_ConditionList(List<ScenarioCondition> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4686F6C Offset: 0x4686F6C VA: 0x4686F6C
		public int get_Index() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4686F74 Offset: 0x4686F74 VA: 0x4686F74
		public void set_Index(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4686F7C Offset: 0x4686F7C VA: 0x4686F7C
		public bool get_PreAction() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4686F84 Offset: 0x4686F84 VA: 0x4686F84
		public void set_PreAction(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4686F8C Offset: 0x4686F8C VA: 0x4686F8C
		public AdvancedLogicBlock get_AdvancedLogic() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4686F94 Offset: 0x4686F94 VA: 0x4686F94
		public void set_AdvancedLogic(AdvancedLogicBlock value) { throw new System.NotImplementedException(); }


		// RVA: 0x4686F9C Offset: 0x4686F9C VA: 0x4686F9C
		public bool Run(ScenarioBase sourceScenario, ScenarioDefinitionModel model, ScenarioFieldsModel data) { throw new System.NotImplementedException(); }


		// RVA: 0x46870B0 Offset: 0x46870B0 VA: 0x46870B0
		private bool RunCore(ScenarioBase sourceScenario, ScenarioDefinitionModel model, ScenarioFieldsModel data) { throw new System.NotImplementedException(); }


		// RVA: 0x4687500 Offset: 0x4687500 VA: 0x4687500
		private bool RunAdvancedLogic(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x46880AC Offset: 0x46880AC VA: 0x46880AC
		private bool TrySetupRoute(string routeTo, string scenarioFile, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x468819C Offset: 0x468819C VA: 0x468819C
		private void CommitOncePerCardRoute() { throw new System.NotImplementedException(); }


		// RVA: 0x46876B0 Offset: 0x46876B0 VA: 0x46876B0
		private bool SetupCondition(ScenarioCondition condition, Scenario nextScenario, ScenarioController controller, IBluePrint executedBlueprint) { throw new System.NotImplementedException(); }


		// RVA: 0x46881D8 Offset: 0x46881D8 VA: 0x46881D8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
