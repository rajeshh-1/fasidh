using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000442 RID: 1090
	public sealed class SinglePowerCast : IAction, IState
	{
		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x0600346E RID: 13422 RVA: 0x00060659 File Offset: 0x0005E859
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x0600346F RID: 13423 RVA: 0x00060661 File Offset: 0x0005E861
		// (set) Token: 0x06003470 RID: 13424 RVA: 0x00060669 File Offset: 0x0005E869
		public uint TargetIndex { get; set; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06003471 RID: 13425 RVA: 0x00060672 File Offset: 0x0005E872
		// (set) Token: 0x06003472 RID: 13426 RVA: 0x0006067A File Offset: 0x0005E87A
		public Vector<Action> BeforePowerCast { get; set; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06003473 RID: 13427 RVA: 0x00060683 File Offset: 0x0005E883
		// (set) Token: 0x06003474 RID: 13428 RVA: 0x0006068B File Offset: 0x0005E88B
		public bool IsBlocked { get; set; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06003475 RID: 13429 RVA: 0x00060694 File Offset: 0x0005E894
		// (set) Token: 0x06003476 RID: 13430 RVA: 0x0006069C File Offset: 0x0005E89C
		public Vector<Action> PowerCast { get; set; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06003477 RID: 13431 RVA: 0x000606A5 File Offset: 0x0005E8A5
		// (set) Token: 0x06003478 RID: 13432 RVA: 0x000606AD File Offset: 0x0005E8AD
		public Vector<Action> AfterPowerCast { get; set; }

		// Token: 0x06003479 RID: 13433 RVA: 0x000606B8 File Offset: 0x0005E8B8
		public SinglePowerCast(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.BeforePowerCast = new Vector<Action>(this.Path.GetNested(1U), null);
			this.PowerCast = new Vector<Action>(this.Path.GetNested(3U), null);
			this.AfterPowerCast = new Vector<Action>(this.Path.GetNested(4U), null);
		}

		// Token: 0x14000232 RID: 562
		// (add) Token: 0x0600347A RID: 13434 RVA: 0x00060724 File Offset: 0x0005E924
		// (remove) Token: 0x0600347B RID: 13435 RVA: 0x00060758 File Offset: 0x0005E958
		public static event EventHandler<FieldUpdateEventArgs<uint, SinglePowerCast>> OnTargetIndexUpdate;

		// Token: 0x14000233 RID: 563
		// (add) Token: 0x0600347C RID: 13436 RVA: 0x0006078C File Offset: 0x0005E98C
		// (remove) Token: 0x0600347D RID: 13437 RVA: 0x000607C0 File Offset: 0x0005E9C0
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, SinglePowerCast>> OnBeforePowerCastUpdate;

		// Token: 0x14000234 RID: 564
		// (add) Token: 0x0600347E RID: 13438 RVA: 0x000607F4 File Offset: 0x0005E9F4
		// (remove) Token: 0x0600347F RID: 13439 RVA: 0x00060828 File Offset: 0x0005EA28
		public static event EventHandler<FieldUpdateEventArgs<bool, SinglePowerCast>> OnIsBlockedUpdate;

		// Token: 0x14000235 RID: 565
		// (add) Token: 0x06003480 RID: 13440 RVA: 0x0006085C File Offset: 0x0005EA5C
		// (remove) Token: 0x06003481 RID: 13441 RVA: 0x00060890 File Offset: 0x0005EA90
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, SinglePowerCast>> OnPowerCastUpdate;

		// Token: 0x14000236 RID: 566
		// (add) Token: 0x06003482 RID: 13442 RVA: 0x000608C4 File Offset: 0x0005EAC4
		// (remove) Token: 0x06003483 RID: 13443 RVA: 0x000608F8 File Offset: 0x0005EAF8
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, SinglePowerCast>> OnAfterPowerCastUpdate;

		// Token: 0x06003484 RID: 13444 RVA: 0x0006092B File Offset: 0x0005EB2B
		public static void ClearTargetIndexUpdateHandlers()
		{
			SinglePowerCast.OnTargetIndexUpdate = null;
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x00060933 File Offset: 0x0005EB33
		public static void ClearBeforePowerCastUpdateHandlers()
		{
			SinglePowerCast.OnBeforePowerCastUpdate = null;
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x0006093B File Offset: 0x0005EB3B
		public static void ClearIsBlockedUpdateHandlers()
		{
			SinglePowerCast.OnIsBlockedUpdate = null;
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x00060943 File Offset: 0x0005EB43
		public static void ClearPowerCastUpdateHandlers()
		{
			SinglePowerCast.OnPowerCastUpdate = null;
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x0006094B File Offset: 0x0005EB4B
		public static void ClearAfterPowerCastUpdateHandlers()
		{
			SinglePowerCast.OnAfterPowerCastUpdate = null;
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x00060953 File Offset: 0x0005EB53
		public static void ClearUpdateHandlers()
		{
			SinglePowerCast.OnTargetIndexUpdate = null;
			SinglePowerCast.OnBeforePowerCastUpdate = null;
			SinglePowerCast.OnIsBlockedUpdate = null;
			SinglePowerCast.OnPowerCastUpdate = null;
			SinglePowerCast.OnAfterPowerCastUpdate = null;
		}

		// Token: 0x0600348A RID: 13450 RVA: 0x00060973 File Offset: 0x0005EB73
		public static SinglePowerCast Deserialize(IReader reader, Path path = null)
		{
			SinglePowerCast singlePowerCast = new SinglePowerCast(path);
			singlePowerCast.Replace(reader, false);
			return singlePowerCast;
		}

		// Token: 0x0600348B RID: 13451 RVA: 0x00060984 File Offset: 0x0005EB84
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

		// Token: 0x0600348C RID: 13452 RVA: 0x000609D9 File Offset: 0x0005EBD9
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 1U:
				return this.BeforePowerCast;
			case 3U:
				return this.PowerCast;
			case 4U:
				return this.AfterPowerCast;
			}
			return null;
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x00060A0C File Offset: 0x0005EC0C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.TargetIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.TargetIndex, SinglePowerCast.OnTargetIndexUpdate, shouldNotify);
				return;
			case 1U:
				this.BeforePowerCast = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforePowerCast, SinglePowerCast.OnBeforePowerCastUpdate, shouldNotify);
				return;
			case 2U:
				this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, SinglePowerCast.OnIsBlockedUpdate, shouldNotify);
				return;
			case 3U:
				this.PowerCast = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.PowerCast, SinglePowerCast.OnPowerCastUpdate, shouldNotify);
				return;
			case 4U:
				this.AfterPowerCast = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterPowerCast, SinglePowerCast.OnAfterPowerCastUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003491 RID: 13457 RVA: 0x00060B08 File Offset: 0x0005ED08
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, SinglePowerCast>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, SinglePowerCast> e = new FieldUpdateEventArgs<TValue, SinglePowerCast>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
