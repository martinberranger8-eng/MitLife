namespace Genesis.Lists.Runtime
{
	public static class GenesisListBuilder // TypeDefIndex: 6344
	{
		// Fields
		private static readonly ConditionalWeakTable<ListItem, GenesisListBuilder.ObjectPresentationBinding> ObjectPresentationBindings; // 0x0
		private static readonly List<WeakReference<ListItem>> ObjectPresentationRows; // 0x8
		private static readonly ConditionalWeakTable<ListItem, GenesisListBuilder.AuthoredPresentationBinding> AuthoredPresentationBindings; // 0x10
		private static readonly List<WeakReference<ListItem>> AuthoredPresentationRows; // 0x18
		private static readonly Dictionary<string, THEME_IMAGE> PresetImageIds; // 0x20

		// Methods

		// RVA: 0x455E8D0 Offset: 0x455E8D0 VA: 0x455E8D0
		public static List Build(GenesisListDefinition definition, ScenarioController controller, GenesisListInvocationSource invocationSource = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4560DE0 Offset: 0x4560DE0 VA: 0x4560DE0
		private static bool IsRefreshableVisibilityItem(GenesisListItemDefinition item) { throw new System.NotImplementedException(); }


		// RVA: 0x4560AC0 Offset: 0x4560AC0 VA: 0x4560AC0
		private static void AddAuthoredItem(List list, GenesisListItemDefinition itemDefinition, ScenarioController controller, GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x455F35C Offset: 0x455F35C VA: 0x455F35C
		private static void BuildSectioned(List list, GenesisListDefinition definition, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45619E8 Offset: 0x45619E8 VA: 0x45619E8
		private static GenesisListDefinition CreateSectionDataSourceDefinition(GenesisListDefinition parent, GenesisListSection section) { throw new System.NotImplementedException(); }


		// RVA: 0x4561BA8 Offset: 0x4561BA8 VA: 0x4561BA8
		internal static ListItem BuildDynamicItem(GenesisListItemDefinition definition, ScenarioController controller, GenesisListDefinition listDefinition) { throw new System.NotImplementedException(); }


		// RVA: 0x455756C Offset: 0x455756C VA: 0x455756C
		internal static ListItem BuildDynamicItem(GenesisListItemDefinition definition, ScenarioController controller, GenesisListDefinition listDefinition, SimPerson menuPerson) { throw new System.NotImplementedException(); }


		// RVA: 0x4560E5C Offset: 0x4560E5C VA: 0x4560E5C
		private static ListItem BuildListItem(GenesisListItemDefinition definition, ScenarioController controller, GenesisListDefinition listDefinition, object focusObject, string focusMemoryKey) { throw new System.NotImplementedException(); }


		// RVA: 0x45621D0 Offset: 0x45621D0 VA: 0x45621D0
		private static GenesisListBuilder.IapGateOutcome EvaluateIapGate(GenesisListItemDefinition definition, out int sealOrigin) { throw new System.NotImplementedException(); }


		// RVA: 0x45638F4 Offset: 0x45638F4 VA: 0x45638F4
		private static void ApplySeal(ListItem item, int sealOrigin) { throw new System.NotImplementedException(); }


		// RVA: 0x4563C8C Offset: 0x4563C8C VA: 0x4563C8C
		private static int ResolveSealOrigin(string paywallIapOrigin, string gate) { throw new System.NotImplementedException(); }


		// RVA: 0x4563D68 Offset: 0x4563D68 VA: 0x4563D68
		private static bool TryParseIapOrigin(string raw, out int origin) { throw new System.NotImplementedException(); }


		// RVA: 0x4561D40 Offset: 0x4561D40 VA: 0x4561D40
		private static bool TryBuildSpecialItem(GenesisListItemDefinition definition, ScenarioController controller, GenesisListDefinition listDefinition, string injectedTitle, object focusObject, string focusMemoryKey, out ListItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x4563E98 Offset: 0x4563E98 VA: 0x4563E98
		private static bool TryResolveObjectGodModeTarget(GenesisListDefinition listDefinition, ScenarioController controller, object focusObject, string focusMemoryKey, out GenesisDataEntity target, out string containerId, out string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x455FE40 Offset: 0x455FE40 VA: 0x455FE40
		private static void BuildDataSourceItems(List list, GenesisListDefinition definition, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4564908 Offset: 0x4564908 VA: 0x4564908
		private static bool IsRetainedObjectVisible(GenesisListBuilder.ObjectPresentationBinding binding) { throw new System.NotImplementedException(); }


		// RVA: 0x4564604 Offset: 0x4564604 VA: 0x4564604
		private static bool HasOriginalObjectConstraints(GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x45647B8 Offset: 0x45647B8 VA: 0x45647B8
		private static void GuardOriginalObjectCallback(ListItem item, GenesisListBuilder.ObjectPresentationBinding binding) { throw new System.NotImplementedException(); }


		// RVA: 0x4564C70 Offset: 0x4564C70 VA: 0x4564C70
		private static bool MatchesRetainedObjectPredicate(GenesisDataEntity target, string predicate) { throw new System.NotImplementedException(); }


		// RVA: 0x4564E00 Offset: 0x4564E00 VA: 0x4564E00
		private static bool RefreshRetainedObjectVisibility(ListItem item, GenesisListBuilder.ObjectPresentationBinding binding) { throw new System.NotImplementedException(); }


		// RVA: 0x455F890 Offset: 0x455F890 VA: 0x455F890
		private static List BindObjectGodModeEditors(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x4565074 Offset: 0x4565074 VA: 0x4565074
		private static void RefreshObjectGodModeRows(List list, GenesisDataEntity target) { throw new System.NotImplementedException(); }


		// RVA: 0x4564F3C Offset: 0x4564F3C VA: 0x4564F3C
		private static void ApplyObjectPresentation(ListItem item, GenesisListBuilder.ObjectPresentationBinding binding) { throw new System.NotImplementedException(); }


		// RVA: 0x45656F8 Offset: 0x45656F8 VA: 0x45656F8
		private static void RefreshObjectPresentations(List<ListItem> changed) { throw new System.NotImplementedException(); }


		// RVA: 0x4563904 Offset: 0x4563904 VA: 0x4563904
		private static void BindAuthoredPresentation(ListItem item, GenesisListItemDefinition definition, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4565F24 Offset: 0x4565F24 VA: 0x4565F24
		internal static void BindNativeDynamicPresentation(List list, ListItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x4564638 Offset: 0x4564638 VA: 0x4564638
		private static void EnsurePresentationNotification() { throw new System.NotImplementedException(); }


		// RVA: 0x4566098 Offset: 0x4566098 VA: 0x4566098
		private static void RefreshAuthoredPresentations() { throw new System.NotImplementedException(); }


		// RVA: 0x4562FAC Offset: 0x4562FAC VA: 0x4562FAC
		private static bool TryBuildEagerSelectionList(IList<ScenarioAction> actionList, ScenarioController controller, GenesisListDefinition currentListDefinition, out List selectionList) { throw new System.NotImplementedException(); }


		// RVA: 0x4563128 Offset: 0x4563128 VA: 0x4563128
		private static bool TryBuildDeferredSelectionList(IList<ScenarioAction> actionList, GenesisListDefinition currentListDefinition, GenesisListItemRuntimeContext runtimeContext, out DeferredSelectionList selectionListProvider) { throw new System.NotImplementedException(); }


		// RVA: 0x456330C Offset: 0x456330C VA: 0x456330C
		private static bool TryBuildRestoreOnlySelectionList(IList<ScenarioAction> actions, GenesisListDefinition parentDefinition, ScenarioController controller, out DeferredSelectionList provider) { throw new System.NotImplementedException(); }


		// RVA: 0x45674B0 Offset: 0x45674B0 VA: 0x45674B0
		private static bool HasRestoreOnlyListOption(AdvancedLogicBlock logic) { throw new System.NotImplementedException(); }


		// RVA: 0x45679D4 Offset: 0x45679D4 VA: 0x45679D4
		private static bool TrySelectRestoreOnlyListResource(AdvancedLogicBlock logic, ScenarioController controller, out string resource) { throw new System.NotImplementedException(); }


		// RVA: 0x4567C80 Offset: 0x4567C80 VA: 0x4567C80
		private static bool IsSafeRestoreCondition(AdvancedLogicCondition condition) { throw new System.NotImplementedException(); }


		// RVA: 0x456768C Offset: 0x456768C VA: 0x456768C
		private static bool TryParseRestoreOnlyListOption(AdvancedLogicThen then, out string resource) { throw new System.NotImplementedException(); }


		// RVA: 0x4566F4C Offset: 0x4566F4C VA: 0x4566F4C
		private static bool TryClassifySelectionListRoute(IList<ScenarioAction> actionList, GenesisListDefinition currentListDefinition, out string listResourceName, out List<string> focusSetupRoutes) { throw new System.NotImplementedException(); }


		// RVA: 0x4562E8C Offset: 0x4562E8C VA: 0x4562E8C
		private static bool CanAttemptEagerSelectionListBuild(GenesisListItemDefinition definition, bool sealRow, object focusObject, string focusMemoryKey) { throw new System.NotImplementedException(); }


		// RVA: 0x456310C Offset: 0x456310C VA: 0x456310C
		private static bool CanAttemptDeferredSelectionListBuild(GenesisListItemDefinition definition, bool sealRow) { throw new System.NotImplementedException(); }


		// RVA: 0x4567364 Offset: 0x4567364 VA: 0x4567364
		private static bool RequiresDeferredSelectionListBuild(ICollection<string> focusSetupRoutes, GenesisListItemRuntimeContext runtimeContext) { throw new System.NotImplementedException(); }


		// RVA: 0x4567D0C Offset: 0x4567D0C VA: 0x4567D0C
		private static bool IsSimpleListRoute(ScenarioCondition condition) { throw new System.NotImplementedException(); }


		// RVA: 0x4567EE0 Offset: 0x4567EE0 VA: 0x4567EE0
		private static bool TryGetDeterministicFocusSetupRoute(ScenarioCondition condition, out string setupRoute) { throw new System.NotImplementedException(); }


		// RVA: 0x45680F4 Offset: 0x45680F4 VA: 0x45680F4
		private static bool IsDeterministicFocusOnlyRoute(string route) { throw new System.NotImplementedException(); }


		// RVA: 0x4568508 Offset: 0x4568508 VA: 0x4568508
		private static bool IsValidFocusSource(string source) { throw new System.NotImplementedException(); }


		// RVA: 0x45686C8 Offset: 0x45686C8 VA: 0x45686C8
		private static bool IsSafeFocusToken(string value) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		private static bool IsNullOrEmpty<T>(ICollection<T> collection) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x570F1C4 Offset: 0x570F1C4 VA: 0x570F1C4
		|-GenesisListBuilder.IsNullOrEmpty<KeyValuePair<object, object>>
		|
		|-RVA: 0x570F28C Offset: 0x570F28C VA: 0x570F28C
		|-GenesisListBuilder.IsNullOrEmpty<object>
		|
		|-RVA: 0x570F354 Offset: 0x570F354 VA: 0x570F354
		|-GenesisListBuilder.IsNullOrEmpty<__Il2CppFullySharedGenericType>
		*/

		// RVA: 0x4562468 Offset: 0x4562468 VA: 0x4562468
		private static void PrepareActionList(IEnumerable<ScenarioAction> actions, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4562BDC Offset: 0x4562BDC VA: 0x4562BDC
		private static void ApplyBarGraph(ListItem item, GenesisListBarGraphDefinition barGraph, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45688E8 Offset: 0x45688E8 VA: 0x45688E8
		internal static float NativeRelationshipBarValue(SimPerson native) { throw new System.NotImplementedException(); }


		// RVA: 0x4568900 Offset: 0x4568900 VA: 0x4568900
		internal static BarGraphSourceType NativeRelationshipBarSource(SimPerson native) { throw new System.NotImplementedException(); }


		// RVA: 0x45687B0 Offset: 0x45687B0 VA: 0x45687B0
		internal static bool TryResolveNpcNativeRelationship(ScenarioController controller, string valueExpression, out SimPerson native) { throw new System.NotImplementedException(); }


		// RVA: 0x4563680 Offset: 0x4563680 VA: 0x4563680
		private static void ApplyButtonStyleOverride(ListItem item, GenesisListItemDefinition definition, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4563804 Offset: 0x4563804 VA: 0x4563804
		private static void ApplyAuthoredColors(ListItem item, GenesisListItemDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x45691D8 Offset: 0x45691D8 VA: 0x45691D8
		private static Nullable<Color> ParseAuthoredColor(string raw, string field, string tileId) { throw new System.NotImplementedException(); }


		// RVA: 0x4568FA0 Offset: 0x4568FA0 VA: 0x4568FA0
		private static void ApplyImageOverride(ListItem item, string overrideId, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x456949C Offset: 0x456949C VA: 0x456949C
		private static bool TryResolvePresetImage(string overrideId, out Sprite sprite) { throw new System.NotImplementedException(); }


		// RVA: 0x4569674 Offset: 0x4569674 VA: 0x4569674
		private static bool TryResolveRealEmoji(string emojiExpression, out Sprite sprite) { throw new System.NotImplementedException(); }


		// RVA: 0x45699F0 Offset: 0x45699F0 VA: 0x45699F0
		private static Sprite EmojiPlaceholder() { throw new System.NotImplementedException(); }


		// RVA: 0x456986C Offset: 0x456986C VA: 0x456986C
		private static void ApplyRemoteImageOverride(ListItem item, string contentId) { throw new System.NotImplementedException(); }


		// RVA: 0x4569ABC Offset: 0x4569ABC VA: 0x4569ABC
		private static Sprite CreateRemoteSprite(string contentId) { throw new System.NotImplementedException(); }


		// RVA: 0x4568D84 Offset: 0x4568D84 VA: 0x4568D84
		private static void ApplyEmojiButtonStyle(ListItem item, string emojiExpression) { throw new System.NotImplementedException(); }


		// RVA: 0x456899C Offset: 0x456899C VA: 0x456899C
		private static float EvaluateFloat(ScenarioController controller, string valueExpression) { throw new System.NotImplementedException(); }


		// RVA: 0x4568CFC Offset: 0x4568CFC VA: 0x4568CFC
		private static BAR_GRAPH_COLOR_SCHEME ParseColorScheme(string style) { throw new System.NotImplementedException(); }


		// RVA: 0x4562A0C Offset: 0x4562A0C VA: 0x4562A0C
		private static string ResolveItemIcon(ScenarioController controller, string icon) { throw new System.NotImplementedException(); }


		// RVA: 0x455F084 Offset: 0x455F084 VA: 0x455F084
		private static string InjectString(ScenarioController controller, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x456282C Offset: 0x456282C VA: 0x456282C
		private static SimPerson ResolveFocusedPerson(ScenarioController controller, object focusObject, string focusMemoryKey) { throw new System.NotImplementedException(); }


		// RVA: 0x4569E98 Offset: 0x4569E98 VA: 0x4569E98
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
