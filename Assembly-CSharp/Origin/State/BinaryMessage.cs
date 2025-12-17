using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200040F RID: 1039
	public sealed class BinaryMessage : IEnumState, IState
	{
		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x0005C401 File Offset: 0x0005A601
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06003142 RID: 12610 RVA: 0x0005C409 File Offset: 0x0005A609
		// (set) Token: 0x06003143 RID: 12611 RVA: 0x0005C411 File Offset: 0x0005A611
		public uint Tag { get; set; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06003144 RID: 12612 RVA: 0x0005C41A File Offset: 0x0005A61A
		// (set) Token: 0x06003145 RID: 12613 RVA: 0x0005C422 File Offset: 0x0005A622
		public IState Variant { get; set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06003146 RID: 12614 RVA: 0x0005C42B File Offset: 0x0005A62B
		[JsonIgnore]
		public BinaryMessage.TheActionMessage TheActionMessageVariant
		{
			get
			{
				return this.Variant as BinaryMessage.TheActionMessage;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06003147 RID: 12615 RVA: 0x0005C438 File Offset: 0x0005A638
		[JsonIgnore]
		public BinaryMessage.TheCaptchaMessage TheCaptchaMessageVariant
		{
			get
			{
				return this.Variant as BinaryMessage.TheCaptchaMessage;
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06003148 RID: 12616 RVA: 0x0005C445 File Offset: 0x0005A645
		[JsonIgnore]
		public BinaryMessage.TheActionsMessage TheActionsMessageVariant
		{
			get
			{
				return this.Variant as BinaryMessage.TheActionsMessage;
			}
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x0005C452 File Offset: 0x0005A652
		public BinaryMessage(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600314A RID: 12618 RVA: 0x0005C45C File Offset: 0x0005A65C
		public BinaryMessage(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new BinaryMessage.TheActionMessage(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new BinaryMessage.TheCaptchaMessage(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new BinaryMessage.TheActionsMessage(this.Path.GetNested(2U));
				return;
			default:
				this.Variant = new BinaryMessage.TheActionMessage(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x0600314B RID: 12619 RVA: 0x0005C4F9 File Offset: 0x0005A6F9
		public static BinaryMessage NewTheActionMessage(Path path = null)
		{
			return new BinaryMessage(path, 0U);
		}

		// Token: 0x0600314C RID: 12620 RVA: 0x0005C502 File Offset: 0x0005A702
		public static BinaryMessage NewTheCaptchaMessage(Path path = null)
		{
			return new BinaryMessage(path, 1U);
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x0005C50B File Offset: 0x0005A70B
		public static BinaryMessage NewTheActionsMessage(Path path = null)
		{
			return new BinaryMessage(path, 2U);
		}

		// Token: 0x14000212 RID: 530
		// (add) Token: 0x0600314E RID: 12622 RVA: 0x0005C514 File Offset: 0x0005A714
		// (remove) Token: 0x0600314F RID: 12623 RVA: 0x0005C548 File Offset: 0x0005A748
		public static event EventHandler<VariantUpdateEventArgs<BinaryMessage>> OnUpdate;

		// Token: 0x06003150 RID: 12624 RVA: 0x0005C57B File Offset: 0x0005A77B
		public static void ClearUpdateHandlers()
		{
			BinaryMessage.OnUpdate = null;
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x0005C583 File Offset: 0x0005A783
		public static BinaryMessage Deserialize(IReader reader, Path path = null)
		{
			BinaryMessage binaryMessage = new BinaryMessage(path);
			binaryMessage.Replace(reader, false);
			return binaryMessage;
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x0005C594 File Offset: 0x0005A794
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

		// Token: 0x06003153 RID: 12627 RVA: 0x0005C5D3 File Offset: 0x0005A7D3
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x0005C5E8 File Offset: 0x0005A7E8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, BinaryMessage.TheActionMessage.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, BinaryMessage.TheCaptchaMessage.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, BinaryMessage.TheActionsMessage.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003158 RID: 12632 RVA: 0x0005C664 File Offset: 0x0005A864
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<BinaryMessage> e = new VariantUpdateEventArgs<BinaryMessage>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<BinaryMessage>> onUpdate = BinaryMessage.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x040010E3 RID: 4323
		public const uint TheActionMessageTag = 0U;

		// Token: 0x040010E4 RID: 4324
		public const uint TheCaptchaMessageTag = 1U;

		// Token: 0x040010E5 RID: 4325
		public const uint TheActionsMessageTag = 2U;

		// Token: 0x02000410 RID: 1040
		public sealed class TheActionMessage : IState
		{
			// Token: 0x17000A97 RID: 2711
			// (get) Token: 0x06003159 RID: 12633 RVA: 0x0005C6A9 File Offset: 0x0005A8A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000A98 RID: 2712
			// (get) Token: 0x0600315A RID: 12634 RVA: 0x0005C6B1 File Offset: 0x0005A8B1
			// (set) Token: 0x0600315B RID: 12635 RVA: 0x0005C6B9 File Offset: 0x0005A8B9
			public ActionMessage Message { get; set; }

			// Token: 0x0600315C RID: 12636 RVA: 0x0005C6C2 File Offset: 0x0005A8C2
			internal TheActionMessage(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Message = new ActionMessage(this.Path.GetNested(0U));
			}

			// Token: 0x14000213 RID: 531
			// (add) Token: 0x0600315D RID: 12637 RVA: 0x0005C6F4 File Offset: 0x0005A8F4
			// (remove) Token: 0x0600315E RID: 12638 RVA: 0x0005C728 File Offset: 0x0005A928
			public static event EventHandler<FieldUpdateEventArgs<ActionMessage, BinaryMessage.TheActionMessage>> OnMessageUpdate;

			// Token: 0x0600315F RID: 12639 RVA: 0x0005C75B File Offset: 0x0005A95B
			public static void ClearMessageUpdateHandlers()
			{
				BinaryMessage.TheActionMessage.OnMessageUpdate = null;
			}

			// Token: 0x06003160 RID: 12640 RVA: 0x0005C75B File Offset: 0x0005A95B
			public static void ClearUpdateHandlers()
			{
				BinaryMessage.TheActionMessage.OnMessageUpdate = null;
			}

			// Token: 0x06003161 RID: 12641 RVA: 0x0005C763 File Offset: 0x0005A963
			internal static BinaryMessage.TheActionMessage Deserialize(IReader reader, Path path = null)
			{
				BinaryMessage.TheActionMessage theActionMessage = new BinaryMessage.TheActionMessage(path);
				theActionMessage.Replace(reader, false);
				return theActionMessage;
			}

			// Token: 0x06003162 RID: 12642 RVA: 0x0005C774 File Offset: 0x0005A974
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003163 RID: 12643 RVA: 0x0005C794 File Offset: 0x0005A994
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Message;
				}
				return null;
			}

			// Token: 0x06003164 RID: 12644 RVA: 0x0005C7A1 File Offset: 0x0005A9A1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Message = this.MaybeNotify<ActionMessage>(0U, ActionMessage.Deserialize(reader, this.Path.GetNested(0U)), this.Message, BinaryMessage.TheActionMessage.OnMessageUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003165 RID: 12645 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003166 RID: 12646 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003167 RID: 12647 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003168 RID: 12648 RVA: 0x0005C7DC File Offset: 0x0005A9DC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, BinaryMessage.TheActionMessage>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, BinaryMessage.TheActionMessage> e = new FieldUpdateEventArgs<TValue, BinaryMessage.TheActionMessage>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000411 RID: 1041
		public sealed class TheCaptchaMessage : IState
		{
			// Token: 0x17000A99 RID: 2713
			// (get) Token: 0x06003169 RID: 12649 RVA: 0x0005C805 File Offset: 0x0005AA05
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000A9A RID: 2714
			// (get) Token: 0x0600316A RID: 12650 RVA: 0x0005C80D File Offset: 0x0005AA0D
			// (set) Token: 0x0600316B RID: 12651 RVA: 0x0005C815 File Offset: 0x0005AA15
			public CaptchaMessage Message { get; set; }

			// Token: 0x0600316C RID: 12652 RVA: 0x0005C81E File Offset: 0x0005AA1E
			internal TheCaptchaMessage(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Message = new CaptchaMessage(this.Path.GetNested(0U));
			}

			// Token: 0x14000214 RID: 532
			// (add) Token: 0x0600316D RID: 12653 RVA: 0x0005C850 File Offset: 0x0005AA50
			// (remove) Token: 0x0600316E RID: 12654 RVA: 0x0005C884 File Offset: 0x0005AA84
			public static event EventHandler<FieldUpdateEventArgs<CaptchaMessage, BinaryMessage.TheCaptchaMessage>> OnMessageUpdate;

			// Token: 0x0600316F RID: 12655 RVA: 0x0005C8B7 File Offset: 0x0005AAB7
			public static void ClearMessageUpdateHandlers()
			{
				BinaryMessage.TheCaptchaMessage.OnMessageUpdate = null;
			}

			// Token: 0x06003170 RID: 12656 RVA: 0x0005C8B7 File Offset: 0x0005AAB7
			public static void ClearUpdateHandlers()
			{
				BinaryMessage.TheCaptchaMessage.OnMessageUpdate = null;
			}

			// Token: 0x06003171 RID: 12657 RVA: 0x0005C8BF File Offset: 0x0005AABF
			internal static BinaryMessage.TheCaptchaMessage Deserialize(IReader reader, Path path = null)
			{
				BinaryMessage.TheCaptchaMessage theCaptchaMessage = new BinaryMessage.TheCaptchaMessage(path);
				theCaptchaMessage.Replace(reader, false);
				return theCaptchaMessage;
			}

			// Token: 0x06003172 RID: 12658 RVA: 0x0005C8D0 File Offset: 0x0005AAD0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003173 RID: 12659 RVA: 0x0005C8F0 File Offset: 0x0005AAF0
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Message;
				}
				return null;
			}

			// Token: 0x06003174 RID: 12660 RVA: 0x0005C8FD File Offset: 0x0005AAFD
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Message = this.MaybeNotify<CaptchaMessage>(0U, CaptchaMessage.Deserialize(reader, this.Path.GetNested(0U)), this.Message, BinaryMessage.TheCaptchaMessage.OnMessageUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003175 RID: 12661 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003176 RID: 12662 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003177 RID: 12663 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003178 RID: 12664 RVA: 0x0005C938 File Offset: 0x0005AB38
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, BinaryMessage.TheCaptchaMessage>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, BinaryMessage.TheCaptchaMessage> e = new FieldUpdateEventArgs<TValue, BinaryMessage.TheCaptchaMessage>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000412 RID: 1042
		public sealed class TheActionsMessage : IState
		{
			// Token: 0x17000A9B RID: 2715
			// (get) Token: 0x06003179 RID: 12665 RVA: 0x0005C961 File Offset: 0x0005AB61
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000A9C RID: 2716
			// (get) Token: 0x0600317A RID: 12666 RVA: 0x0005C969 File Offset: 0x0005AB69
			// (set) Token: 0x0600317B RID: 12667 RVA: 0x0005C971 File Offset: 0x0005AB71
			public Vector<ActionMessage> Messages { get; set; }

			// Token: 0x0600317C RID: 12668 RVA: 0x0005C97A File Offset: 0x0005AB7A
			internal TheActionsMessage(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.Messages = new Vector<ActionMessage>(this.Path.GetNested(0U), null);
			}

			// Token: 0x14000215 RID: 533
			// (add) Token: 0x0600317D RID: 12669 RVA: 0x0005C9AC File Offset: 0x0005ABAC
			// (remove) Token: 0x0600317E RID: 12670 RVA: 0x0005C9E0 File Offset: 0x0005ABE0
			public static event EventHandler<FieldUpdateEventArgs<Vector<ActionMessage>, BinaryMessage.TheActionsMessage>> OnMessagesUpdate;

			// Token: 0x0600317F RID: 12671 RVA: 0x0005CA13 File Offset: 0x0005AC13
			public static void ClearMessagesUpdateHandlers()
			{
				BinaryMessage.TheActionsMessage.OnMessagesUpdate = null;
			}

			// Token: 0x06003180 RID: 12672 RVA: 0x0005CA13 File Offset: 0x0005AC13
			public static void ClearUpdateHandlers()
			{
				BinaryMessage.TheActionsMessage.OnMessagesUpdate = null;
			}

			// Token: 0x06003181 RID: 12673 RVA: 0x0005CA1B File Offset: 0x0005AC1B
			internal static BinaryMessage.TheActionsMessage Deserialize(IReader reader, Path path = null)
			{
				BinaryMessage.TheActionsMessage theActionsMessage = new BinaryMessage.TheActionsMessage(path);
				theActionsMessage.Replace(reader, false);
				return theActionsMessage;
			}

			// Token: 0x06003182 RID: 12674 RVA: 0x0005CA2C File Offset: 0x0005AC2C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003183 RID: 12675 RVA: 0x0005CA4C File Offset: 0x0005AC4C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.Messages;
				}
				return null;
			}

			// Token: 0x06003184 RID: 12676 RVA: 0x0005CA59 File Offset: 0x0005AC59
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.Messages = this.MaybeNotify<Vector<ActionMessage>>(0U, Vector<ActionMessage>.Deserialize(reader, this.Path.GetNested(0U)), this.Messages, BinaryMessage.TheActionsMessage.OnMessagesUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003185 RID: 12677 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003186 RID: 12678 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003187 RID: 12679 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003188 RID: 12680 RVA: 0x0005CA94 File Offset: 0x0005AC94
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, BinaryMessage.TheActionsMessage>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, BinaryMessage.TheActionsMessage> e = new FieldUpdateEventArgs<TValue, BinaryMessage.TheActionsMessage>(tag, newValue, oldValue, this);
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
