using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;
using TMPro;
using System.Collections;

public class StudyModal : MonoBehaviour
{
    [SerializeField] private WorldUIV2 worldUIV2;
    [SerializeField] private ListBelanjaStory listBelanjaStory;
    [SerializeField] private UnityEvent _onClose;
    [SerializeField] private Button _onnextButton;

    [SerializeField] private TextMeshProUGUI _learningText;
    [SerializeField] private TextMeshProUGUI _QuestionText;

    [SerializeField] private Button _answer1;
    [SerializeField] private Button _answer2;
    [SerializeField] private Button _answer3;
    [SerializeField] private Button _answer4;

    [SerializeField] private TextMeshProUGUI _checkmark1;

    private int currentStatus = 0;

    private List<StudyBook> studyt = new List<StudyBook>
{
    // 1. Tujuan Manajemen Finansial Pribadi
    new StudyBook
    {
        Text = "Finansial pribadi adalah cara mengelola uang, termasuk mengatur pemasukan, pengeluaran, menabung, berinvestasi, dan menghindari utang berlebihan. Tujuannya adalah mencapai kestabilan keuangan dan mewujudkan impian seperti beli rumah, liburan, atau pensiun nyaman.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa tujuan utama manajemen finansial pribadi?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Menghabiskan uang sesuka hati", isCorrect = false },
                new AnswerBook { Text = "Menabung sebanyak mungkin tanpa rencana", isCorrect = false },
                new AnswerBook { Text = "Mencapai kestabilan dan tujuan keuangan", isCorrect = true },
                new AnswerBook { Text = "Berutang untuk gaya hidup mewah", isCorrect = false }
            }
        }
    },

    // 2. Aturan 50/30/20
    new StudyBook
    {
        Text = "Aturan 50/30/20 membantu mengalokasikan penghasilan dengan bijak:\n- 50% untuk kebutuhan (makan, tagihan, transport)\n- 30% untuk keinginan (hiburan, belanja)\n- 20% untuk tabungan/investasi.",
        QuestionBook = new QuestionBook
        {
            Text = "Menurut aturan 50/30/20, berapa persen penghasilan yang ideal untuk tabungan?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "10%", isCorrect = false },
                new AnswerBook { Text = "20%", isCorrect = true },
                new AnswerBook { Text = "30%", isCorrect = false },
                new AnswerBook { Text = "50%", isCorrect = false }
            }
        }
    },

    // 3. Pentingnya Investasi
    new StudyBook
    {
        Text = "Investasi (seperti reksa dana, saham, atau emas) membantu uang tumbuh dan melindungi dari inflasi. Tujuannya untuk mencapai impian jangka panjang seperti beli rumah atau pensiun nyaman.",
        QuestionBook = new QuestionBook
        {
            Text = "Mengapa berinvestasi penting?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Supaya cepat kaya", isCorrect = false },
                new AnswerBook { Text = "Agar uang tumbuh dan tidak tergerus inflasi", isCorrect = true },
                new AnswerBook { Text = "Ikut-ikutan teman", isCorrect = false },
                new AnswerBook { Text = "Agar bisa belanja lebih banyak", isCorrect = false }
            }
        }
    },

    // 4. Pengertian Saham
    new StudyBook
    {
        Text = "Saham adalah bukti kepemilikan sebagian dari perusahaan. Keuntungan didapat dari dividen atau kenaikan harga saham, tapi ada risiko jika perusahaan merugi.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa itu saham?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Surat utang pemerintah", isCorrect = false },
                new AnswerBook { Text = "Bukti kepemilikan sebagian perusahaan", isCorrect = true },
                new AnswerBook { Text = "Tabungan di bank", isCorrect = false },
                new AnswerBook { Text = "Pinjaman online", isCorrect = false }
            }
        }
    },

    // 5. Pengertian Obligasi
    new StudyBook
    {
        Text = "Obligasi adalah surat utang. Saat membeli obligasi, Anda meminjamkan uang ke perusahaan/pemerintah dan mendapat bunga rutin hingga jatuh tempo.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa itu obligasi?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Surat kepemilikan perusahaan", isCorrect = false },
                new AnswerBook { Text = "Bukti meminjamkan uang ke pihak lain", isCorrect = true },
                new AnswerBook { Text = "Tabungan jangka pendek", isCorrect = false },
                new AnswerBook { Text = "Bukti belanja online", isCorrect = false }
            }
        }
    },

    // 6. Keuntungan Reksa Dana
    new StudyBook
    {
        Text = "Reksa dana mengumpulkan uang dari banyak investor untuk dibelikan aset (saham/obligasi) oleh manajer investasi. Cocok untuk pemula karena dikelola profesional.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa keuntungan reksa dana?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Bisa kaya mendadak", isCorrect = false },
                new AnswerBook { Text = "Bebas pajak selamanya", isCorrect = false },
                new AnswerBook { Text = "Uang bisa diambil kapan saja", isCorrect = false },
                  new AnswerBook { Text = "Dikelola oleh profesional", isCorrect = true }
            }
        }
    },

    // 7. Perhitungan Bunga Pinjaman
    new StudyBook
    {
        Text = "Bunga pinjaman adalah biaya tambahan saat meminjam uang. Contoh: Pinjam Rp1.000.000 dengan bunga 10% per tahun, setelah 1 tahun kembalikan Rp1.100.000.",
        QuestionBook = new QuestionBook
        {
            Text = "Jika pinjam Rp1.000.000 dengan bunga 10% per tahun, berapa total pengembalian setelah 1 tahun?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Rp1.000.000", isCorrect = false },
                new AnswerBook { Text = "Rp1.050.000", isCorrect = false },
                new AnswerBook { Text = "Rp1.100.000", isCorrect = true },
                new AnswerBook { Text = "Rp1.200.000", isCorrect = false }
            }
        }
    },

    // 8. Bunga Majemuk (Compound Interest)
    new StudyBook
    {
        Text = "Bunga majemuk adalah bunga yang dihitung dari pokok + bunga sebelumnya. Contoh: Tabung Rp1.000.000 dengan bunga 5% per tahun, setelah 3 tahun jadi Rp1.157.625 (bukan Rp1.150.000).",
        QuestionBook = new QuestionBook
        {
            Text = "Jika tabung Rp1.000.000 dengan bunga 5% per tahun selama 3 tahun, berapa uang akhir?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Lebih dari Rp1.150.000", isCorrect = true },
                new AnswerBook { Text = "Tepat Rp1.150.000", isCorrect = false },
                new AnswerBook { Text = "Kurang dari Rp1.150.000", isCorrect = false },
                new AnswerBook { Text = "Tidak bisa dihitung", isCorrect = false }
            }
        }
    },

    // 9. Pinjol Legal vs Ilegal
    new StudyBook
    {
        Text = "Pinjaman online (pinjol) yang legal harus terdaftar dan diawasi oleh Otoritas Jasa Keuangan (OJK). Hindarilah menggunakan layanan pinjol ilegal yang biasanya mengenakan bunga sangat tinggi, menyalahgunakan data pribadi, atau melakukan tindakan intimidasi terhadap peminjam.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa yang harus dilakukan sebelum memakai pinjol?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Pastikan terdaftar di OJK", isCorrect = true },
                new AnswerBook { Text = "Pinjam tanpa cek syarat", isCorrect = false },
                new AnswerBook { Text = "Pinjam dari aplikasi terlarang", isCorrect = false },
                new AnswerBook { Text = "Bagikan data pribadi", isCorrect = false }
            }
        }
    },

    // 10. Inflasi
    new StudyBook
    {
        Text = "Inflasi adalah kenaikan harga barang/jasa secara terus-menerus. Contoh: Es teh yang dulu Rp5.000 sekarang Rp7.000. Inflasi mengurangi daya beli uang.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa itu inflasi?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Harga barang turun drastis", isCorrect = false },
                new AnswerBook { Text = "Kenaikan harga barang/jasa terus-menerus", isCorrect = true },
                new AnswerBook { Text = "Diskon besar-besaran", isCorrect = false },
                new AnswerBook { Text = "Uang bertambah banyak", isCorrect = false }
            }
        }
    },

    // 11. Dampak Inflasi pada Tabungan
    new StudyBook
    {
        Text = "Jika tabungan berbunga 1% tapi inflasi 3%, uang Anda kehilangan nilai. Contoh: Rp100.000 jadi Rp101.000 dalam setahun, tapi daya belinya turun karena harga naik 3%.",
        QuestionBook = new QuestionBook
        {
            Text = "Jika tabunganmu berbunga 1% dan inflasi 3%, setelah setahun uangmu bisa membeli...",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Lebih banyak barang", isCorrect = false },
                new AnswerBook { Text = "Sama seperti sekarang", isCorrect = false },
                new AnswerBook { Text = "Tidak tahu", isCorrect = false },
                       new AnswerBook { Text = "Lebih sedikit barang", isCorrect = true }
            }
        }
    },

    // 12. Saham vs Reksa Dana
    new StudyBook
    {
        Text = "Membeli saham individu memiliki risiko lebih tinggi karena kinerjanya bergantung sepenuhnya pada satu perusahaan. Sebaliknya, reksa dana saham dianggap lebih aman karena dana diinvestasikan pada banyak saham dari berbagai perusahaan, sehingga risikonya tersebar melalui diversifikasi.",
        QuestionBook = new QuestionBook
        {
            Text = "Apakah beli saham satu perusahaan lebih aman daripada reksa dana saham?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Ya, karena lebih fokus", isCorrect = false },
                new AnswerBook { Text = "Tidak, karena lebih berisiko", isCorrect = true },
                new AnswerBook { Text = "Tergantung mood pasar", isCorrect = false },
                new AnswerBook { Text = "Sama saja", isCorrect = false }
            }
        }
    },

    // 13. Manfaat Asuransi
    new StudyBook
    {
        Text = "Asuransi, seperti asuransi kesehatan, jiwa, dan kendaraan, berfungsi untuk melindungi dari risiko finansial yang tidak terduga. Misalnya, asuransi kesehatan dapat membantu menanggung biaya perawatan medis atau rawat inap di rumah sakit.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa manfaat utama asuransi?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Untuk menabung bulanan", isCorrect = false },
                new AnswerBook { Text = "Agar dapat bunga tinggi", isCorrect = false },
                new AnswerBook { Text = "Diskon belanja", isCorrect = false },
                new AnswerBook { Text = "Perlindungan dari risiko finansial", isCorrect = true },
            }
        }
    },

    // 14. Tujuan BPJS Kesehatan
    new StudyBook
    {
        Text = "BPJS Kesehatan (Badan Penyelenggara Jaminan Sosial Kesehatan) adalah program jaminan kesehatan nasional yang diselenggarakan oleh pemerintah Indonesia dan dibiayai melalui iuran masyarakat. Program ini didasarkan pada prinsip gotong royong, di mana iuran dari peserta sehat membantu menanggung biaya perawatan peserta yang sakit, sehingga seluruh rakyat dapat memperoleh layanan kesehatan yang terjangkau dan merata.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa tujuan BPJS Kesehatan?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Gantikan asuransi swasta", isCorrect = false },
                new AnswerBook { Text = "Berikan pinjaman medis", isCorrect = false },
                new AnswerBook { Text = "Sediakan layanan kesehatan terjangkau", isCorrect = true },
                new AnswerBook { Text = "Jual obat murah", isCorrect = false }
            }
        }
    },

    // 15. Compound Interest untuk Pensiun
    new StudyBook
    {
        Text = "Bunga majemuk (compound interest) membuat uang tumbuh eksponensial. Contoh: Ani menabung Rp500.000/bulan sejak usia 25 tahun akan lebih kaya saat pensiun daripada Budi yang mulai menabung Rp1.000.000/bulan di usia 35 tahun.",
        QuestionBook = new QuestionBook
        {
            Text = "Ani mulai menabung Rp500.000 per bulan sejak usia 25 tahun, sedangkan Budi mulai menabung Rp1.000.000 per bulan sejak usia 35 tahun. Keduanya menabung sampai usia 55 tahun dengan bunga majemuk 6% per tahun. Siapa yang akan memiliki total tabungan lebih besar saat pensiun?.",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Ani", isCorrect = true },
                new AnswerBook { Text = "Budi", isCorrect = false },
                new AnswerBook { Text = "Sama besar", isCorrect = false },
                new AnswerBook { Text = "Tidak tahu", isCorrect = false }
            }
        }
    },

    // 16. Saving vs Investing
    new StudyBook
    {
        Text = "Perbedaan saving dan investing: \nMenabung adalah menyimpan uang untuk kebutuhan jangka pendek dengan risiko rendah, seperti di rekening tabungan. Sebaliknya, investasi bertujuan untuk jangka panjang dengan risiko lebih tinggi, namun potensi keuntungannya juga lebih besar, seperti pada saham atau reksa dana.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa perbedaan saving dan investing?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Sama saja", isCorrect = false },
                new AnswerBook { Text = "Saving untuk jangka panjang, investing untuk pendek", isCorrect = false },
                new AnswerBook { Text = "Saving aman untuk kebutuhan mendesak, investing berpotensi untung besar jangka panjang", isCorrect = true },
                new AnswerBook { Text = "Investing lebih aman karena di bank", isCorrect = false }
            }
        }
    },

    // 17. Investasi Bodong
    new StudyBook
    {
        Text = "Investasi bodong biasanya menjanjikan untung besar dalam waktu singkat tanpa risiko. Ingat: Jika terlalu bagus untuk jadi kenyataan, kemungkinan besar penipuan.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa yang harus dilakukan jika ditawari investasi janji untung 50% dalam 1 bulan tanpa risiko?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Langsung setor uang", isCorrect = false },
                new AnswerBook { Text = "Pinjam uang untuk ikut", isCorrect = false },
                new AnswerBook { Text = "Waspada karena mungkin penipuan", isCorrect = true },
                new AnswerBook { Text = "Ajakin teman gabung", isCorrect = false }
            }
        }
    },

    // 18. Pencurian Identitas
    new StudyBook
    {
        Text = "Jangan sembarangan berikan data pribadi (KTP, rekening, tanggal lahir) karena bisa disalahgunakan untuk pinjaman ilegal atau penipuan.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa risiko utama memberikan KTP dan data pribadi ke aplikasi investasi tidak jelas?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Akun media sosial diretas", isCorrect = false },
                new AnswerBook { Text = "Penipuan investasi dan pencurian identitas", isCorrect = true },
                new AnswerBook { Text = "Kartu ATM diblokir", isCorrect = false },
                new AnswerBook { Text = "Tidak ada risiko", isCorrect = false }
            }
        }
    },

    // 19. Jenis Pajak
