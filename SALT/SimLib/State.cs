using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimLib
{
    public class State
    {
        private object[] objs;

        private string[] tags;

        public State(string[] tags)
        {
            int k = tags.Length;
            objs = new object[k];
            this.tags = new string[k];
            for (int i = 0; i < k; i++)
                this.tags[i] = tags[i];
        }

        private int GetIndex(string tag)
        {
            int k = tags.Length;
            for (int i = 0; k > i; i++)
            {
                if (tags[i] == tag)
                    return i;
            }
            //
            return -1;
        }

        public object this[int index]
        {
            get { return objs[index]; }
            set { objs[index] = value; }
        }

        public object this[string tag]
        {
            get
            {
                int i = GetIndex(tag);
                if (i < 0)
                    return null;
                return objs[i];
            }
            set
            {
                int i = GetIndex(tag);
                if (i >= 0)
                    objs[i] = value;
            }
        }
    }
}