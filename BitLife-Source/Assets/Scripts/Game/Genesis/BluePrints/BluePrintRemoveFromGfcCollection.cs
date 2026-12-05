namespace Game.Genesis.BluePrints
{
	public class BluePrintRemoveFromGfcCollection : IBluePrint, ISuppressFollowUp // TypeDefIndex: 8335
	{
		// Fields
		private string _containerId; // 0x10
		private string _collectionName; // 0x18
		private string _entityId; // 0x20
		private BluePrintData _data; // 0x28
		private bool _parsed; // 0x30
		private bool _ifPresent; // 0x31
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x34

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public string ContainerId { get; }
		public string CollectionName { get; }
		public string EntityId { get; }
		public bool Parsed { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x496B568 Offset: 0x496B568 VA: 0x496B568 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x496B570 Offset: 0x496B570 VA: 0x496B570 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x496B578 Offset: 0x496B578 VA: 0x496B578 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x496B850 Offset: 0x496B850 VA: 0x496B850 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x496C348 Offset: 0x496C348 VA: 0x496C348 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x496C270 Offset: 0x496C270 VA: 0x496C270
		private string ResolveEntityId(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x496C350 Offset: 0x496C350 VA: 0x496C350
		public string get_ContainerId() { throw new System.NotImplementedException(); }


		// RVA: 0x496C358 Offset: 0x496C358 VA: 0x496C358
		public string get_CollectionName() { throw new System.NotImplementedException(); }


		// RVA: 0x496C360 Offset: 0x496C360 VA: 0x496C360
		public string get_EntityId() { throw new System.NotImplementedException(); }


		// RVA: 0x496C368 Offset: 0x496C368 VA: 0x496C368
		public bool get_Parsed() { throw new System.NotImplementedException(); }


		// RVA: 0x496C370 Offset: 0x496C370 VA: 0x496C370
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
