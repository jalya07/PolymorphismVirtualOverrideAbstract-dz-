using System;
namespace PolymorphismVirtualOverrideAbstract1
{
	public class Student1:Person
	{
        private int _point;
        public int Point
        {
            get { return _point; }
            set
            {
                if(value<0 || value > 100)
                {
                    Console.WriteLine("Point doljen bit mejdu 0 do 100");
                    return;
                }
                _point = value;
            }
        }

        public Student1(string name,string surname,int age,int point):base(name,surname,age)
        {
            this._point = point;
        }
    }
}

