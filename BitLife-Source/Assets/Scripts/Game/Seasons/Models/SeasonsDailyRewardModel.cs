namespace Game.Seasons.Models
{
	[Serializable]
	public class SeasonsDailyRewardModel // TypeDefIndex: 8540
	{
		// Fields
		[CompilerGenerated]
		private int <PeriodId>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <NextRefreshAt>k__BackingField; // 0x18
		[CompilerGenerated]
		private int <StreakCount>k__BackingField; // 0x20
		[CompilerGenerated]
		private int <CurrentDay>k__BackingField; // 0x24
		[CompilerGenerated]
		private List<int> <DailyRewards>k__BackingField; // 0x28
		[CompilerGenerated]
		private long <TotalCoins>k__BackingField; // 0x30
		[CompilerGenerated]
		private bool <RewardedToday>k__BackingField; // 0x38
		[CompilerGenerated]
		private bool <NewRewardAvailable>k__BackingField; // 0x39
		[CompilerGenerated]
		private DailyRewardGrantModel <Grant>k__BackingField; // 0x40
		[CompilerGenerated]
		private Dictionary<string, int> <RedeemedItems>k__BackingField; // 0x48
		[CompilerGenerated]
		private DailyLifeCompletionStateModel <LifeCompletion>k__BackingField; // 0x50
		[CompilerGenerated]
		private DailyMarketplaceModel <Marketplace>k__BackingField; // 0x58
		[CompilerGenerated]
		private DailyTimeMachineModel <TimeMachine>k__BackingField; // 0x60
		[CompilerGenerated]
		private List<StuffItem> <MyStuffItems>k__BackingField; // 0x68
		[CompilerGenerated]
		private string <ConfigVersion>k__BackingField; // 0x70
		[CompilerGenerated]
		private string <ServerNow>k__BackingField; // 0x78
		[CompilerGenerated]
		private int <StateVersion>k__BackingField; // 0x80
		[CompilerGenerated]
		private int <TodayRewardAmount>k__BackingField; // 0x84
		[CompilerGenerated]
		private int <NextRewardAmount>k__BackingField; // 0x88
		[CompilerGenerated]
		private int <TotalPendingAmount>k__BackingField; // 0x8C
		[CompilerGenerated]
		private List<DailyPendingRewardModel> <PendingRewards>k__BackingField; // 0x90
		[CompilerGenerated]
		private List<DailyRewardGrantModel> <RecoveryReceipts>k__BackingField; // 0x98
		[CompilerGenerated]
		private DailyRewardGrantModel <Receipt>k__BackingField; // 0xA0
		[CompilerGenerated]
		private int <CoinsAdded>k__BackingField; // 0xA8
		[CompilerGenerated]
		private Nullable<bool> <Duplicate>k__BackingField; // 0xAC
		[CompilerGenerated]
		private List<DailyRewardGrantModel> <EconomicReceipts>k__BackingField; // 0xB0
		[CompilerGenerated]
		private DailyStreakResetModel <StreakReset>k__BackingField; // 0xB8
		[CompilerGenerated]
		private List<DailyRentalEntitlementModel> <RentalEntitlements>k__BackingField; // 0xC0

		// Properties
		[JsonProperty("periodId")]
		public int PeriodId { get; set; }
		[JsonProperty("nextRefreshAt")]
		public string NextRefreshAt { get; set; }
		[JsonProperty("streakCount")]
		public int StreakCount { get; set; }
		[JsonProperty("currentDay")]
		public int CurrentDay { get; set; }
		[JsonProperty("dailyRewards")]
		public List<int> DailyRewards { get; set; }
		[JsonProperty("totalCoins")]
		public long TotalCoins { get; set; }
		[JsonProperty("rewardedToday")]
		public bool RewardedToday { get; set; }
		[JsonProperty("newRewardAvailable")]
		public bool NewRewardAvailable { get; set; }
		[JsonProperty("grant")]
		public DailyRewardGrantModel Grant { get; set; }
		[JsonProperty("redeemedItems")]
		public Dictionary<string, int> RedeemedItems { get; set; }
		[JsonProperty("lifeCompletion")]
		public DailyLifeCompletionStateModel LifeCompletion { get; set; }
		[JsonProperty("marketplace")]
		public DailyMarketplaceModel Marketplace { get; set; }
		[JsonProperty("timeMachine")]
		public DailyTimeMachineModel TimeMachine { get; set; }
		[JsonProperty("MystuffItems")]
		public List<StuffItem> MyStuffItems { get; set; }
		[JsonProperty("configVersion")]
		public string ConfigVersion { get; set; }
		[JsonProperty("serverNow")]
		public string ServerNow { get; set; }
		[JsonProperty("stateVersion")]
		public int StateVersion { get; set; }
		[JsonProperty("todayRewardAmount")]
		public int TodayRewardAmount { get; set; }
		[JsonProperty("nextRewardAmount")]
		public int NextRewardAmount { get; set; }
		[JsonProperty("totalPendingAmount")]
		public int TotalPendingAmount { get; set; }
		[JsonProperty("pendingRewards")]
		public List<DailyPendingRewardModel> PendingRewards { get; set; }
		[JsonProperty("recoveryReceipts")]
		public List<DailyRewardGrantModel> RecoveryReceipts { get; set; }
		[JsonProperty("receipt")]
		public DailyRewardGrantModel Receipt { get; set; }
		[JsonProperty("coinsAdded")]
		public int CoinsAdded { get; set; }
		[JsonProperty("duplicate")]
		public Nullable<bool> Duplicate { get; set; }
		[JsonProperty("economicReceipts")]
		public List<DailyRewardGrantModel> EconomicReceipts { get; set; }
		[JsonProperty("streakReset")]
		public DailyStreakResetModel StreakReset { get; set; }
		[JsonProperty("rentalEntitlements")]
		public List<DailyRentalEntitlementModel> RentalEntitlements { get; set; }
		[JsonIgnore]
		public DateTime NextRefreshUtc { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49E1800 Offset: 0x49E1800 VA: 0x49E1800
		public int get_PeriodId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1808 Offset: 0x49E1808 VA: 0x49E1808
		public void set_PeriodId(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1810 Offset: 0x49E1810 VA: 0x49E1810
		public string get_NextRefreshAt() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1818 Offset: 0x49E1818 VA: 0x49E1818
		public void set_NextRefreshAt(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1820 Offset: 0x49E1820 VA: 0x49E1820
		public int get_StreakCount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1828 Offset: 0x49E1828 VA: 0x49E1828
		public void set_StreakCount(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1830 Offset: 0x49E1830 VA: 0x49E1830
		public int get_CurrentDay() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1838 Offset: 0x49E1838 VA: 0x49E1838
		public void set_CurrentDay(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1840 Offset: 0x49E1840 VA: 0x49E1840
		public List<int> get_DailyRewards() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1848 Offset: 0x49E1848 VA: 0x49E1848
		public void set_DailyRewards(List<int> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1850 Offset: 0x49E1850 VA: 0x49E1850
		public long get_TotalCoins() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1858 Offset: 0x49E1858 VA: 0x49E1858
		public void set_TotalCoins(long value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1860 Offset: 0x49E1860 VA: 0x49E1860
		public bool get_RewardedToday() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1868 Offset: 0x49E1868 VA: 0x49E1868
		public void set_RewardedToday(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1870 Offset: 0x49E1870 VA: 0x49E1870
		public bool get_NewRewardAvailable() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1878 Offset: 0x49E1878 VA: 0x49E1878
		public void set_NewRewardAvailable(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1880 Offset: 0x49E1880 VA: 0x49E1880
		public DailyRewardGrantModel get_Grant() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1888 Offset: 0x49E1888 VA: 0x49E1888
		public void set_Grant(DailyRewardGrantModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1890 Offset: 0x49E1890 VA: 0x49E1890
		public Dictionary<string, int> get_RedeemedItems() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49E1898 Offset: 0x49E1898 VA: 0x49E1898
		public void set_RedeemedItems(Dictionary<string, int> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18A0 Offset: 0x49E18A0 VA: 0x49E18A0
		public DailyLifeCompletionStateModel get_LifeCompletion() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18A8 Offset: 0x49E18A8 VA: 0x49E18A8
		public void set_LifeCompletion(DailyLifeCompletionStateModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18B0 Offset: 0x49E18B0 VA: 0x49E18B0
		public DailyMarketplaceModel get_Marketplace() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18B8 Offset: 0x49E18B8 VA: 0x49E18B8
		public void set_Marketplace(DailyMarketplaceModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18C0 Offset: 0x49E18C0 VA: 0x49E18C0
		public DailyTimeMachineModel get_TimeMachine() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18C8 Offset: 0x49E18C8 VA: 0x49E18C8
		public void set_TimeMachine(DailyTimeMachineModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18D0 Offset: 0x49E18D0 VA: 0x49E18D0
		public List<StuffItem> get_MyStuffItems() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18D8 Offset: 0x49E18D8 VA: 0x49E18D8
		public void set_MyStuffItems(List<StuffItem> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18E0 Offset: 0x49E18E0 VA: 0x49E18E0
		public string get_ConfigVersion() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18E8 Offset: 0x49E18E8 VA: 0x49E18E8
		public void set_ConfigVersion(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18F0 Offset: 0x49E18F0 VA: 0x49E18F0
		public string get_ServerNow() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E18F8 Offset: 0x49E18F8 VA: 0x49E18F8
		public void set_ServerNow(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1900 Offset: 0x49E1900 VA: 0x49E1900
		public int get_StateVersion() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1908 Offset: 0x49E1908 VA: 0x49E1908
		public void set_StateVersion(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1910 Offset: 0x49E1910 VA: 0x49E1910
		public int get_TodayRewardAmount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1918 Offset: 0x49E1918 VA: 0x49E1918
		public void set_TodayRewardAmount(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1920 Offset: 0x49E1920 VA: 0x49E1920
		public int get_NextRewardAmount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1928 Offset: 0x49E1928 VA: 0x49E1928
		public void set_NextRewardAmount(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1930 Offset: 0x49E1930 VA: 0x49E1930
		public int get_TotalPendingAmount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1938 Offset: 0x49E1938 VA: 0x49E1938
		public void set_TotalPendingAmount(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1940 Offset: 0x49E1940 VA: 0x49E1940
		public List<DailyPendingRewardModel> get_PendingRewards() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1948 Offset: 0x49E1948 VA: 0x49E1948
		public void set_PendingRewards(List<DailyPendingRewardModel> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1950 Offset: 0x49E1950 VA: 0x49E1950
		public List<DailyRewardGrantModel> get_RecoveryReceipts() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1958 Offset: 0x49E1958 VA: 0x49E1958
		public void set_RecoveryReceipts(List<DailyRewardGrantModel> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1960 Offset: 0x49E1960 VA: 0x49E1960
		public DailyRewardGrantModel get_Receipt() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1968 Offset: 0x49E1968 VA: 0x49E1968
		public void set_Receipt(DailyRewardGrantModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1970 Offset: 0x49E1970 VA: 0x49E1970
		public int get_CoinsAdded() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1978 Offset: 0x49E1978 VA: 0x49E1978
		public void set_CoinsAdded(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1980 Offset: 0x49E1980 VA: 0x49E1980
		public Nullable<bool> get_Duplicate() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1988 Offset: 0x49E1988 VA: 0x49E1988
		public void set_Duplicate(Nullable<bool> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1990 Offset: 0x49E1990 VA: 0x49E1990
		public List<DailyRewardGrantModel> get_EconomicReceipts() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E1998 Offset: 0x49E1998 VA: 0x49E1998
		public void set_EconomicReceipts(List<DailyRewardGrantModel> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E19A0 Offset: 0x49E19A0 VA: 0x49E19A0
		public DailyStreakResetModel get_StreakReset() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E19A8 Offset: 0x49E19A8 VA: 0x49E19A8
		public void set_StreakReset(DailyStreakResetModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E19B0 Offset: 0x49E19B0 VA: 0x49E19B0
		public List<DailyRentalEntitlementModel> get_RentalEntitlements() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E19B8 Offset: 0x49E19B8 VA: 0x49E19B8
		public void set_RentalEntitlements(List<DailyRentalEntitlementModel> value) { throw new System.NotImplementedException(); }


		// RVA: 0x49E19C0 Offset: 0x49E19C0 VA: 0x49E19C0
		public DateTime get_NextRefreshUtc() { throw new System.NotImplementedException(); }


		// RVA: 0x49E1A90 Offset: 0x49E1A90 VA: 0x49E1A90
		public int RewardForDay(int day) { throw new System.NotImplementedException(); }


		// RVA: 0x49E1B24 Offset: 0x49E1B24 VA: 0x49E1B24
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
