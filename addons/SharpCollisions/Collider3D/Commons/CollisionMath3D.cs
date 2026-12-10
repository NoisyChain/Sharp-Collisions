using System.Drawing;
using FixMath.NET;
using Godot;
using SharpCollisions.Sharp3D.GJK;

namespace SharpCollisions.Sharp3D
{
	public static class CollisionMath3D
	{
		public static bool IsOverlapping(SharpCollider3D colliderA, SharpCollider3D colliderB, out FixVector3 Normal, out FixVector3 Depth, out FixVector3 ContactPoint)
		{
			Normal = FixVector3.Zero;
			Depth = FixVector3.Zero;
			ContactPoint = FixVector3.Zero;

			if (colliderA.Shape == CollisionType3D.Null || colliderB.Shape == CollisionType3D.Null)
			{
				GD.PrintErr("Invalid collider shape");
				return false;
			}

			if (colliderA.Shape == CollisionType3D.AABB && colliderB.Shape == CollisionType3D.AABB)
			{
				return AABBtoAABBCollision(colliderA as AABBCollider3D, colliderB as AABBCollider3D, out Normal, out Depth, out ContactPoint);
			}
			else
			{
                if ((colliderA.Shape == CollisionType3D.AABB && colliderB.Shape != CollisionType3D.AABB)||
                    (colliderA.Shape != CollisionType3D.AABB && colliderB.Shape == CollisionType3D.AABB))
                    return false;
				else if (colliderA.Shape == CollisionType3D.Sphere && colliderB.Shape == CollisionType3D.Sphere)
					return SphereToSphereCollision(colliderA as SphereCollider3D, colliderB as SphereCollider3D, out Normal, out Depth, out ContactPoint);
				else if (colliderA.Shape == CollisionType3D.Sphere && colliderB.Shape == CollisionType3D.Capsule)
					return SphereToCapsuleCollision(colliderA as SphereCollider3D, colliderB as CapsuleCollider3D, out Normal, out Depth, out ContactPoint);
				else if (colliderA.Shape == CollisionType3D.Capsule && colliderB.Shape == CollisionType3D.Sphere)
					return SphereToCapsuleCollision(colliderB as SphereCollider3D, colliderA as CapsuleCollider3D, out Normal, out Depth, out ContactPoint, true);
				else if (colliderA.Shape == CollisionType3D.Capsule && colliderB.Shape == CollisionType3D.Capsule)
					return CapsuleToCapsuleCollision(colliderA as CapsuleCollider3D, colliderB as CapsuleCollider3D, out Normal, out Depth, out ContactPoint);
				else if (colliderA.Shape == CollisionType3D.Sphere && colliderB.Shape == CollisionType3D.Cylinder)
					return SphereToCylinderCollision(colliderA as SphereCollider3D, colliderB as CylinderCollider3D, out Normal, out Depth, out ContactPoint);
				else if (colliderA.Shape == CollisionType3D.Cylinder && colliderB.Shape == CollisionType3D.Sphere)
					return SphereToCylinderCollision(colliderB as SphereCollider3D, colliderA as CylinderCollider3D, out Normal, out Depth, out ContactPoint, true);
				else if (colliderA.Shape == CollisionType3D.Capsule && colliderB.Shape == CollisionType3D.Cylinder)
					return CapsuleToCylinderCollision(colliderA as CapsuleCollider3D, colliderB as CylinderCollider3D, out Normal, out Depth, out ContactPoint);
				else if (colliderA.Shape == CollisionType3D.Cylinder && colliderB.Shape == CollisionType3D.Capsule)
					return CapsuleToCylinderCollision(colliderB as CapsuleCollider3D, colliderA as CylinderCollider3D, out Normal, out Depth, out ContactPoint, true);
				//else if (colliderA.Shape == CollisionType3D.Cylinder && colliderB.Shape == CollisionType3D.Cylinder)
					//return CylinderToCylinderCollision(colliderA as CylinderCollider3D, colliderB as CylinderCollider3D, out Normal, out Depth, out ContactPoint);
				else
					return GJKCollision(colliderA, colliderB, out Normal, out Depth, out ContactPoint);
			}
		}

