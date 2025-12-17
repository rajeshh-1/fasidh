using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000794 RID: 1940
	public class DrawPileView : MonoBehaviour
	{
		// Token: 0x06005A93 RID: 23187 RVA: 0x000A4A44 File Offset: 0x000A2C44
		[Button]
		private void Awake()
		{
			this.index = 0;
			this.root.transform.localRotation = Quaternion.Euler(0f, 0f, -45f);
		}

		// Token: 0x06005A94 RID: 23188 RVA: 0x000A4A71 File Offset: 0x000A2C71
		[Button]
		public void SetTotalCard(int total)
		{
			this.totalCard = total;
			this.text.SetPunchableText(this.totalCard);
			this.UpdateTotalCards();
		}

		// Token: 0x06005A95 RID: 23189 RVA: 0x000A4A94 File Offset: 0x000A2C94
		[Button]
		public void MoveOneCard()
		{
			this.children[this.index].DOKill(true);
			this.children[this.index].color = DrawPileView.white;
			this.children[this.index].DOFade(0f, 0.2f).SetDelay(0.2f);
			this.children[this.index].rectTransform.DOAnchorPosY(140f, 0.4f, false);
			this.root.DOKill(true);
			this.root.DOBlendableLocalRotateBy(new Vector3(0f, 0f, -30f), 0.4f, RotateMode.Fast);
			this.index++;
			this.index %= this.children.Count;
		}

		// Token: 0x06005A96 RID: 23190 RVA: 0x000A4B80 File Offset: 0x000A2D80
		[Button]
		private void UpdateTotalCards()
		{
			for (int i = 0; i <= 6; i++)
			{
				int num = this.index + i;
				num %= this.children.Count;
				this.children[num].color = ((i + 1 <= this.totalCard) ? DrawPileView.white : DrawPileView.transparent);
				this.children[num].rectTransform.anchoredPosition = new Vector2(0f, 90f);
			}
		}

		// Token: 0x04001B24 RID: 6948
		private static readonly Color white = new Color(1f, 1f, 1f, 1f);

		// Token: 0x04001B25 RID: 6949
		private static readonly Color transparent = new Color(1f, 1f, 1f, 0f);

		// Token: 0x04001B26 RID: 6950
		public TextMeshProUGUI text;

		// Token: 0x04001B27 RID: 6951
		public RectTransform root;

		// Token: 0x04001B28 RID: 6952
		public List<Image> children = new List<Image>();

		// Token: 0x04001B29 RID: 6953
		[ReadOnly]
		public int totalCard;

		// Token: 0x04001B2A RID: 6954
		[ReadOnly]
		public int index;
	}
}
