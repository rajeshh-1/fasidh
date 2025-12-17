using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000589 RID: 1417
	public sealed class AxieDuskMouth : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06004777 RID: 18295 RVA: 0x00077861 File Offset: 0x00075A61
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06004778 RID: 18296 RVA: 0x00077869 File Offset: 0x00075A69
		// (set) Token: 0x06004779 RID: 18297 RVA: 0x00077871 File Offset: 0x00075A71
		public uint Tag { get; set; }

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x0600477A RID: 18298 RVA: 0x0007787A File Offset: 0x00075A7A
		// (set) Token: 0x0600477B RID: 18299 RVA: 0x00077882 File Offset: 0x00075A82
		public IState Variant { get; set; }

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x0600477C RID: 18300 RVA: 0x0007788B File Offset: 0x00075A8B
		[JsonIgnore]
		public AxieDuskMouth.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDuskMouth.Unknown;
			}
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x0600477D RID: 18301 RVA: 0x00077898 File Offset: 0x00075A98
		[JsonIgnore]
		public AxieDuskMouth.BlackflameTongue BlackflameTongueVariant
		{
			get
			{
				return this.Variant as AxieDuskMouth.BlackflameTongue;
			}
		}

		// Token: 0x0600477E RID: 18302 RVA: 0x000778A5 File Offset: 0x00075AA5
		public AxieDuskMouth(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600477F RID: 18303 RVA: 0x000778B0 File Offset: 0x00075AB0
		public AxieDuskMouth(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AxieDuskMouth.Unknown(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AxieDuskMouth.Unknown(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AxieDuskMouth.BlackflameTongue(this.Path.GetNested(1U));
		}

		// Token: 0x06004780 RID: 18304 RVA: 0x0007792A File Offset: 0x00075B2A
		public static AxieDuskMouth NewUnknown(Path path = null)
		{
			return new AxieDuskMouth(path, 0U);
		}

		// Token: 0x06004781 RID: 18305 RVA: 0x00077933 File Offset: 0x00075B33
		public static AxieDuskMouth NewBlackflameTongue(Path path = null)
		{
			return new AxieDuskMouth(path, 1U);
		}

		// Token: 0x1400029A RID: 666
		// (add) Token: 0x06004782 RID: 18306 RVA: 0x0007793C File Offset: 0x00075B3C
		// (remove) Token: 0x06004783 RID: 18307 RVA: 0x00077970 File Offset: 0x00075B70
		public static event EventHandler<VariantUpdateEventArgs<AxieDuskMouth>> OnUpdate;

		// Token: 0x06004784 RID: 18308 RVA: 0x000779A3 File Offset: 0x00075BA3
		public static void ClearUpdateHandlers()
		{
			AxieDuskMouth.OnUpdate = null;
		}

		// Token: 0x06004785 RID: 18309 RVA: 0x000779AB File Offset: 0x00075BAB
		public static AxieDuskMouth Deserialize(IReader reader, Path path = null)
		{
			AxieDuskMouth axieDuskMouth = new AxieDuskMouth(path);
			axieDuskMouth.Replace(reader, false);
			return axieDuskMouth;
		}

		// Token: 0x06004786 RID: 18310 RVA: 0x000779BC File Offset: 0x00075BBC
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

		// Token: 0x06004787 RID: 18311 RVA: 0x000779E9 File Offset: 0x00075BE9
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004788 RID: 18312 RVA: 0x000779FC File Offset: 0x00075BFC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AxieDuskMouth.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AxieDuskMouth.BlackflameTongue.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06004789 RID: 18313 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600478A RID: 18314 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600478B RID: 18315 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600478C RID: 18316 RVA: 0x00077A50 File Offset: 0x00075C50
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDuskMouth> e = new VariantUpdateEventArgs<AxieDuskMouth>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDuskMouth>> onUpdate = AxieDuskMouth.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600478D RID: 18317 RVA: 0x00076A55 File Offset: 0x00074C55
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDusk(null);
		}

		// Token: 0x0600478E RID: 18318 RVA: 0x0006578D File Offset: 0x0006398D
		public AxiePartType PartType()
		{
			return AxiePartType.NewMouth(null);
		}

		// Token: 0x0600478F RID: 18319 RVA: 0x00077A95 File Offset: 0x00075C95
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040014DD RID: 5341
		public const uint UnknownTag = 0U;

		// Token: 0x040014DE RID: 5342
		public const uint BlackflameTongueTag = 1U;

		// Token: 0x0200058A RID: 1418
		public sealed class Unknown : IState
		{
			// Token: 0x17000E06 RID: 3590
			// (get) Token: 0x06004790 RID: 18320 RVA: 0x00077A9D File Offset: 0x00075C9D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004791 RID: 18321 RVA: 0x00077AA5 File Offset: 0x00075CA5
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004792 RID: 18322 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004793 RID: 18323 RVA: 0x00077ABD File Offset: 0x00075CBD
			internal static AxieDuskMouth.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDuskMouth.Unknown unknown = new AxieDuskMouth.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004794 RID: 18324 RVA: 0x00077AD0 File Offset: 0x00075CD0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004795 RID: 18325 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004796 RID: 18326 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004797 RID: 18327 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004798 RID: 18328 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004799 RID: 18329 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600479A RID: 18330 RVA: 0x00077AE8 File Offset: 0x00075CE8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskMouth.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskMouth.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDuskMouth.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200058B RID: 1419
		public sealed class BlackflameTongue : IState
		{
			// Token: 0x17000E07 RID: 3591
			// (get) Token: 0x0600479B RID: 18331 RVA: 0x00077B11 File Offset: 0x00075D11
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600479C RID: 18332 RVA: 0x00077B19 File Offset: 0x00075D19
			internal BlackflameTongue(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600479D RID: 18333 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600479E RID: 18334 RVA: 0x00077B31 File Offset: 0x00075D31
			internal static AxieDuskMouth.BlackflameTongue Deserialize(IReader reader, Path path = null)
			{
				AxieDuskMouth.BlackflameTongue blackflameTongue = new AxieDuskMouth.BlackflameTongue(path);
				blackflameTongue.Replace(reader, false);
				return blackflameTongue;
			}

			// Token: 0x0600479F RID: 18335 RVA: 0x00077B44 File Offset: 0x00075D44
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060047A0 RID: 18336 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060047A1 RID: 18337 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060047A2 RID: 18338 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047A3 RID: 18339 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047A4 RID: 18340 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047A5 RID: 18341 RVA: 0x00077B5C File Offset: 0x00075D5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskMouth.BlackflameTongue>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskMouth.BlackflameTongue> e = new FieldUpdateEventArgs<TValue, AxieDuskMouth.BlackflameTongue>(tag, newValue, oldValue, this);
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