		public static void GetCollisionFlags(SharpCollider3D collider, FixVector3 normal, SharpBody3D body)
		{
			Fix64 err = Fix64.One / (Fix64)1000;
			if (FixVector3.Dot(normal, body.Up) > err)
				collider.collisionFlags |= CollisionFlags.Below;
			if (FixVector3.Dot(normal, body.Down) > err)
				collider.collisionFlags |= CollisionFlags.Above;
			if (FixVector3.Dot(normal, body.Left) > err)
				collider.collisionFlags |= CollisionFlags.Right;
			if (FixVector3.Dot(normal, body.Right) > err)
				collider.collisionFlags |= CollisionFlags.Left;
			if (FixVector3.Dot(normal, body.Back) > err)
				collider.collisionFlags |= CollisionFlags.Forward;
			if (FixVector3.Dot(normal, body.Forward) > err)
				collider.collisionFlags |= CollisionFlags.Back;
		}

		public static void GetGlobalCollisionFlags(SharpCollider3D collider, FixVector3 normal)
		{
			Fix64 err = Fix64.One / (Fix64)1000;
			if (FixVector3.Dot(normal, FixVector3.Up) > err)
				collider.globalCollisionFlags |= CollisionFlags.Below;
			if (FixVector3.Dot(normal, FixVector3.Down) > err)
				collider.globalCollisionFlags |= CollisionFlags.Above;
			if (FixVector3.Dot(normal, FixVector3.Left) > err)
				collider.globalCollisionFlags |= CollisionFlags.Right;
			if (FixVector3.Dot(normal, FixVector3.Right) > err)
				collider.globalCollisionFlags |= CollisionFlags.Left;
			if (FixVector3.Dot(normal, FixVector3.Back) > err)
				collider.globalCollisionFlags |= CollisionFlags.Forward;
			if (FixVector3.Dot(normal, FixVector3.Forward) > err)
				collider.globalCollisionFlags |= CollisionFlags.Back;
		}

		public static FixVolume UpdateAABBBoundingBox(FixVector3 center, FixVector3 extents)
        {
            Fix64 minX = center.x - extents.x;
            Fix64 minY = center.y - extents.y;
            Fix64 minZ = center.z - extents.z;
            Fix64 maxX = center.x + extents.x;
            Fix64 maxY = center.y + extents.y;
            Fix64 maxZ = center.z + extents.z;

            return new FixVolume(minX, minY, minZ, maxX, maxY, maxZ);
        }

		public static FixVolume UpdateSphereBoundingBox(FixVector3 center, Fix64 radius)
        {
            Fix64 minX = center.x - radius;
            Fix64 minY = center.y - radius;
            Fix64 minZ = center.z - radius;
            Fix64 maxX = center.x + radius;
            Fix64 maxY = center.y + radius;
            Fix64 maxZ = center.z + radius;

            return new FixVolume(minX, minY, minZ, maxX, maxY, maxZ);
        }

		public static FixVolume UpdateCapsuleBoundingBox(FixVector3 upperPoint, FixVector3 lowerPoint, Fix64 radius)
        {
            Fix64 minX = upperPoint.x - radius;
            Fix64 minY = upperPoint.y - radius;
			Fix64 minZ = upperPoint.z - radius;
            Fix64 maxX = upperPoint.x + radius;
            Fix64 maxY = upperPoint.y + radius;
			Fix64 maxZ = upperPoint.z + radius;

            if (lowerPoint.x < upperPoint.x)
                minX = lowerPoint.x - radius;
            if (lowerPoint.x > upperPoint.x)
                maxX = lowerPoint.x + radius;
            if (lowerPoint.y < upperPoint.y)
                minY = lowerPoint.y - radius;
            if (lowerPoint.y > upperPoint.y)
                maxY = lowerPoint.y + radius;
			if (lowerPoint.z < upperPoint.z)
                minZ = lowerPoint.z - radius;
            if (lowerPoint.z > upperPoint.z)
                maxZ = lowerPoint.z + radius;

            return new FixVolume(minX, minY, minZ, maxX, maxY, maxZ);
        }

