namespace Game.Genesis.BluePrints
{
	public class BluePrintAddToGfcCollection : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8314
	{
		// Fields
		private string _containerId; // 0x10
		private string _collectionName; // 0x18
		private string _entityOperand; // 0x20
		private BluePrintData _data; // 0x28
		private bool _parsed; // 0x30
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x34

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public string ContainerId { get; }
		public string CollectionName { get; }
		public string EntityType { get; }
		public string EntityOperand { get; }
		public bool Parsed { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x495D320 Offset: 0x495D320 VA: 0x495D320 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x495D328 Offset: 0x495D328 VA: 0x495D328 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x495D330 Offset: 0x495D330 VA: 0x495D330 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x495D59C Offset: 0x495D59C VA: 0x495D59C Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x495E1DC Offset: 0x495E1DC VA: 0x495E1DC Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x495E03C Offset: 0x495E03C VA: 0x495E03C
		private string ResolveEntityOperand(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495E118 Offset: 0x495E118 VA: 0x495E118
		private static bool ContainsResolutionSyntax(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495E114 Offset: 0x495E114 VA: 0x495E114
		private static bool ContainsUnresolvedSyntax(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495E1E4 Offset: 0x495E1E4 VA: 0x495E1E4
		public string get_ContainerId() { throw new System.NotImplementedException(); }


		// RVA: 0x495E1EC Offset: 0x495E1EC VA: 0x495E1EC
		public string get_CollectionName() { throw new System.NotImplementedException(); }


		// RVA: 0x495E1F4 Offset: 0x495E1F4 VA: 0x495E1F4
		public string get_EntityType() { throw new System.NotImplementedException(); }


		// RVA: 0x495E1FC Offset: 0x495E1FC VA: 0x495E1FC
		public string get_EntityOperand() { throw new System.NotImplementedException(); }


		// RVA: 0x495E204 Offset: 0x495E204 VA: 0x495E204
		public bool get_Parsed() { throw new System.NotImplementedException(); }


		// RVA: 0x495E20C Offset: 0x495E20C VA: 0x495E20C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
