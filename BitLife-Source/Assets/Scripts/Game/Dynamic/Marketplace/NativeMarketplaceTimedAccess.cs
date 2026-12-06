namespace Game.Dynamic.Marketplace
{
	public static class NativeMarketplaceTimedAccess // TypeDefIndex: 9046
	{
		// Methods

		// RVA: 0x4AA6B54 Offset: 0x4AA6B54 VA: 0x4AA6B54
		public static bool IsOwned(IAP_TYPE type, bool existingOwnership) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA73F4 Offset: 0x4AA73F4 VA: 0x4AA73F4
		public static bool IsOwned(int selectionAction, bool existingOwnership) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA73E0 Offset: 0x4AA73E0 VA: 0x4AA73E0
		public static bool ResolveOwnership(bool existingOwnership, bool permanentlyOwned, double remainingSeconds, bool hasTimedComponent = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA775C Offset: 0x4AA775C VA: 0x4AA775C
		public static bool TryGetAvailableTime(int selectionAction, out string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA6EB0 Offset: 0x4AA6EB0 VA: 0x4AA6EB0
		public static double GetRemainingSeconds(IAP_TYPE type) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA7C74 Offset: 0x4AA7C74 VA: 0x4AA7C74
		private static double GetInheritedRemainingSeconds(IAP_TYPE type) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA7CDC Offset: 0x4AA7CDC VA: 0x4AA7CDC
		public static double GetBundleRemainingSeconds(IAP_TYPE type, Func<IAP_TYPE, bool> isPermanent, Func<IAP_TYPE, double> remainingForComponent) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA7B5C Offset: 0x4AA7B5C VA: 0x4AA7B5C
		public static double RemainingSeconds(int grantedRemainingMinutes, DateTime refreshedAt, DateTime now) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA78E0 Offset: 0x4AA78E0 VA: 0x4AA78E0
		public static string FormatDuration(double remainingSeconds) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA7A44 Offset: 0x4AA7A44 VA: 0x4AA7A44
		public static bool IsSupported(IAP_TYPE type) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA7444 Offset: 0x4AA7444 VA: 0x4AA7444
		public static bool TryGetIapType(int selectionAction, out IAP_TYPE type) { throw new System.NotImplementedException(); }

	}

}
