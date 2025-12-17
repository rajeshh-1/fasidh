using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000288 RID: 648
	public sealed class FighterSecretState : IState
	{
		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001B6A RID: 7018 RVA: 0x0004140D File Offset: 0x0003F60D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001B6B RID: 7019 RVA: 0x00041415 File Offset: 0x0003F615
		// (set) Token: 0x06001B6C RID: 7020 RVA: 0x0004141D File Offset: 0x0003F61D
		public StateMap<bool> NewCardsInHand { get; set; }

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001B6D RID: 7021 RVA: 0x00041426 File Offset: 0x0003F626
		// (set) Token: 0x06001B6E RID: 7022 RVA: 0x0004142E File Offset: 0x0003F62E
		public uint Shield { get; set; }

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001B6F RID: 7023 RVA: 0x00041437 File Offset: 0x0003F637
		// (set) Token: 0x06001B70 RID: 7024 RVA: 0x0004143F File Offset: 0x0003F63F
		public uint ShieldPreserved { get; set; }

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001B71 RID: 7025 RVA: 0x00041448 File Offset: 0x0003F648
		// (set) Token: 0x06001B72 RID: 7026 RVA: 0x00041450 File Offset: 0x0003F650
		public uint ShieldAmountPreserved { get; set; }

		// Token: 0x06001B73 RID: 7027 RVA: 0x00041459 File Offset: 0x0003F659
		public FighterSecretState(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.NewCardsInHand = new StateMap<bool>(this.Path.GetNested(4U), null);
		}

		// Token: 0x1400019B RID: 411
		// (add) Token: 0x06001B74 RID: 7028 RVA: 0x0004148C File Offset: 0x0003F68C
		// (remove) Token: 0x06001B75 RID: 7029 RVA: 0x000414C0 File Offset: 0x0003F6C0
		public static event EventHandler<FieldUpdateEventArgs<StateMap<bool>, FighterSecretState>> OnNewCardsInHandUpdate;

		// Token: 0x1400019C RID: 412
		// (add) Token: 0x06001B76 RID: 7030 RVA: 0x000414F4 File Offset: 0x0003F6F4
		// (remove) Token: 0x06001B77 RID: 7031 RVA: 0x00041528 File Offset: 0x0003F728
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterSecretState>> OnShieldUpdate;

		// Token: 0x1400019D RID: 413
		// (add) Token: 0x06001B78 RID: 7032 RVA: 0x0004155C File Offset: 0x0003F75C
		// (remove) Token: 0x06001B79 RID: 7033 RVA: 0x00041590 File Offset: 0x0003F790
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterSecretState>> OnShieldPreservedUpdate;

		// Token: 0x1400019E RID: 414
		// (add) Token: 0x06001B7A RID: 7034 RVA: 0x000415C4 File Offset: 0x0003F7C4
		// (remove) Token: 0x06001B7B RID: 7035 RVA: 0x000415F8 File Offset: 0x0003F7F8
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterSecretState>> OnShieldAmountPreservedUpdate;

		// Token: 0x06001B7C RID: 7036 RVA: 0x0004162B File Offset: 0x0003F82B
		public static void ClearNewCardsInHandUpdateHandlers()
		{
			FighterSecretState.OnNewCardsInHandUpdate = null;
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x00041633 File Offset: 0x0003F833
		public static void ClearShieldUpdateHandlers()
		{
			FighterSecretState.OnShieldUpdate = null;
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x0004163B File Offset: 0x0003F83B
		public static void ClearShieldPreservedUpdateHandlers()
		{
			FighterSecretState.OnShieldPreservedUpdate = null;
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x00041643 File Offset: 0x0003F843
		public static void ClearShieldAmountPreservedUpdateHandlers()
		{
			FighterSecretState.OnShieldAmountPreservedUpdate = null;
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x0004164B File Offset: 0x0003F84B
		public static void ClearUpdateHandlers()
		{
			FighterSecretState.OnNewCardsInHandUpdate = null;
			FighterSecretState.OnShieldUpdate = null;
			FighterSecretState.OnShieldPreservedUpdate = null;
			FighterSecretState.OnShieldAmountPreservedUpdate = null;
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x00041665 File Offset: 0x0003F865
		public static FighterSecretState Deserialize(IReader reader, Path path = null)
		{
			FighterSecretState fighterSecretState = new FighterSecretState(path);
			fighterSecretState.Replace(reader, false);
			return fighterSecretState;
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x00041678 File Offset: 0x0003F878
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 1U:
				return new WireType?(WireType.Varint);
			case 2U:
				return new WireType?(WireType.Varint);
			case 3U:
				return new WireType?(WireType.Varint);
			case 4U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x000416C4 File Offset: 0x0003F8C4
		public IState GetNested(uint tag)
		{
			if (tag == 4U)
			{
				return this.NewCardsInHand;
			}
			return null;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000416D4 File Offset: 0x0003F8D4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 1U:
				this.Shield = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.Shield, FighterSecretState.OnShieldUpdate, shouldNotify);
				return;
			case 2U:
				this.ShieldPreserved = this.MaybeNotify<uint>(2U, reader.ReadUInt32(), this.ShieldPreserved, FighterSecretState.OnShieldPreservedUpdate, shouldNotify);
				return;
			case 3U:
				this.ShieldAmountPreserved = this.MaybeNotify<uint>(3U, reader.ReadUInt32(), this.ShieldAmountPreserved, FighterSecretState.OnShieldAmountPreservedUpdate, shouldNotify);
				return;
			case 4U:
				this.NewCardsInHand = this.MaybeNotify<StateMap<bool>>(4U, StateMap<bool>.Deserialize(reader, this.Path.GetNested(4U)), this.NewCardsInHand, FighterSecretState.OnNewCardsInHandUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x00041798 File Offset: 0x0003F998
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterSecretState>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, FighterSecretState> e = new FieldUpdateEventArgs<TValue, FighterSecretState>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x04000BE5 RID: 3045
		[JsonIgnore]
		public BattleState battleState;

		// Token: 0x04000BE6 RID: 3046
		[JsonIgnore]
		public FighterState fighterState;
	}
}
