using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x020002FA RID: 762
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the forward vector of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetForwardVector : Action
	{
		// Token: 0x060039ED RID: 14829 RVA: 0x001A2268 File Offset: 0x001A0468
		public virtual TaskStatus um()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpr());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.forward;
			return TaskStatus.Success;
		}

		// Token: 0x060039EE RID: 14830 RVA: 0x001A229B File Offset: 0x001A049B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.forward;
			return TaskStatus.Success;
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x001A22CE File Offset: 0x001A04CE
		public virtual void kwc()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x001A22E8 File Offset: 0x001A04E8
		public virtual void mae()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x001A2328 File Offset: 0x001A0528
		public virtual void cfm()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x001A22CE File Offset: 0x001A04CE
		public virtual void jso()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x001A22CE File Offset: 0x001A04CE
		public virtual void fpk()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x001A2368 File Offset: 0x001A0568
		public virtual void bwl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x001A22CE File Offset: 0x001A04CE
		public virtual void ckl()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x001A23A8 File Offset: 0x001A05A8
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

		// Token: 0x060039F8 RID: 14840 RVA: 0x001A22CE File Offset: 0x001A04CE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x040010D4 RID: 4308
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010D5 RID: 4309
		[Tooltip("The position of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040010D6 RID: 4310
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010D7 RID: 4311
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
