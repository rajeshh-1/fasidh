using System;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x020007A6 RID: 1958
	public class ResultBanner : MonoBehaviour
	{
		// Token: 0x06005ADE RID: 23262 RVA: 0x000A5A20 File Offset: 0x000A3C20
		private void Awake()
		{
			if (this.animator == null)
			{
				this.animator = base.GetComponent<Animator>();
			}
		}

		// Token: 0x06005ADF RID: 23263 RVA: 0x000A5A3C File Offset: 0x000A3C3C
		[Button]
		public void Start()
		{
			this.animator.SetTrigger(this.trigger);
		}

		// Token: 0x06005AE0 RID: 23264 RVA: 0x000A5A4F File Offset: 0x000A3C4F
		public void SetActive(bool active)
		{
			base.gameObject.SetActive(active);
		}

		// Token: 0x04001B61 RID: 7009
		public Animator animator;

		// Token: 0x04001B62 RID: 7010
		public string trigger;
	}
}
