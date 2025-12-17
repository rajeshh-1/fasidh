using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200121F RID: 4639
	public static class ScrollRectExtensions
	{
		// Token: 0x060089D6 RID: 35286 RVA: 0x00142D20 File Offset: 0x00140F20
		public static Vector2 GetSnapToPositionToBringChildIntoView(this ScrollRect instance, RectTransform child)
		{
			Canvas.ForceUpdateCanvases();
			Vector2 vector = instance.viewport.localPosition;
			Vector2 vector2 = child.localPosition;
			return new Vector2(0f - (vector.x + vector2.x), 0f - (vector.y + vector2.y));
		}

		// Token: 0x060089D7 RID: 35287 RVA: 0x00142D7C File Offset: 0x00140F7C
		public static void SmoothScrollHorizontal(this ScrollRect scrollRect, float normalizedPosition, float milisec = 0.3f)
		{
			DOTween.To(() => scrollRect.horizontalNormalizedPosition, delegate(float x)
			{
				scrollRect.horizontalNormalizedPosition = x;
			}, normalizedPosition, milisec).SetEase(Ease.InOutSine);
		}
	}
}
