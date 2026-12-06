namespace BitLife.UI.Containers
{
	public class UIDarklyAppearanceVoltron : MonoBehaviour // TypeDefIndex: 7121
	{
		// Fields
		public int currentFaceFeature; // 0x20
		private bool initialized; // 0x24
		private float height; // 0x28
		private float width; // 0x2C
		private bool customPerson; // 0x30
		private int currentStyleArrayIndex; // 0x34
		private string defaultData; // 0x38
		private VoltronFaceContainerView activeFaceView; // 0x40
		private VoltronFaceContainerView oldFaceView; // 0x48
		private ArrayList stylesArray; // 0x50
		private bool isVampire; // 0x58

		// Methods

		// RVA: 0x47F9C6C Offset: 0x47F9C6C VA: 0x47F9C6C
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x47F9C70 Offset: 0x47F9C70 VA: 0x47F9C70
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x47F63D0 Offset: 0x47F63D0 VA: 0x47F63D0
		public void InitWithParameters(float pWidth, float pHeight, string pData, bool pCustomPerson, bool pIsVampire) { throw new System.NotImplementedException(); }


		// RVA: 0x47F72BC Offset: 0x47F72BC VA: 0x47F72BC
		public string GetData() { throw new System.NotImplementedException(); }


		// RVA: 0x47F773C Offset: 0x47F773C VA: 0x47F773C
		public int GetFeatureForFeatureIndex(int featureIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x47F8458 Offset: 0x47F8458 VA: 0x47F8458
		public void ChangeToColorIndexForFeature(int index, int feature) { throw new System.NotImplementedException(); }


		// RVA: 0x47F74A8 Offset: 0x47F74A8 VA: 0x47F74A8
		public void ResetFaceWithData(string data) { throw new System.NotImplementedException(); }


		// RVA: 0x47F6664 Offset: 0x47F6664 VA: 0x47F6664
		public ArrayList GetFeatures() { throw new System.NotImplementedException(); }


		// RVA: 0x47FA4FC Offset: 0x47FA4FC VA: 0x47FA4FC
		private bool ValidToShowFeature(int feature) { throw new System.NotImplementedException(); }


		// RVA: 0x47F8440 Offset: 0x47F8440 VA: 0x47F8440
		public bool ColorizableForFeature(int feature) { throw new System.NotImplementedException(); }


		// RVA: 0x47F7164 Offset: 0x47F7164 VA: 0x47F7164
		public void ShowHijabWithLayerUpdate(bool show, bool layerUpdate) { throw new System.NotImplementedException(); }


		// RVA: 0x47F81A8 Offset: 0x47F81A8 VA: 0x47F81A8
		public bool ShouldShowStylePickingForFeature(int feature) { throw new System.NotImplementedException(); }


		// RVA: 0x47F85F8 Offset: 0x47F85F8 VA: 0x47F85F8
		public void Randomize() { throw new System.NotImplementedException(); }


		// RVA: 0x47F7830 Offset: 0x47F7830 VA: 0x47F7830
		public List<Color> GetPaletteColorsForCurrentFeature() { throw new System.NotImplementedException(); }


		// RVA: 0x47F9F3C Offset: 0x47F9F3C VA: 0x47F9F3C
		private ArrayList GetPaletteColorsForFeature(int feature) { throw new System.NotImplementedException(); }


		// RVA: 0x47F9C74 Offset: 0x47F9C74 VA: 0x47F9C74
		public void DisplayStylesForFeatureStyleIndex(int feature, int index) { throw new System.NotImplementedException(); }


		// RVA: 0x47F7210 Offset: 0x47F7210 VA: 0x47F7210
		public void SyncAttributes() { throw new System.NotImplementedException(); }


		// RVA: 0x47F80A4 Offset: 0x47F80A4 VA: 0x47F80A4
		public int GetColorIndexForCurrentFeature() { throw new System.NotImplementedException(); }


		// RVA: 0x47FA59C Offset: 0x47FA59C VA: 0x47FA59C
		public int GetStyleForCurrentFeature() { throw new System.NotImplementedException(); }


		// RVA: 0x47F77DC Offset: 0x47F77DC VA: 0x47F77DC
		public void SwitchToStylesForFeature(int feature) { throw new System.NotImplementedException(); }


		// RVA: 0x47F71D4 Offset: 0x47F71D4 VA: 0x47F71D4
		public int GetStyleForAccessoryType(int type) { throw new System.NotImplementedException(); }


		// RVA: 0x47F8A38 Offset: 0x47F8A38 VA: 0x47F8A38
		public void PushDirection(int direction) { throw new System.NotImplementedException(); }


		// RVA: 0x47FA5D8 Offset: 0x47FA5D8 VA: 0x47FA5D8
		private void KillOldFace() { throw new System.NotImplementedException(); }


		// RVA: 0x47FA724 Offset: 0x47FA724 VA: 0x47FA724
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
