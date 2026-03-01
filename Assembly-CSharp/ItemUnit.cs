using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000DC RID: 220
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class ItemUnit
{
	// Token: 0x06001147 RID: 4423 RVA: 0x000A273B File Offset: 0x000A093B
	public ItemUnit(string itemID, int Quantity, Vector3 position, string monster_id, string decorateId = "")
	{
		this.itemID = itemID;
		this.Quantity = Quantity;
		this.position = position;
		this.monster_id = monster_id;
		this.drop_time = GameTime.kek;
		this.decorateId = decorateId;
	}

	// Token: 0x040004E5 RID: 1253
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string itemID;

	// Token: 0x040004E6 RID: 1254
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int Quantity;

	// Token: 0x040004E7 RID: 1255
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string monster_id;

	// Token: 0x040004E8 RID: 1256
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public double drop_time;

	// Token: 0x040004E9 RID: 1257
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Vector3 position;

	// Token: 0x040004EA RID: 1258
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool is_pick;

	// Token: 0x040004EB RID: 1259
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string decorateId;
}
