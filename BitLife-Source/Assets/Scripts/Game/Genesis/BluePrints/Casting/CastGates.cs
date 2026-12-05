namespace Game.Genesis.BluePrints.Casting
{
	public static class CastGates // TypeDefIndex: 8386
	{
		// Fields
		private const string CovenNpcEntityType = "coven_npc";
		private const string MagicalPersonEntityType = "magical_person";

		// Methods

		// RVA: 0x49878EC Offset: 0x49878EC VA: 0x49878EC
		public static bool IsBlacklisted(CastSheetRow row, CastTargetKind targetKind, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x4987ED0 Offset: 0x4987ED0 VA: 0x4987ED0
		public static bool IsTooSoon(CastSheetRow row, SimPerson targetPerson) { throw new System.NotImplementedException(); }


		// RVA: 0x4987F64 Offset: 0x4987F64 VA: 0x4987F64
		public static bool IsSaturated(CastSheetRow row, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x4988154 Offset: 0x4988154 VA: 0x4988154
		public static bool IsBlocked(CastSheetRow row, CastTargetKind targetKind) { throw new System.NotImplementedException(); }


		// RVA: 0x498834C Offset: 0x498834C VA: 0x498834C
		public static bool RollSucceeds(CastSheetRow row, bool isSelfCast) { throw new System.NotImplementedException(); }


		// RVA: 0x49883E8 Offset: 0x49883E8 VA: 0x49883E8
		public static bool ShouldRetort(CastSheetRow row, CastTargetKind targetKind, EffectTarget target, bool targetDiesFromCast = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4988594 Offset: 0x4988594 VA: 0x4988594
		public static bool IsLivingNpcTarget(CastTargetKind targetKind, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x49884CC Offset: 0x49884CC VA: 0x49884CC
		private static bool IsMagicalEntityType(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x4987C70 Offset: 0x4987C70 VA: 0x4987C70
		private static bool MatchesPersonType(string listed, CastTargetKind targetKind, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x498867C Offset: 0x498867C VA: 0x498867C
		private static bool IsRelationshipMenuType(string token) { throw new System.NotImplementedException(); }


		// RVA: 0x49880A8 Offset: 0x49880A8 VA: 0x49880A8
		private static SimPerson ResolveNativePerson(EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x498827C Offset: 0x498827C VA: 0x498827C
		private static int ReadMagicModeInt(string property, int fallback) { throw new System.NotImplementedException(); }

	}

}
