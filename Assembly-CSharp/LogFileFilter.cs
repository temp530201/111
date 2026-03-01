using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001B6 RID: 438
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class LogFileFilter : MonoBehaviour
{
	// Token: 0x06002385 RID: 9093 RVA: 0x0011D90C File Offset: 0x0011BB0C
	public static void dvq(string a)
	{
		if (LogFileFilter.ksw != null && !string.IsNullOrEmpty(a))
		{
			List<string> list = LogFileFilter.ksx;
			lock (list)
			{
				if (!LogFileFilter.ksx.Contains(a.ToLower()))
				{
					LogFileFilter.ksx.Add(a.ToLower());
				}
			}
		}
	}

	// Token: 0x06002386 RID: 9094 RVA: 0x0011D97C File Offset: 0x0011BB7C
	public static string ktc()
	{
		return LogFileFilter.ksy;
	}

	// Token: 0x06002387 RID: 9095 RVA: 0x0011D983 File Offset: 0x0011BB83
	private void ws()
	{
		if (LogFileFilter.ksw == null)
		{
			LogFileFilter.ksw = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this.dvl();
			return;
		}
		if (LogFileFilter.ksw != this)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06002388 RID: 9096 RVA: 0x0011D9C4 File Offset: 0x0011BBC4
	private void exn(string a, string b, LogType c)
	{
		try
		{
			if (LogFileFilter.ksz == null)
			{
				LogFileFilter.ksz = new StreamWriter(LogFileFilter.ksy, true, Encoding.UTF8);
			}
			string text = DateTime.Now.ToString(a.sbv());
			string text2 = string.Format(a.sbw(), text, c, a);
			if (!string.IsNullOrEmpty(b) && c == LogType.Error)
			{
				text2 = text2 + a.sbx() + b;
			}
			LogFileFilter.ksz.WriteLine(text2);
			LogFileFilter.ksz.Flush();
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06002389 RID: 9097 RVA: 0x0011DA58 File Offset: 0x0011BC58
	// Note: this type is marked as 'beforefieldinit'.
	static LogFileFilter()
	{
		b.b();
		LogFileFilter.ksx = new List<string>();
		LogFileFilter.kta = false;
	}

	// Token: 0x0600238A RID: 9098 RVA: 0x0011DA70 File Offset: 0x0011BC70
	private bool hlt(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return false;
		}
		string text = a.ToLower();
		foreach (string text2 in LogFileFilter.ksx)
		{
			if (text.Contains(text2))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600238B RID: 9099 RVA: 0x0011DADC File Offset: 0x0011BCDC
	private void iem(string a, string b, LogType c)
	{
		try
		{
			if (LogFileFilter.ksz == null)
			{
				LogFileFilter.ksz = new StreamWriter(LogFileFilter.ksy, true, Encoding.UTF8);
			}
			string text = DateTime.Now.ToString(a.sby());
			string text2 = string.Format(a.sbz(), text, c, a);
			if (!string.IsNullOrEmpty(b) && c == LogType.Error)
			{
				text2 = text2 + a.sca() + b;
			}
			LogFileFilter.ksz.WriteLine(text2);
			LogFileFilter.ksz.Flush();
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x0600238C RID: 9100 RVA: 0x0011DB70 File Offset: 0x0011BD70
	private bool dvo(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return false;
		}
		string text = a.ToLower();
		foreach (string text2 in LogFileFilter.ksx)
		{
			if (text.Contains(text2))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600238D RID: 9101 RVA: 0x0011D97C File Offset: 0x0011BB7C
	public static string dvr()
	{
		return LogFileFilter.ksy;
	}

	// Token: 0x0600238E RID: 9102 RVA: 0x0011DBDC File Offset: 0x0011BDDC
	private void dvn(string a, string b, LogType c)
	{
		if (c == LogType.Warning && this.dvo(a))
		{
			return;
		}
		this.dvp(a, b, c);
	}

	// Token: 0x0600238F RID: 9103 RVA: 0x0011D983 File Offset: 0x0011BB83
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (LogFileFilter.ksw == null)
		{
			LogFileFilter.ksw = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this.dvl();
			return;
		}
		if (LogFileFilter.ksw != this)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06002390 RID: 9104 RVA: 0x0011DBF5 File Offset: 0x0011BDF5
	private void lpl()
	{
		Application.logMessageReceivedThreaded -= this.dvn;
		if (LogFileFilter.ksz != null)
		{
			LogFileFilter.ksz.Close();
			LogFileFilter.ksz = null;
		}
	}

	// Token: 0x06002391 RID: 9105 RVA: 0x0011DBF5 File Offset: 0x0011BDF5
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		Application.logMessageReceivedThreaded -= this.dvn;
		if (LogFileFilter.ksz != null)
		{
			LogFileFilter.ksz.Close();
			LogFileFilter.ksz = null;
		}
	}

	// Token: 0x06002392 RID: 9106 RVA: 0x0011DC20 File Offset: 0x0011BE20
	public static void gvy(string a)
	{
		if (LogFileFilter.ksw != null && !string.IsNullOrEmpty(a))
		{
			List<string> list = LogFileFilter.ksx;
			lock (list)
			{
				if (!LogFileFilter.ksx.Contains(a.ToLower()))
				{
					LogFileFilter.ksx.Add(a.ToLower());
				}
			}
		}
	}

	// Token: 0x06002393 RID: 9107 RVA: 0x0011DC90 File Offset: 0x0011BE90
	public static void tm(string a)
	{
		if (LogFileFilter.ksw != null && !string.IsNullOrEmpty(a))
		{
			List<string> list = LogFileFilter.ksx;
			lock (list)
			{
				if (!LogFileFilter.ksx.Contains(a.ToLower()))
				{
					LogFileFilter.ksx.Add(a.ToLower());
				}
			}
		}
	}

	// Token: 0x06002394 RID: 9108 RVA: 0x0011DD00 File Offset: 0x0011BF00
	private void bqz()
	{
		if (LogFileFilter.kta)
		{
			return;
		}
		this.dvm();
		LogFileFilter.ksy = Path.Combine(Application.persistentDataPath, a.scb());
		Application.logMessageReceivedThreaded += this.dvn;
		Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
		LogFileFilter.kta = true;
		Debug.Log(a.scc());
	}

	// Token: 0x06002395 RID: 9109 RVA: 0x0011DD58 File Offset: 0x0011BF58
	private void dvp(string a, string b, LogType c)
	{
		try
		{
			if (LogFileFilter.ksz == null)
			{
				LogFileFilter.ksz = new StreamWriter(LogFileFilter.ksy, true, Encoding.UTF8);
			}
			string text = DateTime.Now.ToString(a.scd());
			string text2 = string.Format(a.sce(), text, c, a);
			if (!string.IsNullOrEmpty(b) && c == LogType.Error)
			{
				text2 = text2 + a.hvq() + b;
			}
			LogFileFilter.ksz.WriteLine(text2);
			LogFileFilter.ksz.Flush();
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06002396 RID: 9110 RVA: 0x0011DBF5 File Offset: 0x0011BDF5
	private void exz()
	{
		Application.logMessageReceivedThreaded -= this.dvn;
		if (LogFileFilter.ksz != null)
		{
			LogFileFilter.ksz.Close();
			LogFileFilter.ksz = null;
		}
	}

	// Token: 0x06002397 RID: 9111 RVA: 0x0011DBF5 File Offset: 0x0011BDF5
	private void bij()
	{
		Application.logMessageReceivedThreaded -= this.dvn;
		if (LogFileFilter.ksz != null)
		{
			LogFileFilter.ksz.Close();
			LogFileFilter.ksz = null;
		}
	}

	// Token: 0x06002399 RID: 9113 RVA: 0x0011DDEC File Offset: 0x0011BFEC
	public static void ijs(string a)
	{
		if (LogFileFilter.ksw != null && !string.IsNullOrEmpty(a))
		{
			List<string> list = LogFileFilter.ksx;
			lock (list)
			{
				if (!LogFileFilter.ksx.Contains(a.ToLower()))
				{
					LogFileFilter.ksx.Add(a.ToLower());
				}
			}
		}
	}

	// Token: 0x0600239A RID: 9114 RVA: 0x0011DBDC File Offset: 0x0011BDDC
	private void dcc(string a, string b, LogType c)
	{
		if (c == LogType.Warning && this.dvo(a))
		{
			return;
		}
		this.dvp(a, b, c);
	}

	// Token: 0x0600239B RID: 9115 RVA: 0x0011DE5C File Offset: 0x0011C05C
	private bool jvu(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return false;
		}
		string text = a.ToLower();
		foreach (string text2 in LogFileFilter.ksx)
		{
			if (text.Contains(text2))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600239C RID: 9116 RVA: 0x0011DEC8 File Offset: 0x0011C0C8
	private void dvm()
	{
		LogFileFilter.ksx.Add(a.scf());
		LogFileFilter.ksx.Add(a.scg());
		LogFileFilter.ksx.Add(a.sch());
		LogFileFilter.ksx.Add(a.sci());
		LogFileFilter.ksx.Add(a.scj());
		LogFileFilter.ksx.Add(a.sck());
	}

	// Token: 0x0600239D RID: 9117 RVA: 0x0011DF30 File Offset: 0x0011C130
	private void cyd()
	{
		LogFileFilter.ksx.Add(a.scl());
		LogFileFilter.ksx.Add(a.scm());
		LogFileFilter.ksx.Add(a.scn());
		LogFileFilter.ksx.Add(a.sco());
		LogFileFilter.ksx.Add(a.scp());
		LogFileFilter.ksx.Add(a.scq());
	}

	// Token: 0x0600239E RID: 9118 RVA: 0x0011D983 File Offset: 0x0011BB83
	private void nju()
	{
		if (LogFileFilter.ksw == null)
		{
			LogFileFilter.ksw = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this.dvl();
			return;
		}
		if (LogFileFilter.ksw != this)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x0600239F RID: 9119 RVA: 0x0011DF98 File Offset: 0x0011C198
	private void kee()
	{
		if (LogFileFilter.kta)
		{
			return;
		}
		this.dvm();
		LogFileFilter.ksy = Path.Combine(Application.persistentDataPath, a.scr());
		Application.logMessageReceivedThreaded += this.dvn;
		Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
		LogFileFilter.kta = true;
		Debug.Log(a.scs());
	}

	// Token: 0x060023A0 RID: 9120 RVA: 0x0011DFF0 File Offset: 0x0011C1F0
	private bool jgo(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return false;
		}
		string text = a.ToLower();
		foreach (string text2 in LogFileFilter.ksx)
		{
			if (text.Contains(text2))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060023A1 RID: 9121 RVA: 0x0011DBF5 File Offset: 0x0011BDF5
	private void cuj()
	{
		Application.logMessageReceivedThreaded -= this.dvn;
		if (LogFileFilter.ksz != null)
		{
			LogFileFilter.ksz.Close();
			LogFileFilter.ksz = null;
		}
	}

	// Token: 0x060023A2 RID: 9122 RVA: 0x0011D983 File Offset: 0x0011BB83
	private void gjw()
	{
		if (LogFileFilter.ksw == null)
		{
			LogFileFilter.ksw = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this.dvl();
			return;
		}
		if (LogFileFilter.ksw != this)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060023A3 RID: 9123 RVA: 0x0011E05C File Offset: 0x0011C25C
	public static void gwt(string a)
	{
		if (LogFileFilter.ksw != null && !string.IsNullOrEmpty(a))
		{
			List<string> list = LogFileFilter.ksx;
			lock (list)
			{
				if (!LogFileFilter.ksx.Contains(a.ToLower()))
				{
					LogFileFilter.ksx.Add(a.ToLower());
				}
			}
		}
	}

	// Token: 0x060023A4 RID: 9124 RVA: 0x0011E0CC File Offset: 0x0011C2CC
	private void dvl()
	{
		if (LogFileFilter.kta)
		{
			return;
		}
		this.dvm();
		LogFileFilter.ksy = Path.Combine(Application.persistentDataPath, a.sct());
		Application.logMessageReceivedThreaded += this.dvn;
		Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
		LogFileFilter.kta = true;
		Debug.Log(a.scu());
	}

	// Token: 0x040009DC RID: 2524
	private static LogFileFilter ksw;

	// Token: 0x040009DD RID: 2525
	private static List<string> ksx;

	// Token: 0x040009DE RID: 2526
	private static string ksy;

	// Token: 0x040009DF RID: 2527
	private static StreamWriter ksz;

	// Token: 0x040009E0 RID: 2528
	private static bool kta;
}
