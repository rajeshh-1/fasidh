using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000575 RID: 1397
	public sealed class AxieDawnTail : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x0600464B RID: 17995 RVA: 0x00076409 File Offset: 0x00074609
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x0600464C RID: 17996 RVA: 0x00076411 File Offset: 0x00074611
		// (set) Token: 0x0600464D RID: 17997 RVA: 0x00076419 File Offset: 0x00074619
		public uint Tag { get; set; }

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x0600464E RID: 17998 RVA: 0x00076422 File Offset: 0x00074622
		// (set) Token: 0x0600464F RID: 17999 RVA: 0x0007642A File Offset: 0x0007462A
		public IState Variant { get; set; }

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06004650 RID: 18000 RVA: 0x00076433 File Offset: 0x00074633
		[JsonIgnore]
		public AxieDawnTail.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDawnTail.Unknown;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06004651 RID: 18001 RVA: 0x00076440 File Offset: 0x00074640
		[JsonIgnore]
		public AxieDawnTail.DawnNewTail1 DawnNewTail1Variant
		{
			get
			{
				return this.Variant as AxieDawnTail.DawnNewTail1;
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06004652 RID: 18002 RVA: 0x0007644D File Offset: 0x0007464D
		[JsonIgnore]
		public AxieDawnTail.AegisTalisman AegisTalismanVariant
		{
			get
			{
				return this.Variant as AxieDawnTail.AegisTalisman;
			}
		}

		// Token: 0x06004653 RID: 18003 RVA: 0x0007645A File Offset: 0x0007465A
		public AxieDawnTail(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004654 RID: 18004 RVA: 0x00076464 File Offset: 0x00074664
		public AxieDawnTail(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieDawnTail.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieDawnTail.DawnNewTail1(this.Path.GetNested(1U));
				return;
			case 3U:
				this.Variant = new AxieDawnTail.AegisTalisman(this.Path.GetNested(3U));
				return;
			}
			this.Variant = new AxieDawnTail.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004655 RID: 18005 RVA: 0x00076505 File Offset: 0x00074705
		public static AxieDawnTail NewUnknown(Path path = null)
		{
			return new AxieDawnTail(path, 0U);
		}

		// Token: 0x06004656 RID: 18006 RVA: 0x0007650E File Offset: 0x0007470E
		public static AxieDawnTail NewDawnNewTail1(Path path = null)
		{
			return new AxieDawnTail(path, 1U);
		}

		// Token: 0x06004657 RID: 18007 RVA: 0x00076517 File Offset: 0x00074717
		public static AxieDawnTail NewAegisTalisman(Path path = null)
		{
			return new AxieDawnTail(path, 3U);
		}

		// Token: 0x14000295 RID: 661
		// (add) Token: 0x06004658 RID: 18008 RVA: 0x00076520 File Offset: 0x00074720
		// (remove) Token: 0x06004659 RID: 18009 RVA: 0x00076554 File Offset: 0x00074754
		public static event EventHandler<VariantUpdateEventArgs<AxieDawnTail>> OnUpdate;

		// Token: 0x0600465A RID: 18010 RVA: 0x00076587 File Offset: 0x00074787
		public static void ClearUpdateHandlers()
		{
			AxieDawnTail.OnUpdate = null;
		}

		// Token: 0x0600465B RID: 18011 RVA: 0x0007658F File Offset: 0x0007478F
		public static AxieDawnTail Deserialize(IReader reader, Path path = null)
		{
			AxieDawnTail axieDawnTail = new AxieDawnTail(path);
			axieDawnTail.Replace(reader, false);
			return axieDawnTail;
		}

		// Token: 0x0600465C RID: 18012 RVA: 0x000765A0 File Offset: 0x000747A0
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

		// Token: 0x0600465D RID: 18013 RVA: 0x000765E3 File Offset: 0x000747E3
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600465E RID: 18014 RVA: 0x000765F8 File Offset: 0x000747F8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieDawnTail.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieDawnTail.DawnNewTail1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieDawnTail.AegisTalisman.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004661 RID: 18017 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004662 RID: 18018 RVA: 0x00076678 File Offset: 0x00074878
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDawnTail> e = new VariantUpdateEventArgs<AxieDawnTail>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDawnTail>> onUpdate = AxieDawnTail.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004663 RID: 18019 RVA: 0x00074785 File Offset: 0x00072985
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDawn(null);
		}

		// Token: 0x06004664 RID: 18020 RVA: 0x00066D89 File Offset: 0x00064F89
		public AxiePartType PartType()
		{
			return AxiePartType.NewTail(null);
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x000766BD File Offset: 0x000748BD
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040014AB RID: 5291
		public const uint UnknownTag = 0U;

		// Token: 0x040014AC RID: 5292
		public const uint DawnNewTail1Tag = 1U;

		// Token: 0x040014AD RID: 5293
		public const uint AegisTalismanTag = 3U;

		// Token: 0x02000576 RID: 1398
		public sealed class Unknown : IState
		{
			// Token: 0x17000DDA RID: 3546
			// (get) Token: 0x06004666 RID: 18022 RVA: 0x000766C5 File Offset: 0x000748C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004667 RID: 18023 RVA: 0x000766CD File Offset: 0x000748CD
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004668 RID: 18024 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004669 RID: 18025 RVA: 0x000766E5 File Offset: 0x000748E5
			internal static AxieDawnTail.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDawnTail.Unknown unknown = new AxieDawnTail.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x0600466A RID: 18026 RVA: 0x000766F8 File Offset: 0x000748F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600466B RID: 18027 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600466C RID: 18028 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600466D RID: 18029 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600466E RID: 18030 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600466F RID: 18031 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004670 RID: 18032 RVA: 0x00076710 File Offset: 0x00074910
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnTail.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnTail.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDawnTail.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000577 RID: 1399
		public sealed class DawnNewTail1 : IState
		{
			// Token: 0x17000DDB RID: 3547
			// (get) Token: 0x06004671 RID: 18033 RVA: 0x00076739 File Offset: 0x00074939
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004672 RID: 18034 RVA: 0x00076741 File Offset: 0x00074941
			internal DawnNewTail1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004673 RID: 18035 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004674 RID: 18036 RVA: 0x00076759 File Offset: 0x00074959
			internal static AxieDawnTail.DawnNewTail1 Deserialize(IReader reader, Path path = null)
			{
				AxieDawnTail.DawnNewTail1 dawnNewTail = new AxieDawnTail.DawnNewTail1(path);
				dawnNewTail.Replace(reader, false);
				return dawnNewTail;
			}

			// Token: 0x06004675 RID: 18037 RVA: 0x0007676C File Offset: 0x0007496C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004676 RID: 18038 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004677 RID: 18039 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004678 RID: 18040 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004679 RID: 18041 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600467A RID: 18042 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600467B RID: 18043 RVA: 0x00076784 File Offset: 0x00074984
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnTail.DawnNewTail1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnTail.DawnNewTail1> e = new FieldUpdateEventArgs<TValue, AxieDawnTail.DawnNewTail1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000578 RID: 1400
		public sealed class AegisTalisman : IState
		{
			// Token: 0x17000DDC RID: 3548
			// (get) Token: 0x0600467C RID: 18044 RVA: 0x000767AD File Offset: 0x000749AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600467D RID: 18045 RVA: 0x000767B5 File Offset: 0x000749B5
			internal AegisTalisman(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600467E RID: 18046 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600467F RID: 18047 RVA: 0x000767CD File Offset: 0x000749CD
			internal static AxieDawnTail.AegisTalisman Deserialize(IReader reader, Path path = null)
			{
				AxieDawnTail.AegisTalisman aegisTalisman = new AxieDawnTail.AegisTalisman(path);
				aegisTalisman.Replace(reader, false);
				return aegisTalisman;
			}

			// Token: 0x06004680 RID: 18048 RVA: 0x000767E0 File Offset: 0x000749E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004681 RID: 18049 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004682 RID: 18050 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004683 RID: 18051 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004684 RID: 18052 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004685 RID: 18053 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004686 RID: 18054 RVA: 0x000767F8 File Offset: 0x000749F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnTail.AegisTalisman>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnTail.AegisTalisman> e = new FieldUpdateEventArgs<TValue, AxieDawnTail.AegisTalisman>(tag, newValue, oldValue, this);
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
