using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Origin.Common;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;
using UnityEngine;

namespace Origin.State
{
	// Token: 0x0200024D RID: 589
	public sealed class ActionMessage : IState
	{
		// Token: 0x0600166F RID: 5743 RVA: 0x00038850 File Offset: 0x00036A50
		public List<Action> GetActions()
		{
			List<Action> list = new List<Action>();
			for (int i = 0; i < this.Actions.Count; i++)
			{
				Action action = this.Actions[i];
				action.ActionMessage = this;
				action.MessageIndex = this.Index;
				action.ActionIndex = (int)(this.Index * 1000U + (uint)i);
				list.Add(action);
			}
			return list;
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x000388B8 File Offset: 0x00036AB8
		public int GetTimeToTurnEnd()
		{
			long timestamp = this.Timestamp;
			float num = Mathf.Max((float)((long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds - timestamp), 0f);
			return this.TimeToTurnEnd - (int)num;
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001671 RID: 5745 RVA: 0x00038905 File Offset: 0x00036B05
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x0003890D File Offset: 0x00036B0D
		// (set) Token: 0x06001673 RID: 5747 RVA: 0x00038915 File Offset: 0x00036B15
		public uint Index { get; set; }

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001674 RID: 5748 RVA: 0x0003891E File Offset: 0x00036B1E
		// (set) Token: 0x06001675 RID: 5749 RVA: 0x00038926 File Offset: 0x00036B26
		public Vector<Action> Actions { get; set; }

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001676 RID: 5750 RVA: 0x0003892F File Offset: 0x00036B2F
		// (set) Token: 0x06001677 RID: 5751 RVA: 0x00038937 File Offset: 0x00036B37
		public Vector<CardPlayHint> CardPlayHints { get; set; }

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001678 RID: 5752 RVA: 0x00038940 File Offset: 0x00036B40
		// (set) Token: 0x06001679 RID: 5753 RVA: 0x00038948 File Offset: 0x00036B48
		public long Timestamp { get; set; }

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x0600167A RID: 5754 RVA: 0x00038951 File Offset: 0x00036B51
		// (set) Token: 0x0600167B RID: 5755 RVA: 0x00038959 File Offset: 0x00036B59
		public int TimeToTurnEnd { get; set; }

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x0600167C RID: 5756 RVA: 0x00038962 File Offset: 0x00036B62
		// (set) Token: 0x0600167D RID: 5757 RVA: 0x0003896A File Offset: 0x00036B6A
		public uint TurnNumber { get; set; }

		// Token: 0x0600167E RID: 5758 RVA: 0x00038974 File Offset: 0x00036B74
		public ActionMessage(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Actions = new Vector<Action>(this.Path.GetNested(1U), null);
			this.CardPlayHints = new Vector<CardPlayHint>(this.Path.GetNested(2U), null);
		}

		// Token: 0x14000132 RID: 306
		// (add) Token: 0x0600167F RID: 5759 RVA: 0x000389C8 File Offset: 0x00036BC8
		// (remove) Token: 0x06001680 RID: 5760 RVA: 0x000389FC File Offset: 0x00036BFC
		public static event EventHandler<FieldUpdateEventArgs<uint, ActionMessage>> OnIndexUpdate;

		// Token: 0x14000133 RID: 307
		// (add) Token: 0x06001681 RID: 5761 RVA: 0x00038A30 File Offset: 0x00036C30
		// (remove) Token: 0x06001682 RID: 5762 RVA: 0x00038A64 File Offset: 0x00036C64
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, ActionMessage>> OnActionsUpdate;

		// Token: 0x14000134 RID: 308
		// (add) Token: 0x06001683 RID: 5763 RVA: 0x00038A98 File Offset: 0x00036C98
		// (remove) Token: 0x06001684 RID: 5764 RVA: 0x00038ACC File Offset: 0x00036CCC
		public static event EventHandler<FieldUpdateEventArgs<Vector<CardPlayHint>, ActionMessage>> OnCardPlayHintsUpdate;

		// Token: 0x14000135 RID: 309
		// (add) Token: 0x06001685 RID: 5765 RVA: 0x00038B00 File Offset: 0x00036D00
		// (remove) Token: 0x06001686 RID: 5766 RVA: 0x00038B34 File Offset: 0x00036D34
		public static event EventHandler<FieldUpdateEventArgs<long, ActionMessage>> OnTimestampUpdate;

		// Token: 0x14000136 RID: 310
		// (add) Token: 0x06001687 RID: 5767 RVA: 0x00038B68 File Offset: 0x00036D68
		// (remove) Token: 0x06001688 RID: 5768 RVA: 0x00038B9C File Offset: 0x00036D9C
		public static event EventHandler<FieldUpdateEventArgs<int, ActionMessage>> OnTimeToTurnEndUpdate;

		// Token: 0x14000137 RID: 311
		// (add) Token: 0x06001689 RID: 5769 RVA: 0x00038BD0 File Offset: 0x00036DD0
		// (remove) Token: 0x0600168A RID: 5770 RVA: 0x00038C04 File Offset: 0x00036E04
		public static event EventHandler<FieldUpdateEventArgs<uint, ActionMessage>> OnTurnNumberUpdate;

		// Token: 0x0600168B RID: 5771 RVA: 0x00038C37 File Offset: 0x00036E37
		public static void ClearIndexUpdateHandlers()
		{
			ActionMessage.OnIndexUpdate = null;
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x00038C3F File Offset: 0x00036E3F
		public static void ClearActionsUpdateHandlers()
		{
			ActionMessage.OnActionsUpdate = null;
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x00038C47 File Offset: 0x00036E47
		public static void ClearCardPlayHintsUpdateHandlers()
		{
			ActionMessage.OnCardPlayHintsUpdate = null;
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x00038C4F File Offset: 0x00036E4F
		public static void ClearTimestampUpdateHandlers()
		{
			ActionMessage.OnTimestampUpdate = null;
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x00038C57 File Offset: 0x00036E57
		public static void ClearTimeToTurnEndUpdateHandlers()
		{
			ActionMessage.OnTimeToTurnEndUpdate = null;
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x00038C5F File Offset: 0x00036E5F
		public static void ClearTurnNumberUpdateHandlers()
		{
			ActionMessage.OnTurnNumberUpdate = null;
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00038C67 File Offset: 0x00036E67
		public static void ClearUpdateHandlers()
		{
			ActionMessage.OnIndexUpdate = null;
			ActionMessage.OnActionsUpdate = null;
			ActionMessage.OnCardPlayHintsUpdate = null;
			ActionMessage.OnTimestampUpdate = null;
			ActionMessage.OnTimeToTurnEndUpdate = null;
			ActionMessage.OnTurnNumberUpdate = null;
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00038C8D File Offset: 0x00036E8D
		public static ActionMessage Deserialize(IReader reader, Path path = null)
		{
			ActionMessage actionMessage = new ActionMessage(path);
			actionMessage.Replace(reader, false);
			return actionMessage;
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00038CA0 File Offset: 0x00036EA0
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Varint);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Varint);
			case 4U:
				return new WireType?(WireType.Varint);
			case 5U:
				return new WireType?(WireType.Varint);
			default:
				return null;
			}
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x00038D00 File Offset: 0x00036F00
		public IState GetNested(uint tag)
		{
			if (tag == 1U)
			{
				return this.Actions;
			}
			if (tag != 2U)
			{
				return null;
			}
			return this.CardPlayHints;
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x00038D1C File Offset: 0x00036F1C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Index = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.Index, ActionMessage.OnIndexUpdate, shouldNotify);
				return;
			case 1U:
				this.Actions = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.Actions, ActionMessage.OnActionsUpdate, shouldNotify);
				return;
			case 2U:
				this.CardPlayHints = this.MaybeNotify<Vector<CardPlayHint>>(2U, Vector<CardPlayHint>.Deserialize(reader, this.Path.GetNested(2U)), this.CardPlayHints, ActionMessage.OnCardPlayHintsUpdate, shouldNotify);
				return;
			case 3U:
				this.Timestamp = this.MaybeNotify<long>(3U, reader.ReadInt64(), this.Timestamp, ActionMessage.OnTimestampUpdate, shouldNotify);
				return;
			case 4U:
				this.TimeToTurnEnd = this.MaybeNotify<int>(4U, reader.ReadInt32(), this.TimeToTurnEnd, ActionMessage.OnTimeToTurnEndUpdate, shouldNotify);
				return;
			case 5U:
				this.TurnNumber = this.MaybeNotify<uint>(5U, reader.ReadUInt32(), this.TurnNumber, ActionMessage.OnTurnNumberUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x00038E34 File Offset: 0x00037034
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ActionMessage>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, ActionMessage> e = new FieldUpdateEventArgs<TValue, ActionMessage>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
