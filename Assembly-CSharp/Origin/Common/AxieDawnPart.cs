using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200056E RID: 1390
	public sealed class AxieDawnPart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x060045CA RID: 17866 RVA: 0x000756E9 File Offset: 0x000738E9
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x060045CB RID: 17867 RVA: 0x000756F1 File Offset: 0x000738F1
		// (set) Token: 0x060045CC RID: 17868 RVA: 0x000756F9 File Offset: 0x000738F9
		public uint Tag { get; set; }

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x060045CD RID: 17869 RVA: 0x00075702 File Offset: 0x00073902
		// (set) Token: 0x060045CE RID: 17870 RVA: 0x0007570A File Offset: 0x0007390A
		public IState Variant { get; set; }

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x060045CF RID: 17871 RVA: 0x00075713 File Offset: 0x00073913
		[JsonIgnore]
		public AxieDawnPart.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxieDawnPart.Eyes;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x060045D0 RID: 17872 RVA: 0x00075720 File Offset: 0x00073920
		[JsonIgnore]
		public AxieDawnPart.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxieDawnPart.Ears;
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x060045D1 RID: 17873 RVA: 0x0007572D File Offset: 0x0007392D
		[JsonIgnore]
		public AxieDawnPart.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxieDawnPart.Mouth;
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x060045D2 RID: 17874 RVA: 0x0007573A File Offset: 0x0007393A
		[JsonIgnore]
		public AxieDawnPart.Horn HornVariant
		{
			get
			{
				return this.Variant as AxieDawnPart.Horn;
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x060045D3 RID: 17875 RVA: 0x00075747 File Offset: 0x00073947
		[JsonIgnore]
		public AxieDawnPart.Back BackVariant
		{
			get
			{
				return this.Variant as AxieDawnPart.Back;
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x060045D4 RID: 17876 RVA: 0x00075754 File Offset: 0x00073954
		[JsonIgnore]
		public AxieDawnPart.Tail TailVariant
		{
			get
			{
				return this.Variant as AxieDawnPart.Tail;
			}
		}

		// Token: 0x060045D5 RID: 17877 RVA: 0x00075761 File Offset: 0x00073961
		public AxieDawnPart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060045D6 RID: 17878 RVA: 0x0007576C File Offset: 0x0007396C
		public AxieDawnPart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieDawnPart.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieDawnPart.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieDawnPart.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieDawnPart.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieDawnPart.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieDawnPart.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxieDawnPart.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x060045D7 RID: 17879 RVA: 0x00075860 File Offset: 0x00073A60
		public static AxieDawnPart NewEyes(Path path = null)
		{
			return new AxieDawnPart(path, 0U);
		}

		// Token: 0x060045D8 RID: 17880 RVA: 0x00075869 File Offset: 0x00073A69
		public static AxieDawnPart NewEars(Path path = null)
		{
			return new AxieDawnPart(path, 1U);
		}

		// Token: 0x060045D9 RID: 17881 RVA: 0x00075872 File Offset: 0x00073A72
		public static AxieDawnPart NewMouth(Path path = null)
		{
			return new AxieDawnPart(path, 2U);
		}

		// Token: 0x060045DA RID: 17882 RVA: 0x0007587B File Offset: 0x00073A7B
		public static AxieDawnPart NewHorn(Path path = null)
		{
			return new AxieDawnPart(path, 3U);
		}

		// Token: 0x060045DB RID: 17883 RVA: 0x00075884 File Offset: 0x00073A84
		public static AxieDawnPart NewBack(Path path = null)
		{
			return new AxieDawnPart(path, 4U);
		}

		// Token: 0x060045DC RID: 17884 RVA: 0x0007588D File Offset: 0x00073A8D
		public static AxieDawnPart NewTail(Path path = null)
		{
			return new AxieDawnPart(path, 5U);
		}

		// Token: 0x1400028E RID: 654
		// (add) Token: 0x060045DD RID: 17885 RVA: 0x00075898 File Offset: 0x00073A98
		// (remove) Token: 0x060045DE RID: 17886 RVA: 0x000758CC File Offset: 0x00073ACC
		public static event EventHandler<VariantUpdateEventArgs<AxieDawnPart>> OnUpdate;

		// Token: 0x060045DF RID: 17887 RVA: 0x000758FF File Offset: 0x00073AFF
		public static void ClearUpdateHandlers()
		{
			AxieDawnPart.OnUpdate = null;
		}

		// Token: 0x060045E0 RID: 17888 RVA: 0x00075907 File Offset: 0x00073B07
		public static AxieDawnPart Deserialize(IReader reader, Path path = null)
		{
			AxieDawnPart axieDawnPart = new AxieDawnPart(path);
			axieDawnPart.Replace(reader, false);
			return axieDawnPart;
		}

		// Token: 0x060045E1 RID: 17889 RVA: 0x00075918 File Offset: 0x00073B18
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
			default:
				return null;
			}
		}

		// Token: 0x060045E2 RID: 17890 RVA: 0x00075978 File Offset: 0x00073B78
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060045E3 RID: 17891 RVA: 0x0007598C File Offset: 0x00073B8C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieDawnPart.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieDawnPart.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieDawnPart.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieDawnPart.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieDawnPart.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieDawnPart.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x060045E4 RID: 17892 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060045E5 RID: 17893 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060045E6 RID: 17894 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060045E7 RID: 17895 RVA: 0x00075A6C File Offset: 0x00073C6C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDawnPart> e = new VariantUpdateEventArgs<AxieDawnPart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDawnPart>> onUpdate = AxieDawnPart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060045E8 RID: 17896 RVA: 0x00074785 File Offset: 0x00072985
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDawn(null);
		}

		// Token: 0x060045E9 RID: 17897 RVA: 0x00075AB4 File Offset: 0x00073CB4
		public AxiePartType PartType()
		{
			switch (this.Tag)
			{
			case 0U:
				return AxiePartType.NewEyes(null);
			case 1U:
				return AxiePartType.NewEars(null);
			case 2U:
				return AxiePartType.NewMouth(null);
			case 3U:
				return AxiePartType.NewHorn(null);
			case 4U:
				return AxiePartType.NewBack(null);
			case 5U:
				return AxiePartType.NewTail(null);
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x060045EA RID: 17898 RVA: 0x00075B1C File Offset: 0x00073D1C
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieDawnPart.Eyes).F0.PartValue();
			case 1U:
				return (this.Variant as AxieDawnPart.Ears).F0.PartValue();
			case 2U:
				return (this.Variant as AxieDawnPart.Mouth).F0.PartValue();
			case 3U:
				return (this.Variant as AxieDawnPart.Horn).F0.PartValue();
			case 4U:
				return (this.Variant as AxieDawnPart.Back).F0.PartValue();
			case 5U:
				return (this.Variant as AxieDawnPart.Tail).F0.PartValue();
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x0400148F RID: 5263
		public const uint EyesTag = 0U;

		// Token: 0x04001490 RID: 5264
		public const uint EarsTag = 1U;

		// Token: 0x04001491 RID: 5265
		public const uint MouthTag = 2U;

		// Token: 0x04001492 RID: 5266
		public const uint HornTag = 3U;

		// Token: 0x04001493 RID: 5267
		public const uint BackTag = 4U;

		// Token: 0x04001494 RID: 5268
		public const uint TailTag = 5U;

		// Token: 0x0200056F RID: 1391
		public sealed class Eyes : IState
		{
			// Token: 0x17000DC8 RID: 3528
			// (get) Token: 0x060045EB RID: 17899 RVA: 0x00075BE1 File Offset: 0x00073DE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000DC9 RID: 3529
			// (get) Token: 0x060045EC RID: 17900 RVA: 0x00075BE9 File Offset: 0x00073DE9
			// (set) Token: 0x060045ED RID: 17901 RVA: 0x00075BF1 File Offset: 0x00073DF1
			public AxieDawnEyes F0 { get; set; }

			// Token: 0x060045EE RID: 17902 RVA: 0x00075BFA File Offset: 0x00073DFA
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDawnEyes(this.Path.GetNested(0U));
			}

			// Token: 0x1400028F RID: 655
			// (add) Token: 0x060045EF RID: 17903 RVA: 0x00075C2C File Offset: 0x00073E2C
			// (remove) Token: 0x060045F0 RID: 17904 RVA: 0x00075C60 File Offset: 0x00073E60
			public static event EventHandler<FieldUpdateEventArgs<AxieDawnEyes, AxieDawnPart.Eyes>> OnF0Update;

			// Token: 0x060045F1 RID: 17905 RVA: 0x00075C93 File Offset: 0x00073E93
			public static void ClearF0UpdateHandlers()
			{
				AxieDawnPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060045F2 RID: 17906 RVA: 0x00075C93 File Offset: 0x00073E93
			public static void ClearUpdateHandlers()
			{
				AxieDawnPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060045F3 RID: 17907 RVA: 0x00075C9B File Offset: 0x00073E9B
			internal static AxieDawnPart.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxieDawnPart.Eyes eyes = new AxieDawnPart.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x060045F4 RID: 17908 RVA: 0x00075CAC File Offset: 0x00073EAC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060045F5 RID: 17909 RVA: 0x00075CCC File Offset: 0x00073ECC
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060045F6 RID: 17910 RVA: 0x00075CD9 File Offset: 0x00073ED9
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDawnEyes>(0U, AxieDawnEyes.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDawnPart.Eyes.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060045F7 RID: 17911 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045F8 RID: 17912 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045F9 RID: 17913 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045FA RID: 17914 RVA: 0x00075D14 File Offset: 0x00073F14
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnPart.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnPart.Eyes> e = new FieldUpdateEventArgs<TValue, AxieDawnPart.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000570 RID: 1392
		public sealed class Ears : IState
		{
			// Token: 0x17000DCA RID: 3530
			// (get) Token: 0x060045FB RID: 17915 RVA: 0x00075D3D File Offset: 0x00073F3D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000DCB RID: 3531
			// (get) Token: 0x060045FC RID: 17916 RVA: 0x00075D45 File Offset: 0x00073F45
			// (set) Token: 0x060045FD RID: 17917 RVA: 0x00075D4D File Offset: 0x00073F4D
			public AxieDawnEars F0 { get; set; }

			// Token: 0x060045FE RID: 17918 RVA: 0x00075D56 File Offset: 0x00073F56
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDawnEars(this.Path.GetNested(0U));
			}

			// Token: 0x14000290 RID: 656
			// (add) Token: 0x060045FF RID: 17919 RVA: 0x00075D88 File Offset: 0x00073F88
			// (remove) Token: 0x06004600 RID: 17920 RVA: 0x00075DBC File Offset: 0x00073FBC
			public static event EventHandler<FieldUpdateEventArgs<AxieDawnEars, AxieDawnPart.Ears>> OnF0Update;

			// Token: 0x06004601 RID: 17921 RVA: 0x00075DEF File Offset: 0x00073FEF
			public static void ClearF0UpdateHandlers()
			{
				AxieDawnPart.Ears.OnF0Update = null;
			}

			// Token: 0x06004602 RID: 17922 RVA: 0x00075DEF File Offset: 0x00073FEF
			public static void ClearUpdateHandlers()
			{
				AxieDawnPart.Ears.OnF0Update = null;
			}

			// Token: 0x06004603 RID: 17923 RVA: 0x00075DF7 File Offset: 0x00073FF7
			internal static AxieDawnPart.Ears Deserialize(IReader reader, Path path = null)
			{
				AxieDawnPart.Ears ears = new AxieDawnPart.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x06004604 RID: 17924 RVA: 0x00075E08 File Offset: 0x00074008
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004605 RID: 17925 RVA: 0x00075E28 File Offset: 0x00074028
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004606 RID: 17926 RVA: 0x00075E35 File Offset: 0x00074035
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDawnEars>(0U, AxieDawnEars.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDawnPart.Ears.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004607 RID: 17927 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004608 RID: 17928 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004609 RID: 17929 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600460A RID: 17930 RVA: 0x00075E70 File Offset: 0x00074070
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnPart.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnPart.Ears> e = new FieldUpdateEventArgs<TValue, AxieDawnPart.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000571 RID: 1393
		public sealed class Mouth : IState
		{
			// Token: 0x17000DCC RID: 3532
			// (get) Token: 0x0600460B RID: 17931 RVA: 0x00075E99 File Offset: 0x00074099
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000DCD RID: 3533
			// (get) Token: 0x0600460C RID: 17932 RVA: 0x00075EA1 File Offset: 0x000740A1
			// (set) Token: 0x0600460D RID: 17933 RVA: 0x00075EA9 File Offset: 0x000740A9
			public AxieDawnMouth F0 { get; set; }

			// Token: 0x0600460E RID: 17934 RVA: 0x00075EB2 File Offset: 0x000740B2
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDawnMouth(this.Path.GetNested(0U));
			}

			// Token: 0x14000291 RID: 657
			// (add) Token: 0x0600460F RID: 17935 RVA: 0x00075EE4 File Offset: 0x000740E4
			// (remove) Token: 0x06004610 RID: 17936 RVA: 0x00075F18 File Offset: 0x00074118
			public static event EventHandler<FieldUpdateEventArgs<AxieDawnMouth, AxieDawnPart.Mouth>> OnF0Update;

			// Token: 0x06004611 RID: 17937 RVA: 0x00075F4B File Offset: 0x0007414B
			public static void ClearF0UpdateHandlers()
			{
				AxieDawnPart.Mouth.OnF0Update = null;
			}

			// Token: 0x06004612 RID: 17938 RVA: 0x00075F4B File Offset: 0x0007414B
			public static void ClearUpdateHandlers()
			{
				AxieDawnPart.Mouth.OnF0Update = null;
			}

			// Token: 0x06004613 RID: 17939 RVA: 0x00075F53 File Offset: 0x00074153
			internal static AxieDawnPart.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxieDawnPart.Mouth mouth = new AxieDawnPart.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x06004614 RID: 17940 RVA: 0x00075F64 File Offset: 0x00074164
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004615 RID: 17941 RVA: 0x00075F84 File Offset: 0x00074184
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004616 RID: 17942 RVA: 0x00075F91 File Offset: 0x00074191
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDawnMouth>(0U, AxieDawnMouth.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDawnPart.Mouth.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004617 RID: 17943 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004618 RID: 17944 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004619 RID: 17945 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600461A RID: 17946 RVA: 0x00075FCC File Offset: 0x000741CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnPart.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnPart.Mouth> e = new FieldUpdateEventArgs<TValue, AxieDawnPart.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000572 RID: 1394
		public sealed class Horn : IState
		{
			// Token: 0x17000DCE RID: 3534
			// (get) Token: 0x0600461B RID: 17947 RVA: 0x00075FF5 File Offset: 0x000741F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000DCF RID: 3535
			// (get) Token: 0x0600461C RID: 17948 RVA: 0x00075FFD File Offset: 0x000741FD
			// (set) Token: 0x0600461D RID: 17949 RVA: 0x00076005 File Offset: 0x00074205
			public AxieDawnHorn F0 { get; set; }

			// Token: 0x0600461E RID: 17950 RVA: 0x0007600E File Offset: 0x0007420E
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDawnHorn(this.Path.GetNested(0U));
			}

			// Token: 0x14000292 RID: 658
			// (add) Token: 0x0600461F RID: 17951 RVA: 0x00076040 File Offset: 0x00074240
			// (remove) Token: 0x06004620 RID: 17952 RVA: 0x00076074 File Offset: 0x00074274
			public static event EventHandler<FieldUpdateEventArgs<AxieDawnHorn, AxieDawnPart.Horn>> OnF0Update;

			// Token: 0x06004621 RID: 17953 RVA: 0x000760A7 File Offset: 0x000742A7
			public static void ClearF0UpdateHandlers()
			{
				AxieDawnPart.Horn.OnF0Update = null;
			}

			// Token: 0x06004622 RID: 17954 RVA: 0x000760A7 File Offset: 0x000742A7
			public static void ClearUpdateHandlers()
			{
				AxieDawnPart.Horn.OnF0Update = null;
			}

			// Token: 0x06004623 RID: 17955 RVA: 0x000760AF File Offset: 0x000742AF
			internal static AxieDawnPart.Horn Deserialize(IReader reader, Path path = null)
			{
				AxieDawnPart.Horn horn = new AxieDawnPart.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x06004624 RID: 17956 RVA: 0x000760C0 File Offset: 0x000742C0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004625 RID: 17957 RVA: 0x000760E0 File Offset: 0x000742E0
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004626 RID: 17958 RVA: 0x000760ED File Offset: 0x000742ED
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDawnHorn>(0U, AxieDawnHorn.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDawnPart.Horn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004627 RID: 17959 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004628 RID: 17960 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004629 RID: 17961 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600462A RID: 17962 RVA: 0x00076128 File Offset: 0x00074328
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnPart.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnPart.Horn> e = new FieldUpdateEventArgs<TValue, AxieDawnPart.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000573 RID: 1395
		public sealed class Back : IState
		{
			// Token: 0x17000DD0 RID: 3536
			// (get) Token: 0x0600462B RID: 17963 RVA: 0x00076151 File Offset: 0x00074351
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000DD1 RID: 3537
			// (get) Token: 0x0600462C RID: 17964 RVA: 0x00076159 File Offset: 0x00074359
			// (set) Token: 0x0600462D RID: 17965 RVA: 0x00076161 File Offset: 0x00074361
			public AxieDawnBack F0 { get; set; }

			// Token: 0x0600462E RID: 17966 RVA: 0x0007616A File Offset: 0x0007436A
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDawnBack(this.Path.GetNested(0U));
			}

			// Token: 0x14000293 RID: 659
			// (add) Token: 0x0600462F RID: 17967 RVA: 0x0007619C File Offset: 0x0007439C
			// (remove) Token: 0x06004630 RID: 17968 RVA: 0x000761D0 File Offset: 0x000743D0
			public static event EventHandler<FieldUpdateEventArgs<AxieDawnBack, AxieDawnPart.Back>> OnF0Update;

			// Token: 0x06004631 RID: 17969 RVA: 0x00076203 File Offset: 0x00074403
			public static void ClearF0UpdateHandlers()
			{
				AxieDawnPart.Back.OnF0Update = null;
			}

			// Token: 0x06004632 RID: 17970 RVA: 0x00076203 File Offset: 0x00074403
			public static void ClearUpdateHandlers()
			{
				AxieDawnPart.Back.OnF0Update = null;
			}

			// Token: 0x06004633 RID: 17971 RVA: 0x0007620B File Offset: 0x0007440B
			internal static AxieDawnPart.Back Deserialize(IReader reader, Path path = null)
			{
				AxieDawnPart.Back back = new AxieDawnPart.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x06004634 RID: 17972 RVA: 0x0007621C File Offset: 0x0007441C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004635 RID: 17973 RVA: 0x0007623C File Offset: 0x0007443C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004636 RID: 17974 RVA: 0x00076249 File Offset: 0x00074449
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDawnBack>(0U, AxieDawnBack.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDawnPart.Back.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004637 RID: 17975 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004638 RID: 17976 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004639 RID: 17977 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600463A RID: 17978 RVA: 0x00076284 File Offset: 0x00074484
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnPart.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnPart.Back> e = new FieldUpdateEventArgs<TValue, AxieDawnPart.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000574 RID: 1396
		public sealed class Tail : IState
		{
			// Token: 0x17000DD2 RID: 3538
			// (get) Token: 0x0600463B RID: 17979 RVA: 0x000762AD File Offset: 0x000744AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000DD3 RID: 3539
			// (get) Token: 0x0600463C RID: 17980 RVA: 0x000762B5 File Offset: 0x000744B5
			// (set) Token: 0x0600463D RID: 17981 RVA: 0x000762BD File Offset: 0x000744BD
			public AxieDawnTail F0 { get; set; }

			// Token: 0x0600463E RID: 17982 RVA: 0x000762C6 File Offset: 0x000744C6
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDawnTail(this.Path.GetNested(0U));
			}

			// Token: 0x14000294 RID: 660
			// (add) Token: 0x0600463F RID: 17983 RVA: 0x000762F8 File Offset: 0x000744F8
			// (remove) Token: 0x06004640 RID: 17984 RVA: 0x0007632C File Offset: 0x0007452C
			public static event EventHandler<FieldUpdateEventArgs<AxieDawnTail, AxieDawnPart.Tail>> OnF0Update;

			// Token: 0x06004641 RID: 17985 RVA: 0x0007635F File Offset: 0x0007455F
			public static void ClearF0UpdateHandlers()
			{
				AxieDawnPart.Tail.OnF0Update = null;
			}

			// Token: 0x06004642 RID: 17986 RVA: 0x0007635F File Offset: 0x0007455F
			public static void ClearUpdateHandlers()
			{
				AxieDawnPart.Tail.OnF0Update = null;
			}

			// Token: 0x06004643 RID: 17987 RVA: 0x00076367 File Offset: 0x00074567
			internal static AxieDawnPart.Tail Deserialize(IReader reader, Path path = null)
			{
				AxieDawnPart.Tail tail = new AxieDawnPart.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x06004644 RID: 17988 RVA: 0x00076378 File Offset: 0x00074578
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004645 RID: 17989 RVA: 0x00076398 File Offset: 0x00074598
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004646 RID: 17990 RVA: 0x000763A5 File Offset: 0x000745A5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDawnTail>(0U, AxieDawnTail.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDawnPart.Tail.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004647 RID: 17991 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004648 RID: 17992 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004649 RID: 17993 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600464A RID: 17994 RVA: 0x000763E0 File Offset: 0x000745E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnPart.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnPart.Tail> e = new FieldUpdateEventArgs<TValue, AxieDawnPart.Tail>(tag, newValue, oldValue, this);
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
