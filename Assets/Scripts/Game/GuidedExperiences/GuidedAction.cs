namespace Game.GuidedExperiences
{
	public abstract class GuidedAction // TypeDefIndex: 8918
	{
		// Fields
		[CompilerGenerated]
		private bool <IsComplete>k__BackingField; // 0x10
		[CompilerGenerated]
		private GuidedExperienceManager <Manager>k__BackingField; // 0x18

		// Properties
		public bool IsComplete { get; set; }
		public virtual bool BlocksStep { get; }
		protected GuidedExperienceManager Manager { get; set; }
		protected IGuidedExperienceView View { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A7AE28 Offset: 0x4A7AE28 VA: 0x4A7AE28
		public bool get_IsComplete() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A7AE30 Offset: 0x4A7AE30 VA: 0x4A7AE30
		private void set_IsComplete(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AE38 Offset: 0x4A7AE38 VA: 0x4A7AE38 Slot: 4
		public virtual bool get_BlocksStep() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A7AE40 Offset: 0x4A7AE40 VA: 0x4A7AE40
		protected GuidedExperienceManager get_Manager() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A7AE48 Offset: 0x4A7AE48 VA: 0x4A7AE48
		private void set_Manager(GuidedExperienceManager value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7A6E0 Offset: 0x4A7A6E0 VA: 0x4A7A6E0
		protected IGuidedExperienceView get_View() { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AE50 Offset: 0x4A7AE50 VA: 0x4A7AE50
		internal void Begin(GuidedExperienceManager manager) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AE64 Offset: 0x4A7AE64 VA: 0x4A7AE64
		internal void Tick(float deltaTime) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AE70 Offset: 0x4A7AE70 VA: 0x4A7AE70
		internal void End() { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AE7C Offset: 0x4A7AE7C VA: 0x4A7AE7C Slot: 5
		protected virtual void OnBegin() { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AE80 Offset: 0x4A7AE80 VA: 0x4A7AE80 Slot: 6
		protected virtual void OnTick(float deltaTime) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AE84 Offset: 0x4A7AE84 VA: 0x4A7AE84 Slot: 7
		protected virtual void OnEnd() { throw new System.NotImplementedException(); }

		// RVA: 0x4A794CC Offset: 0x4A794CC VA: 0x4A794CC
		protected void Complete() { throw new System.NotImplementedException(); }

		// RVA: 0x4A79284 Offset: 0x4A79284 VA: 0x4A79284
		protected void .ctor() { throw new System.NotImplementedException(); }
	}

}
