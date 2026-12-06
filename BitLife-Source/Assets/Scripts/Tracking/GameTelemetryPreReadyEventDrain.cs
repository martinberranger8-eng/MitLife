namespace Tracking
{
	public sealed class GameTelemetryPreReadyEventDrain // TypeDefIndex: 9162
	{
		// Fields
		private readonly Queue<IGameTelemetryEvent> _pendingEvents; // 0x10
		private bool _drainStarted; // 0x18

		// Properties
		public int PendingCount { get; }

		// Methods

		// RVA: 0x4AC3C40 Offset: 0x4AC3C40 VA: 0x4AC3C40
		public int get_PendingCount() { throw new System.NotImplementedException(); }


		// RVA: 0x4AB26B4 Offset: 0x4AB26B4 VA: 0x4AB26B4
		public void Enqueue(IGameTelemetryEvent telemetryEvent) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB5908 Offset: 0x4AB5908 VA: 0x4AB5908
		public bool TryBeginDrain() { throw new System.NotImplementedException(); }


		// RVA: 0x4AB272C Offset: 0x4AB272C VA: 0x4AB272C
		public void DispatchReadyEvent(IGameTelemetryEvent telemetryEvent, Action<IGameTelemetryEvent> dispatchEvent) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB5978 Offset: 0x4AB5978 VA: 0x4AB5978
		public IEnumerator Drain(Action<IGameTelemetryEvent> dispatchEvent, Func<IEnumerator> waitOneSecond) { throw new System.NotImplementedException(); }


		// RVA: 0x4AB5058 Offset: 0x4AB5058 VA: 0x4AB5058
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
