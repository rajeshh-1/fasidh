using System;
using System.Collections;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F6D RID: 3949
	public class DownloadImageJob : CoroutineJob
	{
		// Token: 0x06007DF1 RID: 32241 RVA: 0x00119AF0 File Offset: 0x00117CF0
		public DownloadImageJob(string url)
		{
			this._url = url;
		}

		// Token: 0x06007DF2 RID: 32242 RVA: 0x00119AFF File Offset: 0x00117CFF
		protected override IEnumerator ExecuteCoroutine()
		{
			DownloadImageJob.<ExecuteCoroutine>d__3 <ExecuteCoroutine>d__ = new DownloadImageJob.<ExecuteCoroutine>d__3(0);
			<ExecuteCoroutine>d__.<>4__this = this;
			return <ExecuteCoroutine>d__;
		}

		// Token: 0x04003869 RID: 14441
		private readonly string _url;

		// Token: 0x0400386A RID: 14442
		public Texture2D result;
	}
}
