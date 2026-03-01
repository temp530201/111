using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x02000382 RID: 898
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Sets the drag of the Rigidbody. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetDrag : Action
	{
		// Token: 0x06003EB7 RID: 16055 RVA: 0x001AC662 File Offset: 0x001AA862
		public virtual TaskStatus oed()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxd());
				return TaskStatus.Failure;
			}
			this.rigidbody.drag = this.drag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EB9 RID: 16057 RVA: 0x001AC695 File Offset: 0x001AA895
		public virtual void eiz()
		{
			this.targetGameObject = null;
			this.drag = 7209f;
		}

		// Token: 0x06003EBA RID: 16058 RVA: 0x001AC6B0 File Offset: 0x001AA8B0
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

		// Token: 0x06003EBB RID: 16059 RVA: 0x001AC6F0 File Offset: 0x001AA8F0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			this.rigidbody.drag = this.drag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x001AC723 File Offset: 0x001AA923
		public virtual TaskStatus csu()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxe());
				return TaskStatus.Failure;
			}
			this.rigidbody.drag = this.drag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x001AC756 File Offset: 0x001AA956
		public virtual void iis()
		{
			this.targetGameObject = null;
			this.drag = -7620f;
		}

		// Token: 0x06003EBE RID: 16062 RVA: 0x001AC76F File Offset: 0x001AA96F
		public virtual TaskStatus far()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxf());
				return TaskStatus.Failure;
			}
			this.rigidbody.drag = this.drag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EBF RID: 16063 RVA: 0x001AC7A2 File Offset: 0x001AA9A2
		public virtual TaskStatus los()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xxg());
				return TaskStatus.Failure;
			}
			this.rigidbody.drag = this.drag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x001AC7D5 File Offset: 0x001AA9D5
		public virtual void nfk()
		{
			this.targetGameObject = null;
			this.drag = -7909f;
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x001AC7EE File Offset: 0x001AA9EE
		public virtual void fsa()
		{
			this.targetGameObject = null;
			this.drag = -4676f;
		}

		// Token: 0x06003EC2 RID: 16066 RVA: 0x001AC808 File Offset: 0x001AAA08
		public virtual void ncz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x001AC848 File Offset: 0x001AAA48
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.drag = 0f;
		}

		// Token: 0x0400129C RID: 4764
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400129D RID: 4765
		[Tooltip("The drag of the Rigidbody")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat drag;

		// Token: 0x0400129E RID: 4766
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x0400129F RID: 4767
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
