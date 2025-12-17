using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000B19 RID: 2841
	public class AxieWithCardsView : MonoBehaviour
	{
		// Token: 0x0600699E RID: 27038 RVA: 0x000DB564 File Offset: 0x000D9764
		public void Setup(AxieData axieData)
		{
			this._axieView.Setup(axieData);
			CardInfos cardInfos = Locator<DataSystem>.Instance.Get<CardInfos>(null);
			List<Part> parts = axieData.GetParts();
			for (int i = 0; i < parts.Count; i++)
			{
				Part part = parts[i];
				CardInfo cardInfo = cardInfos.Get(part.abilityStageId);
				this._cardViews[i].SetCardInfo(cardInfo, new CardViewOptions
				{
					isMorphed = part.isMorphed
				});
			}
		}

		// Token: 0x04002A02 RID: 10754
		[SerializeField]
		private AxieCellView _axieView;

		// Token: 0x04002A03 RID: 10755
		[SerializeField]
		private List<CardView> _cardViews;
	}
}
