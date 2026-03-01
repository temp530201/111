using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003FD RID: 1021
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the shadow bias of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetShadowBias : Action
	{
		// Token: 0x060042CC RID: 17100 RVA: 0x001B6C9C File Offset: 0x001B4E9C
		public virtual void mxe()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042CD RID: 17101 RVA: 0x001B6CDC File Offset: 0x001B4EDC
		public virtual TaskStatus iid()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.yde());
				return TaskStatus.Failure;
			}
			this.light.shadowBias = this.shadowBias.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x001B6D0F File Offset: 0x001B4F0F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.shadowBias = 0f;
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x001B6D28 File Offset: 0x001B4F28
		public virtual void nng()
		{
			this.targetGameObject = null;
			this.shadowBias = 317f;
		}

		// Token: 0x060042D1 RID: 17105 RVA: 0x001B6D41 File Offset: 0x001B4F41
		public virtual void bih()
		{
			this.targetGameObject = null;
			this.shadowBias = -3581f;
		}

		// Token: 0x060042D2 RID: 17106 RVA: 0x001B6D5C File Offset: 0x001B4F5C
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

		// Token: 0x060042D3 RID: 17107 RVA: 0x001B6D9C File Offset: 0x001B4F9C
		public virtual void jvj()
		{
			this.targetGameObject = null;
			this.shadowBias = -4106f;
		}

		// Token: 0x060042D4 RID: 17108 RVA: 0x001B6DB5 File Offset: 0x001B4FB5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.shadowBias = this.shadowBias.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042D5 RID: 17109 RVA: 0x001B6DE8 File Offset: 0x001B4FE8
		public virtual void nqn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400145E RID: 5214
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400145F RID: 5215
		[Tooltip("The shadow bias to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat shadowBias;

		// Token: 0x04001460 RID: 5216
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001461 RID: 5217
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
