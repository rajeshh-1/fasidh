using System;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000073 RID: 115
public class StaminaView : MonoBehaviour
{
	// Token: 0x06000257 RID: 599 RVA: 0x00009AB1 File Offset: 0x00007CB1
	private void OnStateChange(PlayerStats arg1, PlayerStats arg2)
	{
		this.Refresh();
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00009AB9 File Offset: 0x00007CB9
	private void Start()
	{
		GameServerAPI.RegisterStateChangeEvent<PlayerStats>(new Action<PlayerStats, PlayerStats>(this.OnStateChange));
		this.Refresh();
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00009AD2 File Offset: 0x00007CD2
	private void OnDestroy()
	{
		if (Main.quitting)
		{
			return;
		}
		GameServerAPI.UnregisterStateChangeEvent<PlayerStats>(new Action<PlayerStats, PlayerStats>(this.OnStateChange));
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00009AF0 File Offset: 0x00007CF0
	private void Refresh()
	{
		PlayerStats.Stamina stamina = GameServerAPI.PlayerStats.stamina;
		this.remainStamina.SafeText(string.Format("{0}", stamina.remaining));
		this.totalStamina.SafeText(string.Format("/{0}", stamina.total));
		this.imgFill.fillAmount = (float)stamina.remaining / (float)stamina.total;
	}

	// Token: 0x04000147 RID: 327
	public TextMeshProUGUI remainStamina;

	// Token: 0x04000148 RID: 328
	public TextMeshProUGUI totalStamina;

	// Token: 0x04000149 RID: 329
	public Image imgFill;
}
