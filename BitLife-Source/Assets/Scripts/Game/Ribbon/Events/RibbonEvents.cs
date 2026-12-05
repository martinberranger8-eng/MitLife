namespace Game.Ribbon.Events
{
	public static class RibbonEvents // TypeDefIndex: 8837
	{
		// Fields
		[CompilerGenerated]
		private static Action<string> OnEquipRibbon; // 0x0
		[CompilerGenerated]
		private static Action<string> OnUnequipRibbon; // 0x8
		[CompilerGenerated]
		private static Action<string> OnNewRibbonUnlocked; // 0x10
		[CompilerGenerated]
		private static Action<string, int, string> OnExperienceAdded; // 0x18
		[CompilerGenerated]
		private static Action<string, RibbonXpCategory, int> OnExperienceCapped; // 0x20
		[CompilerGenerated]
		private static Action OnRibbonsUpdated; // 0x28
		[CompilerGenerated]
		private static Action OnNotificationsChanged; // 0x30

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A5A1E8 Offset: 0x4A5A1E8 VA: 0x4A5A1E8
		public static void add_OnEquipRibbon(Action<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5A2B8 Offset: 0x4A5A2B8 VA: 0x4A5A2B8
		public static void remove_OnEquipRibbon(Action<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5A388 Offset: 0x4A5A388 VA: 0x4A5A388
		public static void add_OnUnequipRibbon(Action<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5A45C Offset: 0x4A5A45C VA: 0x4A5A45C
		public static void remove_OnUnequipRibbon(Action<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5A530 Offset: 0x4A5A530 VA: 0x4A5A530
		public static void add_OnNewRibbonUnlocked(Action<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5A604 Offset: 0x4A5A604 VA: 0x4A5A604
		public static void remove_OnNewRibbonUnlocked(Action<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5A6D8 Offset: 0x4A5A6D8 VA: 0x4A5A6D8
		public static void add_OnExperienceAdded(Action<string, int, string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5A7AC Offset: 0x4A5A7AC VA: 0x4A5A7AC
		public static void remove_OnExperienceAdded(Action<string, int, string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5A880 Offset: 0x4A5A880 VA: 0x4A5A880
		public static void add_OnExperienceCapped(Action<string, RibbonXpCategory, int> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5A954 Offset: 0x4A5A954 VA: 0x4A5A954
		public static void remove_OnExperienceCapped(Action<string, RibbonXpCategory, int> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5AA28 Offset: 0x4A5AA28 VA: 0x4A5AA28
		public static void add_OnRibbonsUpdated(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5AAEC Offset: 0x4A5AAEC VA: 0x4A5AAEC
		public static void remove_OnRibbonsUpdated(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5ABB0 Offset: 0x4A5ABB0 VA: 0x4A5ABB0
		public static void add_OnNotificationsChanged(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5AC74 Offset: 0x4A5AC74 VA: 0x4A5AC74
		public static void remove_OnNotificationsChanged(Action value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5AD38 Offset: 0x4A5AD38 VA: 0x4A5AD38
		public static void RaiseEquipRibbon(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5ADB4 Offset: 0x4A5ADB4 VA: 0x4A5ADB4
		public static void RaiseUnequipRibbon(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5AE30 Offset: 0x4A5AE30 VA: 0x4A5AE30
		public static void RaiseNewRibbonUnlocked(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5AEAC Offset: 0x4A5AEAC VA: 0x4A5AEAC
		public static void RaiseExperienceAdded(string ribbonId, int experience, string source) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5AF44 Offset: 0x4A5AF44 VA: 0x4A5AF44
		public static void RaiseExperienceCapped(string ribbonId, RibbonXpCategory category, int lostExperience) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5AFDC Offset: 0x4A5AFDC VA: 0x4A5AFDC
		public static void RaiseRibbonsUpdated() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5B044 Offset: 0x4A5B044 VA: 0x4A5B044
		public static void RaiseNotificationsChanged() { throw new System.NotImplementedException(); }

	}

}
