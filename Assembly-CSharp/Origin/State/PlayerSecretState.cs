using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020002A2 RID: 674
	public sealed class PlayerSecretState : IState
	{
		// Token: 0x06001D11 RID: 7441 RVA: 0x0004471C File Offset: 0x0004291C
		public List<CardState> GetCardsInHand()
		{
			List<uint> list = new List<uint>();
			list.AddRange(this.NewCardsInHand.Keys);
			foreach (KeyValuePair<uint, FighterSecretState> keyValuePair in this.FighterSecrets)
			{
				list.AddRange(keyValuePair.Value.NewCardsInHand.Keys);
			}
			return this.battleState.GetCards(list);
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x000447A4 File Offset: 0x000429A4
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001D13 RID: 7443 RVA: 0x000447AC File Offset: 0x000429AC
		// (set) Token: 0x06001D14 RID: 7444 RVA: 0x000447B4 File Offset: 0x000429B4
		public StateMap<FighterSecretState> FighterSecrets { get; set; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x000447BD File Offset: 0x000429BD
		// (set) Token: 0x06001D16 RID: 7446 RVA: 0x000447C5 File Offset: 0x000429C5
		public StateMap<bool> NewDrawPile { get; set; }

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x000447CE File Offset: 0x000429CE
		// (set) Token: 0x06001D18 RID: 7448 RVA: 0x000447D6 File Offset: 0x000429D6
		public StateMap<bool> NewCardsInHand { get; set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x000447DF File Offset: 0x000429DF
		// (set) Token: 0x06001D1A RID: 7450 RVA: 0x000447E7 File Offset: 0x000429E7
		public StateMap<bool> NewDiscardPile { get; set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x000447F0 File Offset: 0x000429F0
		// (set) Token: 0x06001D1C RID: 7452 RVA: 0x000447F8 File Offset: 0x000429F8
		public StateMap<bool> NewBanishPile { get; set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x00044801 File Offset: 0x00042A01
		// (set) Token: 0x06001D1E RID: 7454 RVA: 0x00044809 File Offset: 0x00042A09
		public StateList<StatusState> Statuses { get; set; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06001D1F RID: 7455 RVA: 0x00044812 File Offset: 0x00042A12
		// (set) Token: 0x06001D20 RID: 7456 RVA: 0x0004481A File Offset: 0x00042A1A
		public uint CardPreserved { get; set; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x00044823 File Offset: 0x00042A23
		// (set) Token: 0x06001D22 RID: 7458 RVA: 0x0004482B File Offset: 0x00042A2B
		public StateMap<bool> NewRemovalPile { get; set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x00044834 File Offset: 0x00042A34
		// (set) Token: 0x06001D24 RID: 7460 RVA: 0x0004483C File Offset: 0x00042A3C
		public Maybe<TargetHint> TargetHint { get; set; }

		// Token: 0x06001D25 RID: 7461 RVA: 0x00044848 File Offset: 0x00042A48
		public PlayerSecretState(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.FighterSecrets = new StateMap<FighterSecretState>(this.Path.GetNested(0U), null);
			this.NewDrawPile = new StateMap<bool>(this.Path.GetNested(9U), null);
			this.NewCardsInHand = new StateMap<bool>(this.Path.GetNested(10U), null);
			this.NewDiscardPile = new StateMap<bool>(this.Path.GetNested(11U), null);
			this.NewBanishPile = new StateMap<bool>(this.Path.GetNested(12U), null);
			this.Statuses = new StateList<StatusState>(this.Path.GetNested(5U), null);
			this.NewRemovalPile = new StateMap<bool>(this.Path.GetNested(13U), null);
			this.TargetHint = new Maybe<TargetHint>(this.Path.GetNested(8U));
		}

		// Token: 0x140001B7 RID: 439
		// (add) Token: 0x06001D26 RID: 7462 RVA: 0x00044930 File Offset: 0x00042B30
		// (remove) Token: 0x06001D27 RID: 7463 RVA: 0x00044964 File Offset: 0x00042B64
		public static event EventHandler<FieldUpdateEventArgs<StateMap<FighterSecretState>, PlayerSecretState>> OnFighterSecretsUpdate;

		// Token: 0x140001B8 RID: 440
		// (add) Token: 0x06001D28 RID: 7464 RVA: 0x00044998 File Offset: 0x00042B98
		// (remove) Token: 0x06001D29 RID: 7465 RVA: 0x000449CC File Offset: 0x00042BCC
		public static event EventHandler<FieldUpdateEventArgs<StateMap<bool>, PlayerSecretState>> OnNewDrawPileUpdate;

		// Token: 0x140001B9 RID: 441
		// (add) Token: 0x06001D2A RID: 7466 RVA: 0x00044A00 File Offset: 0x00042C00
		// (remove) Token: 0x06001D2B RID: 7467 RVA: 0x00044A34 File Offset: 0x00042C34
		public static event EventHandler<FieldUpdateEventArgs<StateMap<bool>, PlayerSecretState>> OnNewCardsInHandUpdate;

		// Token: 0x140001BA RID: 442
		// (add) Token: 0x06001D2C RID: 7468 RVA: 0x00044A68 File Offset: 0x00042C68
		// (remove) Token: 0x06001D2D RID: 7469 RVA: 0x00044A9C File Offset: 0x00042C9C
		public static event EventHandler<FieldUpdateEventArgs<StateMap<bool>, PlayerSecretState>> OnNewDiscardPileUpdate;

		// Token: 0x140001BB RID: 443
		// (add) Token: 0x06001D2E RID: 7470 RVA: 0x00044AD0 File Offset: 0x00042CD0
		// (remove) Token: 0x06001D2F RID: 7471 RVA: 0x00044B04 File Offset: 0x00042D04
		public static event EventHandler<FieldUpdateEventArgs<StateMap<bool>, PlayerSecretState>> OnNewBanishPileUpdate;

		// Token: 0x140001BC RID: 444
		// (add) Token: 0x06001D30 RID: 7472 RVA: 0x00044B38 File Offset: 0x00042D38
		// (remove) Token: 0x06001D31 RID: 7473 RVA: 0x00044B6C File Offset: 0x00042D6C
		public static event EventHandler<FieldUpdateEventArgs<StateList<StatusState>, PlayerSecretState>> OnStatusesUpdate;

		// Token: 0x140001BD RID: 445
		// (add) Token: 0x06001D32 RID: 7474 RVA: 0x00044BA0 File Offset: 0x00042DA0
		// (remove) Token: 0x06001D33 RID: 7475 RVA: 0x00044BD4 File Offset: 0x00042DD4
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerSecretState>> OnCardPreservedUpdate;

		// Token: 0x140001BE RID: 446
		// (add) Token: 0x06001D34 RID: 7476 RVA: 0x00044C08 File Offset: 0x00042E08
		// (remove) Token: 0x06001D35 RID: 7477 RVA: 0x00044C3C File Offset: 0x00042E3C
		public static event EventHandler<FieldUpdateEventArgs<StateMap<bool>, PlayerSecretState>> OnNewRemovalPileUpdate;

		// Token: 0x140001BF RID: 447
		// (add) Token: 0x06001D36 RID: 7478 RVA: 0x00044C70 File Offset: 0x00042E70
		// (remove) Token: 0x06001D37 RID: 7479 RVA: 0x00044CA4 File Offset: 0x00042EA4
		public static event EventHandler<FieldUpdateEventArgs<Maybe<TargetHint>, PlayerSecretState>> OnTargetHintUpdate;

		// Token: 0x06001D38 RID: 7480 RVA: 0x00044CD7 File Offset: 0x00042ED7
		public static void ClearFighterSecretsUpdateHandlers()
		{
			PlayerSecretState.OnFighterSecretsUpdate = null;
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x00044CDF File Offset: 0x00042EDF
		public static void ClearNewDrawPileUpdateHandlers()
		{
			PlayerSecretState.OnNewDrawPileUpdate = null;
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00044CE7 File Offset: 0x00042EE7
		public static void ClearNewCardsInHandUpdateHandlers()
		{
			PlayerSecretState.OnNewCardsInHandUpdate = null;
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x00044CEF File Offset: 0x00042EEF
		public static void ClearNewDiscardPileUpdateHandlers()
		{
			PlayerSecretState.OnNewDiscardPileUpdate = null;
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x00044CF7 File Offset: 0x00042EF7
		public static void ClearNewBanishPileUpdateHandlers()
		{
			PlayerSecretState.OnNewBanishPileUpdate = null;
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00044CFF File Offset: 0x00042EFF
		public static void ClearStatusesUpdateHandlers()
		{
			PlayerSecretState.OnStatusesUpdate = null;
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00044D07 File Offset: 0x00042F07
		public static void ClearCardPreservedUpdateHandlers()
		{
			PlayerSecretState.OnCardPreservedUpdate = null;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x00044D0F File Offset: 0x00042F0F
		public static void ClearNewRemovalPileUpdateHandlers()
		{
			PlayerSecretState.OnNewRemovalPileUpdate = null;
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x00044D17 File Offset: 0x00042F17
		public static void ClearTargetHintUpdateHandlers()
		{
			PlayerSecretState.OnTargetHintUpdate = null;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x00044D1F File Offset: 0x00042F1F
		public static void ClearUpdateHandlers()
		{
			PlayerSecretState.OnFighterSecretsUpdate = null;
			PlayerSecretState.OnNewDrawPileUpdate = null;
			PlayerSecretState.OnNewCardsInHandUpdate = null;
			PlayerSecretState.OnNewDiscardPileUpdate = null;
			PlayerSecretState.OnNewBanishPileUpdate = null;
			PlayerSecretState.OnStatusesUpdate = null;
			PlayerSecretState.OnCardPreservedUpdate = null;
			PlayerSecretState.OnNewRemovalPileUpdate = null;
			PlayerSecretState.OnTargetHintUpdate = null;
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x00044D57 File Offset: 0x00042F57
		public static PlayerSecretState Deserialize(IReader reader, Path path = null)
		{
			PlayerSecretState playerSecretState = new PlayerSecretState(path);
			playerSecretState.Replace(reader, false);
			return playerSecretState;
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x00044D68 File Offset: 0x00042F68
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			case 6U:
				return new WireType?(WireType.Varint);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 11U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			case 13U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x00044E00 File Offset: 0x00043000
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return this.FighterSecrets;
			case 5U:
				return this.Statuses;
			case 8U:
				return this.TargetHint;
			case 9U:
				return this.NewDrawPile;
			case 10U:
				return this.NewCardsInHand;
			case 11U:
				return this.NewDiscardPile;
			case 12U:
				return this.NewBanishPile;
			case 13U:
				return this.NewRemovalPile;
			}
			return null;
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x00044E88 File Offset: 0x00043088
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.FighterSecrets = this.MaybeNotify<StateMap<FighterSecretState>>(0U, StateMap<FighterSecretState>.Deserialize(reader, this.Path.GetNested(0U)), this.FighterSecrets, PlayerSecretState.OnFighterSecretsUpdate, shouldNotify);
				return;
			case 5U:
				this.Statuses = this.MaybeNotify<StateList<StatusState>>(5U, StateList<StatusState>.Deserialize(reader, this.Path.GetNested(5U)), this.Statuses, PlayerSecretState.OnStatusesUpdate, shouldNotify);
				return;
			case 6U:
				this.CardPreserved = this.MaybeNotify<uint>(6U, reader.ReadUInt32(), this.CardPreserved, PlayerSecretState.OnCardPreservedUpdate, shouldNotify);
				return;
			case 8U:
				this.TargetHint = this.MaybeNotify<Maybe<TargetHint>>(8U, Maybe<Origin.State.TargetHint>.Deserialize(reader, this.Path.GetNested(8U)), this.TargetHint, PlayerSecretState.OnTargetHintUpdate, shouldNotify);
				return;
			case 9U:
				this.NewDrawPile = this.MaybeNotify<StateMap<bool>>(9U, StateMap<bool>.Deserialize(reader, this.Path.GetNested(9U)), this.NewDrawPile, PlayerSecretState.OnNewDrawPileUpdate, shouldNotify);
				return;
			case 10U:
				this.NewCardsInHand = this.MaybeNotify<StateMap<bool>>(10U, StateMap<bool>.Deserialize(reader, this.Path.GetNested(10U)), this.NewCardsInHand, PlayerSecretState.OnNewCardsInHandUpdate, shouldNotify);
				return;
			case 11U:
				this.NewDiscardPile = this.MaybeNotify<StateMap<bool>>(11U, StateMap<bool>.Deserialize(reader, this.Path.GetNested(11U)), this.NewDiscardPile, PlayerSecretState.OnNewDiscardPileUpdate, shouldNotify);
				return;
			case 12U:
				this.NewBanishPile = this.MaybeNotify<StateMap<bool>>(12U, StateMap<bool>.Deserialize(reader, this.Path.GetNested(12U)), this.NewBanishPile, PlayerSecretState.OnNewBanishPileUpdate, shouldNotify);
				return;
			case 13U:
				this.NewRemovalPile = this.MaybeNotify<StateMap<bool>>(13U, StateMap<bool>.Deserialize(reader, this.Path.GetNested(13U)), this.NewRemovalPile, PlayerSecretState.OnNewRemovalPileUpdate, shouldNotify);
				return;
			}
			reader.SkipField(wireType);
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x00045074 File Offset: 0x00043274
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, PlayerSecretState>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, PlayerSecretState> e = new FieldUpdateEventArgs<TValue, PlayerSecretState>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x04000C56 RID: 3158
		[JsonIgnore]
		public BattleState battleState;

		// Token: 0x04000C57 RID: 3159
		[JsonIgnore]
		public PlayerState playerState;
	}
}
