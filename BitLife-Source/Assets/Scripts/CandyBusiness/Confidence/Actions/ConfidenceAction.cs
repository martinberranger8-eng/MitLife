namespace CandyBusiness.Confidence.Actions
{
	public abstract class ConfidenceAction // TypeDefIndex: 9424
	{
		// Fields
		[CompilerGenerated]
		private ConfidenceActionSchema <Schema>k__BackingField; // 0x10
		[CompilerGenerated]
		private ConfidenceParameter[] <Parameters>k__BackingField; // 0x18

		// Properties
		protected ConfidenceActionSchema Schema { get; set; }
		protected ConfidenceParameter[] Parameters { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B268A4 Offset: 0x4B268A4 VA: 0x4B268A4
		protected ConfidenceActionSchema get_Schema() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B268AC Offset: 0x4B268AC VA: 0x4B268AC
		private void set_Schema(ConfidenceActionSchema value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B268B4 Offset: 0x4B268B4 VA: 0x4B268B4
		protected ConfidenceParameter[] get_Parameters() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B268BC Offset: 0x4B268BC VA: 0x4B268BC
		private void set_Parameters(ConfidenceParameter[] value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B268C4 Offset: 0x4B268C4 VA: 0x4B268C4
		protected void .ctor(ConfidenceActionSchema schema) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1 Slot: 4
		public abstract void Execute();

		// RVA: 0x4B26A78 Offset: 0x4B26A78 VA: 0x4B26A78
		public object[] ResolveParameterValues() { throw new System.NotImplementedException(); }


		// RVA: 0x4B21148 Offset: 0x4B21148 VA: 0x4B21148
		public static ConfidenceAction Create(ConfidenceActionSchema schema) { throw new System.NotImplementedException(); }

	}

}
