using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000913 RID: 2323
	public class AxieTeamFiguresDetail : MonoBehaviour
	{
		// Token: 0x0600616E RID: 24942 RVA: 0x000BE51C File Offset: 0x000BC71C
		public void Setup(List<SpineRenderer> spineRenderers, TeamData theTeamData)
		{
			if (theTeamData == null)
			{
				return;
			}
			this.teamData = theTeamData;
			this.teamData.SortMembers();
			this.listViewAxieButtons.Clear();
			foreach (SpineRenderer spineRenderer in spineRenderers)
			{
				Button component = spineRenderer.GetComponent<Button>();
				spineRenderer.GetComponent<TooltipSource>();
				component.interactable = true;
				this.listViewAxieButtons.Add(component);
			}
			using (List<Button>.Enumerator enumerator2 = this.listViewAxieButtons.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Button button = enumerator2.Current;
					button.onClick.RemoveAllListeners();
					button.onClick.AddListener(delegate
					{
						this.OnClickViewAxieDetail(button);
					});
				}
			}
		}

		// Token: 0x0600616F RID: 24943 RVA: 0x000BE61C File Offset: 0x000BC81C
		private void OnClickViewAxieDetail(Button btnSearch)
		{
			if (this.teamData == null || !this.listViewAxieButtons.Contains(btnSearch))
			{
				return;
			}
			int num = this.listViewAxieButtons.IndexOf(btnSearch);
			List<AxieData> list = (from x in this.teamData.fighters
			select GameServerAPI.AxiesData.Find(x.Id)).ToList<AxieData>();
			if (num >= list.Count || list[num] == null)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("NewUI/AxieProfile", LayerType.Panel, ViewTransitionType.Active, null, new AxieProfileView.ViewData
			{
				axieData = list[num],
				totalAxies = list
			}, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
		}

		// Token: 0x04002237 RID: 8759
		[SerializeField]
		private List<Button> listViewAxieButtons = new List<Button>();

		// Token: 0x04002238 RID: 8760
		private TeamData teamData;
	}
}
