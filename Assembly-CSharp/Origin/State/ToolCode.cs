using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020003B3 RID: 947
	public sealed class ToolCode : IEnumState, IState
	{
		// Token: 0x06002C27 RID: 11303 RVA: 0x00056578 File Offset: 0x00054778
		[return: TupleElementNames(new string[]
		{
			"partClass",
			"partType",
			"partValue"
		})]
		public ValueTuple<string, string, uint> GetPartInfo()
		{
			string name = this.Variant.GetType().Name;
			return new ValueTuple<string, string, uint>("tool", name.ToLower(), 2U);
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06002C28 RID: 11304 RVA: 0x000565A7 File Offset: 0x000547A7
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06002C29 RID: 11305 RVA: 0x000565AF File Offset: 0x000547AF
		// (set) Token: 0x06002C2A RID: 11306 RVA: 0x000565B7 File Offset: 0x000547B7
		public uint Tag { get; set; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x000565C0 File Offset: 0x000547C0
		// (set) Token: 0x06002C2C RID: 11308 RVA: 0x000565C8 File Offset: 0x000547C8
		public IState Variant { get; set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06002C2D RID: 11309 RVA: 0x000565D1 File Offset: 0x000547D1
		[JsonIgnore]
		public ToolCode.LumberShield LumberShieldVariant
		{
			get
			{
				return this.Variant as ToolCode.LumberShield;
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06002C2E RID: 11310 RVA: 0x000565DE File Offset: 0x000547DE
		[JsonIgnore]
		public ToolCode.Strawberry StrawberryVariant
		{
			get
			{
				return this.Variant as ToolCode.Strawberry;
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06002C2F RID: 11311 RVA: 0x000565EB File Offset: 0x000547EB
		[JsonIgnore]
		public ToolCode.PureWater PureWaterVariant
		{
			get
			{
				return this.Variant as ToolCode.PureWater;
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06002C30 RID: 11312 RVA: 0x000565F8 File Offset: 0x000547F8
		[JsonIgnore]
		public ToolCode.Jinx JinxVariant
		{
			get
			{
				return this.Variant as ToolCode.Jinx;
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06002C31 RID: 11313 RVA: 0x00056605 File Offset: 0x00054805
		[JsonIgnore]
		public ToolCode.Goo GooVariant
		{
			get
			{
				return this.Variant as ToolCode.Goo;
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06002C32 RID: 11314 RVA: 0x00056612 File Offset: 0x00054812
		[JsonIgnore]
		public ToolCode.Burn BurnVariant
		{
			get
			{
				return this.Variant as ToolCode.Burn;
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06002C33 RID: 11315 RVA: 0x0005661F File Offset: 0x0005481F
		[JsonIgnore]
		public ToolCode.Shuriken ShurikenVariant
		{
			get
			{
				return this.Variant as ToolCode.Shuriken;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06002C34 RID: 11316 RVA: 0x0005662C File Offset: 0x0005482C
		[JsonIgnore]
		public ToolCode.Confused ConfusedVariant
		{
			get
			{
				return this.Variant as ToolCode.Confused;
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06002C35 RID: 11317 RVA: 0x00056639 File Offset: 0x00054839
		[JsonIgnore]
		public ToolCode.Dazed DazedVariant
		{
			get
			{
				return this.Variant as ToolCode.Dazed;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06002C36 RID: 11318 RVA: 0x00056646 File Offset: 0x00054846
		[JsonIgnore]
		public ToolCode.Scorch ScorchVariant
		{
			get
			{
				return this.Variant as ToolCode.Scorch;
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06002C37 RID: 11319 RVA: 0x00056653 File Offset: 0x00054853
		[JsonIgnore]
		public ToolCode.Void VoidVariant
		{
			get
			{
				return this.Variant as ToolCode.Void;
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06002C38 RID: 11320 RVA: 0x00056660 File Offset: 0x00054860
		[JsonIgnore]
		public ToolCode.EnergyCoin EnergyCoinVariant
		{
			get
			{
				return this.Variant as ToolCode.EnergyCoin;
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06002C39 RID: 11321 RVA: 0x0005666D File Offset: 0x0005486D
		[JsonIgnore]
		public ToolCode.ForestBreath ForestBreathVariant
		{
			get
			{
				return this.Variant as ToolCode.ForestBreath;
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06002C3A RID: 11322 RVA: 0x0005667A File Offset: 0x0005487A
		[JsonIgnore]
		public ToolCode.ForestWrath ForestWrathVariant
		{
			get
			{
				return this.Variant as ToolCode.ForestWrath;
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06002C3B RID: 11323 RVA: 0x00056687 File Offset: 0x00054887
		[JsonIgnore]
		public ToolCode.Mandarine MandarineVariant
		{
			get
			{
				return this.Variant as ToolCode.Mandarine;
			}
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06002C3C RID: 11324 RVA: 0x00056694 File Offset: 0x00054894
		[JsonIgnore]
		public ToolCode.Pacu PacuVariant
		{
			get
			{
				return this.Variant as ToolCode.Pacu;
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06002C3D RID: 11325 RVA: 0x000566A1 File Offset: 0x000548A1
		[JsonIgnore]
		public ToolCode.DeadAttack0 DeadAttack0Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadAttack0;
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06002C3E RID: 11326 RVA: 0x000566AE File Offset: 0x000548AE
		[JsonIgnore]
		public ToolCode.DeadAttack1 DeadAttack1Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadAttack1;
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06002C3F RID: 11327 RVA: 0x000566BB File Offset: 0x000548BB
		[JsonIgnore]
		public ToolCode.DeadAttack2 DeadAttack2Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadAttack2;
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06002C40 RID: 11328 RVA: 0x000566C8 File Offset: 0x000548C8
		[JsonIgnore]
		public ToolCode.DeadAttack3 DeadAttack3Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadAttack3;
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06002C41 RID: 11329 RVA: 0x000566D5 File Offset: 0x000548D5
		[JsonIgnore]
		public ToolCode.DeadSkill0 DeadSkill0Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadSkill0;
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x000566E2 File Offset: 0x000548E2
		[JsonIgnore]
		public ToolCode.DeadSkill1 DeadSkill1Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadSkill1;
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06002C43 RID: 11331 RVA: 0x000566EF File Offset: 0x000548EF
		[JsonIgnore]
		public ToolCode.DeadSkill2 DeadSkill2Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadSkill2;
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06002C44 RID: 11332 RVA: 0x000566FC File Offset: 0x000548FC
		[JsonIgnore]
		public ToolCode.DeadSkill3 DeadSkill3Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadSkill3;
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06002C45 RID: 11333 RVA: 0x00056709 File Offset: 0x00054909
		[JsonIgnore]
		public ToolCode.DeadSecret0 DeadSecret0Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadSecret0;
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x00056716 File Offset: 0x00054916
		[JsonIgnore]
		public ToolCode.DeadSecret1 DeadSecret1Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadSecret1;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06002C47 RID: 11335 RVA: 0x00056723 File Offset: 0x00054923
		[JsonIgnore]
		public ToolCode.DeadSecret2 DeadSecret2Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadSecret2;
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06002C48 RID: 11336 RVA: 0x00056730 File Offset: 0x00054930
		[JsonIgnore]
		public ToolCode.DeadSecret3 DeadSecret3Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadSecret3;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06002C49 RID: 11337 RVA: 0x0005673D File Offset: 0x0005493D
		[JsonIgnore]
		public ToolCode.DeadPower2 DeadPower2Variant
		{
			get
			{
				return this.Variant as ToolCode.DeadPower2;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002C4A RID: 11338 RVA: 0x0005674A File Offset: 0x0005494A
		[JsonIgnore]
		public ToolCode.FeatherDagger FeatherDaggerVariant
		{
			get
			{
				return this.Variant as ToolCode.FeatherDagger;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06002C4B RID: 11339 RVA: 0x00056757 File Offset: 0x00054957
		[JsonIgnore]
		public ToolCode.Detect DetectVariant
		{
			get
			{
				return this.Variant as ToolCode.Detect;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06002C4C RID: 11340 RVA: 0x00056764 File Offset: 0x00054964
		[JsonIgnore]
		public ToolCode.Purify PurifyVariant
		{
			get
			{
				return this.Variant as ToolCode.Purify;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06002C4D RID: 11341 RVA: 0x00056771 File Offset: 0x00054971
		[JsonIgnore]
		public ToolCode.Purge PurgeVariant
		{
			get
			{
				return this.Variant as ToolCode.Purge;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06002C4E RID: 11342 RVA: 0x0005677E File Offset: 0x0005497E
		[JsonIgnore]
		public ToolCode.GiantBubble GiantBubbleVariant
		{
			get
			{
				return this.Variant as ToolCode.GiantBubble;
			}
		}

		// Token: 0x06002C4F RID: 11343 RVA: 0x0005678B File Offset: 0x0005498B
		public ToolCode(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06002C50 RID: 11344 RVA: 0x00056798 File Offset: 0x00054998
		public ToolCode(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new ToolCode.LumberShield(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new ToolCode.Strawberry(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new ToolCode.PureWater(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new ToolCode.Jinx(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new ToolCode.Goo(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new ToolCode.Burn(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new ToolCode.Shuriken(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new ToolCode.Confused(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new ToolCode.Dazed(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new ToolCode.Scorch(this.Path.GetNested(10U));
				return;
			case 11U:
				this.Variant = new ToolCode.Void(this.Path.GetNested(11U));
				return;
			case 12U:
				this.Variant = new ToolCode.EnergyCoin(this.Path.GetNested(12U));
				return;
			case 13U:
				this.Variant = new ToolCode.ForestBreath(this.Path.GetNested(13U));
				return;
			case 14U:
				this.Variant = new ToolCode.ForestWrath(this.Path.GetNested(14U));
				return;
			case 15U:
				this.Variant = new ToolCode.Mandarine(this.Path.GetNested(15U));
				return;
			case 16U:
				this.Variant = new ToolCode.Pacu(this.Path.GetNested(16U));
				return;
			case 17U:
				this.Variant = new ToolCode.DeadAttack0(this.Path.GetNested(17U));
				return;
			case 18U:
				this.Variant = new ToolCode.DeadAttack1(this.Path.GetNested(18U));
				return;
			case 19U:
				this.Variant = new ToolCode.DeadAttack2(this.Path.GetNested(19U));
				return;
			case 20U:
				this.Variant = new ToolCode.DeadAttack3(this.Path.GetNested(20U));
				return;
			case 21U:
				this.Variant = new ToolCode.DeadSkill0(this.Path.GetNested(21U));
				return;
			case 22U:
				this.Variant = new ToolCode.DeadSkill1(this.Path.GetNested(22U));
				return;
			case 23U:
				this.Variant = new ToolCode.DeadSkill2(this.Path.GetNested(23U));
				return;
			case 24U:
				this.Variant = new ToolCode.DeadSkill3(this.Path.GetNested(24U));
				return;
			case 25U:
				this.Variant = new ToolCode.DeadSecret0(this.Path.GetNested(25U));
				return;
			case 26U:
				this.Variant = new ToolCode.DeadSecret1(this.Path.GetNested(26U));
				return;
			case 27U:
				this.Variant = new ToolCode.DeadSecret2(this.Path.GetNested(27U));
				return;
			case 28U:
				this.Variant = new ToolCode.DeadSecret3(this.Path.GetNested(28U));
				return;
			case 29U:
				this.Variant = new ToolCode.DeadPower2(this.Path.GetNested(29U));
				return;
			case 30U:
				this.Variant = new ToolCode.FeatherDagger(this.Path.GetNested(30U));
				return;
			case 31U:
				this.Variant = new ToolCode.Detect(this.Path.GetNested(31U));
				return;
			case 32U:
				this.Variant = new ToolCode.Purify(this.Path.GetNested(32U));
				return;
			case 33U:
				this.Variant = new ToolCode.Purge(this.Path.GetNested(33U));
				return;
			case 34U:
				this.Variant = new ToolCode.GiantBubble(this.Path.GetNested(34U));
				return;
			}
			this.Variant = new ToolCode.LumberShield(this.Path.GetNested(0U));
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x00056BBA File Offset: 0x00054DBA
		public static ToolCode NewLumberShield(Path path = null)
		{
			return new ToolCode(path, 0U);
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x00056BC3 File Offset: 0x00054DC3
		public static ToolCode NewStrawberry(Path path = null)
		{
			return new ToolCode(path, 1U);
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x00056BCC File Offset: 0x00054DCC
		public static ToolCode NewPureWater(Path path = null)
		{
			return new ToolCode(path, 2U);
		}

		// Token: 0x06002C54 RID: 11348 RVA: 0x00056BD5 File Offset: 0x00054DD5
		public static ToolCode NewJinx(Path path = null)
		{
			return new ToolCode(path, 4U);
		}

		// Token: 0x06002C55 RID: 11349 RVA: 0x00056BDE File Offset: 0x00054DDE
		public static ToolCode NewGoo(Path path = null)
		{
			return new ToolCode(path, 5U);
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x00056BE7 File Offset: 0x00054DE7
		public static ToolCode NewBurn(Path path = null)
		{
			return new ToolCode(path, 6U);
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x00056BF0 File Offset: 0x00054DF0
		public static ToolCode NewShuriken(Path path = null)
		{
			return new ToolCode(path, 7U);
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x00056BF9 File Offset: 0x00054DF9
		public static ToolCode NewConfused(Path path = null)
		{
			return new ToolCode(path, 8U);
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x00056C02 File Offset: 0x00054E02
		public static ToolCode NewDazed(Path path = null)
		{
			return new ToolCode(path, 9U);
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x00056C0C File Offset: 0x00054E0C
		public static ToolCode NewScorch(Path path = null)
		{
			return new ToolCode(path, 10U);
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x00056C16 File Offset: 0x00054E16
		public static ToolCode NewVoid(Path path = null)
		{
			return new ToolCode(path, 11U);
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x00056C20 File Offset: 0x00054E20
		public static ToolCode NewEnergyCoin(Path path = null)
		{
			return new ToolCode(path, 12U);
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x00056C2A File Offset: 0x00054E2A
		public static ToolCode NewForestBreath(Path path = null)
		{
			return new ToolCode(path, 13U);
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x00056C34 File Offset: 0x00054E34
		public static ToolCode NewForestWrath(Path path = null)
		{
			return new ToolCode(path, 14U);
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x00056C3E File Offset: 0x00054E3E
		public static ToolCode NewMandarine(Path path = null)
		{
			return new ToolCode(path, 15U);
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x00056C48 File Offset: 0x00054E48
		public static ToolCode NewPacu(Path path = null)
		{
			return new ToolCode(path, 16U);
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x00056C52 File Offset: 0x00054E52
		public static ToolCode NewDeadAttack0(Path path = null)
		{
			return new ToolCode(path, 17U);
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x00056C5C File Offset: 0x00054E5C
		public static ToolCode NewDeadAttack1(Path path = null)
		{
			return new ToolCode(path, 18U);
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x00056C66 File Offset: 0x00054E66
		public static ToolCode NewDeadAttack2(Path path = null)
		{
			return new ToolCode(path, 19U);
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x00056C70 File Offset: 0x00054E70
		public static ToolCode NewDeadAttack3(Path path = null)
		{
			return new ToolCode(path, 20U);
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x00056C7A File Offset: 0x00054E7A
		public static ToolCode NewDeadSkill0(Path path = null)
		{
			return new ToolCode(path, 21U);
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x00056C84 File Offset: 0x00054E84
		public static ToolCode NewDeadSkill1(Path path = null)
		{
			return new ToolCode(path, 22U);
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x00056C8E File Offset: 0x00054E8E
		public static ToolCode NewDeadSkill2(Path path = null)
		{
			return new ToolCode(path, 23U);
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x00056C98 File Offset: 0x00054E98
		public static ToolCode NewDeadSkill3(Path path = null)
		{
			return new ToolCode(path, 24U);
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x00056CA2 File Offset: 0x00054EA2
		public static ToolCode NewDeadSecret0(Path path = null)
		{
			return new ToolCode(path, 25U);
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x00056CAC File Offset: 0x00054EAC
		public static ToolCode NewDeadSecret1(Path path = null)
		{
			return new ToolCode(path, 26U);
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x00056CB6 File Offset: 0x00054EB6
		public static ToolCode NewDeadSecret2(Path path = null)
		{
			return new ToolCode(path, 27U);
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x00056CC0 File Offset: 0x00054EC0
		public static ToolCode NewDeadSecret3(Path path = null)
		{
			return new ToolCode(path, 28U);
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x00056CCA File Offset: 0x00054ECA
		public static ToolCode NewDeadPower2(Path path = null)
		{
			return new ToolCode(path, 29U);
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x00056CD4 File Offset: 0x00054ED4
		public static ToolCode NewFeatherDagger(Path path = null)
		{
			return new ToolCode(path, 30U);
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x00056CDE File Offset: 0x00054EDE
		public static ToolCode NewDetect(Path path = null)
		{
			return new ToolCode(path, 31U);
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x00056CE8 File Offset: 0x00054EE8
		public static ToolCode NewPurify(Path path = null)
		{
			return new ToolCode(path, 32U);
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x00056CF2 File Offset: 0x00054EF2
		public static ToolCode NewPurge(Path path = null)
		{
			return new ToolCode(path, 33U);
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x00056CFC File Offset: 0x00054EFC
		public static ToolCode NewGiantBubble(Path path = null)
		{
			return new ToolCode(path, 34U);
		}

		// Token: 0x140001FB RID: 507
		// (add) Token: 0x06002C73 RID: 11379 RVA: 0x00056D08 File Offset: 0x00054F08
		// (remove) Token: 0x06002C74 RID: 11380 RVA: 0x00056D3C File Offset: 0x00054F3C
		public static event EventHandler<VariantUpdateEventArgs<ToolCode>> OnUpdate;

		// Token: 0x06002C75 RID: 11381 RVA: 0x00056D6F File Offset: 0x00054F6F
		public static void ClearUpdateHandlers()
		{
			ToolCode.OnUpdate = null;
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x00056D77 File Offset: 0x00054F77
		public static ToolCode Deserialize(IReader reader, Path path = null)
		{
			ToolCode toolCode = new ToolCode(path);
			toolCode.Replace(reader, false);
			return toolCode;
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x00056D88 File Offset: 0x00054F88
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
			}
			return null;
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x00056F23 File Offset: 0x00055123
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x00056F38 File Offset: 0x00055138
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, ToolCode.LumberShield.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, ToolCode.Strawberry.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, ToolCode.PureWater.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, ToolCode.Jinx.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, ToolCode.Goo.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, ToolCode.Burn.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, ToolCode.Shuriken.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, ToolCode.Confused.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, ToolCode.Dazed.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, ToolCode.Scorch.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, ToolCode.Void.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, ToolCode.EnergyCoin.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			case 13U:
				this.UpdateAndNotify(13U, ToolCode.ForestBreath.Deserialize(reader, this.Path.GetNested(13U)), shouldNotify);
				return;
			case 14U:
				this.UpdateAndNotify(14U, ToolCode.ForestWrath.Deserialize(reader, this.Path.GetNested(14U)), shouldNotify);
				return;
			case 15U:
				this.UpdateAndNotify(15U, ToolCode.Mandarine.Deserialize(reader, this.Path.GetNested(15U)), shouldNotify);
				return;
			case 16U:
				this.UpdateAndNotify(16U, ToolCode.Pacu.Deserialize(reader, this.Path.GetNested(16U)), shouldNotify);
				return;
			case 17U:
				this.UpdateAndNotify(17U, ToolCode.DeadAttack0.Deserialize(reader, this.Path.GetNested(17U)), shouldNotify);
				return;
			case 18U:
				this.UpdateAndNotify(18U, ToolCode.DeadAttack1.Deserialize(reader, this.Path.GetNested(18U)), shouldNotify);
				return;
			case 19U:
				this.UpdateAndNotify(19U, ToolCode.DeadAttack2.Deserialize(reader, this.Path.GetNested(19U)), shouldNotify);
				return;
			case 20U:
				this.UpdateAndNotify(20U, ToolCode.DeadAttack3.Deserialize(reader, this.Path.GetNested(20U)), shouldNotify);
				return;
			case 21U:
				this.UpdateAndNotify(21U, ToolCode.DeadSkill0.Deserialize(reader, this.Path.GetNested(21U)), shouldNotify);
				return;
			case 22U:
				this.UpdateAndNotify(22U, ToolCode.DeadSkill1.Deserialize(reader, this.Path.GetNested(22U)), shouldNotify);
				return;
			case 23U:
				this.UpdateAndNotify(23U, ToolCode.DeadSkill2.Deserialize(reader, this.Path.GetNested(23U)), shouldNotify);
				return;
			case 24U:
				this.UpdateAndNotify(24U, ToolCode.DeadSkill3.Deserialize(reader, this.Path.GetNested(24U)), shouldNotify);
				return;
			case 25U:
				this.UpdateAndNotify(25U, ToolCode.DeadSecret0.Deserialize(reader, this.Path.GetNested(25U)), shouldNotify);
				return;
			case 26U:
				this.UpdateAndNotify(26U, ToolCode.DeadSecret1.Deserialize(reader, this.Path.GetNested(26U)), shouldNotify);
				return;
			case 27U:
				this.UpdateAndNotify(27U, ToolCode.DeadSecret2.Deserialize(reader, this.Path.GetNested(27U)), shouldNotify);
				return;
			case 28U:
				this.UpdateAndNotify(28U, ToolCode.DeadSecret3.Deserialize(reader, this.Path.GetNested(28U)), shouldNotify);
				return;
			case 29U:
				this.UpdateAndNotify(29U, ToolCode.DeadPower2.Deserialize(reader, this.Path.GetNested(29U)), shouldNotify);
				return;
			case 30U:
				this.UpdateAndNotify(30U, ToolCode.FeatherDagger.Deserialize(reader, this.Path.GetNested(30U)), shouldNotify);
				return;
			case 31U:
				this.UpdateAndNotify(31U, ToolCode.Detect.Deserialize(reader, this.Path.GetNested(31U)), shouldNotify);
				return;
			case 32U:
				this.UpdateAndNotify(32U, ToolCode.Purify.Deserialize(reader, this.Path.GetNested(32U)), shouldNotify);
				return;
			case 33U:
				this.UpdateAndNotify(33U, ToolCode.Purge.Deserialize(reader, this.Path.GetNested(33U)), shouldNotify);
				return;
			case 34U:
				this.UpdateAndNotify(34U, ToolCode.GiantBubble.Deserialize(reader, this.Path.GetNested(34U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x000573D0 File Offset: 0x000555D0
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<ToolCode> e = new VariantUpdateEventArgs<ToolCode>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<ToolCode>> onUpdate = ToolCode.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04001000 RID: 4096
		public const uint LumberShieldTag = 0U;

		// Token: 0x04001001 RID: 4097
		public const uint StrawberryTag = 1U;

		// Token: 0x04001002 RID: 4098
		public const uint PureWaterTag = 2U;

		// Token: 0x04001003 RID: 4099
		public const uint JinxTag = 4U;

		// Token: 0x04001004 RID: 4100
		public const uint GooTag = 5U;

		// Token: 0x04001005 RID: 4101
		public const uint BurnTag = 6U;

		// Token: 0x04001006 RID: 4102
		public const uint ShurikenTag = 7U;

		// Token: 0x04001007 RID: 4103
		public const uint ConfusedTag = 8U;

		// Token: 0x04001008 RID: 4104
		public const uint DazedTag = 9U;

		// Token: 0x04001009 RID: 4105
		public const uint ScorchTag = 10U;

		// Token: 0x0400100A RID: 4106
		public const uint VoidTag = 11U;

		// Token: 0x0400100B RID: 4107
		public const uint EnergyCoinTag = 12U;

		// Token: 0x0400100C RID: 4108
		public const uint ForestBreathTag = 13U;

		// Token: 0x0400100D RID: 4109
		public const uint ForestWrathTag = 14U;

		// Token: 0x0400100E RID: 4110
		public const uint MandarineTag = 15U;

		// Token: 0x0400100F RID: 4111
		public const uint PacuTag = 16U;

		// Token: 0x04001010 RID: 4112
		public const uint DeadAttack0Tag = 17U;

		// Token: 0x04001011 RID: 4113
		public const uint DeadAttack1Tag = 18U;

		// Token: 0x04001012 RID: 4114
		public const uint DeadAttack2Tag = 19U;

		// Token: 0x04001013 RID: 4115
		public const uint DeadAttack3Tag = 20U;

		// Token: 0x04001014 RID: 4116
		public const uint DeadSkill0Tag = 21U;

		// Token: 0x04001015 RID: 4117
		public const uint DeadSkill1Tag = 22U;

		// Token: 0x04001016 RID: 4118
		public const uint DeadSkill2Tag = 23U;

		// Token: 0x04001017 RID: 4119
		public const uint DeadSkill3Tag = 24U;

		// Token: 0x04001018 RID: 4120
		public const uint DeadSecret0Tag = 25U;

		// Token: 0x04001019 RID: 4121
		public const uint DeadSecret1Tag = 26U;

		// Token: 0x0400101A RID: 4122
		public const uint DeadSecret2Tag = 27U;

		// Token: 0x0400101B RID: 4123
		public const uint DeadSecret3Tag = 28U;

		// Token: 0x0400101C RID: 4124
		public const uint DeadPower2Tag = 29U;

		// Token: 0x0400101D RID: 4125
		public const uint FeatherDaggerTag = 30U;

		// Token: 0x0400101E RID: 4126
		public const uint DetectTag = 31U;

		// Token: 0x0400101F RID: 4127
		public const uint PurifyTag = 32U;

		// Token: 0x04001020 RID: 4128
		public const uint PurgeTag = 33U;

		// Token: 0x04001021 RID: 4129
		public const uint GiantBubbleTag = 34U;

		// Token: 0x020003B4 RID: 948
		public sealed class LumberShield : IState
		{
			// Token: 0x170009EA RID: 2538
			// (get) Token: 0x06002C7E RID: 11390 RVA: 0x00057415 File Offset: 0x00055615
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002C7F RID: 11391 RVA: 0x0005741D File Offset: 0x0005561D
			internal LumberShield(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002C80 RID: 11392 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002C81 RID: 11393 RVA: 0x00057435 File Offset: 0x00055635
			internal static ToolCode.LumberShield Deserialize(IReader reader, Path path = null)
			{
				ToolCode.LumberShield lumberShield = new ToolCode.LumberShield(path);
				lumberShield.Replace(reader, false);
				return lumberShield;
			}

			// Token: 0x06002C82 RID: 11394 RVA: 0x00057448 File Offset: 0x00055648
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002C83 RID: 11395 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002C84 RID: 11396 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002C85 RID: 11397 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002C86 RID: 11398 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002C87 RID: 11399 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002C88 RID: 11400 RVA: 0x00057460 File Offset: 0x00055660
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.LumberShield>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.LumberShield> e = new FieldUpdateEventArgs<TValue, ToolCode.LumberShield>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003B5 RID: 949
		public sealed class Strawberry : IState
		{
			// Token: 0x170009EB RID: 2539
			// (get) Token: 0x06002C89 RID: 11401 RVA: 0x00057489 File Offset: 0x00055689
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002C8A RID: 11402 RVA: 0x00057491 File Offset: 0x00055691
			internal Strawberry(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002C8B RID: 11403 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002C8C RID: 11404 RVA: 0x000574A9 File Offset: 0x000556A9
			internal static ToolCode.Strawberry Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Strawberry strawberry = new ToolCode.Strawberry(path);
				strawberry.Replace(reader, false);
				return strawberry;
			}

			// Token: 0x06002C8D RID: 11405 RVA: 0x000574BC File Offset: 0x000556BC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002C8E RID: 11406 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002C8F RID: 11407 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002C90 RID: 11408 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002C91 RID: 11409 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002C92 RID: 11410 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002C93 RID: 11411 RVA: 0x000574D4 File Offset: 0x000556D4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Strawberry>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Strawberry> e = new FieldUpdateEventArgs<TValue, ToolCode.Strawberry>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003B6 RID: 950
		public sealed class PureWater : IState
		{
			// Token: 0x170009EC RID: 2540
			// (get) Token: 0x06002C94 RID: 11412 RVA: 0x000574FD File Offset: 0x000556FD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002C95 RID: 11413 RVA: 0x00057505 File Offset: 0x00055705
			internal PureWater(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002C96 RID: 11414 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002C97 RID: 11415 RVA: 0x0005751D File Offset: 0x0005571D
			internal static ToolCode.PureWater Deserialize(IReader reader, Path path = null)
			{
				ToolCode.PureWater pureWater = new ToolCode.PureWater(path);
				pureWater.Replace(reader, false);
				return pureWater;
			}

			// Token: 0x06002C98 RID: 11416 RVA: 0x00057530 File Offset: 0x00055730
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002C99 RID: 11417 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002C9A RID: 11418 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002C9B RID: 11419 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002C9C RID: 11420 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002C9D RID: 11421 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002C9E RID: 11422 RVA: 0x00057548 File Offset: 0x00055748
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.PureWater>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.PureWater> e = new FieldUpdateEventArgs<TValue, ToolCode.PureWater>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003B7 RID: 951
		public sealed class Jinx : IState
		{
			// Token: 0x170009ED RID: 2541
			// (get) Token: 0x06002C9F RID: 11423 RVA: 0x00057571 File Offset: 0x00055771
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002CA0 RID: 11424 RVA: 0x00057579 File Offset: 0x00055779
			internal Jinx(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002CA1 RID: 11425 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002CA2 RID: 11426 RVA: 0x00057591 File Offset: 0x00055791
			internal static ToolCode.Jinx Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Jinx jinx = new ToolCode.Jinx(path);
				jinx.Replace(reader, false);
				return jinx;
			}

			// Token: 0x06002CA3 RID: 11427 RVA: 0x000575A4 File Offset: 0x000557A4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002CA4 RID: 11428 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002CA5 RID: 11429 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002CA6 RID: 11430 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CA7 RID: 11431 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CA8 RID: 11432 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CA9 RID: 11433 RVA: 0x000575BC File Offset: 0x000557BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Jinx>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Jinx> e = new FieldUpdateEventArgs<TValue, ToolCode.Jinx>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003B8 RID: 952
		public sealed class Goo : IState
		{
			// Token: 0x170009EE RID: 2542
			// (get) Token: 0x06002CAA RID: 11434 RVA: 0x000575E5 File Offset: 0x000557E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002CAB RID: 11435 RVA: 0x000575ED File Offset: 0x000557ED
			internal Goo(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002CAC RID: 11436 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002CAD RID: 11437 RVA: 0x00057605 File Offset: 0x00055805
			internal static ToolCode.Goo Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Goo goo = new ToolCode.Goo(path);
				goo.Replace(reader, false);
				return goo;
			}

			// Token: 0x06002CAE RID: 11438 RVA: 0x00057618 File Offset: 0x00055818
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002CAF RID: 11439 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002CB0 RID: 11440 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002CB1 RID: 11441 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CB2 RID: 11442 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CB3 RID: 11443 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CB4 RID: 11444 RVA: 0x00057630 File Offset: 0x00055830
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Goo>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Goo> e = new FieldUpdateEventArgs<TValue, ToolCode.Goo>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003B9 RID: 953
		public sealed class Burn : IState
		{
			// Token: 0x170009EF RID: 2543
			// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x00057659 File Offset: 0x00055859
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002CB6 RID: 11446 RVA: 0x00057661 File Offset: 0x00055861
			internal Burn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002CB7 RID: 11447 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002CB8 RID: 11448 RVA: 0x00057679 File Offset: 0x00055879
			internal static ToolCode.Burn Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Burn burn = new ToolCode.Burn(path);
				burn.Replace(reader, false);
				return burn;
			}

			// Token: 0x06002CB9 RID: 11449 RVA: 0x0005768C File Offset: 0x0005588C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002CBA RID: 11450 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002CBB RID: 11451 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002CBC RID: 11452 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CBD RID: 11453 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CBE RID: 11454 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CBF RID: 11455 RVA: 0x000576A4 File Offset: 0x000558A4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Burn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Burn> e = new FieldUpdateEventArgs<TValue, ToolCode.Burn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003BA RID: 954
		public sealed class Shuriken : IState
		{
			// Token: 0x170009F0 RID: 2544
			// (get) Token: 0x06002CC0 RID: 11456 RVA: 0x000576CD File Offset: 0x000558CD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002CC1 RID: 11457 RVA: 0x000576D5 File Offset: 0x000558D5
			internal Shuriken(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002CC2 RID: 11458 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002CC3 RID: 11459 RVA: 0x000576ED File Offset: 0x000558ED
			internal static ToolCode.Shuriken Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Shuriken shuriken = new ToolCode.Shuriken(path);
				shuriken.Replace(reader, false);
				return shuriken;
			}

			// Token: 0x06002CC4 RID: 11460 RVA: 0x00057700 File Offset: 0x00055900
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002CC5 RID: 11461 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002CC6 RID: 11462 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002CC7 RID: 11463 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CC8 RID: 11464 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CC9 RID: 11465 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CCA RID: 11466 RVA: 0x00057718 File Offset: 0x00055918
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Shuriken>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Shuriken> e = new FieldUpdateEventArgs<TValue, ToolCode.Shuriken>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003BB RID: 955
		public sealed class Confused : IState
		{
			// Token: 0x170009F1 RID: 2545
			// (get) Token: 0x06002CCB RID: 11467 RVA: 0x00057741 File Offset: 0x00055941
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002CCC RID: 11468 RVA: 0x00057749 File Offset: 0x00055949
			internal Confused(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002CCD RID: 11469 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002CCE RID: 11470 RVA: 0x00057761 File Offset: 0x00055961
			internal static ToolCode.Confused Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Confused confused = new ToolCode.Confused(path);
				confused.Replace(reader, false);
				return confused;
			}

			// Token: 0x06002CCF RID: 11471 RVA: 0x00057774 File Offset: 0x00055974
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002CD0 RID: 11472 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002CD1 RID: 11473 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002CD2 RID: 11474 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CD3 RID: 11475 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CD4 RID: 11476 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CD5 RID: 11477 RVA: 0x0005778C File Offset: 0x0005598C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Confused>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Confused> e = new FieldUpdateEventArgs<TValue, ToolCode.Confused>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003BC RID: 956
		public sealed class Dazed : IState
		{
			// Token: 0x170009F2 RID: 2546
			// (get) Token: 0x06002CD6 RID: 11478 RVA: 0x000577B5 File Offset: 0x000559B5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002CD7 RID: 11479 RVA: 0x000577BD File Offset: 0x000559BD
			internal Dazed(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002CD8 RID: 11480 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002CD9 RID: 11481 RVA: 0x000577D5 File Offset: 0x000559D5
			internal static ToolCode.Dazed Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Dazed dazed = new ToolCode.Dazed(path);
				dazed.Replace(reader, false);
				return dazed;
			}

			// Token: 0x06002CDA RID: 11482 RVA: 0x000577E8 File Offset: 0x000559E8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002CDB RID: 11483 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002CDC RID: 11484 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002CDD RID: 11485 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CDE RID: 11486 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CDF RID: 11487 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CE0 RID: 11488 RVA: 0x00057800 File Offset: 0x00055A00
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Dazed>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Dazed> e = new FieldUpdateEventArgs<TValue, ToolCode.Dazed>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003BD RID: 957
		public sealed class Scorch : IState
		{
			// Token: 0x170009F3 RID: 2547
			// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x00057829 File Offset: 0x00055A29
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002CE2 RID: 11490 RVA: 0x00057831 File Offset: 0x00055A31
			internal Scorch(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002CE3 RID: 11491 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002CE4 RID: 11492 RVA: 0x00057849 File Offset: 0x00055A49
			internal static ToolCode.Scorch Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Scorch scorch = new ToolCode.Scorch(path);
				scorch.Replace(reader, false);
				return scorch;
			}

			// Token: 0x06002CE5 RID: 11493 RVA: 0x0005785C File Offset: 0x00055A5C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002CE6 RID: 11494 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002CE7 RID: 11495 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002CE8 RID: 11496 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CE9 RID: 11497 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CEA RID: 11498 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CEB RID: 11499 RVA: 0x00057874 File Offset: 0x00055A74
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Scorch>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Scorch> e = new FieldUpdateEventArgs<TValue, ToolCode.Scorch>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003BE RID: 958
		public sealed class Void : IState
		{
			// Token: 0x170009F4 RID: 2548
			// (get) Token: 0x06002CEC RID: 11500 RVA: 0x0005789D File Offset: 0x00055A9D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002CED RID: 11501 RVA: 0x000578A5 File Offset: 0x00055AA5
			internal Void(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002CEE RID: 11502 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002CEF RID: 11503 RVA: 0x000578BD File Offset: 0x00055ABD
			internal static ToolCode.Void Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Void @void = new ToolCode.Void(path);
				@void.Replace(reader, false);
				return @void;
			}

			// Token: 0x06002CF0 RID: 11504 RVA: 0x000578D0 File Offset: 0x00055AD0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002CF1 RID: 11505 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002CF2 RID: 11506 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002CF3 RID: 11507 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CF4 RID: 11508 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CF5 RID: 11509 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CF6 RID: 11510 RVA: 0x000578E8 File Offset: 0x00055AE8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Void>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Void> e = new FieldUpdateEventArgs<TValue, ToolCode.Void>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003BF RID: 959
		public sealed class EnergyCoin : IState
		{
			// Token: 0x170009F5 RID: 2549
			// (get) Token: 0x06002CF7 RID: 11511 RVA: 0x00057911 File Offset: 0x00055B11
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002CF8 RID: 11512 RVA: 0x00057919 File Offset: 0x00055B19
			internal EnergyCoin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002CF9 RID: 11513 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002CFA RID: 11514 RVA: 0x00057931 File Offset: 0x00055B31
			internal static ToolCode.EnergyCoin Deserialize(IReader reader, Path path = null)
			{
				ToolCode.EnergyCoin energyCoin = new ToolCode.EnergyCoin(path);
				energyCoin.Replace(reader, false);
				return energyCoin;
			}

			// Token: 0x06002CFB RID: 11515 RVA: 0x00057944 File Offset: 0x00055B44
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002CFC RID: 11516 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002CFD RID: 11517 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002CFE RID: 11518 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002CFF RID: 11519 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D00 RID: 11520 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D01 RID: 11521 RVA: 0x0005795C File Offset: 0x00055B5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.EnergyCoin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.EnergyCoin> e = new FieldUpdateEventArgs<TValue, ToolCode.EnergyCoin>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C0 RID: 960
		public sealed class ForestBreath : IState
		{
			// Token: 0x170009F6 RID: 2550
			// (get) Token: 0x06002D02 RID: 11522 RVA: 0x00057985 File Offset: 0x00055B85
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D03 RID: 11523 RVA: 0x0005798D File Offset: 0x00055B8D
			internal ForestBreath(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D04 RID: 11524 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D05 RID: 11525 RVA: 0x000579A5 File Offset: 0x00055BA5
			internal static ToolCode.ForestBreath Deserialize(IReader reader, Path path = null)
			{
				ToolCode.ForestBreath forestBreath = new ToolCode.ForestBreath(path);
				forestBreath.Replace(reader, false);
				return forestBreath;
			}

			// Token: 0x06002D06 RID: 11526 RVA: 0x000579B8 File Offset: 0x00055BB8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D07 RID: 11527 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D08 RID: 11528 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D09 RID: 11529 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D0A RID: 11530 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D0B RID: 11531 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D0C RID: 11532 RVA: 0x000579D0 File Offset: 0x00055BD0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.ForestBreath>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.ForestBreath> e = new FieldUpdateEventArgs<TValue, ToolCode.ForestBreath>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C1 RID: 961
		public sealed class ForestWrath : IState
		{
			// Token: 0x170009F7 RID: 2551
			// (get) Token: 0x06002D0D RID: 11533 RVA: 0x000579F9 File Offset: 0x00055BF9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D0E RID: 11534 RVA: 0x00057A01 File Offset: 0x00055C01
			internal ForestWrath(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D0F RID: 11535 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D10 RID: 11536 RVA: 0x00057A19 File Offset: 0x00055C19
			internal static ToolCode.ForestWrath Deserialize(IReader reader, Path path = null)
			{
				ToolCode.ForestWrath forestWrath = new ToolCode.ForestWrath(path);
				forestWrath.Replace(reader, false);
				return forestWrath;
			}

			// Token: 0x06002D11 RID: 11537 RVA: 0x00057A2C File Offset: 0x00055C2C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D12 RID: 11538 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D13 RID: 11539 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D14 RID: 11540 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D15 RID: 11541 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D16 RID: 11542 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D17 RID: 11543 RVA: 0x00057A44 File Offset: 0x00055C44
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.ForestWrath>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.ForestWrath> e = new FieldUpdateEventArgs<TValue, ToolCode.ForestWrath>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C2 RID: 962
		public sealed class Mandarine : IState
		{
			// Token: 0x170009F8 RID: 2552
			// (get) Token: 0x06002D18 RID: 11544 RVA: 0x00057A6D File Offset: 0x00055C6D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D19 RID: 11545 RVA: 0x00057A75 File Offset: 0x00055C75
			internal Mandarine(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D1A RID: 11546 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D1B RID: 11547 RVA: 0x00057A8D File Offset: 0x00055C8D
			internal static ToolCode.Mandarine Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Mandarine mandarine = new ToolCode.Mandarine(path);
				mandarine.Replace(reader, false);
				return mandarine;
			}

			// Token: 0x06002D1C RID: 11548 RVA: 0x00057AA0 File Offset: 0x00055CA0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D1D RID: 11549 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D1E RID: 11550 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D1F RID: 11551 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D20 RID: 11552 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D21 RID: 11553 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D22 RID: 11554 RVA: 0x00057AB8 File Offset: 0x00055CB8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Mandarine>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Mandarine> e = new FieldUpdateEventArgs<TValue, ToolCode.Mandarine>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C3 RID: 963
		public sealed class Pacu : IState
		{
			// Token: 0x170009F9 RID: 2553
			// (get) Token: 0x06002D23 RID: 11555 RVA: 0x00057AE1 File Offset: 0x00055CE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D24 RID: 11556 RVA: 0x00057AE9 File Offset: 0x00055CE9
			internal Pacu(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D25 RID: 11557 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D26 RID: 11558 RVA: 0x00057B01 File Offset: 0x00055D01
			internal static ToolCode.Pacu Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Pacu pacu = new ToolCode.Pacu(path);
				pacu.Replace(reader, false);
				return pacu;
			}

			// Token: 0x06002D27 RID: 11559 RVA: 0x00057B14 File Offset: 0x00055D14
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D28 RID: 11560 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D29 RID: 11561 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D2A RID: 11562 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D2B RID: 11563 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D2C RID: 11564 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D2D RID: 11565 RVA: 0x00057B2C File Offset: 0x00055D2C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Pacu>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Pacu> e = new FieldUpdateEventArgs<TValue, ToolCode.Pacu>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C4 RID: 964
		public sealed class DeadAttack0 : IState
		{
			// Token: 0x170009FA RID: 2554
			// (get) Token: 0x06002D2E RID: 11566 RVA: 0x00057B55 File Offset: 0x00055D55
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D2F RID: 11567 RVA: 0x00057B5D File Offset: 0x00055D5D
			internal DeadAttack0(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D30 RID: 11568 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D31 RID: 11569 RVA: 0x00057B75 File Offset: 0x00055D75
			internal static ToolCode.DeadAttack0 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadAttack0 deadAttack = new ToolCode.DeadAttack0(path);
				deadAttack.Replace(reader, false);
				return deadAttack;
			}

			// Token: 0x06002D32 RID: 11570 RVA: 0x00057B88 File Offset: 0x00055D88
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D33 RID: 11571 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D34 RID: 11572 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D35 RID: 11573 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D36 RID: 11574 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D37 RID: 11575 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D38 RID: 11576 RVA: 0x00057BA0 File Offset: 0x00055DA0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadAttack0>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadAttack0> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadAttack0>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C5 RID: 965
		public sealed class DeadAttack1 : IState
		{
			// Token: 0x170009FB RID: 2555
			// (get) Token: 0x06002D39 RID: 11577 RVA: 0x00057BC9 File Offset: 0x00055DC9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D3A RID: 11578 RVA: 0x00057BD1 File Offset: 0x00055DD1
			internal DeadAttack1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D3B RID: 11579 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D3C RID: 11580 RVA: 0x00057BE9 File Offset: 0x00055DE9
			internal static ToolCode.DeadAttack1 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadAttack1 deadAttack = new ToolCode.DeadAttack1(path);
				deadAttack.Replace(reader, false);
				return deadAttack;
			}

			// Token: 0x06002D3D RID: 11581 RVA: 0x00057BFC File Offset: 0x00055DFC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D3E RID: 11582 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D3F RID: 11583 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D40 RID: 11584 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D41 RID: 11585 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D42 RID: 11586 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D43 RID: 11587 RVA: 0x00057C14 File Offset: 0x00055E14
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadAttack1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadAttack1> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadAttack1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C6 RID: 966
		public sealed class DeadAttack2 : IState
		{
			// Token: 0x170009FC RID: 2556
			// (get) Token: 0x06002D44 RID: 11588 RVA: 0x00057C3D File Offset: 0x00055E3D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D45 RID: 11589 RVA: 0x00057C45 File Offset: 0x00055E45
			internal DeadAttack2(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D46 RID: 11590 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D47 RID: 11591 RVA: 0x00057C5D File Offset: 0x00055E5D
			internal static ToolCode.DeadAttack2 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadAttack2 deadAttack = new ToolCode.DeadAttack2(path);
				deadAttack.Replace(reader, false);
				return deadAttack;
			}

			// Token: 0x06002D48 RID: 11592 RVA: 0x00057C70 File Offset: 0x00055E70
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D49 RID: 11593 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D4A RID: 11594 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D4B RID: 11595 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D4C RID: 11596 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D4D RID: 11597 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D4E RID: 11598 RVA: 0x00057C88 File Offset: 0x00055E88
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadAttack2>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadAttack2> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadAttack2>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C7 RID: 967
		public sealed class DeadAttack3 : IState
		{
			// Token: 0x170009FD RID: 2557
			// (get) Token: 0x06002D4F RID: 11599 RVA: 0x00057CB1 File Offset: 0x00055EB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D50 RID: 11600 RVA: 0x00057CB9 File Offset: 0x00055EB9
			internal DeadAttack3(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D51 RID: 11601 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D52 RID: 11602 RVA: 0x00057CD1 File Offset: 0x00055ED1
			internal static ToolCode.DeadAttack3 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadAttack3 deadAttack = new ToolCode.DeadAttack3(path);
				deadAttack.Replace(reader, false);
				return deadAttack;
			}

			// Token: 0x06002D53 RID: 11603 RVA: 0x00057CE4 File Offset: 0x00055EE4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D54 RID: 11604 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D55 RID: 11605 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D56 RID: 11606 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D57 RID: 11607 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D58 RID: 11608 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D59 RID: 11609 RVA: 0x00057CFC File Offset: 0x00055EFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadAttack3>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadAttack3> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadAttack3>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C8 RID: 968
		public sealed class DeadSkill0 : IState
		{
			// Token: 0x170009FE RID: 2558
			// (get) Token: 0x06002D5A RID: 11610 RVA: 0x00057D25 File Offset: 0x00055F25
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D5B RID: 11611 RVA: 0x00057D2D File Offset: 0x00055F2D
			internal DeadSkill0(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D5C RID: 11612 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D5D RID: 11613 RVA: 0x00057D45 File Offset: 0x00055F45
			internal static ToolCode.DeadSkill0 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadSkill0 deadSkill = new ToolCode.DeadSkill0(path);
				deadSkill.Replace(reader, false);
				return deadSkill;
			}

			// Token: 0x06002D5E RID: 11614 RVA: 0x00057D58 File Offset: 0x00055F58
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D5F RID: 11615 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D60 RID: 11616 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D61 RID: 11617 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D62 RID: 11618 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D63 RID: 11619 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D64 RID: 11620 RVA: 0x00057D70 File Offset: 0x00055F70
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadSkill0>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadSkill0> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadSkill0>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003C9 RID: 969
		public sealed class DeadSkill1 : IState
		{
			// Token: 0x170009FF RID: 2559
			// (get) Token: 0x06002D65 RID: 11621 RVA: 0x00057D99 File Offset: 0x00055F99
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D66 RID: 11622 RVA: 0x00057DA1 File Offset: 0x00055FA1
			internal DeadSkill1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D67 RID: 11623 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D68 RID: 11624 RVA: 0x00057DB9 File Offset: 0x00055FB9
			internal static ToolCode.DeadSkill1 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadSkill1 deadSkill = new ToolCode.DeadSkill1(path);
				deadSkill.Replace(reader, false);
				return deadSkill;
			}

			// Token: 0x06002D69 RID: 11625 RVA: 0x00057DCC File Offset: 0x00055FCC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D6A RID: 11626 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D6B RID: 11627 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D6C RID: 11628 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D6D RID: 11629 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D6E RID: 11630 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D6F RID: 11631 RVA: 0x00057DE4 File Offset: 0x00055FE4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadSkill1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadSkill1> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadSkill1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003CA RID: 970
		public sealed class DeadSkill2 : IState
		{
			// Token: 0x17000A00 RID: 2560
			// (get) Token: 0x06002D70 RID: 11632 RVA: 0x00057E0D File Offset: 0x0005600D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D71 RID: 11633 RVA: 0x00057E15 File Offset: 0x00056015
			internal DeadSkill2(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D72 RID: 11634 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D73 RID: 11635 RVA: 0x00057E2D File Offset: 0x0005602D
			internal static ToolCode.DeadSkill2 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadSkill2 deadSkill = new ToolCode.DeadSkill2(path);
				deadSkill.Replace(reader, false);
				return deadSkill;
			}

			// Token: 0x06002D74 RID: 11636 RVA: 0x00057E40 File Offset: 0x00056040
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D75 RID: 11637 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D76 RID: 11638 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D77 RID: 11639 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D78 RID: 11640 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D79 RID: 11641 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D7A RID: 11642 RVA: 0x00057E58 File Offset: 0x00056058
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadSkill2>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadSkill2> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadSkill2>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003CB RID: 971
		public sealed class DeadSkill3 : IState
		{
			// Token: 0x17000A01 RID: 2561
			// (get) Token: 0x06002D7B RID: 11643 RVA: 0x00057E81 File Offset: 0x00056081
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D7C RID: 11644 RVA: 0x00057E89 File Offset: 0x00056089
			internal DeadSkill3(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D7D RID: 11645 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D7E RID: 11646 RVA: 0x00057EA1 File Offset: 0x000560A1
			internal static ToolCode.DeadSkill3 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadSkill3 deadSkill = new ToolCode.DeadSkill3(path);
				deadSkill.Replace(reader, false);
				return deadSkill;
			}

			// Token: 0x06002D7F RID: 11647 RVA: 0x00057EB4 File Offset: 0x000560B4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D80 RID: 11648 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D81 RID: 11649 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D82 RID: 11650 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D83 RID: 11651 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D84 RID: 11652 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D85 RID: 11653 RVA: 0x00057ECC File Offset: 0x000560CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadSkill3>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadSkill3> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadSkill3>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003CC RID: 972
		public sealed class DeadSecret0 : IState
		{
			// Token: 0x17000A02 RID: 2562
			// (get) Token: 0x06002D86 RID: 11654 RVA: 0x00057EF5 File Offset: 0x000560F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D87 RID: 11655 RVA: 0x00057EFD File Offset: 0x000560FD
			internal DeadSecret0(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D88 RID: 11656 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D89 RID: 11657 RVA: 0x00057F15 File Offset: 0x00056115
			internal static ToolCode.DeadSecret0 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadSecret0 deadSecret = new ToolCode.DeadSecret0(path);
				deadSecret.Replace(reader, false);
				return deadSecret;
			}

			// Token: 0x06002D8A RID: 11658 RVA: 0x00057F28 File Offset: 0x00056128
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D8B RID: 11659 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D8C RID: 11660 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D8D RID: 11661 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D8E RID: 11662 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D8F RID: 11663 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D90 RID: 11664 RVA: 0x00057F40 File Offset: 0x00056140
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadSecret0>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadSecret0> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadSecret0>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003CD RID: 973
		public sealed class DeadSecret1 : IState
		{
			// Token: 0x17000A03 RID: 2563
			// (get) Token: 0x06002D91 RID: 11665 RVA: 0x00057F69 File Offset: 0x00056169
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D92 RID: 11666 RVA: 0x00057F71 File Offset: 0x00056171
			internal DeadSecret1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D93 RID: 11667 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D94 RID: 11668 RVA: 0x00057F89 File Offset: 0x00056189
			internal static ToolCode.DeadSecret1 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadSecret1 deadSecret = new ToolCode.DeadSecret1(path);
				deadSecret.Replace(reader, false);
				return deadSecret;
			}

			// Token: 0x06002D95 RID: 11669 RVA: 0x00057F9C File Offset: 0x0005619C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002D96 RID: 11670 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002D97 RID: 11671 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002D98 RID: 11672 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D99 RID: 11673 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D9A RID: 11674 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002D9B RID: 11675 RVA: 0x00057FB4 File Offset: 0x000561B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadSecret1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadSecret1> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadSecret1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003CE RID: 974
		public sealed class DeadSecret2 : IState
		{
			// Token: 0x17000A04 RID: 2564
			// (get) Token: 0x06002D9C RID: 11676 RVA: 0x00057FDD File Offset: 0x000561DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002D9D RID: 11677 RVA: 0x00057FE5 File Offset: 0x000561E5
			internal DeadSecret2(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002D9E RID: 11678 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002D9F RID: 11679 RVA: 0x00057FFD File Offset: 0x000561FD
			internal static ToolCode.DeadSecret2 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadSecret2 deadSecret = new ToolCode.DeadSecret2(path);
				deadSecret.Replace(reader, false);
				return deadSecret;
			}

			// Token: 0x06002DA0 RID: 11680 RVA: 0x00058010 File Offset: 0x00056210
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002DA1 RID: 11681 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002DA2 RID: 11682 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002DA3 RID: 11683 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DA4 RID: 11684 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DA5 RID: 11685 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DA6 RID: 11686 RVA: 0x00058028 File Offset: 0x00056228
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadSecret2>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadSecret2> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadSecret2>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003CF RID: 975
		public sealed class DeadSecret3 : IState
		{
			// Token: 0x17000A05 RID: 2565
			// (get) Token: 0x06002DA7 RID: 11687 RVA: 0x00058051 File Offset: 0x00056251
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002DA8 RID: 11688 RVA: 0x00058059 File Offset: 0x00056259
			internal DeadSecret3(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002DA9 RID: 11689 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002DAA RID: 11690 RVA: 0x00058071 File Offset: 0x00056271
			internal static ToolCode.DeadSecret3 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadSecret3 deadSecret = new ToolCode.DeadSecret3(path);
				deadSecret.Replace(reader, false);
				return deadSecret;
			}

			// Token: 0x06002DAB RID: 11691 RVA: 0x00058084 File Offset: 0x00056284
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002DAC RID: 11692 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002DAD RID: 11693 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002DAE RID: 11694 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DAF RID: 11695 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DB0 RID: 11696 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DB1 RID: 11697 RVA: 0x0005809C File Offset: 0x0005629C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadSecret3>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadSecret3> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadSecret3>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003D0 RID: 976
		public sealed class DeadPower2 : IState
		{
			// Token: 0x17000A06 RID: 2566
			// (get) Token: 0x06002DB2 RID: 11698 RVA: 0x000580C5 File Offset: 0x000562C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002DB3 RID: 11699 RVA: 0x000580CD File Offset: 0x000562CD
			internal DeadPower2(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002DB4 RID: 11700 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002DB5 RID: 11701 RVA: 0x000580E5 File Offset: 0x000562E5
			internal static ToolCode.DeadPower2 Deserialize(IReader reader, Path path = null)
			{
				ToolCode.DeadPower2 deadPower = new ToolCode.DeadPower2(path);
				deadPower.Replace(reader, false);
				return deadPower;
			}

			// Token: 0x06002DB6 RID: 11702 RVA: 0x000580F8 File Offset: 0x000562F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002DB7 RID: 11703 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002DB8 RID: 11704 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002DB9 RID: 11705 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DBA RID: 11706 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DBB RID: 11707 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DBC RID: 11708 RVA: 0x00058110 File Offset: 0x00056310
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.DeadPower2>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.DeadPower2> e = new FieldUpdateEventArgs<TValue, ToolCode.DeadPower2>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003D1 RID: 977
		public sealed class FeatherDagger : IState
		{
			// Token: 0x17000A07 RID: 2567
			// (get) Token: 0x06002DBD RID: 11709 RVA: 0x00058139 File Offset: 0x00056339
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002DBE RID: 11710 RVA: 0x00058141 File Offset: 0x00056341
			internal FeatherDagger(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002DBF RID: 11711 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002DC0 RID: 11712 RVA: 0x00058159 File Offset: 0x00056359
			internal static ToolCode.FeatherDagger Deserialize(IReader reader, Path path = null)
			{
				ToolCode.FeatherDagger featherDagger = new ToolCode.FeatherDagger(path);
				featherDagger.Replace(reader, false);
				return featherDagger;
			}

			// Token: 0x06002DC1 RID: 11713 RVA: 0x0005816C File Offset: 0x0005636C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002DC2 RID: 11714 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002DC3 RID: 11715 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002DC4 RID: 11716 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DC5 RID: 11717 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DC6 RID: 11718 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DC7 RID: 11719 RVA: 0x00058184 File Offset: 0x00056384
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.FeatherDagger>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.FeatherDagger> e = new FieldUpdateEventArgs<TValue, ToolCode.FeatherDagger>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003D2 RID: 978
		public sealed class Detect : IState
		{
			// Token: 0x17000A08 RID: 2568
			// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x000581AD File Offset: 0x000563AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002DC9 RID: 11721 RVA: 0x000581B5 File Offset: 0x000563B5
			internal Detect(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002DCA RID: 11722 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002DCB RID: 11723 RVA: 0x000581CD File Offset: 0x000563CD
			internal static ToolCode.Detect Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Detect detect = new ToolCode.Detect(path);
				detect.Replace(reader, false);
				return detect;
			}

			// Token: 0x06002DCC RID: 11724 RVA: 0x000581E0 File Offset: 0x000563E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002DCD RID: 11725 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002DCE RID: 11726 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002DCF RID: 11727 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DD0 RID: 11728 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DD1 RID: 11729 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DD2 RID: 11730 RVA: 0x000581F8 File Offset: 0x000563F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Detect>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Detect> e = new FieldUpdateEventArgs<TValue, ToolCode.Detect>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003D3 RID: 979
		public sealed class Purify : IState
		{
			// Token: 0x17000A09 RID: 2569
			// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x00058221 File Offset: 0x00056421
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002DD4 RID: 11732 RVA: 0x00058229 File Offset: 0x00056429
			internal Purify(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002DD5 RID: 11733 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002DD6 RID: 11734 RVA: 0x00058241 File Offset: 0x00056441
			internal static ToolCode.Purify Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Purify purify = new ToolCode.Purify(path);
				purify.Replace(reader, false);
				return purify;
			}

			// Token: 0x06002DD7 RID: 11735 RVA: 0x00058254 File Offset: 0x00056454
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002DD8 RID: 11736 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002DD9 RID: 11737 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002DDA RID: 11738 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DDB RID: 11739 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DDC RID: 11740 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DDD RID: 11741 RVA: 0x0005826C File Offset: 0x0005646C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Purify>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Purify> e = new FieldUpdateEventArgs<TValue, ToolCode.Purify>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003D4 RID: 980
		public sealed class Purge : IState
		{
			// Token: 0x17000A0A RID: 2570
			// (get) Token: 0x06002DDE RID: 11742 RVA: 0x00058295 File Offset: 0x00056495
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002DDF RID: 11743 RVA: 0x0005829D File Offset: 0x0005649D
			internal Purge(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002DE0 RID: 11744 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002DE1 RID: 11745 RVA: 0x000582B5 File Offset: 0x000564B5
			internal static ToolCode.Purge Deserialize(IReader reader, Path path = null)
			{
				ToolCode.Purge purge = new ToolCode.Purge(path);
				purge.Replace(reader, false);
				return purge;
			}

			// Token: 0x06002DE2 RID: 11746 RVA: 0x000582C8 File Offset: 0x000564C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002DE3 RID: 11747 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002DE4 RID: 11748 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002DE5 RID: 11749 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DE6 RID: 11750 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DE7 RID: 11751 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DE8 RID: 11752 RVA: 0x000582E0 File Offset: 0x000564E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.Purge>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.Purge> e = new FieldUpdateEventArgs<TValue, ToolCode.Purge>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003D5 RID: 981
		public sealed class GiantBubble : IState
		{
			// Token: 0x17000A0B RID: 2571
			// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x00058309 File Offset: 0x00056509
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002DEA RID: 11754 RVA: 0x00058311 File Offset: 0x00056511
			internal GiantBubble(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002DEB RID: 11755 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002DEC RID: 11756 RVA: 0x00058329 File Offset: 0x00056529
			internal static ToolCode.GiantBubble Deserialize(IReader reader, Path path = null)
			{
				ToolCode.GiantBubble giantBubble = new ToolCode.GiantBubble(path);
				giantBubble.Replace(reader, false);
				return giantBubble;
			}

			// Token: 0x06002DED RID: 11757 RVA: 0x0005833C File Offset: 0x0005653C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002DEE RID: 11758 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002DEF RID: 11759 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002DF0 RID: 11760 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DF1 RID: 11761 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DF2 RID: 11762 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002DF3 RID: 11763 RVA: 0x00058354 File Offset: 0x00056554
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ToolCode.GiantBubble>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ToolCode.GiantBubble> e = new FieldUpdateEventArgs<TValue, ToolCode.GiantBubble>(tag, newValue, oldValue, this);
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
