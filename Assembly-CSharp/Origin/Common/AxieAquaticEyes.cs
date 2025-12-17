using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200046B RID: 1131
	public sealed class AxieAquaticEyes : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x0600371C RID: 14108 RVA: 0x000641F1 File Offset: 0x000623F1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x0600371D RID: 14109 RVA: 0x000641F9 File Offset: 0x000623F9
		// (set) Token: 0x0600371E RID: 14110 RVA: 0x00064201 File Offset: 0x00062401
		public uint Tag { get; set; }

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x0600371F RID: 14111 RVA: 0x0006420A File Offset: 0x0006240A
		// (set) Token: 0x06003720 RID: 14112 RVA: 0x00064212 File Offset: 0x00062412
		public IState Variant { get; set; }

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06003721 RID: 14113 RVA: 0x0006421B File Offset: 0x0006241B
		[JsonIgnore]
		public AxieAquaticEyes.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieAquaticEyes.Unknown;
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06003722 RID: 14114 RVA: 0x00064228 File Offset: 0x00062428
		[JsonIgnore]
		public AxieAquaticEyes.Sleepless SleeplessVariant
		{
			get
			{
				return this.Variant as AxieAquaticEyes.Sleepless;
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06003723 RID: 14115 RVA: 0x00064235 File Offset: 0x00062435
		[JsonIgnore]
		public AxieAquaticEyes.Clear ClearVariant
		{
			get
			{
				return this.Variant as AxieAquaticEyes.Clear;
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06003724 RID: 14116 RVA: 0x00064242 File Offset: 0x00062442
		[JsonIgnore]
		public AxieAquaticEyes.Gero GeroVariant
		{
			get
			{
				return this.Variant as AxieAquaticEyes.Gero;
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06003725 RID: 14117 RVA: 0x0006424F File Offset: 0x0006244F
		[JsonIgnore]
		public AxieAquaticEyes.Telescope TelescopeVariant
		{
			get
			{
				return this.Variant as AxieAquaticEyes.Telescope;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06003726 RID: 14118 RVA: 0x0006425C File Offset: 0x0006245C
		[JsonIgnore]
		public AxieAquaticEyes.Baby BabyVariant
		{
			get
			{
				return this.Variant as AxieAquaticEyes.Baby;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06003727 RID: 14119 RVA: 0x00064269 File Offset: 0x00062469
		[JsonIgnore]
		public AxieAquaticEyes.ColdFish ColdFishVariant
		{
			get
			{
				return this.Variant as AxieAquaticEyes.ColdFish;
			}
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06003728 RID: 14120 RVA: 0x00064276 File Offset: 0x00062476
		[JsonIgnore]
		public AxieAquaticEyes.KindFish KindFishVariant
		{
			get
			{
				return this.Variant as AxieAquaticEyes.KindFish;
			}
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x00064283 File Offset: 0x00062483
		public AxieAquaticEyes(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x00064290 File Offset: 0x00062490
		public AxieAquaticEyes(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieAquaticEyes.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieAquaticEyes.Baby(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieAquaticEyes.Sleepless(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieAquaticEyes.ColdFish(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieAquaticEyes.Clear(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieAquaticEyes.KindFish(this.Path.GetNested(5U));
				return;
			case 8U:
				this.Variant = new AxieAquaticEyes.Gero(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieAquaticEyes.Telescope(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxieAquaticEyes.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x000643C9 File Offset: 0x000625C9
		public static AxieAquaticEyes NewUnknown(Path path = null)
		{
			return new AxieAquaticEyes(path, 0U);
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x000643D2 File Offset: 0x000625D2
		public static AxieAquaticEyes NewSleepless(Path path = null)
		{
			return new AxieAquaticEyes(path, 2U);
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x000643DB File Offset: 0x000625DB
		public static AxieAquaticEyes NewClear(Path path = null)
		{
			return new AxieAquaticEyes(path, 4U);
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x000643E4 File Offset: 0x000625E4
		public static AxieAquaticEyes NewGero(Path path = null)
		{
			return new AxieAquaticEyes(path, 8U);
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x000643ED File Offset: 0x000625ED
		public static AxieAquaticEyes NewTelescope(Path path = null)
		{
			return new AxieAquaticEyes(path, 10U);
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000643F7 File Offset: 0x000625F7
		public static AxieAquaticEyes NewBaby(Path path = null)
		{
			return new AxieAquaticEyes(path, 1U);
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x00064400 File Offset: 0x00062600
		public static AxieAquaticEyes NewColdFish(Path path = null)
		{
			return new AxieAquaticEyes(path, 3U);
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x00064409 File Offset: 0x00062609
		public static AxieAquaticEyes NewKindFish(Path path = null)
		{
			return new AxieAquaticEyes(path, 5U);
		}

		// Token: 0x14000251 RID: 593
		// (add) Token: 0x06003733 RID: 14131 RVA: 0x00064414 File Offset: 0x00062614
		// (remove) Token: 0x06003734 RID: 14132 RVA: 0x00064448 File Offset: 0x00062648
		public static event EventHandler<VariantUpdateEventArgs<AxieAquaticEyes>> OnUpdate;

		// Token: 0x06003735 RID: 14133 RVA: 0x0006447B File Offset: 0x0006267B
		public static void ClearUpdateHandlers()
		{
			AxieAquaticEyes.OnUpdate = null;
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x00064483 File Offset: 0x00062683
		public static AxieAquaticEyes Deserialize(IReader reader, Path path = null)
		{
			AxieAquaticEyes axieAquaticEyes = new AxieAquaticEyes(path);
			axieAquaticEyes.Replace(reader, false);
			return axieAquaticEyes;
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x00064494 File Offset: 0x00062694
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
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06003738 RID: 14136 RVA: 0x00064516 File Offset: 0x00062716
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003739 RID: 14137 RVA: 0x0006452C File Offset: 0x0006272C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieAquaticEyes.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieAquaticEyes.Baby.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieAquaticEyes.Sleepless.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieAquaticEyes.ColdFish.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieAquaticEyes.Clear.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieAquaticEyes.KindFish.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieAquaticEyes.Gero.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieAquaticEyes.Telescope.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600373A RID: 14138 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600373B RID: 14139 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600373C RID: 14140 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600373D RID: 14141 RVA: 0x00064658 File Offset: 0x00062858
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieAquaticEyes> e = new VariantUpdateEventArgs<AxieAquaticEyes>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieAquaticEyes>> onUpdate = AxieAquaticEyes.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600373E RID: 14142 RVA: 0x00063635 File Offset: 0x00061835
		public CharacterClass PartClass()
		{
			return CharacterClass.NewAquatic(null);
		}

		// Token: 0x0600373F RID: 14143 RVA: 0x0006469D File Offset: 0x0006289D
		public AxiePartType PartType()
		{
			return AxiePartType.NewEyes(null);
		}

		// Token: 0x06003740 RID: 14144 RVA: 0x000646A5 File Offset: 0x000628A5
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001210 RID: 4624
		public const uint UnknownTag = 0U;

		// Token: 0x04001211 RID: 4625
		public const uint SleeplessTag = 2U;

		// Token: 0x04001212 RID: 4626
		public const uint ClearTag = 4U;

		// Token: 0x04001213 RID: 4627
		public const uint GeroTag = 8U;

		// Token: 0x04001214 RID: 4628
		public const uint TelescopeTag = 10U;

		// Token: 0x04001215 RID: 4629
		public const uint BabyTag = 1U;

		// Token: 0x04001216 RID: 4630
		public const uint ColdFishTag = 3U;

		// Token: 0x04001217 RID: 4631
		public const uint KindFishTag = 5U;

		// Token: 0x0200046C RID: 1132
		public sealed class Unknown : IState
		{
			// Token: 0x17000B8A RID: 2954
			// (get) Token: 0x06003741 RID: 14145 RVA: 0x000646AD File Offset: 0x000628AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003742 RID: 14146 RVA: 0x000646B5 File Offset: 0x000628B5
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003743 RID: 14147 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003744 RID: 14148 RVA: 0x000646CD File Offset: 0x000628CD
			internal static AxieAquaticEyes.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEyes.Unknown unknown = new AxieAquaticEyes.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003745 RID: 14149 RVA: 0x000646E0 File Offset: 0x000628E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003746 RID: 14150 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003747 RID: 14151 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003748 RID: 14152 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003749 RID: 14153 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600374A RID: 14154 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600374B RID: 14155 RVA: 0x000646F8 File Offset: 0x000628F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEyes.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEyes.Unknown> e = new FieldUpdateEventArgs<TValue, AxieAquaticEyes.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200046D RID: 1133
		public sealed class Sleepless : IState
		{
			// Token: 0x17000B8B RID: 2955
			// (get) Token: 0x0600374C RID: 14156 RVA: 0x00064721 File Offset: 0x00062921
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600374D RID: 14157 RVA: 0x00064729 File Offset: 0x00062929
			internal Sleepless(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600374E RID: 14158 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600374F RID: 14159 RVA: 0x00064741 File Offset: 0x00062941
			internal static AxieAquaticEyes.Sleepless Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEyes.Sleepless sleepless = new AxieAquaticEyes.Sleepless(path);
				sleepless.Replace(reader, false);
				return sleepless;
			}

			// Token: 0x06003750 RID: 14160 RVA: 0x00064754 File Offset: 0x00062954
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003751 RID: 14161 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003752 RID: 14162 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003753 RID: 14163 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003754 RID: 14164 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003755 RID: 14165 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003756 RID: 14166 RVA: 0x0006476C File Offset: 0x0006296C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEyes.Sleepless>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEyes.Sleepless> e = new FieldUpdateEventArgs<TValue, AxieAquaticEyes.Sleepless>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200046E RID: 1134
		public sealed class Clear : IState
		{
			// Token: 0x17000B8C RID: 2956
			// (get) Token: 0x06003757 RID: 14167 RVA: 0x00064795 File Offset: 0x00062995
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003758 RID: 14168 RVA: 0x0006479D File Offset: 0x0006299D
			internal Clear(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003759 RID: 14169 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600375A RID: 14170 RVA: 0x000647B5 File Offset: 0x000629B5
			internal static AxieAquaticEyes.Clear Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEyes.Clear clear = new AxieAquaticEyes.Clear(path);
				clear.Replace(reader, false);
				return clear;
			}

			// Token: 0x0600375B RID: 14171 RVA: 0x000647C8 File Offset: 0x000629C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600375C RID: 14172 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600375D RID: 14173 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600375E RID: 14174 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600375F RID: 14175 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003760 RID: 14176 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003761 RID: 14177 RVA: 0x000647E0 File Offset: 0x000629E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEyes.Clear>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEyes.Clear> e = new FieldUpdateEventArgs<TValue, AxieAquaticEyes.Clear>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200046F RID: 1135
		public sealed class Gero : IState
		{
			// Token: 0x17000B8D RID: 2957
			// (get) Token: 0x06003762 RID: 14178 RVA: 0x00064809 File Offset: 0x00062A09
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003763 RID: 14179 RVA: 0x00064811 File Offset: 0x00062A11
			internal Gero(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003764 RID: 14180 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003765 RID: 14181 RVA: 0x00064829 File Offset: 0x00062A29
			internal static AxieAquaticEyes.Gero Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEyes.Gero gero = new AxieAquaticEyes.Gero(path);
				gero.Replace(reader, false);
				return gero;
			}

			// Token: 0x06003766 RID: 14182 RVA: 0x0006483C File Offset: 0x00062A3C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003767 RID: 14183 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003768 RID: 14184 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003769 RID: 14185 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600376A RID: 14186 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600376B RID: 14187 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600376C RID: 14188 RVA: 0x00064854 File Offset: 0x00062A54
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEyes.Gero>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEyes.Gero> e = new FieldUpdateEventArgs<TValue, AxieAquaticEyes.Gero>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000470 RID: 1136
		public sealed class Telescope : IState
		{
			// Token: 0x17000B8E RID: 2958
			// (get) Token: 0x0600376D RID: 14189 RVA: 0x0006487D File Offset: 0x00062A7D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600376E RID: 14190 RVA: 0x00064885 File Offset: 0x00062A85
			internal Telescope(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600376F RID: 14191 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003770 RID: 14192 RVA: 0x0006489D File Offset: 0x00062A9D
			internal static AxieAquaticEyes.Telescope Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEyes.Telescope telescope = new AxieAquaticEyes.Telescope(path);
				telescope.Replace(reader, false);
				return telescope;
			}

			// Token: 0x06003771 RID: 14193 RVA: 0x000648B0 File Offset: 0x00062AB0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003772 RID: 14194 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003773 RID: 14195 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003774 RID: 14196 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003775 RID: 14197 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003776 RID: 14198 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003777 RID: 14199 RVA: 0x000648C8 File Offset: 0x00062AC8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEyes.Telescope>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEyes.Telescope> e = new FieldUpdateEventArgs<TValue, AxieAquaticEyes.Telescope>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000471 RID: 1137
		public sealed class Baby : IState
		{
			// Token: 0x17000B8F RID: 2959
			// (get) Token: 0x06003778 RID: 14200 RVA: 0x000648F1 File Offset: 0x00062AF1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003779 RID: 14201 RVA: 0x000648F9 File Offset: 0x00062AF9
			internal Baby(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600377A RID: 14202 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600377B RID: 14203 RVA: 0x00064911 File Offset: 0x00062B11
			internal static AxieAquaticEyes.Baby Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEyes.Baby baby = new AxieAquaticEyes.Baby(path);
				baby.Replace(reader, false);
				return baby;
			}

			// Token: 0x0600377C RID: 14204 RVA: 0x00064924 File Offset: 0x00062B24
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600377D RID: 14205 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600377E RID: 14206 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600377F RID: 14207 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003780 RID: 14208 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003781 RID: 14209 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003782 RID: 14210 RVA: 0x0006493C File Offset: 0x00062B3C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEyes.Baby>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEyes.Baby> e = new FieldUpdateEventArgs<TValue, AxieAquaticEyes.Baby>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000472 RID: 1138
		public sealed class ColdFish : IState
		{
			// Token: 0x17000B90 RID: 2960
			// (get) Token: 0x06003783 RID: 14211 RVA: 0x00064965 File Offset: 0x00062B65
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003784 RID: 14212 RVA: 0x0006496D File Offset: 0x00062B6D
			internal ColdFish(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003785 RID: 14213 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003786 RID: 14214 RVA: 0x00064985 File Offset: 0x00062B85
			internal static AxieAquaticEyes.ColdFish Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEyes.ColdFish coldFish = new AxieAquaticEyes.ColdFish(path);
				coldFish.Replace(reader, false);
				return coldFish;
			}

			// Token: 0x06003787 RID: 14215 RVA: 0x00064998 File Offset: 0x00062B98
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003788 RID: 14216 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003789 RID: 14217 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600378A RID: 14218 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600378B RID: 14219 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600378C RID: 14220 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600378D RID: 14221 RVA: 0x000649B0 File Offset: 0x00062BB0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEyes.ColdFish>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEyes.ColdFish> e = new FieldUpdateEventArgs<TValue, AxieAquaticEyes.ColdFish>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000473 RID: 1139
		public sealed class KindFish : IState
		{
			// Token: 0x17000B91 RID: 2961
			// (get) Token: 0x0600378E RID: 14222 RVA: 0x000649D9 File Offset: 0x00062BD9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600378F RID: 14223 RVA: 0x000649E1 File Offset: 0x00062BE1
			internal KindFish(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003790 RID: 14224 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003791 RID: 14225 RVA: 0x000649F9 File Offset: 0x00062BF9
			internal static AxieAquaticEyes.KindFish Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticEyes.KindFish kindFish = new AxieAquaticEyes.KindFish(path);
				kindFish.Replace(reader, false);
				return kindFish;
			}

			// Token: 0x06003792 RID: 14226 RVA: 0x00064A0C File Offset: 0x00062C0C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003793 RID: 14227 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003794 RID: 14228 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003795 RID: 14229 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003796 RID: 14230 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003797 RID: 14231 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003798 RID: 14232 RVA: 0x00064A24 File Offset: 0x00062C24
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticEyes.KindFish>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticEyes.KindFish> e = new FieldUpdateEventArgs<TValue, AxieAquaticEyes.KindFish>(tag, newValue, oldValue, this);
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
