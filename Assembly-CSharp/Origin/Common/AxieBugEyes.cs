using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000532 RID: 1330
	public sealed class AxieBugEyes : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x0600424F RID: 16975 RVA: 0x00071591 File Offset: 0x0006F791
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06004250 RID: 16976 RVA: 0x00071599 File Offset: 0x0006F799
		// (set) Token: 0x06004251 RID: 16977 RVA: 0x000715A1 File Offset: 0x0006F7A1
		public uint Tag { get; set; }

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06004252 RID: 16978 RVA: 0x000715AA File Offset: 0x0006F7AA
		// (set) Token: 0x06004253 RID: 16979 RVA: 0x000715B2 File Offset: 0x0006F7B2
		public IState Variant { get; set; }

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06004254 RID: 16980 RVA: 0x000715BB File Offset: 0x0006F7BB
		[JsonIgnore]
		public AxieBugEyes.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBugEyes.Unknown;
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06004255 RID: 16981 RVA: 0x000715C8 File Offset: 0x0006F7C8
		[JsonIgnore]
		public AxieBugEyes.Bookworm BookwormVariant
		{
			get
			{
				return this.Variant as AxieBugEyes.Bookworm;
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06004256 RID: 16982 RVA: 0x000715D5 File Offset: 0x0006F7D5
		[JsonIgnore]
		public AxieBugEyes.Neo NeoVariant
		{
			get
			{
				return this.Variant as AxieBugEyes.Neo;
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06004257 RID: 16983 RVA: 0x000715E2 File Offset: 0x0006F7E2
		[JsonIgnore]
		public AxieBugEyes.Nerdy NerdyVariant
		{
			get
			{
				return this.Variant as AxieBugEyes.Nerdy;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06004258 RID: 16984 RVA: 0x000715EF File Offset: 0x0006F7EF
		[JsonIgnore]
		public AxieBugEyes.Kotaro KotaroVariant
		{
			get
			{
				return this.Variant as AxieBugEyes.Kotaro;
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06004259 RID: 16985 RVA: 0x000715FC File Offset: 0x0006F7FC
		[JsonIgnore]
		public AxieBugEyes.LadybugGoggles LadybugGogglesVariant
		{
			get
			{
				return this.Variant as AxieBugEyes.LadybugGoggles;
			}
		}

		// Token: 0x0600425A RID: 16986 RVA: 0x00071609 File Offset: 0x0006F809
		public AxieBugEyes(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600425B RID: 16987 RVA: 0x00071614 File Offset: 0x0006F814
		public AxieBugEyes(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBugEyes.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBugEyes.LadybugGoggles(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBugEyes.Bookworm(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieBugEyes.Neo(this.Path.GetNested(4U));
				return;
			case 8U:
				this.Variant = new AxieBugEyes.Nerdy(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBugEyes.Kotaro(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxieBugEyes.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x0600425C RID: 16988 RVA: 0x0007171D File Offset: 0x0006F91D
		public static AxieBugEyes NewUnknown(Path path = null)
		{
			return new AxieBugEyes(path, 0U);
		}

		// Token: 0x0600425D RID: 16989 RVA: 0x00071726 File Offset: 0x0006F926
		public static AxieBugEyes NewBookworm(Path path = null)
		{
			return new AxieBugEyes(path, 2U);
		}

		// Token: 0x0600425E RID: 16990 RVA: 0x0007172F File Offset: 0x0006F92F
		public static AxieBugEyes NewNeo(Path path = null)
		{
			return new AxieBugEyes(path, 4U);
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x00071738 File Offset: 0x0006F938
		public static AxieBugEyes NewNerdy(Path path = null)
		{
			return new AxieBugEyes(path, 8U);
		}

		// Token: 0x06004260 RID: 16992 RVA: 0x00071741 File Offset: 0x0006F941
		public static AxieBugEyes NewKotaro(Path path = null)
		{
			return new AxieBugEyes(path, 10U);
		}

		// Token: 0x06004261 RID: 16993 RVA: 0x0007174B File Offset: 0x0006F94B
		public static AxieBugEyes NewLadybugGoggles(Path path = null)
		{
			return new AxieBugEyes(path, 1U);
		}

		// Token: 0x1400027E RID: 638
		// (add) Token: 0x06004262 RID: 16994 RVA: 0x00071754 File Offset: 0x0006F954
		// (remove) Token: 0x06004263 RID: 16995 RVA: 0x00071788 File Offset: 0x0006F988
		public static event EventHandler<VariantUpdateEventArgs<AxieBugEyes>> OnUpdate;

		// Token: 0x06004264 RID: 16996 RVA: 0x000717BB File Offset: 0x0006F9BB
		public static void ClearUpdateHandlers()
		{
			AxieBugEyes.OnUpdate = null;
		}

		// Token: 0x06004265 RID: 16997 RVA: 0x000717C3 File Offset: 0x0006F9C3
		public static AxieBugEyes Deserialize(IReader reader, Path path = null)
		{
			AxieBugEyes axieBugEyes = new AxieBugEyes(path);
			axieBugEyes.Replace(reader, false);
			return axieBugEyes;
		}

		// Token: 0x06004266 RID: 16998 RVA: 0x000717D4 File Offset: 0x0006F9D4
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
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004267 RID: 16999 RVA: 0x00071848 File Offset: 0x0006FA48
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004268 RID: 17000 RVA: 0x0007185C File Offset: 0x0006FA5C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBugEyes.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBugEyes.LadybugGoggles.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBugEyes.Bookworm.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBugEyes.Neo.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBugEyes.Nerdy.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBugEyes.Kotaro.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004269 RID: 17001 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600426A RID: 17002 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600426B RID: 17003 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600426C RID: 17004 RVA: 0x00071950 File Offset: 0x0006FB50
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBugEyes> e = new VariantUpdateEventArgs<AxieBugEyes>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBugEyes>> onUpdate = AxieBugEyes.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600426D RID: 17005 RVA: 0x0007085D File Offset: 0x0006EA5D
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBug(null);
		}

		// Token: 0x0600426E RID: 17006 RVA: 0x0006469D File Offset: 0x0006289D
		public AxiePartType PartType()
		{
			return AxiePartType.NewEyes(null);
		}

		// Token: 0x0600426F RID: 17007 RVA: 0x00071995 File Offset: 0x0006FB95
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040013F7 RID: 5111
		public const uint UnknownTag = 0U;

		// Token: 0x040013F8 RID: 5112
		public const uint BookwormTag = 2U;

		// Token: 0x040013F9 RID: 5113
		public const uint NeoTag = 4U;

		// Token: 0x040013FA RID: 5114
		public const uint NerdyTag = 8U;

		// Token: 0x040013FB RID: 5115
		public const uint KotaroTag = 10U;

		// Token: 0x040013FC RID: 5116
		public const uint LadybugGogglesTag = 1U;

		// Token: 0x02000533 RID: 1331
		public sealed class Unknown : IState
		{
			// Token: 0x17000D40 RID: 3392
			// (get) Token: 0x06004270 RID: 17008 RVA: 0x0007199D File Offset: 0x0006FB9D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004271 RID: 17009 RVA: 0x000719A5 File Offset: 0x0006FBA5
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004272 RID: 17010 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004273 RID: 17011 RVA: 0x000719BD File Offset: 0x0006FBBD
			internal static AxieBugEyes.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBugEyes.Unknown unknown = new AxieBugEyes.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004274 RID: 17012 RVA: 0x000719D0 File Offset: 0x0006FBD0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004275 RID: 17013 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004276 RID: 17014 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004277 RID: 17015 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004278 RID: 17016 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004279 RID: 17017 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600427A RID: 17018 RVA: 0x000719E8 File Offset: 0x0006FBE8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEyes.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEyes.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBugEyes.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000534 RID: 1332
		public sealed class Bookworm : IState
		{
			// Token: 0x17000D41 RID: 3393
			// (get) Token: 0x0600427B RID: 17019 RVA: 0x00071A11 File Offset: 0x0006FC11
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600427C RID: 17020 RVA: 0x00071A19 File Offset: 0x0006FC19
			internal Bookworm(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600427D RID: 17021 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600427E RID: 17022 RVA: 0x00071A31 File Offset: 0x0006FC31
			internal static AxieBugEyes.Bookworm Deserialize(IReader reader, Path path = null)
			{
				AxieBugEyes.Bookworm bookworm = new AxieBugEyes.Bookworm(path);
				bookworm.Replace(reader, false);
				return bookworm;
			}

			// Token: 0x0600427F RID: 17023 RVA: 0x00071A44 File Offset: 0x0006FC44
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004280 RID: 17024 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004281 RID: 17025 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004282 RID: 17026 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004283 RID: 17027 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004284 RID: 17028 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004285 RID: 17029 RVA: 0x00071A5C File Offset: 0x0006FC5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEyes.Bookworm>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEyes.Bookworm> e = new FieldUpdateEventArgs<TValue, AxieBugEyes.Bookworm>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000535 RID: 1333
		public sealed class Neo : IState
		{
			// Token: 0x17000D42 RID: 3394
			// (get) Token: 0x06004286 RID: 17030 RVA: 0x00071A85 File Offset: 0x0006FC85
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004287 RID: 17031 RVA: 0x00071A8D File Offset: 0x0006FC8D
			internal Neo(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004288 RID: 17032 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004289 RID: 17033 RVA: 0x00071AA5 File Offset: 0x0006FCA5
			internal static AxieBugEyes.Neo Deserialize(IReader reader, Path path = null)
			{
				AxieBugEyes.Neo neo = new AxieBugEyes.Neo(path);
				neo.Replace(reader, false);
				return neo;
			}

			// Token: 0x0600428A RID: 17034 RVA: 0x00071AB8 File Offset: 0x0006FCB8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600428B RID: 17035 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600428C RID: 17036 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600428D RID: 17037 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600428E RID: 17038 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600428F RID: 17039 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004290 RID: 17040 RVA: 0x00071AD0 File Offset: 0x0006FCD0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEyes.Neo>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEyes.Neo> e = new FieldUpdateEventArgs<TValue, AxieBugEyes.Neo>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000536 RID: 1334
		public sealed class Nerdy : IState
		{
			// Token: 0x17000D43 RID: 3395
			// (get) Token: 0x06004291 RID: 17041 RVA: 0x00071AF9 File Offset: 0x0006FCF9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004292 RID: 17042 RVA: 0x00071B01 File Offset: 0x0006FD01
			internal Nerdy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004293 RID: 17043 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004294 RID: 17044 RVA: 0x00071B19 File Offset: 0x0006FD19
			internal static AxieBugEyes.Nerdy Deserialize(IReader reader, Path path = null)
			{
				AxieBugEyes.Nerdy nerdy = new AxieBugEyes.Nerdy(path);
				nerdy.Replace(reader, false);
				return nerdy;
			}

			// Token: 0x06004295 RID: 17045 RVA: 0x00071B2C File Offset: 0x0006FD2C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004296 RID: 17046 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004297 RID: 17047 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004298 RID: 17048 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004299 RID: 17049 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600429A RID: 17050 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600429B RID: 17051 RVA: 0x00071B44 File Offset: 0x0006FD44
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEyes.Nerdy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEyes.Nerdy> e = new FieldUpdateEventArgs<TValue, AxieBugEyes.Nerdy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000537 RID: 1335
		public sealed class Kotaro : IState
		{
			// Token: 0x17000D44 RID: 3396
			// (get) Token: 0x0600429C RID: 17052 RVA: 0x00071B6D File Offset: 0x0006FD6D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600429D RID: 17053 RVA: 0x00071B75 File Offset: 0x0006FD75
			internal Kotaro(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600429E RID: 17054 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600429F RID: 17055 RVA: 0x00071B8D File Offset: 0x0006FD8D
			internal static AxieBugEyes.Kotaro Deserialize(IReader reader, Path path = null)
			{
				AxieBugEyes.Kotaro kotaro = new AxieBugEyes.Kotaro(path);
				kotaro.Replace(reader, false);
				return kotaro;
			}

			// Token: 0x060042A0 RID: 17056 RVA: 0x00071BA0 File Offset: 0x0006FDA0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060042A1 RID: 17057 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060042A2 RID: 17058 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060042A3 RID: 17059 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042A4 RID: 17060 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042A5 RID: 17061 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042A6 RID: 17062 RVA: 0x00071BB8 File Offset: 0x0006FDB8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEyes.Kotaro>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEyes.Kotaro> e = new FieldUpdateEventArgs<TValue, AxieBugEyes.Kotaro>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000538 RID: 1336
		public sealed class LadybugGoggles : IState
		{
			// Token: 0x17000D45 RID: 3397
			// (get) Token: 0x060042A7 RID: 17063 RVA: 0x00071BE1 File Offset: 0x0006FDE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060042A8 RID: 17064 RVA: 0x00071BE9 File Offset: 0x0006FDE9
			internal LadybugGoggles(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060042A9 RID: 17065 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060042AA RID: 17066 RVA: 0x00071C01 File Offset: 0x0006FE01
			internal static AxieBugEyes.LadybugGoggles Deserialize(IReader reader, Path path = null)
			{
				AxieBugEyes.LadybugGoggles ladybugGoggles = new AxieBugEyes.LadybugGoggles(path);
				ladybugGoggles.Replace(reader, false);
				return ladybugGoggles;
			}

			// Token: 0x060042AB RID: 17067 RVA: 0x00071C14 File Offset: 0x0006FE14
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060042AC RID: 17068 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060042AD RID: 17069 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060042AE RID: 17070 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042AF RID: 17071 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042B0 RID: 17072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042B1 RID: 17073 RVA: 0x00071C2C File Offset: 0x0006FE2C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEyes.LadybugGoggles>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEyes.LadybugGoggles> e = new FieldUpdateEventArgs<TValue, AxieBugEyes.LadybugGoggles>(tag, newValue, oldValue, this);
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
