namespace Game.Genesis.BluePrints
{
	public class BluePrintDefendLawsuit : IBluePrint // TypeDefIndex: 8233
	{
		// Fields
		private int _intValue; // 0x10
		private string _stringValue; // 0x18
		private float _floatValue; // 0x20
		private string _reason; // 0x28
		private string _who; // 0x30
		private float _damages; // 0x38
		private string _endFlow; // 0x40
		private BluePrintData _data; // 0x48
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x50

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x493A110 Offset: 0x493A110 VA: 0x493A110 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x493A118 Offset: 0x493A118 VA: 0x493A118 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x493A120 Offset: 0x493A120 VA: 0x493A120 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x493A208 Offset: 0x493A208 VA: 0x493A208 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x493A210 Offset: 0x493A210 VA: 0x493A210 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x493A2BC Offset: 0x493A2BC VA: 0x493A2BC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
