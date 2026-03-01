using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000067 RID: 103
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class CharactersController : MonoBehaviour
{
	// Token: 0x06000603 RID: 1539 RVA: 0x00041635 File Offset: 0x0003F835
	public static CharactersController eqr()
	{
		if (CharactersController._instance == null)
		{
			CharactersController._instance = global::UnityEngine.Object.FindObjectOfType<CharactersController>();
		}
		return CharactersController._instance;
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x00041635 File Offset: 0x0003F835
	public static CharactersController ctv()
	{
		if (CharactersController._instance == null)
		{
			CharactersController._instance = global::UnityEngine.Object.FindObjectOfType<CharactersController>();
		}
		return CharactersController._instance;
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x00041666 File Offset: 0x0003F866
	public static void gdq(CharactersController a)
	{
		CharactersController._instance = a;
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x0004166E File Offset: 0x0003F86E
	public void ivo(string a)
	{
		global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load(a.cus()) as GameObject).GetComponent<HeroManager>().ble(a, false, false, a.cut());
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x00041696 File Offset: 0x0003F896
	public void nkn(string a)
	{
		global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load(a.cuu()) as GameObject).GetComponent<HeroManager>().ble(a, false, false, a.cuv());
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x000416BE File Offset: 0x0003F8BE
	public void beo(string a)
	{
		global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load(a.cuw()) as GameObject).GetComponent<HeroManager>().ble(a, false, false, a.biu());
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x0600060B RID: 1547 RVA: 0x00041635 File Offset: 0x0003F835
	// (set) Token: 0x0600060A RID: 1546 RVA: 0x00041666 File Offset: 0x0003F866
	public static CharactersController npv
	{
		get
		{
			if (CharactersController._instance == null)
			{
				CharactersController._instance = global::UnityEngine.Object.FindObjectOfType<CharactersController>();
			}
			return CharactersController._instance;
		}
		set
		{
			CharactersController._instance = value;
		}
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x00041666 File Offset: 0x0003F866
	public static void ell(CharactersController a)
	{
		CharactersController._instance = a;
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x000416E6 File Offset: 0x0003F8E6
	public void mgr(string a)
	{
		global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load(a.cux()) as GameObject).GetComponent<HeroManager>().ble(a, false, false, a.cuy());
	}

	// Token: 0x040001DA RID: 474
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static CharactersController _instance;

	// Token: 0x040001DB RID: 475
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> heros = new List<GameObject>();
}
