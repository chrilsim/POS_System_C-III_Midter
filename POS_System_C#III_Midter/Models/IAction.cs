using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_System_C_III_Midter.Models
{
    internal interface IAction
    {
        void Create(DataGridView dg);
        void Update(DataGridView dg);
        void Delete(DataGridView dg);
        void Search(DataGridView dg);
        void GetData(DataGridView dg);
    }
}
