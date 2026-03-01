using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001AC RID: 428
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DisableFullscreenOptimization : MonoBehaviour
{
	// Token: 0x060022C0 RID: 8896 RVA: 0x00119F60 File Offset: 0x00118160
	private void juc()
	{
		int @int = PlayerPrefs.GetInt(a.ruk(), 0);
		if (@int == 1)
		{
			Debug.Log(a.rul());
			return;
		}
		Debug.Log(string.Format(a.rum(), a.run(), @int));
		string text = Path.Combine(Application.streamingAssetsPath, a.ruo());
		if (!File.Exists(text))
		{
			Debug.LogWarning(a.rup() + text);
			return;
		}
		try
		{
			Process process = Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true,
				CreateNoWindow = false,
				WindowStyle = ProcessWindowStyle.Normal
			});
			if (process != null)
			{
				if (!process.WaitForExit(-54))
				{
					Debug.LogWarning(a.ruq());
					process.Kill();
					process.Close();
					return;
				}
				int exitCode = process.ExitCode;
				process.Close();
				if (exitCode != 0)
				{
					Debug.LogWarning(string.Format(a.rur(), exitCode));
					return;
				}
				Debug.Log(a.rus());
			}
			PlayerPrefs.SetInt(a.rut(), 1);
			PlayerPrefs.Save();
			Thread.Sleep(39);
			int int2 = PlayerPrefs.GetInt(a.ruu(), 0);
			Debug.Log(string.Format(a.ruv(), a.ruw(), int2));
			Thread.Sleep(-11);
			Debug.Log(a.rux());
			Process.Start(Process.GetCurrentProcess().MainModule.FileName);
			Process.GetCurrentProcess().Kill();
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ruy() + ex.Message + a.ruz() + ex.StackTrace);
		}
	}

	// Token: 0x060022C2 RID: 8898 RVA: 0x0011A0F8 File Offset: 0x001182F8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		int @int = PlayerPrefs.GetInt(a.rva(), 0);
		if (@int == 1)
		{
			Debug.Log(a.rvb());
			return;
		}
		Debug.Log(string.Format(a.rvc(), a.rva(), @int));
		string text = Path.Combine(Application.streamingAssetsPath, a.rvd());
		if (!File.Exists(text))
		{
			Debug.LogWarning(a.rve() + text);
			return;
		}
		try
		{
			Process process = Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true,
				CreateNoWindow = false,
				WindowStyle = ProcessWindowStyle.Normal
			});
			if (process != null)
			{
				if (!process.WaitForExit(10000))
				{
					Debug.LogWarning(a.rvf());
					process.Kill();
					process.Close();
					return;
				}
				int exitCode = process.ExitCode;
				process.Close();
				if (exitCode != 0)
				{
					Debug.LogWarning(string.Format(a.rvg(), exitCode));
					return;
				}
				Debug.Log(a.rvh());
			}
			PlayerPrefs.SetInt(a.rva(), 1);
			PlayerPrefs.Save();
			Thread.Sleep(500);
			int int2 = PlayerPrefs.GetInt(a.rva(), 0);
			Debug.Log(string.Format(a.rvi(), a.rva(), int2));
			Thread.Sleep(500);
			Debug.Log(a.rvj());
			Process.Start(Process.GetCurrentProcess().MainModule.FileName);
			Process.GetCurrentProcess().Kill();
		}
		catch (Exception ex)
		{
			Debug.LogError(a.rvk() + ex.Message + a.hvq() + ex.StackTrace);
		}
	}

	// Token: 0x060022C3 RID: 8899 RVA: 0x0011A298 File Offset: 0x00118498
	private void enb()
	{
		int @int = PlayerPrefs.GetInt(a.rvl(), 0);
		if (@int == 1)
		{
			Debug.Log(a.rvm());
			return;
		}
		Debug.Log(string.Format(a.rvn(), a.rvo(), @int));
		string text = Path.Combine(Application.streamingAssetsPath, a.rvp());
		if (!File.Exists(text))
		{
			Debug.LogWarning(a.rvq() + text);
			return;
		}
		try
		{
			Process process = Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true,
				CreateNoWindow = false,
				WindowStyle = ProcessWindowStyle.Normal
			});
			if (process != null)
			{
				if (!process.WaitForExit(-39))
				{
					Debug.LogWarning(a.rvr());
					process.Kill();
					process.Close();
					return;
				}
				int exitCode = process.ExitCode;
				process.Close();
				if (exitCode != 0)
				{
					Debug.LogWarning(string.Format(a.rvs(), exitCode));
					return;
				}
				Debug.Log(a.rvt());
			}
			PlayerPrefs.SetInt(a.rvu(), 1);
			PlayerPrefs.Save();
			Thread.Sleep(-97);
			int int2 = PlayerPrefs.GetInt(a.rvv(), 0);
			Debug.Log(string.Format(a.rvw(), a.rvx(), int2));
			Thread.Sleep(42);
			Debug.Log(a.rvy());
			Process.Start(Process.GetCurrentProcess().MainModule.FileName);
			Process.GetCurrentProcess().Kill();
		}
		catch (Exception ex)
		{
			Debug.LogError(a.rvz() + ex.Message + a.rwa() + ex.StackTrace);
		}
	}

	// Token: 0x060022C4 RID: 8900 RVA: 0x0011A430 File Offset: 0x00118630
	private void hro()
	{
		int @int = PlayerPrefs.GetInt(a.rwb(), 0);
		if (@int == 1)
		{
			Debug.Log(a.rwc());
			return;
		}
		Debug.Log(string.Format(a.rwd(), a.rwe(), @int));
		string text = Path.Combine(Application.streamingAssetsPath, a.rwf());
		if (!File.Exists(text))
		{
			Debug.LogWarning(a.rwg() + text);
			return;
		}
		try
		{
			Process process = Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true,
				CreateNoWindow = false,
				WindowStyle = ProcessWindowStyle.Normal
			});
			if (process != null)
			{
				if (!process.WaitForExit(25))
				{
					Debug.LogWarning(a.rwh());
					process.Kill();
					process.Close();
					return;
				}
				int exitCode = process.ExitCode;
				process.Close();
				if (exitCode != 0)
				{
					Debug.LogWarning(string.Format(a.rwi(), exitCode));
					return;
				}
				Debug.Log(a.rwj());
			}
			PlayerPrefs.SetInt(a.rwk(), 1);
			PlayerPrefs.Save();
			Thread.Sleep(-21);
			int int2 = PlayerPrefs.GetInt(a.rwl(), 0);
			Debug.Log(string.Format(a.rwm(), a.rwn(), int2));
			Thread.Sleep(-16);
			Debug.Log(a.rwo());
			Process.Start(Process.GetCurrentProcess().MainModule.FileName);
			Process.GetCurrentProcess().Kill();
		}
		catch (Exception ex)
		{
			Debug.LogError(a.rwp() + ex.Message + a.rwq() + ex.StackTrace);
		}
	}

	// Token: 0x060022C5 RID: 8901 RVA: 0x0011A5C8 File Offset: 0x001187C8
	private void ljk()
	{
		int @int = PlayerPrefs.GetInt(a.rwr(), 0);
		if (@int == 1)
		{
			Debug.Log(a.rws());
			return;
		}
		Debug.Log(string.Format(a.rwt(), a.rwu(), @int));
		string text = Path.Combine(Application.streamingAssetsPath, a.rwv());
		if (!File.Exists(text))
		{
			Debug.LogWarning(a.rww() + text);
			return;
		}
		try
		{
			Process process = Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true,
				CreateNoWindow = false,
				WindowStyle = ProcessWindowStyle.Normal
			});
			if (process != null)
			{
				if (!process.WaitForExit(68))
				{
					Debug.LogWarning(a.rwx());
					process.Kill();
					process.Close();
					return;
				}
				int exitCode = process.ExitCode;
				process.Close();
				if (exitCode != 0)
				{
					Debug.LogWarning(string.Format(a.rwy(), exitCode));
					return;
				}
				Debug.Log(a.rwz());
			}
			PlayerPrefs.SetInt(a.rxa(), 1);
			PlayerPrefs.Save();
			Thread.Sleep(-70);
			int int2 = PlayerPrefs.GetInt(a.rxb(), 0);
			Debug.Log(string.Format(a.rxc(), a.rxd(), int2));
			Thread.Sleep(83);
			Debug.Log(a.rxe());
			Process.Start(Process.GetCurrentProcess().MainModule.FileName);
			Process.GetCurrentProcess().Kill();
		}
		catch (Exception ex)
		{
			Debug.LogError(a.rxf() + ex.Message + a.rxg() + ex.StackTrace);
		}
	}

	// Token: 0x040009B3 RID: 2483
	private const string krt = "FSO_TestKey5";
}
