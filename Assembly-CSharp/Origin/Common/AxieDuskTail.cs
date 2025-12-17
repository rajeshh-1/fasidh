using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000593 RID: 1427
	public sealed class AxieDuskTail : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06004827 RID: 18471 RVA: 0x000788A5 File Offset: 0x00076AA5
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06004828 RID: 18472 RVA: 0x000788AD File Offset: 0x00076AAD
		// (set) Token: 0x06004829 RID: 18473 RVA: 0x000788B5 File Offset: 0x00076AB5
		public uint Tag { get; set; }

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x0600482A RID: 18474 RVA: 0x000788BE File Offset: 0x00076ABE
		// (set) Token: 0x0600482B RID: 18475 RVA: 0x000788C6 File Offset: 0x00076AC6
		public IState Variant { get; set; }

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x0600482C RID: 18476 RVA: 0x000788CF File Offset: 0x00076ACF
		[JsonIgnore]
		public AxieDuskTail.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDuskTail.Unknown;
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x0600482D RID: 18477 RVA: 0x000788DC File Offset: 0x00076ADC
		[JsonIgnore]
		public AxieDuskTail.Maraca MaracaVariant
		{
			get
			{
				return this.Variant as AxieDuskTail.Maraca;
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x0600482E RID: 18478 RVA: 0x000788E9 File Offset: 0x00076AE9
		[JsonIgnore]
		public AxieDuskTail.BlackGourd BlackGourdVariant
		{
			get
			{
				return this.Variant as AxieDuskTail.BlackGourd;
			}
		}

		// Token: 0x0600482F RID: 18479 RVA: 0x000788F6 File Offset: 0x00076AF6
		public AxieDuskTail(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004830 RID: 18480 RVA: 0x00078900 File Offset: 0x00076B00
		public AxieDuskTail(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieDuskTail.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieDuskTail.Maraca(this.Path.GetNested(1U));
				return;
			case 3U:
				this.Variant = new AxieDuskTail.BlackGourd(this.Path.GetNested(3U));
				return;
			}
			this.Variant = new AxieDuskTail.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004831 RID: 18481 RVA: 0x000789A1 File Offset: 0x00076BA1
		public static AxieDuskTail NewUnknown(Path path = null)
		{
			return new AxieDuskTail(path, 0U);
		}

		// Token: 0x06004832 RID: 18482 RVA: 0x000789AA File Offset: 0x00076BAA
		public static AxieDuskTail NewMaraca(Path path = null)
		{
			return new AxieDuskTail(path, 1U);
		}

		// Token: 0x06004833 RID: 18483 RVA: 0x000789B3 File Offset: 0x00076BB3
		public static AxieDuskTail NewBlackGourd(Path path = null)
		{
			return new AxieDuskTail(path, 3U);
		}

		// Token: 0x140002A2 RID: 674
		// (add) Token: 0x06004834 RID: 18484 RVA: 0x000789BC File Offset: 0x00076BBC
		// (remove) Token: 0x06004835 RID: 18485 RVA: 0x000789F0 File Offset: 0x00076BF0
		public static event EventHandler<VariantUpdateEventArgs<AxieDuskTail>> OnUpdate;

		// Token: 0x06004836 RID: 18486 RVA: 0x00078A23 File Offset: 0x00076C23
		public static void ClearUpdateHandlers()
		{
			AxieDuskTail.OnUpdate = null;
		}

		// Token: 0x06004837 RID: 18487 RVA: 0x00078A2B File Offset: 0x00076C2B
		public static AxieDuskTail Deserialize(IReader reader, Path path = null)
		{
			AxieDuskTail axieDuskTail = new AxieDuskTail(path);
			axieDuskTail.Replace(reader, false);
			return axieDuskTail;
		}

		// Token: 0x06004838 RID: 18488 RVA: 0x00078A3C File Offset: 0x00076C3C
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
			}
			return null;
		}

		// Token: 0x06004839 RID: 18489 RVA: 0x00078A7F File Offset: 0x00076C7F
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600483A RID: 18490 RVA: 0x00078A94 File Offset: 0x00076C94
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieDuskTail.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieDuskTail.Maraca.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieDuskTail.BlackGourd.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600483B RID: 18491 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600483C RID: 18492 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600483E RID: 18494 RVA: 0x00078B14 File Offset: 0x00076D14
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDuskTail> e = new VariantUpdateEventArgs<AxieDuskTail>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDuskTail>> onUpdate = AxieDuskTail.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x00076A55 File Offset: 0x00074C55
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDusk(null);
		}

		// Token: 0x06004840 RID: 18496 RVA: 0x00066D89 File Offset: 0x00064F89
		public AxiePartType PartType()
		{
			return AxiePartType.NewTail(null);
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x00078B59 File Offset: 0x00076D59
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001501 RID: 5377
		public const uint UnknownTag = 0U;

		// Token: 0x04001502 RID: 5378
		public const uint MaracaTag = 1U;

		// Token: 0x04001503 RID: 5379
		public const uint BlackGourdTag = 3U;

		// Token: 0x02000594 RID: 1428
		public sealed class Unknown : IState
		{
			// Token: 0x17000E23 RID: 3619
			// (get) Token: 0x06004842 RID: 18498 RVA: 0x00078B61 File Offset: 0x00076D61
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004843 RID: 18499 RVA: 0x00078B69 File Offset: 0x00076D69
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004844 RID: 18500 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004845 RID: 18501 RVA: 0x00078B81 File Offset: 0x00076D81
			internal static AxieDuskTail.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDuskTail.Unknown unknown = new AxieDuskTail.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004846 RID: 18502 RVA: 0x00078B94 File Offset: 0x00076D94
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004847 RID: 18503 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004848 RID: 18504 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004849 RID: 18505 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600484A RID: 18506 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600484B RID: 18507 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600484C RID: 18508 RVA: 0x00078BAC File Offset: 0x00076DAC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskTail.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskTail.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDuskTail.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000595 RID: 1429
		public sealed class Maraca : IState
		{
			// Token: 0x17000E24 RID: 3620
			// (get) Token: 0x0600484D RID: 18509 RVA: 0x00078BD5 File Offset: 0x00076DD5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600484E RID: 18510 RVA: 0x00078BDD File Offset: 0x00076DDD
			internal Maraca(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600484F RID: 18511 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004850 RID: 18512 RVA: 0x00078BF5 File Offset: 0x00076DF5
			internal static AxieDuskTail.Maraca Deserialize(IReader reader, Path path = null)
			{
				AxieDuskTail.Maraca maraca = new AxieDuskTail.Maraca(path);
				maraca.Replace(reader, false);
				return maraca;
			}

			// Token: 0x06004851 RID: 18513 RVA: 0x00078C08 File Offset: 0x00076E08
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004852 RID: 18514 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004853 RID: 18515 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004854 RID: 18516 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004855 RID: 18517 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004856 RID: 18518 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004857 RID: 18519 RVA: 0x00078C20 File Offset: 0x00076E20
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskTail.Maraca>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskTail.Maraca> e = new FieldUpdateEventArgs<TValue, AxieDuskTail.Maraca>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000596 RID: 1430
		public sealed class BlackGourd : IState
		{
			// Token: 0x17000E25 RID: 3621
			// (get) Token: 0x06004858 RID: 18520 RVA: 0x00078C49 File Offset: 0x00076E49
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004859 RID: 18521 RVA: 0x00078C51 File Offset: 0x00076E51
			internal BlackGourd(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600485A RID: 18522 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600485B RID: 18523 RVA: 0x00078C69 File Offset: 0x00076E69
			internal static AxieDuskTail.BlackGourd Deserialize(IReader reader, Path path = null)
			{
				AxieDuskTail.BlackGourd blackGourd = new AxieDuskTail.BlackGourd(path);
				blackGourd.Replace(reader, false);
				return blackGourd;
			}

			// Token: 0x0600485C RID: 18524 RVA: 0x00078C7C File Offset: 0x00076E7C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600485D RID: 18525 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600485E RID: 18526 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600485F RID: 18527 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004860 RID: 18528 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004861 RID: 18529 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004862 RID: 18530 RVA: 0x00078C94 File Offset: 0x00076E94
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskTail.BlackGourd>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskTail.BlackGourd> e = new FieldUpdateEventArgs<TValue, AxieDuskTail.BlackGourd>(tag, newValue, oldValue, this);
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
