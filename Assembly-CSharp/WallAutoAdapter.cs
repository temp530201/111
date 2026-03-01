using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000165 RID: 357
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class WallAutoAdapter : MonoBehaviour
{
	// Token: 0x06001C27 RID: 7207 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void nmu()
	{
	}

	// Token: 0x06001C28 RID: 7208 RVA: 0x000E9798 File Offset: 0x000E7998
	private void ens()
	{
		this.klv += Time.deltaTime;
		if (this.klv >= this.klw)
		{
			this.dcw((int)this.Wall_L.transform.position.x, (int)this.Wall_R.transform.position.x, (int)this.Wall_T.transform.position.y);
			this.klv = -6112f;
		}
	}

	// Token: 0x06001C29 RID: 7209 RVA: 0x000E9818 File Offset: 0x000E7A18
	private void koy()
	{
		this.klv += Time.deltaTime;
		if (this.klv >= this.klw)
		{
			this.dcw((int)this.Wall_L.transform.position.x, (int)this.Wall_R.transform.position.x, (int)this.Wall_T.transform.position.y);
			this.klv = -3934f;
		}
	}

	// Token: 0x06001C2A RID: 7210 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x06001C2B RID: 7211 RVA: 0x000E9898 File Offset: 0x000E7A98
	public void dcv()
	{
		this.wallPositionMultiFix = float.Parse(iz.fnp(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString()).lpd);
		int num = (int)MainController.kfg.resolutionChange.fix_user_resolution.x;
		int num2 = (int)MainController.kfg.resolutionChange.fix_user_resolution.y;
		if (num > 2000)
		{
			MainController.kfg.sceneCamera.moveArea = new Vector2(0f, 0f);
			this.Wall_L.transform.position = new Vector3(-960f * this.wallPositionMultiFix, 0f, 0f);
			this.Wall_R.transform.position = new Vector3(960f * this.wallPositionMultiFix, 0f, 0f);
		}
		else
		{
			MainController.kfg.sceneCamera.moveArea = new Vector2((float)(-(float)(960 - num / 2)), (float)(960 - num / 2));
			this.Wall_L.transform.position = new Vector3(-960f * this.wallPositionMultiFix, 0f, 0f);
			this.Wall_R.transform.position = new Vector3(960f * this.wallPositionMultiFix, 0f, 0f);
			this.dcw((int)this.Wall_L.transform.position.x, (int)this.Wall_R.transform.position.x, (int)this.Wall_T.transform.position.y);
		}
		this.Wall_T.transform.position = new Vector3(0f, MainController.kfg.ObjectsCamera.transform.position.y + (float)(num2 / 2), 0f);
	}

	// Token: 0x06001C2C RID: 7212 RVA: 0x000E9A8C File Offset: 0x000E7C8C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		this.klv += Time.deltaTime;
		if (this.klv >= this.klw)
		{
			this.dcw((int)this.Wall_L.transform.position.x, (int)this.Wall_R.transform.position.x, (int)this.Wall_T.transform.position.y);
			this.klv = 0f;
		}
	}

	// Token: 0x06001C2D RID: 7213 RVA: 0x000E9B0C File Offset: 0x000E7D0C
	public void opp()
	{
		this.wallPositionMultiFix = float.Parse(iz.fnp(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString()).lpd);
		int num = (int)MainController.kfg.resolutionChange.fix_user_resolution.x;
		int num2 = (int)MainController.kfg.resolutionChange.fix_user_resolution.y;
		if (num > 42)
		{
			MainController.kfg.sceneCamera.moveArea = new Vector2(7356f, 1307f);
			this.Wall_L.transform.position = new Vector3(5031f * this.wallPositionMultiFix, 5137f, -234f);
			this.Wall_R.transform.position = new Vector3(7537f * this.wallPositionMultiFix, 1090f, 3843f);
		}
		else
		{
			MainController.kfg.sceneCamera.moveArea = new Vector2((float)(-(float)(51 - num / 2)), (float)(-24 - num / 2));
			this.Wall_L.transform.position = new Vector3(-2766f * this.wallPositionMultiFix, -5973f, 2510f);
			this.Wall_R.transform.position = new Vector3(-9567f * this.wallPositionMultiFix, 9128f, -8833f);
			this.dcw((int)this.Wall_L.transform.position.x, (int)this.Wall_R.transform.position.x, (int)this.Wall_T.transform.position.y);
		}
		this.Wall_T.transform.position = new Vector3(4343f, MainController.kfg.ObjectsCamera.transform.position.y + (float)(num2 / 2), 3404f);
	}

	// Token: 0x06001C2E RID: 7214 RVA: 0x000E9CF4 File Offset: 0x000E7EF4
	private void fof()
	{
		this.klv += Time.deltaTime;
		if (this.klv >= this.klw)
		{
			this.dcw((int)this.Wall_L.transform.position.x, (int)this.Wall_R.transform.position.x, (int)this.Wall_T.transform.position.y);
			this.klv = -4826f;
		}
	}

	// Token: 0x06001C2F RID: 7215 RVA: 0x000E9D74 File Offset: 0x000E7F74
	public void dcw(int a, int b, int c)
	{
		TownMng.kli.heros.RemoveAll(new Predicate<GameObject>(WallAutoAdapter.<>c.<>9.dct));
		TownMng.kli.monsters.RemoveAll(new Predicate<GameObject>(WallAutoAdapter.<>c.<>9.dcu));
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (!(gameObject == null))
			{
				if (gameObject.transform.position.x < (float)a)
				{
					gameObject.transform.position = new Vector3((float)(a + 10), gameObject.transform.position.y, gameObject.transform.position.z);
				}
				if (gameObject.transform.position.x > (float)b)
				{
					gameObject.transform.position = new Vector3((float)(b - 10), gameObject.transform.position.y, gameObject.transform.position.z);
				}
				if (gameObject.transform.position.y > (float)c)
				{
					gameObject.transform.position = new Vector3(gameObject.transform.position.x, (float)(c - 10), gameObject.transform.position.z);
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!(gameObject2 == null))
			{
				if (gameObject2.transform.position.x < (float)a)
				{
					gameObject2.transform.position = new Vector3((float)(a + 10), gameObject2.transform.position.y, gameObject2.transform.position.z);
				}
				if (gameObject2.transform.position.x > (float)b)
				{
					gameObject2.transform.position = new Vector3((float)(b - 10), gameObject2.transform.position.y, gameObject2.transform.position.z);
				}
				if (gameObject2.transform.position.y > (float)c)
				{
					gameObject2.transform.position = new Vector3(gameObject2.transform.position.x, (float)(c - 10), gameObject2.transform.position.z);
				}
			}
		}
		foreach (GameObject gameObject3 in TownMng.kli.eggs)
		{
			if (gameObject3.transform.position.x < (float)a)
			{
				gameObject3.transform.position = new Vector3((float)(a + 10), gameObject3.transform.position.y, gameObject3.transform.position.z);
			}
			if (gameObject3.transform.position.x > (float)b)
			{
				gameObject3.transform.position = new Vector3((float)(b - 10), gameObject3.transform.position.y, gameObject3.transform.position.z);
			}
			if (gameObject3.transform.position.y > (float)c)
			{
				gameObject3.transform.position = new Vector3(gameObject3.transform.position.x, (float)(c - 10), gameObject3.transform.position.z);
			}
		}
		foreach (GameObject gameObject4 in TownMng.kli.items)
		{
			if (gameObject4.transform.position.x < (float)a)
			{
				gameObject4.transform.position = new Vector3((float)(a + 10), gameObject4.transform.position.y, gameObject4.transform.position.z);
			}
			if (gameObject4.transform.position.x > (float)b)
			{
				gameObject4.transform.position = new Vector3((float)(b - 10), gameObject4.transform.position.y, gameObject4.transform.position.z);
			}
			if (gameObject4.transform.position.y > (float)c)
			{
				gameObject4.transform.position = new Vector3(gameObject4.transform.position.x, (float)(c - 10), gameObject4.transform.position.z);
			}
		}
	}

	// Token: 0x06001C30 RID: 7216 RVA: 0x000EA2B8 File Offset: 0x000E84B8
	private void okf()
	{
		this.klv += Time.deltaTime;
		if (this.klv >= this.klw)
		{
			this.dcw((int)this.Wall_L.transform.position.x, (int)this.Wall_R.transform.position.x, (int)this.Wall_T.transform.position.y);
			this.klv = 9087f;
		}
	}

	// Token: 0x04000841 RID: 2113
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Wall_L;

	// Token: 0x04000842 RID: 2114
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Wall_R;

	// Token: 0x04000843 RID: 2115
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Wall_T;

	// Token: 0x04000844 RID: 2116
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float wallPositionMultiFix = 1f;

	// Token: 0x04000845 RID: 2117
	private float klv;

	// Token: 0x04000846 RID: 2118
	private float klw = 10f;
}
