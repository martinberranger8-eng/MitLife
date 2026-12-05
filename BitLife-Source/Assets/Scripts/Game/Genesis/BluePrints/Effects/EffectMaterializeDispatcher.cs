namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectMaterializeDispatcher // TypeDefIndex: 8344
	{
		// Fields
		public const string Verb = "materialize";
		private const string AssetVehicle = "vehicle";
		private const string AssetHouse = "house";
		private const string AssetVehicleOrHouse = "vehicle_or_house";

		// Methods

		// RVA: 0x4971C58 Offset: 0x4971C58 VA: 0x4971C58
		public static bool IsMaterializeVerb(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4971CBC Offset: 0x4971CBC VA: 0x4971CBC
		public static bool TryValidate(EffectToken token, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4972198 Offset: 0x4972198 VA: 0x4972198
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, EffectTarget target, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x4972604 Offset: 0x4972604 VA: 0x4972604
		private static void CopyInto(MaterializeReport native, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x4971E74 Offset: 0x4971E74 VA: 0x4971E74
		private static bool TryBindAssetArg(EffectToken token, out string asset, out string error) { throw new System.NotImplementedException(); }

	}

}
