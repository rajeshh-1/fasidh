using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200063B RID: 1595
	public sealed class AxieReptilePart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x060051DE RID: 20958 RVA: 0x00084399 File Offset: 0x00082599
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x060051DF RID: 20959 RVA: 0x000843A1 File Offset: 0x000825A1
		// (set) Token: 0x060051E0 RID: 20960 RVA: 0x000843A9 File Offset: 0x000825A9
		public uint Tag { get; set; }

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x060051E1 RID: 20961 RVA: 0x000843B2 File Offset: 0x000825B2
		// (set) Token: 0x060051E2 RID: 20962 RVA: 0x000843BA File Offset: 0x000825BA
		public IState Variant { get; set; }

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x060051E3 RID: 20963 RVA: 0x000843C3 File Offset: 0x000825C3
		[JsonIgnore]
		public AxieReptilePart.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxieReptilePart.Eyes;
			}
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x060051E4 RID: 20964 RVA: 0x000843D0 File Offset: 0x000825D0
		[JsonIgnore]
		public AxieReptilePart.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxieReptilePart.Ears;
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x060051E5 RID: 20965 RVA: 0x000843DD File Offset: 0x000825DD
		[JsonIgnore]
		public AxieReptilePart.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxieReptilePart.Mouth;
			}
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x060051E6 RID: 20966 RVA: 0x000843EA File Offset: 0x000825EA
		[JsonIgnore]
		public AxieReptilePart.Horn HornVariant
		{
			get
			{
				return this.Variant as AxieReptilePart.Horn;
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x060051E7 RID: 20967 RVA: 0x000843F7 File Offset: 0x000825F7
		[JsonIgnore]
		public AxieReptilePart.Back BackVariant
		{
			get
			{
				return this.Variant as AxieReptilePart.Back;
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x060051E8 RID: 20968 RVA: 0x00084404 File Offset: 0x00082604
		[JsonIgnore]
		public AxieReptilePart.Tail TailVariant
		{
			get
			{
				return this.Variant as AxieReptilePart.Tail;
			}
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x00084411 File Offset: 0x00082611
		public AxieReptilePart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x0008441C File Offset: 0x0008261C
		public AxieReptilePart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieReptilePart.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieReptilePart.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieReptilePart.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieReptilePart.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieReptilePart.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieReptilePart.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxieReptilePart.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x00084510 File Offset: 0x00082710
		public static AxieReptilePart NewEyes(Path path = null)
		{
			return new AxieReptilePart(path, 0U);
		}

		// Token: 0x060051EC RID: 20972 RVA: 0x00084519 File Offset: 0x00082719
		public static AxieReptilePart NewEars(Path path = null)
		{
			return new AxieReptilePart(path, 1U);
		}

		// Token: 0x060051ED RID: 20973 RVA: 0x00084522 File Offset: 0x00082722
		public static AxieReptilePart NewMouth(Path path = null)
		{
			return new AxieReptilePart(path, 2U);
		}

		// Token: 0x060051EE RID: 20974 RVA: 0x0008452B File Offset: 0x0008272B
		public static AxieReptilePart NewHorn(Path path = null)
		{
			return new AxieReptilePart(path, 3U);
		}

		// Token: 0x060051EF RID: 20975 RVA: 0x00084534 File Offset: 0x00082734
		public static AxieReptilePart NewBack(Path path = null)
		{
			return new AxieReptilePart(path, 4U);
		}

		// Token: 0x060051F0 RID: 20976 RVA: 0x0008453D File Offset: 0x0008273D
		public static AxieReptilePart NewTail(Path path = null)
		{
			return new AxieReptilePart(path, 5U);
		}

		// Token: 0x140002D2 RID: 722
		// (add) Token: 0x060051F1 RID: 20977 RVA: 0x00084548 File Offset: 0x00082748
		// (remove) Token: 0x060051F2 RID: 20978 RVA: 0x0008457C File Offset: 0x0008277C
		public static event EventHandler<VariantUpdateEventArgs<AxieReptilePart>> OnUpdate;

		// Token: 0x060051F3 RID: 20979 RVA: 0x000845AF File Offset: 0x000827AF
		public static void ClearUpdateHandlers()
		{
			AxieReptilePart.OnUpdate = null;
		}

		// Token: 0x060051F4 RID: 20980 RVA: 0x000845B7 File Offset: 0x000827B7
		public static AxieReptilePart Deserialize(IReader reader, Path path = null)
		{
			AxieReptilePart axieReptilePart = new AxieReptilePart(path);
			axieReptilePart.Replace(reader, false);
			return axieReptilePart;
		}

		// Token: 0x060051F5 RID: 20981 RVA: 0x000845C8 File Offset: 0x000827C8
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

		// Token: 0x060051F6 RID: 20982 RVA: 0x00084628 File Offset: 0x00082828
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060051F7 RID: 20983 RVA: 0x0008463C File Offset: 0x0008283C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieReptilePart.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieReptilePart.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieReptilePart.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieReptilePart.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieReptilePart.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieReptilePart.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x060051F8 RID: 20984 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060051F9 RID: 20985 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060051FA RID: 20986 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060051FB RID: 20987 RVA: 0x0008471C File Offset: 0x0008291C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieReptilePart> e = new VariantUpdateEventArgs<AxieReptilePart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieReptilePart>> onUpdate = AxieReptilePart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060051FC RID: 20988 RVA: 0x00081EB9 File Offset: 0x000800B9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewReptile(null);
		}

		// Token: 0x060051FD RID: 20989 RVA: 0x00084764 File Offset: 0x00082964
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

		// Token: 0x060051FE RID: 20990 RVA: 0x000847CC File Offset: 0x000829CC
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieReptilePart.Eyes).F0.PartValue();
			case 1U:
				return (this.Variant as AxieReptilePart.Ears).F0.PartValue();
			case 2U:
				return (this.Variant as AxieReptilePart.Mouth).F0.PartValue();
			case 3U:
				return (this.Variant as AxieReptilePart.Horn).F0.PartValue();
			case 4U:
				return (this.Variant as AxieReptilePart.Back).F0.PartValue();
			case 5U:
				return (this.Variant as AxieReptilePart.Tail).F0.PartValue();
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x060051FF RID: 20991 RVA: 0x00084894 File Offset: 0x00082A94
		public string PartName()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieReptilePart.Eyes).F0.Variant.GetType().Name;
			case 1U:
				return (this.Variant as AxieReptilePart.Ears).F0.Variant.GetType().Name;
			case 2U:
				return (this.Variant as AxieReptilePart.Mouth).F0.Variant.GetType().Name;
			case 3U:
				return (this.Variant as AxieReptilePart.Horn).F0.Variant.GetType().Name;
			case 4U:
				return (this.Variant as AxieReptilePart.Back).F0.Variant.GetType().Name;
			case 5U:
				return (this.Variant as AxieReptilePart.Tail).F0.Variant.GetType().Name;
			default:
				return "Unknown";
			}
		}

		// Token: 0x040016AF RID: 5807
		public const uint EyesTag = 0U;

		// Token: 0x040016B0 RID: 5808
		public const uint EarsTag = 1U;

		// Token: 0x040016B1 RID: 5809
		public const uint MouthTag = 2U;

		// Token: 0x040016B2 RID: 5810
		public const uint HornTag = 3U;

		// Token: 0x040016B3 RID: 5811
		public const uint BackTag = 4U;

		// Token: 0x040016B4 RID: 5812
		public const uint TailTag = 5U;

		// Token: 0x0200063C RID: 1596
		public sealed class Eyes : IState
		{
			// Token: 0x17000FA5 RID: 4005
			// (get) Token: 0x06005200 RID: 20992 RVA: 0x00084990 File Offset: 0x00082B90
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000FA6 RID: 4006
			// (get) Token: 0x06005201 RID: 20993 RVA: 0x00084998 File Offset: 0x00082B98
			// (set) Token: 0x06005202 RID: 20994 RVA: 0x000849A0 File Offset: 0x00082BA0
			public AxieReptileEyes F0 { get; set; }

			// Token: 0x06005203 RID: 20995 RVA: 0x000849A9 File Offset: 0x00082BA9
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieReptileEyes(this.Path.GetNested(0U));
			}

			// Token: 0x140002D3 RID: 723
			// (add) Token: 0x06005204 RID: 20996 RVA: 0x000849D8 File Offset: 0x00082BD8
			// (remove) Token: 0x06005205 RID: 20997 RVA: 0x00084A0C File Offset: 0x00082C0C
			public static event EventHandler<FieldUpdateEventArgs<AxieReptileEyes, AxieReptilePart.Eyes>> OnF0Update;

			// Token: 0x06005206 RID: 20998 RVA: 0x00084A3F File Offset: 0x00082C3F
			public static void ClearF0UpdateHandlers()
			{
				AxieReptilePart.Eyes.OnF0Update = null;
			}

			// Token: 0x06005207 RID: 20999 RVA: 0x00084A3F File Offset: 0x00082C3F
			public static void ClearUpdateHandlers()
			{
				AxieReptilePart.Eyes.OnF0Update = null;
			}

			// Token: 0x06005208 RID: 21000 RVA: 0x00084A47 File Offset: 0x00082C47
			internal static AxieReptilePart.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxieReptilePart.Eyes eyes = new AxieReptilePart.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x06005209 RID: 21001 RVA: 0x00084A58 File Offset: 0x00082C58
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x0600520A RID: 21002 RVA: 0x00084A78 File Offset: 0x00082C78
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x0600520B RID: 21003 RVA: 0x00084A85 File Offset: 0x00082C85
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieReptileEyes>(0U, AxieReptileEyes.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieReptilePart.Eyes.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600520C RID: 21004 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600520D RID: 21005 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600520E RID: 21006 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600520F RID: 21007 RVA: 0x00084AC0 File Offset: 0x00082CC0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptilePart.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptilePart.Eyes> e = new FieldUpdateEventArgs<TValue, AxieReptilePart.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200063D RID: 1597
		public sealed class Ears : IState
		{
			// Token: 0x17000FA7 RID: 4007
			// (get) Token: 0x06005210 RID: 21008 RVA: 0x00084AE9 File Offset: 0x00082CE9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000FA8 RID: 4008
			// (get) Token: 0x06005211 RID: 21009 RVA: 0x00084AF1 File Offset: 0x00082CF1
			// (set) Token: 0x06005212 RID: 21010 RVA: 0x00084AF9 File Offset: 0x00082CF9
			public AxieReptileEars F0 { get; set; }

			// Token: 0x06005213 RID: 21011 RVA: 0x00084B02 File Offset: 0x00082D02
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieReptileEars(this.Path.GetNested(0U));
			}

			// Token: 0x140002D4 RID: 724
			// (add) Token: 0x06005214 RID: 21012 RVA: 0x00084B34 File Offset: 0x00082D34
			// (remove) Token: 0x06005215 RID: 21013 RVA: 0x00084B68 File Offset: 0x00082D68
			public static event EventHandler<FieldUpdateEventArgs<AxieReptileEars, AxieReptilePart.Ears>> OnF0Update;

			// Token: 0x06005216 RID: 21014 RVA: 0x00084B9B File Offset: 0x00082D9B
			public static void ClearF0UpdateHandlers()
			{
				AxieReptilePart.Ears.OnF0Update = null;
			}

			// Token: 0x06005217 RID: 21015 RVA: 0x00084B9B File Offset: 0x00082D9B
			public static void ClearUpdateHandlers()
			{
				AxieReptilePart.Ears.OnF0Update = null;
			}

			// Token: 0x06005218 RID: 21016 RVA: 0x00084BA3 File Offset: 0x00082DA3
			internal static AxieReptilePart.Ears Deserialize(IReader reader, Path path = null)
			{
				AxieReptilePart.Ears ears = new AxieReptilePart.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x06005219 RID: 21017 RVA: 0x00084BB4 File Offset: 0x00082DB4
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x0600521A RID: 21018 RVA: 0x00084BD4 File Offset: 0x00082DD4
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x0600521B RID: 21019 RVA: 0x00084BE1 File Offset: 0x00082DE1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieReptileEars>(0U, AxieReptileEars.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieReptilePart.Ears.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600521C RID: 21020 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600521D RID: 21021 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600521E RID: 21022 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600521F RID: 21023 RVA: 0x00084C1C File Offset: 0x00082E1C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptilePart.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptilePart.Ears> e = new FieldUpdateEventArgs<TValue, AxieReptilePart.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200063E RID: 1598
		public sealed class Mouth : IState
		{
			// Token: 0x17000FA9 RID: 4009
			// (get) Token: 0x06005220 RID: 21024 RVA: 0x00084C45 File Offset: 0x00082E45
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000FAA RID: 4010
			// (get) Token: 0x06005221 RID: 21025 RVA: 0x00084C4D File Offset: 0x00082E4D
			// (set) Token: 0x06005222 RID: 21026 RVA: 0x00084C55 File Offset: 0x00082E55
			public AxieReptileMouth F0 { get; set; }

			// Token: 0x06005223 RID: 21027 RVA: 0x00084C5E File Offset: 0x00082E5E
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieReptileMouth(this.Path.GetNested(0U));
			}

			// Token: 0x140002D5 RID: 725
			// (add) Token: 0x06005224 RID: 21028 RVA: 0x00084C90 File Offset: 0x00082E90
			// (remove) Token: 0x06005225 RID: 21029 RVA: 0x00084CC4 File Offset: 0x00082EC4
			public static event EventHandler<FieldUpdateEventArgs<AxieReptileMouth, AxieReptilePart.Mouth>> OnF0Update;

			// Token: 0x06005226 RID: 21030 RVA: 0x00084CF7 File Offset: 0x00082EF7
			public static void ClearF0UpdateHandlers()
			{
				AxieReptilePart.Mouth.OnF0Update = null;
			}

			// Token: 0x06005227 RID: 21031 RVA: 0x00084CF7 File Offset: 0x00082EF7
			public static void ClearUpdateHandlers()
			{
				AxieReptilePart.Mouth.OnF0Update = null;
			}

			// Token: 0x06005228 RID: 21032 RVA: 0x00084CFF File Offset: 0x00082EFF
			internal static AxieReptilePart.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxieReptilePart.Mouth mouth = new AxieReptilePart.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x06005229 RID: 21033 RVA: 0x00084D10 File Offset: 0x00082F10
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x0600522A RID: 21034 RVA: 0x00084D30 File Offset: 0x00082F30
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x0600522B RID: 21035 RVA: 0x00084D3D File Offset: 0x00082F3D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieReptileMouth>(0U, AxieReptileMouth.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieReptilePart.Mouth.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600522C RID: 21036 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600522D RID: 21037 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600522E RID: 21038 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600522F RID: 21039 RVA: 0x00084D78 File Offset: 0x00082F78
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptilePart.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptilePart.Mouth> e = new FieldUpdateEventArgs<TValue, AxieReptilePart.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200063F RID: 1599
		public sealed class Horn : IState
		{
			// Token: 0x17000FAB RID: 4011
			// (get) Token: 0x06005230 RID: 21040 RVA: 0x00084DA1 File Offset: 0x00082FA1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000FAC RID: 4012
			// (get) Token: 0x06005231 RID: 21041 RVA: 0x00084DA9 File Offset: 0x00082FA9
			// (set) Token: 0x06005232 RID: 21042 RVA: 0x00084DB1 File Offset: 0x00082FB1
			public AxieReptileHorn F0 { get; set; }

			// Token: 0x06005233 RID: 21043 RVA: 0x00084DBA File Offset: 0x00082FBA
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieReptileHorn(this.Path.GetNested(0U));
			}

			// Token: 0x140002D6 RID: 726
			// (add) Token: 0x06005234 RID: 21044 RVA: 0x00084DEC File Offset: 0x00082FEC
			// (remove) Token: 0x06005235 RID: 21045 RVA: 0x00084E20 File Offset: 0x00083020
			public static event EventHandler<FieldUpdateEventArgs<AxieReptileHorn, AxieReptilePart.Horn>> OnF0Update;

			// Token: 0x06005236 RID: 21046 RVA: 0x00084E53 File Offset: 0x00083053
			public static void ClearF0UpdateHandlers()
			{
				AxieReptilePart.Horn.OnF0Update = null;
			}

			// Token: 0x06005237 RID: 21047 RVA: 0x00084E53 File Offset: 0x00083053
			public static void ClearUpdateHandlers()
			{
				AxieReptilePart.Horn.OnF0Update = null;
			}

			// Token: 0x06005238 RID: 21048 RVA: 0x00084E5B File Offset: 0x0008305B
			internal static AxieReptilePart.Horn Deserialize(IReader reader, Path path = null)
			{
				AxieReptilePart.Horn horn = new AxieReptilePart.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x06005239 RID: 21049 RVA: 0x00084E6C File Offset: 0x0008306C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x0600523A RID: 21050 RVA: 0x00084E8C File Offset: 0x0008308C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x0600523B RID: 21051 RVA: 0x00084E99 File Offset: 0x00083099
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieReptileHorn>(0U, AxieReptileHorn.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieReptilePart.Horn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600523C RID: 21052 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600523D RID: 21053 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600523E RID: 21054 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600523F RID: 21055 RVA: 0x00084ED4 File Offset: 0x000830D4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptilePart.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptilePart.Horn> e = new FieldUpdateEventArgs<TValue, AxieReptilePart.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000640 RID: 1600
		public sealed class Back : IState
		{
			// Token: 0x17000FAD RID: 4013
			// (get) Token: 0x06005240 RID: 21056 RVA: 0x00084EFD File Offset: 0x000830FD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000FAE RID: 4014
			// (get) Token: 0x06005241 RID: 21057 RVA: 0x00084F05 File Offset: 0x00083105
			// (set) Token: 0x06005242 RID: 21058 RVA: 0x00084F0D File Offset: 0x0008310D
			public AxieReptileBack F0 { get; set; }

			// Token: 0x06005243 RID: 21059 RVA: 0x00084F16 File Offset: 0x00083116
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieReptileBack(this.Path.GetNested(0U));
			}

			// Token: 0x140002D7 RID: 727
			// (add) Token: 0x06005244 RID: 21060 RVA: 0x00084F48 File Offset: 0x00083148
			// (remove) Token: 0x06005245 RID: 21061 RVA: 0x00084F7C File Offset: 0x0008317C
			public static event EventHandler<FieldUpdateEventArgs<AxieReptileBack, AxieReptilePart.Back>> OnF0Update;

			// Token: 0x06005246 RID: 21062 RVA: 0x00084FAF File Offset: 0x000831AF
			public static void ClearF0UpdateHandlers()
			{
				AxieReptilePart.Back.OnF0Update = null;
			}

			// Token: 0x06005247 RID: 21063 RVA: 0x00084FAF File Offset: 0x000831AF
			public static void ClearUpdateHandlers()
			{
				AxieReptilePart.Back.OnF0Update = null;
			}

			// Token: 0x06005248 RID: 21064 RVA: 0x00084FB7 File Offset: 0x000831B7
			internal static AxieReptilePart.Back Deserialize(IReader reader, Path path = null)
			{
				AxieReptilePart.Back back = new AxieReptilePart.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x06005249 RID: 21065 RVA: 0x00084FC8 File Offset: 0x000831C8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x0600524A RID: 21066 RVA: 0x00084FE8 File Offset: 0x000831E8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x0600524B RID: 21067 RVA: 0x00084FF5 File Offset: 0x000831F5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieReptileBack>(0U, AxieReptileBack.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieReptilePart.Back.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600524C RID: 21068 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600524D RID: 21069 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600524E RID: 21070 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600524F RID: 21071 RVA: 0x00085030 File Offset: 0x00083230
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptilePart.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptilePart.Back> e = new FieldUpdateEventArgs<TValue, AxieReptilePart.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000641 RID: 1601
		public sealed class Tail : IState
		{
			// Token: 0x17000FAF RID: 4015
			// (get) Token: 0x06005250 RID: 21072 RVA: 0x00085059 File Offset: 0x00083259
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000FB0 RID: 4016
			// (get) Token: 0x06005251 RID: 21073 RVA: 0x00085061 File Offset: 0x00083261
			// (set) Token: 0x06005252 RID: 21074 RVA: 0x00085069 File Offset: 0x00083269
			public AxieReptileTail F0 { get; set; }

			// Token: 0x06005253 RID: 21075 RVA: 0x00085072 File Offset: 0x00083272
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieReptileTail(this.Path.GetNested(0U));
			}

			// Token: 0x140002D8 RID: 728
			// (add) Token: 0x06005254 RID: 21076 RVA: 0x000850A4 File Offset: 0x000832A4
			// (remove) Token: 0x06005255 RID: 21077 RVA: 0x000850D8 File Offset: 0x000832D8
			public static event EventHandler<FieldUpdateEventArgs<AxieReptileTail, AxieReptilePart.Tail>> OnF0Update;

			// Token: 0x06005256 RID: 21078 RVA: 0x0008510B File Offset: 0x0008330B
			public static void ClearF0UpdateHandlers()
			{
				AxieReptilePart.Tail.OnF0Update = null;
			}

			// Token: 0x06005257 RID: 21079 RVA: 0x0008510B File Offset: 0x0008330B
			public static void ClearUpdateHandlers()
			{
				AxieReptilePart.Tail.OnF0Update = null;
			}

			// Token: 0x06005258 RID: 21080 RVA: 0x00085113 File Offset: 0x00083313
			internal static AxieReptilePart.Tail Deserialize(IReader reader, Path path = null)
			{
				AxieReptilePart.Tail tail = new AxieReptilePart.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x06005259 RID: 21081 RVA: 0x00085124 File Offset: 0x00083324
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x0600525A RID: 21082 RVA: 0x00085144 File Offset: 0x00083344
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x0600525B RID: 21083 RVA: 0x00085151 File Offset: 0x00083351
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieReptileTail>(0U, AxieReptileTail.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieReptilePart.Tail.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600525C RID: 21084 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600525D RID: 21085 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600525E RID: 21086 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600525F RID: 21087 RVA: 0x0008518C File Offset: 0x0008338C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptilePart.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptilePart.Tail> e = new FieldUpdateEventArgs<TValue, AxieReptilePart.Tail>(tag, newValue, oldValue, this);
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
