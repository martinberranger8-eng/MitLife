namespace Genesis.Entities
{
	[Serializable]
	public class GenesisEntitySubtypeDefinition // TypeDefIndex: 6676
	{
		// Fields
		[SerializeField]
		private string _subtypeName; // 0x10
		[SerializeField]
		private int _weight; // 0x18
		[SerializeField]
		private string _filter; // 0x20
		[SerializeField]
		private List<string> _attributeKeys; // 0x28
		[SerializeField]
		private List<int> _attributeMinValues; // 0x30
		[SerializeField]
		private List<int> _attributeMaxValues; // 0x38
		[SerializeField]
		private List<string> _binaryPropertyKeys; // 0x40
		[SerializeField]
		private List<int> _binaryPropertyWeightTrue; // 0x48
		[SerializeField]
		private List<int> _binaryPropertyWeightFalse; // 0x50
		[SerializeField]
		private List<string> _stringPropertyKeys; // 0x58
		[SerializeField]
		private List<string> _stringPropertyValues; // 0x60
		[SerializeField]
		private List<int> _stringPropertyWeights; // 0x68
		[SerializeField]
		private List<string> _numericPropertyKeys; // 0x70
		[SerializeField]
		private List<int> _numericPropertyMinValues; // 0x78
		[SerializeField]
		private List<int> _numericPropertyMaxValues; // 0x80
		[SerializeField]
		private string _heroRelationshipType; // 0x88
		[SerializeField]
		private int _heroRelationshipMin; // 0x90
		[SerializeField]
		private int _heroRelationshipMax; // 0x94
		[SerializeField]
		private string _deathScenarioId; // 0x98
		[SerializeField]
		private int _ageupHeroRelationshipMin; // 0xA0
		[SerializeField]
		private int _ageupHeroRelationshipMax; // 0xA4
		[SerializeField]
		private List<string> _ageupAttributeKeys; // 0xA8
		[SerializeField]
		private List<int> _ageupAttributeMinValues; // 0xB0
		[SerializeField]
		private List<int> _ageupAttributeMaxValues; // 0xB8
		[SerializeField]
		private List<string> _ageupNumericKeys; // 0xC0
		[SerializeField]
		private List<int> _ageupNumericMinValues; // 0xC8
		[SerializeField]
		private List<int> _ageupNumericMaxValues; // 0xD0

		// Properties
		public string Filter { get; set; }
		public string SubtypeName { get; set; }
		public int Weight { get; set; }
		public string HeroRelationshipType { get; set; }
		public int HeroRelationshipMin { get; set; }
		public int HeroRelationshipMax { get; set; }
		public string DeathScenarioId { get; set; }
		public int AttributeCount { get; }
		public int BinaryPropertyCount { get; }
		public int StringPropertyCount { get; }
		public int NumericPropertyCount { get; }
		public bool HasAgeUpConfig { get; }
		public int AgeUpHeroRelationshipMin { get; set; }
		public int AgeUpHeroRelationshipMax { get; set; }
		public int AgeUpAttributeCount { get; }
		public int AgeUpNumericCount { get; }

		// Methods

		// RVA: 0x4636F90 Offset: 0x4636F90 VA: 0x4636F90
		public string get_Filter() { throw new System.NotImplementedException(); }


		// RVA: 0x4636FB4 Offset: 0x4636FB4 VA: 0x4636FB4
		public void set_Filter(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x46302A0 Offset: 0x46302A0 VA: 0x46302A0
		public string get_SubtypeName() { throw new System.NotImplementedException(); }


		// RVA: 0x4636FE4 Offset: 0x4636FE4 VA: 0x4636FE4
		public void set_SubtypeName(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4637014 Offset: 0x4637014 VA: 0x4637014
		public int get_Weight() { throw new System.NotImplementedException(); }


		// RVA: 0x463701C Offset: 0x463701C VA: 0x463701C
		public void set_Weight(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4631CFC Offset: 0x4631CFC VA: 0x4631CFC
		public string get_HeroRelationshipType() { throw new System.NotImplementedException(); }


		// RVA: 0x463702C Offset: 0x463702C VA: 0x463702C
		public void set_HeroRelationshipType(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x463705C Offset: 0x463705C VA: 0x463705C
		public int get_HeroRelationshipMin() { throw new System.NotImplementedException(); }


		// RVA: 0x4637064 Offset: 0x4637064 VA: 0x4637064
		public void set_HeroRelationshipMin(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x463706C Offset: 0x463706C VA: 0x463706C
		public int get_HeroRelationshipMax() { throw new System.NotImplementedException(); }


		// RVA: 0x4637074 Offset: 0x4637074 VA: 0x4637074
		public void set_HeroRelationshipMax(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4631D20 Offset: 0x4631D20 VA: 0x4631D20
		public string get_DeathScenarioId() { throw new System.NotImplementedException(); }


		// RVA: 0x463707C Offset: 0x463707C VA: 0x463707C
		public void set_DeathScenarioId(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4631E70 Offset: 0x4631E70 VA: 0x4631E70
		public int get_AttributeCount() { throw new System.NotImplementedException(); }


		// RVA: 0x46370AC Offset: 0x46370AC VA: 0x46370AC
		public void AddAttributeRange(string attributeKey, int min, int max) { throw new System.NotImplementedException(); }


		// RVA: 0x4631D44 Offset: 0x4631D44 VA: 0x4631D44
		public string GetAttributeKey(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4631DA8 Offset: 0x4631DA8 VA: 0x4631DA8
		public int GetAttributeMin(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4631E0C Offset: 0x4631E0C VA: 0x4631E0C
		public int GetAttributeMax(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x463202C Offset: 0x463202C VA: 0x463202C
		public int get_BinaryPropertyCount() { throw new System.NotImplementedException(); }


		// RVA: 0x463731C Offset: 0x463731C VA: 0x463731C
		public void AddBinaryProperty(string key, int weightTrue, int weightFalse) { throw new System.NotImplementedException(); }


		// RVA: 0x4631F00 Offset: 0x4631F00 VA: 0x4631F00
		public string GetBinaryPropertyKey(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4631F64 Offset: 0x4631F64 VA: 0x4631F64
		public int GetBinaryPropertyWeightTrue(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4631FC8 Offset: 0x4631FC8 VA: 0x4631FC8
		public int GetBinaryPropertyWeightFalse(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x46306A8 Offset: 0x46306A8 VA: 0x46306A8
		public int get_StringPropertyCount() { throw new System.NotImplementedException(); }


		// RVA: 0x463758C Offset: 0x463758C VA: 0x463758C
		public void AddStringProperty(string key, string value, int weight) { throw new System.NotImplementedException(); }


		// RVA: 0x46305E0 Offset: 0x46305E0 VA: 0x46305E0
		public string GetStringPropertyKey(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4630738 Offset: 0x4630738 VA: 0x4630738
		public string GetStringPropertyValue(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4630644 Offset: 0x4630644 VA: 0x4630644
		public int GetStringPropertyWeight(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x463781C Offset: 0x463781C VA: 0x463781C
		public bool HasStringPropertyValue(string key, string expectedValue) { throw new System.NotImplementedException(); }


		// RVA: 0x4630550 Offset: 0x4630550 VA: 0x4630550
		public int get_NumericPropertyCount() { throw new System.NotImplementedException(); }


		// RVA: 0x46379D0 Offset: 0x46379D0 VA: 0x46379D0
		public void AddNumericProperty(string key, int min, int max) { throw new System.NotImplementedException(); }


		// RVA: 0x4630174 Offset: 0x4630174 VA: 0x4630174
		public string GetNumericPropertyKey(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x46301D8 Offset: 0x46301D8 VA: 0x46301D8
		public int GetNumericPropertyMin(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x463023C Offset: 0x463023C VA: 0x463023C
		public int GetNumericPropertyMax(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4637C40 Offset: 0x4637C40 VA: 0x4637C40
		public bool get_HasAgeUpConfig() { throw new System.NotImplementedException(); }


		// RVA: 0x4637CF4 Offset: 0x4637CF4 VA: 0x4637CF4
		public int get_AgeUpHeroRelationshipMin() { throw new System.NotImplementedException(); }


		// RVA: 0x4637CFC Offset: 0x4637CFC VA: 0x4637CFC
		public void set_AgeUpHeroRelationshipMin(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4637D04 Offset: 0x4637D04 VA: 0x4637D04
		public int get_AgeUpHeroRelationshipMax() { throw new System.NotImplementedException(); }


		// RVA: 0x4637D0C Offset: 0x4637D0C VA: 0x4637D0C
		public void set_AgeUpHeroRelationshipMax(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4637D14 Offset: 0x4637D14 VA: 0x4637D14
		public int get_AgeUpAttributeCount() { throw new System.NotImplementedException(); }


		// RVA: 0x4637DA4 Offset: 0x4637DA4 VA: 0x4637DA4
		public void AddAgeUpAttributeRange(string attributeKey, int min, int max) { throw new System.NotImplementedException(); }


		// RVA: 0x4638014 Offset: 0x4638014 VA: 0x4638014
		public string GetAgeUpAttributeKey(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4638078 Offset: 0x4638078 VA: 0x4638078
		public int GetAgeUpAttributeMin(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x46380DC Offset: 0x46380DC VA: 0x46380DC
		public int GetAgeUpAttributeMax(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4638140 Offset: 0x4638140 VA: 0x4638140
		public int get_AgeUpNumericCount() { throw new System.NotImplementedException(); }


		// RVA: 0x46381D0 Offset: 0x46381D0 VA: 0x46381D0
		public void AddAgeUpNumericRange(string key, int min, int max) { throw new System.NotImplementedException(); }


		// RVA: 0x4638440 Offset: 0x4638440 VA: 0x4638440
		public string GetAgeUpNumericKey(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x46384A4 Offset: 0x46384A4 VA: 0x46384A4
		public int GetAgeUpNumericMin(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4638508 Offset: 0x4638508 VA: 0x4638508
		public int GetAgeUpNumericMax(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x463856C Offset: 0x463856C VA: 0x463856C Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }

		// RVA: 0x4638688 Offset: 0x4638688 VA: 0x4638688
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
