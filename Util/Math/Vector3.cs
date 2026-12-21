using System.Drawing;

namespace SuperStupid3DEngine.Util.Math
{
    internal class Vector3
    {
        public double x;
        public double y;
        public double z;

        public Vector3(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static Vector3 operator +(Vector3 v1, Vector3 v2)
        {
            return new Vector3(v1.x + v2.x, v1.y + v2.y, v1.z + v2.z);
        }

        public static Point operator +(Vector3 v, Point p)
        {
            return new Point((int)v.x + p.X, (int)v.y + p.Y);
        }

        public static Vector3 operator -(Vector3 v1, Vector3 v2)
        {
            return v1 + (v2 * -1);
        }

        public static Vector3 operator *(Vector3 v, double k)
        {
            return new Vector3(v.x * k, v.y * k, v.z * k);
        }

        public static Vector3 operator *(double k, Vector3 v)
        {
            return v * k;
        }

        public static Vector3 operator /(Vector3 v, double k)
        {
            return v * (1 / k);
        }

        public static double operator *(Vector3 v1, Vector3 v2)
        {
            return v1.x * v2.x + v1.y * v2.y + v1.z * v2.z;
        }

        public double SquareLength()
        {
            return x * x + y * y + z * z;
        }

        public double Length()
        {
            return System.Math.Sqrt(SquareLength());
        }

        public Vector3 Normalize()
        {
            return Length() == 0 ? this : this / Length();
        }

        public static double Cos(Vector3 v1, Vector3 v2)
        {
            return v1 * v2 / (v1.Length() * v2.Length());
        }

        public static double Angle(Vector3 v1, Vector3 v2)
        {
            return System.Math.Acos(Cos(v1, v2));
        }

        public Point3 ToPoint3() => new Point3(x, y, z);
    }
}
