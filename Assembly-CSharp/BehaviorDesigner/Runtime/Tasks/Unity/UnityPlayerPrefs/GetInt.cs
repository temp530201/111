using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x0200039D RID: 925
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Stores the value with the specified key from the PlayerPrefs.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetInt : Action
	{
		// Token: 0x06003FA2 RID: 16290 RVA: 0x001AE403 File Offset: 0x001AC603
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = a.s();
			this.defaultValue = 0;
			this.storeResult = 0;
		}

		// Token: 0x06003FA3 RID: 16291 RVA: 0x001AE42D File Offset: 0x001AC62D
		public virtual void ebi()
		{
			this.key = a.xyg();
			this.defaultValue = 0;
			this.storeResult = 0;
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x001AE457 File Offset: 0x001AC657
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = PlayerPrefs.GetInt(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x001AE457 File Offset: 0x001AC657
		public virtual TaskStatus lvg()
		{
			this.storeResult.Value = PlayerPrefs.GetInt(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FA6 RID: 16294 RVA: 0x001AE457 File Offset: 0x001AC657
		public virtual TaskStatus fh()
		{
			this.storeResult.Value = PlayerPrefs.GetInt(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x001AE457 File Offset: 0x001AC657
		public virtual TaskStatus mil()
		{
			this.storeResult.Value = PlayerPrefs.GetInt(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FA9 RID: 16297 RVA: 0x001AE480 File Offset: 0x001AC680
		public virtual void gpw()
		{
			this.key = a.xyh();
			this.defaultValue = 0;
			this.storeResult = 0;
		}

		// Token: 0x06003FAA RID: 16298 RVA: 0x001AE4AA File Offset: 0x001AC6AA
		public virtual void gbl()
		{
			this.key = a.xyi();
			this.defaultValue = 0;
			this.storeResult = 0;
		}

		// Token: 0x06003FAB RID: 16299 RVA: 0x001AE457 File Offset: 0x001AC657
		public virtual TaskStatus jko()
		{
			this.storeResult.Value = PlayerPrefs.GetInt(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040012F0 RID: 4848
		[Tooltip("The key to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString key;

		// Token: 0x040012F1 RID: 4849
		[Tooltip("The default value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt defaultValue;

		// Token: 0x040012F2 RID: 4850
		[Tooltip("The value retrieved from the PlayerPrefs")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeResult;
	}
}
