using System;
using System.Collections;
using UnityEngine;

namespace Core
{
	// Token: 0x020013C2 RID: 5058
	public abstract class CoroutineJob : Job
	{
		// Token: 0x170018A5 RID: 6309
		// (get) Token: 0x06009184 RID: 37252 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		protected override bool CompleteAfterExecution
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06009185 RID: 37253 RVA: 0x0015CBCB File Offset: 0x0015ADCB
		public Coroutine StartAndWait()
		{
			this.Start();
			return this._coroutine;
		}

		// Token: 0x06009186 RID: 37254 RVA: 0x0015CBD9 File Offset: 0x0015ADD9
		protected override void Execute()
		{
			this._coroutine = Runner.StartCoroutine(this.ExecuteWrapper());
		}

		// Token: 0x06009187 RID: 37255 RVA: 0x0015CBEC File Offset: 0x0015ADEC
		private IEnumerator ExecuteWrapper()
		{
			yield return this.ExecuteCoroutine();
			base.Complete();
			yield break;
		}

		// Token: 0x06009188 RID: 37256
		protected abstract IEnumerator ExecuteCoroutine();

		// Token: 0x040046CB RID: 18123
		private Coroutine _coroutine;
	}
}
