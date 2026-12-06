namespace Backend.Code.Models
{
	public class UseFunctionItem : IMyStuffUseCheck // TypeDefIndex: 9694
	{
		// Fields
		private const string Pets = "pets";
		private const string Parents = "parents";
		private const string Fame = "fame";
		private const string Lover = "lover";
		private const string VampireEssenceFull = "vampire_essence_full";
		private const string ActorReputationFull = "actor_reputation_full";
		private const string MusicianPopularityFull = "musician_popularity_full";
		private const string CultCharismaFull = "cult_charisma_full";
		private const string ProathleteFull = "proathlete_full";
		private readonly MyStuffFunction _function; // 0x10
		[CompilerGenerated]
		private StuffItem <Item>k__BackingField; // 0x18

		// Properties
		public bool RequiresScenario { get; }
		public StuffItem Item { get; set; }

		// Methods

		// RVA: 0x4B7C2D4 Offset: 0x4B7C2D4 VA: 0x4B7C2D4 Slot: 10
		public bool get_RequiresScenario() { throw new System.NotImplementedException(); }


		// RVA: 0x4B7C2DC Offset: 0x4B7C2DC VA: 0x4B7C2DC
		public void .ctor(MyStuffFunction functionIntValue) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B7C308 Offset: 0x4B7C308 VA: 0x4B7C308 Slot: 8
		public StuffItem get_Item() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B7C310 Offset: 0x4B7C310 VA: 0x4B7C310 Slot: 9
		public void set_Item(StuffItem value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B7C318 Offset: 0x4B7C318 VA: 0x4B7C318 Slot: 5
		public void PreDownload(Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B7C334 Offset: 0x4B7C334 VA: 0x4B7C334 Slot: 4
		public bool CanExecute() { throw new System.NotImplementedException(); }


		// RVA: 0x4B7CB50 Offset: 0x4B7CB50 VA: 0x4B7CB50 Slot: 6
		public void ExecutePowerUp() { throw new System.NotImplementedException(); }


		// RVA: 0x4B7CDA8 Offset: 0x4B7CDA8 VA: 0x4B7CDA8 Slot: 7
		public int GetLastIntResult() { throw new System.NotImplementedException(); }


		// RVA: 0x4B7CDB0 Offset: 0x4B7CDB0 VA: 0x4B7CDB0 Slot: 11
		public string GetErrorMessage() { throw new System.NotImplementedException(); }


		// RVA: 0x4B7CFB0 Offset: 0x4B7CFB0 VA: 0x4B7CFB0
		private string GtStatsPotionErrorMessage(string functionType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B7C448 Offset: 0x4B7C448 VA: 0x4B7C448
		private bool CheckFunction(string functionType) { throw new System.NotImplementedException(); }

	}

}
