using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003FE RID: 1022
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the shadow type of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetShadows : Action
	{
		// Token: 0x060042D7 RID: 17111 RVA: 0x001B6E28 File Offset: 0x001B5028
		public virtual TaskStatus bkn()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ydf());
				return TaskStatus.Failure;
			}
			this.light.shadows = this.shadows;
			return TaskStatus.Success;
		}

		// Token: 0x060042D8 RID: 17112 RVA: 0x001B6E56 File Offset: 0x001B5056
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060042D9 RID: 17113 RVA: 0x001B6E60 File Offset: 0x001B5060
		public virtual void ler()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042DA RID: 17114 RVA: 0x001B6EA0 File Offset: 0x001B50A0
		public virtual TaskStatus hyh()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ydg());
				return TaskStatus.Failure;
			}
			this.light.shadows = this.shadows;
			return TaskStatus.Success;
		}

		// Token: 0x060042DB RID: 17115 RVA: 0x001B6ECE File Offset: 0x001B50CE
		public virtual TaskStatus fwe()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ydh());
				return TaskStatus.Failure;
			}
			this.light.shadows = this.shadows;
			return TaskStatus.Success;
		}

		// Token: 0x060042DC RID: 17116 RVA: 0x001B6EFC File Offset: 0x001B50FC
		public virtual void glg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042DD RID: 17117 RVA: 0x001B6F3C File Offset: 0x001B513C
		public virtual void iac()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x001B6F7C File Offset: 0x001B517C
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

		// Token: 0x060042DF RID: 17119 RVA: 0x001B6FBC File Offset: 0x001B51BC
		public virtual TaskStatus mud()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ydi());
				return TaskStatus.Failure;
			}
			this.light.shadows = this.shadows;
			return TaskStatus.Success;
		}

		// Token: 0x060042E0 RID: 17120 RVA: 0x001B6FEA File Offset: 0x001B51EA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.shadows = this.shadows;
			return TaskStatus.Success;
		}

		// Token: 0x060042E1 RID: 17121 RVA: 0x001B7018 File Offset: 0x001B5218
		public virtual void opw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001462 RID: 5218
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001463 RID: 5219
		[Tooltip("The shadow type to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public LightShadows shadows;

		// Token: 0x04001464 RID: 5220
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001465 RID: 5221
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
