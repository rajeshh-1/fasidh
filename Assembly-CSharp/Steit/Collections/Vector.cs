using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;

namespace Steit.Collections
{
	// Token: 0x020001EA RID: 490
	public class Vector<T> : List<T>, IState
	{
		// Token: 0x06000C4F RID: 3151 RVA: 0x000234EB File Offset: 0x000216EB
		public Vector(Path path = null, IList<T> items = null) : base(items ?? new List<T>())
		{
			StateFactory.ValidateType(typeof(T));
			this.Path = (path ?? Path.Root);
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0002351C File Offset: 0x0002171C
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x06000C51 RID: 3153 RVA: 0x00023524 File Offset: 0x00021724
		public WireType? GetWireType(uint tag)
		{
			return null;
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0001F930 File Offset: 0x0001DB30
		public IState GetNested(uint tag)
		{
			return null;
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0002353C File Offset: 0x0002173C
		public static Vector<T> Deserialize(IReader reader, Path path = null)
		{
			path = (path ?? Path.Root);
			List<T> list = new List<T>();
			uint num = 0U;
			while (!reader.EndOfStream())
			{
				list.Add(reader.ReadValue(path, num++));
			}
			return new Vector<T>(path, list);
		}
	}
}
