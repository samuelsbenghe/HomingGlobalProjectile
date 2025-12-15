using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;

namespace HomingGlobalProjectile
{
	public class HomingGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public override void AI(Projectile projectile)
		{
			// Basic validity
			if (!projectile.active || !projectile.friendly || projectile.hostile)
				return;

			if (projectile.owner != Main.myPlayer)
				return;

			// Exclusions to avoid breaking things
			if (projectile.minion || projectile.sentry)
				return;

			if (projectile.aiStyle == ProjAIStyleID.HeldProjectile)
				return;

			// Must actually be moving
			if (projectile.velocity.LengthSquared() < 0.1f)
				return;

			// Optional: restrict to gun-like projectiles
			// Comment this out if you want magic weapons to home too
			// if (projectile.DamageType != DamageClass.Ranged)
			//     return;

			// Small delay after spawn
			if (projectile.localAI[0] < 5f)
			{
				projectile.localAI[0]++;
				return;
			}

			float maxDetectRadius = 600f;
			float turnDegreesPerTick = 10f;

			NPC target = null;
			float sqrMax = maxDetectRadius * maxDetectRadius;

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (!npc.active || !npc.CanBeChasedBy())
					continue;

				if (!Collision.CanHit(projectile.Center, 1, 1, npc.position, npc.width, npc.height))
					continue;

				float sqrDist = Vector2.DistanceSquared(projectile.Center, npc.Center);
				if (sqrDist < sqrMax)
				{
					sqrMax = sqrDist;
					target = npc;
				}
			}

			if (target == null)
				return;

			float speed = projectile.velocity.Length();
			float targetAngle = projectile.AngleTo(target.Center);

			projectile.velocity = projectile.velocity.ToRotation()
				.AngleTowards(targetAngle, MathHelper.ToRadians(turnDegreesPerTick))
				.ToRotationVector2() * speed;

			projectile.rotation = projectile.velocity.ToRotation();
		}
	}
}
