using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200059F RID: 1439
	public sealed class AxieMechEyes : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x060048E3 RID: 18659 RVA: 0x00079669 File Offset: 0x00077869
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x060048E4 RID: 18660 RVA: 0x00079671 File Offset: 0x00077871
		// (set) Token: 0x060048E5 RID: 18661 RVA: 0x00079679 File Offset: 0x00077879
		public uint Tag { get; set; }

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x060048E6 RID: 18662 RVA: 0x00079682 File Offset: 0x00077882
		// (set) Token: 0x060048E7 RID: 18663 RVA: 0x0007968A File Offset: 0x0007788A
		public IState Variant { get; set; }

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x060048E8 RID: 18664 RVA: 0x00079693 File Offset: 0x00077893
		[JsonIgnore]
		public AxieMechEyes.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieMechEyes.Unknown;
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x060048E9 RID: 18665 RVA: 0x000796A0 File Offset: 0x000778A0
		[JsonIgnore]
		public AxieMechEyes.Tetrix TetrixVariant
		{
			get
			{
				return this.Variant as AxieMechEyes.Tetrix;
			}
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x000796AD File Offset: 0x000778AD
		public AxieMechEyes(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x000796B8 File Offset: 0x000778B8
		public AxieMechEyes(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AxieMechEyes.Unknown(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AxieMechEyes.Unknown(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AxieMechEyes.Tetrix(this.Path.GetNested(1U));
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x00079732 File Offset: 0x00077932
		public static AxieMechEyes NewUnknown(Path path = null)
		{
			return new AxieMechEyes(path, 0U);
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x0007973B File Offset: 0x0007793B
		public static AxieMechEyes NewTetrix(Path path = null)
		{
			return new AxieMechEyes(path, 1U);
		}

		// Token: 0x140002A7 RID: 679
		// (add) Token: 0x060048EE RID: 18670 RVA: 0x00079744 File Offset: 0x00077944
		// (remove) Token: 0x060048EF RID: 18671 RVA: 0x00079778 File Offset: 0x00077978
		public static event EventHandler<VariantUpdateEventArgs<AxieMechEyes>> OnUpdate;

		// Token: 0x060048F0 RID: 18672 RVA: 0x000797AB File Offset: 0x000779AB
		public static void ClearUpdateHandlers()
		{
			AxieMechEyes.OnUpdate = null;
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x000797B3 File Offset: 0x000779B3
		public static AxieMechEyes Deserialize(IReader reader, Path path = null)
		{
			AxieMechEyes axieMechEyes = new AxieMechEyes(path);
			axieMechEyes.Replace(reader, false);
			return axieMechEyes;
		}

		// Token: 0x060048F2 RID: 18674 RVA: 0x000797C4 File Offset: 0x000779C4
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

		// Token: 0x060048F3 RID: 18675 RVA: 0x000797F1 File Offset: 0x000779F1
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060048F4 RID: 18676 RVA: 0x00079804 File Offset: 0x00077A04
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AxieMechEyes.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AxieMechEyes.Tetrix.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x060048F5 RID: 18677 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060048F6 RID: 18678 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060048F7 RID: 18679 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060048F8 RID: 18680 RVA: 0x00079858 File Offset: 0x00077A58
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieMechEyes> e = new VariantUpdateEventArgs<AxieMechEyes>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieMechEyes>> onUpdate = AxieMechEyes.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060048F9 RID: 18681 RVA: 0x000791D9 File Offset: 0x000773D9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewMech(null);
		}

		// Token: 0x060048FA RID: 18682 RVA: 0x0006469D File Offset: 0x0006289D
		public AxiePartType PartType()
		{
			return AxiePartType.NewEyes(null);
		}

		// Token: 0x060048FB RID: 18683 RVA: 0x0007989D File Offset: 0x00077A9D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001522 RID: 5410
		public const uint UnknownTag = 0U;

		// Token: 0x04001523 RID: 5411
		public const uint TetrixTag = 1U;

		// Token: 0x020005A0 RID: 1440
		public sealed class Unknown : IState
		{
			// Token: 0x17000E3E RID: 3646
			// (get) Token: 0x060048FC RID: 18684 RVA: 0x000798A5 File Offset: 0x00077AA5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060048FD RID: 18685 RVA: 0x000798AD File Offset: 0x00077AAD
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060048FE RID: 18686 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060048FF RID: 18687 RVA: 0x000798C5 File Offset: 0x00077AC5
			internal static AxieMechEyes.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieMechEyes.Unknown unknown = new AxieMechEyes.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004900 RID: 18688 RVA: 0x000798D8 File Offset: 0x00077AD8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004901 RID: 18689 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004902 RID: 18690 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004903 RID: 18691 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004904 RID: 18692 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004905 RID: 18693 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004906 RID: 18694 RVA: 0x000798F0 File Offset: 0x00077AF0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechEyes.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechEyes.Unknown> e = new FieldUpdateEventArgs<TValue, AxieMechEyes.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005A1 RID: 1441
		public sealed class Tetrix : IState
		{
			// Token: 0x17000E3F RID: 3647
			// (get) Token: 0x06004907 RID: 18695 RVA: 0x00079919 File Offset: 0x00077B19
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004908 RID: 18696 RVA: 0x00079921 File Offset: 0x00077B21
			internal Tetrix(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004909 RID: 18697 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600490A RID: 18698 RVA: 0x00079939 File Offset: 0x00077B39
			internal static AxieMechEyes.Tetrix Deserialize(IReader reader, Path path = null)
			{
				AxieMechEyes.Tetrix tetrix = new AxieMechEyes.Tetrix(path);
				tetrix.Replace(reader, false);
				return tetrix;
			}

			// Token: 0x0600490B RID: 18699 RVA: 0x0007994C File Offset: 0x00077B4C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600490C RID: 18700 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600490D RID: 18701 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600490E RID: 18702 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600490F RID: 18703 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004910 RID: 18704 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004911 RID: 18705 RVA: 0x00079964 File Offset: 0x00077B64
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechEyes.Tetrix>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechEyes.Tetrix> e = new FieldUpdateEventArgs<TValue, AxieMechEyes.Tetrix>(tag, newValue, oldValue, this);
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
