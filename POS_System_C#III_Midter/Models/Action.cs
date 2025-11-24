using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_System_C_III_Midter.Models
{
    internal class Action : IAction
    {
        public DateTime CreateAt { get; set; } = DateTime.Now;
        public int CreateBy { get; set; } 
        public DateTime UpdateAt { get; set; } = DateTime.Now;
        public int UpdateBy { get; set; } 

        public virtual void Create(DataGridView dg)
        {
            throw new NotImplementedException();
        }

        public virtual void Delete(DataGridView dg)
        {
            throw new NotImplementedException();
        }

        public  virtual void GetData(DataGridView dg)
        {
            throw new NotImplementedException();
        }

        public virtual void Search(DataGridView dg)
        {
            throw new NotImplementedException();
        }

        public  virtual void Update(DataGridView dg)
        {
            throw new NotImplementedException();
        }
    }
}
