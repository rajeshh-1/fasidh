using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200047E RID: 1150
	public sealed class AxieAquaticMouth : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06003823 RID: 14371 RVA: 0x00065389 File Offset: 0x00063589
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06003824 RID: 14372 RVA: 0x00065391 File Offset: 0x00063591
		// (set) Token: 0x06003825 RID: 14373 RVA: 0x00065399 File Offset: 0x00063599
		public uint Tag { get; set; }

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06003826 RID: 14374 RVA: 0x000653A2 File Offset: 0x000635A2
		// (set) Token: 0x06003827 RID: 14375 RVA: 0x000653AA File Offset: 0x000635AA
		public IState Variant { get; set; }

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06003828 RID: 14376 RVA: 0x000653B3 File Offset: 0x000635B3
		[JsonIgnore]
		public AxieAquaticMouth.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieAquaticMouth.Unknown;
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06003829 RID: 14377 RVA: 0x000653C0 File Offset: 0x000635C0
		[JsonIgnore]
		public AxieAquaticMouth.Lam LamVariant
		{
			get
			{
				return this.Variant as AxieAquaticMouth.Lam;
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x0600382A RID: 14378 RVA: 0x000653CD File Offset: 0x000635CD
		[JsonIgnore]
		public AxieAquaticMouth.Catfish CatfishVariant
		{
			get
			{
				return this.Variant as AxieAquaticMouth.Catfish;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x0600382B RID: 14379 RVA: 0x000653DA File Offset: 0x000635DA
		[JsonIgnore]
		public AxieAquaticMouth.RiskyFish RiskyFishVariant
		{
			get
			{
				return this.Variant as AxieAquaticMouth.RiskyFish;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x0600382C RID: 14380 RVA: 0x000653E7 File Offset: 0x000635E7
		[JsonIgnore]
		public AxieAquaticMouth.Piranha PiranhaVariant
		{
			get
			{
				return this.Variant as AxieAquaticMouth.Piranha;
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x0600382D RID: 14381 RVA: 0x000653F4 File Offset: 0x000635F4
		[JsonIgnore]
		public AxieAquaticMouth.Ranchu RanchuVariant
		{
			get
			{
				return this.Variant as AxieAquaticMouth.Ranchu;
			}
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x00065401 File Offset: 0x00063601
		public AxieAquaticMouth(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x0006540C File Offset: 0x0006360C
		public AxieAquaticMouth(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieAquaticMouth.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieAquaticMouth.Ranchu(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieAquaticMouth.Lam(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieAquaticMouth.Catfish(this.Path.GetNested(4U));
				return;
			case 8U:
				this.Variant = new AxieAquaticMouth.RiskyFish(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieAquaticMouth.Piranha(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxieAquaticMouth.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x00065515 File Offset: 0x00063715
		public static AxieAquaticMouth NewUnknown(Path path = null)
		{
			return new AxieAquaticMouth(path, 0U);
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x0006551E File Offset: 0x0006371E
		public static AxieAquaticMouth NewLam(Path path = null)
		{
			return new AxieAquaticMouth(path, 2U);
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x00065527 File Offset: 0x00063727
		public static AxieAquaticMouth NewCatfish(Path path = null)
		{
			return new AxieAquaticMouth(path, 4U);
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x00065530 File Offset: 0x00063730
		public static AxieAquaticMouth NewRiskyFish(Path path = null)
		{
			return new AxieAquaticMouth(path, 8U);
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x00065539 File Offset: 0x00063739
		public static AxieAquaticMouth NewPiranha(Path path = null)
		{
			return new AxieAquaticMouth(path, 10U);
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x00065543 File Offset: 0x00063743
		public static AxieAquaticMouth NewRanchu(Path path = null)
		{
			return new AxieAquaticMouth(path, 1U);
		}

		// Token: 0x14000253 RID: 595
		// (add) Token: 0x06003836 RID: 14390 RVA: 0x0006554C File Offset: 0x0006374C
		// (remove) Token: 0x06003837 RID: 14391 RVA: 0x00065580 File Offset: 0x00063780
		public static event EventHandler<VariantUpdateEventArgs<AxieAquaticMouth>> OnUpdate;

		// Token: 0x06003838 RID: 14392 RVA: 0x000655B3 File Offset: 0x000637B3
		public static void ClearUpdateHandlers()
		{
			AxieAquaticMouth.OnUpdate = null;
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x000655BB File Offset: 0x000637BB
		public static AxieAquaticMouth Deserialize(IReader reader, Path path = null)
		{
			AxieAquaticMouth axieAquaticMouth = new AxieAquaticMouth(path);
			axieAquaticMouth.Replace(reader, false);
			return axieAquaticMouth;
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x000655CC File Offset: 0x000637CC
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

		// Token: 0x0600383B RID: 14395 RVA: 0x00065640 File Offset: 0x00063840
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x00065654 File Offset: 0x00063854
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieAquaticMouth.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieAquaticMouth.Ranchu.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieAquaticMouth.Lam.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieAquaticMouth.Catfish.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieAquaticMouth.RiskyFish.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieAquaticMouth.Piranha.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x00065748 File Offset: 0x00063948
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieAquaticMouth> e = new VariantUpdateEventArgs<AxieAquaticMouth>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieAquaticMouth>> onUpdate = AxieAquaticMouth.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x00063635 File Offset: 0x00061835
		public CharacterClass PartClass()
		{
			return CharacterClass.NewAquatic(null);
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x0006578D File Offset: 0x0006398D
		public AxiePartType PartType()
		{
			return AxiePartType.NewMouth(null);
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x00065795 File Offset: 0x00063995
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400123A RID: 4666
		public const uint UnknownTag = 0U;

		// Token: 0x0400123B RID: 4667
		public const uint LamTag = 2U;

		// Token: 0x0400123C RID: 4668
		public const uint CatfishTag = 4U;

		// Token: 0x0400123D RID: 4669
		public const uint RiskyFishTag = 8U;

		// Token: 0x0400123E RID: 4670
		public const uint PiranhaTag = 10U;

		// Token: 0x0400123F RID: 4671
		public const uint RanchuTag = 1U;

		// Token: 0x0200047F RID: 1151
		public sealed class Unknown : IState
		{
			// Token: 0x17000BB0 RID: 2992
			// (get) Token: 0x06003844 RID: 14404 RVA: 0x0006579D File Offset: 0x0006399D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003845 RID: 14405 RVA: 0x000657A5 File Offset: 0x000639A5
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003846 RID: 14406 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003847 RID: 14407 RVA: 0x000657BD File Offset: 0x000639BD
			internal static AxieAquaticMouth.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticMouth.Unknown unknown = new AxieAquaticMouth.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003848 RID: 14408 RVA: 0x000657D0 File Offset: 0x000639D0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003849 RID: 14409 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600384A RID: 14410 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600384B RID: 14411 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600384C RID: 14412 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600384D RID: 14413 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600384E RID: 14414 RVA: 0x000657E8 File Offset: 0x000639E8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticMouth.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticMouth.Unknown> e = new FieldUpdateEventArgs<TValue, AxieAquaticMouth.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000480 RID: 1152
		public sealed class Lam : IState
		{
			// Token: 0x17000BB1 RID: 2993
			// (get) Token: 0x0600384F RID: 14415 RVA: 0x00065811 File Offset: 0x00063A11
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003850 RID: 14416 RVA: 0x00065819 File Offset: 0x00063A19
			internal Lam(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003851 RID: 14417 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003852 RID: 14418 RVA: 0x00065831 File Offset: 0x00063A31
			internal static AxieAquaticMouth.Lam Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticMouth.Lam lam = new AxieAquaticMouth.Lam(path);
				lam.Replace(reader, false);
				return lam;
			}

			// Token: 0x06003853 RID: 14419 RVA: 0x00065844 File Offset: 0x00063A44
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003854 RID: 14420 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003855 RID: 14421 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003856 RID: 14422 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003857 RID: 14423 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003858 RID: 14424 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003859 RID: 14425 RVA: 0x0006585C File Offset: 0x00063A5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticMouth.Lam>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticMouth.Lam> e = new FieldUpdateEventArgs<TValue, AxieAquaticMouth.Lam>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000481 RID: 1153
		public sealed class Catfish : IState
		{
			// Token: 0x17000BB2 RID: 2994
			// (get) Token: 0x0600385A RID: 14426 RVA: 0x00065885 File Offset: 0x00063A85
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600385B RID: 14427 RVA: 0x0006588D File Offset: 0x00063A8D
			internal Catfish(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600385C RID: 14428 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600385D RID: 14429 RVA: 0x000658A5 File Offset: 0x00063AA5
			internal static AxieAquaticMouth.Catfish Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticMouth.Catfish catfish = new AxieAquaticMouth.Catfish(path);
				catfish.Replace(reader, false);
				return catfish;
			}

			// Token: 0x0600385E RID: 14430 RVA: 0x000658B8 File Offset: 0x00063AB8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600385F RID: 14431 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003860 RID: 14432 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003861 RID: 14433 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003862 RID: 14434 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003863 RID: 14435 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003864 RID: 14436 RVA: 0x000658D0 File Offset: 0x00063AD0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticMouth.Catfish>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticMouth.Catfish> e = new FieldUpdateEventArgs<TValue, AxieAquaticMouth.Catfish>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000482 RID: 1154
		public sealed class RiskyFish : IState
		{
			// Token: 0x17000BB3 RID: 2995
			// (get) Token: 0x06003865 RID: 14437 RVA: 0x000658F9 File Offset: 0x00063AF9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003866 RID: 14438 RVA: 0x00065901 File Offset: 0x00063B01
			internal RiskyFish(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003867 RID: 14439 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003868 RID: 14440 RVA: 0x00065919 File Offset: 0x00063B19
			internal static AxieAquaticMouth.RiskyFish Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticMouth.RiskyFish riskyFish = new AxieAquaticMouth.RiskyFish(path);
				riskyFish.Replace(reader, false);
				return riskyFish;
			}

			// Token: 0x06003869 RID: 14441 RVA: 0x0006592C File Offset: 0x00063B2C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600386A RID: 14442 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600386B RID: 14443 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600386C RID: 14444 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600386D RID: 14445 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600386E RID: 14446 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600386F RID: 14447 RVA: 0x00065944 File Offset: 0x00063B44
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticMouth.RiskyFish>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticMouth.RiskyFish> e = new FieldUpdateEventArgs<TValue, AxieAquaticMouth.RiskyFish>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000483 RID: 1155
		public sealed class Piranha : IState
		{
			// Token: 0x17000BB4 RID: 2996
			// (get) Token: 0x06003870 RID: 14448 RVA: 0x0006596D File Offset: 0x00063B6D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003871 RID: 14449 RVA: 0x00065975 File Offset: 0x00063B75
			internal Piranha(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003872 RID: 14450 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003873 RID: 14451 RVA: 0x0006598D File Offset: 0x00063B8D
			internal static AxieAquaticMouth.Piranha Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticMouth.Piranha piranha = new AxieAquaticMouth.Piranha(path);
				piranha.Replace(reader, false);
				return piranha;
			}

			// Token: 0x06003874 RID: 14452 RVA: 0x000659A0 File Offset: 0x00063BA0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003875 RID: 14453 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003876 RID: 14454 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003877 RID: 14455 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003878 RID: 14456 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003879 RID: 14457 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600387A RID: 14458 RVA: 0x000659B8 File Offset: 0x00063BB8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticMouth.Piranha>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticMouth.Piranha> e = new FieldUpdateEventArgs<TValue, AxieAquaticMouth.Piranha>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000484 RID: 1156
		public sealed class Ranchu : IState
		{
			// Token: 0x17000BB5 RID: 2997
			// (get) Token: 0x0600387B RID: 14459 RVA: 0x000659E1 File Offset: 0x00063BE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600387C RID: 14460 RVA: 0x000659E9 File Offset: 0x00063BE9
			internal Ranchu(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600387D RID: 14461 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600387E RID: 14462 RVA: 0x00065A01 File Offset: 0x00063C01
			internal static AxieAquaticMouth.Ranchu Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticMouth.Ranchu ranchu = new AxieAquaticMouth.Ranchu(path);
				ranchu.Replace(reader, false);
				return ranchu;
			}

			// Token: 0x0600387F RID: 14463 RVA: 0x00065A14 File Offset: 0x00063C14
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003880 RID: 14464 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003881 RID: 14465 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003882 RID: 14466 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003883 RID: 14467 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003884 RID: 14468 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003885 RID: 14469 RVA: 0x00065A2C File Offset: 0x00063C2C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticMouth.Ranchu>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticMouth.Ranchu> e = new FieldUpdateEventArgs<TValue, AxieAquaticMouth.Ranchu>(tag, newValue, oldValue, this);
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
