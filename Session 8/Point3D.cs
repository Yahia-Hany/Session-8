using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8
{
    internal class Point3D :IComparable,ICloneable
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        public Point3D() :this(0, 0, 0)
        {
        }
        public Point3D(int x, int y) : this(x, y, 0)
        {
        }
        public Point3D(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        override public string ToString()
        {
            return $"point coordinates:({X}, {Y}, {Z})";
        }
        public int CompareTo(object obj)
        {
            Point3D other = obj as Point3D;
            if (this.X > other.X)
                return 1;
            if (this.X < other.X)
                return -1;
            if (this.X == other.X)
            {
                if (this.Y > other.Y)
                    return 1;
                if (this.Y < other.Y)
                    return -1;
            }
            return 0;

        }
        public object Clone()
        {
            return new Point3D(this.X, this.Y, this.Z);
        }
    }
}
