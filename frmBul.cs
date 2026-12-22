using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sube1.OkulApp
{
    public partial class frmBul : Form
    {
        private readonly Form1? _form1;

        public frmBul()
        {
            InitializeComponent();
        }

        public frmBul(Form1 form1) : this()
        {
            _form1 = form1;
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            try
            {
                using (var cn = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=OkulDBSube1;Integrated Security=true;TrustServerCertificate=yes"))
                {
                    using (var cmd = new SqlCommand("Select Ogrenciid,Ad,Soyad,Numara from tblOgrenciler where Numara=@Numara", cn))
                    {
                        var p = new SqlParameter("@Numara", txtBul.Text.Trim());
                        cmd.Parameters.Add(p);
                        cn.Open();
                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                int id = Convert.ToInt32(dr["Ogrenciid"]);
                                string ad = dr["Ad"]?.ToString() ?? string.Empty;
                                string soyad = dr["Soyad"]?.ToString() ?? string.Empty;
                                string numara = dr["Numara"]?.ToString() ?? string.Empty;

                                _form1?.OgrenciBilgileriniDoldur(id, ad, soyad, numara);
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Öğrenci bulunamadı!");
                            }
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
}
