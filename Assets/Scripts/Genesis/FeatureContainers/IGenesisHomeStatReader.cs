namespace Genesis.FeatureContainers
{
	public interface IGenesisHomeStatReader // TypeDefIndex: 6620
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract bool TryReadPercent(string containerId, string property, out int value);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract bool TryReadBool(string containerId, string property, out bool value);
	}

}
