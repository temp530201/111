using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000069 RID: 105
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecisionMaker : MonoBehaviour
{
	// Token: 0x0600060F RID: 1551 RVA: 0x0004170E File Offset: 0x0003F90E
	public string xk(HeroUnit a)
	{
		return null;
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void kwz(HeroManager a)
	{
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x0004170E File Offset: 0x0003F90E
	public string bep(HeroUnit a)
	{
		return null;
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void lgf(HeroManager a)
	{
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x00041711 File Offset: 0x0003F911
	public GameObject fqh()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = new Vector3((float)global::UnityEngine.Random.Range(71, 82), -2618f, -2964f);
		gameObject.AddComponent<StrollingObject>();
		return gameObject;
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void beq(HeroManager a)
	{
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void mcb(HeroManager a)
	{
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x00041743 File Offset: 0x0003F943
	public GameObject gkk()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = new Vector3((float)global::UnityEngine.Random.Range(2, -40), -8884f, -1829f);
		gameObject.AddComponent<StrollingObject>();
		return gameObject;
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x00041774 File Offset: 0x0003F974
	public GameObject ber()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = new Vector3((float)global::UnityEngine.Random.Range(-10, 10), 0f, 0f);
		gameObject.AddComponent<StrollingObject>();
		return gameObject;
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x000417A6 File Offset: 0x0003F9A6
	public GameObject iai()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = new Vector3((float)global::UnityEngine.Random.Range(90, 44), -3155f, 8282f);
		gameObject.AddComponent<StrollingObject>();
		return gameObject;
	}
}
