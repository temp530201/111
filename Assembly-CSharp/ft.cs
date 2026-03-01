using System;
using System.IO;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000191 RID: 401
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class ft
{
	// Token: 0x06001F4C RID: 8012 RVA: 0x000FF300 File Offset: 0x000FD500
	public static void djx(string a)
	{
		if (!Directory.Exists(a))
		{
			Debug.Log(a.nvo());
			return;
		}
		Debug.Log(a.nvp());
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (File.Exists(Path.Combine(a, string.Format(a.kfd(), i))))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Debug.Log(a.nvq());
			return;
		}
		int num = 0;
		string[] array = new string[]
		{
			a.kff(),
			a.kfg(),
			a.kfh()
		};
		for (int j = 0; j < array.Length; j++)
		{
			string text = Path.Combine(a, array[j]);
			string text2 = Path.Combine(a, string.Format(a.kfd(), j));
			if (File.Exists(text))
			{
				try
				{
					File.Move(text, text2);
					num++;
					Debug.Log(string.Format(a.nvr(), array[j], j));
				}
				catch (Exception ex)
				{
					Debug.LogError(a.nvs() + array[j] + a.kcz() + ex.Message);
				}
			}
		}
		if (num > 0)
		{
			Debug.Log(string.Format(a.nvt(), num));
			return;
		}
		Debug.Log(a.nvu());
	}

	// Token: 0x06001F4D RID: 8013 RVA: 0x000FF450 File Offset: 0x000FD650
	public static void dni(string a)
	{
		if (!Directory.Exists(a))
		{
			Debug.Log(a.nvv());
			return;
		}
		Debug.Log(a.nvw());
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (File.Exists(Path.Combine(a, string.Format(a.nvx(), i))))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Debug.Log(a.nvy());
			return;
		}
		int num = 0;
		string[] array = new string[]
		{
			a.nvz(),
			a.nwa(),
			a.nwb()
		};
		for (int j = 0; j < array.Length; j++)
		{
			string text = Path.Combine(a, array[j]);
			string text2 = Path.Combine(a, string.Format(a.nwc(), j));
			if (File.Exists(text))
			{
				try
				{
					File.Move(text, text2);
					num++;
					Debug.Log(string.Format(a.nwd(), array[j], j));
				}
				catch (Exception ex)
				{
					Debug.LogError(a.nwe() + array[j] + a.nwf() + ex.Message);
				}
			}
		}
		if (num > 0)
		{
			Debug.Log(string.Format(a.nwg(), num));
			return;
		}
		Debug.Log(a.nwh());
	}

	// Token: 0x06001F4E RID: 8014 RVA: 0x000FF5A0 File Offset: 0x000FD7A0
	public static bool djy(string a)
	{
		if (!Directory.Exists(a))
		{
			return false;
		}
		foreach (string text in new string[]
		{
			a.kff(),
			a.kfg(),
			a.kfh()
		})
		{
			if (File.Exists(Path.Combine(a, text)))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001F4F RID: 8015 RVA: 0x000FF5FC File Offset: 0x000FD7FC
	public static void jra(string a)
	{
		if (!Directory.Exists(a))
		{
			Debug.Log(a.nwi());
			return;
		}
		Debug.Log(a.nwj());
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (File.Exists(Path.Combine(a, string.Format(a.nwk(), i))))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Debug.Log(a.nwl());
			return;
		}
		int num = 0;
		string[] array = new string[]
		{
			a.nwm(),
			a.nwn(),
			a.nwo()
		};
		for (int j = 0; j < array.Length; j++)
		{
			string text = Path.Combine(a, array[j]);
			string text2 = Path.Combine(a, string.Format(a.nwp(), j));
			if (File.Exists(text))
			{
				try
				{
					File.Move(text, text2);
					num++;
					Debug.Log(string.Format(a.nwq(), array[j], j));
				}
				catch (Exception ex)
				{
					Debug.LogError(a.nwr() + array[j] + a.nws() + ex.Message);
				}
			}
		}
		if (num > 0)
		{
			Debug.Log(string.Format(a.nwt(), num));
			return;
		}
		Debug.Log(a.nwu());
	}
}
