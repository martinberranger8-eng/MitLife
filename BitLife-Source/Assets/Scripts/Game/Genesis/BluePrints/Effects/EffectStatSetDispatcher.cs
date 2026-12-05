namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectStatSetDispatcher // TypeDefIndex: 8356
	{
		// Fields
		private const string AppearanceStat = "appearance";
		private const string FertilityStat = "fertility";
		private const string RelationshipStat = "relationship";
		private const int BarrenFertilityValue = 0;
		private const int RelationshipMaxValue = 100;
		private const int AppearanceMin = 0;
		private const int AppearanceMax = 100;
		private const string BarrenPermanentQualifier = "permanent";
		private const string RelationshipMaxMode = "relationship_max";
		private static readonly Dictionary<string, EffectStatSetDispatcher.StatSetBinding> StatSetVerbs; // 0x0

		// Properties
		private static GenesisEntityContainer Container { get; }
		private static GenesisPersonBridgeStore Store { get; }

		// Methods

		// RVA: 0x4975EFC Offset: 0x4975EFC VA: 0x4975EFC
		private static GenesisEntityContainer get_Container() { throw new System.NotImplementedException(); }


		// RVA: 0x4975F68 Offset: 0x4975F68 VA: 0x4975F68
		private static GenesisPersonBridgeStore get_Store() { throw new System.NotImplementedException(); }


		// RVA: 0x4975FD4 Offset: 0x4975FD4 VA: 0x4975FD4
		public static bool IsStatSetVerb(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x497623C Offset: 0x497623C VA: 0x497623C
		public static bool TryValidate(EffectToken token, IGenesisEntity focus, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x49767C4 Offset: 0x49767C4 VA: 0x49767C4
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, IGenesisEntity focus) { throw new System.NotImplementedException(); }


		// RVA: 0x497641C Offset: 0x497641C VA: 0x497641C
		private static string ValidateTarget(EffectTargetClass targetClass, IGenesisEntity focus) { throw new System.NotImplementedException(); }


		// RVA: 0x4976904 Offset: 0x4976904 VA: 0x4976904
		private static bool IsHeroFocus(IGenesisEntity focus) { throw new System.NotImplementedException(); }


		// RVA: 0x49769C8 Offset: 0x49769C8 VA: 0x49769C8
		private static bool IsLivingPersonFocus(IGenesisEntity focus) { throw new System.NotImplementedException(); }


		// RVA: 0x49760D0 Offset: 0x49760D0 VA: 0x49760D0
		private static bool IsRelationshipMaxMode(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4976AD8 Offset: 0x4976AD8 VA: 0x4976AD8
		private static string TryBindLooksValue(EffectToken token, out int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4976D78 Offset: 0x4976D78 VA: 0x4976D78
		private static string ValidateBarrenArgs(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x4976F88 Offset: 0x4976F88 VA: 0x4976F88
		private static string ValidateRelationshipMaxArgs(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x497700C Offset: 0x497700C VA: 0x497700C
		private static GenesisBridgeWriteSurface.WriteResult SetStat(IGenesisEntity focus, string statToken, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4977208 Offset: 0x4977208 VA: 0x4977208
		public static bool TryValidate(EffectToken token, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4977418 Offset: 0x4977418 VA: 0x4977418
		public static GenesisBridgeWriteSurface.WriteResult Execute(EffectToken token, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x497762C Offset: 0x497762C VA: 0x497762C
		private static GenesisBridgeWriteSurface.WriteResult SetStatOnHero(EffectTarget target, string statToken, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4977774 Offset: 0x4977774 VA: 0x4977774
		private static GenesisBridgeWriteSurface.WriteResult InvokeRelationshipMax(IGenesisEntity focus, EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x497785C Offset: 0x497785C VA: 0x497785C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
