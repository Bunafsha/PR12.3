using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19
{
    public class ObjectCounter
    {
        private static int objectCount = 0;

        public ObjectCounter()
        {
            objectCount++;
        }

        public static int GetObjectCount()
        {
            return objectCount;
        }
    }
}