using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005D3 RID: 1491
	public sealed class AxiePlantEars : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06004C1F RID: 19487 RVA: 0x0007DC29 File Offset: 0x0007BE29
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06004C20 RID: 19488 RVA: 0x0007DC31 File Offset: 0x0007BE31
		// (set) Token: 0x06004C21 RID: 19489 RVA: 0x0007DC39 File Offset: 0x0007BE39
		public uint Tag { get; set; }

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06004C22 RID: 19490 RVA: 0x0007DC42 File Offset: 0x0007BE42
		// (set) Token: 0x06004C23 RID: 19491 RVA: 0x0007DC4A File Offset: 0x0007BE4A
		public IState Variant { get; set; }

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06004C24 RID: 19492 RVA: 0x0007DC53 File Offset: 0x0007BE53
		[JsonIgnore]
		public AxiePlantEars.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxiePlantEars.Unknown;
			}
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06004C25 RID: 19493 RVA: 0x0007DC60 File Offset: 0x0007BE60
		[JsonIgnore]
		public AxiePlantEars.Leafy LeafyVariant
		{
			get
			{
				return this.Variant as AxiePlantEars.Leafy;
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06004C26 RID: 19494 RVA: 0x0007DC6D File Offset: 0x0007BE6D
		[JsonIgnore]
		public AxiePlantEars.Clover CloverVariant
		{
			get
			{
				return this.Variant as AxiePlantEars.Clover;
			}
		}

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06004C27 RID: 19495 RVA: 0x0007DC7A File Offset: 0x0007BE7A
		[JsonIgnore]
		public AxiePlantEars.Rosa RosaVariant
		{
			get
			{
				return this.Variant as AxiePlantEars.Rosa;
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06004C28 RID: 19496 RVA: 0x0007DC87 File Offset: 0x0007BE87
		[JsonIgnore]
		public AxiePlantEars.Sakura SakuraVariant
		{
			get
			{
				return this.Variant as AxiePlantEars.Sakura;
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06004C29 RID: 19497 RVA: 0x0007DC94 File Offset: 0x0007BE94
		[JsonIgnore]
		public AxiePlantEars.Hollow HollowVariant
		{
			get
			{
				return this.Variant as AxiePlantEars.Hollow;
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06004C2A RID: 19498 RVA: 0x0007DCA1 File Offset: 0x0007BEA1
		[JsonIgnore]
		public AxiePlantEars.Lotus LotusVariant
		{
			get
			{
				return this.Variant as AxiePlantEars.Lotus;
			}
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06004C2B RID: 19499 RVA: 0x0007DCAE File Offset: 0x0007BEAE
		[JsonIgnore]
		public AxiePlantEars.GreenwoodRhythm GreenwoodRhythmVariant
		{
			get
			{
				return this.Variant as AxiePlantEars.GreenwoodRhythm;
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06004C2C RID: 19500 RVA: 0x0007DCBB File Offset: 0x0007BEBB
		[JsonIgnore]
		public AxiePlantEars.Turnip TurnipVariant
		{
			get
			{
				return this.Variant as AxiePlantEars.Turnip;
			}
		}

		// Token: 0x06004C2D RID: 19501 RVA: 0x0007DCC8 File Offset: 0x0007BEC8
		public AxiePlantEars(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004C2E RID: 19502 RVA: 0x0007DCD4 File Offset: 0x0007BED4
		public AxiePlantEars(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxiePlantEars.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxiePlantEars.GreenwoodRhythm(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxiePlantEars.Leafy(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxiePlantEars.Turnip(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxiePlantEars.Clover(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxiePlantEars.Rosa(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxiePlantEars.Sakura(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxiePlantEars.Hollow(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxiePlantEars.Lotus(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxiePlantEars.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004C2F RID: 19503 RVA: 0x0007DE2E File Offset: 0x0007C02E
		public static AxiePlantEars NewUnknown(Path path = null)
		{
			return new AxiePlantEars(path, 0U);
		}

		// Token: 0x06004C30 RID: 19504 RVA: 0x0007DE37 File Offset: 0x0007C037
		public static AxiePlantEars NewLeafy(Path path = null)
		{
			return new AxiePlantEars(path, 2U);
		}

		// Token: 0x06004C31 RID: 19505 RVA: 0x0007DE40 File Offset: 0x0007C040
		public static AxiePlantEars NewClover(Path path = null)
		{
			return new AxiePlantEars(path, 4U);
		}

		// Token: 0x06004C32 RID: 19506 RVA: 0x0007DE49 File Offset: 0x0007C049
		public static AxiePlantEars NewRosa(Path path = null)
		{
			return new AxiePlantEars(path, 6U);
		}

		// Token: 0x06004C33 RID: 19507 RVA: 0x0007DE52 File Offset: 0x0007C052
		public static AxiePlantEars NewSakura(Path path = null)
		{
			return new AxiePlantEars(path, 8U);
		}

		// Token: 0x06004C34 RID: 19508 RVA: 0x0007DE5B File Offset: 0x0007C05B
		public static AxiePlantEars NewHollow(Path path = null)
		{
			return new AxiePlantEars(path, 10U);
		}

		// Token: 0x06004C35 RID: 19509 RVA: 0x0007DE65 File Offset: 0x0007C065
		public static AxiePlantEars NewLotus(Path path = null)
		{
			return new AxiePlantEars(path, 12U);
		}

		// Token: 0x06004C36 RID: 19510 RVA: 0x0007DE6F File Offset: 0x0007C06F
		public static AxiePlantEars NewGreenwoodRhythm(Path path = null)
		{
			return new AxiePlantEars(path, 1U);
		}

		// Token: 0x06004C37 RID: 19511 RVA: 0x0007DE78 File Offset: 0x0007C078
		public static AxiePlantEars NewTurnip(Path path = null)
		{
			return new AxiePlantEars(path, 3U);
		}

		// Token: 0x140002C1 RID: 705
		// (add) Token: 0x06004C38 RID: 19512 RVA: 0x0007DE84 File Offset: 0x0007C084
		// (remove) Token: 0x06004C39 RID: 19513 RVA: 0x0007DEB8 File Offset: 0x0007C0B8
		public static event EventHandler<VariantUpdateEventArgs<AxiePlantEars>> OnUpdate;

		// Token: 0x06004C3A RID: 19514 RVA: 0x0007DEEB File Offset: 0x0007C0EB
		public static void ClearUpdateHandlers()
		{
			AxiePlantEars.OnUpdate = null;
		}

		// Token: 0x06004C3B RID: 19515 RVA: 0x0007DEF3 File Offset: 0x0007C0F3
		public static AxiePlantEars Deserialize(IReader reader, Path path = null)
		{
			AxiePlantEars axiePlantEars = new AxiePlantEars(path);
			axiePlantEars.Replace(reader, false);
			return axiePlantEars;
		}

		// Token: 0x06004C3C RID: 19516 RVA: 0x0007DF04 File Offset: 0x0007C104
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
			case 6U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004C3D RID: 19517 RVA: 0x0007DF95 File Offset: 0x0007C195
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004C3E RID: 19518 RVA: 0x0007DFA8 File Offset: 0x0007C1A8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxiePlantEars.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxiePlantEars.GreenwoodRhythm.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxiePlantEars.Leafy.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxiePlantEars.Turnip.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxiePlantEars.Clover.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxiePlantEars.Rosa.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxiePlantEars.Sakura.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxiePlantEars.Hollow.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxiePlantEars.Lotus.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004C3F RID: 19519 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004C40 RID: 19520 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004C41 RID: 19521 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004C42 RID: 19522 RVA: 0x0007E0FC File Offset: 0x0007C2FC
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxiePlantEars> e = new VariantUpdateEventArgs<AxiePlantEars>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxiePlantEars>> onUpdate = AxiePlantEars.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004C43 RID: 19523 RVA: 0x0007D6A9 File Offset: 0x0007B8A9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewPlant(null);
		}

		// Token: 0x06004C44 RID: 19524 RVA: 0x00063E41 File Offset: 0x00062041
		public AxiePartType PartType()
		{
			return AxiePartType.NewEars(null);
		}

		// Token: 0x06004C45 RID: 19525 RVA: 0x0007E141 File Offset: 0x0007C341
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040015BD RID: 5565
		public const uint UnknownTag = 0U;

		// Token: 0x040015BE RID: 5566
		public const uint LeafyTag = 2U;

		// Token: 0x040015BF RID: 5567
		public const uint CloverTag = 4U;

		// Token: 0x040015C0 RID: 5568
		public const uint RosaTag = 6U;

		// Token: 0x040015C1 RID: 5569
		public const uint SakuraTag = 8U;

		// Token: 0x040015C2 RID: 5570
		public const uint HollowTag = 10U;

		// Token: 0x040015C3 RID: 5571
		public const uint LotusTag = 12U;

		// Token: 0x040015C4 RID: 5572
		public const uint GreenwoodRhythmTag = 1U;

		// Token: 0x040015C5 RID: 5573
		public const uint TurnipTag = 3U;

		// Token: 0x020005D4 RID: 1492
		public sealed class Unknown : IState
		{
			// Token: 0x17000EC7 RID: 3783
			// (get) Token: 0x06004C46 RID: 19526 RVA: 0x0007E149 File Offset: 0x0007C349
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C47 RID: 19527 RVA: 0x0007E151 File Offset: 0x0007C351
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C48 RID: 19528 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C49 RID: 19529 RVA: 0x0007E169 File Offset: 0x0007C369
			internal static AxiePlantEars.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEars.Unknown unknown = new AxiePlantEars.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004C4A RID: 19530 RVA: 0x0007E17C File Offset: 0x0007C37C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C4B RID: 19531 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C4C RID: 19532 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C4D RID: 19533 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C4E RID: 19534 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C4F RID: 19535 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C50 RID: 19536 RVA: 0x0007E194 File Offset: 0x0007C394
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEars.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEars.Unknown> e = new FieldUpdateEventArgs<TValue, AxiePlantEars.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005D5 RID: 1493
		public sealed class Leafy : IState
		{
			// Token: 0x17000EC8 RID: 3784
			// (get) Token: 0x06004C51 RID: 19537 RVA: 0x0007E1BD File Offset: 0x0007C3BD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C52 RID: 19538 RVA: 0x0007E1C5 File Offset: 0x0007C3C5
			internal Leafy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C53 RID: 19539 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C54 RID: 19540 RVA: 0x0007E1DD File Offset: 0x0007C3DD
			internal static AxiePlantEars.Leafy Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEars.Leafy leafy = new AxiePlantEars.Leafy(path);
				leafy.Replace(reader, false);
				return leafy;
			}

			// Token: 0x06004C55 RID: 19541 RVA: 0x0007E1F0 File Offset: 0x0007C3F0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C56 RID: 19542 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C57 RID: 19543 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C58 RID: 19544 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C59 RID: 19545 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C5A RID: 19546 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C5B RID: 19547 RVA: 0x0007E208 File Offset: 0x0007C408
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEars.Leafy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEars.Leafy> e = new FieldUpdateEventArgs<TValue, AxiePlantEars.Leafy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005D6 RID: 1494
		public sealed class Clover : IState
		{
			// Token: 0x17000EC9 RID: 3785
			// (get) Token: 0x06004C5C RID: 19548 RVA: 0x0007E231 File Offset: 0x0007C431
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C5D RID: 19549 RVA: 0x0007E239 File Offset: 0x0007C439
			internal Clover(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C5E RID: 19550 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C5F RID: 19551 RVA: 0x0007E251 File Offset: 0x0007C451
			internal static AxiePlantEars.Clover Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEars.Clover clover = new AxiePlantEars.Clover(path);
				clover.Replace(reader, false);
				return clover;
			}

			// Token: 0x06004C60 RID: 19552 RVA: 0x0007E264 File Offset: 0x0007C464
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C61 RID: 19553 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C62 RID: 19554 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C63 RID: 19555 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C64 RID: 19556 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C65 RID: 19557 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C66 RID: 19558 RVA: 0x0007E27C File Offset: 0x0007C47C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEars.Clover>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEars.Clover> e = new FieldUpdateEventArgs<TValue, AxiePlantEars.Clover>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005D7 RID: 1495
		public sealed class Rosa : IState
		{
			// Token: 0x17000ECA RID: 3786
			// (get) Token: 0x06004C67 RID: 19559 RVA: 0x0007E2A5 File Offset: 0x0007C4A5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C68 RID: 19560 RVA: 0x0007E2AD File Offset: 0x0007C4AD
			internal Rosa(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C69 RID: 19561 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C6A RID: 19562 RVA: 0x0007E2C5 File Offset: 0x0007C4C5
			internal static AxiePlantEars.Rosa Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEars.Rosa rosa = new AxiePlantEars.Rosa(path);
				rosa.Replace(reader, false);
				return rosa;
			}

			// Token: 0x06004C6B RID: 19563 RVA: 0x0007E2D8 File Offset: 0x0007C4D8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C6C RID: 19564 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C6D RID: 19565 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C6E RID: 19566 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C6F RID: 19567 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C70 RID: 19568 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C71 RID: 19569 RVA: 0x0007E2F0 File Offset: 0x0007C4F0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEars.Rosa>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEars.Rosa> e = new FieldUpdateEventArgs<TValue, AxiePlantEars.Rosa>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005D8 RID: 1496
		public sealed class Sakura : IState
		{
			// Token: 0x17000ECB RID: 3787
			// (get) Token: 0x06004C72 RID: 19570 RVA: 0x0007E319 File Offset: 0x0007C519
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C73 RID: 19571 RVA: 0x0007E321 File Offset: 0x0007C521
			internal Sakura(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C74 RID: 19572 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C75 RID: 19573 RVA: 0x0007E339 File Offset: 0x0007C539
			internal static AxiePlantEars.Sakura Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEars.Sakura sakura = new AxiePlantEars.Sakura(path);
				sakura.Replace(reader, false);
				return sakura;
			}

			// Token: 0x06004C76 RID: 19574 RVA: 0x0007E34C File Offset: 0x0007C54C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C77 RID: 19575 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C78 RID: 19576 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C79 RID: 19577 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C7A RID: 19578 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C7B RID: 19579 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C7C RID: 19580 RVA: 0x0007E364 File Offset: 0x0007C564
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEars.Sakura>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEars.Sakura> e = new FieldUpdateEventArgs<TValue, AxiePlantEars.Sakura>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005D9 RID: 1497
		public sealed class Hollow : IState
		{
			// Token: 0x17000ECC RID: 3788
			// (get) Token: 0x06004C7D RID: 19581 RVA: 0x0007E38D File Offset: 0x0007C58D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C7E RID: 19582 RVA: 0x0007E395 File Offset: 0x0007C595
			internal Hollow(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C7F RID: 19583 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C80 RID: 19584 RVA: 0x0007E3AD File Offset: 0x0007C5AD
			internal static AxiePlantEars.Hollow Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEars.Hollow hollow = new AxiePlantEars.Hollow(path);
				hollow.Replace(reader, false);
				return hollow;
			}

			// Token: 0x06004C81 RID: 19585 RVA: 0x0007E3C0 File Offset: 0x0007C5C0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C82 RID: 19586 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C83 RID: 19587 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C84 RID: 19588 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C85 RID: 19589 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C86 RID: 19590 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C87 RID: 19591 RVA: 0x0007E3D8 File Offset: 0x0007C5D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEars.Hollow>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEars.Hollow> e = new FieldUpdateEventArgs<TValue, AxiePlantEars.Hollow>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005DA RID: 1498
		public sealed class Lotus : IState
		{
			// Token: 0x17000ECD RID: 3789
			// (get) Token: 0x06004C88 RID: 19592 RVA: 0x0007E401 File Offset: 0x0007C601
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C89 RID: 19593 RVA: 0x0007E409 File Offset: 0x0007C609
			internal Lotus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C8A RID: 19594 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C8B RID: 19595 RVA: 0x0007E421 File Offset: 0x0007C621
			internal static AxiePlantEars.Lotus Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEars.Lotus lotus = new AxiePlantEars.Lotus(path);
				lotus.Replace(reader, false);
				return lotus;
			}

			// Token: 0x06004C8C RID: 19596 RVA: 0x0007E434 File Offset: 0x0007C634
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C8D RID: 19597 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C8E RID: 19598 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C8F RID: 19599 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C90 RID: 19600 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C91 RID: 19601 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C92 RID: 19602 RVA: 0x0007E44C File Offset: 0x0007C64C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEars.Lotus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEars.Lotus> e = new FieldUpdateEventArgs<TValue, AxiePlantEars.Lotus>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005DB RID: 1499
		public sealed class GreenwoodRhythm : IState
		{
			// Token: 0x17000ECE RID: 3790
			// (get) Token: 0x06004C93 RID: 19603 RVA: 0x0007E475 File Offset: 0x0007C675
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C94 RID: 19604 RVA: 0x0007E47D File Offset: 0x0007C67D
			internal GreenwoodRhythm(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C95 RID: 19605 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C96 RID: 19606 RVA: 0x0007E495 File Offset: 0x0007C695
			internal static AxiePlantEars.GreenwoodRhythm Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEars.GreenwoodRhythm greenwoodRhythm = new AxiePlantEars.GreenwoodRhythm(path);
				greenwoodRhythm.Replace(reader, false);
				return greenwoodRhythm;
			}

			// Token: 0x06004C97 RID: 19607 RVA: 0x0007E4A8 File Offset: 0x0007C6A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C98 RID: 19608 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C99 RID: 19609 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C9A RID: 19610 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C9B RID: 19611 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C9C RID: 19612 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C9D RID: 19613 RVA: 0x0007E4C0 File Offset: 0x0007C6C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEars.GreenwoodRhythm>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEars.GreenwoodRhythm> e = new FieldUpdateEventArgs<TValue, AxiePlantEars.GreenwoodRhythm>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005DC RID: 1500
		public sealed class Turnip : IState
		{
			// Token: 0x17000ECF RID: 3791
			// (get) Token: 0x06004C9E RID: 19614 RVA: 0x0007E4E9 File Offset: 0x0007C6E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C9F RID: 19615 RVA: 0x0007E4F1 File Offset: 0x0007C6F1
			internal Turnip(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004CA0 RID: 19616 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004CA1 RID: 19617 RVA: 0x0007E509 File Offset: 0x0007C709
			internal static AxiePlantEars.Turnip Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEars.Turnip turnip = new AxiePlantEars.Turnip(path);
				turnip.Replace(reader, false);
				return turnip;
			}

			// Token: 0x06004CA2 RID: 19618 RVA: 0x0007E51C File Offset: 0x0007C71C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004CA3 RID: 19619 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004CA4 RID: 19620 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004CA5 RID: 19621 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CA6 RID: 19622 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CA7 RID: 19623 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CA8 RID: 19624 RVA: 0x0007E534 File Offset: 0x0007C734
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEars.Turnip>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEars.Turnip> e = new FieldUpdateEventArgs<TValue, AxiePlantEars.Turnip>(tag, newValue, oldValue, this);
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
