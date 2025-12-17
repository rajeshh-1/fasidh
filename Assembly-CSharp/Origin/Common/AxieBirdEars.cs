using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020004ED RID: 1261
	public sealed class AxieBirdEars : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06003E5C RID: 15964 RVA: 0x0006C7F9 File Offset: 0x0006A9F9
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06003E5D RID: 15965 RVA: 0x0006C801 File Offset: 0x0006AA01
		// (set) Token: 0x06003E5E RID: 15966 RVA: 0x0006C809 File Offset: 0x0006AA09
		public uint Tag { get; set; }

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06003E5F RID: 15967 RVA: 0x0006C812 File Offset: 0x0006AA12
		// (set) Token: 0x06003E60 RID: 15968 RVA: 0x0006C81A File Offset: 0x0006AA1A
		public IState Variant { get; set; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06003E61 RID: 15969 RVA: 0x0006C823 File Offset: 0x0006AA23
		[JsonIgnore]
		public AxieBirdEars.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBirdEars.Unknown;
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06003E62 RID: 15970 RVA: 0x0006C830 File Offset: 0x0006AA30
		[JsonIgnore]
		public AxieBirdEars.PinkCheek PinkCheekVariant
		{
			get
			{
				return this.Variant as AxieBirdEars.PinkCheek;
			}
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06003E63 RID: 15971 RVA: 0x0006C83D File Offset: 0x0006AA3D
		[JsonIgnore]
		public AxieBirdEars.EarlyBird EarlyBirdVariant
		{
			get
			{
				return this.Variant as AxieBirdEars.EarlyBird;
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06003E64 RID: 15972 RVA: 0x0006C84A File Offset: 0x0006AA4A
		[JsonIgnore]
		public AxieBirdEars.LittleOwl LittleOwlVariant
		{
			get
			{
				return this.Variant as AxieBirdEars.LittleOwl;
			}
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06003E65 RID: 15973 RVA: 0x0006C857 File Offset: 0x0006AA57
		[JsonIgnore]
		public AxieBirdEars.PeaceMaker PeaceMakerVariant
		{
			get
			{
				return this.Variant as AxieBirdEars.PeaceMaker;
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06003E66 RID: 15974 RVA: 0x0006C864 File Offset: 0x0006AA64
		[JsonIgnore]
		public AxieBirdEars.Curly CurlyVariant
		{
			get
			{
				return this.Variant as AxieBirdEars.Curly;
			}
		}

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06003E67 RID: 15975 RVA: 0x0006C871 File Offset: 0x0006AA71
		[JsonIgnore]
		public AxieBirdEars.RiskyBird RiskyBirdVariant
		{
			get
			{
				return this.Variant as AxieBirdEars.RiskyBird;
			}
		}

		// Token: 0x06003E68 RID: 15976 RVA: 0x0006C87E File Offset: 0x0006AA7E
		public AxieBirdEars(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003E69 RID: 15977 RVA: 0x0006C888 File Offset: 0x0006AA88
		public AxieBirdEars(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBirdEars.Unknown(this.Path.GetNested(0U));
				return;
			case 2U:
				this.Variant = new AxieBirdEars.PinkCheek(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieBirdEars.EarlyBird(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieBirdEars.LittleOwl(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieBirdEars.PeaceMaker(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBirdEars.Curly(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBirdEars.RiskyBird(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBirdEars.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003E6A RID: 15978 RVA: 0x0006C9B2 File Offset: 0x0006ABB2
		public static AxieBirdEars NewUnknown(Path path = null)
		{
			return new AxieBirdEars(path, 0U);
		}

		// Token: 0x06003E6B RID: 15979 RVA: 0x0006C9BB File Offset: 0x0006ABBB
		public static AxieBirdEars NewPinkCheek(Path path = null)
		{
			return new AxieBirdEars(path, 2U);
		}

		// Token: 0x06003E6C RID: 15980 RVA: 0x0006C9C4 File Offset: 0x0006ABC4
		public static AxieBirdEars NewEarlyBird(Path path = null)
		{
			return new AxieBirdEars(path, 4U);
		}

		// Token: 0x06003E6D RID: 15981 RVA: 0x0006C9CD File Offset: 0x0006ABCD
		public static AxieBirdEars NewLittleOwl(Path path = null)
		{
			return new AxieBirdEars(path, 6U);
		}

		// Token: 0x06003E6E RID: 15982 RVA: 0x0006C9D6 File Offset: 0x0006ABD6
		public static AxieBirdEars NewPeaceMaker(Path path = null)
		{
			return new AxieBirdEars(path, 8U);
		}

		// Token: 0x06003E6F RID: 15983 RVA: 0x0006C9DF File Offset: 0x0006ABDF
		public static AxieBirdEars NewCurly(Path path = null)
		{
			return new AxieBirdEars(path, 10U);
		}

		// Token: 0x06003E70 RID: 15984 RVA: 0x0006C9E9 File Offset: 0x0006ABE9
		public static AxieBirdEars NewRiskyBird(Path path = null)
		{
			return new AxieBirdEars(path, 12U);
		}

		// Token: 0x1400026A RID: 618
		// (add) Token: 0x06003E71 RID: 15985 RVA: 0x0006C9F4 File Offset: 0x0006ABF4
		// (remove) Token: 0x06003E72 RID: 15986 RVA: 0x0006CA28 File Offset: 0x0006AC28
		public static event EventHandler<VariantUpdateEventArgs<AxieBirdEars>> OnUpdate;

		// Token: 0x06003E73 RID: 15987 RVA: 0x0006CA5B File Offset: 0x0006AC5B
		public static void ClearUpdateHandlers()
		{
			AxieBirdEars.OnUpdate = null;
		}

		// Token: 0x06003E74 RID: 15988 RVA: 0x0006CA63 File Offset: 0x0006AC63
		public static AxieBirdEars Deserialize(IReader reader, Path path = null)
		{
			AxieBirdEars axieBirdEars = new AxieBirdEars(path);
			axieBirdEars.Replace(reader, false);
			return axieBirdEars;
		}

		// Token: 0x06003E75 RID: 15989 RVA: 0x0006CA74 File Offset: 0x0006AC74
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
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

		// Token: 0x06003E76 RID: 15990 RVA: 0x0006CAF7 File Offset: 0x0006ACF7
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003E77 RID: 15991 RVA: 0x0006CB0C File Offset: 0x0006AD0C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBirdEars.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBirdEars.PinkCheek.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBirdEars.EarlyBird.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBirdEars.LittleOwl.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBirdEars.PeaceMaker.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBirdEars.Curly.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBirdEars.RiskyBird.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003E78 RID: 15992 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003E79 RID: 15993 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003E7A RID: 15994 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003E7B RID: 15995 RVA: 0x0006CC28 File Offset: 0x0006AE28
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBirdEars> e = new VariantUpdateEventArgs<AxieBirdEars>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBirdEars>> onUpdate = AxieBirdEars.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003E7C RID: 15996 RVA: 0x0006C2ED File Offset: 0x0006A4ED
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBird(null);
		}

		// Token: 0x06003E7D RID: 15997 RVA: 0x00063E41 File Offset: 0x00062041
		public AxiePartType PartType()
		{
			return AxiePartType.NewEars(null);
		}

		// Token: 0x06003E7E RID: 15998 RVA: 0x0006CC6D File Offset: 0x0006AE6D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001346 RID: 4934
		public const uint UnknownTag = 0U;

		// Token: 0x04001347 RID: 4935
		public const uint PinkCheekTag = 2U;

		// Token: 0x04001348 RID: 4936
		public const uint EarlyBirdTag = 4U;

		// Token: 0x04001349 RID: 4937
		public const uint LittleOwlTag = 6U;

		// Token: 0x0400134A RID: 4938
		public const uint PeaceMakerTag = 8U;

		// Token: 0x0400134B RID: 4939
		public const uint CurlyTag = 10U;

		// Token: 0x0400134C RID: 4940
		public const uint RiskyBirdTag = 12U;

		// Token: 0x020004EE RID: 1262
		public sealed class Unknown : IState
		{
			// Token: 0x17000CA6 RID: 3238
			// (get) Token: 0x06003E7F RID: 15999 RVA: 0x0006CC75 File Offset: 0x0006AE75
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E80 RID: 16000 RVA: 0x0006CC7D File Offset: 0x0006AE7D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E81 RID: 16001 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E82 RID: 16002 RVA: 0x0006CC95 File Offset: 0x0006AE95
			internal static AxieBirdEars.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEars.Unknown unknown = new AxieBirdEars.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003E83 RID: 16003 RVA: 0x0006CCA8 File Offset: 0x0006AEA8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E84 RID: 16004 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E85 RID: 16005 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E86 RID: 16006 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E87 RID: 16007 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E88 RID: 16008 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E89 RID: 16009 RVA: 0x0006CCC0 File Offset: 0x0006AEC0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEars.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEars.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBirdEars.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004EF RID: 1263
		public sealed class PinkCheek : IState
		{
			// Token: 0x17000CA7 RID: 3239
			// (get) Token: 0x06003E8A RID: 16010 RVA: 0x0006CCE9 File Offset: 0x0006AEE9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E8B RID: 16011 RVA: 0x0006CCF1 File Offset: 0x0006AEF1
			internal PinkCheek(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E8C RID: 16012 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E8D RID: 16013 RVA: 0x0006CD09 File Offset: 0x0006AF09
			internal static AxieBirdEars.PinkCheek Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEars.PinkCheek pinkCheek = new AxieBirdEars.PinkCheek(path);
				pinkCheek.Replace(reader, false);
				return pinkCheek;
			}

			// Token: 0x06003E8E RID: 16014 RVA: 0x0006CD1C File Offset: 0x0006AF1C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E8F RID: 16015 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E90 RID: 16016 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E91 RID: 16017 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E92 RID: 16018 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E93 RID: 16019 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E94 RID: 16020 RVA: 0x0006CD34 File Offset: 0x0006AF34
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEars.PinkCheek>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEars.PinkCheek> e = new FieldUpdateEventArgs<TValue, AxieBirdEars.PinkCheek>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004F0 RID: 1264
		public sealed class EarlyBird : IState
		{
			// Token: 0x17000CA8 RID: 3240
			// (get) Token: 0x06003E95 RID: 16021 RVA: 0x0006CD5D File Offset: 0x0006AF5D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003E96 RID: 16022 RVA: 0x0006CD65 File Offset: 0x0006AF65
			internal EarlyBird(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003E97 RID: 16023 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003E98 RID: 16024 RVA: 0x0006CD7D File Offset: 0x0006AF7D
			internal static AxieBirdEars.EarlyBird Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEars.EarlyBird earlyBird = new AxieBirdEars.EarlyBird(path);
				earlyBird.Replace(reader, false);
				return earlyBird;
			}

			// Token: 0x06003E99 RID: 16025 RVA: 0x0006CD90 File Offset: 0x0006AF90
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003E9A RID: 16026 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003E9B RID: 16027 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003E9C RID: 16028 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E9D RID: 16029 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E9E RID: 16030 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003E9F RID: 16031 RVA: 0x0006CDA8 File Offset: 0x0006AFA8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEars.EarlyBird>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEars.EarlyBird> e = new FieldUpdateEventArgs<TValue, AxieBirdEars.EarlyBird>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004F1 RID: 1265
		public sealed class LittleOwl : IState
		{
			// Token: 0x17000CA9 RID: 3241
			// (get) Token: 0x06003EA0 RID: 16032 RVA: 0x0006CDD1 File Offset: 0x0006AFD1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003EA1 RID: 16033 RVA: 0x0006CDD9 File Offset: 0x0006AFD9
			internal LittleOwl(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003EA2 RID: 16034 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003EA3 RID: 16035 RVA: 0x0006CDF1 File Offset: 0x0006AFF1
			internal static AxieBirdEars.LittleOwl Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEars.LittleOwl littleOwl = new AxieBirdEars.LittleOwl(path);
				littleOwl.Replace(reader, false);
				return littleOwl;
			}

			// Token: 0x06003EA4 RID: 16036 RVA: 0x0006CE04 File Offset: 0x0006B004
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003EA5 RID: 16037 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003EA6 RID: 16038 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003EA7 RID: 16039 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EA8 RID: 16040 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EA9 RID: 16041 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EAA RID: 16042 RVA: 0x0006CE1C File Offset: 0x0006B01C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEars.LittleOwl>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEars.LittleOwl> e = new FieldUpdateEventArgs<TValue, AxieBirdEars.LittleOwl>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004F2 RID: 1266
		public sealed class PeaceMaker : IState
		{
			// Token: 0x17000CAA RID: 3242
			// (get) Token: 0x06003EAB RID: 16043 RVA: 0x0006CE45 File Offset: 0x0006B045
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003EAC RID: 16044 RVA: 0x0006CE4D File Offset: 0x0006B04D
			internal PeaceMaker(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003EAD RID: 16045 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003EAE RID: 16046 RVA: 0x0006CE65 File Offset: 0x0006B065
			internal static AxieBirdEars.PeaceMaker Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEars.PeaceMaker peaceMaker = new AxieBirdEars.PeaceMaker(path);
				peaceMaker.Replace(reader, false);
				return peaceMaker;
			}

			// Token: 0x06003EAF RID: 16047 RVA: 0x0006CE78 File Offset: 0x0006B078
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003EB0 RID: 16048 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003EB1 RID: 16049 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003EB2 RID: 16050 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EB3 RID: 16051 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EB4 RID: 16052 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EB5 RID: 16053 RVA: 0x0006CE90 File Offset: 0x0006B090
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEars.PeaceMaker>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEars.PeaceMaker> e = new FieldUpdateEventArgs<TValue, AxieBirdEars.PeaceMaker>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004F3 RID: 1267
		public sealed class Curly : IState
		{
			// Token: 0x17000CAB RID: 3243
			// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x0006CEB9 File Offset: 0x0006B0B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003EB7 RID: 16055 RVA: 0x0006CEC1 File Offset: 0x0006B0C1
			internal Curly(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003EB8 RID: 16056 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003EB9 RID: 16057 RVA: 0x0006CED9 File Offset: 0x0006B0D9
			internal static AxieBirdEars.Curly Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEars.Curly curly = new AxieBirdEars.Curly(path);
				curly.Replace(reader, false);
				return curly;
			}

			// Token: 0x06003EBA RID: 16058 RVA: 0x0006CEEC File Offset: 0x0006B0EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003EBB RID: 16059 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003EBC RID: 16060 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003EBD RID: 16061 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EBE RID: 16062 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EBF RID: 16063 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EC0 RID: 16064 RVA: 0x0006CF04 File Offset: 0x0006B104
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEars.Curly>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEars.Curly> e = new FieldUpdateEventArgs<TValue, AxieBirdEars.Curly>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004F4 RID: 1268
		public sealed class RiskyBird : IState
		{
			// Token: 0x17000CAC RID: 3244
			// (get) Token: 0x06003EC1 RID: 16065 RVA: 0x0006CF2D File Offset: 0x0006B12D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003EC2 RID: 16066 RVA: 0x0006CF35 File Offset: 0x0006B135
			internal RiskyBird(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003EC3 RID: 16067 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003EC4 RID: 16068 RVA: 0x0006CF4D File Offset: 0x0006B14D
			internal static AxieBirdEars.RiskyBird Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEars.RiskyBird riskyBird = new AxieBirdEars.RiskyBird(path);
				riskyBird.Replace(reader, false);
				return riskyBird;
			}

			// Token: 0x06003EC5 RID: 16069 RVA: 0x0006CF60 File Offset: 0x0006B160
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003EC6 RID: 16070 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003EC7 RID: 16071 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003EC8 RID: 16072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EC9 RID: 16073 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003ECA RID: 16074 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003ECB RID: 16075 RVA: 0x0006CF78 File Offset: 0x0006B178
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEars.RiskyBird>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEars.RiskyBird> e = new FieldUpdateEventArgs<TValue, AxieBirdEars.RiskyBird>(tag, newValue, oldValue, this);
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
