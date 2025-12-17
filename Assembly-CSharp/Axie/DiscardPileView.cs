using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000793 RID: 1939
	public class DiscardPileView : MonoBehaviour
	{
		// Token: 0x06005A8C RID: 23180 RVA: 0x000A47BA File Offset: 0x000A29BA
		[Button]
		private void Awake()
		{
			this.index = 0;
			this.root.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
		}

		// Token: 0x06005A8D RID: 23181 RVA: 0x000A47E7 File Offset: 0x000A29E7
		[Button]
		public void SetTotalCard(int total, bool delay = false)
		{
			this.currentTotal = total;
			if (!delay)
			{
				this.text.SetPunchableText(total);
				this.UpdateTotalCards(total);
			}
		}

		// Token: 0x06005A8E RID: 23182 RVA: 0x000A4808 File Offset: 0x000A2A08
		[Button]
		public void MoveOneCard()
		{
			if (this == null || base.gameObject == null)
			{
				return;
			}
			this.children[this.index].DOKill(true);
			this.children[this.index].color = DiscardPileView.transparent;
			this.children[this.index].DOFade(1f, 0.2f);
			this.children[this.index].rectTransform.anchoredPosition = new Vector2(0f, 150f);
			this.children[this.index].rectTransform.DOAnchorPosY(90f, 0.25f, false);
			this.index++;
			this.index %= this.children.Count;
			this.root.DOKill(true);
			this.root.DOBlendableLocalRotateBy(new Vector3(0f, 0f, 30f), 0.25f, RotateMode.Fast).OnComplete(delegate
			{
				this.text.SetPunchableText(this.currentTotal);
				this.UpdateTotalCards(this.currentTotal);
			});
		}

		// Token: 0x06005A8F RID: 23183 RVA: 0x000A493C File Offset: 0x000A2B3C
		[Button]
		private void UpdateTotalCards(int total)
		{
			int num = Math.Min(this.children.Count - 3, total);
			for (int i = 1; i <= this.children.Count; i++)
			{
				int num2 = this.index - i;
				if (num2 < 0)
				{
					num2 = this.children.Count + num2;
				}
				this.children[num2].color = ((i <= num) ? DiscardPileView.white : DiscardPileView.transparent);
				this.children[num2].rectTransform.anchoredPosition = new Vector2(0f, 90f);
			}
		}

		// Token: 0x04001B1D RID: 6941
		private static readonly Color white = new Color(1f, 1f, 1f, 1f);

		// Token: 0x04001B1E RID: 6942
		private static readonly Color transparent = new Color(1f, 1f, 1f, 0f);

		// Token: 0x04001B1F RID: 6943
		public TextMeshProUGUI text;

		// Token: 0x04001B20 RID: 6944
		public RectTransform root;

		// Token: 0x04001B21 RID: 6945
		public List<Image> children = new List<Image>();

		// Token: 0x04001B22 RID: 6946
		[ReadOnly]
		public int currentTotal;

		// Token: 0x04001B23 RID: 6947
		[ReadOnly]
		public int index;
	}
}
