namespace Game.Ribbon
{
	public sealed class RibbonService : Service<RibbonService> // TypeDefIndex: 8795
	{
		// Fields
		private const string LAST_EQUIPPED_PREFIX = "ribbon_last_equipped_";
		private const string COLLECTED_AT_LAST_EQUIP_PREFIX = "ribbon_collected_at_last_equip_";

		// Properties
		private static string LastEquippedKey { get; }
		private static string CollectedAtLastEquipKey { get; }

		// Methods

		// RVA: 0x4A4AB8C Offset: 0x4A4AB8C VA: 0x4A4AB8C
		public static void ApplyLifeEnd(Grave grave, Action onDone, bool checkSystemReady = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4B344 Offset: 0x4A4B344 VA: 0x4A4B344
		private static bool IsRibbonSystemStarting() { throw new System.NotImplementedException(); }


		// RVA: 0x4A4C120 Offset: 0x4A4C120 VA: 0x4A4C120
		public static string GetRibbonForGrave(Grave grave) { throw new System.NotImplementedException(); }


		// RVA: 0x4A416D4 Offset: 0x4A416D4 VA: 0x4A416D4
		public static void EquipRibbon(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4C590 Offset: 0x4A4C590 VA: 0x4A4C590
		private static string get_LastEquippedKey() { throw new System.NotImplementedException(); }


		// RVA: 0x4A4C5E4 Offset: 0x4A4C5E4 VA: 0x4A4C5E4
		private static string get_CollectedAtLastEquipKey() { throw new System.NotImplementedException(); }


		// RVA: 0x4A4C638 Offset: 0x4A4C638 VA: 0x4A4C638
		public static void EquipRandomRibbon() { throw new System.NotImplementedException(); }


		// RVA: 0x4A4C8B4 Offset: 0x4A4C8B4 VA: 0x4A4C8B4
		private static bool HasCollectedSinceLastEquip() { throw new System.NotImplementedException(); }


		// RVA: 0x4A4C9EC Offset: 0x4A4C9EC VA: 0x4A4C9EC
		public static void ClearEquipHistory() { throw new System.NotImplementedException(); }


		// RVA: 0x4A40BDC Offset: 0x4A40BDC VA: 0x4A40BDC
		public static string PickRandomUnlockedRibbon(Func<string, bool> canPick) { throw new System.NotImplementedException(); }


		// RVA: 0x4A44378 Offset: 0x4A44378 VA: 0x4A44378
		public static void DisableForThisLife(string reason, bool godMode = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4CAB8 Offset: 0x4A4CAB8 VA: 0x4A4CAB8
		public static void ConfirmGodMode(Action proceed, bool forNewLife = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A4B8BC Offset: 0x4A4B8BC VA: 0x4A4B8BC
		private RibbonExperienceResult SendLifeEnd(string unlockedRibbonId, int age, bool bankExperience, out RibbonPendingExperience pending) { throw new System.NotImplementedException(); }


		// RVA: 0x4A3EC44 Offset: 0x4A3EC44 VA: 0x4A3EC44
		public static RibbonExperienceResult SendMigrationUnlock(string[] unlockedRibbonIds, out RibbonPendingExperience pending) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4CD9C Offset: 0x4A4CD9C VA: 0x4A4CD9C
		public static bool IsAvailableForDisplay() { throw new System.NotImplementedException(); }


		// RVA: 0x4A4CE70 Offset: 0x4A4CE70 VA: 0x4A4CE70
		public static bool TryGetEquippedForDisplay(out string ribbonId, out int level) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4CFA8 Offset: 0x4A4CFA8 VA: 0x4A4CFA8
		public static bool IsEffectEnabled(RibbonEffectId effectId, out string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4D274 Offset: 0x4A4D274 VA: 0x4A4D274
		public static bool CanEquip(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4C2A0 Offset: 0x4A4C2A0 VA: 0x4A4C2A0
		private string GetEquipBlockReason(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4D3B4 Offset: 0x4A4D3B4 VA: 0x4A4D3B4
		private string GetChangeBlockReason(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4B584 Offset: 0x4A4B584 VA: 0x4A4B584
		private string GetRibbonToUnlock(Grave grave) { throw new System.NotImplementedException(); }


		// RVA: 0x4A4D57C Offset: 0x4A4D57C VA: 0x4A4D57C
		private static string PickRibbonToUnlock(List<string> qualifying) { throw new System.NotImplementedException(); }


		// RVA: 0x4A422A8 Offset: 0x4A422A8 VA: 0x4A422A8
		public static void LogSkip(string method, string reason) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		public static string InactiveReason<T>() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x581DBC0 Offset: 0x581DBC0 VA: 0x581DBC0
		|-RibbonService.InactiveReason<object>
		*/

		// RVA: 0x4A3C7EC Offset: 0x4A3C7EC VA: 0x4A3C7EC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
