using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020004C2 RID: 1218
	public sealed class AxieBeastMouth : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06003BEE RID: 15342 RVA: 0x00069989 File Offset: 0x00067B89
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06003BEF RID: 15343 RVA: 0x00069991 File Offset: 0x00067B91
		// (set) Token: 0x06003BF0 RID: 15344 RVA: 0x00069999 File Offset: 0x00067B99
		public uint Tag { get; set; }

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06003BF1 RID: 15345 RVA: 0x000699A2 File Offset: 0x00067BA2
		// (set) Token: 0x06003BF2 RID: 15346 RVA: 0x000699AA File Offset: 0x00067BAA
		public IState Variant { get; set; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06003BF3 RID: 15347 RVA: 0x000699B3 File Offset: 0x00067BB3
		[JsonIgnore]
		public AxieBeastMouth.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Unknown;
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06003BF4 RID: 15348 RVA: 0x000699C0 File Offset: 0x00067BC0
		[JsonIgnore]
		public AxieBeastMouth.NutCracker NutCrackerVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.NutCracker;
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06003BF5 RID: 15349 RVA: 0x000699CD File Offset: 0x00067BCD
		[JsonIgnore]
		public AxieBeastMouth.Goda GodaVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Goda;
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06003BF6 RID: 15350 RVA: 0x000699DA File Offset: 0x00067BDA
		[JsonIgnore]
		public AxieBeastMouth.AxieKiss AxieKissVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.AxieKiss;
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x000699E7 File Offset: 0x00067BE7
		[JsonIgnore]
		public AxieBeastMouth.Confident ConfidentVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Confident;
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06003BF8 RID: 15352 RVA: 0x000699F4 File Offset: 0x00067BF4
		[JsonIgnore]
		public AxieBeastMouth.Foxy FoxyVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Foxy;
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06003BF9 RID: 15353 RVA: 0x00069A01 File Offset: 0x00067C01
		[JsonIgnore]
		public AxieBeastMouth.Puff PuffVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Puff;
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06003BFA RID: 15354 RVA: 0x00069A0E File Offset: 0x00067C0E
		[JsonIgnore]
		public AxieBeastMouth.Cub CubVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Cub;
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06003BFB RID: 15355 RVA: 0x00069A1B File Offset: 0x00067C1B
		[JsonIgnore]
		public AxieBeastMouth.Platypus PlatypusVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Platypus;
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06003BFC RID: 15356 RVA: 0x00069A28 File Offset: 0x00067C28
		[JsonIgnore]
		public AxieBeastMouth.Sniffle SniffleVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Sniffle;
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06003BFD RID: 15357 RVA: 0x00069A35 File Offset: 0x00067C35
		[JsonIgnore]
		public AxieBeastMouth.Puppy PuppyVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Puppy;
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06003BFE RID: 15358 RVA: 0x00069A42 File Offset: 0x00067C42
		[JsonIgnore]
		public AxieBeastMouth.Shishi ShishiVariant
		{
			get
			{
				return this.Variant as AxieBeastMouth.Shishi;
			}
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x00069A4F File Offset: 0x00067C4F
		public AxieBeastMouth(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x00069A5C File Offset: 0x00067C5C
		public AxieBeastMouth(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBeastMouth.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBeastMouth.Foxy(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBeastMouth.NutCracker(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBeastMouth.Puff(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBeastMouth.Goda(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBeastMouth.Cub(this.Path.GetNested(5U));
				return;
			case 7U:
				this.Variant = new AxieBeastMouth.Platypus(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new AxieBeastMouth.AxieKiss(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new AxieBeastMouth.Sniffle(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new AxieBeastMouth.Confident(this.Path.GetNested(10U));
				return;
			case 11U:
				this.Variant = new AxieBeastMouth.Puppy(this.Path.GetNested(11U));
				return;
			case 13U:
				this.Variant = new AxieBeastMouth.Shishi(this.Path.GetNested(13U));
				return;
			}
			this.Variant = new AxieBeastMouth.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x00069C04 File Offset: 0x00067E04
		public static AxieBeastMouth NewUnknown(Path path = null)
		{
			return new AxieBeastMouth(path, 0U);
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x00069C0D File Offset: 0x00067E0D
		public static AxieBeastMouth NewNutCracker(Path path = null)
		{
			return new AxieBeastMouth(path, 2U);
		}

		// Token: 0x06003C03 RID: 15363 RVA: 0x00069C16 File Offset: 0x00067E16
		public static AxieBeastMouth NewGoda(Path path = null)
		{
			return new AxieBeastMouth(path, 4U);
		}

		// Token: 0x06003C04 RID: 15364 RVA: 0x00069C1F File Offset: 0x00067E1F
		public static AxieBeastMouth NewAxieKiss(Path path = null)
		{
			return new AxieBeastMouth(path, 8U);
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x00069C28 File Offset: 0x00067E28
		public static AxieBeastMouth NewConfident(Path path = null)
		{
			return new AxieBeastMouth(path, 10U);
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x00069C32 File Offset: 0x00067E32
		public static AxieBeastMouth NewFoxy(Path path = null)
		{
			return new AxieBeastMouth(path, 1U);
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x00069C3B File Offset: 0x00067E3B
		public static AxieBeastMouth NewPuff(Path path = null)
		{
			return new AxieBeastMouth(path, 3U);
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x00069C44 File Offset: 0x00067E44
		public static AxieBeastMouth NewCub(Path path = null)
		{
			return new AxieBeastMouth(path, 5U);
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x00069C4D File Offset: 0x00067E4D
		public static AxieBeastMouth NewPlatypus(Path path = null)
		{
			return new AxieBeastMouth(path, 7U);
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x00069C56 File Offset: 0x00067E56
		public static AxieBeastMouth NewSniffle(Path path = null)
		{
			return new AxieBeastMouth(path, 9U);
		}

		// Token: 0x06003C0B RID: 15371 RVA: 0x00069C60 File Offset: 0x00067E60
		public static AxieBeastMouth NewPuppy(Path path = null)
		{
			return new AxieBeastMouth(path, 11U);
		}

		// Token: 0x06003C0C RID: 15372 RVA: 0x00069C6A File Offset: 0x00067E6A
		public static AxieBeastMouth NewShishi(Path path = null)
		{
			return new AxieBeastMouth(path, 13U);
		}

		// Token: 0x14000260 RID: 608
		// (add) Token: 0x06003C0D RID: 15373 RVA: 0x00069C74 File Offset: 0x00067E74
		// (remove) Token: 0x06003C0E RID: 15374 RVA: 0x00069CA8 File Offset: 0x00067EA8
		public static event EventHandler<VariantUpdateEventArgs<AxieBeastMouth>> OnUpdate;

		// Token: 0x06003C0F RID: 15375 RVA: 0x00069CDB File Offset: 0x00067EDB
		public static void ClearUpdateHandlers()
		{
			AxieBeastMouth.OnUpdate = null;
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x00069CE3 File Offset: 0x00067EE3
		public static AxieBeastMouth Deserialize(IReader reader, Path path = null)
		{
			AxieBeastMouth axieBeastMouth = new AxieBeastMouth(path);
			axieBeastMouth.Replace(reader, false);
			return axieBeastMouth;
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x00069CF4 File Offset: 0x00067EF4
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
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 11U:
				return new WireType?(WireType.Sized);
			case 13U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x00069D9E File Offset: 0x00067F9E
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003C13 RID: 15379 RVA: 0x00069DB4 File Offset: 0x00067FB4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBeastMouth.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBeastMouth.Foxy.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBeastMouth.NutCracker.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBeastMouth.Puff.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBeastMouth.Goda.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBeastMouth.Cub.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AxieBeastMouth.Platypus.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBeastMouth.AxieKiss.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, AxieBeastMouth.Sniffle.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBeastMouth.Confident.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, AxieBeastMouth.Puppy.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 13U:
				this.UpdateAndNotify(13U, AxieBeastMouth.Shishi.Deserialize(reader, this.Path.GetNested(13U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003C14 RID: 15380 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003C15 RID: 15381 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003C16 RID: 15382 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003C17 RID: 15383 RVA: 0x00069F64 File Offset: 0x00068164
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBeastMouth> e = new VariantUpdateEventArgs<AxieBeastMouth>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBeastMouth>> onUpdate = AxieBeastMouth.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003C18 RID: 15384 RVA: 0x00067675 File Offset: 0x00065875
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBeast(null);
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x0006578D File Offset: 0x0006398D
		public AxiePartType PartType()
		{
			return AxiePartType.NewMouth(null);
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x00069FA9 File Offset: 0x000681A9
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040012DC RID: 4828
		public const uint UnknownTag = 0U;

		// Token: 0x040012DD RID: 4829
		public const uint NutCrackerTag = 2U;

		// Token: 0x040012DE RID: 4830
		public const uint GodaTag = 4U;

		// Token: 0x040012DF RID: 4831
		public const uint AxieKissTag = 8U;

		// Token: 0x040012E0 RID: 4832
		public const uint ConfidentTag = 10U;

		// Token: 0x040012E1 RID: 4833
		public const uint FoxyTag = 1U;

		// Token: 0x040012E2 RID: 4834
		public const uint PuffTag = 3U;

		// Token: 0x040012E3 RID: 4835
		public const uint CubTag = 5U;

		// Token: 0x040012E4 RID: 4836
		public const uint PlatypusTag = 7U;

		// Token: 0x040012E5 RID: 4837
		public const uint SniffleTag = 9U;

		// Token: 0x040012E6 RID: 4838
		public const uint PuppyTag = 11U;

		// Token: 0x040012E7 RID: 4839
		public const uint ShishiTag = 13U;

		// Token: 0x020004C3 RID: 1219
		public sealed class Unknown : IState
		{
			// Token: 0x17000C4B RID: 3147
			// (get) Token: 0x06003C1B RID: 15387 RVA: 0x00069FB1 File Offset: 0x000681B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C1C RID: 15388 RVA: 0x00069FB9 File Offset: 0x000681B9
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C1D RID: 15389 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C1E RID: 15390 RVA: 0x00069FD1 File Offset: 0x000681D1
			internal static AxieBeastMouth.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Unknown unknown = new AxieBeastMouth.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003C1F RID: 15391 RVA: 0x00069FE4 File Offset: 0x000681E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C20 RID: 15392 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C21 RID: 15393 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C22 RID: 15394 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C23 RID: 15395 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C24 RID: 15396 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C25 RID: 15397 RVA: 0x00069FFC File Offset: 0x000681FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004C4 RID: 1220
		public sealed class NutCracker : IState
		{
			// Token: 0x17000C4C RID: 3148
			// (get) Token: 0x06003C26 RID: 15398 RVA: 0x0006A025 File Offset: 0x00068225
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C27 RID: 15399 RVA: 0x0006A02D File Offset: 0x0006822D
			internal NutCracker(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C28 RID: 15400 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C29 RID: 15401 RVA: 0x0006A045 File Offset: 0x00068245
			internal static AxieBeastMouth.NutCracker Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.NutCracker nutCracker = new AxieBeastMouth.NutCracker(path);
				nutCracker.Replace(reader, false);
				return nutCracker;
			}

			// Token: 0x06003C2A RID: 15402 RVA: 0x0006A058 File Offset: 0x00068258
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C2B RID: 15403 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C2C RID: 15404 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C2D RID: 15405 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C2E RID: 15406 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C2F RID: 15407 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C30 RID: 15408 RVA: 0x0006A070 File Offset: 0x00068270
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.NutCracker>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.NutCracker> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.NutCracker>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004C5 RID: 1221
		public sealed class Goda : IState
		{
			// Token: 0x17000C4D RID: 3149
			// (get) Token: 0x06003C31 RID: 15409 RVA: 0x0006A099 File Offset: 0x00068299
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C32 RID: 15410 RVA: 0x0006A0A1 File Offset: 0x000682A1
			internal Goda(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C33 RID: 15411 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C34 RID: 15412 RVA: 0x0006A0B9 File Offset: 0x000682B9
			internal static AxieBeastMouth.Goda Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Goda goda = new AxieBeastMouth.Goda(path);
				goda.Replace(reader, false);
				return goda;
			}

			// Token: 0x06003C35 RID: 15413 RVA: 0x0006A0CC File Offset: 0x000682CC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C36 RID: 15414 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C37 RID: 15415 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C38 RID: 15416 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C39 RID: 15417 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C3A RID: 15418 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C3B RID: 15419 RVA: 0x0006A0E4 File Offset: 0x000682E4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Goda>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Goda> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Goda>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004C6 RID: 1222
		public sealed class AxieKiss : IState
		{
			// Token: 0x17000C4E RID: 3150
			// (get) Token: 0x06003C3C RID: 15420 RVA: 0x0006A10D File Offset: 0x0006830D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C3D RID: 15421 RVA: 0x0006A115 File Offset: 0x00068315
			internal AxieKiss(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C3E RID: 15422 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C3F RID: 15423 RVA: 0x0006A12D File Offset: 0x0006832D
			internal static AxieBeastMouth.AxieKiss Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.AxieKiss axieKiss = new AxieBeastMouth.AxieKiss(path);
				axieKiss.Replace(reader, false);
				return axieKiss;
			}

			// Token: 0x06003C40 RID: 15424 RVA: 0x0006A140 File Offset: 0x00068340
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C41 RID: 15425 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C42 RID: 15426 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C43 RID: 15427 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C44 RID: 15428 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C45 RID: 15429 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C46 RID: 15430 RVA: 0x0006A158 File Offset: 0x00068358
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.AxieKiss>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.AxieKiss> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.AxieKiss>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004C7 RID: 1223
		public sealed class Confident : IState
		{
			// Token: 0x17000C4F RID: 3151
			// (get) Token: 0x06003C47 RID: 15431 RVA: 0x0006A181 File Offset: 0x00068381
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C48 RID: 15432 RVA: 0x0006A189 File Offset: 0x00068389
			internal Confident(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C49 RID: 15433 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C4A RID: 15434 RVA: 0x0006A1A1 File Offset: 0x000683A1
			internal static AxieBeastMouth.Confident Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Confident confident = new AxieBeastMouth.Confident(path);
				confident.Replace(reader, false);
				return confident;
			}

			// Token: 0x06003C4B RID: 15435 RVA: 0x0006A1B4 File Offset: 0x000683B4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C4C RID: 15436 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C4D RID: 15437 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C4E RID: 15438 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C4F RID: 15439 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C50 RID: 15440 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C51 RID: 15441 RVA: 0x0006A1CC File Offset: 0x000683CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Confident>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Confident> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Confident>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004C8 RID: 1224
		public sealed class Foxy : IState
		{
			// Token: 0x17000C50 RID: 3152
			// (get) Token: 0x06003C52 RID: 15442 RVA: 0x0006A1F5 File Offset: 0x000683F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C53 RID: 15443 RVA: 0x0006A1FD File Offset: 0x000683FD
			internal Foxy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C54 RID: 15444 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C55 RID: 15445 RVA: 0x0006A215 File Offset: 0x00068415
			internal static AxieBeastMouth.Foxy Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Foxy foxy = new AxieBeastMouth.Foxy(path);
				foxy.Replace(reader, false);
				return foxy;
			}

			// Token: 0x06003C56 RID: 15446 RVA: 0x0006A228 File Offset: 0x00068428
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C57 RID: 15447 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C58 RID: 15448 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C59 RID: 15449 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C5A RID: 15450 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C5B RID: 15451 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C5C RID: 15452 RVA: 0x0006A240 File Offset: 0x00068440
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Foxy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Foxy> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Foxy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004C9 RID: 1225
		public sealed class Puff : IState
		{
			// Token: 0x17000C51 RID: 3153
			// (get) Token: 0x06003C5D RID: 15453 RVA: 0x0006A269 File Offset: 0x00068469
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C5E RID: 15454 RVA: 0x0006A271 File Offset: 0x00068471
			internal Puff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C5F RID: 15455 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C60 RID: 15456 RVA: 0x0006A289 File Offset: 0x00068489
			internal static AxieBeastMouth.Puff Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Puff puff = new AxieBeastMouth.Puff(path);
				puff.Replace(reader, false);
				return puff;
			}

			// Token: 0x06003C61 RID: 15457 RVA: 0x0006A29C File Offset: 0x0006849C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C62 RID: 15458 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C63 RID: 15459 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C64 RID: 15460 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C65 RID: 15461 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C66 RID: 15462 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C67 RID: 15463 RVA: 0x0006A2B4 File Offset: 0x000684B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Puff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Puff> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Puff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004CA RID: 1226
		public sealed class Cub : IState
		{
			// Token: 0x17000C52 RID: 3154
			// (get) Token: 0x06003C68 RID: 15464 RVA: 0x0006A2DD File Offset: 0x000684DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C69 RID: 15465 RVA: 0x0006A2E5 File Offset: 0x000684E5
			internal Cub(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C6A RID: 15466 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C6B RID: 15467 RVA: 0x0006A2FD File Offset: 0x000684FD
			internal static AxieBeastMouth.Cub Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Cub cub = new AxieBeastMouth.Cub(path);
				cub.Replace(reader, false);
				return cub;
			}

			// Token: 0x06003C6C RID: 15468 RVA: 0x0006A310 File Offset: 0x00068510
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C6D RID: 15469 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C6E RID: 15470 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C6F RID: 15471 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C70 RID: 15472 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C71 RID: 15473 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C72 RID: 15474 RVA: 0x0006A328 File Offset: 0x00068528
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Cub>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Cub> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Cub>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004CB RID: 1227
		public sealed class Platypus : IState
		{
			// Token: 0x17000C53 RID: 3155
			// (get) Token: 0x06003C73 RID: 15475 RVA: 0x0006A351 File Offset: 0x00068551
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C74 RID: 15476 RVA: 0x0006A359 File Offset: 0x00068559
			internal Platypus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C75 RID: 15477 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C76 RID: 15478 RVA: 0x0006A371 File Offset: 0x00068571
			internal static AxieBeastMouth.Platypus Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Platypus platypus = new AxieBeastMouth.Platypus(path);
				platypus.Replace(reader, false);
				return platypus;
			}

			// Token: 0x06003C77 RID: 15479 RVA: 0x0006A384 File Offset: 0x00068584
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C78 RID: 15480 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C79 RID: 15481 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C7A RID: 15482 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C7B RID: 15483 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C7C RID: 15484 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C7D RID: 15485 RVA: 0x0006A39C File Offset: 0x0006859C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Platypus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Platypus> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Platypus>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004CC RID: 1228
		public sealed class Sniffle : IState
		{
			// Token: 0x17000C54 RID: 3156
			// (get) Token: 0x06003C7E RID: 15486 RVA: 0x0006A3C5 File Offset: 0x000685C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C7F RID: 15487 RVA: 0x0006A3CD File Offset: 0x000685CD
			internal Sniffle(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C80 RID: 15488 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C81 RID: 15489 RVA: 0x0006A3E5 File Offset: 0x000685E5
			internal static AxieBeastMouth.Sniffle Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Sniffle sniffle = new AxieBeastMouth.Sniffle(path);
				sniffle.Replace(reader, false);
				return sniffle;
			}

			// Token: 0x06003C82 RID: 15490 RVA: 0x0006A3F8 File Offset: 0x000685F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C83 RID: 15491 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C84 RID: 15492 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C85 RID: 15493 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C86 RID: 15494 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C87 RID: 15495 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C88 RID: 15496 RVA: 0x0006A410 File Offset: 0x00068610
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Sniffle>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Sniffle> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Sniffle>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004CD RID: 1229
		public sealed class Puppy : IState
		{
			// Token: 0x17000C55 RID: 3157
			// (get) Token: 0x06003C89 RID: 15497 RVA: 0x0006A439 File Offset: 0x00068639
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C8A RID: 15498 RVA: 0x0006A441 File Offset: 0x00068641
			internal Puppy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C8B RID: 15499 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C8C RID: 15500 RVA: 0x0006A459 File Offset: 0x00068659
			internal static AxieBeastMouth.Puppy Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Puppy puppy = new AxieBeastMouth.Puppy(path);
				puppy.Replace(reader, false);
				return puppy;
			}

			// Token: 0x06003C8D RID: 15501 RVA: 0x0006A46C File Offset: 0x0006866C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C8E RID: 15502 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C8F RID: 15503 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C90 RID: 15504 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C91 RID: 15505 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C92 RID: 15506 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C93 RID: 15507 RVA: 0x0006A484 File Offset: 0x00068684
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Puppy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Puppy> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Puppy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004CE RID: 1230
		public sealed class Shishi : IState
		{
			// Token: 0x17000C56 RID: 3158
			// (get) Token: 0x06003C94 RID: 15508 RVA: 0x0006A4AD File Offset: 0x000686AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003C95 RID: 15509 RVA: 0x0006A4B5 File Offset: 0x000686B5
			internal Shishi(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003C96 RID: 15510 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003C97 RID: 15511 RVA: 0x0006A4CD File Offset: 0x000686CD
			internal static AxieBeastMouth.Shishi Deserialize(IReader reader, Path path = null)
			{
				AxieBeastMouth.Shishi shishi = new AxieBeastMouth.Shishi(path);
				shishi.Replace(reader, false);
				return shishi;
			}

			// Token: 0x06003C98 RID: 15512 RVA: 0x0006A4E0 File Offset: 0x000686E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003C99 RID: 15513 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003C9A RID: 15514 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003C9B RID: 15515 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C9C RID: 15516 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C9D RID: 15517 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003C9E RID: 15518 RVA: 0x0006A4F8 File Offset: 0x000686F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastMouth.Shishi>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastMouth.Shishi> e = new FieldUpdateEventArgs<TValue, AxieBeastMouth.Shishi>(tag, newValue, oldValue, this);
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
