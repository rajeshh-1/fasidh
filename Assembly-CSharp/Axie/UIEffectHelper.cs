using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200090B RID: 2315
	public class UIEffectHelper
	{
		// Token: 0x0600613E RID: 24894 RVA: 0x000BDAA0 File Offset: 0x000BBCA0
		public static void ColorRecursive(RectTransform rectTransform, Color toColor)
		{
			if (rectTransform.childCount > 0)
			{
				foreach (object obj in rectTransform)
				{
					RectTransform rectTransform2 = ((Transform)obj) as RectTransform;
					if (!(rectTransform2 == null))
					{
						MaskableGraphic component = rectTransform2.GetComponent<Image>();
						if (component != null)
						{
							component.color = toColor;
						}
						else
						{
							component = rectTransform2.GetComponent<RawImage>();
							if (component != null)
							{
								component.color = toColor;
							}
						}
						UIEffectHelper.ColorRecursive(rectTransform2, toColor);
					}
				}
			}
		}

		// Token: 0x0600613F RID: 24895 RVA: 0x000BDB3C File Offset: 0x000BBD3C
		public static void AlphaRecursive(RectTransform rectTransform, float val, int recursiveLevel = 0)
		{
			if (rectTransform.childCount > 0)
			{
				foreach (object obj in rectTransform)
				{
					RectTransform rectTransform2 = ((Transform)obj) as RectTransform;
					if (!(rectTransform2 == null))
					{
						MaskableGraphic component = rectTransform2.GetComponent<Image>();
						if (component != null)
						{
							Color color = component.color;
							color.a = val;
							component.color = color;
						}
						else
						{
							component = rectTransform2.GetComponent<RawImage>();
							if (component != null)
							{
								Color color2 = component.color;
								color2.a = val;
								component.color = color2;
							}
						}
						UIEffectHelper.AlphaRecursive(rectTransform2, val, recursiveLevel + 1);
					}
				}
			}
		}

		// Token: 0x06006140 RID: 24896 RVA: 0x000BDC00 File Offset: 0x000BBE00
		public static List<TransitionData> TransitionButtonFadeIn()
		{
			return new List<TransitionData>
			{
				TransitionData.NewScaleTransition(1f, 1.05f, 0.2f, true, 0f),
				TransitionData.NewAlphaTransition(0.6f, 0.8f, 0.2f, false, 0f),
				TransitionData.NewAlphaTransition(0.8f, 1f, 0.2f, false, 0.2f)
			};
		}

		// Token: 0x06006141 RID: 24897 RVA: 0x000BDC74 File Offset: 0x000BBE74
		public static List<TransitionData> TransitionButtonFadeOut()
		{
			return new List<TransitionData>
			{
				TransitionData.NewScaleTransition(1f, 1.5f, 0.2f, false, 0f),
				TransitionData.NewAlphaTransition(1f, 0f, 0.2f, false, 0f)
			};
		}

		// Token: 0x06006142 RID: 24898 RVA: 0x000BDCC8 File Offset: 0x000BBEC8
		public static List<TransitionData> TransitionPanelFadeIn(int dx = 0, int dy = 1)
		{
			return new List<TransitionData>
			{
				TransitionData.NewMoveTransition(new Vector3((float)dx, (float)dy, 0f) * 1000f, Vector3.zero, 0.25f, false, 0f),
				TransitionData.NewAlphaTransition(0f, 1f, 0.25f, false, 0f)
			};
		}

		// Token: 0x06006143 RID: 24899 RVA: 0x000BDD38 File Offset: 0x000BBF38
		public static List<TransitionData> TransitionPanelFadeOut(int dx = 0, int dy = 1)
		{
			return new List<TransitionData>
			{
				TransitionData.NewMoveTransition(Vector3.zero, new Vector3((float)dx, (float)dy, 0f) * 1000f, 0.25f, false, 0f),
				TransitionData.NewAlphaTransition(1f, 0f, 0.25f, false, 0f)
			};
		}

		// Token: 0x06006144 RID: 24900 RVA: 0x000BDDA8 File Offset: 0x000BBFA8
		public static List<TransitionData> TransitionPanelScaleIn()
		{
			return new List<TransitionData>
			{
				TransitionData.NewScaleTransition(0.9f, 1.1f, 0.05f, false, 0f),
				TransitionData.NewAlphaTransition(0f, 1f, 0.1f, false, 0f),
				TransitionData.NewScaleTransition(1.1f, 1f, 0.05f, false, 0.05f)
			};
		}

		// Token: 0x06006145 RID: 24901 RVA: 0x000BDE1C File Offset: 0x000BC01C
		public static List<TransitionData> TransitionPanelScaleOut()
		{
			return new List<TransitionData>
			{
				TransitionData.NewScaleTransition(1f, 0.9f, 0.1f, false, 0f),
				TransitionData.NewAlphaTransition(1f, 0f, 0.1f, false, 0f)
			};
		}

		// Token: 0x06006146 RID: 24902 RVA: 0x000BDE6E File Offset: 0x000BC06E
		public static List<TransitionData> TransitionPanelAlphaIn()
		{
			return new List<TransitionData>
			{
				TransitionData.NewAlphaTransition(0f, 1f, 0.2f, false, 0f)
			};
		}

		// Token: 0x06006147 RID: 24903 RVA: 0x000BDE95 File Offset: 0x000BC095
		public static List<TransitionData> TransitionPanelAlphaOut()
		{
			return new List<TransitionData>
			{
				TransitionData.NewAlphaTransition(1f, 0f, 0.2f, false, 0f)
			};
		}
	}
}
