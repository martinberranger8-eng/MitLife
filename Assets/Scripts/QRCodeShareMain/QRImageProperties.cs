namespace QRCodeShareMain
{
	public class QRImageProperties // TypeDefIndex: 6252
	{
		// Fields
		private int _width; // 0x10
		private int _height; // 0x14
		private int _topMargin; // 0x18
		private int _bottomMargin; // 0x1C
		private int _leftMargin; // 0x20
		private int _rightMargin; // 0x24
		private Color32 _foregroundColor; // 0x28
		private Color32 _backgroundColor; // 0x2C
		private Color32 _paddingColor; // 0x30

		// Properties
		public int Width { get; set; }
		public int Height { get; set; }
		public int TopMargin { get; set; }
		public int BottomMargin { get; set; }
		public int LeftMargin { get; set; }
		public int RightMargin { get; set; }
		public int OuterWidth { get; set; }
		public int OuterHeight { get; set; }
		public Color32 ForegroundColor { get; set; }
		public Color32 BackgroundColor { get; set; }
		public Color32 PaddingColor { get; set; }

		// Methods

		// RVA: 0x4537618 Offset: 0x4537618 VA: 0x4537618
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4537698 Offset: 0x4537698 VA: 0x4537698
		public void .ctor(int width, int height, int topMargin, int bottomMargin, int leftMargin, int rightMargin, Color32 foregroundColor, Color32 backgroundColor, Color32 paddingColor) { throw new System.NotImplementedException(); }

		// RVA: 0x45377EC Offset: 0x45377EC VA: 0x45377EC
		public void .ctor(int width, int height, int margin) { throw new System.NotImplementedException(); }

		// RVA: 0x453795C Offset: 0x453795C VA: 0x453795C
		public int get_Width() { throw new System.NotImplementedException(); }

		// RVA: 0x4537964 Offset: 0x4537964 VA: 0x4537964
		public void set_Width(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537A68 Offset: 0x4537A68 VA: 0x4537A68
		public int get_Height() { throw new System.NotImplementedException(); }

		// RVA: 0x4537A70 Offset: 0x4537A70 VA: 0x4537A70
		public void set_Height(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537B74 Offset: 0x4537B74 VA: 0x4537B74
		public int get_TopMargin() { throw new System.NotImplementedException(); }

		// RVA: 0x4537B7C Offset: 0x4537B7C VA: 0x4537B7C
		public void set_TopMargin(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537BDC Offset: 0x4537BDC VA: 0x4537BDC
		public int get_BottomMargin() { throw new System.NotImplementedException(); }

		// RVA: 0x4537BE4 Offset: 0x4537BE4 VA: 0x4537BE4
		public void set_BottomMargin(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537C44 Offset: 0x4537C44 VA: 0x4537C44
		public int get_LeftMargin() { throw new System.NotImplementedException(); }

		// RVA: 0x4537C4C Offset: 0x4537C4C VA: 0x4537C4C
		public void set_LeftMargin(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537CAC Offset: 0x4537CAC VA: 0x4537CAC
		public int get_RightMargin() { throw new System.NotImplementedException(); }

		// RVA: 0x4537CB4 Offset: 0x4537CB4 VA: 0x4537CB4
		public void set_RightMargin(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537D14 Offset: 0x4537D14 VA: 0x4537D14
		public int get_OuterWidth() { throw new System.NotImplementedException(); }

		// RVA: 0x4537D28 Offset: 0x4537D28 VA: 0x4537D28
		public void set_OuterWidth(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537D94 Offset: 0x4537D94 VA: 0x4537D94
		public int get_OuterHeight() { throw new System.NotImplementedException(); }

		// RVA: 0x4537DA8 Offset: 0x4537DA8 VA: 0x4537DA8
		public void set_OuterHeight(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537E14 Offset: 0x4537E14 VA: 0x4537E14
		public Color32 get_ForegroundColor() { throw new System.NotImplementedException(); }

		// RVA: 0x4537E1C Offset: 0x4537E1C VA: 0x4537E1C
		public void set_ForegroundColor(Color32 value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537E24 Offset: 0x4537E24 VA: 0x4537E24
		public Color32 get_BackgroundColor() { throw new System.NotImplementedException(); }

		// RVA: 0x4537E2C Offset: 0x4537E2C VA: 0x4537E2C
		public void set_BackgroundColor(Color32 value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537E34 Offset: 0x4537E34 VA: 0x4537E34
		public Color32 get_PaddingColor() { throw new System.NotImplementedException(); }

		// RVA: 0x4537E3C Offset: 0x4537E3C VA: 0x4537E3C
		public void set_PaddingColor(Color32 value) { throw new System.NotImplementedException(); }

		// RVA: 0x4537E44 Offset: 0x4537E44 VA: 0x4537E44
		public void SetUniformMargin(int margin) { throw new System.NotImplementedException(); }

		// RVA: 0x4537E50 Offset: 0x4537E50 VA: 0x4537E50
		public void SetAllMargins(int topMargin, int bottomMargin, int leftMargin, int rightMargin) { throw new System.NotImplementedException(); }

		// RVA: 0x4537E5C Offset: 0x4537E5C VA: 0x4537E5C
		public void SetAllColors(Color32 foregroundColor, Color32 backgroundColor, Color32 paddingColor) { throw new System.NotImplementedException(); }

		// RVA: 0x4537E68 Offset: 0x4537E68 VA: 0x4537E68
		public Vector2Int GetQRCodeCenter() { throw new System.NotImplementedException(); }

		// RVA: 0x4537E88 Offset: 0x4537E88 VA: 0x4537E88 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }
	}

}
