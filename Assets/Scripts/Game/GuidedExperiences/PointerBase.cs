namespace Game.GuidedExperiences
{
	[RequireComponent(typeof(Canvas))]
	public abstract class PointerBase : MonoBehaviour // TypeDefIndex: 8940
	{
		// Fields
		private readonly List<RectTransform> _targets; // 0x20
		private int _index; // 0x28
		private float _timer; // 0x2C
		private bool _onFirst; // 0x30
		private Vector2 _offset; // 0x34
		private Vector2 _anchor; // 0x3C

		// Properties
		protected RectTransform CurrentTarget { get; }

		// Methods

		// RVA: 0x4A89630 Offset: 0x4A89630 VA: 0x4A89630
		protected RectTransform get_CurrentTarget() { throw new System.NotImplementedException(); }

		// RVA: 0x4A84308 Offset: 0x4A84308 VA: 0x4A84308 Slot: 4
		protected virtual void Awake() { throw new System.NotImplementedException(); }

		// RVA: 0x4A86C24 Offset: 0x4A86C24 VA: 0x4A86C24
		public void Show(IReadOnlyList<RectTransform> targets, Vector2 offset, Nullable<Vector2> anchor) { throw new System.NotImplementedException(); }

		// RVA: 0x4A87A48 Offset: 0x4A87A48 VA: 0x4A87A48
		public void Hide() { throw new System.NotImplementedException(); }

		// RVA: 0x4A896B0 Offset: 0x4A896B0 VA: 0x4A896B0 Slot: 5
		protected virtual void Update() { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1 Slot: 6
		protected abstract void OnMoveTo(RectTransform target, bool instant);

		// RVA: 0x4A8996C Offset: 0x4A8996C VA: 0x4A8996C Slot: 7
		protected virtual void OnTick(RectTransform target, float deltaTime) { throw new System.NotImplementedException(); }

		// RVA: 0x4A89970 Offset: 0x4A89970 VA: 0x4A89970 Slot: 8
		protected virtual void OnHide() { throw new System.NotImplementedException(); }

		// RVA: 0x4A84618 Offset: 0x4A84618 VA: 0x4A84618
		protected Vector3 WorldPointFor(RectTransform target) { throw new System.NotImplementedException(); }

		// RVA: 0x4A84B44 Offset: 0x4A84B44 VA: 0x4A84B44
		protected void .ctor() { throw new System.NotImplementedException(); }
	}

}
