using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000075 RID: 117
public static class ScrollViewExtensions
{
	// Token: 0x06000266 RID: 614 RVA: 0x00009D34 File Offset: 0x00007F34
	public static Vector2 CalculateFocusedScrollPosition(this ScrollRect scrollView, Vector2 focusPoint)
	{
		Vector2 size = scrollView.content.rect.size;
		Vector2 size2 = ((RectTransform)scrollView.content.parent).rect.size;
		Vector2 scale = scrollView.content.localScale;
		size.Scale(scale);
		focusPoint.Scale(scale);
		Vector2 normalizedPosition = scrollView.normalizedPosition;
		if (scrollView.horizontal && size.x > size2.x)
		{
			normalizedPosition.x = Mathf.Clamp01((focusPoint.x - size2.x * 0.5f) / (size.x - size2.x));
		}
		if (scrollView.vertical && size.y > size2.y)
		{
			normalizedPosition.y = Mathf.Clamp01((focusPoint.y - size2.y * 0.5f) / (size.y - size2.y));
		}
		return normalizedPosition;
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00009E24 File Offset: 0x00008024
	public static Vector2 CalculateFocusedScrollPosition(this ScrollRect scrollView, RectTransform item)
	{
		Vector2 a = scrollView.content.InverseTransformPoint(item.transform.TransformPoint(item.rect.center));
		Vector2 size = scrollView.content.rect.size;
		size.Scale(scrollView.content.pivot);
		return scrollView.CalculateFocusedScrollPosition(a + size);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00009E93 File Offset: 0x00008093
	public static void FocusAtPoint(this ScrollRect scrollView, Vector2 focusPoint)
	{
		scrollView.normalizedPosition = scrollView.CalculateFocusedScrollPosition(focusPoint);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x00009EA2 File Offset: 0x000080A2
	public static void FocusOnItem(this ScrollRect scrollView, RectTransform item)
	{
		scrollView.normalizedPosition = scrollView.CalculateFocusedScrollPosition(item);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x00009EB1 File Offset: 0x000080B1
	private static IEnumerator LerpToScrollPositionCoroutine(this ScrollRect scrollView, Vector2 targetNormalizedPos, float speed)
	{
		Vector2 initialNormalizedPos = scrollView.normalizedPosition;
		for (float t = 0f; t < 1f; t += speed * Time.unscaledDeltaTime)
		{
			scrollView.normalizedPosition = Vector2.LerpUnclamped(initialNormalizedPos, targetNormalizedPos, 1f - (1f - t) * (1f - t));
			yield return null;
		}
		scrollView.normalizedPosition = targetNormalizedPos;
		yield break;
	}

	// Token: 0x0600026B RID: 619 RVA: 0x00009ECE File Offset: 0x000080CE
	public static IEnumerator FocusAtPointCoroutine(this ScrollRect scrollView, Vector2 focusPoint, float speed)
	{
		yield return scrollView.LerpToScrollPositionCoroutine(scrollView.CalculateFocusedScrollPosition(focusPoint), speed);
		yield break;
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00009EEB File Offset: 0x000080EB
	public static IEnumerator FocusOnItemCoroutine(this ScrollRect scrollView, RectTransform item, float speed)
	{
		yield return scrollView.LerpToScrollPositionCoroutine(scrollView.CalculateFocusedScrollPosition(item), speed);
		yield break;
	}
}
