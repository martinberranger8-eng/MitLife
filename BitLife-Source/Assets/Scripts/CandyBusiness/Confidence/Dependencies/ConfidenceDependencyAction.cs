namespace CandyBusiness.Confidence.Dependencies
{
	public abstract class ConfidenceDependencyAction : IDisposable // TypeDefIndex: 9408
	{
		// Properties
		public abstract bool IsComplete { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 5
		public abstract bool get_IsComplete();

		// RVA: -1 Offset: -1 Slot: 6
		public abstract Awaitable WaitAsync(CancellationToken token);

		// RVA: 0x4B24824 Offset: 0x4B24824 VA: 0x4B24824 Slot: 7
		public virtual void Dispose() { throw new System.NotImplementedException(); }

		// RVA: 0x4B24828 Offset: 0x4B24828 VA: 0x4B24828
		protected void .ctor() { throw new System.NotImplementedException(); }
	}

}
