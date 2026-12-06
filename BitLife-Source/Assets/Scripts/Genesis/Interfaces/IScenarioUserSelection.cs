namespace Genesis.Interfaces
{
	public interface IScenarioUserSelection // TypeDefIndex: 6398
	{
		// Properties
		public abstract int originalIndex { get; }
		public abstract int choiceIndex { get; }
		public abstract ScenarioChoice SelectedChoice { get; }
		public abstract string[] InputValues { get; }
		public abstract string[] DropdownValues { get; }
		public abstract float[] SliderValues { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract int get_originalIndex();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract int get_choiceIndex();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract ScenarioChoice get_SelectedChoice();

		// RVA: -1 Offset: -1 Slot: 3
		public abstract string[] get_InputValues();

		// RVA: -1 Offset: -1 Slot: 4
		public abstract string[] get_DropdownValues();

		// RVA: -1 Offset: -1 Slot: 5
		public abstract float[] get_SliderValues();
	}

}
