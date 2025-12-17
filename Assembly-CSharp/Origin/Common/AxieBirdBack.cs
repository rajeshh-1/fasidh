using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020004E1 RID: 1249
	public sealed class AxieBirdBack : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06003DB8 RID: 15800 RVA: 0x0006BD35 File Offset: 0x00069F35
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06003DB9 RID: 15801 RVA: 0x0006BD3D File Offset: 0x00069F3D
		// (set) Token: 0x06003DBA RID: 15802 RVA: 0x0006BD45 File Offset: 0x00069F45
		public uint Tag { get; set; }

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06003DBB RID: 15803 RVA: 0x0006BD4E File Offset: 0x00069F4E
		// (set) Token: 0x06003DBC RID: 15804 RVA: 0x0006BD56 File Offset: 0x00069F56
		public IState Variant { get; set; }

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06003DBD RID: 15805 RVA: 0x0006BD5F File Offset: 0x00069F5F
		[JsonIgnore]
		public AxieBirdBack.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.Unknown;
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06003DBE RID: 15806 RVA: 0x0006BD6C File Offset: 0x00069F6C
		[JsonIgnore]
		public AxieBirdBack.Balloon BalloonVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.Balloon;
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06003DBF RID: 15807 RVA: 0x0006BD79 File Offset: 0x00069F79
		[JsonIgnore]
		public AxieBirdBack.Cupid CupidVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.Cupid;
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06003DC0 RID: 15808 RVA: 0x0006BD86 File Offset: 0x00069F86
		[JsonIgnore]
		public AxieBirdBack.Raven RavenVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.Raven;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06003DC1 RID: 15809 RVA: 0x0006BD93 File Offset: 0x00069F93
		[JsonIgnore]
		public AxieBirdBack.PigeonPost PigeonPostVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.PigeonPost;
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06003DC2 RID: 15810 RVA: 0x0006BDA0 File Offset: 0x00069FA0
		[JsonIgnore]
		public AxieBirdBack.Kingfisher KingfisherVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.Kingfisher;
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06003DC3 RID: 15811 RVA: 0x0006BDAD File Offset: 0x00069FAD
		[JsonIgnore]
		public AxieBirdBack.TriFeather TriFeatherVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.TriFeather;
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06003DC4 RID: 15812 RVA: 0x0006BDBA File Offset: 0x00069FBA
		[JsonIgnore]
		public AxieBirdBack.LilBro LilBroVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.LilBro;
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06003DC5 RID: 15813 RVA: 0x0006BDC7 File Offset: 0x00069FC7
		[JsonIgnore]
		public AxieBirdBack.PaperWing PaperWingVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.PaperWing;
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06003DC6 RID: 15814 RVA: 0x0006BDD4 File Offset: 0x00069FD4
		[JsonIgnore]
		public AxieBirdBack.RubberDuckling RubberDucklingVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.RubberDuckling;
			}
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06003DC7 RID: 15815 RVA: 0x0006BDE1 File Offset: 0x00069FE1
		[JsonIgnore]
		public AxieBirdBack.FeatherMelody FeatherMelodyVariant
		{
			get
			{
				return this.Variant as AxieBirdBack.FeatherMelody;
			}
		}

		// Token: 0x06003DC8 RID: 15816 RVA: 0x0006BDEE File Offset: 0x00069FEE
		public AxieBirdBack(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003DC9 RID: 15817 RVA: 0x0006BDF8 File Offset: 0x00069FF8
		public AxieBirdBack(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBirdBack.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBirdBack.LilBro(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBirdBack.Balloon(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBirdBack.PaperWing(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBirdBack.Cupid(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBirdBack.RubberDuckling(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AxieBirdBack.Raven(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new AxieBirdBack.FeatherMelody(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new AxieBirdBack.PigeonPost(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBirdBack.Kingfisher(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBirdBack.TriFeather(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBirdBack.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003DCA RID: 15818 RVA: 0x0006BF82 File Offset: 0x0006A182
		public static AxieBirdBack NewUnknown(Path path = null)
		{
			return new AxieBirdBack(path, 0U);
		}

		// Token: 0x06003DCB RID: 15819 RVA: 0x0006BF8B File Offset: 0x0006A18B
		public static AxieBirdBack NewBalloon(Path path = null)
		{
			return new AxieBirdBack(path, 2U);
		}

		// Token: 0x06003DCC RID: 15820 RVA: 0x0006BF94 File Offset: 0x0006A194
		public static AxieBirdBack NewCupid(Path path = null)
		{
			return new AxieBirdBack(path, 4U);
		}

		// Token: 0x06003DCD RID: 15821 RVA: 0x0006BF9D File Offset: 0x0006A19D
		public static AxieBirdBack NewRaven(Path path = null)
		{
			return new AxieBirdBack(path, 6U);
		}

		// Token: 0x06003DCE RID: 15822 RVA: 0x0006BFA6 File Offset: 0x0006A1A6
		public static AxieBirdBack NewPigeonPost(Path path = null)
		{
			return new AxieBirdBack(path, 8U);
		}

		// Token: 0x06003DCF RID: 15823 RVA: 0x0006BFAF File Offset: 0x0006A1AF
		public static AxieBirdBack NewKingfisher(Path path = null)
		{
			return new AxieBirdBack(path, 10U);
		}

		// Token: 0x06003DD0 RID: 15824 RVA: 0x0006BFB9 File Offset: 0x0006A1B9
		public static AxieBirdBack NewTriFeather(Path path = null)
		{
			return new AxieBirdBack(path, 12U);
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x0006BFC3 File Offset: 0x0006A1C3
		public static AxieBirdBack NewLilBro(Path path = null)
		{
			return new AxieBirdBack(path, 1U);
		}

		// Token: 0x06003DD2 RID: 15826 RVA: 0x0006BFCC File Offset: 0x0006A1CC
		public static AxieBirdBack NewPaperWing(Path path = null)
		{
			return new AxieBirdBack(path, 3U);
		}

		// Token: 0x06003DD3 RID: 15827 RVA: 0x0006BFD5 File Offset: 0x0006A1D5
		public static AxieBirdBack NewRubberDuckling(Path path = null)
		{
			return new AxieBirdBack(path, 5U);
		}

		// Token: 0x06003DD4 RID: 15828 RVA: 0x0006BFDE File Offset: 0x0006A1DE
		public static AxieBirdBack NewFeatherMelody(Path path = null)
		{
			return new AxieBirdBack(path, 7U);
		}

		// Token: 0x14000269 RID: 617
		// (add) Token: 0x06003DD5 RID: 15829 RVA: 0x0006BFE8 File Offset: 0x0006A1E8
		// (remove) Token: 0x06003DD6 RID: 15830 RVA: 0x0006C01C File Offset: 0x0006A21C
		public static event EventHandler<VariantUpdateEventArgs<AxieBirdBack>> OnUpdate;

		// Token: 0x06003DD7 RID: 15831 RVA: 0x0006C04F File Offset: 0x0006A24F
		public static void ClearUpdateHandlers()
		{
			AxieBirdBack.OnUpdate = null;
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x0006C057 File Offset: 0x0006A257
		public static AxieBirdBack Deserialize(IReader reader, Path path = null)
		{
			AxieBirdBack axieBirdBack = new AxieBirdBack(path);
			axieBirdBack.Replace(reader, false);
			return axieBirdBack;
		}

		// Token: 0x06003DD9 RID: 15833 RVA: 0x0006C068 File Offset: 0x0006A268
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
			case 10U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06003DDA RID: 15834 RVA: 0x0006C107 File Offset: 0x0006A307
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003DDB RID: 15835 RVA: 0x0006C11C File Offset: 0x0006A31C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBirdBack.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBirdBack.LilBro.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBirdBack.Balloon.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBirdBack.PaperWing.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBirdBack.Cupid.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBirdBack.RubberDuckling.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBirdBack.Raven.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AxieBirdBack.FeatherMelody.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBirdBack.PigeonPost.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBirdBack.Kingfisher.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBirdBack.TriFeather.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003DDC RID: 15836 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003DDD RID: 15837 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003DDE RID: 15838 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003DDF RID: 15839 RVA: 0x0006C2A8 File Offset: 0x0006A4A8
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBirdBack> e = new VariantUpdateEventArgs<AxieBirdBack>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBirdBack>> onUpdate = AxieBirdBack.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003DE0 RID: 15840 RVA: 0x0006C2ED File Offset: 0x0006A4ED
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBird(null);
		}

		// Token: 0x06003DE1 RID: 15841 RVA: 0x0006363D File Offset: 0x0006183D
		public AxiePartType PartType()
		{
			return AxiePartType.NewBack(null);
		}

		// Token: 0x06003DE2 RID: 15842 RVA: 0x0006C2F5 File Offset: 0x0006A4F5
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400132C RID: 4908
		public const uint UnknownTag = 0U;

		// Token: 0x0400132D RID: 4909
		public const uint BalloonTag = 2U;

		// Token: 0x0400132E RID: 4910
		public const uint CupidTag = 4U;

		// Token: 0x0400132F RID: 4911
		public const uint RavenTag = 6U;

		// Token: 0x04001330 RID: 4912
		public const uint PigeonPostTag = 8U;

		// Token: 0x04001331 RID: 4913
		public const uint KingfisherTag = 10U;

		// Token: 0x04001332 RID: 4914
		public const uint TriFeatherTag = 12U;

		// Token: 0x04001333 RID: 4915
		public const uint LilBroTag = 1U;

		// Token: 0x04001334 RID: 4916
		public const uint PaperWingTag = 3U;

		// Token: 0x04001335 RID: 4917
		public const uint RubberDucklingTag = 5U;

		// Token: 0x04001336 RID: 4918
		public const uint FeatherMelodyTag = 7U;

		// Token: 0x020004E2 RID: 1250
		public sealed class Unknown : IState
		{
			// Token: 0x17000C91 RID: 3217
			// (get) Token: 0x06003DE3 RID: 15843 RVA: 0x0006C2FD File Offset: 0x0006A4FD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003DE4 RID: 15844 RVA: 0x0006C305 File Offset: 0x0006A505
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003DE5 RID: 15845 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003DE6 RID: 15846 RVA: 0x0006C31D File Offset: 0x0006A51D
			internal static AxieBirdBack.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.Unknown unknown = new AxieBirdBack.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003DE7 RID: 15847 RVA: 0x0006C330 File Offset: 0x0006A530
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003DE8 RID: 15848 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003DE9 RID: 15849 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003DEA RID: 15850 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DEB RID: 15851 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DEC RID: 15852 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DED RID: 15853 RVA: 0x0006C348 File Offset: 0x0006A548
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004E3 RID: 1251
		public sealed class Balloon : IState
		{
			// Token: 0x17000C92 RID: 3218
			// (get) Token: 0x06003DEE RID: 15854 RVA: 0x0006C371 File Offset: 0x0006A571
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003DEF RID: 15855 RVA: 0x0006C379 File Offset: 0x0006A579
			internal Balloon(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003DF0 RID: 15856 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003DF1 RID: 15857 RVA: 0x0006C391 File Offset: 0x0006A591
			internal static AxieBirdBack.Balloon Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.Balloon balloon = new AxieBirdBack.Balloon(path);
				balloon.Replace(reader, false);
				return balloon;
			}

			// Token: 0x06003DF2 RID: 15858 RVA: 0x0006C3A4 File Offset: 0x0006A5A4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003DF3 RID: 15859 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003DF4 RID: 15860 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003DF5 RID: 15861 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DF6 RID: 15862 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DF7 RID: 15863 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DF8 RID: 15864 RVA: 0x0006C3BC File Offset: 0x0006A5BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.Balloon>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.Balloon> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.Balloon>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004E4 RID: 1252
		public sealed class Cupid : IState
		{
			// Token: 0x17000C93 RID: 3219
			// (get) Token: 0x06003DF9 RID: 15865 RVA: 0x0006C3E5 File Offset: 0x0006A5E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003DFA RID: 15866 RVA: 0x0006C3ED File Offset: 0x0006A5ED
			internal Cupid(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003DFB RID: 15867 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003DFC RID: 15868 RVA: 0x0006C405 File Offset: 0x0006A605
			internal static AxieBirdBack.Cupid Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.Cupid cupid = new AxieBirdBack.Cupid(path);
				cupid.Replace(reader, false);
				return cupid;
			}

			// Token: 0x06003DFD RID: 15869 RVA: 0x0006C418 File Offset: 0x0006A618
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003DFE RID: 15870 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003DFF RID: 15871 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E00 RID: 15872 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E01 RID: 15873 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E02 RID: 15874 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E03 RID: 15875 RVA: 0x0006C430 File Offset: 0x0006A630
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.Cupid>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.Cupid> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.Cupid>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004E5 RID: 1253
		public sealed class Raven : IState
		{
			// Token: 0x17000C94 RID: 3220
			// (get) Token: 0x06003E04 RID: 15876 RVA: 0x0006C459 File Offset: 0x0006A659
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E05 RID: 15877 RVA: 0x0006C461 File Offset: 0x0006A661
			internal Raven(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E06 RID: 15878 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E07 RID: 15879 RVA: 0x0006C479 File Offset: 0x0006A679
			internal static AxieBirdBack.Raven Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.Raven raven = new AxieBirdBack.Raven(path);
				raven.Replace(reader, false);
				return raven;
			}

			// Token: 0x06003E08 RID: 15880 RVA: 0x0006C48C File Offset: 0x0006A68C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E09 RID: 15881 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E0A RID: 15882 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E0B RID: 15883 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E0C RID: 15884 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E0D RID: 15885 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E0E RID: 15886 RVA: 0x0006C4A4 File Offset: 0x0006A6A4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.Raven>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.Raven> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.Raven>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004E6 RID: 1254
		public sealed class PigeonPost : IState
		{
			// Token: 0x17000C95 RID: 3221
			// (get) Token: 0x06003E0F RID: 15887 RVA: 0x0006C4CD File Offset: 0x0006A6CD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E10 RID: 15888 RVA: 0x0006C4D5 File Offset: 0x0006A6D5
			internal PigeonPost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E11 RID: 15889 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E12 RID: 15890 RVA: 0x0006C4ED File Offset: 0x0006A6ED
			internal static AxieBirdBack.PigeonPost Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.PigeonPost pigeonPost = new AxieBirdBack.PigeonPost(path);
				pigeonPost.Replace(reader, false);
				return pigeonPost;
			}

			// Token: 0x06003E13 RID: 15891 RVA: 0x0006C500 File Offset: 0x0006A700
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E14 RID: 15892 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E15 RID: 15893 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E16 RID: 15894 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E17 RID: 15895 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E18 RID: 15896 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E19 RID: 15897 RVA: 0x0006C518 File Offset: 0x0006A718
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.PigeonPost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.PigeonPost> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.PigeonPost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004E7 RID: 1255
		public sealed class Kingfisher : IState
		{
			// Token: 0x17000C96 RID: 3222
			// (get) Token: 0x06003E1A RID: 15898 RVA: 0x0006C541 File Offset: 0x0006A741
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E1B RID: 15899 RVA: 0x0006C549 File Offset: 0x0006A749
			internal Kingfisher(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E1C RID: 15900 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E1D RID: 15901 RVA: 0x0006C561 File Offset: 0x0006A761
			internal static AxieBirdBack.Kingfisher Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.Kingfisher kingfisher = new AxieBirdBack.Kingfisher(path);
				kingfisher.Replace(reader, false);
				return kingfisher;
			}

			// Token: 0x06003E1E RID: 15902 RVA: 0x0006C574 File Offset: 0x0006A774
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E1F RID: 15903 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E20 RID: 15904 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E21 RID: 15905 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E22 RID: 15906 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E23 RID: 15907 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E24 RID: 15908 RVA: 0x0006C58C File Offset: 0x0006A78C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.Kingfisher>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.Kingfisher> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.Kingfisher>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004E8 RID: 1256
		public sealed class TriFeather : IState
		{
			// Token: 0x17000C97 RID: 3223
			// (get) Token: 0x06003E25 RID: 15909 RVA: 0x0006C5B5 File Offset: 0x0006A7B5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E26 RID: 15910 RVA: 0x0006C5BD File Offset: 0x0006A7BD
			internal TriFeather(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E27 RID: 15911 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E28 RID: 15912 RVA: 0x0006C5D5 File Offset: 0x0006A7D5
			internal static AxieBirdBack.TriFeather Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.TriFeather triFeather = new AxieBirdBack.TriFeather(path);
				triFeather.Replace(reader, false);
				return triFeather;
			}

			// Token: 0x06003E29 RID: 15913 RVA: 0x0006C5E8 File Offset: 0x0006A7E8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E2A RID: 15914 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E2B RID: 15915 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E2C RID: 15916 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E2D RID: 15917 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E2E RID: 15918 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E2F RID: 15919 RVA: 0x0006C600 File Offset: 0x0006A800
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.TriFeather>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.TriFeather> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.TriFeather>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004E9 RID: 1257
		public sealed class LilBro : IState
		{
			// Token: 0x17000C98 RID: 3224
			// (get) Token: 0x06003E30 RID: 15920 RVA: 0x0006C629 File Offset: 0x0006A829
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E31 RID: 15921 RVA: 0x0006C631 File Offset: 0x0006A831
			internal LilBro(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E32 RID: 15922 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E33 RID: 15923 RVA: 0x0006C649 File Offset: 0x0006A849
			internal static AxieBirdBack.LilBro Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.LilBro lilBro = new AxieBirdBack.LilBro(path);
				lilBro.Replace(reader, false);
				return lilBro;
			}

			// Token: 0x06003E34 RID: 15924 RVA: 0x0006C65C File Offset: 0x0006A85C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E35 RID: 15925 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E36 RID: 15926 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E37 RID: 15927 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E38 RID: 15928 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E39 RID: 15929 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E3A RID: 15930 RVA: 0x0006C674 File Offset: 0x0006A874
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.LilBro>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.LilBro> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.LilBro>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004EA RID: 1258
		public sealed class PaperWing : IState
		{
			// Token: 0x17000C99 RID: 3225
			// (get) Token: 0x06003E3B RID: 15931 RVA: 0x0006C69D File Offset: 0x0006A89D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E3C RID: 15932 RVA: 0x0006C6A5 File Offset: 0x0006A8A5
			internal PaperWing(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E3D RID: 15933 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E3E RID: 15934 RVA: 0x0006C6BD File Offset: 0x0006A8BD
			internal static AxieBirdBack.PaperWing Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.PaperWing paperWing = new AxieBirdBack.PaperWing(path);
				paperWing.Replace(reader, false);
				return paperWing;
			}

			// Token: 0x06003E3F RID: 15935 RVA: 0x0006C6D0 File Offset: 0x0006A8D0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E40 RID: 15936 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E41 RID: 15937 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E42 RID: 15938 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E43 RID: 15939 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E44 RID: 15940 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E45 RID: 15941 RVA: 0x0006C6E8 File Offset: 0x0006A8E8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.PaperWing>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.PaperWing> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.PaperWing>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004EB RID: 1259
		public sealed class RubberDuckling : IState
		{
			// Token: 0x17000C9A RID: 3226
			// (get) Token: 0x06003E46 RID: 15942 RVA: 0x0006C711 File Offset: 0x0006A911
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E47 RID: 15943 RVA: 0x0006C719 File Offset: 0x0006A919
			internal RubberDuckling(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E48 RID: 15944 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E49 RID: 15945 RVA: 0x0006C731 File Offset: 0x0006A931
			internal static AxieBirdBack.RubberDuckling Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.RubberDuckling rubberDuckling = new AxieBirdBack.RubberDuckling(path);
				rubberDuckling.Replace(reader, false);
				return rubberDuckling;
			}

			// Token: 0x06003E4A RID: 15946 RVA: 0x0006C744 File Offset: 0x0006A944
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E4B RID: 15947 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E4C RID: 15948 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E4D RID: 15949 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E4E RID: 15950 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E4F RID: 15951 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E50 RID: 15952 RVA: 0x0006C75C File Offset: 0x0006A95C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.RubberDuckling>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.RubberDuckling> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.RubberDuckling>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004EC RID: 1260
		public sealed class FeatherMelody : IState
		{
			// Token: 0x17000C9B RID: 3227
			// (get) Token: 0x06003E51 RID: 15953 RVA: 0x0006C785 File Offset: 0x0006A985
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E52 RID: 15954 RVA: 0x0006C78D File Offset: 0x0006A98D
			internal FeatherMelody(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E53 RID: 15955 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E54 RID: 15956 RVA: 0x0006C7A5 File Offset: 0x0006A9A5
			internal static AxieBirdBack.FeatherMelody Deserialize(IReader reader, Path path = null)
			{
				AxieBirdBack.FeatherMelody featherMelody = new AxieBirdBack.FeatherMelody(path);
				featherMelody.Replace(reader, false);
				return featherMelody;
			}

			// Token: 0x06003E55 RID: 15957 RVA: 0x0006C7B8 File Offset: 0x0006A9B8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E56 RID: 15958 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E57 RID: 15959 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E58 RID: 15960 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E59 RID: 15961 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E5A RID: 15962 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E5B RID: 15963 RVA: 0x0006C7D0 File Offset: 0x0006A9D0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdBack.FeatherMelody>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdBack.FeatherMelody> e = new FieldUpdateEventArgs<TValue, AxieBirdBack.FeatherMelody>(tag, newValue, oldValue, this);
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
