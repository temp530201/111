using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003CD RID: 973
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Clears the current path. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ResetPath : Action
	{
		// Token: 0x0600415E RID: 16734 RVA: 0x001B2FE7 File Offset: 0x001B11E7
		public virtual void kbg()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600415F RID: 16735 RVA: 0x001B2FF0 File Offset: 0x001B11F0
		public virtual void qv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x001B2FE7 File Offset: 0x001B11E7
		public virtual void lxo()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004162 RID: 16738 RVA: 0x001B3030 File Offset: 0x001B1230
		public virtual void dup()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x001B2FE7 File Offset: 0x001B11E7
		public virtual void hll()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x001B3070 File Offset: 0x001B1270
		public virtual void kwk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x001B30B0 File Offset: 0x001B12B0
		public virtual void om()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x001B30F0 File Offset: 0x001B12F0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.ResetPath();
			return TaskStatus.Success;
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x001B3118 File Offset: 0x001B1318
		public virtual TaskStatus kvk()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybj());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.ResetPath();
			return TaskStatus.Success;
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x001B3140 File Offset: 0x001B1340
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x001B3180 File Offset: 0x001B1380
		public virtual TaskStatus hin()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybk());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.ResetPath();
			return TaskStatus.Success;
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x001B2FE7 File Offset: 0x001B11E7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x001B2FE7 File Offset: 0x001B11E7
		public virtual void gmv()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040013B0 RID: 5040
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013B1 RID: 5041
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013B2 RID: 5042
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
