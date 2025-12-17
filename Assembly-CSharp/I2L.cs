using System;
using Core;

// Token: 0x020000A7 RID: 167
public static class I2L
{
	// Token: 0x06000367 RID: 871 RVA: 0x0000CEE0 File Offset: 0x0000B0E0
	public static string SafeGet(string key, string defaultValue = null, string postfix = null)
	{
		L10NSystem instance = Locator<L10NSystem>.Instance;
		if (instance == null)
		{
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(postfix))
		{
			string key2 = key + "_" + postfix;
			string result;
			if (instance.TryGetText(key2, out result))
			{
				return result;
			}
		}
		string text = instance.GetText(key, LanguageCode.none);
		if (string.IsNullOrEmpty(text))
		{
			return defaultValue;
		}
		return text;
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x06000368 RID: 872 RVA: 0x0000CF32 File Offset: 0x0000B132
	public static string notice
	{
		get
		{
			return I2L.SafeGet("notice", "Notice", null);
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x06000369 RID: 873 RVA: 0x0000CF44 File Offset: 0x0000B144
	public static string info
	{
		get
		{
			return I2L.SafeGet("info", "Info", null);
		}
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x0600036A RID: 874 RVA: 0x0000CF56 File Offset: 0x0000B156
	public static string warning
	{
		get
		{
			return I2L.SafeGet("warning", "Warning", null);
		}
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x0600036B RID: 875 RVA: 0x0000CF68 File Offset: 0x0000B168
	public static string error
	{
		get
		{
			return I2L.SafeGet("error", "Error", null);
		}
	}

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x0600036C RID: 876 RVA: 0x0000CF7A File Offset: 0x0000B17A
	public static string success
	{
		get
		{
			return I2L.SafeGet("success", "Success", null);
		}
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x0600036D RID: 877 RVA: 0x0000CF8C File Offset: 0x0000B18C
	public static string exp_to_next_level
	{
		get
		{
			return I2L.SafeGet("exp_to_next_level", "<color=#FF9B00>{x}</color> EXP to unlock next reward", null);
		}
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x0600036E RID: 878 RVA: 0x0000CF9E File Offset: 0x0000B19E
	public static string unlock_all_reward_message
	{
		get
		{
			return I2L.SafeGet("unlock_all_reward_message", "You have unlocked all available rewards.", null);
		}
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x0600036F RID: 879 RVA: 0x0000CFB0 File Offset: 0x0000B1B0
	public static string unlock_at
	{
		get
		{
			return I2L.SafeGet("unlock_at", "Unlock at", null);
		}
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x06000370 RID: 880 RVA: 0x0000CFC2 File Offset: 0x0000B1C2
	public static string reward_received
	{
		get
		{
			return I2L.SafeGet("reward_received", "You have received", null);
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x06000371 RID: 881 RVA: 0x0000CFD4 File Offset: 0x0000B1D4
	public static string tap_to_close
	{
		get
		{
			return I2L.SafeGet("tap_to_close", "Tap to close", null);
		}
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x06000372 RID: 882 RVA: 0x0000CFE6 File Offset: 0x0000B1E6
	public static string tap_to_continue
	{
		get
		{
			return I2L.SafeGet("tap_to_continue", "Tap to continue", null);
		}
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x06000373 RID: 883 RVA: 0x0000CFF8 File Offset: 0x0000B1F8
	public static string app_dot_axie_title
	{
		get
		{
			return I2L.SafeGet("app_dot_axie_title", "App.Axie Shortcuts", null);
		}
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x06000374 RID: 884 RVA: 0x0000D00A File Offset: 0x0000B20A
	public static string atia_blessings
	{
		get
		{
			return I2L.SafeGet("atia_blessings", "Atia's Blessings", null);
		}
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x06000375 RID: 885 RVA: 0x0000D01C File Offset: 0x0000B21C
	public static string marketplace
	{
		get
		{
			return I2L.SafeGet("marketplace", "Marketplace", null);
		}
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x06000376 RID: 886 RVA: 0x0000D02E File Offset: 0x0000B22E
	public static string your_inventory
	{
		get
		{
			return I2L.SafeGet("your_inventory", "Your Inventory", null);
		}
	}

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x06000377 RID: 887 RVA: 0x0000D040 File Offset: 0x0000B240
	public static string portal
	{
		get
		{
			return I2L.SafeGet("portal", "Portal", null);
		}
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x06000378 RID: 888 RVA: 0x0000D052 File Offset: 0x0000B252
	public static string atia_blessings_desc
	{
		get
		{
			return I2L.SafeGet("atia_blessings_desc", "Pray to increase number of Moonshards earned from Ranked Battles.", null);
		}
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x06000379 RID: 889 RVA: 0x0000D064 File Offset: 0x0000B264
	public static string marketplace_desc
	{
		get
		{
			return I2L.SafeGet("marketplace_desc", "Discover and trade Axies, items, and more!", null);
		}
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x0600037A RID: 890 RVA: 0x0000D076 File Offset: 0x0000B276
	public static string your_inventory_desc
	{
		get
		{
			return I2L.SafeGet("your_inventory_desc", "Empower your Axie journey: Breed, gift, or release your Axies here. ", null);
		}
	}

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x0600037B RID: 891 RVA: 0x0000D088 File Offset: 0x0000B288
	public static string portal_desc
	{
		get
		{
			return I2L.SafeGet("portal_desc", "Your gateway to swift token deposits and withdrawals. ", null);
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x0600037C RID: 892 RVA: 0x0000D09A File Offset: 0x0000B29A
	public static string atia_blessings_button
	{
		get
		{
			return I2L.SafeGet("atia_blessings_button", "Pray", null);
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x0600037D RID: 893 RVA: 0x0000D0AC File Offset: 0x0000B2AC
	public static string marketplace_button
	{
		get
		{
			return I2L.SafeGet("marketplace_button", "Discover", null);
		}
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x0600037E RID: 894 RVA: 0x0000D0BE File Offset: 0x0000B2BE
	public static string your_inventory_button
	{
		get
		{
			return I2L.SafeGet("your_inventory_button", "Elevate", null);
		}
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x0600037F RID: 895 RVA: 0x0000D0D0 File Offset: 0x0000B2D0
	public static string portal_button
	{
		get
		{
			return I2L.SafeGet("portal_button", "Access", null);
		}
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x06000380 RID: 896 RVA: 0x0000D0E2 File Offset: 0x0000B2E2
	public static string win_number
	{
		get
		{
			return I2L.SafeGet("win_number", "Win: {number}", null);
		}
	}

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x06000381 RID: 897 RVA: 0x0000D0F4 File Offset: 0x0000B2F4
	public static string lose_number
	{
		get
		{
			return I2L.SafeGet("lose_number", "Lose: {number}", null);
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x06000382 RID: 898 RVA: 0x0000D106 File Offset: 0x0000B306
	public static string blessing_stack
	{
		get
		{
			return I2L.SafeGet("blessing_stack", "Level {stack}", null);
		}
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06000383 RID: 899 RVA: 0x0000D118 File Offset: 0x0000B318
	public static string download_confirm_title
	{
		get
		{
			return I2L.SafeGet("download_confirm_title", "Download Confirmation", null);
		}
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x06000384 RID: 900 RVA: 0x0000D12A File Offset: 0x0000B32A
	public static string download_confirm_content
	{
		get
		{
			return I2L.SafeGet("download_confirm_content", "This data will be downloaded.\n\nFile size: {size} MB", null);
		}
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x06000385 RID: 901 RVA: 0x0000D13C File Offset: 0x0000B33C
	public static string content_copied
	{
		get
		{
			return I2L.SafeGet("content_copied", "Content copied! You can now paste it to share with others.", null);
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000386 RID: 902 RVA: 0x0000D14E File Offset: 0x0000B34E
	public static string link_copied
	{
		get
		{
			return I2L.SafeGet("link_copied", "Link copied! You can now paste it to share with others.", null);
		}
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000387 RID: 903 RVA: 0x0000D160 File Offset: 0x0000B360
	public static string live_view_link_copied
	{
		get
		{
			return I2L.SafeGet("live_view_link_copied", "Link copied! You can now paste it to share this battle with others.", null);
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06000388 RID: 904 RVA: 0x0000D172 File Offset: 0x0000B372
	public static string replay_link_copied
	{
		get
		{
			return I2L.SafeGet("replay_link_copied", "Link copied! You can now paste it to share this battle with others.", null);
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x06000389 RID: 905 RVA: 0x0000D184 File Offset: 0x0000B384
	public static string confirm_esport_mode_on
	{
		get
		{
			return I2L.SafeGet("confirm_esport_mode_on", "Enter esports mode?\nYou can only challenge your friends, but can use any Runes and Charms from this Season.\nYour normal Axie configurations will be saved and restored when you exit esports mode", null);
		}
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x0600038A RID: 906 RVA: 0x0000D196 File Offset: 0x0000B396
	public static string confirm_esport_mode_off
	{
		get
		{
			return I2L.SafeGet("confirm_esport_mode_off", "Exit esports mode?\nYour normal Axie configurations will be restored.", null);
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x0600038B RID: 907 RVA: 0x0000D1A8 File Offset: 0x0000B3A8
	public static string delete_account
	{
		get
		{
			return I2L.SafeGet("delete_account", "Delete account", null);
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x0600038C RID: 908 RVA: 0x0000D1BA File Offset: 0x0000B3BA
	public static string delete_account_confirm
	{
		get
		{
			return I2L.SafeGet("delete_account_confirm", "You are requesting to delete your Origins accounts.\n\nThis process could take up to 60 days.\nDuring this time, you may change your mind by logging in again and choosing \"halt account deletion\".\n\nWould you like to proceed?", null);
		}
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x0600038D RID: 909 RVA: 0x0000D1CC File Offset: 0x0000B3CC
	public static string restore_account_confirm
	{
		get
		{
			return I2L.SafeGet("restore_account_confirm", "You are attempting to login with an account that is currently in the account deletion process.\nWould you like to halt account delation?", null);
		}
	}

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x0600038E RID: 910 RVA: 0x0000D1DE File Offset: 0x0000B3DE
	public static string restore_account_yes
	{
		get
		{
			return I2L.SafeGet("restore_account_yes", "Yes, halt account deletion", null);
		}
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x0600038F RID: 911 RVA: 0x0000D1F0 File Offset: 0x0000B3F0
	public static string restore_account_no
	{
		get
		{
			return I2L.SafeGet("restore_account_no", "No, continue with deletion", null);
		}
	}

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000390 RID: 912 RVA: 0x0000D202 File Offset: 0x0000B402
	public static string confirm_play_card_without_draw
	{
		get
		{
			return I2L.SafeGet("confirm_play_card_without_draw", "There are no cards left to draw. Continue to play this card?", null);
		}
	}

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x06000391 RID: 913 RVA: 0x0000D214 File Offset: 0x0000B414
	public static string play_card_without_draw
	{
		get
		{
			return I2L.SafeGet("play_card_without_draw", "There are no cards left to draw.", null);
		}
	}

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000392 RID: 914 RVA: 0x0000D226 File Offset: 0x0000B426
	public static string only_first_maxload_synced
	{
		get
		{
			return I2L.SafeGet("only_first_maxload_synced", "Only first {MaxLoad} Axies synced. Search temporary disabled.", null);
		}
	}

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x06000393 RID: 915 RVA: 0x0000D238 File Offset: 0x0000B438
	public static string equip_charm_disabled
	{
		get
		{
			return I2L.SafeGet("equip_charm_disabled", "Equipping Charms on this page is disabled", null);
		}
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x06000394 RID: 916 RVA: 0x0000D24A File Offset: 0x0000B44A
	public static string show_uncollected_card_disabled
	{
		get
		{
			return I2L.SafeGet("show_uncollected_card_disabled", "Showing uncollected Cards on this page is disabled", null);
		}
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x06000395 RID: 917 RVA: 0x0000D25C File Offset: 0x0000B45C
	public static string guide_total_axie_title
	{
		get
		{
			return I2L.SafeGet("Guide/guide_total_axie_title", "Load Total Axie Inventory", null);
		}
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x06000396 RID: 918 RVA: 0x0000D26E File Offset: 0x0000B46E
	public static string guide_total_axie_content
	{
		get
		{
			return I2L.SafeGet("Guide/guide_total_axie_content", "N/A", null);
		}
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x06000397 RID: 919 RVA: 0x0000D280 File Offset: 0x0000B480
	public static string realtime_replay
	{
		get
		{
			return I2L.SafeGet("realtime_replay", "Realtime Replay", null);
		}
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06000398 RID: 920 RVA: 0x0000D292 File Offset: 0x0000B492
	public static string noti_reward_deposit
	{
		get
		{
			return I2L.SafeGet("noti_reward_deposit", "New deposited items", null);
		}
	}

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x06000399 RID: 921 RVA: 0x0000D2A4 File Offset: 0x0000B4A4
	public static string noti_reward_withdraw
	{
		get
		{
			return I2L.SafeGet("noti_reward_withdraw", "Asset withdrawn", null);
		}
	}

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x0600039A RID: 922 RVA: 0x0000D2B6 File Offset: 0x0000B4B6
	public static string noti_reward_levelup
	{
		get
		{
			return I2L.SafeGet("noti_reward_levelup", "Level Up Rewards", null);
		}
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x0600039B RID: 923 RVA: 0x0000D2C8 File Offset: 0x0000B4C8
	public static string noti_reward_crafting_levelup
	{
		get
		{
			return I2L.SafeGet("noti_reward_crafting_levelup", "Crafting Level Up Rewards", null);
		}
	}

	// Token: 0x170000EB RID: 235
	// (get) Token: 0x0600039C RID: 924 RVA: 0x0000D2DA File Offset: 0x0000B4DA
	public static string noti_new_friend_accepted
	{
		get
		{
			return I2L.SafeGet("noti_new_friend_accepted", "New friend accepted your requested", null);
		}
	}

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x0600039D RID: 925 RVA: 0x0000D2EC File Offset: 0x0000B4EC
	public static string noti_new_friend_requested
	{
		get
		{
			return I2L.SafeGet("noti_new_friend_requested", "New friend request", null);
		}
	}

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x0600039E RID: 926 RVA: 0x0000D2FE File Offset: 0x0000B4FE
	public static string noti_axie_transferred_out
	{
		get
		{
			return I2L.SafeGet("noti_axie_transferred_out", "Axie {id} was transferred to someone else", null);
		}
	}

	// Token: 0x170000EE RID: 238
	// (get) Token: 0x0600039F RID: 927 RVA: 0x0000D310 File Offset: 0x0000B510
	public static string noti_axie_transferred_in
	{
		get
		{
			return I2L.SafeGet("noti_axie_transferred_in", "Axie {id} was transferred to you", null);
		}
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000D322 File Offset: 0x0000B522
	public static string noti_axie_delegated
	{
		get
		{
			return I2L.SafeGet("noti_axie_delegated", null, null);
		}
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000D330 File Offset: 0x0000B530
	public static string noti_axie_delegating
	{
		get
		{
			return I2L.SafeGet("noti_axie_delegating", null, null);
		}
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000D33E File Offset: 0x0000B53E
	public static string noti_axie_delegation_revoked
	{
		get
		{
			return I2L.SafeGet("noti_axie_delegation_revoked", null, null);
		}
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000D34C File Offset: 0x0000B54C
	public static string noti_asset_changed
	{
		get
		{
			return I2L.SafeGet("noti_asset_changed", "Assets changed", null);
		}
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000D35E File Offset: 0x0000B55E
	public static string noti_new_mail
	{
		get
		{
			return I2L.SafeGet("noti_new_mail", "You have new mail", null);
		}
	}

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x060003A5 RID: 933 RVA: 0x0000D370 File Offset: 0x0000B570
	public static string your_account_has_been_banned
	{
		get
		{
			return I2L.SafeGet("your_account_has_been_banned", "Your account has been banned by an administrator", null);
		}
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000D382 File Offset: 0x0000B582
	public static string crafting_levelup_title_one
	{
		get
		{
			return I2L.SafeGet("crafting_levelup_title_one", "Crafting Level\n{level}", null);
		}
	}

	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x060003A7 RID: 935 RVA: 0x0000D394 File Offset: 0x0000B594
	public static string crafting_levelup_title
	{
		get
		{
			return I2L.SafeGet("crafting_levelup_title", "Crafting Level Up", null);
		}
	}

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000D3A6 File Offset: 0x0000B5A6
	public static string more_utility_slots
	{
		get
		{
			return I2L.SafeGet("more_utility_slots", "New {number} utility slots", null);
		}
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x060003A9 RID: 937 RVA: 0x0000D3B8 File Offset: 0x0000B5B8
	public static string disenchant_reduction_rule
	{
		get
		{
			return I2L.SafeGet("disenchant_reduction_rule", "You gain {percent} less Materials when disenchanting Runes/Charms of this Season", null);
		}
	}

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x060003AA RID: 938 RVA: 0x0000D3CA File Offset: 0x0000B5CA
	public static string lock_scholar_craft
	{
		get
		{
			return I2L.SafeGet("lock_scholar_craft", "You are disabling to craft item using SLP and disenchant Rune/Charm.\nVisit Marketplace to turn it on.", null);
		}
	}

	// Token: 0x170000FA RID: 250
	// (get) Token: 0x060003AB RID: 939 RVA: 0x0000D3DC File Offset: 0x0000B5DC
	public static string you_were_banned_until
	{
		get
		{
			return I2L.SafeGet("you_were_banned_until", "You were banned until\n{time}", null);
		}
	}

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x060003AC RID: 940 RVA: 0x0000D3EE File Offset: 0x0000B5EE
	public static string rune
	{
		get
		{
			return I2L.SafeGet("rune", "Rune", null);
		}
	}

	// Token: 0x170000FC RID: 252
	// (get) Token: 0x060003AD RID: 941 RVA: 0x0000D400 File Offset: 0x0000B600
	public static string lunar_tribute_free_desc
	{
		get
		{
			return I2L.SafeGet("lunar_tribute_free_desc", "\n<color=#aede93>Your first card will be free because you go first</color>", null);
		}
	}

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x060003AE RID: 942 RVA: 0x0000D412 File Offset: 0x0000B612
	public static string wait_for_ready_title
	{
		get
		{
			return I2L.SafeGet("wait_for_ready_title", "Waiting for your opponent", null);
		}
	}

	// Token: 0x170000FE RID: 254
	// (get) Token: 0x060003AF RID: 943 RVA: 0x0000D424 File Offset: 0x0000B624
	public static string wait_for_ready_message
	{
		get
		{
			return I2L.SafeGet("wait_for_ready_message", "If your opponent disconnected, this match will be canceled.", null);
		}
	}

	// Token: 0x170000FF RID: 255
	// (get) Token: 0x060003B0 RID: 944 RVA: 0x0000D436 File Offset: 0x0000B636
	public static string game_canceled
	{
		get
		{
			return I2L.SafeGet("game_canceled", "The game was canceled. Return to Arena.", null);
		}
	}

	// Token: 0x17000100 RID: 256
	// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000D448 File Offset: 0x0000B648
	public static string lunar_tribute_title
	{
		get
		{
			return I2L.SafeGet("lunar_tribute_title", "Each card cost {epc} Energy(s)", null);
		}
	}

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x060003B2 RID: 946 RVA: 0x0000D45A File Offset: 0x0000B65A
	public static string lunar_tribute_desc
	{
		get
		{
			return I2L.SafeGet("lunar_tribute_desc", "Selected card will be brought back to the top of the Draw pile", null);
		}
	}

	// Token: 0x17000102 RID: 258
	// (get) Token: 0x060003B3 RID: 947 RVA: 0x0000D46C File Offset: 0x0000B66C
	public static string confirm_no_card_to_select
	{
		get
		{
			return I2L.SafeGet("confirm_no_card_to_select", "There isn't any card left to draw. Still play this card?", null);
		}
	}

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000D47E File Offset: 0x0000B67E
	public static string restart_to_apply_changes
	{
		get
		{
			return I2L.SafeGet("restart_to_apply_changes", "Restart to apply changes?", null);
		}
	}

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000D490 File Offset: 0x0000B690
	public static string restart_to_apply_new_assets
	{
		get
		{
			return I2L.SafeGet("restart_to_apply_new_assets", "New asset found, please restart to apply.", null);
		}
	}

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000D4A2 File Offset: 0x0000B6A2
	public static string notice_reject_password
	{
		get
		{
			return I2L.SafeGet("notice_reject_password", "<align=left>Your register had been reject because of:", null);
		}
	}

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000D4B4 File Offset: 0x0000B6B4
	public static string notice_reject_password_number
	{
		get
		{
			return I2L.SafeGet("notice_reject_password_number", "<space=1em>. The password doesn't contain a number.", null);
		}
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000D4C6 File Offset: 0x0000B6C6
	public static string notice_reject_password_letter
	{
		get
		{
			return I2L.SafeGet("notice_reject_password_letter", "<space=1em>. The password doesn't contain at least 1 lowercase letter and 1 uppercase letter.", null);
		}
	}

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
	public static string notice_reject_password_special_character
	{
		get
		{
			return I2L.SafeGet("notice_reject_password_special_character", "<space=1em>. The password doesn't contain a special character.", null);
		}
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x060003BA RID: 954 RVA: 0x0000D4EA File Offset: 0x0000B6EA
	public static string notice_reject_password_length
	{
		get
		{
			return I2L.SafeGet("notice_reject_password_length", "<space=1em>. The password have less 8 than character.", null);
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x060003BB RID: 955 RVA: 0x0000D4FC File Offset: 0x0000B6FC
	public static string notice_reject_invalid_email
	{
		get
		{
			return I2L.SafeGet("notice_reject_invalid_email", "<space=1em>. Invalid email address", null);
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x060003BC RID: 956 RVA: 0x0000D50E File Offset: 0x0000B70E
	public static string title_password_requirements
	{
		get
		{
			return I2L.SafeGet("title_password_requirements", "Password Requirements", null);
		}
	}

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x060003BD RID: 957 RVA: 0x0000D520 File Offset: 0x0000B720
	public static string content_password_requirements
	{
		get
		{
			return I2L.SafeGet("content_password_requirements", "<align=left><space=1em>. Contain at least 8 characters.\n<space=1em>. Contain at least 1 lowercase and 1 uppercase letter.\n<space=1em>. Contain at least 1 number.\n<space=1em>. Contain at least 8 characters.", null);
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x060003BE RID: 958 RVA: 0x0000D532 File Offset: 0x0000B732
	public static string expires_when_next_season_starts
	{
		get
		{
			return I2L.SafeGet("expires_when_next_season_starts", "Expires when next Season starts", null);
		}
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x060003BF RID: 959 RVA: 0x0000D544 File Offset: 0x0000B744
	public static string resets_when_next_season_starts
	{
		get
		{
			return I2L.SafeGet("resets_when_next_season_starts", "Resets when next Season starts", null);
		}
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000D556 File Offset: 0x0000B756
	public static string tooltip_end_season_warning
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip_end_season_warning", "", null);
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x060003C1 RID: 961 RVA: 0x0000D568 File Offset: 0x0000B768
	public static string title_off_season
	{
		get
		{
			return I2L.SafeGet("title_off_season", "Off-Season {season}", null);
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000D57A File Offset: 0x0000B77A
	public static string ended
	{
		get
		{
			return I2L.SafeGet("ended", "Ended", null);
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x060003C3 RID: 963 RVA: 0x0000D58C File Offset: 0x0000B78C
	public static string notice_off_season_reward
	{
		get
		{
			return I2L.SafeGet("notice_off_season_reward", "You no longer obtain Season's First-time Rewards when reaching certain Ranks during Off-Season.", null);
		}
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000D59E File Offset: 0x0000B79E
	public static string tooltip_menu_news
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip_menu_news", "News", null);
		}
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000D5B0 File Offset: 0x0000B7B0
	public static string content_notice_lock_axie
	{
		get
		{
			return I2L.SafeGet("content_notice_lock_axie", "<align=left>This Axie is gifted recently to you.\n\nIt can't join <color=#FFE500>PVP Ranked Matches</color> and won't be counted for <color=#FFE500>Stamina</color> and <color=#FFE500>Ronin Spirit Buff</color> util <color=#FFE500>0:00UTC-{time}</color>", null);
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000D5C2 File Offset: 0x0000B7C2
	public static string content_notice_lock_axie_pvp
	{
		get
		{
			return I2L.SafeGet("content_notice_lock_axie_pvp", "<align=left> Your current team contains Axie(s) that are gifted recently and can't join PVP Ranked Matches until <color=#FFE500>0:00UTC-{time}</color>\n\nYou can remove the gifted Axie in your team or change another team to play Ranked Mode", null);
		}
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000D5D4 File Offset: 0x0000B7D4
	public static string tooltip_banned_axie
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip_banned_axie", "This Axie has been banned and cannot be used in any activities", null);
		}
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000D5E6 File Offset: 0x0000B7E6
	public static string tooltip_banned_account
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip_banned_account", "This account has been banned by an administrator", null);
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
	public static string content_notice_ban_axie
	{
		get
		{
			return I2L.SafeGet("content_notice_ban_axie", "<align=left>This Axie has been banned and cannot be used in any activities.\nUnbanned on: <color=#FFE500>{time} (UTC)</color>", null);
		}
	}

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x060003CA RID: 970 RVA: 0x0000D60A File Offset: 0x0000B80A
	public static string content_notice_ban_axie_battle
	{
		get
		{
			return I2L.SafeGet("content_notice_ban_axie_battle", "Cannot join any battle!\nYour Axie(s) are banned.", null);
		}
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x060003CB RID: 971 RVA: 0x0000D61C File Offset: 0x0000B81C
	public static string content_notice_expire_rune_charm_battle
	{
		get
		{
			return I2L.SafeGet("content_notice_expire_rune_charm_battle", "Cannot join any battle!\nYour Axie(s) are equipping Expired Rune/Charm.", null);
		}
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x060003CC RID: 972 RVA: 0x0000D62E File Offset: 0x0000B82E
	public static string title_cannnot_play
	{
		get
		{
			return I2L.SafeGet("title_cannnot_play", "Cannot play", null);
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x060003CD RID: 973 RVA: 0x0000D640 File Offset: 0x0000B840
	public static string text_team_contains_unavailable_axie
	{
		get
		{
			return I2L.SafeGet("text_team_contains_unavailable_axie", null, null);
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x060003CE RID: 974 RVA: 0x0000D64E File Offset: 0x0000B84E
	public static string go_to_teams
	{
		get
		{
			return I2L.SafeGet("go_to_teams", "", null);
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x060003CF RID: 975 RVA: 0x0000D660 File Offset: 0x0000B860
	public static string content_notice_ban_account_battle
	{
		get
		{
			return I2L.SafeGet("content_notice_ban_account_battle", "Cannot join any battle!\nYour account has been banned by an administrator.", null);
		}
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000D672 File Offset: 0x0000B872
	public static string content_notice_out_of_material
	{
		get
		{
			return I2L.SafeGet("content_notice_out_of_material", "", null);
		}
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x060003D1 RID: 977 RVA: 0x0000D684 File Offset: 0x0000B884
	public static string title_verify_authen
	{
		get
		{
			return I2L.SafeGet("title_verify_authen", "2-Step Verification", null);
		}
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000D696 File Offset: 0x0000B896
	public static string content_verify_authen
	{
		get
		{
			return I2L.SafeGet("content_verify_authen", "Get a verification code from the <b>Autheniticator</b> app", null);
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x060003D3 RID: 979 RVA: 0x0000D6A8 File Offset: 0x0000B8A8
	public static string enter
	{
		get
		{
			return I2L.SafeGet("enter", "Enter", null);
		}
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000D6BA File Offset: 0x0000B8BA
	public static string learn_more
	{
		get
		{
			return I2L.SafeGet("learn_more", "Learn More", null);
		}
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x060003D5 RID: 981 RVA: 0x0000D6CC File Offset: 0x0000B8CC
	public static string end_after
	{
		get
		{
			return I2L.SafeGet("end_after", "End after: <b><color=#FFE500>{time}", null);
		}
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000D6DE File Offset: 0x0000B8DE
	public static string contest_point
	{
		get
		{
			return I2L.SafeGet("contest_point", "CPoint: <b><color=#FFE500>{point}", null);
		}
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000D6F0 File Offset: 0x0000B8F0
	public static string contest_time_format
	{
		get
		{
			return I2L.SafeGet("contest_time_format", "{time} UTC", null);
		}
	}

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000D702 File Offset: 0x0000B902
	public static string no_battle_log
	{
		get
		{
			return I2L.SafeGet("no_battle_log", "You don't have any match history", null);
		}
	}

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x060003D9 RID: 985 RVA: 0x0000D714 File Offset: 0x0000B914
	public static string lost_by_surrendered
	{
		get
		{
			return I2L.SafeGet("lost_by_surrendered", "SURRENDERED", null);
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x060003DA RID: 986 RVA: 0x0000D726 File Offset: 0x0000B926
	public static string lost_by_afk
	{
		get
		{
			return I2L.SafeGet("lost_by_afk", "AFK", null);
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x060003DB RID: 987 RVA: 0x0000D738 File Offset: 0x0000B938
	public static string detect_multiple_instances
	{
		get
		{
			return I2L.SafeGet("detect_multiple_instances", "We detect multiple instances of the app are running!", null);
		}
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x060003DC RID: 988 RVA: 0x0000D74A File Offset: 0x0000B94A
	public static string reject_all_friend_requests_message
	{
		get
		{
			return I2L.SafeGet("reject_all_friend_requests_message", "Would you like to reject all friend requests?", null);
		}
	}

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x060003DD RID: 989 RVA: 0x0000D75C File Offset: 0x0000B95C
	public static string accept_all_friend_requests_confirm
	{
		get
		{
			return I2L.SafeGet("accept_all_friend_requests_confirm", "Would you like to accept all friend requests?", null);
		}
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x060003DE RID: 990 RVA: 0x0000D76E File Offset: 0x0000B96E
	public static string no_card_to_keep
	{
		get
		{
			return I2L.SafeGet("no_card_to_keep", "No card to keep", null);
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x060003DF RID: 991 RVA: 0x0000D780 File Offset: 0x0000B980
	public static string season_milestone_reward_tab
	{
		get
		{
			return I2L.SafeGet("season_milestone_reward_tab", "Week {number} Rewards", null);
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000D792 File Offset: 0x0000B992
	public static string season_milestone_reward_duration_left
	{
		get
		{
			return I2L.SafeGet("season_milestone_reward_duration_left", "<color=#6BDDC8>{era} end in {time}</color>", null);
		}
	}

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x060003E1 RID: 993 RVA: 0x0000D7A4 File Offset: 0x0000B9A4
	public static string end_of_season_reward
	{
		get
		{
			return I2L.SafeGet("end_of_season_reward", "End-of-season Reward", null);
		}
	}

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000D7B6 File Offset: 0x0000B9B6
	public static string season_milestone_reward_passed
	{
		get
		{
			return I2L.SafeGet("season_milestone_reward_passed", "<color=#FF9B00>{era} has finished, its rewards will be sent when the Season ends</color>", null);
		}
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000D7C8 File Offset: 0x0000B9C8
	public static string season_first_time_reward
	{
		get
		{
			return I2L.SafeGet("season_first_time_reward", "First Time Rewards", null);
		}
	}

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000D7DA File Offset: 0x0000B9DA
	public static string off_season_description
	{
		get
		{
			return I2L.SafeGet("off_season_description", "<color=#FF4949>Off-season doesn't have its own rewards</color>", null);
		}
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000D7EC File Offset: 0x0000B9EC
	public static string season_first_time_reward_description
	{
		get
		{
			return I2L.SafeGet("season_first_time_reward_description", "<color=#FF9B00>Reward will be sent once the next rank is obtained</color>", null);
		}
	}

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000D7FE File Offset: 0x0000B9FE
	public static string end_of_season_reward_duration
	{
		get
		{
			return I2L.SafeGet("end_of_season_reward_duration", "<color=#6BDDC8>End of Seasoon Rewards end in {time}</color>", null);
		}
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x060003E7 RID: 999 RVA: 0x0000D810 File Offset: 0x0000BA10
	public static string season_first_time_reward_popup_title
	{
		get
		{
			return I2L.SafeGet("season_first_time_reward_popup_title", "{rank} Rewards", null);
		}
	}

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000D822 File Offset: 0x0000BA22
	public static string season_first_time_reward_popup_description
	{
		get
		{
			return I2L.SafeGet("season_first_time_reward_popup_description", "You have claimed these rewards", null);
		}
	}

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0000D834 File Offset: 0x0000BA34
	public static string energy_text
	{
		get
		{
			return I2L.SafeGet("energy_text", "{energy}<size=50%>/<font=\"NotoSans-Bold SDF\" material=\"NotoSans-Bold SDF Thick Stroke Blue\"><color=#FFC700>{energy_per_turn}", null);
		}
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000D846 File Offset: 0x0000BA46
	public static string new_turn_gain_extra_card
	{
		get
		{
			return I2L.SafeGet("new_turn_gain_extra_card", "{number} extra card draw", null);
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x060003EB RID: 1003 RVA: 0x0000D858 File Offset: 0x0000BA58
	public static string utility_slot_unlocks_in
	{
		get
		{
			return I2L.SafeGet("utility_slot_unlocks_in", "UNLOCKS IN {span}", null);
		}
	}

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000D86A File Offset: 0x0000BA6A
	public static string tooltip_crafting_pity
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip_crafting_pity", "Pity system: Craft more to increase your chances of obtaining Mystic Runes/Charms.\n", null);
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x060003ED RID: 1005 RVA: 0x0000D87C File Offset: 0x0000BA7C
	public static string tooltip_item_undisenchantable
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip_item_undisenchantable", "<nobr><b>This item is <color=#ff0000>undisenchantable</color></b>\n", null);
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000D88E File Offset: 0x0000BA8E
	public static string first_time_reward_passed
	{
		get
		{
			return I2L.SafeGet("first_time_reward_passed", "<color=#FF9B00>The Season has ended, you cannot unlock locked ones anymore</color>", null);
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x060003EF RID: 1007 RVA: 0x0000D8A0 File Offset: 0x0000BAA0
	public static string end_of_season_reward_passed
	{
		get
		{
			return I2L.SafeGet("end_of_season_reward_passed", "<color=#FF9B00>The Season has ended, its rewards will be sent when soon</color>", null);
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000D8B2 File Offset: 0x0000BAB2
	public static string content_notice_lock_axie_playable_at
	{
		get
		{
			return I2L.SafeGet("content_notice_lock_axie_playable_at", "<align=left>This Axie is gifted recently to you.\n\nIt can't join <color=#FFE500>PVP Ranked Matches</color> and won't be counted for <color=#FFE500>Stamina</color> and <color=#FFE500>Ronin Spirit Buff</color> until <color=#FFE500>{time}</color>", null);
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0000D8C4 File Offset: 0x0000BAC4
	public static string incremental_leaderboard_rare_era
	{
		get
		{
			return I2L.SafeGet("incremental_leaderboard_rare_era", "Rare Era", null);
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0000D8D6 File Offset: 0x0000BAD6
	public static string incremental_leaderboard_epic_era
	{
		get
		{
			return I2L.SafeGet("incremental_leaderboard_epic_era", "Epic Era", null);
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
	public static string incremental_leaderboard_mystic_era
	{
		get
		{
			return I2L.SafeGet("incremental_leaderboard_mystic_era", "Mystic Era", null);
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0000D8FA File Offset: 0x0000BAFA
	public static string incremental_leaderboard_final_era
	{
		get
		{
			return I2L.SafeGet("incremental_leaderboard_final_era", "Final Era", null);
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0000D90C File Offset: 0x0000BB0C
	public static string day_x
	{
		get
		{
			return I2L.SafeGet("day_x", "Day {x}", null);
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0000D91E File Offset: 0x0000BB1E
	public static string event_login_welcome_gift_popup_title
	{
		get
		{
			return I2L.SafeGet("event_login_welcome_gift_popup_title", "{x} Days Welcome Gift", null);
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0000D930 File Offset: 0x0000BB30
	public static string event_hub_rank_entry
	{
		get
		{
			return I2L.SafeGet("event_hub_rank_entry", "<b>{rank}</b>  {name}", null);
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0000D942 File Offset: 0x0000BB42
	public static string event_hub_contest_point
	{
		get
		{
			return I2L.SafeGet("event_hub_contest_point", "{pts} PTS", null);
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000D954 File Offset: 0x0000BB54
	public static string event_hub_ended
	{
		get
		{
			return I2L.SafeGet("event_hub_ended", "<color=#EA524A>Ended {time} day(s) ago", null);
		}
	}

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x060003FA RID: 1018 RVA: 0x0000D966 File Offset: 0x0000BB66
	public static string event_hub_mission_event
	{
		get
		{
			return I2L.SafeGet("event_hub_mission_event", "Event", null);
		}
	}

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000D978 File Offset: 0x0000BB78
	public static string event_hub_rank
	{
		get
		{
			return I2L.SafeGet("event_hub_rank", "Rank {rank}", null);
		}
	}

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000D98A File Offset: 0x0000BB8A
	public static string event_hub_rank_range
	{
		get
		{
			return I2L.SafeGet("event_hub_rank_range", "Rank {from} - {to}", null);
		}
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x060003FD RID: 1021 RVA: 0x0000D99C File Offset: 0x0000BB9C
	public static string event_hub_rank_you
	{
		get
		{
			return I2L.SafeGet("event_hub_rank_you", "You", null);
		}
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000D9AE File Offset: 0x0000BBAE
	public static string event_hub_no_leaderboard
	{
		get
		{
			return I2L.SafeGet("event_hub_no_leaderboard", "No leaderboard in this contest!", null);
		}
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000D9C0 File Offset: 0x0000BBC0
	public static string event_hub_no_contest
	{
		get
		{
			return I2L.SafeGet("event_hub_no_contest", "No running contests at the moment!", null);
		}
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000D9D2 File Offset: 0x0000BBD2
	public static string event_hub_end_after
	{
		get
		{
			return I2L.SafeGet("event_hub_end_after", "Ends after: <b><color=#FFE500>{time}", null);
		}
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000D9E4 File Offset: 0x0000BBE4
	public static string event_hub_milestone_title
	{
		get
		{
			return I2L.SafeGet("event_hub_milestone_title", "Milestone {num}", null);
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000D9F6 File Offset: 0x0000BBF6
	public static string event_hub_milestone_desc
	{
		get
		{
			return I2L.SafeGet("event_hub_milestone_desc", "Earn {num} Contest Point(s)", null);
		}
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000DA08 File Offset: 0x0000BC08
	public static string mission_hub_mission_bonus
	{
		get
		{
			return I2L.SafeGet("Mission/mission_hub_mission_bonus", "Bonus", null);
		}
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000DA1A File Offset: 0x0000BC1A
	public static string mission_hub_mission_title
	{
		get
		{
			return I2L.SafeGet("Mission/mission_hub_mission_title", "{type} Missions", null);
		}
	}

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000DA2C File Offset: 0x0000BC2C
	public static string mission_hub_mission_completed
	{
		get
		{
			return I2L.SafeGet("Mission/mission_completed", "Completed", null);
		}
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000DA3E File Offset: 0x0000BC3E
	public static string mission_hub_click_to_claim
	{
		get
		{
			return I2L.SafeGet("Mission/mission_hub_click_to_claim", "Claim your rewards", null);
		}
	}

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000DA50 File Offset: 0x0000BC50
	public static string mission_hub_milestone_reset
	{
		get
		{
			return I2L.SafeGet("Mission/mission_hub_milestone_reset", "Resets in {day}", null);
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x06000408 RID: 1032 RVA: 0x0000DA62 File Offset: 0x0000BC62
	public static string mission_hub_milestone_title
	{
		get
		{
			return I2L.SafeGet("Mission/mission_hub_milestone_title", "Milestone {num}", null);
		}
	}

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000DA74 File Offset: 0x0000BC74
	public static string mission_hub_milestone_info
	{
		get
		{
			return I2L.SafeGet("Mission/mission_hub_milestone_info", "Earn {num} {type} Point(s)", null);
		}
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000DA86 File Offset: 0x0000BC86
	public static string mission_hub_no_mission
	{
		get
		{
			return I2L.SafeGet("Mission/mission_hub_no_mission", "You don't have any available missions", null);
		}
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000DA98 File Offset: 0x0000BC98
	public static string mission_hub_no_milestone
	{
		get
		{
			return I2L.SafeGet("Mission/mission_hub_no_milestone", "No available milestones", null);
		}
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000DAAA File Offset: 0x0000BCAA
	public static string mission_hub_name_and_desc
	{
		get
		{
			return I2L.SafeGet("Mission/mission_hub_name_and_desc", "<color=#985707>{name}</color>\n<size=85%>{desc}", null);
		}
	}

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000DABC File Offset: 0x0000BCBC
	public static string mission_hub_end_after
	{
		get
		{
			return I2L.SafeGet("Mission/mission_countdown", "Ends after: <b><color=#FFE500>{time}", null);
		}
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x0600040E RID: 1038 RVA: 0x0000DACE File Offset: 0x0000BCCE
	public static string daily_reward_duration
	{
		get
		{
			return I2L.SafeGet("daily_reward_duration", "{startMonth}/{startDay} - {endMonth}/{endDay}", null);
		}
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000DAE0 File Offset: 0x0000BCE0
	public static string tooltip_friend_live_view
	{
		get
		{
			return I2L.SafeGet("tooltip_friend_live_view", "Live view", null);
		}
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000DAF2 File Offset: 0x0000BCF2
	public static string tooltip_friend_chat
	{
		get
		{
			return I2L.SafeGet("tooltip_friend_chat", "Chat", null);
		}
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000DB04 File Offset: 0x0000BD04
	public static string tooltip_friend_challenge
	{
		get
		{
			return I2L.SafeGet("tooltip_friend_challenge", "Challenge", null);
		}
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000DB16 File Offset: 0x0000BD16
	public static string tooltip_share_replay
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip_share_replay", "Copy the link of the replay of this match for sharing", null);
		}
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x06000413 RID: 1043 RVA: 0x0000DB28 File Offset: 0x0000BD28
	public static string error_resources_notFound
	{
		get
		{
			return I2L.SafeGet("Errors/error.status.ERR_RESOURCE_NOT_FOUND", "Resource not found", null);
		}
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000DB3A File Offset: 0x0000BD3A
	public static string watch
	{
		get
		{
			return I2L.SafeGet("watch", "Watch", null);
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000DB4C File Offset: 0x0000BD4C
	public static string upgrade_starter_reward_description
	{
		get
		{
			return I2L.SafeGet("upgrade_starter_reward_description", null, null);
		}
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06000416 RID: 1046 RVA: 0x0000DB5A File Offset: 0x0000BD5A
	public static string upgrade_completed
	{
		get
		{
			return I2L.SafeGet("upgrade_completed", null, null);
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000DB68 File Offset: 0x0000BD68
	public static string awaken_succeed
	{
		get
		{
			return I2L.SafeGet("awaken_succeed", null, null);
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000DB76 File Offset: 0x0000BD76
	public static string tooltip_event_point_name
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip.name.contest_point", "Contest Point", null);
		}
	}

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x06000419 RID: 1049 RVA: 0x0000DB88 File Offset: 0x0000BD88
	public static string tooltip_event_point_desc
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip.description.contest_point", "Used to claim Contest milestone rewards", null);
		}
	}

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000DB9A File Offset: 0x0000BD9A
	public static string tooltip_mission_daily_name
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip.name.mission_daily_point", "Daily Point", null);
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000DBAC File Offset: 0x0000BDAC
	public static string tooltip_mission_daily_desc
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip.description.mission_daily_point", "Used to claim Daily milestone rewards", null);
		}
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000DBBE File Offset: 0x0000BDBE
	public static string tooltip_mission_weekly_name
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip.name.mission_weekly_point", "Weekly Point", null);
		}
	}

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000DBD0 File Offset: 0x0000BDD0
	public static string tooltip_mission_weekly_desc
	{
		get
		{
			return I2L.SafeGet("Tooltip/tooltip.description.mission_weekly_point", "Used to claim Weekly milestone rewards", null);
		}
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x0600041E RID: 1054 RVA: 0x0000DBE2 File Offset: 0x0000BDE2
	public static string noti_live_view_player_join
	{
		get
		{
			return I2L.SafeGet("noti_live_view_player_join", "<b>{Name}</b> starts watching.", null);
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x0600041F RID: 1055 RVA: 0x0000DBF4 File Offset: 0x0000BDF4
	public static string noti_live_view_admin_join
	{
		get
		{
			return I2L.SafeGet("noti_live_view_admin_join", "<b>{Name}</b> [admin] starts watching.", null);
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000DC06 File Offset: 0x0000BE06
	public static string noti_live_view_player_leave
	{
		get
		{
			return I2L.SafeGet("noti_live_view_player_leave", "<b>{Name}</b> stops watching.", null);
		}
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000DC18 File Offset: 0x0000BE18
	public static string noti_live_view_admin_leave
	{
		get
		{
			return I2L.SafeGet("noti_live_view_admin_leave", "<b>{Name}</b> [admin] stops watching.", null);
		}
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06000422 RID: 1058 RVA: 0x0000DC2A File Offset: 0x0000BE2A
	public static string gauntlet_mode_condition
	{
		get
		{
			return I2L.SafeGet("gauntlet_mode_condition", "Unlock condition: {Rank}{Tier}", null);
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000DC3C File Offset: 0x0000BE3C
	public static string popup_gauntlet_mode_join_description
	{
		get
		{
			return I2L.SafeGet("popup_gauntlet_mode_join_description", "Spend {quantity} {item} to join Gauntlet\nDo you agree?", null);
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x06000424 RID: 1060 RVA: 0x0000DC4E File Offset: 0x0000BE4E
	public static string gauntlet_completed
	{
		get
		{
			return I2L.SafeGet("gauntlet_completed", "Completed", null);
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000DC60 File Offset: 0x0000BE60
	public static string confirm_surrender_no_reward
	{
		get
		{
			return I2L.SafeGet("confirm_surrender_no_reward", "<align=\"left\">\nYou will lose all of your battle participate rewards if:<indent=5%>\n* Team HP >25%\n* Turn <15\n* or Play less than X cards\n</indent></align>", null);
		}
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06000426 RID: 1062 RVA: 0x0000DC72 File Offset: 0x0000BE72
	public static string afk_timer_max
	{
		get
		{
			return I2L.SafeGet("afk_timer_max", "MAX", null);
		}
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06000427 RID: 1063 RVA: 0x0000DC84 File Offset: 0x0000BE84
	public static string tooltip_expires_at
	{
		get
		{
			return I2L.SafeGet("tooltip_expires_at", "Expires at <color=#ff0000>{time} UTC</color>", null);
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x06000428 RID: 1064 RVA: 0x0000DC96 File Offset: 0x0000BE96
	public static string tooltip_expires_after
	{
		get
		{
			return I2L.SafeGet("tooltip_expires_after", "Expires after <color=#ff0000>{time}</color>", null);
		}
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x06000429 RID: 1065 RVA: 0x0000DCA8 File Offset: 0x0000BEA8
	public static string battle_reward_timeout
	{
		get
		{
			return I2L.SafeGet("battle_reward_timeout", "Battle reward timeout!", null);
		}
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000DCBA File Offset: 0x0000BEBA
	public static string available_after
	{
		get
		{
			return I2L.SafeGet("available_after", "Available after <color=#ff0000>{time} UTC</color>", null);
		}
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x0600042B RID: 1067 RVA: 0x0000DCCC File Offset: 0x0000BECC
	public static string free
	{
		get
		{
			return I2L.SafeGet("free", "FREE", null);
		}
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000DCDE File Offset: 0x0000BEDE
	public static string use_axp_potion
	{
		get
		{
			return I2L.SafeGet("use_axp_potion", "Use", null);
		}
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x0600042D RID: 1069 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
	public static string booster_success_title
	{
		get
		{
			return I2L.SafeGet("booster_success_title", "{name} used", null);
		}
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x0600042E RID: 1070 RVA: 0x0000DD02 File Offset: 0x0000BF02
	public static string booster_time_left
	{
		get
		{
			return I2L.SafeGet("booster_time_left", "Time left: <color=#9BD100>{duration}</color>", null);
		}
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x0600042F RID: 1071 RVA: 0x0000DD14 File Offset: 0x0000BF14
	public static string booster_time_left_in_use
	{
		get
		{
			return I2L.SafeGet("booster_time_left_in_use", "Current in use. Time left: <color=#9BD100>{duration}</color>", null);
		}
	}

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x06000430 RID: 1072 RVA: 0x0000DD26 File Offset: 0x0000BF26
	public static string confirm_block_user
	{
		get
		{
			return I2L.SafeGet("confirm_block_user", "Are you sure you want to block <color=#EE9B00>{name}</color>?\nThis will also remove them from your friend list.", null);
		}
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000DD38 File Offset: 0x0000BF38
	public static string confirm_unblock_user
	{
		get
		{
			return I2L.SafeGet("confirm_unblock_user", "Unblock <color=#EE9B00>{name}</color>?", null);
		}
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06000432 RID: 1074 RVA: 0x0000DD4A File Offset: 0x0000BF4A
	public static string block
	{
		get
		{
			return I2L.SafeGet("block", "Block", null);
		}
	}

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06000433 RID: 1075 RVA: 0x0000DD5C File Offset: 0x0000BF5C
	public static string unblock
	{
		get
		{
			return I2L.SafeGet("unblock", "Unblock", null);
		}
	}

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06000434 RID: 1076 RVA: 0x0000DD6E File Offset: 0x0000BF6E
	public static string block_friend
	{
		get
		{
			return I2L.SafeGet("block_friend", "Block friend", null);
		}
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06000435 RID: 1077 RVA: 0x0000DD80 File Offset: 0x0000BF80
	public static string block_player
	{
		get
		{
			return I2L.SafeGet("block_player", "Block Player", null);
		}
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06000436 RID: 1078 RVA: 0x0000DD92 File Offset: 0x0000BF92
	public static string remove_friend
	{
		get
		{
			return I2L.SafeGet("remove_friend", "Remove friend", null);
		}
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000DDA4 File Offset: 0x0000BFA4
	public static string your_blacklist_number
	{
		get
		{
			return I2L.SafeGet("your_blacklist_number", "You have blocked <color=#EE9B00>{number}</color> players.", null);
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x06000438 RID: 1080 RVA: 0x0000DDB6 File Offset: 0x0000BFB6
	public static string collectible_leaderboard
	{
		get
		{
			return I2L.SafeGet("collectible_leaderboard", "Collectible Leaderboard", null);
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x06000439 RID: 1081 RVA: 0x0000DDC8 File Offset: 0x0000BFC8
	public static string season_leaderboard
	{
		get
		{
			return I2L.SafeGet("season_leaderboard", "Season Leaderboard", null);
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x0600043A RID: 1082 RVA: 0x0000DDDA File Offset: 0x0000BFDA
	public static string no_available_leaderboard
	{
		get
		{
			return I2L.SafeGet("no_available_leaderboard", "No available leaderboard", null);
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x0600043B RID: 1083 RVA: 0x0000DDEC File Offset: 0x0000BFEC
	public static string collectible_ends_after
	{
		get
		{
			return I2L.SafeGet("collectible_ends_after", I2L.event_hub_end_after, null);
		}
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x0600043C RID: 1084 RVA: 0x0000DDFE File Offset: 0x0000BFFE
	public static string profile_badges
	{
		get
		{
			return I2L.SafeGet("profile_badges", "Badges <color=#EE9B00><b>{total}", null);
		}
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x0600043D RID: 1085 RVA: 0x0000DE10 File Offset: 0x0000C010
	public static string sticker_favorite_cap_limit
	{
		get
		{
			return I2L.SafeGet("sticker_favorite_cap_limit", "Max favorite sticker cap is reached!", null);
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x0600043E RID: 1086 RVA: 0x0000DE22 File Offset: 0x0000C022
	public static string rune_charm_unequipped_notice
	{
		get
		{
			return I2L.SafeGet("rune_charm_unequipped_notice", "All Runes/Charms from previous Seasons are expired and automatically unequipped from your Axie.\nYou can look for them in <color=#ffff00>Collection</color> -> Select <color=#ffff00>Season</color> from the drop-down list", null);
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x0600043F RID: 1087 RVA: 0x0000DE34 File Offset: 0x0000C034
	public static string about
	{
		get
		{
			return I2L.SafeGet("about", null, null);
		}
	}

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x06000440 RID: 1088 RVA: 0x0000DE42 File Offset: 0x0000C042
	public static string claimed
	{
		get
		{
			return I2L.SafeGet("claimed", null, null);
		}
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x06000441 RID: 1089 RVA: 0x0000DE50 File Offset: 0x0000C050
	public static string not_claimable
	{
		get
		{
			return I2L.SafeGet("not_claimable", null, null);
		}
	}

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x06000442 RID: 1090 RVA: 0x0000DE5E File Offset: 0x0000C05E
	public static string duration_left
	{
		get
		{
			return I2L.SafeGet("duration_left", null, null);
		}
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x06000443 RID: 1091 RVA: 0x0000DE6C File Offset: 0x0000C06C
	public static string claim
	{
		get
		{
			return I2L.SafeGet("claim", null, null);
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06000444 RID: 1092 RVA: 0x0000DE7A File Offset: 0x0000C07A
	public static string delete_after
	{
		get
		{
			return I2L.SafeGet("delete_after", null, null);
		}
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x06000445 RID: 1093 RVA: 0x0000DE88 File Offset: 0x0000C088
	public static string win_a_game
	{
		get
		{
			return I2L.SafeGet("win_a_game", null, null);
		}
	}

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x06000446 RID: 1094 RVA: 0x0000DE96 File Offset: 0x0000C096
	public static string win_under_10_turns
	{
		get
		{
			return I2L.SafeGet("win_under_10_turns", null, null);
		}
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x06000447 RID: 1095 RVA: 0x0000DEA4 File Offset: 0x0000C0A4
	public static string all_axies_alive
	{
		get
		{
			return I2L.SafeGet("all_axies_alive", null, null);
		}
	}

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x06000448 RID: 1096 RVA: 0x0000DEB2 File Offset: 0x0000C0B2
	public static string milestone3_title
	{
		get
		{
			return I2L.SafeGet("milestone3_title", null, null);
		}
	}

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x06000449 RID: 1097 RVA: 0x0000DEC0 File Offset: 0x0000C0C0
	public static string milestone3_description
	{
		get
		{
			return I2L.SafeGet("milestone3_description", null, null);
		}
	}

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x0600044A RID: 1098 RVA: 0x0000DECE File Offset: 0x0000C0CE
	public static string milestone2_title
	{
		get
		{
			return I2L.SafeGet("milestone2_title", null, null);
		}
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x0600044B RID: 1099 RVA: 0x0000DEDC File Offset: 0x0000C0DC
	public static string milestone2_description
	{
		get
		{
			return I2L.SafeGet("milestone2_description", null, null);
		}
	}

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x0600044C RID: 1100 RVA: 0x0000DEEA File Offset: 0x0000C0EA
	public static string milestone1_title
	{
		get
		{
			return I2L.SafeGet("milestone1_title", null, null);
		}
	}

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
	public static string milestone1_description
	{
		get
		{
			return I2L.SafeGet("milestone1_description", null, null);
		}
	}

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x0600044E RID: 1102 RVA: 0x0000DF06 File Offset: 0x0000C106
	public static string invalid_team
	{
		get
		{
			return I2L.SafeGet("invalid_team", null, null);
		}
	}

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x0600044F RID: 1103 RVA: 0x0000DF14 File Offset: 0x0000C114
	public static string make_sure_valid_axies
	{
		get
		{
			return I2L.SafeGet("make_sure_valid_axies", null, null);
		}
	}

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x06000450 RID: 1104 RVA: 0x0000DF22 File Offset: 0x0000C122
	public static string afk_timer_max_time
	{
		get
		{
			return I2L.SafeGet("afk_timer_max_time", null, null);
		}
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x06000451 RID: 1105 RVA: 0x0000DF30 File Offset: 0x0000C130
	public static string cancel
	{
		get
		{
			return I2L.SafeGet("cancel", null, null);
		}
	}

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x06000452 RID: 1106 RVA: 0x0000DF3E File Offset: 0x0000C13E
	public static string discard
	{
		get
		{
			return I2L.SafeGet("discard", null, null);
		}
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x06000453 RID: 1107 RVA: 0x0000DF4C File Offset: 0x0000C14C
	public static string discard_changes_question
	{
		get
		{
			return I2L.SafeGet("discard_changes_question", null, null);
		}
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000DF5A File Offset: 0x0000C15A
	public static string ok
	{
		get
		{
			return I2L.SafeGet("ok", null, null);
		}
	}

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06000455 RID: 1109 RVA: 0x0000DF68 File Offset: 0x0000C168
	public static string save
	{
		get
		{
			return I2L.SafeGet("save", null, null);
		}
	}

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x06000456 RID: 1110 RVA: 0x0000DF76 File Offset: 0x0000C176
	public static string tooltip_menu_pve
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_pve", null, null);
		}
	}

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x06000457 RID: 1111 RVA: 0x0000DF84 File Offset: 0x0000C184
	public static string tooltip_menu_pvp
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_pvp", null, null);
		}
	}

	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x06000458 RID: 1112 RVA: 0x0000DF92 File Offset: 0x0000C192
	public static string tooltip_menu_rune
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_rune", null, null);
		}
	}

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x06000459 RID: 1113 RVA: 0x0000DFA0 File Offset: 0x0000C1A0
	public static string tooltip_menu_settings
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_settings", null, null);
		}
	}

	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x0600045A RID: 1114 RVA: 0x0000DFAE File Offset: 0x0000C1AE
	public static string tooltip_menu_start_axies
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_start_axies", null, null);
		}
	}

	// Token: 0x170001AA RID: 426
	// (get) Token: 0x0600045B RID: 1115 RVA: 0x0000DFBC File Offset: 0x0000C1BC
	public static string tooltip_menu_team
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_team", null, null);
		}
	}

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x0600045C RID: 1116 RVA: 0x0000DFCA File Offset: 0x0000C1CA
	public static string tooltip_menu_leader_board
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_leader_board", null, null);
		}
	}

	// Token: 0x170001AC RID: 428
	// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000DFD8 File Offset: 0x0000C1D8
	public static string tooltip_menu_mail_box
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_mail_box", null, null);
		}
	}

	// Token: 0x170001AD RID: 429
	// (get) Token: 0x0600045E RID: 1118 RVA: 0x0000DFE6 File Offset: 0x0000C1E6
	public static string tooltip_menu_inventory
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_inventory", null, null);
		}
	}

	// Token: 0x170001AE RID: 430
	// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000DFF4 File Offset: 0x0000C1F4
	public static string tooltip_menu_history
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_history", null, null);
		}
	}

	// Token: 0x170001AF RID: 431
	// (get) Token: 0x06000460 RID: 1120 RVA: 0x0000E002 File Offset: 0x0000C202
	public static string tooltip_menu_friend
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_friend", null, null);
		}
	}

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000E010 File Offset: 0x0000C210
	public static string tooltip_menu_enhance_card
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_enhance_card", null, null);
		}
	}

	// Token: 0x170001B1 RID: 433
	// (get) Token: 0x06000462 RID: 1122 RVA: 0x0000E01E File Offset: 0x0000C21E
	public static string tooltip_menu_card
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_card", null, null);
		}
	}

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000E02C File Offset: 0x0000C22C
	public static string tooltip_menu_axie
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_axie", null, null);
		}
	}

	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x06000464 RID: 1124 RVA: 0x0000E03A File Offset: 0x0000C23A
	public static string tooltip_menu_chat
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_chat", null, null);
		}
	}

	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x06000465 RID: 1125 RVA: 0x0000E048 File Offset: 0x0000C248
	public static string tooltip_menu_achievement
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_achievement", null, null);
		}
	}

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x06000466 RID: 1126 RVA: 0x0000E056 File Offset: 0x0000C256
	public static string tooltip_menu_quest
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_quest", null, null);
		}
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x06000467 RID: 1127 RVA: 0x0000E064 File Offset: 0x0000C264
	public static string tooltip_menu_event
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_event", null, null);
		}
	}

	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x06000468 RID: 1128 RVA: 0x0000E072 File Offset: 0x0000C272
	public static string tooltip_menu_collection
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_collection", null, null);
		}
	}

	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x06000469 RID: 1129 RVA: 0x0000E080 File Offset: 0x0000C280
	public static string axie_no_rune
	{
		get
		{
			return I2L.SafeGet("axie_no_rune", null, null);
		}
	}

	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x0600046A RID: 1130 RVA: 0x0000E08E File Offset: 0x0000C28E
	public static string turn
	{
		get
		{
			return I2L.SafeGet("turn", null, null);
		}
	}

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x0600046B RID: 1131 RVA: 0x0000E09C File Offset: 0x0000C29C
	public static string edit_team_name_fail
	{
		get
		{
			return I2L.SafeGet("edit_team_name_fail", null, null);
		}
	}

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x0600046C RID: 1132 RVA: 0x0000E0AA File Offset: 0x0000C2AA
	public static string edit_team_name_success
	{
		get
		{
			return I2L.SafeGet("edit_team_name_success", null, null);
		}
	}

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x0600046D RID: 1133 RVA: 0x0000E0B8 File Offset: 0x0000C2B8
	public static string save_team_fail
	{
		get
		{
			return I2L.SafeGet("save_team_fail", null, null);
		}
	}

	// Token: 0x170001BD RID: 445
	// (get) Token: 0x0600046E RID: 1134 RVA: 0x0000E0C6 File Offset: 0x0000C2C6
	public static string save_team_success
	{
		get
		{
			return I2L.SafeGet("save_team_success", null, null);
		}
	}

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
	public static string invalid_team_name
	{
		get
		{
			return I2L.SafeGet("invalid_team_name", null, null);
		}
	}

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x06000470 RID: 1136 RVA: 0x0000E0E2 File Offset: 0x0000C2E2
	public static string write_team_name
	{
		get
		{
			return I2L.SafeGet("write_team_name", null, null);
		}
	}

	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x06000471 RID: 1137 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
	public static string input_team_name
	{
		get
		{
			return I2L.SafeGet("input_team_name", null, null);
		}
	}

	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x06000472 RID: 1138 RVA: 0x0000E0FE File Offset: 0x0000C2FE
	public static string new_team_name
	{
		get
		{
			return I2L.SafeGet("new_team_name", null, null);
		}
	}

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000E10C File Offset: 0x0000C30C
	public static string create_new_team
	{
		get
		{
			return I2L.SafeGet("create_new_team", null, null);
		}
	}

	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000E11A File Offset: 0x0000C31A
	public static string rewards
	{
		get
		{
			return I2L.SafeGet("rewards", null, null);
		}
	}

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000E128 File Offset: 0x0000C328
	public static string reward_items
	{
		get
		{
			return I2L.SafeGet("reward_items", null, null);
		}
	}

	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x06000476 RID: 1142 RVA: 0x0000E136 File Offset: 0x0000C336
	public static string something_wrong
	{
		get
		{
			return I2L.SafeGet("something_wrong", null, null);
		}
	}

	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000E144 File Offset: 0x0000C344
	public static string failed
	{
		get
		{
			return I2L.SafeGet("failed", null, null);
		}
	}

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x06000478 RID: 1144 RVA: 0x0000E152 File Offset: 0x0000C352
	public static string axie_found
	{
		get
		{
			return I2L.SafeGet("axie_found", null, null);
		}
	}

	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x06000479 RID: 1145 RVA: 0x0000E160 File Offset: 0x0000C360
	public static string invalid_class
	{
		get
		{
			return I2L.SafeGet("invalid_class", null, null);
		}
	}

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x0600047A RID: 1146 RVA: 0x0000E16E File Offset: 0x0000C36E
	public static string ignored
	{
		get
		{
			return I2L.SafeGet("ignored", null, null);
		}
	}

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x0600047B RID: 1147 RVA: 0x0000E17C File Offset: 0x0000C37C
	public static string invalid_tags
	{
		get
		{
			return I2L.SafeGet("invalid_tags", null, null);
		}
	}

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000E18A File Offset: 0x0000C38A
	public static string not_enough_points
	{
		get
		{
			return I2L.SafeGet("not_enough_points", null, null);
		}
	}

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x0600047D RID: 1149 RVA: 0x0000E198 File Offset: 0x0000C398
	public static string max_copies_in_one_axie_reached
	{
		get
		{
			return I2L.SafeGet("max_copies_in_one_axie_reached", null, null);
		}
	}

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x0600047E RID: 1150 RVA: 0x0000E1A6 File Offset: 0x0000C3A6
	public static string nothing_to_disenchant
	{
		get
		{
			return I2L.SafeGet("nothing_to_disenchant", null, null);
		}
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000E1B4 File Offset: 0x0000C3B4
	public static string no_pvp
	{
		get
		{
			return I2L.SafeGet("no_pvp", null, null);
		}
	}

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x06000480 RID: 1152 RVA: 0x0000E1C2 File Offset: 0x0000C3C2
	public static string not_enough_potential_points
	{
		get
		{
			return I2L.SafeGet("not_enough_potential_points", null, null);
		}
	}

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000E1D0 File Offset: 0x0000C3D0
	public static string neutral
	{
		get
		{
			return I2L.SafeGet("neutral", null, null);
		}
	}

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x06000482 RID: 1154 RVA: 0x0000E1DE File Offset: 0x0000C3DE
	public static string not_enough_card_copies
	{
		get
		{
			return I2L.SafeGet("not_enough_card_copies", null, null);
		}
	}

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000E1EC File Offset: 0x0000C3EC
	public static string can_not_delete_current_config
	{
		get
		{
			return I2L.SafeGet("can_not_delete_current_config", null, null);
		}
	}

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000484 RID: 1156 RVA: 0x0000E1FA File Offset: 0x0000C3FA
	public static string opponent_found
	{
		get
		{
			return I2L.SafeGet("opponent_found", null, null);
		}
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000485 RID: 1157 RVA: 0x0000E208 File Offset: 0x0000C408
	public static string cancel_queue
	{
		get
		{
			return I2L.SafeGet("cancel_queue", null, null);
		}
	}

	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x06000486 RID: 1158 RVA: 0x0000E216 File Offset: 0x0000C416
	public static string queueing_team
	{
		get
		{
			return I2L.SafeGet("queueing_team", null, null);
		}
	}

	// Token: 0x170001D6 RID: 470
	// (get) Token: 0x06000487 RID: 1159 RVA: 0x0000E224 File Offset: 0x0000C424
	public static string current_in_game
	{
		get
		{
			return I2L.SafeGet("current_in_game", null, null);
		}
	}

	// Token: 0x170001D7 RID: 471
	// (get) Token: 0x06000488 RID: 1160 RVA: 0x0000E232 File Offset: 0x0000C432
	public static string connection_failed
	{
		get
		{
			return I2L.SafeGet("connection_failed", null, null);
		}
	}

	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x06000489 RID: 1161 RVA: 0x0000E240 File Offset: 0x0000C440
	public static string all_charm_copies_are_used
	{
		get
		{
			return I2L.SafeGet("all_charm_copies_are_used", null, null);
		}
	}

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x0600048A RID: 1162 RVA: 0x0000E24E File Offset: 0x0000C44E
	public static string all_rune_copies_are_used
	{
		get
		{
			return I2L.SafeGet("all_rune_copies_are_used", null, null);
		}
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x0600048B RID: 1163 RVA: 0x0000E25C File Offset: 0x0000C45C
	public static string retry_connect
	{
		get
		{
			return I2L.SafeGet("retry_connect", null, null);
		}
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x0600048C RID: 1164 RVA: 0x0000E26A File Offset: 0x0000C46A
	public static string connecting
	{
		get
		{
			return I2L.SafeGet("connecting", null, null);
		}
	}

	// Token: 0x170001DC RID: 476
	// (get) Token: 0x0600048D RID: 1165 RVA: 0x0000E278 File Offset: 0x0000C478
	public static string card_found
	{
		get
		{
			return I2L.SafeGet("card_found", null, null);
		}
	}

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x0600048E RID: 1166 RVA: 0x0000E286 File Offset: 0x0000C486
	public static string rune_quantity
	{
		get
		{
			return I2L.SafeGet("rune_quantity", null, null);
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x0600048F RID: 1167 RVA: 0x0000E294 File Offset: 0x0000C494
	public static string rune_rarity
	{
		get
		{
			return I2L.SafeGet("rune_rarity", null, null);
		}
	}

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000490 RID: 1168 RVA: 0x0000E2A2 File Offset: 0x0000C4A2
	public static string charm_rarity
	{
		get
		{
			return I2L.SafeGet("charm_rarity", null, null);
		}
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000491 RID: 1169 RVA: 0x0000E2B0 File Offset: 0x0000C4B0
	public static string season_number
	{
		get
		{
			return I2L.SafeGet("season_number", null, null);
		}
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06000492 RID: 1170 RVA: 0x0000E2BE File Offset: 0x0000C4BE
	public static string save_and_quit
	{
		get
		{
			return I2L.SafeGet("save_and_quit", null, null);
		}
	}

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06000493 RID: 1171 RVA: 0x0000E2CC File Offset: 0x0000C4CC
	public static string save_team
	{
		get
		{
			return I2L.SafeGet("save_team", null, null);
		}
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06000494 RID: 1172 RVA: 0x0000E2DA File Offset: 0x0000C4DA
	public static string total_pack_remain
	{
		get
		{
			return I2L.SafeGet("total_pack_remain", null, null);
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06000495 RID: 1173 RVA: 0x0000E2E8 File Offset: 0x0000C4E8
	public static string afk_timer_remain_time
	{
		get
		{
			return I2L.SafeGet("afk_timer_remain_time", null, null);
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06000496 RID: 1174 RVA: 0x0000E2F6 File Offset: 0x0000C4F6
	public static string no_card_equip_tip
	{
		get
		{
			return I2L.SafeGet("no_card_equip_tip", null, null);
		}
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06000497 RID: 1175 RVA: 0x0000E304 File Offset: 0x0000C504
	public static string no_rune_tip
	{
		get
		{
			return I2L.SafeGet("no_rune_tip", null, null);
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06000498 RID: 1176 RVA: 0x0000E312 File Offset: 0x0000C512
	public static string season_number_full
	{
		get
		{
			return I2L.SafeGet("season_number_full", null, null);
		}
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06000499 RID: 1177 RVA: 0x0000E320 File Offset: 0x0000C520
	public static string friend_challenge_you_to_battle
	{
		get
		{
			return I2L.SafeGet("friend_challenge_you_to_battle", null, null);
		}
	}

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000E32E File Offset: 0x0000C52E
	public static string level_number
	{
		get
		{
			return I2L.SafeGet("level_number", null, null);
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x0600049B RID: 1179 RVA: 0x0000E33C File Offset: 0x0000C53C
	public static string resend_email_after_duration
	{
		get
		{
			return I2L.SafeGet("resend_email_after_duration", null, null);
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x0600049C RID: 1180 RVA: 0x0000E34A File Offset: 0x0000C54A
	public static string friend_status_pvp
	{
		get
		{
			return I2L.SafeGet("friend_status_pvp", null, null);
		}
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x0600049D RID: 1181 RVA: 0x0000E358 File Offset: 0x0000C558
	public static string friend_status_pve
	{
		get
		{
			return I2L.SafeGet("friend_status_pve", null, null);
		}
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000E366 File Offset: 0x0000C566
	public static string friend_status_pending_request
	{
		get
		{
			return I2L.SafeGet("friend_status_pending_request", null, null);
		}
	}

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x0600049F RID: 1183 RVA: 0x0000E374 File Offset: 0x0000C574
	public static string friend_status_online
	{
		get
		{
			return I2L.SafeGet("friend_status_online", null, null);
		}
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0000E382 File Offset: 0x0000C582
	public static string friend_status_offline
	{
		get
		{
			return I2L.SafeGet("friend_status_offline", null, null);
		}
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0000E390 File Offset: 0x0000C590
	public static string remove
	{
		get
		{
			return I2L.SafeGet("remove", null, null);
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0000E39E File Offset: 0x0000C59E
	public static string confirm_remove_friend
	{
		get
		{
			return I2L.SafeGet("confirm_remove_friend", null, null);
		}
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0000E3AC File Offset: 0x0000C5AC
	public static string rune_quantity_no_limit
	{
		get
		{
			return I2L.SafeGet("rune_quantity_no_limit", null, null);
		}
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0000E3BA File Offset: 0x0000C5BA
	public static string non_seasonal
	{
		get
		{
			return I2L.SafeGet("non_seasonal", null, null);
		}
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0000E3C8 File Offset: 0x0000C5C8
	public static string wait_for_friend_challenge_response
	{
		get
		{
			return I2L.SafeGet("wait_for_friend_challenge_response", null, null);
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0000E3D6 File Offset: 0x0000C5D6
	public static string medium
	{
		get
		{
			return I2L.SafeGet("medium", null, null);
		}
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0000E3E4 File Offset: 0x0000C5E4
	public static string high
	{
		get
		{
			return I2L.SafeGet("high", null, null);
		}
	}

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0000E3F2 File Offset: 0x0000C5F2
	public static string coming_soon
	{
		get
		{
			return I2L.SafeGet("coming_soon", null, null);
		}
	}

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0000E400 File Offset: 0x0000C600
	public static string press_again_to_exit
	{
		get
		{
			return I2L.SafeGet("press_again_to_exit", null, null);
		}
	}

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x060004AA RID: 1194 RVA: 0x0000E40E File Offset: 0x0000C60E
	public static string you_go_second
	{
		get
		{
			return I2L.SafeGet("you_go_second", null, null);
		}
	}

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x060004AB RID: 1195 RVA: 0x0000E41C File Offset: 0x0000C61C
	public static string you_go_first
	{
		get
		{
			return I2L.SafeGet("you_go_first", null, null);
		}
	}

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x060004AC RID: 1196 RVA: 0x0000E42A File Offset: 0x0000C62A
	public static string no
	{
		get
		{
			return I2L.SafeGet("no", null, null);
		}
	}

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x060004AD RID: 1197 RVA: 0x0000E438 File Offset: 0x0000C638
	public static string yes
	{
		get
		{
			return I2L.SafeGet("yes", null, null);
		}
	}

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x060004AE RID: 1198 RVA: 0x0000E446 File Offset: 0x0000C646
	public static string do_you_want_create_account
	{
		get
		{
			return I2L.SafeGet("do_you_want_create_account", null, null);
		}
	}

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x060004AF RID: 1199 RVA: 0x0000E454 File Offset: 0x0000C654
	public static string load_data_failed
	{
		get
		{
			return I2L.SafeGet("load_data_failed", null, null);
		}
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0000E462 File Offset: 0x0000C662
	public static string load_config_failed
	{
		get
		{
			return I2L.SafeGet("load_config_failed", null, null);
		}
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000E470 File Offset: 0x0000C670
	public static string load_assets_failed
	{
		get
		{
			return I2L.SafeGet("load_assets_failed", null, null);
		}
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0000E47E File Offset: 0x0000C67E
	public static string enter_nickname
	{
		get
		{
			return I2L.SafeGet("enter_nickname", null, null);
		}
	}

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000E48C File Offset: 0x0000C68C
	public static string invalid_name
	{
		get
		{
			return I2L.SafeGet("invalid_name", null, null);
		}
	}

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0000E49A File Offset: 0x0000C69A
	public static string retry
	{
		get
		{
			return I2L.SafeGet("retry", null, null);
		}
	}

	// Token: 0x17000204 RID: 516
	// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0000E4A8 File Offset: 0x0000C6A8
	public static string create_new_profile
	{
		get
		{
			return I2L.SafeGet("create_new_profile", null, null);
		}
	}

	// Token: 0x17000205 RID: 517
	// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0000E4B6 File Offset: 0x0000C6B6
	public static string new_version_available
	{
		get
		{
			return I2L.SafeGet("new_version_available", null, null);
		}
	}

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0000E4C4 File Offset: 0x0000C6C4
	public static string new_version_available_standalone
	{
		get
		{
			return I2L.SafeGet("new_version_available_standalone", "A new version is available!\nPlease close the game and open Mavis HUB to update.", null);
		}
	}

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0000E4D6 File Offset: 0x0000C6D6
	public static string exit
	{
		get
		{
			return I2L.SafeGet("exit", null, null);
		}
	}

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000E4E4 File Offset: 0x0000C6E4
	public static string change_account
	{
		get
		{
			return I2L.SafeGet("change_account", null, null);
		}
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x060004BA RID: 1210 RVA: 0x0000E4F2 File Offset: 0x0000C6F2
	public static string relogin
	{
		get
		{
			return I2L.SafeGet("relogin", null, null);
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x060004BB RID: 1211 RVA: 0x0000E500 File Offset: 0x0000C700
	public static string update_now
	{
		get
		{
			return I2L.SafeGet("update_now", null, null);
		}
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x060004BC RID: 1212 RVA: 0x0000E50E File Offset: 0x0000C70E
	public static string update_later
	{
		get
		{
			return I2L.SafeGet("update_later", null, null);
		}
	}

	// Token: 0x1700020C RID: 524
	// (get) Token: 0x060004BD RID: 1213 RVA: 0x0000E51C File Offset: 0x0000C71C
	public static string log_out
	{
		get
		{
			return I2L.SafeGet("log_out", null, null);
		}
	}

	// Token: 0x1700020D RID: 525
	// (get) Token: 0x060004BE RID: 1214 RVA: 0x0000E52A File Offset: 0x0000C72A
	public static string number_days_ago
	{
		get
		{
			return I2L.SafeGet("number_days_ago", null, null);
		}
	}

	// Token: 0x1700020E RID: 526
	// (get) Token: 0x060004BF RID: 1215 RVA: 0x0000E538 File Offset: 0x0000C738
	public static string number_hours_ago
	{
		get
		{
			return I2L.SafeGet("number_hours_ago", null, null);
		}
	}

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0000E546 File Offset: 0x0000C746
	public static string number_minutes_ago
	{
		get
		{
			return I2L.SafeGet("number_minutes_ago", null, null);
		}
	}

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0000E554 File Offset: 0x0000C754
	public static string number_seconds_ago
	{
		get
		{
			return I2L.SafeGet("number_seconds_ago", null, null);
		}
	}

	// Token: 0x17000211 RID: 529
	// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0000E562 File Offset: 0x0000C762
	public static string one_day_ago
	{
		get
		{
			return I2L.SafeGet("one_day_ago", null, null);
		}
	}

	// Token: 0x17000212 RID: 530
	// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0000E570 File Offset: 0x0000C770
	public static string one_hour_ago
	{
		get
		{
			return I2L.SafeGet("one_hour_ago", null, null);
		}
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0000E57E File Offset: 0x0000C77E
	public static string one_minute_ago
	{
		get
		{
			return I2L.SafeGet("one_minute_ago", null, null);
		}
	}

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0000E58C File Offset: 0x0000C78C
	public static string one_second_ago
	{
		get
		{
			return I2L.SafeGet("one_second_ago", null, null);
		}
	}

	// Token: 0x17000215 RID: 533
	// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0000E59A File Offset: 0x0000C79A
	public static string play
	{
		get
		{
			return I2L.SafeGet("play", null, null);
		}
	}

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0000E5A8 File Offset: 0x0000C7A8
	public static string surrender
	{
		get
		{
			return I2L.SafeGet("surrender", null, null);
		}
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0000E5B6 File Offset: 0x0000C7B6
	public static string quit_live_view
	{
		get
		{
			return I2L.SafeGet("quit_live_view", null, null);
		}
	}

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0000E5C4 File Offset: 0x0000C7C4
	public static string confirm_exit_replay
	{
		get
		{
			return I2L.SafeGet("confirm_exit_replay", null, null);
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x060004CA RID: 1226 RVA: 0x0000E5D2 File Offset: 0x0000C7D2
	public static string confirm_quit_live_view
	{
		get
		{
			return I2L.SafeGet("confirm_quit_live_view", null, null);
		}
	}

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x060004CB RID: 1227 RVA: 0x0000E5E0 File Offset: 0x0000C7E0
	public static string confirm_log_out
	{
		get
		{
			return I2L.SafeGet("confirm_log_out", null, null);
		}
	}

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x060004CC RID: 1228 RVA: 0x0000E5EE File Offset: 0x0000C7EE
	public static string confirm_save_team
	{
		get
		{
			return I2L.SafeGet("confirm_save_team", null, null);
		}
	}

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x060004CD RID: 1229 RVA: 0x0000E5FC File Offset: 0x0000C7FC
	public static string confirm_surrender
	{
		get
		{
			return I2L.SafeGet("confirm_surrender", null, null);
		}
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x060004CE RID: 1230 RVA: 0x0000E60A File Offset: 0x0000C80A
	public static string confirm_watch_battle
	{
		get
		{
			return I2L.SafeGet("confirm_watch_battle", null, null);
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x060004CF RID: 1231 RVA: 0x0000E618 File Offset: 0x0000C818
	public static string duplicate_login
	{
		get
		{
			return I2L.SafeGet("duplicate_login", null, null);
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0000E626 File Offset: 0x0000C826
	public static string team_created
	{
		get
		{
			return I2L.SafeGet("team_created", null, null);
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0000E634 File Offset: 0x0000C834
	public static string emty_team_name
	{
		get
		{
			return I2L.SafeGet("emty_team_name", null, null);
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0000E642 File Offset: 0x0000C842
	public static string not_enough_team_member
	{
		get
		{
			return I2L.SafeGet("not_enough_team_member", null, null);
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0000E650 File Offset: 0x0000C850
	public static string login_empty_address
	{
		get
		{
			return I2L.SafeGet("login_empty_address", null, null);
		}
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0000E65E File Offset: 0x0000C85E
	public static string confirm_exit_app
	{
		get
		{
			return I2L.SafeGet("confirm_exit_app", null, null);
		}
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0000E66C File Offset: 0x0000C86C
	public static string default_new_team_name
	{
		get
		{
			return I2L.SafeGet("default_new_team_name", null, null);
		}
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0000E67A File Offset: 0x0000C87A
	public static string invalid_input
	{
		get
		{
			return I2L.SafeGet("invalid_input", null, null);
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0000E688 File Offset: 0x0000C888
	public static string this_field_cannot_be_empty
	{
		get
		{
			return I2L.SafeGet("this_field_cannot_be_empty", null, null);
		}
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0000E696 File Offset: 0x0000C896
	public static string link_account
	{
		get
		{
			return I2L.SafeGet("link_account", null, null);
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
	public static string link_account_title
	{
		get
		{
			return I2L.SafeGet("link_account_title", null, null);
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x060004DA RID: 1242 RVA: 0x0000E6B2 File Offset: 0x0000C8B2
	public static string verify_account_tip
	{
		get
		{
			return I2L.SafeGet("verify_account_tip", null, null);
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x060004DB RID: 1243 RVA: 0x0000E6C0 File Offset: 0x0000C8C0
	public static string link_account_tip2
	{
		get
		{
			return I2L.SafeGet("link_account_tip2", null, null);
		}
	}

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x060004DC RID: 1244 RVA: 0x0000E6CE File Offset: 0x0000C8CE
	public static string register
	{
		get
		{
			return I2L.SafeGet("register", null, null);
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x060004DD RID: 1245 RVA: 0x0000E6DC File Offset: 0x0000C8DC
	public static string register_tip
	{
		get
		{
			return I2L.SafeGet("register_tip", null, null);
		}
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x060004DE RID: 1246 RVA: 0x0000E6EA File Offset: 0x0000C8EA
	public static string register_title
	{
		get
		{
			return I2L.SafeGet("register_title", null, null);
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x060004DF RID: 1247 RVA: 0x0000E6F8 File Offset: 0x0000C8F8
	public static string guest
	{
		get
		{
			return I2L.SafeGet("guest", null, null);
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0000E706 File Offset: 0x0000C906
	public static string link_account_tip
	{
		get
		{
			return I2L.SafeGet("link_account_tip", null, null);
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0000E714 File Offset: 0x0000C914
	public static string your_pile
	{
		get
		{
			return I2L.SafeGet("your_pile", null, null);
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0000E722 File Offset: 0x0000C922
	public static string opponent_pile
	{
		get
		{
			return I2L.SafeGet("opponent_pile", null, null);
		}
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0000E730 File Offset: 0x0000C930
	public static string opponent_possessive_case
	{
		get
		{
			return I2L.SafeGet("opponent_possessive_case", null, null);
		}
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x060004E4 RID: 1252 RVA: 0x0000E73E File Offset: 0x0000C93E
	public static string your
	{
		get
		{
			return I2L.SafeGet("your", null, null);
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0000E74C File Offset: 0x0000C94C
	public static string reveal_card_in_pile
	{
		get
		{
			return I2L.SafeGet("reveal_card_in_pile", null, null);
		}
	}

	// Token: 0x17000235 RID: 565
	// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0000E75A File Offset: 0x0000C95A
	public static string hp_detail
	{
		get
		{
			return I2L.SafeGet("hp_detail", null, null);
		}
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0000E768 File Offset: 0x0000C968
	public static string not_found
	{
		get
		{
			return I2L.SafeGet("not_found", null, null);
		}
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0000E776 File Offset: 0x0000C976
	public static string no_team_to_play
	{
		get
		{
			return I2L.SafeGet("no_team_to_play", null, null);
		}
	}

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0000E784 File Offset: 0x0000C984
	public static string select_max_cards
	{
		get
		{
			return I2L.SafeGet("select_max_cards", null, null);
		}
	}

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x060004EA RID: 1258 RVA: 0x0000E792 File Offset: 0x0000C992
	public static string select_min_max_cards
	{
		get
		{
			return I2L.SafeGet("select_min_max_cards", null, null);
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x060004EB RID: 1259 RVA: 0x0000E7A0 File Offset: 0x0000C9A0
	public static string select_fighters_to_target
	{
		get
		{
			return I2L.SafeGet("select_fighters_to_target", null, null);
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x060004EC RID: 1260 RVA: 0x0000E7AE File Offset: 0x0000C9AE
	public static string invalid_state
	{
		get
		{
			return I2L.SafeGet("invalid_state", null, null);
		}
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x060004ED RID: 1261 RVA: 0x0000E7BC File Offset: 0x0000C9BC
	public static string invalid_friend_state
	{
		get
		{
			return I2L.SafeGet("invalid_friend_state", null, null);
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x060004EE RID: 1262 RVA: 0x0000E7CA File Offset: 0x0000C9CA
	public static string confirm_log_out_guest
	{
		get
		{
			return I2L.SafeGet("confirm_log_out_guest", null, null);
		}
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x060004EF RID: 1263 RVA: 0x0000E7D8 File Offset: 0x0000C9D8
	public static string confirm_play_or_skip
	{
		get
		{
			return I2L.SafeGet("confirm_play_or_skip", null, null);
		}
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0000E7E6 File Offset: 0x0000C9E6
	public static string confirm_play
	{
		get
		{
			return I2L.SafeGet("confirm_play", null, null);
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0000E7F4 File Offset: 0x0000C9F4
	public static string confirm_skip
	{
		get
		{
			return I2L.SafeGet("confirm_skip", null, null);
		}
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0000E802 File Offset: 0x0000CA02
	public static string battle_tutorial_pvp
	{
		get
		{
			return I2L.SafeGet("battle_tutorial_pvp", null, null);
		}
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0000E810 File Offset: 0x0000CA10
	public static string battle_tutorial_pve
	{
		get
		{
			return I2L.SafeGet("battle_tutorial_pve", null, null);
		}
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0000E81E File Offset: 0x0000CA1E
	public static string charm_tutorial
	{
		get
		{
			return I2L.SafeGet("charm_tutorial", null, null);
		}
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0000E82C File Offset: 0x0000CA2C
	public static string combat_tutorial
	{
		get
		{
			return I2L.SafeGet("combat_tutorial", null, null);
		}
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0000E83A File Offset: 0x0000CA3A
	public static string afk_reward_tutorial
	{
		get
		{
			return I2L.SafeGet("afk_reward_tutorial", null, null);
		}
	}

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0000E848 File Offset: 0x0000CA48
	public static string pve_tutorial
	{
		get
		{
			return I2L.SafeGet("pve_tutorial", null, null);
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0000E856 File Offset: 0x0000CA56
	public static string pvp_practice_tutorial
	{
		get
		{
			return I2L.SafeGet("pvp_practice_tutorial", null, null);
		}
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0000E864 File Offset: 0x0000CA64
	public static string rune_tutorial
	{
		get
		{
			return I2L.SafeGet("rune_tutorial", null, null);
		}
	}

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x060004FA RID: 1274 RVA: 0x0000E872 File Offset: 0x0000CA72
	public static string sync_axie_tutorial
	{
		get
		{
			return I2L.SafeGet("sync_axie_tutorial", null, null);
		}
	}

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x060004FB RID: 1275 RVA: 0x0000E880 File Offset: 0x0000CA80
	public static string crafting_tutorial
	{
		get
		{
			return I2L.SafeGet("crafting_tutorial", null, null);
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x060004FC RID: 1276 RVA: 0x0000E88E File Offset: 0x0000CA8E
	public static string my_team_tutorial
	{
		get
		{
			return I2L.SafeGet("my_team_tutorial", null, null);
		}
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x060004FD RID: 1277 RVA: 0x0000E89C File Offset: 0x0000CA9C
	public static string confirm_delete_team
	{
		get
		{
			return I2L.SafeGet("confirm_delete_team", null, null);
		}
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x060004FE RID: 1278 RVA: 0x0000E8AA File Offset: 0x0000CAAA
	public static string emulator_notice
	{
		get
		{
			return I2L.SafeGet("emulator_notice", null, null);
		}
	}

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x060004FF RID: 1279 RVA: 0x0000E8B8 File Offset: 0x0000CAB8
	public static string season_none
	{
		get
		{
			return I2L.SafeGet("season_none", null, null);
		}
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x06000500 RID: 1280 RVA: 0x0000E8C6 File Offset: 0x0000CAC6
	public static string home_craft
	{
		get
		{
			return I2L.SafeGet("home_craft", null, null);
		}
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06000501 RID: 1281 RVA: 0x0000E8D4 File Offset: 0x0000CAD4
	public static string tooltip_menu_crafting
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_crafting", null, null);
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000E8E2 File Offset: 0x0000CAE2
	public static string all
	{
		get
		{
			return I2L.SafeGet("all", null, null);
		}
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x06000503 RID: 1283 RVA: 0x0000E8F0 File Offset: 0x0000CAF0
	public static string all_class
	{
		get
		{
			return I2L.SafeGet("all_class", null, null);
		}
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x06000504 RID: 1284 RVA: 0x0000E8FE File Offset: 0x0000CAFE
	public static string all_collection
	{
		get
		{
			return I2L.SafeGet("all_collection", null, null);
		}
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06000505 RID: 1285 RVA: 0x0000E90C File Offset: 0x0000CB0C
	public static string used_up_change_name
	{
		get
		{
			return I2L.SafeGet("used_up_change_name", null, null);
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x06000506 RID: 1286 RVA: 0x0000E91A File Offset: 0x0000CB1A
	public static string tooltip_menu_view_axie_detail
	{
		get
		{
			return I2L.SafeGet("tooltip_menu_view_axie_detail", null, null);
		}
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x06000507 RID: 1287 RVA: 0x0000E928 File Offset: 0x0000CB28
	public static string confirm_replay_tutorial
	{
		get
		{
			return I2L.SafeGet("confirm_replay_tutorial", null, null);
		}
	}

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06000508 RID: 1288 RVA: 0x0000E936 File Offset: 0x0000CB36
	public static string edit_player_name_title
	{
		get
		{
			return I2L.SafeGet("edit_player_name_title", null, null);
		}
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x06000509 RID: 1289 RVA: 0x0000E944 File Offset: 0x0000CB44
	public static string confirm_edit_player_name
	{
		get
		{
			return I2L.SafeGet("confirm_edit_player_name", null, null);
		}
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x0600050A RID: 1290 RVA: 0x0000E952 File Offset: 0x0000CB52
	public static string title_select_or_view_axie
	{
		get
		{
			return I2L.SafeGet("title_select_or_view_axie", null, null);
		}
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x0600050B RID: 1291 RVA: 0x0000E960 File Offset: 0x0000CB60
	public static string confirm_restart_to_apply_changes
	{
		get
		{
			return I2L.SafeGet("confirm_restart_to_apply_changes", null, null);
		}
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x0600050C RID: 1292 RVA: 0x0000E96E File Offset: 0x0000CB6E
	public static string take_item_from_equipped_axie
	{
		get
		{
			return I2L.SafeGet("take_item_from_equipped_axie", null, null);
		}
	}

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x0600050D RID: 1293 RVA: 0x0000E97C File Offset: 0x0000CB7C
	public static string notice_restart_to_apply
	{
		get
		{
			return I2L.SafeGet("notice_restart_to_apply", null, null);
		}
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x0600050E RID: 1294 RVA: 0x0000E98A File Offset: 0x0000CB8A
	public static string craft_level_title
	{
		get
		{
			return I2L.SafeGet("craft_level_title", null, null);
		}
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x0600050F RID: 1295 RVA: 0x0000E998 File Offset: 0x0000CB98
	public static string level_up_title
	{
		get
		{
			return I2L.SafeGet("level_up_title", null, null);
		}
	}

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x06000510 RID: 1296 RVA: 0x0000E9A6 File Offset: 0x0000CBA6
	public static string milestone_reward_title
	{
		get
		{
			return I2L.SafeGet("milestone_reward_title", null, null);
		}
	}

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x06000511 RID: 1297 RVA: 0x0000E9B4 File Offset: 0x0000CBB4
	public static string node_access_warning_title
	{
		get
		{
			return I2L.SafeGet("node_access_warning_title", null, null);
		}
	}

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x06000512 RID: 1298 RVA: 0x0000E9C2 File Offset: 0x0000CBC2
	public static string node_access_warning_content
	{
		get
		{
			return I2L.SafeGet("node_access_warning_content", null, null);
		}
	}

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x06000513 RID: 1299 RVA: 0x0000E9D0 File Offset: 0x0000CBD0
	public static string level
	{
		get
		{
			return I2L.SafeGet("level", null, null);
		}
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x06000514 RID: 1300 RVA: 0x0000E9DE File Offset: 0x0000CBDE
	public static string axie_id
	{
		get
		{
			return I2L.SafeGet("axie_id", null, null);
		}
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x06000515 RID: 1301 RVA: 0x0000E9EC File Offset: 0x0000CBEC
	public static string share_live_battle_link
	{
		get
		{
			return I2L.SafeGet("share_live_battle_link", null, null);
		}
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06000516 RID: 1302 RVA: 0x0000E9FA File Offset: 0x0000CBFA
	public static string share_replay_battle_link
	{
		get
		{
			return I2L.SafeGet("share_replay_battle_link", null, null);
		}
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x06000517 RID: 1303 RVA: 0x0000EA08 File Offset: 0x0000CC08
	public static string watch_live_view_confirm
	{
		get
		{
			return I2L.SafeGet("watch_live_view_confirm", null, null);
		}
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x06000518 RID: 1304 RVA: 0x0000EA16 File Offset: 0x0000CC16
	public static string user_id
	{
		get
		{
			return I2L.SafeGet("user_id", null, null);
		}
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x06000519 RID: 1305 RVA: 0x0000EA24 File Offset: 0x0000CC24
	public static string confirm
	{
		get
		{
			return I2L.SafeGet("confirm", null, null);
		}
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x0600051A RID: 1306 RVA: 0x0000EA32 File Offset: 0x0000CC32
	public static string generic_confirm
	{
		get
		{
			return I2L.SafeGet("generic_confirm", null, null);
		}
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x0600051B RID: 1307 RVA: 0x0000EA40 File Offset: 0x0000CC40
	public static string disenchant_confirm
	{
		get
		{
			return I2L.SafeGet("disenchant_confirm", null, null);
		}
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x0600051C RID: 1308 RVA: 0x0000EA4E File Offset: 0x0000CC4E
	public static string crafting_level
	{
		get
		{
			return I2L.SafeGet("crafting_level", null, null);
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x0600051D RID: 1309 RVA: 0x0000EA5C File Offset: 0x0000CC5C
	public static string team_id
	{
		get
		{
			return I2L.SafeGet("team_id", null, null);
		}
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x0600051E RID: 1310 RVA: 0x0000EA6A File Offset: 0x0000CC6A
	public static string level_unknown
	{
		get
		{
			return I2L.SafeGet("level_unknown", null, null);
		}
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x0600051F RID: 1311 RVA: 0x0000EA78 File Offset: 0x0000CC78
	public static string open
	{
		get
		{
			return I2L.SafeGet("open", null, null);
		}
	}

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x06000520 RID: 1312 RVA: 0x0000EA86 File Offset: 0x0000CC86
	public static string inventory
	{
		get
		{
			return I2L.SafeGet("inventory", null, null);
		}
	}

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06000521 RID: 1313 RVA: 0x0000EA94 File Offset: 0x0000CC94
	public static string ronin_number
	{
		get
		{
			return I2L.SafeGet("ronin_number", null, null);
		}
	}

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x06000522 RID: 1314 RVA: 0x0000EAA2 File Offset: 0x0000CCA2
	public static string season_end_rank
	{
		get
		{
			return I2L.SafeGet("season_end_rank", null, null);
		}
	}

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x06000523 RID: 1315 RVA: 0x0000EAB0 File Offset: 0x0000CCB0
	public static string network_error
	{
		get
		{
			return I2L.SafeGet("network_error", null, null);
		}
	}

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x06000524 RID: 1316 RVA: 0x0000EABE File Offset: 0x0000CCBE
	public static string check_your_connection
	{
		get
		{
			return I2L.SafeGet("check_your_connection", null, null);
		}
	}

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x06000525 RID: 1317 RVA: 0x0000EACC File Offset: 0x0000CCCC
	public static string invalid_config
	{
		get
		{
			return I2L.SafeGet("invalid_config", null, null);
		}
	}

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x06000526 RID: 1318 RVA: 0x0000EADA File Offset: 0x0000CCDA
	public static string fetch_remote_config_error
	{
		get
		{
			return I2L.SafeGet("fetch_remote_config_error", null, null);
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x06000527 RID: 1319 RVA: 0x0000EAE8 File Offset: 0x0000CCE8
	public static string fetch_remote_config_wrong_platform
	{
		get
		{
			return I2L.SafeGet("fetch_remote_config_wrong_platform", null, null);
		}
	}

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x06000528 RID: 1320 RVA: 0x0000EAF6 File Offset: 0x0000CCF6
	public static string app_version
	{
		get
		{
			return I2L.SafeGet("app_version", null, null);
		}
	}

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x06000529 RID: 1321 RVA: 0x0000EB04 File Offset: 0x0000CD04
	public static string out_of_energy
	{
		get
		{
			return I2L.SafeGet("out_of_energy", null, null);
		}
	}

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x0600052A RID: 1322 RVA: 0x0000EB12 File Offset: 0x0000CD12
	public static string cast_card_code_disabled_card
	{
		get
		{
			return I2L.SafeGet("cast_card_code.disabled_card", null, null);
		}
	}

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x0600052B RID: 1323 RVA: 0x0000EB20 File Offset: 0x0000CD20
	public static string cast_card_code_disabled_attach
	{
		get
		{
			return I2L.SafeGet("cast_card_code.disabled_attach", null, null);
		}
	}

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x0600052C RID: 1324 RVA: 0x0000EB2E File Offset: 0x0000CD2E
	public static string cast_card_code_disabled_fighter
	{
		get
		{
			return I2L.SafeGet("cast_card_code.disabled_fighter", null, null);
		}
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x0600052D RID: 1325 RVA: 0x0000EB3C File Offset: 0x0000CD3C
	public static string cast_card_code_disabled_power
	{
		get
		{
			return I2L.SafeGet("cast_card_code.disabled_power", null, null);
		}
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x0600052E RID: 1326 RVA: 0x0000EB4A File Offset: 0x0000CD4A
	public static string cast_card_code_disabled_shield
	{
		get
		{
			return I2L.SafeGet("cast_card_code.disabled_shield", null, null);
		}
	}

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x0600052F RID: 1327 RVA: 0x0000EB58 File Offset: 0x0000CD58
	public static string cast_card_code_disabled_skill
	{
		get
		{
			return I2L.SafeGet("cast_card_code.disabled_skill", null, null);
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000EB66 File Offset: 0x0000CD66
	public static string cast_card_code_no_card_hint
	{
		get
		{
			return I2L.SafeGet("cast_card_code.no_card_hint", null, null);
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x06000531 RID: 1329 RVA: 0x0000EB74 File Offset: 0x0000CD74
	public static string cast_card_code_no_target_selected
	{
		get
		{
			return I2L.SafeGet("cast_card_code.no_target_selected", null, null);
		}
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000EB82 File Offset: 0x0000CD82
	public static string cast_card_code_not_allow_target
	{
		get
		{
			return I2L.SafeGet("cast_card_code.not_allow_target", null, null);
		}
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x06000533 RID: 1331 RVA: 0x0000EB90 File Offset: 0x0000CD90
	public static string opponent_surrendered
	{
		get
		{
			return I2L.SafeGet("opponent_surrendered", null, null);
		}
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x06000534 RID: 1332 RVA: 0x0000EB9E File Offset: 0x0000CD9E
	public static string you_surrendered
	{
		get
		{
			return I2L.SafeGet("you_surrendered", null, null);
		}
	}

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06000535 RID: 1333 RVA: 0x0000EBAC File Offset: 0x0000CDAC
	public static string select_target_fighter
	{
		get
		{
			return I2L.SafeGet("select_target_fighter", null, null);
		}
	}

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06000536 RID: 1334 RVA: 0x0000EBBA File Offset: 0x0000CDBA
	public static string select_target_position
	{
		get
		{
			return I2L.SafeGet("select_target_position", null, null);
		}
	}

	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06000537 RID: 1335 RVA: 0x0000EBC8 File Offset: 0x0000CDC8
	public static string full_hand
	{
		get
		{
			return I2L.SafeGet("full_hand", null, null);
		}
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06000538 RID: 1336 RVA: 0x0000EBD6 File Offset: 0x0000CDD6
	public static string crit
	{
		get
		{
			return I2L.SafeGet("crit", null, null);
		}
	}

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x06000539 RID: 1337 RVA: 0x0000EBE4 File Offset: 0x0000CDE4
	public static string your_turn
	{
		get
		{
			return I2L.SafeGet("your_turn", null, null);
		}
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x0600053A RID: 1338 RVA: 0x0000EBF2 File Offset: 0x0000CDF2
	public static string enemy_turn
	{
		get
		{
			return I2L.SafeGet("enemy_turn", null, null);
		}
	}

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x0600053B RID: 1339 RVA: 0x0000EC00 File Offset: 0x0000CE00
	public static string turn_x
	{
		get
		{
			return I2L.SafeGet("turn_x", null, null);
		}
	}

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x0600053C RID: 1340 RVA: 0x0000EC0E File Offset: 0x0000CE0E
	public static string qrcode_permission_deny
	{
		get
		{
			return I2L.SafeGet("qrcode_permission_deny", null, null);
		}
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x0600053D RID: 1341 RVA: 0x0000EC1C File Offset: 0x0000CE1C
	public static string qrcode_invalid_qr
	{
		get
		{
			return I2L.SafeGet("qrcode_invalid_qr", null, null);
		}
	}

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x0600053E RID: 1342 RVA: 0x0000EC2A File Offset: 0x0000CE2A
	public static string qrcode_invalid_photo
	{
		get
		{
			return I2L.SafeGet("qrcode_invalid_photo", null, null);
		}
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x0600053F RID: 1343 RVA: 0x0000EC38 File Offset: 0x0000CE38
	public static string qrcode_title
	{
		get
		{
			return I2L.SafeGet("qrcode_title", null, null);
		}
	}

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06000540 RID: 1344 RVA: 0x0000EC46 File Offset: 0x0000CE46
	public static string native_share_content_copied
	{
		get
		{
			return I2L.SafeGet("native_share_content_copied", null, null);
		}
	}

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x06000541 RID: 1345 RVA: 0x0000EC54 File Offset: 0x0000CE54
	public static string native_share_title
	{
		get
		{
			return I2L.SafeGet("native_share_title", null, null);
		}
	}

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06000542 RID: 1346 RVA: 0x0000EC62 File Offset: 0x0000CE62
	public static string idle
	{
		get
		{
			return I2L.SafeGet("idle", null, null);
		}
	}

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x06000543 RID: 1347 RVA: 0x0000EC70 File Offset: 0x0000CE70
	public static string battling
	{
		get
		{
			return I2L.SafeGet("battling", null, null);
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x06000544 RID: 1348 RVA: 0x0000EC7E File Offset: 0x0000CE7E
	public static string select
	{
		get
		{
			return I2L.SafeGet("select", null, null);
		}
	}

	// Token: 0x17000294 RID: 660
	// (get) Token: 0x06000545 RID: 1349 RVA: 0x0000EC8C File Offset: 0x0000CE8C
	public static string add_utility
	{
		get
		{
			return I2L.SafeGet("add_utility", null, null);
		}
	}

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x06000546 RID: 1350 RVA: 0x0000EC9A File Offset: 0x0000CE9A
	public static string battle_wave
	{
		get
		{
			return I2L.SafeGet("battle_wave", null, null);
		}
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x06000547 RID: 1351 RVA: 0x0000ECA8 File Offset: 0x0000CEA8
	public static string no_axie_to_equip_item_iventory
	{
		get
		{
			return I2L.SafeGet("no_axie_to_equip_item_iventory", null, null);
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x06000548 RID: 1352 RVA: 0x0000ECB6 File Offset: 0x0000CEB6
	public static string no_unequipped_copies_available
	{
		get
		{
			return I2L.SafeGet("no_unequipped_copies_available", null, null);
		}
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x06000549 RID: 1353 RVA: 0x0000ECC4 File Offset: 0x0000CEC4
	public static string already_equipped_charm
	{
		get
		{
			return I2L.SafeGet("already_equipped_charm", null, null);
		}
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x0600054A RID: 1354 RVA: 0x0000ECD2 File Offset: 0x0000CED2
	public static string you_equip_last_copy_of_item
	{
		get
		{
			return I2L.SafeGet("you_equip_last_copy_of_item", null, null);
		}
	}

	// Token: 0x1700029A RID: 666
	// (get) Token: 0x0600054B RID: 1355 RVA: 0x0000ECE0 File Offset: 0x0000CEE0
	public static string equip_charm_to_card
	{
		get
		{
			return I2L.SafeGet("equip_charm_to_card", null, null);
		}
	}

	// Token: 0x1700029B RID: 667
	// (get) Token: 0x0600054C RID: 1356 RVA: 0x0000ECEE File Offset: 0x0000CEEE
	public static string confirm_replace_this_charm
	{
		get
		{
			return I2L.SafeGet("confirm_replace_this_charm", null, null);
		}
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x0600054D RID: 1357 RVA: 0x0000ECFC File Offset: 0x0000CEFC
	public static string replace
	{
		get
		{
			return I2L.SafeGet("replace", null, null);
		}
	}

	// Token: 0x1700029D RID: 669
	// (get) Token: 0x0600054E RID: 1358 RVA: 0x0000ED0A File Offset: 0x0000CF0A
	public static string card_not_compatible_with_charm
	{
		get
		{
			return I2L.SafeGet("card_not_compatible_with_charm", null, null);
		}
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x0600054F RID: 1359 RVA: 0x0000ED18 File Offset: 0x0000CF18
	public static string take
	{
		get
		{
			return I2L.SafeGet("take", null, null);
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06000550 RID: 1360 RVA: 0x0000ED26 File Offset: 0x0000CF26
	public static string unequip
	{
		get
		{
			return I2L.SafeGet("unequip", null, null);
		}
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06000551 RID: 1361 RVA: 0x0000ED34 File Offset: 0x0000CF34
	public static string unequip_all
	{
		get
		{
			return I2L.SafeGet("unequip_all", null, null);
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06000552 RID: 1362 RVA: 0x0000ED42 File Offset: 0x0000CF42
	public static string unequip_item_from_equipped_axie
	{
		get
		{
			return I2L.SafeGet("unequip_item_from_equipped_axie", null, null);
		}
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06000553 RID: 1363 RVA: 0x0000ED50 File Offset: 0x0000CF50
	public static string number_rune_found
	{
		get
		{
			return I2L.SafeGet("number_rune_found", null, null);
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x06000554 RID: 1364 RVA: 0x0000ED5E File Offset: 0x0000CF5E
	public static string number_charm_found
	{
		get
		{
			return I2L.SafeGet("number_charm_found", null, null);
		}
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x06000555 RID: 1365 RVA: 0x0000ED6C File Offset: 0x0000CF6C
	public static string season_end_rank_top
	{
		get
		{
			return I2L.SafeGet("season_end_rank_top", null, null);
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x06000556 RID: 1366 RVA: 0x0000ED7A File Offset: 0x0000CF7A
	public static string season_end_rank_lowest
	{
		get
		{
			return I2L.SafeGet("season_end_rank_lowest", null, null);
		}
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x06000557 RID: 1367 RVA: 0x0000ED88 File Offset: 0x0000CF88
	public static string rune_charm_expired_notice_title
	{
		get
		{
			return I2L.SafeGet("rune_charm_expired_notice_title", null, null);
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x06000558 RID: 1368 RVA: 0x0000ED96 File Offset: 0x0000CF96
	public static string rune_charm_expired_notice
	{
		get
		{
			return I2L.SafeGet("rune_charm_expired_notice", null, null);
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x06000559 RID: 1369 RVA: 0x0000EDA4 File Offset: 0x0000CFA4
	public static string next_match
	{
		get
		{
			return I2L.SafeGet("next_match", null, null);
		}
	}

	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x0600055A RID: 1370 RVA: 0x0000EDB2 File Offset: 0x0000CFB2
	public static string next_stage
	{
		get
		{
			return I2L.SafeGet("next_stage", null, null);
		}
	}

	// Token: 0x170002AA RID: 682
	// (get) Token: 0x0600055B RID: 1371 RVA: 0x0000EDC0 File Offset: 0x0000CFC0
	public static string round_number
	{
		get
		{
			return I2L.SafeGet("round_number", null, null);
		}
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x0600055C RID: 1372 RVA: 0x0000EDCE File Offset: 0x0000CFCE
	public static string equip_now
	{
		get
		{
			return I2L.SafeGet("equip_now", null, null);
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x0600055D RID: 1373 RVA: 0x0000EDDC File Offset: 0x0000CFDC
	public static string adventure_mode
	{
		get
		{
			return I2L.SafeGet("adventure_mode", null, null);
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x0600055E RID: 1374 RVA: 0x0000EDEA File Offset: 0x0000CFEA
	public static string choose_one_axie
	{
		get
		{
			return I2L.SafeGet("choose_one_axie", null, null);
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x0600055F RID: 1375 RVA: 0x0000EDF8 File Offset: 0x0000CFF8
	public static string arena_mode
	{
		get
		{
			return I2L.SafeGet("arena_mode", null, null);
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x06000560 RID: 1376 RVA: 0x0000EE06 File Offset: 0x0000D006
	public static string share
	{
		get
		{
			return I2L.SafeGet("share", null, null);
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x06000561 RID: 1377 RVA: 0x0000EE14 File Offset: 0x0000D014
	public static string recipe_unlocks_in
	{
		get
		{
			return I2L.SafeGet("recipe_unlocks_in", null, null);
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x06000562 RID: 1378 RVA: 0x0000EE22 File Offset: 0x0000D022
	public static string tooltip_story_list
	{
		get
		{
			return I2L.SafeGet("tooltip_story_list", null, null);
		}
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x06000563 RID: 1379 RVA: 0x0000EE30 File Offset: 0x0000D030
	public static string skip
	{
		get
		{
			return I2L.SafeGet("skip", null, null);
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x06000564 RID: 1380 RVA: 0x0000EE3E File Offset: 0x0000D03E
	public static string save_progress
	{
		get
		{
			return I2L.SafeGet("save_progress", null, null);
		}
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x06000565 RID: 1381 RVA: 0x0000EE4C File Offset: 0x0000D04C
	public static string sign_in
	{
		get
		{
			return I2L.SafeGet("sign_in", null, null);
		}
	}

	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x06000566 RID: 1382 RVA: 0x0000EE5A File Offset: 0x0000D05A
	public static string fully_awakened
	{
		get
		{
			return I2L.SafeGet("fully_awakened", "Fully Awakened", null);
		}
	}

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x06000567 RID: 1383 RVA: 0x0000EE6C File Offset: 0x0000D06C
	public static string awaken
	{
		get
		{
			return I2L.SafeGet("awaken", "Awaken", null);
		}
	}

	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x06000568 RID: 1384 RVA: 0x0000EE7E File Offset: 0x0000D07E
	public static string upgrade_all_parts
	{
		get
		{
			return I2L.SafeGet("upgrade_all_parts", "(Upgrading all 6 parts: {0}/6)", null);
		}
	}

	// Token: 0x170002B8 RID: 696
	// (get) Token: 0x06000569 RID: 1385 RVA: 0x0000EE90 File Offset: 0x0000D090
	public static string terms_of_service_and_privacy_policy
	{
		get
		{
			return I2L.SafeGet("terms_of_service_and_privacy_policy", "By pressing Play, you agree with our <color=#009CDF><b><link=\"{term_of_service_url}\">Terms of Service</link></b></color> and <color=#009CDF><b><link=\"{privacy_policy_url}\">Privacy Policy</link></b></color>", null);
		}
	}

	// Token: 0x170002B9 RID: 697
	// (get) Token: 0x0600056A RID: 1386 RVA: 0x0000EEA2 File Offset: 0x0000D0A2
	public static string runes
	{
		get
		{
			return I2L.SafeGet("runes", "Runes", null);
		}
	}

	// Token: 0x170002BA RID: 698
	// (get) Token: 0x0600056B RID: 1387 RVA: 0x0000EEB4 File Offset: 0x0000D0B4
	public static string charms
	{
		get
		{
			return I2L.SafeGet("charms", "Charms", null);
		}
	}

	// Token: 0x040001B1 RID: 433
	public static string timestamp_local_time = I2L.SafeGet("timestamp_local_time", "(Local Time)", null);

	// Token: 0x040001B2 RID: 434
	public static string equip_rune_to_axie = I2L.SafeGet("equip_rune_to_axie", "Equip <color=#FFE500>{name}</color> to your Axie", null);

	// Token: 0x040001B3 RID: 435
	public static string tooltip_blessing_format = I2L.SafeGet("tooltip_blessing_format", "<color=#FFE500>{name}</color>\n{desc}", null);

	// Token: 0x040001B4 RID: 436
	public static string axie_filter_empty = I2L.SafeGet("axie_filter_empty", "No Axies found with the current filter", null);

	// Token: 0x040001B5 RID: 437
	public static string upgrade_plus_sign = I2L.SafeGet("upgrade_plus_sign", "+", null);

	// Token: 0x040001B6 RID: 438
	public static string avail_number_short = I2L.SafeGet("avail_number_short", "Avail. <b>{number}", null);

	// Token: 0x040001B7 RID: 439
	public static string play_with_email = I2L.SafeGet("play_with_email", "Play with <b>{email}</b>", null);

	// Token: 0x040001B8 RID: 440
	public static string account_create_success = I2L.SafeGet("account_create_success", "Success!\nYour account has been created", null);

	// Token: 0x040001B9 RID: 441
	public static string resend_verify_email_tip = I2L.SafeGet("resend_verify_email_tip", "Didn't get the email?", null);

	// Token: 0x040001BA RID: 442
	public static string resend = I2L.SafeGet("resend", "Resend", null);

	// Token: 0x040001BB RID: 443
	public static string team_guide = I2L.SafeGet("team_guide", "Team Guide", null);

	// Token: 0x040001BC RID: 444
	public static string empty_inventory_label = I2L.SafeGet("empty_inventory_label", "You don't have any items", null);

	// Token: 0x020000A8 RID: 168
	public static class Tutorial
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x0000EFD1 File Offset: 0x0000D1D1
		public static string play_combat_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_combat_tutorial", null, null);
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0000EFDF File Offset: 0x0000D1DF
		public static string play_combat_tutorial2
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_combat_tutorial2", null, null);
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0000EFED File Offset: 0x0000D1ED
		public static string play_combat_tutorial3
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_combat_tutorial3", null, null);
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0000EFFB File Offset: 0x0000D1FB
		public static string play_combat_tutorial4
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_combat_tutorial4", null, null);
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0000F009 File Offset: 0x0000D209
		public static string play_pve_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_pve_tutorial", null, null);
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x0000F017 File Offset: 0x0000D217
		public static string play_rune_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_rune_tutorial", null, null);
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0000F025 File Offset: 0x0000D225
		public static string play_charm_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_charm_tutorial", null, null);
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0000F033 File Offset: 0x0000D233
		public static string play_afk_reward_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_afk_reward_tutorial", null, null);
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0000F041 File Offset: 0x0000D241
		public static string play_my_team_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_my_team_tutorial", null, null);
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0000F04F File Offset: 0x0000D24F
		public static string play_crafting_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_crafting_tutorial", null, null);
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0000F05D File Offset: 0x0000D25D
		public static string play_pvp_practice_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_pvp_practice_tutorial", null, null);
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x0000F06B File Offset: 0x0000D26B
		public static string play_sync_axie_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/play_sync_axie_tutorial", null, null);
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0000F079 File Offset: 0x0000D279
		public static string replay_combat_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_combat_tutorial", null, null);
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0000F087 File Offset: 0x0000D287
		public static string replay_combat_tutorial2
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_combat_tutorial2", null, null);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0000F095 File Offset: 0x0000D295
		public static string replay_combat_tutorial3
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_combat_tutorial3", null, null);
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0000F0A3 File Offset: 0x0000D2A3
		public static string replay_combat_tutorial4
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_combat_tutorial4", null, null);
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0000F0B1 File Offset: 0x0000D2B1
		public static string replay_pve_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_pve_tutorial", null, null);
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0000F0BF File Offset: 0x0000D2BF
		public static string replay_rune_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_rune_tutorial", null, null);
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0000F0CD File Offset: 0x0000D2CD
		public static string replay_charm_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_charm_tutorial", null, null);
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x0000F0DB File Offset: 0x0000D2DB
		public static string replay_afk_reward_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_afk_reward_tutorial", null, null);
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0000F0E9 File Offset: 0x0000D2E9
		public static string replay_my_team_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_my_team_tutorial", null, null);
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0000F0F7 File Offset: 0x0000D2F7
		public static string replay_crafting_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_crafting_tutorial", null, null);
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0000F105 File Offset: 0x0000D305
		public static string replay_pvp_practice_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_pvp_practice_tutorial", null, null);
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0000F113 File Offset: 0x0000D313
		public static string replay_sync_axie_tutorial
		{
			get
			{
				return I2L.SafeGet("Tutorial/replay_sync_axie_tutorial", null, null);
			}
		}
	}

	// Token: 0x020000A9 RID: 169
	public static class Guide
	{
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0000F121 File Offset: 0x0000D321
		public static string guide_charm_title
		{
			get
			{
				return I2L.SafeGet("Guide/guide_charm_title", null, null);
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0000F12F File Offset: 0x0000D32F
		public static string guide_potential_point_title
		{
			get
			{
				return I2L.SafeGet("Guide/guide_potential_point_title", null, null);
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0000F13D File Offset: 0x0000D33D
		public static string guide_pve_title
		{
			get
			{
				return I2L.SafeGet("Guide/guide_pve_title", null, null);
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0000F14B File Offset: 0x0000D34B
		public static string guide_pvp_title
		{
			get
			{
				return I2L.SafeGet("Guide/guide_pvp_title", null, null);
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0000F159 File Offset: 0x0000D359
		public static string guide_rune_title
		{
			get
			{
				return I2L.SafeGet("Guide/guide_rune_title", null, null);
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0000F167 File Offset: 0x0000D367
		public static string guide_axie_title
		{
			get
			{
				return I2L.SafeGet("Guide/guide_axie_title", null, null);
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0000F175 File Offset: 0x0000D375
		public static string guide_craft_title
		{
			get
			{
				return I2L.SafeGet("Guide/guide_craft_title", null, null);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0000F183 File Offset: 0x0000D383
		public static string guide_rsbuff_title
		{
			get
			{
				return I2L.SafeGet("Guide/guide_rsbuff_title", null, null);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0000F191 File Offset: 0x0000D391
		public static string guide_stamina_title
		{
			get
			{
				return I2L.SafeGet("Guide/guide_stamina_title", null, null);
			}
		}
	}

	// Token: 0x020000AA RID: 170
	public static class Tooltip
	{
		// Token: 0x170002DC RID: 732
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0000F19F File Offset: 0x0000D39F
		public static string tooltip_name_EnhancedEffect
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.name.EnhancedEffect", null, null);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0000F1AD File Offset: 0x0000D3AD
		public static string tooltip_battle_EnemyBanishPile
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.EnemyBanishPile", null, null);
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0000F1BB File Offset: 0x0000D3BB
		public static string tooltip_battle_Menu
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.Menu", null, null);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0000F1C9 File Offset: 0x0000D3C9
		public static string tooltip_battle_Mana
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.Mana", null, null);
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0000F1D7 File Offset: 0x0000D3D7
		public static string tooltip_battle_MainEnergy
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.MainEnergy", null, null);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0000F1E5 File Offset: 0x0000D3E5
		public static string tooltip_battle_MainUser
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.MainUser", null, null);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0000F1F3 File Offset: 0x0000D3F3
		public static string tooltip_battle_MainDrawPile
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.MainDrawPile", null, null);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0000F201 File Offset: 0x0000D401
		public static string tooltip_battle_MainDiscardPile
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.MainDiscardPile", null, null);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000F20F File Offset: 0x0000D40F
		public static string tooltip_battle_MainEndturn
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.MainEndturn", null, null);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0000F21D File Offset: 0x0000D41D
		public static string tooltip_battle_MainBanishPile
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.MainBanishPile", null, null);
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0000F22B File Offset: 0x0000D42B
		public static string tooltip_battle_History
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.History", null, null);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x0000F239 File Offset: 0x0000D439
		public static string tooltip_battle_EnemyUser
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.EnemyUser", null, null);
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0000F247 File Offset: 0x0000D447
		public static string tooltip_battle_EnemyMana
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.EnemyMana", null, null);
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0000F255 File Offset: 0x0000D455
		public static string tooltip_battle_EnemyHandPile
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.EnemyHandPile", null, null);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0000F263 File Offset: 0x0000D463
		public static string tooltip_battle_EnemyEnergy
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.EnemyEnergy", null, null);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0000F271 File Offset: 0x0000D471
		public static string tooltip_battle_EnemyDrawPile
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.EnemyDrawPile", null, null);
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0000F27F File Offset: 0x0000D47F
		public static string tooltip_battle_EnemyDiscardPile
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip.battle.EnemyDiscardPile", null, null);
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0000F28D File Offset: 0x0000D48D
		public static string tooltip_item_uncraftable
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip_item_uncraftable", null, null);
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0000F29B File Offset: 0x0000D49B
		public static string tooltip_item_ronin
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip_item_ronin", null, null);
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0000F2A9 File Offset: 0x0000D4A9
		public static string tooltip_battle_LunarTribute
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip_battle_LunarTribute", null, null);
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0000F2B7 File Offset: 0x0000D4B7
		public static string tooltip_expired_rune_charm
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip_expired_rune_charm", null, null);
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0000F2C5 File Offset: 0x0000D4C5
		public static string tooltip_expired_rune_charm_collection
		{
			get
			{
				return I2L.SafeGet("Tooltip/tooltip_expired_rune_charm_collection", null, null);
			}
		}
	}

	// Token: 0x020000AB RID: 171
	public static class Shop
	{
		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0000F2D3 File Offset: 0x0000D4D3
		public static string mini_shop_package_info_resets_in
		{
			get
			{
				return I2L.SafeGet("Shop/mini_shop_package_info_resets_in", null, null);
			}
		}
	}
}
