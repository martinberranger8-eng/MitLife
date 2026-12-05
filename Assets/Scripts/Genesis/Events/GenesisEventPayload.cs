namespace Genesis.Events
{
	public struct GenesisEventPayload // TypeDefIndex: 6645
	{
		// Fields
		[CompilerGenerated]
		private readonly string <EventName>k__BackingField; // 0x0
		[CompilerGenerated]
		private readonly string <Value>k__BackingField; // 0x8
		[CompilerGenerated]
		private readonly GenesisConfirmedMurderReceipt <MurderReceipt>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly ScenarioController <OriginController>k__BackingField; // 0x18
		[CompilerGenerated]
		private readonly Life <OriginLife>k__BackingField; // 0x20

		// Properties
		public string EventName { get; }
		public string Value { get; }
		public GenesisConfirmedMurderReceipt MurderReceipt { get; }
		internal ScenarioController OriginController { get; }
		internal Life OriginLife { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x461C5C8 Offset: 0x461C5C8 VA: 0x461C5C8
		public string get_EventName() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x461C5D0 Offset: 0x461C5D0 VA: 0x461C5D0
		public string get_Value() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x461C5D8 Offset: 0x461C5D8 VA: 0x461C5D8
		public GenesisConfirmedMurderReceipt get_MurderReceipt() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x461C5E0 Offset: 0x461C5E0 VA: 0x461C5E0
		internal ScenarioController get_OriginController() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x461C5E8 Offset: 0x461C5E8 VA: 0x461C5E8
		internal Life get_OriginLife() { throw new System.NotImplementedException(); }

		// RVA: 0x461C5F0 Offset: 0x461C5F0 VA: 0x461C5F0
		public void .ctor(string eventName, string value, GenesisConfirmedMurderReceipt murderReceipt) { throw new System.NotImplementedException(); }

		// RVA: 0x461C624 Offset: 0x461C624 VA: 0x461C624
		private void .ctor(GenesisEventPayload payload, ScenarioController origin, Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x461C63C Offset: 0x461C63C VA: 0x461C63C
		internal GenesisEventPayload WithOrigin(ScenarioController origin) { throw new System.NotImplementedException(); }
	}

}
