namespace Game.Genesis.BluePrints
{
	public interface IBluePrint // TypeDefIndex: 8307
	{
		// Properties
		public abstract BluePrintType BluePrintType { get; set; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract void Setup(BluePrintData data);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract BluePrintType get_BluePrintType();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void set_BluePrintType(BluePrintType value);

		// RVA: -1 Offset: -1 Slot: 3
		public abstract bool ConditionSelected();

		// RVA: -1 Offset: -1 Slot: 4
		public abstract Scenario GetNextScenario(string followupScenario);
	}

}
