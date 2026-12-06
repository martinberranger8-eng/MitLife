namespace Game.Genesis.BluePrints
{
	public class BluePrintCreateTransientObject : IBluePrint // TypeDefIndex: 8304
	{
		// Fields
		private string _entityType; // 0x10
		private string _filterKey; // 0x18
		private string _filterValue; // 0x20
		private Dictionary<string, string> _properties; // 0x28
		private BluePrintData _data; // 0x30
		private bool _parsed; // 0x38
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x3C

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x495ABE4 Offset: 0x495ABE4 VA: 0x495ABE4 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x495ABEC Offset: 0x495ABEC VA: 0x495ABEC Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x495ABF4 Offset: 0x495ABF4 VA: 0x495ABF4 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x495AF9C Offset: 0x495AF9C VA: 0x495AF9C Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x495B59C Offset: 0x495B59C VA: 0x495B59C Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x495B424 Offset: 0x495B424 VA: 0x495B424
		private string Resolve(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495B4D8 Offset: 0x495B4D8 VA: 0x495B4D8
		private static bool ContainsUnresolved(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495B5A4 Offset: 0x495B5A4 VA: 0x495B5A4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
