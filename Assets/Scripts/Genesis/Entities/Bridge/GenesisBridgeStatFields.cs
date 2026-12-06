namespace Genesis.Entities.Bridge
{
	internal static class GenesisBridgeStatFields // TypeDefIndex: 6722
	{
		// Fields
		internal const string RelationshipStrengthFieldKey = "herorelationshipstrength";
		private static readonly Dictionary<string, GenesisBridgeStatFields.StatNativeBinding> ByToken; // 0x0

		// Methods

		// RVA: 0x464F53C Offset: 0x464F53C VA: 0x464F53C
		private static void .cctor() { throw new System.NotImplementedException(); }

		// RVA: 0x464FE74 Offset: 0x464FE74 VA: 0x464FE74
		private static void RegisterImpact(string token, string nativeFieldKey, Func<SimPerson, float> read, bool canSet) { throw new System.NotImplementedException(); }

		// RVA: 0x4650028 Offset: 0x4650028 VA: 0x4650028
		private static void RegisterUnsupported(string token, string nativeFieldKey, Func<SimPerson, float> read) { throw new System.NotImplementedException(); }

		// RVA: 0x4650230 Offset: 0x4650230 VA: 0x4650230
		private static double ApplyNativeImpact(SimPerson person, string token, int score) { throw new System.NotImplementedException(); }

		// RVA: 0x46505A0 Offset: 0x46505A0 VA: 0x46505A0
		private static double ApplyNativeSet(SimPerson person, string token, int value) { throw new System.NotImplementedException(); }

		// RVA: 0x46504B0 Offset: 0x46504B0 VA: 0x46504B0
		private static double GetReadValue(string token, SimPerson person) { throw new System.NotImplementedException(); }

		// RVA: 0x4650178 Offset: 0x4650178 VA: 0x4650178
		private static void Register(GenesisBridgeStatFields.StatNativeBinding binding) { throw new System.NotImplementedException(); }

		// RVA: 0x464D928 Offset: 0x464D928 VA: 0x464D928
		internal static bool TryGet(string statToken, out GenesisBridgeStatFields.StatNativeBinding binding) { throw new System.NotImplementedException(); }
	}

}
