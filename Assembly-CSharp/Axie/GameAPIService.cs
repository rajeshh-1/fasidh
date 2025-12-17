using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using UIManagement;

namespace Axie
{
	// Token: 0x020007C0 RID: 1984
	public class GameAPIService : APIService
	{
		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06005B72 RID: 23410 RVA: 0x000A825B File Offset: 0x000A645B
		private DataSystem dataSystem
		{
			get
			{
				return Locator<DataSystem>.Instance;
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06005B73 RID: 23411 RVA: 0x000A8262 File Offset: 0x000A6462
		private InventorySystem invSystem
		{
			get
			{
				return Locator<InventorySystem>.Instance;
			}
		}

		// Token: 0x06005B74 RID: 23412 RVA: 0x000A8269 File Offset: 0x000A6469
		public GameAPIService(string baseUrl) : base(baseUrl)
		{
		}

		// Token: 0x06005B75 RID: 23413 RVA: 0x000A8274 File Offset: 0x000A6474
		private void SetAndShowRewards(List<ItemQuantity> itemQuantities)
		{
			List<ItemQuantity> itemQuantities2 = this.invSystem.SetAndGetChanges(itemQuantities);
			this.ShowRewards(itemQuantities2);
		}

		// Token: 0x06005B76 RID: 23414 RVA: 0x000A8298 File Offset: 0x000A6498
		private void ShowRewards(List<ItemQuantity> itemQuantities)
		{
			if (itemQuantities == null || itemQuantities.Count == 0)
			{
				return;
			}
			List<UserItem> list = new List<UserItem>();
			foreach (ItemQuantity itemQuantity in itemQuantities)
			{
				list.Add(new UserItem
				{
					itemID = itemQuantity.itemId,
					quantity = itemQuantity.quantity
				});
			}
			UnitySingleton<UIManager>.instance.Show("Home/Rewards", LayerType.Popup, ViewTransitionType.Active, null, new RewardsView.ViewData
			{
				items = list
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06005B77 RID: 23415 RVA: 0x000A8340 File Offset: 0x000A6540
		public Task<GameAPIService.AxieCheckinHistoryResponse> GetAxieCheckin(int eventId)
		{
			GameAPIService.<GetAxieCheckin>d__12 <GetAxieCheckin>d__;
			<GetAxieCheckin>d__.<>t__builder = AsyncTaskMethodBuilder<GameAPIService.AxieCheckinHistoryResponse>.Create();
			<GetAxieCheckin>d__.<>4__this = this;
			<GetAxieCheckin>d__.eventId = eventId;
			<GetAxieCheckin>d__.<>1__state = -1;
			<GetAxieCheckin>d__.<>t__builder.Start<GameAPIService.<GetAxieCheckin>d__12>(ref <GetAxieCheckin>d__);
			return <GetAxieCheckin>d__.<>t__builder.Task;
		}

		// Token: 0x06005B78 RID: 23416 RVA: 0x000A838C File Offset: 0x000A658C
		public Task<GameAPIService.AxieCheckinResponse> AxieCheckin(long axieId, string axieType, string collection, int eventId)
		{
			GameAPIService.<AxieCheckin>d__13 <AxieCheckin>d__;
			<AxieCheckin>d__.<>t__builder = AsyncTaskMethodBuilder<GameAPIService.AxieCheckinResponse>.Create();
			<AxieCheckin>d__.<>4__this = this;
			<AxieCheckin>d__.axieId = axieId;
			<AxieCheckin>d__.axieType = axieType;
			<AxieCheckin>d__.collection = collection;
			<AxieCheckin>d__.eventId = eventId;
			<AxieCheckin>d__.<>1__state = -1;
			<AxieCheckin>d__.<>t__builder.Start<GameAPIService.<AxieCheckin>d__13>(ref <AxieCheckin>d__);
			return <AxieCheckin>d__.<>t__builder.Task;
		}

		// Token: 0x06005B79 RID: 23417 RVA: 0x000A83F0 File Offset: 0x000A65F0
		public Task<GameAPIService.AxieCheckinResponse> ReclaimAxieCheckin(long axieId, string axieType, string collection, int eventId, DateTime reclaimDate)
		{
			GameAPIService.<ReclaimAxieCheckin>d__14 <ReclaimAxieCheckin>d__;
			<ReclaimAxieCheckin>d__.<>t__builder = AsyncTaskMethodBuilder<GameAPIService.AxieCheckinResponse>.Create();
			<ReclaimAxieCheckin>d__.<>4__this = this;
			<ReclaimAxieCheckin>d__.axieId = axieId;
			<ReclaimAxieCheckin>d__.axieType = axieType;
			<ReclaimAxieCheckin>d__.collection = collection;
			<ReclaimAxieCheckin>d__.eventId = eventId;
			<ReclaimAxieCheckin>d__.reclaimDate = reclaimDate;
			<ReclaimAxieCheckin>d__.<>1__state = -1;
			<ReclaimAxieCheckin>d__.<>t__builder.Start<GameAPIService.<ReclaimAxieCheckin>d__14>(ref <ReclaimAxieCheckin>d__);
			return <ReclaimAxieCheckin>d__.<>t__builder.Task;
		}

		// Token: 0x06005B7A RID: 23418 RVA: 0x000A8460 File Offset: 0x000A6660
		public Task<GameAPIService.AxieCheckinAllResponse> ReclaimAllAxieCheckin(long axieId, string axieType, string collection, int eventId)
		{
			GameAPIService.<ReclaimAllAxieCheckin>d__15 <ReclaimAllAxieCheckin>d__;
			<ReclaimAllAxieCheckin>d__.<>t__builder = AsyncTaskMethodBuilder<GameAPIService.AxieCheckinAllResponse>.Create();
			<ReclaimAllAxieCheckin>d__.<>4__this = this;
			<ReclaimAllAxieCheckin>d__.axieId = axieId;
			<ReclaimAllAxieCheckin>d__.axieType = axieType;
			<ReclaimAllAxieCheckin>d__.collection = collection;
			<ReclaimAllAxieCheckin>d__.eventId = eventId;
			<ReclaimAllAxieCheckin>d__.<>1__state = -1;
			<ReclaimAllAxieCheckin>d__.<>t__builder.Start<GameAPIService.<ReclaimAllAxieCheckin>d__15>(ref <ReclaimAllAxieCheckin>d__);
			return <ReclaimAllAxieCheckin>d__.<>t__builder.Task;
		}

		// Token: 0x06005B7B RID: 23419 RVA: 0x000A84C4 File Offset: 0x000A66C4
		public Task<List<ItemQuantity>> ClaimRankRewards()
		{
			GameAPIService.<ClaimRankRewards>d__18 <ClaimRankRewards>d__;
			<ClaimRankRewards>d__.<>t__builder = AsyncTaskMethodBuilder<List<ItemQuantity>>.Create();
			<ClaimRankRewards>d__.<>4__this = this;
			<ClaimRankRewards>d__.<>1__state = -1;
			<ClaimRankRewards>d__.<>t__builder.Start<GameAPIService.<ClaimRankRewards>d__18>(ref <ClaimRankRewards>d__);
			return <ClaimRankRewards>d__.<>t__builder.Task;
		}

		// Token: 0x06005B7C RID: 23420 RVA: 0x000A8508 File Offset: 0x000A6708
		public Task<List<AxieAccessory>> GetAxieAccessories(List<long> ids, Action onCompleted = null)
		{
			GameAPIService.<GetAxieAccessories>d__21 <GetAxieAccessories>d__;
			<GetAxieAccessories>d__.<>t__builder = AsyncTaskMethodBuilder<List<AxieAccessory>>.Create();
			<GetAxieAccessories>d__.<>4__this = this;
			<GetAxieAccessories>d__.ids = ids;
			<GetAxieAccessories>d__.onCompleted = onCompleted;
			<GetAxieAccessories>d__.<>1__state = -1;
			<GetAxieAccessories>d__.<>t__builder.Start<GameAPIService.<GetAxieAccessories>d__21>(ref <GetAxieAccessories>d__);
			return <GetAxieAccessories>d__.<>t__builder.Task;
		}

		// Token: 0x06005B7D RID: 23421 RVA: 0x000A855C File Offset: 0x000A675C
		public Task<BlessingInfos> GetBlessingInfos()
		{
			GameAPIService.<GetBlessingInfos>d__22 <GetBlessingInfos>d__;
			<GetBlessingInfos>d__.<>t__builder = AsyncTaskMethodBuilder<BlessingInfos>.Create();
			<GetBlessingInfos>d__.<>4__this = this;
			<GetBlessingInfos>d__.<>1__state = -1;
			<GetBlessingInfos>d__.<>t__builder.Start<GameAPIService.<GetBlessingInfos>d__22>(ref <GetBlessingInfos>d__);
			return <GetBlessingInfos>d__.<>t__builder.Task;
		}

		// Token: 0x06005B7E RID: 23422 RVA: 0x000A85A0 File Offset: 0x000A67A0
		public Task<UserBlessingData> GetUserBlessingData()
		{
			GameAPIService.<GetUserBlessingData>d__23 <GetUserBlessingData>d__;
			<GetUserBlessingData>d__.<>t__builder = AsyncTaskMethodBuilder<UserBlessingData>.Create();
			<GetUserBlessingData>d__.<>4__this = this;
			<GetUserBlessingData>d__.<>1__state = -1;
			<GetUserBlessingData>d__.<>t__builder.Start<GameAPIService.<GetUserBlessingData>d__23>(ref <GetUserBlessingData>d__);
			return <GetUserBlessingData>d__.<>t__builder.Task;
		}

		// Token: 0x06005B7F RID: 23423 RVA: 0x000A85E4 File Offset: 0x000A67E4
		public Task<APIResult<GameAPIService.MorphPartResponse>> MorphPart(GameAPIService.MorphPartRequest req)
		{
			GameAPIService.<MorphPart>d__30 <MorphPart>d__;
			<MorphPart>d__.<>t__builder = AsyncTaskMethodBuilder<APIResult<GameAPIService.MorphPartResponse>>.Create();
			<MorphPart>d__.<>4__this = this;
			<MorphPart>d__.req = req;
			<MorphPart>d__.<>1__state = -1;
			<MorphPart>d__.<>t__builder.Start<GameAPIService.<MorphPart>d__30>(ref <MorphPart>d__);
			return <MorphPart>d__.<>t__builder.Task;
		}

		// Token: 0x06005B80 RID: 23424 RVA: 0x000A8630 File Offset: 0x000A6830
		public Task<APIResult<GameAPIService.MorphBodyResponse>> MorphBody(GameAPIService.MorphBodyRequest req)
		{
			GameAPIService.<MorphBody>d__31 <MorphBody>d__;
			<MorphBody>d__.<>t__builder = AsyncTaskMethodBuilder<APIResult<GameAPIService.MorphBodyResponse>>.Create();
			<MorphBody>d__.<>4__this = this;
			<MorphBody>d__.req = req;
			<MorphBody>d__.<>1__state = -1;
			<MorphBody>d__.<>t__builder.Start<GameAPIService.<MorphBody>d__31>(ref <MorphBody>d__);
			return <MorphBody>d__.<>t__builder.Task;
		}

		// Token: 0x06005B81 RID: 23425 RVA: 0x000A867C File Offset: 0x000A687C
		public Task<bool> GetDelegateeAxieMorphPermission(IEnumerable<AxieData> axies)
		{
			GameAPIService.<GetDelegateeAxieMorphPermission>d__33 <GetDelegateeAxieMorphPermission>d__;
			<GetDelegateeAxieMorphPermission>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<GetDelegateeAxieMorphPermission>d__.<>4__this = this;
			<GetDelegateeAxieMorphPermission>d__.axies = axies;
			<GetDelegateeAxieMorphPermission>d__.<>1__state = -1;
			<GetDelegateeAxieMorphPermission>d__.<>t__builder.Start<GameAPIService.<GetDelegateeAxieMorphPermission>d__33>(ref <GetDelegateeAxieMorphPermission>d__);
			return <GetDelegateeAxieMorphPermission>d__.<>t__builder.Task;
		}

		// Token: 0x06005B82 RID: 23426 RVA: 0x000A86C8 File Offset: 0x000A68C8
		public Task<bool> UnequipAllRuneCharm(AxieData axieData, bool unequipRune = true, bool unequipCharms = true)
		{
			GameAPIService.<UnequipAllRuneCharm>d__34 <UnequipAllRuneCharm>d__;
			<UnequipAllRuneCharm>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<UnequipAllRuneCharm>d__.axieData = axieData;
			<UnequipAllRuneCharm>d__.unequipRune = unequipRune;
			<UnequipAllRuneCharm>d__.unequipCharms = unequipCharms;
			<UnequipAllRuneCharm>d__.<>1__state = -1;
			<UnequipAllRuneCharm>d__.<>t__builder.Start<GameAPIService.<UnequipAllRuneCharm>d__34>(ref <UnequipAllRuneCharm>d__);
			return <UnequipAllRuneCharm>d__.<>t__builder.Task;
		}

		// Token: 0x06005B83 RID: 23427 RVA: 0x000A871C File Offset: 0x000A691C
		public Task<bool> UnequipCharm(AxieData axieData, PartType partType)
		{
			GameAPIService.<UnequipCharm>d__35 <UnequipCharm>d__;
			<UnequipCharm>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<UnequipCharm>d__.axieData = axieData;
			<UnequipCharm>d__.partType = partType;
			<UnequipCharm>d__.<>1__state = -1;
			<UnequipCharm>d__.<>t__builder.Start<GameAPIService.<UnequipCharm>d__35>(ref <UnequipCharm>d__);
			return <UnequipCharm>d__.<>t__builder.Task;
		}

		// Token: 0x06005B84 RID: 23428 RVA: 0x000A8768 File Offset: 0x000A6968
		public Task<bool> UnequipCharm(AxieData axieData, IEnumerable<PartType> partTypes)
		{
			GameAPIService.<UnequipCharm>d__36 <UnequipCharm>d__;
			<UnequipCharm>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<UnequipCharm>d__.axieData = axieData;
			<UnequipCharm>d__.partTypes = partTypes;
			<UnequipCharm>d__.<>1__state = -1;
			<UnequipCharm>d__.<>t__builder.Start<GameAPIService.<UnequipCharm>d__36>(ref <UnequipCharm>d__);
			return <UnequipCharm>d__.<>t__builder.Task;
		}

		// Token: 0x06005B85 RID: 23429 RVA: 0x000A87B4 File Offset: 0x000A69B4
		public Task<bool> EquipRune(AxieData axieData, RuneInfo runeInfo)
		{
			GameAPIService.<EquipRune>d__37 <EquipRune>d__;
			<EquipRune>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<EquipRune>d__.axieData = axieData;
			<EquipRune>d__.runeInfo = runeInfo;
			<EquipRune>d__.<>1__state = -1;
			<EquipRune>d__.<>t__builder.Start<GameAPIService.<EquipRune>d__37>(ref <EquipRune>d__);
			return <EquipRune>d__.<>t__builder.Task;
		}

		// Token: 0x06005B86 RID: 23430 RVA: 0x000A8800 File Offset: 0x000A6A00
		public Task<bool> EquipCharm(AxieData axieData, CharmInfo charmInfo, PartType partType)
		{
			GameAPIService.<EquipCharm>d__38 <EquipCharm>d__;
			<EquipCharm>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<EquipCharm>d__.axieData = axieData;
			<EquipCharm>d__.charmInfo = charmInfo;
			<EquipCharm>d__.partType = partType;
			<EquipCharm>d__.<>1__state = -1;
			<EquipCharm>d__.<>t__builder.Start<GameAPIService.<EquipCharm>d__38>(ref <EquipCharm>d__);
			return <EquipCharm>d__.<>t__builder.Task;
		}

		// Token: 0x06005B87 RID: 23431 RVA: 0x000A8854 File Offset: 0x000A6A54
		public Task<APIResult<ShopsData>> GetShopData()
		{
			GameAPIService.<GetShopData>d__39 <GetShopData>d__;
			<GetShopData>d__.<>t__builder = AsyncTaskMethodBuilder<APIResult<ShopsData>>.Create();
			<GetShopData>d__.<>4__this = this;
			<GetShopData>d__.<>1__state = -1;
			<GetShopData>d__.<>t__builder.Start<GameAPIService.<GetShopData>d__39>(ref <GetShopData>d__);
			return <GetShopData>d__.<>t__builder.Task;
		}

		// Token: 0x06005B88 RID: 23432 RVA: 0x000A8898 File Offset: 0x000A6A98
		public Task<List<Product>> GetShopProducts(string shopId, string tabId)
		{
			GameAPIService.<GetShopProducts>d__40 <GetShopProducts>d__;
			<GetShopProducts>d__.<>t__builder = AsyncTaskMethodBuilder<List<Product>>.Create();
			<GetShopProducts>d__.<>4__this = this;
			<GetShopProducts>d__.shopId = shopId;
			<GetShopProducts>d__.tabId = tabId;
			<GetShopProducts>d__.<>1__state = -1;
			<GetShopProducts>d__.<>t__builder.Start<GameAPIService.<GetShopProducts>d__40>(ref <GetShopProducts>d__);
			return <GetShopProducts>d__.<>t__builder.Task;
		}

		// Token: 0x06005B89 RID: 23433 RVA: 0x000A88EC File Offset: 0x000A6AEC
		public Task<PagingAPI<Product>> GetShopProducts(string shopId, string tabId, int offset, int limit)
		{
			GameAPIService.<GetShopProducts>d__41 <GetShopProducts>d__;
			<GetShopProducts>d__.<>t__builder = AsyncTaskMethodBuilder<PagingAPI<Product>>.Create();
			<GetShopProducts>d__.<>4__this = this;
			<GetShopProducts>d__.shopId = shopId;
			<GetShopProducts>d__.tabId = tabId;
			<GetShopProducts>d__.offset = offset;
			<GetShopProducts>d__.limit = limit;
			<GetShopProducts>d__.<>1__state = -1;
			<GetShopProducts>d__.<>t__builder.Start<GameAPIService.<GetShopProducts>d__41>(ref <GetShopProducts>d__);
			return <GetShopProducts>d__.<>t__builder.Task;
		}

		// Token: 0x06005B8A RID: 23434 RVA: 0x000A8950 File Offset: 0x000A6B50
		public Task<APIResult<GameAPIService.BuyProductResponse>> BuyShopProduct(string shopId, string tabId, string productId, int quantity)
		{
			GameAPIService.<BuyShopProduct>d__43 <BuyShopProduct>d__;
			<BuyShopProduct>d__.<>t__builder = AsyncTaskMethodBuilder<APIResult<GameAPIService.BuyProductResponse>>.Create();
			<BuyShopProduct>d__.<>4__this = this;
			<BuyShopProduct>d__.shopId = shopId;
			<BuyShopProduct>d__.tabId = tabId;
			<BuyShopProduct>d__.productId = productId;
			<BuyShopProduct>d__.quantity = quantity;
			<BuyShopProduct>d__.<>1__state = -1;
			<BuyShopProduct>d__.<>t__builder.Start<GameAPIService.<BuyShopProduct>d__43>(ref <BuyShopProduct>d__);
			return <BuyShopProduct>d__.<>t__builder.Task;
		}

		// Token: 0x06005B8B RID: 23435 RVA: 0x000A89B4 File Offset: 0x000A6BB4
		public Task<APIResult<ProfileData>> UpdateAvatarBorder(AvatarInfo avatar, BorderInfo border)
		{
			GameAPIService.<UpdateAvatarBorder>d__44 <UpdateAvatarBorder>d__;
			<UpdateAvatarBorder>d__.<>t__builder = AsyncTaskMethodBuilder<APIResult<ProfileData>>.Create();
			<UpdateAvatarBorder>d__.<>4__this = this;
			<UpdateAvatarBorder>d__.avatar = avatar;
			<UpdateAvatarBorder>d__.border = border;
			<UpdateAvatarBorder>d__.<>1__state = -1;
			<UpdateAvatarBorder>d__.<>t__builder.Start<GameAPIService.<UpdateAvatarBorder>d__44>(ref <UpdateAvatarBorder>d__);
			return <UpdateAvatarBorder>d__.<>t__builder.Task;
		}

		// Token: 0x06005B8C RID: 23436 RVA: 0x000A8A08 File Offset: 0x000A6C08
		public Task<GameAPIService.UpgradeRuneResponse> UpgradeRune(List<UserItem> inputItems)
		{
			GameAPIService.<UpgradeRune>d__47 <UpgradeRune>d__;
			<UpgradeRune>d__.<>t__builder = AsyncTaskMethodBuilder<GameAPIService.UpgradeRuneResponse>.Create();
			<UpgradeRune>d__.<>4__this = this;
			<UpgradeRune>d__.inputItems = inputItems;
			<UpgradeRune>d__.<>1__state = -1;
			<UpgradeRune>d__.<>t__builder.Start<GameAPIService.<UpgradeRune>d__47>(ref <UpgradeRune>d__);
			return <UpgradeRune>d__.<>t__builder.Task;
		}

		// Token: 0x06005B8D RID: 23437 RVA: 0x000A8A54 File Offset: 0x000A6C54
		public Task<GameAPIService.MassUpgradeRuneResponse> MassUpgradeRune(List<List<UserItem>> inputItems)
		{
			GameAPIService.<MassUpgradeRune>d__49 <MassUpgradeRune>d__;
			<MassUpgradeRune>d__.<>t__builder = AsyncTaskMethodBuilder<GameAPIService.MassUpgradeRuneResponse>.Create();
			<MassUpgradeRune>d__.<>4__this = this;
			<MassUpgradeRune>d__.inputItems = inputItems;
			<MassUpgradeRune>d__.<>1__state = -1;
			<MassUpgradeRune>d__.<>t__builder.Start<GameAPIService.<MassUpgradeRune>d__49>(ref <MassUpgradeRune>d__);
			return <MassUpgradeRune>d__.<>t__builder.Task;
		}

		// Token: 0x06005B8E RID: 23438 RVA: 0x000A8AA0 File Offset: 0x000A6CA0
		public Task<APIResult<CollectibleLeaderboardData>> GetCollectibleLeaderboard()
		{
			GameAPIService.<GetCollectibleLeaderboard>d__50 <GetCollectibleLeaderboard>d__;
			<GetCollectibleLeaderboard>d__.<>t__builder = AsyncTaskMethodBuilder<APIResult<CollectibleLeaderboardData>>.Create();
			<GetCollectibleLeaderboard>d__.<>4__this = this;
			<GetCollectibleLeaderboard>d__.<>1__state = -1;
			<GetCollectibleLeaderboard>d__.<>t__builder.Start<GameAPIService.<GetCollectibleLeaderboard>d__50>(ref <GetCollectibleLeaderboard>d__);
			return <GetCollectibleLeaderboard>d__.<>t__builder.Task;
		}

		// Token: 0x06005B8F RID: 23439 RVA: 0x000A8AE4 File Offset: 0x000A6CE4
		public Task<UserRankData> GetMyRank()
		{
			GameAPIService.<GetMyRank>d__51 <GetMyRank>d__;
			<GetMyRank>d__.<>t__builder = AsyncTaskMethodBuilder<UserRankData>.Create();
			<GetMyRank>d__.<>4__this = this;
			<GetMyRank>d__.<>1__state = -1;
			<GetMyRank>d__.<>t__builder.Start<GameAPIService.<GetMyRank>d__51>(ref <GetMyRank>d__);
			return <GetMyRank>d__.<>t__builder.Task;
		}

		// Token: 0x06005B90 RID: 23440 RVA: 0x000A8B28 File Offset: 0x000A6D28
		public Task<APIResult<UserRankData>> GetOffSeasonLeaderboard()
		{
			GameAPIService.<GetOffSeasonLeaderboard>d__52 <GetOffSeasonLeaderboard>d__;
			<GetOffSeasonLeaderboard>d__.<>t__builder = AsyncTaskMethodBuilder<APIResult<UserRankData>>.Create();
			<GetOffSeasonLeaderboard>d__.<>4__this = this;
			<GetOffSeasonLeaderboard>d__.<>1__state = -1;
			<GetOffSeasonLeaderboard>d__.<>t__builder.Start<GameAPIService.<GetOffSeasonLeaderboard>d__52>(ref <GetOffSeasonLeaderboard>d__);
			return <GetOffSeasonLeaderboard>d__.<>t__builder.Task;
		}

		// Token: 0x06005B91 RID: 23441 RVA: 0x000A8B6C File Offset: 0x000A6D6C
		public Task<UserRankRewardData> GetRankRewards()
		{
			GameAPIService.<GetRankRewards>d__54 <GetRankRewards>d__;
			<GetRankRewards>d__.<>t__builder = AsyncTaskMethodBuilder<UserRankRewardData>.Create();
			<GetRankRewards>d__.<>4__this = this;
			<GetRankRewards>d__.<>1__state = -1;
			<GetRankRewards>d__.<>t__builder.Start<GameAPIService.<GetRankRewards>d__54>(ref <GetRankRewards>d__);
			return <GetRankRewards>d__.<>t__builder.Task;
		}

		// Token: 0x06005B92 RID: 23442 RVA: 0x000A8BB0 File Offset: 0x000A6DB0
		public Task<APIResult<UserRankData>> GetSeasonLeaderboard(int milestone)
		{
			GameAPIService.<GetSeasonLeaderboard>d__55 <GetSeasonLeaderboard>d__;
			<GetSeasonLeaderboard>d__.<>t__builder = AsyncTaskMethodBuilder<APIResult<UserRankData>>.Create();
			<GetSeasonLeaderboard>d__.<>4__this = this;
			<GetSeasonLeaderboard>d__.milestone = milestone;
			<GetSeasonLeaderboard>d__.<>1__state = -1;
			<GetSeasonLeaderboard>d__.<>t__builder.Start<GameAPIService.<GetSeasonLeaderboard>d__55>(ref <GetSeasonLeaderboard>d__);
			return <GetSeasonLeaderboard>d__.<>t__builder.Task;
		}

		// Token: 0x06005B93 RID: 23443 RVA: 0x000A8BFC File Offset: 0x000A6DFC
		public Task<UserMissionData> ClaimMissionReward(string missionId, string questId)
		{
			GameAPIService.<ClaimMissionReward>d__56 <ClaimMissionReward>d__;
			<ClaimMissionReward>d__.<>t__builder = AsyncTaskMethodBuilder<UserMissionData>.Create();
			<ClaimMissionReward>d__.<>4__this = this;
			<ClaimMissionReward>d__.missionId = missionId;
			<ClaimMissionReward>d__.questId = questId;
			<ClaimMissionReward>d__.<>1__state = -1;
			<ClaimMissionReward>d__.<>t__builder.Start<GameAPIService.<ClaimMissionReward>d__56>(ref <ClaimMissionReward>d__);
			return <ClaimMissionReward>d__.<>t__builder.Task;
		}

		// Token: 0x06005B94 RID: 23444 RVA: 0x000A8C50 File Offset: 0x000A6E50
		public Task<UserMissionData> ClaimAllMissionReward(string missionId)
		{
			GameAPIService.<ClaimAllMissionReward>d__57 <ClaimAllMissionReward>d__;
			<ClaimAllMissionReward>d__.<>t__builder = AsyncTaskMethodBuilder<UserMissionData>.Create();
			<ClaimAllMissionReward>d__.<>4__this = this;
			<ClaimAllMissionReward>d__.missionId = missionId;
			<ClaimAllMissionReward>d__.<>1__state = -1;
			<ClaimAllMissionReward>d__.<>t__builder.Start<GameAPIService.<ClaimAllMissionReward>d__57>(ref <ClaimAllMissionReward>d__);
			return <ClaimAllMissionReward>d__.<>t__builder.Task;
		}

		// Token: 0x06005B95 RID: 23445 RVA: 0x000A8C9C File Offset: 0x000A6E9C
		public Task<UserMissionData> ClaimMissionMilestoneReward(string missionId, int milestone)
		{
			GameAPIService.<ClaimMissionMilestoneReward>d__58 <ClaimMissionMilestoneReward>d__;
			<ClaimMissionMilestoneReward>d__.<>t__builder = AsyncTaskMethodBuilder<UserMissionData>.Create();
			<ClaimMissionMilestoneReward>d__.<>4__this = this;
			<ClaimMissionMilestoneReward>d__.missionId = missionId;
			<ClaimMissionMilestoneReward>d__.milestone = milestone;
			<ClaimMissionMilestoneReward>d__.<>1__state = -1;
			<ClaimMissionMilestoneReward>d__.<>t__builder.Start<GameAPIService.<ClaimMissionMilestoneReward>d__58>(ref <ClaimMissionMilestoneReward>d__);
			return <ClaimMissionMilestoneReward>d__.<>t__builder.Task;
		}

		// Token: 0x06005B96 RID: 23446 RVA: 0x000A8CF0 File Offset: 0x000A6EF0
		public Task<UserMissionData> ClaimAllMissionMilestoneReward(string missionId)
		{
			GameAPIService.<ClaimAllMissionMilestoneReward>d__59 <ClaimAllMissionMilestoneReward>d__;
			<ClaimAllMissionMilestoneReward>d__.<>t__builder = AsyncTaskMethodBuilder<UserMissionData>.Create();
			<ClaimAllMissionMilestoneReward>d__.<>4__this = this;
			<ClaimAllMissionMilestoneReward>d__.missionId = missionId;
			<ClaimAllMissionMilestoneReward>d__.<>1__state = -1;
			<ClaimAllMissionMilestoneReward>d__.<>t__builder.Start<GameAPIService.<ClaimAllMissionMilestoneReward>d__59>(ref <ClaimAllMissionMilestoneReward>d__);
			return <ClaimAllMissionMilestoneReward>d__.<>t__builder.Task;
		}

		// Token: 0x06005B97 RID: 23447 RVA: 0x000A8D3C File Offset: 0x000A6F3C
		public Task<UserMissionData> GetMissions()
		{
			GameAPIService.<GetMissions>d__60 <GetMissions>d__;
			<GetMissions>d__.<>t__builder = AsyncTaskMethodBuilder<UserMissionData>.Create();
			<GetMissions>d__.<>4__this = this;
			<GetMissions>d__.<>1__state = -1;
			<GetMissions>d__.<>t__builder.Start<GameAPIService.<GetMissions>d__60>(ref <GetMissions>d__);
			return <GetMissions>d__.<>t__builder.Task;
		}

		// Token: 0x04001C19 RID: 7193
		public Func<string> AutoFillMyUserId;

		// Token: 0x020007C1 RID: 1985
		public class AxieCheckinData
		{
			// Token: 0x1700105B RID: 4187
			// (get) Token: 0x06005B98 RID: 23448 RVA: 0x000A8D80 File Offset: 0x000A6F80
			[JsonIgnore]
			public int DataId
			{
				get
				{
					return this.Date.DayOfYear;
				}
			}

			// Token: 0x1700105C RID: 4188
			// (get) Token: 0x06005B99 RID: 23449 RVA: 0x000A8D9B File Offset: 0x000A6F9B
			[JsonIgnore]
			public DateTime Date
			{
				get
				{
					return this.dateTimestamp;
				}
			}

			// Token: 0x04001C1A RID: 7194
			public int claimedAt;

			// Token: 0x04001C1B RID: 7195
			public bool isClaimed;

			// Token: 0x04001C1C RID: 7196
			public int streak;

			// Token: 0x04001C1D RID: 7197
			public string collection;

			// Token: 0x04001C1E RID: 7198
			[JsonConverter(typeof(UTCDateTimeConverter))]
			public DateTime dateTimestamp;
		}

		// Token: 0x020007C2 RID: 1986
		public class AxieCheckinHistoryResponse
		{
			// Token: 0x04001C1F RID: 7199
			public string _etag;

			// Token: 0x04001C20 RID: 7200
			public List<GameAPIService.AxieCheckinData> _items;
		}

		// Token: 0x020007C3 RID: 1987
		public class AxieCheckinResponse
		{
			// Token: 0x1700105D RID: 4189
			// (get) Token: 0x06005B9C RID: 23452 RVA: 0x000A8DA4 File Offset: 0x000A6FA4
			[JsonIgnore]
			public int DataId
			{
				get
				{
					return this.Date.DayOfYear;
				}
			}

			// Token: 0x1700105E RID: 4190
			// (get) Token: 0x06005B9D RID: 23453 RVA: 0x000A8DBF File Offset: 0x000A6FBF
			[JsonIgnore]
			public DateTime Date
			{
				get
				{
					return this.dateTimestamp;
				}
			}

			// Token: 0x04001C21 RID: 7201
			public int axieID;

			// Token: 0x04001C22 RID: 7202
			public string axieType;

			// Token: 0x04001C23 RID: 7203
			public string collection;

			// Token: 0x04001C24 RID: 7204
			public int claimedAt;

			// Token: 0x04001C25 RID: 7205
			[JsonConverter(typeof(UTCDateTimeConverter))]
			public DateTime dateTimestamp;

			// Token: 0x04001C26 RID: 7206
			public bool isClaimed;

			// Token: 0x04001C27 RID: 7207
			public bool _isNew;

			// Token: 0x04001C28 RID: 7208
			public List<ItemQuantity> items;
		}

		// Token: 0x020007C4 RID: 1988
		public class AxieCheckinAllResponse
		{
			// Token: 0x04001C29 RID: 7209
			public List<GameAPIService.AxieCheckinAllResponse.CheckinItem> _items;

			// Token: 0x020007C5 RID: 1989
			public class CheckinItem
			{
				// Token: 0x1700105F RID: 4191
				// (get) Token: 0x06005BA0 RID: 23456 RVA: 0x000A8DC8 File Offset: 0x000A6FC8
				[JsonIgnore]
				public int DataId
				{
					get
					{
						return this.Date.DayOfYear;
					}
				}

				// Token: 0x17001060 RID: 4192
				// (get) Token: 0x06005BA1 RID: 23457 RVA: 0x000A8DE3 File Offset: 0x000A6FE3
				[JsonIgnore]
				public DateTime Date
				{
					get
					{
						return this.dateTimestamp;
					}
				}

				// Token: 0x04001C2A RID: 7210
				public int claimedAt;

				// Token: 0x04001C2B RID: 7211
				[JsonConverter(typeof(UTCDateTimeConverter))]
				public DateTime dateTimestamp;

				// Token: 0x04001C2C RID: 7212
				public bool isClaimed;

				// Token: 0x04001C2D RID: 7213
				public int streak;

				// Token: 0x04001C2E RID: 7214
				public List<ItemQuantity> items;
			}
		}

		// Token: 0x020007C6 RID: 1990
		private class UserSeasonRankReward
		{
			// Token: 0x04001C2F RID: 7215
			public int seasonID;

			// Token: 0x04001C30 RID: 7216
			[JsonProperty("rankTierRewards")]
			public List<UserRankReward> rankRewards;
		}

		// Token: 0x020007C7 RID: 1991
		private class ClaimRankRewardResponse
		{
			// Token: 0x17001061 RID: 4193
			// (get) Token: 0x06005BA4 RID: 23460 RVA: 0x000A8DEB File Offset: 0x000A6FEB
			public List<UserRankReward> RankRewards
			{
				get
				{
					return this.seasonRankRewards[0].rankRewards;
				}
			}

			// Token: 0x06005BA5 RID: 23461 RVA: 0x000A8DFE File Offset: 0x000A6FFE
			public bool IsValid()
			{
				return this.itemQuantities != null && this.seasonRankRewards != null && this.seasonRankRewards.Count != 0 && this.seasonRankRewards[0].rankRewards != null;
			}

			// Token: 0x04001C31 RID: 7217
			[JsonProperty("userItems")]
			public List<ItemQuantity> itemQuantities;

			// Token: 0x04001C32 RID: 7218
			[JsonProperty("userSeasonRankRewards")]
			public List<GameAPIService.UserSeasonRankReward> seasonRankRewards;
		}

		// Token: 0x020007C8 RID: 1992
		private class AccessoryRequest
		{
			// Token: 0x06005BA7 RID: 23463 RVA: 0x000A8E39 File Offset: 0x000A7039
			public AccessoryRequest(List<long> ids)
			{
				this.query = HttpConstants.Current.accessoryQuery.Replace("{ids}", string.Join<long>(',', ids));
			}

			// Token: 0x04001C33 RID: 7219
			public string query;
		}

		// Token: 0x020007C9 RID: 1993
		public class AccessoryResponse
		{
			// Token: 0x04001C34 RID: 7220
			public GameAPIService.AccessoryResponse.Items data = new GameAPIService.AccessoryResponse.Items();

			// Token: 0x020007CA RID: 1994
			public class Items
			{
				// Token: 0x04001C35 RID: 7221
				public List<AxieAccessory> axiesEquipments = new List<AxieAccessory>();
			}
		}

		// Token: 0x020007CB RID: 1995
		public class BaseMorphRequest
		{
			// Token: 0x04001C36 RID: 7222
			public AxieData axieData;

			// Token: 0x04001C37 RID: 7223
			public bool isReverting;

			// Token: 0x04001C38 RID: 7224
			public int assuranceRate;

			// Token: 0x04001C39 RID: 7225
			public string morphTicket;
		}

		// Token: 0x020007CC RID: 1996
		public class BaseMorphResponse
		{
			// Token: 0x17001062 RID: 4194
			// (get) Token: 0x06005BAB RID: 23467 RVA: 0x000A8E89 File Offset: 0x000A7089
			public IEnumerable<ItemQuantity> RefundItems
			{
				get
				{
					return from itemQuantity in this.deltaItems
					where itemQuantity.quantity > 0
					select itemQuantity;
				}
			}

			// Token: 0x04001C3A RID: 7226
			public AxieData axie;

			// Token: 0x04001C3B RID: 7227
			public List<ItemQuantity> deltaItems;

			// Token: 0x04001C3C RID: 7228
			public bool success;

			// Token: 0x04001C3D RID: 7229
			public bool isMorph;
		}

		// Token: 0x020007CE RID: 1998
		public class MorphPartRequest : GameAPIService.BaseMorphRequest
		{
			// Token: 0x04001C40 RID: 7232
			public Part toPart;
		}

		// Token: 0x020007CF RID: 1999
		public class MorphPartResponse : GameAPIService.BaseMorphResponse
		{
		}

		// Token: 0x020007D0 RID: 2000
		public class MorphBodyRequest : GameAPIService.BaseMorphRequest
		{
			// Token: 0x04001C41 RID: 7233
			public AxieClass toClass;
		}

		// Token: 0x020007D1 RID: 2001
		public class MorphBodyResponse : GameAPIService.BaseMorphResponse
		{
		}

		// Token: 0x020007D2 RID: 2002
		private class DelegateeMorphPermission
		{
			// Token: 0x04001C42 RID: 7234
			public List<GameAPIService.DelegateeMorphPermission.AxieInfo> axies;

			// Token: 0x020007D3 RID: 2003
			public class AxieInfo
			{
				// Token: 0x04001C43 RID: 7235
				public int axieID;

				// Token: 0x04001C44 RID: 7236
				public bool allowDelegateeMorph;
			}
		}

		// Token: 0x020007D4 RID: 2004
		public class BuyProductResponse
		{
			// Token: 0x04001C45 RID: 7237
			public Product product;
		}

		// Token: 0x020007D5 RID: 2005
		public class UpgradeRuneResponse
		{
			// Token: 0x17001063 RID: 4195
			// (get) Token: 0x06005BB7 RID: 23479 RVA: 0x000A8EDC File Offset: 0x000A70DC
			public bool Success
			{
				get
				{
					if (this.isSuccess)
					{
						List<UserItem> list = this.deltaItems;
						return list != null && list.Count > 0;
					}
					return false;
				}
			}

			// Token: 0x06005BB8 RID: 23480 RVA: 0x000A8EFC File Offset: 0x000A70FC
			public void ParseUpgradedRuneInfo()
			{
				RuneInfos runeInfos = Locators.DataSystem.Get<RuneInfos>(null);
				List<UserItem> list = this.deltaItems;
				string text;
				if (list == null)
				{
					text = null;
				}
				else
				{
					UserItem userItem2 = list.FirstOrDefault((UserItem userItem) => userItem.quantity > 0);
					text = ((userItem2 != null) ? userItem2.itemID : null);
				}
				string id = text;
				this.upgradedRuneInfo = runeInfos.Get(id);
			}

			// Token: 0x04001C46 RID: 7238
			[JsonProperty]
			private bool isSuccess;

			// Token: 0x04001C47 RID: 7239
			public List<UserItem> deltaItems;

			// Token: 0x04001C48 RID: 7240
			public RuneInfo upgradedRuneInfo;
		}

		// Token: 0x020007D7 RID: 2007
		public class MassUpgradeRuneResponse
		{
			// Token: 0x17001064 RID: 4196
			// (get) Token: 0x06005BBD RID: 23485 RVA: 0x000A8F6C File Offset: 0x000A716C
			public bool Success
			{
				get
				{
					List<UserItem> list = this.deltaItems;
					return list != null && list.Count > 0;
				}
			}

			// Token: 0x17001065 RID: 4197
			// (get) Token: 0x06005BBE RID: 23486 RVA: 0x000A8F82 File Offset: 0x000A7182
			// (set) Token: 0x06005BBF RID: 23487 RVA: 0x000A8F8A File Offset: 0x000A718A
			public List<UserItem> UpgradedUserItems { get; private set; } = new List<UserItem>();

			// Token: 0x06005BC0 RID: 23488 RVA: 0x000A8F94 File Offset: 0x000A7194
			public void ParseUpgradedRuneInfos()
			{
				RuneInfos runeInfos = Locators.DataSystem.Get<RuneInfos>(null);
				this.UpgradedUserItems = (from e in (from e in this.deltaItems
				where e.quantity > 0
				group e by e.ItemId).ToDictionary((IGrouping<string, UserItem> e) => e.Key, (IGrouping<string, UserItem> e) => e.Sum((UserItem c) => c.quantity))
				select new UserItem
				{
					itemID = e.Key,
					quantity = e.Value
				}).ToList<UserItem>();
				this.upgradedRuneInfos = (from e in this.UpgradedUserItems
				select new Tuple<RuneInfo, int>(runeInfos.Get(e.ItemId), e.quantity)).ToList<Tuple<RuneInfo, int>>();
			}

			// Token: 0x04001C4B RID: 7243
			public List<UserItem> deltaItems;

			// Token: 0x04001C4C RID: 7244
			public List<Tuple<RuneInfo, int>> upgradedRuneInfos;
		}

		// Token: 0x020007DA RID: 2010
		private class MassUpgradeRequestItems
		{
			// Token: 0x04001C56 RID: 7254
			public List<UserItem> items = new List<UserItem>();

			// Token: 0x04001C57 RID: 7255
			public List<UserItem> utilityItems = new List<UserItem>();
		}

		// Token: 0x020007DB RID: 2011
		private class UserRankRewardResponse
		{
			// Token: 0x04001C58 RID: 7256
			[JsonProperty("rankTierRewards")]
			public List<UserRankReward> items;
		}

		// Token: 0x020007DC RID: 2012
		private class SingleMissionResponse
		{
			// Token: 0x04001C59 RID: 7257
			public Mission mission;

			// Token: 0x04001C5A RID: 7258
			[JsonProperty("userItems")]
			public List<ItemQuantity> items;
		}
	}
}
