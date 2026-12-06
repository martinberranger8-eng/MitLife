namespace Game.Genesis.BluePrints
{
	public class BluePrintAssignEntity : IBluePrint, ISuppressFollowUp // TypeDefIndex: 8315
	{
		// Fields
		private string _containerId; // 0x10
		private string _collectionName; // 0x18
		private string _targetEntityId; // 0x20
		private string _flagProperty; // 0x28
		private BluePrintData _data; // 0x30
		private bool _parsed; // 0x38
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x3C

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public string ContainerId { get; }
		public string CollectionName { get; }
		public string TargetEntityId { get; }
		public string FlagProperty { get; }
		public bool Parsed { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x495E214 Offset: 0x495E214 VA: 0x495E214 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x495E21C Offset: 0x495E21C VA: 0x495E21C Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x495E224 Offset: 0x495E224 VA: 0x495E224 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x495E4F4 Offset: 0x495E4F4 VA: 0x495E4F4 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x495F120 Offset: 0x495F120 VA: 0x495F120 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x495EE6C Offset: 0x495EE6C VA: 0x495EE6C
		private void WriteFlag(IGenesisEntity entity, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495ED94 Offset: 0x495ED94 VA: 0x495ED94
		private string ResolveTargetId(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495F128 Offset: 0x495F128 VA: 0x495F128
		public string get_ContainerId() { throw new System.NotImplementedException(); }


		// RVA: 0x495F130 Offset: 0x495F130 VA: 0x495F130
		public string get_CollectionName() { throw new System.NotImplementedException(); }


		// RVA: 0x495F138 Offset: 0x495F138 VA: 0x495F138
		public string get_TargetEntityId() { throw new System.NotImplementedException(); }


		// RVA: 0x495F140 Offset: 0x495F140 VA: 0x495F140
		public string get_FlagProperty() { throw new System.NotImplementedException(); }


		// RVA: 0x495F148 Offset: 0x495F148 VA: 0x495F148
		public bool get_Parsed() { throw new System.NotImplementedException(); }


		// RVA: 0x495F150 Offset: 0x495F150 VA: 0x495F150
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
