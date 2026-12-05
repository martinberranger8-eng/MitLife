namespace Game.Genesis.BluePrints.Casting
{
	public sealed class CastPipeline // TypeDefIndex: 8393
	{
		// Fields
		public const string DefaultCastSheetId = "tableCastSheet";
		public const string RetortItemIdMemoryKey = "cast_retort_item_id";
		public const string RetortEffectMemoryKey = "cast_retort_effect";
		public const string RetortAppliedMemoryKey = "cast_retort_applied";
		public const string FailureReasonMemoryKey = "cast_failure_reason";
		public const string FatalReceiptTargetMemoryKey = "mm_fatal_ack_target";
		public const string FatalReceiptItemMemoryKey = "mm_fatal_ack_item";
		public const string FatalReceiptCauseMemoryKey = "mm_fatal_ack_cause";
		private readonly ScenarioController _controller; // 0x10
		private readonly string _sheetId; // 0x18
		private readonly bool _deferOutcomeEvent; // 0x20
		private CastSheetTable _table; // 0x28

		// Methods

		// RVA: 0x4989618 Offset: 0x4989618 VA: 0x4989618
		public void .ctor(ScenarioController controller, string sheetId = "tableCastSheet", bool deferOutcomeEvent = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49896A8 Offset: 0x49896A8 VA: 0x49896A8
		public CastResult Run(CastArguments.Result args) { throw new System.NotImplementedException(); }

		// RVA: 0x4989BB0 Offset: 0x4989BB0 VA: 0x4989BB0
		internal CastResult Resolve(CastArguments.Result args, CastSheetRow row, CastTargetKind targetKind, EffectTarget target, SimPerson targetPerson) { throw new System.NotImplementedException(); }

		// RVA: 0x4989A28 Offset: 0x4989A28 VA: 0x4989A28
		private bool TryResolveTarget(CastArguments.Result args, out CastTargetKind targetKind, out EffectTarget target, out SimPerson targetPerson, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x498C7D0 Offset: 0x498C7D0 VA: 0x498C7D0
		private bool TryStageSelector(string selector, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x498BED8 Offset: 0x498BED8 VA: 0x498BED8
		private bool TryApplyEffect(CastSheetRow row, CastTargetKind targetKind, EffectTarget target, bool isChaos, bool authoredChaosDeath, out Scenario nextScenario, out bool nextIsFallback, out bool preconditionRefused, out EffectResultRecord effectResult, out bool killDeferredToAck, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x498A990 Offset: 0x498A990 VA: 0x498A990
		private static bool IsPot28SupportedHero(SimHero hero) { throw new System.NotImplementedException(); }

		// RVA: 0x498C9B4 Offset: 0x498C9B4 VA: 0x498C9B4
		private Scenario BuildSpecialFlowHandoff(CastSheetRow row, CastTargetKind targetKind) { throw new System.NotImplementedException(); }

		// RVA: 0x498B5E4 Offset: 0x498B5E4 VA: 0x498B5E4
		private void SpendCost(string statToken, int costAmount) { throw new System.NotImplementedException(); }

		// RVA: 0x498B52C Offset: 0x498B52C VA: 0x498B52C
		private static bool HeroCanAfford(string statToken, int costAmount) { throw new System.NotImplementedException(); }

		// RVA: 0x498C548 Offset: 0x498C548 VA: 0x498C548
		private void CastRetort(CastSheetRow row, CastResult result) { throw new System.NotImplementedException(); }

		// RVA: 0x498ADCC Offset: 0x498ADCC VA: 0x498ADCC
		private CastResult Finish(CastResult result, CastSheetRow row, CastTargetKind targetKind, CastOutcome outcome, IGenesisEntity heldPotion, EffectResultRecord effectResult, string failureReason, Action onCommitted) { throw new System.NotImplementedException(); }

		// RVA: 0x498D0D0 Offset: 0x498D0D0 VA: 0x498D0D0
		private bool Record(CastSheetRow row, CastTargetKind targetKind, CastOutcome outcome, IGenesisEntity heldPotion, EffectResultRecord effectResult, out BluePrintEmitEvent outcomeEvent, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x498DA58 Offset: 0x498DA58 VA: 0x498DA58
		private bool WriteGiftResult(EffectResultRecord r, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x498E16C Offset: 0x498E16C VA: 0x498E16C
		private bool TryWriteGiftProp(string property, string value, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x498D51C Offset: 0x498D51C VA: 0x498D51C
		private static bool OutcomeSpentCost(CastOutcome outcome) { throw new System.NotImplementedException(); }

		// RVA: 0x498D5C0 Offset: 0x498D5C0 VA: 0x498D5C0
		private bool RunGfcModify(string cell, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x498D774 Offset: 0x498D774 VA: 0x498D774
		private bool RunGfcSetString(string property, string value, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x498DEA4 Offset: 0x498DEA4 VA: 0x498DEA4
		private bool PrepareCastOutcome(string alignment, out BluePrintEmitEvent outcomeEvent, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x498D8F0 Offset: 0x498D8F0 VA: 0x498D8F0
		private static string KindToken(CastItemKind kind) { throw new System.NotImplementedException(); }

		// RVA: 0x498D95C Offset: 0x498D95C VA: 0x498D95C
		private static string TargetKindToken(CastTargetKind targetKind) { throw new System.NotImplementedException(); }

		// RVA: 0x498D9C8 Offset: 0x498D9C8 VA: 0x498D9C8
		private static string AlignmentToken(CastAlignment alignment) { throw new System.NotImplementedException(); }

		// RVA: 0x498D52C Offset: 0x498D52C VA: 0x498D52C
		private static string HeroWideCounterProp(CastItemKind kind, CastTargetKind targetKind) { throw new System.NotImplementedException(); }

		// RVA: 0x498D6E4 Offset: 0x498D6E4 VA: 0x498D6E4
		private static string ItemCounterKey(CastSheetRow row) { throw new System.NotImplementedException(); }

		// RVA: 0x498A914 Offset: 0x498A914 VA: 0x498A914
		private static bool IsChaosItem(CastSheetRow row) { throw new System.NotImplementedException(); }
	}

}
