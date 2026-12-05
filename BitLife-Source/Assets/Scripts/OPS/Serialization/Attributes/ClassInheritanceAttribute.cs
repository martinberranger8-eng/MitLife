namespace OPS.Serialization.Attributes
{
	[Usage(4, AllowMultiple = True, Inherited = False)]
	public class ClassInheritanceAttribute : Attribute // TypeDefIndex: 9472
	{
		// Fields
		private Type inheritanceType; // 0x10
		private int index; // 0x18

		// Properties
		public Type InheritanceType { get; }
		public int Index { get; }

		// Methods

		// RVA: 0x4B35C3C Offset: 0x4B35C3C VA: 0x4B35C3C
		public Type get_InheritanceType() { throw new System.NotImplementedException(); }


		// RVA: 0x4B35C44 Offset: 0x4B35C44 VA: 0x4B35C44
		public int get_Index() { throw new System.NotImplementedException(); }


		// RVA: 0x4B35C4C Offset: 0x4B35C4C VA: 0x4B35C4C
		public void .ctor(Type _InheritanceType, int _Index) { throw new System.NotImplementedException(); }
	}

}
