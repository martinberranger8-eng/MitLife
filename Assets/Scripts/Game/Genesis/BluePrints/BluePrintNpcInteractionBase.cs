namespace Game.Genesis.BluePrints
{
	public abstract class BluePrintNpcInteractionBase : IBluePrint // TypeDefIndex: 8263
	{
		// Fields
		protected readonly ScenarioController _controller; // 0x10
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x18

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x494C5B4 Offset: 0x494C5B4 VA: 0x494C5B4 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x494C5BC Offset: 0x494C5BC VA: 0x494C5BC Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }

		// RVA: 0x493F990 Offset: 0x493F990 VA: 0x493F990
		protected void .ctor(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x494C5C4 Offset: 0x494C5C4 VA: 0x494C5C4 Slot: 9
		public virtual void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		// RVA: 0x493FA54 Offset: 0x493FA54 VA: 0x493FA54
		protected SimPerson GetTargetNpc() { throw new System.NotImplementedException(); }

		// RVA: 0x49405F0 Offset: 0x49405F0 VA: 0x49405F0
		protected bool IsAbandonedChild(SimPerson person) { throw new System.NotImplementedException(); }

		// RVA: 0x4940270 Offset: 0x4940270 VA: 0x4940270
		protected static bool IsUnattachedEntity(SimPerson person) { throw new System.NotImplementedException(); }

		// RVA: 0x4940304 Offset: 0x4940304 VA: 0x4940304
		protected Scenario ObserveNativeScenario(SimPerson person, string action, Scenario scenario) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1 Slot: 10
		public abstract bool ConditionSelected();

		// RVA: -1 Offset: -1 Slot: 11
		public abstract Scenario GetNextScenario(string followupScenario);
	}

}
