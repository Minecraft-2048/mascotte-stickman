// Vingt-huitième fournée : 23 nouveaux tours spéciaux (onglet « Spécial », une case chacun), dessinés par-dessus le
// stickman ou à sa place, et le banc d'essai « --scene », qui joue une scène sans rien montrer à l'écran et l'écrit en images.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MascotteStickman
{
    static partial class Biblio
    {
        // les mouvements de ces tours (famille nulle : ni listés, ni tirés au hasard)
        public static Anim TPuissance, TBulle, TSoucoupe, TGomme, TRessort, TRalenti, TPapillon, TCotillon, TBalance, TSecoue, TSieste, TTourbillon;

        static void Tours28()
        {
            double[] charge = L("10 8 -25 115 -35 110 32 -46 -24 -6");
            TPuissance = Ajouter(null, "Concentre sa puissance", 3.2, 1, t =>
            {
                double[] p = (double[])charge.Clone();
                double sec = t * 3.2, monte = Math.Min(1, sec / 3);
                p[I.Torse] += 6 * monte + 1.6 * Math.Sin(sec * 113);
                p[I.Tete] += 1.2 * Math.Sin(sec * 97);
                p[I.X] += 1.4 * Math.Sin(sec * 131) * monte;
                p[I.Ge1] -= 14 * monte; p[I.Ge2] -= 10 * monte;
                return p;
            });
            const string flotte = "6 0 120 -30 -120 30 20 -30 -10 -40", tape1 = "10 6 90 -10 -110 30 20 -30 -10 -40", tape2 = "10 6 110 -40 -90 20 20 -30 -10 -40";
            TBulle = Cles(null, "Flotte dans une bulle", "0:" + S + ";600:0 -10 60 -40 -60 40 6 0 -6 0;1000:" + flotte + " 8;2400:" + flotte + " 80;3800:" + flotte + " 150;4300:" + tape1 + " 152;4800:"
                + tape2 + " 148;5300:" + tape1 + " 152;5800:" + tape2 + " 148;6300:" + tape1 + " 151;6800:0 -10 160 0 -160 0 10 -20 -10 -20 150;7100:0 -10 170 0 -170 0 20 -30 -20 -30 70;7300:0 -6 160 0 -160 0 30 -40 -20 -40 10;7450:"
                + Cr + ";8100:" + S);
            const string lutteA = "0 -10 150 20 -140 -20 30 -40 -20 -30", lutteB = "0 -10 120 -20 -170 20 -10 -30 20 -40";
            TSoucoupe = Cles(null, "Aspiré par une soucoupe", "0:" + S + ";600:-6 -30 20 20 -20 20 6 0 -6 0;1800:-6 -30 40 60 -40 60 6 0 -6 0;2200:" + lutteA + " 10;2700:" + lutteB + " 50;3200:" + lutteA + " 92;3700:"
                + lutteB + " 126;4200:" + lutteA + " 150;4700:" + lutteB + " 164;5200:" + lutteA + " 170;5700:" + lutteB + " 170;6200:" + lutteA + " 170;6500:0 0 170 0 -170 0 10 -20 -10 -20 168;6850:0 -10 170 0 -170 0 20 -30 -20 -30 70;7050:0 -6 160 0 -160 0 30 -40 -20 -40 10;7200:"
                + Cr + ";7700:" + Cr + ";8600:" + S);
            const string assis = "0 10 30 30 -30 30 90 0 84 0", agite1 = "0 -10 150 20 -150 -20 90 0 84 0", agite2 = "0 -10 120 -20 -170 20 90 0 84 0";
            TGomme = Cles(null, "Effacé puis redessiné", "0:" + S + ";800:0 12 10 12 -10 12 6 0 -6 0;2500:4 30 40 20 -40 20 6 0 -6 0;2900:-4 10 60 40 -60 40 80 0 74 0;3300:" + assis + ";3700:" + agite1 + ";4100:" + agite2
                + ";4500:" + agite1 + ";4900:" + agite2 + ";5300:-6 -16 30 30 -30 30 90 0 84 0;7700:-6 10 30 30 -30 30 90 0 84 0;8100:" + Cr + ";9000:" + S + ";9600:10 30 20 20 -20 20 6 0 -6 0;10000:" + S);
            TRessort = Cles(null, "Rebondit sur ses ressorts", "0:0 0 40 40 -40 -40 30 -60 24 -48;200:0 -4 60 20 -60 -20 8 -6 -8 -6 40;400:0 -6 70 10 -70 -10 6 0 -6 0 72;600:0 -4 60 20 -60 -20 8 -6 -8 -6 40;800:0 0 40 40 -40 -40 30 -60 24 -48", null, 120);
            TRessort.Deplace = true;
            TRessort.Bruits = Enumerable.Repeat("rebond", 40).ToArray(); TRessort.BruitsA = Enumerable.Range(0, 40).Select(i => i + 0.02).ToArray();      // un « boing » par bond
            TRalenti = Cles(null, "Esquive au ralenti", "0:" + S + ";700:10 0 60 40 -40 60 30 -30 -20 -10;2000:-72 -10 150 -40 -160 20 50 -100 30 -110;3000:-80 -14 165 -30 -170 30 52 -104 32 -112;4000:-78 -12 160 -36 -165 25 50 -102 30 -110;5000:-30 -6 100 20 -100 20 30 -60 10 -50;6000:" + S);
            TPapillon = Cles(null, "Tend le doigt aux papillons", "0:" + S + ";600:-6 -20 30 40 -30 40 6 0 -6 0;1500:0 -16 120 -20 -20 30 6 0 -6 0;4500:0 -20 122 -24 -20 30 6 0 -6 0;5200:0 -10 160 20 -20 30 6 0 -6 0;6000:" + S);
            TCotillon = Cles(null, "Tire un canon à confettis", "0:" + S + ";400:0 -10 150 -20 140 20 6 0 -6 0;700:0 -14 160 -10 120 60 6 0 -6 0;800:-4 -16 165 -5 90 80 6 0 -6 0;1400:-6 -20 160 0 -160 0 20 -20 -20 -20 14;1800:0 -10 150 10 -150 -10 6 0 -6 0;2400:-6 -20 160 0 -160 0 20 -20 -20 -20 14;3200:" + S);
            TCotillon.Bruits = new[] { "pop" }; TCotillon.BruitsA = new[] { 0.25 };
            TBalance = Cles(null, "Garde l'équilibre, la tête trop lourde", "0:-12 -10 100 10 -100 -10 14 -10 -8 0 0 0 -4;1000:12 10 80 -10 -120 10 8 0 -14 -10 0 0 4;2000:-12 -10 100 10 -100 -10 14 -10 -8 0 0 0 -4");
            const string sa = "-8 -14 60 -40 -60 40 6 0 -6 0", sb = "8 14 40 40 -40 -40 6 0 -6 0";
            TSecoue = Cles(null, "Se secoue la neige", "0:" + S + ";100:" + sa + ";200:" + sb + ";300:" + sa + ";400:" + sb + ";500:" + sa + ";600:" + sb + ";700:" + sa + ";800:" + sb + ";1000:" + S + ";1200:" + S);
            TSieste = Cles(null, "S'endort assis par terre", "0:" + S + ";500:" + Cr + ";1000:-10 30 30 60 -30 60 90 0 84 0;5600:-10 34 30 60 -30 60 90 0 84 0;5900:-10 -16 150 20 -150 -20 90 0 84 0;6300:" + Cr + ";7000:" + S);
            TTourbillon = Cles(null, "Tourbillonne", "0:0 0 90 0 -90 0 10 -10 -10 -10;100:0 0 30 0 -30 0 6 0 -6 0;200:0 0 -90 0 90 0 -10 -10 10 -10;300:0 0 -30 0 30 0 -6 0 6 0;400:0 0 90 0 -90 0 10 -10 -10 -10", null, 260);
            TTourbillon.Deplace = true;

            // les tours eux-mêmes, chacun avec sa case « special.… » (la pose ne sert qu'aux planches de contrôle)
            const string X = "Spécial";
            Scene(X, "Gelé dans un bloc de glace", "x:glace", Sursaut.Pose, 0.9, null);
            Scene(X, "Passe en 8 bits", "x:pixel", SautPoing.Pose, 1.0, null);
            Scene(X, "Son petit nuage de pluie", "x:nuage", Admire.Pose, 1.75, null);
            Scene(X, "Monte en puissance", "x:aura", TPuissance.Pose, 3.2, null);
            Scene(X, "Se change en tornade", "x:tornade", TTourbillon.Pose, 0.4, null);
            Scene(X, "Son reflet n'en fait qu'à sa tête", "x:miroir", Admire.Pose, 1.75, null);
            Scene(X, "Sort de son corps", "x:fantome", TSieste.Pose, 7, null);
            Scene(X, "Bug d'affichage", "x:glitch", Danse.Pose, 0.9, null);
            Scene(X, "Emporté dans une bulle de savon", "x:bulle", TBulle.Pose, 8.1, null);
            Scene(X, "Enlevé par une soucoupe volante", "x:ovni", TSoucoupe.Pose, 8.6, null);
            Scene(X, "Boule à facettes", "x:disco", Danse.Pose, 0.9, null);
            Scene(X, "Sous les projecteurs", "x:spectacle", Salut.Pose, 1, null);
            Scene(X, "Mode jeu vidéo", "x:arcade", SautPoing.Pose, 1.0, null);
            Scene(X, "Nuée de papillons", "x:papillons", TPapillon.Pose, 6, null);
            Scene(X, "Canon à confettis", "x:confettis", TCotillon.Pose, 3.2, null);
            Scene(X, "La grosse tête", "x:grossetete", TBalance.Pose, 2, null);
            Scene(X, "Devient élastique", "x:elastique", SautPoing.Pose, 1.0, null);
            Scene(X, "Effacé puis redessiné", "x:gomme", TGomme.Pose, 10, null);
            Scene(X, "Devient un hologramme", "x:hologramme", Salut.Pose, 1, null);
            Scene(X, "Il neige sur lui", "x:neige", TSecoue.Pose, 1.2, null);
            Scene(X, "Sous la loupe géante", "x:loupe", Admire.Pose, 1.75, null);
            Scene(X, "Jambes à ressort", "x:ressorts", TRessort.Pose, 0.8, null);
            Scene(X, "Esquive au ralenti", "x:ralenti", TRalenti.Pose, 6, null);

            // d'autres mouvements, chacun le sien
            Cles("Danses", "Danse du robot qui rouille", "0:" + S + ";150:0 0 90 90 -10 12 6 0 -6 0;300:0 0 90 90 90 0 6 0 -6 0;450:0 20 90 90 90 0 6 0 -6 0;800:0 20 0 90 90 0 6 0 -6 0;1300:0 22 0 90 90 0 6 0 -6 0;1500:0 -10 0 90 90 0 6 0 -6 0;1800:" + S);
            Cles("Danses", "Pas chassé de salon", "0:0 -4 80 100 60 60 6 0 -6 0;300:0 -4 80 100 60 60 20 -6 -20 -6 0 0 8;600:0 -4 80 100 60 60 6 0 -6 0 0 0 16;900:0 -4 80 100 60 60 20 -6 -20 -6 0 0 8;1200:0 -4 80 100 60 60 6 0 -6 0");
            Cles("Danses", "Danse des mains en éventail", "0:" + S + ";200:0 0 120 120 100 130 6 0 -6 0;400:0 0 140 100 80 140 6 0 -6 0;600:10 10 100 130 120 110 30 -50 24 -44;800:10 10 140 100 80 140 30 -50 24 -44;1000:0 0 120 120 100 130 6 0 -6 0;1200:" + S);
            Cles("Danses", "Ondulation du serpent", "0:" + S + ";250:10 -15 60 40 -30 20 6 0 -6 0;500:-10 15 30 60 -10 40 6 0 -6 0;750:10 -15 60 40 -30 20 6 0 -6 0;1000:-10 15 30 60 -10 40 6 0 -6 0;1250:" + S);
            Cles("Danses", "Danse du lasso", "0:" + S + ";200:0 -6 170 60 -30 100 10 -6 -6 0;400:4 -6 150 20 -30 100 6 0 -10 -6;600:0 -6 170 60 -30 100 10 -6 -6 0;800:4 -6 150 20 -30 100 6 0 -10 -6;1000:0 -6 170 60 -30 100 10 -6 -6 0;1200:" + S);
            Cles("Danses", "Petite danse de victoire sur un pied", "0:" + S + ";200:-4 -6 140 40 -30 60 70 -90 -6 0 10;400:-4 -6 40 120 -30 60 70 -90 -6 0 0;600:-4 -6 140 40 -30 60 70 -90 -6 0 10;800:-4 -6 40 120 -30 60 70 -90 -6 0 0;1000:" + S);
            Cles("Gestes", "Fait signe de venir avec le doigt", "0:" + S + ";300:4 8 70 20 -10 12 6 0 -6 0;500:4 10 70 90 -10 12 6 0 -6 0;700:4 8 70 20 -10 12 6 0 -6 0;900:4 10 70 90 -10 12 6 0 -6 0;1100:4 8 70 20 -10 12 6 0 -6 0;1400:" + S);
            Cles("Gestes", "Tâte un mur invisible", "0:" + S + ";300:2 0 95 70 85 80 6 0 -6 0;600:2 0 110 50 85 80 6 0 -6 0;900:2 0 110 50 100 60 6 0 -6 0;1200:2 0 95 70 100 60 6 0 -6 0;1500:2 0 95 70 85 80 6 0 -6 0;1800:" + S);
            Cles("Gestes", "Scrute l'horizon, la main en visière", "0:" + S + ";300:14 -6 60 150 -10 12 10 -6 -6 0;900:18 -2 62 148 -10 12 14 -10 -6 0;1500:10 -10 58 152 -10 12 6 0 -6 0;2000:" + S);
            Cles("Gestes", "Souffle sur ses mains gelées", "0:" + S + ";250:6 10 45 140 40 140 6 0 -6 0;400:8 12 46 138 42 136 6 0 -6 0;550:6 10 45 140 40 140 6 0 -6 0;800:10 14 60 60 55 70 6 0 -6 0;950:10 14 55 70 60 60 6 0 -6 0;1100:10 14 60 60 55 70 6 0 -6 0;1250:10 14 55 70 60 60 6 0 -6 0;1500:" + S);
            Cles("Gestes", "Applaudit au-dessus de sa tête", "0:" + S + ";150:-4 -14 160 30 150 40 6 0 -6 0;300:-4 -14 175 0 175 0 6 0 -6 0;450:-4 -14 160 30 150 40 6 0 -6 0;600:-4 -14 175 0 175 0 6 0 -6 0;750:-4 -14 160 30 150 40 6 0 -6 0;900:-4 -14 175 0 175 0 6 0 -6 0;1100:" + S);
            Cles("Gestes", "Mime un coup de téléphone", "0:" + S + ";300:0 6 40 150 30 60 6 0 -6 0;700:0 14 40 150 50 80 6 0 -6 0;1100:0 2 40 150 30 60 6 0 -6 0;1500:0 14 40 150 60 40 6 0 -6 0;1900:" + S);
            Cles("Gestes", "Salut de pirate", "0:" + S + ";300:-2 -4 60 150 -10 12 6 0 -6 0;700:-2 -4 62 148 -10 12 6 0 -6 0;1000:10 10 140 20 -30 20 20 -20 -10 0;1400:" + S);
            Cles("Combat", "Coup de pied de la mule", "0:" + G + ";250:60 20 60 20 60 20 60 -100 50 -90;450:70 20 70 10 70 10 -60 -10 -70 0 10 30;700:60 20 60 20 60 20 60 -100 50 -90;1000:" + G);
            Cles("Combat", "Gifles éclair façon chat", "0:" + G + ";120:10 4 100 40 55 110 14 -15 -14 -10;240:10 4 70 100 100 40 14 -15 -14 -10;360:10 4 100 40 55 110 14 -15 -14 -10;480:10 4 70 100 100 40 14 -15 -14 -10;600:" + G);
            Cles("Combat", "Charge à l'épaule", "0:" + G + ";300:30 10 -20 90 -30 100 60 -80 -30 -20;500:40 14 -30 100 -40 100 20 -20 -60 -30;800:10 4 40 60 -20 40 14 -15 -14 -10;1100:" + G);
            Cles("Combat", "Esquive en grand écart", "0:" + G + ";250:0 0 120 20 -120 20 90 0 -90 0;900:0 0 125 20 -125 20 92 0 -92 0;1200:" + G);
            Cles("Combat", "Coup de coude sauté", "0:" + G + ";200:20 5 60 140 -20 40 60 -100 50 -90;400:-10 -10 100 150 -30 40 70 -90 10 -30 40;600:30 20 60 160 -30 40 40 -60 20 -40 10;800:" + G);
            Cles("Combat", "Balayette au ras du sol", "0:" + G + ";250:" + Cr + ";450:40 10 -20 40 -30 40 -40 0 80 -130;700:40 10 -20 40 -30 40 80 0 80 -130;900:" + Cr + ";1200:" + G);
            Cles("Acrobaties", "Saut de mains arrière", "0:" + S + ";200:10 -10 170 0 170 0 50 -80 40 -70;400:-20 -30 180 0 180 0 0 0 -10 0 30 -90;600:-10 -10 180 0 180 0 20 0 -20 0 20 -180;800:-10 -10 180 0 180 0 20 0 -20 0 10 -270;1000:" + S + " 0 -360");
            Cles("Acrobaties", "Descend en grand écart, tout doucement", "0:" + S + ";600:0 0 90 20 -90 20 60 0 -60 0;1400:0 -6 160 0 -160 0 90 0 -90 0;2400:0 -6 165 0 -165 0 90 0 -90 0;3000:0 0 90 20 -90 20 60 0 -60 0;3500:" + S);
            Cles("Sport", "Lancer du poids", "0:" + S + ";300:20 10 40 150 -40 40 40 -60 -20 -20;600:30 10 40 150 -50 40 50 -80 -30 -30;800:-10 -20 140 10 -60 30 20 -10 -40 0;1100:10 0 120 20 -40 30 14 -10 -20 -10;1500:" + S);
            Cles("Sport", "Mime l'arraché d'haltérophilie", "0:" + S + ";400:40 20 0 0 0 0 80 -120 80 -120;700:10 0 60 120 60 120 20 -30 20 -30 10;900:10 -10 180 0 180 0 90 -130 90 -130;1500:0 -10 180 0 180 0 6 0 -6 0;2300:0 -12 180 0 180 0 6 0 -6 0;2600:" + S);
            Cles("Sport", "Tire sur une corde de toutes ses forces", "0:" + S + ";300:-25 -6 80 0 70 0 40 -30 -20 -20;600:-30 -8 60 0 90 0 50 -40 -20 -20;900:-25 -6 90 0 60 0 40 -30 -20 -20;1200:-30 -8 60 0 90 0 50 -40 -20 -20;1500:" + S);
            Cles("Sport", "Service smashé au volley", "0:" + S + ";300:0 -20 150 0 -20 20 6 0 -6 0;600:-10 -25 150 0 170 60 10 -6 -6 0;750:10 0 150 0 90 0 14 -10 -6 0 6;1100:" + S);
            Cles("Quotidien", "Se frotte les cheveux avec une serviette", "0:" + S + ";200:10 20 120 120 110 130 6 0 -6 0;350:10 25 130 110 100 140 6 0 -6 0;500:10 20 120 120 110 130 6 0 -6 0;650:10 25 130 110 100 140 6 0 -6 0;800:10 20 120 120 110 130 6 0 -6 0;1000:" + S);
            Cles("Quotidien", "Fouille ses poches pour trouver ses clés", "0:" + S + ";200:0 20 -10 60 -10 60 6 0 -6 0;400:0 20 0 40 0 40 6 0 -6 0;600:0 20 -10 60 -10 60 6 0 -6 0;800:10 10 -40 60 -40 60 6 0 -6 0;1200:-4 -10 150 30 -10 12 6 0 -6 0;1700:" + S);
            Cles("Quotidien", "Passe un aspirateur imaginaire", "0:" + S + ";300:20 20 50 30 40 40 40 -20 -20 -10;600:10 20 30 40 20 50 10 -10 -10 0;900:20 20 50 30 40 40 40 -20 -20 -10;1200:10 20 30 40 20 50 10 -10 -10 0;1500:" + S);
            Cles("Quotidien", "Arrose des plantes imaginaires", "0:" + S + ";300:10 20 60 30 -10 12 6 0 -6 0;600:12 25 50 20 -10 12 6 0 -6 0;1200:12 25 52 18 -10 12 6 0 -6 0;1500:10 20 60 30 -10 12 6 0 -6 0;1800:" + S);
            Cles("Émotions", "Se ronge les ongles de stress", "0:" + S + ";150:6 14 40 140 -10 12 6 0 -6 0;250:6 16 42 136 -10 12 10 -10 -6 0;350:6 14 40 140 -10 12 6 0 -10 -10;450:6 16 42 136 -10 12 10 -10 -6 0;550:6 14 40 140 -10 12 6 0 -10 -10;650:6 16 42 136 -10 12 10 -10 -6 0;900:" + S);
            Cles("Émotions", "Fond en larmes puis se reprend", "0:" + S + ";300:20 30 40 150 40 150 10 -10 -6 0;450:22 32 42 148 42 148 10 -10 -6 0;600:20 30 40 150 40 150 10 -10 -6 0;750:22 32 42 148 42 148 10 -10 -6 0;900:20 30 40 150 40 150 10 -10 -6 0;1300:0 0 60 140 -10 12 6 0 -6 0;1700:-6 -10 -10 90 -10 90 6 0 -6 0;2200:" + S);
            Cles("Émotions", "Sursaute au moindre bruit", "0:" + S + ";400:0 6 10 12 -10 12 6 0 -6 0;500:-10 -20 150 40 -150 40 30 -40 -20 -30 30;800:0 0 60 120 -10 12 6 0 -6 0;1400:4 10 55 125 -10 12 6 0 -6 0;1700:" + S);
            Cles("Émotions", "Boude, les bras croisés", "0:" + S + ";300:-4 20 40 120 40 120 6 0 -6 0;500:-4 22 40 120 40 120 20 -10 -6 0;700:-4 20 40 120 40 120 6 0 -6 0;900:-4 22 40 120 40 120 20 -10 -6 0;1100:-4 20 40 120 40 120 6 0 -6 0;1600:-4 25 40 120 40 120 6 0 -6 0;2000:" + S);
            Cles("Gestes", "Imite une girouette dans le vent", "0:" + S + ";300:0 0 90 0 -10 12 6 0 -6 0;600:-6 0 120 0 -40 20 6 0 -6 0;800:-6 0 120 0 -40 20 6 0 -6 0;1000:6 0 60 0 20 20 6 0 -6 0;1300:0 0 90 0 -10 12 6 0 -6 0;1600:" + S);
            Cles("Gestes", "Attiré par un aimant géant", "0:" + S + ";300:25 10 100 0 100 0 -10 -10 20 -30;700:35 14 110 0 110 0 -20 -10 10 -40;1100:30 12 105 0 105 0 -15 -10 15 -35;1500:40 16 115 0 115 0 -25 -5 5 -40;1800:-10 -10 40 30 -40 30 10 -10 -10 0;2200:" + S);
            Cles("Danses", "Danse du métronome", "0:0 0 175 0 175 0 6 0 -6 0;300:0 0 175 0 175 0 6 0 -6 0 0 12;600:0 0 175 0 175 0 6 0 -6 0 0 -12;900:0 0 175 0 175 0 6 0 -6 0 0 12;1200:0 0 175 0 175 0 6 0 -6 0 0 -12;1500:0 0 175 0 175 0 6 0 -6 0");
            Cles("Émotions", "Prend une petite décharge électrique", "0:" + S + ";200:10 10 80 0 -10 12 6 0 -6 0;260:-10 -20 150 40 -150 40 30 -40 -20 -30 10;320:10 20 130 20 -130 20 -10 -10 20 -20 10;380:-10 -20 150 40 -150 40 30 -40 -20 -30 10;440:10 20 130 20 -130 20 -10 -10 20 -20 10;500:-10 -20 150 40 -150 40 30 -40 -20 -30 10;560:10 20 130 20 -130 20 -10 -10 20 -20 10;900:0 30 20 10 -20 10 6 0 -6 0;1400:" + S);
            Cles("Gestes", "Imite une horloge qui sonne midi", "0:" + S + ";200:0 0 90 0 180 0 6 0 -6 0;500:0 0 110 0 180 0 6 0 -6 0;800:0 0 130 0 180 0 6 0 -6 0;1100:0 0 150 0 180 0 6 0 -6 0;1400:0 0 180 0 180 0 6 0 -6 0;1600:0 -10 180 0 180 0 20 -30 -10 -20 20;1800:0 0 180 0 180 0 6 0 -6 0;2100:" + S);
            Cles("Danses", "Danse de la gelée tremblotante", "0:" + S + ";150:15 -15 30 40 -30 40 20 -30 -20 -30;300:-12 12 -20 40 30 40 10 -10 -10 -10;450:10 -10 20 30 -20 30 16 -20 -16 -20;600:-8 8 -10 30 20 30 8 -6 -8 -6;750:6 -6 15 20 -15 20 12 -10 -12 -10;900:-3 3 5 15 -5 15 6 0 -6 0;1100:" + S);
            Cles("Acrobaties", "Tombe comme une feuille morte", "0:" + S + ";400:0 -6 90 10 80 10 6 0 -6 0 0 15;800:0 -6 90 10 80 10 30 -50 24 -44 0 -15;1200:10 0 90 10 80 10 60 -100 52 -96 0 12;1700:" + Dos + ";2300:" + Dos + ";2800:" + Cr + ";3200:" + S);
            Cles("Gestes", "Fait l'hélice avec ses bras", "0:" + S + ";200:0 0 100 0 -80 0 6 0 -6 0;400:0 0 190 0 10 0 6 0 -6 0;600:0 0 280 0 100 0 6 0 -6 0;800:0 0 370 0 190 0 6 0 -6 0;1000:0 0 280 0 100 0 6 0 -6 0;1200:0 0 190 0 10 0 6 0 -6 0;1400:0 0 100 0 -80 0 6 0 -6 0;1600:" + S);
        }
    }

    sealed partial class Bonhomme
    {
        // ------------------------------------------------------------ le tour en cours, dessiné par-dessus lui (ou à sa place)
        string tr;
        double trDebut, trFin;
        // les durées sont celles du rythme normal : le réglage « vitesse » les allonge ou les raccourcit comme les animations
        static double Rythme { get { return Math.Max(0.05, R.D("vitesse") / 100); } }
        void Tr(string nom, double duree) { tr = nom; trDebut = temps; trFin = temps + duree / Rythme; }
        bool EnTr(string nom) { return tr == nom && temps < trFin; }
        double TrT { get { return (temps - trDebut) * Rythme; } }
        double TrReste { get { return (trFin - temps) * Rythme; } }
        void Prolonger(double duree) { trFin = temps + duree / Rythme; }
        void TrFini() { trFin = temps; }

        // des choses à faire un peu plus tard pendant une scène (une réplique, un bruit) ; oubliées si on lui demande autre chose
        readonly List<KeyValuePair<double, Action>> echeances = new List<KeyValuePair<double, Action>>();
        void Plus(double dans, Action quoi) { echeances.Add(new KeyValuePair<double, Action>(temps + dans / Rythme, quoi)); }
        void Echeances()
        {
            for (int i = 0; i < echeances.Count; i++)
                if (temps >= echeances[i].Key) { Action quoi = echeances[i].Value; echeances.RemoveAt(i); i--; quoi(); }
            McAvancer();
        }
        void OublierTours() { echeances.Clear(); trFin = 0; McOublier(); }

        static double Borne(double x) { return x < 0 ? 0 : x > 1 ? 1 : x; }
        static double Doux(double x) { x = Borne(x); return x * x * (3 - 2 * x); }
        static double Alea(int i, int j)
        {
            unchecked
            {
                int h = i * 73856093 ^ j * 19349663;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535.0;
            }
        }
        static Color Rvb(int v, double a = 1) { return Color.FromArgb((byte)(Borne(a) * 255), (byte)(v >> 16), (byte)(v >> 8), (byte)v); }
        static Brush Pc(int v, double a = 1) { return Blocs.Pinceau(Rvb(v, a)); }
        static Pen Pl(int v, double a, double epaisseur) { return Dessin.Plume(Rvb(v, a), epaisseur); }

        // Une animation faite pour un tour : la pose selon le temps écoulé, en secondes.
        static Anim Faite(string nom, double duree, Func<double, double[]> pose)
        {
            var a = new Anim { Nom = nom, Duree = duree, Tours = 1 };
            a.Pose = ph => pose(Borne(ph) * duree);
            return a;
        }
        static double Cycles(Anim a, double secondes) { return Math.Max(1, Math.Round(secondes / a.Duree)); }
        // Une animation existante, pour enchaîner : jamais une scène, un déplacement ni une pose de rebord. Un geste du haut du
        // corps (« Salut »…) ne rappelle jamais la suite : on lui ajoute des jambes, debout, pour en faire une animation entière.
        static Anim Ou(string nom, Anim sinon)
        {
            Anim a = Biblio.Trouver(nom);
            if (a == null || a.Special != null || a.Deplace || a.SurFenetre) return sinon;
            if (!a.Haut) return a;
            var plein = new Anim { Nom = a.Nom, Duree = a.Duree, Tours = a.Tours, Objet = a.Objet, Son = a.Son, SonA = a.SonA };
            double[] debout = Biblio.Neutre();
            plein.Pose = t => Superposer(debout, a.Pose(t));
            return plein;
        }
        int CoteLibre() { double g, d; Limites(out g, out d); return ancre.X - g > d - ancre.X ? -1 : 1; }      // le côté où il y a le plus de place

        // Le tracé de toujours, mais sans les jambes, ou avec des jambes à moitié dessinées (gomme, crayon) : j1, j2 = part
        // dessinée de chaque jambe (cuisse puis tibia), alpha = leur opacité.
        void TracerJambes(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Pen contour, Pen trait, Brush plein, double j1, double j2, double alpha)
        {
            for (int passe = contour == null ? 1 : 0; passe < 2; passe++)
            {
                Pen plume = passe == 0 ? contour : trait;
                dc.DrawLine(plume, e(o.Cou), e(o.C2)); dc.DrawLine(plume, e(o.C2), e(o.M2));
                if (alpha > 0.01) dc.PushOpacity(alpha);
                Jambe(dc, plume, e, o.Hanche, o.G2, o.P2, j2);
                if (alpha > 0.01) dc.Pop();
                dc.DrawLine(plume, e(o.Hanche), e(o.Cou));
                dc.DrawEllipse(passe == 1 ? plein : null, plume, e(o.Tete), o.Rayon * s, o.Rayon * s);
                dc.DrawLine(plume, e(o.Cou), e(o.C1)); dc.DrawLine(plume, e(o.C1), e(o.M1));
                if (alpha > 0.01) dc.PushOpacity(alpha);
                Jambe(dc, plume, e, o.Hanche, o.G1, o.P1, j1);
                if (alpha > 0.01) dc.Pop();
            }
        }

        static void Jambe(DrawingContext dc, Pen plume, Func<Point, Point> e, Point hanche, Point genou, Point pied, double part)
        {
            if (part <= 0) return;
            Point h = e(hanche), g = e(genou), p = e(pied);
            double cuisse = Math.Min(1, part * 2), tibia = Math.Max(0, part * 2 - 1);
            dc.DrawLine(plume, h, h + (g - h) * cuisse);
            if (tibia > 0) dc.DrawLine(plume, g, g + (p - g) * tibia);
        }

        // ------------------------------------------------------------ les crochets appelés par Dessiner
        // Les déformations du corps : grosse tête, élastique, écrasé par une enclume.
        void Transformer(ref Dessin.Os o, ref Func<Point, Point> e, double ox, double oy)
        {
            if (temps >= trFin) return;
            double t = TrT;
            if (tr == "grossetete")
            {
                double k = 1 + 1.6 * (t < 4 ? Doux(t / 1.2) * (1 + 0.05 * Math.Sin(t * 7)) : 1 - Doux((t - 4) / 0.35));
                double r = o.Rayon;
                o.Tete = o.Cou + (o.Tete - o.Cou) * ((r * k + 1) / (r + 1));
                o.Rayon = r * k;
            }
            else if (tr == "elastique" || tr == "ecrase")
            {
                double ky;
                if (tr == "elastique") { double u = t % elastiquePeriode; ky = 1 + 0.45 * Math.Sin(2 * Math.PI * 2.4 * u) * Math.Exp(-2 * u); }
                else ky = t < 1.2 ? 1 - 0.65 * Doux(t / 0.08) : 1 - 0.65 * Math.Exp(-3 * (t - 1.2)) * Math.Cos(2 * Math.PI * 2 * (t - 1.2));
                double kx = 1 / Math.Sqrt(Math.Max(0.2, ky));
                Func<Point, Point> avant = e;
                e = p => { Point q = avant(p); return new Point(ox + (q.X - ox) * kx, oy + (q.Y - oy) * ky); };
            }
        }
        double elastiquePeriode = 1;

        void ToursDessous(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Color couleur, Pen contour, Pen trait, double ox, double oy, double x0, double y0, double x1, double y1)
        {
            Tours29Dessous(dc, TrT, ox, oy);
            if (temps >= trFin) return;
            double t = TrT;
            switch (tr)
            {
                case "aura": PeindreAura(dc, o, e, t, oy); break;
                case "hologramme":
                    {
                        Point h = e(o.Hanche);
                        double haut = e(o.Tete).Y - o.Rayon * s, f = Borne(TrReste / 0.5);
                        var cone = new StreamGeometry();
                        using (StreamGeometryContext g = cone.Open())
                        {
                            g.BeginFigure(new Point(h.X - 16 * s, oy), true, true);
                            g.LineTo(new Point(h.X - 46 * s, haut - 10 * s), true, false);
                            g.LineTo(new Point(h.X + 46 * s, haut - 10 * s), true, false);
                            g.LineTo(new Point(h.X + 16 * s, oy), true, false);
                        }
                        dc.DrawGeometry(new LinearGradientBrush(Rvb(0x6CE8FF, 0.32 * f), Rvb(0x6CE8FF, 0), 90), null, cone);
                        dc.DrawEllipse(Pc(0x2A2E36), Pl(0x6CE8FF, 0.8, 1.5 * s), new Point(h.X, oy), 24 * s, 5 * s);
                        break;
                    }
                case "ralenti":                                 // des images fantômes de ses poses d'il y a un instant
                    for (int k = 3; k >= 1; k--)
                    {
                        int recul = k * 7;
                        if (passe.Count <= recul) continue;
                        Dessin.Os vieux = Dessin.Calculer(passe[passe.Count - 1 - recul], false);
                        Pen p = Dessin.Plume(Color.FromArgb((byte)(110 - k * 28), couleur.R, couleur.G, couleur.B), trait.Thickness);
                        Dessin.Tracer(dc, vieux, e, s, null, p, null);
                    }
                    break;
                default: McDessous(dc, o, e, t, ox, oy); break;
            }
        }

        bool TracerTours(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Color couleur, Pen contour, Pen trait, double ox, double oy, double x0, double y0, double x1, double y1)
        {
            if (temps >= trFin) return false;
            double t = TrT;
            Brush plein = TeteCreuse(couleur) ? null : trait.Brush;
            switch (tr)
            {
                case "pixel": PeindrePixels(dc, o, e, couleur); return true;
                case "glitch": PeindreGlitch(dc, o, e, contour, trait, plein, t, x0, y0, x1, y1); return true;
                case "hologramme": PeindreHolo(dc, o, e, t, x0, y0, x1, y1); return true;
                case "tornade": dc.PushOpacity(0.35); Dessin.Tracer(dc, o, e, s, contour, trait, plein); dc.Pop(); return true;
                case "ressorts": PeindreRessorts(dc, o, e, contour, trait, plein, couleur); return true;
                case "gomme":
                    {
                        double alpha = t < 0.8 ? 1 : t < 2.6 ? 1 - (t - 0.8) / 1.8 : 0;
                        if (t < 5.6) TracerJambes(dc, o, e, contour, trait, plein, alpha > 0 ? 1 : 0, alpha > 0 ? 1 : 0, alpha);
                        else TracerJambes(dc, o, e, contour, trait, plein, Borne((t - 5.6) / 1.0), Borne((t - 6.6) / 1.0), 1);
                        return true;
                    }
            }
            return McTracer(dc, o, e, couleur, contour, trait, plein, t, ox, oy);
        }

        void ToursDessus(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Color couleur, Pen contour, Pen trait, double ox, double oy, double x0, double y0, double x1, double y1)
        {
            if (temps >= trFin) return;
            double t = TrT;
            Brush plein = TeteCreuse(couleur) ? null : trait.Brush;
            switch (tr)
            {
                case "glace": PeindreGlace(dc, t, oy, x0, y0, x1); break;
                case "nuage": PeindreNuage(dc, o, e, t, oy); break;
                case "tornade": PeindreTornade(dc, o, e, t, oy); break;
                case "etoiles": PeindreEtoiles(dc, o, e, t); break;
                case "fantome": PeindreFantome(dc, o, e, t); break;
                case "glitch": PeindreErreur(dc, o, e, t); break;
                case "bulle": PeindreBulle(dc, o, e, t); break;
                case "arcade": PeindreArcade(dc, o, e, oy); break;
                case "papillons": PeindrePapillons(dc, o, e, t); break;
                case "neige": PeindreNeigeSurLui(dc, o, e); break;
                case "loupe": PeindreLoupe(dc, o, e, contour, trait, plein, t, ox); break;
                case "ralenti": PeindreBalles(dc, t, ox, oy); break;
                case "confettis": if (t < 1.1) PeindreCanon(dc, o, e, t); break;
                case "gomme": PeindreCrayons(dc, o, e, t, ox, oy); break;
                case "hologramme":                               // ses lignes de balayage
                    for (double y = y0 + (temps * 30 * s) % (4 * s); y < y1; y += 4 * s)
                        dc.DrawRectangle(Pc(0xFFFFFF, 0.1), null, new Rect(x0, y, x1 - x0, 1.2 * s));
                    break;
                default: if (!Tours29Dessus(dc, o, e, couleur, contour, trait, plein, t, ox, oy)) McDessus(dc, o, e, couleur, contour, trait, plein, t, ox, oy); break;
            }
        }

        // ------------------------------------------------------------ 1. gelé dans un bloc de glace
        void Geler()
        {
            RangerScene();
            Sons.Jouer("glisse", "sonsPouvoirs");
            Dire("Brrr… il fait froid…", 2);
            Anim froid = Ou("Frissonne de froid", Biblio.Sursaut);
            Jouer(froid, Cycles(froid, 1.4), () =>
            {
                double[] fige = (double[])pose.Clone();
                Tr("glace", 4.5);
                Sons.Jouer("glisse", "sonsPouvoirs");
                Jouer(Faite("Gelé", 3.8, x => (double[])fige.Clone()), 1, () =>
                {
                    Sons.Jouer("coup", "sonsPouvoirs");
                    Dire("Libre ! Mais j'ai encore froid.", 2.5);
                    Jouer(froid, Cycles(froid, 1.6));
                });
            });
        }

        void PeindreGlace(DrawingContext dc, double t, double oy, double x0, double y0, double x1)
        {
            double marge = 8 * s, gauche = x0 - marge, droite = x1 + marge, haut = y0 - marge, bas = oy + 2 * s;
            if (droite - gauche < 70 * s) { double m = (gauche + droite) / 2; gauche = m - 35 * s; droite = m + 35 * s; }
            if (t < 3.8)
            {
                double top = bas - (bas - haut) * Doux(t / 0.4);
                var r = new Rect(gauche, top, droite - gauche, Math.Max(1, bas - top));
                dc.DrawRoundedRectangle(new LinearGradientBrush(Rvb(0xC8EEFF, 0.5), Rvb(0x7FC8F0, 0.3), 90), Pl(0xF0FAFF, 0.9, 2 * s), r, 3 * s, 3 * s);
                Pen reflet = Pl(0xFFFFFF, 0.6, 3 * s);
                if (r.Height > 30 * s)
                {
                    dc.DrawLine(reflet, new Point(r.Left + 8 * s, r.Top + 10 * s), new Point(r.Left + 8 * s, r.Top + Math.Min(r.Height - 8 * s, 60 * s)));
                    dc.DrawLine(reflet, new Point(r.Left + 15 * s, r.Top + 10 * s), new Point(r.Left + 15 * s, r.Top + Math.Min(r.Height - 8 * s, 26 * s)));
                }
                if (t > 2.8)                                    // la glace se fend
                {
                    dc.PushClip(new RectangleGeometry(r));
                    int n = Math.Min(8, 1 + (int)((t - 2.8) * 8));
                    Pen fente = Pl(0xFFFFFF, 0.95, 1.6 * s);
                    var c = new Point((gauche + droite) / 2, (top + bas) / 2);
                    for (int i = 0; i < n; i++)
                    {
                        Point p = c;
                        double a = Alea(i, 7) * 2 * Math.PI;
                        for (int j = 0; j < 4; j++)
                        {
                            a += (Alea(i, j) - 0.5) * 1.2;
                            var q = new Point(p.X + Math.Cos(a) * 15 * s, p.Y + Math.Sin(a) * 15 * s);
                            dc.DrawLine(fente, p, q);
                            p = q;
                        }
                    }
                    dc.Pop();
                }
                return;
            }
            double u = t - 3.8, f = Borne(1 - u / 0.7);             // elle vole en éclats
            for (int i = 0; i < 16; i++)
            {
                double vx = (Alea(i, 1) - 0.5) * 520 * s, vy = -(120 + Alea(i, 2) * 260) * s, c = (5 + Alea(i, 5) * 7) * s;
                double px = gauche + Alea(i, 3) * (droite - gauche) + vx * u, py = haut + Alea(i, 4) * (bas - haut) + vy * u + 900 * s * u * u;
                var eclat = new StreamGeometry();
                using (StreamGeometryContext g = eclat.Open())
                {
                    g.BeginFigure(new Point(px, py - c), true, true);
                    g.LineTo(new Point(px + c * 0.8, py + c * 0.5), true, false);
                    g.LineTo(new Point(px - c * 0.7, py + c * 0.6), true, false);
                }
                dc.DrawGeometry(Pc(0xD8F4FF, 0.8 * f), Pl(0xFFFFFF, 0.9 * f, 1 * s), eclat);
            }
        }

        // ------------------------------------------------------------ 2. en 8 bits : tout en gros pixels
        void HuitBits()
        {
            RangerScene();
            Tr("pixel", 30);
            Sons.Jouer("pop", "sonsPouvoirs");
            Dire("Mode 8 bits !", 2.5);
            Jouer(Biblio.SautPoing, 3, () =>
            {
                Anim danse = UneDanse();
                Jouer(danse, Cycles(danse, 4.5), () => { TrFini(); Sons.Jouer("pop", "sonsPouvoirs"); Dire("Retour en haute définition.", 2.5); Repos(); });
            });
        }

        void PeindrePixels(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Color couleur)
        {
            double g = Math.Max(3, 5 * s);
            var cases = new HashSet<long>();
            Action<Point, Point> segment = (a, b) =>
            {
                Point pa = e(a), pb = e(b);
                int n = (int)Math.Ceiling((pb - pa).Length / (g * 0.5)) + 1;
                for (int i = 0; i <= n; i++)
                {
                    double k = (double)i / n;
                    cases.Add(Case(Math.Floor((pa.X + (pb.X - pa.X) * k) / g), Math.Floor((pa.Y + (pb.Y - pa.Y) * k) / g)));
                }
            };
            segment(o.Cou, o.C1); segment(o.C1, o.M1); segment(o.Cou, o.C2); segment(o.C2, o.M2); segment(o.Hanche, o.Cou);
            segment(o.Hanche, o.G1); segment(o.G1, o.P1); segment(o.Hanche, o.G2); segment(o.G2, o.P2);
            Point tete = e(o.Tete);
            double r = o.Rayon * s;
            bool creuse = TeteCreuse(couleur);
            for (double y = tete.Y - r - g; y <= tete.Y + r + g; y += g)
                for (double x = tete.X - r - g; x <= tete.X + r + g; x += g)
                {
                    double cx = Math.Floor(x / g), cy = Math.Floor(y / g), d = new Vector((cx + 0.5) * g - tete.X, (cy + 0.5) * g - tete.Y).Length;
                    if (d <= r + g * 0.3 && (!creuse || d >= r - g * 1.1)) cases.Add(Case(cx, cy));
                }
            Brush plein = Blocs.Pinceau(couleur), sombre = Pc(0x101010, 0.85);
            foreach (int passe in new[] { 0, 1 })
                foreach (long c in cases)
                {
                    double cx = c / 8192 - 4096, cy = c % 8192 - 4096, bord = passe == 0 ? 1.2 * s : 0.35;      // les cases se chevauchent un peu : pas de quadrillage
                    dc.DrawRectangle(passe == 0 ? sombre : plein, null, new Rect(cx * g - bord, cy * g - bord, g + 2 * bord, g + 2 * bord));
                }
        }
        static long Case(double x, double y) { return (long)(Math.Max(-4096, Math.Min(4095, x)) + 4096) * 8192 + (long)(Math.Max(-4096, Math.Min(4095, y)) + 4096); }

        // ------------------------------------------------------------ 3. son petit nuage de pluie
        bool abrite;
        void PetitNuage()
        {
            RangerScene();
            abrite = false;
            Tr("nuage", 40);
            Sons.Jouer("glisse", "sonsPouvoirs");
            Dire("Oh non… un nuage rien que pour moi.", 2.5);
            int sens = CoteLibre();
            Jouer(Biblio.LeveLesYeux, 1, () => AllerVers(ancre.X + sens * 260 * s, Biblio.Marche, () =>
            {
                Dire("Il me suit !", 2);
                Jouer(Ou("Regarde ses pieds", Biblio.Admire), 1, () =>
                {
                    abrite = true;
                    Prolonger(6);
                    Dire("Heureusement, j'ai mon parapluie.", 2.5);
                    Anim para = Ou("Parapluie", Biblio.Admire);
                    Jouer(para, Cycles(para, 5.6), () => { Dire("Enfin le soleil !", 2); Jouer(Ou("Saute de joie, bras en V", Biblio.Danse), 1); });
                });
            }));
        }

        void PeindreNuage(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t, double oy)
        {
            double reste = TrReste, f = Math.Min(Borne(t / 0.6), Borne(reste / 0.6));
            Point h = e(o.Hanche), tete = e(o.Tete);
            double cx = h.X, cy = Math.Max(30 * s, tete.Y - o.Rayon * s - 78 * s);
            if (t > 0.6 && reste > 0.8)
            {
                Pen goutte = Pl(0x9CC8F0, 0.85 * f, 1.6 * s);
                double arret = abrite ? tete.Y - o.Rayon * s - 34 * s : oy, depart = cy + 12 * s, longueur = arret - depart;
                if (longueur > 10 * s)
                    for (int i = 0; i < 16; i++)
                    {
                        double x = cx + (Alea(i, 1) - 0.5) * 72 * s, y = depart + (t * 430 * s + Alea(i, 2) * longueur) % longueur;
                        dc.DrawLine(goutte, new Point(x, y), new Point(x - 1 * s, Math.Min(arret, y + 9 * s)));
                        if (arret - y < 12 * s) dc.DrawEllipse(null, Pl(0xBFE0FF, 0.6 * f, 1 * s), new Point(x, arret), 4 * s, 1.5 * s);      // éclaboussure
                    }
            }
            bool eclair = reste > 1.1 && reste < 1.4;
            Color gris = eclair ? Rvb(0xF4F4FF) : Rvb(0x8A909C);
            dc.DrawEllipse(Pc(0x6E7480, 0.95 * f), null, new Point(cx, cy + 9 * s), 46 * s, 10 * s);
            foreach (double[] b in new[] { new[] { -28.0, 3, 17 }, new[] { -6.0, -7, 22 }, new[] { 18.0, -1, 19 }, new[] { 36.0, 6, 13 }, new[] { -44.0, 8, 11 } })
                dc.DrawEllipse(Blocs.Pinceau(Color.FromArgb((byte)(240 * f), gris.R, gris.G, gris.B)), null, new Point(cx + b[0] * s, cy + b[1] * s), b[2] * s, b[2] * s * 0.8);
            if (eclair)
            {
                var zig = new StreamGeometry();
                using (StreamGeometryContext g = zig.Open())
                {
                    g.BeginFigure(new Point(cx + 6 * s, cy + 14 * s), false, false);
                    g.LineTo(new Point(cx - 4 * s, cy + 34 * s), true, false);
                    g.LineTo(new Point(cx + 6 * s, cy + 36 * s), true, false);
                    g.LineTo(new Point(cx - 6 * s, cy + 60 * s), true, false);
                }
                dc.DrawGeometry(null, Pl(0xFFF6A0, 1, 3 * s), zig);
            }
        }

        // ------------------------------------------------------------ 4. il monte en puissance
        void MonterEnPuissance()
        {
            RangerScene();
            Tr("aura", 5.2);
            Sons.Jouer("energie", "sonsPouvoirs");
            Dire("Hmmmmm…", 2.8);
            Jouer(Biblio.TPuissance, 1, () =>
            {
                Sons.Jouer("grandsaut", "sonsPouvoirs");
                Dire("HAAAAAA !", 1.6);
                Jouer(Biblio.Rugit, 1, () => { Dire("Je déborde d'énergie !", 2.5); Jouer(Biblio.PoingHaut, 2); });
            });
        }

        void PeindreAura(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t, double oy)
        {
            double force = t < 3.2 ? 0.25 + 0.75 * Doux(t / 3) : Borne(1 - (t - 3.4) / 1.6);
            foreach (double k in new[] { 9.0, 5.5 })
                Dessin.Tracer(dc, o, e, s, null, Dessin.Plume(Rvb(0xFFD540, (k > 6 ? 0.2 : 0.32) * force), R.D("epaisseur") * s * k), null);
            Point h = e(o.Hanche), c = e(o.Cou);
            double cx = (h.X + c.X) / 2, haut = e(o.Tete).Y - o.Rayon * s;
            for (int i = 0; i < 10; i++)                         // des flammes dorées qui montent tout autour
            {
                double ph = (t * 1.6 + Alea(i, 3)) % 1, x = cx + (Alea(i, 1) - 0.5) * 64 * s, y = oy - ph * (oy - haut + 40 * s);
                double l = (6 + 8 * Alea(i, 2)) * s * force, hh = (18 + 14 * Alea(i, 4)) * s * force;
                var flamme = new StreamGeometry();
                using (StreamGeometryContext g = flamme.Open())
                {
                    g.BeginFigure(new Point(x - l, y), true, true);
                    g.QuadraticBezierTo(new Point(x - l * 0.2, y - hh * 0.6), new Point(x, y - hh), true, false);
                    g.QuadraticBezierTo(new Point(x + l * 0.2, y - hh * 0.6), new Point(x + l, y), true, false);
                }
                dc.DrawGeometry(Pc(0xFFE070, 0.6 * (1 - ph) * force), null, flamme);
            }
            if (t < 3.4)                                         // des cailloux qui se soulèvent
                for (int i = 0; i < 5; i++)
                {
                    double x = cx + (i - 2) * 26 * s + 5 * s * Alea(i, 8), y = oy - 4 * s - Doux(t / 3) * (20 + 30 * Alea(i, 6)) * s + 2 * s * Math.Sin(t * 5 + i);
                    dc.DrawRectangle(Pc(0x7A7066), null, new Rect(x - 3 * s, y - 3 * s, 6 * s, 5 * s));
                }
            if (t > 3.2 && t < 4)                                // l'onde de choc
            {
                double u = (t - 3.2) / 0.8;
                dc.DrawEllipse(null, Pl(0xFFF4C0, 0.85 * (1 - u), 4 * s * (1 - u) + 1), new Point(cx, (h.Y + c.Y) / 2), 40 * s + 120 * s * u, 30 * s + 100 * s * u);
            }
        }

        // ------------------------------------------------------------ 5. il se change en tornade
        void Tourbillon()
        {
            RangerScene();
            Tr("tornade", 30);
            Sons.Jouer("swish", "sonsPouvoirs");
            Dire("Tourbillon !", 2);
            int sens = CoteLibre();
            AllerVers(ancre.X + sens * 340 * s, Biblio.TTourbillon, () => AllerVers(ancre.X - sens * 220 * s, Biblio.TTourbillon, () =>
            {
                Tr("etoiles", 3);
                Dire("Ouh là… tout tourne.", 2.5);
                Anim etourdi = Ou("Tourne de l'œil, tout étourdi", Biblio.Sursaut);
                Jouer(etourdi, Cycles(etourdi, 2.8));
            }));
        }

        void PeindreTornade(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t, double oy)
        {
            double f = Borne(t / 0.5), cx = e(o.Hanche).X;
            for (int j = 0; j < 11; j++)
            {
                double y = oy - 4 * s - j * 15 * s, rx = (9 + j * 6.5) * s * f, ry = (3 + j * 0.7) * s;
                double dx = Math.Sin(temps * 8 + j * 0.7) * 6 * s, a = 0.55 - j * 0.02;
                dc.DrawEllipse(null, Pl(0xD8DCE4, a + 0.15, 3.6 * s), new Point(cx + dx, y), rx, ry);
                double ang = temps * 14 + j * 1.9;                   // des feuilles et des grains de poussière emportés
                dc.DrawRectangle(Pc(j % 2 == 0 ? 0x6DA544 : 0x9C7A4E, 0.9), null, new Rect(cx + dx + Math.Cos(ang) * rx - 2 * s, y + Math.Sin(ang) * ry - 2 * s, 4 * s, 3 * s));
            }
        }

        void PeindreEtoiles(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t)
        {
            Point tete = e(o.Tete);
            for (int i = 0; i < 3; i++)
            {
                double a = temps * 5 + i * 2.1;
                Etoile(dc, new Point(tete.X + Math.Cos(a) * 22 * s, tete.Y - o.Rayon * s * 1.1 + Math.Sin(a) * 6 * s), 6 * s, 0xFFE040, Borne(TrReste / 0.4));
            }
        }

        static void Etoile(DrawingContext dc, Point c, double r, int couleur, double alpha)
        {
            var g = new StreamGeometry();
            using (StreamGeometryContext k = g.Open())
                for (int i = 0; i < 10; i++)
                {
                    double a = -Math.PI / 2 + i * Math.PI / 5, d = i % 2 == 0 ? r : r * 0.45;
                    var p = new Point(c.X + Math.Cos(a) * d, c.Y + Math.Sin(a) * d);
                    if (i == 0) k.BeginFigure(p, true, true); else k.LineTo(p, true, false);
                }
            dc.DrawGeometry(Pc(couleur, alpha), Pl(0x8A6A00, alpha * 0.8, 0.8), g);
        }

        // ------------------------------------------------------------ 6. son reflet n'en fait qu'à sa tête
        bool refletLibre;
        double refletDepuis;
        Anim refletDanse;
        int miroirSens;
        void Miroir()
        {
            RangerScene();
            double l = 96 * s, h = 176 * s, g, d;
            Limites(out g, out d);
            if (ancre.X + face * 150 * s > d || ancre.X + face * 150 * s < g) face = -face;      // la place pour le miroir
            miroirSens = face;
            refletLibre = false;
            Tr("miroir", 13);
            Planter(ancre.X + face * 92 * s - l / 2, ancre.Y - h, l, h, 13, true, PeindreMiroir);
            Sons.Jouer("pop", "sonsPouvoirs");
            Dire("Oh, un miroir !", 2);
            Anim danse = UneDanse();
            Jouer(Ou("Salut", Biblio.Admire), 2, () => Jouer(danse, Cycles(danse, 3), () =>
            {
                refletLibre = true; refletDepuis = temps; refletDanse = UneDanse();      // il s'arrête… son reflet, lui, continue tout seul
                face = miroirSens;
                Jouer(Biblio.Admire, 1, () =>
                {
                    Dire("Hé ! Mais… ?", 2);
                    Jouer(Biblio.Admire, 1, () =>
                    {
                        refletLibre = false;
                        Jouer(Ou("Tombe à la renverse de surprise", Biblio.Sursaut), 1, () => { Dire("J'ai dû rêver…", 2.5); Repos(); });
                    });
                });
            }));
        }

        void PeindreMiroir(DrawingContext dc, double l, double h)
        {
            var cadre = new Rect(2 * s, 0, l - 4 * s, h - 16 * s);
            var verre = new Rect(cadre.Left + 7 * s, cadre.Top + 7 * s, cadre.Width - 14 * s, cadre.Height - 14 * s);
            Pen bois = Pl(0x6B4420, 1, 4 * s);
            dc.DrawLine(bois, new Point(l * 0.3, cadre.Bottom - 2 * s), new Point(l * 0.16, h));
            dc.DrawLine(bois, new Point(l * 0.7, cadre.Bottom - 2 * s), new Point(l * 0.84, h));
            dc.DrawRoundedRectangle(Pc(0x8B5A2B), Pl(0x4E3016, 1, 1.5 * s), cadre, 10 * s, 10 * s);
            dc.DrawRoundedRectangle(new LinearGradientBrush(Rvb(0xD6ECF6), Rvb(0x93B8CC), 60), null, verre, 6 * s, 6 * s);
            double[] p = pose;
            if (refletLibre)
            {
                Anim libre = refletDanse ?? Biblio.Danse;
                double ph = (temps - refletDepuis) * Rythme / libre.Duree;
                p = libre.Pose(ph - Math.Floor(ph));
                if (libre.Haut) p = Superposer(Biblio.Neutre(), p);
            }
            Dessin.Os o = Dessin.Calculer(p, false);
            double k = 0.8 * s, sol = verre.Bottom - 5 * s, x = l / 2;
            int sens = -miroirSens;                                 // tourné vers lui
            Func<Point, Point> e = q => new Point(x + sens * q.X * k, sol + q.Y * k);
            Color c = CouleurDuMoment();
            dc.PushClip(new RectangleGeometry(verre, 6 * s, 6 * s));
            Pen trait = Dessin.Plume(Color.FromArgb(215, c.R, c.G, c.B), R.D("epaisseur") * k);
            Dessin.Tracer(dc, o, e, k, null, trait, TeteCreuse(c) ? null : trait.Brush);
            dc.DrawLine(Pl(0xFFFFFF, 0.35, 6 * s), new Point(verre.Left + 8 * s, verre.Top + 44 * s), new Point(verre.Left + 34 * s, verre.Top + 12 * s));
            dc.Pop();
        }

        // ------------------------------------------------------------ 7. il sort de son corps
        void SortirDuCorps()
        {
            RangerScene();
            Tr("fantome", Biblio.TSieste.Duree);
            Dire("Je suis tout fatigué…", 2);
            Plus(2.4, () => Sons.Jouer("glisse", "sonsPouvoirs"));
            Jouer(Biblio.TSieste, 1, () => { Dire("Quel rêve bizarre…", 2.5); Repos(); });
        }

        static readonly double[] poseFantome = Biblio.L("0 0 80 10 70 20 20 -10 -10 -20");
        void PeindreFantome(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t)
        {
            if (t < 1.4 || t > 5.6) return;
            double k = t < 2.4 ? Doux((t - 1.4) / 1.0) : t > 4.8 ? 1 - Doux((t - 4.8) / 0.8) : 1;
            double dy = -k * 92 * s + 4 * s * Math.Sin(t * 3), dx = k * 26 * s * Math.Sin(t * 1.7);
            double[] p = Biblio.Mix(pose, poseFantome, Doux((t - 1.4) / 0.8));
            p[I.Ep1] += 10 * Math.Sin(t * 4) * k; p[I.Ep2] += 10 * Math.Sin(t * 4 + 1) * k;
            Dessin.Os g = Dessin.Calculer(p, false);
            Func<Point, Point> eg = q => { Point r = e(q); return new Point(r.X + dx, r.Y + dy); };
            double alpha = 0.25 + 0.45 * k;
            Dessin.Tracer(dc, g, eg, s, null, Pl(0xBFE6FF, alpha * 0.4, R.D("epaisseur") * s * 3), null);
            Pen blanc = Pl(0xFFFFFF, alpha, R.D("epaisseur") * s);
            Dessin.Tracer(dc, g, eg, s, null, blanc, Pc(0xFFFFFF, alpha * 0.8));
            if (t > 2.6 && t < 3.9)
            {
                Point tete = eg(g.Tete);
                FormattedText bouh = Dessin.Texte(Langue.T("Bouh !"), 15 * s, Pc(0xFFFFFF, 0.95), true);
                dc.DrawText(bouh, new Point(tete.X - bouh.Width / 2, tete.Y - g.Rayon * s - bouh.Height - 4 * s));
            }
        }

        // ------------------------------------------------------------ 8. bug d'affichage
        void Bugger()
        {
            RangerScene();
            Tr("glitch", 5.5);
            Sons.Jouer("energie", "sonsPouvoirs");
            Dire("Bzz… krr… zzt…", 2);
            Anim danse = UneDanse();
            Jouer(danse, Cycles(danse, 5.2), () => { Dire("Redémarrage réussi !", 2.5); Repos(); });
        }

        void PeindreGlitch(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Pen contour, Pen trait, Brush plein, double t, double x0, double y0, double x1, double y1)
        {
            int image = (int)(t * 14);
            if (image % 9 == 4) return;                            // il disparaît une image de temps en temps
            double bande = (y1 - y0) / 6;
            Pen rouge = Pl(0xFF2840, 0.6, trait.Thickness), cyan = Pl(0x28DCFF, 0.6, trait.Thickness);
            for (int i = 0; i < 6; i++)
            {
                double dx = Alea(image, i) < 0.55 ? 0 : (Alea(i, image) - 0.5) * 26 * s;
                dc.PushClip(new RectangleGeometry(new Rect(x0 - 40 * s, y0 + i * bande, x1 - x0 + 80 * s, bande + 0.5)));
                dc.PushTransform(new TranslateTransform(dx, 0));
                Dessin.Tracer(dc, o, q => { Point r = e(q); return new Point(r.X - 3 * s, r.Y); }, s, null, rouge, null);
                Dessin.Tracer(dc, o, q => { Point r = e(q); return new Point(r.X + 3 * s, r.Y); }, s, null, cyan, null);
                Dessin.Tracer(dc, o, e, s, contour, trait, plein);
                dc.Pop(); dc.Pop();
            }
        }

        void PeindreErreur(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t)
        {
            if (t < 1.4 || t > 3.8) return;
            FormattedText texte = Dessin.Texte(Langue.T("stickman.exe ne répond pas"), 10.5 * s, Brushes.Black);
            double l = texte.Width + 22 * s, h = 54 * s, x = Math.Max(2, Math.Min(largeur - l - 2, e(o.Hanche).X - l / 2)), y = Math.Max(2, e(o.Tete).Y - o.Rayon * s - 70 * s - h);
            dc.DrawRectangle(Pc(0xF2F2F2), Pl(0x707070, 1, 1), new Rect(x, y, l, h));
            dc.DrawRectangle(Pc(0x2B5797), null, new Rect(x, y, l, 14 * s));
            dc.DrawText(Dessin.Texte("✕", 9 * s, Brushes.White), new Point(x + l - 12 * s, y + 1 * s));
            dc.DrawText(texte, new Point(x + 11 * s, y + 19 * s));
            dc.DrawRectangle(Pc(0xE1E1E1), Pl(0x8A8A8A, 1, 1), new Rect(x + l / 2 - 20 * s, y + h - 16 * s, 40 * s, 12 * s));
            FormattedText ok = Dessin.Texte("OK", 8.5 * s, Brushes.Black);
            dc.DrawText(ok, new Point(x + l / 2 - ok.Width / 2, y + h - 15.5 * s));
        }

        // ------------------------------------------------------------ 9. emporté dans une bulle de savon
        void BulleDeSavon()
        {
            RangerScene();
            if (ancre.Y - SystemParameters.VirtualScreenTop < 330 * s && DescendreDAbord(BulleDeSavon)) return;
            Tr("bulle", Biblio.TBulle.Duree);
            Sons.Jouer("glisse", "sonsPouvoirs");
            Dire("Hé ! Une bulle géante !", 2);
            Plus(4.2, () => Dire("Laissez-moi sortir !", 2));
            Plus(6.8, () => Sons.Jouer("pop", "sonsPouvoirs"));
            Jouer(Biblio.TBulle, 1, () => { Dire("Aïe, mes fesses…", 2.5); Repos(); });
        }

        void PeindreBulle(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t)
        {
            Point h = e(o.Hanche), c = e(o.Cou);
            var centre = new Point((h.X + c.X) / 2, (h.Y + c.Y) / 2 - 4 * s);
            if (t < 6.8)
            {
                double r = 70 * s * Doux(t / 0.6), rx = r * (1 + 0.04 * Math.Sin(t * 5)), ry = r * (1 - 0.04 * Math.Sin(t * 5));
                if (r < 1) return;
                var savon = new RadialGradientBrush();
                savon.GradientStops.Add(new GradientStop(Rvb(0xFFFFFF, 0.04), 0.6));
                savon.GradientStops.Add(new GradientStop(Rvb(0xB8E8FF, 0.24), 0.86));
                savon.GradientStops.Add(new GradientStop(Rvb(0xFFC8F0, 0.45), 1));
                dc.DrawEllipse(savon, Pl(0xFFFFFF, 0.5, 1.5 * s), centre, rx, ry);
                dc.DrawEllipse(Pc(0xFFFFFF, 0.6), null, new Point(centre.X - rx * 0.45, centre.Y - ry * 0.52), 9 * s, 5 * s);
                return;
            }
            double u = t - 6.8;                                    // pop !
            if (u > 0.5) return;
            for (int i = 0; i < 14; i++)
            {
                double a = i * 2 * Math.PI / 14, d = 70 * s + 160 * s * u;
                dc.DrawEllipse(Pc(0xD8F0FF, 0.8 * (1 - u / 0.5)), null, new Point(centre.X + Math.Cos(a) * d, centre.Y + Math.Sin(a) * d + 200 * s * u * u), 2.5 * s, 2.5 * s);
            }
        }

        // ------------------------------------------------------------ 10. une soucoupe volante essaie de l'enlever
        void Soucoupe()
        {
            RangerScene();
            if (ancre.Y - SystemParameters.VirtualScreenTop < 430 * s && DescendreDAbord(Soucoupe)) return;
            double l = 260 * s, h = 400 * s;
            Tr("ovni", 10);
            Planter(ancre.X - l / 2, ancre.Y - h, l, h, 10, true, PeindreSoucoupe);
            Sons.Jouer("energie", "sonsPouvoirs");
            Dire("Qu'est-ce que c'est que ça ?", 2.5);
            Plus(3.2, () => Dire("Au secours ! Je m'envole !", 2.2));
            Jouer(Biblio.TSoucoupe, 1, () => { Dire("Ils n'ont pas voulu de moi !", 2.5); Repos(); });
        }

        void PeindreSoucoupe(DrawingContext dc, double l, double h)
        {
            double t = TrT, xc = l / 2, yc = -40 * s + 82 * s * Doux(t / 1.2) + 3 * s * Math.Sin(t * 3);
            if (t > 8) { double u = t - 8; yc -= u * u * 320 * s; xc += u * u * 160 * s; }
            if (t > 2 && t < 6.5 && (int)(t * 20) % 11 != 0)       // le rayon tracteur
            {
                var rayon = new StreamGeometry();
                using (StreamGeometryContext g = rayon.Open())
                {
                    g.BeginFigure(new Point(xc - 22 * s, yc + 12 * s), true, true);
                    g.LineTo(new Point(xc + 22 * s, yc + 12 * s), true, false);
                    g.LineTo(new Point(xc + 72 * s, h), true, false);
                    g.LineTo(new Point(xc - 72 * s, h), true, false);
                }
                double f = Math.Min(Borne((t - 2) / 0.3), Borne((6.5 - t) / 0.3));
                dc.DrawGeometry(new LinearGradientBrush(Rvb(0xD8FFA8, 0.55 * f), Rvb(0xD8FFA8, 0.15 * f), 90), null, rayon);
            }
            dc.DrawEllipse(Pc(0xA8E4FF, 0.85), Pl(0xFFFFFF, 0.7, 1.5 * s), new Point(xc, yc - 10 * s), 30 * s, 22 * s);      // la coupole
            dc.DrawEllipse(new LinearGradientBrush(Rvb(0xD8DCE2), Rvb(0x7C828C), 90), Pl(0x4A4E56, 1, 1.5 * s), new Point(xc, yc), 96 * s, 17 * s);
            dc.DrawEllipse(Pc(0x5A5F68), null, new Point(xc, yc + 6 * s), 70 * s, 6 * s);
            int[] lampes = { 0xFFE040, 0xFF5050, 0x60E8FF };
            for (int i = 0; i < 7; i++)
                dc.DrawEllipse(Pc(lampes[(i + (int)(t * 6)) % 3]), null, new Point(xc + (i - 3) * 24 * s, yc + 3 * s + Math.Abs(i - 3) * -1.2 * s), 4 * s, 4 * s);
        }

        // ------------------------------------------------------------ 11. boule à facettes
        void BouleDisco()
        {
            RangerScene();
            double l = 720 * s, h = 440 * s;
            Tr("disco", 11);
            Planter(ancre.X - l / 2, ancre.Y - h, l, h, 11, true, PeindreDisco);
            Sons.Jouer("tada", "sonsPouvoirs");
            Dire("Que la fête commence !", 2.5);
            Anim danse = UneDanse();
            Jouer(danse, Cycles(danse, 10), () => { Dire("Quelle soirée !", 2.5); Repos(); });
        }

        void PeindreDisco(DrawingContext dc, double l, double h)
        {
            double t = TrT, f = Math.Min(Borne(t / 1), Borne((11 - t) / 1));
            double by = 30 * s + 80 * s * Math.Min(Doux(t / 1), Doux((11 - t) / 1)), r = 26 * s;
            int[] teintes = { 0xFF5CA8, 0x5CE1FF, 0xFFE45C, 0x7CFF6C, 0xB07CFF };
            for (int i = 0; i < 16; i++)                          // les taches de lumière qui tournent
            {
                double a = i * 2 * Math.PI / 16 + t * 0.9, d = 0.6 + 0.4 * Alea(i, 1);
                double x = l / 2 + Math.Cos(a) * l * 0.42 * d, y = h * 0.58 + Math.Sin(a * 1.3) * h * 0.32 * d;
                dc.DrawEllipse(Pc(teintes[i % 5], 0.3 * f), null, new Point(x, y), 15 * s, 11 * s);
            }
            dc.DrawLine(Pl(0xC0C0C0, f, 1.5 * s), new Point(l / 2, 0), new Point(l / 2, by - r));
            dc.DrawEllipse(Pc(0x8E96A4, f), null, new Point(l / 2, by), r, r);
            dc.PushClip(new EllipseGeometry(new Point(l / 2, by), r, r));
            double c = 7 * s, decale = (t * 16 * s) % c;
            for (double y = by - r; y < by + r; y += c)
                for (double x = l / 2 - r - c + decale; x < l / 2 + r; x += c)
                    if (Alea((int)((x - decale) / c) + 50, (int)(y / c) + 50) > 0.45)
                        dc.DrawRectangle(Pc(0xF4F8FF, 0.85 * f), null, new Rect(x + 0.6, y + 0.6, c - 1.2, c - 1.2));
            dc.Pop();
            for (int i = 0; i < 4; i++)                           // des éclats qui scintillent
                if ((int)(t * 5 + i * 3) % 4 == 0)
                    Etoile(dc, new Point(l / 2 + (Alea(i, (int)(t * 5)) - 0.5) * 3 * r, by + (Alea((int)(t * 5), i) - 0.5) * 3 * r), 5 * s, 0xFFFFFF, f);
        }

        // ------------------------------------------------------------ 12. sous les projecteurs
        void Projecteurs()
        {
            RangerScene();
            double l = 560 * s, h = 420 * s;
            Tr("spectacle", 11);
            Planter(ancre.X - l / 2, ancre.Y + 6 * s - h, l, h, 11, true, PeindreSpectacle);
            Sons.Jouer("tada", "sonsPouvoirs");
            Dire("Mesdames et messieurs…", 2.5);
            Anim danse = UneDanse(), reverence = Ou("Révérence profonde", Biblio.Salut);
            Jouer(Ou("Salue le public", Biblio.Salut), 1, () => Jouer(danse, Cycles(danse, 4), () => Jouer(reverence, 2, () => { Dire("Merci, merci !", 2.5); Repos(); })));
        }

        void PeindreSpectacle(DrawingContext dc, double l, double h)
        {
            double t = TrT, ouvert = Doux(t / 1.2) * (1 - Doux((t - 9.8) / 1.0)), f = Math.Min(Borne(t / 0.6), Borne((11 - t) / 0.6));
            dc.DrawRectangle(Pc(0x000000, 0.42 * f), null, new Rect(0, 0, l, h));
            var cone = new StreamGeometry();
            using (StreamGeometryContext g = cone.Open())
            {
                g.BeginFigure(new Point(l / 2 - 18 * s, 0), true, true);
                g.LineTo(new Point(l / 2 + 18 * s, 0), true, false);
                g.LineTo(new Point(l / 2 + 92 * s, h - 6 * s), true, false);
                g.LineTo(new Point(l / 2 - 92 * s, h - 6 * s), true, false);
            }
            dc.DrawGeometry(new LinearGradientBrush(Rvb(0xFFF4C8, 0.12 * f), Rvb(0xFFF4C8, 0.4 * f), 90), null, cone);
            dc.DrawEllipse(Pc(0xFFF4C8, 0.45 * f), null, new Point(l / 2, h - 6 * s), 92 * s, 11 * s);
            for (int i = 0; i < 5; i++)                           // des roses lancées depuis la salle
            {
                double depart = 7 + i * 0.25, u = Borne((t - depart) / 0.8);
                if (t < depart) continue;
                double sx = i % 2 == 0 ? 0 : l, x = sx + (l / 2 + (i - 2) * 18 * s - sx) * u, y = h * 0.4 + (h - 9 * s - h * 0.4) * u - 120 * s * Math.Sin(Math.PI * u);
                dc.DrawLine(Pl(0x3C8A2E, f, 1.5 * s), new Point(x - 6 * s, y + 3 * s), new Point(x + 6 * s, y - 1 * s));
                dc.DrawEllipse(Pc(0xE0203A, f), null, new Point(x + 6 * s, y - 2 * s), 4 * s, 4 * s);
            }
            double w = l / 2 * (1 - 0.8 * ouvert);                  // le rideau rouge
            foreach (double x in new[] { 0, l - w })
            {
                dc.DrawRectangle(new LinearGradientBrush(Rvb(0xB01020), Rvb(0x700810), 0), null, new Rect(x, 0, w, h));
                for (double k = x + 9 * s; k < x + w; k += 18 * s) dc.DrawLine(Pl(0x500408, 0.6, 3 * s), new Point(k, 24 * s), new Point(k, h));
            }
            dc.DrawRectangle(Pc(0x9A0C1C), null, new Rect(0, 0, l, 24 * s));
            dc.DrawLine(Pl(0xF0C040, 1, 3 * s), new Point(0, 24 * s), new Point(l, 24 * s));
            if (t > 9 && t < 10.6)
            {
                FormattedText bravo = Dessin.Texte(Langue.T("Bravo !"), 14 * s, Pc(0xFFFFFF, 0.9), true);
                dc.DrawText(bravo, new Point(l * 0.12, h - 60 * s - 8 * s * Math.Sin(t * 9)));
                dc.DrawText(bravo, new Point(l * 0.78, h - 70 * s - 8 * s * Math.Sin(t * 9 + 1)));
            }
        }

        // ------------------------------------------------------------ 13. mode jeu vidéo
        double sautsDepuis, niveauFait;
        void JeuVideo()
        {
            RangerScene();
            Tr("arcade", 30);
            Sons.Jouer("pop", "sonsPouvoirs");
            Dire("Joueur 1, prêt !", 2);
            sautsDepuis = temps; niveauFait = 0;
            for (int i = 0; i < 4; i++) Plus(i * Biblio.SautPoing.Duree + 0.42, () => Sons.Jouer("pop", "sonsPouvoirs"));
            Jouer(Biblio.SautPoing, 4, () =>
            {
                niveauFait = temps;
                Sons.Jouer("tada", "sonsPouvoirs");
                Dire("Niveau suivant !", 2.5);
                Jouer(Ou("Danse de la joie", Biblio.Danse), 1, () => { TrFini(); Repos(); });
            });
        }

        static readonly string[] coeurPixels = { ".XX.XX.", "XXXXXXX", "XXXXXXX", ".XXXXX.", "..XXX..", "...X..." };
        void PeindreArcade(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double oy)
        {
            Point h = e(o.Hanche), tete = e(o.Tete);
            double haut = Math.Max(8 * s, oy - 212 * s), u = 2 * s;          // à hauteur fixe, comme l'affichage d'un jeu
            for (int c = 0; c < 3; c++)
                for (int j = 0; j < coeurPixels.Length; j++)
                    for (int i = 0; i < 7; i++)
                        if (coeurPixels[j][i] == 'X') dc.DrawRectangle(Pc(0xE8283C), null, new Rect(h.X - 34 * s + c * 17 * s + i * u, haut + j * u, u, u));
            double d = Biblio.SautPoing.Duree;
            int pieces = 0;
            for (int i = 0; i < 4; i++)
            {
                double u2 = (temps - sautsDepuis) * Rythme - (i * d + 0.42);
                if (u2 < 0) continue;
                pieces++;
                if (u2 > 0.8) continue;
                double y = tete.Y - o.Rayon * s - 14 * s - u2 * 60 * s, f = 1 - u2 / 0.8;
                dc.DrawEllipse(Pc(0xFFD54F, f), Pl(0xC78B0C, f, 1.5 * s), new Point(h.X, y), 7 * s * Math.Max(0.2, Math.Abs(Math.Cos(u2 * 12))), 7 * s);
                dc.DrawText(Dessin.Texte("+100", 10 * s, Pc(0xFFFFFF, f), true), new Point(h.X + 10 * s, y - 8 * s));
            }
            var police = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
            var score = new FormattedText("SCORE " + (pieces * 100).ToString("000000", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, police, 12 * s, Brushes.White);
            dc.DrawText(new FormattedText(score.Text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, police, 12 * s, Brushes.Black), new Point(h.X - score.Width / 2 + 1.2 * s, haut + 15 * s + 1.2 * s));
            dc.DrawText(score, new Point(h.X - score.Width / 2, haut + 15 * s));
            if (niveauFait > 0 && temps - niveauFait < 2.5)
            {
                int[] teintes = { 0xFFE040, 0x5CE1FF, 0xFF5CA8 };
                var niveau = new FormattedText(Langue.T("NIVEAU SUIVANT !"), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, police, 16 * s, Pc(teintes[(int)(temps * 8) % 3]));
                dc.DrawText(niveau, new Point(h.X - niveau.Width / 2, haut + 32 * s));
            }
        }

        // ------------------------------------------------------------ 14. une nuée de papillons
        void Papillons()
        {
            RangerScene();
            Tr("papillons", 9);
            Sons.Jouer("note", "sonsPouvoirs");
            Dire("Oh, des papillons !", 2.5);
            Plus(3.0, () => Dire("Il s'est posé sur mon doigt !", 2.2));
            Jouer(Biblio.TPapillon, 1, () => { Dire("Au revoir, les papillons !", 2.5); Jouer(Biblio.Salut, 2); });
        }

        void PeindrePapillons(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t)
        {
            Point h = e(o.Hanche), c = e(o.Cou), main = e(o.M1);
            double cx = (h.X + c.X) / 2, cy = (h.Y + c.Y) / 2 - 20 * s, f = Borne(t / 0.8);
            int[] teintes = { 0xFF9A2E, 0x4FA8FF, 0xFFE14F, 0xFF7AC8, 0xF4F4F4, 0x9CFF6A, 0xC88CFF };
            for (int i = 0; i < 7; i++)
            {
                double x = cx + Math.Cos(t * (0.9 + 0.2 * i) + i * 1.3) * (55 + 12 * i) * s * (2 - f), y = cy + Math.Sin(t * (1.3 + 0.15 * i) + i) * (32 + 5 * i) * s;
                if (i == 0)                                        // le premier se pose sur son doigt
                {
                    double k = t < 2 ? 0 : t < 2.6 ? Doux((t - 2) / 0.6) : t < 5.2 ? 1 : 1 - Doux((t - 5.2) / 0.6);
                    x += (main.X - x) * k; y += (main.Y - 5 * s - y) * k;
                }
                if (t > 7.4) { double u = t - 7.4; y -= u * u * 140 * s; x += (i - 3) * u * 30 * s; }
                double battement = i == 0 && t > 2.6 && t < 5.2 ? 0.5 + 0.5 * Math.Abs(Math.Sin(t * 3)) : Math.Abs(Math.Sin(t * 18 + i * 2));
                double alpha = f * Borne((9 - t) / 0.8);
                Brush aile = Pc(teintes[i], alpha);
                foreach (int cote in new[] { -1, 1 })
                {
                    dc.DrawEllipse(aile, null, new Point(x + cote * 4 * s * battement, y - 2 * s), 4.5 * s * battement + 0.6, 5 * s);
                    dc.DrawEllipse(aile, null, new Point(x + cote * 3 * s * battement, y + 3 * s), 3 * s * battement + 0.5, 3 * s);
                }
                dc.DrawLine(Pl(0x302820, alpha, 1.4 * s), new Point(x, y - 5 * s), new Point(x, y + 5 * s));
            }
        }

        // ------------------------------------------------------------ 15. un canon à confettis
        void Cotillon()
        {
            RangerScene();
            double l = 640 * s, h = 520 * s;
            Tr("confettis", 7);
            Planter(ancre.X - l / 2, ancre.Y - h, l, h, 7, true, PeindreConfettis);
            Dire("Attention…", 1.2);
            Jouer(Biblio.TCotillon, 1, () => { Dire("Surprise !", 2.5); Jouer(Ou("Danse de la joie", Biblio.Danse), 1); });
        }

        void PeindreConfettis(DrawingContext dc, double l, double h)
        {
            double t = TrT - 0.8;                                  // ça part quand il tire la ficelle
            if (t < 0) return;
            int[] teintes = { 0xFF4F6E, 0x4FC3FF, 0xFFE04F, 0x6EE06E, 0xC07CFF, 0xFF9A3C };
            var depart = new Point(l / 2 + face * 14 * s, h - 128 * s);
            double fin = Borne((6.2 - t) / 1.2);
            for (int i = 0; i < 70; i++)
            {
                double a = -Math.PI / 2 + (Alea(i, 1) - 0.5) * 2.4, v = (280 + 260 * Alea(i, 2)) * s, k = (1 - Math.Exp(-3 * t)) / 3;
                double x = depart.X + Math.Cos(a) * v * k + 12 * s * Math.Sin(4 * t + i), y = depart.Y + Math.Sin(a) * v * k + 60 * s * t;
                if (y > h - 3 * s) y = h - 3 * s;
                double retourne = Math.Cos(t * 9 + i);
                dc.PushTransform(new RotateTransform(Alea(i, 3) * 180 + t * 90, x, y));
                dc.DrawRectangle(Pc(teintes[i % 6], fin), null, new Rect(x - 3.5 * s, y - 2 * s * Math.Abs(retourne) - 0.3, 7 * s, 4 * s * Math.Abs(retourne) + 0.6));
                dc.Pop();
            }
        }

        // le petit canon à confettis : un cornet doré tenu à deux mains, la ficelle tirée vers le bas
        void PeindreCanon(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t)
        {
            Point m = e(o.M1), m2 = e(o.M2);
            Vector haut = new Vector(face * 0.25, -1);
            haut.Normalize();
            var cornet = new StreamGeometry();
            using (StreamGeometryContext g = cornet.Open())
            {
                Vector n = new Vector(-haut.Y, haut.X);
                g.BeginFigure(m - haut * 4 * s, true, true);
                g.LineTo(m + haut * 26 * s + n * 9 * s, true, false);
                g.LineTo(m + haut * 26 * s - n * 9 * s, true, false);
            }
            dc.DrawGeometry(Pc(t < 0.8 ? 0xF2C230 : 0xD8A010), Pl(0x8A6410, 1, 1.2 * s), cornet);
            if (t < 0.8) dc.DrawLine(Pl(0xE8E8E8, 1, 1.2 * s), m - haut * 4 * s, m2);
        }

        // ------------------------------------------------------------ 16. la grosse tête
        void GrosseTete()
        {
            RangerScene();
            Tr("grossetete", 4.4);
            Sons.Jouer("energie", "sonsPouvoirs");
            Dire("Ma tête… elle gonfle !", 2);
            Jouer(Biblio.TBalance, 2, () =>
            {
                Sons.Jouer("glisse", "sonsPouvoirs");
                Dire("Pfffffff…", 1.5);
                Jouer(Biblio.Sursaut, 1, () => { Dire("Ouf, taille normale.", 2.5); Repos(); });
            });
        }

        // ------------------------------------------------------------ 17. il devient élastique
        void Elastique()
        {
            RangerScene();
            Anim saut = Ou("Saute de joie, bras en V", Biblio.SautPoing);
            elastiquePeriode = saut.Duree;
            Tr("elastique", 30);
            Sons.Jouer("rebond", "sonsPouvoirs");
            Dire("Boing !", 1.5);
            for (int i = 1; i < 3; i++) Plus(i * saut.Duree, () => Sons.Jouer("rebond", "sonsPouvoirs"));
            Jouer(saut, 3, () => { TrFini(); Dire("Je suis tout élastique !", 2.5); Repos(); });
        }

        // ------------------------------------------------------------ 18. effacé puis redessiné
        void Gommer()
        {
            RangerScene();
            Tr("gomme", Biblio.TGomme.Duree);
            Sons.Jouer("glisse", "sonsPouvoirs");
            Plus(0.3, () => Dire("Hé… qu'est-ce qui me chatouille ?", 2));
            Plus(2.7, () => Dire("Mes jambes ! Elles ont disparu !", 2.4));
            Plus(5.2, () => Dire("Ah, le crayon !", 2));
            Jouer(Biblio.TGomme, 1, () => { Dire("Ouf, merci !", 2.5); Jouer(Ou("Danse de la joie", Biblio.Danse), 1); });
        }

        // la gomme qui frotte (puis le crayon qui redessine) : un gros crayon jaune, la gomme rose d'un côté, la mine de l'autre
        void PeindreCrayons(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t, double ox, double oy)
        {
            var loin = new Point(ox + 130 * s, oy - 230 * s);
            if (t < 2.9)
            {
                double frotte = 0.5 + 0.5 * Math.Sin(t * 13);
                Point cible = e(o.G1) + (e(o.P1) - e(o.G1)) * frotte;
                Point bout = t < 0.8 ? loin + (cible - loin) * Doux(t / 0.8) : t > 2.6 ? cible + (loin - cible) * Doux((t - 2.6) / 0.3) : cible;
                Crayon(dc, bout, true);
                if (t > 0.8 && t < 2.6)                            // des miettes de gomme
                    for (int i = 0; i < 6; i++)
                    {
                        double u = (t * 2 + Alea(i, 1)) % 1;
                        dc.DrawRectangle(Pc(0xE89AA8, 1 - u), null, new Rect(cible.X + (Alea(i, 2) - 0.5) * 30 * s, cible.Y + u * 40 * s, 2.5 * s, 2 * s));
                    }
                return;
            }
            if (t < 5.0 || t > 8.1) return;
            Point vise;
            if (t < 6.6) { double g = Borne((t - 5.6) / 1.0); vise = Long(e(o.Hanche), e(o.G1), e(o.P1), g); }
            else { double g = Borne((t - 6.6) / 1.0); vise = Long(e(o.Hanche), e(o.G2), e(o.P2), g); }
            Point pointe = t < 5.6 ? loin + (e(o.Hanche) - loin) * Doux((t - 5.0) / 0.6) : t > 7.6 ? vise + (loin - vise) * Doux((t - 7.6) / 0.5) : vise;
            Crayon(dc, pointe, false);
        }

        static Point Long(Point a, Point b, Point c, double part)
        {
            return part < 0.5 ? a + (b - a) * (part * 2) : b + (c - b) * (part * 2 - 1);
        }

        void Crayon(DrawingContext dc, Point bout, bool gomme)
        {
            dc.PushTransform(new RotateTransform(35, bout.X, bout.Y));
            double l = 12 * s;
            if (gomme)
            {
                dc.DrawRoundedRectangle(Pc(0xF08CA0), Pl(0x9A4A5A, 1, 1), new Rect(bout.X - l / 2, bout.Y - 14 * s, l, 14 * s), 2 * s, 2 * s);
                dc.DrawRectangle(Pc(0xB8BCC4), null, new Rect(bout.X - l / 2, bout.Y - 22 * s, l, 8 * s));
                dc.DrawRectangle(Pc(0xF2C230), Pl(0x9A7410, 1, 1), new Rect(bout.X - l / 2, bout.Y - 92 * s, l, 70 * s));
            }
            else
            {
                var pointe = new StreamGeometry();
                using (StreamGeometryContext g = pointe.Open())
                {
                    g.BeginFigure(bout, true, true);
                    g.LineTo(new Point(bout.X + l / 2, bout.Y - 16 * s), true, false);
                    g.LineTo(new Point(bout.X - l / 2, bout.Y - 16 * s), true, false);
                }
                dc.DrawGeometry(Pc(0xE8C49A), Pl(0x8A6A4A, 1, 1), pointe);
                dc.DrawEllipse(Pc(0x303030), null, new Point(bout.X, bout.Y - 3 * s), 2 * s, 3 * s);
                dc.DrawRectangle(Pc(0xF2C230), Pl(0x9A7410, 1, 1), new Rect(bout.X - l / 2, bout.Y - 86 * s, l, 70 * s));
            }
            dc.Pop();
        }

        // ------------------------------------------------------------ 19. il devient un hologramme
        void Hologramme()
        {
            RangerScene();
            Tr("hologramme", 30);
            Sons.Jouer("energie", "sonsPouvoirs");
            Dire("Message holographique…", 2.5);
            Plus(2.6, () => Dire("Bonjour depuis le futur !", 2.5));
            Jouer(Ou("Salue le public", Biblio.Admire), 1, () => Jouer(Ou("Salut", Biblio.Admire), 6, () => Jouer(Ou("Révérence profonde", Biblio.Admire), 1, () =>
            {
                Dire("Fin de la transmission.", 2);
                Prolonger(0.5);
                Sons.Jouer("glisse", "sonsPouvoirs");
                Repos();
            })));
        }

        void PeindreHolo(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t, double x0, double y0, double x1, double y1)
        {
            double reste = TrReste, ecrase = reste < 0.5 ? Math.Max(0.03, reste / 0.5) : 1;
            bool tremble = (int)(temps * 20) % 13 == 0;
            Point h = e(o.Hanche);
            dc.PushTransform(new ScaleTransform(1, ecrase, h.X, (y0 + y1) / 2));
            if (tremble) dc.PushTransform(new TranslateTransform(4 * s, 0));
            double alpha = tremble ? 0.45 : 0.78;
            Dessin.Tracer(dc, o, e, s, null, Pl(0x6CE8FF, alpha * 0.3, R.D("epaisseur") * s * 2.6), null);
            Pen trait = Pl(0x9CF2FF, alpha, R.D("epaisseur") * s * 0.8);
            Dessin.Tracer(dc, o, e, s, null, trait, Pc(0x6CE8FF, alpha * 0.35));
            if (tremble) dc.Pop();
            dc.Pop();
        }

        // ------------------------------------------------------------ 20. il neige sur lui
        double neigeSecouee;
        void Neiger()
        {
            RangerScene();
            double l = 520 * s, h = 420 * s;
            Tr("neige", 10.5);
            neigeSecouee = 0;
            Planter(ancre.X - l / 2, ancre.Y - h, l, h, 10.5, true, PeindreNeige);
            Sons.Jouer("glisse", "sonsPouvoirs");
            Dire("Il neige !", 2);
            Anim froid = Ou("Frissonne de froid", Biblio.Sursaut);
            Jouer(Biblio.Admire, 2, () => Jouer(froid, Cycles(froid, 2), () =>
            {
                neigeSecouee = temps;
                Jouer(Biblio.TSecoue, 1, () => { Dire("Brrr ! Un chocolat chaud, vite !", 2.5); Repos(); });
            }));
        }

        void PeindreNeige(DrawingContext dc, double l, double h)
        {
            double t = TrT, f = Math.Min(Borne(t / 0.8), Borne((10.5 - t) / 0.8));
            for (int i = 0; i < 80; i++)
            {
                double x = Alea(i, 1) * l + 18 * s * Math.Sin(t * 1.3 + i), y = (Alea(i, 2) * h + t * 55 * s * (0.6 + 0.4 * Alea(i, 3))) % h, r = (1.5 + 2 * Alea(i, 4)) * s;
                dc.DrawEllipse(Pc(0xFFFFFF, 0.9 * f * Borne((h - y) / (40 * s))), null, new Point(x, y), r, r);
            }
        }

        void PeindreNeigeSurLui(DrawingContext dc, Dessin.Os o, Func<Point, Point> e)
        {
            Point tete = e(o.Tete);
            double r = o.Rayon * s;
            if (neigeSecouee == 0)
            {
                double epais = Math.Min(10 * s, TrT * 1.6 * s);
                if (epais < 1) return;
                dc.DrawEllipse(Pc(0xFFFFFF, 0.97), Pl(0xD8E4F0, 1, 1), new Point(tete.X, tete.Y - r * 0.8), r * 0.95, epais * 0.6 + 2 * s);
                return;
            }
            double u = temps - neigeSecouee;                       // il secoue : des paquets de neige tombent
            if (u > 0.8) return;
            for (int i = 0; i < 6; i++)
                dc.DrawEllipse(Pc(0xFFFFFF, 1 - u / 0.8), null, new Point(tete.X + (i - 2.5) * 6 * s + (i - 2.5) * 40 * s * u, tete.Y - r + 500 * s * u * u), 3 * s, 3 * s);
        }

        // ------------------------------------------------------------ 21. sous la loupe géante
        void Loupe()
        {
            RangerScene();
            Tr("loupe", 8);
            Sons.Jouer("glisse", "sonsPouvoirs");
            Plus(2.2, () => Dire("Coucou là-dedans !", 2.5));
            Jouer(Biblio.Admire, 1, () => Jouer(Ou("Salut", Biblio.Admire), 4, () => Jouer(Ou("Tire la langue en se moquant", Biblio.Admire), 1, () => { Dire("On m'observe…", 2.5); Repos(); })));
        }

        void PeindreLoupe(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Pen contour, Pen trait, Brush plein, double t, double ox)
        {
            Point tete = e(o.Tete);
            var sur = new Point(tete.X + 6 * s * Math.Sin(t * 2), tete.Y + 16 * s);
            Point debut = new Point(ox - 170 * s, sur.Y - 30 * s), fin = new Point(ox + 175 * s, sur.Y - 40 * s);
            Point c = t < 2 ? debut + (sur - debut) * Doux(t / 2) : t > 5.6 ? sur + (fin - sur) * Doux((t - 5.6) / 2.2) : sur;
            double r = 46 * s;
            dc.PushClip(new EllipseGeometry(c, r, r));
            dc.DrawEllipse(Pc(0xEAF6FF, 0.25), null, c, r, r);
            dc.PushTransform(new ScaleTransform(1.9, 1.9, c.X, c.Y));
            Dessin.Tracer(dc, o, e, s, contour, trait, plein);
            dc.Pop();
            dc.DrawEllipse(Pc(0xFFFFFF, 0.35), null, new Point(c.X - r * 0.4, c.Y - r * 0.45), 12 * s, 7 * s);
            dc.Pop();
            Vector manche = new Vector(0.72, 0.7);
            dc.DrawLine(Pl(0x5A3A1E, 1, 10 * s), c + manche * (r + 4 * s), c + manche * (r + 54 * s));
            dc.DrawEllipse(null, Pl(0x30323A, 1, 6 * s), c, r, r);
        }

        // ------------------------------------------------------------ 22. jambes à ressort
        void Ressorts()
        {
            RangerScene();
            Tr("ressorts", 30);
            Sons.Jouer("rebond", "sonsPouvoirs");
            Dire("Des jambes à ressort !", 2);
            int sens = CoteLibre();
            AllerVers(ancre.X + sens * 300 * s, Biblio.TRessort, () => AllerVers(ancre.X - sens * 160 * s, Biblio.TRessort, () => { TrFini(); Dire("Boing… boing… fini.", 2.5); Repos(); }));
        }

        void PeindreRessorts(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Pen contour, Pen trait, Brush plein, Color couleur)
        {
            TracerJambes(dc, o, e, contour, trait, plein, 0, 0, 1);
            Pen metal = Pl(0xB8C0CC, 1, 2.2 * s), ombre = Pl(0x4A5060, 1, 3.6 * s);
            foreach (Point pied in new[] { o.P2, o.P1 })
            {
                Point a = e(o.Hanche), b = e(pied);
                Vector v = b - a, n = new Vector(-v.Y, v.X);
                if (n.Length < 0.01) continue;
                n.Normalize();
                var spires = new StreamGeometry();
                using (StreamGeometryContext g = spires.Open())
                {
                    g.BeginFigure(a, false, false);
                    for (int i = 1; i < 16; i++) g.LineTo(a + v * (i / 16.0) + n * (i % 2 == 0 ? -5 : 5) * s, true, true);
                    g.LineTo(b, true, true);
                }
                dc.DrawGeometry(null, ombre, spires);
                dc.DrawGeometry(null, metal, spires);
                dc.DrawLine(Dessin.Plume(couleur, trait.Thickness * 1.2), new Point(b.X - 6 * s, b.Y), new Point(b.X + 6 * s, b.Y));
            }
        }

        // ------------------------------------------------------------ 23. il esquive au ralenti
        void Ralenti()
        {
            RangerScene();
            Tr("ralenti", Biblio.TRalenti.Duree);
            Sons.Jouer("glisse", "sonsPouvoirs");
            Dire("Tout… se… passe… au… ralenti…", 3);
            Jouer(Biblio.TRalenti, 1, () => { Dire("Esquivé !", 2); Jouer(Ou("Saute de joie, bras en V", Biblio.Danse), 1); });
        }

        void PeindreBalles(DrawingContext dc, double t, double ox, double oy)
        {
            double[] hauteurs = { 96, 74, 106 }, departs = { 1.4, 2.4, 3.3 };
            for (int j = 0; j < 3; j++)
            {
                double u = (t - departs[j]) / 1.4;
                if (u < 0 || u > 1) continue;
                for (int k = 3; k >= 0; k--)                         // la balle et sa traînée
                {
                    double x = ox + face * (175 - 350 * (u - k * 0.02)) * s, y = oy - hauteurs[j] * s;
                    dc.DrawEllipse(Pc(0xD8F040, k == 0 ? 1 : 0.18), k == 0 ? Pl(0x8A9A10, 1, 1) : null, new Point(x, y), 6 * s, 6 * s);
                }
            }
        }

        // ------------------------------------------------------------ l'aiguillage : les tours de cette fournée
        bool TourDe28(string special)
        {
            switch (special)
            {
                case "x:glace": Geler(); return true;
                case "x:pixel": HuitBits(); return true;
                case "x:nuage": PetitNuage(); return true;
                case "x:aura": MonterEnPuissance(); return true;
                case "x:tornade": Tourbillon(); return true;
                case "x:miroir": Miroir(); return true;
                case "x:fantome": SortirDuCorps(); return true;
                case "x:glitch": Bugger(); return true;
                case "x:bulle": BulleDeSavon(); return true;
                case "x:ovni": Soucoupe(); return true;
                case "x:disco": BouleDisco(); return true;
                case "x:spectacle": Projecteurs(); return true;
                case "x:arcade": JeuVideo(); return true;
                case "x:papillons": Papillons(); return true;
                case "x:confettis": Cotillon(); return true;
                case "x:grossetete": GrosseTete(); return true;
                case "x:elastique": Elastique(); return true;
                case "x:gomme": Gommer(); return true;
                case "x:hologramme": Hologramme(); return true;
                case "x:neige": Neiger(); return true;
                case "x:loupe": Loupe(); return true;
                case "x:ressorts": Ressorts(); return true;
                case "x:ralenti": Ralenti(); return true;
            }
            return TourDe29(special);
        }

        // ------------------------------------------------------------ banc d'essai : --scene "nom" image.png [secondes]
        // Joue une animation ou une scène dans une fenêtre jamais montrée, avec une horloge à soi (30 images par seconde),
        // et écrit huit vues de la scène sur une planche. Ni son, ni réglage enregistré, ni ami, ni fenêtre de décor à l'écran.
        static double horlogeEssai;
        static double Maintenant() { return R.Essai ? horlogeEssai : chrono.Elapsed.TotalSeconds; }

        public static void Essayer(string nom, string fichier, double secondes, double zone = 640)
        {
            Anim a = Biblio.Trouver(nom);
            if (a == null) { File.WriteAllText(fichier + ".txt", "Animation introuvable : " + nom); return; }
            R.Essai = true;
            foreach (string cle in new[] { "nombre", "fenetres", "maisonToujours", "sons", "lueur", "arcenciel", "musique", "correcteur", "pubs", "ferme" }) R.Mettre(cle, 0);
            foreach (string cle in new[] { "bulles", "objets", "ombre", "maison", "paysages", "creatures" }) R.Mettre(cle, 1);
            R.Mettre("taille", 1);
            R.Mettre("trainee", 0); R.Mettre("opacite", 100); R.Mettre("activite", 60); R.Mettre("teleporte", 0);
            bonjourFait = true;
            horlogeEssai = 1000;
            var b = new Bonhomme(0);
            Rect ecran = SystemParameters.WorkArea;
            b.ancre = new Point(ecran.Left + ecran.Width / 2, ecran.Bottom);
            b.face = 1;
            for (int i = 0; i < 20; i++) b.Avancer();
            b.Demander(a);
            double duree = secondes > 0 ? secondes : 12, pas = duree / 8, t = 0, prochaine = 0.25;
            var vues = new List<Drawing>();
            var instants = new List<double>();
            double lz = zone, hz = zone * 0.64, x0 = b.ancre.X - lz / 2, y0 = b.ancre.Y - hz * 0.92;
            while (vues.Count < 8)
            {
                b.Avancer();
                t += 1.0 / 30;
                if (t >= prochaine) { vues.Add(b.Photo(x0, y0, lz, hz)); instants.Add(t); prochaine += pas; }
            }
            double k = 400 / lz;
            var planche = new DrawingVisual();
            RenderOptions.SetBitmapScalingMode(planche, BitmapScalingMode.NearestNeighbor);
            using (DrawingContext dc = planche.RenderOpen())
                for (int i = 0; i < vues.Count; i++)
                {
                    dc.PushTransform(new TranslateTransform(i % 4 * 400, i / 4 * 256));
                    dc.PushTransform(new ScaleTransform(k, k));
                    dc.DrawDrawing(vues[i]);
                    dc.Pop(); dc.Pop();
                    dc.DrawText(Dessin.Texte(instants[i].ToString("0.0", CultureInfo.InvariantCulture) + " s", 13, Brushes.White, true), new Point(i % 4 * 400 + 5, i / 4 * 256 + 3));
                }
            var image = new RenderTargetBitmap(1600, 512, 96, 96, PixelFormats.Pbgra32);
            image.Render(planche);
            var png = new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(image));
            using (FileStream f = File.Create(fichier)) png.Save(f);
        }

        void Avancer() { horlogeEssai += 1.0 / 30; Tic(null, EventArgs.Empty); }

        Drawing Photo(double x0, double y0, double l, double h)
        {
            var g = new DrawingGroup();
            RenderOptions.SetBitmapScalingMode(g, BitmapScalingMode.NearestNeighbor);
            using (DrawingContext dc = g.Open())
            {
                dc.PushClip(new RectangleGeometry(new Rect(0, 0, l, h)));
                dc.DrawRectangle(new LinearGradientBrush(Color.FromRgb(0x3A, 0x5E, 0x92), Color.FromRgb(0x1A, 0x28, 0x44), 90), null, new Rect(0, 0, l, h));
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0x12, 0x16, 0x1E)), null, new Rect(0, ancre.Y - y0, l, Math.Max(0, h - (ancre.Y - y0))));
                foreach (Decor d in Decor.Toutes)
                    if (d.Montre && d.Peindre != null)
                    {
                        dc.PushTransform(new TranslateTransform(d.Left - x0, d.Top - y0));
                        d.Peindre(dc, d.Width, d.Height);
                        dc.Pop();
                    }
                dc.PushTransform(new TranslateTransform(Left - x0, Top - y0));
                dc.PushOpacity(toile.Opacity);
                Dessiner(dc);
                dc.Pop(); dc.Pop();
                dc.Pop();
            }
            return g;
        }
    }
}
