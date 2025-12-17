using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using Origin.State;
using Steit.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000732 RID: 1842
	public class ActionProcessor : StateProcessor<Origin.State.Action>
	{
		// Token: 0x140002E3 RID: 739
		// (add) Token: 0x06005862 RID: 22626 RVA: 0x0009C054 File Offset: 0x0009A254
		// (remove) Token: 0x06005863 RID: 22627 RVA: 0x0009C088 File Offset: 0x0009A288
		public static event ActionProcessor.ProcessorEvent OnStartActionRoot;

		// Token: 0x140002E4 RID: 740
		// (add) Token: 0x06005864 RID: 22628 RVA: 0x0009C0BC File Offset: 0x0009A2BC
		// (remove) Token: 0x06005865 RID: 22629 RVA: 0x0009C0F0 File Offset: 0x0009A2F0
		public static event ActionProcessor.ProcessorEvent OnFinishActionRoot;

		// Token: 0x140002E5 RID: 741
		// (add) Token: 0x06005866 RID: 22630 RVA: 0x0009C124 File Offset: 0x0009A324
		// (remove) Token: 0x06005867 RID: 22631 RVA: 0x0009C158 File Offset: 0x0009A358
		public static event ActionProcessor.ProcessorEvent OnFinishActionAny;

		// Token: 0x140002E6 RID: 742
		// (add) Token: 0x06005868 RID: 22632 RVA: 0x0009C18C File Offset: 0x0009A38C
		// (remove) Token: 0x06005869 RID: 22633 RVA: 0x0009C1C0 File Offset: 0x0009A3C0
		public static event ActionProcessor.ProcessorEvent OnEmptyStack;

		// Token: 0x140002E7 RID: 743
		// (add) Token: 0x0600586A RID: 22634 RVA: 0x0009C1F4 File Offset: 0x0009A3F4
		// (remove) Token: 0x0600586B RID: 22635 RVA: 0x0009C228 File Offset: 0x0009A428
		public static event ActionProcessor.ProcessorEvent OnEmptyStackOneTime;

		// Token: 0x0600586C RID: 22636 RVA: 0x0009C25C File Offset: 0x0009A45C
		public static bool ShouldProcessAction(Origin.State.Action action)
		{
			return ActionProcessor.BeforeProcessCheckers.Count == 0 || ActionProcessor.BeforeProcessCheckers.All((Func<Origin.State.Action, bool> func) => func(action));
		}

		// Token: 0x0600586D RID: 22637 RVA: 0x0009C29C File Offset: 0x0009A49C
		public override void Process(Origin.State.Action _action, Action<Origin.State.Action> _onComplete)
		{
			base.Process(_action, _onComplete);
			if (ActionProcessor.stack.Count == 0)
			{
				ActionProcessor.stackBottom = this;
			}
			ActionProcessor.stack.Push(this);
			IAction action2 = (IAction)this.state.Variant;
			action2.ActionIndex = this.state.ActionIndex;
			action2.MessageIndex = this.state.MessageIndex;
			action2.ActionMessage = this.state.ActionMessage;
			if (this.state.isRoot)
			{
				ActionProcessor.ProcessorEvent onStartActionRoot = ActionProcessor.OnStartActionRoot;
				if (onStartActionRoot != null)
				{
					onStartActionRoot(this);
				}
			}
			if (this.state.RawVariant != null)
			{
				StateProcessor<Origin.State.Action>.ProcessRaw(this.controller.battleState, this.state.RawVariant);
				this.Finish();
				return;
			}
			if (this.state.PlayerSecretRawVariant != null)
			{
				StateProcessor<Origin.State.Action>.ProcessRaw(this.controller.battleState, this.state.PlayerSecretRawVariant);
				this.Finish();
				return;
			}
			if (this.state.DamageVariant != null)
			{
				DamageProcessor damageProcessor = this.CreateMono<DamageProcessor>();
				this.childProcessor = damageProcessor;
				damageProcessor.Setup(this.controller, this.state);
				damageProcessor.Process(this.state.DamageVariant, delegate(Origin.State.Action.Damage _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.EnergyGainVariant != null)
			{
				EnergyGainProcessor energyGainProcessor = this.CreateMono<EnergyGainProcessor>();
				this.childProcessor = energyGainProcessor;
				energyGainProcessor.Setup(this.controller, this.state);
				energyGainProcessor.Process(this.state.EnergyGainVariant, delegate(Origin.State.Action.EnergyGain _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.EnergyLossVariant != null)
			{
				base.ProcessActionsSequence(this.state.EnergyLossVariant.BeforeLoss, null, delegate
				{
					base.ProcessActionsSequence(this.state.EnergyLossVariant.Loss, null, delegate
					{
						base.ProcessActionsSequence(this.state.EnergyLossVariant.AfterLoss, null, new System.Action(this.Finish));
					});
				});
				return;
			}
			if (this.state.EnergyTransferVariant != null)
			{
				EnergyTransferProcessor energyTransferProcessor = this.CreateMono<EnergyTransferProcessor>();
				this.childProcessor = energyTransferProcessor;
				energyTransferProcessor.Setup(this.controller, this.state);
				energyTransferProcessor.Process(this.state.EnergyTransferVariant, delegate(Origin.State.Action.EnergyTransfer _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.EnergyRemnantGainVariant != null)
			{
				EnergyRemnantGainProcessor energyRemnantGainProcessor = this.CreateMono<EnergyRemnantGainProcessor>();
				this.childProcessor = energyRemnantGainProcessor;
				energyRemnantGainProcessor.Setup(this.controller, this.state);
				energyRemnantGainProcessor.Process(this.state.EnergyRemnantGainVariant, delegate(Origin.State.Action.EnergyRemnantGain _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.EnergyRemnantLossVariant != null)
			{
				EnergyRemnantLossProcessor energyRemnantLossProcessor = this.CreateMono<EnergyRemnantLossProcessor>();
				this.childProcessor = energyRemnantLossProcessor;
				energyRemnantLossProcessor.Setup(this.controller, this.state);
				energyRemnantLossProcessor.Process(this.state.EnergyRemnantLossVariant, delegate(Origin.State.Action.EnergyRemnantLoss _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.CardMoveVariant != null)
			{
				CardMoveProcessor cardMoveProcessor = this.CreateMono<CardMoveProcessor>();
				this.childProcessor = cardMoveProcessor;
				cardMoveProcessor.Setup(this.controller, this.state);
				cardMoveProcessor.Process(this.state.CardMoveVariant, delegate(Origin.State.Action.CardMove _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.PileMoveVariant != null)
			{
				PileMoveProcessor pileMoveProcessor = this.CreateMono<PileMoveProcessor>();
				this.childProcessor = pileMoveProcessor;
				pileMoveProcessor.Setup(this.controller, this.state);
				pileMoveProcessor.Process(this.state.PileMoveVariant, delegate(Origin.State.Action.PileMove _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.CardDrawVariant != null)
			{
				CardDrawProcessor cardDrawProcessor = this.CreateMono<CardDrawProcessor>();
				this.childProcessor = cardDrawProcessor;
				cardDrawProcessor.Setup(this.controller, this.state);
				cardDrawProcessor.Process(this.state.CardDrawVariant, delegate(Origin.State.Action.CardDraw _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.CardDiscardVariant != null)
			{
				base.ProcessActionsSequence(this.state.CardDiscardVariant.BeforeDiscard, null, delegate
				{
					base.ProcessActionsSequence(this.state.CardDiscardVariant.Discard, null, delegate
					{
						base.ProcessActionsSequence(this.state.CardDiscardVariant.AfterDiscard, null, new System.Action(this.Finish));
					});
				});
				return;
			}
			if (this.state.CardBanishVariant != null)
			{
				base.ProcessActionsSequence(this.state.CardBanishVariant.BeforeBanish, null, delegate
				{
					base.ProcessActionsSequence(this.state.CardBanishVariant.Banish, null, delegate
					{
						base.ProcessActionsSequence(this.state.CardBanishVariant.AfterBanish, null, new System.Action(this.Finish));
					});
				});
				return;
			}
			if (this.state.CardPlayVariant != null)
			{
				CardPlayProcessor cardPlayProcessor = this.CreateMono<CardPlayProcessor>();
				this.childProcessor = cardPlayProcessor;
				cardPlayProcessor.Setup(this.controller, this.state);
				cardPlayProcessor.Process(this.state.CardPlayVariant, delegate(Origin.State.Action.CardPlay _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.AttackVariant != null)
			{
				AttackProcessor attackProcessor = this.CreateMono<AttackProcessor>();
				this.childProcessor = attackProcessor;
				attackProcessor.Setup(this.controller, this.state);
				attackProcessor.Process(this.state.AttackVariant, delegate(Origin.State.Action.Attack _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.SkillCastVariant != null)
			{
				SkillCastProcessor skillCastProcessor = this.CreateMono<SkillCastProcessor>();
				this.childProcessor = skillCastProcessor;
				skillCastProcessor.Setup(this.controller, this.state);
				skillCastProcessor.Process(this.state.SkillCastVariant, delegate(Origin.State.Action.SkillCast _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.PowerCastVariant != null)
			{
				PowerCastProcessor powerCastProcessor = this.CreateMono<PowerCastProcessor>();
				this.childProcessor = powerCastProcessor;
				powerCastProcessor.Setup(this.controller, this.state);
				powerCastProcessor.Process(this.state.PowerCastVariant, delegate(Origin.State.Action.PowerCast _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.StatusCastVariant != null)
			{
				base.ProcessActionsSequence(this.state.StatusCastVariant.BeforeStatusCast, null, delegate
				{
					base.ProcessActionsSequence(this.state.StatusCastVariant.TheStatusCast, null, delegate
					{
						base.ProcessActionsSequence(this.state.StatusCastVariant.AfterStatusCast, null, new System.Action(this.Finish));
					});
				});
				return;
			}
			if (this.state.CurseCastVariant != null)
			{
				base.ProcessActionsSequence(this.state.CurseCastVariant.BeforeCurseCast, null, delegate
				{
					base.ProcessActionsSequence(this.state.CurseCastVariant.TheCurseCast, null, delegate
					{
						base.ProcessActionsSequence(this.state.CurseCastVariant.AfterCurseCast, null, new System.Action(this.Finish));
					});
				});
				return;
			}
			if (this.state.ScryVariant != null)
			{
				base.ProcessActionsSequence(this.state.ScryVariant.BeforeScry, null, delegate
				{
					base.ProcessActionsSequence(this.state.ScryVariant.TheScry, null, delegate
					{
						base.ProcessActionsSequence(this.state.ScryVariant.AfterScry, null, new System.Action(this.Finish));
					});
				});
				return;
			}
			if (this.state.CardRevelationVariant != null)
			{
				CardRevelationProcessor cardRevelationProcessor = this.CreateMono<CardRevelationProcessor>();
				this.childProcessor = cardRevelationProcessor;
				cardRevelationProcessor.Setup(this.controller, this.state);
				cardRevelationProcessor.Process(this.state.CardRevelationVariant, delegate(Origin.State.Action.CardRevelation _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.HealingVariant != null)
			{
				HealingProcessor healingProcessor = this.CreateMono<HealingProcessor>();
				this.childProcessor = healingProcessor;
				healingProcessor.Setup(this.controller, this.state);
				healingProcessor.Process(this.state.HealingVariant, delegate(Origin.State.Action.Healing _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.ShieldGainVariant != null)
			{
				ShieldGainProcessor shieldGainProcessor = this.CreateMono<ShieldGainProcessor>();
				this.childProcessor = shieldGainProcessor;
				shieldGainProcessor.Setup(this.controller, this.state);
				shieldGainProcessor.Process(this.state.ShieldGainVariant, delegate(Origin.State.Action.ShieldGain _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.ShieldReductionVariant != null)
			{
				base.ProcessActionsSequence(this.state.ShieldReductionVariant.BeforeReduction, null, delegate
				{
					base.ProcessActionsSequence(this.state.ShieldReductionVariant.Reduction, null, delegate
					{
						base.ProcessActionsSequence(this.state.ShieldReductionVariant.AfterReduction, null, new System.Action(this.Finish));
					});
				});
				return;
			}
			if (this.state.StatusRevealVariant != null)
			{
				StatusRevealProcessor statusRevealProcessor = this.CreateMono<StatusRevealProcessor>();
				this.childProcessor = statusRevealProcessor;
				statusRevealProcessor.Setup(this.controller, this.state);
				statusRevealProcessor.Process(this.state.StatusRevealVariant, delegate(Origin.State.Action.StatusReveal _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.SummoningVariant != null)
			{
				SummoningProcessor summoningProcessor = this.CreateMono<SummoningProcessor>();
				this.childProcessor = summoningProcessor;
				summoningProcessor.Setup(this.controller, this.state);
				summoningProcessor.Process(this.state.SummoningVariant, delegate(Origin.State.Action.Summoning _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.CardAdditionVariant != null)
			{
				if (this.siblings.Count > 0)
				{
					CardAdditionProcessor.Prepare(this.siblings, this.controller);
				}
				CardAdditionProcessor cardAdditionProcessor = this.CreateMono<CardAdditionProcessor>();
				this.childProcessor = cardAdditionProcessor;
				cardAdditionProcessor.Setup(this.controller, this.state);
				cardAdditionProcessor.Process(this.state.CardAdditionVariant, delegate(Origin.State.Action.CardAddition _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.StatusAdditionVariant != null)
			{
				Origin.State.Action.StatusAddition action = this.state.StatusAdditionVariant;
				System.Action <>9__35;
				base.ProcessActionsSequence(action.BeforeStatusAddition, null, delegate
				{
					StateProcessor<Origin.State.Action> <>4__this = this;
					IList<Origin.State.Action> theStatusAddition = action.TheStatusAddition;
					Origin.State.Action current = null;
					System.Action onFinish;
					if ((onFinish = <>9__35) == null)
					{
						onFinish = (<>9__35 = delegate()
						{
							this.ProcessActionsSequence(action.AfterStatusAddition, null, new System.Action(this.Finish));
						});
					}
					<>4__this.ProcessActionsSequence(theStatusAddition, current, onFinish);
				});
				return;
			}
			if (this.state.BloodMoonCurseVariant != null)
			{
				BloodMoonCurseProcessor bloodMoonCurseProcessor = this.CreateMono<BloodMoonCurseProcessor>();
				this.childProcessor = bloodMoonCurseProcessor;
				bloodMoonCurseProcessor.Setup(this.controller, this.state);
				bloodMoonCurseProcessor.Process(this.state.BloodMoonCurseVariant, delegate(Origin.State.Action.BloodMoonCurse _)
				{
					this.Finish();
				});
				return;
			}
			if (this.state.ApplyPoisonVariant != null)
			{
				base.ProcessActionsSequence(this.state.ApplyPoisonVariant.Apply, null, new System.Action(this.Finish));
				return;
			}
			if (this.state.ApplyRageVariant != null)
			{
				base.ProcessActionsSequence(this.state.ApplyRageVariant.BeforeApplyRage, null, delegate
				{
					base.ProcessActionsSequence(this.state.ApplyRageVariant.Apply, null, delegate
					{
						base.ProcessActionsSequence(this.state.ApplyRageVariant.AfterApplyRage, null, new System.Action(this.Finish));
					});
				});
				return;
			}
			if (this.state.EndgameVariant != null)
			{
				base.ProcessActionsSequence(this.state.EndgameVariant.TheEndgame, null, new System.Action(this.Finish));
				return;
			}
			if (this.state.EndTurnVariant != null)
			{
				this.delayFinish = HttpConstants.Current.battleSpeed.endturnWait;
				if (BattleType.isVsMachine(base.battleState.BattleInfo.BattleType))
				{
					this.delayFinish += 1.5f;
				}
				base.ProcessActionsSequence(this.state.EndTurnVariant.BeforeEndTurn, null, delegate
				{
					base.ProcessActionsSequence(this.state.EndTurnVariant.TheEndTurn, null, delegate
					{
						base.ProcessActionsSequence(this.state.EndTurnVariant.AfterEndTurn, null, delegate
						{
							base.ProcessActionsSequence(this.state.EndTurnVariant.FinalEndTurn, null, delegate
							{
								this.controller.connection.RequestAnimateDone();
								this.Finish();
							});
						});
					});
				});
				return;
			}
			if (this.state.ChimeraActionVariant == null)
			{
				if (this.state.UpdateChimeraIntentsVariant != null)
				{
					base.ProcessActionsSequence(this.state.UpdateChimeraIntentsVariant.Update, null, new System.Action(this.Finish));
					return;
				}
				if (this.state.ChangeChimeraWaveVariant != null)
				{
					base.ProcessActionsSequence(this.state.ChangeChimeraWaveVariant.Change, null, new System.Action(this.Finish));
					return;
				}
				if (this.state.DeadFighterCardTransformVariant != null)
				{
					base.ProcessActionsSequence(this.state.DeadFighterCardTransformVariant.Transform, null, new System.Action(this.Finish));
					return;
				}
				if (this.state.CleanseVariant != null)
				{
					Origin.State.Action.Cleanse action = this.state.CleanseVariant;
					System.Action <>9__42;
					base.ProcessActionsSequence(action.BeforeCleanse, null, delegate
					{
						StateProcessor<Origin.State.Action> <>4__this = this;
						IList<Origin.State.Action> theCleanse = action.TheCleanse;
						Origin.State.Action current = null;
						System.Action onFinish;
						if ((onFinish = <>9__42) == null)
						{
							onFinish = (<>9__42 = delegate()
							{
								this.ProcessActionsSequence(action.AfterCleanse, null, new System.Action(this.Finish));
							});
						}
						<>4__this.ProcessActionsSequence(theCleanse, current, onFinish);
					});
					return;
				}
				if (this.state.CardChangeVariant != null)
				{
					base.ProcessActionsSequence(this.state.CardChangeVariant.Change, null, new System.Action(this.Finish));
					return;
				}
				if (this.state.StartTurnVariant != null)
				{
					Origin.State.Action.StartTurn action = this.state.StartTurnVariant;
					System.Action <>9__44;
					base.ProcessActionsSequence(action.BeforeTurnStart, null, delegate
					{
						StateProcessor<Origin.State.Action> <>4__this = this;
						IList<Origin.State.Action> turnStart = action.TurnStart;
						Origin.State.Action current = null;
						System.Action onFinish;
						if ((onFinish = <>9__44) == null)
						{
							onFinish = (<>9__44 = delegate()
							{
								this.ProcessActionsSequence(action.AfterTurnStart, null, new System.Action(this.Finish));
							});
						}
						<>4__this.ProcessActionsSequence(turnStart, current, onFinish);
					});
					return;
				}
				if (this.state.LunarTributeVariant != null)
				{
					Origin.State.Action.LunarTribute action = this.state.LunarTributeVariant;
					System.Action <>9__46;
					base.ProcessActionsSequence(action.BeforeLunarTribute, null, delegate
					{
						StateProcessor<Origin.State.Action> <>4__this = this;
						IList<Origin.State.Action> theLunarTribute = action.TheLunarTribute;
						Origin.State.Action current = null;
						System.Action onFinish;
						if ((onFinish = <>9__46) == null)
						{
							onFinish = (<>9__46 = delegate()
							{
								this.ProcessActionsSequence(action.AfterLunarTribute, null, delegate
								{
									this.controller.SaveKeptCards(this.state.LunarTributeVariant.CardIds);
									this.Finish();
								});
							});
						}
						<>4__this.ProcessActionsSequence(theLunarTribute, current, onFinish);
					});
					return;
				}
				if (this.state.HpRemovalVariant != null)
				{
					HpRemovalProcessor hpRemovalProcessor = this.CreateMono<HpRemovalProcessor>();
					this.childProcessor = hpRemovalProcessor;
					hpRemovalProcessor.Setup(this.controller, this.state);
					hpRemovalProcessor.Process(this.state.HpRemovalVariant, delegate(Origin.State.Action.HpRemoval _)
					{
						this.Finish();
					});
					return;
				}
				if (this.state.ApplyStatusVariant != null)
				{
					Origin.State.Action.ApplyStatus action = this.state.ApplyStatusVariant;
					System.Action <>9__50;
					base.ProcessActionsSequence(action.BeforeApplyStatus, null, delegate
					{
						StateProcessor<Origin.State.Action> <>4__this = this;
						IList<Origin.State.Action> theApplyStatus = action.TheApplyStatus;
						Origin.State.Action current = null;
						System.Action onFinish;
						if ((onFinish = <>9__50) == null)
						{
							onFinish = (<>9__50 = delegate()
							{
								this.ProcessActionsSequence(action.AfterApplyStatus, null, new System.Action(this.Finish));
							});
						}
						<>4__this.ProcessActionsSequence(theApplyStatus, current, onFinish);
					});
					return;
				}
				if (this.state.DynamicActionVariant != null)
				{
					if (Application.isEditor)
					{
						Debug.Log("Dynamic action");
					}
					Origin.State.Action.DynamicAction action = this.state.DynamicActionVariant;
					System.Action <>9__54;
					System.Action <>9__53;
					System.Action <>9__52;
					base.ProcessActionsSequence(action.Actions1, null, delegate
					{
						StateProcessor<Origin.State.Action> <>4__this = this;
						IList<Origin.State.Action> actions = action.Actions2;
						Origin.State.Action current = null;
						System.Action onFinish;
						if ((onFinish = <>9__52) == null)
						{
							onFinish = (<>9__52 = delegate()
							{
								StateProcessor<Origin.State.Action> <>4__this2 = this;
								IList<Origin.State.Action> actions2 = action.Actions3;
								Origin.State.Action current2 = null;
								System.Action onFinish2;
								if ((onFinish2 = <>9__53) == null)
								{
									onFinish2 = (<>9__53 = delegate()
									{
										StateProcessor<Origin.State.Action> <>4__this3 = this;
										IList<Origin.State.Action> actions3 = action.Actions4;
										Origin.State.Action current3 = null;
										System.Action onFinish3;
										if ((onFinish3 = <>9__54) == null)
										{
											onFinish3 = (<>9__54 = delegate()
											{
												this.ProcessActionsSequence(action.Actions5, null, new System.Action(this.Finish));
											});
										}
										<>4__this3.ProcessActionsSequence(actions3, current3, onFinish3);
									});
								}
								<>4__this2.ProcessActionsSequence(actions2, current2, onFinish2);
							});
						}
						<>4__this.ProcessActionsSequence(actions, current, onFinish);
					});
					return;
				}
				if (this.state.StatusRemoveVariant != null)
				{
					Origin.State.Action.StatusRemove action = this.state.StatusRemoveVariant;
					System.Action <>9__56;
					base.ProcessActionsSequence(action.BeforeStatusRemove, null, delegate
					{
						StateProcessor<Origin.State.Action> <>4__this = this;
						IList<Origin.State.Action> theStatusRemove = action.TheStatusRemove;
						Origin.State.Action current = null;
						System.Action onFinish;
						if ((onFinish = <>9__56) == null)
						{
							onFinish = (<>9__56 = delegate()
							{
								this.ProcessActionsSequence(action.AfterStatusRemove, null, new System.Action(this.Finish));
							});
						}
						<>4__this.ProcessActionsSequence(theStatusRemove, current, onFinish);
					});
					return;
				}
				if (this.state.TargetHintVariant != null)
				{
					TargetHintProcessor targetHintProcessor = this.CreateMono<TargetHintProcessor>();
					this.childProcessor = targetHintProcessor;
					targetHintProcessor.Setup(this.controller, this.state);
					targetHintProcessor.Process(this.state.TargetHintVariant, delegate(Origin.State.Action.TargetHint _)
					{
						this.Finish();
					});
					return;
				}
				if (this.state.UpdateBattleStateVariant != null)
				{
					UpdateBattleStateProcessor updateBattleStateProcessor = this.CreateMono<UpdateBattleStateProcessor>();
					this.childProcessor = updateBattleStateProcessor;
					updateBattleStateProcessor.Setup(this.controller, this.state);
					updateBattleStateProcessor.Process(this.state.UpdateBattleStateVariant, delegate(Origin.State.Action.UpdateBattleState _)
					{
						this.Finish();
					});
					return;
				}
				if (this.state.UpdateKeepableCardsVariant != null)
				{
					base.ProcessActionsSequence(this.state.UpdateKeepableCardsVariant.Change, null, new System.Action(this.Finish));
					return;
				}
				if (this.state.ExecuteAbilityVariant != null)
				{
					Origin.State.Action.ExecuteAbility action = this.state.ExecuteAbilityVariant;
					System.Action <>9__60;
					base.ProcessActionsSequence(action.BeforeExecuteAbility, null, delegate
					{
						StateProcessor<Origin.State.Action> <>4__this = this;
						IList<Origin.State.Action> theExecuteAbility = action.TheExecuteAbility;
						Origin.State.Action current = null;
						System.Action onFinish;
						if ((onFinish = <>9__60) == null)
						{
							onFinish = (<>9__60 = delegate()
							{
								this.ProcessActionsSequence(action.AfterExecuteAbility, null, new System.Action(this.Finish));
							});
						}
						<>4__this.ProcessActionsSequence(theExecuteAbility, current, onFinish);
					});
					return;
				}
				if (this.state.UpdateMaxHpVariant != null)
				{
					Origin.State.Action.UpdateMaxHp action = this.state.UpdateMaxHpVariant;
					System.Action <>9__63;
					System.Action <>9__62;
					base.ProcessActionsSequence(action.BeforeUpdateMaxHp, null, delegate
					{
						StateProcessor<Origin.State.Action> <>4__this = this;
						IList<Origin.State.Action> theUpdateMaxHp = action.TheUpdateMaxHp;
						Origin.State.Action current = null;
						System.Action onFinish;
						if ((onFinish = <>9__62) == null)
						{
							onFinish = (<>9__62 = delegate()
							{
								StateProcessor<Origin.State.Action> <>4__this2 = this;
								IList<Origin.State.Action> afterUpdateMaxHp = action.AfterUpdateMaxHp;
								Origin.State.Action current2 = null;
								System.Action onFinish2;
								if ((onFinish2 = <>9__63) == null)
								{
									onFinish2 = (<>9__63 = delegate()
									{
										this.ProcessActionsSequence(action.AfterDeathExecution, null, new System.Action(this.Finish));
									});
								}
								<>4__this2.ProcessActionsSequence(afterUpdateMaxHp, current2, onFinish2);
							});
						}
						<>4__this.ProcessActionsSequence(theUpdateMaxHp, current, onFinish);
					});
					return;
				}
				if (this.state.CommonChangeVariant != null)
				{
					base.ProcessActionsSequence(this.state.CommonChangeVariant.Change, null, new System.Action(this.Finish));
					return;
				}
				if (this.state.SwapFighterVariant != null)
				{
					SwapFighterProcessor swapFighterProcessor = this.CreateMono<SwapFighterProcessor>();
					this.childProcessor = swapFighterProcessor;
					swapFighterProcessor.Setup(this.controller, this.state);
					swapFighterProcessor.Process(this.state.SwapFighterVariant, delegate(Origin.State.Action.SwapFighter _)
					{
						this.Finish();
					});
					return;
				}
				Log.Error("=== undefined action: " + this.state.Variant.GetType().Name + " ===", null);
				this.Finish();
			}
		}

		// Token: 0x0600586E RID: 22638 RVA: 0x0009D154 File Offset: 0x0009B354
		protected override void Finish()
		{
			ActionProcessor.ProcessorEvent onFinishActionAny = ActionProcessor.OnFinishActionAny;
			if (onFinishActionAny != null)
			{
				onFinishActionAny(this);
			}
			if (this.state.isRoot)
			{
				ActionProcessor.ProcessorEvent onFinishActionRoot = ActionProcessor.OnFinishActionRoot;
				if (onFinishActionRoot != null)
				{
					onFinishActionRoot(this);
				}
			}
			if (this.childProcessor != null)
			{
				this.delayFinishParent = this.childProcessor.delayFinishParent;
			}
			ActionProcessor item = ActionProcessor.stack.Pop();
			ActionProcessor.archivedActions.Add(item);
			if (ActionProcessor.stack.Count == 0)
			{
				ActionProcessor.stackBottom = null;
				ActionProcessor.ProcessorEvent onEmptyStack = ActionProcessor.OnEmptyStack;
				if (onEmptyStack != null)
				{
					onEmptyStack(this);
				}
				ActionProcessor.ProcessorEvent onEmptyStackOneTime = ActionProcessor.OnEmptyStackOneTime;
				if (onEmptyStackOneTime != null)
				{
					onEmptyStackOneTime(this);
				}
				ActionProcessor.OnEmptyStackOneTime = null;
			}
			base.Finish();
		}

		// Token: 0x0600586F RID: 22639 RVA: 0x0009D205 File Offset: 0x0009B405
		public static void ClearAllListeners()
		{
			ActionProcessor.OnEmptyStack = null;
			ActionProcessor.OnEmptyStackOneTime = null;
			ActionProcessor.OnStartActionRoot = null;
			ActionProcessor.OnFinishActionRoot = null;
			ActionProcessor.OnFinishActionAny = null;
		}

		// Token: 0x06005870 RID: 22640 RVA: 0x0009D228 File Offset: 0x0009B428
		private string GetLog(bool isEnd = false)
		{
			string text = JsonConvert.SerializeObject(this.state, Formatting.None, GameDefines.serializerSettings);
			string text2 = (this.state.isRoot ? " <color=red>ROOT</color>" : "") + string.Format("  (m={0},a={1},t={2},p={3})", new object[]
			{
				this.state.MessageIndex,
				this.state.ActionIndex,
				base.battleState.TurnNumber,
				base.battleState.TurnPlayerIndex
			});
			if (isEnd)
			{
				return string.Concat(new string[]
				{
					"<color=green>",
					this.state.Variant.GetType().Name,
					"</color>",
					text2,
					"\n\n",
					text
				});
			}
			return this.state.Variant.GetType().Name + text2 + "\n\n" + text;
		}

		// Token: 0x06005871 RID: 22641 RVA: 0x0009D32C File Offset: 0x0009B52C
		private string GetIndent(string template)
		{
			string text = template;
			for (int i = 0; i < this.state.AncientCount; i++)
			{
				text += template;
			}
			return text;
		}

		// Token: 0x06005872 RID: 22642 RVA: 0x0009D35C File Offset: 0x0009B55C
		public static void ReplayAction(BattleState battleState, IState iState, int tab)
		{
			if (iState == null)
			{
				return;
			}
			if (!ActionProcessor.isInheritIActionIState(iState.GetType()))
			{
				return;
			}
			Origin.State.Action action = iState as Origin.State.Action;
			if (action == null)
			{
				ActionProcessor.ProcessChildren(battleState, iState, tab + 1);
				return;
			}
			if (action.RawVariant != null)
			{
				StateProcessor<Origin.State.Action>.ProcessRaw(battleState, action.RawVariant);
				return;
			}
			if (action.PlayerSecretRawVariant != null)
			{
				StateProcessor<Origin.State.Action>.ProcessRaw(battleState, action.PlayerSecretRawVariant);
				return;
			}
			ActionProcessor.ProcessChildren(battleState, action.Variant, tab + 1);
		}

		// Token: 0x06005873 RID: 22643 RVA: 0x0009D3CC File Offset: 0x0009B5CC
		private static string StrTab(int tab)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			for (int i = 0; i < tab; i++)
			{
				stringBuilder.Append("==");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005874 RID: 22644 RVA: 0x0009D404 File Offset: 0x0009B604
		private static void ProcessChildren(BattleState battleState, IState obj, int tab)
		{
			PropertyInfo[] properties = obj.GetType().GetProperties();
			int i = 0;
			while (i < properties.Length)
			{
				object value = properties[i].GetValue(obj);
				IList list = value as IList;
				if (list != null)
				{
					if (list.Count > 20)
					{
						Debug.LogError(string.Format("iList too large: {0}", list.Count));
					}
					using (IEnumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj2 = enumerator.Current;
							IState state = obj2 as IState;
							if (state != null)
							{
								ActionProcessor.ReplayAction(battleState, state, tab + 1);
							}
						}
						goto IL_A9;
					}
					goto IL_92;
				}
				goto IL_92;
				IL_A9:
				i++;
				continue;
				IL_92:
				IState state2 = value as IState;
				if (state2 != null)
				{
					ActionProcessor.ReplayAction(battleState, state2, tab + 1);
					goto IL_A9;
				}
				goto IL_A9;
			}
		}

		// Token: 0x06005875 RID: 22645 RVA: 0x0009D4D8 File Offset: 0x0009B6D8
		public static bool isInheritIActionIState(Type type)
		{
			bool flag = type.GetInterfaces().Contains(ActionProcessor.typeIState);
			bool flag2 = type.IsSubclassOf(ActionProcessor.typeIAction);
			return flag && flag2;
		}

		// Token: 0x06005877 RID: 22647 RVA: 0x0009D50C File Offset: 0x0009B70C
		// Note: this type is marked as 'beforefieldinit'.
		static ActionProcessor()
		{
			ActionProcessor.OnStartActionRoot = delegate(ActionProcessor a)
			{
			};
			ActionProcessor.OnFinishActionRoot = delegate(ActionProcessor a)
			{
			};
			ActionProcessor.OnFinishActionAny = delegate(ActionProcessor a)
			{
			};
			ActionProcessor.OnEmptyStack = delegate(ActionProcessor a)
			{
			};
			ActionProcessor.OnEmptyStackOneTime = delegate(ActionProcessor a)
			{
			};
			ActionProcessor.typeIState = typeof(IState);
			ActionProcessor.typeIAction = typeof(IAction);
		}

		// Token: 0x04001A0E RID: 6670
		public static readonly List<ActionProcessor> archivedActions = new List<ActionProcessor>();

		// Token: 0x04001A0F RID: 6671
		public static readonly Stack<ActionProcessor> stack = new Stack<ActionProcessor>();

		// Token: 0x04001A10 RID: 6672
		public static ActionProcessor stackBottom;

		// Token: 0x04001A11 RID: 6673
		private BaseStateProcessor childProcessor;

		// Token: 0x04001A12 RID: 6674
		public static readonly List<Func<Origin.State.Action, bool>> BeforeProcessCheckers = new List<Func<Origin.State.Action, bool>>();

		// Token: 0x04001A18 RID: 6680
		public static readonly Type typeIState;

		// Token: 0x04001A19 RID: 6681
		public static readonly Type typeIAction;

		// Token: 0x02000733 RID: 1843
		// (Invoke) Token: 0x060058A5 RID: 22693
		public delegate void ProcessorEvent(ActionProcessor processor);
	}
}
