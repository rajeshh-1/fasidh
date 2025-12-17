using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000443 RID: 1091
	public sealed class SingleSkillCast : IAction, IState
	{
		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x00060B31 File Offset: 0x0005ED31
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06003493 RID: 13459 RVA: 0x00060B39 File Offset: 0x0005ED39
		// (set) Token: 0x06003494 RID: 13460 RVA: 0x00060B41 File Offset: 0x0005ED41
		public uint TargetIndex { get; set; }

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06003495 RID: 13461 RVA: 0x00060B4A File Offset: 0x0005ED4A
		// (set) Token: 0x06003496 RID: 13462 RVA: 0x00060B52 File Offset: 0x0005ED52
		public Vector<Action> BeforeSkillCast { get; set; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06003497 RID: 13463 RVA: 0x00060B5B File Offset: 0x0005ED5B
		// (set) Token: 0x06003498 RID: 13464 RVA: 0x00060B63 File Offset: 0x0005ED63
		public bool IsBlocked { get; set; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06003499 RID: 13465 RVA: 0x00060B6C File Offset: 0x0005ED6C
		// (set) Token: 0x0600349A RID: 13466 RVA: 0x00060B74 File Offset: 0x0005ED74
		public Vector<Action> SkillCast { get; set; }

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x00060B7D File Offset: 0x0005ED7D
		// (set) Token: 0x0600349C RID: 13468 RVA: 0x00060B85 File Offset: 0x0005ED85
		public Vector<Action> AfterSkillCast { get; set; }

		// Token: 0x0600349D RID: 13469 RVA: 0x00060B90 File Offset: 0x0005ED90
		public SingleSkillCast(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.BeforeSkillCast = new Vector<Action>(this.Path.GetNested(1U), null);
			this.SkillCast = new Vector<Action>(this.Path.GetNested(3U), null);
			this.AfterSkillCast = new Vector<Action>(this.Path.GetNested(4U), null);
		}

		// Token: 0x14000237 RID: 567
		// (add) Token: 0x0600349E RID: 13470 RVA: 0x00060BFC File Offset: 0x0005EDFC
		// (remove) Token: 0x0600349F RID: 13471 RVA: 0x00060C30 File Offset: 0x0005EE30
		public static event EventHandler<FieldUpdateEventArgs<uint, SingleSkillCast>> OnTargetIndexUpdate;

		// Token: 0x14000238 RID: 568
		// (add) Token: 0x060034A0 RID: 13472 RVA: 0x00060C64 File Offset: 0x0005EE64
		// (remove) Token: 0x060034A1 RID: 13473 RVA: 0x00060C98 File Offset: 0x0005EE98
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, SingleSkillCast>> OnBeforeSkillCastUpdate;

		// Token: 0x14000239 RID: 569
		// (add) Token: 0x060034A2 RID: 13474 RVA: 0x00060CCC File Offset: 0x0005EECC
		// (remove) Token: 0x060034A3 RID: 13475 RVA: 0x00060D00 File Offset: 0x0005EF00
		public static event EventHandler<FieldUpdateEventArgs<bool, SingleSkillCast>> OnIsBlockedUpdate;

		// Token: 0x1400023A RID: 570
		// (add) Token: 0x060034A4 RID: 13476 RVA: 0x00060D34 File Offset: 0x0005EF34
		// (remove) Token: 0x060034A5 RID: 13477 RVA: 0x00060D68 File Offset: 0x0005EF68
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, SingleSkillCast>> OnSkillCastUpdate;

		// Token: 0x1400023B RID: 571
		// (add) Token: 0x060034A6 RID: 13478 RVA: 0x00060D9C File Offset: 0x0005EF9C
		// (remove) Token: 0x060034A7 RID: 13479 RVA: 0x00060DD0 File Offset: 0x0005EFD0
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, SingleSkillCast>> OnAfterSkillCastUpdate;

		// Token: 0x060034A8 RID: 13480 RVA: 0x00060E03 File Offset: 0x0005F003
		public static void ClearTargetIndexUpdateHandlers()
		{
			SingleSkillCast.OnTargetIndexUpdate = null;
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x00060E0B File Offset: 0x0005F00B
		public static void ClearBeforeSkillCastUpdateHandlers()
		{
			SingleSkillCast.OnBeforeSkillCastUpdate = null;
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x00060E13 File Offset: 0x0005F013
		public static void ClearIsBlockedUpdateHandlers()
		{
			SingleSkillCast.OnIsBlockedUpdate = null;
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x00060E1B File Offset: 0x0005F01B
		public static void ClearSkillCastUpdateHandlers()
		{
			SingleSkillCast.OnSkillCastUpdate = null;
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x00060E23 File Offset: 0x0005F023
		public static void ClearAfterSkillCastUpdateHandlers()
		{
			SingleSkillCast.OnAfterSkillCastUpdate = null;
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x00060E2B File Offset: 0x0005F02B
		public static void ClearUpdateHandlers()
		{
			SingleSkillCast.OnTargetIndexUpdate = null;
			SingleSkillCast.OnBeforeSkillCastUpdate = null;
			SingleSkillCast.OnIsBlockedUpdate = null;
			SingleSkillCast.OnSkillCastUpdate = null;
			SingleSkillCast.OnAfterSkillCastUpdate = null;
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x00060E4B File Offset: 0x0005F04B
		public static SingleSkillCast Deserialize(IReader reader, Path path = null)
		{
			SingleSkillCast singleSkillCast = new SingleSkillCast(path);
			singleSkillCast.Replace(reader, false);
			return singleSkillCast;
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x00060E5C File Offset: 0x0005F05C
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

		// Token: 0x060034B0 RID: 13488 RVA: 0x00060EB1 File Offset: 0x0005F0B1
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 1U:
				return this.BeforeSkillCast;
			case 3U:
				return this.SkillCast;
			case 4U:
				return this.AfterSkillCast;
			}
			return null;
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x00060EE4 File Offset: 0x0005F0E4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.TargetIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.TargetIndex, SingleSkillCast.OnTargetIndexUpdate, shouldNotify);
				return;
			case 1U:
				this.BeforeSkillCast = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.BeforeSkillCast, SingleSkillCast.OnBeforeSkillCastUpdate, shouldNotify);
				return;
			case 2U:
				this.IsBlocked = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.IsBlocked, SingleSkillCast.OnIsBlockedUpdate, shouldNotify);
				return;
			case 3U:
				this.SkillCast = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.SkillCast, SingleSkillCast.OnSkillCastUpdate, shouldNotify);
				return;
			case 4U:
				this.AfterSkillCast = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterSkillCast, SingleSkillCast.OnAfterSkillCastUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x00060FE0 File Offset: 0x0005F1E0
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, SingleSkillCast>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, SingleSkillCast> e = new FieldUpdateEventArgs<TValue, SingleSkillCast>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
