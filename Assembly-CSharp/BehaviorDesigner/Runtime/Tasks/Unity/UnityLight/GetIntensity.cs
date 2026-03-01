using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003F2 RID: 1010
	[TaskCategory("Unity/Light")]
	[TaskDescription("Stores the intensity of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetIntensity : Action
	{
		// Token: 0x06004263 RID: 16995 RVA: 0x001B5C1C File Offset: 0x001B3E1C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.light.intensity;
			return TaskStatus.Success;
		}

		// Token: 0x06004265 RID: 16997 RVA: 0x001B5C4F File Offset: 0x001B3E4F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06004266 RID: 16998 RVA: 0x001B5C68 File Offset: 0x001B3E68
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004267 RID: 16999 RVA: 0x001B5CA8 File Offset: 0x001B3EA8
		public virtual TaskStatus fek()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ych());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.light.intensity;
			return TaskStatus.Success;
		}

		// Token: 0x06004268 RID: 17000 RVA: 0x001B5CDB File Offset: 0x001B3EDB
		public virtual TaskStatus gbs()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.yci());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.light.intensity;
			return TaskStatus.Success;
		}

		// Token: 0x06004269 RID: 17001 RVA: 0x001B5D0E File Offset: 0x001B3F0E
		public virtual void gis()
		{
			this.targetGameObject = null;
			this.storeValue = 9979f;
		}

		// Token: 0x0600426A RID: 17002 RVA: 0x001B5D27 File Offset: 0x001B3F27
		public virtual TaskStatus hdv()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.light.intensity;
			return TaskStatus.Success;
		}

		// Token: 0x0600426B RID: 17003 RVA: 0x001B5D5A File Offset: 0x001B3F5A
		public virtual void jeb()
		{
			this.targetGameObject = null;
			this.storeValue = 1890f;
		}

		// Token: 0x04001432 RID: 5170
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001433 RID: 5171
		[RequiredField]
		[Tooltip("The intensity to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001434 RID: 5172
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001435 RID: 5173
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
