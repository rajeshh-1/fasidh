using System;
using System.Collections.Generic;
using System.IO;

namespace Steit.Codec
{
	// Token: 0x020001EB RID: 491
	public sealed class ByteReader : IReader
	{
		// Token: 0x06000C58 RID: 3160 RVA: 0x00023580 File Offset: 0x00021780
		public ByteReader(byte[] bytes = null) : this(Array.AsReadOnly<byte>(bytes ?? new byte[0]))
		{
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00023598 File Offset: 0x00021798
		public ByteReader(IReadOnlyList<byte> bytes)
		{
			this.bytes = bytes;
			this.offset = 0;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x000235AE File Offset: 0x000217AE
		public int Remaining()
		{
			return this.bytes.Count - this.offset;
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x000235C4 File Offset: 0x000217C4
		public byte Read()
		{
			if (this.Remaining() <= 0)
			{
				throw new EndOfStreamException();
			}
			IReadOnlyList<byte> readOnlyList = this.bytes;
			int num = this.offset;
			this.offset = num + 1;
			return readOnlyList[num];
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x000235FC File Offset: 0x000217FC
		public byte[] Read(int count)
		{
			if (this.Remaining() < count)
			{
				throw new EndOfStreamException();
			}
			byte[] array = new byte[count];
			for (int i = 0; i < count; i++)
			{
				byte[] array2 = array;
				int num = i;
				IReadOnlyList<byte> readOnlyList = this.bytes;
				int num2 = this.offset;
				this.offset = num2 + 1;
				array2[num] = readOnlyList[num2];
			}
			return array;
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0002364B File Offset: 0x0002184B
		public void Skip(int count)
		{
			if (this.Remaining() < count)
			{
				throw new EndOfStreamException();
			}
			this.offset += count;
		}

		// Token: 0x0400076A RID: 1898
		public readonly IReadOnlyList<byte> bytes;

		// Token: 0x0400076B RID: 1899
		public int offset;
	}
}
