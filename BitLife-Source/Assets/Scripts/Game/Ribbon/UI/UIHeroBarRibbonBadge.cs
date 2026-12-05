namespace Game.Ribbon.UI
{
	[RequireComponent(typeof(RectTransform))]
	public class UIHeroBarRibbonBadge : MonoBehaviour // TypeDefIndex: 8840
	{
		// Fields
		[SerializeField]
		private GameObject content; // 0x20
		[SerializeField]
		private GameObject pill; // 0x28
		[SerializeField]
		private float tabOnlyWidth; // 0x30
		[SerializeField]
		private SpriteAtlasResourceImage ribbonIcon; // 0x38
		[SerializeField]
		private CandyText label; // 0x40
		[SerializeField]
		private CandyButton button; // 0x48
		[SerializeField]
		private CandyButton detailButton; // 0x50
		[SerializeField]
		private RectTransform dotHost; // 0x58
		[CompilerGenerated]
		private Action<bool> VisibilityChanged; // 0x60
		private const float DOT_SIZE = 28;
		private static readonly Vector2 DOT_INSET; // 0x0
		private static readonly Vector3[] Corners; // 0x8
		private RectTransform _rect; // 0x68
		private float _fullWidth; // 0x70

		// Properties
		public bool IsShown { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A5B60C Offset: 0x4A5B60C VA: 0x4A5B60C
		public void add_VisibilityChanged(Action<bool> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5B6C0 Offset: 0x4A5B6C0 VA: 0x4A5B6C0
		public void remove_VisibilityChanged(Action<bool> value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5B774 Offset: 0x4A5B774 VA: 0x4A5B774
		public bool get_IsShown() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5B82C Offset: 0x4A5B82C VA: 0x4A5B82C
		public float GetVisibleLeftEdge(RectTransform space) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5B9D8 Offset: 0x4A5B9D8 VA: 0x4A5B9D8
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5BD98 Offset: 0x4A5BD98 VA: 0x4A5BD98
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5C060 Offset: 0x4A5C060 VA: 0x4A5C060
		private void OnLanguageChanged(string language) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5C0C8 Offset: 0x4A5C0C8 VA: 0x4A5C0C8
		public void Refresh() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5C624 Offset: 0x4A5C624 VA: 0x4A5C624
		private void OnEquippedChanged(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5C41C Offset: 0x4A5C41C VA: 0x4A5C41C
		private void RefreshDot() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5CB88 Offset: 0x4A5CB88 VA: 0x4A5CB88
		private static void OnListClicked() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5CC28 Offset: 0x4A5CC28 VA: 0x4A5CC28
		private static void OnDetailClicked() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5CD7C Offset: 0x4A5CD7C VA: 0x4A5CD7C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A5CD8C Offset: 0x4A5CD8C VA: 0x4A5CD8C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
