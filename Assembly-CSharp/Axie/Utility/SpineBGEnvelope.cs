using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie.Utility
{
	// Token: 0x02001232 RID: 4658
	public class SpineBGEnvelope : UIBehaviour
	{
		// Token: 0x06008A35 RID: 35381 RVA: 0x00144144 File Offset: 0x00142344
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			Vector2 size = this.refRT.rect.size;
			float a = size.x / 1280f;
			float b = size.y / 720f;
			float d = Mathf.Max(a, b);
			this.spineRT.localScale = Vector3.one * this.defaultScale * d;
		}

		// Token: 0x0400415B RID: 16731
		public float defaultScale;

		// Token: 0x0400415C RID: 16732
		public RectTransform spineRT;

		// Token: 0x0400415D RID: 16733
		public RectTransform refRT;
	}
}
