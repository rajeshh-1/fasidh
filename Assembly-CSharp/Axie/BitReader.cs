using System;
using System.Collections;
using System.Numerics;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200116D RID: 4461
	public class BitReader
	{
		// Token: 0x06008609 RID: 34313 RVA: 0x001364B2 File Offset: 0x001346B2
		public BitReader(BigInteger value, int padLeft) : this(value.ToString("X"), padLeft)
		{
		}

		// Token: 0x0600860A RID: 34314 RVA: 0x001364C8 File Offset: 0x001346C8
		public BitReader(string hex, int padLeft)
		{
			if (hex.StartsWith("0x"))
			{
				hex = hex.Substring(2);
			}
			int totalWidth = padLeft / 4;
			hex = hex.PadLeft(totalWidth, '0');
			int num = hex.Length / 2;
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				int startIndex = i * 2;
				array[i] = Convert.ToByte(hex.Substring(startIndex, 2), 16);
			}
			this.ReverseByte(array);
			this.bitArray = new BitArray(array);
		}

		// Token: 0x0600860B RID: 34315 RVA: 0x00136548 File Offset: 0x00134748
		public int GetInt(int fromIndex, int bitLength)
		{
			if (bitLength < 0 || bitLength > 32)
			{
				throw new Exception("[BitReader] GetInt: Bit length is bigger than int");
			}
			if (fromIndex < 0 || fromIndex >= this.bitArray.Length)
			{
				throw new Exception("[BitReader] GetInt: FromIndex is out of bound");
			}
			int num = fromIndex + bitLength - 1;
			if (num < 0 || num >= this.bitArray.Length)
			{
				throw new Exception("[BitReader] GetInt: FromIndex is out of bound");
			}
			int num2 = 0;
			int i = num;
			int num3 = 0;
			while (i >= fromIndex)
			{
				int num4 = this.bitArray.Get(i) ? 1 : 0;
				num2 |= num4 << num3;
				i--;
				num3++;
			}
			return num2;
		}

		// Token: 0x0600860C RID: 34316 RVA: 0x001365DC File Offset: 0x001347DC
		public void Print()
		{
			for (int i = 0; i < this.bitArray.Length; i++)
			{
				Debug.Log(string.Format("[BitReader] [{0}]: {1}", i, this.bitArray.Get(i)));
			}
		}

		// Token: 0x0600860D RID: 34317 RVA: 0x00136628 File Offset: 0x00134828
		private void ReverseByte(byte[] bytes)
		{
			for (int i = 0; i < bytes.Length; i++)
			{
				bytes[i] = this.ReverseBit(bytes[i]);
			}
		}

		// Token: 0x0600860E RID: 34318 RVA: 0x00136650 File Offset: 0x00134850
		private byte ReverseBit(byte value)
		{
			byte b = 0;
			for (int i = 0; i < 8; i++)
			{
				b = (byte)(b << 1);
				b |= (value & 1);
				value = (byte)(value >> 1);
			}
			return b;
		}

		// Token: 0x04003F2D RID: 16173
		private BitArray bitArray;
	}
}
