namespace BitLife.UI.Data
{
	public static class UITheme // TypeDefIndex: 6941
	{
		// Fields
		public static string COLOR_FILE_NAME; // 0x0
		public static string IMAGE_FILE_NAME; // 0x8
		public static THEME_NAME themeName; // 0x10
		private static bool useDarkVersion; // 0x14
		private static DateTime date; // 0x18
		private static Color colorStep; // 0x20
		private static ThemeColors_SO colors; // 0x30
		private static ThemeImages_SO images; // 0x38

		// Properties
		public static ThemeColors_SO Colors { get; }
		public static ThemeImages_SO Images { get; }

		// Methods

		// RVA: 0x46AA130 Offset: 0x46AA130 VA: 0x46AA130
		public static ThemeColors_SO get_Colors() { throw new System.NotImplementedException(); }

		// RVA: 0x46AA1AC Offset: 0x46AA1AC VA: 0x46AA1AC
		public static ThemeImages_SO get_Images() { throw new System.NotImplementedException(); }

		// RVA: 0x46AA228 Offset: 0x46AA228 VA: 0x46AA228
		private static void .cctor() { throw new System.NotImplementedException(); }

		// RVA: 0x46AA3B0 Offset: 0x46AA3B0 VA: 0x46AA3B0
		public static void UpdateThemeName() { throw new System.NotImplementedException(); }

		// RVA: 0x46AA6C4 Offset: 0x46AA6C4 VA: 0x46AA6C4
		private static void SetThemeName(int themeNameIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x46AA750 Offset: 0x46AA750 VA: 0x46AA750
		public static Color GetLighterShadeOfColor(Color originalColor) { throw new System.NotImplementedException(); }

		// RVA: 0x46AA8A0 Offset: 0x46AA8A0 VA: 0x46AA8A0
		public static Color ColorForItem(int pItemIndex, int themeOverride = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x46AC4A8 Offset: 0x46AC4A8 VA: 0x46AC4A8
		public static Sprite ImageForItem(int pItemIndex, int themeOverride = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x46B08AC Offset: 0x46B08AC VA: 0x46B08AC
		public static Color GetColorFromHexString(string pHexString) { throw new System.NotImplementedException(); }

		// RVA: 0x46B09C0 Offset: 0x46B09C0 VA: 0x46B09C0
		public static string GetHexStringFromColor(Color color) { throw new System.NotImplementedException(); }
	}

}
