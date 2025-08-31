using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class DialogManager : MonoBehaviour
{
    public static DialogManager Instance { get; private set; }

    [SerializeField] DialogV2 _dialogV2;

    [Header("Auto Play Dialog on Start")]
    [SerializeField] private bool _playOnStart = true;
    [SerializeField] ArrowGuideV2 arrowGuideV2;

    private bool _doNothing = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (SaveV2.Data.CurrentDialog == 1 && _playOnStart)
        {
            StartIntroDialog();
        }
    }

    void OnEnable()
    {
        DialogV2.s_OnDialogStart += OnDialogStarted;
        DialogV2.s_OnDialogFinished += OnDialogFinished;
        DialogV2.s_OnDialogNext += OnDialogNext;
    }

    void OnDisable()
    {
        DialogV2.s_OnDialogStart -= OnDialogStarted;
        DialogV2.s_OnDialogFinished -= OnDialogFinished;
        DialogV2.s_OnDialogNext -= OnDialogNext;
    }


    DialogContentReflection[] intro = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.MC,
        "Akhirnya... lulus juga.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Sekarang tinggal sendiri, di kota kecil, kamar kos sempit, uang pas-pasan...\nCuma Rp800 ribu. Gila, bener-bener mulai dari nol.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "(Melihat koper)",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Sabun? Odol? ...Duh, nggak kepikiran. Ternyata hidup sendiri ribet juga, ya.",
        SusLevel.MC
    ),
   new DialogContentReflection(
        DialogActor.System,
        "Kamu harus beli semuanya. Nggak ada yang ngurus kamu lagi sekarang.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Klik icon **Belanja** di bawah, lalu pilih sabun mandi & pasta gigi.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Oke... belanja pertama dalam hidup sendiri. Harus pintar pilih yang penting dulu.",
        SusLevel.MC
    )
    };

    DialogContentReflection[] day1_1 = new DialogContentReflection[]
        {
    new DialogContentReflection(
        DialogActor.MC,
        "Oke, semua barang udah kebeli...",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Tapi... aku harus pastiin uangku cukup buat sebulan ke depan.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Yahh... nanti aja deh mikirinnya.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Sepertinya aku harus mulai belajar lagi... sambil cari kerja, pelan-pelan.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "(Gerakkan analog untuk berjalan menuju meja belajar)",
        SusLevel.System
    ),
        };


    DialogContentReflection[] day1_2 = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.MC,
        "Huft... capek banget belajar seharian.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Tidur dulu, ah...",
        SusLevel.MC
    ),
     new DialogContentReflection(
        DialogActor.System,
        "(Gerakkan analog untuk berjalan menuju tempat tidur)",
        SusLevel.System
    ),
 };


    DialogContentReflection[] day2_1 = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.MC,
        "*Ughh...* perutku keroncongan.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Aku lupa beli makanan kemarin. Mana uang tinggal sedikit lagi.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Nggak bisa terus-terusan begini... harus mulai atur pengeluaran dengan lebih hati-hati.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Klik icon **Belanja Makanan**, cari makanan. Kamu butuh energi buat bertahan hidup.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Oke... cari makanan yang enak.",
        SusLevel.MC
    ),
    };
    DialogContentReflection[] day2_2 = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.System,
        "Makan bukan cuma soal kenyang dan enak.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Kalau kamu lupa makan, mood bisa turun... dan itu bakal pengaruhi segalanya.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Ingat baik-baik: makan *setiap hari*. Jangan disepelekan.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Kalau uangmu habis, kamu akan mengalami **Game Over**.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Kalau mood dan tenagamu sampai nol, itu juga bisa bikin kamu **Game Over**.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Iya... makan tiap hari. Jaga mood, jaga tenaga.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Hmm... masih sore. Mungkin aku bisa mulai cek lowongan kerja, atau lanjut belajar.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Sebelum tidur, pastikan semua to-do list harianmu sudah selesai.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Kalau kamu tidur tanpa menyelesaikannya, hari berikutnya bisa jadi lebih berat.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.System,
        "(Cek dan selesaikan semua tugas harianmu sebelum menuju tempat tidur)",
        SusLevel.System
    ),
    };


    DialogContentReflection[] unfinishedTask = new DialogContentReflection[]
       {
    new DialogContentReflection(
        DialogActor.System,
        "Kamu belum menyelesaikan semua tugas harianmu.",
        SusLevel.System
    ),

       };

    DialogContentReflection[] alreadyStudy = new DialogContentReflection[]
       {
    new DialogContentReflection(
        DialogActor.System,
        "Kamu sudah belajar hari ini. Lanjutkan besok.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Oke, aku akan lanjut belajar besok.",
        SusLevel.MC
    )
       };

    DialogContentReflection[] wrongAnswer = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.System,
        "Ups, itu belum tepat. Coba lagi, ya!",
        SusLevel.System
    ),
    };

    DialogContentReflection[] day4_1 = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.MC,
        "Aku jadi mikir soal masa depan. Nabung aja kayaknya nggak cukup...",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Kayaknya aku harus mulai belajar investasi, biar uang nggak cuma ngendap.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Investasi bisa bantu kamu tumbuh lebih cepat, tapi jangan asal ikut-ikutan.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Iya... aku mau pelajari dulu risikonya. Yang penting dimulai dari yang kecil dan aman dulu.",
        SusLevel.MC
    )
    };


    DialogContentReflection[] day6_1 = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.MC,
        "Hari ini temanku minjam uang. Aku bingung mau nolak atau bantu...",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Hati-hati. Kalau kamu bantu terus tanpa batas, kamu bisa rugi sendiri.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Iya... aku harus pastikan dulu dia bisa bertanggung jawab. Jangan sampai jadi kebiasaan.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Dan ingat, meminjamkan uang juga harus sesuai kemampuanmu, bukan karena nggak enak nolak.",
        SusLevel.System
    )
    };


    DialogContentReflection[] day9_1 = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.MC,
        "Hari ini aku dikasih uang saku tambahan sama orang tua. Rasanya senang banget!",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Senang sih boleh, tapi jangan langsung habis dipakai semua ya...",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Iya juga ya... Harusnya sebagian ditabung dulu, siapa tahu nanti butuh.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Nah, itu baru bijak. Belajar ngatur uang dari sekarang bakal bikin kamu lebih siap nanti.",
        SusLevel.System
    )
    };


    DialogContentReflection[] day13_1 = new DialogContentReflection[]
{
    new DialogContentReflection(
        DialogActor.MC,
        "Aku baru aja ikut investasi yang katanya bisa kasih untung 2 kali lipat dalam seminggu… tapi uangku malah hilang.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Duh… itu ciri-ciri investasi bodong. Kalau terlalu bagus buat jadi kenyataan, biasanya ada yang gak beres.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Aku terlalu tergiur sama keuntungannya, jadi nggak periksa dulu apakah itu aman.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Pelajaran penting, ya. Investasi itu harus logis, terdaftar resmi, dan risikonya harus jelas. Jangan cuma tergiur janji manis.",
        SusLevel.System
    )
    };


    DialogContentReflection[] day16_1 = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.MC,
        "Aku jatuh sakit minggu ini… dan ternyata biaya berobatnya mahal banget. Aku gak punya asuransi.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Wah, itu berat ya. Asuransi kesehatan penting banget buat lindungi kita dari biaya tak terduga.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Iya, andai aku daftar BPJS Kesehatan dari dulu… mungkin gak akan seberat ini.",
        SusLevel.MC
    ),
    };

    DialogContentReflection[] day20_1 = new DialogContentReflection[]
    {
    new DialogContentReflection(
        DialogActor.MC,
        "Aku mulai mikir soal pensiun. Tapi kok rasanya jauh banget, padahal sebenarnya makin ditunda, makin berat ya hitungannya?",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Benar. Dana pensiun adalah bentuk perencanaan keuangan jangka panjang yang harus mempertimbangkan inflasi, life expectancy, dan gaya hidup pensiun.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Jadi seharusnya mulai sekarang aku simpan di instrumen yang bisa ngalahin inflasi ya? Kayak reksa dana saham atau DPLK?",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Tepat. Semakin dini kamu mulai, kamu bisa memanfaatkan efek compounding return. Dan pastikan diversifikasi aset biar nggak terlalu berisiko.",
        SusLevel.System
    )
    };


