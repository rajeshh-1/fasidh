using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000618 RID: 1560
	public sealed class AxieReptileEars : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06004FF7 RID: 20471 RVA: 0x000822DD File Offset: 0x000804DD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06004FF8 RID: 20472 RVA: 0x000822E5 File Offset: 0x000804E5
		// (set) Token: 0x06004FF9 RID: 20473 RVA: 0x000822ED File Offset: 0x000804ED
		public uint Tag { get; set; }

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06004FFA RID: 20474 RVA: 0x000822F6 File Offset: 0x000804F6
		// (set) Token: 0x06004FFB RID: 20475 RVA: 0x000822FE File Offset: 0x000804FE
		public IState Variant { get; set; }

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06004FFC RID: 20476 RVA: 0x00082307 File Offset: 0x00080507
		[JsonIgnore]
		public AxieReptileEars.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieReptileEars.Unknown;
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06004FFD RID: 20477 RVA: 0x00082314 File Offset: 0x00080514
		[JsonIgnore]
		public AxieReptileEars.Pogona PogonaVariant
		{
			get
			{
				return this.Variant as AxieReptileEars.Pogona;
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06004FFE RID: 20478 RVA: 0x00082321 File Offset: 0x00080521
		[JsonIgnore]
		public AxieReptileEars.Friezard FriezardVariant
		{
			get
			{
				return this.Variant as AxieReptileEars.Friezard;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06004FFF RID: 20479 RVA: 0x0008232E File Offset: 0x0008052E
		[JsonIgnore]
		public AxieReptileEars.CurvedSpine CurvedSpineVariant
		{
			get
			{
				return this.Variant as AxieReptileEars.CurvedSpine;
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06005000 RID: 20480 RVA: 0x0008233B File Offset: 0x0008053B
		[JsonIgnore]
		public AxieReptileEars.SmallFrill SmallFrillVariant
		{
			get
			{
				return this.Variant as AxieReptileEars.SmallFrill;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06005001 RID: 20481 RVA: 0x00082348 File Offset: 0x00080548
		[JsonIgnore]
		public AxieReptileEars.Swirl SwirlVariant
		{
			get
			{
				return this.Variant as AxieReptileEars.Swirl;
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06005002 RID: 20482 RVA: 0x00082355 File Offset: 0x00080555
		[JsonIgnore]
		public AxieReptileEars.Sidebarb SidebarbVariant
		{
			get
			{
				return this.Variant as AxieReptileEars.Sidebarb;
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06005003 RID: 20483 RVA: 0x00082362 File Offset: 0x00080562
		[JsonIgnore]
		public AxieReptileEars.VenomNail VenomNailVariant
		{
			get
			{
				return this.Variant as AxieReptileEars.VenomNail;
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06005004 RID: 20484 RVA: 0x0008236F File Offset: 0x0008056F
		[JsonIgnore]
		public AxieReptileEars.HiddenEars HiddenEarsVariant
		{
			get
			{
				return this.Variant as AxieReptileEars.HiddenEars;
			}
		}

		// Token: 0x06005005 RID: 20485 RVA: 0x0008237C File Offset: 0x0008057C
		public AxieReptileEars(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06005006 RID: 20486 RVA: 0x00082388 File Offset: 0x00080588
		public AxieReptileEars(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieReptileEars.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieReptileEars.VenomNail(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieReptileEars.Pogona(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieReptileEars.HiddenEars(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieReptileEars.Friezard(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieReptileEars.CurvedSpine(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieReptileEars.SmallFrill(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieReptileEars.Swirl(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieReptileEars.Sidebarb(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieReptileEars.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06005007 RID: 20487 RVA: 0x000824E2 File Offset: 0x000806E2
		public static AxieReptileEars NewUnknown(Path path = null)
		{
			return new AxieReptileEars(path, 0U);
		}

		// Token: 0x06005008 RID: 20488 RVA: 0x000824EB File Offset: 0x000806EB
		public static AxieReptileEars NewPogona(Path path = null)
		{
			return new AxieReptileEars(path, 2U);
		}

		// Token: 0x06005009 RID: 20489 RVA: 0x000824F4 File Offset: 0x000806F4
		public static AxieReptileEars NewFriezard(Path path = null)
		{
			return new AxieReptileEars(path, 4U);
		}

		// Token: 0x0600500A RID: 20490 RVA: 0x000824FD File Offset: 0x000806FD
		public static AxieReptileEars NewCurvedSpine(Path path = null)
		{
			return new AxieReptileEars(path, 6U);
		}

		// Token: 0x0600500B RID: 20491 RVA: 0x00082506 File Offset: 0x00080706
		public static AxieReptileEars NewSmallFrill(Path path = null)
		{
			return new AxieReptileEars(path, 8U);
		}

		// Token: 0x0600500C RID: 20492 RVA: 0x0008250F File Offset: 0x0008070F
		public static AxieReptileEars NewSwirl(Path path = null)
		{
			return new AxieReptileEars(path, 10U);
		}

		// Token: 0x0600500D RID: 20493 RVA: 0x00082519 File Offset: 0x00080719
		public static AxieReptileEars NewSidebarb(Path path = null)
		{
			return new AxieReptileEars(path, 12U);
		}

		// Token: 0x0600500E RID: 20494 RVA: 0x00082523 File Offset: 0x00080723
		public static AxieReptileEars NewVenomNail(Path path = null)
		{
			return new AxieReptileEars(path, 1U);
		}

		// Token: 0x0600500F RID: 20495 RVA: 0x0008252C File Offset: 0x0008072C
		public static AxieReptileEars NewHiddenEars(Path path = null)
		{
			return new AxieReptileEars(path, 3U);
		}

		// Token: 0x140002CE RID: 718
		// (add) Token: 0x06005010 RID: 20496 RVA: 0x00082538 File Offset: 0x00080738
		// (remove) Token: 0x06005011 RID: 20497 RVA: 0x0008256C File Offset: 0x0008076C
		public static event EventHandler<VariantUpdateEventArgs<AxieReptileEars>> OnUpdate;

		// Token: 0x06005012 RID: 20498 RVA: 0x0008259F File Offset: 0x0008079F
		public static void ClearUpdateHandlers()
		{
			AxieReptileEars.OnUpdate = null;
		}

		// Token: 0x06005013 RID: 20499 RVA: 0x000825A7 File Offset: 0x000807A7
		public static AxieReptileEars Deserialize(IReader reader, Path path = null)
		{
			AxieReptileEars axieReptileEars = new AxieReptileEars(path);
			axieReptileEars.Replace(reader, false);
			return axieReptileEars;
		}

		// Token: 0x06005014 RID: 20500 RVA: 0x000825B8 File Offset: 0x000807B8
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

		// Token: 0x06005015 RID: 20501 RVA: 0x00082649 File Offset: 0x00080849
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06005016 RID: 20502 RVA: 0x0008265C File Offset: 0x0008085C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieReptileEars.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieReptileEars.VenomNail.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieReptileEars.Pogona.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieReptileEars.HiddenEars.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieReptileEars.Friezard.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieReptileEars.CurvedSpine.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieReptileEars.SmallFrill.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieReptileEars.Swirl.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieReptileEars.Sidebarb.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06005017 RID: 20503 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005018 RID: 20504 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005019 RID: 20505 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600501A RID: 20506 RVA: 0x000827B0 File Offset: 0x000809B0
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieReptileEars> e = new VariantUpdateEventArgs<AxieReptileEars>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieReptileEars>> onUpdate = AxieReptileEars.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600501B RID: 20507 RVA: 0x00081EB9 File Offset: 0x000800B9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewReptile(null);
		}

		// Token: 0x0600501C RID: 20508 RVA: 0x00063E41 File Offset: 0x00062041
		public AxiePartType PartType()
		{
			return AxiePartType.NewEars(null);
		}

		// Token: 0x0600501D RID: 20509 RVA: 0x000827F5 File Offset: 0x000809F5
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001661 RID: 5729
		public const uint UnknownTag = 0U;

		// Token: 0x04001662 RID: 5730
		public const uint PogonaTag = 2U;

		// Token: 0x04001663 RID: 5731
		public const uint FriezardTag = 4U;

		// Token: 0x04001664 RID: 5732
		public const uint CurvedSpineTag = 6U;

		// Token: 0x04001665 RID: 5733
		public const uint SmallFrillTag = 8U;

		// Token: 0x04001666 RID: 5734
		public const uint SwirlTag = 10U;

		// Token: 0x04001667 RID: 5735
		public const uint SidebarbTag = 12U;

		// Token: 0x04001668 RID: 5736
		public const uint VenomNailTag = 1U;

		// Token: 0x04001669 RID: 5737
		public const uint HiddenEarsTag = 3U;

		// Token: 0x02000619 RID: 1561
		public sealed class Unknown : IState
		{
			// Token: 0x17000F5E RID: 3934
			// (get) Token: 0x0600501E RID: 20510 RVA: 0x000827FD File Offset: 0x000809FD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600501F RID: 20511 RVA: 0x00082805 File Offset: 0x00080A05
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005020 RID: 20512 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005021 RID: 20513 RVA: 0x0008281D File Offset: 0x00080A1D
			internal static AxieReptileEars.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEars.Unknown unknown = new AxieReptileEars.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06005022 RID: 20514 RVA: 0x00082830 File Offset: 0x00080A30
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005023 RID: 20515 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005024 RID: 20516 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005025 RID: 20517 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005026 RID: 20518 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005027 RID: 20519 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005028 RID: 20520 RVA: 0x00082848 File Offset: 0x00080A48
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEars.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEars.Unknown> e = new FieldUpdateEventArgs<TValue, AxieReptileEars.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200061A RID: 1562
		public sealed class Pogona : IState
		{
			// Token: 0x17000F5F RID: 3935
			// (get) Token: 0x06005029 RID: 20521 RVA: 0x00082871 File Offset: 0x00080A71
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600502A RID: 20522 RVA: 0x00082879 File Offset: 0x00080A79
			internal Pogona(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600502B RID: 20523 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600502C RID: 20524 RVA: 0x00082891 File Offset: 0x00080A91
			internal static AxieReptileEars.Pogona Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEars.Pogona pogona = new AxieReptileEars.Pogona(path);
				pogona.Replace(reader, false);
				return pogona;
			}

			// Token: 0x0600502D RID: 20525 RVA: 0x000828A4 File Offset: 0x00080AA4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600502E RID: 20526 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600502F RID: 20527 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005030 RID: 20528 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005031 RID: 20529 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005032 RID: 20530 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005033 RID: 20531 RVA: 0x000828BC File Offset: 0x00080ABC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEars.Pogona>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEars.Pogona> e = new FieldUpdateEventArgs<TValue, AxieReptileEars.Pogona>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200061B RID: 1563
		public sealed class Friezard : IState
		{
			// Token: 0x17000F60 RID: 3936
			// (get) Token: 0x06005034 RID: 20532 RVA: 0x000828E5 File Offset: 0x00080AE5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005035 RID: 20533 RVA: 0x000828ED File Offset: 0x00080AED
			internal Friezard(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005036 RID: 20534 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005037 RID: 20535 RVA: 0x00082905 File Offset: 0x00080B05
			internal static AxieReptileEars.Friezard Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEars.Friezard friezard = new AxieReptileEars.Friezard(path);
				friezard.Replace(reader, false);
				return friezard;
			}

			// Token: 0x06005038 RID: 20536 RVA: 0x00082918 File Offset: 0x00080B18
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005039 RID: 20537 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600503A RID: 20538 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600503B RID: 20539 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600503C RID: 20540 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600503D RID: 20541 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600503E RID: 20542 RVA: 0x00082930 File Offset: 0x00080B30
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEars.Friezard>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEars.Friezard> e = new FieldUpdateEventArgs<TValue, AxieReptileEars.Friezard>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200061C RID: 1564
		public sealed class CurvedSpine : IState
		{
			// Token: 0x17000F61 RID: 3937
			// (get) Token: 0x0600503F RID: 20543 RVA: 0x00082959 File Offset: 0x00080B59
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005040 RID: 20544 RVA: 0x00082961 File Offset: 0x00080B61
			internal CurvedSpine(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005041 RID: 20545 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005042 RID: 20546 RVA: 0x00082979 File Offset: 0x00080B79
			internal static AxieReptileEars.CurvedSpine Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEars.CurvedSpine curvedSpine = new AxieReptileEars.CurvedSpine(path);
				curvedSpine.Replace(reader, false);
				return curvedSpine;
			}

			// Token: 0x06005043 RID: 20547 RVA: 0x0008298C File Offset: 0x00080B8C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005044 RID: 20548 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005045 RID: 20549 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005046 RID: 20550 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005047 RID: 20551 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005048 RID: 20552 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005049 RID: 20553 RVA: 0x000829A4 File Offset: 0x00080BA4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEars.CurvedSpine>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEars.CurvedSpine> e = new FieldUpdateEventArgs<TValue, AxieReptileEars.CurvedSpine>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200061D RID: 1565
		public sealed class SmallFrill : IState
		{
			// Token: 0x17000F62 RID: 3938
			// (get) Token: 0x0600504A RID: 20554 RVA: 0x000829CD File Offset: 0x00080BCD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600504B RID: 20555 RVA: 0x000829D5 File Offset: 0x00080BD5
			internal SmallFrill(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600504C RID: 20556 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600504D RID: 20557 RVA: 0x000829ED File Offset: 0x00080BED
			internal static AxieReptileEars.SmallFrill Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEars.SmallFrill smallFrill = new AxieReptileEars.SmallFrill(path);
				smallFrill.Replace(reader, false);
				return smallFrill;
			}

			// Token: 0x0600504E RID: 20558 RVA: 0x00082A00 File Offset: 0x00080C00
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600504F RID: 20559 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005050 RID: 20560 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005051 RID: 20561 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005052 RID: 20562 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005053 RID: 20563 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005054 RID: 20564 RVA: 0x00082A18 File Offset: 0x00080C18
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEars.SmallFrill>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEars.SmallFrill> e = new FieldUpdateEventArgs<TValue, AxieReptileEars.SmallFrill>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200061E RID: 1566
		public sealed class Swirl : IState
		{
			// Token: 0x17000F63 RID: 3939
			// (get) Token: 0x06005055 RID: 20565 RVA: 0x00082A41 File Offset: 0x00080C41
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005056 RID: 20566 RVA: 0x00082A49 File Offset: 0x00080C49
			internal Swirl(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005057 RID: 20567 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005058 RID: 20568 RVA: 0x00082A61 File Offset: 0x00080C61
			internal static AxieReptileEars.Swirl Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEars.Swirl swirl = new AxieReptileEars.Swirl(path);
				swirl.Replace(reader, false);
				return swirl;
			}

			// Token: 0x06005059 RID: 20569 RVA: 0x00082A74 File Offset: 0x00080C74
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600505A RID: 20570 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600505B RID: 20571 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600505C RID: 20572 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600505D RID: 20573 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600505E RID: 20574 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600505F RID: 20575 RVA: 0x00082A8C File Offset: 0x00080C8C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEars.Swirl>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEars.Swirl> e = new FieldUpdateEventArgs<TValue, AxieReptileEars.Swirl>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200061F RID: 1567
		public sealed class Sidebarb : IState
		{
			// Token: 0x17000F64 RID: 3940
			// (get) Token: 0x06005060 RID: 20576 RVA: 0x00082AB5 File Offset: 0x00080CB5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005061 RID: 20577 RVA: 0x00082ABD File Offset: 0x00080CBD
			internal Sidebarb(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005062 RID: 20578 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005063 RID: 20579 RVA: 0x00082AD5 File Offset: 0x00080CD5
			internal static AxieReptileEars.Sidebarb Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEars.Sidebarb sidebarb = new AxieReptileEars.Sidebarb(path);
				sidebarb.Replace(reader, false);
				return sidebarb;
			}

			// Token: 0x06005064 RID: 20580 RVA: 0x00082AE8 File Offset: 0x00080CE8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005065 RID: 20581 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005066 RID: 20582 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005067 RID: 20583 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005068 RID: 20584 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005069 RID: 20585 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600506A RID: 20586 RVA: 0x00082B00 File Offset: 0x00080D00
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEars.Sidebarb>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEars.Sidebarb> e = new FieldUpdateEventArgs<TValue, AxieReptileEars.Sidebarb>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000620 RID: 1568
		public sealed class VenomNail : IState
		{
			// Token: 0x17000F65 RID: 3941
			// (get) Token: 0x0600506B RID: 20587 RVA: 0x00082B29 File Offset: 0x00080D29
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600506C RID: 20588 RVA: 0x00082B31 File Offset: 0x00080D31
			internal VenomNail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600506D RID: 20589 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600506E RID: 20590 RVA: 0x00082B49 File Offset: 0x00080D49
			internal static AxieReptileEars.VenomNail Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEars.VenomNail venomNail = new AxieReptileEars.VenomNail(path);
				venomNail.Replace(reader, false);
				return venomNail;
			}

			// Token: 0x0600506F RID: 20591 RVA: 0x00082B5C File Offset: 0x00080D5C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005070 RID: 20592 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005071 RID: 20593 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005072 RID: 20594 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005073 RID: 20595 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005074 RID: 20596 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005075 RID: 20597 RVA: 0x00082B74 File Offset: 0x00080D74
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEars.VenomNail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEars.VenomNail> e = new FieldUpdateEventArgs<TValue, AxieReptileEars.VenomNail>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000621 RID: 1569
		public sealed class HiddenEars : IState
		{
			// Token: 0x17000F66 RID: 3942
			// (get) Token: 0x06005076 RID: 20598 RVA: 0x00082B9D File Offset: 0x00080D9D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005077 RID: 20599 RVA: 0x00082BA5 File Offset: 0x00080DA5
			internal HiddenEars(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005078 RID: 20600 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005079 RID: 20601 RVA: 0x00082BBD File Offset: 0x00080DBD
			internal static AxieReptileEars.HiddenEars Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEars.HiddenEars hiddenEars = new AxieReptileEars.HiddenEars(path);
				hiddenEars.Replace(reader, false);
				return hiddenEars;
			}

			// Token: 0x0600507A RID: 20602 RVA: 0x00082BD0 File Offset: 0x00080DD0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600507B RID: 20603 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600507C RID: 20604 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600507D RID: 20605 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600507E RID: 20606 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600507F RID: 20607 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005080 RID: 20608 RVA: 0x00082BE8 File Offset: 0x00080DE8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEars.HiddenEars>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEars.HiddenEars> e = new FieldUpdateEventArgs<TValue, AxieReptileEars.HiddenEars>(tag, newValue, oldValue, this);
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
