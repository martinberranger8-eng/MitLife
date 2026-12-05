namespace Game.Ribbon
{
	public sealed class RibbonEffectService : Service<RibbonEffectService> // TypeDefIndex: 8753
	{
		// Methods

		// RVA: 0x4A3CD88 Offset: 0x4A3CD88 VA: 0x4A3CD88 Slot: 4
		public override IEnumerator Start(Action<bool> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3CE24 Offset: 0x4A3CE24 VA: 0x4A3CE24 Slot: 5
		public override IEnumerator Stop() { throw new System.NotImplementedException(); }

		// RVA: 0x4A3CEBC Offset: 0x4A3CEBC VA: 0x4A3CEBC
		private void OnEquipRibbon(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3CF30 Offset: 0x4A3CF30 VA: 0x4A3CF30
		public static bool TryGetModifier(RibbonEffectId effectId, out RibbonEffect modifier) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3D5A0 Offset: 0x4A3D5A0 VA: 0x4A3D5A0
		public static float ApplyModifier(RibbonEffectId effectId, float value, float denominator = 100) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3DA48 Offset: 0x4A3DA48 VA: 0x4A3DA48
		public static int ApplyModifier(RibbonEffectId effectId, int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3DA80 Offset: 0x4A3DA80 VA: 0x4A3DA80
		public static void LogNotApplied(RibbonEffectId effectId, float value, string reason) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3DA84 Offset: 0x4A3DA84 VA: 0x4A3DA84
		public static void ConsumeEffect(RibbonEffectId effectId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3D4C8 Offset: 0x4A3D4C8 VA: 0x4A3D4C8
		private static void LifeLog(string text, bool checkVerbosity = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3C89C Offset: 0x4A3C89C VA: 0x4A3C89C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
