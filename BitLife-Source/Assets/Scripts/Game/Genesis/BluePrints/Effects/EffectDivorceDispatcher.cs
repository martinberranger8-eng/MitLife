namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectDivorceDispatcher // TypeDefIndex: 8342
	{
		// Fields
		public const string Verb = "divorce";
		private const string TargetMode = "target";

		// Methods

		// RVA: 0x496FD8C Offset: 0x496FD8C VA: 0x496FD8C
		public static bool IsDivorceVerb(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x496FDF0 Offset: 0x496FDF0 VA: 0x496FDF0
		public static bool AdmitsTarget(EffectToken token, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x497029C Offset: 0x497029C VA: 0x497029C
		public static bool TryValidate(EffectToken token, EffectTarget target, out GenesisBridgeWriteSurface.WriteStatus status, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x49704E8 Offset: 0x49704E8 VA: 0x49704E8
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, EffectTarget target, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x4970424 Offset: 0x4970424 VA: 0x4970424
		private static void ResolveAnchor(EffectTarget target, out SimPerson anchor, out GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x496FF94 Offset: 0x496FF94 VA: 0x496FF94
		private static bool TryBindModeArg(EffectToken token, out string error) { throw new System.NotImplementedException(); }

	}

}
