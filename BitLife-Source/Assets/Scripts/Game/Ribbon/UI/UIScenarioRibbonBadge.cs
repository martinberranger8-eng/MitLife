namespace Game.Ribbon.UI
{
	[RequireComponent(typeof(RectTransform))]
	public class UIScenarioRibbonBadge : MonoBehaviour // TypeDefIndex: 8874
	{
		// Fields
		private const string PREFAB_PATH = "prefabs/Components/UIScenarioRibbonBadge";
		public const float CARD_BOTTOM_SPACE = 50;
		private static readonly Vector2 FRAME_INTERIOR_CORNER; // 0x0
		private static readonly Vector4 FRAME_RING_INSETS; // 0x8
		private const float FRAME_INTERIOR_RADIUS = 48;
		private const float PILL_BACKGROUND_RADIUS = 65;
		private const float FRAME_RING_SCALE = 2;
		[SerializeField]
		private SpriteAtlasResourceImage ribbonIcon; // 0x20
		[SerializeField]
		private CandyText label; // 0x28
		[SerializeField]
		private RectTransform content; // 0x30
		[Tooltip("Drawn over the card frame's ring, recoloring it to the Ribbon purple")]
		[SerializeField]
		private Image frame; // 0x38
		[Tooltip("Rotated so its rounded corner fills the card frame's bottom-right interior corner")]
		[SerializeField]
		private Image pillBackground; // 0x40

		// Methods

		// RVA: 0x4A6C15C Offset: 0x4A6C15C VA: 0x4A6C15C
		public static void AddTo(Image background, Transform drawnBelow) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6C520 Offset: 0x4A6C520 VA: 0x4A6C520
		private void Setup(string ribbonId, int level) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6C628 Offset: 0x4A6C628 VA: 0x4A6C628
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6C630 Offset: 0x4A6C630 VA: 0x4A6C630
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
