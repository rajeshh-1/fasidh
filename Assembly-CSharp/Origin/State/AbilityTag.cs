using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020003D9 RID: 985
	public sealed class AbilityTag : IEnumState, IState
	{
		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x00058699 File Offset: 0x00056899
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06002E21 RID: 11809 RVA: 0x000586A1 File Offset: 0x000568A1
		// (set) Token: 0x06002E22 RID: 11810 RVA: 0x000586A9 File Offset: 0x000568A9
		public uint Tag { get; set; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06002E23 RID: 11811 RVA: 0x000586B2 File Offset: 0x000568B2
		// (set) Token: 0x06002E24 RID: 11812 RVA: 0x000586BA File Offset: 0x000568BA
		public IState Variant { get; set; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x000586C3 File Offset: 0x000568C3
		[JsonIgnore]
		public AbilityTag.Attack AttackVariant
		{
			get
			{
				return this.Variant as AbilityTag.Attack;
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06002E26 RID: 11814 RVA: 0x000586D0 File Offset: 0x000568D0
		[JsonIgnore]
		public AbilityTag.Skill SkillVariant
		{
			get
			{
				return this.Variant as AbilityTag.Skill;
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06002E27 RID: 11815 RVA: 0x000586DD File Offset: 0x000568DD
		[JsonIgnore]
		public AbilityTag.Secret SecretVariant
		{
			get
			{
				return this.Variant as AbilityTag.Secret;
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x000586EA File Offset: 0x000568EA
		[JsonIgnore]
		public AbilityTag.Power PowerVariant
		{
			get
			{
				return this.Variant as AbilityTag.Power;
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06002E29 RID: 11817 RVA: 0x000586F7 File Offset: 0x000568F7
		[JsonIgnore]
		public AbilityTag.Shield ShieldVariant
		{
			get
			{
				return this.Variant as AbilityTag.Shield;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x00058704 File Offset: 0x00056904
		[JsonIgnore]
		public AbilityTag.Heal HealVariant
		{
			get
			{
				return this.Variant as AbilityTag.Heal;
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06002E2B RID: 11819 RVA: 0x00058711 File Offset: 0x00056911
		[JsonIgnore]
		public AbilityTag.Energy EnergyVariant
		{
			get
			{
				return this.Variant as AbilityTag.Energy;
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x0005871E File Offset: 0x0005691E
		[JsonIgnore]
		public AbilityTag.Multihit MultihitVariant
		{
			get
			{
				return this.Variant as AbilityTag.Multihit;
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06002E2D RID: 11821 RVA: 0x0005872B File Offset: 0x0005692B
		[JsonIgnore]
		public AbilityTag.AoeAttack AoeAttackVariant
		{
			get
			{
				return this.Variant as AbilityTag.AoeAttack;
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06002E2E RID: 11822 RVA: 0x00058738 File Offset: 0x00056938
		[JsonIgnore]
		public AbilityTag.ShieldAttack ShieldAttackVariant
		{
			get
			{
				return this.Variant as AbilityTag.ShieldAttack;
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06002E2F RID: 11823 RVA: 0x00058745 File Offset: 0x00056945
		[JsonIgnore]
		public AbilityTag.Leech LeechVariant
		{
			get
			{
				return this.Variant as AbilityTag.Leech;
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06002E30 RID: 11824 RVA: 0x00058752 File Offset: 0x00056952
		[JsonIgnore]
		public AbilityTag.HpConsume HpConsumeVariant
		{
			get
			{
				return this.Variant as AbilityTag.HpConsume;
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06002E31 RID: 11825 RVA: 0x0005875F File Offset: 0x0005695F
		[JsonIgnore]
		public AbilityTag.ShieldBreaker ShieldBreakerVariant
		{
			get
			{
				return this.Variant as AbilityTag.ShieldBreaker;
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06002E32 RID: 11826 RVA: 0x0005876C File Offset: 0x0005696C
		[JsonIgnore]
		public AbilityTag.Sacrifice SacrificeVariant
		{
			get
			{
				return this.Variant as AbilityTag.Sacrifice;
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06002E33 RID: 11827 RVA: 0x00058779 File Offset: 0x00056979
		[JsonIgnore]
		public AbilityTag.Curse CurseVariant
		{
			get
			{
				return this.Variant as AbilityTag.Curse;
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06002E34 RID: 11828 RVA: 0x00058786 File Offset: 0x00056986
		[JsonIgnore]
		public AbilityTag.Buff BuffVariant
		{
			get
			{
				return this.Variant as AbilityTag.Buff;
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06002E35 RID: 11829 RVA: 0x00058793 File Offset: 0x00056993
		[JsonIgnore]
		public AbilityTag.Debuff DebuffVariant
		{
			get
			{
				return this.Variant as AbilityTag.Debuff;
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06002E36 RID: 11830 RVA: 0x000587A0 File Offset: 0x000569A0
		[JsonIgnore]
		public AbilityTag.Card CardVariant
		{
			get
			{
				return this.Variant as AbilityTag.Card;
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06002E37 RID: 11831 RVA: 0x000587AD File Offset: 0x000569AD
		[JsonIgnore]
		public AbilityTag.Draw DrawVariant
		{
			get
			{
				return this.Variant as AbilityTag.Draw;
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06002E38 RID: 11832 RVA: 0x000587BA File Offset: 0x000569BA
		[JsonIgnore]
		public AbilityTag.Discard DiscardVariant
		{
			get
			{
				return this.Variant as AbilityTag.Discard;
			}
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06002E39 RID: 11833 RVA: 0x000587C7 File Offset: 0x000569C7
		[JsonIgnore]
		public AbilityTag.Summon SummonVariant
		{
			get
			{
				return this.Variant as AbilityTag.Summon;
			}
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06002E3A RID: 11834 RVA: 0x000587D4 File Offset: 0x000569D4
		[JsonIgnore]
		public AbilityTag.NoEffect NoEffectVariant
		{
			get
			{
				return this.Variant as AbilityTag.NoEffect;
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06002E3B RID: 11835 RVA: 0x000587E1 File Offset: 0x000569E1
		[JsonIgnore]
		public AbilityTag.InstantKill InstantKillVariant
		{
			get
			{
				return this.Variant as AbilityTag.InstantKill;
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06002E3C RID: 11836 RVA: 0x000587EE File Offset: 0x000569EE
		[JsonIgnore]
		public AbilityTag.Cleanse CleanseVariant
		{
			get
			{
				return this.Variant as AbilityTag.Cleanse;
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06002E3D RID: 11837 RVA: 0x000587FB File Offset: 0x000569FB
		[JsonIgnore]
		public AbilityTag.Dispel DispelVariant
		{
			get
			{
				return this.Variant as AbilityTag.Dispel;
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06002E3E RID: 11838 RVA: 0x00058808 File Offset: 0x00056A08
		[JsonIgnore]
		public AbilityTag.RetainEffect RetainEffectVariant
		{
			get
			{
				return this.Variant as AbilityTag.RetainEffect;
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06002E3F RID: 11839 RVA: 0x00058815 File Offset: 0x00056A15
		[JsonIgnore]
		public AbilityTag.Counter CounterVariant
		{
			get
			{
				return this.Variant as AbilityTag.Counter;
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06002E40 RID: 11840 RVA: 0x00058822 File Offset: 0x00056A22
		[JsonIgnore]
		public AbilityTag.Block BlockVariant
		{
			get
			{
				return this.Variant as AbilityTag.Block;
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06002E41 RID: 11841 RVA: 0x0005882F File Offset: 0x00056A2F
		[JsonIgnore]
		public AbilityTag.OnDraw OnDrawVariant
		{
			get
			{
				return this.Variant as AbilityTag.OnDraw;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06002E42 RID: 11842 RVA: 0x0005883C File Offset: 0x00056A3C
		[JsonIgnore]
		public AbilityTag.Pure PureVariant
		{
			get
			{
				return this.Variant as AbilityTag.Pure;
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06002E43 RID: 11843 RVA: 0x00058849 File Offset: 0x00056A49
		[JsonIgnore]
		public AbilityTag.BloodAttack BloodAttackVariant
		{
			get
			{
				return this.Variant as AbilityTag.BloodAttack;
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002E44 RID: 11844 RVA: 0x00058856 File Offset: 0x00056A56
		[JsonIgnore]
		public AbilityTag.Swap SwapVariant
		{
			get
			{
				return this.Variant as AbilityTag.Swap;
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002E45 RID: 11845 RVA: 0x00058863 File Offset: 0x00056A63
		[JsonIgnore]
		public AbilityTag.Copy CopyVariant
		{
			get
			{
				return this.Variant as AbilityTag.Copy;
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002E46 RID: 11846 RVA: 0x00058870 File Offset: 0x00056A70
		[JsonIgnore]
		public AbilityTag.Reveal RevealVariant
		{
			get
			{
				return this.Variant as AbilityTag.Reveal;
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06002E47 RID: 11847 RVA: 0x0005887D File Offset: 0x00056A7D
		[JsonIgnore]
		public AbilityTag.Cure CureVariant
		{
			get
			{
				return this.Variant as AbilityTag.Cure;
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06002E48 RID: 11848 RVA: 0x0005888A File Offset: 0x00056A8A
		[JsonIgnore]
		public AbilityTag.Taunt TauntVariant
		{
			get
			{
				return this.Variant as AbilityTag.Taunt;
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06002E49 RID: 11849 RVA: 0x00058897 File Offset: 0x00056A97
		[JsonIgnore]
		public AbilityTag.NonMultihit NonMultihitVariant
		{
			get
			{
				return this.Variant as AbilityTag.NonMultihit;
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06002E4A RID: 11850 RVA: 0x000588A4 File Offset: 0x00056AA4
		[JsonIgnore]
		public AbilityTag.SingleAttack SingleAttackVariant
		{
			get
			{
				return this.Variant as AbilityTag.SingleAttack;
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002E4B RID: 11851 RVA: 0x000588B1 File Offset: 0x00056AB1
		[JsonIgnore]
		public AbilityTag.AttackAbility AttackAbilityVariant
		{
			get
			{
				return this.Variant as AbilityTag.AttackAbility;
			}
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06002E4C RID: 11852 RVA: 0x000588BE File Offset: 0x00056ABE
		[JsonIgnore]
		public AbilityTag.AttackEffect AttackEffectVariant
		{
			get
			{
				return this.Variant as AbilityTag.AttackEffect;
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002E4D RID: 11853 RVA: 0x000588CB File Offset: 0x00056ACB
		[JsonIgnore]
		public AbilityTag.ShieldAbility ShieldAbilityVariant
		{
			get
			{
				return this.Variant as AbilityTag.ShieldAbility;
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002E4E RID: 11854 RVA: 0x000588D8 File Offset: 0x00056AD8
		[JsonIgnore]
		public AbilityTag.ShieldEffect ShieldEffectVariant
		{
			get
			{
				return this.Variant as AbilityTag.ShieldEffect;
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002E4F RID: 11855 RVA: 0x000588E5 File Offset: 0x00056AE5
		[JsonIgnore]
		public AbilityTag.HealAbility HealAbilityVariant
		{
			get
			{
				return this.Variant as AbilityTag.HealAbility;
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002E50 RID: 11856 RVA: 0x000588F2 File Offset: 0x00056AF2
		[JsonIgnore]
		public AbilityTag.HealEffect HealEffectVariant
		{
			get
			{
				return this.Variant as AbilityTag.HealEffect;
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06002E51 RID: 11857 RVA: 0x000588FF File Offset: 0x00056AFF
		[JsonIgnore]
		public AbilityTag.ToolCurse ToolCurseVariant
		{
			get
			{
				return this.Variant as AbilityTag.ToolCurse;
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002E52 RID: 11858 RVA: 0x0005890C File Offset: 0x00056B0C
		[JsonIgnore]
		public AbilityTag.SingleTarget SingleTargetVariant
		{
			get
			{
				return this.Variant as AbilityTag.SingleTarget;
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06002E53 RID: 11859 RVA: 0x00058919 File Offset: 0x00056B19
		[JsonIgnore]
		public AbilityTag.MultiTarget MultiTargetVariant
		{
			get
			{
				return this.Variant as AbilityTag.MultiTarget;
			}
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x00058926 File Offset: 0x00056B26
		public AbilityTag(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x00058930 File Offset: 0x00056B30
		public AbilityTag(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AbilityTag.Attack(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AbilityTag.Skill(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AbilityTag.Secret(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AbilityTag.Power(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AbilityTag.Shield(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AbilityTag.Heal(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AbilityTag.Energy(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new AbilityTag.Multihit(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new AbilityTag.AoeAttack(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new AbilityTag.ShieldAttack(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new AbilityTag.Leech(this.Path.GetNested(10U));
				return;
			case 11U:
				this.Variant = new AbilityTag.HpConsume(this.Path.GetNested(11U));
				return;
			case 12U:
				this.Variant = new AbilityTag.ShieldBreaker(this.Path.GetNested(12U));
				return;
			case 13U:
				this.Variant = new AbilityTag.Sacrifice(this.Path.GetNested(13U));
				return;
			case 14U:
				this.Variant = new AbilityTag.Curse(this.Path.GetNested(14U));
				return;
			case 15U:
				this.Variant = new AbilityTag.Buff(this.Path.GetNested(15U));
				return;
			case 16U:
				this.Variant = new AbilityTag.Debuff(this.Path.GetNested(16U));
				return;
			case 17U:
				this.Variant = new AbilityTag.Card(this.Path.GetNested(17U));
				return;
			case 18U:
				this.Variant = new AbilityTag.Draw(this.Path.GetNested(18U));
				return;
			case 19U:
				this.Variant = new AbilityTag.Discard(this.Path.GetNested(19U));
				return;
			case 20U:
				this.Variant = new AbilityTag.Summon(this.Path.GetNested(20U));
				return;
			case 21U:
				this.Variant = new AbilityTag.NoEffect(this.Path.GetNested(21U));
				return;
			case 22U:
				this.Variant = new AbilityTag.InstantKill(this.Path.GetNested(22U));
				return;
			case 23U:
				this.Variant = new AbilityTag.Cleanse(this.Path.GetNested(23U));
				return;
			case 24U:
				this.Variant = new AbilityTag.Dispel(this.Path.GetNested(24U));
				return;
			case 25U:
				this.Variant = new AbilityTag.RetainEffect(this.Path.GetNested(25U));
				return;
			case 26U:
				this.Variant = new AbilityTag.Counter(this.Path.GetNested(26U));
				return;
			case 27U:
				this.Variant = new AbilityTag.Block(this.Path.GetNested(27U));
				return;
			case 28U:
				this.Variant = new AbilityTag.OnDraw(this.Path.GetNested(28U));
				return;
			case 29U:
				this.Variant = new AbilityTag.Pure(this.Path.GetNested(29U));
				return;
			case 30U:
				this.Variant = new AbilityTag.BloodAttack(this.Path.GetNested(30U));
				return;
			case 31U:
				this.Variant = new AbilityTag.Swap(this.Path.GetNested(31U));
				return;
			case 32U:
				this.Variant = new AbilityTag.Copy(this.Path.GetNested(32U));
				return;
			case 33U:
				this.Variant = new AbilityTag.Reveal(this.Path.GetNested(33U));
				return;
			case 34U:
				this.Variant = new AbilityTag.Cure(this.Path.GetNested(34U));
				return;
			case 35U:
				this.Variant = new AbilityTag.Taunt(this.Path.GetNested(35U));
				return;
			case 36U:
				this.Variant = new AbilityTag.NonMultihit(this.Path.GetNested(36U));
				return;
			case 37U:
				this.Variant = new AbilityTag.SingleAttack(this.Path.GetNested(37U));
				return;
			case 38U:
				this.Variant = new AbilityTag.AttackAbility(this.Path.GetNested(38U));
				return;
			case 39U:
				this.Variant = new AbilityTag.AttackEffect(this.Path.GetNested(39U));
				return;
			case 40U:
				this.Variant = new AbilityTag.ShieldAbility(this.Path.GetNested(40U));
				return;
			case 41U:
				this.Variant = new AbilityTag.ShieldEffect(this.Path.GetNested(41U));
				return;
			case 42U:
				this.Variant = new AbilityTag.HealAbility(this.Path.GetNested(42U));
				return;
			case 43U:
				this.Variant = new AbilityTag.HealEffect(this.Path.GetNested(43U));
				return;
			case 44U:
				this.Variant = new AbilityTag.ToolCurse(this.Path.GetNested(44U));
				return;
			case 45U:
				this.Variant = new AbilityTag.SingleTarget(this.Path.GetNested(45U));
				return;
			case 46U:
				this.Variant = new AbilityTag.MultiTarget(this.Path.GetNested(46U));
				return;
			default:
				this.Variant = new AbilityTag.Attack(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x00058EC6 File Offset: 0x000570C6
		public static AbilityTag NewAttack(Path path = null)
		{
			return new AbilityTag(path, 0U);
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x00058ECF File Offset: 0x000570CF
		public static AbilityTag NewSkill(Path path = null)
		{
			return new AbilityTag(path, 1U);
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x00058ED8 File Offset: 0x000570D8
		public static AbilityTag NewSecret(Path path = null)
		{
			return new AbilityTag(path, 2U);
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x00058EE1 File Offset: 0x000570E1
		public static AbilityTag NewPower(Path path = null)
		{
			return new AbilityTag(path, 3U);
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x00058EEA File Offset: 0x000570EA
		public static AbilityTag NewShield(Path path = null)
		{
			return new AbilityTag(path, 4U);
		}

		// Token: 0x06002E5B RID: 11867 RVA: 0x00058EF3 File Offset: 0x000570F3
		public static AbilityTag NewHeal(Path path = null)
		{
			return new AbilityTag(path, 5U);
		}

		// Token: 0x06002E5C RID: 11868 RVA: 0x00058EFC File Offset: 0x000570FC
		public static AbilityTag NewEnergy(Path path = null)
		{
			return new AbilityTag(path, 6U);
		}

		// Token: 0x06002E5D RID: 11869 RVA: 0x00058F05 File Offset: 0x00057105
		public static AbilityTag NewMultihit(Path path = null)
		{
			return new AbilityTag(path, 7U);
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x00058F0E File Offset: 0x0005710E
		public static AbilityTag NewAoeAttack(Path path = null)
		{
			return new AbilityTag(path, 8U);
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x00058F17 File Offset: 0x00057117
		public static AbilityTag NewShieldAttack(Path path = null)
		{
			return new AbilityTag(path, 9U);
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x00058F21 File Offset: 0x00057121
		public static AbilityTag NewLeech(Path path = null)
		{
			return new AbilityTag(path, 10U);
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x00058F2B File Offset: 0x0005712B
		public static AbilityTag NewHpConsume(Path path = null)
		{
			return new AbilityTag(path, 11U);
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x00058F35 File Offset: 0x00057135
		public static AbilityTag NewShieldBreaker(Path path = null)
		{
			return new AbilityTag(path, 12U);
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x00058F3F File Offset: 0x0005713F
		public static AbilityTag NewSacrifice(Path path = null)
		{
			return new AbilityTag(path, 13U);
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x00058F49 File Offset: 0x00057149
		public static AbilityTag NewCurse(Path path = null)
		{
			return new AbilityTag(path, 14U);
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x00058F53 File Offset: 0x00057153
		public static AbilityTag NewBuff(Path path = null)
		{
			return new AbilityTag(path, 15U);
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x00058F5D File Offset: 0x0005715D
		public static AbilityTag NewDebuff(Path path = null)
		{
			return new AbilityTag(path, 16U);
		}

		// Token: 0x06002E67 RID: 11879 RVA: 0x00058F67 File Offset: 0x00057167
		public static AbilityTag NewCard(Path path = null)
		{
			return new AbilityTag(path, 17U);
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x00058F71 File Offset: 0x00057171
		public static AbilityTag NewDraw(Path path = null)
		{
			return new AbilityTag(path, 18U);
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x00058F7B File Offset: 0x0005717B
		public static AbilityTag NewDiscard(Path path = null)
		{
			return new AbilityTag(path, 19U);
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x00058F85 File Offset: 0x00057185
		public static AbilityTag NewSummon(Path path = null)
		{
			return new AbilityTag(path, 20U);
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x00058F8F File Offset: 0x0005718F
		public static AbilityTag NewNoEffect(Path path = null)
		{
			return new AbilityTag(path, 21U);
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x00058F99 File Offset: 0x00057199
		public static AbilityTag NewInstantKill(Path path = null)
		{
			return new AbilityTag(path, 22U);
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x00058FA3 File Offset: 0x000571A3
		public static AbilityTag NewCleanse(Path path = null)
		{
			return new AbilityTag(path, 23U);
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x00058FAD File Offset: 0x000571AD
		public static AbilityTag NewDispel(Path path = null)
		{
			return new AbilityTag(path, 24U);
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x00058FB7 File Offset: 0x000571B7
		public static AbilityTag NewRetainEffect(Path path = null)
		{
			return new AbilityTag(path, 25U);
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x00058FC1 File Offset: 0x000571C1
		public static AbilityTag NewCounter(Path path = null)
		{
			return new AbilityTag(path, 26U);
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x00058FCB File Offset: 0x000571CB
		public static AbilityTag NewBlock(Path path = null)
		{
			return new AbilityTag(path, 27U);
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x00058FD5 File Offset: 0x000571D5
		public static AbilityTag NewOnDraw(Path path = null)
		{
			return new AbilityTag(path, 28U);
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x00058FDF File Offset: 0x000571DF
		public static AbilityTag NewPure(Path path = null)
		{
			return new AbilityTag(path, 29U);
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x00058FE9 File Offset: 0x000571E9
		public static AbilityTag NewBloodAttack(Path path = null)
		{
			return new AbilityTag(path, 30U);
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x00058FF3 File Offset: 0x000571F3
		public static AbilityTag NewSwap(Path path = null)
		{
			return new AbilityTag(path, 31U);
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x00058FFD File Offset: 0x000571FD
		public static AbilityTag NewCopy(Path path = null)
		{
			return new AbilityTag(path, 32U);
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x00059007 File Offset: 0x00057207
		public static AbilityTag NewReveal(Path path = null)
		{
			return new AbilityTag(path, 33U);
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x00059011 File Offset: 0x00057211
		public static AbilityTag NewCure(Path path = null)
		{
			return new AbilityTag(path, 34U);
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x0005901B File Offset: 0x0005721B
		public static AbilityTag NewTaunt(Path path = null)
		{
			return new AbilityTag(path, 35U);
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x00059025 File Offset: 0x00057225
		public static AbilityTag NewNonMultihit(Path path = null)
		{
			return new AbilityTag(path, 36U);
		}

		// Token: 0x06002E7B RID: 11899 RVA: 0x0005902F File Offset: 0x0005722F
		public static AbilityTag NewSingleAttack(Path path = null)
		{
			return new AbilityTag(path, 37U);
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x00059039 File Offset: 0x00057239
		public static AbilityTag NewAttackAbility(Path path = null)
		{
			return new AbilityTag(path, 38U);
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x00059043 File Offset: 0x00057243
		public static AbilityTag NewAttackEffect(Path path = null)
		{
			return new AbilityTag(path, 39U);
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x0005904D File Offset: 0x0005724D
		public static AbilityTag NewShieldAbility(Path path = null)
		{
			return new AbilityTag(path, 40U);
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x00059057 File Offset: 0x00057257
		public static AbilityTag NewShieldEffect(Path path = null)
		{
			return new AbilityTag(path, 41U);
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x00059061 File Offset: 0x00057261
		public static AbilityTag NewHealAbility(Path path = null)
		{
			return new AbilityTag(path, 42U);
		}

		// Token: 0x06002E81 RID: 11905 RVA: 0x0005906B File Offset: 0x0005726B
		public static AbilityTag NewHealEffect(Path path = null)
		{
			return new AbilityTag(path, 43U);
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x00059075 File Offset: 0x00057275
		public static AbilityTag NewToolCurse(Path path = null)
		{
			return new AbilityTag(path, 44U);
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x0005907F File Offset: 0x0005727F
		public static AbilityTag NewSingleTarget(Path path = null)
		{
			return new AbilityTag(path, 45U);
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x00059089 File Offset: 0x00057289
		public static AbilityTag NewMultiTarget(Path path = null)
		{
			return new AbilityTag(path, 46U);
		}

		// Token: 0x140001FD RID: 509
		// (add) Token: 0x06002E85 RID: 11909 RVA: 0x00059094 File Offset: 0x00057294
		// (remove) Token: 0x06002E86 RID: 11910 RVA: 0x000590C8 File Offset: 0x000572C8
		public static event EventHandler<VariantUpdateEventArgs<AbilityTag>> OnUpdate;

		// Token: 0x06002E87 RID: 11911 RVA: 0x000590FB File Offset: 0x000572FB
		public static void ClearUpdateHandlers()
		{
			AbilityTag.OnUpdate = null;
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x00059103 File Offset: 0x00057303
		public static AbilityTag Deserialize(IReader reader, Path path = null)
		{
			AbilityTag abilityTag = new AbilityTag(path);
			abilityTag.Replace(reader, false);
			return abilityTag;
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x00059114 File Offset: 0x00057314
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
			case 10U:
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
			default:
				return null;
			}
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x0005933A File Offset: 0x0005753A
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x00059350 File Offset: 0x00057550
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AbilityTag.Attack.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AbilityTag.Skill.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AbilityTag.Secret.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AbilityTag.Power.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AbilityTag.Shield.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AbilityTag.Heal.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AbilityTag.Energy.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AbilityTag.Multihit.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AbilityTag.AoeAttack.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, AbilityTag.ShieldAttack.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AbilityTag.Leech.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, AbilityTag.HpConsume.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AbilityTag.ShieldBreaker.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			case 13U:
				this.UpdateAndNotify(13U, AbilityTag.Sacrifice.Deserialize(reader, this.Path.GetNested(13U)), shouldNotify);
				return;
			case 14U:
				this.UpdateAndNotify(14U, AbilityTag.Curse.Deserialize(reader, this.Path.GetNested(14U)), shouldNotify);
				return;
			case 15U:
				this.UpdateAndNotify(15U, AbilityTag.Buff.Deserialize(reader, this.Path.GetNested(15U)), shouldNotify);
				return;
			case 16U:
				this.UpdateAndNotify(16U, AbilityTag.Debuff.Deserialize(reader, this.Path.GetNested(16U)), shouldNotify);
				return;
			case 17U:
				this.UpdateAndNotify(17U, AbilityTag.Card.Deserialize(reader, this.Path.GetNested(17U)), shouldNotify);
				return;
			case 18U:
				this.UpdateAndNotify(18U, AbilityTag.Draw.Deserialize(reader, this.Path.GetNested(18U)), shouldNotify);
				return;
			case 19U:
				this.UpdateAndNotify(19U, AbilityTag.Discard.Deserialize(reader, this.Path.GetNested(19U)), shouldNotify);
				return;
			case 20U:
				this.UpdateAndNotify(20U, AbilityTag.Summon.Deserialize(reader, this.Path.GetNested(20U)), shouldNotify);
				return;
			case 21U:
				this.UpdateAndNotify(21U, AbilityTag.NoEffect.Deserialize(reader, this.Path.GetNested(21U)), shouldNotify);
				return;
			case 22U:
				this.UpdateAndNotify(22U, AbilityTag.InstantKill.Deserialize(reader, this.Path.GetNested(22U)), shouldNotify);
				return;
			case 23U:
				this.UpdateAndNotify(23U, AbilityTag.Cleanse.Deserialize(reader, this.Path.GetNested(23U)), shouldNotify);
				return;
			case 24U:
				this.UpdateAndNotify(24U, AbilityTag.Dispel.Deserialize(reader, this.Path.GetNested(24U)), shouldNotify);
				return;
			case 25U:
				this.UpdateAndNotify(25U, AbilityTag.RetainEffect.Deserialize(reader, this.Path.GetNested(25U)), shouldNotify);
				return;
			case 26U:
				this.UpdateAndNotify(26U, AbilityTag.Counter.Deserialize(reader, this.Path.GetNested(26U)), shouldNotify);
				return;
			case 27U:
				this.UpdateAndNotify(27U, AbilityTag.Block.Deserialize(reader, this.Path.GetNested(27U)), shouldNotify);
				return;
			case 28U:
				this.UpdateAndNotify(28U, AbilityTag.OnDraw.Deserialize(reader, this.Path.GetNested(28U)), shouldNotify);
				return;
			case 29U:
				this.UpdateAndNotify(29U, AbilityTag.Pure.Deserialize(reader, this.Path.GetNested(29U)), shouldNotify);
				return;
			case 30U:
				this.UpdateAndNotify(30U, AbilityTag.BloodAttack.Deserialize(reader, this.Path.GetNested(30U)), shouldNotify);
				return;
			case 31U:
				this.UpdateAndNotify(31U, AbilityTag.Swap.Deserialize(reader, this.Path.GetNested(31U)), shouldNotify);
				return;
			case 32U:
				this.UpdateAndNotify(32U, AbilityTag.Copy.Deserialize(reader, this.Path.GetNested(32U)), shouldNotify);
				return;
			case 33U:
				this.UpdateAndNotify(33U, AbilityTag.Reveal.Deserialize(reader, this.Path.GetNested(33U)), shouldNotify);
				return;
			case 34U:
				this.UpdateAndNotify(34U, AbilityTag.Cure.Deserialize(reader, this.Path.GetNested(34U)), shouldNotify);
				return;
			case 35U:
				this.UpdateAndNotify(35U, AbilityTag.Taunt.Deserialize(reader, this.Path.GetNested(35U)), shouldNotify);
				return;
			case 36U:
				this.UpdateAndNotify(36U, AbilityTag.NonMultihit.Deserialize(reader, this.Path.GetNested(36U)), shouldNotify);
				return;
			case 37U:
				this.UpdateAndNotify(37U, AbilityTag.SingleAttack.Deserialize(reader, this.Path.GetNested(37U)), shouldNotify);
				return;
			case 38U:
				this.UpdateAndNotify(38U, AbilityTag.AttackAbility.Deserialize(reader, this.Path.GetNested(38U)), shouldNotify);
				return;
			case 39U:
				this.UpdateAndNotify(39U, AbilityTag.AttackEffect.Deserialize(reader, this.Path.GetNested(39U)), shouldNotify);
				return;
			case 40U:
				this.UpdateAndNotify(40U, AbilityTag.ShieldAbility.Deserialize(reader, this.Path.GetNested(40U)), shouldNotify);
				return;
			case 41U:
				this.UpdateAndNotify(41U, AbilityTag.ShieldEffect.Deserialize(reader, this.Path.GetNested(41U)), shouldNotify);
				return;
			case 42U:
				this.UpdateAndNotify(42U, AbilityTag.HealAbility.Deserialize(reader, this.Path.GetNested(42U)), shouldNotify);
				return;
			case 43U:
				this.UpdateAndNotify(43U, AbilityTag.HealEffect.Deserialize(reader, this.Path.GetNested(43U)), shouldNotify);
				return;
			case 44U:
				this.UpdateAndNotify(44U, AbilityTag.ToolCurse.Deserialize(reader, this.Path.GetNested(44U)), shouldNotify);
				return;
			case 45U:
				this.UpdateAndNotify(45U, AbilityTag.SingleTarget.Deserialize(reader, this.Path.GetNested(45U)), shouldNotify);
				return;
			case 46U:
				this.UpdateAndNotify(46U, AbilityTag.MultiTarget.Deserialize(reader, this.Path.GetNested(46U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x0005999C File Offset: 0x00057B9C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AbilityTag> e = new VariantUpdateEventArgs<AbilityTag>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AbilityTag>> onUpdate = AbilityTag.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04001050 RID: 4176
		public const uint AttackTag = 0U;

		// Token: 0x04001051 RID: 4177
		public const uint SkillTag = 1U;

		// Token: 0x04001052 RID: 4178
		public const uint SecretTag = 2U;

		// Token: 0x04001053 RID: 4179
		public const uint PowerTag = 3U;

		// Token: 0x04001054 RID: 4180
		public const uint ShieldTag = 4U;

		// Token: 0x04001055 RID: 4181
		public const uint HealTag = 5U;

		// Token: 0x04001056 RID: 4182
		public const uint EnergyTag = 6U;

		// Token: 0x04001057 RID: 4183
		public const uint MultihitTag = 7U;

		// Token: 0x04001058 RID: 4184
		public const uint AoeAttackTag = 8U;

		// Token: 0x04001059 RID: 4185
		public const uint ShieldAttackTag = 9U;

		// Token: 0x0400105A RID: 4186
		public const uint LeechTag = 10U;

		// Token: 0x0400105B RID: 4187
		public const uint HpConsumeTag = 11U;

		// Token: 0x0400105C RID: 4188
		public const uint ShieldBreakerTag = 12U;

		// Token: 0x0400105D RID: 4189
		public const uint SacrificeTag = 13U;

		// Token: 0x0400105E RID: 4190
		public const uint CurseTag = 14U;

		// Token: 0x0400105F RID: 4191
		public const uint BuffTag = 15U;

		// Token: 0x04001060 RID: 4192
		public const uint DebuffTag = 16U;

		// Token: 0x04001061 RID: 4193
		public const uint CardTag = 17U;

		// Token: 0x04001062 RID: 4194
		public const uint DrawTag = 18U;

		// Token: 0x04001063 RID: 4195
		public const uint DiscardTag = 19U;

		// Token: 0x04001064 RID: 4196
		public const uint SummonTag = 20U;

		// Token: 0x04001065 RID: 4197
		public const uint NoEffectTag = 21U;

		// Token: 0x04001066 RID: 4198
		public const uint InstantKillTag = 22U;

		// Token: 0x04001067 RID: 4199
		public const uint CleanseTag = 23U;

		// Token: 0x04001068 RID: 4200
		public const uint DispelTag = 24U;

		// Token: 0x04001069 RID: 4201
		public const uint RetainEffectTag = 25U;

		// Token: 0x0400106A RID: 4202
		public const uint CounterTag = 26U;

		// Token: 0x0400106B RID: 4203
		public const uint BlockTag = 27U;

		// Token: 0x0400106C RID: 4204
		public const uint OnDrawTag = 28U;

		// Token: 0x0400106D RID: 4205
		public const uint PureTag = 29U;

		// Token: 0x0400106E RID: 4206
		public const uint BloodAttackTag = 30U;

		// Token: 0x0400106F RID: 4207
		public const uint SwapTag = 31U;

		// Token: 0x04001070 RID: 4208
		public const uint CopyTag = 32U;

		// Token: 0x04001071 RID: 4209
		public const uint RevealTag = 33U;

		// Token: 0x04001072 RID: 4210
		public const uint CureTag = 34U;

		// Token: 0x04001073 RID: 4211
		public const uint TauntTag = 35U;

		// Token: 0x04001074 RID: 4212
		public const uint NonMultihitTag = 36U;

		// Token: 0x04001075 RID: 4213
		public const uint SingleAttackTag = 37U;

		// Token: 0x04001076 RID: 4214
		public const uint AttackAbilityTag = 38U;

		// Token: 0x04001077 RID: 4215
		public const uint AttackEffectTag = 39U;

		// Token: 0x04001078 RID: 4216
		public const uint ShieldAbilityTag = 40U;

		// Token: 0x04001079 RID: 4217
		public const uint ShieldEffectTag = 41U;

		// Token: 0x0400107A RID: 4218
		public const uint HealAbilityTag = 42U;

		// Token: 0x0400107B RID: 4219
		public const uint HealEffectTag = 43U;

		// Token: 0x0400107C RID: 4220
		public const uint ToolCurseTag = 44U;

		// Token: 0x0400107D RID: 4221
		public const uint SingleTargetTag = 45U;

		// Token: 0x0400107E RID: 4222
		public const uint MultiTargetTag = 46U;

		// Token: 0x020003DA RID: 986
		public sealed class Attack : IState
		{
			// Token: 0x17000A45 RID: 2629
			// (get) Token: 0x06002E90 RID: 11920 RVA: 0x000599E1 File Offset: 0x00057BE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002E91 RID: 11921 RVA: 0x000599E9 File Offset: 0x00057BE9
			internal Attack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002E92 RID: 11922 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002E93 RID: 11923 RVA: 0x00059A01 File Offset: 0x00057C01
			internal static AbilityTag.Attack Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Attack attack = new AbilityTag.Attack(path);
				attack.Replace(reader, false);
				return attack;
			}

			// Token: 0x06002E94 RID: 11924 RVA: 0x00059A14 File Offset: 0x00057C14
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002E95 RID: 11925 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002E96 RID: 11926 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002E97 RID: 11927 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002E98 RID: 11928 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002E99 RID: 11929 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002E9A RID: 11930 RVA: 0x00059A2C File Offset: 0x00057C2C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Attack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Attack> e = new FieldUpdateEventArgs<TValue, AbilityTag.Attack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003DB RID: 987
		public sealed class Skill : IState
		{
			// Token: 0x17000A46 RID: 2630
			// (get) Token: 0x06002E9B RID: 11931 RVA: 0x00059A55 File Offset: 0x00057C55
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002E9C RID: 11932 RVA: 0x00059A5D File Offset: 0x00057C5D
			internal Skill(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002E9D RID: 11933 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002E9E RID: 11934 RVA: 0x00059A75 File Offset: 0x00057C75
			internal static AbilityTag.Skill Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Skill skill = new AbilityTag.Skill(path);
				skill.Replace(reader, false);
				return skill;
			}

			// Token: 0x06002E9F RID: 11935 RVA: 0x00059A88 File Offset: 0x00057C88
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002EA0 RID: 11936 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002EA1 RID: 11937 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002EA2 RID: 11938 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EA3 RID: 11939 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EA4 RID: 11940 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EA5 RID: 11941 RVA: 0x00059AA0 File Offset: 0x00057CA0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Skill>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Skill> e = new FieldUpdateEventArgs<TValue, AbilityTag.Skill>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003DC RID: 988
		public sealed class Secret : IState
		{
			// Token: 0x17000A47 RID: 2631
			// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x00059AC9 File Offset: 0x00057CC9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002EA7 RID: 11943 RVA: 0x00059AD1 File Offset: 0x00057CD1
			internal Secret(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002EA8 RID: 11944 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002EA9 RID: 11945 RVA: 0x00059AE9 File Offset: 0x00057CE9
			internal static AbilityTag.Secret Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Secret secret = new AbilityTag.Secret(path);
				secret.Replace(reader, false);
				return secret;
			}

			// Token: 0x06002EAA RID: 11946 RVA: 0x00059AFC File Offset: 0x00057CFC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002EAB RID: 11947 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002EAC RID: 11948 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002EAD RID: 11949 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EAE RID: 11950 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EAF RID: 11951 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EB0 RID: 11952 RVA: 0x00059B14 File Offset: 0x00057D14
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Secret>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Secret> e = new FieldUpdateEventArgs<TValue, AbilityTag.Secret>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003DD RID: 989
		public sealed class Power : IState
		{
			// Token: 0x17000A48 RID: 2632
			// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x00059B3D File Offset: 0x00057D3D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002EB2 RID: 11954 RVA: 0x00059B45 File Offset: 0x00057D45
			internal Power(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002EB3 RID: 11955 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002EB4 RID: 11956 RVA: 0x00059B5D File Offset: 0x00057D5D
			internal static AbilityTag.Power Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Power power = new AbilityTag.Power(path);
				power.Replace(reader, false);
				return power;
			}

			// Token: 0x06002EB5 RID: 11957 RVA: 0x00059B70 File Offset: 0x00057D70
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002EB6 RID: 11958 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002EB7 RID: 11959 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002EB8 RID: 11960 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EB9 RID: 11961 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EBA RID: 11962 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EBB RID: 11963 RVA: 0x00059B88 File Offset: 0x00057D88
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Power>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Power> e = new FieldUpdateEventArgs<TValue, AbilityTag.Power>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003DE RID: 990
		public sealed class Shield : IState
		{
			// Token: 0x17000A49 RID: 2633
			// (get) Token: 0x06002EBC RID: 11964 RVA: 0x00059BB1 File Offset: 0x00057DB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002EBD RID: 11965 RVA: 0x00059BB9 File Offset: 0x00057DB9
			internal Shield(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002EBE RID: 11966 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002EBF RID: 11967 RVA: 0x00059BD1 File Offset: 0x00057DD1
			internal static AbilityTag.Shield Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Shield shield = new AbilityTag.Shield(path);
				shield.Replace(reader, false);
				return shield;
			}

			// Token: 0x06002EC0 RID: 11968 RVA: 0x00059BE4 File Offset: 0x00057DE4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002EC1 RID: 11969 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002EC2 RID: 11970 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002EC3 RID: 11971 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EC4 RID: 11972 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EC5 RID: 11973 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EC6 RID: 11974 RVA: 0x00059BFC File Offset: 0x00057DFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Shield>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Shield> e = new FieldUpdateEventArgs<TValue, AbilityTag.Shield>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003DF RID: 991
		public sealed class Heal : IState
		{
			// Token: 0x17000A4A RID: 2634
			// (get) Token: 0x06002EC7 RID: 11975 RVA: 0x00059C25 File Offset: 0x00057E25
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002EC8 RID: 11976 RVA: 0x00059C2D File Offset: 0x00057E2D
			internal Heal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002EC9 RID: 11977 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002ECA RID: 11978 RVA: 0x00059C45 File Offset: 0x00057E45
			internal static AbilityTag.Heal Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Heal heal = new AbilityTag.Heal(path);
				heal.Replace(reader, false);
				return heal;
			}

			// Token: 0x06002ECB RID: 11979 RVA: 0x00059C58 File Offset: 0x00057E58
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002ECC RID: 11980 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002ECD RID: 11981 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002ECE RID: 11982 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002ECF RID: 11983 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002ED0 RID: 11984 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002ED1 RID: 11985 RVA: 0x00059C70 File Offset: 0x00057E70
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Heal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Heal> e = new FieldUpdateEventArgs<TValue, AbilityTag.Heal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E0 RID: 992
		public sealed class Energy : IState
		{
			// Token: 0x17000A4B RID: 2635
			// (get) Token: 0x06002ED2 RID: 11986 RVA: 0x00059C99 File Offset: 0x00057E99
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002ED3 RID: 11987 RVA: 0x00059CA1 File Offset: 0x00057EA1
			internal Energy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002ED4 RID: 11988 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002ED5 RID: 11989 RVA: 0x00059CB9 File Offset: 0x00057EB9
			internal static AbilityTag.Energy Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Energy energy = new AbilityTag.Energy(path);
				energy.Replace(reader, false);
				return energy;
			}

			// Token: 0x06002ED6 RID: 11990 RVA: 0x00059CCC File Offset: 0x00057ECC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002ED7 RID: 11991 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002ED8 RID: 11992 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002ED9 RID: 11993 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EDA RID: 11994 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EDB RID: 11995 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EDC RID: 11996 RVA: 0x00059CE4 File Offset: 0x00057EE4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Energy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Energy> e = new FieldUpdateEventArgs<TValue, AbilityTag.Energy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E1 RID: 993
		public sealed class Multihit : IState
		{
			// Token: 0x17000A4C RID: 2636
			// (get) Token: 0x06002EDD RID: 11997 RVA: 0x00059D0D File Offset: 0x00057F0D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002EDE RID: 11998 RVA: 0x00059D15 File Offset: 0x00057F15
			internal Multihit(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002EDF RID: 11999 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002EE0 RID: 12000 RVA: 0x00059D2D File Offset: 0x00057F2D
			internal static AbilityTag.Multihit Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Multihit multihit = new AbilityTag.Multihit(path);
				multihit.Replace(reader, false);
				return multihit;
			}

			// Token: 0x06002EE1 RID: 12001 RVA: 0x00059D40 File Offset: 0x00057F40
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002EE2 RID: 12002 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002EE3 RID: 12003 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002EE4 RID: 12004 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EE5 RID: 12005 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EE6 RID: 12006 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EE7 RID: 12007 RVA: 0x00059D58 File Offset: 0x00057F58
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Multihit>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Multihit> e = new FieldUpdateEventArgs<TValue, AbilityTag.Multihit>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E2 RID: 994
		public sealed class AoeAttack : IState
		{
			// Token: 0x17000A4D RID: 2637
			// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x00059D81 File Offset: 0x00057F81
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002EE9 RID: 12009 RVA: 0x00059D89 File Offset: 0x00057F89
			internal AoeAttack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002EEA RID: 12010 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002EEB RID: 12011 RVA: 0x00059DA1 File Offset: 0x00057FA1
			internal static AbilityTag.AoeAttack Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.AoeAttack aoeAttack = new AbilityTag.AoeAttack(path);
				aoeAttack.Replace(reader, false);
				return aoeAttack;
			}

			// Token: 0x06002EEC RID: 12012 RVA: 0x00059DB4 File Offset: 0x00057FB4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002EED RID: 12013 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002EEE RID: 12014 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002EEF RID: 12015 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EF0 RID: 12016 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EF1 RID: 12017 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EF2 RID: 12018 RVA: 0x00059DCC File Offset: 0x00057FCC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.AoeAttack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.AoeAttack> e = new FieldUpdateEventArgs<TValue, AbilityTag.AoeAttack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E3 RID: 995
		public sealed class ShieldAttack : IState
		{
			// Token: 0x17000A4E RID: 2638
			// (get) Token: 0x06002EF3 RID: 12019 RVA: 0x00059DF5 File Offset: 0x00057FF5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002EF4 RID: 12020 RVA: 0x00059DFD File Offset: 0x00057FFD
			internal ShieldAttack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002EF5 RID: 12021 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002EF6 RID: 12022 RVA: 0x00059E15 File Offset: 0x00058015
			internal static AbilityTag.ShieldAttack Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.ShieldAttack shieldAttack = new AbilityTag.ShieldAttack(path);
				shieldAttack.Replace(reader, false);
				return shieldAttack;
			}

			// Token: 0x06002EF7 RID: 12023 RVA: 0x00059E28 File Offset: 0x00058028
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002EF8 RID: 12024 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002EF9 RID: 12025 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002EFA RID: 12026 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EFB RID: 12027 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EFC RID: 12028 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002EFD RID: 12029 RVA: 0x00059E40 File Offset: 0x00058040
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.ShieldAttack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.ShieldAttack> e = new FieldUpdateEventArgs<TValue, AbilityTag.ShieldAttack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E4 RID: 996
		public sealed class Leech : IState
		{
			// Token: 0x17000A4F RID: 2639
			// (get) Token: 0x06002EFE RID: 12030 RVA: 0x00059E69 File Offset: 0x00058069
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002EFF RID: 12031 RVA: 0x00059E71 File Offset: 0x00058071
			internal Leech(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F00 RID: 12032 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F01 RID: 12033 RVA: 0x00059E89 File Offset: 0x00058089
			internal static AbilityTag.Leech Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Leech leech = new AbilityTag.Leech(path);
				leech.Replace(reader, false);
				return leech;
			}

			// Token: 0x06002F02 RID: 12034 RVA: 0x00059E9C File Offset: 0x0005809C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F03 RID: 12035 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F04 RID: 12036 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F05 RID: 12037 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F06 RID: 12038 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F07 RID: 12039 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F08 RID: 12040 RVA: 0x00059EB4 File Offset: 0x000580B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Leech>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Leech> e = new FieldUpdateEventArgs<TValue, AbilityTag.Leech>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E5 RID: 997
		public sealed class HpConsume : IState
		{
			// Token: 0x17000A50 RID: 2640
			// (get) Token: 0x06002F09 RID: 12041 RVA: 0x00059EDD File Offset: 0x000580DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F0A RID: 12042 RVA: 0x00059EE5 File Offset: 0x000580E5
			internal HpConsume(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F0B RID: 12043 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F0C RID: 12044 RVA: 0x00059EFD File Offset: 0x000580FD
			internal static AbilityTag.HpConsume Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.HpConsume hpConsume = new AbilityTag.HpConsume(path);
				hpConsume.Replace(reader, false);
				return hpConsume;
			}

			// Token: 0x06002F0D RID: 12045 RVA: 0x00059F10 File Offset: 0x00058110
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F0E RID: 12046 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F0F RID: 12047 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F10 RID: 12048 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F11 RID: 12049 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F12 RID: 12050 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F13 RID: 12051 RVA: 0x00059F28 File Offset: 0x00058128
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.HpConsume>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.HpConsume> e = new FieldUpdateEventArgs<TValue, AbilityTag.HpConsume>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E6 RID: 998
		public sealed class ShieldBreaker : IState
		{
			// Token: 0x17000A51 RID: 2641
			// (get) Token: 0x06002F14 RID: 12052 RVA: 0x00059F51 File Offset: 0x00058151
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F15 RID: 12053 RVA: 0x00059F59 File Offset: 0x00058159
			internal ShieldBreaker(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F16 RID: 12054 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F17 RID: 12055 RVA: 0x00059F71 File Offset: 0x00058171
			internal static AbilityTag.ShieldBreaker Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.ShieldBreaker shieldBreaker = new AbilityTag.ShieldBreaker(path);
				shieldBreaker.Replace(reader, false);
				return shieldBreaker;
			}

			// Token: 0x06002F18 RID: 12056 RVA: 0x00059F84 File Offset: 0x00058184
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F19 RID: 12057 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F1A RID: 12058 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F1B RID: 12059 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F1C RID: 12060 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F1D RID: 12061 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F1E RID: 12062 RVA: 0x00059F9C File Offset: 0x0005819C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.ShieldBreaker>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.ShieldBreaker> e = new FieldUpdateEventArgs<TValue, AbilityTag.ShieldBreaker>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E7 RID: 999
		public sealed class Sacrifice : IState
		{
			// Token: 0x17000A52 RID: 2642
			// (get) Token: 0x06002F1F RID: 12063 RVA: 0x00059FC5 File Offset: 0x000581C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F20 RID: 12064 RVA: 0x00059FCD File Offset: 0x000581CD
			internal Sacrifice(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F21 RID: 12065 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F22 RID: 12066 RVA: 0x00059FE5 File Offset: 0x000581E5
			internal static AbilityTag.Sacrifice Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Sacrifice sacrifice = new AbilityTag.Sacrifice(path);
				sacrifice.Replace(reader, false);
				return sacrifice;
			}

			// Token: 0x06002F23 RID: 12067 RVA: 0x00059FF8 File Offset: 0x000581F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F24 RID: 12068 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F25 RID: 12069 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F26 RID: 12070 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F27 RID: 12071 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F28 RID: 12072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F29 RID: 12073 RVA: 0x0005A010 File Offset: 0x00058210
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Sacrifice>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Sacrifice> e = new FieldUpdateEventArgs<TValue, AbilityTag.Sacrifice>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E8 RID: 1000
		public sealed class Curse : IState
		{
			// Token: 0x17000A53 RID: 2643
			// (get) Token: 0x06002F2A RID: 12074 RVA: 0x0005A039 File Offset: 0x00058239
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F2B RID: 12075 RVA: 0x0005A041 File Offset: 0x00058241
			internal Curse(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F2C RID: 12076 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F2D RID: 12077 RVA: 0x0005A059 File Offset: 0x00058259
			internal static AbilityTag.Curse Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Curse curse = new AbilityTag.Curse(path);
				curse.Replace(reader, false);
				return curse;
			}

			// Token: 0x06002F2E RID: 12078 RVA: 0x0005A06C File Offset: 0x0005826C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F2F RID: 12079 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F30 RID: 12080 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F31 RID: 12081 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F32 RID: 12082 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F33 RID: 12083 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F34 RID: 12084 RVA: 0x0005A084 File Offset: 0x00058284
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Curse>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Curse> e = new FieldUpdateEventArgs<TValue, AbilityTag.Curse>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003E9 RID: 1001
		public sealed class Buff : IState
		{
			// Token: 0x17000A54 RID: 2644
			// (get) Token: 0x06002F35 RID: 12085 RVA: 0x0005A0AD File Offset: 0x000582AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F36 RID: 12086 RVA: 0x0005A0B5 File Offset: 0x000582B5
			internal Buff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F37 RID: 12087 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F38 RID: 12088 RVA: 0x0005A0CD File Offset: 0x000582CD
			internal static AbilityTag.Buff Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Buff buff = new AbilityTag.Buff(path);
				buff.Replace(reader, false);
				return buff;
			}

			// Token: 0x06002F39 RID: 12089 RVA: 0x0005A0E0 File Offset: 0x000582E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F3A RID: 12090 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F3B RID: 12091 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F3C RID: 12092 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F3D RID: 12093 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F3E RID: 12094 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F3F RID: 12095 RVA: 0x0005A0F8 File Offset: 0x000582F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Buff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Buff> e = new FieldUpdateEventArgs<TValue, AbilityTag.Buff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003EA RID: 1002
		public sealed class Debuff : IState
		{
			// Token: 0x17000A55 RID: 2645
			// (get) Token: 0x06002F40 RID: 12096 RVA: 0x0005A121 File Offset: 0x00058321
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F41 RID: 12097 RVA: 0x0005A129 File Offset: 0x00058329
			internal Debuff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F42 RID: 12098 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F43 RID: 12099 RVA: 0x0005A141 File Offset: 0x00058341
			internal static AbilityTag.Debuff Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Debuff debuff = new AbilityTag.Debuff(path);
				debuff.Replace(reader, false);
				return debuff;
			}

			// Token: 0x06002F44 RID: 12100 RVA: 0x0005A154 File Offset: 0x00058354
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F45 RID: 12101 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F46 RID: 12102 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F47 RID: 12103 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F48 RID: 12104 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F49 RID: 12105 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F4A RID: 12106 RVA: 0x0005A16C File Offset: 0x0005836C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Debuff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Debuff> e = new FieldUpdateEventArgs<TValue, AbilityTag.Debuff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003EB RID: 1003
		public sealed class Card : IState
		{
			// Token: 0x17000A56 RID: 2646
			// (get) Token: 0x06002F4B RID: 12107 RVA: 0x0005A195 File Offset: 0x00058395
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F4C RID: 12108 RVA: 0x0005A19D File Offset: 0x0005839D
			internal Card(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F4D RID: 12109 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F4E RID: 12110 RVA: 0x0005A1B5 File Offset: 0x000583B5
			internal static AbilityTag.Card Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Card card = new AbilityTag.Card(path);
				card.Replace(reader, false);
				return card;
			}

			// Token: 0x06002F4F RID: 12111 RVA: 0x0005A1C8 File Offset: 0x000583C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F50 RID: 12112 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F51 RID: 12113 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F52 RID: 12114 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F53 RID: 12115 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F54 RID: 12116 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F55 RID: 12117 RVA: 0x0005A1E0 File Offset: 0x000583E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Card>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Card> e = new FieldUpdateEventArgs<TValue, AbilityTag.Card>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003EC RID: 1004
		public sealed class Draw : IState
		{
			// Token: 0x17000A57 RID: 2647
			// (get) Token: 0x06002F56 RID: 12118 RVA: 0x0005A209 File Offset: 0x00058409
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F57 RID: 12119 RVA: 0x0005A211 File Offset: 0x00058411
			internal Draw(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F58 RID: 12120 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F59 RID: 12121 RVA: 0x0005A229 File Offset: 0x00058429
			internal static AbilityTag.Draw Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Draw draw = new AbilityTag.Draw(path);
				draw.Replace(reader, false);
				return draw;
			}

			// Token: 0x06002F5A RID: 12122 RVA: 0x0005A23C File Offset: 0x0005843C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F5B RID: 12123 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F5C RID: 12124 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F5D RID: 12125 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F5E RID: 12126 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F5F RID: 12127 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F60 RID: 12128 RVA: 0x0005A254 File Offset: 0x00058454
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Draw>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Draw> e = new FieldUpdateEventArgs<TValue, AbilityTag.Draw>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003ED RID: 1005
		public sealed class Discard : IState
		{
			// Token: 0x17000A58 RID: 2648
			// (get) Token: 0x06002F61 RID: 12129 RVA: 0x0005A27D File Offset: 0x0005847D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F62 RID: 12130 RVA: 0x0005A285 File Offset: 0x00058485
			internal Discard(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F63 RID: 12131 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F64 RID: 12132 RVA: 0x0005A29D File Offset: 0x0005849D
			internal static AbilityTag.Discard Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Discard discard = new AbilityTag.Discard(path);
				discard.Replace(reader, false);
				return discard;
			}

			// Token: 0x06002F65 RID: 12133 RVA: 0x0005A2B0 File Offset: 0x000584B0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F66 RID: 12134 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F67 RID: 12135 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F68 RID: 12136 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F69 RID: 12137 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F6A RID: 12138 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F6B RID: 12139 RVA: 0x0005A2C8 File Offset: 0x000584C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Discard>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Discard> e = new FieldUpdateEventArgs<TValue, AbilityTag.Discard>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003EE RID: 1006
		public sealed class Summon : IState
		{
			// Token: 0x17000A59 RID: 2649
			// (get) Token: 0x06002F6C RID: 12140 RVA: 0x0005A2F1 File Offset: 0x000584F1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F6D RID: 12141 RVA: 0x0005A2F9 File Offset: 0x000584F9
			internal Summon(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F6E RID: 12142 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F6F RID: 12143 RVA: 0x0005A311 File Offset: 0x00058511
			internal static AbilityTag.Summon Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Summon summon = new AbilityTag.Summon(path);
				summon.Replace(reader, false);
				return summon;
			}

			// Token: 0x06002F70 RID: 12144 RVA: 0x0005A324 File Offset: 0x00058524
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F71 RID: 12145 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F72 RID: 12146 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F73 RID: 12147 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F74 RID: 12148 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F75 RID: 12149 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F76 RID: 12150 RVA: 0x0005A33C File Offset: 0x0005853C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Summon>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Summon> e = new FieldUpdateEventArgs<TValue, AbilityTag.Summon>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003EF RID: 1007
		public sealed class NoEffect : IState
		{
			// Token: 0x17000A5A RID: 2650
			// (get) Token: 0x06002F77 RID: 12151 RVA: 0x0005A365 File Offset: 0x00058565
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F78 RID: 12152 RVA: 0x0005A36D File Offset: 0x0005856D
			internal NoEffect(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F79 RID: 12153 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F7A RID: 12154 RVA: 0x0005A385 File Offset: 0x00058585
			internal static AbilityTag.NoEffect Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.NoEffect noEffect = new AbilityTag.NoEffect(path);
				noEffect.Replace(reader, false);
				return noEffect;
			}

			// Token: 0x06002F7B RID: 12155 RVA: 0x0005A398 File Offset: 0x00058598
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F7C RID: 12156 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F7D RID: 12157 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F7E RID: 12158 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F7F RID: 12159 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F80 RID: 12160 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F81 RID: 12161 RVA: 0x0005A3B0 File Offset: 0x000585B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.NoEffect>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.NoEffect> e = new FieldUpdateEventArgs<TValue, AbilityTag.NoEffect>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F0 RID: 1008
		public sealed class InstantKill : IState
		{
			// Token: 0x17000A5B RID: 2651
			// (get) Token: 0x06002F82 RID: 12162 RVA: 0x0005A3D9 File Offset: 0x000585D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F83 RID: 12163 RVA: 0x0005A3E1 File Offset: 0x000585E1
			internal InstantKill(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F84 RID: 12164 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F85 RID: 12165 RVA: 0x0005A3F9 File Offset: 0x000585F9
			internal static AbilityTag.InstantKill Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.InstantKill instantKill = new AbilityTag.InstantKill(path);
				instantKill.Replace(reader, false);
				return instantKill;
			}

			// Token: 0x06002F86 RID: 12166 RVA: 0x0005A40C File Offset: 0x0005860C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F87 RID: 12167 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F88 RID: 12168 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F89 RID: 12169 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F8A RID: 12170 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F8B RID: 12171 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F8C RID: 12172 RVA: 0x0005A424 File Offset: 0x00058624
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.InstantKill>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.InstantKill> e = new FieldUpdateEventArgs<TValue, AbilityTag.InstantKill>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F1 RID: 1009
		public sealed class Cleanse : IState
		{
			// Token: 0x17000A5C RID: 2652
			// (get) Token: 0x06002F8D RID: 12173 RVA: 0x0005A44D File Offset: 0x0005864D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F8E RID: 12174 RVA: 0x0005A455 File Offset: 0x00058655
			internal Cleanse(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F8F RID: 12175 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F90 RID: 12176 RVA: 0x0005A46D File Offset: 0x0005866D
			internal static AbilityTag.Cleanse Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Cleanse cleanse = new AbilityTag.Cleanse(path);
				cleanse.Replace(reader, false);
				return cleanse;
			}

			// Token: 0x06002F91 RID: 12177 RVA: 0x0005A480 File Offset: 0x00058680
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F92 RID: 12178 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F93 RID: 12179 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F94 RID: 12180 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F95 RID: 12181 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F96 RID: 12182 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002F97 RID: 12183 RVA: 0x0005A498 File Offset: 0x00058698
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Cleanse>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Cleanse> e = new FieldUpdateEventArgs<TValue, AbilityTag.Cleanse>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F2 RID: 1010
		public sealed class Dispel : IState
		{
			// Token: 0x17000A5D RID: 2653
			// (get) Token: 0x06002F98 RID: 12184 RVA: 0x0005A4C1 File Offset: 0x000586C1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002F99 RID: 12185 RVA: 0x0005A4C9 File Offset: 0x000586C9
			internal Dispel(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002F9A RID: 12186 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002F9B RID: 12187 RVA: 0x0005A4E1 File Offset: 0x000586E1
			internal static AbilityTag.Dispel Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Dispel dispel = new AbilityTag.Dispel(path);
				dispel.Replace(reader, false);
				return dispel;
			}

			// Token: 0x06002F9C RID: 12188 RVA: 0x0005A4F4 File Offset: 0x000586F4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002F9D RID: 12189 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002F9E RID: 12190 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002F9F RID: 12191 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FA0 RID: 12192 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FA1 RID: 12193 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FA2 RID: 12194 RVA: 0x0005A50C File Offset: 0x0005870C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Dispel>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Dispel> e = new FieldUpdateEventArgs<TValue, AbilityTag.Dispel>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F3 RID: 1011
		public sealed class RetainEffect : IState
		{
			// Token: 0x17000A5E RID: 2654
			// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x0005A535 File Offset: 0x00058735
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002FA4 RID: 12196 RVA: 0x0005A53D File Offset: 0x0005873D
			internal RetainEffect(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002FA5 RID: 12197 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002FA6 RID: 12198 RVA: 0x0005A555 File Offset: 0x00058755
			internal static AbilityTag.RetainEffect Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.RetainEffect retainEffect = new AbilityTag.RetainEffect(path);
				retainEffect.Replace(reader, false);
				return retainEffect;
			}

			// Token: 0x06002FA7 RID: 12199 RVA: 0x0005A568 File Offset: 0x00058768
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002FA8 RID: 12200 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002FA9 RID: 12201 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002FAA RID: 12202 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FAB RID: 12203 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FAC RID: 12204 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FAD RID: 12205 RVA: 0x0005A580 File Offset: 0x00058780
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.RetainEffect>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.RetainEffect> e = new FieldUpdateEventArgs<TValue, AbilityTag.RetainEffect>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F4 RID: 1012
		public sealed class Counter : IState
		{
			// Token: 0x17000A5F RID: 2655
			// (get) Token: 0x06002FAE RID: 12206 RVA: 0x0005A5A9 File Offset: 0x000587A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002FAF RID: 12207 RVA: 0x0005A5B1 File Offset: 0x000587B1
			internal Counter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002FB0 RID: 12208 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002FB1 RID: 12209 RVA: 0x0005A5C9 File Offset: 0x000587C9
			internal static AbilityTag.Counter Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Counter counter = new AbilityTag.Counter(path);
				counter.Replace(reader, false);
				return counter;
			}

			// Token: 0x06002FB2 RID: 12210 RVA: 0x0005A5DC File Offset: 0x000587DC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002FB3 RID: 12211 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002FB4 RID: 12212 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002FB5 RID: 12213 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FB6 RID: 12214 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FB7 RID: 12215 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FB8 RID: 12216 RVA: 0x0005A5F4 File Offset: 0x000587F4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Counter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Counter> e = new FieldUpdateEventArgs<TValue, AbilityTag.Counter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F5 RID: 1013
		public sealed class Block : IState
		{
			// Token: 0x17000A60 RID: 2656
			// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x0005A61D File Offset: 0x0005881D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002FBA RID: 12218 RVA: 0x0005A625 File Offset: 0x00058825
			internal Block(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002FBB RID: 12219 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002FBC RID: 12220 RVA: 0x0005A63D File Offset: 0x0005883D
			internal static AbilityTag.Block Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Block block = new AbilityTag.Block(path);
				block.Replace(reader, false);
				return block;
			}

			// Token: 0x06002FBD RID: 12221 RVA: 0x0005A650 File Offset: 0x00058850
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002FBE RID: 12222 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002FBF RID: 12223 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002FC0 RID: 12224 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FC1 RID: 12225 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FC2 RID: 12226 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FC3 RID: 12227 RVA: 0x0005A668 File Offset: 0x00058868
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Block>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Block> e = new FieldUpdateEventArgs<TValue, AbilityTag.Block>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F6 RID: 1014
		public sealed class OnDraw : IState
		{
			// Token: 0x17000A61 RID: 2657
			// (get) Token: 0x06002FC4 RID: 12228 RVA: 0x0005A691 File Offset: 0x00058891
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002FC5 RID: 12229 RVA: 0x0005A699 File Offset: 0x00058899
			internal OnDraw(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002FC6 RID: 12230 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002FC7 RID: 12231 RVA: 0x0005A6B1 File Offset: 0x000588B1
			internal static AbilityTag.OnDraw Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.OnDraw onDraw = new AbilityTag.OnDraw(path);
				onDraw.Replace(reader, false);
				return onDraw;
			}

			// Token: 0x06002FC8 RID: 12232 RVA: 0x0005A6C4 File Offset: 0x000588C4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002FC9 RID: 12233 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002FCA RID: 12234 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002FCB RID: 12235 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FCC RID: 12236 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FCD RID: 12237 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FCE RID: 12238 RVA: 0x0005A6DC File Offset: 0x000588DC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.OnDraw>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.OnDraw> e = new FieldUpdateEventArgs<TValue, AbilityTag.OnDraw>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F7 RID: 1015
		public sealed class Pure : IState
		{
			// Token: 0x17000A62 RID: 2658
			// (get) Token: 0x06002FCF RID: 12239 RVA: 0x0005A705 File Offset: 0x00058905
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002FD0 RID: 12240 RVA: 0x0005A70D File Offset: 0x0005890D
			internal Pure(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002FD1 RID: 12241 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002FD2 RID: 12242 RVA: 0x0005A725 File Offset: 0x00058925
			internal static AbilityTag.Pure Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Pure pure = new AbilityTag.Pure(path);
				pure.Replace(reader, false);
				return pure;
			}

			// Token: 0x06002FD3 RID: 12243 RVA: 0x0005A738 File Offset: 0x00058938
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002FD4 RID: 12244 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002FD5 RID: 12245 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002FD6 RID: 12246 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FD7 RID: 12247 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FD8 RID: 12248 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FD9 RID: 12249 RVA: 0x0005A750 File Offset: 0x00058950
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Pure>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Pure> e = new FieldUpdateEventArgs<TValue, AbilityTag.Pure>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F8 RID: 1016
		public sealed class BloodAttack : IState
		{
			// Token: 0x17000A63 RID: 2659
			// (get) Token: 0x06002FDA RID: 12250 RVA: 0x0005A779 File Offset: 0x00058979
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002FDB RID: 12251 RVA: 0x0005A781 File Offset: 0x00058981
			internal BloodAttack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002FDC RID: 12252 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002FDD RID: 12253 RVA: 0x0005A799 File Offset: 0x00058999
			internal static AbilityTag.BloodAttack Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.BloodAttack bloodAttack = new AbilityTag.BloodAttack(path);
				bloodAttack.Replace(reader, false);
				return bloodAttack;
			}

			// Token: 0x06002FDE RID: 12254 RVA: 0x0005A7AC File Offset: 0x000589AC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002FDF RID: 12255 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002FE0 RID: 12256 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002FE1 RID: 12257 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FE2 RID: 12258 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FE3 RID: 12259 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FE4 RID: 12260 RVA: 0x0005A7C4 File Offset: 0x000589C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.BloodAttack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.BloodAttack> e = new FieldUpdateEventArgs<TValue, AbilityTag.BloodAttack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003F9 RID: 1017
		public sealed class Swap : IState
		{
			// Token: 0x17000A64 RID: 2660
			// (get) Token: 0x06002FE5 RID: 12261 RVA: 0x0005A7ED File Offset: 0x000589ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002FE6 RID: 12262 RVA: 0x0005A7F5 File Offset: 0x000589F5
			internal Swap(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002FE7 RID: 12263 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002FE8 RID: 12264 RVA: 0x0005A80D File Offset: 0x00058A0D
			internal static AbilityTag.Swap Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Swap swap = new AbilityTag.Swap(path);
				swap.Replace(reader, false);
				return swap;
			}

			// Token: 0x06002FE9 RID: 12265 RVA: 0x0005A820 File Offset: 0x00058A20
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002FEA RID: 12266 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002FEB RID: 12267 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002FEC RID: 12268 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FED RID: 12269 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FEE RID: 12270 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FEF RID: 12271 RVA: 0x0005A838 File Offset: 0x00058A38
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Swap>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Swap> e = new FieldUpdateEventArgs<TValue, AbilityTag.Swap>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003FA RID: 1018
		public sealed class Copy : IState
		{
			// Token: 0x17000A65 RID: 2661
			// (get) Token: 0x06002FF0 RID: 12272 RVA: 0x0005A861 File Offset: 0x00058A61
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002FF1 RID: 12273 RVA: 0x0005A869 File Offset: 0x00058A69
			internal Copy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002FF2 RID: 12274 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002FF3 RID: 12275 RVA: 0x0005A881 File Offset: 0x00058A81
			internal static AbilityTag.Copy Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Copy copy = new AbilityTag.Copy(path);
				copy.Replace(reader, false);
				return copy;
			}

			// Token: 0x06002FF4 RID: 12276 RVA: 0x0005A894 File Offset: 0x00058A94
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002FF5 RID: 12277 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002FF6 RID: 12278 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002FF7 RID: 12279 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FF8 RID: 12280 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FF9 RID: 12281 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002FFA RID: 12282 RVA: 0x0005A8AC File Offset: 0x00058AAC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Copy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Copy> e = new FieldUpdateEventArgs<TValue, AbilityTag.Copy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003FB RID: 1019
		public sealed class Reveal : IState
		{
			// Token: 0x17000A66 RID: 2662
			// (get) Token: 0x06002FFB RID: 12283 RVA: 0x0005A8D5 File Offset: 0x00058AD5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002FFC RID: 12284 RVA: 0x0005A8DD File Offset: 0x00058ADD
			internal Reveal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002FFD RID: 12285 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002FFE RID: 12286 RVA: 0x0005A8F5 File Offset: 0x00058AF5
			internal static AbilityTag.Reveal Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Reveal reveal = new AbilityTag.Reveal(path);
				reveal.Replace(reader, false);
				return reveal;
			}

			// Token: 0x06002FFF RID: 12287 RVA: 0x0005A908 File Offset: 0x00058B08
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003000 RID: 12288 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003001 RID: 12289 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003002 RID: 12290 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003003 RID: 12291 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003004 RID: 12292 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003005 RID: 12293 RVA: 0x0005A920 File Offset: 0x00058B20
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Reveal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Reveal> e = new FieldUpdateEventArgs<TValue, AbilityTag.Reveal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003FC RID: 1020
		public sealed class Cure : IState
		{
			// Token: 0x17000A67 RID: 2663
			// (get) Token: 0x06003006 RID: 12294 RVA: 0x0005A949 File Offset: 0x00058B49
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003007 RID: 12295 RVA: 0x0005A951 File Offset: 0x00058B51
			internal Cure(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003008 RID: 12296 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003009 RID: 12297 RVA: 0x0005A969 File Offset: 0x00058B69
			internal static AbilityTag.Cure Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Cure cure = new AbilityTag.Cure(path);
				cure.Replace(reader, false);
				return cure;
			}

			// Token: 0x0600300A RID: 12298 RVA: 0x0005A97C File Offset: 0x00058B7C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600300B RID: 12299 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600300C RID: 12300 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600300D RID: 12301 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600300E RID: 12302 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600300F RID: 12303 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003010 RID: 12304 RVA: 0x0005A994 File Offset: 0x00058B94
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Cure>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Cure> e = new FieldUpdateEventArgs<TValue, AbilityTag.Cure>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003FD RID: 1021
		public sealed class Taunt : IState
		{
			// Token: 0x17000A68 RID: 2664
			// (get) Token: 0x06003011 RID: 12305 RVA: 0x0005A9BD File Offset: 0x00058BBD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003012 RID: 12306 RVA: 0x0005A9C5 File Offset: 0x00058BC5
			internal Taunt(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003013 RID: 12307 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003014 RID: 12308 RVA: 0x0005A9DD File Offset: 0x00058BDD
			internal static AbilityTag.Taunt Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.Taunt taunt = new AbilityTag.Taunt(path);
				taunt.Replace(reader, false);
				return taunt;
			}

			// Token: 0x06003015 RID: 12309 RVA: 0x0005A9F0 File Offset: 0x00058BF0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003016 RID: 12310 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003017 RID: 12311 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003018 RID: 12312 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003019 RID: 12313 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600301A RID: 12314 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600301B RID: 12315 RVA: 0x0005AA08 File Offset: 0x00058C08
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.Taunt>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.Taunt> e = new FieldUpdateEventArgs<TValue, AbilityTag.Taunt>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003FE RID: 1022
		public sealed class NonMultihit : IState
		{
			// Token: 0x17000A69 RID: 2665
			// (get) Token: 0x0600301C RID: 12316 RVA: 0x0005AA31 File Offset: 0x00058C31
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600301D RID: 12317 RVA: 0x0005AA39 File Offset: 0x00058C39
			internal NonMultihit(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600301E RID: 12318 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600301F RID: 12319 RVA: 0x0005AA51 File Offset: 0x00058C51
			internal static AbilityTag.NonMultihit Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.NonMultihit nonMultihit = new AbilityTag.NonMultihit(path);
				nonMultihit.Replace(reader, false);
				return nonMultihit;
			}

			// Token: 0x06003020 RID: 12320 RVA: 0x0005AA64 File Offset: 0x00058C64
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003021 RID: 12321 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003022 RID: 12322 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003023 RID: 12323 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003024 RID: 12324 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003025 RID: 12325 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003026 RID: 12326 RVA: 0x0005AA7C File Offset: 0x00058C7C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.NonMultihit>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.NonMultihit> e = new FieldUpdateEventArgs<TValue, AbilityTag.NonMultihit>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003FF RID: 1023
		public sealed class SingleAttack : IState
		{
			// Token: 0x17000A6A RID: 2666
			// (get) Token: 0x06003027 RID: 12327 RVA: 0x0005AAA5 File Offset: 0x00058CA5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003028 RID: 12328 RVA: 0x0005AAAD File Offset: 0x00058CAD
			internal SingleAttack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003029 RID: 12329 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600302A RID: 12330 RVA: 0x0005AAC5 File Offset: 0x00058CC5
			internal static AbilityTag.SingleAttack Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.SingleAttack singleAttack = new AbilityTag.SingleAttack(path);
				singleAttack.Replace(reader, false);
				return singleAttack;
			}

			// Token: 0x0600302B RID: 12331 RVA: 0x0005AAD8 File Offset: 0x00058CD8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600302C RID: 12332 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600302D RID: 12333 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600302E RID: 12334 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600302F RID: 12335 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003030 RID: 12336 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003031 RID: 12337 RVA: 0x0005AAF0 File Offset: 0x00058CF0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.SingleAttack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.SingleAttack> e = new FieldUpdateEventArgs<TValue, AbilityTag.SingleAttack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000400 RID: 1024
		public sealed class AttackAbility : IState
		{
			// Token: 0x17000A6B RID: 2667
			// (get) Token: 0x06003032 RID: 12338 RVA: 0x0005AB19 File Offset: 0x00058D19
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003033 RID: 12339 RVA: 0x0005AB21 File Offset: 0x00058D21
			internal AttackAbility(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003034 RID: 12340 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003035 RID: 12341 RVA: 0x0005AB39 File Offset: 0x00058D39
			internal static AbilityTag.AttackAbility Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.AttackAbility attackAbility = new AbilityTag.AttackAbility(path);
				attackAbility.Replace(reader, false);
				return attackAbility;
			}

			// Token: 0x06003036 RID: 12342 RVA: 0x0005AB4C File Offset: 0x00058D4C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003037 RID: 12343 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003038 RID: 12344 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003039 RID: 12345 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600303A RID: 12346 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600303B RID: 12347 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600303C RID: 12348 RVA: 0x0005AB64 File Offset: 0x00058D64
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.AttackAbility>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.AttackAbility> e = new FieldUpdateEventArgs<TValue, AbilityTag.AttackAbility>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000401 RID: 1025
		public sealed class AttackEffect : IState
		{
			// Token: 0x17000A6C RID: 2668
			// (get) Token: 0x0600303D RID: 12349 RVA: 0x0005AB8D File Offset: 0x00058D8D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600303E RID: 12350 RVA: 0x0005AB95 File Offset: 0x00058D95
			internal AttackEffect(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600303F RID: 12351 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003040 RID: 12352 RVA: 0x0005ABAD File Offset: 0x00058DAD
			internal static AbilityTag.AttackEffect Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.AttackEffect attackEffect = new AbilityTag.AttackEffect(path);
				attackEffect.Replace(reader, false);
				return attackEffect;
			}

			// Token: 0x06003041 RID: 12353 RVA: 0x0005ABC0 File Offset: 0x00058DC0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003042 RID: 12354 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003043 RID: 12355 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003044 RID: 12356 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003045 RID: 12357 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003046 RID: 12358 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003047 RID: 12359 RVA: 0x0005ABD8 File Offset: 0x00058DD8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.AttackEffect>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.AttackEffect> e = new FieldUpdateEventArgs<TValue, AbilityTag.AttackEffect>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000402 RID: 1026
		public sealed class ShieldAbility : IState
		{
			// Token: 0x17000A6D RID: 2669
			// (get) Token: 0x06003048 RID: 12360 RVA: 0x0005AC01 File Offset: 0x00058E01
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003049 RID: 12361 RVA: 0x0005AC09 File Offset: 0x00058E09
			internal ShieldAbility(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600304A RID: 12362 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600304B RID: 12363 RVA: 0x0005AC21 File Offset: 0x00058E21
			internal static AbilityTag.ShieldAbility Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.ShieldAbility shieldAbility = new AbilityTag.ShieldAbility(path);
				shieldAbility.Replace(reader, false);
				return shieldAbility;
			}

			// Token: 0x0600304C RID: 12364 RVA: 0x0005AC34 File Offset: 0x00058E34
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600304D RID: 12365 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600304E RID: 12366 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600304F RID: 12367 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003050 RID: 12368 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003051 RID: 12369 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003052 RID: 12370 RVA: 0x0005AC4C File Offset: 0x00058E4C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.ShieldAbility>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.ShieldAbility> e = new FieldUpdateEventArgs<TValue, AbilityTag.ShieldAbility>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000403 RID: 1027
		public sealed class ShieldEffect : IState
		{
			// Token: 0x17000A6E RID: 2670
			// (get) Token: 0x06003053 RID: 12371 RVA: 0x0005AC75 File Offset: 0x00058E75
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003054 RID: 12372 RVA: 0x0005AC7D File Offset: 0x00058E7D
			internal ShieldEffect(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003055 RID: 12373 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003056 RID: 12374 RVA: 0x0005AC95 File Offset: 0x00058E95
			internal static AbilityTag.ShieldEffect Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.ShieldEffect shieldEffect = new AbilityTag.ShieldEffect(path);
				shieldEffect.Replace(reader, false);
				return shieldEffect;
			}

			// Token: 0x06003057 RID: 12375 RVA: 0x0005ACA8 File Offset: 0x00058EA8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003058 RID: 12376 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003059 RID: 12377 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600305A RID: 12378 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600305B RID: 12379 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600305C RID: 12380 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600305D RID: 12381 RVA: 0x0005ACC0 File Offset: 0x00058EC0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.ShieldEffect>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.ShieldEffect> e = new FieldUpdateEventArgs<TValue, AbilityTag.ShieldEffect>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000404 RID: 1028
		public sealed class HealAbility : IState
		{
			// Token: 0x17000A6F RID: 2671
			// (get) Token: 0x0600305E RID: 12382 RVA: 0x0005ACE9 File Offset: 0x00058EE9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600305F RID: 12383 RVA: 0x0005ACF1 File Offset: 0x00058EF1
			internal HealAbility(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003060 RID: 12384 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003061 RID: 12385 RVA: 0x0005AD09 File Offset: 0x00058F09
			internal static AbilityTag.HealAbility Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.HealAbility healAbility = new AbilityTag.HealAbility(path);
				healAbility.Replace(reader, false);
				return healAbility;
			}

			// Token: 0x06003062 RID: 12386 RVA: 0x0005AD1C File Offset: 0x00058F1C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003063 RID: 12387 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003064 RID: 12388 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003065 RID: 12389 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003066 RID: 12390 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003067 RID: 12391 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003068 RID: 12392 RVA: 0x0005AD34 File Offset: 0x00058F34
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.HealAbility>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.HealAbility> e = new FieldUpdateEventArgs<TValue, AbilityTag.HealAbility>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000405 RID: 1029
		public sealed class HealEffect : IState
		{
			// Token: 0x17000A70 RID: 2672
			// (get) Token: 0x06003069 RID: 12393 RVA: 0x0005AD5D File Offset: 0x00058F5D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600306A RID: 12394 RVA: 0x0005AD65 File Offset: 0x00058F65
			internal HealEffect(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600306B RID: 12395 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600306C RID: 12396 RVA: 0x0005AD7D File Offset: 0x00058F7D
			internal static AbilityTag.HealEffect Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.HealEffect healEffect = new AbilityTag.HealEffect(path);
				healEffect.Replace(reader, false);
				return healEffect;
			}

			// Token: 0x0600306D RID: 12397 RVA: 0x0005AD90 File Offset: 0x00058F90
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600306E RID: 12398 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600306F RID: 12399 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003070 RID: 12400 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003071 RID: 12401 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003072 RID: 12402 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003073 RID: 12403 RVA: 0x0005ADA8 File Offset: 0x00058FA8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.HealEffect>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.HealEffect> e = new FieldUpdateEventArgs<TValue, AbilityTag.HealEffect>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000406 RID: 1030
		public sealed class ToolCurse : IState
		{
			// Token: 0x17000A71 RID: 2673
			// (get) Token: 0x06003074 RID: 12404 RVA: 0x0005ADD1 File Offset: 0x00058FD1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003075 RID: 12405 RVA: 0x0005ADD9 File Offset: 0x00058FD9
			internal ToolCurse(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003076 RID: 12406 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003077 RID: 12407 RVA: 0x0005ADF1 File Offset: 0x00058FF1
			internal static AbilityTag.ToolCurse Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.ToolCurse toolCurse = new AbilityTag.ToolCurse(path);
				toolCurse.Replace(reader, false);
				return toolCurse;
			}

			// Token: 0x06003078 RID: 12408 RVA: 0x0005AE04 File Offset: 0x00059004
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003079 RID: 12409 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600307A RID: 12410 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600307B RID: 12411 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600307C RID: 12412 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600307D RID: 12413 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600307E RID: 12414 RVA: 0x0005AE1C File Offset: 0x0005901C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.ToolCurse>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.ToolCurse> e = new FieldUpdateEventArgs<TValue, AbilityTag.ToolCurse>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000407 RID: 1031
		public sealed class SingleTarget : IState
		{
			// Token: 0x17000A72 RID: 2674
			// (get) Token: 0x0600307F RID: 12415 RVA: 0x0005AE45 File Offset: 0x00059045
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003080 RID: 12416 RVA: 0x0005AE4D File Offset: 0x0005904D
			internal SingleTarget(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003081 RID: 12417 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003082 RID: 12418 RVA: 0x0005AE65 File Offset: 0x00059065
			internal static AbilityTag.SingleTarget Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.SingleTarget singleTarget = new AbilityTag.SingleTarget(path);
				singleTarget.Replace(reader, false);
				return singleTarget;
			}

			// Token: 0x06003083 RID: 12419 RVA: 0x0005AE78 File Offset: 0x00059078
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003084 RID: 12420 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003085 RID: 12421 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003086 RID: 12422 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003087 RID: 12423 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003088 RID: 12424 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003089 RID: 12425 RVA: 0x0005AE90 File Offset: 0x00059090
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.SingleTarget>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.SingleTarget> e = new FieldUpdateEventArgs<TValue, AbilityTag.SingleTarget>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000408 RID: 1032
		public sealed class MultiTarget : IState
		{
			// Token: 0x17000A73 RID: 2675
			// (get) Token: 0x0600308A RID: 12426 RVA: 0x0005AEB9 File Offset: 0x000590B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600308B RID: 12427 RVA: 0x0005AEC1 File Offset: 0x000590C1
			internal MultiTarget(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600308C RID: 12428 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600308D RID: 12429 RVA: 0x0005AED9 File Offset: 0x000590D9
			internal static AbilityTag.MultiTarget Deserialize(IReader reader, Path path = null)
			{
				AbilityTag.MultiTarget multiTarget = new AbilityTag.MultiTarget(path);
				multiTarget.Replace(reader, false);
				return multiTarget;
			}

			// Token: 0x0600308E RID: 12430 RVA: 0x0005AEEC File Offset: 0x000590EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600308F RID: 12431 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003090 RID: 12432 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003091 RID: 12433 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003092 RID: 12434 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003093 RID: 12435 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003094 RID: 12436 RVA: 0x0005AF04 File Offset: 0x00059104
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityTag.MultiTarget>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityTag.MultiTarget> e = new FieldUpdateEventArgs<TValue, AbilityTag.MultiTarget>(tag, newValue, oldValue, this);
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
