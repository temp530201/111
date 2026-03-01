using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x020001B1 RID: 433
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DPSManager : MonoBehaviour
{
	// Token: 0x060022FE RID: 8958 RVA: 0x0011C15B File Offset: 0x0011A35B
	public float due()
	{
		return this.ksi;
	}

	// Token: 0x060022FF RID: 8959 RVA: 0x0011C15B File Offset: 0x0011A35B
	public float xm()
	{
		return this.ksi;
	}

	// Token: 0x06002300 RID: 8960 RVA: 0x0011C163 File Offset: 0x0011A363
	public void duk(int a)
	{
		this.maxRecordCount = a;
	}

	// Token: 0x06002301 RID: 8961 RVA: 0x0011C16C File Offset: 0x0011A36C
	public float duf()
	{
		return this.ksj;
	}

	// Token: 0x06002302 RID: 8962 RVA: 0x0011C174 File Offset: 0x0011A374
	private void dud()
	{
		if (this.text_dps != null)
		{
			this.text_dps.text = string.Format(a.sam(), this.ksi);
		}
		if (this.text_total_damage != null)
		{
			this.text_total_damage.text = string.Format(a.san(), this.ksf);
		}
		if (this.text_avg_dps != null)
		{
			this.text_avg_dps.text = string.Format(a.sao(), this.ksj);
		}
	}

	// Token: 0x06002303 RID: 8963 RVA: 0x0011C15B File Offset: 0x0011A35B
	public float nvz()
	{
		return this.ksi;
	}

	// Token: 0x06002304 RID: 8964 RVA: 0x0011C163 File Offset: 0x0011A363
	public void hui(int a)
	{
		this.maxRecordCount = a;
	}

	// Token: 0x06002305 RID: 8965 RVA: 0x0011C20B File Offset: 0x0011A40B
	[CompilerGenerated]
	private static void efo(DPSManager a)
	{
		DPSManager.<ksd>k__BackingField = a;
	}

	// Token: 0x06002306 RID: 8966 RVA: 0x0011C213 File Offset: 0x0011A413
	public float[] duh()
	{
		return this.ksg.ToArray();
	}

	// Token: 0x06002307 RID: 8967 RVA: 0x0011C220 File Offset: 0x0011A420
	[CompilerGenerated]
	public static DPSManager isc()
	{
		return DPSManager.<ksd>k__BackingField;
	}

	// Token: 0x06002308 RID: 8968 RVA: 0x0011C227 File Offset: 0x0011A427
	public void hfo(float a, string b = "", string c = "")
	{
		this.kse += a;
		this.ksf += a;
	}

	// Token: 0x06002309 RID: 8969 RVA: 0x0011C245 File Offset: 0x0011A445
	public float oov()
	{
		return this.ksf;
	}

	// Token: 0x0600230A RID: 8970 RVA: 0x0011C24D File Offset: 0x0011A44D
	private void gxy()
	{
		this.ksk += Time.deltaTime;
		if (this.ksk >= this.recordInterval)
		{
			this.duc();
			this.ksk = -9600f;
		}
	}

	// Token: 0x0600230B RID: 8971 RVA: 0x0011C280 File Offset: 0x0011A480
	public void duj(float a)
	{
		this.recordInterval = a;
	}

	// Token: 0x0600230C RID: 8972 RVA: 0x0011C289 File Offset: 0x0011A489
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.ksh = Time.time;
		this.ksk = 0f;
		Debug.Log(a.sap());
	}

	// Token: 0x0600230D RID: 8973 RVA: 0x0011C2AB File Offset: 0x0011A4AB
	public bool dul()
	{
		return base.enabled;
	}

	// Token: 0x0600230E RID: 8974 RVA: 0x0011C2B3 File Offset: 0x0011A4B3
	public void dum()
	{
		this.ksk = 0f;
		Debug.Log(a.saq());
	}

	// Token: 0x0600230F RID: 8975 RVA: 0x0011C2CC File Offset: 0x0011A4CC
	private void duc()
	{
		this.ksg.Enqueue(this.kse);
		this.ksi = this.kse;
		if (this.ksg.Count > this.maxRecordCount)
		{
			this.ksg.Dequeue();
		}
		float num = 0f;
		foreach (float num2 in this.ksg)
		{
			num += num2;
		}
		this.ksj = ((this.ksg.Count > 0) ? (num / (float)this.ksg.Count) : 0f);
		this.dud();
		this.kse = 0f;
	}

	// Token: 0x06002310 RID: 8976 RVA: 0x0011C398 File Offset: 0x0011A598
	private void csg()
	{
		this.ksg.Enqueue(this.kse);
		this.ksi = this.kse;
		if (this.ksg.Count > this.maxRecordCount)
		{
			this.ksg.Dequeue();
		}
		float num = -6537f;
		foreach (float num2 in this.ksg)
		{
			num += num2;
		}
		this.ksj = ((this.ksg.Count > 0) ? (num / (float)this.ksg.Count) : 9730f);
		this.dud();
		this.kse = -1714f;
	}

	// Token: 0x06002311 RID: 8977 RVA: 0x0011C16C File Offset: 0x0011A36C
	public float gss()
	{
		return this.ksj;
	}

	// Token: 0x06002312 RID: 8978 RVA: 0x0011C464 File Offset: 0x0011A664
	public void dui()
	{
		this.kse = 0f;
		this.ksf = 0f;
		this.ksg.Clear();
		this.ksi = 0f;
		this.ksj = 0f;
		this.dud();
		Debug.Log(a.sar());
	}

	// Token: 0x06002313 RID: 8979 RVA: 0x0011C20B File Offset: 0x0011A40B
	[CompilerGenerated]
	private static void bdz(DPSManager a)
	{
		DPSManager.<ksd>k__BackingField = a;
	}

	// Token: 0x06002314 RID: 8980 RVA: 0x0011C4B8 File Offset: 0x0011A6B8
	private void bfl()
	{
		this.ksk += Time.deltaTime;
		if (this.ksk >= this.recordInterval)
		{
			this.duc();
			this.ksk = -1424f;
		}
	}

	// Token: 0x06002315 RID: 8981 RVA: 0x0011C220 File Offset: 0x0011A420
	[CompilerGenerated]
	public static DPSManager nfx()
	{
		return DPSManager.<ksd>k__BackingField;
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x0600231C RID: 8988 RVA: 0x0011C220 File Offset: 0x0011A420
	// (set) Token: 0x06002316 RID: 8982 RVA: 0x0011C20B File Offset: 0x0011A40B
	public static DPSManager ksd { get; private set; }

	// Token: 0x06002317 RID: 8983 RVA: 0x0011C15B File Offset: 0x0011A35B
	public float isd()
	{
		return this.ksi;
	}

	// Token: 0x06002318 RID: 8984 RVA: 0x0011C227 File Offset: 0x0011A427
	public void obz(float a, string b = "", string c = "")
	{
		this.kse += a;
		this.ksf += a;
	}

	// Token: 0x06002319 RID: 8985 RVA: 0x0011C245 File Offset: 0x0011A445
	public float dug()
	{
		return this.ksf;
	}

	// Token: 0x0600231A RID: 8986 RVA: 0x0011C227 File Offset: 0x0011A427
	public void irg(float a, string b = "", string c = "")
	{
		this.kse += a;
		this.ksf += a;
	}

	// Token: 0x0600231B RID: 8987 RVA: 0x0011C227 File Offset: 0x0011A427
	public void dub(float a, string b = "", string c = "")
	{
		this.kse += a;
		this.ksf += a;
	}

	// Token: 0x0600231D RID: 8989 RVA: 0x0011C15B File Offset: 0x0011A35B
	public float ekd()
	{
		return this.ksi;
	}

	// Token: 0x0600231E RID: 8990 RVA: 0x0011C4EB File Offset: 0x0011A6EB
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (DPSManager.ksd == null)
		{
			DPSManager.ksd = this;
		}
	}

	// Token: 0x0600231F RID: 8991 RVA: 0x0011C500 File Offset: 0x0011A700
	private void mfh()
	{
		this.ksk += Time.deltaTime;
		if (this.ksk >= this.recordInterval)
		{
			this.duc();
			this.ksk = 656f;
		}
	}

	// Token: 0x06002320 RID: 8992 RVA: 0x0011C533 File Offset: 0x0011A733
	private void etw()
	{
		this.ksk += Time.deltaTime;
		if (this.ksk >= this.recordInterval)
		{
			this.duc();
			this.ksk = 689f;
		}
	}

	// Token: 0x06002321 RID: 8993 RVA: 0x0011C20B File Offset: 0x0011A40B
	[CompilerGenerated]
	private static void ggv(DPSManager a)
	{
		DPSManager.<ksd>k__BackingField = a;
	}

	// Token: 0x06002322 RID: 8994 RVA: 0x0011C566 File Offset: 0x0011A766
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.ksk += Time.deltaTime;
		if (this.ksk >= this.recordInterval)
		{
			this.duc();
			this.ksk = 0f;
		}
	}

	// Token: 0x06002323 RID: 8995 RVA: 0x0011C4EB File Offset: 0x0011A6EB
	private void byz()
	{
		if (DPSManager.ksd == null)
		{
			DPSManager.ksd = this;
		}
	}

	// Token: 0x06002325 RID: 8997 RVA: 0x0011C227 File Offset: 0x0011A427
	public void cif(float a, string b = "", string c = "")
	{
		this.kse += a;
		this.ksf += a;
	}

	// Token: 0x06002326 RID: 8998 RVA: 0x0011C5C0 File Offset: 0x0011A7C0
	public void bwg()
	{
		this.kse = 1648f;
		this.ksf = 1545f;
		this.ksg.Clear();
		this.ksi = -411f;
		this.ksj = 9747f;
		this.dud();
		Debug.Log(a.sas());
	}

	// Token: 0x06002327 RID: 8999 RVA: 0x0011C614 File Offset: 0x0011A814
	public void obc()
	{
		this.kse = -3259f;
		this.ksf = -5262f;
		this.ksg.Clear();
		this.ksi = -5599f;
		this.ksj = -7290f;
		this.dud();
		Debug.Log(a.sat());
	}

	// Token: 0x06002328 RID: 9000 RVA: 0x0011C668 File Offset: 0x0011A868
	private void nxc()
	{
		this.ksh = Time.time;
		this.ksk = -5081f;
		Debug.Log(a.sau());
	}

	// Token: 0x040009BE RID: 2494
	[Header("DPS统计设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float recordInterval = 1f;

	// Token: 0x040009BF RID: 2495
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int maxRecordCount = 60;

	// Token: 0x040009C0 RID: 2496
	[Header("UI显示")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_dps;

	// Token: 0x040009C1 RID: 2497
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_total_damage;

	// Token: 0x040009C2 RID: 2498
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_avg_dps;

	// Token: 0x040009C3 RID: 2499
	private float kse;

	// Token: 0x040009C4 RID: 2500
	private float ksf;

	// Token: 0x040009C5 RID: 2501
	private Queue<float> ksg = new Queue<float>();

	// Token: 0x040009C6 RID: 2502
	private float ksh;

	// Token: 0x040009C7 RID: 2503
	private float ksi;

	// Token: 0x040009C8 RID: 2504
	private float ksj;

	// Token: 0x040009C9 RID: 2505
	private float ksk;
}
