using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using Origin.State;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000724 RID: 1828
	public class HandController : MonoBehaviour
	{
		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x0600580A RID: 22538 RVA: 0x00099DA9 File Offset: 0x00097FA9
		private static float newCardDuration
		{
			get
			{
				return HttpConstants.Current.battleSpeed.newCardDuration;
			}
		}

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x0600580B RID: 22539 RVA: 0x00099DBA File Offset: 0x00097FBA
		private bool quickSelectKeys
		{
			get
			{
				return UserSettings.QuickSelectKeys && BattleData.instance.liveMode == LiveMode.Live;
			}
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x0600580C RID: 22540 RVA: 0x00099DD2 File Offset: 0x00097FD2
		public bool visible
		{
			get
			{
				return this.rectTransform.anchoredPosition.y > -1f;
			}
		}

		// Token: 0x0600580D RID: 22541 RVA: 0x00099DEC File Offset: 0x00097FEC
		private void Awake()
		{
			if (this.rectTransform == null)
			{
				this.rectTransform = base.GetComponent<RectTransform>();
			}
			this.RegisterCardBattleListener(CardBattleEventID.FocusingCard, delegate(object param)
			{
				this.OnFocusingCard((TransitionCardParam)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnHoverEndturn, delegate(object _)
			{
				this.OnHoverEndturn();
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnSettingChanged, delegate(object _)
			{
				this.SortCards();
			});
			this.RegisterCardBattleListener(CardBattleEventID.ChangeCardVisualState, delegate(object param)
			{
				this.ChangeCardVisualState((CardState)param);
			});
		}

		// Token: 0x0600580E RID: 22542 RVA: 0x00099E64 File Offset: 0x00098064
		private void Update()
		{
			this.cardPadding = this.originPadding - (float)(this.cards.Count - 5) * HttpConstants.Current.battle.handPaddingStep;
			if (this.steerTime > 0f)
			{
				this.steerTime -= Time.unscaledDeltaTime;
				if (this.steerTime < 0f)
				{
					this.steerTime = 0f;
				}
				this.SteerCards();
			}
		}

		// Token: 0x0600580F RID: 22543 RVA: 0x00099ED9 File Offset: 0x000980D9
		private void OnValidate()
		{
			if (this.rectTransform == null)
			{
				this.rectTransform = base.GetComponent<RectTransform>();
			}
		}

		// Token: 0x06005810 RID: 22544 RVA: 0x00099EF8 File Offset: 0x000980F8
		[Button]
		public void SetLayout(bool fullSize, bool leftSize)
		{
			RectTransform component = base.GetComponent<RectTransform>();
			if (fullSize)
			{
				this.originPadding = -30f;
				component.sizeDelta = Vector2.zero;
				component.anchorMin = Vector2.zero;
				component.anchorMax = Vector2.one;
				component.pivot = 0.5f * Vector2.one;
				component.anchoredPosition = Vector2.zero;
			}
			else
			{
				this.originPadding = -60f;
				float num = (float)(leftSize ? 0 : 1);
				component.sizeDelta = Vector2.zero;
				component.anchorMin = new Vector2(0.45f * num, 0f);
				component.anchorMax = new Vector2(1f - 0.45f * (1f - num), 1f);
				component.pivot = 0.5f * Vector2.one;
				component.anchoredPosition = Vector2.zero;
			}
			this.MarkRelayout(0f);
		}

		// Token: 0x06005811 RID: 22545 RVA: 0x00099FE4 File Offset: 0x000981E4
		private void ChangeCardVisualState(CardState cardState)
		{
			CommonCard commonCard = this.cards.FirstOrDefault((CommonCard x) => x.uniqueId == (cardState.uniqueId.ToString() ?? ""));
			if (commonCard == null)
			{
				commonCard = this.movingCards.FirstOrDefault((CommonCard x) => x.uniqueId == (cardState.uniqueId.ToString() ?? ""));
			}
			if (commonCard != null)
			{
				commonCard.SetVisualState(cardState.visualState(), cardState.vfxAttributes());
			}
		}

		// Token: 0x06005812 RID: 22546 RVA: 0x0009A05C File Offset: 0x0009825C
		private void OnFocusingCard(TransitionCardParam param)
		{
			if (param.GetCode() == TransitionCardParam.TransitionType.Moving)
			{
				SmoothMovingCardParam move = param as SmoothMovingCardParam;
				this.focusingCard = this.cards.FirstOrDefault((CommonCard x) => x.uniqueId == move.cardInfo.uniqueId);
			}
			else
			{
				this.focusingCard = null;
			}
			this.steerTime = this.spreadMoveTime;
		}

		// Token: 0x06005813 RID: 22547 RVA: 0x0009A0B8 File Offset: 0x000982B8
		private void OnHoverEndturn()
		{
			foreach (CommonCard commonCard in this.cards)
			{
				if (commonCard.visualState == CardVisualState.Playable)
				{
					commonCard.Emphasize();
				}
			}
		}

		// Token: 0x06005814 RID: 22548 RVA: 0x0009A114 File Offset: 0x00098314
		public void RemoveCard(CommonCard card)
		{
			this.cards.Remove(card);
		}

		// Token: 0x06005815 RID: 22549 RVA: 0x0009A124 File Offset: 0x00098324
		public void RemoveCard(string cardUniqueId)
		{
			CommonCard commonCard = this.cards.FirstOrDefault((CommonCard x) => x.uniqueId == cardUniqueId);
			if (commonCard != null)
			{
				this.RemoveCard(commonCard);
			}
		}

		// Token: 0x06005816 RID: 22550 RVA: 0x0009A168 File Offset: 0x00098368
		public void RemoveCardAndRestock(string cardUniqueId)
		{
			CommonCard commonCard = this.cards.FirstOrDefault((CommonCard x) => x.uniqueId == cardUniqueId);
			if (commonCard != null)
			{
				this.RemoveCard(commonCard);
				CardFactory.RestockObject(commonCard);
			}
			this.MarkRelayout(0f);
		}

		// Token: 0x06005817 RID: 22551 RVA: 0x0009A1BB File Offset: 0x000983BB
		public void NewRound(List<string> idFighters)
		{
			this.fighterIds = idFighters.Distinct<string>().ToList<string>();
		}

		// Token: 0x06005818 RID: 22552 RVA: 0x0009A1D0 File Offset: 0x000983D0
		public void AddNewCard(BattleCardInfo cardInfo, CommonCard reUseCard, Transform fromTransform, PileType fromPile, System.Action onComplete)
		{
			HandController.<AddNewCard>d__38 <AddNewCard>d__;
			<AddNewCard>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<AddNewCard>d__.<>4__this = this;
			<AddNewCard>d__.cardInfo = cardInfo;
			<AddNewCard>d__.reUseCard = reUseCard;
			<AddNewCard>d__.fromTransform = fromTransform;
			<AddNewCard>d__.fromPile = fromPile;
			<AddNewCard>d__.onComplete = onComplete;
			<AddNewCard>d__.<>1__state = -1;
			<AddNewCard>d__.<>t__builder.Start<HandController.<AddNewCard>d__38>(ref <AddNewCard>d__);
		}

		// Token: 0x06005819 RID: 22553 RVA: 0x0009A234 File Offset: 0x00098434
		private Task<CommonCard> AddNewCardAsync(BattleCardInfo cardInfo, CommonCard reUseCard, Transform fromTransform, PileType fromPile)
		{
			HandController.<AddNewCardAsync>d__39 <AddNewCardAsync>d__;
			<AddNewCardAsync>d__.<>t__builder = AsyncTaskMethodBuilder<CommonCard>.Create();
			<AddNewCardAsync>d__.<>4__this = this;
			<AddNewCardAsync>d__.cardInfo = cardInfo;
			<AddNewCardAsync>d__.reUseCard = reUseCard;
			<AddNewCardAsync>d__.fromTransform = fromTransform;
			<AddNewCardAsync>d__.fromPile = fromPile;
			<AddNewCardAsync>d__.<>1__state = -1;
			<AddNewCardAsync>d__.<>t__builder.Start<HandController.<AddNewCardAsync>d__39>(ref <AddNewCardAsync>d__);
			return <AddNewCardAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600581A RID: 22554 RVA: 0x0009A298 File Offset: 0x00098498
		private void SortCards()
		{
			this.cards.Sort(delegate(CommonCard x, CommonCard y)
			{
				int num = this.fighterIds.IndexOf(x.battleCardInfo.fighterId);
				int value = this.fighterIds.IndexOf(y.battleCardInfo.fighterId);
				return num.CompareTo(value);
			});
			for (int i = 0; i < this.cards.Count; i++)
			{
				this.cards[i].transform.SetSiblingIndex(i);
				this.cards[i].SetIndexNumber(this.quickSelectKeys ? (i + 1).ToString() : null);
			}
		}

		// Token: 0x0600581B RID: 22555 RVA: 0x0009A310 File Offset: 0x00098510
		[Button]
		public void MarkRelayout(float delay = 0f)
		{
			this.steerTime = this.maxSteerTime + delay;
		}

		// Token: 0x0600581C RID: 22556 RVA: 0x0009A320 File Offset: 0x00098520
		private Vector2 GetCardTargetPosition(CommonCard commonCard)
		{
			float num = -0.5f * this.TotalWidth() + 75f;
			for (int i = 0; i < this.cards.Count; i++)
			{
				if (this.cards[i] == commonCard)
				{
					Vector2 anchoredPosition = this.cards[i].rectTransform.anchoredPosition;
					this.cards[i].rectTransform.anchoredPosition = new Vector2(num, 0f);
					Vector3 position = this.cards[i].transform.position;
					this.cards[i].rectTransform.anchoredPosition = anchoredPosition;
					return position;
				}
				num += 150f + this.cardPadding;
			}
			return Vector2.zero;
		}

		// Token: 0x0600581D RID: 22557 RVA: 0x0009A3EF File Offset: 0x000985EF
		public void SetEnergy(int newValue)
		{
			this.energy = newValue;
		}

		// Token: 0x0600581E RID: 22558 RVA: 0x0009A3F8 File Offset: 0x000985F8
		private float TotalWidth()
		{
			if (this.cards.Count == 0)
			{
				return 0f;
			}
			return 150f * (float)this.cards.Count + (float)(this.cards.Count - 1) * this.cardPadding;
		}

		// Token: 0x0600581F RID: 22559 RVA: 0x0009A438 File Offset: 0x00098638
		private void SteerCards()
		{
			float num;
			if (this.cards.Count % 2 == 0)
			{
				num = 2f * (float)(this.cards.Count / 2) - 1f;
			}
			else
			{
				num = 2f * (float)(this.cards.Count - 1) / 2f;
			}
			foreach (CommonCard commonCard in this.cards)
			{
				float time = Mathf.Min(this.steerTime, this.maxSteerTime);
				float delay = Mathf.Max(0f, this.steerTime - this.maxSteerTime);
				commonCard.DORotate(new Vector3(0f, 0f, num), time, false).SetDelay(delay);
				num -= 2f;
			}
			float num2 = -0.5f * this.TotalWidth() + 75f;
			for (int i = 0; i < this.cards.Count; i++)
			{
				CommonCard commonCard2 = this.cards[i];
				RectTransform rectTransform = commonCard2.rectTransform;
				Vector2 b = new Vector2(num2, -200f * Mathf.Abs(rectTransform.transform.localRotation.z));
				float x = 0f;
				if (this.focusingCard != null)
				{
					int num3 = this.cards.IndexOf(this.focusingCard);
					int num4 = this.cards.IndexOf(commonCard2);
					if (num3 != num4 && (float)Math.Abs(num4 - num3) <= this.maxSpreadMove)
					{
						x = 150f * this.deltaSpreadMove * (this.maxSpreadMove / (float)(num4 - num3));
					}
				}
				if (!this.movingCards.Contains(commonCard2))
				{
					RectTransform rootTransform = commonCard2.rootTransform;
					rootTransform.anchoredPosition = Vector2.Lerp(rootTransform.anchoredPosition, new Vector2(x, 0f), 1f - this.steerTime / this.maxSteerTime);
					rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, b, 1f - this.steerTime / this.maxSteerTime);
				}
				num2 += 150f + this.cardPadding;
			}
		}

		// Token: 0x06005820 RID: 22560 RVA: 0x0009A674 File Offset: 0x00098874
		public CommonCard FindCardByUniqueId(object cardUniqueId)
		{
			string str = cardUniqueId.ToString();
			return this.cards.FirstOrDefault((CommonCard x) => x.uniqueId == str);
		}

		// Token: 0x06005821 RID: 22561 RVA: 0x0009A6AC File Offset: 0x000988AC
		public CommonCard FindMovingCardByUniqueId(object cardUniqueId)
		{
			string str = cardUniqueId.ToString();
			return this.movingCards.FirstOrDefault((CommonCard x) => x.uniqueId == str);
		}

		// Token: 0x06005822 RID: 22562 RVA: 0x0009A6E2 File Offset: 0x000988E2
		public bool HasMovingCardByUniqueId(object cardUniqueId)
		{
			return this.FindMovingCardByUniqueId(cardUniqueId) != null;
		}

		// Token: 0x06005823 RID: 22563 RVA: 0x0009A6F4 File Offset: 0x000988F4
		public void SetVisible(bool theVisible, float delay = 0.8f)
		{
			Tweener tweener = this.visibleTweener;
			if (tweener != null)
			{
				tweener.Kill(true);
			}
			Vector2 endValue = new Vector2(this.rectTransform.anchoredPosition.x, (float)(theVisible ? 0 : -400));
			this.visibleTweener = this.rectTransform.DOAnchorPos(endValue, 0.3f, false).SetDelay(delay);
		}

		// Token: 0x06005824 RID: 22564 RVA: 0x0009A754 File Offset: 0x00098954
		public bool HasCard(CommonCard card)
		{
			return this.cards.Contains(card) || this.movingCards.Contains(card);
		}

		// Token: 0x040019B7 RID: 6583
		public const float CARD_WIDTH = 150f;

		// Token: 0x040019B8 RID: 6584
		public const float CARD_PADDING = -30f;

		// Token: 0x040019B9 RID: 6585
		public const float DELTA_ROTATION = 2f;

		// Token: 0x040019BA RID: 6586
		[SerializeField]
		private RectTransform rectTransform;

		// Token: 0x040019BB RID: 6587
		[SerializeField]
		private RectTransform cardHolder;

		// Token: 0x040019BC RID: 6588
		[SerializeField]
		private Image blurCardBack;

		// Token: 0x040019BD RID: 6589
		[Header("Spread moving")]
		public float spreadMoveTime = 1f;

		// Token: 0x040019BE RID: 6590
		public float maxSpreadMove = 5f;

		// Token: 0x040019BF RID: 6591
		public float deltaSpreadMove = 0.04f;

		// Token: 0x040019C0 RID: 6592
		[ReadOnly]
		public CommonCard focusingCard;

		// Token: 0x040019C1 RID: 6593
		[Header("Steer time")]
		public float steerTime;

		// Token: 0x040019C2 RID: 6594
		public float maxSteerTime = 1f;

		// Token: 0x040019C3 RID: 6595
		[Header("Paddings")]
		public float cardPadding = -30f;

		// Token: 0x040019C4 RID: 6596
		public float originPadding = -30f;

		// Token: 0x040019C5 RID: 6597
		[Header("Others")]
		public int energy;

		// Token: 0x040019C6 RID: 6598
		public List<CommonCard> cards = new List<CommonCard>();

		// Token: 0x040019C7 RID: 6599
		public List<CommonCard> movingCards = new List<CommonCard>();

		// Token: 0x040019C8 RID: 6600
		public List<string> fighterIds = new List<string>();

		// Token: 0x040019C9 RID: 6601
		[Header("New card animation")]
		private float lastTimeAddCard;

		// Token: 0x040019CA RID: 6602
		public Action<HandController, PileType> OnAnimationDrawOneCard;

		// Token: 0x040019CB RID: 6603
		private Tweener visibleTweener;
	}
}
