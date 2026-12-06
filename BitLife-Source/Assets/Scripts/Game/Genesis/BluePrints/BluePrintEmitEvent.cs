namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintEmitEvent : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8235
	{
		// Fields
		private BluePrintData _data; // 0x10
		private string _eventName; // 0x18
		private string _payload; // 0x20
		private bool _valid; // 0x28
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x2C

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public bool IsValid { get; }
		public string EventName { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x493A48C Offset: 0x493A48C VA: 0x493A48C Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x493A494 Offset: 0x493A494 VA: 0x493A494 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x493A49C Offset: 0x493A49C VA: 0x493A49C
		public bool get_IsValid() { throw new System.NotImplementedException(); }


		// RVA: 0x493A4A4 Offset: 0x493A4A4 VA: 0x493A4A4
		public string get_EventName() { throw new System.NotImplementedException(); }


		// RVA: 0x493A4AC Offset: 0x493A4AC VA: 0x493A4AC Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x493A970 Offset: 0x493A970 VA: 0x493A970 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x493A978 Offset: 0x493A978 VA: 0x493A978 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x493A8A8 Offset: 0x493A8A8 VA: 0x493A8A8
		private void Warn(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x493ADC8 Offset: 0x493ADC8 VA: 0x493ADC8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
