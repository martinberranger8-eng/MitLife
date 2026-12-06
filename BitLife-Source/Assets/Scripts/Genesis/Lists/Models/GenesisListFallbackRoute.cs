namespace Genesis.Lists.Models
{
	public sealed class GenesisListFallbackRoute : IEquatable<GenesisListFallbackRoute> // TypeDefIndex: 6375
	{
		// Fields
		[CompilerGenerated]
		private GenesisListFallbackRouteType <RouteType>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <ListID>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <ScenarioID>k__BackingField; // 0x20
		[CompilerGenerated]
		private string <ScenarioFile>k__BackingField; // 0x28
		[CompilerGenerated]
		private List<string> <EntityTypes>k__BackingField; // 0x30

		// Properties
		[JsonConverter(typeof(StringEnumConverter))]
		public GenesisListFallbackRouteType RouteType { get; set; }
		public string ListID { get; set; }
		public string ScenarioID { get; set; }
		public string ScenarioFile { get; set; }
		public List<string> EntityTypes { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x45714CC Offset: 0x45714CC VA: 0x45714CC
		public GenesisListFallbackRouteType get_RouteType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45714D4 Offset: 0x45714D4 VA: 0x45714D4
		public void set_RouteType(GenesisListFallbackRouteType value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45714DC Offset: 0x45714DC VA: 0x45714DC
		public string get_ListID() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45714E4 Offset: 0x45714E4 VA: 0x45714E4
		public void set_ListID(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45714EC Offset: 0x45714EC VA: 0x45714EC
		public string get_ScenarioID() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45714F4 Offset: 0x45714F4 VA: 0x45714F4
		public void set_ScenarioID(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45714FC Offset: 0x45714FC VA: 0x45714FC
		public string get_ScenarioFile() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571504 Offset: 0x4571504 VA: 0x4571504
		public void set_ScenarioFile(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x457150C Offset: 0x457150C VA: 0x457150C
		public List<string> get_EntityTypes() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571514 Offset: 0x4571514 VA: 0x4571514
		public void set_EntityTypes(List<string> value) { throw new System.NotImplementedException(); }


		// RVA: 0x457151C Offset: 0x457151C VA: 0x457151C
		public bool MatchesEntityType(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x4570EB8 Offset: 0x4570EB8 VA: 0x4570EB8
		public static bool TryCreateFromLegacy(string legacyValue, out GenesisListFallbackRoute route, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x457142C Offset: 0x457142C VA: 0x457142C Slot: 4
		public bool Equals(GenesisListFallbackRoute other) { throw new System.NotImplementedException(); }


		// RVA: 0x4571630 Offset: 0x4571630 VA: 0x4571630 Slot: 0
		public override bool Equals(object obj) { throw new System.NotImplementedException(); }

		// RVA: 0x4571710 Offset: 0x4571710 VA: 0x4571710 Slot: 2
		public override int GetHashCode() { throw new System.NotImplementedException(); }

		// RVA: 0x4571628 Offset: 0x4571628 VA: 0x4571628
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
