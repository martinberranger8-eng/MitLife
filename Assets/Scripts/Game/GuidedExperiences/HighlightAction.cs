namespace Game.GuidedExperiences
{
	public sealed class HighlightAction : GuidedAction // TypeDefIndex: 8914
	{
		// Fields
		private readonly string[] _ids; // 0x20
		private readonly float _seconds; // 0x28
		private readonly HighlightStyle _style; // 0x30
		private readonly Func<bool> _until; // 0x38
		private readonly Action _onTapped; // 0x40
		private readonly bool _completeOnTap; // 0x48
		private readonly List<UIComponent> _targets; // 0x50
		private float _elapsed; // 0x58
		private bool _shown; // 0x5C

		// Methods

		// RVA: 0x4A7964C Offset: 0x4A7964C VA: 0x4A7964C
		public void .ctor(string[] ids, float seconds = -1, HighlightStyle style, Func<bool> until, Action onTapped, bool completeOnTap = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4A79744 Offset: 0x4A79744 VA: 0x4A79744
		public void .ctor(string id, float seconds = -1, HighlightStyle style, Func<bool> until, Action onTapped, bool completeOnTap = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4A79800 Offset: 0x4A79800 VA: 0x4A79800 Slot: 5
		protected override void OnBegin() { throw new System.NotImplementedException(); }

		// RVA: 0x4A79EB0 Offset: 0x4A79EB0 VA: 0x4A79EB0 Slot: 6
		protected override void OnTick(float deltaTime) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7A2A0 Offset: 0x4A7A2A0 VA: 0x4A7A2A0 Slot: 7
		protected override void OnEnd() { throw new System.NotImplementedException(); }

		// RVA: 0x4A7A76C Offset: 0x4A7A76C VA: 0x4A7A76C
		private void OnComponentChanged(UIComponent component) { throw new System.NotImplementedException(); }

		// RVA: 0x4A79B08 Offset: 0x4A79B08 VA: 0x4A79B08
		private void Refresh() { throw new System.NotImplementedException(); }

		// RVA: 0x4A79F54 Offset: 0x4A79F54 VA: 0x4A79F54
		private bool WasTargetTapped() { throw new System.NotImplementedException(); }
	}

}
