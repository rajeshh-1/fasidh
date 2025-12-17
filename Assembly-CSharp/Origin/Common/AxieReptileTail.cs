using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000642 RID: 1602
	public sealed class AxieReptileTail : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06005260 RID: 21088 RVA: 0x000851B5 File Offset: 0x000833B5
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06005261 RID: 21089 RVA: 0x000851BD File Offset: 0x000833BD
		// (set) Token: 0x06005262 RID: 21090 RVA: 0x000851C5 File Offset: 0x000833C5
		public uint Tag { get; set; }

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06005263 RID: 21091 RVA: 0x000851CE File Offset: 0x000833CE
		// (set) Token: 0x06005264 RID: 21092 RVA: 0x000851D6 File Offset: 0x000833D6
		public IState Variant { get; set; }

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06005265 RID: 21093 RVA: 0x000851DF File Offset: 0x000833DF
		[JsonIgnore]
		public AxieReptileTail.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieReptileTail.Unknown;
			}
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06005266 RID: 21094 RVA: 0x000851EC File Offset: 0x000833EC
		[JsonIgnore]
		public AxieReptileTail.WallGecko WallGeckoVariant
		{
			get
			{
				return this.Variant as AxieReptileTail.WallGecko;
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06005267 RID: 21095 RVA: 0x000851F9 File Offset: 0x000833F9
		[JsonIgnore]
		public AxieReptileTail.Iguana IguanaVariant
		{
			get
			{
				return this.Variant as AxieReptileTail.Iguana;
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06005268 RID: 21096 RVA: 0x00085206 File Offset: 0x00083406
		[JsonIgnore]
		public AxieReptileTail.TinyDino TinyDinoVariant
		{
			get
			{
				return this.Variant as AxieReptileTail.TinyDino;
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06005269 RID: 21097 RVA: 0x00085213 File Offset: 0x00083413
		[JsonIgnore]
		public AxieReptileTail.SnakeJar SnakeJarVariant
		{
			get
			{
				return this.Variant as AxieReptileTail.SnakeJar;
			}
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x0600526A RID: 21098 RVA: 0x00085220 File Offset: 0x00083420
		[JsonIgnore]
		public AxieReptileTail.Gila GilaVariant
		{
			get
			{
				return this.Variant as AxieReptileTail.Gila;
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x0600526B RID: 21099 RVA: 0x0008522D File Offset: 0x0008342D
		[JsonIgnore]
		public AxieReptileTail.GrassSnake GrassSnakeVariant
		{
			get
			{
				return this.Variant as AxieReptileTail.GrassSnake;
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x0600526C RID: 21100 RVA: 0x0008523A File Offset: 0x0008343A
		[JsonIgnore]
		public AxieReptileTail.ReptileNewTail1 ReptileNewTail1Variant
		{
			get
			{
				return this.Variant as AxieReptileTail.ReptileNewTail1;
			}
		}

		// Token: 0x0600526D RID: 21101 RVA: 0x00085247 File Offset: 0x00083447
		public AxieReptileTail(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600526E RID: 21102 RVA: 0x00085254 File Offset: 0x00083454
		public AxieReptileTail(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieReptileTail.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieReptileTail.ReptileNewTail1(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieReptileTail.WallGecko(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieReptileTail.Iguana(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieReptileTail.TinyDino(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieReptileTail.SnakeJar(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieReptileTail.Gila(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieReptileTail.GrassSnake(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieReptileTail.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x0600526F RID: 21103 RVA: 0x00085396 File Offset: 0x00083596
		public static AxieReptileTail NewUnknown(Path path = null)
		{
			return new AxieReptileTail(path, 0U);
		}

		// Token: 0x06005270 RID: 21104 RVA: 0x0008539F File Offset: 0x0008359F
		public static AxieReptileTail NewWallGecko(Path path = null)
		{
			return new AxieReptileTail(path, 2U);
		}

		// Token: 0x06005271 RID: 21105 RVA: 0x000853A8 File Offset: 0x000835A8
		public static AxieReptileTail NewIguana(Path path = null)
		{
			return new AxieReptileTail(path, 4U);
		}

		// Token: 0x06005272 RID: 21106 RVA: 0x000853B1 File Offset: 0x000835B1
		public static AxieReptileTail NewTinyDino(Path path = null)
		{
			return new AxieReptileTail(path, 6U);
		}

		// Token: 0x06005273 RID: 21107 RVA: 0x000853BA File Offset: 0x000835BA
		public static AxieReptileTail NewSnakeJar(Path path = null)
		{
			return new AxieReptileTail(path, 8U);
		}

		// Token: 0x06005274 RID: 21108 RVA: 0x000853C3 File Offset: 0x000835C3
		public static AxieReptileTail NewGila(Path path = null)
		{
			return new AxieReptileTail(path, 10U);
		}

		// Token: 0x06005275 RID: 21109 RVA: 0x000853CD File Offset: 0x000835CD
		public static AxieReptileTail NewGrassSnake(Path path = null)
		{
			return new AxieReptileTail(path, 12U);
		}

		// Token: 0x06005276 RID: 21110 RVA: 0x000853D7 File Offset: 0x000835D7
		public static AxieReptileTail NewReptileNewTail1(Path path = null)
		{
			return new AxieReptileTail(path, 1U);
		}

		// Token: 0x140002D9 RID: 729
		// (add) Token: 0x06005277 RID: 21111 RVA: 0x000853E0 File Offset: 0x000835E0
		// (remove) Token: 0x06005278 RID: 21112 RVA: 0x00085414 File Offset: 0x00083614
		public static event EventHandler<VariantUpdateEventArgs<AxieReptileTail>> OnUpdate;

		// Token: 0x06005279 RID: 21113 RVA: 0x00085447 File Offset: 0x00083647
		public static void ClearUpdateHandlers()
		{
			AxieReptileTail.OnUpdate = null;
		}

		// Token: 0x0600527A RID: 21114 RVA: 0x0008544F File Offset: 0x0008364F
		public static AxieReptileTail Deserialize(IReader reader, Path path = null)
		{
			AxieReptileTail axieReptileTail = new AxieReptileTail(path);
			axieReptileTail.Replace(reader, false);
			return axieReptileTail;
		}

		// Token: 0x0600527B RID: 21115 RVA: 0x00085460 File Offset: 0x00083660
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

		// Token: 0x0600527C RID: 21116 RVA: 0x000854EA File Offset: 0x000836EA
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600527D RID: 21117 RVA: 0x00085500 File Offset: 0x00083700
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieReptileTail.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieReptileTail.ReptileNewTail1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieReptileTail.WallGecko.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieReptileTail.Iguana.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieReptileTail.TinyDino.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieReptileTail.SnakeJar.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieReptileTail.Gila.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieReptileTail.GrassSnake.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600527E RID: 21118 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600527F RID: 21119 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005280 RID: 21120 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005281 RID: 21121 RVA: 0x00085638 File Offset: 0x00083838
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieReptileTail> e = new VariantUpdateEventArgs<AxieReptileTail>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieReptileTail>> onUpdate = AxieReptileTail.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06005282 RID: 21122 RVA: 0x00081EB9 File Offset: 0x000800B9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewReptile(null);
		}

		// Token: 0x06005283 RID: 21123 RVA: 0x00066D89 File Offset: 0x00064F89
		public AxiePartType PartType()
		{
			return AxiePartType.NewTail(null);
		}

		// Token: 0x06005284 RID: 21124 RVA: 0x0008567D File Offset: 0x0008387D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040016CB RID: 5835
		public const uint UnknownTag = 0U;

		// Token: 0x040016CC RID: 5836
		public const uint WallGeckoTag = 2U;

		// Token: 0x040016CD RID: 5837
		public const uint IguanaTag = 4U;

		// Token: 0x040016CE RID: 5838
		public const uint TinyDinoTag = 6U;

		// Token: 0x040016CF RID: 5839
		public const uint SnakeJarTag = 8U;

		// Token: 0x040016D0 RID: 5840
		public const uint GilaTag = 10U;

		// Token: 0x040016D1 RID: 5841
		public const uint GrassSnakeTag = 12U;

		// Token: 0x040016D2 RID: 5842
		public const uint ReptileNewTail1Tag = 1U;

		// Token: 0x02000643 RID: 1603
		public sealed class Unknown : IState
		{
			// Token: 0x17000FBC RID: 4028
			// (get) Token: 0x06005285 RID: 21125 RVA: 0x00085685 File Offset: 0x00083885
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005286 RID: 21126 RVA: 0x0008568D File Offset: 0x0008388D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005287 RID: 21127 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005288 RID: 21128 RVA: 0x000856A5 File Offset: 0x000838A5
			internal static AxieReptileTail.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieReptileTail.Unknown unknown = new AxieReptileTail.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06005289 RID: 21129 RVA: 0x000856B8 File Offset: 0x000838B8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600528A RID: 21130 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600528B RID: 21131 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600528C RID: 21132 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600528D RID: 21133 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600528E RID: 21134 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600528F RID: 21135 RVA: 0x000856D0 File Offset: 0x000838D0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileTail.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileTail.Unknown> e = new FieldUpdateEventArgs<TValue, AxieReptileTail.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000644 RID: 1604
		public sealed class WallGecko : IState
		{
			// Token: 0x17000FBD RID: 4029
			// (get) Token: 0x06005290 RID: 21136 RVA: 0x000856F9 File Offset: 0x000838F9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005291 RID: 21137 RVA: 0x00085701 File Offset: 0x00083901
			internal WallGecko(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005292 RID: 21138 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005293 RID: 21139 RVA: 0x00085719 File Offset: 0x00083919
			internal static AxieReptileTail.WallGecko Deserialize(IReader reader, Path path = null)
			{
				AxieReptileTail.WallGecko wallGecko = new AxieReptileTail.WallGecko(path);
				wallGecko.Replace(reader, false);
				return wallGecko;
			}

			// Token: 0x06005294 RID: 21140 RVA: 0x0008572C File Offset: 0x0008392C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005295 RID: 21141 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005296 RID: 21142 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005297 RID: 21143 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005298 RID: 21144 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005299 RID: 21145 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600529A RID: 21146 RVA: 0x00085744 File Offset: 0x00083944
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileTail.WallGecko>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileTail.WallGecko> e = new FieldUpdateEventArgs<TValue, AxieReptileTail.WallGecko>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000645 RID: 1605
		public sealed class Iguana : IState
		{
			// Token: 0x17000FBE RID: 4030
			// (get) Token: 0x0600529B RID: 21147 RVA: 0x0008576D File Offset: 0x0008396D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600529C RID: 21148 RVA: 0x00085775 File Offset: 0x00083975
			internal Iguana(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600529D RID: 21149 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600529E RID: 21150 RVA: 0x0008578D File Offset: 0x0008398D
			internal static AxieReptileTail.Iguana Deserialize(IReader reader, Path path = null)
			{
				AxieReptileTail.Iguana iguana = new AxieReptileTail.Iguana(path);
				iguana.Replace(reader, false);
				return iguana;
			}

			// Token: 0x0600529F RID: 21151 RVA: 0x000857A0 File Offset: 0x000839A0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060052A0 RID: 21152 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060052A1 RID: 21153 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060052A2 RID: 21154 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052A3 RID: 21155 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052A4 RID: 21156 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052A5 RID: 21157 RVA: 0x000857B8 File Offset: 0x000839B8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileTail.Iguana>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileTail.Iguana> e = new FieldUpdateEventArgs<TValue, AxieReptileTail.Iguana>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000646 RID: 1606
		public sealed class TinyDino : IState
		{
			// Token: 0x17000FBF RID: 4031
			// (get) Token: 0x060052A6 RID: 21158 RVA: 0x000857E1 File Offset: 0x000839E1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060052A7 RID: 21159 RVA: 0x000857E9 File Offset: 0x000839E9
			internal TinyDino(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060052A8 RID: 21160 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060052A9 RID: 21161 RVA: 0x00085801 File Offset: 0x00083A01
			internal static AxieReptileTail.TinyDino Deserialize(IReader reader, Path path = null)
			{
				AxieReptileTail.TinyDino tinyDino = new AxieReptileTail.TinyDino(path);
				tinyDino.Replace(reader, false);
				return tinyDino;
			}

			// Token: 0x060052AA RID: 21162 RVA: 0x00085814 File Offset: 0x00083A14
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060052AB RID: 21163 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060052AC RID: 21164 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060052AD RID: 21165 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052AE RID: 21166 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052AF RID: 21167 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052B0 RID: 21168 RVA: 0x0008582C File Offset: 0x00083A2C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileTail.TinyDino>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileTail.TinyDino> e = new FieldUpdateEventArgs<TValue, AxieReptileTail.TinyDino>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000647 RID: 1607
		public sealed class SnakeJar : IState
		{
			// Token: 0x17000FC0 RID: 4032
			// (get) Token: 0x060052B1 RID: 21169 RVA: 0x00085855 File Offset: 0x00083A55
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060052B2 RID: 21170 RVA: 0x0008585D File Offset: 0x00083A5D
			internal SnakeJar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060052B3 RID: 21171 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060052B4 RID: 21172 RVA: 0x00085875 File Offset: 0x00083A75
			internal static AxieReptileTail.SnakeJar Deserialize(IReader reader, Path path = null)
			{
				AxieReptileTail.SnakeJar snakeJar = new AxieReptileTail.SnakeJar(path);
				snakeJar.Replace(reader, false);
				return snakeJar;
			}

			// Token: 0x060052B5 RID: 21173 RVA: 0x00085888 File Offset: 0x00083A88
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060052B6 RID: 21174 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060052B7 RID: 21175 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060052B8 RID: 21176 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052B9 RID: 21177 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052BA RID: 21178 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052BB RID: 21179 RVA: 0x000858A0 File Offset: 0x00083AA0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileTail.SnakeJar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileTail.SnakeJar> e = new FieldUpdateEventArgs<TValue, AxieReptileTail.SnakeJar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000648 RID: 1608
		public sealed class Gila : IState
		{
			// Token: 0x17000FC1 RID: 4033
			// (get) Token: 0x060052BC RID: 21180 RVA: 0x000858C9 File Offset: 0x00083AC9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060052BD RID: 21181 RVA: 0x000858D1 File Offset: 0x00083AD1
			internal Gila(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060052BE RID: 21182 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060052BF RID: 21183 RVA: 0x000858E9 File Offset: 0x00083AE9
			internal static AxieReptileTail.Gila Deserialize(IReader reader, Path path = null)
			{
				AxieReptileTail.Gila gila = new AxieReptileTail.Gila(path);
				gila.Replace(reader, false);
				return gila;
			}

			// Token: 0x060052C0 RID: 21184 RVA: 0x000858FC File Offset: 0x00083AFC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060052C1 RID: 21185 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060052C2 RID: 21186 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060052C3 RID: 21187 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052C4 RID: 21188 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052C5 RID: 21189 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052C6 RID: 21190 RVA: 0x00085914 File Offset: 0x00083B14
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileTail.Gila>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileTail.Gila> e = new FieldUpdateEventArgs<TValue, AxieReptileTail.Gila>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000649 RID: 1609
		public sealed class GrassSnake : IState
		{
			// Token: 0x17000FC2 RID: 4034
			// (get) Token: 0x060052C7 RID: 21191 RVA: 0x0008593D File Offset: 0x00083B3D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060052C8 RID: 21192 RVA: 0x00085945 File Offset: 0x00083B45
			internal GrassSnake(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060052C9 RID: 21193 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060052CA RID: 21194 RVA: 0x0008595D File Offset: 0x00083B5D
			internal static AxieReptileTail.GrassSnake Deserialize(IReader reader, Path path = null)
			{
				AxieReptileTail.GrassSnake grassSnake = new AxieReptileTail.GrassSnake(path);
				grassSnake.Replace(reader, false);
				return grassSnake;
			}

			// Token: 0x060052CB RID: 21195 RVA: 0x00085970 File Offset: 0x00083B70
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060052CC RID: 21196 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060052CD RID: 21197 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060052CE RID: 21198 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052CF RID: 21199 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052D0 RID: 21200 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052D1 RID: 21201 RVA: 0x00085988 File Offset: 0x00083B88
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileTail.GrassSnake>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileTail.GrassSnake> e = new FieldUpdateEventArgs<TValue, AxieReptileTail.GrassSnake>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200064A RID: 1610
		public sealed class ReptileNewTail1 : IState
		{
			// Token: 0x17000FC3 RID: 4035
			// (get) Token: 0x060052D2 RID: 21202 RVA: 0x000859B1 File Offset: 0x00083BB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060052D3 RID: 21203 RVA: 0x000859B9 File Offset: 0x00083BB9
			internal ReptileNewTail1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060052D4 RID: 21204 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060052D5 RID: 21205 RVA: 0x000859D1 File Offset: 0x00083BD1
			internal static AxieReptileTail.ReptileNewTail1 Deserialize(IReader reader, Path path = null)
			{
				AxieReptileTail.ReptileNewTail1 reptileNewTail = new AxieReptileTail.ReptileNewTail1(path);
				reptileNewTail.Replace(reader, false);
				return reptileNewTail;
			}

			// Token: 0x060052D6 RID: 21206 RVA: 0x000859E4 File Offset: 0x00083BE4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060052D7 RID: 21207 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060052D8 RID: 21208 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060052D9 RID: 21209 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052DA RID: 21210 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052DB RID: 21211 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060052DC RID: 21212 RVA: 0x000859FC File Offset: 0x00083BFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileTail.ReptileNewTail1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileTail.ReptileNewTail1> e = new FieldUpdateEventArgs<TValue, AxieReptileTail.ReptileNewTail1>(tag, newValue, oldValue, this);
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
