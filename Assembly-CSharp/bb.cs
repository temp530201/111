using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000076 RID: 118
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bb : bm
{
	// Token: 0x06000745 RID: 1861 RVA: 0x00054200 File Offset: 0x00052400
	public void gad()
	{
		if (this.jok == null)
		{
			Debug.Log(a.dxu());
			this.joi.bga(m.patrol);
			return;
		}
		if (this.joj.heroUnit.isWaitToRegister)
		{
			this.joi.bga(m.patrol);
			return;
		}
		if (!this.jok.GetComponent<BuildingController>().buildingUnit.isBuild)
		{
			Debug.Log(a.dxv());
			if (this.joj.heroUnit.isInHouse)
			{
				this.joj.bmq(false, false);
			}
			this.joi.bga(m.patrol);
			this.joj.GetComponent<Collider>().excludeLayers = -50;
			return;
		}
		if (this.joj.heroUnit.isInHouse)
		{
			this.joj.bmq(false, false);
			Debug.Log(a.dxw());
			return;
		}
		Vector3 vector = new Vector3(this.jok.transform.position.x, this.jok.transform.position.y, this.joj.transform.position.z);
		if (Vector3.Distance(new Vector3(this.joj.transform.position.x, -9312f, 2537f), new Vector3(vector.x, -1174f, 8650f)) < this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.bmu();
			return;
		}
		if (this.jok.transform.position.x > this.joj.transform.position.x)
		{
			this.joj.bmx(true);
		}
		else
		{
			this.joj.bmx(false);
		}
		if (Vector3.Distance(this.joj.transform.position, vector) >= this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.transform.position = Vector3.MoveTowards(this.joj.transform.position, new Vector3(vector.x, this.joj.transform.position.y, this.joj.transform.position.z), this.jol * 5624f * Time.deltaTime);
			this.joj.AnimatorHelp.dsq(a.dxx());
		}
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x00054484 File Offset: 0x00052684
	public void bgb()
	{
		Debug.Log(a.dxy());
		this.joh.isWorking = true;
		this.joj.bmy();
		if (this.joj.heroUnit.teamId != -1)
		{
			MainController.kfg.teamManager.ctf(this.joj.gameObject, this.joj.heroUnit.teamId, true);
		}
		this.jok = this.joj.nqi.gameObject;
		this.jol = this.joj.heroUnit.bps(a.le()) * 0.8f;
		this.jom = global::UnityEngine.Random.Range(-20f, 20f);
		this.joj.GetComponent<Collider>().excludeLayers = 768;
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x00054558 File Offset: 0x00052758
	public void dud()
	{
		Debug.Log(a.dxz());
		this.joh.isWorking = true;
		this.joj.bmy();
		if (this.joj.heroUnit.teamId != -1)
		{
			MainController.kfg.teamManager.ctf(this.joj.gameObject, this.joj.heroUnit.teamId, true);
		}
		this.jok = this.joj.nqi.gameObject;
		this.jol = this.joj.heroUnit.bps(a.dya()) * -2690f;
		this.jom = global::UnityEngine.Random.Range(384f, -475f);
		this.joj.GetComponent<Collider>().excludeLayers = 96;
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x00054627 File Offset: 0x00052827
	public bb(FSM a)
	{
		this.joi = a;
		this.joj = a.heroManager;
		this.joh = a.brain;
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x00054650 File Offset: 0x00052850
	public void dyl()
	{
		if (this.jok == null)
		{
			Debug.Log(a.dyb());
			this.joi.bga(m.patrol);
			return;
		}
		if (this.joj.heroUnit.isWaitToRegister)
		{
			this.joi.bga(m.patrol);
			return;
		}
		if (!this.jok.GetComponent<BuildingController>().buildingUnit.isBuild)
		{
			Debug.Log(a.dyc());
			if (this.joj.heroUnit.isInHouse)
			{
				this.joj.bmq(false, false);
			}
			this.joi.bga(m.patrol);
			this.joj.GetComponent<Collider>().excludeLayers = -76;
			return;
		}
		if (this.joj.heroUnit.isInHouse)
		{
			this.joj.bmq(false, false);
			Debug.Log(a.dyd());
			return;
		}
		Vector3 vector = new Vector3(this.jok.transform.position.x, this.jok.transform.position.y, this.joj.transform.position.z);
		if (Vector3.Distance(new Vector3(this.joj.transform.position.x, -5175f, 5593f), new Vector3(vector.x, -2535f, 8763f)) < this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.bmu();
			return;
		}
		if (this.jok.transform.position.x > this.joj.transform.position.x)
		{
			this.joj.bmx(true);
		}
		else
		{
			this.joj.bmx(false);
		}
		if (Vector3.Distance(this.joj.transform.position, vector) >= this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.transform.position = Vector3.MoveTowards(this.joj.transform.position, new Vector3(vector.x, this.joj.transform.position.y, this.joj.transform.position.z), this.jol * -9180f * Time.deltaTime);
			this.joj.AnimatorHelp.dsq(a.dye());
		}
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x000548D3 File Offset: 0x00052AD3
	public void izv()
	{
		this.joh.isWorking = false;
		this.joj.bmz();
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x000548EC File Offset: 0x00052AEC
	public void btc()
	{
		if (this.jok == null)
		{
			Debug.Log(a.dyf());
			this.joi.bga(m.patrol);
			return;
		}
		if (this.joj.heroUnit.isWaitToRegister)
		{
			this.joi.bga(m.patrol);
			return;
		}
		if (!this.jok.GetComponent<BuildingController>().buildingUnit.isBuild)
		{
			Debug.Log(a.dyg());
			if (this.joj.heroUnit.isInHouse)
			{
				this.joj.bmq(false, false);
			}
			this.joi.bga(m.patrol);
			this.joj.GetComponent<Collider>().excludeLayers = 64;
			return;
		}
		if (this.joj.heroUnit.isInHouse)
		{
			this.joj.bmq(false, false);
			Debug.Log(a.dyh());
			return;
		}
		Vector3 vector = new Vector3(this.jok.transform.position.x, this.jok.transform.position.y, this.joj.transform.position.z);
		if (Vector3.Distance(new Vector3(this.joj.transform.position.x, 5996f, -364f), new Vector3(vector.x, 6203f, 1854f)) < this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.bmu();
			return;
		}
		if (this.jok.transform.position.x > this.joj.transform.position.x)
		{
			this.joj.bmx(true);
		}
		else
		{
			this.joj.bmx(false);
		}
		if (Vector3.Distance(this.joj.transform.position, vector) >= this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.transform.position = Vector3.MoveTowards(this.joj.transform.position, new Vector3(vector.x, this.joj.transform.position.y, this.joj.transform.position.z), this.jol * -6128f * Time.deltaTime);
			this.joj.AnimatorHelp.dsq(a.dyi());
		}
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x00054B70 File Offset: 0x00052D70
	public void bgi()
	{
		if (this.jok == null)
		{
			Debug.Log(a.bwb());
			this.joi.bga(m.patrol);
			return;
		}
		if (this.joj.heroUnit.isWaitToRegister)
		{
			this.joi.bga(m.patrol);
			return;
		}
		if (!this.jok.GetComponent<BuildingController>().buildingUnit.isBuild)
		{
			Debug.Log(a.cnb());
			if (this.joj.heroUnit.isInHouse)
			{
				this.joj.bmq(false, false);
			}
			this.joi.bga(m.patrol);
			this.joj.GetComponent<Collider>().excludeLayers = 256;
			return;
		}
		if (this.joj.heroUnit.isInHouse)
		{
			this.joj.bmq(false, false);
			Debug.Log(a.cnc());
			return;
		}
		Vector3 vector = new Vector3(this.jok.transform.position.x, this.jok.transform.position.y, this.joj.transform.position.z);
		if (Vector3.Distance(new Vector3(this.joj.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) < this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.bmu();
			return;
		}
		if (this.jok.transform.position.x > this.joj.transform.position.x)
		{
			this.joj.bmx(true);
		}
		else
		{
			this.joj.bmx(false);
		}
		if (Vector3.Distance(this.joj.transform.position, vector) >= this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.transform.position = Vector3.MoveTowards(this.joj.transform.position, new Vector3(vector.x, this.joj.transform.position.y, this.joj.transform.position.z), this.jol * 5.5f * Time.deltaTime);
			this.joj.AnimatorHelp.dsq(a.bvc());
		}
	}

	// Token: 0x0600074D RID: 1869 RVA: 0x000548D3 File Offset: 0x00052AD3
	public void bgs()
	{
		this.joh.isWorking = false;
		this.joj.bmz();
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x00054DF8 File Offset: 0x00052FF8
	public void jpn()
	{
		if (this.jok == null)
		{
			Debug.Log(a.dyj());
			this.joi.bga(m.patrol);
			return;
		}
		if (this.joj.heroUnit.isWaitToRegister)
		{
			this.joi.bga(m.patrol);
			return;
		}
		if (!this.jok.GetComponent<BuildingController>().buildingUnit.isBuild)
		{
			Debug.Log(a.dyk());
			if (this.joj.heroUnit.isInHouse)
			{
				this.joj.bmq(false, false);
			}
			this.joi.bga(m.patrol);
			this.joj.GetComponent<Collider>().excludeLayers = -87;
			return;
		}
		if (this.joj.heroUnit.isInHouse)
		{
			this.joj.bmq(false, false);
			Debug.Log(a.dyl());
			return;
		}
		Vector3 vector = new Vector3(this.jok.transform.position.x, this.jok.transform.position.y, this.joj.transform.position.z);
		if (Vector3.Distance(new Vector3(this.joj.transform.position.x, 705f, 709f), new Vector3(vector.x, -5381f, -5637f)) < this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.bmu();
			return;
		}
		if (this.jok.transform.position.x > this.joj.transform.position.x)
		{
			this.joj.bmx(true);
		}
		else
		{
			this.joj.bmx(false);
		}
		if (Vector3.Distance(this.joj.transform.position, vector) >= this.joj.heroUnit.interactRange + this.jom)
		{
			this.joj.transform.position = Vector3.MoveTowards(this.joj.transform.position, new Vector3(vector.x, this.joj.transform.position.y, this.joj.transform.position.z), this.jol * 1772f * Time.deltaTime);
			this.joj.AnimatorHelp.dsq(a.dym());
		}
	}

	// Token: 0x0400024A RID: 586
	private Brain joh;

	// Token: 0x0400024B RID: 587
	private FSM joi;

	// Token: 0x0400024C RID: 588
	private HeroManager joj;

	// Token: 0x0400024D RID: 589
	private GameObject jok;

	// Token: 0x0400024E RID: 590
	private float jol;

	// Token: 0x0400024F RID: 591
	private float jom;
}
