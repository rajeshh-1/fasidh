using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005A7 RID: 1447
	public sealed class AxieMechMouth : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x0600495B RID: 18779 RVA: 0x00079E89 File Offset: 0x00078089
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x0600495C RID: 18780 RVA: 0x00079E91 File Offset: 0x00078091
		// (set) Token: 0x0600495D RID: 18781 RVA: 0x00079E99 File Offset: 0x00078099
		public uint Tag { get; set; }

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x0600495E RID: 18782 RVA: 0x00079EA2 File Offset: 0x000780A2
		// (set) Token: 0x0600495F RID: 18783 RVA: 0x00079EAA File Offset: 0x000780AA
		public IState Variant { get; set; }

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06004960 RID: 18784 RVA: 0x00079EB3 File Offset: 0x000780B3
		[JsonIgnore]
		public AxieMechMouth.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieMechMouth.Unknown;
			}
		}

		// Token: 0x06004961 RID: 18785 RVA: 0x00079EC0 File Offset: 0x000780C0
		public AxieMechMouth(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004962 RID: 18786 RVA: 0x00079ECC File Offset: 0x000780CC
		public AxieMechMouth(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AxieMechMouth.Unknown(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AxieMechMouth.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004963 RID: 18787 RVA: 0x00079F28 File Offset: 0x00078128
		public static AxieMechMouth NewUnknown(Path path = null)
		{
			return new AxieMechMouth(path, 0U);
		}

		// Token: 0x140002A9 RID: 681
		// (add) Token: 0x06004964 RID: 18788 RVA: 0x00079F34 File Offset: 0x00078134
		// (remove) Token: 0x06004965 RID: 18789 RVA: 0x00079F68 File Offset: 0x00078168
		public static event EventHandler<VariantUpdateEventArgs<AxieMechMouth>> OnUpdate;

		// Token: 0x06004966 RID: 18790 RVA: 0x00079F9B File Offset: 0x0007819B
		public static void ClearUpdateHandlers()
		{
			AxieMechMouth.OnUpdate = null;
		}

		// Token: 0x06004967 RID: 18791 RVA: 0x00079FA3 File Offset: 0x000781A3
		public static AxieMechMouth Deserialize(IReader reader, Path path = null)
		{
			AxieMechMouth axieMechMouth = new AxieMechMouth(path);
			axieMechMouth.Replace(reader, false);
			return axieMechMouth;
		}

		// Token: 0x06004968 RID: 18792 RVA: 0x00079FB4 File Offset: 0x000781B4
		public WireType? GetWireType(uint tag)
		{
			if (tag == 0U)
			{
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004969 RID: 18793 RVA: 0x00079FD4 File Offset: 0x000781D4
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600496A RID: 18794 RVA: 0x00079FE7 File Offset: 0x000781E7
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AxieMechMouth.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600496B RID: 18795 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600496C RID: 18796 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600496D RID: 18797 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600496E RID: 18798 RVA: 0x0007A010 File Offset: 0x00078210
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieMechMouth> e = new VariantUpdateEventArgs<AxieMechMouth>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieMechMouth>> onUpdate = AxieMechMouth.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600496F RID: 18799 RVA: 0x000791D9 File Offset: 0x000773D9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewMech(null);
		}

		// Token: 0x06004970 RID: 18800 RVA: 0x0006578D File Offset: 0x0006398D
		public AxiePartType PartType()
		{
			return AxiePartType.NewMouth(null);
		}

		// Token: 0x06004971 RID: 18801 RVA: 0x0007A055 File Offset: 0x00078255
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001536 RID: 5430
		public const uint UnknownTag = 0U;

		// Token: 0x020005A8 RID: 1448
		public sealed class Unknown : IState
		{
			// Token: 0x17000E4F RID: 3663
			// (get) Token: 0x06004972 RID: 18802 RVA: 0x0007A05D File Offset: 0x0007825D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004973 RID: 18803 RVA: 0x0007A065 File Offset: 0x00078265
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004974 RID: 18804 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004975 RID: 18805 RVA: 0x0007A07D File Offset: 0x0007827D
			internal static AxieMechMouth.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieMechMouth.Unknown unknown = new AxieMechMouth.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004976 RID: 18806 RVA: 0x0007A090 File Offset: 0x00078290
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004977 RID: 18807 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004978 RID: 18808 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004979 RID: 18809 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600497A RID: 18810 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600497B RID: 18811 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600497C RID: 18812 RVA: 0x0007A0A8 File Offset: 0x000782A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechMouth.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechMouth.Unknown> e = new FieldUpdateEventArgs<TValue, AxieMechMouth.Unknown>(tag, newValue, oldValue, this);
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
