using System;
using System.Globalization;
using System.Text;

namespace SkyMavis.AxieMixer.SimpleJSON
{
	// Token: 0x02000037 RID: 55
	internal class JSONNumber : JSONNode
	{
		// Token: 0x060000EB RID: 235 RVA: 0x00005FEC File Offset: 0x000041EC
		public override JSONNode.Enumerator GetEnumerator()
		{
			return default(JSONNode.Enumerator);
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00006002 File Offset: 0x00004202
		public override string Value
		{
			get
			{
				return this.m_Data.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006014 File Offset: 0x00004214
		public override double AsDouble
		{
			get
			{
				return this.m_Data;
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000601C File Offset: 0x0000421C
		public JSONNumber(double aData)
		{
			this.m_Data = aData;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000602B File Offset: 0x0000422B
		internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
		{
			aSB.Append(this.Value);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000603C File Offset: 0x0000423C
		private static bool IsNumeric(object value)
		{
			return value is int || value is uint || value is float || value is double || value is decimal || value is long || value is ulong || value is short || value is ushort || value is sbyte || value is byte;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000060A4 File Offset: 0x000042A4
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (base.Equals(obj))
			{
				return true;
			}
			JSONNumber jsonnumber = obj as JSONNumber;
			if (jsonnumber != null)
			{
				return this.m_Data == jsonnumber.m_Data;
			}
			return JSONNumber.IsNumeric(obj) && Convert.ToDouble(obj) == this.m_Data;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000060F8 File Offset: 0x000042F8
		public override int GetHashCode()
		{
			return this.m_Data.GetHashCode();
		}

		// Token: 0x040000DE RID: 222
		private double m_Data;
	}
}
