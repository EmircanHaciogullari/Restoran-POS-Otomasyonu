using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EH_Döner_Salonu
{
    internal class SqlBaglantisi
    {
        public SqlConnection baglanti()
        {
            SqlConnection baglan = new SqlConnection(@"Data Source=localhost\SQLEXPRESS01;
                                                        Initial Catalog=RestoranOtomasyon;
                                                          Integrated Security=True");
            baglan.Open();
            return baglan;
        }
    }
}
