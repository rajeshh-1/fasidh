using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000601 RID: 1537
	public sealed class AxiePlantTail : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06004EBC RID: 20156 RVA: 0x00080E19 File Offset: 0x0007F019
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06004EBD RID: 20157 RVA: 0x00080E21 File Offset: 0x0007F021
		// (set) Token: 0x06004EBE RID: 20158 RVA: 0x00080E29 File Offset: 0x0007F029
		public uint Tag { get; set; }

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06004EBF RID: 20159 RVA: 0x00080E32 File Offset: 0x0007F032
		// (set) Token: 0x06004EC0 RID: 20160 RVA: 0x00080E3A File Offset: 0x0007F03A
		public IState Variant { get; set; }

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06004EC1 RID: 20161 RVA: 0x00080E43 File Offset: 0x0007F043
		[JsonIgnore]
		public AxiePlantTail.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.Unknown;
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06004EC2 RID: 20162 RVA: 0x00080E50 File Offset: 0x0007F050
		[JsonIgnore]
		public AxiePlantTail.Carrot CarrotVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.Carrot;
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06004EC3 RID: 20163 RVA: 0x00080E5D File Offset: 0x0007F05D
		[JsonIgnore]
		public AxiePlantTail.Cattail CattailVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.Cattail;
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06004EC4 RID: 20164 RVA: 0x00080E6A File Offset: 0x0007F06A
		[JsonIgnore]
		public AxiePlantTail.Hatsune HatsuneVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.Hatsune;
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06004EC5 RID: 20165 RVA: 0x00080E77 File Offset: 0x0007F077
		[JsonIgnore]
		public AxiePlantTail.Yam YamVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.Yam;
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06004EC6 RID: 20166 RVA: 0x00080E84 File Offset: 0x0007F084
		[JsonIgnore]
		public AxiePlantTail.PotatoLeaf PotatoLeafVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.PotatoLeaf;
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06004EC7 RID: 20167 RVA: 0x00080E91 File Offset: 0x0007F091
		[JsonIgnore]
		public AxiePlantTail.HotButt HotButtVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.HotButt;
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06004EC8 RID: 20168 RVA: 0x00080E9E File Offset: 0x0007F09E
		[JsonIgnore]
		public AxiePlantTail.Sprout SproutVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.Sprout;
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06004EC9 RID: 20169 RVA: 0x00080EAB File Offset: 0x0007F0AB
		[JsonIgnore]
		public AxiePlantTail.MysterySeed MysterySeedVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.MysterySeed;
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06004ECA RID: 20170 RVA: 0x00080EB8 File Offset: 0x0007F0B8
		[JsonIgnore]
		public AxiePlantTail.ShieldShroom ShieldShroomVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.ShieldShroom;
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06004ECB RID: 20171 RVA: 0x00080EC5 File Offset: 0x0007F0C5
		[JsonIgnore]
		public AxiePlantTail.TropicalGuardian TropicalGuardianVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.TropicalGuardian;
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06004ECC RID: 20172 RVA: 0x00080ED2 File Offset: 0x0007F0D2
		[JsonIgnore]
		public AxiePlantTail.DrowsyMoss DrowsyMossVariant
		{
			get
			{
				return this.Variant as AxiePlantTail.DrowsyMoss;
			}
		}

		// Token: 0x06004ECD RID: 20173 RVA: 0x00080EDF File Offset: 0x0007F0DF
		public AxiePlantTail(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004ECE RID: 20174 RVA: 0x00080EEC File Offset: 0x0007F0EC
		public AxiePlantTail(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxiePlantTail.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxiePlantTail.Sprout(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxiePlantTail.Carrot(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxiePlantTail.MysterySeed(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxiePlantTail.Cattail(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxiePlantTail.ShieldShroom(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AxiePlantTail.Hatsune(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new AxiePlantTail.TropicalGuardian(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new AxiePlantTail.Yam(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new AxiePlantTail.DrowsyMoss(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new AxiePlantTail.PotatoLeaf(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxiePlantTail.HotButt(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxiePlantTail.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004ECF RID: 20175 RVA: 0x0008108F File Offset: 0x0007F28F
		public static AxiePlantTail NewUnknown(Path path = null)
		{
			return new AxiePlantTail(path, 0U);
		}

		// Token: 0x06004ED0 RID: 20176 RVA: 0x00081098 File Offset: 0x0007F298
		public static AxiePlantTail NewCarrot(Path path = null)
		{
			return new AxiePlantTail(path, 2U);
		}

		// Token: 0x06004ED1 RID: 20177 RVA: 0x000810A1 File Offset: 0x0007F2A1
		public static AxiePlantTail NewCattail(Path path = null)
		{
			return new AxiePlantTail(path, 4U);
		}

		// Token: 0x06004ED2 RID: 20178 RVA: 0x000810AA File Offset: 0x0007F2AA
		public static AxiePlantTail NewHatsune(Path path = null)
		{
			return new AxiePlantTail(path, 6U);
		}

		// Token: 0x06004ED3 RID: 20179 RVA: 0x000810B3 File Offset: 0x0007F2B3
		public static AxiePlantTail NewYam(Path path = null)
		{
			return new AxiePlantTail(path, 8U);
		}

		// Token: 0x06004ED4 RID: 20180 RVA: 0x000810BC File Offset: 0x0007F2BC
		public static AxiePlantTail NewPotatoLeaf(Path path = null)
		{
			return new AxiePlantTail(path, 10U);
		}

		// Token: 0x06004ED5 RID: 20181 RVA: 0x000810C6 File Offset: 0x0007F2C6
		public static AxiePlantTail NewHotButt(Path path = null)
		{
			return new AxiePlantTail(path, 12U);
		}

		// Token: 0x06004ED6 RID: 20182 RVA: 0x000810D0 File Offset: 0x0007F2D0
		public static AxiePlantTail NewSprout(Path path = null)
		{
			return new AxiePlantTail(path, 1U);
		}

		// Token: 0x06004ED7 RID: 20183 RVA: 0x000810D9 File Offset: 0x0007F2D9
		public static AxiePlantTail NewMysterySeed(Path path = null)
		{
			return new AxiePlantTail(path, 3U);
		}

		// Token: 0x06004ED8 RID: 20184 RVA: 0x000810E2 File Offset: 0x0007F2E2
		public static AxiePlantTail NewShieldShroom(Path path = null)
		{
			return new AxiePlantTail(path, 5U);
		}

		// Token: 0x06004ED9 RID: 20185 RVA: 0x000810EB File Offset: 0x0007F2EB
		public static AxiePlantTail NewTropicalGuardian(Path path = null)
		{
			return new AxiePlantTail(path, 7U);
		}

		// Token: 0x06004EDA RID: 20186 RVA: 0x000810F4 File Offset: 0x0007F2F4
		public static AxiePlantTail NewDrowsyMoss(Path path = null)
		{
			return new AxiePlantTail(path, 9U);
		}

		// Token: 0x140002CC RID: 716
		// (add) Token: 0x06004EDB RID: 20187 RVA: 0x00081100 File Offset: 0x0007F300
		// (remove) Token: 0x06004EDC RID: 20188 RVA: 0x00081134 File Offset: 0x0007F334
		public static event EventHandler<VariantUpdateEventArgs<AxiePlantTail>> OnUpdate;

		// Token: 0x06004EDD RID: 20189 RVA: 0x00081167 File Offset: 0x0007F367
		public static void ClearUpdateHandlers()
		{
			AxiePlantTail.OnUpdate = null;
		}

		// Token: 0x06004EDE RID: 20190 RVA: 0x0008116F File Offset: 0x0007F36F
		public static AxiePlantTail Deserialize(IReader reader, Path path = null)
		{
			AxiePlantTail axiePlantTail = new AxiePlantTail(path);
			axiePlantTail.Replace(reader, false);
			return axiePlantTail;
		}

		// Token: 0x06004EDF RID: 20191 RVA: 0x00081180 File Offset: 0x0007F380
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
			case 5U:
				return new WireType?(WireType.Sized);
			case 6U:
				return new WireType?(WireType.Sized);
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004EE0 RID: 20192 RVA: 0x00081226 File Offset: 0x0007F426
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004EE1 RID: 20193 RVA: 0x0008123C File Offset: 0x0007F43C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxiePlantTail.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxiePlantTail.Sprout.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxiePlantTail.Carrot.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxiePlantTail.MysterySeed.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxiePlantTail.Cattail.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxiePlantTail.ShieldShroom.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxiePlantTail.Hatsune.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AxiePlantTail.TropicalGuardian.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxiePlantTail.Yam.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, AxiePlantTail.DrowsyMoss.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxiePlantTail.PotatoLeaf.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxiePlantTail.HotButt.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004EE2 RID: 20194 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004EE3 RID: 20195 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004EE4 RID: 20196 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004EE5 RID: 20197 RVA: 0x000813E4 File Offset: 0x0007F5E4
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxiePlantTail> e = new VariantUpdateEventArgs<AxiePlantTail>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxiePlantTail>> onUpdate = AxiePlantTail.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004EE6 RID: 20198 RVA: 0x0007D6A9 File Offset: 0x0007B8A9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewPlant(null);
		}

		// Token: 0x06004EE7 RID: 20199 RVA: 0x00066D89 File Offset: 0x00064F89
		public AxiePartType PartType()
		{
			return AxiePartType.NewTail(null);
		}

		// Token: 0x06004EE8 RID: 20200 RVA: 0x00081429 File Offset: 0x0007F629
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400162F RID: 5679
		public const uint UnknownTag = 0U;

		// Token: 0x04001630 RID: 5680
		public const uint CarrotTag = 2U;

		// Token: 0x04001631 RID: 5681
		public const uint CattailTag = 4U;

		// Token: 0x04001632 RID: 5682
		public const uint HatsuneTag = 6U;

		// Token: 0x04001633 RID: 5683
		public const uint YamTag = 8U;

		// Token: 0x04001634 RID: 5684
		public const uint PotatoLeafTag = 10U;

		// Token: 0x04001635 RID: 5685
		public const uint HotButtTag = 12U;

		// Token: 0x04001636 RID: 5686
		public const uint SproutTag = 1U;

		// Token: 0x04001637 RID: 5687
		public const uint MysterySeedTag = 3U;

		// Token: 0x04001638 RID: 5688
		public const uint ShieldShroomTag = 5U;

		// Token: 0x04001639 RID: 5689
		public const uint TropicalGuardianTag = 7U;

		// Token: 0x0400163A RID: 5690
		public const uint DrowsyMossTag = 9U;

		// Token: 0x02000602 RID: 1538
		public sealed class Unknown : IState
		{
			// Token: 0x17000F31 RID: 3889
			// (get) Token: 0x06004EE9 RID: 20201 RVA: 0x00081431 File Offset: 0x0007F631
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004EEA RID: 20202 RVA: 0x00081439 File Offset: 0x0007F639
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004EEB RID: 20203 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004EEC RID: 20204 RVA: 0x00081451 File Offset: 0x0007F651
			internal static AxiePlantTail.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.Unknown unknown = new AxiePlantTail.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004EED RID: 20205 RVA: 0x00081464 File Offset: 0x0007F664
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004EEE RID: 20206 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004EEF RID: 20207 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004EF0 RID: 20208 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EF1 RID: 20209 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EF2 RID: 20210 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EF3 RID: 20211 RVA: 0x0008147C File Offset: 0x0007F67C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.Unknown> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000603 RID: 1539
		public sealed class Carrot : IState
		{
			// Token: 0x17000F32 RID: 3890
			// (get) Token: 0x06004EF4 RID: 20212 RVA: 0x000814A5 File Offset: 0x0007F6A5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004EF5 RID: 20213 RVA: 0x000814AD File Offset: 0x0007F6AD
			internal Carrot(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004EF6 RID: 20214 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004EF7 RID: 20215 RVA: 0x000814C5 File Offset: 0x0007F6C5
			internal static AxiePlantTail.Carrot Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.Carrot carrot = new AxiePlantTail.Carrot(path);
				carrot.Replace(reader, false);
				return carrot;
			}

			// Token: 0x06004EF8 RID: 20216 RVA: 0x000814D8 File Offset: 0x0007F6D8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004EF9 RID: 20217 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004EFA RID: 20218 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004EFB RID: 20219 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EFC RID: 20220 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EFD RID: 20221 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004EFE RID: 20222 RVA: 0x000814F0 File Offset: 0x0007F6F0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.Carrot>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.Carrot> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.Carrot>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000604 RID: 1540
		public sealed class Cattail : IState
		{
			// Token: 0x17000F33 RID: 3891
			// (get) Token: 0x06004EFF RID: 20223 RVA: 0x00081519 File Offset: 0x0007F719
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F00 RID: 20224 RVA: 0x00081521 File Offset: 0x0007F721
			internal Cattail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F01 RID: 20225 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F02 RID: 20226 RVA: 0x00081539 File Offset: 0x0007F739
			internal static AxiePlantTail.Cattail Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.Cattail cattail = new AxiePlantTail.Cattail(path);
				cattail.Replace(reader, false);
				return cattail;
			}

			// Token: 0x06004F03 RID: 20227 RVA: 0x0008154C File Offset: 0x0007F74C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F04 RID: 20228 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F05 RID: 20229 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F06 RID: 20230 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F07 RID: 20231 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F08 RID: 20232 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F09 RID: 20233 RVA: 0x00081564 File Offset: 0x0007F764
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.Cattail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.Cattail> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.Cattail>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000605 RID: 1541
		public sealed class Hatsune : IState
		{
			// Token: 0x17000F34 RID: 3892
			// (get) Token: 0x06004F0A RID: 20234 RVA: 0x0008158D File Offset: 0x0007F78D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F0B RID: 20235 RVA: 0x00081595 File Offset: 0x0007F795
			internal Hatsune(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F0C RID: 20236 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F0D RID: 20237 RVA: 0x000815AD File Offset: 0x0007F7AD
			internal static AxiePlantTail.Hatsune Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.Hatsune hatsune = new AxiePlantTail.Hatsune(path);
				hatsune.Replace(reader, false);
				return hatsune;
			}

			// Token: 0x06004F0E RID: 20238 RVA: 0x000815C0 File Offset: 0x0007F7C0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F0F RID: 20239 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F10 RID: 20240 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F11 RID: 20241 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F12 RID: 20242 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F13 RID: 20243 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F14 RID: 20244 RVA: 0x000815D8 File Offset: 0x0007F7D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.Hatsune>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.Hatsune> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.Hatsune>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000606 RID: 1542
		public sealed class Yam : IState
		{
			// Token: 0x17000F35 RID: 3893
			// (get) Token: 0x06004F15 RID: 20245 RVA: 0x00081601 File Offset: 0x0007F801
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F16 RID: 20246 RVA: 0x00081609 File Offset: 0x0007F809
			internal Yam(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F17 RID: 20247 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F18 RID: 20248 RVA: 0x00081621 File Offset: 0x0007F821
			internal static AxiePlantTail.Yam Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.Yam yam = new AxiePlantTail.Yam(path);
				yam.Replace(reader, false);
				return yam;
			}

			// Token: 0x06004F19 RID: 20249 RVA: 0x00081634 File Offset: 0x0007F834
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F1A RID: 20250 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F1B RID: 20251 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F1C RID: 20252 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F1D RID: 20253 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F1E RID: 20254 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F1F RID: 20255 RVA: 0x0008164C File Offset: 0x0007F84C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.Yam>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.Yam> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.Yam>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000607 RID: 1543
		public sealed class PotatoLeaf : IState
		{
			// Token: 0x17000F36 RID: 3894
			// (get) Token: 0x06004F20 RID: 20256 RVA: 0x00081675 File Offset: 0x0007F875
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F21 RID: 20257 RVA: 0x0008167D File Offset: 0x0007F87D
			internal PotatoLeaf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F22 RID: 20258 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F23 RID: 20259 RVA: 0x00081695 File Offset: 0x0007F895
			internal static AxiePlantTail.PotatoLeaf Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.PotatoLeaf potatoLeaf = new AxiePlantTail.PotatoLeaf(path);
				potatoLeaf.Replace(reader, false);
				return potatoLeaf;
			}

			// Token: 0x06004F24 RID: 20260 RVA: 0x000816A8 File Offset: 0x0007F8A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F25 RID: 20261 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F26 RID: 20262 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F27 RID: 20263 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F28 RID: 20264 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F29 RID: 20265 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F2A RID: 20266 RVA: 0x000816C0 File Offset: 0x0007F8C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.PotatoLeaf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.PotatoLeaf> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.PotatoLeaf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000608 RID: 1544
		public sealed class HotButt : IState
		{
			// Token: 0x17000F37 RID: 3895
			// (get) Token: 0x06004F2B RID: 20267 RVA: 0x000816E9 File Offset: 0x0007F8E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F2C RID: 20268 RVA: 0x000816F1 File Offset: 0x0007F8F1
			internal HotButt(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F2D RID: 20269 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F2E RID: 20270 RVA: 0x00081709 File Offset: 0x0007F909
			internal static AxiePlantTail.HotButt Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.HotButt hotButt = new AxiePlantTail.HotButt(path);
				hotButt.Replace(reader, false);
				return hotButt;
			}

			// Token: 0x06004F2F RID: 20271 RVA: 0x0008171C File Offset: 0x0007F91C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F30 RID: 20272 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F31 RID: 20273 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F32 RID: 20274 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F33 RID: 20275 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F34 RID: 20276 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F35 RID: 20277 RVA: 0x00081734 File Offset: 0x0007F934
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.HotButt>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.HotButt> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.HotButt>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000609 RID: 1545
		public sealed class Sprout : IState
		{
			// Token: 0x17000F38 RID: 3896
			// (get) Token: 0x06004F36 RID: 20278 RVA: 0x0008175D File Offset: 0x0007F95D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F37 RID: 20279 RVA: 0x00081765 File Offset: 0x0007F965
			internal Sprout(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F38 RID: 20280 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F39 RID: 20281 RVA: 0x0008177D File Offset: 0x0007F97D
			internal static AxiePlantTail.Sprout Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.Sprout sprout = new AxiePlantTail.Sprout(path);
				sprout.Replace(reader, false);
				return sprout;
			}

			// Token: 0x06004F3A RID: 20282 RVA: 0x00081790 File Offset: 0x0007F990
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F3B RID: 20283 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F3C RID: 20284 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F3D RID: 20285 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F3E RID: 20286 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F3F RID: 20287 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F40 RID: 20288 RVA: 0x000817A8 File Offset: 0x0007F9A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.Sprout>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.Sprout> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.Sprout>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200060A RID: 1546
		public sealed class MysterySeed : IState
		{
			// Token: 0x17000F39 RID: 3897
			// (get) Token: 0x06004F41 RID: 20289 RVA: 0x000817D1 File Offset: 0x0007F9D1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F42 RID: 20290 RVA: 0x000817D9 File Offset: 0x0007F9D9
			internal MysterySeed(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F43 RID: 20291 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F44 RID: 20292 RVA: 0x000817F1 File Offset: 0x0007F9F1
			internal static AxiePlantTail.MysterySeed Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.MysterySeed mysterySeed = new AxiePlantTail.MysterySeed(path);
				mysterySeed.Replace(reader, false);
				return mysterySeed;
			}

			// Token: 0x06004F45 RID: 20293 RVA: 0x00081804 File Offset: 0x0007FA04
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F46 RID: 20294 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F47 RID: 20295 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F48 RID: 20296 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F49 RID: 20297 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F4A RID: 20298 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F4B RID: 20299 RVA: 0x0008181C File Offset: 0x0007FA1C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.MysterySeed>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.MysterySeed> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.MysterySeed>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200060B RID: 1547
		public sealed class ShieldShroom : IState
		{
			// Token: 0x17000F3A RID: 3898
			// (get) Token: 0x06004F4C RID: 20300 RVA: 0x00081845 File Offset: 0x0007FA45
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F4D RID: 20301 RVA: 0x0008184D File Offset: 0x0007FA4D
			internal ShieldShroom(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F4E RID: 20302 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F4F RID: 20303 RVA: 0x00081865 File Offset: 0x0007FA65
			internal static AxiePlantTail.ShieldShroom Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.ShieldShroom shieldShroom = new AxiePlantTail.ShieldShroom(path);
				shieldShroom.Replace(reader, false);
				return shieldShroom;
			}

			// Token: 0x06004F50 RID: 20304 RVA: 0x00081878 File Offset: 0x0007FA78
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F51 RID: 20305 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F52 RID: 20306 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F53 RID: 20307 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F54 RID: 20308 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F55 RID: 20309 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F56 RID: 20310 RVA: 0x00081890 File Offset: 0x0007FA90
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.ShieldShroom>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.ShieldShroom> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.ShieldShroom>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200060C RID: 1548
		public sealed class TropicalGuardian : IState
		{
			// Token: 0x17000F3B RID: 3899
			// (get) Token: 0x06004F57 RID: 20311 RVA: 0x000818B9 File Offset: 0x0007FAB9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F58 RID: 20312 RVA: 0x000818C1 File Offset: 0x0007FAC1
			internal TropicalGuardian(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F59 RID: 20313 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F5A RID: 20314 RVA: 0x000818D9 File Offset: 0x0007FAD9
			internal static AxiePlantTail.TropicalGuardian Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.TropicalGuardian tropicalGuardian = new AxiePlantTail.TropicalGuardian(path);
				tropicalGuardian.Replace(reader, false);
				return tropicalGuardian;
			}

			// Token: 0x06004F5B RID: 20315 RVA: 0x000818EC File Offset: 0x0007FAEC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F5C RID: 20316 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F5D RID: 20317 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F5E RID: 20318 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F5F RID: 20319 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F60 RID: 20320 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F61 RID: 20321 RVA: 0x00081904 File Offset: 0x0007FB04
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.TropicalGuardian>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.TropicalGuardian> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.TropicalGuardian>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200060D RID: 1549
		public sealed class DrowsyMoss : IState
		{
			// Token: 0x17000F3C RID: 3900
			// (get) Token: 0x06004F62 RID: 20322 RVA: 0x0008192D File Offset: 0x0007FB2D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004F63 RID: 20323 RVA: 0x00081935 File Offset: 0x0007FB35
			internal DrowsyMoss(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004F64 RID: 20324 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004F65 RID: 20325 RVA: 0x0008194D File Offset: 0x0007FB4D
			internal static AxiePlantTail.DrowsyMoss Deserialize(IReader reader, Path path = null)
			{
				AxiePlantTail.DrowsyMoss drowsyMoss = new AxiePlantTail.DrowsyMoss(path);
				drowsyMoss.Replace(reader, false);
				return drowsyMoss;
			}

			// Token: 0x06004F66 RID: 20326 RVA: 0x00081960 File Offset: 0x0007FB60
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004F67 RID: 20327 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004F68 RID: 20328 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004F69 RID: 20329 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F6A RID: 20330 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F6B RID: 20331 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004F6C RID: 20332 RVA: 0x00081978 File Offset: 0x0007FB78
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantTail.DrowsyMoss>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantTail.DrowsyMoss> e = new FieldUpdateEventArgs<TValue, AxiePlantTail.DrowsyMoss>(tag, newValue, oldValue, this);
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
