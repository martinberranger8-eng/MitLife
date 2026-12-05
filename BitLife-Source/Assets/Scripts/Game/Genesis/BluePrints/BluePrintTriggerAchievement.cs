namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintTriggerAchievement : IBluePrint, ISuppressFollowUp // TypeDefIndex: 8306
	{
		// Fields
		private BluePrintData _data; // 0x10
		private string _id; // 0x18
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x20

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x495B8DC Offset: 0x495B8DC VA: 0x495B8DC Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x495B8E4 Offset: 0x495B8E4 VA: 0x495B8E4 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x495B8EC Offset: 0x495B8EC VA: 0x495B8EC Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x495B938 Offset: 0x495B938 VA: 0x495B938 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x495BC98 Offset: 0x495BC98 VA: 0x495BC98 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x495BCA0 Offset: 0x495BCA0 VA: 0x495BCA0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
