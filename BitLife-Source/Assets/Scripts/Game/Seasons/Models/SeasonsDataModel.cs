namespace Game.Seasons.Models
{
	public class SeasonsDataModel // TypeDefIndex: 8556
	{
		// Fields
		[CompilerGenerated]
		private bool <Active>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <ServerDateTime>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <ServerStartDateTime>k__BackingField; // 0x20
		[CompilerGenerated]
		private string <ServerEndDateTime>k__BackingField; // 0x28
		[CompilerGenerated]
		private SeasonNarrativeModel <CurrentNarrative>k__BackingField; // 0x30
		public List<TrackItemModel> TrackData; // 0x38
		[CompilerGenerated]
		private ShopModel <ShopList>k__BackingField; // 0x40
		[CompilerGenerated]
		private List<SeasonObjectiveModel> <Objectives>k__BackingField; // 0x48
		[CompilerGenerated]
		private bool <SeasonalCommunityGoalsEnabled>k__BackingField; // 0x50
		[CompilerGenerated]
		private List<CommunityGoalDataModel> <CommunityGoals>k__BackingField; // 0x58
		[CompilerGenerated]
		private string <CurrencySingular>k__BackingField; // 0x60
		[CompilerGenerated]
		private string <CurrencyPlural>k__BackingField; // 0x68
		[CompilerGenerated]
		private string <SeasonDescription>k__BackingField; // 0x70
		[CompilerGenerated]
		private bool <ShopEnabled>k__BackingField; // 0x78
		private const string DefaultShopTitle = "Shop";
		private const string DefaultCurrencyTitle = "Seasonal Currency";
		[CompilerGenerated]
		private TimeSpan <TimeRemaining>k__BackingField; // 0x80
		[CompilerGenerated]
		private TimeSpan <Duration>k__BackingField; // 0x88
		[CompilerGenerated]
		private float <Progress>k__BackingField; // 0x90
		[CompilerGenerated]
		private TimeSpan <TimeSinceStart>k__BackingField; // 0x98
		[CompilerGenerated]
		private int <RequiredAgeUps>k__BackingField; // 0xA0
		[CompilerGenerated]
		private string <CurrencyId>k__BackingField; // 0xA8
		[CompilerGenerated]
		private bool <DailyNarrativeActive>k__BackingField; // 0xB0

		// Properties
		public bool Active { get; set; }
		public string ServerDateTime { get; set; }
		public string ServerStartDateTime { get; set; }
		public string ServerEndDateTime { get; set; }
		public SeasonNarrativeModel CurrentNarrative { get; set; }
		public ShopModel ShopList { get; set; }
		public List<SeasonObjectiveModel> Objectives { get; set; }
		public bool SeasonalCommunityGoalsEnabled { get; set; }
		public List<CommunityGoalDataModel> CommunityGoals { get; set; }
		public string CurrencySingular { get; set; }
		public string CurrencyPlural { get; set; }
		public string SeasonDescription { get; set; }
		public bool ShopEnabled { get; set; }
		[JsonIgnore]
		public TimeSpan TimeRemaining { get; set; }
		[JsonIgnore]
		public TimeSpan Duration { get; set; }
		[JsonIgnore]
		public float Progress { get; set; }
		[JsonIgnore]
		public TimeSpan TimeSinceStart { get; set; }
		public int RequiredAgeUps { get; set; }
		public string CurrencyId { get; set; }
		public bool DailyNarrativeActive { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49E2AE4 Offset: 0x49E2AE4 VA: 0x49E2AE4
		public bool get_Active() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2AEC Offset: 0x49E2AEC VA: 0x49E2AEC
		public void set_Active(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2AF4 Offset: 0x49E2AF4 VA: 0x49E2AF4
		public string get_ServerDateTime() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2AFC Offset: 0x49E2AFC VA: 0x49E2AFC
		public void set_ServerDateTime(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B04 Offset: 0x49E2B04 VA: 0x49E2B04
		public string get_ServerStartDateTime() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B0C Offset: 0x49E2B0C VA: 0x49E2B0C
		public void set_ServerStartDateTime(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B14 Offset: 0x49E2B14 VA: 0x49E2B14
		public string get_ServerEndDateTime() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B1C Offset: 0x49E2B1C VA: 0x49E2B1C
		public void set_ServerEndDateTime(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B24 Offset: 0x49E2B24 VA: 0x49E2B24
		public SeasonNarrativeModel get_CurrentNarrative() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B2C Offset: 0x49E2B2C VA: 0x49E2B2C
		public void set_CurrentNarrative(SeasonNarrativeModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B34 Offset: 0x49E2B34 VA: 0x49E2B34
		public ShopModel get_ShopList() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B3C Offset: 0x49E2B3C VA: 0x49E2B3C
		public void set_ShopList(ShopModel value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B44 Offset: 0x49E2B44 VA: 0x49E2B44
		public List<SeasonObjectiveModel> get_Objectives() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B4C Offset: 0x49E2B4C VA: 0x49E2B4C
		public void set_Objectives(List<SeasonObjectiveModel> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B54 Offset: 0x49E2B54 VA: 0x49E2B54
		public bool get_SeasonalCommunityGoalsEnabled() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B5C Offset: 0x49E2B5C VA: 0x49E2B5C
		public void set_SeasonalCommunityGoalsEnabled(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B64 Offset: 0x49E2B64 VA: 0x49E2B64
		public List<CommunityGoalDataModel> get_CommunityGoals() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B6C Offset: 0x49E2B6C VA: 0x49E2B6C
		public void set_CommunityGoals(List<CommunityGoalDataModel> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B74 Offset: 0x49E2B74 VA: 0x49E2B74
		public string get_CurrencySingular() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B7C Offset: 0x49E2B7C VA: 0x49E2B7C
		public void set_CurrencySingular(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B84 Offset: 0x49E2B84 VA: 0x49E2B84
		public string get_CurrencyPlural() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B8C Offset: 0x49E2B8C VA: 0x49E2B8C
		public void set_CurrencyPlural(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B94 Offset: 0x49E2B94 VA: 0x49E2B94
		public string get_SeasonDescription() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2B9C Offset: 0x49E2B9C VA: 0x49E2B9C
		public void set_SeasonDescription(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2BA4 Offset: 0x49E2BA4 VA: 0x49E2BA4
		public bool get_ShopEnabled() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2BAC Offset: 0x49E2BAC VA: 0x49E2BAC
		public void set_ShopEnabled(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x49E2BB4 Offset: 0x49E2BB4 VA: 0x49E2BB4
		public void GetTitleAndCurrency(bool plural, out string title, out string currency) { throw new System.NotImplementedException(); }


		// RVA: 0x49E2C8C Offset: 0x49E2C8C VA: 0x49E2C8C
		public bool IsServerTimeNewerThan(SeasonsDataModel other) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2D58 Offset: 0x49E2D58 VA: 0x49E2D58
		public TimeSpan get_TimeRemaining() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2D60 Offset: 0x49E2D60 VA: 0x49E2D60
		private void set_TimeRemaining(TimeSpan value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2D68 Offset: 0x49E2D68 VA: 0x49E2D68
		public TimeSpan get_Duration() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2D70 Offset: 0x49E2D70 VA: 0x49E2D70
		private void set_Duration(TimeSpan value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2D78 Offset: 0x49E2D78 VA: 0x49E2D78
		public float get_Progress() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2D80 Offset: 0x49E2D80 VA: 0x49E2D80
		private void set_Progress(float value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2D88 Offset: 0x49E2D88 VA: 0x49E2D88
		public TimeSpan get_TimeSinceStart() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2D90 Offset: 0x49E2D90 VA: 0x49E2D90
		private void set_TimeSinceStart(TimeSpan value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2D98 Offset: 0x49E2D98 VA: 0x49E2D98
		public int get_RequiredAgeUps() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2DA0 Offset: 0x49E2DA0 VA: 0x49E2DA0
		public void set_RequiredAgeUps(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2DA8 Offset: 0x49E2DA8 VA: 0x49E2DA8
		public string get_CurrencyId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2DB0 Offset: 0x49E2DB0 VA: 0x49E2DB0
		public void set_CurrencyId(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2DB8 Offset: 0x49E2DB8 VA: 0x49E2DB8
		public bool get_DailyNarrativeActive() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2DC0 Offset: 0x49E2DC0 VA: 0x49E2DC0
		public void set_DailyNarrativeActive(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x49E2DC8 Offset: 0x49E2DC8 VA: 0x49E2DC8
		public SeasonsDataModel Update(SeasonsStreakModel streak) { throw new System.NotImplementedException(); }


		// RVA: 0x49DE52C Offset: 0x49DE52C VA: 0x49DE52C
		public List<SeasonObjectiveModel> GetObjectives() { throw new System.NotImplementedException(); }


		// RVA: 0x49E2FF8 Offset: 0x49E2FF8 VA: 0x49E2FF8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
