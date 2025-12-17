using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200074F RID: 1871
	public class CardAdditionProcessor : StateProcessor<Origin.State.Action.CardAddition>
	{
		// Token: 0x06005932 RID: 22834 RVA: 0x0009F514 File Offset: 0x0009D714
		public override void Process(Origin.State.Action.CardAddition _state, Action<Origin.State.Action.CardAddition> _onComplete)
		{
			base.Process(_state, _onComplete);
			if (this.state.Pile.IsSome)
			{
				if (this.state.Pile.ValueOrDefault.PileType.HandVariant != null)
				{
					this.delayFinishParent = HttpConstants.Current.battleSpeed.cardAddition.delayToHand;
				}
				else
				{
					this.delayFinishParent = HttpConstants.Current.battleSpeed.cardAddition.delayToOther;
				}
			}
			else
			{
				this.delayFinishParent = HttpConstants.Current.battleSpeed.cardAddition.delayToOther;
			}
			base.ProcessActionsSequence(this.state.BeforeCardAddition, null, delegate
			{
				base.ProcessActionsSequence(this.state.TheCardAddition, null, delegate
				{
					if (!this.state.CardId.IsSome || !this.state.Pile.IsSome)
					{
						this.ProcessNext();
						return;
					}
					CardPileType pileType = this.state.Pile.ValueOrDefault.PileType;
					CardState card = base.battleState.GetCard(this.state.CardId.ValueOrDefault);
					BattleCardInfo orCreateCardInfo = this.controller.GetOrCreateCardInfo(card);
					int playerIndex = (int)this.state.Pile.ValueOrDefault.PlayerIndex;
					BattlePlayerInfo battlePlayerInfo = this.controller.playerInfos[playerIndex];
					if (pileType.HandVariant == null)
					{
						this.MoveCard(orCreateCardInfo, pileType);
						return;
					}
					if (battlePlayerInfo.handController != null)
					{
						battlePlayerInfo.handController.AddNewCard(orCreateCardInfo, null, battlePlayerInfo.toolcardFrom, PileType.None, new System.Action(this.ProcessNext));
						return;
					}
					this.ProcessNext();
				});
			});
		}

		// Token: 0x06005933 RID: 22835 RVA: 0x0009F5C8 File Offset: 0x0009D7C8
		private void MoveCard(BattleCardInfo cardInfo, CardPileType pileType)
		{
			Vector3 position = this.controller.castingCardSlot.position;
			CommonCard newCard = CardFactory.NewNormalCard(cardInfo, this.controller.transform);
			newCard.transform.position = position;
			newCard.SetRotate(0f);
			newCard.SetAlphaFloat(0f);
			UnitySingleton<BattleParticleSystem>.instance.SpawnParticle("GameObject/Particle/card-addition", position, 0, 1f, 1f, 0f);
			System.Action <>9__1;
			this.controller.MoveCardToCenter(newCard, delegate
			{
				MonoBehaviour controller = this.controller;
				float idleInCenter = HttpConstants.Current.battleSpeed.cardAddition.idleInCenter;
				System.Action action;
				if ((action = <>9__1) == null)
				{
					action = (<>9__1 = delegate()
					{
						this.controller.MoveCardToHide(newCard, pileType.PileType, HttpConstants.Current.battleSpeed.cardAddition.moveToHide, null);
					});
				}
				controller.RunAfterSeconds(idleInCenter, action);
			}, HttpConstants.Current.battleSpeed.cardAddition.moveToCenter);
			this.ProcessNext();
		}

		// Token: 0x06005934 RID: 22836 RVA: 0x0009F69E File Offset: 0x0009D89E
		private void ProcessNext()
		{
			base.ProcessActionsSequence(this.state.AfterCardAddition, null, new System.Action(this.Finish));
		}

		// Token: 0x06005935 RID: 22837 RVA: 0x0009F6BF File Offset: 0x0009D8BF
		protected override void Finish()
		{
			if (this.state.FullCardsInHand)
			{
				this.PostCardBattleEvent(CardBattleEventID.BattleNotification, I2L.full_hand);
			}
			base.Finish();
		}

		// Token: 0x06005936 RID: 22838 RVA: 0x0009F6E4 File Offset: 0x0009D8E4
		public static int Prepare(IList<Origin.State.Action> actions, BattleController controller)
		{
			int num = actions.Count((Origin.State.Action x) => x.CardAdditionVariant != null);
			if (num > 0)
			{
				Vector2 anchoredPosition = controller.castingCardSlot.anchoredPosition;
				if (num > 1)
				{
					anchoredPosition.x -= ((float)num - 1f) / 2f * 170f * 0.8f;
				}
				else
				{
					anchoredPosition.x -= 156f;
				}
				controller.centerCardSlot.anchoredPosition = anchoredPosition;
			}
			return num;
		}
	}
}
