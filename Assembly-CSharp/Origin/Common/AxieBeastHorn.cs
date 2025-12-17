using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020004B4 RID: 1204
	public sealed class AxieBeastHorn : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06003B30 RID: 15152 RVA: 0x00068D39 File Offset: 0x00066F39
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06003B31 RID: 15153 RVA: 0x00068D41 File Offset: 0x00066F41
		// (set) Token: 0x06003B32 RID: 15154 RVA: 0x00068D49 File Offset: 0x00066F49
		public uint Tag { get; set; }

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06003B33 RID: 15155 RVA: 0x00068D52 File Offset: 0x00066F52
		// (set) Token: 0x06003B34 RID: 15156 RVA: 0x00068D5A File Offset: 0x00066F5A
		public IState Variant { get; set; }

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06003B35 RID: 15157 RVA: 0x00068D63 File Offset: 0x00066F63
		[JsonIgnore]
		public AxieBeastHorn.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.Unknown;
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06003B36 RID: 15158 RVA: 0x00068D70 File Offset: 0x00066F70
		[JsonIgnore]
		public AxieBeastHorn.LittleBranch LittleBranchVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.LittleBranch;
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06003B37 RID: 15159 RVA: 0x00068D7D File Offset: 0x00066F7D
		[JsonIgnore]
		public AxieBeastHorn.Imp ImpVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.Imp;
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06003B38 RID: 15160 RVA: 0x00068D8A File Offset: 0x00066F8A
		[JsonIgnore]
		public AxieBeastHorn.Merry MerryVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.Merry;
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06003B39 RID: 15161 RVA: 0x00068D97 File Offset: 0x00066F97
		[JsonIgnore]
		public AxieBeastHorn.Pocky PockyVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.Pocky;
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06003B3A RID: 15162 RVA: 0x00068DA4 File Offset: 0x00066FA4
		[JsonIgnore]
		public AxieBeastHorn.DualBlade DualBladeVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.DualBlade;
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06003B3B RID: 15163 RVA: 0x00068DB1 File Offset: 0x00066FB1
		[JsonIgnore]
		public AxieBeastHorn.Arco ArcoVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.Arco;
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06003B3C RID: 15164 RVA: 0x00068DBE File Offset: 0x00066FBE
		[JsonIgnore]
		public AxieBeastHorn.RockySkull RockySkullVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.RockySkull;
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06003B3D RID: 15165 RVA: 0x00068DCB File Offset: 0x00066FCB
		[JsonIgnore]
		public AxieBeastHorn.Boomerang BoomerangVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.Boomerang;
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06003B3E RID: 15166 RVA: 0x00068DD8 File Offset: 0x00066FD8
		[JsonIgnore]
		public AxieBeastHorn.Lump LumpVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.Lump;
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06003B3F RID: 15167 RVA: 0x00068DE5 File Offset: 0x00066FE5
		[JsonIgnore]
		public AxieBeastHorn.ToyBall ToyBallVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.ToyBall;
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06003B40 RID: 15168 RVA: 0x00068DF2 File Offset: 0x00066FF2
		[JsonIgnore]
		public AxieBeastHorn.BeastBun BeastBunVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.BeastBun;
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06003B41 RID: 15169 RVA: 0x00068DFF File Offset: 0x00066FFF
		[JsonIgnore]
		public AxieBeastHorn.SmallYak SmallYakVariant
		{
			get
			{
				return this.Variant as AxieBeastHorn.SmallYak;
			}
		}

		// Token: 0x06003B42 RID: 15170 RVA: 0x00068E0C File Offset: 0x0006700C
		public AxieBeastHorn(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003B43 RID: 15171 RVA: 0x00068E18 File Offset: 0x00067018
		public AxieBeastHorn(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBeastHorn.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBeastHorn.RockySkull(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBeastHorn.LittleBranch(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBeastHorn.Boomerang(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBeastHorn.Imp(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBeastHorn.Lump(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AxieBeastHorn.Merry(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new AxieBeastHorn.ToyBall(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new AxieBeastHorn.Pocky(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new AxieBeastHorn.BeastBun(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new AxieBeastHorn.DualBlade(this.Path.GetNested(10U));
				return;
			case 11U:
				this.Variant = new AxieBeastHorn.SmallYak(this.Path.GetNested(11U));
				return;
			case 12U:
				this.Variant = new AxieBeastHorn.Arco(this.Path.GetNested(12U));
				return;
			default:
				this.Variant = new AxieBeastHorn.Unknown(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06003B44 RID: 15172 RVA: 0x00068FD4 File Offset: 0x000671D4
		public static AxieBeastHorn NewUnknown(Path path = null)
		{
			return new AxieBeastHorn(path, 0U);
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x00068FDD File Offset: 0x000671DD
		public static AxieBeastHorn NewLittleBranch(Path path = null)
		{
			return new AxieBeastHorn(path, 2U);
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x00068FE6 File Offset: 0x000671E6
		public static AxieBeastHorn NewImp(Path path = null)
		{
			return new AxieBeastHorn(path, 4U);
		}

		// Token: 0x06003B47 RID: 15175 RVA: 0x00068FEF File Offset: 0x000671EF
		public static AxieBeastHorn NewMerry(Path path = null)
		{
			return new AxieBeastHorn(path, 6U);
		}

		// Token: 0x06003B48 RID: 15176 RVA: 0x00068FF8 File Offset: 0x000671F8
		public static AxieBeastHorn NewPocky(Path path = null)
		{
			return new AxieBeastHorn(path, 8U);
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x00069001 File Offset: 0x00067201
		public static AxieBeastHorn NewDualBlade(Path path = null)
		{
			return new AxieBeastHorn(path, 10U);
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x0006900B File Offset: 0x0006720B
		public static AxieBeastHorn NewArco(Path path = null)
		{
			return new AxieBeastHorn(path, 12U);
		}

		// Token: 0x06003B4B RID: 15179 RVA: 0x00069015 File Offset: 0x00067215
		public static AxieBeastHorn NewRockySkull(Path path = null)
		{
			return new AxieBeastHorn(path, 1U);
		}

		// Token: 0x06003B4C RID: 15180 RVA: 0x0006901E File Offset: 0x0006721E
		public static AxieBeastHorn NewBoomerang(Path path = null)
		{
			return new AxieBeastHorn(path, 3U);
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x00069027 File Offset: 0x00067227
		public static AxieBeastHorn NewLump(Path path = null)
		{
			return new AxieBeastHorn(path, 5U);
		}

		// Token: 0x06003B4E RID: 15182 RVA: 0x00069030 File Offset: 0x00067230
		public static AxieBeastHorn NewToyBall(Path path = null)
		{
			return new AxieBeastHorn(path, 7U);
		}

		// Token: 0x06003B4F RID: 15183 RVA: 0x00069039 File Offset: 0x00067239
		public static AxieBeastHorn NewBeastBun(Path path = null)
		{
			return new AxieBeastHorn(path, 9U);
		}

		// Token: 0x06003B50 RID: 15184 RVA: 0x00069043 File Offset: 0x00067243
		public static AxieBeastHorn NewSmallYak(Path path = null)
		{
			return new AxieBeastHorn(path, 11U);
		}

		// Token: 0x1400025F RID: 607
		// (add) Token: 0x06003B51 RID: 15185 RVA: 0x00069050 File Offset: 0x00067250
		// (remove) Token: 0x06003B52 RID: 15186 RVA: 0x00069084 File Offset: 0x00067284
		public static event EventHandler<VariantUpdateEventArgs<AxieBeastHorn>> OnUpdate;

		// Token: 0x06003B53 RID: 15187 RVA: 0x000690B7 File Offset: 0x000672B7
		public static void ClearUpdateHandlers()
		{
			AxieBeastHorn.OnUpdate = null;
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x000690BF File Offset: 0x000672BF
		public static AxieBeastHorn Deserialize(IReader reader, Path path = null)
		{
			AxieBeastHorn axieBeastHorn = new AxieBeastHorn(path);
			axieBeastHorn.Replace(reader, false);
			return axieBeastHorn;
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x000690D0 File Offset: 0x000672D0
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
			default:
				return null;
			}
		}

		// Token: 0x06003B56 RID: 15190 RVA: 0x0006917D File Offset: 0x0006737D
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x00069190 File Offset: 0x00067390
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBeastHorn.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBeastHorn.RockySkull.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBeastHorn.LittleBranch.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBeastHorn.Boomerang.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBeastHorn.Imp.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBeastHorn.Lump.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBeastHorn.Merry.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AxieBeastHorn.ToyBall.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBeastHorn.Pocky.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, AxieBeastHorn.BeastBun.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBeastHorn.DualBlade.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, AxieBeastHorn.SmallYak.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBeastHorn.Arco.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x00069358 File Offset: 0x00067558
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBeastHorn> e = new VariantUpdateEventArgs<AxieBeastHorn>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBeastHorn>> onUpdate = AxieBeastHorn.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003B5C RID: 15196 RVA: 0x00067675 File Offset: 0x00065875
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBeast(null);
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x00064F65 File Offset: 0x00063165
		public AxiePartType PartType()
		{
			return AxiePartType.NewHorn(null);
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x0006939D File Offset: 0x0006759D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040012BE RID: 4798
		public const uint UnknownTag = 0U;

		// Token: 0x040012BF RID: 4799
		public const uint LittleBranchTag = 2U;

		// Token: 0x040012C0 RID: 4800
		public const uint ImpTag = 4U;

		// Token: 0x040012C1 RID: 4801
		public const uint MerryTag = 6U;

		// Token: 0x040012C2 RID: 4802
		public const uint PockyTag = 8U;

		// Token: 0x040012C3 RID: 4803
		public const uint DualBladeTag = 10U;

		// Token: 0x040012C4 RID: 4804
		public const uint ArcoTag = 12U;

		// Token: 0x040012C5 RID: 4805
		public const uint RockySkullTag = 1U;

		// Token: 0x040012C6 RID: 4806
		public const uint BoomerangTag = 3U;

		// Token: 0x040012C7 RID: 4807
		public const uint LumpTag = 5U;

		// Token: 0x040012C8 RID: 4808
		public const uint ToyBallTag = 7U;

		// Token: 0x040012C9 RID: 4809
		public const uint BeastBunTag = 9U;

		// Token: 0x040012CA RID: 4810
		public const uint SmallYakTag = 11U;

		// Token: 0x020004B5 RID: 1205
		public sealed class Unknown : IState
		{
			// Token: 0x17000C2F RID: 3119
			// (get) Token: 0x06003B5F RID: 15199 RVA: 0x000693A5 File Offset: 0x000675A5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B60 RID: 15200 RVA: 0x000693AD File Offset: 0x000675AD
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B61 RID: 15201 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B62 RID: 15202 RVA: 0x000693C5 File Offset: 0x000675C5
			internal static AxieBeastHorn.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.Unknown unknown = new AxieBeastHorn.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003B63 RID: 15203 RVA: 0x000693D8 File Offset: 0x000675D8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B64 RID: 15204 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B65 RID: 15205 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B66 RID: 15206 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B67 RID: 15207 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B68 RID: 15208 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B69 RID: 15209 RVA: 0x000693F0 File Offset: 0x000675F0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004B6 RID: 1206
		public sealed class LittleBranch : IState
		{
			// Token: 0x17000C30 RID: 3120
			// (get) Token: 0x06003B6A RID: 15210 RVA: 0x00069419 File Offset: 0x00067619
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B6B RID: 15211 RVA: 0x00069421 File Offset: 0x00067621
			internal LittleBranch(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B6C RID: 15212 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B6D RID: 15213 RVA: 0x00069439 File Offset: 0x00067639
			internal static AxieBeastHorn.LittleBranch Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.LittleBranch littleBranch = new AxieBeastHorn.LittleBranch(path);
				littleBranch.Replace(reader, false);
				return littleBranch;
			}

			// Token: 0x06003B6E RID: 15214 RVA: 0x0006944C File Offset: 0x0006764C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B6F RID: 15215 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B70 RID: 15216 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B71 RID: 15217 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B72 RID: 15218 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B73 RID: 15219 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B74 RID: 15220 RVA: 0x00069464 File Offset: 0x00067664
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.LittleBranch>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.LittleBranch> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.LittleBranch>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004B7 RID: 1207
		public sealed class Imp : IState
		{
			// Token: 0x17000C31 RID: 3121
			// (get) Token: 0x06003B75 RID: 15221 RVA: 0x0006948D File Offset: 0x0006768D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B76 RID: 15222 RVA: 0x00069495 File Offset: 0x00067695
			internal Imp(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B77 RID: 15223 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B78 RID: 15224 RVA: 0x000694AD File Offset: 0x000676AD
			internal static AxieBeastHorn.Imp Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.Imp imp = new AxieBeastHorn.Imp(path);
				imp.Replace(reader, false);
				return imp;
			}

			// Token: 0x06003B79 RID: 15225 RVA: 0x000694C0 File Offset: 0x000676C0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B7A RID: 15226 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B7B RID: 15227 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B7C RID: 15228 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B7D RID: 15229 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B7E RID: 15230 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B7F RID: 15231 RVA: 0x000694D8 File Offset: 0x000676D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.Imp>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.Imp> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.Imp>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004B8 RID: 1208
		public sealed class Merry : IState
		{
			// Token: 0x17000C32 RID: 3122
			// (get) Token: 0x06003B80 RID: 15232 RVA: 0x00069501 File Offset: 0x00067701
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B81 RID: 15233 RVA: 0x00069509 File Offset: 0x00067709
			internal Merry(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B82 RID: 15234 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B83 RID: 15235 RVA: 0x00069521 File Offset: 0x00067721
			internal static AxieBeastHorn.Merry Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.Merry merry = new AxieBeastHorn.Merry(path);
				merry.Replace(reader, false);
				return merry;
			}

			// Token: 0x06003B84 RID: 15236 RVA: 0x00069534 File Offset: 0x00067734
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B85 RID: 15237 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B86 RID: 15238 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B87 RID: 15239 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B88 RID: 15240 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B89 RID: 15241 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B8A RID: 15242 RVA: 0x0006954C File Offset: 0x0006774C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.Merry>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.Merry> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.Merry>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004B9 RID: 1209
		public sealed class Pocky : IState
		{
			// Token: 0x17000C33 RID: 3123
			// (get) Token: 0x06003B8B RID: 15243 RVA: 0x00069575 File Offset: 0x00067775
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B8C RID: 15244 RVA: 0x0006957D File Offset: 0x0006777D
			internal Pocky(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B8D RID: 15245 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B8E RID: 15246 RVA: 0x00069595 File Offset: 0x00067795
			internal static AxieBeastHorn.Pocky Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.Pocky pocky = new AxieBeastHorn.Pocky(path);
				pocky.Replace(reader, false);
				return pocky;
			}

			// Token: 0x06003B8F RID: 15247 RVA: 0x000695A8 File Offset: 0x000677A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B90 RID: 15248 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B91 RID: 15249 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B92 RID: 15250 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B93 RID: 15251 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B94 RID: 15252 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B95 RID: 15253 RVA: 0x000695C0 File Offset: 0x000677C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.Pocky>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.Pocky> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.Pocky>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004BA RID: 1210
		public sealed class DualBlade : IState
		{
			// Token: 0x17000C34 RID: 3124
			// (get) Token: 0x06003B96 RID: 15254 RVA: 0x000695E9 File Offset: 0x000677E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B97 RID: 15255 RVA: 0x000695F1 File Offset: 0x000677F1
			internal DualBlade(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B98 RID: 15256 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B99 RID: 15257 RVA: 0x00069609 File Offset: 0x00067809
			internal static AxieBeastHorn.DualBlade Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.DualBlade dualBlade = new AxieBeastHorn.DualBlade(path);
				dualBlade.Replace(reader, false);
				return dualBlade;
			}

			// Token: 0x06003B9A RID: 15258 RVA: 0x0006961C File Offset: 0x0006781C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B9B RID: 15259 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B9C RID: 15260 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B9D RID: 15261 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B9E RID: 15262 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B9F RID: 15263 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BA0 RID: 15264 RVA: 0x00069634 File Offset: 0x00067834
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.DualBlade>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.DualBlade> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.DualBlade>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004BB RID: 1211
		public sealed class Arco : IState
		{
			// Token: 0x17000C35 RID: 3125
			// (get) Token: 0x06003BA1 RID: 15265 RVA: 0x0006965D File Offset: 0x0006785D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003BA2 RID: 15266 RVA: 0x00069665 File Offset: 0x00067865
			internal Arco(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003BA3 RID: 15267 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003BA4 RID: 15268 RVA: 0x0006967D File Offset: 0x0006787D
			internal static AxieBeastHorn.Arco Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.Arco arco = new AxieBeastHorn.Arco(path);
				arco.Replace(reader, false);
				return arco;
			}

			// Token: 0x06003BA5 RID: 15269 RVA: 0x00069690 File Offset: 0x00067890
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003BA6 RID: 15270 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003BA7 RID: 15271 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003BA8 RID: 15272 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BA9 RID: 15273 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BAA RID: 15274 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BAB RID: 15275 RVA: 0x000696A8 File Offset: 0x000678A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.Arco>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.Arco> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.Arco>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004BC RID: 1212
		public sealed class RockySkull : IState
		{
			// Token: 0x17000C36 RID: 3126
			// (get) Token: 0x06003BAC RID: 15276 RVA: 0x000696D1 File Offset: 0x000678D1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003BAD RID: 15277 RVA: 0x000696D9 File Offset: 0x000678D9
			internal RockySkull(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003BAE RID: 15278 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003BAF RID: 15279 RVA: 0x000696F1 File Offset: 0x000678F1
			internal static AxieBeastHorn.RockySkull Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.RockySkull rockySkull = new AxieBeastHorn.RockySkull(path);
				rockySkull.Replace(reader, false);
				return rockySkull;
			}

			// Token: 0x06003BB0 RID: 15280 RVA: 0x00069704 File Offset: 0x00067904
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003BB1 RID: 15281 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003BB2 RID: 15282 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003BB3 RID: 15283 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BB4 RID: 15284 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BB5 RID: 15285 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BB6 RID: 15286 RVA: 0x0006971C File Offset: 0x0006791C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.RockySkull>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.RockySkull> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.RockySkull>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004BD RID: 1213
		public sealed class Boomerang : IState
		{
			// Token: 0x17000C37 RID: 3127
			// (get) Token: 0x06003BB7 RID: 15287 RVA: 0x00069745 File Offset: 0x00067945
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003BB8 RID: 15288 RVA: 0x0006974D File Offset: 0x0006794D
			internal Boomerang(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003BB9 RID: 15289 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003BBA RID: 15290 RVA: 0x00069765 File Offset: 0x00067965
			internal static AxieBeastHorn.Boomerang Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.Boomerang boomerang = new AxieBeastHorn.Boomerang(path);
				boomerang.Replace(reader, false);
				return boomerang;
			}

			// Token: 0x06003BBB RID: 15291 RVA: 0x00069778 File Offset: 0x00067978
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003BBC RID: 15292 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003BBD RID: 15293 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003BBE RID: 15294 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BBF RID: 15295 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BC0 RID: 15296 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BC1 RID: 15297 RVA: 0x00069790 File Offset: 0x00067990
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.Boomerang>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.Boomerang> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.Boomerang>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004BE RID: 1214
		public sealed class Lump : IState
		{
			// Token: 0x17000C38 RID: 3128
			// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x000697B9 File Offset: 0x000679B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003BC3 RID: 15299 RVA: 0x000697C1 File Offset: 0x000679C1
			internal Lump(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003BC4 RID: 15300 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003BC5 RID: 15301 RVA: 0x000697D9 File Offset: 0x000679D9
			internal static AxieBeastHorn.Lump Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.Lump lump = new AxieBeastHorn.Lump(path);
				lump.Replace(reader, false);
				return lump;
			}

			// Token: 0x06003BC6 RID: 15302 RVA: 0x000697EC File Offset: 0x000679EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003BC7 RID: 15303 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003BC8 RID: 15304 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003BC9 RID: 15305 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BCA RID: 15306 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BCB RID: 15307 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BCC RID: 15308 RVA: 0x00069804 File Offset: 0x00067A04
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.Lump>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.Lump> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.Lump>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004BF RID: 1215
		public sealed class ToyBall : IState
		{
			// Token: 0x17000C39 RID: 3129
			// (get) Token: 0x06003BCD RID: 15309 RVA: 0x0006982D File Offset: 0x00067A2D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003BCE RID: 15310 RVA: 0x00069835 File Offset: 0x00067A35
			internal ToyBall(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003BCF RID: 15311 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003BD0 RID: 15312 RVA: 0x0006984D File Offset: 0x00067A4D
			internal static AxieBeastHorn.ToyBall Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.ToyBall toyBall = new AxieBeastHorn.ToyBall(path);
				toyBall.Replace(reader, false);
				return toyBall;
			}

			// Token: 0x06003BD1 RID: 15313 RVA: 0x00069860 File Offset: 0x00067A60
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003BD2 RID: 15314 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003BD3 RID: 15315 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003BD4 RID: 15316 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BD5 RID: 15317 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BD6 RID: 15318 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BD7 RID: 15319 RVA: 0x00069878 File Offset: 0x00067A78
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.ToyBall>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.ToyBall> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.ToyBall>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004C0 RID: 1216
		public sealed class BeastBun : IState
		{
			// Token: 0x17000C3A RID: 3130
			// (get) Token: 0x06003BD8 RID: 15320 RVA: 0x000698A1 File Offset: 0x00067AA1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003BD9 RID: 15321 RVA: 0x000698A9 File Offset: 0x00067AA9
			internal BeastBun(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003BDA RID: 15322 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003BDB RID: 15323 RVA: 0x000698C1 File Offset: 0x00067AC1
			internal static AxieBeastHorn.BeastBun Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.BeastBun beastBun = new AxieBeastHorn.BeastBun(path);
				beastBun.Replace(reader, false);
				return beastBun;
			}

			// Token: 0x06003BDC RID: 15324 RVA: 0x000698D4 File Offset: 0x00067AD4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003BDD RID: 15325 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003BDE RID: 15326 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003BDF RID: 15327 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BE0 RID: 15328 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BE1 RID: 15329 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BE2 RID: 15330 RVA: 0x000698EC File Offset: 0x00067AEC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.BeastBun>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.BeastBun> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.BeastBun>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004C1 RID: 1217
		public sealed class SmallYak : IState
		{
			// Token: 0x17000C3B RID: 3131
			// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x00069915 File Offset: 0x00067B15
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003BE4 RID: 15332 RVA: 0x0006991D File Offset: 0x00067B1D
			internal SmallYak(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003BE5 RID: 15333 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003BE6 RID: 15334 RVA: 0x00069935 File Offset: 0x00067B35
			internal static AxieBeastHorn.SmallYak Deserialize(IReader reader, Path path = null)
			{
				AxieBeastHorn.SmallYak smallYak = new AxieBeastHorn.SmallYak(path);
				smallYak.Replace(reader, false);
				return smallYak;
			}

			// Token: 0x06003BE7 RID: 15335 RVA: 0x00069948 File Offset: 0x00067B48
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003BE8 RID: 15336 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003BE9 RID: 15337 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003BEA RID: 15338 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BEB RID: 15339 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BEC RID: 15340 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003BED RID: 15341 RVA: 0x00069960 File Offset: 0x00067B60
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastHorn.SmallYak>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastHorn.SmallYak> e = new FieldUpdateEventArgs<TValue, AxieBeastHorn.SmallYak>(tag, newValue, oldValue, this);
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
