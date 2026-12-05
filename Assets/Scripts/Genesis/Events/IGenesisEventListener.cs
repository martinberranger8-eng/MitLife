namespace Genesis.Events
{
	public interface IGenesisEventListener // TypeDefIndex: 6646
	{
		// Properties
		public abstract string EventName { get; }
		public abstract int Priority { get; }
		public abstract string DedupKey { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract string get_EventName();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract int get_Priority();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract string get_DedupKey();

		// RVA: -1 Offset: -1 Slot: 3
		public abstract Scenario BuildListenerScenario(GenesisEventPayload payload);
	}

}
