<%@ Page Language="C#" AutoEventWireup="true" CodeFile="mobile.aspx.cs" Inherits="mobile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>MONDOcalciomercato: notizie di calcio e calciomercato</title>
    <meta name="description" content="Leggi "/>

    <meta name="theme-color" content="#086203"/>
    <meta name="language" content="it"/>
    <link href="css/mobstyle.css?ts=<?=time()?>&quot“"" rel="stylesheet" />
        <link rel="canonical" href="<% =localdomainlevel2 %>/default.aspx"/>
        <link rel="next" href="<% =localdomainlevel2 %>/default.aspx?news=/ricerca/?start=30"/>
        <link rel="shortcut icon" sizes="144x144" href="img/144.png"/>
        <link rel="shortcut icon" sizes="36x36" href="img/36.png"/>
        <link rel="icon" sizes="16x16" href="img/favicon.ico"/>

        <meta name="viewport" content="width=device-width, maximum-scale=5, user-scalable=yes, initial-scale=1.0, shrink-to-fit=no"/>
        <script async src="https://pagead2.googlesyndication.com/pagead/js/adsbygoogle.js?client=ca-pub-8317989371926152" crossorigin="anonymous"></script>


        <!-- iphone,android -->

        <!-- blackberry -->


        <script>
            function getQueryParam(param) {
                var result = window.location.search.match(new RegExp("(\\?|&)" + param + "(\\[\\])?=([^&]*)"));
                return result ? result[3] : false;
            }

            /* Settaggio delle variabili */
            var platform = 'mobile';
            var asset_id = 'home';
            var checkTest = false;
            //	var checkTest   = ;
            var homeaddress = '';
            var menupanel = '?mob=1';
            var indirizzo = window.location.pathname.split('/');
            var word = getQueryParam('word');
            var zona = 'default';
            var azione = 'home';
            var idsezione = '';
            var titolo_art = '';
            var sezione_art = '';
            var archivio = false;
            var start = 30;
            var TCCR = '1a698f24e6966c68d1e39c86b1e48bee';

 

            /* Settaggio della searchbar (con titoletto) */
            var searchbar = false;
            if (indirizzo[1] != '' && word == '')
                searchbar = indirizzo[1].replace(/-/gi, " ").replace(/_/gi, " ").toUpperCase();
            else if (azione == 'search') {
                searchbar = 'Ricerca';
                if (word != false && word != '')
                    searchbar = searchbar + ' per ' + word.toUpperCase()
            } else if (azione == 'contatti')
                searchbar = azione.toUpperCase();
            indirizzo = indirizzo[1].replace("-", "");
            if (word == false)
                word = '';


        </script>
    <script>
        function showHideFormazioni(elementViewID) {
            if (elementViewID == 'formazione_squadra1') {
                document.getElementById('switch_formazioni2').className = document.getElementById('switch_formazioni2').className.replace(/(?:^|\s)sel(?!\S)/g, '');
                document.getElementById('switch_formazioni1').className += ' sel';
            } else if (elementViewID == 'formazione_squadra2') {
                document.getElementById('switch_formazioni1').className = document.getElementById('switch_formazioni1').className.replace(/(?:^|\s)sel(?!\S)/g, '');
                document.getElementById('switch_formazioni2').className += ' sel';
            }

            document.getElementById('formazione_squadra1').style.display = (elementViewID == 'formazione_squadra1') ? 'block' : 'none';
            document.getElementById('formazione_squadra2').style.display = (elementViewID == 'formazione_squadra2') ? 'block' : 'none';
        }

        function addListener(element, type, callback) {
            if (element.addEventListener)
                element.addEventListener(type, callback);
            else if (element.attachEvent)
                element.attachEvent('on' + type, callback);
        }
    </script>


</head>

