using System;

namespace Axie
{
	// Token: 0x020007B5 RID: 1973
	public static class AnalyticEvents
	{
		// Token: 0x04001BB0 RID: 7088
		public const string Root = "root";

		// Token: 0x04001BB1 RID: 7089
		public const string OpenApp = "open_app";

		// Token: 0x04001BB2 RID: 7090
		public const string Login = "login";

		// Token: 0x04001BB3 RID: 7091
		public const string Tutorial = "tutorial";

		// Token: 0x04001BB4 RID: 7092
		public const string LobbyHome = "lobby_home";

		// Token: 0x04001BB5 RID: 7093
		public const string LobbyAxie = "lobby_axie";

		// Token: 0x04001BB6 RID: 7094
		public const string LobbyTeam = "lobby_team";

		// Token: 0x04001BB7 RID: 7095
		public const string LobbyInventory = "lobby_inventory";

		// Token: 0x04001BB8 RID: 7096
		public const string LobbyCollection = "lobby_collection";

		// Token: 0x04001BB9 RID: 7097
		public const string LobbyCraft = "lobby_craft";

		// Token: 0x04001BBA RID: 7098
		public const string LobbyPlay = "lobby_play";

		// Token: 0x04001BBB RID: 7099
		public const string LobbyMail = "lobby_mail";

		// Token: 0x04001BBC RID: 7100
		public const string LobbyFriend = "lobby_friends";

		// Token: 0x04001BBD RID: 7101
		public const string LobbySetting = "lobby_settings";

		// Token: 0x04001BBE RID: 7102
		public const string LobbyAdventure = "lobby_adventure";

		// Token: 0x04001BBF RID: 7103
		public const string LobbyArena = "lobby_arena";

		// Token: 0x04001BC0 RID: 7104
		public const string AxieSync = "axie_sync";

		// Token: 0x04001BC1 RID: 7105
		public const string AxieList = "axie_list";

		// Token: 0x04001BC2 RID: 7106
		public const string AxieTile = "axie_icon";

		// Token: 0x04001BC3 RID: 7107
		public const string AxieSortId = "axie_sort_id";

		// Token: 0x04001BC4 RID: 7108
		public const string AxieSortLevel = "axie_sort_level";

		// Token: 0x04001BC5 RID: 7109
		public const string AxieFilter = "axie_filter";

		// Token: 0x04001BC6 RID: 7110
		public const string AxieFilterClear = "axie_filter_clear";

		// Token: 0x04001BC7 RID: 7111
		public const string AxieFilterPureUp = "axie_filter_pure_up";

		// Token: 0x04001BC8 RID: 7112
		public const string AxieFilterPureDown = "axie_filter_pure_down";

		// Token: 0x04001BC9 RID: 7113
		public const string AxieFilterAddBodyPart = "axie_filter_add_body_part";

		// Token: 0x04001BCA RID: 7114
		public const string AxieFilterCheckStarterAxies = "axie_filter_check_starter_axies";

		// Token: 0x04001BCB RID: 7115
		public const string AxieFilterCheckPersonalAxies = "axie_filter_check_personal_axies";

		// Token: 0x04001BCC RID: 7116
		public const string AxieFilterAddBodyPartAdded = "axie_filter_add_body_part_added";

		// Token: 0x04001BCD RID: 7117
		public const string AxieFilterAddBodyPartBack = "axie_filter_add_body_part_back";

		// Token: 0x04001BCE RID: 7118
		public const string TeamNew = "team_new";

		// Token: 0x04001BCF RID: 7119
		public const string TeamEdit = "team_edit";

		// Token: 0x04001BD0 RID: 7120
		public const string TeamSelect = "team_select";

		// Token: 0x04001BD1 RID: 7121
		public const string TeamDelete = "team_delete";

		// Token: 0x04001BD2 RID: 7122
		public const string TeamLike = "team_like";

		// Token: 0x04001BD3 RID: 7123
		public const string TeamSave = "team_save";

		// Token: 0x04001BD4 RID: 7124
		public const string TeamDiscard = "team_discard";

		// Token: 0x04001BD5 RID: 7125
		public const string InventoryMaterial = "inventory_material";

		// Token: 0x04001BD6 RID: 7126
		public const string InventoryPack = "inventory_pack";

		// Token: 0x04001BD7 RID: 7127
		public const string InventorySpecial = "inventory_special";

		// Token: 0x04001BD8 RID: 7128
		public const string InventorySearch = "inventory_search";

