namespace BitLife.UI.Utils
{
	[Extension]
	public static class ExRectTransform // TypeDefIndex: 6916
	{
		// Fields
		private static bool isInTransition; // 0x0

		// Methods

		// RVA: 0x46A3F3C Offset: 0x46A3F3C VA: 0x46A3F3C
		public static bool IsInTransit() { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A3F88 Offset: 0x46A3F88 VA: 0x46A3F88
		private static float GetTotalHierarchialScaleRecursively(Transform transform, float scale) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4054 Offset: 0x46A4054 VA: 0x46A4054
		public static float GetHeight(RectTransform rect) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A24C4 Offset: 0x46A24C4 VA: 0x46A24C4
		public static void SetHeight(RectTransform rect, float height) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A2508 Offset: 0x46A2508 VA: 0x46A2508
		public static void SetWidth(RectTransform rect, float width) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4078 Offset: 0x46A4078 VA: 0x46A4078
		public static void MoveTo(RectTransform rect, Vector2 pos) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4210 Offset: 0x46A4210 VA: 0x46A4210
		public static void ScaleTo(RectTransform rect, float size) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A43A8 Offset: 0x46A43A8 VA: 0x46A43A8
		public static void ScaleToInAxis(RectTransform rect, float size, int axis) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A44CC Offset: 0x46A44CC VA: 0x46A44CC
		public static bool IsStretchingHorizontally(RectTransform rect) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4528 Offset: 0x46A4528 VA: 0x46A4528
		public static RectTransform SetHorizontalStretch(RectTransform rect) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A45AC Offset: 0x46A45AC VA: 0x46A45AC
		public static RectTransform SetOffsetToZero(RectTransform rect, bool doleft = True, bool doright = True) { throw new System.NotImplementedException(); }

		[Extension]
		// RVA: 0x46A461C Offset: 0x46A461C VA: 0x46A461C
		public static void SetLeft(RectTransform rt, float left) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4660 Offset: 0x46A4660 VA: 0x46A4660
		public static void SetRight(RectTransform rt, float right) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A46A4 Offset: 0x46A46A4 VA: 0x46A46A4
		public static void SetTop(RectTransform rt, float top) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A46E8 Offset: 0x46A46E8 VA: 0x46A46E8
		public static void SetBottom(RectTransform rt, float bottom) { throw new System.NotImplementedException(); }


		// RVA: 0x46A472C Offset: 0x46A472C VA: 0x46A472C
		public static void DisableTransit(Transform transform) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4778 Offset: 0x46A4778 VA: 0x46A4778
		public static IEnumerator Twirl(RectTransform rect, float startRotationSpeed, float endRotationSpeed, float duration) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4834 Offset: 0x46A4834 VA: 0x46A4834
		public static IEnumerator Slide(RectTransform rect, Vector2 startPos, Vector2 endPos, float duration, bool setIsInTransitFlag = True, bool isLinear = False, CurveType curveType = 0, bool isOscillating = False) { throw new System.NotImplementedException(); }

		[Extension]
		// RVA: 0x46A4934 Offset: 0x46A4934 VA: 0x46A4934
		public static IEnumerator Slide(RectTransform rect, Vector2 startPos, Vector2 endPos, float duration, bool isLessThan, Vector2 triggerPoint, Action callback) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4A2C Offset: 0x46A4A2C VA: 0x46A4A2C
		public static void Move(RectTransform rect, Vector2 pos, Action callback) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4BE0 Offset: 0x46A4BE0 VA: 0x46A4BE0
		public static void Move(RectTransform rect, Vector2 pos) { throw new System.NotImplementedException(); }


		[Extension]
		// RVA: 0x46A4D70 Offset: 0x46A4D70 VA: 0x46A4D70
		public static IEnumerator Morph(RectTransform rect, float startScale, float endScale, float duration, CurveType curveType = 7) { throw new System.NotImplementedException(); }

		[Extension]
		// RVA: 0x46A4E34 Offset: 0x46A4E34 VA: 0x46A4E34
		public static IEnumerator MorphByAxis(RectTransform rect, int axis, float startScale, float endScale, float duration, CurveType curveType = 7) { throw new System.NotImplementedException(); }
	}

}
