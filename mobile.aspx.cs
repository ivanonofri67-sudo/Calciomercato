using System;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing.Printing;
using System.Reflection.Emit;
using System.Drawing;

public partial class mobile : System.Web.UI.Page
{
    public string localdomain;
    public string mobiledomain;
    public string localdomainsito;
    public string localdomainlevel2;
    public string titolomobile;
    public string styletitolomobile;
    
    protected void Page_Load(object sender, EventArgs e)
    {
        localdomain = "default.aspx";
        mobiledomain = "mobile.aspx";
        localdomainsito = "www.mondocalciomercato.net/mobile.aspx";
        localdomainlevel2 = "https://www.mondocalciomercato.net";
        string lkstr = "https://m.tuttomercatoweb.com";
        string lkstrhtml = "";
        string news = "";
        string grp = "";
        string idnet = "";
        string idtmw = "";
        string idword = "";
        string periodo = "";
        string vvgrp = "";
        string start = "";
        string titolomobile = "<img src=\"img/mobile-light.png\" alt=\"MONDOcalciomercato: notizie di calcio e calciomercato\"/>";
        string styletitolomobile = "";
        LBtitolomobile.Text = "<img src=\"img/mobile-light.png\" alt=\"MONDOcalciomercato: notizie di calcio e calciomercato\"/>";

        if (!IsPostBack)
        {
            news = Request.QueryString["news"];
            grp = Request.QueryString["grp"];
            idnet = Request.QueryString["idnet"];
            idtmw = Request.QueryString["idtmw"];
            if (news + "" == "")
            {
                if (grp + "" != "")
                {
                    if (grp == "/privacy-policy/")
                    {
                        //newslista.Text = "<div class=\"sx\" id=\"tcc-read\">\r\n\t<div class=\"tcc-border upper date\"><h1>Privacy Policy</h1></div>\r\n\t<div class=\"text\">\r\n\t\t<p>Il GDPR (General Data Protection Regulation) è il regolamento europeo 2016/679 relativo alla protezione delle persone fisiche con riguardo al trattamento dei dati personali, nonché alla libera circolazione di tali dati. L'obiettivo primario del GDPR è di rafforzare la sicurezza e la protezione dei dati relativi alle persone fisiche.</p>\r\n\t\t<p>Il titolare del trattamento dei dati personali TC&amp;C srl con sede legale a Piazza Dante 2, 52025 Montevarchi (AR), informa gli utenti del sito www.tuttomercatoweb.com che, in linea col principio di responsabilizzazione introdotto dal GDPR, ha avviato un modello organizzativo di gestione della protezione dei dati personali, individuando ruoli e responsabilità. In questo contesto sono stati rivisti e aggiornati i contenuti della privacy policy e della cookie policy per i siti internet gestiti da TC&amp;C srl.</p>\r\n\t</div>\r\n\t<div class=\"tcc-border upper date\">1. MODULI DI CONTATTO</div>\r\n\t<div class=\"text\">\r\n\t\t<p>Sui siti internet gestiti da TC&amp;C srl sono presenti moduli di contatto finalizzati a richieste volontarie di informazioni, i dati personali raccolti non vengono salvati né memorizzati elettronicamente ma inviati direttamente via e-mail al destinatario della richiesta di contatto. Per maggiori informazioni su questo punto si legga l'<a href=\"/privacy-policy-form\" class=\"bold underline\">apposita informativa</a>.</p>\r\n\t</div>\r\n\t<div class=\"tcc-border upper date\">2. NEWSLETTER</div>\r\n\t<div class=\"text\">\r\n\t\t<p>Su base mensile TC&amp;C srl invia per posta elettronica agli utenti che si sono iscritti alla mailing list delle newsletter che riguardano i contenuti editoriali trattati quali ad esempio il TMW Magazine e Calcio2000. I dati personali forniti dagli utenti iscritti alla mailing list sono raccolti e trattati con strumenti informatici e utilizzati al solo fine di inviare la newsletter e non saranno comunicati a terzi. Per maggiori informazioni su questo punto si legga l'<a href=\"/privacy-policy-newsletter\" class=\"bold underline\">apposita informativa</a>.</p>\r\n\t</div>\r\n\t<div class=\"tcc-border upper date\">3. COOKIE E PUBBLICITÀ</div>\r\n\t<div class=\"text\">\r\n\t\t<p>Sui siti internet gestiti da TC&amp;C srl utilizziamo cookie, anche di terze parti, per migliorare l'esperienza di navigazione e per fornirti pubblicità utile e pertinente, Per maggiori informazioni sulla cookie policy si legga l'<a href=\"/privacy-policy-cookie\" class=\"bold underline\">informativa completa</a> che riguarda l'utilizzo dei cookie e le informazioni relative alla loro de-selezione (opt-out).</p>\r\n\t</div>\r\n\t<div class=\"tcc-border upper date\">4. TDU E PRIVACY POLICY APP</div>\r\n\t<div class=\"text\">\r\n\t\t<p>Per quanto riguarda le app da noi sviluppate i termini di utilizzo e la privacy policy possono essere consultati alla pagina con l'<a href=\"/termini-di-utilizzo\" class=\"bold underline\">informativa completa</a>.</p>\r\n\t</div>\r\n\t<div class=\"tcc-border upper date\">5. DESIGNAZIONE RESPONSABILE DELLA PROTEZIONE DEI DATI (RPD)</div>\r\n\t<div class=\"text\">\r\n\t\t<p>Ai sensi dell'art. 37 del regolamento UE 2016/679 Il titolare del trattamento dei dati personali TC&amp;C srl ha provveduto a designare un responsabile della protezione dei dati personali (RPD anche conosciuto come DPO). Per qualsiasi problematica inerente la protezione dei dati personali si rilasciano i suoi dati di contatto.</p>\r\n\t\t<p>\r\n\t\t\t\t\tDati di contatto del responsabile della protezione dei dati (RPD)<br>\r\n\t\t\tEmail: dpo@daily.it\t\t\t\t</p>\r\n\t</div>\r\n\t<div class=\"text right\">\r\n\t\t<p class=\"tcc-small\">Versione informativa: 19/12/2022</p>\r\n\t</div>\r\n</div>";
                        //divdoppio = false;
                    }
                    else
                    {
                        
                        bool SqYes = true;
                        string vgrp = grp.Substring(0, grp.IndexOf("/", 1, grp.Length-1));
                        switch (vgrp)
                        {
                            case "/atalanta":
                                LBtitolomobile.Text = "ATALANTA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#0067b2");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#0067b2");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#000");
                                break;
                            case "/bologna":
                                LBtitolomobile.Text = "BOLOGNA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#002154");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#002154");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#D80000");
                                break;
                            case "/cagliari":
                                LBtitolomobile.Text = "CAGLIARI";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#002154");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#002154");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#D80000");
                                break;
                            case "/empoli":
                                LBtitolomobile.Text = "EMPOLI";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#0661A8");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#0661A8");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/fiorentina":
                                LBtitolomobile.Text = "FIORENTINA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#660099");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#660099");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#EFEFEF");
                                break;
                            case "/frosinone":
                                LBtitolomobile.Text = "FROSINONE";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#004393");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#004393");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#ffdd00");
                                break;
                            case "/genoa":
                                LBtitolomobile.Text = "GENOA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#002154");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#002154");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#D80000");
                                break;
                            case "/hellasverona":
                                LBtitolomobile.Text = "HELAS VERONA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#002e70");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#002e70");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#ffd100");
                                break;
                            case "/inter":
                                LBtitolomobile.Text = "INTER";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#221f20");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#221f20");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#0068a8");
                                break;
                            case "/juventus":
                                LBtitolomobile.Text = "JUVENTUS";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#EFEFEF");
                                break;
                            case "/lazio":
                                LBtitolomobile.Text = "LAZIO";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#003876");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#003876");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#8DD3F1");
                                break;
                            case "/lecce":
                                LBtitolomobile.Text = "LECCE";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#d90e16");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#d90e16");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#fedb0a");
                                break;
                            case "/milan":
                                LBtitolomobile.Text = "MILAN";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#DA1820");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#DA1820");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#000000");
                                break;
                            case "/monza":
                                LBtitolomobile.Text = "MONZA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#e4022e");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#e4022e");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/napoli":
                                LBtitolomobile.Text = "NAPOLI";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#0066CC");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#0066CC");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/roma":
                                LBtitolomobile.Text = "ROMA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#660000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#660000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FF9900");
                                break;
                            case "/salernitana":
                                LBtitolomobile.Text = "SALERNITANA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#8C0000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#8C0000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/sassuolo":
                                LBtitolomobile.Text = "SASSUOLO";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#0C7E38");
                                break;
                            case "/torino":
                                LBtitolomobile.Text = "TORINO";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#831D1B");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#831D1B");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#EFEFEF");
                                break;
                            case "/udinese":
                                LBtitolomobile.Text = "UDINESE";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#EFEFEF");
                                break;
                            case "/alessandria":
                                LBtitolomobile.Text = "ALESSANDRIA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#a7a7a7");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#a7a7a7");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#1f2124");
                                break;
                            case "/ascoli":
                                LBtitolomobile.Text = "ASCOLI";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#EFEFEF");
                                break;
                            case "/avellino":
                                LBtitolomobile.Text = "AVELLINO";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#00792C");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#00792C");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/bari":
                                LBtitolomobile.Text = "BARI";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#EE3123");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#EE3123");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/benevento":
                                LBtitolomobile.Text = "BENEVENTO";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#ED1C24");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#ED1C24");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFF313");
                                break;
                            case "/brescia":
                                LBtitolomobile.Text = "BRESCIA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#024EA3");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#024EA3");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/casertana":
                                LBtitolomobile.Text = "CASERTANA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#E30A15");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#E30A15");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#00336f");
                                break;
                            case "/cesena":
                                LBtitolomobile.Text = "CESENA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#EFEFEF");
                                break;
                            case "/cremonese":
                                LBtitolomobile.Text = "CREMONESE";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#e51837");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#e51837");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#949599");
                                break;
                            case "/latina":
                                LBtitolomobile.Text = "LATINA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#000000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#06367E");
                                break;
                            case "/livorno":
                                LBtitolomobile.Text = "LIVORNO";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#6d1c36");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#6d1c36");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/nocerina":
                                LBtitolomobile.Text = "NOCERINA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#DA1820");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#DA1820");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#000000");
                                break;
                            case "/palermo":
                                LBtitolomobile.Text = "ATALANTA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#FF9BCF");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#FF9BCF");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#000000");
                                break;
                            case "/parma":
                                LBtitolomobile.Text = "PARMA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#1a4093");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#1a4093");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#ffd100");
                                break;
                            case "/perugia":
                                LBtitolomobile.Text = "PERUGIA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#CC0000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#CC0000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/pescara":
                                LBtitolomobile.Text = "PESCARA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#113b63");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#113b63");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#229ed8");
                                break;
                            case "/pordenone":
                                LBtitolomobile.Text = "PORDENONE";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#41A640");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#41A640");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#000000");
                                break;
                            case "/potenza":
                                LBtitolomobile.Text = "POTENZA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#D0112B");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#D0112B");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#001758");
                                break;
                            case "/reggina":
                                LBtitolomobile.Text = "REGGINA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#8C0000");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#8C0000");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/sampdoria":
                                LBtitolomobile.Text = "SAMPDORIA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#0D1498");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#0D1498");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#FFFFFF");
                                break;
                            case "/spezia":
                                LBtitolomobile.Text = "SPEZIA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#f0eeed");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#f0eeed");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#000");
                                break;
                            case "/ternana":
                                LBtitolomobile.Text = "TERNANA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#236032");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#236032");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#ce2429");
                                break;
                            case "/turris":
                                LBtitolomobile.Text = "TURRIS";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#F23437");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#F23437");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#ffffff");
                                break;
                            case "/venezia":
                                LBtitolomobile.Text = "VENEZIA";
                                idheader.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#056537");
                                idpanel.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#056537");
                                LBtitolomobile.Style.Add(HtmlTextWriterStyle.Color, "#fe6732");
                                break;
                            default:
                                LBtitolomobile.Text= "<img src=\"img/mobile-light.png\" alt=\"MONDOcalciomercato: notizie di calcio e calciomercato\"/>";
                                SqYes = false;
                                break;
                        }

                        lkstrhtml = loadstr(lkstr + grp + start );
                        if (SqYes)
                        {
                            start = Request.QueryString["start"];
                            if (start + "" != "") { start = "&start=" + start; }
                            lkstrhtml = loadstr(lkstr + grp + start);
                            Lbcorpo.Text = newsgrpsq(lkstrhtml);
                        }
                        else
                        {
                            lkstrhtml = loadstr(lkstr + grp);
                            Lbcorpo.Text = newsgrp(lkstrhtml);
                        }
                        
                    }
                 }
                else
                {
                    lkstrhtml = loadstr(lkstr );
                    Lbcorpo.Text = newsgrp(lkstrhtml);
                }

 
            }
            else 
            {
                string vnews = news.Substring(0, news.IndexOf("/", 1, news.Length - 1));
                if (vnews == "/live-partite")
                {
                    lkstrhtml = loadstr(lkstr + news);
                    Lbcorpo.Text = newslivepartite(lkstrhtml);
                }
                else
                {
                    if (idnet + "" != "") { idnet = "&idnet=" + idnet; }
                    if (idtmw + "" != "") { idtmw = "&idtmw=" + idtmw; }
                    lkstrhtml = loadstr(lkstr + news + idnet + idtmw);
                    Lbcorpo.Text = newssele(lkstrhtml);
                }
                
                //extrachiamata = news.Substring(1, news.IndexOf("/", 1, news.Length - 1) - 1);
                
                //stylehead(lkstrhtml, extrachiamata);
                //LBmetafb = metafb(lkstrhtml);
                
                //lbdivdx.Text = divdx(lkstrhtml);
            }


                //lkstrhtml = loadstr(lkstr);
            //Lbcorpo.Text = TABcorpo(lkstrhtml);
        }
    }
    private string newsgrpsq(string myString)
    {
        string htmlcomposto = "<div id=\"container\"><div class=\"content\">";
        string myString2 = "";
        string myString3 = "";
        int _find = 0;
        int _findend = 0;
        int _findmem = 0;
        _find = myString.IndexOf("<div class=\"content", 0, myString.Length);
        if (_find != -1)
        {
            _findend = myString.IndexOf("<div id=\"mp_footer\" class=\"footer\">", _find + 21, myString.Length - _find - 21);
            if (_findend != -1)
            {
                myString2 = myString.Substring(_find + 21);
                myString2 = myString.Substring(0, _findend);

                myString2 = myString.Substring(_find + 21, _findend - _find - 21);
            }
        }
        _find = 0;
        if (_find != -1)
        {
            _findend = myString2.IndexOf("</style>", _find, myString2.Length - _find);
            if (_findend != -1)
            {

                htmlcomposto += myString2.Substring(0, _findend + 8).Replace("<a href=\"/", "<a href=\"" + mobiledomain + "?grp=/");
            }
        }
        do
        {
            _find = myString2.IndexOf("<a", _findend, myString2.Length - _findend);
            if (_find != -1)
            {
                myString3 = myString2.Substring(_find, myString2.IndexOf("</a>", _find, myString2.Length - _find) - _find);
                if (myString3.IndexOf("class=\"list-item", 0, myString3.Length) > 0)
                {
                    _findend = myString2.IndexOf("</a>", _find, myString2.Length - _find);
                    if (_findend != -1)
                    {
                        htmlcomposto += myString2.Substring(_find, _findend - _find + 4);
                        _findmem= myString2.IndexOf("<div class=\"sezioni", _findend, 30);
                        if (_findmem != -1)
                        {
                            _findend = myString2.IndexOf("</div>", _findmem, myString2.Length - _findmem);
                            if (_findend != -1)
                            {
                                htmlcomposto += myString2.Substring(_findmem, _findend - _findmem + 6);
                            }

                        }



                    }

                }
                else
                {
                    _find = -1;
                }

            }
        }
        while (_find > 0);
        
        _find = myString2.IndexOf("<div class=\"paging", _findend, myString2.Length - _findend);
        if (_find != -1)
        {
            _findend = myString2.IndexOf("</div>", _find, myString2.Length - _find);
            if (_findend != -1)
            {
                htmlcomposto += myString2.Substring(_find, _findend - _find + 6).Replace("<a href=\"/", "<a href=\"" + mobiledomain + "?grp=/");

            }
        }

        htmlcomposto += "</div></div>";

        htmlcomposto += "<div class=\"footer\">\r\n\r\n<div>© MONDOcalciomercato</div>\r\n<div class=\"small\">Testata giornalistica </div>\t\r\n<div class=\"small\"><a href=\"<% =mobiledomain %>?news=/privacy-policy/\">Privacy Policy</a></div>\r\n\t\t<div class=\"small\"><a id=\"displayConsentUiLink\" href=\"#\">Consenso Cookie</a></div>\r\n</div>";
        htmlcomposto += "</div>";
        htmlcomposto = htmlcomposto.Replace("<a href=\"https://m.tuttomercatoweb.com/", "<a href=\"" + mobiledomain + "?news=/");
        htmlcomposto = htmlcomposto.Replace("<a href=\"/", "<a href=\"" + mobiledomain + "?news=/");
        htmlcomposto = htmlcomposto.Replace("TMW", "MCM");
        htmlcomposto = htmlcomposto.Replace("VIDEO - ", "");

        return htmlcomposto;
    }
    private string newsgrp(string myString)
    {
        string htmlcomposto = "<div id=\"container\"><div class=\"content\">";
        string myString2 = "";
        string myString3 = "";
        int _find = 0;
        int _findend = 0;
        _find = myString.IndexOf("<div class=\"content", 0, myString.Length);
        if (_find != -1)
        {
            _findend = myString.IndexOf("<div id=\"mp_footer\" class=\"footer\">", _find+21, myString.Length - _find-21);
            if (_findend != -1)
            {
                myString2= myString.Substring(_find + 21);
                myString2 = myString.Substring(0, _findend);

                myString2 = myString.Substring(_find+21, _findend - _find - 21);
            }
        }
        _find = 0;
        if (_find != -1)
        {
            _findend = myString2.IndexOf("</style>", _find, myString2.Length - _find);
            if (_findend != -1)
            {

                htmlcomposto += myString2.Substring(0, _findend +8);
            }
        }
        if (_findend == -1) { _findend = 0; }
        do {
            _find = myString2.IndexOf("<a", _findend, myString2.Length - _findend);
            if (_find != -1)
            {
                myString3 = myString2.Substring(_find, myString2.IndexOf("</a>", _find, myString2.Length - _find)- _find);
                if (myString3.IndexOf("class=\"list-item", 0, myString3.Length) >0) 
                { 
                    _findend = myString2.IndexOf("</a>", _find, myString2.Length - _find);
                    if (_findend != -1)
                    {
                        htmlcomposto += myString2.Substring(_find, _findend - _find + 4);
                    }
                
                }
                else
                {
                    _find = -1;
                }
                
            }
        }
        while (_find>0);
        htmlcomposto += "</div>";
        _find = myString2.IndexOf("<div class=\"paging", _findend, myString2.Length- _findend);
        if (_find != -1)
        {
            _findend = myString2.IndexOf("</div>", _find, myString2.Length - _find);
            if (_findend != -1)
            {
                htmlcomposto += myString2.Substring(_find, _findend - _find + 6).Replace("<a href=\"/", "<a href=\"" + mobiledomain + "?grp=/");
                
            }
        }
        _find = myString2.IndexOf("var listImg", _findend, myString2.Length - _findend);
        if (_find != -1)
        {
            _find = myString2.IndexOf("<script>", _find-20, myString2.Length- _find+20);
            if (_find != -1)
            {
                _findend = myString2.IndexOf("</script>", _find, myString2.Length - _find);
                if (_findend != -1)
                {
                    htmlcomposto += myString2.Substring(_find, _findend - _find +9);
                }
            }
        }
      
        htmlcomposto += "</div>";
        htmlcomposto += "<div class=\"footer\">\r\n\r\n<div>© MONDOcalciomercato</div>\r\n<div class=\"small\">Testata giornalistica </div>\t\r\n<div class=\"small\"><a href=\"<% =mobiledomain %>?news=/privacy-policy/\">Privacy Policy</a></div>\r\n\t\t<div class=\"small\"><a id=\"displayConsentUiLink\" href=\"#\">Consenso Cookie</a></div>\r\n</div>";
        htmlcomposto += "</div>";
        htmlcomposto = htmlcomposto.Replace("<a href=\"https://m.tuttomercatoweb.com/", "<a href=\"" + mobiledomain + "?news=/");
        htmlcomposto = htmlcomposto.Replace("<a href=\"/", "<a href=\"" + mobiledomain + "?news=/");
        htmlcomposto = htmlcomposto.Replace("TMW", "MCM");
        htmlcomposto = htmlcomposto.Replace("VIDEO - ", "");
        return htmlcomposto;
    }

    private string newslivepartite(string myString)
    {
        string htmlcomposto = "";
        string myString2 = "";
        int _find = 0;
        int _findend = 0;
        int _memfind = 0;
        _find = myString.IndexOf("<div id=\"container", 0, myString.Length);
        if (_find != -1)
        {
            _findend = myString.IndexOf("<div id=\"menuPanel", _find, myString.Length - _find);
            if (_findend != -1)
            {
                htmlcomposto = myString.Substring(_find, _findend - _find - 4);
            }
        }
        _find = 0; 
        do
        {
            _find = htmlcomposto.IndexOf("adv-margin", _find, htmlcomposto.Length - _find);
            if (_find != -1)
            {
                _find = htmlcomposto.IndexOf("<div class=\"", _find-30, htmlcomposto.Length - _find+30);
                if (_find != -1)
               {
                    _findend = htmlcomposto.IndexOf("<table", _find, htmlcomposto.Length - _find);
                    if (_findend != -1)
                    {

                        htmlcomposto = htmlcomposto.Substring(0, _find) + htmlcomposto.Substring(_findend);
                    }
                }

            }
            
        }
        while (_find>0);

        //mp_footer
        string addfoot = "<div class=\"footer\">\r\n\r\n<div>© MONDOcalciomercato</div>\r\n<div class=\"small\">Testata giornalistica </div>\t\r\n<div class=\"small\"><a href=\"<% =mobiledomain %>?news=/privacy-policy/\">Privacy Policy</a></div>\r\n\t\t<div class=\"small\"><a id=\"displayConsentUiLink\" href=\"#\">Consenso Cookie</a>\r\n<script>document.getElementById('displayConsentUiLink').addEventListener('click',function(event){event.preventDefault();window.__lxG__consent__.showConsent();},false);</script>\r\n\r\n\t\t</div>\r\n</div>";
        _find = htmlcomposto.IndexOf("<div id=\"mp_footer", 0, htmlcomposto.Length - 0);
        if (_find != -1)
        {
            _findend = htmlcomposto.IndexOf("Consenso Cookie</a>", _find - 50, htmlcomposto.Length - _find + 50);
            if (_find != -1)
            {
                _findend = htmlcomposto.IndexOf("</div>", _findend, htmlcomposto.Length - _findend);
                if (_findend != -1)
                {
                    myString2 = htmlcomposto.Substring(0, _find - 10);
                    myString2 = htmlcomposto.Substring(_findend + 13);
                    htmlcomposto = htmlcomposto.Substring(0, _find - 10) + addfoot + htmlcomposto.Substring(_findend + 13) + "</div>";
                }
            }

        }
        else
        {
            _find = _memfind;
        }



        htmlcomposto = htmlcomposto.Replace("<a href=\"/", "<a href=\"" + mobiledomain + "?news=/");
        htmlcomposto = htmlcomposto.Replace("href=\"https://www.tuttomercatoweb.com/", "href=\"" + mobiledomain + "?news=/");
        htmlcomposto = htmlcomposto.Replace("href=\"https://m.tuttomercatoweb.com/", "href=\"" + mobiledomain + "?news=/");
        htmlcomposto = htmlcomposto.Replace("TMW", "MCM");

        return htmlcomposto;
    }
        
    private string newssele(string myString)
    {
        string htmlcomposto = "";
        string myString2 = "";
        int _find = 0;
        int _findend = 0;
        int _memfind = 0;

        _find = myString.IndexOf("<div id=\"container", 0, myString.Length);
        if (_find != -1)
        {
            _findend = myString.IndexOf("<div id=\"menuPanel", _find, myString.Length - _find);
            if (_findend != -1)
            {
                htmlcomposto = myString.Substring(_find, _findend - _find - 4);
            }
        }
        else
        { _find = 0; }  
        _find = htmlcomposto.IndexOf("<div class=\"articolo", 0, htmlcomposto.Length);
        if (_find != -1)
        { 
            _find = htmlcomposto.IndexOf("<style>", _find, htmlcomposto.Length- _find);
            if (_find != -1)
            {
                _findend = htmlcomposto.IndexOf("<div class=\"articolo", _find, htmlcomposto.Length - _find);
                if (_findend != -1)
                {
                    htmlcomposto = htmlcomposto.Substring(0, _find)+ htmlcomposto.Substring(_findend);
                }
            }       
        }
        else
        { _find = 0; }
        _memfind = _find;
        _find = htmlcomposto.IndexOf("<div class=\"adv-margin adv-width center clear", _find, htmlcomposto.Length - _find);
        if (_find != -1) 
        {
            _findend = htmlcomposto.IndexOf("<div class=\"list", _find, htmlcomposto.Length - _find);
            if (_findend != -1)
            {

                htmlcomposto = htmlcomposto.Substring(0, _find) + htmlcomposto.Substring(_findend);
            }
        } 
        else
        {
            _find = _memfind;
        }
        //_memfind = _find;
        _find = _memfind;
        _find = htmlcomposto.IndexOf("<div class=\"adv-margin adv-width-box", _find, htmlcomposto.Length - _find);
        if (_find != -1)
        {
            _findend = htmlcomposto.IndexOf("<script async=\"async", _find, htmlcomposto.Length - _find);
            if (_findend != -1)
            {
                _findend = htmlcomposto.IndexOf("</div>", _findend, htmlcomposto.Length - _findend);
                if (_findend != -1)
                {
                    htmlcomposto = htmlcomposto.Substring(0, _find) + htmlcomposto.Substring(_findend+12);
                }
            }
        }
        else
        {
            _find = _memfind;
        }
        _memfind = _find;
        _find = htmlcomposto.IndexOf("<div class=\"adv-margin", _find, htmlcomposto.Length - _find);
        if (_find != -1)
        {
            _findend = htmlcomposto.IndexOf("<div style=\"width:100%; text-align:cente", _find, htmlcomposto.Length - _find);
            if (_findend != -1)
            {

                htmlcomposto = htmlcomposto.Substring(0, _find) + htmlcomposto.Substring(_findend);
            }
        }
        else
        {
            _find = _memfind;
        }
        _memfind = _find;
        //social
        _find = htmlcomposto.IndexOf("<a href=\"https://www.facebook.com/dialog", 0, htmlcomposto.Length - 0);
        if (_find != -1)
        {
            _find = htmlcomposto.IndexOf("<div class=\"icons read", _find-50, htmlcomposto.Length - _find+50);
            if (_find != -1)
            { 
                _findend = htmlcomposto.IndexOf("</script>", _find, htmlcomposto.Length - _find);
                if (_findend != -1)
                {
                    myString2 = htmlcomposto.Substring(0, _find);
                    myString2 = htmlcomposto.Substring(_findend + 9);
                    htmlcomposto = htmlcomposto.Substring(0, _find) + htmlcomposto.Substring(_findend+9);
                }
            }
            
        }
        else
        {
            _find = _memfind;
        }
        _find = htmlcomposto.IndexOf("<div class=\"load-video-mobile", 0, htmlcomposto.Length);
        if (_find != -1)
        {
            _findend = htmlcomposto.IndexOf("<div class=\"clear", _find, htmlcomposto.Length - _find);
            if (_findend != -1)
            {
                htmlcomposto = htmlcomposto.Substring(0, _find) + htmlcomposto.Substring(_findend);
            }
        }
        _find = 0;


        //mp_footer
        string addfoot = "<div class=\"footer\">\r\n\r\n<div>© MONDOcalciomercato</div>\r\n<div class=\"small\">Testata giornalistica </div>\t\r\n<div class=\"small\"><a href=\"<% =mobiledomain %>?news=/privacy-policy/\">Privacy Policy</a></div>\r\n\t\t<div class=\"small\"><a id=\"displayConsentUiLink\" href=\"#\">Consenso Cookie</a>\r\n<script>document.getElementById('displayConsentUiLink').addEventListener('click',function(event){event.preventDefault();window.__lxG__consent__.showConsent();},false);</script>\r\n\r\n\t\t</div>\r\n</div>";
        _find = htmlcomposto.IndexOf("<div id=\"mp_footer", 0, htmlcomposto.Length - 0);
        if (_find != -1)
        {
            _findend = htmlcomposto.IndexOf("Consenso Cookie</a>", _find - 50, htmlcomposto.Length - _find + 50);
            if (_find != -1)
            {
                _findend = htmlcomposto.IndexOf("</div>", _findend, htmlcomposto.Length - _findend);
                if (_findend != -1)
                {
                    myString2 = htmlcomposto.Substring(0, _find-10);
                    myString2 = htmlcomposto.Substring(_findend + 13);
                    htmlcomposto = htmlcomposto.Substring(0, _find-10) + addfoot + htmlcomposto.Substring(_findend + 13) + "</div>";
                }
            }

        }
        else
        {
            _find = _memfind;
        }

       
        htmlcomposto = htmlcomposto.Replace("<a href=\"/", "<a href=\"" + mobiledomain + "?news=/");
        htmlcomposto = htmlcomposto.Replace("href=\"https://www.tuttomercatoweb.com/", "href=\"" + mobiledomain + "?news=/");
        htmlcomposto = htmlcomposto.Replace("TMW", "MCM");
        htmlcomposto = htmlcomposto.Replace("VIDEO - ", "");

        return htmlcomposto;
    }


    private string TABcorpo(string myString)
    {
        string htmlcomposto = "";
        string myString2 = "";

        int _find = 0;
        int _findend = -1;

        //caricameto corpo
        _find = myString.IndexOf("<div id=\"container", 0, myString.Length);
        if (_find != -1)
        {
            _findend = myString.IndexOf("var domain = '';", _find, myString.Length - _find);
            if (_findend != -1)
            {
                myString2 = myString.Substring(0, _find);
                myString2 = myString.Substring(_findend);
                htmlcomposto = myString.Substring(_find, _findend-_find-9) ;
            }
        }








        return htmlcomposto;
    }
    private string loadstr(string lkstr)
    {
        WebRequest myRequest;
        WebResponse myResponse;
        System.IO.Stream myStream;
        System.IO.StreamReader myStreamReader;
        String myString;

        myRequest = WebRequest.Create(lkstr);
        myResponse = myRequest.GetResponse();
        myStream = myResponse.GetResponseStream();
        myStreamReader = new System.IO.StreamReader(myStream);
        myString = myStreamReader.ReadToEnd();
        myResponse.Close();
        return myString;
    }
}