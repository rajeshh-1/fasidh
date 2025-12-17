using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Snappy
{
	// Token: 0x020000B7 RID: 183
	public sealed class Crc32 : HashAlgorithm
	{
		// Token: 0x060005BF RID: 1471 RVA: 0x0000F8E9 File Offset: 0x0000DAE9
		public Crc32() : this(3988292384U, uint.MaxValue)
		{
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
		public Crc32(uint polynomial, uint seed)
		{
			this.table = Crc32.InitializeTable(polynomial);
			this.hash = seed;
			this.seed = seed;
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0000F927 File Offset: 0x0000DB27
		public override int HashSize
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0000F92B File Offset: 0x0000DB2B
		public override void Initialize()
		{
			this.hash = this.seed;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0000F939 File Offset: 0x0000DB39
		protected override void HashCore(byte[] buffer, int start, int length)
		{
			this.hash = Crc32.CalculateHash(this.table, this.hash, buffer, start, length);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0000F958 File Offset: 0x0000DB58
		protected override byte[] HashFinal()
		{
			byte[] array = Crc32.UInt32ToBigEndianBytes(~this.hash);
			this.HashValue = array;
			return array;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0000F97A File Offset: 0x0000DB7A
		public static uint Compute(byte[] buffer)
		{
			return Crc32.Compute(uint.MaxValue, buffer);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0000F983 File Offset: 0x0000DB83
		public static uint Compute(uint seed, byte[] buffer)
		{
			return Crc32.Compute(3988292384U, seed, buffer);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0000F991 File Offset: 0x0000DB91
		public static uint Compute(uint polynomial, uint seed, byte[] buffer)
		{
			return ~Crc32.CalculateHash(Crc32.InitializeTable(polynomial), seed, buffer, 0, buffer.Length);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0000F9A8 File Offset: 0x0000DBA8
		private static uint[] InitializeTable(uint polynomial)
		{
			if (polynomial == 3988292384U && Crc32.defaultTable != null)
			{
				return Crc32.defaultTable;
			}
			uint[] array = new uint[256];
			for (int i = 0; i < 256; i++)
			{
				uint num = (uint)i;
				for (int j = 0; j < 8; j++)
				{
					if ((num & 1U) == 1U)
					{
						num = (num >> 1 ^ polynomial);
					}
					else
					{
						num >>= 1;
					}
				}
				array[i] = num;
			}
			if (polynomial == 3988292384U)
			{
				Crc32.defaultTable = array;
			}
			return array;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0000FA18 File Offset: 0x0000DC18
		private static uint CalculateHash(uint[] table, uint seed, IList<byte> buffer, int start, int size)
		{
			uint num = seed;
			for (int i = start; i < size - start; i++)
			{
				num = (num >> 8 ^ table[(int)((uint)buffer[i] ^ (num & 255U))]);
			}
			return num;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0000FA50 File Offset: 0x0000DC50
		private static byte[] UInt32ToBigEndianBytes(uint uint32)
		{
			byte[] bytes = BitConverter.GetBytes(uint32);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse<byte>(bytes);
			}
			return bytes;
		}

		// Token: 0x04000321 RID: 801
		public const uint DefaultPolynomial = 3988292384U;

		// Token: 0x04000322 RID: 802
		public const uint DefaultSeed = 4294967295U;

		// Token: 0x04000323 RID: 803
		private static uint[] defaultTable;

		// Token: 0x04000324 RID: 804
		private readonly uint seed;

		// Token: 0x04000325 RID: 805
		private readonly uint[] table;

		// Token: 0x04000326 RID: 806
		private uint hash;
	}
}
