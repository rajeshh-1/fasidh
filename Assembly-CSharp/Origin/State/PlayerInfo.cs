using System;
using Axie;
using Newtonsoft.Json;
using Steit.Builtins;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020002A1 RID: 673
	public sealed class PlayerInfo : IState
	{
		// Token: 0x06001CE6 RID: 7398 RVA: 0x00044181 File Offset: 0x00042381
		public bool isBot()
		{
			return !this.UserId.isUuid();
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x00044194 File Offset: 0x00042394
		[JsonIgnore]
		public int? teamIdInt
		{
			get
			{
				int value;
				if (int.TryParse(this.TeamId, out value))
				{
					return new int?(value);
				}
				return null;
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x000441C0 File Offset: 0x000423C0
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x000441C8 File Offset: 0x000423C8
		// (set) Token: 0x06001CEA RID: 7402 RVA: 0x000441D0 File Offset: 0x000423D0
		public string Name { get; set; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x000441D9 File Offset: 0x000423D9
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x000441E1 File Offset: 0x000423E1
		public string TeamId { get; set; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x000441EA File Offset: 0x000423EA
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x000441F2 File Offset: 0x000423F2
		public string TeamName { get; set; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x000441FB File Offset: 0x000423FB
		// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x00044203 File Offset: 0x00042403
		public string UserId { get; set; }

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06001CF1 RID: 7409 RVA: 0x0004420C File Offset: 0x0004240C
		// (set) Token: 0x06001CF2 RID: 7410 RVA: 0x00044214 File Offset: 0x00042414
		public Option<string> Rank { get; set; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x0004421D File Offset: 0x0004241D
		// (set) Token: 0x06001CF4 RID: 7412 RVA: 0x00044225 File Offset: 0x00042425
		public Option<byte> Tier { get; set; }

		// Token: 0x06001CF5 RID: 7413 RVA: 0x00044230 File Offset: 0x00042430
		public PlayerInfo(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Rank = new Option<string>(this.Path.GetNested(4U));
			this.Tier = new Option<byte>(this.Path.GetNested(5U));
		}

		// Token: 0x140001B1 RID: 433
		// (add) Token: 0x06001CF6 RID: 7414 RVA: 0x00044284 File Offset: 0x00042484
		// (remove) Token: 0x06001CF7 RID: 7415 RVA: 0x000442B8 File Offset: 0x000424B8
		public static event EventHandler<FieldUpdateEventArgs<string, PlayerInfo>> OnNameUpdate;

		// Token: 0x140001B2 RID: 434
		// (add) Token: 0x06001CF8 RID: 7416 RVA: 0x000442EC File Offset: 0x000424EC
		// (remove) Token: 0x06001CF9 RID: 7417 RVA: 0x00044320 File Offset: 0x00042520
		public static event EventHandler<FieldUpdateEventArgs<string, PlayerInfo>> OnTeamIdUpdate;

		// Token: 0x140001B3 RID: 435
		// (add) Token: 0x06001CFA RID: 7418 RVA: 0x00044354 File Offset: 0x00042554
		// (remove) Token: 0x06001CFB RID: 7419 RVA: 0x00044388 File Offset: 0x00042588
		public static event EventHandler<FieldUpdateEventArgs<string, PlayerInfo>> OnTeamNameUpdate;

		// Token: 0x140001B4 RID: 436
		// (add) Token: 0x06001CFC RID: 7420 RVA: 0x000443BC File Offset: 0x000425BC
		// (remove) Token: 0x06001CFD RID: 7421 RVA: 0x000443F0 File Offset: 0x000425F0
		public static event EventHandler<FieldUpdateEventArgs<string, PlayerInfo>> OnUserIdUpdate;

		// Token: 0x140001B5 RID: 437
		// (add) Token: 0x06001CFE RID: 7422 RVA: 0x00044424 File Offset: 0x00042624
		// (remove) Token: 0x06001CFF RID: 7423 RVA: 0x00044458 File Offset: 0x00042658
		public static event EventHandler<FieldUpdateEventArgs<Option<string>, PlayerInfo>> OnRankUpdate;

		// Token: 0x140001B6 RID: 438
		// (add) Token: 0x06001D00 RID: 7424 RVA: 0x0004448C File Offset: 0x0004268C
		// (remove) Token: 0x06001D01 RID: 7425 RVA: 0x000444C0 File Offset: 0x000426C0
		public static event EventHandler<FieldUpdateEventArgs<Option<byte>, PlayerInfo>> OnTierUpdate;

		// Token: 0x06001D02 RID: 7426 RVA: 0x000444F3 File Offset: 0x000426F3
		public static void ClearNameUpdateHandlers()
		{
			PlayerInfo.OnNameUpdate = null;
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x000444FB File Offset: 0x000426FB
		public static void ClearTeamIdUpdateHandlers()
		{
			PlayerInfo.OnTeamIdUpdate = null;
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x00044503 File Offset: 0x00042703
		public static void ClearTeamNameUpdateHandlers()
		{
			PlayerInfo.OnTeamNameUpdate = null;
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x0004450B File Offset: 0x0004270B
		public static void ClearUserIdUpdateHandlers()
		{
			PlayerInfo.OnUserIdUpdate = null;
		}

		// Token: 0x06001D06 RID: 7430 RVA: 0x00044513 File Offset: 0x00042713
		public static void ClearRankUpdateHandlers()
		{
			PlayerInfo.OnRankUpdate = null;
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x0004451B File Offset: 0x0004271B
		public static void ClearTierUpdateHandlers()
		{
			PlayerInfo.OnTierUpdate = null;
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x00044523 File Offset: 0x00042723
		public static void ClearUpdateHandlers()
		{
			PlayerInfo.OnNameUpdate = null;
			PlayerInfo.OnTeamIdUpdate = null;
			PlayerInfo.OnTeamNameUpdate = null;
			PlayerInfo.OnUserIdUpdate = null;
			PlayerInfo.OnRankUpdate = null;
			PlayerInfo.OnTierUpdate = null;
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x00044549 File Offset: 0x00042749
		public static PlayerInfo Deserialize(IReader reader, Path path = null)
		{
			PlayerInfo playerInfo = new PlayerInfo(path);
			playerInfo.Replace(reader, false);
			return playerInfo;
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x0004455C File Offset: 0x0004275C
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
			default:
				return null;
			}
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x000445BC File Offset: 0x000427BC
		public IState GetNested(uint tag)
		{
			if (tag == 4U)
			{
				return this.Rank;
			}
			if (tag != 5U)
			{
				return null;
			}
			return this.Tier;
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x000445D8 File Offset: 0x000427D8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Name = this.MaybeNotify<string>(0U, reader.ReadString(), this.Name, PlayerInfo.OnNameUpdate, shouldNotify);
				return;
			case 1U:
				this.TeamId = this.MaybeNotify<string>(1U, reader.ReadString(), this.TeamId, PlayerInfo.OnTeamIdUpdate, shouldNotify);
				return;
			case 2U:
				this.TeamName = this.MaybeNotify<string>(2U, reader.ReadString(), this.TeamName, PlayerInfo.OnTeamNameUpdate, shouldNotify);
				return;
			case 3U:
				this.UserId = this.MaybeNotify<string>(3U, reader.ReadString(), this.UserId, PlayerInfo.OnUserIdUpdate, shouldNotify);
				return;
			case 4U:
				this.Rank = this.MaybeNotify<Option<string>>(4U, Option<string>.Deserialize(reader, this.Path.GetNested(4U)), this.Rank, PlayerInfo.OnRankUpdate, shouldNotify);
				return;
			case 5U:
				this.Tier = this.MaybeNotify<Option<byte>>(5U, Option<byte>.Deserialize(reader, this.Path.GetNested(5U)), this.Tier, PlayerInfo.OnTierUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001D0F RID: 7439 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x000446F0 File Offset: 0x000428F0
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, PlayerInfo>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, PlayerInfo> e = new FieldUpdateEventArgs<TValue, PlayerInfo>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x04000C48 RID: 3144
		public int topRank;
	}
}
