using System;
using System.Text;

namespace SkyMavis.AxieMixer.SimpleJSON
{
	// Token: 0x0200003A RID: 58
	internal class JSONLazyCreator : JSONNode
	{
		// Token: 0x06000103 RID: 259 RVA: 0x000061F8 File Offset: 0x000043F8
		public override JSONNode.Enumerator GetEnumerator()
		{
			return default(JSONNode.Enumerator);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000620E File Offset: 0x0000440E
		public JSONLazyCreator(JSONNode aNode)
		{
			this.m_Node = aNode;
			this.m_Key = null;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006224 File Offset: 0x00004424
		public JSONLazyCreator(JSONNode aNode, string aKey)
		{
			this.m_Node = aNode;
			this.m_Key = aKey;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000623A File Offset: 0x0000443A
		private T Set<T>(T aVal) where T : JSONNode
		{
			if (this.m_Key == null)
			{
				this.m_Node.Add(aVal);
			}
			else
			{
				this.m_Node.Add(this.m_Key, aVal);
			}
			this.m_Node = null;
			return aVal;
		}

		// Token: 0x17000032 RID: 50
		public override JSONNode this[int aIndex]
		{
			get
			{
				return new JSONLazyCreator(this);
			}
		}

		// Token: 0x17000033 RID: 51
		public override JSONNode this[string aKey]
		{
			get
			{
				return new JSONLazyCreator(this, aKey);
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000627F File Offset: 0x0000447F
		public override void Add(JSONNode aItem)
		{
			this.Set<JSONArray>(new JSONArray()).Add(aItem);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006292 File Offset: 0x00004492
		public override void Add(string aKey, JSONNode aItem)
		{
			this.Set<JSONObject>(new JSONObject()).Add(aKey, aItem);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000062A6 File Offset: 0x000044A6
		public override bool Equals(object obj)
		{
			return obj == null || this == obj;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000500D File Offset: 0x0000320D
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000062B1 File Offset: 0x000044B1
		public override int AsInt
		{
			get
			{
				this.Set<JSONNumber>(new JSONNumber(0.0));
				return 0;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000062C9 File Offset: 0x000044C9
		public override float AsFloat
		{
			get
			{
				this.Set<JSONNumber>(new JSONNumber(0.0));
				return 0f;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000062E5 File Offset: 0x000044E5
		public override double AsDouble
		{
			get
			{
				this.Set<JSONNumber>(new JSONNumber(0.0));
				return 0.0;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00006305 File Offset: 0x00004505
		public override bool AsBool
		{
			get
			{
				this.Set<JSONBool>(new JSONBool(false));
				return false;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00006315 File Offset: 0x00004515
		public override JSONArray AsArray
		{
			get
			{
				return this.Set<JSONArray>(new JSONArray());
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00006322 File Offset: 0x00004522
		public override JSONObject AsObject
		{
			get
			{
				return this.Set<JSONObject>(new JSONObject());
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000061D6 File Offset: 0x000043D6
		internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
		{
			aSB.Append("null");
		}

		// Token: 0x040000E2 RID: 226
		private JSONNode m_Node;

		// Token: 0x040000E3 RID: 227
		private string m_Key;
	}
}
