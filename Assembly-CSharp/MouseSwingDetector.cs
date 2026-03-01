using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001B8 RID: 440
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MouseSwingDetector : MonoBehaviour
{
	// Token: 0x060023B1 RID: 9137 RVA: 0x0011E87D File Offset: 0x0011CA7D
	private void mts()
	{
		this.ktc.Clear();
		this.ktf = false;
	}

	// Token: 0x060023B3 RID: 9139 RVA: 0x0011E8CC File Offset: 0x0011CACC
	public void dvw()
	{
		this.isSwing = true;
	}

	// Token: 0x060023B4 RID: 9140 RVA: 0x0011E8D5 File Offset: 0x0011CAD5
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.ktd = Input.mousePosition;
		this.kte = Time.time;
	}

	// Token: 0x060023B5 RID: 9141 RVA: 0x0011E8F0 File Offset: 0x0011CAF0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		Vector3 mousePosition = Input.mousePosition;
		float num = Time.time - this.kte;
		if (!this.isStartSwing)
		{
			return;
		}
		if (num > 0f)
		{
			float num2 = Mathf.Abs(mousePosition.x - this.ktd.x) / num;
			int num3 = (int)Mathf.Sign(mousePosition.x - this.ktd.x);
			if (num2 < this.continuousSpeedThreshold)
			{
				this.dvx();
				this.ktf = false;
				this.isSwing = false;
			}
			else
			{
				this.ktf = true;
				if (num2 > this.speedThreshold && num3 != 0)
				{
					if (this.ktc.Count == 0 || this.ktc[this.ktc.Count - 1] != num3)
					{
						this.ktc.Add(num3);
					}
					if (this.ktc.Count >= this.directionChangeThreshold)
					{
						Debug.Log(a.sen());
						this.dvw();
						this.dvx();
					}
				}
			}
			if (Time.time - this.kte > this.directionResetTime)
			{
				this.dvx();
				this.isSwing = false;
			}
		}
		this.ktd = mousePosition;
		this.kte = Time.time;
	}

	// Token: 0x060023B6 RID: 9142 RVA: 0x0011EA1C File Offset: 0x0011CC1C
	private void jxj()
	{
		Vector3 mousePosition = Input.mousePosition;
		float num = Time.time - this.kte;
		if (!this.isStartSwing)
		{
			return;
		}
		if (num > -8393f)
		{
			float num2 = Mathf.Abs(mousePosition.x - this.ktd.x) / num;
			int num3 = (int)Mathf.Sign(mousePosition.x - this.ktd.x);
			if (num2 < this.continuousSpeedThreshold)
			{
				this.dvx();
				this.ktf = false;
				this.isSwing = false;
			}
			else
			{
				this.ktf = true;
				if (num2 > this.speedThreshold && num3 != 0)
				{
					if (this.ktc.Count == 0 || this.ktc[this.ktc.Count - 1] != num3)
					{
						this.ktc.Add(num3);
					}
					if (this.ktc.Count >= this.directionChangeThreshold)
					{
						Debug.Log(a.seo());
						this.dvw();
						this.dvx();
					}
				}
			}
			if (Time.time - this.kte > this.directionResetTime)
			{
				this.dvx();
				this.isSwing = false;
			}
		}
		this.ktd = mousePosition;
		this.kte = Time.time;
	}

	// Token: 0x060023B7 RID: 9143 RVA: 0x0011E8CC File Offset: 0x0011CACC
	public void mah()
	{
		this.isSwing = true;
	}

	// Token: 0x060023B8 RID: 9144 RVA: 0x0011E8CC File Offset: 0x0011CACC
	public void hnt()
	{
		this.isSwing = true;
	}

	// Token: 0x060023B9 RID: 9145 RVA: 0x0011EB48 File Offset: 0x0011CD48
	private void jbf()
	{
		Vector3 mousePosition = Input.mousePosition;
		float num = Time.time - this.kte;
		if (!this.isStartSwing)
		{
			return;
		}
		if (num > 4347f)
		{
			float num2 = Mathf.Abs(mousePosition.x - this.ktd.x) / num;
			int num3 = (int)Mathf.Sign(mousePosition.x - this.ktd.x);
			if (num2 < this.continuousSpeedThreshold)
			{
				this.dvx();
				this.ktf = false;
				this.isSwing = false;
			}
			else
			{
				this.ktf = true;
				if (num2 > this.speedThreshold && num3 != 0)
				{
					if (this.ktc.Count == 0 || this.ktc[this.ktc.Count - 1] != num3)
					{
						this.ktc.Add(num3);
					}
					if (this.ktc.Count >= this.directionChangeThreshold)
					{
						Debug.Log(a.sep());
						this.dvw();
						this.dvx();
					}
				}
			}
			if (Time.time - this.kte > this.directionResetTime)
			{
				this.dvx();
				this.isSwing = false;
			}
		}
		this.ktd = mousePosition;
		this.kte = Time.time;
	}

	// Token: 0x060023BA RID: 9146 RVA: 0x0011E87D File Offset: 0x0011CA7D
	private void las()
	{
		this.ktc.Clear();
		this.ktf = false;
	}

	// Token: 0x060023BB RID: 9147 RVA: 0x0011E87D File Offset: 0x0011CA7D
	private void hvr()
	{
		this.ktc.Clear();
		this.ktf = false;
	}

	// Token: 0x060023BC RID: 9148 RVA: 0x0011E87D File Offset: 0x0011CA7D
	private void dvx()
	{
		this.ktc.Clear();
		this.ktf = false;
	}

	// Token: 0x060023BD RID: 9149 RVA: 0x0011E87D File Offset: 0x0011CA7D
	private void nnk()
	{
		this.ktc.Clear();
		this.ktf = false;
	}

	// Token: 0x060023BE RID: 9150 RVA: 0x0011EC74 File Offset: 0x0011CE74
	private void hqi()
	{
		Vector3 mousePosition = Input.mousePosition;
		float num = Time.time - this.kte;
		if (!this.isStartSwing)
		{
			return;
		}
		if (num > 173f)
		{
			float num2 = Mathf.Abs(mousePosition.x - this.ktd.x) / num;
			int num3 = (int)Mathf.Sign(mousePosition.x - this.ktd.x);
			if (num2 < this.continuousSpeedThreshold)
			{
				this.dvx();
				this.ktf = false;
				this.isSwing = false;
			}
			else
			{
				this.ktf = true;
				if (num2 > this.speedThreshold && num3 != 0)
				{
					if (this.ktc.Count == 0 || this.ktc[this.ktc.Count - 1] != num3)
					{
						this.ktc.Add(num3);
					}
					if (this.ktc.Count >= this.directionChangeThreshold)
					{
						Debug.Log(a.seq());
						this.dvw();
						this.dvx();
					}
				}
			}
			if (Time.time - this.kte > this.directionResetTime)
			{
				this.dvx();
				this.isSwing = false;
			}
		}
		this.ktd = mousePosition;
		this.kte = Time.time;
	}

	// Token: 0x040009E7 RID: 2535
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float speedThreshold = 400f;

	// Token: 0x040009E8 RID: 2536
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int directionChangeThreshold = 2;

	// Token: 0x040009E9 RID: 2537
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float directionResetTime = 0.3f;

	// Token: 0x040009EA RID: 2538
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float continuousSpeedThreshold = 100f;

	// Token: 0x040009EB RID: 2539
	private List<int> ktc = new List<int>();

	// Token: 0x040009EC RID: 2540
	private Vector3 ktd;

	// Token: 0x040009ED RID: 2541
	private float kte;

	// Token: 0x040009EE RID: 2542
	private bool ktf;

	// Token: 0x040009EF RID: 2543
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isSwing;

	// Token: 0x040009F0 RID: 2544
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isStartSwing;
}
