namespace Game.Genesis.BluePrints.Effects
{
	public sealed class GenesisActorEffectReceipt // TypeDefIndex: 8369
	{
		// Fields
		public const string MemoryKey = "actor_effect_receipt";
		[CompilerGenerated]
		private readonly string <ActorId>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly string <EffectCell>k__BackingField; // 0x18
		[CompilerGenerated]
		private readonly IReadOnlyList<GenesisActorEffectReceipt.TargetReceipt> <Targets>k__BackingField; // 0x20
		[CompilerGenerated]
		private readonly Life <OriginalLife>k__BackingField; // 0x28
		[CompilerGenerated]
		private readonly SimPerson <OriginalActor>k__BackingField; // 0x30
		[CompilerGenerated]
		private readonly ScenarioBase <OriginalCard>k__BackingField; // 0x38
		[CompilerGenerated]
		private readonly ScenarioController <OriginalController>k__BackingField; // 0x40

		// Properties
		public string SourceKind { get; }
		public string ActorId { get; }
		public string EffectCell { get; }
		public IReadOnlyList<GenesisActorEffectReceipt.TargetReceipt> Targets { get; }
		internal Life OriginalLife { get; }
		internal SimPerson OriginalActor { get; }
		internal ScenarioBase OriginalCard { get; }
		internal ScenarioController OriginalController { get; }

		// Methods

		// RVA: 0x4982BA8 Offset: 0x4982BA8 VA: 0x4982BA8
		public string get_SourceKind() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4982BEC Offset: 0x4982BEC VA: 0x4982BEC
		public string get_ActorId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4982BF4 Offset: 0x4982BF4 VA: 0x4982BF4
		public string get_EffectCell() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4982BFC Offset: 0x4982BFC VA: 0x4982BFC
		public IReadOnlyList<GenesisActorEffectReceipt.TargetReceipt> get_Targets() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4982C04 Offset: 0x4982C04 VA: 0x4982C04
		internal Life get_OriginalLife() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4982C0C Offset: 0x4982C0C VA: 0x4982C0C
		internal SimPerson get_OriginalActor() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4982C14 Offset: 0x4982C14 VA: 0x4982C14
		internal ScenarioBase get_OriginalCard() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4982C1C Offset: 0x4982C1C VA: 0x4982C1C
		internal ScenarioController get_OriginalController() { throw new System.NotImplementedException(); }


		// RVA: 0x4982C24 Offset: 0x4982C24 VA: 0x4982C24
		internal void .ctor(GenesisActorEffectContext source, string effectCell, IReadOnlyList<EffectTarget> targets) { throw new System.NotImplementedException(); }
	}

}
