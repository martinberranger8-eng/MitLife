namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectShieldDispatcher // TypeDefIndex: 8350
	{
		// Fields
		public const string Verb = "shield";
		private const string OneShotMode = "one_shot";
		private const int ShieldArmed = 1;

		// Methods

		// RVA: 0x49744AC Offset: 0x49744AC VA: 0x49744AC
		public static bool IsShieldVerb(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4974510 Offset: 0x4974510 VA: 0x4974510
		public static bool AdmitsTarget(EffectToken token, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4974948 Offset: 0x4974948 VA: 0x4974948
		public static bool TryValidate(EffectToken token, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x497494C Offset: 0x497494C VA: 0x497494C
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x4974650 Offset: 0x4974650 VA: 0x4974650
		private static bool TryBindModeArg(EffectToken token, out string error) { throw new System.NotImplementedException(); }

	}

}
