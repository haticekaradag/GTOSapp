using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GTOSapp
{
    public partial class TournamentListForm : Form
    {
        private DataGridView dataGridView1 = new DataGridView();
        private Button btnAdd = new Button();
        private Button btnDelete = new Button();

        public TournamentListForm()
        {
            InitializeComponent();

            // FORM AYARLARI
            this.Text = "Turnuva Yönetimi";
            this.Size = new Size(850, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // DATAGRIDVIEW
            dataGridView1.Dock = DockStyle.Top;
            dataGridView1.Height = 350;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // EKLE BUTONU
            btnAdd.Text = "Yeni Turnuva Ekle";
            btnAdd.Location = new Point(20, 380);
            btnAdd.Size = new Size(150, 40);
            btnAdd.Click += btnAdd_Click;

            // SİL BUTONU
            btnDelete.Text = "Seçili Turnuvayı Sil";
            btnDelete.Location = new Point(180, 380);
            btnDelete.Size = new Size(150, 40);
            btnDelete.Click += BtnDelete_Click;

            this.Controls.Add(dataGridView1);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnDelete);

            this.Load += (s, e) => VerileriYukle();
        }

        private void VerileriYukle()
        {
            try
            {
                using (var db = new GTOSEntities1())
                {
                    // Oyunu (Game) dahil ederek listeliyoruz ki tabloda oyun adını da görelim
                    var liste = db.Tournaments
                        .Select(t => new
                        {
                            ID = t.TournamentID,
                            Turnuva = t.Name,
                            Oyun = t.Game != null ? t.Game.Title : "Bilinmiyor", // Game tablosundan başlığı al
                            Başlangıç = t.StartDate,
                            Bitiş = t.EndDate
                        }).ToList();

                    dataGridView1.DataSource = liste;
                }
            }
            catch (Exception ex) { MessageBox.Show("Veri Yükleme Hatası: " + ex.Message); }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Ekleme penceresini açıyoruz
            using (var frm = new TournamentEntryDialog())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var db = new GTOSEntities1())
                        {
                            var t = new Tournament
                            {
                                Name = frm.TName,
                                StartDate = frm.SDate,
                                EndDate = frm.EDate,
                                GameID = frm.SelectedGameID // DIŞ ANAHTAR (FK) BURADA EŞLENİYOR
                            };
                            db.Tournaments.Add(t);
                            db.SaveChanges();

                            VerileriYukle();
                            MessageBox.Show("Turnuva başarıyla eklendi!");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("SQL Hatası: " + ex.InnerException?.Message ?? ex.Message);
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = (int)dataGridView1.CurrentRow.Cells["ID"].Value;

            if (MessageBox.Show("Seçili turnuvayı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new GTOSEntities1())
                {
                    var silinecek = db.Tournaments.Find(id);
                    if (silinecek != null)
                    {
                        db.Tournaments.Remove(silinecek);
                        db.SaveChanges();
                        VerileriYukle();
                    }
                }
            }
        }
    }

    // --- EKLEME PENCERESİ (GÜNCELLENMİŞ) ---
    public class TournamentEntryDialog : Form
    {
        public string TName => txtName.Text;
        public DateTime SDate => dtpStart.Value;
        public DateTime EDate => dtpEnd.Value;

        // Kullanıcı ismi seçer, ama biz arka planda o isme ait ID'yi alırız
        public int SelectedGameID => (int)cmbGames.SelectedValue;

        private TextBox txtName = new TextBox();
        private DateTimePicker dtpStart = new DateTimePicker();
        private DateTimePicker dtpEnd = new DateTimePicker();
        private ComboBox cmbGames = new ComboBox(); // NumericUpDown yerine ComboBox kullanıyoruz
        private Button btnOk = new Button();

        public TournamentEntryDialog()
        {
            this.Text = "Yeni Turnuva Kaydı";
            this.Size = new Size(350, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label l1 = new Label { Text = "Turnuva Adı:", Location = new Point(10, 20), Width = 100 };
            txtName.Location = new Point(120, 20); txtName.Width = 180;

            Label l2 = new Label { Text = "Başlangıç:", Location = new Point(10, 60), Width = 100 };
            dtpStart.Location = new Point(120, 60); dtpStart.Width = 180;

            Label l3 = new Label { Text = "Bitiş:", Location = new Point(10, 100), Width = 100 };
            dtpEnd.Location = new Point(120, 100); dtpEnd.Width = 180;

            Label l4 = new Label { Text = "Oyun Seçin:", Location = new Point(10, 140), Width = 100 };
            cmbGames.Location = new Point(120, 140); cmbGames.Width = 180;
            cmbGames.DropDownStyle = ComboBoxStyle.DropDownList; // Sadece listeden seçime izin ver

            btnOk.Text = "Kaydet";
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(120, 200);
            btnOk.Size = new Size(100, 35);

            this.Controls.AddRange(new Control[] { l1, txtName, l2, dtpStart, l3, dtpEnd, l4, cmbGames, btnOk });

            // Pencere açılırken oyunları veritabanından çekip ComboBox'a dolduruyoruz
            OyunlariYukle();
        }

        private void OyunlariYukle()
        {
            try
            {
                using (var db = new GTOSEntities1())
                {
                    // LINQ ile sadece ID ve Başlık bilgilerini çekiyoruz
                    var oyunlar = db.Games
                                    .Select(g => new { g.GameID, g.Title })
                                    .ToList();

                    cmbGames.DataSource = oyunlar;
                    cmbGames.DisplayMember = "Title"; // Ekranda oyunun adı görünecek
                    cmbGames.ValueMember = "GameID";  // Arka planda ID'si tutulacak
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oyun listesi yüklenemedi: " + ex.Message);
            }
        }
    }
}