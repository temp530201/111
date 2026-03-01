using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x02000301 RID: 769
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Stores the right vector of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRightVector : Action
	{
		// Token: 0x06003A35 RID: 14901 RVA: 0x001A2BC4 File Offset: 0x001A0DC4
		public virtual void ecg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x001A2C04 File Offset: 0x001A0E04
		public virtual void nqn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x001A2C44 File Offset: 0x001A0E44
		public virtual void mav()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x001A2C84 File Offset: 0x001A0E84
		public virtual void bdw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x001A2CC4 File Offset: 0x001A0EC4
		public virtual TaskStatus ddo()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.right;
			return TaskStatus.Success;
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x001A2CF7 File Offset: 0x001A0EF7
		public virtual void nvr()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x001A2D10 File Offset: 0x001A0F10
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.right;
			return TaskStatus.Success;
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x001A2D43 File Offset: 0x001A0F43
		public virtual TaskStatus fzh()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqh());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.right;
			return TaskStatus.Success;
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x001A2D76 File Offset: 0x001A0F76
		public virtual TaskStatus oge()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqi());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.right;
			return TaskStatus.Success;
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x001A2CF7 File Offset: 0x001A0EF7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06003A40 RID: 14912 RVA: 0x001A2DA9 File Offset: 0x001A0FA9
		public virtual TaskStatus iww()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xqj());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.right;
			return TaskStatus.Success;
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x001A2DDC File Offset: 0x001A0FDC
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

		// Token: 0x040010F0 RID: 4336
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040010F1 RID: 4337
		[Tooltip("The position of the Transform")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040010F2 RID: 4338
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x040010F3 RID: 4339
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