DialogContentReflection[] day21_1 = new DialogContentReflection[]
{
    new DialogContentReflection(
        DialogActor.MC,
        "Baru aja dapet uang tambahan. Terus langsung liat ada konser minggu depan... duh, pengen banget nonton.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Wah, konser ya? Seru sih. Tapi coba dipikir dulu, kira-kira itu masuk prioritas sekarang atau cuma pengen doang?",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Itu dia... lagi seneng-senengnya dengerin lagunya akhir-akhir ini. Tapi aku juga lagi nyoba buat lebih ngerem pengeluaran.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Kadang nggak apa-apa ngasih reward buat diri sendiri. Tapi kalau tiap ada uang langsung habis, nanti bingung pas butuh beneran.",
        SusLevel.System
    ),
    new DialogContentReflection(
        DialogActor.MC,
        "Iya sih... konsernya tinggal seminggu lagi. Liat nanti deh, aku pikirin dulu.",
        SusLevel.MC
    ),
    new DialogContentReflection(
        DialogActor.System,
        "Pilihan ada di tanganmu. Yang penting, jangan nyesel — entah kamu nonton, atau nggak.",
        SusLevel.System
    )
};

    public void StartoDialogDay21_1()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();


        var dialogList = new List<DialogContent>();
        foreach (var line in day21_1)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }


    public void StartoDialogDay20_1()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();


        var dialogList = new List<DialogContent>();
        foreach (var line in day20_1)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }


    public void StartoDialogDay16_1()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();


        var dialogList = new List<DialogContent>();
        foreach (var line in day16_1)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }


    public void StartoDialogDay13_1()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();


        var dialogList = new List<DialogContent>();
        foreach (var line in day13_1)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }




    public void StartoDialogDay9_1()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();


        var dialogList = new List<DialogContent>();
        foreach (var line in day9_1)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }




    public void StartoDialogDay4_1()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();


        var dialogList = new List<DialogContent>();
        foreach (var line in day4_1)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }

    public void StartoDialogDay6_1()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();


        var dialogList = new List<DialogContent>();
        foreach (var line in day6_1)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }



    public void StartIntroDialog()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();


        var dialogList = new List<DialogContent>();
        foreach (var line in intro)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }


    public void StartoDialogDay1_1()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();


        var dialogList = new List<DialogContent>();
        foreach (var line in day1_1)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }


    public void StartoDialogDay1_2()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();

        var dialogList = new List<DialogContent>();
        foreach (var line in day1_2)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }

    public void StartoDialogDay2_1()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();

        var dialogList = new List<DialogContent>();
        foreach (var line in day2_1)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }

    public void StartoDialogDay2_2()
    {
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();

        var dialogList = new List<DialogContent>();
        foreach (var line in day2_2)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }

    public void StartoDialogDayUnfinishedTask()
    {
        _doNothing = true;
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();

        var dialogList = new List<DialogContent>();
        foreach (var line in unfinishedTask)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }

    public void StartAlreadyStudi()
    {
        _doNothing = true;
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();

        var dialogList = new List<DialogContent>();
        foreach (var line in alreadyStudy)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }


    public void StartWrongAnswer()
    {
        _doNothing = true;
        DialogData tempDialog = ScriptableObject.CreateInstance<DialogData>();

        var dialogList = new List<DialogContent>();
        foreach (var line in wrongAnswer)
        {
            dialogList.Add(line.ToDialogContent());
        }

        typeof(DialogData)
            .GetField("_content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(tempDialog, dialogList.ToArray());

        Debug.Log("SetDataAndPlay started with playOnStart: " + _playOnStart);
        _dialogV2.SetDataAndPlay(tempDialog);
    }



    void OnDialogStarted(DialogData data)
    {
        Debug.Log("Dialog started: " + data.name);
    }

    void OnDialogFinished(DialogData data)
    {
        if (_doNothing)
        {
            _doNothing = false;
            return;
        }
        if (SaveV2.Data.CurrentDialog == 1)
        {
            SaveV2.Data.CurrentDialog++;
            SaveV2.SaveDataToFile();
            return;
        }
        if (SaveV2.Data.CurrentDialog == 2)
        {
            arrowGuideV2.Show();
            arrowGuideV2.Refresh();
            SaveV2.Data.CurrentDialog++;
            SaveV2.SaveDataToFile();
            return;
        }
        if (SaveV2.Data.CurrentDialog == 3)
        {
            arrowGuideV2.Show();
            arrowGuideV2.Refresh();
            SaveV2.Data.CurrentDialog++;
            SaveV2.SaveDataToFile();
            return;
        }

        if (SaveV2.Data.CurrentDialog == 4)
        {
            arrowGuideV2.Show();
            arrowGuideV2.Refresh();
            SaveV2.Data.CurrentArrow++;
            SaveV2.Data.CurrentDialog++;
            SaveV2.SaveDataToFile();
            return;
        }

        if (SaveV2.Data.CurrentDialog == 5)
        {
            SaveV2.Data.CurrentArrow++;
            SaveV2.Data.CurrentDialog++;
            SaveV2.SaveDataToFile();
            return;
        }
    }

    void OnDialogNext()
    {
        Debug.Log("Next line");
    }
}


public class DialogContentReflection
{
    public DialogActor actor;
    public string text;
    public SusLevel sus;

    public DialogContentReflection(DialogActor actor, string text, SusLevel sus)
    {
        this.actor = actor;
        this.text = text;
        this.sus = sus;
    }

    public DialogContent ToDialogContent()
    {
        var content = new DialogContent();

        typeof(DialogContent)
            .GetField("_actorRight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(content, actor);

        typeof(DialogContent)
            .GetField("_text", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(content, text);

        typeof(DialogContent)
            .GetField("_susLevel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(content, sus);

        return content;
    }
}
