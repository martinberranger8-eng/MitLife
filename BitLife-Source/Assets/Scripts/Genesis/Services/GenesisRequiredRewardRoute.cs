namespace Genesis.Services
{
	public static class GenesisRequiredRewardRoute // TypeDefIndex: 6513
	{
		// Fields
		public const string ExecutableId = "executable.blueprint.rewardedVideo";
		private static readonly Regex Identifier; // 0x0

		// Methods

		// RVA: 0x45BD97C Offset: 0x45BD97C VA: 0x45BD97C
		internal static bool IsIdentifier(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45C0E00 Offset: 0x45C0E00 VA: 0x45C0E00
		internal static bool IsRewardRoute(string route) { throw new System.NotImplementedException(); }


		// RVA: 0x45C1ED0 Offset: 0x45C1ED0 VA: 0x45C1ED0
		public static bool HasRequiredPolicy(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x45BCFC0 Offset: 0x45BCFC0 VA: 0x45BCFC0
		internal static bool HasDuplicateJsonProperties(string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x45C20F4 Offset: 0x45C20F4 VA: 0x45C20F4
		public static bool RawRequiredPayloadIsInvalid(string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x45BB9F4 Offset: 0x45BB9F4 VA: 0x45BB9F4
		public static bool TryRead(BluePrintData data, out GenesisRequiredRewardRoute.Spec spec) { throw new System.NotImplementedException(); }


		// RVA: 0x45C3B40 Offset: 0x45C3B40 VA: 0x45C3B40
		private static bool IsLiteralScalar(JToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x45C29B4 Offset: 0x45C29B4 VA: 0x45C29B4
		private static bool TryReadQuantityGuard(string raw, out GenesisRequiredRewardRoute.QuantityGuardSpec parsed) { throw new System.NotImplementedException(); }


		// RVA: 0x45C38F0 Offset: 0x45C38F0 VA: 0x45C38F0
		private static bool TryReadQuantityContinuation(string chain, string target, GenesisRequiredRewardRoute.QuantityGuardSpec parsed) { throw new System.NotImplementedException(); }


		// RVA: 0x45C3E28 Offset: 0x45C3E28 VA: 0x45C3E28
		private static bool IsSafeMutation(string segment) { throw new System.NotImplementedException(); }


		// RVA: 0x45BEC94 Offset: 0x45BEC94 VA: 0x45BEC94
		public static bool ContainsRequiredRoute(string route, Dictionary<string, BluePrintData> payloads) { throw new System.NotImplementedException(); }


		// RVA: 0x45C4650 Offset: 0x45C4650 VA: 0x45C4650
		public static bool TryCaptureOwner(GenesisRequiredRewardRoute.Spec spec, ScenarioController controller, ScenarioBase source, Func<bool> sourceIsCurrent, out Func<bool> guard) { throw new System.NotImplementedException(); }


		// RVA: 0x45C60C4 Offset: 0x45C60C4 VA: 0x45C60C4
		private static bool TryCaptureQuantityOwner(GenesisRequiredRewardRoute.Spec spec, GenesisRequiredRewardRoute.QuantityGuardSpec parsed, ScenarioController controller, ScenarioBase source, Func<bool> sourceIsCurrent, out Func<bool> guard) { throw new System.NotImplementedException(); }


		// RVA: 0x45C85AC Offset: 0x45C85AC VA: 0x45C85AC
		private static bool TryReadMemoryInt(object value, out int number) { throw new System.NotImplementedException(); }


		// RVA: 0x45C83B4 Offset: 0x45C83B4 VA: 0x45C83B4
		private static bool TryReadQuantity(GenesisDataEntity actor, string key, out int number) { throw new System.NotImplementedException(); }


		// RVA: 0x45C7CA8 Offset: 0x45C7CA8 VA: 0x45C7CA8
		private static bool HasUniqueQuantityItem(GenesisEntityContainer store, string collection, GenesisDataEntity actor, string type, string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x45C86F0 Offset: 0x45C86F0 VA: 0x45C86F0
		private static bool HasDeclaredQuantityCollection(string raw, string name, string type) { throw new System.NotImplementedException(); }


		// RVA: 0x45C7564 Offset: 0x45C7564 VA: 0x45C7564
		private static bool TryGetOriginalObject(GenesisEntityContainer store, string id, GenesisRequiredRewardRoute.QuantityGuardSpec spec, out GenesisDataEntity actor) { throw new System.NotImplementedException(); }


		// RVA: 0x45C7838 Offset: 0x45C7838 VA: 0x45C7838
		private static bool TryReadSelectedCollection(GenesisFeatureContainer owner, string collection, string id, out string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x45C9220 Offset: 0x45C9220 VA: 0x45C9220
		private static bool SameObjectState(GenesisDataEntity actor, GenesisDataEntity.TransactionSnapshot before) { throw new System.NotImplementedException(); }


		// RVA: 0x45C936C Offset: 0x45C936C VA: 0x45C936C
		private static bool SameMemory(GenesisMemory.TransactionSnapshot now, GenesisMemory.TransactionSnapshot before) { throw new System.NotImplementedException(); }


		// RVA: 0x45C947C Offset: 0x45C947C VA: 0x45C947C
		private static bool SameMap(Dictionary<string, object> now, Dictionary<string, object> before) { throw new System.NotImplementedException(); }


		// RVA: 0x45C898C Offset: 0x45C898C VA: 0x45C898C
		private static bool TryCaptureScenarioRows(ScenarioCSVData csv, string target, out Dictionary<string, KeyValuePair<string[], string[]>> captured) { throw new System.NotImplementedException(); }


		// RVA: 0x45C95AC Offset: 0x45C95AC VA: 0x45C95AC
		private static bool SameScenarioRows(ScenarioCSVData csv, Dictionary<string, KeyValuePair<string[], string[]>> captured) { throw new System.NotImplementedException(); }


		// RVA: 0x45C6E5C Offset: 0x45C6E5C VA: 0x45C6E5C
		private static bool SingleActor(GenesisFeatureContainer owner, string collection, string actorId) { throw new System.NotImplementedException(); }


		// RVA: 0x45C7020 Offset: 0x45C7020 VA: 0x45C7020
		private static bool TryRead(GenesisFeatureContainer owner, string container, string key, out object value) { throw new System.NotImplementedException(); }


		// RVA: 0x45C7290 Offset: 0x45C7290 VA: 0x45C7290
		private static bool ExpectedEquals(object value, JToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x45C9860 Offset: 0x45C9860 VA: 0x45C9860
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
