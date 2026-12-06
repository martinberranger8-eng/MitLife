namespace Game.Genesis.BluePrints
{
	public class BluePrintApplyEffect : IBluePrint, IAbortBlueprintChainOnFailure, ISuppressFollowUp // TypeDefIndex: 8217
	{
		// Fields
		private const int ChaosDeathType = 2;
		private const string ChaosDeathReason = "was consumed by wild magic";
		[CompilerGenerated]
		private bool <DeferChaosDeathToAuthoredFlow>k__BackingField; // 0x10
		private BluePrintData _data; // 0x18
		private string _rawCell; // 0x20
		private bool _parsed; // 0x28
		private string _resolvedCell; // 0x30
		private EffectParseResult _parse; // 0x38
		private bool _isChaosCell; // 0x40
		private EffectTargetKind _targetKind; // 0x44
		private string _membersContainer; // 0x48
		private string _membersCollection; // 0x50
		private string _membersPredicateProperty; // 0x58
		private string _membersPredicateOp; // 0x60
		private string _membersPredicateValue; // 0x68
		private string _qualifierError; // 0x70
		private string _actorNpcId; // 0x78
		private string _actorAnnualRole; // 0x80
		private SimEntity _actorAnnualOriginal; // 0x88
		private Life _actorLife; // 0x90
		private SimHero _actorHero; // 0x98
		private ScenarioBase _actorCard; // 0xA0
		private GenesisActorEffectContext.OriginalNpc[] _actorOriginalNpcs; // 0xA8
		private GenesisActorEffectContext _actorContext; // 0xB0
		private bool _actorApplied; // 0xB8
		private GenesisActorEffectReceipt _actorReceipt; // 0xC0
		private bool _chaosResolved; // 0xC8
		private bool _chaosSucceeded; // 0xC9
		private bool _chaosRoutesDeath; // 0xCA
		private Scenario _chaosDeathScenario; // 0xD0
		private bool _lastFailurePrecondition; // 0xD8
		private EffectResultRecord _lastResult; // 0xE0
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0xE8

		// Properties
		internal bool DeferChaosDeathToAuthoredFlow { get; set; }
		public BluePrintType BluePrintType { get; set; }
		public bool LastFailureWasPrecondition { get; }
		public EffectResultRecord LastResult { get; }
		public GenesisActorEffectReceipt LastActorReceipt { get; }
		private bool HasActorQualifier { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4930870 Offset: 0x4930870 VA: 0x4930870
		internal bool get_DeferChaosDeathToAuthoredFlow() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4930878 Offset: 0x4930878 VA: 0x4930878
		internal void set_DeferChaosDeathToAuthoredFlow(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4930880 Offset: 0x4930880 VA: 0x4930880 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4930888 Offset: 0x4930888 VA: 0x4930888 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4930890 Offset: 0x4930890 VA: 0x4930890
		public bool get_LastFailureWasPrecondition() { throw new System.NotImplementedException(); }


		// RVA: 0x4930898 Offset: 0x4930898 VA: 0x4930898
		public EffectResultRecord get_LastResult() { throw new System.NotImplementedException(); }


		// RVA: 0x49308A0 Offset: 0x49308A0 VA: 0x49308A0
		public GenesisActorEffectReceipt get_LastActorReceipt() { throw new System.NotImplementedException(); }


		// RVA: 0x49308A8 Offset: 0x49308A8 VA: 0x49308A8
		private bool get_HasActorQualifier() { throw new System.NotImplementedException(); }


		// RVA: 0x492CF14 Offset: 0x492CF14 VA: 0x492CF14 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x49308C8 Offset: 0x49308C8 VA: 0x49308C8 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4931774 Offset: 0x4931774 VA: 0x4931774
		private static bool RejectActor(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x49320BC Offset: 0x49320BC VA: 0x49320BC
		private bool TryValidateCellForTarget(EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x49334E4 Offset: 0x49334E4 VA: 0x49334E4
		private bool TryApplyCellToTarget(EffectTarget target, EffectResultRecord report) { throw new System.NotImplementedException(); }


		// RVA: 0x49315EC Offset: 0x49315EC VA: 0x49315EC
		private void EnsureParsed() { throw new System.NotImplementedException(); }


		// RVA: 0x4931F4C Offset: 0x4931F4C VA: 0x4931F4C
		private bool TryResolveTargets(out List<EffectTarget> targets, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4934080 Offset: 0x4934080 VA: 0x4934080
		private bool TryResolveTarget(out EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4933DAC Offset: 0x4933DAC VA: 0x4933DAC
		private static bool ContainsChaos(IReadOnlyList<EffectToken> tokens) { throw new System.NotImplementedException(); }


		// RVA: 0x493182C Offset: 0x493182C VA: 0x493182C
		private void EnsureChaosResolved() { throw new System.NotImplementedException(); }


		// RVA: 0x49341EC Offset: 0x49341EC VA: 0x49341EC
		private Scenario BuildChaosDeathScenario() { throw new System.NotImplementedException(); }


		// RVA: 0x4931DCC Offset: 0x4931DCC VA: 0x4931DCC
		private static bool IsExecutableToken(EffectToken token) { throw new System.NotImplementedException(); }


		// RVA: 0x49342E0 Offset: 0x49342E0 VA: 0x49342E0
		internal static bool CanExecuteForTarget(string cell, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x4934628 Offset: 0x4934628 VA: 0x4934628
		private static bool TargetColumnAdmits(EffectToken token, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x4934964 Offset: 0x4934964 VA: 0x4934964 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4933D9C Offset: 0x4933D9C VA: 0x4933D9C
		private string ResolveCell(string cell) { throw new System.NotImplementedException(); }


		// RVA: 0x49349B8 Offset: 0x49349B8 VA: 0x49349B8
		internal static string ResolveCell(string cell, BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x492CF0C Offset: 0x492CF0C VA: 0x492CF0C
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4934A9C Offset: 0x4934A9C VA: 0x4934A9C
		private bool <ConditionSelected>b__48_1() { throw new System.NotImplementedException(); }

	}

}
