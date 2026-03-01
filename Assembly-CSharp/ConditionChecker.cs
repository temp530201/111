using System;
using System.Collections.Generic;
using System.Reflection;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000FC RID: 252
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ConditionChecker : MonoBehaviour
{
	// Token: 0x060012C1 RID: 4801 RVA: 0x000AB080 File Offset: 0x000A9280
	private void imp(GameObject a, string b, string c, string[] d)
	{
		Type type = Type.GetType(b);
		if (type == null)
		{
			Debug.LogWarning(a.hxr() + b + a.hxs());
			return;
		}
		MethodInfo method = a.GetComponents(type)[0].GetType().GetMethod(c);
		if (method == null)
		{
			Debug.LogWarning(a.hxt() + c + a.hxu() + b);
			return;
		}
		global::UnityEngine.Object @object = global::UnityEngine.Object.FindObjectOfType(type);
		if (@object == null)
		{
			Debug.LogWarning(a.hxv() + b + a.hxw());
			return;
		}
		ParameterInfo[] parameters = method.GetParameters();
		if (d != null && d.Length != 0)
		{
			object[] array = new object[d.Length];
			for (int i = 0; i < d.Length; i++)
			{
				array[i] = Convert.ChangeType(d[i], parameters[i].ParameterType);
			}
			method.Invoke(@object, array);
			return;
		}
		if (parameters.Length == 0)
		{
			method.Invoke(@object, null);
			return;
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.hxx(),
			c,
			a.hxy(),
			b,
			a.hxz()
		}));
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x000AB1A0 File Offset: 0x000A93A0
	private bool jjk(Condition a)
	{
		float num;
		if (!this.kdx.TryGetValue(a.key, out num))
		{
			Debug.LogWarning(a.hya() + a.key);
			return false;
		}
		string comparison = a.comparison;
		if (comparison == a.hyb())
		{
			return num > a.value;
		}
		if (comparison == a.hyc())
		{
			return num < a.value;
		}
		if (comparison == a.hyd())
		{
			return num >= a.value;
		}
		if (comparison == a.hye())
		{
			return num <= a.value;
		}
		if (comparison == a.hyf())
		{
			return num == a.value;
		}
		if (!(comparison == a.hyg()))
		{
			Debug.LogWarning(a.hyh() + a.comparison);
			return false;
		}
		return num != a.value;
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x000AB28C File Offset: 0x000A948C
	private void cfo(Result[] a)
	{
		foreach (Result result in a)
		{
		}
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x000AB2AD File Offset: 0x000A94AD
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.kdx = new Dictionary<string, float>
		{
			{
				a.hyi(),
				50f
			},
			{
				a.hyj(),
				5f
			}
		};
		this.cfm();
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x000AB2E0 File Offset: 0x000A94E0
	private void cfp(GameObject a, string b, string c, string[] d)
	{
		Type type = Type.GetType(b);
		if (type == null)
		{
			Debug.LogWarning(a.hyk() + b + a.hyl());
			return;
		}
		MethodInfo method = a.GetComponents(type)[0].GetType().GetMethod(c);
		if (method == null)
		{
			Debug.LogWarning(a.hym() + c + a.hyn() + b);
			return;
		}
		global::UnityEngine.Object @object = global::UnityEngine.Object.FindObjectOfType(type);
		if (@object == null)
		{
			Debug.LogWarning(a.hyo() + b + a.hyl());
			return;
		}
		ParameterInfo[] parameters = method.GetParameters();
		if (d != null && d.Length != 0)
		{
			object[] array = new object[d.Length];
			for (int i = 0; i < d.Length; i++)
			{
				array[i] = Convert.ChangeType(d[i], parameters[i].ParameterType);
			}
			method.Invoke(@object, array);
			return;
		}
		if (parameters.Length == 0)
		{
			method.Invoke(@object, null);
			return;
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.hym(),
			c,
			a.hyp(),
			b,
			a.hyq()
		}));
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x000AB400 File Offset: 0x000A9600
	private bool vo(Condition a)
	{
		float num;
		if (!this.kdx.TryGetValue(a.key, out num))
		{
			Debug.LogWarning(a.hyr() + a.key);
			return false;
		}
		string comparison = a.comparison;
		if (comparison == a.hys())
		{
			return num > a.value;
		}
		if (comparison == a.hyt())
		{
			return num < a.value;
		}
		if (comparison == a.hyu())
		{
			return num >= a.value;
		}
		if (comparison == a.hyv())
		{
			return num <= a.value;
		}
		if (comparison == a.hyw())
		{
			return num == a.value;
		}
		if (!(comparison == a.hyx()))
		{
			Debug.LogWarning(a.hyy() + a.comparison);
			return false;
		}
		return num != a.value;
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x000AB4EC File Offset: 0x000A96EC
	private bool cfn(Condition a)
	{
		float num;
		if (!this.kdx.TryGetValue(a.key, out num))
		{
			Debug.LogWarning(a.hyz() + a.key);
			return false;
		}
		string comparison = a.comparison;
		if (comparison == a.dgz())
		{
			return num > a.value;
		}
		if (comparison == a.hza())
		{
			return num < a.value;
		}
		if (comparison == a.hzb())
		{
			return num >= a.value;
		}
		if (comparison == a.hzc())
		{
			return num <= a.value;
		}
		if (comparison == a.hzd())
		{
			return num == a.value;
		}
		if (!(comparison == a.hze()))
		{
			Debug.LogWarning(a.hzf() + a.comparison);
			return false;
		}
		return num != a.value;
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x000AB5D8 File Offset: 0x000A97D8
	private void bdo(GameObject a, string b, string c, string[] d)
	{
		Type type = Type.GetType(b);
		if (type == null)
		{
			Debug.LogWarning(a.hzg() + b + a.hzh());
			return;
		}
		MethodInfo method = a.GetComponents(type)[0].GetType().GetMethod(c);
		if (method == null)
		{
			Debug.LogWarning(a.hzi() + c + a.hzj() + b);
			return;
		}
		global::UnityEngine.Object @object = global::UnityEngine.Object.FindObjectOfType(type);
		if (@object == null)
		{
			Debug.LogWarning(a.hzk() + b + a.hzl());
			return;
		}
		ParameterInfo[] parameters = method.GetParameters();
		if (d != null && d.Length != 0)
		{
			object[] array = new object[d.Length];
			for (int i = 0; i < d.Length; i++)
			{
				array[i] = Convert.ChangeType(d[i], parameters[i].ParameterType);
			}
			method.Invoke(@object, array);
			return;
		}
		if (parameters.Length == 0)
		{
			method.Invoke(@object, null);
			return;
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.hzm(),
			c,
			a.hzn(),
			b,
			a.hzo()
		}));
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x000AB6F8 File Offset: 0x000A98F8
	private void cfm()
	{
		foreach (ConditionResultEntry conditionResultEntry in this.conditionResultLoader.conditionResultEntries)
		{
			bool flag = true;
			foreach (Condition condition in conditionResultEntry.conditions)
			{
				if (!this.cfn(condition))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				this.cfo(conditionResultEntry.results);
			}
		}
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x000AB788 File Offset: 0x000A9988
	private void ica()
	{
		foreach (ConditionResultEntry conditionResultEntry in this.conditionResultLoader.conditionResultEntries)
		{
			bool flag = true;
			foreach (Condition condition in conditionResultEntry.conditions)
			{
				if (!this.cfn(condition))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				this.cfo(conditionResultEntry.results);
			}
		}
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x000AB818 File Offset: 0x000A9A18
	private void nn()
	{
		foreach (ConditionResultEntry conditionResultEntry in this.conditionResultLoader.conditionResultEntries)
		{
			bool flag = true;
			foreach (Condition condition in conditionResultEntry.conditions)
			{
				if (!this.cfn(condition))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				this.cfo(conditionResultEntry.results);
			}
		}
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x000AB8A8 File Offset: 0x000A9AA8
	private void gni()
	{
		this.kdx = new Dictionary<string, float>
		{
			{
				a.hzp(),
				5890f
			},
			{
				a.hzq(),
				2621f
			}
		};
		this.cfm();
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x000AB8DC File Offset: 0x000A9ADC
	private void fyt(GameObject a, string b, string c, string[] d)
	{
		Type type = Type.GetType(b);
		if (type == null)
		{
			Debug.LogWarning(a.hzr() + b + a.hzs());
			return;
		}
		MethodInfo method = a.GetComponents(type)[0].GetType().GetMethod(c);
		if (method == null)
		{
			Debug.LogWarning(a.hzt() + c + a.hzu() + b);
			return;
		}
		global::UnityEngine.Object @object = global::UnityEngine.Object.FindObjectOfType(type);
		if (@object == null)
		{
			Debug.LogWarning(a.hzv() + b + a.hzw());
			return;
		}
		ParameterInfo[] parameters = method.GetParameters();
		if (d != null && d.Length != 0)
		{
			object[] array = new object[d.Length];
			for (int i = 0; i < d.Length; i++)
			{
				array[i] = Convert.ChangeType(d[i], parameters[i].ParameterType);
			}
			method.Invoke(@object, array);
			return;
		}
		if (parameters.Length == 0)
		{
			method.Invoke(@object, null);
			return;
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			a.hzx(),
			c,
			a.hzy(),
			b,
			a.hzz()
		}));
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x000AB9FC File Offset: 0x000A9BFC
	private void kjq()
	{
		foreach (ConditionResultEntry conditionResultEntry in this.conditionResultLoader.conditionResultEntries)
		{
			bool flag = true;
			foreach (Condition condition in conditionResultEntry.conditions)
			{
				if (!this.cfn(condition))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				this.cfo(conditionResultEntry.results);
			}
		}
	}

	// Token: 0x0400058A RID: 1418
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public ConditionResultLoader conditionResultLoader;

	// Token: 0x0400058B RID: 1419
	private Dictionary<string, float> kdx;
}
