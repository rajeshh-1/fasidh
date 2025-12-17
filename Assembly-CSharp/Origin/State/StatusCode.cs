using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020002D9 RID: 729
	public sealed class StatusCode : IEnumState, IState
	{
		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x000495FD File Offset: 0x000477FD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06002095 RID: 8341 RVA: 0x00049605 File Offset: 0x00047805
		// (set) Token: 0x06002096 RID: 8342 RVA: 0x0004960D File Offset: 0x0004780D
		public uint Tag { get; set; }

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x00049616 File Offset: 0x00047816
		// (set) Token: 0x06002098 RID: 8344 RVA: 0x0004961E File Offset: 0x0004781E
		public IState Variant { get; set; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x00049627 File Offset: 0x00047827
		[JsonIgnore]
		public StatusCode.Poison PoisonVariant
		{
			get
			{
				return this.Variant as StatusCode.Poison;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x00049634 File Offset: 0x00047834
		[JsonIgnore]
		public StatusCode.AttackCounter AttackCounterVariant
		{
			get
			{
				return this.Variant as StatusCode.AttackCounter;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x00049641 File Offset: 0x00047841
		[JsonIgnore]
		public StatusCode.Sleep SleepVariant
		{
			get
			{
				return this.Variant as StatusCode.Sleep;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x0004964E File Offset: 0x0004784E
		[JsonIgnore]
		public StatusCode.Pumpkin PumpkinVariant
		{
			get
			{
				return this.Variant as StatusCode.Pumpkin;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x0004965B File Offset: 0x0004785B
		[JsonIgnore]
		public StatusCode.DamageIncrement DamageIncrementVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageIncrement;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x00049668 File Offset: 0x00047868
		[JsonIgnore]
		public StatusCode.WateringCan WateringCanVariant
		{
			get
			{
				return this.Variant as StatusCode.WateringCan;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x00049675 File Offset: 0x00047875
		[JsonIgnore]
		public StatusCode.Cottontail CottontailVariant
		{
			get
			{
				return this.Variant as StatusCode.Cottontail;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x00049682 File Offset: 0x00047882
		[JsonIgnore]
		public StatusCode.Carrot CarrotVariant
		{
			get
			{
				return this.Variant as StatusCode.Carrot;
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x0004968F File Offset: 0x0004788F
		[JsonIgnore]
		public StatusCode.EnergyGain EnergyGainVariant
		{
			get
			{
				return this.Variant as StatusCode.EnergyGain;
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x0004969C File Offset: 0x0004789C
		[JsonIgnore]
		public StatusCode.SummonCounter SummonCounterVariant
		{
			get
			{
				return this.Variant as StatusCode.SummonCounter;
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060020A3 RID: 8355 RVA: 0x000496A9 File Offset: 0x000478A9
		[JsonIgnore]
		public StatusCode.Mushroom MushroomVariant
		{
			get
			{
				return this.Variant as StatusCode.Mushroom;
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x000496B6 File Offset: 0x000478B6
		[JsonIgnore]
		public StatusCode.Timber TimberVariant
		{
			get
			{
				return this.Variant as StatusCode.Timber;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060020A5 RID: 8357 RVA: 0x000496C3 File Offset: 0x000478C3
		[JsonIgnore]
		public StatusCode.Taunt TauntVariant
		{
			get
			{
				return this.Variant as StatusCode.Taunt;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x000496D0 File Offset: 0x000478D0
		[JsonIgnore]
		public StatusCode.Robin RobinVariant
		{
			get
			{
				return this.Variant as StatusCode.Robin;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060020A7 RID: 8359 RVA: 0x000496DD File Offset: 0x000478DD
		[JsonIgnore]
		public StatusCode.Weak WeakVariant
		{
			get
			{
				return this.Variant as StatusCode.Weak;
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x000496EA File Offset: 0x000478EA
		[JsonIgnore]
		public StatusCode.Fear FearVariant
		{
			get
			{
				return this.Variant as StatusCode.Fear;
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060020A9 RID: 8361 RVA: 0x000496F7 File Offset: 0x000478F7
		[JsonIgnore]
		public StatusCode.Bleed BleedVariant
		{
			get
			{
				return this.Variant as StatusCode.Bleed;
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x00049704 File Offset: 0x00047904
		[JsonIgnore]
		public StatusCode.Jinx JinxVariant
		{
			get
			{
				return this.Variant as StatusCode.Jinx;
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x00049711 File Offset: 0x00047911
		[JsonIgnore]
		public StatusCode.Kingfisher KingfisherVariant
		{
			get
			{
				return this.Variant as StatusCode.Kingfisher;
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x0004971E File Offset: 0x0004791E
		[JsonIgnore]
		public StatusCode.SnailShell SnailShellVariant
		{
			get
			{
				return this.Variant as StatusCode.SnailShell;
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x0004972B File Offset: 0x0004792B
		[JsonIgnore]
		public StatusCode.FishSnack FishSnackVariant
		{
			get
			{
				return this.Variant as StatusCode.FishSnack;
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x00049738 File Offset: 0x00047938
		[JsonIgnore]
		public StatusCode.SecretFear SecretFearVariant
		{
			get
			{
				return this.Variant as StatusCode.SecretFear;
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x00049745 File Offset: 0x00047945
		[JsonIgnore]
		public StatusCode.Sakura SakuraVariant
		{
			get
			{
				return this.Variant as StatusCode.Sakura;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x00049752 File Offset: 0x00047952
		[JsonIgnore]
		public StatusCode.Hermit HermitVariant
		{
			get
			{
				return this.Variant as StatusCode.Hermit;
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x060020B1 RID: 8369 RVA: 0x0004975F File Offset: 0x0004795F
		[JsonIgnore]
		public StatusCode.Fragile FragileVariant
		{
			get
			{
				return this.Variant as StatusCode.Fragile;
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x0004976C File Offset: 0x0004796C
		[JsonIgnore]
		public StatusCode.Thorn ThornVariant
		{
			get
			{
				return this.Variant as StatusCode.Thorn;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x060020B3 RID: 8371 RVA: 0x00049779 File Offset: 0x00047979
		[JsonIgnore]
		public StatusCode.Bumpy BumpyVariant
		{
			get
			{
				return this.Variant as StatusCode.Bumpy;
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x00049786 File Offset: 0x00047986
		[JsonIgnore]
		public StatusCode.SnakeJar SnakeJarVariant
		{
			get
			{
				return this.Variant as StatusCode.SnakeJar;
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x00049793 File Offset: 0x00047993
		[JsonIgnore]
		public StatusCode.DamageBoost DamageBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageBoost;
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x000497A0 File Offset: 0x000479A0
		[JsonIgnore]
		public StatusCode.Showering ShoweringVariant
		{
			get
			{
				return this.Variant as StatusCode.Showering;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x060020B7 RID: 8375 RVA: 0x000497AD File Offset: 0x000479AD
		[JsonIgnore]
		public StatusCode.Regeneration RegenerationVariant
		{
			get
			{
				return this.Variant as StatusCode.Regeneration;
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x060020B8 RID: 8376 RVA: 0x000497BA File Offset: 0x000479BA
		[JsonIgnore]
		public StatusCode.Bloodlust BloodlustVariant
		{
			get
			{
				return this.Variant as StatusCode.Bloodlust;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x060020B9 RID: 8377 RVA: 0x000497C7 File Offset: 0x000479C7
		[JsonIgnore]
		public StatusCode.Stalwart StalwartVariant
		{
			get
			{
				return this.Variant as StatusCode.Stalwart;
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x060020BA RID: 8378 RVA: 0x000497D4 File Offset: 0x000479D4
		[JsonIgnore]
		public StatusCode.CardDrawer CardDrawerVariant
		{
			get
			{
				return this.Variant as StatusCode.CardDrawer;
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x060020BB RID: 8379 RVA: 0x000497E1 File Offset: 0x000479E1
		[JsonIgnore]
		public StatusCode.Barricade BarricadeVariant
		{
			get
			{
				return this.Variant as StatusCode.Barricade;
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x060020BC RID: 8380 RVA: 0x000497EE File Offset: 0x000479EE
		[JsonIgnore]
		public StatusCode.FuryStrikes FuryStrikesVariant
		{
			get
			{
				return this.Variant as StatusCode.FuryStrikes;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x060020BD RID: 8381 RVA: 0x000497FB File Offset: 0x000479FB
		[JsonIgnore]
		public StatusCode.StackingUp StackingUpVariant
		{
			get
			{
				return this.Variant as StatusCode.StackingUp;
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x00049808 File Offset: 0x00047A08
		[JsonIgnore]
		public StatusCode.AutoShield AutoShieldVariant
		{
			get
			{
				return this.Variant as StatusCode.AutoShield;
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x060020BF RID: 8383 RVA: 0x00049815 File Offset: 0x00047A15
		[JsonIgnore]
		public StatusCode.OneTwoThree OneTwoThreeVariant
		{
			get
			{
				return this.Variant as StatusCode.OneTwoThree;
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x00049822 File Offset: 0x00047A22
		[JsonIgnore]
		public StatusCode.Burn BurnVariant
		{
			get
			{
				return this.Variant as StatusCode.Burn;
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x0004982F File Offset: 0x00047A2F
		[JsonIgnore]
		public StatusCode.DamageAscent DamageAscentVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageAscent;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x060020C2 RID: 8386 RVA: 0x0004983C File Offset: 0x00047A3C
		[JsonIgnore]
		public StatusCode.DrawPromotion DrawPromotionVariant
		{
			get
			{
				return this.Variant as StatusCode.DrawPromotion;
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x00049849 File Offset: 0x00047A49
		[JsonIgnore]
		public StatusCode.HealingBoost HealingBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.HealingBoost;
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x00049856 File Offset: 0x00047A56
		[JsonIgnore]
		public StatusCode.HealingUp HealingUpVariant
		{
			get
			{
				return this.Variant as StatusCode.HealingUp;
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x00049863 File Offset: 0x00047A63
		[JsonIgnore]
		public StatusCode.DamageUp DamageUpVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageUp;
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x00049870 File Offset: 0x00047A70
		[JsonIgnore]
		public StatusCode.Vulnerable VulnerableVariant
		{
			get
			{
				return this.Variant as StatusCode.Vulnerable;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060020C7 RID: 8391 RVA: 0x0004987D File Offset: 0x00047A7D
		[JsonIgnore]
		public StatusCode.HealingAscent HealingAscentVariant
		{
			get
			{
				return this.Variant as StatusCode.HealingAscent;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x0004988A File Offset: 0x00047A8A
		[JsonIgnore]
		public StatusCode.HealBlock HealBlockVariant
		{
			get
			{
				return this.Variant as StatusCode.HealBlock;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060020C9 RID: 8393 RVA: 0x00049897 File Offset: 0x00047A97
		[JsonIgnore]
		public StatusCode.HealingReduction HealingReductionVariant
		{
			get
			{
				return this.Variant as StatusCode.HealingReduction;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x000498A4 File Offset: 0x00047AA4
		[JsonIgnore]
		public StatusCode.HealingDown HealingDownVariant
		{
			get
			{
				return this.Variant as StatusCode.HealingDown;
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060020CB RID: 8395 RVA: 0x000498B1 File Offset: 0x00047AB1
		[JsonIgnore]
		public StatusCode.HealingDescent HealingDescentVariant
		{
			get
			{
				return this.Variant as StatusCode.HealingDescent;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x000498BE File Offset: 0x00047ABE
		[JsonIgnore]
		public StatusCode.DamageReduction DamageReductionVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageReduction;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060020CD RID: 8397 RVA: 0x000498CB File Offset: 0x00047ACB
		[JsonIgnore]
		public StatusCode.DamageDown DamageDownVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageDown;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x000498D8 File Offset: 0x00047AD8
		[JsonIgnore]
		public StatusCode.DamageDescent DamageDescentVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageDescent;
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060020CF RID: 8399 RVA: 0x000498E5 File Offset: 0x00047AE5
		[JsonIgnore]
		public StatusCode.Salve SalveVariant
		{
			get
			{
				return this.Variant as StatusCode.Salve;
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x000498F2 File Offset: 0x00047AF2
		[JsonIgnore]
		public StatusCode.ShieldBoost ShieldBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldBoost;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x000498FF File Offset: 0x00047AFF
		[JsonIgnore]
		public StatusCode.ShieldUp ShieldUpVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldUp;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x0004990C File Offset: 0x00047B0C
		[JsonIgnore]
		public StatusCode.ShieldAscent ShieldAscentVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldAscent;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x00049919 File Offset: 0x00047B19
		[JsonIgnore]
		public StatusCode.Lifesteal LifestealVariant
		{
			get
			{
				return this.Variant as StatusCode.Lifesteal;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x00049926 File Offset: 0x00047B26
		[JsonIgnore]
		public StatusCode.ShieldReduction ShieldReductionVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldReduction;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060020D5 RID: 8405 RVA: 0x00049933 File Offset: 0x00047B33
		[JsonIgnore]
		public StatusCode.ShieldDown ShieldDownVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldDown;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x00049940 File Offset: 0x00047B40
		[JsonIgnore]
		public StatusCode.ShieldDescent ShieldDescentVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldDescent;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x0004994D File Offset: 0x00047B4D
		[JsonIgnore]
		public StatusCode.ImpendingShield ImpendingShieldVariant
		{
			get
			{
				return this.Variant as StatusCode.ImpendingShield;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x0004995A File Offset: 0x00047B5A
		[JsonIgnore]
		public StatusCode.Rusty RustyVariant
		{
			get
			{
				return this.Variant as StatusCode.Rusty;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x00049967 File Offset: 0x00047B67
		[JsonIgnore]
		public StatusCode.Stunned StunnedVariant
		{
			get
			{
				return this.Variant as StatusCode.Stunned;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x00049974 File Offset: 0x00047B74
		[JsonIgnore]
		public StatusCode.Hex HexVariant
		{
			get
			{
				return this.Variant as StatusCode.Hex;
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060020DB RID: 8411 RVA: 0x00049981 File Offset: 0x00047B81
		[JsonIgnore]
		public StatusCode.Stealth StealthVariant
		{
			get
			{
				return this.Variant as StatusCode.Stealth;
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x0004998E File Offset: 0x00047B8E
		[JsonIgnore]
		public StatusCode.Stumble StumbleVariant
		{
			get
			{
				return this.Variant as StatusCode.Stumble;
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060020DD RID: 8413 RVA: 0x0004999B File Offset: 0x00047B9B
		[JsonIgnore]
		public StatusCode.DrawBinding DrawBindingVariant
		{
			get
			{
				return this.Variant as StatusCode.DrawBinding;
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x000499A8 File Offset: 0x00047BA8
		[JsonIgnore]
		public StatusCode.Cleanser CleanserVariant
		{
			get
			{
				return this.Variant as StatusCode.Cleanser;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060020DF RID: 8415 RVA: 0x000499B5 File Offset: 0x00047BB5
		[JsonIgnore]
		public StatusCode.Disarmed DisarmedVariant
		{
			get
			{
				return this.Variant as StatusCode.Disarmed;
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x000499C2 File Offset: 0x00047BC2
		[JsonIgnore]
		public StatusCode.OrderOfMerit OrderOfMeritVariant
		{
			get
			{
				return this.Variant as StatusCode.OrderOfMerit;
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x000499CF File Offset: 0x00047BCF
		[JsonIgnore]
		public StatusCode.Bang BangVariant
		{
			get
			{
				return this.Variant as StatusCode.Bang;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x000499DC File Offset: 0x00047BDC
		[JsonIgnore]
		public StatusCode.PoisonSpit PoisonSpitVariant
		{
			get
			{
				return this.Variant as StatusCode.PoisonSpit;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060020E3 RID: 8419 RVA: 0x000499E9 File Offset: 0x00047BE9
		[JsonIgnore]
		public StatusCode.SmallFrill SmallFrillVariant
		{
			get
			{
				return this.Variant as StatusCode.SmallFrill;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x000499F6 File Offset: 0x00047BF6
		[JsonIgnore]
		public StatusCode.TinyTurtle TinyTurtleVariant
		{
			get
			{
				return this.Variant as StatusCode.TinyTurtle;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060020E5 RID: 8421 RVA: 0x00049A03 File Offset: 0x00047C03
		[JsonIgnore]
		public StatusCode.GranmaFan GranmaFanVariant
		{
			get
			{
				return this.Variant as StatusCode.GranmaFan;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x00049A10 File Offset: 0x00047C10
		[JsonIgnore]
		public StatusCode.FeatherFan FeatherFanVariant
		{
			get
			{
				return this.Variant as StatusCode.FeatherFan;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x00049A1D File Offset: 0x00047C1D
		[JsonIgnore]
		public StatusCode.Swirl SwirlVariant
		{
			get
			{
				return this.Variant as StatusCode.Swirl;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x00049A2A File Offset: 0x00047C2A
		[JsonIgnore]
		public StatusCode.GreenThorns GreenThornsVariant
		{
			get
			{
				return this.Variant as StatusCode.GreenThorns;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x060020E9 RID: 8425 RVA: 0x00049A37 File Offset: 0x00047C37
		[JsonIgnore]
		public StatusCode.IndianStar IndianStarVariant
		{
			get
			{
				return this.Variant as StatusCode.IndianStar;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x060020EA RID: 8426 RVA: 0x00049A44 File Offset: 0x00047C44
		[JsonIgnore]
		public StatusCode.WallGecko WallGeckoVariant
		{
			get
			{
				return this.Variant as StatusCode.WallGecko;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x060020EB RID: 8427 RVA: 0x00049A51 File Offset: 0x00047C51
		[JsonIgnore]
		public StatusCode.TinyDino TinyDinoVariant
		{
			get
			{
				return this.Variant as StatusCode.TinyDino;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x060020EC RID: 8428 RVA: 0x00049A5E File Offset: 0x00047C5E
		[JsonIgnore]
		public StatusCode.Fury FuryVariant
		{
			get
			{
				return this.Variant as StatusCode.Fury;
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x060020ED RID: 8429 RVA: 0x00049A6B File Offset: 0x00047C6B
		[JsonIgnore]
		public StatusCode.Rage RageVariant
		{
			get
			{
				return this.Variant as StatusCode.Rage;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x060020EE RID: 8430 RVA: 0x00049A78 File Offset: 0x00047C78
		[JsonIgnore]
		public StatusCode.Belieber BelieberVariant
		{
			get
			{
				return this.Variant as StatusCode.Belieber;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x060020EF RID: 8431 RVA: 0x00049A85 File Offset: 0x00047C85
		[JsonIgnore]
		public StatusCode.Zen ZenVariant
		{
			get
			{
				return this.Variant as StatusCode.Zen;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x060020F0 RID: 8432 RVA: 0x00049A92 File Offset: 0x00047C92
		[JsonIgnore]
		public StatusCode.Lethal LethalVariant
		{
			get
			{
				return this.Variant as StatusCode.Lethal;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060020F1 RID: 8433 RVA: 0x00049A9F File Offset: 0x00047C9F
		[JsonIgnore]
		public StatusCode.EarBreathing EarBreathingVariant
		{
			get
			{
				return this.Variant as StatusCode.EarBreathing;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060020F2 RID: 8434 RVA: 0x00049AAC File Offset: 0x00047CAC
		[JsonIgnore]
		public StatusCode.Earwing EarwingVariant
		{
			get
			{
				return this.Variant as StatusCode.Earwing;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060020F3 RID: 8435 RVA: 0x00049AB9 File Offset: 0x00047CB9
		[JsonIgnore]
		public StatusCode.Pupae PupaeVariant
		{
			get
			{
				return this.Variant as StatusCode.Pupae;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060020F4 RID: 8436 RVA: 0x00049AC6 File Offset: 0x00047CC6
		[JsonIgnore]
		public StatusCode.ThornyCaterpillar ThornyCaterpillarVariant
		{
			get
			{
				return this.Variant as StatusCode.ThornyCaterpillar;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060020F5 RID: 8437 RVA: 0x00049AD3 File Offset: 0x00047CD3
		[JsonIgnore]
		public StatusCode.Perch PerchVariant
		{
			get
			{
				return this.Variant as StatusCode.Perch;
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060020F6 RID: 8438 RVA: 0x00049AE0 File Offset: 0x00047CE0
		[JsonIgnore]
		public StatusCode.TinyFan TinyFanVariant
		{
			get
			{
				return this.Variant as StatusCode.TinyFan;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060020F7 RID: 8439 RVA: 0x00049AED File Offset: 0x00047CED
		[JsonIgnore]
		public StatusCode.Gero GeroVariant
		{
			get
			{
				return this.Variant as StatusCode.Gero;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060020F8 RID: 8440 RVA: 0x00049AFA File Offset: 0x00047CFA
		[JsonIgnore]
		public StatusCode.Clamshell ClamshellVariant
		{
			get
			{
				return this.Variant as StatusCode.Clamshell;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060020F9 RID: 8441 RVA: 0x00049B07 File Offset: 0x00047D07
		[JsonIgnore]
		public StatusCode.Leafy LeafyVariant
		{
			get
			{
				return this.Variant as StatusCode.Leafy;
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060020FA RID: 8442 RVA: 0x00049B14 File Offset: 0x00047D14
		[JsonIgnore]
		public StatusCode.Sponge SpongeVariant
		{
			get
			{
				return this.Variant as StatusCode.Sponge;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060020FB RID: 8443 RVA: 0x00049B21 File Offset: 0x00047D21
		[JsonIgnore]
		public StatusCode.PotatoLeaf PotatoLeafVariant
		{
			get
			{
				return this.Variant as StatusCode.PotatoLeaf;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060020FC RID: 8444 RVA: 0x00049B2E File Offset: 0x00047D2E
		[JsonIgnore]
		public StatusCode.WingHorn WingHornVariant
		{
			get
			{
				return this.Variant as StatusCode.WingHorn;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060020FD RID: 8445 RVA: 0x00049B3B File Offset: 0x00047D3B
		[JsonIgnore]
		public StatusCode.CardRemoval CardRemovalVariant
		{
			get
			{
				return this.Variant as StatusCode.CardRemoval;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060020FE RID: 8446 RVA: 0x00049B48 File Offset: 0x00047D48
		[JsonIgnore]
		public StatusCode.BloodMoon BloodMoonVariant
		{
			get
			{
				return this.Variant as StatusCode.BloodMoon;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060020FF RID: 8447 RVA: 0x00049B55 File Offset: 0x00047D55
		[JsonIgnore]
		public StatusCode.MultihitBoost MultihitBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.MultihitBoost;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06002100 RID: 8448 RVA: 0x00049B62 File Offset: 0x00047D62
		[JsonIgnore]
		public StatusCode.LadybugGoggles LadybugGogglesVariant
		{
			get
			{
				return this.Variant as StatusCode.LadybugGoggles;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06002101 RID: 8449 RVA: 0x00049B6F File Offset: 0x00047D6F
		[JsonIgnore]
		public StatusCode.AquaticBaby AquaticBabyVariant
		{
			get
			{
				return this.Variant as StatusCode.AquaticBaby;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06002102 RID: 8450 RVA: 0x00049B7C File Offset: 0x00047D7C
		[JsonIgnore]
		public StatusCode.Foxy FoxyVariant
		{
			get
			{
				return this.Variant as StatusCode.Foxy;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06002103 RID: 8451 RVA: 0x00049B89 File Offset: 0x00047D89
		[JsonIgnore]
		public StatusCode.MysterySeed MysterySeedVariant
		{
			get
			{
				return this.Variant as StatusCode.MysterySeed;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06002104 RID: 8452 RVA: 0x00049B96 File Offset: 0x00047D96
		[JsonIgnore]
		public StatusCode.TetrixCleanser TetrixCleanserVariant
		{
			get
			{
				return this.Variant as StatusCode.TetrixCleanser;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06002105 RID: 8453 RVA: 0x00049BA3 File Offset: 0x00047DA3
		[JsonIgnore]
		public StatusCode.CursedDollHeal CursedDollHealVariant
		{
			get
			{
				return this.Variant as StatusCode.CursedDollHeal;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x00049BB0 File Offset: 0x00047DB0
		[JsonIgnore]
		public StatusCode.Phantom PhantomVariant
		{
			get
			{
				return this.Variant as StatusCode.Phantom;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06002107 RID: 8455 RVA: 0x00049BBD File Offset: 0x00047DBD
		[JsonIgnore]
		public StatusCode.Brimstone BrimstoneVariant
		{
			get
			{
				return this.Variant as StatusCode.Brimstone;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x00049BCA File Offset: 0x00047DCA
		[JsonIgnore]
		public StatusCode.AttackedWeak AttackedWeakVariant
		{
			get
			{
				return this.Variant as StatusCode.AttackedWeak;
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06002109 RID: 8457 RVA: 0x00049BD7 File Offset: 0x00047DD7
		[JsonIgnore]
		public StatusCode.CursedDollShield CursedDollShieldVariant
		{
			get
			{
				return this.Variant as StatusCode.CursedDollShield;
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x00049BE4 File Offset: 0x00047DE4
		[JsonIgnore]
		public StatusCode.TetrixDamageBoost TetrixDamageBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.TetrixDamageBoost;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x0600210B RID: 8459 RVA: 0x00049BF1 File Offset: 0x00047DF1
		[JsonIgnore]
		public StatusCode.Leaf LeafVariant
		{
			get
			{
				return this.Variant as StatusCode.Leaf;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x00049BFE File Offset: 0x00047DFE
		[JsonIgnore]
		public StatusCode.SummonHpBoost SummonHpBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.SummonHpBoost;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x0600210D RID: 8461 RVA: 0x00049C0B File Offset: 0x00047E0B
		[JsonIgnore]
		public StatusCode.DamageFromSummon DamageFromSummonVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageFromSummon;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x0600210E RID: 8462 RVA: 0x00049C18 File Offset: 0x00047E18
		[JsonIgnore]
		public StatusCode.HpRecover HpRecoverVariant
		{
			get
			{
				return this.Variant as StatusCode.HpRecover;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x0600210F RID: 8463 RVA: 0x00049C25 File Offset: 0x00047E25
		[JsonIgnore]
		public StatusCode.AttackClassBonus AttackClassBonusVariant
		{
			get
			{
				return this.Variant as StatusCode.AttackClassBonus;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06002110 RID: 8464 RVA: 0x00049C32 File Offset: 0x00047E32
		[JsonIgnore]
		public StatusCode.ShieldClassBonus ShieldClassBonusVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldClassBonus;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06002111 RID: 8465 RVA: 0x00049C3F File Offset: 0x00047E3F
		[JsonIgnore]
		public StatusCode.HealClassBonus HealClassBonusVariant
		{
			get
			{
				return this.Variant as StatusCode.HealClassBonus;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06002112 RID: 8466 RVA: 0x00049C4C File Offset: 0x00047E4C
		[JsonIgnore]
		public StatusCode.RuneAquaticOffensive1 RuneAquaticOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneAquaticOffensive1;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06002113 RID: 8467 RVA: 0x00049C59 File Offset: 0x00047E59
		[JsonIgnore]
		public StatusCode.RuneAquaticDefensive1 RuneAquaticDefensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneAquaticDefensive1;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06002114 RID: 8468 RVA: 0x00049C66 File Offset: 0x00047E66
		[JsonIgnore]
		public StatusCode.RuneAquaticHybrid1 RuneAquaticHybrid1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneAquaticHybrid1;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06002115 RID: 8469 RVA: 0x00049C73 File Offset: 0x00047E73
		[JsonIgnore]
		public StatusCode.RuneBeastOffensive1 RuneBeastOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBeastOffensive1;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06002116 RID: 8470 RVA: 0x00049C80 File Offset: 0x00047E80
		[JsonIgnore]
		public StatusCode.RuneBeastDefensive1 RuneBeastDefensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBeastDefensive1;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06002117 RID: 8471 RVA: 0x00049C8D File Offset: 0x00047E8D
		[JsonIgnore]
		public StatusCode.RuneBeastUtility1 RuneBeastUtility1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBeastUtility1;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06002118 RID: 8472 RVA: 0x00049C9A File Offset: 0x00047E9A
		[JsonIgnore]
		public StatusCode.RuneBeastHybrid1 RuneBeastHybrid1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBeastHybrid1;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x00049CA7 File Offset: 0x00047EA7
		[JsonIgnore]
		public StatusCode.RunePlantOffensive1 RunePlantOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RunePlantOffensive1;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x0600211A RID: 8474 RVA: 0x00049CB4 File Offset: 0x00047EB4
		[JsonIgnore]
		public StatusCode.RunePlantDefensive1 RunePlantDefensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RunePlantDefensive1;
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x0600211B RID: 8475 RVA: 0x00049CC1 File Offset: 0x00047EC1
		[JsonIgnore]
		public StatusCode.RuneNeutralOffensive1 RuneNeutralOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneNeutralOffensive1;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x0600211C RID: 8476 RVA: 0x00049CCE File Offset: 0x00047ECE
		[JsonIgnore]
		public StatusCode.EnergyBoost EnergyBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.EnergyBoost;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600211D RID: 8477 RVA: 0x00049CDB File Offset: 0x00047EDB
		[JsonIgnore]
		public StatusCode.RunePlantUtility1 RunePlantUtility1Variant
		{
			get
			{
				return this.Variant as StatusCode.RunePlantUtility1;
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x0600211E RID: 8478 RVA: 0x00049CE8 File Offset: 0x00047EE8
		[JsonIgnore]
		public StatusCode.HealingIncrement HealingIncrementVariant
		{
			get
			{
				return this.Variant as StatusCode.HealingIncrement;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x0600211F RID: 8479 RVA: 0x00049CF5 File Offset: 0x00047EF5
		[JsonIgnore]
		public StatusCode.RuneBirdDefensive1 RuneBirdDefensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBirdDefensive1;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x00049D02 File Offset: 0x00047F02
		[JsonIgnore]
		public StatusCode.RuneBirdHybrid1 RuneBirdHybrid1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBirdHybrid1;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06002121 RID: 8481 RVA: 0x00049D0F File Offset: 0x00047F0F
		[JsonIgnore]
		public StatusCode.Feather FeatherVariant
		{
			get
			{
				return this.Variant as StatusCode.Feather;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06002122 RID: 8482 RVA: 0x00049D1C File Offset: 0x00047F1C
		[JsonIgnore]
		public StatusCode.RuneBirdOffensive1 RuneBirdOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBirdOffensive1;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06002123 RID: 8483 RVA: 0x00049D29 File Offset: 0x00047F29
		[JsonIgnore]
		public StatusCode.RuneBirdUtility1 RuneBirdUtility1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBirdUtility1;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06002124 RID: 8484 RVA: 0x00049D36 File Offset: 0x00047F36
		[JsonIgnore]
		public StatusCode.RuneBugOffensive1 RuneBugOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBugOffensive1;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06002125 RID: 8485 RVA: 0x00049D43 File Offset: 0x00047F43
		[JsonIgnore]
		public StatusCode.RuneBugDefensive1 RuneBugDefensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBugDefensive1;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x00049D50 File Offset: 0x00047F50
		[JsonIgnore]
		public StatusCode.RuneBugHybrid1 RuneBugHybrid1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBugHybrid1;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06002127 RID: 8487 RVA: 0x00049D5D File Offset: 0x00047F5D
		[JsonIgnore]
		public StatusCode.RuneBugUtility1 RuneBugUtility1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneBugUtility1;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06002128 RID: 8488 RVA: 0x00049D6A File Offset: 0x00047F6A
		[JsonIgnore]
		public StatusCode.RuneReptileOffensive1 RuneReptileOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneReptileOffensive1;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x00049D77 File Offset: 0x00047F77
		[JsonIgnore]
		public StatusCode.RuneReptileDefensive1 RuneReptileDefensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneReptileDefensive1;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x00049D84 File Offset: 0x00047F84
		[JsonIgnore]
		public StatusCode.RuneReptileHybrid1 RuneReptileHybrid1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneReptileHybrid1;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x0600212B RID: 8491 RVA: 0x00049D91 File Offset: 0x00047F91
		[JsonIgnore]
		public StatusCode.RuneReptileUtility1 RuneReptileUtility1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneReptileUtility1;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x00049D9E File Offset: 0x00047F9E
		[JsonIgnore]
		public StatusCode.RuneMechOffensive1 RuneMechOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneMechOffensive1;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x00049DAB File Offset: 0x00047FAB
		[JsonIgnore]
		public StatusCode.RuneMechHybrid1 RuneMechHybrid1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneMechHybrid1;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x0600212E RID: 8494 RVA: 0x00049DB8 File Offset: 0x00047FB8
		[JsonIgnore]
		public StatusCode.RuneMechDefensive1 RuneMechDefensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneMechDefensive1;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x0600212F RID: 8495 RVA: 0x00049DC5 File Offset: 0x00047FC5
		[JsonIgnore]
		public StatusCode.RuneDawnOffensive1 RuneDawnOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneDawnOffensive1;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06002130 RID: 8496 RVA: 0x00049DD2 File Offset: 0x00047FD2
		[JsonIgnore]
		public StatusCode.RuneDawnDefensive1 RuneDawnDefensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneDawnDefensive1;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06002131 RID: 8497 RVA: 0x00049DDF File Offset: 0x00047FDF
		[JsonIgnore]
		public StatusCode.RuneDawnHybrid1 RuneDawnHybrid1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneDawnHybrid1;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06002132 RID: 8498 RVA: 0x00049DEC File Offset: 0x00047FEC
		[JsonIgnore]
		public StatusCode.RuneDawnUtility1 RuneDawnUtility1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneDawnUtility1;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06002133 RID: 8499 RVA: 0x00049DF9 File Offset: 0x00047FF9
		[JsonIgnore]
		public StatusCode.RuneDuskDefensive1 RuneDuskDefensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneDuskDefensive1;
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x00049E06 File Offset: 0x00048006
		[JsonIgnore]
		public StatusCode.RuneDuskHybrid1 RuneDuskHybrid1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneDuskHybrid1;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06002135 RID: 8501 RVA: 0x00049E13 File Offset: 0x00048013
		[JsonIgnore]
		public StatusCode.RuneDuskOffensive1 RuneDuskOffensive1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneDuskOffensive1;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06002136 RID: 8502 RVA: 0x00049E20 File Offset: 0x00048020
		[JsonIgnore]
		public StatusCode.RuneDuskUtility1 RuneDuskUtility1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneDuskUtility1;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06002137 RID: 8503 RVA: 0x00049E2D File Offset: 0x0004802D
		[JsonIgnore]
		public StatusCode.Immortal ImmortalVariant
		{
			get
			{
				return this.Variant as StatusCode.Immortal;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x00049E3A File Offset: 0x0004803A
		[JsonIgnore]
		public StatusCode.Bubble BubbleVariant
		{
			get
			{
				return this.Variant as StatusCode.Bubble;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06002139 RID: 8505 RVA: 0x00049E47 File Offset: 0x00048047
		[JsonIgnore]
		public StatusCode.BubbleBomb BubbleBombVariant
		{
			get
			{
				return this.Variant as StatusCode.BubbleBomb;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x00049E54 File Offset: 0x00048054
		[JsonIgnore]
		public StatusCode.Doubt DoubtVariant
		{
			get
			{
				return this.Variant as StatusCode.Doubt;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x0600213B RID: 8507 RVA: 0x00049E61 File Offset: 0x00048061
		[JsonIgnore]
		public StatusCode.Silence SilenceVariant
		{
			get
			{
				return this.Variant as StatusCode.Silence;
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x00049E6E File Offset: 0x0004806E
		[JsonIgnore]
		public StatusCode.CardEnergyInFury CardEnergyInFuryVariant
		{
			get
			{
				return this.Variant as StatusCode.CardEnergyInFury;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x00049E7B File Offset: 0x0004807B
		[JsonIgnore]
		public StatusCode.DeathMark DeathMarkVariant
		{
			get
			{
				return this.Variant as StatusCode.DeathMark;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x00049E88 File Offset: 0x00048088
		[JsonIgnore]
		public StatusCode.Mavis MavisVariant
		{
			get
			{
				return this.Variant as StatusCode.Mavis;
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x0600213F RID: 8511 RVA: 0x00049E95 File Offset: 0x00048095
		[JsonIgnore]
		public StatusCode.AttackedSelfDamageBoost AttackedSelfDamageBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.AttackedSelfDamageBoost;
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x00049EA2 File Offset: 0x000480A2
		[JsonIgnore]
		public StatusCode.AttackedAddPureWater AttackedAddPureWaterVariant
		{
			get
			{
				return this.Variant as StatusCode.AttackedAddPureWater;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06002141 RID: 8513 RVA: 0x00049EAF File Offset: 0x000480AF
		[JsonIgnore]
		public StatusCode.DamageBlock DamageBlockVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageBlock;
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x00049EBC File Offset: 0x000480BC
		[JsonIgnore]
		public StatusCode.AttackedOpponentDiscardShuffleGoo AttackedOpponentDiscardShuffleGooVariant
		{
			get
			{
				return this.Variant as StatusCode.AttackedOpponentDiscardShuffleGoo;
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06002143 RID: 8515 RVA: 0x00049EC9 File Offset: 0x000480C9
		[JsonIgnore]
		public StatusCode.BanishedShield BanishedShieldVariant
		{
			get
			{
				return this.Variant as StatusCode.BanishedShield;
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x00049ED6 File Offset: 0x000480D6
		[JsonIgnore]
		public StatusCode.BanishedHeal BanishedHealVariant
		{
			get
			{
				return this.Variant as StatusCode.BanishedHeal;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x00049EE3 File Offset: 0x000480E3
		[JsonIgnore]
		public StatusCode.NonMultihitBoost NonMultihitBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.NonMultihitBoost;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x00049EF0 File Offset: 0x000480F0
		[JsonIgnore]
		public StatusCode.Sparrow SparrowVariant
		{
			get
			{
				return this.Variant as StatusCode.Sparrow;
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06002147 RID: 8519 RVA: 0x00049EFD File Offset: 0x000480FD
		[JsonIgnore]
		public StatusCode.FruitSloth FruitSlothVariant
		{
			get
			{
				return this.Variant as StatusCode.FruitSloth;
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x00049F0A File Offset: 0x0004810A
		[JsonIgnore]
		public StatusCode.DamageSummon DamageSummonVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageSummon;
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x00049F17 File Offset: 0x00048117
		[JsonIgnore]
		public StatusCode.Clover CloverVariant
		{
			get
			{
				return this.Variant as StatusCode.Clover;
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x00049F24 File Offset: 0x00048124
		[JsonIgnore]
		public StatusCode.ShieldBrokenDamageBoost ShieldBrokenDamageBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldBrokenDamageBoost;
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x00049F31 File Offset: 0x00048131
		[JsonIgnore]
		public StatusCode.TakenDamageReduction TakenDamageReductionVariant
		{
			get
			{
				return this.Variant as StatusCode.TakenDamageReduction;
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x00049F3E File Offset: 0x0004813E
		[JsonIgnore]
		public StatusCode.ReflectShieldbase ReflectShieldbaseVariant
		{
			get
			{
				return this.Variant as StatusCode.ReflectShieldbase;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x00049F4B File Offset: 0x0004814B
		[JsonIgnore]
		public StatusCode.RetainAddPacu RetainAddPacuVariant
		{
			get
			{
				return this.Variant as StatusCode.RetainAddPacu;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x0600214E RID: 8526 RVA: 0x00049F58 File Offset: 0x00048158
		[JsonIgnore]
		public StatusCode.Meditate MeditateVariant
		{
			get
			{
				return this.Variant as StatusCode.Meditate;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x00049F65 File Offset: 0x00048165
		[JsonIgnore]
		public StatusCode.Cleanse CleanseVariant
		{
			get
			{
				return this.Variant as StatusCode.Cleanse;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06002150 RID: 8528 RVA: 0x00049F72 File Offset: 0x00048172
		[JsonIgnore]
		public StatusCode.RetainBonusShield RetainBonusShieldVariant
		{
			get
			{
				return this.Variant as StatusCode.RetainBonusShield;
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x00049F7F File Offset: 0x0004817F
		[JsonIgnore]
		public StatusCode.RetainBonusHeal RetainBonusHealVariant
		{
			get
			{
				return this.Variant as StatusCode.RetainBonusHeal;
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06002152 RID: 8530 RVA: 0x00049F8C File Offset: 0x0004818C
		[JsonIgnore]
		public StatusCode.RetainBonusRage RetainBonusRageVariant
		{
			get
			{
				return this.Variant as StatusCode.RetainBonusRage;
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x00049F99 File Offset: 0x00048199
		[JsonIgnore]
		public StatusCode.EnergyBoostEvenRound EnergyBoostEvenRoundVariant
		{
			get
			{
				return this.Variant as StatusCode.EnergyBoostEvenRound;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06002154 RID: 8532 RVA: 0x00049FA6 File Offset: 0x000481A6
		[JsonIgnore]
		public StatusCode.ShieldDamageAbsorb ShieldDamageAbsorbVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldDamageAbsorb;
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x00049FB3 File Offset: 0x000481B3
		[JsonIgnore]
		public StatusCode.DamageReflection DamageReflectionVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageReflection;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x00049FC0 File Offset: 0x000481C0
		[JsonIgnore]
		public StatusCode.DamageBonusPerDeadAlly DamageBonusPerDeadAllyVariant
		{
			get
			{
				return this.Variant as StatusCode.DamageBonusPerDeadAlly;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x00049FCD File Offset: 0x000481CD
		[JsonIgnore]
		public StatusCode.Revival RevivalVariant
		{
			get
			{
				return this.Variant as StatusCode.Revival;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x00049FDA File Offset: 0x000481DA
		[JsonIgnore]
		public StatusCode.SelfDestruction SelfDestructionVariant
		{
			get
			{
				return this.Variant as StatusCode.SelfDestruction;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x00049FE7 File Offset: 0x000481E7
		[JsonIgnore]
		public StatusCode.BleedingTaunt BleedingTauntVariant
		{
			get
			{
				return this.Variant as StatusCode.BleedingTaunt;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x0600215A RID: 8538 RVA: 0x00049FF4 File Offset: 0x000481F4
		[JsonIgnore]
		public StatusCode.NatureProtection NatureProtectionVariant
		{
			get
			{
				return this.Variant as StatusCode.NatureProtection;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x0600215B RID: 8539 RVA: 0x0004A001 File Offset: 0x00048201
		[JsonIgnore]
		public StatusCode.WolfPack WolfPackVariant
		{
			get
			{
				return this.Variant as StatusCode.WolfPack;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x0600215C RID: 8540 RVA: 0x0004A00E File Offset: 0x0004820E
		[JsonIgnore]
		public StatusCode.ShieldBrokenAddGoo ShieldBrokenAddGooVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldBrokenAddGoo;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x0004A01B File Offset: 0x0004821B
		[JsonIgnore]
		public StatusCode.Regrow RegrowVariant
		{
			get
			{
				return this.Variant as StatusCode.Regrow;
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x0600215E RID: 8542 RVA: 0x0004A028 File Offset: 0x00048228
		[JsonIgnore]
		public StatusCode.ExplodeAndShuffleGoo ExplodeAndShuffleGooVariant
		{
			get
			{
				return this.Variant as StatusCode.ExplodeAndShuffleGoo;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x0600215F RID: 8543 RVA: 0x0004A035 File Offset: 0x00048235
		[JsonIgnore]
		public StatusCode.ExplodeAndApplySleep ExplodeAndApplySleepVariant
		{
			get
			{
				return this.Variant as StatusCode.ExplodeAndApplySleep;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06002160 RID: 8544 RVA: 0x0004A042 File Offset: 0x00048242
		[JsonIgnore]
		public StatusCode.ExplodeAndDealDmg ExplodeAndDealDmgVariant
		{
			get
			{
				return this.Variant as StatusCode.ExplodeAndDealDmg;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x0004A04F File Offset: 0x0004824F
		[JsonIgnore]
		public StatusCode.AttackBlock AttackBlockVariant
		{
			get
			{
				return this.Variant as StatusCode.AttackBlock;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x0004A05C File Offset: 0x0004825C
		[JsonIgnore]
		public StatusCode.TurnScaling TurnScalingVariant
		{
			get
			{
				return this.Variant as StatusCode.TurnScaling;
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x0004A069 File Offset: 0x00048269
		[JsonIgnore]
		public StatusCode.MavisCardEnergy MavisCardEnergyVariant
		{
			get
			{
				return this.Variant as StatusCode.MavisCardEnergy;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x0004A076 File Offset: 0x00048276
		[JsonIgnore]
		public StatusCode.IgnoreSecret IgnoreSecretVariant
		{
			get
			{
				return this.Variant as StatusCode.IgnoreSecret;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x0004A083 File Offset: 0x00048283
		[JsonIgnore]
		public StatusCode.PoisonResistance PoisonResistanceVariant
		{
			get
			{
				return this.Variant as StatusCode.PoisonResistance;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x0004A090 File Offset: 0x00048290
		[JsonIgnore]
		public StatusCode.RunePlantHybrid1 RunePlantHybrid1Variant
		{
			get
			{
				return this.Variant as StatusCode.RunePlantHybrid1;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x0004A09D File Offset: 0x0004829D
		[JsonIgnore]
		public StatusCode.RuneAquaUtility1 RuneAquaUtility1Variant
		{
			get
			{
				return this.Variant as StatusCode.RuneAquaUtility1;
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06002168 RID: 8552 RVA: 0x0004A0AA File Offset: 0x000482AA
		[JsonIgnore]
		public StatusCode.RemoveLeaf RemoveLeafVariant
		{
			get
			{
				return this.Variant as StatusCode.RemoveLeaf;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x0004A0B7 File Offset: 0x000482B7
		[JsonIgnore]
		public StatusCode.ShieldBoostPct ShieldBoostPctVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldBoostPct;
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x0600216A RID: 8554 RVA: 0x0004A0C4 File Offset: 0x000482C4
		[JsonIgnore]
		public StatusCode.BloodMoonActivation BloodMoonActivationVariant
		{
			get
			{
				return this.Variant as StatusCode.BloodMoonActivation;
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x0600216B RID: 8555 RVA: 0x0004A0D1 File Offset: 0x000482D1
		[JsonIgnore]
		public StatusCode.BleedHpAbove BleedHpAboveVariant
		{
			get
			{
				return this.Variant as StatusCode.BleedHpAbove;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x0600216C RID: 8556 RVA: 0x0004A0DE File Offset: 0x000482DE
		[JsonIgnore]
		public StatusCode.SingleAttackBoost SingleAttackBoostVariant
		{
			get
			{
				return this.Variant as StatusCode.SingleAttackBoost;
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x0004A0EB File Offset: 0x000482EB
		[JsonIgnore]
		public StatusCode.ShieldBrokenDamageBoostTeammates ShieldBrokenDamageBoostTeammatesVariant
		{
			get
			{
				return this.Variant as StatusCode.ShieldBrokenDamageBoostTeammates;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x0600216E RID: 8558 RVA: 0x0004A0F8 File Offset: 0x000482F8
		[JsonIgnore]
		public StatusCode.AttackedSelfDamageBoostTeammates AttackedSelfDamageBoostTeammatesVariant
		{
			get
			{
				return this.Variant as StatusCode.AttackedSelfDamageBoostTeammates;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x0004A105 File Offset: 0x00048305
		[JsonIgnore]
		public StatusCode.TutorialPve TutorialPveVariant
		{
			get
			{
				return this.Variant as StatusCode.TutorialPve;
			}
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x0004A112 File Offset: 0x00048312
		public StatusCode(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x0004A11C File Offset: 0x0004831C
		public StatusCode(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new StatusCode.Poison(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new StatusCode.AttackCounter(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new StatusCode.Sleep(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new StatusCode.Pumpkin(this.Path.GetNested(3U));
				return;
			case 5U:
				this.Variant = new StatusCode.DamageIncrement(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new StatusCode.WateringCan(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new StatusCode.Cottontail(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new StatusCode.Carrot(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new StatusCode.EnergyGain(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new StatusCode.SummonCounter(this.Path.GetNested(10U));
				return;
			case 11U:
				this.Variant = new StatusCode.Mushroom(this.Path.GetNested(11U));
				return;
			case 13U:
				this.Variant = new StatusCode.Timber(this.Path.GetNested(13U));
				return;
			case 14U:
				this.Variant = new StatusCode.Taunt(this.Path.GetNested(14U));
				return;
			case 16U:
				this.Variant = new StatusCode.Robin(this.Path.GetNested(16U));
				return;
			case 17U:
				this.Variant = new StatusCode.Weak(this.Path.GetNested(17U));
				return;
			case 18U:
				this.Variant = new StatusCode.Fear(this.Path.GetNested(18U));
				return;
			case 19U:
				this.Variant = new StatusCode.Bleed(this.Path.GetNested(19U));
				return;
			case 20U:
				this.Variant = new StatusCode.Jinx(this.Path.GetNested(20U));
				return;
			case 21U:
				this.Variant = new StatusCode.Kingfisher(this.Path.GetNested(21U));
				return;
			case 22U:
				this.Variant = new StatusCode.SnailShell(this.Path.GetNested(22U));
				return;
			case 23U:
				this.Variant = new StatusCode.FishSnack(this.Path.GetNested(23U));
				return;
			case 24U:
				this.Variant = new StatusCode.SecretFear(this.Path.GetNested(24U));
				return;
			case 25U:
				this.Variant = new StatusCode.Sakura(this.Path.GetNested(25U));
				return;
			case 26U:
				this.Variant = new StatusCode.Hermit(this.Path.GetNested(26U));
				return;
			case 27U:
				this.Variant = new StatusCode.Fragile(this.Path.GetNested(27U));
				return;
			case 28U:
				this.Variant = new StatusCode.Thorn(this.Path.GetNested(28U));
				return;
			case 29U:
				this.Variant = new StatusCode.Bumpy(this.Path.GetNested(29U));
				return;
			case 30U:
				this.Variant = new StatusCode.SnakeJar(this.Path.GetNested(30U));
				return;
			case 31U:
				this.Variant = new StatusCode.DamageBoost(this.Path.GetNested(31U));
				return;
			case 32U:
				this.Variant = new StatusCode.Showering(this.Path.GetNested(32U));
				return;
			case 33U:
				this.Variant = new StatusCode.Regeneration(this.Path.GetNested(33U));
				return;
			case 34U:
				this.Variant = new StatusCode.Bloodlust(this.Path.GetNested(34U));
				return;
			case 35U:
				this.Variant = new StatusCode.Stalwart(this.Path.GetNested(35U));
				return;
			case 36U:
				this.Variant = new StatusCode.CardDrawer(this.Path.GetNested(36U));
				return;
			case 37U:
				this.Variant = new StatusCode.Barricade(this.Path.GetNested(37U));
				return;
			case 38U:
				this.Variant = new StatusCode.FuryStrikes(this.Path.GetNested(38U));
				return;
			case 39U:
				this.Variant = new StatusCode.StackingUp(this.Path.GetNested(39U));
				return;
			case 40U:
				this.Variant = new StatusCode.AutoShield(this.Path.GetNested(40U));
				return;
			case 41U:
				this.Variant = new StatusCode.OneTwoThree(this.Path.GetNested(41U));
				return;
			case 42U:
				this.Variant = new StatusCode.Burn(this.Path.GetNested(42U));
				return;
			case 43U:
				this.Variant = new StatusCode.DamageAscent(this.Path.GetNested(43U));
				return;
			case 44U:
				this.Variant = new StatusCode.DrawPromotion(this.Path.GetNested(44U));
				return;
			case 45U:
				this.Variant = new StatusCode.HealingBoost(this.Path.GetNested(45U));
				return;
			case 46U:
				this.Variant = new StatusCode.HealingUp(this.Path.GetNested(46U));
				return;
			case 47U:
				this.Variant = new StatusCode.DamageUp(this.Path.GetNested(47U));
				return;
			case 48U:
				this.Variant = new StatusCode.Vulnerable(this.Path.GetNested(48U));
				return;
			case 49U:
				this.Variant = new StatusCode.HealingAscent(this.Path.GetNested(49U));
				return;
			case 50U:
				this.Variant = new StatusCode.HealBlock(this.Path.GetNested(50U));
				return;
			case 51U:
				this.Variant = new StatusCode.HealingReduction(this.Path.GetNested(51U));
				return;
			case 52U:
				this.Variant = new StatusCode.HealingDown(this.Path.GetNested(52U));
				return;
			case 53U:
				this.Variant = new StatusCode.HealingDescent(this.Path.GetNested(53U));
				return;
			case 54U:
				this.Variant = new StatusCode.DamageReduction(this.Path.GetNested(54U));
				return;
			case 55U:
				this.Variant = new StatusCode.DamageDown(this.Path.GetNested(55U));
				return;
			case 56U:
				this.Variant = new StatusCode.DamageDescent(this.Path.GetNested(56U));
				return;
			case 58U:
				this.Variant = new StatusCode.Salve(this.Path.GetNested(58U));
				return;
			case 59U:
				this.Variant = new StatusCode.ShieldBoost(this.Path.GetNested(59U));
				return;
			case 60U:
				this.Variant = new StatusCode.ShieldUp(this.Path.GetNested(60U));
				return;
			case 61U:
				this.Variant = new StatusCode.ShieldAscent(this.Path.GetNested(61U));
				return;
			case 62U:
				this.Variant = new StatusCode.Lifesteal(this.Path.GetNested(62U));
				return;
			case 63U:
				this.Variant = new StatusCode.ShieldReduction(this.Path.GetNested(63U));
				return;
			case 64U:
				this.Variant = new StatusCode.ShieldDown(this.Path.GetNested(64U));
				return;
			case 65U:
				this.Variant = new StatusCode.ShieldDescent(this.Path.GetNested(65U));
				return;
			case 66U:
				this.Variant = new StatusCode.ImpendingShield(this.Path.GetNested(66U));
				return;
			case 67U:
				this.Variant = new StatusCode.Rusty(this.Path.GetNested(67U));
				return;
			case 68U:
				this.Variant = new StatusCode.Stunned(this.Path.GetNested(68U));
				return;
			case 69U:
				this.Variant = new StatusCode.Hex(this.Path.GetNested(69U));
				return;
			case 70U:
				this.Variant = new StatusCode.Stealth(this.Path.GetNested(70U));
				return;
			case 71U:
				this.Variant = new StatusCode.Stumble(this.Path.GetNested(71U));
				return;
			case 72U:
				this.Variant = new StatusCode.DrawBinding(this.Path.GetNested(72U));
				return;
			case 73U:
				this.Variant = new StatusCode.Cleanser(this.Path.GetNested(73U));
				return;
			case 74U:
				this.Variant = new StatusCode.Disarmed(this.Path.GetNested(74U));
				return;
			case 75U:
				this.Variant = new StatusCode.OrderOfMerit(this.Path.GetNested(75U));
				return;
			case 76U:
				this.Variant = new StatusCode.Bang(this.Path.GetNested(76U));
				return;
			case 77U:
				this.Variant = new StatusCode.PoisonSpit(this.Path.GetNested(77U));
				return;
			case 78U:
				this.Variant = new StatusCode.SmallFrill(this.Path.GetNested(78U));
				return;
			case 79U:
				this.Variant = new StatusCode.TinyTurtle(this.Path.GetNested(79U));
				return;
			case 80U:
				this.Variant = new StatusCode.GranmaFan(this.Path.GetNested(80U));
				return;
			case 81U:
				this.Variant = new StatusCode.FeatherFan(this.Path.GetNested(81U));
				return;
			case 82U:
				this.Variant = new StatusCode.Swirl(this.Path.GetNested(82U));
				return;
			case 83U:
				this.Variant = new StatusCode.GreenThorns(this.Path.GetNested(83U));
				return;
			case 84U:
				this.Variant = new StatusCode.IndianStar(this.Path.GetNested(84U));
				return;
			case 85U:
				this.Variant = new StatusCode.WallGecko(this.Path.GetNested(85U));
				return;
			case 86U:
				this.Variant = new StatusCode.TinyDino(this.Path.GetNested(86U));
				return;
			case 87U:
				this.Variant = new StatusCode.Fury(this.Path.GetNested(87U));
				return;
			case 88U:
				this.Variant = new StatusCode.Rage(this.Path.GetNested(88U));
				return;
			case 89U:
				this.Variant = new StatusCode.Belieber(this.Path.GetNested(89U));
				return;
			case 90U:
				this.Variant = new StatusCode.Zen(this.Path.GetNested(90U));
				return;
			case 91U:
				this.Variant = new StatusCode.Lethal(this.Path.GetNested(91U));
				return;
			case 93U:
				this.Variant = new StatusCode.EarBreathing(this.Path.GetNested(93U));
				return;
			case 94U:
				this.Variant = new StatusCode.Earwing(this.Path.GetNested(94U));
				return;
			case 95U:
				this.Variant = new StatusCode.Pupae(this.Path.GetNested(95U));
				return;
			case 96U:
				this.Variant = new StatusCode.ThornyCaterpillar(this.Path.GetNested(96U));
				return;
			case 97U:
				this.Variant = new StatusCode.Perch(this.Path.GetNested(97U));
				return;
			case 98U:
				this.Variant = new StatusCode.TinyFan(this.Path.GetNested(98U));
				return;
			case 99U:
				this.Variant = new StatusCode.Gero(this.Path.GetNested(99U));
				return;
			case 100U:
				this.Variant = new StatusCode.Clamshell(this.Path.GetNested(100U));
				return;
			case 101U:
				this.Variant = new StatusCode.Leafy(this.Path.GetNested(101U));
				return;
			case 102U:
				this.Variant = new StatusCode.Sponge(this.Path.GetNested(102U));
				return;
			case 103U:
				this.Variant = new StatusCode.PotatoLeaf(this.Path.GetNested(103U));
				return;
			case 104U:
				this.Variant = new StatusCode.WingHorn(this.Path.GetNested(104U));
				return;
			case 105U:
				this.Variant = new StatusCode.CardRemoval(this.Path.GetNested(105U));
				return;
			case 106U:
				this.Variant = new StatusCode.BloodMoon(this.Path.GetNested(106U));
				return;
			case 107U:
				this.Variant = new StatusCode.MultihitBoost(this.Path.GetNested(107U));
				return;
			case 108U:
				this.Variant = new StatusCode.LadybugGoggles(this.Path.GetNested(108U));
				return;
			case 109U:
				this.Variant = new StatusCode.AquaticBaby(this.Path.GetNested(109U));
				return;
			case 110U:
				this.Variant = new StatusCode.Foxy(this.Path.GetNested(110U));
				return;
			case 111U:
				this.Variant = new StatusCode.MysterySeed(this.Path.GetNested(111U));
				return;
			case 112U:
				this.Variant = new StatusCode.TetrixCleanser(this.Path.GetNested(112U));
				return;
			case 113U:
				this.Variant = new StatusCode.CursedDollHeal(this.Path.GetNested(113U));
				return;
			case 114U:
				this.Variant = new StatusCode.Phantom(this.Path.GetNested(114U));
				return;
			case 115U:
				this.Variant = new StatusCode.Brimstone(this.Path.GetNested(115U));
				return;
			case 116U:
				this.Variant = new StatusCode.AttackedWeak(this.Path.GetNested(116U));
				return;
			case 117U:
				this.Variant = new StatusCode.CursedDollShield(this.Path.GetNested(117U));
				return;
			case 118U:
				this.Variant = new StatusCode.TetrixDamageBoost(this.Path.GetNested(118U));
				return;
			case 119U:
				this.Variant = new StatusCode.Leaf(this.Path.GetNested(119U));
				return;
			case 120U:
				this.Variant = new StatusCode.SummonHpBoost(this.Path.GetNested(120U));
				return;
			case 121U:
				this.Variant = new StatusCode.DamageFromSummon(this.Path.GetNested(121U));
				return;
			case 122U:
				this.Variant = new StatusCode.HpRecover(this.Path.GetNested(122U));
				return;
			case 123U:
				this.Variant = new StatusCode.AttackClassBonus(this.Path.GetNested(123U));
				return;
			case 124U:
				this.Variant = new StatusCode.ShieldClassBonus(this.Path.GetNested(124U));
				return;
			case 125U:
				this.Variant = new StatusCode.HealClassBonus(this.Path.GetNested(125U));
				return;
			case 126U:
				this.Variant = new StatusCode.RuneAquaticOffensive1(this.Path.GetNested(126U));
				return;
			case 127U:
				this.Variant = new StatusCode.RuneAquaticDefensive1(this.Path.GetNested(127U));
				return;
			case 128U:
				this.Variant = new StatusCode.RuneAquaticHybrid1(this.Path.GetNested(128U));
				return;
			case 129U:
				this.Variant = new StatusCode.RuneBeastOffensive1(this.Path.GetNested(129U));
				return;
			case 130U:
				this.Variant = new StatusCode.RuneBeastDefensive1(this.Path.GetNested(130U));
				return;
			case 131U:
				this.Variant = new StatusCode.RuneBeastUtility1(this.Path.GetNested(131U));
				return;
			case 132U:
				this.Variant = new StatusCode.RuneBeastHybrid1(this.Path.GetNested(132U));
				return;
			case 133U:
				this.Variant = new StatusCode.RunePlantOffensive1(this.Path.GetNested(133U));
				return;
			case 134U:
				this.Variant = new StatusCode.RunePlantDefensive1(this.Path.GetNested(134U));
				return;
			case 135U:
				this.Variant = new StatusCode.RuneNeutralOffensive1(this.Path.GetNested(135U));
				return;
			case 136U:
				this.Variant = new StatusCode.EnergyBoost(this.Path.GetNested(136U));
				return;
			case 137U:
				this.Variant = new StatusCode.RunePlantUtility1(this.Path.GetNested(137U));
				return;
			case 138U:
				this.Variant = new StatusCode.HealingIncrement(this.Path.GetNested(138U));
				return;
			case 139U:
				this.Variant = new StatusCode.RuneBirdDefensive1(this.Path.GetNested(139U));
				return;
			case 140U:
				this.Variant = new StatusCode.RuneBirdHybrid1(this.Path.GetNested(140U));
				return;
			case 141U:
				this.Variant = new StatusCode.Feather(this.Path.GetNested(141U));
				return;
			case 142U:
				this.Variant = new StatusCode.RuneBirdOffensive1(this.Path.GetNested(142U));
				return;
			case 143U:
				this.Variant = new StatusCode.RuneBirdUtility1(this.Path.GetNested(143U));
				return;
			case 144U:
				this.Variant = new StatusCode.RuneBugOffensive1(this.Path.GetNested(144U));
				return;
			case 145U:
				this.Variant = new StatusCode.RuneBugDefensive1(this.Path.GetNested(145U));
				return;
			case 146U:
				this.Variant = new StatusCode.RuneBugHybrid1(this.Path.GetNested(146U));
				return;
			case 147U:
				this.Variant = new StatusCode.RuneBugUtility1(this.Path.GetNested(147U));
				return;
			case 148U:
				this.Variant = new StatusCode.RuneReptileOffensive1(this.Path.GetNested(148U));
				return;
			case 149U:
				this.Variant = new StatusCode.RuneReptileDefensive1(this.Path.GetNested(149U));
				return;
			case 150U:
				this.Variant = new StatusCode.RuneReptileHybrid1(this.Path.GetNested(150U));
				return;
			case 151U:
				this.Variant = new StatusCode.RuneReptileUtility1(this.Path.GetNested(151U));
				return;
			case 152U:
				this.Variant = new StatusCode.RuneMechOffensive1(this.Path.GetNested(152U));
				return;
			case 153U:
				this.Variant = new StatusCode.RuneMechHybrid1(this.Path.GetNested(153U));
				return;
			case 154U:
				this.Variant = new StatusCode.RuneMechDefensive1(this.Path.GetNested(154U));
				return;
			case 155U:
				this.Variant = new StatusCode.RuneDawnOffensive1(this.Path.GetNested(155U));
				return;
			case 156U:
				this.Variant = new StatusCode.RuneDawnDefensive1(this.Path.GetNested(156U));
				return;
			case 157U:
				this.Variant = new StatusCode.RuneDawnHybrid1(this.Path.GetNested(157U));
				return;
			case 158U:
				this.Variant = new StatusCode.RuneDawnUtility1(this.Path.GetNested(158U));
				return;
			case 159U:
				this.Variant = new StatusCode.RuneDuskDefensive1(this.Path.GetNested(159U));
				return;
			case 160U:
				this.Variant = new StatusCode.RuneDuskHybrid1(this.Path.GetNested(160U));
				return;
			case 161U:
				this.Variant = new StatusCode.RuneDuskOffensive1(this.Path.GetNested(161U));
				return;
			case 162U:
				this.Variant = new StatusCode.RuneDuskUtility1(this.Path.GetNested(162U));
				return;
			case 163U:
				this.Variant = new StatusCode.Immortal(this.Path.GetNested(163U));
				return;
			case 164U:
				this.Variant = new StatusCode.Bubble(this.Path.GetNested(164U));
				return;
			case 165U:
				this.Variant = new StatusCode.BubbleBomb(this.Path.GetNested(165U));
				return;
			case 166U:
				this.Variant = new StatusCode.Doubt(this.Path.GetNested(166U));
				return;
			case 167U:
				this.Variant = new StatusCode.Silence(this.Path.GetNested(167U));
				return;
			case 168U:
				this.Variant = new StatusCode.CardEnergyInFury(this.Path.GetNested(168U));
				return;
			case 169U:
				this.Variant = new StatusCode.DeathMark(this.Path.GetNested(169U));
				return;
			case 170U:
				this.Variant = new StatusCode.Mavis(this.Path.GetNested(170U));
				return;
			case 171U:
				this.Variant = new StatusCode.AttackedSelfDamageBoost(this.Path.GetNested(171U));
				return;
			case 172U:
				this.Variant = new StatusCode.AttackedAddPureWater(this.Path.GetNested(172U));
				return;
			case 173U:
				this.Variant = new StatusCode.DamageBlock(this.Path.GetNested(173U));
				return;
			case 174U:
				this.Variant = new StatusCode.AttackedOpponentDiscardShuffleGoo(this.Path.GetNested(174U));
				return;
			case 175U:
				this.Variant = new StatusCode.BanishedShield(this.Path.GetNested(175U));
				return;
			case 176U:
				this.Variant = new StatusCode.BanishedHeal(this.Path.GetNested(176U));
				return;
			case 177U:
				this.Variant = new StatusCode.NonMultihitBoost(this.Path.GetNested(177U));
				return;
			case 178U:
				this.Variant = new StatusCode.Sparrow(this.Path.GetNested(178U));
				return;
			case 179U:
				this.Variant = new StatusCode.FruitSloth(this.Path.GetNested(179U));
				return;
			case 180U:
				this.Variant = new StatusCode.DamageSummon(this.Path.GetNested(180U));
				return;
			case 181U:
				this.Variant = new StatusCode.Clover(this.Path.GetNested(181U));
				return;
			case 182U:
				this.Variant = new StatusCode.ShieldBrokenDamageBoost(this.Path.GetNested(182U));
				return;
			case 183U:
				this.Variant = new StatusCode.TakenDamageReduction(this.Path.GetNested(183U));
				return;
			case 184U:
				this.Variant = new StatusCode.ReflectShieldbase(this.Path.GetNested(184U));
				return;
			case 185U:
				this.Variant = new StatusCode.RetainAddPacu(this.Path.GetNested(185U));
				return;
			case 186U:
				this.Variant = new StatusCode.Meditate(this.Path.GetNested(186U));
				return;
			case 187U:
				this.Variant = new StatusCode.Cleanse(this.Path.GetNested(187U));
				return;
			case 188U:
				this.Variant = new StatusCode.RetainBonusShield(this.Path.GetNested(188U));
				return;
			case 189U:
				this.Variant = new StatusCode.RetainBonusHeal(this.Path.GetNested(189U));
				return;
			case 190U:
				this.Variant = new StatusCode.RetainBonusRage(this.Path.GetNested(190U));
				return;
			case 191U:
				this.Variant = new StatusCode.EnergyBoostEvenRound(this.Path.GetNested(191U));
				return;
			case 192U:
				this.Variant = new StatusCode.ShieldDamageAbsorb(this.Path.GetNested(192U));
				return;
			case 193U:
				this.Variant = new StatusCode.DamageReflection(this.Path.GetNested(193U));
				return;
			case 194U:
				this.Variant = new StatusCode.DamageBonusPerDeadAlly(this.Path.GetNested(194U));
				return;
			case 195U:
				this.Variant = new StatusCode.Revival(this.Path.GetNested(195U));
				return;
			case 196U:
				this.Variant = new StatusCode.SelfDestruction(this.Path.GetNested(196U));
				return;
			case 197U:
				this.Variant = new StatusCode.BleedingTaunt(this.Path.GetNested(197U));
				return;
			case 198U:
				this.Variant = new StatusCode.NatureProtection(this.Path.GetNested(198U));
				return;
			case 199U:
				this.Variant = new StatusCode.WolfPack(this.Path.GetNested(199U));
				return;
			case 200U:
				this.Variant = new StatusCode.ShieldBrokenAddGoo(this.Path.GetNested(200U));
				return;
			case 201U:
				this.Variant = new StatusCode.Regrow(this.Path.GetNested(201U));
				return;
			case 202U:
				this.Variant = new StatusCode.ExplodeAndShuffleGoo(this.Path.GetNested(202U));
				return;
			case 203U:
				this.Variant = new StatusCode.ExplodeAndApplySleep(this.Path.GetNested(203U));
				return;
			case 204U:
				this.Variant = new StatusCode.ExplodeAndDealDmg(this.Path.GetNested(204U));
				return;
			case 205U:
				this.Variant = new StatusCode.AttackBlock(this.Path.GetNested(205U));
				return;
			case 206U:
				this.Variant = new StatusCode.TurnScaling(this.Path.GetNested(206U));
				return;
			case 207U:
				this.Variant = new StatusCode.MavisCardEnergy(this.Path.GetNested(207U));
				return;
			case 208U:
				this.Variant = new StatusCode.IgnoreSecret(this.Path.GetNested(208U));
				return;
			case 209U:
				this.Variant = new StatusCode.PoisonResistance(this.Path.GetNested(209U));
				return;
			case 210U:
				this.Variant = new StatusCode.RunePlantHybrid1(this.Path.GetNested(210U));
				return;
			case 211U:
				this.Variant = new StatusCode.RuneAquaUtility1(this.Path.GetNested(211U));
				return;
			case 212U:
				this.Variant = new StatusCode.RemoveLeaf(this.Path.GetNested(212U));
				return;
			case 213U:
				this.Variant = new StatusCode.ShieldBoostPct(this.Path.GetNested(213U));
				return;
			case 214U:
				this.Variant = new StatusCode.BloodMoonActivation(this.Path.GetNested(214U));
				return;
			case 215U:
				this.Variant = new StatusCode.BleedHpAbove(this.Path.GetNested(215U));
				return;
			case 216U:
				this.Variant = new StatusCode.SingleAttackBoost(this.Path.GetNested(216U));
				return;
			case 217U:
				this.Variant = new StatusCode.ShieldBrokenDamageBoostTeammates(this.Path.GetNested(217U));
				return;
			case 218U:
				this.Variant = new StatusCode.AttackedSelfDamageBoostTeammates(this.Path.GetNested(218U));
				return;
			case 219U:
				this.Variant = new StatusCode.TutorialPve(this.Path.GetNested(219U));
				return;
			}
			this.Variant = new StatusCode.Poison(this.Path.GetNested(0U));
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x0004BAE3 File Offset: 0x00049CE3
		public static StatusCode NewPoison(Path path = null)
		{
			return new StatusCode(path, 0U);
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x0004BAEC File Offset: 0x00049CEC
		public static StatusCode NewAttackCounter(Path path = null)
		{
			return new StatusCode(path, 1U);
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x0004BAF5 File Offset: 0x00049CF5
		public static StatusCode NewSleep(Path path = null)
		{
			return new StatusCode(path, 2U);
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x0004BAFE File Offset: 0x00049CFE
		public static StatusCode NewPumpkin(Path path = null)
		{
			return new StatusCode(path, 3U);
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x0004BB07 File Offset: 0x00049D07
		public static StatusCode NewDamageIncrement(Path path = null)
		{
			return new StatusCode(path, 5U);
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x0004BB10 File Offset: 0x00049D10
		public static StatusCode NewWateringCan(Path path = null)
		{
			return new StatusCode(path, 6U);
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x0004BB19 File Offset: 0x00049D19
		public static StatusCode NewCottontail(Path path = null)
		{
			return new StatusCode(path, 7U);
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x0004BB22 File Offset: 0x00049D22
		public static StatusCode NewCarrot(Path path = null)
		{
			return new StatusCode(path, 8U);
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x0004BB2B File Offset: 0x00049D2B
		public static StatusCode NewEnergyGain(Path path = null)
		{
			return new StatusCode(path, 9U);
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x0004BB35 File Offset: 0x00049D35
		public static StatusCode NewSummonCounter(Path path = null)
		{
			return new StatusCode(path, 10U);
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x0004BB3F File Offset: 0x00049D3F
		public static StatusCode NewMushroom(Path path = null)
		{
			return new StatusCode(path, 11U);
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x0004BB49 File Offset: 0x00049D49
		public static StatusCode NewTimber(Path path = null)
		{
			return new StatusCode(path, 13U);
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x0004BB53 File Offset: 0x00049D53
		public static StatusCode NewTaunt(Path path = null)
		{
			return new StatusCode(path, 14U);
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x0004BB5D File Offset: 0x00049D5D
		public static StatusCode NewRobin(Path path = null)
		{
			return new StatusCode(path, 16U);
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x0004BB67 File Offset: 0x00049D67
		public static StatusCode NewWeak(Path path = null)
		{
			return new StatusCode(path, 17U);
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x0004BB71 File Offset: 0x00049D71
		public static StatusCode NewFear(Path path = null)
		{
			return new StatusCode(path, 18U);
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x0004BB7B File Offset: 0x00049D7B
		public static StatusCode NewBleed(Path path = null)
		{
			return new StatusCode(path, 19U);
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x0004BB85 File Offset: 0x00049D85
		public static StatusCode NewJinx(Path path = null)
		{
			return new StatusCode(path, 20U);
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x0004BB8F File Offset: 0x00049D8F
		public static StatusCode NewKingfisher(Path path = null)
		{
			return new StatusCode(path, 21U);
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x0004BB99 File Offset: 0x00049D99
		public static StatusCode NewSnailShell(Path path = null)
		{
			return new StatusCode(path, 22U);
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x0004BBA3 File Offset: 0x00049DA3
		public static StatusCode NewFishSnack(Path path = null)
		{
			return new StatusCode(path, 23U);
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x0004BBAD File Offset: 0x00049DAD
		public static StatusCode NewSecretFear(Path path = null)
		{
			return new StatusCode(path, 24U);
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x0004BBB7 File Offset: 0x00049DB7
		public static StatusCode NewSakura(Path path = null)
		{
			return new StatusCode(path, 25U);
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x0004BBC1 File Offset: 0x00049DC1
		public static StatusCode NewHermit(Path path = null)
		{
			return new StatusCode(path, 26U);
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x0004BBCB File Offset: 0x00049DCB
		public static StatusCode NewFragile(Path path = null)
		{
			return new StatusCode(path, 27U);
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x0004BBD5 File Offset: 0x00049DD5
		public static StatusCode NewThorn(Path path = null)
		{
			return new StatusCode(path, 28U);
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x0004BBDF File Offset: 0x00049DDF
		public static StatusCode NewBumpy(Path path = null)
		{
			return new StatusCode(path, 29U);
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x0004BBE9 File Offset: 0x00049DE9
		public static StatusCode NewSnakeJar(Path path = null)
		{
			return new StatusCode(path, 30U);
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x0004BBF3 File Offset: 0x00049DF3
		public static StatusCode NewDamageBoost(Path path = null)
		{
			return new StatusCode(path, 31U);
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x0004BBFD File Offset: 0x00049DFD
		public static StatusCode NewShowering(Path path = null)
		{
			return new StatusCode(path, 32U);
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x0004BC07 File Offset: 0x00049E07
		public static StatusCode NewRegeneration(Path path = null)
		{
			return new StatusCode(path, 33U);
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x0004BC11 File Offset: 0x00049E11
		public static StatusCode NewBloodlust(Path path = null)
		{
			return new StatusCode(path, 34U);
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x0004BC1B File Offset: 0x00049E1B
		public static StatusCode NewStalwart(Path path = null)
		{
			return new StatusCode(path, 35U);
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x0004BC25 File Offset: 0x00049E25
		public static StatusCode NewCardDrawer(Path path = null)
		{
			return new StatusCode(path, 36U);
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x0004BC2F File Offset: 0x00049E2F
		public static StatusCode NewBarricade(Path path = null)
		{
			return new StatusCode(path, 37U);
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x0004BC39 File Offset: 0x00049E39
		public static StatusCode NewFuryStrikes(Path path = null)
		{
			return new StatusCode(path, 38U);
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x0004BC43 File Offset: 0x00049E43
		public static StatusCode NewStackingUp(Path path = null)
		{
			return new StatusCode(path, 39U);
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x0004BC4D File Offset: 0x00049E4D
		public static StatusCode NewAutoShield(Path path = null)
		{
			return new StatusCode(path, 40U);
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x0004BC57 File Offset: 0x00049E57
		public static StatusCode NewOneTwoThree(Path path = null)
		{
			return new StatusCode(path, 41U);
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x0004BC61 File Offset: 0x00049E61
		public static StatusCode NewBurn(Path path = null)
		{
			return new StatusCode(path, 42U);
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x0004BC6B File Offset: 0x00049E6B
		public static StatusCode NewDamageAscent(Path path = null)
		{
			return new StatusCode(path, 43U);
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x0004BC75 File Offset: 0x00049E75
		public static StatusCode NewDrawPromotion(Path path = null)
		{
			return new StatusCode(path, 44U);
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x0004BC7F File Offset: 0x00049E7F
		public static StatusCode NewHealingBoost(Path path = null)
		{
			return new StatusCode(path, 45U);
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x0004BC89 File Offset: 0x00049E89
		public static StatusCode NewHealingUp(Path path = null)
		{
			return new StatusCode(path, 46U);
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x0004BC93 File Offset: 0x00049E93
		public static StatusCode NewDamageUp(Path path = null)
		{
			return new StatusCode(path, 47U);
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x0004BC9D File Offset: 0x00049E9D
		public static StatusCode NewVulnerable(Path path = null)
		{
			return new StatusCode(path, 48U);
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x0004BCA7 File Offset: 0x00049EA7
		public static StatusCode NewHealingAscent(Path path = null)
		{
			return new StatusCode(path, 49U);
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x0004BCB1 File Offset: 0x00049EB1
		public static StatusCode NewHealBlock(Path path = null)
		{
			return new StatusCode(path, 50U);
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x0004BCBB File Offset: 0x00049EBB
		public static StatusCode NewHealingReduction(Path path = null)
		{
			return new StatusCode(path, 51U);
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x0004BCC5 File Offset: 0x00049EC5
		public static StatusCode NewHealingDown(Path path = null)
		{
			return new StatusCode(path, 52U);
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x0004BCCF File Offset: 0x00049ECF
		public static StatusCode NewHealingDescent(Path path = null)
		{
			return new StatusCode(path, 53U);
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x0004BCD9 File Offset: 0x00049ED9
		public static StatusCode NewDamageReduction(Path path = null)
		{
			return new StatusCode(path, 54U);
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x0004BCE3 File Offset: 0x00049EE3
		public static StatusCode NewDamageDown(Path path = null)
		{
			return new StatusCode(path, 55U);
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x0004BCED File Offset: 0x00049EED
		public static StatusCode NewDamageDescent(Path path = null)
		{
			return new StatusCode(path, 56U);
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x0004BCF7 File Offset: 0x00049EF7
		public static StatusCode NewSalve(Path path = null)
		{
			return new StatusCode(path, 58U);
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x0004BD01 File Offset: 0x00049F01
		public static StatusCode NewShieldBoost(Path path = null)
		{
			return new StatusCode(path, 59U);
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x0004BD0B File Offset: 0x00049F0B
		public static StatusCode NewShieldUp(Path path = null)
		{
			return new StatusCode(path, 60U);
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x0004BD15 File Offset: 0x00049F15
		public static StatusCode NewShieldAscent(Path path = null)
		{
			return new StatusCode(path, 61U);
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x0004BD1F File Offset: 0x00049F1F
		public static StatusCode NewLifesteal(Path path = null)
		{
			return new StatusCode(path, 62U);
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x0004BD29 File Offset: 0x00049F29
		public static StatusCode NewShieldReduction(Path path = null)
		{
			return new StatusCode(path, 63U);
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x0004BD33 File Offset: 0x00049F33
		public static StatusCode NewShieldDown(Path path = null)
		{
			return new StatusCode(path, 64U);
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x0004BD3D File Offset: 0x00049F3D
		public static StatusCode NewShieldDescent(Path path = null)
		{
			return new StatusCode(path, 65U);
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x0004BD47 File Offset: 0x00049F47
		public static StatusCode NewImpendingShield(Path path = null)
		{
			return new StatusCode(path, 66U);
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x0004BD51 File Offset: 0x00049F51
		public static StatusCode NewRusty(Path path = null)
		{
			return new StatusCode(path, 67U);
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x0004BD5B File Offset: 0x00049F5B
		public static StatusCode NewStunned(Path path = null)
		{
			return new StatusCode(path, 68U);
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x0004BD65 File Offset: 0x00049F65
		public static StatusCode NewHex(Path path = null)
		{
			return new StatusCode(path, 69U);
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x0004BD6F File Offset: 0x00049F6F
		public static StatusCode NewStealth(Path path = null)
		{
			return new StatusCode(path, 70U);
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x0004BD79 File Offset: 0x00049F79
		public static StatusCode NewStumble(Path path = null)
		{
			return new StatusCode(path, 71U);
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x0004BD83 File Offset: 0x00049F83
		public static StatusCode NewDrawBinding(Path path = null)
		{
			return new StatusCode(path, 72U);
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x0004BD8D File Offset: 0x00049F8D
		public static StatusCode NewCleanser(Path path = null)
		{
			return new StatusCode(path, 73U);
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x0004BD97 File Offset: 0x00049F97
		public static StatusCode NewDisarmed(Path path = null)
		{
			return new StatusCode(path, 74U);
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x0004BDA1 File Offset: 0x00049FA1
		public static StatusCode NewOrderOfMerit(Path path = null)
		{
			return new StatusCode(path, 75U);
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x0004BDAB File Offset: 0x00049FAB
		public static StatusCode NewBang(Path path = null)
		{
			return new StatusCode(path, 76U);
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x0004BDB5 File Offset: 0x00049FB5
		public static StatusCode NewPoisonSpit(Path path = null)
		{
			return new StatusCode(path, 77U);
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x0004BDBF File Offset: 0x00049FBF
		public static StatusCode NewSmallFrill(Path path = null)
		{
			return new StatusCode(path, 78U);
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x0004BDC9 File Offset: 0x00049FC9
		public static StatusCode NewTinyTurtle(Path path = null)
		{
			return new StatusCode(path, 79U);
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x0004BDD3 File Offset: 0x00049FD3
		public static StatusCode NewGranmaFan(Path path = null)
		{
			return new StatusCode(path, 80U);
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x0004BDDD File Offset: 0x00049FDD
		public static StatusCode NewFeatherFan(Path path = null)
		{
			return new StatusCode(path, 81U);
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x0004BDE7 File Offset: 0x00049FE7
		public static StatusCode NewSwirl(Path path = null)
		{
			return new StatusCode(path, 82U);
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x0004BDF1 File Offset: 0x00049FF1
		public static StatusCode NewGreenThorns(Path path = null)
		{
			return new StatusCode(path, 83U);
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x0004BDFB File Offset: 0x00049FFB
		public static StatusCode NewIndianStar(Path path = null)
		{
			return new StatusCode(path, 84U);
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x0004BE05 File Offset: 0x0004A005
		public static StatusCode NewWallGecko(Path path = null)
		{
			return new StatusCode(path, 85U);
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x0004BE0F File Offset: 0x0004A00F
		public static StatusCode NewTinyDino(Path path = null)
		{
			return new StatusCode(path, 86U);
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x0004BE19 File Offset: 0x0004A019
		public static StatusCode NewFury(Path path = null)
		{
			return new StatusCode(path, 87U);
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x0004BE23 File Offset: 0x0004A023
		public static StatusCode NewRage(Path path = null)
		{
			return new StatusCode(path, 88U);
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x0004BE2D File Offset: 0x0004A02D
		public static StatusCode NewBelieber(Path path = null)
		{
			return new StatusCode(path, 89U);
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x0004BE37 File Offset: 0x0004A037
		public static StatusCode NewZen(Path path = null)
		{
			return new StatusCode(path, 90U);
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x0004BE41 File Offset: 0x0004A041
		public static StatusCode NewLethal(Path path = null)
		{
			return new StatusCode(path, 91U);
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x0004BE4B File Offset: 0x0004A04B
		public static StatusCode NewEarBreathing(Path path = null)
		{
			return new StatusCode(path, 93U);
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x0004BE55 File Offset: 0x0004A055
		public static StatusCode NewEarwing(Path path = null)
		{
			return new StatusCode(path, 94U);
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x0004BE5F File Offset: 0x0004A05F
		public static StatusCode NewPupae(Path path = null)
		{
			return new StatusCode(path, 95U);
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x0004BE69 File Offset: 0x0004A069
		public static StatusCode NewThornyCaterpillar(Path path = null)
		{
			return new StatusCode(path, 96U);
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x0004BE73 File Offset: 0x0004A073
		public static StatusCode NewPerch(Path path = null)
		{
			return new StatusCode(path, 97U);
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x0004BE7D File Offset: 0x0004A07D
		public static StatusCode NewTinyFan(Path path = null)
		{
			return new StatusCode(path, 98U);
		}

		// Token: 0x060021D0 RID: 8656 RVA: 0x0004BE87 File Offset: 0x0004A087
		public static StatusCode NewGero(Path path = null)
		{
			return new StatusCode(path, 99U);
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x0004BE91 File Offset: 0x0004A091
		public static StatusCode NewClamshell(Path path = null)
		{
			return new StatusCode(path, 100U);
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x0004BE9B File Offset: 0x0004A09B
		public static StatusCode NewLeafy(Path path = null)
		{
			return new StatusCode(path, 101U);
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x0004BEA5 File Offset: 0x0004A0A5
		public static StatusCode NewSponge(Path path = null)
		{
			return new StatusCode(path, 102U);
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x0004BEAF File Offset: 0x0004A0AF
		public static StatusCode NewPotatoLeaf(Path path = null)
		{
			return new StatusCode(path, 103U);
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x0004BEB9 File Offset: 0x0004A0B9
		public static StatusCode NewWingHorn(Path path = null)
		{
			return new StatusCode(path, 104U);
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x0004BEC3 File Offset: 0x0004A0C3
		public static StatusCode NewCardRemoval(Path path = null)
		{
			return new StatusCode(path, 105U);
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x0004BECD File Offset: 0x0004A0CD
		public static StatusCode NewBloodMoon(Path path = null)
		{
			return new StatusCode(path, 106U);
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x0004BED7 File Offset: 0x0004A0D7
		public static StatusCode NewMultihitBoost(Path path = null)
		{
			return new StatusCode(path, 107U);
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x0004BEE1 File Offset: 0x0004A0E1
		public static StatusCode NewLadybugGoggles(Path path = null)
		{
			return new StatusCode(path, 108U);
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x0004BEEB File Offset: 0x0004A0EB
		public static StatusCode NewAquaticBaby(Path path = null)
		{
			return new StatusCode(path, 109U);
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x0004BEF5 File Offset: 0x0004A0F5
		public static StatusCode NewFoxy(Path path = null)
		{
			return new StatusCode(path, 110U);
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x0004BEFF File Offset: 0x0004A0FF
		public static StatusCode NewMysterySeed(Path path = null)
		{
			return new StatusCode(path, 111U);
		}

		// Token: 0x060021DD RID: 8669 RVA: 0x0004BF09 File Offset: 0x0004A109
		public static StatusCode NewTetrixCleanser(Path path = null)
		{
			return new StatusCode(path, 112U);
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x0004BF13 File Offset: 0x0004A113
		public static StatusCode NewCursedDollHeal(Path path = null)
		{
			return new StatusCode(path, 113U);
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x0004BF1D File Offset: 0x0004A11D
		public static StatusCode NewPhantom(Path path = null)
		{
			return new StatusCode(path, 114U);
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x0004BF27 File Offset: 0x0004A127
		public static StatusCode NewBrimstone(Path path = null)
		{
			return new StatusCode(path, 115U);
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x0004BF31 File Offset: 0x0004A131
		public static StatusCode NewAttackedWeak(Path path = null)
		{
			return new StatusCode(path, 116U);
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x0004BF3B File Offset: 0x0004A13B
		public static StatusCode NewCursedDollShield(Path path = null)
		{
			return new StatusCode(path, 117U);
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x0004BF45 File Offset: 0x0004A145
		public static StatusCode NewTetrixDamageBoost(Path path = null)
		{
			return new StatusCode(path, 118U);
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x0004BF4F File Offset: 0x0004A14F
		public static StatusCode NewLeaf(Path path = null)
		{
			return new StatusCode(path, 119U);
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x0004BF59 File Offset: 0x0004A159
		public static StatusCode NewSummonHpBoost(Path path = null)
		{
			return new StatusCode(path, 120U);
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x0004BF63 File Offset: 0x0004A163
		public static StatusCode NewDamageFromSummon(Path path = null)
		{
			return new StatusCode(path, 121U);
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x0004BF6D File Offset: 0x0004A16D
		public static StatusCode NewHpRecover(Path path = null)
		{
			return new StatusCode(path, 122U);
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x0004BF77 File Offset: 0x0004A177
		public static StatusCode NewAttackClassBonus(Path path = null)
		{
			return new StatusCode(path, 123U);
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x0004BF81 File Offset: 0x0004A181
		public static StatusCode NewShieldClassBonus(Path path = null)
		{
			return new StatusCode(path, 124U);
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x0004BF8B File Offset: 0x0004A18B
		public static StatusCode NewHealClassBonus(Path path = null)
		{
			return new StatusCode(path, 125U);
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x0004BF95 File Offset: 0x0004A195
		public static StatusCode NewRuneAquaticOffensive1(Path path = null)
		{
			return new StatusCode(path, 126U);
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x0004BF9F File Offset: 0x0004A19F
		public static StatusCode NewRuneAquaticDefensive1(Path path = null)
		{
			return new StatusCode(path, 127U);
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x0004BFA9 File Offset: 0x0004A1A9
		public static StatusCode NewRuneAquaticHybrid1(Path path = null)
		{
			return new StatusCode(path, 128U);
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x0004BFB6 File Offset: 0x0004A1B6
		public static StatusCode NewRuneBeastOffensive1(Path path = null)
		{
			return new StatusCode(path, 129U);
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x0004BFC3 File Offset: 0x0004A1C3
		public static StatusCode NewRuneBeastDefensive1(Path path = null)
		{
			return new StatusCode(path, 130U);
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x0004BFD0 File Offset: 0x0004A1D0
		public static StatusCode NewRuneBeastUtility1(Path path = null)
		{
			return new StatusCode(path, 131U);
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x0004BFDD File Offset: 0x0004A1DD
		public static StatusCode NewRuneBeastHybrid1(Path path = null)
		{
			return new StatusCode(path, 132U);
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x0004BFEA File Offset: 0x0004A1EA
		public static StatusCode NewRunePlantOffensive1(Path path = null)
		{
			return new StatusCode(path, 133U);
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x0004BFF7 File Offset: 0x0004A1F7
		public static StatusCode NewRunePlantDefensive1(Path path = null)
		{
			return new StatusCode(path, 134U);
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x0004C004 File Offset: 0x0004A204
		public static StatusCode NewRuneNeutralOffensive1(Path path = null)
		{
			return new StatusCode(path, 135U);
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x0004C011 File Offset: 0x0004A211
		public static StatusCode NewEnergyBoost(Path path = null)
		{
			return new StatusCode(path, 136U);
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x0004C01E File Offset: 0x0004A21E
		public static StatusCode NewRunePlantUtility1(Path path = null)
		{
			return new StatusCode(path, 137U);
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x0004C02B File Offset: 0x0004A22B
		public static StatusCode NewHealingIncrement(Path path = null)
		{
			return new StatusCode(path, 138U);
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x0004C038 File Offset: 0x0004A238
		public static StatusCode NewRuneBirdDefensive1(Path path = null)
		{
			return new StatusCode(path, 139U);
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x0004C045 File Offset: 0x0004A245
		public static StatusCode NewRuneBirdHybrid1(Path path = null)
		{
			return new StatusCode(path, 140U);
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x0004C052 File Offset: 0x0004A252
		public static StatusCode NewFeather(Path path = null)
		{
			return new StatusCode(path, 141U);
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x0004C05F File Offset: 0x0004A25F
		public static StatusCode NewRuneBirdOffensive1(Path path = null)
		{
			return new StatusCode(path, 142U);
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x0004C06C File Offset: 0x0004A26C
		public static StatusCode NewRuneBirdUtility1(Path path = null)
		{
			return new StatusCode(path, 143U);
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x0004C079 File Offset: 0x0004A279
		public static StatusCode NewRuneBugOffensive1(Path path = null)
		{
			return new StatusCode(path, 144U);
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x0004C086 File Offset: 0x0004A286
		public static StatusCode NewRuneBugDefensive1(Path path = null)
		{
			return new StatusCode(path, 145U);
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x0004C093 File Offset: 0x0004A293
		public static StatusCode NewRuneBugHybrid1(Path path = null)
		{
			return new StatusCode(path, 146U);
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x0004C0A0 File Offset: 0x0004A2A0
		public static StatusCode NewRuneBugUtility1(Path path = null)
		{
			return new StatusCode(path, 147U);
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x0004C0AD File Offset: 0x0004A2AD
		public static StatusCode NewRuneReptileOffensive1(Path path = null)
		{
			return new StatusCode(path, 148U);
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x0004C0BA File Offset: 0x0004A2BA
		public static StatusCode NewRuneReptileDefensive1(Path path = null)
		{
			return new StatusCode(path, 149U);
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x0004C0C7 File Offset: 0x0004A2C7
		public static StatusCode NewRuneReptileHybrid1(Path path = null)
		{
			return new StatusCode(path, 150U);
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x0004C0D4 File Offset: 0x0004A2D4
		public static StatusCode NewRuneReptileUtility1(Path path = null)
		{
			return new StatusCode(path, 151U);
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x0004C0E1 File Offset: 0x0004A2E1
		public static StatusCode NewRuneMechOffensive1(Path path = null)
		{
			return new StatusCode(path, 152U);
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x0004C0EE File Offset: 0x0004A2EE
		public static StatusCode NewRuneMechHybrid1(Path path = null)
		{
			return new StatusCode(path, 153U);
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x0004C0FB File Offset: 0x0004A2FB
		public static StatusCode NewRuneMechDefensive1(Path path = null)
		{
			return new StatusCode(path, 154U);
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x0004C108 File Offset: 0x0004A308
		public static StatusCode NewRuneDawnOffensive1(Path path = null)
		{
			return new StatusCode(path, 155U);
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x0004C115 File Offset: 0x0004A315
		public static StatusCode NewRuneDawnDefensive1(Path path = null)
		{
			return new StatusCode(path, 156U);
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x0004C122 File Offset: 0x0004A322
		public static StatusCode NewRuneDawnHybrid1(Path path = null)
		{
			return new StatusCode(path, 157U);
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x0004C12F File Offset: 0x0004A32F
		public static StatusCode NewRuneDawnUtility1(Path path = null)
		{
			return new StatusCode(path, 158U);
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x0004C13C File Offset: 0x0004A33C
		public static StatusCode NewRuneDuskDefensive1(Path path = null)
		{
			return new StatusCode(path, 159U);
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x0004C149 File Offset: 0x0004A349
		public static StatusCode NewRuneDuskHybrid1(Path path = null)
		{
			return new StatusCode(path, 160U);
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x0004C156 File Offset: 0x0004A356
		public static StatusCode NewRuneDuskOffensive1(Path path = null)
		{
			return new StatusCode(path, 161U);
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x0004C163 File Offset: 0x0004A363
		public static StatusCode NewRuneDuskUtility1(Path path = null)
		{
			return new StatusCode(path, 162U);
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x0004C170 File Offset: 0x0004A370
		public static StatusCode NewImmortal(Path path = null)
		{
			return new StatusCode(path, 163U);
		}

		// Token: 0x06002211 RID: 8721 RVA: 0x0004C17D File Offset: 0x0004A37D
		public static StatusCode NewBubble(Path path = null)
		{
			return new StatusCode(path, 164U);
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x0004C18A File Offset: 0x0004A38A
		public static StatusCode NewBubbleBomb(Path path = null)
		{
			return new StatusCode(path, 165U);
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x0004C197 File Offset: 0x0004A397
		public static StatusCode NewDoubt(Path path = null)
		{
			return new StatusCode(path, 166U);
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x0004C1A4 File Offset: 0x0004A3A4
		public static StatusCode NewSilence(Path path = null)
		{
			return new StatusCode(path, 167U);
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x0004C1B1 File Offset: 0x0004A3B1
		public static StatusCode NewCardEnergyInFury(Path path = null)
		{
			return new StatusCode(path, 168U);
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x0004C1BE File Offset: 0x0004A3BE
		public static StatusCode NewDeathMark(Path path = null)
		{
			return new StatusCode(path, 169U);
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x0004C1CB File Offset: 0x0004A3CB
		public static StatusCode NewMavis(Path path = null)
		{
			return new StatusCode(path, 170U);
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x0004C1D8 File Offset: 0x0004A3D8
		public static StatusCode NewAttackedSelfDamageBoost(Path path = null)
		{
			return new StatusCode(path, 171U);
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x0004C1E5 File Offset: 0x0004A3E5
		public static StatusCode NewAttackedAddPureWater(Path path = null)
		{
			return new StatusCode(path, 172U);
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x0004C1F2 File Offset: 0x0004A3F2
		public static StatusCode NewDamageBlock(Path path = null)
		{
			return new StatusCode(path, 173U);
		}

		// Token: 0x0600221B RID: 8731 RVA: 0x0004C1FF File Offset: 0x0004A3FF
		public static StatusCode NewAttackedOpponentDiscardShuffleGoo(Path path = null)
		{
			return new StatusCode(path, 174U);
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x0004C20C File Offset: 0x0004A40C
		public static StatusCode NewBanishedShield(Path path = null)
		{
			return new StatusCode(path, 175U);
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x0004C219 File Offset: 0x0004A419
		public static StatusCode NewBanishedHeal(Path path = null)
		{
			return new StatusCode(path, 176U);
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x0004C226 File Offset: 0x0004A426
		public static StatusCode NewNonMultihitBoost(Path path = null)
		{
			return new StatusCode(path, 177U);
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x0004C233 File Offset: 0x0004A433
		public static StatusCode NewSparrow(Path path = null)
		{
			return new StatusCode(path, 178U);
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x0004C240 File Offset: 0x0004A440
		public static StatusCode NewFruitSloth(Path path = null)
		{
			return new StatusCode(path, 179U);
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x0004C24D File Offset: 0x0004A44D
		public static StatusCode NewDamageSummon(Path path = null)
		{
			return new StatusCode(path, 180U);
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x0004C25A File Offset: 0x0004A45A
		public static StatusCode NewClover(Path path = null)
		{
			return new StatusCode(path, 181U);
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x0004C267 File Offset: 0x0004A467
		public static StatusCode NewShieldBrokenDamageBoost(Path path = null)
		{
			return new StatusCode(path, 182U);
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x0004C274 File Offset: 0x0004A474
		public static StatusCode NewTakenDamageReduction(Path path = null)
		{
			return new StatusCode(path, 183U);
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x0004C281 File Offset: 0x0004A481
		public static StatusCode NewReflectShieldbase(Path path = null)
		{
			return new StatusCode(path, 184U);
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x0004C28E File Offset: 0x0004A48E
		public static StatusCode NewRetainAddPacu(Path path = null)
		{
			return new StatusCode(path, 185U);
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x0004C29B File Offset: 0x0004A49B
		public static StatusCode NewMeditate(Path path = null)
		{
			return new StatusCode(path, 186U);
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x0004C2A8 File Offset: 0x0004A4A8
		public static StatusCode NewCleanse(Path path = null)
		{
			return new StatusCode(path, 187U);
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x0004C2B5 File Offset: 0x0004A4B5
		public static StatusCode NewRetainBonusShield(Path path = null)
		{
			return new StatusCode(path, 188U);
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x0004C2C2 File Offset: 0x0004A4C2
		public static StatusCode NewRetainBonusHeal(Path path = null)
		{
			return new StatusCode(path, 189U);
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x0004C2CF File Offset: 0x0004A4CF
		public static StatusCode NewRetainBonusRage(Path path = null)
		{
			return new StatusCode(path, 190U);
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x0004C2DC File Offset: 0x0004A4DC
		public static StatusCode NewEnergyBoostEvenRound(Path path = null)
		{
			return new StatusCode(path, 191U);
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x0004C2E9 File Offset: 0x0004A4E9
		public static StatusCode NewShieldDamageAbsorb(Path path = null)
		{
			return new StatusCode(path, 192U);
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x0004C2F6 File Offset: 0x0004A4F6
		public static StatusCode NewDamageReflection(Path path = null)
		{
			return new StatusCode(path, 193U);
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x0004C303 File Offset: 0x0004A503
		public static StatusCode NewDamageBonusPerDeadAlly(Path path = null)
		{
			return new StatusCode(path, 194U);
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x0004C310 File Offset: 0x0004A510
		public static StatusCode NewRevival(Path path = null)
		{
			return new StatusCode(path, 195U);
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x0004C31D File Offset: 0x0004A51D
		public static StatusCode NewSelfDestruction(Path path = null)
		{
			return new StatusCode(path, 196U);
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x0004C32A File Offset: 0x0004A52A
		public static StatusCode NewBleedingTaunt(Path path = null)
		{
			return new StatusCode(path, 197U);
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x0004C337 File Offset: 0x0004A537
		public static StatusCode NewNatureProtection(Path path = null)
		{
			return new StatusCode(path, 198U);
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x0004C344 File Offset: 0x0004A544
		public static StatusCode NewWolfPack(Path path = null)
		{
			return new StatusCode(path, 199U);
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x0004C351 File Offset: 0x0004A551
		public static StatusCode NewShieldBrokenAddGoo(Path path = null)
		{
			return new StatusCode(path, 200U);
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x0004C35E File Offset: 0x0004A55E
		public static StatusCode NewRegrow(Path path = null)
		{
			return new StatusCode(path, 201U);
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x0004C36B File Offset: 0x0004A56B
		public static StatusCode NewExplodeAndShuffleGoo(Path path = null)
		{
			return new StatusCode(path, 202U);
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x0004C378 File Offset: 0x0004A578
		public static StatusCode NewExplodeAndApplySleep(Path path = null)
		{
			return new StatusCode(path, 203U);
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x0004C385 File Offset: 0x0004A585
		public static StatusCode NewExplodeAndDealDmg(Path path = null)
		{
			return new StatusCode(path, 204U);
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x0004C392 File Offset: 0x0004A592
		public static StatusCode NewAttackBlock(Path path = null)
		{
			return new StatusCode(path, 205U);
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x0004C39F File Offset: 0x0004A59F
		public static StatusCode NewTurnScaling(Path path = null)
		{
			return new StatusCode(path, 206U);
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x0004C3AC File Offset: 0x0004A5AC
		public static StatusCode NewMavisCardEnergy(Path path = null)
		{
			return new StatusCode(path, 207U);
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x0004C3B9 File Offset: 0x0004A5B9
		public static StatusCode NewIgnoreSecret(Path path = null)
		{
			return new StatusCode(path, 208U);
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x0004C3C6 File Offset: 0x0004A5C6
		public static StatusCode NewPoisonResistance(Path path = null)
		{
			return new StatusCode(path, 209U);
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x0004C3D3 File Offset: 0x0004A5D3
		public static StatusCode NewRunePlantHybrid1(Path path = null)
		{
			return new StatusCode(path, 210U);
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x0004C3E0 File Offset: 0x0004A5E0
		public static StatusCode NewRuneAquaUtility1(Path path = null)
		{
			return new StatusCode(path, 211U);
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x0004C3ED File Offset: 0x0004A5ED
		public static StatusCode NewRemoveLeaf(Path path = null)
		{
			return new StatusCode(path, 212U);
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x0004C3FA File Offset: 0x0004A5FA
		public static StatusCode NewShieldBoostPct(Path path = null)
		{
			return new StatusCode(path, 213U);
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x0004C407 File Offset: 0x0004A607
		public static StatusCode NewBloodMoonActivation(Path path = null)
		{
			return new StatusCode(path, 214U);
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x0004C414 File Offset: 0x0004A614
		public static StatusCode NewBleedHpAbove(Path path = null)
		{
			return new StatusCode(path, 215U);
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x0004C421 File Offset: 0x0004A621
		public static StatusCode NewSingleAttackBoost(Path path = null)
		{
			return new StatusCode(path, 216U);
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x0004C42E File Offset: 0x0004A62E
		public static StatusCode NewShieldBrokenDamageBoostTeammates(Path path = null)
		{
			return new StatusCode(path, 217U);
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x0004C43B File Offset: 0x0004A63B
		public static StatusCode NewAttackedSelfDamageBoostTeammates(Path path = null)
		{
			return new StatusCode(path, 218U);
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x0004C448 File Offset: 0x0004A648
		public static StatusCode NewTutorialPve(Path path = null)
		{
			return new StatusCode(path, 219U);
		}

		// Token: 0x140001E2 RID: 482
		// (add) Token: 0x06002249 RID: 8777 RVA: 0x0004C458 File Offset: 0x0004A658
		// (remove) Token: 0x0600224A RID: 8778 RVA: 0x0004C48C File Offset: 0x0004A68C
		public static event EventHandler<VariantUpdateEventArgs<StatusCode>> OnUpdate;

		// Token: 0x0600224B RID: 8779 RVA: 0x0004C4BF File Offset: 0x0004A6BF
		public static void ClearUpdateHandlers()
		{
			StatusCode.OnUpdate = null;
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0004C4C7 File Offset: 0x0004A6C7
		public static StatusCode Deserialize(IReader reader, Path path = null)
		{
			StatusCode statusCode = new StatusCode(path);
			statusCode.Replace(reader, false);
			return statusCode;
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x0004C4D8 File Offset: 0x0004A6D8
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
			case 13U:
				return new WireType?(WireType.Sized);
			case 14U:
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
			case 52U:
				return new WireType?(WireType.Sized);
			case 53U:
				return new WireType?(WireType.Sized);
			case 54U:
				return new WireType?(WireType.Sized);
			case 55U:
				return new WireType?(WireType.Sized);
			case 56U:
				return new WireType?(WireType.Sized);
			case 58U:
				return new WireType?(WireType.Sized);
			case 59U:
				return new WireType?(WireType.Sized);
			case 60U:
				return new WireType?(WireType.Sized);
			case 61U:
				return new WireType?(WireType.Sized);
			case 62U:
				return new WireType?(WireType.Sized);
			case 63U:
				return new WireType?(WireType.Sized);
			case 64U:
				return new WireType?(WireType.Sized);
			case 65U:
				return new WireType?(WireType.Sized);
			case 66U:
				return new WireType?(WireType.Sized);
			case 67U:
				return new WireType?(WireType.Sized);
			case 68U:
				return new WireType?(WireType.Sized);
			case 69U:
				return new WireType?(WireType.Sized);
			case 70U:
				return new WireType?(WireType.Sized);
			case 71U:
				return new WireType?(WireType.Sized);
			case 72U:
				return new WireType?(WireType.Sized);
			case 73U:
				return new WireType?(WireType.Sized);
			case 74U:
				return new WireType?(WireType.Sized);
			case 75U:
				return new WireType?(WireType.Sized);
			case 76U:
				return new WireType?(WireType.Sized);
			case 77U:
				return new WireType?(WireType.Sized);
			case 78U:
				return new WireType?(WireType.Sized);
			case 79U:
				return new WireType?(WireType.Sized);
			case 80U:
				return new WireType?(WireType.Sized);
			case 81U:
				return new WireType?(WireType.Sized);
			case 82U:
				return new WireType?(WireType.Sized);
			case 83U:
				return new WireType?(WireType.Sized);
			case 84U:
				return new WireType?(WireType.Sized);
			case 85U:
				return new WireType?(WireType.Sized);
			case 86U:
				return new WireType?(WireType.Sized);
			case 87U:
				return new WireType?(WireType.Sized);
			case 88U:
				return new WireType?(WireType.Sized);
			case 89U:
				return new WireType?(WireType.Sized);
			case 90U:
				return new WireType?(WireType.Sized);
			case 91U:
				return new WireType?(WireType.Sized);
			case 93U:
				return new WireType?(WireType.Sized);
			case 94U:
				return new WireType?(WireType.Sized);
			case 95U:
				return new WireType?(WireType.Sized);
			case 96U:
				return new WireType?(WireType.Sized);
			case 97U:
				return new WireType?(WireType.Sized);
			case 98U:
				return new WireType?(WireType.Sized);
			case 99U:
				return new WireType?(WireType.Sized);
			case 100U:
				return new WireType?(WireType.Sized);
			case 101U:
				return new WireType?(WireType.Sized);
			case 102U:
				return new WireType?(WireType.Sized);
			case 103U:
				return new WireType?(WireType.Sized);
			case 104U:
				return new WireType?(WireType.Sized);
			case 105U:
				return new WireType?(WireType.Sized);
			case 106U:
				return new WireType?(WireType.Sized);
			case 107U:
				return new WireType?(WireType.Sized);
			case 108U:
				return new WireType?(WireType.Sized);
			case 109U:
				return new WireType?(WireType.Sized);
			case 110U:
				return new WireType?(WireType.Sized);
			case 111U:
				return new WireType?(WireType.Sized);
			case 112U:
				return new WireType?(WireType.Sized);
			case 113U:
				return new WireType?(WireType.Sized);
			case 114U:
				return new WireType?(WireType.Sized);
			case 115U:
				return new WireType?(WireType.Sized);
			case 116U:
				return new WireType?(WireType.Sized);
			case 117U:
				return new WireType?(WireType.Sized);
			case 118U:
				return new WireType?(WireType.Sized);
			case 119U:
				return new WireType?(WireType.Sized);
			case 120U:
				return new WireType?(WireType.Sized);
			case 121U:
				return new WireType?(WireType.Sized);
			case 122U:
				return new WireType?(WireType.Sized);
			case 123U:
				return new WireType?(WireType.Sized);
			case 124U:
				return new WireType?(WireType.Sized);
			case 125U:
				return new WireType?(WireType.Sized);
			case 126U:
				return new WireType?(WireType.Sized);
			case 127U:
				return new WireType?(WireType.Sized);
			case 128U:
				return new WireType?(WireType.Sized);
			case 129U:
				return new WireType?(WireType.Sized);
			case 130U:
				return new WireType?(WireType.Sized);
			case 131U:
				return new WireType?(WireType.Sized);
			case 132U:
				return new WireType?(WireType.Sized);
			case 133U:
				return new WireType?(WireType.Sized);
			case 134U:
				return new WireType?(WireType.Sized);
			case 135U:
				return new WireType?(WireType.Sized);
			case 136U:
				return new WireType?(WireType.Sized);
			case 137U:
				return new WireType?(WireType.Sized);
			case 138U:
				return new WireType?(WireType.Sized);
			case 139U:
				return new WireType?(WireType.Sized);
			case 140U:
				return new WireType?(WireType.Sized);
			case 141U:
				return new WireType?(WireType.Sized);
			case 142U:
				return new WireType?(WireType.Sized);
			case 143U:
				return new WireType?(WireType.Sized);
			case 144U:
				return new WireType?(WireType.Sized);
			case 145U:
				return new WireType?(WireType.Sized);
			case 146U:
				return new WireType?(WireType.Sized);
			case 147U:
				return new WireType?(WireType.Sized);
			case 148U:
				return new WireType?(WireType.Sized);
			case 149U:
				return new WireType?(WireType.Sized);
			case 150U:
				return new WireType?(WireType.Sized);
			case 151U:
				return new WireType?(WireType.Sized);
			case 152U:
				return new WireType?(WireType.Sized);
			case 153U:
				return new WireType?(WireType.Sized);
			case 154U:
				return new WireType?(WireType.Sized);
			case 155U:
				return new WireType?(WireType.Sized);
			case 156U:
				return new WireType?(WireType.Sized);
			case 157U:
				return new WireType?(WireType.Sized);
			case 158U:
				return new WireType?(WireType.Sized);
			case 159U:
				return new WireType?(WireType.Sized);
			case 160U:
				return new WireType?(WireType.Sized);
			case 161U:
				return new WireType?(WireType.Sized);
			case 162U:
				return new WireType?(WireType.Sized);
			case 163U:
				return new WireType?(WireType.Sized);
			case 164U:
				return new WireType?(WireType.Sized);
			case 165U:
				return new WireType?(WireType.Sized);
			case 166U:
				return new WireType?(WireType.Sized);
			case 167U:
				return new WireType?(WireType.Sized);
			case 168U:
				return new WireType?(WireType.Sized);
			case 169U:
				return new WireType?(WireType.Sized);
			case 170U:
				return new WireType?(WireType.Sized);
			case 171U:
				return new WireType?(WireType.Sized);
			case 172U:
				return new WireType?(WireType.Sized);
			case 173U:
				return new WireType?(WireType.Sized);
			case 174U:
				return new WireType?(WireType.Sized);
			case 175U:
				return new WireType?(WireType.Sized);
			case 176U:
				return new WireType?(WireType.Sized);
			case 177U:
				return new WireType?(WireType.Sized);
			case 178U:
				return new WireType?(WireType.Sized);
			case 179U:
				return new WireType?(WireType.Sized);
			case 180U:
				return new WireType?(WireType.Sized);
			case 181U:
				return new WireType?(WireType.Sized);
			case 182U:
				return new WireType?(WireType.Sized);
			case 183U:
				return new WireType?(WireType.Sized);
			case 184U:
				return new WireType?(WireType.Sized);
			case 185U:
				return new WireType?(WireType.Sized);
			case 186U:
				return new WireType?(WireType.Sized);
			case 187U:
				return new WireType?(WireType.Sized);
			case 188U:
				return new WireType?(WireType.Sized);
			case 189U:
				return new WireType?(WireType.Sized);
			case 190U:
				return new WireType?(WireType.Sized);
			case 191U:
				return new WireType?(WireType.Sized);
			case 192U:
				return new WireType?(WireType.Sized);
			case 193U:
				return new WireType?(WireType.Sized);
			case 194U:
				return new WireType?(WireType.Sized);
			case 195U:
				return new WireType?(WireType.Sized);
			case 196U:
				return new WireType?(WireType.Sized);
			case 197U:
				return new WireType?(WireType.Sized);
			case 198U:
				return new WireType?(WireType.Sized);
			case 199U:
				return new WireType?(WireType.Sized);
			case 200U:
				return new WireType?(WireType.Sized);
			case 201U:
				return new WireType?(WireType.Sized);
			case 202U:
				return new WireType?(WireType.Sized);
			case 203U:
				return new WireType?(WireType.Sized);
			case 204U:
				return new WireType?(WireType.Sized);
			case 205U:
				return new WireType?(WireType.Sized);
			case 206U:
				return new WireType?(WireType.Sized);
			case 207U:
				return new WireType?(WireType.Sized);
			case 208U:
				return new WireType?(WireType.Sized);
			case 209U:
				return new WireType?(WireType.Sized);
			case 210U:
				return new WireType?(WireType.Sized);
			case 211U:
				return new WireType?(WireType.Sized);
			case 212U:
				return new WireType?(WireType.Sized);
			case 213U:
				return new WireType?(WireType.Sized);
			case 214U:
				return new WireType?(WireType.Sized);
			case 215U:
				return new WireType?(WireType.Sized);
			case 216U:
				return new WireType?(WireType.Sized);
			case 217U:
				return new WireType?(WireType.Sized);
			case 218U:
				return new WireType?(WireType.Sized);
			case 219U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x0004CE4A File Offset: 0x0004B04A
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x0004CE60 File Offset: 0x0004B060
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, StatusCode.Poison.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, StatusCode.AttackCounter.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, StatusCode.Sleep.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, StatusCode.Pumpkin.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, StatusCode.DamageIncrement.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, StatusCode.WateringCan.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, StatusCode.Cottontail.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, StatusCode.Carrot.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, StatusCode.EnergyGain.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, StatusCode.SummonCounter.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, StatusCode.Mushroom.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 13U:
				this.UpdateAndNotify(13U, StatusCode.Timber.Deserialize(reader, this.Path.GetNested(13U)), shouldNotify);
				return;
			case 14U:
				this.UpdateAndNotify(14U, StatusCode.Taunt.Deserialize(reader, this.Path.GetNested(14U)), shouldNotify);
				return;
			case 16U:
				this.UpdateAndNotify(16U, StatusCode.Robin.Deserialize(reader, this.Path.GetNested(16U)), shouldNotify);
				return;
			case 17U:
				this.UpdateAndNotify(17U, StatusCode.Weak.Deserialize(reader, this.Path.GetNested(17U)), shouldNotify);
				return;
			case 18U:
				this.UpdateAndNotify(18U, StatusCode.Fear.Deserialize(reader, this.Path.GetNested(18U)), shouldNotify);
				return;
			case 19U:
				this.UpdateAndNotify(19U, StatusCode.Bleed.Deserialize(reader, this.Path.GetNested(19U)), shouldNotify);
				return;
			case 20U:
				this.UpdateAndNotify(20U, StatusCode.Jinx.Deserialize(reader, this.Path.GetNested(20U)), shouldNotify);
				return;
			case 21U:
				this.UpdateAndNotify(21U, StatusCode.Kingfisher.Deserialize(reader, this.Path.GetNested(21U)), shouldNotify);
				return;
			case 22U:
				this.UpdateAndNotify(22U, StatusCode.SnailShell.Deserialize(reader, this.Path.GetNested(22U)), shouldNotify);
				return;
			case 23U:
				this.UpdateAndNotify(23U, StatusCode.FishSnack.Deserialize(reader, this.Path.GetNested(23U)), shouldNotify);
				return;
			case 24U:
				this.UpdateAndNotify(24U, StatusCode.SecretFear.Deserialize(reader, this.Path.GetNested(24U)), shouldNotify);
				return;
			case 25U:
				this.UpdateAndNotify(25U, StatusCode.Sakura.Deserialize(reader, this.Path.GetNested(25U)), shouldNotify);
				return;
			case 26U:
				this.UpdateAndNotify(26U, StatusCode.Hermit.Deserialize(reader, this.Path.GetNested(26U)), shouldNotify);
				return;
			case 27U:
				this.UpdateAndNotify(27U, StatusCode.Fragile.Deserialize(reader, this.Path.GetNested(27U)), shouldNotify);
				return;
			case 28U:
				this.UpdateAndNotify(28U, StatusCode.Thorn.Deserialize(reader, this.Path.GetNested(28U)), shouldNotify);
				return;
			case 29U:
				this.UpdateAndNotify(29U, StatusCode.Bumpy.Deserialize(reader, this.Path.GetNested(29U)), shouldNotify);
				return;
			case 30U:
				this.UpdateAndNotify(30U, StatusCode.SnakeJar.Deserialize(reader, this.Path.GetNested(30U)), shouldNotify);
				return;
			case 31U:
				this.UpdateAndNotify(31U, StatusCode.DamageBoost.Deserialize(reader, this.Path.GetNested(31U)), shouldNotify);
				return;
			case 32U:
				this.UpdateAndNotify(32U, StatusCode.Showering.Deserialize(reader, this.Path.GetNested(32U)), shouldNotify);
				return;
			case 33U:
				this.UpdateAndNotify(33U, StatusCode.Regeneration.Deserialize(reader, this.Path.GetNested(33U)), shouldNotify);
				return;
			case 34U:
				this.UpdateAndNotify(34U, StatusCode.Bloodlust.Deserialize(reader, this.Path.GetNested(34U)), shouldNotify);
				return;
			case 35U:
				this.UpdateAndNotify(35U, StatusCode.Stalwart.Deserialize(reader, this.Path.GetNested(35U)), shouldNotify);
				return;
			case 36U:
				this.UpdateAndNotify(36U, StatusCode.CardDrawer.Deserialize(reader, this.Path.GetNested(36U)), shouldNotify);
				return;
			case 37U:
				this.UpdateAndNotify(37U, StatusCode.Barricade.Deserialize(reader, this.Path.GetNested(37U)), shouldNotify);
				return;
			case 38U:
				this.UpdateAndNotify(38U, StatusCode.FuryStrikes.Deserialize(reader, this.Path.GetNested(38U)), shouldNotify);
				return;
			case 39U:
				this.UpdateAndNotify(39U, StatusCode.StackingUp.Deserialize(reader, this.Path.GetNested(39U)), shouldNotify);
				return;
			case 40U:
				this.UpdateAndNotify(40U, StatusCode.AutoShield.Deserialize(reader, this.Path.GetNested(40U)), shouldNotify);
				return;
			case 41U:
				this.UpdateAndNotify(41U, StatusCode.OneTwoThree.Deserialize(reader, this.Path.GetNested(41U)), shouldNotify);
				return;
			case 42U:
				this.UpdateAndNotify(42U, StatusCode.Burn.Deserialize(reader, this.Path.GetNested(42U)), shouldNotify);
				return;
			case 43U:
				this.UpdateAndNotify(43U, StatusCode.DamageAscent.Deserialize(reader, this.Path.GetNested(43U)), shouldNotify);
				return;
			case 44U:
				this.UpdateAndNotify(44U, StatusCode.DrawPromotion.Deserialize(reader, this.Path.GetNested(44U)), shouldNotify);
				return;
			case 45U:
				this.UpdateAndNotify(45U, StatusCode.HealingBoost.Deserialize(reader, this.Path.GetNested(45U)), shouldNotify);
				return;
			case 46U:
				this.UpdateAndNotify(46U, StatusCode.HealingUp.Deserialize(reader, this.Path.GetNested(46U)), shouldNotify);
				return;
			case 47U:
				this.UpdateAndNotify(47U, StatusCode.DamageUp.Deserialize(reader, this.Path.GetNested(47U)), shouldNotify);
				return;
			case 48U:
				this.UpdateAndNotify(48U, StatusCode.Vulnerable.Deserialize(reader, this.Path.GetNested(48U)), shouldNotify);
				return;
			case 49U:
				this.UpdateAndNotify(49U, StatusCode.HealingAscent.Deserialize(reader, this.Path.GetNested(49U)), shouldNotify);
				return;
			case 50U:
				this.UpdateAndNotify(50U, StatusCode.HealBlock.Deserialize(reader, this.Path.GetNested(50U)), shouldNotify);
				return;
			case 51U:
				this.UpdateAndNotify(51U, StatusCode.HealingReduction.Deserialize(reader, this.Path.GetNested(51U)), shouldNotify);
				return;
			case 52U:
				this.UpdateAndNotify(52U, StatusCode.HealingDown.Deserialize(reader, this.Path.GetNested(52U)), shouldNotify);
				return;
			case 53U:
				this.UpdateAndNotify(53U, StatusCode.HealingDescent.Deserialize(reader, this.Path.GetNested(53U)), shouldNotify);
				return;
			case 54U:
				this.UpdateAndNotify(54U, StatusCode.DamageReduction.Deserialize(reader, this.Path.GetNested(54U)), shouldNotify);
				return;
			case 55U:
				this.UpdateAndNotify(55U, StatusCode.DamageDown.Deserialize(reader, this.Path.GetNested(55U)), shouldNotify);
				return;
			case 56U:
				this.UpdateAndNotify(56U, StatusCode.DamageDescent.Deserialize(reader, this.Path.GetNested(56U)), shouldNotify);
				return;
			case 58U:
				this.UpdateAndNotify(58U, StatusCode.Salve.Deserialize(reader, this.Path.GetNested(58U)), shouldNotify);
				return;
			case 59U:
				this.UpdateAndNotify(59U, StatusCode.ShieldBoost.Deserialize(reader, this.Path.GetNested(59U)), shouldNotify);
				return;
			case 60U:
				this.UpdateAndNotify(60U, StatusCode.ShieldUp.Deserialize(reader, this.Path.GetNested(60U)), shouldNotify);
				return;
			case 61U:
				this.UpdateAndNotify(61U, StatusCode.ShieldAscent.Deserialize(reader, this.Path.GetNested(61U)), shouldNotify);
				return;
			case 62U:
				this.UpdateAndNotify(62U, StatusCode.Lifesteal.Deserialize(reader, this.Path.GetNested(62U)), shouldNotify);
				return;
			case 63U:
				this.UpdateAndNotify(63U, StatusCode.ShieldReduction.Deserialize(reader, this.Path.GetNested(63U)), shouldNotify);
				return;
			case 64U:
				this.UpdateAndNotify(64U, StatusCode.ShieldDown.Deserialize(reader, this.Path.GetNested(64U)), shouldNotify);
				return;
			case 65U:
				this.UpdateAndNotify(65U, StatusCode.ShieldDescent.Deserialize(reader, this.Path.GetNested(65U)), shouldNotify);
				return;
			case 66U:
				this.UpdateAndNotify(66U, StatusCode.ImpendingShield.Deserialize(reader, this.Path.GetNested(66U)), shouldNotify);
				return;
			case 67U:
				this.UpdateAndNotify(67U, StatusCode.Rusty.Deserialize(reader, this.Path.GetNested(67U)), shouldNotify);
				return;
			case 68U:
				this.UpdateAndNotify(68U, StatusCode.Stunned.Deserialize(reader, this.Path.GetNested(68U)), shouldNotify);
				return;
			case 69U:
				this.UpdateAndNotify(69U, StatusCode.Hex.Deserialize(reader, this.Path.GetNested(69U)), shouldNotify);
				return;
			case 70U:
				this.UpdateAndNotify(70U, StatusCode.Stealth.Deserialize(reader, this.Path.GetNested(70U)), shouldNotify);
				return;
			case 71U:
				this.UpdateAndNotify(71U, StatusCode.Stumble.Deserialize(reader, this.Path.GetNested(71U)), shouldNotify);
				return;
			case 72U:
				this.UpdateAndNotify(72U, StatusCode.DrawBinding.Deserialize(reader, this.Path.GetNested(72U)), shouldNotify);
				return;
			case 73U:
				this.UpdateAndNotify(73U, StatusCode.Cleanser.Deserialize(reader, this.Path.GetNested(73U)), shouldNotify);
				return;
			case 74U:
				this.UpdateAndNotify(74U, StatusCode.Disarmed.Deserialize(reader, this.Path.GetNested(74U)), shouldNotify);
				return;
			case 75U:
				this.UpdateAndNotify(75U, StatusCode.OrderOfMerit.Deserialize(reader, this.Path.GetNested(75U)), shouldNotify);
				return;
			case 76U:
				this.UpdateAndNotify(76U, StatusCode.Bang.Deserialize(reader, this.Path.GetNested(76U)), shouldNotify);
				return;
			case 77U:
				this.UpdateAndNotify(77U, StatusCode.PoisonSpit.Deserialize(reader, this.Path.GetNested(77U)), shouldNotify);
				return;
			case 78U:
				this.UpdateAndNotify(78U, StatusCode.SmallFrill.Deserialize(reader, this.Path.GetNested(78U)), shouldNotify);
				return;
			case 79U:
				this.UpdateAndNotify(79U, StatusCode.TinyTurtle.Deserialize(reader, this.Path.GetNested(79U)), shouldNotify);
				return;
			case 80U:
				this.UpdateAndNotify(80U, StatusCode.GranmaFan.Deserialize(reader, this.Path.GetNested(80U)), shouldNotify);
				return;
			case 81U:
				this.UpdateAndNotify(81U, StatusCode.FeatherFan.Deserialize(reader, this.Path.GetNested(81U)), shouldNotify);
				return;
			case 82U:
				this.UpdateAndNotify(82U, StatusCode.Swirl.Deserialize(reader, this.Path.GetNested(82U)), shouldNotify);
				return;
			case 83U:
				this.UpdateAndNotify(83U, StatusCode.GreenThorns.Deserialize(reader, this.Path.GetNested(83U)), shouldNotify);
				return;
			case 84U:
				this.UpdateAndNotify(84U, StatusCode.IndianStar.Deserialize(reader, this.Path.GetNested(84U)), shouldNotify);
				return;
			case 85U:
				this.UpdateAndNotify(85U, StatusCode.WallGecko.Deserialize(reader, this.Path.GetNested(85U)), shouldNotify);
				return;
			case 86U:
				this.UpdateAndNotify(86U, StatusCode.TinyDino.Deserialize(reader, this.Path.GetNested(86U)), shouldNotify);
				return;
			case 87U:
				this.UpdateAndNotify(87U, StatusCode.Fury.Deserialize(reader, this.Path.GetNested(87U)), shouldNotify);
				return;
			case 88U:
				this.UpdateAndNotify(88U, StatusCode.Rage.Deserialize(reader, this.Path.GetNested(88U)), shouldNotify);
				return;
			case 89U:
				this.UpdateAndNotify(89U, StatusCode.Belieber.Deserialize(reader, this.Path.GetNested(89U)), shouldNotify);
				return;
			case 90U:
				this.UpdateAndNotify(90U, StatusCode.Zen.Deserialize(reader, this.Path.GetNested(90U)), shouldNotify);
				return;
			case 91U:
				this.UpdateAndNotify(91U, StatusCode.Lethal.Deserialize(reader, this.Path.GetNested(91U)), shouldNotify);
				return;
			case 93U:
				this.UpdateAndNotify(93U, StatusCode.EarBreathing.Deserialize(reader, this.Path.GetNested(93U)), shouldNotify);
				return;
			case 94U:
				this.UpdateAndNotify(94U, StatusCode.Earwing.Deserialize(reader, this.Path.GetNested(94U)), shouldNotify);
				return;
			case 95U:
				this.UpdateAndNotify(95U, StatusCode.Pupae.Deserialize(reader, this.Path.GetNested(95U)), shouldNotify);
				return;
			case 96U:
				this.UpdateAndNotify(96U, StatusCode.ThornyCaterpillar.Deserialize(reader, this.Path.GetNested(96U)), shouldNotify);
				return;
			case 97U:
				this.UpdateAndNotify(97U, StatusCode.Perch.Deserialize(reader, this.Path.GetNested(97U)), shouldNotify);
				return;
			case 98U:
				this.UpdateAndNotify(98U, StatusCode.TinyFan.Deserialize(reader, this.Path.GetNested(98U)), shouldNotify);
				return;
			case 99U:
				this.UpdateAndNotify(99U, StatusCode.Gero.Deserialize(reader, this.Path.GetNested(99U)), shouldNotify);
				return;
			case 100U:
				this.UpdateAndNotify(100U, StatusCode.Clamshell.Deserialize(reader, this.Path.GetNested(100U)), shouldNotify);
				return;
			case 101U:
				this.UpdateAndNotify(101U, StatusCode.Leafy.Deserialize(reader, this.Path.GetNested(101U)), shouldNotify);
				return;
			case 102U:
				this.UpdateAndNotify(102U, StatusCode.Sponge.Deserialize(reader, this.Path.GetNested(102U)), shouldNotify);
				return;
			case 103U:
				this.UpdateAndNotify(103U, StatusCode.PotatoLeaf.Deserialize(reader, this.Path.GetNested(103U)), shouldNotify);
				return;
			case 104U:
				this.UpdateAndNotify(104U, StatusCode.WingHorn.Deserialize(reader, this.Path.GetNested(104U)), shouldNotify);
				return;
			case 105U:
				this.UpdateAndNotify(105U, StatusCode.CardRemoval.Deserialize(reader, this.Path.GetNested(105U)), shouldNotify);
				return;
			case 106U:
				this.UpdateAndNotify(106U, StatusCode.BloodMoon.Deserialize(reader, this.Path.GetNested(106U)), shouldNotify);
				return;
			case 107U:
				this.UpdateAndNotify(107U, StatusCode.MultihitBoost.Deserialize(reader, this.Path.GetNested(107U)), shouldNotify);
				return;
			case 108U:
				this.UpdateAndNotify(108U, StatusCode.LadybugGoggles.Deserialize(reader, this.Path.GetNested(108U)), shouldNotify);
				return;
			case 109U:
				this.UpdateAndNotify(109U, StatusCode.AquaticBaby.Deserialize(reader, this.Path.GetNested(109U)), shouldNotify);
				return;
			case 110U:
				this.UpdateAndNotify(110U, StatusCode.Foxy.Deserialize(reader, this.Path.GetNested(110U)), shouldNotify);
				return;
			case 111U:
				this.UpdateAndNotify(111U, StatusCode.MysterySeed.Deserialize(reader, this.Path.GetNested(111U)), shouldNotify);
				return;
			case 112U:
				this.UpdateAndNotify(112U, StatusCode.TetrixCleanser.Deserialize(reader, this.Path.GetNested(112U)), shouldNotify);
				return;
			case 113U:
				this.UpdateAndNotify(113U, StatusCode.CursedDollHeal.Deserialize(reader, this.Path.GetNested(113U)), shouldNotify);
				return;
			case 114U:
				this.UpdateAndNotify(114U, StatusCode.Phantom.Deserialize(reader, this.Path.GetNested(114U)), shouldNotify);
				return;
			case 115U:
				this.UpdateAndNotify(115U, StatusCode.Brimstone.Deserialize(reader, this.Path.GetNested(115U)), shouldNotify);
				return;
			case 116U:
				this.UpdateAndNotify(116U, StatusCode.AttackedWeak.Deserialize(reader, this.Path.GetNested(116U)), shouldNotify);
				return;
			case 117U:
				this.UpdateAndNotify(117U, StatusCode.CursedDollShield.Deserialize(reader, this.Path.GetNested(117U)), shouldNotify);
				return;
			case 118U:
				this.UpdateAndNotify(118U, StatusCode.TetrixDamageBoost.Deserialize(reader, this.Path.GetNested(118U)), shouldNotify);
				return;
			case 119U:
				this.UpdateAndNotify(119U, StatusCode.Leaf.Deserialize(reader, this.Path.GetNested(119U)), shouldNotify);
				return;
			case 120U:
				this.UpdateAndNotify(120U, StatusCode.SummonHpBoost.Deserialize(reader, this.Path.GetNested(120U)), shouldNotify);
				return;
			case 121U:
				this.UpdateAndNotify(121U, StatusCode.DamageFromSummon.Deserialize(reader, this.Path.GetNested(121U)), shouldNotify);
				return;
			case 122U:
				this.UpdateAndNotify(122U, StatusCode.HpRecover.Deserialize(reader, this.Path.GetNested(122U)), shouldNotify);
				return;
			case 123U:
				this.UpdateAndNotify(123U, StatusCode.AttackClassBonus.Deserialize(reader, this.Path.GetNested(123U)), shouldNotify);
				return;
			case 124U:
				this.UpdateAndNotify(124U, StatusCode.ShieldClassBonus.Deserialize(reader, this.Path.GetNested(124U)), shouldNotify);
				return;
			case 125U:
				this.UpdateAndNotify(125U, StatusCode.HealClassBonus.Deserialize(reader, this.Path.GetNested(125U)), shouldNotify);
				return;
			case 126U:
				this.UpdateAndNotify(126U, StatusCode.RuneAquaticOffensive1.Deserialize(reader, this.Path.GetNested(126U)), shouldNotify);
				return;
			case 127U:
				this.UpdateAndNotify(127U, StatusCode.RuneAquaticDefensive1.Deserialize(reader, this.Path.GetNested(127U)), shouldNotify);
				return;
			case 128U:
				this.UpdateAndNotify(128U, StatusCode.RuneAquaticHybrid1.Deserialize(reader, this.Path.GetNested(128U)), shouldNotify);
				return;
			case 129U:
				this.UpdateAndNotify(129U, StatusCode.RuneBeastOffensive1.Deserialize(reader, this.Path.GetNested(129U)), shouldNotify);
				return;
			case 130U:
				this.UpdateAndNotify(130U, StatusCode.RuneBeastDefensive1.Deserialize(reader, this.Path.GetNested(130U)), shouldNotify);
				return;
			case 131U:
				this.UpdateAndNotify(131U, StatusCode.RuneBeastUtility1.Deserialize(reader, this.Path.GetNested(131U)), shouldNotify);
				return;
			case 132U:
				this.UpdateAndNotify(132U, StatusCode.RuneBeastHybrid1.Deserialize(reader, this.Path.GetNested(132U)), shouldNotify);
				return;
			case 133U:
				this.UpdateAndNotify(133U, StatusCode.RunePlantOffensive1.Deserialize(reader, this.Path.GetNested(133U)), shouldNotify);
				return;
			case 134U:
				this.UpdateAndNotify(134U, StatusCode.RunePlantDefensive1.Deserialize(reader, this.Path.GetNested(134U)), shouldNotify);
				return;
			case 135U:
				this.UpdateAndNotify(135U, StatusCode.RuneNeutralOffensive1.Deserialize(reader, this.Path.GetNested(135U)), shouldNotify);
				return;
			case 136U:
				this.UpdateAndNotify(136U, StatusCode.EnergyBoost.Deserialize(reader, this.Path.GetNested(136U)), shouldNotify);
				return;
			case 137U:
				this.UpdateAndNotify(137U, StatusCode.RunePlantUtility1.Deserialize(reader, this.Path.GetNested(137U)), shouldNotify);
				return;
			case 138U:
				this.UpdateAndNotify(138U, StatusCode.HealingIncrement.Deserialize(reader, this.Path.GetNested(138U)), shouldNotify);
				return;
			case 139U:
				this.UpdateAndNotify(139U, StatusCode.RuneBirdDefensive1.Deserialize(reader, this.Path.GetNested(139U)), shouldNotify);
				return;
			case 140U:
				this.UpdateAndNotify(140U, StatusCode.RuneBirdHybrid1.Deserialize(reader, this.Path.GetNested(140U)), shouldNotify);
				return;
			case 141U:
				this.UpdateAndNotify(141U, StatusCode.Feather.Deserialize(reader, this.Path.GetNested(141U)), shouldNotify);
				return;
			case 142U:
				this.UpdateAndNotify(142U, StatusCode.RuneBirdOffensive1.Deserialize(reader, this.Path.GetNested(142U)), shouldNotify);
				return;
			case 143U:
				this.UpdateAndNotify(143U, StatusCode.RuneBirdUtility1.Deserialize(reader, this.Path.GetNested(143U)), shouldNotify);
				return;
			case 144U:
				this.UpdateAndNotify(144U, StatusCode.RuneBugOffensive1.Deserialize(reader, this.Path.GetNested(144U)), shouldNotify);
				return;
			case 145U:
				this.UpdateAndNotify(145U, StatusCode.RuneBugDefensive1.Deserialize(reader, this.Path.GetNested(145U)), shouldNotify);
				return;
			case 146U:
				this.UpdateAndNotify(146U, StatusCode.RuneBugHybrid1.Deserialize(reader, this.Path.GetNested(146U)), shouldNotify);
				return;
			case 147U:
				this.UpdateAndNotify(147U, StatusCode.RuneBugUtility1.Deserialize(reader, this.Path.GetNested(147U)), shouldNotify);
				return;
			case 148U:
				this.UpdateAndNotify(148U, StatusCode.RuneReptileOffensive1.Deserialize(reader, this.Path.GetNested(148U)), shouldNotify);
				return;
			case 149U:
				this.UpdateAndNotify(149U, StatusCode.RuneReptileDefensive1.Deserialize(reader, this.Path.GetNested(149U)), shouldNotify);
				return;
			case 150U:
				this.UpdateAndNotify(150U, StatusCode.RuneReptileHybrid1.Deserialize(reader, this.Path.GetNested(150U)), shouldNotify);
				return;
			case 151U:
				this.UpdateAndNotify(151U, StatusCode.RuneReptileUtility1.Deserialize(reader, this.Path.GetNested(151U)), shouldNotify);
				return;
			case 152U:
				this.UpdateAndNotify(152U, StatusCode.RuneMechOffensive1.Deserialize(reader, this.Path.GetNested(152U)), shouldNotify);
				return;
			case 153U:
				this.UpdateAndNotify(153U, StatusCode.RuneMechHybrid1.Deserialize(reader, this.Path.GetNested(153U)), shouldNotify);
				return;
			case 154U:
				this.UpdateAndNotify(154U, StatusCode.RuneMechDefensive1.Deserialize(reader, this.Path.GetNested(154U)), shouldNotify);
				return;
			case 155U:
				this.UpdateAndNotify(155U, StatusCode.RuneDawnOffensive1.Deserialize(reader, this.Path.GetNested(155U)), shouldNotify);
				return;
			case 156U:
				this.UpdateAndNotify(156U, StatusCode.RuneDawnDefensive1.Deserialize(reader, this.Path.GetNested(156U)), shouldNotify);
				return;
			case 157U:
				this.UpdateAndNotify(157U, StatusCode.RuneDawnHybrid1.Deserialize(reader, this.Path.GetNested(157U)), shouldNotify);
				return;
			case 158U:
				this.UpdateAndNotify(158U, StatusCode.RuneDawnUtility1.Deserialize(reader, this.Path.GetNested(158U)), shouldNotify);
				return;
			case 159U:
				this.UpdateAndNotify(159U, StatusCode.RuneDuskDefensive1.Deserialize(reader, this.Path.GetNested(159U)), shouldNotify);
				return;
			case 160U:
				this.UpdateAndNotify(160U, StatusCode.RuneDuskHybrid1.Deserialize(reader, this.Path.GetNested(160U)), shouldNotify);
				return;
			case 161U:
				this.UpdateAndNotify(161U, StatusCode.RuneDuskOffensive1.Deserialize(reader, this.Path.GetNested(161U)), shouldNotify);
				return;
			case 162U:
				this.UpdateAndNotify(162U, StatusCode.RuneDuskUtility1.Deserialize(reader, this.Path.GetNested(162U)), shouldNotify);
				return;
			case 163U:
				this.UpdateAndNotify(163U, StatusCode.Immortal.Deserialize(reader, this.Path.GetNested(163U)), shouldNotify);
				return;
			case 164U:
				this.UpdateAndNotify(164U, StatusCode.Bubble.Deserialize(reader, this.Path.GetNested(164U)), shouldNotify);
				return;
			case 165U:
				this.UpdateAndNotify(165U, StatusCode.BubbleBomb.Deserialize(reader, this.Path.GetNested(165U)), shouldNotify);
				return;
			case 166U:
				this.UpdateAndNotify(166U, StatusCode.Doubt.Deserialize(reader, this.Path.GetNested(166U)), shouldNotify);
				return;
			case 167U:
				this.UpdateAndNotify(167U, StatusCode.Silence.Deserialize(reader, this.Path.GetNested(167U)), shouldNotify);
				return;
			case 168U:
				this.UpdateAndNotify(168U, StatusCode.CardEnergyInFury.Deserialize(reader, this.Path.GetNested(168U)), shouldNotify);
				return;
			case 169U:
				this.UpdateAndNotify(169U, StatusCode.DeathMark.Deserialize(reader, this.Path.GetNested(169U)), shouldNotify);
				return;
			case 170U:
				this.UpdateAndNotify(170U, StatusCode.Mavis.Deserialize(reader, this.Path.GetNested(170U)), shouldNotify);
				return;
			case 171U:
				this.UpdateAndNotify(171U, StatusCode.AttackedSelfDamageBoost.Deserialize(reader, this.Path.GetNested(171U)), shouldNotify);
				return;
			case 172U:
				this.UpdateAndNotify(172U, StatusCode.AttackedAddPureWater.Deserialize(reader, this.Path.GetNested(172U)), shouldNotify);
				return;
			case 173U:
				this.UpdateAndNotify(173U, StatusCode.DamageBlock.Deserialize(reader, this.Path.GetNested(173U)), shouldNotify);
				return;
			case 174U:
				this.UpdateAndNotify(174U, StatusCode.AttackedOpponentDiscardShuffleGoo.Deserialize(reader, this.Path.GetNested(174U)), shouldNotify);
				return;
			case 175U:
				this.UpdateAndNotify(175U, StatusCode.BanishedShield.Deserialize(reader, this.Path.GetNested(175U)), shouldNotify);
				return;
			case 176U:
				this.UpdateAndNotify(176U, StatusCode.BanishedHeal.Deserialize(reader, this.Path.GetNested(176U)), shouldNotify);
				return;
			case 177U:
				this.UpdateAndNotify(177U, StatusCode.NonMultihitBoost.Deserialize(reader, this.Path.GetNested(177U)), shouldNotify);
				return;
			case 178U:
				this.UpdateAndNotify(178U, StatusCode.Sparrow.Deserialize(reader, this.Path.GetNested(178U)), shouldNotify);
				return;
			case 179U:
				this.UpdateAndNotify(179U, StatusCode.FruitSloth.Deserialize(reader, this.Path.GetNested(179U)), shouldNotify);
				return;
			case 180U:
				this.UpdateAndNotify(180U, StatusCode.DamageSummon.Deserialize(reader, this.Path.GetNested(180U)), shouldNotify);
				return;
			case 181U:
				this.UpdateAndNotify(181U, StatusCode.Clover.Deserialize(reader, this.Path.GetNested(181U)), shouldNotify);
				return;
			case 182U:
				this.UpdateAndNotify(182U, StatusCode.ShieldBrokenDamageBoost.Deserialize(reader, this.Path.GetNested(182U)), shouldNotify);
				return;
			case 183U:
				this.UpdateAndNotify(183U, StatusCode.TakenDamageReduction.Deserialize(reader, this.Path.GetNested(183U)), shouldNotify);
				return;
			case 184U:
				this.UpdateAndNotify(184U, StatusCode.ReflectShieldbase.Deserialize(reader, this.Path.GetNested(184U)), shouldNotify);
				return;
			case 185U:
				this.UpdateAndNotify(185U, StatusCode.RetainAddPacu.Deserialize(reader, this.Path.GetNested(185U)), shouldNotify);
				return;
			case 186U:
				this.UpdateAndNotify(186U, StatusCode.Meditate.Deserialize(reader, this.Path.GetNested(186U)), shouldNotify);
				return;
			case 187U:
				this.UpdateAndNotify(187U, StatusCode.Cleanse.Deserialize(reader, this.Path.GetNested(187U)), shouldNotify);
				return;
			case 188U:
				this.UpdateAndNotify(188U, StatusCode.RetainBonusShield.Deserialize(reader, this.Path.GetNested(188U)), shouldNotify);
				return;
			case 189U:
				this.UpdateAndNotify(189U, StatusCode.RetainBonusHeal.Deserialize(reader, this.Path.GetNested(189U)), shouldNotify);
				return;
			case 190U:
				this.UpdateAndNotify(190U, StatusCode.RetainBonusRage.Deserialize(reader, this.Path.GetNested(190U)), shouldNotify);
				return;
			case 191U:
				this.UpdateAndNotify(191U, StatusCode.EnergyBoostEvenRound.Deserialize(reader, this.Path.GetNested(191U)), shouldNotify);
				return;
			case 192U:
				this.UpdateAndNotify(192U, StatusCode.ShieldDamageAbsorb.Deserialize(reader, this.Path.GetNested(192U)), shouldNotify);
				return;
			case 193U:
				this.UpdateAndNotify(193U, StatusCode.DamageReflection.Deserialize(reader, this.Path.GetNested(193U)), shouldNotify);
				return;
			case 194U:
				this.UpdateAndNotify(194U, StatusCode.DamageBonusPerDeadAlly.Deserialize(reader, this.Path.GetNested(194U)), shouldNotify);
				return;
			case 195U:
				this.UpdateAndNotify(195U, StatusCode.Revival.Deserialize(reader, this.Path.GetNested(195U)), shouldNotify);
				return;
			case 196U:
				this.UpdateAndNotify(196U, StatusCode.SelfDestruction.Deserialize(reader, this.Path.GetNested(196U)), shouldNotify);
				return;
			case 197U:
				this.UpdateAndNotify(197U, StatusCode.BleedingTaunt.Deserialize(reader, this.Path.GetNested(197U)), shouldNotify);
				return;
			case 198U:
				this.UpdateAndNotify(198U, StatusCode.NatureProtection.Deserialize(reader, this.Path.GetNested(198U)), shouldNotify);
				return;
			case 199U:
				this.UpdateAndNotify(199U, StatusCode.WolfPack.Deserialize(reader, this.Path.GetNested(199U)), shouldNotify);
				return;
			case 200U:
				this.UpdateAndNotify(200U, StatusCode.ShieldBrokenAddGoo.Deserialize(reader, this.Path.GetNested(200U)), shouldNotify);
				return;
			case 201U:
				this.UpdateAndNotify(201U, StatusCode.Regrow.Deserialize(reader, this.Path.GetNested(201U)), shouldNotify);
				return;
			case 202U:
				this.UpdateAndNotify(202U, StatusCode.ExplodeAndShuffleGoo.Deserialize(reader, this.Path.GetNested(202U)), shouldNotify);
				return;
			case 203U:
				this.UpdateAndNotify(203U, StatusCode.ExplodeAndApplySleep.Deserialize(reader, this.Path.GetNested(203U)), shouldNotify);
				return;
			case 204U:
				this.UpdateAndNotify(204U, StatusCode.ExplodeAndDealDmg.Deserialize(reader, this.Path.GetNested(204U)), shouldNotify);
				return;
			case 205U:
				this.UpdateAndNotify(205U, StatusCode.AttackBlock.Deserialize(reader, this.Path.GetNested(205U)), shouldNotify);
				return;
			case 206U:
				this.UpdateAndNotify(206U, StatusCode.TurnScaling.Deserialize(reader, this.Path.GetNested(206U)), shouldNotify);
				return;
			case 207U:
				this.UpdateAndNotify(207U, StatusCode.MavisCardEnergy.Deserialize(reader, this.Path.GetNested(207U)), shouldNotify);
				return;
			case 208U:
				this.UpdateAndNotify(208U, StatusCode.IgnoreSecret.Deserialize(reader, this.Path.GetNested(208U)), shouldNotify);
				return;
			case 209U:
				this.UpdateAndNotify(209U, StatusCode.PoisonResistance.Deserialize(reader, this.Path.GetNested(209U)), shouldNotify);
				return;
			case 210U:
				this.UpdateAndNotify(210U, StatusCode.RunePlantHybrid1.Deserialize(reader, this.Path.GetNested(210U)), shouldNotify);
				return;
			case 211U:
				this.UpdateAndNotify(211U, StatusCode.RuneAquaUtility1.Deserialize(reader, this.Path.GetNested(211U)), shouldNotify);
				return;
			case 212U:
				this.UpdateAndNotify(212U, StatusCode.RemoveLeaf.Deserialize(reader, this.Path.GetNested(212U)), shouldNotify);
				return;
			case 213U:
				this.UpdateAndNotify(213U, StatusCode.ShieldBoostPct.Deserialize(reader, this.Path.GetNested(213U)), shouldNotify);
				return;
			case 214U:
				this.UpdateAndNotify(214U, StatusCode.BloodMoonActivation.Deserialize(reader, this.Path.GetNested(214U)), shouldNotify);
				return;
			case 215U:
				this.UpdateAndNotify(215U, StatusCode.BleedHpAbove.Deserialize(reader, this.Path.GetNested(215U)), shouldNotify);
				return;
			case 216U:
				this.UpdateAndNotify(216U, StatusCode.SingleAttackBoost.Deserialize(reader, this.Path.GetNested(216U)), shouldNotify);
				return;
			case 217U:
				this.UpdateAndNotify(217U, StatusCode.ShieldBrokenDamageBoostTeammates.Deserialize(reader, this.Path.GetNested(217U)), shouldNotify);
				return;
			case 218U:
				this.UpdateAndNotify(218U, StatusCode.AttackedSelfDamageBoostTeammates.Deserialize(reader, this.Path.GetNested(218U)), shouldNotify);
				return;
			case 219U:
				this.UpdateAndNotify(219U, StatusCode.TutorialPve.Deserialize(reader, this.Path.GetNested(219U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x0004ED38 File Offset: 0x0004CF38
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<StatusCode> e = new VariantUpdateEventArgs<StatusCode>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<StatusCode>> onUpdate = StatusCode.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04000D43 RID: 3395
		public const string Poison_Str = "Poison";

		// Token: 0x04000D44 RID: 3396
		public const string AttackCounter_Str = "AttackCounter";

		// Token: 0x04000D45 RID: 3397
		public const string Sleep_Str = "Sleep";

		// Token: 0x04000D46 RID: 3398
		public const string Pumpkin_Str = "Pumpkin";

		// Token: 0x04000D47 RID: 3399
		public const string DamageIncrement_Str = "DamageIncrement";

		// Token: 0x04000D48 RID: 3400
		public const string WateringCan_Str = "WateringCan";

		// Token: 0x04000D49 RID: 3401
		public const string Cottontail_Str = "Cottontail";

		// Token: 0x04000D4A RID: 3402
		public const string Carrot_Str = "Carrot";

		// Token: 0x04000D4B RID: 3403
		public const string EnergyGain_Str = "EnergyGain";

		// Token: 0x04000D4C RID: 3404
		public const string SummonCounter_Str = "SummonCounter";

		// Token: 0x04000D4D RID: 3405
		public const string Mushroom_Str = "Mushroom";

		// Token: 0x04000D4E RID: 3406
		public const string Timber_Str = "Timber";

		// Token: 0x04000D4F RID: 3407
		public const string Taunt_Str = "Taunt";

		// Token: 0x04000D50 RID: 3408
		public const string Blackmail_Str = "Blackmail";

		// Token: 0x04000D51 RID: 3409
		public const string Robin_Str = "Robin";

		// Token: 0x04000D52 RID: 3410
		public const string Weak_Str = "Weak";

		// Token: 0x04000D53 RID: 3411
		public const string Fear_Str = "Fear";

		// Token: 0x04000D54 RID: 3412
		public const string Bleed_Str = "Bleed";

		// Token: 0x04000D55 RID: 3413
		public const string Jinx_Str = "Jinx";

		// Token: 0x04000D56 RID: 3414
		public const string Kingfisher_Str = "Kingfisher";

		// Token: 0x04000D57 RID: 3415
		public const string SnailShell_Str = "SnailShell";

		// Token: 0x04000D58 RID: 3416
		public const string FishSnack_Str = "FishSnack";

		// Token: 0x04000D59 RID: 3417
		public const string SecretFear_Str = "SecretFear";

		// Token: 0x04000D5A RID: 3418
		public const string Sakura_Str = "Sakura";

		// Token: 0x04000D5B RID: 3419
		public const string Hermit_Str = "Hermit";

		// Token: 0x04000D5C RID: 3420
		public const string Fragile_Str = "Fragile";

		// Token: 0x04000D5D RID: 3421
		public const string Thorn_Str = "Thorn";

		// Token: 0x04000D5E RID: 3422
		public const string Bumpy_Str = "Bumpy";

		// Token: 0x04000D5F RID: 3423
		public const string SnakeJar_Str = "SnakeJar";

		// Token: 0x04000D60 RID: 3424
		public const string DamageBoost_Str = "DamageBoost";

		// Token: 0x04000D61 RID: 3425
		public const string Showering_Str = "Showering";

		// Token: 0x04000D62 RID: 3426
		public const string Regeneration_Str = "Regeneration";

		// Token: 0x04000D63 RID: 3427
		public const string Bloodlust_Str = "Bloodlust";

		// Token: 0x04000D64 RID: 3428
		public const string Stalwart_Str = "Stalwart";

		// Token: 0x04000D65 RID: 3429
		public const string CardDrawer_Str = "CardDrawer";

		// Token: 0x04000D66 RID: 3430
		public const string Barricade_Str = "Barricade";

		// Token: 0x04000D67 RID: 3431
		public const string FuryStrikes_Str = "FuryStrikes";

		// Token: 0x04000D68 RID: 3432
		public const string StackingUp_Str = "StackingUp";

		// Token: 0x04000D69 RID: 3433
		public const string AutoShield_Str = "AutoShield";

		// Token: 0x04000D6A RID: 3434
		public const string OneTwoThree_Str = "OneTwoThree";

		// Token: 0x04000D6B RID: 3435
		public const string Burn_Str = "Burn";

		// Token: 0x04000D6C RID: 3436
		public const string DamageAscent_Str = "DamageAscent";

		// Token: 0x04000D6D RID: 3437
		public const string DrawPromotion_Str = "DrawPromotion";

		// Token: 0x04000D6E RID: 3438
		public const string HealingBoost_Str = "HealingBoost";

		// Token: 0x04000D6F RID: 3439
		public const string HealingUp_Str = "HealingUp";

		// Token: 0x04000D70 RID: 3440
		public const string DamageUp_Str = "DamageUp";

		// Token: 0x04000D71 RID: 3441
		public const string Vulnerable_Str = "Vulnerable";

		// Token: 0x04000D72 RID: 3442
		public const string HealingAscent_Str = "HealingAscent";

		// Token: 0x04000D73 RID: 3443
		public const string HealBlock_Str = "HealBlock";

		// Token: 0x04000D74 RID: 3444
		public const string HealingReduction_Str = "HealingReduction";

		// Token: 0x04000D75 RID: 3445
		public const string HealingDown_Str = "HealingDown";

		// Token: 0x04000D76 RID: 3446
		public const string HealingDescent_Str = "HealingDescent";

		// Token: 0x04000D77 RID: 3447
		public const string DamageReduction_Str = "DamageReduction";

		// Token: 0x04000D78 RID: 3448
		public const string DamageDown_Str = "DamageDown";

		// Token: 0x04000D79 RID: 3449
		public const string DamageDescent_Str = "DamageDescent";

		// Token: 0x04000D7A RID: 3450
		public const string Salve_Str = "Salve";

		// Token: 0x04000D7B RID: 3451
		public const string ShieldBoost_Str = "ShieldBoost";

		// Token: 0x04000D7C RID: 3452
		public const string ShieldUp_Str = "ShieldUp";

		// Token: 0x04000D7D RID: 3453
		public const string ShieldAscent_Str = "ShieldAscent";

		// Token: 0x04000D7E RID: 3454
		public const string Lifesteal_Str = "Lifesteal";

		// Token: 0x04000D7F RID: 3455
		public const string ShieldReduction_Str = "ShieldReduction";

		// Token: 0x04000D80 RID: 3456
		public const string ShieldDown_Str = "ShieldDown";

		// Token: 0x04000D81 RID: 3457
		public const string ShieldDescent_Str = "ShieldDescent";

		// Token: 0x04000D82 RID: 3458
		public const string ImpendingShield_Str = "ImpendingShield";

		// Token: 0x04000D83 RID: 3459
		public const string Rusty_Str = "Rusty";

		// Token: 0x04000D84 RID: 3460
		public const string Stunned_Str = "Stunned";

		// Token: 0x04000D85 RID: 3461
		public const string Hex_Str = "Hex";

		// Token: 0x04000D86 RID: 3462
		public const string Stealth_Str = "Stealth";

		// Token: 0x04000D87 RID: 3463
		public const string Stumble_Str = "Stumble";

		// Token: 0x04000D88 RID: 3464
		public const string DrawBinding_Str = "DrawBinding";

		// Token: 0x04000D89 RID: 3465
		public const string Cleanser_Str = "Cleanser";

		// Token: 0x04000D8A RID: 3466
		public const string Disarmed_Str = "Disarmed";

		// Token: 0x04000D8B RID: 3467
		public const string OrderOfMerit_Str = "OrderOfMerit";

		// Token: 0x04000D8C RID: 3468
		public const string Bang_Str = "Bang";

		// Token: 0x04000D8D RID: 3469
		public const string PoisonSpit_Str = "PoisonSpit";

		// Token: 0x04000D8E RID: 3470
		public const string SmallFrill_Str = "SmallFrill";

		// Token: 0x04000D8F RID: 3471
		public const string TinyTurtle_Str = "TinyTurtle";

		// Token: 0x04000D90 RID: 3472
		public const string GranmaFan_Str = "GranmaFan";

		// Token: 0x04000D91 RID: 3473
		public const string FeatherFan_Str = "FeatherFan";

		// Token: 0x04000D92 RID: 3474
		public const string Swirl_Str = "Swirl";

		// Token: 0x04000D93 RID: 3475
		public const string GreenThorns_Str = "GreenThorns";

		// Token: 0x04000D94 RID: 3476
		public const string IndianStar_Str = "IndianStar";

		// Token: 0x04000D95 RID: 3477
		public const string WallGecko_Str = "WallGecko";

		// Token: 0x04000D96 RID: 3478
		public const string TinyDino_Str = "TinyDino";

		// Token: 0x04000D97 RID: 3479
		public const string Fury_Str = "Fury";

		// Token: 0x04000D98 RID: 3480
		public const string Rage_Str = "Rage";

		// Token: 0x04000D99 RID: 3481
		public const string Belieber_Str = "Belieber";

		// Token: 0x04000D9A RID: 3482
		public const string Zen_Str = "Zen";

		// Token: 0x04000D9B RID: 3483
		public const string Lethal_Str = "Lethal";

		// Token: 0x04000D9C RID: 3484
		public const string EarBreathing_Str = "EarBreathing";

		// Token: 0x04000D9D RID: 3485
		public const string Earwing_Str = "Earwing";

		// Token: 0x04000D9E RID: 3486
		public const string Pupae_Str = "Pupae";

		// Token: 0x04000D9F RID: 3487
		public const string ThornyCaterpillar_Str = "ThornyCaterpillar";

		// Token: 0x04000DA0 RID: 3488
		public const string Perch_Str = "Perch";

		// Token: 0x04000DA1 RID: 3489
		public const string TinyFan_Str = "TinyFan";

		// Token: 0x04000DA2 RID: 3490
		public const string Gero_Str = "Gero";

		// Token: 0x04000DA3 RID: 3491
		public const string Clamshell_Str = "Clamshell";

		// Token: 0x04000DA4 RID: 3492
		public const string Leafy_Str = "Leafy";

		// Token: 0x04000DA5 RID: 3493
		public const string Sponge_Str = "Sponge";

		// Token: 0x04000DA6 RID: 3494
		public const string PotatoLeaf_Str = "PotatoLeaf";

		// Token: 0x04000DA7 RID: 3495
		public const string WingHorn_Str = "WingHorn";

		// Token: 0x04000DA8 RID: 3496
		public const string CardRemoval_Str = "CardRemoval";

		// Token: 0x04000DA9 RID: 3497
		public const string BloodMoon_Str = "BloodMoon";

		// Token: 0x04000DAA RID: 3498
		public const string MultihitBoost_Str = "MultihitBoost";

		// Token: 0x04000DAB RID: 3499
		public const string LadybugGoggles_Str = "LadybugGoggles";

		// Token: 0x04000DAC RID: 3500
		public const string AquaticBaby_Str = "AquaticBaby";

		// Token: 0x04000DAD RID: 3501
		public const string Foxy_Str = "Foxy";

		// Token: 0x04000DAE RID: 3502
		public const string MysterySeed_Str = "MysterySeed";

		// Token: 0x04000DAF RID: 3503
		public const string TetrixCleanser_Str = "TetrixCleanser";

		// Token: 0x04000DB0 RID: 3504
		public const string CursedDollHeal_Str = "CursedDollHeal";

		// Token: 0x04000DB1 RID: 3505
		public const string Phantom_Str = "Phantom";

		// Token: 0x04000DB2 RID: 3506
		public const string Brimstone_Str = "Brimstone";

		// Token: 0x04000DB3 RID: 3507
		public const string AttackedWeak_Str = "AttackedWeak";

		// Token: 0x04000DB4 RID: 3508
		public const string CursedDollShield_Str = "CursedDollShield";

		// Token: 0x04000DB5 RID: 3509
		public const string TetrixDamageBoost_Str = "TetrixDamageBoost";

		// Token: 0x04000DB6 RID: 3510
		public const string Leaf_Str = "Leaf";

		// Token: 0x04000DB7 RID: 3511
		public const string SummonHpBoost_Str = "SummonHpBoost";

		// Token: 0x04000DB8 RID: 3512
		public const string DamageFromSummon_Str = "DamageFromSummon";

		// Token: 0x04000DB9 RID: 3513
		public const string HpRecover_Str = "HpRecover";

		// Token: 0x04000DBA RID: 3514
		public const string AttackClassBonus_Str = "AttackClassBonus";

		// Token: 0x04000DBB RID: 3515
		public const string ShieldClassBonus_Str = "ShieldClassBonus";

		// Token: 0x04000DBC RID: 3516
		public const string HealClassBonus_Str = "HealClassBonus";

		// Token: 0x04000DBD RID: 3517
		public const string RuneAquaticOffensive1_Str = "RuneAquaticOffensive1";

		// Token: 0x04000DBE RID: 3518
		public const string RuneAquaticDefensive1_Str = "RuneAquaticDefensive1";

		// Token: 0x04000DBF RID: 3519
		public const string RuneAquaticHybrid1_Str = "RuneAquaticHybrid1";

		// Token: 0x04000DC0 RID: 3520
		public const string RuneBeastOffensive1_Str = "RuneBeastOffensive1";

		// Token: 0x04000DC1 RID: 3521
		public const string RuneBeastDefensive1_Str = "RuneBeastDefensive1";

		// Token: 0x04000DC2 RID: 3522
		public const string RuneBeastUtility1_Str = "RuneBeastUtility1";

		// Token: 0x04000DC3 RID: 3523
		public const string RuneBeastHybrid1_Str = "RuneBeastHybrid1";

		// Token: 0x04000DC4 RID: 3524
		public const string RunePlantOffensive1_Str = "RunePlantOffensive1";

		// Token: 0x04000DC5 RID: 3525
		public const string RunePlantDefensive1_Str = "RunePlantDefensive1";

		// Token: 0x04000DC6 RID: 3526
		public const string RuneNeutralOffensive1_Str = "RuneNeutralOffensive1";

		// Token: 0x04000DC7 RID: 3527
		public const string EnergyBoost_Str = "EnergyBoost";

		// Token: 0x04000DC8 RID: 3528
		public const string RunePlantUtility1_Str = "RunePlantUtility1";

		// Token: 0x04000DC9 RID: 3529
		public const string HealingIncrement_Str = "HealingIncrement";

		// Token: 0x04000DCA RID: 3530
		public const string RuneBirdDefensive1_Str = "RuneBirdDefensive1";

		// Token: 0x04000DCB RID: 3531
		public const string RuneBirdHybrid1_Str = "RuneBirdHybrid1";

		// Token: 0x04000DCC RID: 3532
		public const string Feather_Str = "Feather";

		// Token: 0x04000DCD RID: 3533
		public const string RuneBirdOffensive1_Str = "RuneBirdOffensive1";

		// Token: 0x04000DCE RID: 3534
		public const string RuneBirdUtility1_Str = "RuneBirdUtility1";

		// Token: 0x04000DCF RID: 3535
		public const string RuneBugOffensive1_Str = "RuneBugOffensive1";

		// Token: 0x04000DD0 RID: 3536
		public const string RuneBugDefensive1_Str = "RuneBugDefensive1";

		// Token: 0x04000DD1 RID: 3537
		public const string RuneBugHybrid1_Str = "RuneBugHybrid1";

		// Token: 0x04000DD2 RID: 3538
		public const string RuneBugUtility1_Str = "RuneBugUtility1";

		// Token: 0x04000DD3 RID: 3539
		public const string RuneReptileOffensive1_Str = "RuneReptileOffensive1";

		// Token: 0x04000DD4 RID: 3540
		public const string RuneReptileDefensive1_Str = "RuneReptileDefensive1";

		// Token: 0x04000DD5 RID: 3541
		public const string RuneReptileHybrid1_Str = "RuneReptileHybrid1";

		// Token: 0x04000DD6 RID: 3542
		public const string RuneReptileUtility1_Str = "RuneReptileUtility1";

		// Token: 0x04000DD7 RID: 3543
		public const string RuneMechOffensive1_Str = "RuneMechOffensive1";

		// Token: 0x04000DD8 RID: 3544
		public const string RuneMechHybrid1_Str = "RuneMechHybrid1";

		// Token: 0x04000DD9 RID: 3545
		public const string RuneMechDefensive1_Str = "RuneMechDefensive1";

		// Token: 0x04000DDA RID: 3546
		public const string RuneDawnOffensive1_Str = "RuneDawnOffensive1";

		// Token: 0x04000DDB RID: 3547
		public const string RuneDawnDefensive1_Str = "RuneDawnDefensive1";

		// Token: 0x04000DDC RID: 3548
		public const string RuneDawnHybrid1_Str = "RuneDawnHybrid1";

		// Token: 0x04000DDD RID: 3549
		public const string RuneDawnUtility1_Str = "RuneDawnUtility1";

		// Token: 0x04000DDE RID: 3550
		public const string RuneDuskDefensive1_Str = "RuneDuskDefensive1";

		// Token: 0x04000DDF RID: 3551
		public const string RuneDuskHybrid1_Str = "RuneDuskHybrid1";

		// Token: 0x04000DE0 RID: 3552
		public const string RuneDuskOffensive1_Str = "RuneDuskOffensive1";

		// Token: 0x04000DE1 RID: 3553
		public const string RuneDuskUtility1_Str = "RuneDuskUtility1";

		// Token: 0x04000DE2 RID: 3554
		public const string Immortal_Str = "Immortal";

		// Token: 0x04000DE3 RID: 3555
		public const string Bubble_Str = "Bubble";

		// Token: 0x04000DE4 RID: 3556
		public const string BubbleBomb_Str = "BubbleBomb";

		// Token: 0x04000DE5 RID: 3557
		public const string Doubt_Str = "Doubt";

		// Token: 0x04000DE6 RID: 3558
		public const string Silence_Str = "Silence";

		// Token: 0x04000DE7 RID: 3559
		public const string CardEnergyInFury_Str = "CardEnergyInFury";

		// Token: 0x04000DE8 RID: 3560
		public const string DeathMark_Str = "DeathMark";

		// Token: 0x04000DE9 RID: 3561
		public const string Mavis_Str = "Mavis";

		// Token: 0x04000DEA RID: 3562
		public const string AttackedSelfDamageBoost_Str = "AttackedSelfDamageBoost";

		// Token: 0x04000DEB RID: 3563
		public const string AttackedAddPureWater_Str = "AttackedAddPureWater";

		// Token: 0x04000DEC RID: 3564
		public const string DamageBlock_Str = "DamageBlock";

		// Token: 0x04000DED RID: 3565
		public const string AttackedOpponentDiscardShuffleGoo_Str = "AttackedOpponentDiscardShuffleGoo";

		// Token: 0x04000DEE RID: 3566
		public const string BanishedShield_Str = "BanishedShield";

		// Token: 0x04000DEF RID: 3567
		public const string BanishedHeal_Str = "BanishedHeal";

		// Token: 0x04000DF0 RID: 3568
		public const string NonMultihitBoost_Str = "NonMultihitBoost";

		// Token: 0x04000DF1 RID: 3569
		public const string Sparrow_Str = "Sparrow";

		// Token: 0x04000DF2 RID: 3570
		public const string FruitSloth_Str = "FruitSloth";

		// Token: 0x04000DF3 RID: 3571
		public const string DamageSummon_Str = "DamageSummon";

		// Token: 0x04000DF4 RID: 3572
		public const string Clover_Str = "Clover";

		// Token: 0x04000DF5 RID: 3573
		public const string ShieldBrokenDamageBoost_Str = "ShieldBrokenDamageBoost";

		// Token: 0x04000DF6 RID: 3574
		public const string TakenDamageReduction_Str = "TakenDamageReduction";

		// Token: 0x04000DF7 RID: 3575
		public const string ReflectShieldbase_Str = "ReflectShieldbase";

		// Token: 0x04000DF8 RID: 3576
		public const string RetainAddPacu_Str = "RetainAddPacu";

		// Token: 0x04000DF9 RID: 3577
		public const string Meditate_Str = "Meditate";

		// Token: 0x04000DFA RID: 3578
		public const string Cleanse_Str = "Cleanse";

		// Token: 0x04000DFB RID: 3579
		public const string RetainBonusShield_Str = "RetainBonusShield";

		// Token: 0x04000DFC RID: 3580
		public const string RetainBonusHeal_Str = "RetainBonusHeal";

		// Token: 0x04000DFD RID: 3581
		public const string RetainBonusRage_Str = "RetainBonusRage";

		// Token: 0x04000DFE RID: 3582
		public const string EnergyBoostEvenRound_Str = "EnergyBoostEvenRound";

		// Token: 0x04000DFF RID: 3583
		public const string ShieldDamageAbsorb_Str = "ShieldDamageAbsorb";

		// Token: 0x04000E00 RID: 3584
		public const string DamageReflection_Str = "DamageReflection";

		// Token: 0x04000E01 RID: 3585
		public const string DamageBonusPerDeadAlly_Str = "DamageBonusPerDeadAlly";

		// Token: 0x04000E02 RID: 3586
		public const string Revival_Str = "Revival";

		// Token: 0x04000E03 RID: 3587
		public const string SelfDestruction_Str = "SelfDestruction";

		// Token: 0x04000E04 RID: 3588
		public const string BleedingTaunt_Str = "BleedingTaunt";

		// Token: 0x04000E05 RID: 3589
		public const string NatureProtection_Str = "NatureProtection";

		// Token: 0x04000E06 RID: 3590
		public const string WolfPack_Str = "WolfPack";

		// Token: 0x04000E07 RID: 3591
		public const string ShieldBrokenAddGoo_Str = "ShieldBrokenAddGoo";

		// Token: 0x04000E08 RID: 3592
		public const string Regrow_Str = "Regrow";

		// Token: 0x04000E09 RID: 3593
		public const string ExplodeAndShuffleGoo_Str = "ExplodeAndShuffleGoo";

		// Token: 0x04000E0A RID: 3594
		public const string ExplodeAndApplySleep_Str = "ExplodeAndApplySleep";

		// Token: 0x04000E0B RID: 3595
		public const string ExplodeAndDealDmg_Str = "ExplodeAndDealDmg";

		// Token: 0x04000E0C RID: 3596
		public const string AttackBlock_Str = "AttackBlock";

		// Token: 0x04000E0D RID: 3597
		public const string TurnScaling_Str = "TurnScaling";

		// Token: 0x04000E0E RID: 3598
		public const string MavisCardEnergy_Str = "MavisCardEnergy";

		// Token: 0x04000E0F RID: 3599
		public const string IgnoreSecret_Str = "IgnoreSecret";

		// Token: 0x04000E10 RID: 3600
		public const string PoisonResistance_Str = "PoisonResistance";

		// Token: 0x04000E11 RID: 3601
		public const string RunePlantHybrid1_Str = "RunePlantHybrid1";

		// Token: 0x04000E12 RID: 3602
		public const string RuneAquaUtility1_Str = "RuneAquaUtility1";

		// Token: 0x04000E13 RID: 3603
		public const string RemoveLeaf_Str = "RemoveLeaf";

		// Token: 0x04000E14 RID: 3604
		public const string ShieldBoostPct_Str = "ShieldBoostPct";

		// Token: 0x04000E15 RID: 3605
		public const string BloodMoonActivation_Str = "BloodMoonActivation";

		// Token: 0x04000E16 RID: 3606
		public const string BleedHpAbove_Str = "BleedHpAbove";

		// Token: 0x04000E17 RID: 3607
		public const string SingleAttackBoost_Str = "SingleAttackBoost";

		// Token: 0x04000E18 RID: 3608
		public const string ShieldBrokenDamageBoostTeammates_Str = "ShieldBrokenDamageBoostTeammates";

		// Token: 0x04000E19 RID: 3609
		public const string AttackedSelfDamageBoostTeammates_Str = "AttackedSelfDamageBoostTeammates";

		// Token: 0x04000E1A RID: 3610
		public const string TutorialPve_Str = "TutorialPve";

		// Token: 0x04000E1B RID: 3611
		public const uint PoisonTag = 0U;

		// Token: 0x04000E1C RID: 3612
		public const uint AttackCounterTag = 1U;

		// Token: 0x04000E1D RID: 3613
		public const uint SleepTag = 2U;

		// Token: 0x04000E1E RID: 3614
		public const uint PumpkinTag = 3U;

		// Token: 0x04000E1F RID: 3615
		public const uint DamageIncrementTag = 5U;

		// Token: 0x04000E20 RID: 3616
		public const uint WateringCanTag = 6U;

		// Token: 0x04000E21 RID: 3617
		public const uint CottontailTag = 7U;

		// Token: 0x04000E22 RID: 3618
		public const uint CarrotTag = 8U;

		// Token: 0x04000E23 RID: 3619
		public const uint EnergyGainTag = 9U;

		// Token: 0x04000E24 RID: 3620
		public const uint SummonCounterTag = 10U;

		// Token: 0x04000E25 RID: 3621
		public const uint MushroomTag = 11U;

		// Token: 0x04000E26 RID: 3622
		public const uint TimberTag = 13U;

		// Token: 0x04000E27 RID: 3623
		public const uint TauntTag = 14U;

		// Token: 0x04000E28 RID: 3624
		public const uint RobinTag = 16U;

		// Token: 0x04000E29 RID: 3625
		public const uint WeakTag = 17U;

		// Token: 0x04000E2A RID: 3626
		public const uint FearTag = 18U;

		// Token: 0x04000E2B RID: 3627
		public const uint BleedTag = 19U;

		// Token: 0x04000E2C RID: 3628
		public const uint JinxTag = 20U;

		// Token: 0x04000E2D RID: 3629
		public const uint KingfisherTag = 21U;

		// Token: 0x04000E2E RID: 3630
		public const uint SnailShellTag = 22U;

		// Token: 0x04000E2F RID: 3631
		public const uint FishSnackTag = 23U;

		// Token: 0x04000E30 RID: 3632
		public const uint SecretFearTag = 24U;

		// Token: 0x04000E31 RID: 3633
		public const uint SakuraTag = 25U;

		// Token: 0x04000E32 RID: 3634
		public const uint HermitTag = 26U;

		// Token: 0x04000E33 RID: 3635
		public const uint FragileTag = 27U;

		// Token: 0x04000E34 RID: 3636
		public const uint ThornTag = 28U;

		// Token: 0x04000E35 RID: 3637
		public const uint BumpyTag = 29U;

		// Token: 0x04000E36 RID: 3638
		public const uint SnakeJarTag = 30U;

		// Token: 0x04000E37 RID: 3639
		public const uint DamageBoostTag = 31U;

		// Token: 0x04000E38 RID: 3640
		public const uint ShoweringTag = 32U;

		// Token: 0x04000E39 RID: 3641
		public const uint RegenerationTag = 33U;

		// Token: 0x04000E3A RID: 3642
		public const uint BloodlustTag = 34U;

		// Token: 0x04000E3B RID: 3643
		public const uint StalwartTag = 35U;

		// Token: 0x04000E3C RID: 3644
		public const uint CardDrawerTag = 36U;

		// Token: 0x04000E3D RID: 3645
		public const uint BarricadeTag = 37U;

		// Token: 0x04000E3E RID: 3646
		public const uint FuryStrikesTag = 38U;

		// Token: 0x04000E3F RID: 3647
		public const uint StackingUpTag = 39U;

		// Token: 0x04000E40 RID: 3648
		public const uint AutoShieldTag = 40U;

		// Token: 0x04000E41 RID: 3649
		public const uint OneTwoThreeTag = 41U;

		// Token: 0x04000E42 RID: 3650
		public const uint BurnTag = 42U;

		// Token: 0x04000E43 RID: 3651
		public const uint DamageAscentTag = 43U;

		// Token: 0x04000E44 RID: 3652
		public const uint DrawPromotionTag = 44U;

		// Token: 0x04000E45 RID: 3653
		public const uint HealingBoostTag = 45U;

		// Token: 0x04000E46 RID: 3654
		public const uint HealingUpTag = 46U;

		// Token: 0x04000E47 RID: 3655
		public const uint DamageUpTag = 47U;

		// Token: 0x04000E48 RID: 3656
		public const uint VulnerableTag = 48U;

		// Token: 0x04000E49 RID: 3657
		public const uint HealingAscentTag = 49U;

		// Token: 0x04000E4A RID: 3658
		public const uint HealBlockTag = 50U;

		// Token: 0x04000E4B RID: 3659
		public const uint HealingReductionTag = 51U;

		// Token: 0x04000E4C RID: 3660
		public const uint HealingDownTag = 52U;

		// Token: 0x04000E4D RID: 3661
		public const uint HealingDescentTag = 53U;

		// Token: 0x04000E4E RID: 3662
		public const uint DamageReductionTag = 54U;

		// Token: 0x04000E4F RID: 3663
		public const uint DamageDownTag = 55U;

		// Token: 0x04000E50 RID: 3664
		public const uint DamageDescentTag = 56U;

		// Token: 0x04000E51 RID: 3665
		public const uint SalveTag = 58U;

		// Token: 0x04000E52 RID: 3666
		public const uint ShieldBoostTag = 59U;

		// Token: 0x04000E53 RID: 3667
		public const uint ShieldUpTag = 60U;

		// Token: 0x04000E54 RID: 3668
		public const uint ShieldAscentTag = 61U;

		// Token: 0x04000E55 RID: 3669
		public const uint LifestealTag = 62U;

		// Token: 0x04000E56 RID: 3670
		public const uint ShieldReductionTag = 63U;

		// Token: 0x04000E57 RID: 3671
		public const uint ShieldDownTag = 64U;

		// Token: 0x04000E58 RID: 3672
		public const uint ShieldDescentTag = 65U;

		// Token: 0x04000E59 RID: 3673
		public const uint ImpendingShieldTag = 66U;

		// Token: 0x04000E5A RID: 3674
		public const uint RustyTag = 67U;

		// Token: 0x04000E5B RID: 3675
		public const uint StunnedTag = 68U;

		// Token: 0x04000E5C RID: 3676
		public const uint HexTag = 69U;

		// Token: 0x04000E5D RID: 3677
		public const uint StealthTag = 70U;

		// Token: 0x04000E5E RID: 3678
		public const uint StumbleTag = 71U;

		// Token: 0x04000E5F RID: 3679
		public const uint DrawBindingTag = 72U;

		// Token: 0x04000E60 RID: 3680
		public const uint CleanserTag = 73U;

		// Token: 0x04000E61 RID: 3681
		public const uint DisarmedTag = 74U;

		// Token: 0x04000E62 RID: 3682
		public const uint OrderOfMeritTag = 75U;

		// Token: 0x04000E63 RID: 3683
		public const uint BangTag = 76U;

		// Token: 0x04000E64 RID: 3684
		public const uint PoisonSpitTag = 77U;

		// Token: 0x04000E65 RID: 3685
		public const uint SmallFrillTag = 78U;

		// Token: 0x04000E66 RID: 3686
		public const uint TinyTurtleTag = 79U;

		// Token: 0x04000E67 RID: 3687
		public const uint GranmaFanTag = 80U;

		// Token: 0x04000E68 RID: 3688
		public const uint FeatherFanTag = 81U;

		// Token: 0x04000E69 RID: 3689
		public const uint SwirlTag = 82U;

		// Token: 0x04000E6A RID: 3690
		public const uint GreenThornsTag = 83U;

		// Token: 0x04000E6B RID: 3691
		public const uint IndianStarTag = 84U;

		// Token: 0x04000E6C RID: 3692
		public const uint WallGeckoTag = 85U;

		// Token: 0x04000E6D RID: 3693
		public const uint TinyDinoTag = 86U;

		// Token: 0x04000E6E RID: 3694
		public const uint FuryTag = 87U;

		// Token: 0x04000E6F RID: 3695
		public const uint RageTag = 88U;

		// Token: 0x04000E70 RID: 3696
		public const uint BelieberTag = 89U;

		// Token: 0x04000E71 RID: 3697
		public const uint ZenTag = 90U;

		// Token: 0x04000E72 RID: 3698
		public const uint LethalTag = 91U;

		// Token: 0x04000E73 RID: 3699
		public const uint EarBreathingTag = 93U;

		// Token: 0x04000E74 RID: 3700
		public const uint EarwingTag = 94U;

		// Token: 0x04000E75 RID: 3701
		public const uint PupaeTag = 95U;

		// Token: 0x04000E76 RID: 3702
		public const uint ThornyCaterpillarTag = 96U;

		// Token: 0x04000E77 RID: 3703
		public const uint PerchTag = 97U;

		// Token: 0x04000E78 RID: 3704
		public const uint TinyFanTag = 98U;

		// Token: 0x04000E79 RID: 3705
		public const uint GeroTag = 99U;

		// Token: 0x04000E7A RID: 3706
		public const uint ClamshellTag = 100U;

		// Token: 0x04000E7B RID: 3707
		public const uint LeafyTag = 101U;

		// Token: 0x04000E7C RID: 3708
		public const uint SpongeTag = 102U;

		// Token: 0x04000E7D RID: 3709
		public const uint PotatoLeafTag = 103U;

		// Token: 0x04000E7E RID: 3710
		public const uint WingHornTag = 104U;

		// Token: 0x04000E7F RID: 3711
		public const uint CardRemovalTag = 105U;

		// Token: 0x04000E80 RID: 3712
		public const uint BloodMoonTag = 106U;

		// Token: 0x04000E81 RID: 3713
		public const uint MultihitBoostTag = 107U;

		// Token: 0x04000E82 RID: 3714
		public const uint LadybugGogglesTag = 108U;

		// Token: 0x04000E83 RID: 3715
		public const uint AquaticBabyTag = 109U;

		// Token: 0x04000E84 RID: 3716
		public const uint FoxyTag = 110U;

		// Token: 0x04000E85 RID: 3717
		public const uint MysterySeedTag = 111U;

		// Token: 0x04000E86 RID: 3718
		public const uint TetrixCleanserTag = 112U;

		// Token: 0x04000E87 RID: 3719
		public const uint CursedDollHealTag = 113U;

		// Token: 0x04000E88 RID: 3720
		public const uint PhantomTag = 114U;

		// Token: 0x04000E89 RID: 3721
		public const uint BrimstoneTag = 115U;

		// Token: 0x04000E8A RID: 3722
		public const uint AttackedWeakTag = 116U;

		// Token: 0x04000E8B RID: 3723
		public const uint CursedDollShieldTag = 117U;

		// Token: 0x04000E8C RID: 3724
		public const uint TetrixDamageBoostTag = 118U;

		// Token: 0x04000E8D RID: 3725
		public const uint LeafTag = 119U;

		// Token: 0x04000E8E RID: 3726
		public const uint SummonHpBoostTag = 120U;

		// Token: 0x04000E8F RID: 3727
		public const uint DamageFromSummonTag = 121U;

		// Token: 0x04000E90 RID: 3728
		public const uint HpRecoverTag = 122U;

		// Token: 0x04000E91 RID: 3729
		public const uint AttackClassBonusTag = 123U;

		// Token: 0x04000E92 RID: 3730
		public const uint ShieldClassBonusTag = 124U;

		// Token: 0x04000E93 RID: 3731
		public const uint HealClassBonusTag = 125U;

		// Token: 0x04000E94 RID: 3732
		public const uint RuneAquaticOffensive1Tag = 126U;

		// Token: 0x04000E95 RID: 3733
		public const uint RuneAquaticDefensive1Tag = 127U;

		// Token: 0x04000E96 RID: 3734
		public const uint RuneAquaticHybrid1Tag = 128U;

		// Token: 0x04000E97 RID: 3735
		public const uint RuneBeastOffensive1Tag = 129U;

		// Token: 0x04000E98 RID: 3736
		public const uint RuneBeastDefensive1Tag = 130U;

		// Token: 0x04000E99 RID: 3737
		public const uint RuneBeastUtility1Tag = 131U;

		// Token: 0x04000E9A RID: 3738
		public const uint RuneBeastHybrid1Tag = 132U;

		// Token: 0x04000E9B RID: 3739
		public const uint RunePlantOffensive1Tag = 133U;

		// Token: 0x04000E9C RID: 3740
		public const uint RunePlantDefensive1Tag = 134U;

		// Token: 0x04000E9D RID: 3741
		public const uint RuneNeutralOffensive1Tag = 135U;

		// Token: 0x04000E9E RID: 3742
		public const uint EnergyBoostTag = 136U;

		// Token: 0x04000E9F RID: 3743
		public const uint RunePlantUtility1Tag = 137U;

		// Token: 0x04000EA0 RID: 3744
		public const uint HealingIncrementTag = 138U;

		// Token: 0x04000EA1 RID: 3745
		public const uint RuneBirdDefensive1Tag = 139U;

		// Token: 0x04000EA2 RID: 3746
		public const uint RuneBirdHybrid1Tag = 140U;

		// Token: 0x04000EA3 RID: 3747
		public const uint FeatherTag = 141U;

		// Token: 0x04000EA4 RID: 3748
		public const uint RuneBirdOffensive1Tag = 142U;

		// Token: 0x04000EA5 RID: 3749
		public const uint RuneBirdUtility1Tag = 143U;

		// Token: 0x04000EA6 RID: 3750
		public const uint RuneBugOffensive1Tag = 144U;

		// Token: 0x04000EA7 RID: 3751
		public const uint RuneBugDefensive1Tag = 145U;

		// Token: 0x04000EA8 RID: 3752
		public const uint RuneBugHybrid1Tag = 146U;

		// Token: 0x04000EA9 RID: 3753
		public const uint RuneBugUtility1Tag = 147U;

		// Token: 0x04000EAA RID: 3754
		public const uint RuneReptileOffensive1Tag = 148U;

		// Token: 0x04000EAB RID: 3755
		public const uint RuneReptileDefensive1Tag = 149U;

		// Token: 0x04000EAC RID: 3756
		public const uint RuneReptileHybrid1Tag = 150U;

		// Token: 0x04000EAD RID: 3757
		public const uint RuneReptileUtility1Tag = 151U;

		// Token: 0x04000EAE RID: 3758
		public const uint RuneMechOffensive1Tag = 152U;

		// Token: 0x04000EAF RID: 3759
		public const uint RuneMechHybrid1Tag = 153U;

		// Token: 0x04000EB0 RID: 3760
		public const uint RuneMechDefensive1Tag = 154U;

		// Token: 0x04000EB1 RID: 3761
		public const uint RuneDawnOffensive1Tag = 155U;

		// Token: 0x04000EB2 RID: 3762
		public const uint RuneDawnDefensive1Tag = 156U;

		// Token: 0x04000EB3 RID: 3763
		public const uint RuneDawnHybrid1Tag = 157U;

		// Token: 0x04000EB4 RID: 3764
		public const uint RuneDawnUtility1Tag = 158U;

		// Token: 0x04000EB5 RID: 3765
		public const uint RuneDuskDefensive1Tag = 159U;

		// Token: 0x04000EB6 RID: 3766
		public const uint RuneDuskHybrid1Tag = 160U;

		// Token: 0x04000EB7 RID: 3767
		public const uint RuneDuskOffensive1Tag = 161U;

		// Token: 0x04000EB8 RID: 3768
		public const uint RuneDuskUtility1Tag = 162U;

		// Token: 0x04000EB9 RID: 3769
		public const uint ImmortalTag = 163U;

		// Token: 0x04000EBA RID: 3770
		public const uint BubbleTag = 164U;

		// Token: 0x04000EBB RID: 3771
		public const uint BubbleBombTag = 165U;

		// Token: 0x04000EBC RID: 3772
		public const uint DoubtTag = 166U;

		// Token: 0x04000EBD RID: 3773
		public const uint SilenceTag = 167U;

		// Token: 0x04000EBE RID: 3774
		public const uint CardEnergyInFuryTag = 168U;

		// Token: 0x04000EBF RID: 3775
		public const uint DeathMarkTag = 169U;

		// Token: 0x04000EC0 RID: 3776
		public const uint MavisTag = 170U;

		// Token: 0x04000EC1 RID: 3777
		public const uint AttackedSelfDamageBoostTag = 171U;

		// Token: 0x04000EC2 RID: 3778
		public const uint AttackedAddPureWaterTag = 172U;

		// Token: 0x04000EC3 RID: 3779
		public const uint DamageBlockTag = 173U;

		// Token: 0x04000EC4 RID: 3780
		public const uint AttackedOpponentDiscardShuffleGooTag = 174U;

		// Token: 0x04000EC5 RID: 3781
		public const uint BanishedShieldTag = 175U;

		// Token: 0x04000EC6 RID: 3782
		public const uint BanishedHealTag = 176U;

		// Token: 0x04000EC7 RID: 3783
		public const uint NonMultihitBoostTag = 177U;

		// Token: 0x04000EC8 RID: 3784
		public const uint SparrowTag = 178U;

		// Token: 0x04000EC9 RID: 3785
		public const uint FruitSlothTag = 179U;

		// Token: 0x04000ECA RID: 3786
		public const uint DamageSummonTag = 180U;

		// Token: 0x04000ECB RID: 3787
		public const uint CloverTag = 181U;

		// Token: 0x04000ECC RID: 3788
		public const uint ShieldBrokenDamageBoostTag = 182U;

		// Token: 0x04000ECD RID: 3789
		public const uint TakenDamageReductionTag = 183U;

		// Token: 0x04000ECE RID: 3790
		public const uint ReflectShieldbaseTag = 184U;

		// Token: 0x04000ECF RID: 3791
		public const uint RetainAddPacuTag = 185U;

		// Token: 0x04000ED0 RID: 3792
		public const uint MeditateTag = 186U;

		// Token: 0x04000ED1 RID: 3793
		public const uint CleanseTag = 187U;

		// Token: 0x04000ED2 RID: 3794
		public const uint RetainBonusShieldTag = 188U;

		// Token: 0x04000ED3 RID: 3795
		public const uint RetainBonusHealTag = 189U;

		// Token: 0x04000ED4 RID: 3796
		public const uint RetainBonusRageTag = 190U;

		// Token: 0x04000ED5 RID: 3797
		public const uint EnergyBoostEvenRoundTag = 191U;

		// Token: 0x04000ED6 RID: 3798
		public const uint ShieldDamageAbsorbTag = 192U;

		// Token: 0x04000ED7 RID: 3799
		public const uint DamageReflectionTag = 193U;

		// Token: 0x04000ED8 RID: 3800
		public const uint DamageBonusPerDeadAllyTag = 194U;

		// Token: 0x04000ED9 RID: 3801
		public const uint RevivalTag = 195U;

		// Token: 0x04000EDA RID: 3802
		public const uint SelfDestructionTag = 196U;

		// Token: 0x04000EDB RID: 3803
		public const uint BleedingTauntTag = 197U;

		// Token: 0x04000EDC RID: 3804
		public const uint NatureProtectionTag = 198U;

		// Token: 0x04000EDD RID: 3805
		public const uint WolfPackTag = 199U;

		// Token: 0x04000EDE RID: 3806
		public const uint ShieldBrokenAddGooTag = 200U;

		// Token: 0x04000EDF RID: 3807
		public const uint RegrowTag = 201U;

		// Token: 0x04000EE0 RID: 3808
		public const uint ExplodeAndShuffleGooTag = 202U;

		// Token: 0x04000EE1 RID: 3809
		public const uint ExplodeAndApplySleepTag = 203U;

		// Token: 0x04000EE2 RID: 3810
		public const uint ExplodeAndDealDmgTag = 204U;

		// Token: 0x04000EE3 RID: 3811
		public const uint AttackBlockTag = 205U;

		// Token: 0x04000EE4 RID: 3812
		public const uint TurnScalingTag = 206U;

		// Token: 0x04000EE5 RID: 3813
		public const uint MavisCardEnergyTag = 207U;

		// Token: 0x04000EE6 RID: 3814
		public const uint IgnoreSecretTag = 208U;

		// Token: 0x04000EE7 RID: 3815
		public const uint PoisonResistanceTag = 209U;

		// Token: 0x04000EE8 RID: 3816
		public const uint RunePlantHybrid1Tag = 210U;

		// Token: 0x04000EE9 RID: 3817
		public const uint RuneAquaUtility1Tag = 211U;

		// Token: 0x04000EEA RID: 3818
		public const uint RemoveLeafTag = 212U;

		// Token: 0x04000EEB RID: 3819
		public const uint ShieldBoostPctTag = 213U;

		// Token: 0x04000EEC RID: 3820
		public const uint BloodMoonActivationTag = 214U;

		// Token: 0x04000EED RID: 3821
		public const uint BleedHpAboveTag = 215U;

		// Token: 0x04000EEE RID: 3822
		public const uint SingleAttackBoostTag = 216U;

		// Token: 0x04000EEF RID: 3823
		public const uint ShieldBrokenDamageBoostTeammatesTag = 217U;

		// Token: 0x04000EF0 RID: 3824
		public const uint AttackedSelfDamageBoostTeammatesTag = 218U;

		// Token: 0x04000EF1 RID: 3825
		public const uint TutorialPveTag = 219U;

		// Token: 0x020002DA RID: 730
		public sealed class Poison : IState
		{
			// Token: 0x170008CE RID: 2254
			// (get) Token: 0x06002254 RID: 8788 RVA: 0x0004ED7D File Offset: 0x0004CF7D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002255 RID: 8789 RVA: 0x0004ED85 File Offset: 0x0004CF85
			internal Poison(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002256 RID: 8790 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002257 RID: 8791 RVA: 0x0004ED9D File Offset: 0x0004CF9D
			internal static StatusCode.Poison Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Poison poison = new StatusCode.Poison(path);
				poison.Replace(reader, false);
				return poison;
			}

			// Token: 0x06002258 RID: 8792 RVA: 0x0004EDB0 File Offset: 0x0004CFB0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002259 RID: 8793 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600225A RID: 8794 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600225B RID: 8795 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600225C RID: 8796 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600225D RID: 8797 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600225E RID: 8798 RVA: 0x0004EDC8 File Offset: 0x0004CFC8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Poison>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Poison> e = new FieldUpdateEventArgs<TValue, StatusCode.Poison>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002DB RID: 731
		public sealed class AttackCounter : IState
		{
			// Token: 0x170008CF RID: 2255
			// (get) Token: 0x0600225F RID: 8799 RVA: 0x0004EDF1 File Offset: 0x0004CFF1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002260 RID: 8800 RVA: 0x0004EDF9 File Offset: 0x0004CFF9
			internal AttackCounter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002261 RID: 8801 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002262 RID: 8802 RVA: 0x0004EE11 File Offset: 0x0004D011
			internal static StatusCode.AttackCounter Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AttackCounter attackCounter = new StatusCode.AttackCounter(path);
				attackCounter.Replace(reader, false);
				return attackCounter;
			}

			// Token: 0x06002263 RID: 8803 RVA: 0x0004EE24 File Offset: 0x0004D024
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002264 RID: 8804 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002265 RID: 8805 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002266 RID: 8806 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002267 RID: 8807 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002268 RID: 8808 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002269 RID: 8809 RVA: 0x0004EE3C File Offset: 0x0004D03C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AttackCounter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AttackCounter> e = new FieldUpdateEventArgs<TValue, StatusCode.AttackCounter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002DC RID: 732
		public sealed class Sleep : IState
		{
			// Token: 0x170008D0 RID: 2256
			// (get) Token: 0x0600226A RID: 8810 RVA: 0x0004EE65 File Offset: 0x0004D065
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600226B RID: 8811 RVA: 0x0004EE6D File Offset: 0x0004D06D
			internal Sleep(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600226C RID: 8812 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600226D RID: 8813 RVA: 0x0004EE85 File Offset: 0x0004D085
			internal static StatusCode.Sleep Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Sleep sleep = new StatusCode.Sleep(path);
				sleep.Replace(reader, false);
				return sleep;
			}

			// Token: 0x0600226E RID: 8814 RVA: 0x0004EE98 File Offset: 0x0004D098
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600226F RID: 8815 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002270 RID: 8816 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002271 RID: 8817 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002272 RID: 8818 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002273 RID: 8819 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002274 RID: 8820 RVA: 0x0004EEB0 File Offset: 0x0004D0B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Sleep>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Sleep> e = new FieldUpdateEventArgs<TValue, StatusCode.Sleep>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002DD RID: 733
		public sealed class Pumpkin : IState
		{
			// Token: 0x170008D1 RID: 2257
			// (get) Token: 0x06002275 RID: 8821 RVA: 0x0004EED9 File Offset: 0x0004D0D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002276 RID: 8822 RVA: 0x0004EEE1 File Offset: 0x0004D0E1
			internal Pumpkin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002277 RID: 8823 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002278 RID: 8824 RVA: 0x0004EEF9 File Offset: 0x0004D0F9
			internal static StatusCode.Pumpkin Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Pumpkin pumpkin = new StatusCode.Pumpkin(path);
				pumpkin.Replace(reader, false);
				return pumpkin;
			}

			// Token: 0x06002279 RID: 8825 RVA: 0x0004EF0C File Offset: 0x0004D10C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600227A RID: 8826 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600227B RID: 8827 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600227C RID: 8828 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600227D RID: 8829 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600227E RID: 8830 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600227F RID: 8831 RVA: 0x0004EF24 File Offset: 0x0004D124
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Pumpkin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Pumpkin> e = new FieldUpdateEventArgs<TValue, StatusCode.Pumpkin>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002DE RID: 734
		public sealed class DamageIncrement : IState
		{
			// Token: 0x170008D2 RID: 2258
			// (get) Token: 0x06002280 RID: 8832 RVA: 0x0004EF4D File Offset: 0x0004D14D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002281 RID: 8833 RVA: 0x0004EF55 File Offset: 0x0004D155
			internal DamageIncrement(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002282 RID: 8834 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002283 RID: 8835 RVA: 0x0004EF6D File Offset: 0x0004D16D
			internal static StatusCode.DamageIncrement Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageIncrement damageIncrement = new StatusCode.DamageIncrement(path);
				damageIncrement.Replace(reader, false);
				return damageIncrement;
			}

			// Token: 0x06002284 RID: 8836 RVA: 0x0004EF80 File Offset: 0x0004D180
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002285 RID: 8837 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002286 RID: 8838 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002287 RID: 8839 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002288 RID: 8840 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002289 RID: 8841 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600228A RID: 8842 RVA: 0x0004EF98 File Offset: 0x0004D198
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageIncrement>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageIncrement> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageIncrement>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002DF RID: 735
		public sealed class WateringCan : IState
		{
			// Token: 0x170008D3 RID: 2259
			// (get) Token: 0x0600228B RID: 8843 RVA: 0x0004EFC1 File Offset: 0x0004D1C1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600228C RID: 8844 RVA: 0x0004EFC9 File Offset: 0x0004D1C9
			internal WateringCan(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600228D RID: 8845 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600228E RID: 8846 RVA: 0x0004EFE1 File Offset: 0x0004D1E1
			internal static StatusCode.WateringCan Deserialize(IReader reader, Path path = null)
			{
				StatusCode.WateringCan wateringCan = new StatusCode.WateringCan(path);
				wateringCan.Replace(reader, false);
				return wateringCan;
			}

			// Token: 0x0600228F RID: 8847 RVA: 0x0004EFF4 File Offset: 0x0004D1F4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002290 RID: 8848 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002291 RID: 8849 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002292 RID: 8850 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002293 RID: 8851 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002294 RID: 8852 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002295 RID: 8853 RVA: 0x0004F00C File Offset: 0x0004D20C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.WateringCan>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.WateringCan> e = new FieldUpdateEventArgs<TValue, StatusCode.WateringCan>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E0 RID: 736
		public sealed class Cottontail : IState
		{
			// Token: 0x170008D4 RID: 2260
			// (get) Token: 0x06002296 RID: 8854 RVA: 0x0004F035 File Offset: 0x0004D235
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002297 RID: 8855 RVA: 0x0004F03D File Offset: 0x0004D23D
			internal Cottontail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002298 RID: 8856 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002299 RID: 8857 RVA: 0x0004F055 File Offset: 0x0004D255
			internal static StatusCode.Cottontail Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Cottontail cottontail = new StatusCode.Cottontail(path);
				cottontail.Replace(reader, false);
				return cottontail;
			}

			// Token: 0x0600229A RID: 8858 RVA: 0x0004F068 File Offset: 0x0004D268
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600229B RID: 8859 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600229C RID: 8860 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600229D RID: 8861 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600229E RID: 8862 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600229F RID: 8863 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022A0 RID: 8864 RVA: 0x0004F080 File Offset: 0x0004D280
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Cottontail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Cottontail> e = new FieldUpdateEventArgs<TValue, StatusCode.Cottontail>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E1 RID: 737
		public sealed class Carrot : IState
		{
			// Token: 0x170008D5 RID: 2261
			// (get) Token: 0x060022A1 RID: 8865 RVA: 0x0004F0A9 File Offset: 0x0004D2A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060022A2 RID: 8866 RVA: 0x0004F0B1 File Offset: 0x0004D2B1
			internal Carrot(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060022A3 RID: 8867 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060022A4 RID: 8868 RVA: 0x0004F0C9 File Offset: 0x0004D2C9
			internal static StatusCode.Carrot Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Carrot carrot = new StatusCode.Carrot(path);
				carrot.Replace(reader, false);
				return carrot;
			}

			// Token: 0x060022A5 RID: 8869 RVA: 0x0004F0DC File Offset: 0x0004D2DC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060022A6 RID: 8870 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060022A7 RID: 8871 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060022A8 RID: 8872 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022A9 RID: 8873 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022AA RID: 8874 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022AB RID: 8875 RVA: 0x0004F0F4 File Offset: 0x0004D2F4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Carrot>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Carrot> e = new FieldUpdateEventArgs<TValue, StatusCode.Carrot>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E2 RID: 738
		public sealed class EnergyGain : IState
		{
			// Token: 0x170008D6 RID: 2262
			// (get) Token: 0x060022AC RID: 8876 RVA: 0x0004F11D File Offset: 0x0004D31D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060022AD RID: 8877 RVA: 0x0004F125 File Offset: 0x0004D325
			internal EnergyGain(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060022AE RID: 8878 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060022AF RID: 8879 RVA: 0x0004F13D File Offset: 0x0004D33D
			internal static StatusCode.EnergyGain Deserialize(IReader reader, Path path = null)
			{
				StatusCode.EnergyGain energyGain = new StatusCode.EnergyGain(path);
				energyGain.Replace(reader, false);
				return energyGain;
			}

			// Token: 0x060022B0 RID: 8880 RVA: 0x0004F150 File Offset: 0x0004D350
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060022B1 RID: 8881 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060022B2 RID: 8882 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060022B3 RID: 8883 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022B4 RID: 8884 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022B5 RID: 8885 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022B6 RID: 8886 RVA: 0x0004F168 File Offset: 0x0004D368
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.EnergyGain>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.EnergyGain> e = new FieldUpdateEventArgs<TValue, StatusCode.EnergyGain>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E3 RID: 739
		public sealed class SummonCounter : IState
		{
			// Token: 0x170008D7 RID: 2263
			// (get) Token: 0x060022B7 RID: 8887 RVA: 0x0004F191 File Offset: 0x0004D391
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060022B8 RID: 8888 RVA: 0x0004F199 File Offset: 0x0004D399
			internal SummonCounter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060022B9 RID: 8889 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060022BA RID: 8890 RVA: 0x0004F1B1 File Offset: 0x0004D3B1
			internal static StatusCode.SummonCounter Deserialize(IReader reader, Path path = null)
			{
				StatusCode.SummonCounter summonCounter = new StatusCode.SummonCounter(path);
				summonCounter.Replace(reader, false);
				return summonCounter;
			}

			// Token: 0x060022BB RID: 8891 RVA: 0x0004F1C4 File Offset: 0x0004D3C4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060022BC RID: 8892 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060022BD RID: 8893 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060022BE RID: 8894 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022BF RID: 8895 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022C0 RID: 8896 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022C1 RID: 8897 RVA: 0x0004F1DC File Offset: 0x0004D3DC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.SummonCounter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.SummonCounter> e = new FieldUpdateEventArgs<TValue, StatusCode.SummonCounter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E4 RID: 740
		public sealed class Mushroom : IState
		{
			// Token: 0x170008D8 RID: 2264
			// (get) Token: 0x060022C2 RID: 8898 RVA: 0x0004F205 File Offset: 0x0004D405
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060022C3 RID: 8899 RVA: 0x0004F20D File Offset: 0x0004D40D
			internal Mushroom(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060022C4 RID: 8900 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060022C5 RID: 8901 RVA: 0x0004F225 File Offset: 0x0004D425
			internal static StatusCode.Mushroom Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Mushroom mushroom = new StatusCode.Mushroom(path);
				mushroom.Replace(reader, false);
				return mushroom;
			}

			// Token: 0x060022C6 RID: 8902 RVA: 0x0004F238 File Offset: 0x0004D438
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060022C7 RID: 8903 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060022C8 RID: 8904 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060022C9 RID: 8905 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022CA RID: 8906 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022CB RID: 8907 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022CC RID: 8908 RVA: 0x0004F250 File Offset: 0x0004D450
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Mushroom>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Mushroom> e = new FieldUpdateEventArgs<TValue, StatusCode.Mushroom>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E5 RID: 741
		public sealed class Timber : IState
		{
			// Token: 0x170008D9 RID: 2265
			// (get) Token: 0x060022CD RID: 8909 RVA: 0x0004F279 File Offset: 0x0004D479
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060022CE RID: 8910 RVA: 0x0004F281 File Offset: 0x0004D481
			internal Timber(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060022CF RID: 8911 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060022D0 RID: 8912 RVA: 0x0004F299 File Offset: 0x0004D499
			internal static StatusCode.Timber Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Timber timber = new StatusCode.Timber(path);
				timber.Replace(reader, false);
				return timber;
			}

			// Token: 0x060022D1 RID: 8913 RVA: 0x0004F2AC File Offset: 0x0004D4AC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060022D2 RID: 8914 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060022D3 RID: 8915 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060022D4 RID: 8916 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022D5 RID: 8917 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022D6 RID: 8918 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022D7 RID: 8919 RVA: 0x0004F2C4 File Offset: 0x0004D4C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Timber>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Timber> e = new FieldUpdateEventArgs<TValue, StatusCode.Timber>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E6 RID: 742
		public sealed class Taunt : IState
		{
			// Token: 0x170008DA RID: 2266
			// (get) Token: 0x060022D8 RID: 8920 RVA: 0x0004F2ED File Offset: 0x0004D4ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060022D9 RID: 8921 RVA: 0x0004F2F5 File Offset: 0x0004D4F5
			internal Taunt(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060022DA RID: 8922 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060022DB RID: 8923 RVA: 0x0004F30D File Offset: 0x0004D50D
			internal static StatusCode.Taunt Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Taunt taunt = new StatusCode.Taunt(path);
				taunt.Replace(reader, false);
				return taunt;
			}

			// Token: 0x060022DC RID: 8924 RVA: 0x0004F320 File Offset: 0x0004D520
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060022DD RID: 8925 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060022DE RID: 8926 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060022DF RID: 8927 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022E0 RID: 8928 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022E1 RID: 8929 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022E2 RID: 8930 RVA: 0x0004F338 File Offset: 0x0004D538
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Taunt>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Taunt> e = new FieldUpdateEventArgs<TValue, StatusCode.Taunt>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E7 RID: 743
		public sealed class Robin : IState
		{
			// Token: 0x170008DB RID: 2267
			// (get) Token: 0x060022E3 RID: 8931 RVA: 0x0004F361 File Offset: 0x0004D561
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060022E4 RID: 8932 RVA: 0x0004F369 File Offset: 0x0004D569
			internal Robin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060022E5 RID: 8933 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060022E6 RID: 8934 RVA: 0x0004F381 File Offset: 0x0004D581
			internal static StatusCode.Robin Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Robin robin = new StatusCode.Robin(path);
				robin.Replace(reader, false);
				return robin;
			}

			// Token: 0x060022E7 RID: 8935 RVA: 0x0004F394 File Offset: 0x0004D594
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060022E8 RID: 8936 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060022E9 RID: 8937 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060022EA RID: 8938 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022EB RID: 8939 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022EC RID: 8940 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022ED RID: 8941 RVA: 0x0004F3AC File Offset: 0x0004D5AC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Robin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Robin> e = new FieldUpdateEventArgs<TValue, StatusCode.Robin>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E8 RID: 744
		public sealed class Weak : IState
		{
			// Token: 0x170008DC RID: 2268
			// (get) Token: 0x060022EE RID: 8942 RVA: 0x0004F3D5 File Offset: 0x0004D5D5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060022EF RID: 8943 RVA: 0x0004F3DD File Offset: 0x0004D5DD
			internal Weak(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060022F0 RID: 8944 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060022F1 RID: 8945 RVA: 0x0004F3F5 File Offset: 0x0004D5F5
			internal static StatusCode.Weak Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Weak weak = new StatusCode.Weak(path);
				weak.Replace(reader, false);
				return weak;
			}

			// Token: 0x060022F2 RID: 8946 RVA: 0x0004F408 File Offset: 0x0004D608
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060022F3 RID: 8947 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060022F4 RID: 8948 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060022F5 RID: 8949 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022F6 RID: 8950 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022F7 RID: 8951 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022F8 RID: 8952 RVA: 0x0004F420 File Offset: 0x0004D620
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Weak>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Weak> e = new FieldUpdateEventArgs<TValue, StatusCode.Weak>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002E9 RID: 745
		public sealed class Fear : IState
		{
			// Token: 0x170008DD RID: 2269
			// (get) Token: 0x060022F9 RID: 8953 RVA: 0x0004F449 File Offset: 0x0004D649
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060022FA RID: 8954 RVA: 0x0004F451 File Offset: 0x0004D651
			internal Fear(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060022FB RID: 8955 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060022FC RID: 8956 RVA: 0x0004F469 File Offset: 0x0004D669
			internal static StatusCode.Fear Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Fear fear = new StatusCode.Fear(path);
				fear.Replace(reader, false);
				return fear;
			}

			// Token: 0x060022FD RID: 8957 RVA: 0x0004F47C File Offset: 0x0004D67C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060022FE RID: 8958 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060022FF RID: 8959 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002300 RID: 8960 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002301 RID: 8961 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002302 RID: 8962 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002303 RID: 8963 RVA: 0x0004F494 File Offset: 0x0004D694
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Fear>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Fear> e = new FieldUpdateEventArgs<TValue, StatusCode.Fear>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002EA RID: 746
		public sealed class Bleed : IState
		{
			// Token: 0x170008DE RID: 2270
			// (get) Token: 0x06002304 RID: 8964 RVA: 0x0004F4BD File Offset: 0x0004D6BD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002305 RID: 8965 RVA: 0x0004F4C5 File Offset: 0x0004D6C5
			internal Bleed(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002306 RID: 8966 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002307 RID: 8967 RVA: 0x0004F4DD File Offset: 0x0004D6DD
			internal static StatusCode.Bleed Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Bleed bleed = new StatusCode.Bleed(path);
				bleed.Replace(reader, false);
				return bleed;
			}

			// Token: 0x06002308 RID: 8968 RVA: 0x0004F4F0 File Offset: 0x0004D6F0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002309 RID: 8969 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600230A RID: 8970 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600230B RID: 8971 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600230C RID: 8972 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600230D RID: 8973 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600230E RID: 8974 RVA: 0x0004F508 File Offset: 0x0004D708
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Bleed>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Bleed> e = new FieldUpdateEventArgs<TValue, StatusCode.Bleed>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002EB RID: 747
		public sealed class Jinx : IState
		{
			// Token: 0x170008DF RID: 2271
			// (get) Token: 0x0600230F RID: 8975 RVA: 0x0004F531 File Offset: 0x0004D731
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002310 RID: 8976 RVA: 0x0004F539 File Offset: 0x0004D739
			internal Jinx(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002311 RID: 8977 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002312 RID: 8978 RVA: 0x0004F551 File Offset: 0x0004D751
			internal static StatusCode.Jinx Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Jinx jinx = new StatusCode.Jinx(path);
				jinx.Replace(reader, false);
				return jinx;
			}

			// Token: 0x06002313 RID: 8979 RVA: 0x0004F564 File Offset: 0x0004D764
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002314 RID: 8980 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002315 RID: 8981 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002316 RID: 8982 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002317 RID: 8983 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002318 RID: 8984 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002319 RID: 8985 RVA: 0x0004F57C File Offset: 0x0004D77C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Jinx>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Jinx> e = new FieldUpdateEventArgs<TValue, StatusCode.Jinx>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002EC RID: 748
		public sealed class Kingfisher : IState
		{
			// Token: 0x170008E0 RID: 2272
			// (get) Token: 0x0600231A RID: 8986 RVA: 0x0004F5A5 File Offset: 0x0004D7A5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600231B RID: 8987 RVA: 0x0004F5AD File Offset: 0x0004D7AD
			internal Kingfisher(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600231C RID: 8988 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600231D RID: 8989 RVA: 0x0004F5C5 File Offset: 0x0004D7C5
			internal static StatusCode.Kingfisher Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Kingfisher kingfisher = new StatusCode.Kingfisher(path);
				kingfisher.Replace(reader, false);
				return kingfisher;
			}

			// Token: 0x0600231E RID: 8990 RVA: 0x0004F5D8 File Offset: 0x0004D7D8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600231F RID: 8991 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002320 RID: 8992 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002321 RID: 8993 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002322 RID: 8994 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002323 RID: 8995 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002324 RID: 8996 RVA: 0x0004F5F0 File Offset: 0x0004D7F0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Kingfisher>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Kingfisher> e = new FieldUpdateEventArgs<TValue, StatusCode.Kingfisher>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002ED RID: 749
		public sealed class SnailShell : IState
		{
			// Token: 0x170008E1 RID: 2273
			// (get) Token: 0x06002325 RID: 8997 RVA: 0x0004F619 File Offset: 0x0004D819
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002326 RID: 8998 RVA: 0x0004F621 File Offset: 0x0004D821
			internal SnailShell(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002327 RID: 8999 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002328 RID: 9000 RVA: 0x0004F639 File Offset: 0x0004D839
			internal static StatusCode.SnailShell Deserialize(IReader reader, Path path = null)
			{
				StatusCode.SnailShell snailShell = new StatusCode.SnailShell(path);
				snailShell.Replace(reader, false);
				return snailShell;
			}

			// Token: 0x06002329 RID: 9001 RVA: 0x0004F64C File Offset: 0x0004D84C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600232A RID: 9002 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600232B RID: 9003 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600232C RID: 9004 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600232D RID: 9005 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600232E RID: 9006 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600232F RID: 9007 RVA: 0x0004F664 File Offset: 0x0004D864
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.SnailShell>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.SnailShell> e = new FieldUpdateEventArgs<TValue, StatusCode.SnailShell>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002EE RID: 750
		public sealed class FishSnack : IState
		{
			// Token: 0x170008E2 RID: 2274
			// (get) Token: 0x06002330 RID: 9008 RVA: 0x0004F68D File Offset: 0x0004D88D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002331 RID: 9009 RVA: 0x0004F695 File Offset: 0x0004D895
			internal FishSnack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002332 RID: 9010 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002333 RID: 9011 RVA: 0x0004F6AD File Offset: 0x0004D8AD
			internal static StatusCode.FishSnack Deserialize(IReader reader, Path path = null)
			{
				StatusCode.FishSnack fishSnack = new StatusCode.FishSnack(path);
				fishSnack.Replace(reader, false);
				return fishSnack;
			}

			// Token: 0x06002334 RID: 9012 RVA: 0x0004F6C0 File Offset: 0x0004D8C0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002335 RID: 9013 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002336 RID: 9014 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002337 RID: 9015 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002338 RID: 9016 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002339 RID: 9017 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600233A RID: 9018 RVA: 0x0004F6D8 File Offset: 0x0004D8D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.FishSnack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.FishSnack> e = new FieldUpdateEventArgs<TValue, StatusCode.FishSnack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002EF RID: 751
		public sealed class SecretFear : IState
		{
			// Token: 0x170008E3 RID: 2275
			// (get) Token: 0x0600233B RID: 9019 RVA: 0x0004F701 File Offset: 0x0004D901
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600233C RID: 9020 RVA: 0x0004F709 File Offset: 0x0004D909
			internal SecretFear(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600233D RID: 9021 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600233E RID: 9022 RVA: 0x0004F721 File Offset: 0x0004D921
			internal static StatusCode.SecretFear Deserialize(IReader reader, Path path = null)
			{
				StatusCode.SecretFear secretFear = new StatusCode.SecretFear(path);
				secretFear.Replace(reader, false);
				return secretFear;
			}

			// Token: 0x0600233F RID: 9023 RVA: 0x0004F734 File Offset: 0x0004D934
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002340 RID: 9024 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002341 RID: 9025 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002342 RID: 9026 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002343 RID: 9027 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002344 RID: 9028 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002345 RID: 9029 RVA: 0x0004F74C File Offset: 0x0004D94C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.SecretFear>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.SecretFear> e = new FieldUpdateEventArgs<TValue, StatusCode.SecretFear>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F0 RID: 752
		public sealed class Sakura : IState
		{
			// Token: 0x170008E4 RID: 2276
			// (get) Token: 0x06002346 RID: 9030 RVA: 0x0004F775 File Offset: 0x0004D975
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002347 RID: 9031 RVA: 0x0004F77D File Offset: 0x0004D97D
			internal Sakura(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002348 RID: 9032 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002349 RID: 9033 RVA: 0x0004F795 File Offset: 0x0004D995
			internal static StatusCode.Sakura Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Sakura sakura = new StatusCode.Sakura(path);
				sakura.Replace(reader, false);
				return sakura;
			}

			// Token: 0x0600234A RID: 9034 RVA: 0x0004F7A8 File Offset: 0x0004D9A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600234B RID: 9035 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600234C RID: 9036 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600234D RID: 9037 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600234E RID: 9038 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600234F RID: 9039 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002350 RID: 9040 RVA: 0x0004F7C0 File Offset: 0x0004D9C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Sakura>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Sakura> e = new FieldUpdateEventArgs<TValue, StatusCode.Sakura>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F1 RID: 753
		public sealed class Hermit : IState
		{
			// Token: 0x170008E5 RID: 2277
			// (get) Token: 0x06002351 RID: 9041 RVA: 0x0004F7E9 File Offset: 0x0004D9E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002352 RID: 9042 RVA: 0x0004F7F1 File Offset: 0x0004D9F1
			internal Hermit(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002353 RID: 9043 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002354 RID: 9044 RVA: 0x0004F809 File Offset: 0x0004DA09
			internal static StatusCode.Hermit Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Hermit hermit = new StatusCode.Hermit(path);
				hermit.Replace(reader, false);
				return hermit;
			}

			// Token: 0x06002355 RID: 9045 RVA: 0x0004F81C File Offset: 0x0004DA1C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002356 RID: 9046 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002357 RID: 9047 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002358 RID: 9048 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002359 RID: 9049 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600235A RID: 9050 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600235B RID: 9051 RVA: 0x0004F834 File Offset: 0x0004DA34
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Hermit>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Hermit> e = new FieldUpdateEventArgs<TValue, StatusCode.Hermit>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F2 RID: 754
		public sealed class Fragile : IState
		{
			// Token: 0x170008E6 RID: 2278
			// (get) Token: 0x0600235C RID: 9052 RVA: 0x0004F85D File Offset: 0x0004DA5D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600235D RID: 9053 RVA: 0x0004F865 File Offset: 0x0004DA65
			internal Fragile(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600235E RID: 9054 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600235F RID: 9055 RVA: 0x0004F87D File Offset: 0x0004DA7D
			internal static StatusCode.Fragile Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Fragile fragile = new StatusCode.Fragile(path);
				fragile.Replace(reader, false);
				return fragile;
			}

			// Token: 0x06002360 RID: 9056 RVA: 0x0004F890 File Offset: 0x0004DA90
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002361 RID: 9057 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002362 RID: 9058 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002363 RID: 9059 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002364 RID: 9060 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002365 RID: 9061 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002366 RID: 9062 RVA: 0x0004F8A8 File Offset: 0x0004DAA8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Fragile>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Fragile> e = new FieldUpdateEventArgs<TValue, StatusCode.Fragile>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F3 RID: 755
		public sealed class Thorn : IState
		{
			// Token: 0x170008E7 RID: 2279
			// (get) Token: 0x06002367 RID: 9063 RVA: 0x0004F8D1 File Offset: 0x0004DAD1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002368 RID: 9064 RVA: 0x0004F8D9 File Offset: 0x0004DAD9
			internal Thorn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002369 RID: 9065 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600236A RID: 9066 RVA: 0x0004F8F1 File Offset: 0x0004DAF1
			internal static StatusCode.Thorn Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Thorn thorn = new StatusCode.Thorn(path);
				thorn.Replace(reader, false);
				return thorn;
			}

			// Token: 0x0600236B RID: 9067 RVA: 0x0004F904 File Offset: 0x0004DB04
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600236C RID: 9068 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600236D RID: 9069 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600236E RID: 9070 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600236F RID: 9071 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002370 RID: 9072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002371 RID: 9073 RVA: 0x0004F91C File Offset: 0x0004DB1C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Thorn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Thorn> e = new FieldUpdateEventArgs<TValue, StatusCode.Thorn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F4 RID: 756
		public sealed class Bumpy : IState
		{
			// Token: 0x170008E8 RID: 2280
			// (get) Token: 0x06002372 RID: 9074 RVA: 0x0004F945 File Offset: 0x0004DB45
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002373 RID: 9075 RVA: 0x0004F94D File Offset: 0x0004DB4D
			internal Bumpy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002374 RID: 9076 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002375 RID: 9077 RVA: 0x0004F965 File Offset: 0x0004DB65
			internal static StatusCode.Bumpy Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Bumpy bumpy = new StatusCode.Bumpy(path);
				bumpy.Replace(reader, false);
				return bumpy;
			}

			// Token: 0x06002376 RID: 9078 RVA: 0x0004F978 File Offset: 0x0004DB78
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002377 RID: 9079 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002378 RID: 9080 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002379 RID: 9081 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600237A RID: 9082 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600237B RID: 9083 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600237C RID: 9084 RVA: 0x0004F990 File Offset: 0x0004DB90
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Bumpy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Bumpy> e = new FieldUpdateEventArgs<TValue, StatusCode.Bumpy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F5 RID: 757
		public sealed class SnakeJar : IState
		{
			// Token: 0x170008E9 RID: 2281
			// (get) Token: 0x0600237D RID: 9085 RVA: 0x0004F9B9 File Offset: 0x0004DBB9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600237E RID: 9086 RVA: 0x0004F9C1 File Offset: 0x0004DBC1
			internal SnakeJar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600237F RID: 9087 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002380 RID: 9088 RVA: 0x0004F9D9 File Offset: 0x0004DBD9
			internal static StatusCode.SnakeJar Deserialize(IReader reader, Path path = null)
			{
				StatusCode.SnakeJar snakeJar = new StatusCode.SnakeJar(path);
				snakeJar.Replace(reader, false);
				return snakeJar;
			}

			// Token: 0x06002381 RID: 9089 RVA: 0x0004F9EC File Offset: 0x0004DBEC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002382 RID: 9090 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002383 RID: 9091 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002384 RID: 9092 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002385 RID: 9093 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002386 RID: 9094 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002387 RID: 9095 RVA: 0x0004FA04 File Offset: 0x0004DC04
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.SnakeJar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.SnakeJar> e = new FieldUpdateEventArgs<TValue, StatusCode.SnakeJar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F6 RID: 758
		public sealed class DamageBoost : IState
		{
			// Token: 0x170008EA RID: 2282
			// (get) Token: 0x06002388 RID: 9096 RVA: 0x0004FA2D File Offset: 0x0004DC2D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002389 RID: 9097 RVA: 0x0004FA35 File Offset: 0x0004DC35
			internal DamageBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600238A RID: 9098 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600238B RID: 9099 RVA: 0x0004FA4D File Offset: 0x0004DC4D
			internal static StatusCode.DamageBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageBoost damageBoost = new StatusCode.DamageBoost(path);
				damageBoost.Replace(reader, false);
				return damageBoost;
			}

			// Token: 0x0600238C RID: 9100 RVA: 0x0004FA60 File Offset: 0x0004DC60
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600238D RID: 9101 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600238E RID: 9102 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600238F RID: 9103 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002390 RID: 9104 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002391 RID: 9105 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002392 RID: 9106 RVA: 0x0004FA78 File Offset: 0x0004DC78
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F7 RID: 759
		public sealed class Showering : IState
		{
			// Token: 0x170008EB RID: 2283
			// (get) Token: 0x06002393 RID: 9107 RVA: 0x0004FAA1 File Offset: 0x0004DCA1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002394 RID: 9108 RVA: 0x0004FAA9 File Offset: 0x0004DCA9
			internal Showering(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002395 RID: 9109 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002396 RID: 9110 RVA: 0x0004FAC1 File Offset: 0x0004DCC1
			internal static StatusCode.Showering Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Showering showering = new StatusCode.Showering(path);
				showering.Replace(reader, false);
				return showering;
			}

			// Token: 0x06002397 RID: 9111 RVA: 0x0004FAD4 File Offset: 0x0004DCD4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002398 RID: 9112 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002399 RID: 9113 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600239A RID: 9114 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600239B RID: 9115 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600239C RID: 9116 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600239D RID: 9117 RVA: 0x0004FAEC File Offset: 0x0004DCEC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Showering>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Showering> e = new FieldUpdateEventArgs<TValue, StatusCode.Showering>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F8 RID: 760
		public sealed class Regeneration : IState
		{
			// Token: 0x170008EC RID: 2284
			// (get) Token: 0x0600239E RID: 9118 RVA: 0x0004FB15 File Offset: 0x0004DD15
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600239F RID: 9119 RVA: 0x0004FB1D File Offset: 0x0004DD1D
			internal Regeneration(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060023A0 RID: 9120 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060023A1 RID: 9121 RVA: 0x0004FB35 File Offset: 0x0004DD35
			internal static StatusCode.Regeneration Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Regeneration regeneration = new StatusCode.Regeneration(path);
				regeneration.Replace(reader, false);
				return regeneration;
			}

			// Token: 0x060023A2 RID: 9122 RVA: 0x0004FB48 File Offset: 0x0004DD48
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060023A3 RID: 9123 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060023A4 RID: 9124 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060023A5 RID: 9125 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023A6 RID: 9126 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023A7 RID: 9127 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023A8 RID: 9128 RVA: 0x0004FB60 File Offset: 0x0004DD60
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Regeneration>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Regeneration> e = new FieldUpdateEventArgs<TValue, StatusCode.Regeneration>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002F9 RID: 761
		public sealed class Bloodlust : IState
		{
			// Token: 0x170008ED RID: 2285
			// (get) Token: 0x060023A9 RID: 9129 RVA: 0x0004FB89 File Offset: 0x0004DD89
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060023AA RID: 9130 RVA: 0x0004FB91 File Offset: 0x0004DD91
			internal Bloodlust(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060023AB RID: 9131 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060023AC RID: 9132 RVA: 0x0004FBA9 File Offset: 0x0004DDA9
			internal static StatusCode.Bloodlust Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Bloodlust bloodlust = new StatusCode.Bloodlust(path);
				bloodlust.Replace(reader, false);
				return bloodlust;
			}

			// Token: 0x060023AD RID: 9133 RVA: 0x0004FBBC File Offset: 0x0004DDBC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060023AE RID: 9134 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060023AF RID: 9135 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060023B0 RID: 9136 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023B1 RID: 9137 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023B2 RID: 9138 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023B3 RID: 9139 RVA: 0x0004FBD4 File Offset: 0x0004DDD4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Bloodlust>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Bloodlust> e = new FieldUpdateEventArgs<TValue, StatusCode.Bloodlust>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002FA RID: 762
		public sealed class Stalwart : IState
		{
			// Token: 0x170008EE RID: 2286
			// (get) Token: 0x060023B4 RID: 9140 RVA: 0x0004FBFD File Offset: 0x0004DDFD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060023B5 RID: 9141 RVA: 0x0004FC05 File Offset: 0x0004DE05
			internal Stalwart(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060023B6 RID: 9142 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060023B7 RID: 9143 RVA: 0x0004FC1D File Offset: 0x0004DE1D
			internal static StatusCode.Stalwart Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Stalwart stalwart = new StatusCode.Stalwart(path);
				stalwart.Replace(reader, false);
				return stalwart;
			}

			// Token: 0x060023B8 RID: 9144 RVA: 0x0004FC30 File Offset: 0x0004DE30
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060023B9 RID: 9145 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060023BA RID: 9146 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060023BB RID: 9147 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023BC RID: 9148 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023BD RID: 9149 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023BE RID: 9150 RVA: 0x0004FC48 File Offset: 0x0004DE48
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Stalwart>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Stalwart> e = new FieldUpdateEventArgs<TValue, StatusCode.Stalwart>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002FB RID: 763
		public sealed class CardDrawer : IState
		{
			// Token: 0x170008EF RID: 2287
			// (get) Token: 0x060023BF RID: 9151 RVA: 0x0004FC71 File Offset: 0x0004DE71
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060023C0 RID: 9152 RVA: 0x0004FC79 File Offset: 0x0004DE79
			internal CardDrawer(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060023C1 RID: 9153 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060023C2 RID: 9154 RVA: 0x0004FC91 File Offset: 0x0004DE91
			internal static StatusCode.CardDrawer Deserialize(IReader reader, Path path = null)
			{
				StatusCode.CardDrawer cardDrawer = new StatusCode.CardDrawer(path);
				cardDrawer.Replace(reader, false);
				return cardDrawer;
			}

			// Token: 0x060023C3 RID: 9155 RVA: 0x0004FCA4 File Offset: 0x0004DEA4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060023C4 RID: 9156 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060023C5 RID: 9157 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060023C6 RID: 9158 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023C7 RID: 9159 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023C8 RID: 9160 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023C9 RID: 9161 RVA: 0x0004FCBC File Offset: 0x0004DEBC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.CardDrawer>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.CardDrawer> e = new FieldUpdateEventArgs<TValue, StatusCode.CardDrawer>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002FC RID: 764
		public sealed class Barricade : IState
		{
			// Token: 0x170008F0 RID: 2288
			// (get) Token: 0x060023CA RID: 9162 RVA: 0x0004FCE5 File Offset: 0x0004DEE5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060023CB RID: 9163 RVA: 0x0004FCED File Offset: 0x0004DEED
			internal Barricade(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060023CC RID: 9164 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060023CD RID: 9165 RVA: 0x0004FD05 File Offset: 0x0004DF05
			internal static StatusCode.Barricade Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Barricade barricade = new StatusCode.Barricade(path);
				barricade.Replace(reader, false);
				return barricade;
			}

			// Token: 0x060023CE RID: 9166 RVA: 0x0004FD18 File Offset: 0x0004DF18
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060023CF RID: 9167 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060023D0 RID: 9168 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060023D1 RID: 9169 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023D2 RID: 9170 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023D3 RID: 9171 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023D4 RID: 9172 RVA: 0x0004FD30 File Offset: 0x0004DF30
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Barricade>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Barricade> e = new FieldUpdateEventArgs<TValue, StatusCode.Barricade>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002FD RID: 765
		public sealed class FuryStrikes : IState
		{
			// Token: 0x170008F1 RID: 2289
			// (get) Token: 0x060023D5 RID: 9173 RVA: 0x0004FD59 File Offset: 0x0004DF59
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060023D6 RID: 9174 RVA: 0x0004FD61 File Offset: 0x0004DF61
			internal FuryStrikes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060023D7 RID: 9175 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060023D8 RID: 9176 RVA: 0x0004FD79 File Offset: 0x0004DF79
			internal static StatusCode.FuryStrikes Deserialize(IReader reader, Path path = null)
			{
				StatusCode.FuryStrikes furyStrikes = new StatusCode.FuryStrikes(path);
				furyStrikes.Replace(reader, false);
				return furyStrikes;
			}

			// Token: 0x060023D9 RID: 9177 RVA: 0x0004FD8C File Offset: 0x0004DF8C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060023DA RID: 9178 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060023DB RID: 9179 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060023DC RID: 9180 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023DD RID: 9181 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023DE RID: 9182 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023DF RID: 9183 RVA: 0x0004FDA4 File Offset: 0x0004DFA4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.FuryStrikes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.FuryStrikes> e = new FieldUpdateEventArgs<TValue, StatusCode.FuryStrikes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002FE RID: 766
		public sealed class StackingUp : IState
		{
			// Token: 0x170008F2 RID: 2290
			// (get) Token: 0x060023E0 RID: 9184 RVA: 0x0004FDCD File Offset: 0x0004DFCD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060023E1 RID: 9185 RVA: 0x0004FDD5 File Offset: 0x0004DFD5
			internal StackingUp(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060023E2 RID: 9186 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060023E3 RID: 9187 RVA: 0x0004FDED File Offset: 0x0004DFED
			internal static StatusCode.StackingUp Deserialize(IReader reader, Path path = null)
			{
				StatusCode.StackingUp stackingUp = new StatusCode.StackingUp(path);
				stackingUp.Replace(reader, false);
				return stackingUp;
			}

			// Token: 0x060023E4 RID: 9188 RVA: 0x0004FE00 File Offset: 0x0004E000
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060023E5 RID: 9189 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060023E6 RID: 9190 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060023E7 RID: 9191 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023E8 RID: 9192 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023E9 RID: 9193 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023EA RID: 9194 RVA: 0x0004FE18 File Offset: 0x0004E018
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.StackingUp>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.StackingUp> e = new FieldUpdateEventArgs<TValue, StatusCode.StackingUp>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002FF RID: 767
		public sealed class AutoShield : IState
		{
			// Token: 0x170008F3 RID: 2291
			// (get) Token: 0x060023EB RID: 9195 RVA: 0x0004FE41 File Offset: 0x0004E041
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060023EC RID: 9196 RVA: 0x0004FE49 File Offset: 0x0004E049
			internal AutoShield(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060023ED RID: 9197 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060023EE RID: 9198 RVA: 0x0004FE61 File Offset: 0x0004E061
			internal static StatusCode.AutoShield Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AutoShield autoShield = new StatusCode.AutoShield(path);
				autoShield.Replace(reader, false);
				return autoShield;
			}

			// Token: 0x060023EF RID: 9199 RVA: 0x0004FE74 File Offset: 0x0004E074
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060023F0 RID: 9200 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060023F1 RID: 9201 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060023F2 RID: 9202 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023F3 RID: 9203 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023F4 RID: 9204 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023F5 RID: 9205 RVA: 0x0004FE8C File Offset: 0x0004E08C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AutoShield>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AutoShield> e = new FieldUpdateEventArgs<TValue, StatusCode.AutoShield>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000300 RID: 768
		public sealed class OneTwoThree : IState
		{
			// Token: 0x170008F4 RID: 2292
			// (get) Token: 0x060023F6 RID: 9206 RVA: 0x0004FEB5 File Offset: 0x0004E0B5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060023F7 RID: 9207 RVA: 0x0004FEBD File Offset: 0x0004E0BD
			internal OneTwoThree(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060023F8 RID: 9208 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060023F9 RID: 9209 RVA: 0x0004FED5 File Offset: 0x0004E0D5
			internal static StatusCode.OneTwoThree Deserialize(IReader reader, Path path = null)
			{
				StatusCode.OneTwoThree oneTwoThree = new StatusCode.OneTwoThree(path);
				oneTwoThree.Replace(reader, false);
				return oneTwoThree;
			}

			// Token: 0x060023FA RID: 9210 RVA: 0x0004FEE8 File Offset: 0x0004E0E8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060023FB RID: 9211 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060023FC RID: 9212 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060023FD RID: 9213 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023FE RID: 9214 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060023FF RID: 9215 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002400 RID: 9216 RVA: 0x0004FF00 File Offset: 0x0004E100
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.OneTwoThree>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.OneTwoThree> e = new FieldUpdateEventArgs<TValue, StatusCode.OneTwoThree>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000301 RID: 769
		public sealed class Burn : IState
		{
			// Token: 0x170008F5 RID: 2293
			// (get) Token: 0x06002401 RID: 9217 RVA: 0x0004FF29 File Offset: 0x0004E129
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002402 RID: 9218 RVA: 0x0004FF31 File Offset: 0x0004E131
			internal Burn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002403 RID: 9219 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002404 RID: 9220 RVA: 0x0004FF49 File Offset: 0x0004E149
			internal static StatusCode.Burn Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Burn burn = new StatusCode.Burn(path);
				burn.Replace(reader, false);
				return burn;
			}

			// Token: 0x06002405 RID: 9221 RVA: 0x0004FF5C File Offset: 0x0004E15C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002406 RID: 9222 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002407 RID: 9223 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002408 RID: 9224 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002409 RID: 9225 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600240A RID: 9226 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600240B RID: 9227 RVA: 0x0004FF74 File Offset: 0x0004E174
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Burn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Burn> e = new FieldUpdateEventArgs<TValue, StatusCode.Burn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000302 RID: 770
		public sealed class DamageAscent : IState
		{
			// Token: 0x170008F6 RID: 2294
			// (get) Token: 0x0600240C RID: 9228 RVA: 0x0004FF9D File Offset: 0x0004E19D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600240D RID: 9229 RVA: 0x0004FFA5 File Offset: 0x0004E1A5
			internal DamageAscent(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600240E RID: 9230 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600240F RID: 9231 RVA: 0x0004FFBD File Offset: 0x0004E1BD
			internal static StatusCode.DamageAscent Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageAscent damageAscent = new StatusCode.DamageAscent(path);
				damageAscent.Replace(reader, false);
				return damageAscent;
			}

			// Token: 0x06002410 RID: 9232 RVA: 0x0004FFD0 File Offset: 0x0004E1D0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002411 RID: 9233 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002412 RID: 9234 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002413 RID: 9235 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002414 RID: 9236 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002415 RID: 9237 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002416 RID: 9238 RVA: 0x0004FFE8 File Offset: 0x0004E1E8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageAscent>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageAscent> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageAscent>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000303 RID: 771
		public sealed class DrawPromotion : IState
		{
			// Token: 0x170008F7 RID: 2295
			// (get) Token: 0x06002417 RID: 9239 RVA: 0x00050011 File Offset: 0x0004E211
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002418 RID: 9240 RVA: 0x00050019 File Offset: 0x0004E219
			internal DrawPromotion(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002419 RID: 9241 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600241A RID: 9242 RVA: 0x00050031 File Offset: 0x0004E231
			internal static StatusCode.DrawPromotion Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DrawPromotion drawPromotion = new StatusCode.DrawPromotion(path);
				drawPromotion.Replace(reader, false);
				return drawPromotion;
			}

			// Token: 0x0600241B RID: 9243 RVA: 0x00050044 File Offset: 0x0004E244
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600241C RID: 9244 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600241D RID: 9245 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600241E RID: 9246 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600241F RID: 9247 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002420 RID: 9248 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002421 RID: 9249 RVA: 0x0005005C File Offset: 0x0004E25C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DrawPromotion>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DrawPromotion> e = new FieldUpdateEventArgs<TValue, StatusCode.DrawPromotion>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000304 RID: 772
		public sealed class HealingBoost : IState
		{
			// Token: 0x170008F8 RID: 2296
			// (get) Token: 0x06002422 RID: 9250 RVA: 0x00050085 File Offset: 0x0004E285
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002423 RID: 9251 RVA: 0x0005008D File Offset: 0x0004E28D
			internal HealingBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002424 RID: 9252 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002425 RID: 9253 RVA: 0x000500A5 File Offset: 0x0004E2A5
			internal static StatusCode.HealingBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HealingBoost healingBoost = new StatusCode.HealingBoost(path);
				healingBoost.Replace(reader, false);
				return healingBoost;
			}

			// Token: 0x06002426 RID: 9254 RVA: 0x000500B8 File Offset: 0x0004E2B8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002427 RID: 9255 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002428 RID: 9256 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002429 RID: 9257 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600242A RID: 9258 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600242B RID: 9259 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600242C RID: 9260 RVA: 0x000500D0 File Offset: 0x0004E2D0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HealingBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HealingBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.HealingBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000305 RID: 773
		public sealed class HealingUp : IState
		{
			// Token: 0x170008F9 RID: 2297
			// (get) Token: 0x0600242D RID: 9261 RVA: 0x000500F9 File Offset: 0x0004E2F9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600242E RID: 9262 RVA: 0x00050101 File Offset: 0x0004E301
			internal HealingUp(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600242F RID: 9263 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002430 RID: 9264 RVA: 0x00050119 File Offset: 0x0004E319
			internal static StatusCode.HealingUp Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HealingUp healingUp = new StatusCode.HealingUp(path);
				healingUp.Replace(reader, false);
				return healingUp;
			}

			// Token: 0x06002431 RID: 9265 RVA: 0x0005012C File Offset: 0x0004E32C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002432 RID: 9266 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002433 RID: 9267 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002434 RID: 9268 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002435 RID: 9269 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002436 RID: 9270 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002437 RID: 9271 RVA: 0x00050144 File Offset: 0x0004E344
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HealingUp>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HealingUp> e = new FieldUpdateEventArgs<TValue, StatusCode.HealingUp>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000306 RID: 774
		public sealed class DamageUp : IState
		{
			// Token: 0x170008FA RID: 2298
			// (get) Token: 0x06002438 RID: 9272 RVA: 0x0005016D File Offset: 0x0004E36D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002439 RID: 9273 RVA: 0x00050175 File Offset: 0x0004E375
			internal DamageUp(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600243A RID: 9274 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600243B RID: 9275 RVA: 0x0005018D File Offset: 0x0004E38D
			internal static StatusCode.DamageUp Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageUp damageUp = new StatusCode.DamageUp(path);
				damageUp.Replace(reader, false);
				return damageUp;
			}

			// Token: 0x0600243C RID: 9276 RVA: 0x000501A0 File Offset: 0x0004E3A0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600243D RID: 9277 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600243E RID: 9278 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600243F RID: 9279 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002440 RID: 9280 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002441 RID: 9281 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002442 RID: 9282 RVA: 0x000501B8 File Offset: 0x0004E3B8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageUp>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageUp> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageUp>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000307 RID: 775
		public sealed class Vulnerable : IState
		{
			// Token: 0x170008FB RID: 2299
			// (get) Token: 0x06002443 RID: 9283 RVA: 0x000501E1 File Offset: 0x0004E3E1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002444 RID: 9284 RVA: 0x000501E9 File Offset: 0x0004E3E9
			internal Vulnerable(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002445 RID: 9285 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002446 RID: 9286 RVA: 0x00050201 File Offset: 0x0004E401
			internal static StatusCode.Vulnerable Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Vulnerable vulnerable = new StatusCode.Vulnerable(path);
				vulnerable.Replace(reader, false);
				return vulnerable;
			}

			// Token: 0x06002447 RID: 9287 RVA: 0x00050214 File Offset: 0x0004E414
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002448 RID: 9288 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002449 RID: 9289 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600244A RID: 9290 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600244B RID: 9291 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600244C RID: 9292 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600244D RID: 9293 RVA: 0x0005022C File Offset: 0x0004E42C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Vulnerable>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Vulnerable> e = new FieldUpdateEventArgs<TValue, StatusCode.Vulnerable>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000308 RID: 776
		public sealed class HealingAscent : IState
		{
			// Token: 0x170008FC RID: 2300
			// (get) Token: 0x0600244E RID: 9294 RVA: 0x00050255 File Offset: 0x0004E455
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600244F RID: 9295 RVA: 0x0005025D File Offset: 0x0004E45D
			internal HealingAscent(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002450 RID: 9296 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002451 RID: 9297 RVA: 0x00050275 File Offset: 0x0004E475
			internal static StatusCode.HealingAscent Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HealingAscent healingAscent = new StatusCode.HealingAscent(path);
				healingAscent.Replace(reader, false);
				return healingAscent;
			}

			// Token: 0x06002452 RID: 9298 RVA: 0x00050288 File Offset: 0x0004E488
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002453 RID: 9299 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002454 RID: 9300 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002455 RID: 9301 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002456 RID: 9302 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002457 RID: 9303 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002458 RID: 9304 RVA: 0x000502A0 File Offset: 0x0004E4A0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HealingAscent>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HealingAscent> e = new FieldUpdateEventArgs<TValue, StatusCode.HealingAscent>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000309 RID: 777
		public sealed class HealBlock : IState
		{
			// Token: 0x170008FD RID: 2301
			// (get) Token: 0x06002459 RID: 9305 RVA: 0x000502C9 File Offset: 0x0004E4C9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600245A RID: 9306 RVA: 0x000502D1 File Offset: 0x0004E4D1
			internal HealBlock(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600245B RID: 9307 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600245C RID: 9308 RVA: 0x000502E9 File Offset: 0x0004E4E9
			internal static StatusCode.HealBlock Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HealBlock healBlock = new StatusCode.HealBlock(path);
				healBlock.Replace(reader, false);
				return healBlock;
			}

			// Token: 0x0600245D RID: 9309 RVA: 0x000502FC File Offset: 0x0004E4FC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600245E RID: 9310 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600245F RID: 9311 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002460 RID: 9312 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002461 RID: 9313 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002462 RID: 9314 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002463 RID: 9315 RVA: 0x00050314 File Offset: 0x0004E514
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HealBlock>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HealBlock> e = new FieldUpdateEventArgs<TValue, StatusCode.HealBlock>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200030A RID: 778
		public sealed class HealingReduction : IState
		{
			// Token: 0x170008FE RID: 2302
			// (get) Token: 0x06002464 RID: 9316 RVA: 0x0005033D File Offset: 0x0004E53D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002465 RID: 9317 RVA: 0x00050345 File Offset: 0x0004E545
			internal HealingReduction(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002466 RID: 9318 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002467 RID: 9319 RVA: 0x0005035D File Offset: 0x0004E55D
			internal static StatusCode.HealingReduction Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HealingReduction healingReduction = new StatusCode.HealingReduction(path);
				healingReduction.Replace(reader, false);
				return healingReduction;
			}

			// Token: 0x06002468 RID: 9320 RVA: 0x00050370 File Offset: 0x0004E570
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002469 RID: 9321 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600246A RID: 9322 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600246B RID: 9323 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600246C RID: 9324 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600246D RID: 9325 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600246E RID: 9326 RVA: 0x00050388 File Offset: 0x0004E588
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HealingReduction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HealingReduction> e = new FieldUpdateEventArgs<TValue, StatusCode.HealingReduction>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200030B RID: 779
		public sealed class HealingDown : IState
		{
			// Token: 0x170008FF RID: 2303
			// (get) Token: 0x0600246F RID: 9327 RVA: 0x000503B1 File Offset: 0x0004E5B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002470 RID: 9328 RVA: 0x000503B9 File Offset: 0x0004E5B9
			internal HealingDown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002471 RID: 9329 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002472 RID: 9330 RVA: 0x000503D1 File Offset: 0x0004E5D1
			internal static StatusCode.HealingDown Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HealingDown healingDown = new StatusCode.HealingDown(path);
				healingDown.Replace(reader, false);
				return healingDown;
			}

			// Token: 0x06002473 RID: 9331 RVA: 0x000503E4 File Offset: 0x0004E5E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002474 RID: 9332 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002475 RID: 9333 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002476 RID: 9334 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002477 RID: 9335 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002478 RID: 9336 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002479 RID: 9337 RVA: 0x000503FC File Offset: 0x0004E5FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HealingDown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HealingDown> e = new FieldUpdateEventArgs<TValue, StatusCode.HealingDown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200030C RID: 780
		public sealed class HealingDescent : IState
		{
			// Token: 0x17000900 RID: 2304
			// (get) Token: 0x0600247A RID: 9338 RVA: 0x00050425 File Offset: 0x0004E625
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600247B RID: 9339 RVA: 0x0005042D File Offset: 0x0004E62D
			internal HealingDescent(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600247C RID: 9340 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600247D RID: 9341 RVA: 0x00050445 File Offset: 0x0004E645
			internal static StatusCode.HealingDescent Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HealingDescent healingDescent = new StatusCode.HealingDescent(path);
				healingDescent.Replace(reader, false);
				return healingDescent;
			}

			// Token: 0x0600247E RID: 9342 RVA: 0x00050458 File Offset: 0x0004E658
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600247F RID: 9343 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002480 RID: 9344 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002481 RID: 9345 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002482 RID: 9346 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002483 RID: 9347 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002484 RID: 9348 RVA: 0x00050470 File Offset: 0x0004E670
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HealingDescent>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HealingDescent> e = new FieldUpdateEventArgs<TValue, StatusCode.HealingDescent>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200030D RID: 781
		public sealed class DamageReduction : IState
		{
			// Token: 0x17000901 RID: 2305
			// (get) Token: 0x06002485 RID: 9349 RVA: 0x00050499 File Offset: 0x0004E699
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002486 RID: 9350 RVA: 0x000504A1 File Offset: 0x0004E6A1
			internal DamageReduction(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002487 RID: 9351 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002488 RID: 9352 RVA: 0x000504B9 File Offset: 0x0004E6B9
			internal static StatusCode.DamageReduction Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageReduction damageReduction = new StatusCode.DamageReduction(path);
				damageReduction.Replace(reader, false);
				return damageReduction;
			}

			// Token: 0x06002489 RID: 9353 RVA: 0x000504CC File Offset: 0x0004E6CC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600248A RID: 9354 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600248B RID: 9355 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600248C RID: 9356 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600248D RID: 9357 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600248E RID: 9358 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600248F RID: 9359 RVA: 0x000504E4 File Offset: 0x0004E6E4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageReduction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageReduction> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageReduction>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200030E RID: 782
		public sealed class DamageDown : IState
		{
			// Token: 0x17000902 RID: 2306
			// (get) Token: 0x06002490 RID: 9360 RVA: 0x0005050D File Offset: 0x0004E70D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002491 RID: 9361 RVA: 0x00050515 File Offset: 0x0004E715
			internal DamageDown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002492 RID: 9362 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002493 RID: 9363 RVA: 0x0005052D File Offset: 0x0004E72D
			internal static StatusCode.DamageDown Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageDown damageDown = new StatusCode.DamageDown(path);
				damageDown.Replace(reader, false);
				return damageDown;
			}

			// Token: 0x06002494 RID: 9364 RVA: 0x00050540 File Offset: 0x0004E740
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002495 RID: 9365 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002496 RID: 9366 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002497 RID: 9367 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002498 RID: 9368 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002499 RID: 9369 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600249A RID: 9370 RVA: 0x00050558 File Offset: 0x0004E758
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageDown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageDown> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageDown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200030F RID: 783
		public sealed class DamageDescent : IState
		{
			// Token: 0x17000903 RID: 2307
			// (get) Token: 0x0600249B RID: 9371 RVA: 0x00050581 File Offset: 0x0004E781
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600249C RID: 9372 RVA: 0x00050589 File Offset: 0x0004E789
			internal DamageDescent(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600249D RID: 9373 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600249E RID: 9374 RVA: 0x000505A1 File Offset: 0x0004E7A1
			internal static StatusCode.DamageDescent Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageDescent damageDescent = new StatusCode.DamageDescent(path);
				damageDescent.Replace(reader, false);
				return damageDescent;
			}

			// Token: 0x0600249F RID: 9375 RVA: 0x000505B4 File Offset: 0x0004E7B4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060024A0 RID: 9376 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060024A1 RID: 9377 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060024A2 RID: 9378 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024A3 RID: 9379 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024A4 RID: 9380 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024A5 RID: 9381 RVA: 0x000505CC File Offset: 0x0004E7CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageDescent>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageDescent> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageDescent>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000310 RID: 784
		public sealed class Salve : IState
		{
			// Token: 0x17000904 RID: 2308
			// (get) Token: 0x060024A6 RID: 9382 RVA: 0x000505F5 File Offset: 0x0004E7F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060024A7 RID: 9383 RVA: 0x000505FD File Offset: 0x0004E7FD
			internal Salve(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060024A8 RID: 9384 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060024A9 RID: 9385 RVA: 0x00050615 File Offset: 0x0004E815
			internal static StatusCode.Salve Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Salve salve = new StatusCode.Salve(path);
				salve.Replace(reader, false);
				return salve;
			}

			// Token: 0x060024AA RID: 9386 RVA: 0x00050628 File Offset: 0x0004E828
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060024AB RID: 9387 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060024AC RID: 9388 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060024AD RID: 9389 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024AE RID: 9390 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024AF RID: 9391 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024B0 RID: 9392 RVA: 0x00050640 File Offset: 0x0004E840
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Salve>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Salve> e = new FieldUpdateEventArgs<TValue, StatusCode.Salve>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000311 RID: 785
		public sealed class ShieldBoost : IState
		{
			// Token: 0x17000905 RID: 2309
			// (get) Token: 0x060024B1 RID: 9393 RVA: 0x00050669 File Offset: 0x0004E869
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060024B2 RID: 9394 RVA: 0x00050671 File Offset: 0x0004E871
			internal ShieldBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060024B3 RID: 9395 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060024B4 RID: 9396 RVA: 0x00050689 File Offset: 0x0004E889
			internal static StatusCode.ShieldBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldBoost shieldBoost = new StatusCode.ShieldBoost(path);
				shieldBoost.Replace(reader, false);
				return shieldBoost;
			}

			// Token: 0x060024B5 RID: 9397 RVA: 0x0005069C File Offset: 0x0004E89C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060024B6 RID: 9398 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060024B7 RID: 9399 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060024B8 RID: 9400 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024B9 RID: 9401 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024BA RID: 9402 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024BB RID: 9403 RVA: 0x000506B4 File Offset: 0x0004E8B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000312 RID: 786
		public sealed class ShieldUp : IState
		{
			// Token: 0x17000906 RID: 2310
			// (get) Token: 0x060024BC RID: 9404 RVA: 0x000506DD File Offset: 0x0004E8DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060024BD RID: 9405 RVA: 0x000506E5 File Offset: 0x0004E8E5
			internal ShieldUp(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060024BE RID: 9406 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060024BF RID: 9407 RVA: 0x000506FD File Offset: 0x0004E8FD
			internal static StatusCode.ShieldUp Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldUp shieldUp = new StatusCode.ShieldUp(path);
				shieldUp.Replace(reader, false);
				return shieldUp;
			}

			// Token: 0x060024C0 RID: 9408 RVA: 0x00050710 File Offset: 0x0004E910
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060024C1 RID: 9409 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060024C2 RID: 9410 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060024C3 RID: 9411 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024C4 RID: 9412 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024C5 RID: 9413 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024C6 RID: 9414 RVA: 0x00050728 File Offset: 0x0004E928
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldUp>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldUp> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldUp>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000313 RID: 787
		public sealed class ShieldAscent : IState
		{
			// Token: 0x17000907 RID: 2311
			// (get) Token: 0x060024C7 RID: 9415 RVA: 0x00050751 File Offset: 0x0004E951
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060024C8 RID: 9416 RVA: 0x00050759 File Offset: 0x0004E959
			internal ShieldAscent(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060024C9 RID: 9417 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060024CA RID: 9418 RVA: 0x00050771 File Offset: 0x0004E971
			internal static StatusCode.ShieldAscent Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldAscent shieldAscent = new StatusCode.ShieldAscent(path);
				shieldAscent.Replace(reader, false);
				return shieldAscent;
			}

			// Token: 0x060024CB RID: 9419 RVA: 0x00050784 File Offset: 0x0004E984
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060024CC RID: 9420 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060024CD RID: 9421 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060024CE RID: 9422 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024CF RID: 9423 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024D0 RID: 9424 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024D1 RID: 9425 RVA: 0x0005079C File Offset: 0x0004E99C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldAscent>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldAscent> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldAscent>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000314 RID: 788
		public sealed class Lifesteal : IState
		{
			// Token: 0x17000908 RID: 2312
			// (get) Token: 0x060024D2 RID: 9426 RVA: 0x000507C5 File Offset: 0x0004E9C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060024D3 RID: 9427 RVA: 0x000507CD File Offset: 0x0004E9CD
			internal Lifesteal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060024D4 RID: 9428 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060024D5 RID: 9429 RVA: 0x000507E5 File Offset: 0x0004E9E5
			internal static StatusCode.Lifesteal Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Lifesteal lifesteal = new StatusCode.Lifesteal(path);
				lifesteal.Replace(reader, false);
				return lifesteal;
			}

			// Token: 0x060024D6 RID: 9430 RVA: 0x000507F8 File Offset: 0x0004E9F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060024D7 RID: 9431 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060024D8 RID: 9432 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060024D9 RID: 9433 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024DA RID: 9434 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024DB RID: 9435 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024DC RID: 9436 RVA: 0x00050810 File Offset: 0x0004EA10
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Lifesteal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Lifesteal> e = new FieldUpdateEventArgs<TValue, StatusCode.Lifesteal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000315 RID: 789
		public sealed class ShieldReduction : IState
		{
			// Token: 0x17000909 RID: 2313
			// (get) Token: 0x060024DD RID: 9437 RVA: 0x00050839 File Offset: 0x0004EA39
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060024DE RID: 9438 RVA: 0x00050841 File Offset: 0x0004EA41
			internal ShieldReduction(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060024DF RID: 9439 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060024E0 RID: 9440 RVA: 0x00050859 File Offset: 0x0004EA59
			internal static StatusCode.ShieldReduction Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldReduction shieldReduction = new StatusCode.ShieldReduction(path);
				shieldReduction.Replace(reader, false);
				return shieldReduction;
			}

			// Token: 0x060024E1 RID: 9441 RVA: 0x0005086C File Offset: 0x0004EA6C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060024E2 RID: 9442 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060024E3 RID: 9443 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060024E4 RID: 9444 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024E5 RID: 9445 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024E6 RID: 9446 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024E7 RID: 9447 RVA: 0x00050884 File Offset: 0x0004EA84
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldReduction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldReduction> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldReduction>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000316 RID: 790
		public sealed class ShieldDown : IState
		{
			// Token: 0x1700090A RID: 2314
			// (get) Token: 0x060024E8 RID: 9448 RVA: 0x000508AD File Offset: 0x0004EAAD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060024E9 RID: 9449 RVA: 0x000508B5 File Offset: 0x0004EAB5
			internal ShieldDown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060024EA RID: 9450 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060024EB RID: 9451 RVA: 0x000508CD File Offset: 0x0004EACD
			internal static StatusCode.ShieldDown Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldDown shieldDown = new StatusCode.ShieldDown(path);
				shieldDown.Replace(reader, false);
				return shieldDown;
			}

			// Token: 0x060024EC RID: 9452 RVA: 0x000508E0 File Offset: 0x0004EAE0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060024ED RID: 9453 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060024EE RID: 9454 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060024EF RID: 9455 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024F0 RID: 9456 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024F1 RID: 9457 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024F2 RID: 9458 RVA: 0x000508F8 File Offset: 0x0004EAF8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldDown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldDown> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldDown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000317 RID: 791
		public sealed class ShieldDescent : IState
		{
			// Token: 0x1700090B RID: 2315
			// (get) Token: 0x060024F3 RID: 9459 RVA: 0x00050921 File Offset: 0x0004EB21
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060024F4 RID: 9460 RVA: 0x00050929 File Offset: 0x0004EB29
			internal ShieldDescent(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060024F5 RID: 9461 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060024F6 RID: 9462 RVA: 0x00050941 File Offset: 0x0004EB41
			internal static StatusCode.ShieldDescent Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldDescent shieldDescent = new StatusCode.ShieldDescent(path);
				shieldDescent.Replace(reader, false);
				return shieldDescent;
			}

			// Token: 0x060024F7 RID: 9463 RVA: 0x00050954 File Offset: 0x0004EB54
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060024F8 RID: 9464 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060024F9 RID: 9465 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060024FA RID: 9466 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024FB RID: 9467 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024FC RID: 9468 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060024FD RID: 9469 RVA: 0x0005096C File Offset: 0x0004EB6C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldDescent>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldDescent> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldDescent>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000318 RID: 792
		public sealed class ImpendingShield : IState
		{
			// Token: 0x1700090C RID: 2316
			// (get) Token: 0x060024FE RID: 9470 RVA: 0x00050995 File Offset: 0x0004EB95
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060024FF RID: 9471 RVA: 0x0005099D File Offset: 0x0004EB9D
			internal ImpendingShield(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002500 RID: 9472 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002501 RID: 9473 RVA: 0x000509B5 File Offset: 0x0004EBB5
			internal static StatusCode.ImpendingShield Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ImpendingShield impendingShield = new StatusCode.ImpendingShield(path);
				impendingShield.Replace(reader, false);
				return impendingShield;
			}

			// Token: 0x06002502 RID: 9474 RVA: 0x000509C8 File Offset: 0x0004EBC8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002503 RID: 9475 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002504 RID: 9476 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002505 RID: 9477 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002506 RID: 9478 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002507 RID: 9479 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002508 RID: 9480 RVA: 0x000509E0 File Offset: 0x0004EBE0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ImpendingShield>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ImpendingShield> e = new FieldUpdateEventArgs<TValue, StatusCode.ImpendingShield>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000319 RID: 793
		public sealed class Rusty : IState
		{
			// Token: 0x1700090D RID: 2317
			// (get) Token: 0x06002509 RID: 9481 RVA: 0x00050A09 File Offset: 0x0004EC09
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600250A RID: 9482 RVA: 0x00050A11 File Offset: 0x0004EC11
			internal Rusty(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600250B RID: 9483 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600250C RID: 9484 RVA: 0x00050A29 File Offset: 0x0004EC29
			internal static StatusCode.Rusty Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Rusty rusty = new StatusCode.Rusty(path);
				rusty.Replace(reader, false);
				return rusty;
			}

			// Token: 0x0600250D RID: 9485 RVA: 0x00050A3C File Offset: 0x0004EC3C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600250E RID: 9486 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600250F RID: 9487 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002510 RID: 9488 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002511 RID: 9489 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002512 RID: 9490 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002513 RID: 9491 RVA: 0x00050A54 File Offset: 0x0004EC54
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Rusty>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Rusty> e = new FieldUpdateEventArgs<TValue, StatusCode.Rusty>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200031A RID: 794
		public sealed class Stunned : IState
		{
			// Token: 0x1700090E RID: 2318
			// (get) Token: 0x06002514 RID: 9492 RVA: 0x00050A7D File Offset: 0x0004EC7D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002515 RID: 9493 RVA: 0x00050A85 File Offset: 0x0004EC85
			internal Stunned(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002516 RID: 9494 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002517 RID: 9495 RVA: 0x00050A9D File Offset: 0x0004EC9D
			internal static StatusCode.Stunned Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Stunned stunned = new StatusCode.Stunned(path);
				stunned.Replace(reader, false);
				return stunned;
			}

			// Token: 0x06002518 RID: 9496 RVA: 0x00050AB0 File Offset: 0x0004ECB0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002519 RID: 9497 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600251A RID: 9498 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600251B RID: 9499 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600251C RID: 9500 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600251D RID: 9501 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600251E RID: 9502 RVA: 0x00050AC8 File Offset: 0x0004ECC8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Stunned>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Stunned> e = new FieldUpdateEventArgs<TValue, StatusCode.Stunned>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200031B RID: 795
		public sealed class Hex : IState
		{
			// Token: 0x1700090F RID: 2319
			// (get) Token: 0x0600251F RID: 9503 RVA: 0x00050AF1 File Offset: 0x0004ECF1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002520 RID: 9504 RVA: 0x00050AF9 File Offset: 0x0004ECF9
			internal Hex(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002521 RID: 9505 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002522 RID: 9506 RVA: 0x00050B11 File Offset: 0x0004ED11
			internal static StatusCode.Hex Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Hex hex = new StatusCode.Hex(path);
				hex.Replace(reader, false);
				return hex;
			}

			// Token: 0x06002523 RID: 9507 RVA: 0x00050B24 File Offset: 0x0004ED24
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002524 RID: 9508 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002525 RID: 9509 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002526 RID: 9510 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002527 RID: 9511 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002528 RID: 9512 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002529 RID: 9513 RVA: 0x00050B3C File Offset: 0x0004ED3C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Hex>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Hex> e = new FieldUpdateEventArgs<TValue, StatusCode.Hex>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200031C RID: 796
		public sealed class Stealth : IState
		{
			// Token: 0x17000910 RID: 2320
			// (get) Token: 0x0600252A RID: 9514 RVA: 0x00050B65 File Offset: 0x0004ED65
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600252B RID: 9515 RVA: 0x00050B6D File Offset: 0x0004ED6D
			internal Stealth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600252C RID: 9516 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600252D RID: 9517 RVA: 0x00050B85 File Offset: 0x0004ED85
			internal static StatusCode.Stealth Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Stealth stealth = new StatusCode.Stealth(path);
				stealth.Replace(reader, false);
				return stealth;
			}

			// Token: 0x0600252E RID: 9518 RVA: 0x00050B98 File Offset: 0x0004ED98
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600252F RID: 9519 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002530 RID: 9520 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002531 RID: 9521 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002532 RID: 9522 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002533 RID: 9523 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002534 RID: 9524 RVA: 0x00050BB0 File Offset: 0x0004EDB0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Stealth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Stealth> e = new FieldUpdateEventArgs<TValue, StatusCode.Stealth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200031D RID: 797
		public sealed class Stumble : IState
		{
			// Token: 0x17000911 RID: 2321
			// (get) Token: 0x06002535 RID: 9525 RVA: 0x00050BD9 File Offset: 0x0004EDD9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002536 RID: 9526 RVA: 0x00050BE1 File Offset: 0x0004EDE1
			internal Stumble(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002537 RID: 9527 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002538 RID: 9528 RVA: 0x00050BF9 File Offset: 0x0004EDF9
			internal static StatusCode.Stumble Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Stumble stumble = new StatusCode.Stumble(path);
				stumble.Replace(reader, false);
				return stumble;
			}

			// Token: 0x06002539 RID: 9529 RVA: 0x00050C0C File Offset: 0x0004EE0C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600253A RID: 9530 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600253B RID: 9531 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600253C RID: 9532 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600253D RID: 9533 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600253E RID: 9534 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600253F RID: 9535 RVA: 0x00050C24 File Offset: 0x0004EE24
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Stumble>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Stumble> e = new FieldUpdateEventArgs<TValue, StatusCode.Stumble>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200031E RID: 798
		public sealed class DrawBinding : IState
		{
			// Token: 0x17000912 RID: 2322
			// (get) Token: 0x06002540 RID: 9536 RVA: 0x00050C4D File Offset: 0x0004EE4D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002541 RID: 9537 RVA: 0x00050C55 File Offset: 0x0004EE55
			internal DrawBinding(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002542 RID: 9538 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002543 RID: 9539 RVA: 0x00050C6D File Offset: 0x0004EE6D
			internal static StatusCode.DrawBinding Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DrawBinding drawBinding = new StatusCode.DrawBinding(path);
				drawBinding.Replace(reader, false);
				return drawBinding;
			}

			// Token: 0x06002544 RID: 9540 RVA: 0x00050C80 File Offset: 0x0004EE80
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002545 RID: 9541 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002546 RID: 9542 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002547 RID: 9543 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002548 RID: 9544 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002549 RID: 9545 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600254A RID: 9546 RVA: 0x00050C98 File Offset: 0x0004EE98
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DrawBinding>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DrawBinding> e = new FieldUpdateEventArgs<TValue, StatusCode.DrawBinding>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200031F RID: 799
		public sealed class Cleanser : IState
		{
			// Token: 0x17000913 RID: 2323
			// (get) Token: 0x0600254B RID: 9547 RVA: 0x00050CC1 File Offset: 0x0004EEC1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600254C RID: 9548 RVA: 0x00050CC9 File Offset: 0x0004EEC9
			internal Cleanser(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600254D RID: 9549 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600254E RID: 9550 RVA: 0x00050CE1 File Offset: 0x0004EEE1
			internal static StatusCode.Cleanser Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Cleanser cleanser = new StatusCode.Cleanser(path);
				cleanser.Replace(reader, false);
				return cleanser;
			}

			// Token: 0x0600254F RID: 9551 RVA: 0x00050CF4 File Offset: 0x0004EEF4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002550 RID: 9552 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002551 RID: 9553 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002552 RID: 9554 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002553 RID: 9555 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002554 RID: 9556 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002555 RID: 9557 RVA: 0x00050D0C File Offset: 0x0004EF0C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Cleanser>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Cleanser> e = new FieldUpdateEventArgs<TValue, StatusCode.Cleanser>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000320 RID: 800
		public sealed class Disarmed : IState
		{
			// Token: 0x17000914 RID: 2324
			// (get) Token: 0x06002556 RID: 9558 RVA: 0x00050D35 File Offset: 0x0004EF35
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002557 RID: 9559 RVA: 0x00050D3D File Offset: 0x0004EF3D
			internal Disarmed(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002558 RID: 9560 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002559 RID: 9561 RVA: 0x00050D55 File Offset: 0x0004EF55
			internal static StatusCode.Disarmed Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Disarmed disarmed = new StatusCode.Disarmed(path);
				disarmed.Replace(reader, false);
				return disarmed;
			}

			// Token: 0x0600255A RID: 9562 RVA: 0x00050D68 File Offset: 0x0004EF68
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600255B RID: 9563 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600255C RID: 9564 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600255D RID: 9565 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600255E RID: 9566 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600255F RID: 9567 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002560 RID: 9568 RVA: 0x00050D80 File Offset: 0x0004EF80
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Disarmed>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Disarmed> e = new FieldUpdateEventArgs<TValue, StatusCode.Disarmed>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000321 RID: 801
		public sealed class OrderOfMerit : IState
		{
			// Token: 0x17000915 RID: 2325
			// (get) Token: 0x06002561 RID: 9569 RVA: 0x00050DA9 File Offset: 0x0004EFA9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002562 RID: 9570 RVA: 0x00050DB1 File Offset: 0x0004EFB1
			internal OrderOfMerit(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002563 RID: 9571 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002564 RID: 9572 RVA: 0x00050DC9 File Offset: 0x0004EFC9
			internal static StatusCode.OrderOfMerit Deserialize(IReader reader, Path path = null)
			{
				StatusCode.OrderOfMerit orderOfMerit = new StatusCode.OrderOfMerit(path);
				orderOfMerit.Replace(reader, false);
				return orderOfMerit;
			}

			// Token: 0x06002565 RID: 9573 RVA: 0x00050DDC File Offset: 0x0004EFDC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002566 RID: 9574 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002567 RID: 9575 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002568 RID: 9576 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002569 RID: 9577 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600256A RID: 9578 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600256B RID: 9579 RVA: 0x00050DF4 File Offset: 0x0004EFF4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.OrderOfMerit>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.OrderOfMerit> e = new FieldUpdateEventArgs<TValue, StatusCode.OrderOfMerit>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000322 RID: 802
		public sealed class Bang : IState
		{
			// Token: 0x17000916 RID: 2326
			// (get) Token: 0x0600256C RID: 9580 RVA: 0x00050E1D File Offset: 0x0004F01D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600256D RID: 9581 RVA: 0x00050E25 File Offset: 0x0004F025
			internal Bang(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600256E RID: 9582 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600256F RID: 9583 RVA: 0x00050E3D File Offset: 0x0004F03D
			internal static StatusCode.Bang Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Bang bang = new StatusCode.Bang(path);
				bang.Replace(reader, false);
				return bang;
			}

			// Token: 0x06002570 RID: 9584 RVA: 0x00050E50 File Offset: 0x0004F050
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002571 RID: 9585 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002572 RID: 9586 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002573 RID: 9587 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002574 RID: 9588 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002575 RID: 9589 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002576 RID: 9590 RVA: 0x00050E68 File Offset: 0x0004F068
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Bang>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Bang> e = new FieldUpdateEventArgs<TValue, StatusCode.Bang>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000323 RID: 803
		public sealed class PoisonSpit : IState
		{
			// Token: 0x17000917 RID: 2327
			// (get) Token: 0x06002577 RID: 9591 RVA: 0x00050E91 File Offset: 0x0004F091
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002578 RID: 9592 RVA: 0x00050E99 File Offset: 0x0004F099
			internal PoisonSpit(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002579 RID: 9593 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600257A RID: 9594 RVA: 0x00050EB1 File Offset: 0x0004F0B1
			internal static StatusCode.PoisonSpit Deserialize(IReader reader, Path path = null)
			{
				StatusCode.PoisonSpit poisonSpit = new StatusCode.PoisonSpit(path);
				poisonSpit.Replace(reader, false);
				return poisonSpit;
			}

			// Token: 0x0600257B RID: 9595 RVA: 0x00050EC4 File Offset: 0x0004F0C4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600257C RID: 9596 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600257D RID: 9597 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600257E RID: 9598 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600257F RID: 9599 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002580 RID: 9600 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002581 RID: 9601 RVA: 0x00050EDC File Offset: 0x0004F0DC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.PoisonSpit>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.PoisonSpit> e = new FieldUpdateEventArgs<TValue, StatusCode.PoisonSpit>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000324 RID: 804
		public sealed class SmallFrill : IState
		{
			// Token: 0x17000918 RID: 2328
			// (get) Token: 0x06002582 RID: 9602 RVA: 0x00050F05 File Offset: 0x0004F105
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002583 RID: 9603 RVA: 0x00050F0D File Offset: 0x0004F10D
			internal SmallFrill(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002584 RID: 9604 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002585 RID: 9605 RVA: 0x00050F25 File Offset: 0x0004F125
			internal static StatusCode.SmallFrill Deserialize(IReader reader, Path path = null)
			{
				StatusCode.SmallFrill smallFrill = new StatusCode.SmallFrill(path);
				smallFrill.Replace(reader, false);
				return smallFrill;
			}

			// Token: 0x06002586 RID: 9606 RVA: 0x00050F38 File Offset: 0x0004F138
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002587 RID: 9607 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002588 RID: 9608 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002589 RID: 9609 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600258A RID: 9610 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600258B RID: 9611 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600258C RID: 9612 RVA: 0x00050F50 File Offset: 0x0004F150
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.SmallFrill>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.SmallFrill> e = new FieldUpdateEventArgs<TValue, StatusCode.SmallFrill>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000325 RID: 805
		public sealed class TinyTurtle : IState
		{
			// Token: 0x17000919 RID: 2329
			// (get) Token: 0x0600258D RID: 9613 RVA: 0x00050F79 File Offset: 0x0004F179
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600258E RID: 9614 RVA: 0x00050F81 File Offset: 0x0004F181
			internal TinyTurtle(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600258F RID: 9615 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002590 RID: 9616 RVA: 0x00050F99 File Offset: 0x0004F199
			internal static StatusCode.TinyTurtle Deserialize(IReader reader, Path path = null)
			{
				StatusCode.TinyTurtle tinyTurtle = new StatusCode.TinyTurtle(path);
				tinyTurtle.Replace(reader, false);
				return tinyTurtle;
			}

			// Token: 0x06002591 RID: 9617 RVA: 0x00050FAC File Offset: 0x0004F1AC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002592 RID: 9618 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002593 RID: 9619 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002594 RID: 9620 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002595 RID: 9621 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002596 RID: 9622 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002597 RID: 9623 RVA: 0x00050FC4 File Offset: 0x0004F1C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.TinyTurtle>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.TinyTurtle> e = new FieldUpdateEventArgs<TValue, StatusCode.TinyTurtle>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000326 RID: 806
		public sealed class GranmaFan : IState
		{
			// Token: 0x1700091A RID: 2330
			// (get) Token: 0x06002598 RID: 9624 RVA: 0x00050FED File Offset: 0x0004F1ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002599 RID: 9625 RVA: 0x00050FF5 File Offset: 0x0004F1F5
			internal GranmaFan(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600259A RID: 9626 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600259B RID: 9627 RVA: 0x0005100D File Offset: 0x0004F20D
			internal static StatusCode.GranmaFan Deserialize(IReader reader, Path path = null)
			{
				StatusCode.GranmaFan granmaFan = new StatusCode.GranmaFan(path);
				granmaFan.Replace(reader, false);
				return granmaFan;
			}

			// Token: 0x0600259C RID: 9628 RVA: 0x00051020 File Offset: 0x0004F220
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600259D RID: 9629 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600259E RID: 9630 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600259F RID: 9631 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025A0 RID: 9632 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025A1 RID: 9633 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025A2 RID: 9634 RVA: 0x00051038 File Offset: 0x0004F238
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.GranmaFan>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.GranmaFan> e = new FieldUpdateEventArgs<TValue, StatusCode.GranmaFan>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000327 RID: 807
		public sealed class FeatherFan : IState
		{
			// Token: 0x1700091B RID: 2331
			// (get) Token: 0x060025A3 RID: 9635 RVA: 0x00051061 File Offset: 0x0004F261
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060025A4 RID: 9636 RVA: 0x00051069 File Offset: 0x0004F269
			internal FeatherFan(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060025A5 RID: 9637 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060025A6 RID: 9638 RVA: 0x00051081 File Offset: 0x0004F281
			internal static StatusCode.FeatherFan Deserialize(IReader reader, Path path = null)
			{
				StatusCode.FeatherFan featherFan = new StatusCode.FeatherFan(path);
				featherFan.Replace(reader, false);
				return featherFan;
			}

			// Token: 0x060025A7 RID: 9639 RVA: 0x00051094 File Offset: 0x0004F294
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060025A8 RID: 9640 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060025A9 RID: 9641 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060025AA RID: 9642 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025AB RID: 9643 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025AC RID: 9644 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025AD RID: 9645 RVA: 0x000510AC File Offset: 0x0004F2AC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.FeatherFan>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.FeatherFan> e = new FieldUpdateEventArgs<TValue, StatusCode.FeatherFan>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000328 RID: 808
		public sealed class Swirl : IState
		{
			// Token: 0x1700091C RID: 2332
			// (get) Token: 0x060025AE RID: 9646 RVA: 0x000510D5 File Offset: 0x0004F2D5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060025AF RID: 9647 RVA: 0x000510DD File Offset: 0x0004F2DD
			internal Swirl(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060025B0 RID: 9648 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060025B1 RID: 9649 RVA: 0x000510F5 File Offset: 0x0004F2F5
			internal static StatusCode.Swirl Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Swirl swirl = new StatusCode.Swirl(path);
				swirl.Replace(reader, false);
				return swirl;
			}

			// Token: 0x060025B2 RID: 9650 RVA: 0x00051108 File Offset: 0x0004F308
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060025B3 RID: 9651 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060025B4 RID: 9652 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060025B5 RID: 9653 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025B6 RID: 9654 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025B7 RID: 9655 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025B8 RID: 9656 RVA: 0x00051120 File Offset: 0x0004F320
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Swirl>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Swirl> e = new FieldUpdateEventArgs<TValue, StatusCode.Swirl>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000329 RID: 809
		public sealed class GreenThorns : IState
		{
			// Token: 0x1700091D RID: 2333
			// (get) Token: 0x060025B9 RID: 9657 RVA: 0x00051149 File Offset: 0x0004F349
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060025BA RID: 9658 RVA: 0x00051151 File Offset: 0x0004F351
			internal GreenThorns(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060025BB RID: 9659 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060025BC RID: 9660 RVA: 0x00051169 File Offset: 0x0004F369
			internal static StatusCode.GreenThorns Deserialize(IReader reader, Path path = null)
			{
				StatusCode.GreenThorns greenThorns = new StatusCode.GreenThorns(path);
				greenThorns.Replace(reader, false);
				return greenThorns;
			}

			// Token: 0x060025BD RID: 9661 RVA: 0x0005117C File Offset: 0x0004F37C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060025BE RID: 9662 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060025BF RID: 9663 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060025C0 RID: 9664 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025C1 RID: 9665 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025C2 RID: 9666 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025C3 RID: 9667 RVA: 0x00051194 File Offset: 0x0004F394
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.GreenThorns>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.GreenThorns> e = new FieldUpdateEventArgs<TValue, StatusCode.GreenThorns>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200032A RID: 810
		public sealed class IndianStar : IState
		{
			// Token: 0x1700091E RID: 2334
			// (get) Token: 0x060025C4 RID: 9668 RVA: 0x000511BD File Offset: 0x0004F3BD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060025C5 RID: 9669 RVA: 0x000511C5 File Offset: 0x0004F3C5
			internal IndianStar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060025C6 RID: 9670 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060025C7 RID: 9671 RVA: 0x000511DD File Offset: 0x0004F3DD
			internal static StatusCode.IndianStar Deserialize(IReader reader, Path path = null)
			{
				StatusCode.IndianStar indianStar = new StatusCode.IndianStar(path);
				indianStar.Replace(reader, false);
				return indianStar;
			}

			// Token: 0x060025C8 RID: 9672 RVA: 0x000511F0 File Offset: 0x0004F3F0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060025C9 RID: 9673 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060025CA RID: 9674 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060025CB RID: 9675 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025CC RID: 9676 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025CD RID: 9677 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025CE RID: 9678 RVA: 0x00051208 File Offset: 0x0004F408
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.IndianStar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.IndianStar> e = new FieldUpdateEventArgs<TValue, StatusCode.IndianStar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200032B RID: 811
		public sealed class WallGecko : IState
		{
			// Token: 0x1700091F RID: 2335
			// (get) Token: 0x060025CF RID: 9679 RVA: 0x00051231 File Offset: 0x0004F431
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060025D0 RID: 9680 RVA: 0x00051239 File Offset: 0x0004F439
			internal WallGecko(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060025D1 RID: 9681 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060025D2 RID: 9682 RVA: 0x00051251 File Offset: 0x0004F451
			internal static StatusCode.WallGecko Deserialize(IReader reader, Path path = null)
			{
				StatusCode.WallGecko wallGecko = new StatusCode.WallGecko(path);
				wallGecko.Replace(reader, false);
				return wallGecko;
			}

			// Token: 0x060025D3 RID: 9683 RVA: 0x00051264 File Offset: 0x0004F464
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060025D4 RID: 9684 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060025D5 RID: 9685 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060025D6 RID: 9686 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025D7 RID: 9687 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025D8 RID: 9688 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025D9 RID: 9689 RVA: 0x0005127C File Offset: 0x0004F47C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.WallGecko>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.WallGecko> e = new FieldUpdateEventArgs<TValue, StatusCode.WallGecko>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200032C RID: 812
		public sealed class TinyDino : IState
		{
			// Token: 0x17000920 RID: 2336
			// (get) Token: 0x060025DA RID: 9690 RVA: 0x000512A5 File Offset: 0x0004F4A5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060025DB RID: 9691 RVA: 0x000512AD File Offset: 0x0004F4AD
			internal TinyDino(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060025DC RID: 9692 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060025DD RID: 9693 RVA: 0x000512C5 File Offset: 0x0004F4C5
			internal static StatusCode.TinyDino Deserialize(IReader reader, Path path = null)
			{
				StatusCode.TinyDino tinyDino = new StatusCode.TinyDino(path);
				tinyDino.Replace(reader, false);
				return tinyDino;
			}

			// Token: 0x060025DE RID: 9694 RVA: 0x000512D8 File Offset: 0x0004F4D8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060025DF RID: 9695 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060025E0 RID: 9696 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060025E1 RID: 9697 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025E2 RID: 9698 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025E3 RID: 9699 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025E4 RID: 9700 RVA: 0x000512F0 File Offset: 0x0004F4F0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.TinyDino>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.TinyDino> e = new FieldUpdateEventArgs<TValue, StatusCode.TinyDino>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200032D RID: 813
		public sealed class Fury : IState
		{
			// Token: 0x17000921 RID: 2337
			// (get) Token: 0x060025E5 RID: 9701 RVA: 0x00051319 File Offset: 0x0004F519
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060025E6 RID: 9702 RVA: 0x00051321 File Offset: 0x0004F521
			internal Fury(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060025E7 RID: 9703 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060025E8 RID: 9704 RVA: 0x00051339 File Offset: 0x0004F539
			internal static StatusCode.Fury Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Fury fury = new StatusCode.Fury(path);
				fury.Replace(reader, false);
				return fury;
			}

			// Token: 0x060025E9 RID: 9705 RVA: 0x0005134C File Offset: 0x0004F54C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060025EA RID: 9706 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060025EB RID: 9707 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060025EC RID: 9708 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025ED RID: 9709 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025EE RID: 9710 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025EF RID: 9711 RVA: 0x00051364 File Offset: 0x0004F564
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Fury>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Fury> e = new FieldUpdateEventArgs<TValue, StatusCode.Fury>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200032E RID: 814
		public sealed class Rage : IState
		{
			// Token: 0x17000922 RID: 2338
			// (get) Token: 0x060025F0 RID: 9712 RVA: 0x0005138D File Offset: 0x0004F58D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060025F1 RID: 9713 RVA: 0x00051395 File Offset: 0x0004F595
			internal Rage(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060025F2 RID: 9714 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060025F3 RID: 9715 RVA: 0x000513AD File Offset: 0x0004F5AD
			internal static StatusCode.Rage Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Rage rage = new StatusCode.Rage(path);
				rage.Replace(reader, false);
				return rage;
			}

			// Token: 0x060025F4 RID: 9716 RVA: 0x000513C0 File Offset: 0x0004F5C0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060025F5 RID: 9717 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060025F6 RID: 9718 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060025F7 RID: 9719 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025F8 RID: 9720 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025F9 RID: 9721 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060025FA RID: 9722 RVA: 0x000513D8 File Offset: 0x0004F5D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Rage>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Rage> e = new FieldUpdateEventArgs<TValue, StatusCode.Rage>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200032F RID: 815
		public sealed class Belieber : IState
		{
			// Token: 0x17000923 RID: 2339
			// (get) Token: 0x060025FB RID: 9723 RVA: 0x00051401 File Offset: 0x0004F601
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060025FC RID: 9724 RVA: 0x00051409 File Offset: 0x0004F609
			internal Belieber(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060025FD RID: 9725 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060025FE RID: 9726 RVA: 0x00051421 File Offset: 0x0004F621
			internal static StatusCode.Belieber Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Belieber belieber = new StatusCode.Belieber(path);
				belieber.Replace(reader, false);
				return belieber;
			}

			// Token: 0x060025FF RID: 9727 RVA: 0x00051434 File Offset: 0x0004F634
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002600 RID: 9728 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002601 RID: 9729 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002602 RID: 9730 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002603 RID: 9731 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002604 RID: 9732 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002605 RID: 9733 RVA: 0x0005144C File Offset: 0x0004F64C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Belieber>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Belieber> e = new FieldUpdateEventArgs<TValue, StatusCode.Belieber>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000330 RID: 816
		public sealed class Zen : IState
		{
			// Token: 0x17000924 RID: 2340
			// (get) Token: 0x06002606 RID: 9734 RVA: 0x00051475 File Offset: 0x0004F675
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002607 RID: 9735 RVA: 0x0005147D File Offset: 0x0004F67D
			internal Zen(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002608 RID: 9736 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002609 RID: 9737 RVA: 0x00051495 File Offset: 0x0004F695
			internal static StatusCode.Zen Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Zen zen = new StatusCode.Zen(path);
				zen.Replace(reader, false);
				return zen;
			}

			// Token: 0x0600260A RID: 9738 RVA: 0x000514A8 File Offset: 0x0004F6A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600260B RID: 9739 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600260C RID: 9740 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600260D RID: 9741 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600260E RID: 9742 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600260F RID: 9743 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002610 RID: 9744 RVA: 0x000514C0 File Offset: 0x0004F6C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Zen>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Zen> e = new FieldUpdateEventArgs<TValue, StatusCode.Zen>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000331 RID: 817
		public sealed class Lethal : IState
		{
			// Token: 0x17000925 RID: 2341
			// (get) Token: 0x06002611 RID: 9745 RVA: 0x000514E9 File Offset: 0x0004F6E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002612 RID: 9746 RVA: 0x000514F1 File Offset: 0x0004F6F1
			internal Lethal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002613 RID: 9747 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002614 RID: 9748 RVA: 0x00051509 File Offset: 0x0004F709
			internal static StatusCode.Lethal Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Lethal lethal = new StatusCode.Lethal(path);
				lethal.Replace(reader, false);
				return lethal;
			}

			// Token: 0x06002615 RID: 9749 RVA: 0x0005151C File Offset: 0x0004F71C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002616 RID: 9750 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002617 RID: 9751 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002618 RID: 9752 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002619 RID: 9753 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600261A RID: 9754 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600261B RID: 9755 RVA: 0x00051534 File Offset: 0x0004F734
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Lethal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Lethal> e = new FieldUpdateEventArgs<TValue, StatusCode.Lethal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000332 RID: 818
		public sealed class EarBreathing : IState
		{
			// Token: 0x17000926 RID: 2342
			// (get) Token: 0x0600261C RID: 9756 RVA: 0x0005155D File Offset: 0x0004F75D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600261D RID: 9757 RVA: 0x00051565 File Offset: 0x0004F765
			internal EarBreathing(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600261E RID: 9758 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600261F RID: 9759 RVA: 0x0005157D File Offset: 0x0004F77D
			internal static StatusCode.EarBreathing Deserialize(IReader reader, Path path = null)
			{
				StatusCode.EarBreathing earBreathing = new StatusCode.EarBreathing(path);
				earBreathing.Replace(reader, false);
				return earBreathing;
			}

			// Token: 0x06002620 RID: 9760 RVA: 0x00051590 File Offset: 0x0004F790
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002621 RID: 9761 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002622 RID: 9762 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002623 RID: 9763 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002624 RID: 9764 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002625 RID: 9765 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002626 RID: 9766 RVA: 0x000515A8 File Offset: 0x0004F7A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.EarBreathing>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.EarBreathing> e = new FieldUpdateEventArgs<TValue, StatusCode.EarBreathing>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000333 RID: 819
		public sealed class Earwing : IState
		{
			// Token: 0x17000927 RID: 2343
			// (get) Token: 0x06002627 RID: 9767 RVA: 0x000515D1 File Offset: 0x0004F7D1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002628 RID: 9768 RVA: 0x000515D9 File Offset: 0x0004F7D9
			internal Earwing(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002629 RID: 9769 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600262A RID: 9770 RVA: 0x000515F1 File Offset: 0x0004F7F1
			internal static StatusCode.Earwing Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Earwing earwing = new StatusCode.Earwing(path);
				earwing.Replace(reader, false);
				return earwing;
			}

			// Token: 0x0600262B RID: 9771 RVA: 0x00051604 File Offset: 0x0004F804
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600262C RID: 9772 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600262D RID: 9773 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600262E RID: 9774 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600262F RID: 9775 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002630 RID: 9776 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002631 RID: 9777 RVA: 0x0005161C File Offset: 0x0004F81C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Earwing>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Earwing> e = new FieldUpdateEventArgs<TValue, StatusCode.Earwing>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000334 RID: 820
		public sealed class Pupae : IState
		{
			// Token: 0x17000928 RID: 2344
			// (get) Token: 0x06002632 RID: 9778 RVA: 0x00051645 File Offset: 0x0004F845
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002633 RID: 9779 RVA: 0x0005164D File Offset: 0x0004F84D
			internal Pupae(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002634 RID: 9780 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002635 RID: 9781 RVA: 0x00051665 File Offset: 0x0004F865
			internal static StatusCode.Pupae Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Pupae pupae = new StatusCode.Pupae(path);
				pupae.Replace(reader, false);
				return pupae;
			}

			// Token: 0x06002636 RID: 9782 RVA: 0x00051678 File Offset: 0x0004F878
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002637 RID: 9783 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002638 RID: 9784 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002639 RID: 9785 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600263A RID: 9786 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600263B RID: 9787 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600263C RID: 9788 RVA: 0x00051690 File Offset: 0x0004F890
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Pupae>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Pupae> e = new FieldUpdateEventArgs<TValue, StatusCode.Pupae>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000335 RID: 821
		public sealed class ThornyCaterpillar : IState
		{
			// Token: 0x17000929 RID: 2345
			// (get) Token: 0x0600263D RID: 9789 RVA: 0x000516B9 File Offset: 0x0004F8B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600263E RID: 9790 RVA: 0x000516C1 File Offset: 0x0004F8C1
			internal ThornyCaterpillar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600263F RID: 9791 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002640 RID: 9792 RVA: 0x000516D9 File Offset: 0x0004F8D9
			internal static StatusCode.ThornyCaterpillar Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ThornyCaterpillar thornyCaterpillar = new StatusCode.ThornyCaterpillar(path);
				thornyCaterpillar.Replace(reader, false);
				return thornyCaterpillar;
			}

			// Token: 0x06002641 RID: 9793 RVA: 0x000516EC File Offset: 0x0004F8EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002642 RID: 9794 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002643 RID: 9795 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002644 RID: 9796 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002645 RID: 9797 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002646 RID: 9798 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002647 RID: 9799 RVA: 0x00051704 File Offset: 0x0004F904
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ThornyCaterpillar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ThornyCaterpillar> e = new FieldUpdateEventArgs<TValue, StatusCode.ThornyCaterpillar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000336 RID: 822
		public sealed class Perch : IState
		{
			// Token: 0x1700092A RID: 2346
			// (get) Token: 0x06002648 RID: 9800 RVA: 0x0005172D File Offset: 0x0004F92D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002649 RID: 9801 RVA: 0x00051735 File Offset: 0x0004F935
			internal Perch(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600264A RID: 9802 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600264B RID: 9803 RVA: 0x0005174D File Offset: 0x0004F94D
			internal static StatusCode.Perch Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Perch perch = new StatusCode.Perch(path);
				perch.Replace(reader, false);
				return perch;
			}

			// Token: 0x0600264C RID: 9804 RVA: 0x00051760 File Offset: 0x0004F960
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600264D RID: 9805 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600264E RID: 9806 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600264F RID: 9807 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002650 RID: 9808 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002651 RID: 9809 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002652 RID: 9810 RVA: 0x00051778 File Offset: 0x0004F978
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Perch>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Perch> e = new FieldUpdateEventArgs<TValue, StatusCode.Perch>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000337 RID: 823
		public sealed class TinyFan : IState
		{
			// Token: 0x1700092B RID: 2347
			// (get) Token: 0x06002653 RID: 9811 RVA: 0x000517A1 File Offset: 0x0004F9A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002654 RID: 9812 RVA: 0x000517A9 File Offset: 0x0004F9A9
			internal TinyFan(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002655 RID: 9813 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002656 RID: 9814 RVA: 0x000517C1 File Offset: 0x0004F9C1
			internal static StatusCode.TinyFan Deserialize(IReader reader, Path path = null)
			{
				StatusCode.TinyFan tinyFan = new StatusCode.TinyFan(path);
				tinyFan.Replace(reader, false);
				return tinyFan;
			}

			// Token: 0x06002657 RID: 9815 RVA: 0x000517D4 File Offset: 0x0004F9D4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002658 RID: 9816 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002659 RID: 9817 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600265A RID: 9818 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600265B RID: 9819 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600265C RID: 9820 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600265D RID: 9821 RVA: 0x000517EC File Offset: 0x0004F9EC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.TinyFan>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.TinyFan> e = new FieldUpdateEventArgs<TValue, StatusCode.TinyFan>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000338 RID: 824
		public sealed class Gero : IState
		{
			// Token: 0x1700092C RID: 2348
			// (get) Token: 0x0600265E RID: 9822 RVA: 0x00051815 File Offset: 0x0004FA15
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600265F RID: 9823 RVA: 0x0005181D File Offset: 0x0004FA1D
			internal Gero(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002660 RID: 9824 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002661 RID: 9825 RVA: 0x00051835 File Offset: 0x0004FA35
			internal static StatusCode.Gero Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Gero gero = new StatusCode.Gero(path);
				gero.Replace(reader, false);
				return gero;
			}

			// Token: 0x06002662 RID: 9826 RVA: 0x00051848 File Offset: 0x0004FA48
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002663 RID: 9827 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002664 RID: 9828 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002665 RID: 9829 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002666 RID: 9830 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002667 RID: 9831 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002668 RID: 9832 RVA: 0x00051860 File Offset: 0x0004FA60
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Gero>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Gero> e = new FieldUpdateEventArgs<TValue, StatusCode.Gero>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000339 RID: 825
		public sealed class Clamshell : IState
		{
			// Token: 0x1700092D RID: 2349
			// (get) Token: 0x06002669 RID: 9833 RVA: 0x00051889 File Offset: 0x0004FA89
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600266A RID: 9834 RVA: 0x00051891 File Offset: 0x0004FA91
			internal Clamshell(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600266B RID: 9835 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600266C RID: 9836 RVA: 0x000518A9 File Offset: 0x0004FAA9
			internal static StatusCode.Clamshell Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Clamshell clamshell = new StatusCode.Clamshell(path);
				clamshell.Replace(reader, false);
				return clamshell;
			}

			// Token: 0x0600266D RID: 9837 RVA: 0x000518BC File Offset: 0x0004FABC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600266E RID: 9838 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600266F RID: 9839 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002670 RID: 9840 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002671 RID: 9841 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002672 RID: 9842 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002673 RID: 9843 RVA: 0x000518D4 File Offset: 0x0004FAD4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Clamshell>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Clamshell> e = new FieldUpdateEventArgs<TValue, StatusCode.Clamshell>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200033A RID: 826
		public sealed class Leafy : IState
		{
			// Token: 0x1700092E RID: 2350
			// (get) Token: 0x06002674 RID: 9844 RVA: 0x000518FD File Offset: 0x0004FAFD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002675 RID: 9845 RVA: 0x00051905 File Offset: 0x0004FB05
			internal Leafy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002676 RID: 9846 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002677 RID: 9847 RVA: 0x0005191D File Offset: 0x0004FB1D
			internal static StatusCode.Leafy Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Leafy leafy = new StatusCode.Leafy(path);
				leafy.Replace(reader, false);
				return leafy;
			}

			// Token: 0x06002678 RID: 9848 RVA: 0x00051930 File Offset: 0x0004FB30
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002679 RID: 9849 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600267A RID: 9850 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600267B RID: 9851 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600267C RID: 9852 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600267D RID: 9853 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600267E RID: 9854 RVA: 0x00051948 File Offset: 0x0004FB48
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Leafy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Leafy> e = new FieldUpdateEventArgs<TValue, StatusCode.Leafy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200033B RID: 827
		public sealed class Sponge : IState
		{
			// Token: 0x1700092F RID: 2351
			// (get) Token: 0x0600267F RID: 9855 RVA: 0x00051971 File Offset: 0x0004FB71
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002680 RID: 9856 RVA: 0x00051979 File Offset: 0x0004FB79
			internal Sponge(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002681 RID: 9857 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002682 RID: 9858 RVA: 0x00051991 File Offset: 0x0004FB91
			internal static StatusCode.Sponge Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Sponge sponge = new StatusCode.Sponge(path);
				sponge.Replace(reader, false);
				return sponge;
			}

			// Token: 0x06002683 RID: 9859 RVA: 0x000519A4 File Offset: 0x0004FBA4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002684 RID: 9860 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002685 RID: 9861 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002686 RID: 9862 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002687 RID: 9863 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002688 RID: 9864 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002689 RID: 9865 RVA: 0x000519BC File Offset: 0x0004FBBC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Sponge>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Sponge> e = new FieldUpdateEventArgs<TValue, StatusCode.Sponge>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200033C RID: 828
		public sealed class PotatoLeaf : IState
		{
			// Token: 0x17000930 RID: 2352
			// (get) Token: 0x0600268A RID: 9866 RVA: 0x000519E5 File Offset: 0x0004FBE5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600268B RID: 9867 RVA: 0x000519ED File Offset: 0x0004FBED
			internal PotatoLeaf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600268C RID: 9868 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600268D RID: 9869 RVA: 0x00051A05 File Offset: 0x0004FC05
			internal static StatusCode.PotatoLeaf Deserialize(IReader reader, Path path = null)
			{
				StatusCode.PotatoLeaf potatoLeaf = new StatusCode.PotatoLeaf(path);
				potatoLeaf.Replace(reader, false);
				return potatoLeaf;
			}

			// Token: 0x0600268E RID: 9870 RVA: 0x00051A18 File Offset: 0x0004FC18
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600268F RID: 9871 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002690 RID: 9872 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002691 RID: 9873 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002692 RID: 9874 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002693 RID: 9875 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002694 RID: 9876 RVA: 0x00051A30 File Offset: 0x0004FC30
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.PotatoLeaf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.PotatoLeaf> e = new FieldUpdateEventArgs<TValue, StatusCode.PotatoLeaf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200033D RID: 829
		public sealed class WingHorn : IState
		{
			// Token: 0x17000931 RID: 2353
			// (get) Token: 0x06002695 RID: 9877 RVA: 0x00051A59 File Offset: 0x0004FC59
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002696 RID: 9878 RVA: 0x00051A61 File Offset: 0x0004FC61
			internal WingHorn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002697 RID: 9879 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002698 RID: 9880 RVA: 0x00051A79 File Offset: 0x0004FC79
			internal static StatusCode.WingHorn Deserialize(IReader reader, Path path = null)
			{
				StatusCode.WingHorn wingHorn = new StatusCode.WingHorn(path);
				wingHorn.Replace(reader, false);
				return wingHorn;
			}

			// Token: 0x06002699 RID: 9881 RVA: 0x00051A8C File Offset: 0x0004FC8C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600269A RID: 9882 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600269B RID: 9883 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600269C RID: 9884 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600269D RID: 9885 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600269E RID: 9886 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600269F RID: 9887 RVA: 0x00051AA4 File Offset: 0x0004FCA4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.WingHorn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.WingHorn> e = new FieldUpdateEventArgs<TValue, StatusCode.WingHorn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200033E RID: 830
		public sealed class CardRemoval : IState
		{
			// Token: 0x17000932 RID: 2354
			// (get) Token: 0x060026A0 RID: 9888 RVA: 0x00051ACD File Offset: 0x0004FCCD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060026A1 RID: 9889 RVA: 0x00051AD5 File Offset: 0x0004FCD5
			internal CardRemoval(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060026A2 RID: 9890 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060026A3 RID: 9891 RVA: 0x00051AED File Offset: 0x0004FCED
			internal static StatusCode.CardRemoval Deserialize(IReader reader, Path path = null)
			{
				StatusCode.CardRemoval cardRemoval = new StatusCode.CardRemoval(path);
				cardRemoval.Replace(reader, false);
				return cardRemoval;
			}

			// Token: 0x060026A4 RID: 9892 RVA: 0x00051B00 File Offset: 0x0004FD00
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060026A5 RID: 9893 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060026A6 RID: 9894 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060026A7 RID: 9895 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026A8 RID: 9896 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026A9 RID: 9897 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026AA RID: 9898 RVA: 0x00051B18 File Offset: 0x0004FD18
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.CardRemoval>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.CardRemoval> e = new FieldUpdateEventArgs<TValue, StatusCode.CardRemoval>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200033F RID: 831
		public sealed class BloodMoon : IState
		{
			// Token: 0x17000933 RID: 2355
			// (get) Token: 0x060026AB RID: 9899 RVA: 0x00051B41 File Offset: 0x0004FD41
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060026AC RID: 9900 RVA: 0x00051B49 File Offset: 0x0004FD49
			internal BloodMoon(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060026AD RID: 9901 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060026AE RID: 9902 RVA: 0x00051B61 File Offset: 0x0004FD61
			internal static StatusCode.BloodMoon Deserialize(IReader reader, Path path = null)
			{
				StatusCode.BloodMoon bloodMoon = new StatusCode.BloodMoon(path);
				bloodMoon.Replace(reader, false);
				return bloodMoon;
			}

			// Token: 0x060026AF RID: 9903 RVA: 0x00051B74 File Offset: 0x0004FD74
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060026B0 RID: 9904 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060026B1 RID: 9905 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060026B2 RID: 9906 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026B3 RID: 9907 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026B4 RID: 9908 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026B5 RID: 9909 RVA: 0x00051B8C File Offset: 0x0004FD8C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.BloodMoon>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.BloodMoon> e = new FieldUpdateEventArgs<TValue, StatusCode.BloodMoon>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000340 RID: 832
		public sealed class MultihitBoost : IState
		{
			// Token: 0x17000934 RID: 2356
			// (get) Token: 0x060026B6 RID: 9910 RVA: 0x00051BB5 File Offset: 0x0004FDB5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060026B7 RID: 9911 RVA: 0x00051BBD File Offset: 0x0004FDBD
			internal MultihitBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060026B8 RID: 9912 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060026B9 RID: 9913 RVA: 0x00051BD5 File Offset: 0x0004FDD5
			internal static StatusCode.MultihitBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.MultihitBoost multihitBoost = new StatusCode.MultihitBoost(path);
				multihitBoost.Replace(reader, false);
				return multihitBoost;
			}

			// Token: 0x060026BA RID: 9914 RVA: 0x00051BE8 File Offset: 0x0004FDE8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060026BB RID: 9915 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060026BC RID: 9916 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060026BD RID: 9917 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026BE RID: 9918 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026BF RID: 9919 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026C0 RID: 9920 RVA: 0x00051C00 File Offset: 0x0004FE00
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.MultihitBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.MultihitBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.MultihitBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000341 RID: 833
		public sealed class LadybugGoggles : IState
		{
			// Token: 0x17000935 RID: 2357
			// (get) Token: 0x060026C1 RID: 9921 RVA: 0x00051C29 File Offset: 0x0004FE29
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060026C2 RID: 9922 RVA: 0x00051C31 File Offset: 0x0004FE31
			internal LadybugGoggles(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060026C3 RID: 9923 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060026C4 RID: 9924 RVA: 0x00051C49 File Offset: 0x0004FE49
			internal static StatusCode.LadybugGoggles Deserialize(IReader reader, Path path = null)
			{
				StatusCode.LadybugGoggles ladybugGoggles = new StatusCode.LadybugGoggles(path);
				ladybugGoggles.Replace(reader, false);
				return ladybugGoggles;
			}

			// Token: 0x060026C5 RID: 9925 RVA: 0x00051C5C File Offset: 0x0004FE5C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060026C6 RID: 9926 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060026C7 RID: 9927 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060026C8 RID: 9928 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026C9 RID: 9929 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026CA RID: 9930 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026CB RID: 9931 RVA: 0x00051C74 File Offset: 0x0004FE74
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.LadybugGoggles>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.LadybugGoggles> e = new FieldUpdateEventArgs<TValue, StatusCode.LadybugGoggles>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000342 RID: 834
		public sealed class AquaticBaby : IState
		{
			// Token: 0x17000936 RID: 2358
			// (get) Token: 0x060026CC RID: 9932 RVA: 0x00051C9D File Offset: 0x0004FE9D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060026CD RID: 9933 RVA: 0x00051CA5 File Offset: 0x0004FEA5
			internal AquaticBaby(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060026CE RID: 9934 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060026CF RID: 9935 RVA: 0x00051CBD File Offset: 0x0004FEBD
			internal static StatusCode.AquaticBaby Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AquaticBaby aquaticBaby = new StatusCode.AquaticBaby(path);
				aquaticBaby.Replace(reader, false);
				return aquaticBaby;
			}

			// Token: 0x060026D0 RID: 9936 RVA: 0x00051CD0 File Offset: 0x0004FED0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060026D1 RID: 9937 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060026D2 RID: 9938 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060026D3 RID: 9939 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026D4 RID: 9940 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026D5 RID: 9941 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026D6 RID: 9942 RVA: 0x00051CE8 File Offset: 0x0004FEE8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AquaticBaby>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AquaticBaby> e = new FieldUpdateEventArgs<TValue, StatusCode.AquaticBaby>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000343 RID: 835
		public sealed class Foxy : IState
		{
			// Token: 0x17000937 RID: 2359
			// (get) Token: 0x060026D7 RID: 9943 RVA: 0x00051D11 File Offset: 0x0004FF11
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060026D8 RID: 9944 RVA: 0x00051D19 File Offset: 0x0004FF19
			internal Foxy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060026D9 RID: 9945 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060026DA RID: 9946 RVA: 0x00051D31 File Offset: 0x0004FF31
			internal static StatusCode.Foxy Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Foxy foxy = new StatusCode.Foxy(path);
				foxy.Replace(reader, false);
				return foxy;
			}

			// Token: 0x060026DB RID: 9947 RVA: 0x00051D44 File Offset: 0x0004FF44
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060026DC RID: 9948 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060026DD RID: 9949 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060026DE RID: 9950 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026DF RID: 9951 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026E0 RID: 9952 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026E1 RID: 9953 RVA: 0x00051D5C File Offset: 0x0004FF5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Foxy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Foxy> e = new FieldUpdateEventArgs<TValue, StatusCode.Foxy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000344 RID: 836
		public sealed class MysterySeed : IState
		{
			// Token: 0x17000938 RID: 2360
			// (get) Token: 0x060026E2 RID: 9954 RVA: 0x00051D85 File Offset: 0x0004FF85
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060026E3 RID: 9955 RVA: 0x00051D8D File Offset: 0x0004FF8D
			internal MysterySeed(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060026E4 RID: 9956 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060026E5 RID: 9957 RVA: 0x00051DA5 File Offset: 0x0004FFA5
			internal static StatusCode.MysterySeed Deserialize(IReader reader, Path path = null)
			{
				StatusCode.MysterySeed mysterySeed = new StatusCode.MysterySeed(path);
				mysterySeed.Replace(reader, false);
				return mysterySeed;
			}

			// Token: 0x060026E6 RID: 9958 RVA: 0x00051DB8 File Offset: 0x0004FFB8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060026E7 RID: 9959 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060026E8 RID: 9960 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060026E9 RID: 9961 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026EA RID: 9962 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026EB RID: 9963 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026EC RID: 9964 RVA: 0x00051DD0 File Offset: 0x0004FFD0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.MysterySeed>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.MysterySeed> e = new FieldUpdateEventArgs<TValue, StatusCode.MysterySeed>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000345 RID: 837
		public sealed class TetrixCleanser : IState
		{
			// Token: 0x17000939 RID: 2361
			// (get) Token: 0x060026ED RID: 9965 RVA: 0x00051DF9 File Offset: 0x0004FFF9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060026EE RID: 9966 RVA: 0x00051E01 File Offset: 0x00050001
			internal TetrixCleanser(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060026EF RID: 9967 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060026F0 RID: 9968 RVA: 0x00051E19 File Offset: 0x00050019
			internal static StatusCode.TetrixCleanser Deserialize(IReader reader, Path path = null)
			{
				StatusCode.TetrixCleanser tetrixCleanser = new StatusCode.TetrixCleanser(path);
				tetrixCleanser.Replace(reader, false);
				return tetrixCleanser;
			}

			// Token: 0x060026F1 RID: 9969 RVA: 0x00051E2C File Offset: 0x0005002C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060026F2 RID: 9970 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060026F3 RID: 9971 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060026F4 RID: 9972 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026F5 RID: 9973 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026F6 RID: 9974 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060026F7 RID: 9975 RVA: 0x00051E44 File Offset: 0x00050044
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.TetrixCleanser>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.TetrixCleanser> e = new FieldUpdateEventArgs<TValue, StatusCode.TetrixCleanser>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000346 RID: 838
		public sealed class CursedDollHeal : IState
		{
			// Token: 0x1700093A RID: 2362
			// (get) Token: 0x060026F8 RID: 9976 RVA: 0x00051E6D File Offset: 0x0005006D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060026F9 RID: 9977 RVA: 0x00051E75 File Offset: 0x00050075
			internal CursedDollHeal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060026FA RID: 9978 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060026FB RID: 9979 RVA: 0x00051E8D File Offset: 0x0005008D
			internal static StatusCode.CursedDollHeal Deserialize(IReader reader, Path path = null)
			{
				StatusCode.CursedDollHeal cursedDollHeal = new StatusCode.CursedDollHeal(path);
				cursedDollHeal.Replace(reader, false);
				return cursedDollHeal;
			}

			// Token: 0x060026FC RID: 9980 RVA: 0x00051EA0 File Offset: 0x000500A0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060026FD RID: 9981 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060026FE RID: 9982 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060026FF RID: 9983 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002700 RID: 9984 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002701 RID: 9985 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002702 RID: 9986 RVA: 0x00051EB8 File Offset: 0x000500B8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.CursedDollHeal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.CursedDollHeal> e = new FieldUpdateEventArgs<TValue, StatusCode.CursedDollHeal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000347 RID: 839
		public sealed class Phantom : IState
		{
			// Token: 0x1700093B RID: 2363
			// (get) Token: 0x06002703 RID: 9987 RVA: 0x00051EE1 File Offset: 0x000500E1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002704 RID: 9988 RVA: 0x00051EE9 File Offset: 0x000500E9
			internal Phantom(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002705 RID: 9989 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002706 RID: 9990 RVA: 0x00051F01 File Offset: 0x00050101
			internal static StatusCode.Phantom Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Phantom phantom = new StatusCode.Phantom(path);
				phantom.Replace(reader, false);
				return phantom;
			}

			// Token: 0x06002707 RID: 9991 RVA: 0x00051F14 File Offset: 0x00050114
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002708 RID: 9992 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002709 RID: 9993 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600270A RID: 9994 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600270B RID: 9995 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600270C RID: 9996 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600270D RID: 9997 RVA: 0x00051F2C File Offset: 0x0005012C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Phantom>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Phantom> e = new FieldUpdateEventArgs<TValue, StatusCode.Phantom>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000348 RID: 840
		public sealed class Brimstone : IState
		{
			// Token: 0x1700093C RID: 2364
			// (get) Token: 0x0600270E RID: 9998 RVA: 0x00051F55 File Offset: 0x00050155
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600270F RID: 9999 RVA: 0x00051F5D File Offset: 0x0005015D
			internal Brimstone(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002710 RID: 10000 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002711 RID: 10001 RVA: 0x00051F75 File Offset: 0x00050175
			internal static StatusCode.Brimstone Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Brimstone brimstone = new StatusCode.Brimstone(path);
				brimstone.Replace(reader, false);
				return brimstone;
			}

			// Token: 0x06002712 RID: 10002 RVA: 0x00051F88 File Offset: 0x00050188
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002713 RID: 10003 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002714 RID: 10004 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002715 RID: 10005 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002716 RID: 10006 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002717 RID: 10007 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002718 RID: 10008 RVA: 0x00051FA0 File Offset: 0x000501A0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Brimstone>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Brimstone> e = new FieldUpdateEventArgs<TValue, StatusCode.Brimstone>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000349 RID: 841
		public sealed class AttackedWeak : IState
		{
			// Token: 0x1700093D RID: 2365
			// (get) Token: 0x06002719 RID: 10009 RVA: 0x00051FC9 File Offset: 0x000501C9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600271A RID: 10010 RVA: 0x00051FD1 File Offset: 0x000501D1
			internal AttackedWeak(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600271B RID: 10011 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600271C RID: 10012 RVA: 0x00051FE9 File Offset: 0x000501E9
			internal static StatusCode.AttackedWeak Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AttackedWeak attackedWeak = new StatusCode.AttackedWeak(path);
				attackedWeak.Replace(reader, false);
				return attackedWeak;
			}

			// Token: 0x0600271D RID: 10013 RVA: 0x00051FFC File Offset: 0x000501FC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600271E RID: 10014 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600271F RID: 10015 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002720 RID: 10016 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002721 RID: 10017 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002722 RID: 10018 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002723 RID: 10019 RVA: 0x00052014 File Offset: 0x00050214
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AttackedWeak>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AttackedWeak> e = new FieldUpdateEventArgs<TValue, StatusCode.AttackedWeak>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200034A RID: 842
		public sealed class CursedDollShield : IState
		{
			// Token: 0x1700093E RID: 2366
			// (get) Token: 0x06002724 RID: 10020 RVA: 0x0005203D File Offset: 0x0005023D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002725 RID: 10021 RVA: 0x00052045 File Offset: 0x00050245
			internal CursedDollShield(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002726 RID: 10022 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002727 RID: 10023 RVA: 0x0005205D File Offset: 0x0005025D
			internal static StatusCode.CursedDollShield Deserialize(IReader reader, Path path = null)
			{
				StatusCode.CursedDollShield cursedDollShield = new StatusCode.CursedDollShield(path);
				cursedDollShield.Replace(reader, false);
				return cursedDollShield;
			}

			// Token: 0x06002728 RID: 10024 RVA: 0x00052070 File Offset: 0x00050270
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002729 RID: 10025 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600272A RID: 10026 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600272B RID: 10027 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600272C RID: 10028 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600272D RID: 10029 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600272E RID: 10030 RVA: 0x00052088 File Offset: 0x00050288
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.CursedDollShield>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.CursedDollShield> e = new FieldUpdateEventArgs<TValue, StatusCode.CursedDollShield>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200034B RID: 843
		public sealed class TetrixDamageBoost : IState
		{
			// Token: 0x1700093F RID: 2367
			// (get) Token: 0x0600272F RID: 10031 RVA: 0x000520B1 File Offset: 0x000502B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002730 RID: 10032 RVA: 0x000520B9 File Offset: 0x000502B9
			internal TetrixDamageBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002731 RID: 10033 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002732 RID: 10034 RVA: 0x000520D1 File Offset: 0x000502D1
			internal static StatusCode.TetrixDamageBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.TetrixDamageBoost tetrixDamageBoost = new StatusCode.TetrixDamageBoost(path);
				tetrixDamageBoost.Replace(reader, false);
				return tetrixDamageBoost;
			}

			// Token: 0x06002733 RID: 10035 RVA: 0x000520E4 File Offset: 0x000502E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002734 RID: 10036 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002735 RID: 10037 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002736 RID: 10038 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002737 RID: 10039 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002738 RID: 10040 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002739 RID: 10041 RVA: 0x000520FC File Offset: 0x000502FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.TetrixDamageBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.TetrixDamageBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.TetrixDamageBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200034C RID: 844
		public sealed class Leaf : IState
		{
			// Token: 0x17000940 RID: 2368
			// (get) Token: 0x0600273A RID: 10042 RVA: 0x00052125 File Offset: 0x00050325
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600273B RID: 10043 RVA: 0x0005212D File Offset: 0x0005032D
			internal Leaf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600273C RID: 10044 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600273D RID: 10045 RVA: 0x00052145 File Offset: 0x00050345
			internal static StatusCode.Leaf Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Leaf leaf = new StatusCode.Leaf(path);
				leaf.Replace(reader, false);
				return leaf;
			}

			// Token: 0x0600273E RID: 10046 RVA: 0x00052158 File Offset: 0x00050358
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600273F RID: 10047 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002740 RID: 10048 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002741 RID: 10049 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002742 RID: 10050 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002743 RID: 10051 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002744 RID: 10052 RVA: 0x00052170 File Offset: 0x00050370
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Leaf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Leaf> e = new FieldUpdateEventArgs<TValue, StatusCode.Leaf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200034D RID: 845
		public sealed class SummonHpBoost : IState
		{
			// Token: 0x17000941 RID: 2369
			// (get) Token: 0x06002745 RID: 10053 RVA: 0x00052199 File Offset: 0x00050399
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002746 RID: 10054 RVA: 0x000521A1 File Offset: 0x000503A1
			internal SummonHpBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002747 RID: 10055 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002748 RID: 10056 RVA: 0x000521B9 File Offset: 0x000503B9
			internal static StatusCode.SummonHpBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.SummonHpBoost summonHpBoost = new StatusCode.SummonHpBoost(path);
				summonHpBoost.Replace(reader, false);
				return summonHpBoost;
			}

			// Token: 0x06002749 RID: 10057 RVA: 0x000521CC File Offset: 0x000503CC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600274A RID: 10058 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600274B RID: 10059 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600274C RID: 10060 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600274D RID: 10061 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600274E RID: 10062 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600274F RID: 10063 RVA: 0x000521E4 File Offset: 0x000503E4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.SummonHpBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.SummonHpBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.SummonHpBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200034E RID: 846
		public sealed class DamageFromSummon : IState
		{
			// Token: 0x17000942 RID: 2370
			// (get) Token: 0x06002750 RID: 10064 RVA: 0x0005220D File Offset: 0x0005040D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002751 RID: 10065 RVA: 0x00052215 File Offset: 0x00050415
			internal DamageFromSummon(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002752 RID: 10066 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002753 RID: 10067 RVA: 0x0005222D File Offset: 0x0005042D
			internal static StatusCode.DamageFromSummon Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageFromSummon damageFromSummon = new StatusCode.DamageFromSummon(path);
				damageFromSummon.Replace(reader, false);
				return damageFromSummon;
			}

			// Token: 0x06002754 RID: 10068 RVA: 0x00052240 File Offset: 0x00050440
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002755 RID: 10069 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002756 RID: 10070 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002757 RID: 10071 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002758 RID: 10072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002759 RID: 10073 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600275A RID: 10074 RVA: 0x00052258 File Offset: 0x00050458
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageFromSummon>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageFromSummon> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageFromSummon>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200034F RID: 847
		public sealed class HpRecover : IState
		{
			// Token: 0x17000943 RID: 2371
			// (get) Token: 0x0600275B RID: 10075 RVA: 0x00052281 File Offset: 0x00050481
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600275C RID: 10076 RVA: 0x00052289 File Offset: 0x00050489
			internal HpRecover(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600275D RID: 10077 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600275E RID: 10078 RVA: 0x000522A1 File Offset: 0x000504A1
			internal static StatusCode.HpRecover Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HpRecover hpRecover = new StatusCode.HpRecover(path);
				hpRecover.Replace(reader, false);
				return hpRecover;
			}

			// Token: 0x0600275F RID: 10079 RVA: 0x000522B4 File Offset: 0x000504B4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002760 RID: 10080 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002761 RID: 10081 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002762 RID: 10082 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002763 RID: 10083 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002764 RID: 10084 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002765 RID: 10085 RVA: 0x000522CC File Offset: 0x000504CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HpRecover>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HpRecover> e = new FieldUpdateEventArgs<TValue, StatusCode.HpRecover>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000350 RID: 848
		public sealed class AttackClassBonus : IState
		{
			// Token: 0x17000944 RID: 2372
			// (get) Token: 0x06002766 RID: 10086 RVA: 0x000522F5 File Offset: 0x000504F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002767 RID: 10087 RVA: 0x000522FD File Offset: 0x000504FD
			internal AttackClassBonus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002768 RID: 10088 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002769 RID: 10089 RVA: 0x00052315 File Offset: 0x00050515
			internal static StatusCode.AttackClassBonus Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AttackClassBonus attackClassBonus = new StatusCode.AttackClassBonus(path);
				attackClassBonus.Replace(reader, false);
				return attackClassBonus;
			}

			// Token: 0x0600276A RID: 10090 RVA: 0x00052328 File Offset: 0x00050528
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600276B RID: 10091 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600276C RID: 10092 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600276D RID: 10093 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600276E RID: 10094 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600276F RID: 10095 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002770 RID: 10096 RVA: 0x00052340 File Offset: 0x00050540
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AttackClassBonus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AttackClassBonus> e = new FieldUpdateEventArgs<TValue, StatusCode.AttackClassBonus>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000351 RID: 849
		public sealed class ShieldClassBonus : IState
		{
			// Token: 0x17000945 RID: 2373
			// (get) Token: 0x06002771 RID: 10097 RVA: 0x00052369 File Offset: 0x00050569
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002772 RID: 10098 RVA: 0x00052371 File Offset: 0x00050571
			internal ShieldClassBonus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002773 RID: 10099 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002774 RID: 10100 RVA: 0x00052389 File Offset: 0x00050589
			internal static StatusCode.ShieldClassBonus Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldClassBonus shieldClassBonus = new StatusCode.ShieldClassBonus(path);
				shieldClassBonus.Replace(reader, false);
				return shieldClassBonus;
			}

			// Token: 0x06002775 RID: 10101 RVA: 0x0005239C File Offset: 0x0005059C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002776 RID: 10102 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002777 RID: 10103 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002778 RID: 10104 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002779 RID: 10105 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600277A RID: 10106 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600277B RID: 10107 RVA: 0x000523B4 File Offset: 0x000505B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldClassBonus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldClassBonus> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldClassBonus>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000352 RID: 850
		public sealed class HealClassBonus : IState
		{
			// Token: 0x17000946 RID: 2374
			// (get) Token: 0x0600277C RID: 10108 RVA: 0x000523DD File Offset: 0x000505DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600277D RID: 10109 RVA: 0x000523E5 File Offset: 0x000505E5
			internal HealClassBonus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600277E RID: 10110 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600277F RID: 10111 RVA: 0x000523FD File Offset: 0x000505FD
			internal static StatusCode.HealClassBonus Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HealClassBonus healClassBonus = new StatusCode.HealClassBonus(path);
				healClassBonus.Replace(reader, false);
				return healClassBonus;
			}

			// Token: 0x06002780 RID: 10112 RVA: 0x00052410 File Offset: 0x00050610
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002781 RID: 10113 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002782 RID: 10114 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002783 RID: 10115 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002784 RID: 10116 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002785 RID: 10117 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002786 RID: 10118 RVA: 0x00052428 File Offset: 0x00050628
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HealClassBonus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HealClassBonus> e = new FieldUpdateEventArgs<TValue, StatusCode.HealClassBonus>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000353 RID: 851
		public sealed class RuneAquaticOffensive1 : IState
		{
			// Token: 0x17000947 RID: 2375
			// (get) Token: 0x06002787 RID: 10119 RVA: 0x00052451 File Offset: 0x00050651
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002788 RID: 10120 RVA: 0x00052459 File Offset: 0x00050659
			internal RuneAquaticOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002789 RID: 10121 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600278A RID: 10122 RVA: 0x00052471 File Offset: 0x00050671
			internal static StatusCode.RuneAquaticOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneAquaticOffensive1 runeAquaticOffensive = new StatusCode.RuneAquaticOffensive1(path);
				runeAquaticOffensive.Replace(reader, false);
				return runeAquaticOffensive;
			}

			// Token: 0x0600278B RID: 10123 RVA: 0x00052484 File Offset: 0x00050684
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600278C RID: 10124 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600278D RID: 10125 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600278E RID: 10126 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600278F RID: 10127 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002790 RID: 10128 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002791 RID: 10129 RVA: 0x0005249C File Offset: 0x0005069C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneAquaticOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneAquaticOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneAquaticOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000354 RID: 852
		public sealed class RuneAquaticDefensive1 : IState
		{
			// Token: 0x17000948 RID: 2376
			// (get) Token: 0x06002792 RID: 10130 RVA: 0x000524C5 File Offset: 0x000506C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002793 RID: 10131 RVA: 0x000524CD File Offset: 0x000506CD
			internal RuneAquaticDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002794 RID: 10132 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002795 RID: 10133 RVA: 0x000524E5 File Offset: 0x000506E5
			internal static StatusCode.RuneAquaticDefensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneAquaticDefensive1 runeAquaticDefensive = new StatusCode.RuneAquaticDefensive1(path);
				runeAquaticDefensive.Replace(reader, false);
				return runeAquaticDefensive;
			}

			// Token: 0x06002796 RID: 10134 RVA: 0x000524F8 File Offset: 0x000506F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002797 RID: 10135 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002798 RID: 10136 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002799 RID: 10137 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600279A RID: 10138 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600279B RID: 10139 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600279C RID: 10140 RVA: 0x00052510 File Offset: 0x00050710
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneAquaticDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneAquaticDefensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneAquaticDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000355 RID: 853
		public sealed class RuneAquaticHybrid1 : IState
		{
			// Token: 0x17000949 RID: 2377
			// (get) Token: 0x0600279D RID: 10141 RVA: 0x00052539 File Offset: 0x00050739
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600279E RID: 10142 RVA: 0x00052541 File Offset: 0x00050741
			internal RuneAquaticHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600279F RID: 10143 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060027A0 RID: 10144 RVA: 0x00052559 File Offset: 0x00050759
			internal static StatusCode.RuneAquaticHybrid1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneAquaticHybrid1 runeAquaticHybrid = new StatusCode.RuneAquaticHybrid1(path);
				runeAquaticHybrid.Replace(reader, false);
				return runeAquaticHybrid;
			}

			// Token: 0x060027A1 RID: 10145 RVA: 0x0005256C File Offset: 0x0005076C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060027A2 RID: 10146 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060027A3 RID: 10147 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060027A4 RID: 10148 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027A5 RID: 10149 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027A6 RID: 10150 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027A7 RID: 10151 RVA: 0x00052584 File Offset: 0x00050784
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneAquaticHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneAquaticHybrid1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneAquaticHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000356 RID: 854
		public sealed class RuneBeastOffensive1 : IState
		{
			// Token: 0x1700094A RID: 2378
			// (get) Token: 0x060027A8 RID: 10152 RVA: 0x000525AD File Offset: 0x000507AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060027A9 RID: 10153 RVA: 0x000525B5 File Offset: 0x000507B5
			internal RuneBeastOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060027AA RID: 10154 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060027AB RID: 10155 RVA: 0x000525CD File Offset: 0x000507CD
			internal static StatusCode.RuneBeastOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBeastOffensive1 runeBeastOffensive = new StatusCode.RuneBeastOffensive1(path);
				runeBeastOffensive.Replace(reader, false);
				return runeBeastOffensive;
			}

			// Token: 0x060027AC RID: 10156 RVA: 0x000525E0 File Offset: 0x000507E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060027AD RID: 10157 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060027AE RID: 10158 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060027AF RID: 10159 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027B0 RID: 10160 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027B1 RID: 10161 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027B2 RID: 10162 RVA: 0x000525F8 File Offset: 0x000507F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBeastOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBeastOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBeastOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000357 RID: 855
		public sealed class RuneBeastDefensive1 : IState
		{
			// Token: 0x1700094B RID: 2379
			// (get) Token: 0x060027B3 RID: 10163 RVA: 0x00052621 File Offset: 0x00050821
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060027B4 RID: 10164 RVA: 0x00052629 File Offset: 0x00050829
			internal RuneBeastDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060027B5 RID: 10165 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060027B6 RID: 10166 RVA: 0x00052641 File Offset: 0x00050841
			internal static StatusCode.RuneBeastDefensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBeastDefensive1 runeBeastDefensive = new StatusCode.RuneBeastDefensive1(path);
				runeBeastDefensive.Replace(reader, false);
				return runeBeastDefensive;
			}

			// Token: 0x060027B7 RID: 10167 RVA: 0x00052654 File Offset: 0x00050854
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060027B8 RID: 10168 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060027B9 RID: 10169 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060027BA RID: 10170 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027BB RID: 10171 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027BC RID: 10172 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027BD RID: 10173 RVA: 0x0005266C File Offset: 0x0005086C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBeastDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBeastDefensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBeastDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000358 RID: 856
		public sealed class RuneBeastUtility1 : IState
		{
			// Token: 0x1700094C RID: 2380
			// (get) Token: 0x060027BE RID: 10174 RVA: 0x00052695 File Offset: 0x00050895
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060027BF RID: 10175 RVA: 0x0005269D File Offset: 0x0005089D
			internal RuneBeastUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060027C0 RID: 10176 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060027C1 RID: 10177 RVA: 0x000526B5 File Offset: 0x000508B5
			internal static StatusCode.RuneBeastUtility1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBeastUtility1 runeBeastUtility = new StatusCode.RuneBeastUtility1(path);
				runeBeastUtility.Replace(reader, false);
				return runeBeastUtility;
			}

			// Token: 0x060027C2 RID: 10178 RVA: 0x000526C8 File Offset: 0x000508C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060027C3 RID: 10179 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060027C4 RID: 10180 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060027C5 RID: 10181 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027C6 RID: 10182 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027C7 RID: 10183 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027C8 RID: 10184 RVA: 0x000526E0 File Offset: 0x000508E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBeastUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBeastUtility1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBeastUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000359 RID: 857
		public sealed class RuneBeastHybrid1 : IState
		{
			// Token: 0x1700094D RID: 2381
			// (get) Token: 0x060027C9 RID: 10185 RVA: 0x00052709 File Offset: 0x00050909
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060027CA RID: 10186 RVA: 0x00052711 File Offset: 0x00050911
			internal RuneBeastHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060027CB RID: 10187 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060027CC RID: 10188 RVA: 0x00052729 File Offset: 0x00050929
			internal static StatusCode.RuneBeastHybrid1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBeastHybrid1 runeBeastHybrid = new StatusCode.RuneBeastHybrid1(path);
				runeBeastHybrid.Replace(reader, false);
				return runeBeastHybrid;
			}

			// Token: 0x060027CD RID: 10189 RVA: 0x0005273C File Offset: 0x0005093C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060027CE RID: 10190 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060027CF RID: 10191 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060027D0 RID: 10192 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027D1 RID: 10193 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027D2 RID: 10194 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027D3 RID: 10195 RVA: 0x00052754 File Offset: 0x00050954
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBeastHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBeastHybrid1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBeastHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200035A RID: 858
		public sealed class RunePlantOffensive1 : IState
		{
			// Token: 0x1700094E RID: 2382
			// (get) Token: 0x060027D4 RID: 10196 RVA: 0x0005277D File Offset: 0x0005097D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060027D5 RID: 10197 RVA: 0x00052785 File Offset: 0x00050985
			internal RunePlantOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060027D6 RID: 10198 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060027D7 RID: 10199 RVA: 0x0005279D File Offset: 0x0005099D
			internal static StatusCode.RunePlantOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RunePlantOffensive1 runePlantOffensive = new StatusCode.RunePlantOffensive1(path);
				runePlantOffensive.Replace(reader, false);
				return runePlantOffensive;
			}

			// Token: 0x060027D8 RID: 10200 RVA: 0x000527B0 File Offset: 0x000509B0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060027D9 RID: 10201 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060027DA RID: 10202 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060027DB RID: 10203 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027DC RID: 10204 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027DD RID: 10205 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027DE RID: 10206 RVA: 0x000527C8 File Offset: 0x000509C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RunePlantOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RunePlantOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RunePlantOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200035B RID: 859
		public sealed class RunePlantDefensive1 : IState
		{
			// Token: 0x1700094F RID: 2383
			// (get) Token: 0x060027DF RID: 10207 RVA: 0x000527F1 File Offset: 0x000509F1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060027E0 RID: 10208 RVA: 0x000527F9 File Offset: 0x000509F9
			internal RunePlantDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060027E1 RID: 10209 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060027E2 RID: 10210 RVA: 0x00052811 File Offset: 0x00050A11
			internal static StatusCode.RunePlantDefensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RunePlantDefensive1 runePlantDefensive = new StatusCode.RunePlantDefensive1(path);
				runePlantDefensive.Replace(reader, false);
				return runePlantDefensive;
			}

			// Token: 0x060027E3 RID: 10211 RVA: 0x00052824 File Offset: 0x00050A24
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060027E4 RID: 10212 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060027E5 RID: 10213 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060027E6 RID: 10214 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027E7 RID: 10215 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027E8 RID: 10216 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027E9 RID: 10217 RVA: 0x0005283C File Offset: 0x00050A3C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RunePlantDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RunePlantDefensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RunePlantDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200035C RID: 860
		public sealed class RuneNeutralOffensive1 : IState
		{
			// Token: 0x17000950 RID: 2384
			// (get) Token: 0x060027EA RID: 10218 RVA: 0x00052865 File Offset: 0x00050A65
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060027EB RID: 10219 RVA: 0x0005286D File Offset: 0x00050A6D
			internal RuneNeutralOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060027EC RID: 10220 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060027ED RID: 10221 RVA: 0x00052885 File Offset: 0x00050A85
			internal static StatusCode.RuneNeutralOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneNeutralOffensive1 runeNeutralOffensive = new StatusCode.RuneNeutralOffensive1(path);
				runeNeutralOffensive.Replace(reader, false);
				return runeNeutralOffensive;
			}

			// Token: 0x060027EE RID: 10222 RVA: 0x00052898 File Offset: 0x00050A98
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060027EF RID: 10223 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060027F0 RID: 10224 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060027F1 RID: 10225 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027F2 RID: 10226 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027F3 RID: 10227 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027F4 RID: 10228 RVA: 0x000528B0 File Offset: 0x00050AB0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneNeutralOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneNeutralOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneNeutralOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200035D RID: 861
		public sealed class EnergyBoost : IState
		{
			// Token: 0x17000951 RID: 2385
			// (get) Token: 0x060027F5 RID: 10229 RVA: 0x000528D9 File Offset: 0x00050AD9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060027F6 RID: 10230 RVA: 0x000528E1 File Offset: 0x00050AE1
			internal EnergyBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060027F7 RID: 10231 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060027F8 RID: 10232 RVA: 0x000528F9 File Offset: 0x00050AF9
			internal static StatusCode.EnergyBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.EnergyBoost energyBoost = new StatusCode.EnergyBoost(path);
				energyBoost.Replace(reader, false);
				return energyBoost;
			}

			// Token: 0x060027F9 RID: 10233 RVA: 0x0005290C File Offset: 0x00050B0C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060027FA RID: 10234 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060027FB RID: 10235 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060027FC RID: 10236 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027FD RID: 10237 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027FE RID: 10238 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060027FF RID: 10239 RVA: 0x00052924 File Offset: 0x00050B24
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.EnergyBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.EnergyBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.EnergyBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200035E RID: 862
		public sealed class RunePlantUtility1 : IState
		{
			// Token: 0x17000952 RID: 2386
			// (get) Token: 0x06002800 RID: 10240 RVA: 0x0005294D File Offset: 0x00050B4D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002801 RID: 10241 RVA: 0x00052955 File Offset: 0x00050B55
			internal RunePlantUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002802 RID: 10242 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002803 RID: 10243 RVA: 0x0005296D File Offset: 0x00050B6D
			internal static StatusCode.RunePlantUtility1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RunePlantUtility1 runePlantUtility = new StatusCode.RunePlantUtility1(path);
				runePlantUtility.Replace(reader, false);
				return runePlantUtility;
			}

			// Token: 0x06002804 RID: 10244 RVA: 0x00052980 File Offset: 0x00050B80
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002805 RID: 10245 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002806 RID: 10246 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002807 RID: 10247 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002808 RID: 10248 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002809 RID: 10249 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600280A RID: 10250 RVA: 0x00052998 File Offset: 0x00050B98
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RunePlantUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RunePlantUtility1> e = new FieldUpdateEventArgs<TValue, StatusCode.RunePlantUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200035F RID: 863
		public sealed class HealingIncrement : IState
		{
			// Token: 0x17000953 RID: 2387
			// (get) Token: 0x0600280B RID: 10251 RVA: 0x000529C1 File Offset: 0x00050BC1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600280C RID: 10252 RVA: 0x000529C9 File Offset: 0x00050BC9
			internal HealingIncrement(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600280D RID: 10253 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600280E RID: 10254 RVA: 0x000529E1 File Offset: 0x00050BE1
			internal static StatusCode.HealingIncrement Deserialize(IReader reader, Path path = null)
			{
				StatusCode.HealingIncrement healingIncrement = new StatusCode.HealingIncrement(path);
				healingIncrement.Replace(reader, false);
				return healingIncrement;
			}

			// Token: 0x0600280F RID: 10255 RVA: 0x000529F4 File Offset: 0x00050BF4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002810 RID: 10256 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002811 RID: 10257 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002812 RID: 10258 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002813 RID: 10259 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002814 RID: 10260 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002815 RID: 10261 RVA: 0x00052A0C File Offset: 0x00050C0C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.HealingIncrement>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.HealingIncrement> e = new FieldUpdateEventArgs<TValue, StatusCode.HealingIncrement>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000360 RID: 864
		public sealed class RuneBirdDefensive1 : IState
		{
			// Token: 0x17000954 RID: 2388
			// (get) Token: 0x06002816 RID: 10262 RVA: 0x00052A35 File Offset: 0x00050C35
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002817 RID: 10263 RVA: 0x00052A3D File Offset: 0x00050C3D
			internal RuneBirdDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002818 RID: 10264 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002819 RID: 10265 RVA: 0x00052A55 File Offset: 0x00050C55
			internal static StatusCode.RuneBirdDefensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBirdDefensive1 runeBirdDefensive = new StatusCode.RuneBirdDefensive1(path);
				runeBirdDefensive.Replace(reader, false);
				return runeBirdDefensive;
			}

			// Token: 0x0600281A RID: 10266 RVA: 0x00052A68 File Offset: 0x00050C68
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600281B RID: 10267 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600281C RID: 10268 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600281D RID: 10269 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600281E RID: 10270 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600281F RID: 10271 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002820 RID: 10272 RVA: 0x00052A80 File Offset: 0x00050C80
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBirdDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBirdDefensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBirdDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000361 RID: 865
		public sealed class RuneBirdHybrid1 : IState
		{
			// Token: 0x17000955 RID: 2389
			// (get) Token: 0x06002821 RID: 10273 RVA: 0x00052AA9 File Offset: 0x00050CA9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002822 RID: 10274 RVA: 0x00052AB1 File Offset: 0x00050CB1
			internal RuneBirdHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002823 RID: 10275 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002824 RID: 10276 RVA: 0x00052AC9 File Offset: 0x00050CC9
			internal static StatusCode.RuneBirdHybrid1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBirdHybrid1 runeBirdHybrid = new StatusCode.RuneBirdHybrid1(path);
				runeBirdHybrid.Replace(reader, false);
				return runeBirdHybrid;
			}

			// Token: 0x06002825 RID: 10277 RVA: 0x00052ADC File Offset: 0x00050CDC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002826 RID: 10278 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002827 RID: 10279 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002828 RID: 10280 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002829 RID: 10281 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600282A RID: 10282 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600282B RID: 10283 RVA: 0x00052AF4 File Offset: 0x00050CF4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBirdHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBirdHybrid1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBirdHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000362 RID: 866
		public sealed class Feather : IState
		{
			// Token: 0x17000956 RID: 2390
			// (get) Token: 0x0600282C RID: 10284 RVA: 0x00052B1D File Offset: 0x00050D1D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600282D RID: 10285 RVA: 0x00052B25 File Offset: 0x00050D25
			internal Feather(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600282E RID: 10286 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600282F RID: 10287 RVA: 0x00052B3D File Offset: 0x00050D3D
			internal static StatusCode.Feather Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Feather feather = new StatusCode.Feather(path);
				feather.Replace(reader, false);
				return feather;
			}

			// Token: 0x06002830 RID: 10288 RVA: 0x00052B50 File Offset: 0x00050D50
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002831 RID: 10289 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002832 RID: 10290 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002833 RID: 10291 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002834 RID: 10292 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002835 RID: 10293 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002836 RID: 10294 RVA: 0x00052B68 File Offset: 0x00050D68
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Feather>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Feather> e = new FieldUpdateEventArgs<TValue, StatusCode.Feather>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000363 RID: 867
		public sealed class RuneBirdOffensive1 : IState
		{
			// Token: 0x17000957 RID: 2391
			// (get) Token: 0x06002837 RID: 10295 RVA: 0x00052B91 File Offset: 0x00050D91
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002838 RID: 10296 RVA: 0x00052B99 File Offset: 0x00050D99
			internal RuneBirdOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002839 RID: 10297 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600283A RID: 10298 RVA: 0x00052BB1 File Offset: 0x00050DB1
			internal static StatusCode.RuneBirdOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBirdOffensive1 runeBirdOffensive = new StatusCode.RuneBirdOffensive1(path);
				runeBirdOffensive.Replace(reader, false);
				return runeBirdOffensive;
			}

			// Token: 0x0600283B RID: 10299 RVA: 0x00052BC4 File Offset: 0x00050DC4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600283C RID: 10300 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600283D RID: 10301 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600283E RID: 10302 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600283F RID: 10303 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002840 RID: 10304 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002841 RID: 10305 RVA: 0x00052BDC File Offset: 0x00050DDC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBirdOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBirdOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBirdOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000364 RID: 868
		public sealed class RuneBirdUtility1 : IState
		{
			// Token: 0x17000958 RID: 2392
			// (get) Token: 0x06002842 RID: 10306 RVA: 0x00052C05 File Offset: 0x00050E05
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002843 RID: 10307 RVA: 0x00052C0D File Offset: 0x00050E0D
			internal RuneBirdUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002844 RID: 10308 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002845 RID: 10309 RVA: 0x00052C25 File Offset: 0x00050E25
			internal static StatusCode.RuneBirdUtility1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBirdUtility1 runeBirdUtility = new StatusCode.RuneBirdUtility1(path);
				runeBirdUtility.Replace(reader, false);
				return runeBirdUtility;
			}

			// Token: 0x06002846 RID: 10310 RVA: 0x00052C38 File Offset: 0x00050E38
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002847 RID: 10311 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002848 RID: 10312 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002849 RID: 10313 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600284A RID: 10314 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600284B RID: 10315 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600284C RID: 10316 RVA: 0x00052C50 File Offset: 0x00050E50
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBirdUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBirdUtility1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBirdUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000365 RID: 869
		public sealed class RuneBugOffensive1 : IState
		{
			// Token: 0x17000959 RID: 2393
			// (get) Token: 0x0600284D RID: 10317 RVA: 0x00052C79 File Offset: 0x00050E79
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600284E RID: 10318 RVA: 0x00052C81 File Offset: 0x00050E81
			internal RuneBugOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600284F RID: 10319 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002850 RID: 10320 RVA: 0x00052C99 File Offset: 0x00050E99
			internal static StatusCode.RuneBugOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBugOffensive1 runeBugOffensive = new StatusCode.RuneBugOffensive1(path);
				runeBugOffensive.Replace(reader, false);
				return runeBugOffensive;
			}

			// Token: 0x06002851 RID: 10321 RVA: 0x00052CAC File Offset: 0x00050EAC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002852 RID: 10322 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002853 RID: 10323 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002854 RID: 10324 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002855 RID: 10325 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002856 RID: 10326 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002857 RID: 10327 RVA: 0x00052CC4 File Offset: 0x00050EC4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBugOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBugOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBugOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000366 RID: 870
		public sealed class RuneBugDefensive1 : IState
		{
			// Token: 0x1700095A RID: 2394
			// (get) Token: 0x06002858 RID: 10328 RVA: 0x00052CED File Offset: 0x00050EED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002859 RID: 10329 RVA: 0x00052CF5 File Offset: 0x00050EF5
			internal RuneBugDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600285A RID: 10330 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600285B RID: 10331 RVA: 0x00052D0D File Offset: 0x00050F0D
			internal static StatusCode.RuneBugDefensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBugDefensive1 runeBugDefensive = new StatusCode.RuneBugDefensive1(path);
				runeBugDefensive.Replace(reader, false);
				return runeBugDefensive;
			}

			// Token: 0x0600285C RID: 10332 RVA: 0x00052D20 File Offset: 0x00050F20
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600285D RID: 10333 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600285E RID: 10334 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600285F RID: 10335 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002860 RID: 10336 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002861 RID: 10337 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002862 RID: 10338 RVA: 0x00052D38 File Offset: 0x00050F38
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBugDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBugDefensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBugDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000367 RID: 871
		public sealed class RuneBugHybrid1 : IState
		{
			// Token: 0x1700095B RID: 2395
			// (get) Token: 0x06002863 RID: 10339 RVA: 0x00052D61 File Offset: 0x00050F61
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002864 RID: 10340 RVA: 0x00052D69 File Offset: 0x00050F69
			internal RuneBugHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002865 RID: 10341 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002866 RID: 10342 RVA: 0x00052D81 File Offset: 0x00050F81
			internal static StatusCode.RuneBugHybrid1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBugHybrid1 runeBugHybrid = new StatusCode.RuneBugHybrid1(path);
				runeBugHybrid.Replace(reader, false);
				return runeBugHybrid;
			}

			// Token: 0x06002867 RID: 10343 RVA: 0x00052D94 File Offset: 0x00050F94
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002868 RID: 10344 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002869 RID: 10345 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600286A RID: 10346 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600286B RID: 10347 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600286C RID: 10348 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600286D RID: 10349 RVA: 0x00052DAC File Offset: 0x00050FAC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBugHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBugHybrid1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBugHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000368 RID: 872
		public sealed class RuneBugUtility1 : IState
		{
			// Token: 0x1700095C RID: 2396
			// (get) Token: 0x0600286E RID: 10350 RVA: 0x00052DD5 File Offset: 0x00050FD5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600286F RID: 10351 RVA: 0x00052DDD File Offset: 0x00050FDD
			internal RuneBugUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002870 RID: 10352 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002871 RID: 10353 RVA: 0x00052DF5 File Offset: 0x00050FF5
			internal static StatusCode.RuneBugUtility1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneBugUtility1 runeBugUtility = new StatusCode.RuneBugUtility1(path);
				runeBugUtility.Replace(reader, false);
				return runeBugUtility;
			}

			// Token: 0x06002872 RID: 10354 RVA: 0x00052E08 File Offset: 0x00051008
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002873 RID: 10355 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002874 RID: 10356 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002875 RID: 10357 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002876 RID: 10358 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002877 RID: 10359 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002878 RID: 10360 RVA: 0x00052E20 File Offset: 0x00051020
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneBugUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneBugUtility1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneBugUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000369 RID: 873
		public sealed class RuneReptileOffensive1 : IState
		{
			// Token: 0x1700095D RID: 2397
			// (get) Token: 0x06002879 RID: 10361 RVA: 0x00052E49 File Offset: 0x00051049
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600287A RID: 10362 RVA: 0x00052E51 File Offset: 0x00051051
			internal RuneReptileOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600287B RID: 10363 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600287C RID: 10364 RVA: 0x00052E69 File Offset: 0x00051069
			internal static StatusCode.RuneReptileOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneReptileOffensive1 runeReptileOffensive = new StatusCode.RuneReptileOffensive1(path);
				runeReptileOffensive.Replace(reader, false);
				return runeReptileOffensive;
			}

			// Token: 0x0600287D RID: 10365 RVA: 0x00052E7C File Offset: 0x0005107C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600287E RID: 10366 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600287F RID: 10367 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002880 RID: 10368 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002881 RID: 10369 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002882 RID: 10370 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002883 RID: 10371 RVA: 0x00052E94 File Offset: 0x00051094
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneReptileOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneReptileOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneReptileOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200036A RID: 874
		public sealed class RuneReptileDefensive1 : IState
		{
			// Token: 0x1700095E RID: 2398
			// (get) Token: 0x06002884 RID: 10372 RVA: 0x00052EBD File Offset: 0x000510BD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002885 RID: 10373 RVA: 0x00052EC5 File Offset: 0x000510C5
			internal RuneReptileDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002886 RID: 10374 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002887 RID: 10375 RVA: 0x00052EDD File Offset: 0x000510DD
			internal static StatusCode.RuneReptileDefensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneReptileDefensive1 runeReptileDefensive = new StatusCode.RuneReptileDefensive1(path);
				runeReptileDefensive.Replace(reader, false);
				return runeReptileDefensive;
			}

			// Token: 0x06002888 RID: 10376 RVA: 0x00052EF0 File Offset: 0x000510F0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002889 RID: 10377 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600288A RID: 10378 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600288B RID: 10379 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600288C RID: 10380 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600288D RID: 10381 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600288E RID: 10382 RVA: 0x00052F08 File Offset: 0x00051108
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneReptileDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneReptileDefensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneReptileDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200036B RID: 875
		public sealed class RuneReptileHybrid1 : IState
		{
			// Token: 0x1700095F RID: 2399
			// (get) Token: 0x0600288F RID: 10383 RVA: 0x00052F31 File Offset: 0x00051131
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002890 RID: 10384 RVA: 0x00052F39 File Offset: 0x00051139
			internal RuneReptileHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002891 RID: 10385 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002892 RID: 10386 RVA: 0x00052F51 File Offset: 0x00051151
			internal static StatusCode.RuneReptileHybrid1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneReptileHybrid1 runeReptileHybrid = new StatusCode.RuneReptileHybrid1(path);
				runeReptileHybrid.Replace(reader, false);
				return runeReptileHybrid;
			}

			// Token: 0x06002893 RID: 10387 RVA: 0x00052F64 File Offset: 0x00051164
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002894 RID: 10388 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002895 RID: 10389 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002896 RID: 10390 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002897 RID: 10391 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002898 RID: 10392 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002899 RID: 10393 RVA: 0x00052F7C File Offset: 0x0005117C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneReptileHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneReptileHybrid1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneReptileHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200036C RID: 876
		public sealed class RuneReptileUtility1 : IState
		{
			// Token: 0x17000960 RID: 2400
			// (get) Token: 0x0600289A RID: 10394 RVA: 0x00052FA5 File Offset: 0x000511A5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600289B RID: 10395 RVA: 0x00052FAD File Offset: 0x000511AD
			internal RuneReptileUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600289C RID: 10396 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600289D RID: 10397 RVA: 0x00052FC5 File Offset: 0x000511C5
			internal static StatusCode.RuneReptileUtility1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneReptileUtility1 runeReptileUtility = new StatusCode.RuneReptileUtility1(path);
				runeReptileUtility.Replace(reader, false);
				return runeReptileUtility;
			}

			// Token: 0x0600289E RID: 10398 RVA: 0x00052FD8 File Offset: 0x000511D8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600289F RID: 10399 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060028A0 RID: 10400 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060028A1 RID: 10401 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028A2 RID: 10402 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028A3 RID: 10403 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028A4 RID: 10404 RVA: 0x00052FF0 File Offset: 0x000511F0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneReptileUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneReptileUtility1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneReptileUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200036D RID: 877
		public sealed class RuneMechOffensive1 : IState
		{
			// Token: 0x17000961 RID: 2401
			// (get) Token: 0x060028A5 RID: 10405 RVA: 0x00053019 File Offset: 0x00051219
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060028A6 RID: 10406 RVA: 0x00053021 File Offset: 0x00051221
			internal RuneMechOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060028A7 RID: 10407 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060028A8 RID: 10408 RVA: 0x00053039 File Offset: 0x00051239
			internal static StatusCode.RuneMechOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneMechOffensive1 runeMechOffensive = new StatusCode.RuneMechOffensive1(path);
				runeMechOffensive.Replace(reader, false);
				return runeMechOffensive;
			}

			// Token: 0x060028A9 RID: 10409 RVA: 0x0005304C File Offset: 0x0005124C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060028AA RID: 10410 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060028AB RID: 10411 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060028AC RID: 10412 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028AD RID: 10413 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028AE RID: 10414 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028AF RID: 10415 RVA: 0x00053064 File Offset: 0x00051264
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneMechOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneMechOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneMechOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200036E RID: 878
		public sealed class RuneMechHybrid1 : IState
		{
			// Token: 0x17000962 RID: 2402
			// (get) Token: 0x060028B0 RID: 10416 RVA: 0x0005308D File Offset: 0x0005128D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060028B1 RID: 10417 RVA: 0x00053095 File Offset: 0x00051295
			internal RuneMechHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060028B2 RID: 10418 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060028B3 RID: 10419 RVA: 0x000530AD File Offset: 0x000512AD
			internal static StatusCode.RuneMechHybrid1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneMechHybrid1 runeMechHybrid = new StatusCode.RuneMechHybrid1(path);
				runeMechHybrid.Replace(reader, false);
				return runeMechHybrid;
			}

			// Token: 0x060028B4 RID: 10420 RVA: 0x000530C0 File Offset: 0x000512C0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060028B5 RID: 10421 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060028B6 RID: 10422 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060028B7 RID: 10423 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028B8 RID: 10424 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028B9 RID: 10425 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028BA RID: 10426 RVA: 0x000530D8 File Offset: 0x000512D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneMechHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneMechHybrid1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneMechHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200036F RID: 879
		public sealed class RuneMechDefensive1 : IState
		{
			// Token: 0x17000963 RID: 2403
			// (get) Token: 0x060028BB RID: 10427 RVA: 0x00053101 File Offset: 0x00051301
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060028BC RID: 10428 RVA: 0x00053109 File Offset: 0x00051309
			internal RuneMechDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060028BD RID: 10429 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060028BE RID: 10430 RVA: 0x00053121 File Offset: 0x00051321
			internal static StatusCode.RuneMechDefensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneMechDefensive1 runeMechDefensive = new StatusCode.RuneMechDefensive1(path);
				runeMechDefensive.Replace(reader, false);
				return runeMechDefensive;
			}

			// Token: 0x060028BF RID: 10431 RVA: 0x00053134 File Offset: 0x00051334
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060028C0 RID: 10432 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060028C1 RID: 10433 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060028C2 RID: 10434 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028C3 RID: 10435 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028C4 RID: 10436 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028C5 RID: 10437 RVA: 0x0005314C File Offset: 0x0005134C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneMechDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneMechDefensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneMechDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000370 RID: 880
		public sealed class RuneDawnOffensive1 : IState
		{
			// Token: 0x17000964 RID: 2404
			// (get) Token: 0x060028C6 RID: 10438 RVA: 0x00053175 File Offset: 0x00051375
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060028C7 RID: 10439 RVA: 0x0005317D File Offset: 0x0005137D
			internal RuneDawnOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060028C8 RID: 10440 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060028C9 RID: 10441 RVA: 0x00053195 File Offset: 0x00051395
			internal static StatusCode.RuneDawnOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneDawnOffensive1 runeDawnOffensive = new StatusCode.RuneDawnOffensive1(path);
				runeDawnOffensive.Replace(reader, false);
				return runeDawnOffensive;
			}

			// Token: 0x060028CA RID: 10442 RVA: 0x000531A8 File Offset: 0x000513A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060028CB RID: 10443 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060028CC RID: 10444 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060028CD RID: 10445 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028CE RID: 10446 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028CF RID: 10447 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028D0 RID: 10448 RVA: 0x000531C0 File Offset: 0x000513C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneDawnOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneDawnOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneDawnOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000371 RID: 881
		public sealed class RuneDawnDefensive1 : IState
		{
			// Token: 0x17000965 RID: 2405
			// (get) Token: 0x060028D1 RID: 10449 RVA: 0x000531E9 File Offset: 0x000513E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060028D2 RID: 10450 RVA: 0x000531F1 File Offset: 0x000513F1
			internal RuneDawnDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060028D3 RID: 10451 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060028D4 RID: 10452 RVA: 0x00053209 File Offset: 0x00051409
			internal static StatusCode.RuneDawnDefensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneDawnDefensive1 runeDawnDefensive = new StatusCode.RuneDawnDefensive1(path);
				runeDawnDefensive.Replace(reader, false);
				return runeDawnDefensive;
			}

			// Token: 0x060028D5 RID: 10453 RVA: 0x0005321C File Offset: 0x0005141C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060028D6 RID: 10454 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060028D7 RID: 10455 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060028D8 RID: 10456 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028D9 RID: 10457 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028DA RID: 10458 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028DB RID: 10459 RVA: 0x00053234 File Offset: 0x00051434
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneDawnDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneDawnDefensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneDawnDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000372 RID: 882
		public sealed class RuneDawnHybrid1 : IState
		{
			// Token: 0x17000966 RID: 2406
			// (get) Token: 0x060028DC RID: 10460 RVA: 0x0005325D File Offset: 0x0005145D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060028DD RID: 10461 RVA: 0x00053265 File Offset: 0x00051465
			internal RuneDawnHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060028DE RID: 10462 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060028DF RID: 10463 RVA: 0x0005327D File Offset: 0x0005147D
			internal static StatusCode.RuneDawnHybrid1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneDawnHybrid1 runeDawnHybrid = new StatusCode.RuneDawnHybrid1(path);
				runeDawnHybrid.Replace(reader, false);
				return runeDawnHybrid;
			}

			// Token: 0x060028E0 RID: 10464 RVA: 0x00053290 File Offset: 0x00051490
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060028E1 RID: 10465 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060028E2 RID: 10466 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060028E3 RID: 10467 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028E4 RID: 10468 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028E5 RID: 10469 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028E6 RID: 10470 RVA: 0x000532A8 File Offset: 0x000514A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneDawnHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneDawnHybrid1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneDawnHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000373 RID: 883
		public sealed class RuneDawnUtility1 : IState
		{
			// Token: 0x17000967 RID: 2407
			// (get) Token: 0x060028E7 RID: 10471 RVA: 0x000532D1 File Offset: 0x000514D1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060028E8 RID: 10472 RVA: 0x000532D9 File Offset: 0x000514D9
			internal RuneDawnUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060028E9 RID: 10473 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060028EA RID: 10474 RVA: 0x000532F1 File Offset: 0x000514F1
			internal static StatusCode.RuneDawnUtility1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneDawnUtility1 runeDawnUtility = new StatusCode.RuneDawnUtility1(path);
				runeDawnUtility.Replace(reader, false);
				return runeDawnUtility;
			}

			// Token: 0x060028EB RID: 10475 RVA: 0x00053304 File Offset: 0x00051504
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060028EC RID: 10476 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060028ED RID: 10477 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060028EE RID: 10478 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028EF RID: 10479 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028F0 RID: 10480 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028F1 RID: 10481 RVA: 0x0005331C File Offset: 0x0005151C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneDawnUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneDawnUtility1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneDawnUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000374 RID: 884
		public sealed class RuneDuskDefensive1 : IState
		{
			// Token: 0x17000968 RID: 2408
			// (get) Token: 0x060028F2 RID: 10482 RVA: 0x00053345 File Offset: 0x00051545
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060028F3 RID: 10483 RVA: 0x0005334D File Offset: 0x0005154D
			internal RuneDuskDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060028F4 RID: 10484 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060028F5 RID: 10485 RVA: 0x00053365 File Offset: 0x00051565
			internal static StatusCode.RuneDuskDefensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneDuskDefensive1 runeDuskDefensive = new StatusCode.RuneDuskDefensive1(path);
				runeDuskDefensive.Replace(reader, false);
				return runeDuskDefensive;
			}

			// Token: 0x060028F6 RID: 10486 RVA: 0x00053378 File Offset: 0x00051578
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060028F7 RID: 10487 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060028F8 RID: 10488 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060028F9 RID: 10489 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028FA RID: 10490 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028FB RID: 10491 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060028FC RID: 10492 RVA: 0x00053390 File Offset: 0x00051590
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneDuskDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneDuskDefensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneDuskDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000375 RID: 885
		public sealed class RuneDuskHybrid1 : IState
		{
			// Token: 0x17000969 RID: 2409
			// (get) Token: 0x060028FD RID: 10493 RVA: 0x000533B9 File Offset: 0x000515B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060028FE RID: 10494 RVA: 0x000533C1 File Offset: 0x000515C1
			internal RuneDuskHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060028FF RID: 10495 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002900 RID: 10496 RVA: 0x000533D9 File Offset: 0x000515D9
			internal static StatusCode.RuneDuskHybrid1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneDuskHybrid1 runeDuskHybrid = new StatusCode.RuneDuskHybrid1(path);
				runeDuskHybrid.Replace(reader, false);
				return runeDuskHybrid;
			}

			// Token: 0x06002901 RID: 10497 RVA: 0x000533EC File Offset: 0x000515EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002902 RID: 10498 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002903 RID: 10499 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002904 RID: 10500 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002905 RID: 10501 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002906 RID: 10502 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002907 RID: 10503 RVA: 0x00053404 File Offset: 0x00051604
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneDuskHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneDuskHybrid1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneDuskHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000376 RID: 886
		public sealed class RuneDuskOffensive1 : IState
		{
			// Token: 0x1700096A RID: 2410
			// (get) Token: 0x06002908 RID: 10504 RVA: 0x0005342D File Offset: 0x0005162D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002909 RID: 10505 RVA: 0x00053435 File Offset: 0x00051635
			internal RuneDuskOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600290A RID: 10506 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600290B RID: 10507 RVA: 0x0005344D File Offset: 0x0005164D
			internal static StatusCode.RuneDuskOffensive1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneDuskOffensive1 runeDuskOffensive = new StatusCode.RuneDuskOffensive1(path);
				runeDuskOffensive.Replace(reader, false);
				return runeDuskOffensive;
			}

			// Token: 0x0600290C RID: 10508 RVA: 0x00053460 File Offset: 0x00051660
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600290D RID: 10509 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600290E RID: 10510 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600290F RID: 10511 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002910 RID: 10512 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002911 RID: 10513 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002912 RID: 10514 RVA: 0x00053478 File Offset: 0x00051678
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneDuskOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneDuskOffensive1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneDuskOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000377 RID: 887
		public sealed class RuneDuskUtility1 : IState
		{
			// Token: 0x1700096B RID: 2411
			// (get) Token: 0x06002913 RID: 10515 RVA: 0x000534A1 File Offset: 0x000516A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002914 RID: 10516 RVA: 0x000534A9 File Offset: 0x000516A9
			internal RuneDuskUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002915 RID: 10517 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002916 RID: 10518 RVA: 0x000534C1 File Offset: 0x000516C1
			internal static StatusCode.RuneDuskUtility1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneDuskUtility1 runeDuskUtility = new StatusCode.RuneDuskUtility1(path);
				runeDuskUtility.Replace(reader, false);
				return runeDuskUtility;
			}

			// Token: 0x06002917 RID: 10519 RVA: 0x000534D4 File Offset: 0x000516D4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002918 RID: 10520 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002919 RID: 10521 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600291A RID: 10522 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600291B RID: 10523 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600291C RID: 10524 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600291D RID: 10525 RVA: 0x000534EC File Offset: 0x000516EC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneDuskUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneDuskUtility1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneDuskUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000378 RID: 888
		public sealed class Immortal : IState
		{
			// Token: 0x1700096C RID: 2412
			// (get) Token: 0x0600291E RID: 10526 RVA: 0x00053515 File Offset: 0x00051715
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600291F RID: 10527 RVA: 0x0005351D File Offset: 0x0005171D
			internal Immortal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002920 RID: 10528 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002921 RID: 10529 RVA: 0x00053535 File Offset: 0x00051735
			internal static StatusCode.Immortal Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Immortal immortal = new StatusCode.Immortal(path);
				immortal.Replace(reader, false);
				return immortal;
			}

			// Token: 0x06002922 RID: 10530 RVA: 0x00053548 File Offset: 0x00051748
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002923 RID: 10531 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002924 RID: 10532 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002925 RID: 10533 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002926 RID: 10534 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002927 RID: 10535 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002928 RID: 10536 RVA: 0x00053560 File Offset: 0x00051760
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Immortal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Immortal> e = new FieldUpdateEventArgs<TValue, StatusCode.Immortal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000379 RID: 889
		public sealed class Bubble : IState
		{
			// Token: 0x1700096D RID: 2413
			// (get) Token: 0x06002929 RID: 10537 RVA: 0x00053589 File Offset: 0x00051789
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600292A RID: 10538 RVA: 0x00053591 File Offset: 0x00051791
			internal Bubble(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600292B RID: 10539 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600292C RID: 10540 RVA: 0x000535A9 File Offset: 0x000517A9
			internal static StatusCode.Bubble Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Bubble bubble = new StatusCode.Bubble(path);
				bubble.Replace(reader, false);
				return bubble;
			}

			// Token: 0x0600292D RID: 10541 RVA: 0x000535BC File Offset: 0x000517BC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600292E RID: 10542 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600292F RID: 10543 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002930 RID: 10544 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002931 RID: 10545 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002932 RID: 10546 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002933 RID: 10547 RVA: 0x000535D4 File Offset: 0x000517D4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Bubble>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Bubble> e = new FieldUpdateEventArgs<TValue, StatusCode.Bubble>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200037A RID: 890
		public sealed class BubbleBomb : IState
		{
			// Token: 0x1700096E RID: 2414
			// (get) Token: 0x06002934 RID: 10548 RVA: 0x000535FD File Offset: 0x000517FD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002935 RID: 10549 RVA: 0x00053605 File Offset: 0x00051805
			internal BubbleBomb(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002936 RID: 10550 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002937 RID: 10551 RVA: 0x0005361D File Offset: 0x0005181D
			internal static StatusCode.BubbleBomb Deserialize(IReader reader, Path path = null)
			{
				StatusCode.BubbleBomb bubbleBomb = new StatusCode.BubbleBomb(path);
				bubbleBomb.Replace(reader, false);
				return bubbleBomb;
			}

			// Token: 0x06002938 RID: 10552 RVA: 0x00053630 File Offset: 0x00051830
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002939 RID: 10553 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600293A RID: 10554 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600293B RID: 10555 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600293C RID: 10556 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600293D RID: 10557 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600293E RID: 10558 RVA: 0x00053648 File Offset: 0x00051848
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.BubbleBomb>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.BubbleBomb> e = new FieldUpdateEventArgs<TValue, StatusCode.BubbleBomb>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200037B RID: 891
		public sealed class Doubt : IState
		{
			// Token: 0x1700096F RID: 2415
			// (get) Token: 0x0600293F RID: 10559 RVA: 0x00053671 File Offset: 0x00051871
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002940 RID: 10560 RVA: 0x00053679 File Offset: 0x00051879
			internal Doubt(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002941 RID: 10561 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002942 RID: 10562 RVA: 0x00053691 File Offset: 0x00051891
			internal static StatusCode.Doubt Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Doubt doubt = new StatusCode.Doubt(path);
				doubt.Replace(reader, false);
				return doubt;
			}

			// Token: 0x06002943 RID: 10563 RVA: 0x000536A4 File Offset: 0x000518A4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002944 RID: 10564 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002945 RID: 10565 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002946 RID: 10566 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002947 RID: 10567 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002948 RID: 10568 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002949 RID: 10569 RVA: 0x000536BC File Offset: 0x000518BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Doubt>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Doubt> e = new FieldUpdateEventArgs<TValue, StatusCode.Doubt>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200037C RID: 892
		public sealed class Silence : IState
		{
			// Token: 0x17000970 RID: 2416
			// (get) Token: 0x0600294A RID: 10570 RVA: 0x000536E5 File Offset: 0x000518E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600294B RID: 10571 RVA: 0x000536ED File Offset: 0x000518ED
			internal Silence(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600294C RID: 10572 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600294D RID: 10573 RVA: 0x00053705 File Offset: 0x00051905
			internal static StatusCode.Silence Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Silence silence = new StatusCode.Silence(path);
				silence.Replace(reader, false);
				return silence;
			}

			// Token: 0x0600294E RID: 10574 RVA: 0x00053718 File Offset: 0x00051918
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600294F RID: 10575 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002950 RID: 10576 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002951 RID: 10577 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002952 RID: 10578 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002953 RID: 10579 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002954 RID: 10580 RVA: 0x00053730 File Offset: 0x00051930
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Silence>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Silence> e = new FieldUpdateEventArgs<TValue, StatusCode.Silence>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200037D RID: 893
		public sealed class CardEnergyInFury : IState
		{
			// Token: 0x17000971 RID: 2417
			// (get) Token: 0x06002955 RID: 10581 RVA: 0x00053759 File Offset: 0x00051959
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002956 RID: 10582 RVA: 0x00053761 File Offset: 0x00051961
			internal CardEnergyInFury(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002957 RID: 10583 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002958 RID: 10584 RVA: 0x00053779 File Offset: 0x00051979
			internal static StatusCode.CardEnergyInFury Deserialize(IReader reader, Path path = null)
			{
				StatusCode.CardEnergyInFury cardEnergyInFury = new StatusCode.CardEnergyInFury(path);
				cardEnergyInFury.Replace(reader, false);
				return cardEnergyInFury;
			}

			// Token: 0x06002959 RID: 10585 RVA: 0x0005378C File Offset: 0x0005198C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600295A RID: 10586 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600295B RID: 10587 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600295C RID: 10588 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600295D RID: 10589 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600295E RID: 10590 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600295F RID: 10591 RVA: 0x000537A4 File Offset: 0x000519A4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.CardEnergyInFury>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.CardEnergyInFury> e = new FieldUpdateEventArgs<TValue, StatusCode.CardEnergyInFury>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200037E RID: 894
		public sealed class DeathMark : IState
		{
			// Token: 0x17000972 RID: 2418
			// (get) Token: 0x06002960 RID: 10592 RVA: 0x000537CD File Offset: 0x000519CD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002961 RID: 10593 RVA: 0x000537D5 File Offset: 0x000519D5
			internal DeathMark(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002962 RID: 10594 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002963 RID: 10595 RVA: 0x000537ED File Offset: 0x000519ED
			internal static StatusCode.DeathMark Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DeathMark deathMark = new StatusCode.DeathMark(path);
				deathMark.Replace(reader, false);
				return deathMark;
			}

			// Token: 0x06002964 RID: 10596 RVA: 0x00053800 File Offset: 0x00051A00
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002965 RID: 10597 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002966 RID: 10598 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002967 RID: 10599 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002968 RID: 10600 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002969 RID: 10601 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600296A RID: 10602 RVA: 0x00053818 File Offset: 0x00051A18
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DeathMark>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DeathMark> e = new FieldUpdateEventArgs<TValue, StatusCode.DeathMark>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200037F RID: 895
		public sealed class Mavis : IState
		{
			// Token: 0x17000973 RID: 2419
			// (get) Token: 0x0600296B RID: 10603 RVA: 0x00053841 File Offset: 0x00051A41
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600296C RID: 10604 RVA: 0x00053849 File Offset: 0x00051A49
			internal Mavis(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600296D RID: 10605 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600296E RID: 10606 RVA: 0x00053861 File Offset: 0x00051A61
			internal static StatusCode.Mavis Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Mavis mavis = new StatusCode.Mavis(path);
				mavis.Replace(reader, false);
				return mavis;
			}

			// Token: 0x0600296F RID: 10607 RVA: 0x00053874 File Offset: 0x00051A74
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002970 RID: 10608 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002971 RID: 10609 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002972 RID: 10610 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002973 RID: 10611 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002974 RID: 10612 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002975 RID: 10613 RVA: 0x0005388C File Offset: 0x00051A8C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Mavis>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Mavis> e = new FieldUpdateEventArgs<TValue, StatusCode.Mavis>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000380 RID: 896
		public sealed class AttackedSelfDamageBoost : IState
		{
			// Token: 0x17000974 RID: 2420
			// (get) Token: 0x06002976 RID: 10614 RVA: 0x000538B5 File Offset: 0x00051AB5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002977 RID: 10615 RVA: 0x000538BD File Offset: 0x00051ABD
			internal AttackedSelfDamageBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002978 RID: 10616 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002979 RID: 10617 RVA: 0x000538D5 File Offset: 0x00051AD5
			internal static StatusCode.AttackedSelfDamageBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AttackedSelfDamageBoost attackedSelfDamageBoost = new StatusCode.AttackedSelfDamageBoost(path);
				attackedSelfDamageBoost.Replace(reader, false);
				return attackedSelfDamageBoost;
			}

			// Token: 0x0600297A RID: 10618 RVA: 0x000538E8 File Offset: 0x00051AE8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600297B RID: 10619 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600297C RID: 10620 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600297D RID: 10621 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600297E RID: 10622 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600297F RID: 10623 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002980 RID: 10624 RVA: 0x00053900 File Offset: 0x00051B00
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AttackedSelfDamageBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AttackedSelfDamageBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.AttackedSelfDamageBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000381 RID: 897
		public sealed class AttackedAddPureWater : IState
		{
			// Token: 0x17000975 RID: 2421
			// (get) Token: 0x06002981 RID: 10625 RVA: 0x00053929 File Offset: 0x00051B29
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002982 RID: 10626 RVA: 0x00053931 File Offset: 0x00051B31
			internal AttackedAddPureWater(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002983 RID: 10627 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002984 RID: 10628 RVA: 0x00053949 File Offset: 0x00051B49
			internal static StatusCode.AttackedAddPureWater Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AttackedAddPureWater attackedAddPureWater = new StatusCode.AttackedAddPureWater(path);
				attackedAddPureWater.Replace(reader, false);
				return attackedAddPureWater;
			}

			// Token: 0x06002985 RID: 10629 RVA: 0x0005395C File Offset: 0x00051B5C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002986 RID: 10630 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002987 RID: 10631 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002988 RID: 10632 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002989 RID: 10633 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600298A RID: 10634 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600298B RID: 10635 RVA: 0x00053974 File Offset: 0x00051B74
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AttackedAddPureWater>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AttackedAddPureWater> e = new FieldUpdateEventArgs<TValue, StatusCode.AttackedAddPureWater>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000382 RID: 898
		public sealed class DamageBlock : IState
		{
			// Token: 0x17000976 RID: 2422
			// (get) Token: 0x0600298C RID: 10636 RVA: 0x0005399D File Offset: 0x00051B9D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600298D RID: 10637 RVA: 0x000539A5 File Offset: 0x00051BA5
			internal DamageBlock(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600298E RID: 10638 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600298F RID: 10639 RVA: 0x000539BD File Offset: 0x00051BBD
			internal static StatusCode.DamageBlock Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageBlock damageBlock = new StatusCode.DamageBlock(path);
				damageBlock.Replace(reader, false);
				return damageBlock;
			}

			// Token: 0x06002990 RID: 10640 RVA: 0x000539D0 File Offset: 0x00051BD0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002991 RID: 10641 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002992 RID: 10642 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002993 RID: 10643 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002994 RID: 10644 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002995 RID: 10645 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002996 RID: 10646 RVA: 0x000539E8 File Offset: 0x00051BE8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageBlock>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageBlock> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageBlock>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000383 RID: 899
		public sealed class AttackedOpponentDiscardShuffleGoo : IState
		{
			// Token: 0x17000977 RID: 2423
			// (get) Token: 0x06002997 RID: 10647 RVA: 0x00053A11 File Offset: 0x00051C11
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002998 RID: 10648 RVA: 0x00053A19 File Offset: 0x00051C19
			internal AttackedOpponentDiscardShuffleGoo(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002999 RID: 10649 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600299A RID: 10650 RVA: 0x00053A31 File Offset: 0x00051C31
			internal static StatusCode.AttackedOpponentDiscardShuffleGoo Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AttackedOpponentDiscardShuffleGoo attackedOpponentDiscardShuffleGoo = new StatusCode.AttackedOpponentDiscardShuffleGoo(path);
				attackedOpponentDiscardShuffleGoo.Replace(reader, false);
				return attackedOpponentDiscardShuffleGoo;
			}

			// Token: 0x0600299B RID: 10651 RVA: 0x00053A44 File Offset: 0x00051C44
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600299C RID: 10652 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600299D RID: 10653 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600299E RID: 10654 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600299F RID: 10655 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029A0 RID: 10656 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029A1 RID: 10657 RVA: 0x00053A5C File Offset: 0x00051C5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AttackedOpponentDiscardShuffleGoo>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AttackedOpponentDiscardShuffleGoo> e = new FieldUpdateEventArgs<TValue, StatusCode.AttackedOpponentDiscardShuffleGoo>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000384 RID: 900
		public sealed class BanishedShield : IState
		{
			// Token: 0x17000978 RID: 2424
			// (get) Token: 0x060029A2 RID: 10658 RVA: 0x00053A85 File Offset: 0x00051C85
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060029A3 RID: 10659 RVA: 0x00053A8D File Offset: 0x00051C8D
			internal BanishedShield(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060029A4 RID: 10660 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060029A5 RID: 10661 RVA: 0x00053AA5 File Offset: 0x00051CA5
			internal static StatusCode.BanishedShield Deserialize(IReader reader, Path path = null)
			{
				StatusCode.BanishedShield banishedShield = new StatusCode.BanishedShield(path);
				banishedShield.Replace(reader, false);
				return banishedShield;
			}

			// Token: 0x060029A6 RID: 10662 RVA: 0x00053AB8 File Offset: 0x00051CB8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060029A7 RID: 10663 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060029A8 RID: 10664 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060029A9 RID: 10665 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029AA RID: 10666 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029AB RID: 10667 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029AC RID: 10668 RVA: 0x00053AD0 File Offset: 0x00051CD0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.BanishedShield>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.BanishedShield> e = new FieldUpdateEventArgs<TValue, StatusCode.BanishedShield>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000385 RID: 901
		public sealed class BanishedHeal : IState
		{
			// Token: 0x17000979 RID: 2425
			// (get) Token: 0x060029AD RID: 10669 RVA: 0x00053AF9 File Offset: 0x00051CF9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060029AE RID: 10670 RVA: 0x00053B01 File Offset: 0x00051D01
			internal BanishedHeal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060029AF RID: 10671 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060029B0 RID: 10672 RVA: 0x00053B19 File Offset: 0x00051D19
			internal static StatusCode.BanishedHeal Deserialize(IReader reader, Path path = null)
			{
				StatusCode.BanishedHeal banishedHeal = new StatusCode.BanishedHeal(path);
				banishedHeal.Replace(reader, false);
				return banishedHeal;
			}

			// Token: 0x060029B1 RID: 10673 RVA: 0x00053B2C File Offset: 0x00051D2C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060029B2 RID: 10674 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060029B3 RID: 10675 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060029B4 RID: 10676 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029B5 RID: 10677 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029B6 RID: 10678 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029B7 RID: 10679 RVA: 0x00053B44 File Offset: 0x00051D44
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.BanishedHeal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.BanishedHeal> e = new FieldUpdateEventArgs<TValue, StatusCode.BanishedHeal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000386 RID: 902
		public sealed class NonMultihitBoost : IState
		{
			// Token: 0x1700097A RID: 2426
			// (get) Token: 0x060029B8 RID: 10680 RVA: 0x00053B6D File Offset: 0x00051D6D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060029B9 RID: 10681 RVA: 0x00053B75 File Offset: 0x00051D75
			internal NonMultihitBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060029BA RID: 10682 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060029BB RID: 10683 RVA: 0x00053B8D File Offset: 0x00051D8D
			internal static StatusCode.NonMultihitBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.NonMultihitBoost nonMultihitBoost = new StatusCode.NonMultihitBoost(path);
				nonMultihitBoost.Replace(reader, false);
				return nonMultihitBoost;
			}

			// Token: 0x060029BC RID: 10684 RVA: 0x00053BA0 File Offset: 0x00051DA0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060029BD RID: 10685 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060029BE RID: 10686 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060029BF RID: 10687 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029C0 RID: 10688 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029C1 RID: 10689 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029C2 RID: 10690 RVA: 0x00053BB8 File Offset: 0x00051DB8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.NonMultihitBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.NonMultihitBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.NonMultihitBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000387 RID: 903
		public sealed class Sparrow : IState
		{
			// Token: 0x1700097B RID: 2427
			// (get) Token: 0x060029C3 RID: 10691 RVA: 0x00053BE1 File Offset: 0x00051DE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060029C4 RID: 10692 RVA: 0x00053BE9 File Offset: 0x00051DE9
			internal Sparrow(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060029C5 RID: 10693 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060029C6 RID: 10694 RVA: 0x00053C01 File Offset: 0x00051E01
			internal static StatusCode.Sparrow Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Sparrow sparrow = new StatusCode.Sparrow(path);
				sparrow.Replace(reader, false);
				return sparrow;
			}

			// Token: 0x060029C7 RID: 10695 RVA: 0x00053C14 File Offset: 0x00051E14
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060029C8 RID: 10696 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060029C9 RID: 10697 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060029CA RID: 10698 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029CB RID: 10699 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029CC RID: 10700 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029CD RID: 10701 RVA: 0x00053C2C File Offset: 0x00051E2C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Sparrow>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Sparrow> e = new FieldUpdateEventArgs<TValue, StatusCode.Sparrow>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000388 RID: 904
		public sealed class FruitSloth : IState
		{
			// Token: 0x1700097C RID: 2428
			// (get) Token: 0x060029CE RID: 10702 RVA: 0x00053C55 File Offset: 0x00051E55
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060029CF RID: 10703 RVA: 0x00053C5D File Offset: 0x00051E5D
			internal FruitSloth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060029D0 RID: 10704 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060029D1 RID: 10705 RVA: 0x00053C75 File Offset: 0x00051E75
			internal static StatusCode.FruitSloth Deserialize(IReader reader, Path path = null)
			{
				StatusCode.FruitSloth fruitSloth = new StatusCode.FruitSloth(path);
				fruitSloth.Replace(reader, false);
				return fruitSloth;
			}

			// Token: 0x060029D2 RID: 10706 RVA: 0x00053C88 File Offset: 0x00051E88
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060029D3 RID: 10707 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060029D4 RID: 10708 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060029D5 RID: 10709 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029D6 RID: 10710 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029D7 RID: 10711 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029D8 RID: 10712 RVA: 0x00053CA0 File Offset: 0x00051EA0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.FruitSloth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.FruitSloth> e = new FieldUpdateEventArgs<TValue, StatusCode.FruitSloth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000389 RID: 905
		public sealed class DamageSummon : IState
		{
			// Token: 0x1700097D RID: 2429
			// (get) Token: 0x060029D9 RID: 10713 RVA: 0x00053CC9 File Offset: 0x00051EC9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060029DA RID: 10714 RVA: 0x00053CD1 File Offset: 0x00051ED1
			internal DamageSummon(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060029DB RID: 10715 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060029DC RID: 10716 RVA: 0x00053CE9 File Offset: 0x00051EE9
			internal static StatusCode.DamageSummon Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageSummon damageSummon = new StatusCode.DamageSummon(path);
				damageSummon.Replace(reader, false);
				return damageSummon;
			}

			// Token: 0x060029DD RID: 10717 RVA: 0x00053CFC File Offset: 0x00051EFC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060029DE RID: 10718 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060029DF RID: 10719 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060029E0 RID: 10720 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029E1 RID: 10721 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029E2 RID: 10722 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029E3 RID: 10723 RVA: 0x00053D14 File Offset: 0x00051F14
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageSummon>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageSummon> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageSummon>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200038A RID: 906
		public sealed class Clover : IState
		{
			// Token: 0x1700097E RID: 2430
			// (get) Token: 0x060029E4 RID: 10724 RVA: 0x00053D3D File Offset: 0x00051F3D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060029E5 RID: 10725 RVA: 0x00053D45 File Offset: 0x00051F45
			internal Clover(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060029E6 RID: 10726 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060029E7 RID: 10727 RVA: 0x00053D5D File Offset: 0x00051F5D
			internal static StatusCode.Clover Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Clover clover = new StatusCode.Clover(path);
				clover.Replace(reader, false);
				return clover;
			}

			// Token: 0x060029E8 RID: 10728 RVA: 0x00053D70 File Offset: 0x00051F70
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060029E9 RID: 10729 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060029EA RID: 10730 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060029EB RID: 10731 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029EC RID: 10732 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029ED RID: 10733 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029EE RID: 10734 RVA: 0x00053D88 File Offset: 0x00051F88
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Clover>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Clover> e = new FieldUpdateEventArgs<TValue, StatusCode.Clover>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200038B RID: 907
		public sealed class ShieldBrokenDamageBoost : IState
		{
			// Token: 0x1700097F RID: 2431
			// (get) Token: 0x060029EF RID: 10735 RVA: 0x00053DB1 File Offset: 0x00051FB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060029F0 RID: 10736 RVA: 0x00053DB9 File Offset: 0x00051FB9
			internal ShieldBrokenDamageBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060029F1 RID: 10737 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060029F2 RID: 10738 RVA: 0x00053DD1 File Offset: 0x00051FD1
			internal static StatusCode.ShieldBrokenDamageBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldBrokenDamageBoost shieldBrokenDamageBoost = new StatusCode.ShieldBrokenDamageBoost(path);
				shieldBrokenDamageBoost.Replace(reader, false);
				return shieldBrokenDamageBoost;
			}

			// Token: 0x060029F3 RID: 10739 RVA: 0x00053DE4 File Offset: 0x00051FE4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060029F4 RID: 10740 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060029F5 RID: 10741 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060029F6 RID: 10742 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029F7 RID: 10743 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029F8 RID: 10744 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060029F9 RID: 10745 RVA: 0x00053DFC File Offset: 0x00051FFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldBrokenDamageBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldBrokenDamageBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldBrokenDamageBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200038C RID: 908
		public sealed class TakenDamageReduction : IState
		{
			// Token: 0x17000980 RID: 2432
			// (get) Token: 0x060029FA RID: 10746 RVA: 0x00053E25 File Offset: 0x00052025
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060029FB RID: 10747 RVA: 0x00053E2D File Offset: 0x0005202D
			internal TakenDamageReduction(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060029FC RID: 10748 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060029FD RID: 10749 RVA: 0x00053E45 File Offset: 0x00052045
			internal static StatusCode.TakenDamageReduction Deserialize(IReader reader, Path path = null)
			{
				StatusCode.TakenDamageReduction takenDamageReduction = new StatusCode.TakenDamageReduction(path);
				takenDamageReduction.Replace(reader, false);
				return takenDamageReduction;
			}

			// Token: 0x060029FE RID: 10750 RVA: 0x00053E58 File Offset: 0x00052058
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060029FF RID: 10751 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A00 RID: 10752 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A01 RID: 10753 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A02 RID: 10754 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A03 RID: 10755 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A04 RID: 10756 RVA: 0x00053E70 File Offset: 0x00052070
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.TakenDamageReduction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.TakenDamageReduction> e = new FieldUpdateEventArgs<TValue, StatusCode.TakenDamageReduction>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200038D RID: 909
		public sealed class ReflectShieldbase : IState
		{
			// Token: 0x17000981 RID: 2433
			// (get) Token: 0x06002A05 RID: 10757 RVA: 0x00053E99 File Offset: 0x00052099
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A06 RID: 10758 RVA: 0x00053EA1 File Offset: 0x000520A1
			internal ReflectShieldbase(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A07 RID: 10759 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A08 RID: 10760 RVA: 0x00053EB9 File Offset: 0x000520B9
			internal static StatusCode.ReflectShieldbase Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ReflectShieldbase reflectShieldbase = new StatusCode.ReflectShieldbase(path);
				reflectShieldbase.Replace(reader, false);
				return reflectShieldbase;
			}

			// Token: 0x06002A09 RID: 10761 RVA: 0x00053ECC File Offset: 0x000520CC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A0A RID: 10762 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A0B RID: 10763 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A0C RID: 10764 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A0D RID: 10765 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A0E RID: 10766 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A0F RID: 10767 RVA: 0x00053EE4 File Offset: 0x000520E4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ReflectShieldbase>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ReflectShieldbase> e = new FieldUpdateEventArgs<TValue, StatusCode.ReflectShieldbase>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200038E RID: 910
		public sealed class RetainAddPacu : IState
		{
			// Token: 0x17000982 RID: 2434
			// (get) Token: 0x06002A10 RID: 10768 RVA: 0x00053F0D File Offset: 0x0005210D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A11 RID: 10769 RVA: 0x00053F15 File Offset: 0x00052115
			internal RetainAddPacu(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A12 RID: 10770 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A13 RID: 10771 RVA: 0x00053F2D File Offset: 0x0005212D
			internal static StatusCode.RetainAddPacu Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RetainAddPacu retainAddPacu = new StatusCode.RetainAddPacu(path);
				retainAddPacu.Replace(reader, false);
				return retainAddPacu;
			}

			// Token: 0x06002A14 RID: 10772 RVA: 0x00053F40 File Offset: 0x00052140
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A15 RID: 10773 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A16 RID: 10774 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A17 RID: 10775 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A18 RID: 10776 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A19 RID: 10777 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A1A RID: 10778 RVA: 0x00053F58 File Offset: 0x00052158
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RetainAddPacu>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RetainAddPacu> e = new FieldUpdateEventArgs<TValue, StatusCode.RetainAddPacu>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200038F RID: 911
		public sealed class Meditate : IState
		{
			// Token: 0x17000983 RID: 2435
			// (get) Token: 0x06002A1B RID: 10779 RVA: 0x00053F81 File Offset: 0x00052181
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A1C RID: 10780 RVA: 0x00053F89 File Offset: 0x00052189
			internal Meditate(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A1D RID: 10781 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A1E RID: 10782 RVA: 0x00053FA1 File Offset: 0x000521A1
			internal static StatusCode.Meditate Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Meditate meditate = new StatusCode.Meditate(path);
				meditate.Replace(reader, false);
				return meditate;
			}

			// Token: 0x06002A1F RID: 10783 RVA: 0x00053FB4 File Offset: 0x000521B4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A20 RID: 10784 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A21 RID: 10785 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A22 RID: 10786 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A23 RID: 10787 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A24 RID: 10788 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A25 RID: 10789 RVA: 0x00053FCC File Offset: 0x000521CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Meditate>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Meditate> e = new FieldUpdateEventArgs<TValue, StatusCode.Meditate>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000390 RID: 912
		public sealed class Cleanse : IState
		{
			// Token: 0x17000984 RID: 2436
			// (get) Token: 0x06002A26 RID: 10790 RVA: 0x00053FF5 File Offset: 0x000521F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A27 RID: 10791 RVA: 0x00053FFD File Offset: 0x000521FD
			internal Cleanse(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A28 RID: 10792 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A29 RID: 10793 RVA: 0x00054015 File Offset: 0x00052215
			internal static StatusCode.Cleanse Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Cleanse cleanse = new StatusCode.Cleanse(path);
				cleanse.Replace(reader, false);
				return cleanse;
			}

			// Token: 0x06002A2A RID: 10794 RVA: 0x00054028 File Offset: 0x00052228
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A2B RID: 10795 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A2C RID: 10796 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A2D RID: 10797 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A2E RID: 10798 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A2F RID: 10799 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A30 RID: 10800 RVA: 0x00054040 File Offset: 0x00052240
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Cleanse>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Cleanse> e = new FieldUpdateEventArgs<TValue, StatusCode.Cleanse>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000391 RID: 913
		public sealed class RetainBonusShield : IState
		{
			// Token: 0x17000985 RID: 2437
			// (get) Token: 0x06002A31 RID: 10801 RVA: 0x00054069 File Offset: 0x00052269
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A32 RID: 10802 RVA: 0x00054071 File Offset: 0x00052271
			internal RetainBonusShield(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A33 RID: 10803 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A34 RID: 10804 RVA: 0x00054089 File Offset: 0x00052289
			internal static StatusCode.RetainBonusShield Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RetainBonusShield retainBonusShield = new StatusCode.RetainBonusShield(path);
				retainBonusShield.Replace(reader, false);
				return retainBonusShield;
			}

			// Token: 0x06002A35 RID: 10805 RVA: 0x0005409C File Offset: 0x0005229C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A36 RID: 10806 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A37 RID: 10807 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A38 RID: 10808 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A39 RID: 10809 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A3A RID: 10810 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A3B RID: 10811 RVA: 0x000540B4 File Offset: 0x000522B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RetainBonusShield>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RetainBonusShield> e = new FieldUpdateEventArgs<TValue, StatusCode.RetainBonusShield>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000392 RID: 914
		public sealed class RetainBonusHeal : IState
		{
			// Token: 0x17000986 RID: 2438
			// (get) Token: 0x06002A3C RID: 10812 RVA: 0x000540DD File Offset: 0x000522DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A3D RID: 10813 RVA: 0x000540E5 File Offset: 0x000522E5
			internal RetainBonusHeal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A3E RID: 10814 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A3F RID: 10815 RVA: 0x000540FD File Offset: 0x000522FD
			internal static StatusCode.RetainBonusHeal Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RetainBonusHeal retainBonusHeal = new StatusCode.RetainBonusHeal(path);
				retainBonusHeal.Replace(reader, false);
				return retainBonusHeal;
			}

			// Token: 0x06002A40 RID: 10816 RVA: 0x00054110 File Offset: 0x00052310
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A41 RID: 10817 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A42 RID: 10818 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A43 RID: 10819 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A44 RID: 10820 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A45 RID: 10821 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A46 RID: 10822 RVA: 0x00054128 File Offset: 0x00052328
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RetainBonusHeal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RetainBonusHeal> e = new FieldUpdateEventArgs<TValue, StatusCode.RetainBonusHeal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000393 RID: 915
		public sealed class RetainBonusRage : IState
		{
			// Token: 0x17000987 RID: 2439
			// (get) Token: 0x06002A47 RID: 10823 RVA: 0x00054151 File Offset: 0x00052351
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A48 RID: 10824 RVA: 0x00054159 File Offset: 0x00052359
			internal RetainBonusRage(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A49 RID: 10825 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A4A RID: 10826 RVA: 0x00054171 File Offset: 0x00052371
			internal static StatusCode.RetainBonusRage Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RetainBonusRage retainBonusRage = new StatusCode.RetainBonusRage(path);
				retainBonusRage.Replace(reader, false);
				return retainBonusRage;
			}

			// Token: 0x06002A4B RID: 10827 RVA: 0x00054184 File Offset: 0x00052384
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A4C RID: 10828 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A4D RID: 10829 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A4E RID: 10830 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A4F RID: 10831 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A50 RID: 10832 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A51 RID: 10833 RVA: 0x0005419C File Offset: 0x0005239C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RetainBonusRage>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RetainBonusRage> e = new FieldUpdateEventArgs<TValue, StatusCode.RetainBonusRage>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000394 RID: 916
		public sealed class EnergyBoostEvenRound : IState
		{
			// Token: 0x17000988 RID: 2440
			// (get) Token: 0x06002A52 RID: 10834 RVA: 0x000541C5 File Offset: 0x000523C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A53 RID: 10835 RVA: 0x000541CD File Offset: 0x000523CD
			internal EnergyBoostEvenRound(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A54 RID: 10836 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A55 RID: 10837 RVA: 0x000541E5 File Offset: 0x000523E5
			internal static StatusCode.EnergyBoostEvenRound Deserialize(IReader reader, Path path = null)
			{
				StatusCode.EnergyBoostEvenRound energyBoostEvenRound = new StatusCode.EnergyBoostEvenRound(path);
				energyBoostEvenRound.Replace(reader, false);
				return energyBoostEvenRound;
			}

			// Token: 0x06002A56 RID: 10838 RVA: 0x000541F8 File Offset: 0x000523F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A57 RID: 10839 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A58 RID: 10840 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A59 RID: 10841 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A5A RID: 10842 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A5B RID: 10843 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A5C RID: 10844 RVA: 0x00054210 File Offset: 0x00052410
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.EnergyBoostEvenRound>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.EnergyBoostEvenRound> e = new FieldUpdateEventArgs<TValue, StatusCode.EnergyBoostEvenRound>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000395 RID: 917
		public sealed class ShieldDamageAbsorb : IState
		{
			// Token: 0x17000989 RID: 2441
			// (get) Token: 0x06002A5D RID: 10845 RVA: 0x00054239 File Offset: 0x00052439
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A5E RID: 10846 RVA: 0x00054241 File Offset: 0x00052441
			internal ShieldDamageAbsorb(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A5F RID: 10847 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A60 RID: 10848 RVA: 0x00054259 File Offset: 0x00052459
			internal static StatusCode.ShieldDamageAbsorb Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldDamageAbsorb shieldDamageAbsorb = new StatusCode.ShieldDamageAbsorb(path);
				shieldDamageAbsorb.Replace(reader, false);
				return shieldDamageAbsorb;
			}

			// Token: 0x06002A61 RID: 10849 RVA: 0x0005426C File Offset: 0x0005246C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A62 RID: 10850 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A63 RID: 10851 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A64 RID: 10852 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A65 RID: 10853 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A66 RID: 10854 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A67 RID: 10855 RVA: 0x00054284 File Offset: 0x00052484
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldDamageAbsorb>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldDamageAbsorb> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldDamageAbsorb>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000396 RID: 918
		public sealed class DamageReflection : IState
		{
			// Token: 0x1700098A RID: 2442
			// (get) Token: 0x06002A68 RID: 10856 RVA: 0x000542AD File Offset: 0x000524AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A69 RID: 10857 RVA: 0x000542B5 File Offset: 0x000524B5
			internal DamageReflection(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A6A RID: 10858 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A6B RID: 10859 RVA: 0x000542CD File Offset: 0x000524CD
			internal static StatusCode.DamageReflection Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageReflection damageReflection = new StatusCode.DamageReflection(path);
				damageReflection.Replace(reader, false);
				return damageReflection;
			}

			// Token: 0x06002A6C RID: 10860 RVA: 0x000542E0 File Offset: 0x000524E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A6D RID: 10861 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A6E RID: 10862 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A6F RID: 10863 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A70 RID: 10864 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A71 RID: 10865 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A72 RID: 10866 RVA: 0x000542F8 File Offset: 0x000524F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageReflection>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageReflection> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageReflection>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000397 RID: 919
		public sealed class DamageBonusPerDeadAlly : IState
		{
			// Token: 0x1700098B RID: 2443
			// (get) Token: 0x06002A73 RID: 10867 RVA: 0x00054321 File Offset: 0x00052521
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A74 RID: 10868 RVA: 0x00054329 File Offset: 0x00052529
			internal DamageBonusPerDeadAlly(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A75 RID: 10869 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A76 RID: 10870 RVA: 0x00054341 File Offset: 0x00052541
			internal static StatusCode.DamageBonusPerDeadAlly Deserialize(IReader reader, Path path = null)
			{
				StatusCode.DamageBonusPerDeadAlly damageBonusPerDeadAlly = new StatusCode.DamageBonusPerDeadAlly(path);
				damageBonusPerDeadAlly.Replace(reader, false);
				return damageBonusPerDeadAlly;
			}

			// Token: 0x06002A77 RID: 10871 RVA: 0x00054354 File Offset: 0x00052554
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A78 RID: 10872 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A79 RID: 10873 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A7A RID: 10874 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A7B RID: 10875 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A7C RID: 10876 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A7D RID: 10877 RVA: 0x0005436C File Offset: 0x0005256C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.DamageBonusPerDeadAlly>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.DamageBonusPerDeadAlly> e = new FieldUpdateEventArgs<TValue, StatusCode.DamageBonusPerDeadAlly>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000398 RID: 920
		public sealed class Revival : IState
		{
			// Token: 0x1700098C RID: 2444
			// (get) Token: 0x06002A7E RID: 10878 RVA: 0x00054395 File Offset: 0x00052595
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A7F RID: 10879 RVA: 0x0005439D File Offset: 0x0005259D
			internal Revival(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A80 RID: 10880 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A81 RID: 10881 RVA: 0x000543B5 File Offset: 0x000525B5
			internal static StatusCode.Revival Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Revival revival = new StatusCode.Revival(path);
				revival.Replace(reader, false);
				return revival;
			}

			// Token: 0x06002A82 RID: 10882 RVA: 0x000543C8 File Offset: 0x000525C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A83 RID: 10883 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A84 RID: 10884 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A85 RID: 10885 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A86 RID: 10886 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A87 RID: 10887 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A88 RID: 10888 RVA: 0x000543E0 File Offset: 0x000525E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Revival>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Revival> e = new FieldUpdateEventArgs<TValue, StatusCode.Revival>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000399 RID: 921
		public sealed class SelfDestruction : IState
		{
			// Token: 0x1700098D RID: 2445
			// (get) Token: 0x06002A89 RID: 10889 RVA: 0x00054409 File Offset: 0x00052609
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A8A RID: 10890 RVA: 0x00054411 File Offset: 0x00052611
			internal SelfDestruction(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A8B RID: 10891 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A8C RID: 10892 RVA: 0x00054429 File Offset: 0x00052629
			internal static StatusCode.SelfDestruction Deserialize(IReader reader, Path path = null)
			{
				StatusCode.SelfDestruction selfDestruction = new StatusCode.SelfDestruction(path);
				selfDestruction.Replace(reader, false);
				return selfDestruction;
			}

			// Token: 0x06002A8D RID: 10893 RVA: 0x0005443C File Offset: 0x0005263C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A8E RID: 10894 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A8F RID: 10895 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A90 RID: 10896 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A91 RID: 10897 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A92 RID: 10898 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A93 RID: 10899 RVA: 0x00054454 File Offset: 0x00052654
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.SelfDestruction>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.SelfDestruction> e = new FieldUpdateEventArgs<TValue, StatusCode.SelfDestruction>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200039A RID: 922
		public sealed class BleedingTaunt : IState
		{
			// Token: 0x1700098E RID: 2446
			// (get) Token: 0x06002A94 RID: 10900 RVA: 0x0005447D File Offset: 0x0005267D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002A95 RID: 10901 RVA: 0x00054485 File Offset: 0x00052685
			internal BleedingTaunt(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002A96 RID: 10902 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002A97 RID: 10903 RVA: 0x0005449D File Offset: 0x0005269D
			internal static StatusCode.BleedingTaunt Deserialize(IReader reader, Path path = null)
			{
				StatusCode.BleedingTaunt bleedingTaunt = new StatusCode.BleedingTaunt(path);
				bleedingTaunt.Replace(reader, false);
				return bleedingTaunt;
			}

			// Token: 0x06002A98 RID: 10904 RVA: 0x000544B0 File Offset: 0x000526B0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002A99 RID: 10905 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002A9A RID: 10906 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002A9B RID: 10907 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A9C RID: 10908 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A9D RID: 10909 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002A9E RID: 10910 RVA: 0x000544C8 File Offset: 0x000526C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.BleedingTaunt>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.BleedingTaunt> e = new FieldUpdateEventArgs<TValue, StatusCode.BleedingTaunt>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200039B RID: 923
		public sealed class NatureProtection : IState
		{
			// Token: 0x1700098F RID: 2447
			// (get) Token: 0x06002A9F RID: 10911 RVA: 0x000544F1 File Offset: 0x000526F1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002AA0 RID: 10912 RVA: 0x000544F9 File Offset: 0x000526F9
			internal NatureProtection(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002AA1 RID: 10913 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002AA2 RID: 10914 RVA: 0x00054511 File Offset: 0x00052711
			internal static StatusCode.NatureProtection Deserialize(IReader reader, Path path = null)
			{
				StatusCode.NatureProtection natureProtection = new StatusCode.NatureProtection(path);
				natureProtection.Replace(reader, false);
				return natureProtection;
			}

			// Token: 0x06002AA3 RID: 10915 RVA: 0x00054524 File Offset: 0x00052724
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002AA4 RID: 10916 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002AA5 RID: 10917 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002AA6 RID: 10918 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AA7 RID: 10919 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AA8 RID: 10920 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AA9 RID: 10921 RVA: 0x0005453C File Offset: 0x0005273C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.NatureProtection>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.NatureProtection> e = new FieldUpdateEventArgs<TValue, StatusCode.NatureProtection>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200039C RID: 924
		public sealed class WolfPack : IState
		{
			// Token: 0x17000990 RID: 2448
			// (get) Token: 0x06002AAA RID: 10922 RVA: 0x00054565 File Offset: 0x00052765
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002AAB RID: 10923 RVA: 0x0005456D File Offset: 0x0005276D
			internal WolfPack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002AAC RID: 10924 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002AAD RID: 10925 RVA: 0x00054585 File Offset: 0x00052785
			internal static StatusCode.WolfPack Deserialize(IReader reader, Path path = null)
			{
				StatusCode.WolfPack wolfPack = new StatusCode.WolfPack(path);
				wolfPack.Replace(reader, false);
				return wolfPack;
			}

			// Token: 0x06002AAE RID: 10926 RVA: 0x00054598 File Offset: 0x00052798
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002AAF RID: 10927 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002AB0 RID: 10928 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002AB1 RID: 10929 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AB2 RID: 10930 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AB3 RID: 10931 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AB4 RID: 10932 RVA: 0x000545B0 File Offset: 0x000527B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.WolfPack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.WolfPack> e = new FieldUpdateEventArgs<TValue, StatusCode.WolfPack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200039D RID: 925
		public sealed class ShieldBrokenAddGoo : IState
		{
			// Token: 0x17000991 RID: 2449
			// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x000545D9 File Offset: 0x000527D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002AB6 RID: 10934 RVA: 0x000545E1 File Offset: 0x000527E1
			internal ShieldBrokenAddGoo(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002AB7 RID: 10935 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002AB8 RID: 10936 RVA: 0x000545F9 File Offset: 0x000527F9
			internal static StatusCode.ShieldBrokenAddGoo Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldBrokenAddGoo shieldBrokenAddGoo = new StatusCode.ShieldBrokenAddGoo(path);
				shieldBrokenAddGoo.Replace(reader, false);
				return shieldBrokenAddGoo;
			}

			// Token: 0x06002AB9 RID: 10937 RVA: 0x0005460C File Offset: 0x0005280C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002ABA RID: 10938 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002ABB RID: 10939 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002ABC RID: 10940 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002ABD RID: 10941 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002ABE RID: 10942 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002ABF RID: 10943 RVA: 0x00054624 File Offset: 0x00052824
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldBrokenAddGoo>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldBrokenAddGoo> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldBrokenAddGoo>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200039E RID: 926
		public sealed class Regrow : IState
		{
			// Token: 0x17000992 RID: 2450
			// (get) Token: 0x06002AC0 RID: 10944 RVA: 0x0005464D File Offset: 0x0005284D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002AC1 RID: 10945 RVA: 0x00054655 File Offset: 0x00052855
			internal Regrow(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002AC2 RID: 10946 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002AC3 RID: 10947 RVA: 0x0005466D File Offset: 0x0005286D
			internal static StatusCode.Regrow Deserialize(IReader reader, Path path = null)
			{
				StatusCode.Regrow regrow = new StatusCode.Regrow(path);
				regrow.Replace(reader, false);
				return regrow;
			}

			// Token: 0x06002AC4 RID: 10948 RVA: 0x00054680 File Offset: 0x00052880
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002AC5 RID: 10949 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002AC6 RID: 10950 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002AC7 RID: 10951 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AC8 RID: 10952 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AC9 RID: 10953 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002ACA RID: 10954 RVA: 0x00054698 File Offset: 0x00052898
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.Regrow>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.Regrow> e = new FieldUpdateEventArgs<TValue, StatusCode.Regrow>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200039F RID: 927
		public sealed class ExplodeAndShuffleGoo : IState
		{
			// Token: 0x17000993 RID: 2451
			// (get) Token: 0x06002ACB RID: 10955 RVA: 0x000546C1 File Offset: 0x000528C1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002ACC RID: 10956 RVA: 0x000546C9 File Offset: 0x000528C9
			internal ExplodeAndShuffleGoo(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002ACD RID: 10957 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002ACE RID: 10958 RVA: 0x000546E1 File Offset: 0x000528E1
			internal static StatusCode.ExplodeAndShuffleGoo Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ExplodeAndShuffleGoo explodeAndShuffleGoo = new StatusCode.ExplodeAndShuffleGoo(path);
				explodeAndShuffleGoo.Replace(reader, false);
				return explodeAndShuffleGoo;
			}

			// Token: 0x06002ACF RID: 10959 RVA: 0x000546F4 File Offset: 0x000528F4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002AD0 RID: 10960 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002AD1 RID: 10961 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002AD2 RID: 10962 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AD3 RID: 10963 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AD4 RID: 10964 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AD5 RID: 10965 RVA: 0x0005470C File Offset: 0x0005290C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ExplodeAndShuffleGoo>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ExplodeAndShuffleGoo> e = new FieldUpdateEventArgs<TValue, StatusCode.ExplodeAndShuffleGoo>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A0 RID: 928
		public sealed class ExplodeAndApplySleep : IState
		{
			// Token: 0x17000994 RID: 2452
			// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x00054735 File Offset: 0x00052935
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002AD7 RID: 10967 RVA: 0x0005473D File Offset: 0x0005293D
			internal ExplodeAndApplySleep(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002AD8 RID: 10968 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002AD9 RID: 10969 RVA: 0x00054755 File Offset: 0x00052955
			internal static StatusCode.ExplodeAndApplySleep Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ExplodeAndApplySleep explodeAndApplySleep = new StatusCode.ExplodeAndApplySleep(path);
				explodeAndApplySleep.Replace(reader, false);
				return explodeAndApplySleep;
			}

			// Token: 0x06002ADA RID: 10970 RVA: 0x00054768 File Offset: 0x00052968
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002ADB RID: 10971 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002ADC RID: 10972 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002ADD RID: 10973 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002ADE RID: 10974 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002ADF RID: 10975 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AE0 RID: 10976 RVA: 0x00054780 File Offset: 0x00052980
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ExplodeAndApplySleep>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ExplodeAndApplySleep> e = new FieldUpdateEventArgs<TValue, StatusCode.ExplodeAndApplySleep>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A1 RID: 929
		public sealed class ExplodeAndDealDmg : IState
		{
			// Token: 0x17000995 RID: 2453
			// (get) Token: 0x06002AE1 RID: 10977 RVA: 0x000547A9 File Offset: 0x000529A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002AE2 RID: 10978 RVA: 0x000547B1 File Offset: 0x000529B1
			internal ExplodeAndDealDmg(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002AE3 RID: 10979 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002AE4 RID: 10980 RVA: 0x000547C9 File Offset: 0x000529C9
			internal static StatusCode.ExplodeAndDealDmg Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ExplodeAndDealDmg explodeAndDealDmg = new StatusCode.ExplodeAndDealDmg(path);
				explodeAndDealDmg.Replace(reader, false);
				return explodeAndDealDmg;
			}

			// Token: 0x06002AE5 RID: 10981 RVA: 0x000547DC File Offset: 0x000529DC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002AE6 RID: 10982 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002AE7 RID: 10983 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002AE8 RID: 10984 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AE9 RID: 10985 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AEA RID: 10986 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AEB RID: 10987 RVA: 0x000547F4 File Offset: 0x000529F4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ExplodeAndDealDmg>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ExplodeAndDealDmg> e = new FieldUpdateEventArgs<TValue, StatusCode.ExplodeAndDealDmg>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A2 RID: 930
		public sealed class AttackBlock : IState
		{
			// Token: 0x17000996 RID: 2454
			// (get) Token: 0x06002AEC RID: 10988 RVA: 0x0005481D File Offset: 0x00052A1D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002AED RID: 10989 RVA: 0x00054825 File Offset: 0x00052A25
			internal AttackBlock(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002AEE RID: 10990 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002AEF RID: 10991 RVA: 0x0005483D File Offset: 0x00052A3D
			internal static StatusCode.AttackBlock Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AttackBlock attackBlock = new StatusCode.AttackBlock(path);
				attackBlock.Replace(reader, false);
				return attackBlock;
			}

			// Token: 0x06002AF0 RID: 10992 RVA: 0x00054850 File Offset: 0x00052A50
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002AF1 RID: 10993 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002AF2 RID: 10994 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002AF3 RID: 10995 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AF4 RID: 10996 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AF5 RID: 10997 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AF6 RID: 10998 RVA: 0x00054868 File Offset: 0x00052A68
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AttackBlock>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AttackBlock> e = new FieldUpdateEventArgs<TValue, StatusCode.AttackBlock>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A3 RID: 931
		public sealed class TurnScaling : IState
		{
			// Token: 0x17000997 RID: 2455
			// (get) Token: 0x06002AF7 RID: 10999 RVA: 0x00054891 File Offset: 0x00052A91
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002AF8 RID: 11000 RVA: 0x00054899 File Offset: 0x00052A99
			internal TurnScaling(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002AF9 RID: 11001 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002AFA RID: 11002 RVA: 0x000548B1 File Offset: 0x00052AB1
			internal static StatusCode.TurnScaling Deserialize(IReader reader, Path path = null)
			{
				StatusCode.TurnScaling turnScaling = new StatusCode.TurnScaling(path);
				turnScaling.Replace(reader, false);
				return turnScaling;
			}

			// Token: 0x06002AFB RID: 11003 RVA: 0x000548C4 File Offset: 0x00052AC4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002AFC RID: 11004 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002AFD RID: 11005 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002AFE RID: 11006 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002AFF RID: 11007 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B00 RID: 11008 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B01 RID: 11009 RVA: 0x000548DC File Offset: 0x00052ADC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.TurnScaling>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.TurnScaling> e = new FieldUpdateEventArgs<TValue, StatusCode.TurnScaling>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A4 RID: 932
		public sealed class MavisCardEnergy : IState
		{
			// Token: 0x17000998 RID: 2456
			// (get) Token: 0x06002B02 RID: 11010 RVA: 0x00054905 File Offset: 0x00052B05
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B03 RID: 11011 RVA: 0x0005490D File Offset: 0x00052B0D
			internal MavisCardEnergy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B04 RID: 11012 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B05 RID: 11013 RVA: 0x00054925 File Offset: 0x00052B25
			internal static StatusCode.MavisCardEnergy Deserialize(IReader reader, Path path = null)
			{
				StatusCode.MavisCardEnergy mavisCardEnergy = new StatusCode.MavisCardEnergy(path);
				mavisCardEnergy.Replace(reader, false);
				return mavisCardEnergy;
			}

			// Token: 0x06002B06 RID: 11014 RVA: 0x00054938 File Offset: 0x00052B38
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B07 RID: 11015 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B08 RID: 11016 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B09 RID: 11017 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B0A RID: 11018 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B0B RID: 11019 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B0C RID: 11020 RVA: 0x00054950 File Offset: 0x00052B50
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.MavisCardEnergy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.MavisCardEnergy> e = new FieldUpdateEventArgs<TValue, StatusCode.MavisCardEnergy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A5 RID: 933
		public sealed class IgnoreSecret : IState
		{
			// Token: 0x17000999 RID: 2457
			// (get) Token: 0x06002B0D RID: 11021 RVA: 0x00054979 File Offset: 0x00052B79
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B0E RID: 11022 RVA: 0x00054981 File Offset: 0x00052B81
			internal IgnoreSecret(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B0F RID: 11023 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B10 RID: 11024 RVA: 0x00054999 File Offset: 0x00052B99
			internal static StatusCode.IgnoreSecret Deserialize(IReader reader, Path path = null)
			{
				StatusCode.IgnoreSecret ignoreSecret = new StatusCode.IgnoreSecret(path);
				ignoreSecret.Replace(reader, false);
				return ignoreSecret;
			}

			// Token: 0x06002B11 RID: 11025 RVA: 0x000549AC File Offset: 0x00052BAC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B12 RID: 11026 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B13 RID: 11027 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B14 RID: 11028 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B15 RID: 11029 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B16 RID: 11030 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B17 RID: 11031 RVA: 0x000549C4 File Offset: 0x00052BC4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.IgnoreSecret>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.IgnoreSecret> e = new FieldUpdateEventArgs<TValue, StatusCode.IgnoreSecret>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A6 RID: 934
		public sealed class PoisonResistance : IState
		{
			// Token: 0x1700099A RID: 2458
			// (get) Token: 0x06002B18 RID: 11032 RVA: 0x000549ED File Offset: 0x00052BED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B19 RID: 11033 RVA: 0x000549F5 File Offset: 0x00052BF5
			internal PoisonResistance(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B1A RID: 11034 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B1B RID: 11035 RVA: 0x00054A0D File Offset: 0x00052C0D
			internal static StatusCode.PoisonResistance Deserialize(IReader reader, Path path = null)
			{
				StatusCode.PoisonResistance poisonResistance = new StatusCode.PoisonResistance(path);
				poisonResistance.Replace(reader, false);
				return poisonResistance;
			}

			// Token: 0x06002B1C RID: 11036 RVA: 0x00054A20 File Offset: 0x00052C20
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B1D RID: 11037 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B1E RID: 11038 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B1F RID: 11039 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B20 RID: 11040 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B21 RID: 11041 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B22 RID: 11042 RVA: 0x00054A38 File Offset: 0x00052C38
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.PoisonResistance>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.PoisonResistance> e = new FieldUpdateEventArgs<TValue, StatusCode.PoisonResistance>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A7 RID: 935
		public sealed class RunePlantHybrid1 : IState
		{
			// Token: 0x1700099B RID: 2459
			// (get) Token: 0x06002B23 RID: 11043 RVA: 0x00054A61 File Offset: 0x00052C61
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B24 RID: 11044 RVA: 0x00054A69 File Offset: 0x00052C69
			internal RunePlantHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B25 RID: 11045 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B26 RID: 11046 RVA: 0x00054A81 File Offset: 0x00052C81
			internal static StatusCode.RunePlantHybrid1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RunePlantHybrid1 runePlantHybrid = new StatusCode.RunePlantHybrid1(path);
				runePlantHybrid.Replace(reader, false);
				return runePlantHybrid;
			}

			// Token: 0x06002B27 RID: 11047 RVA: 0x00054A94 File Offset: 0x00052C94
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B28 RID: 11048 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B29 RID: 11049 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B2A RID: 11050 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B2B RID: 11051 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B2C RID: 11052 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B2D RID: 11053 RVA: 0x00054AAC File Offset: 0x00052CAC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RunePlantHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RunePlantHybrid1> e = new FieldUpdateEventArgs<TValue, StatusCode.RunePlantHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A8 RID: 936
		public sealed class RuneAquaUtility1 : IState
		{
			// Token: 0x1700099C RID: 2460
			// (get) Token: 0x06002B2E RID: 11054 RVA: 0x00054AD5 File Offset: 0x00052CD5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B2F RID: 11055 RVA: 0x00054ADD File Offset: 0x00052CDD
			internal RuneAquaUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B30 RID: 11056 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B31 RID: 11057 RVA: 0x00054AF5 File Offset: 0x00052CF5
			internal static StatusCode.RuneAquaUtility1 Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RuneAquaUtility1 runeAquaUtility = new StatusCode.RuneAquaUtility1(path);
				runeAquaUtility.Replace(reader, false);
				return runeAquaUtility;
			}

			// Token: 0x06002B32 RID: 11058 RVA: 0x00054B08 File Offset: 0x00052D08
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B33 RID: 11059 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B34 RID: 11060 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B35 RID: 11061 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B36 RID: 11062 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B37 RID: 11063 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B38 RID: 11064 RVA: 0x00054B20 File Offset: 0x00052D20
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RuneAquaUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RuneAquaUtility1> e = new FieldUpdateEventArgs<TValue, StatusCode.RuneAquaUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003A9 RID: 937
		public sealed class RemoveLeaf : IState
		{
			// Token: 0x1700099D RID: 2461
			// (get) Token: 0x06002B39 RID: 11065 RVA: 0x00054B49 File Offset: 0x00052D49
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B3A RID: 11066 RVA: 0x00054B51 File Offset: 0x00052D51
			internal RemoveLeaf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B3B RID: 11067 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B3C RID: 11068 RVA: 0x00054B69 File Offset: 0x00052D69
			internal static StatusCode.RemoveLeaf Deserialize(IReader reader, Path path = null)
			{
				StatusCode.RemoveLeaf removeLeaf = new StatusCode.RemoveLeaf(path);
				removeLeaf.Replace(reader, false);
				return removeLeaf;
			}

			// Token: 0x06002B3D RID: 11069 RVA: 0x00054B7C File Offset: 0x00052D7C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B3E RID: 11070 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B3F RID: 11071 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B40 RID: 11072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B41 RID: 11073 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B42 RID: 11074 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B43 RID: 11075 RVA: 0x00054B94 File Offset: 0x00052D94
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.RemoveLeaf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.RemoveLeaf> e = new FieldUpdateEventArgs<TValue, StatusCode.RemoveLeaf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003AA RID: 938
		public sealed class ShieldBoostPct : IState
		{
			// Token: 0x1700099E RID: 2462
			// (get) Token: 0x06002B44 RID: 11076 RVA: 0x00054BBD File Offset: 0x00052DBD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B45 RID: 11077 RVA: 0x00054BC5 File Offset: 0x00052DC5
			internal ShieldBoostPct(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B46 RID: 11078 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B47 RID: 11079 RVA: 0x00054BDD File Offset: 0x00052DDD
			internal static StatusCode.ShieldBoostPct Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldBoostPct shieldBoostPct = new StatusCode.ShieldBoostPct(path);
				shieldBoostPct.Replace(reader, false);
				return shieldBoostPct;
			}

			// Token: 0x06002B48 RID: 11080 RVA: 0x00054BF0 File Offset: 0x00052DF0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B49 RID: 11081 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B4A RID: 11082 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B4B RID: 11083 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B4C RID: 11084 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B4D RID: 11085 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B4E RID: 11086 RVA: 0x00054C08 File Offset: 0x00052E08
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldBoostPct>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldBoostPct> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldBoostPct>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003AB RID: 939
		public sealed class BloodMoonActivation : IState
		{
			// Token: 0x1700099F RID: 2463
			// (get) Token: 0x06002B4F RID: 11087 RVA: 0x00054C31 File Offset: 0x00052E31
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B50 RID: 11088 RVA: 0x00054C39 File Offset: 0x00052E39
			internal BloodMoonActivation(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B51 RID: 11089 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B52 RID: 11090 RVA: 0x00054C51 File Offset: 0x00052E51
			internal static StatusCode.BloodMoonActivation Deserialize(IReader reader, Path path = null)
			{
				StatusCode.BloodMoonActivation bloodMoonActivation = new StatusCode.BloodMoonActivation(path);
				bloodMoonActivation.Replace(reader, false);
				return bloodMoonActivation;
			}

			// Token: 0x06002B53 RID: 11091 RVA: 0x00054C64 File Offset: 0x00052E64
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B54 RID: 11092 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B55 RID: 11093 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B56 RID: 11094 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B57 RID: 11095 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B58 RID: 11096 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B59 RID: 11097 RVA: 0x00054C7C File Offset: 0x00052E7C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.BloodMoonActivation>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.BloodMoonActivation> e = new FieldUpdateEventArgs<TValue, StatusCode.BloodMoonActivation>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003AC RID: 940
		public sealed class BleedHpAbove : IState
		{
			// Token: 0x170009A0 RID: 2464
			// (get) Token: 0x06002B5A RID: 11098 RVA: 0x00054CA5 File Offset: 0x00052EA5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B5B RID: 11099 RVA: 0x00054CAD File Offset: 0x00052EAD
			internal BleedHpAbove(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B5C RID: 11100 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B5D RID: 11101 RVA: 0x00054CC5 File Offset: 0x00052EC5
			internal static StatusCode.BleedHpAbove Deserialize(IReader reader, Path path = null)
			{
				StatusCode.BleedHpAbove bleedHpAbove = new StatusCode.BleedHpAbove(path);
				bleedHpAbove.Replace(reader, false);
				return bleedHpAbove;
			}

			// Token: 0x06002B5E RID: 11102 RVA: 0x00054CD8 File Offset: 0x00052ED8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B5F RID: 11103 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B60 RID: 11104 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B61 RID: 11105 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B62 RID: 11106 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B63 RID: 11107 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B64 RID: 11108 RVA: 0x00054CF0 File Offset: 0x00052EF0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.BleedHpAbove>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.BleedHpAbove> e = new FieldUpdateEventArgs<TValue, StatusCode.BleedHpAbove>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003AD RID: 941
		public sealed class SingleAttackBoost : IState
		{
			// Token: 0x170009A1 RID: 2465
			// (get) Token: 0x06002B65 RID: 11109 RVA: 0x00054D19 File Offset: 0x00052F19
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B66 RID: 11110 RVA: 0x00054D21 File Offset: 0x00052F21
			internal SingleAttackBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B67 RID: 11111 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B68 RID: 11112 RVA: 0x00054D39 File Offset: 0x00052F39
			internal static StatusCode.SingleAttackBoost Deserialize(IReader reader, Path path = null)
			{
				StatusCode.SingleAttackBoost singleAttackBoost = new StatusCode.SingleAttackBoost(path);
				singleAttackBoost.Replace(reader, false);
				return singleAttackBoost;
			}

			// Token: 0x06002B69 RID: 11113 RVA: 0x00054D4C File Offset: 0x00052F4C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B6A RID: 11114 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B6B RID: 11115 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B6C RID: 11116 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B6D RID: 11117 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B6E RID: 11118 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B6F RID: 11119 RVA: 0x00054D64 File Offset: 0x00052F64
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.SingleAttackBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.SingleAttackBoost> e = new FieldUpdateEventArgs<TValue, StatusCode.SingleAttackBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003AE RID: 942
		public sealed class ShieldBrokenDamageBoostTeammates : IState
		{
			// Token: 0x170009A2 RID: 2466
			// (get) Token: 0x06002B70 RID: 11120 RVA: 0x00054D8D File Offset: 0x00052F8D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B71 RID: 11121 RVA: 0x00054D95 File Offset: 0x00052F95
			internal ShieldBrokenDamageBoostTeammates(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B72 RID: 11122 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B73 RID: 11123 RVA: 0x00054DAD File Offset: 0x00052FAD
			internal static StatusCode.ShieldBrokenDamageBoostTeammates Deserialize(IReader reader, Path path = null)
			{
				StatusCode.ShieldBrokenDamageBoostTeammates shieldBrokenDamageBoostTeammates = new StatusCode.ShieldBrokenDamageBoostTeammates(path);
				shieldBrokenDamageBoostTeammates.Replace(reader, false);
				return shieldBrokenDamageBoostTeammates;
			}

			// Token: 0x06002B74 RID: 11124 RVA: 0x00054DC0 File Offset: 0x00052FC0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B75 RID: 11125 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B76 RID: 11126 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B77 RID: 11127 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B78 RID: 11128 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B79 RID: 11129 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B7A RID: 11130 RVA: 0x00054DD8 File Offset: 0x00052FD8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.ShieldBrokenDamageBoostTeammates>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.ShieldBrokenDamageBoostTeammates> e = new FieldUpdateEventArgs<TValue, StatusCode.ShieldBrokenDamageBoostTeammates>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003AF RID: 943
		public sealed class AttackedSelfDamageBoostTeammates : IState
		{
			// Token: 0x170009A3 RID: 2467
			// (get) Token: 0x06002B7B RID: 11131 RVA: 0x00054E01 File Offset: 0x00053001
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B7C RID: 11132 RVA: 0x00054E09 File Offset: 0x00053009
			internal AttackedSelfDamageBoostTeammates(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B7D RID: 11133 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B7E RID: 11134 RVA: 0x00054E21 File Offset: 0x00053021
			internal static StatusCode.AttackedSelfDamageBoostTeammates Deserialize(IReader reader, Path path = null)
			{
				StatusCode.AttackedSelfDamageBoostTeammates attackedSelfDamageBoostTeammates = new StatusCode.AttackedSelfDamageBoostTeammates(path);
				attackedSelfDamageBoostTeammates.Replace(reader, false);
				return attackedSelfDamageBoostTeammates;
			}

			// Token: 0x06002B7F RID: 11135 RVA: 0x00054E34 File Offset: 0x00053034
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B80 RID: 11136 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B81 RID: 11137 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B82 RID: 11138 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B83 RID: 11139 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B84 RID: 11140 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B85 RID: 11141 RVA: 0x00054E4C File Offset: 0x0005304C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.AttackedSelfDamageBoostTeammates>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.AttackedSelfDamageBoostTeammates> e = new FieldUpdateEventArgs<TValue, StatusCode.AttackedSelfDamageBoostTeammates>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003B0 RID: 944
		public sealed class TutorialPve : IState
		{
			// Token: 0x170009A4 RID: 2468
			// (get) Token: 0x06002B86 RID: 11142 RVA: 0x00054E75 File Offset: 0x00053075
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002B87 RID: 11143 RVA: 0x00054E7D File Offset: 0x0005307D
			internal TutorialPve(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002B88 RID: 11144 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002B89 RID: 11145 RVA: 0x00054E95 File Offset: 0x00053095
			internal static StatusCode.TutorialPve Deserialize(IReader reader, Path path = null)
			{
				StatusCode.TutorialPve tutorialPve = new StatusCode.TutorialPve(path);
				tutorialPve.Replace(reader, false);
				return tutorialPve;
			}

			// Token: 0x06002B8A RID: 11146 RVA: 0x00054EA8 File Offset: 0x000530A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002B8B RID: 11147 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002B8C RID: 11148 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002B8D RID: 11149 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B8E RID: 11150 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B8F RID: 11151 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002B90 RID: 11152 RVA: 0x00054EC0 File Offset: 0x000530C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusCode.TutorialPve>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusCode.TutorialPve> e = new FieldUpdateEventArgs<TValue, StatusCode.TutorialPve>(tag, newValue, oldValue, this);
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
