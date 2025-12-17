using System;
using System.Collections.Generic;
using Axie;

namespace Home.RoguelikePVE
{
	// Token: 0x02000111 RID: 273
	public class ChimeraMapData
	{
		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00015CC8 File Offset: 0x00013EC8
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x00015CD0 File Offset: 0x00013ED0
		public int Level { get; private set; } = 1;

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00015CD9 File Offset: 0x00013ED9
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x00015CE1 File Offset: 0x00013EE1
		public int FirstNodeId { get; private set; } = 1;

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00015CEA File Offset: 0x00013EEA
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x00015CF2 File Offset: 0x00013EF2
		public int LastNodeId { get; private set; } = 1;

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00015CFB File Offset: 0x00013EFB
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x00015D03 File Offset: 0x00013F03
		public ChimeraNodeInfo FirstNode { get; private set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x00015D0C File Offset: 0x00013F0C
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x00015D14 File Offset: 0x00013F14
		public ChimeraNodeInfo LastNode { get; private set; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x00015D1D File Offset: 0x00013F1D
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x00015D25 File Offset: 0x00013F25
		public List<ChimeraNodeInfo> Nodes { get; private set; } = new List<ChimeraNodeInfo>();

		// Token: 0x060007E0 RID: 2016 RVA: 0x00015D30 File Offset: 0x00013F30
		public ChimeraMapData(int level, List<ChimeraNodeInfo> nodes)
		{
			nodes.SortAscBy((ChimeraNodeInfo e) => e.nodeId);
			this.Level = level;
			this.Nodes.Set(nodes);
			if (nodes.Count > 0)
			{
				this.FirstNode = nodes[0];
				this.LastNode = nodes[nodes.Count - 1];
				this.FirstNodeId = this.FirstNode.nodeId;
				this.LastNodeId = this.LastNode.nodeId;
			}
		}
	}
}
