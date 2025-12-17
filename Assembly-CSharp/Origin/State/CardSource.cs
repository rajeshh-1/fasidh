using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Origin.Common;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200025A RID: 602
	public sealed class CardSource : IEnumState, IState
	{
		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x0003B340 File Offset: 0x00039540
		[JsonIgnore]
		public string PartClass
		{
			get
			{
				if (this.TheAxiePartVariant != null)
				{
					return this.TheAxiePartVariant.Part.PartClass().ToString().ToLower();
				}
				if (this.ToolVariant != null)
				{
					return this.ToolVariant.GetPartInfo().Item1;
				}
				return "beast";
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060017BE RID: 6078 RVA: 0x0003B390 File Offset: 0x00039590
		[JsonIgnore]
		public string PartType
		{
			get
			{
				if (this.TheAxiePartVariant != null)
				{
					return this.TheAxiePartVariant.Part.PartType().ToString().ToLower();
				}
				if (this.ToolVariant != null)
				{
					return this.ToolVariant.GetPartInfo().Item2;
				}
				return "eyes";
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060017BF RID: 6079 RVA: 0x0003B3DE File Offset: 0x000395DE
		[JsonIgnore]
		public int PartValue
		{
			get
			{
				if (this.TheAxiePartVariant != null)
				{
					return (int)this.TheAxiePartVariant.Part.PartValue();
				}
				if (this.ToolVariant != null)
				{
					return (int)this.ToolVariant.GetPartInfo().Item3;
				}
				return 2;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060017C0 RID: 6080 RVA: 0x0003B413 File Offset: 0x00039613
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060017C1 RID: 6081 RVA: 0x0003B41B File Offset: 0x0003961B
		// (set) Token: 0x060017C2 RID: 6082 RVA: 0x0003B423 File Offset: 0x00039623
		public uint Tag { get; set; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x0003B42C File Offset: 0x0003962C
		// (set) Token: 0x060017C4 RID: 6084 RVA: 0x0003B434 File Offset: 0x00039634
		public IState Variant { get; set; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x0003B43D File Offset: 0x0003963D
		[JsonIgnore]
		public CardSource.TheAxiePart TheAxiePartVariant
		{
			get
			{
				return this.Variant as CardSource.TheAxiePart;
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060017C6 RID: 6086 RVA: 0x0003B44A File Offset: 0x0003964A
		[JsonIgnore]
		public CardSource.Tool ToolVariant
		{
			get
			{
				return this.Variant as CardSource.Tool;
			}
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x0003B457 File Offset: 0x00039657
		public CardSource(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x0003B464 File Offset: 0x00039664
		public CardSource(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new CardSource.TheAxiePart(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new CardSource.TheAxiePart(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new CardSource.Tool(this.Path.GetNested(1U));
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x0003B4DE File Offset: 0x000396DE
		public static CardSource NewTheAxiePart(Path path = null)
		{
			return new CardSource(path, 0U);
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0003B4E7 File Offset: 0x000396E7
		public static CardSource NewTool(Path path = null)
		{
			return new CardSource(path, 1U);
		}

		// Token: 0x14000155 RID: 341
		// (add) Token: 0x060017CB RID: 6091 RVA: 0x0003B4F0 File Offset: 0x000396F0
		// (remove) Token: 0x060017CC RID: 6092 RVA: 0x0003B524 File Offset: 0x00039724
		public static event EventHandler<VariantUpdateEventArgs<CardSource>> OnUpdate;

		// Token: 0x060017CD RID: 6093 RVA: 0x0003B557 File Offset: 0x00039757
		public static void ClearUpdateHandlers()
		{
			CardSource.OnUpdate = null;
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0003B55F File Offset: 0x0003975F
		public static CardSource Deserialize(IReader reader, Path path = null)
		{
			CardSource cardSource = new CardSource(path);
			cardSource.Replace(reader, false);
			return cardSource;
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0003B570 File Offset: 0x00039770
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

		// Token: 0x060017D0 RID: 6096 RVA: 0x0003B59D File Offset: 0x0003979D
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0003B5B0 File Offset: 0x000397B0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, CardSource.TheAxiePart.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, CardSource.Tool.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0003B604 File Offset: 0x00039804
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<CardSource> e = new VariantUpdateEventArgs<CardSource>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<CardSource>> onUpdate = CardSource.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04000AEC RID: 2796
		public const uint TheAxiePartTag = 0U;

		// Token: 0x04000AED RID: 2797
		public const uint ToolTag = 1U;

		// Token: 0x0200025B RID: 603
		public sealed class Tool : IState
		{
			// Token: 0x060017D6 RID: 6102 RVA: 0x0003B64C File Offset: 0x0003984C
			[return: TupleElementNames(new string[]
			{
				"partClass",
				"partType",
				"partValue"
			})]
			public ValueTuple<string, string, uint> GetPartInfo()
			{
				if (string.IsNullOrEmpty(this.CodeString))
				{
					return this.Code.GetPartInfo();
				}
				string text = this.CodeString.Replace(" ", string.Empty);
				return new ValueTuple<string, string, uint>("tool", text.ToLower(), 2U);
			}

			// Token: 0x17000675 RID: 1653
			// (get) Token: 0x060017D7 RID: 6103 RVA: 0x0003B699 File Offset: 0x00039899
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000676 RID: 1654
			// (get) Token: 0x060017D8 RID: 6104 RVA: 0x0003B6A1 File Offset: 0x000398A1
			// (set) Token: 0x060017D9 RID: 6105 RVA: 0x0003B6A9 File Offset: 0x000398A9
			public ToolCode Code { get; set; }

			// Token: 0x17000677 RID: 1655
			// (get) Token: 0x060017DA RID: 6106 RVA: 0x0003B6B2 File Offset: 0x000398B2
			// (set) Token: 0x060017DB RID: 6107 RVA: 0x0003B6BA File Offset: 0x000398BA
			public string CodeString { get; set; }

			// Token: 0x17000678 RID: 1656
			// (get) Token: 0x060017DC RID: 6108 RVA: 0x0003B6C3 File Offset: 0x000398C3
			// (set) Token: 0x060017DD RID: 6109 RVA: 0x0003B6CB File Offset: 0x000398CB
			public CharacterClass Class { get; set; }

			// Token: 0x060017DE RID: 6110 RVA: 0x0003B6D4 File Offset: 0x000398D4
			internal Tool(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Code = new ToolCode(this.Path.GetNested(0U));
				this.Class = new CharacterClass(this.Path.GetNested(2U));
			}

			// Token: 0x14000156 RID: 342
			// (add) Token: 0x060017DF RID: 6111 RVA: 0x0003B728 File Offset: 0x00039928
			// (remove) Token: 0x060017E0 RID: 6112 RVA: 0x0003B75C File Offset: 0x0003995C
			public static event EventHandler<FieldUpdateEventArgs<ToolCode, CardSource.Tool>> OnCodeUpdate;

			// Token: 0x14000157 RID: 343
			// (add) Token: 0x060017E1 RID: 6113 RVA: 0x0003B790 File Offset: 0x00039990
			// (remove) Token: 0x060017E2 RID: 6114 RVA: 0x0003B7C4 File Offset: 0x000399C4
			public static event EventHandler<FieldUpdateEventArgs<string, CardSource.Tool>> OnCodeStringUpdate;

			// Token: 0x14000158 RID: 344
			// (add) Token: 0x060017E3 RID: 6115 RVA: 0x0003B7F8 File Offset: 0x000399F8
			// (remove) Token: 0x060017E4 RID: 6116 RVA: 0x0003B82C File Offset: 0x00039A2C
			public static event EventHandler<FieldUpdateEventArgs<CharacterClass, CardSource.Tool>> OnClassUpdate;

			// Token: 0x060017E5 RID: 6117 RVA: 0x0003B85F File Offset: 0x00039A5F
			public static void ClearCodeUpdateHandlers()
			{
				CardSource.Tool.OnCodeUpdate = null;
			}

			// Token: 0x060017E6 RID: 6118 RVA: 0x0003B867 File Offset: 0x00039A67
			public static void ClearCodeStringUpdateHandlers()
			{
				CardSource.Tool.OnCodeStringUpdate = null;
			}

			// Token: 0x060017E7 RID: 6119 RVA: 0x0003B86F File Offset: 0x00039A6F
			public static void ClearClassUpdateHandlers()
			{
				CardSource.Tool.OnClassUpdate = null;
			}

			// Token: 0x060017E8 RID: 6120 RVA: 0x0003B877 File Offset: 0x00039A77
			public static void ClearUpdateHandlers()
			{
				CardSource.Tool.OnCodeUpdate = null;
				CardSource.Tool.OnCodeStringUpdate = null;
				CardSource.Tool.OnClassUpdate = null;
			}

			// Token: 0x060017E9 RID: 6121 RVA: 0x0003B88B File Offset: 0x00039A8B
			internal static CardSource.Tool Deserialize(IReader reader, Path path = null)
			{
				CardSource.Tool tool = new CardSource.Tool(path);
				tool.Replace(reader, false);
				return tool;
			}

			// Token: 0x060017EA RID: 6122 RVA: 0x0003B89C File Offset: 0x00039A9C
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
				default:
					return null;
				}
			}

			// Token: 0x060017EB RID: 6123 RVA: 0x0003B8DB File Offset: 0x00039ADB
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Code;
				}
				if (tag != 2U)
				{
					return null;
				}
				return this.Class;
			}

			// Token: 0x060017EC RID: 6124 RVA: 0x0003B8F8 File Offset: 0x00039AF8
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				switch (tag)
				{
				case 0U:
					this.Code = this.MaybeNotify<ToolCode>(0U, ToolCode.Deserialize(reader, this.Path.GetNested(0U)), this.Code, CardSource.Tool.OnCodeUpdate, shouldNotify);
					return;
				case 1U:
					this.CodeString = this.MaybeNotify<string>(1U, reader.ReadString(), this.CodeString, CardSource.Tool.OnCodeStringUpdate, shouldNotify);
					return;
				case 2U:
					this.Class = this.MaybeNotify<CharacterClass>(2U, CharacterClass.Deserialize(reader, this.Path.GetNested(2U)), this.Class, CardSource.Tool.OnClassUpdate, shouldNotify);
					return;
				default:
					reader.SkipField(wireType);
					return;
				}
			}

			// Token: 0x060017ED RID: 6125 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017EE RID: 6126 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017EF RID: 6127 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017F0 RID: 6128 RVA: 0x0003B99C File Offset: 0x00039B9C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardSource.Tool>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CardSource.Tool> e = new FieldUpdateEventArgs<TValue, CardSource.Tool>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200025C RID: 604
		public sealed class TheAxiePart : IState
		{
			// Token: 0x17000679 RID: 1657
			// (get) Token: 0x060017F1 RID: 6129 RVA: 0x0003B9C5 File Offset: 0x00039BC5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x1700067A RID: 1658
			// (get) Token: 0x060017F2 RID: 6130 RVA: 0x0003B9CD File Offset: 0x00039BCD
			// (set) Token: 0x060017F3 RID: 6131 RVA: 0x0003B9D5 File Offset: 0x00039BD5
			public AxiePart Part { get; set; }

			// Token: 0x1700067B RID: 1659
			// (get) Token: 0x060017F4 RID: 6132 RVA: 0x0003B9DE File Offset: 0x00039BDE
			// (set) Token: 0x060017F5 RID: 6133 RVA: 0x0003B9E6 File Offset: 0x00039BE6
			public byte PartStage { get; set; }

			// Token: 0x060017F6 RID: 6134 RVA: 0x0003B9EF File Offset: 0x00039BEF
			internal TheAxiePart(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Part = new AxiePart(this.Path.GetNested(0U));
			}

			// Token: 0x14000159 RID: 345
			// (add) Token: 0x060017F7 RID: 6135 RVA: 0x0003BA20 File Offset: 0x00039C20
			// (remove) Token: 0x060017F8 RID: 6136 RVA: 0x0003BA54 File Offset: 0x00039C54
			public static event EventHandler<FieldUpdateEventArgs<AxiePart, CardSource.TheAxiePart>> OnPartUpdate;

			// Token: 0x1400015A RID: 346
			// (add) Token: 0x060017F9 RID: 6137 RVA: 0x0003BA88 File Offset: 0x00039C88
			// (remove) Token: 0x060017FA RID: 6138 RVA: 0x0003BABC File Offset: 0x00039CBC
			public static event EventHandler<FieldUpdateEventArgs<byte, CardSource.TheAxiePart>> OnPartStageUpdate;

			// Token: 0x060017FB RID: 6139 RVA: 0x0003BAEF File Offset: 0x00039CEF
			public static void ClearPartUpdateHandlers()
			{
				CardSource.TheAxiePart.OnPartUpdate = null;
			}

			// Token: 0x060017FC RID: 6140 RVA: 0x0003BAF7 File Offset: 0x00039CF7
			public static void ClearPartStageUpdateHandlers()
			{
				CardSource.TheAxiePart.OnPartStageUpdate = null;
			}

			// Token: 0x060017FD RID: 6141 RVA: 0x0003BAFF File Offset: 0x00039CFF
			public static void ClearUpdateHandlers()
			{
				CardSource.TheAxiePart.OnPartUpdate = null;
				CardSource.TheAxiePart.OnPartStageUpdate = null;
			}

			// Token: 0x060017FE RID: 6142 RVA: 0x0003BB0D File Offset: 0x00039D0D
			internal static CardSource.TheAxiePart Deserialize(IReader reader, Path path = null)
			{
				CardSource.TheAxiePart theAxiePart = new CardSource.TheAxiePart(path);
				theAxiePart.Replace(reader, false);
				return theAxiePart;
			}

			// Token: 0x060017FF RID: 6143 RVA: 0x0003BB20 File Offset: 0x00039D20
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
				return new WireType?(WireType.Varint);
			}

			// Token: 0x06001800 RID: 6144 RVA: 0x0003BB4D File Offset: 0x00039D4D
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Part;
				}
				return null;
			}

			// Token: 0x06001801 RID: 6145 RVA: 0x0003BB5C File Offset: 0x00039D5C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Part = this.MaybeNotify<AxiePart>(0U, AxiePart.Deserialize(reader, this.Path.GetNested(0U)), this.Part, CardSource.TheAxiePart.OnPartUpdate, shouldNotify);
					return;
				}
				if (tag != 1U)
				{
					reader.SkipField(wireType);
					return;
				}
				this.PartStage = this.MaybeNotify<byte>(1U, reader.ReadByte(), this.PartStage, CardSource.TheAxiePart.OnPartStageUpdate, shouldNotify);
			}

			// Token: 0x06001802 RID: 6146 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001803 RID: 6147 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001804 RID: 6148 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001805 RID: 6149 RVA: 0x0003BBC8 File Offset: 0x00039DC8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardSource.TheAxiePart>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CardSource.TheAxiePart> e = new FieldUpdateEventArgs<TValue, CardSource.TheAxiePart>(tag, newValue, oldValue, this);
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
