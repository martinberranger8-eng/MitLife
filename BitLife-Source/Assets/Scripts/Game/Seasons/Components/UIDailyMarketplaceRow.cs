namespace Game.Seasons.Components
{
	public sealed class UIDailyMarketplaceRow : MonoBehaviour // TypeDefIndex: 8663
	{
		// Fields
		private const float FullPriceFontSize = 22.4;
		private const float EffectivePriceFontSize = 33.94;
		[SerializeField]
		private TextMeshProUGUI nameLabel; // 0x20
		[SerializeField]
		private TextMeshProUGUI descriptionLabel; // 0x28
		[SerializeField]
		private TextMeshProUGUI priceLabel; // 0x30
		[SerializeField]
		private TextMeshProUGUI discountLabel; // 0x38
		[SerializeField]
		private Image productIcon; // 0x40
		[SerializeField]
		private GameObject discount; // 0x48
		[SerializeField]
		private GameObject owned; // 0x50
		[SerializeField]
		private GameObject price; // 0x58
		private DailyMarketplaceOfferModel offer; // 0x60
		private string productDescription; // 0x68
		private bool isOwnedRow; // 0x70
		private bool productMetadataPending; // 0x71
		private float nextTick; // 0x74
		private TextMeshProUGUI durationLabel; // 0x78
		private TextMeshProUGUI regularPriceLabel; // 0x80
		private Image regularPriceStrike; // 0x88

		// Methods

		// RVA: 0x4A12408 Offset: 0x4A12408 VA: 0x4A12408
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x4A1250C Offset: 0x4A1250C VA: 0x4A1250C
		public void Bind(DailyMarketplaceOfferModel data, bool ownedRow = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A13C48 Offset: 0x4A13C48 VA: 0x4A13C48
		private void ApplyProductMetadata(ListItem product) { throw new System.NotImplementedException(); }


		// RVA: 0x4A12B0C Offset: 0x4A12B0C VA: 0x4A12B0C
		private void ApplyReferenceLayout() { throw new System.NotImplementedException(); }


		// RVA: 0x4A15660 Offset: 0x4A15660 VA: 0x4A15660
		private static void FitTranslatedLine(TextMeshProUGUI label, float maximum, float minimum) { throw new System.NotImplementedException(); }


		// RVA: 0x4A15428 Offset: 0x4A15428 VA: 0x4A15428
		private static void Style(TextMeshProUGUI label, TMP_FontAsset font, float size, Color color, TextAlignmentOptions alignment = 4097) { throw new System.NotImplementedException(); }

		// RVA: 0x4A156CC Offset: 0x4A156CC VA: 0x4A156CC
		private static void Place(RectTransform rect, float x, float y, float width, float height) { throw new System.NotImplementedException(); }


		// RVA: 0x4A1576C Offset: 0x4A1576C VA: 0x4A1576C
		private static void PlaceRight(RectTransform rect, float inset, float y, float width, float height) { throw new System.NotImplementedException(); }


		// RVA: 0x4A155AC Offset: 0x4A155AC VA: 0x4A155AC
		private static void Stretch(RectTransform rect, float left, float right, float y, float height) { throw new System.NotImplementedException(); }


		// RVA: 0x4A15834 Offset: 0x4A15834 VA: 0x4A15834
		private void PlacePriceStrike(float x, float y, float width) { throw new System.NotImplementedException(); }


		// RVA: 0x4A13F1C Offset: 0x4A13F1C VA: 0x4A13F1C
		private void LayoutPrices(bool hasSale) { throw new System.NotImplementedException(); }


		// RVA: 0x4A15AA8 Offset: 0x4A15AA8 VA: 0x4A15AA8
		private static float MeasurePrice(TextMeshProUGUI label, float fontSize) { throw new System.NotImplementedException(); }


		// RVA: 0x4A15B14 Offset: 0x4A15B14 VA: 0x4A15B14
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x4A14708 Offset: 0x4A14708 VA: 0x4A14708
		private void UpdateDescription() { throw new System.NotImplementedException(); }


		// RVA: 0x4A15BC4 Offset: 0x4A15BC4 VA: 0x4A15BC4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
