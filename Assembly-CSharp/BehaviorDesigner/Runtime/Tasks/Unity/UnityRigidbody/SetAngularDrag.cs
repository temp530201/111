using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x0200037E RID: 894
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Sets the angular drag of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetAngularDrag : Action
	{
		// Token: 0x06003E92 RID: 16018 RVA: 0x001AC0FC File Offset: 0x001AA2FC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.angularDrag = this.angularDrag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x001AC12F File Offset: 0x001AA32F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.angularDrag = 0f;
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x001AC148 File Offset: 0x001AA348
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x001AC188 File Offset: 0x001AA388
		public virtual void kym()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400128C RID: 4748
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400128D RID: 4749
		[Tooltip("The angular drag of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat angularDrag;

		// Token: 0x0400128E RID: 4750
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x0400128F RID: 4751
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
