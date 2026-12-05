namespace CandyBusiness.Confidence.Dependencies
{
	public sealed class PollDependencyAction : ConfidenceDependencyAction // TypeDefIndex: 9421
	{
		// Fields
		private readonly Func<bool> _predicate; // 0x10
		private readonly int _pollMilliseconds; // 0x18

		// Properties
		public override bool IsComplete { get; }

		// Methods

		// RVA: 0x4B26164 Offset: 0x4B26164 VA: 0x4B26164 Slot: 5
		public override bool get_IsComplete() { throw new System.NotImplementedException(); }

		// RVA: 0x4B248B0 Offset: 0x4B248B0 VA: 0x4B248B0
		public void .ctor(Func<bool> predicate, float pollSeconds = 0.25) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(PollDependencyAction.<WaitAsync>d__5))]
		// RVA: 0x4B26184 Offset: 0x4B26184 VA: 0x4B26184 Slot: 6
		public override Awaitable WaitAsync(CancellationToken token) { throw new System.NotImplementedException(); }
	}

}
