using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000811 RID: 2065
	public class AdaptBackgroundScaler : MonoBehaviour
	{
		// Token: 0x06005C52 RID: 23634 RVA: 0x000ACF80 File Offset: 0x000AB180
		private void Start()
		{
			this.adaptCameraScaler = base.GetComponentInParent<AdaptCameraScaler>();
			if (this.adaptCameraScaler != null)
			{
				this.lastScale = this.ExpectScale(this.adaptCameraScaler.rectTransform.sizeDelta);
				base.transform.localScale = Vector3.one * this.lastScale;
				return;
			}
			base.enabled = false;
		}

		// Token: 0x06005C53 RID: 23635 RVA: 0x000ACFE8 File Offset: 0x000AB1E8
		private void Update()
		{
			float num = this.ExpectScale(this.adaptCameraScaler.rectTransform.sizeDelta);
			if (Mathf.Abs(this.lastScale - num) > 1E-45f)
			{
				this.lastScale = num;
				base.transform.localScale = Vector3.one * this.lastScale;
			}
		}

		// Token: 0x06005C54 RID: 23636 RVA: 0x000AD042 File Offset: 0x000AB242
		private float ExpectScale(Vector2 size)
		{
			return Mathf.Max(size.x / 1500f, size.y / 800f);
		}

		// Token: 0x04001D50 RID: 7504
		private AdaptCameraScaler adaptCameraScaler;

		// Token: 0x04001D51 RID: 7505
		private float lastScale = 1f;
	}
}
