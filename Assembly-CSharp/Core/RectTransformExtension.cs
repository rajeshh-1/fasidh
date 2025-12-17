using System;
using UnityEngine;

namespace Core
{
	// Token: 0x020013A2 RID: 5026
	public static class RectTransformExtension
	{
		// Token: 0x060090F9 RID: 37113 RVA: 0x0015B618 File Offset: 0x00159818
		public static void SetAnchorPosX(this RectTransform rt, float x)
		{
			Vector2 anchoredPosition = rt.anchoredPosition;
			anchoredPosition.x = x;
			rt.anchoredPosition = anchoredPosition;
		}

		// Token: 0x060090FA RID: 37114 RVA: 0x0015B63C File Offset: 0x0015983C
		public static void SetAnchorPosY(this RectTransform rt, float y)
		{
			Vector2 anchoredPosition = rt.anchoredPosition;
			anchoredPosition.y = y;
			rt.anchoredPosition = anchoredPosition;
		}

		// Token: 0x060090FB RID: 37115 RVA: 0x0015B660 File Offset: 0x00159860
		public static void SetAnchorPos(this RectTransform rt, float x, float y)
		{
			Vector2 anchoredPosition = rt.anchoredPosition;
			anchoredPosition.y = y;
			anchoredPosition.x = x;
			rt.anchoredPosition = anchoredPosition;
		}

		// Token: 0x060090FC RID: 37116 RVA: 0x0015B68B File Offset: 0x0015988B
		public static void SetAnchorPosX(this RectTransform rt, float x, float pivot)
		{
			rt.SetAnchorPosX(x - (pivot - rt.pivot.y) * rt.sizeDelta.x);
		}

		// Token: 0x060090FD RID: 37117 RVA: 0x0015B6AE File Offset: 0x001598AE
		public static void SetAnchorPosY(this RectTransform rt, float y, float pivot)
		{
			rt.SetAnchorPosY(y - (pivot - rt.pivot.y) * rt.sizeDelta.y);
		}

		// Token: 0x060090FE RID: 37118 RVA: 0x0015B6D4 File Offset: 0x001598D4
		public static void SetWidth(this RectTransform rt, float w)
		{
			Vector2 sizeDelta = rt.sizeDelta;
			sizeDelta.x = w;
			rt.sizeDelta = sizeDelta;
		}

		// Token: 0x060090FF RID: 37119 RVA: 0x0015B6F8 File Offset: 0x001598F8
		public static void SetHeight(this RectTransform rt, float h)
		{
			Vector2 sizeDelta = rt.sizeDelta;
			sizeDelta.y = h;
			rt.sizeDelta = sizeDelta;
		}
	}
}
