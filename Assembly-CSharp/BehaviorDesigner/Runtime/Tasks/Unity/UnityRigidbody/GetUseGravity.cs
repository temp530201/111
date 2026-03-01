using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000378 RID: 888
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Stores the use gravity value of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetUseGravity : Action
	{
		// Token: 0x06003E5B RID: 15963 RVA: 0x001AB9F3 File Offset: 0x001A9BF3
		public virtual TaskStatus grb()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwo());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.useGravity;
			return TaskStatus.Success;
		}

		// Token: 0x06003E5C RID: 15964 RVA: 0x001ABA26 File Offset: 0x001A9C26
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.useGravity;
			return TaskStatus.Success;
		}

		// Token: 0x06003E5D RID: 15965 RVA: 0x001ABA59 File Offset: 0x001A9C59
		public virtual void et()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E5E RID: 15966 RVA: 0x001ABA70 File Offset: 0x001A9C70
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

		// Token: 0x06003E5F RID: 15967 RVA: 0x001ABA59 File Offset: 0x001A9C59
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E60 RID: 15968 RVA: 0x001ABA59 File Offset: 0x001A9C59
		public virtual void enw()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E61 RID: 15969 RVA: 0x001ABA59 File Offset: 0x001A9C59
		public virtual void obf()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x06003E63 RID: 15971 RVA: 0x001ABA59 File Offset: 0x001A9C59
		public virtual void fqn()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x04001276 RID: 4726
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001277 RID: 4727
		[Tooltip("The use gravity value of the Rigidbody")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;

		// Token: 0x04001278 RID: 4728
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001279 RID: 4729
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
