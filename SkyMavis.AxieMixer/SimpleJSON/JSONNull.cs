using System;
using System.Text;

namespace SkyMavis.AxieMixer.SimpleJSON
{
	// Token: 0x02000039 RID: 57
	internal class JSONNull : JSONNode
	{
		// Token: 0x060000FA RID: 250 RVA: 0x0000618B File Offset: 0x0000438B
		public static JSONNull CreateOrGet()
		{
			if (JSONNull.reuseSameInstance)
			{
				return JSONNull.m_StaticInstance;
			}
			return new JSONNull();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000619F File Offset: 0x0000439F
		private JSONNull()
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000061A8 File Offset: 0x000043A8
		public override JSONNode.Enumerator GetEnumerator()
		{
			return default(JSONNode.Enumerator);
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000061BE File Offset: 0x000043BE
		public override string Value
		{
			get
			{
				return "null";
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000500D File Offset: 0x0000320D
		public override bool AsBool
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000061C5 File Offset: 0x000043C5
		public override bool Equals(object obj)
		{
			return this == obj || obj is JSONNull;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000500D File Offset: 0x0000320D
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000061D6 File Offset: 0x000043D6
		internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
		{
			aSB.Append("null");
		}

		// Token: 0x040000E0 RID: 224
		private static JSONNull m_StaticInstance = new JSONNull();

		// Token: 0x040000E1 RID: 225
		public static bool reuseSameInstance = true;
	}
}
