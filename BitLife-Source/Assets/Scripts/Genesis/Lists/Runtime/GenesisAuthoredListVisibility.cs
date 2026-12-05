namespace Genesis.Lists.Runtime
{
	internal static class GenesisAuthoredListVisibility // TypeDefIndex: 6350
	{
		// Fields
		private static readonly ConditionalWeakTable<List, GenesisAuthoredListVisibility.Rows> Tracked; // 0x0

		// Methods

		// RVA: 0x455F248 Offset: 0x455F248 VA: 0x455F248
		internal static void Begin(List list, bool refreshAuthored = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4561770 Offset: 0x4561770 VA: 0x4561770
		internal static bool RefreshesAuthored(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x4561860 Offset: 0x4561860 VA: 0x4561860
		internal static void Track(List list, ListItem item, Func<bool> visible, Func<ListItem> build, bool initiallyVisible = True, bool refreshPresentationOnShow = False, Func<bool> retainedOriginalObjectVisible) { throw new System.NotImplementedException(); }

		// RVA: 0x456AFFC Offset: 0x456AFFC VA: 0x456AFFC
		internal static bool TracksRetainedOriginalObjects(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x456B198 Offset: 0x456B198 VA: 0x456B198
		internal static IReadOnlyList<GenesisAuthoredListVisibility.Change> PrepareRetainedObjectHides(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x456B53C Offset: 0x456B53C VA: 0x456B53C
		internal static IReadOnlyList<GenesisAuthoredListVisibility.Change> Prepare(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x456B894 Offset: 0x456B894 VA: 0x456B894
		internal static bool TryGetInsertionIndex(List list, GenesisAuthoredListVisibility.Change change, out int index) { throw new System.NotImplementedException(); }


		// RVA: 0x456BC60 Offset: 0x456BC60 VA: 0x456BC60
		internal static bool Commit(List list, GenesisAuthoredListVisibility.Change change) { throw new System.NotImplementedException(); }


		// RVA: 0x456BB40 Offset: 0x456BB40 VA: 0x456BB40
		private static bool IsCurrent(List list, GenesisAuthoredListVisibility.Change change, out GenesisAuthoredListVisibility.Rows rows) { throw new System.NotImplementedException(); }


		// RVA: 0x456BD38 Offset: 0x456BD38 VA: 0x456BD38
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
