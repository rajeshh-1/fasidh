using System;
using DG.Tweening;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011E1 RID: 4577
	public class HoverZoomSprite : MonoBehaviour
	{
		// Token: 0x06008808 RID: 34824 RVA: 0x0013C8DA File Offset: 0x0013AADA
		public void OnMouseEnter()
		{
			base.transform.DOKill(true);
			base.transform.DOBlendableScaleBy(this.scale * Vector3.one, this.duration);
		}

		// Token: 0x06008809 RID: 34825 RVA: 0x0013C90B File Offset: 0x0013AB0B
		public void OnMouseExit()
		{
			base.transform.DOKill(true);
			base.transform.DOBlendableScaleBy(-this.scale * Vector3.one, this.duration);
		}

		// Token: 0x0600880A RID: 34826 RVA: 0x0013C93D File Offset: 0x0013AB3D
		private void OnMouseUp()
		{
			base.transform.DOKill(true);
			base.transform.DOPunchScale(this.scale * 1.5f * Vector3.one, 0.5f, 2, 1f);
		}

		// Token: 0x0400406D RID: 16493
		public float duration = 0.25f;

		// Token: 0x0400406E RID: 16494
		public float scale = 0.002f;
	}
}