		public static FixVolume UpdateCylinderBoundingBox(FixVector3 upperPoint, FixVector3 lowerPoint, Fix64 radius, bool preciseBoundingBox = true)
        {
			if (!preciseBoundingBox) return UpdateCapsuleBoundingBox(upperPoint, lowerPoint, radius);
			
			// THREE SQUARE ROOTS??? Nah lol
			Fix64 ab_x = Fix64.Pow(Fix64.Abs(upperPoint.x - lowerPoint.x), Fix64.Two);
			Fix64 ab_y = Fix64.Pow(Fix64.Abs(upperPoint.y - lowerPoint.y), Fix64.Two);
			Fix64 ab_z = Fix64.Pow(Fix64.Abs(upperPoint.z - lowerPoint.z), Fix64.Two);
			Fix64 kx = Fix64.Sqrt((ab_y + ab_z) / (ab_x + ab_y + ab_z));
			Fix64 ky = Fix64.Sqrt((ab_x + ab_z) / (ab_x + ab_y + ab_z));
			Fix64 kz = Fix64.Sqrt((ab_x + ab_y) / (ab_x + ab_y + ab_z));

            Fix64 minX = upperPoint.x - (kx * radius);
            Fix64 minY = upperPoint.y - (ky * radius);
			Fix64 minZ = upperPoint.z - (kz * radius);
            Fix64 maxX = upperPoint.x + (kx * radius);
            Fix64 maxY = upperPoint.y + (ky * radius);
			Fix64 maxZ = upperPoint.z + (kz * radius);

			if (lowerPoint.x < upperPoint.x)
                minX = lowerPoint.x - (kx * radius);
            if (lowerPoint.x > upperPoint.x)
                maxX = lowerPoint.x + (kx * radius);
            if (lowerPoint.y < upperPoint.y)
                minY = lowerPoint.y - (ky * radius);
            if (lowerPoint.y > upperPoint.y)
                maxY = lowerPoint.y + (ky * radius);
			if (lowerPoint.z < upperPoint.z)
                minZ = lowerPoint.z - (kz * radius);
            if (lowerPoint.z > upperPoint.z)
                maxZ = lowerPoint.z + (kz * radius);

            return new FixVolume(minX, minY, minZ, maxX, maxY, maxZ);
        }

		public static FixVolume UpdatePolygonBoundingBox(FixVector3[] points)
        {
            Fix64 minX = Fix64.MaxValue;
			Fix64 minY = Fix64.MaxValue;
            Fix64 minZ = Fix64.MaxValue;
			Fix64 maxX = Fix64.MinValue;
			Fix64 maxY = Fix64.MinValue;
            Fix64 maxZ = Fix64.MinValue;

            for (int p = 0; p < points.Length; p++)
            {
                FixVector3 v = points[p];

                if (v.x < minX) minX = v.x;
                if (v.x > maxX) maxX = v.x;
                if (v.y < minY) minY = v.y;
                if (v.y > maxY) maxY = v.y;
                if (v.z < minZ) minZ = v.z;
                if (v.z > maxZ) maxZ = v.z;
            }

            return new FixVolume(minX, minY, minZ, maxX, maxY, maxZ);
        }

        public static FixVector3 FindAABBNormals(AABBCollider3D colliderA, AABBCollider3D colliderB)
        {
            FixVector3 finalNormal;
            FixVector3 length = colliderB.Center - colliderA.Center;

            Fix64 ExtentsX = colliderB.Extents.x + colliderA.Extents.x;
            Fix64 ExtentsY = colliderB.Extents.y + colliderA.Extents.y;
            Fix64 ExtentsZ = colliderB.Extents.z + colliderA.Extents.z;

            // calculate normal of collided surface
			if (Fix64.Abs(length.x) + ExtentsY > Fix64.Abs(length.y) + ExtentsX || 
				Fix64.Abs(length.z) + ExtentsY > Fix64.Abs(length.y) + ExtentsZ)
			{
				if (Fix64.Abs(length.x) + ExtentsZ > Fix64.Abs(length.z) + ExtentsX)
				{
					
					if (colliderA.Center.x < colliderB.Center.x)
					{
						finalNormal = FixVector3.Right;
					} 
					else
					{
						finalNormal = FixVector3.Left;
					}
				}
				else
				{
					if (colliderA.Center.z < colliderB.Center.z)
					{
						finalNormal = FixVector3.Forward;
					} 
					else
					{
						finalNormal = FixVector3.Back;
					}
				}
			}
			else
			{
				if (colliderA.Center.y < colliderB.Center.y)
				{
					finalNormal = FixVector3.Up;
				} 
				else
				{
					finalNormal = FixVector3.Down;
				}
			}
            return finalNormal;
        }

