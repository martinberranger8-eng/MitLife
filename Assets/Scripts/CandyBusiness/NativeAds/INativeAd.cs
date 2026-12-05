namespace CandyBusiness.NativeAds
{
	public interface INativeAd // TypeDefIndex: 9246
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract void SetParent(GameObject parent);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract void SetAnchorMax(Vector2 anchorMax);

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void SetAnchorMin(Vector2 anchorMin);

		// RVA: -1 Offset: -1 Slot: 3
		public abstract void SetPivot(Vector2 pivot);

		// RVA: -1 Offset: -1 Slot: 4
		public abstract void SetAnchoredPosition3D(Vector3 position);

		// RVA: -1 Offset: -1 Slot: 5
		public abstract void SetLocalScale(float scale);

		// RVA: -1 Offset: -1 Slot: 6
		public abstract void ShowAd();

		// RVA: -1 Offset: -1 Slot: 7
		public abstract void DestroyAd();
	}

}
