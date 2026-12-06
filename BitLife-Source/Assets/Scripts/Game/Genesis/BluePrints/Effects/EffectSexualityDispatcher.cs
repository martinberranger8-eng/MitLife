namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectSexualityDispatcher // TypeDefIndex: 8349
	{
		// Fields
		public const string Verb = "sexuality";
		public const string InitializeMode = "initialize_from_attraction";
		private const string RotateMode = "rotate";
		private const string RandomOtherMode = "random_other";

		// Methods

		// RVA: 0x49739E8 Offset: 0x49739E8 VA: 0x49739E8
		public static bool IsSexualityVerb(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4973A4C Offset: 0x4973A4C VA: 0x4973A4C
		public static bool TryValidate(EffectToken token, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4974130 Offset: 0x4974130 VA: 0x4974130
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, EffectTarget target, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x4973D18 Offset: 0x4973D18 VA: 0x4973D18
		private static bool TryBindModeArg(EffectToken token, out string error) { throw new System.NotImplementedException(); }

	}

}
