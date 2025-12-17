using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200060E RID: 1550
	public sealed class AxieReptileBack : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06004F6D RID: 20333 RVA: 0x000819A1 File Offset: 0x0007FBA1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06004F6E RID: 20334 RVA: 0x000819A9 File Offset: 0x0007FBA9
		// (set) Token: 0x06004F6F RID: 20335 RVA: 0x000819B1 File Offset: 0x0007FBB1
		public uint Tag { get; set; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06004F70 RID: 20336 RVA: 0x000819BA File Offset: 0x0007FBBA
		// (set) Token: 0x06004F71 RID: 20337 RVA: 0x000819C2 File Offset: 0x0007FBC2
		public IState Variant { get; set; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06004F72 RID: 20338 RVA: 0x000819CB File Offset: 0x0007FBCB
		[JsonIgnore]
		public AxieReptileBack.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieReptileBack.Unknown;
			}
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06004F73 RID: 20339 RVA: 0x000819D8 File Offset: 0x0007FBD8
		[JsonIgnore]
		public AxieReptileBack.BoneSail BoneSailVariant
		{
			get
			{
				return this.Variant as AxieReptileBack.BoneSail;
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06004F74 RID: 20340 RVA: 0x000819E5 File Offset: 0x0007FBE5
		[JsonIgnore]
		public AxieReptileBack.TriSpikes TriSpikesVariant
		{
			get
			{
				return this.Variant as AxieReptileBack.TriSpikes;
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06004F75 RID: 20341 RVA: 0x000819F2 File Offset: 0x0007FBF2
		[JsonIgnore]
		public AxieReptileBack.GreenThorns GreenThornsVariant
		{
			get
			{
				return this.Variant as AxieReptileBack.GreenThorns;
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06004F76 RID: 20342 RVA: 0x000819FF File Offset: 0x0007FBFF
		[JsonIgnore]
		public AxieReptileBack.IndianStar IndianStarVariant
		{
			get
			{
				return this.Variant as AxieReptileBack.IndianStar;
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06004F77 RID: 20343 RVA: 0x00081A0C File Offset: 0x0007FC0C
		[JsonIgnore]
		public AxieReptileBack.RedEar RedEarVariant
		{
			get
			{
				return this.Variant as AxieReptileBack.RedEar;
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06004F78 RID: 20344 RVA: 0x00081A19 File Offset: 0x0007FC19
		[JsonIgnore]
		public AxieReptileBack.Croc CrocVariant
		{
			get
			{
				return this.Variant as AxieReptileBack.Croc;
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06004F79 RID: 20345 RVA: 0x00081A26 File Offset: 0x0007FC26
		[JsonIgnore]
		public AxieReptileBack.ReptileNewBack1 ReptileNewBack1Variant
		{
			get
			{
				return this.Variant as AxieReptileBack.ReptileNewBack1;
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06004F7A RID: 20346 RVA: 0x00081A33 File Offset: 0x0007FC33
		[JsonIgnore]
		public AxieReptileBack.TinyDino TinyDinoVariant
		{
			get
			{
				return this.Variant as AxieReptileBack.TinyDino;
			}
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x00081A40 File Offset: 0x0007FC40
		public AxieReptileBack(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x00081A4C File Offset: 0x0007FC4C
		public AxieReptileBack(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieReptileBack.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieReptileBack.ReptileNewBack1(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieReptileBack.BoneSail(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieReptileBack.TinyDino(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieReptileBack.TriSpikes(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieReptileBack.GreenThorns(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieReptileBack.IndianStar(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieReptileBack.RedEar(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieReptileBack.Croc(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieReptileBack.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x00081BA6 File Offset: 0x0007FDA6
		public static AxieReptileBack NewUnknown(Path path = null)
		{
			return new AxieReptileBack(path, 0U);
		}

		// Token: 0x06004F7E RID: 20350 RVA: 0x00081BAF File Offset: 0x0007FDAF
		public static AxieReptileBack NewBoneSail(Path path = null)
		{
			return new AxieReptileBack(path, 2U);
		}

		// Token: 0x06004F7F RID: 20351 RVA: 0x00081BB8 File Offset: 0x0007FDB8
		public static AxieReptileBack NewTriSpikes(Path path = null)
		{
			return new AxieReptileBack(path, 4U);
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x00081BC1 File Offset: 0x0007FDC1
		public static AxieReptileBack NewGreenThorns(Path path = null)
		{
			return new AxieReptileBack(path, 6U);
		}

		// Token: 0x06004F81 RID: 20353 RVA: 0x00081BCA File Offset: 0x0007FDCA
		public static AxieReptileBack NewIndianStar(Path path = null)
		{
			return new AxieReptileBack(path, 8U);
		}

		// Token: 0x06004F82 RID: 20354 RVA: 0x00081BD3 File Offset: 0x0007FDD3
		public static AxieReptileBack NewRedEar(Path path = null)
		{
			return new AxieReptileBack(path, 10U);
		}

		// Token: 0x06004F83 RID: 20355 RVA: 0x00081BDD File Offset: 0x0007FDDD
		public static AxieReptileBack NewCroc(Path path = null)
		{
			return new AxieReptileBack(path, 12U);
		}

		// Token: 0x06004F84 RID: 20356 RVA: 0x00081BE7 File Offset: 0x0007FDE7
		public static AxieReptileBack NewReptileNewBack1(Path path = null)
		{
			return new AxieReptileBack(path, 1U);
		}

		// Token: 0x06004F85 RID: 20357 RVA: 0x00081BF0 File Offset: 0x0007FDF0
		public static AxieReptileBack NewTinyDino(Path path = null)
		{
			return new AxieReptileBack(path, 3U);
		}

		// Token: 0x140002CD RID: 717
		// (add) Token: 0x06004F86 RID: 20358 RVA: 0x00081BFC File Offset: 0x0007FDFC
		// (remove) Token: 0x06004F87 RID: 20359 RVA: 0x00081C30 File Offset: 0x0007FE30
		public static event EventHandler<VariantUpdateEventArgs<AxieReptileBack>> OnUpdate;

		// Token: 0x06004F88 RID: 20360 RVA: 0x00081C63 File Offset: 0x0007FE63
		public static void ClearUpdateHandlers()
		{
			AxieReptileBack.OnUpdate = null;
		}

		// Token: 0x06004F89 RID: 20361 RVA: 0x00081C6B File Offset: 0x0007FE6B
		public static AxieReptileBack Deserialize(IReader reader, Path path = null)
		{
			AxieReptileBack axieReptileBack = new AxieReptileBack(path);
			axieReptileBack.Replace(reader, false);
			return axieReptileBack;
		}

		// Token: 0x06004F8A RID: 20362 RVA: 0x00081C7C File Offset: 0x0007FE7C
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

		// Token: 0x06004F8B RID: 20363 RVA: 0x00081D0D File Offset: 0x0007FF0D
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004F8C RID: 20364 RVA: 0x00081D20 File Offset: 0x0007FF20
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieReptileBack.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieReptileBack.ReptileNewBack1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieReptileBack.BoneSail.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieReptileBack.TinyDino.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieReptileBack.TriSpikes.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieReptileBack.GreenThorns.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieReptileBack.IndianStar.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieReptileBack.RedEar.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieReptileBack.Croc.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004F8D RID: 20365 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004F8E RID: 20366 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004F90 RID: 20368 RVA: 0x00081E74 File Offset: 0x00080074
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieReptileBack> e = new VariantUpdateEventArgs<AxieReptileBack>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieReptileBack>> onUpdate = AxieReptileBack.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004F91 RID: 20369 RVA: 0x00081EB9 File Offset: 0x000800B9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewReptile(null);
		}

		// Token: 0x06004F92 RID: 20370 RVA: 0x0006363D File Offset: 0x0006183D
		public AxiePartType PartType()
		{
			return AxiePartType.NewBack(null);
		}

		// Token: 0x06004F93 RID: 20371 RVA: 0x00081EC1 File Offset: 0x000800C1
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400164B RID: 5707
		public const uint UnknownTag = 0U;

		// Token: 0x0400164C RID: 5708
		public const uint BoneSailTag = 2U;

		// Token: 0x0400164D RID: 5709
		public const uint TriSpikesTag = 4U;

		// Token: 0x0400164E RID: 5710
		public const uint GreenThornsTag = 6U;

		// Token: 0x0400164F RID: 5711
		public const uint IndianStarTag = 8U;

		// Token: 0x04001650 RID: 5712
		public const uint RedEarTag = 10U;

		// Token: 0x04001651 RID: 5713
		public const uint CrocTag = 12U;

		// Token: 0x04001652 RID: 5714
		public const uint ReptileNewBack1Tag = 1U;

		// Token: 0x04001653 RID: 5715
		public const uint TinyDinoTag = 3U;

		// Token: 0x0200060F RID: 1551
		public sealed class Unknown : IState
		{
			// Token: 0x17000F49 RID: 3913
			// (get) Token: 0x06004F94 RID: 20372 RVA: 0x00081EC9 File Offset: 0x000800C9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F95 RID: 20373 RVA: 0x00081ED1 File Offset: 0x000800D1
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F96 RID: 20374 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F97 RID: 20375 RVA: 0x00081EE9 File Offset: 0x000800E9
			internal static AxieReptileBack.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieReptileBack.Unknown unknown = new AxieReptileBack.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004F98 RID: 20376 RVA: 0x00081EFC File Offset: 0x000800FC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F99 RID: 20377 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F9A RID: 20378 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F9B RID: 20379 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F9C RID: 20380 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F9D RID: 20381 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F9E RID: 20382 RVA: 0x00081F14 File Offset: 0x00080114
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileBack.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileBack.Unknown> e = new FieldUpdateEventArgs<TValue, AxieReptileBack.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000610 RID: 1552
		public sealed class BoneSail : IState
		{
			// Token: 0x17000F4A RID: 3914
			// (get) Token: 0x06004F9F RID: 20383 RVA: 0x00081F3D File Offset: 0x0008013D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004FA0 RID: 20384 RVA: 0x00081F45 File Offset: 0x00080145
			internal BoneSail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004FA1 RID: 20385 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004FA2 RID: 20386 RVA: 0x00081F5D File Offset: 0x0008015D
			internal static AxieReptileBack.BoneSail Deserialize(IReader reader, Path path = null)
			{
				AxieReptileBack.BoneSail boneSail = new AxieReptileBack.BoneSail(path);
				boneSail.Replace(reader, false);
				return boneSail;
			}

			// Token: 0x06004FA3 RID: 20387 RVA: 0x00081F70 File Offset: 0x00080170
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004FA4 RID: 20388 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004FA5 RID: 20389 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004FA6 RID: 20390 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FA7 RID: 20391 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FA8 RID: 20392 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FA9 RID: 20393 RVA: 0x00081F88 File Offset: 0x00080188
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileBack.BoneSail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileBack.BoneSail> e = new FieldUpdateEventArgs<TValue, AxieReptileBack.BoneSail>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000611 RID: 1553
		public sealed class TriSpikes : IState
		{
			// Token: 0x17000F4B RID: 3915
			// (get) Token: 0x06004FAA RID: 20394 RVA: 0x00081FB1 File Offset: 0x000801B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004FAB RID: 20395 RVA: 0x00081FB9 File Offset: 0x000801B9
			internal TriSpikes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004FAC RID: 20396 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004FAD RID: 20397 RVA: 0x00081FD1 File Offset: 0x000801D1
			internal static AxieReptileBack.TriSpikes Deserialize(IReader reader, Path path = null)
			{
				AxieReptileBack.TriSpikes triSpikes = new AxieReptileBack.TriSpikes(path);
				triSpikes.Replace(reader, false);
				return triSpikes;
			}

			// Token: 0x06004FAE RID: 20398 RVA: 0x00081FE4 File Offset: 0x000801E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004FAF RID: 20399 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004FB0 RID: 20400 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004FB1 RID: 20401 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FB2 RID: 20402 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FB3 RID: 20403 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FB4 RID: 20404 RVA: 0x00081FFC File Offset: 0x000801FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileBack.TriSpikes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileBack.TriSpikes> e = new FieldUpdateEventArgs<TValue, AxieReptileBack.TriSpikes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000612 RID: 1554
		public sealed class GreenThorns : IState
		{
			// Token: 0x17000F4C RID: 3916
			// (get) Token: 0x06004FB5 RID: 20405 RVA: 0x00082025 File Offset: 0x00080225
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004FB6 RID: 20406 RVA: 0x0008202D File Offset: 0x0008022D
			internal GreenThorns(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004FB7 RID: 20407 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004FB8 RID: 20408 RVA: 0x00082045 File Offset: 0x00080245
			internal static AxieReptileBack.GreenThorns Deserialize(IReader reader, Path path = null)
			{
				AxieReptileBack.GreenThorns greenThorns = new AxieReptileBack.GreenThorns(path);
				greenThorns.Replace(reader, false);
				return greenThorns;
			}

			// Token: 0x06004FB9 RID: 20409 RVA: 0x00082058 File Offset: 0x00080258
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004FBA RID: 20410 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004FBB RID: 20411 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004FBC RID: 20412 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FBD RID: 20413 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FBE RID: 20414 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FBF RID: 20415 RVA: 0x00082070 File Offset: 0x00080270
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileBack.GreenThorns>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileBack.GreenThorns> e = new FieldUpdateEventArgs<TValue, AxieReptileBack.GreenThorns>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000613 RID: 1555
		public sealed class IndianStar : IState
		{
			// Token: 0x17000F4D RID: 3917
			// (get) Token: 0x06004FC0 RID: 20416 RVA: 0x00082099 File Offset: 0x00080299
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004FC1 RID: 20417 RVA: 0x000820A1 File Offset: 0x000802A1
			internal IndianStar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004FC2 RID: 20418 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004FC3 RID: 20419 RVA: 0x000820B9 File Offset: 0x000802B9
			internal static AxieReptileBack.IndianStar Deserialize(IReader reader, Path path = null)
			{
				AxieReptileBack.IndianStar indianStar = new AxieReptileBack.IndianStar(path);
				indianStar.Replace(reader, false);
				return indianStar;
			}

			// Token: 0x06004FC4 RID: 20420 RVA: 0x000820CC File Offset: 0x000802CC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004FC5 RID: 20421 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004FC6 RID: 20422 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004FC7 RID: 20423 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FC8 RID: 20424 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FC9 RID: 20425 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FCA RID: 20426 RVA: 0x000820E4 File Offset: 0x000802E4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileBack.IndianStar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileBack.IndianStar> e = new FieldUpdateEventArgs<TValue, AxieReptileBack.IndianStar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000614 RID: 1556
		public sealed class RedEar : IState
		{
			// Token: 0x17000F4E RID: 3918
			// (get) Token: 0x06004FCB RID: 20427 RVA: 0x0008210D File Offset: 0x0008030D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004FCC RID: 20428 RVA: 0x00082115 File Offset: 0x00080315
			internal RedEar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004FCD RID: 20429 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004FCE RID: 20430 RVA: 0x0008212D File Offset: 0x0008032D
			internal static AxieReptileBack.RedEar Deserialize(IReader reader, Path path = null)
			{
				AxieReptileBack.RedEar redEar = new AxieReptileBack.RedEar(path);
				redEar.Replace(reader, false);
				return redEar;
			}

			// Token: 0x06004FCF RID: 20431 RVA: 0x00082140 File Offset: 0x00080340
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004FD0 RID: 20432 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004FD1 RID: 20433 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004FD2 RID: 20434 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FD3 RID: 20435 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FD4 RID: 20436 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FD5 RID: 20437 RVA: 0x00082158 File Offset: 0x00080358
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileBack.RedEar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileBack.RedEar> e = new FieldUpdateEventArgs<TValue, AxieReptileBack.RedEar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000615 RID: 1557
		public sealed class Croc : IState
		{
			// Token: 0x17000F4F RID: 3919
			// (get) Token: 0x06004FD6 RID: 20438 RVA: 0x00082181 File Offset: 0x00080381
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004FD7 RID: 20439 RVA: 0x00082189 File Offset: 0x00080389
			internal Croc(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004FD8 RID: 20440 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004FD9 RID: 20441 RVA: 0x000821A1 File Offset: 0x000803A1
			internal static AxieReptileBack.Croc Deserialize(IReader reader, Path path = null)
			{
				AxieReptileBack.Croc croc = new AxieReptileBack.Croc(path);
				croc.Replace(reader, false);
				return croc;
			}

			// Token: 0x06004FDA RID: 20442 RVA: 0x000821B4 File Offset: 0x000803B4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004FDB RID: 20443 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004FDC RID: 20444 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004FDD RID: 20445 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FDE RID: 20446 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FDF RID: 20447 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FE0 RID: 20448 RVA: 0x000821CC File Offset: 0x000803CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileBack.Croc>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileBack.Croc> e = new FieldUpdateEventArgs<TValue, AxieReptileBack.Croc>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000616 RID: 1558
		public sealed class ReptileNewBack1 : IState
		{
			// Token: 0x17000F50 RID: 3920
			// (get) Token: 0x06004FE1 RID: 20449 RVA: 0x000821F5 File Offset: 0x000803F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004FE2 RID: 20450 RVA: 0x000821FD File Offset: 0x000803FD
			internal ReptileNewBack1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004FE3 RID: 20451 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004FE4 RID: 20452 RVA: 0x00082215 File Offset: 0x00080415
			internal static AxieReptileBack.ReptileNewBack1 Deserialize(IReader reader, Path path = null)
			{
				AxieReptileBack.ReptileNewBack1 reptileNewBack = new AxieReptileBack.ReptileNewBack1(path);
				reptileNewBack.Replace(reader, false);
				return reptileNewBack;
			}

			// Token: 0x06004FE5 RID: 20453 RVA: 0x00082228 File Offset: 0x00080428
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004FE6 RID: 20454 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004FE7 RID: 20455 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004FE8 RID: 20456 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FE9 RID: 20457 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FEA RID: 20458 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FEB RID: 20459 RVA: 0x00082240 File Offset: 0x00080440
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileBack.ReptileNewBack1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileBack.ReptileNewBack1> e = new FieldUpdateEventArgs<TValue, AxieReptileBack.ReptileNewBack1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000617 RID: 1559
		public sealed class TinyDino : IState
		{
			// Token: 0x17000F51 RID: 3921
			// (get) Token: 0x06004FEC RID: 20460 RVA: 0x00082269 File Offset: 0x00080469
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004FED RID: 20461 RVA: 0x00082271 File Offset: 0x00080471
			internal TinyDino(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004FEE RID: 20462 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004FEF RID: 20463 RVA: 0x00082289 File Offset: 0x00080489
			internal static AxieReptileBack.TinyDino Deserialize(IReader reader, Path path = null)
			{
				AxieReptileBack.TinyDino tinyDino = new AxieReptileBack.TinyDino(path);
				tinyDino.Replace(reader, false);
				return tinyDino;
			}

			// Token: 0x06004FF0 RID: 20464 RVA: 0x0008229C File Offset: 0x0008049C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004FF1 RID: 20465 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004FF2 RID: 20466 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004FF3 RID: 20467 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FF4 RID: 20468 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FF5 RID: 20469 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004FF6 RID: 20470 RVA: 0x000822B4 File Offset: 0x000804B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileBack.TinyDino>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileBack.TinyDino> e = new FieldUpdateEventArgs<TValue, AxieReptileBack.TinyDino>(tag, newValue, oldValue, this);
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
