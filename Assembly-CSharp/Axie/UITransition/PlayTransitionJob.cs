using System;
using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
using Core;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x0200124C RID: 4684
	[Serializable]
	public class PlayTransitionJob : CoroutineJob
	{
		// Token: 0x06008AAD RID: 35501 RVA: 0x00145C7C File Offset: 0x00143E7C
		protected override IEnumerator ExecuteCoroutine()
		{
			if (this.root == null)
			{
				yield break;
			}
			if (HttpConstants.Current.common.disableTransitionRegexes.Any((string pattern) => Regex.IsMatch(this.transitionSheet.name, pattern)))
			{
				yield break;
			}
			UITransitionSheetRow[] animSheet = (from row in Utils.TryLoadCSV<UITransitionSheetRow>(this.transitionSheet.text)
			orderby row.startTime
			select row).ToArray<UITransitionSheetRow>();
			float timer = 0f;
			int playIndex = 0;
			while (playIndex < animSheet.Length)
			{
				UITransitionSheetRow uitransitionSheetRow = animSheet[playIndex];
				if (timer >= uitransitionSheetRow.startTime)
				{
					Transform transform = this.root.Find(uitransitionSheetRow.path);
					UITransitionElement uitransitionElement;
					if (!(transform == null) && transform.TryGetComponent<UITransitionElement>(out uitransitionElement))
					{
						uitransitionElement.PlayAnim(uitransitionSheetRow);
					}
					playIndex++;
				}
				else
				{
					yield return null;
					timer += Time.deltaTime;
				}
			}
			yield return new WaitForSeconds(this.delayAfterDone);
			yield break;
		}

		// Token: 0x040041BE RID: 16830
		[SerializeField]
		private Transform root;

		// Token: 0x040041BF RID: 16831
		[SerializeField]
		private TextAsset transitionSheet;

		// Token: 0x040041C0 RID: 16832
		[SerializeField]
		private float delayAfterDone;
	}
}
