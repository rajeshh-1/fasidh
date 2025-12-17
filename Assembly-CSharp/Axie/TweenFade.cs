using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000940 RID: 2368
	[RequireComponent(typeof(Graphic))]
	public class TweenFade : MonoBehaviour
	{
		// Token: 0x0600626E RID: 25198 RVA: 0x000C19EB File Offset: 0x000BFBEB
		private void Awake()
		{
			this.OnValidate();
		}

		// Token: 0x0600626F RID: 25199 RVA: 0x000C19F4 File Offset: 0x000BFBF4
		private void OnEnable()
		{
			this.graphic.color = new Color(this.graphic.color.r, this.graphic.color.g, this.graphic.color.b, this.from);
			this.tweener = this.graphic.DOFade(this.to, this.duration).SetLoops(this.loop, this.loopType).SetEase(this.ease);
		}

		// Token: 0x06006270 RID: 25200 RVA: 0x000C1A80 File Offset: 0x000BFC80
		private void OnDisable()
		{
			Tweener tweener = this.tweener;
			if (tweener == null)
			{
				return;
			}
			tweener.Kill(true);
		}

		// Token: 0x06006271 RID: 25201 RVA: 0x000C1A93 File Offset: 0x000BFC93
		private void OnValidate()
		{
			if (this.graphic == null)
			{
				this.graphic = base.GetComponentInChildren<Graphic>();
			}
		}

		// Token: 0x040022EA RID: 8938
		public Graphic graphic;

		// Token: 0x040022EB RID: 8939
		public float from;

		// Token: 0x040022EC RID: 8940
		public float to;

		// Token: 0x040022ED RID: 8941
		public float duration;

		// Token: 0x040022EE RID: 8942
		public int loop;

		// Token: 0x040022EF RID: 8943
		public LoopType loopType;

		// Token: 0x040022F0 RID: 8944
		public Ease ease;

		// Token: 0x040022F1 RID: 8945
		private Tweener tweener;
	}
}
