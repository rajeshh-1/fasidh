using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000905 RID: 2309
	[RequireComponent(typeof(CanvasGroup))]
	public class OpacityUIEffect : MonoBehaviour
	{
		// Token: 0x06006122 RID: 24866 RVA: 0x000BD30E File Offset: 0x000BB50E
		private void Awake()
		{
			this.uiCanvasGroup = base.gameObject.GetComponent<CanvasGroup>();
		}

		// Token: 0x06006123 RID: 24867 RVA: 0x000BD324 File Offset: 0x000BB524
		private void Update()
		{
			if (this.uiCanvasGroup.alpha != this.targetOpacity)
			{
				this.uiCanvasGroup.alpha = Mathf.Lerp(this.uiCanvasGroup.alpha, this.targetOpacity, Time.deltaTime * this.speed);
			}
		}

		// Token: 0x06006124 RID: 24868 RVA: 0x000BD374 File Offset: 0x000BB574
		public void SetVisibility(bool b, float duration = 0f)
		{
			if (b)
			{
				this.targetOpacity = 1f;
				this.uiCanvasGroup.blocksRaycasts = true;
			}
			else
			{
				this.targetOpacity = 0f;
				this.uiCanvasGroup.blocksRaycasts = false;
			}
			if (duration > 0f)
			{
				this.speed = 1f / duration;
				return;
			}
			this.uiCanvasGroup.alpha = this.targetOpacity;
			this.speed = 0.1f;
		}

		// Token: 0x040021FA RID: 8698
		private float speed = 1f;

		// Token: 0x040021FB RID: 8699
		private float targetOpacity = 1f;

		// Token: 0x040021FC RID: 8700
		private CanvasGroup uiCanvasGroup;
	}
}
