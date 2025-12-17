using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000622 RID: 1570
	public sealed class AxieReptileEyes : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06005081 RID: 20609 RVA: 0x00082C11 File Offset: 0x00080E11
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06005082 RID: 20610 RVA: 0x00082C19 File Offset: 0x00080E19
		// (set) Token: 0x06005083 RID: 20611 RVA: 0x00082C21 File Offset: 0x00080E21
		public uint Tag { get; set; }

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06005084 RID: 20612 RVA: 0x00082C2A File Offset: 0x00080E2A
		// (set) Token: 0x06005085 RID: 20613 RVA: 0x00082C32 File Offset: 0x00080E32
		public IState Variant { get; set; }

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06005086 RID: 20614 RVA: 0x00082C3B File Offset: 0x00080E3B
		[JsonIgnore]
		public AxieReptileEyes.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieReptileEyes.Unknown;
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06005087 RID: 20615 RVA: 0x00082C48 File Offset: 0x00080E48
		[JsonIgnore]
		public AxieReptileEyes.Gecko GeckoVariant
		{
			get
			{
				return this.Variant as AxieReptileEyes.Gecko;
			}
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06005088 RID: 20616 RVA: 0x00082C55 File Offset: 0x00080E55
		[JsonIgnore]
		public AxieReptileEyes.Tricky TrickyVariant
		{
			get
			{
				return this.Variant as AxieReptileEyes.Tricky;
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06005089 RID: 20617 RVA: 0x00082C62 File Offset: 0x00080E62
		[JsonIgnore]
		public AxieReptileEyes.Scar ScarVariant
		{
			get
			{
				return this.Variant as AxieReptileEyes.Scar;
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x0600508A RID: 20618 RVA: 0x00082C6F File Offset: 0x00080E6F
		[JsonIgnore]
		public AxieReptileEyes.Topaz TopazVariant
		{
			get
			{
				return this.Variant as AxieReptileEyes.Topaz;
			}
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x0600508B RID: 20619 RVA: 0x00082C7C File Offset: 0x00080E7C
		[JsonIgnore]
		public AxieReptileEyes.Punky PunkyVariant
		{
			get
			{
				return this.Variant as AxieReptileEyes.Punky;
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x0600508C RID: 20620 RVA: 0x00082C89 File Offset: 0x00080E89
		[JsonIgnore]
		public AxieReptileEyes.HardBoiled HardBoiledVariant
		{
			get
			{
				return this.Variant as AxieReptileEyes.HardBoiled;
			}
		}

		// Token: 0x0600508D RID: 20621 RVA: 0x00082C96 File Offset: 0x00080E96
		public AxieReptileEyes(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600508E RID: 20622 RVA: 0x00082CA0 File Offset: 0x00080EA0
		public AxieReptileEyes(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieReptileEyes.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieReptileEyes.Punky(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieReptileEyes.Gecko(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieReptileEyes.HardBoiled(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieReptileEyes.Tricky(this.Path.GetNested(4U));
				return;
			case 8U:
				this.Variant = new AxieReptileEyes.Scar(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieReptileEyes.Topaz(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxieReptileEyes.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x0600508F RID: 20623 RVA: 0x00082DC1 File Offset: 0x00080FC1
		public static AxieReptileEyes NewUnknown(Path path = null)
		{
			return new AxieReptileEyes(path, 0U);
		}

		// Token: 0x06005090 RID: 20624 RVA: 0x00082DCA File Offset: 0x00080FCA
		public static AxieReptileEyes NewGecko(Path path = null)
		{
			return new AxieReptileEyes(path, 2U);
		}

		// Token: 0x06005091 RID: 20625 RVA: 0x00082DD3 File Offset: 0x00080FD3
		public static AxieReptileEyes NewTricky(Path path = null)
		{
			return new AxieReptileEyes(path, 4U);
		}

		// Token: 0x06005092 RID: 20626 RVA: 0x00082DDC File Offset: 0x00080FDC
		public static AxieReptileEyes NewScar(Path path = null)
		{
			return new AxieReptileEyes(path, 8U);
		}

		// Token: 0x06005093 RID: 20627 RVA: 0x00082DE5 File Offset: 0x00080FE5
		public static AxieReptileEyes NewTopaz(Path path = null)
		{
			return new AxieReptileEyes(path, 10U);
		}

		// Token: 0x06005094 RID: 20628 RVA: 0x00082DEF File Offset: 0x00080FEF
		public static AxieReptileEyes NewPunky(Path path = null)
		{
			return new AxieReptileEyes(path, 1U);
		}

		// Token: 0x06005095 RID: 20629 RVA: 0x00082DF8 File Offset: 0x00080FF8
		public static AxieReptileEyes NewHardBoiled(Path path = null)
		{
			return new AxieReptileEyes(path, 3U);
		}

		// Token: 0x140002CF RID: 719
		// (add) Token: 0x06005096 RID: 20630 RVA: 0x00082E04 File Offset: 0x00081004
		// (remove) Token: 0x06005097 RID: 20631 RVA: 0x00082E38 File Offset: 0x00081038
		public static event EventHandler<VariantUpdateEventArgs<AxieReptileEyes>> OnUpdate;

		// Token: 0x06005098 RID: 20632 RVA: 0x00082E6B File Offset: 0x0008106B
		public static void ClearUpdateHandlers()
		{
			AxieReptileEyes.OnUpdate = null;
		}

		// Token: 0x06005099 RID: 20633 RVA: 0x00082E73 File Offset: 0x00081073
		public static AxieReptileEyes Deserialize(IReader reader, Path path = null)
		{
			AxieReptileEyes axieReptileEyes = new AxieReptileEyes(path);
			axieReptileEyes.Replace(reader, false);
			return axieReptileEyes;
		}

		// Token: 0x0600509A RID: 20634 RVA: 0x00082E84 File Offset: 0x00081084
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
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x0600509B RID: 20635 RVA: 0x00082EFF File Offset: 0x000810FF
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600509C RID: 20636 RVA: 0x00082F14 File Offset: 0x00081114
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieReptileEyes.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieReptileEyes.Punky.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieReptileEyes.Gecko.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieReptileEyes.HardBoiled.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieReptileEyes.Tricky.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieReptileEyes.Scar.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieReptileEyes.Topaz.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600509D RID: 20637 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600509E RID: 20638 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600509F RID: 20639 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060050A0 RID: 20640 RVA: 0x00083024 File Offset: 0x00081224
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieReptileEyes> e = new VariantUpdateEventArgs<AxieReptileEyes>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieReptileEyes>> onUpdate = AxieReptileEyes.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060050A1 RID: 20641 RVA: 0x00081EB9 File Offset: 0x000800B9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewReptile(null);
		}

		// Token: 0x060050A2 RID: 20642 RVA: 0x0006469D File Offset: 0x0006289D
		public AxiePartType PartType()
		{
			return AxiePartType.NewEyes(null);
		}

		// Token: 0x060050A3 RID: 20643 RVA: 0x00083069 File Offset: 0x00081269
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001677 RID: 5751
		public const uint UnknownTag = 0U;

		// Token: 0x04001678 RID: 5752
		public const uint GeckoTag = 2U;

		// Token: 0x04001679 RID: 5753
		public const uint TrickyTag = 4U;

		// Token: 0x0400167A RID: 5754
		public const uint ScarTag = 8U;

		// Token: 0x0400167B RID: 5755
		public const uint TopazTag = 10U;

		// Token: 0x0400167C RID: 5756
		public const uint PunkyTag = 1U;

		// Token: 0x0400167D RID: 5757
		public const uint HardBoiledTag = 3U;

		// Token: 0x02000623 RID: 1571
		public sealed class Unknown : IState
		{
			// Token: 0x17000F71 RID: 3953
			// (get) Token: 0x060050A4 RID: 20644 RVA: 0x00083071 File Offset: 0x00081271
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060050A5 RID: 20645 RVA: 0x00083079 File Offset: 0x00081279
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060050A6 RID: 20646 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060050A7 RID: 20647 RVA: 0x00083091 File Offset: 0x00081291
			internal static AxieReptileEyes.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEyes.Unknown unknown = new AxieReptileEyes.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060050A8 RID: 20648 RVA: 0x000830A4 File Offset: 0x000812A4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060050A9 RID: 20649 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060050AA RID: 20650 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060050AB RID: 20651 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050AC RID: 20652 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050AD RID: 20653 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050AE RID: 20654 RVA: 0x000830BC File Offset: 0x000812BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEyes.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEyes.Unknown> e = new FieldUpdateEventArgs<TValue, AxieReptileEyes.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000624 RID: 1572
		public sealed class Gecko : IState
		{
			// Token: 0x17000F72 RID: 3954
			// (get) Token: 0x060050AF RID: 20655 RVA: 0x000830E5 File Offset: 0x000812E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060050B0 RID: 20656 RVA: 0x000830ED File Offset: 0x000812ED
			internal Gecko(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060050B1 RID: 20657 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060050B2 RID: 20658 RVA: 0x00083105 File Offset: 0x00081305
			internal static AxieReptileEyes.Gecko Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEyes.Gecko gecko = new AxieReptileEyes.Gecko(path);
				gecko.Replace(reader, false);
				return gecko;
			}

			// Token: 0x060050B3 RID: 20659 RVA: 0x00083118 File Offset: 0x00081318
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060050B4 RID: 20660 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060050B5 RID: 20661 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060050B6 RID: 20662 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050B7 RID: 20663 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050B8 RID: 20664 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050B9 RID: 20665 RVA: 0x00083130 File Offset: 0x00081330
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEyes.Gecko>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEyes.Gecko> e = new FieldUpdateEventArgs<TValue, AxieReptileEyes.Gecko>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000625 RID: 1573
		public sealed class Tricky : IState
		{
			// Token: 0x17000F73 RID: 3955
			// (get) Token: 0x060050BA RID: 20666 RVA: 0x00083159 File Offset: 0x00081359
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060050BB RID: 20667 RVA: 0x00083161 File Offset: 0x00081361
			internal Tricky(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060050BC RID: 20668 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060050BD RID: 20669 RVA: 0x00083179 File Offset: 0x00081379
			internal static AxieReptileEyes.Tricky Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEyes.Tricky tricky = new AxieReptileEyes.Tricky(path);
				tricky.Replace(reader, false);
				return tricky;
			}

			// Token: 0x060050BE RID: 20670 RVA: 0x0008318C File Offset: 0x0008138C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060050BF RID: 20671 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060050C0 RID: 20672 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060050C1 RID: 20673 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050C2 RID: 20674 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050C3 RID: 20675 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050C4 RID: 20676 RVA: 0x000831A4 File Offset: 0x000813A4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEyes.Tricky>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEyes.Tricky> e = new FieldUpdateEventArgs<TValue, AxieReptileEyes.Tricky>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000626 RID: 1574
		public sealed class Scar : IState
		{
			// Token: 0x17000F74 RID: 3956
			// (get) Token: 0x060050C5 RID: 20677 RVA: 0x000831CD File Offset: 0x000813CD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060050C6 RID: 20678 RVA: 0x000831D5 File Offset: 0x000813D5
			internal Scar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060050C7 RID: 20679 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060050C8 RID: 20680 RVA: 0x000831ED File Offset: 0x000813ED
			internal static AxieReptileEyes.Scar Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEyes.Scar scar = new AxieReptileEyes.Scar(path);
				scar.Replace(reader, false);
				return scar;
			}

			// Token: 0x060050C9 RID: 20681 RVA: 0x00083200 File Offset: 0x00081400
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060050CA RID: 20682 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060050CB RID: 20683 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060050CC RID: 20684 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050CD RID: 20685 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050CE RID: 20686 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050CF RID: 20687 RVA: 0x00083218 File Offset: 0x00081418
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEyes.Scar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEyes.Scar> e = new FieldUpdateEventArgs<TValue, AxieReptileEyes.Scar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000627 RID: 1575
		public sealed class Topaz : IState
		{
			// Token: 0x17000F75 RID: 3957
			// (get) Token: 0x060050D0 RID: 20688 RVA: 0x00083241 File Offset: 0x00081441
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060050D1 RID: 20689 RVA: 0x00083249 File Offset: 0x00081449
			internal Topaz(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060050D2 RID: 20690 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060050D3 RID: 20691 RVA: 0x00083261 File Offset: 0x00081461
			internal static AxieReptileEyes.Topaz Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEyes.Topaz topaz = new AxieReptileEyes.Topaz(path);
				topaz.Replace(reader, false);
				return topaz;
			}

			// Token: 0x060050D4 RID: 20692 RVA: 0x00083274 File Offset: 0x00081474
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060050D5 RID: 20693 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060050D6 RID: 20694 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060050D7 RID: 20695 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050D8 RID: 20696 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050D9 RID: 20697 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050DA RID: 20698 RVA: 0x0008328C File Offset: 0x0008148C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEyes.Topaz>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEyes.Topaz> e = new FieldUpdateEventArgs<TValue, AxieReptileEyes.Topaz>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000628 RID: 1576
		public sealed class Punky : IState
		{
			// Token: 0x17000F76 RID: 3958
			// (get) Token: 0x060050DB RID: 20699 RVA: 0x000832B5 File Offset: 0x000814B5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060050DC RID: 20700 RVA: 0x000832BD File Offset: 0x000814BD
			internal Punky(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060050DD RID: 20701 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060050DE RID: 20702 RVA: 0x000832D5 File Offset: 0x000814D5
			internal static AxieReptileEyes.Punky Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEyes.Punky punky = new AxieReptileEyes.Punky(path);
				punky.Replace(reader, false);
				return punky;
			}

			// Token: 0x060050DF RID: 20703 RVA: 0x000832E8 File Offset: 0x000814E8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060050E0 RID: 20704 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060050E1 RID: 20705 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060050E2 RID: 20706 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050E3 RID: 20707 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050E4 RID: 20708 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050E5 RID: 20709 RVA: 0x00083300 File Offset: 0x00081500
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEyes.Punky>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEyes.Punky> e = new FieldUpdateEventArgs<TValue, AxieReptileEyes.Punky>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000629 RID: 1577
		public sealed class HardBoiled : IState
		{
			// Token: 0x17000F77 RID: 3959
			// (get) Token: 0x060050E6 RID: 20710 RVA: 0x00083329 File Offset: 0x00081529
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060050E7 RID: 20711 RVA: 0x00083331 File Offset: 0x00081531
			internal HardBoiled(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060050E8 RID: 20712 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060050E9 RID: 20713 RVA: 0x00083349 File Offset: 0x00081549
			internal static AxieReptileEyes.HardBoiled Deserialize(IReader reader, Path path = null)
			{
				AxieReptileEyes.HardBoiled hardBoiled = new AxieReptileEyes.HardBoiled(path);
				hardBoiled.Replace(reader, false);
				return hardBoiled;
			}

			// Token: 0x060050EA RID: 20714 RVA: 0x0008335C File Offset: 0x0008155C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060050EB RID: 20715 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060050EC RID: 20716 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060050ED RID: 20717 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050EE RID: 20718 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050EF RID: 20719 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060050F0 RID: 20720 RVA: 0x00083374 File Offset: 0x00081574
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileEyes.HardBoiled>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileEyes.HardBoiled> e = new FieldUpdateEventArgs<TValue, AxieReptileEyes.HardBoiled>(tag, newValue, oldValue, this);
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
