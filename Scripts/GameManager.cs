using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Unity.VisualScripting;

public class SoruManager : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject MenuPanel;
    public GameObject OyunPanel;

    [Header("Menu Butonları")]
    public Button HayvanlarButton;
    public Button BinalarButton;
    public Button GiysiButton;
    public Button SifatButton;
    public Button YiyecekButton;
    public Button GunveayButton;
    public Button ZarflarButton;
    public Button MeslekButton; 
    public Button EvesyaButton;
    public Button UlasimaracButton;
    public Button ExitButton;
     

    [Header("Oyun UI")]
    public TMP_Text SoruText;
    public TMP_InputField CevapInput;
    public Button GonderButton;
    public TMP_Text FeedbackText;

    private Dictionary<string, string> aktifSozluk;
    private List<string> anahtarlar;
    private List<string> degerler;
    private System.Random rnd = new System.Random();
    

    private void Start()
    {
        // Menü butonlarını bağla
        HayvanlarButton.onClick.AddListener(() => SecimYap("hayvanlar.txt"));
        BinalarButton.onClick.AddListener(() => SecimYap("binalar.txt"));
        GiysiButton.onClick.AddListener(() => SecimYap("giysi.txt"));
        SifatButton.onClick.AddListener(() => SecimYap("sifat.txt"));
        YiyecekButton.onClick.AddListener(() => SecimYap("yiyecek.txt"));
        GunveayButton.onClick.AddListener(() => SecimYap("gunveay.txt"));
        ZarflarButton.onClick.AddListener(() => SecimYap("zarflar.txt"));
        MeslekButton.onClick.AddListener(() => SecimYap("meslekler.txt"));
        EvesyaButton.onClick.AddListener(() => SecimYap("evesyalari.txt"));
        UlasimaracButton.onClick.AddListener(() => SecimYap("ulasimarac.txt"));
    


        // Gönder butonu
        CevapInput.onEndEdit.AddListener(OnSubmitFromInput);
        ExitButton.onClick.AddListener(MenueDon);
        
        FeedbackText.text = "";
    }
    public void MenueDon()
    {
        Debug.Log("Menüye dönüldü");

        StopAllCoroutines();

    // Paneller
        OyunPanel.SetActive(false);
        MenuPanel.SetActive(true);

    // UI temizliği
        SoruText.text = "";
        FeedbackText.text = "";
        CevapInput.text = "";
        CevapInput.DeactivateInputField();

    // Listeleri sıfırla
        anahtarlar?.Clear();
        degerler?.Clear();
        aktifSozluk = null;
    }
    void SecimYap(string dosyaAdi)
    {
        MenuPanel.SetActive(false);
        OyunPanel.SetActive(true);

        if (FeedbackText != null) FeedbackText.gameObject.SetActive(true);
        if (SoruText != null) SoruText.gameObject.SetActive(true);
        if (CevapInput != null) CevapInput.gameObject.SetActive(true);

        aktifSozluk = SozlukOku(dosyaAdi);
        anahtarlar = new List<string>(aktifSozluk.Keys);
        degerler = new List<string>(aktifSozluk.Values);

        CevapInput.onEndEdit.RemoveListener(OnSubmitFromInput);
        CevapInput.onEndEdit.AddListener(OnSubmitFromInput);

        YeniSoru();
        CevapInput.ActivateInputField();
    }
    private void OnSubmitFromInput(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        CevabiKontrolEt();
        CevapInput.ActivateInputField();
    }

    void YeniSoru()
    {
        if (anahtarlar.Count == 0)
        {
            FeedbackText.text = "Tebrikler! Tüm kelimeler bitti.";
            return;
        }

        int i = rnd.Next(anahtarlar.Count);

        SoruText.text = anahtarlar[i];
        CevapInput.text = "";
    }
    private System.Collections.IEnumerator GeciciFeedback(string mesaj, float sure)
{
    FeedbackText.text = mesaj;
    yield return new WaitForSeconds(sure);
    FeedbackText.text = "";
}


   void CevabiKontrolEt()
{
    string cevap = CevapInput.text.Trim().ToLower();
    int index = anahtarlar.IndexOf(SoruText.text);

    if (index == -1) return;

    string dogru = degerler[index];

    if (cevap == dogru)
    {
        FeedbackText.text = "Doğru!";
        anahtarlar.RemoveAt(index);
        degerler.RemoveAt(index);

        Invoke(nameof(YeniSoru), 1f); // sadece doğruysa yeni soruya geç
    }
    else
    {
        StartCoroutine(GeciciFeedback("Yanlış! Doğrusu: " + dogru, 3f));
        CevapInput.text = "";
        CevapInput.ActivateInputField();
    }
}


    Dictionary<string, string> SozlukOku(string dosyaAdi)
    {
        TextAsset txt = Resources.Load<TextAsset>(dosyaAdi.Replace(".txt",""));
        Dictionary<string, string> soz = new Dictionary<string, string>();

        foreach (string satir in txt.text.Split('\n'))
        {
            string[] p = satir.Split(',');
            if (p.Length == 2)
            {
                string tr = p[0].Trim();
                string it = p[1].Trim();
                soz[tr] = it;
            }
        }
        return soz;
    }
}
