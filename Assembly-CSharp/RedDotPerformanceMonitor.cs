using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200012B RID: 299
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class RedDotPerformanceMonitor : MonoBehaviour
{
	// Token: 0x0600175B RID: 5979 RVA: 0x000C6744 File Offset: 0x000C4944
	public void edc(string a, long b)
	{
		if (!this.enableMonitoring)
		{
			return;
		}
		if (!this.kht.ContainsKey(a))
		{
			this.kht[a] = default(RedDotPerformanceMonitor.PerformanceData);
		}
		RedDotPerformanceMonitor.PerformanceData performanceData = this.kht[a];
		performanceData.callCount++;
		performanceData.totalTime += b;
		performanceData.maxTime = Math.Max(performanceData.maxTime, b);
		performanceData.avgTime = (float)performanceData.totalTime / (float)performanceData.callCount;
		this.kht[a] = performanceData;
	}

	// Token: 0x0600175C RID: 5980 RVA: 0x000C67D8 File Offset: 0x000C49D8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (RedDotPerformanceMonitor.khv == null)
		{
			RedDotPerformanceMonitor.khv = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600175D RID: 5981 RVA: 0x000C6804 File Offset: 0x000C4A04
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.enableMonitoring && Time.time - this.khu >= this.updateInterval)
		{
			this.cqi();
			this.cqj();
			this.khu = Time.time;
		}
	}

	// Token: 0x0600175E RID: 5982 RVA: 0x000C6839 File Offset: 0x000C4A39
	[CompilerGenerated]
	private static void ohp(RedDotPerformanceMonitor a)
	{
		RedDotPerformanceMonitor.<khv>k__BackingField = a;
	}

	// Token: 0x0600175F RID: 5983 RVA: 0x000C6841 File Offset: 0x000C4A41
	[CompilerGenerated]
	public static RedDotPerformanceMonitor drt()
	{
		return RedDotPerformanceMonitor.<khv>k__BackingField;
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x000C6848 File Offset: 0x000C4A48
	public static IDisposable jcm(string a)
	{
		return new RedDotPerformanceMonitor.dx(a);
	}

	// Token: 0x06001761 RID: 5985 RVA: 0x000C6850 File Offset: 0x000C4A50
	private void ofq()
	{
		this.kht.Clear();
	}

	// Token: 0x06001762 RID: 5986 RVA: 0x000C6804 File Offset: 0x000C4A04
	private void jaa()
	{
		if (this.enableMonitoring && Time.time - this.khu >= this.updateInterval)
		{
			this.cqi();
			this.cqj();
			this.khu = Time.time;
		}
	}

	// Token: 0x06001763 RID: 5987 RVA: 0x000C6860 File Offset: 0x000C4A60
	private void cqi()
	{
		if (this.kht.Count == 0)
		{
			return;
		}
		Debug.Log(a.jyt());
		foreach (KeyValuePair<string, RedDotPerformanceMonitor.PerformanceData> keyValuePair in this.kht)
		{
			RedDotPerformanceMonitor.PerformanceData value = keyValuePair.Value;
			Debug.Log(string.Format(a.jyu(), keyValuePair.Key, value.callCount) + string.Format(a.jyv(), value.avgTime) + string.Format(a.jyw(), value.maxTime) + string.Format(a.jyx(), value.totalTime));
		}
		Debug.Log(a.jyy());
	}

	// Token: 0x06001764 RID: 5988 RVA: 0x000C6841 File Offset: 0x000C4A41
	[CompilerGenerated]
	public static RedDotPerformanceMonitor fwi()
	{
		return RedDotPerformanceMonitor.<khv>k__BackingField;
	}

	// Token: 0x06001766 RID: 5990 RVA: 0x000C6848 File Offset: 0x000C4A48
	public static IDisposable ibx(string a)
	{
		return new RedDotPerformanceMonitor.dx(a);
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06001767 RID: 5991 RVA: 0x000C6841 File Offset: 0x000C4A41
	// (set) Token: 0x06001775 RID: 6005 RVA: 0x000C6839 File Offset: 0x000C4A39
	public static RedDotPerformanceMonitor khv { get; private set; }

	// Token: 0x06001768 RID: 5992 RVA: 0x000C67D8 File Offset: 0x000C49D8
	private void mpa()
	{
		if (RedDotPerformanceMonitor.khv == null)
		{
			RedDotPerformanceMonitor.khv = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001769 RID: 5993 RVA: 0x000C6804 File Offset: 0x000C4A04
	private void drc()
	{
		if (this.enableMonitoring && Time.time - this.khu >= this.updateInterval)
		{
			this.cqi();
			this.cqj();
			this.khu = Time.time;
		}
	}

	// Token: 0x0600176A RID: 5994 RVA: 0x000C67D8 File Offset: 0x000C49D8
	private void hbz()
	{
		if (RedDotPerformanceMonitor.khv == null)
		{
			RedDotPerformanceMonitor.khv = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600176B RID: 5995 RVA: 0x000C6848 File Offset: 0x000C4A48
	public static IDisposable odd(string a)
	{
		return new RedDotPerformanceMonitor.dx(a);
	}

	// Token: 0x0600176C RID: 5996 RVA: 0x000C6839 File Offset: 0x000C4A39
	[CompilerGenerated]
	private static void cwe(RedDotPerformanceMonitor a)
	{
		RedDotPerformanceMonitor.<khv>k__BackingField = a;
	}

	// Token: 0x0600176D RID: 5997 RVA: 0x000C6968 File Offset: 0x000C4B68
	public void cqh(string a, long b)
	{
		if (!this.enableMonitoring)
		{
			return;
		}
		if (!this.kht.ContainsKey(a))
		{
			this.kht[a] = default(RedDotPerformanceMonitor.PerformanceData);
		}
		RedDotPerformanceMonitor.PerformanceData performanceData = this.kht[a];
		performanceData.callCount++;
		performanceData.totalTime += b;
		performanceData.maxTime = Math.Max(performanceData.maxTime, b);
		performanceData.avgTime = (float)performanceData.totalTime / (float)performanceData.callCount;
		this.kht[a] = performanceData;
	}

	// Token: 0x0600176E RID: 5998 RVA: 0x000C6841 File Offset: 0x000C4A41
	[CompilerGenerated]
	public static RedDotPerformanceMonitor eua()
	{
		return RedDotPerformanceMonitor.<khv>k__BackingField;
	}

	// Token: 0x0600176F RID: 5999 RVA: 0x000C6804 File Offset: 0x000C4A04
	private void nxz()
	{
		if (this.enableMonitoring && Time.time - this.khu >= this.updateInterval)
		{
			this.cqi();
			this.cqj();
			this.khu = Time.time;
		}
	}

	// Token: 0x06001770 RID: 6000 RVA: 0x000C6850 File Offset: 0x000C4A50
	private void iax()
	{
		this.kht.Clear();
	}

	// Token: 0x06001771 RID: 6001 RVA: 0x000C6850 File Offset: 0x000C4A50
	private void mvi()
	{
		this.kht.Clear();
	}

	// Token: 0x06001772 RID: 6002 RVA: 0x000C69FC File Offset: 0x000C4BFC
	private void ddr()
	{
		if (this.kht.Count == 0)
		{
			return;
		}
		Debug.Log(a.jyz());
		foreach (KeyValuePair<string, RedDotPerformanceMonitor.PerformanceData> keyValuePair in this.kht)
		{
			RedDotPerformanceMonitor.PerformanceData value = keyValuePair.Value;
			Debug.Log(string.Format(a.jza(), keyValuePair.Key, value.callCount) + string.Format(a.jzb(), value.avgTime) + string.Format(a.jzc(), value.maxTime) + string.Format(a.jzd(), value.totalTime));
		}
		Debug.Log(a.jze());
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x000C6850 File Offset: 0x000C4A50
	private void ikp()
	{
		this.kht.Clear();
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x000C6839 File Offset: 0x000C4A39
	[CompilerGenerated]
	private static void mzq(RedDotPerformanceMonitor a)
	{
		RedDotPerformanceMonitor.<khv>k__BackingField = a;
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x000C6841 File Offset: 0x000C4A41
	[CompilerGenerated]
	public static RedDotPerformanceMonitor nvl()
	{
		return RedDotPerformanceMonitor.<khv>k__BackingField;
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x000C6848 File Offset: 0x000C4A48
	public static IDisposable cqk(string a)
	{
		return new RedDotPerformanceMonitor.dx(a);
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x000C6850 File Offset: 0x000C4A50
	private void cqj()
	{
		this.kht.Clear();
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x000C6839 File Offset: 0x000C4A39
	[CompilerGenerated]
	private static void cok(RedDotPerformanceMonitor a)
	{
		RedDotPerformanceMonitor.<khv>k__BackingField = a;
	}

	// Token: 0x0400070C RID: 1804
	[Header("性能统计")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool enableMonitoring = true;

	// Token: 0x0400070D RID: 1805
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float updateInterval = 1f;

	// Token: 0x0400070E RID: 1806
	private Dictionary<string, RedDotPerformanceMonitor.PerformanceData> kht = new Dictionary<string, RedDotPerformanceMonitor.PerformanceData>();

	// Token: 0x0400070F RID: 1807
	private float khu;

	// Token: 0x0200012C RID: 300
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private struct PerformanceData
	{
		// Token: 0x04000711 RID: 1809
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int callCount;

		// Token: 0x04000712 RID: 1810
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public long totalTime;

		// Token: 0x04000713 RID: 1811
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public long maxTime;

		// Token: 0x04000714 RID: 1812
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float avgTime;
	}

	// Token: 0x0200012D RID: 301
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private class dx : IDisposable
	{
		// Token: 0x0600177A RID: 6010 RVA: 0x000C6ADC File Offset: 0x000C4CDC
		public void bfh()
		{
			this.khs.Stop();
			if (RedDotPerformanceMonitor.khv != null)
			{
				RedDotPerformanceMonitor.khv.cqh(this.khr, this.khs.ElapsedTicks * 47L / Stopwatch.Frequency);
			}
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x000C6B28 File Offset: 0x000C4D28
		[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
		[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
		public void Dispose()
		{
			this.khs.Stop();
			if (RedDotPerformanceMonitor.khv != null)
			{
				RedDotPerformanceMonitor.khv.cqh(this.khr, this.khs.ElapsedTicks * 1000000L / Stopwatch.Frequency);
			}
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x000C6B78 File Offset: 0x000C4D78
		public void jtv()
		{
			this.khs.Stop();
			if (RedDotPerformanceMonitor.khv != null)
			{
				RedDotPerformanceMonitor.khv.cqh(this.khr, this.khs.ElapsedTicks * 83L / Stopwatch.Frequency);
			}
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x000C6BC2 File Offset: 0x000C4DC2
		public dx(string a)
		{
			this.khr = a;
			this.khs = Stopwatch.StartNew();
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x000C6BDC File Offset: 0x000C4DDC
		public void bje()
		{
			this.khs.Stop();
			if (RedDotPerformanceMonitor.khv != null)
			{
				RedDotPerformanceMonitor.khv.cqh(this.khr, this.khs.ElapsedTicks * -71L / Stopwatch.Frequency);
			}
		}

		// Token: 0x04000715 RID: 1813
		private string khr;

		// Token: 0x04000716 RID: 1814
		private Stopwatch khs;
	}
}
