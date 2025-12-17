using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x020010A3 RID: 4259
	public class TooltipItemView : MonoBehaviour
	{
		// Token: 0x060082DC RID: 33500 RVA: 0x0012C4D4 File Offset: 0x0012A6D4
		public void Setup(TextAnchor anchor, string tip)
		{
			this.text.text = tip;
			Vector2 sizeDelta = new Vector2(this.background.sizeDelta.x, this.text.preferredHeight + this.padding * 2f);
			this.background.sizeDelta = sizeDelta;
			Vector2 vector = AnchorVector.vectors[anchor] / 2f + Vector2.one / 2f;
			this.background.anchorMin = vector;
			this.background.anchorMax = vector;
			this.background.pivot = vector;
			this.background.anchoredPosition = Vector2.zero;
		}

		// Token: 0x04003C14 RID: 15380
		public TextMeshProUGUI text;

		// Token: 0x04003C15 RID: 15381
		public RectTransform background;

		// Token: 0x04003C16 RID: 15382
		public float padding = 6f;
	}
}
