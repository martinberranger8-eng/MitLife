namespace CandyBusiness.Confidence.Dependencies
{
	public sealed class ConfidenceDependency : IDisposable // TypeDefIndex: 9407
	{
		// Fields
		private readonly ConfidenceDependencyAction _action; // 0x10
		private readonly int _timeoutMilliseconds; // 0x18
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; // 0x20
		[CompilerGenerated]
		private readonly DependencyMode <Mode>k__BackingField; // 0x28
		[CompilerGenerated]
		private bool <TimedOut>k__BackingField; // 0x2C

		// Properties
		public string Name { get; }
		public DependencyMode Mode { get; }
		public bool TimedOut { get; set; }
		public bool IsComplete { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B2393C Offset: 0x4B2393C VA: 0x4B2393C
		public string get_Name() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B23944 Offset: 0x4B23944 VA: 0x4B23944
		public DependencyMode get_Mode() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B2394C Offset: 0x4B2394C VA: 0x4B2394C
		public bool get_TimedOut() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B23954 Offset: 0x4B23954 VA: 0x4B23954
		private void set_TimedOut(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B2395C Offset: 0x4B2395C VA: 0x4B2395C
		public bool get_IsComplete() { throw new System.NotImplementedException(); }


		// RVA: 0x4B239CC Offset: 0x4B239CC VA: 0x4B239CC
		public void .ctor(string name, ConfidenceDependencyAction action, float timeoutSeconds, DependencyMode mode = 0) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(ConfidenceDependency.<WaitAsync>d__15))]
		// RVA: 0x4B23B1C Offset: 0x4B23B1C VA: 0x4B23B1C
		public Awaitable WaitAsync(CancellationToken token) { throw new System.NotImplementedException(); }


		[AsyncStateMachine(typeof(ConfidenceDependency.<AsTask>d__16))]
		// RVA: 0x4B23BBC Offset: 0x4B23BBC VA: 0x4B23BBC
		private static Task AsTask(Awaitable awaitable) { throw new System.NotImplementedException(); }


		// RVA: 0x4B23C84 Offset: 0x4B23C84 VA: 0x4B23C84 Slot: 4
		public void Dispose() { throw new System.NotImplementedException(); }

	}

}
