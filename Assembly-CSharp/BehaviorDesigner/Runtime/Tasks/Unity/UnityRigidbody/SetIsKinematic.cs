using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000384 RID: 900
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Sets the is kinematic value of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetIsKinematic : Action
	{
		// Token: 0x06003ECC RID: 16076 RVA: 0x001AC9F0 File Offset: 0x001AABF0
		public virtual void dom()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003ECD RID: 16077 RVA: 0x001ACA30 File Offset: 0x001AAC30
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

		// Token: 0x06003ECE RID: 16078 RVA: 0x001ACA70 File Offset: 0x001AAC70
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x06003ECF RID: 16079 RVA: 0x001ACA85 File Offset: 0x001AAC85
		public virtual TaskStatus dcg()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxh());
				return TaskStatus.Failure;
			}
			this.rigidbody.isKinematic = this.isKinematic.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003ED0 RID: 16080 RVA: 0x001ACA70 File Offset: 0x001AAC70
		public virtual void bqu()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x06003ED1 RID: 16081 RVA: 0x001ACAB8 File Offset: 0x001AACB8
		public virtual void fwc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003ED3 RID: 16083 RVA: 0x001ACA70 File Offset: 0x001AAC70
		public virtual void euh()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x001ACAF8 File Offset: 0x001AACF8
		public virtual TaskStatus gwp()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxi());
				return TaskStatus.Failure;
			}
			this.rigidbody.isKinematic = this.isKinematic.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003ED5 RID: 16085 RVA: 0x001ACB2B File Offset: 0x001AAD2B
		public virtual TaskStatus jfc()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxj());
				return TaskStatus.Failure;
			}
			this.rigidbody.isKinematic = this.isKinematic.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003ED6 RID: 16086 RVA: 0x001ACB5E File Offset: 0x001AAD5E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.isKinematic = this.isKinematic.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040012A4 RID: 4772
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012A5 RID: 4773
		[Tooltip("The is kinematic value of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool isKinematic;

		// Token: 0x040012A6 RID: 4774
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x040012A7 RID: 4775
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
