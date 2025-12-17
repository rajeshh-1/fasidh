using System;
using System.Linq;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200024E RID: 590
	public sealed class BattleLog : IState
	{
		// Token: 0x0600169A RID: 5786 RVA: 0x00038E60 File Offset: 0x00037060
		public static BattleLog Create(byte[] log)
		{
			BattleLog result;
			try
			{
				result = BattleLog.Deserialize(new ByteReader(log), null);
			}
			catch (Exception)
			{
				log = log.Skip(4).ToArray<byte>();
				result = BattleLog.Deserialize(new ByteReader(log), null);
			}
			return result;
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x0600169B RID: 5787 RVA: 0x00038EAC File Offset: 0x000370AC
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x0600169C RID: 5788 RVA: 0x00038EB4 File Offset: 0x000370B4
		// (set) Token: 0x0600169D RID: 5789 RVA: 0x00038EBC File Offset: 0x000370BC
		public BattleState InitiateLog { get; set; }

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x0600169E RID: 5790 RVA: 0x00038EC5 File Offset: 0x000370C5
		// (set) Token: 0x0600169F RID: 5791 RVA: 0x00038ECD File Offset: 0x000370CD
		public Vector<ActionMessage> ActionLogs { get; set; }

		// Token: 0x060016A0 RID: 5792 RVA: 0x00038ED8 File Offset: 0x000370D8
		public BattleLog(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.InitiateLog = new BattleState(this.Path.GetNested(0U));
			this.ActionLogs = new Vector<ActionMessage>(this.Path.GetNested(1U), null);
		}

		// Token: 0x14000138 RID: 312
		// (add) Token: 0x060016A1 RID: 5793 RVA: 0x00038F2C File Offset: 0x0003712C
		// (remove) Token: 0x060016A2 RID: 5794 RVA: 0x00038F60 File Offset: 0x00037160
		public static event EventHandler<FieldUpdateEventArgs<BattleState, BattleLog>> OnInitiateLogUpdate;

		// Token: 0x14000139 RID: 313
		// (add) Token: 0x060016A3 RID: 5795 RVA: 0x00038F94 File Offset: 0x00037194
		// (remove) Token: 0x060016A4 RID: 5796 RVA: 0x00038FC8 File Offset: 0x000371C8
		public static event EventHandler<FieldUpdateEventArgs<Vector<ActionMessage>, BattleLog>> OnActionLogsUpdate;

		// Token: 0x060016A5 RID: 5797 RVA: 0x00038FFB File Offset: 0x000371FB
		public static void ClearInitiateLogUpdateHandlers()
		{
			BattleLog.OnInitiateLogUpdate = null;
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x00039003 File Offset: 0x00037203
		public static void ClearActionLogsUpdateHandlers()
		{
			BattleLog.OnActionLogsUpdate = null;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x0003900B File Offset: 0x0003720B
		public static void ClearUpdateHandlers()
		{
			BattleLog.OnInitiateLogUpdate = null;
			BattleLog.OnActionLogsUpdate = null;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x00039019 File Offset: 0x00037219
		public static BattleLog Deserialize(IReader reader, Path path = null)
		{
			BattleLog battleLog = new BattleLog(path);
			battleLog.Replace(reader, false);
			return battleLog;
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x0003902C File Offset: 0x0003722C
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

		// Token: 0x060016AA RID: 5802 RVA: 0x00039059 File Offset: 0x00037259
		public IState GetNested(uint tag)
		{
			if (tag == 0U)
			{
				return this.InitiateLog;
			}
			if (tag != 1U)
			{
				return null;
			}
			return this.ActionLogs;
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x00039074 File Offset: 0x00037274
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.InitiateLog = this.MaybeNotify<BattleState>(0U, BattleState.Deserialize(reader, this.Path.GetNested(0U)), this.InitiateLog, BattleLog.OnInitiateLogUpdate, shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipField(wireType);
				return;
			}
			this.ActionLogs = this.MaybeNotify<Vector<ActionMessage>>(1U, Vector<ActionMessage>.Deserialize(reader, this.Path.GetNested(1U)), this.ActionLogs, BattleLog.OnActionLogsUpdate, shouldNotify);
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x000390EC File Offset: 0x000372EC
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, BattleLog>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, BattleLog> e = new FieldUpdateEventArgs<TValue, BattleLog>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
