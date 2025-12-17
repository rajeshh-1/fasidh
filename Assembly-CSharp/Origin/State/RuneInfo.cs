using System;
using Axie;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020002D8 RID: 728
	public sealed class RuneInfo : IState
	{
		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06002074 RID: 8308 RVA: 0x00049259 File Offset: 0x00047459
		[JsonIgnore]
		public string runeCode
		{
			get
			{
				if (!HttpConstants.Current.battle.soloUseMasterId)
				{
					return this.CodeString;
				}
				return this.MasterId;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06002075 RID: 8309 RVA: 0x00049279 File Offset: 0x00047479
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06002076 RID: 8310 RVA: 0x00049281 File Offset: 0x00047481
		// (set) Token: 0x06002077 RID: 8311 RVA: 0x00049289 File Offset: 0x00047489
		public string ItemId { get; set; }

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06002078 RID: 8312 RVA: 0x00049292 File Offset: 0x00047492
		// (set) Token: 0x06002079 RID: 8313 RVA: 0x0004929A File Offset: 0x0004749A
		public string CodeString { get; set; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x0600207A RID: 8314 RVA: 0x000492A3 File Offset: 0x000474A3
		// (set) Token: 0x0600207B RID: 8315 RVA: 0x000492AB File Offset: 0x000474AB
		public string MasterId { get; set; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x0600207C RID: 8316 RVA: 0x000492B4 File Offset: 0x000474B4
		// (set) Token: 0x0600207D RID: 8317 RVA: 0x000492BC File Offset: 0x000474BC
		public uint Priority { get; set; }

		// Token: 0x0600207E RID: 8318 RVA: 0x000492C5 File Offset: 0x000474C5
		public RuneInfo(Path path = null)
		{
			this.Path = (path ?? Path.Root);
		}

		// Token: 0x140001DE RID: 478
		// (add) Token: 0x0600207F RID: 8319 RVA: 0x000492E0 File Offset: 0x000474E0
		// (remove) Token: 0x06002080 RID: 8320 RVA: 0x00049314 File Offset: 0x00047514
		public static event EventHandler<FieldUpdateEventArgs<string, RuneInfo>> OnItemIdUpdate;

		// Token: 0x140001DF RID: 479
		// (add) Token: 0x06002081 RID: 8321 RVA: 0x00049348 File Offset: 0x00047548
		// (remove) Token: 0x06002082 RID: 8322 RVA: 0x0004937C File Offset: 0x0004757C
		public static event EventHandler<FieldUpdateEventArgs<string, RuneInfo>> OnCodeStringUpdate;

		// Token: 0x140001E0 RID: 480
		// (add) Token: 0x06002083 RID: 8323 RVA: 0x000493B0 File Offset: 0x000475B0
		// (remove) Token: 0x06002084 RID: 8324 RVA: 0x000493E4 File Offset: 0x000475E4
		public static event EventHandler<FieldUpdateEventArgs<string, RuneInfo>> OnMasterIdUpdate;

		// Token: 0x140001E1 RID: 481
		// (add) Token: 0x06002085 RID: 8325 RVA: 0x00049418 File Offset: 0x00047618
		// (remove) Token: 0x06002086 RID: 8326 RVA: 0x0004944C File Offset: 0x0004764C
		public static event EventHandler<FieldUpdateEventArgs<uint, RuneInfo>> OnPriorityUpdate;

		// Token: 0x06002087 RID: 8327 RVA: 0x0004947F File Offset: 0x0004767F
		public static void ClearItemIdUpdateHandlers()
		{
			RuneInfo.OnItemIdUpdate = null;
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x00049487 File Offset: 0x00047687
		public static void ClearCodeStringUpdateHandlers()
		{
			RuneInfo.OnCodeStringUpdate = null;
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x0004948F File Offset: 0x0004768F
		public static void ClearMasterIdUpdateHandlers()
		{
			RuneInfo.OnMasterIdUpdate = null;
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x00049497 File Offset: 0x00047697
		public static void ClearPriorityUpdateHandlers()
		{
			RuneInfo.OnPriorityUpdate = null;
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x0004949F File Offset: 0x0004769F
		public static void ClearUpdateHandlers()
		{
			RuneInfo.OnItemIdUpdate = null;
			RuneInfo.OnCodeStringUpdate = null;
			RuneInfo.OnMasterIdUpdate = null;
			RuneInfo.OnPriorityUpdate = null;
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x000494B9 File Offset: 0x000476B9
		public static RuneInfo Deserialize(IReader reader, Path path = null)
		{
			RuneInfo runeInfo = new RuneInfo(path);
			runeInfo.Replace(reader, false);
			return runeInfo;
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x000494CC File Offset: 0x000476CC
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Varint);
			}
			return null;
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x0001F930 File Offset: 0x0001DB30
		public IState GetNested(uint tag)
		{
			return null;
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x0004951C File Offset: 0x0004771C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.ItemId = this.MaybeNotify<string>(0U, reader.ReadString(), this.ItemId, RuneInfo.OnItemIdUpdate, shouldNotify);
				return;
			case 2U:
				this.CodeString = this.MaybeNotify<string>(2U, reader.ReadString(), this.CodeString, RuneInfo.OnCodeStringUpdate, shouldNotify);
				return;
			case 3U:
				this.MasterId = this.MaybeNotify<string>(3U, reader.ReadString(), this.MasterId, RuneInfo.OnMasterIdUpdate, shouldNotify);
				return;
			case 4U:
				this.Priority = this.MaybeNotify<uint>(4U, reader.ReadUInt32(), this.Priority, RuneInfo.OnPriorityUpdate, shouldNotify);
				return;
			}
			reader.SkipField(wireType);
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x000495D4 File Offset: 0x000477D4
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneInfo>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, RuneInfo> e = new FieldUpdateEventArgs<TValue, RuneInfo>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
