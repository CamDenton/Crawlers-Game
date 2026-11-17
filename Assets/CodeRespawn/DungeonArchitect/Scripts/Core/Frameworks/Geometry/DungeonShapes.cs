
using System.Collections.Generic;
using DungeonArchitect.Utils;
using UnityEngine;

namespace DungeonArchitect.Shapes
{
    public enum EDungeonShapeType {
        Polygon,
        Box,
        Circle
    };

    public abstract class DungeonShapeBase
    {
        public float Height;
        public Matrix4x4 Transform = Matrix4x4.identity;
        public List<string> Tags = new List<string>();
        
        public abstract DungeonShapeBase Clone();

        
        protected void CopyBaseProperties(DungeonShapeBase other)
        {
            other.Height = Height;
            other.Transform = Transform;
            other.Tags = new List<string>(Tags);
        }
    }
    
    public class DungeonShapeCircle : DungeonShapeBase {
        public float Radius;

        public override DungeonShapeBase Clone()
        {
            var shape = new DungeonShapeCircle();
            CopyBaseProperties(shape);
            shape.Radius = Radius;
            return shape;
        }
    };
    
    public class DungeonShapeLine : DungeonShapeBase
    {
        public Vector3 LineStart;
        public Vector3 LineEnd;

        public override DungeonShapeBase Clone()
        {
            var shape = new DungeonShapeLine();
            CopyBaseProperties(shape);
            shape.LineStart = LineStart;
            shape.LineEnd = LineEnd;
            return shape;
        }
    };
    
    public class DungeonShapeConvexPoly : DungeonShapeBase
    {
        public List<Vector3> Points = new List<Vector3>();

        public override DungeonShapeBase Clone()
        {
            var shape = new DungeonShapeConvexPoly();
            CopyBaseProperties(shape);
            shape.Points = new List<Vector3>(Points);
            return shape;
        }
    };

    public class DungeonShapeUtils {
        public static Bounds CalcBounds(DungeonShapeCircle circle)
        {
            float r = circle.Radius;
            var center = circle.Transform.GetPosition() + new Vector3(0, circle.Height / 2, 0);
            var extent = new Vector3(r, circle.Height / 2, r);

            return new Bounds(center, extent * 2);
        }

        public static Bounds CalcBounds(DungeonShapeLine line)
        {
            return CalcBounds(line.Transform, new Vector3[] { line.LineStart, line.LineEnd }, line.Height);
        }

        public static Bounds CalcBounds(DungeonShapeConvexPoly poly)
        {
            return CalcBounds(poly.Transform, poly.Points.ToArray(), poly.Height);
        }

        private static Bounds CalcBounds(Matrix4x4 transform, Vector3[] points, float height)
        {
            var bounds = new Bounds();
            foreach (var point in points)
            {
                var p0 = transform.MultiplyPoint(point);
                var p1 = transform.MultiplyPoint(point + new Vector3(0, height, 0));
                bounds.Encapsulate(p0);
                bounds.Encapsulate(p1);
            }

            return bounds;
        }
    }

    public class DungeonShapeList
    {
        public List<DungeonShapeConvexPoly> ConvexPolys = new List<DungeonShapeConvexPoly>();
        public List<DungeonShapeCircle> Circles = new List<DungeonShapeCircle>();

        public DungeonShapeList Clone()
        {
            var clone = new DungeonShapeList();
            foreach (var poly in ConvexPolys)
            {
                clone.ConvexPolys.Add(poly.Clone() as DungeonShapeConvexPoly);
            }
            
            foreach (var circle in Circles)
            {
                clone.Circles.Add(circle.Clone() as DungeonShapeCircle);
            }
            return clone;
        }
        
        public void TransformBy(Matrix4x4 transform)
        {
            foreach (var shape in ConvexPolys)
            {
                shape.Transform = shape.Transform * transform;
            }
            foreach (var shape in Circles)
            {
                shape.Transform = shape.Transform * transform;
            }
        }

        public Bounds CalcBounds()
        {
            var bounds = new Bounds();
            foreach (var poly in ConvexPolys)
            {
                bounds.Encapsulate(DungeonShapeUtils.CalcBounds(poly));
            }
            foreach (var circle in Circles)
            {
                bounds.Encapsulate(DungeonShapeUtils.CalcBounds(circle));
            }

            return bounds;
        }

        public int GetTotalCustomShapes()
        {
            return ConvexPolys.Count + Circles.Count;
        }
    }
    

}