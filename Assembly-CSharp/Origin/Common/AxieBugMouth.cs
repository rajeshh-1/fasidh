using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000541 RID: 1345
	public sealed class AxieBugMouth : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06004322 RID: 17186 RVA: 0x000723FD File Offset: 0x000705FD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06004323 RID: 17187 RVA: 0x00072405 File Offset: 0x00070605
		// (set) Token: 0x06004324 RID: 17188 RVA: 0x0007240D File Offset: 0x0007060D
		public uint Tag { get; set; }

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06004325 RID: 17189 RVA: 0x00072416 File Offset: 0x00070616
		// (set) Token: 0x06004326 RID: 17190 RVA: 0x0007241E File Offset: 0x0007061E
		public IState Variant { get; set; }

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06004327 RID: 17191 RVA: 0x00072427 File Offset: 0x00070627
		[JsonIgnore]
		public AxieBugMouth.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBugMouth.Unknown;
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06004328 RID: 17192 RVA: 0x00072434 File Offset: 0x00070634
		[JsonIgnore]
		public AxieBugMouth.Mosquito MosquitoVariant
		{
			get
			{
				return this.Variant as AxieBugMouth.Mosquito;
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06004329 RID: 17193 RVA: 0x00072441 File Offset: 0x00070641
		[JsonIgnore]
		public AxieBugMouth.Pincer PincerVariant
		{
			get
			{
				return this.Variant as AxieBugMouth.Pincer;
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x0600432A RID: 17194 RVA: 0x0007244E File Offset: 0x0007064E
		[JsonIgnore]
		public AxieBugMouth.CuteBunny CuteBunnyVariant
		{
			get
			{
				return this.Variant as AxieBugMouth.CuteBunny;
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x0600432B RID: 17195 RVA: 0x0007245B File Offset: 0x0007065B
		[JsonIgnore]
		public AxieBugMouth.SquareTeeth SquareTeethVariant
		{
			get
			{
				return this.Variant as AxieBugMouth.SquareTeeth;
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x0600432C RID: 17196 RVA: 0x00072468 File Offset: 0x00070668
		[JsonIgnore]
		public AxieBugMouth.NoseDrill NoseDrillVariant
		{
			get
			{
				return this.Variant as AxieBugMouth.NoseDrill;
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x0600432D RID: 17197 RVA: 0x00072475 File Offset: 0x00070675
		[JsonIgnore]
		public AxieBugMouth.Maggot MaggotVariant
		{
			get
			{
				return this.Variant as AxieBugMouth.Maggot;
			}
		}

		// Token: 0x0600432E RID: 17198 RVA: 0x00072482 File Offset: 0x00070682
		public AxieBugMouth(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600432F RID: 17199 RVA: 0x0007248C File Offset: 0x0007068C
		public AxieBugMouth(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBugMouth.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBugMouth.NoseDrill(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBugMouth.Mosquito(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBugMouth.Maggot(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBugMouth.Pincer(this.Path.GetNested(4U));
				return;
			case 8U:
				this.Variant = new AxieBugMouth.CuteBunny(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBugMouth.SquareTeeth(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxieBugMouth.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004330 RID: 17200 RVA: 0x000725AD File Offset: 0x000707AD
		public static AxieBugMouth NewUnknown(Path path = null)
		{
			return new AxieBugMouth(path, 0U);
		}

		// Token: 0x06004331 RID: 17201 RVA: 0x000725B6 File Offset: 0x000707B6
		public static AxieBugMouth NewMosquito(Path path = null)
		{
			return new AxieBugMouth(path, 2U);
		}

		// Token: 0x06004332 RID: 17202 RVA: 0x000725BF File Offset: 0x000707BF
		public static AxieBugMouth NewPincer(Path path = null)
		{
			return new AxieBugMouth(path, 4U);
		}

		// Token: 0x06004333 RID: 17203 RVA: 0x000725C8 File Offset: 0x000707C8
		public static AxieBugMouth NewCuteBunny(Path path = null)
		{
			return new AxieBugMouth(path, 8U);
		}

		// Token: 0x06004334 RID: 17204 RVA: 0x000725D1 File Offset: 0x000707D1
		public static AxieBugMouth NewSquareTeeth(Path path = null)
		{
			return new AxieBugMouth(path, 10U);
		}

		// Token: 0x06004335 RID: 17205 RVA: 0x000725DB File Offset: 0x000707DB
		public static AxieBugMouth NewNoseDrill(Path path = null)
		{
			return new AxieBugMouth(path, 1U);
		}

		// Token: 0x06004336 RID: 17206 RVA: 0x000725E4 File Offset: 0x000707E4
		public static AxieBugMouth NewMaggot(Path path = null)
		{
			return new AxieBugMouth(path, 3U);
		}

		// Token: 0x14000280 RID: 640
		// (add) Token: 0x06004337 RID: 17207 RVA: 0x000725F0 File Offset: 0x000707F0
		// (remove) Token: 0x06004338 RID: 17208 RVA: 0x00072624 File Offset: 0x00070824
		public static event EventHandler<VariantUpdateEventArgs<AxieBugMouth>> OnUpdate;

		// Token: 0x06004339 RID: 17209 RVA: 0x00072657 File Offset: 0x00070857
		public static void ClearUpdateHandlers()
		{
			AxieBugMouth.OnUpdate = null;
		}

		// Token: 0x0600433A RID: 17210 RVA: 0x0007265F File Offset: 0x0007085F
		public static AxieBugMouth Deserialize(IReader reader, Path path = null)
		{
			AxieBugMouth axieBugMouth = new AxieBugMouth(path);
			axieBugMouth.Replace(reader, false);
			return axieBugMouth;
		}

		// Token: 0x0600433B RID: 17211 RVA: 0x00072670 File Offset: 0x00070870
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
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x0600433C RID: 17212 RVA: 0x000726EB File Offset: 0x000708EB
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600433D RID: 17213 RVA: 0x00072700 File Offset: 0x00070900
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBugMouth.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBugMouth.NoseDrill.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBugMouth.Mosquito.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBugMouth.Maggot.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBugMouth.Pincer.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBugMouth.CuteBunny.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBugMouth.SquareTeeth.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600433E RID: 17214 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600433F RID: 17215 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004341 RID: 17217 RVA: 0x00072810 File Offset: 0x00070A10
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBugMouth> e = new VariantUpdateEventArgs<AxieBugMouth>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBugMouth>> onUpdate = AxieBugMouth.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004342 RID: 17218 RVA: 0x0007085D File Offset: 0x0006EA5D
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBug(null);
		}

		// Token: 0x06004343 RID: 17219 RVA: 0x0006578D File Offset: 0x0006398D
		public AxiePartType PartType()
		{
			return AxiePartType.NewMouth(null);
		}

		// Token: 0x06004344 RID: 17220 RVA: 0x00072855 File Offset: 0x00070A55
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001419 RID: 5145
		public const uint UnknownTag = 0U;

		// Token: 0x0400141A RID: 5146
		public const uint MosquitoTag = 2U;

		// Token: 0x0400141B RID: 5147
		public const uint PincerTag = 4U;

		// Token: 0x0400141C RID: 5148
		public const uint CuteBunnyTag = 8U;

		// Token: 0x0400141D RID: 5149
		public const uint SquareTeethTag = 10U;

		// Token: 0x0400141E RID: 5150
		public const uint NoseDrillTag = 1U;

		// Token: 0x0400141F RID: 5151
		public const uint MaggotTag = 3U;

		// Token: 0x02000542 RID: 1346
		public sealed class Unknown : IState
		{
			// Token: 0x17000D61 RID: 3425
			// (get) Token: 0x06004345 RID: 17221 RVA: 0x0007285D File Offset: 0x00070A5D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004346 RID: 17222 RVA: 0x00072865 File Offset: 0x00070A65
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004347 RID: 17223 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004348 RID: 17224 RVA: 0x0007287D File Offset: 0x00070A7D
			internal static AxieBugMouth.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBugMouth.Unknown unknown = new AxieBugMouth.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004349 RID: 17225 RVA: 0x00072890 File Offset: 0x00070A90
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600434A RID: 17226 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600434B RID: 17227 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600434C RID: 17228 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600434D RID: 17229 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600434E RID: 17230 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600434F RID: 17231 RVA: 0x000728A8 File Offset: 0x00070AA8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugMouth.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugMouth.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBugMouth.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000543 RID: 1347
		public sealed class Mosquito : IState
		{
			// Token: 0x17000D62 RID: 3426
			// (get) Token: 0x06004350 RID: 17232 RVA: 0x000728D1 File Offset: 0x00070AD1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004351 RID: 17233 RVA: 0x000728D9 File Offset: 0x00070AD9
			internal Mosquito(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004352 RID: 17234 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004353 RID: 17235 RVA: 0x000728F1 File Offset: 0x00070AF1
			internal static AxieBugMouth.Mosquito Deserialize(IReader reader, Path path = null)
			{
				AxieBugMouth.Mosquito mosquito = new AxieBugMouth.Mosquito(path);
				mosquito.Replace(reader, false);
				return mosquito;
			}

			// Token: 0x06004354 RID: 17236 RVA: 0x00072904 File Offset: 0x00070B04
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004355 RID: 17237 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004356 RID: 17238 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004357 RID: 17239 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004358 RID: 17240 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004359 RID: 17241 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600435A RID: 17242 RVA: 0x0007291C File Offset: 0x00070B1C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugMouth.Mosquito>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugMouth.Mosquito> e = new FieldUpdateEventArgs<TValue, AxieBugMouth.Mosquito>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000544 RID: 1348
		public sealed class Pincer : IState
		{
			// Token: 0x17000D63 RID: 3427
			// (get) Token: 0x0600435B RID: 17243 RVA: 0x00072945 File Offset: 0x00070B45
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600435C RID: 17244 RVA: 0x0007294D File Offset: 0x00070B4D
			internal Pincer(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600435D RID: 17245 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600435E RID: 17246 RVA: 0x00072965 File Offset: 0x00070B65
			internal static AxieBugMouth.Pincer Deserialize(IReader reader, Path path = null)
			{
				AxieBugMouth.Pincer pincer = new AxieBugMouth.Pincer(path);
				pincer.Replace(reader, false);
				return pincer;
			}

			// Token: 0x0600435F RID: 17247 RVA: 0x00072978 File Offset: 0x00070B78
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004360 RID: 17248 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004361 RID: 17249 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004362 RID: 17250 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004363 RID: 17251 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004364 RID: 17252 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004365 RID: 17253 RVA: 0x00072990 File Offset: 0x00070B90
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugMouth.Pincer>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugMouth.Pincer> e = new FieldUpdateEventArgs<TValue, AxieBugMouth.Pincer>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000545 RID: 1349
		public sealed class CuteBunny : IState
		{
			// Token: 0x17000D64 RID: 3428
			// (get) Token: 0x06004366 RID: 17254 RVA: 0x000729B9 File Offset: 0x00070BB9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004367 RID: 17255 RVA: 0x000729C1 File Offset: 0x00070BC1
			internal CuteBunny(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004368 RID: 17256 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004369 RID: 17257 RVA: 0x000729D9 File Offset: 0x00070BD9
			internal static AxieBugMouth.CuteBunny Deserialize(IReader reader, Path path = null)
			{
				AxieBugMouth.CuteBunny cuteBunny = new AxieBugMouth.CuteBunny(path);
				cuteBunny.Replace(reader, false);
				return cuteBunny;
			}

			// Token: 0x0600436A RID: 17258 RVA: 0x000729EC File Offset: 0x00070BEC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600436B RID: 17259 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600436C RID: 17260 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600436D RID: 17261 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600436E RID: 17262 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600436F RID: 17263 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004370 RID: 17264 RVA: 0x00072A04 File Offset: 0x00070C04
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugMouth.CuteBunny>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugMouth.CuteBunny> e = new FieldUpdateEventArgs<TValue, AxieBugMouth.CuteBunny>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000546 RID: 1350
		public sealed class SquareTeeth : IState
		{
			// Token: 0x17000D65 RID: 3429
			// (get) Token: 0x06004371 RID: 17265 RVA: 0x00072A2D File Offset: 0x00070C2D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004372 RID: 17266 RVA: 0x00072A35 File Offset: 0x00070C35
			internal SquareTeeth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004373 RID: 17267 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004374 RID: 17268 RVA: 0x00072A4D File Offset: 0x00070C4D
			internal static AxieBugMouth.SquareTeeth Deserialize(IReader reader, Path path = null)
			{
				AxieBugMouth.SquareTeeth squareTeeth = new AxieBugMouth.SquareTeeth(path);
				squareTeeth.Replace(reader, false);
				return squareTeeth;
			}

			// Token: 0x06004375 RID: 17269 RVA: 0x00072A60 File Offset: 0x00070C60
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004376 RID: 17270 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004377 RID: 17271 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004378 RID: 17272 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004379 RID: 17273 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600437A RID: 17274 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600437B RID: 17275 RVA: 0x00072A78 File Offset: 0x00070C78
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugMouth.SquareTeeth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugMouth.SquareTeeth> e = new FieldUpdateEventArgs<TValue, AxieBugMouth.SquareTeeth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000547 RID: 1351
		public sealed class NoseDrill : IState
		{
			// Token: 0x17000D66 RID: 3430
			// (get) Token: 0x0600437C RID: 17276 RVA: 0x00072AA1 File Offset: 0x00070CA1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600437D RID: 17277 RVA: 0x00072AA9 File Offset: 0x00070CA9
			internal NoseDrill(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600437E RID: 17278 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600437F RID: 17279 RVA: 0x00072AC1 File Offset: 0x00070CC1
			internal static AxieBugMouth.NoseDrill Deserialize(IReader reader, Path path = null)
			{
				AxieBugMouth.NoseDrill noseDrill = new AxieBugMouth.NoseDrill(path);
				noseDrill.Replace(reader, false);
				return noseDrill;
			}

			// Token: 0x06004380 RID: 17280 RVA: 0x00072AD4 File Offset: 0x00070CD4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004381 RID: 17281 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004382 RID: 17282 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004383 RID: 17283 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004384 RID: 17284 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004385 RID: 17285 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004386 RID: 17286 RVA: 0x00072AEC File Offset: 0x00070CEC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugMouth.NoseDrill>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugMouth.NoseDrill> e = new FieldUpdateEventArgs<TValue, AxieBugMouth.NoseDrill>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000548 RID: 1352
		public sealed class Maggot : IState
		{
			// Token: 0x17000D67 RID: 3431
			// (get) Token: 0x06004387 RID: 17287 RVA: 0x00072B15 File Offset: 0x00070D15
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004388 RID: 17288 RVA: 0x00072B1D File Offset: 0x00070D1D
			internal Maggot(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004389 RID: 17289 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600438A RID: 17290 RVA: 0x00072B35 File Offset: 0x00070D35
			internal static AxieBugMouth.Maggot Deserialize(IReader reader, Path path = null)
			{
				AxieBugMouth.Maggot maggot = new AxieBugMouth.Maggot(path);
				maggot.Replace(reader, false);
				return maggot;
			}

			// Token: 0x0600438B RID: 17291 RVA: 0x00072B48 File Offset: 0x00070D48
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600438C RID: 17292 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600438D RID: 17293 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600438E RID: 17294 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600438F RID: 17295 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004390 RID: 17296 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004391 RID: 17297 RVA: 0x00072B60 File Offset: 0x00070D60
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugMouth.Maggot>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugMouth.Maggot> e = new FieldUpdateEventArgs<TValue, AxieBugMouth.Maggot>(tag, newValue, oldValue, this);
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
