using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200112E RID: 4398
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	[RequireComponent(typeof(AudioSource))]
	public class AudioManager : UnitySingleton<AudioManager>
	{
		// Token: 0x06008506 RID: 34054 RVA: 0x00133183 File Offset: 0x00131383
		private void Start()
		{
			this.SetSfxVolume(UserSettings.SfxVolume);
			this.SetMusicVolume(UserSettings.MusicVolume);
			BaseUserData<UserSettings, UserSettings.Data>.onChanged = (Action<string>)Delegate.Combine(BaseUserData<UserSettings, UserSettings.Data>.onChanged, new Action<string>(this.OnUserSettingsChanged));
		}

		// Token: 0x06008507 RID: 34055 RVA: 0x001331BB File Offset: 0x001313BB
		private void OnDestroy()
		{
			BaseUserData<UserSettings, UserSettings.Data>.onChanged = (Action<string>)Delegate.Remove(BaseUserData<UserSettings, UserSettings.Data>.onChanged, new Action<string>(this.OnUserSettingsChanged));
		}

		// Token: 0x06008508 RID: 34056 RVA: 0x001331DD File Offset: 0x001313DD
		private void OnUserSettingsChanged(string fieldName)
		{
			if (fieldName == "SfxVolume")
			{
				this.SetSfxVolume(UserSettings.SfxVolume);
				return;
			}
			if (!(fieldName == "MusicVolume"))
			{
				return;
			}
			this.SetMusicVolume(UserSettings.MusicVolume);
		}

		// Token: 0x06008509 RID: 34057 RVA: 0x00133211 File Offset: 0x00131411
		private void SetMusicVolume(float val)
		{
			this.bgmPlayer.volume = val;
		}

		// Token: 0x0600850A RID: 34058 RVA: 0x00133220 File Offset: 0x00131420
		private void SetSfxVolume(float val)
		{
			foreach (SFXPlayer sfxplayer in from t in this.sfxPlayerPools
			where t.gameObject.activeSelf
			select t)
			{
				sfxplayer.UpdateVolume(val);
			}
		}

		// Token: 0x0600850B RID: 34059 RVA: 0x00133290 File Offset: 0x00131490
		public void FadeMusic(int from, int to)
		{
			this.bgmPlayer.volume = (float)from;
			DOTween.To(() => from, delegate(int x)
			{
				this.bgmPlayer.volume = (float)x;
			}, to, 1f).SetTarget(base.transform);
		}

		// Token: 0x0600850C RID: 34060 RVA: 0x001332F4 File Offset: 0x001314F4
		public void PlaySfxSound(string soundName, Action onPlay = null)
		{
			if (!this.audioClips.ContainsKey(soundName))
			{
				UnitySingleton<MasterAssetDB>.instance.LoadAsync<AudioClip>("sfx/" + soundName, delegate(string url, AudioClip clip)
				{
					this.PlaySfx(clip, 1, 80);
					Action onPlay3 = onPlay;
					if (onPlay3 == null)
					{
						return;
					}
					onPlay3();
				}, null);
				return;
			}
			this.PlaySfx(this.audioClips[soundName], 1, 80);
			Action onPlay2 = onPlay;
			if (onPlay2 == null)
			{
				return;
			}
			onPlay2();
		}

		// Token: 0x0600850D RID: 34061 RVA: 0x0013336C File Offset: 0x0013156C
		private SFXPlayer GetSFXPlayerPool()
		{
			int num = -1;
			for (int i = 0; i < this.sfxPlayerPools.Count; i++)
			{
				if (!this.sfxPlayerPools[i].gameObject.activeSelf)
				{
					num = i;
					break;
				}
			}
			SFXPlayer sfxplayer;
			if (num == -1)
			{
				GameObject gameObject = new GameObject("SFXPlayer");
				gameObject.AddComponent<AudioSource>();
				sfxplayer = gameObject.AddComponent<SFXPlayer>();
				sfxplayer.name = "SFXPlayer_" + this.sfxPlayerPools.Count.ToString();
				sfxplayer.transform.SetParent(base.transform);
				this.sfxPlayerPools.Add(sfxplayer);
			}
			else
			{
				sfxplayer = this.sfxPlayerPools[num];
			}
			return sfxplayer;
		}

		// Token: 0x0600850E RID: 34062 RVA: 0x00133418 File Offset: 0x00131618
		private void PlaySfx(AudioClip clip, int loop, int volume = 80)
		{
			if (clip != null)
			{
				this.GetSFXPlayerPool().Play(clip, loop, UserSettings.SfxVolume);
				return;
			}
			Log.Warning("Sfx clip is null", "Audio", null);
		}

		// Token: 0x0600850F RID: 34063 RVA: 0x00133448 File Offset: 0x00131648
		public void StopAllSfxPlayer()
		{
			foreach (SFXPlayer sfxplayer in this.sfxPlayerPools)
			{
				if (sfxplayer.isPlaying)
				{
					sfxplayer.Stop();
				}
			}
		}

		// Token: 0x06008510 RID: 34064 RVA: 0x001334A4 File Offset: 0x001316A4
		public void PlayMusic(string soundName, bool force = false)
		{
			AudioManager.<PlayMusic>d__16 <PlayMusic>d__;
			<PlayMusic>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<PlayMusic>d__.<>4__this = this;
			<PlayMusic>d__.soundName = soundName;
			<PlayMusic>d__.force = force;
			<PlayMusic>d__.<>1__state = -1;
			<PlayMusic>d__.<>t__builder.Start<AudioManager.<PlayMusic>d__16>(ref <PlayMusic>d__);
		}

		// Token: 0x06008511 RID: 34065 RVA: 0x001334EB File Offset: 0x001316EB
		public void PauseMusic()
		{
			if (this.bgmPlayer.clip != null)
			{
				this.bgmPlayer.Pause();
			}
		}

		// Token: 0x06008512 RID: 34066 RVA: 0x0013350B File Offset: 0x0013170B
		public void UnPauseMusic()
		{
			if (this.bgmPlayer.clip != null)
			{
				if (this.bgmPlayer.isPlaying)
				{
					this.bgmPlayer.UnPause();
					return;
				}
				this.PlayMusic(this.bgmPlayer.clip);
			}
		}

		// Token: 0x06008513 RID: 34067 RVA: 0x0013354C File Offset: 0x0013174C
		public void Initialize(Action onComplete = null)
		{
			if (!this.initialized && !this.initializing)
			{
				this.initializing = true;
				this.bgmPlayer = base.gameObject.GetComponent<AudioSource>();
				this.Load(delegate
				{
					this.initializing = false;
					this.initialized = true;
					if (!string.IsNullOrEmpty(this.currentBGMName))
					{
						this.PlayMusic(this.currentBGMName, false);
					}
					Action onComplete3 = onComplete;
					if (onComplete3 == null)
					{
						return;
					}
					onComplete3();
				});
				return;
			}
			Action onComplete2 = onComplete;
			if (onComplete2 == null)
			{
				return;
			}
			onComplete2();
		}

		// Token: 0x06008514 RID: 34068 RVA: 0x001335B8 File Offset: 0x001317B8
		private void Load(Action onComplete)
		{
			AssetDB instance = Locator<AssetDB>.Instance;
			foreach (string text in instance.GetAddresses("sfx"))
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				this.audioClips[fileNameWithoutExtension] = instance.Get<AudioClip>(text);
			}
			if (onComplete != null)
			{
				onComplete();
			}
		}

		// Token: 0x06008515 RID: 34069 RVA: 0x0013362C File Offset: 0x0013182C
		private void PlayMusic(AudioClip clip)
		{
			if (clip != null)
			{
				this.bgmPlayer.clip = clip;
				this.bgmPlayer.loop = true;
				this.bgmPlayer.Play();
				return;
			}
			Log.Warning("Music clip is null", null);
			this.bgmPlayer.Stop();
		}

		// Token: 0x04003E6E RID: 15982
		public List<SFXPlayer> sfxPlayerPools = new List<SFXPlayer>();

		// Token: 0x04003E6F RID: 15983
		public AudioSource bgmPlayer;

		// Token: 0x04003E70 RID: 15984
		public string currentBGMName = string.Empty;

		// Token: 0x04003E71 RID: 15985
		public readonly Dictionary<string, AudioClip> audioClips = new Dictionary<string, AudioClip>();

		// Token: 0x04003E72 RID: 15986
		private bool initialized;

		// Token: 0x04003E73 RID: 15987
		private bool initializing;
	}
}
