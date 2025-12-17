using System;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000DB8 RID: 3512
	public class NoticeEvolveAxie : MonoBehaviour
	{
		// Token: 0x06007802 RID: 30722 RVA: 0x0010BFA4 File Offset: 0x0010A1A4
		public void Setup(AxieData packedAxieId)
		{
			this.axieData = packedAxieId;
			this.Refresh();
		}

		// Token: 0x06007803 RID: 30723 RVA: 0x0010BFB3 File Offset: 0x0010A1B3
		private void Awake()
		{
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxieChanges));
		}

		// Token: 0x06007804 RID: 30724 RVA: 0x0010BFC6 File Offset: 0x0010A1C6
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxieChanges));
		}

		// Token: 0x06007805 RID: 30725 RVA: 0x0010BFE1 File Offset: 0x0010A1E1
		private void OnAxieChanges(AxiesData oldData, AxiesData newData)
		{
			AxieData axieData = this.axieData;
			this.axieData = newData.Find((axieData != null) ? axieData.PackedId : null);
			this.Refresh();
		}

		// Token: 0x06007806 RID: 30726 RVA: 0x0010C007 File Offset: 0x0010A207
		private void OnEnable()
		{
			this.Refresh();
		}

		// Token: 0x06007807 RID: 30727 RVA: 0x0010C00F File Offset: 0x0010A20F
		[Button]
		private void Refresh()
		{
			RectTransform trans = this.root;
			AxieData axieData = this.axieData;
			trans.SafeActive(axieData != null && axieData.xp.evolvable);
		}

		// Token: 0x040032D1 RID: 13009
		public RectTransform root;

		// Token: 0x040032D2 RID: 13010
		private AxieData axieData;
	}
}
