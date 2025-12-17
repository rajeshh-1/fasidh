using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie.Vfx;
using Origin.State;
using Steit.Collections;
using Steit.State.Event;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200070F RID: 1807
	public class BattleVfxController
	{
		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x060057AC RID: 22444 RVA: 0x000983EB File Offset: 0x000965EB
		private BattleState battleState
		{
			get
			{
				return this.controller.battleState;
			}
		}

		// Token: 0x060057AD RID: 22445 RVA: 0x000983F8 File Offset: 0x000965F8
		public BattleVfxController(BattleController battleController)
		{
			this.controller = battleController;
			this.AddListeners();
			this.ShowInitialEffects();
		}

		// Token: 0x060057AE RID: 22446 RVA: 0x00098414 File Offset: 0x00096614
		private void AddListeners()
		{
			this.battleState.Statuses.OnPush += delegate(object sender, ListPushEventArgs<StatusState, StateList<StatusState>> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.OnStatus_Push_Vfx(sender, e);
				});
			};
			this.battleState.Statuses.OnPop += delegate(object sender, ListPopEventArgs<StatusState, StateList<StatusState>> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.OnStatus_Pop_Vfx(sender, e);
				});
			};
			StatusState.OnStacksUpdate += delegate(object sender, FieldUpdateEventArgs<uint, StatusState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.OnStatus_UpdateStack_Vfx(sender, e);
				});
			};
			FighterState.OnIsAliveUpdate += delegate(object _, FieldUpdateEventArgs<bool, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnAliveUpdate_Vfx(e.NewValue, e.OldValue, e.Container);
				});
			};
			FighterState.OnHpUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnHpUpdate_Vfx(e.NewValue, e.OldValue, e.Container);
				});
			};
			FighterSecretState.OnShieldUpdate += delegate(object _, FieldUpdateEventArgs<uint, FighterSecretState> e)
			{
				DelayRunner.RunNextFrame(delegate
				{
					this.FighterState_OnShieldUpdate_Vfx(e.NewValue, e.OldValue, e.Container);
				});
			};
			foreach (PlayerState playerState in this.battleState.Players)
			{
				playerState.OnUpdateEnergyClient += delegate(int oldValue, int newValue, PlayerState sender)
				{
					DelayRunner.RunNextFrame(delegate
					{
						this.PlayerState_OnUpdateEnergyClient(oldValue, newValue, sender);
					});
				};
			}
		}

		// Token: 0x060057AF RID: 22447 RVA: 0x000984F4 File Offset: 0x000966F4
		private void ShowInitialEffects()
		{
			this.controller.StartCoroutine(this.<ShowInitialEffects>g__wait|5_1());
		}

		// Token: 0x060057B0 RID: 22448 RVA: 0x00098508 File Offset: 0x00096708
		private void PlayerState_OnUpdateEnergyClient(int newvalue, int oldvalue, PlayerState playerstate)
		{
			BattlePlayerInfo battlePlayerInfo = this.controller.playerInfos[playerstate.PlayerIndex];
			if (battlePlayerInfo.energyView)
			{
				BuffEffect.PlayBuff(battlePlayerInfo.energyView.gameObject, "gain_energy", null);
			}
		}

		// Token: 0x060057B1 RID: 22449 RVA: 0x00098550 File Offset: 0x00096750
		public void ShowVfxOnFighter(int fighterIndex, string vfx)
		{
			FighterFigure fighterView = this.controller.GetFighterView(this.battleState.Fighters[fighterIndex].FighterId);
			if (((fighterView != null) ? fighterView.fighterEffect : null) == null)
			{
				Debug.LogError("The is a bug, it will disappear when backend fix it!");
				return;
			}
			fighterView.fighterEffect.PlayBuff(vfx, null);
		}

		// Token: 0x060057B2 RID: 22450 RVA: 0x000985AC File Offset: 0x000967AC
		public void ShowDamageVfx(Origin.State.Action.HpRemoval state)
		{
			if (state.SourceStatusId.IsSome)
			{
				uint id = state.SourceStatusId.ValueOrDefault;
				StatusState statusState = this.battleState.GetAllStatuses().FirstOrDefault((StatusState x) => x.Info.Id == id);
				if (statusState != null)
				{
					if (statusState.Info.statusCode == "Poison")
					{
						this.ShowVfxOnFighter((int)state.TargetFighterIndex, "poison_apply");
						return;
					}
					if (statusState.Info.statusCode == "Bleed")
					{
						this.ShowVfxOnFighter((int)state.TargetFighterIndex, "bleed_apply");
						return;
					}
					if (statusState.Info.statusCode == "DeathMark")
					{
						this.ShowVfxOnFighter((int)state.TargetFighterIndex, "death_mark_apply");
					}
				}
			}
		}

		// Token: 0x060057B3 RID: 22451 RVA: 0x0009867C File Offset: 0x0009687C
		public void ShowDamageVfx(Origin.State.Action.Damage state)
		{
			if (state.SourceStatusId.IsSome)
			{
				uint id = state.SourceStatusId.ValueOrDefault;
				StatusState statusState = this.battleState.GetAllStatuses().FirstOrDefault((StatusState x) => x.Info.Id == id);
				if (statusState != null)
				{
					if (statusState.Info.statusCode == "Poison")
					{
						this.ShowVfxOnFighter((int)state.TargetFighterIndex, "poison_apply");
						return;
					}
					if (statusState.Info.statusCode == "Bleed")
					{
						this.ShowVfxOnFighter((int)state.TargetFighterIndex, "bleed_apply");
						return;
					}
					if (statusState.Info.statusCode == "DeathMark")
					{
						this.ShowVfxOnFighter((int)state.TargetFighterIndex, "death_mark_apply");
					}
				}
			}
		}

		// Token: 0x060057B4 RID: 22452 RVA: 0x000072EE File Offset: 0x000054EE
		private void OnStatus_UpdateStack_Vfx(object sender, FieldUpdateEventArgs<uint, StatusState> e)
		{
		}

		// Token: 0x060057B5 RID: 22453 RVA: 0x0009874C File Offset: 0x0009694C
		private void OnStatus_Push_Vfx(object _, ListPushEventArgs<StatusState, StateList<StatusState>> e)
		{
			foreach (uint index in e.Item.AffectedFighterIndices)
			{
				FighterFigure fighterView = this.controller.GetFighterView(this.battleState.Fighters[(int)index].FighterId);
				if (!(fighterView == null))
				{
					if (e.Item.Info.statusCode == "Leaf")
					{
						fighterView.fighterEffect.PlayBuff("leaf", null);
					}
					else if (e.Item.Info.statusCode == "Bubble")
					{
						fighterView.fighterEffect.PlayBuff("bubble", null);
					}
					else if (e.Item.Info.statusCode == "BubbleBomb")
					{
						fighterView.fighterEffect.PlayBuff("bubble_bomb", null);
					}
					else if (e.Item.Info.statusCode == "Feather")
					{
						fighterView.fighterEffect.PlayBuff("feather", null);
					}
					else if (e.Item.Info.statusCode == "Poison")
					{
						fighterView.fighterEffect.PlayBuff("poison_apply", null);
					}
					else if (e.Item.Info.statusCode == "Bleed")
					{
						fighterView.fighterEffect.PlayBuff("bleed_apply", null);
					}
					else if (e.Item.Info.statusCode == "DeathMark")
					{
						fighterView.fighterEffect.PlayBuff("death_mark_apply", null);
					}
					else if (e.Item.Info.statusCode == "Sleep")
					{
						fighterView.fighterEffect.PlayBuff("sleep", null);
					}
					else if (e.Item.Info.statusCode == "Stunned")
					{
						fighterView.fighterEffect.PlayBuff("stunned", null);
					}
					else if (e.Item.Info.statusCode == "Taunt")
					{
						fighterView.fighterEffect.PlayBuff("taunt", null);
					}
					else if (e.Item.Info.statusCode == "Cleanser")
					{
						fighterView.fighterEffect.PlayBuff("cleanser", null);
					}
					else if (e.Item.Info.statusCode == "DamageBoost")
					{
						fighterView.fighterEffect.PlayBuff("dmg_boost", null);
					}
					else if (e.Item.Info.statusCode == "HealingBoost")
					{
						fighterView.fighterEffect.PlayBuff("healing_boost", null);
					}
					else if (e.Item.Info.statusCode == "ShieldBoost")
					{
						fighterView.fighterEffect.PlayBuff("shield_boost", null);
					}
					else if (e.Item.Info.statusCode == "Vulnerable")
					{
						fighterView.fighterEffect.PlayBuff("vulnerable", null);
					}
					else if (e.Item.Info.statusCode == "Fragile")
					{
						fighterView.fighterEffect.PlayBuff("fragile", null);
					}
					else if (e.Item.Info.statusCode == "Weak")
					{
						fighterView.fighterEffect.PlayBuff("weak", null);
					}
					else if (e.Item.Info.statusCode == "Weak")
					{
						fighterView.fighterEffect.PlayBuff("weak", null);
					}
					else if (e.Item.Info.statusCode == "Fear")
					{
						fighterView.fighterEffect.PlayBuff("fear", null);
					}
					else if (e.Item.Info.statusCode == "Disarmed")
					{
						fighterView.fighterEffect.PlayBuff("disarmed", null);
					}
					else if (e.Item.Info.statusCode == "Silence")
					{
						fighterView.fighterEffect.PlayBuff("silence", null);
					}
					else if (e.Item.Info.statusCode == "Doubt")
					{
						fighterView.fighterEffect.PlayBuff("doubt", null);
					}
					else if (e.Item.Info.statusCode == "HealBlock")
					{
						fighterView.fighterEffect.PlayBuff("heal_block", null);
					}
				}
			}
		}

		// Token: 0x060057B6 RID: 22454 RVA: 0x00098C50 File Offset: 0x00096E50
		private void OnStatus_Pop_Vfx(object sender, ListPopEventArgs<StatusState, StateList<StatusState>> e)
		{
			foreach (uint index in e.Item.AffectedFighterIndices)
			{
				this.controller.GetFighterView(this.battleState.Fighters[(int)index].FighterId);
			}
		}

		// Token: 0x060057B7 RID: 22455 RVA: 0x00098CC4 File Offset: 0x00096EC4
		private void FighterState_OnShieldUpdate_Vfx(uint newValue, uint oldValue, FighterSecretState fighterSecret)
		{
			FighterFigure fighterView = this.controller.GetFighterView(fighterSecret.fighterState.FighterId);
			if (fighterView != null)
			{
				if (newValue > oldValue)
				{
					fighterView.fighterEffect.PlayBuff("shield", null);
					return;
				}
				if (newValue <= 0U && oldValue > 0U)
				{
					fighterView.fighterEffect.PlayBuff("shield_break", null);
				}
			}
		}

		// Token: 0x060057B8 RID: 22456 RVA: 0x00098D20 File Offset: 0x00096F20
		private void FighterState_OnHpUpdate_Vfx(uint newValue, uint oldvalue, FighterState fighterState)
		{
			if (this.controller.GetFighterView(fighterState.FighterId) != null)
			{
			}
		}

		// Token: 0x060057B9 RID: 22457 RVA: 0x00098D40 File Offset: 0x00096F40
		private void FighterState_OnAliveUpdate_Vfx(bool newValue, bool oldvalue, FighterState fighterState)
		{
			FighterFigure fighterView = this.controller.GetFighterView(fighterState.FighterId);
			if (fighterView != null && oldvalue && !newValue)
			{
				fighterView.EnterDead();
			}
		}

		// Token: 0x060057C1 RID: 22465 RVA: 0x00098E9C File Offset: 0x0009709C
		[CompilerGenerated]
		private void <ShowInitialEffects>g__run|5_0()
		{
			foreach (StatusState statusState in this.battleState.Statuses)
			{
				foreach (uint index in statusState.AffectedFighterIndices)
				{
					this.controller.GetFighterView(this.battleState.Fighters[(int)index].FighterId);
				}
			}
		}

		// Token: 0x060057C2 RID: 22466 RVA: 0x00098F48 File Offset: 0x00097148
		[CompilerGenerated]
		private IEnumerator <ShowInitialEffects>g__wait|5_1()
		{
			yield return new WaitUntil(() => this.controller.initialized);
			this.<ShowInitialEffects>g__run|5_0();
			yield break;
		}

		// Token: 0x04001986 RID: 6534
		private readonly BattleController controller;
	}
}
