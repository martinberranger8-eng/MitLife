namespace Genesis.Telemetry
{
	public sealed class GenesisTelemetryRegistryEntry // TypeDefIndex: 6274
	{
		// Fields
		[CompilerGenerated]
		private readonly string <EventName>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly HashSet<string> <PropertyNames>k__BackingField; // 0x18
		[CompilerGenerated]
		private readonly Dictionary<string, string> <PropertyTypes>k__BackingField; // 0x20
		[CompilerGenerated]
		private readonly string <Cooldown>k__BackingField; // 0x28
		[CompilerGenerated]
		private readonly Nullable<DateTime> <ActiveFrom>k__BackingField; // 0x30
		[CompilerGenerated]
		private readonly Nullable<DateTime> <ActiveUntil>k__BackingField; // 0x40
		[CompilerGenerated]
		private readonly string <Owner>k__BackingField; // 0x50
		[CompilerGenerated]
		private readonly GenesisTelemetryStatus <Status>k__BackingField; // 0x58

		// Properties
		public string EventName { get; }
		public HashSet<string> PropertyNames { get; }
		public Dictionary<string, string> PropertyTypes { get; }
		public string Cooldown { get; }
		public Nullable<DateTime> ActiveFrom { get; }
		public Nullable<DateTime> ActiveUntil { get; }
		public string Owner { get; }
		public GenesisTelemetryStatus Status { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x45444E4 Offset: 0x45444E4 VA: 0x45444E4
		public string get_EventName() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x45444EC Offset: 0x45444EC VA: 0x45444EC
		public HashSet<string> get_PropertyNames() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x45444F4 Offset: 0x45444F4 VA: 0x45444F4
		public Dictionary<string, string> get_PropertyTypes() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x45444FC Offset: 0x45444FC VA: 0x45444FC
		public string get_Cooldown() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4544504 Offset: 0x4544504 VA: 0x4544504
		public Nullable<DateTime> get_ActiveFrom() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4544510 Offset: 0x4544510 VA: 0x4544510
		public Nullable<DateTime> get_ActiveUntil() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x454451C Offset: 0x454451C VA: 0x454451C
		public string get_Owner() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4544524 Offset: 0x4544524 VA: 0x4544524
		public GenesisTelemetryStatus get_Status() { throw new System.NotImplementedException(); }

		// RVA: 0x454452C Offset: 0x454452C VA: 0x454452C
		public void .ctor(string eventName, HashSet<string> propertyNames, string cooldown, Nullable<DateTime> activeFrom, Nullable<DateTime> activeUntil, string owner, GenesisTelemetryStatus status, Dictionary<string, string> propertyTypes) { throw new System.NotImplementedException(); }

		// RVA: 0x4544448 Offset: 0x4544448 VA: 0x4544448
		public string GetPropertyType(string propertyName) { throw new System.NotImplementedException(); }
	}

}
