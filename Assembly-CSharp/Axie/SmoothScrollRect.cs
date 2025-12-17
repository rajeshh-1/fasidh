using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001202 RID: 4610
	public class SmoothScrollRect : ScrollRect
	{
		// Token: 0x0600891E RID: 35102 RVA: 0x0013FE2C File Offset: 0x0013E02C
		public override void OnScroll(PointerEventData data)
		{
			if (!this.IsActive())
			{
				return;
			}
			if (this.smoothTime > 0f)
			{
				Vector2 normalizedPosition = base.normalizedPosition;
				this.DOKill(true);
				base.OnScroll(data);
				Vector2 normalizedPosition2 = base.normalizedPosition;
				base.normalizedPosition = normalizedPosition;
				normalizedPosition2.x = Mathf.Clamp(normalizedPosition2.x, -0.02f, 1.02f);
				normalizedPosition2.y = Mathf.Clamp(normalizedPosition2.y, -0.02f, 1.02f);
				if (this.InRange(normalizedPosition.x, -0.02f, 1.02f) && this.InRange(normalizedPosition.y, -0.02f, 1.02f))
				{
					if (this.InRange(normalizedPosition.x, 0f, 1f) && this.InRange(normalizedPosition.y, -0.02f, 1.02f))
					{
						this.DONormalizedPos(normalizedPosition2, this.smoothTime, false);
						return;
					}
					this.DONormalizedPos(normalizedPosition2, this.smoothTime / 2f, false);
					return;
				}
			}
			else
			{
				base.OnScroll(data);
			}
		}

		// Token: 0x0600891F RID: 35103 RVA: 0x0013FF3B File Offset: 0x0013E13B
		private bool InRange(float val, float min, float max)
		{
			return val >= min && val <= max;
		}

		// Token: 0x040040FC RID: 16636
		[Range(0f, 0.5f)]
		[SerializeField]
		private float smoothTime = 0.3f;
	}
}
