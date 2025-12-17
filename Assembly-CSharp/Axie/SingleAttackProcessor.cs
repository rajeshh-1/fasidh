using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Axie.Vfx;
using AxieCore.Singleton;
using Origin.State;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x0200076A RID: 1898
	public class SingleAttackProcessor : StateProcessor<SingleAttack>
	{
		// Token: 0x060059B2 RID: 22962 RVA: 0x000A164F File Offset: 0x0009F84F
		public override void Process(SingleAttack _state, Action<SingleAttack> _onComplete)
		{
			throw new Exception("Do not use this function");
		}

		// Token: 0x060059B3 RID: 22963 RVA: 0x000A165B File Offset: 0x0009F85B
		public void Process(Origin.State.Action.Attack _attack, SingleAttack _singleAttack, bool _silent, Action<SingleAttack> _onComplete)
		{
			base.Process(_singleAttack, _onComplete);
			this.attack = _attack;
			this.silent = _silent;
			this.checkHitsCompleted = false;
			this.processHitDone = false;
			this.ShowHistory();
			base.StartCoroutine(this.BeforeAttack());
		}

		// Token: 0x060059B4 RID: 22964 RVA: 0x000A1698 File Offset: 0x0009F898
		private void ShowHistory()
		{
			FighterState fighterState = base.battleState.Fighters[(int)this.attack.AttackerIndex];
			FighterState defender = base.battleState.Fighters[(int)this.state.TargetIndex];
			this.PostCardBattleEvent(CardBattleEventID.OnCardEffect, new CardActionParam
			{
				yourTeam = ((ulong)fighterState.PlayerIndex == (ulong)((long)this.controller.mainViewTeam)),
				turnNumber = base.battleState.TurnNumber,
				attacker = fighterState,
				defender = defender,
				cardUniqueId = this.attack.cardUniqueId,
				cardEffectType = CardEffectType.Attack
			});
		}

		// Token: 0x060059B5 RID: 22965 RVA: 0x000A173B File Offset: 0x0009F93B
		private IEnumerator BeforeAttack()
		{
			if (this.silent)
			{
				this.CheckHitsComplete(null);
			}
			else
			{
				bool logicDone = false;
				bool animationDone = false;
				base.ProcessActionsSequence(this.state.BeforeAttack, null, delegate
				{
					logicDone = true;
				});
				this.MoveForward(delegate
				{
					animationDone = true;
				});
				yield return new WaitUntil(() => logicDone & animationDone);
				if (this.state.Hits.Count > 0)
				{
					this.PlayHitsAnimation();
				}
				else
				{
					this.processHitDone = true;
					base.StartCoroutine(this.AfterAttack());
				}
			}
			yield break;
		}

		// Token: 0x060059B6 RID: 22966 RVA: 0x000A174A File Offset: 0x0009F94A
		private IEnumerator AfterAttack()
		{
			if (HttpConstants.Current.battle.fixAO1906)
			{
				SingleAttackProcessor.<>c__DisplayClass8_0 CS$<>8__locals1 = new SingleAttackProcessor.<>c__DisplayClass8_0();
				CS$<>8__locals1.logicDone = false;
				if (!this.silent)
				{
					this.MoveBackward(null);
				}
				yield return new WaitUntil(() => this.processHitDone);
				base.ProcessActionsSequence(this.state.AfterAttack, null, delegate
				{
					CS$<>8__locals1.logicDone = true;
				});
				yield return new WaitUntil(() => CS$<>8__locals1.logicDone);
				this.Finish();
				CS$<>8__locals1 = null;
			}
			else
			{
				bool logicDone = false;
				base.ProcessActionsSequence(this.state.AfterAttack, null, delegate
				{
					logicDone = true;
				});
				if (!this.silent)
				{
					this.MoveBackward(null);
				}
				yield return new WaitUntil(() => logicDone);
				this.Finish();
			}
			yield break;
		}

		// Token: 0x060059B7 RID: 22967 RVA: 0x000A175C File Offset: 0x0009F95C
		private void MoveForward(System.Action callback)
		{
			BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(this.attack.cardUniqueId);
			bool flag;
			if (battleCardInfo == null)
			{
				flag = false;
			}
			else
			{
				CardInfo master = battleCardInfo.master;
				AttackType? attackType = (master != null) ? new AttackType?(master.attackType) : null;
				AttackType attackType2 = AttackType.Melee;
				flag = (attackType.GetValueOrDefault() == attackType2 & attackType != null);
			}
			if (flag)
			{
				FighterFigure fighterViewByIndex = base.GetFighterViewByIndex(this.attack.AttackerIndex);
				FighterFigure fighterViewByIndex2 = base.GetFighterViewByIndex(this.state.TargetIndex);
				if (fighterViewByIndex != null && fighterViewByIndex2 != null)
				{
					Vector3 position = fighterViewByIndex2.transform.position;
					float meleeDistance = HttpConstants.Current.battleSpeed.meleeDistance;
					float x;
					if (base.transform.position.x < position.x)
					{
						x = position.x - meleeDistance;
					}
					else
					{
						x = position.x + meleeDistance;
					}
					position.y -= 0.01f;
					Vector3 target = new Vector3(x, position.y, position.z);
					fighterViewByIndex.MoveToTarget(target, delegate
					{
						System.Action callback4 = callback;
						if (callback4 == null)
						{
							return;
						}
						callback4();
					});
					return;
				}
				System.Action callback2 = callback;
				if (callback2 == null)
				{
					return;
				}
				callback2();
				return;
			}
			else
			{
				System.Action callback3 = callback;
				if (callback3 == null)
				{
					return;
				}
				callback3();
				return;
			}
		}

		// Token: 0x060059B8 RID: 22968 RVA: 0x000A18BC File Offset: 0x0009FABC
		private void MoveBackward(System.Action callback)
		{
			bool flag = false;
			BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(this.attack.cardUniqueId);
			bool flag2;
			if (battleCardInfo == null)
			{
				flag2 = false;
			}
			else
			{
				CardInfo master = battleCardInfo.master;
				AttackType? attackType = (master != null) ? new AttackType?(master.attackType) : null;
				AttackType attackType2 = AttackType.Melee;
				flag2 = (attackType.GetValueOrDefault() == attackType2 & attackType != null);
			}
			if (flag2)
			{
				FighterFigure fighterViewByIndex = base.GetFighterViewByIndex(this.attack.AttackerIndex);
				if (fighterViewByIndex != null)
				{
					if (!flag)
					{
						fighterViewByIndex.MoveBackToSlot(true, delegate
						{
							System.Action callback5 = callback;
							if (callback5 == null)
							{
								return;
							}
							callback5();
						});
						return;
					}
					System.Action callback2 = callback;
					if (callback2 == null)
					{
						return;
					}
					callback2();
					return;
				}
				else
				{
					System.Action callback3 = callback;
					if (callback3 == null)
					{
						return;
					}
					callback3();
					return;
				}
			}
			else
			{
				System.Action callback4 = callback;
				if (callback4 == null)
				{
					return;
				}
				callback4();
				return;
			}
		}

		// Token: 0x060059B9 RID: 22969 RVA: 0x000A1994 File Offset: 0x0009FB94
		private void PlayHitsAnimation()
		{
			FighterState fighterState = this.controller.battleState.Fighters[(int)this.attack.AttackerIndex];
			FighterFigure fighterView = this.controller.GetFighterView(fighterState.FighterId);
			List<FighterEffect> list = new List<FighterEffect>();
			foreach (Hit hit in this.state.Hits)
			{
				FighterState fighterState2 = this.controller.battleState.Fighters[(int)hit.TargetIndex];
				FighterFigure fighterView2 = this.controller.GetFighterView(fighterState2.FighterId);
				if (fighterView2 != null)
				{
					list.Add(fighterView2.fighterEffect);
				}
			}
			fighterView.fighterEffect.onSkillAttack.RemoveListener(new UnityAction<SkillEffect, string>(this.OnSkillAttack));
			fighterView.fighterEffect.onSkillAttack.AddListener(new UnityAction<SkillEffect, string>(this.OnSkillAttack));
			fighterView.fighterEffect.onSkillHit.RemoveListener(new UnityAction<SkillEffect, string>(this.OnHit));
			fighterView.fighterEffect.onSkillHit.AddListener(new UnityAction<SkillEffect, string>(this.OnHit));
			fighterView.fighterEffect.onSkillBack.RemoveListener(new UnityAction<SkillEffect>(this.CheckHitsComplete));
			fighterView.fighterEffect.onSkillBack.AddListener(new UnityAction<SkillEffect>(this.CheckHitsComplete));
			fighterView.fighterEffect.onDisable.RemoveListener(new UnityAction<FighterEffect>(this.OnFighterDisable));
			fighterView.fighterEffect.onDisable.AddListener(new UnityAction<FighterEffect>(this.OnFighterDisable));
			CardInfo master = UnitySingleton<BattleCardDictionary>.instance.Find(this.attack.cardUniqueId).master;
			AxieClass axieClass = master.partClass;
			if (axieClass == AxieClass.None)
			{
				axieClass = fighterState.Info.GetMorphedOrNormalClass();
			}
			SkillVfxInfo skill = UnitySingleton<SkillVfxManager>.instance.GetSkill(master.abilityId, axieClass, master.partType, master.partValue, master.attackType);
			fighterView.fighterEffect.PlaySkill(list, skill.vfx, skill.animation, 1, this.state.Hits.Count, delegate(List<SkillEffect> se)
			{
			});
		}

		// Token: 0x060059BA RID: 22970 RVA: 0x0009E290 File Offset: 0x0009C490
		private void OnSkillAttack(SkillEffect effect, string animAttack)
		{
			if (effect.attacker == null)
			{
				return;
			}
			effect.attacker.GetComponentsInParent<FighterFigure>().First<FighterFigure>().figure.SafePlayAnimation(FigureAnimationList.FallbackAttacks(animAttack));
		}

		// Token: 0x060059BB RID: 22971 RVA: 0x000A1BF0 File Offset: 0x0009FDF0
		private void OnHit(SkillEffect effect, string animDefense)
		{
			if (this.hitIndex < 0 || this.hitIndex >= this.state.Hits.Count)
			{
				return;
			}
			foreach (FighterEffect fighterEffect in effect.defenders)
			{
				if (!(fighterEffect == null))
				{
					FighterFigure fighterFigure = fighterEffect.GetComponentsInParent<FighterFigure>().FirstOrDefault<FighterFigure>();
					if (fighterFigure != null)
					{
						fighterFigure.figure.SafePlayAnimation(FigureAnimationList.FallbackHits(animDefense));
					}
				}
			}
			Hit hit = this.state.Hits[this.hitIndex];
			this.hitIndex++;
			System.Action <>9__2;
			System.Action <>9__1;
			base.ProcessActionsSequence(hit.BeforeHit, null, delegate
			{
				StateProcessor<SingleAttack> <>4__this = this;
				IList<Origin.State.Action> damage = hit.Damage;
				Origin.State.Action current = null;
				System.Action onFinish;
				if ((onFinish = <>9__1) == null)
				{
					onFinish = (<>9__1 = delegate()
					{
						StateProcessor<SingleAttack> <>4__this2 = this;
						IList<Origin.State.Action> afterHit = hit.AfterHit;
						Origin.State.Action current2 = null;
						System.Action onFinish2;
						if ((onFinish2 = <>9__2) == null)
						{
							onFinish2 = (<>9__2 = delegate()
							{
								if (this.hitIndex == this.state.Hits.Count)
								{
									this.processHitDone = true;
								}
							});
						}
						<>4__this2.ProcessActionsSequence(afterHit, current2, onFinish2);
					});
				}
				<>4__this.ProcessActionsSequence(damage, current, onFinish);
			});
		}

		// Token: 0x060059BC RID: 22972 RVA: 0x000A1CE4 File Offset: 0x0009FEE4
		private void OnFighterDisable(FighterEffect fighterEffect)
		{
			FighterState fighterState = this.controller.battleState.Fighters[(int)this.attack.AttackerIndex];
			FighterFigure fighterView = this.controller.GetFighterView(fighterState.FighterId);
			if (fighterEffect == fighterView.fighterEffect)
			{
				if (!this.checkHitsCompleted && Application.isEditor)
				{
					Debug.LogError(string.Format("OnFighterDisable: {0}, hitIndex = {1}, totalHit = {2}", fighterView.name, this.hitIndex, this.state.Hits.Count));
				}
				this.CheckHitsComplete(null);
			}
		}

		// Token: 0x060059BD RID: 22973 RVA: 0x000A1D80 File Offset: 0x0009FF80
		private void CheckHitsComplete(SkillEffect effect)
		{
			if (this.checkHitsCompleted)
			{
				return;
			}
			this.checkHitsCompleted = true;
			FighterState fighterState = this.controller.battleState.Fighters[(int)this.attack.AttackerIndex];
			this.controller.GetFighterView(fighterState.FighterId).fighterEffect.onSkillHit.RemoveListener(new UnityAction<SkillEffect, string>(this.OnHit));
			if (this.hitIndex < this.state.Hits.Count)
			{
				List<Origin.State.Action> list = new List<Origin.State.Action>();
				for (int i = this.hitIndex; i < this.state.Hits.Count; i++)
				{
					Hit hit = this.state.Hits[i];
					list.AddRange(hit.BeforeHit);
					list.AddRange(hit.Damage);
					list.AddRange(hit.AfterHit);
				}
				this.hitIndex = this.state.Hits.Count;
				base.ProcessActionsSequence(list, null, delegate
				{
					if (HttpConstants.Current.battle.fixAO1906)
					{
						this.processHitDone = true;
					}
					base.StartCoroutine(this.AfterAttack());
				});
				return;
			}
			if (this.state.Hits.Count == 0)
			{
				this.processHitDone = true;
			}
			base.StartCoroutine(this.AfterAttack());
		}

		// Token: 0x04001A90 RID: 6800
		public static readonly List<Origin.State.Action.Attack> queueOfAttackers = new List<Origin.State.Action.Attack>();

		// Token: 0x04001A91 RID: 6801
		private Origin.State.Action.Attack attack;

		// Token: 0x04001A92 RID: 6802
		private int hitIndex;

		// Token: 0x04001A93 RID: 6803
		private bool silent;

		// Token: 0x04001A94 RID: 6804
		private bool checkHitsCompleted;

		// Token: 0x04001A95 RID: 6805
		private bool processHitDone;
	}
}
