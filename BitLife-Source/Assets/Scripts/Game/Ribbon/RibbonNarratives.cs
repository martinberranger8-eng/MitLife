namespace Game.Ribbon
{
	public static class RibbonNarratives // TypeDefIndex: 8826
	{
		// Fields
		public const string Continue = "Continue";
		public const string Cancel = "Cancel";
		public const string Confirm = "Confirm";
		public const string Loading = "Loading...";
		public const string Yes = "Yes";
		public const string Ok = "OK";
		public const string TryAgain = "Try Again";
		public const string CancelAndTryAgain = "Cancel and try again";
		public const string DiscardChangesTitle = "Discard Changes?";
		public const string DiscardChangesBody = "You\'ve equipped a Ribbon for the new life you\'re creating. Leave this screen and discard your changes?";
		public const string OfflineTitle = "Offline";
		public const string OfflineMidLifeBody = "You are currently offline. Check your internet connection and reload to keep playing this life.";
		public const string UnavailableTitle = "Ribbons Unavailable";
		public const string UnavailableBody = "You cannot equip Ribbons without a stable internet connection.\nDo you want to continue?";
		public const string UnavailableNoRibbonBody = "You cannot earn Ribbons without a stable internet connection.\nDo you want to continue?";
		public const string StartOfflineLifeConfirmBody = "Are you sure you want to start a life in Offline Mode?\n\nYou will not be able to undo this later, even when you come back online.";
		public const string ErrorTitle = "Error";
		public const string RibbonsErrorBody = "Ribbons encountered an error.";
		public const string ContinueInOfflineMode = "Continue in Offline Mode";
		public const string OfflineModeWarningBody = "You won\'t be able to use Ribbons or earn XP while in Offline Mode.\n\nThis cannot be undone.";
		public const string AtDeathOfflineBody = "You are offline.\nConnect to the internet to receive Ribbon XP and any new Ribbons.";
		public const string AtDeathOfflineModeBody = "You could not earn XP because you started this life in Offline Mode.";
		public const string AtDeathOfflineModeNoRibbonBody = "You could not earn Ribbons because you played this life in Offline Mode.";
		public const string GodModeBody = "You won\'t be able to earn XP or Ribbons if you use God Mode to start this life.\n\nThis cannot be undone.";
		public const string GoBack = "Go back";
		public const string AtDeathErrorBody = "BitLife encountered an error while saving your progress.";
		public const string AtDeathProceedConfirmBody = "You won\'t be able to earn XP or Ribbons if you proceed in Offline Mode.\nThis can\'t be undone.";
		public const string ProgressTitle = "Ribbon Progress";
		public const string ProgressBanner = "Your Life earned Ribbon XP!";
		private const string XpNumberPlaceholder = "131";
		private const string XpCapNumberPlaceholder = "141";
		public const string XpLifeCapWithCap = "XP Life Cap: 131/141";
		public const string XpThisLife = "131 XP this life";
		public const string XpGain = "+131 XP";
		public const string XpPillText = "+XP";
		public const string LevelUpPending = "Level up pending";
		public const string NewEffectAvailable = "New Effect Available!";
		public const string NewRewardAvailable = "New Reward Available!";
		public const string LevelShort = "Lv. {0}";
		public const string LevelShortPill = "LV{0}";
		public const string LevelShortMax = "Lv. {0} (Max)";
		public const string XpCappedTitle = "Max XP Reached!";
		public const string XpCappedBody = "You\'ve reached the XP cap you can earn for the {0} Ribbon this life!\n\nYou won\'t earn any more Ribbon XP for the {0} Ribbon until your next life.";
		public const string UnlockedTitle = "Ribbon Unlocked!";
		public const string MoreInfo = "More Info...";
		public const string Equip = "Equip";
		public const string Unequip = "Un-equip";
		public const string Equipped = "Equipped";
		public const string ComingSoon = "COMING SOON";
		public const string HowToUnlock = "How to unlock:";
		public const string HowToUnlockHeader = "How to Unlock";
		public const string OwnedHeader = "You own this Ribbon";
		public const string OwnedBody = "Ribbon progression coming soon.\nLevels and effects will unlock in a future update.";
		public const string MaxHeader = "All Effects Unlocked!";
		public const string EffectsHeader = "Effects";
		public const string XpSourcesHeader = "XP Sources";
		public const string MaxBody = "You won\'t get more XP for this Ribbon, but you can enjoy its perks while equipped.";
		public const string MaxLevelBadge = "LEVEL {0} · MAX";
		public const string RibbonsLevel = "Ribbons L{0}";
		public const string Ribbons = "Ribbons";
		public const string TileEquippedMax = "Equipped, max level";
		public const string TileEquippedLevel = "Equipped, level {0}";
		public const string TileMaxLevel = "Max level";
		public const string TileLevel = "Level {0}";
		public const string TileComingSoon = "Coming Soon!";
		public const string TileLocked = "Locked";
		public const string RewardLevel = "Level {0}";
		public const string RewardQuantity = "x{0}";
		public const string EarnedRibbonForLiving = "{0} earned a Ribbon for living {1} life.";
		public const string SurrenderBodyLosesXp = "Don\'t give up on {0}! Surrendering means losing all the Ribbon XP you\'ve earned this Life.";
		public const string SurrenderConfirmationLosesXp = "Are you sure you want to surrender the life of {0}? <color=#E02020>You\'ll lose all Ribbon XP earned this Life.</color>";
		public const string SwitchBodyLosesXp = "Switch lives to play as your {0}, {1}! Switching means losing all the Ribbon XP you\'ve earned this Life.";
		public const string SwitchConfirmationLosesXp = "Are you sure you want to switch lives to play as your {0}, {1}? <color=#E02020>You\'ll lose all Ribbon XP earned this Life.</color>";
		public const string EquipRibbon = "Equip Ribbon";
		public const string SwitchToChildTitle = "Ribbon";
		public const string SwitchToChildKeep = "Use This Ribbon";
		public const string SwitchToChildChange = "Change This Ribbon";
		public const string CurrentRibbonNone = "Current Ribbon: None";
		public const string CurrentRibbon = "Current Ribbon: {0}";
		public const string CurrentRibbonLevel = "Current Ribbon: {0} Lv.{1}";
		public const string GuideChooseRibbon = "Choose a Ribbon to start your first Ribbon Life!";
		public const string GuideSelectRibbon = "Select a Ribbon";
		public const string GuideEquipRibbon = "Equip it to apply its effects to your character\'s Life!";
		public const string GuideBackToStart = "Tap \"Back\" to exit this screen";
		public const string GuideStartLife = "Start your Life with the equipped Ribbon!";
		public const string NewPillText = "NEW";

		// Methods

		// RVA: 0x4A5415C Offset: 0x4A5415C VA: 0x4A5415C
		public static string FormatExperienceString(string value, int xp, int cap = 400) { throw new System.NotImplementedException(); }

		// RVA: 0x4A552F0 Offset: 0x4A552F0 VA: 0x4A552F0
		public static string FormatAndCache(string template, object[] args) { throw new System.NotImplementedException(); }


		// RVA: 0x4A55390 Offset: 0x4A55390 VA: 0x4A55390
		public static string FormatRibbonAndCache(string template, string ribbonName, int level = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4A5548C Offset: 0x4A5548C VA: 0x4A5548C
		public static string FormatAndCacheIfTranslated(string template, object[] args, object[] translatedArgs) { throw new System.NotImplementedException(); }


		// RVA: 0x4A55594 Offset: 0x4A55594 VA: 0x4A55594
		public static string FormatSwitchLosesXp(string template, string relationship, string firstName) { throw new System.NotImplementedException(); }


		// RVA: 0x4A55688 Offset: 0x4A55688 VA: 0x4A55688
		public static string WithRelationship(string template, string relationship) { throw new System.NotImplementedException(); }


		// RVA: 0x4A556EC Offset: 0x4A556EC VA: 0x4A556EC
		public static string GetEarnedRibbonForLivingLabel(string firstName, BADGE_TYPE badge) { throw new System.NotImplementedException(); }


		// RVA: 0x4A55790 Offset: 0x4A55790 VA: 0x4A55790
		public static string WithBadge(string template, BADGE_TYPE badge) { throw new System.NotImplementedException(); }


		// RVA: 0x4A558A0 Offset: 0x4A558A0 VA: 0x4A558A0
		public static string GetDisplayLabel(string ribbonName, int level) { throw new System.NotImplementedException(); }


		// RVA: 0x4A55A48 Offset: 0x4A55A48 VA: 0x4A55A48
		private static string FormatRibbonLabel(string template, string ribbonName, int level) { throw new System.NotImplementedException(); }

	}

}
