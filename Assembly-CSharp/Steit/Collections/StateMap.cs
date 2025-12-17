using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Steit.Collections
{
	// Token: 0x020001E9 RID: 489
	public class StateMap<T> : Dictionary<uint, T>, IState
	{
		// Token: 0x06000C3D RID: 3133 RVA: 0x00023224 File Offset: 0x00021424
		public StateMap(Path path = null, IDictionary<uint, T> items = null) : base(items ?? new Dictionary<uint, T>())
		{
			StateFactory.ValidateType(typeof(T));
			this.Path = (path ?? Path.Root);
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x00023255 File Offset: 0x00021455
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x06000C3F RID: 3135 RVA: 0x00022F00 File Offset: 0x00021100
		public WireType? GetWireType(uint tag)
		{
			return new WireType?(StateFactory.IsStateType(typeof(T)) ? WireType.Sized : WireType.Varint);
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0002325D File Offset: 0x0002145D
		public IState GetNested(uint tag)
		{
			if (!base.ContainsKey(tag))
			{
				return null;
			}
			return base[tag] as IState;
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0002327C File Offset: 0x0002147C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			T t = StateFactory.Deserialize<T>(reader, this.Path, tag);
			if (shouldNotify)
			{
				if (base.ContainsKey(tag))
				{
					T oldValue = base[tag];
					FieldUpdateEventArgs<T, StateMap<T>> e = new FieldUpdateEventArgs<T, StateMap<T>>(tag, t, oldValue, this);
					EventHandler<FieldUpdateEventArgs<T, StateMap<T>>> onUpdate = this.OnUpdate;
					if (onUpdate != null)
					{
						onUpdate(this, e);
					}
				}
				else
				{
					MapInsertEventArgs<T, StateMap<T>> e2 = new MapInsertEventArgs<T, StateMap<T>>(tag, t, this);
					EventHandler<MapInsertEventArgs<T, StateMap<T>>> onInsert = this.OnInsert;
					if (onInsert != null)
					{
						onInsert(this, e2);
					}
				}
			}
			base[tag] = t;
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x000232F0 File Offset: 0x000214F0
		public void ReplayMapRemove(uint key)
		{
			if (!base.ContainsKey(key))
			{
				throw new KeyNotFoundException();
			}
			MapRemoveEventArgs<T, StateMap<T>> e = new MapRemoveEventArgs<T, StateMap<T>>(key, base[key], this);
			EventHandler<MapRemoveEventArgs<T, StateMap<T>>> onRemove = this.OnRemove;
			if (onRemove != null)
			{
				onRemove(this, e);
			}
			base.Remove(key);
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000C45 RID: 3141 RVA: 0x00023338 File Offset: 0x00021538
		// (remove) Token: 0x06000C46 RID: 3142 RVA: 0x00023370 File Offset: 0x00021570
		public event EventHandler<FieldUpdateEventArgs<T, StateMap<T>>> OnUpdate;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000C47 RID: 3143 RVA: 0x000233A8 File Offset: 0x000215A8
		// (remove) Token: 0x06000C48 RID: 3144 RVA: 0x000233E0 File Offset: 0x000215E0
		public event EventHandler<MapInsertEventArgs<T, StateMap<T>>> OnInsert;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000C49 RID: 3145 RVA: 0x00023418 File Offset: 0x00021618
		// (remove) Token: 0x06000C4A RID: 3146 RVA: 0x00023450 File Offset: 0x00021650
		public event EventHandler<MapRemoveEventArgs<T, StateMap<T>>> OnRemove;

		// Token: 0x06000C4B RID: 3147 RVA: 0x00023485 File Offset: 0x00021685
		public void ClearUpdateHandlers()
		{
			this.OnUpdate = null;
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0002348E File Offset: 0x0002168E
		public void ClearInsertHandlers()
		{
			this.OnInsert = null;
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00023497 File Offset: 0x00021697
		public void ClearRemoveHandlers()
		{
			this.OnRemove = null;
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x000234A0 File Offset: 0x000216A0
		public static StateMap<T> Deserialize(IReader reader, Path path = null)
		{
			path = (path ?? Path.Root);
			Dictionary<uint, T> dictionary = new Dictionary<uint, T>();
			while (!reader.EndOfStream())
			{
				uint item = reader.ReadKey().Item1;
				dictionary[item] = reader.ReadValue(path, item);
			}
			return new StateMap<T>(path, dictionary);
		}
	}
}
