namespace BitLife.UI.CandyObjects
{
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(Image))]
	public class CandyBarGraph : MonoBehaviour, IguiObject // TypeDefIndex: 7067
	{
		// Fields
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private Image image; // 0x28
		[SerializeField]
		private RectTransform valueRect; // 0x30
		[SerializeField]
		private Image valueImage; // 0x38
		[SerializeField]
		private Image valueImageBuff; // 0x40
		[SerializeField]
		private float value; // 0x48
		[SerializeField]
		private RectTransform divisionParent; // 0x50
		[SerializeField]
		private CandyImage divisionTemplate; // 0x58
		private BarGraphSourceType sourceType; // 0x60

		// Methods

		// RVA: 0x47D8198 Offset: 0x47D8198 VA: 0x47D8198 Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47D843C Offset: 0x47D843C VA: 0x47D843C Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47D8458 Offset: 0x47D8458 VA: 0x47D8458
		public float GetValue() { throw new System.NotImplementedException(); }


		// RVA: 0x47D8358 Offset: 0x47D8358 VA: 0x47D8358
		public void SetBubbleDivisions(int bubbleCount, Color dividerColor) { throw new System.NotImplementedException(); }


		// RVA: 0x47D8460 Offset: 0x47D8460 VA: 0x47D8460
		public void SetHorizontalPos(float posX) { throw new System.NotImplementedException(); }


		// RVA: 0x47D84A8 Offset: 0x47D84A8 VA: 0x47D84A8
		public void SetVerticalPos(float posY) { throw new System.NotImplementedException(); }


		// RVA: 0x47D8284 Offset: 0x47D8284 VA: 0x47D8284 Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47D84F0 Offset: 0x47D84F0 VA: 0x47D84F0
		public void Setup(ListItem data, int bubbleCount, Color dividerColor) { throw new System.NotImplementedException(); }


		// RVA: 0x47D85D4 Offset: 0x47D85D4 VA: 0x47D85D4
		public void SetValue(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x47D8910 Offset: 0x47D8910 VA: 0x47D8910
		private bool ShowValue(Image image, float x1, float x2) { throw new System.NotImplementedException(); }


		// RVA: 0x47D82A0 Offset: 0x47D82A0 VA: 0x47D82A0
		public void SetBackgroundColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47D82C4 Offset: 0x47D82C4 VA: 0x47D82C4
		public void SetValueBarColor(CandyBarGraphOptions options) { throw new System.NotImplementedException(); }


		// RVA: 0x47D8AA0 Offset: 0x47D8AA0 VA: 0x47D8AA0
		public void SetValueBarColor(float value, float lowValueMax, float mediumValueMax, Color lowColor, Color mediumColor, Color highColor) { throw new System.NotImplementedException(); }


		// RVA: 0x47D8B2C Offset: 0x47D8B2C VA: 0x47D8B2C
		public void SetValueBarSprite(float value, float lowValueMax, float mediumValueMax, Sprite lowSprite, Sprite medSprite, Sprite highSprite) { throw new System.NotImplementedException(); }


		// RVA: 0x47D8B80 Offset: 0x47D8B80 VA: 0x47D8B80 Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x47D8B84 Offset: 0x47D8B84 VA: 0x47D8B84
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
