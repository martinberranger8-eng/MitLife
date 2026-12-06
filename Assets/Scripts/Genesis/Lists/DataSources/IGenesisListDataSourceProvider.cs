namespace Genesis.Lists.DataSources
{
	public interface IGenesisListDataSourceProvider // TypeDefIndex: 6390
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract IEnumerable<GenesisListDataSourceItem> GetItems(ScenarioController controller, GenesisListDefinition definition);
	}

}
