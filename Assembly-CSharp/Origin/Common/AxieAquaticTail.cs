using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200048C RID: 1164
	public sealed class AxieAquaticTail : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06003908 RID: 14600 RVA: 0x00066871 File Offset: 0x00064A71
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06003909 RID: 14601 RVA: 0x00066879 File Offset: 0x00064A79
		// (set) Token: 0x0600390A RID: 14602 RVA: 0x00066881 File Offset: 0x00064A81
		public uint Tag { get; set; }

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x0600390B RID: 14603 RVA: 0x0006688A File Offset: 0x00064A8A
		// (set) Token: 0x0600390C RID: 14604 RVA: 0x00066892 File Offset: 0x00064A92
		public IState Variant { get; set; }

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x0600390D RID: 14605 RVA: 0x0006689B File Offset: 0x00064A9B
		[JsonIgnore]
		public AxieAquaticTail.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieAquaticTail.Unknown;
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x0600390E RID: 14606 RVA: 0x000668A8 File Offset: 0x00064AA8
		[JsonIgnore]
		public AxieAquaticTail.Koi KoiVariant
		{
			get
			{
				return this.Variant as AxieAquaticTail.Koi;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600390F RID: 14607 RVA: 0x000668B5 File Offset: 0x00064AB5
		[JsonIgnore]
		public AxieAquaticTail.Nimo NimoVariant
		{
			get
			{
				return this.Variant as AxieAquaticTail.Nimo;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06003910 RID: 14608 RVA: 0x000668C2 File Offset: 0x00064AC2
		[JsonIgnore]
		public AxieAquaticTail.Tadpole TadpoleVariant
		{
			get
			{
				return this.Variant as AxieAquaticTail.Tadpole;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06003911 RID: 14609 RVA: 0x000668CF File Offset: 0x00064ACF
		[JsonIgnore]
		public AxieAquaticTail.Ranchu RanchuVariant
		{
			get
			{
				return this.Variant as AxieAquaticTail.Ranchu;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06003912 RID: 14610 RVA: 0x000668DC File Offset: 0x00064ADC
		[JsonIgnore]
		public AxieAquaticTail.Navaga NavagaVariant
		{
			get
			{
				return this.Variant as AxieAquaticTail.Navaga;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06003913 RID: 14611 RVA: 0x000668E9 File Offset: 0x00064AE9
		[JsonIgnore]
		public AxieAquaticTail.Shrimp ShrimpVariant
		{
			get
			{
				return this.Variant as AxieAquaticTail.Shrimp;
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06003914 RID: 14612 RVA: 0x000668F6 File Offset: 0x00064AF6
		[JsonIgnore]
		public AxieAquaticTail.Puff PuffVariant
		{
			get
			{
				return this.Variant as AxieAquaticTail.Puff;
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06003915 RID: 14613 RVA: 0x00066903 File Offset: 0x00064B03
		[JsonIgnore]
		public AxieAquaticTail.Oranda OrandaVariant
		{
			get
			{
				return this.Variant as AxieAquaticTail.Oranda;
			}
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x00066910 File Offset: 0x00064B10
		public AxieAquaticTail(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003917 RID: 14615 RVA: 0x0006691C File Offset: 0x00064B1C
		public AxieAquaticTail(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieAquaticTail.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieAquaticTail.Puff(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieAquaticTail.Koi(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieAquaticTail.Oranda(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieAquaticTail.Nimo(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieAquaticTail.Tadpole(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieAquaticTail.Ranchu(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieAquaticTail.Navaga(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieAquaticTail.Shrimp(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieAquaticTail.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x00066A76 File Offset: 0x00064C76
		public static AxieAquaticTail NewUnknown(Path path = null)
		{
			return new AxieAquaticTail(path, 0U);
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x00066A7F File Offset: 0x00064C7F
		public static AxieAquaticTail NewKoi(Path path = null)
		{
			return new AxieAquaticTail(path, 2U);
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x00066A88 File Offset: 0x00064C88
		public static AxieAquaticTail NewNimo(Path path = null)
		{
			return new AxieAquaticTail(path, 4U);
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x00066A91 File Offset: 0x00064C91
		public static AxieAquaticTail NewTadpole(Path path = null)
		{
			return new AxieAquaticTail(path, 6U);
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x00066A9A File Offset: 0x00064C9A
		public static AxieAquaticTail NewRanchu(Path path = null)
		{
			return new AxieAquaticTail(path, 8U);
		}

		// Token: 0x0600391D RID: 14621 RVA: 0x00066AA3 File Offset: 0x00064CA3
		public static AxieAquaticTail NewNavaga(Path path = null)
		{
			return new AxieAquaticTail(path, 10U);
		}

		// Token: 0x0600391E RID: 14622 RVA: 0x00066AAD File Offset: 0x00064CAD
		public static AxieAquaticTail NewShrimp(Path path = null)
		{
			return new AxieAquaticTail(path, 12U);
		}

		// Token: 0x0600391F RID: 14623 RVA: 0x00066AB7 File Offset: 0x00064CB7
		public static AxieAquaticTail NewPuff(Path path = null)
		{
			return new AxieAquaticTail(path, 1U);
		}

		// Token: 0x06003920 RID: 14624 RVA: 0x00066AC0 File Offset: 0x00064CC0
		public static AxieAquaticTail NewOranda(Path path = null)
		{
			return new AxieAquaticTail(path, 3U);
		}

		// Token: 0x1400025B RID: 603
		// (add) Token: 0x06003921 RID: 14625 RVA: 0x00066ACC File Offset: 0x00064CCC
		// (remove) Token: 0x06003922 RID: 14626 RVA: 0x00066B00 File Offset: 0x00064D00
		public static event EventHandler<VariantUpdateEventArgs<AxieAquaticTail>> OnUpdate;

		// Token: 0x06003923 RID: 14627 RVA: 0x00066B33 File Offset: 0x00064D33
		public static void ClearUpdateHandlers()
		{
			AxieAquaticTail.OnUpdate = null;
		}

		// Token: 0x06003924 RID: 14628 RVA: 0x00066B3B File Offset: 0x00064D3B
		public static AxieAquaticTail Deserialize(IReader reader, Path path = null)
		{
			AxieAquaticTail axieAquaticTail = new AxieAquaticTail(path);
			axieAquaticTail.Replace(reader, false);
			return axieAquaticTail;
		}

		// Token: 0x06003925 RID: 14629 RVA: 0x00066B4C File Offset: 0x00064D4C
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

		// Token: 0x06003926 RID: 14630 RVA: 0x00066BDD File Offset: 0x00064DDD
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x00066BF0 File Offset: 0x00064DF0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieAquaticTail.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieAquaticTail.Puff.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieAquaticTail.Koi.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieAquaticTail.Oranda.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieAquaticTail.Nimo.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieAquaticTail.Tadpole.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieAquaticTail.Ranchu.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieAquaticTail.Navaga.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieAquaticTail.Shrimp.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003928 RID: 14632 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003929 RID: 14633 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600392A RID: 14634 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600392B RID: 14635 RVA: 0x00066D44 File Offset: 0x00064F44
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieAquaticTail> e = new VariantUpdateEventArgs<AxieAquaticTail>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieAquaticTail>> onUpdate = AxieAquaticTail.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600392C RID: 14636 RVA: 0x00063635 File Offset: 0x00061835
		public CharacterClass PartClass()
		{
			return CharacterClass.NewAquatic(null);
		}

		// Token: 0x0600392D RID: 14637 RVA: 0x00066D89 File Offset: 0x00064F89
		public AxiePartType PartType()
		{
			return AxiePartType.NewTail(null);
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x00066D91 File Offset: 0x00064F91
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001266 RID: 4710
		public const uint UnknownTag = 0U;

		// Token: 0x04001267 RID: 4711
		public const uint KoiTag = 2U;

		// Token: 0x04001268 RID: 4712
		public const uint NimoTag = 4U;

		// Token: 0x04001269 RID: 4713
		public const uint TadpoleTag = 6U;

		// Token: 0x0400126A RID: 4714
		public const uint RanchuTag = 8U;

		// Token: 0x0400126B RID: 4715
		public const uint NavagaTag = 10U;

		// Token: 0x0400126C RID: 4716
		public const uint ShrimpTag = 12U;

		// Token: 0x0400126D RID: 4717
		public const uint PuffTag = 1U;

		// Token: 0x0400126E RID: 4718
		public const uint OrandaTag = 3U;

		// Token: 0x0200048D RID: 1165
		public sealed class Unknown : IState
		{
			// Token: 0x17000BD7 RID: 3031
			// (get) Token: 0x0600392F RID: 14639 RVA: 0x00066D99 File Offset: 0x00064F99
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003930 RID: 14640 RVA: 0x00066DA1 File Offset: 0x00064FA1
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003931 RID: 14641 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003932 RID: 14642 RVA: 0x00066DB9 File Offset: 0x00064FB9
			internal static AxieAquaticTail.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticTail.Unknown unknown = new AxieAquaticTail.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003933 RID: 14643 RVA: 0x00066DCC File Offset: 0x00064FCC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003934 RID: 14644 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003935 RID: 14645 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003936 RID: 14646 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003937 RID: 14647 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003938 RID: 14648 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003939 RID: 14649 RVA: 0x00066DE4 File Offset: 0x00064FE4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticTail.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticTail.Unknown> e = new FieldUpdateEventArgs<TValue, AxieAquaticTail.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200048E RID: 1166
		public sealed class Koi : IState
		{
			// Token: 0x17000BD8 RID: 3032
			// (get) Token: 0x0600393A RID: 14650 RVA: 0x00066E0D File Offset: 0x0006500D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600393B RID: 14651 RVA: 0x00066E15 File Offset: 0x00065015
			internal Koi(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600393C RID: 14652 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600393D RID: 14653 RVA: 0x00066E2D File Offset: 0x0006502D
			internal static AxieAquaticTail.Koi Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticTail.Koi koi = new AxieAquaticTail.Koi(path);
				koi.Replace(reader, false);
				return koi;
			}

			// Token: 0x0600393E RID: 14654 RVA: 0x00066E40 File Offset: 0x00065040
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600393F RID: 14655 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003940 RID: 14656 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003941 RID: 14657 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003942 RID: 14658 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003943 RID: 14659 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003944 RID: 14660 RVA: 0x00066E58 File Offset: 0x00065058
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticTail.Koi>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticTail.Koi> e = new FieldUpdateEventArgs<TValue, AxieAquaticTail.Koi>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200048F RID: 1167
		public sealed class Nimo : IState
		{
			// Token: 0x17000BD9 RID: 3033
			// (get) Token: 0x06003945 RID: 14661 RVA: 0x00066E81 File Offset: 0x00065081
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003946 RID: 14662 RVA: 0x00066E89 File Offset: 0x00065089
			internal Nimo(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003947 RID: 14663 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003948 RID: 14664 RVA: 0x00066EA1 File Offset: 0x000650A1
			internal static AxieAquaticTail.Nimo Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticTail.Nimo nimo = new AxieAquaticTail.Nimo(path);
				nimo.Replace(reader, false);
				return nimo;
			}

			// Token: 0x06003949 RID: 14665 RVA: 0x00066EB4 File Offset: 0x000650B4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600394A RID: 14666 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600394B RID: 14667 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600394C RID: 14668 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600394D RID: 14669 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600394E RID: 14670 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600394F RID: 14671 RVA: 0x00066ECC File Offset: 0x000650CC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticTail.Nimo>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticTail.Nimo> e = new FieldUpdateEventArgs<TValue, AxieAquaticTail.Nimo>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000490 RID: 1168
		public sealed class Tadpole : IState
		{
			// Token: 0x17000BDA RID: 3034
			// (get) Token: 0x06003950 RID: 14672 RVA: 0x00066EF5 File Offset: 0x000650F5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003951 RID: 14673 RVA: 0x00066EFD File Offset: 0x000650FD
			internal Tadpole(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003952 RID: 14674 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003953 RID: 14675 RVA: 0x00066F15 File Offset: 0x00065115
			internal static AxieAquaticTail.Tadpole Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticTail.Tadpole tadpole = new AxieAquaticTail.Tadpole(path);
				tadpole.Replace(reader, false);
				return tadpole;
			}

			// Token: 0x06003954 RID: 14676 RVA: 0x00066F28 File Offset: 0x00065128
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003955 RID: 14677 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003956 RID: 14678 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003957 RID: 14679 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003958 RID: 14680 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003959 RID: 14681 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600395A RID: 14682 RVA: 0x00066F40 File Offset: 0x00065140
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticTail.Tadpole>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticTail.Tadpole> e = new FieldUpdateEventArgs<TValue, AxieAquaticTail.Tadpole>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000491 RID: 1169
		public sealed class Ranchu : IState
		{
			// Token: 0x17000BDB RID: 3035
			// (get) Token: 0x0600395B RID: 14683 RVA: 0x00066F69 File Offset: 0x00065169
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600395C RID: 14684 RVA: 0x00066F71 File Offset: 0x00065171
			internal Ranchu(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600395D RID: 14685 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600395E RID: 14686 RVA: 0x00066F89 File Offset: 0x00065189
			internal static AxieAquaticTail.Ranchu Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticTail.Ranchu ranchu = new AxieAquaticTail.Ranchu(path);
				ranchu.Replace(reader, false);
				return ranchu;
			}

			// Token: 0x0600395F RID: 14687 RVA: 0x00066F9C File Offset: 0x0006519C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003960 RID: 14688 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003961 RID: 14689 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003962 RID: 14690 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003963 RID: 14691 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003964 RID: 14692 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003965 RID: 14693 RVA: 0x00066FB4 File Offset: 0x000651B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticTail.Ranchu>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticTail.Ranchu> e = new FieldUpdateEventArgs<TValue, AxieAquaticTail.Ranchu>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000492 RID: 1170
		public sealed class Navaga : IState
		{
			// Token: 0x17000BDC RID: 3036
			// (get) Token: 0x06003966 RID: 14694 RVA: 0x00066FDD File Offset: 0x000651DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003967 RID: 14695 RVA: 0x00066FE5 File Offset: 0x000651E5
			internal Navaga(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003968 RID: 14696 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003969 RID: 14697 RVA: 0x00066FFD File Offset: 0x000651FD
			internal static AxieAquaticTail.Navaga Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticTail.Navaga navaga = new AxieAquaticTail.Navaga(path);
				navaga.Replace(reader, false);
				return navaga;
			}

			// Token: 0x0600396A RID: 14698 RVA: 0x00067010 File Offset: 0x00065210
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600396B RID: 14699 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600396C RID: 14700 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600396D RID: 14701 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600396E RID: 14702 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600396F RID: 14703 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003970 RID: 14704 RVA: 0x00067028 File Offset: 0x00065228
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticTail.Navaga>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticTail.Navaga> e = new FieldUpdateEventArgs<TValue, AxieAquaticTail.Navaga>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000493 RID: 1171
		public sealed class Shrimp : IState
		{
			// Token: 0x17000BDD RID: 3037
			// (get) Token: 0x06003971 RID: 14705 RVA: 0x00067051 File Offset: 0x00065251
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003972 RID: 14706 RVA: 0x00067059 File Offset: 0x00065259
			internal Shrimp(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003973 RID: 14707 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003974 RID: 14708 RVA: 0x00067071 File Offset: 0x00065271
			internal static AxieAquaticTail.Shrimp Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticTail.Shrimp shrimp = new AxieAquaticTail.Shrimp(path);
				shrimp.Replace(reader, false);
				return shrimp;
			}

			// Token: 0x06003975 RID: 14709 RVA: 0x00067084 File Offset: 0x00065284
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003976 RID: 14710 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003977 RID: 14711 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003978 RID: 14712 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003979 RID: 14713 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600397A RID: 14714 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600397B RID: 14715 RVA: 0x0006709C File Offset: 0x0006529C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticTail.Shrimp>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticTail.Shrimp> e = new FieldUpdateEventArgs<TValue, AxieAquaticTail.Shrimp>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000494 RID: 1172
		public sealed class Puff : IState
		{
			// Token: 0x17000BDE RID: 3038
			// (get) Token: 0x0600397C RID: 14716 RVA: 0x000670C5 File Offset: 0x000652C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600397D RID: 14717 RVA: 0x000670CD File Offset: 0x000652CD
			internal Puff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600397E RID: 14718 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600397F RID: 14719 RVA: 0x000670E5 File Offset: 0x000652E5
			internal static AxieAquaticTail.Puff Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticTail.Puff puff = new AxieAquaticTail.Puff(path);
				puff.Replace(reader, false);
				return puff;
			}

			// Token: 0x06003980 RID: 14720 RVA: 0x000670F8 File Offset: 0x000652F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003981 RID: 14721 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003982 RID: 14722 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003983 RID: 14723 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003984 RID: 14724 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003985 RID: 14725 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003986 RID: 14726 RVA: 0x00067110 File Offset: 0x00065310
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticTail.Puff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticTail.Puff> e = new FieldUpdateEventArgs<TValue, AxieAquaticTail.Puff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000495 RID: 1173
		public sealed class Oranda : IState
		{
			// Token: 0x17000BDF RID: 3039
			// (get) Token: 0x06003987 RID: 14727 RVA: 0x00067139 File Offset: 0x00065339
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003988 RID: 14728 RVA: 0x00067141 File Offset: 0x00065341
			internal Oranda(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003989 RID: 14729 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600398A RID: 14730 RVA: 0x00067159 File Offset: 0x00065359
			internal static AxieAquaticTail.Oranda Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticTail.Oranda oranda = new AxieAquaticTail.Oranda(path);
				oranda.Replace(reader, false);
				return oranda;
			}

			// Token: 0x0600398B RID: 14731 RVA: 0x0006716C File Offset: 0x0006536C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600398C RID: 14732 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600398D RID: 14733 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600398E RID: 14734 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600398F RID: 14735 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003990 RID: 14736 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003991 RID: 14737 RVA: 0x00067184 File Offset: 0x00065384
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticTail.Oranda>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticTail.Oranda> e = new FieldUpdateEventArgs<TValue, AxieAquaticTail.Oranda>(tag, newValue, oldValue, this);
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
