using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000506 RID: 1286
	public sealed class AxieBirdMouth : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06003FB9 RID: 16313 RVA: 0x0006DF9D File Offset: 0x0006C19D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06003FBA RID: 16314 RVA: 0x0006DFA5 File Offset: 0x0006C1A5
		// (set) Token: 0x06003FBB RID: 16315 RVA: 0x0006DFAD File Offset: 0x0006C1AD
		public uint Tag { get; set; }

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06003FBC RID: 16316 RVA: 0x0006DFB6 File Offset: 0x0006C1B6
		// (set) Token: 0x06003FBD RID: 16317 RVA: 0x0006DFBE File Offset: 0x0006C1BE
		public IState Variant { get; set; }

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06003FBE RID: 16318 RVA: 0x0006DFC7 File Offset: 0x0006C1C7
		[JsonIgnore]
		public AxieBirdMouth.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBirdMouth.Unknown;
			}
		}

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06003FBF RID: 16319 RVA: 0x0006DFD4 File Offset: 0x0006C1D4
		[JsonIgnore]
		public AxieBirdMouth.Doubletalk DoubletalkVariant
		{
			get
			{
				return this.Variant as AxieBirdMouth.Doubletalk;
			}
		}

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06003FC0 RID: 16320 RVA: 0x0006DFE1 File Offset: 0x0006C1E1
		[JsonIgnore]
		public AxieBirdMouth.PeaceMaker PeaceMakerVariant
		{
			get
			{
				return this.Variant as AxieBirdMouth.PeaceMaker;
			}
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06003FC1 RID: 16321 RVA: 0x0006DFEE File Offset: 0x0006C1EE
		[JsonIgnore]
		public AxieBirdMouth.HungryBird HungryBirdVariant
		{
			get
			{
				return this.Variant as AxieBirdMouth.HungryBird;
			}
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06003FC2 RID: 16322 RVA: 0x0006DFFB File Offset: 0x0006C1FB
		[JsonIgnore]
		public AxieBirdMouth.LittleOwl LittleOwlVariant
		{
			get
			{
				return this.Variant as AxieBirdMouth.LittleOwl;
			}
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06003FC3 RID: 16323 RVA: 0x0006E008 File Offset: 0x0006C208
		[JsonIgnore]
		public AxieBirdMouth.FeatherDagger FeatherDaggerVariant
		{
			get
			{
				return this.Variant as AxieBirdMouth.FeatherDagger;
			}
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x0006E015 File Offset: 0x0006C215
		public AxieBirdMouth(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x0006E020 File Offset: 0x0006C220
		public AxieBirdMouth(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBirdMouth.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBirdMouth.FeatherDagger(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBirdMouth.Doubletalk(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieBirdMouth.PeaceMaker(this.Path.GetNested(4U));
				return;
			case 8U:
				this.Variant = new AxieBirdMouth.HungryBird(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBirdMouth.LittleOwl(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxieBirdMouth.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x0006E129 File Offset: 0x0006C329
		public static AxieBirdMouth NewUnknown(Path path = null)
		{
			return new AxieBirdMouth(path, 0U);
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x0006E132 File Offset: 0x0006C332
		public static AxieBirdMouth NewDoubletalk(Path path = null)
		{
			return new AxieBirdMouth(path, 2U);
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x0006E13B File Offset: 0x0006C33B
		public static AxieBirdMouth NewPeaceMaker(Path path = null)
		{
			return new AxieBirdMouth(path, 4U);
		}

		// Token: 0x06003FC9 RID: 16329 RVA: 0x0006E144 File Offset: 0x0006C344
		public static AxieBirdMouth NewHungryBird(Path path = null)
		{
			return new AxieBirdMouth(path, 8U);
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x0006E14D File Offset: 0x0006C34D
		public static AxieBirdMouth NewLittleOwl(Path path = null)
		{
			return new AxieBirdMouth(path, 10U);
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x0006E157 File Offset: 0x0006C357
		public static AxieBirdMouth NewFeatherDagger(Path path = null)
		{
			return new AxieBirdMouth(path, 1U);
		}

		// Token: 0x1400026D RID: 621
		// (add) Token: 0x06003FCC RID: 16332 RVA: 0x0006E160 File Offset: 0x0006C360
		// (remove) Token: 0x06003FCD RID: 16333 RVA: 0x0006E194 File Offset: 0x0006C394
		public static event EventHandler<VariantUpdateEventArgs<AxieBirdMouth>> OnUpdate;

		// Token: 0x06003FCE RID: 16334 RVA: 0x0006E1C7 File Offset: 0x0006C3C7
		public static void ClearUpdateHandlers()
		{
			AxieBirdMouth.OnUpdate = null;
		}

		// Token: 0x06003FCF RID: 16335 RVA: 0x0006E1CF File Offset: 0x0006C3CF
		public static AxieBirdMouth Deserialize(IReader reader, Path path = null)
		{
			AxieBirdMouth axieBirdMouth = new AxieBirdMouth(path);
			axieBirdMouth.Replace(reader, false);
			return axieBirdMouth;
		}

		// Token: 0x06003FD0 RID: 16336 RVA: 0x0006E1E0 File Offset: 0x0006C3E0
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

		// Token: 0x06003FD1 RID: 16337 RVA: 0x0006E254 File Offset: 0x0006C454
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003FD2 RID: 16338 RVA: 0x0006E268 File Offset: 0x0006C468
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBirdMouth.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBirdMouth.FeatherDagger.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBirdMouth.Doubletalk.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBirdMouth.PeaceMaker.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBirdMouth.HungryBird.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBirdMouth.LittleOwl.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003FD3 RID: 16339 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003FD4 RID: 16340 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003FD5 RID: 16341 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003FD6 RID: 16342 RVA: 0x0006E35C File Offset: 0x0006C55C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBirdMouth> e = new VariantUpdateEventArgs<AxieBirdMouth>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBirdMouth>> onUpdate = AxieBirdMouth.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003FD7 RID: 16343 RVA: 0x0006C2ED File Offset: 0x0006A4ED
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBird(null);
		}

		// Token: 0x06003FD8 RID: 16344 RVA: 0x0006578D File Offset: 0x0006398D
		public AxiePartType PartType()
		{
			return AxiePartType.NewMouth(null);
		}

		// Token: 0x06003FD9 RID: 16345 RVA: 0x0006E3A1 File Offset: 0x0006C5A1
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400137E RID: 4990
		public const uint UnknownTag = 0U;

		// Token: 0x0400137F RID: 4991
		public const uint DoubletalkTag = 2U;

		// Token: 0x04001380 RID: 4992
		public const uint PeaceMakerTag = 4U;

		// Token: 0x04001381 RID: 4993
		public const uint HungryBirdTag = 8U;

		// Token: 0x04001382 RID: 4994
		public const uint LittleOwlTag = 10U;

		// Token: 0x04001383 RID: 4995
		public const uint FeatherDaggerTag = 1U;

		// Token: 0x02000507 RID: 1287
		public sealed class Unknown : IState
		{
			// Token: 0x17000CDA RID: 3290
			// (get) Token: 0x06003FDA RID: 16346 RVA: 0x0006E3A9 File Offset: 0x0006C5A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003FDB RID: 16347 RVA: 0x0006E3B1 File Offset: 0x0006C5B1
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003FDC RID: 16348 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003FDD RID: 16349 RVA: 0x0006E3C9 File Offset: 0x0006C5C9
			internal static AxieBirdMouth.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBirdMouth.Unknown unknown = new AxieBirdMouth.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003FDE RID: 16350 RVA: 0x0006E3DC File Offset: 0x0006C5DC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003FDF RID: 16351 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003FE0 RID: 16352 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003FE1 RID: 16353 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FE2 RID: 16354 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FE3 RID: 16355 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FE4 RID: 16356 RVA: 0x0006E3F4 File Offset: 0x0006C5F4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdMouth.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdMouth.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBirdMouth.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000508 RID: 1288
		public sealed class Doubletalk : IState
		{
			// Token: 0x17000CDB RID: 3291
			// (get) Token: 0x06003FE5 RID: 16357 RVA: 0x0006E41D File Offset: 0x0006C61D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003FE6 RID: 16358 RVA: 0x0006E425 File Offset: 0x0006C625
			internal Doubletalk(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003FE7 RID: 16359 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003FE8 RID: 16360 RVA: 0x0006E43D File Offset: 0x0006C63D
			internal static AxieBirdMouth.Doubletalk Deserialize(IReader reader, Path path = null)
			{
				AxieBirdMouth.Doubletalk doubletalk = new AxieBirdMouth.Doubletalk(path);
				doubletalk.Replace(reader, false);
				return doubletalk;
			}

			// Token: 0x06003FE9 RID: 16361 RVA: 0x0006E450 File Offset: 0x0006C650
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003FEA RID: 16362 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003FEB RID: 16363 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003FEC RID: 16364 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FED RID: 16365 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FEE RID: 16366 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FEF RID: 16367 RVA: 0x0006E468 File Offset: 0x0006C668
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdMouth.Doubletalk>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdMouth.Doubletalk> e = new FieldUpdateEventArgs<TValue, AxieBirdMouth.Doubletalk>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000509 RID: 1289
		public sealed class PeaceMaker : IState
		{
			// Token: 0x17000CDC RID: 3292
			// (get) Token: 0x06003FF0 RID: 16368 RVA: 0x0006E491 File Offset: 0x0006C691
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003FF1 RID: 16369 RVA: 0x0006E499 File Offset: 0x0006C699
			internal PeaceMaker(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003FF2 RID: 16370 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003FF3 RID: 16371 RVA: 0x0006E4B1 File Offset: 0x0006C6B1
			internal static AxieBirdMouth.PeaceMaker Deserialize(IReader reader, Path path = null)
			{
				AxieBirdMouth.PeaceMaker peaceMaker = new AxieBirdMouth.PeaceMaker(path);
				peaceMaker.Replace(reader, false);
				return peaceMaker;
			}

			// Token: 0x06003FF4 RID: 16372 RVA: 0x0006E4C4 File Offset: 0x0006C6C4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003FF5 RID: 16373 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003FF6 RID: 16374 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003FF7 RID: 16375 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FF8 RID: 16376 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FF9 RID: 16377 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FFA RID: 16378 RVA: 0x0006E4DC File Offset: 0x0006C6DC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdMouth.PeaceMaker>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdMouth.PeaceMaker> e = new FieldUpdateEventArgs<TValue, AxieBirdMouth.PeaceMaker>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200050A RID: 1290
		public sealed class HungryBird : IState
		{
			// Token: 0x17000CDD RID: 3293
			// (get) Token: 0x06003FFB RID: 16379 RVA: 0x0006E505 File Offset: 0x0006C705
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003FFC RID: 16380 RVA: 0x0006E50D File Offset: 0x0006C70D
			internal HungryBird(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003FFD RID: 16381 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003FFE RID: 16382 RVA: 0x0006E525 File Offset: 0x0006C725
			internal static AxieBirdMouth.HungryBird Deserialize(IReader reader, Path path = null)
			{
				AxieBirdMouth.HungryBird hungryBird = new AxieBirdMouth.HungryBird(path);
				hungryBird.Replace(reader, false);
				return hungryBird;
			}

			// Token: 0x06003FFF RID: 16383 RVA: 0x0006E538 File Offset: 0x0006C738
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004000 RID: 16384 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004001 RID: 16385 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004002 RID: 16386 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004003 RID: 16387 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004004 RID: 16388 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004005 RID: 16389 RVA: 0x0006E550 File Offset: 0x0006C750
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdMouth.HungryBird>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdMouth.HungryBird> e = new FieldUpdateEventArgs<TValue, AxieBirdMouth.HungryBird>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200050B RID: 1291
		public sealed class LittleOwl : IState
		{
			// Token: 0x17000CDE RID: 3294
			// (get) Token: 0x06004006 RID: 16390 RVA: 0x0006E579 File Offset: 0x0006C779
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004007 RID: 16391 RVA: 0x0006E581 File Offset: 0x0006C781
			internal LittleOwl(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004008 RID: 16392 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004009 RID: 16393 RVA: 0x0006E599 File Offset: 0x0006C799
			internal static AxieBirdMouth.LittleOwl Deserialize(IReader reader, Path path = null)
			{
				AxieBirdMouth.LittleOwl littleOwl = new AxieBirdMouth.LittleOwl(path);
				littleOwl.Replace(reader, false);
				return littleOwl;
			}

			// Token: 0x0600400A RID: 16394 RVA: 0x0006E5AC File Offset: 0x0006C7AC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600400B RID: 16395 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600400C RID: 16396 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600400D RID: 16397 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600400E RID: 16398 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600400F RID: 16399 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004010 RID: 16400 RVA: 0x0006E5C4 File Offset: 0x0006C7C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdMouth.LittleOwl>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdMouth.LittleOwl> e = new FieldUpdateEventArgs<TValue, AxieBirdMouth.LittleOwl>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200050C RID: 1292
		public sealed class FeatherDagger : IState
		{
			// Token: 0x17000CDF RID: 3295
			// (get) Token: 0x06004011 RID: 16401 RVA: 0x0006E5ED File Offset: 0x0006C7ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004012 RID: 16402 RVA: 0x0006E5F5 File Offset: 0x0006C7F5
			internal FeatherDagger(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004013 RID: 16403 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004014 RID: 16404 RVA: 0x0006E60D File Offset: 0x0006C80D
			internal static AxieBirdMouth.FeatherDagger Deserialize(IReader reader, Path path = null)
			{
				AxieBirdMouth.FeatherDagger featherDagger = new AxieBirdMouth.FeatherDagger(path);
				featherDagger.Replace(reader, false);
				return featherDagger;
			}

			// Token: 0x06004015 RID: 16405 RVA: 0x0006E620 File Offset: 0x0006C820
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004016 RID: 16406 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004017 RID: 16407 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004018 RID: 16408 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004019 RID: 16409 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600401A RID: 16410 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600401B RID: 16411 RVA: 0x0006E638 File Offset: 0x0006C838
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdMouth.FeatherDagger>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdMouth.FeatherDagger> e = new FieldUpdateEventArgs<TValue, AxieBirdMouth.FeatherDagger>(tag, newValue, oldValue, this);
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
