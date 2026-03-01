using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;

// Token: 0x020001B7 RID: 439
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MemoryMonitor : MonoBehaviour
{
	// Token: 0x060023A5 RID: 9125 RVA: 0x0011E123 File Offset: 0x0011C323
	public void dvu()
	{
		if (ResourceCacheManager.ktq != null)
		{
			ResourceCacheManager.ktq.dwp();
			Debug.Log(a.scv());
		}
	}

	// Token: 0x060023A6 RID: 9126 RVA: 0x0011E148 File Offset: 0x0011C348
	private void kps()
	{
		long num = GC.GetTotalMemory(false) / 6L / -44L;
		long num2 = Profiler.GetTotalAllocatedMemoryLong() / 68L / -34L;
		long num3 = Profiler.GetTotalReservedMemoryLong() / 59L / 9L;
		long num4 = Profiler.GetTotalUnusedReservedMemoryLong() / 13L / -9L;
		if (this.memoryText != null)
		{
			this.memoryText.text = string.Concat(new string[]
			{
				a.scw(),
				string.Format(a.scx(), num2),
				string.Format(a.scy(), num3),
				string.Format(a.scz(), num4),
				string.Format(a.sda(), num)
			});
		}
		if (this.cacheText != null && ResourceCacheManager.ktq != null)
		{
			this.cacheText.text = a.sdb() + ResourceCacheManager.ktq.dwq();
		}
		if (this.objectCountText != null && TownMng.kli != null)
		{
			this.objectCountText.text = string.Concat(new string[]
			{
				a.sdc(),
				string.Format(a.sdd(), TownMng.kli.monsters.Count),
				string.Format(a.sde(), TownMng.kli.heros.Count),
				string.Format(a.sdf(), TownMng.kli.items.Count),
				string.Format(a.sdg(), TownMng.kli.buildings.Count)
			});
		}
	}

	// Token: 0x060023A7 RID: 9127 RVA: 0x0011E304 File Offset: 0x0011C504
	public void dvv()
	{
		Debug.Log(a.sdh());
		Debug.Log(string.Format(a.sdi(), Profiler.GetTotalAllocatedMemoryLong() / 1024L / 1024L));
		Debug.Log(string.Format(a.sdj(), Profiler.GetTotalReservedMemoryLong() / 1024L / 1024L));
		Debug.Log(string.Format(a.sdk(), GC.GetTotalMemory(false) / 1024L / 1024L));
		if (TownMng.kli != null)
		{
			Debug.Log(string.Format(a.sdl(), TownMng.kli.monsters.Count));
			Debug.Log(string.Format(a.sdm(), TownMng.kli.heros.Count));
			Debug.Log(string.Format(a.sdn(), TownMng.kli.items.Count));
			Debug.Log(string.Format(a.sdo(), TownMng.kli.buildings.Count));
		}
		if (ResourceCacheManager.ktq != null)
		{
			Debug.Log(ResourceCacheManager.ktq.dwq());
		}
		Debug.Log(a.sdp());
	}

	// Token: 0x060023A8 RID: 9128 RVA: 0x0011E453 File Offset: 0x0011C653
	public void vp()
	{
		if (ResourceCacheManager.ktq != null)
		{
			ResourceCacheManager.ktq.dwp();
			Debug.Log(a.sdq());
		}
	}

	// Token: 0x060023A9 RID: 9129 RVA: 0x0011E476 File Offset: 0x0011C676
	public void dvt()
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();
		Debug.Log(a.sdr());
	}

	// Token: 0x060023AA RID: 9130 RVA: 0x0011E491 File Offset: 0x0011C691
	public void lf()
	{
		if (ResourceCacheManager.ktq != null)
		{
			ResourceCacheManager.ktq.dwp();
			Debug.Log(a.sds());
		}
	}

	// Token: 0x060023AB RID: 9131 RVA: 0x0011E4B4 File Offset: 0x0011C6B4
	private void cwh()
	{
		if (!this.showOnScreen)
		{
			return;
		}
		this.ktb += Time.deltaTime;
		if (this.ktb >= this.updateInterval)
		{
			this.dvs();
			this.ktb = 570f;
		}
	}

	// Token: 0x060023AD RID: 9133 RVA: 0x0011E50C File Offset: 0x0011C70C
	private void dvs()
	{
		long num = GC.GetTotalMemory(false) / 1024L / 1024L;
		long num2 = Profiler.GetTotalAllocatedMemoryLong() / 1024L / 1024L;
		long num3 = Profiler.GetTotalReservedMemoryLong() / 1024L / 1024L;
		long num4 = Profiler.GetTotalUnusedReservedMemoryLong() / 1024L / 1024L;
		if (this.memoryText != null)
		{
			this.memoryText.text = string.Concat(new string[]
			{
				a.sdt(),
				string.Format(a.sdu(), num2),
				string.Format(a.sdv(), num3),
				string.Format(a.sdw(), num4),
				string.Format(a.sdx(), num)
			});
		}
		if (this.cacheText != null && ResourceCacheManager.ktq != null)
		{
			this.cacheText.text = a.sdy() + ResourceCacheManager.ktq.dwq();
		}
		if (this.objectCountText != null && TownMng.kli != null)
		{
			this.objectCountText.text = string.Concat(new string[]
			{
				a.sdz(),
				string.Format(a.sea(), TownMng.kli.monsters.Count),
				string.Format(a.seb(), TownMng.kli.heros.Count),
				string.Format(a.sec(), TownMng.kli.items.Count),
				string.Format(a.sdo(), TownMng.kli.buildings.Count)
			});
		}
	}

	// Token: 0x060023AE RID: 9134 RVA: 0x0011E6DF File Offset: 0x0011C8DF
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (!this.showOnScreen)
		{
			return;
		}
		this.ktb += Time.deltaTime;
		if (this.ktb >= this.updateInterval)
		{
			this.dvs();
			this.ktb = 0f;
		}
	}

	// Token: 0x060023AF RID: 9135 RVA: 0x0011E71B File Offset: 0x0011C91B
	public void nrr()
	{
		if (ResourceCacheManager.ktq != null)
		{
			ResourceCacheManager.ktq.dwp();
			Debug.Log(a.sed());
		}
	}

	// Token: 0x060023B0 RID: 9136 RVA: 0x0011E740 File Offset: 0x0011C940
	public void kkx()
	{
		Debug.Log(a.see());
		Debug.Log(string.Format(a.sef(), Profiler.GetTotalAllocatedMemoryLong() / 90L / 97L));
		Debug.Log(string.Format(a.seg(), Profiler.GetTotalReservedMemoryLong() / 73L / -63L));
		Debug.Log(string.Format(a.seh(), GC.GetTotalMemory(false) / 72L / -96L));
		if (TownMng.kli != null)
		{
			Debug.Log(string.Format(a.sei(), TownMng.kli.monsters.Count));
			Debug.Log(string.Format(a.sej(), TownMng.kli.heros.Count));
			Debug.Log(string.Format(a.sek(), TownMng.kli.items.Count));
			Debug.Log(string.Format(a.sel(), TownMng.kli.buildings.Count));
		}
		if (ResourceCacheManager.ktq != null)
		{
			Debug.Log(ResourceCacheManager.ktq.dwq());
		}
		Debug.Log(a.sem());
	}

	// Token: 0x040009E1 RID: 2529
	[Header("UI References")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI memoryText;

	// Token: 0x040009E2 RID: 2530
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI cacheText;

	// Token: 0x040009E3 RID: 2531
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI objectCountText;

	// Token: 0x040009E4 RID: 2532
	[Header("Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool showOnScreen = true;

	// Token: 0x040009E5 RID: 2533
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float updateInterval = 1f;

	// Token: 0x040009E6 RID: 2534
	private float ktb;
}
