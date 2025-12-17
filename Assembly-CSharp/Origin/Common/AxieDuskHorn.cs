using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000585 RID: 1413
	public sealed class AxieDuskHorn : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x0600473B RID: 18235 RVA: 0x00077449 File Offset: 0x00075649
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x0600473C RID: 18236 RVA: 0x00077451 File Offset: 0x00075651
		// (set) Token: 0x0600473D RID: 18237 RVA: 0x00077459 File Offset: 0x00075659
		public uint Tag { get; set; }

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x0600473E RID: 18238 RVA: 0x00077462 File Offset: 0x00075662
		// (set) Token: 0x0600473F RID: 18239 RVA: 0x0007746A File Offset: 0x0007566A
		public IState Variant { get; set; }

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06004740 RID: 18240 RVA: 0x00077473 File Offset: 0x00075673
		[JsonIgnore]
		public AxieDuskHorn.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDuskHorn.Unknown;
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06004741 RID: 18241 RVA: 0x00077480 File Offset: 0x00075680
		[JsonIgnore]
		public AxieDuskHorn.Sacrifice SacrificeVariant
		{
			get
			{
				return this.Variant as AxieDuskHorn.Sacrifice;
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06004742 RID: 18242 RVA: 0x0007748D File Offset: 0x0007568D
		[JsonIgnore]
		public AxieDuskHorn.DreamEater DreamEaterVariant
		{
			get
			{
				return this.Variant as AxieDuskHorn.DreamEater;
			}
		}

		// Token: 0x06004743 RID: 18243 RVA: 0x0007749A File Offset: 0x0007569A
		public AxieDuskHorn(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004744 RID: 18244 RVA: 0x000774A4 File Offset: 0x000756A4
		public AxieDuskHorn(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieDuskHorn.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieDuskHorn.Sacrifice(this.Path.GetNested(1U));
				return;
			case 3U:
				this.Variant = new AxieDuskHorn.DreamEater(this.Path.GetNested(3U));
				return;
			}
			this.Variant = new AxieDuskHorn.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004745 RID: 18245 RVA: 0x00077545 File Offset: 0x00075745
		public static AxieDuskHorn NewUnknown(Path path = null)
		{
			return new AxieDuskHorn(path, 0U);
		}

		// Token: 0x06004746 RID: 18246 RVA: 0x0007754E File Offset: 0x0007574E
		public static AxieDuskHorn NewSacrifice(Path path = null)
		{
			return new AxieDuskHorn(path, 1U);
		}

		// Token: 0x06004747 RID: 18247 RVA: 0x00077557 File Offset: 0x00075757
		public static AxieDuskHorn NewDreamEater(Path path = null)
		{
			return new AxieDuskHorn(path, 3U);
		}

		// Token: 0x14000299 RID: 665
		// (add) Token: 0x06004748 RID: 18248 RVA: 0x00077560 File Offset: 0x00075760
		// (remove) Token: 0x06004749 RID: 18249 RVA: 0x00077594 File Offset: 0x00075794
		public static event EventHandler<VariantUpdateEventArgs<AxieDuskHorn>> OnUpdate;

		// Token: 0x0600474A RID: 18250 RVA: 0x000775C7 File Offset: 0x000757C7
		public static void ClearUpdateHandlers()
		{
			AxieDuskHorn.OnUpdate = null;
		}

		// Token: 0x0600474B RID: 18251 RVA: 0x000775CF File Offset: 0x000757CF
		public static AxieDuskHorn Deserialize(IReader reader, Path path = null)
		{
			AxieDuskHorn axieDuskHorn = new AxieDuskHorn(path);
			axieDuskHorn.Replace(reader, false);
			return axieDuskHorn;
		}

		// Token: 0x0600474C RID: 18252 RVA: 0x000775E0 File Offset: 0x000757E0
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

		// Token: 0x0600474D RID: 18253 RVA: 0x00077623 File Offset: 0x00075823
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600474E RID: 18254 RVA: 0x00077638 File Offset: 0x00075838
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieDuskHorn.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieDuskHorn.Sacrifice.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieDuskHorn.DreamEater.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600474F RID: 18255 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004750 RID: 18256 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004751 RID: 18257 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004752 RID: 18258 RVA: 0x000776B8 File Offset: 0x000758B8
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDuskHorn> e = new VariantUpdateEventArgs<AxieDuskHorn>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDuskHorn>> onUpdate = AxieDuskHorn.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004753 RID: 18259 RVA: 0x00076A55 File Offset: 0x00074C55
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDusk(null);
		}

		// Token: 0x06004754 RID: 18260 RVA: 0x00064F65 File Offset: 0x00063165
		public AxiePartType PartType()
		{
			return AxiePartType.NewHorn(null);
		}

		// Token: 0x06004755 RID: 18261 RVA: 0x000776FD File Offset: 0x000758FD
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040014D3 RID: 5331
		public const uint UnknownTag = 0U;

		// Token: 0x040014D4 RID: 5332
		public const uint SacrificeTag = 1U;

		// Token: 0x040014D5 RID: 5333
		public const uint DreamEaterTag = 3U;

		// Token: 0x02000586 RID: 1414
		public sealed class Unknown : IState
		{
			// Token: 0x17000DFE RID: 3582
			// (get) Token: 0x06004756 RID: 18262 RVA: 0x00077705 File Offset: 0x00075905
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004757 RID: 18263 RVA: 0x0007770D File Offset: 0x0007590D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004758 RID: 18264 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004759 RID: 18265 RVA: 0x00077725 File Offset: 0x00075925
			internal static AxieDuskHorn.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDuskHorn.Unknown unknown = new AxieDuskHorn.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x0600475A RID: 18266 RVA: 0x00077738 File Offset: 0x00075938
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600475B RID: 18267 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600475C RID: 18268 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600475D RID: 18269 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600475E RID: 18270 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600475F RID: 18271 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004760 RID: 18272 RVA: 0x00077750 File Offset: 0x00075950
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskHorn.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskHorn.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDuskHorn.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000587 RID: 1415
		public sealed class Sacrifice : IState
		{
			// Token: 0x17000DFF RID: 3583
			// (get) Token: 0x06004761 RID: 18273 RVA: 0x00077779 File Offset: 0x00075979
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004762 RID: 18274 RVA: 0x00077781 File Offset: 0x00075981
			internal Sacrifice(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004763 RID: 18275 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004764 RID: 18276 RVA: 0x00077799 File Offset: 0x00075999
			internal static AxieDuskHorn.Sacrifice Deserialize(IReader reader, Path path = null)
			{
				AxieDuskHorn.Sacrifice sacrifice = new AxieDuskHorn.Sacrifice(path);
				sacrifice.Replace(reader, false);
				return sacrifice;
			}

			// Token: 0x06004765 RID: 18277 RVA: 0x000777AC File Offset: 0x000759AC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004766 RID: 18278 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004767 RID: 18279 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004768 RID: 18280 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004769 RID: 18281 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600476A RID: 18282 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600476B RID: 18283 RVA: 0x000777C4 File Offset: 0x000759C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskHorn.Sacrifice>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskHorn.Sacrifice> e = new FieldUpdateEventArgs<TValue, AxieDuskHorn.Sacrifice>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000588 RID: 1416
		public sealed class DreamEater : IState
		{
			// Token: 0x17000E00 RID: 3584
			// (get) Token: 0x0600476C RID: 18284 RVA: 0x000777ED File Offset: 0x000759ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600476D RID: 18285 RVA: 0x000777F5 File Offset: 0x000759F5
			internal DreamEater(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600476E RID: 18286 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600476F RID: 18287 RVA: 0x0007780D File Offset: 0x00075A0D
			internal static AxieDuskHorn.DreamEater Deserialize(IReader reader, Path path = null)
			{
				AxieDuskHorn.DreamEater dreamEater = new AxieDuskHorn.DreamEater(path);
				dreamEater.Replace(reader, false);
				return dreamEater;
			}

			// Token: 0x06004770 RID: 18288 RVA: 0x00077820 File Offset: 0x00075A20
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004771 RID: 18289 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004772 RID: 18290 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004773 RID: 18291 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004774 RID: 18292 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004775 RID: 18293 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004776 RID: 18294 RVA: 0x00077838 File Offset: 0x00075A38
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskHorn.DreamEater>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskHorn.DreamEater> e = new FieldUpdateEventArgs<TValue, AxieDuskHorn.DreamEater>(tag, newValue, oldValue, this);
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
