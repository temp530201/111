using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003FF RID: 1023
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the shadow strength of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetShadowSoftnessStrength : Action
	{
		// Token: 0x060042E2 RID: 17122 RVA: 0x001B7058 File Offset: 0x001B5258
		public virtual void cmw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042E3 RID: 17123 RVA: 0x001B7098 File Offset: 0x001B5298
		public virtual void jmf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042E4 RID: 17124 RVA: 0x001B70D8 File Offset: 0x001B52D8
		public virtual void juj()
		{
			this.targetGameObject = null;
			this.shadowStrength = -7492f;
		}

		// Token: 0x060042E5 RID: 17125 RVA: 0x001B70F1 File Offset: 0x001B52F1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.shadowStrength = 0f;
		}

		// Token: 0x060042E7 RID: 17127 RVA: 0x001B710C File Offset: 0x001B530C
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

		// Token: 0x060042E8 RID: 17128 RVA: 0x001B714C File Offset: 0x001B534C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.shadowStrength = this.shadowStrength.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042E9 RID: 17129 RVA: 0x001B717F File Offset: 0x001B537F
		public virtual void ief()
		{
			this.targetGameObject = null;
			this.shadowStrength = -8124f;
		}

		// Token: 0x060042EA RID: 17130 RVA: 0x001B7198 File Offset: 0x001B5398
		public virtual void hcp()
		{
			this.targetGameObject = null;
			this.shadowStrength = -4685f;
		}

		// Token: 0x060042EB RID: 17131 RVA: 0x001B71B4 File Offset: 0x001B53B4
		public virtual void myr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001466 RID: 5222
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001467 RID: 5223
		[Tooltip("The shadow strength to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat shadowStrength;

		// Token: 0x04001468 RID: 5224
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001469 RID: 5225
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
