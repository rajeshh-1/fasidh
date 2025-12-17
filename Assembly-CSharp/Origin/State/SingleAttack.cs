using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000441 RID: 1089
	public sealed class SingleAttack : IAction, IState
	{
		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x0600344A RID: 13386 RVA: 0x00060181 File Offset: 0x0005E381
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x0600344B RID: 13387 RVA: 0x00060189 File Offset: 0x0005E389
		// (set) Token: 0x0600344C RID: 13388 RVA: 0x00060191 File Offset: 0x0005E391
		public uint TargetIndex { get; set; }

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x0600344D RID: 13389 RVA: 0x0006019A File Offset: 0x0005E39A
		// (set) Token: 0x0600344E RID: 13390 RVA: 0x000601A2 File Offset: 0x0005E3A2
		public Vector<Action> BeforeAttack { get; set; }

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x0600344F RID: 13391 RVA: 0x000601AB File Offset: 0x0005E3AB
		// (set) Token: 0x06003450 RID: 13392 RVA: 0x000601B3 File Offset: 0x0005E3B3
		public bool IsBlocked { get; set; }

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06003451 RID: 13393 RVA: 0x000601BC File Offset: 0x0005E3BC
		// (set) Token: 0x06003452 RID: 13394 RVA: 0x000601C4 File Offset: 0x0005E3C4
		public Vector<Hit> Hits { get; set; }

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x000601CD File Offset: 0x0005E3CD
		// (set) Token: 0x06003454 RID: 13396 RVA: 0x000601D5 File Offset: 0x0005E3D5
		public Vector<Action> AfterAttack { get; set; }

		// Token: 0x06003455 RID: 13397 RVA: 0x000601E0 File Offset: 0x0005E3E0
		public SingleAttack(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.BeforeAttack = new Vector<Action>(this.Path.GetNested(1U), null);
			this.Hits = new Vector<Hit>(this.Path.GetNested(3U), null);
			this.AfterAttack = new Vector<Action>(this.Path.GetNested(4U), null);
		}

		// Token: 0x1400022D RID: 557
		// (add) Token: 0x06003456 RID: 13398 RVA: 0x0006024C File Offset: 0x0005E44C
		// (remove) Token: 0x06003457 RID: 13399 RVA: 0x00060280 File Offset: 0x0005E480
		public static event EventHandler<FieldUpdateEventArgs<uint, SingleAttack>> OnTargetIndexUpdate;

		// Token: 0x1400022E RID: 558
		// (add) Token: 0x06003458 RID: 13400 RVA: 0x000602B4 File Offset: 0x0005E4B4
		// (remove) Token: 0x06003459 RID: 13401 RVA: 0x000602E8 File Offset: 0x0005E4E8
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, SingleAttack>> OnBeforeAttackUpdate;

		// Token: 0x1400022F RID: 559
		// (add) Token: 0x0600345A RID: 13402 RVA: 0x0006031C File Offset: 0x0005E51C
		// (remove) Token: 0x0600345B RID: 13403 RVA: 0x00060350 File Offset: 0x0005E550
		public static event EventHandler<FieldUpdateEventArgs<bool, SingleAttack>> OnIsBlockedUpdate;

		// Token: 0x14000230 RID: 560
		// (add) Token: 0x0600345C RID: 13404 RVA: 0x00060384 File Offset: 0x0005E584
		// (remove) Token: 0x0600345D RID: 13405 RVA: 0x000603B8 File Offset: 0x0005E5B8
		public static event EventHandler<FieldUpdateEventArgs<Vector<Hit>, SingleAttack>> OnHitsUpdate;

		// Token: 0x14000231 RID: 561
		// (add) Token: 0x0600345E RID: 13406 RVA: 0x000603EC File Offset: 0x0005E5EC
		// (remove) Token: 0x0600345F RID: 13407 RVA: 0x00060420 File Offset: 0x0005E620
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, SingleAttack>> OnAfterAttackUpdate;

		// Token: 0x06003460 RID: 13408 RVA: 0x00060453 File Offset: 0x0005E653
		public static void ClearTargetIndexUpdateHandlers()
		{
			SingleAttack.OnTargetIndexUpdate = null;
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x0006045B File Offset: 0x0005E65B
		public static void ClearBeforeAttackUpdateHandlers()
		{
			SingleAttack.OnBeforeAttackUpdate = null;
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x00060463 File Offset: 0x0005E663
		public static void ClearIsBlockedUpdateHandlers()
		{
			SingleAttack.OnIsBlockedUpdate = null;
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x0006046B File Offset: 0x0005E66B
		public static void ClearHitsUpdateHandlers()
		{
			SingleAttack.OnHitsUpdate = null;
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x00060473 File Offset: 0x0005E673
		public static void ClearAfterAttackUpdateHandlers()
		{
			SingleAttack.OnAfterAttackUpdate = null;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x0006047B File Offset: 0x0005E67B
		public static void ClearUpdateHandlers()
		{
			SingleAttack.OnTargetIndexUpdate = null;
			SingleAttack.OnBeforeAttackUpdate = null;
			SingleAttack.OnIsBlockedUpdate = null;
			SingleAttack.OnHitsUpdate = null;
			SingleAttack.OnAfterAttackUpdate = null;
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x0006049B File Offset: 0x0005E69B
		public static SingleAttack Deserialize(IReader reader, Path path = null)
		{
			SingleAttack singleAttack = new SingleAttack(path);
			singleAttack.Replace(reader, false);
			return singleAttack;
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x000604AC File Offset: 0x0005E6AC
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Varint);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Varint);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x00060501 File Offset: 0x0005E701
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 1U:
				return this.BeforeAttack;
			case 3U:
				return this.Hits;
			case 4U:
				return this.AfterAttack;
			}
			return null;
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x00060534 File Offset: 0x0005E734
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.TargetIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.TargetIndex, SingleAttack.OnTargetIndexUpdate, shouldNotify);
				return;
			case 1U:
				this.BeforeAttack = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeAttack, SingleAttack.OnBeforeAttackUpdate, shouldNotify);
				return;
			case 2U:
				this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, SingleAttack.OnIsBlockedUpdate, shouldNotify);
				return;
			case 3U:
				this.Hits = this.MaybeNotify<Vector<Hit>>(3U, Vector<Hit>.Deserialize(reader, this.Path.GetNested(3U)), this.Hits, SingleAttack.OnHitsUpdate, shouldNotify);
				return;
			case 4U:
				this.AfterAttack = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterAttack, SingleAttack.OnAfterAttackUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x00060630 File Offset: 0x0005E830
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, SingleAttack>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, SingleAttack> e = new FieldUpdateEventArgs<TValue, SingleAttack>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
