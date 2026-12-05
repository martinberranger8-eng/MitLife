namespace BitLife.UI.Managers
{
	public class UIEmoticonEmitterManager : MonoBehaviour // TypeDefIndex: 7005
	{
		// Fields
		private const float WIDTH = 1242;
		private const float MARGIN = 100;
		private float TOP; // 0x20
		private float BOTTOM; // 0x24
		[SerializeField]
		private UIEmoticon[] icons; // 0x28
		[SerializeField]
		private UIEmoticon iconTemplate; // 0x30
		[SerializeField]
		private Sprite spriteA; // 0x38
		[SerializeField]
		private Sprite spriteB; // 0x40
		[SerializeField]
		private float lifeTime; // 0x48
		[SerializeField]
		private float maxSpeed; // 0x4C
		[SerializeField]
		private float minSpeed; // 0x50
		[SerializeField]
		private float maxRotationSpeed; // 0x54
		[SerializeField]
		private float startRotationSpeed; // 0x58
		[SerializeField]
		private float endRotationSpeed; // 0x5C
		[SerializeField]
		private float maxScale; // 0x60
		[SerializeField]
		private float minScale; // 0x64
		[SerializeField]
		private int count; // 0x68

		// Methods

		// RVA: 0x47B1CE0 Offset: 0x47B1CE0 VA: 0x47B1CE0
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x47B1F14 Offset: 0x47B1F14 VA: 0x47B1F14
		private void SetupForConfetti() { throw new System.NotImplementedException(); }


		// RVA: 0x47B2148 Offset: 0x47B2148 VA: 0x47B2148
		public void StartEmitting(SCENARIO_BACKGROUND_EFFECT bgEffect) { throw new System.NotImplementedException(); }


		// RVA: 0x47B2178 Offset: 0x47B2178 VA: 0x47B2178
		private void EmitConfetti() { throw new System.NotImplementedException(); }


		// RVA: 0x47B2320 Offset: 0x47B2320 VA: 0x47B2320
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
