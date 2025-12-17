using System;
using System.Collections.Generic;
using Steit.Codec;
using Steit.Collections;

namespace Steit.State
{
	// Token: 0x02000204 RID: 516
	public static class StateReplayer
	{
		// Token: 0x06000D67 RID: 3431 RVA: 0x00025068 File Offset: 0x00023268
		public static void Replay<T>(ref T root, IReader reader) where T : IState
		{
			while (!reader.EndOfStream())
			{
				LogEntry entry = LogEntry.Deserialize(reader.GetNested(), null);
				StateReplayer.Replay<T>(ref root, entry);
			}
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00025094 File Offset: 0x00023294
		public static void Replay<T>(ref T root, LogEntry entry) where T : IState
		{
			List<uint> list = new List<uint>(StateReplayer.GetPath(entry));
			uint tag = 0U;
			if (entry.Tag == 0U)
			{
				if (list.Count <= 0)
				{
					ByteReader reader = new ByteReader(entry.UpdateVariant.Value);
					root = StateFactory.Deserialize<T>(reader, root.Path);
					return;
				}
				tag = list[list.Count - 1];
				list.RemoveAt(list.Count - 1);
			}
			IState nested = root.GetNested(list);
			if (nested == null)
			{
				return;
			}
			uint tag2 = entry.Tag;
			if (tag2 != 0U)
			{
				switch (tag2)
				{
				case 8U:
				{
					ByteReader reader2 = new ByteReader(entry.ListPushVariant.Item);
					nested.ReplayListPush(reader2);
					return;
				}
				case 9U:
					nested.ReplayListPop();
					return;
				case 10U:
				case 11U:
					break;
				case 12U:
				{
					uint key = entry.MapRemoveVariant.Key;
					nested.ReplayMapRemove(key);
					break;
				}
				default:
					return;
				}
				return;
			}
			WireType? wireType = nested.GetWireType(tag);
			if (wireType == null)
			{
				return;
			}
			ByteReader reader3 = new ByteReader(entry.UpdateVariant.Value);
			nested.ReplaceAt(tag, wireType.Value, reader3, true);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x000251B8 File Offset: 0x000233B8
		private static Vector<uint> GetPath(LogEntry entry)
		{
			uint tag = entry.Tag;
			if (tag != 0U)
			{
				switch (tag)
				{
				case 8U:
					return entry.ListPushVariant.FlattenPath;
				case 9U:
					return entry.ListPopVariant.FlattenPath;
				case 12U:
					return entry.MapRemoveVariant.FlattenPath;
				}
				throw new InvalidOperationException(string.Format("Unknown log entry tag {0}", entry.Tag));
			}
			return entry.UpdateVariant.FlattenPath;
		}
	}
}
