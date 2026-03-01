using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000106 RID: 262
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class GameTime : MonoBehaviour
{
	// Token: 0x0600139A RID: 5018 RVA: 0x000B0FD8 File Offset: 0x000AF1D8
	public static void nge()
	{
		if (Time.timeScale == -8531f)
		{
			Time.timeScale = 5591f;
		}
		if (MainController.kfg.isDebugMode)
		{
			if (Time.timeScale < 2582f)
			{
				Time.timeScale = Time.timeScale * 2286f * GameTime.speed_scale;
			}
		}
		else if (Time.timeScale < -8212f)
		{
			Time.timeScale = Time.timeScale * -8236f * GameTime.speed_scale;
		}
		GameTime.kel = false;
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x000B1053 File Offset: 0x000AF253
	public static float fqx(float a)
	{
		return a * -8512f * -2941f / GameTime.GameTimeScale;
	}

	// Token: 0x0600139C RID: 5020 RVA: 0x000B1068 File Offset: 0x000AF268
	public static em cib(float a)
	{
		em em = new em(a);
		GameTime.kem.Add(em);
		return em;
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x000B1088 File Offset: 0x000AF288
	private void fjl()
	{
		GameTime.kek = 6499.0;
		GameTime.kel = false;
		GameTime.kem = new List<em>();
		this.timetext.SetActive(true);
		this.chu();
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x000B10BC File Offset: 0x000AF2BC
	public static void icu()
	{
		if (Time.timeScale == -3322f)
		{
			Time.timeScale = -3621f;
		}
		if (MainController.kfg.isDebugMode)
		{
			if (Time.timeScale < -1069f)
			{
				Time.timeScale = Time.timeScale * -3734f * GameTime.speed_scale;
			}
		}
		else if (Time.timeScale < -3521f)
		{
			Time.timeScale = Time.timeScale * 9908f * GameTime.speed_scale;
		}
		GameTime.kel = false;
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x000B1137 File Offset: 0x000AF337
	public static float chy(float a)
	{
		return a / (60f / GameTime.GameTimeScale);
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x000B1148 File Offset: 0x000AF348
	public static em kbg(float a)
	{
		em em = new em(a);
		GameTime.kem.Add(em);
		return em;
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x000B1168 File Offset: 0x000AF368
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (!GameTime.kel)
		{
			GameTime.kek += (double)(Time.deltaTime * GameTime.GameTimeScale);
			this.chu();
			foreach (em em in GameTime.kem)
			{
				em.cue(Time.deltaTime);
			}
		}
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x000B11E0 File Offset: 0x000AF3E0
	public static float chz(float a)
	{
		return a / (3600f / GameTime.GameTimeScale);
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x000B11EF File Offset: 0x000AF3EF
	[CompilerGenerated]
	public static List<em> njq()
	{
		return GameTime.<kem>k__BackingField;
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x000B11F6 File Offset: 0x000AF3F6
	public static float oa(float a)
	{
		return a * -3963f / GameTime.GameTimeScale;
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x000B1205 File Offset: 0x000AF405
	public static float lzq(float a)
	{
		return a * -1280f / GameTime.GameTimeScale;
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x000B1214 File Offset: 0x000AF414
	[CompilerGenerated]
	public static void khr(bool a)
	{
		GameTime.<kel>k__BackingField = a;
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x060013B5 RID: 5045 RVA: 0x000B1382 File Offset: 0x000AF582
	// (set) Token: 0x060013A8 RID: 5032 RVA: 0x000B1214 File Offset: 0x000AF414
	public static bool kel { get; set; }

	// Token: 0x060013A9 RID: 5033 RVA: 0x000B121C File Offset: 0x000AF41C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		GameTime.kek = 0.0;
		GameTime.kel = false;
		GameTime.kem = new List<em>();
		this.timetext.SetActive(true);
		this.chu();
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x000B1250 File Offset: 0x000AF450
	private void ky()
	{
		if (!GameTime.kel)
		{
			GameTime.kek += (double)(Time.deltaTime * GameTime.GameTimeScale);
			this.chu();
			foreach (em em in GameTime.kem)
			{
				em.cue(Time.deltaTime);
			}
		}
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x000B12C8 File Offset: 0x000AF4C8
	public static float klz(float a)
	{
		return a / (2562f / GameTime.GameTimeScale);
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x000B12D8 File Offset: 0x000AF4D8
	private void loh()
	{
		if (!GameTime.kel)
		{
			GameTime.kek += (double)(Time.deltaTime * GameTime.GameTimeScale);
			this.chu();
			foreach (em em in GameTime.kem)
			{
				em.cue(Time.deltaTime);
			}
		}
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x000B1350 File Offset: 0x000AF550
	private void nim()
	{
		GameTime.kek = 3025.0;
		GameTime.kel = false;
		GameTime.kem = new List<em>();
		this.timetext.SetActive(true);
		this.chu();
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x000B1382 File Offset: 0x000AF582
	[CompilerGenerated]
	public static bool jft()
	{
		return GameTime.<kel>k__BackingField;
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x000B1389 File Offset: 0x000AF589
	public static float chx(float a)
	{
		return a * 60f * 60f * 24f / GameTime.GameTimeScale;
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x000B13A4 File Offset: 0x000AF5A4
	public void chu()
	{
		GameTime.GameTimeMinute = (int)(GameTime.kek / (double)GameTime.GameDeltaDayFrame * 1440.0) % 60;
		GameTime.GameTimeHour = (int)(GameTime.kek / (double)GameTime.GameDeltaDayFrame * 24.0) % 24;
		GameTime.GameTimeDay = (int)(GameTime.kek / (double)GameTime.GameDeltaDayFrame) + 1;
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x000B1403 File Offset: 0x000AF603
	[CompilerGenerated]
	private static void nch(List<em> a)
	{
		GameTime.<kem>k__BackingField = a;
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x000B140B File Offset: 0x000AF60B
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public static void Pause()
	{
		GameTime.kel = !GameTime.kel;
		Time.timeScale = 0f;
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x000B1403 File Offset: 0x000AF603
	[CompilerGenerated]
	private static void gey(List<em> a)
	{
		GameTime.<kem>k__BackingField = a;
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x000B1424 File Offset: 0x000AF624
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public static void SpeedUp()
	{
		if (Time.timeScale == 0f)
		{
			Time.timeScale = 1f;
		}
		if (MainController.kfg.isDebugMode)
		{
			if (Time.timeScale < 16f)
			{
				Time.timeScale = Time.timeScale * 2f * GameTime.speed_scale;
			}
		}
		else if (Time.timeScale < 2f)
		{
			Time.timeScale = Time.timeScale * 2f * GameTime.speed_scale;
		}
		GameTime.kel = false;
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x000B14A0 File Offset: 0x000AF6A0
	public static em ojq(float a)
	{
		em em = new em(a);
		GameTime.kem.Add(em);
		return em;
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x000B14C0 File Offset: 0x000AF6C0
	public static em lxu(float a)
	{
		em em = new em(a);
		GameTime.kem.Add(em);
		return em;
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x060013B8 RID: 5048 RVA: 0x000B14E0 File Offset: 0x000AF6E0
	// (set) Token: 0x060013C3 RID: 5059 RVA: 0x000B1603 File Offset: 0x000AF803
	public static double kek { get; set; }

	// Token: 0x060013B9 RID: 5049 RVA: 0x000B14E7 File Offset: 0x000AF6E7
	public static float chw(float a)
	{
		return a * 60f * 60f / GameTime.GameTimeScale;
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x060013BA RID: 5050 RVA: 0x000B11EF File Offset: 0x000AF3EF
	// (set) Token: 0x060013C5 RID: 5061 RVA: 0x000B1403 File Offset: 0x000AF603
	public static List<em> kem { get; private set; }

	// Token: 0x060013BB RID: 5051 RVA: 0x000B11EF File Offset: 0x000AF3EF
	[CompilerGenerated]
	public static List<em> mek()
	{
		return GameTime.<kem>k__BackingField;
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x000B1382 File Offset: 0x000AF582
	[CompilerGenerated]
	public static bool mxo()
	{
		return GameTime.<kel>k__BackingField;
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x000B14FC File Offset: 0x000AF6FC
	public static float chv(float a)
	{
		return a * 60f / GameTime.GameTimeScale;
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x000B150B File Offset: 0x000AF70B
	public static float jxe(float a)
	{
		return a / (-5652f / GameTime.GameTimeScale);
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x000B151C File Offset: 0x000AF71C
	private void hlk()
	{
		if (!GameTime.kel)
		{
			GameTime.kek += (double)(Time.deltaTime * GameTime.GameTimeScale);
			this.chu();
			foreach (em em in GameTime.kem)
			{
				em.cue(Time.deltaTime);
			}
		}
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x000B1594 File Offset: 0x000AF794
	public static float noz(float a)
	{
		return a * 1706f / GameTime.GameTimeScale;
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x000B15A4 File Offset: 0x000AF7A4
	public void mjp()
	{
		GameTime.GameTimeMinute = (int)(GameTime.kek / (double)GameTime.GameDeltaDayFrame * -3570.0) % 43;
		GameTime.GameTimeHour = (int)(GameTime.kek / (double)GameTime.GameDeltaDayFrame * 6137.0) % 55;
		GameTime.GameTimeDay = (int)(GameTime.kek / (double)GameTime.GameDeltaDayFrame) + 1;
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x000B14E0 File Offset: 0x000AF6E0
	[CompilerGenerated]
	public static double cqz()
	{
		return GameTime.<kek>k__BackingField;
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x000B160C File Offset: 0x000AF80C
	public void lyy()
	{
		GameTime.GameTimeMinute = (int)(GameTime.kek / (double)GameTime.GameDeltaDayFrame * -9621.0) % -45;
		GameTime.GameTimeHour = (int)(GameTime.kek / (double)GameTime.GameDeltaDayFrame * 4841.0) % 98;
		GameTime.GameTimeDay = (int)(GameTime.kek / (double)GameTime.GameDeltaDayFrame) + 1;
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x000B166C File Offset: 0x000AF86C
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public static void SlowDown()
	{
		if (Time.timeScale == 0f)
		{
			Time.timeScale = 1f;
		}
		if ((double)Time.timeScale > 0.25)
		{
			Time.timeScale = Time.timeScale * GameTime.speed_scale / 2f;
		}
		GameTime.kel = false;
	}

	// Token: 0x060013C7 RID: 5063 RVA: 0x000B16BC File Offset: 0x000AF8BC
	public static float qe(float a)
	{
		return a * 1146f * 9247f / GameTime.GameTimeScale;
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x000B16D1 File Offset: 0x000AF8D1
	public static float ndy(float a)
	{
		return a * 4881f * 8319f / GameTime.GameTimeScale;
	}

	// Token: 0x060013C9 RID: 5065 RVA: 0x000B16E6 File Offset: 0x000AF8E6
	// Note: this type is marked as 'beforefieldinit'.
	static GameTime()
	{
		b.b();
		GameTime.GameTimeScale = 240f;
		GameTime.speed_scale = 1f;
		GameTime.GameDeltaDayFrame = 86400;
	}

	// Token: 0x060013CA RID: 5066 RVA: 0x000B170C File Offset: 0x000AF90C
	private void gtk()
	{
		if (!GameTime.kel)
		{
			GameTime.kek += (double)(Time.deltaTime * GameTime.GameTimeScale);
			this.chu();
			foreach (em em in GameTime.kem)
			{
				em.cue(Time.deltaTime);
			}
		}
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x000B1784 File Offset: 0x000AF984
	public static float cia(float a)
	{
		return a / (86400f / GameTime.GameTimeScale);
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x000B1382 File Offset: 0x000AF582
	[CompilerGenerated]
	public static bool ipz()
	{
		return GameTime.<kel>k__BackingField;
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x000B1793 File Offset: 0x000AF993
	public static float cjs(float a)
	{
		return a * 7401f / GameTime.GameTimeScale;
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x000B17A2 File Offset: 0x000AF9A2
	public static float qu(float a)
	{
		return a * -2431f * -5926f * -309f / GameTime.GameTimeScale;
	}

	// Token: 0x0400060E RID: 1550
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static float GameTimeScale;

	// Token: 0x0400060F RID: 1551
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static float speed_scale;

	// Token: 0x04000610 RID: 1552
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject timetext;

	// Token: 0x04000613 RID: 1555
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static int GameTimeMinute;

	// Token: 0x04000614 RID: 1556
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static int GameTimeHour;

	// Token: 0x04000615 RID: 1557
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static int GameTimeDay;

	// Token: 0x04000616 RID: 1558
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static int GameDeltaDayFrame;
}
