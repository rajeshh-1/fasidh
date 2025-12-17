using System;
using System.Collections;
using System.IO;
using Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

namespace Axie
{
	// Token: 0x02001125 RID: 4389
	public class AssetFetcher
	{
		// Token: 0x060084D1 RID: 34001 RVA: 0x001324AF File Offset: 0x001306AF
		private static IEnumerator CreateFileTextRequest(string localPath, UnityAction<ErrorMessage, TextAsset> onComplete)
		{
			if (File.Exists(localPath))
			{
				UnityWebRequest wr = UnityWebRequest.Get("file://" + localPath);
				yield return wr.SendWebRequest();
				if (wr.error == null)
				{
					string text = wr.downloadHandler.text;
					if (text != null)
					{
						if (onComplete != null)
						{
							onComplete(null, new TextAsset(text));
						}
						yield break;
					}
				}
				File.Delete(localPath);
				if (onComplete != null)
				{
					onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.FileInvalid, "File Invalid"), null);
				}
				wr = null;
			}
			else if (onComplete != null)
			{
				onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.FileNotFound, "File Not Found"), null);
			}
			yield break;
		}

		// Token: 0x060084D2 RID: 34002 RVA: 0x001324C5 File Offset: 0x001306C5
		private static IEnumerator CreateFileBinaryRequest(string localPath, UnityAction<ErrorMessage, byte[]> onComplete)
		{
			if (File.Exists(localPath))
			{
				UnityWebRequest wr = UnityWebRequest.Get("file://" + localPath);
				yield return wr.SendWebRequest();
				if (wr.error == null)
				{
					byte[] data = wr.downloadHandler.data;
					if (data != null)
					{
						if (onComplete != null)
						{
							onComplete(null, data);
						}
						yield break;
					}
				}
				File.Delete(localPath);
				if (onComplete != null)
				{
					onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.FileInvalid, "File Invalid"), null);
				}
				wr = null;
			}
			else if (onComplete != null)
			{
				onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.FileNotFound, "File Not Found"), null);
			}
			yield break;
		}

		// Token: 0x060084D3 RID: 34003 RVA: 0x001324DB File Offset: 0x001306DB
		public static IEnumerator CreateTextRequestWithCache(string url, bool isForce, UnityAction<ErrorMessage, TextAsset> onComplete)
		{
			string localPath = Utils.GetLocalFilePath(url);
			if (File.Exists(localPath))
			{
				if (!isForce)
				{
					yield return AssetFetcher.CreateFileTextRequest(localPath, onComplete);
					yield break;
				}
				File.Delete(localPath);
			}
			float timer = 0f;
			bool failed = false;
			UnityWebRequest wr = UnityWebRequest.Get(url);
			UnityWebRequestAsyncOperation op = wr.SendWebRequest();
			while (!op.isDone)
			{
				if (timer > 15f)
				{
					wr.Abort();
					failed = true;
					break;
				}
				timer += Time.unscaledDeltaTime;
				yield return null;
			}
			if (failed)
			{
				if (onComplete != null)
				{
					onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.RequestTimeout, "Request file timeout"), null);
				}
			}
			else if (wr.error == null)
			{
				string text = wr.downloadHandler.text;
				string directoryName = Path.GetDirectoryName(localPath);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllBytes(localPath, wr.downloadHandler.data);
				onComplete(null, new TextAsset(text));
			}
			else
			{
				onComplete(ErrorMessage.ServerErrorMessage(wr.responseCode, "TextRequestError: " + wr.error, "", null), null);
			}
			wr = null;
			op = null;
			yield break;
		}

		// Token: 0x060084D4 RID: 34004 RVA: 0x001324F8 File Offset: 0x001306F8
		public static IEnumerator CreateTextRequest(string url, UnityAction<ErrorMessage, TextAsset> onComplete)
		{
			float timer = 0f;
			bool failed = false;
			UnityWebRequest wr = UnityWebRequest.Get(url);
			UnityWebRequestAsyncOperation op = wr.SendWebRequest();
			while (!op.isDone)
			{
				if (timer > 15f)
				{
					wr.Abort();
					failed = true;
					break;
				}
				timer += Time.unscaledDeltaTime;
				yield return null;
			}
			if (failed)
			{
				if (onComplete != null)
				{
					onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.RequestTimeout, "Request file timeout"), null);
				}
				SignalHub.Emit<RequestErrorSignal>(new RequestErrorSignal
				{
					requestUrl = wr.url,
					errorCode = 1L,
					errorMessage = "Time out"
				});
			}
			else if (wr.error == null)
			{
				string text = wr.downloadHandler.text;
				onComplete(null, new TextAsset(text));
			}
			else
			{
				onComplete(ErrorMessage.ServerErrorMessage(wr.responseCode, "TextRequestError: " + wr.error, "", null), null);
				SignalHub.Emit<RequestErrorSignal>(new RequestErrorSignal
				{
					requestUrl = wr.url,
					errorCode = wr.responseCode,
					errorMessage = wr.error
				});
			}
			yield break;
		}

		// Token: 0x060084D5 RID: 34005 RVA: 0x0013250E File Offset: 0x0013070E
		public static IEnumerator CreateFileBinaryRequestWithCache(string url, bool isForce, UnityAction<ErrorMessage, byte[]> onComplete)
		{
			string localPath = Utils.GetLocalFilePath(url);
			if (File.Exists(localPath))
			{
				if (!isForce)
				{
					yield return AssetFetcher.CreateFileBinaryRequest(localPath, onComplete);
					yield break;
				}
				File.Delete(localPath);
			}
			float timer = 0f;
			bool failed = false;
			UnityWebRequest wr = UnityWebRequest.Get(url);
			UnityWebRequestAsyncOperation op = wr.SendWebRequest();
			while (!op.isDone)
			{
				if (timer > 15f)
				{
					wr.Abort();
					failed = true;
					break;
				}
				timer += Time.unscaledDeltaTime;
				yield return null;
			}
			if (failed)
			{
				if (onComplete != null)
				{
					onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.RequestTimeout, "Request file timeout"), null);
				}
				SignalHub.Emit<RequestErrorSignal>(new RequestErrorSignal
				{
					requestUrl = wr.url,
					errorCode = 1L,
					errorMessage = "Time out"
				});
			}
			else if (wr.error == null)
			{
				byte[] data = wr.downloadHandler.data;
				string directoryName = Path.GetDirectoryName(localPath);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllBytes(localPath, wr.downloadHandler.data);
				onComplete(null, data);
			}
			else
			{
				onComplete(ErrorMessage.ServerErrorMessage(wr.responseCode, "BinaryRequestError: " + wr.error, "", null), null);
				SignalHub.Emit<RequestErrorSignal>(new RequestErrorSignal
				{
					requestUrl = wr.url,
					errorCode = wr.responseCode,
					errorMessage = wr.error
				});
			}
			wr = null;
			op = null;
			yield break;
		}

		// Token: 0x060084D6 RID: 34006 RVA: 0x0013252B File Offset: 0x0013072B
		public static IEnumerator CreateFileTextureRequest(string localPath, UnityAction<ErrorMessage, Texture2D> onComplete)
		{
			if (File.Exists(localPath))
			{
				UnityWebRequest wr = UnityWebRequestTexture.GetTexture("file://" + localPath);
				yield return wr.SendWebRequest();
				if (wr.error == null)
				{
					Texture2D content = DownloadHandlerTexture.GetContent(wr);
					if (content != null)
					{
						onComplete(null, content);
						yield break;
					}
				}
				File.Delete(localPath);
				if (onComplete != null)
				{
					onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.FileInvalid, "File Invalid"), null);
				}
				wr = null;
			}
			else if (onComplete != null)
			{
				onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.FileNotFound, "File Not Found"), null);
			}
			yield break;
		}

		// Token: 0x060084D7 RID: 34007 RVA: 0x00132541 File Offset: 0x00130741
		public static IEnumerator CreateTextureRequestWithCache(string url, bool isForce, UnityAction<ErrorMessage, Texture2D> onComplete)
		{
			string localPath = Utils.GetLocalFilePath(url);
			if (File.Exists(localPath))
			{
				if (!isForce)
				{
					yield return AssetFetcher.CreateFileTextureRequest(localPath, onComplete);
					yield break;
				}
				File.Delete(localPath);
			}
			float timer = 0f;
			bool failed = false;
			UnityWebRequest wr = UnityWebRequestTexture.GetTexture(url);
			UnityWebRequestAsyncOperation op = wr.SendWebRequest();
			while (!op.isDone)
			{
				if (timer > 15f)
				{
					wr.Abort();
					failed = true;
					break;
				}
				timer += Time.unscaledDeltaTime;
				yield return null;
			}
			if (failed)
			{
				if (onComplete != null)
				{
					onComplete(ErrorMessage.ClientErrorMessage(ClientErrorCode.RequestTimeout, "Request texture timeout"), null);
				}
			}
			else if (wr.error == null)
			{
				Texture2D texture = ((DownloadHandlerTexture)wr.downloadHandler).texture;
				string directoryName = Path.GetDirectoryName(localPath);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllBytes(localPath, wr.downloadHandler.data);
				if (onComplete != null)
				{
					onComplete(null, texture);
				}
			}
			else if (onComplete != null)
			{
				onComplete(ErrorMessage.ServerErrorMessage(wr.responseCode, "[TextureRequest]" + wr.error, "", null), null);
			}
			wr = null;
			op = null;
			yield break;
		}

		// Token: 0x060084D8 RID: 34008 RVA: 0x00132560 File Offset: 0x00130760
		public static void CreateSpriteRequestWithCache(string url, UnityAction<ErrorMessage, Sprite> onComplete)
		{
			Runner.StartCoroutine(AssetFetcher.CreateTextureRequestWithCache(url, false, delegate(ErrorMessage error, Texture2D texture2D)
			{
				if (error != null)
				{
					UnityAction<ErrorMessage, Sprite> onComplete2 = onComplete;
					if (onComplete2 == null)
					{
						return;
					}
					onComplete2(error, null);
					return;
				}
				else
				{
					Sprite arg = Sprite.Create(texture2D, new Rect(Vector2.zero, new Vector2((float)texture2D.width, (float)texture2D.height)), new Vector2(0.5f, 0.5f));
					UnityAction<ErrorMessage, Sprite> onComplete3 = onComplete;
					if (onComplete3 == null)
					{
						return;
					}
					onComplete3(null, arg);
					return;
				}
			}), null);
		}
	}
}
