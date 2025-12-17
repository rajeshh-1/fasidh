using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011E2 RID: 4578
	public class HoverZoomWithTarget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x0600880C RID: 34828 RVA: 0x0013C997 File Offset: 0x0013AB97
		private void OnEnable()
		{
			if (!this.initialized)
			{
				this.originScale = this.target.localScale;
				this.extraScale = this.scale * this.Normalize(this.originScale);
				this.initialized = true;
			}
		}

		// Token: 0x0600880D RID: 34829 RVA: 0x0013C9D6 File Offset: 0x0013ABD6
		private void OnDisable()
		{
			this.target.DOKill(true);
			this.target.localScale = this.originScale;
		}

		// Token: 0x0600880E RID: 34830 RVA: 0x0013C9F6 File Offset: 0x0013ABF6
		public void OnPointerDown(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform)
			{
				this.ZoomRevert();
			}
		}

		// Token: 0x0600880F RID: 34831 RVA: 0x0013CA06 File Offset: 0x0013AC06
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.Zoom();
		}

		// Token: 0x06008810 RID: 34832 RVA: 0x0013CA0F File Offset: 0x0013AC0F
		public void OnPointerExit(PointerEventData eventData)
		{
			this.ZoomRevert();
		}

		// Token: 0x06008811 RID: 34833 RVA: 0x0013CA18 File Offset: 0x0013AC18
		public void OnPointerUp(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform)
			{
				this.Zoom();
			}
		}

		// Token: 0x06008812 RID: 34834 RVA: 0x0013CA28 File Offset: 0x0013AC28
		private Tween Zoom()
		{
			this.target.DOKill(true);
			this.target.localScale = this.originScale;
			return this.target.DOBlendableScaleBy(this.extraScale, this.duration);
		}

		// Token: 0x06008813 RID: 34835 RVA: 0x0013CA60 File Offset: 0x0013AC60
		private Tween ZoomRevert()
		{
			this.target.DOKill(true);
			this.target.localScale = this.originScale + this.extraScale;
			return this.target.DOBlendableScaleBy(-this.extraScale, this.duration);
		}

		// Token: 0x06008814 RID: 34836 RVA: 0x000B6F97 File Offset: 0x000B5197
		private Vector3 Normalize(Vector3 vector3)
		{
			return new Vector3(Mathf.Abs(vector3.x) / vector3.x, Mathf.Abs(vector3.y) / vector3.y, Mathf.Abs(vector3.z) / vector3.z);
		}

		// Token: 0x0400406F RID: 16495
		public Transform target;

		// Token: 0x04004070 RID: 16496
		public float duration = 0.25f;

		// Token: 0x04004071 RID: 16497
		public float scale = 0.05f;

		// Token: 0x04004072 RID: 16498
		private bool initialized;

		// Token: 0x04004073 RID: 16499
		private Vector3 originScale = Vector3.one;

		// Token: 0x04004074 RID: 16500
		private Vector3 extraScale = Vector3.one;
	}
}
