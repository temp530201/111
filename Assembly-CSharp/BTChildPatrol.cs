using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200003E RID: 62
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTChildPatrol : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000448 RID: 1096 RVA: 0x000225EE File Offset: 0x000207EE
	private float jfi()
	{
		return global::UnityEngine.Random.Range(8529f, -4762f);
	}

	// Token: 0x06000449 RID: 1097 RVA: 0x000225FF File Offset: 0x000207FF
	private float kbb()
	{
		return global::UnityEngine.Random.Range(-4959f, 1274f);
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x00022610 File Offset: 0x00020810
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jfv = global::UnityEngine.Random.Range(3, 7);
		this.jfq = new Vector3[2];
		this.jfq[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 300f), 0f, 0f);
		if (this.jfq[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(50, 400);
		}
		if (this.jfq[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(50, 400);
		}
		this.jfq[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-300f, 150f), 0f, 0f);
		if (this.jfq[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(50, 400);
		}
		if (this.jfq[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(50, 400);
		}
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jfl.Value = this.jfq[0];
			this.jfm.Value = this.jfq[1];
		}
		else
		{
			this.jfl.Value = this.jfq[1];
			this.jfm.Value = this.jfq[0];
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.brr());
		base.GetComponent<Collider>().excludeLayers = 768;
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x00022914 File Offset: 0x00020B14
	public virtual TaskStatus bfa()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			base.GetComponent<HeroManager>().bms();
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			Debug.Log(a.brs());
			return TaskStatus.Failure;
		}
		if (this.jfr == null || this.jfr.GetComponent<HeroManager>() == null || this.jfr.GetComponent<HeroManager>().heroUnit.isChild || this.jfr.GetComponent<HeroManager>().heroUnit.isInHouse || this.jfr.GetComponent<HeroManager>().heroUnit.isSleeping || this.jfr.GetComponent<HeroManager>().heroUnit.isInAltar || this.jfr.GetComponent<HeroManager>().heroUnit.isWaitToRegister || this.jfr.GetComponent<HeroManager>().heroUnit.isCrystal || Vector3.Distance(this.transform.position, this.jfr.transform.position) > -4019f)
		{
			GameObject gameObject = this.bdk();
			if (gameObject != this.jfr)
			{
				if (this.jfr != null && gameObject == null)
				{
					Debug.Log(a.brt() + this.gameObject.name + a.bru());
				}
				else if (this.jfr == null && gameObject != null)
				{
					Debug.Log(a.brv() + this.gameObject.name + a.brw() + gameObject.name);
				}
				else if (this.jfr != null && gameObject != null)
				{
					Debug.Log(string.Concat(new string[]
					{
						a.brx(),
						this.gameObject.name,
						a.bry(),
						this.jfr.name,
						a.brz(),
						gameObject.name
					}));
				}
			}
			this.jfr = gameObject;
			this.jfs = this.jfr != null;
			if (!this.jfs)
			{
				this.jfw = false;
				this.jfu = 0;
				this.jfx = 5234f;
				this.jfv = global::UnityEngine.Random.Range(3, 7);
			}
		}
		if (this.jfs && this.jfr != null)
		{
			return this.bdl();
		}
		if (!(this.jfr == null))
		{
			return TaskStatus.Running;
		}
		if (this.jfp == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsa());
			this.jfz -= Time.deltaTime;
			if (this.jfz <= -7995f)
			{
				this.jfz = global::UnityEngine.Random.Range(-2517f, -8867f);
				this.jfp++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jfl.Value.x, this.transform.position.y, this.transform.position.z)) < 8690f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsb());
			this.jfz -= Time.deltaTime;
			if (this.jfz <= -447f)
			{
				this.jfz = global::UnityEngine.Random.Range(-9858f, -9064f);
				this.jfp++;
				this.jga = 8355f;
				this.jfn.Value = this.jfl.Value;
				this.jfl.Value = this.jfm.Value + new Vector3(global::UnityEngine.Random.Range(4533f, -8310f), this.jfl.Value.y, this.jfl.Value.z);
				this.jfm.Value = this.jfn.Value;
			}
		}
		else
		{
			if (this.jfl.Value.x > this.transform.position.x)
			{
				this.jgb = 1;
			}
			else
			{
				this.jgb = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgb * base.GetComponent<HeroManager>().heroUnit.bps(a.bsc()) * Time.fixedDeltaTime * 7066f, base.GetComponent<Rigidbody>().velocity.y, 1219f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsd());
			if (this.transform.position.x < this.jfl.Value.x)
			{
				this.transform.Find(a.bse()).localScale = new Vector3(8578f, -5072f, 2628f);
			}
			else
			{
				this.transform.Find(a.bsf()).localScale = new Vector3(8479f, 6615f, -8216f);
			}
		}
		this.jga -= Time.deltaTime;
		if (this.jga <= 9303f)
		{
			this.jfp++;
			this.jga = -8356f;
		}
		if (this.jfp >= 1)
		{
			this.jfp = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x00022E98 File Offset: 0x00021098
	private TaskStatus bdl()
	{
		if (this.jfw)
		{
			this.jfx += Time.deltaTime;
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsg());
			base.GetComponent<Rigidbody>().velocity = new Vector3(0f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			if (this.jfx >= this.jfy)
			{
				this.jfw = false;
				this.jfx = 0f;
				this.jfu = 0;
				this.jfv = global::UnityEngine.Random.Range(3, 7);
				this.jfy = global::UnityEngine.Random.Range(3f, 4.5f);
			}
			return TaskStatus.Running;
		}
		Vector3 vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, 0f, 0f);
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + 50f;
			this.jft = 1;
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - 50f;
			this.jft = -1;
		}
		if (Vector3.Distance(this.transform.position, vector) < 20f)
		{
			this.jft *= -1;
			this.jfu++;
			if (this.jfu >= this.jfv)
			{
				this.jfw = true;
				return TaskStatus.Running;
			}
			vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, 0f, 0f);
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + 50f;
				this.jft = 1;
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - 50f;
				this.jft = -1;
			}
		}
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.le()) * 2.7f;
		Vector3 normalized = (vector - this.transform.position).normalized;
		if (Vector3.Distance(this.transform.position, vector) > 5f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(normalized.x * num * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.brr());
			if (normalized.x > 0f)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsg());
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600044D RID: 1101 RVA: 0x00023278 File Offset: 0x00021478
	public virtual void cuy()
	{
		this.jfv = global::UnityEngine.Random.Range(3, 7);
		this.jfq = new Vector3[2];
		this.jfq[0] = this.transform.Find(a.bsi()).position + new Vector3(global::UnityEngine.Random.Range(7301f, -2960f), 7149f, -4400f);
		if (this.jfq[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-86, 5);
		}
		if (this.jfq[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(41, 32);
		}
		this.jfq[1] = this.transform.Find(a.bsj()).position + new Vector3(global::UnityEngine.Random.Range(303f, 9562f), -6023f, -8295f);
		if (this.jfq[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(9, -47);
		}
		if (this.jfq[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-98, -80);
		}
		if (global::UnityEngine.Random.Range(-6119f, 9549f) < 7513f)
		{
			this.jfl.Value = this.jfq[0];
			this.jfm.Value = this.jfq[1];
		}
		else
		{
			this.jfl.Value = this.jfq[1];
			this.jfm.Value = this.jfq[0];
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsk());
		base.GetComponent<Collider>().excludeLayers = 1;
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x0600044E RID: 1102 RVA: 0x0002356B File Offset: 0x0002176B
	private float npu
	{
		get
		{
			return global::UnityEngine.Random.Range(50f, 130f);
		}
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x0002357C File Offset: 0x0002177C
	private float bkh()
	{
		return global::UnityEngine.Random.Range(-375f, 1476f);
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x00023590 File Offset: 0x00021790
	public virtual void cui()
	{
		this.jfv = global::UnityEngine.Random.Range(3, 7);
		this.jfq = new Vector3[2];
		this.jfq[0] = this.transform.Find(a.bsl()).position + new Vector3(global::UnityEngine.Random.Range(8094f, -3999f), 7095f, -509f);
		if (this.jfq[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(48, 76);
		}
		if (this.jfq[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-77, -97);
		}
		this.jfq[1] = this.transform.Find(a.bsm()).position + new Vector3(global::UnityEngine.Random.Range(9986f, 1383f), -3344f, 6049f);
		if (this.jfq[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(95, -81);
		}
		if (this.jfq[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(25, -55);
		}
		if (global::UnityEngine.Random.Range(9298f, 616f) < -6862f)
		{
			this.jfl.Value = this.jfq[0];
			this.jfm.Value = this.jfq[1];
		}
		else
		{
			this.jfl.Value = this.jfq[1];
			this.jfm.Value = this.jfq[0];
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsn());
		base.GetComponent<Collider>().excludeLayers = -49;
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x00023888 File Offset: 0x00021A88
	private TaskStatus sr()
	{
		if (this.jfw)
		{
			this.jfx += Time.deltaTime;
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bso());
			base.GetComponent<Rigidbody>().velocity = new Vector3(-1722f, base.GetComponent<Rigidbody>().velocity.y, 1117f);
			if (this.jfx >= this.jfy)
			{
				this.jfw = false;
				this.jfx = 5483f;
				this.jfu = 0;
				this.jfv = global::UnityEngine.Random.Range(3, 7);
				this.jfy = global::UnityEngine.Random.Range(4228f, 8148f);
			}
			return TaskStatus.Running;
		}
		Vector3 vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, -5564f, 6261f);
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + 5896f;
			this.jft = 1;
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - 1156f;
			this.jft = -1;
		}
		if (Vector3.Distance(this.transform.position, vector) < -643f)
		{
			this.jft *= -1;
			this.jfu++;
			if (this.jfu >= this.jfv)
			{
				this.jfw = true;
				return TaskStatus.Running;
			}
			vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, -55f, 9769f);
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + -6619f;
				this.jft = 1;
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - -987f;
				this.jft = -1;
			}
		}
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.bsp()) * 7095f;
		Vector3 normalized = (vector - this.transform.position).normalized;
		if (Vector3.Distance(this.transform.position, vector) > 4061f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(normalized.x * num * Time.fixedDeltaTime * 9015f, base.GetComponent<Rigidbody>().velocity.y, -5337f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsq());
			if (normalized.x > 4424f)
			{
				this.transform.Find(a.bsr()).localScale = new Vector3(-5378f, -1606f, 2594f);
			}
			else
			{
				this.transform.Find(a.bss()).localScale = new Vector3(413f, -5650f, 6746f);
			}
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bst());
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000452 RID: 1106 RVA: 0x00023C68 File Offset: 0x00021E68
	private TaskStatus hqz()
	{
		if (this.jfw)
		{
			this.jfx += Time.deltaTime;
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsu());
			base.GetComponent<Rigidbody>().velocity = new Vector3(-490f, base.GetComponent<Rigidbody>().velocity.y, 9658f);
			if (this.jfx >= this.jfy)
			{
				this.jfw = false;
				this.jfx = 8152f;
				this.jfu = 0;
				this.jfv = global::UnityEngine.Random.Range(3, 7);
				this.jfy = global::UnityEngine.Random.Range(8092f, 5142f);
			}
			return TaskStatus.Running;
		}
		Vector3 vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, 8805f, -1361f);
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + -1191f;
			this.jft = 1;
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - 5955f;
			this.jft = -1;
		}
		if (Vector3.Distance(this.transform.position, vector) < 1336f)
		{
			this.jft *= -1;
			this.jfu++;
			if (this.jfu >= this.jfv)
			{
				this.jfw = true;
				return TaskStatus.Running;
			}
			vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, 9850f, -382f);
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + -5163f;
				this.jft = 1;
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - 1888f;
				this.jft = -1;
			}
		}
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.bsv()) * 899f;
		Vector3 normalized = (vector - this.transform.position).normalized;
		if (Vector3.Distance(this.transform.position, vector) > -7580f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(normalized.x * num * Time.fixedDeltaTime * 5050f, base.GetComponent<Rigidbody>().velocity.y, -5137f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsw());
			if (normalized.x > 5835f)
			{
				this.transform.Find(a.bsx()).localScale = new Vector3(1832f, -8084f, 531f);
			}
			else
			{
				this.transform.Find(a.bsy()).localScale = new Vector3(-1654f, -5828f, 5897f);
			}
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsz());
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x00024048 File Offset: 0x00022248
	public virtual void brz()
	{
		this.jfv = global::UnityEngine.Random.Range(3, 7);
		this.jfq = new Vector3[2];
		this.jfq[0] = this.transform.Find(a.bta()).position + new Vector3(global::UnityEngine.Random.Range(3480f, 6528f), 5991f, 7624f);
		if (this.jfq[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(91, -13);
		}
		if (this.jfq[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(92, -52);
		}
		this.jfq[1] = this.transform.Find(a.btb()).position + new Vector3(global::UnityEngine.Random.Range(866f, -724f), 8166f, 1663f);
		if (this.jfq[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(52, -61);
		}
		if (this.jfq[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-92, 98);
		}
		if (global::UnityEngine.Random.Range(-1964f, 1686f) < 2109f)
		{
			this.jfl.Value = this.jfq[0];
			this.jfm.Value = this.jfq[1];
		}
		else
		{
			this.jfl.Value = this.jfq[1];
			this.jfm.Value = this.jfq[0];
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.btc());
		base.GetComponent<Collider>().excludeLayers = -25;
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00024340 File Offset: 0x00022540
	private GameObject fxh()
	{
		GameObject gameObject = null;
		string id = base.GetComponent<HeroManager>().heroUnit.id;
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (!(gameObject2 == null) && !(gameObject2 == this.gameObject))
			{
				HeroManager component = gameObject2.GetComponent<HeroManager>();
				if (!(component == null) && Vector3.Distance(this.transform.position, gameObject2.transform.position) <= -1526f && !component.heroUnit.isChild && !component.heroUnit.isInHouse && !component.heroUnit.isSleeping && !component.heroUnit.isWaitToRegister && !component.heroUnit.isCrystal && !component.heroUnit.isInAltar)
				{
					if (component.heroUnit.id == id)
					{
						gameObject = gameObject2;
						break;
					}
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000455 RID: 1109 RVA: 0x0002447C File Offset: 0x0002267C
	public virtual TaskStatus duv()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			base.GetComponent<HeroManager>().bms();
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			Debug.Log(a.btd());
			return TaskStatus.Failure;
		}
		if (this.jfr == null || this.jfr.GetComponent<HeroManager>() == null || this.jfr.GetComponent<HeroManager>().heroUnit.isChild || this.jfr.GetComponent<HeroManager>().heroUnit.isInHouse || this.jfr.GetComponent<HeroManager>().heroUnit.isSleeping || this.jfr.GetComponent<HeroManager>().heroUnit.isInAltar || this.jfr.GetComponent<HeroManager>().heroUnit.isWaitToRegister || this.jfr.GetComponent<HeroManager>().heroUnit.isCrystal || Vector3.Distance(this.transform.position, this.jfr.transform.position) > -3681f)
		{
			GameObject gameObject = this.bdk();
			if (gameObject != this.jfr)
			{
				if (this.jfr != null && gameObject == null)
				{
					Debug.Log(a.bte() + this.gameObject.name + a.btf());
				}
				else if (this.jfr == null && gameObject != null)
				{
					Debug.Log(a.btg() + this.gameObject.name + a.bth() + gameObject.name);
				}
				else if (this.jfr != null && gameObject != null)
				{
					Debug.Log(string.Concat(new string[]
					{
						a.bti(),
						this.gameObject.name,
						a.btj(),
						this.jfr.name,
						a.btk(),
						gameObject.name
					}));
				}
			}
			this.jfr = gameObject;
			this.jfs = this.jfr != null;
			if (!this.jfs)
			{
				this.jfw = false;
				this.jfu = 0;
				this.jfx = 8307f;
				this.jfv = global::UnityEngine.Random.Range(3, 7);
			}
		}
		if (this.jfs && this.jfr != null)
		{
			return this.bdl();
		}
		if (!(this.jfr == null))
		{
			return TaskStatus.Running;
		}
		if (this.jfp == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.btl());
			this.jfz -= Time.deltaTime;
			if (this.jfz <= -183f)
			{
				this.jfz = global::UnityEngine.Random.Range(-6351f, 738f);
				this.jfp++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jfl.Value.x, this.transform.position.y, this.transform.position.z)) < 1636f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.btm());
			this.jfz -= Time.deltaTime;
			if (this.jfz <= -3550f)
			{
				this.jfz = global::UnityEngine.Random.Range(243f, 5262f);
				this.jfp++;
				this.jga = -8947f;
				this.jfn.Value = this.jfl.Value;
				this.jfl.Value = this.jfm.Value + new Vector3(global::UnityEngine.Random.Range(-9497f, -135f), this.jfl.Value.y, this.jfl.Value.z);
				this.jfm.Value = this.jfn.Value;
			}
		}
		else
		{
			if (this.jfl.Value.x > this.transform.position.x)
			{
				this.jgb = 1;
			}
			else
			{
				this.jgb = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgb * base.GetComponent<HeroManager>().heroUnit.bps(a.btn()) * Time.fixedDeltaTime * 9898f, base.GetComponent<Rigidbody>().velocity.y, -5469f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bto());
			if (this.transform.position.x < this.jfl.Value.x)
			{
				this.transform.Find(a.btp()).localScale = new Vector3(5163f, -533f, 8545f);
			}
			else
			{
				this.transform.Find(a.btq()).localScale = new Vector3(4866f, 9230f, -1166f);
			}
		}
		this.jga -= Time.deltaTime;
		if (this.jga <= 4155f)
		{
			this.jfp++;
			this.jga = -3939f;
		}
		if (this.jfp >= 1)
		{
			this.jfp = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x000249FD File Offset: 0x00022BFD
	private float djr()
	{
		return global::UnityEngine.Random.Range(-9901f, 8132f);
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x00024A60 File Offset: 0x00022C60
	public virtual void iaz()
	{
		this.jfv = global::UnityEngine.Random.Range(3, 7);
		this.jfq = new Vector3[2];
		this.jfq[0] = this.transform.Find(a.btr()).position + new Vector3(global::UnityEngine.Random.Range(9381f, 5572f), 8627f, -9368f);
		if (this.jfq[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-63, -11);
		}
		if (this.jfq[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-5, -67);
		}
		this.jfq[1] = this.transform.Find(a.bts()).position + new Vector3(global::UnityEngine.Random.Range(7498f, 8667f), 1936f, 4635f);
		if (this.jfq[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-55, 4);
		}
		if (this.jfq[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jfq[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(66, 94);
		}
		if (global::UnityEngine.Random.Range(426f, -9825f) < -7542f)
		{
			this.jfl.Value = this.jfq[0];
			this.jfm.Value = this.jfq[1];
		}
		else
		{
			this.jfl.Value = this.jfq[1];
			this.jfm.Value = this.jfq[0];
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.btt());
		base.GetComponent<Collider>().excludeLayers = -30;
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x00024D54 File Offset: 0x00022F54
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			base.GetComponent<HeroManager>().bms();
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			Debug.Log(a.btu());
			return TaskStatus.Failure;
		}
		if (this.jfr == null || this.jfr.GetComponent<HeroManager>() == null || this.jfr.GetComponent<HeroManager>().heroUnit.isChild || this.jfr.GetComponent<HeroManager>().heroUnit.isInHouse || this.jfr.GetComponent<HeroManager>().heroUnit.isSleeping || this.jfr.GetComponent<HeroManager>().heroUnit.isInAltar || this.jfr.GetComponent<HeroManager>().heroUnit.isWaitToRegister || this.jfr.GetComponent<HeroManager>().heroUnit.isCrystal || Vector3.Distance(this.transform.position, this.jfr.transform.position) > 500f)
		{
			GameObject gameObject = this.bdk();
			if (gameObject != this.jfr)
			{
				if (this.jfr != null && gameObject == null)
				{
					Debug.Log(a.btv() + this.gameObject.name + a.btw());
				}
				else if (this.jfr == null && gameObject != null)
				{
					Debug.Log(a.btv() + this.gameObject.name + a.btx() + gameObject.name);
				}
				else if (this.jfr != null && gameObject != null)
				{
					Debug.Log(string.Concat(new string[]
					{
						a.btv(),
						this.gameObject.name,
						a.bty(),
						this.jfr.name,
						a.btz(),
						gameObject.name
					}));
				}
			}
			this.jfr = gameObject;
			this.jfs = this.jfr != null;
			if (!this.jfs)
			{
				this.jfw = false;
				this.jfu = 0;
				this.jfx = 0f;
				this.jfv = global::UnityEngine.Random.Range(3, 7);
			}
		}
		if (this.jfs && this.jfr != null)
		{
			return this.bdl();
		}
		if (!(this.jfr == null))
		{
			return TaskStatus.Running;
		}
		if (this.jfp == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsg());
			this.jfz -= Time.deltaTime;
			if (this.jfz <= 0f)
			{
				this.jfz = global::UnityEngine.Random.Range(1f, 2f);
				this.jfp++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jfl.Value.x, this.transform.position.y, this.transform.position.z)) < 5f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsg());
			this.jfz -= Time.deltaTime;
			if (this.jfz <= 0f)
			{
				this.jfz = global::UnityEngine.Random.Range(1f, 2f);
				this.jfp++;
				this.jga = 10f;
				this.jfn.Value = this.jfl.Value;
				this.jfl.Value = this.jfm.Value + new Vector3(global::UnityEngine.Random.Range(-50f, 50f), this.jfl.Value.y, this.jfl.Value.z);
				this.jfm.Value = this.jfn.Value;
			}
		}
		else
		{
			if (this.jfl.Value.x > this.transform.position.x)
			{
				this.jgb = 1;
			}
			else
			{
				this.jgb = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgb * base.GetComponent<HeroManager>().heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.brr());
			if (this.transform.position.x < this.jfl.Value.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		this.jga -= Time.deltaTime;
		if (this.jga <= 0f)
		{
			this.jfp++;
			this.jga = 10f;
		}
		if (this.jfp >= 1)
		{
			this.jfp = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x000252D8 File Offset: 0x000234D8
	private TaskStatus cmd()
	{
		if (this.jfw)
		{
			this.jfx += Time.deltaTime;
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bua());
			base.GetComponent<Rigidbody>().velocity = new Vector3(7512f, base.GetComponent<Rigidbody>().velocity.y, 3627f);
			if (this.jfx >= this.jfy)
			{
				this.jfw = false;
				this.jfx = 9573f;
				this.jfu = 0;
				this.jfv = global::UnityEngine.Random.Range(3, 7);
				this.jfy = global::UnityEngine.Random.Range(7329f, 6944f);
			}
			return TaskStatus.Running;
		}
		Vector3 vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, 9963f, -6906f);
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + 2083f;
			this.jft = 1;
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - -9941f;
			this.jft = -1;
		}
		if (Vector3.Distance(this.transform.position, vector) < 8677f)
		{
			this.jft *= -1;
			this.jfu++;
			if (this.jfu >= this.jfv)
			{
				this.jfw = true;
				return TaskStatus.Running;
			}
			vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, -6502f, 5213f);
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + 9936f;
				this.jft = 1;
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - -9752f;
				this.jft = -1;
			}
		}
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.bub()) * 4996f;
		Vector3 normalized = (vector - this.transform.position).normalized;
		if (Vector3.Distance(this.transform.position, vector) > -4586f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(normalized.x * num * Time.fixedDeltaTime * -5946f, base.GetComponent<Rigidbody>().velocity.y, -358f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.buc());
			if (normalized.x > 5896f)
			{
				this.transform.Find(a.bud()).localScale = new Vector3(9204f, -2755f, 8147f);
			}
			else
			{
				this.transform.Find(a.bue()).localScale = new Vector3(7557f, -9027f, -9429f);
			}
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.buf());
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600045B RID: 1115 RVA: 0x000256B8 File Offset: 0x000238B8
	public virtual TaskStatus oix()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			base.GetComponent<HeroManager>().bms();
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			Debug.Log(a.bug());
			return TaskStatus.Failure;
		}
		if (this.jfr == null || this.jfr.GetComponent<HeroManager>() == null || this.jfr.GetComponent<HeroManager>().heroUnit.isChild || this.jfr.GetComponent<HeroManager>().heroUnit.isInHouse || this.jfr.GetComponent<HeroManager>().heroUnit.isSleeping || this.jfr.GetComponent<HeroManager>().heroUnit.isInAltar || this.jfr.GetComponent<HeroManager>().heroUnit.isWaitToRegister || this.jfr.GetComponent<HeroManager>().heroUnit.isCrystal || Vector3.Distance(this.transform.position, this.jfr.transform.position) > -4636f)
		{
			GameObject gameObject = this.bdk();
			if (gameObject != this.jfr)
			{
				if (this.jfr != null && gameObject == null)
				{
					Debug.Log(a.buh() + this.gameObject.name + a.bui());
				}
				else if (this.jfr == null && gameObject != null)
				{
					Debug.Log(a.buj() + this.gameObject.name + a.buk() + gameObject.name);
				}
				else if (this.jfr != null && gameObject != null)
				{
					Debug.Log(string.Concat(new string[]
					{
						a.bul(),
						this.gameObject.name,
						a.bum(),
						this.jfr.name,
						a.bun(),
						gameObject.name
					}));
				}
			}
			this.jfr = gameObject;
			this.jfs = this.jfr != null;
			if (!this.jfs)
			{
				this.jfw = false;
				this.jfu = 0;
				this.jfx = -5420f;
				this.jfv = global::UnityEngine.Random.Range(3, 7);
			}
		}
		if (this.jfs && this.jfr != null)
		{
			return this.bdl();
		}
		if (!(this.jfr == null))
		{
			return TaskStatus.Running;
		}
		if (this.jfp == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.buo());
			this.jfz -= Time.deltaTime;
			if (this.jfz <= 1589f)
			{
				this.jfz = global::UnityEngine.Random.Range(4511f, -2927f);
				this.jfp++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jfl.Value.x, this.transform.position.y, this.transform.position.z)) < -5713f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bup());
			this.jfz -= Time.deltaTime;
			if (this.jfz <= -7832f)
			{
				this.jfz = global::UnityEngine.Random.Range(-512f, -6599f);
				this.jfp++;
				this.jga = -7758f;
				this.jfn.Value = this.jfl.Value;
				this.jfl.Value = this.jfm.Value + new Vector3(global::UnityEngine.Random.Range(9189f, -5835f), this.jfl.Value.y, this.jfl.Value.z);
				this.jfm.Value = this.jfn.Value;
			}
		}
		else
		{
			if (this.jfl.Value.x > this.transform.position.x)
			{
				this.jgb = 1;
			}
			else
			{
				this.jgb = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgb * base.GetComponent<HeroManager>().heroUnit.bps(a.buq()) * Time.fixedDeltaTime * 5072f, base.GetComponent<Rigidbody>().velocity.y, -4937f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bur());
			if (this.transform.position.x < this.jfl.Value.x)
			{
				this.transform.Find(a.bus()).localScale = new Vector3(-6041f, 1405f, -1398f);
			}
			else
			{
				this.transform.Find(a.but()).localScale = new Vector3(-9794f, 5146f, -7757f);
			}
		}
		this.jga -= Time.deltaTime;
		if (this.jga <= 332f)
		{
			this.jfp++;
			this.jga = -8645f;
		}
		if (this.jfp >= 1)
		{
			this.jfp = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x00025C3C File Offset: 0x00023E3C
	private GameObject bdk()
	{
		GameObject gameObject = null;
		string id = base.GetComponent<HeroManager>().heroUnit.id;
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (!(gameObject2 == null) && !(gameObject2 == this.gameObject))
			{
				HeroManager component = gameObject2.GetComponent<HeroManager>();
				if (!(component == null) && Vector3.Distance(this.transform.position, gameObject2.transform.position) <= 500f && !component.heroUnit.isChild && !component.heroUnit.isInHouse && !component.heroUnit.isSleeping && !component.heroUnit.isWaitToRegister && !component.heroUnit.isCrystal && !component.heroUnit.isInAltar)
				{
					if (component.heroUnit.id == id)
					{
						gameObject = gameObject2;
						break;
					}
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x00025D78 File Offset: 0x00023F78
	private TaskStatus bdm()
	{
		if (this.jfw)
		{
			this.jfx += Time.deltaTime;
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.buu());
			base.GetComponent<Rigidbody>().velocity = new Vector3(-295f, base.GetComponent<Rigidbody>().velocity.y, -1022f);
			if (this.jfx >= this.jfy)
			{
				this.jfw = false;
				this.jfx = -6521f;
				this.jfu = 0;
				this.jfv = global::UnityEngine.Random.Range(3, 7);
				this.jfy = global::UnityEngine.Random.Range(1765f, 6246f);
			}
			return TaskStatus.Running;
		}
		Vector3 vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, -2558f, 381f);
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + 9791f;
			this.jft = 1;
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - 6280f;
			this.jft = -1;
		}
		if (Vector3.Distance(this.transform.position, vector) < 6230f)
		{
			this.jft *= -1;
			this.jfu++;
			if (this.jfu >= this.jfv)
			{
				this.jfw = true;
				return TaskStatus.Running;
			}
			vector = this.jfr.transform.position + new Vector3(this.npu * (float)this.jft, 2157f, 8241f);
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + -7237f;
				this.jft = 1;
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - -2293f;
				this.jft = -1;
			}
		}
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.buv()) * 7406f;
		Vector3 normalized = (vector - this.transform.position).normalized;
		if (Vector3.Distance(this.transform.position, vector) > -998f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(normalized.x * num * Time.fixedDeltaTime * 3208f, base.GetComponent<Rigidbody>().velocity.y, 2091f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.buw());
			if (normalized.x > 7315f)
			{
				this.transform.Find(a.bux()).localScale = new Vector3(-4979f, -7461f, 629f);
			}
			else
			{
				this.transform.Find(a.buy()).localScale = new Vector3(-312f, 7191f, 6920f);
			}
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.buz());
		}
		return TaskStatus.Running;
	}

	// Token: 0x0400011E RID: 286
	public SharedVector3 jfl;

	// Token: 0x0400011F RID: 287
	public SharedVector3 jfm;

	// Token: 0x04000120 RID: 288
	public SharedVector3 jfn;

	// Token: 0x04000121 RID: 289
	public SharedInt jfo;

	// Token: 0x04000122 RID: 290
	private int jfp = -1;

	// Token: 0x04000123 RID: 291
	private Vector3[] jfq;

	// Token: 0x04000124 RID: 292
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private Vector3 targetPosition;

	// Token: 0x04000125 RID: 293
	private GameObject jfr;

	// Token: 0x04000126 RID: 294
	private bool jfs;

	// Token: 0x04000127 RID: 295
	private int jft = 1;

	// Token: 0x04000128 RID: 296
	private int jfu;

	// Token: 0x04000129 RID: 297
	private int jfv = 3;

	// Token: 0x0400012A RID: 298
	private bool jfw;

	// Token: 0x0400012B RID: 299
	private float jfx;

	// Token: 0x0400012C RID: 300
	private float jfy = 3.5f;

	// Token: 0x0400012D RID: 301
	private float jfz = 1.5f;

	// Token: 0x0400012E RID: 302
	private float jga = 10f;

	// Token: 0x0400012F RID: 303
	private int jgb = 1;
}
