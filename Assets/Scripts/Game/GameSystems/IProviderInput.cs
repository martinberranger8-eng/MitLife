namespace Game.GameSystems
{
	public interface IProviderInput // TypeDefIndex: 9012
	{
		// Properties
		public abstract DataLoadStatus LoadStatus { get; }
		public abstract string LoadMessage { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract bool TryApply(string json);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract DataLoadStatus get_LoadStatus();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract string get_LoadMessage();
	}

}
