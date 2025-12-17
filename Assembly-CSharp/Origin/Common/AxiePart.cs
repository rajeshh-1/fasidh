using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005B4 RID: 1460
	public sealed class AxiePart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06004A3A RID: 19002 RVA: 0x0007B209 File Offset: 0x00079409
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06004A3B RID: 19003 RVA: 0x0007B211 File Offset: 0x00079411
		// (set) Token: 0x06004A3C RID: 19004 RVA: 0x0007B219 File Offset: 0x00079419
		public uint Tag { get; set; }

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06004A3D RID: 19005 RVA: 0x0007B222 File Offset: 0x00079422
		// (set) Token: 0x06004A3E RID: 19006 RVA: 0x0007B22A File Offset: 0x0007942A
		public IState Variant { get; set; }

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06004A3F RID: 19007 RVA: 0x0007B233 File Offset: 0x00079433
		[JsonIgnore]
		public AxiePart.Beast BeastVariant
		{
			get
			{
				return this.Variant as AxiePart.Beast;
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06004A40 RID: 19008 RVA: 0x0007B240 File Offset: 0x00079440
		[JsonIgnore]
		public AxiePart.Bug BugVariant
		{
			get
			{
				return this.Variant as AxiePart.Bug;
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06004A41 RID: 19009 RVA: 0x0007B24D File Offset: 0x0007944D
		[JsonIgnore]
		public AxiePart.Bird BirdVariant
		{
			get
			{
				return this.Variant as AxiePart.Bird;
			}
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06004A42 RID: 19010 RVA: 0x0007B25A File Offset: 0x0007945A
		[JsonIgnore]
		public AxiePart.Plant PlantVariant
		{
			get
			{
				return this.Variant as AxiePart.Plant;
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06004A43 RID: 19011 RVA: 0x0007B267 File Offset: 0x00079467
		[JsonIgnore]
		public AxiePart.Aquatic AquaticVariant
		{
			get
			{
				return this.Variant as AxiePart.Aquatic;
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06004A44 RID: 19012 RVA: 0x0007B274 File Offset: 0x00079474
		[JsonIgnore]
		public AxiePart.Reptile ReptileVariant
		{
			get
			{
				return this.Variant as AxiePart.Reptile;
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06004A45 RID: 19013 RVA: 0x0007B281 File Offset: 0x00079481
		[JsonIgnore]
		public AxiePart.Mech MechVariant
		{
			get
			{
				return this.Variant as AxiePart.Mech;
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06004A46 RID: 19014 RVA: 0x0007B28E File Offset: 0x0007948E
		[JsonIgnore]
		public AxiePart.Dawn DawnVariant
		{
			get
			{
				return this.Variant as AxiePart.Dawn;
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06004A47 RID: 19015 RVA: 0x0007B29B File Offset: 0x0007949B
		[JsonIgnore]
		public AxiePart.Dusk DuskVariant
		{
			get
			{
				return this.Variant as AxiePart.Dusk;
			}
		}

		// Token: 0x06004A48 RID: 19016 RVA: 0x0007B2A8 File Offset: 0x000794A8
		public AxiePart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004A49 RID: 19017 RVA: 0x0007B2B4 File Offset: 0x000794B4
		public AxiePart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxiePart.Beast(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxiePart.Bug(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxiePart.Bird(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxiePart.Plant(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxiePart.Aquatic(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxiePart.Reptile(this.Path.GetNested(5U));
				return;
			case 8U:
				this.Variant = new AxiePart.Mech(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new AxiePart.Dawn(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new AxiePart.Dusk(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxiePart.Beast(this.Path.GetNested(0U));
		}

		// Token: 0x06004A4A RID: 19018 RVA: 0x0007B406 File Offset: 0x00079606
		public static AxiePart NewBeast(Path path = null)
		{
			return new AxiePart(path, 0U);
		}

		// Token: 0x06004A4B RID: 19019 RVA: 0x0007B40F File Offset: 0x0007960F
		public static AxiePart NewBug(Path path = null)
		{
			return new AxiePart(path, 1U);
		}

		// Token: 0x06004A4C RID: 19020 RVA: 0x0007B418 File Offset: 0x00079618
		public static AxiePart NewBird(Path path = null)
		{
			return new AxiePart(path, 2U);
		}

		// Token: 0x06004A4D RID: 19021 RVA: 0x0007B421 File Offset: 0x00079621
		public static AxiePart NewPlant(Path path = null)
		{
			return new AxiePart(path, 3U);
		}

		// Token: 0x06004A4E RID: 19022 RVA: 0x0007B42A File Offset: 0x0007962A
		public static AxiePart NewAquatic(Path path = null)
		{
			return new AxiePart(path, 4U);
		}

		// Token: 0x06004A4F RID: 19023 RVA: 0x0007B433 File Offset: 0x00079633
		public static AxiePart NewReptile(Path path = null)
		{
			return new AxiePart(path, 5U);
		}

		// Token: 0x06004A50 RID: 19024 RVA: 0x0007B43C File Offset: 0x0007963C
		public static AxiePart NewMech(Path path = null)
		{
			return new AxiePart(path, 8U);
		}

		// Token: 0x06004A51 RID: 19025 RVA: 0x0007B445 File Offset: 0x00079645
		public static AxiePart NewDawn(Path path = null)
		{
			return new AxiePart(path, 9U);
		}

		// Token: 0x06004A52 RID: 19026 RVA: 0x0007B44F File Offset: 0x0007964F
		public static AxiePart NewDusk(Path path = null)
		{
			return new AxiePart(path, 10U);
		}

		// Token: 0x140002B2 RID: 690
		// (add) Token: 0x06004A53 RID: 19027 RVA: 0x0007B45C File Offset: 0x0007965C
		// (remove) Token: 0x06004A54 RID: 19028 RVA: 0x0007B490 File Offset: 0x00079690
		public static event EventHandler<VariantUpdateEventArgs<AxiePart>> OnUpdate;

		// Token: 0x06004A55 RID: 19029 RVA: 0x0007B4C3 File Offset: 0x000796C3
		public static void ClearUpdateHandlers()
		{
			AxiePart.OnUpdate = null;
		}

		// Token: 0x06004A56 RID: 19030 RVA: 0x0007B4CB File Offset: 0x000796CB
		public static AxiePart Deserialize(IReader reader, Path path = null)
		{
			AxiePart axiePart = new AxiePart(path);
			axiePart.Replace(reader, false);
			return axiePart;
		}

		// Token: 0x06004A57 RID: 19031 RVA: 0x0007B4DC File Offset: 0x000796DC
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
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004A58 RID: 19032 RVA: 0x0007B565 File Offset: 0x00079765
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004A59 RID: 19033 RVA: 0x0007B578 File Offset: 0x00079778
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxiePart.Beast.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxiePart.Bug.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxiePart.Bird.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxiePart.Plant.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxiePart.Aquatic.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxiePart.Reptile.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxiePart.Mech.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, AxiePart.Dawn.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxiePart.Dusk.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004A5A RID: 19034 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004A5B RID: 19035 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004A5C RID: 19036 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004A5D RID: 19037 RVA: 0x0007B6C4 File Offset: 0x000798C4
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxiePart> e = new VariantUpdateEventArgs<AxiePart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxiePart>> onUpdate = AxiePart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004A5E RID: 19038 RVA: 0x0007B70C File Offset: 0x0007990C
		public CharacterClass PartClass()
		{
			switch (this.Tag)
			{
			case 0U:
				return CharacterClass.NewBeast(null);
			case 1U:
				return CharacterClass.NewBug(null);
			case 2U:
				return CharacterClass.NewBird(null);
			case 3U:
				return CharacterClass.NewPlant(null);
			case 4U:
				return CharacterClass.NewAquatic(null);
			case 5U:
				return CharacterClass.NewReptile(null);
			case 8U:
				return CharacterClass.NewMech(null);
			case 9U:
				return CharacterClass.NewDawn(null);
			case 10U:
				return CharacterClass.NewDusk(null);
			}
			throw new InvalidOperationException("Unknown character class.");
		}

		// Token: 0x06004A5F RID: 19039 RVA: 0x0007B7A0 File Offset: 0x000799A0
		public AxiePartType PartType()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxiePart.Beast).F0.PartType();
			case 1U:
				return (this.Variant as AxiePart.Bug).F0.PartType();
			case 2U:
				return (this.Variant as AxiePart.Bird).F0.PartType();
			case 3U:
				return (this.Variant as AxiePart.Plant).F0.PartType();
			case 4U:
				return (this.Variant as AxiePart.Aquatic).F0.PartType();
			case 5U:
				return (this.Variant as AxiePart.Reptile).F0.PartType();
			case 8U:
				return (this.Variant as AxiePart.Mech).F0.PartType();
			case 9U:
				return (this.Variant as AxiePart.Dawn).F0.PartType();
			case 10U:
				return (this.Variant as AxiePart.Dusk).F0.PartType();
			}
			throw new InvalidOperationException("Unknown character class.");
		}

		// Token: 0x06004A60 RID: 19040 RVA: 0x0007B8BC File Offset: 0x00079ABC
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxiePart.Beast).F0.PartValue();
			case 1U:
				return (this.Variant as AxiePart.Bug).F0.PartValue();
			case 2U:
				return (this.Variant as AxiePart.Bird).F0.PartValue();
			case 3U:
				return (this.Variant as AxiePart.Plant).F0.PartValue();
			case 4U:
				return (this.Variant as AxiePart.Aquatic).F0.PartValue();
			case 5U:
				return (this.Variant as AxiePart.Reptile).F0.PartValue();
			case 8U:
				return (this.Variant as AxiePart.Mech).F0.PartValue();
			case 9U:
				return (this.Variant as AxiePart.Dawn).F0.PartValue();
			case 10U:
				return (this.Variant as AxiePart.Dusk).F0.PartValue();
			}
			throw new InvalidOperationException("Unknown character class.");
		}

		// Token: 0x06004A61 RID: 19041 RVA: 0x0007B9D8 File Offset: 0x00079BD8
		public string PartName()
		{
			switch (this.Tag)
			{
			case 0U:
				return ((AxiePart.Beast)this.Variant).F0.PartName();
			case 1U:
				return ((AxiePart.Bug)this.Variant).F0.PartName();
			case 2U:
				return ((AxiePart.Bird)this.Variant).F0.PartName();
			case 3U:
				return ((AxiePart.Plant)this.Variant).F0.PartName();
			case 4U:
				return ((AxiePart.Aquatic)this.Variant).F0.PartName();
			case 5U:
				return ((AxiePart.Reptile)this.Variant).F0.PartName();
			default:
				return "Unknown";
			}
		}

		// Token: 0x04001562 RID: 5474
		public const uint BeastTag = 0U;

		// Token: 0x04001563 RID: 5475
		public const uint BugTag = 1U;

		// Token: 0x04001564 RID: 5476
		public const uint BirdTag = 2U;

		// Token: 0x04001565 RID: 5477
		public const uint PlantTag = 3U;

		// Token: 0x04001566 RID: 5478
		public const uint AquaticTag = 4U;

		// Token: 0x04001567 RID: 5479
		public const uint ReptileTag = 5U;

		// Token: 0x04001568 RID: 5480
		public const uint MechTag = 8U;

		// Token: 0x04001569 RID: 5481
		public const uint DawnTag = 9U;

		// Token: 0x0400156A RID: 5482
		public const uint DuskTag = 10U;

		// Token: 0x020005B5 RID: 1461
		public sealed class Beast : IState
		{
			// Token: 0x17000E7A RID: 3706
			// (get) Token: 0x06004A62 RID: 19042 RVA: 0x0007BA98 File Offset: 0x00079C98
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E7B RID: 3707
			// (get) Token: 0x06004A63 RID: 19043 RVA: 0x0007BAA0 File Offset: 0x00079CA0
			// (set) Token: 0x06004A64 RID: 19044 RVA: 0x0007BAA8 File Offset: 0x00079CA8
			public AxieBeastPart F0 { get; set; }

			// Token: 0x06004A65 RID: 19045 RVA: 0x0007BAB1 File Offset: 0x00079CB1
			internal Beast(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBeastPart(this.Path.GetNested(0U));
			}

			// Token: 0x140002B3 RID: 691
			// (add) Token: 0x06004A66 RID: 19046 RVA: 0x0007BAE0 File Offset: 0x00079CE0
			// (remove) Token: 0x06004A67 RID: 19047 RVA: 0x0007BB14 File Offset: 0x00079D14
			public static event EventHandler<FieldUpdateEventArgs<AxieBeastPart, AxiePart.Beast>> OnF0Update;

			// Token: 0x06004A68 RID: 19048 RVA: 0x0007BB47 File Offset: 0x00079D47
			public static void ClearF0UpdateHandlers()
			{
				AxiePart.Beast.OnF0Update = null;
			}

			// Token: 0x06004A69 RID: 19049 RVA: 0x0007BB47 File Offset: 0x00079D47
			public static void ClearUpdateHandlers()
			{
				AxiePart.Beast.OnF0Update = null;
			}

			// Token: 0x06004A6A RID: 19050 RVA: 0x0007BB4F File Offset: 0x00079D4F
			internal static AxiePart.Beast Deserialize(IReader reader, Path path = null)
			{
				AxiePart.Beast beast = new AxiePart.Beast(path);
				beast.Replace(reader, false);
				return beast;
			}

			// Token: 0x06004A6B RID: 19051 RVA: 0x0007BB60 File Offset: 0x00079D60
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004A6C RID: 19052 RVA: 0x0007BB80 File Offset: 0x00079D80
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004A6D RID: 19053 RVA: 0x0007BB8D File Offset: 0x00079D8D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBeastPart>(0U, AxieBeastPart.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePart.Beast.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004A6E RID: 19054 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A6F RID: 19055 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A70 RID: 19056 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A71 RID: 19057 RVA: 0x0007BBC8 File Offset: 0x00079DC8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePart.Beast>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePart.Beast> e = new FieldUpdateEventArgs<TValue, AxiePart.Beast>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005B6 RID: 1462
		public sealed class Bug : IState
		{
			// Token: 0x17000E7C RID: 3708
			// (get) Token: 0x06004A72 RID: 19058 RVA: 0x0007BBF1 File Offset: 0x00079DF1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E7D RID: 3709
			// (get) Token: 0x06004A73 RID: 19059 RVA: 0x0007BBF9 File Offset: 0x00079DF9
			// (set) Token: 0x06004A74 RID: 19060 RVA: 0x0007BC01 File Offset: 0x00079E01
			public AxieBugPart F0 { get; set; }

			// Token: 0x06004A75 RID: 19061 RVA: 0x0007BC0A File Offset: 0x00079E0A
			internal Bug(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBugPart(this.Path.GetNested(0U));
			}

			// Token: 0x140002B4 RID: 692
			// (add) Token: 0x06004A76 RID: 19062 RVA: 0x0007BC3C File Offset: 0x00079E3C
			// (remove) Token: 0x06004A77 RID: 19063 RVA: 0x0007BC70 File Offset: 0x00079E70
			public static event EventHandler<FieldUpdateEventArgs<AxieBugPart, AxiePart.Bug>> OnF0Update;

			// Token: 0x06004A78 RID: 19064 RVA: 0x0007BCA3 File Offset: 0x00079EA3
			public static void ClearF0UpdateHandlers()
			{
				AxiePart.Bug.OnF0Update = null;
			}

			// Token: 0x06004A79 RID: 19065 RVA: 0x0007BCA3 File Offset: 0x00079EA3
			public static void ClearUpdateHandlers()
			{
				AxiePart.Bug.OnF0Update = null;
			}

			// Token: 0x06004A7A RID: 19066 RVA: 0x0007BCAB File Offset: 0x00079EAB
			internal static AxiePart.Bug Deserialize(IReader reader, Path path = null)
			{
				AxiePart.Bug bug = new AxiePart.Bug(path);
				bug.Replace(reader, false);
				return bug;
			}

			// Token: 0x06004A7B RID: 19067 RVA: 0x0007BCBC File Offset: 0x00079EBC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004A7C RID: 19068 RVA: 0x0007BCDC File Offset: 0x00079EDC
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004A7D RID: 19069 RVA: 0x0007BCE9 File Offset: 0x00079EE9
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBugPart>(0U, AxieBugPart.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePart.Bug.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004A7E RID: 19070 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A7F RID: 19071 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A80 RID: 19072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A81 RID: 19073 RVA: 0x0007BD24 File Offset: 0x00079F24
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePart.Bug>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePart.Bug> e = new FieldUpdateEventArgs<TValue, AxiePart.Bug>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005B7 RID: 1463
		public sealed class Bird : IState
		{
			// Token: 0x17000E7E RID: 3710
			// (get) Token: 0x06004A82 RID: 19074 RVA: 0x0007BD4D File Offset: 0x00079F4D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E7F RID: 3711
			// (get) Token: 0x06004A83 RID: 19075 RVA: 0x0007BD55 File Offset: 0x00079F55
			// (set) Token: 0x06004A84 RID: 19076 RVA: 0x0007BD5D File Offset: 0x00079F5D
			public AxieBirdPart F0 { get; set; }

			// Token: 0x06004A85 RID: 19077 RVA: 0x0007BD66 File Offset: 0x00079F66
			internal Bird(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBirdPart(this.Path.GetNested(0U));
			}

			// Token: 0x140002B5 RID: 693
			// (add) Token: 0x06004A86 RID: 19078 RVA: 0x0007BD98 File Offset: 0x00079F98
			// (remove) Token: 0x06004A87 RID: 19079 RVA: 0x0007BDCC File Offset: 0x00079FCC
			public static event EventHandler<FieldUpdateEventArgs<AxieBirdPart, AxiePart.Bird>> OnF0Update;

			// Token: 0x06004A88 RID: 19080 RVA: 0x0007BDFF File Offset: 0x00079FFF
			public static void ClearF0UpdateHandlers()
			{
				AxiePart.Bird.OnF0Update = null;
			}

			// Token: 0x06004A89 RID: 19081 RVA: 0x0007BDFF File Offset: 0x00079FFF
			public static void ClearUpdateHandlers()
			{
				AxiePart.Bird.OnF0Update = null;
			}

			// Token: 0x06004A8A RID: 19082 RVA: 0x0007BE07 File Offset: 0x0007A007
			internal static AxiePart.Bird Deserialize(IReader reader, Path path = null)
			{
				AxiePart.Bird bird = new AxiePart.Bird(path);
				bird.Replace(reader, false);
				return bird;
			}

			// Token: 0x06004A8B RID: 19083 RVA: 0x0007BE18 File Offset: 0x0007A018
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004A8C RID: 19084 RVA: 0x0007BE38 File Offset: 0x0007A038
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004A8D RID: 19085 RVA: 0x0007BE45 File Offset: 0x0007A045
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBirdPart>(0U, AxieBirdPart.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePart.Bird.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004A8E RID: 19086 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A8F RID: 19087 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A90 RID: 19088 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A91 RID: 19089 RVA: 0x0007BE80 File Offset: 0x0007A080
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePart.Bird>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePart.Bird> e = new FieldUpdateEventArgs<TValue, AxiePart.Bird>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005B8 RID: 1464
		public sealed class Plant : IState
		{
			// Token: 0x17000E80 RID: 3712
			// (get) Token: 0x06004A92 RID: 19090 RVA: 0x0007BEA9 File Offset: 0x0007A0A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E81 RID: 3713
			// (get) Token: 0x06004A93 RID: 19091 RVA: 0x0007BEB1 File Offset: 0x0007A0B1
			// (set) Token: 0x06004A94 RID: 19092 RVA: 0x0007BEB9 File Offset: 0x0007A0B9
			public AxiePlantPart F0 { get; set; }

			// Token: 0x06004A95 RID: 19093 RVA: 0x0007BEC2 File Offset: 0x0007A0C2
			internal Plant(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxiePlantPart(this.Path.GetNested(0U));
			}

			// Token: 0x140002B6 RID: 694
			// (add) Token: 0x06004A96 RID: 19094 RVA: 0x0007BEF4 File Offset: 0x0007A0F4
			// (remove) Token: 0x06004A97 RID: 19095 RVA: 0x0007BF28 File Offset: 0x0007A128
			public static event EventHandler<FieldUpdateEventArgs<AxiePlantPart, AxiePart.Plant>> OnF0Update;

			// Token: 0x06004A98 RID: 19096 RVA: 0x0007BF5B File Offset: 0x0007A15B
			public static void ClearF0UpdateHandlers()
			{
				AxiePart.Plant.OnF0Update = null;
			}

			// Token: 0x06004A99 RID: 19097 RVA: 0x0007BF5B File Offset: 0x0007A15B
			public static void ClearUpdateHandlers()
			{
				AxiePart.Plant.OnF0Update = null;
			}

			// Token: 0x06004A9A RID: 19098 RVA: 0x0007BF63 File Offset: 0x0007A163
			internal static AxiePart.Plant Deserialize(IReader reader, Path path = null)
			{
				AxiePart.Plant plant = new AxiePart.Plant(path);
				plant.Replace(reader, false);
				return plant;
			}

			// Token: 0x06004A9B RID: 19099 RVA: 0x0007BF74 File Offset: 0x0007A174
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004A9C RID: 19100 RVA: 0x0007BF94 File Offset: 0x0007A194
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004A9D RID: 19101 RVA: 0x0007BFA1 File Offset: 0x0007A1A1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxiePlantPart>(0U, AxiePlantPart.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePart.Plant.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004A9E RID: 19102 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004A9F RID: 19103 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AA0 RID: 19104 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AA1 RID: 19105 RVA: 0x0007BFDC File Offset: 0x0007A1DC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePart.Plant>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePart.Plant> e = new FieldUpdateEventArgs<TValue, AxiePart.Plant>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005B9 RID: 1465
		public sealed class Aquatic : IState
		{
			// Token: 0x17000E82 RID: 3714
			// (get) Token: 0x06004AA2 RID: 19106 RVA: 0x0007C005 File Offset: 0x0007A205
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E83 RID: 3715
			// (get) Token: 0x06004AA3 RID: 19107 RVA: 0x0007C00D File Offset: 0x0007A20D
			// (set) Token: 0x06004AA4 RID: 19108 RVA: 0x0007C015 File Offset: 0x0007A215
			public AxieAquaticPart F0 { get; set; }

			// Token: 0x06004AA5 RID: 19109 RVA: 0x0007C01E File Offset: 0x0007A21E
			internal Aquatic(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieAquaticPart(this.Path.GetNested(0U));
			}

			// Token: 0x140002B7 RID: 695
			// (add) Token: 0x06004AA6 RID: 19110 RVA: 0x0007C050 File Offset: 0x0007A250
			// (remove) Token: 0x06004AA7 RID: 19111 RVA: 0x0007C084 File Offset: 0x0007A284
			public static event EventHandler<FieldUpdateEventArgs<AxieAquaticPart, AxiePart.Aquatic>> OnF0Update;

			// Token: 0x06004AA8 RID: 19112 RVA: 0x0007C0B7 File Offset: 0x0007A2B7
			public static void ClearF0UpdateHandlers()
			{
				AxiePart.Aquatic.OnF0Update = null;
			}

			// Token: 0x06004AA9 RID: 19113 RVA: 0x0007C0B7 File Offset: 0x0007A2B7
			public static void ClearUpdateHandlers()
			{
				AxiePart.Aquatic.OnF0Update = null;
			}

			// Token: 0x06004AAA RID: 19114 RVA: 0x0007C0BF File Offset: 0x0007A2BF
			internal static AxiePart.Aquatic Deserialize(IReader reader, Path path = null)
			{
				AxiePart.Aquatic aquatic = new AxiePart.Aquatic(path);
				aquatic.Replace(reader, false);
				return aquatic;
			}

			// Token: 0x06004AAB RID: 19115 RVA: 0x0007C0D0 File Offset: 0x0007A2D0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004AAC RID: 19116 RVA: 0x0007C0F0 File Offset: 0x0007A2F0
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004AAD RID: 19117 RVA: 0x0007C0FD File Offset: 0x0007A2FD
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieAquaticPart>(0U, AxieAquaticPart.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePart.Aquatic.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004AAE RID: 19118 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AAF RID: 19119 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AB0 RID: 19120 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AB1 RID: 19121 RVA: 0x0007C138 File Offset: 0x0007A338
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePart.Aquatic>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePart.Aquatic> e = new FieldUpdateEventArgs<TValue, AxiePart.Aquatic>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005BA RID: 1466
		public sealed class Reptile : IState
		{
			// Token: 0x17000E84 RID: 3716
			// (get) Token: 0x06004AB2 RID: 19122 RVA: 0x0007C161 File Offset: 0x0007A361
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E85 RID: 3717
			// (get) Token: 0x06004AB3 RID: 19123 RVA: 0x0007C169 File Offset: 0x0007A369
			// (set) Token: 0x06004AB4 RID: 19124 RVA: 0x0007C171 File Offset: 0x0007A371
			public AxieReptilePart F0 { get; set; }

			// Token: 0x06004AB5 RID: 19125 RVA: 0x0007C17A File Offset: 0x0007A37A
			internal Reptile(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieReptilePart(this.Path.GetNested(0U));
			}

			// Token: 0x140002B8 RID: 696
			// (add) Token: 0x06004AB6 RID: 19126 RVA: 0x0007C1AC File Offset: 0x0007A3AC
			// (remove) Token: 0x06004AB7 RID: 19127 RVA: 0x0007C1E0 File Offset: 0x0007A3E0
			public static event EventHandler<FieldUpdateEventArgs<AxieReptilePart, AxiePart.Reptile>> OnF0Update;

			// Token: 0x06004AB8 RID: 19128 RVA: 0x0007C213 File Offset: 0x0007A413
			public static void ClearF0UpdateHandlers()
			{
				AxiePart.Reptile.OnF0Update = null;
			}

			// Token: 0x06004AB9 RID: 19129 RVA: 0x0007C213 File Offset: 0x0007A413
			public static void ClearUpdateHandlers()
			{
				AxiePart.Reptile.OnF0Update = null;
			}

			// Token: 0x06004ABA RID: 19130 RVA: 0x0007C21B File Offset: 0x0007A41B
			internal static AxiePart.Reptile Deserialize(IReader reader, Path path = null)
			{
				AxiePart.Reptile reptile = new AxiePart.Reptile(path);
				reptile.Replace(reader, false);
				return reptile;
			}

			// Token: 0x06004ABB RID: 19131 RVA: 0x0007C22C File Offset: 0x0007A42C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004ABC RID: 19132 RVA: 0x0007C24C File Offset: 0x0007A44C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004ABD RID: 19133 RVA: 0x0007C259 File Offset: 0x0007A459
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieReptilePart>(0U, AxieReptilePart.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePart.Reptile.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004ABE RID: 19134 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004ABF RID: 19135 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AC0 RID: 19136 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AC1 RID: 19137 RVA: 0x0007C294 File Offset: 0x0007A494
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePart.Reptile>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePart.Reptile> e = new FieldUpdateEventArgs<TValue, AxiePart.Reptile>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005BB RID: 1467
		public sealed class Mech : IState
		{
			// Token: 0x17000E86 RID: 3718
			// (get) Token: 0x06004AC2 RID: 19138 RVA: 0x0007C2BD File Offset: 0x0007A4BD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E87 RID: 3719
			// (get) Token: 0x06004AC3 RID: 19139 RVA: 0x0007C2C5 File Offset: 0x0007A4C5
			// (set) Token: 0x06004AC4 RID: 19140 RVA: 0x0007C2CD File Offset: 0x0007A4CD
			public AxieMechPart F0 { get; set; }

			// Token: 0x06004AC5 RID: 19141 RVA: 0x0007C2D6 File Offset: 0x0007A4D6
			internal Mech(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieMechPart(this.Path.GetNested(0U));
			}

			// Token: 0x140002B9 RID: 697
			// (add) Token: 0x06004AC6 RID: 19142 RVA: 0x0007C308 File Offset: 0x0007A508
			// (remove) Token: 0x06004AC7 RID: 19143 RVA: 0x0007C33C File Offset: 0x0007A53C
			public static event EventHandler<FieldUpdateEventArgs<AxieMechPart, AxiePart.Mech>> OnF0Update;

			// Token: 0x06004AC8 RID: 19144 RVA: 0x0007C36F File Offset: 0x0007A56F
			public static void ClearF0UpdateHandlers()
			{
				AxiePart.Mech.OnF0Update = null;
			}

			// Token: 0x06004AC9 RID: 19145 RVA: 0x0007C36F File Offset: 0x0007A56F
			public static void ClearUpdateHandlers()
			{
				AxiePart.Mech.OnF0Update = null;
			}

			// Token: 0x06004ACA RID: 19146 RVA: 0x0007C377 File Offset: 0x0007A577
			internal static AxiePart.Mech Deserialize(IReader reader, Path path = null)
			{
				AxiePart.Mech mech = new AxiePart.Mech(path);
				mech.Replace(reader, false);
				return mech;
			}

			// Token: 0x06004ACB RID: 19147 RVA: 0x0007C388 File Offset: 0x0007A588
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004ACC RID: 19148 RVA: 0x0007C3A8 File Offset: 0x0007A5A8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004ACD RID: 19149 RVA: 0x0007C3B5 File Offset: 0x0007A5B5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieMechPart>(0U, AxieMechPart.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePart.Mech.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004ACE RID: 19150 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004ACF RID: 19151 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AD0 RID: 19152 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AD1 RID: 19153 RVA: 0x0007C3F0 File Offset: 0x0007A5F0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePart.Mech>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePart.Mech> e = new FieldUpdateEventArgs<TValue, AxiePart.Mech>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005BC RID: 1468
		public sealed class Dawn : IState
		{
			// Token: 0x17000E88 RID: 3720
			// (get) Token: 0x06004AD2 RID: 19154 RVA: 0x0007C419 File Offset: 0x0007A619
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E89 RID: 3721
			// (get) Token: 0x06004AD3 RID: 19155 RVA: 0x0007C421 File Offset: 0x0007A621
			// (set) Token: 0x06004AD4 RID: 19156 RVA: 0x0007C429 File Offset: 0x0007A629
			public AxieDawnPart F0 { get; set; }

			// Token: 0x06004AD5 RID: 19157 RVA: 0x0007C432 File Offset: 0x0007A632
			internal Dawn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDawnPart(this.Path.GetNested(0U));
			}

			// Token: 0x140002BA RID: 698
			// (add) Token: 0x06004AD6 RID: 19158 RVA: 0x0007C464 File Offset: 0x0007A664
			// (remove) Token: 0x06004AD7 RID: 19159 RVA: 0x0007C498 File Offset: 0x0007A698
			public static event EventHandler<FieldUpdateEventArgs<AxieDawnPart, AxiePart.Dawn>> OnF0Update;

			// Token: 0x06004AD8 RID: 19160 RVA: 0x0007C4CB File Offset: 0x0007A6CB
			public static void ClearF0UpdateHandlers()
			{
				AxiePart.Dawn.OnF0Update = null;
			}

			// Token: 0x06004AD9 RID: 19161 RVA: 0x0007C4CB File Offset: 0x0007A6CB
			public static void ClearUpdateHandlers()
			{
				AxiePart.Dawn.OnF0Update = null;
			}

			// Token: 0x06004ADA RID: 19162 RVA: 0x0007C4D3 File Offset: 0x0007A6D3
			internal static AxiePart.Dawn Deserialize(IReader reader, Path path = null)
			{
				AxiePart.Dawn dawn = new AxiePart.Dawn(path);
				dawn.Replace(reader, false);
				return dawn;
			}

			// Token: 0x06004ADB RID: 19163 RVA: 0x0007C4E4 File Offset: 0x0007A6E4
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004ADC RID: 19164 RVA: 0x0007C504 File Offset: 0x0007A704
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004ADD RID: 19165 RVA: 0x0007C511 File Offset: 0x0007A711
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDawnPart>(0U, AxieDawnPart.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePart.Dawn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004ADE RID: 19166 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004ADF RID: 19167 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AE0 RID: 19168 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AE1 RID: 19169 RVA: 0x0007C54C File Offset: 0x0007A74C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePart.Dawn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePart.Dawn> e = new FieldUpdateEventArgs<TValue, AxiePart.Dawn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005BD RID: 1469
		public sealed class Dusk : IState
		{
			// Token: 0x17000E8A RID: 3722
			// (get) Token: 0x06004AE2 RID: 19170 RVA: 0x0007C575 File Offset: 0x0007A775
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E8B RID: 3723
			// (get) Token: 0x06004AE3 RID: 19171 RVA: 0x0007C57D File Offset: 0x0007A77D
			// (set) Token: 0x06004AE4 RID: 19172 RVA: 0x0007C585 File Offset: 0x0007A785
			public AxieDuskPart F0 { get; set; }

			// Token: 0x06004AE5 RID: 19173 RVA: 0x0007C58E File Offset: 0x0007A78E
			internal Dusk(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDuskPart(this.Path.GetNested(0U));
			}

			// Token: 0x140002BB RID: 699
			// (add) Token: 0x06004AE6 RID: 19174 RVA: 0x0007C5C0 File Offset: 0x0007A7C0
			// (remove) Token: 0x06004AE7 RID: 19175 RVA: 0x0007C5F4 File Offset: 0x0007A7F4
			public static event EventHandler<FieldUpdateEventArgs<AxieDuskPart, AxiePart.Dusk>> OnF0Update;

			// Token: 0x06004AE8 RID: 19176 RVA: 0x0007C627 File Offset: 0x0007A827
			public static void ClearF0UpdateHandlers()
			{
				AxiePart.Dusk.OnF0Update = null;
			}

			// Token: 0x06004AE9 RID: 19177 RVA: 0x0007C627 File Offset: 0x0007A827
			public static void ClearUpdateHandlers()
			{
				AxiePart.Dusk.OnF0Update = null;
			}

			// Token: 0x06004AEA RID: 19178 RVA: 0x0007C62F File Offset: 0x0007A82F
			internal static AxiePart.Dusk Deserialize(IReader reader, Path path = null)
			{
				AxiePart.Dusk dusk = new AxiePart.Dusk(path);
				dusk.Replace(reader, false);
				return dusk;
			}

			// Token: 0x06004AEB RID: 19179 RVA: 0x0007C640 File Offset: 0x0007A840
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004AEC RID: 19180 RVA: 0x0007C660 File Offset: 0x0007A860
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004AED RID: 19181 RVA: 0x0007C66D File Offset: 0x0007A86D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDuskPart>(0U, AxieDuskPart.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxiePart.Dusk.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004AEE RID: 19182 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AEF RID: 19183 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AF0 RID: 19184 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004AF1 RID: 19185 RVA: 0x0007C6A8 File Offset: 0x0007A8A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePart.Dusk>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePart.Dusk> e = new FieldUpdateEventArgs<TValue, AxiePart.Dusk>(tag, newValue, oldValue, this);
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
