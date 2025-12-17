using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000447 RID: 1095
	public sealed class StatusType : IEnumState, IState
	{
		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x060034E2 RID: 13538 RVA: 0x00061325 File Offset: 0x0005F525
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x060034E3 RID: 13539 RVA: 0x0006132D File Offset: 0x0005F52D
		// (set) Token: 0x060034E4 RID: 13540 RVA: 0x00061335 File Offset: 0x0005F535
		public uint Tag { get; set; }

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x060034E5 RID: 13541 RVA: 0x0006133E File Offset: 0x0005F53E
		// (set) Token: 0x060034E6 RID: 13542 RVA: 0x00061346 File Offset: 0x0005F546
		public IState Variant { get; set; }

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x060034E7 RID: 13543 RVA: 0x0006134F File Offset: 0x0005F54F
		[JsonIgnore]
		public StatusType.Buff BuffVariant
		{
			get
			{
				return this.Variant as StatusType.Buff;
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x060034E8 RID: 13544 RVA: 0x0006135C File Offset: 0x0005F55C
		[JsonIgnore]
		public StatusType.Debuff DebuffVariant
		{
			get
			{
				return this.Variant as StatusType.Debuff;
			}
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x060034E9 RID: 13545 RVA: 0x00061369 File Offset: 0x0005F569
		[JsonIgnore]
		public StatusType.Neutral NeutralVariant
		{
			get
			{
				return this.Variant as StatusType.Neutral;
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x060034EA RID: 13546 RVA: 0x00061376 File Offset: 0x0005F576
		[JsonIgnore]
		public StatusType.IntangibleBuff IntangibleBuffVariant
		{
			get
			{
				return this.Variant as StatusType.IntangibleBuff;
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x060034EB RID: 13547 RVA: 0x00061383 File Offset: 0x0005F583
		[JsonIgnore]
		public StatusType.IntangibleDebuff IntangibleDebuffVariant
		{
			get
			{
				return this.Variant as StatusType.IntangibleDebuff;
			}
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x00061390 File Offset: 0x0005F590
		public StatusType(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x0006139C File Offset: 0x0005F59C
		public StatusType(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new StatusType.Buff(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new StatusType.Debuff(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new StatusType.Neutral(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new StatusType.IntangibleBuff(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new StatusType.IntangibleDebuff(this.Path.GetNested(4U));
				return;
			default:
				this.Variant = new StatusType.Buff(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x00061471 File Offset: 0x0005F671
		public static StatusType NewBuff(Path path = null)
		{
			return new StatusType(path, 0U);
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x0006147A File Offset: 0x0005F67A
		public static StatusType NewDebuff(Path path = null)
		{
			return new StatusType(path, 1U);
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x00061483 File Offset: 0x0005F683
		public static StatusType NewNeutral(Path path = null)
		{
			return new StatusType(path, 2U);
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x0006148C File Offset: 0x0005F68C
		public static StatusType NewIntangibleBuff(Path path = null)
		{
			return new StatusType(path, 3U);
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x00061495 File Offset: 0x0005F695
		public static StatusType NewIntangibleDebuff(Path path = null)
		{
			return new StatusType(path, 4U);
		}

		// Token: 0x1400023D RID: 573
		// (add) Token: 0x060034F3 RID: 13555 RVA: 0x000614A0 File Offset: 0x0005F6A0
		// (remove) Token: 0x060034F4 RID: 13556 RVA: 0x000614D4 File Offset: 0x0005F6D4
		public static event EventHandler<VariantUpdateEventArgs<StatusType>> OnUpdate;

		// Token: 0x060034F5 RID: 13557 RVA: 0x00061507 File Offset: 0x0005F707
		public static void ClearUpdateHandlers()
		{
			StatusType.OnUpdate = null;
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x0006150F File Offset: 0x0005F70F
		public static StatusType Deserialize(IReader reader, Path path = null)
		{
			StatusType statusType = new StatusType(path);
			statusType.Replace(reader, false);
			return statusType;
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x00061520 File Offset: 0x0005F720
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
			default:
				return null;
			}
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x00061575 File Offset: 0x0005F775
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x00061588 File Offset: 0x0005F788
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, StatusType.Buff.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, StatusType.Debuff.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, StatusType.Neutral.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, StatusType.IntangibleBuff.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, StatusType.IntangibleDebuff.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x00061648 File Offset: 0x0005F848
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<StatusType> e = new VariantUpdateEventArgs<StatusType>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<StatusType>> onUpdate = StatusType.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x040011A2 RID: 4514
		public const uint BuffTag = 0U;

		// Token: 0x040011A3 RID: 4515
		public const uint DebuffTag = 1U;

		// Token: 0x040011A4 RID: 4516
		public const uint NeutralTag = 2U;

		// Token: 0x040011A5 RID: 4517
		public const uint IntangibleBuffTag = 3U;

		// Token: 0x040011A6 RID: 4518
		public const uint IntangibleDebuffTag = 4U;

		// Token: 0x02000448 RID: 1096
		public sealed class Buff : IState
		{
			// Token: 0x17000B2D RID: 2861
			// (get) Token: 0x060034FE RID: 13566 RVA: 0x0006168D File Offset: 0x0005F88D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060034FF RID: 13567 RVA: 0x00061695 File Offset: 0x0005F895
			internal Buff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003500 RID: 13568 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003501 RID: 13569 RVA: 0x000616AD File Offset: 0x0005F8AD
			internal static StatusType.Buff Deserialize(IReader reader, Path path = null)
			{
				StatusType.Buff buff = new StatusType.Buff(path);
				buff.Replace(reader, false);
				return buff;
			}

			// Token: 0x06003502 RID: 13570 RVA: 0x000616C0 File Offset: 0x0005F8C0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003503 RID: 13571 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003504 RID: 13572 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003505 RID: 13573 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003506 RID: 13574 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003507 RID: 13575 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003508 RID: 13576 RVA: 0x000616D8 File Offset: 0x0005F8D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusType.Buff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusType.Buff> e = new FieldUpdateEventArgs<TValue, StatusType.Buff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000449 RID: 1097
		public sealed class Debuff : IState
		{
			// Token: 0x17000B2E RID: 2862
			// (get) Token: 0x06003509 RID: 13577 RVA: 0x00061701 File Offset: 0x0005F901
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600350A RID: 13578 RVA: 0x00061709 File Offset: 0x0005F909
			internal Debuff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600350B RID: 13579 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600350C RID: 13580 RVA: 0x00061721 File Offset: 0x0005F921
			internal static StatusType.Debuff Deserialize(IReader reader, Path path = null)
			{
				StatusType.Debuff debuff = new StatusType.Debuff(path);
				debuff.Replace(reader, false);
				return debuff;
			}

			// Token: 0x0600350D RID: 13581 RVA: 0x00061734 File Offset: 0x0005F934
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600350E RID: 13582 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600350F RID: 13583 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003510 RID: 13584 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003511 RID: 13585 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003512 RID: 13586 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003513 RID: 13587 RVA: 0x0006174C File Offset: 0x0005F94C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusType.Debuff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusType.Debuff> e = new FieldUpdateEventArgs<TValue, StatusType.Debuff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200044A RID: 1098
		public sealed class Neutral : IState
		{
			// Token: 0x17000B2F RID: 2863
			// (get) Token: 0x06003514 RID: 13588 RVA: 0x00061775 File Offset: 0x0005F975
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003515 RID: 13589 RVA: 0x0006177D File Offset: 0x0005F97D
			internal Neutral(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003516 RID: 13590 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003517 RID: 13591 RVA: 0x00061795 File Offset: 0x0005F995
			internal static StatusType.Neutral Deserialize(IReader reader, Path path = null)
			{
				StatusType.Neutral neutral = new StatusType.Neutral(path);
				neutral.Replace(reader, false);
				return neutral;
			}

			// Token: 0x06003518 RID: 13592 RVA: 0x000617A8 File Offset: 0x0005F9A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003519 RID: 13593 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600351A RID: 13594 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600351B RID: 13595 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600351C RID: 13596 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600351D RID: 13597 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600351E RID: 13598 RVA: 0x000617C0 File Offset: 0x0005F9C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusType.Neutral>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusType.Neutral> e = new FieldUpdateEventArgs<TValue, StatusType.Neutral>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200044B RID: 1099
		public sealed class IntangibleBuff : IState
		{
			// Token: 0x17000B30 RID: 2864
			// (get) Token: 0x0600351F RID: 13599 RVA: 0x000617E9 File Offset: 0x0005F9E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003520 RID: 13600 RVA: 0x000617F1 File Offset: 0x0005F9F1
			internal IntangibleBuff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003521 RID: 13601 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003522 RID: 13602 RVA: 0x00061809 File Offset: 0x0005FA09
			internal static StatusType.IntangibleBuff Deserialize(IReader reader, Path path = null)
			{
				StatusType.IntangibleBuff intangibleBuff = new StatusType.IntangibleBuff(path);
				intangibleBuff.Replace(reader, false);
				return intangibleBuff;
			}

			// Token: 0x06003523 RID: 13603 RVA: 0x0006181C File Offset: 0x0005FA1C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003524 RID: 13604 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003525 RID: 13605 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003526 RID: 13606 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003527 RID: 13607 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003528 RID: 13608 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003529 RID: 13609 RVA: 0x00061834 File Offset: 0x0005FA34
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusType.IntangibleBuff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusType.IntangibleBuff> e = new FieldUpdateEventArgs<TValue, StatusType.IntangibleBuff>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200044C RID: 1100
		public sealed class IntangibleDebuff : IState
		{
			// Token: 0x17000B31 RID: 2865
			// (get) Token: 0x0600352A RID: 13610 RVA: 0x0006185D File Offset: 0x0005FA5D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600352B RID: 13611 RVA: 0x00061865 File Offset: 0x0005FA65
			internal IntangibleDebuff(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600352C RID: 13612 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600352D RID: 13613 RVA: 0x0006187D File Offset: 0x0005FA7D
			internal static StatusType.IntangibleDebuff Deserialize(IReader reader, Path path = null)
			{
				StatusType.IntangibleDebuff intangibleDebuff = new StatusType.IntangibleDebuff(path);
				intangibleDebuff.Replace(reader, false);
				return intangibleDebuff;
			}

			// Token: 0x0600352E RID: 13614 RVA: 0x00061890 File Offset: 0x0005FA90
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600352F RID: 13615 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003530 RID: 13616 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003531 RID: 13617 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003532 RID: 13618 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003533 RID: 13619 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003534 RID: 13620 RVA: 0x000618A8 File Offset: 0x0005FAA8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusType.IntangibleDebuff>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, StatusType.IntangibleDebuff> e = new FieldUpdateEventArgs<TValue, StatusType.IntangibleDebuff>(tag, newValue, oldValue, this);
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
