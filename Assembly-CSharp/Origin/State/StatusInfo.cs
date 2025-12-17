using System;
using Axie;
using Core;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020003B1 RID: 945
	public sealed class StatusInfo : IState
	{
		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06002B91 RID: 11153 RVA: 0x00054EE9 File Offset: 0x000530E9
		[JsonIgnore]
		public string statusCode
		{
			get
			{
				if (!string.IsNullOrEmpty(this.fakeCode))
				{
					return this.fakeCode;
				}
				if (!string.IsNullOrEmpty(this.CodeString))
				{
					return this.CodeString;
				}
				return this.Code.Variant.GetType().Name;
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06002B92 RID: 11154 RVA: 0x00054F28 File Offset: 0x00053128
		[JsonIgnore]
		public StatusInfo master
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(this.statusCode);
			}
		}

		// Token: 0x06002B93 RID: 11155 RVA: 0x00054F40 File Offset: 0x00053140
		public static StatusInfo Create(uint id, bool invisible, string code)
		{
			return new StatusInfo(null)
			{
				Id = id,
				Invisible = invisible,
				fakeCode = code
			};
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06002B94 RID: 11156 RVA: 0x00054F5D File Offset: 0x0005315D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06002B95 RID: 11157 RVA: 0x00054F65 File Offset: 0x00053165
		// (set) Token: 0x06002B96 RID: 11158 RVA: 0x00054F6D File Offset: 0x0005316D
		public uint Id { get; set; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002B97 RID: 11159 RVA: 0x00054F76 File Offset: 0x00053176
		// (set) Token: 0x06002B98 RID: 11160 RVA: 0x00054F7E File Offset: 0x0005317E
		public StatusCode Code { get; set; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06002B99 RID: 11161 RVA: 0x00054F87 File Offset: 0x00053187
		// (set) Token: 0x06002B9A RID: 11162 RVA: 0x00054F8F File Offset: 0x0005318F
		public StatusType StatusType { get; set; }

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06002B9B RID: 11163 RVA: 0x00054F98 File Offset: 0x00053198
		// (set) Token: 0x06002B9C RID: 11164 RVA: 0x00054FA0 File Offset: 0x000531A0
		public string CodeString { get; set; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06002B9D RID: 11165 RVA: 0x00054FA9 File Offset: 0x000531A9
		// (set) Token: 0x06002B9E RID: 11166 RVA: 0x00054FB1 File Offset: 0x000531B1
		public string StatusTypeString { get; set; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06002B9F RID: 11167 RVA: 0x00054FBA File Offset: 0x000531BA
		// (set) Token: 0x06002BA0 RID: 11168 RVA: 0x00054FC2 File Offset: 0x000531C2
		public bool Invisible { get; set; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06002BA1 RID: 11169 RVA: 0x00054FCB File Offset: 0x000531CB
		// (set) Token: 0x06002BA2 RID: 11170 RVA: 0x00054FD3 File Offset: 0x000531D3
		public DispelPriority DispelPriority { get; set; }

		// Token: 0x06002BA3 RID: 11171 RVA: 0x00054FDC File Offset: 0x000531DC
		public StatusInfo(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Code = new StatusCode(this.Path.GetNested(1U));
			this.StatusType = new StatusType(this.Path.GetNested(2U));
			this.DispelPriority = new DispelPriority(this.Path.GetNested(6U));
		}

		// Token: 0x140001E3 RID: 483
		// (add) Token: 0x06002BA4 RID: 11172 RVA: 0x00055044 File Offset: 0x00053244
		// (remove) Token: 0x06002BA5 RID: 11173 RVA: 0x00055078 File Offset: 0x00053278
		public static event EventHandler<FieldUpdateEventArgs<uint, StatusInfo>> OnIdUpdate;

		// Token: 0x140001E4 RID: 484
		// (add) Token: 0x06002BA6 RID: 11174 RVA: 0x000550AC File Offset: 0x000532AC
		// (remove) Token: 0x06002BA7 RID: 11175 RVA: 0x000550E0 File Offset: 0x000532E0
		public static event EventHandler<FieldUpdateEventArgs<StatusCode, StatusInfo>> OnCodeUpdate;

		// Token: 0x140001E5 RID: 485
		// (add) Token: 0x06002BA8 RID: 11176 RVA: 0x00055114 File Offset: 0x00053314
		// (remove) Token: 0x06002BA9 RID: 11177 RVA: 0x00055148 File Offset: 0x00053348
		public static event EventHandler<FieldUpdateEventArgs<StatusType, StatusInfo>> OnStatusTypeUpdate;

		// Token: 0x140001E6 RID: 486
		// (add) Token: 0x06002BAA RID: 11178 RVA: 0x0005517C File Offset: 0x0005337C
		// (remove) Token: 0x06002BAB RID: 11179 RVA: 0x000551B0 File Offset: 0x000533B0
		public static event EventHandler<FieldUpdateEventArgs<string, StatusInfo>> OnCodeStringUpdate;

		// Token: 0x140001E7 RID: 487
		// (add) Token: 0x06002BAC RID: 11180 RVA: 0x000551E4 File Offset: 0x000533E4
		// (remove) Token: 0x06002BAD RID: 11181 RVA: 0x00055218 File Offset: 0x00053418
		public static event EventHandler<FieldUpdateEventArgs<string, StatusInfo>> OnStatusTypeStringUpdate;

		// Token: 0x140001E8 RID: 488
		// (add) Token: 0x06002BAE RID: 11182 RVA: 0x0005524C File Offset: 0x0005344C
		// (remove) Token: 0x06002BAF RID: 11183 RVA: 0x00055280 File Offset: 0x00053480
		public static event EventHandler<FieldUpdateEventArgs<bool, StatusInfo>> OnInvisibleUpdate;

		// Token: 0x140001E9 RID: 489
		// (add) Token: 0x06002BB0 RID: 11184 RVA: 0x000552B4 File Offset: 0x000534B4
		// (remove) Token: 0x06002BB1 RID: 11185 RVA: 0x000552E8 File Offset: 0x000534E8
		public static event EventHandler<FieldUpdateEventArgs<DispelPriority, StatusInfo>> OnDispelPriorityUpdate;

		// Token: 0x06002BB2 RID: 11186 RVA: 0x0005531B File Offset: 0x0005351B
		public static void ClearIdUpdateHandlers()
		{
			StatusInfo.OnIdUpdate = null;
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x00055323 File Offset: 0x00053523
		public static void ClearCodeUpdateHandlers()
		{
			StatusInfo.OnCodeUpdate = null;
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x0005532B File Offset: 0x0005352B
		public static void ClearStatusTypeUpdateHandlers()
		{
			StatusInfo.OnStatusTypeUpdate = null;
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x00055333 File Offset: 0x00053533
		public static void ClearCodeStringUpdateHandlers()
		{
			StatusInfo.OnCodeStringUpdate = null;
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x0005533B File Offset: 0x0005353B
		public static void ClearStatusTypeStringUpdateHandlers()
		{
			StatusInfo.OnStatusTypeStringUpdate = null;
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x00055343 File Offset: 0x00053543
		public static void ClearInvisibleUpdateHandlers()
		{
			StatusInfo.OnInvisibleUpdate = null;
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x0005534B File Offset: 0x0005354B
		public static void ClearDispelPriorityUpdateHandlers()
		{
			StatusInfo.OnDispelPriorityUpdate = null;
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x00055353 File Offset: 0x00053553
		public static void ClearUpdateHandlers()
		{
			StatusInfo.OnIdUpdate = null;
			StatusInfo.OnCodeUpdate = null;
			StatusInfo.OnStatusTypeUpdate = null;
			StatusInfo.OnCodeStringUpdate = null;
			StatusInfo.OnStatusTypeStringUpdate = null;
			StatusInfo.OnInvisibleUpdate = null;
			StatusInfo.OnDispelPriorityUpdate = null;
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x0005537F File Offset: 0x0005357F
		public static StatusInfo Deserialize(IReader reader, Path path = null)
		{
			StatusInfo statusInfo = new StatusInfo(path);
			statusInfo.Replace(reader, false);
			return statusInfo;
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x00055390 File Offset: 0x00053590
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
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			case 6U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x000553FB File Offset: 0x000535FB
		public IState GetNested(uint tag)
		{
			if (tag == 1U)
			{
				return this.Code;
			}
			if (tag == 2U)
			{
				return this.StatusType;
			}
			if (tag != 6U)
			{
				return null;
			}
			return this.DispelPriority;
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x00055424 File Offset: 0x00053624
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Id = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.Id, StatusInfo.OnIdUpdate, shouldNotify);
				return;
			case 1U:
				this.Code = this.MaybeNotify<StatusCode>(1U, StatusCode.Deserialize(reader, this.Path.GetNested(1U)), this.Code, StatusInfo.OnCodeUpdate, shouldNotify);
				return;
			case 2U:
				this.StatusType = this.MaybeNotify<StatusType>(2U, StatusType.Deserialize(reader, this.Path.GetNested(2U)), this.StatusType, StatusInfo.OnStatusTypeUpdate, shouldNotify);
				return;
			case 3U:
				this.Invisible = this.MaybeNotify<bool>(3U, reader.ReadBoolean(), this.Invisible, StatusInfo.OnInvisibleUpdate, shouldNotify);
				return;
			case 4U:
				this.CodeString = this.MaybeNotify<string>(4U, reader.ReadString(), this.CodeString, StatusInfo.OnCodeStringUpdate, shouldNotify);
				return;
			case 5U:
				this.StatusTypeString = this.MaybeNotify<string>(5U, reader.ReadString(), this.StatusTypeString, StatusInfo.OnStatusTypeStringUpdate, shouldNotify);
				return;
			case 6U:
				this.DispelPriority = this.MaybeNotify<DispelPriority>(6U, DispelPriority.Deserialize(reader, this.Path.GetNested(6U)), this.DispelPriority, StatusInfo.OnDispelPriorityUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002BC1 RID: 11201 RVA: 0x0005556C File Offset: 0x0005376C
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusInfo>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, StatusInfo> e = new FieldUpdateEventArgs<TValue, StatusInfo>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x04000FCD RID: 4045
		private string fakeCode;
	}
}
