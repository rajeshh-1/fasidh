using System;
using Newtonsoft.Json;
using Steit.Builtins;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200040C RID: 1036
	public sealed class BattleInfo : IState
	{
		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x060030C1 RID: 12481 RVA: 0x0005B249 File Offset: 0x00059449
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x060030C2 RID: 12482 RVA: 0x0005B251 File Offset: 0x00059451
		// (set) Token: 0x060030C3 RID: 12483 RVA: 0x0005B259 File Offset: 0x00059459
		public string BattleType { get; set; }

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x060030C4 RID: 12484 RVA: 0x0005B262 File Offset: 0x00059462
		// (set) Token: 0x060030C5 RID: 12485 RVA: 0x0005B26A File Offset: 0x0005946A
		public Option<string> ChimeraPartyId { get; set; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x060030C6 RID: 12486 RVA: 0x0005B273 File Offset: 0x00059473
		// (set) Token: 0x060030C7 RID: 12487 RVA: 0x0005B27B File Offset: 0x0005947B
		public string BattleUuid { get; set; }

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060030C8 RID: 12488 RVA: 0x0005B284 File Offset: 0x00059484
		// (set) Token: 0x060030C9 RID: 12489 RVA: 0x0005B28C File Offset: 0x0005948C
		public string CreatedAt { get; set; }

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x060030CA RID: 12490 RVA: 0x0005B295 File Offset: 0x00059495
		// (set) Token: 0x060030CB RID: 12491 RVA: 0x0005B29D File Offset: 0x0005949D
		public uint Version { get; set; }

		// Token: 0x060030CC RID: 12492 RVA: 0x0005B2A6 File Offset: 0x000594A6
		public BattleInfo(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.ChimeraPartyId = new Option<string>(this.Path.GetNested(1U));
		}

		// Token: 0x140001FF RID: 511
		// (add) Token: 0x060030CD RID: 12493 RVA: 0x0005B2D8 File Offset: 0x000594D8
		// (remove) Token: 0x060030CE RID: 12494 RVA: 0x0005B30C File Offset: 0x0005950C
		public static event EventHandler<FieldUpdateEventArgs<string, BattleInfo>> OnBattleTypeUpdate;

		// Token: 0x14000200 RID: 512
		// (add) Token: 0x060030CF RID: 12495 RVA: 0x0005B340 File Offset: 0x00059540
		// (remove) Token: 0x060030D0 RID: 12496 RVA: 0x0005B374 File Offset: 0x00059574
		public static event EventHandler<FieldUpdateEventArgs<Option<string>, BattleInfo>> OnChimeraPartyIdUpdate;

		// Token: 0x14000201 RID: 513
		// (add) Token: 0x060030D1 RID: 12497 RVA: 0x0005B3A8 File Offset: 0x000595A8
		// (remove) Token: 0x060030D2 RID: 12498 RVA: 0x0005B3DC File Offset: 0x000595DC
		public static event EventHandler<FieldUpdateEventArgs<string, BattleInfo>> OnBattleUuidUpdate;

		// Token: 0x14000202 RID: 514
		// (add) Token: 0x060030D3 RID: 12499 RVA: 0x0005B410 File Offset: 0x00059610
		// (remove) Token: 0x060030D4 RID: 12500 RVA: 0x0005B444 File Offset: 0x00059644
		public static event EventHandler<FieldUpdateEventArgs<string, BattleInfo>> OnCreatedAtUpdate;

		// Token: 0x14000203 RID: 515
		// (add) Token: 0x060030D5 RID: 12501 RVA: 0x0005B478 File Offset: 0x00059678
		// (remove) Token: 0x060030D6 RID: 12502 RVA: 0x0005B4AC File Offset: 0x000596AC
		public static event EventHandler<FieldUpdateEventArgs<uint, BattleInfo>> OnVersionUpdate;

		// Token: 0x060030D7 RID: 12503 RVA: 0x0005B4DF File Offset: 0x000596DF
		public static void ClearBattleTypeUpdateHandlers()
		{
			BattleInfo.OnBattleTypeUpdate = null;
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x0005B4E7 File Offset: 0x000596E7
		public static void ClearChimeraPartyIdUpdateHandlers()
		{
			BattleInfo.OnChimeraPartyIdUpdate = null;
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x0005B4EF File Offset: 0x000596EF
		public static void ClearBattleUuidUpdateHandlers()
		{
			BattleInfo.OnBattleUuidUpdate = null;
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x0005B4F7 File Offset: 0x000596F7
		public static void ClearCreatedAtUpdateHandlers()
		{
			BattleInfo.OnCreatedAtUpdate = null;
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x0005B4FF File Offset: 0x000596FF
		public static void ClearVersionUpdateHandlers()
		{
			BattleInfo.OnVersionUpdate = null;
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x0005B507 File Offset: 0x00059707
		public static void ClearUpdateHandlers()
		{
			BattleInfo.OnBattleTypeUpdate = null;
			BattleInfo.OnChimeraPartyIdUpdate = null;
			BattleInfo.OnBattleUuidUpdate = null;
			BattleInfo.OnCreatedAtUpdate = null;
			BattleInfo.OnVersionUpdate = null;
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x0005B527 File Offset: 0x00059727
		public static BattleInfo Deserialize(IReader reader, Path path = null)
		{
			BattleInfo battleInfo = new BattleInfo(path);
			battleInfo.Replace(reader, false);
			return battleInfo;
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x0005B538 File Offset: 0x00059738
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
				return new WireType?(WireType.Varint);
			default:
				return null;
			}
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x0005B58D File Offset: 0x0005978D
		public IState GetNested(uint tag)
		{
			if (tag == 1U)
			{
				return this.ChimeraPartyId;
			}
			return null;
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x0005B59C File Offset: 0x0005979C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.BattleType = this.MaybeNotify<string>(0U, reader.ReadString(), this.BattleType, BattleInfo.OnBattleTypeUpdate, shouldNotify);
				return;
			case 1U:
				this.ChimeraPartyId = this.MaybeNotify<Option<string>>(1U, Option<string>.Deserialize(reader, this.Path.GetNested(1U)), this.ChimeraPartyId, BattleInfo.OnChimeraPartyIdUpdate, shouldNotify);
				return;
			case 2U:
				this.BattleUuid = this.MaybeNotify<string>(2U, reader.ReadString(), this.BattleUuid, BattleInfo.OnBattleUuidUpdate, shouldNotify);
				return;
			case 3U:
				this.CreatedAt = this.MaybeNotify<string>(3U, reader.ReadString(), this.CreatedAt, BattleInfo.OnCreatedAtUpdate, shouldNotify);
				return;
			case 4U:
				this.Version = this.MaybeNotify<uint>(4U, reader.ReadUInt32(), this.Version, BattleInfo.OnVersionUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x0005B680 File Offset: 0x00059880
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, BattleInfo>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, BattleInfo> e = new FieldUpdateEventArgs<TValue, BattleInfo>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
