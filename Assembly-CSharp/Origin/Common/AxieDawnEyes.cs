using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000564 RID: 1380
	public sealed class AxieDawnEyes : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06004530 RID: 17712 RVA: 0x00074C89 File Offset: 0x00072E89
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06004531 RID: 17713 RVA: 0x00074C91 File Offset: 0x00072E91
		// (set) Token: 0x06004532 RID: 17714 RVA: 0x00074C99 File Offset: 0x00072E99
		public uint Tag { get; set; }

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06004533 RID: 17715 RVA: 0x00074CA2 File Offset: 0x00072EA2
		// (set) Token: 0x06004534 RID: 17716 RVA: 0x00074CAA File Offset: 0x00072EAA
		public IState Variant { get; set; }

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06004535 RID: 17717 RVA: 0x00074CB3 File Offset: 0x00072EB3
		[JsonIgnore]
		public AxieDawnEyes.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDawnEyes.Unknown;
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06004536 RID: 17718 RVA: 0x00074CC0 File Offset: 0x00072EC0
		[JsonIgnore]
		public AxieDawnEyes.RadiantDarkness RadiantDarknessVariant
		{
			get
			{
				return this.Variant as AxieDawnEyes.RadiantDarkness;
			}
		}

		// Token: 0x06004537 RID: 17719 RVA: 0x00074CCD File Offset: 0x00072ECD
		public AxieDawnEyes(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004538 RID: 17720 RVA: 0x00074CD8 File Offset: 0x00072ED8
		public AxieDawnEyes(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AxieDawnEyes.Unknown(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AxieDawnEyes.Unknown(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AxieDawnEyes.RadiantDarkness(this.Path.GetNested(1U));
		}

		// Token: 0x06004539 RID: 17721 RVA: 0x00074D52 File Offset: 0x00072F52
		public static AxieDawnEyes NewUnknown(Path path = null)
		{
			return new AxieDawnEyes(path, 0U);
		}

		// Token: 0x0600453A RID: 17722 RVA: 0x00074D5B File Offset: 0x00072F5B
		public static AxieDawnEyes NewRadiantDarkness(Path path = null)
		{
			return new AxieDawnEyes(path, 1U);
		}

		// Token: 0x1400028B RID: 651
		// (add) Token: 0x0600453B RID: 17723 RVA: 0x00074D64 File Offset: 0x00072F64
		// (remove) Token: 0x0600453C RID: 17724 RVA: 0x00074D98 File Offset: 0x00072F98
		public static event EventHandler<VariantUpdateEventArgs<AxieDawnEyes>> OnUpdate;

		// Token: 0x0600453D RID: 17725 RVA: 0x00074DCB File Offset: 0x00072FCB
		public static void ClearUpdateHandlers()
		{
			AxieDawnEyes.OnUpdate = null;
		}

		// Token: 0x0600453E RID: 17726 RVA: 0x00074DD3 File Offset: 0x00072FD3
		public static AxieDawnEyes Deserialize(IReader reader, Path path = null)
		{
			AxieDawnEyes axieDawnEyes = new AxieDawnEyes(path);
			axieDawnEyes.Replace(reader, false);
			return axieDawnEyes;
		}

		// Token: 0x0600453F RID: 17727 RVA: 0x00074DE4 File Offset: 0x00072FE4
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

		// Token: 0x06004540 RID: 17728 RVA: 0x00074E11 File Offset: 0x00073011
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004541 RID: 17729 RVA: 0x00074E24 File Offset: 0x00073024
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AxieDawnEyes.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AxieDawnEyes.RadiantDarkness.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06004542 RID: 17730 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004543 RID: 17731 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004544 RID: 17732 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004545 RID: 17733 RVA: 0x00074E78 File Offset: 0x00073078
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDawnEyes> e = new VariantUpdateEventArgs<AxieDawnEyes>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDawnEyes>> onUpdate = AxieDawnEyes.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004546 RID: 17734 RVA: 0x00074785 File Offset: 0x00072985
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDawn(null);
		}

		// Token: 0x06004547 RID: 17735 RVA: 0x0006469D File Offset: 0x0006289D
		public AxiePartType PartType()
		{
			return AxiePartType.NewEyes(null);
		}

		// Token: 0x06004548 RID: 17736 RVA: 0x00074EBD File Offset: 0x000730BD
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001475 RID: 5237
		public const uint UnknownTag = 0U;

		// Token: 0x04001476 RID: 5238
		public const uint RadiantDarknessTag = 1U;

		// Token: 0x02000565 RID: 1381
		public sealed class Unknown : IState
		{
			// Token: 0x17000DAD RID: 3501
			// (get) Token: 0x06004549 RID: 17737 RVA: 0x00074EC5 File Offset: 0x000730C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600454A RID: 17738 RVA: 0x00074ECD File Offset: 0x000730CD
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600454B RID: 17739 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600454C RID: 17740 RVA: 0x00074EE5 File Offset: 0x000730E5
			internal static AxieDawnEyes.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDawnEyes.Unknown unknown = new AxieDawnEyes.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x0600454D RID: 17741 RVA: 0x00074EF8 File Offset: 0x000730F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600454E RID: 17742 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600454F RID: 17743 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004550 RID: 17744 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004551 RID: 17745 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004552 RID: 17746 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004553 RID: 17747 RVA: 0x00074F10 File Offset: 0x00073110
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnEyes.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnEyes.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDawnEyes.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000566 RID: 1382
		public sealed class RadiantDarkness : IState
		{
			// Token: 0x17000DAE RID: 3502
			// (get) Token: 0x06004554 RID: 17748 RVA: 0x00074F39 File Offset: 0x00073139
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004555 RID: 17749 RVA: 0x00074F41 File Offset: 0x00073141
			internal RadiantDarkness(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004556 RID: 17750 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004557 RID: 17751 RVA: 0x00074F59 File Offset: 0x00073159
			internal static AxieDawnEyes.RadiantDarkness Deserialize(IReader reader, Path path = null)
			{
				AxieDawnEyes.RadiantDarkness radiantDarkness = new AxieDawnEyes.RadiantDarkness(path);
				radiantDarkness.Replace(reader, false);
				return radiantDarkness;
			}

			// Token: 0x06004558 RID: 17752 RVA: 0x00074F6C File Offset: 0x0007316C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004559 RID: 17753 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600455A RID: 17754 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600455B RID: 17755 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600455C RID: 17756 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600455D RID: 17757 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600455E RID: 17758 RVA: 0x00074F84 File Offset: 0x00073184
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnEyes.RadiantDarkness>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnEyes.RadiantDarkness> e = new FieldUpdateEventArgs<TValue, AxieDawnEyes.RadiantDarkness>(tag, newValue, oldValue, this);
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
