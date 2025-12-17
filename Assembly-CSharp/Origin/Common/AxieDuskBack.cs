using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000579 RID: 1401
	public sealed class AxieDuskBack : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06004687 RID: 18055 RVA: 0x00076821 File Offset: 0x00074A21
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06004688 RID: 18056 RVA: 0x00076829 File Offset: 0x00074A29
		// (set) Token: 0x06004689 RID: 18057 RVA: 0x00076831 File Offset: 0x00074A31
		public uint Tag { get; set; }

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x0600468A RID: 18058 RVA: 0x0007683A File Offset: 0x00074A3A
		// (set) Token: 0x0600468B RID: 18059 RVA: 0x00076842 File Offset: 0x00074A42
		public IState Variant { get; set; }

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x0600468C RID: 18060 RVA: 0x0007684B File Offset: 0x00074A4B
		[JsonIgnore]
		public AxieDuskBack.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDuskBack.Unknown;
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x0600468D RID: 18061 RVA: 0x00076858 File Offset: 0x00074A58
		[JsonIgnore]
		public AxieDuskBack.GreedyUrn GreedyUrnVariant
		{
			get
			{
				return this.Variant as AxieDuskBack.GreedyUrn;
			}
		}

		// Token: 0x0600468E RID: 18062 RVA: 0x00076865 File Offset: 0x00074A65
		public AxieDuskBack(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600468F RID: 18063 RVA: 0x00076870 File Offset: 0x00074A70
		public AxieDuskBack(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AxieDuskBack.Unknown(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AxieDuskBack.Unknown(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AxieDuskBack.GreedyUrn(this.Path.GetNested(1U));
		}

		// Token: 0x06004690 RID: 18064 RVA: 0x000768EA File Offset: 0x00074AEA
		public static AxieDuskBack NewUnknown(Path path = null)
		{
			return new AxieDuskBack(path, 0U);
		}

		// Token: 0x06004691 RID: 18065 RVA: 0x000768F3 File Offset: 0x00074AF3
		public static AxieDuskBack NewGreedyUrn(Path path = null)
		{
			return new AxieDuskBack(path, 1U);
		}

		// Token: 0x14000296 RID: 662
		// (add) Token: 0x06004692 RID: 18066 RVA: 0x000768FC File Offset: 0x00074AFC
		// (remove) Token: 0x06004693 RID: 18067 RVA: 0x00076930 File Offset: 0x00074B30
		public static event EventHandler<VariantUpdateEventArgs<AxieDuskBack>> OnUpdate;

		// Token: 0x06004694 RID: 18068 RVA: 0x00076963 File Offset: 0x00074B63
		public static void ClearUpdateHandlers()
		{
			AxieDuskBack.OnUpdate = null;
		}

		// Token: 0x06004695 RID: 18069 RVA: 0x0007696B File Offset: 0x00074B6B
		public static AxieDuskBack Deserialize(IReader reader, Path path = null)
		{
			AxieDuskBack axieDuskBack = new AxieDuskBack(path);
			axieDuskBack.Replace(reader, false);
			return axieDuskBack;
		}

		// Token: 0x06004696 RID: 18070 RVA: 0x0007697C File Offset: 0x00074B7C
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

		// Token: 0x06004697 RID: 18071 RVA: 0x000769A9 File Offset: 0x00074BA9
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004698 RID: 18072 RVA: 0x000769BC File Offset: 0x00074BBC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AxieDuskBack.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AxieDuskBack.GreedyUrn.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06004699 RID: 18073 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600469A RID: 18074 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600469B RID: 18075 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600469C RID: 18076 RVA: 0x00076A10 File Offset: 0x00074C10
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDuskBack> e = new VariantUpdateEventArgs<AxieDuskBack>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDuskBack>> onUpdate = AxieDuskBack.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600469D RID: 18077 RVA: 0x00076A55 File Offset: 0x00074C55
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDusk(null);
		}

		// Token: 0x0600469E RID: 18078 RVA: 0x0006363D File Offset: 0x0006183D
		public AxiePartType PartType()
		{
			return AxiePartType.NewBack(null);
		}

		// Token: 0x0600469F RID: 18079 RVA: 0x00076A5D File Offset: 0x00074C5D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040014B5 RID: 5301
		public const uint UnknownTag = 0U;

		// Token: 0x040014B6 RID: 5302
		public const uint GreedyUrnTag = 1U;

		// Token: 0x0200057A RID: 1402
		public sealed class Unknown : IState
		{
			// Token: 0x17000DE2 RID: 3554
			// (get) Token: 0x060046A0 RID: 18080 RVA: 0x00076A65 File Offset: 0x00074C65
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060046A1 RID: 18081 RVA: 0x00076A6D File Offset: 0x00074C6D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060046A2 RID: 18082 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060046A3 RID: 18083 RVA: 0x00076A85 File Offset: 0x00074C85
			internal static AxieDuskBack.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDuskBack.Unknown unknown = new AxieDuskBack.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060046A4 RID: 18084 RVA: 0x00076A98 File Offset: 0x00074C98
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060046A5 RID: 18085 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060046A6 RID: 18086 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060046A7 RID: 18087 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046A8 RID: 18088 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046A9 RID: 18089 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046AA RID: 18090 RVA: 0x00076AB0 File Offset: 0x00074CB0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskBack.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskBack.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDuskBack.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200057B RID: 1403
		public sealed class GreedyUrn : IState
		{
			// Token: 0x17000DE3 RID: 3555
			// (get) Token: 0x060046AB RID: 18091 RVA: 0x00076AD9 File Offset: 0x00074CD9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060046AC RID: 18092 RVA: 0x00076AE1 File Offset: 0x00074CE1
			internal GreedyUrn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060046AD RID: 18093 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060046AE RID: 18094 RVA: 0x00076AF9 File Offset: 0x00074CF9
			internal static AxieDuskBack.GreedyUrn Deserialize(IReader reader, Path path = null)
			{
				AxieDuskBack.GreedyUrn greedyUrn = new AxieDuskBack.GreedyUrn(path);
				greedyUrn.Replace(reader, false);
				return greedyUrn;
			}

			// Token: 0x060046AF RID: 18095 RVA: 0x00076B0C File Offset: 0x00074D0C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060046B0 RID: 18096 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060046B1 RID: 18097 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060046B2 RID: 18098 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046B3 RID: 18099 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046B4 RID: 18100 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060046B5 RID: 18101 RVA: 0x00076B24 File Offset: 0x00074D24
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskBack.GreedyUrn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskBack.GreedyUrn> e = new FieldUpdateEventArgs<TValue, AxieDuskBack.GreedyUrn>(tag, newValue, oldValue, this);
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