		public static bool AABBtoAABBCollision(AABBCollider3D colliderA, AABBCollider3D colliderB, out FixVector3 Normal, out FixVector3 Depth, out FixVector3 ContactPoint)
        {
            Normal = FixVector3.Zero;
            Depth = FixVector3.Zero;
            ContactPoint = FixVector3.Zero;

            bool collisionX = colliderA.Center.x - colliderA.Extents.x <= colliderB.Center.x + colliderB.Extents.x &&
                colliderA.Center.x + colliderA.Extents.x >= colliderB.Center.x - colliderB.Extents.x;

            bool collisionY = colliderA.Center.y - colliderA.Extents.y <= colliderB.Center.y + colliderB.Extents.y &&
                colliderA.Center.y + colliderA.Extents.y >= colliderB.Center.y - colliderB.Extents.y;
            
            bool collisionZ = colliderA.Center.z - colliderA.Extents.z <= colliderB.Center.z + colliderB.Extents.z &&
                colliderA.Center.z + colliderA.Extents.z >= colliderB.Center.z - colliderB.Extents.z;


            if (collisionX && collisionY && collisionZ)
            {
                ContactPoint = AABBContactPoint(colliderA, colliderB);

                FixVector3 length = colliderB.Center - colliderA.Center;

                FixVector3 newDepth = FixVector3.Zero;
                newDepth.x = colliderA.Extents.x + colliderB.Extents.x;
                newDepth.y = colliderA.Extents.y + colliderB.Extents.y;
                newDepth.z = colliderA.Extents.z + colliderB.Extents.z;
                newDepth.x -= Fix64.Abs(length.x);
                newDepth.y -= Fix64.Abs(length.y);
                newDepth.z -= Fix64.Abs(length.z);
                Normal = FindAABBNormals(colliderA, colliderB);
                Depth = Normal * newDepth;
            }

            return collisionX && collisionY && collisionZ;
        }

		public static bool SphereToSphereCollision(SphereCollider3D colliderA, SphereCollider3D colliderB, out FixVector3 Normal, out FixVector3 Depth, out FixVector3 ContactPoint)
		{
			Normal = FixVector3.Zero;
			Depth = FixVector3.Zero;
			ContactPoint = FixVector3.Zero;

            Fix64 radii = colliderA.Radius + colliderB.Radius;
            Fix64 radiiSq = radii * radii;
            Fix64 distance = FixVector3.DistanceSq(colliderA.Center, colliderB.Center);
			
			bool collision = distance <= radiiSq;
			
			if (collision)
			{
				Normal = FixVector3.Normalize(colliderB.Center - colliderA.Center);
				Depth = Normal * Fix64.Abs(radii - Fix64.Sqrt(distance));
				ContactPoint = SphereContactPoint(colliderA.Center, colliderA.Radius, colliderB.Center, colliderB.Radius, Normal);
			}
			
			return collision;
		}

		public static bool SphereToCapsuleCollision(SphereCollider3D colliderA, CapsuleCollider3D colliderB, out FixVector3 Normal, out FixVector3 Depth, out FixVector3 ContactPoint, bool invert = false)
		{
			Normal = FixVector3.Zero;
			Depth = FixVector3.Zero;
			ContactPoint = FixVector3.Zero;

			FixVector3 r1 = colliderA.Center;
            FixVector3 r2;

			bool colB_Sphere = colliderB.Radius >= colliderB.Height;

			if (colB_Sphere)
                r2 = (colliderB.UpperPoint + colliderB.LowerPoint) / Fix64.Two;
			else
				LineToPointDistance(colliderB.UpperPoint, colliderB.LowerPoint, r1, out r2);

			Fix64 radii = colliderA.Radius + colliderB.Radius;
            Fix64 radiiSq = radii * radii;
			Fix64 distance = FixVector3.DistanceSq(r1, r2);
			
			bool collision = distance <= radiiSq;
			
			if (collision)
			{
				Normal = FixVector3.Normalize(r2 - r1);
				if (invert) Normal = -Normal;
				Depth = Normal * Fix64.Abs(radii - Fix64.Sqrt(distance));
				ContactPoint = SphereContactPoint(r2, colliderB.Radius, r1, colliderA.Radius, Normal);
			}
			
			return collision;
		}

