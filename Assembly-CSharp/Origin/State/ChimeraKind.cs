using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000416 RID: 1046
	public sealed class ChimeraKind : IEnumState, IState
	{
		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x060031CD RID: 12749 RVA: 0x0005D241 File Offset: 0x0005B441
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x060031CE RID: 12750 RVA: 0x0005D249 File Offset: 0x0005B449
		// (set) Token: 0x060031CF RID: 12751 RVA: 0x0005D251 File Offset: 0x0005B451
		public uint Tag { get; set; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x060031D0 RID: 12752 RVA: 0x0005D25A File Offset: 0x0005B45A
		// (set) Token: 0x060031D1 RID: 12753 RVA: 0x0005D262 File Offset: 0x0005B462
		public IState Variant { get; set; }

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x060031D2 RID: 12754 RVA: 0x0005D26B File Offset: 0x0005B46B
		[JsonIgnore]
		public ChimeraKind.Slime SlimeVariant
		{
			get
			{
				return this.Variant as ChimeraKind.Slime;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x060031D3 RID: 12755 RVA: 0x0005D278 File Offset: 0x0005B478
		[JsonIgnore]
		public ChimeraKind.GrayWolf GrayWolfVariant
		{
			get
			{
				return this.Variant as ChimeraKind.GrayWolf;
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x0005D285 File Offset: 0x0005B485
		[JsonIgnore]
		public ChimeraKind.Treant TreantVariant
		{
			get
			{
				return this.Variant as ChimeraKind.Treant;
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x060031D5 RID: 12757 RVA: 0x0005D292 File Offset: 0x0005B492
		[JsonIgnore]
		public ChimeraKind.FloweringTreant FloweringTreantVariant
		{
			get
			{
				return this.Variant as ChimeraKind.FloweringTreant;
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x060031D6 RID: 12758 RVA: 0x0005D29F File Offset: 0x0005B49F
		[JsonIgnore]
		public ChimeraKind.AlphaWolf AlphaWolfVariant
		{
			get
			{
				return this.Variant as ChimeraKind.AlphaWolf;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060031D7 RID: 12759 RVA: 0x0005D2AC File Offset: 0x0005B4AC
		[JsonIgnore]
		public ChimeraKind.Werewolf WerewolfVariant
		{
			get
			{
				return this.Variant as ChimeraKind.Werewolf;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060031D8 RID: 12760 RVA: 0x0005D2B9 File Offset: 0x0005B4B9
		[JsonIgnore]
		public ChimeraKind.TreantFighter TreantFighterVariant
		{
			get
			{
				return this.Variant as ChimeraKind.TreantFighter;
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060031D9 RID: 12761 RVA: 0x0005D2C6 File Offset: 0x0005B4C6
		[JsonIgnore]
		public ChimeraKind.DryadFighter DryadFighterVariant
		{
			get
			{
				return this.Variant as ChimeraKind.DryadFighter;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x060031DA RID: 12762 RVA: 0x0005D2D3 File Offset: 0x0005B4D3
		[JsonIgnore]
		public ChimeraKind.DryadRanger DryadRangerVariant
		{
			get
			{
				return this.Variant as ChimeraKind.DryadRanger;
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060031DB RID: 12763 RVA: 0x0005D2E0 File Offset: 0x0005B4E0
		[JsonIgnore]
		public ChimeraKind.DryadMage DryadMageVariant
		{
			get
			{
				return this.Variant as ChimeraKind.DryadMage;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060031DC RID: 12764 RVA: 0x0005D2ED File Offset: 0x0005B4ED
		[JsonIgnore]
		public ChimeraKind.ForestSlimeFlower ForestSlimeFlowerVariant
		{
			get
			{
				return this.Variant as ChimeraKind.ForestSlimeFlower;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060031DD RID: 12765 RVA: 0x0005D2FA File Offset: 0x0005B4FA
		[JsonIgnore]
		public ChimeraKind.ForestSlimeFighter ForestSlimeFighterVariant
		{
			get
			{
				return this.Variant as ChimeraKind.ForestSlimeFighter;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060031DE RID: 12766 RVA: 0x0005D307 File Offset: 0x0005B507
		[JsonIgnore]
		public ChimeraKind.AquaSlimeSup AquaSlimeSupVariant
		{
			get
			{
				return this.Variant as ChimeraKind.AquaSlimeSup;
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060031DF RID: 12767 RVA: 0x0005D314 File Offset: 0x0005B514
		[JsonIgnore]
		public ChimeraKind.AquaSlimeAtk AquaSlimeAtkVariant
		{
			get
			{
				return this.Variant as ChimeraKind.AquaSlimeAtk;
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060031E0 RID: 12768 RVA: 0x0005D321 File Offset: 0x0005B521
		[JsonIgnore]
		public ChimeraKind.AquaSlimeDef AquaSlimeDefVariant
		{
			get
			{
				return this.Variant as ChimeraKind.AquaSlimeDef;
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x060031E1 RID: 12769 RVA: 0x0005D32E File Offset: 0x0005B52E
		[JsonIgnore]
		public ChimeraKind.AquaSlimeBoss AquaSlimeBossVariant
		{
			get
			{
				return this.Variant as ChimeraKind.AquaSlimeBoss;
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x060031E2 RID: 12770 RVA: 0x0005D33B File Offset: 0x0005B53B
		[JsonIgnore]
		public ChimeraKind.AquaAlphaWolf AquaAlphaWolfVariant
		{
			get
			{
				return this.Variant as ChimeraKind.AquaAlphaWolf;
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x060031E3 RID: 12771 RVA: 0x0005D348 File Offset: 0x0005B548
		[JsonIgnore]
		public ChimeraKind.DaddyBear DaddyBearVariant
		{
			get
			{
				return this.Variant as ChimeraKind.DaddyBear;
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x060031E4 RID: 12772 RVA: 0x0005D355 File Offset: 0x0005B555
		[JsonIgnore]
		public ChimeraKind.MommyBear MommyBearVariant
		{
			get
			{
				return this.Variant as ChimeraKind.MommyBear;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x060031E5 RID: 12773 RVA: 0x0005D362 File Offset: 0x0005B562
		[JsonIgnore]
		public ChimeraKind.Shilin ShilinVariant
		{
			get
			{
				return this.Variant as ChimeraKind.Shilin;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x0005D36F File Offset: 0x0005B56F
		[JsonIgnore]
		public ChimeraKind.Machito MachitoVariant
		{
			get
			{
				return this.Variant as ChimeraKind.Machito;
			}
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x0005D37C File Offset: 0x0005B57C
		public ChimeraKind(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x0005D388 File Offset: 0x0005B588
		public ChimeraKind(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new ChimeraKind.Slime(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new ChimeraKind.GrayWolf(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new ChimeraKind.Treant(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new ChimeraKind.FloweringTreant(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new ChimeraKind.AlphaWolf(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new ChimeraKind.Werewolf(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new ChimeraKind.TreantFighter(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new ChimeraKind.DryadFighter(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new ChimeraKind.DryadRanger(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new ChimeraKind.DryadMage(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new ChimeraKind.ForestSlimeFlower(this.Path.GetNested(10U));
				return;
			case 11U:
				this.Variant = new ChimeraKind.ForestSlimeFighter(this.Path.GetNested(11U));
				return;
			case 12U:
				this.Variant = new ChimeraKind.AquaSlimeSup(this.Path.GetNested(12U));
				return;
			case 13U:
				this.Variant = new ChimeraKind.AquaSlimeAtk(this.Path.GetNested(13U));
				return;
			case 14U:
				this.Variant = new ChimeraKind.AquaSlimeDef(this.Path.GetNested(14U));
				return;
			case 15U:
				this.Variant = new ChimeraKind.AquaSlimeBoss(this.Path.GetNested(15U));
				return;
			case 16U:
				this.Variant = new ChimeraKind.AquaAlphaWolf(this.Path.GetNested(16U));
				return;
			case 17U:
				this.Variant = new ChimeraKind.DaddyBear(this.Path.GetNested(17U));
				return;
			case 18U:
				this.Variant = new ChimeraKind.MommyBear(this.Path.GetNested(18U));
				return;
			case 19U:
				this.Variant = new ChimeraKind.Shilin(this.Path.GetNested(19U));
				return;
			case 20U:
				this.Variant = new ChimeraKind.Machito(this.Path.GetNested(20U));
				return;
			default:
				this.Variant = new ChimeraKind.Slime(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x0005D62C File Offset: 0x0005B82C
		public static ChimeraKind NewSlime(Path path = null)
		{
			return new ChimeraKind(path, 0U);
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x0005D635 File Offset: 0x0005B835
		public static ChimeraKind NewGrayWolf(Path path = null)
		{
			return new ChimeraKind(path, 1U);
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x0005D63E File Offset: 0x0005B83E
		public static ChimeraKind NewTreant(Path path = null)
		{
			return new ChimeraKind(path, 2U);
		}

		// Token: 0x060031EC RID: 12780 RVA: 0x0005D647 File Offset: 0x0005B847
		public static ChimeraKind NewFloweringTreant(Path path = null)
		{
			return new ChimeraKind(path, 3U);
		}

		// Token: 0x060031ED RID: 12781 RVA: 0x0005D650 File Offset: 0x0005B850
		public static ChimeraKind NewAlphaWolf(Path path = null)
		{
			return new ChimeraKind(path, 4U);
		}

		// Token: 0x060031EE RID: 12782 RVA: 0x0005D659 File Offset: 0x0005B859
		public static ChimeraKind NewWerewolf(Path path = null)
		{
			return new ChimeraKind(path, 5U);
		}

		// Token: 0x060031EF RID: 12783 RVA: 0x0005D662 File Offset: 0x0005B862
		public static ChimeraKind NewTreantFighter(Path path = null)
		{
			return new ChimeraKind(path, 6U);
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x0005D66B File Offset: 0x0005B86B
		public static ChimeraKind NewDryadFighter(Path path = null)
		{
			return new ChimeraKind(path, 7U);
		}

		// Token: 0x060031F1 RID: 12785 RVA: 0x0005D674 File Offset: 0x0005B874
		public static ChimeraKind NewDryadRanger(Path path = null)
		{
			return new ChimeraKind(path, 8U);
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x0005D67D File Offset: 0x0005B87D
		public static ChimeraKind NewDryadMage(Path path = null)
		{
			return new ChimeraKind(path, 9U);
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x0005D687 File Offset: 0x0005B887
		public static ChimeraKind NewForestSlimeFlower(Path path = null)
		{
			return new ChimeraKind(path, 10U);
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x0005D691 File Offset: 0x0005B891
		public static ChimeraKind NewForestSlimeFighter(Path path = null)
		{
			return new ChimeraKind(path, 11U);
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x0005D69B File Offset: 0x0005B89B
		public static ChimeraKind NewAquaSlimeSup(Path path = null)
		{
			return new ChimeraKind(path, 12U);
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x0005D6A5 File Offset: 0x0005B8A5
		public static ChimeraKind NewAquaSlimeAtk(Path path = null)
		{
			return new ChimeraKind(path, 13U);
		}

		// Token: 0x060031F7 RID: 12791 RVA: 0x0005D6AF File Offset: 0x0005B8AF
		public static ChimeraKind NewAquaSlimeDef(Path path = null)
		{
			return new ChimeraKind(path, 14U);
		}

		// Token: 0x060031F8 RID: 12792 RVA: 0x0005D6B9 File Offset: 0x0005B8B9
		public static ChimeraKind NewAquaSlimeBoss(Path path = null)
		{
			return new ChimeraKind(path, 15U);
		}

		// Token: 0x060031F9 RID: 12793 RVA: 0x0005D6C3 File Offset: 0x0005B8C3
		public static ChimeraKind NewAquaAlphaWolf(Path path = null)
		{
			return new ChimeraKind(path, 16U);
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x0005D6CD File Offset: 0x0005B8CD
		public static ChimeraKind NewDaddyBear(Path path = null)
		{
			return new ChimeraKind(path, 17U);
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x0005D6D7 File Offset: 0x0005B8D7
		public static ChimeraKind NewMommyBear(Path path = null)
		{
			return new ChimeraKind(path, 18U);
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x0005D6E1 File Offset: 0x0005B8E1
		public static ChimeraKind NewShilin(Path path = null)
		{
			return new ChimeraKind(path, 19U);
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x0005D6EB File Offset: 0x0005B8EB
		public static ChimeraKind NewMachito(Path path = null)
		{
			return new ChimeraKind(path, 20U);
		}

		// Token: 0x1400021D RID: 541
		// (add) Token: 0x060031FE RID: 12798 RVA: 0x0005D6F8 File Offset: 0x0005B8F8
		// (remove) Token: 0x060031FF RID: 12799 RVA: 0x0005D72C File Offset: 0x0005B92C
		public static event EventHandler<VariantUpdateEventArgs<ChimeraKind>> OnUpdate;

		// Token: 0x06003200 RID: 12800 RVA: 0x0005D75F File Offset: 0x0005B95F
		public static void ClearUpdateHandlers()
		{
			ChimeraKind.OnUpdate = null;
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x0005D767 File Offset: 0x0005B967
		public static ChimeraKind Deserialize(IReader reader, Path path = null)
		{
			ChimeraKind chimeraKind = new ChimeraKind(path);
			chimeraKind.Replace(reader, false);
			return chimeraKind;
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x0005D778 File Offset: 0x0005B978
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
			default:
				return null;
			}
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x0005D880 File Offset: 0x0005BA80
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x0005D894 File Offset: 0x0005BA94
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, ChimeraKind.Slime.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, ChimeraKind.GrayWolf.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, ChimeraKind.Treant.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, ChimeraKind.FloweringTreant.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, ChimeraKind.AlphaWolf.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, ChimeraKind.Werewolf.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, ChimeraKind.TreantFighter.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, ChimeraKind.DryadFighter.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, ChimeraKind.DryadRanger.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, ChimeraKind.DryadMage.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, ChimeraKind.ForestSlimeFlower.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, ChimeraKind.ForestSlimeFighter.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, ChimeraKind.AquaSlimeSup.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			case 13U:
				this.UpdateAndNotify(13U, ChimeraKind.AquaSlimeAtk.Deserialize(reader, this.Path.GetNested(13U)), shouldNotify);
				return;
			case 14U:
				this.UpdateAndNotify(14U, ChimeraKind.AquaSlimeDef.Deserialize(reader, this.Path.GetNested(14U)), shouldNotify);
				return;
			case 15U:
				this.UpdateAndNotify(15U, ChimeraKind.AquaSlimeBoss.Deserialize(reader, this.Path.GetNested(15U)), shouldNotify);
				return;
			case 16U:
				this.UpdateAndNotify(16U, ChimeraKind.AquaAlphaWolf.Deserialize(reader, this.Path.GetNested(16U)), shouldNotify);
				return;
			case 17U:
				this.UpdateAndNotify(17U, ChimeraKind.DaddyBear.Deserialize(reader, this.Path.GetNested(17U)), shouldNotify);
				return;
			case 18U:
				this.UpdateAndNotify(18U, ChimeraKind.MommyBear.Deserialize(reader, this.Path.GetNested(18U)), shouldNotify);
				return;
			case 19U:
				this.UpdateAndNotify(19U, ChimeraKind.Shilin.Deserialize(reader, this.Path.GetNested(19U)), shouldNotify);
				return;
			case 20U:
				this.UpdateAndNotify(20U, ChimeraKind.Machito.Deserialize(reader, this.Path.GetNested(20U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x0005DB6C File Offset: 0x0005BD6C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<ChimeraKind> e = new VariantUpdateEventArgs<ChimeraKind>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<ChimeraKind>> onUpdate = ChimeraKind.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04001104 RID: 4356
		public const uint SlimeTag = 0U;

		// Token: 0x04001105 RID: 4357
		public const uint GrayWolfTag = 1U;

		// Token: 0x04001106 RID: 4358
		public const uint TreantTag = 2U;

		// Token: 0x04001107 RID: 4359
		public const uint FloweringTreantTag = 3U;

		// Token: 0x04001108 RID: 4360
		public const uint AlphaWolfTag = 4U;

		// Token: 0x04001109 RID: 4361
		public const uint WerewolfTag = 5U;

		// Token: 0x0400110A RID: 4362
		public const uint TreantFighterTag = 6U;

		// Token: 0x0400110B RID: 4363
		public const uint DryadFighterTag = 7U;

		// Token: 0x0400110C RID: 4364
		public const uint DryadRangerTag = 8U;

		// Token: 0x0400110D RID: 4365
		public const uint DryadMageTag = 9U;

		// Token: 0x0400110E RID: 4366
		public const uint ForestSlimeFlowerTag = 10U;

		// Token: 0x0400110F RID: 4367
		public const uint ForestSlimeFighterTag = 11U;

		// Token: 0x04001110 RID: 4368
		public const uint AquaSlimeSupTag = 12U;

		// Token: 0x04001111 RID: 4369
		public const uint AquaSlimeAtkTag = 13U;

		// Token: 0x04001112 RID: 4370
		public const uint AquaSlimeDefTag = 14U;

		// Token: 0x04001113 RID: 4371
		public const uint AquaSlimeBossTag = 15U;

		// Token: 0x04001114 RID: 4372
		public const uint AquaAlphaWolfTag = 16U;

		// Token: 0x04001115 RID: 4373
		public const uint DaddyBearTag = 17U;

		// Token: 0x04001116 RID: 4374
		public const uint MommyBearTag = 18U;

		// Token: 0x04001117 RID: 4375
		public const uint ShilinTag = 19U;

		// Token: 0x04001118 RID: 4376
		public const uint MachitoTag = 20U;

		// Token: 0x02000417 RID: 1047
		public sealed class Slime : IState
		{
			// Token: 0x17000ABF RID: 2751
			// (get) Token: 0x06003209 RID: 12809 RVA: 0x0005DBB1 File Offset: 0x0005BDB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600320A RID: 12810 RVA: 0x0005DBB9 File Offset: 0x0005BDB9
			internal Slime(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600320B RID: 12811 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600320C RID: 12812 RVA: 0x0005DBD1 File Offset: 0x0005BDD1
			internal static ChimeraKind.Slime Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.Slime slime = new ChimeraKind.Slime(path);
				slime.Replace(reader, false);
				return slime;
			}

			// Token: 0x0600320D RID: 12813 RVA: 0x0005DBE4 File Offset: 0x0005BDE4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600320E RID: 12814 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600320F RID: 12815 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003210 RID: 12816 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003211 RID: 12817 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003212 RID: 12818 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003213 RID: 12819 RVA: 0x0005DBFC File Offset: 0x0005BDFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.Slime>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.Slime> e = new FieldUpdateEventArgs<TValue, ChimeraKind.Slime>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000418 RID: 1048
		public sealed class GrayWolf : IState
		{
			// Token: 0x17000AC0 RID: 2752
			// (get) Token: 0x06003214 RID: 12820 RVA: 0x0005DC25 File Offset: 0x0005BE25
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003215 RID: 12821 RVA: 0x0005DC2D File Offset: 0x0005BE2D
			internal GrayWolf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003216 RID: 12822 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003217 RID: 12823 RVA: 0x0005DC45 File Offset: 0x0005BE45
			internal static ChimeraKind.GrayWolf Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.GrayWolf grayWolf = new ChimeraKind.GrayWolf(path);
				grayWolf.Replace(reader, false);
				return grayWolf;
			}

			// Token: 0x06003218 RID: 12824 RVA: 0x0005DC58 File Offset: 0x0005BE58
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003219 RID: 12825 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600321A RID: 12826 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600321B RID: 12827 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600321C RID: 12828 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600321D RID: 12829 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600321E RID: 12830 RVA: 0x0005DC70 File Offset: 0x0005BE70
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.GrayWolf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.GrayWolf> e = new FieldUpdateEventArgs<TValue, ChimeraKind.GrayWolf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000419 RID: 1049
		public sealed class Treant : IState
		{
			// Token: 0x17000AC1 RID: 2753
			// (get) Token: 0x0600321F RID: 12831 RVA: 0x0005DC99 File Offset: 0x0005BE99
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003220 RID: 12832 RVA: 0x0005DCA1 File Offset: 0x0005BEA1
			internal Treant(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003221 RID: 12833 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003222 RID: 12834 RVA: 0x0005DCB9 File Offset: 0x0005BEB9
			internal static ChimeraKind.Treant Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.Treant treant = new ChimeraKind.Treant(path);
				treant.Replace(reader, false);
				return treant;
			}

			// Token: 0x06003223 RID: 12835 RVA: 0x0005DCCC File Offset: 0x0005BECC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003224 RID: 12836 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003225 RID: 12837 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003226 RID: 12838 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003227 RID: 12839 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003228 RID: 12840 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003229 RID: 12841 RVA: 0x0005DCE4 File Offset: 0x0005BEE4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.Treant>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.Treant> e = new FieldUpdateEventArgs<TValue, ChimeraKind.Treant>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200041A RID: 1050
		public sealed class FloweringTreant : IState
		{
			// Token: 0x17000AC2 RID: 2754
			// (get) Token: 0x0600322A RID: 12842 RVA: 0x0005DD0D File Offset: 0x0005BF0D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600322B RID: 12843 RVA: 0x0005DD15 File Offset: 0x0005BF15
			internal FloweringTreant(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600322C RID: 12844 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600322D RID: 12845 RVA: 0x0005DD2D File Offset: 0x0005BF2D
			internal static ChimeraKind.FloweringTreant Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.FloweringTreant floweringTreant = new ChimeraKind.FloweringTreant(path);
				floweringTreant.Replace(reader, false);
				return floweringTreant;
			}

			// Token: 0x0600322E RID: 12846 RVA: 0x0005DD40 File Offset: 0x0005BF40
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600322F RID: 12847 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003230 RID: 12848 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003231 RID: 12849 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003232 RID: 12850 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003233 RID: 12851 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003234 RID: 12852 RVA: 0x0005DD58 File Offset: 0x0005BF58
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.FloweringTreant>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.FloweringTreant> e = new FieldUpdateEventArgs<TValue, ChimeraKind.FloweringTreant>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200041B RID: 1051
		public sealed class AlphaWolf : IState
		{
			// Token: 0x17000AC3 RID: 2755
			// (get) Token: 0x06003235 RID: 12853 RVA: 0x0005DD81 File Offset: 0x0005BF81
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003236 RID: 12854 RVA: 0x0005DD89 File Offset: 0x0005BF89
			internal AlphaWolf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003237 RID: 12855 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003238 RID: 12856 RVA: 0x0005DDA1 File Offset: 0x0005BFA1
			internal static ChimeraKind.AlphaWolf Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.AlphaWolf alphaWolf = new ChimeraKind.AlphaWolf(path);
				alphaWolf.Replace(reader, false);
				return alphaWolf;
			}

			// Token: 0x06003239 RID: 12857 RVA: 0x0005DDB4 File Offset: 0x0005BFB4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600323A RID: 12858 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600323B RID: 12859 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600323C RID: 12860 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600323D RID: 12861 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600323E RID: 12862 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600323F RID: 12863 RVA: 0x0005DDCC File Offset: 0x0005BFCC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.AlphaWolf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.AlphaWolf> e = new FieldUpdateEventArgs<TValue, ChimeraKind.AlphaWolf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200041C RID: 1052
		public sealed class Werewolf : IState
		{
			// Token: 0x17000AC4 RID: 2756
			// (get) Token: 0x06003240 RID: 12864 RVA: 0x0005DDF5 File Offset: 0x0005BFF5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003241 RID: 12865 RVA: 0x0005DDFD File Offset: 0x0005BFFD
			internal Werewolf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003242 RID: 12866 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003243 RID: 12867 RVA: 0x0005DE15 File Offset: 0x0005C015
			internal static ChimeraKind.Werewolf Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.Werewolf werewolf = new ChimeraKind.Werewolf(path);
				werewolf.Replace(reader, false);
				return werewolf;
			}

			// Token: 0x06003244 RID: 12868 RVA: 0x0005DE28 File Offset: 0x0005C028
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003245 RID: 12869 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003246 RID: 12870 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003247 RID: 12871 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003248 RID: 12872 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003249 RID: 12873 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600324A RID: 12874 RVA: 0x0005DE40 File Offset: 0x0005C040
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.Werewolf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.Werewolf> e = new FieldUpdateEventArgs<TValue, ChimeraKind.Werewolf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200041D RID: 1053
		public sealed class TreantFighter : IState
		{
			// Token: 0x17000AC5 RID: 2757
			// (get) Token: 0x0600324B RID: 12875 RVA: 0x0005DE69 File Offset: 0x0005C069
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600324C RID: 12876 RVA: 0x0005DE71 File Offset: 0x0005C071
			internal TreantFighter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600324D RID: 12877 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600324E RID: 12878 RVA: 0x0005DE89 File Offset: 0x0005C089
			internal static ChimeraKind.TreantFighter Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.TreantFighter treantFighter = new ChimeraKind.TreantFighter(path);
				treantFighter.Replace(reader, false);
				return treantFighter;
			}

			// Token: 0x0600324F RID: 12879 RVA: 0x0005DE9C File Offset: 0x0005C09C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003250 RID: 12880 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003251 RID: 12881 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003252 RID: 12882 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003253 RID: 12883 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003254 RID: 12884 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003255 RID: 12885 RVA: 0x0005DEB4 File Offset: 0x0005C0B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.TreantFighter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.TreantFighter> e = new FieldUpdateEventArgs<TValue, ChimeraKind.TreantFighter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200041E RID: 1054
		public sealed class DryadFighter : IState
		{
			// Token: 0x17000AC6 RID: 2758
			// (get) Token: 0x06003256 RID: 12886 RVA: 0x0005DEDD File Offset: 0x0005C0DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003257 RID: 12887 RVA: 0x0005DEE5 File Offset: 0x0005C0E5
			internal DryadFighter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003258 RID: 12888 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003259 RID: 12889 RVA: 0x0005DEFD File Offset: 0x0005C0FD
			internal static ChimeraKind.DryadFighter Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.DryadFighter dryadFighter = new ChimeraKind.DryadFighter(path);
				dryadFighter.Replace(reader, false);
				return dryadFighter;
			}

			// Token: 0x0600325A RID: 12890 RVA: 0x0005DF10 File Offset: 0x0005C110
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600325B RID: 12891 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600325C RID: 12892 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600325D RID: 12893 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600325E RID: 12894 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600325F RID: 12895 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003260 RID: 12896 RVA: 0x0005DF28 File Offset: 0x0005C128
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.DryadFighter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.DryadFighter> e = new FieldUpdateEventArgs<TValue, ChimeraKind.DryadFighter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200041F RID: 1055
		public sealed class DryadRanger : IState
		{
			// Token: 0x17000AC7 RID: 2759
			// (get) Token: 0x06003261 RID: 12897 RVA: 0x0005DF51 File Offset: 0x0005C151
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003262 RID: 12898 RVA: 0x0005DF59 File Offset: 0x0005C159
			internal DryadRanger(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003263 RID: 12899 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003264 RID: 12900 RVA: 0x0005DF71 File Offset: 0x0005C171
			internal static ChimeraKind.DryadRanger Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.DryadRanger dryadRanger = new ChimeraKind.DryadRanger(path);
				dryadRanger.Replace(reader, false);
				return dryadRanger;
			}

			// Token: 0x06003265 RID: 12901 RVA: 0x0005DF84 File Offset: 0x0005C184
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003266 RID: 12902 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003267 RID: 12903 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003268 RID: 12904 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003269 RID: 12905 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600326A RID: 12906 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600326B RID: 12907 RVA: 0x0005DF9C File Offset: 0x0005C19C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.DryadRanger>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.DryadRanger> e = new FieldUpdateEventArgs<TValue, ChimeraKind.DryadRanger>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000420 RID: 1056
		public sealed class DryadMage : IState
		{
			// Token: 0x17000AC8 RID: 2760
			// (get) Token: 0x0600326C RID: 12908 RVA: 0x0005DFC5 File Offset: 0x0005C1C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600326D RID: 12909 RVA: 0x0005DFCD File Offset: 0x0005C1CD
			internal DryadMage(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600326E RID: 12910 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600326F RID: 12911 RVA: 0x0005DFE5 File Offset: 0x0005C1E5
			internal static ChimeraKind.DryadMage Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.DryadMage dryadMage = new ChimeraKind.DryadMage(path);
				dryadMage.Replace(reader, false);
				return dryadMage;
			}

			// Token: 0x06003270 RID: 12912 RVA: 0x0005DFF8 File Offset: 0x0005C1F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003271 RID: 12913 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003272 RID: 12914 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003273 RID: 12915 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003274 RID: 12916 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003275 RID: 12917 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003276 RID: 12918 RVA: 0x0005E010 File Offset: 0x0005C210
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.DryadMage>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.DryadMage> e = new FieldUpdateEventArgs<TValue, ChimeraKind.DryadMage>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000421 RID: 1057
		public sealed class ForestSlimeFlower : IState
		{
			// Token: 0x17000AC9 RID: 2761
			// (get) Token: 0x06003277 RID: 12919 RVA: 0x0005E039 File Offset: 0x0005C239
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003278 RID: 12920 RVA: 0x0005E041 File Offset: 0x0005C241
			internal ForestSlimeFlower(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003279 RID: 12921 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600327A RID: 12922 RVA: 0x0005E059 File Offset: 0x0005C259
			internal static ChimeraKind.ForestSlimeFlower Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.ForestSlimeFlower forestSlimeFlower = new ChimeraKind.ForestSlimeFlower(path);
				forestSlimeFlower.Replace(reader, false);
				return forestSlimeFlower;
			}

			// Token: 0x0600327B RID: 12923 RVA: 0x0005E06C File Offset: 0x0005C26C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600327C RID: 12924 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600327D RID: 12925 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600327E RID: 12926 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600327F RID: 12927 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003280 RID: 12928 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003281 RID: 12929 RVA: 0x0005E084 File Offset: 0x0005C284
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.ForestSlimeFlower>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.ForestSlimeFlower> e = new FieldUpdateEventArgs<TValue, ChimeraKind.ForestSlimeFlower>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000422 RID: 1058
		public sealed class ForestSlimeFighter : IState
		{
			// Token: 0x17000ACA RID: 2762
			// (get) Token: 0x06003282 RID: 12930 RVA: 0x0005E0AD File Offset: 0x0005C2AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003283 RID: 12931 RVA: 0x0005E0B5 File Offset: 0x0005C2B5
			internal ForestSlimeFighter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003284 RID: 12932 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003285 RID: 12933 RVA: 0x0005E0CD File Offset: 0x0005C2CD
			internal static ChimeraKind.ForestSlimeFighter Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.ForestSlimeFighter forestSlimeFighter = new ChimeraKind.ForestSlimeFighter(path);
				forestSlimeFighter.Replace(reader, false);
				return forestSlimeFighter;
			}

			// Token: 0x06003286 RID: 12934 RVA: 0x0005E0E0 File Offset: 0x0005C2E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003287 RID: 12935 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003288 RID: 12936 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003289 RID: 12937 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600328A RID: 12938 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600328B RID: 12939 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600328C RID: 12940 RVA: 0x0005E0F8 File Offset: 0x0005C2F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.ForestSlimeFighter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.ForestSlimeFighter> e = new FieldUpdateEventArgs<TValue, ChimeraKind.ForestSlimeFighter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000423 RID: 1059
		public sealed class AquaSlimeSup : IState
		{
			// Token: 0x17000ACB RID: 2763
			// (get) Token: 0x0600328D RID: 12941 RVA: 0x0005E121 File Offset: 0x0005C321
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600328E RID: 12942 RVA: 0x0005E129 File Offset: 0x0005C329
			internal AquaSlimeSup(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600328F RID: 12943 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003290 RID: 12944 RVA: 0x0005E141 File Offset: 0x0005C341
			internal static ChimeraKind.AquaSlimeSup Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.AquaSlimeSup aquaSlimeSup = new ChimeraKind.AquaSlimeSup(path);
				aquaSlimeSup.Replace(reader, false);
				return aquaSlimeSup;
			}

			// Token: 0x06003291 RID: 12945 RVA: 0x0005E154 File Offset: 0x0005C354
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003292 RID: 12946 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003293 RID: 12947 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003294 RID: 12948 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003295 RID: 12949 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003296 RID: 12950 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003297 RID: 12951 RVA: 0x0005E16C File Offset: 0x0005C36C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeSup>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeSup> e = new FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeSup>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000424 RID: 1060
		public sealed class AquaSlimeAtk : IState
		{
			// Token: 0x17000ACC RID: 2764
			// (get) Token: 0x06003298 RID: 12952 RVA: 0x0005E195 File Offset: 0x0005C395
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003299 RID: 12953 RVA: 0x0005E19D File Offset: 0x0005C39D
			internal AquaSlimeAtk(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600329A RID: 12954 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600329B RID: 12955 RVA: 0x0005E1B5 File Offset: 0x0005C3B5
			internal static ChimeraKind.AquaSlimeAtk Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.AquaSlimeAtk aquaSlimeAtk = new ChimeraKind.AquaSlimeAtk(path);
				aquaSlimeAtk.Replace(reader, false);
				return aquaSlimeAtk;
			}

			// Token: 0x0600329C RID: 12956 RVA: 0x0005E1C8 File Offset: 0x0005C3C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600329D RID: 12957 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600329E RID: 12958 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600329F RID: 12959 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032A0 RID: 12960 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032A1 RID: 12961 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032A2 RID: 12962 RVA: 0x0005E1E0 File Offset: 0x0005C3E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeAtk>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeAtk> e = new FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeAtk>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000425 RID: 1061
		public sealed class AquaSlimeDef : IState
		{
			// Token: 0x17000ACD RID: 2765
			// (get) Token: 0x060032A3 RID: 12963 RVA: 0x0005E209 File Offset: 0x0005C409
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060032A4 RID: 12964 RVA: 0x0005E211 File Offset: 0x0005C411
			internal AquaSlimeDef(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060032A5 RID: 12965 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060032A6 RID: 12966 RVA: 0x0005E229 File Offset: 0x0005C429
			internal static ChimeraKind.AquaSlimeDef Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.AquaSlimeDef aquaSlimeDef = new ChimeraKind.AquaSlimeDef(path);
				aquaSlimeDef.Replace(reader, false);
				return aquaSlimeDef;
			}

			// Token: 0x060032A7 RID: 12967 RVA: 0x0005E23C File Offset: 0x0005C43C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060032A8 RID: 12968 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060032A9 RID: 12969 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060032AA RID: 12970 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032AB RID: 12971 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032AC RID: 12972 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032AD RID: 12973 RVA: 0x0005E254 File Offset: 0x0005C454
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeDef>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeDef> e = new FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeDef>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000426 RID: 1062
		public sealed class AquaSlimeBoss : IState
		{
			// Token: 0x17000ACE RID: 2766
			// (get) Token: 0x060032AE RID: 12974 RVA: 0x0005E27D File Offset: 0x0005C47D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060032AF RID: 12975 RVA: 0x0005E285 File Offset: 0x0005C485
			internal AquaSlimeBoss(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060032B0 RID: 12976 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060032B1 RID: 12977 RVA: 0x0005E29D File Offset: 0x0005C49D
			internal static ChimeraKind.AquaSlimeBoss Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.AquaSlimeBoss aquaSlimeBoss = new ChimeraKind.AquaSlimeBoss(path);
				aquaSlimeBoss.Replace(reader, false);
				return aquaSlimeBoss;
			}

			// Token: 0x060032B2 RID: 12978 RVA: 0x0005E2B0 File Offset: 0x0005C4B0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060032B3 RID: 12979 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060032B4 RID: 12980 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060032B5 RID: 12981 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032B6 RID: 12982 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032B7 RID: 12983 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032B8 RID: 12984 RVA: 0x0005E2C8 File Offset: 0x0005C4C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeBoss>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeBoss> e = new FieldUpdateEventArgs<TValue, ChimeraKind.AquaSlimeBoss>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000427 RID: 1063
		public sealed class AquaAlphaWolf : IState
		{
			// Token: 0x17000ACF RID: 2767
			// (get) Token: 0x060032B9 RID: 12985 RVA: 0x0005E2F1 File Offset: 0x0005C4F1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060032BA RID: 12986 RVA: 0x0005E2F9 File Offset: 0x0005C4F9
			internal AquaAlphaWolf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060032BB RID: 12987 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060032BC RID: 12988 RVA: 0x0005E311 File Offset: 0x0005C511
			internal static ChimeraKind.AquaAlphaWolf Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.AquaAlphaWolf aquaAlphaWolf = new ChimeraKind.AquaAlphaWolf(path);
				aquaAlphaWolf.Replace(reader, false);
				return aquaAlphaWolf;
			}

			// Token: 0x060032BD RID: 12989 RVA: 0x0005E324 File Offset: 0x0005C524
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060032BE RID: 12990 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060032BF RID: 12991 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060032C0 RID: 12992 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032C1 RID: 12993 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032C2 RID: 12994 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032C3 RID: 12995 RVA: 0x0005E33C File Offset: 0x0005C53C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.AquaAlphaWolf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.AquaAlphaWolf> e = new FieldUpdateEventArgs<TValue, ChimeraKind.AquaAlphaWolf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000428 RID: 1064
		public sealed class DaddyBear : IState
		{
			// Token: 0x17000AD0 RID: 2768
			// (get) Token: 0x060032C4 RID: 12996 RVA: 0x0005E365 File Offset: 0x0005C565
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060032C5 RID: 12997 RVA: 0x0005E36D File Offset: 0x0005C56D
			internal DaddyBear(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060032C6 RID: 12998 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060032C7 RID: 12999 RVA: 0x0005E385 File Offset: 0x0005C585
			internal static ChimeraKind.DaddyBear Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.DaddyBear daddyBear = new ChimeraKind.DaddyBear(path);
				daddyBear.Replace(reader, false);
				return daddyBear;
			}

			// Token: 0x060032C8 RID: 13000 RVA: 0x0005E398 File Offset: 0x0005C598
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060032C9 RID: 13001 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060032CA RID: 13002 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060032CB RID: 13003 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032CC RID: 13004 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032CD RID: 13005 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032CE RID: 13006 RVA: 0x0005E3B0 File Offset: 0x0005C5B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.DaddyBear>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.DaddyBear> e = new FieldUpdateEventArgs<TValue, ChimeraKind.DaddyBear>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000429 RID: 1065
		public sealed class MommyBear : IState
		{
			// Token: 0x17000AD1 RID: 2769
			// (get) Token: 0x060032CF RID: 13007 RVA: 0x0005E3D9 File Offset: 0x0005C5D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060032D0 RID: 13008 RVA: 0x0005E3E1 File Offset: 0x0005C5E1
			internal MommyBear(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060032D1 RID: 13009 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060032D2 RID: 13010 RVA: 0x0005E3F9 File Offset: 0x0005C5F9
			internal static ChimeraKind.MommyBear Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.MommyBear mommyBear = new ChimeraKind.MommyBear(path);
				mommyBear.Replace(reader, false);
				return mommyBear;
			}

			// Token: 0x060032D3 RID: 13011 RVA: 0x0005E40C File Offset: 0x0005C60C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060032D4 RID: 13012 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060032D5 RID: 13013 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060032D6 RID: 13014 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032D7 RID: 13015 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032D8 RID: 13016 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032D9 RID: 13017 RVA: 0x0005E424 File Offset: 0x0005C624
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.MommyBear>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.MommyBear> e = new FieldUpdateEventArgs<TValue, ChimeraKind.MommyBear>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200042A RID: 1066
		public sealed class Shilin : IState
		{
			// Token: 0x17000AD2 RID: 2770
			// (get) Token: 0x060032DA RID: 13018 RVA: 0x0005E44D File Offset: 0x0005C64D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060032DB RID: 13019 RVA: 0x0005E455 File Offset: 0x0005C655
			internal Shilin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060032DC RID: 13020 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060032DD RID: 13021 RVA: 0x0005E46D File Offset: 0x0005C66D
			internal static ChimeraKind.Shilin Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.Shilin shilin = new ChimeraKind.Shilin(path);
				shilin.Replace(reader, false);
				return shilin;
			}

			// Token: 0x060032DE RID: 13022 RVA: 0x0005E480 File Offset: 0x0005C680
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060032DF RID: 13023 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060032E0 RID: 13024 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060032E1 RID: 13025 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032E2 RID: 13026 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032E3 RID: 13027 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032E4 RID: 13028 RVA: 0x0005E498 File Offset: 0x0005C698
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.Shilin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.Shilin> e = new FieldUpdateEventArgs<TValue, ChimeraKind.Shilin>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200042B RID: 1067
		public sealed class Machito : IState
		{
			// Token: 0x17000AD3 RID: 2771
			// (get) Token: 0x060032E5 RID: 13029 RVA: 0x0005E4C1 File Offset: 0x0005C6C1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060032E6 RID: 13030 RVA: 0x0005E4C9 File Offset: 0x0005C6C9
			internal Machito(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060032E7 RID: 13031 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060032E8 RID: 13032 RVA: 0x0005E4E1 File Offset: 0x0005C6E1
			internal static ChimeraKind.Machito Deserialize(IReader reader, Path path = null)
			{
				ChimeraKind.Machito machito = new ChimeraKind.Machito(path);
				machito.Replace(reader, false);
				return machito;
			}

			// Token: 0x060032E9 RID: 13033 RVA: 0x0005E4F4 File Offset: 0x0005C6F4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060032EA RID: 13034 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060032EB RID: 13035 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060032EC RID: 13036 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032ED RID: 13037 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032EE RID: 13038 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060032EF RID: 13039 RVA: 0x0005E50C File Offset: 0x0005C70C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraKind.Machito>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraKind.Machito> e = new FieldUpdateEventArgs<TValue, ChimeraKind.Machito>(tag, newValue, oldValue, this);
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
