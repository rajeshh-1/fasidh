using System;
using System.Runtime.CompilerServices;
using System.Text;
using Steit.State;

namespace Steit.Codec
{
	// Token: 0x020001ED RID: 493
	public static class Reader
	{
		// Token: 0x06000C62 RID: 3170 RVA: 0x0002366A File Offset: 0x0002186A
		public static bool EndOfStream(this IReader reader)
		{
			return reader.Remaining() <= 0;
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00023678 File Offset: 0x00021878
		public static byte[] ReadToEnd(this IReader reader)
		{
			return reader.Read(reader.Remaining());
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00023688 File Offset: 0x00021888
		public static ulong ReadUnsignedVarint(this IReader reader)
		{
			ulong num = 0UL;
			int num2 = 0;
			for (;;)
			{
				byte b = reader.Read();
				num |= (ulong)((ulong)((long)(b & 127)) << num2);
				if ((b & 128) == 0)
				{
					break;
				}
				num2 += 7;
			}
			return num;
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x000236C0 File Offset: 0x000218C0
		public static long ReadSignedVarint(this IReader reader)
		{
			long num = (long)reader.ReadUnsignedVarint();
			return num >> 1 ^ -(num & 1L);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x000236DD File Offset: 0x000218DD
		public static byte ReadByte(this IReader reader)
		{
			return (byte)reader.ReadUnsignedVarint();
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x000236E6 File Offset: 0x000218E6
		public static ushort ReadUInt16(this IReader reader)
		{
			return (ushort)reader.ReadUnsignedVarint();
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x000236EF File Offset: 0x000218EF
		public static uint ReadUInt32(this IReader reader)
		{
			return (uint)reader.ReadUnsignedVarint();
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x000236F8 File Offset: 0x000218F8
		public static ulong ReadUInt64(this IReader reader)
		{
			return reader.ReadUnsignedVarint();
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00023700 File Offset: 0x00021900
		public static sbyte ReadSByte(this IReader reader)
		{
			return (sbyte)reader.ReadSignedVarint();
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x00023709 File Offset: 0x00021909
		public static short ReadInt16(this IReader reader)
		{
			return (short)reader.ReadSignedVarint();
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00023712 File Offset: 0x00021912
		public static int ReadInt32(this IReader reader)
		{
			return (int)reader.ReadSignedVarint();
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0002371B File Offset: 0x0002191B
		public static long ReadInt64(this IReader reader)
		{
			return reader.ReadSignedVarint();
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00023724 File Offset: 0x00021924
		public static bool ReadBoolean(this IReader reader)
		{
			bool flag = false;
			byte b;
			do
			{
				b = reader.Read();
				flag |= ((b & 127) > 0);
			}
			while ((b & 128) != 0);
			return flag;
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0002374E File Offset: 0x0002194E
		public static string ReadString(this IReader reader)
		{
			return Encoding.UTF8.GetString(reader.ReadToEnd());
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00023760 File Offset: 0x00021960
		[return: TupleElementNames(new string[]
		{
			"Tag",
			"WireType"
		})]
		public static ValueTuple<uint, WireType> ReadKey(this IReader reader)
		{
			uint num = reader.ReadUInt32();
			uint item = num >> 3;
			WireType item2 = WireTypeHelper.New(num & 7U);
			return new ValueTuple<uint, WireType>(item, item2);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00023786 File Offset: 0x00021986
		public static int ReadSize(this IReader reader)
		{
			return (int)reader.ReadUInt32();
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0002378E File Offset: 0x0002198E
		public static T ReadValue<T>(this IReader reader, Path path, uint tag)
		{
			return StateFactory.DeserializeNested<T>(reader, path, tag);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00023798 File Offset: 0x00021998
		public static void SkipToEnd(this IReader reader)
		{
			reader.Skip(reader.Remaining());
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x000237A6 File Offset: 0x000219A6
		public static void SkipField(this IReader reader, WireType wireType)
		{
			if (wireType == WireType.Varint)
			{
				reader.ReadBoolean();
				return;
			}
			if (wireType != WireType.Sized)
			{
				throw new NotSupportedException(string.Format("Unsupported wire type: {0}", wireType));
			}
			reader.SkipToEnd();
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x000237D5 File Offset: 0x000219D5
		public static IReader GetNested(this IReader reader)
		{
			return new ByteReader(reader.Read(reader.ReadSize()));
		}

		// Token: 0x0400076C RID: 1900
		public const int WireTypeBits = 3;

		// Token: 0x0400076D RID: 1901
		public const uint WireTypeMask = 7U;
	}
}
