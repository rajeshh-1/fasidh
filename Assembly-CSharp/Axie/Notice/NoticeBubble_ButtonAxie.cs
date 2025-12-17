using System;
using System.Collections.Generic;
using Core;
using TMPro;
using UnityEngine;

namespace Axie.Notice
{
	// Token: 0x020012FB RID: 4859
	public class NoticeBubble_ButtonAxie : NoticeBubble
	{
		// Token: 0x06008DFF RID: 36351 RVA: 0x0015159C File Offset: 0x0014F79C
		protected override void Start()
		{
			base.Start();
			SignalHub.Bind<HomeButtonAxieClick>(new Action<HomeButtonAxieClick>(this.OnEvent_HomeAxieClick));
		}

		// Token: 0x17001847 RID: 6215
		// (get) Token: 0x06008E00 RID: 36352 RVA: 0x001515B5 File Offset: 0x0014F7B5
		// (set) Token: 0x06008E01 RID: 36353 RVA: 0x001515BD File Offset: 0x0014F7BD
		private int TeamId { get; set; }

		// Token: 0x17001848 RID: 6216
		// (get) Token: 0x06008E02 RID: 36354 RVA: 0x001515C6 File Offset: 0x0014F7C6
		private List<string> AxieIds { get; } = new List<string>();

		// Token: 0x06008E03 RID: 36355 RVA: 0x001515CE File Offset: 0x0014F7CE
		public void SetData(int teamId, List<string> axieIds)
		{
			this.TeamId = teamId;
			this.AxieIds.Set(axieIds);
			base.IsDirty = true;
		}

		// Token: 0x06008E04 RID: 36356 RVA: 0x001515EC File Offset: 0x0014F7EC
		protected override void Execute()
		{
			base.CanShow = false;
			if (this.TeamId == 0 || this.AxieIds.Count == 0)
			{
				return;
			}
			foreach (string id in this.AxieIds)
			{
				bool flag = GameServerAPI.AxiesData.Find(id).IsDelegating();
				base.CanShow = (base.CanShow || flag);
			}
		}

		// Token: 0x06008E05 RID: 36357 RVA: 0x00151674 File Offset: 0x0014F874
		private void OnEvent_HomeAxieClick(HomeButtonAxieClick args)
		{
			base.IsDirty = true;
		}

		// Token: 0x04004421 RID: 17441
		[SerializeField]
		private TMP_Text _txtMessage;
	}
}
