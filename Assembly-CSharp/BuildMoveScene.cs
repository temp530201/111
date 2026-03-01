using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000F0 RID: 240
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BuildMoveScene : MonoBehaviour
{
	// Token: 0x06001280 RID: 4736 RVA: 0x000A9B50 File Offset: 0x000A7D50
	public void cev()
	{
		this.LeftBuildMove.GetComponent<InfoMouseEvent>().OnEnterChanged += this.cey;
		this.RightBuildMove.GetComponent<InfoMouseEvent>().OnEnterChanged += this.cez;
		this.LeftBuildMove.GetComponent<InfoMouseEvent>().OnExitChanged += this.cfa;
		this.RightBuildMove.GetComponent<InfoMouseEvent>().OnExitChanged += this.cfa;
		this.moveSpeed = MainController.kfg.playerController.moveSpeed;
	}

	// Token: 0x06001281 RID: 4737 RVA: 0x000A9BE2 File Offset: 0x000A7DE2
	public void kuj()
	{
		this.kdu = false;
		this.kdv = true;
	}

	// Token: 0x06001282 RID: 4738 RVA: 0x000A9BF2 File Offset: 0x000A7DF2
	public void eoh()
	{
		this.LeftBuildMove.SetActive(false);
		this.RightBuildMove.SetActive(false);
		this.cfa();
	}

	// Token: 0x06001283 RID: 4739 RVA: 0x000A9C12 File Offset: 0x000A7E12
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.cfb();
	}

	// Token: 0x06001284 RID: 4740 RVA: 0x000A9C12 File Offset: 0x000A7E12
	private void kmu()
	{
		this.cfb();
	}

	// Token: 0x06001285 RID: 4741 RVA: 0x000A9BE2 File Offset: 0x000A7DE2
	public void czp()
	{
		this.kdu = false;
		this.kdv = true;
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x000A9C1A File Offset: 0x000A7E1A
	public void bub()
	{
		this.LeftBuildMove.SetActive(true);
		this.RightBuildMove.SetActive(true);
	}

	// Token: 0x06001287 RID: 4743 RVA: 0x000A9C34 File Offset: 0x000A7E34
	public void jds()
	{
		if (this.kdu)
		{
			MainController.kfg.playerController.moveTarget.transform.position += new Vector3(-this.moveVector.x * this.moveSpeed, 3173f, 1134f);
		}
		if (this.kdv)
		{
			MainController.kfg.playerController.moveTarget.transform.position += new Vector3(this.moveVector.x * this.moveSpeed, 7946f, 3766f);
		}
	}

	// Token: 0x06001288 RID: 4744 RVA: 0x000A9BE2 File Offset: 0x000A7DE2
	public void dir()
	{
		this.kdu = false;
		this.kdv = true;
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x000A9C1A File Offset: 0x000A7E1A
	public void cew()
	{
		this.LeftBuildMove.SetActive(true);
		this.RightBuildMove.SetActive(true);
	}

	// Token: 0x0600128A RID: 4746 RVA: 0x000A9C1A File Offset: 0x000A7E1A
	public void dwj()
	{
		this.LeftBuildMove.SetActive(true);
		this.RightBuildMove.SetActive(true);
	}

	// Token: 0x0600128B RID: 4747 RVA: 0x000A9CDC File Offset: 0x000A7EDC
	public void orp()
	{
		this.kdu = true;
		this.kdv = false;
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x000A9CDC File Offset: 0x000A7EDC
	public void lae()
	{
		this.kdu = true;
		this.kdv = false;
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x000A9CEC File Offset: 0x000A7EEC
	public void bzm()
	{
		this.kdu = false;
		this.kdv = false;
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x000A9BF2 File Offset: 0x000A7DF2
	public void gsf()
	{
		this.LeftBuildMove.SetActive(false);
		this.RightBuildMove.SetActive(false);
		this.cfa();
	}

	// Token: 0x0600128F RID: 4751 RVA: 0x000A9CEC File Offset: 0x000A7EEC
	public void cfa()
	{
		this.kdu = false;
		this.kdv = false;
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x000A9CDC File Offset: 0x000A7EDC
	public void ihw()
	{
		this.kdu = true;
		this.kdv = false;
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x000A9BE2 File Offset: 0x000A7DE2
	public void cez()
	{
		this.kdu = false;
		this.kdv = true;
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x000A9BE2 File Offset: 0x000A7DE2
	public void cy()
	{
		this.kdu = false;
		this.kdv = true;
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x000A9BF2 File Offset: 0x000A7DF2
	public void cex()
	{
		this.LeftBuildMove.SetActive(false);
		this.RightBuildMove.SetActive(false);
		this.cfa();
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x000A9BF2 File Offset: 0x000A7DF2
	public void dmr()
	{
		this.LeftBuildMove.SetActive(false);
		this.RightBuildMove.SetActive(false);
		this.cfa();
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x000A9BF2 File Offset: 0x000A7DF2
	public void dna()
	{
		this.LeftBuildMove.SetActive(false);
		this.RightBuildMove.SetActive(false);
		this.cfa();
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x000A9CEC File Offset: 0x000A7EEC
	public void kbk()
	{
		this.kdu = false;
		this.kdv = false;
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x000A9CFC File Offset: 0x000A7EFC
	public void cfb()
	{
		if (this.kdu)
		{
			MainController.kfg.playerController.moveTarget.transform.position += new Vector3(-this.moveVector.x * this.moveSpeed, 0f, 0f);
		}
		if (this.kdv)
		{
			MainController.kfg.playerController.moveTarget.transform.position += new Vector3(this.moveVector.x * this.moveSpeed, 0f, 0f);
		}
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x000A9CDC File Offset: 0x000A7EDC
	public void cey()
	{
		this.kdu = true;
		this.kdv = false;
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x000A9C12 File Offset: 0x000A7E12
	private void gqw()
	{
		this.cfb();
	}

	// Token: 0x0400055F RID: 1375
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject LeftBuildMove;

	// Token: 0x04000560 RID: 1376
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject RightBuildMove;

	// Token: 0x04000561 RID: 1377
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float moveSpeed = 0.3f;

	// Token: 0x04000562 RID: 1378
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 moveVector;

	// Token: 0x04000563 RID: 1379
	private bool kdu;

	// Token: 0x04000564 RID: 1380
	private bool kdv;
}
