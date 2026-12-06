namespace Game.GuidedExperiences
{
	[RequireComponent(typeof(Image))]
	public sealed class FingerPointer : PointerBase // TypeDefIndex: 8933
	{
		// Fields
		public const string SpritePath = "images/guided_finger";
		[SerializeField]
		private float heightOfScreen; // 0x44
		[SerializeField]
		private float moveSmoothTime; // 0x48
		[SerializeField]
		private float bobScale; // 0x4C
		[SerializeField]
		private float bobSpeed; // 0x50
		private RectTransform _rect; // 0x58
		private Vector3 _velocity; // 0x60

		// Methods

		// RVA: 0x4A83FEC Offset: 0x4A83FEC VA: 0x4A83FEC Slot: 4
		protected override void Awake() { throw new System.NotImplementedException(); }

		// RVA: 0x4A84388 Offset: 0x4A84388 VA: 0x4A84388
		private void OnEnable() { throw new System.NotImplementedException(); }

		// RVA: 0x4A84574 Offset: 0x4A84574 VA: 0x4A84574 Slot: 6
		protected override void OnMoveTo(RectTransform target, bool instant) { throw new System.NotImplementedException(); }

		// RVA: 0x4A84804 Offset: 0x4A84804 VA: 0x4A84804 Slot: 7
		protected override void OnTick(RectTransform target, float deltaTime) { throw new System.NotImplementedException(); }

		// RVA: 0x4A84994 Offset: 0x4A84994 VA: 0x4A84994 Slot: 8
		protected override void OnHide() { throw new System.NotImplementedException(); }

		// RVA: 0x4A8438C Offset: 0x4A8438C VA: 0x4A8438C
		private void ResizeToScreen() { throw new System.NotImplementedException(); }

		// RVA: 0x4A84AB0 Offset: 0x4A84AB0 VA: 0x4A84AB0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
