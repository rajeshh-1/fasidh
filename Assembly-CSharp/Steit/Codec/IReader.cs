using System;

namespace Steit.Codec
{
	// Token: 0x020001EC RID: 492
	public interface IReader
	{
		// Token: 0x06000C5E RID: 3166
		int Remaining();

		// Token: 0x06000C5F RID: 3167
		byte Read();

		// Token: 0x06000C60 RID: 3168
		byte[] Read(int count);

		// Token: 0x06000C61 RID: 3169
		void Skip(int count);
	}
}
