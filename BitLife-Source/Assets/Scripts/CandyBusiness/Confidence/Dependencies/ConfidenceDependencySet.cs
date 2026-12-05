namespace CandyBusiness.Confidence.Dependencies
{
	public sealed class ConfidenceDependencySet // TypeDefIndex: 9412
	{
		// Fields
		private readonly List<ConfidenceDependency> _dependencies; // 0x10

		// Properties
		public IReadOnlyList<ConfidenceDependency> Dependencies { get; }
		public bool AllComplete { get; }

		// Methods

		// RVA: 0x4B24C10 Offset: 0x4B24C10 VA: 0x4B24C10
		public IReadOnlyList<ConfidenceDependency> get_Dependencies() { throw new System.NotImplementedException(); }


		// RVA: 0x4B24C18 Offset: 0x4B24C18 VA: 0x4B24C18
		public bool get_AllComplete() { throw new System.NotImplementedException(); }


		// RVA: 0x4B249F8 Offset: 0x4B249F8 VA: 0x4B249F8
		public ConfidenceDependencySet Add(ConfidenceDependency dependency) { throw new System.NotImplementedException(); }


		[AsyncStateMachine(typeof(ConfidenceDependencySet.<WaitAllAsync>d__6))]
		// RVA: 0x4B19F74 Offset: 0x4B19F74 VA: 0x4B19F74
		public Awaitable WaitAllAsync(CancellationToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4B16B58 Offset: 0x4B16B58 VA: 0x4B16B58
		public void Dispose() { throw new System.NotImplementedException(); }


		// RVA: 0x4B24830 Offset: 0x4B24830 VA: 0x4B24830
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
