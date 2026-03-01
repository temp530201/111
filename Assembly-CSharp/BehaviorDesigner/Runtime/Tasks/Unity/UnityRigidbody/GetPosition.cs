using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000376 RID: 886
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Stores the position of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetPosition : Action
	{
		// Token: 0x06003E44 RID: 15940 RVA: 0x001AB64C File Offset: 0x001A984C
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

		// Token: 0x06003E45 RID: 15941 RVA: 0x001AB68C File Offset: 0x001A988C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003E46 RID: 15942 RVA: 0x001AB6A5 File Offset: 0x001A98A5
		public virtual TaskStatus kzp()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwk());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003E48 RID: 15944 RVA: 0x001AB6D8 File Offset: 0x001A98D8
		public virtual void hzi()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E49 RID: 15945 RVA: 0x001AB718 File Offset: 0x001A9918
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003E4A RID: 15946 RVA: 0x001AB74B File Offset: 0x001A994B
		public virtual TaskStatus ede()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwl());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003E4B RID: 15947 RVA: 0x001AB780 File Offset: 0x001A9980
		public virtual void gcd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E4C RID: 15948 RVA: 0x001AB7C0 File Offset: 0x001A99C0
		public virtual void kma()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003E4D RID: 15949 RVA: 0x001AB800 File Offset: 0x001A9A00
		public virtual TaskStatus mxb()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xwm());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.position;
			return TaskStatus.Success;
		}

		// Token: 0x06003E4E RID: 15950 RVA: 0x001AB834 File Offset: 0x001A9A34
		public virtual void oot()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400126E RID: 4718
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400126F RID: 4719
		[Tooltip("The position of the Rigidbody")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x04001270 RID: 4720
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x04001271 RID: 4721
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
