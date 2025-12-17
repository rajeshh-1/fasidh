using System;

namespace Axie
{
	// Token: 0x02000F4A RID: 3914
	public enum ResponseMessageType
	{
		// Token: 0x040037D4 RID: 14292
		none = 128,
		// Token: 0x040037D5 RID: 14293
		connection_terminated,
		// Token: 0x040037D6 RID: 14294
		connection_duplicated,
		// Token: 0x040037D7 RID: 14295
		rps_started,
		// Token: 0x040037D8 RID: 14296
		rps_go,
		// Token: 0x040037D9 RID: 14297
		rps_result,
		// Token: 0x040037DA RID: 14298
		choose_order_go,
		// Token: 0x040037DB RID: 14299
		game_started,
		// Token: 0x040037DC RID: 14300
		game_canceled,
		// Token: 0x040037DD RID: 14301
		reward_items,
		// Token: 0x040037DE RID: 14302
		break_afk,
		// Token: 0x040037DF RID: 14303
		direct_message,
		// Token: 0x040037E0 RID: 14304
		viewer_joined,
		// Token: 0x040037E1 RID: 14305
		viewer_left,
		// Token: 0x040037E2 RID: 14306
		game_buff_started,
		// Token: 0x040037E3 RID: 14307
		game_buff_renewed,
		// Token: 0x040037E4 RID: 14308
		max = 255
	}
}
