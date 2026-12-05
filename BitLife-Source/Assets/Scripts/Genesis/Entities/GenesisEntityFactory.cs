namespace Genesis.Entities
{
	public static class GenesisEntityFactory // TypeDefIndex: 6671
	{
		// Fields
		public const string MaritalInitializationProperty = "native_marital_initialization";
		public const string MaterializeMarital = "materialize";

		// Methods

		// RVA: 0x462C0B4 Offset: 0x462C0B4 VA: 0x462C0B4
		public static SimEntity CreateRandomNpc(string entityType, Nullable<int> overrideAge, Nullable<int> overrideGender, Dictionary<string, string> customProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x462E480 Offset: 0x462E480 VA: 0x462E480
		private static void MaterializeMaritalStatus(SimEntity entity, GenesisEntityDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x462CF64 Offset: 0x462CF64 VA: 0x462CF64
		private static int GetVoltronAppearanceGender(int gender) { throw new System.NotImplementedException(); }


		// RVA: 0x462E750 Offset: 0x462E750 VA: 0x462E750
		public static SimEntity CreateNpcFromPerson(string entityType, SimPerson source, Dictionary<string, string> customProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x462EAB4 Offset: 0x462EAB4 VA: 0x462EAB4
		public static SimEntity CreateAndRegisterRandomNpc(string entityType, Nullable<int> overrideAge, Nullable<int> overrideGender, Dictionary<string, string> customProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x462EC38 Offset: 0x462EC38 VA: 0x462EC38
		public static SimEntity CreateAndRegisterNpcFromPerson(string entityType, SimPerson source, Dictionary<string, string> customProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x462ED34 Offset: 0x462ED34 VA: 0x462ED34
		public static GenesisDataEntity CreateObjectEntity(string entityType, Dictionary<string, string> properties, string variantFilterKey, string variantFilterValue) { throw new System.NotImplementedException(); }


		// RVA: 0x462F720 Offset: 0x462F720 VA: 0x462F720
		internal static bool TryRedrawObjectProperty(GenesisDataEntity entity, string key, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x462F77C Offset: 0x462F77C VA: 0x462F77C
		internal static string DrawObjectPropertyValue(GenesisDataEntity entity, string key, ScenarioController controller, bool literalSourceOnly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x463079C Offset: 0x463079C VA: 0x463079C
		public static GenesisDataEntity CreateAndRegisterObjectEntity(string entityType, Dictionary<string, string> properties) { throw new System.NotImplementedException(); }


		// RVA: 0x462D250 Offset: 0x462D250 VA: 0x462D250
		internal static void ApplySubtypeToEntity(SimEntity entity, GenesisEntitySubtypeDefinition subtype) { throw new System.NotImplementedException(); }


		// RVA: 0x4630898 Offset: 0x4630898 VA: 0x4630898
		private static void ApplySubtypeAttributes(SimEntity entity, GenesisEntitySubtypeDefinition subtype) { throw new System.NotImplementedException(); }


		// RVA: 0x46311AC Offset: 0x46311AC VA: 0x46311AC
		private static void ApplySubtypeBinaryProperties(SimEntity entity, GenesisEntitySubtypeDefinition subtype) { throw new System.NotImplementedException(); }


		// RVA: 0x46313C8 Offset: 0x46313C8 VA: 0x46313C8
		private static void ApplySubtypeStringProperties(SimEntity entity, GenesisEntitySubtypeDefinition subtype) { throw new System.NotImplementedException(); }


		// RVA: 0x4631B24 Offset: 0x4631B24 VA: 0x4631B24
		private static void ApplySubtypeNumericProperties(SimEntity entity, GenesisEntitySubtypeDefinition subtype) { throw new System.NotImplementedException(); }


		// RVA: 0x46302C4 Offset: 0x46302C4 VA: 0x46302C4
		private static int DrawInclusiveSubtypeRange(int min, int max, string subtypeName, string propertyName) { throw new System.NotImplementedException(); }


		// RVA: 0x462F5EC Offset: 0x462F5EC VA: 0x462F5EC
		internal static void ApplyVariantToObjectEntity(GenesisDataEntity entity, GenesisEntitySubtypeDefinition variant) { throw new System.NotImplementedException(); }


		// RVA: 0x46320BC Offset: 0x46320BC VA: 0x46320BC
		private static void ApplyVariantBinaryProperties(GenesisDataEntity entity, GenesisEntitySubtypeDefinition variant) { throw new System.NotImplementedException(); }


		// RVA: 0x46322DC Offset: 0x46322DC VA: 0x46322DC
		private static void ApplyVariantStringProperties(GenesisDataEntity entity, GenesisEntitySubtypeDefinition variant) { throw new System.NotImplementedException(); }


		// RVA: 0x4632A40 Offset: 0x4632A40 VA: 0x4632A40
		private static void ApplyVariantNumericProperties(GenesisDataEntity entity, GenesisEntitySubtypeDefinition variant) { throw new System.NotImplementedException(); }


		// RVA: 0x4632C1C Offset: 0x4632C1C VA: 0x4632C1C
		private static void ApplyVariantAttributes(GenesisDataEntity entity, GenesisEntitySubtypeDefinition variant) { throw new System.NotImplementedException(); }

	}

}
