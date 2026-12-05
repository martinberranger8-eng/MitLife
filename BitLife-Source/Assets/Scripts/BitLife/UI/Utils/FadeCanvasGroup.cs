namespace BitLife.UI.Utils
{
	public class FadeCanvasGroup : MonoBehaviour // TypeDefIndex: 6925
	{
		// Fields
		[SerializeField]
		private CanvasGroup canvasGroup; // 0x20
		[SerializeField]
		private float startValue; // 0x28
		[SerializeField]
		private float endValue; // 0x2C
		[SerializeField]
		private float delayDuration; // 0x30
		[SerializeField]
		private float fadeDuration; // 0x34
		[SerializeField]
		private float fadeOutDuration; // 0x38
		[SerializeField]
		private float elapsedTime; // 0x3C
		[SerializeField]
		private bool isFadingInOnEnable; // 0x40
		[SerializeField]
		private bool resetOnDisable; // 0x41
		private Coroutine fade; // 0x48

		// Properties
		public float FadeOutDuration { get; }

		// Methods

		// RVA: 0x46A781C Offset: 0x46A781C VA: 0x46A781C
		public float get_FadeOutDuration() { throw new System.NotImplementedException(); }


		// RVA: 0x46A7824 Offset: 0x46A7824 VA: 0x46A7824
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x46A7A44 Offset: 0x46A7A44 VA: 0x46A7A44
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x46A79B4 Offset: 0x46A79B4 VA: 0x46A79B4
		public void FadeIn() { throw new System.NotImplementedException(); }


		// RVA: 0x46A7AE4 Offset: 0x46A7AE4 VA: 0x46A7AE4
		public IEnumerator FadeInAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x46A7B7C Offset: 0x46A7B7C VA: 0x46A7B7C
		public void FadeOut(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x46A7C1C Offset: 0x46A7C1C VA: 0x46A7C1C
		public IEnumerator FadeOutAnimation(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x46A7928 Offset: 0x46A7928 VA: 0x46A7928
		private void SetValue(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x46A7CC4 Offset: 0x46A7CC4 VA: 0x46A7CC4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
