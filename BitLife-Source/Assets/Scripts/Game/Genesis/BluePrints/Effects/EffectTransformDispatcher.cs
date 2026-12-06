namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectTransformDispatcher // TypeDefIndex: 8364
	{
		// Fields
		public const string Verb = "transform";
		private const string AnimalMode = "animal";
		private const string RevertMode = "revert";

		// Methods

		// RVA: 0x49798BC Offset: 0x49798BC VA: 0x49798BC
		public static bool IsTransformVerb(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4979920 Offset: 0x4979920 VA: 0x4979920
		public static bool AdmitsTarget(EffectToken token, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4979F44 Offset: 0x4979F44 VA: 0x4979F44
		public static bool TryValidate(EffectToken token, EffectTarget target, out GenesisBridgeWriteSurface.WriteStatus status, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x497A0F8 Offset: 0x497A0F8 VA: 0x497A0F8
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, EffectTarget target, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x4979ABC Offset: 0x4979ABC VA: 0x4979ABC
		private static bool TryBindMode(EffectToken token, out string mode, out string error) { throw new System.NotImplementedException(); }

	}

}
