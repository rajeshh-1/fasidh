using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200055C RID: 1372
	public sealed class AxieDawnBack : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x060044B8 RID: 17592 RVA: 0x00074461 File Offset: 0x00072661
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x060044B9 RID: 17593 RVA: 0x00074469 File Offset: 0x00072669
		// (set) Token: 0x060044BA RID: 17594 RVA: 0x00074471 File Offset: 0x00072671
		public uint Tag { get; set; }

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x060044BB RID: 17595 RVA: 0x0007447A File Offset: 0x0007267A
		// (set) Token: 0x060044BC RID: 17596 RVA: 0x00074482 File Offset: 0x00072682
		public IState Variant { get; set; }

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x060044BD RID: 17597 RVA: 0x0007448B File Offset: 0x0007268B
		[JsonIgnore]
		public AxieDawnBack.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDawnBack.Unknown;
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x060044BE RID: 17598 RVA: 0x00074498 File Offset: 0x00072698
		[JsonIgnore]
		public AxieDawnBack.DawnNewBack1 DawnNewBack1Variant
		{
			get
			{
				return this.Variant as AxieDawnBack.DawnNewBack1;
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x060044BF RID: 17599 RVA: 0x000744A5 File Offset: 0x000726A5
		[JsonIgnore]
		public AxieDawnBack.MagicSack MagicSackVariant
		{
			get
			{
				return this.Variant as AxieDawnBack.MagicSack;
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x060044C0 RID: 17600 RVA: 0x000744B2 File Offset: 0x000726B2
		[JsonIgnore]
		public AxieDawnBack.WhiteGourd WhiteGourdVariant
		{
			get
			{
				return this.Variant as AxieDawnBack.WhiteGourd;
			}
		}

		// Token: 0x060044C1 RID: 17601 RVA: 0x000744BF File Offset: 0x000726BF
		public AxieDawnBack(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060044C2 RID: 17602 RVA: 0x000744CC File Offset: 0x000726CC
		public AxieDawnBack(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieDawnBack.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieDawnBack.DawnNewBack1(this.Path.GetNested(1U));
				return;
			case 3U:
				this.Variant = new AxieDawnBack.MagicSack(this.Path.GetNested(3U));
				return;
			case 5U:
				this.Variant = new AxieDawnBack.WhiteGourd(this.Path.GetNested(5U));
				return;
			}
			this.Variant = new AxieDawnBack.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x060044C3 RID: 17603 RVA: 0x0007458D File Offset: 0x0007278D
		public static AxieDawnBack NewUnknown(Path path = null)
		{
			return new AxieDawnBack(path, 0U);
		}

		// Token: 0x060044C4 RID: 17604 RVA: 0x00074596 File Offset: 0x00072796
		public static AxieDawnBack NewDawnNewBack1(Path path = null)
		{
			return new AxieDawnBack(path, 1U);
		}

		// Token: 0x060044C5 RID: 17605 RVA: 0x0007459F File Offset: 0x0007279F
		public static AxieDawnBack NewMagicSack(Path path = null)
		{
			return new AxieDawnBack(path, 3U);
		}

		// Token: 0x060044C6 RID: 17606 RVA: 0x000745A8 File Offset: 0x000727A8
		public static AxieDawnBack NewWhiteGourd(Path path = null)
		{
			return new AxieDawnBack(path, 5U);
		}

		// Token: 0x14000289 RID: 649
		// (add) Token: 0x060044C7 RID: 17607 RVA: 0x000745B4 File Offset: 0x000727B4
		// (remove) Token: 0x060044C8 RID: 17608 RVA: 0x000745E8 File Offset: 0x000727E8
		public static event EventHandler<VariantUpdateEventArgs<AxieDawnBack>> OnUpdate;

		// Token: 0x060044C9 RID: 17609 RVA: 0x0007461B File Offset: 0x0007281B
		public static void ClearUpdateHandlers()
		{
			AxieDawnBack.OnUpdate = null;
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x00074623 File Offset: 0x00072823
		public static AxieDawnBack Deserialize(IReader reader, Path path = null)
		{
			AxieDawnBack axieDawnBack = new AxieDawnBack(path);
			axieDawnBack.Replace(reader, false);
			return axieDawnBack;
		}

		// Token: 0x060044CB RID: 17611 RVA: 0x00074634 File Offset: 0x00072834
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x060044CC RID: 17612 RVA: 0x00074686 File Offset: 0x00072886
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060044CD RID: 17613 RVA: 0x0007469C File Offset: 0x0007289C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieDawnBack.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieDawnBack.DawnNewBack1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieDawnBack.MagicSack.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieDawnBack.WhiteGourd.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x060044CE RID: 17614 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060044CF RID: 17615 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060044D0 RID: 17616 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060044D1 RID: 17617 RVA: 0x00074740 File Offset: 0x00072940
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDawnBack> e = new VariantUpdateEventArgs<AxieDawnBack>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDawnBack>> onUpdate = AxieDawnBack.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x00074785 File Offset: 0x00072985
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDawn(null);
		}

		// Token: 0x060044D3 RID: 17619 RVA: 0x0006363D File Offset: 0x0006183D
		public AxiePartType PartType()
		{
			return AxiePartType.NewBack(null);
		}

		// Token: 0x060044D4 RID: 17620 RVA: 0x0007478D File Offset: 0x0007298D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001461 RID: 5217
		public const uint UnknownTag = 0U;

		// Token: 0x04001462 RID: 5218
		public const uint DawnNewBack1Tag = 1U;

		// Token: 0x04001463 RID: 5219
		public const uint MagicSackTag = 3U;

		// Token: 0x04001464 RID: 5220
		public const uint WhiteGourdTag = 5U;

		// Token: 0x0200055D RID: 1373
		public sealed class Unknown : IState
		{
			// Token: 0x17000D9D RID: 3485
			// (get) Token: 0x060044D5 RID: 17621 RVA: 0x00074795 File Offset: 0x00072995
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060044D6 RID: 17622 RVA: 0x0007479D File Offset: 0x0007299D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060044D7 RID: 17623 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060044D8 RID: 17624 RVA: 0x000747B5 File Offset: 0x000729B5
			internal static AxieDawnBack.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDawnBack.Unknown unknown = new AxieDawnBack.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060044D9 RID: 17625 RVA: 0x000747C8 File Offset: 0x000729C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060044DA RID: 17626 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060044DB RID: 17627 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060044DC RID: 17628 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044DD RID: 17629 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044DE RID: 17630 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044DF RID: 17631 RVA: 0x000747E0 File Offset: 0x000729E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnBack.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnBack.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDawnBack.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200055E RID: 1374
		public sealed class DawnNewBack1 : IState
		{
			// Token: 0x17000D9E RID: 3486
			// (get) Token: 0x060044E0 RID: 17632 RVA: 0x00074809 File Offset: 0x00072A09
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060044E1 RID: 17633 RVA: 0x00074811 File Offset: 0x00072A11
			internal DawnNewBack1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060044E2 RID: 17634 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060044E3 RID: 17635 RVA: 0x00074829 File Offset: 0x00072A29
			internal static AxieDawnBack.DawnNewBack1 Deserialize(IReader reader, Path path = null)
			{
				AxieDawnBack.DawnNewBack1 dawnNewBack = new AxieDawnBack.DawnNewBack1(path);
				dawnNewBack.Replace(reader, false);
				return dawnNewBack;
			}

			// Token: 0x060044E4 RID: 17636 RVA: 0x0007483C File Offset: 0x00072A3C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060044E5 RID: 17637 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060044E6 RID: 17638 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060044E7 RID: 17639 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044E8 RID: 17640 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044E9 RID: 17641 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044EA RID: 17642 RVA: 0x00074854 File Offset: 0x00072A54
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnBack.DawnNewBack1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnBack.DawnNewBack1> e = new FieldUpdateEventArgs<TValue, AxieDawnBack.DawnNewBack1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200055F RID: 1375
		public sealed class MagicSack : IState
		{
			// Token: 0x17000D9F RID: 3487
			// (get) Token: 0x060044EB RID: 17643 RVA: 0x0007487D File Offset: 0x00072A7D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060044EC RID: 17644 RVA: 0x00074885 File Offset: 0x00072A85
			internal MagicSack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060044ED RID: 17645 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060044EE RID: 17646 RVA: 0x0007489D File Offset: 0x00072A9D
			internal static AxieDawnBack.MagicSack Deserialize(IReader reader, Path path = null)
			{
				AxieDawnBack.MagicSack magicSack = new AxieDawnBack.MagicSack(path);
				magicSack.Replace(reader, false);
				return magicSack;
			}

			// Token: 0x060044EF RID: 17647 RVA: 0x000748B0 File Offset: 0x00072AB0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060044F0 RID: 17648 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060044F1 RID: 17649 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060044F2 RID: 17650 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044F3 RID: 17651 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044F4 RID: 17652 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044F5 RID: 17653 RVA: 0x000748C8 File Offset: 0x00072AC8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnBack.MagicSack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnBack.MagicSack> e = new FieldUpdateEventArgs<TValue, AxieDawnBack.MagicSack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000560 RID: 1376
		public sealed class WhiteGourd : IState
		{
			// Token: 0x17000DA0 RID: 3488
			// (get) Token: 0x060044F6 RID: 17654 RVA: 0x000748F1 File Offset: 0x00072AF1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060044F7 RID: 17655 RVA: 0x000748F9 File Offset: 0x00072AF9
			internal WhiteGourd(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060044F8 RID: 17656 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060044F9 RID: 17657 RVA: 0x00074911 File Offset: 0x00072B11
			internal static AxieDawnBack.WhiteGourd Deserialize(IReader reader, Path path = null)
			{
				AxieDawnBack.WhiteGourd whiteGourd = new AxieDawnBack.WhiteGourd(path);
				whiteGourd.Replace(reader, false);
				return whiteGourd;
			}

			// Token: 0x060044FA RID: 17658 RVA: 0x00074924 File Offset: 0x00072B24
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060044FB RID: 17659 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060044FC RID: 17660 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060044FD RID: 17661 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044FE RID: 17662 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044FF RID: 17663 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004500 RID: 17664 RVA: 0x0007493C File Offset: 0x00072B3C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnBack.WhiteGourd>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnBack.WhiteGourd> e = new FieldUpdateEventArgs<TValue, AxieDawnBack.WhiteGourd>(tag, newValue, oldValue, this);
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
