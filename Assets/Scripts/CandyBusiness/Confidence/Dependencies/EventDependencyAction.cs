namespace CandyBusiness.Confidence.Dependencies
{
	public sealed class EventDependencyAction<T> : ConfidenceDependencyAction // TypeDefIndex: 9419
	{
		// Fields
		private readonly Func<bool> _alreadyDone; // 0x0
		private readonly Action<Action<T>> _unsubscribe; // 0x0
		private readonly Action<T> _handler; // 0x0
		private readonly TaskCompletionSource<bool> _tcs; // 0x0
		private bool _complete; // 0x0

		// Properties
		public override bool IsComplete { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 5
		public override bool get_IsComplete() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x641B118 Offset: 0x641B118 VA: 0x641B118
		|-EventDependencyAction<object>.get_IsComplete
		|
		|-RVA: 0x641B430 Offset: 0x641B430 VA: 0x641B430
		|-EventDependencyAction<__Il2CppFullySharedGenericType>.get_IsComplete
		*/

		// RVA: -1 Offset: -1
		public void .ctor(Action<Action<T>> subscribe, Action<Action<T>> unsubscribe, Func<bool> alreadyDone) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x641B148 Offset: 0x641B148 VA: 0x641B148
		|-EventDependencyAction<object>..ctor
		|
		|-RVA: 0x641B460 Offset: 0x641B460 VA: 0x641B460
		|-EventDependencyAction<__Il2CppFullySharedGenericType>..ctor
		*/

		// RVA: -1 Offset: -1
		private void OnFired(T _) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x641B2C0 Offset: 0x641B2C0 VA: 0x641B2C0
		|-EventDependencyAction<object>.OnFired
		|
		|-RVA: 0x641B62C Offset: 0x641B62C VA: 0x641B62C
		|-EventDependencyAction<__Il2CppFullySharedGenericType>.OnFired
		*/

		[AsyncStateMachine(typeof(EventDependencyAction.<WaitAsync>d__9<T>))]
		// RVA: -1 Offset: -1 Slot: 6
		public override Awaitable WaitAsync(CancellationToken token) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x641B334 Offset: 0x641B334 VA: 0x641B334
		|-EventDependencyAction<object>.WaitAsync
		|
		|-RVA: 0x641B6A0 Offset: 0x641B6A0 VA: 0x641B6A0
		|-EventDependencyAction<__Il2CppFullySharedGenericType>.WaitAsync
		*/

		// RVA: -1 Offset: -1 Slot: 7
		public override void Dispose() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x641B3BC Offset: 0x641B3BC VA: 0x641B3BC
		|-EventDependencyAction<object>.Dispose
		|
		|-RVA: 0x641B72C Offset: 0x641B72C VA: 0x641B72C
		|-EventDependencyAction<__Il2CppFullySharedGenericType>.Dispose
		*/
	}

}
