using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200040D RID: 1037
	public sealed class BattleSecretState : IState
	{
		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x060030E5 RID: 12517 RVA: 0x0005B6A9 File Offset: 0x000598A9
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060030E6 RID: 12518 RVA: 0x0005B6B1 File Offset: 0x000598B1
		// (set) Token: 0x060030E7 RID: 12519 RVA: 0x0005B6B9 File Offset: 0x000598B9
		public StateMap<StateMap<bool>> CardPlayUsage { get; set; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x060030E8 RID: 12520 RVA: 0x0005B6C2 File Offset: 0x000598C2
		// (set) Token: 0x060030E9 RID: 12521 RVA: 0x0005B6CA File Offset: 0x000598CA
		public StateMap<uint> LastCardPlayIds { get; set; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x060030EA RID: 12522 RVA: 0x0005B6D3 File Offset: 0x000598D3
		// (set) Token: 0x060030EB RID: 12523 RVA: 0x0005B6DB File Offset: 0x000598DB
		public StateMap<uint> LastCardSpentEnergies { get; set; }

		// Token: 0x060030EC RID: 12524 RVA: 0x0005B6E4 File Offset: 0x000598E4
		public BattleSecretState(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.CardPlayUsage = new StateMap<StateMap<bool>>(this.Path.GetNested(0U), null);
			this.LastCardPlayIds = new StateMap<uint>(this.Path.GetNested(1U), null);
			this.LastCardSpentEnergies = new StateMap<uint>(this.Path.GetNested(2U), null);
		}

		// Token: 0x14000204 RID: 516
		// (add) Token: 0x060030ED RID: 12525 RVA: 0x0005B750 File Offset: 0x00059950
		// (remove) Token: 0x060030EE RID: 12526 RVA: 0x0005B784 File Offset: 0x00059984
		public static event EventHandler<FieldUpdateEventArgs<StateMap<StateMap<bool>>, BattleSecretState>> OnCardPlayUsageUpdate;

		// Token: 0x14000205 RID: 517
		// (add) Token: 0x060030EF RID: 12527 RVA: 0x0005B7B8 File Offset: 0x000599B8
		// (remove) Token: 0x060030F0 RID: 12528 RVA: 0x0005B7EC File Offset: 0x000599EC
		public static event EventHandler<FieldUpdateEventArgs<StateMap<uint>, BattleSecretState>> OnLastCardPlayIdsUpdate;

		// Token: 0x14000206 RID: 518
		// (add) Token: 0x060030F1 RID: 12529 RVA: 0x0005B820 File Offset: 0x00059A20
		// (remove) Token: 0x060030F2 RID: 12530 RVA: 0x0005B854 File Offset: 0x00059A54
		public static event EventHandler<FieldUpdateEventArgs<StateMap<uint>, BattleSecretState>> OnLastCardSpentEnergiesUpdate;

		// Token: 0x060030F3 RID: 12531 RVA: 0x0005B887 File Offset: 0x00059A87
		public static void ClearCardPlayUsageUpdateHandlers()
		{
			BattleSecretState.OnCardPlayUsageUpdate = null;
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x0005B88F File Offset: 0x00059A8F
		public static void ClearLastCardPlayIdsUpdateHandlers()
		{
			BattleSecretState.OnLastCardPlayIdsUpdate = null;
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x0005B897 File Offset: 0x00059A97
		public static void ClearLastCardSpentEnergiesUpdateHandlers()
		{
			BattleSecretState.OnLastCardSpentEnergiesUpdate = null;
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x0005B89F File Offset: 0x00059A9F
		public static void ClearUpdateHandlers()
		{
			BattleSecretState.OnCardPlayUsageUpdate = null;
			BattleSecretState.OnLastCardPlayIdsUpdate = null;
			BattleSecretState.OnLastCardSpentEnergiesUpdate = null;
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x0005B8B3 File Offset: 0x00059AB3
		public static BattleSecretState Deserialize(IReader reader, Path path = null)
		{
			BattleSecretState battleSecretState = new BattleSecretState(path);
			battleSecretState.Replace(reader, false);
			return battleSecretState;
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x0005B8C4 File Offset: 0x00059AC4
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

		// Token: 0x060030F9 RID: 12537 RVA: 0x0005B903 File Offset: 0x00059B03
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return this.CardPlayUsage;
			case 1U:
				return this.LastCardPlayIds;
			case 2U:
				return this.LastCardSpentEnergies;
			default:
				return null;
			}
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x0005B930 File Offset: 0x00059B30
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.CardPlayUsage = this.MaybeNotify<StateMap<StateMap<bool>>>(0U, StateMap<StateMap<bool>>.Deserialize(reader, this.Path.GetNested(0U)), this.CardPlayUsage, BattleSecretState.OnCardPlayUsageUpdate, shouldNotify);
				return;
			case 1U:
				this.LastCardPlayIds = this.MaybeNotify<StateMap<uint>>(1U, StateMap<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.LastCardPlayIds, BattleSecretState.OnLastCardPlayIdsUpdate, shouldNotify);
				return;
			case 2U:
				this.LastCardSpentEnergies = this.MaybeNotify<StateMap<uint>>(2U, StateMap<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.LastCardSpentEnergies, BattleSecretState.OnLastCardSpentEnergiesUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x0005B9E4 File Offset: 0x00059BE4
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, BattleSecretState>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, BattleSecretState> e = new FieldUpdateEventArgs<TValue, BattleSecretState>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
