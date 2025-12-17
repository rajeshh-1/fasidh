using System;

namespace Axie
{
	// Token: 0x02000F4B RID: 3915
	public enum RequestMessageType
	{
		// Token: 0x040037E6 RID: 14310
		none,
		// Token: 0x040037E7 RID: 14311
		authenticate,
		// Token: 0x040037E8 RID: 14312
		ping,
		// Token: 0x040037E9 RID: 14313
		start_pve,
		// Token: 0x040037EA RID: 14314
		start_practice_pvp,
		// Token: 0x040037EB RID: 14315
		start_ranked_pvp,
		// Token: 0x040037EC RID: 14316
		start_tutorial_pvp,
		// Token: 0x040037ED RID: 14317
		start_challenge,
		// Token: 0x040037EE RID: 14318
		start_mode,
		// Token: 0x040037EF RID: 14319
		dequeue,
		// Token: 0x040037F0 RID: 14320
		live_view_request,
		// Token: 0x040037F1 RID: 14321
		live_view_cancel,
		// Token: 0x040037F2 RID: 14322
		get_battle_state,
		// Token: 0x040037F3 RID: 14323
		get_initiate_log,
		// Token: 0x040037F4 RID: 14324
		surrender,
		// Token: 0x040037F5 RID: 14325
		rps_ready,
		// Token: 0x040037F6 RID: 14326
		rps_select_rps,
		// Token: 0x040037F7 RID: 14327
		rps_select_order,
		// Token: 0x040037F8 RID: 14328
		game_buff_input,
		// Token: 0x040037F9 RID: 14329
		cheat_result,
		// Token: 0x040037FA RID: 14330
		update_battle_state,
		// Token: 0x040037FB RID: 14331
		ready,
		// Token: 0x040037FC RID: 14332
		cast_card,
		// Token: 0x040037FD RID: 14333
		select_card_target,
		// Token: 0x040037FE RID: 14334
		cancel_play_card,
		// Token: 0x040037FF RID: 14335
		animate_done,
		// Token: 0x04003800 RID: 14336
		lunar_tribute,
		// Token: 0x04003801 RID: 14337
		get_action_logs,
		// Token: 0x04003802 RID: 14338
		get_action_logs_for_viewer,
		// Token: 0x04003803 RID: 14339
		end_turn,
		// Token: 0x04003804 RID: 14340
		break_afk,
		// Token: 0x04003805 RID: 14341
		direct_message,
		// Token: 0x04003806 RID: 14342
		max = 127
	}
}
