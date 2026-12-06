namespace Game.Genesis.BluePrints.Effects
{
	internal sealed class GenesisActorEffectContext // TypeDefIndex: 8376
	{
		// Fields
		[CompilerGenerated]
		private readonly Life <OriginalLife>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly SimPerson <OriginalActor>k__BackingField; // 0x18
		[CompilerGenerated]
		private readonly ScenarioBase <OriginalCard>k__BackingField; // 0x20
		[CompilerGenerated]
		private readonly ScenarioController <Controller>k__BackingField; // 0x28
		[CompilerGenerated]
		private readonly string <ActorId>k__BackingField; // 0x30
		private readonly SimHero _hero; // 0x38
		private readonly SimEntity _actorEntity; // 0x40
		private readonly IReadOnlyList<GenesisActorEffectContext.OriginalNpc> _originalNpcs; // 0x48
		private readonly Func<bool> _sourceBindingIsCurrent; // 0x50

		// Properties
		internal Life OriginalLife { get; }
		internal SimPerson OriginalActor { get; }
		internal ScenarioBase OriginalCard { get; }
		internal ScenarioController Controller { get; }
		internal string ActorId { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4983418 Offset: 0x4983418 VA: 0x4983418
		internal Life get_OriginalLife() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4983420 Offset: 0x4983420 VA: 0x4983420
		internal SimPerson get_OriginalActor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4983428 Offset: 0x4983428 VA: 0x4983428
		internal ScenarioBase get_OriginalCard() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4983430 Offset: 0x4983430 VA: 0x4983430
		internal ScenarioController get_Controller() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4983438 Offset: 0x4983438 VA: 0x4983438
		internal string get_ActorId() { throw new System.NotImplementedException(); }

		// RVA: 0x4983440 Offset: 0x4983440 VA: 0x4983440
		private void .ctor(Life life, SimHero hero, ScenarioBase card, ScenarioController controller, SimEntity actor, string actorId, IReadOnlyList<GenesisActorEffectContext.OriginalNpc> originalNpcs, Func<bool> sourceBindingIsCurrent) { throw new System.NotImplementedException(); }

		// RVA: 0x498358C Offset: 0x498358C VA: 0x498358C
		internal static bool TryCreate(Life life, SimHero hero, ScenarioBase card, ScenarioController controller, string actorId, IReadOnlyList<EffectTarget> targets, IReadOnlyList<GenesisActorEffectContext.OriginalNpc> originalNpcs, out GenesisActorEffectContext context, Func<bool> sourceBindingIsCurrent) { throw new System.NotImplementedException(); }

		// RVA: 0x4983B24 Offset: 0x4983B24 VA: 0x4983B24
		internal bool IsCurrent() { throw new System.NotImplementedException(); }

		// RVA: 0x4983C68 Offset: 0x4983C68 VA: 0x4983C68
		internal bool TargetIsOriginalAndAlive(EffectTarget target) { throw new System.NotImplementedException(); }

		// RVA: 0x4983E40 Offset: 0x4983E40 VA: 0x4983E40
		private bool IsRegisteredOriginal(SimEntity expected) { throw new System.NotImplementedException(); }

		// RVA: 0x498310C Offset: 0x498310C VA: 0x498310C
		internal SimPerson OriginalPersonFor(EffectTarget target) { throw new System.NotImplementedException(); }

		// RVA: 0x4983230 Offset: 0x4983230 VA: 0x4983230
		internal string OriginalIdFor(EffectTarget target) { throw new System.NotImplementedException(); }

		// RVA: 0x49841B8 Offset: 0x49841B8 VA: 0x49841B8
		internal static SimPerson Person(EffectTarget target) { throw new System.NotImplementedException(); }
	}

}
