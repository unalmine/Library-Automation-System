using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; // SQL kütüphanesini içeri aldık

namespace KutuphaneOtomasyonu2
{
    class SQLBaglantisi
    {
        // Bu metot bize her çağrıldığında açık bir bağlantı kapısı verecek.
        public SqlConnection baglanti()
        {
            // Buradaki adres senin bilgisayarına özeldir.
            // Data Source=. (Nokta, bu bilgisayar demek)
            // Initial Catalog=KutuphaneSistemiiProje (Veritabanı adımız)
            // Integrated Security=True (Şifresiz, Windows hesabıyla giriş)
            // Başındaki @ işaretine dikkat et, o çok önemli!
            SqlConnection baglan = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=KutuphaneSistemiiProje;Integrated Security=True");
            baglan.Open(); 
            return baglan; 
        }
    }
}