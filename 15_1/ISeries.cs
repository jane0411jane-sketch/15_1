using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_1
{    
    interface ISeries
    {
        void SetStart(int x);
        int GetNext();
        void Reset();
    }
    public class ArithProgression : ISeries
    {
        int startValue;
        int nextValue;
        int step;

        public int GetNext()
        {
            nextValue += step;
            return nextValue;
        }

        public void Reset()
        {
            nextValue=startValue;
        }

        public void SetStart(int x)
        {
            startValue = x;
            nextValue = startValue;
        }
        public void SetStep(int s)
        {
            step = s;
        }
    }
    public class GeomProgression : ISeries
    {
        int startValue;
        int nextValue;
        int step;

        public int GetNext()
        {
            nextValue *= step;
            return nextValue;
        }

        public void Reset()
        {
            nextValue = startValue;
        }

        public void SetStart(int x)
        {
            startValue = x;
            nextValue = startValue;
        }
        public void SetStep(int s)
        {
            step = s;
        }
    }
}

