using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Axie.Vfx;
using AxieCore.Singleton;
using Origin.State;
using Steit.State;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x0200073F RID: 1855
	public class AttackProcessor : StateProcessor<Origin.State.Action.Attack>
	{
		// Token: 0x060058CF RID: 22735 RVA: 0x0009DD9E File Offset: 0x0009BF9E
		private bool CheckAoe()
		{
			if (this.cardState != null)
			{
				return this.cardState.Info.Tags.Any((AbilityTag x) => x.AoeAttackVariant != null);
			}
			return false;
		}

		// Token: 0x060058D0 RID: 22736 RVA: 0x0009DDDE File Offset: 0x0009BFDE
		private void AOE_Play()
		{
			base.StartCoroutine(this.AOE_BeforeAttack());
		}

		// Token: 0x060058D1 RID: 22737 RVA: 0x0009DDED File Offset: 0x0009BFED
		private IEnumerator AOE_BeforeAttack()
		{
			bool logicDone = false;
			bool animationDone = false;
			base.ProcessActionsSequence(this.state.BeforeAllAttacks, null, delegate
			{
				logicDone = true;
			});
			this.AOE_MoveForward(delegate
			{
				animationDone = true;
			});
			yield return new WaitUntil(() => logicDone & animationDone);
			this.AOE_PlayHitsAnimation();
			yield break;
		}

		// Token: 0x060058D2 RID: 22738 RVA: 0x0009DDFC File Offset: 0x0009BFFC
		private void AOE_ProcessAttacks(SingleAttack processedAttack)
		{
			int num = this.state.Attacks.IndexOf(processedAttack);
			if (num < this.aoeAttackIndex)
			{
				Debug.LogError("Invalid attack index");
				return;
			}
			this.aoeAttackIndex = num;
			this.aoeAttackIndex++;
			if (this.aoeAttackIndex < this.state.Attacks.Count)
			{
				SingleAttackProcessor singleAttackProcessor = this.CreateMono<SingleAttackProcessor>();
				singleAttackProcessor.Setup(this.controller, null);
				singleAttackProcessor.Process(this.state, this.state.Attacks[this.aoeAttackIndex], true, new Action<SingleAttack>(this.AOE_ProcessAttacks));
			}
		}

		// Token: 0x060058D3 RID: 22739 RVA: 0x0009DE9D File Offset: 0x0009C09D
		private IEnumerator AOE_AfterAttack()
		{
			bool logicDone = false;
			base.ProcessActionsSequence(this.state.AfterAllAttacks, null, delegate
			{
				logicDone = true;
			});
			this.AOE_MoveBackward(null);
			yield return new WaitUntil(() => logicDone);
			this.Finish();
			yield break;
		}

		// Token: 0x060058D4 RID: 22740 RVA: 0x0009DEAC File Offset: 0x0009C0AC
		private void AOE_MoveForward(UnityAction callback)
		{
			if (this.cardInfo.attackType != AttackType.Melee)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			List<FighterEffect> list = new List<FighterEffect>();
			foreach (SingleAttack singleAttack in this.state.Attacks)
			{
				FighterState fighterState = this.controller.battleState.Fighters[(int)singleAttack.TargetIndex];
				list.Add(this.controller.GetFighterView(fighterState.FighterId).fighterEffect);
			}
			Vector3 targetPosition = SkillEffect.GetTargetPosition(AttackType.Melee, (from x in list
			select x.transform).ToList<Transform>());
			float x2;
			if (base.transform.position.x < targetPosition.x)
			{
				x2 = targetPosition.x - 1.6f;
			}
			else
			{
				x2 = targetPosition.x + 1.6f;
			}
			Vector3 target = new Vector3(x2, targetPosition.y, targetPosition.z);
			base.GetFighterViewByIndex(this.state.AttackerIndex).MoveToTarget(target, callback);
		}

		// Token: 0x060058D5 RID: 22741 RVA: 0x0009DFE8 File Offset: 0x0009C1E8
		private void AOE_MoveBackward(System.Action callback)
		{
			bool flag = false;
			BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(this.cardState.uniqueId.ToString());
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
				FighterFigure fighterViewByIndex = base.GetFighterViewByIndex(this.state.AttackerIndex);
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

		// Token: 0x060058D6 RID: 22742 RVA: 0x0009E0C8 File Offset: 0x0009C2C8
		private void AOE_PlayHitsAnimation()
		{
			FighterState fighterState = this.controller.battleState.Fighters[(int)this.state.AttackerIndex];
			FighterFigure fighterView = this.controller.GetFighterView(fighterState.FighterId);
			List<FighterEffect> list = new List<FighterEffect>();
			foreach (SingleAttack singleAttack in this.state.Attacks)
			{
				FighterState fighterState2 = this.controller.battleState.Fighters[(int)singleAttack.TargetIndex];
				list.Add(this.controller.GetFighterView(fighterState2.FighterId).fighterEffect);
			}
			fighterView.fighterEffect.onSkillAttack.AddListener(new UnityAction<SkillEffect, string>(this.AOE_OnSkillAttack));
			fighterView.fighterEffect.onSkillHit.AddListener(new UnityAction<SkillEffect, string>(this.AOE_OnHit));
			fighterView.fighterEffect.onSkillBack.AddListener(new UnityAction<SkillEffect>(this.AOE_CheckHitsComplete));
			fighterView.fighterEffect.onDisable.AddListener(new UnityAction<FighterEffect>(this.AOE_OnFighterDisable));
			AxieClass axieClass = this.cardInfo.partClass;
			if (axieClass == AxieClass.None)
			{
				axieClass = fighterState.Info.GetMorphedOrNormalClass();
			}
			SkillVfxInfo skill = UnitySingleton<SkillVfxManager>.instance.GetSkill(this.cardInfo.abilityId, axieClass, this.cardInfo.partType, this.cardInfo.partValue, this.cardInfo.attackType);
			fighterView.fighterEffect.PlaySkill(list, skill.vfx, skill.animation, 1, 1, delegate(List<SkillEffect> se)
			{
			});
		}

		// Token: 0x060058D7 RID: 22743 RVA: 0x0009E290 File Offset: 0x0009C490
		private void AOE_OnSkillAttack(SkillEffect effect, string animAttack)
		{
			if (effect.attacker == null)
			{
				return;
			}
			effect.attacker.GetComponentsInParent<FighterFigure>().First<FighterFigure>().figure.SafePlayAnimation(FigureAnimationList.FallbackAttacks(animAttack));
		}

		// Token: 0x060058D8 RID: 22744 RVA: 0x0009E2C4 File Offset: 0x0009C4C4
		private void AOE_OnHit(SkillEffect effect, string animDefense)
		{
			FighterState fighterState = this.controller.battleState.Fighters[(int)this.state.AttackerIndex];
			this.controller.GetFighterView(fighterState.FighterId).fighterEffect.onSkillHit.RemoveListener(new UnityAction<SkillEffect, string>(this.AOE_OnHit));
			this.AOE_ProcessAttacks(null);
		}

		// Token: 0x060058D9 RID: 22745 RVA: 0x0009E328 File Offset: 0x0009C528
		private void AOE_OnFighterDisable(FighterEffect fighterEffect)
		{
			FighterState fighterState = this.controller.battleState.Fighters[(int)this.state.AttackerIndex];
			FighterFigure fighterView = this.controller.GetFighterView(fighterState.FighterId);
			if (fighterEffect == fighterView.fighterEffect)
			{
				this.AOE_CheckHitsComplete(null);
			}
		}

		// Token: 0x060058DA RID: 22746 RVA: 0x0009E380 File Offset: 0x0009C580
		private void AOE_CheckHitsComplete(SkillEffect effect)
		{
			AttackProcessor.<>c__DisplayClass14_0 CS$<>8__locals1 = new AttackProcessor.<>c__DisplayClass14_0();
			CS$<>8__locals1.<>4__this = this;
			if (this.AOE_checkHitsCompleted)
			{
				return;
			}
			this.AOE_checkHitsCompleted = true;
			CS$<>8__locals1.shortWait = new WaitForSeconds(0.25f);
			base.StartCoroutine(CS$<>8__locals1.<AOE_CheckHitsComplete>g__WaitAttacks|0());
		}

		// Token: 0x060058DB RID: 22747 RVA: 0x0009E3C8 File Offset: 0x0009C5C8
		public override void Process(Origin.State.Action.Attack _attack, Action<Origin.State.Action.Attack> _onComplete)
		{
			base.Process(_attack, _onComplete);
			this.state.Attacks.ForEach(delegate(SingleAttack x)
			{
				x.parent = this.state;
			});
			if (this.state.CardId.IsSome)
			{
				this.cardState = base.battleState.GetCard(this.state.CardId.ValueOrDefault);
				if (this.cardState != null)
				{
					this.battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(this.cardState.uniqueId.ToString());
					this.cardInfo = this.battleCardInfo.master;
				}
			}
			this.isAoe = this.CheckAoe();
			this.isMultihit = this.CheckMultihit();
			this.isSequency = this.CheckSequency();
			if (this.isSequency)
			{
				this.isAoe = false;
				this.isMultihit = false;
			}
			if (this.isAoe && this.state.Attacks.Count > 0)
			{
				this.AOE_Play();
				return;
			}
			if (this.isMultihit && this.state.Attacks.Count > 0)
			{
				this.Multihit_Play();
				return;
			}
			base.ProcessActionsSequence(this.state.BeforeAllAttacks, null, delegate
			{
				this.ProcessAttacks(null);
			});
		}

		// Token: 0x060058DC RID: 22748 RVA: 0x0009E504 File Offset: 0x0009C704
		private bool CheckSequency()
		{
			bool flag = false;
			Env.GameLogic gameLogic = HttpConstants.Current.gameLogic;
			if (gameLogic.sequencyActionCards.Count > 0)
			{
				if (this.cardInfo != null)
				{
					flag = gameLogic.sequencyActionCards.Any((string x) => this.cardInfo.abilityId.StartsWith(x));
					if (flag && Application.isEditor)
					{
						Debug.LogWarning("Sequency: HARD CODE slow actions");
					}
				}
			}
			else if (this.theAction != null)
			{
				flag = (this.theAction.GetChildrenActions().Select(delegate(IState x)
				{
					string item = x.GetType().Name.Split('.', StringSplitOptions.None).Last<string>();
					return gameLogic.sequencySlowActions.Contains(item);
				}).Count((bool x) => x) >= gameLogic.sequencySlowActionsMin);
				if (flag && Application.isEditor)
				{
					Debug.LogWarning("Sequency: MANY slow actions");
				}
			}
			return flag;
		}

		// Token: 0x060058DD RID: 22749 RVA: 0x0009E5F4 File Offset: 0x0009C7F4
		private void ProcessAttacks(SingleAttack currentAttack)
		{
			int num = this.state.Attacks.IndexOf(currentAttack);
			if (num < this.state.Attacks.Count - 1)
			{
				num++;
				SingleAttackProcessor singleAttackProcessor = this.CreateMono<SingleAttackProcessor>();
				singleAttackProcessor.Setup(this.controller, null);
				singleAttackProcessor.Process(this.state, this.state.Attacks[num], false, new Action<SingleAttack>(this.ProcessAttacks));
				return;
			}
			base.ProcessActionsSequence(this.state.AfterAllAttacks, null, new System.Action(this.Finish));
		}

		// Token: 0x060058DE RID: 22750 RVA: 0x0009E688 File Offset: 0x0009C888
		private bool CheckMultihit()
		{
			if (this.cardState != null)
			{
				return this.cardState.Info.Tags.Any((AbilityTag x) => x.MultihitVariant != null);
			}
			return false;
		}

		// Token: 0x060058DF RID: 22751 RVA: 0x0009E6C8 File Offset: 0x0009C8C8
		private void Multihit_Play()
		{
			base.StartCoroutine(this.Multihit_BeforeAttack());
		}

		// Token: 0x060058E0 RID: 22752 RVA: 0x0009E6D7 File Offset: 0x0009C8D7
		private IEnumerator Multihit_BeforeAttack()
		{
			bool logicDone = false;
			base.ProcessActionsSequence(this.state.BeforeAllAttacks, null, delegate
			{
				logicDone = true;
			});
			yield return new WaitUntil(() => logicDone);
			if (this.state.Attacks.Count > 1)
			{
				bool flag = false;
				using (List<SingleAttack>.Enumerator enumerator = this.state.Attacks.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Hits.Count > 1)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					this.silentChildren = true;
					this.Multihit_PlayHitsAnimation();
					yield break;
				}
			}
			this.silentChildren = false;
			this.Multihit_CheckHitsComplete(null);
			yield break;
		}

		// Token: 0x060058E1 RID: 22753 RVA: 0x0009E6E6 File Offset: 0x0009C8E6
		private IEnumerator Multihit_AfterAttack()
		{
			bool logicDone = false;
			base.ProcessActionsSequence(this.state.AfterAllAttacks, null, delegate
			{
				logicDone = true;
			});
			yield return new WaitUntil(() => logicDone);
			this.Finish();
			yield break;
		}

		// Token: 0x060058E2 RID: 22754 RVA: 0x0009E6F8 File Offset: 0x0009C8F8
		private void Multihit_PlayHitsAnimation()
		{
			FighterState fighterState = this.controller.battleState.Fighters[(int)this.state.AttackerIndex];
			FighterFigure fighterView = this.controller.GetFighterView(fighterState.FighterId);
			List<FighterEffect> list = new List<FighterEffect>();
			foreach (SingleAttack singleAttack in this.state.Attacks)
			{
				FighterState fighterState2 = this.controller.battleState.Fighters[(int)singleAttack.TargetIndex];
				FighterFigure fighterView2 = this.controller.GetFighterView(fighterState2.FighterId);
				if (fighterView2 != null)
				{
					list.Add(fighterView2.fighterEffect);
				}
			}
			fighterView.fighterEffect.onSkillAttack.AddListener(new UnityAction<SkillEffect, string>(this.Multihit_OnSkillAttack));
			fighterView.fighterEffect.onSkillHit.AddListener(new UnityAction<SkillEffect, string>(this.Multihit_OnHit));
			fighterView.fighterEffect.onSkillBack.AddListener(new UnityAction<SkillEffect>(this.Multihit_CheckHitsComplete));
			fighterView.fighterEffect.onDisable.AddListener(new UnityAction<FighterEffect>(this.Multihit_OnFighterDisable));
			AxieClass axieClass = this.cardInfo.partClass;
			if (axieClass == AxieClass.None)
			{
				axieClass = fighterState.Info.GetMorphedOrNormalClass();
			}
			SkillVfxInfo skill = UnitySingleton<SkillVfxManager>.instance.GetSkill(this.cardInfo.abilityId, axieClass, this.cardInfo.partType, this.cardInfo.partValue, this.cardInfo.attackType);
			Log.Warning(string.Format("skill_vfx: {0}, {1}, {2}, {3}, {4} => {5}", new object[]
			{
				this.cardInfo.abilityId,
				axieClass,
				this.cardInfo.partType,
				this.cardInfo.partValue,
				this.cardInfo.attackType,
				skill.vfx
			}), null);
			fighterView.fighterEffect.PlaySkill(list, skill.vfx, skill.animation, 1, list.Count, delegate(List<SkillEffect> se)
			{
			});
		}

		// Token: 0x060058E3 RID: 22755 RVA: 0x0009E290 File Offset: 0x0009C490
		private void Multihit_OnSkillAttack(SkillEffect effect, string animAttack)
		{
			if (effect.attacker == null)
			{
				return;
			}
			effect.attacker.GetComponentsInParent<FighterFigure>().First<FighterFigure>().figure.SafePlayAnimation(FigureAnimationList.FallbackAttacks(animAttack));
		}

		// Token: 0x060058E4 RID: 22756 RVA: 0x0009E944 File Offset: 0x0009CB44
		private void Multihit_OnHit(SkillEffect effect, string animDefense)
		{
			if (this.multihitAttackIndex < 0 || this.multihitAttackIndex >= this.state.Attacks.Count)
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
			SingleAttack singleAttack = this.state.Attacks[this.multihitAttackIndex];
			this.multihitAttackIndex++;
			SingleAttackProcessor singleAttackProcessor = this.CreateMono<SingleAttackProcessor>();
			singleAttackProcessor.Setup(this.controller, null);
			singleAttackProcessor.Process(this.state, singleAttack, this.silentChildren, null);
		}

		// Token: 0x060058E5 RID: 22757 RVA: 0x0009EA2C File Offset: 0x0009CC2C
		private void Multihit_OnFighterDisable(FighterEffect fighterEffect)
		{
			FighterState fighterState = this.controller.battleState.Fighters[(int)this.state.AttackerIndex];
			FighterFigure fighterView = this.controller.GetFighterView(fighterState.FighterId);
			if (fighterEffect == fighterView.fighterEffect)
			{
				this.Multihit_CheckHitsComplete(null);
			}
		}

		// Token: 0x060058E6 RID: 22758 RVA: 0x0009EA84 File Offset: 0x0009CC84
		private void Multihit_CheckHitsComplete(SkillEffect effect)
		{
			if (this.Multihit_checkHitsCompleted)
			{
				return;
			}
			this.Multihit_checkHitsCompleted = true;
			if (this.multihitAttackIndex < this.state.Attacks.Count)
			{
				SingleAttack currentAttack = (this.multihitAttackIndex > 0) ? this.state.Attacks[this.multihitAttackIndex - 1] : null;
				this.Multihit_ProcessAttacks(currentAttack);
				return;
			}
			base.StartCoroutine(this.Multihit_AfterAttack());
		}

		// Token: 0x060058E7 RID: 22759 RVA: 0x0009EAF4 File Offset: 0x0009CCF4
		private void Multihit_ProcessAttacks(SingleAttack currentAttack)
		{
			int num = this.state.Attacks.IndexOf(currentAttack);
			if (num < this.state.Attacks.Count - 1)
			{
				num++;
				SingleAttackProcessor singleAttackProcessor = this.CreateMono<SingleAttackProcessor>();
				singleAttackProcessor.Setup(this.controller, null);
				singleAttackProcessor.Process(this.state, this.state.Attacks[num], this.silentChildren, new Action<SingleAttack>(this.Multihit_ProcessAttacks));
				return;
			}
			base.StartCoroutine(this.Multihit_AfterAttack());
		}

		// Token: 0x04001A3A RID: 6714
		private bool isAoe;

		// Token: 0x04001A3B RID: 6715
		private int aoeAttackIndex = -1;

		// Token: 0x04001A3C RID: 6716
		private bool AOE_checkHitsCompleted;

		// Token: 0x04001A3D RID: 6717
		private CardState cardState;

		// Token: 0x04001A3E RID: 6718
		private BattleCardInfo battleCardInfo;

		// Token: 0x04001A3F RID: 6719
		private CardInfo cardInfo;

		// Token: 0x04001A40 RID: 6720
		private bool isSequency;

		// Token: 0x04001A41 RID: 6721
		private bool isMultihit;

		// Token: 0x04001A42 RID: 6722
		private bool silentChildren;

		// Token: 0x04001A43 RID: 6723
		private int multihitAttackIndex;

		// Token: 0x04001A44 RID: 6724
		private bool Multihit_checkHitsCompleted;
	}
}
