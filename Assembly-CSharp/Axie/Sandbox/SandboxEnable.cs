using System;
using EasyButtons;
using UnityEngine;

namespace Axie.Sandbox
{
	// Token: 0x02001348 RID: 4936
	public class SandboxEnable : MonoBehaviour
	{
		// Token: 0x06008F81 RID: 36737 RVA: 0x00156A00 File Offset: 0x00154C00
		private void Start()
		{
			this.Refresh();
			CheatConfig.OnChanged += this.CheatConfigOnOnChanged;
		}

		// Token: 0x06008F82 RID: 36738 RVA: 0x00156A19 File Offset: 0x00154C19
		private void OnDestroy()
		{
			CheatConfig.OnChanged -= this.CheatConfigOnOnChanged;
		}

		// Token: 0x06008F83 RID: 36739 RVA: 0x00156A2C File Offset: 0x00154C2C
		private void CheatConfigOnOnChanged(CheatConfig data)
		{
			if (this == null || base.gameObject == null)
			{
				return;
			}
			this.Refresh();
		}

		// Token: 0x06008F84 RID: 36740 RVA: 0x00156A4C File Offset: 0x00154C4C
		[Button]
		private void Refresh()
		{
			base.gameObject.SetActive(SandboxDefine.isOn());
		}
	}
}
