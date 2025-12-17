using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using EasyButtons;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x02001384 RID: 4996
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Transitioning"
	})]
	public class SoundFx<T> : UnitySingleton<T> where T : MonoBehaviour
	{
		// Token: 0x17001882 RID: 6274
		// (get) Token: 0x06009059 RID: 36953 RVA: 0x0015A2E9 File Offset: 0x001584E9
		// (set) Token: 0x0600905A RID: 36954 RVA: 0x0015A2F1 File Offset: 0x001584F1
		public virtual int maxConcurrent { get; set; } = 2;

		// Token: 0x0600905B RID: 36955 RVA: 0x0015A2FC File Offset: 0x001584FC
		public virtual void Clear()
		{
			this.clips.Clear();
			foreach (KeyValuePair<AudioSource, AudioClip> keyValuePair in this.sources)
			{
				UnityEngine.Object.Destroy(keyValuePair.Key);
			}
			this.sources.Clear();
			this.getVolumn = (() => 1f);
		}

		// Token: 0x0600905C RID: 36956 RVA: 0x000072EE File Offset: 0x000054EE
		[Button]
		public virtual void Preload(params string[] keys)
		{
		}

		// Token: 0x0600905D RID: 36957 RVA: 0x0015A390 File Offset: 0x00158590
		public static Dictionary<string, AudioClip> PreloadResources(string folder, params string[] keys)
		{
			if (keys == null || keys.Length == 0)
			{
				return Resources.LoadAll<AudioClip>(folder).ToDictionary((AudioClip x) => x.name, (AudioClip x) => x);
			}
			Dictionary<string, AudioClip> dictionary = new Dictionary<string, AudioClip>();
			foreach (string str in keys)
			{
				AudioClip audioClip = Resources.Load<AudioClip>(folder + "/" + str);
				if (audioClip && !dictionary.ContainsKey(audioClip.name))
				{
					dictionary.Add(audioClip.name, audioClip);
				}
			}
			return dictionary;
		}

		// Token: 0x0600905E RID: 36958 RVA: 0x0015A444 File Offset: 0x00158644
		protected virtual AudioSource getAudioSource()
		{
			if (this.sources.Count((KeyValuePair<AudioSource, AudioClip> x) => x.Key.isPlaying) > this.maxConcurrent)
			{
				return null;
			}
			KeyValuePair<AudioSource, AudioClip> keyValuePair = this.sources.FirstOrDefault((KeyValuePair<AudioSource, AudioClip> x) => !x.Key.isPlaying);
			if (keyValuePair.Key != null)
			{
				return keyValuePair.Key;
			}
			AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
			this.sources.Add(audioSource, null);
			return audioSource;
		}

		// Token: 0x0600905F RID: 36959 RVA: 0x0015A4E4 File Offset: 0x001586E4
		[Button]
		public virtual void Stop(string key)
		{
			KeyValuePair<AudioSource, AudioClip> keyValuePair = this.sources.FirstOrDefault((KeyValuePair<AudioSource, AudioClip> x) => x.Value.name == key);
			if (keyValuePair.Key != null)
			{
				keyValuePair.Key.Stop();
			}
		}

		// Token: 0x06009060 RID: 36960 RVA: 0x0015A534 File Offset: 0x00158734
		[Button]
		public virtual void PlayOneShot(string key)
		{
			if (this.clips.ContainsKey(key))
			{
				AudioClip audioClip = this.clips[key];
				AudioSource audioSource = this.getAudioSource();
				if (audioSource != null)
				{
					AudioSource audioSource2 = audioSource;
					Func<float> func = this.getVolumn;
					audioSource2.volume = ((func != null) ? func() : 1f);
					audioSource.PlayOneShot(audioClip);
					this.sources[audioSource] = audioClip;
				}
			}
		}

		// Token: 0x0400464A RID: 17994
		public Func<float> getVolumn = () => 1f;

		// Token: 0x0400464B RID: 17995
		public Action<string[], Action<Dictionary<string, AudioClip>>> asyncLoader;

		// Token: 0x0400464C RID: 17996
		protected Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

		// Token: 0x0400464D RID: 17997
		protected readonly Dictionary<AudioSource, AudioClip> sources = new Dictionary<AudioSource, AudioClip>();
	}
}
