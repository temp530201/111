using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003CB RID: 971
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Is the agent stopped?")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsStopped : Conditional
	{
		// Token: 0x0600414B RID: 16715 RVA: 0x001B2DDD File Offset: 0x001B0FDD
		public virtual TaskStatus ivf()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybg());
				return TaskStatus.Failure;
			}
			if (!this.navMeshAgent.isStopped)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600414D RID: 16717 RVA: 0x001B2E09 File Offset: 0x001B1009
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			if (!this.navMeshAgent.isStopped)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600414E RID: 16718 RVA: 0x001B2E35 File Offset: 0x001B1035
		public virtual TaskStatus hsz()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybh());
				return TaskStatus.Failure;
			}
			if (!this.navMeshAgent.isStopped)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600414F RID: 16719 RVA: 0x001B2E61 File Offset: 0x001B1061
		public virtual void hx()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004150 RID: 16720 RVA: 0x001B2E61 File Offset: 0x001B1061
		public virtual void epk()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004151 RID: 16721 RVA: 0x001B2E61 File Offset: 0x001B1061
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004152 RID: 16722 RVA: 0x001B2E6A File Offset: 0x001B106A
		public virtual TaskStatus iku()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybi());
				return TaskStatus.Failure;
			}
			if (!this.navMeshAgent.isStopped)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004153 RID: 16723 RVA: 0x001B2E98 File Offset: 0x001B1098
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

		// Token: 0x040013A9 RID: 5033
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013AA RID: 5034
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013AB RID: 5035
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
