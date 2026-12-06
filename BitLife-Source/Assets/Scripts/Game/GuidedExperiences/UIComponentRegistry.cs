namespace Game.GuidedExperiences
{
	public static class UIComponentRegistry // TypeDefIndex: 8932
	{
		// Fields
		private static readonly Dictionary<string, UIComponent> Components; // 0x0
		[CompilerGenerated]
		private static Action<UIComponent> OnRegistered; // 0x8
		[CompilerGenerated]
		private static Action<UIComponent> OnUnregistered; // 0x10

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A798E0 Offset: 0x4A798E0 VA: 0x4A798E0
		public static void add_OnRegistered(Action<UIComponent> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7A4B8 Offset: 0x4A7A4B8 VA: 0x4A7A4B8
		public static void remove_OnRegistered(Action<UIComponent> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A799F4 Offset: 0x4A799F4 VA: 0x4A799F4
		public static void add_OnUnregistered(Action<UIComponent> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A7A5CC Offset: 0x4A7A5CC VA: 0x4A7A5CC
		public static void remove_OnUnregistered(Action<UIComponent> value) { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(4)]
		// RVA: 0x4A83E38 Offset: 0x4A83E38 VA: 0x4A83E38
		private static void ResetStatics() { throw new System.NotImplementedException(); }


		// RVA: 0x4A839E8 Offset: 0x4A839E8 VA: 0x4A839E8
		internal static void Register(UIComponent component) { throw new System.NotImplementedException(); }


		// RVA: 0x4A83834 Offset: 0x4A83834 VA: 0x4A83834
		internal static void Unregister(UIComponent component) { throw new System.NotImplementedException(); }


		// RVA: 0x4A7A7EC Offset: 0x4A7A7EC VA: 0x4A7A7EC
		public static bool TryGet(string id, out UIComponent component) { throw new System.NotImplementedException(); }


		// RVA: 0x4A83EDC Offset: 0x4A83EDC VA: 0x4A83EDC
		public static UIComponent Get(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4A83300 Offset: 0x4A83300 VA: 0x4A83300
		public static bool IsRegistered(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4A83F5C Offset: 0x4A83F5C VA: 0x4A83F5C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
