using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000561 RID: 1377
	public sealed class AxieDawnEars : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06004501 RID: 17665 RVA: 0x00074965 File Offset: 0x00072B65
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06004502 RID: 17666 RVA: 0x0007496D File Offset: 0x00072B6D
		// (set) Token: 0x06004503 RID: 17667 RVA: 0x00074975 File Offset: 0x00072B75
		public uint Tag { get; set; }

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06004504 RID: 17668 RVA: 0x0007497E File Offset: 0x00072B7E
		// (set) Token: 0x06004505 RID: 17669 RVA: 0x00074986 File Offset: 0x00072B86
		public IState Variant { get; set; }

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06004506 RID: 17670 RVA: 0x0007498F File Offset: 0x00072B8F
		[JsonIgnore]
		public AxieDawnEars.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDawnEars.Unknown;
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06004507 RID: 17671 RVA: 0x0007499C File Offset: 0x00072B9C
		[JsonIgnore]
		public AxieDawnEars.HarmoniousSilence HarmoniousSilenceVariant
		{
			get
			{
				return this.Variant as AxieDawnEars.HarmoniousSilence;
			}
		}

		// Token: 0x06004508 RID: 17672 RVA: 0x000749A9 File Offset: 0x00072BA9
		public AxieDawnEars(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004509 RID: 17673 RVA: 0x000749B4 File Offset: 0x00072BB4
		public AxieDawnEars(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AxieDawnEars.Unknown(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AxieDawnEars.Unknown(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AxieDawnEars.HarmoniousSilence(this.Path.GetNested(1U));
		}

		// Token: 0x0600450A RID: 17674 RVA: 0x00074A2E File Offset: 0x00072C2E
		public static AxieDawnEars NewUnknown(Path path = null)
		{
			return new AxieDawnEars(path, 0U);
		}

		// Token: 0x0600450B RID: 17675 RVA: 0x00074A37 File Offset: 0x00072C37
		public static AxieDawnEars NewHarmoniousSilence(Path path = null)
		{
			return new AxieDawnEars(path, 1U);
		}

		// Token: 0x1400028A RID: 650
		// (add) Token: 0x0600450C RID: 17676 RVA: 0x00074A40 File Offset: 0x00072C40
		// (remove) Token: 0x0600450D RID: 17677 RVA: 0x00074A74 File Offset: 0x00072C74
		public static event EventHandler<VariantUpdateEventArgs<AxieDawnEars>> OnUpdate;

		// Token: 0x0600450E RID: 17678 RVA: 0x00074AA7 File Offset: 0x00072CA7
		public static void ClearUpdateHandlers()
		{
			AxieDawnEars.OnUpdate = null;
		}

		// Token: 0x0600450F RID: 17679 RVA: 0x00074AAF File Offset: 0x00072CAF
		public static AxieDawnEars Deserialize(IReader reader, Path path = null)
		{
			AxieDawnEars axieDawnEars = new AxieDawnEars(path);
			axieDawnEars.Replace(reader, false);
			return axieDawnEars;
		}

		// Token: 0x06004510 RID: 17680 RVA: 0x00074AC0 File Offset: 0x00072CC0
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
			return new WireType?(WireType.Sized);
		}

		// Token: 0x06004511 RID: 17681 RVA: 0x00074AED File Offset: 0x00072CED
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004512 RID: 17682 RVA: 0x00074B00 File Offset: 0x00072D00
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AxieDawnEars.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AxieDawnEars.HarmoniousSilence.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06004513 RID: 17683 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004514 RID: 17684 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004515 RID: 17685 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004516 RID: 17686 RVA: 0x00074B54 File Offset: 0x00072D54
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDawnEars> e = new VariantUpdateEventArgs<AxieDawnEars>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDawnEars>> onUpdate = AxieDawnEars.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004517 RID: 17687 RVA: 0x00074785 File Offset: 0x00072985
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDawn(null);
		}

		// Token: 0x06004518 RID: 17688 RVA: 0x00063E41 File Offset: 0x00062041
		public AxiePartType PartType()
		{
			return AxiePartType.NewEars(null);
		}

		// Token: 0x06004519 RID: 17689 RVA: 0x00074B99 File Offset: 0x00072D99
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400146D RID: 5229
		public const uint UnknownTag = 0U;

		// Token: 0x0400146E RID: 5230
		public const uint HarmoniousSilenceTag = 1U;

		// Token: 0x02000562 RID: 1378
		public sealed class Unknown : IState
		{
			// Token: 0x17000DA6 RID: 3494
			// (get) Token: 0x0600451A RID: 17690 RVA: 0x00074BA1 File Offset: 0x00072DA1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600451B RID: 17691 RVA: 0x00074BA9 File Offset: 0x00072DA9
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600451C RID: 17692 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600451D RID: 17693 RVA: 0x00074BC1 File Offset: 0x00072DC1
			internal static AxieDawnEars.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDawnEars.Unknown unknown = new AxieDawnEars.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x0600451E RID: 17694 RVA: 0x00074BD4 File Offset: 0x00072DD4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600451F RID: 17695 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004520 RID: 17696 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004521 RID: 17697 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004522 RID: 17698 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004523 RID: 17699 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004524 RID: 17700 RVA: 0x00074BEC File Offset: 0x00072DEC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnEars.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnEars.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDawnEars.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000563 RID: 1379
		public sealed class HarmoniousSilence : IState
		{
			// Token: 0x17000DA7 RID: 3495
			// (get) Token: 0x06004525 RID: 17701 RVA: 0x00074C15 File Offset: 0x00072E15
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004526 RID: 17702 RVA: 0x00074C1D File Offset: 0x00072E1D
			internal HarmoniousSilence(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004527 RID: 17703 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004528 RID: 17704 RVA: 0x00074C35 File Offset: 0x00072E35
			internal static AxieDawnEars.HarmoniousSilence Deserialize(IReader reader, Path path = null)
			{
				AxieDawnEars.HarmoniousSilence harmoniousSilence = new AxieDawnEars.HarmoniousSilence(path);
				harmoniousSilence.Replace(reader, false);
				return harmoniousSilence;
			}

			// Token: 0x06004529 RID: 17705 RVA: 0x00074C48 File Offset: 0x00072E48
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600452A RID: 17706 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600452B RID: 17707 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600452C RID: 17708 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600452D RID: 17709 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600452E RID: 17710 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600452F RID: 17711 RVA: 0x00074C60 File Offset: 0x00072E60
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnEars.HarmoniousSilence>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnEars.HarmoniousSilence> e = new FieldUpdateEventArgs<TValue, AxieDawnEars.HarmoniousSilence>(tag, newValue, oldValue, this);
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
