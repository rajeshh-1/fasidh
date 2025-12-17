using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011E0 RID: 4576
	public class HoverZoom : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x060087FD RID: 34813 RVA: 0x0013C76A File Offset: 0x0013A96A
		private void OnEnable()
		{
			this.Initialize(false);
		}

		// Token: 0x060087FE RID: 34814 RVA: 0x0013C773 File Offset: 0x0013A973
		private void OnDisable()
		{
			base.transform.DOKill(true);
			base.transform.localScale = this.originScale;
		}

		// Token: 0x060087FF RID: 34815 RVA: 0x0013C794 File Offset: 0x0013A994
		public void Initialize(bool always = false)
		{
			if (!this.initialized || always)
			{
				this.originScale = base.transform.localScale;
				this.extraScale = this.scale * this.Normalize(this.originScale);
				this.initialized = true;
			}
		}

		// Token: 0x06008800 RID: 34816 RVA: 0x0013C7E3 File Offset: 0x0013A9E3
		public void OnPointerDown(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform)
			{
				this.ZoomRevert();
			}
		}

		// Token: 0x06008801 RID: 34817 RVA: 0x0013C7F3 File Offset: 0x0013A9F3
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.Zoom();
		}

		// Token: 0x06008802 RID: 34818 RVA: 0x0013C7FC File Offset: 0x0013A9FC
		public void OnPointerExit(PointerEventData eventData)
		{
			this.ZoomRevert();
		}

		// Token: 0x06008803 RID: 34819 RVA: 0x0013C805 File Offset: 0x0013AA05
		public void OnPointerUp(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform)
			{
				this.Zoom();
			}
		}

		// Token: 0x06008804 RID: 34820 RVA: 0x0013C815 File Offset: 0x0013AA15
		private Tween Zoom()
		{
			base.transform.DOKill(true);
			base.transform.localScale = this.originScale;
			return base.transform.DOBlendableScaleBy(this.extraScale, this.duration).SetEase(Ease.OutCubic);
		}

		// Token: 0x06008805 RID: 34821 RVA: 0x0013C854 File Offset: 0x0013AA54
		private Tween ZoomRevert()
		{
			base.transform.DOKill(true);
			base.transform.localScale = this.originScale + this.extraScale;
			return base.transform.DOBlendableScaleBy(-this.extraScale, this.duration);
		}

		// Token: 0x06008806 RID: 34822 RVA: 0x000B6F97 File Offset: 0x000B5197
		private Vector3 Normalize(Vector3 vector3)
		{
			return new Vector3(Mathf.Abs(vector3.x) / vector3.x, Mathf.Abs(vector3.y) / vector3.y, Mathf.Abs(vector3.z) / vector3.z);
		}

		// Token: 0x04004068 RID: 16488
		public float duration = 0.25f;

		// Token: 0x04004069 RID: 16489
		public float scale = 0.05f;

		// Token: 0x0400406A RID: 16490
		private bool initialized;

		// Token: 0x0400406B RID: 16491
		private Vector3 originScale = Vector3.one;

		// Token: 0x0400406C RID: 16492
		private Vector3 extraScale = Vector3.one;
	}
}
