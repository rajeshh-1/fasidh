using System;

namespace Core
{
	// Token: 0x020013A0 RID: 5024
	public struct Range : IEquatable<Range>
	{
		// Token: 0x17001899 RID: 6297
		// (get) Token: 0x060090EE RID: 37102 RVA: 0x0015B4F1 File Offset: 0x001596F1
		public readonly bool IsValid
		{
			get
			{
				return this.count > 0;
			}
		}

		// Token: 0x060090EF RID: 37103 RVA: 0x0015B4FC File Offset: 0x001596FC
		public Range(int from, int count)
		{
			this.from = from;
			this.count = count;
		}

		// Token: 0x060090F0 RID: 37104 RVA: 0x0015B50C File Offset: 0x0015970C
		public readonly bool Contains(int value)
		{
			return this.from <= value && value <= this.from + this.count - 1;
		}

		// Token: 0x060090F1 RID: 37105 RVA: 0x0015B52E File Offset: 0x0015972E
		public static bool operator ==(Range left, Range right)
		{
			return left.Equals(right);
		}

		// Token: 0x060090F2 RID: 37106 RVA: 0x0015B538 File Offset: 0x00159738
		public static bool operator !=(Range left, Range right)
		{
			return !left.Equals(right);
		}

		// Token: 0x060090F3 RID: 37107 RVA: 0x0015B545 File Offset: 0x00159745
		public readonly bool Equals(Range other)
		{
			return this.from == other.from && this.count == other.count;
		}

		// Token: 0x060090F4 RID: 37108 RVA: 0x0015B568 File Offset: 0x00159768
		public override readonly bool Equals(object other)
		{
			if (other is Range)
			{
				Range other2 = (Range)other;
				return this.Equals(other2);
			}
			return false;
		}

		// Token: 0x060090F5 RID: 37109 RVA: 0x0015B590 File Offset: 0x00159790
		public override readonly int GetHashCode()
		{
			return new ValueTuple<int, int>(this.from, this.count).GetHashCode();
		}

		// Token: 0x060090F6 RID: 37110 RVA: 0x0015B5BC File Offset: 0x001597BC
		public static Range FromTo(int from, int to)
		{
			return new Range(from, to - from + 1);
		}

		// Token: 0x04004694 RID: 18068
		public static Range kInvalid = new Range(0, 0);

		// Token: 0x04004695 RID: 18069
		public int from;

		// Token: 0x04004696 RID: 18070
		public int count;
	}
}
