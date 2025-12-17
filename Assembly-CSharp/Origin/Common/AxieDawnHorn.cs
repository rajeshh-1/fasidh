using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000567 RID: 1383
	public sealed class AxieDawnHorn : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x0600455F RID: 17759 RVA: 0x00074FAD File Offset: 0x000731AD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06004560 RID: 17760 RVA: 0x00074FB5 File Offset: 0x000731B5
		// (set) Token: 0x06004561 RID: 17761 RVA: 0x00074FBD File Offset: 0x000731BD
		public uint Tag { get; set; }

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06004562 RID: 17762 RVA: 0x00074FC6 File Offset: 0x000731C6
		// (set) Token: 0x06004563 RID: 17763 RVA: 0x00074FCE File Offset: 0x000731CE
		public IState Variant { get; set; }

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06004564 RID: 17764 RVA: 0x00074FD7 File Offset: 0x000731D7
		[JsonIgnore]
		public AxieDawnHorn.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDawnHorn.Unknown;
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06004565 RID: 17765 RVA: 0x00074FE4 File Offset: 0x000731E4
		[JsonIgnore]
		public AxieDawnHorn.DawnNewHorn1 DawnNewHorn1Variant
		{
			get
			{
				return this.Variant as AxieDawnHorn.DawnNewHorn1;
			}
		}

		// Token: 0x06004566 RID: 17766 RVA: 0x00074FF1 File Offset: 0x000731F1
		public AxieDawnHorn(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004567 RID: 17767 RVA: 0x00074FFC File Offset: 0x000731FC
		public AxieDawnHorn(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AxieDawnHorn.Unknown(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AxieDawnHorn.Unknown(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AxieDawnHorn.DawnNewHorn1(this.Path.GetNested(1U));
		}

		// Token: 0x06004568 RID: 17768 RVA: 0x00075076 File Offset: 0x00073276
		public static AxieDawnHorn NewUnknown(Path path = null)
		{
			return new AxieDawnHorn(path, 0U);
		}

		// Token: 0x06004569 RID: 17769 RVA: 0x0007507F File Offset: 0x0007327F
		public static AxieDawnHorn NewDawnNewHorn1(Path path = null)
		{
			return new AxieDawnHorn(path, 1U);
		}

		// Token: 0x1400028C RID: 652
		// (add) Token: 0x0600456A RID: 17770 RVA: 0x00075088 File Offset: 0x00073288
		// (remove) Token: 0x0600456B RID: 17771 RVA: 0x000750BC File Offset: 0x000732BC
		public static event EventHandler<VariantUpdateEventArgs<AxieDawnHorn>> OnUpdate;

		// Token: 0x0600456C RID: 17772 RVA: 0x000750EF File Offset: 0x000732EF
		public static void ClearUpdateHandlers()
		{
			AxieDawnHorn.OnUpdate = null;
		}

		// Token: 0x0600456D RID: 17773 RVA: 0x000750F7 File Offset: 0x000732F7
		public static AxieDawnHorn Deserialize(IReader reader, Path path = null)
		{
			AxieDawnHorn axieDawnHorn = new AxieDawnHorn(path);
			axieDawnHorn.Replace(reader, false);
			return axieDawnHorn;
		}

		// Token: 0x0600456E RID: 17774 RVA: 0x00075108 File Offset: 0x00073308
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

		// Token: 0x0600456F RID: 17775 RVA: 0x00075135 File Offset: 0x00073335
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004570 RID: 17776 RVA: 0x00075148 File Offset: 0x00073348
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AxieDawnHorn.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AxieDawnHorn.DawnNewHorn1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06004571 RID: 17777 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004572 RID: 17778 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004573 RID: 17779 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004574 RID: 17780 RVA: 0x0007519C File Offset: 0x0007339C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDawnHorn> e = new VariantUpdateEventArgs<AxieDawnHorn>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDawnHorn>> onUpdate = AxieDawnHorn.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004575 RID: 17781 RVA: 0x00074785 File Offset: 0x00072985
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDawn(null);
		}

		// Token: 0x06004576 RID: 17782 RVA: 0x00064F65 File Offset: 0x00063165
		public AxiePartType PartType()
		{
			return AxiePartType.NewHorn(null);
		}

		// Token: 0x06004577 RID: 17783 RVA: 0x000751E1 File Offset: 0x000733E1
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400147D RID: 5245
		public const uint UnknownTag = 0U;

		// Token: 0x0400147E RID: 5246
		public const uint DawnNewHorn1Tag = 1U;

		// Token: 0x02000568 RID: 1384
		public sealed class Unknown : IState
		{
			// Token: 0x17000DB4 RID: 3508
			// (get) Token: 0x06004578 RID: 17784 RVA: 0x000751E9 File Offset: 0x000733E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004579 RID: 17785 RVA: 0x000751F1 File Offset: 0x000733F1
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600457A RID: 17786 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600457B RID: 17787 RVA: 0x00075209 File Offset: 0x00073409
			internal static AxieDawnHorn.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDawnHorn.Unknown unknown = new AxieDawnHorn.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x0600457C RID: 17788 RVA: 0x0007521C File Offset: 0x0007341C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600457D RID: 17789 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600457E RID: 17790 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600457F RID: 17791 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004580 RID: 17792 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004581 RID: 17793 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004582 RID: 17794 RVA: 0x00075234 File Offset: 0x00073434
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnHorn.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnHorn.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDawnHorn.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000569 RID: 1385
		public sealed class DawnNewHorn1 : IState
		{
			// Token: 0x17000DB5 RID: 3509
			// (get) Token: 0x06004583 RID: 17795 RVA: 0x0007525D File Offset: 0x0007345D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004584 RID: 17796 RVA: 0x00075265 File Offset: 0x00073465
			internal DawnNewHorn1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004585 RID: 17797 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004586 RID: 17798 RVA: 0x0007527D File Offset: 0x0007347D
			internal static AxieDawnHorn.DawnNewHorn1 Deserialize(IReader reader, Path path = null)
			{
				AxieDawnHorn.DawnNewHorn1 dawnNewHorn = new AxieDawnHorn.DawnNewHorn1(path);
				dawnNewHorn.Replace(reader, false);
				return dawnNewHorn;
			}

			// Token: 0x06004587 RID: 17799 RVA: 0x00075290 File Offset: 0x00073490
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004588 RID: 17800 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004589 RID: 17801 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600458A RID: 17802 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600458B RID: 17803 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600458C RID: 17804 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600458D RID: 17805 RVA: 0x000752A8 File Offset: 0x000734A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnHorn.DawnNewHorn1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnHorn.DawnNewHorn1> e = new FieldUpdateEventArgs<TValue, AxieDawnHorn.DawnNewHorn1>(tag, newValue, oldValue, this);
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