		public static bool CapsuleToCapsuleCollision(CapsuleCollider3D colliderA, CapsuleCollider3D colliderB, out FixVector3 Normal, out FixVector3 Depth, out FixVector3 ContactPoint)
        {
            Normal = FixVector3.Zero;
            Depth = FixVector3.Zero;
            ContactPoint = FixVector3.Zero;

            FixVector3 r1;
            FixVector3 r2;

            bool colA_Sphere = colliderA.Radius >= colliderA.Height;
            bool colB_Sphere = colliderB.Radius >= colliderB.Height;

            if (colA_Sphere && colB_Sphere)
            {
                r1 = (colliderA.UpperPoint + colliderA.LowerPoint) / Fix64.Two;
                r2 = (colliderA.UpperPoint + colliderA.LowerPoint) / Fix64.Two;
            }
            else if (!colA_Sphere && colB_Sphere)
            {
                r2 = (colliderB.UpperPoint + colliderB.LowerPoint) / Fix64.Two;
                LineToPointDistance(colliderA.UpperPoint, colliderA.LowerPoint, r2, out r1);
            }
            else if (colA_Sphere && !colB_Sphere)
            {
                r1 = (colliderA.UpperPoint + colliderA.LowerPoint) / Fix64.Two;
                LineToPointDistance(colliderB.UpperPoint, colliderB.LowerPoint, r1, out r2);
            }
            else 
                LineToLineDistance(colliderA.UpperPoint, colliderA.LowerPoint, colliderB.UpperPoint, colliderB.LowerPoint, out r1, out r2);

            Fix64 radii = colliderA.Radius + colliderB.Radius;
            Fix64 radiiSq = radii * radii;
            Fix64 distance = FixVector3.DistanceSq(r1, r2);

            bool collision = distance <= radiiSq;

            if (collision)
            {
                Normal = FixVector3.Normalize(r2 - r1);
                Depth = Normal * Fix64.Abs(radii - Fix64.Sqrt(distance));
                if (!colA_Sphere && !colB_Sphere)
                {
                    ContactPoint = CapsuleContactPoint
                    (
                        colliderA.UpperPoint, colliderA.LowerPoint,
                        colliderB.UpperPoint, colliderB.LowerPoint,
                        colliderA.Radius, colliderB.Radius, Normal
                    );
                }
                else
                {
                    ContactPoint = SphereContactPoint(r1, colliderA.Radius, r2, colliderB.Radius, Normal);
                }
            }

            return collision;
        }

		public static bool SphereToCylinderCollision(SphereCollider3D colliderA, CylinderCollider3D colliderB, out FixVector3 Normal, out FixVector3 Depth, out FixVector3 ContactPoint, bool invert = false)
		{
			Normal = FixVector3.Zero;
            Depth = FixVector3.Zero;
            ContactPoint = FixVector3.Zero;
			
			FixVector3 r1 = colliderA.Center;
            FixVector3 r2;

			LineToPointDistance(colliderB.UpperPoint, colliderB.LowerPoint, r1, out r2);

			FixVector3 direction = FixVector3.Normalize(r2 - r1);
			FixVector3 cDir = colliderB.UpperPoint - colliderB.LowerPoint;

			FixVector3 flatDirection = FixVector3.Normalize(FixVector3.TripleProduct(direction, cDir, cDir));

			FixVector3 colDir = FixVector3.TripleProduct(cDir, r1 - r2, cDir);
			FixVector3 r3 = r2 + colDir;
			if (FixVector3.Length(r3 - r2) > colliderB.Radius)
				r3 = r2 + (flatDirection * colliderB.Radius);

			FixVector3 spherePoint = r1 + (FixVector3.Normalize(r3 - r1) * colliderA.Radius);

			Fix64 radii = colliderA.Radius;
            Fix64 distance = FixVector3.DistanceSq(r1, r3);
			Fix64 radiiSq = radii * radii;

			bool collision = distance <= radiiSq;

			if (collision)
			{
				Normal = FixVector3.Normalize(r3 - r1);
				if (invert) Normal = -Normal;
				Depth = Normal * Fix64.Abs(radii - Fix64.Sqrt(distance));
				ContactPoint = (spherePoint + r3) / Fix64.Two;
			}

			return collision;
		}

