using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x02000AEE RID: 2798
	public class FirstTimeBadge : NotificationBadge, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x060068A0 RID: 26784 RVA: 0x000D8D0A File Offset: 0x000D6F0A
		private string[] featureValues
		{
			get
			{
				List<string> list = FeatureInfo.featureValues.ToList<string>();
				list.Add("play");
				list.Add("sign_in");
				list.Add("team_guide");
				return list.ToArray();
			}
		}

		// Token: 0x060068A1 RID: 26785 RVA: 0x000D8D3C File Offset: 0x000D6F3C
		protected override void OnEnable()
		{
			base.OnEnable();
			base.CheckNotify();
		}

		// Token: 0x060068A2 RID: 26786 RVA: 0x000D8D4C File Offset: 0x000D6F4C
		public override void DoCheckNotify()
		{
			UserFeatureMarkerData userFeatureMarkerData = Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null);
			base.Count = (userFeatureMarkerData.viewedFeatureIds.Contains(this.id) ? 0 : 1);
		}

		// Token: 0x060068A3 RID: 26787 RVA: 0x000D8D82 File Offset: 0x000D6F82
		public void OnPointerClick(PointerEventData pointer)
		{
			if (!base.IsShow)
			{
				return;
			}
			if (!this.trackClick)
			{
				return;
			}
			UserFeatureMarkerData userFeatureMarkerData = Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null);
			userFeatureMarkerData.viewedFeatureIds.Add(this.id);
			userFeatureMarkerData.MarkDirty();
			base.CheckNotify();
		}

		// Token: 0x040029A8 RID: 10664
		public string id;

		// Token: 0x040029A9 RID: 10665
		public bool trackClick = true;
	}
}