<body>
    <form id="form1" runat="server">
        <div>
        </div>
    </form>
    <div class="container">
        <div class="shadow">
	        <div class="header" runat="server" id="idheader">
		        <div class="groupbutton">
			        <span class="group"><a href="/" title="Home"><span class="tmw-font-icon">
                        <img src="img/ico_home-mob.png" /></span></a></span><!--
			        --><span class="group" onclick="showHideSearch();"><span id="searchIcon" class="tmw-font-icon"><img src="img/ico_srch-mob.png" /></span>
		           </span>
		        </div>
		        <div class="groupbutton right" onclick="javascript:window.location.reload();">
			        <span class="group">
				        <span class="tmw-font-icon">
                            <img src="img/ico_relo-mob.png" /></span>
			        </span>
		        </div>
		        <span class="logo"><a href="/" title="Home"><asp:Label ID="LBtitolomobile" runat="server" Text=""></asp:Label></a></span>
			</div>
	        <div class="panel" runat="server" id="idpanel">
		        <div>
			        <span id="menuBtn" class="upper" onclick="removeKwSel(); showHidePanel(1);">Menù</span>
			        <span id="homeBtn" class="upper selected" onclick="showHidePanel(0); otherAction();">Notizie</span>
			        <script>
                        if ('' == '') {
                            document.write('');
                        }
                    </script>
		        </div>
		        <div id="searchPanel" class="searchbar" style="display: none;">
			        <form action="<% =localdomain %>" method="get" name="form">
				        <input type="hidden" name="action" value="searchform">
				        <div class="input"><input type="text" name="word" value="" placeholder="Cerca" id="searchPanelInput"/></div>
				        <div class="box">
					        <span class="group">
                                <span class="tmw-font-icon search" onclick="form.submit();"></span>
					        </span>
				        </div>
			        </form>
		        </div>
	        </div>
        </div>
        <script>
            if (azione == 'search' && window.location.pathname.indexOf("/tag/") > -1) {
                var a = window.location.pathname.split("/");
                var keyword = a[2].split("-");
                var idkeyword = keyword[1];
                document.getElementById('keyBtn_' + idkeyword).classList.add('selected');
            } else if (azione == 'home') document.getElementById('homeBtn').classList.add('selected');

            function removeKwSel() {
                var x = document.getElementsByClassName("topicKey");
                for (var i = 0; i < x.length; i++) {
                    x[i].classList.remove('selected');
                }
            }

            function otherAction() {
                if (azione != 'home') {
                    window.location = '/';
                }
            }
        </script>
        <script>var tccLoad = [];</script>

     
 
        <asp:Label ID="Lbcorpo" runat="server" Text="" ></asp:Label>





        <div id="menuPanel" style="display:none;">
            <ul id="menuPanelUl">
                <li id="mp_home"><a href="mobile.aspx"><span><img src="img/icone/6014997ec1c96cf9569c0398e470fc87.png" alt="" /></span>Ultime notizie</a></li>
                <li id="mp_calciomercato"><a href="mobile.aspx?grp=/calciomercato/"><span><img src="img/icone/2824bac63aa55cd7694cea63bf7ea8b8.png" alt="" /></span>Calciomercato 24H</a></li>
                <li class="first">Categorie</li><li id="mp_canale_editoriale"><a href="mobile.aspx?grp=/editoriale/"><span><img src="img/icone/347c1a7d453224dab690c7e109dd8876.png" alt=""></span>Editoriale</a></li>
                <li id="mp_canale_serie-a"><a href="mobile.aspx?grp=/serie-a/"><span><img src="img/icone/b1efa719dde9c48b79f9ebd10f86a14a.png" alt=""></span>Serie A</a></li>
                <li id="mp_canale_serie-b"><a href="mobile.aspx?grp=/serie-b/"><span><img src="img/icone/982ed93542cf17ee9d192a33bc13d458.png" alt=""></span>Serie B</a></li>
                <li id="mp_canale_serie-c"><a href="mobile.aspx?grp=/serie-c/"><span><img src="img/icone/2d004722970dcc36092731318deb68a5.png" alt=""></span>Serie C</a></li>
                <li id="mp_canale_fantacalcio"><a href="mobile.aspx?grp=/fantacalcio/"><span><img src="img/icone/1b09df83c53f1c0178642cc274ff7360.png" alt=""></span>Fantacalcio</a></li>
                <li id="mp_canale_calcio-estero"><a href="mobile.aspx?grp=/calcio-estero/"><span><img src="img/icone/953ed02fff9691af2f8f393c5bf70f2e.png" alt=""></span>Calcio Estero</a></li><li class="first">Squadre Serie A</li>
                <li id="mp_canale_atalanta"><a href="mobile.aspx?grp=/atalanta/"><span><img src="img/icone/4-100.png" alt=""></span>Atalanta</a></li>
                <li id="mp_canale_bologna"><a href="mobile.aspx?grp=/bologna/"><span><img src="img/icone/15-100.png" alt=""></span>Bologna</a></li>
                <li id="mp_canale_cagliari"><a href="mobile.aspx?grp=/cagliari/"><span><img src="img/icone/6-100.png" alt=""></span>Cagliari</a></li>
                <li id="mp_canale_empoli"><a href="mobile.aspx?grp=/empoli/"><span><img src="img/icone/24-100.png" alt=""></span>Empoli</a></li>
                <li id="mp_canale_fiorentina"><a href="mobile.aspx?grp=/fiorentina/"><span><img src="img/icone/12-100.png" alt=""></span>Fiorentina</a></li>
                <li id="mp_canale_frosinone"><a href="mobile.aspx?grp=/frosinone/"><span><img src="img/icone/62-100.png" alt=""></span>Frosinone</a></li>
                <li id="mp_canale_genoa"><a href="mobile.aspx?grp=/genoa/"><span><img src="img/icone/9-100.png" alt=""></span>Genoa</a></li>
                <li id="mp_canale_hellasverona"><a href="mobile.aspx?grp=/hellasverona/"><span><img src="img/icone/81-100.png" alt=""></span>Hellas Verona</a></li>
                <li id="mp_canale_inter"><a href="mobile.aspx?grp=/inter/"><span><img src="img/icone/19-100.png" alt=""></span>Inter</a></li>
                <li id="mp_canale_juventus"><a href="mobile.aspx?grp=/juventus/"><span><img src="img/icone/13-100.png" alt=""></span>Juventus</a></li>
                <li id="mp_canale_lazio"><a href="mobile.aspx?grp=/lazio/"><span><img src="img/icone/7-100.png" alt=""></span>Lazio</a></li>
                <li id="mp_canale_lecce"><a href="mobile.aspx?grp=/lecce/"><span><img src="img/icone/21-100.png" alt=""></span>Lecce</a></li>
                <li id="mp_canale_milan"><a href="mobile.aspx?grp=/milan/"><span><img src="img/icone/14-100.png" alt=""></span>Milan</a></li>
                <li id="mp_canale_monza"><a href="mobile.aspx?grp=/monza/"><span><img src="img/icone/78-100.png" alt=""></span>Monza</a></li>
                <li id="mp_canale_napoli"><a href="mobile.aspx?grp=/napoli/"><span><img src="img/icone/17-100.png" alt=""></span>Napoli</a></li>
                <li id="mp_canale_roma"><a href="mobile.aspx?grp=/roma/"><span><img src="img/icone/16-100.png" alt=""></span>Roma</a></li>
                <li id="mp_canale_salernitana"><a href="mobile.aspx?grp=/salernitana/"><span><img src="img/icone/61-100.png" alt=""></span>Salernitana</a></li>
                <li id="mp_canale_sassuolo"><a href="mobile.aspx?grp=/sassuolo/"><span><img src="img/icone/63-100.png" alt=""></span>Sassuolo</a></li>
                <li id="mp_canale_torino"><a href="mobile.aspx?grp=/torino/"><span><img src="img/icone/20-100.png" alt=""></span>Torino</a></li>
                <li id="mp_canale_udinese"><a href="mobile.aspx?grp=/udinese/"><span><img src="img/icone/22-100.png" alt=""></span>Udinese</a></li>
                <li class="first">Altre squadre</li><li id="mp_canale_alessandria"><a href="mobile.aspx?grp=/alessandria/"><span><img src="img/icone/84-100.png" alt=""></span>Alessandria</a></li>
                <li id="mp_canale_ascoli"><a href="mobile.aspx?grp=/ascoli/"><span><img src="img/icone/50-100.png" alt=""></span>Ascoli</a></li>
                <li id="mp_canale_avellino"><a href="mobile.aspx?grp=/avellino/"><span><img src="img/icone/138-100.png" alt=""></span>Avellino</a></li>
                <li id="mp_canale_bari"><a href="mobile.aspx?grp=/bari/"><span><img src="img/icone/47-100.png" alt=""></span>Bari</a></li>
                <li id="mp_canale_benevento"><a href="mobile.aspx?grp=/benevento/"><span><img src="img/icone/89-100.png" alt=""></span>Benevento</a></li>
                <li id="mp_canale_brescia"><a href="mobile.aspx?grp=/brescia/"><span><img src="img/icone/52-100.png" alt=""></span>Brescia</a></li>
                <li id="mp_canale_casertana"><a href="mobile.aspx?grp=/casertana/"><span><img src="img/icone/417-100.png" alt=""></span>Casertana</a></li>
                <li id="mp_canale_cesena"><a href="mobile.aspx?grp=/cesena/"><span><img src="img/icone/65-100.png" alt=""></span>Cesena</a></li>
                <li id="mp_canale_cremonese"><a href="mobile.aspx?grp=/cremonese/"><span><img src="img/icone/74-100.png" alt=""></span>Cremonese</a></li>
                <li id="mp_canale_latina"><a href="mobile.aspx?grp=/latina/"><span><img src="img/icone/147-100.png" alt=""></span>Latina</a></li>
                <li id="mp_canale_livorno"><a href="mobile.aspx?grp=/livorno/"><span><img src="img/icone/26-100.png" alt=""></span>Livorno</a></li>
                <li id="mp_canale_nocerina"><a href="mobile.aspx?grp=/nocerina/"><span><img src="img/icone/100-100.png" alt=""></span>Nocerina</a></li>
                <li id="mp_canale_palermo"><a href="mobile.aspx?grp=/palermo/"><span><img src="img/icone/23-100.png" alt=""></span>Palermo</a></li>
                <li id="mp_canale_parma"><a href="mobile.aspx?grp=/parma/"><span><img src="img/icone/25-100.png" alt=""></span>Parma</a></li>
                <li id="mp_canale_perugia"><a href="mobile.aspx?grp=/perugia/"><span><img src="img/icone/160-100.png" alt=""></span>Perugia</a></li>
                <li id="mp_canale_pescara"><a href="mobile.aspx?grp=/pescara/"><span><img src="img/icone/67-100.png" alt=""></span>Pescara</a></li>
                <li id="mp_canale_pordenone"><a href="mobile.aspx?grp=/pordenone/"><span><img src="img/icone/1274-100.png" alt=""></span>Pordenone</a></li>
                <li id="mp_canale_potenza"><a href="mobile.aspx?grp=/potenza/"><span><img src="img/icone/447-100.png" alt=""></span>Potenza</a></li>
                <li id="mp_canale_reggina"><a href="mobile.aspx?grp=/reggina/"><span><img src="img/icone/11-100.png" alt=""></span>Reggina</a></li>
                <li id="mp_canale_sampdoria"><a href="mobile.aspx?grp=/sampdoria/"><span><img src="img/icone/18-100.png" alt=""></span>Sampdoria</a></li>
                <li id="mp_canale_spezia"><a href="mobile.aspx?grp=/spezia/"><span><img src="img/icone/83-100.png" alt=""></span>Spezia</a></li>
                <li id="mp_canale_ternana"><a href="mobile.aspx?grp=/ternana/"><span><img src="img/icone/104-100.png" alt=""></span>Ternana</a></li>
                <li id="mp_canale_turris"><a href="mobile.aspx?grp=/turris/"><span><img src="img/icone/1100-100.png" alt=""></span>Turris</a></li>
                <li id="mp_canale_venezia"><a href="mobile.aspx?grp=/venezia/"><span><img src="img/icone/184-100.png" alt=""></span>Venezia</a></li>
            </ul>
            <div class="footer">
                <div>© MONDOcalciomercato</div>
                <div class="small">Testata giornalistica </div>	
                <div class="small"><a href="<% =mobiledomain %>?news=/privacy-policy/">Privacy Policy</a></div>
		        <div class="small"><a id="displayConsentUiLink" href="#">Consenso Cookie</a>

		        </div>
            </div>
        </div>
        <script>


            var panel = document.getElementById("menuPanel"), footer = document.getElementById("mp_footer");
            function showHidePanel(how) {
                var container = document.getElementById("container"), panelUl = document.getElementById("menuPanelUl"), menuBtn = document.getElementById("menuBtn"), homeBtn = document.getElementById("homeBtn"), gruppotmp = "";


                if (1 == how) {
                    if ("" == menupanel) document.getElementById("mp_home").className = "selected";
                    else if ("live-partite" == menupanel) document.getElementById("mp_livepartite").className = "selected";
                    else if ("en" == menupanel) document.getElementById("mp_en").className = "selected";
                    else if ("media" == menupanel) document.getElementById("mp_media").className = "selected";
                    else if ("calciomercato" == menupanel) document.getElementById("mp_calciomercato").className = "selected";
                    else { var w = document.getElementById("mp_canale_" + menupanel); null != w && (w.className = "selected") }
                    panel.style.display = "block", container.style.display = "none", menuBtn.classList.add("selected"), homeBtn.classList.remove("selected")
                } else panel.style.display = "none", container.style.display = "block", menuBtn.classList.remove("selected"), homeBtn.classList.add("selected");
                container.style.display = 1 == how ? "none" : "block"
            } function showHideSearch() {
                var panel = document.getElementById("searchPanel"), panelInput = document.getElementById("searchPanelInput"), icon = document.getElementById("searchIcon"); "none" == panel.style.display || "" == panel.style.display ? (panel.style.display = "block", panelInput.focus()) : panel.style.display = "none", icon.classList.toggle("search"), icon.classList.toggle("close")
            } panel.innerHTML += '';



            


            function appendImg(e, t, i) {
                var patht = "https://tmw-storage.tcccdn.com/storage//tuttomercatoweb.com/img_notizie/thumb2/05/";
                for (var d, o = t; o < t + i; o++)
                    "" !== e[o][0] && (d = document.getElementById("appimg" + e[o][0]),
                        "" !== e[o][1] && (d.innerHTML = '<img class="list-img-data" src="' + patht + e[o][1] + '" alt="" style="width: 70px; height: 70px;">'))
            }
            var count;
            
            void 0 !== listImg && null !== listImg && "" !== listImg && (count = Math.min(listImg.length, 30), appendImg(listImg, 0, count));
        </script>
    </div>
</body>
</html>
