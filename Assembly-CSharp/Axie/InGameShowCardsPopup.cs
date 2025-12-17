using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000852 RID: 2130
	public class InGameShowCardsPopup : BaseUIView
	{
		// Token: 0x06005D83 RID: 23939 RVA: 0x000B163C File Offset: 0x000AF83C
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (initData as InGameShowCardsPopup.ViewData);
			if (this.viewData == null)
			{
				this.Hide();
				return;
			}
			this.title.text = this.viewData.title;
			this.FillCards(this.viewData.cardInfos);
		}

		// Token: 0x06005D84 RID: 23940 RVA: 0x000B168B File Offset: 0x000AF88B
		protected override void OnShown()
		{
			if (this.viewData.timeout > 0)
			{
				base.StartCoroutine(this.UpdateTimer());
			}
		}

		// Token: 0x06005D85 RID: 23941 RVA: 0x000B16A8 File Offset: 0x000AF8A8
		private IEnumerator UpdateTimer()
		{
			WaitForSeconds wait = new WaitForSeconds(1f);
			int num;
			for (int remain = this.viewData.timeout; remain > 0; remain = num - 1)
			{
				this.title.SafeText(this.viewData.title + string.Format(" ({0}s)", remain));
				yield return wait;
				num = remain;
			}
			this.Hide();
			yield break;
		}

		// Token: 0x06005D86 RID: 23942 RVA: 0x000B16B8 File Offset: 0x000AF8B8
		private void FillCards(List<BattleCardInfo> cardInfos)
		{
			GridLayoutGroup component = this.parentCards.GetComponent<GridLayoutGroup>();
			for (int i = 0; i < cardInfos.Count; i++)
			{
				BattleCardInfo battleCardInfo = cardInfos[i];
				if (this.poolCards.Count <= i)
				{
					CommonCard item = CardFactory.NewNormalCard(battleCardInfo, this.parentCards);
					this.poolCards.Add(item);
				}
				else
				{
					this.poolCards[i].Reset();
					this.poolCards[i].SetBattleCardInfo(battleCardInfo);
				}
				this.poolCards[i].ResizeByHeight(component.cellSize.y);
			}
			for (int j = 0; j < this.poolCards.Count; j++)
			{
				this.poolCards[j].gameObject.SetActive(j < cardInfos.Count);
			}
		}

		// Token: 0x06005D87 RID: 23943 RVA: 0x000B178D File Offset: 0x000AF98D
		protected override void OnHided()
		{
			base.OnHided();
			Action onHide = this.viewData.onHide;
			if (onHide == null)
			{
				return;
			}
			onHide();
		}

		// Token: 0x06005D88 RID: 23944 RVA: 0x000107B1 File Offset: 0x0000E9B1
		public void ClickClose()
		{
			this.Hide();
		}

		// Token: 0x04001E83 RID: 7811
		public TextMeshProUGUI title;

		// Token: 0x04001E84 RID: 7812
		public Transform parentCards;

		// Token: 0x04001E85 RID: 7813
		private readonly List<CommonCard> poolCards = new List<CommonCard>();

		// Token: 0x04001E86 RID: 7814
		private InGameShowCardsPopup.ViewData viewData;

		// Token: 0x02000853 RID: 2131
		public class ViewData
		{
			// Token: 0x04001E87 RID: 7815
			public List<BattleCardInfo> cardInfos = new List<BattleCardInfo>();

			// Token: 0x04001E88 RID: 7816
			public Action onHide;

			// Token: 0x04001E89 RID: 7817
			public int timeout;

			// Token: 0x04001E8A RID: 7818
			public string title;
		}
	}
}
