namespace Genesis.Controllers
{
	public class ScenarioCSVData // TypeDefIndex: 6819
	{
		// Fields
		[CompilerGenerated]
		private string[] <Lines>k__BackingField; // 0x10
		[CompilerGenerated]
		private Dictionary<string, string[]> <IDToData>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <EntryID>k__BackingField; // 0x20
		[CompilerGenerated]
		private Action<string, Scenario> <GiveItemAction>k__BackingField; // 0x28
		[CompilerGenerated]
		private bool <IsDesignerFormat>k__BackingField; // 0x30

		// Properties
		public string[] Lines { get; set; }
		public Dictionary<string, string[]> IDToData { get; set; }
		public string EntryID { get; set; }
		public Action<string, Scenario> GiveItemAction { get; set; }
		public bool IsDesignerFormat { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4684E2C Offset: 0x4684E2C VA: 0x4684E2C
		public string[] get_Lines() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4684E34 Offset: 0x4684E34 VA: 0x4684E34
		public void set_Lines(string[] value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4684E3C Offset: 0x4684E3C VA: 0x4684E3C
		public Dictionary<string, string[]> get_IDToData() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4684E44 Offset: 0x4684E44 VA: 0x4684E44
		public void set_IDToData(Dictionary<string, string[]> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4684E4C Offset: 0x4684E4C VA: 0x4684E4C
		public string get_EntryID() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4684E54 Offset: 0x4684E54 VA: 0x4684E54
		public void set_EntryID(string value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4684E5C Offset: 0x4684E5C VA: 0x4684E5C
		public Action<string, Scenario> get_GiveItemAction() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4684E64 Offset: 0x4684E64 VA: 0x4684E64
		public void set_GiveItemAction(Action<string, Scenario> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4684E6C Offset: 0x4684E6C VA: 0x4684E6C
		public bool get_IsDesignerFormat() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4684E74 Offset: 0x4684E74 VA: 0x4684E74
		public void set_IsDesignerFormat(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x4684E7C Offset: 0x4684E7C VA: 0x4684E7C
		internal bool HasSameAuthoredProgram(ScenarioCSVData other) { throw new System.NotImplementedException(); }

		// RVA: 0x4685234 Offset: 0x4685234 VA: 0x4685234
		internal bool HasSameAuthoredText(string text) { throw new System.NotImplementedException(); }

		// RVA: 0x4685164 Offset: 0x4685164 VA: 0x4685164
		private static bool SameCells(string[] current, string[] candidate) { throw new System.NotImplementedException(); }

		// RVA: 0x4683BE4 Offset: 0x4683BE4 VA: 0x4683BE4
		public void .ctor(string text, Action<string, Scenario> giveItemAction, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4685938 Offset: 0x4685938 VA: 0x4685938
		private static bool TryEvaluateEntryFilterExpression(string filterCell, ScenarioController controller, out bool eligible) { throw new System.NotImplementedException(); }
	}

}
