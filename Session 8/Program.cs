namespace Session_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region first project
            //Console.WriteLine("Enter x1");
            //int x1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter y1");
            //int y1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter z1");
            //int z1 = int.Parse(Console.ReadLine());
            //Point3D point1 = new Point3D(x1, y1, z1);
            //Console.WriteLine("Enter x2");
            //int x2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter y2");
            //int y2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter z2");
            //int z2 = int.Parse(Console.ReadLine());
            //Point3D point2 = new Point3D(x2, y2, z2);
            //Console.WriteLine(point1);
            //Console.WriteLine(point2);

            //if (point1==point2)
            //    Console.WriteLine("the two points are equal");
            //else
            //    Console.WriteLine("the two points are not equal");
            ////the two points are not equal because the operator == compares the references
            ////of the two objects not their values

            //Point3D [] point = { new Point3D(1, 2, 3), new Point3D(4, 5, 6), new Point3D(7, 8, 9)
            //        ,new Point3D(1,7,6),new Point3D(4,9,1) };
            //Array.Sort(point);

            //foreach (Point3D p in point)
            //{
            //    Console.WriteLine(p);
            //}
            //Point3D point3 = (Point3D)point1.Clone();
            //Console.WriteLine(point3);
            //point3.X = 10;
            //Console.WriteLine(point1);
            //Console.WriteLine(point3);
            #endregion

            #region second project
            //Console.WriteLine(Maths.Add(5, 10));
            //Console.WriteLine(Maths.Subtract(20, 10));
            //Console.WriteLine(Maths.Multiply(2, 3));
            //Console.WriteLine(Maths.Divide(6, 4));
            #endregion

            #region third project
            Duration duration1 = new Duration(2, 30, 45);
            Duration duration2 = new Duration(9045);
            //Console.WriteLine(duration1.Equals(duration2));
            //Console.WriteLine(duration1.GetHashCode());
            //Console.WriteLine(duration2.GetHashCode());

            //Duration duration3 = duration1 + duration2;
            //Console.WriteLine(duration3);

            //Duration duration3 = duration1 + 7800;
            //Console.WriteLine(duration3);

            //Duration duration3 = 7800 + duration1;
            //Console.WriteLine(duration3);

            //Duration duration3 = ++duration1;
            //Console.WriteLine(duration3);

            //Duration duration3 = --duration1;
            //Console.WriteLine(duration3);

            //Duration duration3 =duration1 - duration2;
            //Console.WriteLine(duration3);

            //if (duration1 > duration2)
            //{
            //    Console.WriteLine("D1 is greater");
            //}
            //else if(duration1 == duration2)
            //{
            //    Console.WriteLine("D1 and D2 are equal");
            //}
            //else
            //{
            //    Console.WriteLine("D2 is greater");
            //}

            //if (duration1 >= duration2)
            //{
            //    Console.WriteLine("D1 is greater or equal D2");
            //}
            //else
            //{
            //    Console.WriteLine("D2 is greater");
            //}


            #endregion

        }
    }
}