new StudyBook
{
    Text = "Pajak penghasilan (PPh) dibayar langsung dari gaji atau penghasilan. Pajak tidak langsung seperti PPN dibayar secara otomatis saat kita membeli barang atau jasa, karena sudah termasuk dalam harga.",

    QuestionBook = new QuestionBook
    {
        Text = "Pada tanggal 5 Agustus, Dino menerima gaji bulanan dan gajinya sudah dipotong Pajak Penghasilan (PPh). Tanggal 12 Agustus, ia membayar pajak kendaraan. Dua hari kemudian, ia membayar parkir di mal. Terakhir, pada 16 Agustus, Dino berbelanja kebutuhan rumah di supermarket. Kapan Dino terakhir kali membayar pajak?",

        answer = new List<AnswerBook>
        {
            new AnswerBook { Text = "Saat membayar PPh", isCorrect = false },
            new AnswerBook { Text = "Saat membayar pajak kendaraan", isCorrect = false },
            new AnswerBook { Text = "Saat membayar parkir", isCorrect = false },
            new AnswerBook { Text = "Saat berbelanja di supermarket (karena terkena PPN)", isCorrect = true }
        }
    }
},


    // 20. Tax Avoidance vs Evasion
    new StudyBook
    {
        Text = "Tax avoidance adalah upaya untuk mengurangi beban pajak secara sah dan sesuai aturan hukum. Contohnya, seseorang atau perusahaan memanfaatkan insentif pajak atau celah dalam peraturan untuk membayar pajak lebih sedikit, namun tetap legal. Sementara itu, tax evasion adalah tindakan menghindari pajak secara ilegal, misalnya dengan menyembunyikan penghasilan, membuat laporan palsu, atau tidak melaporkan pajak sama sekali. Praktik ini melanggar hukum dan dapat dikenai sanksi pidana.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa beda tax avoidance dan tax evasion?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Tax avoidance hanya untuk perusahaan", isCorrect = false },
                new AnswerBook { Text = "Tax evasion legal, tax avoidance ilegal", isCorrect = false },
                new AnswerBook { Text = "Tax avoidance legal, tax evasion ilegal", isCorrect = true },
                new AnswerBook { Text = "Tax evasion dilakukan lewat investasi", isCorrect = false }
            }
        }
    },

    // 21. Cara Bank Mendapat Untung
    new StudyBook
    {
        Text = "Bank memperoleh keuntungan dari selisih suku bunga (spread) antara dana yang mereka terima dan dana yang mereka pinjamkan. Misalnya, jika bunga tabungan yang dibayarkan kepada nasabah adalah 2%, sementara bunga pinjaman yang dikenakan kepada peminjam adalah 10%, maka bank mendapatkan keuntungan sebesar 8% dari selisih tersebut..",
        QuestionBook = new QuestionBook
        {
            Text = "Bagaimana bank mendapatkan keuntungan utama?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Simpan uang nasabah", isCorrect = false },
                new AnswerBook { Text = "Dari biaya administrasi", isCorrect = false },
                new AnswerBook { Text = "Jual properti", isCorrect = false },
                new AnswerBook { Text = "Dari selisih bunga pinjaman dan tabungan", isCorrect = true },
            }
        }
    },

    // 22. Jenis Bank
    new StudyBook
    {
        Text = "Bank Sentral (Bank Indonesia) bertugas mengatur kebijakan moneter, menjaga kestabilan nilai rupiah, dan mengawasi sistem perbankan. Sementara itu, Bank Umum melayani berbagai layanan seperti tabungan dan kredit, sedangkan BPR (Bank Perkreditan Rakyat) fokus pada pemberian kredit berskala kecil dan tidak melayani transaksi valuta asing atau giro.",
        QuestionBook = new QuestionBook
        {
            Text = "Bank apa yang bertugas mengawasi bank lain?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Bank Umum", isCorrect = false },
                new AnswerBook { Text = "Bank Devisa", isCorrect = false },
                new AnswerBook { Text = "Bank Sentral", isCorrect = true },
                new AnswerBook { Text = "Bank Perkreditan Rakyat", isCorrect = false }
            }
        }
    },

    // 23. Fungsi Bank
    new StudyBook
    {
        Text = "Fungsi utama bank sebagai perantara keuangan:\n1. Menghubungkan penabung dan peminjam.\n2. Menyediakan layanan pembayaran (transfer, kartu).\n3. Menjaga stabilitas sistem keuangan.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa fungsi utama bank?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Jual produk investasi", isCorrect = false },
                new AnswerBook { Text = "Perantara antara penabung dan peminjam", isCorrect = true },
                new AnswerBook { Text = "Sediakan barang elektronik", isCorrect = false },
                new AnswerBook { Text = "Atur gaji pegawai", isCorrect = false }
            }
        }
    },

    // 24. Layanan Digital Bank
    new StudyBook
    {
        Text = "Layanan digital perbankan memudahkan nasabah bertransaksi tanpa harus ke kantor, seperti melalui mobile banking, internet banking, QRIS, dan transfer online.",
        QuestionBook = new QuestionBook
        {
            Text = "Manakah layanan digital bank?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Bayar pajak di kantor", isCorrect = false },
                new AnswerBook { Text = "Mobile banking", isCorrect = true },
                new AnswerBook { Text = "Beli emas", isCorrect = false },
                new AnswerBook { Text = "Bayar tunai di kasir", isCorrect = false }
            }
        }
    },

    // 25. Peran Bank dalam Ekonomi
    new StudyBook
    {
        Text = "Bank berperan penting dalam ekonomi dengan:\n1. Memberikan kredit untuk usaha.\n2. Mendukung UMKM.\n3. Mengatur uang beredar.",
        QuestionBook = new QuestionBook
        {
            Text = "Apa salah satu peran bank dalam ekonomi?",
            answer = new List<AnswerBook>
            {
                new AnswerBook { Text = "Tentukan harga pasar", isCorrect = false },
                new AnswerBook { Text = "Berikan pinjaman untuk usaha kecil", isCorrect = true },
                new AnswerBook { Text = "Produksi barang", isCorrect = false },
                new AnswerBook { Text = "Buat aturan pemerintah", isCorrect = false }
            }
        }
    }
};
    private void Awake()
    {
        _onnextButton.onClick.AddListener(OnNext);
        Setup();
    }

    private void OnEnable()
    {
        currentStatus = 0;
        Setup();
    }

    private void Setup()
    {
        int dayIndex = Mathf.Clamp(SaveV2.Data.CurrentDay - 1, 0, studyt.Count - 1);

        if (currentStatus == 0)
        {
            // Mode belajar
            _learningText.gameObject.SetActive(true);
            _onnextButton.gameObject.SetActive(true);

            _QuestionText.gameObject.SetActive(false);
            SetAnswerButtonsActive(false);
            ClearAnswerListeners();

            _learningText.text = studyt[dayIndex].Text;
        }
        else if (currentStatus == 1)
        {
            // Mode pertanyaan
            _learningText.gameObject.SetActive(false);
            _onnextButton.gameObject.SetActive(false);

            _QuestionText.gameObject.SetActive(true);
            SetAnswerButtonsActive(true);
            ClearAnswerListeners();

            if (studyt[dayIndex].QuestionBook != null)
            {
                var q = studyt[dayIndex].QuestionBook;
                _QuestionText.text = q.Text;

                SetAnswer(_answer1, q.answer[0]);
                SetAnswer(_answer2, q.answer[1]);
                SetAnswer(_answer3, q.answer[2]);
                SetAnswer(_answer4, q.answer[3]);
            }
        }
    }

    private void SetAnswer(Button button, AnswerBook answer)
    {
        SetButtonText(button, answer.Text);
        button.onClick.AddListener(() =>
        {
            if (answer.isCorrect)
            {
                StartCoroutine(OnCorrect());
            }
            else
            {
                DialogManager.Instance.StartWrongAnswer();
                SaveV2.Data.WrongAnswer++;
                SaveV2.SaveDataToFile();
            }
        });
    }

    private void OnNext()
    {
        currentStatus++;
        Setup();
    }

    private IEnumerator OnCorrect()
    {
        if (currentStatus != 0)
        {
            currentStatus = 0; // reset status untuk siklus berikutnya


            listBelanjaStory.RemoveTodoByText("Belajar");

            var data = SaveV2.Data;
            data.Study();
            data.RightAnswer++;
            SaveV2.SaveDataToFile();
            StartCoroutine(PlayCheckmarkTMP(_checkmark1));

            if (data.CurrentDialog == 3)
            {
                SaveV2.Data.CurrentArrow++;
                SaveV2.SaveDataToFile();
                DialogManager.Instance.StartoDialogDay1_2();
            }

            worldUIV2.RefreshStates();
            yield return new WaitForSeconds(1.5f);
            _onClose?.Invoke();
        }

    }


    private IEnumerator PlayCheckmarkTMP(TextMeshProUGUI checkmarkTMP)
    {
        CanvasGroup cg = checkmarkTMP.GetComponent<CanvasGroup>();
        RectTransform rt = checkmarkTMP.GetComponent<RectTransform>();

        if (cg == null || rt == null)
        {
            Debug.LogWarning("Checkmark missing CanvasGroup or RectTransform!");
            yield break;
        }

        cg.alpha = 0f;
        rt.localScale = Vector3.zero;

        float t = 0f;
        float duration = 0.3f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;

            cg.alpha = Mathf.Lerp(0f, 1f, progress);
            rt.localScale = Vector3.LerpUnclamped(Vector3.zero, Vector3.one * 1.2f, Mathf.SmoothStep(0, 1, progress));

            yield return null;
        }

        rt.localScale = Vector3.one;

        yield return new WaitForSeconds(0.5f); // delay sebelum lanjut'       
        cg.alpha = 0f;

    }

    private void SetAnswerButtonsActive(bool isActive)
    {
        _answer1.gameObject.SetActive(isActive);
        _answer2.gameObject.SetActive(isActive);
        _answer3.gameObject.SetActive(isActive);
        _answer4.gameObject.SetActive(isActive);
    }

    private void SetButtonText(Button button, string text)
    {
        var tmp = button.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.text = text;
        }
    }

    private void ClearAnswerListeners()
    {
        _answer1.onClick.RemoveAllListeners();
        _answer2.onClick.RemoveAllListeners();
        _answer3.onClick.RemoveAllListeners();
        _answer4.onClick.RemoveAllListeners();
    }


}

[System.Serializable]
public class StudyBook
{
    public string Text;
    public QuestionBook QuestionBook;
}

[System.Serializable]
public class QuestionBook
{
    public string Text;
    public List<AnswerBook> answer;
}

[System.Serializable]
public class AnswerBook
{
    public string Text;
    public bool isCorrect;
}
