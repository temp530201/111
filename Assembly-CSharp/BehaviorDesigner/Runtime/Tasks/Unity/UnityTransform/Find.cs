using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002F5 RID: 757
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Finds a transform by name. Returns success if an object is found.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Find : Action
	{
		// Token: 0x060039BB RID: 14779 RVA: 0x001A1718 File Offset: 0x0019F918
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x001A1758 File Offset: 0x0019F958
		public virtual void kxy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x001A1798 File Offset: 0x0019F998
		public virtual void kuv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039BF RID: 14783 RVA: 0x001A17D8 File Offset: 0x0019F9D8
		public virtual TaskStatus nq()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpd());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.Find(this.transformName.Value);
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x001A1836 File Offset: 0x0019FA36
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.transformName = null;
			this.storeValue = null;
		}

		// Token: 0x060039C1 RID: 14785 RVA: 0x001A1836 File Offset: 0x0019FA36
		public virtual void mjg()
		{
			this.targetGameObject = null;
			this.transformName = null;
			this.storeValue = null;
		}

		// Token: 0x060039C2 RID: 14786 RVA: 0x001A1850 File Offset: 0x0019FA50
		public virtual void heh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x001A1890 File Offset: 0x0019FA90
		public virtual TaskStatus eyp()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpe());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.Find(this.transformName.Value);
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x001A18F0 File Offset: 0x0019FAF0
		public virtual TaskStatus dhh()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.Find(this.transformName.Value);
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x001A1950 File Offset: 0x0019FB50
		public virtual void cro()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x001A1836 File Offset: 0x0019FA36
		public virtual void htt()
		{
			this.targetGameObject = null;
			this.transformName = null;
			this.storeValue = null;
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x001A1836 File Offset: 0x0019FA36
		public virtual void ihs()
		{
			this.targetGameObject = null;
			this.transformName = null;
			this.storeValue = null;
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x001A1990 File Offset: 0x0019FB90
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.Find(this.transformName.Value);
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x040010BB RID: 4283
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010BC RID: 4284
		[Tooltip("The transform name to find")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString transformName;

		// Token: 0x040010BD RID: 4285
		[Tooltip("The object found by name")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform storeValue;

		// Token: 0x040010BE RID: 4286
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010BF RID: 4287
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
