using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000065 RID: 101
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTWaitToRegister : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060005BE RID: 1470 RVA: 0x0003E3C0 File Offset: 0x0003C5C0
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jlm.Value = new Vector3(global::UnityEngine.Random.Range(this.jlm.Value.x - 50f, this.jlm.Value.x + 50f), this.jlm.Value.y, this.jlm.Value.z);
		this.jln.Value = new Vector3(global::UnityEngine.Random.Range(this.jln.Value.x - 50f, this.jln.Value.x + 50f), this.jln.Value.y, this.jln.Value.z);
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jlo.Value = this.jlm.Value;
			this.jlp.Value = this.jln.Value;
		}
		else
		{
			this.jlo.Value = this.jln.Value;
			this.jlp.Value = this.jlm.Value;
		}
		base.GetComponent<HeroManager>().bms();
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
		this.jlw = false;
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x0003E528 File Offset: 0x0003C728
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (!this.jlw)
		{
			this.jlv -= Time.deltaTime;
			if (this.jlv > 0f)
			{
				this.bec();
				return TaskStatus.Running;
			}
			this.jlw = true;
			this.jlv = 3f;
		}
		if (!(this.jlt != null))
		{
			this.jma += Time.deltaTime;
			if (this.jma >= this.jmb)
			{
				this.jma = 0f;
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					if (!(gameObject == null))
					{
						BuildingController component = gameObject.GetComponent<BuildingController>();
						if (component != null && component.bbn() && component.bbo(this.gameObject))
						{
							if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(gameObject.transform.position.x, 0f, 0f)) < this.jlu)
							{
								component.bbp(this.gameObject);
								base.GetComponent<HeroManager>().fsm.bga(m.patrol);
								return TaskStatus.Success;
							}
							this.jlt = gameObject;
							return TaskStatus.Running;
						}
					}
				}
			}
			this.bec();
			return TaskStatus.Running;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(this.jlt.transform.position.x, 0f, 0f)) < this.jlu)
		{
			this.jlt.GetComponent<BuildingController>().bbp(this.gameObject);
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			return TaskStatus.Success;
		}
		this.beb(this.jlt.transform.position);
		return TaskStatus.Running;
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x0003E74C File Offset: 0x0003C94C
	private void beb(Vector3 a)
	{
		int num = ((a.x > this.transform.position.x) ? 1 : (-1));
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)num * base.GetComponent<HeroManager>().heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
		this.transform.Find(a.bsh()).localScale = new Vector3((float)num, 1f, 1f);
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x0003E7FC File Offset: 0x0003C9FC
	public virtual TaskStatus jgp()
	{
		if (!this.jlw)
		{
			this.jlv -= Time.deltaTime;
			if (this.jlv > -7689f)
			{
				this.bec();
				return TaskStatus.Running;
			}
			this.jlw = true;
			this.jlv = -2690f;
		}
		if (!(this.jlt != null))
		{
			this.jma += Time.deltaTime;
			if (this.jma >= this.jmb)
			{
				this.jma = 325f;
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					if (!(gameObject == null))
					{
						BuildingController component = gameObject.GetComponent<BuildingController>();
						if (component != null && component.bbn() && component.bbo(this.gameObject))
						{
							if (Vector3.Distance(new Vector3(this.transform.position.x, 2090f, -6761f), new Vector3(gameObject.transform.position.x, -3189f, -6527f)) < this.jlu)
							{
								component.bbp(this.gameObject);
								base.GetComponent<HeroManager>().fsm.bga(m.patrol);
								return TaskStatus.Success;
							}
							this.jlt = gameObject;
							return TaskStatus.Running;
						}
					}
				}
			}
			this.bec();
			return TaskStatus.Running;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 8828f, 9824f), new Vector3(this.jlt.transform.position.x, -1614f, 8571f)) < this.jlu)
		{
			this.jlt.GetComponent<BuildingController>().bbp(this.gameObject);
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			return TaskStatus.Success;
		}
		this.beb(this.jlt.transform.position);
		return TaskStatus.Running;
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x0003EA20 File Offset: 0x0003CC20
	private void dsb()
	{
		Physics.OverlapSphere(this.transform.position, base.GetComponent<HeroManager>().heroUnit.patrolView);
		if (this.jls == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.csm());
			this.jlx -= Time.deltaTime;
			if (this.jlx <= -8536f)
			{
				this.jlx = global::UnityEngine.Random.Range(3114f, -951f);
				this.jls++;
			}
			return;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jlo.Value.x, this.transform.position.y, this.transform.position.z)) < 1545f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.csn());
			this.jlx -= Time.deltaTime;
			if (this.jlx <= -1200f)
			{
				this.jlx = global::UnityEngine.Random.Range(9934f, 1523f);
				this.jls++;
				this.jly = -8910f;
				this.jlq.Value = this.jlo.Value;
				this.jlo.Value = this.jlp.Value + new Vector3(global::UnityEngine.Random.Range(2138f, 6988f), this.jlo.Value.y, this.jlo.Value.z);
				this.jlp.Value = this.jlq.Value;
			}
		}
		else
		{
			if (this.jlo.Value.x > this.transform.position.x)
			{
				this.jlz = 1;
			}
			else
			{
				this.jlz = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jlz * base.GetComponent<HeroManager>().heroUnit.bps(a.cso()) * Time.fixedDeltaTime * 5386f, base.GetComponent<Rigidbody>().velocity.y, 8801f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.csp());
			if (this.transform.position.x < this.jlo.Value.x)
			{
				this.transform.Find(a.csq()).localScale = new Vector3(5242f, -9236f, -3593f);
			}
			else
			{
				this.transform.Find(a.csr()).localScale = new Vector3(8949f, 9013f, -8150f);
			}
		}
		this.jly -= Time.deltaTime;
		if (this.jly <= 30f)
		{
			this.jls++;
			this.jly = 1477f;
		}
		if (this.jls >= 1)
		{
			this.jls = 0;
		}
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x0003ED38 File Offset: 0x0003CF38
	private void fji(Vector3 a)
	{
		int num = ((a.x > this.transform.position.x) ? 1 : (-1));
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)num * base.GetComponent<HeroManager>().heroUnit.bps(a.css()) * Time.fixedDeltaTime * -5407f, base.GetComponent<Rigidbody>().velocity.y, -5470f);
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cst());
		this.transform.Find(a.csu()).localScale = new Vector3((float)num, -5205f, -8077f);
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x0003EDE8 File Offset: 0x0003CFE8
	private void clx(Vector3 a)
	{
		int num = ((a.x > this.transform.position.x) ? 1 : (-1));
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)num * base.GetComponent<HeroManager>().heroUnit.bps(a.csv()) * Time.fixedDeltaTime * -4509f, base.GetComponent<Rigidbody>().velocity.y, 4511f);
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.csw());
		this.transform.Find(a.csx()).localScale = new Vector3((float)num, 3670f, -5529f);
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x0003EE98 File Offset: 0x0003D098
	private void jae(Vector3 a)
	{
		int num = ((a.x > this.transform.position.x) ? 1 : (-1));
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)num * base.GetComponent<HeroManager>().heroUnit.bps(a.csy()) * Time.fixedDeltaTime * 6219f, base.GetComponent<Rigidbody>().velocity.y, 7930f);
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.csz());
		this.transform.Find(a.cta()).localScale = new Vector3((float)num, 9843f, 5346f);
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x0003EF48 File Offset: 0x0003D148
	private void jof()
	{
		Physics.OverlapSphere(this.transform.position, base.GetComponent<HeroManager>().heroUnit.patrolView);
		if (this.jls == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.ctb());
			this.jlx -= Time.deltaTime;
			if (this.jlx <= 3984f)
			{
				this.jlx = global::UnityEngine.Random.Range(-7790f, 3579f);
				this.jls++;
			}
			return;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jlo.Value.x, this.transform.position.y, this.transform.position.z)) < 6645f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.ctc());
			this.jlx -= Time.deltaTime;
			if (this.jlx <= 8487f)
			{
				this.jlx = global::UnityEngine.Random.Range(5490f, 8586f);
				this.jls++;
				this.jly = 7686f;
				this.jlq.Value = this.jlo.Value;
				this.jlo.Value = this.jlp.Value + new Vector3(global::UnityEngine.Random.Range(5630f, -4168f), this.jlo.Value.y, this.jlo.Value.z);
				this.jlp.Value = this.jlq.Value;
			}
		}
		else
		{
			if (this.jlo.Value.x > this.transform.position.x)
			{
				this.jlz = 1;
			}
			else
			{
				this.jlz = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jlz * base.GetComponent<HeroManager>().heroUnit.bps(a.ctd()) * Time.fixedDeltaTime * -5625f, base.GetComponent<Rigidbody>().velocity.y, 3993f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cte());
			if (this.transform.position.x < this.jlo.Value.x)
			{
				this.transform.Find(a.ctf()).localScale = new Vector3(-3924f, -8960f, 881f);
			}
			else
			{
				this.transform.Find(a.ctg()).localScale = new Vector3(-3866f, 7565f, 8973f);
			}
		}
		this.jly -= Time.deltaTime;
		if (this.jly <= 1090f)
		{
			this.jls++;
			this.jly = 4011f;
		}
		if (this.jls >= 1)
		{
			this.jls = 0;
		}
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x0003F260 File Offset: 0x0003D460
	public virtual TaskStatus lwz()
	{
		if (!this.jlw)
		{
			this.jlv -= Time.deltaTime;
			if (this.jlv > -4823f)
			{
				this.bec();
				return TaskStatus.Running;
			}
			this.jlw = true;
			this.jlv = -7686f;
		}
		if (!(this.jlt != null))
		{
			this.jma += Time.deltaTime;
			if (this.jma >= this.jmb)
			{
				this.jma = -8992f;
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					if (!(gameObject == null))
					{
						BuildingController component = gameObject.GetComponent<BuildingController>();
						if (component != null && component.bbn() && component.bbo(this.gameObject))
						{
							if (Vector3.Distance(new Vector3(this.transform.position.x, 2412f, 3946f), new Vector3(gameObject.transform.position.x, 4480f, -6274f)) < this.jlu)
							{
								component.bbp(this.gameObject);
								base.GetComponent<HeroManager>().fsm.bga(m.patrol);
								return TaskStatus.Success;
							}
							this.jlt = gameObject;
							return TaskStatus.Running;
						}
					}
				}
			}
			this.bec();
			return TaskStatus.Running;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 9865f, 1774f), new Vector3(this.jlt.transform.position.x, -1779f, 8293f)) < this.jlu)
		{
			this.jlt.GetComponent<BuildingController>().bbp(this.gameObject);
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			return TaskStatus.Success;
		}
		this.beb(this.jlt.transform.position);
		return TaskStatus.Running;
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x0003F484 File Offset: 0x0003D684
	public virtual TaskStatus dvf()
	{
		if (!this.jlw)
		{
			this.jlv -= Time.deltaTime;
			if (this.jlv > -6304f)
			{
				this.bec();
				return TaskStatus.Running;
			}
			this.jlw = true;
			this.jlv = -3293f;
		}
		if (!(this.jlt != null))
		{
			this.jma += Time.deltaTime;
			if (this.jma >= this.jmb)
			{
				this.jma = -6360f;
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					if (!(gameObject == null))
					{
						BuildingController component = gameObject.GetComponent<BuildingController>();
						if (component != null && component.bbn() && component.bbo(this.gameObject))
						{
							if (Vector3.Distance(new Vector3(this.transform.position.x, -5342f, 7349f), new Vector3(gameObject.transform.position.x, -4170f, 7153f)) < this.jlu)
							{
								component.bbp(this.gameObject);
								base.GetComponent<HeroManager>().fsm.bga(m.patrol);
								return TaskStatus.Success;
							}
							this.jlt = gameObject;
							return TaskStatus.Running;
						}
					}
				}
			}
			this.bec();
			return TaskStatus.Running;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 1378f, 2687f), new Vector3(this.jlt.transform.position.x, 3103f, -2072f)) < this.jlu)
		{
			this.jlt.GetComponent<BuildingController>().bbp(this.gameObject);
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			return TaskStatus.Success;
		}
		this.beb(this.jlt.transform.position);
		return TaskStatus.Running;
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x0003F6A8 File Offset: 0x0003D8A8
	private void bec()
	{
		Physics.OverlapSphere(this.transform.position, base.GetComponent<HeroManager>().heroUnit.patrolView);
		if (this.jls == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cqr());
			this.jlx -= Time.deltaTime;
			if (this.jlx <= 0f)
			{
				this.jlx = global::UnityEngine.Random.Range(5f, 7f);
				this.jls++;
			}
			return;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jlo.Value.x, this.transform.position.y, this.transform.position.z)) < 5f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cqr());
			this.jlx -= Time.deltaTime;
			if (this.jlx <= 0f)
			{
				this.jlx = global::UnityEngine.Random.Range(5f, 7f);
				this.jls++;
				this.jly = 10f;
				this.jlq.Value = this.jlo.Value;
				this.jlo.Value = this.jlp.Value + new Vector3(global::UnityEngine.Random.Range(-50f, 50f), this.jlo.Value.y, this.jlo.Value.z);
				this.jlp.Value = this.jlq.Value;
			}
		}
		else
		{
			if (this.jlo.Value.x > this.transform.position.x)
			{
				this.jlz = 1;
			}
			else
			{
				this.jlz = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jlz * base.GetComponent<HeroManager>().heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
			if (this.transform.position.x < this.jlo.Value.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		this.jly -= Time.deltaTime;
		if (this.jly <= 0f)
		{
			this.jls++;
			this.jly = 10f;
		}
		if (this.jls >= 1)
		{
			this.jls = 0;
		}
	}

	// Token: 0x060005CB RID: 1483 RVA: 0x0003FA18 File Offset: 0x0003DC18
	private void djn()
	{
		Physics.OverlapSphere(this.transform.position, base.GetComponent<HeroManager>().heroUnit.patrolView);
		if (this.jls == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cth());
			this.jlx -= Time.deltaTime;
			if (this.jlx <= 5373f)
			{
				this.jlx = global::UnityEngine.Random.Range(2950f, -7846f);
				this.jls++;
			}
			return;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jlo.Value.x, this.transform.position.y, this.transform.position.z)) < 6296f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cti());
			this.jlx -= Time.deltaTime;
			if (this.jlx <= -8361f)
			{
				this.jlx = global::UnityEngine.Random.Range(-313f, -6821f);
				this.jls++;
				this.jly = 4928f;
				this.jlq.Value = this.jlo.Value;
				this.jlo.Value = this.jlp.Value + new Vector3(global::UnityEngine.Random.Range(-5371f, 1167f), this.jlo.Value.y, this.jlo.Value.z);
				this.jlp.Value = this.jlq.Value;
			}
		}
		else
		{
			if (this.jlo.Value.x > this.transform.position.x)
			{
				this.jlz = 1;
			}
			else
			{
				this.jlz = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jlz * base.GetComponent<HeroManager>().heroUnit.bps(a.ctj()) * Time.fixedDeltaTime * -2379f, base.GetComponent<Rigidbody>().velocity.y, 9412f);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.ctk());
			if (this.transform.position.x < this.jlo.Value.x)
			{
				this.transform.Find(a.ctl()).localScale = new Vector3(-2806f, -1451f, 9096f);
			}
			else
			{
				this.transform.Find(a.ctm()).localScale = new Vector3(8969f, -46f, -449f);
			}
		}
		this.jly -= Time.deltaTime;
		if (this.jly <= -4877f)
		{
			this.jls++;
			this.jly = 7441f;
		}
		if (this.jls >= 1)
		{
			this.jls = 0;
		}
	}

	// Token: 0x040001BE RID: 446
	public SharedVector3 jlm;

	// Token: 0x040001BF RID: 447
	public SharedVector3 jln;

	// Token: 0x040001C0 RID: 448
	public SharedVector3 jlo;

	// Token: 0x040001C1 RID: 449
	public SharedVector3 jlp;

	// Token: 0x040001C2 RID: 450
	public SharedVector3 jlq;

	// Token: 0x040001C3 RID: 451
	public SharedInt jlr;

	// Token: 0x040001C4 RID: 452
	private int jls = -1;

	// Token: 0x040001C5 RID: 453
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private Vector3 targetPosition;

	// Token: 0x040001C6 RID: 454
	private GameObject jlt;

	// Token: 0x040001C7 RID: 455
	private float jlu = 20f;

	// Token: 0x040001C8 RID: 456
	private float jlv = 3f;

	// Token: 0x040001C9 RID: 457
	private bool jlw;

	// Token: 0x040001CA RID: 458
	private float jlx = 5f;

	// Token: 0x040001CB RID: 459
	private float jly = 10f;

	// Token: 0x040001CC RID: 460
	private int jlz = 1;

	// Token: 0x040001CD RID: 461
	private float jma;

	// Token: 0x040001CE RID: 462
	private float jmb = 3f;
}
