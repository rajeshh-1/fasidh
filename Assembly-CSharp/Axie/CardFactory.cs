using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using DG.Tweening;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200081B RID: 2075
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class CardFactory : UnitySingleton<CardFactory>
	{
		// Token: 0x06005C7C RID: 23676 RVA: 0x000ADD3D File Offset: 0x000ABF3D
		protected override void InitManager()
		{
			base.InitManager();
			this.Init();
		}

		// Token: 0x06005C7D RID: 23677 RVA: 0x000ADD4C File Offset: 0x000ABF4C
		private void Init()
		{
			GameObject gameObject = Resources.Load<GameObject>("Prefabs/Components/CommonCard");
			this.sampleCard = gameObject.GetComponent<CommonCard>();
		}

		// Token: 0x06005C7E RID: 23678 RVA: 0x000ADD70 File Offset: 0x000ABF70
		private CommonCard NewBaseCard(Transform parent)
		{
			Queue<CommonCard> queue;
			if (!this.poolDict.TryGetValue(parent, out queue))
			{
				queue = (this.poolDict[parent] = new Queue<CommonCard>());
			}
			CommonCard commonCard;
			if (queue.Count > 0)
			{
				commonCard = queue.Dequeue();
				commonCard.gameObject.SetActive(true);
			}
			else
			{
				commonCard = UnityEngine.Object.Instantiate<CommonCard>(this.sampleCard, parent);
				this.totalCards.Add(commonCard);
			}
			commonCard.Reset();
			commonCard.rectTransform.pivot = new Vector2(0.5f, 0.5f);
			commonCard.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			commonCard.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			return commonCard;
		}

		// Token: 0x06005C7F RID: 23679 RVA: 0x000ADE2C File Offset: 0x000AC02C
		public static CommonCard NewNormalCard(BattleCardInfo cardInfo, Transform holder)
		{
			CommonCard commonCard = UnitySingleton<CardFactory>.instance.NewBaseCard(holder);
			commonCard.rectTransform.anchoredPosition = Vector2.zero;
			commonCard.rootTransform.anchoredPosition = Vector2.zero;
			commonCard.ResizeByHeight(250f);
			commonCard.SetBattleCardInfo(cardInfo);
			return commonCard;
		}

		// Token: 0x06005C80 RID: 23680 RVA: 0x000ADE6C File Offset: 0x000AC06C
		public static void RestockObject(CommonCard card)
		{
			if (card == null)
			{
				return;
			}
			if (!UnitySingleton<CardFactory>.instance.totalCards.Contains(card))
			{
				Log.Error("The RestockObject was not in this Factory", null);
				return;
			}
			Transform parent = card.transform.parent;
			Queue<CommonCard> queue;
			if (UnitySingleton<CardFactory>.instance.poolDict.TryGetValue(parent, out queue))
			{
				card.castable = true;
				card.clickable = false;
				card.OnClick = null;
				card.DOKill(true);
				card.rootTransform.DOKill(true);
				card.gameObject.SetActive(false);
				card.SetIndexNumber(null);
				card.SetRotate(0f);
				card.SetScale(1f);
				card.SetAlphaFloat(1f);
				card.SetSelected(false);
				card.ActiveBackglow(false, card.backglowColor);
				card.ActiveTrail(false);
				card.SetVisualState(CardVisualState.NotInHand, null);
				card.ShowAvatar(false).ShowPart(false);
				card.ShowCharmInfo(false);
				card.uniqueId = null;
				queue.Enqueue(card);
				return;
			}
			UnityEngine.Object.Destroy(card.gameObject);
			UnitySingleton<CardFactory>.instance.totalCards.Remove(card);
		}

		// Token: 0x06005C81 RID: 23681 RVA: 0x000ADF8C File Offset: 0x000AC18C
		public static IEnumerable<CommonCard> FindCards(string cardUniqueId)
		{
			return from x in UnitySingleton<CardFactory>.instance.totalCards
			where x.uniqueId == cardUniqueId
			select x;
		}

		// Token: 0x04001D80 RID: 7552
		private readonly Dictionary<Transform, Queue<CommonCard>> poolDict = new Dictionary<Transform, Queue<CommonCard>>();

		// Token: 0x04001D81 RID: 7553
		private readonly List<CommonCard> totalCards = new List<CommonCard>();

		// Token: 0x04001D82 RID: 7554
		private CommonCard sampleCard;
	}
}
