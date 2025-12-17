using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000462 RID: 1122
	public sealed class AxieAquaticEars : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x0600369F RID: 13983 RVA: 0x00063979 File Offset: 0x00061B79
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x060036A0 RID: 13984 RVA: 0x00063981 File Offset: 0x00061B81
		// (set) Token: 0x060036A1 RID: 13985 RVA: 0x00063989 File Offset: 0x00061B89
		public uint Tag { get; set; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x060036A2 RID: 13986 RVA: 0x00063992 File Offset: 0x00061B92
		// (set) Token: 0x060036A3 RID: 13987 RVA: 0x0006399A File Offset: 0x00061B9A
		public IState Variant { get; set; }

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x060036A4 RID: 13988 RVA: 0x000639A3 File Offset: 0x00061BA3
		[JsonIgnore]
		public AxieAquaticEars.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieAquaticEars.Unknown;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x060036A5 RID: 13989 RVA: 0x000639B0 File Offset: 0x00061BB0
		[JsonIgnore]
		public AxieAquaticEars.Nimo NimoVariant
		{
			get
			{
				return this.Variant as AxieAquaticEars.Nimo;
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x060036A6 RID: 13990 RVA: 0x000639BD File Offset: 0x00061BBD
		[JsonIgnore]
		public AxieAquaticEars.TinyFan TinyFanVariant
		{
			get
			{
				return this.Variant as AxieAquaticEars.TinyFan;
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x060036A7 RID: 13991 RVA: 0x000639CA File Offset: 0x00061BCA
		[JsonIgnore]
		public AxieAquaticEars.Bubblemaker BubblemakerVariant
		{
			get
			{
				return this.Variant as AxieAquaticEars.Bubblemaker;
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x060036A8 RID: 13992 RVA: 0x000639D7 File Offset: 0x00061BD7
		[JsonIgnore]
		public AxieAquaticEars.Inkling InklingVariant
		{
			get
			{
				return this.Variant as AxieAquaticEars.Inkling;
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x060036A9 RID: 13993 RVA: 0x000639E4 File Offset: 0x00061BE4
		[JsonIgnore]
		public AxieAquaticEars.Gill GillVariant
		{
			get
			{
				return this.Variant as AxieAquaticEars.Gill;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x060036AA RID: 13994 RVA: 0x000639F1 File Offset: 0x00061BF1
		[JsonIgnore]
		public AxieAquaticEars.Seaslug SeaslugVariant
		{
			get
			{
				return this.Variant as AxieAquaticEars.Seaslug;
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x060036AB RID: 13995 RVA: 0x000639FE File Offset: 0x00061BFE
		[JsonIgnore]
		public AxieAquaticEars.LittleCrab LittleCrabVariant
		{
			get
			{
				return this.Variant as AxieAquaticEars.LittleCrab;
			}
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x00063A0B File Offset: 0x00061C0B
		public AxieAquaticEars(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x00063A18 File Offset: 0x00061C18
		public AxieAquaticEars(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieAquaticEars.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieAquaticEars.LittleCrab(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieAquaticEars.Nimo(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieAquaticEars.TinyFan(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieAquaticEars.Bubblemaker(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieAquaticEars.Inkling(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieAquaticEars.Gill(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieAquaticEars.Seaslug(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieAquaticEars.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x00063B5A File Offset: 0x00061D5A
		public static AxieAquaticEars NewUnknown(Path path = null)
		{
			return new AxieAquaticEars(path, 0U);
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x00063B63 File Offset: 0x00061D63
		public static AxieAquaticEars NewNimo(Path path = null)
		{
			return new AxieAquaticEars(path, 2U);
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x00063B6C File Offset: 0x00061D6C
		public static AxieAquaticEars NewTinyFan(Path path = null)
		{
			return new AxieAquaticEars(path, 4U);
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x00063B75 File Offset: 0x00061D75
		public static AxieAquaticEars NewBubblemaker(Path path = null)
		{
			return new AxieAquaticEars(path, 6U);
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x00063B7E File Offset: 0x00061D7E
		public static AxieAquaticEars NewInkling(Path path = null)
		{
			return new AxieAquaticEars(path, 8U);
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x00063B87 File Offset: 0x00061D87
		public static AxieAquaticEars NewGill(Path path = null)
		{
			return new AxieAquaticEars(path, 10U);
		}

		// Token: 0x060036B4 RID: 14004 RVA: 0x00063B91 File Offset: 0x00061D91
		public static AxieAquaticEars NewSeaslug(Path path = null)
		{
			return new AxieAquaticEars(path, 12U);
		}

		// Token: 0x060036B5 RID: 14005 RVA: 0x00063B9B File Offset: 0x00061D9B
		public static AxieAquaticEars NewLittleCrab(Path path = null)
		{
			return new AxieAquaticEars(path, 1U);
		}

		// Token: 0x14000250 RID: 592
		// (add) Token: 0x060036B6 RID: 14006 RVA: 0x00063BA4 File Offset: 0x00061DA4
		// (remove) Token: 0x060036B7 RID: 14007 RVA: 0x00063BD8 File Offset: 0x00061DD8
		public static event EventHandler<VariantUpdateEventArgs<AxieAquaticEars>> OnUpdate;

		// Token: 0x060036B8 RID: 14008 RVA: 0x00063C0B File Offset: 0x00061E0B
		public static void ClearUpdateHandlers()
		{
			AxieAquaticEars.OnUpdate = null;
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x00063C13 File Offset: 0x00061E13
		public static AxieAquaticEars Deserialize(IReader reader, Path path = null)
		{
			AxieAquaticEars axieAquaticEars = new AxieAquaticEars(path);
			axieAquaticEars.Replace(reader, false);
			return axieAquaticEars;
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x00063C24 File Offset: 0x00061E24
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

		// Token: 0x060036BB RID: 14011 RVA: 0x00063CAE File Offset: 0x00061EAE
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x00063CC4 File Offset: 0x00061EC4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieAquaticEars.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieAquaticEars.LittleCrab.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieAquaticEars.Nimo.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieAquaticEars.TinyFan.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieAquaticEars.Bubblemaker.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieAquaticEars.Inkling.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieAquaticEars.Gill.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieAquaticEars.Seaslug.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x00063DFC File Offset: 0x00061FFC
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieAquaticEars> e = new VariantUpdateEventArgs<AxieAquaticEars>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieAquaticEars>> onUpdate = AxieAquaticEars.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x00063635 File Offset: 0x00061835
		public CharacterClass PartClass()
		{
			return CharacterClass.NewAquatic(null);
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x00063E41 File Offset: 0x00062041
		public AxiePartType PartType()
		{
			return AxiePartType.NewEars(null);
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x00063E49 File Offset: 0x00062049
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040011FC RID: 4604
		public const uint UnknownTag = 0U;

		// Token: 0x040011FD RID: 4605
		public const uint NimoTag = 2U;

		// Token: 0x040011FE RID: 4606
		public const uint TinyFanTag = 4U;

		// Token: 0x040011FF RID: 4607
		public const uint BubblemakerTag = 6U;

		// Token: 0x04001200 RID: 4608
		public const uint InklingTag = 8U;

		// Token: 0x04001201 RID: 4609
		public const uint GillTag = 10U;

		// Token: 0x04001202 RID: 4610
		public const uint SeaslugTag = 12U;

		// Token: 0x04001203 RID: 4611
		public const uint LittleCrabTag = 1U;

		// Token: 0x02000463 RID: 1123
		public sealed class Unknown : IState
		{
			// Token: 0x17000B77 RID: 2935
			// (get) Token: 0x060036C4 RID: 14020 RVA: 0x00063E51 File Offset: 0x00062051
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060036C5 RID: 14021 RVA: 0x00063E59 File Offset: 0x00062059
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060036C6 RID: 14022 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060036C7 RID: 14023 RVA: 0x00063E71 File Offset: 0x00062071
			internal static AxieAquaticEars.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEars.Unknown unknown = new AxieAquaticEars.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060036C8 RID: 14024 RVA: 0x00063E84 File Offset: 0x00062084
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060036C9 RID: 14025 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060036CA RID: 14026 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060036CB RID: 14027 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036CC RID: 14028 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036CD RID: 14029 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036CE RID: 14030 RVA: 0x00063E9C File Offset: 0x0006209C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEars.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEars.Unknown> e = new FieldUpdateEventArgs<TValue, AxieAquaticEars.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000464 RID: 1124
		public sealed class Nimo : IState
		{
			// Token: 0x17000B78 RID: 2936
			// (get) Token: 0x060036CF RID: 14031 RVA: 0x00063EC5 File Offset: 0x000620C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060036D0 RID: 14032 RVA: 0x00063ECD File Offset: 0x000620CD
			internal Nimo(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060036D1 RID: 14033 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060036D2 RID: 14034 RVA: 0x00063EE5 File Offset: 0x000620E5
			internal static AxieAquaticEars.Nimo Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEars.Nimo nimo = new AxieAquaticEars.Nimo(path);
				nimo.Replace(reader, false);
				return nimo;
			}

			// Token: 0x060036D3 RID: 14035 RVA: 0x00063EF8 File Offset: 0x000620F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060036D4 RID: 14036 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060036D5 RID: 14037 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060036D6 RID: 14038 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036D7 RID: 14039 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036D8 RID: 14040 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036D9 RID: 14041 RVA: 0x00063F10 File Offset: 0x00062110
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEars.Nimo>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEars.Nimo> e = new FieldUpdateEventArgs<TValue, AxieAquaticEars.Nimo>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000465 RID: 1125
		public sealed class TinyFan : IState
		{
			// Token: 0x17000B79 RID: 2937
			// (get) Token: 0x060036DA RID: 14042 RVA: 0x00063F39 File Offset: 0x00062139
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060036DB RID: 14043 RVA: 0x00063F41 File Offset: 0x00062141
			internal TinyFan(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060036DC RID: 14044 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060036DD RID: 14045 RVA: 0x00063F59 File Offset: 0x00062159
			internal static AxieAquaticEars.TinyFan Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEars.TinyFan tinyFan = new AxieAquaticEars.TinyFan(path);
				tinyFan.Replace(reader, false);
				return tinyFan;
			}

			// Token: 0x060036DE RID: 14046 RVA: 0x00063F6C File Offset: 0x0006216C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060036DF RID: 14047 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060036E0 RID: 14048 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060036E1 RID: 14049 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036E2 RID: 14050 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036E3 RID: 14051 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036E4 RID: 14052 RVA: 0x00063F84 File Offset: 0x00062184
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEars.TinyFan>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEars.TinyFan> e = new FieldUpdateEventArgs<TValue, AxieAquaticEars.TinyFan>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000466 RID: 1126
		public sealed class Bubblemaker : IState
		{
			// Token: 0x17000B7A RID: 2938
			// (get) Token: 0x060036E5 RID: 14053 RVA: 0x00063FAD File Offset: 0x000621AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060036E6 RID: 14054 RVA: 0x00063FB5 File Offset: 0x000621B5
			internal Bubblemaker(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060036E7 RID: 14055 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060036E8 RID: 14056 RVA: 0x00063FCD File Offset: 0x000621CD
			internal static AxieAquaticEars.Bubblemaker Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEars.Bubblemaker bubblemaker = new AxieAquaticEars.Bubblemaker(path);
				bubblemaker.Replace(reader, false);
				return bubblemaker;
			}

			// Token: 0x060036E9 RID: 14057 RVA: 0x00063FE0 File Offset: 0x000621E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060036EA RID: 14058 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060036EB RID: 14059 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060036EC RID: 14060 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036ED RID: 14061 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036EE RID: 14062 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036EF RID: 14063 RVA: 0x00063FF8 File Offset: 0x000621F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEars.Bubblemaker>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEars.Bubblemaker> e = new FieldUpdateEventArgs<TValue, AxieAquaticEars.Bubblemaker>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000467 RID: 1127
		public sealed class Inkling : IState
		{
			// Token: 0x17000B7B RID: 2939
			// (get) Token: 0x060036F0 RID: 14064 RVA: 0x00064021 File Offset: 0x00062221
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060036F1 RID: 14065 RVA: 0x00064029 File Offset: 0x00062229
			internal Inkling(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060036F2 RID: 14066 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060036F3 RID: 14067 RVA: 0x00064041 File Offset: 0x00062241
			internal static AxieAquaticEars.Inkling Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEars.Inkling inkling = new AxieAquaticEars.Inkling(path);
				inkling.Replace(reader, false);
				return inkling;
			}

			// Token: 0x060036F4 RID: 14068 RVA: 0x00064054 File Offset: 0x00062254
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060036F5 RID: 14069 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060036F6 RID: 14070 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060036F7 RID: 14071 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036F8 RID: 14072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036F9 RID: 14073 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060036FA RID: 14074 RVA: 0x0006406C File Offset: 0x0006226C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEars.Inkling>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEars.Inkling> e = new FieldUpdateEventArgs<TValue, AxieAquaticEars.Inkling>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000468 RID: 1128
		public sealed class Gill : IState
		{
			// Token: 0x17000B7C RID: 2940
			// (get) Token: 0x060036FB RID: 14075 RVA: 0x00064095 File Offset: 0x00062295
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060036FC RID: 14076 RVA: 0x0006409D File Offset: 0x0006229D
			internal Gill(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060036FD RID: 14077 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060036FE RID: 14078 RVA: 0x000640B5 File Offset: 0x000622B5
			internal static AxieAquaticEars.Gill Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEars.Gill gill = new AxieAquaticEars.Gill(path);
				gill.Replace(reader, false);
				return gill;
			}

			// Token: 0x060036FF RID: 14079 RVA: 0x000640C8 File Offset: 0x000622C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003700 RID: 14080 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003701 RID: 14081 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003702 RID: 14082 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003703 RID: 14083 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003704 RID: 14084 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003705 RID: 14085 RVA: 0x000640E0 File Offset: 0x000622E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEars.Gill>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEars.Gill> e = new FieldUpdateEventArgs<TValue, AxieAquaticEars.Gill>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000469 RID: 1129
		public sealed class Seaslug : IState
		{
			// Token: 0x17000B7D RID: 2941
			// (get) Token: 0x06003706 RID: 14086 RVA: 0x00064109 File Offset: 0x00062309
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003707 RID: 14087 RVA: 0x00064111 File Offset: 0x00062311
			internal Seaslug(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003708 RID: 14088 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003709 RID: 14089 RVA: 0x00064129 File Offset: 0x00062329
			internal static AxieAquaticEars.Seaslug Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEars.Seaslug seaslug = new AxieAquaticEars.Seaslug(path);
				seaslug.Replace(reader, false);
				return seaslug;
			}

			// Token: 0x0600370A RID: 14090 RVA: 0x0006413C File Offset: 0x0006233C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600370B RID: 14091 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600370C RID: 14092 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600370D RID: 14093 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600370E RID: 14094 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600370F RID: 14095 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003710 RID: 14096 RVA: 0x00064154 File Offset: 0x00062354
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEars.Seaslug>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEars.Seaslug> e = new FieldUpdateEventArgs<TValue, AxieAquaticEars.Seaslug>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200046A RID: 1130
		public sealed class LittleCrab : IState
		{
			// Token: 0x17000B7E RID: 2942
			// (get) Token: 0x06003711 RID: 14097 RVA: 0x0006417D File Offset: 0x0006237D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003712 RID: 14098 RVA: 0x00064185 File Offset: 0x00062385
			internal LittleCrab(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003713 RID: 14099 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003714 RID: 14100 RVA: 0x0006419D File Offset: 0x0006239D
			internal static AxieAquaticEars.LittleCrab Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEars.LittleCrab littleCrab = new AxieAquaticEars.LittleCrab(path);
				littleCrab.Replace(reader, false);
				return littleCrab;
			}

			// Token: 0x06003715 RID: 14101 RVA: 0x000641B0 File Offset: 0x000623B0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003716 RID: 14102 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003717 RID: 14103 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003718 RID: 14104 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003719 RID: 14105 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600371A RID: 14106 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600371B RID: 14107 RVA: 0x000641C8 File Offset: 0x000623C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEars.LittleCrab>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEars.LittleCrab> e = new FieldUpdateEventArgs<TValue, AxieAquaticEars.LittleCrab>(tag, newValue, oldValue, this);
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
