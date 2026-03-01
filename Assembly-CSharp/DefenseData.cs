using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000FE RID: 254
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Class: Obfuscation of ScriptableObjects got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of ScriptableObjects got deactivated by settings.")]
[Serializable]
public class DefenseData : ScriptableObject
{
	// Token: 0x06001336 RID: 4918 RVA: 0x000AE3DC File Offset: 0x000AC5DC
	public void erl()
	{
		this.defenceDataItems = new List<DefenseDataItem>();
		for (int i = 0; i < jq.fvt().Count; i++)
		{
			DefenseDataItem defenseDataItem = new DefenseDataItem();
			defenseDataItem.id = jq.fvt()[i].lss;
			defenseDataItem.monsters = new List<DefenseMonsterData>();
			string[] array = jq.fvt()[i].lst.Split(a.igl(), StringSplitOptions.None);
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split(a.igm(), StringSplitOptions.None);
				if (array2.Length < 3)
				{
					Debug.LogError(string.Format(a.ign(), new object[]
					{
						i,
						j,
						array2.Length,
						array[j]
					}));
				}
				else
				{
					defenseDataItem.monsters.Add(new DefenseMonsterData(array2[0], array2[1], array2[2]));
				}
			}
			defenseDataItem.rate = float.Parse(jq.fvt()[i].lsu);
			defenseDataItem.gen_amount = int.Parse(jq.fvt()[i].lsv);
			defenseDataItem.duration = float.Parse(jq.fvt()[i].lsw);
			defenseDataItem.crystal_hp = int.Parse(jq.fvt()[i].lsx);
			defenseDataItem.drop_id = jq.fvt()[i].lsy;
			defenseDataItem.drop_count = int.Parse(jq.fvt()[i].lsz);
			this.defenceDataItems.Add(defenseDataItem);
		}
	}

	// Token: 0x06001337 RID: 4919 RVA: 0x000AE578 File Offset: 0x000AC778
	public void hfu()
	{
		this.defenceDataItems = new List<DefenseDataItem>();
		for (int i = 0; i < jq.fvt().Count; i++)
		{
			DefenseDataItem defenseDataItem = new DefenseDataItem();
			defenseDataItem.id = jq.fvt()[i].lss;
			defenseDataItem.monsters = new List<DefenseMonsterData>();
			string[] array = jq.fvt()[i].lst.Split(a.igo(), StringSplitOptions.None);
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split(a.igp(), StringSplitOptions.None);
				if (array2.Length < 3)
				{
					Debug.LogError(string.Format(a.igq(), new object[]
					{
						i,
						j,
						array2.Length,
						array[j]
					}));
				}
				else
				{
					defenseDataItem.monsters.Add(new DefenseMonsterData(array2[0], array2[1], array2[2]));
				}
			}
			defenseDataItem.rate = float.Parse(jq.fvt()[i].lsu);
			defenseDataItem.gen_amount = int.Parse(jq.fvt()[i].lsv);
			defenseDataItem.duration = float.Parse(jq.fvt()[i].lsw);
			defenseDataItem.crystal_hp = int.Parse(jq.fvt()[i].lsx);
			defenseDataItem.drop_id = jq.fvt()[i].lsy;
			defenseDataItem.drop_count = int.Parse(jq.fvt()[i].lsz);
			this.defenceDataItems.Add(defenseDataItem);
		}
	}

	// Token: 0x06001338 RID: 4920 RVA: 0x000AE714 File Offset: 0x000AC914
	public DefenseDataItem nak(string a)
	{
		foreach (DefenseDataItem defenseDataItem in this.defenceDataItems)
		{
			if (defenseDataItem.id == a)
			{
				return defenseDataItem;
			}
		}
		return null;
	}

	// Token: 0x06001339 RID: 4921 RVA: 0x000AE778 File Offset: 0x000AC978
	public void niy()
	{
		this.defenceDataItems = new List<DefenseDataItem>();
		for (int i = 0; i < jq.fvt().Count; i++)
		{
			DefenseDataItem defenseDataItem = new DefenseDataItem();
			defenseDataItem.id = jq.fvt()[i].lss;
			defenseDataItem.monsters = new List<DefenseMonsterData>();
			string[] array = jq.fvt()[i].lst.Split(a.igr(), StringSplitOptions.None);
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split(a.igs(), StringSplitOptions.None);
				if (array2.Length < 3)
				{
					Debug.LogError(string.Format(a.igt(), new object[]
					{
						i,
						j,
						array2.Length,
						array[j]
					}));
				}
				else
				{
					defenseDataItem.monsters.Add(new DefenseMonsterData(array2[0], array2[1], array2[2]));
				}
			}
			defenseDataItem.rate = float.Parse(jq.fvt()[i].lsu);
			defenseDataItem.gen_amount = int.Parse(jq.fvt()[i].lsv);
			defenseDataItem.duration = float.Parse(jq.fvt()[i].lsw);
			defenseDataItem.crystal_hp = int.Parse(jq.fvt()[i].lsx);
			defenseDataItem.drop_id = jq.fvt()[i].lsy;
			defenseDataItem.drop_count = int.Parse(jq.fvt()[i].lsz);
			this.defenceDataItems.Add(defenseDataItem);
		}
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x000AE914 File Offset: 0x000ACB14
	public void cgo()
	{
		this.defenceDataItems = new List<DefenseDataItem>();
		for (int i = 0; i < jq.fvt().Count; i++)
		{
			DefenseDataItem defenseDataItem = new DefenseDataItem();
			defenseDataItem.id = jq.fvt()[i].lss;
			defenseDataItem.monsters = new List<DefenseMonsterData>();
			string[] array = jq.fvt()[i].lst.Split(a.fss(), StringSplitOptions.None);
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split(a.gg(), StringSplitOptions.None);
				if (array2.Length < 3)
				{
					Debug.LogError(string.Format(a.igu(), new object[]
					{
						i,
						j,
						array2.Length,
						array[j]
					}));
				}
				else
				{
					defenseDataItem.monsters.Add(new DefenseMonsterData(array2[0], array2[1], array2[2]));
				}
			}
			defenseDataItem.rate = float.Parse(jq.fvt()[i].lsu);
			defenseDataItem.gen_amount = int.Parse(jq.fvt()[i].lsv);
			defenseDataItem.duration = float.Parse(jq.fvt()[i].lsw);
			defenseDataItem.crystal_hp = int.Parse(jq.fvt()[i].lsx);
			defenseDataItem.drop_id = jq.fvt()[i].lsy;
			defenseDataItem.drop_count = int.Parse(jq.fvt()[i].lsz);
			this.defenceDataItems.Add(defenseDataItem);
		}
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x000AEAB0 File Offset: 0x000ACCB0
	public DefenseDataItem cgp(string a)
	{
		foreach (DefenseDataItem defenseDataItem in this.defenceDataItems)
		{
			if (defenseDataItem.id == a)
			{
				return defenseDataItem;
			}
		}
		return null;
	}

	// Token: 0x040005BC RID: 1468
	[NotObfuscatedCause("Is in ScriptableObject and this ScriptableObject gets not obfuscated: Obfuscation of ScriptableObjects got deactivated by settings.")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<DefenseDataItem> defenceDataItems;
}