		public static bool CapsuleToCylinderCollision(CapsuleCollider3D colliderA, CylinderCollider3D colliderB, out FixVector3 Normal, out FixVector3 Depth, out FixVector3 ContactPoint, bool invert = false)
		{
			Normal = FixVector3.Zero;
            Depth = FixVector3.Zero;
            ContactPoint = FixVector3.Zero;
			
			FixVector3 r1 = colliderA.Center;
            FixVector3 r2;

			bool colB_Sphere = colliderB.Radius >= colliderB.Height;

			if (colB_Sphere)
                LineToPointDistance(colliderB.UpperPoint, colliderB.LowerPoint, r1, out r2);
			else
				LineToLineDistance(colliderA.UpperPoint, colliderA.LowerPoint,  colliderB.UpperPoint, colliderB.LowerPoint, out r1, out r2);

			FixVector3 direction = FixVector3.Normalize(r2 - r1);
			FixVector3 cDir = colliderB.UpperPoint - colliderB.LowerPoint;

			FixVector3 flatDirection = FixVector3.Normalize(FixVector3.TripleProduct(direction, cDir, cDir));

			FixVector3 colDir = FixVector3.TripleProduct(cDir, r1 - r2, cDir);
			FixVector3 r3 = r2 + colDir;
			if (FixVector3.LengthSq(r3 - r2) > colliderB.Radius * colliderB.Radius)
				r3 = r2 + (flatDirection * colliderB.Radius);
			
			LineToPointDistance(colliderA.UpperPoint, colliderA.LowerPoint, r3, out FixVector3 r4);

			FixVector3 capsulePoint = r4 + (FixVector3.Normalize(r3 - r4) * colliderA.Radius);

			Fix64 radii = colliderA.Radius;
            Fix64 distance = FixVector3.DistanceSq(r4, r3);
			Fix64 radiiSq = radii * radii;

			bool collision = distance <= radiiSq;			

			if (collision)
			{
				Normal = FixVector3.Normalize(r3 - r4);
				if (invert) Normal = -Normal;
				Depth = Normal * Fix64.Abs(radii - Fix64.Sqrt(distance));
				ContactPoint = (capsulePoint + r3) / Fix64.Two;
			}

			return collision;
		}

		// TODO: cylinder/cylinder collision without GJK
		public static bool CylinderToCylinderCollision(CylinderCollider3D colliderA, CylinderCollider3D colliderB, out FixVector3 Normal, out FixVector3 Depth, out FixVector3 ContactPoint)
		{
			Normal = FixVector3.Zero;
            Depth = FixVector3.Zero;
            ContactPoint = FixVector3.Zero;

			return false;

			/*FixVector3 r1;
            FixVector3 r2;

			LineToLineDistance(colliderA.UpperPoint, colliderA.LowerPoint, colliderB.UpperPoint, colliderB.LowerPoint, out r1, out r2);

			FixVector3 direction = FixVector3.Normalize(r2 - r1);
			FixVector3 cDirA = colliderA.UpperPoint - colliderA.LowerPoint;
			FixVector3 cDirB = colliderB.UpperPoint - colliderB.LowerPoint;

			FixVector3 flatDirectionA = -FixVector3.Normalize(FixVector3.TripleProduct(direction, cDirA, cDirA));
			FixVector3 flatDirectionB = FixVector3.Normalize(FixVector3.TripleProduct(direction, cDirB, cDirB));

			FixVector3 colDirA = FixVector3.TripleProduct(cDirA, -(r1 - r2), cDirA);
			FixVector3 r3 = r1 + colDirA;
			Fix64 radii = colliderA.Radius + colliderB.Radius;
			if (FixVector3.LengthSq(r1 - r3) > colliderA.Radius * colliderA.Radius)
			{
				r3 = r1;// + (flatDirectionA * colliderA.Radius);
				radii = colliderB.Radius;
			}

			FixVector3 colDirB = FixVector3.TripleProduct(cDirB, r1 - r2, cDirB);
			FixVector3 r4 = r2 + colDirB;
			if (FixVector3.LengthSq(r2 - r4) > colliderB.Radius * colliderB.Radius)
			{
				r4 = r2;// + (flatDirectionB * colliderB.Radius);
				radii = colliderA.Radius;
			}

			CustomDebugDraw.DrawSimpleSphere((Vector3)r3, Vector3.Right, Vector3.Up, Vector3.Forward, 0.2f, Colors.Orange);
			CustomDebugDraw.DrawSimpleSphere((Vector3)r4, Vector3.Right, Vector3.Up, Vector3.Forward, 0.2f, Colors.Bisque);

			

			Fix64 radiiSq = radii * radii;
            Fix64 distance = FixVector3.DistanceSq(r3, r4);
			bool collision = distance <= radiiSq;

			if (collision)
			{
				Normal = FixVector3.Normalize(r4 - r3);
				Depth = Normal * Fix64.Abs(radii - Fix64.Sqrt(distance));
				ContactPoint = (r3 + r4) / Fix64.Two;
			}

			return collision;*/
		}

		public static bool GJKCollision(SharpCollider3D colliderA, SharpCollider3D colliderB, out FixVector3 Normal, out FixVector3 Depth, out FixVector3 ContactPoint)
		{
			GJK3D GJK = new GJK3D();
			Normal = FixVector3.Zero;
            Depth = FixVector3.Zero;
            ContactPoint = FixVector3.Zero;

			return GJK.PolygonCollision(colliderA, colliderB, out Normal, out Depth, out ContactPoint);
		}

