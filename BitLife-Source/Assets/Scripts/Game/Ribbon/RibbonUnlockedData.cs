namespace Game.Ribbon
{
	public class RibbonUnlockedData : AccountData<RibbonUnlockedData> // TypeDefIndex: 8732
	{
		// Fields
		[CompilerGenerated]
		private static List<Ribbon> <Ribbons>k__BackingField; // 0x0
		[CompilerGenerated]
		private static List<string> <ClaimedRewards>k__BackingField; // 0x8
		private static readonly HashSet<string> UnclaimedUnlocks; // 0x10
		private static readonly HashSet<string> UnraisedUnlocks; // 0x18
		private static readonly HashSet<string> RaisedUnlocks; // 0x20
		private readonly Dictionary<string, int> _levelsBefore; // 0x20

		// Properties
		[JsonProperty(ObjectCreationHandling = 2)]
		public static List<Ribbon> Ribbons { get; set; }
		[JsonProperty("claimedRewards", ObjectCreationHandling = 2)]
		public static List<string> ClaimedRewards { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A3083C Offset: 0x4A3083C VA: 0x4A3083C
		public static List<Ribbon> get_Ribbons() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A308B8 Offset: 0x4A308B8 VA: 0x4A308B8
		private static void set_Ribbons(List<Ribbon> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A30944 Offset: 0x4A30944 VA: 0x4A30944
		public static List<string> get_ClaimedRewards() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A309C0 Offset: 0x4A309C0 VA: 0x4A309C0
		private static void set_ClaimedRewards(List<string> value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A30A4C Offset: 0x4A30A4C VA: 0x4A30A4C
		public static bool IsRewardClaimed(string transactionId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A30B50 Offset: 0x4A30B50 VA: 0x4A30B50
		public static void ApplyClaimedRewards(List<string> claimedRewards) { throw new System.NotImplementedException(); }


		// RVA: 0x4A30C48 Offset: 0x4A30C48 VA: 0x4A30C48
		public static bool IsUnlocked(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2E194 Offset: 0x4A2E194 VA: 0x4A2E194
		public static int GetLevel(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2E284 Offset: 0x4A2E284 VA: 0x4A2E284
		public static int GetExp(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A2DF84 Offset: 0x4A2DF84 VA: 0x4A2DF84
		public static int GetTotalLevel() { throw new System.NotImplementedException(); }


		// RVA: 0x4A30CB8 Offset: 0x4A30CB8 VA: 0x4A30CB8
		public static bool TryGet(string ribbonId, out Ribbon ribbon) { throw new System.NotImplementedException(); }


		// RVA: 0x4A30ED4 Offset: 0x4A30ED4 VA: 0x4A30ED4
		public static void AddNewlyUnlocked(string[] ribbonIds) { throw new System.NotImplementedException(); }


		// RVA: 0x4A31018 Offset: 0x4A31018 VA: 0x4A31018
		public static bool ClaimNewlyUnlocked(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A310BC Offset: 0x4A310BC VA: 0x4A310BC Slot: 8
		public override void Clear() { throw new System.NotImplementedException(); }

		// RVA: 0x4A31298 Offset: 0x4A31298 VA: 0x4A31298 Slot: 7
		public override bool TryApply(string json) { throw new System.NotImplementedException(); }

		// RVA: 0x4A314E4 Offset: 0x4A314E4 VA: 0x4A314E4 Slot: 9
		protected override void OnUpdated() { throw new System.NotImplementedException(); }

		// RVA: 0x4A31AF0 Offset: 0x4A31AF0 VA: 0x4A31AF0
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A31B8C Offset: 0x4A31B8C VA: 0x4A31B8C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
