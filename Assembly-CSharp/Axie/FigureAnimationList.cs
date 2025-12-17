using System;

namespace Axie
{
	// Token: 0x0200099A RID: 2458
	internal class FigureAnimationList
	{
		// Token: 0x06006309 RID: 25353 RVA: 0x000C5451 File Offset: 0x000C3651
		public static string[] FallbackAttacks(string desiredAnimation)
		{
			if (!desiredAnimation.Contains("melee"))
			{
				return FigureAnimationList.FallbackRangedAttacks(desiredAnimation);
			}
			return FigureAnimationList.FallbackMeleeAttacks(desiredAnimation);
		}

		// Token: 0x0600630A RID: 25354 RVA: 0x000C5470 File Offset: 0x000C3670
		public static string[] FallbackMeleeAttacks(string desiredAnimation)
		{
			return new string[]
			{
				desiredAnimation,
				"attack/melee/normal-attack",
				"attack/melee/horn-gore",
				"attack/melee/mouth-bite",
				"attack/melee/shrimp",
				"attack/melee/tail-smash",
				"attack/melee/tail-thrash",
				"attack/melee/tail-roll"
			};
		}

		// Token: 0x0600630B RID: 25355 RVA: 0x000C54BF File Offset: 0x000C36BF
		public static string[] FallbackRangedAttacks(string desiredAnimation)
		{
			return new string[]
			{
				desiredAnimation,
				"attack/ranged/cast-fly",
				"attack/ranged/cast-high",
				"attack/ranged/cast-low",
				"attack/ranged/cast-tail",
				"attack/ranged/cast-multi"
			};
		}

		// Token: 0x0600630C RID: 25356 RVA: 0x000C54F3 File Offset: 0x000C36F3
		public static string[] FallbackHits(string desiredAnimation)
		{
			return new string[]
			{
				desiredAnimation,
				"defense/hit-by-normal",
				"defense/hit-by-normal-crit",
				"defense/hit-by-horn-attack",
				"defense/hit-by-horn-attack-crit",
				"defense/hit-with-shield"
			};
		}

		// Token: 0x0400252A RID: 9514
		public const string RandomIdle1 = "action/idle/random-01";

		// Token: 0x0400252B RID: 9515
		public const string RandomIdle2 = "action/idle/random-02";

		// Token: 0x0400252C RID: 9516
		public const string RandomIdle3 = "action/idle/random-03";

		// Token: 0x0400252D RID: 9517
		public const string RandomIdle4 = "action/idle/random-04";

		// Token: 0x0400252E RID: 9518
		public const string AttackRangedMulti = "attack/ranged/cast-multi";

		// Token: 0x0400252F RID: 9519
		public const string AttackMeleeNormal = "attack/melee/normal-attack";

		// Token: 0x04002530 RID: 9520
		public const string AttackMeleeHornGore = "attack/melee/horn-gore";

		// Token: 0x04002531 RID: 9521
		public const string AttackMeleeMouthBite = "attack/melee/mouth-bite";

		// Token: 0x04002532 RID: 9522
		public const string AttackMeleeShrimp = "attack/melee/shrimp";

		// Token: 0x04002533 RID: 9523
		public const string AttackMeleeTailSmash = "attack/melee/tail-smash";

		// Token: 0x04002534 RID: 9524
		public const string AttackMeleeTailThrash = "attack/melee/tail-thrash";

		// Token: 0x04002535 RID: 9525
		public const string AttackMeleeTailRoll = "attack/melee/tail-roll";

		// Token: 0x04002536 RID: 9526
		public const string AttackRangedCastFly = "attack/ranged/cast-fly";

		// Token: 0x04002537 RID: 9527
		public const string AttackRangedCastHigh = "attack/ranged/cast-high";

		// Token: 0x04002538 RID: 9528
		public const string AttackRangedCastLow = "attack/ranged/cast-low";

		// Token: 0x04002539 RID: 9529
		public const string AttackRangedCastTail = "attack/ranged/cast-tail";

		// Token: 0x0400253A RID: 9530
		public const string AttackRangedCastMulti = "attack/ranged/cast-multi";

		// Token: 0x0400253B RID: 9531
		public const string HitByHornAttack = "defense/hit-by-horn-attack";

		// Token: 0x0400253C RID: 9532
		public const string HitByHornAttackCrit = "defense/hit-by-horn-attack-crit";

		// Token: 0x0400253D RID: 9533
		public const string HitByNormalAttack = "defense/hit-by-normal";

		// Token: 0x0400253E RID: 9534
		public const string HitByNormalAttackCrit = "defense/hit-by-normal-crit";

		// Token: 0x0400253F RID: 9535
		public const string HitWithShield = "defense/hit-with-shield";

		// Token: 0x04002540 RID: 9536
		public const string EvadePostfix = "/evade";

		// Token: 0x04002541 RID: 9537
		public const string GetBuff = "battle/get-buff";

		// Token: 0x04002542 RID: 9538
		public const string Evade = "defense/evade";

		// Token: 0x04002543 RID: 9539
		public const string Idle = "action/idle/normal";

		// Token: 0x04002544 RID: 9540
		public const string Run = "action/run";

		// Token: 0x04002545 RID: 9541
		public const string MoveBack = "action/move-back";

		// Token: 0x04002546 RID: 9542
		public const string MoveForward = "action/move-forward";

		// Token: 0x04002547 RID: 9543
		public const string Sleep = "activity/sleep";

		// Token: 0x04002548 RID: 9544
		public const string Prepare = "activity/prepare";

		// Token: 0x04002549 RID: 9545
		public const string VictoryPoseBackFlip = "activity/victory-pose-back-flip";

		// Token: 0x0400254A RID: 9546
		public const string DefendPrefix = "defend/";

		// Token: 0x0400254B RID: 9547
		public const string DefensePrefix = "defense/";

		// Token: 0x0400254C RID: 9548
		public const string HitDiePostfix = "/hit-die";
	}
}
