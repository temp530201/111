using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000389 RID: 905
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Sets the velocity of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetVelocity : Action
	{
		// Token: 0x06003EFF RID: 16127 RVA: 0x001AD178 File Offset: 0x001AB378
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.velocity = Vector3.zero;
		}

		// Token: 0x06003F00 RID: 16128 RVA: 0x001AD191 File Offset: 0x001AB391
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.velocity = this.velocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x001AD1C4 File Offset: 0x001AB3C4
		public virtual TaskStatus jau()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxp());
				return TaskStatus.Failure;
			}
			this.rigidbody.velocity = this.velocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x001AD1F8 File Offset: 0x001AB3F8
		public virtual void fub()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x001AD178 File Offset: 0x001AB378
		public virtual void goe()
		{
			this.targetGameObject = null;
			this.velocity = Vector3.zero;
		}

		// Token: 0x06003F04 RID: 16132 RVA: 0x001AD238 File Offset: 0x001AB438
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

		// Token: 0x06003F05 RID: 16133 RVA: 0x001AD278 File Offset: 0x001AB478
		public virtual void iwh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F06 RID: 16134 RVA: 0x001AD2B8 File Offset: 0x001AB4B8
		public virtual void egr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040012B8 RID: 4792
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012B9 RID: 4793
		[Tooltip("The velocity of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 velocity;

		// Token: 0x040012BA RID: 4794
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x040012BB RID: 4795
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
