namespace Game
{
	public class UIIAPManager // TypeDefIndex: 8199
	{
		// Fields
		[CompilerGenerated]
		private int <IapOrigin>k__BackingField; // 0x10
		[CompilerGenerated]
		private bool <IsFeatured>k__BackingField; // 0x14
		[CompilerGenerated]
		private string <SpecialCareerPushPaywallShown>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <NestedOrigin>k__BackingField; // 0x20
		[CompilerGenerated]
		private int <TimeMachineYearsToGoBack>k__BackingField; // 0x28
		[CompilerGenerated]
		private bool <TimeMachineIsInPrison>k__BackingField; // 0x2C
		[CompilerGenerated]
		private bool <TimeMachineIsDead>k__BackingField; // 0x2D
		[CompilerGenerated]
		private TIME_MACHINE_ORIGIN <Origin>k__BackingField; // 0x30
		private Action callbackForUI; // 0x38
		private Scenario _followUpScenario; // 0x40
		private static UIIAPManager inst; // 0x0
		private const string ErrorCodeDomain = "IAP";
		[CompilerGenerated]
		private Action OnPurchaseActivityDone; // 0x48
		[CompilerGenerated]
		private static Action OnUniversalPostPurchaseActivities; // 0x8

		// Properties
		public int IapOrigin { get; set; }
		public bool IsFeatured { get; set; }
		public string SpecialCareerPushPaywallShown { get; set; }
		public string NestedOrigin { get; set; }
		public int TimeMachineYearsToGoBack { get; set; }
		public bool TimeMachineIsInPrison { get; set; }
		public bool TimeMachineIsDead { get; set; }
		public TIME_MACHINE_ORIGIN Origin { get; set; }
		public static UIIAPManager Inst { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4909208 Offset: 0x4909208 VA: 0x4909208
		public int get_IapOrigin() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909210 Offset: 0x4909210 VA: 0x4909210
		public void set_IapOrigin(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909218 Offset: 0x4909218 VA: 0x4909218
		public bool get_IsFeatured() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909220 Offset: 0x4909220 VA: 0x4909220
		public void set_IsFeatured(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909228 Offset: 0x4909228 VA: 0x4909228
		public string get_SpecialCareerPushPaywallShown() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909230 Offset: 0x4909230 VA: 0x4909230
		public void set_SpecialCareerPushPaywallShown(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909238 Offset: 0x4909238 VA: 0x4909238
		public string get_NestedOrigin() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909240 Offset: 0x4909240 VA: 0x4909240
		public void set_NestedOrigin(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909248 Offset: 0x4909248 VA: 0x4909248
		public int get_TimeMachineYearsToGoBack() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909250 Offset: 0x4909250 VA: 0x4909250
		public void set_TimeMachineYearsToGoBack(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909258 Offset: 0x4909258 VA: 0x4909258
		public bool get_TimeMachineIsInPrison() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909260 Offset: 0x4909260 VA: 0x4909260
		public void set_TimeMachineIsInPrison(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909268 Offset: 0x4909268 VA: 0x4909268
		public bool get_TimeMachineIsDead() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909270 Offset: 0x4909270 VA: 0x4909270
		public void set_TimeMachineIsDead(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909278 Offset: 0x4909278 VA: 0x4909278
		public TIME_MACHINE_ORIGIN get_Origin() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909280 Offset: 0x4909280 VA: 0x4909280
		public void set_Origin(TIME_MACHINE_ORIGIN value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4909288 Offset: 0x4909288 VA: 0x4909288
		public void add_OnPurchaseActivityDone(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x490932C Offset: 0x490932C VA: 0x490932C
		public void remove_OnPurchaseActivityDone(Action value) { throw new System.NotImplementedException(); }


		// RVA: 0x49093D0 Offset: 0x49093D0 VA: 0x49093D0
		public static UIIAPManager get_Inst() { throw new System.NotImplementedException(); }


		// RVA: 0x4909468 Offset: 0x4909468 VA: 0x4909468
		public void SetIAPOrigin(int theIapOrigin) { throw new System.NotImplementedException(); }


		// RVA: 0x4909470 Offset: 0x4909470 VA: 0x4909470
		public string GetPriceStringForBitizenship() { throw new System.NotImplementedException(); }


		// RVA: 0x49094F4 Offset: 0x49094F4 VA: 0x49094F4
		public void PurchaseBitizenship(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49095A0 Offset: 0x49095A0 VA: 0x49095A0
		public void BitizenshipPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4909BF8 Offset: 0x4909BF8 VA: 0x4909BF8
		public void BitizenshipRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4909C74 Offset: 0x4909C74 VA: 0x4909C74
		public void LegacyBitizenshipPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4909E30 Offset: 0x4909E30 VA: 0x4909E30
		public void LegacyBitizenshipRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4909EAC Offset: 0x4909EAC VA: 0x4909EAC
		public string GetPriceStringForGodMode() { throw new System.NotImplementedException(); }


		// RVA: 0x4909F30 Offset: 0x4909F30 VA: 0x4909F30
		public void PurchaseGodMode(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4909FDC Offset: 0x4909FDC VA: 0x4909FDC
		public void GodModePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490A2E8 Offset: 0x490A2E8 VA: 0x490A2E8
		public void GodModeRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490A364 Offset: 0x490A364 VA: 0x490A364
		public string GetPriceStringForBitizenshipAndGodMode() { throw new System.NotImplementedException(); }


		// RVA: 0x490A3E8 Offset: 0x490A3E8 VA: 0x490A3E8
		public void PurchaseBitizenshipAndGodMode(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490A494 Offset: 0x490A494 VA: 0x490A494
		public void BitizenshipAndGodModePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490A740 Offset: 0x490A740 VA: 0x490A740
		public void BitizenshipAndGodModeRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490A7BC Offset: 0x490A7BC VA: 0x490A7BC
		public string GetPriceStringForRemoveAds() { throw new System.NotImplementedException(); }


		// RVA: 0x490A840 Offset: 0x490A840 VA: 0x490A840
		public void PurchaseRemoveAds(int theIapOrigin) { throw new System.NotImplementedException(); }


		// RVA: 0x490A8D8 Offset: 0x490A8D8 VA: 0x490A8D8
		public void RemoveAdsPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490AA04 Offset: 0x490AA04 VA: 0x490AA04
		public void RemoveAdsRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490AB00 Offset: 0x490AB00 VA: 0x490AB00
		public string GetPriceStringForTimeMachine() { throw new System.NotImplementedException(); }


		// RVA: 0x490AB84 Offset: 0x490AB84 VA: 0x490AB84
		public void PurchaseTimeMachine(int yearsToGoBack, bool isInPrison, bool isDead, TIME_MACHINE_ORIGIN origin) { throw new System.NotImplementedException(); }


		// RVA: 0x490AC28 Offset: 0x490AC28 VA: 0x490AC28
		public void TimeMachinePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490AE70 Offset: 0x490AE70 VA: 0x490AE70
		public string GetPriceStringForStreakSaver() { throw new System.NotImplementedException(); }


		// RVA: 0x490AEF4 Offset: 0x490AEF4 VA: 0x490AEF4
		public void PurchaseStreakSaver(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490AFA0 Offset: 0x490AFA0 VA: 0x490AFA0
		public void StreakSaverPurchased(bool isOriginalPurchase, string transactionId, Action onFinishedRedeem) { throw new System.NotImplementedException(); }


		// RVA: 0x490B398 Offset: 0x490B398 VA: 0x490B398
		public string GetPriceStringForBattlePass() { throw new System.NotImplementedException(); }


		// RVA: 0x490B41C Offset: 0x490B41C VA: 0x490B41C
		public void PurchaseBattlePass(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490B4C8 Offset: 0x490B4C8 VA: 0x490B4C8
		public void BattlePassPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490B7B0 Offset: 0x490B7B0 VA: 0x490B7B0
		public string GetPriceStringForBossMode() { throw new System.NotImplementedException(); }


		// RVA: 0x490B834 Offset: 0x490B834 VA: 0x490B834
		public void PurchaseBossMode(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490B8E0 Offset: 0x490B8E0 VA: 0x490B8E0
		public void BossModePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490BC70 Offset: 0x490BC70 VA: 0x490BC70
		public void BossModeRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490BCEC Offset: 0x490BCEC VA: 0x490BCEC
		public string GetPriceStringForFighterMode() { throw new System.NotImplementedException(); }


		// RVA: 0x490BD70 Offset: 0x490BD70 VA: 0x490BD70
		public void PurchaseFighterMode(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490BE1C Offset: 0x490BE1C VA: 0x490BE1C
		public void FighterModePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490C67C Offset: 0x490C67C VA: 0x490C67C
		public void FighterModeRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490C6F8 Offset: 0x490C6F8 VA: 0x490C6F8
		public string GetPriceStringForMovieDirector() { throw new System.NotImplementedException(); }


		// RVA: 0x490C77C Offset: 0x490C77C VA: 0x490C77C
		public void MovieDirectorPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490CC48 Offset: 0x490CC48 VA: 0x490CC48
		public void MovieDirectorRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490CCC4 Offset: 0x490CCC4 VA: 0x490CCC4
		public string GetPriceStringForBundleMovieDirectorHollywoodStar() { throw new System.NotImplementedException(); }


		// RVA: 0x490CD48 Offset: 0x490CD48 VA: 0x490CD48
		public void PurchaseBundleMovieDirectorHollywoodStar(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490CDF4 Offset: 0x490CDF4 VA: 0x490CDF4
		public void BundleMovieDirectorHollywoodStarPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490CE70 Offset: 0x490CE70 VA: 0x490CE70
		public void BundleMovieDirectorHollywoodStarRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490CEEC Offset: 0x490CEEC VA: 0x490CEEC
		public string GetPriceStringForMagicMode() { throw new System.NotImplementedException(); }


		// RVA: 0x490CF70 Offset: 0x490CF70 VA: 0x490CF70
		public void MagicModePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490D3C0 Offset: 0x490D3C0 VA: 0x490D3C0
		public void MagicModeRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490D43C Offset: 0x490D43C VA: 0x490D43C
		public string GetPriceStringForCareerPolitician() { throw new System.NotImplementedException(); }


		// RVA: 0x490D4C0 Offset: 0x490D4C0 VA: 0x490D4C0
		public void PurchaseCareerPolitician(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490D56C Offset: 0x490D56C VA: 0x490D56C
		public void CareerPoliticianPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490D854 Offset: 0x490D854 VA: 0x490D854
		public void CareerPoliticianRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490D8D0 Offset: 0x490D8D0 VA: 0x490D8D0
		public string GetPriceStringForCareerAthlete() { throw new System.NotImplementedException(); }


		// RVA: 0x490D954 Offset: 0x490D954 VA: 0x490D954
		public void PurchaseCareerAthlete(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490DA00 Offset: 0x490DA00 VA: 0x490DA00
		public void CareerAthletePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490DCE8 Offset: 0x490DCE8 VA: 0x490DCE8
		public void CareerAthleteRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490DD64 Offset: 0x490DD64 VA: 0x490DD64
		public string GetPriceStringForCareerMusician() { throw new System.NotImplementedException(); }


		// RVA: 0x490DDE8 Offset: 0x490DDE8 VA: 0x490DDE8
		public void PurchaseCareerMusician(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490DE94 Offset: 0x490DE94 VA: 0x490DE94
		public void CareerMusicianPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490E17C Offset: 0x490E17C VA: 0x490E17C
		public void CareerMusicianRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490E1F8 Offset: 0x490E1F8 VA: 0x490E1F8
		public string GetPriceStringForCareerMusicProducer() { throw new System.NotImplementedException(); }


		// RVA: 0x490E27C Offset: 0x490E27C VA: 0x490E27C
		public void PurchaseCareerMusicProducer(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490E328 Offset: 0x490E328 VA: 0x490E328
		public void CareerMusicProducerPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490E610 Offset: 0x490E610 VA: 0x490E610
		public void CareerMusicProducerRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490E68C Offset: 0x490E68C VA: 0x490E68C
		public string GetPriceStringForCareerMafia() { throw new System.NotImplementedException(); }


		// RVA: 0x490E710 Offset: 0x490E710 VA: 0x490E710
		public void PurchaseCareerMafia(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490E7BC Offset: 0x490E7BC VA: 0x490E7BC
		public void CareerMafiaPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490EAA4 Offset: 0x490EAA4 VA: 0x490EAA4
		public void CareerMafiaRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490EB20 Offset: 0x490EB20 VA: 0x490EB20
		public string GetPriceStringForCareerActor() { throw new System.NotImplementedException(); }


		// RVA: 0x490EBA4 Offset: 0x490EBA4 VA: 0x490EBA4
		public void PurchaseCareerActor(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490EC50 Offset: 0x490EC50 VA: 0x490EC50
		public void CareerActorPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490EF64 Offset: 0x490EF64 VA: 0x490EF64
		public void CareerActorRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490EFE0 Offset: 0x490EFE0 VA: 0x490EFE0
		public string GetPriceStringForCareerHustler() { throw new System.NotImplementedException(); }


		// RVA: 0x490F064 Offset: 0x490F064 VA: 0x490F064
		public void PurchaseCareerHustler(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490F110 Offset: 0x490F110 VA: 0x490F110
		public void CareerHustlerPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490F3F8 Offset: 0x490F3F8 VA: 0x490F3F8
		public void CareerHustlerRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490F474 Offset: 0x490F474 VA: 0x490F474
		public string GetPriceStringForCareerBusiness() { throw new System.NotImplementedException(); }


		// RVA: 0x490F4F8 Offset: 0x490F4F8 VA: 0x490F4F8
		public void PurchaseCareerBusiness(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490F5A4 Offset: 0x490F5A4 VA: 0x490F5A4
		public void CareerBusinessPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x490F88C Offset: 0x490F88C VA: 0x490F88C
		public void CareerBusinessRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x490F908 Offset: 0x490F908 VA: 0x490F908
		public string GetPriceStringForCareerAstronaut() { throw new System.NotImplementedException(); }


		// RVA: 0x490F98C Offset: 0x490F98C VA: 0x490F98C
		public void PurchaseCareerAstronaut(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x490FA38 Offset: 0x490FA38 VA: 0x490FA38
		public void CareerAstronautPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x49102A0 Offset: 0x49102A0 VA: 0x49102A0
		public void CareerAstronautRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491031C Offset: 0x491031C VA: 0x491031C
		public string GetPriceStringForCareerModel() { throw new System.NotImplementedException(); }


		// RVA: 0x49103A0 Offset: 0x49103A0 VA: 0x49103A0
		public void PurchaseCareerModel(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491044C Offset: 0x491044C VA: 0x491044C
		public void CareerModelPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491076C Offset: 0x491076C VA: 0x491076C
		public void CareerModelRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x49107E8 Offset: 0x49107E8 VA: 0x49107E8
		public string GetPriceStringForChallengeVault() { throw new System.NotImplementedException(); }


		// RVA: 0x491086C Offset: 0x491086C VA: 0x491086C
		public void PurchaseChallengeVault(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4910918 Offset: 0x4910918 VA: 0x4910918
		public void ChallengeVaultPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4910CF4 Offset: 0x4910CF4 VA: 0x4910CF4
		public void ChallengeVaultRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4910D9C Offset: 0x4910D9C VA: 0x4910D9C
		public string GetPriceStringForUnlimitedTimeMachine() { throw new System.NotImplementedException(); }


		// RVA: 0x4910E20 Offset: 0x4910E20 VA: 0x4910E20
		public void PurchaseUnlimitedTimeMachine(int theIapOrigin, TIME_MACHINE_ORIGIN origin) { throw new System.NotImplementedException(); }


		// RVA: 0x4910ECC Offset: 0x4910ECC VA: 0x4910ECC
		public void UnlimitedTimeMachinePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4911254 Offset: 0x4911254 VA: 0x4911254
		public void UnlimitedTimeMachineRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x49112D0 Offset: 0x49112D0 VA: 0x49112D0
		public string GetPriceStringForGoldTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x4911354 Offset: 0x4911354 VA: 0x4911354
		public void PurchaseGoldTheme(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4911400 Offset: 0x4911400 VA: 0x4911400
		public void GoldThemePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x49117B0 Offset: 0x49117B0 VA: 0x49117B0
		public void GoldThemeRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491182C Offset: 0x491182C VA: 0x491182C
		public string GetPriceStringForGoldenPacifier() { throw new System.NotImplementedException(); }


		// RVA: 0x49118B0 Offset: 0x49118B0 VA: 0x49118B0
		public void PurchaseGoldenPacifier(int theIapOrigin) { throw new System.NotImplementedException(); }


		// RVA: 0x4911948 Offset: 0x4911948 VA: 0x4911948
		public void GoldenPacifierPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4911CF4 Offset: 0x4911CF4 VA: 0x4911CF4
		public void GoldenPacifierRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4911D70 Offset: 0x4911D70 VA: 0x4911D70
		public string GetPriceStringForGoldenDiploma() { throw new System.NotImplementedException(); }


		// RVA: 0x4911DF4 Offset: 0x4911DF4 VA: 0x4911DF4
		public void PurchaseGoldenDiploma(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4911EA0 Offset: 0x4911EA0 VA: 0x4911EA0
		public void GoldenDiplomaPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4912284 Offset: 0x4912284 VA: 0x4912284
		public void GoldenDiplomaRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4912300 Offset: 0x4912300 VA: 0x4912300
		public string GetPriceStringForGoldenNekoStatue() { throw new System.NotImplementedException(); }


		// RVA: 0x4912384 Offset: 0x4912384 VA: 0x4912384
		public void PurchaseGoldenNekoStatue(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4912430 Offset: 0x4912430 VA: 0x4912430
		public void GoldenNekoStatuePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4912814 Offset: 0x4912814 VA: 0x4912814
		public void GoldenNekoStatueRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4912890 Offset: 0x4912890 VA: 0x4912890
		public string GetPriceStringForFriendshipBracelet() { throw new System.NotImplementedException(); }


		// RVA: 0x4912914 Offset: 0x4912914 VA: 0x4912914
		public void PurchaseFriendshipBracelet(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49129C0 Offset: 0x49129C0 VA: 0x49129C0
		public void FriendshipBraceletPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4912DA4 Offset: 0x4912DA4 VA: 0x4912DA4
		public void FriendshipBraceletRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4912E20 Offset: 0x4912E20 VA: 0x4912E20
		public string GetPriceStringForAuraRing() { throw new System.NotImplementedException(); }


		// RVA: 0x4912EA4 Offset: 0x4912EA4 VA: 0x4912EA4
		public void PurchaseAuraRing(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4912F50 Offset: 0x4912F50 VA: 0x4912F50
		public void AuraRingPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4913348 Offset: 0x4913348 VA: 0x4913348
		public void AuraRingRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x49133C4 Offset: 0x49133C4 VA: 0x49133C4
		public string GetPriceStringForGoldenPassport() { throw new System.NotImplementedException(); }


		// RVA: 0x4913448 Offset: 0x4913448 VA: 0x4913448
		public void PurchaseGoldenPassport(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49134F4 Offset: 0x49134F4 VA: 0x49134F4
		public void GoldenPassportPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x49138D8 Offset: 0x49138D8 VA: 0x49138D8
		public void GoldenPassportRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4913954 Offset: 0x4913954 VA: 0x4913954
		public string GetPriceStringForPromiscuityPotion() { throw new System.NotImplementedException(); }


		// RVA: 0x49139D8 Offset: 0x49139D8 VA: 0x49139D8
		public void PurchasePromiscuityPotion(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4913A84 Offset: 0x4913A84 VA: 0x4913A84
		public void PromiscuityPotionPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4913E68 Offset: 0x4913E68 VA: 0x4913E68
		public void PromiscuityPotionRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4913EE4 Offset: 0x4913EE4 VA: 0x4913EE4
		public string GetPriceStringForAssassinsBlade() { throw new System.NotImplementedException(); }


		// RVA: 0x4913F68 Offset: 0x4913F68 VA: 0x4913F68
		public void PurchaseAssassinsBlade(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4914014 Offset: 0x4914014 VA: 0x4914014
		public void AssassinsBladePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x49143F8 Offset: 0x49143F8 VA: 0x49143F8
		public void AssassinsBladeRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4914474 Offset: 0x4914474 VA: 0x4914474
		public string GetPriceStringForHollywoodStar() { throw new System.NotImplementedException(); }


		// RVA: 0x49144F8 Offset: 0x49144F8 VA: 0x49144F8
		public void PurchaseHollywoodStar(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49145A4 Offset: 0x49145A4 VA: 0x49145A4
		public void HollywoodStarPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4914ACC Offset: 0x4914ACC VA: 0x4914ACC
		public IEnumerator DelayedFame(ScenarioFameStatusChange fameScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4914B44 Offset: 0x4914B44 VA: 0x4914B44
		public void HollywoodStarRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4914BE4 Offset: 0x4914BE4 VA: 0x4914BE4
		public string GetPriceStringForSpikedKnuckles() { throw new System.NotImplementedException(); }


		// RVA: 0x4914C68 Offset: 0x4914C68 VA: 0x4914C68
		public void PurchaseSpikedKnuckles(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4914D14 Offset: 0x4914D14 VA: 0x4914D14
		public void SpikedKnucklesPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4915130 Offset: 0x4915130 VA: 0x4915130
		public void SpikedKnucklesRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x49151D0 Offset: 0x49151D0 VA: 0x49151D0
		public string GetPriceStringForFameAndFortuneBundle(bool darkly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4915880 Offset: 0x4915880 VA: 0x4915880
		public void PurchaseBundleFameAndFortune(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491592C Offset: 0x491592C VA: 0x491592C
		public void BundleFameAndFortunePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4915CDC Offset: 0x4915CDC VA: 0x4915CDC
		public void BundleFameAndFortuneRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4915D58 Offset: 0x4915D58 VA: 0x4915D58
		public string GetPriceStringForGoldenPiggyBank() { throw new System.NotImplementedException(); }


		// RVA: 0x4915DDC Offset: 0x4915DDC VA: 0x4915DDC
		public void PurchaseGoldenPiggyBank(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4915E88 Offset: 0x4915E88 VA: 0x4915E88
		public void GoldenPiggyBankPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491626C Offset: 0x491626C VA: 0x491626C
		public void GoldenPiggyBankRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x49162E8 Offset: 0x49162E8 VA: 0x49162E8
		public string GetPriceStringForLuxuryAccess() { throw new System.NotImplementedException(); }


		// RVA: 0x491636C Offset: 0x491636C VA: 0x491636C
		public void PurchaseLuxuryAccess(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4916418 Offset: 0x4916418 VA: 0x4916418
		public void LuxuryAccessPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x49167FC Offset: 0x49167FC VA: 0x49167FC
		public void LuxuryAccessRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4916878 Offset: 0x4916878 VA: 0x4916878
		public string GetPriceStringForOutdoorLifestyle() { throw new System.NotImplementedException(); }


		// RVA: 0x49168FC Offset: 0x49168FC VA: 0x49168FC
		public void PurchaseOutdoorLifestyle(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49169A8 Offset: 0x49169A8 VA: 0x49169A8
		public void OutdoorLifestylePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4916D8C Offset: 0x4916D8C VA: 0x4916D8C
		public void OutdoorLifestyleRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4916E08 Offset: 0x4916E08 VA: 0x4916E08
		public string GetPriceStringForGoldenWrench() { throw new System.NotImplementedException(); }


		// RVA: 0x4916E8C Offset: 0x4916E8C VA: 0x4916E8C
		public void PurchaseGoldenWrench(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4916F38 Offset: 0x4916F38 VA: 0x4916F38
		public void GoldenWrenchPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4918214 Offset: 0x4918214 VA: 0x4918214
		public void GoldenWrenchRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4918290 Offset: 0x4918290 VA: 0x4918290
		public string GetPriceStringForGoldenResume() { throw new System.NotImplementedException(); }


		// RVA: 0x4918314 Offset: 0x4918314 VA: 0x4918314
		public void PurchaseGoldenResume(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49183C0 Offset: 0x49183C0 VA: 0x49183C0
		public void GoldenResumePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x49187A4 Offset: 0x49187A4 VA: 0x49187A4
		public void GoldenResumeRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4918820 Offset: 0x4918820 VA: 0x4918820
		public string GetPriceStringForGetOutJailCard() { throw new System.NotImplementedException(); }


		// RVA: 0x49188A4 Offset: 0x49188A4 VA: 0x49188A4
		public void PurchaseGetOutJailCard(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4918950 Offset: 0x4918950 VA: 0x4918950
		public void GetOutJailCardPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4918DA4 Offset: 0x4918DA4 VA: 0x4918DA4
		public void GetOutJailCardRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4918E20 Offset: 0x4918E20 VA: 0x4918E20
		public string GetPriceStringForExpansionPackInvestor() { throw new System.NotImplementedException(); }


		// RVA: 0x4918EA4 Offset: 0x4918EA4 VA: 0x4918EA4
		public void PurchaseExpansionPackInvestor(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4918F50 Offset: 0x4918F50 VA: 0x4918F50
		public void ExpansionPackInvestorPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4919358 Offset: 0x4919358 VA: 0x4919358
		public void ExpansionPackInvestorRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x49193D4 Offset: 0x49193D4 VA: 0x49193D4
		public string GetPriceStringForExpansionPackLandlord() { throw new System.NotImplementedException(); }


		// RVA: 0x4919458 Offset: 0x4919458 VA: 0x4919458
		public void PurchaseExpansionPackLandlord(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4919504 Offset: 0x4919504 VA: 0x4919504
		public void ExpansionPackLandlordPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4919BF4 Offset: 0x4919BF4 VA: 0x4919BF4
		public void ExpansionPackLandlordRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4919C70 Offset: 0x4919C70 VA: 0x4919C70
		public string GetPriceStringForExpansionPackBlackMarket() { throw new System.NotImplementedException(); }


		// RVA: 0x4919CF4 Offset: 0x4919CF4 VA: 0x4919CF4
		public void PurchaseExpansionPackBlackMarket(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4919DA0 Offset: 0x4919DA0 VA: 0x4919DA0
		public void ExpansionPackBlackMarketPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491A86C Offset: 0x491A86C VA: 0x491A86C
		public void ExpansionPackBlackMarketRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491A8E8 Offset: 0x491A8E8 VA: 0x491A8E8
		public string GetPriceStringForExpansionPackCult() { throw new System.NotImplementedException(); }


		// RVA: 0x491A96C Offset: 0x491A96C VA: 0x491A96C
		public void PurchaseExpansionPackCult(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491AA18 Offset: 0x491AA18 VA: 0x491AA18
		public void ExpansionPackCultPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491ADF0 Offset: 0x491ADF0 VA: 0x491ADF0
		public void ExpansionPackCultRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491AE6C Offset: 0x491AE6C VA: 0x491AE6C
		public string GetPriceStringForExpansionPackSecretAgent() { throw new System.NotImplementedException(); }


		// RVA: 0x491AEF0 Offset: 0x491AEF0 VA: 0x491AEF0
		public void PurchaseExpansionPackSecretAgent(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491AF9C Offset: 0x491AF9C VA: 0x491AF9C
		public void ExpansionPackSecretAgentPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491B41C Offset: 0x491B41C VA: 0x491B41C
		public void ExpansionPackSecretAgentRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491B498 Offset: 0x491B498 VA: 0x491B498
		public string GetPriceStringForExpansionPackZoo() { throw new System.NotImplementedException(); }


		// RVA: 0x491B51C Offset: 0x491B51C VA: 0x491B51C
		public void PurchaseExpansionPackZoo(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491B5C8 Offset: 0x491B5C8 VA: 0x491B5C8
		public void ExpansionPackZooPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491BA44 Offset: 0x491BA44 VA: 0x491BA44
		public void ExpansionPackZooRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491BAC0 Offset: 0x491BAC0 VA: 0x491BAC0
		public string GetPriceStringForExpansionPackRacing() { throw new System.NotImplementedException(); }


		// RVA: 0x491BB44 Offset: 0x491BB44 VA: 0x491BB44
		public void PurchaseExpansionPackRacing(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491BBF0 Offset: 0x491BBF0 VA: 0x491BBF0
		public void ExpansionPackRacingPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491C118 Offset: 0x491C118 VA: 0x491C118
		public void ExpansionPackRacingRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491C1B4 Offset: 0x491C1B4 VA: 0x491C1B4
		public string GetPriceStringForExpansionPackCasino() { throw new System.NotImplementedException(); }


		// RVA: 0x491C238 Offset: 0x491C238 VA: 0x491C238
		public void PurchaseExpansionPackCasino(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491C2E4 Offset: 0x491C2E4 VA: 0x491C2E4
		public void ExpansionPackCasinoPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491C7BC Offset: 0x491C7BC VA: 0x491C7BC
		public void ExpansionPackCasinoRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491C838 Offset: 0x491C838 VA: 0x491C838
		public string GetPriceStringForExpansionPackVampire() { throw new System.NotImplementedException(); }


		// RVA: 0x491C8BC Offset: 0x491C8BC VA: 0x491C8BC
		public void PurchaseExpansionPackVampire(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491C968 Offset: 0x491C968 VA: 0x491C968
		public void ExpansionPackVampirePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491CE74 Offset: 0x491CE74 VA: 0x491CE74
		public void ExpansionPackVampireRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491CEF0 Offset: 0x491CEF0 VA: 0x491CEF0
		public string GetPriceStringForCareerDealer() { throw new System.NotImplementedException(); }


		// RVA: 0x491CF74 Offset: 0x491CF74 VA: 0x491CF74
		public void PurchaseCareerDealer(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491D020 Offset: 0x491D020 VA: 0x491D020
		public void CareerDealerPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491D4F0 Offset: 0x491D4F0 VA: 0x491D4F0
		public void CareerDealerRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491D56C Offset: 0x491D56C VA: 0x491D56C
		public string GetPriceStringForBundleBillionaire(bool darkly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491DC1C Offset: 0x491DC1C VA: 0x491DC1C
		public void PurchaseBundleBillionaire(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491DCC8 Offset: 0x491DCC8 VA: 0x491DCC8
		public void BundleBillionairePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491E364 Offset: 0x491E364 VA: 0x491E364
		public void BundleBillionaireRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491E3E0 Offset: 0x491E3E0 VA: 0x491E3E0
		public string GetPriceStringForBundleBirthdayStarter(bool darkly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491EA54 Offset: 0x491EA54 VA: 0x491EA54
		public void PurchaseBundleBirthdayStarter(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491EB00 Offset: 0x491EB00 VA: 0x491EB00
		public void BundleBirthdayStarterPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491EEB0 Offset: 0x491EEB0 VA: 0x491EEB0
		public void BundleBirthdayStarterRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491EF2C Offset: 0x491EF2C VA: 0x491EF2C
		public string GetPriceStringForBundleBirthdayLegends(bool darkly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491F3B4 Offset: 0x491F3B4 VA: 0x491F3B4
		public void PurchaseBundleBirthdayLegends(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491F460 Offset: 0x491F460 VA: 0x491F460
		public void BundleBirthdayLegendsPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x491F810 Offset: 0x491F810 VA: 0x491F810
		public void BundleBirthdayLegendsRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x491F88C Offset: 0x491F88C VA: 0x491F88C
		public string GetPriceStringForBundleTimeIsMoney(bool darkly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491FCE0 Offset: 0x491FCE0 VA: 0x491FCE0
		public void PurchaseBundleTimeIsMoney(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x491FD8C Offset: 0x491FD8C VA: 0x491FD8C
		public void BundleTimeIsMoneyPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x492013C Offset: 0x492013C VA: 0x492013C
		public void BundleTimeIsMoneyRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x49201B8 Offset: 0x49201B8 VA: 0x49201B8
		public string GetPriceStringForBundleStarter1(bool darkly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4920640 Offset: 0x4920640 VA: 0x4920640
		public void PurchaseBundleStarter1(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49206EC Offset: 0x49206EC VA: 0x49206EC
		public void BundleStarter1Purchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4920A9C Offset: 0x4920A9C VA: 0x4920A9C
		public void BundleStarter1Restored() { throw new System.NotImplementedException(); }


		// RVA: 0x4920B18 Offset: 0x4920B18 VA: 0x4920B18
		public string GetPriceStringForBundleStarter2(bool darkly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4921018 Offset: 0x4921018 VA: 0x4921018
		public void PurchaseBundleStarter2(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49210C4 Offset: 0x49210C4 VA: 0x49210C4
		public void BundleStarter2Purchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4921474 Offset: 0x4921474 VA: 0x4921474
		public void BundleStarter2Restored() { throw new System.NotImplementedException(); }


		// RVA: 0x49214F0 Offset: 0x49214F0 VA: 0x49214F0
		public string GetPriceStringForBundlePartyAnimal(bool darkly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4921BA0 Offset: 0x4921BA0 VA: 0x4921BA0
		public void PurchaseBundlePartyAnimal(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4921C4C Offset: 0x4921C4C VA: 0x4921C4C
		public void BundlePartyAnimalPurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x4921FFC Offset: 0x4921FFC VA: 0x4921FFC
		public void BundlePartyAnimalRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4922078 Offset: 0x4922078 VA: 0x4922078
		public string GetPriceStringForBundleCrime(bool darkly = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4922728 Offset: 0x4922728 VA: 0x4922728
		public void PurchaseBundleCrime(int theIapOrigin, bool isFeatured = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49227D4 Offset: 0x49227D4 VA: 0x49227D4
		public void BundleCrimePurchased(bool isOriginalPurchase) { throw new System.NotImplementedException(); }


		// RVA: 0x492328C Offset: 0x492328C VA: 0x492328C
		public void BundleCrimeRestored() { throw new System.NotImplementedException(); }


		// RVA: 0x4923308 Offset: 0x4923308 VA: 0x4923308
		public void RestorePurchases() { throw new System.NotImplementedException(); }


		// RVA: 0x4923314 Offset: 0x4923314 VA: 0x4923314
		public void RestorePurchases(bool duplicatePurchase, Action onFinished) { throw new System.NotImplementedException(); }


		// RVA: 0x4923940 Offset: 0x4923940 VA: 0x4923940
		private void ShowRestoreResult(bool nativeFailed, bool backendFailed, bool found) { throw new System.NotImplementedException(); }


		// RVA: 0x4923860 Offset: 0x4923860 VA: 0x4923860
		private string GetErrorMessage(bool nativeFailed, bool backendFailed, bool storeStarted = True) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4923B2C Offset: 0x4923B2C VA: 0x4923B2C
		public static void add_OnUniversalPostPurchaseActivities(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4923BF0 Offset: 0x4923BF0 VA: 0x4923BF0
		public static void remove_OnUniversalPostPurchaseActivities(Action value) { throw new System.NotImplementedException(); }


		// RVA: 0x4923CB4 Offset: 0x4923CB4 VA: 0x4923CB4
		public void SetUIPurchaseProcessCallback(Action callbackForUI) { throw new System.NotImplementedException(); }


		// RVA: 0x49098AC Offset: 0x49098AC VA: 0x49098AC
		public void UniversalPostPurchaseActivities() { throw new System.NotImplementedException(); }


		// RVA: 0x4923CBC Offset: 0x4923CBC VA: 0x4923CBC
		public static void AppStoreConnectionErrorAlert() { throw new System.NotImplementedException(); }


		// RVA: 0x4923DDC Offset: 0x4923DDC VA: 0x4923DDC
		public void SetupFollowBackScenario(Scenario followUpScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4923DE4 Offset: 0x4923DE4 VA: 0x4923DE4
		public void ProcessPurchaseOperation(Scenario extraScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x49242E4 Offset: 0x49242E4 VA: 0x49242E4
		public Scenario ConsumeNextScenario() { throw new System.NotImplementedException(); }


		// RVA: 0x49100C8 Offset: 0x49100C8 VA: 0x49100C8
		private void SetupNextScenarioWithFollowUp(Scenario feedbackScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4909460 Offset: 0x4909460 VA: 0x4909460
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
