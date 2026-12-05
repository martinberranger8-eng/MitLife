namespace Game.Ribbon.UI
{
	[RequireComponent(typeof(CandyButton))]
	public class UIRibbonTile : MonoBehaviour // TypeDefIndex: 8866
	{
		// Fields
		public static readonly Color CREAM; // 0x0
		public static readonly Color YELLOW; // 0x10
		public static readonly Color LIME; // 0x20
		public static readonly Color GREEN; // 0x30
		public static readonly Color LOCKED_PURPLE; // 0x40
		public static readonly Color TITLE_DARK; // 0x50
		public static readonly Color LOCKED_TEXT; // 0x60
		public static readonly Color COMING_SOON_GRAY; // 0x70
		[SerializeField]
		private CandyButton button; // 0x20
		[SerializeField]
		private Image border; // 0x28
		[SerializeField]
		private Image background; // 0x30
		[SerializeField]
		private CandyText title; // 0x38
		[SerializeField]
		private UIRibbonIcon icon; // 0x40
		[SerializeField]
		private UIRibbonProgressBar progressBar; // 0x48
		[SerializeField]
		private Image emptyBar; // 0x50
		[SerializeField]
		private CandyText comingSoon; // 0x58
		[SerializeField]
		private GameObject equippedBadge; // 0x60
		[SerializeField]
		private GameObject newEffectDot; // 0x68
		private Action<string> _onClick; // 0x70
		[CompilerGenerated]
		private string <RibbonId>k__BackingField; // 0x78

		// Properties
		public string RibbonId { get; set; }
		public CandyButton Button { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A68E88 Offset: 0x4A68E88 VA: 0x4A68E88
		public string get_RibbonId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A68E90 Offset: 0x4A68E90 VA: 0x4A68E90
		private void set_RibbonId(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A68E98 Offset: 0x4A68E98 VA: 0x4A68E98
		public CandyButton get_Button() { throw new System.NotImplementedException(); }


		// RVA: 0x4A68EA0 Offset: 0x4A68EA0 VA: 0x4A68EA0
		public void SetData(string id, Action<string> onClick) { throw new System.NotImplementedException(); }


		// RVA: 0x4A69634 Offset: 0x4A69634 VA: 0x4A69634
		public static RibbonTileState GetState(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A699A0 Offset: 0x4A699A0 VA: 0x4A699A0
		public static bool HasUnseenEffect(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A69C28 Offset: 0x4A69C28 VA: 0x4A69C28
		public static void MarkEffectsSeen(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A69774 Offset: 0x4A69774 VA: 0x4A69774
		public static bool HasProgression(RibbonTileState state) { throw new System.NotImplementedException(); }


		// RVA: 0x4A69CB0 Offset: 0x4A69CB0 VA: 0x4A69CB0
		private void OnClick() { throw new System.NotImplementedException(); }


		// RVA: 0x4A69780 Offset: 0x4A69780 VA: 0x4A69780
		private void SetColors(Color backgroundColor, Color borderColor, Color textColor) { throw new System.NotImplementedException(); }


		// RVA: 0x4A69A28 Offset: 0x4A69A28 VA: 0x4A69A28
		private static string StateLabel(string id, RibbonTileState state) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F1E0 Offset: 0x4A5F1E0 VA: 0x4A5F1E0
		public static Color Hex(string hex) { throw new System.NotImplementedException(); }


		// RVA: 0x4A69D00 Offset: 0x4A69D00 VA: 0x4A69D00
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A69D08 Offset: 0x4A69D08 VA: 0x4A69D08
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
