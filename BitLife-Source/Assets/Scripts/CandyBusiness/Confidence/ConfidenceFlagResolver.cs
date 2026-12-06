namespace CandyBusiness.Confidence
{
	public static class ConfidenceFlagResolver // TypeDefIndex: 9341
	{
		// Fields
		[CompilerGenerated]
		private static Nullable<bool> <LastResolutionSucceeded>k__BackingField; // 0x0
		[CompilerGenerated]
		private static bool <HasResolvedFlags>k__BackingField; // 0x2
		[CompilerGenerated]
		private static bool <HasLoadedFlags>k__BackingField; // 0x3
		[CompilerGenerated]
		private static bool <SnapshotChecked>k__BackingField; // 0x4
		[CompilerGenerated]
		private static bool <Initialized>k__BackingField; // 0x5
		[CompilerGenerated]
		private static Dictionary<ConfidenceFlag, ConfidenceVariant> <Variants>k__BackingField; // 0x8
		private static Action OnFlagsUpdated; // 0x10
		private static Action<bool> OnResolutionCompleted; // 0x18
		private static readonly HashSet<IConfidenceProperty> RegisteredProperties; // 0x20

		// Properties
		public static bool FlagsResolved { get; }
		public static Nullable<bool> LastResolutionSucceeded { get; set; }
		private static bool HasResolvedFlags { get; set; }
		private static bool HasLoadedFlags { get; set; }
		public static bool SnapshotChecked { get; set; }
		public static bool SnapshotLoaded { get; }
		private static bool Initialized { get; set; }
		public static Dictionary<ConfidenceFlag, ConfidenceVariant> Variants { get; set; }

		// Methods

		// RVA: 0x4B11518 Offset: 0x4B11518 VA: 0x4B11518
		public static bool get_FlagsResolved() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B115DC Offset: 0x4B115DC VA: 0x4B115DC
		public static Nullable<bool> get_LastResolutionSucceeded() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B11658 Offset: 0x4B11658 VA: 0x4B11658
		private static void set_LastResolutionSucceeded(Nullable<bool> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B116E4 Offset: 0x4B116E4 VA: 0x4B116E4
		private static bool get_HasResolvedFlags() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B11760 Offset: 0x4B11760 VA: 0x4B11760
		private static void set_HasResolvedFlags(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B117EC Offset: 0x4B117EC VA: 0x4B117EC
		private static bool get_HasLoadedFlags() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B11868 Offset: 0x4B11868 VA: 0x4B11868
		private static void set_HasLoadedFlags(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B118F4 Offset: 0x4B118F4 VA: 0x4B118F4
		public static bool get_SnapshotChecked() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B11970 Offset: 0x4B11970 VA: 0x4B11970
		private static void set_SnapshotChecked(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B119FC Offset: 0x4B119FC VA: 0x4B119FC
		public static bool get_SnapshotLoaded() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B11AC0 Offset: 0x4B11AC0 VA: 0x4B11AC0
		private static bool get_Initialized() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B11B3C Offset: 0x4B11B3C VA: 0x4B11B3C
		private static void set_Initialized(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B11BC8 Offset: 0x4B11BC8 VA: 0x4B11BC8
		public static Dictionary<ConfidenceFlag, ConfidenceVariant> get_Variants() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B11C44 Offset: 0x4B11C44 VA: 0x4B11C44
		private static void set_Variants(Dictionary<ConfidenceFlag, ConfidenceVariant> value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B11CD0 Offset: 0x4B11CD0 VA: 0x4B11CD0
		public static void RegisterProperty(IConfidenceProperty property) { throw new System.NotImplementedException(); }


		// RVA: 0x4B11D64 Offset: 0x4B11D64 VA: 0x4B11D64
		public static void UnregisterProperty(IConfidenceProperty property) { throw new System.NotImplementedException(); }


		// RVA: 0x4B11DF8 Offset: 0x4B11DF8 VA: 0x4B11DF8
		internal static IReadOnlyList<IConfidenceProperty> GetRegisteredProperties() { throw new System.NotImplementedException(); }


		// RVA: 0x4B11EA0 Offset: 0x4B11EA0 VA: 0x4B11EA0
		public static void Initialize() { throw new System.NotImplementedException(); }


		// RVA: 0x4B123B4 Offset: 0x4B123B4 VA: 0x4B123B4
		public static void Release() { throw new System.NotImplementedException(); }


		// RVA: 0x4B12874 Offset: 0x4B12874 VA: 0x4B12874
		public static void AddResolutionCompletedListener(Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B12B10 Offset: 0x4B12B10 VA: 0x4B12B10
		public static void RemoveResolutionCompletedListener(Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B12C1C Offset: 0x4B12C1C VA: 0x4B12C1C
		internal static void ReportNoSnapshot() { throw new System.NotImplementedException(); }


		// RVA: 0x4B12CE8 Offset: 0x4B12CE8 VA: 0x4B12CE8
		internal static void ReportResolutionFailure() { throw new System.NotImplementedException(); }


		// RVA: 0x4B12D58 Offset: 0x4B12D58 VA: 0x4B12D58
		private static void CompleteResolution(bool succeeded) { throw new System.NotImplementedException(); }


		// RVA: 0x4B12E84 Offset: 0x4B12E84 VA: 0x4B12E84
		internal static void InvalidateLiveFlags() { throw new System.NotImplementedException(); }


		// RVA: 0x4B13044 Offset: 0x4B13044 VA: 0x4B13044
		public static void AddFlagsResolvedListener(Action callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B133EC Offset: 0x4B133EC VA: 0x4B133EC
		public static void RemoveFlagsResolvedListener(Action callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B134E4 Offset: 0x4B134E4 VA: 0x4B134E4
		private static void OnRuntimeFlagsResolved(ConfidenceRuntime confidence) { throw new System.NotImplementedException(); }


		// RVA: 0x4B13648 Offset: 0x4B13648 VA: 0x4B13648
		private static void ResolveProperties(ConfidenceRuntime confidence) { throw new System.NotImplementedException(); }


		// RVA: 0x4B14134 Offset: 0x4B14134 VA: 0x4B14134
		public static void LoadFlagProperties(ConfidenceSnapshot snapshot) { throw new System.NotImplementedException(); }


		// RVA: 0x4B13BE8 Offset: 0x4B13BE8 VA: 0x4B13BE8
		private static void UpdateVariants() { throw new System.NotImplementedException(); }


		// RVA: 0x4B12020 Offset: 0x4B12020 VA: 0x4B12020
		private static void GatherVariantsByFlag() { throw new System.NotImplementedException(); }


		// RVA: 0x4B14628 Offset: 0x4B14628 VA: 0x4B14628
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
