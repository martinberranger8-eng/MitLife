namespace CandyBusiness.NativeAds
{
	public static class GadsmePlacementCatalog // TypeDefIndex: 9260
	{
		// Fields
		private const string DefaultAdType = "mrec_1";
		private const string MediumRectangleAdType = "mrec_1";
		private const string DoubleMediumRectangleAdType = "mrec_2";
		private const int MediumRectangleRowCount = 5;
		private const int DoubleMediumRectangleRowCount = 5;
		private const string MediumRectangleRowPrefabResourcesPath = "prefabs/Gadsme/Rows/Medium Rectangle Row";
		private const string DoubleMediumRectangleRowPrefabResourcesPath = "prefabs/Gadsme/Rows/Double Medium Rectangle Row";
		private static readonly Vector2 MediumRectangleSize; // 0x0
		private static readonly IReadOnlyList<GadsmeNativeRequest> MediumRectangleRowRequests; // 0x8
		private static readonly IReadOnlyList<GadsmeNativeRequest> DoubleMediumRectangleRowRequests; // 0x10

		// Methods

		// RVA: 0x4AD166C Offset: 0x4AD166C VA: 0x4AD166C
		public static IReadOnlyList<GadsmeNativeRequest> GetRowRequests(NativeAdsDataSO adTypeData) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD1824 Offset: 0x4AD1824 VA: 0x4AD1824
		public static bool HasAnyRowRequests() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD1798 Offset: 0x4AD1798 VA: 0x4AD1798
		private static string ResolveAdType(NativeAdsDataSO adTypeData) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD1AE4 Offset: 0x4AD1AE4 VA: 0x4AD1AE4
		private static GadsmeNativeRequest CreateSingleMediumRectangleRowRequest(int rowNumber) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD1CAC Offset: 0x4AD1CAC VA: 0x4AD1CAC
		private static GadsmeNativeRequest CreateDoubleMediumRectangleRowRequest(int rowNumber) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD1EA0 Offset: 0x4AD1EA0 VA: 0x4AD1EA0
		private static IReadOnlyList<GadsmeNativeRequest> CreateMediumRectangleRowRequests(int rowCount) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD2094 Offset: 0x4AD2094 VA: 0x4AD2094
		private static IReadOnlyList<GadsmeNativeRequest> CreateDoubleMediumRectangleRowRequests(int rowCount) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD1F50 Offset: 0x4AD1F50 VA: 0x4AD1F50
		private static IReadOnlyList<GadsmeNativeRequest> CreateRowRequests(int rowCount, Func<int, GadsmeNativeRequest> factory) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD1A2C Offset: 0x4AD1A2C VA: 0x4AD1A2C
		private static bool HasAnyRowRequests(IReadOnlyList<GadsmeNativeRequest> rowRequests) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD2144 Offset: 0x4AD2144 VA: 0x4AD2144
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
