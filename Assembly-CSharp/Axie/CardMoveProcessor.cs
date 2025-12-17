using System;
using AxieCore.Singleton;
using Core;
using Origin.State;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000753 RID: 1875
	public class CardMoveProcessor : StateProcessor<Origin.State.Action.CardMove>
	{
		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x06005946 RID: 22854 RVA: 0x0009FA8F File Offset: 0x0009DC8F
		private static LogChannel Logger
		{
			get
			{
				return Log.Get("Battle");
			}
		}

		// Token: 0x06005947 RID: 22855 RVA: 0x0009FA9B File Offset: 0x0009DC9B
		public override void Process(Origin.State.Action.CardMove _state, Action<Origin.State.Action.CardMove> _onComplete)
		{
			base.Process(_state, _onComplete);
			base.ProcessActionsSequence(this.state.BeforeCardMove, null, delegate
			{
				base.ProcessActionsSequence(this.state.Move, null, delegate
				{
					this.controller.battleState.SetPlayerNFighterToCards();
					this.controller.ApplyCardPlayHints();
					this.PushCard();
				});
			});
		}

		// Token: 0x06005948 RID: 22856 RVA: 0x0009FAC4 File Offset: 0x0009DCC4
		private void PopCard()
		{
			BattlePlayerInfo battlePlayerInfo = this.controller.playerInfos[(int)this.state.SourcePile.PlayerIndex];
			if (battlePlayerInfo == null || battlePlayerInfo.handController == null)
			{
				return;
			}
			if (this.state.SourcePile.PileType.HandVariant != null && this.state.TargetPile.PileType.HandVariant == null)
			{
				battlePlayerInfo.handController.RemoveCard(this.state.CardId.ToString() ?? "");
			}
		}

		// Token: 0x06005949 RID: 22857 RVA: 0x0009FB60 File Offset: 0x0009DD60
		private string GetPileName(CardPile cardPile)
		{
			string result;
			switch (cardPile.PileType.Tag)
			{
			case 0U:
				result = "Draw";
				break;
			case 1U:
				result = "Discard";
				break;
			case 2U:
				result = "Banish";
				break;
			case 3U:
				result = "Hand";
				break;
			case 4U:
				result = "Transform";
				break;
			case 5U:
				result = "Removal";
				break;
			default:
				result = "Unknown";
				break;
			}
			return result;
		}

		// Token: 0x0600594A RID: 22858 RVA: 0x0009FBD0 File Offset: 0x0009DDD0
		private void PushCard()
		{
			CardState card = base.battleState.GetCard(this.state.CardId);
			if (this.state.TargetPile.PileType.HandVariant != null)
			{
				this.PushCardToHand(card);
				this.AfterMove();
				return;
			}
			if (this.state.TargetPile.PileType.DiscardVariant != null || this.state.TargetPile.PileType.BanishVariant != null || this.state.TargetPile.PileType.RemovalVariant != null || this.state.TargetPile.PileType.TransformVariant != null)
			{
				if (this.state.SourcePile.PileType.HandVariant == null)
				{
					this.AfterMove();
					return;
				}
				Origin.State.Action.CardPlay parentOfType = this.state.GetParentOfType<Origin.State.Action.CardPlay>();
				Origin.State.Action.CardDiscard parentOfType2 = this.state.GetParentOfType<Origin.State.Action.CardDiscard>();
				Origin.State.Action.CardBanish parentOfType3 = this.state.GetParentOfType<Origin.State.Action.CardBanish>();
				if (parentOfType != null && parentOfType.CardId == this.state.CardId)
				{
					if (parentOfType.isRoot)
					{
						this.CastCard(null);
						this.AfterMove();
						return;
					}
					this.CastCard(new System.Action(this.AfterMove));
					return;
				}
				else if (parentOfType2 != null && parentOfType2.CardId == this.state.CardId)
				{
					if (parentOfType2.HasParentsOfType<Origin.State.Action.EndTurn>())
					{
						this.DiscardCard(null);
						this.AfterMove();
						return;
					}
					this.DiscardCard(new System.Action(this.AfterMove));
					return;
				}
				else
				{
					if (parentOfType3 != null && parentOfType3.CardId == this.state.CardId)
					{
						this.DestroyCard(true, parentOfType3.isRoot, new System.Action(this.AfterMove));
						return;
					}
					this.DestroyCard(false, false, new System.Action(this.AfterMove));
					return;
				}
			}
			else
			{
				if (this.state.TargetPile.PileType.DrawVariant == null)
				{
					this.AfterMove();
					return;
				}
				if (this.state.SourcePile.PileType.HandVariant != null)
				{
					this.DiscardCard(new System.Action(this.AfterMove));
					return;
				}
				this.DiscardCard(new System.Action(this.AfterMove));
				return;
			}
		}

		// Token: 0x0600594B RID: 22859 RVA: 0x0009FDDC File Offset: 0x0009DFDC
		private void DestroyCard(bool isBanish, bool immediately, System.Action callback)
		{
			CardState card = base.battleState.GetCard(this.state.CardId);
			string particle = isBanish ? "GameObject/Particle/card-banish" : "GameObject/Particle/card-banish-green";
			if (card.FighterIndex.IsSome && !base.battleState.Fighters[(int)card.FighterIndex.ValueOrDefault].IsAlive)
			{
				particle = "GameObject/Particle/card-banish-dead";
			}
			this.controller.battleState.SetPlayerNFighterToCards();
			HandController hand = this.controller.playerInfos[(int)this.state.SourcePile.PlayerIndex].handController;
			if (!(hand == null))
			{
				System.Action <>9__1;
				this.RunAfterSeconds(immediately ? 0f : HttpConstants.Current.battleSpeed.destroyCard.waitDrawCardToHand, delegate
				{
					CommonCard commonCard = hand.FindCardByUniqueId(this.state.CardId);
					if (commonCard != null)
					{
						Vector3 position = commonCard.rootTransform.position;
						UnitySingleton<BattleParticleSystem>.instance.SpawnParticle(particle, position, 0, 1f, 1f, 0f);
						MonoBehaviour <>4__this = this;
						float waitParticle = HttpConstants.Current.battleSpeed.destroyCard.waitParticle;
						System.Action action;
						if ((action = <>9__1) == null)
						{
							action = (<>9__1 = delegate()
							{
								hand.RemoveCardAndRestock(this.state.CardId.ToString() ?? "");
								System.Action callback4 = callback;
								if (callback4 == null)
								{
									return;
								}
								callback4();
							});
						}
						<>4__this.RunAfterSeconds(waitParticle, action);
						return;
					}
					hand.RemoveCardAndRestock(this.state.CardId.ToString() ?? "");
					System.Action callback3 = callback;
					if (callback3 == null)
					{
						return;
					}
					callback3();
				});
				return;
			}
			System.Action callback2 = callback;
			if (callback2 == null)
			{
				return;
			}
			callback2();
		}

		// Token: 0x0600594C RID: 22860 RVA: 0x0009FEF0 File Offset: 0x0009E0F0
		private void PushCardToHand(CardState cardState)
		{
			if (cardState == null)
			{
				return;
			}
			BattleCardInfo orCreateCardInfo = this.controller.GetOrCreateCardInfo(cardState);
			if (orCreateCardInfo == null)
			{
				return;
			}
			int playerIndex = (int)this.state.SourcePile.PlayerIndex;
			int playerIndex2 = (int)this.state.TargetPile.PlayerIndex;
			Transform transform = null;
			TextMeshProUGUI drawText = this.controller.playerInfos[playerIndex].drawText;
			TextMeshProUGUI discardText = this.controller.playerInfos[playerIndex].discardText;
			DelayCounterText banishText = this.controller.playerInfos[playerIndex].banishText;
			TextMeshProUGUI handText = this.controller.playerInfos[playerIndex].handText;
			switch (this.state.SourcePile.PileType.PileType)
			{
			case PileType.Draw:
				transform = ((drawText == null) ? null : drawText.transform);
				break;
			case PileType.Discard:
				transform = ((discardText == null) ? null : discardText.transform);
				break;
			case PileType.Banish:
				transform = ((banishText == null) ? null : banishText.transform);
				break;
			case PileType.Hand:
				transform = ((handText == null) ? null : handText.transform);
				if (transform == null)
				{
					HandController handController = this.controller.playerInfos[playerIndex].handController;
					transform = ((handController != null) ? handController.transform : null);
				}
				break;
			}
			HandController handController2 = this.controller.playerInfos[playerIndex2].handController;
			if (handController2 != null)
			{
				handController2.AddNewCard(orCreateCardInfo, null, transform, this.state.SourcePile.PileType.PileType, null);
			}
			base.battleState.Players[(int)cardState.PlayerIndex].castedCards.Remove(cardState.uniqueId);
		}

		// Token: 0x0600594D RID: 22861 RVA: 0x000A00B8 File Offset: 0x0009E2B8
		private void CastCard(System.Action callback = null)
		{
			this.controller.CastCard(this.state.CardId.ToString() ?? "", (int)this.state.TargetPile.PlayerIndex);
			PileType pileType = this.state.TargetPile.PileType.PileType;
			ActionProcessor.OnEmptyStackOneTime += delegate(ActionProcessor _)
			{
				this.controller.DropCastingCard(this.state.CardId.ToString() ?? "", pileType, callback);
			};
		}

		// Token: 0x0600594E RID: 22862 RVA: 0x000A013C File Offset: 0x0009E33C
		private void DiscardCard(System.Action callback = null)
		{
			this.controller.DiscardCard(this.state.CardId.ToString() ?? "", (int)this.state.TargetPile.PlayerIndex, this.state.TargetPile.PileType.PileType, callback);
		}

		// Token: 0x0600594F RID: 22863 RVA: 0x000A0198 File Offset: 0x0009E398
		private void AfterMove()
		{
			this.PopCard();
			HandController handController = this.controller.playerInfos[(int)this.state.SourcePile.PlayerIndex].handController;
			if (handController != null)
			{
				handController.MarkRelayout(0f);
			}
			base.ProcessActionsSequence(this.state.AfterCardMove, null, new System.Action(this.Finish));
		}
	}
}
