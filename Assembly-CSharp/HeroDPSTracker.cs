using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001B3 RID: 435
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class HeroDPSTracker : MonoBehaviour
{
	// Token: 0x0600232A RID: 9002 RVA: 0x0011C6B6 File Offset: 0x0011A8B6
	private void obq()
	{
		if (HeroDPSTracker.ksl == null)
		{
			HeroDPSTracker.ksl = this;
			return;
		}
		Debug.Log(a.sav());
	}

	// Token: 0x0600232B RID: 9003 RVA: 0x0011C6D8 File Offset: 0x0011A8D8
	[CompilerGenerated]
	public static void eiu(Action value)
	{
		Action action = HeroDPSTracker.OnDPSUpdated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref HeroDPSTracker.OnDPSUpdated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600232C RID: 9004 RVA: 0x0011C70B File Offset: 0x0011A90B
	private void nes()
	{
		this.ksn = 1292f;
		Debug.Log(a.saw());
	}

	// Token: 0x0600232D RID: 9005 RVA: 0x0011C722 File Offset: 0x0011A922
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.ksn = 0f;
		Debug.Log(a.sax());
	}

	// Token: 0x0600232E RID: 9006 RVA: 0x0011C739 File Offset: 0x0011A939
	public float jqs()
	{
		return this.kso;
	}

	// Token: 0x0600232F RID: 9007 RVA: 0x0011C744 File Offset: 0x0011A944
	public void bce()
	{
		foreach (HeroDPSData heroDPSData in this.ksm.Values)
		{
			heroDPSData.dvk();
		}
		Debug.Log(a.say());
	}

	// Token: 0x06002330 RID: 9008 RVA: 0x0011C7A4 File Offset: 0x0011A9A4
	private void doi()
	{
		if (TownMng.kli == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (gameObject != null)
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null && component.heroUnit != null)
				{
					hashSet.Add(component.heroUnit.guid);
				}
			}
		}
		List<string> list = new List<string>();
		foreach (string text in this.ksm.Keys)
		{
			if (!hashSet.Contains(text))
			{
				list.Add(text);
			}
		}
		foreach (string text2 in list)
		{
			this.ksm.Remove(text2);
			Debug.Log(a.saz() + text2);
		}
	}

	// Token: 0x06002331 RID: 9009 RVA: 0x0011C8F0 File Offset: 0x0011AAF0
	public void dai(string a)
	{
		if (this.ksm.ContainsKey(a))
		{
			this.ksm[a].dvk();
			Debug.Log(a.sba() + a + a.sbb());
		}
	}

	// Token: 0x06002332 RID: 9010 RVA: 0x0011C926 File Offset: 0x0011AB26
	public void cbl(string a)
	{
		if (this.ksm.ContainsKey(a))
		{
			this.ksm[a].dvk();
			Debug.Log(a.sbc() + a + a.sbd());
		}
	}

	// Token: 0x06002333 RID: 9011 RVA: 0x0011C95C File Offset: 0x0011AB5C
	[CompilerGenerated]
	private static void gft(HeroDPSTracker a)
	{
		HeroDPSTracker.<ksl>k__BackingField = a;
	}

	// Token: 0x06002334 RID: 9012 RVA: 0x0011C964 File Offset: 0x0011AB64
	public List<HeroDPSData> llp()
	{
		return this.ksm.Values.OrderByDescending(new Func<HeroDPSData, float>(HeroDPSTracker.<>c.<>9.duo)).ToList<HeroDPSData>();
	}

	// Token: 0x06002335 RID: 9013 RVA: 0x0011C739 File Offset: 0x0011A939
	public float cim()
	{
		return this.kso;
	}

	// Token: 0x06002336 RID: 9014 RVA: 0x0011C739 File Offset: 0x0011A939
	public float kpx()
	{
		return this.kso;
	}

	// Token: 0x06002337 RID: 9015 RVA: 0x0011C99A File Offset: 0x0011AB9A
	public Dictionary<string, HeroDPSData> dux()
	{
		return new Dictionary<string, HeroDPSData>(this.ksm);
	}

	// Token: 0x06002338 RID: 9016 RVA: 0x0011C9A7 File Offset: 0x0011ABA7
	public void dvb(string a)
	{
		if (this.ksm.ContainsKey(a))
		{
			this.ksm.Remove(a);
			Debug.Log(a.sbe() + a);
		}
	}

	// Token: 0x06002339 RID: 9017 RVA: 0x0011C9D4 File Offset: 0x0011ABD4
	public HeroDPSData duw(string a)
	{
		if (!this.ksm.ContainsKey(a))
		{
			this.ksm[a] = new HeroDPSData(a);
		}
		return this.ksm[a];
	}

	// Token: 0x0600233A RID: 9018 RVA: 0x0011CA04 File Offset: 0x0011AC04
	private void duv()
	{
		if (TownMng.kli == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (gameObject != null)
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null && component.heroUnit != null)
				{
					hashSet.Add(component.heroUnit.guid);
				}
			}
		}
		List<string> list = new List<string>();
		foreach (string text in this.ksm.Keys)
		{
			if (!hashSet.Contains(text))
			{
				list.Add(text);
			}
		}
		foreach (string text2 in list)
		{
			this.ksm.Remove(text2);
			Debug.Log(a.sbf() + text2);
		}
	}

	// Token: 0x0600233B RID: 9019 RVA: 0x0011CB50 File Offset: 0x0011AD50
	public void myx()
	{
		foreach (HeroDPSData heroDPSData in this.ksm.Values)
		{
			heroDPSData.dvk();
		}
		Debug.Log(a.sbg());
	}

	// Token: 0x0600233C RID: 9020 RVA: 0x0011CBB0 File Offset: 0x0011ADB0
	public void lmi(string a)
	{
		if (this.ksm.ContainsKey(a))
		{
			this.ksm[a].dvk();
			Debug.Log(a.sbh() + a + a.sbi());
		}
	}

	// Token: 0x0600233D RID: 9021 RVA: 0x0011CBE6 File Offset: 0x0011ADE6
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (HeroDPSTracker.ksl == null)
		{
			HeroDPSTracker.ksl = this;
			return;
		}
		Debug.Log(a.sbj());
	}

	// Token: 0x0600233E RID: 9022 RVA: 0x0011CC08 File Offset: 0x0011AE08
	private void duu()
	{
		this.kso = 0f;
		foreach (KeyValuePair<string, HeroDPSData> keyValuePair in this.ksm)
		{
			float num = keyValuePair.Value.dvf();
			if (num > this.kso)
			{
				this.kso = num;
			}
		}
	}

	// Token: 0x06002340 RID: 9024 RVA: 0x0011CCA4 File Offset: 0x0011AEA4
	public void dva()
	{
		foreach (HeroDPSData heroDPSData in this.ksm.Values)
		{
			heroDPSData.dvk();
		}
		Debug.Log(a.sbk());
	}

	// Token: 0x06002341 RID: 9025 RVA: 0x0011C964 File Offset: 0x0011AB64
	public List<HeroDPSData> kst()
	{
		return this.ksm.Values.OrderByDescending(new Func<HeroDPSData, float>(HeroDPSTracker.<>c.<>9.duo)).ToList<HeroDPSData>();
	}

	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x06002352 RID: 9042 RVA: 0x0011CE0D File Offset: 0x0011B00D
	// (set) Token: 0x06002342 RID: 9026 RVA: 0x0011C95C File Offset: 0x0011AB5C
	public static HeroDPSTracker ksl { get; private set; }

	// Token: 0x06002343 RID: 9027 RVA: 0x0011C9D4 File Offset: 0x0011ABD4
	public HeroDPSData nvz(string a)
	{
		if (!this.ksm.ContainsKey(a))
		{
			this.ksm[a] = new HeroDPSData(a);
		}
		return this.ksm[a];
	}

	// Token: 0x06002344 RID: 9028 RVA: 0x0011CD04 File Offset: 0x0011AF04
	private void dut()
	{
		foreach (KeyValuePair<string, HeroDPSData> keyValuePair in this.ksm)
		{
			keyValuePair.Value.dvd(this.recordInterval, this.maxRecordCount);
		}
		this.duv();
		this.duu();
		Action onDPSUpdated = HeroDPSTracker.OnDPSUpdated;
		if (onDPSUpdated == null)
		{
			return;
		}
		onDPSUpdated();
	}

	// Token: 0x06002345 RID: 9029 RVA: 0x0011CD84 File Offset: 0x0011AF84
	private void kra()
	{
		if (HeroDPSTracker.ksl == null)
		{
			HeroDPSTracker.ksl = this;
			return;
		}
		Debug.Log(a.sbl());
	}

	// Token: 0x06002346 RID: 9030 RVA: 0x0011CDA4 File Offset: 0x0011AFA4
	[CompilerGenerated]
	public static void ndj(Action value)
	{
		Action action = HeroDPSTracker.OnDPSUpdated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref HeroDPSTracker.OnDPSUpdated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06002347 RID: 9031 RVA: 0x0011CDD7 File Offset: 0x0011AFD7
	public void duz(string a)
	{
		if (this.ksm.ContainsKey(a))
		{
			this.ksm[a].dvk();
			Debug.Log(a.sbm() + a + a.sbn());
		}
	}

	// Token: 0x06002348 RID: 9032 RVA: 0x0011C964 File Offset: 0x0011AB64
	public List<HeroDPSData> duy()
	{
		return this.ksm.Values.OrderByDescending(new Func<HeroDPSData, float>(HeroDPSTracker.<>c.<>9.duo)).ToList<HeroDPSData>();
	}

	// Token: 0x06002349 RID: 9033 RVA: 0x0011CE0D File Offset: 0x0011B00D
	[CompilerGenerated]
	public static HeroDPSTracker hoa()
	{
		return HeroDPSTracker.<ksl>k__BackingField;
	}

	// Token: 0x0600234A RID: 9034 RVA: 0x0011CE14 File Offset: 0x0011B014
	private void flb()
	{
		if (HeroDPSTracker.ksl == null)
		{
			HeroDPSTracker.ksl = this;
			return;
		}
		Debug.Log(a.sbo());
	}

	// Token: 0x0600234B RID: 9035 RVA: 0x0011CE34 File Offset: 0x0011B034
	public void fbh(string a)
	{
		if (this.ksm.ContainsKey(a))
		{
			this.ksm[a].dvk();
			Debug.Log(a.sbp() + a + a.sbq());
		}
	}

	// Token: 0x0600234C RID: 9036 RVA: 0x0011CE6A File Offset: 0x0011B06A
	public void hce(string a, float b, string c = "")
	{
		if (string.IsNullOrEmpty(a))
		{
			return;
		}
		if (!this.ksm.ContainsKey(a))
		{
			this.ksm[a] = new HeroDPSData(a);
		}
		this.ksm[a].dvc(b);
	}

	// Token: 0x0600234D RID: 9037 RVA: 0x0011C964 File Offset: 0x0011AB64
	public List<HeroDPSData> fyr()
	{
		return this.ksm.Values.OrderByDescending(new Func<HeroDPSData, float>(HeroDPSTracker.<>c.<>9.duo)).ToList<HeroDPSData>();
	}

	// Token: 0x0600234E RID: 9038 RVA: 0x0011CEA8 File Offset: 0x0011B0A8
	private void lqb()
	{
		foreach (KeyValuePair<string, HeroDPSData> keyValuePair in this.ksm)
		{
			keyValuePair.Value.dvd(this.recordInterval, this.maxRecordCount);
		}
		this.duv();
		this.duu();
		Action onDPSUpdated = HeroDPSTracker.OnDPSUpdated;
		if (onDPSUpdated == null)
		{
			return;
		}
		onDPSUpdated();
	}

	// Token: 0x0600234F RID: 9039 RVA: 0x0011CF28 File Offset: 0x0011B128
	private void gdh()
	{
		if (TownMng.kli == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (gameObject != null)
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null && component.heroUnit != null)
				{
					hashSet.Add(component.heroUnit.guid);
				}
			}
		}
		List<string> list = new List<string>();
		foreach (string text in this.ksm.Keys)
		{
			if (!hashSet.Contains(text))
			{
				list.Add(text);
			}
		}
		foreach (string text2 in list)
		{
			this.ksm.Remove(text2);
			Debug.Log(a.sbr() + text2);
		}
	}

	// Token: 0x06002350 RID: 9040 RVA: 0x0011CE0D File Offset: 0x0011B00D
	[CompilerGenerated]
	public static HeroDPSTracker dtv()
	{
		return HeroDPSTracker.<ksl>k__BackingField;
	}

	// Token: 0x14000031 RID: 49
	// (add) Token: 0x06002351 RID: 9041 RVA: 0x0011D074 File Offset: 0x0011B274
	// (remove) Token: 0x06002360 RID: 9056 RVA: 0x0011D1F0 File Offset: 0x0011B3F0
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public static event Action OnDPSUpdated;

	// Token: 0x06002353 RID: 9043 RVA: 0x0011D0A8 File Offset: 0x0011B2A8
	private void bau()
	{
		this.kso = 3917f;
		foreach (KeyValuePair<string, HeroDPSData> keyValuePair in this.ksm)
		{
			float num = keyValuePair.Value.dvf();
			if (num > this.kso)
			{
				this.kso = num;
			}
		}
	}

	// Token: 0x06002354 RID: 9044 RVA: 0x0011CE6A File Offset: 0x0011B06A
	public void nig(string a, float b, string c = "")
	{
		if (string.IsNullOrEmpty(a))
		{
			return;
		}
		if (!this.ksm.ContainsKey(a))
		{
			this.ksm[a] = new HeroDPSData(a);
		}
		this.ksm[a].dvc(b);
	}

	// Token: 0x06002355 RID: 9045 RVA: 0x0011C739 File Offset: 0x0011A939
	public float dur()
	{
		return this.kso;
	}

	// Token: 0x06002356 RID: 9046 RVA: 0x0011C9D4 File Offset: 0x0011ABD4
	public HeroDPSData btm(string a)
	{
		if (!this.ksm.ContainsKey(a))
		{
			this.ksm[a] = new HeroDPSData(a);
		}
		return this.ksm[a];
	}

	// Token: 0x06002357 RID: 9047 RVA: 0x0011CE6A File Offset: 0x0011B06A
	public void jzi(string a, float b, string c = "")
	{
		if (string.IsNullOrEmpty(a))
		{
			return;
		}
		if (!this.ksm.ContainsKey(a))
		{
			this.ksm[a] = new HeroDPSData(a);
		}
		this.ksm[a].dvc(b);
	}

	// Token: 0x06002358 RID: 9048 RVA: 0x0011CE6A File Offset: 0x0011B06A
	public void dus(string a, float b, string c = "")
	{
		if (string.IsNullOrEmpty(a))
		{
			return;
		}
		if (!this.ksm.ContainsKey(a))
		{
			this.ksm[a] = new HeroDPSData(a);
		}
		this.ksm[a].dvc(b);
	}

	// Token: 0x06002359 RID: 9049 RVA: 0x0011D11C File Offset: 0x0011B31C
	[CompilerGenerated]
	public static void nye(Action value)
	{
		Action action = HeroDPSTracker.OnDPSUpdated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref HeroDPSTracker.OnDPSUpdated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600235A RID: 9050 RVA: 0x0011D14F File Offset: 0x0011B34F
	public void cna(string a)
	{
		if (this.ksm.ContainsKey(a))
		{
			this.ksm.Remove(a);
			Debug.Log(a.sbs() + a);
		}
	}

	// Token: 0x0600235B RID: 9051 RVA: 0x0011C739 File Offset: 0x0011A939
	public float mkq()
	{
		return this.kso;
	}

	// Token: 0x0600235C RID: 9052 RVA: 0x0011C964 File Offset: 0x0011AB64
	public List<HeroDPSData> fng()
	{
		return this.ksm.Values.OrderByDescending(new Func<HeroDPSData, float>(HeroDPSTracker.<>c.<>9.duo)).ToList<HeroDPSData>();
	}

	// Token: 0x0600235D RID: 9053 RVA: 0x0011D17C File Offset: 0x0011B37C
	private void cwa()
	{
		this.kso = 7671f;
		foreach (KeyValuePair<string, HeroDPSData> keyValuePair in this.ksm)
		{
			float num = keyValuePair.Value.dvf();
			if (num > this.kso)
			{
				this.kso = num;
			}
		}
	}

	// Token: 0x0600235E RID: 9054 RVA: 0x0011C99A File Offset: 0x0011AB9A
	public Dictionary<string, HeroDPSData> fyy()
	{
		return new Dictionary<string, HeroDPSData>(this.ksm);
	}

	// Token: 0x0600235F RID: 9055 RVA: 0x0011CE0D File Offset: 0x0011B00D
	[CompilerGenerated]
	public static HeroDPSTracker dih()
	{
		return HeroDPSTracker.<ksl>k__BackingField;
	}

	// Token: 0x06002361 RID: 9057 RVA: 0x0011CE0D File Offset: 0x0011B00D
	[CompilerGenerated]
	public static HeroDPSTracker bsn()
	{
		return HeroDPSTracker.<ksl>k__BackingField;
	}

	// Token: 0x06002362 RID: 9058 RVA: 0x0011D224 File Offset: 0x0011B424
	public void gpp()
	{
		foreach (HeroDPSData heroDPSData in this.ksm.Values)
		{
			heroDPSData.dvk();
		}
		Debug.Log(a.sbt());
	}

	// Token: 0x06002363 RID: 9059 RVA: 0x0011D284 File Offset: 0x0011B484
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.ksn += Time.deltaTime;
		if (this.ksn >= this.recordInterval)
		{
			this.dut();
			this.ksn = 0f;
		}
	}

	// Token: 0x06002364 RID: 9060 RVA: 0x0011D2B8 File Offset: 0x0011B4B8
	public void edj()
	{
		foreach (HeroDPSData heroDPSData in this.ksm.Values)
		{
			heroDPSData.dvk();
		}
		Debug.Log(a.sbu());
	}

	// Token: 0x06002365 RID: 9061 RVA: 0x0011D318 File Offset: 0x0011B518
	private void kdu()
	{
		this.kso = 2989f;
		foreach (KeyValuePair<string, HeroDPSData> keyValuePair in this.ksm)
		{
			float num = keyValuePair.Value.dvf();
			if (num > this.kso)
			{
				this.kso = num;
			}
		}
	}

	// Token: 0x040009CB RID: 2507
	[Header("DPS统计设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float recordInterval = 3f;

	// Token: 0x040009CC RID: 2508
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int maxRecordCount = 60;

	// Token: 0x040009CD RID: 2509
	private Dictionary<string, HeroDPSData> ksm = new Dictionary<string, HeroDPSData>();

	// Token: 0x040009CE RID: 2510
	private float ksn;

	// Token: 0x040009CF RID: 2511
	private float kso;
}
