using System;
using System.Numerics;

namespace SkyMavis.AxieMixer.Extensions
{
	// Token: 0x0200003E RID: 62
	public class BitExtractor
	{
		// Token: 0x06000120 RID: 288 RVA: 0x000068F5 File Offset: 0x00004AF5
		public BitExtractor(BigInteger value, int totalBits)
		{
			this.value = value;
			this.bitsLeft = totalBits;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000690C File Offset: 0x00004B0C
		public int peek(int numBits)
		{
			BigInteger right = new BigInteger((1 << numBits) - 1);
			if (this.bitsLeft > numBits)
			{
				return (int)(this.value >> this.bitsLeft - numBits & right);
			}
			return (int)(this.value & right);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00006961 File Offset: 0x00004B61
		public int extract(int numBits)
		{
			if (this.bitsLeft == 0)
			{
				return -1;
			}
			int result = this.peek(numBits);
			if (this.bitsLeft > numBits)
			{
				this.bitsLeft -= numBits;
				return result;
			}
			this.bitsLeft = 0;
			return result;
		}

		// Token: 0x040000E7 RID: 231
		private BigInteger value;

		// Token: 0x040000E8 RID: 232
		private int bitsLeft;
	}
}
