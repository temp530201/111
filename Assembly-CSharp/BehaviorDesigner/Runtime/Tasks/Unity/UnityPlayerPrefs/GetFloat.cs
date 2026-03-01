using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x0200039C RID: 924
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Stores the value with the specified key from the PlayerPrefs.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetFloat : Action
	{
		// Token: 0x06003F9A RID: 16282 RVA: 0x001AE344 File Offset: 0x001AC544
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = PlayerPrefs.GetFloat(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x001AE36D File Offset: 0x001AC56D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = a.s();
			this.defaultValue = 0f;
			this.storeResult = 0f;
		}

		// Token: 0x06003F9D RID: 16285 RVA: 0x001AE39F File Offset: 0x001AC59F
		public virtual void py()
		{
			this.key = a.xye();
			this.defaultValue = -6225f;
			this.storeResult = -2975f;
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x001AE344 File Offset: 0x001AC544
		public virtual TaskStatus dbu()
		{
			this.storeResult.Value = PlayerPrefs.GetFloat(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x001AE3D1 File Offset: 0x001AC5D1
		public virtual void fnw()
		{
			this.key = a.xyf();
			this.defaultValue = -7329f;
			this.storeResult = 2628f;
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x001AE344 File Offset: 0x001AC544
		public virtual TaskStatus my()
		{
			this.storeResult.Value = PlayerPrefs.GetFloat(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x001AE344 File Offset: 0x001AC544
		public virtual TaskStatus osl()
		{
			this.storeResult.Value = PlayerPrefs.GetFloat(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040012ED RID: 4845
		[Tooltip("The key to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString key;

		// Token: 0x040012EE RID: 4846
		[Tooltip("The default value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat defaultValue;

		// Token: 0x040012EF RID: 4847
		[Tooltip("The value retrieved from the PlayerPrefs")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
