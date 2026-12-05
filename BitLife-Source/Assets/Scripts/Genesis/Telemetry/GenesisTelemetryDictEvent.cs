namespace Genesis.Telemetry
{
	public sealed class GenesisTelemetryDictEvent : IGenesisTelemetryEvent, IGameTelemetryEvent // TypeDefIndex: 6260
	{
		// Fields
		private readonly Dictionary<string, string> _payload; // 0x10
		[CompilerGenerated]
		private readonly string <EventName>k__BackingField; // 0x18

		// Properties
		public string EventName { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x453E408 Offset: 0x453E408 VA: 0x453E408 Slot: 4
		public string get_EventName() { throw new System.NotImplementedException(); }


		// RVA: 0x453E410 Offset: 0x453E410 VA: 0x453E410
		public void .ctor(string eventName, Dictionary<string, string> payload) { throw new System.NotImplementedException(); }

		// RVA: 0x453E4EC Offset: 0x453E4EC VA: 0x453E4EC Slot: 5
		public Dictionary<string, string> GetData() { throw new System.NotImplementedException(); }

		// RVA: 0x453E56C Offset: 0x453E56C VA: 0x453E56C
		public Dictionary<string, object> GetDataCleverTap() { throw new System.NotImplementedException(); }

		// RVA: 0x453E73C Offset: 0x453E73C VA: 0x453E73C Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }
	}

}
