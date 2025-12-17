using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200059C RID: 1436
	public sealed class AxieMechEars : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x060048B4 RID: 18612 RVA: 0x00079345 File Offset: 0x00077545
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x060048B5 RID: 18613 RVA: 0x0007934D File Offset: 0x0007754D
		// (set) Token: 0x060048B6 RID: 18614 RVA: 0x00079355 File Offset: 0x00077555
		public uint Tag { get; set; }

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x060048B7 RID: 18615 RVA: 0x0007935E File Offset: 0x0007755E
		// (set) Token: 0x060048B8 RID: 18616 RVA: 0x00079366 File Offset: 0x00077566
		public IState Variant { get; set; }

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x060048B9 RID: 18617 RVA: 0x0007936F File Offset: 0x0007756F
		[JsonIgnore]
		public AxieMechEars.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieMechEars.Unknown;
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x060048BA RID: 18618 RVA: 0x0007937C File Offset: 0x0007757C
		[JsonIgnore]
		public AxieMechEars.MechNewEars1 MechNewEars1Variant
		{
			get
			{
				return this.Variant as AxieMechEars.MechNewEars1;
			}
		}

		// Token: 0x060048BB RID: 18619 RVA: 0x00079389 File Offset: 0x00077589
		public AxieMechEars(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060048BC RID: 18620 RVA: 0x00079394 File Offset: 0x00077594
		public AxieMechEars(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AxieMechEars.Unknown(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AxieMechEars.Unknown(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AxieMechEars.MechNewEars1(this.Path.GetNested(1U));
		}

		// Token: 0x060048BD RID: 18621 RVA: 0x0007940E File Offset: 0x0007760E
		public static AxieMechEars NewUnknown(Path path = null)
		{
			return new AxieMechEars(path, 0U);
		}

		// Token: 0x060048BE RID: 18622 RVA: 0x00079417 File Offset: 0x00077617
		public static AxieMechEars NewMechNewEars1(Path path = null)
		{
			return new AxieMechEars(path, 1U);
		}

		// Token: 0x140002A6 RID: 678
		// (add) Token: 0x060048BF RID: 18623 RVA: 0x00079420 File Offset: 0x00077620
		// (remove) Token: 0x060048C0 RID: 18624 RVA: 0x00079454 File Offset: 0x00077654
		public static event EventHandler<VariantUpdateEventArgs<AxieMechEars>> OnUpdate;

		// Token: 0x060048C1 RID: 18625 RVA: 0x00079487 File Offset: 0x00077687
		public static void ClearUpdateHandlers()
		{
			AxieMechEars.OnUpdate = null;
		}

		// Token: 0x060048C2 RID: 18626 RVA: 0x0007948F File Offset: 0x0007768F
		public static AxieMechEars Deserialize(IReader reader, Path path = null)
		{
			AxieMechEars axieMechEars = new AxieMechEars(path);
			axieMechEars.Replace(reader, false);
			return axieMechEars;
		}

		// Token: 0x060048C3 RID: 18627 RVA: 0x000794A0 File Offset: 0x000776A0
		public WireType? GetWireType(uint tag)
		{
			if (tag == 0U)
			{
				return new WireType?(WireType.Sized);
			}
			if (tag != 1U)
			{
				return null;
			}
			return new WireType?(WireType.Sized);
		}

		// Token: 0x060048C4 RID: 18628 RVA: 0x000794CD File Offset: 0x000776CD
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060048C5 RID: 18629 RVA: 0x000794E0 File Offset: 0x000776E0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AxieMechEars.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AxieMechEars.MechNewEars1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x060048C6 RID: 18630 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060048C7 RID: 18631 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060048C8 RID: 18632 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060048C9 RID: 18633 RVA: 0x00079534 File Offset: 0x00077734
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieMechEars> e = new VariantUpdateEventArgs<AxieMechEars>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieMechEars>> onUpdate = AxieMechEars.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060048CA RID: 18634 RVA: 0x000791D9 File Offset: 0x000773D9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewMech(null);
		}

		// Token: 0x060048CB RID: 18635 RVA: 0x00063E41 File Offset: 0x00062041
		public AxiePartType PartType()
		{
			return AxiePartType.NewEars(null);
		}

		// Token: 0x060048CC RID: 18636 RVA: 0x00079579 File Offset: 0x00077779
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400151A RID: 5402
		public const uint UnknownTag = 0U;

		// Token: 0x0400151B RID: 5403
		public const uint MechNewEars1Tag = 1U;

		// Token: 0x0200059D RID: 1437
		public sealed class Unknown : IState
		{
			// Token: 0x17000E37 RID: 3639
			// (get) Token: 0x060048CD RID: 18637 RVA: 0x00079581 File Offset: 0x00077781
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060048CE RID: 18638 RVA: 0x00079589 File Offset: 0x00077789
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060048CF RID: 18639 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060048D0 RID: 18640 RVA: 0x000795A1 File Offset: 0x000777A1
			internal static AxieMechEars.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieMechEars.Unknown unknown = new AxieMechEars.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060048D1 RID: 18641 RVA: 0x000795B4 File Offset: 0x000777B4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060048D2 RID: 18642 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060048D3 RID: 18643 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060048D4 RID: 18644 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048D5 RID: 18645 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048D6 RID: 18646 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048D7 RID: 18647 RVA: 0x000795CC File Offset: 0x000777CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechEars.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechEars.Unknown> e = new FieldUpdateEventArgs<TValue, AxieMechEars.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200059E RID: 1438
		public sealed class MechNewEars1 : IState
		{
			// Token: 0x17000E38 RID: 3640
			// (get) Token: 0x060048D8 RID: 18648 RVA: 0x000795F5 File Offset: 0x000777F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060048D9 RID: 18649 RVA: 0x000795FD File Offset: 0x000777FD
			internal MechNewEars1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060048DA RID: 18650 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060048DB RID: 18651 RVA: 0x00079615 File Offset: 0x00077815
			internal static AxieMechEars.MechNewEars1 Deserialize(IReader reader, Path path = null)
			{
				AxieMechEars.MechNewEars1 mechNewEars = new AxieMechEars.MechNewEars1(path);
				mechNewEars.Replace(reader, false);
				return mechNewEars;
			}

			// Token: 0x060048DC RID: 18652 RVA: 0x00079628 File Offset: 0x00077828
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060048DD RID: 18653 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060048DE RID: 18654 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060048DF RID: 18655 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048E0 RID: 18656 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048E1 RID: 18657 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048E2 RID: 18658 RVA: 0x00079640 File Offset: 0x00077840
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechEars.MechNewEars1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechEars.MechNewEars1> e = new FieldUpdateEventArgs<TValue, AxieMechEars.MechNewEars1>(tag, newValue, oldValue, this);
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
