namespace Backend
{
	public class StuffItem : IStuffItem // TypeDefIndex: 9556
	{
		// Fields
		public string ITEM_ID; // 0x10
		[CompilerGenerated]
		private int <Amount>k__BackingField; // 0x18
		[CompilerGenerated]
		private int <TimeRemaining>k__BackingField; // 0x1C
		[CompilerGenerated]
		private int <MinutesAvailable>k__BackingField; // 0x20
		[JsonProperty("isCurrency")]
		public bool IsCurrency; // 0x24
		[JsonProperty("hideInGame")]
		public bool HideInGame; // 0x25

		// Properties
		[JsonProperty("amount")]
		public int Amount { get; set; }
		[JsonProperty("timeRemaining")]
		public int TimeRemaining { get; set; }
		public int MinutesAvailable { get; set; }
		public string ItemName { get; }
		public string PowerUp { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B55A30 Offset: 0x4B55A30 VA: 0x4B55A30 Slot: 4
		public int get_Amount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B55A38 Offset: 0x4B55A38 VA: 0x4B55A38 Slot: 5
		public void set_Amount(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B55A40 Offset: 0x4B55A40 VA: 0x4B55A40
		public int get_TimeRemaining() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B55A48 Offset: 0x4B55A48 VA: 0x4B55A48
		public void set_TimeRemaining(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B55A50 Offset: 0x4B55A50 VA: 0x4B55A50
		public int get_MinutesAvailable() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B55A58 Offset: 0x4B55A58 VA: 0x4B55A58
		public void set_MinutesAvailable(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4D150 Offset: 0x4B4D150 VA: 0x4B4D150 Slot: 6
		public bool CanUseItem() { throw new System.NotImplementedException(); }


		// RVA: 0x4B52548 Offset: 0x4B52548 VA: 0x4B52548
		public string get_ItemName() { throw new System.NotImplementedException(); }


		// RVA: 0x4B527D8 Offset: 0x4B527D8 VA: 0x4B527D8
		public string get_PowerUp() { throw new System.NotImplementedException(); }


		// RVA: 0x4B55B20 Offset: 0x4B55B20 VA: 0x4B55B20
		public string GetDescriptionByItemId() { throw new System.NotImplementedException(); }


		// RVA: 0x4B55A60 Offset: 0x4B55A60 VA: 0x4B55A60
		private string GetNameByItemId() { throw new System.NotImplementedException(); }


		// RVA: 0x4B52608 Offset: 0x4B52608 VA: 0x4B52608
		public string GetRewardEmoji() { throw new System.NotImplementedException(); }


		// RVA: 0x4B55BE0 Offset: 0x4B55BE0 VA: 0x4B55BE0
		public string GetFeedbackString() { throw new System.NotImplementedException(); }


		// RVA: 0x4B55CA0 Offset: 0x4B55CA0 VA: 0x4B55CA0
		public string GetLogString() { throw new System.NotImplementedException(); }


		// RVA: 0x4B55D60 Offset: 0x4B55D60 VA: 0x4B55D60
		public string GetSuccessString() { throw new System.NotImplementedException(); }


		// RVA: 0x4B55E20 Offset: 0x4B55E20 VA: 0x4B55E20
		public Scenario GetNextScenario(IMyStuffUseCheck check) { throw new System.NotImplementedException(); }


		// RVA: 0x4B56244 Offset: 0x4B56244 VA: 0x4B56244
		public string GetButtonText() { throw new System.NotImplementedException(); }


		// RVA: 0x4B56304 Offset: 0x4B56304 VA: 0x4B56304
		public string GetConfirmationString() { throw new System.NotImplementedException(); }


		// RVA: 0x4B543AC Offset: 0x4B543AC VA: 0x4B543AC
		public MYSTUFF_CATEGORY GetCategory() { throw new System.NotImplementedException(); }


		// RVA: 0x4B563C4 Offset: 0x4B563C4 VA: 0x4B563C4
		public string GetCategoryName() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5077C Offset: 0x4B5077C VA: 0x4B5077C
		public string GetFormattedQuantity(string timeLockedLabel = "Locked", string defaultLabel = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B564DC Offset: 0x4B564DC VA: 0x4B564DC
		public string GetFormattedQuantity(DataMyStuffCatalog item, string timeLockedLabel = "Locked", string defaultLabel = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B56808 Offset: 0x4B56808 VA: 0x4B56808
		public static string GetBalance(StuffItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x4B56900 Offset: 0x4B56900 VA: 0x4B56900
		public bool IsItemTimeBlocked() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5226C Offset: 0x4B5226C VA: 0x4B5226C
		public Scenario GetScenarioForUse() { throw new System.NotImplementedException(); }


		// RVA: 0x4B51314 Offset: 0x4B51314 VA: 0x4B51314
		public int GetTotalRemainingAmount() { throw new System.NotImplementedException(); }


		// RVA: 0x4B54444 Offset: 0x4B54444 VA: 0x4B54444
		public string GetSeason() { throw new System.NotImplementedException(); }


		// RVA: 0x4B569BC Offset: 0x4B569BC VA: 0x4B569BC
		public List<string> GetIapBundleNames() { throw new System.NotImplementedException(); }


		// RVA: 0x4B50268 Offset: 0x4B50268 VA: 0x4B50268
		public int GetTimeRemaining() { throw new System.NotImplementedException(); }


		// RVA: 0x4B50164 Offset: 0x4B50164 VA: 0x4B50164
		public bool IsTimedItem() { throw new System.NotImplementedException(); }


		// RVA: 0x4B56A54 Offset: 0x4B56A54 VA: 0x4B56A54
		public string GetRedeemId() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4F99C Offset: 0x4B4F99C VA: 0x4B4F99C
		public bool IsTimeIapEnabled(string bundleName) { throw new System.NotImplementedException(); }


		// RVA: 0x4B56B1C Offset: 0x4B56B1C VA: 0x4B56B1C
		public string GetGenderString(string tag) { throw new System.NotImplementedException(); }


		// RVA: 0x4B56BE0 Offset: 0x4B56BE0 VA: 0x4B56BE0
		public bool TryGetGender(out GENDER gender) { throw new System.NotImplementedException(); }


		// RVA: 0x4B56D30 Offset: 0x4B56D30 VA: 0x4B56D30
		public string GetSecondaryEmoji() { throw new System.NotImplementedException(); }


		// RVA: 0x4B56D74 Offset: 0x4B56D74 VA: 0x4B56D74
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
