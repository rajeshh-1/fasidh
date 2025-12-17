using System;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200085D RID: 2141
	public class DebugUIEnable : MonoBehaviour
	{
		// Token: 0x06005DD5 RID: 24021 RVA: 0x000B21BB File Offset: 0x000B03BB
		private void Start()
		{
			this.Refresh();
			CheatConfig.OnChanged += this.CheatConfigOnOnChanged;
		}

		// Token: 0x06005DD6 RID: 24022 RVA: 0x000B21D4 File Offset: 0x000B03D4
		private void OnDestroy()
		{
			CheatConfig.OnChanged -= this.CheatConfigOnOnChanged;
		}

		// Token: 0x06005DD7 RID: 24023 RVA: 0x000B21E7 File Offset: 0x000B03E7
		private void CheatConfigOnOnChanged(CheatConfig data)
		{
			if (this == null || base.gameObject == null)
			{
				return;
			}
			this.Refresh();
		}

		// Token: 0x06005DD8 RID: 24024 RVA: 0x000B2207 File Offset: 0x000B0407
		[Button]
		private void Refresh()
		{
			base.gameObject.SetActive(CheatConfig.instance.debugUI);
		}
	}
}
