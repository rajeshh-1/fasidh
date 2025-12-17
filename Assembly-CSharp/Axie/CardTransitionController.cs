using System;
using DG.Tweening;
using Origin.State;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000721 RID: 1825
	public class CardTransitionController : MonoBehaviour
	{
		// Token: 0x060057F8 RID: 22520 RVA: 0x00099564 File Offset: 0x00097764
		private void Start()
		{
			this.rootCanvas = this.GetRootCanvas();
			this.RegisterCardBattleListener(CardBattleEventID.FocusingCard, delegate(object param)
			{
				this.FocusingCardEvent((TransitionCardParam)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.OnCardChangeHint, delegate(object param)
			{
				this.OnCardChangeHint((CardState)param);
			});
			this.RegisterCardBattleListener(CardBattleEventID.ChangeCardVisualState, delegate(object param)
			{
				this.ChangeCardVisualState((CardState)param);
			});
			this.focusCardTransition.Setup(UIHelper.New<CommonCard>("Components/CommonCard", this.content));
		}

		// Token: 0x060057F9 RID: 22521 RVA: 0x000995D4 File Offset: 0x000977D4
		private void ChangeCardVisualState(CardState cardState)
		{
			if (this.focusCardTransition.card != null && this.focusCardTransition.card.uniqueId == (cardState.uniqueId.ToString() ?? ""))
			{
				this.focusCardTransition.card.SetVisualState(cardState.visualState(), cardState.vfxAttributes());
			}
		}

		// Token: 0x060057FA RID: 22522 RVA: 0x00099640 File Offset: 0x00097840
		private void OnCardChangeHint(CardState cardState)
		{
			if (this.focusCardTransition.card != null && this.focusCardTransition.card.battleCardInfo != null)
			{
				BattleCardInfo battleCardInfo = this.focusCardTransition.card.battleCardInfo;
				if (battleCardInfo.uniqueId == (cardState.uniqueId.ToString() ?? "") && this.sourceCard != null && battleCardInfo.uniqueId == this.sourceCard.uniqueId)
				{
					this.focusCardTransition.card.SetVisualState(this.sourceCard.visualState, this.sourceCard.vfxAttributes);
				}
			}
		}

		// Token: 0x060057FB RID: 22523 RVA: 0x000996FC File Offset: 0x000978FC
		private void FocusingCardEvent(TransitionCardParam param)
		{
			SingleTransitioningCard singleTransitioningCard = this.focusCardTransition;
			if (singleTransitioningCard.card.gameObject.activeSelf && singleTransitioningCard.playingSequence != null)
			{
				singleTransitioningCard.playingSequence.Kill(false);
			}
			this.ProcessTransitionCard(param);
		}

		// Token: 0x060057FC RID: 22524 RVA: 0x00099740 File Offset: 0x00097940
		private void ProcessTransitionCard(TransitionCardParam param)
		{
			switch (param.GetCode())
			{
			case TransitionCardParam.TransitionType.Moving:
				this.ProcessSingleTransitioning((SmoothMovingCardParam)param);
				this.sourceCard = ((SmoothMovingCardParam)param).sourceCard;
				return;
			case TransitionCardParam.TransitionType.Dismiss:
				this.ProcessDismissCard();
				this.sourceCard = null;
				return;
			case TransitionCardParam.TransitionType.Hide:
				this.ProcessHideCard();
				this.sourceCard = null;
				return;
			case TransitionCardParam.TransitionType.TrackFinished:
				Debug.LogError("Just use TrackFinishedParam in main channel");
				this.sourceCard = null;
				return;
			default:
				return;
			}
		}

		// Token: 0x060057FD RID: 22525 RVA: 0x000997B8 File Offset: 0x000979B8
		private void ProcessSingleTransitioning(SmoothMovingCardParam param)
		{
			SingleTransitioningCard transitioning = this.focusCardTransition;
			UnityAction onBegin = param.onBegin;
			if (onBegin != null)
			{
				onBegin();
			}
			bool activeSelf = transitioning.card.gameObject.activeSelf;
			transitioning.param = param;
			transitioning.no++;
			transitioning.card.gameObject.SetActive(true);
			this.PostCardBattleEvent(CardBattleEventID.CursorChange, CursorType.hand);
			transitioning.canvasGroup.alpha = this.maxAlpha;
			RectTransform component = transitioning.card.GetComponent<RectTransform>();
			Sequence sequence = DOTween.Sequence();
			sequence.Append(transitioning.card.DOFade(1f, this.enterDuration));
			sequence.SetUpdate(UpdateType.Late, true);
			transitioning.card.ResizeByHeight(250f);
			transitioning.card.SetHoverCard(true);
			transitioning.card.SetBattleCardInfo(param.cardInfo);
			transitioning.card.SetVisualState(param.sourceCard.visualState, param.sourceCard.vfxAttributes);
			transitioning.card.SetVisible(true);
			if (param.isChangePosition)
			{
				if (!activeSelf)
				{
					component.position = param.initPosition;
				}
				sequence.Join(component.DOMove(param.targetPosition, this.enterDuration, false));
			}
			if (param.isChangeScale)
			{
				if (!activeSelf)
				{
					component.localScale = Vector3.one * param.initScale;
				}
				sequence.Join(component.DOScale(param.targetScale, this.enterDuration));
			}
			if (param.isChangeAngle)
			{
				if (!activeSelf)
				{
					transitioning.card.SetRotate(param.initAngle);
				}
				sequence.Join(transitioning.card.DORotate(Vector3.zero, this.enterDuration, true));
			}
			sequence.OnComplete(delegate
			{
				TooltipView instance = TooltipView.getInstance();
				if (instance != null)
				{
					instance.HideTooltip();
				}
				TooltipView instance2 = TooltipView.getInstance();
				if (instance2 != null)
				{
					instance2.ShowTooltip(transitioning.tooltipSource);
				}
				this.OnCompleteSingleTransitioning();
			});
			transitioning.playingSequence = sequence;
		}

		// Token: 0x060057FE RID: 22526 RVA: 0x000999E4 File Offset: 0x00097BE4
		private void OnCompleteSingleTransitioning()
		{
			SingleTransitioningCard singleTransitioningCard = this.focusCardTransition;
			if (singleTransitioningCard.param == null)
			{
				return;
			}
			UnityAction onComplete = singleTransitioningCard.param.onComplete;
			if (onComplete != null)
			{
				onComplete();
			}
			if (!singleTransitioningCard.param.keepShowing)
			{
				singleTransitioningCard.card.gameObject.SetActive(false);
				this.PostCardBattleEvent(CardBattleEventID.CursorChange);
			}
			singleTransitioningCard.playingSequence = null;
			singleTransitioningCard.isForceKilling = false;
		}

		// Token: 0x060057FF RID: 22527 RVA: 0x00099A4C File Offset: 0x00097C4C
		private void ProcessDismissCard()
		{
			TooltipView instance = TooltipView.getInstance();
			if (instance != null)
			{
				instance.HideTooltip();
			}
			SingleTransitioningCard transitioning = this.focusCardTransition;
			if (!transitioning.card.gameObject.activeSelf)
			{
				return;
			}
			if (transitioning.playingSequence != null)
			{
				transitioning.playingSequence.Kill(false);
				transitioning.playingSequence = null;
			}
			RectTransform component = transitioning.card.GetComponent<RectTransform>();
			Sequence sequence = DOTween.Sequence();
			sequence.AppendInterval(this.exitDuration - 0.2f);
			sequence.AppendCallback(delegate
			{
				this.PostCardBattleEvent(CardBattleEventID.CursorChange);
			});
			sequence.Append(transitioning.canvasGroup.DOFade(0f, 0.2f));
			Sequence sequence2 = DOTween.Sequence();
			sequence2.SetUpdate(UpdateType.Late, true);
			sequence2.Append(sequence);
			if (transitioning.param == null)
			{
				Vector3 position = component.position;
				position.y -= this.rootCanvas.transform.localScale.x * GameDefines.CardFocusUp;
				sequence2.Join(component.DOMove(position, this.exitDuration, false));
				sequence2.Join(component.DOScale(1f, this.exitDuration));
			}
			else
			{
				sequence2.Join(component.DOMove(transitioning.param.initPosition, this.exitDuration, false));
				sequence2.Join(component.DOScale(transitioning.param.initScale, this.exitDuration));
				sequence2.Join(transitioning.card.DORotate(new Vector3(0f, 0f, transitioning.param.initAngle), this.exitDuration, true));
			}
			sequence2.OnComplete(delegate
			{
				transitioning.card.gameObject.SetActive(false);
				this.PostCardBattleEvent(CardBattleEventID.CursorChange);
				transitioning.playingSequence = null;
				transitioning.canvasGroup.alpha = 0f;
			});
			transitioning.playingSequence = sequence2;
		}

		// Token: 0x06005800 RID: 22528 RVA: 0x00099C4C File Offset: 0x00097E4C
		private void ProcessHideCard()
		{
			TooltipView instance = TooltipView.getInstance();
			if (instance != null)
			{
				instance.HideTooltip();
			}
			SingleTransitioningCard singleTransitioningCard = this.focusCardTransition;
			if (!singleTransitioningCard.card.gameObject.activeSelf)
			{
				return;
			}
			if (singleTransitioningCard.playingSequence != null)
			{
				singleTransitioningCard.playingSequence.Kill(false);
			}
			singleTransitioningCard.card.gameObject.SetActive(false);
			this.PostCardBattleEvent(CardBattleEventID.CursorChange);
		}

		// Token: 0x040019AC RID: 6572
		public float maxAlpha = 1f;

		// Token: 0x040019AD RID: 6573
		public float enterDuration = 0.3f;

		// Token: 0x040019AE RID: 6574
		public float exitDuration = 0.3f;

		// Token: 0x040019AF RID: 6575
		public Canvas rootCanvas;

		// Token: 0x040019B0 RID: 6576
		public Transform content;

		// Token: 0x040019B1 RID: 6577
		private readonly SingleTransitioningCard focusCardTransition = new SingleTransitioningCard();

		// Token: 0x040019B2 RID: 6578
		private CommonCard sourceCard;
	}
}
