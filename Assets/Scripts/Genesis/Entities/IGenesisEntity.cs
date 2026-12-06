namespace Genesis.Entities
{
	public interface IGenesisEntity // TypeDefIndex: 6691
	{
		// Properties
		public abstract string EntityType { get; }
		public abstract bool IsAlive { get; }
		public abstract string EntityId { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract string get_EntityType();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract string GetName();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract string GetPronoun(int pronounType);

		// RVA: -1 Offset: -1 Slot: 3
		public abstract float GetCondition();

		// RVA: -1 Offset: -1 Slot: 4
		public abstract string GetEmoji();

		// RVA: -1 Offset: -1 Slot: 5
		public abstract void IncrementAge();

		// RVA: -1 Offset: -1 Slot: 6
		public abstract void Die();

		// RVA: -1 Offset: -1 Slot: 7
		public abstract bool get_IsAlive();

		// RVA: -1 Offset: -1 Slot: 8
		public abstract int GetAge();

		// RVA: -1 Offset: -1 Slot: 9
		public abstract int GetYearsSinceDeath();

		// RVA: -1 Offset: -1 Slot: 10
		public abstract string get_EntityId();
	}

}
