using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005F1 RID: 1521
	public sealed class AxiePlantMouth : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06004DBD RID: 19901 RVA: 0x0007F7A9 File Offset: 0x0007D9A9
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06004DBE RID: 19902 RVA: 0x0007F7B1 File Offset: 0x0007D9B1
		// (set) Token: 0x06004DBF RID: 19903 RVA: 0x0007F7B9 File Offset: 0x0007D9B9
		public uint Tag { get; set; }

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06004DC0 RID: 19904 RVA: 0x0007F7C2 File Offset: 0x0007D9C2
		// (set) Token: 0x06004DC1 RID: 19905 RVA: 0x0007F7CA File Offset: 0x0007D9CA
		public IState Variant { get; set; }

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06004DC2 RID: 19906 RVA: 0x0007F7D3 File Offset: 0x0007D9D3
		[JsonIgnore]
		public AxiePlantMouth.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxiePlantMouth.Unknown;
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06004DC3 RID: 19907 RVA: 0x0007F7E0 File Offset: 0x0007D9E0
		[JsonIgnore]
		public AxiePlantMouth.Serious SeriousVariant
		{
			get
			{
				return this.Variant as AxiePlantMouth.Serious;
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06004DC4 RID: 19908 RVA: 0x0007F7ED File Offset: 0x0007D9ED
		[JsonIgnore]
		public AxiePlantMouth.Zigzag ZigzagVariant
		{
			get
			{
				return this.Variant as AxiePlantMouth.Zigzag;
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06004DC5 RID: 19909 RVA: 0x0007F7FA File Offset: 0x0007D9FA
		[JsonIgnore]
		public AxiePlantMouth.Herbivore HerbivoreVariant
		{
			get
			{
				return this.Variant as AxiePlantMouth.Herbivore;
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06004DC6 RID: 19910 RVA: 0x0007F807 File Offset: 0x0007DA07
		[JsonIgnore]
		public AxiePlantMouth.SilenceWhisper SilenceWhisperVariant
		{
			get
			{
				return this.Variant as AxiePlantMouth.SilenceWhisper;
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06004DC7 RID: 19911 RVA: 0x0007F814 File Offset: 0x0007DA14
		[JsonIgnore]
		public AxiePlantMouth.Beetroot BeetrootVariant
		{
			get
			{
				return this.Variant as AxiePlantMouth.Beetroot;
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06004DC8 RID: 19912 RVA: 0x0007F821 File Offset: 0x0007DA21
		[JsonIgnore]
		public AxiePlantMouth.Hazelnut HazelnutVariant
		{
			get
			{
				return this.Variant as AxiePlantMouth.Hazelnut;
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06004DC9 RID: 19913 RVA: 0x0007F82E File Offset: 0x0007DA2E
		[JsonIgnore]
		public AxiePlantMouth.KidneyBean KidneyBeanVariant
		{
			get
			{
				return this.Variant as AxiePlantMouth.KidneyBean;
			}
		}

		// Token: 0x06004DCA RID: 19914 RVA: 0x0007F83B File Offset: 0x0007DA3B
		public AxiePlantMouth(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004DCB RID: 19915 RVA: 0x0007F848 File Offset: 0x0007DA48
		public AxiePlantMouth(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxiePlantMouth.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxiePlantMouth.Beetroot(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxiePlantMouth.Serious(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxiePlantMouth.Hazelnut(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxiePlantMouth.Zigzag(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxiePlantMouth.KidneyBean(this.Path.GetNested(5U));
				return;
			case 8U:
				this.Variant = new AxiePlantMouth.Herbivore(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxiePlantMouth.SilenceWhisper(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxiePlantMouth.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004DCC RID: 19916 RVA: 0x0007F981 File Offset: 0x0007DB81
		public static AxiePlantMouth NewUnknown(Path path = null)
		{
			return new AxiePlantMouth(path, 0U);
		}

		// Token: 0x06004DCD RID: 19917 RVA: 0x0007F98A File Offset: 0x0007DB8A
		public static AxiePlantMouth NewSerious(Path path = null)
		{
			return new AxiePlantMouth(path, 2U);
		}

		// Token: 0x06004DCE RID: 19918 RVA: 0x0007F993 File Offset: 0x0007DB93
		public static AxiePlantMouth NewZigzag(Path path = null)
		{
			return new AxiePlantMouth(path, 4U);
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x0007F99C File Offset: 0x0007DB9C
		public static AxiePlantMouth NewHerbivore(Path path = null)
		{
			return new AxiePlantMouth(path, 8U);
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x0007F9A5 File Offset: 0x0007DBA5
		public static AxiePlantMouth NewSilenceWhisper(Path path = null)
		{
			return new AxiePlantMouth(path, 10U);
		}

		// Token: 0x06004DD1 RID: 19921 RVA: 0x0007F9AF File Offset: 0x0007DBAF
		public static AxiePlantMouth NewBeetroot(Path path = null)
		{
			return new AxiePlantMouth(path, 1U);
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x0007F9B8 File Offset: 0x0007DBB8
		public static AxiePlantMouth NewHazelnut(Path path = null)
		{
			return new AxiePlantMouth(path, 3U);
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x0007F9C1 File Offset: 0x0007DBC1
		public static AxiePlantMouth NewKidneyBean(Path path = null)
		{
			return new AxiePlantMouth(path, 5U);
		}

		// Token: 0x140002C4 RID: 708
		// (add) Token: 0x06004DD4 RID: 19924 RVA: 0x0007F9CC File Offset: 0x0007DBCC
		// (remove) Token: 0x06004DD5 RID: 19925 RVA: 0x0007FA00 File Offset: 0x0007DC00
		public static event EventHandler<VariantUpdateEventArgs<AxiePlantMouth>> OnUpdate;

		// Token: 0x06004DD6 RID: 19926 RVA: 0x0007FA33 File Offset: 0x0007DC33
		public static void ClearUpdateHandlers()
		{
			AxiePlantMouth.OnUpdate = null;
		}

		// Token: 0x06004DD7 RID: 19927 RVA: 0x0007FA3B File Offset: 0x0007DC3B
		public static AxiePlantMouth Deserialize(IReader reader, Path path = null)
		{
			AxiePlantMouth axiePlantMouth = new AxiePlantMouth(path);
			axiePlantMouth.Replace(reader, false);
			return axiePlantMouth;
		}

		// Token: 0x06004DD8 RID: 19928 RVA: 0x0007FA4C File Offset: 0x0007DC4C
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
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004DD9 RID: 19929 RVA: 0x0007FACE File Offset: 0x0007DCCE
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004DDA RID: 19930 RVA: 0x0007FAE4 File Offset: 0x0007DCE4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxiePlantMouth.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxiePlantMouth.Beetroot.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxiePlantMouth.Serious.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxiePlantMouth.Hazelnut.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxiePlantMouth.Zigzag.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxiePlantMouth.KidneyBean.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxiePlantMouth.Herbivore.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxiePlantMouth.SilenceWhisper.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004DDB RID: 19931 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004DDC RID: 19932 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004DDD RID: 19933 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004DDE RID: 19934 RVA: 0x0007FC10 File Offset: 0x0007DE10
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxiePlantMouth> e = new VariantUpdateEventArgs<AxiePlantMouth>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxiePlantMouth>> onUpdate = AxiePlantMouth.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004DDF RID: 19935 RVA: 0x0007D6A9 File Offset: 0x0007B8A9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewPlant(null);
		}

		// Token: 0x06004DE0 RID: 19936 RVA: 0x0006578D File Offset: 0x0006398D
		public AxiePartType PartType()
		{
			return AxiePartType.NewMouth(null);
		}

		// Token: 0x06004DE1 RID: 19937 RVA: 0x0007FC55 File Offset: 0x0007DE55
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040015FF RID: 5631
		public const uint UnknownTag = 0U;

		// Token: 0x04001600 RID: 5632
		public const uint SeriousTag = 2U;

		// Token: 0x04001601 RID: 5633
		public const uint ZigzagTag = 4U;

		// Token: 0x04001602 RID: 5634
		public const uint HerbivoreTag = 8U;

		// Token: 0x04001603 RID: 5635
		public const uint SilenceWhisperTag = 10U;

		// Token: 0x04001604 RID: 5636
		public const uint BeetrootTag = 1U;

		// Token: 0x04001605 RID: 5637
		public const uint HazelnutTag = 3U;

		// Token: 0x04001606 RID: 5638
		public const uint KidneyBeanTag = 5U;

		// Token: 0x020005F2 RID: 1522
		public sealed class Unknown : IState
		{
			// Token: 0x17000F05 RID: 3845
			// (get) Token: 0x06004DE2 RID: 19938 RVA: 0x0007FC5D File Offset: 0x0007DE5D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004DE3 RID: 19939 RVA: 0x0007FC65 File Offset: 0x0007DE65
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004DE4 RID: 19940 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004DE5 RID: 19941 RVA: 0x0007FC7D File Offset: 0x0007DE7D
			internal static AxiePlantMouth.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxiePlantMouth.Unknown unknown = new AxiePlantMouth.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004DE6 RID: 19942 RVA: 0x0007FC90 File Offset: 0x0007DE90
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004DE7 RID: 19943 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004DE8 RID: 19944 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004DE9 RID: 19945 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DEA RID: 19946 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DEB RID: 19947 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DEC RID: 19948 RVA: 0x0007FCA8 File Offset: 0x0007DEA8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantMouth.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantMouth.Unknown> e = new FieldUpdateEventArgs<TValue, AxiePlantMouth.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005F3 RID: 1523
		public sealed class Serious : IState
		{
			// Token: 0x17000F06 RID: 3846
			// (get) Token: 0x06004DED RID: 19949 RVA: 0x0007FCD1 File Offset: 0x0007DED1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004DEE RID: 19950 RVA: 0x0007FCD9 File Offset: 0x0007DED9
			internal Serious(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004DEF RID: 19951 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004DF0 RID: 19952 RVA: 0x0007FCF1 File Offset: 0x0007DEF1
			internal static AxiePlantMouth.Serious Deserialize(IReader reader, Path path = null)
			{
				AxiePlantMouth.Serious serious = new AxiePlantMouth.Serious(path);
				serious.Replace(reader, false);
				return serious;
			}

			// Token: 0x06004DF1 RID: 19953 RVA: 0x0007FD04 File Offset: 0x0007DF04
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004DF2 RID: 19954 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004DF3 RID: 19955 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004DF4 RID: 19956 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DF5 RID: 19957 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DF6 RID: 19958 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DF7 RID: 19959 RVA: 0x0007FD1C File Offset: 0x0007DF1C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantMouth.Serious>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantMouth.Serious> e = new FieldUpdateEventArgs<TValue, AxiePlantMouth.Serious>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005F4 RID: 1524
		public sealed class Zigzag : IState
		{
			// Token: 0x17000F07 RID: 3847
			// (get) Token: 0x06004DF8 RID: 19960 RVA: 0x0007FD45 File Offset: 0x0007DF45
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004DF9 RID: 19961 RVA: 0x0007FD4D File Offset: 0x0007DF4D
			internal Zigzag(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004DFA RID: 19962 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004DFB RID: 19963 RVA: 0x0007FD65 File Offset: 0x0007DF65
			internal static AxiePlantMouth.Zigzag Deserialize(IReader reader, Path path = null)
			{
				AxiePlantMouth.Zigzag zigzag = new AxiePlantMouth.Zigzag(path);
				zigzag.Replace(reader, false);
				return zigzag;
			}

			// Token: 0x06004DFC RID: 19964 RVA: 0x0007FD78 File Offset: 0x0007DF78
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004DFD RID: 19965 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004DFE RID: 19966 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004DFF RID: 19967 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E00 RID: 19968 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E01 RID: 19969 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E02 RID: 19970 RVA: 0x0007FD90 File Offset: 0x0007DF90
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantMouth.Zigzag>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantMouth.Zigzag> e = new FieldUpdateEventArgs<TValue, AxiePlantMouth.Zigzag>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005F5 RID: 1525
		public sealed class Herbivore : IState
		{
			// Token: 0x17000F08 RID: 3848
			// (get) Token: 0x06004E03 RID: 19971 RVA: 0x0007FDB9 File Offset: 0x0007DFB9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004E04 RID: 19972 RVA: 0x0007FDC1 File Offset: 0x0007DFC1
			internal Herbivore(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004E05 RID: 19973 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004E06 RID: 19974 RVA: 0x0007FDD9 File Offset: 0x0007DFD9
			internal static AxiePlantMouth.Herbivore Deserialize(IReader reader, Path path = null)
			{
				AxiePlantMouth.Herbivore herbivore = new AxiePlantMouth.Herbivore(path);
				herbivore.Replace(reader, false);
				return herbivore;
			}

			// Token: 0x06004E07 RID: 19975 RVA: 0x0007FDEC File Offset: 0x0007DFEC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004E08 RID: 19976 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004E09 RID: 19977 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004E0A RID: 19978 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E0B RID: 19979 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E0C RID: 19980 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E0D RID: 19981 RVA: 0x0007FE04 File Offset: 0x0007E004
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantMouth.Herbivore>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantMouth.Herbivore> e = new FieldUpdateEventArgs<TValue, AxiePlantMouth.Herbivore>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005F6 RID: 1526
		public sealed class SilenceWhisper : IState
		{
			// Token: 0x17000F09 RID: 3849
			// (get) Token: 0x06004E0E RID: 19982 RVA: 0x0007FE2D File Offset: 0x0007E02D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004E0F RID: 19983 RVA: 0x0007FE35 File Offset: 0x0007E035
			internal SilenceWhisper(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004E10 RID: 19984 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004E11 RID: 19985 RVA: 0x0007FE4D File Offset: 0x0007E04D
			internal static AxiePlantMouth.SilenceWhisper Deserialize(IReader reader, Path path = null)
			{
				AxiePlantMouth.SilenceWhisper silenceWhisper = new AxiePlantMouth.SilenceWhisper(path);
				silenceWhisper.Replace(reader, false);
				return silenceWhisper;
			}

			// Token: 0x06004E12 RID: 19986 RVA: 0x0007FE60 File Offset: 0x0007E060
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004E13 RID: 19987 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004E14 RID: 19988 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004E15 RID: 19989 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E16 RID: 19990 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E17 RID: 19991 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E18 RID: 19992 RVA: 0x0007FE78 File Offset: 0x0007E078
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantMouth.SilenceWhisper>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantMouth.SilenceWhisper> e = new FieldUpdateEventArgs<TValue, AxiePlantMouth.SilenceWhisper>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005F7 RID: 1527
		public sealed class Beetroot : IState
		{
			// Token: 0x17000F0A RID: 3850
			// (get) Token: 0x06004E19 RID: 19993 RVA: 0x0007FEA1 File Offset: 0x0007E0A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004E1A RID: 19994 RVA: 0x0007FEA9 File Offset: 0x0007E0A9
			internal Beetroot(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004E1B RID: 19995 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004E1C RID: 19996 RVA: 0x0007FEC1 File Offset: 0x0007E0C1
			internal static AxiePlantMouth.Beetroot Deserialize(IReader reader, Path path = null)
			{
				AxiePlantMouth.Beetroot beetroot = new AxiePlantMouth.Beetroot(path);
				beetroot.Replace(reader, false);
				return beetroot;
			}

			// Token: 0x06004E1D RID: 19997 RVA: 0x0007FED4 File Offset: 0x0007E0D4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004E1E RID: 19998 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004E1F RID: 19999 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004E20 RID: 20000 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E21 RID: 20001 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E22 RID: 20002 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E23 RID: 20003 RVA: 0x0007FEEC File Offset: 0x0007E0EC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantMouth.Beetroot>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantMouth.Beetroot> e = new FieldUpdateEventArgs<TValue, AxiePlantMouth.Beetroot>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005F8 RID: 1528
		public sealed class Hazelnut : IState
		{
			// Token: 0x17000F0B RID: 3851
			// (get) Token: 0x06004E24 RID: 20004 RVA: 0x0007FF15 File Offset: 0x0007E115
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004E25 RID: 20005 RVA: 0x0007FF1D File Offset: 0x0007E11D
			internal Hazelnut(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004E26 RID: 20006 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004E27 RID: 20007 RVA: 0x0007FF35 File Offset: 0x0007E135
			internal static AxiePlantMouth.Hazelnut Deserialize(IReader reader, Path path = null)
			{
				AxiePlantMouth.Hazelnut hazelnut = new AxiePlantMouth.Hazelnut(path);
				hazelnut.Replace(reader, false);
				return hazelnut;
			}

			// Token: 0x06004E28 RID: 20008 RVA: 0x0007FF48 File Offset: 0x0007E148
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004E29 RID: 20009 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004E2A RID: 20010 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004E2B RID: 20011 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E2C RID: 20012 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E2D RID: 20013 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E2E RID: 20014 RVA: 0x0007FF60 File Offset: 0x0007E160
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantMouth.Hazelnut>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantMouth.Hazelnut> e = new FieldUpdateEventArgs<TValue, AxiePlantMouth.Hazelnut>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005F9 RID: 1529
		public sealed class KidneyBean : IState
		{
			// Token: 0x17000F0C RID: 3852
			// (get) Token: 0x06004E2F RID: 20015 RVA: 0x0007FF89 File Offset: 0x0007E189
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004E30 RID: 20016 RVA: 0x0007FF91 File Offset: 0x0007E191
			internal KidneyBean(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004E31 RID: 20017 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004E32 RID: 20018 RVA: 0x0007FFA9 File Offset: 0x0007E1A9
			internal static AxiePlantMouth.KidneyBean Deserialize(IReader reader, Path path = null)
			{
				AxiePlantMouth.KidneyBean kidneyBean = new AxiePlantMouth.KidneyBean(path);
				kidneyBean.Replace(reader, false);
				return kidneyBean;
			}

			// Token: 0x06004E33 RID: 20019 RVA: 0x0007FFBC File Offset: 0x0007E1BC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004E34 RID: 20020 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004E35 RID: 20021 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004E36 RID: 20022 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E37 RID: 20023 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E38 RID: 20024 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E39 RID: 20025 RVA: 0x0007FFD4 File Offset: 0x0007E1D4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantMouth.KidneyBean>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantMouth.KidneyBean> e = new FieldUpdateEventArgs<TValue, AxiePlantMouth.KidneyBean>(tag, newValue, oldValue, this);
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
