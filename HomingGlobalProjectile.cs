using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;

namespace HomingGlobalProjectile
{
	// Applies homing to standard bullets/arrows (aiStyle == 1) fired by the player.
	public class HomingGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public override void AI(Projectile projectile)
		{
			base.AI(projectile);

			// Only active, friendly, player-owned ranged projectiles with aiStyle 1
			if (!projectile.active || !projectile.friendly || projectile.hostile) return;
			if (projectile.owner != Main.myPlayer) return; // owner-side only, for multiplayer
			if (projectile.DamageType != DamageClass.Ranged) return;
			if (projectile.aiStyle != 1) return; // avoids most non-bullet/arrow projectiles

			// Small spawn delay
			if (projectile.localAI[0] < 5f)
			{
				projectile.localAI[0] += 1f;
				return;
			}

			// Homing parameters
			float maxDetectRadius = 500f;       // search radius
			float turnDegreesPerTick = 12f;     // how sharply it turns; higher = stronger homing

			// Find closest valid NPC
			NPC target = null;
			float sqrMax = maxDetectRadius * maxDetectRadius;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && npc.CanBeChasedBy() &&
					Collision.CanHit(projectile.Center, 1, 1, npc.position, npc.width, npc.height))
				{
					float sqrDist = Vector2.DistanceSquared(npc.Center, projectile.Center);
					if (sqrDist < sqrMax)
					{
						sqrMax = sqrDist;
						target = npc;
					}
				}
			}

			if (target == null) return;

			// Rotate velocity toward target
			float speed = projectile.velocity.Length();
			float targetAngle = projectile.AngleTo(target.Center);
			projectile.velocity = projectile.velocity.ToRotation()
				.AngleTowards(targetAngle, MathHelper.ToRadians(turnDegreesPerTick))
				.ToRotationVector2() * speed;

			// Keep sprite rotation consistent
			projectile.rotation = projectile.velocity.ToRotation();
		}
	}
}
