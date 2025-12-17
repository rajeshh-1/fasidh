using System;
using System.Collections.Generic;
using System.Text;

namespace SkyMavis.AxieMixer.SimpleJSON
{
	// Token: 0x02000032 RID: 50
	internal class JSONArray : JSONNode
	{
		// Token: 0x1700001D RID: 29
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005907 File Offset: 0x00003B07
		public override bool Inline
		{
			set
			{
				this.inline = value;
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005910 File Offset: 0x00003B10
		public override JSONNode.Enumerator GetEnumerator()
		{
			return new JSONNode.Enumerator(this.m_List.GetEnumerator());
		}

		// Token: 0x1700001E RID: 30
		public override JSONNode this[int aIndex]
		{
			get
			{
				if (aIndex < 0 || aIndex >= this.m_List.Count)
				{
					return new JSONLazyCreator(this);
				}
				return this.m_List[aIndex];
			}
		}

		// Token: 0x1700001F RID: 31
		public override JSONNode this[string aKey]
		{
			get
			{
				return new JSONLazyCreator(this);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00005951 File Offset: 0x00003B51
		public override int Count
		{
			get
			{
				return this.m_List.Count;
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000595E File Offset: 0x00003B5E
		public override void Add(string aKey, JSONNode aItem)
		{
			if (aItem == null)
			{
				aItem = JSONNull.CreateOrGet();
			}
			this.m_List.Add(aItem);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000597C File Offset: 0x00003B7C
		public override IEnumerable<JSONNode> Children
		{
			get
			{
				foreach (JSONNode jsonnode in this.m_List)
				{
					yield return jsonnode;
				}
				List<JSONNode>.Enumerator enumerator = default(List<JSONNode>.Enumerator);
				yield break;
				yield break;
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000598C File Offset: 0x00003B8C
		internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
		{
			aSB.Append('[');
			int count = this.m_List.Count;
			if (this.inline)
			{
				aMode = JSONTextMode.Compact;
			}
			for (int i = 0; i < count; i++)
			{
				if (i > 0)
				{
					aSB.Append(',');
				}
				if (aMode == JSONTextMode.Indent)
				{
					aSB.AppendLine();
				}
				if (aMode == JSONTextMode.Indent)
				{
					aSB.Append(' ', aIndent + aIndentInc);
				}
				this.m_List[i].WriteToStringBuilder(aSB, aIndent + aIndentInc, aIndentInc, aMode);
			}
			if (aMode == JSONTextMode.Indent)
			{
				aSB.AppendLine().Append(' ', aIndent);
			}
			aSB.Append(']');
		}

		// Token: 0x040000CF RID: 207
		private List<JSONNode> m_List = new List<JSONNode>();

		// Token: 0x040000D0 RID: 208
		private bool inline;
	}
}
