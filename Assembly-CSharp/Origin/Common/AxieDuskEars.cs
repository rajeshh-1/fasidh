using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200057C RID: 1404
	public sealed class AxieDuskEars : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060046B6 RID: 18102 RVA: 0x00076B4D File Offset: 0x00074D4D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060046B7 RID: 18103 RVA: 0x00076B55 File Offset: 0x00074D55
		// (set) Token: 0x060046B8 RID: 18104 RVA: 0x00076B5D File Offset: 0x00074D5D
		public uint Tag { get; set; }

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x060046B9 RID: 18105 RVA: 0x00076B66 File Offset: 0x00074D66
		// (set) Token: 0x060046BA RID: 18106 RVA: 0x00076B6E File Offset: 0x00074D6E
		public IState Variant { get; set; }

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x060046BB RID: 18107 RVA: 0x00076B77 File Offset: 0x00074D77
		[JsonIgnore]
		public AxieDuskEars.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDuskEars.Unknown;
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x060046BC RID: 18108 RVA: 0x00076B84 File Offset: 0x00074D84
		[JsonIgnore]
		public AxieDuskEars.CursedDoll CursedDollVariant
		{
			get
			{
				return this.Variant as AxieDuskEars.CursedDoll;
			}
		}

		// Token: 0x060046BD RID: 18109 RVA: 0x00076B91 File Offset: 0x00074D91
		public AxieDuskEars(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060046BE RID: 18110 RVA: 0x00076B9C File Offset: 0x00074D9C
		public AxieDuskEars(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AxieDuskEars.Unknown(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AxieDuskEars.Unknown(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AxieDuskEars.CursedDoll(this.Path.GetNested(1U));
		}

		// Token: 0x060046BF RID: 18111 RVA: 0x00076C16 File Offset: 0x00074E16
		public static AxieDuskEars NewUnknown(Path path = null)
		{
			return new AxieDuskEars(path, 0U);
		}

		// Token: 0x060046C0 RID: 18112 RVA: 0x00076C1F File Offset: 0x00074E1F
		public static AxieDuskEars NewCursedDoll(Path path = null)
		{
			return new AxieDuskEars(path, 1U);
		}

		// Token: 0x14000297 RID: 663
		// (add) Token: 0x060046C1 RID: 18113 RVA: 0x00076C28 File Offset: 0x00074E28
		// (remove) Token: 0x060046C2 RID: 18114 RVA: 0x00076C5C File Offset: 0x00074E5C
		public static event EventHandler<VariantUpdateEventArgs<AxieDuskEars>> OnUpdate;

		// Token: 0x060046C3 RID: 18115 RVA: 0x00076C8F File Offset: 0x00074E8F
		public static void ClearUpdateHandlers()
		{
			AxieDuskEars.OnUpdate = null;
		}

		// Token: 0x060046C4 RID: 18116 RVA: 0x00076C97 File Offset: 0x00074E97
		public static AxieDuskEars Deserialize(IReader reader, Path path = null)
		{
			AxieDuskEars axieDuskEars = new AxieDuskEars(path);
			axieDuskEars.Replace(reader, false);
			return axieDuskEars;
		}

		// Token: 0x060046C5 RID: 18117 RVA: 0x00076CA8 File Offset: 0x00074EA8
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

		// Token: 0x060046C6 RID: 18118 RVA: 0x00076CD5 File Offset: 0x00074ED5
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060046C7 RID: 18119 RVA: 0x00076CE8 File Offset: 0x00074EE8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AxieDuskEars.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AxieDuskEars.CursedDoll.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x060046C8 RID: 18120 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060046C9 RID: 18121 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060046CA RID: 18122 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060046CB RID: 18123 RVA: 0x00076D3C File Offset: 0x00074F3C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDuskEars> e = new VariantUpdateEventArgs<AxieDuskEars>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDuskEars>> onUpdate = AxieDuskEars.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060046CC RID: 18124 RVA: 0x00076A55 File Offset: 0x00074C55
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDusk(null);
		}

		// Token: 0x060046CD RID: 18125 RVA: 0x00063E41 File Offset: 0x00062041
		public AxiePartType PartType()
		{
			return AxiePartType.NewEars(null);
		}

		// Token: 0x060046CE RID: 18126 RVA: 0x00076D81 File Offset: 0x00074F81
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040014BD RID: 5309
		public const uint UnknownTag = 0U;

		// Token: 0x040014BE RID: 5310
		public const uint CursedDollTag = 1U;

		// Token: 0x0200057D RID: 1405
		public sealed class Unknown : IState
		{
			// Token: 0x17000DE9 RID: 3561
			// (get) Token: 0x060046CF RID: 18127 RVA: 0x00076D89 File Offset: 0x00074F89
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060046D0 RID: 18128 RVA: 0x00076D91 File Offset: 0x00074F91
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060046D1 RID: 18129 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060046D2 RID: 18130 RVA: 0x00076DA9 File Offset: 0x00074FA9
			internal static AxieDuskEars.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDuskEars.Unknown unknown = new AxieDuskEars.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060046D3 RID: 18131 RVA: 0x00076DBC File Offset: 0x00074FBC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060046D4 RID: 18132 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060046D5 RID: 18133 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060046D6 RID: 18134 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046D7 RID: 18135 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046D8 RID: 18136 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046D9 RID: 18137 RVA: 0x00076DD4 File Offset: 0x00074FD4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskEars.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskEars.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDuskEars.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200057E RID: 1406
		public sealed class CursedDoll : IState
		{
			// Token: 0x17000DEA RID: 3562
			// (get) Token: 0x060046DA RID: 18138 RVA: 0x00076DFD File Offset: 0x00074FFD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060046DB RID: 18139 RVA: 0x00076E05 File Offset: 0x00075005
			internal CursedDoll(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060046DC RID: 18140 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060046DD RID: 18141 RVA: 0x00076E1D File Offset: 0x0007501D
			internal static AxieDuskEars.CursedDoll Deserialize(IReader reader, Path path = null)
			{
				AxieDuskEars.CursedDoll cursedDoll = new AxieDuskEars.CursedDoll(path);
				cursedDoll.Replace(reader, false);
				return cursedDoll;
			}

			// Token: 0x060046DE RID: 18142 RVA: 0x00076E30 File Offset: 0x00075030
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060046DF RID: 18143 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060046E0 RID: 18144 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060046E1 RID: 18145 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046E2 RID: 18146 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046E3 RID: 18147 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046E4 RID: 18148 RVA: 0x00076E48 File Offset: 0x00075048
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskEars.CursedDoll>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskEars.CursedDoll> e = new FieldUpdateEventArgs<TValue, AxieDuskEars.CursedDoll>(tag, newValue, oldValue, this);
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
