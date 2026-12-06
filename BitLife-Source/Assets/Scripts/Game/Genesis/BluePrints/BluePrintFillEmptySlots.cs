namespace Game.Genesis.BluePrints
{
	public class BluePrintFillEmptySlots : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8320
	{
		// Fields
		private string _root; // 0x10
		private string _cluster; // 0x18
		private string _entityType; // 0x20
		private List<KeyValuePair<string, string>> _fillProperties; // 0x28
		private BluePrintData _data; // 0x30
		private bool _parsed; // 0x38
		private bool _replaceNonLiving; // 0x39
		private Life _vacancyLife; // 0x40
		private GenesisEntityContainer _vacancyStore; // 0x48
		private SimHero _vacancyHero; // 0x50
		private SimHero _vacancyGameHero; // 0x58
		private int _vacancyAge; // 0x60
		private IGenesisEntity _vacancyHolder; // 0x68
		private GenesisFeatureContainer _vacancyContainer; // 0x70
		private string _vacancyOwnerId; // 0x78
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x80

		// Properties
		public BluePrintType BluePrintType { get; set; }
		public string Root { get; }
		public string Cluster { get; }
		public string EntityType { get; }
		public bool Parsed { get; }
		public bool ReplacesNonLiving { get; }
		public IReadOnlyList<KeyValuePair<string, string>> FillProperties { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x495FF34 Offset: 0x495FF34 VA: 0x495FF34 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x495FF3C Offset: 0x495FF3C VA: 0x495FF3C Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x495FF44 Offset: 0x495FF44 VA: 0x495FF44 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4960B00 Offset: 0x4960B00 VA: 0x4960B00 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4963E6C Offset: 0x4963E6C VA: 0x4963E6C Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4960494 Offset: 0x4960494 VA: 0x4960494
		private bool TryReadVacancyOption(ref string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x49608E8 Offset: 0x49608E8 VA: 0x49608E8
		private bool TryResolveVacancyHolder(out IGenesisEntity holder, out GenesisFeatureContainer container) { throw new System.NotImplementedException(); }


		// RVA: 0x4963E74 Offset: 0x4963E74 VA: 0x4963E74
		private bool VacancyContextMatches() { throw new System.NotImplementedException(); }


		// RVA: 0x4963FE4 Offset: 0x4963FE4 VA: 0x4963FE4
		private bool VacancyReferencesMatch(Dictionary<string, BluePrintFillEmptySlots.VacancyReference> expected) { throw new System.NotImplementedException(); }


		// RVA: 0x4961B1C Offset: 0x4961B1C VA: 0x4961B1C
		private bool FillNonLivingSlots() { throw new System.NotImplementedException(); }


		// RVA: 0x4962AA0 Offset: 0x4962AA0 VA: 0x4962AA0
		private bool TryResolveHolder(Life life, out IGenesisEntity holderEntity, out GenesisFeatureContainer holderContainer) { throw new System.NotImplementedException(); }


		// RVA: 0x4963590 Offset: 0x4963590 VA: 0x4963590
		private IGenesisEntity CreateFillEntity(BluePrintFillEmptySlots.FillPlan plan, List<string> createdObjects, List<SimEntity> createdNpcs) { throw new System.NotImplementedException(); }


		// RVA: 0x496313C Offset: 0x496313C VA: 0x496313C
		private bool TryPrepareNpcCreationParams(Dictionary<string, string> resolvedProperties, out BluePrintFillEmptySlots.NpcCreationParams npcParams) { throw new System.NotImplementedException(); }


		// RVA: 0x49642C8 Offset: 0x49642C8 VA: 0x49642C8
		private static void ApplyNpcNameOverrides(SimEntity npc, Dictionary<string, string> customProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x49646EC Offset: 0x49646EC VA: 0x49646EC
		private static string ReadFirstAvailable(Dictionary<string, string> properties, string[] keys) { throw new System.NotImplementedException(); }


		// RVA: 0x49644CC Offset: 0x49644CC VA: 0x49644CC
		private static bool TryParseGenderOverride(string value, out Nullable<int> overrideGender) { throw new System.NotImplementedException(); }


		// RVA: 0x4963CFC Offset: 0x4963CFC VA: 0x4963CFC
		private bool AssignThroughAssignSlot(string referenceProperty, string entityId) { throw new System.NotImplementedException(); }


		// RVA: 0x4963980 Offset: 0x4963980 VA: 0x4963980
		private void RollBack(Life life, IGenesisEntity holderEntity, GenesisFeatureContainer holderContainer, List<string> createdObjects, List<SimEntity> createdNpcs, List<string> filledReferences) { throw new System.NotImplementedException(); }


		// RVA: 0x4960664 Offset: 0x4960664 VA: 0x4960664
		private bool TryParseProperties(string propsString) { throw new System.NotImplementedException(); }


		// RVA: 0x4962D28 Offset: 0x4962D28 VA: 0x4962D28
		private bool TryResolveFillProperties(out Dictionary<string, string> resolvedProperties) { throw new System.NotImplementedException(); }


		// RVA: 0x49647D4 Offset: 0x49647D4 VA: 0x49647D4
		private string ResolvePropertyValue(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x49648AC Offset: 0x49648AC VA: 0x49648AC
		private static bool ContainsResolutionSyntax(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4964970 Offset: 0x4964970 VA: 0x4964970
		public string get_Root() { throw new System.NotImplementedException(); }


		// RVA: 0x4964978 Offset: 0x4964978 VA: 0x4964978
		public string get_Cluster() { throw new System.NotImplementedException(); }


		// RVA: 0x4964980 Offset: 0x4964980 VA: 0x4964980
		public string get_EntityType() { throw new System.NotImplementedException(); }


		// RVA: 0x4964988 Offset: 0x4964988 VA: 0x4964988
		public bool get_Parsed() { throw new System.NotImplementedException(); }


		// RVA: 0x4964990 Offset: 0x4964990 VA: 0x4964990
		public bool get_ReplacesNonLiving() { throw new System.NotImplementedException(); }


		// RVA: 0x4964998 Offset: 0x4964998 VA: 0x4964998
		public IReadOnlyList<KeyValuePair<string, string>> get_FillProperties() { throw new System.NotImplementedException(); }

		// RVA: 0x49649A0 Offset: 0x49649A0 VA: 0x49649A0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
