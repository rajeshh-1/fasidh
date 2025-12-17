using System;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000813 RID: 2067
	public class FullArea : MonoBehaviour
	{
		// Token: 0x06005C5B RID: 23643 RVA: 0x000AD103 File Offset: 0x000AB303
		private void Awake()
		{
			this.rectTransform = base.GetComponent<RectTransform>();
			this.Refresh();
		}

		// Token: 0x06005C5C RID: 23644 RVA: 0x000AD117 File Offset: 0x000AB317
		private void Update()
		{
			this.Refresh();
		}

		// Token: 0x06005C5D RID: 23645 RVA: 0x000072EE File Offset: 0x000054EE
		private void Refresh()
		{
		}

		// Token: 0x06005C5E RID: 23646 RVA: 0x000AD120 File Offset: 0x000AB320
		private void ApplyFullArea(Rect r)
		{
			if (base.GetComponentInParent<UISafeArea>() == null)
			{
				return;
			}
			if (base.GetComponentInParent<SafeArea>() == null)
			{
				return;
			}
			this.lastSafeArea = r;
			Vector2 zero = Vector2.zero;
			Vector2 zero2 = Vector2.zero;
			zero.x = 0f;
			zero2.x = 1f;
			zero.y = -r.y / r.height;
			zero2.y = r.height + ((float)Screen.height - r.height - r.y);
			this.rectTransform.anchorMin = zero;
			this.rectTransform.anchorMax = zero2;
		}

		// Token: 0x04001D54 RID: 7508
		private Rect lastSafeArea = new Rect(0f, 0f, 0f, 0f);

		// Token: 0x04001D55 RID: 7509
		private RectTransform rectTransform;
	}
}
