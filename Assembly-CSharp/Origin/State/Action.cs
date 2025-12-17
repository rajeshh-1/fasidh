using System;
using System.Collections.Generic;
using Axie;
using Newtonsoft.Json;
using Origin.Common;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000218 RID: 536
	public sealed class Action : IAction, IEnumState, IState
	{
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x000264D4 File Offset: 0x000246D4
		[JsonIgnore]
		private static List<DynamicActionInfo> dynamicActionInfos
		{
			get
			{
				return HttpConstants.Current.battle.dynamicActions;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x000264E5 File Offset: 0x000246E5
		[JsonIgnore]
		public Action.DynamicAction DynamicActionVariant
		{
			get
			{
				return this.Variant as Action.DynamicAction;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x000264F2 File Offset: 0x000246F2
		[JsonIgnore]
		public IAction VariantAction
		{
			get
			{
				return this.Variant as IAction;
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x000264FF File Offset: 0x000246FF
		public Action() : this(null, 0U)
		{
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x00026509 File Offset: 0x00024709
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x00026518 File Offset: 0x00024718
		[JsonIgnore]
		public override IAction parent
		{
			get
			{
				return this.VariantAction.parent;
			}
			set
			{
				Action action = value as Action;
				if (action != null)
				{
					this.VariantAction.parent = action.VariantAction;
					return;
				}
				this.VariantAction.parent = value;
			}
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0002654D File Offset: 0x0002474D
		public override List<IState> GetChildrenActions()
		{
			IAction action = this.Variant as IAction;
			if (action == null)
			{
				return null;
			}
			return action.GetChildrenActions();
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x00026565 File Offset: 0x00024765
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0002656D File Offset: 0x0002476D
		// (set) Token: 0x06000E27 RID: 3623 RVA: 0x00026575 File Offset: 0x00024775
		public uint Tag { get; set; }

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x0002657E File Offset: 0x0002477E
		// (set) Token: 0x06000E29 RID: 3625 RVA: 0x00026586 File Offset: 0x00024786
		public IState Variant { get; set; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x0002658F File Offset: 0x0002478F
		[JsonIgnore]
		public Action.Raw RawVariant
		{
			get
			{
				return this.Variant as Action.Raw;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0002659C File Offset: 0x0002479C
		[JsonIgnore]
		public Action.Damage DamageVariant
		{
			get
			{
				return this.Variant as Action.Damage;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x000265A9 File Offset: 0x000247A9
		[JsonIgnore]
		public Action.EnergyGain EnergyGainVariant
		{
			get
			{
				return this.Variant as Action.EnergyGain;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x000265B6 File Offset: 0x000247B6
		[JsonIgnore]
		public Action.EnergyLoss EnergyLossVariant
		{
			get
			{
				return this.Variant as Action.EnergyLoss;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x000265C3 File Offset: 0x000247C3
		[JsonIgnore]
		public Action.EnergyTransfer EnergyTransferVariant
		{
			get
			{
				return this.Variant as Action.EnergyTransfer;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x000265D0 File Offset: 0x000247D0
		[JsonIgnore]
		public Action.CardMove CardMoveVariant
		{
			get
			{
				return this.Variant as Action.CardMove;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x000265DD File Offset: 0x000247DD
		[JsonIgnore]
		public Action.PileMove PileMoveVariant
		{
			get
			{
				return this.Variant as Action.PileMove;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x000265EA File Offset: 0x000247EA
		[JsonIgnore]
		public Action.CardDraw CardDrawVariant
		{
			get
			{
				return this.Variant as Action.CardDraw;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x000265F7 File Offset: 0x000247F7
		[JsonIgnore]
		public Action.CardDiscard CardDiscardVariant
		{
			get
			{
				return this.Variant as Action.CardDiscard;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x00026604 File Offset: 0x00024804
		[JsonIgnore]
		public Action.CardBanish CardBanishVariant
		{
			get
			{
				return this.Variant as Action.CardBanish;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x00026611 File Offset: 0x00024811
		[JsonIgnore]
		public Action.CardPlay CardPlayVariant
		{
			get
			{
				return this.Variant as Action.CardPlay;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0002661E File Offset: 0x0002481E
		[JsonIgnore]
		public Action.StatusReveal StatusRevealVariant
		{
			get
			{
				return this.Variant as Action.StatusReveal;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x0002662B File Offset: 0x0002482B
		[JsonIgnore]
		public Action.Attack AttackVariant
		{
			get
			{
				return this.Variant as Action.Attack;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x00026638 File Offset: 0x00024838
		[JsonIgnore]
		public Action.SkillCast SkillCastVariant
		{
			get
			{
				return this.Variant as Action.SkillCast;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x00026645 File Offset: 0x00024845
		[JsonIgnore]
		public Action.Healing HealingVariant
		{
			get
			{
				return this.Variant as Action.Healing;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x00026652 File Offset: 0x00024852
		[JsonIgnore]
		public Action.ShieldGain ShieldGainVariant
		{
			get
			{
				return this.Variant as Action.ShieldGain;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x0002665F File Offset: 0x0002485F
		[JsonIgnore]
		public Action.ShieldReduction ShieldReductionVariant
		{
			get
			{
				return this.Variant as Action.ShieldReduction;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0002666C File Offset: 0x0002486C
		[JsonIgnore]
		public Action.Summoning SummoningVariant
		{
			get
			{
				return this.Variant as Action.Summoning;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00026679 File Offset: 0x00024879
		[JsonIgnore]
		public Action.CardAddition CardAdditionVariant
		{
			get
			{
				return this.Variant as Action.CardAddition;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x00026686 File Offset: 0x00024886
		[JsonIgnore]
		public Action.CardRevelation CardRevelationVariant
		{
			get
			{
				return this.Variant as Action.CardRevelation;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x00026693 File Offset: 0x00024893
		[JsonIgnore]
		public Action.StatusCast StatusCastVariant
		{
			get
			{
				return this.Variant as Action.StatusCast;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x000266A0 File Offset: 0x000248A0
		[JsonIgnore]
		public Action.PowerCast PowerCastVariant
		{
			get
			{
				return this.Variant as Action.PowerCast;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x000266AD File Offset: 0x000248AD
		[JsonIgnore]
		public Action.Scry ScryVariant
		{
			get
			{
				return this.Variant as Action.Scry;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x000266BA File Offset: 0x000248BA
		[JsonIgnore]
		public Action.CurseCast CurseCastVariant
		{
			get
			{
				return this.Variant as Action.CurseCast;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000266C7 File Offset: 0x000248C7
		[JsonIgnore]
		public Action.StatusAddition StatusAdditionVariant
		{
			get
			{
				return this.Variant as Action.StatusAddition;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000266D4 File Offset: 0x000248D4
		[JsonIgnore]
		public Action.BloodMoonCurse BloodMoonCurseVariant
		{
			get
			{
				return this.Variant as Action.BloodMoonCurse;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x000266E1 File Offset: 0x000248E1
		[JsonIgnore]
		public Action.ApplyPoison ApplyPoisonVariant
		{
			get
			{
				return this.Variant as Action.ApplyPoison;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x000266EE File Offset: 0x000248EE
		[JsonIgnore]
		public Action.ApplyRage ApplyRageVariant
		{
			get
			{
				return this.Variant as Action.ApplyRage;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x000266FB File Offset: 0x000248FB
		[JsonIgnore]
		public Action.ChimeraAction ChimeraActionVariant
		{
			get
			{
				return this.Variant as Action.ChimeraAction;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00026708 File Offset: 0x00024908
		[JsonIgnore]
		public Action.Endgame EndgameVariant
		{
			get
			{
				return this.Variant as Action.Endgame;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x00026715 File Offset: 0x00024915
		[JsonIgnore]
		public Action.EndTurn EndTurnVariant
		{
			get
			{
				return this.Variant as Action.EndTurn;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00026722 File Offset: 0x00024922
		[JsonIgnore]
		public Action.UpdateChimeraIntents UpdateChimeraIntentsVariant
		{
			get
			{
				return this.Variant as Action.UpdateChimeraIntents;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x0002672F File Offset: 0x0002492F
		[JsonIgnore]
		public Action.ChangeChimeraWave ChangeChimeraWaveVariant
		{
			get
			{
				return this.Variant as Action.ChangeChimeraWave;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0002673C File Offset: 0x0002493C
		[JsonIgnore]
		public Action.DeadFighterCardTransform DeadFighterCardTransformVariant
		{
			get
			{
				return this.Variant as Action.DeadFighterCardTransform;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00026749 File Offset: 0x00024949
		[JsonIgnore]
		public Action.Cleanse CleanseVariant
		{
			get
			{
				return this.Variant as Action.Cleanse;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00026756 File Offset: 0x00024956
		[JsonIgnore]
		public Action.CardChange CardChangeVariant
		{
			get
			{
				return this.Variant as Action.CardChange;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x00026763 File Offset: 0x00024963
		[JsonIgnore]
		public Action.StartTurn StartTurnVariant
		{
			get
			{
				return this.Variant as Action.StartTurn;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x00026770 File Offset: 0x00024970
		[JsonIgnore]
		public Action.PlayerSecretRaw PlayerSecretRawVariant
		{
			get
			{
				return this.Variant as Action.PlayerSecretRaw;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x0002677D File Offset: 0x0002497D
		[JsonIgnore]
		public Action.LunarTribute LunarTributeVariant
		{
			get
			{
				return this.Variant as Action.LunarTribute;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0002678A File Offset: 0x0002498A
		[JsonIgnore]
		public Action.HpRemoval HpRemovalVariant
		{
			get
			{
				return this.Variant as Action.HpRemoval;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00026797 File Offset: 0x00024997
		[JsonIgnore]
		public Action.ApplyStatus ApplyStatusVariant
		{
			get
			{
				return this.Variant as Action.ApplyStatus;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x000267A4 File Offset: 0x000249A4
		[JsonIgnore]
		public Action.EnergyRemnantGain EnergyRemnantGainVariant
		{
			get
			{
				return this.Variant as Action.EnergyRemnantGain;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x000267B1 File Offset: 0x000249B1
		[JsonIgnore]
		public Action.EnergyRemnantLoss EnergyRemnantLossVariant
		{
			get
			{
				return this.Variant as Action.EnergyRemnantLoss;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x000267BE File Offset: 0x000249BE
		[JsonIgnore]
		public Action.StatusRemove StatusRemoveVariant
		{
			get
			{
				return this.Variant as Action.StatusRemove;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x000267CB File Offset: 0x000249CB
		[JsonIgnore]
		public Action.TargetHint TargetHintVariant
		{
			get
			{
				return this.Variant as Action.TargetHint;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x000267D8 File Offset: 0x000249D8
		[JsonIgnore]
		public Action.UpdateBattleState UpdateBattleStateVariant
		{
			get
			{
				return this.Variant as Action.UpdateBattleState;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x000267E5 File Offset: 0x000249E5
		[JsonIgnore]
		public Action.UpdateKeepableCards UpdateKeepableCardsVariant
		{
			get
			{
				return this.Variant as Action.UpdateKeepableCards;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x000267F2 File Offset: 0x000249F2
		[JsonIgnore]
		public Action.ExecuteAbility ExecuteAbilityVariant
		{
			get
			{
				return this.Variant as Action.ExecuteAbility;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x000267FF File Offset: 0x000249FF
		[JsonIgnore]
		public Action.UpdateMaxHp UpdateMaxHpVariant
		{
			get
			{
				return this.Variant as Action.UpdateMaxHp;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0002680C File Offset: 0x00024A0C
		[JsonIgnore]
		public Action.CommonChange CommonChangeVariant
		{
			get
			{
				return this.Variant as Action.CommonChange;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00026819 File Offset: 0x00024A19
		[JsonIgnore]
		public Action.SwapFighter SwapFighterVariant
		{
			get
			{
				return this.Variant as Action.SwapFighter;
			}
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00026826 File Offset: 0x00024A26
		public Action(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00026830 File Offset: 0x00024A30
		public Action(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new Action.Raw(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new Action.Damage(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new Action.EnergyGain(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new Action.EnergyLoss(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new Action.EnergyTransfer(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new Action.CardMove(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new Action.PileMove(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new Action.CardDraw(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new Action.CardDiscard(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new Action.CardBanish(this.Path.GetNested(9U));
				return;
			case 11U:
				this.Variant = new Action.CardPlay(this.Path.GetNested(11U));
				return;
			case 12U:
				this.Variant = new Action.StatusReveal(this.Path.GetNested(12U));
				return;
			case 13U:
				this.Variant = new Action.Attack(this.Path.GetNested(13U));
				return;
			case 14U:
				this.Variant = new Action.SkillCast(this.Path.GetNested(14U));
				return;
			case 15U:
				this.Variant = new Action.Healing(this.Path.GetNested(15U));
				return;
			case 16U:
				this.Variant = new Action.ShieldGain(this.Path.GetNested(16U));
				return;
			case 17U:
				this.Variant = new Action.ShieldReduction(this.Path.GetNested(17U));
				return;
			case 18U:
				this.Variant = new Action.Summoning(this.Path.GetNested(18U));
				return;
			case 19U:
				this.Variant = new Action.CardAddition(this.Path.GetNested(19U));
				return;
			case 20U:
				this.Variant = new Action.CardRevelation(this.Path.GetNested(20U));
				return;
			case 21U:
				this.Variant = new Action.StatusCast(this.Path.GetNested(21U));
				return;
			case 22U:
				this.Variant = new Action.PowerCast(this.Path.GetNested(22U));
				return;
			case 23U:
				this.Variant = new Action.Scry(this.Path.GetNested(23U));
				return;
			case 24U:
				this.Variant = new Action.CurseCast(this.Path.GetNested(24U));
				return;
			case 25U:
				this.Variant = new Action.StatusAddition(this.Path.GetNested(25U));
				return;
			case 26U:
				this.Variant = new Action.BloodMoonCurse(this.Path.GetNested(26U));
				return;
			case 27U:
				this.Variant = new Action.ApplyPoison(this.Path.GetNested(27U));
				return;
			case 28U:
				this.Variant = new Action.ApplyRage(this.Path.GetNested(28U));
				return;
			case 29U:
				this.Variant = new Action.ChimeraAction(this.Path.GetNested(29U));
				return;
			case 30U:
				this.Variant = new Action.Endgame(this.Path.GetNested(30U));
				return;
			case 31U:
				this.Variant = new Action.EndTurn(this.Path.GetNested(31U));
				return;
			case 32U:
				this.Variant = new Action.UpdateChimeraIntents(this.Path.GetNested(32U));
				return;
			case 33U:
				this.Variant = new Action.ChangeChimeraWave(this.Path.GetNested(33U));
				return;
			case 34U:
				this.Variant = new Action.DeadFighterCardTransform(this.Path.GetNested(34U));
				return;
			case 35U:
				this.Variant = new Action.Cleanse(this.Path.GetNested(35U));
				return;
			case 36U:
				this.Variant = new Action.CardChange(this.Path.GetNested(36U));
				return;
			case 37U:
				this.Variant = new Action.StartTurn(this.Path.GetNested(37U));
				return;
			case 38U:
				this.Variant = new Action.PlayerSecretRaw(this.Path.GetNested(38U));
				return;
			case 39U:
				this.Variant = new Action.LunarTribute(this.Path.GetNested(39U));
				return;
			case 40U:
				this.Variant = new Action.HpRemoval(this.Path.GetNested(40U));
				return;
			case 41U:
				this.Variant = new Action.ApplyStatus(this.Path.GetNested(41U));
				return;
			case 42U:
				this.Variant = new Action.EnergyRemnantGain(this.Path.GetNested(42U));
				return;
			case 43U:
				this.Variant = new Action.EnergyRemnantLoss(this.Path.GetNested(43U));
				return;
			case 44U:
				this.Variant = new Action.StatusRemove(this.Path.GetNested(44U));
				return;
			case 45U:
				this.Variant = new Action.TargetHint(this.Path.GetNested(45U));
				return;
			case 46U:
				this.Variant = new Action.UpdateBattleState(this.Path.GetNested(46U));
				return;
			case 47U:
				this.Variant = new Action.UpdateKeepableCards(this.Path.GetNested(47U));
				return;
			case 48U:
				this.Variant = new Action.ExecuteAbility(this.Path.GetNested(48U));
				return;
			case 49U:
				this.Variant = new Action.UpdateMaxHp(this.Path.GetNested(49U));
				return;
			case 50U:
				this.Variant = new Action.CommonChange(this.Path.GetNested(50U));
				return;
			case 51U:
				this.Variant = new Action.SwapFighter(this.Path.GetNested(51U));
				return;
			}
			this.Variant = new Action.Raw(this.Path.GetNested(0U));
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x00026E3E File Offset: 0x0002503E
		public static Action NewRaw(Path path = null)
		{
			return new Action(path, 0U);
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00026E47 File Offset: 0x00025047
		public static Action NewDamage(Path path = null)
		{
			return new Action(path, 1U);
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x00026E50 File Offset: 0x00025050
		public static Action NewEnergyGain(Path path = null)
		{
			return new Action(path, 2U);
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x00026E59 File Offset: 0x00025059
		public static Action NewEnergyLoss(Path path = null)
		{
			return new Action(path, 3U);
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x00026E62 File Offset: 0x00025062
		public static Action NewEnergyTransfer(Path path = null)
		{
			return new Action(path, 4U);
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x00026E6B File Offset: 0x0002506B
		public static Action NewCardMove(Path path = null)
		{
			return new Action(path, 5U);
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00026E74 File Offset: 0x00025074
		public static Action NewPileMove(Path path = null)
		{
			return new Action(path, 6U);
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00026E7D File Offset: 0x0002507D
		public static Action NewCardDraw(Path path = null)
		{
			return new Action(path, 7U);
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00026E86 File Offset: 0x00025086
		public static Action NewCardDiscard(Path path = null)
		{
			return new Action(path, 8U);
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x00026E8F File Offset: 0x0002508F
		public static Action NewCardBanish(Path path = null)
		{
			return new Action(path, 9U);
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x00026E99 File Offset: 0x00025099
		public static Action NewCardPlay(Path path = null)
		{
			return new Action(path, 11U);
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00026EA3 File Offset: 0x000250A3
		public static Action NewStatusReveal(Path path = null)
		{
			return new Action(path, 12U);
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x00026EAD File Offset: 0x000250AD
		public static Action NewAttack(Path path = null)
		{
			return new Action(path, 13U);
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00026EB7 File Offset: 0x000250B7
		public static Action NewSkillCast(Path path = null)
		{
			return new Action(path, 14U);
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00026EC1 File Offset: 0x000250C1
		public static Action NewHealing(Path path = null)
		{
			return new Action(path, 15U);
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00026ECB File Offset: 0x000250CB
		public static Action NewShieldGain(Path path = null)
		{
			return new Action(path, 16U);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00026ED5 File Offset: 0x000250D5
		public static Action NewShieldReduction(Path path = null)
		{
			return new Action(path, 17U);
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x00026EDF File Offset: 0x000250DF
		public static Action NewSummoning(Path path = null)
		{
			return new Action(path, 18U);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x00026EE9 File Offset: 0x000250E9
		public static Action NewCardAddition(Path path = null)
		{
			return new Action(path, 19U);
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x00026EF3 File Offset: 0x000250F3
		public static Action NewCardRevelation(Path path = null)
		{
			return new Action(path, 20U);
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x00026EFD File Offset: 0x000250FD
		public static Action NewStatusCast(Path path = null)
		{
			return new Action(path, 21U);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00026F07 File Offset: 0x00025107
		public static Action NewPowerCast(Path path = null)
		{
			return new Action(path, 22U);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x00026F11 File Offset: 0x00025111
		public static Action NewScry(Path path = null)
		{
			return new Action(path, 23U);
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00026F1B File Offset: 0x0002511B
		public static Action NewCurseCast(Path path = null)
		{
			return new Action(path, 24U);
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x00026F25 File Offset: 0x00025125
		public static Action NewStatusAddition(Path path = null)
		{
			return new Action(path, 25U);
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x00026F2F File Offset: 0x0002512F
		public static Action NewBloodMoonCurse(Path path = null)
		{
			return new Action(path, 26U);
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00026F39 File Offset: 0x00025139
		public static Action NewApplyPoison(Path path = null)
		{
			return new Action(path, 27U);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00026F43 File Offset: 0x00025143
		public static Action NewApplyRage(Path path = null)
		{
			return new Action(path, 28U);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00026F4D File Offset: 0x0002514D
		public static Action NewChimeraAction(Path path = null)
		{
			return new Action(path, 29U);
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00026F57 File Offset: 0x00025157
		public static Action NewEndgame(Path path = null)
		{
			return new Action(path, 30U);
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x00026F61 File Offset: 0x00025161
		public static Action NewEndTurn(Path path = null)
		{
			return new Action(path, 31U);
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00026F6B File Offset: 0x0002516B
		public static Action NewUpdateChimeraIntents(Path path = null)
		{
			return new Action(path, 32U);
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x00026F75 File Offset: 0x00025175
		public static Action NewChangeChimeraWave(Path path = null)
		{
			return new Action(path, 33U);
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00026F7F File Offset: 0x0002517F
		public static Action NewDeadFighterCardTransform(Path path = null)
		{
			return new Action(path, 34U);
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x00026F89 File Offset: 0x00025189
		public static Action NewCleanse(Path path = null)
		{
			return new Action(path, 35U);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00026F93 File Offset: 0x00025193
		public static Action NewCardChange(Path path = null)
		{
			return new Action(path, 36U);
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00026F9D File Offset: 0x0002519D
		public static Action NewStartTurn(Path path = null)
		{
			return new Action(path, 37U);
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00026FA7 File Offset: 0x000251A7
		public static Action NewPlayerSecretRaw(Path path = null)
		{
			return new Action(path, 38U);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00026FB1 File Offset: 0x000251B1
		public static Action NewLunarTribute(Path path = null)
		{
			return new Action(path, 39U);
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x00026FBB File Offset: 0x000251BB
		public static Action NewHpRemoval(Path path = null)
		{
			return new Action(path, 40U);
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00026FC5 File Offset: 0x000251C5
		public static Action NewApplyStatus(Path path = null)
		{
			return new Action(path, 41U);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x00026FCF File Offset: 0x000251CF
		public static Action NewEnergyRemnantGain(Path path = null)
		{
			return new Action(path, 42U);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00026FD9 File Offset: 0x000251D9
		public static Action NewEnergyRemnantLoss(Path path = null)
		{
			return new Action(path, 43U);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00026FE3 File Offset: 0x000251E3
		public static Action NewStatusRemove(Path path = null)
		{
			return new Action(path, 44U);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x00026FED File Offset: 0x000251ED
		public static Action NewTargetHint(Path path = null)
		{
			return new Action(path, 45U);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x00026FF7 File Offset: 0x000251F7
		public static Action NewUpdateBattleState(Path path = null)
		{
			return new Action(path, 46U);
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00027001 File Offset: 0x00025201
		public static Action NewUpdateKeepableCards(Path path = null)
		{
			return new Action(path, 47U);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0002700B File Offset: 0x0002520B
		public static Action NewExecuteAbility(Path path = null)
		{
			return new Action(path, 48U);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00027015 File Offset: 0x00025215
		public static Action NewUpdateMaxHp(Path path = null)
		{
			return new Action(path, 49U);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x0002701F File Offset: 0x0002521F
		public static Action NewCommonChange(Path path = null)
		{
			return new Action(path, 50U);
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00027029 File Offset: 0x00025229
		public static Action NewSwapFighter(Path path = null)
		{
			return new Action(path, 51U);
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000E92 RID: 3730 RVA: 0x00027034 File Offset: 0x00025234
		// (remove) Token: 0x06000E93 RID: 3731 RVA: 0x00027068 File Offset: 0x00025268
		public static event EventHandler<VariantUpdateEventArgs<Action>> OnUpdate;

		// Token: 0x06000E94 RID: 3732 RVA: 0x0002709B File Offset: 0x0002529B
		public static void ClearUpdateHandlers()
		{
			Action.OnUpdate = null;
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x000270A3 File Offset: 0x000252A3
		public static Action Deserialize(IReader reader, Path path = null)
		{
			Action action = new Action(path);
			action.Replace(reader, false);
			return action;
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x000270B4 File Offset: 0x000252B4
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			case 6U:
				return new WireType?(WireType.Sized);
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			case 11U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			case 13U:
				return new WireType?(WireType.Sized);
			case 14U:
				return new WireType?(WireType.Sized);
			case 15U:
				return new WireType?(WireType.Sized);
			case 16U:
				return new WireType?(WireType.Sized);
			case 17U:
				return new WireType?(WireType.Sized);
			case 18U:
				return new WireType?(WireType.Sized);
			case 19U:
				return new WireType?(WireType.Sized);
			case 20U:
				return new WireType?(WireType.Sized);
			case 21U:
				return new WireType?(WireType.Sized);
			case 22U:
				return new WireType?(WireType.Sized);
			case 23U:
				return new WireType?(WireType.Sized);
			case 24U:
				return new WireType?(WireType.Sized);
			case 25U:
				return new WireType?(WireType.Sized);
			case 26U:
				return new WireType?(WireType.Sized);
			case 27U:
				return new WireType?(WireType.Sized);
			case 28U:
				return new WireType?(WireType.Sized);
			case 29U:
				return new WireType?(WireType.Sized);
			case 30U:
				return new WireType?(WireType.Sized);
			case 31U:
				return new WireType?(WireType.Sized);
			case 32U:
				return new WireType?(WireType.Sized);
			case 33U:
				return new WireType?(WireType.Sized);
			case 34U:
				return new WireType?(WireType.Sized);
			case 35U:
				return new WireType?(WireType.Sized);
			case 36U:
				return new WireType?(WireType.Sized);
			case 37U:
				return new WireType?(WireType.Sized);
			case 38U:
				return new WireType?(WireType.Sized);
			case 39U:
				return new WireType?(WireType.Sized);
			case 40U:
				return new WireType?(WireType.Sized);
			case 41U:
				return new WireType?(WireType.Sized);
			case 42U:
				return new WireType?(WireType.Sized);
			case 43U:
				return new WireType?(WireType.Sized);
			case 44U:
				return new WireType?(WireType.Sized);
			case 45U:
				return new WireType?(WireType.Sized);
			case 46U:
				return new WireType?(WireType.Sized);
			case 47U:
				return new WireType?(WireType.Sized);
			case 48U:
				return new WireType?(WireType.Sized);
			case 49U:
				return new WireType?(WireType.Sized);
			case 50U:
				return new WireType?(WireType.Sized);
			case 51U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x0002730A File Offset: 0x0002550A
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00027320 File Offset: 0x00025520
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, Action.Raw.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, Action.Damage.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, Action.EnergyGain.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, Action.EnergyLoss.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, Action.EnergyTransfer.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, Action.CardMove.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, Action.PileMove.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, Action.CardDraw.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, Action.CardDiscard.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, Action.CardBanish.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, Action.CardPlay.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, Action.StatusReveal.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			case 13U:
				this.UpdateAndNotify(13U, Action.Attack.Deserialize(reader, this.Path.GetNested(13U)), shouldNotify);
				return;
			case 14U:
				this.UpdateAndNotify(14U, Action.SkillCast.Deserialize(reader, this.Path.GetNested(14U)), shouldNotify);
				return;
			case 15U:
				this.UpdateAndNotify(15U, Action.Healing.Deserialize(reader, this.Path.GetNested(15U)), shouldNotify);
				return;
			case 16U:
				this.UpdateAndNotify(16U, Action.ShieldGain.Deserialize(reader, this.Path.GetNested(16U)), shouldNotify);
				return;
			case 17U:
				this.UpdateAndNotify(17U, Action.ShieldReduction.Deserialize(reader, this.Path.GetNested(17U)), shouldNotify);
				return;
			case 18U:
				this.UpdateAndNotify(18U, Action.Summoning.Deserialize(reader, this.Path.GetNested(18U)), shouldNotify);
				return;
			case 19U:
				this.UpdateAndNotify(19U, Action.CardAddition.Deserialize(reader, this.Path.GetNested(19U)), shouldNotify);
				return;
			case 20U:
				this.UpdateAndNotify(20U, Action.CardRevelation.Deserialize(reader, this.Path.GetNested(20U)), shouldNotify);
				return;
			case 21U:
				this.UpdateAndNotify(21U, Action.StatusCast.Deserialize(reader, this.Path.GetNested(21U)), shouldNotify);
				return;
			case 22U:
				this.UpdateAndNotify(22U, Action.PowerCast.Deserialize(reader, this.Path.GetNested(22U)), shouldNotify);
				return;
			case 23U:
				this.UpdateAndNotify(23U, Action.Scry.Deserialize(reader, this.Path.GetNested(23U)), shouldNotify);
				return;
			case 24U:
				this.UpdateAndNotify(24U, Action.CurseCast.Deserialize(reader, this.Path.GetNested(24U)), shouldNotify);
				return;
			case 25U:
				this.UpdateAndNotify(25U, Action.StatusAddition.Deserialize(reader, this.Path.GetNested(25U)), shouldNotify);
				return;
			case 26U:
				this.UpdateAndNotify(26U, Action.BloodMoonCurse.Deserialize(reader, this.Path.GetNested(26U)), shouldNotify);
				return;
			case 27U:
				this.UpdateAndNotify(27U, Action.ApplyPoison.Deserialize(reader, this.Path.GetNested(27U)), shouldNotify);
				return;
			case 28U:
				this.UpdateAndNotify(28U, Action.ApplyRage.Deserialize(reader, this.Path.GetNested(28U)), shouldNotify);
				return;
			case 29U:
				this.UpdateAndNotify(29U, Action.ChimeraAction.Deserialize(reader, this.Path.GetNested(29U)), shouldNotify);
				return;
			case 30U:
				this.UpdateAndNotify(30U, Action.Endgame.Deserialize(reader, this.Path.GetNested(30U)), shouldNotify);
				return;
			case 31U:
				this.UpdateAndNotify(31U, Action.EndTurn.Deserialize(reader, this.Path.GetNested(31U)), shouldNotify);
				return;
			case 32U:
				this.UpdateAndNotify(32U, Action.UpdateChimeraIntents.Deserialize(reader, this.Path.GetNested(32U)), shouldNotify);
				return;
			case 33U:
				this.UpdateAndNotify(33U, Action.ChangeChimeraWave.Deserialize(reader, this.Path.GetNested(33U)), shouldNotify);
				return;
			case 34U:
				this.UpdateAndNotify(34U, Action.DeadFighterCardTransform.Deserialize(reader, this.Path.GetNested(34U)), shouldNotify);
				return;
			case 35U:
				this.UpdateAndNotify(35U, Action.Cleanse.Deserialize(reader, this.Path.GetNested(35U)), shouldNotify);
				return;
			case 36U:
				this.UpdateAndNotify(36U, Action.CardChange.Deserialize(reader, this.Path.GetNested(36U)), shouldNotify);
				return;
			case 37U:
				this.UpdateAndNotify(37U, Action.StartTurn.Deserialize(reader, this.Path.GetNested(37U)), shouldNotify);
				return;
			case 38U:
				this.UpdateAndNotify(38U, Action.PlayerSecretRaw.Deserialize(reader, this.Path.GetNested(38U)), shouldNotify);
				return;
			case 39U:
				this.UpdateAndNotify(39U, Action.LunarTribute.Deserialize(reader, this.Path.GetNested(39U)), shouldNotify);
				return;
			case 40U:
				this.UpdateAndNotify(40U, Action.HpRemoval.Deserialize(reader, this.Path.GetNested(40U)), shouldNotify);
				return;
			case 41U:
				this.UpdateAndNotify(41U, Action.ApplyStatus.Deserialize(reader, this.Path.GetNested(41U)), shouldNotify);
				return;
			case 42U:
				this.UpdateAndNotify(42U, Action.EnergyRemnantGain.Deserialize(reader, this.Path.GetNested(42U)), shouldNotify);
				return;
			case 43U:
				this.UpdateAndNotify(43U, Action.EnergyRemnantLoss.Deserialize(reader, this.Path.GetNested(43U)), shouldNotify);
				return;
			case 44U:
				this.UpdateAndNotify(44U, Action.StatusRemove.Deserialize(reader, this.Path.GetNested(44U)), shouldNotify);
				return;
			case 45U:
				this.UpdateAndNotify(45U, Action.TargetHint.Deserialize(reader, this.Path.GetNested(45U)), shouldNotify);
				return;
			case 46U:
				this.UpdateAndNotify(46U, Action.UpdateBattleState.Deserialize(reader, this.Path.GetNested(46U)), shouldNotify);
				return;
			case 47U:
				this.UpdateAndNotify(47U, Action.UpdateKeepableCards.Deserialize(reader, this.Path.GetNested(47U)), shouldNotify);
				return;
			case 48U:
				this.UpdateAndNotify(48U, Action.ExecuteAbility.Deserialize(reader, this.Path.GetNested(48U)), shouldNotify);
				return;
			case 49U:
				this.UpdateAndNotify(49U, Action.UpdateMaxHp.Deserialize(reader, this.Path.GetNested(49U)), shouldNotify);
				return;
			case 50U:
				this.UpdateAndNotify(50U, Action.CommonChange.Deserialize(reader, this.Path.GetNested(50U)), shouldNotify);
				return;
			case 51U:
				this.UpdateAndNotify(51U, Action.SwapFighter.Deserialize(reader, this.Path.GetNested(51U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x000279F8 File Offset: 0x00025BF8
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<Action> e = new VariantUpdateEventArgs<Action>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<Action>> onUpdate = Action.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x040007EE RID: 2030
		[JsonIgnore]
		public new ActionMessage ActionMessage;

		// Token: 0x040007EF RID: 2031
		[JsonIgnore]
		public new uint MessageIndex;

		// Token: 0x040007F0 RID: 2032
		[JsonIgnore]
		public new int ActionIndex;

		// Token: 0x040007F1 RID: 2033
		public const uint RawTag = 0U;

		// Token: 0x040007F2 RID: 2034
		public const uint DamageTag = 1U;

		// Token: 0x040007F3 RID: 2035
		public const uint EnergyGainTag = 2U;

		// Token: 0x040007F4 RID: 2036
		public const uint EnergyLossTag = 3U;

		// Token: 0x040007F5 RID: 2037
		public const uint EnergyTransferTag = 4U;

		// Token: 0x040007F6 RID: 2038
		public const uint CardMoveTag = 5U;

		// Token: 0x040007F7 RID: 2039
		public const uint PileMoveTag = 6U;

		// Token: 0x040007F8 RID: 2040
		public const uint CardDrawTag = 7U;

		// Token: 0x040007F9 RID: 2041
		public const uint CardDiscardTag = 8U;

		// Token: 0x040007FA RID: 2042
		public const uint CardBanishTag = 9U;

		// Token: 0x040007FB RID: 2043
		public const uint CardPlayTag = 11U;

		// Token: 0x040007FC RID: 2044
		public const uint StatusRevealTag = 12U;

		// Token: 0x040007FD RID: 2045
		public const uint AttackTag = 13U;

		// Token: 0x040007FE RID: 2046
		public const uint SkillCastTag = 14U;

		// Token: 0x040007FF RID: 2047
		public const uint HealingTag = 15U;

		// Token: 0x04000800 RID: 2048
		public const uint ShieldGainTag = 16U;

		// Token: 0x04000801 RID: 2049
		public const uint ShieldReductionTag = 17U;

		// Token: 0x04000802 RID: 2050
		public const uint SummoningTag = 18U;

		// Token: 0x04000803 RID: 2051
		public const uint CardAdditionTag = 19U;

		// Token: 0x04000804 RID: 2052
		public const uint CardRevelationTag = 20U;

		// Token: 0x04000805 RID: 2053
		public const uint StatusCastTag = 21U;

		// Token: 0x04000806 RID: 2054
		public const uint PowerCastTag = 22U;

		// Token: 0x04000807 RID: 2055
		public const uint ScryTag = 23U;

		// Token: 0x04000808 RID: 2056
		public const uint CurseCastTag = 24U;

		// Token: 0x04000809 RID: 2057
		public const uint StatusAdditionTag = 25U;

		// Token: 0x0400080A RID: 2058
		public const uint BloodMoonCurseTag = 26U;

		// Token: 0x0400080B RID: 2059
		public const uint ApplyPoisonTag = 27U;

		// Token: 0x0400080C RID: 2060
		public const uint ApplyRageTag = 28U;

		// Token: 0x0400080D RID: 2061
		public const uint ChimeraActionTag = 29U;

		// Token: 0x0400080E RID: 2062
		public const uint EndgameTag = 30U;

		// Token: 0x0400080F RID: 2063
		public const uint EndTurnTag = 31U;

		// Token: 0x04000810 RID: 2064
		public const uint UpdateChimeraIntentsTag = 32U;

		// Token: 0x04000811 RID: 2065
		public const uint ChangeChimeraWaveTag = 33U;

		// Token: 0x04000812 RID: 2066
		public const uint DeadFighterCardTransformTag = 34U;

		// Token: 0x04000813 RID: 2067
		public const uint CleanseTag = 35U;

		// Token: 0x04000814 RID: 2068
		public const uint CardChangeTag = 36U;

		// Token: 0x04000815 RID: 2069
		public const uint StartTurnTag = 37U;

		// Token: 0x04000816 RID: 2070
		public const uint PlayerSecretRawTag = 38U;

		// Token: 0x04000817 RID: 2071
		public const uint LunarTributeTag = 39U;

		// Token: 0x04000818 RID: 2072
		public const uint HpRemovalTag = 40U;

		// Token: 0x04000819 RID: 2073
		public const uint ApplyStatusTag = 41U;

		// Token: 0x0400081A RID: 2074
		public const uint EnergyRemnantGainTag = 42U;

		// Token: 0x0400081B RID: 2075
		public const uint EnergyRemnantLossTag = 43U;

		// Token: 0x0400081C RID: 2076
		public const uint StatusRemoveTag = 44U;

		// Token: 0x0400081D RID: 2077
		public const uint TargetHintTag = 45U;

		// Token: 0x0400081E RID: 2078
		public const uint UpdateBattleStateTag = 46U;

		// Token: 0x0400081F RID: 2079
		public const uint UpdateKeepableCardsTag = 47U;

		// Token: 0x04000820 RID: 2080
		public const uint ExecuteAbilityTag = 48U;

		// Token: 0x04000821 RID: 2081
		public const uint UpdateMaxHpTag = 49U;

		// Token: 0x04000822 RID: 2082
		public const uint CommonChangeTag = 50U;

		// Token: 0x04000823 RID: 2083
		public const uint SwapFighterTag = 51U;

		// Token: 0x02000219 RID: 537
		public class DynamicAction : IAction, IState
		{
			// Token: 0x170004E7 RID: 1255
			// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00027A3D File Offset: 0x00025C3D
			public Path Path { get; }

			// Token: 0x170004E8 RID: 1256
			// (get) Token: 0x06000E9E RID: 3742 RVA: 0x00027A45 File Offset: 0x00025C45
			// (set) Token: 0x06000E9F RID: 3743 RVA: 0x00027A4D File Offset: 0x00025C4D
			public Vector<Action> Actions1 { get; private set; } = new Vector<Action>(null, null);

			// Token: 0x170004E9 RID: 1257
			// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x00027A56 File Offset: 0x00025C56
			// (set) Token: 0x06000EA1 RID: 3745 RVA: 0x00027A5E File Offset: 0x00025C5E
			public Vector<Action> Actions2 { get; private set; } = new Vector<Action>(null, null);

			// Token: 0x170004EA RID: 1258
			// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x00027A67 File Offset: 0x00025C67
			// (set) Token: 0x06000EA3 RID: 3747 RVA: 0x00027A6F File Offset: 0x00025C6F
			public Vector<Action> Actions3 { get; private set; } = new Vector<Action>(null, null);

			// Token: 0x170004EB RID: 1259
			// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x00027A78 File Offset: 0x00025C78
			// (set) Token: 0x06000EA5 RID: 3749 RVA: 0x00027A80 File Offset: 0x00025C80
			public Vector<Action> Actions4 { get; private set; } = new Vector<Action>(null, null);

			// Token: 0x170004EC RID: 1260
			// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x00027A89 File Offset: 0x00025C89
			// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x00027A91 File Offset: 0x00025C91
			public Vector<Action> Actions5 { get; private set; } = new Vector<Action>(null, null);

			// Token: 0x170004ED RID: 1261
			// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x00027A9A File Offset: 0x00025C9A
			// (set) Token: 0x06000EA9 RID: 3753 RVA: 0x00027AA2 File Offset: 0x00025CA2
			public DynamicActionInfo Info { get; set; }

			// Token: 0x06000EAA RID: 3754 RVA: 0x00027AAC File Offset: 0x00025CAC
			internal DynamicAction(DynamicActionInfo info, Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Info = info;
				if (info.actions1Tag >= 0)
				{
					this.Actions1 = new Vector<Action>(this.Path.GetNested((uint)info.actions1Tag), null);
				}
				if (info.actions2Tag >= 0)
				{
					this.Actions2 = new Vector<Action>(this.Path.GetNested((uint)info.actions2Tag), null);
				}
				if (info.actions3Tag >= 0)
				{
					this.Actions3 = new Vector<Action>(this.Path.GetNested((uint)info.actions3Tag), null);
				}
				if (info.actions4Tag >= 0)
				{
					this.Actions4 = new Vector<Action>(this.Path.GetNested((uint)info.actions4Tag), null);
				}
				if (info.actions5Tag >= 0)
				{
					this.Actions5 = new Vector<Action>(this.Path.GetNested((uint)info.actions5Tag), null);
				}
			}

			// Token: 0x1400001E RID: 30
			// (add) Token: 0x06000EAB RID: 3755 RVA: 0x00027BD8 File Offset: 0x00025DD8
			// (remove) Token: 0x06000EAC RID: 3756 RVA: 0x00027C0C File Offset: 0x00025E0C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.DynamicAction>> OnActions1Update;

			// Token: 0x1400001F RID: 31
			// (add) Token: 0x06000EAD RID: 3757 RVA: 0x00027C40 File Offset: 0x00025E40
			// (remove) Token: 0x06000EAE RID: 3758 RVA: 0x00027C74 File Offset: 0x00025E74
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.DynamicAction>> OnActions2Update;

			// Token: 0x14000020 RID: 32
			// (add) Token: 0x06000EAF RID: 3759 RVA: 0x00027CA8 File Offset: 0x00025EA8
			// (remove) Token: 0x06000EB0 RID: 3760 RVA: 0x00027CDC File Offset: 0x00025EDC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.DynamicAction>> OnActions3Update;

			// Token: 0x14000021 RID: 33
			// (add) Token: 0x06000EB1 RID: 3761 RVA: 0x00027D10 File Offset: 0x00025F10
			// (remove) Token: 0x06000EB2 RID: 3762 RVA: 0x00027D44 File Offset: 0x00025F44
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.DynamicAction>> OnActions4Update;

			// Token: 0x14000022 RID: 34
			// (add) Token: 0x06000EB3 RID: 3763 RVA: 0x00027D78 File Offset: 0x00025F78
			// (remove) Token: 0x06000EB4 RID: 3764 RVA: 0x00027DAC File Offset: 0x00025FAC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.DynamicAction>> OnActions5Update;

			// Token: 0x06000EB5 RID: 3765 RVA: 0x00027DDF File Offset: 0x00025FDF
			internal static Action.DynamicAction Deserialize(DynamicActionInfo info, IReader reader, Path path = null)
			{
				Action.DynamicAction dynamicAction = new Action.DynamicAction(info, path);
				dynamicAction.Replace(reader, false);
				return dynamicAction;
			}

			// Token: 0x06000EB6 RID: 3766 RVA: 0x00027DF0 File Offset: 0x00025FF0
			public WireType? GetWireType(uint tag)
			{
				if (!this.Info.wireTypes.ContainsKey(tag))
				{
					return null;
				}
				return new WireType?(this.Info.wireTypes[tag]);
			}

			// Token: 0x06000EB7 RID: 3767 RVA: 0x00027E30 File Offset: 0x00026030
			public IState GetNested(uint tag)
			{
				if ((ulong)tag == (ulong)((long)this.Info.actions1Tag))
				{
					return this.Actions1;
				}
				if ((ulong)tag == (ulong)((long)this.Info.actions2Tag))
				{
					return this.Actions2;
				}
				if ((ulong)tag == (ulong)((long)this.Info.actions3Tag))
				{
					return this.Actions3;
				}
				if ((ulong)tag == (ulong)((long)this.Info.actions4Tag))
				{
					return this.Actions4;
				}
				if ((ulong)tag == (ulong)((long)this.Info.actions5Tag))
				{
					return this.Actions5;
				}
				return null;
			}

			// Token: 0x06000EB8 RID: 3768 RVA: 0x00027EB4 File Offset: 0x000260B4
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if ((ulong)tag == (ulong)((long)this.Info.actions1Tag))
				{
					this.Actions1 = this.MaybeNotify<Vector<Action>>(tag, Vector<Action>.Deserialize(reader, this.Path.GetNested(tag)), this.Actions1, Action.DynamicAction.OnActions1Update, shouldNotify);
					return;
				}
				if ((ulong)tag == (ulong)((long)this.Info.actions2Tag))
				{
					this.Actions2 = this.MaybeNotify<Vector<Action>>(tag, Vector<Action>.Deserialize(reader, this.Path.GetNested(tag)), this.Actions2, Action.DynamicAction.OnActions2Update, shouldNotify);
					return;
				}
				if ((ulong)tag == (ulong)((long)this.Info.actions3Tag))
				{
					this.Actions3 = this.MaybeNotify<Vector<Action>>(tag, Vector<Action>.Deserialize(reader, this.Path.GetNested(tag)), this.Actions3, Action.DynamicAction.OnActions3Update, shouldNotify);
					return;
				}
				if ((ulong)tag == (ulong)((long)this.Info.actions4Tag))
				{
					this.Actions4 = this.MaybeNotify<Vector<Action>>(tag, Vector<Action>.Deserialize(reader, this.Path.GetNested(tag)), this.Actions4, Action.DynamicAction.OnActions4Update, shouldNotify);
					return;
				}
				if ((ulong)tag == (ulong)((long)this.Info.actions5Tag))
				{
					this.Actions5 = this.MaybeNotify<Vector<Action>>(tag, Vector<Action>.Deserialize(reader, this.Path.GetNested(tag)), this.Actions5, Action.DynamicAction.OnActions5Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06000EB9 RID: 3769 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000EBA RID: 3770 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000EBB RID: 3771 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000EBC RID: 3772 RVA: 0x00027FFC File Offset: 0x000261FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.DynamicAction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.DynamicAction> e = new FieldUpdateEventArgs<TValue, Action.DynamicAction>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200021A RID: 538
		public sealed class Attack : IAction, IState
		{
			// Token: 0x170004EE RID: 1262
			// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00028028 File Offset: 0x00026228
			[JsonIgnore]
			public string cardUniqueId
			{
				get
				{
					if (this.CardId.IsSome)
					{
						return this.CardId.ValueOrDefault.ToString();
					}
					return string.Empty;
				}
			}

			// Token: 0x170004EF RID: 1263
			// (get) Token: 0x06000EBE RID: 3774 RVA: 0x0002805B File Offset: 0x0002625B
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170004F0 RID: 1264
			// (get) Token: 0x06000EBF RID: 3775 RVA: 0x00028063 File Offset: 0x00026263
			// (set) Token: 0x06000EC0 RID: 3776 RVA: 0x0002806B File Offset: 0x0002626B
			public uint AttackerIndex { get; set; }

			// Token: 0x170004F1 RID: 1265
			// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x00028074 File Offset: 0x00026274
			// (set) Token: 0x06000EC2 RID: 3778 RVA: 0x0002807C File Offset: 0x0002627C
			public Option<uint> CardId { get; set; }

			// Token: 0x170004F2 RID: 1266
			// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x00028085 File Offset: 0x00026285
			// (set) Token: 0x06000EC4 RID: 3780 RVA: 0x0002808D File Offset: 0x0002628D
			public Vector<Action> BeforeAllAttacks { get; set; }

			// Token: 0x170004F3 RID: 1267
			// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00028096 File Offset: 0x00026296
			// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x0002809E File Offset: 0x0002629E
			public bool IsBlocked { get; set; }

			// Token: 0x170004F4 RID: 1268
			// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x000280A7 File Offset: 0x000262A7
			// (set) Token: 0x06000EC8 RID: 3784 RVA: 0x000280AF File Offset: 0x000262AF
			public Vector<SingleAttack> Attacks { get; set; }

			// Token: 0x170004F5 RID: 1269
			// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x000280B8 File Offset: 0x000262B8
			// (set) Token: 0x06000ECA RID: 3786 RVA: 0x000280C0 File Offset: 0x000262C0
			public Vector<Action> AfterAllAttacks { get; set; }

			// Token: 0x06000ECB RID: 3787 RVA: 0x000280C9 File Offset: 0x000262C9
			public Attack() : this(null)
			{
			}

			// Token: 0x06000ECC RID: 3788 RVA: 0x000280D4 File Offset: 0x000262D4
			internal Attack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.CardId = new Option<uint>(this.Path.GetNested(1U));
				this.BeforeAllAttacks = new Vector<Action>(this.Path.GetNested(2U), null);
				this.Attacks = new Vector<SingleAttack>(this.Path.GetNested(4U), null);
				this.AfterAllAttacks = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x14000023 RID: 35
			// (add) Token: 0x06000ECD RID: 3789 RVA: 0x00028158 File Offset: 0x00026358
			// (remove) Token: 0x06000ECE RID: 3790 RVA: 0x0002818C File Offset: 0x0002638C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Attack>> OnAttackerIndexUpdate;

			// Token: 0x14000024 RID: 36
			// (add) Token: 0x06000ECF RID: 3791 RVA: 0x000281C0 File Offset: 0x000263C0
			// (remove) Token: 0x06000ED0 RID: 3792 RVA: 0x000281F4 File Offset: 0x000263F4
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.Attack>> OnCardIdUpdate;

			// Token: 0x14000025 RID: 37
			// (add) Token: 0x06000ED1 RID: 3793 RVA: 0x00028228 File Offset: 0x00026428
			// (remove) Token: 0x06000ED2 RID: 3794 RVA: 0x0002825C File Offset: 0x0002645C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Attack>> OnBeforeAllAttacksUpdate;

			// Token: 0x14000026 RID: 38
			// (add) Token: 0x06000ED3 RID: 3795 RVA: 0x00028290 File Offset: 0x00026490
			// (remove) Token: 0x06000ED4 RID: 3796 RVA: 0x000282C4 File Offset: 0x000264C4
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.Attack>> OnIsBlockedUpdate;

			// Token: 0x14000027 RID: 39
			// (add) Token: 0x06000ED5 RID: 3797 RVA: 0x000282F8 File Offset: 0x000264F8
			// (remove) Token: 0x06000ED6 RID: 3798 RVA: 0x0002832C File Offset: 0x0002652C
			public static event EventHandler<FieldUpdateEventArgs<Vector<SingleAttack>, Action.Attack>> OnAttacksUpdate;

			// Token: 0x14000028 RID: 40
			// (add) Token: 0x06000ED7 RID: 3799 RVA: 0x00028360 File Offset: 0x00026560
			// (remove) Token: 0x06000ED8 RID: 3800 RVA: 0x00028394 File Offset: 0x00026594
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Attack>> OnAfterAllAttacksUpdate;

			// Token: 0x06000ED9 RID: 3801 RVA: 0x000283C7 File Offset: 0x000265C7
			public static void ClearAttackerIndexUpdateHandlers()
			{
				Action.Attack.OnAttackerIndexUpdate = null;
			}

			// Token: 0x06000EDA RID: 3802 RVA: 0x000283CF File Offset: 0x000265CF
			public static void ClearCardIdUpdateHandlers()
			{
				Action.Attack.OnCardIdUpdate = null;
			}

			// Token: 0x06000EDB RID: 3803 RVA: 0x000283D7 File Offset: 0x000265D7
			public static void ClearBeforeAllAttacksUpdateHandlers()
			{
				Action.Attack.OnBeforeAllAttacksUpdate = null;
			}

			// Token: 0x06000EDC RID: 3804 RVA: 0x000283DF File Offset: 0x000265DF
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.Attack.OnIsBlockedUpdate = null;
			}

			// Token: 0x06000EDD RID: 3805 RVA: 0x000283E7 File Offset: 0x000265E7
			public static void ClearAttacksUpdateHandlers()
			{
				Action.Attack.OnAttacksUpdate = null;
			}

			// Token: 0x06000EDE RID: 3806 RVA: 0x000283EF File Offset: 0x000265EF
			public static void ClearAfterAllAttacksUpdateHandlers()
			{
				Action.Attack.OnAfterAllAttacksUpdate = null;
			}

			// Token: 0x06000EDF RID: 3807 RVA: 0x000283F7 File Offset: 0x000265F7
			public static void ClearUpdateHandlers()
			{
				Action.Attack.OnAttackerIndexUpdate = null;
				Action.Attack.OnCardIdUpdate = null;
				Action.Attack.OnBeforeAllAttacksUpdate = null;
				Action.Attack.OnIsBlockedUpdate = null;
				Action.Attack.OnAttacksUpdate = null;
				Action.Attack.OnAfterAllAttacksUpdate = null;
			}

			// Token: 0x06000EE0 RID: 3808 RVA: 0x0002841D File Offset: 0x0002661D
			internal static Action.Attack Deserialize(IReader reader, Path path = null)
			{
				Action.Attack attack = new Action.Attack(path);
				attack.Replace(reader, false);
				return attack;
			}

			// Token: 0x06000EE1 RID: 3809 RVA: 0x00028430 File Offset: 0x00026630
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06000EE2 RID: 3810 RVA: 0x00028490 File Offset: 0x00026690
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.CardId;
				case 2U:
					return this.BeforeAllAttacks;
				case 4U:
					return this.Attacks;
				case 5U:
					return this.AfterAllAttacks;
				}
				return null;
			}

			// Token: 0x06000EE3 RID: 3811 RVA: 0x000284D0 File Offset: 0x000266D0
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.AttackerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.AttackerIndex, Action.Attack.OnAttackerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.CardId = this.MaybeNotify<Option<uint>>(1U, Option<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.CardId, Action.Attack.OnCardIdUpdate, shouldNotify);
					return;
				case 2U:
					this.BeforeAllAttacks = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.BeforeAllAttacks, Action.Attack.OnBeforeAllAttacksUpdate, shouldNotify);
					return;
				case 3U:
					this.IsBlocked = this.MaybeNotify<bool>(3U, reader.ReadBoolean(), this.IsBlocked, Action.Attack.OnIsBlockedUpdate, shouldNotify);
					return;
				case 4U:
					this.Attacks = this.MaybeNotify<Vector<SingleAttack>>(4U, Vector<SingleAttack>.Deserialize(reader, this.Path.GetNested(4U)), this.Attacks, Action.Attack.OnAttacksUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterAllAttacks = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterAllAttacks, Action.Attack.OnAfterAllAttacksUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06000EE4 RID: 3812 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000EE5 RID: 3813 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000EE6 RID: 3814 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000EE7 RID: 3815 RVA: 0x00028600 File Offset: 0x00026800
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.Attack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.Attack> e = new FieldUpdateEventArgs<TValue, Action.Attack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200021B RID: 539
		public sealed class SkillCast : IAction, IState
		{
			// Token: 0x170004F6 RID: 1270
			// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x0002862C File Offset: 0x0002682C
			[JsonIgnore]
			public string cardUniqueId
			{
				get
				{
					if (this.CardId.IsSome)
					{
						return this.CardId.ValueOrDefault.ToString();
					}
					return string.Empty;
				}
			}

			// Token: 0x170004F7 RID: 1271
			// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x0002865F File Offset: 0x0002685F
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170004F8 RID: 1272
			// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00028667 File Offset: 0x00026867
			// (set) Token: 0x06000EEB RID: 3819 RVA: 0x0002866F File Offset: 0x0002686F
			public Option<uint> SkillCasterIndex { get; set; }

			// Token: 0x170004F9 RID: 1273
			// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00028678 File Offset: 0x00026878
			// (set) Token: 0x06000EED RID: 3821 RVA: 0x00028680 File Offset: 0x00026880
			public Option<uint> CardId { get; set; }

			// Token: 0x170004FA RID: 1274
			// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00028689 File Offset: 0x00026889
			// (set) Token: 0x06000EEF RID: 3823 RVA: 0x00028691 File Offset: 0x00026891
			public Vector<Action> BeforeAllSkillCasts { get; set; }

			// Token: 0x170004FB RID: 1275
			// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x0002869A File Offset: 0x0002689A
			// (set) Token: 0x06000EF1 RID: 3825 RVA: 0x000286A2 File Offset: 0x000268A2
			public bool IsBlocked { get; set; }

			// Token: 0x170004FC RID: 1276
			// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x000286AB File Offset: 0x000268AB
			// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x000286B3 File Offset: 0x000268B3
			public Vector<SingleSkillCast> SkillCasts { get; set; }

			// Token: 0x170004FD RID: 1277
			// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x000286BC File Offset: 0x000268BC
			// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x000286C4 File Offset: 0x000268C4
			public Vector<Action> AfterAllSkillCasts { get; set; }

			// Token: 0x06000EF6 RID: 3830 RVA: 0x000286CD File Offset: 0x000268CD
			public SkillCast() : this(null)
			{
			}

			// Token: 0x06000EF7 RID: 3831 RVA: 0x000286D8 File Offset: 0x000268D8
			internal SkillCast(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.SkillCasterIndex = new Option<uint>(this.Path.GetNested(0U));
				this.CardId = new Option<uint>(this.Path.GetNested(1U));
				this.BeforeAllSkillCasts = new Vector<Action>(this.Path.GetNested(2U), null);
				this.SkillCasts = new Vector<SingleSkillCast>(this.Path.GetNested(4U), null);
				this.AfterAllSkillCasts = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x14000029 RID: 41
			// (add) Token: 0x06000EF8 RID: 3832 RVA: 0x00028774 File Offset: 0x00026974
			// (remove) Token: 0x06000EF9 RID: 3833 RVA: 0x000287A8 File Offset: 0x000269A8
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.SkillCast>> OnSkillCasterIndexUpdate;

			// Token: 0x1400002A RID: 42
			// (add) Token: 0x06000EFA RID: 3834 RVA: 0x000287DC File Offset: 0x000269DC
			// (remove) Token: 0x06000EFB RID: 3835 RVA: 0x00028810 File Offset: 0x00026A10
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.SkillCast>> OnCardIdUpdate;

			// Token: 0x1400002B RID: 43
			// (add) Token: 0x06000EFC RID: 3836 RVA: 0x00028844 File Offset: 0x00026A44
			// (remove) Token: 0x06000EFD RID: 3837 RVA: 0x00028878 File Offset: 0x00026A78
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.SkillCast>> OnBeforeAllSkillCastsUpdate;

			// Token: 0x1400002C RID: 44
			// (add) Token: 0x06000EFE RID: 3838 RVA: 0x000288AC File Offset: 0x00026AAC
			// (remove) Token: 0x06000EFF RID: 3839 RVA: 0x000288E0 File Offset: 0x00026AE0
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.SkillCast>> OnIsBlockedUpdate;

			// Token: 0x1400002D RID: 45
			// (add) Token: 0x06000F00 RID: 3840 RVA: 0x00028914 File Offset: 0x00026B14
			// (remove) Token: 0x06000F01 RID: 3841 RVA: 0x00028948 File Offset: 0x00026B48
			public static event EventHandler<FieldUpdateEventArgs<Vector<SingleSkillCast>, Action.SkillCast>> OnSkillCastsUpdate;

			// Token: 0x1400002E RID: 46
			// (add) Token: 0x06000F02 RID: 3842 RVA: 0x0002897C File Offset: 0x00026B7C
			// (remove) Token: 0x06000F03 RID: 3843 RVA: 0x000289B0 File Offset: 0x00026BB0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.SkillCast>> OnAfterAllSkillCastsUpdate;

			// Token: 0x06000F04 RID: 3844 RVA: 0x000289E3 File Offset: 0x00026BE3
			public static void ClearSkillCasterIndexUpdateHandlers()
			{
				Action.SkillCast.OnSkillCasterIndexUpdate = null;
			}

			// Token: 0x06000F05 RID: 3845 RVA: 0x000289EB File Offset: 0x00026BEB
			public static void ClearCardIdUpdateHandlers()
			{
				Action.SkillCast.OnCardIdUpdate = null;
			}

			// Token: 0x06000F06 RID: 3846 RVA: 0x000289F3 File Offset: 0x00026BF3
			public static void ClearBeforeAllSkillCastsUpdateHandlers()
			{
				Action.SkillCast.OnBeforeAllSkillCastsUpdate = null;
			}

			// Token: 0x06000F07 RID: 3847 RVA: 0x000289FB File Offset: 0x00026BFB
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.SkillCast.OnIsBlockedUpdate = null;
			}

			// Token: 0x06000F08 RID: 3848 RVA: 0x00028A03 File Offset: 0x00026C03
			public static void ClearSkillCastsUpdateHandlers()
			{
				Action.SkillCast.OnSkillCastsUpdate = null;
			}

			// Token: 0x06000F09 RID: 3849 RVA: 0x00028A0B File Offset: 0x00026C0B
			public static void ClearAfterAllSkillCastsUpdateHandlers()
			{
				Action.SkillCast.OnAfterAllSkillCastsUpdate = null;
			}

			// Token: 0x06000F0A RID: 3850 RVA: 0x00028A13 File Offset: 0x00026C13
			public static void ClearUpdateHandlers()
			{
				Action.SkillCast.OnSkillCasterIndexUpdate = null;
				Action.SkillCast.OnCardIdUpdate = null;
				Action.SkillCast.OnBeforeAllSkillCastsUpdate = null;
				Action.SkillCast.OnIsBlockedUpdate = null;
				Action.SkillCast.OnSkillCastsUpdate = null;
				Action.SkillCast.OnAfterAllSkillCastsUpdate = null;
			}

			// Token: 0x06000F0B RID: 3851 RVA: 0x00028A39 File Offset: 0x00026C39
			internal static Action.SkillCast Deserialize(IReader reader, Path path = null)
			{
				Action.SkillCast skillCast = new Action.SkillCast(path);
				skillCast.Replace(reader, false);
				return skillCast;
			}

			// Token: 0x06000F0C RID: 3852 RVA: 0x00028A4C File Offset: 0x00026C4C
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06000F0D RID: 3853 RVA: 0x00028AAC File Offset: 0x00026CAC
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.SkillCasterIndex;
				case 1U:
					return this.CardId;
				case 2U:
					return this.BeforeAllSkillCasts;
				case 4U:
					return this.SkillCasts;
				case 5U:
					return this.AfterAllSkillCasts;
				}
				return null;
			}

			// Token: 0x06000F0E RID: 3854 RVA: 0x00028B00 File Offset: 0x00026D00
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.SkillCasterIndex = this.MaybeNotify<Option<uint>>(0U, Option<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.SkillCasterIndex, Action.SkillCast.OnSkillCasterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.CardId = this.MaybeNotify<Option<uint>>(1U, Option<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.CardId, Action.SkillCast.OnCardIdUpdate, shouldNotify);
					return;
				case 2U:
					this.BeforeAllSkillCasts = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.BeforeAllSkillCasts, Action.SkillCast.OnBeforeAllSkillCastsUpdate, shouldNotify);
					return;
				case 3U:
					this.IsBlocked = this.MaybeNotify<bool>(3U, reader.ReadBoolean(), this.IsBlocked, Action.SkillCast.OnIsBlockedUpdate, shouldNotify);
					return;
				case 4U:
					this.SkillCasts = this.MaybeNotify<Vector<SingleSkillCast>>(4U, Vector<SingleSkillCast>.Deserialize(reader, this.Path.GetNested(4U)), this.SkillCasts, Action.SkillCast.OnSkillCastsUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterAllSkillCasts = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterAllSkillCasts, Action.SkillCast.OnAfterAllSkillCastsUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06000F0F RID: 3855 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000F10 RID: 3856 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000F11 RID: 3857 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000F12 RID: 3858 RVA: 0x00028C3C File Offset: 0x00026E3C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.SkillCast>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.SkillCast> e = new FieldUpdateEventArgs<TValue, Action.SkillCast>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200021C RID: 540
		public sealed class PowerCast : IAction, IState
		{
			// Token: 0x170004FE RID: 1278
			// (get) Token: 0x06000F13 RID: 3859 RVA: 0x00028C68 File Offset: 0x00026E68
			[JsonIgnore]
			public string cardUniqueId
			{
				get
				{
					if (this.CardId.IsSome)
					{
						return this.CardId.ValueOrDefault.ToString();
					}
					return string.Empty;
				}
			}

			// Token: 0x170004FF RID: 1279
			// (get) Token: 0x06000F14 RID: 3860 RVA: 0x00028C9B File Offset: 0x00026E9B
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000500 RID: 1280
			// (get) Token: 0x06000F15 RID: 3861 RVA: 0x00028CA3 File Offset: 0x00026EA3
			// (set) Token: 0x06000F16 RID: 3862 RVA: 0x00028CAB File Offset: 0x00026EAB
			public Option<uint> PowerCasterIndex { get; set; }

			// Token: 0x17000501 RID: 1281
			// (get) Token: 0x06000F17 RID: 3863 RVA: 0x00028CB4 File Offset: 0x00026EB4
			// (set) Token: 0x06000F18 RID: 3864 RVA: 0x00028CBC File Offset: 0x00026EBC
			public Option<uint> CardId { get; set; }

			// Token: 0x17000502 RID: 1282
			// (get) Token: 0x06000F19 RID: 3865 RVA: 0x00028CC5 File Offset: 0x00026EC5
			// (set) Token: 0x06000F1A RID: 3866 RVA: 0x00028CCD File Offset: 0x00026ECD
			public Vector<Action> BeforeAllPowerCasts { get; set; }

			// Token: 0x17000503 RID: 1283
			// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00028CD6 File Offset: 0x00026ED6
			// (set) Token: 0x06000F1C RID: 3868 RVA: 0x00028CDE File Offset: 0x00026EDE
			public bool IsBlocked { get; set; }

			// Token: 0x17000504 RID: 1284
			// (get) Token: 0x06000F1D RID: 3869 RVA: 0x00028CE7 File Offset: 0x00026EE7
			// (set) Token: 0x06000F1E RID: 3870 RVA: 0x00028CEF File Offset: 0x00026EEF
			public Vector<SinglePowerCast> PowerCasts { get; set; }

			// Token: 0x17000505 RID: 1285
			// (get) Token: 0x06000F1F RID: 3871 RVA: 0x00028CF8 File Offset: 0x00026EF8
			// (set) Token: 0x06000F20 RID: 3872 RVA: 0x00028D00 File Offset: 0x00026F00
			public Vector<Action> AfterAllPowerCasts { get; set; }

			// Token: 0x06000F21 RID: 3873 RVA: 0x00028D09 File Offset: 0x00026F09
			public PowerCast() : this(null)
			{
			}

			// Token: 0x06000F22 RID: 3874 RVA: 0x00028D14 File Offset: 0x00026F14
			internal PowerCast(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.PowerCasterIndex = new Option<uint>(this.Path.GetNested(0U));
				this.CardId = new Option<uint>(this.Path.GetNested(1U));
				this.BeforeAllPowerCasts = new Vector<Action>(this.Path.GetNested(2U), null);
				this.PowerCasts = new Vector<SinglePowerCast>(this.Path.GetNested(4U), null);
				this.AfterAllPowerCasts = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x1400002F RID: 47
			// (add) Token: 0x06000F23 RID: 3875 RVA: 0x00028DB0 File Offset: 0x00026FB0
			// (remove) Token: 0x06000F24 RID: 3876 RVA: 0x00028DE4 File Offset: 0x00026FE4
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.PowerCast>> OnPowerCasterIndexUpdate;

			// Token: 0x14000030 RID: 48
			// (add) Token: 0x06000F25 RID: 3877 RVA: 0x00028E18 File Offset: 0x00027018
			// (remove) Token: 0x06000F26 RID: 3878 RVA: 0x00028E4C File Offset: 0x0002704C
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.PowerCast>> OnCardIdUpdate;

			// Token: 0x14000031 RID: 49
			// (add) Token: 0x06000F27 RID: 3879 RVA: 0x00028E80 File Offset: 0x00027080
			// (remove) Token: 0x06000F28 RID: 3880 RVA: 0x00028EB4 File Offset: 0x000270B4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.PowerCast>> OnBeforeAllPowerCastsUpdate;

			// Token: 0x14000032 RID: 50
			// (add) Token: 0x06000F29 RID: 3881 RVA: 0x00028EE8 File Offset: 0x000270E8
			// (remove) Token: 0x06000F2A RID: 3882 RVA: 0x00028F1C File Offset: 0x0002711C
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.PowerCast>> OnIsBlockedUpdate;

			// Token: 0x14000033 RID: 51
			// (add) Token: 0x06000F2B RID: 3883 RVA: 0x00028F50 File Offset: 0x00027150
			// (remove) Token: 0x06000F2C RID: 3884 RVA: 0x00028F84 File Offset: 0x00027184
			public static event EventHandler<FieldUpdateEventArgs<Vector<SinglePowerCast>, Action.PowerCast>> OnPowerCastsUpdate;

			// Token: 0x14000034 RID: 52
			// (add) Token: 0x06000F2D RID: 3885 RVA: 0x00028FB8 File Offset: 0x000271B8
			// (remove) Token: 0x06000F2E RID: 3886 RVA: 0x00028FEC File Offset: 0x000271EC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.PowerCast>> OnAfterAllPowerCastsUpdate;

			// Token: 0x06000F2F RID: 3887 RVA: 0x0002901F File Offset: 0x0002721F
			public static void ClearPowerCasterIndexUpdateHandlers()
			{
				Action.PowerCast.OnPowerCasterIndexUpdate = null;
			}

			// Token: 0x06000F30 RID: 3888 RVA: 0x00029027 File Offset: 0x00027227
			public static void ClearCardIdUpdateHandlers()
			{
				Action.PowerCast.OnCardIdUpdate = null;
			}

			// Token: 0x06000F31 RID: 3889 RVA: 0x0002902F File Offset: 0x0002722F
			public static void ClearBeforeAllPowerCastsUpdateHandlers()
			{
				Action.PowerCast.OnBeforeAllPowerCastsUpdate = null;
			}

			// Token: 0x06000F32 RID: 3890 RVA: 0x00029037 File Offset: 0x00027237
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.PowerCast.OnIsBlockedUpdate = null;
			}

			// Token: 0x06000F33 RID: 3891 RVA: 0x0002903F File Offset: 0x0002723F
			public static void ClearPowerCastsUpdateHandlers()
			{
				Action.PowerCast.OnPowerCastsUpdate = null;
			}

			// Token: 0x06000F34 RID: 3892 RVA: 0x00029047 File Offset: 0x00027247
			public static void ClearAfterAllPowerCastsUpdateHandlers()
			{
				Action.PowerCast.OnAfterAllPowerCastsUpdate = null;
			}

			// Token: 0x06000F35 RID: 3893 RVA: 0x0002904F File Offset: 0x0002724F
			public static void ClearUpdateHandlers()
			{
				Action.PowerCast.OnPowerCasterIndexUpdate = null;
				Action.PowerCast.OnCardIdUpdate = null;
				Action.PowerCast.OnBeforeAllPowerCastsUpdate = null;
				Action.PowerCast.OnIsBlockedUpdate = null;
				Action.PowerCast.OnPowerCastsUpdate = null;
				Action.PowerCast.OnAfterAllPowerCastsUpdate = null;
			}

			// Token: 0x06000F36 RID: 3894 RVA: 0x00029075 File Offset: 0x00027275
			internal static Action.PowerCast Deserialize(IReader reader, Path path = null)
			{
				Action.PowerCast powerCast = new Action.PowerCast(path);
				powerCast.Replace(reader, false);
				return powerCast;
			}

			// Token: 0x06000F37 RID: 3895 RVA: 0x00029088 File Offset: 0x00027288
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06000F38 RID: 3896 RVA: 0x000290E8 File Offset: 0x000272E8
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.PowerCasterIndex;
				case 1U:
					return this.CardId;
				case 2U:
					return this.BeforeAllPowerCasts;
				case 4U:
					return this.PowerCasts;
				case 5U:
					return this.AfterAllPowerCasts;
				}
				return null;
			}

			// Token: 0x06000F39 RID: 3897 RVA: 0x0002913C File Offset: 0x0002733C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PowerCasterIndex = this.MaybeNotify<Option<uint>>(0U, Option<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.PowerCasterIndex, Action.PowerCast.OnPowerCasterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.CardId = this.MaybeNotify<Option<uint>>(1U, Option<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.CardId, Action.PowerCast.OnCardIdUpdate, shouldNotify);
					return;
				case 2U:
					this.BeforeAllPowerCasts = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.BeforeAllPowerCasts, Action.PowerCast.OnBeforeAllPowerCastsUpdate, shouldNotify);
					return;
				case 3U:
					this.IsBlocked = this.MaybeNotify<bool>(3U, reader.ReadBoolean(), this.IsBlocked, Action.PowerCast.OnIsBlockedUpdate, shouldNotify);
					return;
				case 4U:
					this.PowerCasts = this.MaybeNotify<Vector<SinglePowerCast>>(4U, Vector<SinglePowerCast>.Deserialize(reader, this.Path.GetNested(4U)), this.PowerCasts, Action.PowerCast.OnPowerCastsUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterAllPowerCasts = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterAllPowerCasts, Action.PowerCast.OnAfterAllPowerCastsUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06000F3A RID: 3898 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000F3B RID: 3899 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000F3C RID: 3900 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000F3D RID: 3901 RVA: 0x00029278 File Offset: 0x00027478
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.PowerCast>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.PowerCast> e = new FieldUpdateEventArgs<TValue, Action.PowerCast>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200021D RID: 541
		public sealed class Raw : IAction, IState
		{
			// Token: 0x17000506 RID: 1286
			// (get) Token: 0x06000F3E RID: 3902 RVA: 0x000292A1 File Offset: 0x000274A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000507 RID: 1287
			// (get) Token: 0x06000F3F RID: 3903 RVA: 0x000292A9 File Offset: 0x000274A9
			// (set) Token: 0x06000F40 RID: 3904 RVA: 0x000292B1 File Offset: 0x000274B1
			public Vector<LogEntry> Entries { get; set; }

			// Token: 0x06000F41 RID: 3905 RVA: 0x000292BA File Offset: 0x000274BA
			public Raw() : this(null)
			{
			}

			// Token: 0x06000F42 RID: 3906 RVA: 0x000292C3 File Offset: 0x000274C3
			internal Raw(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Entries = new Vector<LogEntry>(this.Path.GetNested(0U), null);
			}

			// Token: 0x14000035 RID: 53
			// (add) Token: 0x06000F43 RID: 3907 RVA: 0x000292F4 File Offset: 0x000274F4
			// (remove) Token: 0x06000F44 RID: 3908 RVA: 0x00029328 File Offset: 0x00027528
			public static event EventHandler<FieldUpdateEventArgs<Vector<LogEntry>, Action.Raw>> OnEntriesUpdate;

			// Token: 0x06000F45 RID: 3909 RVA: 0x0002935B File Offset: 0x0002755B
			public static void ClearEntriesUpdateHandlers()
			{
				Action.Raw.OnEntriesUpdate = null;
			}

			// Token: 0x06000F46 RID: 3910 RVA: 0x0002935B File Offset: 0x0002755B
			public static void ClearUpdateHandlers()
			{
				Action.Raw.OnEntriesUpdate = null;
			}

			// Token: 0x06000F47 RID: 3911 RVA: 0x00029363 File Offset: 0x00027563
			internal static Action.Raw Deserialize(IReader reader, Path path = null)
			{
				Action.Raw raw = new Action.Raw(path);
				raw.Replace(reader, false);
				return raw;
			}

			// Token: 0x06000F48 RID: 3912 RVA: 0x00029374 File Offset: 0x00027574
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06000F49 RID: 3913 RVA: 0x00029394 File Offset: 0x00027594
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Entries;
				}
				return null;
			}

			// Token: 0x06000F4A RID: 3914 RVA: 0x000293A1 File Offset: 0x000275A1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Entries = this.MaybeNotify<Vector<LogEntry>>(0U, Vector<LogEntry>.Deserialize(reader, this.Path.GetNested(0U)), this.Entries, Action.Raw.OnEntriesUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06000F4B RID: 3915 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000F4C RID: 3916 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000F4D RID: 3917 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000F4E RID: 3918 RVA: 0x000293DC File Offset: 0x000275DC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.Raw>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.Raw> e = new FieldUpdateEventArgs<TValue, Action.Raw>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200021E RID: 542
		public sealed class Damage : IAction, IState
		{
			// Token: 0x17000508 RID: 1288
			// (get) Token: 0x06000F4F RID: 3919 RVA: 0x00029405 File Offset: 0x00027605
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000509 RID: 1289
			// (get) Token: 0x06000F50 RID: 3920 RVA: 0x0002940D File Offset: 0x0002760D
			// (set) Token: 0x06000F51 RID: 3921 RVA: 0x00029415 File Offset: 0x00027615
			public Option<uint> SourceFighterIndex { get; set; }

			// Token: 0x1700050A RID: 1290
			// (get) Token: 0x06000F52 RID: 3922 RVA: 0x0002941E File Offset: 0x0002761E
			// (set) Token: 0x06000F53 RID: 3923 RVA: 0x00029426 File Offset: 0x00027626
			public Option<uint> SourceCardId { get; set; }

			// Token: 0x1700050B RID: 1291
			// (get) Token: 0x06000F54 RID: 3924 RVA: 0x0002942F File Offset: 0x0002762F
			// (set) Token: 0x06000F55 RID: 3925 RVA: 0x00029437 File Offset: 0x00027637
			public Option<uint> SourceStatusId { get; set; }

			// Token: 0x1700050C RID: 1292
			// (get) Token: 0x06000F56 RID: 3926 RVA: 0x00029440 File Offset: 0x00027640
			// (set) Token: 0x06000F57 RID: 3927 RVA: 0x00029448 File Offset: 0x00027648
			public uint TargetFighterIndex { get; set; }

			// Token: 0x1700050D RID: 1293
			// (get) Token: 0x06000F58 RID: 3928 RVA: 0x00029451 File Offset: 0x00027651
			// (set) Token: 0x06000F59 RID: 3929 RVA: 0x00029459 File Offset: 0x00027659
			public DamageType DamageType { get; set; }

			// Token: 0x1700050E RID: 1294
			// (get) Token: 0x06000F5A RID: 3930 RVA: 0x00029462 File Offset: 0x00027662
			// (set) Token: 0x06000F5B RID: 3931 RVA: 0x0002946A File Offset: 0x0002766A
			public Vector<Action> BlockDecision { get; set; }

			// Token: 0x1700050F RID: 1295
			// (get) Token: 0x06000F5C RID: 3932 RVA: 0x00029473 File Offset: 0x00027673
			// (set) Token: 0x06000F5D RID: 3933 RVA: 0x0002947B File Offset: 0x0002767B
			public bool IsBlocked { get; set; }

			// Token: 0x17000510 RID: 1296
			// (get) Token: 0x06000F5E RID: 3934 RVA: 0x00029484 File Offset: 0x00027684
			// (set) Token: 0x06000F5F RID: 3935 RVA: 0x0002948C File Offset: 0x0002768C
			public Vector<Action> CritDecision { get; set; }

			// Token: 0x17000511 RID: 1297
			// (get) Token: 0x06000F60 RID: 3936 RVA: 0x00029495 File Offset: 0x00027695
			// (set) Token: 0x06000F61 RID: 3937 RVA: 0x0002949D File Offset: 0x0002769D
			public bool IsCrit { get; set; }

			// Token: 0x17000512 RID: 1298
			// (get) Token: 0x06000F62 RID: 3938 RVA: 0x000294A6 File Offset: 0x000276A6
			// (set) Token: 0x06000F63 RID: 3939 RVA: 0x000294AE File Offset: 0x000276AE
			public Vector<Action> CritBlockDecision { get; set; }

			// Token: 0x17000513 RID: 1299
			// (get) Token: 0x06000F64 RID: 3940 RVA: 0x000294B7 File Offset: 0x000276B7
			// (set) Token: 0x06000F65 RID: 3941 RVA: 0x000294BF File Offset: 0x000276BF
			public bool IsCritBlocked { get; set; }

			// Token: 0x17000514 RID: 1300
			// (get) Token: 0x06000F66 RID: 3942 RVA: 0x000294C8 File Offset: 0x000276C8
			// (set) Token: 0x06000F67 RID: 3943 RVA: 0x000294D0 File Offset: 0x000276D0
			public Vector<Action> BeforeDamage { get; set; }

			// Token: 0x17000515 RID: 1301
			// (get) Token: 0x06000F68 RID: 3944 RVA: 0x000294D9 File Offset: 0x000276D9
			// (set) Token: 0x06000F69 RID: 3945 RVA: 0x000294E1 File Offset: 0x000276E1
			public Vector<Action> TheDamage { get; set; }

			// Token: 0x17000516 RID: 1302
			// (get) Token: 0x06000F6A RID: 3946 RVA: 0x000294EA File Offset: 0x000276EA
			// (set) Token: 0x06000F6B RID: 3947 RVA: 0x000294F2 File Offset: 0x000276F2
			public uint OutputDamage { get; set; }

			// Token: 0x17000517 RID: 1303
			// (get) Token: 0x06000F6C RID: 3948 RVA: 0x000294FB File Offset: 0x000276FB
			// (set) Token: 0x06000F6D RID: 3949 RVA: 0x00029503 File Offset: 0x00027703
			public uint LostHp { get; set; }

			// Token: 0x17000518 RID: 1304
			// (get) Token: 0x06000F6E RID: 3950 RVA: 0x0002950C File Offset: 0x0002770C
			// (set) Token: 0x06000F6F RID: 3951 RVA: 0x00029514 File Offset: 0x00027714
			public uint ShieldBlockedDamage { get; set; }

			// Token: 0x17000519 RID: 1305
			// (get) Token: 0x06000F70 RID: 3952 RVA: 0x0002951D File Offset: 0x0002771D
			// (set) Token: 0x06000F71 RID: 3953 RVA: 0x00029525 File Offset: 0x00027725
			public Vector<Action> AfterDamage { get; set; }

			// Token: 0x1700051A RID: 1306
			// (get) Token: 0x06000F72 RID: 3954 RVA: 0x0002952E File Offset: 0x0002772E
			// (set) Token: 0x06000F73 RID: 3955 RVA: 0x00029536 File Offset: 0x00027736
			public Vector<Action> AfterDeathExecution { get; set; }

			// Token: 0x06000F74 RID: 3956 RVA: 0x0002953F File Offset: 0x0002773F
			public Damage() : this(null)
			{
			}

			// Token: 0x06000F75 RID: 3957 RVA: 0x00029548 File Offset: 0x00027748
			internal Damage(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.SourceFighterIndex = new Option<uint>(this.Path.GetNested(0U));
				this.SourceCardId = new Option<uint>(this.Path.GetNested(1U));
				this.SourceStatusId = new Option<uint>(this.Path.GetNested(2U));
				this.DamageType = new DamageType(this.Path.GetNested(4U));
				this.BlockDecision = new Vector<Action>(this.Path.GetNested(5U), null);
				this.CritDecision = new Vector<Action>(this.Path.GetNested(7U), null);
				this.CritBlockDecision = new Vector<Action>(this.Path.GetNested(9U), null);
				this.BeforeDamage = new Vector<Action>(this.Path.GetNested(11U), null);
				this.TheDamage = new Vector<Action>(this.Path.GetNested(12U), null);
				this.AfterDamage = new Vector<Action>(this.Path.GetNested(14U), null);
				this.AfterDeathExecution = new Vector<Action>(this.Path.GetNested(16U), null);
			}

			// Token: 0x14000036 RID: 54
			// (add) Token: 0x06000F76 RID: 3958 RVA: 0x00029674 File Offset: 0x00027874
			// (remove) Token: 0x06000F77 RID: 3959 RVA: 0x000296A8 File Offset: 0x000278A8
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.Damage>> OnSourceFighterIndexUpdate;

			// Token: 0x14000037 RID: 55
			// (add) Token: 0x06000F78 RID: 3960 RVA: 0x000296DC File Offset: 0x000278DC
			// (remove) Token: 0x06000F79 RID: 3961 RVA: 0x00029710 File Offset: 0x00027910
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.Damage>> OnSourceCardIdUpdate;

			// Token: 0x14000038 RID: 56
			// (add) Token: 0x06000F7A RID: 3962 RVA: 0x00029744 File Offset: 0x00027944
			// (remove) Token: 0x06000F7B RID: 3963 RVA: 0x00029778 File Offset: 0x00027978
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.Damage>> OnSourceStatusIdUpdate;

			// Token: 0x14000039 RID: 57
			// (add) Token: 0x06000F7C RID: 3964 RVA: 0x000297AC File Offset: 0x000279AC
			// (remove) Token: 0x06000F7D RID: 3965 RVA: 0x000297E0 File Offset: 0x000279E0
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Damage>> OnTargetFighterIndexUpdate;

			// Token: 0x1400003A RID: 58
			// (add) Token: 0x06000F7E RID: 3966 RVA: 0x00029814 File Offset: 0x00027A14
			// (remove) Token: 0x06000F7F RID: 3967 RVA: 0x00029848 File Offset: 0x00027A48
			public static event EventHandler<FieldUpdateEventArgs<DamageType, Action.Damage>> OnDamageTypeUpdate;

			// Token: 0x1400003B RID: 59
			// (add) Token: 0x06000F80 RID: 3968 RVA: 0x0002987C File Offset: 0x00027A7C
			// (remove) Token: 0x06000F81 RID: 3969 RVA: 0x000298B0 File Offset: 0x00027AB0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Damage>> OnBlockDecisionUpdate;

			// Token: 0x1400003C RID: 60
			// (add) Token: 0x06000F82 RID: 3970 RVA: 0x000298E4 File Offset: 0x00027AE4
			// (remove) Token: 0x06000F83 RID: 3971 RVA: 0x00029918 File Offset: 0x00027B18
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.Damage>> OnIsBlockedUpdate;

			// Token: 0x1400003D RID: 61
			// (add) Token: 0x06000F84 RID: 3972 RVA: 0x0002994C File Offset: 0x00027B4C
			// (remove) Token: 0x06000F85 RID: 3973 RVA: 0x00029980 File Offset: 0x00027B80
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Damage>> OnCritDecisionUpdate;

			// Token: 0x1400003E RID: 62
			// (add) Token: 0x06000F86 RID: 3974 RVA: 0x000299B4 File Offset: 0x00027BB4
			// (remove) Token: 0x06000F87 RID: 3975 RVA: 0x000299E8 File Offset: 0x00027BE8
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.Damage>> OnIsCritUpdate;

			// Token: 0x1400003F RID: 63
			// (add) Token: 0x06000F88 RID: 3976 RVA: 0x00029A1C File Offset: 0x00027C1C
			// (remove) Token: 0x06000F89 RID: 3977 RVA: 0x00029A50 File Offset: 0x00027C50
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Damage>> OnCritBlockDecisionUpdate;

			// Token: 0x14000040 RID: 64
			// (add) Token: 0x06000F8A RID: 3978 RVA: 0x00029A84 File Offset: 0x00027C84
			// (remove) Token: 0x06000F8B RID: 3979 RVA: 0x00029AB8 File Offset: 0x00027CB8
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.Damage>> OnIsCritBlockedUpdate;

			// Token: 0x14000041 RID: 65
			// (add) Token: 0x06000F8C RID: 3980 RVA: 0x00029AEC File Offset: 0x00027CEC
			// (remove) Token: 0x06000F8D RID: 3981 RVA: 0x00029B20 File Offset: 0x00027D20
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Damage>> OnBeforeDamageUpdate;

			// Token: 0x14000042 RID: 66
			// (add) Token: 0x06000F8E RID: 3982 RVA: 0x00029B54 File Offset: 0x00027D54
			// (remove) Token: 0x06000F8F RID: 3983 RVA: 0x00029B88 File Offset: 0x00027D88
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Damage>> OnTheDamageUpdate;

			// Token: 0x14000043 RID: 67
			// (add) Token: 0x06000F90 RID: 3984 RVA: 0x00029BBC File Offset: 0x00027DBC
			// (remove) Token: 0x06000F91 RID: 3985 RVA: 0x00029BF0 File Offset: 0x00027DF0
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Damage>> OnOutputDamageUpdate;

			// Token: 0x14000044 RID: 68
			// (add) Token: 0x06000F92 RID: 3986 RVA: 0x00029C24 File Offset: 0x00027E24
			// (remove) Token: 0x06000F93 RID: 3987 RVA: 0x00029C58 File Offset: 0x00027E58
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Damage>> OnLostHpUpdate;

			// Token: 0x14000045 RID: 69
			// (add) Token: 0x06000F94 RID: 3988 RVA: 0x00029C8C File Offset: 0x00027E8C
			// (remove) Token: 0x06000F95 RID: 3989 RVA: 0x00029CC0 File Offset: 0x00027EC0
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Damage>> OnShieldBlockedDamageUpdate;

			// Token: 0x14000046 RID: 70
			// (add) Token: 0x06000F96 RID: 3990 RVA: 0x00029CF4 File Offset: 0x00027EF4
			// (remove) Token: 0x06000F97 RID: 3991 RVA: 0x00029D28 File Offset: 0x00027F28
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Damage>> OnAfterDamageUpdate;

			// Token: 0x14000047 RID: 71
			// (add) Token: 0x06000F98 RID: 3992 RVA: 0x00029D5C File Offset: 0x00027F5C
			// (remove) Token: 0x06000F99 RID: 3993 RVA: 0x00029D90 File Offset: 0x00027F90
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Damage>> OnAfterDeathExecutionUpdate;

			// Token: 0x06000F9A RID: 3994 RVA: 0x00029DC3 File Offset: 0x00027FC3
			public static void ClearSourceFighterIndexUpdateHandlers()
			{
				Action.Damage.OnSourceFighterIndexUpdate = null;
			}

			// Token: 0x06000F9B RID: 3995 RVA: 0x00029DCB File Offset: 0x00027FCB
			public static void ClearSourceCardIdUpdateHandlers()
			{
				Action.Damage.OnSourceCardIdUpdate = null;
			}

			// Token: 0x06000F9C RID: 3996 RVA: 0x00029DD3 File Offset: 0x00027FD3
			public static void ClearSourceStatusIdUpdateHandlers()
			{
				Action.Damage.OnSourceStatusIdUpdate = null;
			}

			// Token: 0x06000F9D RID: 3997 RVA: 0x00029DDB File Offset: 0x00027FDB
			public static void ClearTargetFighterIndexUpdateHandlers()
			{
				Action.Damage.OnTargetFighterIndexUpdate = null;
			}

			// Token: 0x06000F9E RID: 3998 RVA: 0x00029DE3 File Offset: 0x00027FE3
			public static void ClearDamageTypeUpdateHandlers()
			{
				Action.Damage.OnDamageTypeUpdate = null;
			}

			// Token: 0x06000F9F RID: 3999 RVA: 0x00029DEB File Offset: 0x00027FEB
			public static void ClearBlockDecisionUpdateHandlers()
			{
				Action.Damage.OnBlockDecisionUpdate = null;
			}

			// Token: 0x06000FA0 RID: 4000 RVA: 0x00029DF3 File Offset: 0x00027FF3
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.Damage.OnIsBlockedUpdate = null;
			}

			// Token: 0x06000FA1 RID: 4001 RVA: 0x00029DFB File Offset: 0x00027FFB
			public static void ClearCritDecisionUpdateHandlers()
			{
				Action.Damage.OnCritDecisionUpdate = null;
			}

			// Token: 0x06000FA2 RID: 4002 RVA: 0x00029E03 File Offset: 0x00028003
			public static void ClearIsCritUpdateHandlers()
			{
				Action.Damage.OnIsCritUpdate = null;
			}

			// Token: 0x06000FA3 RID: 4003 RVA: 0x00029E0B File Offset: 0x0002800B
			public static void ClearCritBlockDecisionUpdateHandlers()
			{
				Action.Damage.OnCritBlockDecisionUpdate = null;
			}

			// Token: 0x06000FA4 RID: 4004 RVA: 0x00029E13 File Offset: 0x00028013
			public static void ClearIsCritBlockedUpdateHandlers()
			{
				Action.Damage.OnIsCritBlockedUpdate = null;
			}

			// Token: 0x06000FA5 RID: 4005 RVA: 0x00029E1B File Offset: 0x0002801B
			public static void ClearBeforeDamageUpdateHandlers()
			{
				Action.Damage.OnBeforeDamageUpdate = null;
			}

			// Token: 0x06000FA6 RID: 4006 RVA: 0x00029E23 File Offset: 0x00028023
			public static void ClearTheDamageUpdateHandlers()
			{
				Action.Damage.OnTheDamageUpdate = null;
			}

			// Token: 0x06000FA7 RID: 4007 RVA: 0x00029E2B File Offset: 0x0002802B
			public static void ClearOutputDamageUpdateHandlers()
			{
				Action.Damage.OnOutputDamageUpdate = null;
			}

			// Token: 0x06000FA8 RID: 4008 RVA: 0x00029E33 File Offset: 0x00028033
			public static void ClearLostHpUpdateHandlers()
			{
				Action.Damage.OnLostHpUpdate = null;
			}

			// Token: 0x06000FA9 RID: 4009 RVA: 0x00029E3B File Offset: 0x0002803B
			public static void ClearShieldBlockedDamageUpdateHandlers()
			{
				Action.Damage.OnShieldBlockedDamageUpdate = null;
			}

			// Token: 0x06000FAA RID: 4010 RVA: 0x00029E43 File Offset: 0x00028043
			public static void ClearAfterDamageUpdateHandlers()
			{
				Action.Damage.OnAfterDamageUpdate = null;
			}

			// Token: 0x06000FAB RID: 4011 RVA: 0x00029E4B File Offset: 0x0002804B
			public static void ClearAfterDeathExecutionUpdateHandlers()
			{
				Action.Damage.OnAfterDeathExecutionUpdate = null;
			}

			// Token: 0x06000FAC RID: 4012 RVA: 0x00029E54 File Offset: 0x00028054
			public static void ClearUpdateHandlers()
			{
				Action.Damage.OnSourceFighterIndexUpdate = null;
				Action.Damage.OnSourceCardIdUpdate = null;
				Action.Damage.OnSourceStatusIdUpdate = null;
				Action.Damage.OnTargetFighterIndexUpdate = null;
				Action.Damage.OnDamageTypeUpdate = null;
				Action.Damage.OnBlockDecisionUpdate = null;
				Action.Damage.OnIsBlockedUpdate = null;
				Action.Damage.OnCritDecisionUpdate = null;
				Action.Damage.OnIsCritUpdate = null;
				Action.Damage.OnCritBlockDecisionUpdate = null;
				Action.Damage.OnIsCritBlockedUpdate = null;
				Action.Damage.OnBeforeDamageUpdate = null;
				Action.Damage.OnTheDamageUpdate = null;
				Action.Damage.OnOutputDamageUpdate = null;
				Action.Damage.OnLostHpUpdate = null;
				Action.Damage.OnShieldBlockedDamageUpdate = null;
				Action.Damage.OnAfterDamageUpdate = null;
				Action.Damage.OnAfterDeathExecutionUpdate = null;
			}

			// Token: 0x06000FAD RID: 4013 RVA: 0x00029ECD File Offset: 0x000280CD
			internal static Action.Damage Deserialize(IReader reader, Path path = null)
			{
				Action.Damage damage = new Action.Damage(path);
				damage.Replace(reader, false);
				return damage;
			}

			// Token: 0x06000FAE RID: 4014 RVA: 0x00029EE0 File Offset: 0x000280E0
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Varint);
				case 7U:
					return new WireType?(WireType.Sized);
				case 8U:
					return new WireType?(WireType.Varint);
				case 9U:
					return new WireType?(WireType.Sized);
				case 10U:
					return new WireType?(WireType.Varint);
				case 11U:
					return new WireType?(WireType.Sized);
				case 12U:
					return new WireType?(WireType.Sized);
				case 13U:
					return new WireType?(WireType.Varint);
				case 14U:
					return new WireType?(WireType.Sized);
				case 16U:
					return new WireType?(WireType.Sized);
				case 17U:
					return new WireType?(WireType.Varint);
				case 18U:
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x06000FAF RID: 4015 RVA: 0x00029FC8 File Offset: 0x000281C8
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.SourceFighterIndex;
				case 1U:
					return this.SourceCardId;
				case 2U:
					return this.SourceStatusId;
				case 4U:
					return this.DamageType;
				case 5U:
					return this.BlockDecision;
				case 7U:
					return this.CritDecision;
				case 9U:
					return this.CritBlockDecision;
				case 11U:
					return this.BeforeDamage;
				case 12U:
					return this.TheDamage;
				case 14U:
					return this.AfterDamage;
				case 16U:
					return this.AfterDeathExecution;
				}
				return null;
			}

			// Token: 0x06000FB0 RID: 4016 RVA: 0x0002A070 File Offset: 0x00028270
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.SourceFighterIndex = this.MaybeNotify<Option<uint>>(0U, Option<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.SourceFighterIndex, Action.Damage.OnSourceFighterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.SourceCardId = this.MaybeNotify<Option<uint>>(1U, Option<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.SourceCardId, Action.Damage.OnSourceCardIdUpdate, shouldNotify);
					return;
				case 2U:
					this.SourceStatusId = this.MaybeNotify<Option<uint>>(2U, Option<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.SourceStatusId, Action.Damage.OnSourceStatusIdUpdate, shouldNotify);
					return;
				case 3U:
					this.TargetFighterIndex = this.MaybeNotify<uint>(3U, reader.ReadUInt32(), this.TargetFighterIndex, Action.Damage.OnTargetFighterIndexUpdate, shouldNotify);
					return;
				case 4U:
					this.DamageType = this.MaybeNotify<DamageType>(4U, DamageType.Deserialize(reader, this.Path.GetNested(4U)), this.DamageType, Action.Damage.OnDamageTypeUpdate, shouldNotify);
					return;
				case 5U:
					this.BlockDecision = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.BlockDecision, Action.Damage.OnBlockDecisionUpdate, shouldNotify);
					return;
				case 6U:
					this.IsBlocked = this.MaybeNotify<bool>(6U, reader.ReadBoolean(), this.IsBlocked, Action.Damage.OnIsBlockedUpdate, shouldNotify);
					return;
				case 7U:
					this.CritDecision = this.MaybeNotify<Vector<Action>>(7U, Vector<Action>.Deserialize(reader, this.Path.GetNested(7U)), this.CritDecision, Action.Damage.OnCritDecisionUpdate, shouldNotify);
					return;
				case 8U:
					this.IsCrit = this.MaybeNotify<bool>(8U, reader.ReadBoolean(), this.IsCrit, Action.Damage.OnIsCritUpdate, shouldNotify);
					return;
				case 9U:
					this.CritBlockDecision = this.MaybeNotify<Vector<Action>>(9U, Vector<Action>.Deserialize(reader, this.Path.GetNested(9U)), this.CritBlockDecision, Action.Damage.OnCritBlockDecisionUpdate, shouldNotify);
					return;
				case 10U:
					this.IsCritBlocked = this.MaybeNotify<bool>(10U, reader.ReadBoolean(), this.IsCritBlocked, Action.Damage.OnIsCritBlockedUpdate, shouldNotify);
					return;
				case 11U:
					this.BeforeDamage = this.MaybeNotify<Vector<Action>>(11U, Vector<Action>.Deserialize(reader, this.Path.GetNested(11U)), this.BeforeDamage, Action.Damage.OnBeforeDamageUpdate, shouldNotify);
					return;
				case 12U:
					this.TheDamage = this.MaybeNotify<Vector<Action>>(12U, Vector<Action>.Deserialize(reader, this.Path.GetNested(12U)), this.TheDamage, Action.Damage.OnTheDamageUpdate, shouldNotify);
					return;
				case 13U:
					this.OutputDamage = this.MaybeNotify<uint>(13U, reader.ReadUInt32(), this.OutputDamage, Action.Damage.OnOutputDamageUpdate, shouldNotify);
					return;
				case 14U:
					this.AfterDamage = this.MaybeNotify<Vector<Action>>(14U, Vector<Action>.Deserialize(reader, this.Path.GetNested(14U)), this.AfterDamage, Action.Damage.OnAfterDamageUpdate, shouldNotify);
					return;
				case 16U:
					this.AfterDeathExecution = this.MaybeNotify<Vector<Action>>(16U, Vector<Action>.Deserialize(reader, this.Path.GetNested(16U)), this.AfterDeathExecution, Action.Damage.OnAfterDeathExecutionUpdate, shouldNotify);
					return;
				case 17U:
					this.LostHp = this.MaybeNotify<uint>(17U, reader.ReadUInt32(), this.LostHp, Action.Damage.OnLostHpUpdate, shouldNotify);
					return;
				case 18U:
					this.ShieldBlockedDamage = this.MaybeNotify<uint>(18U, reader.ReadUInt32(), this.ShieldBlockedDamage, Action.Damage.OnShieldBlockedDamageUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06000FB1 RID: 4017 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000FB2 RID: 4018 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000FB3 RID: 4019 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000FB4 RID: 4020 RVA: 0x0002A3C0 File Offset: 0x000285C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.Damage>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.Damage> e = new FieldUpdateEventArgs<TValue, Action.Damage>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200021F RID: 543
		public sealed class EnergyGain : IAction, IState
		{
			// Token: 0x1700051B RID: 1307
			// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0002A3E9 File Offset: 0x000285E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x1700051C RID: 1308
			// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x0002A3F1 File Offset: 0x000285F1
			// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x0002A3F9 File Offset: 0x000285F9
			public uint PlayerIndex { get; set; }

			// Token: 0x1700051D RID: 1309
			// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0002A402 File Offset: 0x00028602
			// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x0002A40A File Offset: 0x0002860A
			public Vector<Action> BeforeGain { get; set; }

			// Token: 0x1700051E RID: 1310
			// (get) Token: 0x06000FBA RID: 4026 RVA: 0x0002A413 File Offset: 0x00028613
			// (set) Token: 0x06000FBB RID: 4027 RVA: 0x0002A41B File Offset: 0x0002861B
			public bool IsBlocked { get; set; }

			// Token: 0x1700051F RID: 1311
			// (get) Token: 0x06000FBC RID: 4028 RVA: 0x0002A424 File Offset: 0x00028624
			// (set) Token: 0x06000FBD RID: 4029 RVA: 0x0002A42C File Offset: 0x0002862C
			public Vector<Action> Gain { get; set; }

			// Token: 0x17000520 RID: 1312
			// (get) Token: 0x06000FBE RID: 4030 RVA: 0x0002A435 File Offset: 0x00028635
			// (set) Token: 0x06000FBF RID: 4031 RVA: 0x0002A43D File Offset: 0x0002863D
			public byte EnergyAmount { get; set; }

			// Token: 0x17000521 RID: 1313
			// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x0002A446 File Offset: 0x00028646
			// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x0002A44E File Offset: 0x0002864E
			public Vector<Action> AfterGain { get; set; }

			// Token: 0x06000FC2 RID: 4034 RVA: 0x0002A457 File Offset: 0x00028657
			public EnergyGain() : this(null)
			{
			}

			// Token: 0x06000FC3 RID: 4035 RVA: 0x0002A460 File Offset: 0x00028660
			internal EnergyGain(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeGain = new Vector<Action>(this.Path.GetNested(1U), null);
				this.Gain = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterGain = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x14000048 RID: 72
			// (add) Token: 0x06000FC4 RID: 4036 RVA: 0x0002A4CC File Offset: 0x000286CC
			// (remove) Token: 0x06000FC5 RID: 4037 RVA: 0x0002A500 File Offset: 0x00028700
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.EnergyGain>> OnPlayerIndexUpdate;

			// Token: 0x14000049 RID: 73
			// (add) Token: 0x06000FC6 RID: 4038 RVA: 0x0002A534 File Offset: 0x00028734
			// (remove) Token: 0x06000FC7 RID: 4039 RVA: 0x0002A568 File Offset: 0x00028768
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyGain>> OnBeforeGainUpdate;

			// Token: 0x1400004A RID: 74
			// (add) Token: 0x06000FC8 RID: 4040 RVA: 0x0002A59C File Offset: 0x0002879C
			// (remove) Token: 0x06000FC9 RID: 4041 RVA: 0x0002A5D0 File Offset: 0x000287D0
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.EnergyGain>> OnIsBlockedUpdate;

			// Token: 0x1400004B RID: 75
			// (add) Token: 0x06000FCA RID: 4042 RVA: 0x0002A604 File Offset: 0x00028804
			// (remove) Token: 0x06000FCB RID: 4043 RVA: 0x0002A638 File Offset: 0x00028838
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyGain>> OnGainUpdate;

			// Token: 0x1400004C RID: 76
			// (add) Token: 0x06000FCC RID: 4044 RVA: 0x0002A66C File Offset: 0x0002886C
			// (remove) Token: 0x06000FCD RID: 4045 RVA: 0x0002A6A0 File Offset: 0x000288A0
			public static event EventHandler<FieldUpdateEventArgs<byte, Action.EnergyGain>> OnEnergyAmountUpdate;

			// Token: 0x1400004D RID: 77
			// (add) Token: 0x06000FCE RID: 4046 RVA: 0x0002A6D4 File Offset: 0x000288D4
			// (remove) Token: 0x06000FCF RID: 4047 RVA: 0x0002A708 File Offset: 0x00028908
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyGain>> OnAfterGainUpdate;

			// Token: 0x06000FD0 RID: 4048 RVA: 0x0002A73B File Offset: 0x0002893B
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.EnergyGain.OnPlayerIndexUpdate = null;
			}

			// Token: 0x06000FD1 RID: 4049 RVA: 0x0002A743 File Offset: 0x00028943
			public static void ClearBeforeGainUpdateHandlers()
			{
				Action.EnergyGain.OnBeforeGainUpdate = null;
			}

			// Token: 0x06000FD2 RID: 4050 RVA: 0x0002A74B File Offset: 0x0002894B
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.EnergyGain.OnIsBlockedUpdate = null;
			}

			// Token: 0x06000FD3 RID: 4051 RVA: 0x0002A753 File Offset: 0x00028953
			public static void ClearGainUpdateHandlers()
			{
				Action.EnergyGain.OnGainUpdate = null;
			}

			// Token: 0x06000FD4 RID: 4052 RVA: 0x0002A75B File Offset: 0x0002895B
			public static void ClearEnergyAmountUpdateHandlers()
			{
				Action.EnergyGain.OnEnergyAmountUpdate = null;
			}

			// Token: 0x06000FD5 RID: 4053 RVA: 0x0002A763 File Offset: 0x00028963
			public static void ClearAfterGainUpdateHandlers()
			{
				Action.EnergyGain.OnAfterGainUpdate = null;
			}

			// Token: 0x06000FD6 RID: 4054 RVA: 0x0002A76B File Offset: 0x0002896B
			public static void ClearUpdateHandlers()
			{
				Action.EnergyGain.OnPlayerIndexUpdate = null;
				Action.EnergyGain.OnBeforeGainUpdate = null;
				Action.EnergyGain.OnIsBlockedUpdate = null;
				Action.EnergyGain.OnGainUpdate = null;
				Action.EnergyGain.OnEnergyAmountUpdate = null;
				Action.EnergyGain.OnAfterGainUpdate = null;
			}

			// Token: 0x06000FD7 RID: 4055 RVA: 0x0002A791 File Offset: 0x00028991
			internal static Action.EnergyGain Deserialize(IReader reader, Path path = null)
			{
				Action.EnergyGain energyGain = new Action.EnergyGain(path);
				energyGain.Replace(reader, false);
				return energyGain;
			}

			// Token: 0x06000FD8 RID: 4056 RVA: 0x0002A7A4 File Offset: 0x000289A4
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06000FD9 RID: 4057 RVA: 0x0002A804 File Offset: 0x00028A04
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.BeforeGain;
				case 3U:
					return this.Gain;
				case 5U:
					return this.AfterGain;
				}
				return null;
			}

			// Token: 0x06000FDA RID: 4058 RVA: 0x0002A83C File Offset: 0x00028A3C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.EnergyGain.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeGain = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeGain, Action.EnergyGain.OnBeforeGainUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.EnergyGain.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.Gain = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.Gain, Action.EnergyGain.OnGainUpdate, shouldNotify);
					return;
				case 4U:
					this.EnergyAmount = this.MaybeNotify<byte>(4U, reader.ReadByte(), this.EnergyAmount, Action.EnergyGain.OnEnergyAmountUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterGain = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterGain, Action.EnergyGain.OnAfterGainUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06000FDB RID: 4059 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000FDC RID: 4060 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000FDD RID: 4061 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000FDE RID: 4062 RVA: 0x0002A960 File Offset: 0x00028B60
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.EnergyGain>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.EnergyGain> e = new FieldUpdateEventArgs<TValue, Action.EnergyGain>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000220 RID: 544
		public sealed class EnergyLoss : IAction, IState
		{
			// Token: 0x17000522 RID: 1314
			// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0002A989 File Offset: 0x00028B89
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000523 RID: 1315
			// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x0002A991 File Offset: 0x00028B91
			// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x0002A999 File Offset: 0x00028B99
			public uint PlayerIndex { get; set; }

			// Token: 0x17000524 RID: 1316
			// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0002A9A2 File Offset: 0x00028BA2
			// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x0002A9AA File Offset: 0x00028BAA
			public Vector<Action> BeforeLoss { get; set; }

			// Token: 0x17000525 RID: 1317
			// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x0002A9B3 File Offset: 0x00028BB3
			// (set) Token: 0x06000FE5 RID: 4069 RVA: 0x0002A9BB File Offset: 0x00028BBB
			public bool IsBlocked { get; set; }

			// Token: 0x17000526 RID: 1318
			// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x0002A9C4 File Offset: 0x00028BC4
			// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x0002A9CC File Offset: 0x00028BCC
			public Vector<Action> Loss { get; set; }

			// Token: 0x17000527 RID: 1319
			// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x0002A9D5 File Offset: 0x00028BD5
			// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x0002A9DD File Offset: 0x00028BDD
			public byte EnergyAmount { get; set; }

			// Token: 0x17000528 RID: 1320
			// (get) Token: 0x06000FEA RID: 4074 RVA: 0x0002A9E6 File Offset: 0x00028BE6
			// (set) Token: 0x06000FEB RID: 4075 RVA: 0x0002A9EE File Offset: 0x00028BEE
			public Vector<Action> AfterLoss { get; set; }

			// Token: 0x06000FEC RID: 4076 RVA: 0x0002A9F7 File Offset: 0x00028BF7
			public EnergyLoss() : this(null)
			{
			}

			// Token: 0x06000FED RID: 4077 RVA: 0x0002AA00 File Offset: 0x00028C00
			internal EnergyLoss(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeLoss = new Vector<Action>(this.Path.GetNested(1U), null);
				this.Loss = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterLoss = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x1400004E RID: 78
			// (add) Token: 0x06000FEE RID: 4078 RVA: 0x0002AA6C File Offset: 0x00028C6C
			// (remove) Token: 0x06000FEF RID: 4079 RVA: 0x0002AAA0 File Offset: 0x00028CA0
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.EnergyLoss>> OnPlayerIndexUpdate;

			// Token: 0x1400004F RID: 79
			// (add) Token: 0x06000FF0 RID: 4080 RVA: 0x0002AAD4 File Offset: 0x00028CD4
			// (remove) Token: 0x06000FF1 RID: 4081 RVA: 0x0002AB08 File Offset: 0x00028D08
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyLoss>> OnBeforeLossUpdate;

			// Token: 0x14000050 RID: 80
			// (add) Token: 0x06000FF2 RID: 4082 RVA: 0x0002AB3C File Offset: 0x00028D3C
			// (remove) Token: 0x06000FF3 RID: 4083 RVA: 0x0002AB70 File Offset: 0x00028D70
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.EnergyLoss>> OnIsBlockedUpdate;

			// Token: 0x14000051 RID: 81
			// (add) Token: 0x06000FF4 RID: 4084 RVA: 0x0002ABA4 File Offset: 0x00028DA4
			// (remove) Token: 0x06000FF5 RID: 4085 RVA: 0x0002ABD8 File Offset: 0x00028DD8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyLoss>> OnLossUpdate;

			// Token: 0x14000052 RID: 82
			// (add) Token: 0x06000FF6 RID: 4086 RVA: 0x0002AC0C File Offset: 0x00028E0C
			// (remove) Token: 0x06000FF7 RID: 4087 RVA: 0x0002AC40 File Offset: 0x00028E40
			public static event EventHandler<FieldUpdateEventArgs<byte, Action.EnergyLoss>> OnEnergyAmountUpdate;

			// Token: 0x14000053 RID: 83
			// (add) Token: 0x06000FF8 RID: 4088 RVA: 0x0002AC74 File Offset: 0x00028E74
			// (remove) Token: 0x06000FF9 RID: 4089 RVA: 0x0002ACA8 File Offset: 0x00028EA8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyLoss>> OnAfterLossUpdate;

			// Token: 0x06000FFA RID: 4090 RVA: 0x0002ACDB File Offset: 0x00028EDB
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.EnergyLoss.OnPlayerIndexUpdate = null;
			}

			// Token: 0x06000FFB RID: 4091 RVA: 0x0002ACE3 File Offset: 0x00028EE3
			public static void ClearBeforeLossUpdateHandlers()
			{
				Action.EnergyLoss.OnBeforeLossUpdate = null;
			}

			// Token: 0x06000FFC RID: 4092 RVA: 0x0002ACEB File Offset: 0x00028EEB
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.EnergyLoss.OnIsBlockedUpdate = null;
			}

			// Token: 0x06000FFD RID: 4093 RVA: 0x0002ACF3 File Offset: 0x00028EF3
			public static void ClearLossUpdateHandlers()
			{
				Action.EnergyLoss.OnLossUpdate = null;
			}

			// Token: 0x06000FFE RID: 4094 RVA: 0x0002ACFB File Offset: 0x00028EFB
			public static void ClearEnergyAmountUpdateHandlers()
			{
				Action.EnergyLoss.OnEnergyAmountUpdate = null;
			}

			// Token: 0x06000FFF RID: 4095 RVA: 0x0002AD03 File Offset: 0x00028F03
			public static void ClearAfterLossUpdateHandlers()
			{
				Action.EnergyLoss.OnAfterLossUpdate = null;
			}

			// Token: 0x06001000 RID: 4096 RVA: 0x0002AD0B File Offset: 0x00028F0B
			public static void ClearUpdateHandlers()
			{
				Action.EnergyLoss.OnPlayerIndexUpdate = null;
				Action.EnergyLoss.OnBeforeLossUpdate = null;
				Action.EnergyLoss.OnIsBlockedUpdate = null;
				Action.EnergyLoss.OnLossUpdate = null;
				Action.EnergyLoss.OnEnergyAmountUpdate = null;
				Action.EnergyLoss.OnAfterLossUpdate = null;
			}

			// Token: 0x06001001 RID: 4097 RVA: 0x0002AD31 File Offset: 0x00028F31
			internal static Action.EnergyLoss Deserialize(IReader reader, Path path = null)
			{
				Action.EnergyLoss energyLoss = new Action.EnergyLoss(path);
				energyLoss.Replace(reader, false);
				return energyLoss;
			}

			// Token: 0x06001002 RID: 4098 RVA: 0x0002AD44 File Offset: 0x00028F44
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001003 RID: 4099 RVA: 0x0002ADA4 File Offset: 0x00028FA4
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.BeforeLoss;
				case 3U:
					return this.Loss;
				case 5U:
					return this.AfterLoss;
				}
				return null;
			}

			// Token: 0x06001004 RID: 4100 RVA: 0x0002ADDC File Offset: 0x00028FDC
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.EnergyLoss.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeLoss = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeLoss, Action.EnergyLoss.OnBeforeLossUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.EnergyLoss.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.Loss = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.Loss, Action.EnergyLoss.OnLossUpdate, shouldNotify);
					return;
				case 4U:
					this.EnergyAmount = this.MaybeNotify<byte>(4U, reader.ReadByte(), this.EnergyAmount, Action.EnergyLoss.OnEnergyAmountUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterLoss = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterLoss, Action.EnergyLoss.OnAfterLossUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001005 RID: 4101 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001006 RID: 4102 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001007 RID: 4103 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001008 RID: 4104 RVA: 0x0002AF00 File Offset: 0x00029100
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.EnergyLoss>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.EnergyLoss> e = new FieldUpdateEventArgs<TValue, Action.EnergyLoss>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000221 RID: 545
		public sealed class EnergyTransfer : IAction, IState
		{
			// Token: 0x17000529 RID: 1321
			// (get) Token: 0x06001009 RID: 4105 RVA: 0x0002AF29 File Offset: 0x00029129
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x1700052A RID: 1322
			// (get) Token: 0x0600100A RID: 4106 RVA: 0x0002AF31 File Offset: 0x00029131
			// (set) Token: 0x0600100B RID: 4107 RVA: 0x0002AF39 File Offset: 0x00029139
			public uint FromPlayerIndex { get; set; }

			// Token: 0x1700052B RID: 1323
			// (get) Token: 0x0600100C RID: 4108 RVA: 0x0002AF42 File Offset: 0x00029142
			// (set) Token: 0x0600100D RID: 4109 RVA: 0x0002AF4A File Offset: 0x0002914A
			public uint ToPlayerIndex { get; set; }

			// Token: 0x1700052C RID: 1324
			// (get) Token: 0x0600100E RID: 4110 RVA: 0x0002AF53 File Offset: 0x00029153
			// (set) Token: 0x0600100F RID: 4111 RVA: 0x0002AF5B File Offset: 0x0002915B
			public Vector<Action> BeforeTransfer { get; set; }

			// Token: 0x1700052D RID: 1325
			// (get) Token: 0x06001010 RID: 4112 RVA: 0x0002AF64 File Offset: 0x00029164
			// (set) Token: 0x06001011 RID: 4113 RVA: 0x0002AF6C File Offset: 0x0002916C
			public bool IsBlocked { get; set; }

			// Token: 0x1700052E RID: 1326
			// (get) Token: 0x06001012 RID: 4114 RVA: 0x0002AF75 File Offset: 0x00029175
			// (set) Token: 0x06001013 RID: 4115 RVA: 0x0002AF7D File Offset: 0x0002917D
			public Vector<Action> Transfer { get; set; }

			// Token: 0x1700052F RID: 1327
			// (get) Token: 0x06001014 RID: 4116 RVA: 0x0002AF86 File Offset: 0x00029186
			// (set) Token: 0x06001015 RID: 4117 RVA: 0x0002AF8E File Offset: 0x0002918E
			public byte EnergyAmount { get; set; }

			// Token: 0x17000530 RID: 1328
			// (get) Token: 0x06001016 RID: 4118 RVA: 0x0002AF97 File Offset: 0x00029197
			// (set) Token: 0x06001017 RID: 4119 RVA: 0x0002AF9F File Offset: 0x0002919F
			public Vector<Action> AfterTransfer { get; set; }

			// Token: 0x06001018 RID: 4120 RVA: 0x0002AFA8 File Offset: 0x000291A8
			public EnergyTransfer() : this(null)
			{
			}

			// Token: 0x06001019 RID: 4121 RVA: 0x0002AFB4 File Offset: 0x000291B4
			internal EnergyTransfer(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeTransfer = new Vector<Action>(this.Path.GetNested(2U), null);
				this.Transfer = new Vector<Action>(this.Path.GetNested(4U), null);
				this.AfterTransfer = new Vector<Action>(this.Path.GetNested(6U), null);
			}

			// Token: 0x14000054 RID: 84
			// (add) Token: 0x0600101A RID: 4122 RVA: 0x0002B020 File Offset: 0x00029220
			// (remove) Token: 0x0600101B RID: 4123 RVA: 0x0002B054 File Offset: 0x00029254
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.EnergyTransfer>> OnFromPlayerIndexUpdate;

			// Token: 0x14000055 RID: 85
			// (add) Token: 0x0600101C RID: 4124 RVA: 0x0002B088 File Offset: 0x00029288
			// (remove) Token: 0x0600101D RID: 4125 RVA: 0x0002B0BC File Offset: 0x000292BC
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.EnergyTransfer>> OnToPlayerIndexUpdate;

			// Token: 0x14000056 RID: 86
			// (add) Token: 0x0600101E RID: 4126 RVA: 0x0002B0F0 File Offset: 0x000292F0
			// (remove) Token: 0x0600101F RID: 4127 RVA: 0x0002B124 File Offset: 0x00029324
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyTransfer>> OnBeforeTransferUpdate;

			// Token: 0x14000057 RID: 87
			// (add) Token: 0x06001020 RID: 4128 RVA: 0x0002B158 File Offset: 0x00029358
			// (remove) Token: 0x06001021 RID: 4129 RVA: 0x0002B18C File Offset: 0x0002938C
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.EnergyTransfer>> OnIsBlockedUpdate;

			// Token: 0x14000058 RID: 88
			// (add) Token: 0x06001022 RID: 4130 RVA: 0x0002B1C0 File Offset: 0x000293C0
			// (remove) Token: 0x06001023 RID: 4131 RVA: 0x0002B1F4 File Offset: 0x000293F4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyTransfer>> OnTransferUpdate;

			// Token: 0x14000059 RID: 89
			// (add) Token: 0x06001024 RID: 4132 RVA: 0x0002B228 File Offset: 0x00029428
			// (remove) Token: 0x06001025 RID: 4133 RVA: 0x0002B25C File Offset: 0x0002945C
			public static event EventHandler<FieldUpdateEventArgs<byte, Action.EnergyTransfer>> OnEnergyAmountUpdate;

			// Token: 0x1400005A RID: 90
			// (add) Token: 0x06001026 RID: 4134 RVA: 0x0002B290 File Offset: 0x00029490
			// (remove) Token: 0x06001027 RID: 4135 RVA: 0x0002B2C4 File Offset: 0x000294C4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyTransfer>> OnAfterTransferUpdate;

			// Token: 0x06001028 RID: 4136 RVA: 0x0002B2F7 File Offset: 0x000294F7
			public static void ClearFromPlayerIndexUpdateHandlers()
			{
				Action.EnergyTransfer.OnFromPlayerIndexUpdate = null;
			}

			// Token: 0x06001029 RID: 4137 RVA: 0x0002B2FF File Offset: 0x000294FF
			public static void ClearToPlayerIndexUpdateHandlers()
			{
				Action.EnergyTransfer.OnToPlayerIndexUpdate = null;
			}

			// Token: 0x0600102A RID: 4138 RVA: 0x0002B307 File Offset: 0x00029507
			public static void ClearBeforeTransferUpdateHandlers()
			{
				Action.EnergyTransfer.OnBeforeTransferUpdate = null;
			}

			// Token: 0x0600102B RID: 4139 RVA: 0x0002B30F File Offset: 0x0002950F
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.EnergyTransfer.OnIsBlockedUpdate = null;
			}

			// Token: 0x0600102C RID: 4140 RVA: 0x0002B317 File Offset: 0x00029517
			public static void ClearTransferUpdateHandlers()
			{
				Action.EnergyTransfer.OnTransferUpdate = null;
			}

			// Token: 0x0600102D RID: 4141 RVA: 0x0002B31F File Offset: 0x0002951F
			public static void ClearEnergyAmountUpdateHandlers()
			{
				Action.EnergyTransfer.OnEnergyAmountUpdate = null;
			}

			// Token: 0x0600102E RID: 4142 RVA: 0x0002B327 File Offset: 0x00029527
			public static void ClearAfterTransferUpdateHandlers()
			{
				Action.EnergyTransfer.OnAfterTransferUpdate = null;
			}

			// Token: 0x0600102F RID: 4143 RVA: 0x0002B32F File Offset: 0x0002952F
			public static void ClearUpdateHandlers()
			{
				Action.EnergyTransfer.OnFromPlayerIndexUpdate = null;
				Action.EnergyTransfer.OnToPlayerIndexUpdate = null;
				Action.EnergyTransfer.OnBeforeTransferUpdate = null;
				Action.EnergyTransfer.OnIsBlockedUpdate = null;
				Action.EnergyTransfer.OnTransferUpdate = null;
				Action.EnergyTransfer.OnEnergyAmountUpdate = null;
				Action.EnergyTransfer.OnAfterTransferUpdate = null;
			}

			// Token: 0x06001030 RID: 4144 RVA: 0x0002B35B File Offset: 0x0002955B
			internal static Action.EnergyTransfer Deserialize(IReader reader, Path path = null)
			{
				Action.EnergyTransfer energyTransfer = new Action.EnergyTransfer(path);
				energyTransfer.Replace(reader, false);
				return energyTransfer;
			}

			// Token: 0x06001031 RID: 4145 RVA: 0x0002B36C File Offset: 0x0002956C
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Varint);
				case 6U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001032 RID: 4146 RVA: 0x0002B3D7 File Offset: 0x000295D7
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 2U:
					return this.BeforeTransfer;
				case 4U:
					return this.Transfer;
				case 6U:
					return this.AfterTransfer;
				}
				return null;
			}

			// Token: 0x06001033 RID: 4147 RVA: 0x0002B410 File Offset: 0x00029610
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.FromPlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.FromPlayerIndex, Action.EnergyTransfer.OnFromPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.ToPlayerIndex = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.ToPlayerIndex, Action.EnergyTransfer.OnToPlayerIndexUpdate, shouldNotify);
					return;
				case 2U:
					this.BeforeTransfer = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.BeforeTransfer, Action.EnergyTransfer.OnBeforeTransferUpdate, shouldNotify);
					return;
				case 3U:
					this.IsBlocked = this.MaybeNotify<bool>(3U, reader.ReadBoolean(), this.IsBlocked, Action.EnergyTransfer.OnIsBlockedUpdate, shouldNotify);
					return;
				case 4U:
					this.Transfer = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.Transfer, Action.EnergyTransfer.OnTransferUpdate, shouldNotify);
					return;
				case 5U:
					this.EnergyAmount = this.MaybeNotify<byte>(5U, reader.ReadByte(), this.EnergyAmount, Action.EnergyTransfer.OnEnergyAmountUpdate, shouldNotify);
					return;
				case 6U:
					this.AfterTransfer = this.MaybeNotify<Vector<Action>>(6U, Vector<Action>.Deserialize(reader, this.Path.GetNested(6U)), this.AfterTransfer, Action.EnergyTransfer.OnAfterTransferUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001034 RID: 4148 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001035 RID: 4149 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001036 RID: 4150 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001037 RID: 4151 RVA: 0x0002B558 File Offset: 0x00029758
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.EnergyTransfer>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.EnergyTransfer> e = new FieldUpdateEventArgs<TValue, Action.EnergyTransfer>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000222 RID: 546
		public sealed class CardMove : IAction, IState
		{
			// Token: 0x17000531 RID: 1329
			// (get) Token: 0x06001038 RID: 4152 RVA: 0x0002B581 File Offset: 0x00029781
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000532 RID: 1330
			// (get) Token: 0x06001039 RID: 4153 RVA: 0x0002B589 File Offset: 0x00029789
			// (set) Token: 0x0600103A RID: 4154 RVA: 0x0002B591 File Offset: 0x00029791
			public CardPile SourcePile { get; set; }

			// Token: 0x17000533 RID: 1331
			// (get) Token: 0x0600103B RID: 4155 RVA: 0x0002B59A File Offset: 0x0002979A
			// (set) Token: 0x0600103C RID: 4156 RVA: 0x0002B5A2 File Offset: 0x000297A2
			public CardPile TargetPile { get; set; }

			// Token: 0x17000534 RID: 1332
			// (get) Token: 0x0600103D RID: 4157 RVA: 0x0002B5AB File Offset: 0x000297AB
			// (set) Token: 0x0600103E RID: 4158 RVA: 0x0002B5B3 File Offset: 0x000297B3
			public uint CardId { get; set; }

			// Token: 0x17000535 RID: 1333
			// (get) Token: 0x0600103F RID: 4159 RVA: 0x0002B5BC File Offset: 0x000297BC
			// (set) Token: 0x06001040 RID: 4160 RVA: 0x0002B5C4 File Offset: 0x000297C4
			public Vector<Action> BeforeCardMove { get; set; }

			// Token: 0x17000536 RID: 1334
			// (get) Token: 0x06001041 RID: 4161 RVA: 0x0002B5CD File Offset: 0x000297CD
			// (set) Token: 0x06001042 RID: 4162 RVA: 0x0002B5D5 File Offset: 0x000297D5
			public Vector<Action> Move { get; set; }

			// Token: 0x17000537 RID: 1335
			// (get) Token: 0x06001043 RID: 4163 RVA: 0x0002B5DE File Offset: 0x000297DE
			// (set) Token: 0x06001044 RID: 4164 RVA: 0x0002B5E6 File Offset: 0x000297E6
			public Vector<Action> AfterCardMove { get; set; }

			// Token: 0x06001045 RID: 4165 RVA: 0x0002B5EF File Offset: 0x000297EF
			public CardMove() : this(null)
			{
			}

			// Token: 0x06001046 RID: 4166 RVA: 0x0002B5F8 File Offset: 0x000297F8
			internal CardMove(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.SourcePile = new CardPile(this.Path.GetNested(0U));
				this.TargetPile = new CardPile(this.Path.GetNested(1U));
				this.BeforeCardMove = new Vector<Action>(this.Path.GetNested(3U), null);
				this.Move = new Vector<Action>(this.Path.GetNested(4U), null);
				this.AfterCardMove = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x1400005B RID: 91
			// (add) Token: 0x06001047 RID: 4167 RVA: 0x0002B694 File Offset: 0x00029894
			// (remove) Token: 0x06001048 RID: 4168 RVA: 0x0002B6C8 File Offset: 0x000298C8
			public static event EventHandler<FieldUpdateEventArgs<CardPile, Action.CardMove>> OnSourcePileUpdate;

			// Token: 0x1400005C RID: 92
			// (add) Token: 0x06001049 RID: 4169 RVA: 0x0002B6FC File Offset: 0x000298FC
			// (remove) Token: 0x0600104A RID: 4170 RVA: 0x0002B730 File Offset: 0x00029930
			public static event EventHandler<FieldUpdateEventArgs<CardPile, Action.CardMove>> OnTargetPileUpdate;

			// Token: 0x1400005D RID: 93
			// (add) Token: 0x0600104B RID: 4171 RVA: 0x0002B764 File Offset: 0x00029964
			// (remove) Token: 0x0600104C RID: 4172 RVA: 0x0002B798 File Offset: 0x00029998
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardMove>> OnCardIdUpdate;

			// Token: 0x1400005E RID: 94
			// (add) Token: 0x0600104D RID: 4173 RVA: 0x0002B7CC File Offset: 0x000299CC
			// (remove) Token: 0x0600104E RID: 4174 RVA: 0x0002B800 File Offset: 0x00029A00
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardMove>> OnBeforeCardMoveUpdate;

			// Token: 0x1400005F RID: 95
			// (add) Token: 0x0600104F RID: 4175 RVA: 0x0002B834 File Offset: 0x00029A34
			// (remove) Token: 0x06001050 RID: 4176 RVA: 0x0002B868 File Offset: 0x00029A68
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardMove>> OnMoveUpdate;

			// Token: 0x14000060 RID: 96
			// (add) Token: 0x06001051 RID: 4177 RVA: 0x0002B89C File Offset: 0x00029A9C
			// (remove) Token: 0x06001052 RID: 4178 RVA: 0x0002B8D0 File Offset: 0x00029AD0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardMove>> OnAfterCardMoveUpdate;

			// Token: 0x06001053 RID: 4179 RVA: 0x0002B903 File Offset: 0x00029B03
			public static void ClearSourcePileUpdateHandlers()
			{
				Action.CardMove.OnSourcePileUpdate = null;
			}

			// Token: 0x06001054 RID: 4180 RVA: 0x0002B90B File Offset: 0x00029B0B
			public static void ClearTargetPileUpdateHandlers()
			{
				Action.CardMove.OnTargetPileUpdate = null;
			}

			// Token: 0x06001055 RID: 4181 RVA: 0x0002B913 File Offset: 0x00029B13
			public static void ClearCardIdUpdateHandlers()
			{
				Action.CardMove.OnCardIdUpdate = null;
			}

			// Token: 0x06001056 RID: 4182 RVA: 0x0002B91B File Offset: 0x00029B1B
			public static void ClearBeforeCardMoveUpdateHandlers()
			{
				Action.CardMove.OnBeforeCardMoveUpdate = null;
			}

			// Token: 0x06001057 RID: 4183 RVA: 0x0002B923 File Offset: 0x00029B23
			public static void ClearMoveUpdateHandlers()
			{
				Action.CardMove.OnMoveUpdate = null;
			}

			// Token: 0x06001058 RID: 4184 RVA: 0x0002B92B File Offset: 0x00029B2B
			public static void ClearAfterCardMoveUpdateHandlers()
			{
				Action.CardMove.OnAfterCardMoveUpdate = null;
			}

			// Token: 0x06001059 RID: 4185 RVA: 0x0002B933 File Offset: 0x00029B33
			public static void ClearUpdateHandlers()
			{
				Action.CardMove.OnSourcePileUpdate = null;
				Action.CardMove.OnTargetPileUpdate = null;
				Action.CardMove.OnCardIdUpdate = null;
				Action.CardMove.OnBeforeCardMoveUpdate = null;
				Action.CardMove.OnMoveUpdate = null;
				Action.CardMove.OnAfterCardMoveUpdate = null;
			}

			// Token: 0x0600105A RID: 4186 RVA: 0x0002B959 File Offset: 0x00029B59
			internal static Action.CardMove Deserialize(IReader reader, Path path = null)
			{
				Action.CardMove cardMove = new Action.CardMove(path);
				cardMove.Replace(reader, false);
				return cardMove;
			}

			// Token: 0x0600105B RID: 4187 RVA: 0x0002B96C File Offset: 0x00029B6C
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x0600105C RID: 4188 RVA: 0x0002B9CC File Offset: 0x00029BCC
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.SourcePile;
				case 1U:
					return this.TargetPile;
				case 3U:
					return this.BeforeCardMove;
				case 4U:
					return this.Move;
				case 5U:
					return this.AfterCardMove;
				}
				return null;
			}

			// Token: 0x0600105D RID: 4189 RVA: 0x0002BA20 File Offset: 0x00029C20
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.SourcePile = this.MaybeNotify<CardPile>(0U, CardPile.Deserialize(reader, this.Path.GetNested(0U)), this.SourcePile, Action.CardMove.OnSourcePileUpdate, shouldNotify);
					return;
				case 1U:
					this.TargetPile = this.MaybeNotify<CardPile>(1U, CardPile.Deserialize(reader, this.Path.GetNested(1U)), this.TargetPile, Action.CardMove.OnTargetPileUpdate, shouldNotify);
					return;
				case 2U:
					this.CardId = this.MaybeNotify<uint>(2U, reader.ReadUInt32(), this.CardId, Action.CardMove.OnCardIdUpdate, shouldNotify);
					return;
				case 3U:
					this.BeforeCardMove = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.BeforeCardMove, Action.CardMove.OnBeforeCardMoveUpdate, shouldNotify);
					return;
				case 4U:
					this.Move = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.Move, Action.CardMove.OnMoveUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterCardMove = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterCardMove, Action.CardMove.OnAfterCardMoveUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x0600105E RID: 4190 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600105F RID: 4191 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001060 RID: 4192 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001061 RID: 4193 RVA: 0x0002BB5C File Offset: 0x00029D5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CardMove>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CardMove> e = new FieldUpdateEventArgs<TValue, Action.CardMove>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000223 RID: 547
		public sealed class PileMove : IAction, IState
		{
			// Token: 0x17000538 RID: 1336
			// (get) Token: 0x06001062 RID: 4194 RVA: 0x0002BB85 File Offset: 0x00029D85
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000539 RID: 1337
			// (get) Token: 0x06001063 RID: 4195 RVA: 0x0002BB8D File Offset: 0x00029D8D
			// (set) Token: 0x06001064 RID: 4196 RVA: 0x0002BB95 File Offset: 0x00029D95
			public CardPile SourcePile { get; set; }

			// Token: 0x1700053A RID: 1338
			// (get) Token: 0x06001065 RID: 4197 RVA: 0x0002BB9E File Offset: 0x00029D9E
			// (set) Token: 0x06001066 RID: 4198 RVA: 0x0002BBA6 File Offset: 0x00029DA6
			public CardPile TargetPile { get; set; }

			// Token: 0x1700053B RID: 1339
			// (get) Token: 0x06001067 RID: 4199 RVA: 0x0002BBAF File Offset: 0x00029DAF
			// (set) Token: 0x06001068 RID: 4200 RVA: 0x0002BBB7 File Offset: 0x00029DB7
			public uint NumCards { get; set; }

			// Token: 0x1700053C RID: 1340
			// (get) Token: 0x06001069 RID: 4201 RVA: 0x0002BBC0 File Offset: 0x00029DC0
			// (set) Token: 0x0600106A RID: 4202 RVA: 0x0002BBC8 File Offset: 0x00029DC8
			public Vector<Action> Move { get; set; }

			// Token: 0x0600106B RID: 4203 RVA: 0x0002BBD1 File Offset: 0x00029DD1
			public PileMove() : this(null)
			{
			}

			// Token: 0x0600106C RID: 4204 RVA: 0x0002BBDC File Offset: 0x00029DDC
			internal PileMove(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.SourcePile = new CardPile(this.Path.GetNested(0U));
				this.TargetPile = new CardPile(this.Path.GetNested(1U));
				this.Move = new Vector<Action>(this.Path.GetNested(3U), null);
			}

			// Token: 0x14000061 RID: 97
			// (add) Token: 0x0600106D RID: 4205 RVA: 0x0002BC48 File Offset: 0x00029E48
			// (remove) Token: 0x0600106E RID: 4206 RVA: 0x0002BC7C File Offset: 0x00029E7C
			public static event EventHandler<FieldUpdateEventArgs<CardPile, Action.PileMove>> OnSourcePileUpdate;

			// Token: 0x14000062 RID: 98
			// (add) Token: 0x0600106F RID: 4207 RVA: 0x0002BCB0 File Offset: 0x00029EB0
			// (remove) Token: 0x06001070 RID: 4208 RVA: 0x0002BCE4 File Offset: 0x00029EE4
			public static event EventHandler<FieldUpdateEventArgs<CardPile, Action.PileMove>> OnTargetPileUpdate;

			// Token: 0x14000063 RID: 99
			// (add) Token: 0x06001071 RID: 4209 RVA: 0x0002BD18 File Offset: 0x00029F18
			// (remove) Token: 0x06001072 RID: 4210 RVA: 0x0002BD4C File Offset: 0x00029F4C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.PileMove>> OnNumCardsUpdate;

			// Token: 0x14000064 RID: 100
			// (add) Token: 0x06001073 RID: 4211 RVA: 0x0002BD80 File Offset: 0x00029F80
			// (remove) Token: 0x06001074 RID: 4212 RVA: 0x0002BDB4 File Offset: 0x00029FB4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.PileMove>> OnMoveUpdate;

			// Token: 0x06001075 RID: 4213 RVA: 0x0002BDE7 File Offset: 0x00029FE7
			public static void ClearSourcePileUpdateHandlers()
			{
				Action.PileMove.OnSourcePileUpdate = null;
			}

			// Token: 0x06001076 RID: 4214 RVA: 0x0002BDEF File Offset: 0x00029FEF
			public static void ClearTargetPileUpdateHandlers()
			{
				Action.PileMove.OnTargetPileUpdate = null;
			}

			// Token: 0x06001077 RID: 4215 RVA: 0x0002BDF7 File Offset: 0x00029FF7
			public static void ClearNumCardsUpdateHandlers()
			{
				Action.PileMove.OnNumCardsUpdate = null;
			}

			// Token: 0x06001078 RID: 4216 RVA: 0x0002BDFF File Offset: 0x00029FFF
			public static void ClearMoveUpdateHandlers()
			{
				Action.PileMove.OnMoveUpdate = null;
			}

			// Token: 0x06001079 RID: 4217 RVA: 0x0002BE07 File Offset: 0x0002A007
			public static void ClearUpdateHandlers()
			{
				Action.PileMove.OnSourcePileUpdate = null;
				Action.PileMove.OnTargetPileUpdate = null;
				Action.PileMove.OnNumCardsUpdate = null;
				Action.PileMove.OnMoveUpdate = null;
			}

			// Token: 0x0600107A RID: 4218 RVA: 0x0002BE21 File Offset: 0x0002A021
			internal static Action.PileMove Deserialize(IReader reader, Path path = null)
			{
				Action.PileMove pileMove = new Action.PileMove(path);
				pileMove.Replace(reader, false);
				return pileMove;
			}

			// Token: 0x0600107B RID: 4219 RVA: 0x0002BE34 File Offset: 0x0002A034
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x0600107C RID: 4220 RVA: 0x0002BE7E File Offset: 0x0002A07E
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.SourcePile;
				case 1U:
					return this.TargetPile;
				case 3U:
					return this.Move;
				}
				return null;
			}

			// Token: 0x0600107D RID: 4221 RVA: 0x0002BEB0 File Offset: 0x0002A0B0
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.SourcePile = this.MaybeNotify<CardPile>(0U, CardPile.Deserialize(reader, this.Path.GetNested(0U)), this.SourcePile, Action.PileMove.OnSourcePileUpdate, shouldNotify);
					return;
				case 1U:
					this.TargetPile = this.MaybeNotify<CardPile>(1U, CardPile.Deserialize(reader, this.Path.GetNested(1U)), this.TargetPile, Action.PileMove.OnTargetPileUpdate, shouldNotify);
					return;
				case 2U:
					this.NumCards = this.MaybeNotify<uint>(2U, reader.ReadUInt32(), this.NumCards, Action.PileMove.OnNumCardsUpdate, shouldNotify);
					return;
				case 3U:
					this.Move = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.Move, Action.PileMove.OnMoveUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x0600107E RID: 4222 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600107F RID: 4223 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001080 RID: 4224 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001081 RID: 4225 RVA: 0x0002BF88 File Offset: 0x0002A188
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.PileMove>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.PileMove> e = new FieldUpdateEventArgs<TValue, Action.PileMove>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000224 RID: 548
		public sealed class CardDraw : IAction, IState
		{
			// Token: 0x1700053D RID: 1341
			// (get) Token: 0x06001082 RID: 4226 RVA: 0x0002BFB1 File Offset: 0x0002A1B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x1700053E RID: 1342
			// (get) Token: 0x06001083 RID: 4227 RVA: 0x0002BFB9 File Offset: 0x0002A1B9
			// (set) Token: 0x06001084 RID: 4228 RVA: 0x0002BFC1 File Offset: 0x0002A1C1
			public uint PlayerIndex { get; set; }

			// Token: 0x1700053F RID: 1343
			// (get) Token: 0x06001085 RID: 4229 RVA: 0x0002BFCA File Offset: 0x0002A1CA
			// (set) Token: 0x06001086 RID: 4230 RVA: 0x0002BFD2 File Offset: 0x0002A1D2
			public bool FullCardsInHand { get; set; }

			// Token: 0x17000540 RID: 1344
			// (get) Token: 0x06001087 RID: 4231 RVA: 0x0002BFDB File Offset: 0x0002A1DB
			// (set) Token: 0x06001088 RID: 4232 RVA: 0x0002BFE3 File Offset: 0x0002A1E3
			public Vector<Action> Reshuffle { get; set; }

			// Token: 0x17000541 RID: 1345
			// (get) Token: 0x06001089 RID: 4233 RVA: 0x0002BFEC File Offset: 0x0002A1EC
			// (set) Token: 0x0600108A RID: 4234 RVA: 0x0002BFF4 File Offset: 0x0002A1F4
			public bool NoCardsLeft { get; set; }

			// Token: 0x17000542 RID: 1346
			// (get) Token: 0x0600108B RID: 4235 RVA: 0x0002BFFD File Offset: 0x0002A1FD
			// (set) Token: 0x0600108C RID: 4236 RVA: 0x0002C005 File Offset: 0x0002A205
			public Vector<Action> BeforeDraw { get; set; }

			// Token: 0x17000543 RID: 1347
			// (get) Token: 0x0600108D RID: 4237 RVA: 0x0002C00E File Offset: 0x0002A20E
			// (set) Token: 0x0600108E RID: 4238 RVA: 0x0002C016 File Offset: 0x0002A216
			public bool IsBlocked { get; set; }

			// Token: 0x17000544 RID: 1348
			// (get) Token: 0x0600108F RID: 4239 RVA: 0x0002C01F File Offset: 0x0002A21F
			// (set) Token: 0x06001090 RID: 4240 RVA: 0x0002C027 File Offset: 0x0002A227
			public Vector<Action> Draw { get; set; }

			// Token: 0x17000545 RID: 1349
			// (get) Token: 0x06001091 RID: 4241 RVA: 0x0002C030 File Offset: 0x0002A230
			// (set) Token: 0x06001092 RID: 4242 RVA: 0x0002C038 File Offset: 0x0002A238
			public Option<uint> CardId { get; set; }

			// Token: 0x17000546 RID: 1350
			// (get) Token: 0x06001093 RID: 4243 RVA: 0x0002C041 File Offset: 0x0002A241
			// (set) Token: 0x06001094 RID: 4244 RVA: 0x0002C049 File Offset: 0x0002A249
			public Vector<Action> AfterDraw { get; set; }

			// Token: 0x06001095 RID: 4245 RVA: 0x0002C052 File Offset: 0x0002A252
			public CardDraw() : this(null)
			{
			}

			// Token: 0x06001096 RID: 4246 RVA: 0x0002C05C File Offset: 0x0002A25C
			internal CardDraw(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Reshuffle = new Vector<Action>(this.Path.GetNested(1U), null);
				this.BeforeDraw = new Vector<Action>(this.Path.GetNested(3U), null);
				this.Draw = new Vector<Action>(this.Path.GetNested(5U), null);
				this.CardId = new Option<uint>(this.Path.GetNested(6U));
				this.AfterDraw = new Vector<Action>(this.Path.GetNested(7U), null);
			}

			// Token: 0x14000065 RID: 101
			// (add) Token: 0x06001097 RID: 4247 RVA: 0x0002C0F8 File Offset: 0x0002A2F8
			// (remove) Token: 0x06001098 RID: 4248 RVA: 0x0002C12C File Offset: 0x0002A32C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardDraw>> OnPlayerIndexUpdate;

			// Token: 0x14000066 RID: 102
			// (add) Token: 0x06001099 RID: 4249 RVA: 0x0002C160 File Offset: 0x0002A360
			// (remove) Token: 0x0600109A RID: 4250 RVA: 0x0002C194 File Offset: 0x0002A394
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.CardDraw>> OnFullCardsInHandUpdate;

			// Token: 0x14000067 RID: 103
			// (add) Token: 0x0600109B RID: 4251 RVA: 0x0002C1C8 File Offset: 0x0002A3C8
			// (remove) Token: 0x0600109C RID: 4252 RVA: 0x0002C1FC File Offset: 0x0002A3FC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardDraw>> OnReshuffleUpdate;

			// Token: 0x14000068 RID: 104
			// (add) Token: 0x0600109D RID: 4253 RVA: 0x0002C230 File Offset: 0x0002A430
			// (remove) Token: 0x0600109E RID: 4254 RVA: 0x0002C264 File Offset: 0x0002A464
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.CardDraw>> OnNoCardsLeftUpdate;

			// Token: 0x14000069 RID: 105
			// (add) Token: 0x0600109F RID: 4255 RVA: 0x0002C298 File Offset: 0x0002A498
			// (remove) Token: 0x060010A0 RID: 4256 RVA: 0x0002C2CC File Offset: 0x0002A4CC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardDraw>> OnBeforeDrawUpdate;

			// Token: 0x1400006A RID: 106
			// (add) Token: 0x060010A1 RID: 4257 RVA: 0x0002C300 File Offset: 0x0002A500
			// (remove) Token: 0x060010A2 RID: 4258 RVA: 0x0002C334 File Offset: 0x0002A534
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.CardDraw>> OnIsBlockedUpdate;

			// Token: 0x1400006B RID: 107
			// (add) Token: 0x060010A3 RID: 4259 RVA: 0x0002C368 File Offset: 0x0002A568
			// (remove) Token: 0x060010A4 RID: 4260 RVA: 0x0002C39C File Offset: 0x0002A59C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardDraw>> OnDrawUpdate;

			// Token: 0x1400006C RID: 108
			// (add) Token: 0x060010A5 RID: 4261 RVA: 0x0002C3D0 File Offset: 0x0002A5D0
			// (remove) Token: 0x060010A6 RID: 4262 RVA: 0x0002C404 File Offset: 0x0002A604
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.CardDraw>> OnCardIdUpdate;

			// Token: 0x1400006D RID: 109
			// (add) Token: 0x060010A7 RID: 4263 RVA: 0x0002C438 File Offset: 0x0002A638
			// (remove) Token: 0x060010A8 RID: 4264 RVA: 0x0002C46C File Offset: 0x0002A66C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardDraw>> OnAfterDrawUpdate;

			// Token: 0x060010A9 RID: 4265 RVA: 0x0002C49F File Offset: 0x0002A69F
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.CardDraw.OnPlayerIndexUpdate = null;
			}

			// Token: 0x060010AA RID: 4266 RVA: 0x0002C4A7 File Offset: 0x0002A6A7
			public static void ClearFullCardsInHandUpdateHandlers()
			{
				Action.CardDraw.OnFullCardsInHandUpdate = null;
			}

			// Token: 0x060010AB RID: 4267 RVA: 0x0002C4AF File Offset: 0x0002A6AF
			public static void ClearReshuffleUpdateHandlers()
			{
				Action.CardDraw.OnReshuffleUpdate = null;
			}

			// Token: 0x060010AC RID: 4268 RVA: 0x0002C4B7 File Offset: 0x0002A6B7
			public static void ClearNoCardsLeftUpdateHandlers()
			{
				Action.CardDraw.OnNoCardsLeftUpdate = null;
			}

			// Token: 0x060010AD RID: 4269 RVA: 0x0002C4BF File Offset: 0x0002A6BF
			public static void ClearBeforeDrawUpdateHandlers()
			{
				Action.CardDraw.OnBeforeDrawUpdate = null;
			}

			// Token: 0x060010AE RID: 4270 RVA: 0x0002C4C7 File Offset: 0x0002A6C7
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.CardDraw.OnIsBlockedUpdate = null;
			}

			// Token: 0x060010AF RID: 4271 RVA: 0x0002C4CF File Offset: 0x0002A6CF
			public static void ClearDrawUpdateHandlers()
			{
				Action.CardDraw.OnDrawUpdate = null;
			}

			// Token: 0x060010B0 RID: 4272 RVA: 0x0002C4D7 File Offset: 0x0002A6D7
			public static void ClearCardIdUpdateHandlers()
			{
				Action.CardDraw.OnCardIdUpdate = null;
			}

			// Token: 0x060010B1 RID: 4273 RVA: 0x0002C4DF File Offset: 0x0002A6DF
			public static void ClearAfterDrawUpdateHandlers()
			{
				Action.CardDraw.OnAfterDrawUpdate = null;
			}

			// Token: 0x060010B2 RID: 4274 RVA: 0x0002C4E7 File Offset: 0x0002A6E7
			public static void ClearUpdateHandlers()
			{
				Action.CardDraw.OnPlayerIndexUpdate = null;
				Action.CardDraw.OnFullCardsInHandUpdate = null;
				Action.CardDraw.OnReshuffleUpdate = null;
				Action.CardDraw.OnNoCardsLeftUpdate = null;
				Action.CardDraw.OnBeforeDrawUpdate = null;
				Action.CardDraw.OnIsBlockedUpdate = null;
				Action.CardDraw.OnDrawUpdate = null;
				Action.CardDraw.OnCardIdUpdate = null;
				Action.CardDraw.OnAfterDrawUpdate = null;
			}

			// Token: 0x060010B3 RID: 4275 RVA: 0x0002C51F File Offset: 0x0002A71F
			internal static Action.CardDraw Deserialize(IReader reader, Path path = null)
			{
				Action.CardDraw cardDraw = new Action.CardDraw(path);
				cardDraw.Replace(reader, false);
				return cardDraw;
			}

			// Token: 0x060010B4 RID: 4276 RVA: 0x0002C530 File Offset: 0x0002A730
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Sized);
				case 7U:
					return new WireType?(WireType.Sized);
				case 8U:
					return new WireType?(WireType.Varint);
				default:
					return null;
				}
			}

			// Token: 0x060010B5 RID: 4277 RVA: 0x0002C5B4 File Offset: 0x0002A7B4
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.Reshuffle;
				case 3U:
					return this.BeforeDraw;
				case 5U:
					return this.Draw;
				case 6U:
					return this.CardId;
				case 7U:
					return this.AfterDraw;
				}
				return null;
			}

			// Token: 0x060010B6 RID: 4278 RVA: 0x0002C60C File Offset: 0x0002A80C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.CardDraw.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.Reshuffle = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.Reshuffle, Action.CardDraw.OnReshuffleUpdate, shouldNotify);
					return;
				case 2U:
					this.NoCardsLeft = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.NoCardsLeft, Action.CardDraw.OnNoCardsLeftUpdate, shouldNotify);
					return;
				case 3U:
					this.BeforeDraw = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.BeforeDraw, Action.CardDraw.OnBeforeDrawUpdate, shouldNotify);
					return;
				case 4U:
					this.IsBlocked = this.MaybeNotify<bool>(4U, reader.ReadBoolean(), this.IsBlocked, Action.CardDraw.OnIsBlockedUpdate, shouldNotify);
					return;
				case 5U:
					this.Draw = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.Draw, Action.CardDraw.OnDrawUpdate, shouldNotify);
					return;
				case 6U:
					this.CardId = this.MaybeNotify<Option<uint>>(6U, Option<uint>.Deserialize(reader, this.Path.GetNested(6U)), this.CardId, Action.CardDraw.OnCardIdUpdate, shouldNotify);
					return;
				case 7U:
					this.AfterDraw = this.MaybeNotify<Vector<Action>>(7U, Vector<Action>.Deserialize(reader, this.Path.GetNested(7U)), this.AfterDraw, Action.CardDraw.OnAfterDrawUpdate, shouldNotify);
					return;
				case 8U:
					this.FullCardsInHand = this.MaybeNotify<bool>(8U, reader.ReadBoolean(), this.FullCardsInHand, Action.CardDraw.OnFullCardsInHandUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060010B7 RID: 4279 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060010B8 RID: 4280 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060010B9 RID: 4281 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060010BA RID: 4282 RVA: 0x0002C7B4 File Offset: 0x0002A9B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CardDraw>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CardDraw> e = new FieldUpdateEventArgs<TValue, Action.CardDraw>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000225 RID: 549
		public sealed class CardDiscard : IAction, IState
		{
			// Token: 0x17000547 RID: 1351
			// (get) Token: 0x060010BB RID: 4283 RVA: 0x0002C7DD File Offset: 0x0002A9DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000548 RID: 1352
			// (get) Token: 0x060010BC RID: 4284 RVA: 0x0002C7E5 File Offset: 0x0002A9E5
			// (set) Token: 0x060010BD RID: 4285 RVA: 0x0002C7ED File Offset: 0x0002A9ED
			public uint DiscarderIndex { get; set; }

			// Token: 0x17000549 RID: 1353
			// (get) Token: 0x060010BE RID: 4286 RVA: 0x0002C7F6 File Offset: 0x0002A9F6
			// (set) Token: 0x060010BF RID: 4287 RVA: 0x0002C7FE File Offset: 0x0002A9FE
			public uint OwnerIndex { get; set; }

			// Token: 0x1700054A RID: 1354
			// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0002C807 File Offset: 0x0002AA07
			// (set) Token: 0x060010C1 RID: 4289 RVA: 0x0002C80F File Offset: 0x0002AA0F
			public uint CardId { get; set; }

			// Token: 0x1700054B RID: 1355
			// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0002C818 File Offset: 0x0002AA18
			// (set) Token: 0x060010C3 RID: 4291 RVA: 0x0002C820 File Offset: 0x0002AA20
			public Vector<Action> BeforeDiscard { get; set; }

			// Token: 0x1700054C RID: 1356
			// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0002C829 File Offset: 0x0002AA29
			// (set) Token: 0x060010C5 RID: 4293 RVA: 0x0002C831 File Offset: 0x0002AA31
			public bool IsBlocked { get; set; }

			// Token: 0x1700054D RID: 1357
			// (get) Token: 0x060010C6 RID: 4294 RVA: 0x0002C83A File Offset: 0x0002AA3A
			// (set) Token: 0x060010C7 RID: 4295 RVA: 0x0002C842 File Offset: 0x0002AA42
			public Vector<Action> Discard { get; set; }

			// Token: 0x1700054E RID: 1358
			// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0002C84B File Offset: 0x0002AA4B
			// (set) Token: 0x060010C9 RID: 4297 RVA: 0x0002C853 File Offset: 0x0002AA53
			public Vector<Action> AfterDiscard { get; set; }

			// Token: 0x060010CA RID: 4298 RVA: 0x0002C85C File Offset: 0x0002AA5C
			public CardDiscard() : this(null)
			{
			}

			// Token: 0x060010CB RID: 4299 RVA: 0x0002C868 File Offset: 0x0002AA68
			internal CardDiscard(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeDiscard = new Vector<Action>(this.Path.GetNested(3U), null);
				this.Discard = new Vector<Action>(this.Path.GetNested(5U), null);
				this.AfterDiscard = new Vector<Action>(this.Path.GetNested(6U), null);
			}

			// Token: 0x1400006E RID: 110
			// (add) Token: 0x060010CC RID: 4300 RVA: 0x0002C8D4 File Offset: 0x0002AAD4
			// (remove) Token: 0x060010CD RID: 4301 RVA: 0x0002C908 File Offset: 0x0002AB08
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardDiscard>> OnDiscarderIndexUpdate;

			// Token: 0x1400006F RID: 111
			// (add) Token: 0x060010CE RID: 4302 RVA: 0x0002C93C File Offset: 0x0002AB3C
			// (remove) Token: 0x060010CF RID: 4303 RVA: 0x0002C970 File Offset: 0x0002AB70
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardDiscard>> OnOwnerIndexUpdate;

			// Token: 0x14000070 RID: 112
			// (add) Token: 0x060010D0 RID: 4304 RVA: 0x0002C9A4 File Offset: 0x0002ABA4
			// (remove) Token: 0x060010D1 RID: 4305 RVA: 0x0002C9D8 File Offset: 0x0002ABD8
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardDiscard>> OnCardIdUpdate;

			// Token: 0x14000071 RID: 113
			// (add) Token: 0x060010D2 RID: 4306 RVA: 0x0002CA0C File Offset: 0x0002AC0C
			// (remove) Token: 0x060010D3 RID: 4307 RVA: 0x0002CA40 File Offset: 0x0002AC40
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardDiscard>> OnBeforeDiscardUpdate;

			// Token: 0x14000072 RID: 114
			// (add) Token: 0x060010D4 RID: 4308 RVA: 0x0002CA74 File Offset: 0x0002AC74
			// (remove) Token: 0x060010D5 RID: 4309 RVA: 0x0002CAA8 File Offset: 0x0002ACA8
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.CardDiscard>> OnIsBlockedUpdate;

			// Token: 0x14000073 RID: 115
			// (add) Token: 0x060010D6 RID: 4310 RVA: 0x0002CADC File Offset: 0x0002ACDC
			// (remove) Token: 0x060010D7 RID: 4311 RVA: 0x0002CB10 File Offset: 0x0002AD10
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardDiscard>> OnDiscardUpdate;

			// Token: 0x14000074 RID: 116
			// (add) Token: 0x060010D8 RID: 4312 RVA: 0x0002CB44 File Offset: 0x0002AD44
			// (remove) Token: 0x060010D9 RID: 4313 RVA: 0x0002CB78 File Offset: 0x0002AD78
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardDiscard>> OnAfterDiscardUpdate;

			// Token: 0x060010DA RID: 4314 RVA: 0x0002CBAB File Offset: 0x0002ADAB
			public static void ClearDiscarderIndexUpdateHandlers()
			{
				Action.CardDiscard.OnDiscarderIndexUpdate = null;
			}

			// Token: 0x060010DB RID: 4315 RVA: 0x0002CBB3 File Offset: 0x0002ADB3
			public static void ClearOwnerIndexUpdateHandlers()
			{
				Action.CardDiscard.OnOwnerIndexUpdate = null;
			}

			// Token: 0x060010DC RID: 4316 RVA: 0x0002CBBB File Offset: 0x0002ADBB
			public static void ClearCardIdUpdateHandlers()
			{
				Action.CardDiscard.OnCardIdUpdate = null;
			}

			// Token: 0x060010DD RID: 4317 RVA: 0x0002CBC3 File Offset: 0x0002ADC3
			public static void ClearBeforeDiscardUpdateHandlers()
			{
				Action.CardDiscard.OnBeforeDiscardUpdate = null;
			}

			// Token: 0x060010DE RID: 4318 RVA: 0x0002CBCB File Offset: 0x0002ADCB
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.CardDiscard.OnIsBlockedUpdate = null;
			}

			// Token: 0x060010DF RID: 4319 RVA: 0x0002CBD3 File Offset: 0x0002ADD3
			public static void ClearDiscardUpdateHandlers()
			{
				Action.CardDiscard.OnDiscardUpdate = null;
			}

			// Token: 0x060010E0 RID: 4320 RVA: 0x0002CBDB File Offset: 0x0002ADDB
			public static void ClearAfterDiscardUpdateHandlers()
			{
				Action.CardDiscard.OnAfterDiscardUpdate = null;
			}

			// Token: 0x060010E1 RID: 4321 RVA: 0x0002CBE3 File Offset: 0x0002ADE3
			public static void ClearUpdateHandlers()
			{
				Action.CardDiscard.OnDiscarderIndexUpdate = null;
				Action.CardDiscard.OnOwnerIndexUpdate = null;
				Action.CardDiscard.OnCardIdUpdate = null;
				Action.CardDiscard.OnBeforeDiscardUpdate = null;
				Action.CardDiscard.OnIsBlockedUpdate = null;
				Action.CardDiscard.OnDiscardUpdate = null;
				Action.CardDiscard.OnAfterDiscardUpdate = null;
			}

			// Token: 0x060010E2 RID: 4322 RVA: 0x0002CC0F File Offset: 0x0002AE0F
			internal static Action.CardDiscard Deserialize(IReader reader, Path path = null)
			{
				Action.CardDiscard cardDiscard = new Action.CardDiscard(path);
				cardDiscard.Replace(reader, false);
				return cardDiscard;
			}

			// Token: 0x060010E3 RID: 4323 RVA: 0x0002CC20 File Offset: 0x0002AE20
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x060010E4 RID: 4324 RVA: 0x0002CC8B File Offset: 0x0002AE8B
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 3U:
					return this.BeforeDiscard;
				case 5U:
					return this.Discard;
				case 6U:
					return this.AfterDiscard;
				}
				return null;
			}

			// Token: 0x060010E5 RID: 4325 RVA: 0x0002CCC0 File Offset: 0x0002AEC0
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.DiscarderIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.DiscarderIndex, Action.CardDiscard.OnDiscarderIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.OwnerIndex = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.OwnerIndex, Action.CardDiscard.OnOwnerIndexUpdate, shouldNotify);
					return;
				case 2U:
					this.CardId = this.MaybeNotify<uint>(2U, reader.ReadUInt32(), this.CardId, Action.CardDiscard.OnCardIdUpdate, shouldNotify);
					return;
				case 3U:
					this.BeforeDiscard = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.BeforeDiscard, Action.CardDiscard.OnBeforeDiscardUpdate, shouldNotify);
					return;
				case 4U:
					this.IsBlocked = this.MaybeNotify<bool>(4U, reader.ReadBoolean(), this.IsBlocked, Action.CardDiscard.OnIsBlockedUpdate, shouldNotify);
					return;
				case 5U:
					this.Discard = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.Discard, Action.CardDiscard.OnDiscardUpdate, shouldNotify);
					return;
				case 6U:
					this.AfterDiscard = this.MaybeNotify<Vector<Action>>(6U, Vector<Action>.Deserialize(reader, this.Path.GetNested(6U)), this.AfterDiscard, Action.CardDiscard.OnAfterDiscardUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060010E6 RID: 4326 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060010E7 RID: 4327 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060010E8 RID: 4328 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060010E9 RID: 4329 RVA: 0x0002CE08 File Offset: 0x0002B008
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CardDiscard>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CardDiscard> e = new FieldUpdateEventArgs<TValue, Action.CardDiscard>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000226 RID: 550
		public sealed class CardBanish : IAction, IState
		{
			// Token: 0x1700054F RID: 1359
			// (get) Token: 0x060010EA RID: 4330 RVA: 0x0002CE31 File Offset: 0x0002B031
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000550 RID: 1360
			// (get) Token: 0x060010EB RID: 4331 RVA: 0x0002CE39 File Offset: 0x0002B039
			// (set) Token: 0x060010EC RID: 4332 RVA: 0x0002CE41 File Offset: 0x0002B041
			public uint BanisherIndex { get; set; }

			// Token: 0x17000551 RID: 1361
			// (get) Token: 0x060010ED RID: 4333 RVA: 0x0002CE4A File Offset: 0x0002B04A
			// (set) Token: 0x060010EE RID: 4334 RVA: 0x0002CE52 File Offset: 0x0002B052
			public uint OwnerIndex { get; set; }

			// Token: 0x17000552 RID: 1362
			// (get) Token: 0x060010EF RID: 4335 RVA: 0x0002CE5B File Offset: 0x0002B05B
			// (set) Token: 0x060010F0 RID: 4336 RVA: 0x0002CE63 File Offset: 0x0002B063
			public uint CardId { get; set; }

			// Token: 0x17000553 RID: 1363
			// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0002CE6C File Offset: 0x0002B06C
			// (set) Token: 0x060010F2 RID: 4338 RVA: 0x0002CE74 File Offset: 0x0002B074
			public Vector<Action> BeforeBanish { get; set; }

			// Token: 0x17000554 RID: 1364
			// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0002CE7D File Offset: 0x0002B07D
			// (set) Token: 0x060010F4 RID: 4340 RVA: 0x0002CE85 File Offset: 0x0002B085
			public bool IsBlocked { get; set; }

			// Token: 0x17000555 RID: 1365
			// (get) Token: 0x060010F5 RID: 4341 RVA: 0x0002CE8E File Offset: 0x0002B08E
			// (set) Token: 0x060010F6 RID: 4342 RVA: 0x0002CE96 File Offset: 0x0002B096
			public Vector<Action> Banish { get; set; }

			// Token: 0x17000556 RID: 1366
			// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0002CE9F File Offset: 0x0002B09F
			// (set) Token: 0x060010F8 RID: 4344 RVA: 0x0002CEA7 File Offset: 0x0002B0A7
			public Vector<Action> AfterBanish { get; set; }

			// Token: 0x060010F9 RID: 4345 RVA: 0x0002CEB0 File Offset: 0x0002B0B0
			public CardBanish() : this(null)
			{
			}

			// Token: 0x060010FA RID: 4346 RVA: 0x0002CEBC File Offset: 0x0002B0BC
			internal CardBanish(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeBanish = new Vector<Action>(this.Path.GetNested(3U), null);
				this.Banish = new Vector<Action>(this.Path.GetNested(5U), null);
				this.AfterBanish = new Vector<Action>(this.Path.GetNested(6U), null);
			}

			// Token: 0x14000075 RID: 117
			// (add) Token: 0x060010FB RID: 4347 RVA: 0x0002CF28 File Offset: 0x0002B128
			// (remove) Token: 0x060010FC RID: 4348 RVA: 0x0002CF5C File Offset: 0x0002B15C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardBanish>> OnBanisherIndexUpdate;

			// Token: 0x14000076 RID: 118
			// (add) Token: 0x060010FD RID: 4349 RVA: 0x0002CF90 File Offset: 0x0002B190
			// (remove) Token: 0x060010FE RID: 4350 RVA: 0x0002CFC4 File Offset: 0x0002B1C4
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardBanish>> OnOwnerIndexUpdate;

			// Token: 0x14000077 RID: 119
			// (add) Token: 0x060010FF RID: 4351 RVA: 0x0002CFF8 File Offset: 0x0002B1F8
			// (remove) Token: 0x06001100 RID: 4352 RVA: 0x0002D02C File Offset: 0x0002B22C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardBanish>> OnCardIdUpdate;

			// Token: 0x14000078 RID: 120
			// (add) Token: 0x06001101 RID: 4353 RVA: 0x0002D060 File Offset: 0x0002B260
			// (remove) Token: 0x06001102 RID: 4354 RVA: 0x0002D094 File Offset: 0x0002B294
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardBanish>> OnBeforeBanishUpdate;

			// Token: 0x14000079 RID: 121
			// (add) Token: 0x06001103 RID: 4355 RVA: 0x0002D0C8 File Offset: 0x0002B2C8
			// (remove) Token: 0x06001104 RID: 4356 RVA: 0x0002D0FC File Offset: 0x0002B2FC
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.CardBanish>> OnIsBlockedUpdate;

			// Token: 0x1400007A RID: 122
			// (add) Token: 0x06001105 RID: 4357 RVA: 0x0002D130 File Offset: 0x0002B330
			// (remove) Token: 0x06001106 RID: 4358 RVA: 0x0002D164 File Offset: 0x0002B364
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardBanish>> OnBanishUpdate;

			// Token: 0x1400007B RID: 123
			// (add) Token: 0x06001107 RID: 4359 RVA: 0x0002D198 File Offset: 0x0002B398
			// (remove) Token: 0x06001108 RID: 4360 RVA: 0x0002D1CC File Offset: 0x0002B3CC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardBanish>> OnAfterBanishUpdate;

			// Token: 0x06001109 RID: 4361 RVA: 0x0002D1FF File Offset: 0x0002B3FF
			public static void ClearBanisherIndexUpdateHandlers()
			{
				Action.CardBanish.OnBanisherIndexUpdate = null;
			}

			// Token: 0x0600110A RID: 4362 RVA: 0x0002D207 File Offset: 0x0002B407
			public static void ClearOwnerIndexUpdateHandlers()
			{
				Action.CardBanish.OnOwnerIndexUpdate = null;
			}

			// Token: 0x0600110B RID: 4363 RVA: 0x0002D20F File Offset: 0x0002B40F
			public static void ClearCardIdUpdateHandlers()
			{
				Action.CardBanish.OnCardIdUpdate = null;
			}

			// Token: 0x0600110C RID: 4364 RVA: 0x0002D217 File Offset: 0x0002B417
			public static void ClearBeforeBanishUpdateHandlers()
			{
				Action.CardBanish.OnBeforeBanishUpdate = null;
			}

			// Token: 0x0600110D RID: 4365 RVA: 0x0002D21F File Offset: 0x0002B41F
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.CardBanish.OnIsBlockedUpdate = null;
			}

			// Token: 0x0600110E RID: 4366 RVA: 0x0002D227 File Offset: 0x0002B427
			public static void ClearBanishUpdateHandlers()
			{
				Action.CardBanish.OnBanishUpdate = null;
			}

			// Token: 0x0600110F RID: 4367 RVA: 0x0002D22F File Offset: 0x0002B42F
			public static void ClearAfterBanishUpdateHandlers()
			{
				Action.CardBanish.OnAfterBanishUpdate = null;
			}

			// Token: 0x06001110 RID: 4368 RVA: 0x0002D237 File Offset: 0x0002B437
			public static void ClearUpdateHandlers()
			{
				Action.CardBanish.OnBanisherIndexUpdate = null;
				Action.CardBanish.OnOwnerIndexUpdate = null;
				Action.CardBanish.OnCardIdUpdate = null;
				Action.CardBanish.OnBeforeBanishUpdate = null;
				Action.CardBanish.OnIsBlockedUpdate = null;
				Action.CardBanish.OnBanishUpdate = null;
				Action.CardBanish.OnAfterBanishUpdate = null;
			}

			// Token: 0x06001111 RID: 4369 RVA: 0x0002D263 File Offset: 0x0002B463
			internal static Action.CardBanish Deserialize(IReader reader, Path path = null)
			{
				Action.CardBanish cardBanish = new Action.CardBanish(path);
				cardBanish.Replace(reader, false);
				return cardBanish;
			}

			// Token: 0x06001112 RID: 4370 RVA: 0x0002D274 File Offset: 0x0002B474
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001113 RID: 4371 RVA: 0x0002D2DF File Offset: 0x0002B4DF
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 3U:
					return this.BeforeBanish;
				case 5U:
					return this.Banish;
				case 6U:
					return this.AfterBanish;
				}
				return null;
			}

			// Token: 0x06001114 RID: 4372 RVA: 0x0002D314 File Offset: 0x0002B514
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.BanisherIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.BanisherIndex, Action.CardBanish.OnBanisherIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.OwnerIndex = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.OwnerIndex, Action.CardBanish.OnOwnerIndexUpdate, shouldNotify);
					return;
				case 2U:
					this.CardId = this.MaybeNotify<uint>(2U, reader.ReadUInt32(), this.CardId, Action.CardBanish.OnCardIdUpdate, shouldNotify);
					return;
				case 3U:
					this.BeforeBanish = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.BeforeBanish, Action.CardBanish.OnBeforeBanishUpdate, shouldNotify);
					return;
				case 4U:
					this.IsBlocked = this.MaybeNotify<bool>(4U, reader.ReadBoolean(), this.IsBlocked, Action.CardBanish.OnIsBlockedUpdate, shouldNotify);
					return;
				case 5U:
					this.Banish = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.Banish, Action.CardBanish.OnBanishUpdate, shouldNotify);
					return;
				case 6U:
					this.AfterBanish = this.MaybeNotify<Vector<Action>>(6U, Vector<Action>.Deserialize(reader, this.Path.GetNested(6U)), this.AfterBanish, Action.CardBanish.OnAfterBanishUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001115 RID: 4373 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001116 RID: 4374 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001117 RID: 4375 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001118 RID: 4376 RVA: 0x0002D45C File Offset: 0x0002B65C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CardBanish>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CardBanish> e = new FieldUpdateEventArgs<TValue, Action.CardBanish>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000227 RID: 551
		public sealed class CardPlay : IAction, IState
		{
			// Token: 0x17000557 RID: 1367
			// (get) Token: 0x06001119 RID: 4377 RVA: 0x0002D485 File Offset: 0x0002B685
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000558 RID: 1368
			// (get) Token: 0x0600111A RID: 4378 RVA: 0x0002D48D File Offset: 0x0002B68D
			// (set) Token: 0x0600111B RID: 4379 RVA: 0x0002D495 File Offset: 0x0002B695
			public uint PlayerIndex { get; set; }

			// Token: 0x17000559 RID: 1369
			// (get) Token: 0x0600111C RID: 4380 RVA: 0x0002D49E File Offset: 0x0002B69E
			// (set) Token: 0x0600111D RID: 4381 RVA: 0x0002D4A6 File Offset: 0x0002B6A6
			public uint CardId { get; set; }

			// Token: 0x1700055A RID: 1370
			// (get) Token: 0x0600111E RID: 4382 RVA: 0x0002D4AF File Offset: 0x0002B6AF
			// (set) Token: 0x0600111F RID: 4383 RVA: 0x0002D4B7 File Offset: 0x0002B6B7
			public Vector<Action> BeforeCardPlay { get; set; }

			// Token: 0x1700055B RID: 1371
			// (get) Token: 0x06001120 RID: 4384 RVA: 0x0002D4C0 File Offset: 0x0002B6C0
			// (set) Token: 0x06001121 RID: 4385 RVA: 0x0002D4C8 File Offset: 0x0002B6C8
			public Vector<Action> EnergyLoss { get; set; }

			// Token: 0x1700055C RID: 1372
			// (get) Token: 0x06001122 RID: 4386 RVA: 0x0002D4D1 File Offset: 0x0002B6D1
			// (set) Token: 0x06001123 RID: 4387 RVA: 0x0002D4D9 File Offset: 0x0002B6D9
			public Vector<Action> AbilityUse { get; set; }

			// Token: 0x1700055D RID: 1373
			// (get) Token: 0x06001124 RID: 4388 RVA: 0x0002D4E2 File Offset: 0x0002B6E2
			// (set) Token: 0x06001125 RID: 4389 RVA: 0x0002D4EA File Offset: 0x0002B6EA
			public Vector<Action> CardMove { get; set; }

			// Token: 0x1700055E RID: 1374
			// (get) Token: 0x06001126 RID: 4390 RVA: 0x0002D4F3 File Offset: 0x0002B6F3
			// (set) Token: 0x06001127 RID: 4391 RVA: 0x0002D4FB File Offset: 0x0002B6FB
			public Vector<Action> AfterCardPlay { get; set; }

			// Token: 0x1700055F RID: 1375
			// (get) Token: 0x06001128 RID: 4392 RVA: 0x0002D504 File Offset: 0x0002B704
			// (set) Token: 0x06001129 RID: 4393 RVA: 0x0002D50C File Offset: 0x0002B70C
			public Vector<uint> SelectedFighterIndices { get; set; }

			// Token: 0x17000560 RID: 1376
			// (get) Token: 0x0600112A RID: 4394 RVA: 0x0002D515 File Offset: 0x0002B715
			// (set) Token: 0x0600112B RID: 4395 RVA: 0x0002D51D File Offset: 0x0002B71D
			public Vector<uint> SelectedCardIds { get; set; }

			// Token: 0x17000561 RID: 1377
			// (get) Token: 0x0600112C RID: 4396 RVA: 0x0002D526 File Offset: 0x0002B726
			// (set) Token: 0x0600112D RID: 4397 RVA: 0x0002D52E File Offset: 0x0002B72E
			public Vector<uint> SelectedSummoningPositions { get; set; }

			// Token: 0x0600112E RID: 4398 RVA: 0x0002D537 File Offset: 0x0002B737
			public CardPlay() : this(null)
			{
			}

			// Token: 0x0600112F RID: 4399 RVA: 0x0002D540 File Offset: 0x0002B740
			internal CardPlay(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeCardPlay = new Vector<Action>(this.Path.GetNested(2U), null);
				this.EnergyLoss = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AbilityUse = new Vector<Action>(this.Path.GetNested(4U), null);
				this.CardMove = new Vector<Action>(this.Path.GetNested(5U), null);
				this.AfterCardPlay = new Vector<Action>(this.Path.GetNested(6U), null);
				this.SelectedFighterIndices = new Vector<uint>(this.Path.GetNested(7U), null);
				this.SelectedCardIds = new Vector<uint>(this.Path.GetNested(8U), null);
				this.SelectedSummoningPositions = new Vector<uint>(this.Path.GetNested(9U), null);
			}

			// Token: 0x1400007C RID: 124
			// (add) Token: 0x06001130 RID: 4400 RVA: 0x0002D624 File Offset: 0x0002B824
			// (remove) Token: 0x06001131 RID: 4401 RVA: 0x0002D658 File Offset: 0x0002B858
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardPlay>> OnPlayerIndexUpdate;

			// Token: 0x1400007D RID: 125
			// (add) Token: 0x06001132 RID: 4402 RVA: 0x0002D68C File Offset: 0x0002B88C
			// (remove) Token: 0x06001133 RID: 4403 RVA: 0x0002D6C0 File Offset: 0x0002B8C0
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardPlay>> OnCardIdUpdate;

			// Token: 0x1400007E RID: 126
			// (add) Token: 0x06001134 RID: 4404 RVA: 0x0002D6F4 File Offset: 0x0002B8F4
			// (remove) Token: 0x06001135 RID: 4405 RVA: 0x0002D728 File Offset: 0x0002B928
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardPlay>> OnBeforeCardPlayUpdate;

			// Token: 0x1400007F RID: 127
			// (add) Token: 0x06001136 RID: 4406 RVA: 0x0002D75C File Offset: 0x0002B95C
			// (remove) Token: 0x06001137 RID: 4407 RVA: 0x0002D790 File Offset: 0x0002B990
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardPlay>> OnEnergyLossUpdate;

			// Token: 0x14000080 RID: 128
			// (add) Token: 0x06001138 RID: 4408 RVA: 0x0002D7C4 File Offset: 0x0002B9C4
			// (remove) Token: 0x06001139 RID: 4409 RVA: 0x0002D7F8 File Offset: 0x0002B9F8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardPlay>> OnAbilityUseUpdate;

			// Token: 0x14000081 RID: 129
			// (add) Token: 0x0600113A RID: 4410 RVA: 0x0002D82C File Offset: 0x0002BA2C
			// (remove) Token: 0x0600113B RID: 4411 RVA: 0x0002D860 File Offset: 0x0002BA60
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardPlay>> OnCardMoveUpdate;

			// Token: 0x14000082 RID: 130
			// (add) Token: 0x0600113C RID: 4412 RVA: 0x0002D894 File Offset: 0x0002BA94
			// (remove) Token: 0x0600113D RID: 4413 RVA: 0x0002D8C8 File Offset: 0x0002BAC8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardPlay>> OnAfterCardPlayUpdate;

			// Token: 0x14000083 RID: 131
			// (add) Token: 0x0600113E RID: 4414 RVA: 0x0002D8FC File Offset: 0x0002BAFC
			// (remove) Token: 0x0600113F RID: 4415 RVA: 0x0002D930 File Offset: 0x0002BB30
			public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, Action.CardPlay>> OnSelectedFighterIndicesUpdate;

			// Token: 0x14000084 RID: 132
			// (add) Token: 0x06001140 RID: 4416 RVA: 0x0002D964 File Offset: 0x0002BB64
			// (remove) Token: 0x06001141 RID: 4417 RVA: 0x0002D998 File Offset: 0x0002BB98
			public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, Action.CardPlay>> OnSelectedCardIdsUpdate;

			// Token: 0x14000085 RID: 133
			// (add) Token: 0x06001142 RID: 4418 RVA: 0x0002D9CC File Offset: 0x0002BBCC
			// (remove) Token: 0x06001143 RID: 4419 RVA: 0x0002DA00 File Offset: 0x0002BC00
			public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, Action.CardPlay>> OnSelectedSummoningPositionsUpdate;

			// Token: 0x06001144 RID: 4420 RVA: 0x0002DA33 File Offset: 0x0002BC33
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.CardPlay.OnPlayerIndexUpdate = null;
			}

			// Token: 0x06001145 RID: 4421 RVA: 0x0002DA3B File Offset: 0x0002BC3B
			public static void ClearCardIdUpdateHandlers()
			{
				Action.CardPlay.OnCardIdUpdate = null;
			}

			// Token: 0x06001146 RID: 4422 RVA: 0x0002DA43 File Offset: 0x0002BC43
			public static void ClearBeforeCardPlayUpdateHandlers()
			{
				Action.CardPlay.OnBeforeCardPlayUpdate = null;
			}

			// Token: 0x06001147 RID: 4423 RVA: 0x0002DA4B File Offset: 0x0002BC4B
			public static void ClearEnergyLossUpdateHandlers()
			{
				Action.CardPlay.OnEnergyLossUpdate = null;
			}

			// Token: 0x06001148 RID: 4424 RVA: 0x0002DA53 File Offset: 0x0002BC53
			public static void ClearAbilityUseUpdateHandlers()
			{
				Action.CardPlay.OnAbilityUseUpdate = null;
			}

			// Token: 0x06001149 RID: 4425 RVA: 0x0002DA5B File Offset: 0x0002BC5B
			public static void ClearCardMoveUpdateHandlers()
			{
				Action.CardPlay.OnCardMoveUpdate = null;
			}

			// Token: 0x0600114A RID: 4426 RVA: 0x0002DA63 File Offset: 0x0002BC63
			public static void ClearAfterCardPlayUpdateHandlers()
			{
				Action.CardPlay.OnAfterCardPlayUpdate = null;
			}

			// Token: 0x0600114B RID: 4427 RVA: 0x0002DA6B File Offset: 0x0002BC6B
			public static void ClearSelectedFighterIndicesUpdateHandlers()
			{
				Action.CardPlay.OnSelectedFighterIndicesUpdate = null;
			}

			// Token: 0x0600114C RID: 4428 RVA: 0x0002DA73 File Offset: 0x0002BC73
			public static void ClearSelectedCardIdsUpdateHandlers()
			{
				Action.CardPlay.OnSelectedCardIdsUpdate = null;
			}

			// Token: 0x0600114D RID: 4429 RVA: 0x0002DA7B File Offset: 0x0002BC7B
			public static void ClearSelectedSummoningPositionsUpdateHandlers()
			{
				Action.CardPlay.OnSelectedSummoningPositionsUpdate = null;
			}

			// Token: 0x0600114E RID: 4430 RVA: 0x0002DA83 File Offset: 0x0002BC83
			public static void ClearUpdateHandlers()
			{
				Action.CardPlay.OnPlayerIndexUpdate = null;
				Action.CardPlay.OnCardIdUpdate = null;
				Action.CardPlay.OnBeforeCardPlayUpdate = null;
				Action.CardPlay.OnEnergyLossUpdate = null;
				Action.CardPlay.OnAbilityUseUpdate = null;
				Action.CardPlay.OnCardMoveUpdate = null;
				Action.CardPlay.OnAfterCardPlayUpdate = null;
				Action.CardPlay.OnSelectedFighterIndicesUpdate = null;
				Action.CardPlay.OnSelectedCardIdsUpdate = null;
				Action.CardPlay.OnSelectedSummoningPositionsUpdate = null;
			}

			// Token: 0x0600114F RID: 4431 RVA: 0x0002DAC1 File Offset: 0x0002BCC1
			internal static Action.CardPlay Deserialize(IReader reader, Path path = null)
			{
				Action.CardPlay cardPlay = new Action.CardPlay(path);
				cardPlay.Replace(reader, false);
				return cardPlay;
			}

			// Token: 0x06001150 RID: 4432 RVA: 0x0002DAD4 File Offset: 0x0002BCD4
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Sized);
				case 7U:
					return new WireType?(WireType.Sized);
				case 8U:
					return new WireType?(WireType.Sized);
				case 9U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001151 RID: 4433 RVA: 0x0002DB60 File Offset: 0x0002BD60
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 2U:
					return this.BeforeCardPlay;
				case 3U:
					return this.EnergyLoss;
				case 4U:
					return this.AbilityUse;
				case 5U:
					return this.CardMove;
				case 6U:
					return this.AfterCardPlay;
				case 7U:
					return this.SelectedFighterIndices;
				case 8U:
					return this.SelectedCardIds;
				case 9U:
					return this.SelectedSummoningPositions;
				default:
					return null;
				}
			}

			// Token: 0x06001152 RID: 4434 RVA: 0x0002DBD0 File Offset: 0x0002BDD0
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.CardPlay.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.CardId = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.CardId, Action.CardPlay.OnCardIdUpdate, shouldNotify);
					return;
				case 2U:
					this.BeforeCardPlay = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.BeforeCardPlay, Action.CardPlay.OnBeforeCardPlayUpdate, shouldNotify);
					return;
				case 3U:
					this.EnergyLoss = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.EnergyLoss, Action.CardPlay.OnEnergyLossUpdate, shouldNotify);
					return;
				case 4U:
					this.AbilityUse = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AbilityUse, Action.CardPlay.OnAbilityUseUpdate, shouldNotify);
					return;
				case 5U:
					this.CardMove = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.CardMove, Action.CardPlay.OnCardMoveUpdate, shouldNotify);
					return;
				case 6U:
					this.AfterCardPlay = this.MaybeNotify<Vector<Action>>(6U, Vector<Action>.Deserialize(reader, this.Path.GetNested(6U)), this.AfterCardPlay, Action.CardPlay.OnAfterCardPlayUpdate, shouldNotify);
					return;
				case 7U:
					this.SelectedFighterIndices = this.MaybeNotify<Vector<uint>>(7U, Vector<uint>.Deserialize(reader, this.Path.GetNested(7U)), this.SelectedFighterIndices, Action.CardPlay.OnSelectedFighterIndicesUpdate, shouldNotify);
					return;
				case 8U:
					this.SelectedCardIds = this.MaybeNotify<Vector<uint>>(8U, Vector<uint>.Deserialize(reader, this.Path.GetNested(8U)), this.SelectedCardIds, Action.CardPlay.OnSelectedCardIdsUpdate, shouldNotify);
					return;
				case 9U:
					this.SelectedSummoningPositions = this.MaybeNotify<Vector<uint>>(9U, Vector<uint>.Deserialize(reader, this.Path.GetNested(9U)), this.SelectedSummoningPositions, Action.CardPlay.OnSelectedSummoningPositionsUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001153 RID: 4435 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001154 RID: 4436 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001155 RID: 4437 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001156 RID: 4438 RVA: 0x0002DDC4 File Offset: 0x0002BFC4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CardPlay>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CardPlay> e = new FieldUpdateEventArgs<TValue, Action.CardPlay>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000228 RID: 552
		public sealed class StatusReveal : IAction, IState
		{
			// Token: 0x17000562 RID: 1378
			// (get) Token: 0x06001157 RID: 4439 RVA: 0x0002DDED File Offset: 0x0002BFED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000563 RID: 1379
			// (get) Token: 0x06001158 RID: 4440 RVA: 0x0002DDF5 File Offset: 0x0002BFF5
			// (set) Token: 0x06001159 RID: 4441 RVA: 0x0002DDFD File Offset: 0x0002BFFD
			public uint PlayerIndex { get; set; }

			// Token: 0x17000564 RID: 1380
			// (get) Token: 0x0600115A RID: 4442 RVA: 0x0002DE06 File Offset: 0x0002C006
			// (set) Token: 0x0600115B RID: 4443 RVA: 0x0002DE0E File Offset: 0x0002C00E
			public Option<uint> CardId { get; set; }

			// Token: 0x17000565 RID: 1381
			// (get) Token: 0x0600115C RID: 4444 RVA: 0x0002DE17 File Offset: 0x0002C017
			// (set) Token: 0x0600115D RID: 4445 RVA: 0x0002DE1F File Offset: 0x0002C01F
			public Vector<Action> Reveal { get; set; }

			// Token: 0x17000566 RID: 1382
			// (get) Token: 0x0600115E RID: 4446 RVA: 0x0002DE28 File Offset: 0x0002C028
			// (set) Token: 0x0600115F RID: 4447 RVA: 0x0002DE30 File Offset: 0x0002C030
			public uint StatusId { get; set; }

			// Token: 0x06001160 RID: 4448 RVA: 0x0002DE39 File Offset: 0x0002C039
			public StatusReveal() : this(null)
			{
			}

			// Token: 0x06001161 RID: 4449 RVA: 0x0002DE44 File Offset: 0x0002C044
			internal StatusReveal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.CardId = new Option<uint>(this.Path.GetNested(1U));
				this.Reveal = new Vector<Action>(this.Path.GetNested(2U), null);
			}

			// Token: 0x14000086 RID: 134
			// (add) Token: 0x06001162 RID: 4450 RVA: 0x0002DE98 File Offset: 0x0002C098
			// (remove) Token: 0x06001163 RID: 4451 RVA: 0x0002DECC File Offset: 0x0002C0CC
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.StatusReveal>> OnPlayerIndexUpdate;

			// Token: 0x14000087 RID: 135
			// (add) Token: 0x06001164 RID: 4452 RVA: 0x0002DF00 File Offset: 0x0002C100
			// (remove) Token: 0x06001165 RID: 4453 RVA: 0x0002DF34 File Offset: 0x0002C134
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.StatusReveal>> OnCardIdUpdate;

			// Token: 0x14000088 RID: 136
			// (add) Token: 0x06001166 RID: 4454 RVA: 0x0002DF68 File Offset: 0x0002C168
			// (remove) Token: 0x06001167 RID: 4455 RVA: 0x0002DF9C File Offset: 0x0002C19C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusReveal>> OnRevealUpdate;

			// Token: 0x14000089 RID: 137
			// (add) Token: 0x06001168 RID: 4456 RVA: 0x0002DFD0 File Offset: 0x0002C1D0
			// (remove) Token: 0x06001169 RID: 4457 RVA: 0x0002E004 File Offset: 0x0002C204
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.StatusReveal>> OnStatusIdUpdate;

			// Token: 0x0600116A RID: 4458 RVA: 0x0002E037 File Offset: 0x0002C237
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.StatusReveal.OnPlayerIndexUpdate = null;
			}

			// Token: 0x0600116B RID: 4459 RVA: 0x0002E03F File Offset: 0x0002C23F
			public static void ClearCardIdUpdateHandlers()
			{
				Action.StatusReveal.OnCardIdUpdate = null;
			}

			// Token: 0x0600116C RID: 4460 RVA: 0x0002E047 File Offset: 0x0002C247
			public static void ClearRevealUpdateHandlers()
			{
				Action.StatusReveal.OnRevealUpdate = null;
			}

			// Token: 0x0600116D RID: 4461 RVA: 0x0002E04F File Offset: 0x0002C24F
			public static void ClearStatusIdUpdateHandlers()
			{
				Action.StatusReveal.OnStatusIdUpdate = null;
			}

			// Token: 0x0600116E RID: 4462 RVA: 0x0002E057 File Offset: 0x0002C257
			public static void ClearUpdateHandlers()
			{
				Action.StatusReveal.OnPlayerIndexUpdate = null;
				Action.StatusReveal.OnCardIdUpdate = null;
				Action.StatusReveal.OnRevealUpdate = null;
				Action.StatusReveal.OnStatusIdUpdate = null;
			}

			// Token: 0x0600116F RID: 4463 RVA: 0x0002E071 File Offset: 0x0002C271
			internal static Action.StatusReveal Deserialize(IReader reader, Path path = null)
			{
				Action.StatusReveal statusReveal = new Action.StatusReveal(path);
				statusReveal.Replace(reader, false);
				return statusReveal;
			}

			// Token: 0x06001170 RID: 4464 RVA: 0x0002E084 File Offset: 0x0002C284
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				default:
					return null;
				}
			}

			// Token: 0x06001171 RID: 4465 RVA: 0x0002E0CE File Offset: 0x0002C2CE
			public IState GetNested(uint tag)
			{
				if (tag == 1U)
				{
					return this.CardId;
				}
				if (tag != 2U)
				{
					return null;
				}
				return this.Reveal;
			}

			// Token: 0x06001172 RID: 4466 RVA: 0x0002E0EC File Offset: 0x0002C2EC
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.StatusReveal.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.CardId = this.MaybeNotify<Option<uint>>(1U, Option<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.CardId, Action.StatusReveal.OnCardIdUpdate, shouldNotify);
					return;
				case 2U:
					this.Reveal = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.Reveal, Action.StatusReveal.OnRevealUpdate, shouldNotify);
					return;
				case 3U:
					this.StatusId = this.MaybeNotify<uint>(3U, reader.ReadUInt32(), this.StatusId, Action.StatusReveal.OnStatusIdUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001173 RID: 4467 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001174 RID: 4468 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001175 RID: 4469 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001176 RID: 4470 RVA: 0x0002E1B8 File Offset: 0x0002C3B8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.StatusReveal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.StatusReveal> e = new FieldUpdateEventArgs<TValue, Action.StatusReveal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000229 RID: 553
		public sealed class Healing : IAction, IState
		{
			// Token: 0x17000567 RID: 1383
			// (get) Token: 0x06001177 RID: 4471 RVA: 0x0002E1E1 File Offset: 0x0002C3E1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000568 RID: 1384
			// (get) Token: 0x06001178 RID: 4472 RVA: 0x0002E1E9 File Offset: 0x0002C3E9
			// (set) Token: 0x06001179 RID: 4473 RVA: 0x0002E1F1 File Offset: 0x0002C3F1
			public Option<uint> SourceFighterIndex { get; set; }

			// Token: 0x17000569 RID: 1385
			// (get) Token: 0x0600117A RID: 4474 RVA: 0x0002E1FA File Offset: 0x0002C3FA
			// (set) Token: 0x0600117B RID: 4475 RVA: 0x0002E202 File Offset: 0x0002C402
			public Option<uint> SourceCardId { get; set; }

			// Token: 0x1700056A RID: 1386
			// (get) Token: 0x0600117C RID: 4476 RVA: 0x0002E20B File Offset: 0x0002C40B
			// (set) Token: 0x0600117D RID: 4477 RVA: 0x0002E213 File Offset: 0x0002C413
			public Option<uint> SourceStatusId { get; set; }

			// Token: 0x1700056B RID: 1387
			// (get) Token: 0x0600117E RID: 4478 RVA: 0x0002E21C File Offset: 0x0002C41C
			// (set) Token: 0x0600117F RID: 4479 RVA: 0x0002E224 File Offset: 0x0002C424
			public uint TargetFighterIndex { get; set; }

			// Token: 0x1700056C RID: 1388
			// (get) Token: 0x06001180 RID: 4480 RVA: 0x0002E22D File Offset: 0x0002C42D
			// (set) Token: 0x06001181 RID: 4481 RVA: 0x0002E235 File Offset: 0x0002C435
			public Vector<Action> BeforeHealing { get; set; }

			// Token: 0x1700056D RID: 1389
			// (get) Token: 0x06001182 RID: 4482 RVA: 0x0002E23E File Offset: 0x0002C43E
			// (set) Token: 0x06001183 RID: 4483 RVA: 0x0002E246 File Offset: 0x0002C446
			public bool IsBlocked { get; set; }

			// Token: 0x1700056E RID: 1390
			// (get) Token: 0x06001184 RID: 4484 RVA: 0x0002E24F File Offset: 0x0002C44F
			// (set) Token: 0x06001185 RID: 4485 RVA: 0x0002E257 File Offset: 0x0002C457
			public Vector<Action> TheHealing { get; set; }

			// Token: 0x1700056F RID: 1391
			// (get) Token: 0x06001186 RID: 4486 RVA: 0x0002E260 File Offset: 0x0002C460
			// (set) Token: 0x06001187 RID: 4487 RVA: 0x0002E268 File Offset: 0x0002C468
			public uint HealingAmount { get; set; }

			// Token: 0x17000570 RID: 1392
			// (get) Token: 0x06001188 RID: 4488 RVA: 0x0002E271 File Offset: 0x0002C471
			// (set) Token: 0x06001189 RID: 4489 RVA: 0x0002E279 File Offset: 0x0002C479
			public Vector<Action> AfterHealing { get; set; }

			// Token: 0x0600118A RID: 4490 RVA: 0x0002E282 File Offset: 0x0002C482
			public Healing() : this(null)
			{
			}

			// Token: 0x0600118B RID: 4491 RVA: 0x0002E28C File Offset: 0x0002C48C
			internal Healing(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.SourceFighterIndex = new Option<uint>(this.Path.GetNested(0U));
				this.SourceCardId = new Option<uint>(this.Path.GetNested(1U));
				this.SourceStatusId = new Option<uint>(this.Path.GetNested(2U));
				this.BeforeHealing = new Vector<Action>(this.Path.GetNested(4U), null);
				this.TheHealing = new Vector<Action>(this.Path.GetNested(6U), null);
				this.AfterHealing = new Vector<Action>(this.Path.GetNested(8U), null);
			}

			// Token: 0x1400008A RID: 138
			// (add) Token: 0x0600118C RID: 4492 RVA: 0x0002E33C File Offset: 0x0002C53C
			// (remove) Token: 0x0600118D RID: 4493 RVA: 0x0002E370 File Offset: 0x0002C570
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.Healing>> OnSourceFighterIndexUpdate;

			// Token: 0x1400008B RID: 139
			// (add) Token: 0x0600118E RID: 4494 RVA: 0x0002E3A4 File Offset: 0x0002C5A4
			// (remove) Token: 0x0600118F RID: 4495 RVA: 0x0002E3D8 File Offset: 0x0002C5D8
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.Healing>> OnSourceCardIdUpdate;

			// Token: 0x1400008C RID: 140
			// (add) Token: 0x06001190 RID: 4496 RVA: 0x0002E40C File Offset: 0x0002C60C
			// (remove) Token: 0x06001191 RID: 4497 RVA: 0x0002E440 File Offset: 0x0002C640
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.Healing>> OnSourceStatusIdUpdate;

			// Token: 0x1400008D RID: 141
			// (add) Token: 0x06001192 RID: 4498 RVA: 0x0002E474 File Offset: 0x0002C674
			// (remove) Token: 0x06001193 RID: 4499 RVA: 0x0002E4A8 File Offset: 0x0002C6A8
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Healing>> OnTargetFighterIndexUpdate;

			// Token: 0x1400008E RID: 142
			// (add) Token: 0x06001194 RID: 4500 RVA: 0x0002E4DC File Offset: 0x0002C6DC
			// (remove) Token: 0x06001195 RID: 4501 RVA: 0x0002E510 File Offset: 0x0002C710
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Healing>> OnBeforeHealingUpdate;

			// Token: 0x1400008F RID: 143
			// (add) Token: 0x06001196 RID: 4502 RVA: 0x0002E544 File Offset: 0x0002C744
			// (remove) Token: 0x06001197 RID: 4503 RVA: 0x0002E578 File Offset: 0x0002C778
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.Healing>> OnIsBlockedUpdate;

			// Token: 0x14000090 RID: 144
			// (add) Token: 0x06001198 RID: 4504 RVA: 0x0002E5AC File Offset: 0x0002C7AC
			// (remove) Token: 0x06001199 RID: 4505 RVA: 0x0002E5E0 File Offset: 0x0002C7E0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Healing>> OnTheHealingUpdate;

			// Token: 0x14000091 RID: 145
			// (add) Token: 0x0600119A RID: 4506 RVA: 0x0002E614 File Offset: 0x0002C814
			// (remove) Token: 0x0600119B RID: 4507 RVA: 0x0002E648 File Offset: 0x0002C848
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Healing>> OnHealingAmountUpdate;

			// Token: 0x14000092 RID: 146
			// (add) Token: 0x0600119C RID: 4508 RVA: 0x0002E67C File Offset: 0x0002C87C
			// (remove) Token: 0x0600119D RID: 4509 RVA: 0x0002E6B0 File Offset: 0x0002C8B0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Healing>> OnAfterHealingUpdate;

			// Token: 0x0600119E RID: 4510 RVA: 0x0002E6E3 File Offset: 0x0002C8E3
			public static void ClearSourceFighterIndexUpdateHandlers()
			{
				Action.Healing.OnSourceFighterIndexUpdate = null;
			}

			// Token: 0x0600119F RID: 4511 RVA: 0x0002E6EB File Offset: 0x0002C8EB
			public static void ClearSourceCardIdUpdateHandlers()
			{
				Action.Healing.OnSourceCardIdUpdate = null;
			}

			// Token: 0x060011A0 RID: 4512 RVA: 0x0002E6F3 File Offset: 0x0002C8F3
			public static void ClearSourceStatusIdUpdateHandlers()
			{
				Action.Healing.OnSourceStatusIdUpdate = null;
			}

			// Token: 0x060011A1 RID: 4513 RVA: 0x0002E6FB File Offset: 0x0002C8FB
			public static void ClearTargetFighterIndexUpdateHandlers()
			{
				Action.Healing.OnTargetFighterIndexUpdate = null;
			}

			// Token: 0x060011A2 RID: 4514 RVA: 0x0002E703 File Offset: 0x0002C903
			public static void ClearBeforeHealingUpdateHandlers()
			{
				Action.Healing.OnBeforeHealingUpdate = null;
			}

			// Token: 0x060011A3 RID: 4515 RVA: 0x0002E70B File Offset: 0x0002C90B
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.Healing.OnIsBlockedUpdate = null;
			}

			// Token: 0x060011A4 RID: 4516 RVA: 0x0002E713 File Offset: 0x0002C913
			public static void ClearTheHealingUpdateHandlers()
			{
				Action.Healing.OnTheHealingUpdate = null;
			}

			// Token: 0x060011A5 RID: 4517 RVA: 0x0002E71B File Offset: 0x0002C91B
			public static void ClearHealingAmountUpdateHandlers()
			{
				Action.Healing.OnHealingAmountUpdate = null;
			}

			// Token: 0x060011A6 RID: 4518 RVA: 0x0002E723 File Offset: 0x0002C923
			public static void ClearAfterHealingUpdateHandlers()
			{
				Action.Healing.OnAfterHealingUpdate = null;
			}

			// Token: 0x060011A7 RID: 4519 RVA: 0x0002E72B File Offset: 0x0002C92B
			public static void ClearUpdateHandlers()
			{
				Action.Healing.OnSourceFighterIndexUpdate = null;
				Action.Healing.OnSourceCardIdUpdate = null;
				Action.Healing.OnSourceStatusIdUpdate = null;
				Action.Healing.OnTargetFighterIndexUpdate = null;
				Action.Healing.OnBeforeHealingUpdate = null;
				Action.Healing.OnIsBlockedUpdate = null;
				Action.Healing.OnTheHealingUpdate = null;
				Action.Healing.OnHealingAmountUpdate = null;
				Action.Healing.OnAfterHealingUpdate = null;
			}

			// Token: 0x060011A8 RID: 4520 RVA: 0x0002E763 File Offset: 0x0002C963
			internal static Action.Healing Deserialize(IReader reader, Path path = null)
			{
				Action.Healing healing = new Action.Healing(path);
				healing.Replace(reader, false);
				return healing;
			}

			// Token: 0x060011A9 RID: 4521 RVA: 0x0002E774 File Offset: 0x0002C974
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Varint);
				case 6U:
					return new WireType?(WireType.Sized);
				case 7U:
					return new WireType?(WireType.Varint);
				case 8U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x060011AA RID: 4522 RVA: 0x0002E7F8 File Offset: 0x0002C9F8
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.SourceFighterIndex;
				case 1U:
					return this.SourceCardId;
				case 2U:
					return this.SourceStatusId;
				case 4U:
					return this.BeforeHealing;
				case 6U:
					return this.TheHealing;
				case 8U:
					return this.AfterHealing;
				}
				return null;
			}

			// Token: 0x060011AB RID: 4523 RVA: 0x0002E85C File Offset: 0x0002CA5C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.SourceFighterIndex = this.MaybeNotify<Option<uint>>(0U, Option<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.SourceFighterIndex, Action.Healing.OnSourceFighterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.SourceCardId = this.MaybeNotify<Option<uint>>(1U, Option<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.SourceCardId, Action.Healing.OnSourceCardIdUpdate, shouldNotify);
					return;
				case 2U:
					this.SourceStatusId = this.MaybeNotify<Option<uint>>(2U, Option<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.SourceStatusId, Action.Healing.OnSourceStatusIdUpdate, shouldNotify);
					return;
				case 3U:
					this.TargetFighterIndex = this.MaybeNotify<uint>(3U, reader.ReadUInt32(), this.TargetFighterIndex, Action.Healing.OnTargetFighterIndexUpdate, shouldNotify);
					return;
				case 4U:
					this.BeforeHealing = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.BeforeHealing, Action.Healing.OnBeforeHealingUpdate, shouldNotify);
					return;
				case 5U:
					this.IsBlocked = this.MaybeNotify<bool>(5U, reader.ReadBoolean(), this.IsBlocked, Action.Healing.OnIsBlockedUpdate, shouldNotify);
					return;
				case 6U:
					this.TheHealing = this.MaybeNotify<Vector<Action>>(6U, Vector<Action>.Deserialize(reader, this.Path.GetNested(6U)), this.TheHealing, Action.Healing.OnTheHealingUpdate, shouldNotify);
					return;
				case 7U:
					this.HealingAmount = this.MaybeNotify<uint>(7U, reader.ReadUInt32(), this.HealingAmount, Action.Healing.OnHealingAmountUpdate, shouldNotify);
					return;
				case 8U:
					this.AfterHealing = this.MaybeNotify<Vector<Action>>(8U, Vector<Action>.Deserialize(reader, this.Path.GetNested(8U)), this.AfterHealing, Action.Healing.OnAfterHealingUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060011AC RID: 4524 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060011AD RID: 4525 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060011AE RID: 4526 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060011AF RID: 4527 RVA: 0x0002EA10 File Offset: 0x0002CC10
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.Healing>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.Healing> e = new FieldUpdateEventArgs<TValue, Action.Healing>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200022A RID: 554
		public sealed class ShieldGain : IAction, IState
		{
			// Token: 0x17000571 RID: 1393
			// (get) Token: 0x060011B0 RID: 4528 RVA: 0x0002EA39 File Offset: 0x0002CC39
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000572 RID: 1394
			// (get) Token: 0x060011B1 RID: 4529 RVA: 0x0002EA41 File Offset: 0x0002CC41
			// (set) Token: 0x060011B2 RID: 4530 RVA: 0x0002EA49 File Offset: 0x0002CC49
			public Option<uint> SourceFighterIndex { get; set; }

			// Token: 0x17000573 RID: 1395
			// (get) Token: 0x060011B3 RID: 4531 RVA: 0x0002EA52 File Offset: 0x0002CC52
			// (set) Token: 0x060011B4 RID: 4532 RVA: 0x0002EA5A File Offset: 0x0002CC5A
			public Option<uint> SourceCardId { get; set; }

			// Token: 0x17000574 RID: 1396
			// (get) Token: 0x060011B5 RID: 4533 RVA: 0x0002EA63 File Offset: 0x0002CC63
			// (set) Token: 0x060011B6 RID: 4534 RVA: 0x0002EA6B File Offset: 0x0002CC6B
			public Option<uint> SourceStatusId { get; set; }

			// Token: 0x17000575 RID: 1397
			// (get) Token: 0x060011B7 RID: 4535 RVA: 0x0002EA74 File Offset: 0x0002CC74
			// (set) Token: 0x060011B8 RID: 4536 RVA: 0x0002EA7C File Offset: 0x0002CC7C
			public uint TargetFighterIndex { get; set; }

			// Token: 0x17000576 RID: 1398
			// (get) Token: 0x060011B9 RID: 4537 RVA: 0x0002EA85 File Offset: 0x0002CC85
			// (set) Token: 0x060011BA RID: 4538 RVA: 0x0002EA8D File Offset: 0x0002CC8D
			public Vector<Action> BeforeGain { get; set; }

			// Token: 0x17000577 RID: 1399
			// (get) Token: 0x060011BB RID: 4539 RVA: 0x0002EA96 File Offset: 0x0002CC96
			// (set) Token: 0x060011BC RID: 4540 RVA: 0x0002EA9E File Offset: 0x0002CC9E
			public bool IsBlocked { get; set; }

			// Token: 0x17000578 RID: 1400
			// (get) Token: 0x060011BD RID: 4541 RVA: 0x0002EAA7 File Offset: 0x0002CCA7
			// (set) Token: 0x060011BE RID: 4542 RVA: 0x0002EAAF File Offset: 0x0002CCAF
			public Vector<Action> Gain { get; set; }

			// Token: 0x17000579 RID: 1401
			// (get) Token: 0x060011BF RID: 4543 RVA: 0x0002EAB8 File Offset: 0x0002CCB8
			// (set) Token: 0x060011C0 RID: 4544 RVA: 0x0002EAC0 File Offset: 0x0002CCC0
			public Vector<Action> AfterGain { get; set; }

			// Token: 0x060011C1 RID: 4545 RVA: 0x0002EAC9 File Offset: 0x0002CCC9
			public ShieldGain() : this(null)
			{
			}

			// Token: 0x060011C2 RID: 4546 RVA: 0x0002EAD4 File Offset: 0x0002CCD4
			internal ShieldGain(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.SourceFighterIndex = new Option<uint>(this.Path.GetNested(6U));
				this.SourceCardId = new Option<uint>(this.Path.GetNested(7U));
				this.SourceStatusId = new Option<uint>(this.Path.GetNested(8U));
				this.BeforeGain = new Vector<Action>(this.Path.GetNested(1U), null);
				this.Gain = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterGain = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x14000093 RID: 147
			// (add) Token: 0x060011C3 RID: 4547 RVA: 0x0002EB84 File Offset: 0x0002CD84
			// (remove) Token: 0x060011C4 RID: 4548 RVA: 0x0002EBB8 File Offset: 0x0002CDB8
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.ShieldGain>> OnSourceFighterIndexUpdate;

			// Token: 0x14000094 RID: 148
			// (add) Token: 0x060011C5 RID: 4549 RVA: 0x0002EBEC File Offset: 0x0002CDEC
			// (remove) Token: 0x060011C6 RID: 4550 RVA: 0x0002EC20 File Offset: 0x0002CE20
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.ShieldGain>> OnSourceCardIdUpdate;

			// Token: 0x14000095 RID: 149
			// (add) Token: 0x060011C7 RID: 4551 RVA: 0x0002EC54 File Offset: 0x0002CE54
			// (remove) Token: 0x060011C8 RID: 4552 RVA: 0x0002EC88 File Offset: 0x0002CE88
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.ShieldGain>> OnSourceStatusIdUpdate;

			// Token: 0x14000096 RID: 150
			// (add) Token: 0x060011C9 RID: 4553 RVA: 0x0002ECBC File Offset: 0x0002CEBC
			// (remove) Token: 0x060011CA RID: 4554 RVA: 0x0002ECF0 File Offset: 0x0002CEF0
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.ShieldGain>> OnTargetFighterIndexUpdate;

			// Token: 0x14000097 RID: 151
			// (add) Token: 0x060011CB RID: 4555 RVA: 0x0002ED24 File Offset: 0x0002CF24
			// (remove) Token: 0x060011CC RID: 4556 RVA: 0x0002ED58 File Offset: 0x0002CF58
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ShieldGain>> OnBeforeGainUpdate;

			// Token: 0x14000098 RID: 152
			// (add) Token: 0x060011CD RID: 4557 RVA: 0x0002ED8C File Offset: 0x0002CF8C
			// (remove) Token: 0x060011CE RID: 4558 RVA: 0x0002EDC0 File Offset: 0x0002CFC0
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.ShieldGain>> OnIsBlockedUpdate;

			// Token: 0x14000099 RID: 153
			// (add) Token: 0x060011CF RID: 4559 RVA: 0x0002EDF4 File Offset: 0x0002CFF4
			// (remove) Token: 0x060011D0 RID: 4560 RVA: 0x0002EE28 File Offset: 0x0002D028
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ShieldGain>> OnGainUpdate;

			// Token: 0x1400009A RID: 154
			// (add) Token: 0x060011D1 RID: 4561 RVA: 0x0002EE5C File Offset: 0x0002D05C
			// (remove) Token: 0x060011D2 RID: 4562 RVA: 0x0002EE90 File Offset: 0x0002D090
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ShieldGain>> OnAfterGainUpdate;

			// Token: 0x060011D3 RID: 4563 RVA: 0x0002EEC3 File Offset: 0x0002D0C3
			public static void ClearSourceFighterIndexUpdateHandlers()
			{
				Action.ShieldGain.OnSourceFighterIndexUpdate = null;
			}

			// Token: 0x060011D4 RID: 4564 RVA: 0x0002EECB File Offset: 0x0002D0CB
			public static void ClearSourceCardIdUpdateHandlers()
			{
				Action.ShieldGain.OnSourceCardIdUpdate = null;
			}

			// Token: 0x060011D5 RID: 4565 RVA: 0x0002EED3 File Offset: 0x0002D0D3
			public static void ClearSourceStatusIdUpdateHandlers()
			{
				Action.ShieldGain.OnSourceStatusIdUpdate = null;
			}

			// Token: 0x060011D6 RID: 4566 RVA: 0x0002EEDB File Offset: 0x0002D0DB
			public static void ClearTargetFighterIndexUpdateHandlers()
			{
				Action.ShieldGain.OnTargetFighterIndexUpdate = null;
			}

			// Token: 0x060011D7 RID: 4567 RVA: 0x0002EEE3 File Offset: 0x0002D0E3
			public static void ClearBeforeGainUpdateHandlers()
			{
				Action.ShieldGain.OnBeforeGainUpdate = null;
			}

			// Token: 0x060011D8 RID: 4568 RVA: 0x0002EEEB File Offset: 0x0002D0EB
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.ShieldGain.OnIsBlockedUpdate = null;
			}

			// Token: 0x060011D9 RID: 4569 RVA: 0x0002EEF3 File Offset: 0x0002D0F3
			public static void ClearGainUpdateHandlers()
			{
				Action.ShieldGain.OnGainUpdate = null;
			}

			// Token: 0x060011DA RID: 4570 RVA: 0x0002EEFB File Offset: 0x0002D0FB
			public static void ClearAfterGainUpdateHandlers()
			{
				Action.ShieldGain.OnAfterGainUpdate = null;
			}

			// Token: 0x060011DB RID: 4571 RVA: 0x0002EF03 File Offset: 0x0002D103
			public static void ClearUpdateHandlers()
			{
				Action.ShieldGain.OnSourceFighterIndexUpdate = null;
				Action.ShieldGain.OnSourceCardIdUpdate = null;
				Action.ShieldGain.OnSourceStatusIdUpdate = null;
				Action.ShieldGain.OnTargetFighterIndexUpdate = null;
				Action.ShieldGain.OnBeforeGainUpdate = null;
				Action.ShieldGain.OnIsBlockedUpdate = null;
				Action.ShieldGain.OnGainUpdate = null;
				Action.ShieldGain.OnAfterGainUpdate = null;
			}

			// Token: 0x060011DC RID: 4572 RVA: 0x0002EF35 File Offset: 0x0002D135
			internal static Action.ShieldGain Deserialize(IReader reader, Path path = null)
			{
				Action.ShieldGain shieldGain = new Action.ShieldGain(path);
				shieldGain.Replace(reader, false);
				return shieldGain;
			}

			// Token: 0x060011DD RID: 4573 RVA: 0x0002EF48 File Offset: 0x0002D148
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Sized);
				case 7U:
					return new WireType?(WireType.Sized);
				case 8U:
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060011DE RID: 4574 RVA: 0x0002EFC4 File Offset: 0x0002D1C4
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.BeforeGain;
				case 3U:
					return this.Gain;
				case 5U:
					return this.AfterGain;
				case 6U:
					return this.SourceFighterIndex;
				case 7U:
					return this.SourceCardId;
				case 8U:
					return this.SourceStatusId;
				}
				return null;
			}

			// Token: 0x060011DF RID: 4575 RVA: 0x0002F028 File Offset: 0x0002D228
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.TargetFighterIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.TargetFighterIndex, Action.ShieldGain.OnTargetFighterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeGain = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeGain, Action.ShieldGain.OnBeforeGainUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.ShieldGain.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.Gain = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.Gain, Action.ShieldGain.OnGainUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterGain = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterGain, Action.ShieldGain.OnAfterGainUpdate, shouldNotify);
					return;
				case 6U:
					this.SourceFighterIndex = this.MaybeNotify<Option<uint>>(6U, Option<uint>.Deserialize(reader, this.Path.GetNested(6U)), this.SourceFighterIndex, Action.ShieldGain.OnSourceFighterIndexUpdate, shouldNotify);
					return;
				case 7U:
					this.SourceCardId = this.MaybeNotify<Option<uint>>(7U, Option<uint>.Deserialize(reader, this.Path.GetNested(7U)), this.SourceCardId, Action.ShieldGain.OnSourceCardIdUpdate, shouldNotify);
					return;
				case 8U:
					this.SourceStatusId = this.MaybeNotify<Option<uint>>(8U, Option<uint>.Deserialize(reader, this.Path.GetNested(8U)), this.SourceStatusId, Action.ShieldGain.OnSourceStatusIdUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060011E0 RID: 4576 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060011E1 RID: 4577 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060011E2 RID: 4578 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060011E3 RID: 4579 RVA: 0x0002F1BC File Offset: 0x0002D3BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.ShieldGain>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.ShieldGain> e = new FieldUpdateEventArgs<TValue, Action.ShieldGain>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200022B RID: 555
		public sealed class ShieldReduction : IAction, IState
		{
			// Token: 0x1700057A RID: 1402
			// (get) Token: 0x060011E4 RID: 4580 RVA: 0x0002F1E5 File Offset: 0x0002D3E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x1700057B RID: 1403
			// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0002F1ED File Offset: 0x0002D3ED
			// (set) Token: 0x060011E6 RID: 4582 RVA: 0x0002F1F5 File Offset: 0x0002D3F5
			public uint FighterIndex { get; set; }

			// Token: 0x1700057C RID: 1404
			// (get) Token: 0x060011E7 RID: 4583 RVA: 0x0002F1FE File Offset: 0x0002D3FE
			// (set) Token: 0x060011E8 RID: 4584 RVA: 0x0002F206 File Offset: 0x0002D406
			public Vector<Action> BeforeReduction { get; set; }

			// Token: 0x1700057D RID: 1405
			// (get) Token: 0x060011E9 RID: 4585 RVA: 0x0002F20F File Offset: 0x0002D40F
			// (set) Token: 0x060011EA RID: 4586 RVA: 0x0002F217 File Offset: 0x0002D417
			public bool IsBlocked { get; set; }

			// Token: 0x1700057E RID: 1406
			// (get) Token: 0x060011EB RID: 4587 RVA: 0x0002F220 File Offset: 0x0002D420
			// (set) Token: 0x060011EC RID: 4588 RVA: 0x0002F228 File Offset: 0x0002D428
			public Vector<Action> Reduction { get; set; }

			// Token: 0x1700057F RID: 1407
			// (get) Token: 0x060011ED RID: 4589 RVA: 0x0002F231 File Offset: 0x0002D431
			// (set) Token: 0x060011EE RID: 4590 RVA: 0x0002F239 File Offset: 0x0002D439
			public uint ShieldAmount { get; set; }

			// Token: 0x17000580 RID: 1408
			// (get) Token: 0x060011EF RID: 4591 RVA: 0x0002F242 File Offset: 0x0002D442
			// (set) Token: 0x060011F0 RID: 4592 RVA: 0x0002F24A File Offset: 0x0002D44A
			public Vector<Action> AfterReduction { get; set; }

			// Token: 0x060011F1 RID: 4593 RVA: 0x0002F253 File Offset: 0x0002D453
			public ShieldReduction() : this(null)
			{
			}

			// Token: 0x060011F2 RID: 4594 RVA: 0x0002F25C File Offset: 0x0002D45C
			internal ShieldReduction(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeReduction = new Vector<Action>(this.Path.GetNested(1U), null);
				this.Reduction = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterReduction = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x1400009B RID: 155
			// (add) Token: 0x060011F3 RID: 4595 RVA: 0x0002F2C8 File Offset: 0x0002D4C8
			// (remove) Token: 0x060011F4 RID: 4596 RVA: 0x0002F2FC File Offset: 0x0002D4FC
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.ShieldReduction>> OnFighterIndexUpdate;

			// Token: 0x1400009C RID: 156
			// (add) Token: 0x060011F5 RID: 4597 RVA: 0x0002F330 File Offset: 0x0002D530
			// (remove) Token: 0x060011F6 RID: 4598 RVA: 0x0002F364 File Offset: 0x0002D564
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ShieldReduction>> OnBeforeReductionUpdate;

			// Token: 0x1400009D RID: 157
			// (add) Token: 0x060011F7 RID: 4599 RVA: 0x0002F398 File Offset: 0x0002D598
			// (remove) Token: 0x060011F8 RID: 4600 RVA: 0x0002F3CC File Offset: 0x0002D5CC
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.ShieldReduction>> OnIsBlockedUpdate;

			// Token: 0x1400009E RID: 158
			// (add) Token: 0x060011F9 RID: 4601 RVA: 0x0002F400 File Offset: 0x0002D600
			// (remove) Token: 0x060011FA RID: 4602 RVA: 0x0002F434 File Offset: 0x0002D634
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ShieldReduction>> OnReductionUpdate;

			// Token: 0x1400009F RID: 159
			// (add) Token: 0x060011FB RID: 4603 RVA: 0x0002F468 File Offset: 0x0002D668
			// (remove) Token: 0x060011FC RID: 4604 RVA: 0x0002F49C File Offset: 0x0002D69C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.ShieldReduction>> OnShieldAmountUpdate;

			// Token: 0x140000A0 RID: 160
			// (add) Token: 0x060011FD RID: 4605 RVA: 0x0002F4D0 File Offset: 0x0002D6D0
			// (remove) Token: 0x060011FE RID: 4606 RVA: 0x0002F504 File Offset: 0x0002D704
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ShieldReduction>> OnAfterReductionUpdate;

			// Token: 0x060011FF RID: 4607 RVA: 0x0002F537 File Offset: 0x0002D737
			public static void ClearFighterIndexUpdateHandlers()
			{
				Action.ShieldReduction.OnFighterIndexUpdate = null;
			}

			// Token: 0x06001200 RID: 4608 RVA: 0x0002F53F File Offset: 0x0002D73F
			public static void ClearBeforeReductionUpdateHandlers()
			{
				Action.ShieldReduction.OnBeforeReductionUpdate = null;
			}

			// Token: 0x06001201 RID: 4609 RVA: 0x0002F547 File Offset: 0x0002D747
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.ShieldReduction.OnIsBlockedUpdate = null;
			}

			// Token: 0x06001202 RID: 4610 RVA: 0x0002F54F File Offset: 0x0002D74F
			public static void ClearReductionUpdateHandlers()
			{
				Action.ShieldReduction.OnReductionUpdate = null;
			}

			// Token: 0x06001203 RID: 4611 RVA: 0x0002F557 File Offset: 0x0002D757
			public static void ClearShieldAmountUpdateHandlers()
			{
				Action.ShieldReduction.OnShieldAmountUpdate = null;
			}

			// Token: 0x06001204 RID: 4612 RVA: 0x0002F55F File Offset: 0x0002D75F
			public static void ClearAfterReductionUpdateHandlers()
			{
				Action.ShieldReduction.OnAfterReductionUpdate = null;
			}

			// Token: 0x06001205 RID: 4613 RVA: 0x0002F567 File Offset: 0x0002D767
			public static void ClearUpdateHandlers()
			{
				Action.ShieldReduction.OnFighterIndexUpdate = null;
				Action.ShieldReduction.OnBeforeReductionUpdate = null;
				Action.ShieldReduction.OnIsBlockedUpdate = null;
				Action.ShieldReduction.OnReductionUpdate = null;
				Action.ShieldReduction.OnShieldAmountUpdate = null;
				Action.ShieldReduction.OnAfterReductionUpdate = null;
			}

			// Token: 0x06001206 RID: 4614 RVA: 0x0002F58D File Offset: 0x0002D78D
			internal static Action.ShieldReduction Deserialize(IReader reader, Path path = null)
			{
				Action.ShieldReduction shieldReduction = new Action.ShieldReduction(path);
				shieldReduction.Replace(reader, false);
				return shieldReduction;
			}

			// Token: 0x06001207 RID: 4615 RVA: 0x0002F5A0 File Offset: 0x0002D7A0
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001208 RID: 4616 RVA: 0x0002F600 File Offset: 0x0002D800
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.BeforeReduction;
				case 3U:
					return this.Reduction;
				case 5U:
					return this.AfterReduction;
				}
				return null;
			}

			// Token: 0x06001209 RID: 4617 RVA: 0x0002F638 File Offset: 0x0002D838
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.FighterIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.FighterIndex, Action.ShieldReduction.OnFighterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeReduction = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeReduction, Action.ShieldReduction.OnBeforeReductionUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.ShieldReduction.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.Reduction = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.Reduction, Action.ShieldReduction.OnReductionUpdate, shouldNotify);
					return;
				case 4U:
					this.ShieldAmount = this.MaybeNotify<uint>(4U, reader.ReadUInt32(), this.ShieldAmount, Action.ShieldReduction.OnShieldAmountUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterReduction = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterReduction, Action.ShieldReduction.OnAfterReductionUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x0600120A RID: 4618 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600120B RID: 4619 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600120C RID: 4620 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600120D RID: 4621 RVA: 0x0002F75C File Offset: 0x0002D95C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.ShieldReduction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.ShieldReduction> e = new FieldUpdateEventArgs<TValue, Action.ShieldReduction>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200022C RID: 556
		public sealed class Summoning : IAction, IState
		{
			// Token: 0x17000581 RID: 1409
			// (get) Token: 0x0600120E RID: 4622 RVA: 0x0002F785 File Offset: 0x0002D985
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000582 RID: 1410
			// (get) Token: 0x0600120F RID: 4623 RVA: 0x0002F78D File Offset: 0x0002D98D
			// (set) Token: 0x06001210 RID: 4624 RVA: 0x0002F795 File Offset: 0x0002D995
			public uint PlayerIndex { get; set; }

			// Token: 0x17000583 RID: 1411
			// (get) Token: 0x06001211 RID: 4625 RVA: 0x0002F79E File Offset: 0x0002D99E
			// (set) Token: 0x06001212 RID: 4626 RVA: 0x0002F7A6 File Offset: 0x0002D9A6
			public Vector<Action> BeforeSummoning { get; set; }

			// Token: 0x17000584 RID: 1412
			// (get) Token: 0x06001213 RID: 4627 RVA: 0x0002F7AF File Offset: 0x0002D9AF
			// (set) Token: 0x06001214 RID: 4628 RVA: 0x0002F7B7 File Offset: 0x0002D9B7
			public bool IsBlocked { get; set; }

			// Token: 0x17000585 RID: 1413
			// (get) Token: 0x06001215 RID: 4629 RVA: 0x0002F7C0 File Offset: 0x0002D9C0
			// (set) Token: 0x06001216 RID: 4630 RVA: 0x0002F7C8 File Offset: 0x0002D9C8
			public Vector<Action> TheSummoning { get; set; }

			// Token: 0x17000586 RID: 1414
			// (get) Token: 0x06001217 RID: 4631 RVA: 0x0002F7D1 File Offset: 0x0002D9D1
			// (set) Token: 0x06001218 RID: 4632 RVA: 0x0002F7D9 File Offset: 0x0002D9D9
			public Option<uint> FighterIndex { get; set; }

			// Token: 0x17000587 RID: 1415
			// (get) Token: 0x06001219 RID: 4633 RVA: 0x0002F7E2 File Offset: 0x0002D9E2
			// (set) Token: 0x0600121A RID: 4634 RVA: 0x0002F7EA File Offset: 0x0002D9EA
			public Vector<Action> AfterSummoning { get; set; }

			// Token: 0x0600121B RID: 4635 RVA: 0x0002F7F3 File Offset: 0x0002D9F3
			public Summoning() : this(null)
			{
			}

			// Token: 0x0600121C RID: 4636 RVA: 0x0002F7FC File Offset: 0x0002D9FC
			internal Summoning(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeSummoning = new Vector<Action>(this.Path.GetNested(1U), null);
				this.TheSummoning = new Vector<Action>(this.Path.GetNested(3U), null);
				this.FighterIndex = new Option<uint>(this.Path.GetNested(4U));
				this.AfterSummoning = new Vector<Action>(this.Path.GetNested(6U), null);
			}

			// Token: 0x140000A1 RID: 161
			// (add) Token: 0x0600121D RID: 4637 RVA: 0x0002F880 File Offset: 0x0002DA80
			// (remove) Token: 0x0600121E RID: 4638 RVA: 0x0002F8B4 File Offset: 0x0002DAB4
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Summoning>> OnPlayerIndexUpdate;

			// Token: 0x140000A2 RID: 162
			// (add) Token: 0x0600121F RID: 4639 RVA: 0x0002F8E8 File Offset: 0x0002DAE8
			// (remove) Token: 0x06001220 RID: 4640 RVA: 0x0002F91C File Offset: 0x0002DB1C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Summoning>> OnBeforeSummoningUpdate;

			// Token: 0x140000A3 RID: 163
			// (add) Token: 0x06001221 RID: 4641 RVA: 0x0002F950 File Offset: 0x0002DB50
			// (remove) Token: 0x06001222 RID: 4642 RVA: 0x0002F984 File Offset: 0x0002DB84
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.Summoning>> OnIsBlockedUpdate;

			// Token: 0x140000A4 RID: 164
			// (add) Token: 0x06001223 RID: 4643 RVA: 0x0002F9B8 File Offset: 0x0002DBB8
			// (remove) Token: 0x06001224 RID: 4644 RVA: 0x0002F9EC File Offset: 0x0002DBEC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Summoning>> OnTheSummoningUpdate;

			// Token: 0x140000A5 RID: 165
			// (add) Token: 0x06001225 RID: 4645 RVA: 0x0002FA20 File Offset: 0x0002DC20
			// (remove) Token: 0x06001226 RID: 4646 RVA: 0x0002FA54 File Offset: 0x0002DC54
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.Summoning>> OnFighterIndexUpdate;

			// Token: 0x140000A6 RID: 166
			// (add) Token: 0x06001227 RID: 4647 RVA: 0x0002FA88 File Offset: 0x0002DC88
			// (remove) Token: 0x06001228 RID: 4648 RVA: 0x0002FABC File Offset: 0x0002DCBC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Summoning>> OnAfterSummoningUpdate;

			// Token: 0x06001229 RID: 4649 RVA: 0x0002FAEF File Offset: 0x0002DCEF
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.Summoning.OnPlayerIndexUpdate = null;
			}

			// Token: 0x0600122A RID: 4650 RVA: 0x0002FAF7 File Offset: 0x0002DCF7
			public static void ClearBeforeSummoningUpdateHandlers()
			{
				Action.Summoning.OnBeforeSummoningUpdate = null;
			}

			// Token: 0x0600122B RID: 4651 RVA: 0x0002FAFF File Offset: 0x0002DCFF
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.Summoning.OnIsBlockedUpdate = null;
			}

			// Token: 0x0600122C RID: 4652 RVA: 0x0002FB07 File Offset: 0x0002DD07
			public static void ClearTheSummoningUpdateHandlers()
			{
				Action.Summoning.OnTheSummoningUpdate = null;
			}

			// Token: 0x0600122D RID: 4653 RVA: 0x0002FB0F File Offset: 0x0002DD0F
			public static void ClearFighterIndexUpdateHandlers()
			{
				Action.Summoning.OnFighterIndexUpdate = null;
			}

			// Token: 0x0600122E RID: 4654 RVA: 0x0002FB17 File Offset: 0x0002DD17
			public static void ClearAfterSummoningUpdateHandlers()
			{
				Action.Summoning.OnAfterSummoningUpdate = null;
			}

			// Token: 0x0600122F RID: 4655 RVA: 0x0002FB1F File Offset: 0x0002DD1F
			public static void ClearUpdateHandlers()
			{
				Action.Summoning.OnPlayerIndexUpdate = null;
				Action.Summoning.OnBeforeSummoningUpdate = null;
				Action.Summoning.OnIsBlockedUpdate = null;
				Action.Summoning.OnTheSummoningUpdate = null;
				Action.Summoning.OnFighterIndexUpdate = null;
				Action.Summoning.OnAfterSummoningUpdate = null;
			}

			// Token: 0x06001230 RID: 4656 RVA: 0x0002FB45 File Offset: 0x0002DD45
			internal static Action.Summoning Deserialize(IReader reader, Path path = null)
			{
				Action.Summoning summoning = new Action.Summoning(path);
				summoning.Replace(reader, false);
				return summoning;
			}

			// Token: 0x06001231 RID: 4657 RVA: 0x0002FB58 File Offset: 0x0002DD58
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06001232 RID: 4658 RVA: 0x0002FBBC File Offset: 0x0002DDBC
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.BeforeSummoning;
				case 3U:
					return this.TheSummoning;
				case 4U:
					return this.FighterIndex;
				case 6U:
					return this.AfterSummoning;
				}
				return null;
			}

			// Token: 0x06001233 RID: 4659 RVA: 0x0002FC08 File Offset: 0x0002DE08
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.Summoning.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeSummoning = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeSummoning, Action.Summoning.OnBeforeSummoningUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.Summoning.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.TheSummoning = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.TheSummoning, Action.Summoning.OnTheSummoningUpdate, shouldNotify);
					return;
				case 4U:
					this.FighterIndex = this.MaybeNotify<Option<uint>>(4U, Option<uint>.Deserialize(reader, this.Path.GetNested(4U)), this.FighterIndex, Action.Summoning.OnFighterIndexUpdate, shouldNotify);
					return;
				case 6U:
					this.AfterSummoning = this.MaybeNotify<Vector<Action>>(6U, Vector<Action>.Deserialize(reader, this.Path.GetNested(6U)), this.AfterSummoning, Action.Summoning.OnAfterSummoningUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001234 RID: 4660 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001235 RID: 4661 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001236 RID: 4662 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001237 RID: 4663 RVA: 0x0002FD3C File Offset: 0x0002DF3C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.Summoning>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.Summoning> e = new FieldUpdateEventArgs<TValue, Action.Summoning>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200022D RID: 557
		public sealed class CardAddition : IAction, IState
		{
			// Token: 0x17000588 RID: 1416
			// (get) Token: 0x06001238 RID: 4664 RVA: 0x0002FD65 File Offset: 0x0002DF65
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000589 RID: 1417
			// (get) Token: 0x06001239 RID: 4665 RVA: 0x0002FD6D File Offset: 0x0002DF6D
			// (set) Token: 0x0600123A RID: 4666 RVA: 0x0002FD75 File Offset: 0x0002DF75
			public Option<uint> SourceFighterIndex { get; set; }

			// Token: 0x1700058A RID: 1418
			// (get) Token: 0x0600123B RID: 4667 RVA: 0x0002FD7E File Offset: 0x0002DF7E
			// (set) Token: 0x0600123C RID: 4668 RVA: 0x0002FD86 File Offset: 0x0002DF86
			public Option<uint> SourceCardId { get; set; }

			// Token: 0x1700058B RID: 1419
			// (get) Token: 0x0600123D RID: 4669 RVA: 0x0002FD8F File Offset: 0x0002DF8F
			// (set) Token: 0x0600123E RID: 4670 RVA: 0x0002FD97 File Offset: 0x0002DF97
			public Option<uint> SourceStatusId { get; set; }

			// Token: 0x1700058C RID: 1420
			// (get) Token: 0x0600123F RID: 4671 RVA: 0x0002FDA0 File Offset: 0x0002DFA0
			// (set) Token: 0x06001240 RID: 4672 RVA: 0x0002FDA8 File Offset: 0x0002DFA8
			public uint PlayerIndex { get; set; }

			// Token: 0x1700058D RID: 1421
			// (get) Token: 0x06001241 RID: 4673 RVA: 0x0002FDB1 File Offset: 0x0002DFB1
			// (set) Token: 0x06001242 RID: 4674 RVA: 0x0002FDB9 File Offset: 0x0002DFB9
			public bool FullCardsInHand { get; set; }

			// Token: 0x1700058E RID: 1422
			// (get) Token: 0x06001243 RID: 4675 RVA: 0x0002FDC2 File Offset: 0x0002DFC2
			// (set) Token: 0x06001244 RID: 4676 RVA: 0x0002FDCA File Offset: 0x0002DFCA
			public Vector<Action> BeforeCardAddition { get; set; }

			// Token: 0x1700058F RID: 1423
			// (get) Token: 0x06001245 RID: 4677 RVA: 0x0002FDD3 File Offset: 0x0002DFD3
			// (set) Token: 0x06001246 RID: 4678 RVA: 0x0002FDDB File Offset: 0x0002DFDB
			public bool IsBlocked { get; set; }

			// Token: 0x17000590 RID: 1424
			// (get) Token: 0x06001247 RID: 4679 RVA: 0x0002FDE4 File Offset: 0x0002DFE4
			// (set) Token: 0x06001248 RID: 4680 RVA: 0x0002FDEC File Offset: 0x0002DFEC
			public Vector<Action> TheCardAddition { get; set; }

			// Token: 0x17000591 RID: 1425
			// (get) Token: 0x06001249 RID: 4681 RVA: 0x0002FDF5 File Offset: 0x0002DFF5
			// (set) Token: 0x0600124A RID: 4682 RVA: 0x0002FDFD File Offset: 0x0002DFFD
			public Option<uint> CardId { get; set; }

			// Token: 0x17000592 RID: 1426
			// (get) Token: 0x0600124B RID: 4683 RVA: 0x0002FE06 File Offset: 0x0002E006
			// (set) Token: 0x0600124C RID: 4684 RVA: 0x0002FE0E File Offset: 0x0002E00E
			public Option<CardPile> Pile { get; set; }

			// Token: 0x17000593 RID: 1427
			// (get) Token: 0x0600124D RID: 4685 RVA: 0x0002FE17 File Offset: 0x0002E017
			// (set) Token: 0x0600124E RID: 4686 RVA: 0x0002FE1F File Offset: 0x0002E01F
			public Vector<Action> AfterCardAddition { get; set; }

			// Token: 0x0600124F RID: 4687 RVA: 0x0002FE28 File Offset: 0x0002E028
			public CardAddition() : this(null)
			{
			}

			// Token: 0x06001250 RID: 4688 RVA: 0x0002FE34 File Offset: 0x0002E034
			internal CardAddition(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.SourceFighterIndex = new Option<uint>(this.Path.GetNested(8U));
				this.SourceCardId = new Option<uint>(this.Path.GetNested(9U));
				this.SourceStatusId = new Option<uint>(this.Path.GetNested(10U));
				this.BeforeCardAddition = new Vector<Action>(this.Path.GetNested(2U), null);
				this.TheCardAddition = new Vector<Action>(this.Path.GetNested(4U), null);
				this.CardId = new Option<uint>(this.Path.GetNested(5U));
				this.Pile = new Option<CardPile>(this.Path.GetNested(6U));
				this.AfterCardAddition = new Vector<Action>(this.Path.GetNested(7U), null);
			}

			// Token: 0x140000A7 RID: 167
			// (add) Token: 0x06001251 RID: 4689 RVA: 0x0002FF14 File Offset: 0x0002E114
			// (remove) Token: 0x06001252 RID: 4690 RVA: 0x0002FF48 File Offset: 0x0002E148
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.CardAddition>> OnSourceFighterIndexUpdate;

			// Token: 0x140000A8 RID: 168
			// (add) Token: 0x06001253 RID: 4691 RVA: 0x0002FF7C File Offset: 0x0002E17C
			// (remove) Token: 0x06001254 RID: 4692 RVA: 0x0002FFB0 File Offset: 0x0002E1B0
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.CardAddition>> OnSourceCardIdUpdate;

			// Token: 0x140000A9 RID: 169
			// (add) Token: 0x06001255 RID: 4693 RVA: 0x0002FFE4 File Offset: 0x0002E1E4
			// (remove) Token: 0x06001256 RID: 4694 RVA: 0x00030018 File Offset: 0x0002E218
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.CardAddition>> OnSourceStatusIdUpdate;

			// Token: 0x140000AA RID: 170
			// (add) Token: 0x06001257 RID: 4695 RVA: 0x0003004C File Offset: 0x0002E24C
			// (remove) Token: 0x06001258 RID: 4696 RVA: 0x00030080 File Offset: 0x0002E280
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardAddition>> OnPlayerIndexUpdate;

			// Token: 0x140000AB RID: 171
			// (add) Token: 0x06001259 RID: 4697 RVA: 0x000300B4 File Offset: 0x0002E2B4
			// (remove) Token: 0x0600125A RID: 4698 RVA: 0x000300E8 File Offset: 0x0002E2E8
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.CardAddition>> OnFullCardsInHandUpdate;

			// Token: 0x140000AC RID: 172
			// (add) Token: 0x0600125B RID: 4699 RVA: 0x0003011C File Offset: 0x0002E31C
			// (remove) Token: 0x0600125C RID: 4700 RVA: 0x00030150 File Offset: 0x0002E350
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardAddition>> OnBeforeCardAdditionUpdate;

			// Token: 0x140000AD RID: 173
			// (add) Token: 0x0600125D RID: 4701 RVA: 0x00030184 File Offset: 0x0002E384
			// (remove) Token: 0x0600125E RID: 4702 RVA: 0x000301B8 File Offset: 0x0002E3B8
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.CardAddition>> OnIsBlockedUpdate;

			// Token: 0x140000AE RID: 174
			// (add) Token: 0x0600125F RID: 4703 RVA: 0x000301EC File Offset: 0x0002E3EC
			// (remove) Token: 0x06001260 RID: 4704 RVA: 0x00030220 File Offset: 0x0002E420
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardAddition>> OnTheCardAdditionUpdate;

			// Token: 0x140000AF RID: 175
			// (add) Token: 0x06001261 RID: 4705 RVA: 0x00030254 File Offset: 0x0002E454
			// (remove) Token: 0x06001262 RID: 4706 RVA: 0x00030288 File Offset: 0x0002E488
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.CardAddition>> OnCardIdUpdate;

			// Token: 0x140000B0 RID: 176
			// (add) Token: 0x06001263 RID: 4707 RVA: 0x000302BC File Offset: 0x0002E4BC
			// (remove) Token: 0x06001264 RID: 4708 RVA: 0x000302F0 File Offset: 0x0002E4F0
			public static event EventHandler<FieldUpdateEventArgs<Option<CardPile>, Action.CardAddition>> OnPileUpdate;

			// Token: 0x140000B1 RID: 177
			// (add) Token: 0x06001265 RID: 4709 RVA: 0x00030324 File Offset: 0x0002E524
			// (remove) Token: 0x06001266 RID: 4710 RVA: 0x00030358 File Offset: 0x0002E558
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardAddition>> OnAfterCardAdditionUpdate;

			// Token: 0x06001267 RID: 4711 RVA: 0x0003038B File Offset: 0x0002E58B
			public static void ClearSourceFighterIndexUpdateHandlers()
			{
				Action.CardAddition.OnSourceFighterIndexUpdate = null;
			}

			// Token: 0x06001268 RID: 4712 RVA: 0x00030393 File Offset: 0x0002E593
			public static void ClearSourceCardIdUpdateHandlers()
			{
				Action.CardAddition.OnSourceCardIdUpdate = null;
			}

			// Token: 0x06001269 RID: 4713 RVA: 0x0003039B File Offset: 0x0002E59B
			public static void ClearSourceStatusIdUpdateHandlers()
			{
				Action.CardAddition.OnSourceStatusIdUpdate = null;
			}

			// Token: 0x0600126A RID: 4714 RVA: 0x000303A3 File Offset: 0x0002E5A3
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.CardAddition.OnPlayerIndexUpdate = null;
			}

			// Token: 0x0600126B RID: 4715 RVA: 0x000303AB File Offset: 0x0002E5AB
			public static void ClearFullCardsInHandUpdateHandlers()
			{
				Action.CardAddition.OnFullCardsInHandUpdate = null;
			}

			// Token: 0x0600126C RID: 4716 RVA: 0x000303B3 File Offset: 0x0002E5B3
			public static void ClearBeforeCardAdditionUpdateHandlers()
			{
				Action.CardAddition.OnBeforeCardAdditionUpdate = null;
			}

			// Token: 0x0600126D RID: 4717 RVA: 0x000303BB File Offset: 0x0002E5BB
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.CardAddition.OnIsBlockedUpdate = null;
			}

			// Token: 0x0600126E RID: 4718 RVA: 0x000303C3 File Offset: 0x0002E5C3
			public static void ClearTheCardAdditionUpdateHandlers()
			{
				Action.CardAddition.OnTheCardAdditionUpdate = null;
			}

			// Token: 0x0600126F RID: 4719 RVA: 0x000303CB File Offset: 0x0002E5CB
			public static void ClearCardIdUpdateHandlers()
			{
				Action.CardAddition.OnCardIdUpdate = null;
			}

			// Token: 0x06001270 RID: 4720 RVA: 0x000303D3 File Offset: 0x0002E5D3
			public static void ClearPileUpdateHandlers()
			{
				Action.CardAddition.OnPileUpdate = null;
			}

			// Token: 0x06001271 RID: 4721 RVA: 0x000303DB File Offset: 0x0002E5DB
			public static void ClearAfterCardAdditionUpdateHandlers()
			{
				Action.CardAddition.OnAfterCardAdditionUpdate = null;
			}

			// Token: 0x06001272 RID: 4722 RVA: 0x000303E4 File Offset: 0x0002E5E4
			public static void ClearUpdateHandlers()
			{
				Action.CardAddition.OnSourceFighterIndexUpdate = null;
				Action.CardAddition.OnSourceCardIdUpdate = null;
				Action.CardAddition.OnSourceStatusIdUpdate = null;
				Action.CardAddition.OnPlayerIndexUpdate = null;
				Action.CardAddition.OnFullCardsInHandUpdate = null;
				Action.CardAddition.OnBeforeCardAdditionUpdate = null;
				Action.CardAddition.OnIsBlockedUpdate = null;
				Action.CardAddition.OnTheCardAdditionUpdate = null;
				Action.CardAddition.OnCardIdUpdate = null;
				Action.CardAddition.OnPileUpdate = null;
				Action.CardAddition.OnAfterCardAdditionUpdate = null;
			}

			// Token: 0x06001273 RID: 4723 RVA: 0x00030433 File Offset: 0x0002E633
			internal static Action.CardAddition Deserialize(IReader reader, Path path = null)
			{
				Action.CardAddition cardAddition = new Action.CardAddition(path);
				cardAddition.Replace(reader, false);
				return cardAddition;
			}

			// Token: 0x06001274 RID: 4724 RVA: 0x00030444 File Offset: 0x0002E644
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Sized);
				case 7U:
					return new WireType?(WireType.Sized);
				case 8U:
					return new WireType?(WireType.Sized);
				case 9U:
					return new WireType?(WireType.Sized);
				case 10U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001275 RID: 4725 RVA: 0x000304DC File Offset: 0x0002E6DC
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 2U:
					return this.BeforeCardAddition;
				case 4U:
					return this.TheCardAddition;
				case 5U:
					return this.CardId;
				case 6U:
					return this.Pile;
				case 7U:
					return this.AfterCardAddition;
				case 8U:
					return this.SourceFighterIndex;
				case 9U:
					return this.SourceCardId;
				case 10U:
					return this.SourceStatusId;
				}
				return null;
			}

			// Token: 0x06001276 RID: 4726 RVA: 0x00030550 File Offset: 0x0002E750
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.CardAddition.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.FullCardsInHand = this.MaybeNotify<bool>(1U, reader.ReadBoolean(), this.FullCardsInHand, Action.CardAddition.OnFullCardsInHandUpdate, shouldNotify);
					return;
				case 2U:
					this.BeforeCardAddition = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.BeforeCardAddition, Action.CardAddition.OnBeforeCardAdditionUpdate, shouldNotify);
					return;
				case 3U:
					this.IsBlocked = this.MaybeNotify<bool>(3U, reader.ReadBoolean(), this.IsBlocked, Action.CardAddition.OnIsBlockedUpdate, shouldNotify);
					return;
				case 4U:
					this.TheCardAddition = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.TheCardAddition, Action.CardAddition.OnTheCardAdditionUpdate, shouldNotify);
					return;
				case 5U:
					this.CardId = this.MaybeNotify<Option<uint>>(5U, Option<uint>.Deserialize(reader, this.Path.GetNested(5U)), this.CardId, Action.CardAddition.OnCardIdUpdate, shouldNotify);
					return;
				case 6U:
					this.Pile = this.MaybeNotify<Option<CardPile>>(6U, Option<CardPile>.Deserialize(reader, this.Path.GetNested(6U)), this.Pile, Action.CardAddition.OnPileUpdate, shouldNotify);
					return;
				case 7U:
					this.AfterCardAddition = this.MaybeNotify<Vector<Action>>(7U, Vector<Action>.Deserialize(reader, this.Path.GetNested(7U)), this.AfterCardAddition, Action.CardAddition.OnAfterCardAdditionUpdate, shouldNotify);
					return;
				case 8U:
					this.SourceFighterIndex = this.MaybeNotify<Option<uint>>(8U, Option<uint>.Deserialize(reader, this.Path.GetNested(8U)), this.SourceFighterIndex, Action.CardAddition.OnSourceFighterIndexUpdate, shouldNotify);
					return;
				case 9U:
					this.SourceCardId = this.MaybeNotify<Option<uint>>(9U, Option<uint>.Deserialize(reader, this.Path.GetNested(9U)), this.SourceCardId, Action.CardAddition.OnSourceCardIdUpdate, shouldNotify);
					return;
				case 10U:
					this.SourceStatusId = this.MaybeNotify<Option<uint>>(10U, Option<uint>.Deserialize(reader, this.Path.GetNested(10U)), this.SourceStatusId, Action.CardAddition.OnSourceStatusIdUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001277 RID: 4727 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001278 RID: 4728 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001279 RID: 4729 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600127A RID: 4730 RVA: 0x0003076C File Offset: 0x0002E96C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CardAddition>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CardAddition> e = new FieldUpdateEventArgs<TValue, Action.CardAddition>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200022E RID: 558
		public sealed class CardRevelation : IAction, IState
		{
			// Token: 0x17000594 RID: 1428
			// (get) Token: 0x0600127B RID: 4731 RVA: 0x00030795 File Offset: 0x0002E995
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000595 RID: 1429
			// (get) Token: 0x0600127C RID: 4732 RVA: 0x0003079D File Offset: 0x0002E99D
			// (set) Token: 0x0600127D RID: 4733 RVA: 0x000307A5 File Offset: 0x0002E9A5
			public Vector<Action> BeforeCardRevelation { get; set; }

			// Token: 0x17000596 RID: 1430
			// (get) Token: 0x0600127E RID: 4734 RVA: 0x000307AE File Offset: 0x0002E9AE
			// (set) Token: 0x0600127F RID: 4735 RVA: 0x000307B6 File Offset: 0x0002E9B6
			public bool IsBlocked { get; set; }

			// Token: 0x17000597 RID: 1431
			// (get) Token: 0x06001280 RID: 4736 RVA: 0x000307BF File Offset: 0x0002E9BF
			// (set) Token: 0x06001281 RID: 4737 RVA: 0x000307C7 File Offset: 0x0002E9C7
			public Vector<uint> Cards { get; set; }

			// Token: 0x17000598 RID: 1432
			// (get) Token: 0x06001282 RID: 4738 RVA: 0x000307D0 File Offset: 0x0002E9D0
			// (set) Token: 0x06001283 RID: 4739 RVA: 0x000307D8 File Offset: 0x0002E9D8
			public Option<CardPile> Pile { get; set; }

			// Token: 0x17000599 RID: 1433
			// (get) Token: 0x06001284 RID: 4740 RVA: 0x000307E1 File Offset: 0x0002E9E1
			// (set) Token: 0x06001285 RID: 4741 RVA: 0x000307E9 File Offset: 0x0002E9E9
			public Vector<Action> AfterCardRevelation { get; set; }

			// Token: 0x06001286 RID: 4742 RVA: 0x000307F2 File Offset: 0x0002E9F2
			public CardRevelation() : this(null)
			{
			}

			// Token: 0x06001287 RID: 4743 RVA: 0x000307FC File Offset: 0x0002E9FC
			internal CardRevelation(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeCardRevelation = new Vector<Action>(this.Path.GetNested(0U), null);
				this.Cards = new Vector<uint>(this.Path.GetNested(2U), null);
				this.Pile = new Option<CardPile>(this.Path.GetNested(3U));
				this.AfterCardRevelation = new Vector<Action>(this.Path.GetNested(4U), null);
			}

			// Token: 0x140000B2 RID: 178
			// (add) Token: 0x06001288 RID: 4744 RVA: 0x00030880 File Offset: 0x0002EA80
			// (remove) Token: 0x06001289 RID: 4745 RVA: 0x000308B4 File Offset: 0x0002EAB4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardRevelation>> OnBeforeCardRevelationUpdate;

			// Token: 0x140000B3 RID: 179
			// (add) Token: 0x0600128A RID: 4746 RVA: 0x000308E8 File Offset: 0x0002EAE8
			// (remove) Token: 0x0600128B RID: 4747 RVA: 0x0003091C File Offset: 0x0002EB1C
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.CardRevelation>> OnIsBlockedUpdate;

			// Token: 0x140000B4 RID: 180
			// (add) Token: 0x0600128C RID: 4748 RVA: 0x00030950 File Offset: 0x0002EB50
			// (remove) Token: 0x0600128D RID: 4749 RVA: 0x00030984 File Offset: 0x0002EB84
			public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, Action.CardRevelation>> OnCardsUpdate;

			// Token: 0x140000B5 RID: 181
			// (add) Token: 0x0600128E RID: 4750 RVA: 0x000309B8 File Offset: 0x0002EBB8
			// (remove) Token: 0x0600128F RID: 4751 RVA: 0x000309EC File Offset: 0x0002EBEC
			public static event EventHandler<FieldUpdateEventArgs<Option<CardPile>, Action.CardRevelation>> OnPileUpdate;

			// Token: 0x140000B6 RID: 182
			// (add) Token: 0x06001290 RID: 4752 RVA: 0x00030A20 File Offset: 0x0002EC20
			// (remove) Token: 0x06001291 RID: 4753 RVA: 0x00030A54 File Offset: 0x0002EC54
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardRevelation>> OnAfterCardRevelationUpdate;

			// Token: 0x06001292 RID: 4754 RVA: 0x00030A87 File Offset: 0x0002EC87
			public static void ClearBeforeCardRevelationUpdateHandlers()
			{
				Action.CardRevelation.OnBeforeCardRevelationUpdate = null;
			}

			// Token: 0x06001293 RID: 4755 RVA: 0x00030A8F File Offset: 0x0002EC8F
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.CardRevelation.OnIsBlockedUpdate = null;
			}

			// Token: 0x06001294 RID: 4756 RVA: 0x00030A97 File Offset: 0x0002EC97
			public static void ClearCardsUpdateHandlers()
			{
				Action.CardRevelation.OnCardsUpdate = null;
			}

			// Token: 0x06001295 RID: 4757 RVA: 0x00030A9F File Offset: 0x0002EC9F
			public static void ClearPileUpdateHandlers()
			{
				Action.CardRevelation.OnPileUpdate = null;
			}

			// Token: 0x06001296 RID: 4758 RVA: 0x00030AA7 File Offset: 0x0002ECA7
			public static void ClearAfterCardRevelationUpdateHandlers()
			{
				Action.CardRevelation.OnAfterCardRevelationUpdate = null;
			}

			// Token: 0x06001297 RID: 4759 RVA: 0x00030AAF File Offset: 0x0002ECAF
			public static void ClearUpdateHandlers()
			{
				Action.CardRevelation.OnBeforeCardRevelationUpdate = null;
				Action.CardRevelation.OnIsBlockedUpdate = null;
				Action.CardRevelation.OnCardsUpdate = null;
				Action.CardRevelation.OnPileUpdate = null;
				Action.CardRevelation.OnAfterCardRevelationUpdate = null;
			}

			// Token: 0x06001298 RID: 4760 RVA: 0x00030ACF File Offset: 0x0002ECCF
			internal static Action.CardRevelation Deserialize(IReader reader, Path path = null)
			{
				Action.CardRevelation cardRevelation = new Action.CardRevelation(path);
				cardRevelation.Replace(reader, false);
				return cardRevelation;
			}

			// Token: 0x06001299 RID: 4761 RVA: 0x00030AE0 File Offset: 0x0002ECE0
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x0600129A RID: 4762 RVA: 0x00030B35 File Offset: 0x0002ED35
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.BeforeCardRevelation;
				case 2U:
					return this.Cards;
				case 3U:
					return this.Pile;
				case 4U:
					return this.AfterCardRevelation;
				}
				return null;
			}

			// Token: 0x0600129B RID: 4763 RVA: 0x00030B70 File Offset: 0x0002ED70
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.BeforeCardRevelation = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.BeforeCardRevelation, Action.CardRevelation.OnBeforeCardRevelationUpdate, shouldNotify);
					return;
				case 1U:
					this.IsBlocked = this.MaybeNotify<bool>(1U, reader.ReadBoolean(), this.IsBlocked, Action.CardRevelation.OnIsBlockedUpdate, shouldNotify);
					return;
				case 2U:
					this.Cards = this.MaybeNotify<Vector<uint>>(2U, Vector<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.Cards, Action.CardRevelation.OnCardsUpdate, shouldNotify);
					return;
				case 3U:
					this.Pile = this.MaybeNotify<Option<CardPile>>(3U, Option<CardPile>.Deserialize(reader, this.Path.GetNested(3U)), this.Pile, Action.CardRevelation.OnPileUpdate, shouldNotify);
					return;
				case 4U:
					this.AfterCardRevelation = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterCardRevelation, Action.CardRevelation.OnAfterCardRevelationUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x0600129C RID: 4764 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600129D RID: 4765 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600129E RID: 4766 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600129F RID: 4767 RVA: 0x00030C78 File Offset: 0x0002EE78
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CardRevelation>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CardRevelation> e = new FieldUpdateEventArgs<TValue, Action.CardRevelation>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200022F RID: 559
		public sealed class StatusCast : IAction, IState
		{
			// Token: 0x1700059A RID: 1434
			// (get) Token: 0x060012A0 RID: 4768 RVA: 0x00030CA1 File Offset: 0x0002EEA1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x1700059B RID: 1435
			// (get) Token: 0x060012A1 RID: 4769 RVA: 0x00030CA9 File Offset: 0x0002EEA9
			// (set) Token: 0x060012A2 RID: 4770 RVA: 0x00030CB1 File Offset: 0x0002EEB1
			public Option<uint> CardId { get; set; }

			// Token: 0x1700059C RID: 1436
			// (get) Token: 0x060012A3 RID: 4771 RVA: 0x00030CBA File Offset: 0x0002EEBA
			// (set) Token: 0x060012A4 RID: 4772 RVA: 0x00030CC2 File Offset: 0x0002EEC2
			public Vector<Action> BeforeStatusCast { get; set; }

			// Token: 0x1700059D RID: 1437
			// (get) Token: 0x060012A5 RID: 4773 RVA: 0x00030CCB File Offset: 0x0002EECB
			// (set) Token: 0x060012A6 RID: 4774 RVA: 0x00030CD3 File Offset: 0x0002EED3
			public bool IsBlocked { get; set; }

			// Token: 0x1700059E RID: 1438
			// (get) Token: 0x060012A7 RID: 4775 RVA: 0x00030CDC File Offset: 0x0002EEDC
			// (set) Token: 0x060012A8 RID: 4776 RVA: 0x00030CE4 File Offset: 0x0002EEE4
			public Vector<Action> TheStatusCast { get; set; }

			// Token: 0x1700059F RID: 1439
			// (get) Token: 0x060012A9 RID: 4777 RVA: 0x00030CED File Offset: 0x0002EEED
			// (set) Token: 0x060012AA RID: 4778 RVA: 0x00030CF5 File Offset: 0x0002EEF5
			public Vector<Action> AfterStatusCast { get; set; }

			// Token: 0x060012AB RID: 4779 RVA: 0x00030CFE File Offset: 0x0002EEFE
			public StatusCast() : this(null)
			{
			}

			// Token: 0x060012AC RID: 4780 RVA: 0x00030D08 File Offset: 0x0002EF08
			internal StatusCast(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.CardId = new Option<uint>(this.Path.GetNested(0U));
				this.BeforeStatusCast = new Vector<Action>(this.Path.GetNested(1U), null);
				this.TheStatusCast = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterStatusCast = new Vector<Action>(this.Path.GetNested(4U), null);
			}

			// Token: 0x140000B7 RID: 183
			// (add) Token: 0x060012AD RID: 4781 RVA: 0x00030D8C File Offset: 0x0002EF8C
			// (remove) Token: 0x060012AE RID: 4782 RVA: 0x00030DC0 File Offset: 0x0002EFC0
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.StatusCast>> OnCardIdUpdate;

			// Token: 0x140000B8 RID: 184
			// (add) Token: 0x060012AF RID: 4783 RVA: 0x00030DF4 File Offset: 0x0002EFF4
			// (remove) Token: 0x060012B0 RID: 4784 RVA: 0x00030E28 File Offset: 0x0002F028
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusCast>> OnBeforeStatusCastUpdate;

			// Token: 0x140000B9 RID: 185
			// (add) Token: 0x060012B1 RID: 4785 RVA: 0x00030E5C File Offset: 0x0002F05C
			// (remove) Token: 0x060012B2 RID: 4786 RVA: 0x00030E90 File Offset: 0x0002F090
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.StatusCast>> OnIsBlockedUpdate;

			// Token: 0x140000BA RID: 186
			// (add) Token: 0x060012B3 RID: 4787 RVA: 0x00030EC4 File Offset: 0x0002F0C4
			// (remove) Token: 0x060012B4 RID: 4788 RVA: 0x00030EF8 File Offset: 0x0002F0F8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusCast>> OnTheStatusCastUpdate;

			// Token: 0x140000BB RID: 187
			// (add) Token: 0x060012B5 RID: 4789 RVA: 0x00030F2C File Offset: 0x0002F12C
			// (remove) Token: 0x060012B6 RID: 4790 RVA: 0x00030F60 File Offset: 0x0002F160
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusCast>> OnAfterStatusCastUpdate;

			// Token: 0x060012B7 RID: 4791 RVA: 0x00030F93 File Offset: 0x0002F193
			public static void ClearCardIdUpdateHandlers()
			{
				Action.StatusCast.OnCardIdUpdate = null;
			}

			// Token: 0x060012B8 RID: 4792 RVA: 0x00030F9B File Offset: 0x0002F19B
			public static void ClearBeforeStatusCastUpdateHandlers()
			{
				Action.StatusCast.OnBeforeStatusCastUpdate = null;
			}

			// Token: 0x060012B9 RID: 4793 RVA: 0x00030FA3 File Offset: 0x0002F1A3
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.StatusCast.OnIsBlockedUpdate = null;
			}

			// Token: 0x060012BA RID: 4794 RVA: 0x00030FAB File Offset: 0x0002F1AB
			public static void ClearTheStatusCastUpdateHandlers()
			{
				Action.StatusCast.OnTheStatusCastUpdate = null;
			}

			// Token: 0x060012BB RID: 4795 RVA: 0x00030FB3 File Offset: 0x0002F1B3
			public static void ClearAfterStatusCastUpdateHandlers()
			{
				Action.StatusCast.OnAfterStatusCastUpdate = null;
			}

			// Token: 0x060012BC RID: 4796 RVA: 0x00030FBB File Offset: 0x0002F1BB
			public static void ClearUpdateHandlers()
			{
				Action.StatusCast.OnCardIdUpdate = null;
				Action.StatusCast.OnBeforeStatusCastUpdate = null;
				Action.StatusCast.OnIsBlockedUpdate = null;
				Action.StatusCast.OnTheStatusCastUpdate = null;
				Action.StatusCast.OnAfterStatusCastUpdate = null;
			}

			// Token: 0x060012BD RID: 4797 RVA: 0x00030FDB File Offset: 0x0002F1DB
			internal static Action.StatusCast Deserialize(IReader reader, Path path = null)
			{
				Action.StatusCast statusCast = new Action.StatusCast(path);
				statusCast.Replace(reader, false);
				return statusCast;
			}

			// Token: 0x060012BE RID: 4798 RVA: 0x00030FEC File Offset: 0x0002F1EC
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x060012BF RID: 4799 RVA: 0x00031041 File Offset: 0x0002F241
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.CardId;
				case 1U:
					return this.BeforeStatusCast;
				case 3U:
					return this.TheStatusCast;
				case 4U:
					return this.AfterStatusCast;
				}
				return null;
			}

			// Token: 0x060012C0 RID: 4800 RVA: 0x0003107C File Offset: 0x0002F27C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.CardId = this.MaybeNotify<Option<uint>>(0U, Option<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.CardId, Action.StatusCast.OnCardIdUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeStatusCast = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeStatusCast, Action.StatusCast.OnBeforeStatusCastUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.StatusCast.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.TheStatusCast = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.TheStatusCast, Action.StatusCast.OnTheStatusCastUpdate, shouldNotify);
					return;
				case 4U:
					this.AfterStatusCast = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterStatusCast, Action.StatusCast.OnAfterStatusCastUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060012C1 RID: 4801 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060012C2 RID: 4802 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060012C3 RID: 4803 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060012C4 RID: 4804 RVA: 0x00031184 File Offset: 0x0002F384
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.StatusCast>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.StatusCast> e = new FieldUpdateEventArgs<TValue, Action.StatusCast>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000230 RID: 560
		public sealed class Scry : IAction, IState
		{
			// Token: 0x170005A0 RID: 1440
			// (get) Token: 0x060012C5 RID: 4805 RVA: 0x000311AD File Offset: 0x0002F3AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005A1 RID: 1441
			// (get) Token: 0x060012C6 RID: 4806 RVA: 0x000311B5 File Offset: 0x0002F3B5
			// (set) Token: 0x060012C7 RID: 4807 RVA: 0x000311BD File Offset: 0x0002F3BD
			public uint PlayerIndex { get; set; }

			// Token: 0x170005A2 RID: 1442
			// (get) Token: 0x060012C8 RID: 4808 RVA: 0x000311C6 File Offset: 0x0002F3C6
			// (set) Token: 0x060012C9 RID: 4809 RVA: 0x000311CE File Offset: 0x0002F3CE
			public Vector<Action> BeforeScry { get; set; }

			// Token: 0x170005A3 RID: 1443
			// (get) Token: 0x060012CA RID: 4810 RVA: 0x000311D7 File Offset: 0x0002F3D7
			// (set) Token: 0x060012CB RID: 4811 RVA: 0x000311DF File Offset: 0x0002F3DF
			public bool IsBlocked { get; set; }

			// Token: 0x170005A4 RID: 1444
			// (get) Token: 0x060012CC RID: 4812 RVA: 0x000311E8 File Offset: 0x0002F3E8
			// (set) Token: 0x060012CD RID: 4813 RVA: 0x000311F0 File Offset: 0x0002F3F0
			public Vector<Action> TheScry { get; set; }

			// Token: 0x170005A5 RID: 1445
			// (get) Token: 0x060012CE RID: 4814 RVA: 0x000311F9 File Offset: 0x0002F3F9
			// (set) Token: 0x060012CF RID: 4815 RVA: 0x00031201 File Offset: 0x0002F401
			public Option<uint> Amount { get; set; }

			// Token: 0x170005A6 RID: 1446
			// (get) Token: 0x060012D0 RID: 4816 RVA: 0x0003120A File Offset: 0x0002F40A
			// (set) Token: 0x060012D1 RID: 4817 RVA: 0x00031212 File Offset: 0x0002F412
			public Vector<Action> AfterScry { get; set; }

			// Token: 0x060012D2 RID: 4818 RVA: 0x0003121B File Offset: 0x0002F41B
			public Scry() : this(null)
			{
			}

			// Token: 0x060012D3 RID: 4819 RVA: 0x00031224 File Offset: 0x0002F424
			internal Scry(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeScry = new Vector<Action>(this.Path.GetNested(1U), null);
				this.TheScry = new Vector<Action>(this.Path.GetNested(3U), null);
				this.Amount = new Option<uint>(this.Path.GetNested(4U));
				this.AfterScry = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x140000BC RID: 188
			// (add) Token: 0x060012D4 RID: 4820 RVA: 0x000312A8 File Offset: 0x0002F4A8
			// (remove) Token: 0x060012D5 RID: 4821 RVA: 0x000312DC File Offset: 0x0002F4DC
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Scry>> OnPlayerIndexUpdate;

			// Token: 0x140000BD RID: 189
			// (add) Token: 0x060012D6 RID: 4822 RVA: 0x00031310 File Offset: 0x0002F510
			// (remove) Token: 0x060012D7 RID: 4823 RVA: 0x00031344 File Offset: 0x0002F544
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Scry>> OnBeforeScryUpdate;

			// Token: 0x140000BE RID: 190
			// (add) Token: 0x060012D8 RID: 4824 RVA: 0x00031378 File Offset: 0x0002F578
			// (remove) Token: 0x060012D9 RID: 4825 RVA: 0x000313AC File Offset: 0x0002F5AC
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.Scry>> OnIsBlockedUpdate;

			// Token: 0x140000BF RID: 191
			// (add) Token: 0x060012DA RID: 4826 RVA: 0x000313E0 File Offset: 0x0002F5E0
			// (remove) Token: 0x060012DB RID: 4827 RVA: 0x00031414 File Offset: 0x0002F614
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Scry>> OnTheScryUpdate;

			// Token: 0x140000C0 RID: 192
			// (add) Token: 0x060012DC RID: 4828 RVA: 0x00031448 File Offset: 0x0002F648
			// (remove) Token: 0x060012DD RID: 4829 RVA: 0x0003147C File Offset: 0x0002F67C
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.Scry>> OnAmountUpdate;

			// Token: 0x140000C1 RID: 193
			// (add) Token: 0x060012DE RID: 4830 RVA: 0x000314B0 File Offset: 0x0002F6B0
			// (remove) Token: 0x060012DF RID: 4831 RVA: 0x000314E4 File Offset: 0x0002F6E4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Scry>> OnAfterScryUpdate;

			// Token: 0x060012E0 RID: 4832 RVA: 0x00031517 File Offset: 0x0002F717
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.Scry.OnPlayerIndexUpdate = null;
			}

			// Token: 0x060012E1 RID: 4833 RVA: 0x0003151F File Offset: 0x0002F71F
			public static void ClearBeforeScryUpdateHandlers()
			{
				Action.Scry.OnBeforeScryUpdate = null;
			}

			// Token: 0x060012E2 RID: 4834 RVA: 0x00031527 File Offset: 0x0002F727
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.Scry.OnIsBlockedUpdate = null;
			}

			// Token: 0x060012E3 RID: 4835 RVA: 0x0003152F File Offset: 0x0002F72F
			public static void ClearTheScryUpdateHandlers()
			{
				Action.Scry.OnTheScryUpdate = null;
			}

			// Token: 0x060012E4 RID: 4836 RVA: 0x00031537 File Offset: 0x0002F737
			public static void ClearAmountUpdateHandlers()
			{
				Action.Scry.OnAmountUpdate = null;
			}

			// Token: 0x060012E5 RID: 4837 RVA: 0x0003153F File Offset: 0x0002F73F
			public static void ClearAfterScryUpdateHandlers()
			{
				Action.Scry.OnAfterScryUpdate = null;
			}

			// Token: 0x060012E6 RID: 4838 RVA: 0x00031547 File Offset: 0x0002F747
			public static void ClearUpdateHandlers()
			{
				Action.Scry.OnPlayerIndexUpdate = null;
				Action.Scry.OnBeforeScryUpdate = null;
				Action.Scry.OnIsBlockedUpdate = null;
				Action.Scry.OnTheScryUpdate = null;
				Action.Scry.OnAmountUpdate = null;
				Action.Scry.OnAfterScryUpdate = null;
			}

			// Token: 0x060012E7 RID: 4839 RVA: 0x0003156D File Offset: 0x0002F76D
			internal static Action.Scry Deserialize(IReader reader, Path path = null)
			{
				Action.Scry scry = new Action.Scry(path);
				scry.Replace(reader, false);
				return scry;
			}

			// Token: 0x060012E8 RID: 4840 RVA: 0x00031580 File Offset: 0x0002F780
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x060012E9 RID: 4841 RVA: 0x000315E0 File Offset: 0x0002F7E0
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.BeforeScry;
				case 3U:
					return this.TheScry;
				case 4U:
					return this.Amount;
				case 5U:
					return this.AfterScry;
				}
				return null;
			}

			// Token: 0x060012EA RID: 4842 RVA: 0x00031620 File Offset: 0x0002F820
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.Scry.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeScry = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeScry, Action.Scry.OnBeforeScryUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.Scry.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.TheScry = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.TheScry, Action.Scry.OnTheScryUpdate, shouldNotify);
					return;
				case 4U:
					this.Amount = this.MaybeNotify<Option<uint>>(4U, Option<uint>.Deserialize(reader, this.Path.GetNested(4U)), this.Amount, Action.Scry.OnAmountUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterScry = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterScry, Action.Scry.OnAfterScryUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060012EB RID: 4843 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060012EC RID: 4844 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060012ED RID: 4845 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060012EE RID: 4846 RVA: 0x00031750 File Offset: 0x0002F950
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.Scry>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.Scry> e = new FieldUpdateEventArgs<TValue, Action.Scry>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000231 RID: 561
		public sealed class CurseCast : IAction, IState
		{
			// Token: 0x170005A7 RID: 1447
			// (get) Token: 0x060012EF RID: 4847 RVA: 0x00031779 File Offset: 0x0002F979
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005A8 RID: 1448
			// (get) Token: 0x060012F0 RID: 4848 RVA: 0x00031781 File Offset: 0x0002F981
			// (set) Token: 0x060012F1 RID: 4849 RVA: 0x00031789 File Offset: 0x0002F989
			public Option<uint> CardId { get; set; }

			// Token: 0x170005A9 RID: 1449
			// (get) Token: 0x060012F2 RID: 4850 RVA: 0x00031792 File Offset: 0x0002F992
			// (set) Token: 0x060012F3 RID: 4851 RVA: 0x0003179A File Offset: 0x0002F99A
			public Vector<Action> BeforeCurseCast { get; set; }

			// Token: 0x170005AA RID: 1450
			// (get) Token: 0x060012F4 RID: 4852 RVA: 0x000317A3 File Offset: 0x0002F9A3
			// (set) Token: 0x060012F5 RID: 4853 RVA: 0x000317AB File Offset: 0x0002F9AB
			public bool IsBlocked { get; set; }

			// Token: 0x170005AB RID: 1451
			// (get) Token: 0x060012F6 RID: 4854 RVA: 0x000317B4 File Offset: 0x0002F9B4
			// (set) Token: 0x060012F7 RID: 4855 RVA: 0x000317BC File Offset: 0x0002F9BC
			public Vector<Action> TheCurseCast { get; set; }

			// Token: 0x170005AC RID: 1452
			// (get) Token: 0x060012F8 RID: 4856 RVA: 0x000317C5 File Offset: 0x0002F9C5
			// (set) Token: 0x060012F9 RID: 4857 RVA: 0x000317CD File Offset: 0x0002F9CD
			public Vector<Action> AfterCurseCast { get; set; }

			// Token: 0x060012FA RID: 4858 RVA: 0x000317D6 File Offset: 0x0002F9D6
			public CurseCast() : this(null)
			{
			}

			// Token: 0x060012FB RID: 4859 RVA: 0x000317E0 File Offset: 0x0002F9E0
			internal CurseCast(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.CardId = new Option<uint>(this.Path.GetNested(0U));
				this.BeforeCurseCast = new Vector<Action>(this.Path.GetNested(1U), null);
				this.TheCurseCast = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterCurseCast = new Vector<Action>(this.Path.GetNested(4U), null);
			}

			// Token: 0x140000C2 RID: 194
			// (add) Token: 0x060012FC RID: 4860 RVA: 0x00031864 File Offset: 0x0002FA64
			// (remove) Token: 0x060012FD RID: 4861 RVA: 0x00031898 File Offset: 0x0002FA98
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.CurseCast>> OnCardIdUpdate;

			// Token: 0x140000C3 RID: 195
			// (add) Token: 0x060012FE RID: 4862 RVA: 0x000318CC File Offset: 0x0002FACC
			// (remove) Token: 0x060012FF RID: 4863 RVA: 0x00031900 File Offset: 0x0002FB00
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CurseCast>> OnBeforeCurseCastUpdate;

			// Token: 0x140000C4 RID: 196
			// (add) Token: 0x06001300 RID: 4864 RVA: 0x00031934 File Offset: 0x0002FB34
			// (remove) Token: 0x06001301 RID: 4865 RVA: 0x00031968 File Offset: 0x0002FB68
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.CurseCast>> OnIsBlockedUpdate;

			// Token: 0x140000C5 RID: 197
			// (add) Token: 0x06001302 RID: 4866 RVA: 0x0003199C File Offset: 0x0002FB9C
			// (remove) Token: 0x06001303 RID: 4867 RVA: 0x000319D0 File Offset: 0x0002FBD0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CurseCast>> OnTheCurseCastUpdate;

			// Token: 0x140000C6 RID: 198
			// (add) Token: 0x06001304 RID: 4868 RVA: 0x00031A04 File Offset: 0x0002FC04
			// (remove) Token: 0x06001305 RID: 4869 RVA: 0x00031A38 File Offset: 0x0002FC38
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CurseCast>> OnAfterCurseCastUpdate;

			// Token: 0x06001306 RID: 4870 RVA: 0x00031A6B File Offset: 0x0002FC6B
			public static void ClearCardIdUpdateHandlers()
			{
				Action.CurseCast.OnCardIdUpdate = null;
			}

			// Token: 0x06001307 RID: 4871 RVA: 0x00031A73 File Offset: 0x0002FC73
			public static void ClearBeforeCurseCastUpdateHandlers()
			{
				Action.CurseCast.OnBeforeCurseCastUpdate = null;
			}

			// Token: 0x06001308 RID: 4872 RVA: 0x00031A7B File Offset: 0x0002FC7B
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.CurseCast.OnIsBlockedUpdate = null;
			}

			// Token: 0x06001309 RID: 4873 RVA: 0x00031A83 File Offset: 0x0002FC83
			public static void ClearTheCurseCastUpdateHandlers()
			{
				Action.CurseCast.OnTheCurseCastUpdate = null;
			}

			// Token: 0x0600130A RID: 4874 RVA: 0x00031A8B File Offset: 0x0002FC8B
			public static void ClearAfterCurseCastUpdateHandlers()
			{
				Action.CurseCast.OnAfterCurseCastUpdate = null;
			}

			// Token: 0x0600130B RID: 4875 RVA: 0x00031A93 File Offset: 0x0002FC93
			public static void ClearUpdateHandlers()
			{
				Action.CurseCast.OnCardIdUpdate = null;
				Action.CurseCast.OnBeforeCurseCastUpdate = null;
				Action.CurseCast.OnIsBlockedUpdate = null;
				Action.CurseCast.OnTheCurseCastUpdate = null;
				Action.CurseCast.OnAfterCurseCastUpdate = null;
			}

			// Token: 0x0600130C RID: 4876 RVA: 0x00031AB3 File Offset: 0x0002FCB3
			internal static Action.CurseCast Deserialize(IReader reader, Path path = null)
			{
				Action.CurseCast curseCast = new Action.CurseCast(path);
				curseCast.Replace(reader, false);
				return curseCast;
			}

			// Token: 0x0600130D RID: 4877 RVA: 0x00031AC4 File Offset: 0x0002FCC4
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x0600130E RID: 4878 RVA: 0x00031B19 File Offset: 0x0002FD19
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.CardId;
				case 1U:
					return this.BeforeCurseCast;
				case 3U:
					return this.TheCurseCast;
				case 4U:
					return this.AfterCurseCast;
				}
				return null;
			}

			// Token: 0x0600130F RID: 4879 RVA: 0x00031B54 File Offset: 0x0002FD54
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.CardId = this.MaybeNotify<Option<uint>>(0U, Option<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.CardId, Action.CurseCast.OnCardIdUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeCurseCast = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeCurseCast, Action.CurseCast.OnBeforeCurseCastUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.CurseCast.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.TheCurseCast = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.TheCurseCast, Action.CurseCast.OnTheCurseCastUpdate, shouldNotify);
					return;
				case 4U:
					this.AfterCurseCast = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterCurseCast, Action.CurseCast.OnAfterCurseCastUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001310 RID: 4880 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001311 RID: 4881 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001312 RID: 4882 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001313 RID: 4883 RVA: 0x00031C5C File Offset: 0x0002FE5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CurseCast>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CurseCast> e = new FieldUpdateEventArgs<TValue, Action.CurseCast>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000232 RID: 562
		public sealed class StatusAddition : IAction, IState
		{
			// Token: 0x170005AD RID: 1453
			// (get) Token: 0x06001314 RID: 4884 RVA: 0x00031C85 File Offset: 0x0002FE85
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005AE RID: 1454
			// (get) Token: 0x06001315 RID: 4885 RVA: 0x00031C8D File Offset: 0x0002FE8D
			// (set) Token: 0x06001316 RID: 4886 RVA: 0x00031C95 File Offset: 0x0002FE95
			public Vector<Action> BeforeStatusAddition { get; set; }

			// Token: 0x170005AF RID: 1455
			// (get) Token: 0x06001317 RID: 4887 RVA: 0x00031C9E File Offset: 0x0002FE9E
			// (set) Token: 0x06001318 RID: 4888 RVA: 0x00031CA6 File Offset: 0x0002FEA6
			public bool IsBlocked { get; set; }

			// Token: 0x170005B0 RID: 1456
			// (get) Token: 0x06001319 RID: 4889 RVA: 0x00031CAF File Offset: 0x0002FEAF
			// (set) Token: 0x0600131A RID: 4890 RVA: 0x00031CB7 File Offset: 0x0002FEB7
			public Vector<Action> TheStatusAddition { get; set; }

			// Token: 0x170005B1 RID: 1457
			// (get) Token: 0x0600131B RID: 4891 RVA: 0x00031CC0 File Offset: 0x0002FEC0
			// (set) Token: 0x0600131C RID: 4892 RVA: 0x00031CC8 File Offset: 0x0002FEC8
			public Option<uint> StatusId { get; set; }

			// Token: 0x170005B2 RID: 1458
			// (get) Token: 0x0600131D RID: 4893 RVA: 0x00031CD1 File Offset: 0x0002FED1
			// (set) Token: 0x0600131E RID: 4894 RVA: 0x00031CD9 File Offset: 0x0002FED9
			public Vector<Action> AfterStatusAddition { get; set; }

			// Token: 0x0600131F RID: 4895 RVA: 0x00031CE2 File Offset: 0x0002FEE2
			public StatusAddition() : this(null)
			{
			}

			// Token: 0x06001320 RID: 4896 RVA: 0x00031CEC File Offset: 0x0002FEEC
			internal StatusAddition(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeStatusAddition = new Vector<Action>(this.Path.GetNested(0U), null);
				this.TheStatusAddition = new Vector<Action>(this.Path.GetNested(2U), null);
				this.StatusId = new Option<uint>(this.Path.GetNested(3U));
				this.AfterStatusAddition = new Vector<Action>(this.Path.GetNested(4U), null);
			}

			// Token: 0x140000C7 RID: 199
			// (add) Token: 0x06001321 RID: 4897 RVA: 0x00031D70 File Offset: 0x0002FF70
			// (remove) Token: 0x06001322 RID: 4898 RVA: 0x00031DA4 File Offset: 0x0002FFA4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusAddition>> OnBeforeStatusAdditionUpdate;

			// Token: 0x140000C8 RID: 200
			// (add) Token: 0x06001323 RID: 4899 RVA: 0x00031DD8 File Offset: 0x0002FFD8
			// (remove) Token: 0x06001324 RID: 4900 RVA: 0x00031E0C File Offset: 0x0003000C
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.StatusAddition>> OnIsBlockedUpdate;

			// Token: 0x140000C9 RID: 201
			// (add) Token: 0x06001325 RID: 4901 RVA: 0x00031E40 File Offset: 0x00030040
			// (remove) Token: 0x06001326 RID: 4902 RVA: 0x00031E74 File Offset: 0x00030074
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusAddition>> OnTheStatusAdditionUpdate;

			// Token: 0x140000CA RID: 202
			// (add) Token: 0x06001327 RID: 4903 RVA: 0x00031EA8 File Offset: 0x000300A8
			// (remove) Token: 0x06001328 RID: 4904 RVA: 0x00031EDC File Offset: 0x000300DC
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.StatusAddition>> OnStatusIdUpdate;

			// Token: 0x140000CB RID: 203
			// (add) Token: 0x06001329 RID: 4905 RVA: 0x00031F10 File Offset: 0x00030110
			// (remove) Token: 0x0600132A RID: 4906 RVA: 0x00031F44 File Offset: 0x00030144
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusAddition>> OnAfterStatusAdditionUpdate;

			// Token: 0x0600132B RID: 4907 RVA: 0x00031F77 File Offset: 0x00030177
			public static void ClearBeforeStatusAdditionUpdateHandlers()
			{
				Action.StatusAddition.OnBeforeStatusAdditionUpdate = null;
			}

			// Token: 0x0600132C RID: 4908 RVA: 0x00031F7F File Offset: 0x0003017F
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.StatusAddition.OnIsBlockedUpdate = null;
			}

			// Token: 0x0600132D RID: 4909 RVA: 0x00031F87 File Offset: 0x00030187
			public static void ClearTheStatusAdditionUpdateHandlers()
			{
				Action.StatusAddition.OnTheStatusAdditionUpdate = null;
			}

			// Token: 0x0600132E RID: 4910 RVA: 0x00031F8F File Offset: 0x0003018F
			public static void ClearStatusIdUpdateHandlers()
			{
				Action.StatusAddition.OnStatusIdUpdate = null;
			}

			// Token: 0x0600132F RID: 4911 RVA: 0x00031F97 File Offset: 0x00030197
			public static void ClearAfterStatusAdditionUpdateHandlers()
			{
				Action.StatusAddition.OnAfterStatusAdditionUpdate = null;
			}

			// Token: 0x06001330 RID: 4912 RVA: 0x00031F9F File Offset: 0x0003019F
			public static void ClearUpdateHandlers()
			{
				Action.StatusAddition.OnBeforeStatusAdditionUpdate = null;
				Action.StatusAddition.OnIsBlockedUpdate = null;
				Action.StatusAddition.OnTheStatusAdditionUpdate = null;
				Action.StatusAddition.OnStatusIdUpdate = null;
				Action.StatusAddition.OnAfterStatusAdditionUpdate = null;
			}

			// Token: 0x06001331 RID: 4913 RVA: 0x00031FBF File Offset: 0x000301BF
			internal static Action.StatusAddition Deserialize(IReader reader, Path path = null)
			{
				Action.StatusAddition statusAddition = new Action.StatusAddition(path);
				statusAddition.Replace(reader, false);
				return statusAddition;
			}

			// Token: 0x06001332 RID: 4914 RVA: 0x00031FD0 File Offset: 0x000301D0
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001333 RID: 4915 RVA: 0x00032025 File Offset: 0x00030225
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.BeforeStatusAddition;
				case 2U:
					return this.TheStatusAddition;
				case 3U:
					return this.StatusId;
				case 4U:
					return this.AfterStatusAddition;
				}
				return null;
			}

			// Token: 0x06001334 RID: 4916 RVA: 0x00032060 File Offset: 0x00030260
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.BeforeStatusAddition = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.BeforeStatusAddition, Action.StatusAddition.OnBeforeStatusAdditionUpdate, shouldNotify);
					return;
				case 1U:
					this.IsBlocked = this.MaybeNotify<bool>(1U, reader.ReadBoolean(), this.IsBlocked, Action.StatusAddition.OnIsBlockedUpdate, shouldNotify);
					return;
				case 2U:
					this.TheStatusAddition = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.TheStatusAddition, Action.StatusAddition.OnTheStatusAdditionUpdate, shouldNotify);
					return;
				case 3U:
					this.StatusId = this.MaybeNotify<Option<uint>>(3U, Option<uint>.Deserialize(reader, this.Path.GetNested(3U)), this.StatusId, Action.StatusAddition.OnStatusIdUpdate, shouldNotify);
					return;
				case 4U:
					this.AfterStatusAddition = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterStatusAddition, Action.StatusAddition.OnAfterStatusAdditionUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001335 RID: 4917 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001336 RID: 4918 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001337 RID: 4919 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001338 RID: 4920 RVA: 0x00032168 File Offset: 0x00030368
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.StatusAddition>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.StatusAddition> e = new FieldUpdateEventArgs<TValue, Action.StatusAddition>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000233 RID: 563
		public sealed class BloodMoonCurse : IAction, IState
		{
			// Token: 0x170005B3 RID: 1459
			// (get) Token: 0x06001339 RID: 4921 RVA: 0x00032191 File Offset: 0x00030391
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005B4 RID: 1460
			// (get) Token: 0x0600133A RID: 4922 RVA: 0x00032199 File Offset: 0x00030399
			// (set) Token: 0x0600133B RID: 4923 RVA: 0x000321A1 File Offset: 0x000303A1
			public Vector<Action> Curse { get; set; }

			// Token: 0x0600133C RID: 4924 RVA: 0x000321AA File Offset: 0x000303AA
			public BloodMoonCurse() : this(null)
			{
			}

			// Token: 0x0600133D RID: 4925 RVA: 0x000321B3 File Offset: 0x000303B3
			internal BloodMoonCurse(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Curse = new Vector<Action>(this.Path.GetNested(0U), null);
			}

			// Token: 0x140000CC RID: 204
			// (add) Token: 0x0600133E RID: 4926 RVA: 0x000321E4 File Offset: 0x000303E4
			// (remove) Token: 0x0600133F RID: 4927 RVA: 0x00032218 File Offset: 0x00030418
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.BloodMoonCurse>> OnCurseUpdate;

			// Token: 0x06001340 RID: 4928 RVA: 0x0003224B File Offset: 0x0003044B
			public static void ClearCurseUpdateHandlers()
			{
				Action.BloodMoonCurse.OnCurseUpdate = null;
			}

			// Token: 0x06001341 RID: 4929 RVA: 0x0003224B File Offset: 0x0003044B
			public static void ClearUpdateHandlers()
			{
				Action.BloodMoonCurse.OnCurseUpdate = null;
			}

			// Token: 0x06001342 RID: 4930 RVA: 0x00032253 File Offset: 0x00030453
			internal static Action.BloodMoonCurse Deserialize(IReader reader, Path path = null)
			{
				Action.BloodMoonCurse bloodMoonCurse = new Action.BloodMoonCurse(path);
				bloodMoonCurse.Replace(reader, false);
				return bloodMoonCurse;
			}

			// Token: 0x06001343 RID: 4931 RVA: 0x00032264 File Offset: 0x00030464
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06001344 RID: 4932 RVA: 0x00032284 File Offset: 0x00030484
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Curse;
				}
				return null;
			}

			// Token: 0x06001345 RID: 4933 RVA: 0x00032291 File Offset: 0x00030491
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Curse = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.Curse, Action.BloodMoonCurse.OnCurseUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001346 RID: 4934 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001347 RID: 4935 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001348 RID: 4936 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001349 RID: 4937 RVA: 0x000322CC File Offset: 0x000304CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.BloodMoonCurse>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.BloodMoonCurse> e = new FieldUpdateEventArgs<TValue, Action.BloodMoonCurse>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000234 RID: 564
		public sealed class ApplyPoison : IAction, IState
		{
			// Token: 0x170005B5 RID: 1461
			// (get) Token: 0x0600134A RID: 4938 RVA: 0x000322F5 File Offset: 0x000304F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005B6 RID: 1462
			// (get) Token: 0x0600134B RID: 4939 RVA: 0x000322FD File Offset: 0x000304FD
			// (set) Token: 0x0600134C RID: 4940 RVA: 0x00032305 File Offset: 0x00030505
			public uint FighterIndex { get; set; }

			// Token: 0x170005B7 RID: 1463
			// (get) Token: 0x0600134D RID: 4941 RVA: 0x0003230E File Offset: 0x0003050E
			// (set) Token: 0x0600134E RID: 4942 RVA: 0x00032316 File Offset: 0x00030516
			public uint Stacks { get; set; }

			// Token: 0x170005B8 RID: 1464
			// (get) Token: 0x0600134F RID: 4943 RVA: 0x0003231F File Offset: 0x0003051F
			// (set) Token: 0x06001350 RID: 4944 RVA: 0x00032327 File Offset: 0x00030527
			public Vector<Action> Apply { get; set; }

			// Token: 0x06001351 RID: 4945 RVA: 0x00032330 File Offset: 0x00030530
			public ApplyPoison() : this(null)
			{
			}

			// Token: 0x06001352 RID: 4946 RVA: 0x00032339 File Offset: 0x00030539
			internal ApplyPoison(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Apply = new Vector<Action>(this.Path.GetNested(2U), null);
			}

			// Token: 0x140000CD RID: 205
			// (add) Token: 0x06001353 RID: 4947 RVA: 0x0003236C File Offset: 0x0003056C
			// (remove) Token: 0x06001354 RID: 4948 RVA: 0x000323A0 File Offset: 0x000305A0
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.ApplyPoison>> OnFighterIndexUpdate;

			// Token: 0x140000CE RID: 206
			// (add) Token: 0x06001355 RID: 4949 RVA: 0x000323D4 File Offset: 0x000305D4
			// (remove) Token: 0x06001356 RID: 4950 RVA: 0x00032408 File Offset: 0x00030608
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.ApplyPoison>> OnStacksUpdate;

			// Token: 0x140000CF RID: 207
			// (add) Token: 0x06001357 RID: 4951 RVA: 0x0003243C File Offset: 0x0003063C
			// (remove) Token: 0x06001358 RID: 4952 RVA: 0x00032470 File Offset: 0x00030670
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ApplyPoison>> OnApplyUpdate;

			// Token: 0x06001359 RID: 4953 RVA: 0x000324A3 File Offset: 0x000306A3
			public static void ClearFighterIndexUpdateHandlers()
			{
				Action.ApplyPoison.OnFighterIndexUpdate = null;
			}

			// Token: 0x0600135A RID: 4954 RVA: 0x000324AB File Offset: 0x000306AB
			public static void ClearStacksUpdateHandlers()
			{
				Action.ApplyPoison.OnStacksUpdate = null;
			}

			// Token: 0x0600135B RID: 4955 RVA: 0x000324B3 File Offset: 0x000306B3
			public static void ClearApplyUpdateHandlers()
			{
				Action.ApplyPoison.OnApplyUpdate = null;
			}

			// Token: 0x0600135C RID: 4956 RVA: 0x000324BB File Offset: 0x000306BB
			public static void ClearUpdateHandlers()
			{
				Action.ApplyPoison.OnFighterIndexUpdate = null;
				Action.ApplyPoison.OnStacksUpdate = null;
				Action.ApplyPoison.OnApplyUpdate = null;
			}

			// Token: 0x0600135D RID: 4957 RVA: 0x000324CF File Offset: 0x000306CF
			internal static Action.ApplyPoison Deserialize(IReader reader, Path path = null)
			{
				Action.ApplyPoison applyPoison = new Action.ApplyPoison(path);
				applyPoison.Replace(reader, false);
				return applyPoison;
			}

			// Token: 0x0600135E RID: 4958 RVA: 0x000324E0 File Offset: 0x000306E0
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x0600135F RID: 4959 RVA: 0x0003251F File Offset: 0x0003071F
			public IState GetNested(uint tag)
			{
				if (tag == 2U)
				{
					return this.Apply;
				}
				return null;
			}

			// Token: 0x06001360 RID: 4960 RVA: 0x00032530 File Offset: 0x00030730
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.FighterIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.FighterIndex, Action.ApplyPoison.OnFighterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.Stacks = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.Stacks, Action.ApplyPoison.OnStacksUpdate, shouldNotify);
					return;
				case 2U:
					this.Apply = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.Apply, Action.ApplyPoison.OnApplyUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001361 RID: 4961 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001362 RID: 4962 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001363 RID: 4963 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001364 RID: 4964 RVA: 0x000325C8 File Offset: 0x000307C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.ApplyPoison>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.ApplyPoison> e = new FieldUpdateEventArgs<TValue, Action.ApplyPoison>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000235 RID: 565
		public sealed class ApplyRage : IAction, IState
		{
			// Token: 0x170005B9 RID: 1465
			// (get) Token: 0x06001365 RID: 4965 RVA: 0x000325F1 File Offset: 0x000307F1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005BA RID: 1466
			// (get) Token: 0x06001366 RID: 4966 RVA: 0x000325F9 File Offset: 0x000307F9
			// (set) Token: 0x06001367 RID: 4967 RVA: 0x00032601 File Offset: 0x00030801
			public uint FighterIndex { get; set; }

			// Token: 0x170005BB RID: 1467
			// (get) Token: 0x06001368 RID: 4968 RVA: 0x0003260A File Offset: 0x0003080A
			// (set) Token: 0x06001369 RID: 4969 RVA: 0x00032612 File Offset: 0x00030812
			public uint Stacks { get; set; }

			// Token: 0x170005BC RID: 1468
			// (get) Token: 0x0600136A RID: 4970 RVA: 0x0003261B File Offset: 0x0003081B
			// (set) Token: 0x0600136B RID: 4971 RVA: 0x00032623 File Offset: 0x00030823
			public Vector<Action> BeforeApplyRage { get; set; }

			// Token: 0x170005BD RID: 1469
			// (get) Token: 0x0600136C RID: 4972 RVA: 0x0003262C File Offset: 0x0003082C
			// (set) Token: 0x0600136D RID: 4973 RVA: 0x00032634 File Offset: 0x00030834
			public bool IsBlocked { get; set; }

			// Token: 0x170005BE RID: 1470
			// (get) Token: 0x0600136E RID: 4974 RVA: 0x0003263D File Offset: 0x0003083D
			// (set) Token: 0x0600136F RID: 4975 RVA: 0x00032645 File Offset: 0x00030845
			public Vector<Action> Apply { get; set; }

			// Token: 0x170005BF RID: 1471
			// (get) Token: 0x06001370 RID: 4976 RVA: 0x0003264E File Offset: 0x0003084E
			// (set) Token: 0x06001371 RID: 4977 RVA: 0x00032656 File Offset: 0x00030856
			public Vector<Action> AfterApplyRage { get; set; }

			// Token: 0x06001372 RID: 4978 RVA: 0x0003265F File Offset: 0x0003085F
			public ApplyRage() : this(null)
			{
			}

			// Token: 0x06001373 RID: 4979 RVA: 0x00032668 File Offset: 0x00030868
			internal ApplyRage(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeApplyRage = new Vector<Action>(this.Path.GetNested(3U), null);
				this.Apply = new Vector<Action>(this.Path.GetNested(2U), null);
				this.AfterApplyRage = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x140000D0 RID: 208
			// (add) Token: 0x06001374 RID: 4980 RVA: 0x000326D4 File Offset: 0x000308D4
			// (remove) Token: 0x06001375 RID: 4981 RVA: 0x00032708 File Offset: 0x00030908
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.ApplyRage>> OnFighterIndexUpdate;

			// Token: 0x140000D1 RID: 209
			// (add) Token: 0x06001376 RID: 4982 RVA: 0x0003273C File Offset: 0x0003093C
			// (remove) Token: 0x06001377 RID: 4983 RVA: 0x00032770 File Offset: 0x00030970
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.ApplyRage>> OnStacksUpdate;

			// Token: 0x140000D2 RID: 210
			// (add) Token: 0x06001378 RID: 4984 RVA: 0x000327A4 File Offset: 0x000309A4
			// (remove) Token: 0x06001379 RID: 4985 RVA: 0x000327D8 File Offset: 0x000309D8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ApplyRage>> OnBeforeApplyRageUpdate;

			// Token: 0x140000D3 RID: 211
			// (add) Token: 0x0600137A RID: 4986 RVA: 0x0003280C File Offset: 0x00030A0C
			// (remove) Token: 0x0600137B RID: 4987 RVA: 0x00032840 File Offset: 0x00030A40
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.ApplyRage>> OnIsBlockedUpdate;

			// Token: 0x140000D4 RID: 212
			// (add) Token: 0x0600137C RID: 4988 RVA: 0x00032874 File Offset: 0x00030A74
			// (remove) Token: 0x0600137D RID: 4989 RVA: 0x000328A8 File Offset: 0x00030AA8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ApplyRage>> OnApplyUpdate;

			// Token: 0x140000D5 RID: 213
			// (add) Token: 0x0600137E RID: 4990 RVA: 0x000328DC File Offset: 0x00030ADC
			// (remove) Token: 0x0600137F RID: 4991 RVA: 0x00032910 File Offset: 0x00030B10
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ApplyRage>> OnAfterApplyRageUpdate;

			// Token: 0x06001380 RID: 4992 RVA: 0x00032943 File Offset: 0x00030B43
			public static void ClearFighterIndexUpdateHandlers()
			{
				Action.ApplyRage.OnFighterIndexUpdate = null;
			}

			// Token: 0x06001381 RID: 4993 RVA: 0x0003294B File Offset: 0x00030B4B
			public static void ClearStacksUpdateHandlers()
			{
				Action.ApplyRage.OnStacksUpdate = null;
			}

			// Token: 0x06001382 RID: 4994 RVA: 0x00032953 File Offset: 0x00030B53
			public static void ClearBeforeApplyRageUpdateHandlers()
			{
				Action.ApplyRage.OnBeforeApplyRageUpdate = null;
			}

			// Token: 0x06001383 RID: 4995 RVA: 0x0003295B File Offset: 0x00030B5B
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.ApplyRage.OnIsBlockedUpdate = null;
			}

			// Token: 0x06001384 RID: 4996 RVA: 0x00032963 File Offset: 0x00030B63
			public static void ClearApplyUpdateHandlers()
			{
				Action.ApplyRage.OnApplyUpdate = null;
			}

			// Token: 0x06001385 RID: 4997 RVA: 0x0003296B File Offset: 0x00030B6B
			public static void ClearAfterApplyRageUpdateHandlers()
			{
				Action.ApplyRage.OnAfterApplyRageUpdate = null;
			}

			// Token: 0x06001386 RID: 4998 RVA: 0x00032973 File Offset: 0x00030B73
			public static void ClearUpdateHandlers()
			{
				Action.ApplyRage.OnFighterIndexUpdate = null;
				Action.ApplyRage.OnStacksUpdate = null;
				Action.ApplyRage.OnBeforeApplyRageUpdate = null;
				Action.ApplyRage.OnIsBlockedUpdate = null;
				Action.ApplyRage.OnApplyUpdate = null;
				Action.ApplyRage.OnAfterApplyRageUpdate = null;
			}

			// Token: 0x06001387 RID: 4999 RVA: 0x00032999 File Offset: 0x00030B99
			internal static Action.ApplyRage Deserialize(IReader reader, Path path = null)
			{
				Action.ApplyRage applyRage = new Action.ApplyRage(path);
				applyRage.Replace(reader, false);
				return applyRage;
			}

			// Token: 0x06001388 RID: 5000 RVA: 0x000329AC File Offset: 0x00030BAC
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001389 RID: 5001 RVA: 0x00032A0C File Offset: 0x00030C0C
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 2U:
					return this.Apply;
				case 3U:
					return this.BeforeApplyRage;
				case 5U:
					return this.AfterApplyRage;
				}
				return null;
			}

			// Token: 0x0600138A RID: 5002 RVA: 0x00032A40 File Offset: 0x00030C40
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.FighterIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.FighterIndex, Action.ApplyRage.OnFighterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.Stacks = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.Stacks, Action.ApplyRage.OnStacksUpdate, shouldNotify);
					return;
				case 2U:
					this.Apply = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.Apply, Action.ApplyRage.OnApplyUpdate, shouldNotify);
					return;
				case 3U:
					this.BeforeApplyRage = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.BeforeApplyRage, Action.ApplyRage.OnBeforeApplyRageUpdate, shouldNotify);
					return;
				case 4U:
					this.IsBlocked = this.MaybeNotify<bool>(4U, reader.ReadBoolean(), this.IsBlocked, Action.ApplyRage.OnIsBlockedUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterApplyRage = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterApplyRage, Action.ApplyRage.OnAfterApplyRageUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x0600138B RID: 5003 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600138C RID: 5004 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600138D RID: 5005 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600138E RID: 5006 RVA: 0x00032B64 File Offset: 0x00030D64
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.ApplyRage>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.ApplyRage> e = new FieldUpdateEventArgs<TValue, Action.ApplyRage>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000236 RID: 566
		public sealed class ChimeraAction : IAction, IState
		{
			// Token: 0x170005C0 RID: 1472
			// (get) Token: 0x0600138F RID: 5007 RVA: 0x00032B8D File Offset: 0x00030D8D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005C1 RID: 1473
			// (get) Token: 0x06001390 RID: 5008 RVA: 0x00032B95 File Offset: 0x00030D95
			// (set) Token: 0x06001391 RID: 5009 RVA: 0x00032B9D File Offset: 0x00030D9D
			public uint FighterIndex { get; set; }

			// Token: 0x170005C2 RID: 1474
			// (get) Token: 0x06001392 RID: 5010 RVA: 0x00032BA6 File Offset: 0x00030DA6
			// (set) Token: 0x06001393 RID: 5011 RVA: 0x00032BAE File Offset: 0x00030DAE
			public Vector<Action> BeforeChimeraAction { get; set; }

			// Token: 0x170005C3 RID: 1475
			// (get) Token: 0x06001394 RID: 5012 RVA: 0x00032BB7 File Offset: 0x00030DB7
			// (set) Token: 0x06001395 RID: 5013 RVA: 0x00032BBF File Offset: 0x00030DBF
			public Vector<Action> TheChimeraAction { get; set; }

			// Token: 0x170005C4 RID: 1476
			// (get) Token: 0x06001396 RID: 5014 RVA: 0x00032BC8 File Offset: 0x00030DC8
			// (set) Token: 0x06001397 RID: 5015 RVA: 0x00032BD0 File Offset: 0x00030DD0
			public Vector<Action> AfterChimeraAction { get; set; }

			// Token: 0x06001398 RID: 5016 RVA: 0x00032BD9 File Offset: 0x00030DD9
			public ChimeraAction() : this(null)
			{
			}

			// Token: 0x06001399 RID: 5017 RVA: 0x00032BE4 File Offset: 0x00030DE4
			internal ChimeraAction(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeChimeraAction = new Vector<Action>(this.Path.GetNested(2U), null);
				this.TheChimeraAction = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterChimeraAction = new Vector<Action>(this.Path.GetNested(4U), null);
			}

			// Token: 0x140000D6 RID: 214
			// (add) Token: 0x0600139A RID: 5018 RVA: 0x00032C50 File Offset: 0x00030E50
			// (remove) Token: 0x0600139B RID: 5019 RVA: 0x00032C84 File Offset: 0x00030E84
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.ChimeraAction>> OnFighterIndexUpdate;

			// Token: 0x140000D7 RID: 215
			// (add) Token: 0x0600139C RID: 5020 RVA: 0x00032CB8 File Offset: 0x00030EB8
			// (remove) Token: 0x0600139D RID: 5021 RVA: 0x00032CEC File Offset: 0x00030EEC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ChimeraAction>> OnBeforeChimeraActionUpdate;

			// Token: 0x140000D8 RID: 216
			// (add) Token: 0x0600139E RID: 5022 RVA: 0x00032D20 File Offset: 0x00030F20
			// (remove) Token: 0x0600139F RID: 5023 RVA: 0x00032D54 File Offset: 0x00030F54
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ChimeraAction>> OnTheChimeraActionUpdate;

			// Token: 0x140000D9 RID: 217
			// (add) Token: 0x060013A0 RID: 5024 RVA: 0x00032D88 File Offset: 0x00030F88
			// (remove) Token: 0x060013A1 RID: 5025 RVA: 0x00032DBC File Offset: 0x00030FBC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ChimeraAction>> OnAfterChimeraActionUpdate;

			// Token: 0x060013A2 RID: 5026 RVA: 0x00032DEF File Offset: 0x00030FEF
			public static void ClearFighterIndexUpdateHandlers()
			{
				Action.ChimeraAction.OnFighterIndexUpdate = null;
			}

			// Token: 0x060013A3 RID: 5027 RVA: 0x00032DF7 File Offset: 0x00030FF7
			public static void ClearBeforeChimeraActionUpdateHandlers()
			{
				Action.ChimeraAction.OnBeforeChimeraActionUpdate = null;
			}

			// Token: 0x060013A4 RID: 5028 RVA: 0x00032DFF File Offset: 0x00030FFF
			public static void ClearTheChimeraActionUpdateHandlers()
			{
				Action.ChimeraAction.OnTheChimeraActionUpdate = null;
			}

			// Token: 0x060013A5 RID: 5029 RVA: 0x00032E07 File Offset: 0x00031007
			public static void ClearAfterChimeraActionUpdateHandlers()
			{
				Action.ChimeraAction.OnAfterChimeraActionUpdate = null;
			}

			// Token: 0x060013A6 RID: 5030 RVA: 0x00032E0F File Offset: 0x0003100F
			public static void ClearUpdateHandlers()
			{
				Action.ChimeraAction.OnFighterIndexUpdate = null;
				Action.ChimeraAction.OnBeforeChimeraActionUpdate = null;
				Action.ChimeraAction.OnTheChimeraActionUpdate = null;
				Action.ChimeraAction.OnAfterChimeraActionUpdate = null;
			}

			// Token: 0x060013A7 RID: 5031 RVA: 0x00032E29 File Offset: 0x00031029
			internal static Action.ChimeraAction Deserialize(IReader reader, Path path = null)
			{
				Action.ChimeraAction chimeraAction = new Action.ChimeraAction(path);
				chimeraAction.Replace(reader, false);
				return chimeraAction;
			}

			// Token: 0x060013A8 RID: 5032 RVA: 0x00032E3C File Offset: 0x0003103C
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060013A9 RID: 5033 RVA: 0x00032E8A File Offset: 0x0003108A
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 2U:
					return this.BeforeChimeraAction;
				case 3U:
					return this.TheChimeraAction;
				case 4U:
					return this.AfterChimeraAction;
				default:
					return null;
				}
			}

			// Token: 0x060013AA RID: 5034 RVA: 0x00032EB8 File Offset: 0x000310B8
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.FighterIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.FighterIndex, Action.ChimeraAction.OnFighterIndexUpdate, shouldNotify);
					return;
				case 2U:
					this.BeforeChimeraAction = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.BeforeChimeraAction, Action.ChimeraAction.OnBeforeChimeraActionUpdate, shouldNotify);
					return;
				case 3U:
					this.TheChimeraAction = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.TheChimeraAction, Action.ChimeraAction.OnTheChimeraActionUpdate, shouldNotify);
					return;
				case 4U:
					this.AfterChimeraAction = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterChimeraAction, Action.ChimeraAction.OnAfterChimeraActionUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060013AB RID: 5035 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013AC RID: 5036 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013AD RID: 5037 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013AE RID: 5038 RVA: 0x00032F94 File Offset: 0x00031194
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.ChimeraAction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.ChimeraAction> e = new FieldUpdateEventArgs<TValue, Action.ChimeraAction>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000237 RID: 567
		public sealed class Endgame : IAction, IState
		{
			// Token: 0x170005C5 RID: 1477
			// (get) Token: 0x060013AF RID: 5039 RVA: 0x00032FBD File Offset: 0x000311BD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005C6 RID: 1478
			// (get) Token: 0x060013B0 RID: 5040 RVA: 0x00032FC5 File Offset: 0x000311C5
			// (set) Token: 0x060013B1 RID: 5041 RVA: 0x00032FCD File Offset: 0x000311CD
			public uint Winner { get; set; }

			// Token: 0x170005C7 RID: 1479
			// (get) Token: 0x060013B2 RID: 5042 RVA: 0x00032FD6 File Offset: 0x000311D6
			// (set) Token: 0x060013B3 RID: 5043 RVA: 0x00032FDE File Offset: 0x000311DE
			public Vector<Action> TheEndgame { get; set; }

			// Token: 0x060013B4 RID: 5044 RVA: 0x00032FE7 File Offset: 0x000311E7
			public Endgame() : this(null)
			{
			}

			// Token: 0x060013B5 RID: 5045 RVA: 0x00032FF0 File Offset: 0x000311F0
			internal Endgame(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.TheEndgame = new Vector<Action>(this.Path.GetNested(1U), null);
			}

			// Token: 0x140000DA RID: 218
			// (add) Token: 0x060013B6 RID: 5046 RVA: 0x00033020 File Offset: 0x00031220
			// (remove) Token: 0x060013B7 RID: 5047 RVA: 0x00033054 File Offset: 0x00031254
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Endgame>> OnWinnerUpdate;

			// Token: 0x140000DB RID: 219
			// (add) Token: 0x060013B8 RID: 5048 RVA: 0x00033088 File Offset: 0x00031288
			// (remove) Token: 0x060013B9 RID: 5049 RVA: 0x000330BC File Offset: 0x000312BC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Endgame>> OnTheEndgameUpdate;

			// Token: 0x060013BA RID: 5050 RVA: 0x000330EF File Offset: 0x000312EF
			public static void ClearWinnerUpdateHandlers()
			{
				Action.Endgame.OnWinnerUpdate = null;
			}

			// Token: 0x060013BB RID: 5051 RVA: 0x000330F7 File Offset: 0x000312F7
			public static void ClearTheEndgameUpdateHandlers()
			{
				Action.Endgame.OnTheEndgameUpdate = null;
			}

			// Token: 0x060013BC RID: 5052 RVA: 0x000330FF File Offset: 0x000312FF
			public static void ClearUpdateHandlers()
			{
				Action.Endgame.OnWinnerUpdate = null;
				Action.Endgame.OnTheEndgameUpdate = null;
			}

			// Token: 0x060013BD RID: 5053 RVA: 0x0003310D File Offset: 0x0003130D
			internal static Action.Endgame Deserialize(IReader reader, Path path = null)
			{
				Action.Endgame endgame = new Action.Endgame(path);
				endgame.Replace(reader, false);
				return endgame;
			}

			// Token: 0x060013BE RID: 5054 RVA: 0x00033120 File Offset: 0x00031320
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				if (tag != 1U)
				{
					return null;
				}
				return new WireType?(WireType.Sized);
			}

			// Token: 0x060013BF RID: 5055 RVA: 0x0003314D File Offset: 0x0003134D
			public IState GetNested(uint tag)
			{
				if (tag == 1U)
				{
					return this.TheEndgame;
				}
				return null;
			}

			// Token: 0x060013C0 RID: 5056 RVA: 0x0003315C File Offset: 0x0003135C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Winner = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.Winner, Action.Endgame.OnWinnerUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.TheEndgame = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.TheEndgame, Action.Endgame.OnTheEndgameUpdate, shouldNotify);
			}

			// Token: 0x060013C1 RID: 5057 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013C2 RID: 5058 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013C3 RID: 5059 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013C4 RID: 5060 RVA: 0x000331C8 File Offset: 0x000313C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.Endgame>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.Endgame> e = new FieldUpdateEventArgs<TValue, Action.Endgame>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000238 RID: 568
		public sealed class EndTurn : IAction, IState
		{
			// Token: 0x170005C8 RID: 1480
			// (get) Token: 0x060013C5 RID: 5061 RVA: 0x000331F1 File Offset: 0x000313F1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005C9 RID: 1481
			// (get) Token: 0x060013C6 RID: 5062 RVA: 0x000331F9 File Offset: 0x000313F9
			// (set) Token: 0x060013C7 RID: 5063 RVA: 0x00033201 File Offset: 0x00031401
			public uint NextTurnPlayerIndex { get; set; }

			// Token: 0x170005CA RID: 1482
			// (get) Token: 0x060013C8 RID: 5064 RVA: 0x0003320A File Offset: 0x0003140A
			// (set) Token: 0x060013C9 RID: 5065 RVA: 0x00033212 File Offset: 0x00031412
			public Vector<Action> BeforeEndTurn { get; set; }

			// Token: 0x170005CB RID: 1483
			// (get) Token: 0x060013CA RID: 5066 RVA: 0x0003321B File Offset: 0x0003141B
			// (set) Token: 0x060013CB RID: 5067 RVA: 0x00033223 File Offset: 0x00031423
			public Vector<Action> TheEndTurn { get; set; }

			// Token: 0x170005CC RID: 1484
			// (get) Token: 0x060013CC RID: 5068 RVA: 0x0003322C File Offset: 0x0003142C
			// (set) Token: 0x060013CD RID: 5069 RVA: 0x00033234 File Offset: 0x00031434
			public Vector<Action> AfterEndTurn { get; set; }

			// Token: 0x170005CD RID: 1485
			// (get) Token: 0x060013CE RID: 5070 RVA: 0x0003323D File Offset: 0x0003143D
			// (set) Token: 0x060013CF RID: 5071 RVA: 0x00033245 File Offset: 0x00031445
			public Vector<Action> FinalEndTurn { get; set; }

			// Token: 0x060013D0 RID: 5072 RVA: 0x0003324E File Offset: 0x0003144E
			public EndTurn() : this(null)
			{
			}

			// Token: 0x060013D1 RID: 5073 RVA: 0x00033258 File Offset: 0x00031458
			internal EndTurn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeEndTurn = new Vector<Action>(this.Path.GetNested(1U), null);
				this.TheEndTurn = new Vector<Action>(this.Path.GetNested(2U), null);
				this.AfterEndTurn = new Vector<Action>(this.Path.GetNested(3U), null);
				this.FinalEndTurn = new Vector<Action>(this.Path.GetNested(4U), null);
			}

			// Token: 0x140000DC RID: 220
			// (add) Token: 0x060013D2 RID: 5074 RVA: 0x000332DC File Offset: 0x000314DC
			// (remove) Token: 0x060013D3 RID: 5075 RVA: 0x00033310 File Offset: 0x00031510
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.EndTurn>> OnNextTurnPlayerIndexUpdate;

			// Token: 0x140000DD RID: 221
			// (add) Token: 0x060013D4 RID: 5076 RVA: 0x00033344 File Offset: 0x00031544
			// (remove) Token: 0x060013D5 RID: 5077 RVA: 0x00033378 File Offset: 0x00031578
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EndTurn>> OnBeforeEndTurnUpdate;

			// Token: 0x140000DE RID: 222
			// (add) Token: 0x060013D6 RID: 5078 RVA: 0x000333AC File Offset: 0x000315AC
			// (remove) Token: 0x060013D7 RID: 5079 RVA: 0x000333E0 File Offset: 0x000315E0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EndTurn>> OnTheEndTurnUpdate;

			// Token: 0x140000DF RID: 223
			// (add) Token: 0x060013D8 RID: 5080 RVA: 0x00033414 File Offset: 0x00031614
			// (remove) Token: 0x060013D9 RID: 5081 RVA: 0x00033448 File Offset: 0x00031648
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EndTurn>> OnAfterEndTurnUpdate;

			// Token: 0x140000E0 RID: 224
			// (add) Token: 0x060013DA RID: 5082 RVA: 0x0003347C File Offset: 0x0003167C
			// (remove) Token: 0x060013DB RID: 5083 RVA: 0x000334B0 File Offset: 0x000316B0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EndTurn>> OnFinalEndTurnUpdate;

			// Token: 0x060013DC RID: 5084 RVA: 0x000334E3 File Offset: 0x000316E3
			public static void ClearNextTurnPlayerIndexUpdateHandlers()
			{
				Action.EndTurn.OnNextTurnPlayerIndexUpdate = null;
			}

			// Token: 0x060013DD RID: 5085 RVA: 0x000334EB File Offset: 0x000316EB
			public static void ClearBeforeEndTurnUpdateHandlers()
			{
				Action.EndTurn.OnBeforeEndTurnUpdate = null;
			}

			// Token: 0x060013DE RID: 5086 RVA: 0x000334F3 File Offset: 0x000316F3
			public static void ClearTheEndTurnUpdateHandlers()
			{
				Action.EndTurn.OnTheEndTurnUpdate = null;
			}

			// Token: 0x060013DF RID: 5087 RVA: 0x000334FB File Offset: 0x000316FB
			public static void ClearAfterEndTurnUpdateHandlers()
			{
				Action.EndTurn.OnAfterEndTurnUpdate = null;
			}

			// Token: 0x060013E0 RID: 5088 RVA: 0x00033503 File Offset: 0x00031703
			public static void ClearFinalEndTurnUpdateHandlers()
			{
				Action.EndTurn.OnFinalEndTurnUpdate = null;
			}

			// Token: 0x060013E1 RID: 5089 RVA: 0x0003350B File Offset: 0x0003170B
			public static void ClearUpdateHandlers()
			{
				Action.EndTurn.OnNextTurnPlayerIndexUpdate = null;
				Action.EndTurn.OnBeforeEndTurnUpdate = null;
				Action.EndTurn.OnTheEndTurnUpdate = null;
				Action.EndTurn.OnAfterEndTurnUpdate = null;
				Action.EndTurn.OnFinalEndTurnUpdate = null;
			}

			// Token: 0x060013E2 RID: 5090 RVA: 0x0003352B File Offset: 0x0003172B
			internal static Action.EndTurn Deserialize(IReader reader, Path path = null)
			{
				Action.EndTurn endTurn = new Action.EndTurn(path);
				endTurn.Replace(reader, false);
				return endTurn;
			}

			// Token: 0x060013E3 RID: 5091 RVA: 0x0003353C File Offset: 0x0003173C
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x060013E4 RID: 5092 RVA: 0x00033591 File Offset: 0x00031791
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.BeforeEndTurn;
				case 2U:
					return this.TheEndTurn;
				case 3U:
					return this.AfterEndTurn;
				case 4U:
					return this.FinalEndTurn;
				default:
					return null;
				}
			}

			// Token: 0x060013E5 RID: 5093 RVA: 0x000335CC File Offset: 0x000317CC
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.NextTurnPlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.NextTurnPlayerIndex, Action.EndTurn.OnNextTurnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeEndTurn = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeEndTurn, Action.EndTurn.OnBeforeEndTurnUpdate, shouldNotify);
					return;
				case 2U:
					this.TheEndTurn = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.TheEndTurn, Action.EndTurn.OnTheEndTurnUpdate, shouldNotify);
					return;
				case 3U:
					this.AfterEndTurn = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.AfterEndTurn, Action.EndTurn.OnAfterEndTurnUpdate, shouldNotify);
					return;
				case 4U:
					this.FinalEndTurn = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.FinalEndTurn, Action.EndTurn.OnFinalEndTurnUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060013E6 RID: 5094 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013E7 RID: 5095 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013E8 RID: 5096 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013E9 RID: 5097 RVA: 0x000336D4 File Offset: 0x000318D4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.EndTurn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.EndTurn> e = new FieldUpdateEventArgs<TValue, Action.EndTurn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000239 RID: 569
		public sealed class UpdateChimeraIntents : IAction, IState
		{
			// Token: 0x170005CE RID: 1486
			// (get) Token: 0x060013EA RID: 5098 RVA: 0x000336FD File Offset: 0x000318FD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005CF RID: 1487
			// (get) Token: 0x060013EB RID: 5099 RVA: 0x00033705 File Offset: 0x00031905
			// (set) Token: 0x060013EC RID: 5100 RVA: 0x0003370D File Offset: 0x0003190D
			public Vector<Action> Update { get; set; }

			// Token: 0x060013ED RID: 5101 RVA: 0x00033716 File Offset: 0x00031916
			public UpdateChimeraIntents() : this(null)
			{
			}

			// Token: 0x060013EE RID: 5102 RVA: 0x0003371F File Offset: 0x0003191F
			internal UpdateChimeraIntents(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Update = new Vector<Action>(this.Path.GetNested(0U), null);
			}

			// Token: 0x140000E1 RID: 225
			// (add) Token: 0x060013EF RID: 5103 RVA: 0x00033750 File Offset: 0x00031950
			// (remove) Token: 0x060013F0 RID: 5104 RVA: 0x00033784 File Offset: 0x00031984
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.UpdateChimeraIntents>> OnUpdateUpdate;

			// Token: 0x060013F1 RID: 5105 RVA: 0x000337B7 File Offset: 0x000319B7
			public static void ClearUpdateUpdateHandlers()
			{
				Action.UpdateChimeraIntents.OnUpdateUpdate = null;
			}

			// Token: 0x060013F2 RID: 5106 RVA: 0x000337B7 File Offset: 0x000319B7
			public static void ClearUpdateHandlers()
			{
				Action.UpdateChimeraIntents.OnUpdateUpdate = null;
			}

			// Token: 0x060013F3 RID: 5107 RVA: 0x000337BF File Offset: 0x000319BF
			internal static Action.UpdateChimeraIntents Deserialize(IReader reader, Path path = null)
			{
				Action.UpdateChimeraIntents updateChimeraIntents = new Action.UpdateChimeraIntents(path);
				updateChimeraIntents.Replace(reader, false);
				return updateChimeraIntents;
			}

			// Token: 0x060013F4 RID: 5108 RVA: 0x000337D0 File Offset: 0x000319D0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060013F5 RID: 5109 RVA: 0x000337F0 File Offset: 0x000319F0
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Update;
				}
				return null;
			}

			// Token: 0x060013F6 RID: 5110 RVA: 0x000337FD File Offset: 0x000319FD
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Update = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.Update, Action.UpdateChimeraIntents.OnUpdateUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060013F7 RID: 5111 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013F8 RID: 5112 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013F9 RID: 5113 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060013FA RID: 5114 RVA: 0x00033838 File Offset: 0x00031A38
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.UpdateChimeraIntents>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.UpdateChimeraIntents> e = new FieldUpdateEventArgs<TValue, Action.UpdateChimeraIntents>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200023A RID: 570
		public sealed class ChangeChimeraWave : IAction, IState
		{
			// Token: 0x170005D0 RID: 1488
			// (get) Token: 0x060013FB RID: 5115 RVA: 0x00033861 File Offset: 0x00031A61
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005D1 RID: 1489
			// (get) Token: 0x060013FC RID: 5116 RVA: 0x00033869 File Offset: 0x00031A69
			// (set) Token: 0x060013FD RID: 5117 RVA: 0x00033871 File Offset: 0x00031A71
			public uint ChimeraWaveNumber { get; set; }

			// Token: 0x170005D2 RID: 1490
			// (get) Token: 0x060013FE RID: 5118 RVA: 0x0003387A File Offset: 0x00031A7A
			// (set) Token: 0x060013FF RID: 5119 RVA: 0x00033882 File Offset: 0x00031A82
			public Vector<Action> Change { get; set; }

			// Token: 0x06001400 RID: 5120 RVA: 0x0003388B File Offset: 0x00031A8B
			public ChangeChimeraWave() : this(null)
			{
			}

			// Token: 0x06001401 RID: 5121 RVA: 0x00033894 File Offset: 0x00031A94
			internal ChangeChimeraWave(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Change = new Vector<Action>(this.Path.GetNested(1U), null);
			}

			// Token: 0x140000E2 RID: 226
			// (add) Token: 0x06001402 RID: 5122 RVA: 0x000338C4 File Offset: 0x00031AC4
			// (remove) Token: 0x06001403 RID: 5123 RVA: 0x000338F8 File Offset: 0x00031AF8
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.ChangeChimeraWave>> OnChimeraWaveNumberUpdate;

			// Token: 0x140000E3 RID: 227
			// (add) Token: 0x06001404 RID: 5124 RVA: 0x0003392C File Offset: 0x00031B2C
			// (remove) Token: 0x06001405 RID: 5125 RVA: 0x00033960 File Offset: 0x00031B60
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ChangeChimeraWave>> OnChangeUpdate;

			// Token: 0x06001406 RID: 5126 RVA: 0x00033993 File Offset: 0x00031B93
			public static void ClearChimeraWaveNumberUpdateHandlers()
			{
				Action.ChangeChimeraWave.OnChimeraWaveNumberUpdate = null;
			}

			// Token: 0x06001407 RID: 5127 RVA: 0x0003399B File Offset: 0x00031B9B
			public static void ClearChangeUpdateHandlers()
			{
				Action.ChangeChimeraWave.OnChangeUpdate = null;
			}

			// Token: 0x06001408 RID: 5128 RVA: 0x000339A3 File Offset: 0x00031BA3
			public static void ClearUpdateHandlers()
			{
				Action.ChangeChimeraWave.OnChimeraWaveNumberUpdate = null;
				Action.ChangeChimeraWave.OnChangeUpdate = null;
			}

			// Token: 0x06001409 RID: 5129 RVA: 0x000339B1 File Offset: 0x00031BB1
			internal static Action.ChangeChimeraWave Deserialize(IReader reader, Path path = null)
			{
				Action.ChangeChimeraWave changeChimeraWave = new Action.ChangeChimeraWave(path);
				changeChimeraWave.Replace(reader, false);
				return changeChimeraWave;
			}

			// Token: 0x0600140A RID: 5130 RVA: 0x000339C4 File Offset: 0x00031BC4
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				if (tag != 1U)
				{
					return null;
				}
				return new WireType?(WireType.Sized);
			}

			// Token: 0x0600140B RID: 5131 RVA: 0x000339F1 File Offset: 0x00031BF1
			public IState GetNested(uint tag)
			{
				if (tag == 1U)
				{
					return this.Change;
				}
				return null;
			}

			// Token: 0x0600140C RID: 5132 RVA: 0x00033A00 File Offset: 0x00031C00
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.ChimeraWaveNumber = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.ChimeraWaveNumber, Action.ChangeChimeraWave.OnChimeraWaveNumberUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.Change = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.Change, Action.ChangeChimeraWave.OnChangeUpdate, shouldNotify);
			}

			// Token: 0x0600140D RID: 5133 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600140E RID: 5134 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600140F RID: 5135 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001410 RID: 5136 RVA: 0x00033A6C File Offset: 0x00031C6C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.ChangeChimeraWave>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.ChangeChimeraWave> e = new FieldUpdateEventArgs<TValue, Action.ChangeChimeraWave>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200023B RID: 571
		public sealed class DeadFighterCardTransform : IAction, IState
		{
			// Token: 0x170005D3 RID: 1491
			// (get) Token: 0x06001411 RID: 5137 RVA: 0x00033A95 File Offset: 0x00031C95
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005D4 RID: 1492
			// (get) Token: 0x06001412 RID: 5138 RVA: 0x00033A9D File Offset: 0x00031C9D
			// (set) Token: 0x06001413 RID: 5139 RVA: 0x00033AA5 File Offset: 0x00031CA5
			public uint FromCardId { get; set; }

			// Token: 0x170005D5 RID: 1493
			// (get) Token: 0x06001414 RID: 5140 RVA: 0x00033AAE File Offset: 0x00031CAE
			// (set) Token: 0x06001415 RID: 5141 RVA: 0x00033AB6 File Offset: 0x00031CB6
			public Vector<Action> Transform { get; set; }

			// Token: 0x170005D6 RID: 1494
			// (get) Token: 0x06001416 RID: 5142 RVA: 0x00033ABF File Offset: 0x00031CBF
			// (set) Token: 0x06001417 RID: 5143 RVA: 0x00033AC7 File Offset: 0x00031CC7
			public uint ToCardId { get; set; }

			// Token: 0x06001418 RID: 5144 RVA: 0x00033AD0 File Offset: 0x00031CD0
			public DeadFighterCardTransform() : this(null)
			{
			}

			// Token: 0x06001419 RID: 5145 RVA: 0x00033AD9 File Offset: 0x00031CD9
			internal DeadFighterCardTransform(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Transform = new Vector<Action>(this.Path.GetNested(1U), null);
			}

			// Token: 0x140000E4 RID: 228
			// (add) Token: 0x0600141A RID: 5146 RVA: 0x00033B0C File Offset: 0x00031D0C
			// (remove) Token: 0x0600141B RID: 5147 RVA: 0x00033B40 File Offset: 0x00031D40
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.DeadFighterCardTransform>> OnFromCardIdUpdate;

			// Token: 0x140000E5 RID: 229
			// (add) Token: 0x0600141C RID: 5148 RVA: 0x00033B74 File Offset: 0x00031D74
			// (remove) Token: 0x0600141D RID: 5149 RVA: 0x00033BA8 File Offset: 0x00031DA8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.DeadFighterCardTransform>> OnTransformUpdate;

			// Token: 0x140000E6 RID: 230
			// (add) Token: 0x0600141E RID: 5150 RVA: 0x00033BDC File Offset: 0x00031DDC
			// (remove) Token: 0x0600141F RID: 5151 RVA: 0x00033C10 File Offset: 0x00031E10
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.DeadFighterCardTransform>> OnToCardIdUpdate;

			// Token: 0x06001420 RID: 5152 RVA: 0x00033C43 File Offset: 0x00031E43
			public static void ClearFromCardIdUpdateHandlers()
			{
				Action.DeadFighterCardTransform.OnFromCardIdUpdate = null;
			}

			// Token: 0x06001421 RID: 5153 RVA: 0x00033C4B File Offset: 0x00031E4B
			public static void ClearTransformUpdateHandlers()
			{
				Action.DeadFighterCardTransform.OnTransformUpdate = null;
			}

			// Token: 0x06001422 RID: 5154 RVA: 0x00033C53 File Offset: 0x00031E53
			public static void ClearToCardIdUpdateHandlers()
			{
				Action.DeadFighterCardTransform.OnToCardIdUpdate = null;
			}

			// Token: 0x06001423 RID: 5155 RVA: 0x00033C5B File Offset: 0x00031E5B
			public static void ClearUpdateHandlers()
			{
				Action.DeadFighterCardTransform.OnFromCardIdUpdate = null;
				Action.DeadFighterCardTransform.OnTransformUpdate = null;
				Action.DeadFighterCardTransform.OnToCardIdUpdate = null;
			}

			// Token: 0x06001424 RID: 5156 RVA: 0x00033C6F File Offset: 0x00031E6F
			internal static Action.DeadFighterCardTransform Deserialize(IReader reader, Path path = null)
			{
				Action.DeadFighterCardTransform deadFighterCardTransform = new Action.DeadFighterCardTransform(path);
				deadFighterCardTransform.Replace(reader, false);
				return deadFighterCardTransform;
			}

			// Token: 0x06001425 RID: 5157 RVA: 0x00033C80 File Offset: 0x00031E80
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				default:
					return null;
				}
			}

			// Token: 0x06001426 RID: 5158 RVA: 0x00033CBF File Offset: 0x00031EBF
			public IState GetNested(uint tag)
			{
				if (tag == 1U)
				{
					return this.Transform;
				}
				return null;
			}

			// Token: 0x06001427 RID: 5159 RVA: 0x00033CD0 File Offset: 0x00031ED0
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.FromCardId = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.FromCardId, Action.DeadFighterCardTransform.OnFromCardIdUpdate, shouldNotify);
					return;
				case 1U:
					this.Transform = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.Transform, Action.DeadFighterCardTransform.OnTransformUpdate, shouldNotify);
					return;
				case 2U:
					this.ToCardId = this.MaybeNotify<uint>(2U, reader.ReadUInt32(), this.ToCardId, Action.DeadFighterCardTransform.OnToCardIdUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001428 RID: 5160 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001429 RID: 5161 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600142A RID: 5162 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600142B RID: 5163 RVA: 0x00033D68 File Offset: 0x00031F68
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.DeadFighterCardTransform>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.DeadFighterCardTransform> e = new FieldUpdateEventArgs<TValue, Action.DeadFighterCardTransform>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200023C RID: 572
		public sealed class Cleanse : IAction, IState
		{
			// Token: 0x170005D7 RID: 1495
			// (get) Token: 0x0600142C RID: 5164 RVA: 0x00033D91 File Offset: 0x00031F91
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005D8 RID: 1496
			// (get) Token: 0x0600142D RID: 5165 RVA: 0x00033D99 File Offset: 0x00031F99
			// (set) Token: 0x0600142E RID: 5166 RVA: 0x00033DA1 File Offset: 0x00031FA1
			public uint FighterIndex { get; set; }

			// Token: 0x170005D9 RID: 1497
			// (get) Token: 0x0600142F RID: 5167 RVA: 0x00033DAA File Offset: 0x00031FAA
			// (set) Token: 0x06001430 RID: 5168 RVA: 0x00033DB2 File Offset: 0x00031FB2
			public bool CleanseAll { get; set; }

			// Token: 0x170005DA RID: 1498
			// (get) Token: 0x06001431 RID: 5169 RVA: 0x00033DBB File Offset: 0x00031FBB
			// (set) Token: 0x06001432 RID: 5170 RVA: 0x00033DC3 File Offset: 0x00031FC3
			public Vector<Action> BeforeCleanse { get; set; }

			// Token: 0x170005DB RID: 1499
			// (get) Token: 0x06001433 RID: 5171 RVA: 0x00033DCC File Offset: 0x00031FCC
			// (set) Token: 0x06001434 RID: 5172 RVA: 0x00033DD4 File Offset: 0x00031FD4
			public bool IsBlocked { get; set; }

			// Token: 0x170005DC RID: 1500
			// (get) Token: 0x06001435 RID: 5173 RVA: 0x00033DDD File Offset: 0x00031FDD
			// (set) Token: 0x06001436 RID: 5174 RVA: 0x00033DE5 File Offset: 0x00031FE5
			public Vector<Action> TheCleanse { get; set; }

			// Token: 0x170005DD RID: 1501
			// (get) Token: 0x06001437 RID: 5175 RVA: 0x00033DEE File Offset: 0x00031FEE
			// (set) Token: 0x06001438 RID: 5176 RVA: 0x00033DF6 File Offset: 0x00031FF6
			public Vector<Action> AfterCleanse { get; set; }

			// Token: 0x06001439 RID: 5177 RVA: 0x00033DFF File Offset: 0x00031FFF
			public Cleanse() : this(null)
			{
			}

			// Token: 0x0600143A RID: 5178 RVA: 0x00033E08 File Offset: 0x00032008
			internal Cleanse(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeCleanse = new Vector<Action>(this.Path.GetNested(2U), null);
				this.TheCleanse = new Vector<Action>(this.Path.GetNested(4U), null);
				this.AfterCleanse = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x140000E7 RID: 231
			// (add) Token: 0x0600143B RID: 5179 RVA: 0x00033E74 File Offset: 0x00032074
			// (remove) Token: 0x0600143C RID: 5180 RVA: 0x00033EA8 File Offset: 0x000320A8
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.Cleanse>> OnFighterIndexUpdate;

			// Token: 0x140000E8 RID: 232
			// (add) Token: 0x0600143D RID: 5181 RVA: 0x00033EDC File Offset: 0x000320DC
			// (remove) Token: 0x0600143E RID: 5182 RVA: 0x00033F10 File Offset: 0x00032110
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.Cleanse>> OnCleanseAllUpdate;

			// Token: 0x140000E9 RID: 233
			// (add) Token: 0x0600143F RID: 5183 RVA: 0x00033F44 File Offset: 0x00032144
			// (remove) Token: 0x06001440 RID: 5184 RVA: 0x00033F78 File Offset: 0x00032178
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Cleanse>> OnBeforeCleanseUpdate;

			// Token: 0x140000EA RID: 234
			// (add) Token: 0x06001441 RID: 5185 RVA: 0x00033FAC File Offset: 0x000321AC
			// (remove) Token: 0x06001442 RID: 5186 RVA: 0x00033FE0 File Offset: 0x000321E0
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.Cleanse>> OnIsBlockedUpdate;

			// Token: 0x140000EB RID: 235
			// (add) Token: 0x06001443 RID: 5187 RVA: 0x00034014 File Offset: 0x00032214
			// (remove) Token: 0x06001444 RID: 5188 RVA: 0x00034048 File Offset: 0x00032248
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Cleanse>> OnTheCleanseUpdate;

			// Token: 0x140000EC RID: 236
			// (add) Token: 0x06001445 RID: 5189 RVA: 0x0003407C File Offset: 0x0003227C
			// (remove) Token: 0x06001446 RID: 5190 RVA: 0x000340B0 File Offset: 0x000322B0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.Cleanse>> OnAfterCleanseUpdate;

			// Token: 0x06001447 RID: 5191 RVA: 0x000340E3 File Offset: 0x000322E3
			public static void ClearFighterIndexUpdateHandlers()
			{
				Action.Cleanse.OnFighterIndexUpdate = null;
			}

			// Token: 0x06001448 RID: 5192 RVA: 0x000340EB File Offset: 0x000322EB
			public static void ClearCleanseAllUpdateHandlers()
			{
				Action.Cleanse.OnCleanseAllUpdate = null;
			}

			// Token: 0x06001449 RID: 5193 RVA: 0x000340F3 File Offset: 0x000322F3
			public static void ClearBeforeCleanseUpdateHandlers()
			{
				Action.Cleanse.OnBeforeCleanseUpdate = null;
			}

			// Token: 0x0600144A RID: 5194 RVA: 0x000340FB File Offset: 0x000322FB
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.Cleanse.OnIsBlockedUpdate = null;
			}

			// Token: 0x0600144B RID: 5195 RVA: 0x00034103 File Offset: 0x00032303
			public static void ClearTheCleanseUpdateHandlers()
			{
				Action.Cleanse.OnTheCleanseUpdate = null;
			}

			// Token: 0x0600144C RID: 5196 RVA: 0x0003410B File Offset: 0x0003230B
			public static void ClearAfterCleanseUpdateHandlers()
			{
				Action.Cleanse.OnAfterCleanseUpdate = null;
			}

			// Token: 0x0600144D RID: 5197 RVA: 0x00034113 File Offset: 0x00032313
			public static void ClearUpdateHandlers()
			{
				Action.Cleanse.OnFighterIndexUpdate = null;
				Action.Cleanse.OnCleanseAllUpdate = null;
				Action.Cleanse.OnBeforeCleanseUpdate = null;
				Action.Cleanse.OnIsBlockedUpdate = null;
				Action.Cleanse.OnTheCleanseUpdate = null;
				Action.Cleanse.OnAfterCleanseUpdate = null;
			}

			// Token: 0x0600144E RID: 5198 RVA: 0x00034139 File Offset: 0x00032339
			internal static Action.Cleanse Deserialize(IReader reader, Path path = null)
			{
				Action.Cleanse cleanse = new Action.Cleanse(path);
				cleanse.Replace(reader, false);
				return cleanse;
			}

			// Token: 0x0600144F RID: 5199 RVA: 0x0003414C File Offset: 0x0003234C
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001450 RID: 5200 RVA: 0x000341AC File Offset: 0x000323AC
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 2U:
					return this.BeforeCleanse;
				case 4U:
					return this.TheCleanse;
				case 5U:
					return this.AfterCleanse;
				}
				return null;
			}

			// Token: 0x06001451 RID: 5201 RVA: 0x000341E0 File Offset: 0x000323E0
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.FighterIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.FighterIndex, Action.Cleanse.OnFighterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.CleanseAll = this.MaybeNotify<bool>(1U, reader.ReadBoolean(), this.CleanseAll, Action.Cleanse.OnCleanseAllUpdate, shouldNotify);
					return;
				case 2U:
					this.BeforeCleanse = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.BeforeCleanse, Action.Cleanse.OnBeforeCleanseUpdate, shouldNotify);
					return;
				case 3U:
					this.IsBlocked = this.MaybeNotify<bool>(3U, reader.ReadBoolean(), this.IsBlocked, Action.Cleanse.OnIsBlockedUpdate, shouldNotify);
					return;
				case 4U:
					this.TheCleanse = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.TheCleanse, Action.Cleanse.OnTheCleanseUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterCleanse = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterCleanse, Action.Cleanse.OnAfterCleanseUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001452 RID: 5202 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001453 RID: 5203 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001454 RID: 5204 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001455 RID: 5205 RVA: 0x00034304 File Offset: 0x00032504
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.Cleanse>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.Cleanse> e = new FieldUpdateEventArgs<TValue, Action.Cleanse>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200023D RID: 573
		public sealed class CardChange : IAction, IState
		{
			// Token: 0x170005DE RID: 1502
			// (get) Token: 0x06001456 RID: 5206 RVA: 0x0003432D File Offset: 0x0003252D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005DF RID: 1503
			// (get) Token: 0x06001457 RID: 5207 RVA: 0x00034335 File Offset: 0x00032535
			// (set) Token: 0x06001458 RID: 5208 RVA: 0x0003433D File Offset: 0x0003253D
			public uint CardId { get; set; }

			// Token: 0x170005E0 RID: 1504
			// (get) Token: 0x06001459 RID: 5209 RVA: 0x00034346 File Offset: 0x00032546
			// (set) Token: 0x0600145A RID: 5210 RVA: 0x0003434E File Offset: 0x0003254E
			public Vector<Action> Change { get; set; }

			// Token: 0x0600145B RID: 5211 RVA: 0x00034357 File Offset: 0x00032557
			public CardChange() : this(null)
			{
			}

			// Token: 0x0600145C RID: 5212 RVA: 0x00034360 File Offset: 0x00032560
			internal CardChange(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Change = new Vector<Action>(this.Path.GetNested(1U), null);
			}

			// Token: 0x140000ED RID: 237
			// (add) Token: 0x0600145D RID: 5213 RVA: 0x00034390 File Offset: 0x00032590
			// (remove) Token: 0x0600145E RID: 5214 RVA: 0x000343C4 File Offset: 0x000325C4
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.CardChange>> OnCardIdUpdate;

			// Token: 0x140000EE RID: 238
			// (add) Token: 0x0600145F RID: 5215 RVA: 0x000343F8 File Offset: 0x000325F8
			// (remove) Token: 0x06001460 RID: 5216 RVA: 0x0003442C File Offset: 0x0003262C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CardChange>> OnChangeUpdate;

			// Token: 0x06001461 RID: 5217 RVA: 0x0003445F File Offset: 0x0003265F
			public static void ClearCardIdUpdateHandlers()
			{
				Action.CardChange.OnCardIdUpdate = null;
			}

			// Token: 0x06001462 RID: 5218 RVA: 0x00034467 File Offset: 0x00032667
			public static void ClearChangeUpdateHandlers()
			{
				Action.CardChange.OnChangeUpdate = null;
			}

			// Token: 0x06001463 RID: 5219 RVA: 0x0003446F File Offset: 0x0003266F
			public static void ClearUpdateHandlers()
			{
				Action.CardChange.OnCardIdUpdate = null;
				Action.CardChange.OnChangeUpdate = null;
			}

			// Token: 0x06001464 RID: 5220 RVA: 0x0003447D File Offset: 0x0003267D
			internal static Action.CardChange Deserialize(IReader reader, Path path = null)
			{
				Action.CardChange cardChange = new Action.CardChange(path);
				cardChange.Replace(reader, false);
				return cardChange;
			}

			// Token: 0x06001465 RID: 5221 RVA: 0x00034490 File Offset: 0x00032690
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				if (tag != 1U)
				{
					return null;
				}
				return new WireType?(WireType.Sized);
			}

			// Token: 0x06001466 RID: 5222 RVA: 0x000344BD File Offset: 0x000326BD
			public IState GetNested(uint tag)
			{
				if (tag == 1U)
				{
					return this.Change;
				}
				return null;
			}

			// Token: 0x06001467 RID: 5223 RVA: 0x000344CC File Offset: 0x000326CC
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.CardId = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.CardId, Action.CardChange.OnCardIdUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.Change = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.Change, Action.CardChange.OnChangeUpdate, shouldNotify);
			}

			// Token: 0x06001468 RID: 5224 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001469 RID: 5225 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600146A RID: 5226 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600146B RID: 5227 RVA: 0x00034538 File Offset: 0x00032738
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CardChange>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CardChange> e = new FieldUpdateEventArgs<TValue, Action.CardChange>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200023E RID: 574
		public sealed class StartTurn : IAction, IState
		{
			// Token: 0x170005E1 RID: 1505
			// (get) Token: 0x0600146C RID: 5228 RVA: 0x00034561 File Offset: 0x00032761
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005E2 RID: 1506
			// (get) Token: 0x0600146D RID: 5229 RVA: 0x00034569 File Offset: 0x00032769
			// (set) Token: 0x0600146E RID: 5230 RVA: 0x00034571 File Offset: 0x00032771
			public Vector<Action> BeforeTurnStart { get; set; }

			// Token: 0x170005E3 RID: 1507
			// (get) Token: 0x0600146F RID: 5231 RVA: 0x0003457A File Offset: 0x0003277A
			// (set) Token: 0x06001470 RID: 5232 RVA: 0x00034582 File Offset: 0x00032782
			public uint TurnPlayerIndex { get; set; }

			// Token: 0x170005E4 RID: 1508
			// (get) Token: 0x06001471 RID: 5233 RVA: 0x0003458B File Offset: 0x0003278B
			// (set) Token: 0x06001472 RID: 5234 RVA: 0x00034593 File Offset: 0x00032793
			public Vector<Action> TurnStart { get; set; }

			// Token: 0x170005E5 RID: 1509
			// (get) Token: 0x06001473 RID: 5235 RVA: 0x0003459C File Offset: 0x0003279C
			// (set) Token: 0x06001474 RID: 5236 RVA: 0x000345A4 File Offset: 0x000327A4
			public Vector<Action> AfterTurnStart { get; set; }

			// Token: 0x06001475 RID: 5237 RVA: 0x000345AD File Offset: 0x000327AD
			public StartTurn() : this(null)
			{
			}

			// Token: 0x06001476 RID: 5238 RVA: 0x000345B8 File Offset: 0x000327B8
			internal StartTurn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeTurnStart = new Vector<Action>(this.Path.GetNested(0U), null);
				this.TurnStart = new Vector<Action>(this.Path.GetNested(2U), null);
				this.AfterTurnStart = new Vector<Action>(this.Path.GetNested(3U), null);
			}

			// Token: 0x140000EF RID: 239
			// (add) Token: 0x06001477 RID: 5239 RVA: 0x00034624 File Offset: 0x00032824
			// (remove) Token: 0x06001478 RID: 5240 RVA: 0x00034658 File Offset: 0x00032858
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StartTurn>> OnBeforeTurnStartUpdate;

			// Token: 0x140000F0 RID: 240
			// (add) Token: 0x06001479 RID: 5241 RVA: 0x0003468C File Offset: 0x0003288C
			// (remove) Token: 0x0600147A RID: 5242 RVA: 0x000346C0 File Offset: 0x000328C0
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.StartTurn>> OnTurnPlayerIndexUpdate;

			// Token: 0x140000F1 RID: 241
			// (add) Token: 0x0600147B RID: 5243 RVA: 0x000346F4 File Offset: 0x000328F4
			// (remove) Token: 0x0600147C RID: 5244 RVA: 0x00034728 File Offset: 0x00032928
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StartTurn>> OnTurnStartUpdate;

			// Token: 0x140000F2 RID: 242
			// (add) Token: 0x0600147D RID: 5245 RVA: 0x0003475C File Offset: 0x0003295C
			// (remove) Token: 0x0600147E RID: 5246 RVA: 0x00034790 File Offset: 0x00032990
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StartTurn>> OnAfterTurnStartUpdate;

			// Token: 0x0600147F RID: 5247 RVA: 0x000347C3 File Offset: 0x000329C3
			public static void ClearBeforeTurnStartUpdateHandlers()
			{
				Action.StartTurn.OnBeforeTurnStartUpdate = null;
			}

			// Token: 0x06001480 RID: 5248 RVA: 0x000347CB File Offset: 0x000329CB
			public static void ClearTurnPlayerIndexUpdateHandlers()
			{
				Action.StartTurn.OnTurnPlayerIndexUpdate = null;
			}

			// Token: 0x06001481 RID: 5249 RVA: 0x000347D3 File Offset: 0x000329D3
			public static void ClearTurnStartUpdateHandlers()
			{
				Action.StartTurn.OnTurnStartUpdate = null;
			}

			// Token: 0x06001482 RID: 5250 RVA: 0x000347DB File Offset: 0x000329DB
			public static void ClearAfterTurnStartUpdateHandlers()
			{
				Action.StartTurn.OnAfterTurnStartUpdate = null;
			}

			// Token: 0x06001483 RID: 5251 RVA: 0x000347E3 File Offset: 0x000329E3
			public static void ClearUpdateHandlers()
			{
				Action.StartTurn.OnBeforeTurnStartUpdate = null;
				Action.StartTurn.OnTurnPlayerIndexUpdate = null;
				Action.StartTurn.OnTurnStartUpdate = null;
				Action.StartTurn.OnAfterTurnStartUpdate = null;
			}

			// Token: 0x06001484 RID: 5252 RVA: 0x000347FD File Offset: 0x000329FD
			internal static Action.StartTurn Deserialize(IReader reader, Path path = null)
			{
				Action.StartTurn startTurn = new Action.StartTurn(path);
				startTurn.Replace(reader, false);
				return startTurn;
			}

			// Token: 0x06001485 RID: 5253 RVA: 0x00034810 File Offset: 0x00032A10
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001486 RID: 5254 RVA: 0x0003485A File Offset: 0x00032A5A
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.BeforeTurnStart;
				case 2U:
					return this.TurnStart;
				case 3U:
					return this.AfterTurnStart;
				}
				return null;
			}

			// Token: 0x06001487 RID: 5255 RVA: 0x0003488C File Offset: 0x00032A8C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.BeforeTurnStart = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.BeforeTurnStart, Action.StartTurn.OnBeforeTurnStartUpdate, shouldNotify);
					return;
				case 1U:
					this.TurnPlayerIndex = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.TurnPlayerIndex, Action.StartTurn.OnTurnPlayerIndexUpdate, shouldNotify);
					return;
				case 2U:
					this.TurnStart = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.TurnStart, Action.StartTurn.OnTurnStartUpdate, shouldNotify);
					return;
				case 3U:
					this.AfterTurnStart = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.AfterTurnStart, Action.StartTurn.OnAfterTurnStartUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001488 RID: 5256 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001489 RID: 5257 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600148A RID: 5258 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600148B RID: 5259 RVA: 0x00034964 File Offset: 0x00032B64
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.StartTurn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.StartTurn> e = new FieldUpdateEventArgs<TValue, Action.StartTurn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200023F RID: 575
		public sealed class PlayerSecretRaw : IAction, IState
		{
			// Token: 0x170005E6 RID: 1510
			// (get) Token: 0x0600148C RID: 5260 RVA: 0x0003498D File Offset: 0x00032B8D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005E7 RID: 1511
			// (get) Token: 0x0600148D RID: 5261 RVA: 0x00034995 File Offset: 0x00032B95
			// (set) Token: 0x0600148E RID: 5262 RVA: 0x0003499D File Offset: 0x00032B9D
			public Vector<LogEntry> Entries { get; set; }

			// Token: 0x170005E8 RID: 1512
			// (get) Token: 0x0600148F RID: 5263 RVA: 0x000349A6 File Offset: 0x00032BA6
			// (set) Token: 0x06001490 RID: 5264 RVA: 0x000349AE File Offset: 0x00032BAE
			public uint PlayerIndex { get; set; }

			// Token: 0x06001491 RID: 5265 RVA: 0x000349B7 File Offset: 0x00032BB7
			public PlayerSecretRaw() : this(null)
			{
			}

			// Token: 0x06001492 RID: 5266 RVA: 0x000349C0 File Offset: 0x00032BC0
			internal PlayerSecretRaw(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Entries = new Vector<LogEntry>(this.Path.GetNested(0U), null);
			}

			// Token: 0x140000F3 RID: 243
			// (add) Token: 0x06001493 RID: 5267 RVA: 0x000349F0 File Offset: 0x00032BF0
			// (remove) Token: 0x06001494 RID: 5268 RVA: 0x00034A24 File Offset: 0x00032C24
			public static event EventHandler<FieldUpdateEventArgs<Vector<LogEntry>, Action.PlayerSecretRaw>> OnEntriesUpdate;

			// Token: 0x140000F4 RID: 244
			// (add) Token: 0x06001495 RID: 5269 RVA: 0x00034A58 File Offset: 0x00032C58
			// (remove) Token: 0x06001496 RID: 5270 RVA: 0x00034A8C File Offset: 0x00032C8C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.PlayerSecretRaw>> OnPlayerIndexUpdate;

			// Token: 0x06001497 RID: 5271 RVA: 0x00034ABF File Offset: 0x00032CBF
			public static void ClearEntriesUpdateHandlers()
			{
				Action.PlayerSecretRaw.OnEntriesUpdate = null;
			}

			// Token: 0x06001498 RID: 5272 RVA: 0x00034AC7 File Offset: 0x00032CC7
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.PlayerSecretRaw.OnPlayerIndexUpdate = null;
			}

			// Token: 0x06001499 RID: 5273 RVA: 0x00034ACF File Offset: 0x00032CCF
			public static void ClearUpdateHandlers()
			{
				Action.PlayerSecretRaw.OnEntriesUpdate = null;
				Action.PlayerSecretRaw.OnPlayerIndexUpdate = null;
			}

			// Token: 0x0600149A RID: 5274 RVA: 0x00034ADD File Offset: 0x00032CDD
			internal static Action.PlayerSecretRaw Deserialize(IReader reader, Path path = null)
			{
				Action.PlayerSecretRaw playerSecretRaw = new Action.PlayerSecretRaw(path);
				playerSecretRaw.Replace(reader, false);
				return playerSecretRaw;
			}

			// Token: 0x0600149B RID: 5275 RVA: 0x00034AF0 File Offset: 0x00032CF0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				if (tag != 1U)
				{
					return null;
				}
				return new WireType?(WireType.Varint);
			}

			// Token: 0x0600149C RID: 5276 RVA: 0x00034B1D File Offset: 0x00032D1D
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Entries;
				}
				return null;
			}

			// Token: 0x0600149D RID: 5277 RVA: 0x00034B2C File Offset: 0x00032D2C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Entries = this.MaybeNotify<Vector<LogEntry>>(0U, Vector<LogEntry>.Deserialize(reader, this.Path.GetNested(0U)), this.Entries, Action.PlayerSecretRaw.OnEntriesUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.PlayerIndex = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.PlayerIndex, Action.PlayerSecretRaw.OnPlayerIndexUpdate, shouldNotify);
			}

			// Token: 0x0600149E RID: 5278 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600149F RID: 5279 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060014A0 RID: 5280 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060014A1 RID: 5281 RVA: 0x00034B98 File Offset: 0x00032D98
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.PlayerSecretRaw>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.PlayerSecretRaw> e = new FieldUpdateEventArgs<TValue, Action.PlayerSecretRaw>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000240 RID: 576
		public sealed class LunarTribute : IAction, IState
		{
			// Token: 0x170005E9 RID: 1513
			// (get) Token: 0x060014A2 RID: 5282 RVA: 0x00034BC1 File Offset: 0x00032DC1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005EA RID: 1514
			// (get) Token: 0x060014A3 RID: 5283 RVA: 0x00034BC9 File Offset: 0x00032DC9
			// (set) Token: 0x060014A4 RID: 5284 RVA: 0x00034BD1 File Offset: 0x00032DD1
			public Vector<Action> BeforeLunarTribute { get; set; }

			// Token: 0x170005EB RID: 1515
			// (get) Token: 0x060014A5 RID: 5285 RVA: 0x00034BDA File Offset: 0x00032DDA
			// (set) Token: 0x060014A6 RID: 5286 RVA: 0x00034BE2 File Offset: 0x00032DE2
			public Vector<uint> CardIds { get; set; }

			// Token: 0x170005EC RID: 1516
			// (get) Token: 0x060014A7 RID: 5287 RVA: 0x00034BEB File Offset: 0x00032DEB
			// (set) Token: 0x060014A8 RID: 5288 RVA: 0x00034BF3 File Offset: 0x00032DF3
			public bool IsBlocked { get; set; }

			// Token: 0x170005ED RID: 1517
			// (get) Token: 0x060014A9 RID: 5289 RVA: 0x00034BFC File Offset: 0x00032DFC
			// (set) Token: 0x060014AA RID: 5290 RVA: 0x00034C04 File Offset: 0x00032E04
			public Vector<Action> TheLunarTribute { get; set; }

			// Token: 0x170005EE RID: 1518
			// (get) Token: 0x060014AB RID: 5291 RVA: 0x00034C0D File Offset: 0x00032E0D
			// (set) Token: 0x060014AC RID: 5292 RVA: 0x00034C15 File Offset: 0x00032E15
			public Vector<Action> AfterLunarTribute { get; set; }

			// Token: 0x170005EF RID: 1519
			// (get) Token: 0x060014AD RID: 5293 RVA: 0x00034C1E File Offset: 0x00032E1E
			// (set) Token: 0x060014AE RID: 5294 RVA: 0x00034C26 File Offset: 0x00032E26
			public uint PlayerIndex { get; set; }

			// Token: 0x060014AF RID: 5295 RVA: 0x00034C2F File Offset: 0x00032E2F
			public LunarTribute() : this(null)
			{
			}

			// Token: 0x060014B0 RID: 5296 RVA: 0x00034C38 File Offset: 0x00032E38
			internal LunarTribute(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeLunarTribute = new Vector<Action>(this.Path.GetNested(0U), null);
				this.CardIds = new Vector<uint>(this.Path.GetNested(1U), null);
				this.TheLunarTribute = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterLunarTribute = new Vector<Action>(this.Path.GetNested(4U), null);
			}

			// Token: 0x140000F5 RID: 245
			// (add) Token: 0x060014B1 RID: 5297 RVA: 0x00034CBC File Offset: 0x00032EBC
			// (remove) Token: 0x060014B2 RID: 5298 RVA: 0x00034CF0 File Offset: 0x00032EF0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.LunarTribute>> OnBeforeLunarTributeUpdate;

			// Token: 0x140000F6 RID: 246
			// (add) Token: 0x060014B3 RID: 5299 RVA: 0x00034D24 File Offset: 0x00032F24
			// (remove) Token: 0x060014B4 RID: 5300 RVA: 0x00034D58 File Offset: 0x00032F58
			public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, Action.LunarTribute>> OnCardIdsUpdate;

			// Token: 0x140000F7 RID: 247
			// (add) Token: 0x060014B5 RID: 5301 RVA: 0x00034D8C File Offset: 0x00032F8C
			// (remove) Token: 0x060014B6 RID: 5302 RVA: 0x00034DC0 File Offset: 0x00032FC0
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.LunarTribute>> OnIsBlockedUpdate;

			// Token: 0x140000F8 RID: 248
			// (add) Token: 0x060014B7 RID: 5303 RVA: 0x00034DF4 File Offset: 0x00032FF4
			// (remove) Token: 0x060014B8 RID: 5304 RVA: 0x00034E28 File Offset: 0x00033028
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.LunarTribute>> OnTheLunarTributeUpdate;

			// Token: 0x140000F9 RID: 249
			// (add) Token: 0x060014B9 RID: 5305 RVA: 0x00034E5C File Offset: 0x0003305C
			// (remove) Token: 0x060014BA RID: 5306 RVA: 0x00034E90 File Offset: 0x00033090
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.LunarTribute>> OnAfterLunarTributeUpdate;

			// Token: 0x140000FA RID: 250
			// (add) Token: 0x060014BB RID: 5307 RVA: 0x00034EC4 File Offset: 0x000330C4
			// (remove) Token: 0x060014BC RID: 5308 RVA: 0x00034EF8 File Offset: 0x000330F8
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.LunarTribute>> OnPlayerIndexUpdate;

			// Token: 0x060014BD RID: 5309 RVA: 0x00034F2B File Offset: 0x0003312B
			public static void ClearBeforeLunarTributeUpdateHandlers()
			{
				Action.LunarTribute.OnBeforeLunarTributeUpdate = null;
			}

			// Token: 0x060014BE RID: 5310 RVA: 0x00034F33 File Offset: 0x00033133
			public static void ClearCardIdsUpdateHandlers()
			{
				Action.LunarTribute.OnCardIdsUpdate = null;
			}

			// Token: 0x060014BF RID: 5311 RVA: 0x00034F3B File Offset: 0x0003313B
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.LunarTribute.OnIsBlockedUpdate = null;
			}

			// Token: 0x060014C0 RID: 5312 RVA: 0x00034F43 File Offset: 0x00033143
			public static void ClearTheLunarTributeUpdateHandlers()
			{
				Action.LunarTribute.OnTheLunarTributeUpdate = null;
			}

			// Token: 0x060014C1 RID: 5313 RVA: 0x00034F4B File Offset: 0x0003314B
			public static void ClearAfterLunarTributeUpdateHandlers()
			{
				Action.LunarTribute.OnAfterLunarTributeUpdate = null;
			}

			// Token: 0x060014C2 RID: 5314 RVA: 0x00034F53 File Offset: 0x00033153
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.LunarTribute.OnPlayerIndexUpdate = null;
			}

			// Token: 0x060014C3 RID: 5315 RVA: 0x00034F5B File Offset: 0x0003315B
			public static void ClearUpdateHandlers()
			{
				Action.LunarTribute.OnBeforeLunarTributeUpdate = null;
				Action.LunarTribute.OnCardIdsUpdate = null;
				Action.LunarTribute.OnIsBlockedUpdate = null;
				Action.LunarTribute.OnTheLunarTributeUpdate = null;
				Action.LunarTribute.OnAfterLunarTributeUpdate = null;
				Action.LunarTribute.OnPlayerIndexUpdate = null;
			}

			// Token: 0x060014C4 RID: 5316 RVA: 0x00034F81 File Offset: 0x00033181
			internal static Action.LunarTribute Deserialize(IReader reader, Path path = null)
			{
				Action.LunarTribute lunarTribute = new Action.LunarTribute(path);
				lunarTribute.Replace(reader, false);
				return lunarTribute;
			}

			// Token: 0x060014C5 RID: 5317 RVA: 0x00034F94 File Offset: 0x00033194
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				case 5U:
					return new WireType?(WireType.Varint);
				default:
					return null;
				}
			}

			// Token: 0x060014C6 RID: 5318 RVA: 0x00034FF4 File Offset: 0x000331F4
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.BeforeLunarTribute;
				case 1U:
					return this.CardIds;
				case 3U:
					return this.TheLunarTribute;
				case 4U:
					return this.AfterLunarTribute;
				}
				return null;
			}

			// Token: 0x060014C7 RID: 5319 RVA: 0x00035030 File Offset: 0x00033230
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.BeforeLunarTribute = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.BeforeLunarTribute, Action.LunarTribute.OnBeforeLunarTributeUpdate, shouldNotify);
					return;
				case 1U:
					this.CardIds = this.MaybeNotify<Vector<uint>>(1U, Vector<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.CardIds, Action.LunarTribute.OnCardIdsUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.LunarTribute.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.TheLunarTribute = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.TheLunarTribute, Action.LunarTribute.OnTheLunarTributeUpdate, shouldNotify);
					return;
				case 4U:
					this.AfterLunarTribute = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterLunarTribute, Action.LunarTribute.OnAfterLunarTributeUpdate, shouldNotify);
					return;
				case 5U:
					this.PlayerIndex = this.MaybeNotify<uint>(5U, reader.ReadUInt32(), this.PlayerIndex, Action.LunarTribute.OnPlayerIndexUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060014C8 RID: 5320 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060014C9 RID: 5321 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060014CA RID: 5322 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060014CB RID: 5323 RVA: 0x00035160 File Offset: 0x00033360
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.LunarTribute>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.LunarTribute> e = new FieldUpdateEventArgs<TValue, Action.LunarTribute>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000241 RID: 577
		public sealed class HpRemoval : IAction, IState
		{
			// Token: 0x170005F0 RID: 1520
			// (get) Token: 0x060014CC RID: 5324 RVA: 0x00035189 File Offset: 0x00033389
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005F1 RID: 1521
			// (get) Token: 0x060014CD RID: 5325 RVA: 0x00035191 File Offset: 0x00033391
			// (set) Token: 0x060014CE RID: 5326 RVA: 0x00035199 File Offset: 0x00033399
			public Option<uint> SourceFighterIndex { get; set; }

			// Token: 0x170005F2 RID: 1522
			// (get) Token: 0x060014CF RID: 5327 RVA: 0x000351A2 File Offset: 0x000333A2
			// (set) Token: 0x060014D0 RID: 5328 RVA: 0x000351AA File Offset: 0x000333AA
			public Option<uint> SourceCardId { get; set; }

			// Token: 0x170005F3 RID: 1523
			// (get) Token: 0x060014D1 RID: 5329 RVA: 0x000351B3 File Offset: 0x000333B3
			// (set) Token: 0x060014D2 RID: 5330 RVA: 0x000351BB File Offset: 0x000333BB
			public Option<uint> SourceStatusId { get; set; }

			// Token: 0x170005F4 RID: 1524
			// (get) Token: 0x060014D3 RID: 5331 RVA: 0x000351C4 File Offset: 0x000333C4
			// (set) Token: 0x060014D4 RID: 5332 RVA: 0x000351CC File Offset: 0x000333CC
			public uint TargetFighterIndex { get; set; }

			// Token: 0x170005F5 RID: 1525
			// (get) Token: 0x060014D5 RID: 5333 RVA: 0x000351D5 File Offset: 0x000333D5
			// (set) Token: 0x060014D6 RID: 5334 RVA: 0x000351DD File Offset: 0x000333DD
			public Vector<Action> BeforeHpRemoval { get; set; }

			// Token: 0x170005F6 RID: 1526
			// (get) Token: 0x060014D7 RID: 5335 RVA: 0x000351E6 File Offset: 0x000333E6
			// (set) Token: 0x060014D8 RID: 5336 RVA: 0x000351EE File Offset: 0x000333EE
			public bool IsBlocked { get; set; }

			// Token: 0x170005F7 RID: 1527
			// (get) Token: 0x060014D9 RID: 5337 RVA: 0x000351F7 File Offset: 0x000333F7
			// (set) Token: 0x060014DA RID: 5338 RVA: 0x000351FF File Offset: 0x000333FF
			public Vector<Action> TheHpRemoval { get; set; }

			// Token: 0x170005F8 RID: 1528
			// (get) Token: 0x060014DB RID: 5339 RVA: 0x00035208 File Offset: 0x00033408
			// (set) Token: 0x060014DC RID: 5340 RVA: 0x00035210 File Offset: 0x00033410
			public uint RemovedAmount { get; set; }

			// Token: 0x170005F9 RID: 1529
			// (get) Token: 0x060014DD RID: 5341 RVA: 0x00035219 File Offset: 0x00033419
			// (set) Token: 0x060014DE RID: 5342 RVA: 0x00035221 File Offset: 0x00033421
			public Vector<Action> AfterHpRemoval { get; set; }

			// Token: 0x170005FA RID: 1530
			// (get) Token: 0x060014DF RID: 5343 RVA: 0x0003522A File Offset: 0x0003342A
			// (set) Token: 0x060014E0 RID: 5344 RVA: 0x00035232 File Offset: 0x00033432
			public Vector<Action> AfterDeathExecution { get; set; }

			// Token: 0x060014E1 RID: 5345 RVA: 0x0003523B File Offset: 0x0003343B
			public HpRemoval() : this(null)
			{
			}

			// Token: 0x060014E2 RID: 5346 RVA: 0x00035244 File Offset: 0x00033444
			internal HpRemoval(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.SourceFighterIndex = new Option<uint>(this.Path.GetNested(0U));
				this.SourceCardId = new Option<uint>(this.Path.GetNested(1U));
				this.SourceStatusId = new Option<uint>(this.Path.GetNested(2U));
				this.BeforeHpRemoval = new Vector<Action>(this.Path.GetNested(5U), null);
				this.TheHpRemoval = new Vector<Action>(this.Path.GetNested(7U), null);
				this.AfterHpRemoval = new Vector<Action>(this.Path.GetNested(9U), null);
				this.AfterDeathExecution = new Vector<Action>(this.Path.GetNested(10U), null);
			}

			// Token: 0x140000FB RID: 251
			// (add) Token: 0x060014E3 RID: 5347 RVA: 0x00035310 File Offset: 0x00033510
			// (remove) Token: 0x060014E4 RID: 5348 RVA: 0x00035344 File Offset: 0x00033544
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.HpRemoval>> OnSourceFighterIndexUpdate;

			// Token: 0x140000FC RID: 252
			// (add) Token: 0x060014E5 RID: 5349 RVA: 0x00035378 File Offset: 0x00033578
			// (remove) Token: 0x060014E6 RID: 5350 RVA: 0x000353AC File Offset: 0x000335AC
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.HpRemoval>> OnSourceCardIdUpdate;

			// Token: 0x140000FD RID: 253
			// (add) Token: 0x060014E7 RID: 5351 RVA: 0x000353E0 File Offset: 0x000335E0
			// (remove) Token: 0x060014E8 RID: 5352 RVA: 0x00035414 File Offset: 0x00033614
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.HpRemoval>> OnSourceStatusIdUpdate;

			// Token: 0x140000FE RID: 254
			// (add) Token: 0x060014E9 RID: 5353 RVA: 0x00035448 File Offset: 0x00033648
			// (remove) Token: 0x060014EA RID: 5354 RVA: 0x0003547C File Offset: 0x0003367C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.HpRemoval>> OnTargetFighterIndexUpdate;

			// Token: 0x140000FF RID: 255
			// (add) Token: 0x060014EB RID: 5355 RVA: 0x000354B0 File Offset: 0x000336B0
			// (remove) Token: 0x060014EC RID: 5356 RVA: 0x000354E4 File Offset: 0x000336E4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.HpRemoval>> OnBeforeHpRemovalUpdate;

			// Token: 0x14000100 RID: 256
			// (add) Token: 0x060014ED RID: 5357 RVA: 0x00035518 File Offset: 0x00033718
			// (remove) Token: 0x060014EE RID: 5358 RVA: 0x0003554C File Offset: 0x0003374C
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.HpRemoval>> OnIsBlockedUpdate;

			// Token: 0x14000101 RID: 257
			// (add) Token: 0x060014EF RID: 5359 RVA: 0x00035580 File Offset: 0x00033780
			// (remove) Token: 0x060014F0 RID: 5360 RVA: 0x000355B4 File Offset: 0x000337B4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.HpRemoval>> OnTheHpRemovalUpdate;

			// Token: 0x14000102 RID: 258
			// (add) Token: 0x060014F1 RID: 5361 RVA: 0x000355E8 File Offset: 0x000337E8
			// (remove) Token: 0x060014F2 RID: 5362 RVA: 0x0003561C File Offset: 0x0003381C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.HpRemoval>> OnRemovedAmountUpdate;

			// Token: 0x14000103 RID: 259
			// (add) Token: 0x060014F3 RID: 5363 RVA: 0x00035650 File Offset: 0x00033850
			// (remove) Token: 0x060014F4 RID: 5364 RVA: 0x00035684 File Offset: 0x00033884
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.HpRemoval>> OnAfterHpRemovalUpdate;

			// Token: 0x14000104 RID: 260
			// (add) Token: 0x060014F5 RID: 5365 RVA: 0x000356B8 File Offset: 0x000338B8
			// (remove) Token: 0x060014F6 RID: 5366 RVA: 0x000356EC File Offset: 0x000338EC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.HpRemoval>> OnAfterDeathExecutionUpdate;

			// Token: 0x060014F7 RID: 5367 RVA: 0x0003571F File Offset: 0x0003391F
			public static void ClearSourceFighterIndexUpdateHandlers()
			{
				Action.HpRemoval.OnSourceFighterIndexUpdate = null;
			}

			// Token: 0x060014F8 RID: 5368 RVA: 0x00035727 File Offset: 0x00033927
			public static void ClearSourceCardIdUpdateHandlers()
			{
				Action.HpRemoval.OnSourceCardIdUpdate = null;
			}

			// Token: 0x060014F9 RID: 5369 RVA: 0x0003572F File Offset: 0x0003392F
			public static void ClearSourceStatusIdUpdateHandlers()
			{
				Action.HpRemoval.OnSourceStatusIdUpdate = null;
			}

			// Token: 0x060014FA RID: 5370 RVA: 0x00035737 File Offset: 0x00033937
			public static void ClearTargetFighterIndexUpdateHandlers()
			{
				Action.HpRemoval.OnTargetFighterIndexUpdate = null;
			}

			// Token: 0x060014FB RID: 5371 RVA: 0x0003573F File Offset: 0x0003393F
			public static void ClearBeforeHpRemovalUpdateHandlers()
			{
				Action.HpRemoval.OnBeforeHpRemovalUpdate = null;
			}

			// Token: 0x060014FC RID: 5372 RVA: 0x00035747 File Offset: 0x00033947
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.HpRemoval.OnIsBlockedUpdate = null;
			}

			// Token: 0x060014FD RID: 5373 RVA: 0x0003574F File Offset: 0x0003394F
			public static void ClearTheHpRemovalUpdateHandlers()
			{
				Action.HpRemoval.OnTheHpRemovalUpdate = null;
			}

			// Token: 0x060014FE RID: 5374 RVA: 0x00035757 File Offset: 0x00033957
			public static void ClearRemovedAmountUpdateHandlers()
			{
				Action.HpRemoval.OnRemovedAmountUpdate = null;
			}

			// Token: 0x060014FF RID: 5375 RVA: 0x0003575F File Offset: 0x0003395F
			public static void ClearAfterHpRemovalUpdateHandlers()
			{
				Action.HpRemoval.OnAfterHpRemovalUpdate = null;
			}

			// Token: 0x06001500 RID: 5376 RVA: 0x00035767 File Offset: 0x00033967
			public static void ClearAfterDeathExecutionUpdateHandlers()
			{
				Action.HpRemoval.OnAfterDeathExecutionUpdate = null;
			}

			// Token: 0x06001501 RID: 5377 RVA: 0x0003576F File Offset: 0x0003396F
			public static void ClearUpdateHandlers()
			{
				Action.HpRemoval.OnSourceFighterIndexUpdate = null;
				Action.HpRemoval.OnSourceCardIdUpdate = null;
				Action.HpRemoval.OnSourceStatusIdUpdate = null;
				Action.HpRemoval.OnTargetFighterIndexUpdate = null;
				Action.HpRemoval.OnBeforeHpRemovalUpdate = null;
				Action.HpRemoval.OnIsBlockedUpdate = null;
				Action.HpRemoval.OnTheHpRemovalUpdate = null;
				Action.HpRemoval.OnRemovedAmountUpdate = null;
				Action.HpRemoval.OnAfterHpRemovalUpdate = null;
				Action.HpRemoval.OnAfterDeathExecutionUpdate = null;
			}

			// Token: 0x06001502 RID: 5378 RVA: 0x000357AD File Offset: 0x000339AD
			internal static Action.HpRemoval Deserialize(IReader reader, Path path = null)
			{
				Action.HpRemoval hpRemoval = new Action.HpRemoval(path);
				hpRemoval.Replace(reader, false);
				return hpRemoval;
			}

			// Token: 0x06001503 RID: 5379 RVA: 0x000357C0 File Offset: 0x000339C0
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Varint);
				case 7U:
					return new WireType?(WireType.Sized);
				case 8U:
					return new WireType?(WireType.Varint);
				case 9U:
					return new WireType?(WireType.Sized);
				case 10U:
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06001504 RID: 5380 RVA: 0x00035850 File Offset: 0x00033A50
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.SourceFighterIndex;
				case 1U:
					return this.SourceCardId;
				case 2U:
					return this.SourceStatusId;
				case 5U:
					return this.BeforeHpRemoval;
				case 7U:
					return this.TheHpRemoval;
				case 9U:
					return this.AfterHpRemoval;
				case 10U:
					return this.AfterDeathExecution;
				}
				return null;
			}

			// Token: 0x06001505 RID: 5381 RVA: 0x000358C4 File Offset: 0x00033AC4
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.SourceFighterIndex = this.MaybeNotify<Option<uint>>(0U, Option<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.SourceFighterIndex, Action.HpRemoval.OnSourceFighterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.SourceCardId = this.MaybeNotify<Option<uint>>(1U, Option<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.SourceCardId, Action.HpRemoval.OnSourceCardIdUpdate, shouldNotify);
					return;
				case 2U:
					this.SourceStatusId = this.MaybeNotify<Option<uint>>(2U, Option<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.SourceStatusId, Action.HpRemoval.OnSourceStatusIdUpdate, shouldNotify);
					return;
				case 4U:
					this.TargetFighterIndex = this.MaybeNotify<uint>(4U, reader.ReadUInt32(), this.TargetFighterIndex, Action.HpRemoval.OnTargetFighterIndexUpdate, shouldNotify);
					return;
				case 5U:
					this.BeforeHpRemoval = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.BeforeHpRemoval, Action.HpRemoval.OnBeforeHpRemovalUpdate, shouldNotify);
					return;
				case 6U:
					this.IsBlocked = this.MaybeNotify<bool>(6U, reader.ReadBoolean(), this.IsBlocked, Action.HpRemoval.OnIsBlockedUpdate, shouldNotify);
					return;
				case 7U:
					this.TheHpRemoval = this.MaybeNotify<Vector<Action>>(7U, Vector<Action>.Deserialize(reader, this.Path.GetNested(7U)), this.TheHpRemoval, Action.HpRemoval.OnTheHpRemovalUpdate, shouldNotify);
					return;
				case 8U:
					this.RemovedAmount = this.MaybeNotify<uint>(8U, reader.ReadUInt32(), this.RemovedAmount, Action.HpRemoval.OnRemovedAmountUpdate, shouldNotify);
					return;
				case 9U:
					this.AfterHpRemoval = this.MaybeNotify<Vector<Action>>(9U, Vector<Action>.Deserialize(reader, this.Path.GetNested(9U)), this.AfterHpRemoval, Action.HpRemoval.OnAfterHpRemovalUpdate, shouldNotify);
					return;
				case 10U:
					this.AfterDeathExecution = this.MaybeNotify<Vector<Action>>(10U, Vector<Action>.Deserialize(reader, this.Path.GetNested(10U)), this.AfterDeathExecution, Action.HpRemoval.OnAfterDeathExecutionUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001506 RID: 5382 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001507 RID: 5383 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001508 RID: 5384 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001509 RID: 5385 RVA: 0x00035AB4 File Offset: 0x00033CB4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.HpRemoval>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.HpRemoval> e = new FieldUpdateEventArgs<TValue, Action.HpRemoval>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000242 RID: 578
		public sealed class ApplyStatus : IAction, IState
		{
			// Token: 0x170005FB RID: 1531
			// (get) Token: 0x0600150A RID: 5386 RVA: 0x00035ADD File Offset: 0x00033CDD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170005FC RID: 1532
			// (get) Token: 0x0600150B RID: 5387 RVA: 0x00035AE5 File Offset: 0x00033CE5
			// (set) Token: 0x0600150C RID: 5388 RVA: 0x00035AED File Offset: 0x00033CED
			public Vector<Action> BeforeApplyStatus { get; set; }

			// Token: 0x170005FD RID: 1533
			// (get) Token: 0x0600150D RID: 5389 RVA: 0x00035AF6 File Offset: 0x00033CF6
			// (set) Token: 0x0600150E RID: 5390 RVA: 0x00035AFE File Offset: 0x00033CFE
			public bool IsBlocked { get; set; }

			// Token: 0x170005FE RID: 1534
			// (get) Token: 0x0600150F RID: 5391 RVA: 0x00035B07 File Offset: 0x00033D07
			// (set) Token: 0x06001510 RID: 5392 RVA: 0x00035B0F File Offset: 0x00033D0F
			public Vector<Action> TheApplyStatus { get; set; }

			// Token: 0x170005FF RID: 1535
			// (get) Token: 0x06001511 RID: 5393 RVA: 0x00035B18 File Offset: 0x00033D18
			// (set) Token: 0x06001512 RID: 5394 RVA: 0x00035B20 File Offset: 0x00033D20
			public Option<uint> StatusId { get; set; }

			// Token: 0x17000600 RID: 1536
			// (get) Token: 0x06001513 RID: 5395 RVA: 0x00035B29 File Offset: 0x00033D29
			// (set) Token: 0x06001514 RID: 5396 RVA: 0x00035B31 File Offset: 0x00033D31
			public Vector<Action> AfterApplyStatus { get; set; }

			// Token: 0x06001515 RID: 5397 RVA: 0x00035B3A File Offset: 0x00033D3A
			public ApplyStatus() : this(null)
			{
			}

			// Token: 0x06001516 RID: 5398 RVA: 0x00035B44 File Offset: 0x00033D44
			internal ApplyStatus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeApplyStatus = new Vector<Action>(this.Path.GetNested(0U), null);
				this.TheApplyStatus = new Vector<Action>(this.Path.GetNested(2U), null);
				this.StatusId = new Option<uint>(this.Path.GetNested(3U));
				this.AfterApplyStatus = new Vector<Action>(this.Path.GetNested(4U), null);
			}

			// Token: 0x14000105 RID: 261
			// (add) Token: 0x06001517 RID: 5399 RVA: 0x00035BC8 File Offset: 0x00033DC8
			// (remove) Token: 0x06001518 RID: 5400 RVA: 0x00035BFC File Offset: 0x00033DFC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ApplyStatus>> OnBeforeApplyStatusUpdate;

			// Token: 0x14000106 RID: 262
			// (add) Token: 0x06001519 RID: 5401 RVA: 0x00035C30 File Offset: 0x00033E30
			// (remove) Token: 0x0600151A RID: 5402 RVA: 0x00035C64 File Offset: 0x00033E64
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.ApplyStatus>> OnIsBlockedUpdate;

			// Token: 0x14000107 RID: 263
			// (add) Token: 0x0600151B RID: 5403 RVA: 0x00035C98 File Offset: 0x00033E98
			// (remove) Token: 0x0600151C RID: 5404 RVA: 0x00035CCC File Offset: 0x00033ECC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ApplyStatus>> OnTheApplyStatusUpdate;

			// Token: 0x14000108 RID: 264
			// (add) Token: 0x0600151D RID: 5405 RVA: 0x00035D00 File Offset: 0x00033F00
			// (remove) Token: 0x0600151E RID: 5406 RVA: 0x00035D34 File Offset: 0x00033F34
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.ApplyStatus>> OnStatusIdUpdate;

			// Token: 0x14000109 RID: 265
			// (add) Token: 0x0600151F RID: 5407 RVA: 0x00035D68 File Offset: 0x00033F68
			// (remove) Token: 0x06001520 RID: 5408 RVA: 0x00035D9C File Offset: 0x00033F9C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ApplyStatus>> OnAfterApplyStatusUpdate;

			// Token: 0x06001521 RID: 5409 RVA: 0x00035DCF File Offset: 0x00033FCF
			public static void ClearBeforeApplyStatusUpdateHandlers()
			{
				Action.ApplyStatus.OnBeforeApplyStatusUpdate = null;
			}

			// Token: 0x06001522 RID: 5410 RVA: 0x00035DD7 File Offset: 0x00033FD7
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.ApplyStatus.OnIsBlockedUpdate = null;
			}

			// Token: 0x06001523 RID: 5411 RVA: 0x00035DDF File Offset: 0x00033FDF
			public static void ClearTheApplyStatusUpdateHandlers()
			{
				Action.ApplyStatus.OnTheApplyStatusUpdate = null;
			}

			// Token: 0x06001524 RID: 5412 RVA: 0x00035DE7 File Offset: 0x00033FE7
			public static void ClearStatusIdUpdateHandlers()
			{
				Action.ApplyStatus.OnStatusIdUpdate = null;
			}

			// Token: 0x06001525 RID: 5413 RVA: 0x00035DEF File Offset: 0x00033FEF
			public static void ClearAfterApplyStatusUpdateHandlers()
			{
				Action.ApplyStatus.OnAfterApplyStatusUpdate = null;
			}

			// Token: 0x06001526 RID: 5414 RVA: 0x00035DF7 File Offset: 0x00033FF7
			public static void ClearUpdateHandlers()
			{
				Action.ApplyStatus.OnBeforeApplyStatusUpdate = null;
				Action.ApplyStatus.OnIsBlockedUpdate = null;
				Action.ApplyStatus.OnTheApplyStatusUpdate = null;
				Action.ApplyStatus.OnStatusIdUpdate = null;
				Action.ApplyStatus.OnAfterApplyStatusUpdate = null;
			}

			// Token: 0x06001527 RID: 5415 RVA: 0x00035E17 File Offset: 0x00034017
			internal static Action.ApplyStatus Deserialize(IReader reader, Path path = null)
			{
				Action.ApplyStatus applyStatus = new Action.ApplyStatus(path);
				applyStatus.Replace(reader, false);
				return applyStatus;
			}

			// Token: 0x06001528 RID: 5416 RVA: 0x00035E28 File Offset: 0x00034028
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001529 RID: 5417 RVA: 0x00035E7D File Offset: 0x0003407D
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.BeforeApplyStatus;
				case 2U:
					return this.TheApplyStatus;
				case 3U:
					return this.StatusId;
				case 4U:
					return this.AfterApplyStatus;
				}
				return null;
			}

			// Token: 0x0600152A RID: 5418 RVA: 0x00035EB8 File Offset: 0x000340B8
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.BeforeApplyStatus = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.BeforeApplyStatus, Action.ApplyStatus.OnBeforeApplyStatusUpdate, shouldNotify);
					return;
				case 1U:
					this.IsBlocked = this.MaybeNotify<bool>(1U, reader.ReadBoolean(), this.IsBlocked, Action.ApplyStatus.OnIsBlockedUpdate, shouldNotify);
					return;
				case 2U:
					this.TheApplyStatus = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.TheApplyStatus, Action.ApplyStatus.OnTheApplyStatusUpdate, shouldNotify);
					return;
				case 3U:
					this.StatusId = this.MaybeNotify<Option<uint>>(3U, Option<uint>.Deserialize(reader, this.Path.GetNested(3U)), this.StatusId, Action.ApplyStatus.OnStatusIdUpdate, shouldNotify);
					return;
				case 4U:
					this.AfterApplyStatus = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterApplyStatus, Action.ApplyStatus.OnAfterApplyStatusUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x0600152B RID: 5419 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600152C RID: 5420 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600152D RID: 5421 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600152E RID: 5422 RVA: 0x00035FC0 File Offset: 0x000341C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.ApplyStatus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.ApplyStatus> e = new FieldUpdateEventArgs<TValue, Action.ApplyStatus>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000243 RID: 579
		public sealed class EnergyRemnantGain : IAction, IState
		{
			// Token: 0x17000601 RID: 1537
			// (get) Token: 0x0600152F RID: 5423 RVA: 0x00035FE9 File Offset: 0x000341E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000602 RID: 1538
			// (get) Token: 0x06001530 RID: 5424 RVA: 0x00035FF1 File Offset: 0x000341F1
			// (set) Token: 0x06001531 RID: 5425 RVA: 0x00035FF9 File Offset: 0x000341F9
			public uint PlayerIndex { get; set; }

			// Token: 0x17000603 RID: 1539
			// (get) Token: 0x06001532 RID: 5426 RVA: 0x00036002 File Offset: 0x00034202
			// (set) Token: 0x06001533 RID: 5427 RVA: 0x0003600A File Offset: 0x0003420A
			public Vector<Action> BeforeGain { get; set; }

			// Token: 0x17000604 RID: 1540
			// (get) Token: 0x06001534 RID: 5428 RVA: 0x00036013 File Offset: 0x00034213
			// (set) Token: 0x06001535 RID: 5429 RVA: 0x0003601B File Offset: 0x0003421B
			public bool IsBlocked { get; set; }

			// Token: 0x17000605 RID: 1541
			// (get) Token: 0x06001536 RID: 5430 RVA: 0x00036024 File Offset: 0x00034224
			// (set) Token: 0x06001537 RID: 5431 RVA: 0x0003602C File Offset: 0x0003422C
			public Vector<Action> Gain { get; set; }

			// Token: 0x17000606 RID: 1542
			// (get) Token: 0x06001538 RID: 5432 RVA: 0x00036035 File Offset: 0x00034235
			// (set) Token: 0x06001539 RID: 5433 RVA: 0x0003603D File Offset: 0x0003423D
			public byte Amount { get; set; }

			// Token: 0x17000607 RID: 1543
			// (get) Token: 0x0600153A RID: 5434 RVA: 0x00036046 File Offset: 0x00034246
			// (set) Token: 0x0600153B RID: 5435 RVA: 0x0003604E File Offset: 0x0003424E
			public Vector<Action> AfterGain { get; set; }

			// Token: 0x0600153C RID: 5436 RVA: 0x00036057 File Offset: 0x00034257
			public EnergyRemnantGain() : this(null)
			{
			}

			// Token: 0x0600153D RID: 5437 RVA: 0x00036060 File Offset: 0x00034260
			internal EnergyRemnantGain(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeGain = new Vector<Action>(this.Path.GetNested(1U), null);
				this.Gain = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterGain = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x1400010A RID: 266
			// (add) Token: 0x0600153E RID: 5438 RVA: 0x000360CC File Offset: 0x000342CC
			// (remove) Token: 0x0600153F RID: 5439 RVA: 0x00036100 File Offset: 0x00034300
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.EnergyRemnantGain>> OnPlayerIndexUpdate;

			// Token: 0x1400010B RID: 267
			// (add) Token: 0x06001540 RID: 5440 RVA: 0x00036134 File Offset: 0x00034334
			// (remove) Token: 0x06001541 RID: 5441 RVA: 0x00036168 File Offset: 0x00034368
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyRemnantGain>> OnBeforeGainUpdate;

			// Token: 0x1400010C RID: 268
			// (add) Token: 0x06001542 RID: 5442 RVA: 0x0003619C File Offset: 0x0003439C
			// (remove) Token: 0x06001543 RID: 5443 RVA: 0x000361D0 File Offset: 0x000343D0
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.EnergyRemnantGain>> OnIsBlockedUpdate;

			// Token: 0x1400010D RID: 269
			// (add) Token: 0x06001544 RID: 5444 RVA: 0x00036204 File Offset: 0x00034404
			// (remove) Token: 0x06001545 RID: 5445 RVA: 0x00036238 File Offset: 0x00034438
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyRemnantGain>> OnGainUpdate;

			// Token: 0x1400010E RID: 270
			// (add) Token: 0x06001546 RID: 5446 RVA: 0x0003626C File Offset: 0x0003446C
			// (remove) Token: 0x06001547 RID: 5447 RVA: 0x000362A0 File Offset: 0x000344A0
			public static event EventHandler<FieldUpdateEventArgs<byte, Action.EnergyRemnantGain>> OnAmountUpdate;

			// Token: 0x1400010F RID: 271
			// (add) Token: 0x06001548 RID: 5448 RVA: 0x000362D4 File Offset: 0x000344D4
			// (remove) Token: 0x06001549 RID: 5449 RVA: 0x00036308 File Offset: 0x00034508
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyRemnantGain>> OnAfterGainUpdate;

			// Token: 0x0600154A RID: 5450 RVA: 0x0003633B File Offset: 0x0003453B
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.EnergyRemnantGain.OnPlayerIndexUpdate = null;
			}

			// Token: 0x0600154B RID: 5451 RVA: 0x00036343 File Offset: 0x00034543
			public static void ClearBeforeGainUpdateHandlers()
			{
				Action.EnergyRemnantGain.OnBeforeGainUpdate = null;
			}

			// Token: 0x0600154C RID: 5452 RVA: 0x0003634B File Offset: 0x0003454B
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.EnergyRemnantGain.OnIsBlockedUpdate = null;
			}

			// Token: 0x0600154D RID: 5453 RVA: 0x00036353 File Offset: 0x00034553
			public static void ClearGainUpdateHandlers()
			{
				Action.EnergyRemnantGain.OnGainUpdate = null;
			}

			// Token: 0x0600154E RID: 5454 RVA: 0x0003635B File Offset: 0x0003455B
			public static void ClearAmountUpdateHandlers()
			{
				Action.EnergyRemnantGain.OnAmountUpdate = null;
			}

			// Token: 0x0600154F RID: 5455 RVA: 0x00036363 File Offset: 0x00034563
			public static void ClearAfterGainUpdateHandlers()
			{
				Action.EnergyRemnantGain.OnAfterGainUpdate = null;
			}

			// Token: 0x06001550 RID: 5456 RVA: 0x0003636B File Offset: 0x0003456B
			public static void ClearUpdateHandlers()
			{
				Action.EnergyRemnantGain.OnPlayerIndexUpdate = null;
				Action.EnergyRemnantGain.OnBeforeGainUpdate = null;
				Action.EnergyRemnantGain.OnIsBlockedUpdate = null;
				Action.EnergyRemnantGain.OnGainUpdate = null;
				Action.EnergyRemnantGain.OnAmountUpdate = null;
				Action.EnergyRemnantGain.OnAfterGainUpdate = null;
			}

			// Token: 0x06001551 RID: 5457 RVA: 0x00036391 File Offset: 0x00034591
			internal static Action.EnergyRemnantGain Deserialize(IReader reader, Path path = null)
			{
				Action.EnergyRemnantGain energyRemnantGain = new Action.EnergyRemnantGain(path);
				energyRemnantGain.Replace(reader, false);
				return energyRemnantGain;
			}

			// Token: 0x06001552 RID: 5458 RVA: 0x000363A4 File Offset: 0x000345A4
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001553 RID: 5459 RVA: 0x00036404 File Offset: 0x00034604
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.BeforeGain;
				case 3U:
					return this.Gain;
				case 5U:
					return this.AfterGain;
				}
				return null;
			}

			// Token: 0x06001554 RID: 5460 RVA: 0x0003643C File Offset: 0x0003463C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.EnergyRemnantGain.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeGain = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeGain, Action.EnergyRemnantGain.OnBeforeGainUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.EnergyRemnantGain.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.Gain = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.Gain, Action.EnergyRemnantGain.OnGainUpdate, shouldNotify);
					return;
				case 4U:
					this.Amount = this.MaybeNotify<byte>(4U, reader.ReadByte(), this.Amount, Action.EnergyRemnantGain.OnAmountUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterGain = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterGain, Action.EnergyRemnantGain.OnAfterGainUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x06001555 RID: 5461 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001556 RID: 5462 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001557 RID: 5463 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001558 RID: 5464 RVA: 0x00036560 File Offset: 0x00034760
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.EnergyRemnantGain>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.EnergyRemnantGain> e = new FieldUpdateEventArgs<TValue, Action.EnergyRemnantGain>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000244 RID: 580
		public sealed class EnergyRemnantLoss : IAction, IState
		{
			// Token: 0x17000608 RID: 1544
			// (get) Token: 0x06001559 RID: 5465 RVA: 0x00036589 File Offset: 0x00034789
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000609 RID: 1545
			// (get) Token: 0x0600155A RID: 5466 RVA: 0x00036591 File Offset: 0x00034791
			// (set) Token: 0x0600155B RID: 5467 RVA: 0x00036599 File Offset: 0x00034799
			public uint PlayerIndex { get; set; }

			// Token: 0x1700060A RID: 1546
			// (get) Token: 0x0600155C RID: 5468 RVA: 0x000365A2 File Offset: 0x000347A2
			// (set) Token: 0x0600155D RID: 5469 RVA: 0x000365AA File Offset: 0x000347AA
			public Vector<Action> BeforeLoss { get; set; }

			// Token: 0x1700060B RID: 1547
			// (get) Token: 0x0600155E RID: 5470 RVA: 0x000365B3 File Offset: 0x000347B3
			// (set) Token: 0x0600155F RID: 5471 RVA: 0x000365BB File Offset: 0x000347BB
			public bool IsBlocked { get; set; }

			// Token: 0x1700060C RID: 1548
			// (get) Token: 0x06001560 RID: 5472 RVA: 0x000365C4 File Offset: 0x000347C4
			// (set) Token: 0x06001561 RID: 5473 RVA: 0x000365CC File Offset: 0x000347CC
			public Vector<Action> Loss { get; set; }

			// Token: 0x1700060D RID: 1549
			// (get) Token: 0x06001562 RID: 5474 RVA: 0x000365D5 File Offset: 0x000347D5
			// (set) Token: 0x06001563 RID: 5475 RVA: 0x000365DD File Offset: 0x000347DD
			public byte Amount { get; set; }

			// Token: 0x1700060E RID: 1550
			// (get) Token: 0x06001564 RID: 5476 RVA: 0x000365E6 File Offset: 0x000347E6
			// (set) Token: 0x06001565 RID: 5477 RVA: 0x000365EE File Offset: 0x000347EE
			public Vector<Action> AfterLoss { get; set; }

			// Token: 0x06001566 RID: 5478 RVA: 0x000365F7 File Offset: 0x000347F7
			public EnergyRemnantLoss() : this(null)
			{
			}

			// Token: 0x06001567 RID: 5479 RVA: 0x00036600 File Offset: 0x00034800
			internal EnergyRemnantLoss(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeLoss = new Vector<Action>(this.Path.GetNested(1U), null);
				this.Loss = new Vector<Action>(this.Path.GetNested(3U), null);
				this.AfterLoss = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x14000110 RID: 272
			// (add) Token: 0x06001568 RID: 5480 RVA: 0x0003666C File Offset: 0x0003486C
			// (remove) Token: 0x06001569 RID: 5481 RVA: 0x000366A0 File Offset: 0x000348A0
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.EnergyRemnantLoss>> OnPlayerIndexUpdate;

			// Token: 0x14000111 RID: 273
			// (add) Token: 0x0600156A RID: 5482 RVA: 0x000366D4 File Offset: 0x000348D4
			// (remove) Token: 0x0600156B RID: 5483 RVA: 0x00036708 File Offset: 0x00034908
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyRemnantLoss>> OnBeforeLossUpdate;

			// Token: 0x14000112 RID: 274
			// (add) Token: 0x0600156C RID: 5484 RVA: 0x0003673C File Offset: 0x0003493C
			// (remove) Token: 0x0600156D RID: 5485 RVA: 0x00036770 File Offset: 0x00034970
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.EnergyRemnantLoss>> OnIsBlockedUpdate;

			// Token: 0x14000113 RID: 275
			// (add) Token: 0x0600156E RID: 5486 RVA: 0x000367A4 File Offset: 0x000349A4
			// (remove) Token: 0x0600156F RID: 5487 RVA: 0x000367D8 File Offset: 0x000349D8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyRemnantLoss>> OnLossUpdate;

			// Token: 0x14000114 RID: 276
			// (add) Token: 0x06001570 RID: 5488 RVA: 0x0003680C File Offset: 0x00034A0C
			// (remove) Token: 0x06001571 RID: 5489 RVA: 0x00036840 File Offset: 0x00034A40
			public static event EventHandler<FieldUpdateEventArgs<byte, Action.EnergyRemnantLoss>> OnAmountUpdate;

			// Token: 0x14000115 RID: 277
			// (add) Token: 0x06001572 RID: 5490 RVA: 0x00036874 File Offset: 0x00034A74
			// (remove) Token: 0x06001573 RID: 5491 RVA: 0x000368A8 File Offset: 0x00034AA8
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.EnergyRemnantLoss>> OnAfterLossUpdate;

			// Token: 0x06001574 RID: 5492 RVA: 0x000368DB File Offset: 0x00034ADB
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.EnergyRemnantLoss.OnPlayerIndexUpdate = null;
			}

			// Token: 0x06001575 RID: 5493 RVA: 0x000368E3 File Offset: 0x00034AE3
			public static void ClearBeforeLossUpdateHandlers()
			{
				Action.EnergyRemnantLoss.OnBeforeLossUpdate = null;
			}

			// Token: 0x06001576 RID: 5494 RVA: 0x000368EB File Offset: 0x00034AEB
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.EnergyRemnantLoss.OnIsBlockedUpdate = null;
			}

			// Token: 0x06001577 RID: 5495 RVA: 0x000368F3 File Offset: 0x00034AF3
			public static void ClearLossUpdateHandlers()
			{
				Action.EnergyRemnantLoss.OnLossUpdate = null;
			}

			// Token: 0x06001578 RID: 5496 RVA: 0x000368FB File Offset: 0x00034AFB
			public static void ClearAmountUpdateHandlers()
			{
				Action.EnergyRemnantLoss.OnAmountUpdate = null;
			}

			// Token: 0x06001579 RID: 5497 RVA: 0x00036903 File Offset: 0x00034B03
			public static void ClearAfterLossUpdateHandlers()
			{
				Action.EnergyRemnantLoss.OnAfterLossUpdate = null;
			}

			// Token: 0x0600157A RID: 5498 RVA: 0x0003690B File Offset: 0x00034B0B
			public static void ClearUpdateHandlers()
			{
				Action.EnergyRemnantLoss.OnPlayerIndexUpdate = null;
				Action.EnergyRemnantLoss.OnBeforeLossUpdate = null;
				Action.EnergyRemnantLoss.OnIsBlockedUpdate = null;
				Action.EnergyRemnantLoss.OnLossUpdate = null;
				Action.EnergyRemnantLoss.OnAmountUpdate = null;
				Action.EnergyRemnantLoss.OnAfterLossUpdate = null;
			}

			// Token: 0x0600157B RID: 5499 RVA: 0x00036931 File Offset: 0x00034B31
			internal static Action.EnergyRemnantLoss Deserialize(IReader reader, Path path = null)
			{
				Action.EnergyRemnantLoss energyRemnantLoss = new Action.EnergyRemnantLoss(path);
				energyRemnantLoss.Replace(reader, false);
				return energyRemnantLoss;
			}

			// Token: 0x0600157C RID: 5500 RVA: 0x00036944 File Offset: 0x00034B44
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Varint);
				case 3U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x0600157D RID: 5501 RVA: 0x000369A4 File Offset: 0x00034BA4
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 1U:
					return this.BeforeLoss;
				case 3U:
					return this.Loss;
				case 5U:
					return this.AfterLoss;
				}
				return null;
			}

			// Token: 0x0600157E RID: 5502 RVA: 0x000369DC File Offset: 0x00034BDC
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.EnergyRemnantLoss.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.BeforeLoss = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeLoss, Action.EnergyRemnantLoss.OnBeforeLossUpdate, shouldNotify);
					return;
				case 2U:
					this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, Action.EnergyRemnantLoss.OnIsBlockedUpdate, shouldNotify);
					return;
				case 3U:
					this.Loss = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.Loss, Action.EnergyRemnantLoss.OnLossUpdate, shouldNotify);
					return;
				case 4U:
					this.Amount = this.MaybeNotify<byte>(4U, reader.ReadByte(), this.Amount, Action.EnergyRemnantLoss.OnAmountUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterLoss = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterLoss, Action.EnergyRemnantLoss.OnAfterLossUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x0600157F RID: 5503 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001580 RID: 5504 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001581 RID: 5505 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001582 RID: 5506 RVA: 0x00036B00 File Offset: 0x00034D00
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.EnergyRemnantLoss>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.EnergyRemnantLoss> e = new FieldUpdateEventArgs<TValue, Action.EnergyRemnantLoss>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000245 RID: 581
		public sealed class StatusRemove : IAction, IState
		{
			// Token: 0x1700060F RID: 1551
			// (get) Token: 0x06001583 RID: 5507 RVA: 0x00036B29 File Offset: 0x00034D29
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000610 RID: 1552
			// (get) Token: 0x06001584 RID: 5508 RVA: 0x00036B31 File Offset: 0x00034D31
			// (set) Token: 0x06001585 RID: 5509 RVA: 0x00036B39 File Offset: 0x00034D39
			public Vector<Action> BeforeStatusRemove { get; set; }

			// Token: 0x17000611 RID: 1553
			// (get) Token: 0x06001586 RID: 5510 RVA: 0x00036B42 File Offset: 0x00034D42
			// (set) Token: 0x06001587 RID: 5511 RVA: 0x00036B4A File Offset: 0x00034D4A
			public Vector<Action> TheStatusRemove { get; set; }

			// Token: 0x17000612 RID: 1554
			// (get) Token: 0x06001588 RID: 5512 RVA: 0x00036B53 File Offset: 0x00034D53
			// (set) Token: 0x06001589 RID: 5513 RVA: 0x00036B5B File Offset: 0x00034D5B
			public Option<uint> StatusId { get; set; }

			// Token: 0x17000613 RID: 1555
			// (get) Token: 0x0600158A RID: 5514 RVA: 0x00036B64 File Offset: 0x00034D64
			// (set) Token: 0x0600158B RID: 5515 RVA: 0x00036B6C File Offset: 0x00034D6C
			public Vector<Action> AfterStatusRemove { get; set; }

			// Token: 0x0600158C RID: 5516 RVA: 0x00036B75 File Offset: 0x00034D75
			public StatusRemove() : this(null)
			{
			}

			// Token: 0x0600158D RID: 5517 RVA: 0x00036B80 File Offset: 0x00034D80
			internal StatusRemove(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeStatusRemove = new Vector<Action>(this.Path.GetNested(0U), null);
				this.TheStatusRemove = new Vector<Action>(this.Path.GetNested(1U), null);
				this.StatusId = new Option<uint>(this.Path.GetNested(2U));
				this.AfterStatusRemove = new Vector<Action>(this.Path.GetNested(3U), null);
			}

			// Token: 0x14000116 RID: 278
			// (add) Token: 0x0600158E RID: 5518 RVA: 0x00036C04 File Offset: 0x00034E04
			// (remove) Token: 0x0600158F RID: 5519 RVA: 0x00036C38 File Offset: 0x00034E38
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusRemove>> OnBeforeStatusRemoveUpdate;

			// Token: 0x14000117 RID: 279
			// (add) Token: 0x06001590 RID: 5520 RVA: 0x00036C6C File Offset: 0x00034E6C
			// (remove) Token: 0x06001591 RID: 5521 RVA: 0x00036CA0 File Offset: 0x00034EA0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusRemove>> OnTheStatusRemoveUpdate;

			// Token: 0x14000118 RID: 280
			// (add) Token: 0x06001592 RID: 5522 RVA: 0x00036CD4 File Offset: 0x00034ED4
			// (remove) Token: 0x06001593 RID: 5523 RVA: 0x00036D08 File Offset: 0x00034F08
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.StatusRemove>> OnStatusIdUpdate;

			// Token: 0x14000119 RID: 281
			// (add) Token: 0x06001594 RID: 5524 RVA: 0x00036D3C File Offset: 0x00034F3C
			// (remove) Token: 0x06001595 RID: 5525 RVA: 0x00036D70 File Offset: 0x00034F70
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.StatusRemove>> OnAfterStatusRemoveUpdate;

			// Token: 0x06001596 RID: 5526 RVA: 0x00036DA3 File Offset: 0x00034FA3
			public static void ClearBeforeStatusRemoveUpdateHandlers()
			{
				Action.StatusRemove.OnBeforeStatusRemoveUpdate = null;
			}

			// Token: 0x06001597 RID: 5527 RVA: 0x00036DAB File Offset: 0x00034FAB
			public static void ClearTheStatusRemoveUpdateHandlers()
			{
				Action.StatusRemove.OnTheStatusRemoveUpdate = null;
			}

			// Token: 0x06001598 RID: 5528 RVA: 0x00036DB3 File Offset: 0x00034FB3
			public static void ClearStatusIdUpdateHandlers()
			{
				Action.StatusRemove.OnStatusIdUpdate = null;
			}

			// Token: 0x06001599 RID: 5529 RVA: 0x00036DBB File Offset: 0x00034FBB
			public static void ClearAfterStatusRemoveUpdateHandlers()
			{
				Action.StatusRemove.OnAfterStatusRemoveUpdate = null;
			}

			// Token: 0x0600159A RID: 5530 RVA: 0x00036DC3 File Offset: 0x00034FC3
			public static void ClearUpdateHandlers()
			{
				Action.StatusRemove.OnBeforeStatusRemoveUpdate = null;
				Action.StatusRemove.OnTheStatusRemoveUpdate = null;
				Action.StatusRemove.OnStatusIdUpdate = null;
				Action.StatusRemove.OnAfterStatusRemoveUpdate = null;
			}

			// Token: 0x0600159B RID: 5531 RVA: 0x00036DDD File Offset: 0x00034FDD
			internal static Action.StatusRemove Deserialize(IReader reader, Path path = null)
			{
				Action.StatusRemove statusRemove = new Action.StatusRemove(path);
				statusRemove.Replace(reader, false);
				return statusRemove;
			}

			// Token: 0x0600159C RID: 5532 RVA: 0x00036DF0 File Offset: 0x00034FF0
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x0600159D RID: 5533 RVA: 0x00036E3A File Offset: 0x0003503A
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.BeforeStatusRemove;
				case 1U:
					return this.TheStatusRemove;
				case 2U:
					return this.StatusId;
				case 3U:
					return this.AfterStatusRemove;
				default:
					return null;
				}
			}

			// Token: 0x0600159E RID: 5534 RVA: 0x00036E74 File Offset: 0x00035074
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.BeforeStatusRemove = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.BeforeStatusRemove, Action.StatusRemove.OnBeforeStatusRemoveUpdate, shouldNotify);
					return;
				case 1U:
					this.TheStatusRemove = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.TheStatusRemove, Action.StatusRemove.OnTheStatusRemoveUpdate, shouldNotify);
					return;
				case 2U:
					this.StatusId = this.MaybeNotify<Option<uint>>(2U, Option<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.StatusId, Action.StatusRemove.OnStatusIdUpdate, shouldNotify);
					return;
				case 3U:
					this.AfterStatusRemove = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.AfterStatusRemove, Action.StatusRemove.OnAfterStatusRemoveUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x0600159F RID: 5535 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015A0 RID: 5536 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015A1 RID: 5537 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015A2 RID: 5538 RVA: 0x00036F58 File Offset: 0x00035158
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.StatusRemove>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.StatusRemove> e = new FieldUpdateEventArgs<TValue, Action.StatusRemove>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000246 RID: 582
		public sealed class TargetHint : IAction, IState
		{
			// Token: 0x17000614 RID: 1556
			// (get) Token: 0x060015A3 RID: 5539 RVA: 0x00036F81 File Offset: 0x00035181
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000615 RID: 1557
			// (get) Token: 0x060015A4 RID: 5540 RVA: 0x00036F89 File Offset: 0x00035189
			// (set) Token: 0x060015A5 RID: 5541 RVA: 0x00036F91 File Offset: 0x00035191
			public Vector<Action> UpdateTargetHint { get; set; }

			// Token: 0x060015A6 RID: 5542 RVA: 0x00036F9A File Offset: 0x0003519A
			public TargetHint() : this(null)
			{
			}

			// Token: 0x060015A7 RID: 5543 RVA: 0x00036FA3 File Offset: 0x000351A3
			internal TargetHint(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.UpdateTargetHint = new Vector<Action>(this.Path.GetNested(0U), null);
			}

			// Token: 0x1400011A RID: 282
			// (add) Token: 0x060015A8 RID: 5544 RVA: 0x00036FD4 File Offset: 0x000351D4
			// (remove) Token: 0x060015A9 RID: 5545 RVA: 0x00037008 File Offset: 0x00035208
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.TargetHint>> OnUpdateTargetHintUpdate;

			// Token: 0x060015AA RID: 5546 RVA: 0x0003703B File Offset: 0x0003523B
			public static void ClearUpdateTargetHintUpdateHandlers()
			{
				Action.TargetHint.OnUpdateTargetHintUpdate = null;
			}

			// Token: 0x060015AB RID: 5547 RVA: 0x0003703B File Offset: 0x0003523B
			public static void ClearUpdateHandlers()
			{
				Action.TargetHint.OnUpdateTargetHintUpdate = null;
			}

			// Token: 0x060015AC RID: 5548 RVA: 0x00037043 File Offset: 0x00035243
			internal static Action.TargetHint Deserialize(IReader reader, Path path = null)
			{
				Action.TargetHint targetHint = new Action.TargetHint(path);
				targetHint.Replace(reader, false);
				return targetHint;
			}

			// Token: 0x060015AD RID: 5549 RVA: 0x00037054 File Offset: 0x00035254
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060015AE RID: 5550 RVA: 0x00037074 File Offset: 0x00035274
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.UpdateTargetHint;
				}
				return null;
			}

			// Token: 0x060015AF RID: 5551 RVA: 0x00037081 File Offset: 0x00035281
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.UpdateTargetHint = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.UpdateTargetHint, Action.TargetHint.OnUpdateTargetHintUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060015B0 RID: 5552 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015B1 RID: 5553 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015B2 RID: 5554 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015B3 RID: 5555 RVA: 0x000370BC File Offset: 0x000352BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.TargetHint>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.TargetHint> e = new FieldUpdateEventArgs<TValue, Action.TargetHint>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000247 RID: 583
		public sealed class UpdateBattleState : IAction, IState
		{
			// Token: 0x17000616 RID: 1558
			// (get) Token: 0x060015B4 RID: 5556 RVA: 0x000370E5 File Offset: 0x000352E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000617 RID: 1559
			// (get) Token: 0x060015B5 RID: 5557 RVA: 0x000370ED File Offset: 0x000352ED
			// (set) Token: 0x060015B6 RID: 5558 RVA: 0x000370F5 File Offset: 0x000352F5
			public Vector<Action> Change { get; set; }

			// Token: 0x060015B7 RID: 5559 RVA: 0x000370FE File Offset: 0x000352FE
			public UpdateBattleState() : this(null)
			{
			}

			// Token: 0x060015B8 RID: 5560 RVA: 0x00037107 File Offset: 0x00035307
			internal UpdateBattleState(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Change = new Vector<Action>(this.Path.GetNested(0U), null);
			}

			// Token: 0x1400011B RID: 283
			// (add) Token: 0x060015B9 RID: 5561 RVA: 0x00037138 File Offset: 0x00035338
			// (remove) Token: 0x060015BA RID: 5562 RVA: 0x0003716C File Offset: 0x0003536C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.UpdateBattleState>> OnChangeUpdate;

			// Token: 0x060015BB RID: 5563 RVA: 0x0003719F File Offset: 0x0003539F
			public static void ClearChangeUpdateHandlers()
			{
				Action.UpdateBattleState.OnChangeUpdate = null;
			}

			// Token: 0x060015BC RID: 5564 RVA: 0x0003719F File Offset: 0x0003539F
			public static void ClearUpdateHandlers()
			{
				Action.UpdateBattleState.OnChangeUpdate = null;
			}

			// Token: 0x060015BD RID: 5565 RVA: 0x000371A7 File Offset: 0x000353A7
			internal static Action.UpdateBattleState Deserialize(IReader reader, Path path = null)
			{
				Action.UpdateBattleState updateBattleState = new Action.UpdateBattleState(path);
				updateBattleState.Replace(reader, false);
				return updateBattleState;
			}

			// Token: 0x060015BE RID: 5566 RVA: 0x000371B8 File Offset: 0x000353B8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060015BF RID: 5567 RVA: 0x000371D8 File Offset: 0x000353D8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Change;
				}
				return null;
			}

			// Token: 0x060015C0 RID: 5568 RVA: 0x000371E5 File Offset: 0x000353E5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Change = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.Change, Action.UpdateBattleState.OnChangeUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060015C1 RID: 5569 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015C2 RID: 5570 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015C3 RID: 5571 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015C4 RID: 5572 RVA: 0x00037220 File Offset: 0x00035420
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.UpdateBattleState>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.UpdateBattleState> e = new FieldUpdateEventArgs<TValue, Action.UpdateBattleState>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000248 RID: 584
		public sealed class UpdateKeepableCards : IAction, IState
		{
			// Token: 0x17000618 RID: 1560
			// (get) Token: 0x060015C5 RID: 5573 RVA: 0x00037249 File Offset: 0x00035449
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000619 RID: 1561
			// (get) Token: 0x060015C6 RID: 5574 RVA: 0x00037251 File Offset: 0x00035451
			// (set) Token: 0x060015C7 RID: 5575 RVA: 0x00037259 File Offset: 0x00035459
			public uint PlayerIndex { get; set; }

			// Token: 0x1700061A RID: 1562
			// (get) Token: 0x060015C8 RID: 5576 RVA: 0x00037262 File Offset: 0x00035462
			// (set) Token: 0x060015C9 RID: 5577 RVA: 0x0003726A File Offset: 0x0003546A
			public byte Value { get; set; }

			// Token: 0x1700061B RID: 1563
			// (get) Token: 0x060015CA RID: 5578 RVA: 0x00037273 File Offset: 0x00035473
			// (set) Token: 0x060015CB RID: 5579 RVA: 0x0003727B File Offset: 0x0003547B
			public Vector<Action> Change { get; set; }

			// Token: 0x060015CC RID: 5580 RVA: 0x00037284 File Offset: 0x00035484
			public UpdateKeepableCards() : this(null)
			{
			}

			// Token: 0x060015CD RID: 5581 RVA: 0x0003728D File Offset: 0x0003548D
			internal UpdateKeepableCards(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Change = new Vector<Action>(this.Path.GetNested(2U), null);
			}

			// Token: 0x1400011C RID: 284
			// (add) Token: 0x060015CE RID: 5582 RVA: 0x000372C0 File Offset: 0x000354C0
			// (remove) Token: 0x060015CF RID: 5583 RVA: 0x000372F4 File Offset: 0x000354F4
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.UpdateKeepableCards>> OnPlayerIndexUpdate;

			// Token: 0x1400011D RID: 285
			// (add) Token: 0x060015D0 RID: 5584 RVA: 0x00037328 File Offset: 0x00035528
			// (remove) Token: 0x060015D1 RID: 5585 RVA: 0x0003735C File Offset: 0x0003555C
			public static event EventHandler<FieldUpdateEventArgs<byte, Action.UpdateKeepableCards>> OnValueUpdate;

			// Token: 0x1400011E RID: 286
			// (add) Token: 0x060015D2 RID: 5586 RVA: 0x00037390 File Offset: 0x00035590
			// (remove) Token: 0x060015D3 RID: 5587 RVA: 0x000373C4 File Offset: 0x000355C4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.UpdateKeepableCards>> OnChangeUpdate;

			// Token: 0x060015D4 RID: 5588 RVA: 0x000373F7 File Offset: 0x000355F7
			public static void ClearPlayerIndexUpdateHandlers()
			{
				Action.UpdateKeepableCards.OnPlayerIndexUpdate = null;
			}

			// Token: 0x060015D5 RID: 5589 RVA: 0x000373FF File Offset: 0x000355FF
			public static void ClearValueUpdateHandlers()
			{
				Action.UpdateKeepableCards.OnValueUpdate = null;
			}

			// Token: 0x060015D6 RID: 5590 RVA: 0x00037407 File Offset: 0x00035607
			public static void ClearChangeUpdateHandlers()
			{
				Action.UpdateKeepableCards.OnChangeUpdate = null;
			}

			// Token: 0x060015D7 RID: 5591 RVA: 0x0003740F File Offset: 0x0003560F
			public static void ClearUpdateHandlers()
			{
				Action.UpdateKeepableCards.OnPlayerIndexUpdate = null;
				Action.UpdateKeepableCards.OnValueUpdate = null;
				Action.UpdateKeepableCards.OnChangeUpdate = null;
			}

			// Token: 0x060015D8 RID: 5592 RVA: 0x00037423 File Offset: 0x00035623
			internal static Action.UpdateKeepableCards Deserialize(IReader reader, Path path = null)
			{
				Action.UpdateKeepableCards updateKeepableCards = new Action.UpdateKeepableCards(path);
				updateKeepableCards.Replace(reader, false);
				return updateKeepableCards;
			}

			// Token: 0x060015D9 RID: 5593 RVA: 0x00037434 File Offset: 0x00035634
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Varint);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x060015DA RID: 5594 RVA: 0x00037473 File Offset: 0x00035673
			public IState GetNested(uint tag)
			{
				if (tag == 2U)
				{
					return this.Change;
				}
				return null;
			}

			// Token: 0x060015DB RID: 5595 RVA: 0x00037484 File Offset: 0x00035684
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.PlayerIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.PlayerIndex, Action.UpdateKeepableCards.OnPlayerIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.Value = this.MaybeNotify<byte>(1U, reader.ReadByte(), this.Value, Action.UpdateKeepableCards.OnValueUpdate, shouldNotify);
					return;
				case 2U:
					this.Change = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.Change, Action.UpdateKeepableCards.OnChangeUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060015DC RID: 5596 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015DD RID: 5597 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015DE RID: 5598 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015DF RID: 5599 RVA: 0x0003751C File Offset: 0x0003571C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.UpdateKeepableCards>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.UpdateKeepableCards> e = new FieldUpdateEventArgs<TValue, Action.UpdateKeepableCards>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000249 RID: 585
		public sealed class ExecuteAbility : IAction, IState
		{
			// Token: 0x1700061C RID: 1564
			// (get) Token: 0x060015E0 RID: 5600 RVA: 0x00037545 File Offset: 0x00035745
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x1700061D RID: 1565
			// (get) Token: 0x060015E1 RID: 5601 RVA: 0x0003754D File Offset: 0x0003574D
			// (set) Token: 0x060015E2 RID: 5602 RVA: 0x00037555 File Offset: 0x00035755
			public Vector<Action> BeforeExecuteAbility { get; set; }

			// Token: 0x1700061E RID: 1566
			// (get) Token: 0x060015E3 RID: 5603 RVA: 0x0003755E File Offset: 0x0003575E
			// (set) Token: 0x060015E4 RID: 5604 RVA: 0x00037566 File Offset: 0x00035766
			public Vector<Action> TheExecuteAbility { get; set; }

			// Token: 0x1700061F RID: 1567
			// (get) Token: 0x060015E5 RID: 5605 RVA: 0x0003756F File Offset: 0x0003576F
			// (set) Token: 0x060015E6 RID: 5606 RVA: 0x00037577 File Offset: 0x00035777
			public Vector<Action> AfterExecuteAbility { get; set; }

			// Token: 0x060015E7 RID: 5607 RVA: 0x00037580 File Offset: 0x00035780
			public ExecuteAbility() : this(null)
			{
			}

			// Token: 0x060015E8 RID: 5608 RVA: 0x0003758C File Offset: 0x0003578C
			internal ExecuteAbility(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeExecuteAbility = new Vector<Action>(this.Path.GetNested(0U), null);
				this.TheExecuteAbility = new Vector<Action>(this.Path.GetNested(1U), null);
				this.AfterExecuteAbility = new Vector<Action>(this.Path.GetNested(2U), null);
			}

			// Token: 0x1400011F RID: 287
			// (add) Token: 0x060015E9 RID: 5609 RVA: 0x000375F8 File Offset: 0x000357F8
			// (remove) Token: 0x060015EA RID: 5610 RVA: 0x0003762C File Offset: 0x0003582C
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ExecuteAbility>> OnBeforeExecuteAbilityUpdate;

			// Token: 0x14000120 RID: 288
			// (add) Token: 0x060015EB RID: 5611 RVA: 0x00037660 File Offset: 0x00035860
			// (remove) Token: 0x060015EC RID: 5612 RVA: 0x00037694 File Offset: 0x00035894
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ExecuteAbility>> OnTheExecuteAbilityUpdate;

			// Token: 0x14000121 RID: 289
			// (add) Token: 0x060015ED RID: 5613 RVA: 0x000376C8 File Offset: 0x000358C8
			// (remove) Token: 0x060015EE RID: 5614 RVA: 0x000376FC File Offset: 0x000358FC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.ExecuteAbility>> OnAfterExecuteAbilityUpdate;

			// Token: 0x060015EF RID: 5615 RVA: 0x0003772F File Offset: 0x0003592F
			public static void ClearBeforeExecuteAbilityUpdateHandlers()
			{
				Action.ExecuteAbility.OnBeforeExecuteAbilityUpdate = null;
			}

			// Token: 0x060015F0 RID: 5616 RVA: 0x00037737 File Offset: 0x00035937
			public static void ClearTheExecuteAbilityUpdateHandlers()
			{
				Action.ExecuteAbility.OnTheExecuteAbilityUpdate = null;
			}

			// Token: 0x060015F1 RID: 5617 RVA: 0x0003773F File Offset: 0x0003593F
			public static void ClearAfterExecuteAbilityUpdateHandlers()
			{
				Action.ExecuteAbility.OnAfterExecuteAbilityUpdate = null;
			}

			// Token: 0x060015F2 RID: 5618 RVA: 0x00037747 File Offset: 0x00035947
			public static void ClearUpdateHandlers()
			{
				Action.ExecuteAbility.OnBeforeExecuteAbilityUpdate = null;
				Action.ExecuteAbility.OnTheExecuteAbilityUpdate = null;
				Action.ExecuteAbility.OnAfterExecuteAbilityUpdate = null;
			}

			// Token: 0x060015F3 RID: 5619 RVA: 0x0003775B File Offset: 0x0003595B
			internal static Action.ExecuteAbility Deserialize(IReader reader, Path path = null)
			{
				Action.ExecuteAbility executeAbility = new Action.ExecuteAbility(path);
				executeAbility.Replace(reader, false);
				return executeAbility;
			}

			// Token: 0x060015F4 RID: 5620 RVA: 0x0003776C File Offset: 0x0003596C
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x060015F5 RID: 5621 RVA: 0x000377AB File Offset: 0x000359AB
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.BeforeExecuteAbility;
				case 1U:
					return this.TheExecuteAbility;
				case 2U:
					return this.AfterExecuteAbility;
				default:
					return null;
				}
			}

			// Token: 0x060015F6 RID: 5622 RVA: 0x000377D8 File Offset: 0x000359D8
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.BeforeExecuteAbility = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.BeforeExecuteAbility, Action.ExecuteAbility.OnBeforeExecuteAbilityUpdate, shouldNotify);
					return;
				case 1U:
					this.TheExecuteAbility = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.TheExecuteAbility, Action.ExecuteAbility.OnTheExecuteAbilityUpdate, shouldNotify);
					return;
				case 2U:
					this.AfterExecuteAbility = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.AfterExecuteAbility, Action.ExecuteAbility.OnAfterExecuteAbilityUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060015F7 RID: 5623 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015F8 RID: 5624 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015F9 RID: 5625 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060015FA RID: 5626 RVA: 0x0003788C File Offset: 0x00035A8C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.ExecuteAbility>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.ExecuteAbility> e = new FieldUpdateEventArgs<TValue, Action.ExecuteAbility>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200024A RID: 586
		public sealed class UpdateMaxHp : IAction, IState
		{
			// Token: 0x17000620 RID: 1568
			// (get) Token: 0x060015FB RID: 5627 RVA: 0x000378B5 File Offset: 0x00035AB5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000621 RID: 1569
			// (get) Token: 0x060015FC RID: 5628 RVA: 0x000378BD File Offset: 0x00035ABD
			// (set) Token: 0x060015FD RID: 5629 RVA: 0x000378C5 File Offset: 0x00035AC5
			public Option<uint> SourceFighterIndex { get; set; }

			// Token: 0x17000622 RID: 1570
			// (get) Token: 0x060015FE RID: 5630 RVA: 0x000378CE File Offset: 0x00035ACE
			// (set) Token: 0x060015FF RID: 5631 RVA: 0x000378D6 File Offset: 0x00035AD6
			public Option<uint> SourceCardId { get; set; }

			// Token: 0x17000623 RID: 1571
			// (get) Token: 0x06001600 RID: 5632 RVA: 0x000378DF File Offset: 0x00035ADF
			// (set) Token: 0x06001601 RID: 5633 RVA: 0x000378E7 File Offset: 0x00035AE7
			public Option<uint> SourceStatusId { get; set; }

			// Token: 0x17000624 RID: 1572
			// (get) Token: 0x06001602 RID: 5634 RVA: 0x000378F0 File Offset: 0x00035AF0
			// (set) Token: 0x06001603 RID: 5635 RVA: 0x000378F8 File Offset: 0x00035AF8
			public uint TargetFighterIndex { get; set; }

			// Token: 0x17000625 RID: 1573
			// (get) Token: 0x06001604 RID: 5636 RVA: 0x00037901 File Offset: 0x00035B01
			// (set) Token: 0x06001605 RID: 5637 RVA: 0x00037909 File Offset: 0x00035B09
			public Vector<Action> BeforeUpdateMaxHp { get; set; }

			// Token: 0x17000626 RID: 1574
			// (get) Token: 0x06001606 RID: 5638 RVA: 0x00037912 File Offset: 0x00035B12
			// (set) Token: 0x06001607 RID: 5639 RVA: 0x0003791A File Offset: 0x00035B1A
			public bool IsBlocked { get; set; }

			// Token: 0x17000627 RID: 1575
			// (get) Token: 0x06001608 RID: 5640 RVA: 0x00037923 File Offset: 0x00035B23
			// (set) Token: 0x06001609 RID: 5641 RVA: 0x0003792B File Offset: 0x00035B2B
			public Vector<Action> TheUpdateMaxHp { get; set; }

			// Token: 0x17000628 RID: 1576
			// (get) Token: 0x0600160A RID: 5642 RVA: 0x00037934 File Offset: 0x00035B34
			// (set) Token: 0x0600160B RID: 5643 RVA: 0x0003793C File Offset: 0x00035B3C
			public Vector<Action> AfterUpdateMaxHp { get; set; }

			// Token: 0x17000629 RID: 1577
			// (get) Token: 0x0600160C RID: 5644 RVA: 0x00037945 File Offset: 0x00035B45
			// (set) Token: 0x0600160D RID: 5645 RVA: 0x0003794D File Offset: 0x00035B4D
			public Vector<Action> AfterDeathExecution { get; set; }

			// Token: 0x0600160E RID: 5646 RVA: 0x00037956 File Offset: 0x00035B56
			public UpdateMaxHp() : this(null)
			{
			}

			// Token: 0x0600160F RID: 5647 RVA: 0x00037960 File Offset: 0x00035B60
			internal UpdateMaxHp(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.SourceFighterIndex = new Option<uint>(this.Path.GetNested(0U));
				this.SourceCardId = new Option<uint>(this.Path.GetNested(1U));
				this.SourceStatusId = new Option<uint>(this.Path.GetNested(2U));
				this.BeforeUpdateMaxHp = new Vector<Action>(this.Path.GetNested(5U), null);
				this.TheUpdateMaxHp = new Vector<Action>(this.Path.GetNested(7U), null);
				this.AfterUpdateMaxHp = new Vector<Action>(this.Path.GetNested(9U), null);
				this.AfterDeathExecution = new Vector<Action>(this.Path.GetNested(10U), null);
			}

			// Token: 0x14000122 RID: 290
			// (add) Token: 0x06001610 RID: 5648 RVA: 0x00037A2C File Offset: 0x00035C2C
			// (remove) Token: 0x06001611 RID: 5649 RVA: 0x00037A60 File Offset: 0x00035C60
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.UpdateMaxHp>> OnSourceFighterIndexUpdate;

			// Token: 0x14000123 RID: 291
			// (add) Token: 0x06001612 RID: 5650 RVA: 0x00037A94 File Offset: 0x00035C94
			// (remove) Token: 0x06001613 RID: 5651 RVA: 0x00037AC8 File Offset: 0x00035CC8
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.UpdateMaxHp>> OnSourceCardIdUpdate;

			// Token: 0x14000124 RID: 292
			// (add) Token: 0x06001614 RID: 5652 RVA: 0x00037AFC File Offset: 0x00035CFC
			// (remove) Token: 0x06001615 RID: 5653 RVA: 0x00037B30 File Offset: 0x00035D30
			public static event EventHandler<FieldUpdateEventArgs<Option<uint>, Action.UpdateMaxHp>> OnSourceStatusIdUpdate;

			// Token: 0x14000125 RID: 293
			// (add) Token: 0x06001616 RID: 5654 RVA: 0x00037B64 File Offset: 0x00035D64
			// (remove) Token: 0x06001617 RID: 5655 RVA: 0x00037B98 File Offset: 0x00035D98
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.UpdateMaxHp>> OnTargetFighterIndexUpdate;

			// Token: 0x14000126 RID: 294
			// (add) Token: 0x06001618 RID: 5656 RVA: 0x00037BCC File Offset: 0x00035DCC
			// (remove) Token: 0x06001619 RID: 5657 RVA: 0x00037C00 File Offset: 0x00035E00
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.UpdateMaxHp>> OnBeforeUpdateMaxHpUpdate;

			// Token: 0x14000127 RID: 295
			// (add) Token: 0x0600161A RID: 5658 RVA: 0x00037C34 File Offset: 0x00035E34
			// (remove) Token: 0x0600161B RID: 5659 RVA: 0x00037C68 File Offset: 0x00035E68
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.UpdateMaxHp>> OnIsBlockedUpdate;

			// Token: 0x14000128 RID: 296
			// (add) Token: 0x0600161C RID: 5660 RVA: 0x00037C9C File Offset: 0x00035E9C
			// (remove) Token: 0x0600161D RID: 5661 RVA: 0x00037CD0 File Offset: 0x00035ED0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.UpdateMaxHp>> OnTheUpdateMaxHpUpdate;

			// Token: 0x14000129 RID: 297
			// (add) Token: 0x0600161E RID: 5662 RVA: 0x00037D04 File Offset: 0x00035F04
			// (remove) Token: 0x0600161F RID: 5663 RVA: 0x00037D38 File Offset: 0x00035F38
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.UpdateMaxHp>> OnAfterUpdateMaxHpUpdate;

			// Token: 0x1400012A RID: 298
			// (add) Token: 0x06001620 RID: 5664 RVA: 0x00037D6C File Offset: 0x00035F6C
			// (remove) Token: 0x06001621 RID: 5665 RVA: 0x00037DA0 File Offset: 0x00035FA0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.UpdateMaxHp>> OnAfterDeathExecutionUpdate;

			// Token: 0x06001622 RID: 5666 RVA: 0x00037DD3 File Offset: 0x00035FD3
			public static void ClearSourceFighterIndexUpdateHandlers()
			{
				Action.UpdateMaxHp.OnSourceFighterIndexUpdate = null;
			}

			// Token: 0x06001623 RID: 5667 RVA: 0x00037DDB File Offset: 0x00035FDB
			public static void ClearSourceCardIdUpdateHandlers()
			{
				Action.UpdateMaxHp.OnSourceCardIdUpdate = null;
			}

			// Token: 0x06001624 RID: 5668 RVA: 0x00037DE3 File Offset: 0x00035FE3
			public static void ClearSourceStatusIdUpdateHandlers()
			{
				Action.UpdateMaxHp.OnSourceStatusIdUpdate = null;
			}

			// Token: 0x06001625 RID: 5669 RVA: 0x00037DEB File Offset: 0x00035FEB
			public static void ClearTargetFighterIndexUpdateHandlers()
			{
				Action.UpdateMaxHp.OnTargetFighterIndexUpdate = null;
			}

			// Token: 0x06001626 RID: 5670 RVA: 0x00037DF3 File Offset: 0x00035FF3
			public static void ClearBeforeUpdateMaxHpUpdateHandlers()
			{
				Action.UpdateMaxHp.OnBeforeUpdateMaxHpUpdate = null;
			}

			// Token: 0x06001627 RID: 5671 RVA: 0x00037DFB File Offset: 0x00035FFB
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.UpdateMaxHp.OnIsBlockedUpdate = null;
			}

			// Token: 0x06001628 RID: 5672 RVA: 0x00037E03 File Offset: 0x00036003
			public static void ClearTheUpdateMaxHpUpdateHandlers()
			{
				Action.UpdateMaxHp.OnTheUpdateMaxHpUpdate = null;
			}

			// Token: 0x06001629 RID: 5673 RVA: 0x00037E0B File Offset: 0x0003600B
			public static void ClearAfterUpdateMaxHpUpdateHandlers()
			{
				Action.UpdateMaxHp.OnAfterUpdateMaxHpUpdate = null;
			}

			// Token: 0x0600162A RID: 5674 RVA: 0x00037E13 File Offset: 0x00036013
			public static void ClearAfterDeathExecutionUpdateHandlers()
			{
				Action.UpdateMaxHp.OnAfterDeathExecutionUpdate = null;
			}

			// Token: 0x0600162B RID: 5675 RVA: 0x00037E1B File Offset: 0x0003601B
			public static void ClearUpdateHandlers()
			{
				Action.UpdateMaxHp.OnSourceFighterIndexUpdate = null;
				Action.UpdateMaxHp.OnSourceCardIdUpdate = null;
				Action.UpdateMaxHp.OnSourceStatusIdUpdate = null;
				Action.UpdateMaxHp.OnTargetFighterIndexUpdate = null;
				Action.UpdateMaxHp.OnBeforeUpdateMaxHpUpdate = null;
				Action.UpdateMaxHp.OnIsBlockedUpdate = null;
				Action.UpdateMaxHp.OnTheUpdateMaxHpUpdate = null;
				Action.UpdateMaxHp.OnAfterUpdateMaxHpUpdate = null;
				Action.UpdateMaxHp.OnAfterDeathExecutionUpdate = null;
			}

			// Token: 0x0600162C RID: 5676 RVA: 0x00037E53 File Offset: 0x00036053
			internal static Action.UpdateMaxHp Deserialize(IReader reader, Path path = null)
			{
				Action.UpdateMaxHp updateMaxHp = new Action.UpdateMaxHp(path);
				updateMaxHp.Replace(reader, false);
				return updateMaxHp;
			}

			// Token: 0x0600162D RID: 5677 RVA: 0x00037E64 File Offset: 0x00036064
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Sized);
				case 2U:
					return new WireType?(WireType.Sized);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				case 6U:
					return new WireType?(WireType.Varint);
				case 7U:
					return new WireType?(WireType.Sized);
				case 9U:
					return new WireType?(WireType.Sized);
				case 10U:
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x0600162E RID: 5678 RVA: 0x00037EF0 File Offset: 0x000360F0
			public IState GetNested(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return this.SourceFighterIndex;
				case 1U:
					return this.SourceCardId;
				case 2U:
					return this.SourceStatusId;
				case 5U:
					return this.BeforeUpdateMaxHp;
				case 7U:
					return this.TheUpdateMaxHp;
				case 9U:
					return this.AfterUpdateMaxHp;
				case 10U:
					return this.AfterDeathExecution;
				}
				return null;
			}

			// Token: 0x0600162F RID: 5679 RVA: 0x00037F64 File Offset: 0x00036164
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.SourceFighterIndex = this.MaybeNotify<Option<uint>>(0U, Option<uint>.Deserialize(reader, this.Path.GetNested(0U)), this.SourceFighterIndex, Action.UpdateMaxHp.OnSourceFighterIndexUpdate, shouldNotify);
					return;
				case 1U:
					this.SourceCardId = this.MaybeNotify<Option<uint>>(1U, Option<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.SourceCardId, Action.UpdateMaxHp.OnSourceCardIdUpdate, shouldNotify);
					return;
				case 2U:
					this.SourceStatusId = this.MaybeNotify<Option<uint>>(2U, Option<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.SourceStatusId, Action.UpdateMaxHp.OnSourceStatusIdUpdate, shouldNotify);
					return;
				case 4U:
					this.TargetFighterIndex = this.MaybeNotify<uint>(4U, reader.ReadUInt32(), this.TargetFighterIndex, Action.UpdateMaxHp.OnTargetFighterIndexUpdate, shouldNotify);
					return;
				case 5U:
					this.BeforeUpdateMaxHp = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.BeforeUpdateMaxHp, Action.UpdateMaxHp.OnBeforeUpdateMaxHpUpdate, shouldNotify);
					return;
				case 6U:
					this.IsBlocked = this.MaybeNotify<bool>(6U, reader.ReadBoolean(), this.IsBlocked, Action.UpdateMaxHp.OnIsBlockedUpdate, shouldNotify);
					return;
				case 7U:
					this.TheUpdateMaxHp = this.MaybeNotify<Vector<Action>>(7U, Vector<Action>.Deserialize(reader, this.Path.GetNested(7U)), this.TheUpdateMaxHp, Action.UpdateMaxHp.OnTheUpdateMaxHpUpdate, shouldNotify);
					return;
				case 9U:
					this.AfterUpdateMaxHp = this.MaybeNotify<Vector<Action>>(9U, Vector<Action>.Deserialize(reader, this.Path.GetNested(9U)), this.AfterUpdateMaxHp, Action.UpdateMaxHp.OnAfterUpdateMaxHpUpdate, shouldNotify);
					return;
				case 10U:
					this.AfterDeathExecution = this.MaybeNotify<Vector<Action>>(10U, Vector<Action>.Deserialize(reader, this.Path.GetNested(10U)), this.AfterDeathExecution, Action.UpdateMaxHp.OnAfterDeathExecutionUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001630 RID: 5680 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001631 RID: 5681 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001632 RID: 5682 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001633 RID: 5683 RVA: 0x00038130 File Offset: 0x00036330
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.UpdateMaxHp>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.UpdateMaxHp> e = new FieldUpdateEventArgs<TValue, Action.UpdateMaxHp>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200024B RID: 587
		public sealed class CommonChange : IAction, IState
		{
			// Token: 0x1700062A RID: 1578
			// (get) Token: 0x06001634 RID: 5684 RVA: 0x00038159 File Offset: 0x00036359
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x1700062B RID: 1579
			// (get) Token: 0x06001635 RID: 5685 RVA: 0x00038161 File Offset: 0x00036361
			// (set) Token: 0x06001636 RID: 5686 RVA: 0x00038169 File Offset: 0x00036369
			public Vector<Action> Change { get; set; }

			// Token: 0x06001637 RID: 5687 RVA: 0x00038172 File Offset: 0x00036372
			public CommonChange() : this(null)
			{
			}

			// Token: 0x06001638 RID: 5688 RVA: 0x0003817B File Offset: 0x0003637B
			internal CommonChange(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Change = new Vector<Action>(this.Path.GetNested(0U), null);
			}

			// Token: 0x1400012B RID: 299
			// (add) Token: 0x06001639 RID: 5689 RVA: 0x000381AC File Offset: 0x000363AC
			// (remove) Token: 0x0600163A RID: 5690 RVA: 0x000381E0 File Offset: 0x000363E0
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.CommonChange>> OnChangeUpdate;

			// Token: 0x0600163B RID: 5691 RVA: 0x00038213 File Offset: 0x00036413
			public static void ClearChangeUpdateHandlers()
			{
				Action.CommonChange.OnChangeUpdate = null;
			}

			// Token: 0x0600163C RID: 5692 RVA: 0x00038213 File Offset: 0x00036413
			public static void ClearUpdateHandlers()
			{
				Action.CommonChange.OnChangeUpdate = null;
			}

			// Token: 0x0600163D RID: 5693 RVA: 0x0003821B File Offset: 0x0003641B
			internal static Action.CommonChange Deserialize(IReader reader, Path path = null)
			{
				Action.CommonChange commonChange = new Action.CommonChange(path);
				commonChange.Replace(reader, false);
				return commonChange;
			}

			// Token: 0x0600163E RID: 5694 RVA: 0x0003822C File Offset: 0x0003642C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x0600163F RID: 5695 RVA: 0x0003824C File Offset: 0x0003644C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Change;
				}
				return null;
			}

			// Token: 0x06001640 RID: 5696 RVA: 0x00038259 File Offset: 0x00036459
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Change = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.Change, Action.CommonChange.OnChangeUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001641 RID: 5697 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001642 RID: 5698 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001643 RID: 5699 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001644 RID: 5700 RVA: 0x00038294 File Offset: 0x00036494
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.CommonChange>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.CommonChange> e = new FieldUpdateEventArgs<TValue, Action.CommonChange>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200024C RID: 588
		public sealed class SwapFighter : IAction, IState
		{
			// Token: 0x1700062C RID: 1580
			// (get) Token: 0x06001645 RID: 5701 RVA: 0x000382BD File Offset: 0x000364BD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x1700062D RID: 1581
			// (get) Token: 0x06001646 RID: 5702 RVA: 0x000382C5 File Offset: 0x000364C5
			// (set) Token: 0x06001647 RID: 5703 RVA: 0x000382CD File Offset: 0x000364CD
			public Vector<Action> BeforeSwapFighter { get; set; }

			// Token: 0x1700062E RID: 1582
			// (get) Token: 0x06001648 RID: 5704 RVA: 0x000382D6 File Offset: 0x000364D6
			// (set) Token: 0x06001649 RID: 5705 RVA: 0x000382DE File Offset: 0x000364DE
			public bool IsBlocked { get; set; }

			// Token: 0x1700062F RID: 1583
			// (get) Token: 0x0600164A RID: 5706 RVA: 0x000382E7 File Offset: 0x000364E7
			// (set) Token: 0x0600164B RID: 5707 RVA: 0x000382EF File Offset: 0x000364EF
			public Vector<Action> TheSwapFighter { get; set; }

			// Token: 0x17000630 RID: 1584
			// (get) Token: 0x0600164C RID: 5708 RVA: 0x000382F8 File Offset: 0x000364F8
			// (set) Token: 0x0600164D RID: 5709 RVA: 0x00038300 File Offset: 0x00036500
			public uint FighterIndex { get; set; }

			// Token: 0x17000631 RID: 1585
			// (get) Token: 0x0600164E RID: 5710 RVA: 0x00038309 File Offset: 0x00036509
			// (set) Token: 0x0600164F RID: 5711 RVA: 0x00038311 File Offset: 0x00036511
			public byte DestinationIndex { get; set; }

			// Token: 0x17000632 RID: 1586
			// (get) Token: 0x06001650 RID: 5712 RVA: 0x0003831A File Offset: 0x0003651A
			// (set) Token: 0x06001651 RID: 5713 RVA: 0x00038322 File Offset: 0x00036522
			public Vector<Action> AfterSwapFighter { get; set; }

			// Token: 0x06001652 RID: 5714 RVA: 0x0003832B File Offset: 0x0003652B
			public SwapFighter() : this(null)
			{
			}

			// Token: 0x06001653 RID: 5715 RVA: 0x00038334 File Offset: 0x00036534
			internal SwapFighter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.BeforeSwapFighter = new Vector<Action>(this.Path.GetNested(0U), null);
				this.TheSwapFighter = new Vector<Action>(this.Path.GetNested(2U), null);
				this.AfterSwapFighter = new Vector<Action>(this.Path.GetNested(5U), null);
			}

			// Token: 0x1400012C RID: 300
			// (add) Token: 0x06001654 RID: 5716 RVA: 0x000383A0 File Offset: 0x000365A0
			// (remove) Token: 0x06001655 RID: 5717 RVA: 0x000383D4 File Offset: 0x000365D4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.SwapFighter>> OnBeforeSwapFighterUpdate;

			// Token: 0x1400012D RID: 301
			// (add) Token: 0x06001656 RID: 5718 RVA: 0x00038408 File Offset: 0x00036608
			// (remove) Token: 0x06001657 RID: 5719 RVA: 0x0003843C File Offset: 0x0003663C
			public static event EventHandler<FieldUpdateEventArgs<bool, Action.SwapFighter>> OnIsBlockedUpdate;

			// Token: 0x1400012E RID: 302
			// (add) Token: 0x06001658 RID: 5720 RVA: 0x00038470 File Offset: 0x00036670
			// (remove) Token: 0x06001659 RID: 5721 RVA: 0x000384A4 File Offset: 0x000366A4
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.SwapFighter>> OnTheSwapFighterUpdate;

			// Token: 0x1400012F RID: 303
			// (add) Token: 0x0600165A RID: 5722 RVA: 0x000384D8 File Offset: 0x000366D8
			// (remove) Token: 0x0600165B RID: 5723 RVA: 0x0003850C File Offset: 0x0003670C
			public static event EventHandler<FieldUpdateEventArgs<uint, Action.SwapFighter>> OnFighterIndexUpdate;

			// Token: 0x14000130 RID: 304
			// (add) Token: 0x0600165C RID: 5724 RVA: 0x00038540 File Offset: 0x00036740
			// (remove) Token: 0x0600165D RID: 5725 RVA: 0x00038574 File Offset: 0x00036774
			public static event EventHandler<FieldUpdateEventArgs<byte, Action.SwapFighter>> OnDestinationIndexUpdate;

			// Token: 0x14000131 RID: 305
			// (add) Token: 0x0600165E RID: 5726 RVA: 0x000385A8 File Offset: 0x000367A8
			// (remove) Token: 0x0600165F RID: 5727 RVA: 0x000385DC File Offset: 0x000367DC
			public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Action.SwapFighter>> OnAfterSwapFighterUpdate;

			// Token: 0x06001660 RID: 5728 RVA: 0x0003860F File Offset: 0x0003680F
			public static void ClearBeforeSwapFighterUpdateHandlers()
			{
				Action.SwapFighter.OnBeforeSwapFighterUpdate = null;
			}

			// Token: 0x06001661 RID: 5729 RVA: 0x00038617 File Offset: 0x00036817
			public static void ClearIsBlockedUpdateHandlers()
			{
				Action.SwapFighter.OnIsBlockedUpdate = null;
			}

			// Token: 0x06001662 RID: 5730 RVA: 0x0003861F File Offset: 0x0003681F
			public static void ClearTheSwapFighterUpdateHandlers()
			{
				Action.SwapFighter.OnTheSwapFighterUpdate = null;
			}

			// Token: 0x06001663 RID: 5731 RVA: 0x00038627 File Offset: 0x00036827
			public static void ClearFighterIndexUpdateHandlers()
			{
				Action.SwapFighter.OnFighterIndexUpdate = null;
			}

			// Token: 0x06001664 RID: 5732 RVA: 0x0003862F File Offset: 0x0003682F
			public static void ClearDestinationIndexUpdateHandlers()
			{
				Action.SwapFighter.OnDestinationIndexUpdate = null;
			}

			// Token: 0x06001665 RID: 5733 RVA: 0x00038637 File Offset: 0x00036837
			public static void ClearAfterSwapFighterUpdateHandlers()
			{
				Action.SwapFighter.OnAfterSwapFighterUpdate = null;
			}

			// Token: 0x06001666 RID: 5734 RVA: 0x0003863F File Offset: 0x0003683F
			public static void ClearUpdateHandlers()
			{
				Action.SwapFighter.OnBeforeSwapFighterUpdate = null;
				Action.SwapFighter.OnIsBlockedUpdate = null;
				Action.SwapFighter.OnTheSwapFighterUpdate = null;
				Action.SwapFighter.OnFighterIndexUpdate = null;
				Action.SwapFighter.OnDestinationIndexUpdate = null;
				Action.SwapFighter.OnAfterSwapFighterUpdate = null;
			}

			// Token: 0x06001667 RID: 5735 RVA: 0x00038665 File Offset: 0x00036865
			internal static Action.SwapFighter Deserialize(IReader reader, Path path = null)
			{
				Action.SwapFighter swapFighter = new Action.SwapFighter(path);
				swapFighter.Replace(reader, false);
				return swapFighter;
			}

			// Token: 0x06001668 RID: 5736 RVA: 0x00038678 File Offset: 0x00036878
			public WireType? GetWireType(uint tag)
			{
				switch (tag)
				{
				case 0U:
					return new WireType?(WireType.Sized);
				case 1U:
					return new WireType?(WireType.Varint);
				case 2U:
					return new WireType?(WireType.Sized);
				case 3U:
					return new WireType?(WireType.Varint);
				case 4U:
					return new WireType?(WireType.Varint);
				case 5U:
					return new WireType?(WireType.Sized);
				default:
					return null;
				}
			}

			// Token: 0x06001669 RID: 5737 RVA: 0x000386D8 File Offset: 0x000368D8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.BeforeSwapFighter;
				}
				if (tag == 2U)
				{
					return this.TheSwapFighter;
				}
				if (tag != 5U)
				{
					return null;
				}
				return this.AfterSwapFighter;
			}

			// Token: 0x0600166A RID: 5738 RVA: 0x00038700 File Offset: 0x00036900
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.BeforeSwapFighter = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.BeforeSwapFighter, Action.SwapFighter.OnBeforeSwapFighterUpdate, shouldNotify);
					return;
				case 1U:
					this.IsBlocked = this.MaybeNotify<bool>(1U, reader.ReadBoolean(), this.IsBlocked, Action.SwapFighter.OnIsBlockedUpdate, shouldNotify);
					return;
				case 2U:
					this.TheSwapFighter = this.MaybeNotify<Vector<Action>>(2U, Vector<Action>.Deserialize(reader, this.Path.GetNested(2U)), this.TheSwapFighter, Action.SwapFighter.OnTheSwapFighterUpdate, shouldNotify);
					return;
				case 3U:
					this.FighterIndex = this.MaybeNotify<uint>(3U, reader.ReadUInt32(), this.FighterIndex, Action.SwapFighter.OnFighterIndexUpdate, shouldNotify);
					return;
				case 4U:
					this.DestinationIndex = this.MaybeNotify<byte>(4U, reader.ReadByte(), this.DestinationIndex, Action.SwapFighter.OnDestinationIndexUpdate, shouldNotify);
					return;
				case 5U:
					this.AfterSwapFighter = this.MaybeNotify<Vector<Action>>(5U, Vector<Action>.Deserialize(reader, this.Path.GetNested(5U)), this.AfterSwapFighter, Action.SwapFighter.OnAfterSwapFighterUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x0600166B RID: 5739 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600166C RID: 5740 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600166D RID: 5741 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600166E RID: 5742 RVA: 0x00038824 File Offset: 0x00036A24
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Action.SwapFighter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Action.SwapFighter> e = new FieldUpdateEventArgs<TValue, Action.SwapFighter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}
	}
}
