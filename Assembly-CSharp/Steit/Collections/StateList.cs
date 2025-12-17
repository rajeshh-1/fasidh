using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;
using UnityEngine;

namespace Steit.Collections
{
	// Token: 0x020001E8 RID: 488
	public class StateList<T> : List<T>, IState
	{
		// Token: 0x06000C2B RID: 3115 RVA: 0x00022EC7 File Offset: 0x000210C7
		public StateList(Path path = null, IList<T> items = null) : base(items ?? new List<T>())
		{
			StateFactory.ValidateType(typeof(T));
			this.Path = (path ?? Path.Root);
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x00022EF8 File Offset: 0x000210F8
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x06000C2D RID: 3117 RVA: 0x00022F00 File Offset: 0x00021100
		public WireType? GetWireType(uint tag)
		{
			return new WireType?(StateFactory.IsStateType(typeof(T)) ? WireType.Sized : WireType.Varint);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00022F1C File Offset: 0x0002111C
		public IState GetNested(uint tag)
		{
			if ((ulong)tag >= (ulong)((long)base.Count))
			{
				Debug.LogError(string.Format("StateList<{0}>: Invalid index {1}, count {2}", typeof(T), tag, base.Count));
			}
			if ((ulong)tag >= (ulong)((long)base.Count))
			{
				return null;
			}
			return base[(int)tag] as IState;
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00022F7C File Offset: 0x0002117C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if ((ulong)tag >= (ulong)((long)base.Count))
			{
				throw new IndexOutOfRangeException();
			}
			T t = StateFactory.Deserialize<T>(reader, this.Path, tag);
			T oldValue = base[(int)tag];
			if (shouldNotify)
			{
				FieldUpdateEventArgs<T, StateList<T>> e = new FieldUpdateEventArgs<T, StateList<T>>(tag, t, oldValue, this);
				EventHandler<FieldUpdateEventArgs<T, StateList<T>>> onUpdate = this.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			base[(int)tag] = t;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00022FDC File Offset: 0x000211DC
		public void ReplayListPush(IReader reader)
		{
			uint count = (uint)base.Count;
			T item = StateFactory.Deserialize<T>(reader, this.Path, count);
			ListPushEventArgs<T, StateList<T>> e = new ListPushEventArgs<T, StateList<T>>(count, item, this);
			EventHandler<ListPushEventArgs<T, StateList<T>>> onPush = this.OnPush;
			if (onPush != null)
			{
				onPush(this, e);
			}
			base.Add(item);
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00023024 File Offset: 0x00021224
		public void ReplayListPop()
		{
			if (base.Count <= 0)
			{
				throw new InvalidOperationException("Cannot pop from an empty `StateList`.");
			}
			uint num = (uint)(base.Count - 1);
			ListPopEventArgs<T, StateList<T>> e = new ListPopEventArgs<T, StateList<T>>(num, base[(int)num], this);
			EventHandler<ListPopEventArgs<T, StateList<T>>> onPop = this.OnPop;
			if (onPop != null)
			{
				onPop(this, e);
			}
			base.RemoveAt((int)num);
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000C33 RID: 3123 RVA: 0x00023078 File Offset: 0x00021278
		// (remove) Token: 0x06000C34 RID: 3124 RVA: 0x000230B0 File Offset: 0x000212B0
		public event EventHandler<FieldUpdateEventArgs<T, StateList<T>>> OnUpdate;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000C35 RID: 3125 RVA: 0x000230E8 File Offset: 0x000212E8
		// (remove) Token: 0x06000C36 RID: 3126 RVA: 0x00023120 File Offset: 0x00021320
		public event EventHandler<ListPushEventArgs<T, StateList<T>>> OnPush;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000C37 RID: 3127 RVA: 0x00023158 File Offset: 0x00021358
		// (remove) Token: 0x06000C38 RID: 3128 RVA: 0x00023190 File Offset: 0x00021390
		public event EventHandler<ListPopEventArgs<T, StateList<T>>> OnPop;

		// Token: 0x06000C39 RID: 3129 RVA: 0x000231C5 File Offset: 0x000213C5
		public void ClearUpdateHandlers()
		{
			this.OnUpdate = null;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x000231CE File Offset: 0x000213CE
		public void ClearPushHandlers()
		{
			this.OnPush = null;
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x000231D7 File Offset: 0x000213D7
		public void ClearPopHandlers()
		{
			this.OnPop = null;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x000231E0 File Offset: 0x000213E0
		public static StateList<T> Deserialize(IReader reader, Path path = null)
		{
			path = (path ?? Path.Root);
			List<T> list = new List<T>();
			uint num = 0U;
			while (!reader.EndOfStream())
			{
				list.Add(reader.ReadValue(path, num++));
			}
			return new StateList<T>(path, list);
		}
	}
}
