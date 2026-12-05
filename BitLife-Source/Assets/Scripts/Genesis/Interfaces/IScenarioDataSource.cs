namespace Genesis.Interfaces
{
	public interface IScenarioDataSource // TypeDefIndex: 6396
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract bool AreChoicesRandomized();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract bool IsFeedbackScenario();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract string GenerateExteriorTitle();

		// RVA: -1 Offset: -1 Slot: 3
		public abstract string GenerateTitle();

		// RVA: -1 Offset: -1 Slot: 4
		public abstract string GenerateBody();

		// RVA: -1 Offset: -1 Slot: 5
		public abstract ScenarioChoice[] GenerateScenarioChoices();

		// RVA: -1 Offset: -1 Slot: 6
		public abstract IScenarioDataSource GetNextDataSourceForUserSelection(IScenarioUserSelection userSelection);
	}

}
