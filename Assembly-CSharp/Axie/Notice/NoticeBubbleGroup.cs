using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Notice
{
	// Token: 0x020012F3 RID: 4851
	public class NoticeBubbleGroup : MonoBehaviour, INoticeBubbleGroup
	{
		// Token: 0x06008DE6 RID: 36326 RVA: 0x00151158 File Offset: 0x0014F358
		private void Awake()
		{
			this._notices.ForEach(delegate(NoticeBubble notice)
			{
				notice.Hide();
			});
		}

		// Token: 0x06008DE7 RID: 36327 RVA: 0x00151184 File Offset: 0x0014F384
		private void OnEnable()
		{
			foreach (NoticeBubble noticeBubble in this._notices)
			{
				noticeBubble.SetGroup(this);
			}
			base.StartCoroutine(this.Update20());
		}

		// Token: 0x06008DE8 RID: 36328 RVA: 0x001511E4 File Offset: 0x0014F3E4
		private void OnDisable()
		{
			base.StopCoroutine(this.Update20());
		}

		// Token: 0x06008DE9 RID: 36329 RVA: 0x001511F2 File Offset: 0x0014F3F2
		private IEnumerator Update20()
		{
			WaitForSeconds wait = new WaitForSeconds(0.05f);
			List<INoticeBubble> showList = new List<INoticeBubble>();
			while (base.gameObject.activeInHierarchy)
			{
				yield return wait;
				showList.Clear();
				foreach (NoticeBubble noticeBubble in this._notices)
				{
					if (noticeBubble.CanShow)
					{
						showList.Add(noticeBubble);
					}
					else
					{
						noticeBubble.Hide();
					}
				}
				if (this._handler != null)
				{
					this._handler.Handle(showList);
				}
				else
				{
					foreach (INoticeBubble noticeBubble2 in showList)
					{
						noticeBubble2.Show();
					}
				}
			}
			yield break;
		}

		// Token: 0x0400440E RID: 17422
		[SerializeField]
		private List<NoticeBubble> _notices = new List<NoticeBubble>();

		// Token: 0x0400440F RID: 17423
		[SerializeReference]
		[SubclassSelector]
		[SerializeField]
		private NoticeBubbleGroupHandler _handler;
	}
}