        public static FixVector3 AABBContactPoint(AABBCollider3D A, AABBCollider3D B)
        {
            Fix64 minPointX = Fix64.Min(A.Center.x + A.Extents.x, B.Center.x + B.Extents.x);
            Fix64 maxPointX = Fix64.Max(A.Center.x - A.Extents.x, B.Center.x - B.Extents.x);
            Fix64 minPointY = Fix64.Min(A.Center.y + A.Extents.y, B.Center.y + B.Extents.y);
            Fix64 maxPointY = Fix64.Max(A.Center.y - A.Extents.y, B.Center.y - B.Extents.y);
            Fix64 minPointZ = Fix64.Min(A.Center.z + A.Extents.z, B.Center.z + B.Extents.z);
            Fix64 maxPointZ = Fix64.Max(A.Center.z - A.Extents.z, B.Center.z - B.Extents.z);
            Fix64 mediantX = (minPointX + maxPointX) / Fix64.Two;
            Fix64 mediantY = (minPointY + maxPointY) / Fix64.Two;
            Fix64 mediantZ = (minPointZ + maxPointZ) / Fix64.Two;
            return new FixVector3(mediantX, mediantY, mediantZ);
        }

		public static FixVector3 SphereContactPoint(FixVector3 centerA, Fix64 radiusA, FixVector3 centerB, Fix64 radiusB, FixVector3 direction)
		{
			FixVector3 ContactA = centerA + (direction * radiusA);
            FixVector3 ContactB = centerB - (direction * radiusB);
			return (ContactA + ContactB) / Fix64.Two;
		}

		public static FixVector3 CapsuleContactPoint(FixVector3 upperA, FixVector3 lowerA, FixVector3 upperB, FixVector3 lowerB, Fix64 radiusA, Fix64 radiusB, FixVector3 direction)
        {
            LineToPointDistance(upperB, lowerB, upperA, out FixVector3 r1);
            LineToPointDistance(upperB, lowerB, lowerA, out FixVector3 r3);
            LineToPointDistance(upperA, lowerA, upperB, out FixVector3 r2);
            LineToPointDistance(upperA, lowerA, lowerB, out FixVector3 r4);

            FixVector3 p1 = r1 - (direction * radiusB);
            FixVector3 p2 = r2 + (direction * radiusA);
            FixVector3 p3 = r3 - (direction * radiusB);
            FixVector3 p4 = r4 + (direction * radiusA);

            FixVector3 contact1 = (p1 + p2) / Fix64.Two;
            FixVector3 contact2 = (p3 + p4) / Fix64.Two;
            return (contact1 + contact2) / Fix64.Two;
        }

		public static Fix64 GetCollisionDistance(SharpCollider3D colliderA, SharpCollider3D colliderB)
		{
			FixVector3 length = colliderB.Center - colliderA.Center;

			FixVector3 newDepth = FixVector3.Zero;
			newDepth.x = (colliderA.BoundingBox.w - colliderA.Center.x) + (colliderB.BoundingBox.w - colliderB.Center.x);
			newDepth.y = (colliderA.BoundingBox.h - colliderA.Center.y) + (colliderB.BoundingBox.h - colliderB.Center.y);
			newDepth.z = (colliderA.BoundingBox.d - colliderA.Center.z) + (colliderB.BoundingBox.d - colliderB.Center.z);
			newDepth.x -= Fix64.Abs(length.x);
			newDepth.y -= Fix64.Abs(length.y);
			newDepth.z -= Fix64.Abs(length.z);

			return FixVector3.LengthSq(newDepth);
		}

		public static void LineToLineDistance(FixVector3 p1, FixVector3 p2, FixVector3 p3, FixVector3 p4, out FixVector3 r1, out FixVector3 r2)
		{
			Fix64 err = (Fix64)1e-6;
			FixVector3 r = p3 - p1;
			FixVector3 u = p2 - p1;
			FixVector3 v = p4 - p3;
			Fix64 ru = FixVector3.Dot(r, u);
			Fix64 rv = FixVector3.Dot(r, v);
			Fix64 uu = FixVector3.Dot(u, u);
			Fix64 uv = FixVector3.Dot(u, v);
			Fix64 vv = FixVector3.Dot(v, v);
			Fix64 det = uu * vv - uv * uv;

			Fix64 s, t;
			if (det < err * uu * vv)
			{
				s = Fix64.Clamp01(ru / uu);
				t = Fix64.Zero;
			} 
			else
			{
				s = Fix64.Clamp01((ru * vv - rv * uv) / det);
				t = Fix64.Clamp01((ru * uv - rv * uu) / det);
			}

			Fix64 S = Fix64.Clamp01((t * uv + ru) / uu);
			Fix64 T = Fix64.Clamp01((s * uv - rv) / vv);

			r1 = p1 + S * u;
			r2 = p3 + T * v;
		}

