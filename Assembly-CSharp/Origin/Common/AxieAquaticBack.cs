using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200045A RID: 1114
	public sealed class AxieAquaticBack : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x0600362F RID: 13871 RVA: 0x000631C1 File Offset: 0x000613C1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06003630 RID: 13872 RVA: 0x000631C9 File Offset: 0x000613C9
		// (set) Token: 0x06003631 RID: 13873 RVA: 0x000631D1 File Offset: 0x000613D1
		public uint Tag { get; set; }

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06003632 RID: 13874 RVA: 0x000631DA File Offset: 0x000613DA
		// (set) Token: 0x06003633 RID: 13875 RVA: 0x000631E2 File Offset: 0x000613E2
		public IState Variant { get; set; }

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06003634 RID: 13876 RVA: 0x000631EB File Offset: 0x000613EB
		[JsonIgnore]
		public AxieAquaticBack.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieAquaticBack.Unknown;
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06003635 RID: 13877 RVA: 0x000631F8 File Offset: 0x000613F8
		[JsonIgnore]
		public AxieAquaticBack.Hermit HermitVariant
		{
			get
			{
				return this.Variant as AxieAquaticBack.Hermit;
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06003636 RID: 13878 RVA: 0x00063205 File Offset: 0x00061405
		[JsonIgnore]
		public AxieAquaticBack.BlueMoon BlueMoonVariant
		{
			get
			{
				return this.Variant as AxieAquaticBack.BlueMoon;
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06003637 RID: 13879 RVA: 0x00063212 File Offset: 0x00061412
		[JsonIgnore]
		public AxieAquaticBack.Goldfish GoldfishVariant
		{
			get
			{
				return this.Variant as AxieAquaticBack.Goldfish;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06003638 RID: 13880 RVA: 0x0006321F File Offset: 0x0006141F
		[JsonIgnore]
		public AxieAquaticBack.Sponge SpongeVariant
		{
			get
			{
				return this.Variant as AxieAquaticBack.Sponge;
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06003639 RID: 13881 RVA: 0x0006322C File Offset: 0x0006142C
		[JsonIgnore]
		public AxieAquaticBack.Anemone AnemoneVariant
		{
			get
			{
				return this.Variant as AxieAquaticBack.Anemone;
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x0600363A RID: 13882 RVA: 0x00063239 File Offset: 0x00061439
		[JsonIgnore]
		public AxieAquaticBack.Perch PerchVariant
		{
			get
			{
				return this.Variant as AxieAquaticBack.Perch;
			}
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x00063246 File Offset: 0x00061446
		public AxieAquaticBack(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x00063250 File Offset: 0x00061450
		public AxieAquaticBack(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieAquaticBack.Unknown(this.Path.GetNested(0U));
				return;
			case 2U:
				this.Variant = new AxieAquaticBack.Hermit(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieAquaticBack.BlueMoon(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieAquaticBack.Goldfish(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieAquaticBack.Sponge(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieAquaticBack.Anemone(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieAquaticBack.Perch(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieAquaticBack.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x0006337A File Offset: 0x0006157A
		public static AxieAquaticBack NewUnknown(Path path = null)
		{
			return new AxieAquaticBack(path, 0U);
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x00063383 File Offset: 0x00061583
		public static AxieAquaticBack NewHermit(Path path = null)
		{
			return new AxieAquaticBack(path, 2U);
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x0006338C File Offset: 0x0006158C
		public static AxieAquaticBack NewBlueMoon(Path path = null)
		{
			return new AxieAquaticBack(path, 4U);
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x00063395 File Offset: 0x00061595
		public static AxieAquaticBack NewGoldfish(Path path = null)
		{
			return new AxieAquaticBack(path, 6U);
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x0006339E File Offset: 0x0006159E
		public static AxieAquaticBack NewSponge(Path path = null)
		{
			return new AxieAquaticBack(path, 8U);
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000633A7 File Offset: 0x000615A7
		public static AxieAquaticBack NewAnemone(Path path = null)
		{
			return new AxieAquaticBack(path, 10U);
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000633B1 File Offset: 0x000615B1
		public static AxieAquaticBack NewPerch(Path path = null)
		{
			return new AxieAquaticBack(path, 12U);
		}

		// Token: 0x1400024F RID: 591
		// (add) Token: 0x06003644 RID: 13892 RVA: 0x000633BC File Offset: 0x000615BC
		// (remove) Token: 0x06003645 RID: 13893 RVA: 0x000633F0 File Offset: 0x000615F0
		public static event EventHandler<VariantUpdateEventArgs<AxieAquaticBack>> OnUpdate;

		// Token: 0x06003646 RID: 13894 RVA: 0x00063423 File Offset: 0x00061623
		public static void ClearUpdateHandlers()
		{
			AxieAquaticBack.OnUpdate = null;
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x0006342B File Offset: 0x0006162B
		public static AxieAquaticBack Deserialize(IReader reader, Path path = null)
		{
			AxieAquaticBack axieAquaticBack = new AxieAquaticBack(path);
			axieAquaticBack.Replace(reader, false);
			return axieAquaticBack;
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x0006343C File Offset: 0x0006163C
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 2U:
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

		// Token: 0x06003649 RID: 13897 RVA: 0x000634BF File Offset: 0x000616BF
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x000634D4 File Offset: 0x000616D4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieAquaticBack.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieAquaticBack.Hermit.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieAquaticBack.BlueMoon.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieAquaticBack.Goldfish.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieAquaticBack.Sponge.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieAquaticBack.Anemone.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieAquaticBack.Perch.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x000635F0 File Offset: 0x000617F0
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieAquaticBack> e = new VariantUpdateEventArgs<AxieAquaticBack>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieAquaticBack>> onUpdate = AxieAquaticBack.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x00063635 File Offset: 0x00061835
		public CharacterClass PartClass()
		{
			return CharacterClass.NewAquatic(null);
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x0006363D File Offset: 0x0006183D
		public AxiePartType PartType()
		{
			return AxiePartType.NewBack(null);
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x00063645 File Offset: 0x00061845
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040011EA RID: 4586
		public const uint UnknownTag = 0U;

		// Token: 0x040011EB RID: 4587
		public const uint HermitTag = 2U;

		// Token: 0x040011EC RID: 4588
		public const uint BlueMoonTag = 4U;

		// Token: 0x040011ED RID: 4589
		public const uint GoldfishTag = 6U;

		// Token: 0x040011EE RID: 4590
		public const uint SpongeTag = 8U;

		// Token: 0x040011EF RID: 4591
		public const uint AnemoneTag = 10U;

		// Token: 0x040011F0 RID: 4592
		public const uint PerchTag = 12U;

		// Token: 0x0200045B RID: 1115
		public sealed class Unknown : IState
		{
			// Token: 0x17000B65 RID: 2917
			// (get) Token: 0x06003652 RID: 13906 RVA: 0x0006364D File Offset: 0x0006184D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003653 RID: 13907 RVA: 0x00063655 File Offset: 0x00061855
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003654 RID: 13908 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003655 RID: 13909 RVA: 0x0006366D File Offset: 0x0006186D
			internal static AxieAquaticBack.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticBack.Unknown unknown = new AxieAquaticBack.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003656 RID: 13910 RVA: 0x00063680 File Offset: 0x00061880
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003657 RID: 13911 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003658 RID: 13912 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003659 RID: 13913 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600365A RID: 13914 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600365B RID: 13915 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600365C RID: 13916 RVA: 0x00063698 File Offset: 0x00061898
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticBack.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticBack.Unknown> e = new FieldUpdateEventArgs<TValue, AxieAquaticBack.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200045C RID: 1116
		public sealed class Hermit : IState
		{
			// Token: 0x17000B66 RID: 2918
			// (get) Token: 0x0600365D RID: 13917 RVA: 0x000636C1 File Offset: 0x000618C1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600365E RID: 13918 RVA: 0x000636C9 File Offset: 0x000618C9
			internal Hermit(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600365F RID: 13919 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003660 RID: 13920 RVA: 0x000636E1 File Offset: 0x000618E1
			internal static AxieAquaticBack.Hermit Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticBack.Hermit hermit = new AxieAquaticBack.Hermit(path);
				hermit.Replace(reader, false);
				return hermit;
			}

			// Token: 0x06003661 RID: 13921 RVA: 0x000636F4 File Offset: 0x000618F4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003662 RID: 13922 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003663 RID: 13923 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003664 RID: 13924 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003665 RID: 13925 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003666 RID: 13926 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003667 RID: 13927 RVA: 0x0006370C File Offset: 0x0006190C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticBack.Hermit>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticBack.Hermit> e = new FieldUpdateEventArgs<TValue, AxieAquaticBack.Hermit>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200045D RID: 1117
		public sealed class BlueMoon : IState
		{
			// Token: 0x17000B67 RID: 2919
			// (get) Token: 0x06003668 RID: 13928 RVA: 0x00063735 File Offset: 0x00061935
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003669 RID: 13929 RVA: 0x0006373D File Offset: 0x0006193D
			internal BlueMoon(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600366A RID: 13930 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600366B RID: 13931 RVA: 0x00063755 File Offset: 0x00061955
			internal static AxieAquaticBack.BlueMoon Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticBack.BlueMoon blueMoon = new AxieAquaticBack.BlueMoon(path);
				blueMoon.Replace(reader, false);
				return blueMoon;
			}

			// Token: 0x0600366C RID: 13932 RVA: 0x00063768 File Offset: 0x00061968
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600366D RID: 13933 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600366E RID: 13934 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600366F RID: 13935 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003670 RID: 13936 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003671 RID: 13937 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003672 RID: 13938 RVA: 0x00063780 File Offset: 0x00061980
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticBack.BlueMoon>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticBack.BlueMoon> e = new FieldUpdateEventArgs<TValue, AxieAquaticBack.BlueMoon>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200045E RID: 1118
		public sealed class Goldfish : IState
		{
			// Token: 0x17000B68 RID: 2920
			// (get) Token: 0x06003673 RID: 13939 RVA: 0x000637A9 File Offset: 0x000619A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003674 RID: 13940 RVA: 0x000637B1 File Offset: 0x000619B1
			internal Goldfish(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003675 RID: 13941 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003676 RID: 13942 RVA: 0x000637C9 File Offset: 0x000619C9
			internal static AxieAquaticBack.Goldfish Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticBack.Goldfish goldfish = new AxieAquaticBack.Goldfish(path);
				goldfish.Replace(reader, false);
				return goldfish;
			}

			// Token: 0x06003677 RID: 13943 RVA: 0x000637DC File Offset: 0x000619DC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003678 RID: 13944 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003679 RID: 13945 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600367A RID: 13946 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600367B RID: 13947 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600367C RID: 13948 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600367D RID: 13949 RVA: 0x000637F4 File Offset: 0x000619F4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticBack.Goldfish>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticBack.Goldfish> e = new FieldUpdateEventArgs<TValue, AxieAquaticBack.Goldfish>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200045F RID: 1119
		public sealed class Sponge : IState
		{
			// Token: 0x17000B69 RID: 2921
			// (get) Token: 0x0600367E RID: 13950 RVA: 0x0006381D File Offset: 0x00061A1D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600367F RID: 13951 RVA: 0x00063825 File Offset: 0x00061A25
			internal Sponge(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003680 RID: 13952 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003681 RID: 13953 RVA: 0x0006383D File Offset: 0x00061A3D
			internal static AxieAquaticBack.Sponge Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticBack.Sponge sponge = new AxieAquaticBack.Sponge(path);
				sponge.Replace(reader, false);
				return sponge;
			}

			// Token: 0x06003682 RID: 13954 RVA: 0x00063850 File Offset: 0x00061A50
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003683 RID: 13955 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003684 RID: 13956 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003685 RID: 13957 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003686 RID: 13958 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003687 RID: 13959 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003688 RID: 13960 RVA: 0x00063868 File Offset: 0x00061A68
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticBack.Sponge>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticBack.Sponge> e = new FieldUpdateEventArgs<TValue, AxieAquaticBack.Sponge>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000460 RID: 1120
		public sealed class Anemone : IState
		{
			// Token: 0x17000B6A RID: 2922
			// (get) Token: 0x06003689 RID: 13961 RVA: 0x00063891 File Offset: 0x00061A91
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600368A RID: 13962 RVA: 0x00063899 File Offset: 0x00061A99
			internal Anemone(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600368B RID: 13963 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600368C RID: 13964 RVA: 0x000638B1 File Offset: 0x00061AB1
			internal static AxieAquaticBack.Anemone Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticBack.Anemone anemone = new AxieAquaticBack.Anemone(path);
				anemone.Replace(reader, false);
				return anemone;
			}

			// Token: 0x0600368D RID: 13965 RVA: 0x000638C4 File Offset: 0x00061AC4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600368E RID: 13966 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600368F RID: 13967 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003690 RID: 13968 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003691 RID: 13969 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003692 RID: 13970 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003693 RID: 13971 RVA: 0x000638DC File Offset: 0x00061ADC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticBack.Anemone>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticBack.Anemone> e = new FieldUpdateEventArgs<TValue, AxieAquaticBack.Anemone>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000461 RID: 1121
		public sealed class Perch : IState
		{
			// Token: 0x17000B6B RID: 2923
			// (get) Token: 0x06003694 RID: 13972 RVA: 0x00063905 File Offset: 0x00061B05
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003695 RID: 13973 RVA: 0x0006390D File Offset: 0x00061B0D
			internal Perch(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003696 RID: 13974 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003697 RID: 13975 RVA: 0x00063925 File Offset: 0x00061B25
			internal static AxieAquaticBack.Perch Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticBack.Perch perch = new AxieAquaticBack.Perch(path);
				perch.Replace(reader, false);
				return perch;
			}

			// Token: 0x06003698 RID: 13976 RVA: 0x00063938 File Offset: 0x00061B38
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003699 RID: 13977 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600369A RID: 13978 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600369B RID: 13979 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600369C RID: 13980 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600369D RID: 13981 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600369E RID: 13982 RVA: 0x00063950 File Offset: 0x00061B50
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticBack.Perch>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticBack.Perch> e = new FieldUpdateEventArgs<TValue, AxieAquaticBack.Perch>(tag, newValue, oldValue, this);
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
