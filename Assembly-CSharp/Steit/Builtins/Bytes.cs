using System;
using System.Collections.Generic;
using Steit.Codec;
using Steit.State;

namespace Steit.Builtins
{
	// Token: 0x020001F4 RID: 500
	public sealed class Bytes : List<byte>, IState
	{
		// Token: 0x06000CC1 RID: 3265 RVA: 0x00023DC7 File Offset: 0x00021FC7
		public Bytes(Path path = null, byte[] bytes = null) : base(bytes ?? new byte[0])
		{
			this.Path = (path ?? Path.Root);
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x00023DEA File Offset: 0x00021FEA
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x00023DF2 File Offset: 0x00021FF2
		public Path Path { get; set; }

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00023DFC File Offset: 0x00021FFC
		public WireType? GetWireType(uint tag)
		{
			return null;
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0001F930 File Offset: 0x0001DB30
		public IState GetNested(uint tag)
		{
			return null;
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00023E12 File Offset: 0x00022012
		public static Bytes Deserialize(IReader reader, Path path = null)
		{
			return new Bytes(path, reader.ReadToEnd());
		}
	}
}
