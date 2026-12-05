namespace GameAnalyticsSDK.Validators
{
	internal static class GAValidator // TypeDefIndex: 6868
	{
		// Methods

		// RVA: 0x469A904 Offset: 0x469A904 VA: 0x469A904
		public static bool StringMatch(string s, string pattern) { throw new System.NotImplementedException(); }


		// RVA: 0x469A98C Offset: 0x469A98C VA: 0x469A98C
		public static bool ValidateBusinessEvent(string currency, int amount, string cartType, string itemType, string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x469AF98 Offset: 0x469AF98 VA: 0x469AF98
		public static bool ValidateResourceEvent(GAResourceFlowType flowType, string currency, float amount, string itemType, string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x469B38C Offset: 0x469B38C VA: 0x469B38C
		public static bool ValidateProgressionEvent(GAProgressionStatus progressionStatus, string progression01, string progression02, string progression03) { throw new System.NotImplementedException(); }


		// RVA: 0x469B748 Offset: 0x469B748 VA: 0x469B748
		public static bool ValidateDesignEvent(string eventId) { throw new System.NotImplementedException(); }


		// RVA: 0x469BAE4 Offset: 0x469BAE4 VA: 0x469BAE4
		public static bool ValidateErrorEvent(GAErrorSeverity severity, string message) { throw new System.NotImplementedException(); }


		// RVA: 0x469BC68 Offset: 0x469BC68 VA: 0x469BC68
		public static bool ValidateAdEvent(GAAdAction adAction, GAAdType adType, string adSdkName, string adPlacement) { throw new System.NotImplementedException(); }


		// RVA: 0x469BE58 Offset: 0x469BE58 VA: 0x469BE58
		public static bool ValidateSdkErrorEvent(string gameKey, string gameSecret, GAErrorSeverity type) { throw new System.NotImplementedException(); }


		// RVA: 0x469BF24 Offset: 0x469BF24 VA: 0x469BF24
		public static bool ValidateKeys(string gameKey, string gameSecret) { throw new System.NotImplementedException(); }


		// RVA: 0x469AD28 Offset: 0x469AD28 VA: 0x469AD28
		public static bool ValidateCurrency(string currency) { throw new System.NotImplementedException(); }


		// RVA: 0x469AE5C Offset: 0x469AE5C VA: 0x469AE5C
		public static bool ValidateEventPartLength(string eventPart, bool allowNull) { throw new System.NotImplementedException(); }


		// RVA: 0x469AED0 Offset: 0x469AED0 VA: 0x469AED0
		public static bool ValidateEventPartCharacters(string eventPart) { throw new System.NotImplementedException(); }


		// RVA: 0x469B964 Offset: 0x469B964 VA: 0x469B964
		public static bool ValidateEventIdLength(string eventId) { throw new System.NotImplementedException(); }


		// RVA: 0x469BA24 Offset: 0x469BA24 VA: 0x469BA24
		public static bool ValidateEventIdCharacters(string eventId) { throw new System.NotImplementedException(); }


		// RVA: 0x469C094 Offset: 0x469C094 VA: 0x469C094
		public static bool ValidateBuild(string build) { throw new System.NotImplementedException(); }


		// RVA: 0x469C0E0 Offset: 0x469C0E0 VA: 0x469C0E0
		public static bool ValidateUserId(string uId) { throw new System.NotImplementedException(); }


		// RVA: 0x469ADE8 Offset: 0x469ADE8 VA: 0x469ADE8
		public static bool ValidateShortString(string shortString, bool canBeEmpty) { throw new System.NotImplementedException(); }


		// RVA: 0x469BDE4 Offset: 0x469BDE4 VA: 0x469BDE4
		public static bool ValidateString(string s, bool canBeEmpty) { throw new System.NotImplementedException(); }


		// RVA: 0x469BBF4 Offset: 0x469BBF4 VA: 0x469BBF4
		public static bool ValidateLongString(string longString, bool canBeEmpty) { throw new System.NotImplementedException(); }


		// RVA: 0x469C18C Offset: 0x469C18C VA: 0x469C18C
		public static bool ValidateConnectionType(string connectionType) { throw new System.NotImplementedException(); }


		// RVA: 0x46989E0 Offset: 0x46989E0 VA: 0x46989E0
		public static bool ValidateCustomDimensions(string[] customDimensions) { throw new System.NotImplementedException(); }


		// RVA: 0x4698A40 Offset: 0x4698A40 VA: 0x4698A40
		public static bool ValidateResourceCurrencies(string[] resourceCurrencies) { throw new System.NotImplementedException(); }


		// RVA: 0x4698BCC Offset: 0x4698BCC VA: 0x4698BCC
		public static bool ValidateResourceItemTypes(string[] resourceItemTypes) { throw new System.NotImplementedException(); }


		// RVA: 0x469C5AC Offset: 0x469C5AC VA: 0x469C5AC
		public static bool ValidateDimension01(string dimension01) { throw new System.NotImplementedException(); }


		// RVA: 0x469C714 Offset: 0x469C714 VA: 0x469C714
		public static bool ValidateDimension02(string dimension02) { throw new System.NotImplementedException(); }


		// RVA: 0x469C87C Offset: 0x469C87C VA: 0x469C87C
		public static bool ValidateDimension03(string dimension03) { throw new System.NotImplementedException(); }


		// RVA: 0x469C254 Offset: 0x469C254 VA: 0x469C254
		public static bool ValidateArrayOfStrings(long maxCount, long maxStringLength, bool allowNoValues, string logTag, string[] arrayOfStrings) { throw new System.NotImplementedException(); }


		// RVA: 0x469C9E4 Offset: 0x469C9E4 VA: 0x469C9E4
		public static bool ValidateClientTs(long clientTs) { throw new System.NotImplementedException(); }

	}

}
