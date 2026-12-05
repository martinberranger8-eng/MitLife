namespace Game.Seasons.Telemetry
{
	public static class DailyRentalActivation // TypeDefIndex: 8504
	{
		// Methods

		// RVA: 0x49D64E0 Offset: 0x49D64E0 VA: 0x49D64E0
		public static void Record(IAP_TYPE type, string surface) { throw new System.NotImplementedException(); }


		// RVA: 0x49D78F4 Offset: 0x49D78F4 VA: 0x49D78F4
		public static void RecordLegacyContentUse(string eventName, Dictionary<string, string> values) { throw new System.NotImplementedException(); }


		// RVA: 0x49D7C20 Offset: 0x49D7C20 VA: 0x49D7C20
		public static IAP_TYPE CommittedLegacyProduct(string eventName, Dictionary<string, string> values) { throw new System.NotImplementedException(); }


		// RVA: 0x49D79AC Offset: 0x49D79AC VA: 0x49D79AC
		public static bool IsLegacyContentUse(string eventName, Dictionary<string, string> values) { throw new System.NotImplementedException(); }


		// RVA: 0x49D6E68 Offset: 0x49D6E68 VA: 0x49D6E68
		public static string CanonicalFor(IAP_TYPE type) { throw new System.NotImplementedException(); }


		// RVA: 0x49D7E1C Offset: 0x49D7E1C VA: 0x49D7E1C
		public static void RecordSpecialCareerUse(SPECIAL_JOB_TYPE career) { throw new System.NotImplementedException(); }


		// RVA: 0x49D6EF0 Offset: 0x49D6EF0 VA: 0x49D6EF0
		public static bool HasRewardedVideoAccess(IAP_TYPE type, bool unlocked, int expansionPack) { throw new System.NotImplementedException(); }


		// RVA: 0x49D7F40 Offset: 0x49D7F40 VA: 0x49D7F40
		public static IAP_TYPE ExpansionProduct(EXPANSION_PACK_TYPE expansion) { throw new System.NotImplementedException(); }


		// RVA: 0x49D7F64 Offset: 0x49D7F64 VA: 0x49D7F64
		public static DailyRentalAccessSource ResolveSource(string canonical, bool permanentlyOwned, bool rewardedVideo, IEnumerable<string> activeMatchingWalletItems, IEnumerable<DailyRentalEntitlementModel> rentals, DateTime now, out string windowId, bool allowDebug = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49D6F38 Offset: 0x49D6F38 VA: 0x49D6F38
		public static DailyRentalAccessSource ResolveSource(string canonical, bool permanentlyOwned, bool rewardedVideo, IEnumerable<string> activeMatchingWalletItems, IEnumerable<DailyRentalEntitlementModel> rentals, DateTime now, out string windowId, out string rentalCanonical, bool allowDebug = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49D76F8 Offset: 0x49D76F8 VA: 0x49D76F8
		public static bool TryRecord(string account, string canonical, string window, string surface, Func<string, bool> wasRecorded, Action<string> markRecorded, Func<string, string, bool> emit, bool developmentStream = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49D7F8C Offset: 0x49D7F8C VA: 0x49D7F8C
		internal static string ActivationKey(string account, string canonical, string window, bool developmentStream) { throw new System.NotImplementedException(); }

	}

}