		// Token: 0x04001BD9 RID: 7129
		public const string Craft = "craft";

		// Token: 0x04001BDA RID: 7130
		public const string Disenchant = "disenchent";

		// Token: 0x04001BDB RID: 7131
		public const string Max = "max";

		// Token: 0x04001BDC RID: 7132
		public const string AfkReward = "afk_reward";

		// Token: 0x04001BDD RID: 7133
		public const string Stage = "stage";

		// Token: 0x04001BDE RID: 7134
		public const string OpponentInfoPosition = "opponent_info";

		// Token: 0x04001BDF RID: 7135
		public const string UseSticker = "use_sticker";

		// Token: 0x04001BE0 RID: 7136
		public const string OpenUrl = "open_url";

		// Token: 0x04001BE1 RID: 7137
		public const string DrawPile = "draw_pile";

		// Token: 0x04001BE2 RID: 7138
		public const string BanishPile = "banish_pile";

		// Token: 0x04001BE3 RID: 7139
		public const string History = "history";

		// Token: 0x04001BE4 RID: 7140
		public const string ShareLiveView = "share_liveview";

		// Token: 0x04001BE5 RID: 7141
		public const string Surrender = "surrender";

		// Token: 0x04001BE6 RID: 7142
		public const string ReturnCard = "return_card";

		// Token: 0x04001BE7 RID: 7143
		public const string QueuePractice = "queue_practice";

		// Token: 0x04001BE8 RID: 7144
		public const string QueueRanked = "queue_ranked";

		// Token: 0x04001BE9 RID: 7145
		public const string QueueMode = "queue_mode";

		// Token: 0x04001BEA RID: 7146
		public const string QueueTournament = "queue_tournament";

		// Token: 0x04001BEB RID: 7147
		public const string MatchStart = "match_start";

		// Token: 0x04001BEC RID: 7148
		public const string QueueCancel = "queue_cancel";

		// Token: 0x04001BED RID: 7149
		public const string AfkLost = "afk_lost";

		// Token: 0x04001BEE RID: 7150
		public const string MatchEnded = "match_ended";

		// Token: 0x04001BEF RID: 7151
		public const string Queue = "queue";

		// Token: 0x04001BF0 RID: 7152
		public const string Support = "support";

		// Token: 0x04001BF1 RID: 7153
		public const string HelpCenter = "help_center";

		// Token: 0x04001BF2 RID: 7154
		public const string Tos = "tos";

		// Token: 0x04001BF3 RID: 7155
		public const string Logout = "logout";

		// Token: 0x04001BF4 RID: 7156
		public const string AddFriend = "add_friend";

		// Token: 0x04001BF5 RID: 7157
		public const string FriendRequestAccepted = "friend_request_accepted";

		// Token: 0x04001BF6 RID: 7158
		public const string FriendRequestCancelled = "friend_request_cancelled";

		// Token: 0x04001BF7 RID: 7159
		public const string RemoveFriend = "remove_friend";

		// Token: 0x04001BF8 RID: 7160
		public const string BlockFriend = "block_friend";

		// Token: 0x04001BF9 RID: 7161
		public const string Avatar = "avatar";

		// Token: 0x04001BFA RID: 7162
		public const string ChangeAvatar = "change_avatar";

		// Token: 0x04001BFB RID: 7163
		public const string ChangeBorder = "change_border";

		// Token: 0x04001BFC RID: 7164
		public const string WebsocketRequest = "websocket_request";

		// Token: 0x04001BFD RID: 7165
		public const string ApiResponse = "api_response";

		// Token: 0x04001BFE RID: 7166
		public static string AxieShield = "axie_shield";

		// Token: 0x04001BFF RID: 7167
		public static string Click = "click";

		// Token: 0x04001C00 RID: 7168
		public static string Mouse = "mouse";

		// Token: 0x04001C01 RID: 7169
		public static string Touch = "touch";

		// Token: 0x04001C02 RID: 7170
		public static string ResolutionChange = "resolution_change";

		// Token: 0x04001C03 RID: 7171
		public static string RpsSelectRps = "rps_select_rps";

		// Token: 0x04001C04 RID: 7172
		public static string RpsResult = "rps_result";

		// Token: 0x04001C05 RID: 7173
		public static string RpsChooseOrder = "rps_choose_order";

		// Token: 0x04001C06 RID: 7174
		public static string GauntletChooseBuff = "gauntlet_choose_buff";
	}
}
