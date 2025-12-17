using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020004FD RID: 1277
	public sealed class AxieBirdHorn : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06003F3C RID: 16188 RVA: 0x0006D72D File Offset: 0x0006B92D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06003F3D RID: 16189 RVA: 0x0006D735 File Offset: 0x0006B935
		// (set) Token: 0x06003F3E RID: 16190 RVA: 0x0006D73D File Offset: 0x0006B93D
		public uint Tag { get; set; }

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06003F3F RID: 16191 RVA: 0x0006D746 File Offset: 0x0006B946
		// (set) Token: 0x06003F40 RID: 16192 RVA: 0x0006D74E File Offset: 0x0006B94E
		public IState Variant { get; set; }

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06003F41 RID: 16193 RVA: 0x0006D757 File Offset: 0x0006B957
		[JsonIgnore]
		public AxieBirdHorn.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBirdHorn.Unknown;
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06003F42 RID: 16194 RVA: 0x0006D764 File Offset: 0x0006B964
		[JsonIgnore]
		public AxieBirdHorn.Eggshell EggshellVariant
		{
			get
			{
				return this.Variant as AxieBirdHorn.Eggshell;
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06003F43 RID: 16195 RVA: 0x0006D771 File Offset: 0x0006B971
		[JsonIgnore]
		public AxieBirdHorn.Cuckoo CuckooVariant
		{
			get
			{
				return this.Variant as AxieBirdHorn.Cuckoo;
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06003F44 RID: 16196 RVA: 0x0006D77E File Offset: 0x0006B97E
		[JsonIgnore]
		public AxieBirdHorn.Trump TrumpVariant
		{
			get
			{
				return this.Variant as AxieBirdHorn.Trump;
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06003F45 RID: 16197 RVA: 0x0006D78B File Offset: 0x0006B98B
		[JsonIgnore]
		public AxieBirdHorn.Kestrel KestrelVariant
		{
			get
			{
				return this.Variant as AxieBirdHorn.Kestrel;
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06003F46 RID: 16198 RVA: 0x0006D798 File Offset: 0x0006B998
		[JsonIgnore]
		public AxieBirdHorn.WingHorn WingHornVariant
		{
			get
			{
				return this.Variant as AxieBirdHorn.WingHorn;
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06003F47 RID: 16199 RVA: 0x0006D7A5 File Offset: 0x0006B9A5
		[JsonIgnore]
		public AxieBirdHorn.FeatherSpear FeatherSpearVariant
		{
			get
			{
				return this.Variant as AxieBirdHorn.FeatherSpear;
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06003F48 RID: 16200 RVA: 0x0006D7B2 File Offset: 0x0006B9B2
		[JsonIgnore]
		public AxieBirdHorn.BigSister BigSisterVariant
		{
			get
			{
				return this.Variant as AxieBirdHorn.BigSister;
			}
		}

		// Token: 0x06003F49 RID: 16201 RVA: 0x0006D7BF File Offset: 0x0006B9BF
		public AxieBirdHorn(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003F4A RID: 16202 RVA: 0x0006D7CC File Offset: 0x0006B9CC
		public AxieBirdHorn(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBirdHorn.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBirdHorn.BigSister(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBirdHorn.Eggshell(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieBirdHorn.Cuckoo(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieBirdHorn.Trump(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieBirdHorn.Kestrel(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBirdHorn.WingHorn(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBirdHorn.FeatherSpear(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBirdHorn.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003F4B RID: 16203 RVA: 0x0006D90E File Offset: 0x0006BB0E
		public static AxieBirdHorn NewUnknown(Path path = null)
		{
			return new AxieBirdHorn(path, 0U);
		}

		// Token: 0x06003F4C RID: 16204 RVA: 0x0006D917 File Offset: 0x0006BB17
		public static AxieBirdHorn NewEggshell(Path path = null)
		{
			return new AxieBirdHorn(path, 2U);
		}

		// Token: 0x06003F4D RID: 16205 RVA: 0x0006D920 File Offset: 0x0006BB20
		public static AxieBirdHorn NewCuckoo(Path path = null)
		{
			return new AxieBirdHorn(path, 4U);
		}

		// Token: 0x06003F4E RID: 16206 RVA: 0x0006D929 File Offset: 0x0006BB29
		public static AxieBirdHorn NewTrump(Path path = null)
		{
			return new AxieBirdHorn(path, 6U);
		}

		// Token: 0x06003F4F RID: 16207 RVA: 0x0006D932 File Offset: 0x0006BB32
		public static AxieBirdHorn NewKestrel(Path path = null)
		{
			return new AxieBirdHorn(path, 8U);
		}

		// Token: 0x06003F50 RID: 16208 RVA: 0x0006D93B File Offset: 0x0006BB3B
		public static AxieBirdHorn NewWingHorn(Path path = null)
		{
			return new AxieBirdHorn(path, 10U);
		}

		// Token: 0x06003F51 RID: 16209 RVA: 0x0006D945 File Offset: 0x0006BB45
		public static AxieBirdHorn NewFeatherSpear(Path path = null)
		{
			return new AxieBirdHorn(path, 12U);
		}

		// Token: 0x06003F52 RID: 16210 RVA: 0x0006D94F File Offset: 0x0006BB4F
		public static AxieBirdHorn NewBigSister(Path path = null)
		{
			return new AxieBirdHorn(path, 1U);
		}

		// Token: 0x1400026C RID: 620
		// (add) Token: 0x06003F53 RID: 16211 RVA: 0x0006D958 File Offset: 0x0006BB58
		// (remove) Token: 0x06003F54 RID: 16212 RVA: 0x0006D98C File Offset: 0x0006BB8C
		public static event EventHandler<VariantUpdateEventArgs<AxieBirdHorn>> OnUpdate;

		// Token: 0x06003F55 RID: 16213 RVA: 0x0006D9BF File Offset: 0x0006BBBF
		public static void ClearUpdateHandlers()
		{
			AxieBirdHorn.OnUpdate = null;
		}

		// Token: 0x06003F56 RID: 16214 RVA: 0x0006D9C7 File Offset: 0x0006BBC7
		public static AxieBirdHorn Deserialize(IReader reader, Path path = null)
		{
			AxieBirdHorn axieBirdHorn = new AxieBirdHorn(path);
			axieBirdHorn.Replace(reader, false);
			return axieBirdHorn;
		}

		// Token: 0x06003F57 RID: 16215 RVA: 0x0006D9D8 File Offset: 0x0006BBD8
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

		// Token: 0x06003F58 RID: 16216 RVA: 0x0006DA62 File Offset: 0x0006BC62
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003F59 RID: 16217 RVA: 0x0006DA78 File Offset: 0x0006BC78
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBirdHorn.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBirdHorn.BigSister.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBirdHorn.Eggshell.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBirdHorn.Cuckoo.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBirdHorn.Trump.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBirdHorn.Kestrel.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBirdHorn.WingHorn.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBirdHorn.FeatherSpear.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003F5A RID: 16218 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003F5B RID: 16219 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003F5C RID: 16220 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003F5D RID: 16221 RVA: 0x0006DBB0 File Offset: 0x0006BDB0
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBirdHorn> e = new VariantUpdateEventArgs<AxieBirdHorn>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBirdHorn>> onUpdate = AxieBirdHorn.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003F5E RID: 16222 RVA: 0x0006C2ED File Offset: 0x0006A4ED
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBird(null);
		}

		// Token: 0x06003F5F RID: 16223 RVA: 0x00064F65 File Offset: 0x00063165
		public AxiePartType PartType()
		{
			return AxiePartType.NewHorn(null);
		}

		// Token: 0x06003F60 RID: 16224 RVA: 0x0006DBF5 File Offset: 0x0006BDF5
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400136A RID: 4970
		public const uint UnknownTag = 0U;

		// Token: 0x0400136B RID: 4971
		public const uint EggshellTag = 2U;

		// Token: 0x0400136C RID: 4972
		public const uint CuckooTag = 4U;

		// Token: 0x0400136D RID: 4973
		public const uint TrumpTag = 6U;

		// Token: 0x0400136E RID: 4974
		public const uint KestrelTag = 8U;

		// Token: 0x0400136F RID: 4975
		public const uint WingHornTag = 10U;

		// Token: 0x04001370 RID: 4976
		public const uint FeatherSpearTag = 12U;

		// Token: 0x04001371 RID: 4977
		public const uint BigSisterTag = 1U;

		// Token: 0x020004FE RID: 1278
		public sealed class Unknown : IState
		{
			// Token: 0x17000CC9 RID: 3273
			// (get) Token: 0x06003F61 RID: 16225 RVA: 0x0006DBFD File Offset: 0x0006BDFD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F62 RID: 16226 RVA: 0x0006DC05 File Offset: 0x0006BE05
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F63 RID: 16227 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F64 RID: 16228 RVA: 0x0006DC1D File Offset: 0x0006BE1D
			internal static AxieBirdHorn.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBirdHorn.Unknown unknown = new AxieBirdHorn.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003F65 RID: 16229 RVA: 0x0006DC30 File Offset: 0x0006BE30
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F66 RID: 16230 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F67 RID: 16231 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F68 RID: 16232 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F69 RID: 16233 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F6A RID: 16234 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F6B RID: 16235 RVA: 0x0006DC48 File Offset: 0x0006BE48
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdHorn.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdHorn.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBirdHorn.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004FF RID: 1279
		public sealed class Eggshell : IState
		{
			// Token: 0x17000CCA RID: 3274
			// (get) Token: 0x06003F6C RID: 16236 RVA: 0x0006DC71 File Offset: 0x0006BE71
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F6D RID: 16237 RVA: 0x0006DC79 File Offset: 0x0006BE79
			internal Eggshell(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F6E RID: 16238 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F6F RID: 16239 RVA: 0x0006DC91 File Offset: 0x0006BE91
			internal static AxieBirdHorn.Eggshell Deserialize(IReader reader, Path path = null)
			{
				AxieBirdHorn.Eggshell eggshell = new AxieBirdHorn.Eggshell(path);
				eggshell.Replace(reader, false);
				return eggshell;
			}

			// Token: 0x06003F70 RID: 16240 RVA: 0x0006DCA4 File Offset: 0x0006BEA4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F71 RID: 16241 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F72 RID: 16242 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F73 RID: 16243 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F74 RID: 16244 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F75 RID: 16245 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F76 RID: 16246 RVA: 0x0006DCBC File Offset: 0x0006BEBC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdHorn.Eggshell>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdHorn.Eggshell> e = new FieldUpdateEventArgs<TValue, AxieBirdHorn.Eggshell>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000500 RID: 1280
		public sealed class Cuckoo : IState
		{
			// Token: 0x17000CCB RID: 3275
			// (get) Token: 0x06003F77 RID: 16247 RVA: 0x0006DCE5 File Offset: 0x0006BEE5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F78 RID: 16248 RVA: 0x0006DCED File Offset: 0x0006BEED
			internal Cuckoo(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F79 RID: 16249 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F7A RID: 16250 RVA: 0x0006DD05 File Offset: 0x0006BF05
			internal static AxieBirdHorn.Cuckoo Deserialize(IReader reader, Path path = null)
			{
				AxieBirdHorn.Cuckoo cuckoo = new AxieBirdHorn.Cuckoo(path);
				cuckoo.Replace(reader, false);
				return cuckoo;
			}

			// Token: 0x06003F7B RID: 16251 RVA: 0x0006DD18 File Offset: 0x0006BF18
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F7C RID: 16252 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F7D RID: 16253 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F7E RID: 16254 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F7F RID: 16255 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F80 RID: 16256 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F81 RID: 16257 RVA: 0x0006DD30 File Offset: 0x0006BF30
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdHorn.Cuckoo>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdHorn.Cuckoo> e = new FieldUpdateEventArgs<TValue, AxieBirdHorn.Cuckoo>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000501 RID: 1281
		public sealed class Trump : IState
		{
			// Token: 0x17000CCC RID: 3276
			// (get) Token: 0x06003F82 RID: 16258 RVA: 0x0006DD59 File Offset: 0x0006BF59
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F83 RID: 16259 RVA: 0x0006DD61 File Offset: 0x0006BF61
			internal Trump(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F84 RID: 16260 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F85 RID: 16261 RVA: 0x0006DD79 File Offset: 0x0006BF79
			internal static AxieBirdHorn.Trump Deserialize(IReader reader, Path path = null)
			{
				AxieBirdHorn.Trump trump = new AxieBirdHorn.Trump(path);
				trump.Replace(reader, false);
				return trump;
			}

			// Token: 0x06003F86 RID: 16262 RVA: 0x0006DD8C File Offset: 0x0006BF8C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F87 RID: 16263 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F88 RID: 16264 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F89 RID: 16265 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F8A RID: 16266 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F8B RID: 16267 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F8C RID: 16268 RVA: 0x0006DDA4 File Offset: 0x0006BFA4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdHorn.Trump>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdHorn.Trump> e = new FieldUpdateEventArgs<TValue, AxieBirdHorn.Trump>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000502 RID: 1282
		public sealed class Kestrel : IState
		{
			// Token: 0x17000CCD RID: 3277
			// (get) Token: 0x06003F8D RID: 16269 RVA: 0x0006DDCD File Offset: 0x0006BFCD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F8E RID: 16270 RVA: 0x0006DDD5 File Offset: 0x0006BFD5
			internal Kestrel(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F8F RID: 16271 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F90 RID: 16272 RVA: 0x0006DDED File Offset: 0x0006BFED
			internal static AxieBirdHorn.Kestrel Deserialize(IReader reader, Path path = null)
			{
				AxieBirdHorn.Kestrel kestrel = new AxieBirdHorn.Kestrel(path);
				kestrel.Replace(reader, false);
				return kestrel;
			}

			// Token: 0x06003F91 RID: 16273 RVA: 0x0006DE00 File Offset: 0x0006C000
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F92 RID: 16274 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F93 RID: 16275 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F94 RID: 16276 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F95 RID: 16277 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F96 RID: 16278 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F97 RID: 16279 RVA: 0x0006DE18 File Offset: 0x0006C018
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdHorn.Kestrel>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdHorn.Kestrel> e = new FieldUpdateEventArgs<TValue, AxieBirdHorn.Kestrel>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000503 RID: 1283
		public sealed class WingHorn : IState
		{
			// Token: 0x17000CCE RID: 3278
			// (get) Token: 0x06003F98 RID: 16280 RVA: 0x0006DE41 File Offset: 0x0006C041
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F99 RID: 16281 RVA: 0x0006DE49 File Offset: 0x0006C049
			internal WingHorn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F9A RID: 16282 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F9B RID: 16283 RVA: 0x0006DE61 File Offset: 0x0006C061
			internal static AxieBirdHorn.WingHorn Deserialize(IReader reader, Path path = null)
			{
				AxieBirdHorn.WingHorn wingHorn = new AxieBirdHorn.WingHorn(path);
				wingHorn.Replace(reader, false);
				return wingHorn;
			}

			// Token: 0x06003F9C RID: 16284 RVA: 0x0006DE74 File Offset: 0x0006C074
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F9D RID: 16285 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F9E RID: 16286 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F9F RID: 16287 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FA0 RID: 16288 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FA1 RID: 16289 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FA2 RID: 16290 RVA: 0x0006DE8C File Offset: 0x0006C08C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdHorn.WingHorn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdHorn.WingHorn> e = new FieldUpdateEventArgs<TValue, AxieBirdHorn.WingHorn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000504 RID: 1284
		public sealed class FeatherSpear : IState
		{
			// Token: 0x17000CCF RID: 3279
			// (get) Token: 0x06003FA3 RID: 16291 RVA: 0x0006DEB5 File Offset: 0x0006C0B5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003FA4 RID: 16292 RVA: 0x0006DEBD File Offset: 0x0006C0BD
			internal FeatherSpear(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003FA5 RID: 16293 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003FA6 RID: 16294 RVA: 0x0006DED5 File Offset: 0x0006C0D5
			internal static AxieBirdHorn.FeatherSpear Deserialize(IReader reader, Path path = null)
			{
				AxieBirdHorn.FeatherSpear featherSpear = new AxieBirdHorn.FeatherSpear(path);
				featherSpear.Replace(reader, false);
				return featherSpear;
			}

			// Token: 0x06003FA7 RID: 16295 RVA: 0x0006DEE8 File Offset: 0x0006C0E8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003FA8 RID: 16296 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003FA9 RID: 16297 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003FAA RID: 16298 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FAB RID: 16299 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FAC RID: 16300 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FAD RID: 16301 RVA: 0x0006DF00 File Offset: 0x0006C100
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdHorn.FeatherSpear>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdHorn.FeatherSpear> e = new FieldUpdateEventArgs<TValue, AxieBirdHorn.FeatherSpear>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000505 RID: 1285
		public sealed class BigSister : IState
		{
			// Token: 0x17000CD0 RID: 3280
			// (get) Token: 0x06003FAE RID: 16302 RVA: 0x0006DF29 File Offset: 0x0006C129
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003FAF RID: 16303 RVA: 0x0006DF31 File Offset: 0x0006C131
			internal BigSister(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003FB0 RID: 16304 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003FB1 RID: 16305 RVA: 0x0006DF49 File Offset: 0x0006C149
			internal static AxieBirdHorn.BigSister Deserialize(IReader reader, Path path = null)
			{
				AxieBirdHorn.BigSister bigSister = new AxieBirdHorn.BigSister(path);
				bigSister.Replace(reader, false);
				return bigSister;
			}

			// Token: 0x06003FB2 RID: 16306 RVA: 0x0006DF5C File Offset: 0x0006C15C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003FB3 RID: 16307 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003FB4 RID: 16308 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003FB5 RID: 16309 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FB6 RID: 16310 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FB7 RID: 16311 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FB8 RID: 16312 RVA: 0x0006DF74 File Offset: 0x0006C174
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdHorn.BigSister>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdHorn.BigSister> e = new FieldUpdateEventArgs<TValue, AxieBirdHorn.BigSister>(tag, newValue, oldValue, this);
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
