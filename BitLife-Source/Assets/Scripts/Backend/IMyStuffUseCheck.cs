namespace Backend
{
	public interface IMyStuffUseCheck // TypeDefIndex: 9583
	{
		// Properties
		public abstract StuffItem Item { get; set; }
		public abstract bool RequiresScenario { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract bool CanExecute();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract void PreDownload(Action<bool> callback);

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void ExecutePowerUp();

		// RVA: -1 Offset: -1 Slot: 3
		public abstract int GetLastIntResult();

		// RVA: -1 Offset: -1 Slot: 4
		public abstract StuffItem get_Item();

		// RVA: -1 Offset: -1 Slot: 5
		public abstract void set_Item(StuffItem value);

		// RVA: -1 Offset: -1 Slot: 6
		public abstract bool get_RequiresScenario();

		// RVA: -1 Offset: -1 Slot: 7
		public abstract string GetErrorMessage();
	}

}
