using System;
using System.Collections.Generic;
using Steit.Codec;
using UnityEngine;

namespace Steit.State
{
	// Token: 0x020001FD RID: 509
	public static class State
	{
		// Token: 0x06000D45 RID: 3397 RVA: 0x000249D0 File Offset: 0x00022BD0
		public static IState GetNested(this IState state, IEnumerable<uint> path)
		{
			foreach (uint tag in path)
			{
				state = ((state != null) ? state.GetNested(tag) : null);
			}
			return state;
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x00024A24 File Offset: 0x00022C24
		public static void Replace(this IState state, IReader reader, bool shouldNotify = true)
		{
			if (state is IEnumState)
			{
				uint tag = reader.ReadUInt32();
				state.ReplaceAt(tag, WireType.Sized, reader, shouldNotify);
				return;
			}
			while (!reader.EndOfStream())
			{
				ValueTuple<uint, WireType> valueTuple = reader.ReadKey();
				uint item = valueTuple.Item1;
				WireType item2 = valueTuple.Item2;
				WireType? wireType = state.GetWireType(item);
				IReader reader2 = (item2 == WireType.Sized) ? reader.GetNested() : reader;
				if (wireType != null)
				{
					WireType wireType2 = item2;
					WireType? wireType3 = wireType;
					if (!(wireType2 == wireType3.GetValueOrDefault() & wireType3 != null))
					{
						Path nested = state.Path.GetNested(item);
						Debug.LogFormat("Expected wire type {0} for path {1}, got {2}.", new object[]
						{
							wireType,
							nested,
							item2
						});
						reader2.SkipField(item2);
						continue;
					}
				}
				state.ReplaceAt(item, item2, reader2, shouldNotify);
			}
		}
	}
}
