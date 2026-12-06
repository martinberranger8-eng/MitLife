namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectSpawnLoverDispatcher // TypeDefIndex: 8351
	{
		// Fields
		public const string Verb = "spawn_lover";

		// Methods

		// RVA: 0x4974AE4 Offset: 0x4974AE4 VA: 0x4974AE4
		public static bool IsSpawnLoverVerb(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4974B48 Offset: 0x4974B48 VA: 0x4974B48
		public static bool IsTargetSingle(EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x4974BE4 Offset: 0x4974BE4 VA: 0x4974BE4
		public static bool IsPersonSingle(SimPerson person, GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x4974D40 Offset: 0x4974D40 VA: 0x4974D40
		public static bool TryValidate(EffectToken token, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4974D64 Offset: 0x4974D64 VA: 0x4974D64
		public static bool TryValidate(EffectToken token, EffectTarget target, out GenesisBridgeWriteSurface.WriteStatus status, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4975148 Offset: 0x4975148 VA: 0x4975148
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, EffectTarget target) { throw new System.NotImplementedException(); }

	}

}
