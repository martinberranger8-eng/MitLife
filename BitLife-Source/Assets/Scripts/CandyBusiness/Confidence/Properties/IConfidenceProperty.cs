namespace CandyBusiness.Confidence.Properties
{
	public interface IConfidenceProperty // TypeDefIndex: 9402
	{
		// Properties
		public abstract string CacheKey { get; }
		public abstract object CacheValue { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract void Resolve(ConfidenceRuntime runtime);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract void Load(ConfidenceSnapshot snapshot);

		// RVA: -1 Offset: -1 Slot: 2
		public abstract string get_CacheKey();

		// RVA: -1 Offset: -1 Slot: 3
		public abstract object get_CacheValue();
	}

}
