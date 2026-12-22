using Microsoft.Data.SqlClient;
using System.Data;

namespace Sube1.OkulApp
{
    public partial class Form1 : Form
    {
        private const string ConnectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=OkulDBSube1;Integrated Security=true;TrustServerCertificate=yes";
        private int ogrenciId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        public void OgrenciBilgileriniDoldur(int id, string ad, string soyad, string numara)
        {
            ogrenciId = id;
            txtAd.Text = ad;
            txtSoyad.Text = soyad;
            txtNumara.Text = numara;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                using (var cn = new SqlConnection(ConnectionString))
                {
                    using (var cmd = new SqlCommand("Insert into tblOgrenciler values(@Ad,@Soyad,@Numara)", cn))
                    {
                        SqlParameter[] p = {
                            new SqlParameter("@Ad", txtAd.Text.Trim()),
                            new SqlParameter("@Soyad", txtSoyad.Text.Trim()),
                            new SqlParameter("@Numara", txtNumara.Text.Trim())
                        };
                        cmd.Parameters.AddRange(p);
                        cn.Open();
                        MessageBox.Show(cmd.ExecuteNonQuery() > 0 ? "Ekleme Başarılı!" : "Ekleme Başarısız");
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("Bu numara zaten kayıtlı!");
                }
                else
                {
                    MessageBox.Show("Veri Tabanı Hatası!");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Bir hata oluştu.");
            }
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            var frm = new frmBul(this);
            frm.ShowDialog();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (ogrenciId == 0)
            {
                MessageBox.Show("Lütfen önce güncellenecek öğrenciyi bulun!");
                return;
            }

            try
            {
                using (var cn = new SqlConnection(ConnectionString))
                {
                    using (var cmd = new SqlCommand("Update tblOgrenciler set Ad=@Ad, Soyad=@Soyad, Numara=@Numara where Ogrenciid=@Ogrenciid", cn))
                    {
                        SqlParameter[] p = {
                            new SqlParameter("@Ad", txtAd.Text.Trim()),
                            new SqlParameter("@Soyad", txtSoyad.Text.Trim()),
                            new SqlParameter("@Numara", txtNumara.Text.Trim()),
                            new SqlParameter("@Ogrenciid", ogrenciId)
                        };
                        cmd.Parameters.AddRange(p);
                        cn.Open();
                        MessageBox.Show(cmd.ExecuteNonQuery() > 0 ? "Güncelleme Başarılı!" : "Güncelleme Başarısız!");
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("Bu numara zaten kayıtlı!");
                }
                else
                {
                    MessageBox.Show("Veri Tabanı Hatası!");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Bir hata oluştu.");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (ogrenciId == 0)
            {
                MessageBox.Show("Lütfen önce silinecek öğrenciyi bulun!");
                return;
            }

            var onay = MessageBox.Show("Öğrenciyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var cn = new SqlConnection(ConnectionString))
                {
                    using (var cmd = new SqlCommand("Delete from tblOgrenciler where Ogrenciid=@Ogrenciid", cn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@Ogrenciid", ogrenciId));
                        cn.Open();
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Silme Başarılı!");
                            ogrenciId = 0;
                            txtAd.Clear();
                            txtSoyad.Clear();
                            txtNumara.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Silme Başarısız!");
                        }
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Veri Tabanı Hatası!");
            }
            catch (Exception)
            {
                MessageBox.Show("Bir hata oluştu.");
            }
        }
    }

    interface ITest
    {
        void DenemeMetod();
    }
}
//Garbage Collector(GC): Bellekte işi biten nesneleri temizleyen yapı.