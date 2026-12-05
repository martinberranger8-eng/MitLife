namespace Genesis.Entities
{
	[Serializable]
	public class GenesisEntityDefinition // TypeDefIndex: 6667
	{
		// Fields
		[SerializeField]
		private string _entityType; // 0x10
		[SerializeField]
		private string _kind; // 0x18
		[SerializeField]
		private int _autoFillMin; // 0x20
		[SerializeField]
		private string _deathScenarioFile; // 0x28
		[SerializeField]
		private int _deadRetentionYears; // 0x30
		[SerializeField]
		private int _minAge; // 0x34
		[SerializeField]
		private int _maxAge; // 0x38
		[SerializeField]
		private List<string> _defaultPropertyKeys; // 0x40
		[SerializeField]
		private List<string> _defaultPropertyValues; // 0x48
		private Dictionary<string, string> _defaultPropertyCache; // 0x50
		[SerializeField]
		private List<string> _ageUpResetPropertyKeys; // 0x58
		[SerializeField]
		private List<string> _ageUpResetPropertyValues; // 0x60
		private Dictionary<string, string> _ageUpResetPropertyCache; // 0x68
		[SerializeField]
		private List<string> _godModePropertyKeys; // 0x70
		[SerializeField]
		private List<string> _godModePropertyValues; // 0x78
		private Dictionary<string, string> _godModePropertyCache; // 0x80
		[SerializeField]
		private List<string> _genderKeys; // 0x88
		[SerializeField]
		private List<int> _genderWeights; // 0x90
		[SerializeField]
		private List<string> _namePoolFemale; // 0x98
		[SerializeField]
		private List<string> _namePoolMale; // 0xA0
		[SerializeField]
		private List<string> _namePoolOther; // 0xA8
		[SerializeField]
		private List<string> _skinToneFemale; // 0xB0
		[SerializeField]
		private List<string> _skinToneMale; // 0xB8
		[SerializeField]
		private List<string> _skinToneOther; // 0xC0
		[SerializeField]
		private bool _locationFollowsHero; // 0xC8
		[SerializeField]
		private string _displayStringUpper; // 0xD0
		[SerializeField]
		private string _displayStringLower; // 0xD8
		[SerializeField]
		private List<string> _maritalKeys; // 0xE0
		[SerializeField]
		private List<int> _maritalWeights; // 0xE8
		[SerializeField]
		private List<string> _childrenKeys; // 0xF0
		[SerializeField]
		private List<int> _childrenWeights; // 0xF8
		[SerializeField]
		private List<GenesisEntitySubtypeDefinition> _subtypes; // 0x100

		// Properties
		public string EntityType { get; set; }
		public string Kind { get; set; }
		public bool IsNpc { get; }
		public bool IsObject { get; }
		public int AutoFillMin { get; set; }
		public string DeathScenarioFile { get; set; }
		public int DeadRetentionYears { get; set; }
		public int MinAge { get; set; }
		public int MaxAge { get; set; }
		public int DefaultPropertyCount { get; }
		public bool LocationFollowsHero { get; set; }
		public string DisplayStringUpper { get; set; }
		public string DisplayStringLower { get; set; }
		public List<string> NamePoolFemale { get; }
		public List<string> NamePoolMale { get; }
		public List<string> NamePoolOther { get; }
		public List<string> SkinToneFemale { get; }
		public List<string> SkinToneMale { get; }
		public List<string> SkinToneOther { get; }
		public bool HasGenderWeights { get; }
		public List<GenesisEntitySubtypeDefinition> Subtypes { get; }
		public bool HasSubtypes { get; }

		// Methods

		// RVA: 0x4624588 Offset: 0x4624588 VA: 0x4624588
		public string get_EntityType() { throw new System.NotImplementedException(); }

		// RVA: 0x46245AC Offset: 0x46245AC VA: 0x46245AC
		public void set_EntityType(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x46245DC Offset: 0x46245DC VA: 0x46245DC
		public string get_Kind() { throw new System.NotImplementedException(); }

		// RVA: 0x4624600 Offset: 0x4624600 VA: 0x4624600
		public void set_Kind(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4624630 Offset: 0x4624630 VA: 0x4624630
		public bool get_IsNpc() { throw new System.NotImplementedException(); }

		// RVA: 0x462468C Offset: 0x462468C VA: 0x462468C
		public bool get_IsObject() { throw new System.NotImplementedException(); }

		// RVA: 0x46246E8 Offset: 0x46246E8 VA: 0x46246E8
		public int get_AutoFillMin() { throw new System.NotImplementedException(); }

		// RVA: 0x46246F0 Offset: 0x46246F0 VA: 0x46246F0
		public void set_AutoFillMin(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x46246FC Offset: 0x46246FC VA: 0x46246FC
		public string get_DeathScenarioFile() { throw new System.NotImplementedException(); }

		// RVA: 0x4624720 Offset: 0x4624720 VA: 0x4624720
		public void set_DeathScenarioFile(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4624750 Offset: 0x4624750 VA: 0x4624750
		public int get_DeadRetentionYears() { throw new System.NotImplementedException(); }

		// RVA: 0x4624758 Offset: 0x4624758 VA: 0x4624758
		public void set_DeadRetentionYears(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4624760 Offset: 0x4624760 VA: 0x4624760
		public int get_MinAge() { throw new System.NotImplementedException(); }

		// RVA: 0x4624768 Offset: 0x4624768 VA: 0x4624768
		public void set_MinAge(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4624770 Offset: 0x4624770 VA: 0x4624770
		public int get_MaxAge() { throw new System.NotImplementedException(); }

		// RVA: 0x4624778 Offset: 0x4624778 VA: 0x4624778
		public void set_MaxAge(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4624780 Offset: 0x4624780 VA: 0x4624780
		public Dictionary<string, string> GetDefaultProperties() { throw new System.NotImplementedException(); }

		// RVA: 0x4624A14 Offset: 0x4624A14 VA: 0x4624A14
		public void SetDefaultProperty(string key, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4624CC0 Offset: 0x4624CC0 VA: 0x4624CC0
		public string GetDefaultProperty(string key, string fallback = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4624D78 Offset: 0x4624D78 VA: 0x4624D78
		public bool HasDefaultProperty(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4624E1C Offset: 0x4624E1C VA: 0x4624E1C
		public int get_DefaultPropertyCount() { throw new System.NotImplementedException(); }

		// RVA: 0x4624EAC Offset: 0x4624EAC VA: 0x4624EAC
		public Dictionary<string, string> GetAgeUpResetProperties() { throw new System.NotImplementedException(); }

		// RVA: 0x4625140 Offset: 0x4625140 VA: 0x4625140
		public void SetAgeUpResetProperty(string key, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x46253EC Offset: 0x46253EC VA: 0x46253EC
		public Dictionary<string, string> GetGodModeProperties() { throw new System.NotImplementedException(); }

		// RVA: 0x4625680 Offset: 0x4625680 VA: 0x4625680
		public void SetGodModeProperty(string key, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4625964 Offset: 0x4625964 VA: 0x4625964
		public bool get_LocationFollowsHero() { throw new System.NotImplementedException(); }

		// RVA: 0x462596C Offset: 0x462596C VA: 0x462596C
		public void set_LocationFollowsHero(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x4625974 Offset: 0x4625974 VA: 0x4625974
		public string get_DisplayStringUpper() { throw new System.NotImplementedException(); }

		// RVA: 0x4625998 Offset: 0x4625998 VA: 0x4625998
		public void set_DisplayStringUpper(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x46259A0 Offset: 0x46259A0 VA: 0x46259A0
		public string get_DisplayStringLower() { throw new System.NotImplementedException(); }

		// RVA: 0x46259C4 Offset: 0x46259C4 VA: 0x46259C4
		public void set_DisplayStringLower(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x46259CC Offset: 0x46259CC VA: 0x46259CC
		public List<string> get_NamePoolFemale() { throw new System.NotImplementedException(); }

		// RVA: 0x4625A5C Offset: 0x4625A5C VA: 0x4625A5C
		public List<string> get_NamePoolMale() { throw new System.NotImplementedException(); }

		// RVA: 0x4625AEC Offset: 0x4625AEC VA: 0x4625AEC
		public List<string> get_NamePoolOther() { throw new System.NotImplementedException(); }

		// RVA: 0x4625B7C Offset: 0x4625B7C VA: 0x4625B7C
		public List<string> get_SkinToneFemale() { throw new System.NotImplementedException(); }

		// RVA: 0x4625C0C Offset: 0x4625C0C VA: 0x4625C0C
		public List<string> get_SkinToneMale() { throw new System.NotImplementedException(); }

		// RVA: 0x4625C9C Offset: 0x4625C9C VA: 0x4625C9C
		public List<string> get_SkinToneOther() { throw new System.NotImplementedException(); }

		// RVA: 0x4625D2C Offset: 0x4625D2C VA: 0x4625D2C
		public bool get_HasGenderWeights() { throw new System.NotImplementedException(); }

		// RVA: 0x4625DC4 Offset: 0x4625DC4 VA: 0x4625DC4
		public void SetGenderWeights(List<string> keys, List<int> weights) { throw new System.NotImplementedException(); }

		// RVA: 0x4625EB0 Offset: 0x4625EB0 VA: 0x4625EB0
		public void SetMaritalStatusWeights(List<string> keys, List<int> weights) { throw new System.NotImplementedException(); }

		// RVA: 0x4625F9C Offset: 0x4625F9C VA: 0x4625F9C
		public void SetNumChildrenWeights(List<string> keys, List<int> weights) { throw new System.NotImplementedException(); }

		// RVA: 0x4626088 Offset: 0x4626088 VA: 0x4626088
		public int SelectWeightedGender() { throw new System.NotImplementedException(); }

		// RVA: 0x46263AC Offset: 0x46263AC VA: 0x46263AC
		public string SelectNameFromPool(int gender) { throw new System.NotImplementedException(); }

		// RVA: 0x46264DC Offset: 0x46264DC VA: 0x46264DC
		public string SelectWeightedMaritalStatus() { throw new System.NotImplementedException(); }

		// RVA: 0x4626710 Offset: 0x4626710 VA: 0x4626710
		public string SelectWeightedNumChildren() { throw new System.NotImplementedException(); }

		// RVA: 0x46264E4 Offset: 0x46264E4 VA: 0x46264E4
		private string SelectWeightedFromParallel(List<string> keys, List<int> weights) { throw new System.NotImplementedException(); }

		// RVA: 0x4626718 Offset: 0x4626718 VA: 0x4626718
		public List<GenesisEntitySubtypeDefinition> get_Subtypes() { throw new System.NotImplementedException(); }

		// RVA: 0x46267A8 Offset: 0x46267A8 VA: 0x46267A8
		public bool get_HasSubtypes() { throw new System.NotImplementedException(); }

		// RVA: 0x4626840 Offset: 0x4626840 VA: 0x4626840
		public GenesisEntitySubtypeDefinition SelectRandomSubtype() { throw new System.NotImplementedException(); }

		// RVA: 0x46269B8 Offset: 0x46269B8 VA: 0x46269B8
		public GenesisEntitySubtypeDefinition SelectRandomSubtype(string propertyKey, string expectedValue) { throw new System.NotImplementedException(); }

		// RVA: 0x4626848 Offset: 0x4626848 VA: 0x4626848
		private static GenesisEntitySubtypeDefinition SelectWeightedSubtype(List<GenesisEntitySubtypeDefinition> candidates) { throw new System.NotImplementedException(); }

		// RVA: 0x4626B3C Offset: 0x4626B3C VA: 0x4626B3C Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }

		// RVA: 0x4626D24 Offset: 0x4626D24 VA: 0x4626D24
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
