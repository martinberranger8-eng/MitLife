namespace Genesis.Services
{
	public interface IGenesisOwnedNativeScenario // TypeDefIndex: 6399
	{
		// Properties
		public abstract bool RequiresOriginalScenarioOwner { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract bool get_RequiresOriginalScenarioOwner();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract bool IsOriginalScenarioActionAvailable(Nullable<int> choiceIndex);
	}

}
