namespace Game.Seasons.Components
{
	public class UISeasonsBehaviour : MonoBehaviour // TypeDefIndex: 8685
	{
		// Fields
		[SerializeField]
		protected List<UISeasonsBehaviour.ThemeColor> themeColors; // 0x20
		[SerializeField]
		protected List<UISeasonsBehaviour.ThemeColor> themeTextColors; // 0x28
		[SerializeField]
		protected List<UISeasonsBehaviour.ThemeSprite> themeBackSprites; // 0x30
		protected THEME theme; // 0x38

		// Methods

		// RVA: 0x4A1E234 Offset: 0x4A1E234 VA: 0x4A1E234
		public void SetTheme(THEME theme) { throw new System.NotImplementedException(); }

		// RVA: 0x4A1E854 Offset: 0x4A1E854 VA: 0x4A1E854 Slot: 4
		protected virtual void Awake() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1E96C Offset: 0x4A1E96C VA: 0x4A1E96C Slot: 5
		protected virtual void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1EA84 Offset: 0x4A1EA84 VA: 0x4A1EA84 Slot: 6
		protected virtual void Start() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1EB04 Offset: 0x4A1EB04 VA: 0x4A1EB04 Slot: 7
		protected virtual void ApplyTheme() { throw new System.NotImplementedException(); }

		// RVA: 0x4A1EB08 Offset: 0x4A1EB08 VA: 0x4A1EB08
		protected void ApplyTheme(CandyButton button) { throw new System.NotImplementedException(); }

		// RVA: 0x4A1EBEC Offset: 0x4A1EBEC VA: 0x4A1EBEC
		protected void ApplyTheme(Image image) { throw new System.NotImplementedException(); }

		// RVA: 0x4A1ED24 Offset: 0x4A1ED24 VA: 0x4A1ED24
		protected void ApplyThemeTextColor(MaskableGraphic graphic) { throw new System.NotImplementedException(); }

		// RVA: 0x4A1EE68 Offset: 0x4A1EE68 VA: 0x4A1EE68
		protected void ApplyThemeColor(MaskableGraphic graphic) { throw new System.NotImplementedException(); }

		// RVA: 0x4A1EFAC Offset: 0x4A1EFAC VA: 0x4A1EFAC
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A1F3C0 Offset: 0x4A1F3C0 VA: 0x4A1F3C0
		private bool <ApplyTheme>b__10_0(UISeasonsBehaviour.ThemeSprite i) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A1F3E4 Offset: 0x4A1F3E4 VA: 0x4A1F3E4
		private bool <ApplyThemeTextColor>b__11_0(UISeasonsBehaviour.ThemeColor i) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A1F408 Offset: 0x4A1F408 VA: 0x4A1F408
		private bool <ApplyThemeColor>b__12_0(UISeasonsBehaviour.ThemeColor i) { throw new System.NotImplementedException(); }
	}

}
