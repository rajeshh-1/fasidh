using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005B0 RID: 1456
	public sealed class AxieMechTail : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x060049FE RID: 18942 RVA: 0x0007ADF1 File Offset: 0x00078FF1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x060049FF RID: 18943 RVA: 0x0007ADF9 File Offset: 0x00078FF9
		// (set) Token: 0x06004A00 RID: 18944 RVA: 0x0007AE01 File Offset: 0x00079001
		public uint Tag { get; set; }

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06004A01 RID: 18945 RVA: 0x0007AE0A File Offset: 0x0007900A
		// (set) Token: 0x06004A02 RID: 18946 RVA: 0x0007AE12 File Offset: 0x00079012
		public IState Variant { get; set; }

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06004A03 RID: 18947 RVA: 0x0007AE1B File Offset: 0x0007901B
		[JsonIgnore]
		public AxieMechTail.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieMechTail.Unknown;
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06004A04 RID: 18948 RVA: 0x0007AE28 File Offset: 0x00079028
		[JsonIgnore]
		public AxieMechTail.MechNewTail1 MechNewTail1Variant
		{
			get
			{
				return this.Variant as AxieMechTail.MechNewTail1;
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06004A05 RID: 18949 RVA: 0x0007AE35 File Offset: 0x00079035
		[JsonIgnore]
		public AxieMechTail.Mainspring MainspringVariant
		{
			get
			{
				return this.Variant as AxieMechTail.Mainspring;
			}
		}

		// Token: 0x06004A06 RID: 18950 RVA: 0x0007AE42 File Offset: 0x00079042
		public AxieMechTail(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004A07 RID: 18951 RVA: 0x0007AE4C File Offset: 0x0007904C
		public AxieMechTail(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieMechTail.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieMechTail.MechNewTail1(this.Path.GetNested(1U));
				return;
			case 3U:
				this.Variant = new AxieMechTail.Mainspring(this.Path.GetNested(3U));
				return;
			}
			this.Variant = new AxieMechTail.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004A08 RID: 18952 RVA: 0x0007AEED File Offset: 0x000790ED
		public static AxieMechTail NewUnknown(Path path = null)
		{
			return new AxieMechTail(path, 0U);
		}

		// Token: 0x06004A09 RID: 18953 RVA: 0x0007AEF6 File Offset: 0x000790F6
		public static AxieMechTail NewMechNewTail1(Path path = null)
		{
			return new AxieMechTail(path, 1U);
		}

		// Token: 0x06004A0A RID: 18954 RVA: 0x0007AEFF File Offset: 0x000790FF
		public static AxieMechTail NewMainspring(Path path = null)
		{
			return new AxieMechTail(path, 3U);
		}

		// Token: 0x140002B1 RID: 689
		// (add) Token: 0x06004A0B RID: 18955 RVA: 0x0007AF08 File Offset: 0x00079108
		// (remove) Token: 0x06004A0C RID: 18956 RVA: 0x0007AF3C File Offset: 0x0007913C
		public static event EventHandler<VariantUpdateEventArgs<AxieMechTail>> OnUpdate;

		// Token: 0x06004A0D RID: 18957 RVA: 0x0007AF6F File Offset: 0x0007916F
		public static void ClearUpdateHandlers()
		{
			AxieMechTail.OnUpdate = null;
		}

		// Token: 0x06004A0E RID: 18958 RVA: 0x0007AF77 File Offset: 0x00079177
		public static AxieMechTail Deserialize(IReader reader, Path path = null)
		{
			AxieMechTail axieMechTail = new AxieMechTail(path);
			axieMechTail.Replace(reader, false);
			return axieMechTail;
		}

		// Token: 0x06004A0F RID: 18959 RVA: 0x0007AF88 File Offset: 0x00079188
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004A10 RID: 18960 RVA: 0x0007AFCB File Offset: 0x000791CB
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004A11 RID: 18961 RVA: 0x0007AFE0 File Offset: 0x000791E0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieMechTail.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieMechTail.MechNewTail1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieMechTail.Mainspring.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004A12 RID: 18962 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004A13 RID: 18963 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004A14 RID: 18964 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004A15 RID: 18965 RVA: 0x0007B060 File Offset: 0x00079260
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieMechTail> e = new VariantUpdateEventArgs<AxieMechTail>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieMechTail>> onUpdate = AxieMechTail.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004A16 RID: 18966 RVA: 0x000791D9 File Offset: 0x000773D9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewMech(null);
		}

		// Token: 0x06004A17 RID: 18967 RVA: 0x00066D89 File Offset: 0x00064F89
		public AxiePartType PartType()
		{
			return AxiePartType.NewTail(null);
		}

		// Token: 0x06004A18 RID: 18968 RVA: 0x0007B0A5 File Offset: 0x000792A5
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001558 RID: 5464
		public const uint UnknownTag = 0U;

		// Token: 0x04001559 RID: 5465
		public const uint MechNewTail1Tag = 1U;

		// Token: 0x0400155A RID: 5466
		public const uint MainspringTag = 3U;

		// Token: 0x020005B1 RID: 1457
		public sealed class Unknown : IState
		{
			// Token: 0x17000E6B RID: 3691
			// (get) Token: 0x06004A19 RID: 18969 RVA: 0x0007B0AD File Offset: 0x000792AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004A1A RID: 18970 RVA: 0x0007B0B5 File Offset: 0x000792B5
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004A1B RID: 18971 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004A1C RID: 18972 RVA: 0x0007B0CD File Offset: 0x000792CD
			internal static AxieMechTail.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieMechTail.Unknown unknown = new AxieMechTail.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004A1D RID: 18973 RVA: 0x0007B0E0 File Offset: 0x000792E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004A1E RID: 18974 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004A1F RID: 18975 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004A20 RID: 18976 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A21 RID: 18977 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A22 RID: 18978 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A23 RID: 18979 RVA: 0x0007B0F8 File Offset: 0x000792F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechTail.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechTail.Unknown> e = new FieldUpdateEventArgs<TValue, AxieMechTail.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005B2 RID: 1458
		public sealed class MechNewTail1 : IState
		{
			// Token: 0x17000E6C RID: 3692
			// (get) Token: 0x06004A24 RID: 18980 RVA: 0x0007B121 File Offset: 0x00079321
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004A25 RID: 18981 RVA: 0x0007B129 File Offset: 0x00079329
			internal MechNewTail1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004A26 RID: 18982 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004A27 RID: 18983 RVA: 0x0007B141 File Offset: 0x00079341
			internal static AxieMechTail.MechNewTail1 Deserialize(IReader reader, Path path = null)
			{
				AxieMechTail.MechNewTail1 mechNewTail = new AxieMechTail.MechNewTail1(path);
				mechNewTail.Replace(reader, false);
				return mechNewTail;
			}

			// Token: 0x06004A28 RID: 18984 RVA: 0x0007B154 File Offset: 0x00079354
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004A29 RID: 18985 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004A2A RID: 18986 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004A2B RID: 18987 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A2C RID: 18988 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A2D RID: 18989 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A2E RID: 18990 RVA: 0x0007B16C File Offset: 0x0007936C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechTail.MechNewTail1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechTail.MechNewTail1> e = new FieldUpdateEventArgs<TValue, AxieMechTail.MechNewTail1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005B3 RID: 1459
		public sealed class Mainspring : IState
		{
			// Token: 0x17000E6D RID: 3693
			// (get) Token: 0x06004A2F RID: 18991 RVA: 0x0007B195 File Offset: 0x00079395
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004A30 RID: 18992 RVA: 0x0007B19D File Offset: 0x0007939D
			internal Mainspring(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004A31 RID: 18993 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004A32 RID: 18994 RVA: 0x0007B1B5 File Offset: 0x000793B5
			internal static AxieMechTail.Mainspring Deserialize(IReader reader, Path path = null)
			{
				AxieMechTail.Mainspring mainspring = new AxieMechTail.Mainspring(path);
				mainspring.Replace(reader, false);
				return mainspring;
			}

			// Token: 0x06004A33 RID: 18995 RVA: 0x0007B1C8 File Offset: 0x000793C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004A34 RID: 18996 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004A35 RID: 18997 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004A36 RID: 18998 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A37 RID: 18999 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A38 RID: 19000 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A39 RID: 19001 RVA: 0x0007B1E0 File Offset: 0x000793E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechTail.Mainspring>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechTail.Mainspring> e = new FieldUpdateEventArgs<TValue, AxieMechTail.Mainspring>(tag, newValue, oldValue, this);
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
