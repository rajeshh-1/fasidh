using System;

namespace Axie
{
	// Token: 0x020010AC RID: 4268
	public enum TooltipType
	{
		// Token: 0x04003C47 RID: 15431
		None,
		// Token: 0x04003C48 RID: 15432
		Card = 10,
		// Token: 0x04003C49 RID: 15433
		Fighter,
		// Token: 0x04003C4A RID: 15434
		Status,
		// Token: 0x04003C4B RID: 15435
		CardView,
		// Token: 0x04003C4C RID: 15436
		MainUser = 50,
		// Token: 0x04003C4D RID: 15437
		MainEnergy,
		// Token: 0x04003C4E RID: 15438
		MainHandPile,
		// Token: 0x04003C4F RID: 15439
		MainDrawPile,
		// Token: 0x04003C50 RID: 15440
		MainDiscardPile,
		// Token: 0x04003C51 RID: 15441
		MainBanishPile,
		// Token: 0x04003C52 RID: 15442
		MainSecretPile,
		// Token: 0x04003C53 RID: 15443
		MainEndturn,
		// Token: 0x04003C54 RID: 15444
		MainMana,
		// Token: 0x04003C55 RID: 15445
		EnemyUser = 100,
		// Token: 0x04003C56 RID: 15446
		EnemyEnergy,
		// Token: 0x04003C57 RID: 15447
		EnemyHandPile,
		// Token: 0x04003C58 RID: 15448
		EnemyDrawPile,
		// Token: 0x04003C59 RID: 15449
		EnemyDiscardPile,
		// Token: 0x04003C5A RID: 15450
		EnemyBanishPile,
		// Token: 0x04003C5B RID: 15451
		EnemySecretPile,
		// Token: 0x04003C5C RID: 15452
		EnemyEndturn,
		// Token: 0x04003C5D RID: 15453
		EnemyMana,
		// Token: 0x04003C5E RID: 15454
		Menu = 150,
		// Token: 0x04003C5F RID: 15455
		History,
		// Token: 0x04003C60 RID: 15456
		LunarTribute,
		// Token: 0x04003C61 RID: 15457
		Item,
		// Token: 0x04003C62 RID: 15458
		Chimera,
		// Token: 0x04003C63 RID: 15459
		Node,
		// Token: 0x04003C64 RID: 15460
		Location,
		// Token: 0x04003C65 RID: 15461
		Intent,
		// Token: 0x04003C66 RID: 15462
		Rune,
		// Token: 0x04003C67 RID: 15463
		Charm,
		// Token: 0x04003C68 RID: 15464
		RuneInCollection,
		// Token: 0x04003C69 RID: 15465
		CharmInCollection,
		// Token: 0x04003C6A RID: 15466
		MenuAxies = 200,
		// Token: 0x04003C6B RID: 15467
		MenuTeams,
		// Token: 0x04003C6C RID: 15468
		MenuCards,
		// Token: 0x04003C6D RID: 15469
		MenuRunes,
		// Token: 0x04003C6E RID: 15470
		MenuCharms,
		// Token: 0x04003C6F RID: 15471
		MenuFriends,
		// Token: 0x04003C70 RID: 15472
		MenuStartAxies,
		// Token: 0x04003C71 RID: 15473
		MenuLeaderboard,
		// Token: 0x04003C72 RID: 15474
		MenuHistory,
		// Token: 0x04003C73 RID: 15475
		MenuSettings,
		// Token: 0x04003C74 RID: 15476
		MenuInventory,
		// Token: 0x04003C75 RID: 15477
		MenuPvE,
		// Token: 0x04003C76 RID: 15478
		MenuPvP,
		// Token: 0x04003C77 RID: 15479
		MenuMailBox,
		// Token: 0x04003C78 RID: 15480
		MenuEvent,
		// Token: 0x04003C79 RID: 15481
		MenuAchievement,
		// Token: 0x04003C7A RID: 15482
		MenuQuest,
		// Token: 0x04003C7B RID: 15483
		MenuChat,
		// Token: 0x04003C7C RID: 15484
		MenuCraft,
		// Token: 0x04003C7D RID: 15485
		MenuViewAxieDetail,
		// Token: 0x04003C7E RID: 15486
		WarningEndSeason,
		// Token: 0x04003C7F RID: 15487
		MenuNews,
		// Token: 0x04003C80 RID: 15488
		LockScholar,
		// Token: 0x04003C81 RID: 15489
		ItemUncraftable,
		// Token: 0x04003C82 RID: 15490
		ItemRonin,
		// Token: 0x04003C83 RID: 15491
		ItemRecipe,
		// Token: 0x04003C84 RID: 15492
		RuneCharmRecipe,
		// Token: 0x04003C85 RID: 15493
		BanAxie,
		// Token: 0x04003C86 RID: 15494
		BanAccount,
		// Token: 0x04003C87 RID: 15495
		ExpiredRuneCharm,
		// Token: 0x04003C88 RID: 15496
		ExpiredItemCollection,
		// Token: 0x04003C89 RID: 15497
		ReplayStory,
		// Token: 0x04003C8A RID: 15498
		ItemUnDisenchantable,
		// Token: 0x04003C8B RID: 15499
		CraftingPity,
		// Token: 0x04003C8C RID: 15500
		Cosmetic,
		// Token: 0x04003C8D RID: 15501
		FriendLiveView,
		// Token: 0x04003C8E RID: 15502
		FriendChat,
		// Token: 0x04003C8F RID: 15503
		FriendChallenge,
		// Token: 0x04003C90 RID: 15504
		MissionItem,
		// Token: 0x04003C91 RID: 15505
		ShareButton,
		// Token: 0x04003C92 RID: 15506
		UpgradeRewardInfo,
		// Token: 0x04003C93 RID: 15507
		LiveContestPoint,
		// Token: 0x04003C94 RID: 15508
		MissionPoint,
		// Token: 0x04003C95 RID: 15509
		Blessings,
		// Token: 0x04003C96 RID: 15510
		DelegationAxie,
		// Token: 0x04003C97 RID: 15511
		LocalizedText,
		// Token: 0x04003C98 RID: 15512
		JugglingDelegationText
	}
}
