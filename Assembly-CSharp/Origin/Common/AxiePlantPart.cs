using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005FA RID: 1530
	public sealed class AxiePlantPart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06004E3A RID: 20026 RVA: 0x0007FFFD File Offset: 0x0007E1FD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06004E3B RID: 20027 RVA: 0x00080005 File Offset: 0x0007E205
		// (set) Token: 0x06004E3C RID: 20028 RVA: 0x0008000D File Offset: 0x0007E20D
		public uint Tag { get; set; }

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06004E3D RID: 20029 RVA: 0x00080016 File Offset: 0x0007E216
		// (set) Token: 0x06004E3E RID: 20030 RVA: 0x0008001E File Offset: 0x0007E21E
		public IState Variant { get; set; }

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06004E3F RID: 20031 RVA: 0x00080027 File Offset: 0x0007E227
		[JsonIgnore]
		public AxiePlantPart.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxiePlantPart.Eyes;
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06004E40 RID: 20032 RVA: 0x00080034 File Offset: 0x0007E234
		[JsonIgnore]
		public AxiePlantPart.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxiePlantPart.Ears;
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06004E41 RID: 20033 RVA: 0x00080041 File Offset: 0x0007E241
		[JsonIgnore]
		public AxiePlantPart.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxiePlantPart.Mouth;
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06004E42 RID: 20034 RVA: 0x0008004E File Offset: 0x0007E24E
		[JsonIgnore]
		public AxiePlantPart.Horn HornVariant
		{
			get
			{
				return this.Variant as AxiePlantPart.Horn;
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06004E43 RID: 20035 RVA: 0x0008005B File Offset: 0x0007E25B
		[JsonIgnore]
		public AxiePlantPart.Back BackVariant
		{
			get
			{
				return this.Variant as AxiePlantPart.Back;
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06004E44 RID: 20036 RVA: 0x00080068 File Offset: 0x0007E268
		[JsonIgnore]
		public AxiePlantPart.Tail TailVariant
		{
			get
			{
				return this.Variant as AxiePlantPart.Tail;
			}
		}

		// Token: 0x06004E45 RID: 20037 RVA: 0x00080075 File Offset: 0x0007E275
		public AxiePlantPart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004E46 RID: 20038 RVA: 0x00080080 File Offset: 0x0007E280
		public AxiePlantPart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxiePlantPart.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxiePlantPart.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxiePlantPart.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxiePlantPart.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxiePlantPart.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxiePlantPart.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxiePlantPart.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06004E47 RID: 20039 RVA: 0x00080174 File Offset: 0x0007E374
		public static AxiePlantPart NewEyes(Path path = null)
		{
			return new AxiePlantPart(path, 0U);
		}

		// Token: 0x06004E48 RID: 20040 RVA: 0x0008017D File Offset: 0x0007E37D
		public static AxiePlantPart NewEars(Path path = null)
		{
			return new AxiePlantPart(path, 1U);
		}

		// Token: 0x06004E49 RID: 20041 RVA: 0x00080186 File Offset: 0x0007E386
		public static AxiePlantPart NewMouth(Path path = null)
		{
			return new AxiePlantPart(path, 2U);
		}

		// Token: 0x06004E4A RID: 20042 RVA: 0x0008018F File Offset: 0x0007E38F
		public static AxiePlantPart NewHorn(Path path = null)
		{
			return new AxiePlantPart(path, 3U);
		}

		// Token: 0x06004E4B RID: 20043 RVA: 0x00080198 File Offset: 0x0007E398
		public static AxiePlantPart NewBack(Path path = null)
		{
			return new AxiePlantPart(path, 4U);
		}

		// Token: 0x06004E4C RID: 20044 RVA: 0x000801A1 File Offset: 0x0007E3A1
		public static AxiePlantPart NewTail(Path path = null)
		{
			return new AxiePlantPart(path, 5U);
		}

		// Token: 0x140002C5 RID: 709
		// (add) Token: 0x06004E4D RID: 20045 RVA: 0x000801AC File Offset: 0x0007E3AC
		// (remove) Token: 0x06004E4E RID: 20046 RVA: 0x000801E0 File Offset: 0x0007E3E0
		public static event EventHandler<VariantUpdateEventArgs<AxiePlantPart>> OnUpdate;

		// Token: 0x06004E4F RID: 20047 RVA: 0x00080213 File Offset: 0x0007E413
		public static void ClearUpdateHandlers()
		{
			AxiePlantPart.OnUpdate = null;
		}

		// Token: 0x06004E50 RID: 20048 RVA: 0x0008021B File Offset: 0x0007E41B
		public static AxiePlantPart Deserialize(IReader reader, Path path = null)
		{
			AxiePlantPart axiePlantPart = new AxiePlantPart(path);
			axiePlantPart.Replace(reader, false);
			return axiePlantPart;
		}

		// Token: 0x06004E51 RID: 20049 RVA: 0x0008022C File Offset: 0x0007E42C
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

		// Token: 0x06004E52 RID: 20050 RVA: 0x0008028C File Offset: 0x0007E48C
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004E53 RID: 20051 RVA: 0x000802A0 File Offset: 0x0007E4A0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxiePlantPart.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxiePlantPart.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxiePlantPart.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxiePlantPart.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxiePlantPart.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxiePlantPart.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06004E54 RID: 20052 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004E55 RID: 20053 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004E56 RID: 20054 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004E57 RID: 20055 RVA: 0x00080380 File Offset: 0x0007E580
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxiePlantPart> e = new VariantUpdateEventArgs<AxiePlantPart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxiePlantPart>> onUpdate = AxiePlantPart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004E58 RID: 20056 RVA: 0x0007D6A9 File Offset: 0x0007B8A9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewPlant(null);
		}

		// Token: 0x06004E59 RID: 20057 RVA: 0x000803C8 File Offset: 0x0007E5C8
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

		// Token: 0x06004E5A RID: 20058 RVA: 0x00080430 File Offset: 0x0007E630
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxiePlantPart.Eyes).F0.PartValue();
			case 1U:
				return (this.Variant as AxiePlantPart.Ears).F0.PartValue();
			case 2U:
				return (this.Variant as AxiePlantPart.Mouth).F0.PartValue();
			case 3U:
				return (this.Variant as AxiePlantPart.Horn).F0.PartValue();
			case 4U:
				return (this.Variant as AxiePlantPart.Back).F0.PartValue();
			case 5U:
				return (this.Variant as AxiePlantPart.Tail).F0.PartValue();
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x06004E5B RID: 20059 RVA: 0x000804F8 File Offset: 0x0007E6F8
		public string PartName()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxiePlantPart.Eyes).F0.Variant.GetType().Name;
			case 1U:
				return (this.Variant as AxiePlantPart.Ears).F0.Variant.GetType().Name;
			case 2U:
				return (this.Variant as AxiePlantPart.Mouth).F0.Variant.GetType().Name;
			case 3U:
				return (this.Variant as AxiePlantPart.Horn).F0.Variant.GetType().Name;
			case 4U:
				return (this.Variant as AxiePlantPart.Back).F0.Variant.GetType().Name;
			case 5U:
				return (this.Variant as AxiePlantPart.Tail).F0.Variant.GetType().Name;
			default:
				return "Unknown";
			}
		}

		// Token: 0x04001613 RID: 5651
		public const uint EyesTag = 0U;

		// Token: 0x04001614 RID: 5652
		public const uint EarsTag = 1U;

		// Token: 0x04001615 RID: 5653
		public const uint MouthTag = 2U;

		// Token: 0x04001616 RID: 5654
		public const uint HornTag = 3U;

		// Token: 0x04001617 RID: 5655
		public const uint BackTag = 4U;

		// Token: 0x04001618 RID: 5656
		public const uint TailTag = 5U;

		// Token: 0x020005FB RID: 1531
		public sealed class Eyes : IState
		{
			// Token: 0x17000F16 RID: 3862
			// (get) Token: 0x06004E5C RID: 20060 RVA: 0x000805F4 File Offset: 0x0007E7F4
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000F17 RID: 3863
			// (get) Token: 0x06004E5D RID: 20061 RVA: 0x000805FC File Offset: 0x0007E7FC
			// (set) Token: 0x06004E5E RID: 20062 RVA: 0x00080604 File Offset: 0x0007E804
			public AxiePlantEyes F0 { get; set; }

			// Token: 0x06004E5F RID: 20063 RVA: 0x0008060D File Offset: 0x0007E80D
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxiePlantEyes(this.Path.GetNested(0U));
			}

			// Token: 0x140002C6 RID: 710
			// (add) Token: 0x06004E60 RID: 20064 RVA: 0x0008063C File Offset: 0x0007E83C
			// (remove) Token: 0x06004E61 RID: 20065 RVA: 0x00080670 File Offset: 0x0007E870
			public static event EventHandler<FieldUpdateEventArgs<AxiePlantEyes, AxiePlantPart.Eyes>> OnF0Update;

			// Token: 0x06004E62 RID: 20066 RVA: 0x000806A3 File Offset: 0x0007E8A3
			public static void ClearF0UpdateHandlers()
			{
				AxiePlantPart.Eyes.OnF0Update = null;
			}

			// Token: 0x06004E63 RID: 20067 RVA: 0x000806A3 File Offset: 0x0007E8A3
			public static void ClearUpdateHandlers()
			{
				AxiePlantPart.Eyes.OnF0Update = null;
			}

			// Token: 0x06004E64 RID: 20068 RVA: 0x000806AB File Offset: 0x0007E8AB
			internal static AxiePlantPart.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxiePlantPart.Eyes eyes = new AxiePlantPart.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x06004E65 RID: 20069 RVA: 0x000806BC File Offset: 0x0007E8BC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004E66 RID: 20070 RVA: 0x000806DC File Offset: 0x0007E8DC
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004E67 RID: 20071 RVA: 0x000806E9 File Offset: 0x0007E8E9
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxiePlantEyes>(0U, AxiePlantEyes.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePlantPart.Eyes.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004E68 RID: 20072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E69 RID: 20073 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E6A RID: 20074 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E6B RID: 20075 RVA: 0x00080724 File Offset: 0x0007E924
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantPart.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantPart.Eyes> e = new FieldUpdateEventArgs<TValue, AxiePlantPart.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005FC RID: 1532
		public sealed class Ears : IState
		{
			// Token: 0x17000F18 RID: 3864
			// (get) Token: 0x06004E6C RID: 20076 RVA: 0x0008074D File Offset: 0x0007E94D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000F19 RID: 3865
			// (get) Token: 0x06004E6D RID: 20077 RVA: 0x00080755 File Offset: 0x0007E955
			// (set) Token: 0x06004E6E RID: 20078 RVA: 0x0008075D File Offset: 0x0007E95D
			public AxiePlantEars F0 { get; set; }

			// Token: 0x06004E6F RID: 20079 RVA: 0x00080766 File Offset: 0x0007E966
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxiePlantEars(this.Path.GetNested(0U));
			}

			// Token: 0x140002C7 RID: 711
			// (add) Token: 0x06004E70 RID: 20080 RVA: 0x00080798 File Offset: 0x0007E998
			// (remove) Token: 0x06004E71 RID: 20081 RVA: 0x000807CC File Offset: 0x0007E9CC
			public static event EventHandler<FieldUpdateEventArgs<AxiePlantEars, AxiePlantPart.Ears>> OnF0Update;

			// Token: 0x06004E72 RID: 20082 RVA: 0x000807FF File Offset: 0x0007E9FF
			public static void ClearF0UpdateHandlers()
			{
				AxiePlantPart.Ears.OnF0Update = null;
			}

			// Token: 0x06004E73 RID: 20083 RVA: 0x000807FF File Offset: 0x0007E9FF
			public static void ClearUpdateHandlers()
			{
				AxiePlantPart.Ears.OnF0Update = null;
			}

			// Token: 0x06004E74 RID: 20084 RVA: 0x00080807 File Offset: 0x0007EA07
			internal static AxiePlantPart.Ears Deserialize(IReader reader, Path path = null)
			{
				AxiePlantPart.Ears ears = new AxiePlantPart.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x06004E75 RID: 20085 RVA: 0x00080818 File Offset: 0x0007EA18
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004E76 RID: 20086 RVA: 0x00080838 File Offset: 0x0007EA38
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004E77 RID: 20087 RVA: 0x00080845 File Offset: 0x0007EA45
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxiePlantEars>(0U, AxiePlantEars.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePlantPart.Ears.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004E78 RID: 20088 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E79 RID: 20089 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E7A RID: 20090 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E7B RID: 20091 RVA: 0x00080880 File Offset: 0x0007EA80
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantPart.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantPart.Ears> e = new FieldUpdateEventArgs<TValue, AxiePlantPart.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005FD RID: 1533
		public sealed class Mouth : IState
		{
			// Token: 0x17000F1A RID: 3866
			// (get) Token: 0x06004E7C RID: 20092 RVA: 0x000808A9 File Offset: 0x0007EAA9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000F1B RID: 3867
			// (get) Token: 0x06004E7D RID: 20093 RVA: 0x000808B1 File Offset: 0x0007EAB1
			// (set) Token: 0x06004E7E RID: 20094 RVA: 0x000808B9 File Offset: 0x0007EAB9
			public AxiePlantMouth F0 { get; set; }

			// Token: 0x06004E7F RID: 20095 RVA: 0x000808C2 File Offset: 0x0007EAC2
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxiePlantMouth(this.Path.GetNested(0U));
			}

			// Token: 0x140002C8 RID: 712
			// (add) Token: 0x06004E80 RID: 20096 RVA: 0x000808F4 File Offset: 0x0007EAF4
			// (remove) Token: 0x06004E81 RID: 20097 RVA: 0x00080928 File Offset: 0x0007EB28
			public static event EventHandler<FieldUpdateEventArgs<AxiePlantMouth, AxiePlantPart.Mouth>> OnF0Update;

			// Token: 0x06004E82 RID: 20098 RVA: 0x0008095B File Offset: 0x0007EB5B
			public static void ClearF0UpdateHandlers()
			{
				AxiePlantPart.Mouth.OnF0Update = null;
			}

			// Token: 0x06004E83 RID: 20099 RVA: 0x0008095B File Offset: 0x0007EB5B
			public static void ClearUpdateHandlers()
			{
				AxiePlantPart.Mouth.OnF0Update = null;
			}

			// Token: 0x06004E84 RID: 20100 RVA: 0x00080963 File Offset: 0x0007EB63
			internal static AxiePlantPart.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxiePlantPart.Mouth mouth = new AxiePlantPart.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x06004E85 RID: 20101 RVA: 0x00080974 File Offset: 0x0007EB74
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004E86 RID: 20102 RVA: 0x00080994 File Offset: 0x0007EB94
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004E87 RID: 20103 RVA: 0x000809A1 File Offset: 0x0007EBA1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxiePlantMouth>(0U, AxiePlantMouth.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePlantPart.Mouth.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004E88 RID: 20104 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E89 RID: 20105 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E8A RID: 20106 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E8B RID: 20107 RVA: 0x000809DC File Offset: 0x0007EBDC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantPart.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantPart.Mouth> e = new FieldUpdateEventArgs<TValue, AxiePlantPart.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005FE RID: 1534
		public sealed class Horn : IState
		{
			// Token: 0x17000F1C RID: 3868
			// (get) Token: 0x06004E8C RID: 20108 RVA: 0x00080A05 File Offset: 0x0007EC05
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000F1D RID: 3869
			// (get) Token: 0x06004E8D RID: 20109 RVA: 0x00080A0D File Offset: 0x0007EC0D
			// (set) Token: 0x06004E8E RID: 20110 RVA: 0x00080A15 File Offset: 0x0007EC15
			public AxiePlantHorn F0 { get; set; }

			// Token: 0x06004E8F RID: 20111 RVA: 0x00080A1E File Offset: 0x0007EC1E
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxiePlantHorn(this.Path.GetNested(0U));
			}

			// Token: 0x140002C9 RID: 713
			// (add) Token: 0x06004E90 RID: 20112 RVA: 0x00080A50 File Offset: 0x0007EC50
			// (remove) Token: 0x06004E91 RID: 20113 RVA: 0x00080A84 File Offset: 0x0007EC84
			public static event EventHandler<FieldUpdateEventArgs<AxiePlantHorn, AxiePlantPart.Horn>> OnF0Update;

			// Token: 0x06004E92 RID: 20114 RVA: 0x00080AB7 File Offset: 0x0007ECB7
			public static void ClearF0UpdateHandlers()
			{
				AxiePlantPart.Horn.OnF0Update = null;
			}

			// Token: 0x06004E93 RID: 20115 RVA: 0x00080AB7 File Offset: 0x0007ECB7
			public static void ClearUpdateHandlers()
			{
				AxiePlantPart.Horn.OnF0Update = null;
			}

			// Token: 0x06004E94 RID: 20116 RVA: 0x00080ABF File Offset: 0x0007ECBF
			internal static AxiePlantPart.Horn Deserialize(IReader reader, Path path = null)
			{
				AxiePlantPart.Horn horn = new AxiePlantPart.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x06004E95 RID: 20117 RVA: 0x00080AD0 File Offset: 0x0007ECD0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004E96 RID: 20118 RVA: 0x00080AF0 File Offset: 0x0007ECF0
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004E97 RID: 20119 RVA: 0x00080AFD File Offset: 0x0007ECFD
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxiePlantHorn>(0U, AxiePlantHorn.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePlantPart.Horn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004E98 RID: 20120 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E99 RID: 20121 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E9A RID: 20122 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004E9B RID: 20123 RVA: 0x00080B38 File Offset: 0x0007ED38
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantPart.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantPart.Horn> e = new FieldUpdateEventArgs<TValue, AxiePlantPart.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005FF RID: 1535
		public sealed class Back : IState
		{
			// Token: 0x17000F1E RID: 3870
			// (get) Token: 0x06004E9C RID: 20124 RVA: 0x00080B61 File Offset: 0x0007ED61
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000F1F RID: 3871
			// (get) Token: 0x06004E9D RID: 20125 RVA: 0x00080B69 File Offset: 0x0007ED69
			// (set) Token: 0x06004E9E RID: 20126 RVA: 0x00080B71 File Offset: 0x0007ED71
			public AxiePlantBack F0 { get; set; }

			// Token: 0x06004E9F RID: 20127 RVA: 0x00080B7A File Offset: 0x0007ED7A
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxiePlantBack(this.Path.GetNested(0U));
			}

			// Token: 0x140002CA RID: 714
			// (add) Token: 0x06004EA0 RID: 20128 RVA: 0x00080BAC File Offset: 0x0007EDAC
			// (remove) Token: 0x06004EA1 RID: 20129 RVA: 0x00080BE0 File Offset: 0x0007EDE0
			public static event EventHandler<FieldUpdateEventArgs<AxiePlantBack, AxiePlantPart.Back>> OnF0Update;

			// Token: 0x06004EA2 RID: 20130 RVA: 0x00080C13 File Offset: 0x0007EE13
			public static void ClearF0UpdateHandlers()
			{
				AxiePlantPart.Back.OnF0Update = null;
			}

			// Token: 0x06004EA3 RID: 20131 RVA: 0x00080C13 File Offset: 0x0007EE13
			public static void ClearUpdateHandlers()
			{
				AxiePlantPart.Back.OnF0Update = null;
			}

			// Token: 0x06004EA4 RID: 20132 RVA: 0x00080C1B File Offset: 0x0007EE1B
			internal static AxiePlantPart.Back Deserialize(IReader reader, Path path = null)
			{
				AxiePlantPart.Back back = new AxiePlantPart.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x06004EA5 RID: 20133 RVA: 0x00080C2C File Offset: 0x0007EE2C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004EA6 RID: 20134 RVA: 0x00080C4C File Offset: 0x0007EE4C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004EA7 RID: 20135 RVA: 0x00080C59 File Offset: 0x0007EE59
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxiePlantBack>(0U, AxiePlantBack.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePlantPart.Back.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004EA8 RID: 20136 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EA9 RID: 20137 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EAA RID: 20138 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EAB RID: 20139 RVA: 0x00080C94 File Offset: 0x0007EE94
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantPart.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantPart.Back> e = new FieldUpdateEventArgs<TValue, AxiePlantPart.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000600 RID: 1536
		public sealed class Tail : IState
		{
			// Token: 0x17000F20 RID: 3872
			// (get) Token: 0x06004EAC RID: 20140 RVA: 0x00080CBD File Offset: 0x0007EEBD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000F21 RID: 3873
			// (get) Token: 0x06004EAD RID: 20141 RVA: 0x00080CC5 File Offset: 0x0007EEC5
			// (set) Token: 0x06004EAE RID: 20142 RVA: 0x00080CCD File Offset: 0x0007EECD
			public AxiePlantTail F0 { get; set; }

			// Token: 0x06004EAF RID: 20143 RVA: 0x00080CD6 File Offset: 0x0007EED6
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxiePlantTail(this.Path.GetNested(0U));
			}

			// Token: 0x140002CB RID: 715
			// (add) Token: 0x06004EB0 RID: 20144 RVA: 0x00080D08 File Offset: 0x0007EF08
			// (remove) Token: 0x06004EB1 RID: 20145 RVA: 0x00080D3C File Offset: 0x0007EF3C
			public static event EventHandler<FieldUpdateEventArgs<AxiePlantTail, AxiePlantPart.Tail>> OnF0Update;

			// Token: 0x06004EB2 RID: 20146 RVA: 0x00080D6F File Offset: 0x0007EF6F
			public static void ClearF0UpdateHandlers()
			{
				AxiePlantPart.Tail.OnF0Update = null;
			}

			// Token: 0x06004EB3 RID: 20147 RVA: 0x00080D6F File Offset: 0x0007EF6F
			public static void ClearUpdateHandlers()
			{
				AxiePlantPart.Tail.OnF0Update = null;
			}

			// Token: 0x06004EB4 RID: 20148 RVA: 0x00080D77 File Offset: 0x0007EF77
			internal static AxiePlantPart.Tail Deserialize(IReader reader, Path path = null)
			{
				AxiePlantPart.Tail tail = new AxiePlantPart.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x06004EB5 RID: 20149 RVA: 0x00080D88 File Offset: 0x0007EF88
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004EB6 RID: 20150 RVA: 0x00080DA8 File Offset: 0x0007EFA8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004EB7 RID: 20151 RVA: 0x00080DB5 File Offset: 0x0007EFB5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxiePlantTail>(0U, AxiePlantTail.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePlantPart.Tail.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004EB8 RID: 20152 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EB9 RID: 20153 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EBA RID: 20154 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EBB RID: 20155 RVA: 0x00080DF0 File Offset: 0x0007EFF0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantPart.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantPart.Tail> e = new FieldUpdateEventArgs<TValue, AxiePlantPart.Tail>(tag, newValue, oldValue, this);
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
