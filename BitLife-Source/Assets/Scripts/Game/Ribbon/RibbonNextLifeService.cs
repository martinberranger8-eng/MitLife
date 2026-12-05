namespace Game.Ribbon
{
	public sealed class RibbonNextLifeService : Service<RibbonNextLifeService> // TypeDefIndex: 8769
	{
		// Fields
		private bool _hasNextLifePick; // 0x11
		private string _nextLifeRibbonId; // 0x18
		[CompilerGenerated]
		private static bool <IsChoosingForNextLife>k__BackingField; // 0x0

		// Properties
		public static bool IsChoosingForNextLife { get; set; }
		private static bool HasPick { get; }
		public static string NextLifeRibbonId { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A40394 Offset: 0x4A40394 VA: 0x4A40394
		public static bool get_IsChoosingForNextLife() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A403E0 Offset: 0x4A403E0 VA: 0x4A403E0
		private static void set_IsChoosingForNextLife(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A40438 Offset: 0x4A40438 VA: 0x4A40438
		private static bool get_HasPick() { throw new System.NotImplementedException(); }


		// RVA: 0x4A40560 Offset: 0x4A40560 VA: 0x4A40560
		public static void BeginNextLifePick(string selectedRibbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A40920 Offset: 0x4A40920 VA: 0x4A40920
		public static void PickRandom() { throw new System.NotImplementedException(); }


		// RVA: 0x4A41240 Offset: 0x4A41240 VA: 0x4A41240
		public static void EndNextLifePick() { throw new System.NotImplementedException(); }


		// RVA: 0x4A413EC Offset: 0x4A413EC VA: 0x4A413EC
		public static void SetChoosingForNextLife(bool choosing) { throw new System.NotImplementedException(); }


		// RVA: 0x4A41478 Offset: 0x4A41478 VA: 0x4A41478
		public static bool TryGetNextLifeForDisplay(out string ribbonId, out int level) { throw new System.NotImplementedException(); }


		// RVA: 0x4A41604 Offset: 0x4A41604 VA: 0x4A41604
		public static void ApplyNextLifeRibbon() { throw new System.NotImplementedException(); }


		// RVA: 0x4A41BBC Offset: 0x4A41BBC VA: 0x4A41BBC
		public static bool IsSelected(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A41D58 Offset: 0x4A41D58 VA: 0x4A41D58
		public static bool CanSelect(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A41F1C Offset: 0x4A41F1C VA: 0x4A41F1C
		public static void ToggleSelected(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A42374 Offset: 0x4A42374 VA: 0x4A42374
		public static string get_NextLifeRibbonId() { throw new System.NotImplementedException(); }


		// RVA: 0x4A4075C Offset: 0x4A4075C VA: 0x4A4075C
		private string GetNextLifeBlockReason(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A3CAF8 Offset: 0x4A3CAF8 VA: 0x4A3CAF8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
