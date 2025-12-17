using System;
using Axie;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200064C RID: 1612
	public sealed class CharacterClass : IEnumState, IState
	{
		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x0600530B RID: 21259 RVA: 0x000860F5 File Offset: 0x000842F5
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x0600530C RID: 21260 RVA: 0x000860FD File Offset: 0x000842FD
		// (set) Token: 0x0600530D RID: 21261 RVA: 0x00086105 File Offset: 0x00084305
		public uint Tag { get; set; }

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x0600530E RID: 21262 RVA: 0x0008610E File Offset: 0x0008430E
		// (set) Token: 0x0600530F RID: 21263 RVA: 0x00086116 File Offset: 0x00084316
		public IState Variant { get; set; }

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06005310 RID: 21264 RVA: 0x0008611F File Offset: 0x0008431F
		[JsonIgnore]
		public CharacterClass.Beast BeastVariant
		{
			get
			{
				return this.Variant as CharacterClass.Beast;
			}
		}

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06005311 RID: 21265 RVA: 0x0008612C File Offset: 0x0008432C
		[JsonIgnore]
		public CharacterClass.Bug BugVariant
		{
			get
			{
				return this.Variant as CharacterClass.Bug;
			}
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06005312 RID: 21266 RVA: 0x00086139 File Offset: 0x00084339
		[JsonIgnore]
		public CharacterClass.Bird BirdVariant
		{
			get
			{
				return this.Variant as CharacterClass.Bird;
			}
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06005313 RID: 21267 RVA: 0x00086146 File Offset: 0x00084346
		[JsonIgnore]
		public CharacterClass.Plant PlantVariant
		{
			get
			{
				return this.Variant as CharacterClass.Plant;
			}
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06005314 RID: 21268 RVA: 0x00086153 File Offset: 0x00084353
		[JsonIgnore]
		public CharacterClass.Aquatic AquaticVariant
		{
			get
			{
				return this.Variant as CharacterClass.Aquatic;
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06005315 RID: 21269 RVA: 0x00086160 File Offset: 0x00084360
		[JsonIgnore]
		public CharacterClass.Reptile ReptileVariant
		{
			get
			{
				return this.Variant as CharacterClass.Reptile;
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06005316 RID: 21270 RVA: 0x0008616D File Offset: 0x0008436D
		[JsonIgnore]
		public CharacterClass.Mech MechVariant
		{
			get
			{
				return this.Variant as CharacterClass.Mech;
			}
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06005317 RID: 21271 RVA: 0x0008617A File Offset: 0x0008437A
		[JsonIgnore]
		public CharacterClass.Dawn DawnVariant
		{
			get
			{
				return this.Variant as CharacterClass.Dawn;
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06005318 RID: 21272 RVA: 0x00086187 File Offset: 0x00084387
		[JsonIgnore]
		public CharacterClass.Dusk DuskVariant
		{
			get
			{
				return this.Variant as CharacterClass.Dusk;
			}
		}

		// Token: 0x06005319 RID: 21273 RVA: 0x00086194 File Offset: 0x00084394
		public CharacterClass(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600531A RID: 21274 RVA: 0x000861A0 File Offset: 0x000843A0
		public CharacterClass(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new CharacterClass.Beast(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new CharacterClass.Bug(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new CharacterClass.Bird(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new CharacterClass.Plant(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new CharacterClass.Aquatic(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new CharacterClass.Reptile(this.Path.GetNested(5U));
				return;
			case 8U:
				this.Variant = new CharacterClass.Mech(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new CharacterClass.Dawn(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new CharacterClass.Dusk(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new CharacterClass.Beast(this.Path.GetNested(0U));
		}

		// Token: 0x0600531B RID: 21275 RVA: 0x000862F2 File Offset: 0x000844F2
		public static CharacterClass NewBeast(Path path = null)
		{
			return new CharacterClass(path, 0U);
		}

		// Token: 0x0600531C RID: 21276 RVA: 0x000862FB File Offset: 0x000844FB
		public static CharacterClass NewBug(Path path = null)
		{
			return new CharacterClass(path, 1U);
		}

		// Token: 0x0600531D RID: 21277 RVA: 0x00086304 File Offset: 0x00084504
		public static CharacterClass NewBird(Path path = null)
		{
			return new CharacterClass(path, 2U);
		}

		// Token: 0x0600531E RID: 21278 RVA: 0x0008630D File Offset: 0x0008450D
		public static CharacterClass NewPlant(Path path = null)
		{
			return new CharacterClass(path, 3U);
		}

		// Token: 0x0600531F RID: 21279 RVA: 0x00086316 File Offset: 0x00084516
		public static CharacterClass NewAquatic(Path path = null)
		{
			return new CharacterClass(path, 4U);
		}

		// Token: 0x06005320 RID: 21280 RVA: 0x0008631F File Offset: 0x0008451F
		public static CharacterClass NewReptile(Path path = null)
		{
			return new CharacterClass(path, 5U);
		}

		// Token: 0x06005321 RID: 21281 RVA: 0x00086328 File Offset: 0x00084528
		public static CharacterClass NewMech(Path path = null)
		{
			return new CharacterClass(path, 8U);
		}

		// Token: 0x06005322 RID: 21282 RVA: 0x00086331 File Offset: 0x00084531
		public static CharacterClass NewDawn(Path path = null)
		{
			return new CharacterClass(path, 9U);
		}

		// Token: 0x06005323 RID: 21283 RVA: 0x0008633B File Offset: 0x0008453B
		public static CharacterClass NewDusk(Path path = null)
		{
			return new CharacterClass(path, 10U);
		}

		// Token: 0x140002E1 RID: 737
		// (add) Token: 0x06005324 RID: 21284 RVA: 0x00086348 File Offset: 0x00084548
		// (remove) Token: 0x06005325 RID: 21285 RVA: 0x0008637C File Offset: 0x0008457C
		public static event EventHandler<VariantUpdateEventArgs<CharacterClass>> OnUpdate;

		// Token: 0x06005326 RID: 21286 RVA: 0x000863AF File Offset: 0x000845AF
		public static void ClearUpdateHandlers()
		{
			CharacterClass.OnUpdate = null;
		}

		// Token: 0x06005327 RID: 21287 RVA: 0x000863B7 File Offset: 0x000845B7
		public static CharacterClass Deserialize(IReader reader, Path path = null)
		{
			CharacterClass characterClass = new CharacterClass(path);
			characterClass.Replace(reader, false);
			return characterClass;
		}

		// Token: 0x06005328 RID: 21288 RVA: 0x000863C8 File Offset: 0x000845C8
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

		// Token: 0x06005329 RID: 21289 RVA: 0x00086451 File Offset: 0x00084651
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600532A RID: 21290 RVA: 0x00086464 File Offset: 0x00084664
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, CharacterClass.Beast.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, CharacterClass.Bug.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, CharacterClass.Bird.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, CharacterClass.Plant.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, CharacterClass.Aquatic.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, CharacterClass.Reptile.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, CharacterClass.Mech.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, CharacterClass.Dawn.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, CharacterClass.Dusk.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600532B RID: 21291 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600532C RID: 21292 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600532D RID: 21293 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600532E RID: 21294 RVA: 0x000865B0 File Offset: 0x000847B0
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<CharacterClass> e = new VariantUpdateEventArgs<CharacterClass>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<CharacterClass>> onUpdate = CharacterClass.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x0600532F RID: 21295 RVA: 0x000865F5 File Offset: 0x000847F5
		public string Name
		{
			get
			{
				return this.Variant.GetType().Name.Replace("Variant", string.Empty);
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06005330 RID: 21296 RVA: 0x00086618 File Offset: 0x00084818
		public AxieClass AxieClass
		{
			get
			{
				AxieClass result;
				if (Enum.TryParse<AxieClass>(this.Name, out result))
				{
					return result;
				}
				return AxieClass.None;
			}
		}

		// Token: 0x06005331 RID: 21297 RVA: 0x00086638 File Offset: 0x00084838
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x040016EE RID: 5870
		public const uint BeastTag = 0U;

		// Token: 0x040016EF RID: 5871
		public const uint BugTag = 1U;

		// Token: 0x040016F0 RID: 5872
		public const uint BirdTag = 2U;

		// Token: 0x040016F1 RID: 5873
		public const uint PlantTag = 3U;

		// Token: 0x040016F2 RID: 5874
		public const uint AquaticTag = 4U;

		// Token: 0x040016F3 RID: 5875
		public const uint ReptileTag = 5U;

		// Token: 0x040016F4 RID: 5876
		public const uint MechTag = 8U;

		// Token: 0x040016F5 RID: 5877
		public const uint DawnTag = 9U;

		// Token: 0x040016F6 RID: 5878
		public const uint DuskTag = 10U;

		// Token: 0x0200064D RID: 1613
		public sealed class Beast : IState
		{
			// Token: 0x17000FDA RID: 4058
			// (get) Token: 0x06005332 RID: 21298 RVA: 0x00086640 File Offset: 0x00084840
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005333 RID: 21299 RVA: 0x00086648 File Offset: 0x00084848
			internal Beast(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005334 RID: 21300 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005335 RID: 21301 RVA: 0x00086660 File Offset: 0x00084860
			internal static CharacterClass.Beast Deserialize(IReader reader, Path path = null)
			{
				CharacterClass.Beast beast = new CharacterClass.Beast(path);
				beast.Replace(reader, false);
				return beast;
			}

			// Token: 0x06005336 RID: 21302 RVA: 0x00086670 File Offset: 0x00084870
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005337 RID: 21303 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005338 RID: 21304 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005339 RID: 21305 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600533A RID: 21306 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600533B RID: 21307 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600533C RID: 21308 RVA: 0x00086688 File Offset: 0x00084888
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CharacterClass.Beast>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CharacterClass.Beast> e = new FieldUpdateEventArgs<TValue, CharacterClass.Beast>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200064E RID: 1614
		public sealed class Bug : IState
		{
			// Token: 0x17000FDB RID: 4059
			// (get) Token: 0x0600533D RID: 21309 RVA: 0x000866B1 File Offset: 0x000848B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600533E RID: 21310 RVA: 0x000866B9 File Offset: 0x000848B9
			internal Bug(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600533F RID: 21311 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005340 RID: 21312 RVA: 0x000866D1 File Offset: 0x000848D1
			internal static CharacterClass.Bug Deserialize(IReader reader, Path path = null)
			{
				CharacterClass.Bug bug = new CharacterClass.Bug(path);
				bug.Replace(reader, false);
				return bug;
			}

			// Token: 0x06005341 RID: 21313 RVA: 0x000866E4 File Offset: 0x000848E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005342 RID: 21314 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005343 RID: 21315 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005344 RID: 21316 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005345 RID: 21317 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005346 RID: 21318 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005347 RID: 21319 RVA: 0x000866FC File Offset: 0x000848FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CharacterClass.Bug>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CharacterClass.Bug> e = new FieldUpdateEventArgs<TValue, CharacterClass.Bug>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200064F RID: 1615
		public sealed class Bird : IState
		{
			// Token: 0x17000FDC RID: 4060
			// (get) Token: 0x06005348 RID: 21320 RVA: 0x00086725 File Offset: 0x00084925
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005349 RID: 21321 RVA: 0x0008672D File Offset: 0x0008492D
			internal Bird(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600534A RID: 21322 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600534B RID: 21323 RVA: 0x00086745 File Offset: 0x00084945
			internal static CharacterClass.Bird Deserialize(IReader reader, Path path = null)
			{
				CharacterClass.Bird bird = new CharacterClass.Bird(path);
				bird.Replace(reader, false);
				return bird;
			}

			// Token: 0x0600534C RID: 21324 RVA: 0x00086758 File Offset: 0x00084958
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600534D RID: 21325 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600534E RID: 21326 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600534F RID: 21327 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005350 RID: 21328 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005351 RID: 21329 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005352 RID: 21330 RVA: 0x00086770 File Offset: 0x00084970
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CharacterClass.Bird>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CharacterClass.Bird> e = new FieldUpdateEventArgs<TValue, CharacterClass.Bird>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000650 RID: 1616
		public sealed class Plant : IState
		{
			// Token: 0x17000FDD RID: 4061
			// (get) Token: 0x06005353 RID: 21331 RVA: 0x00086799 File Offset: 0x00084999
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005354 RID: 21332 RVA: 0x000867A1 File Offset: 0x000849A1
			internal Plant(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005355 RID: 21333 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005356 RID: 21334 RVA: 0x000867B9 File Offset: 0x000849B9
			internal static CharacterClass.Plant Deserialize(IReader reader, Path path = null)
			{
				CharacterClass.Plant plant = new CharacterClass.Plant(path);
				plant.Replace(reader, false);
				return plant;
			}

			// Token: 0x06005357 RID: 21335 RVA: 0x000867CC File Offset: 0x000849CC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005358 RID: 21336 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005359 RID: 21337 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600535A RID: 21338 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600535B RID: 21339 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600535C RID: 21340 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600535D RID: 21341 RVA: 0x000867E4 File Offset: 0x000849E4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CharacterClass.Plant>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CharacterClass.Plant> e = new FieldUpdateEventArgs<TValue, CharacterClass.Plant>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000651 RID: 1617
		public sealed class Aquatic : IState
		{
			// Token: 0x17000FDE RID: 4062
			// (get) Token: 0x0600535E RID: 21342 RVA: 0x0008680D File Offset: 0x00084A0D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600535F RID: 21343 RVA: 0x00086815 File Offset: 0x00084A15
			internal Aquatic(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005360 RID: 21344 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005361 RID: 21345 RVA: 0x0008682D File Offset: 0x00084A2D
			internal static CharacterClass.Aquatic Deserialize(IReader reader, Path path = null)
			{
				CharacterClass.Aquatic aquatic = new CharacterClass.Aquatic(path);
				aquatic.Replace(reader, false);
				return aquatic;
			}

			// Token: 0x06005362 RID: 21346 RVA: 0x00086840 File Offset: 0x00084A40
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005363 RID: 21347 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005364 RID: 21348 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005365 RID: 21349 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005366 RID: 21350 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005367 RID: 21351 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005368 RID: 21352 RVA: 0x00086858 File Offset: 0x00084A58
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CharacterClass.Aquatic>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CharacterClass.Aquatic> e = new FieldUpdateEventArgs<TValue, CharacterClass.Aquatic>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000652 RID: 1618
		public sealed class Reptile : IState
		{
			// Token: 0x17000FDF RID: 4063
			// (get) Token: 0x06005369 RID: 21353 RVA: 0x00086881 File Offset: 0x00084A81
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600536A RID: 21354 RVA: 0x00086889 File Offset: 0x00084A89
			internal Reptile(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600536B RID: 21355 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600536C RID: 21356 RVA: 0x000868A1 File Offset: 0x00084AA1
			internal static CharacterClass.Reptile Deserialize(IReader reader, Path path = null)
			{
				CharacterClass.Reptile reptile = new CharacterClass.Reptile(path);
				reptile.Replace(reader, false);
				return reptile;
			}

			// Token: 0x0600536D RID: 21357 RVA: 0x000868B4 File Offset: 0x00084AB4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600536E RID: 21358 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600536F RID: 21359 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005370 RID: 21360 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005371 RID: 21361 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005372 RID: 21362 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005373 RID: 21363 RVA: 0x000868CC File Offset: 0x00084ACC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CharacterClass.Reptile>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CharacterClass.Reptile> e = new FieldUpdateEventArgs<TValue, CharacterClass.Reptile>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000653 RID: 1619
		public sealed class Mech : IState
		{
			// Token: 0x17000FE0 RID: 4064
			// (get) Token: 0x06005374 RID: 21364 RVA: 0x000868F5 File Offset: 0x00084AF5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005375 RID: 21365 RVA: 0x000868FD File Offset: 0x00084AFD
			internal Mech(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005376 RID: 21366 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005377 RID: 21367 RVA: 0x00086915 File Offset: 0x00084B15
			internal static CharacterClass.Mech Deserialize(IReader reader, Path path = null)
			{
				CharacterClass.Mech mech = new CharacterClass.Mech(path);
				mech.Replace(reader, false);
				return mech;
			}

			// Token: 0x06005378 RID: 21368 RVA: 0x00086928 File Offset: 0x00084B28
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005379 RID: 21369 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600537A RID: 21370 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600537B RID: 21371 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600537C RID: 21372 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600537D RID: 21373 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600537E RID: 21374 RVA: 0x00086940 File Offset: 0x00084B40
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CharacterClass.Mech>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CharacterClass.Mech> e = new FieldUpdateEventArgs<TValue, CharacterClass.Mech>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000654 RID: 1620
		public sealed class Dawn : IState
		{
			// Token: 0x17000FE1 RID: 4065
			// (get) Token: 0x0600537F RID: 21375 RVA: 0x00086969 File Offset: 0x00084B69
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005380 RID: 21376 RVA: 0x00086971 File Offset: 0x00084B71
			internal Dawn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005381 RID: 21377 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005382 RID: 21378 RVA: 0x00086989 File Offset: 0x00084B89
			internal static CharacterClass.Dawn Deserialize(IReader reader, Path path = null)
			{
				CharacterClass.Dawn dawn = new CharacterClass.Dawn(path);
				dawn.Replace(reader, false);
				return dawn;
			}

			// Token: 0x06005383 RID: 21379 RVA: 0x0008699C File Offset: 0x00084B9C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005384 RID: 21380 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005385 RID: 21381 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005386 RID: 21382 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005387 RID: 21383 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005388 RID: 21384 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005389 RID: 21385 RVA: 0x000869B4 File Offset: 0x00084BB4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CharacterClass.Dawn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CharacterClass.Dawn> e = new FieldUpdateEventArgs<TValue, CharacterClass.Dawn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000655 RID: 1621
		public sealed class Dusk : IState
		{
			// Token: 0x17000FE2 RID: 4066
			// (get) Token: 0x0600538A RID: 21386 RVA: 0x000869DD File Offset: 0x00084BDD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600538B RID: 21387 RVA: 0x000869E5 File Offset: 0x00084BE5
			internal Dusk(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600538C RID: 21388 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600538D RID: 21389 RVA: 0x000869FD File Offset: 0x00084BFD
			internal static CharacterClass.Dusk Deserialize(IReader reader, Path path = null)
			{
				CharacterClass.Dusk dusk = new CharacterClass.Dusk(path);
				dusk.Replace(reader, false);
				return dusk;
			}

			// Token: 0x0600538E RID: 21390 RVA: 0x00086A10 File Offset: 0x00084C10
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600538F RID: 21391 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005390 RID: 21392 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005391 RID: 21393 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005392 RID: 21394 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005393 RID: 21395 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005394 RID: 21396 RVA: 0x00086A28 File Offset: 0x00084C28
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CharacterClass.Dusk>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CharacterClass.Dusk> e = new FieldUpdateEventArgs<TValue, CharacterClass.Dusk>(tag, newValue, oldValue, this);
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
