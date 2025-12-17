using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Axie
{
	// Token: 0x02000FCA RID: 4042
	public class LoadingView : MonoBehaviour
	{
		// Token: 0x06007F01 RID: 32513 RVA: 0x0011CFF7 File Offset: 0x0011B1F7
		private void Start()
		{
			this.videoPlayer.prepareCompleted += this.OnPrepareCompleted;
			base.StartCoroutine(this.ShowBg());
		}

		// Token: 0x06007F02 RID: 32514 RVA: 0x0011D01D File Offset: 0x0011B21D
		private void OnDestroy()
		{
			this.videoPlayer.prepareCompleted -= this.OnPrepareCompleted;
		}

		// Token: 0x06007F03 RID: 32515 RVA: 0x0011D036 File Offset: 0x0011B236
		private void OnPrepareCompleted(VideoPlayer source)
		{
			this.isVideoReady = true;
		}

		// Token: 0x06007F04 RID: 32516 RVA: 0x0011D03F File Offset: 0x0011B23F
		private IEnumerator ShowBg()
		{
			this.rawImage.SafeActive(true);
			this.image.SafeActive(true);
			int siblingIndex = this.rawImage.transform.GetSiblingIndex();
			int siblingIndex2 = this.image.transform.GetSiblingIndex();
			List<int> list = new List<int>
			{
				siblingIndex,
				siblingIndex2
			};
			list.Sort();
			string name = SceneManager.GetActiveScene().name;
			if (HttpConstants.Current.home.loadingVideo && !this.staticImageScenes.Contains(name))
			{
				this.isVideoReady = false;
				this.videoPlayer.Prepare();
				list.Reverse();
				this.image.transform.SetSiblingIndex(list[0]);
				yield return new WaitUntil(() => this.isVideoReady);
				yield return new WaitForEndOfFrame();
				this.videoPlayer.Play();
			}
			this.rawImage.transform.SetSiblingIndex(list[0]);
			this.image.transform.SetSiblingIndex(list[1]);
			yield break;
		}

		// Token: 0x0400391B RID: 14619
		public VideoPlayer videoPlayer;

		// Token: 0x0400391C RID: 14620
		public RawImage rawImage;

		// Token: 0x0400391D RID: 14621
		public Image image;

		// Token: 0x0400391E RID: 14622
		public List<string> staticImageScenes = new List<string>();

		// Token: 0x0400391F RID: 14623
		private bool isVideoReady;
	}
}