		//Line to point collision code taken from Noah Zuo's Blog
		//https://arrowinmyknee.com/2021/03/15/some-math-about-capsule-collision/
		public static void LineToPointDistance(FixVector3 p1, FixVector3 p2, FixVector3 p3, out FixVector3 r1)
		{
			Fix64 err = (Fix64)1e-6;
			FixVector3 ab = p2 - p1;
			Fix64 length = FixVector3.Dot(p3 - p1, ab);
			if (length <= err) 
			{
				r1 = p1;
			} 
			else 
			{
				Fix64 denom = FixVector3.Dot(ab, ab);
				if (length >= denom)
				{
					r1 = p2;
				}
				else
				{
					length = length / denom;
					r1 = p1 + length * ab;
				}
			}
		}

		public static void LineToPlaneIntersection(FixVector3 rayOrigin, FixVector3 rayDirection, FixVector3 normal, FixVector3 coord, out FixVector3 r1)
		{
			// get d value
			Fix64 d = FixVector3.Dot(normal, coord);
			//FixVector3 rayNormal = FixVector3.Normalize(rayEnd - rayOrigin);

			//Avoid divisions by zero
			if (FixVector3.Dot(normal, rayDirection) == Fix64.Zero)
			{
				r1 = FixVector3.Zero; // No intersection, the line is parallel to the plane
				return;
			}

			// Compute the X value for the directed line ray intersecting the plane
			Fix64 x = (d - FixVector3.Dot(normal, rayOrigin)) / FixVector3.Dot(normal, rayDirection);

			r1 = rayOrigin + rayDirection * x; //Make sure your ray vector is normalized
		}

		public static void LineToPlaneIntersection(FixVector3 rayOrigin, FixVector3 rayEnd, FixVector3 normal, FixVector3 coord, out FixVector3 r1, out FixVector3 r2)
		{
			// get d value
			Fix64 d = FixVector3.Dot(normal, coord);
			FixVector3 rayNormal = FixVector3.Normalize(rayEnd - rayOrigin);

			//Avoid divisions by zero
			if (FixVector3.Dot(normal, rayNormal) == Fix64.Zero)
			{
				r1 = FixVector3.Zero; // No intersection, the line is parallel to the plane
				r2 = FixVector3.Zero;
				return;
			}

			// Compute the X value for the directed line ray intersecting the plane
			Fix64 x = (d - FixVector3.Dot(normal, rayOrigin)) / FixVector3.Dot(normal, rayNormal);

			FixVector3 pointInFace = rayOrigin + rayNormal * x; //Make sure your ray vector is normalized

			LineToPointDistance(rayOrigin, rayEnd, pointInFace, out FixVector3 pointInLine);

			// output contact point
			r1 = pointInFace;
			r2 = pointInLine;
		}

		public static FixVector3 GetBarycentricCoordinates(FixVector3 p, FixVector3 a, FixVector3 b, FixVector3 c)
		{
			// Vectors from vertex A to vertices B and C
			FixVector3 v0 = b - a, v1 = c - a, v2 = p - a;

			// Compute dot products
			Fix64 d00 = FixVector3.Dot(v0, v0);
			Fix64 d01 = FixVector3.Dot(v0, v1);
			Fix64 d11 = FixVector3.Dot(v1, v1);
			Fix64 d20 = FixVector3.Dot(v2, v0);
			Fix64 d21 = FixVector3.Dot(v2, v1);
			Fix64 denom = d00 * d11 - d01 * d01;

			// Check for a zero denominator before division
			if (Fix64.Abs(denom) < Fix64.Epsilon) return FixVector3.Zero;

			// Compute barycentric coordinates
			Fix64 v = (d11 * d20 - d01 * d21) / denom;
			Fix64 w = (d00 * d21 - d01 * d20) / denom;
			Fix64 u = Fix64.One - v - w;

			return new FixVector3(u, v, w);
		}
	}
}