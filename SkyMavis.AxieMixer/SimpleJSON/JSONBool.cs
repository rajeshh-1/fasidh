using System;
using System.Text;

namespace SkyMavis.AxieMixer.SimpleJSON
{
	// Token: 0x02000038 RID: 56
	internal class JSONBool : JSONNode
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x00006108 File Offset: 0x00004308
		public override JSONNode.Enumerator GetEnumerator()
		{
			return default(JSONNode.Enumerator);
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000611E File Offset: 0x0000431E
		public override string Value
		{
			get
			{
				return this.m_Data.ToString();
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000612B File Offset: 0x0000432B
		public override bool AsBool
		{
			get
			{
				return this.m_Data;
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006133 File Offset: 0x00004333
		public JSONBool(bool aData)
		{
			this.m_Data = aData;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006142 File Offset: 0x00004342
		internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
		{
			aSB.Append(this.m_Data ? "true" : "false");
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000615F File Offset: 0x0000435F
		public override bool Equals(object obj)
		{
			return obj != null && obj is bool && this.m_Data == (bool)obj;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000617E File Offset: 0x0000437E
		public override int GetHashCode()
		{
			return this.m_Data.GetHashCode();
		}

		// Token: 0x040000DF RID: 223
		private bool m_Data;
	}
}
