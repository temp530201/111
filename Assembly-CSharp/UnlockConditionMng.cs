using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200015E RID: 350
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UnlockConditionMng : MonoBehaviour
{
	// Token: 0x06001BD6 RID: 7126 RVA: 0x000E8534 File Offset: 0x000E6734
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void AddCondition(string monsterId, string conditionId)
	{
		UnlockConditionMng.fa fa = new UnlockConditionMng.fa();
		fa.klm = monsterId;
		UnlockCondition.Unit_Condition unit_Condition = new UnlockCondition.Unit_Condition();
		unit_Condition.condition_id = conditionId;
		if (this.dce(fa.klm) == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.mno(),
				fa.klm,
				a.bl(),
				conditionId,
				a.mnp()
			}));
			UnlockCondition.MonsterUnlockData monsterUnlockData = new UnlockCondition.MonsterUnlockData();
			monsterUnlockData.monster_id = fa.klm;
			if (this.unlockCondition.monsterUnlockDataList.Find(new Predicate<UnlockCondition.MonsterUnlockData>(fa.dca)) == null)
			{
				this.unlockCondition.monsterUnlockDataList.Add(monsterUnlockData);
				Debug.Log(a.mno() + fa.klm + a.bl() + conditionId);
			}
			monsterUnlockData.conditions.Add(unit_Condition);
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x000E860B File Offset: 0x000E680B
	// (set) Token: 0x06001BE2 RID: 7138 RVA: 0x000E86C8 File Offset: 0x000E68C8
	public static UnlockConditionMng kln { get; private set; }

	// Token: 0x06001BD8 RID: 7128 RVA: 0x000E8614 File Offset: 0x000E6814
	public UnlockCondition.Unit_Condition dcd(string a, string b)
	{
		foreach (UnlockCondition.MonsterUnlockData monsterUnlockData in this.unlockCondition.monsterUnlockDataList)
		{
			foreach (UnlockCondition.Unit_Condition unit_Condition in monsterUnlockData.conditions)
			{
				if (unit_Condition.condition_id == a && monsterUnlockData.monster_id == b)
				{
					return unit_Condition;
				}
			}
		}
		return null;
	}

	// Token: 0x06001BD9 RID: 7129 RVA: 0x000E86C8 File Offset: 0x000E68C8
	[CompilerGenerated]
	private static void mlm(UnlockConditionMng a)
	{
		UnlockConditionMng.<kln>k__BackingField = a;
	}

	// Token: 0x06001BDA RID: 7130 RVA: 0x000E86D0 File Offset: 0x000E68D0
	public UnlockCondition.Unit_Condition ec(string a, string b)
	{
		foreach (UnlockCondition.MonsterUnlockData monsterUnlockData in this.unlockCondition.monsterUnlockDataList)
		{
			foreach (UnlockCondition.Unit_Condition unit_Condition in monsterUnlockData.conditions)
			{
				if (unit_Condition.condition_id == a && monsterUnlockData.monster_id == b)
				{
					return unit_Condition;
				}
			}
		}
		return null;
	}

	// Token: 0x06001BDB RID: 7131 RVA: 0x000E8784 File Offset: 0x000E6984
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (UnlockConditionMng.kln == null)
		{
			UnlockConditionMng.kln = this;
		}
		this.unlockCondition = base.GetComponent<UnlockCondition>();
	}

	// Token: 0x06001BDD RID: 7133 RVA: 0x000E87A8 File Offset: 0x000E69A8
	public void dqs(string monsterId, string conditionId)
	{
		UnlockConditionMng.fa fa = new UnlockConditionMng.fa();
		fa.klm = monsterId;
		UnlockCondition.Unit_Condition unit_Condition = new UnlockCondition.Unit_Condition();
		unit_Condition.condition_id = conditionId;
		if (this.dce(fa.klm) == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.mnq(),
				fa.klm,
				a.mnr(),
				conditionId,
				a.mns()
			}));
			UnlockCondition.MonsterUnlockData monsterUnlockData = new UnlockCondition.MonsterUnlockData();
			monsterUnlockData.monster_id = fa.klm;
			if (this.unlockCondition.monsterUnlockDataList.Find(new Predicate<UnlockCondition.MonsterUnlockData>(fa.dca)) == null)
			{
				this.unlockCondition.monsterUnlockDataList.Add(monsterUnlockData);
				Debug.Log(a.mnt() + fa.klm + a.mnu() + conditionId);
			}
			monsterUnlockData.conditions.Add(unit_Condition);
		}
	}

	// Token: 0x06001BDE RID: 7134 RVA: 0x000E8880 File Offset: 0x000E6A80
	public void oqe(string monsterId, string conditionId)
	{
		UnlockConditionMng.fa fa = new UnlockConditionMng.fa();
		fa.klm = monsterId;
		UnlockCondition.Unit_Condition unit_Condition = new UnlockCondition.Unit_Condition();
		unit_Condition.condition_id = conditionId;
		if (this.dce(fa.klm) == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.mnv(),
				fa.klm,
				a.mnw(),
				conditionId,
				a.mnx()
			}));
			UnlockCondition.MonsterUnlockData monsterUnlockData = new UnlockCondition.MonsterUnlockData();
			monsterUnlockData.monster_id = fa.klm;
			if (this.unlockCondition.monsterUnlockDataList.Find(new Predicate<UnlockCondition.MonsterUnlockData>(fa.dca)) == null)
			{
				this.unlockCondition.monsterUnlockDataList.Add(monsterUnlockData);
				Debug.Log(a.mny() + fa.klm + a.mnz() + conditionId);
			}
			monsterUnlockData.conditions.Add(unit_Condition);
		}
	}

	// Token: 0x06001BDF RID: 7135 RVA: 0x000E8958 File Offset: 0x000E6B58
	public void iqm(string monsterId, string conditionId)
	{
		UnlockConditionMng.fa fa = new UnlockConditionMng.fa();
		fa.klm = monsterId;
		UnlockCondition.Unit_Condition unit_Condition = new UnlockCondition.Unit_Condition();
		unit_Condition.condition_id = conditionId;
		if (this.dce(fa.klm) == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.moa(),
				fa.klm,
				a.mob(),
				conditionId,
				a.moc()
			}));
			UnlockCondition.MonsterUnlockData monsterUnlockData = new UnlockCondition.MonsterUnlockData();
			monsterUnlockData.monster_id = fa.klm;
			if (this.unlockCondition.monsterUnlockDataList.Find(new Predicate<UnlockCondition.MonsterUnlockData>(fa.dca)) == null)
			{
				this.unlockCondition.monsterUnlockDataList.Add(monsterUnlockData);
				Debug.Log(a.mod() + fa.klm + a.moe() + conditionId);
			}
			monsterUnlockData.conditions.Add(unit_Condition);
		}
	}

	// Token: 0x06001BE0 RID: 7136 RVA: 0x000E8A30 File Offset: 0x000E6C30
	public UnlockCondition.MonsterUnlockData eat(string a)
	{
		foreach (UnlockCondition.MonsterUnlockData monsterUnlockData in this.unlockCondition.monsterUnlockDataList)
		{
			if (monsterUnlockData.monster_id == a)
			{
				return monsterUnlockData;
			}
		}
		return null;
	}

	// Token: 0x06001BE1 RID: 7137 RVA: 0x000E8A98 File Offset: 0x000E6C98
	public void ncj(string monsterId, string conditionId)
	{
		UnlockConditionMng.fa fa = new UnlockConditionMng.fa();
		fa.klm = monsterId;
		UnlockCondition.Unit_Condition unit_Condition = new UnlockCondition.Unit_Condition();
		unit_Condition.condition_id = conditionId;
		if (this.dce(fa.klm) == null)
		{
			Debug.Log(string.Concat(new string[]
			{
				a.mof(),
				fa.klm,
				a.mog(),
				conditionId,
				a.moh()
			}));
			UnlockCondition.MonsterUnlockData monsterUnlockData = new UnlockCondition.MonsterUnlockData();
			monsterUnlockData.monster_id = fa.klm;
			if (this.unlockCondition.monsterUnlockDataList.Find(new Predicate<UnlockCondition.MonsterUnlockData>(fa.dca)) == null)
			{
				this.unlockCondition.monsterUnlockDataList.Add(monsterUnlockData);
				Debug.Log(a.moi() + fa.klm + a.moj() + conditionId);
			}
			monsterUnlockData.conditions.Add(unit_Condition);
		}
	}

	// Token: 0x06001BE3 RID: 7139 RVA: 0x000E8B70 File Offset: 0x000E6D70
	public UnlockCondition.MonsterUnlockData dce(string a)
	{
		foreach (UnlockCondition.MonsterUnlockData monsterUnlockData in this.unlockCondition.monsterUnlockDataList)
		{
			if (monsterUnlockData.monster_id == a)
			{
				return monsterUnlockData;
			}
		}
		return null;
	}

	// Token: 0x04000834 RID: 2100
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public UnlockCondition unlockCondition;

	// Token: 0x0200015F RID: 351
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class fa
	{
		// Token: 0x06001BE4 RID: 7140 RVA: 0x000E8BD8 File Offset: 0x000E6DD8
		internal bool dca(UnlockCondition.MonsterUnlockData a)
		{
			return a.monster_id == this.klm;
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x000E8BD8 File Offset: 0x000E6DD8
		internal bool gf(UnlockCondition.MonsterUnlockData a)
		{
			return a.monster_id == this.klm;
		}

		// Token: 0x04000835 RID: 2101
		public string klm;
	}
}
