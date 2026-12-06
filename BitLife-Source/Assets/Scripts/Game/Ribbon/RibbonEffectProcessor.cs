namespace Game.Ribbon
{
	public static class RibbonEffectProcessor // TypeDefIndex: 8824
	{
		// Fields
		private static readonly Dictionary<string, Func<float, float, float, float>> ModifierOperations; // 0x0
		private static readonly Dictionary<string, Func<float, float>> ClampOperations; // 0x8

		// Methods

		// RVA: 0x4A3D890 Offset: 0x4A3D890 VA: 0x4A3D890
		public static float ApplyModifier(string modifierType, float currentValue, float modifierValue, float denominator) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4D118 Offset: 0x4A4D118 VA: 0x4A4D118
		public static bool IsNeutral(string modifierType, float modifierValue) { throw new System.NotImplementedException(); }


		// RVA: 0x4A3D978 Offset: 0x4A3D978 VA: 0x4A3D978
		public static float ClampValue(string modifierType, float value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A54C40 Offset: 0x4A54C40 VA: 0x4A54C40
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
