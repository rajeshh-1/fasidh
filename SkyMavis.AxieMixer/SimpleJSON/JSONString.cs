using System;
using System.Text;

namespace SkyMavis.AxieMixer.SimpleJSON
{
	// Token: 0x02000036 RID: 54
	internal class JSONString : JSONNode
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00005F3C File Offset: 0x0000413C
		public override JSONNode.Enumerator GetEnumerator()
		{
			return default(JSONNode.Enumerator);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00005F52 File Offset: 0x00004152
		public override string Value
		{
			get
			{
				return this.m_Data;
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00005F5A File Offset: 0x0000415A
		public JSONString(string aData)
		{
			this.m_Data = aData;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00005F69 File Offset: 0x00004169
		internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
		{
			aSB.Append('"').Append(JSONNode.Escape(this.m_Data)).Append('"');
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005F8C File Offset: 0x0000418C
		public override bool Equals(object obj)
		{
			if (base.Equals(obj))
			{
				return true;
			}
			string text = obj as string;
			if (text != null)
			{
				return this.m_Data == text;
			}
			JSONString jsonstring = obj as JSONString;
			return jsonstring != null && this.m_Data == jsonstring.m_Data;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005FDE File Offset: 0x000041DE
		public override int GetHashCode()
		{
			return this.m_Data.GetHashCode();
		}

		// Token: 0x040000DD RID: 221
		private string m_Data;
	}
}
