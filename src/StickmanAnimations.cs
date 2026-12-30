// Bibliothèque d'animations du stickman.
// Une pose = 13 nombres (voir I) ; une animation = une fonction « phase 0..1 -> pose ».
// Les poses s'écrivent en texte, dans cet ordre :
//   torse tête | épaule1 coude1 épaule2 coude2 | hanche1 genou1 hanche2 genou2 | hauteur rotation décalage
// Angles en degrés, personnage tourné vers la droite : 0 = membre pendant vers le bas, 90 = vers l'avant,
// 180 = vers le haut. Un genou plié est négatif. Six nombres seulement = geste du haut du corps.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace MascotteStickman
{
    static class I
    {
        public const int X = 0, Air = 1, Rot = 2, Torse = 3, Tete = 4, Ep1 = 5, Co1 = 6, Ep2 = 7, Co2 = 8,
            Ha1 = 9, Ge1 = 10, Ha2 = 11, Ge2 = 12, N = 13;
    }

    sealed class Anim
    {
        public string Nom, Famille, Objet;
        public double Duree = 1;                 // secondes par cycle
        public int Tours = 1;                    // cycles quand elle est tirée au hasard
        public bool Haut;                        // haut du corps seulement : se superpose à ce que font les jambes
        public bool Deplace;                     // déplacement : jouée jusqu'à destination
        public double Vitesse;                   // px/s vers l'avant (négatif : à reculons)
        public string Son;                       // bruitage joué une fois, quand l'animation atteint SonA
        public double SonA;                      // en fraction du premier cycle
        public bool SurFenetre;                  // n'a de sens que perché sur une fenêtre (jambes dans le vide…)
        public string Special;                   // pas une simple suite de poses : toute une scène (tour de blocs, élytres)
        public bool Costume;                     // une démarche déguisée : sans l'accessoire (web, téléphone), ce serait un doublon
        public string[] Bruits;                  // plusieurs bruitages dans l'animation (les checks) : noms et instants
        public double[] BruitsA;
        public Func<double, double[]> Pose;
    }

    // Une animation à deux : celui qui arrive joue A, celui qui l'attend joue B, face à face et en même temps.
    sealed class Duo
    {
        public string Nom;
        public Anim A, B;                        // toutes deux nulles : ils dansent ensemble (une danse tirée au hasard)
        public double Distance;                  // écart entre eux, à taille 1
        public string DitA, DitB, FinA, FinB;    // bulles du début et de la fin
        public bool Hasard;                      // les rôles sont tirés au sort (pierre-feuille-ciseaux)
    }

    static partial class Biblio
    {
        public static readonly List<Anim> Toutes = new List<Anim>();
        public static readonly List<string> Familles = new List<string>();
        public static readonly List<Anim> Repos = new List<Anim>();
        public static readonly List<Duo> Duos = new List<Duo>();
        public static Anim Marche, Course, Reception, Heros, SeReleve, Dort, Salut, PoingHaut, Poing, PiedMoyen, PiedBas, Danse, Concentration, Apparition;
        public static Anim Appuie, Relache;
        public static Anim PoseBloc, PoseMarche, Admire, Elan, Lance, PoseDevant, Oreilles, Ramasse;
        public static Anim Clique, Pointe, Presse, Ecrit, Cherche, SautPoing, LeveLesYeux;
        public static Anim LeveBaton, TientBaton, Sursaut, Levitation, Creatif, AssisFeu, Appui, Tournoie, Rugit;
        public static double[] PoseElytres;
        public const double Bloc = 48;           // côté d'un bloc de Minecraft, à taille 1 : trois fois ses 16 pixels de texture
        public static double[] Groupe;
        public static double[] SautMonte, SautDescend;

        const string S = "0 0 10 12 -10 12 6 0 -6 0";                       // debout
        const string Cr = "22 5 -30 25 -40 25 62 -112 52 -104";             // accroupi
        const string G = "8 0 70 100 55 110 14 -15 -14 -10";                // en garde
        const string Boule = "20 20 60 80 55 85 105 -130 98 -125";          // groupé (saltos)
        const string Dos = "0 10 25 5 28 -5 15 0 12 0 0 -75";               // allongé sur le dos
        const string Ventre = "0 0 165 20 170 10 -15 0 -12 0 0 75";         // allongé sur le ventre
        const string Planche = "0 -10 62 0 64 0 0 0 2 0 0 62";              // en appui sur les mains

        static readonly int[] Ordre = { I.Torse, I.Tete, I.Ep1, I.Co1, I.Ep2, I.Co2, I.Ha1, I.Ge1, I.Ha2, I.Ge2, I.Air, I.Rot, I.X };

        // ------------------------------------------------------------ outils

        public static double[] Neutre() { return L(S); }

        public static double[] L(string texte)
        {
            var p = new double[I.N];
            p[I.Ha1] = 6; p[I.Ha2] = -6;
            string[] m = texte.Split(new[] { ' ', '|' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < m.Length; i++) p[Ordre[i]] = double.Parse(m[i], CultureInfo.InvariantCulture);
            return p;
        }

        static int Nombres(string texte) { return texte.Split(new[] { ' ', '|' }, StringSplitOptions.RemoveEmptyEntries).Length; }

        public static double[] Mix(double[] a, double[] b, double k)
        {
            var p = new double[I.N];
            for (int i = 0; i < I.N; i++) p[i] = a[i] + (b[i] - a[i]) * k;
            return p;
        }

        static double[] Echange(double[] p)
        {
            var q = (double[])p.Clone();
            q[I.Ep1] = p[I.Ep2]; q[I.Co1] = p[I.Co2]; q[I.Ep2] = p[I.Ep1]; q[I.Co2] = p[I.Co1];
            q[I.Ha1] = p[I.Ha2]; q[I.Ge1] = p[I.Ge2]; q[I.Ha2] = p[I.Ha1]; q[I.Ge2] = p[I.Ge1];
            return q;
        }

        public static Anim Trouver(string nom)
        {
            foreach (Anim a in Toutes) if (string.Equals(a.Nom, nom, StringComparison.OrdinalIgnoreCase)) return a;
            foreach (Anim a in Toutes) if (a.Nom.StartsWith(nom, StringComparison.OrdinalIgnoreCase)) return a;
            return null;
        }

        // famille null = animation interne (réception, se relever…) : ni tirée au hasard ni listée
        static Anim Ajouter(string famille, string nom, double duree, int tours, Func<double, double[]> pose)
        {
            var a = new Anim { Nom = nom, Famille = famille, Duree = duree, Tours = tours, Pose = pose };
            if (famille == null) return a;
            Toutes.Add(a);
            if (!Familles.Contains(famille)) Familles.Add(famille);
            return a;
        }

        // Va-et-vient régulier entre deux poses.
        static Anim Osc(string famille, string nom, string a, string b, double periode, int tours, string objet = null)
        {
            double[] pa = L(a), pb = L(b);
            Anim x = Ajouter(famille, nom, periode, tours, t => Mix(pa, pb, (1 - Math.Cos(2 * Math.PI * t)) / 2));
            x.Haut = Nombres(a) <= 6;
            x.Objet = objet;
            return x;
        }

        // Pose tenue, avec une légère respiration.
        static Anim Fixe(string famille, string nom, string a, int tours = 3, string objet = null)
        {
            double[] pa = L(a), pb = L(a);
            pb[I.Torse] += 2; pb[I.Tete] += 2;
            Anim x = Ajouter(famille, nom, 1.6, tours, t => Mix(pa, pb, (1 - Math.Cos(2 * Math.PI * t)) / 2));
            x.Haut = Nombres(a) <= 6;
            x.Objet = objet;
            return x;
        }

        // Suite de poses datées : "ms:pose;ms:pose;…", reliées par une courbe lisse.
        static Anim Cles(string famille, string nom, string texte, string objet = null, double vitesse = 0)
        {
            string[] morceaux = texte.Split(';');
            int n = morceaux.Length;
            var temps = new double[n];
            var cles = new double[n][];
            for (int i = 0; i < n; i++)
            {
                int deux = morceaux[i].IndexOf(':');
                temps[i] = double.Parse(morceaux[i].Substring(0, deux), CultureInfo.InvariantCulture) / 1000;
                cles[i] = L(morceaux[i].Substring(deux + 1));
            }
            return ClesP(famille, nom, temps, cles, objet, vitesse);
        }

        static Anim ClesP(string famille, string nom, double[] temps, double[][] cles, string objet = null, double vitesse = 0)
        {
            double total = temps[temps.Length - 1];
            Anim x = Ajouter(famille, nom, total, 1, t => Courbe(temps, cles, t * total));
            x.Objet = objet;
            x.Vitesse = vitesse;
            return x;
        }

        static double[] Courbe(double[] temps, double[][] cles, double t)
        {
            int n = cles.Length, i = 0;
            while (i < n - 2 && t > temps[i + 1]) i++;
            double u = Math.Max(0, Math.Min(1, (t - temps[i]) / (temps[i + 1] - temps[i])));
            double[] p0 = cles[Math.Max(i - 1, 0)], p1 = cles[i], p2 = cles[i + 1], p3 = cles[Math.Min(i + 2, n - 1)];
            var p = new double[I.N];
            for (int k = 0; k < I.N; k++)
                p[k] = 0.5 * (2 * p1[k] + (p2[k] - p0[k]) * u + (2 * p0[k] - 5 * p1[k] + 4 * p2[k] - p3[k]) * u * u
                              + (3 * p1[k] - p0[k] - 3 * p2[k] + p3[k]) * u * u * u);
            p[I.Ge1] = Math.Min(p[I.Ge1], 0);
            p[I.Ge2] = Math.Min(p[I.Ge2], 0);
            return p;
        }

        // La même animation de l'autre main (et de l'autre jambe).
        static Anim Autre(Anim a, string suffixe = " (autre main)")
        {
            Anim b = Ajouter(a.Famille, a.Nom + suffixe, a.Duree, a.Tours, t => Echange(a.Pose(t)));
            b.Haut = a.Haut; b.Objet = a.Objet; b.Vitesse = a.Vitesse; b.Deplace = a.Deplace;
            return b;
        }

        // Une main qui descend sous la ligne du sol (par-dessus un rebord) : ce sont les pieds qui restent posés.
        static Anim PiedsPoses(Anim a)
        {
            Func<double, double[]> pose = a.Pose;
            a.Pose = t =>
            {
                double[] p = pose(t);
                p[I.Air] = 0;
                Dessin.Os o = Dessin.Calculer(p, false);
                p[I.Air] = Math.Max(Math.Max(o.P1.Y, o.P2.Y), Math.Max(o.G1.Y, o.G2.Y));
                return p;
            };
            return a;
        }

        public static void Construire()
        {
            SautMonte = L("-4 -10 150 20 -160 -10 30 -50 -10 -30");
            SautDescend = L("6 5 120 40 -120 -40 20 -30 -15 -40");
            Reception = Cles(null, "Réception", "0:" + Cr + ";180:" + Cr + ";420:" + S);
            SeReleve = Cles(null, "Se relève", "0:" + Ventre + ";500:" + Ventre + ";800:" + Planche + ";1050:" + Cr + ";1350:" + S);
            Groupe = L(Boule);
            const string troisPoints = "32 -22 20 0 -105 -15 70 -120 -10 -100";
            Heros = Cles(null, "Atterrissage de héros", "0:" + troisPoints + ";650:" + troisPoints + ";1000:" + S);
            Concentration = Cles(null, "Disparaît", "0:" + S + ";250:" + Cr + ";450:" + Cr);
            Apparition = Cles(null, "Apparaît", "0:" + Cr + ";150:" + Cr + ";450:" + S);

            // mode farceur : accroupi au bord d'une fenêtre, il lève la main puis l'enfonce sur la croix, sous ses pieds
            const string vise = "70 12 62 78 -50 20 100 -150 88 -146", presse = "78 6 4 0 -50 20 100 -150 88 -146";
            Appuie = PiedsPoses(Cles(null, "Appuie sur la croix", "0:" + S + ";320:" + vise + ";760:" + vise + ";880:" + presse));
            Relache = PiedsPoses(Cles(null, "Relâche la croix", "0:" + presse + ";450:" + presse + ";650:" + vise + ";1000:" + S));

            // correcteur d'orthographe : en l'air devant le mot, il arme le bras puis le pointe du crayon
            const string pointe = "10 4 92 0 -10 12 8 0 -8 0";
            Clique = Cles(null, "Pointe le mot", "0:" + S + ";200:4 0 60 100 -10 12 6 0 -6 0;380:" + pointe + ";560:" + pointe, "crayon");
            Pointe = Fixe(null, "Corrige", pointe, 3, "crayon");
            Presse = Cles(null, "Appuie sur un bouton", "0:" + S + ";200:4 0 60 100 -10 12 6 0 -6 0;380:" + pointe + ";560:" + pointe);      // le même geste, sans crayon
            SautPoing = Cles(null, "Saute, le poing levé", "0:" + S + ";200:" + Cr + ";420:-4 -8 178 0 -20 20 10 -10 -10 -10 60;560:-4 -8 178 0 -20 20 10 -10 -10 -10 54;800:" + Cr + ";1000:" + S);      // le bloc surprise
            Bruit(SautPoing, "coup", 0.42);
            LeveLesYeux = Cles(null, "Lève les yeux", "0:" + S + ";300:-4 -24 30 20 -30 20 6 0 -6 0;900:-4 -26 30 20 -30 20 6 0 -6 0;1100:" + S);
            Cherche = Osc(null, "Cherche ses mots", "6 10 55 125 20 95 6 0 -6 0", "6 14 55 127 20 95 6 0 -6 0", 1.5, 2, "question");      // le temps que son modèle réponde
            // il écrit à l'écran du bout du doigt, sans rien tenir : le bras levé vers le texte trace de petits traits
            Ecrit = Cles(null, "Écrit du doigt", "0:8 -8 126 6 -10 12 8 0 -8 0;130:8 -11 138 16 -10 12 8 0 -8 0;260:9 -8 122 2 -10 12 8 0 -8 0;400:8 -10 134 20 -10 12 8 0 -8 0;520:8 -8 126 6 -10 12 8 0 -8 0");

            // bâton de commande : il le lève, le tient pendant que la commande s'écrit ; et ce que font les commandes
            const string leve = "-4 -10 150 10 -10 12 6 0 -6 0";
            LeveBaton = Cles(null, "Lève son bâton", "0:" + S + ";250:-2 -4 70 60 -10 12 6 0 -6 0;500:" + leve, "commande");
            TientBaton = Cles(null, "Tient son bâton levé", "0:" + leve + ";550:-6 -14 158 4 -14 14 8 -4 -8 -4;1100:" + leve, "commande");
            Appui = Fixe(null, "S'appuie sur son bâton", "6 4 40 30 -10 12 10 -6 -6 -2", 3, "commande");
            Tournoie = Ajouter(null, "Fait tournoyer son bâton", 0.5, 6, t => { double[] p = L(S); p[I.Ep1] = 360 * t; p[I.Co1] = 10; return p; });
            Tournoie.Objet = "commande";
            Sursaut = Cles(null, "Sursaute", "0:" + S + ";120:-20 -20 120 40 -120 -40 20 -30 -20 -30 14 0 -10;400:-14 -10 100 60 -100 -60 14 -20 -14 -20 0 0 -16;900:" + S);
            Levitation = Cles(null, "Lévite", "0:" + S + ";600:-6 -10 60 20 -60 -20 10 -20 -10 -30 60;1500:-10 -14 80 10 -80 -10 14 -30 -6 -40 120;2600:-8 -12 70 20 -70 -20 8 -24 -12 -34 116;3200:6 5 120 40 -120 -40 20 -30 -15 -40 30;3500:" + Cr + ";3800:" + S);
            Creatif = Cles(null, "Vole en mode créatif", "0:" + S + ";300:" + Cr + ";700:0 -10 20 10 -20 10 6 -10 -6 -14 90;1500:10 -20 60 0 -40 10 10 -20 -10 -30 120 20;2400:-10 -20 -40 10 60 0 10 -30 -10 -20 100 -20;3200:0 -10 20 10 -20 10 6 -10 -6 -14 80;3700:" + Cr + ";4000:" + S);
            Rugit = Cles(null, "Rugit", "0:" + S + ";250:-14 -30 150 30 -150 -30 20 -20 -20 -20;700:-18 -36 158 20 -158 -20 24 -26 -24 -26;1100:10 10 60 60 -60 -60 16 -16 -16 -16;1500:" + S);
            AssisFeu = Osc(null, "Assis devant le feu", "8 4 55 50 50 55 86 -6 82 -2", "10 6 60 44 54 50 86 -6 82 -2", 1.6, 5);

            Attentes();
            Deplacements();
            Danses();
            Gestes();
            Combat();
            Acrobaties();
            Sport();
            Quotidien();
            Emotions();
            Nouveautes();
            Troisieme();
            Minecraft();
            Decors();
            Quatrieme();
            Cinquieme();
            Sixieme();
            Septieme();
            Huitieme();
            Neuvieme();
            Dixieme();
            Onzieme();
            Douzieme();
            Treizieme();
            Quatorzieme();
            Quinzieme();
            Seizieme();
            DixSeptieme();
            DixHuitieme();
            DixNeuvieme();
            Vingtieme();
            VingtEtUnieme();
            VingtDeuxieme();
            VingtTroisieme();
            VingtTroisiemeSuite();
            VingtQuatrieme();
            VingtQuatriemeAccidents();
            VingtQuatriemeSuite();
            VingtQuatriemeGags();
            VingtCinquieme();
            VingtCinquiemeContes();
            VingtCinquiemeCirque();
            VingtCinquiemeGags();
            VingtSixieme();
            VingtSixiemeFete();
            VingtSeptieme();
            VingtSeptiemeSport();
            VingtSeptiemeVie();
            VingtSeptiemeBetes();
            Tours28();
            Minecraft28();
            Variees29();
            Minecraft29();
            Tours29();
            Combinaisons();
            Sonoriser();
            ADeux();
        }

        // ------------------------------------------------------------ Minecraft
        // Deux scènes entières (le moteur s'en charge : voir Speciale) et une animation simple.

        static void Minecraft()
        {
            const string F = "Minecraft";
            CultureInfo c = CultureInfo.InvariantCulture;
            string b = " " + Bloc.ToString(c), haut1 = " " + (Bloc + 14).ToString(c), haut2 = " " + (Bloc + 10).ToString(c);
            const string monte = "-4 -10 150 20 20 30 30 -50 -10 -30", pose = "12 22 35 20 25 30 45 -75 25 -65";

            // --- les morceaux dont les scènes se servent
            // un saut sur place pendant lequel un bloc apparaît sous ses pieds : il retombe un bloc plus haut
            PoseBloc = Cles(null, "Pose un bloc", "0:" + S + ";120:" + Cr + ";300:" + monte + haut1 + ";430:" + pose + haut2 + ";560:" + Cr + b + ";700:" + S + b);
            // le même en avançant d'un bloc : les marches d'un escalier
            PoseMarche = Cles(null, "Pose une marche", "0:" + S + ";120:" + Cr + ";300:" + monte + haut1 + " 0 " + (Bloc * 0.45).ToString(c)
                + ";430:" + pose + haut2 + " 0 " + (Bloc * 0.9).ToString(c) + ";560:" + Cr + b + " 0" + b + ";700:" + S + b + " 0" + b);
            foreach (Anim a in new[] { PoseBloc, PoseMarche }) { a.Bruits = new[] { "pop" }; a.BruitsA = new[] { 0.55 }; }
            Admire = Cles(null, "Admire la vue", "0:" + S + ";250:-6 -10 25 100 -25 -100 8 0 -8 0;900:-6 12 25 100 -25 -100 8 0 -8 0;1500:-6 -10 25 100 -25 -100 8 0 -8 0;1750:" + S);
            Elan = Cles(null, "Élan", "0:" + S + ";200:" + Cr + ";380:" + Cr);
            PoseElytres = L("0 -25 -15 5 -25 5 4 0 -4 0");
            Lance = Cles(null, "Lance", "0:" + S + ";180:-10 -5 -150 -20 30 20 10 -8 -10 -4;330:14 5 100 5 -20 30 18 -14 -14 -4;520:" + S);
            PoseDevant = Cles(null, "Pose devant lui", "0:" + S + ";220:35 20 60 10 30 30 40 -70 20 -50;420:35 20 62 12 30 30 40 -70 20 -50;600:" + S);
            Oreilles = Cles(null, "Accroupi, les mains sur les oreilles", "0:25 25 150 130 -150 -130 55 -100 45 -95;400:27 28 152 132 -152 -132 57 -102 47 -97;800:25 25 150 130 -150 -130 55 -100 45 -95");
            Ramasse = Cles(null, "Ramasse l'eau", "0:" + Cr + ";250:45 25 50 10 20 30 62 -112 52 -104;450:" + Cr + ";700:" + S, "seau");

            // --- les scènes (le moteur fait le reste : décor, déplacements, chutes)
            Scene(F, "Tour de blocs", "tour", PoseBloc.Pose, 0.7, null);
            Scene(F, "Escalier de blocs", "escalier", PoseMarche.Pose, 0.7, null);
            double[] vol = L("0 -25 -15 5 -25 5 4 0 -4 0 46 90");
            Scene(F, "Vol en élytres", "elytres", t => { var p = (double[])vol.Clone(); p[I.Rot] = 90 - 25 * Math.Cos(2 * Math.PI * t); return p; }, 2, "elytres");
            Scene(F, "Seau d'eau au dernier moment", "eau", Ramasse.Pose, 0.7, "seau");
            Scene(F, "Perle de l'Ender", "perle", Lance.Pose, 0.52, null);
            Scene(F, "TNT", "tnt", Oreilles.Pose, 0.8, null);
            Scene(F, "Feu d'artifice", "fusee", PoseDevant.Pose, 0.6, null);
            Scene(F, "Portail du Nether", "portail", Concentration.Pose, 0.45, null);

            // --- les animations simples, avec les objets du jeu
            Bruit(Osc(F, "Mine avec une pioche", "-6 -5 150 40 -10 12 12 -8 -10 -4", "14 6 45 5 -10 12 16 -12 -12 -4", 0.5, 8, "pioche"), "coup", 0.45);
            Bruit(Osc(F, "Tape un arbre à mains nues", "4 0 40 100 60 90 12 -8 -10 -4", "10 0 85 5 40 110 16 -12 -12 -4", 0.36, 10, "arbre"), "coup", 0.4);
            const string forge1 = "12 8 70 40 60 50 12 -8 -10 -4", forge2 = "12 10 55 30 75 60 12 -8 -10 -4";
            Cles(F, "Fabrique une épée sur l'établi", "0:" + S + ";300:" + forge1 + ";500:" + forge2 + ";700:" + forge1 + ";900:" + forge2 + ";1100:" + forge1
                + ";1500:0 -10 100 20 -10 12 8 0 -8 0;2400:-4 -14 150 10 -10 12 8 0 -8 0;2800:" + S, "craft");
            Fixe(F, "Dort dans un lit", "0 10 25 5 28 -5 15 0 12 0 18 -75", 4, "lit");
            Osc(F, "Croque une pomme dorée", "0 8 60 125 -8 12", "0 14 70 140 -8 12", 0.5, 6, "pomme");
            Osc(F, "Boit une potion", "-6 -18 70 135 -8 12", "-10 -28 78 142 -8 12", 0.9, 3, "potion");
            Bruit(Cles(F, "Combo à l'épée en diamant", "0:" + G + ";150:-10 -5 160 30 55 110 14 -15 -14 -10;300:22 5 40 0 50 115 24 -22 -22 -6 0 0 8;450:" + G
                + ";600:8 0 -120 -20 55 110 14 -15 -14 -10;780:16 0 95 0 50 115 22 -20 -20 -6 0 0 6;950:" + G
                + ";1100:-12 -8 170 10 60 100 30 -50 -10 -30 20;1300:26 8 50 0 50 115 40 -70 20 -60;1550:" + G, "epeediamant"), "swish", 0.15);
            // il rebondit de plus en plus haut sur un bloc de slime, et finit par un salto
            Cles(F, "Trampoline de slime", "0:" + S + b + ";150:" + Cr + b + ";400:" + monte + " 78;650:" + Cr + b + ";900:" + monte + " 110;1150:" + Cr + b
                + ";1400:" + Boule + " 150 180;1650:" + monte + " 120 360;1900:" + Cr + b + " 360;2150:" + S + b + " 360", "slime");

            // --- en voiture : assis dans un wagonnet ou un bateau, qui cachent ses jambes
            double[] assis = L("-4 0 55 30 45 40 80 -85 74 -80 14");
            Anim wagon = Ajouter(F, "Roule en wagonnet", 0.5, 1, t =>
            {
                var p = (double[])assis.Clone();
                p[I.Air] = 14 + 1.5 * Math.Sin(4 * Math.PI * t);
                p[I.Ep1] = 150 + 12 * Math.Sin(2 * Math.PI * t); p[I.Co1] = 15;
                return p;
            });
            wagon.Deplace = true; wagon.Vitesse = 320; wagon.Objet = "wagon";
            Anim bateau = Ajouter(F, "Rame en bateau", 1.0, 1, t =>
            {
                double w = Math.Sin(2 * Math.PI * t);
                var p = (double[])assis.Clone();
                p[I.Air] = 12 + 1.5 * w; p[I.Torse] = -4 + 14 * w;
                p[I.Ep1] = 60 + 35 * w; p[I.Co1] = 30 - 20 * w; p[I.Ep2] = 50 + 35 * w; p[I.Co2] = 40 - 20 * w;
                return p;
            });
            bateau.Deplace = true; bateau.Vitesse = 130; bateau.Objet = "bateau";
            Anim torche = Pas("Explore à la torche", 16, 26, 12, 10, 2, 0, 40, 1.3);
            Func<double, double[]> marche = torche.Pose;
            torche.Pose = t => { var p = marche(t); p[I.Ep1] = 78; p[I.Co1] = 22; p[I.Tete] = 8 * Math.Sin(2 * Math.PI * t); return p; };
            torche.Famille = F; torche.Objet = "torche";
        }

        static Anim Scene(string famille, string nom, string special, Func<double, double[]> pose, double duree, string objet)
        {
            Anim a = Ajouter(famille, nom, duree, 1, pose);      // la pose ne sert qu'aux planches de contrôle
            a.Special = special;
            a.Objet = objet;
            return a;
        }

        // ------------------------------------------------------------ commandes, décor, objets du jeu

        static void Decors()
        {
            // --- le bâton de commande : réservé au stickman jaune, comme dans la série (le moteur vérifie)
            const string K = "Commandes";
            foreach (string[] c in new[]
            {
                new[] { "/tp : se téléporte", "tp" }, new[] { "/tp @a : appelle toute la bande", "tpa" }, new[] { "/setblock : pose un bloc", "setblock" },
                new[] { "/give : une épée en diamant", "give" }, new[] { "/summon : la foudre", "foudre" }, new[] { "/summon : un feu d'artifice", "feu" },
                new[] { "/summon : une TNT", "tnt" }, new[] { "/effect : lévitation", "levitation" }, new[] { "/effect : vitesse", "vitesse" },
                new[] { "/weather : la pluie", "pluie" }, new[] { "/time : la nuit", "nuit" }, new[] { "/gamemode : vole en créatif", "creatif" },
                new[] { "/particle : des cœurs", "coeurs" }, new[] { "/say : salue tout le monde", "dire" }, new[] { "/fill : fait apparaître la maison", "maison" },
            })
                Scene(K, c[0], "cmd:" + c[1], TientBaton.Pose, 1.1, "commande");
            Scene(K, "S'appuie sur son bâton", "cmd:appui", Appui.Pose, 1.6, "commande");
            Scene(K, "Fait tournoyer son bâton", "cmd:tournoie", Tournoie.Pose, 0.5, "commande");

            // --- le décor : la maison, le feu de camp, le jardin
            const string D = "Décor";
            Scene(D, "Rentre à la maison", "maison", Concentration.Pose, 0.45, null);
            Scene(D, "Fait la sieste à la maison", "sieste", Concentration.Pose, 0.45, null);
            Scene(D, "Bâtit la maison de ses mains", "batir", PoseDevant.Pose, 0.6, null);
            Scene(D, "Feu de camp", "camp", AssisFeu.Pose, 1.6, null);
            Scene(D, "Plante des fleurs", "jardin", PoseDevant.Pose, 0.6, null);
            Scene(D, "Fait griller un poulet", "grillade", AssisFeu.Pose, 1.6, null);
            Scene(D, "Bâtit un golem de neige", "golem", PoseDevant.Pose, 0.6, null);
            Scene(D, "Fait pousser un arbre", "arbre", PoseDevant.Pose, 0.6, null);
            // paysages de blocs : ils se bâtissent près de lui et restent quelques minutes (réglage « paysages »)
            Scene(D, "Paysage : colline fleurie", "paysage:colline", PoseDevant.Pose, 0.6, null);
            Scene(D, "Paysage : mine de diamants", "paysage:mine", PoseDevant.Pose, 0.6, null);
            Scene(D, "Paysage : ferme", "paysage:ferme", PoseDevant.Pose, 0.6, null);
            Scene(D, "Paysage : portail en ruine", "paysage:ruines", PoseDevant.Pose, 0.6, null);
            Scene(D, "Paysage : mare", "paysage:mare", PoseDevant.Pose, 0.6, null);

            // --- les tours spéciaux, chacun avec sa case dans l'onglet « Spécial » des paramètres
            const string X = "Spécial";
            Scene(X, "Devient géant", "x:geant", Rugit.Pose, 1.5, null);
            Scene(X, "Devient minuscule", "x:mini", Sursaut.Pose, 0.9, null);
            Scene(X, "Dessine sur l'écran", "x:dessin", Pointe.Pose, 1.6, "crayon");
            Scene(X, "Ouvre YouTube sur la chaîne d'Alan Becker", "x:youtube", Admire.Pose, 1.75, null);
            Scene(X, "Attrape le curseur au lasso", "x:curseur", Lance.Pose, 0.52, null);
            Scene(X, "Secoue sa fenêtre", "x:secousse", Admire.Pose, 1.75, null);
            Scene(X, "Se dédouble", "x:clones", Danse.Pose, 0.9, null);
            Scene(X, "Passe en arc-en-ciel", "x:arc", Danse.Pose, 0.9, null);
            Scene(X, "Devient presque invisible", "x:invisible", Concentration.Pose, 0.45, null);
            Scene(X, "Apesanteur", "x:apesanteur", Levitation.Pose, 3.8, null);
            Scene(X, "Prend feu (pour rire)", "x:feu", Sursaut.Pose, 0.9, null);
            Scene(X, "Écrit un message à l'écran", "x:parole", Ecrit.Pose, 1.6, null);
            Scene(X, "Bloc surprise", "x:surprise", SautPoing.Pose, 1.0, null);
            Scene(X, "Mode néon", "x:neon", Danse.Pose, 0.9, null);
            Scene(X, "Rembobine le temps", "x:rembobine", Concentration.Pose, 0.45, null);
            Scene(X, "Électrique", "x:eclair", Sursaut.Pose, 0.9, null);
            Scene(X, "Programme ses mouvements", "x:code", Ecrit.Pose, 0.52, null);
            Scene(X, "Dans le noir", "x:tenebres", Sursaut.Pose, 0.9, null);
            Scene(X, "Rangée de dominos", "x:dominos", PoseDevant.Pose, 0.6, null);

            // --- objets du jeu tenus en main (« item: » tel quel, « outil: » aligné sur l'avant-bras)
            const string F = "Minecraft";
            const string mange1 = "0 8 60 125 -8 12", mange2 = "0 14 70 140 -8 12";
            Osc(F, "Mange un steak", mange1, mange2, 0.5, 6, "item:cooked_beef");
            Osc(F, "Grignote un cookie", mange1, mange2, 0.35, 8, "item:cookie");
            Osc(F, "Mange du pain", mange1, mange2, 0.55, 5, "item:bread");
            Osc(F, "Croque une carotte dorée", mange1, mange2, 0.45, 6, "item:golden_carrot");
            Osc(F, "Boit un seau de lait", "-6 -18 70 135 -8 12", "-10 -28 78 142 -8 12", 0.9, 3, "item:milk_bucket");
            Osc(F, "Regarde sa boussole", "6 18 60 105 -8 12", "6 22 62 110 -8 12", 1.2, 3, "item:compass_16");
            Osc(F, "Regarde l'heure", "6 18 60 105 -8 12", "4 14 64 100 -8 12", 1.0, 3, "item:clock_00");
            Osc(F, "Observe à la longue-vue", "4 -10 100 120 -8 12", "6 -6 102 124 -8 12", 1.4, 3, "item:spyglass");
            Osc(F, "Lit une carte", "8 20 55 95 50 100", "8 24 57 98 52 97", 1.3, 3, "item:filled_map");
            Osc(F, "Lit un livre enchanté", "8 20 55 95 50 100", "8 24 57 98 52 97", 1.5, 3, "item:enchanted_book");
            Osc(F, "Brandit un totem", "-4 -12 160 10 -8 12", "-6 -16 166 4 -8 12", 0.6, 5, "item:totem_of_undying");
            Osc(F, "Admire un diamant", "0 -8 110 60 -8 12", "0 -12 118 66 -8 12", 0.8, 4, "item:diamond");
            Osc(F, "Compte ses émeraudes", "6 16 60 110 50 120", "6 18 62 114 54 112", 0.5, 6, "item:emerald");
            Osc(F, "Sonne la cloche", "0 -4 100 40 -8 12", "0 -4 100 80 -8 12", 0.4, 6, "item:bell").Son = "note";
            Osc(F, "Souffle dans une corne", "-4 -10 105 150 -8 12", "-6 -14 107 152 -8 12", 1.0, 3, "item:goat_horn").Son = "note";
            Cles(F, "Lance une boule de neige", "0:" + S + ";180:-10 -5 -150 -20 30 20 10 -8 -10 -4;330:14 5 100 5 -20 30 18 -14 -14 -4;520:" + S, "item:snowball");
            Bruit(Osc(F, "Coupe du bois à la hache", "-6 -5 150 40 -10 12 12 -8 -10 -4", "14 6 45 5 -10 12 16 -12 -12 -4", 0.6, 7, "outil:diamond_axe"), "coup", 0.45);
            Bruit(Osc(F, "Creuse à la pelle", "20 14 70 30 40 60 20 -24 -14 -10", "34 22 40 20 20 50 28 -36 -14 -16", 0.7, 6, "outil:diamond_shovel"), "coup", 0.45);
            Osc(F, "Bêche son jardin", "16 10 110 20 60 60 16 -16 -14 -8", "30 18 50 10 30 50 24 -28 -14 -12", 0.8, 6, "outil:diamond_hoe");
            Bruit(Cles(F, "Lance le trident", "0:" + G + ";220:-12 -6 -160 -10 60 100 14 -15 -14 -10;380:18 4 100 0 50 115 24 -22 -22 -6 0 0 8;620:" + G, "outil:trident"), "swish", 0.5);
            Anim lanterne = Pas("Avance à la lanterne", 16, 26, 12, 10, 2, 0, 40, 1.3);
            Func<double, double[]> marche = lanterne.Pose;
            lanterne.Pose = t => { double[] p = marche(t); p[I.Ep1] = 70; p[I.Co1] = 20; return p; };
            lanterne.Famille = F; lanterne.Objet = "item:lantern";
        }

        // ------------------------------------------------------------ septième fournée

        static void Septieme()
        {
            // --- déplacements
            Pas("Marche de mannequin", 30, 36, 10, 10, -6, 0, 75, 0.85);
            Pas("Démarche de cow-boy", 20, 30, 6, 40, -8, 0, 50, 1.1);
            Pas("Pas de géant, lents", 50, 40, 30, 10, 4, 0, 90, 1.4);
            Pas("Trotte en sifflotant", 26, 46, 30, 20, -4, 3, 95, 0.7);
            Pas("Marche sur des œufs", 10, 30, 8, 40, 6, 0, 28, 1.0);
            Pas("Fonce tête baissée", 48, 96, 20, 100, 34, 5, 280, 0.38);
            Pas("Marche au pas cadencé", 36, 6, 40, 0, -2, 0, 85, 0.7);
            Pas("Flâne les mains dans le dos", 18, 28, 0, 0, -6, 0, 38, 1.3);

            // --- gestes
            Osc("Gestes", "Soulève un chapeau invisible", "0 6 150 130 -8 12", "4 14 120 110 -8 12", 0.9, 3);
            Osc("Gestes", "Mime une vitre", "0 0 100 30 -100 -30", "0 0 80 50 -80 -50", 0.7, 5);
            Osc("Gestes", "Tape des mains au-dessus de la tête", "0 -8 165 30 -165 -30", "0 -8 172 4 -172 -4", 0.35, 10);
            Osc("Gestes", "Se frotte le ventre", "-4 0 30 110 -8 12", "-4 0 40 100 -8 12", 0.5, 6);
            Osc("Gestes", "Tend l'oreille", "10 -14 130 150 -8 12", "14 -18 132 152 -8 12", 1.2, 3);
            Osc("Gestes", "Envoie un bisou des deux mains", "0 0 100 150 -100 -150", "0 -8 110 40 -110 -40", 0.8, 4, "coeur");
            Osc("Gestes", "Salue comme une reine", "0 0 120 110 -8 12", "0 0 126 100 -8 12", 0.5, 6);
            Osc("Gestes", "Mouline d'un seul bras", "0 0 0 10 -8 12", "0 0 180 10 -8 12", 0.5, 6);
            Osc("Gestes", "Fait le signe de la paix", "0 -4 140 30 -8 12", "0 -6 146 36 -8 12", 0.7, 4);
            Osc("Gestes", "Fait craquer ses doigts", "6 6 70 60 62 68", "6 8 62 76 54 84", 0.6, 4);
            Osc("Gestes", "Lance une pièce", "0 -10 95 70 -8 12", "0 -16 120 30 -8 12", 0.7, 4);
            Osc("Gestes", "Porte un toast", "-2 -6 110 30 -8 12", "-4 -10 130 20 -8 12", 0.9, 3);

            // --- combat
            Cles("Combat", "Coup de pied retourné", "0:" + G + ";200:-10 0 60 100 50 110 20 -30 -10 -10 0 60;380:-20 -10 80 60 60 100 -100 -5 10 -20 6 170;560:-10 0 70 90 55 105 -40 -30 12 -16 0 300;760:" + G + " 0 360");
            Cles("Combat", "Direct en reculant", "0:" + G + ";160:14 0 92 0 50 115 20 -20 -24 -8 0 0 -6;320:" + G + " 0 0 -12;520:" + G);
            Cles("Combat", "Coup de marteau des deux poings", "0:" + G + ";220:-12 -10 170 20 165 25 12 -10 -12 -8 6;400:30 14 50 10 46 14 30 -44 -14 -20;620:30 14 50 10 46 14 30 -44 -14 -20;850:" + G);
            Osc("Combat", "Garde haute, pas chassés", "6 0 90 120 80 125 20 -24 -18 -14 0 0 8", "6 0 90 120 80 125 14 -16 -24 -22 0 0 -8", 0.5, 8);
            Cles("Combat", "Esquive en pivotant", "0:" + G + ";180:-30 -14 60 90 50 100 30 -40 -20 -10 0 0 -10;380:20 10 60 90 50 100 10 -10 -30 -40 0 0 6;560:" + G);
            Cles("Combat", "Prise et projection", "0:" + G + ";250:30 10 80 20 70 30 30 -40 -14 -14;500:-20 -10 150 60 140 70 20 -30 -10 -10;700:50 20 30 20 20 30 50 -80 -10 -20;1000:" + G);
            Osc("Combat", "Rafale de directs", "14 0 92 0 55 115 20 -20 -20 -8 0 0 4", "14 0 55 115 92 0 20 -20 -20 -8 0 0 4", 0.16, 18);

            // --- acrobaties
            Cles("Acrobaties", "Roue sur un bras", "0:" + S + ";250:60 0 150 0 -40 20 60 -10 -30 0 0 60;500:0 0 180 0 -60 10 50 0 -50 0 0 180;750:-40 0 150 0 -40 20 30 0 -60 -10 0 300;1000:" + S + " 0 360");
            Cles("Acrobaties", "Grand écart sauté", "0:" + S + ";200:" + Cr + ";450:0 -10 150 0 -150 0 88 0 -88 0 58;650:0 -10 150 0 -150 0 80 0 -80 0 44;850:" + Cr + ";1050:" + S);
            Cles("Acrobaties", "Saut de chat", "0:" + S + ";180:" + Cr + ";360:-4 -8 60 20 -60 -20 80 -100 -10 -20 34;520:-4 -8 -60 -20 60 20 -10 -20 80 -100 40;700:" + Cr + ";880:" + S);
            Osc("Acrobaties", "Pompes en équilibre", "0 0 180 0 176 0 4 0 -4 0 0 180", "0 0 150 60 146 64 4 0 -4 0 0 180", 1.2, 4);
            Cles("Acrobaties", "Salto vrillé", "0:" + S + ";180:" + Cr + ";380:" + Boule + " 62 150;560:0 0 170 0 -170 0 4 0 -4 0 70 280;740:" + Cr + " 8 360;940:" + S + " 0 360");
            Cles("Acrobaties", "Chandelle", "0:" + S + ";400:" + Dos + ";800:0 0 -60 -30 -64 -30 10 0 6 0 0 -170;1600:0 0 -60 -30 -64 -30 6 0 10 0 0 -176;2000:" + Dos + ";2500:" + Cr + ";2800:" + S);

            // --- sport
            Osc("Sport", "Dribble du pied", "6 8 20 30 -30 20 40 -50 -10 -10", "6 8 -30 20 20 30 -10 -10 40 -50", 0.4, 10, "ballonpied");
            Cles("Sport", "Lancer de poids", "0:" + S + ";350:-20 -10 70 150 -60 -20 20 -40 -20 -10;600:24 4 130 10 -30 20 30 -20 -30 -10 0 0 8;900:" + S);
            Cles("Sport", "Saut en longueur sur place", "0:" + S + ";300:30 10 -60 -10 -70 -10 60 -100 50 -92;520:-10 -10 150 10 140 15 60 -20 50 -16 40;720:20 10 80 10 70 15 90 -60 80 -56 20;900:" + Cr + ";1150:" + S);
            Osc("Sport", "Crawl à sec", "60 30 170 0 20 0 14 0 -6 0", "60 30 20 0 170 0 -6 0 14 0", 0.7, 8);
            Osc("Sport", "Brasse à sec", "50 24 160 0 156 0 10 -10 -10 -10", "50 24 60 100 56 104 40 -70 30 -64", 1.0, 6);
            Osc("Sport", "Grimpe à un mur invisible", "0 -16 170 20 60 90 80 -100 0 -5 10", "0 -16 60 90 170 20 0 -5 80 -100 10", 0.7, 8);
            Cles("Sport", "Penalty", "0:" + S + ";250:-14 0 60 20 -80 -20 -50 -60 10 -10;420:10 0 -40 -10 90 10 80 -5 -10 -12;640:6 0 -20 0 60 10 40 -20 -8 -8;900:" + S, "ballontir");
            Osc("Sport", "Moulinets de hanches", "8 0 20 100 -20 -100 14 -6 -2 0 0 0 6", "-8 0 20 100 -20 -100 2 0 -14 -6 0 0 -6", 0.9, 6);

            // --- quotidien
            Osc("Quotidien", "Cherche ses clés dans ses poches", "6 14 10 60 -10 12 6 0 -6 0", "6 16 -10 12 14 64 6 0 -6 0", 0.7, 5, "question");
            Osc("Quotidien", "Tape un texto", "6 22 55 115 50 120 6 0 -6 0", "6 24 57 112 52 117 6 0 -6 0", 0.18, 16, "telephone");
            Osc("Quotidien", "Peint un mur au rouleau", "0 -8 160 10 -10 12 8 0 -8 0", "0 0 100 10 -10 12 8 -6 -8 -4", 0.9, 5);
            Osc("Quotidien", "Visse une ampoule", "-4 -24 170 30 -10 12 6 0 -6 0", "-4 -24 170 60 -10 12 6 0 -6 0", 0.35, 8);
            Osc("Quotidien", "Essuie une vitre", "0 -4 130 30 -10 12 8 0 -8 0", "0 -4 100 60 -10 12 8 0 -8 0", 0.4, 8);
            Osc("Quotidien", "Noue sa cravate", "4 20 50 130 46 134 6 0 -6 0", "4 22 54 126 42 138 6 0 -6 0", 0.5, 6);
            Osc("Quotidien", "Porte un plateau", "-4 0 80 90 -10 12 8 -4 -8 -2", "-4 2 82 88 -10 12 10 -8 -6 0", 1.0, 4);
            Cles("Quotidien", "Ramasse quelque chose par terre", "0:" + S + ";350:70 30 30 0 -20 20 30 -30 -10 -10;650:70 30 24 0 -20 20 30 -30 -10 -10;1000:0 10 60 110 -10 12 6 0 -6 0;1500:" + S);

            // --- émotions
            Osc("Émotions", "Bombe le torse", "-12 -14 -30 -100 -35 -105 8 0 -8 0", "-16 -18 -36 -96 -41 -101 8 0 -8 0", 1.2, 3);
            Osc("Émotions", "Sautille d'excitation", "0 -6 60 100 -60 -100 8 -12 -8 -12 10", "0 -8 70 110 -70 -110 6 0 -6 0", 0.26, 12);
            Cles("Émotions", "S'incline, vaincu", "0:" + S + ";500:30 30 10 10 -10 10 40 -70 30 -64;1500:34 36 10 10 -10 10 44 -76 34 -70;2000:" + S);
            Osc("Émotions", "Panique, court sur place", "10 -10 150 30 -150 -30 60 -80 -10 -40 4", "10 -10 150 30 -150 -30 -10 -40 60 -80 4", 0.18, 16, "exclam");
            Cles("Émotions", "Saute de surprise et retombe assis", "0:" + S + ";140:-10 -20 140 20 -140 -20 20 -30 -20 -30 30;420:-10 0 30 20 -30 20 86 -10 80 -6;1300:-12 0 34 16 -34 16 86 -10 80 -6;1700:" + Cr + ";2000:" + S, "exclam");
            Osc("Émotions", "Jubile en silence", "0 -10 60 130 -60 -130 8 -6 -8 -6", "0 -14 70 140 -70 -140 10 -12 -10 -12", 0.3, 8);
        }

        // ------------------------------------------------------------ huitième fournée

        static void Huitieme()
        {
            // --- déplacements
            Pas("Marche de pingouin", 8, 6, 4, 0, 0, 0, 22, 0.45);
            Pas("Course de dessin animé", 60, 110, 80, 60, 20, 8, 340, 0.26);
            Pas("Trottine, les bras en l'air", 24, 50, 0, 0, -4, 4, 110, 0.5, 3);
            Pas("Robot rouillé", 22, 30, 20, 60, 0, 0, 34, 1.2, 0, 0, 0, true);
            Pas("Promenade du dimanche", 20, 22, 14, 6, -4, 1, 42, 1.25);
            Pas("Marche contre le vent", 22, 30, 0, 0, 30, 0, 20, 1.3, 5);
            Pas("Traîne les pieds, épuisé", 12, 8, 4, 0, 26, 0, 18, 1.6);
            Anim roue = Ajouter("Déplacements", "Avance en faisant la roue", 1.1, 1, t =>
            {
                double[] p = L("0 0 165 0 -165 0 28 0 -28 0");
                p[I.Rot] = 360 * t;
                return p;
            });
            roue.Deplace = true; roue.Vitesse = 280; roue.Son = "swish";
            Anim glisse = Ajouter("Déplacements", "Glisse sur le ventre comme un pingouin", 1.0, 1, t =>
            {
                double w = Math.Sin(2 * Math.PI * t);
                double[] p = L("0 -24 -14 0 -20 0 -8 0 -4 0 0 82");
                p[I.Ep1] = -14 + 10 * w; p[I.Ep2] = -20 - 10 * w; p[I.Rot] = 82 + 2 * w;
                return p;
            });
            glisse.Deplace = true; glisse.Vitesse = 170; glisse.Son = "glisse";
            Anim ski = Ajouter("Déplacements", "Ski de fond", 0.9, 1, t =>
            {
                double w = Math.Sin(2 * Math.PI * t);
                double[] p = L("18 -8 0 10 0 10 0 -12 0 -12");
                p[I.Ep1] = 20 + 55 * w; p[I.Ep2] = 20 - 55 * w; p[I.Ha1] = 4 - 26 * w; p[I.Ha2] = 4 + 26 * w;
                return p;
            });
            ski.Deplace = true; ski.Vitesse = 130; ski.Objet = "planche";
            Anim joints = Ajouter("Déplacements", "Sautille à pieds joints", 0.45, 1, t =>
            {
                double u = Math.Max(0, Math.Sin(2 * Math.PI * t));
                double[] p = L("6 0 -20 20 -24 20 30 -60 26 -56");
                p[I.Air] = 20 * u; p[I.Ha1] = 30 - 22 * u; p[I.Ge1] = -60 + 50 * u; p[I.Ha2] = 26 - 22 * u; p[I.Ge2] = -56 + 50 * u;
                p[I.Ep1] = -20 + 60 * u; p[I.Ep2] = -24 + 60 * u;
                return p;
            });
            joints.Deplace = true; joints.Vitesse = 80;
            Anim galop = Ajouter("Déplacements", "Galope sur un cheval invisible", 0.4, 1, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("10 -6 62 40 58 44 0 0 0 0");
                p[I.Ha1] = 28 * Math.Sin(f); p[I.Ge1] = -30 - 30 * Math.Max(0, Math.Cos(f));
                p[I.Ha2] = 28 * Math.Sin(f - 0.9); p[I.Ge2] = -30 - 30 * Math.Max(0, Math.Cos(f - 0.9));
                p[I.Air] = 9 * Math.Abs(Math.Sin(f)); p[I.Torse] = 10 + 4 * Math.Sin(f);
                return p;
            });
            galop.Deplace = true; galop.Vitesse = 210;
            Anim crabe = Ajouter("Déplacements", "Marche du crabe", 0.8, 1, t =>
            {
                double w = Math.Sin(2 * Math.PI * t);
                double[] p = L("-60 34 -10 0 -18 0 100 -100 92 -96");
                p[I.Ep1] = -10 + 12 * w; p[I.Ep2] = -18 - 12 * w; p[I.Ha1] = 100 - 10 * w; p[I.Ha2] = 92 + 10 * w;
                return p;
            });
            crabe.Deplace = true; crabe.Vitesse = 45;

            // --- gestes
            Osc("Gestes", "Chasse une mouche", "0 -6 150 20 -8 12", "0 0 70 40 -8 12", 0.25, 8);
            Osc("Gestes", "Se bouche le nez", "0 6 100 150 70 20", "0 8 102 148 100 40", 0.5, 5);
            Osc("Gestes", "Salue derrière lui", "-4 -6 -150 -20 -8 12", "-4 -6 -150 20 -8 12", 0.35, 6);
            Anim moulins = Ajouter("Gestes", "Moulinets inversés", 0.8, 5, t => { double[] p = L(S); p[I.Ep1] = 360 * t; p[I.Co1] = 6; p[I.Ep2] = -360 * t; p[I.Co2] = -6; return p; });
            moulins.Haut = true;
            Osc("Gestes", "Pistolets des doigts", "-4 -4 95 10 85 14", "-8 -8 105 30 95 34", 0.4, 6);
            Cles("Gestes", "Lance un avion en papier", "0:" + S + ";300:-8 -6 -150 -20 -10 12 8 -4 -8 -4;480:10 0 110 0 -10 12 12 -8 -10 -4;1100:6 -8 110 10 -10 12 8 -4 -8 -4;1400:" + S);
            Osc("Gestes", "Se dépoussière l'épaule", "0 6 150 150 -8 12", "0 6 140 130 -8 12", 0.3, 6);
            Osc("Gestes", "Joue de la flûte", "0 4 80 130 60 120", "0 6 82 126 62 124", 0.4, 8, "note");
            Osc("Gestes", "Joue du violon", "-4 10 70 60 110 140", "-4 12 50 100 110 140", 0.5, 8, "note");
            Osc("Gestes", "Joue de la trompette", "-8 -10 100 140 96 144", "-10 -14 102 138 98 142", 0.3, 8, "note");
            Osc("Gestes", "Joue de l'accordéon", "0 0 60 80 40 100", "0 0 80 50 20 130", 0.8, 6, "note");
            Osc("Gestes", "Fait de grands signes", "0 -6 150 -20 -150 20", "0 -6 170 30 -170 -30", 0.35, 10);
            Osc("Gestes", "Se bouche les oreilles", "4 10 150 125 140 135", "6 14 152 127 142 137", 0.8, 4);
            Osc("Gestes", "Motus et bouche cousue", "0 4 96 150 -8 12", "0 4 100 120 -8 12", 0.7, 3);
            Osc("Gestes", "Se tapote la tempe", "0 6 130 150 -8 12", "0 6 134 142 -8 12", 0.25, 8);

            // --- combat
            Cles("Combat", "Double coup de pied sauté", "0:" + G + ";200:" + Cr + ";380:-10 0 60 90 50 100 95 -5 20 -90 30;520:-10 0 60 90 50 100 20 -90 95 -5 34;700:" + Cr + ";900:" + G);
            Cles("Combat", "Coup de genou sauté", "0:" + G + ";180:" + Cr + ";340:-6 0 80 100 60 110 100 -120 -10 -20 26;520:" + Cr + ";700:" + G);
            Cles("Combat", "Blocage et contre", "0:" + G + ";200:-6 -4 120 70 60 110 10 -12 -18 -12 0 0 -6;420:-6 -4 120 70 60 110 10 -12 -18 -12 0 0 -6;560:16 0 55 110 92 0 22 -20 -22 -8 0 0 8;760:" + G);
            const string grue = "0 -6 150 -30 -150 30 80 -100 0 0";
            Cles("Combat", "Coup de pied de la grue", "0:" + S + ";400:" + grue + ";1200:" + grue + ";1380:-10 0 150 -30 -150 30 95 -5 0 -6 24;1560:" + grue + ";2000:" + S);
            Cles("Combat", "Coup de pied marteau", "0:" + G + ";220:-14 0 60 100 50 110 150 -5 -12 -14;380:-6 0 60 100 50 110 150 0 -14 -10;520:14 0 70 90 55 105 40 -10 -14 -12;720:" + G);
            Cles("Combat", "Frappe de la paume", "0:" + G + ";180:6 0 30 120 55 110 14 -15 -14 -10 0 0 -4;330:20 2 95 0 40 100 30 -30 -26 -4 0 0 14;560:" + G);
            Cles("Combat", "Salto arrière frappé", "0:" + G + ";180:" + Cr + ";360:-30 -10 100 20 -100 -20 110 -5 20 -60 30 -90;520:" + Boule + " 44 -220;700:" + Cr + " 0 -360;900:" + G + " 0 -360");
            Cles("Combat", "Esquive en se penchant en arrière", "0:" + G + ";250:-44 -14 -40 -20 -50 -20 30 -80 20 -76;600:-48 -16 -42 -20 -52 -20 31 -82 21 -78;900:-46 -14 -44 -20 -54 -20 30 -80 20 -76;1200:" + G);
            Cles("Combat", "Coup de pied bas puis haut", "0:" + G + ";180:-6 0 70 100 55 110 60 -5 -12 -12;330:" + G + ";500:-16 0 70 100 55 110 125 -5 -14 -16;680:" + G);
            Osc("Combat", "Garde serrée derrière ses gants", "14 10 110 150 100 156 16 -20 -14 -16", "18 14 112 152 102 158 20 -26 -10 -20", 0.4, 6);
            Cles("Combat", "Charge son poing, puis frappe", "0:" + G + ";300:-20 -6 -60 110 55 110 10 -20 -24 -10 0 0 -8;1000:-24 -8 -70 116 55 110 12 -24 -26 -12 0 0 -10;1150:26 4 92 0 40 100 34 -30 -30 -4 0 0 18;1500:26 4 92 0 40 100 34 -30 -30 -4 0 0 18;1800:" + G);

            // --- acrobaties
            Cles("Acrobaties", "Roue puis salto", "0:" + S + ";250:60 0 150 0 -40 20 60 -10 -30 0 0 60;500:0 0 180 0 -180 0 40 0 -40 0 0 180;750:" + Cr + " 0 360;950:" + Boule + " 60 540;1200:" + Cr + " 0 720;1400:" + S + " 0 720");
            Cles("Acrobaties", "Saut de biche", "0:" + S + ";180:" + Cr + ";400:-6 -10 120 10 -120 -10 80 -90 -70 -10 44;600:" + Cr + ";800:" + S);
            const string poirier = "0 0 180 0 176 0 4 0 -4 0 0 180", ecarte = "0 0 180 0 176 0 70 0 -70 0 0 180";
            Cles("Acrobaties", "Poirier, grand écart", "0:" + S + ";350:" + Cr + ";700:" + poirier + ";1100:" + ecarte + ";1700:" + ecarte + ";2000:" + poirier + ";2300:" + Cr + " 0 360;2600:" + S + " 0 360");
            const string fesses = "-10 0 30 20 -30 20 86 -10 80 -6";
            Cles("Acrobaties", "Rebondit sur les fesses", "0:" + S + ";200:" + Cr + ";420:" + fesses + " 30;600:" + fesses + ";760:-10 0 60 20 -60 -20 86 -10 80 -6 22;920:" + fesses + ";1200:" + Cr + ";1450:" + S);
            Cles("Acrobaties", "Salto raté, atterrit sur le dos", "0:" + S + ";200:" + Cr + ";420:" + Boule + " 50 150;600:" + Boule + " 24 240;760:0 10 25 5 28 -5 15 0 12 0 0 285;1700:0 10 25 5 28 -5 15 0 12 0 0 285;2100:" + Cr + " 0 360;2400:" + S + " 0 360", "exclam");
            Cles("Acrobaties", "Deux roues enchaînées", "0:" + S + ";200:60 0 150 0 -40 20 60 -10 -30 0 0 60;450:0 0 170 0 -170 0 50 0 -50 0 0 180;700:-40 0 150 0 -40 20 30 0 -60 -10 0 300;900:" + S + " 0 360;1100:60 0 150 0 -40 20 60 -10 -30 0 0 420;1350:0 0 170 0 -170 0 50 0 -50 0 0 540;1600:-40 0 150 0 -40 20 30 0 -60 -10 0 660;1800:" + S + " 0 720");

            // --- sport
            Osc("Sport", "Manchette de volley", "20 0 60 0 58 0 40 -60 30 -56", "10 -6 84 0 82 0 30 -40 20 -36", 0.6, 6);
            Cles("Sport", "Lancer de fléchettes", "0:" + S + ";350:-4 -4 120 120 -10 12 10 -6 -10 -4;500:6 0 100 10 -10 12 14 -8 -12 -4;800:6 0 100 10 -10 12 14 -8 -12 -4;1100:" + S);
            Cles("Sport", "Revers de tennis", "0:" + S + ";250:-10 0 -40 20 -10 12 16 -16 -14 -10;450:14 0 110 0 -30 20 22 -20 -20 -8;700:" + S, "raquette");
            Osc("Sport", "Putt de golf", "30 20 22 10 -8 12 10 -10 -10 -10", "30 20 44 10 -8 12 10 -10 -10 -10", 1.0, 4, "club");
            Cles("Sport", "Lancer du disque", "0:" + S + ";350:-24 -10 -110 -10 70 60 20 -30 -16 -10;700:-28 -12 -120 -10 74 64 24 -36 -18 -12;900:16 0 120 0 -40 30 24 -18 -24 -8 0 0 8;1300:" + S);
            Cles("Sport", "Plongeon de gardien", "0:" + S + ";200:" + Cr + ";450:20 -10 170 0 160 0 10 0 -10 -10 40 70;700:" + Ventre + ";1300:" + Ventre + ";1600:" + Planche + ";1850:" + Cr + ";2100:" + S);
            Osc("Sport", "Lutte à la corde","-20 0 80 20 70 30 30 -30 -20 -10", "-36 -6 60 90 50 100 40 -50 -24 -6", 0.8, 5);
            Cles("Sport", "Escrime : fente", "0:" + G + ";200:6 0 60 110 -60 -30 10 -20 -20 -10;380:16 0 92 0 -100 -10 60 -50 -40 -4 0 0 16;620:16 0 92 0 -100 -10 60 -50 -40 -4 0 0 16;860:" + G, "epee");
            Cles("Sport", "Smash de badminton", "0:" + S + ";250:-14 -14 -150 -30 60 40 10 -10 -14 -10;420:-10 -12 170 0 40 30 20 -30 -10 -30 30;560:16 6 60 0 -20 20 20 -30 -10 -30 20;760:" + Cr + ";960:" + S, "raquette");
            Osc("Sport", "Rotations du buste", "22 6 -35 105 -45 112 8 0 -8 0", "-20 -6 -35 105 -45 112 8 0 -8 0", 1.0, 5);
            Cles("Sport", "Saut de haies", "0:" + S + ";160:" + Cr + ";340:20 0 100 0 -60 -40 95 -5 -70 -90 30;520:" + Cr + ";700:" + S);
            Cles("Sport", "Pétanque : pointe", "0:" + S + ";500:20 10 -60 0 -10 12 30 -40 -20 -20;780:6 0 100 0 -10 12 16 -10 -14 -8;1100:6 0 100 0 -10 12 16 -10 -14 -8;1300:" + S, "ballonroule");
            Osc("Sport", "Kayak", "-4 0 100 20 30 60 86 -10 80 -6", "-4 0 30 60 100 20 86 -10 80 -6", 0.8, 6, "baton2");

            // --- quotidien
            Cles("Quotidien", "Fait sauter une crêpe", "0:" + S + ";300:0 6 70 20 -10 12 8 -6 -8 -4;500:-4 -10 110 10 -10 12 6 0 -6 0;900:0 4 70 20 -10 12 8 -6 -8 -4;1200:" + S);
            Osc("Quotidien", "Scie une planche", "24 14 60 20 30 40 20 -24 -14 -10", "30 16 30 60 30 40 24 -30 -12 -12", 0.4, 10);
            Osc("Quotidien", "Tond la pelouse", "16 4 50 10 46 14 24 -10 -20 -20", "16 4 50 10 46 14 -20 -20 24 -10", 0.8, 6);
            Cles("Quotidien", "Souffle ses bougies", "0:" + S + ";400:-8 -10 20 20 -20 20 8 0 -8 0;700:20 20 -20 -10 -24 -10 10 -6 -8 -4;1300:20 20 -20 -10 -24 -10 10 -6 -8 -4;1600:" + S);
            Osc("Quotidien", "Enfile un pull", "0 0 170 30 -170 -30 6 0 -6 0", "6 20 150 100 -150 -100 6 0 -6 0", 0.7, 4);
            Osc("Quotidien", "Enfile une chaussure à cloche-pied", "30 20 40 30 30 40 80 -120 0 -6", "34 24 44 26 34 36 86 -126 0 -10 4", 0.6, 4);
            Osc("Quotidien", "Gonfle un pneu", "30 20 30 0 26 4 20 -30 -10 -20", "44 26 30 40 26 44 30 -50 -6 -30", 0.5, 8);
            Cles("Quotidien", "Tire sur un démarreur", "0:" + S + ";300:30 14 50 0 -10 12 20 -30 -10 -16;460:-6 -4 -50 100 -10 12 10 -8 -12 -8;700:30 14 50 0 -10 12 20 -30 -10 -16;860:-6 -4 -50 100 -10 12 10 -8 -12 -8;1100:" + S);
            Osc("Quotidien", "Secoue un shaker", "-4 -4 130 100 110 120", "-4 -4 100 130 80 150", 0.18, 16);
            Osc("Quotidien", "Étend le linge", "0 -10 160 20 150 30 6 0 -6 0", "10 10 60 30 50 40 10 -10 -6 -6", 1.0, 4);
            Cles("Quotidien", "Pique du nez debout", "0:" + S + ";800:6 20 10 12 -10 12 6 0 -6 0;1400:14 40 10 12 -10 12 8 -6 -6 -4;1500:-4 -10 30 30 -30 20 6 0 -6 0;1900:" + S + ";2600:6 22 10 12 -10 12 6 0 -6 0;3200:16 44 10 12 -10 12 8 -8 -6 -4;3300:-4 -10 30 30 -30 20 6 0 -6 0;3700:" + S, "zzz");
            Osc("Quotidien", "Cherche du réseau", "-4 -14 165 10 -8 12", "-4 -14 150 30 -8 12", 0.9, 4, "telephone");
            Osc("Quotidien", "Se mouche", "6 14 80 140 70 150", "10 20 82 142 72 152", 0.5, 4);
            Cles("Quotidien", "S'admire dans un miroir", "0:" + S + ";400:-4 -6 150 140 -10 12 6 0 -6 0;900:-6 -8 -35 105 -45 112 8 0 -8 0;1500:-8 -10 100 30 80 40 8 0 -8 0;2000:" + S);
            Osc("Quotidien", "Pousse un meuble lourd", "34 10 80 0 76 4 40 -30 -30 -10", "38 12 84 0 80 4 -30 -10 40 -30", 0.9, 5);

            // --- émotions
            Cles("Émotions", "S'évanouit", "0:" + S + ";300:-6 -20 150 120 -10 12 6 0 -6 0;700:-20 -30 150 120 -20 10 10 -10 -4 -10;1000:" + Dos + ";2400:" + Dos + ";2800:" + Cr + ";3100:" + S);
            Cles("Émotions", "Hurle au ciel", "0:" + S + ";300:-16 -34 -40 -30 -44 -30 14 -10 -14 -10;1300:-20 -40 -50 -36 -54 -36 16 -14 -16 -14;1700:" + S, "exclam");
            Osc("Émotions", "Se roule par terre de rire", "0 10 60 100 50 110 60 -80 20 -40 0 -78", "0 10 50 110 60 100 20 -40 60 -80 0 -72", 0.3, 10);
            Osc("Émotions", "Flotte sur un petit nuage", "-6 -14 50 120 40 126 10 -20 -10 -30 16", "-8 -16 54 124 44 130 14 -26 -6 -34 24", 1.4, 3, "coeur");
            Osc("Émotions", "Gêné, se frotte le bras", "4 18 30 100 0 10 6 0 -6 0", "4 20 26 112 0 10 6 0 -2 -8", 0.5, 5);
            Cles("Émotions", "Dégoûté, repousse des mains", "0:" + S + ";250:-16 -10 100 30 90 40 10 -6 -14 -8 0 0 -8;1000:-18 -12 104 26 94 36 10 -6 -14 -8 0 0 -10;1300:" + S);
            Cles("Émotions", "Émerveillé, les mains sur les joues", "0:" + S + ";300:-8 -16 110 140 100 150 8 0 -8 0;1400:-10 -20 112 142 102 152 8 0 -8 0;1700:" + S);
            Osc("Émotions", "Se frappe la poitrine", "-8 -8 60 130 -8 12 8 0 -8 0", "-10 -10 44 110 -8 12 8 0 -8 0", 0.3, 6);
            Cles("Émotions", "Claque des talons en sautant", "0:" + S + ";180:" + Cr + ";380:-10 -10 150 10 -150 -10 40 -60 30 -50 40;520:-10 -10 160 0 -160 0 44 -70 34 -60 44;700:" + Cr + ";900:" + S);
            Cles("Émotions", "Épuisé, s'affale par terre", "0:" + S + ";500:10 20 14 10 -6 10 20 -30 10 -24;900:-10 10 30 20 -30 20 86 -10 80 -6;2200:-6 24 34 16 -34 16 86 -10 80 -6;2700:" + Cr + ";3000:" + S);
            Osc("Émotions", "Curieux, regarde par le trou de la serrure", "50 -30 60 100 -20 20 30 -50 -10 -40", "54 -34 62 102 -20 20 32 -54 -10 -44", 1.2, 3);

            // --- danses
            Cles("Danses", "Chorégraphie de la Macarena", "0:" + S + ";300:0 0 90 0 -10 12 6 0 -6 0;600:0 0 90 0 86 0 6 0 -6 0;900:0 4 60 130 86 0 6 0 -6 0;1200:0 4 60 130 56 134 6 0 -6 0;1500:0 -4 150 140 56 134 6 0 -6 0;1800:0 -4 150 140 146 144 6 0 -6 0"
                + ";2100:6 0 -30 100 146 144 10 -10 -4 -6;2400:-6 0 -30 100 -36 106 4 -6 -10 -10;2700:6 0 -30 100 -36 106 10 -10 -4 -6 8;3000:" + S);
            Osc("Danses", "Charleston", "0 0 60 60 -60 60 40 -60 -10 -10", "0 0 -60 60 60 60 -10 -10 -40 -60", 0.4, 10);
            Osc("Danses", "Danse du cavalier", "6 0 60 40 56 44 30 -50 -20 -40 6", "6 0 66 30 62 34 20 -40 -30 -50", 0.3, 12);
            Osc("Danses", "Valse", "-4 0 90 20 -60 100 14 -10 -10 -6 0 0 10", "4 0 90 20 -60 100 -10 -6 14 -10 0 0 -10", 1.2, 4);
            Osc("Danses", "Kazatchok", "-6 0 40 110 30 120 95 -5 60 -130", "-6 0 40 110 30 120 60 -130 95 -5", 0.4, 10);
            Osc("Danses", "French cancan", "-6 0 -35 105 -45 112 105 -5 0 0", "-6 0 -35 105 -45 112 0 0 105 -5", 0.4, 10);
            Osc("Danses", "Sirtaki", "0 0 95 0 -95 0 30 -10 -10 -20 0 0 6", "0 0 95 0 -95 0 -10 -20 30 -10 0 0 -6", 0.5, 10);
            Osc("Danses", "Hula hawaïen", "6 0 80 20 60 40 10 -16 -6 -16 0 0 3", "-6 0 60 40 80 20 6 -16 -10 -16 0 0 -3", 0.8, 6);
            Osc("Danses", "Flamenco", "-8 -10 170 60 -30 100 10 -6 -8 -4", "-8 -10 150 100 -30 100 10 -6 20 -40", 0.4, 10);
            Osc("Danses", "Claquettes", "0 0 20 30 -20 30 20 -40 -6 -4", "0 0 -20 30 20 30 -6 -4 20 -40", 0.2, 16);
            Osc("Danses", "Pogo", "0 0 6 6 -6 6 4 0 -4 0", "0 -10 4 4 -4 4 4 0 -4 0 26", 0.3, 12);
            Osc("Danses", "Headbang", "-10 -30 60 100 30 110 14 -14 -14 -10", "20 50 60 100 30 110 14 -18 -14 -14", 0.3, 12);
            Osc("Danses", "Slow tout seul", "-4 6 40 120 30 130 8 -4 -8 -4 0 0 5", "4 6 40 120 30 130 8 -4 -8 -4 0 0 -5", 1.4, 4, "coeur");
            Osc("Danses", "Limbo", "-38 -10 -40 -20 -50 -20 40 -90 30 -86 0 0 -6", "-44 -12 -44 -20 -54 -20 44 -96 34 -92 0 0 6", 0.6, 8);
            Osc("Danses", "Running man", "10 0 60 80 -60 80 60 -80 -20 -5 0 0 -4", "10 0 -60 80 60 80 -20 -5 60 -80 0 0 4", 0.35, 12);
            Osc("Danses", "Haka", "-4 0 100 120 90 130 50 -90 40 -84", "4 0 40 100 30 110 56 -100 46 -94", 0.5, 8);

            // --- objets de Minecraft tenus en main
            const string F = "Minecraft";
            const string mange1 = "0 8 60 125 -8 12", mange2 = "0 14 70 140 -8 12", boit1 = "-6 -18 70 135 -8 12", boit2 = "-10 -28 78 142 -8 12";
            Osc(F, "Mange une part de pastèque", mange1, mange2, 0.45, 6, "item:melon_slice");
            Osc(F, "Mange une tarte à la citrouille", mange1, mange2, 0.55, 5, "item:pumpkin_pie");
            Osc(F, "Croque une pomme", mange1, mange2, 0.5, 6, "item:apple");
            Osc(F, "Mange un gâteau", mange1, mange2, 0.6, 5, "item:cake");
            Osc(F, "Boit une soupe de champignons", boit1, boit2, 0.9, 3, "item:mushroom_stew");
            Osc(F, "Boit une bouteille de miel", boit1, boit2, 1.0, 3, "item:honey_bottle");
            Cles(F, "Lance un œuf", "0:" + S + ";180:-10 -5 -150 -20 30 20 10 -8 -10 -4;330:14 5 100 5 -20 30 18 -14 -14 -4;520:" + S, "item:egg");
            Cles(F, "Lance sa ligne", "0:" + S + ";300:-10 -6 -150 -20 -10 12 10 -8 -10 -4;480:10 4 100 0 -10 12 14 -10 -12 -4;1800:8 6 80 10 -10 12 10 -6 -8 -4;2100:-6 -4 150 30 -10 12 8 -4 -8 -4;2500:" + S, "outil:fishing_rod");
            Osc(F, "Lève son épée en netherite", "-6 -10 160 10 -8 12", "-8 -14 168 0 -8 12", 0.7, 4, "outil:netherite_sword");
            Osc(F, "Danse avec un disque", "-4 -6 150 20 -40 60 14 -20 -8 -14", "4 -6 150 -10 -40 100 -8 -14 14 -20", 0.5, 8, "item:music_disc_cat").Son = "note";
            Osc(F, "Écrit dans son livre", "8 20 55 95 50 100", "8 22 57 98 46 110", 0.3, 10, "item:writable_book");
            Osc(F, "Frotte son briquet", "10 10 60 40 -8 12", "10 12 60 62 -8 12", 0.3, 8, "item:flint_and_steel");
            Osc(F, "Fait sauter un lingot d'or dans sa main", "0 0 80 70 -8 12", "0 -4 92 80 -8 12", 0.4, 8, "item:gold_ingot");
            Osc(F, "Brandit une étoile du Nether", "-4 -12 160 10 -8 12", "-6 -16 166 4 -8 12", 0.8, 4, "item:nether_star");
            Cles(F, "Lance un œil de l'Ender", "0:" + S + ";250:6 4 30 30 -10 12 10 -8 -8 -4;450:-6 -14 165 5 -10 12 6 0 -6 0;1300:-8 -22 160 10 -10 12 6 0 -6 0;1600:" + S, "item:ender_eye");
            Osc(F, "Coupe aux cisailles", "10 8 70 30 -8 12", "10 8 74 50 -8 12", 0.25, 10, "outil:shears");
            Osc(F, "Fouille à la brosse", "40 20 50 20 30 30 62 -112 52 -104", "40 20 62 10 30 30 62 -112 52 -104", 0.35, 10, "outil:brush");
            Anim carotte = Pas("Avance, une carotte au bout du bâton", 18, 30, 12, 10, 4, 0, 55, 1.0);
            Func<double, double[]> pasCarotte = carotte.Pose;
            carotte.Pose = t => { double[] p = pasCarotte(t); p[I.Ep1] = 80; p[I.Co1] = 10; return p; };
            carotte.Famille = F; carotte.Objet = "outil:carrot_on_a_stick";
            Anim poisson = Pas("Promène son poisson dans un seau", 16, 24, 10, 8, 2, 0, 36, 1.3);
            Func<double, double[]> pasPoisson = poisson.Pose;
            poisson.Pose = t => { double[] p = pasPoisson(t); p[I.Ep1] = 20; p[I.Co1] = 10; return p; };
            poisson.Famille = F; poisson.Objet = "item:tropical_fish_bucket";
        }

        // ------------------------------------------------------------ neuvième fournée : enchaînements, ralentis et nouveautés

        // Plusieurs animations bout à bout : un enchaînement de coups, une série d'acrobaties.
        static Anim Suite(string famille, params string[] noms)
        {
            var morceaux = new Anim[noms.Length];
            double total = 0;
            for (int i = 0; i < noms.Length; i++)
            {
                morceaux[i] = Trouver(noms[i]);
                if (morceaux[i] == null || morceaux[i].Nom != noms[i]) return null;      // un nom mal écrit : pas d'enchaînement bancal
                total += morceaux[i].Duree * morceaux[i].Tours;
            }
            return Ajouter(famille, string.Join(" + ", noms), total, 1, t =>
            {
                double reste = t * total;
                for (int i = 0; i < morceaux.Length; i++)
                {
                    Anim m = morceaux[i];
                    double duree = m.Duree * m.Tours;
                    if (reste < duree || i == morceaux.Length - 1)
                    {
                        double u = reste / m.Duree;
                        return m.Pose(u >= m.Tours ? 1 : u - Math.Floor(u));
                    }
                    reste -= duree;
                }
                return morceaux[0].Pose(0);
            });
        }

        // Les mêmes animations, trois fois plus lentes, pour bien voir.
        static void Ralenti(params string[] noms)
        {
            foreach (string nom in noms)
            {
                Anim m = Trouver(nom);
                if (m == null || m.Nom != nom) continue;
                Anim lent = Ajouter(m.Famille, nom + " au ralenti", m.Duree * 3, m.Tours, m.Pose);
                lent.Objet = m.Objet; lent.Vitesse = m.Vitesse / 3;
            }
        }

        // Une marche dont le bras avant tient quelque chose (ou une laisse invisible).
        static Anim PasAvec(string nom, string objet, double epaule, double coude, double A, double K, double v, double T, double penche = 2, double tete = 0)
        {
            Anim a = Pas(nom, A, K, 12, 10, penche, 0, v, T);
            Func<double, double[]> pas = a.Pose;
            a.Pose = t => { double[] p = pas(t); p[I.Ep1] = epaule; p[I.Co1] = coude; p[I.Tete] += tete; return p; };
            a.Objet = objet;
            return a;
        }

        static void Neuvieme()
        {
            // --- enchaînements de combat : deux coups, puis quelques séries de trois
            string[] coups = { "Coup de poing", "Crochet", "Uppercut", "Coup de coude", "Coup de pied", "Coup de pied haut", "Coup de genou", "Coup de pied arrière", "Balayage", "Coup de tête" };
            for (int i = 0; i < coups.Length; i++)
                for (int j = i + 1; j < coups.Length; j++)
                    Suite("Combat", coups[i], coups[j]);
            foreach (string[] serie in new[]
            {
                new[] { "Coup de poing", "Crochet", "Uppercut" }, new[] { "Coup de poing", "Coup de coude", "Coup de genou" },
                new[] { "Coup de pied", "Coup de pied haut", "Coup de pied arrière" }, new[] { "Crochet", "Uppercut", "Coup de tête" },
                new[] { "Coup de genou", "Coup de coude", "Balayage" }, new[] { "Coup de pied", "Coup de poing", "Coup de pied sauté" },
                new[] { "Uppercut", "Coup de pied haut", "Coup de pied retourné" }, new[] { "Balayage", "Coup de pied sauté", "Coup de pied marteau" },
                new[] { "Frappe de la paume", "Coup de coude", "Coup de tête" }, new[] { "Coup de poing", "Crochet", "Coup de pied retourné" },
                new[] { "Coup de pied bas", "Coup de pied", "Coup de pied haut" }, new[] { "Crochet", "Coup de genou", "Double coup de pied sauté" },
            })
                Suite("Combat", serie);

            // --- séries d'acrobaties
            string[] figures = { "Salto avant", "Salto arrière", "Roue", "Saut de mains", "Flip-flap", "Saut carpé", "Saut en étoile", "Roulade avant", "Saut groupé" };
            for (int i = 0; i < figures.Length; i++)
                for (int j = i + 1; j < figures.Length; j++)
                    Suite("Acrobaties", figures[i], figures[j]);

            // --- au ralenti : les mêmes, trois fois plus lentes, pour bien voir
            Ralenti("Salto avant", "Salto arrière", "Double salto avant", "Coup de pied retourné", "Coup de pied sauté", "Roue", "Flip-flap", "Saut de l'ange",
                "Uppercut sauté", "Salto vrillé", "Triple salto", "Grand écart sauté", "Coup de pied de la grue", "Plongeon de gardien", "Saut de biche", "Salto arrière frappé");

            // --- déplacements
            Pas("Soldat de plomb", 30, 0, 30, 0, 0, 0, 55, 0.9);
            Pas("Trot de poney", 28, 90, 20, 80, 2, 6, 120, 0.42);
            Pas("Ninja accroupi", 30, 50, 0, 0, 34, 0, 150, 0.5, 2, 60, 40);
            Pas("Marche nordique", 30, 36, 60, 20, 8, 0, 95, 0.8);
            Pas("Pas de l'oie", 46, 0, 50, 0, -4, 0, 70, 1.0);
            Pas("Petite foulée", 30, 60, 30, 90, 8, 5, 170, 0.5);
            Pas("Marche du penseur", 18, 24, 0, 0, 10, 0, 30, 1.5, 5);
            Pas("Défilé, mains sur les hanches", 30, 44, 0, 0, -8, 2, 80, 0.8, 4);
            Pas("Randonneur chargé", 22, 34, 0, 0, 20, 0, 40, 1.1, 5);
            PasAvec("Promène un chien invisible", null, 50, 10, 22, 34, 60, 1.0);
            PasAvec("Marche le nez sur son téléphone", "telephone", 55, 115, 18, 26, 40, 1.2, 6, 24);
            PasAvec("Marche en lisant un livre", "livre", 55, 105, 18, 26, 36, 1.3, 6, 22);
            PasAvec("Se promène sous son parapluie", "parapluie", 60, 110, 20, 28, 45, 1.1);
            PasAvec("Défile en majorette", "baton", 150, 10, 34, 90, 70, 0.6, -4);

            // --- gestes
            Osc("Gestes", "Se gratte le dos", "0 6 170 150 -8 12", "0 6 174 140 -8 12", 0.3, 8);
            Osc("Gestes", "Shaka", "0 -4 120 60 -8 12", "0 -4 124 80 -8 12", 0.3, 6);
            Cles("Gestes", "Attrape une mouche au vol", "0:" + S + ";200:0 -6 120 20 -10 12 6 0 -6 0;320:4 0 100 90 -10 12 8 -4 -8 -4;900:6 10 70 110 -10 12 6 0 -6 0;1300:" + S);
            Osc("Gestes", "Regarde s'il pleut", "-4 -14 80 20 -8 12", "-6 -20 84 16 -8 12", 1.2, 3);
            Osc("Gestes", "Pouce vers le bas", "0 6 60 30 -8 12", "0 8 56 24 -8 12", 0.5, 4);

            // --- combat, sport
            Osc("Combat", "Garde du tigre", "20 0 100 60 80 80 40 -60 -30 -20", "24 2 104 56 84 76 44 -66 -30 -24", 1.2, 3);
            Cles("Sport", "Lance un frisbee", "0:" + S + ";300:-10 0 40 110 -10 12 14 -14 -12 -8;480:10 0 100 0 -30 20 20 -16 -18 -6;800:" + S);
            Cles("Sport", "Trampoline", "0:" + S + ";200:" + Cr + ";450:-4 -10 150 20 -150 -20 8 0 -8 0 50;700:" + Cr + ";950:0 0 160 0 -160 0 60 0 -60 0 70;1200:" + Cr
                + ";1450:" + Boule + " 80 180;1700:-4 -10 150 20 -150 -20 8 0 -8 0 40 360;1900:" + Cr + " 0 360;2100:" + S + " 0 360");
            Osc("Sport", "Étire ses mollets", "20 0 80 0 76 4 30 -30 -40 0", "24 0 82 0 78 4 34 -36 -42 0", 1.5, 3);
            Osc("Sport", "Slalom à ski", "30 -10 -30 60 -34 60 50 -90 46 -86 0 0 8", "30 -10 -30 60 -34 60 60 -100 56 -96 0 0 -8", 0.6, 8, "planche");
            Osc("Sport", "Rodéo", "-20 -10 160 20 40 60 60 -70 50 -64 6 0 4", "20 10 140 -20 40 60 70 -80 60 -74 0 0 -4", 0.35, 12);

            // --- quotidien
            Osc("Quotidien", "Range en haut d'une étagère", "-4 -14 170 10 160 20 6 0 -6 0 4", "0 0 80 30 70 40 8 -6 -8 -4", 1.0, 4);
            Bruit(Osc("Quotidien", "Frappe à une porte", "4 0 90 100 -8 12", "4 0 96 70 -8 12", 0.2, 8), "coup", 0.2);
            Cles("Quotidien", "Appelle l'ascenseur", "0:" + S + ";300:4 0 80 10 -10 12 6 0 -6 0;500:4 0 84 4 -10 12 6 0 -6 0;700:" + S + ";1500:-4 -16 10 12 -10 12 6 0 -6 0;2300:" + S);
            Cles("Quotidien", "Arrache une mauvaise herbe", "0:" + S + ";400:40 20 40 10 36 14 62 -112 52 -104;700:44 22 44 6 40 10 62 -112 52 -104;900:-10 -6 60 60 56 64 30 -40 20 -30 6;1100:-14 -8 50 80 46 84 20 -20 -10 -10 0 0 -6;1500:" + S);
            Cles("Quotidien", "Se brûle avec son café", "0:" + S + ";400:0 6 70 125 -10 12 6 0 -6 0;700:0 10 74 132 -10 12 6 0 -6 0;850:-10 -10 40 60 -30 20 8 -6 -8 -4;1300:-6 -4 60 80 -10 12 6 0 -6 0;1700:" + S, "exclam");

            // --- émotions
            Osc("Émotions", "L'air innocent, sifflote", "-6 -16 -30 -20 -34 -20 6 0 -6 0", "-4 -20 -30 -20 -34 -20 6 0 10 -14", 0.8, 4, "note");
            Osc("Émotions", "Prie pour que ça marche", "10 20 70 110 66 114 6 0 -6 0", "14 26 72 112 68 116 6 0 -6 0", 1.4, 3);
            Cles("Émotions", "Se fait tout petit", "0:" + S + ";400:30 30 60 130 56 134 70 -130 60 -124;1500:34 34 62 132 58 136 74 -134 64 -128;1900:" + S);
            Osc("Émotions", "Exaspéré, lève les yeux au ciel", "-6 -30 -35 105 -45 112 6 0 -6 0", "-2 -6 -35 105 -45 112 6 0 -6 0", 1.2, 3);
            Osc("Émotions", "Se retient, danse d'un pied sur l'autre", "10 10 30 60 26 64 14 -30 -4 -20 0 0 2", "10 10 30 60 26 64 -4 -20 14 -30 0 0 -2", 0.2, 16);
            Osc("Émotions", "S'époussette les mains, travail fini", "0 -6 60 70 50 80 6 0 -6 0", "0 -6 50 80 60 70 6 0 -6 0", 0.25, 8);

            // --- objets de Minecraft tenus en main
            const string F = "Minecraft";
            const string mange1 = "0 8 60 125 -8 12", mange2 = "0 14 70 140 -8 12", boit1 = "-6 -18 70 135 -8 12", boit2 = "-10 -28 78 142 -8 12";
            foreach (string[] m in new[]
            {
                new[] { "Mange un poulet rôti", "cooked_chicken" }, new[] { "Mange une pomme de terre cuite", "baked_potato" }, new[] { "Mange une côtelette", "cooked_porkchop" },
                new[] { "Mange un saumon grillé", "cooked_salmon" }, new[] { "Mange du mouton rôti", "cooked_mutton" }, new[] { "Mange une morue grillée", "cooked_cod" },
                new[] { "Grignote des baies sucrées", "sweet_berries" }, new[] { "Grignote des baies lumineuses", "glow_berries" }, new[] { "Mâchouille du varech séché", "dried_kelp" },
                new[] { "Croque une betterave", "beetroot" }, new[] { "Croque une carotte", "carrot" },
            })
                Osc(F, m[0], mange1, mange2, 0.5, 6, "item:" + m[1]);
            Osc(F, "Mange un ragoût de lapin", boit1, boit2, 0.9, 3, "item:rabbit_stew");
            Osc(F, "Goûte une soupe suspecte", boit1, boit2, 1.1, 3, "item:suspicious_stew");
            foreach (string[] m in new[]
            {
                new[] { "Admire un éclat d'améthyste", "amethyst_shard" }, new[] { "Admire un cœur de la mer", "heart_of_the_sea" },
                new[] { "Admire un lingot de netherite", "netherite_ingot" }, new[] { "Admire une perle de l'Ender", "ender_pearl" },
            })
                Osc(F, m[0], "0 -8 110 60 -8 12", "0 -12 118 66 -8 12", 0.8, 4, "item:" + m[1]);
            Osc(F, "Écoute la mer dans un coquillage", "4 6 150 125 -8 12", "6 10 152 127 -8 12", 1.4, 3, "item:nautilus_shell");
            Osc(F, "Se chatouille avec une plume", "0 8 100 150 -8 12", "0 4 104 140 -8 12", 0.25, 10, "item:feather");
            Osc(F, "Fait rebondir une boule de slime", "0 0 70 60 -8 12", "0 -4 96 70 -8 12", 0.35, 8, "item:slime_ball");
            Osc(F, "Porte un seau de lave à bout de bras", "-10 -8 86 0 -8 12 8 -4 -8 -4", "-12 -10 90 0 -8 12 10 -8 -6 -2", 0.4, 6, "item:lava_bucket");
            Osc(F, "Sème des graines", "10 8 50 20 -8 12", "14 10 90 10 -8 12", 0.7, 5, "item:wheat_seeds");
            Osc(F, "Montre sa récolte de blé", "-4 -10 150 10 -8 12", "-6 -14 158 4 -8 12", 0.8, 4, "item:wheat");
            Osc(F, "Saupoudre de la redstone", "10 10 70 30 -8 12", "10 12 74 50 -8 12", 0.3, 8, "item:redstone");
            Osc(F, "Répand de la poudre d'os", "14 12 60 20 -8 12", "14 14 64 44 -8 12", 0.35, 8, "item:bone_meal");
            Osc(F, "Lit une feuille de papier", "6 18 60 105 -8 12", "6 22 62 110 -8 12", 1.3, 3, "item:paper");
            Osc(F, "Regarde au fond de son seau", "14 30 50 80 -8 12", "16 36 52 84 -8 12", 1.2, 3, "item:bucket");
            foreach (string[] m in new[] { new[] { "Mine avec une pioche en fer", "iron_pickaxe" }, new[] { "Mine avec une pioche en or", "golden_pickaxe" }, new[] { "Mine avec une pioche en netherite", "netherite_pickaxe" } })
                Bruit(Osc(F, m[0], "-6 -5 150 40 -10 12 12 -8 -10 -4", "14 6 45 5 -10 12 16 -12 -12 -4", 0.5, 8, "outil:" + m[1]), "coup", 0.45);
            foreach (string[] m in new[] { new[] { "Fend l'air avec une épée en fer", "iron_sword" }, new[] { "Fend l'air avec une épée en or", "golden_sword" } })
                Bruit(Osc(F, m[0], "-10 -5 160 30 55 110 14 -15 -14 -10", "22 5 40 0 50 115 24 -22 -22 -6 0 0 8", 0.5, 6, "outil:" + m[1]), "swish", 0.3);
            Bruit(Osc(F, "Frappe le sol avec une masse", "-12 -8 170 10 60 100 20 -30 -10 -30 16", "26 8 50 0 50 115 40 -70 20 -60", 0.7, 5, "outil:mace"), "coup", 0.5);
            Osc(F, "Agite un bâton de blaze", "0 -6 150 20 -8 12", "0 -6 150 -30 -8 12", 0.4, 6, "outil:blaze_rod");
        }

        // ------------------------------------------------------------ dixième fournée

        static Anim AuBord(Anim a) { a.SurFenetre = true; return a; }

        static void Dixieme()
        {
            // --- perché sur une fenêtre, les jambes dans le vide
            const string jambes1 = " 22 -4 4 -32 -44", jambes2 = " 4 -32 22 -4 -44", pose = "-8 0 -25 -10 -35 -10";
            AuBord(Osc("Fenêtres", "Assis au bord, lit un livre", "-4 16 55 95 50 100" + jambes1, "-4 20 57 98 52 97" + jambes2, 2.0, 4, "livre"));
            AuBord(Osc("Fenêtres", "Assis au bord, joue de la guitare", "-6 0 -10 80 -50 -70" + jambes1, "-6 4 -10 118 -50 -66" + jambes1, 0.3, 12, "guitare")).Son = "note";
            AuBord(Osc("Fenêtres", "Assis au bord, casse la croûte", "0 8 60 125 -35 -10" + jambes1, "0 14 70 140 -35 -10" + jambes2, 0.6, 6));
            AuBord(Osc("Fenêtres", "Assis au bord, fait coucou en bas", "20 20 100 20 -35 -10" + jambes1, "20 20 100 70 -35 -10" + jambes1, 0.4, 6));
            AuBord(Osc("Fenêtres", "Assis au bord, pianote sur son téléphone", "-4 20 55 115 -35 -10" + jambes1, "-4 22 57 112 -35 -10" + jambes1, 0.2, 14, "telephone"));
            AuBord(Osc("Fenêtres", "Assis au bord, s'étire", pose + jambes1, "-16 -16 160 20 -160 -20 30 -4 10 -20 -44", 2.0, 3));
            AuBord(Osc("Fenêtres", "Assis au bord, pique du nez", "10 30 -20 -10 -30 -10 22 -10 8 -30 -44", "14 42 -20 -10 -30 -10 22 -10 8 -30 -44", 2.4, 4, "zzz"));
            AuBord(Cles("Fenêtres", "Assis au bord, lance des cailloux", "0:" + pose + jambes1 + ";300:-14 -6 -150 -20 -35 -10" + jambes1 + ";450:6 4 100 5 -35 -10" + jambes1 + ";900:" + pose + jambes1));
            AuBord(Osc("Fenêtres", "Guette l'horizon du haut de sa fenêtre", "-4 -10 140 120 -10 12 6 0 -6 0", "-6 -6 142 122 -10 12 6 0 -6 0", 1.6, 3));

            // --- déplacements
            Pas("Marathonien épuisé", 30, 50, 20, 70, 22, 2, 90, 0.7);
            Pas("Patine à reculons", 30, 14, 40, 20, 10, 0, -150, 1.2);
            Pas("Marche sur des braises", 20, 100, 30, 60, -6, 8, 60, 0.28, 3);
            Anim pirate = Ajouter("Déplacements", "Pirate à jambe de bois", 1.1, 1, t =>
            {
                double f = 2 * Math.PI * t, s = Math.Sin(f), c = Math.Cos(f);
                double[] p = L("6 0 0 20 0 20 0 0 0 0");
                p[I.Ha1] = 24 * s; p[I.Ha2] = -24 * s; p[I.Ge2] = -44 * Math.Max(0, -c); p[I.Torse] = 6 + 7 * s; p[I.Ep1] = -18 * s; p[I.Ep2] = 18 * s;
                return p;
            });
            pirate.Deplace = true; pirate.Vitesse = 34;
            Anim fantome = Ajouter("Déplacements", "Flotte comme un fantôme", 1.6, 1, t =>
            {
                double w = Math.Sin(2 * Math.PI * t);
                double[] p = L("10 0 80 30 76 34 -10 -20 -16 -24 12");
                p[I.Air] = 12 + 5 * w; p[I.Co1] = 30 + 14 * w; p[I.Co2] = 34 - 14 * w;
                return p;
            });
            fantome.Deplace = true; fantome.Vitesse = 50;

            // --- gestes
            Osc("Gestes", "Hèle un taxi", "-4 -8 160 0 -8 12", "-6 -10 150 20 -8 12", 0.5, 5);
            Osc("Gestes", "Main sur le cœur", "6 10 40 120 -8 12", "10 16 42 122 -8 12", 1.4, 3);
            Cles("Gestes", "Robot en panne", "0:" + S + ";300:0 0 90 90 -10 12 6 0 -6 0;600:0 0 90 90 -90 -90 6 0 -6 0;900:0 20 90 0 -90 0 6 0 -6 0;1200:30 40 20 10 10 14 10 -10 -6 -6;2200:34 44 22 10 12 14 10 -10 -6 -6;2600:" + S);
            Cles("Gestes", "Tour de magie", "0:" + S + ";400:6 6 20 110 -10 12 6 0 -6 0;600:0 -6 110 20 -10 12 6 0 -6 0;1400:0 -8 114 16 -10 12 6 0 -6 0;1800:" + S, "exclam");
            Osc("Gestes", "Fait craquer son cou", "0 -22 -35 105 -45 112", "0 22 -35 105 -45 112", 0.9, 4);
            Osc("Gestes", "Tend la main", "20 10 70 10 -8 12", "24 12 74 6 -8 12", 1.0, 3);

            // --- combat, acrobaties : une frappe et un saut de plus, et des suites qui commencent par une esquive
            Cles("Combat", "Double uppercut", "0:" + G + ";180:22 5 10 95 55 110 30 -45 -10 -30;320:-6 -12 140 45 50 115 14 -8 -14 -4 6 0 4;460:22 5 55 110 10 95 30 -45 -10 -30;600:-6 -12 50 115 140 45 14 -8 -14 -4 6 0 4;800:" + G);
            Suite("Combat", "Roulade d'esquive", "Uppercut");
            Suite("Combat", "Esquive basse", "Uppercut");
            Suite("Combat", "Esquive arrière", "Coup de pied");
            Suite("Combat", "Roulade d'esquive", "Balayage");
            Suite("Combat", "Provocation", "Esquive arrière");
            Cles("Acrobaties", "Saute par-dessus sa jambe", "0:" + S + ";300:20 10 30 10 -10 12 80 -100 0 -6;600:24 12 34 6 -10 12 84 -104 0 -30;760:10 0 34 6 -10 12 84 -104 60 -120 26;920:20 10 30 10 -10 12 80 -100 0 -10;1300:" + S);
            Suite("Acrobaties", "Saut de l'ange", "Roulade avant");
            Suite("Acrobaties", "Poirier", "Roulade avant");
            Suite("Acrobaties", "Rondade flip", "Salto arrière");
            Suite("Acrobaties", "Kip-up", "Salto avant");
            Suite("Acrobaties", "Roue", "Grand écart");

            // --- sport
            Cles("Sport", "Frappe de baseball", "0:" + S + ";300:-14 0 -60 110 -70 100 16 -16 -14 -10;480:16 0 110 20 100 30 24 -20 -22 -6 0 0 6;800:" + S);
            Osc("Sport", "Curling", "40 20 60 20 40 60 30 -40 -20 -20", "44 22 80 10 60 50 30 -40 -20 -20", 0.25, 12, "balai");
            Osc("Sport", "Billard", "50 -30 100 0 -40 -20 20 -20 -30 -6", "50 -30 100 0 -60 -40 20 -20 -30 -6", 0.8, 4, "baton2");
            Osc("Sport", "Ping-pong", "14 0 60 60 -20 30 20 -24 -18 -14 0 0 4", "14 0 100 20 -20 30 16 -18 -22 -18 0 0 -4", 0.3, 12, "raquette");
            Osc("Sport", "Soulevé de terre", "50 10 20 0 16 0 60 -100 50 -94", "0 0 6 4 2 4 6 0 -6 0", 1.4, 5, "haltere");

            // --- quotidien
            Osc("Quotidien", "Fait un château de sable", "30 20 60 10 50 20 0 -95 0 -95", "40 26 40 30 30 40 0 -95 0 -95", 0.6, 6);
            Osc("Quotidien", "Flotte sur le dos", "0 10 100 0 -100 0 15 0 12 0 0 -80", "0 10 120 0 -120 0 20 0 8 0 2 -78", 2.0, 3);
            Cles("Quotidien", "Se réveille en sursaut", "0:" + Dos + ";800:" + Dos + ";950:-20 -10 30 30 -30 20 86 -10 80 -6;1500:-16 -6 60 110 -30 20 86 -10 80 -6;2000:" + Cr + ";2300:" + S, "exclam");
            Cles("Quotidien", "Regarde sa montre et panique", "0:" + S + ";400:4 18 60 120 -10 12 6 0 -6 0;1000:4 18 60 120 -10 12 6 0 -6 0;1150:-10 -16 150 30 -150 -30 10 -10 -10 -10 8;1500:-8 -10 140 40 -140 -40 8 -6 -8 -6;1800:" + S, "exclam");
            Osc("Quotidien", "Passe la serpillière", "24 12 60 10 40 40 14 -12 -10 -8 0 0 6", "24 12 30 20 10 50 12 -10 -12 -10 0 0 -6", 0.9, 5, "balai");
            // assis sur un bloc, comme sur une marche : le temps que ça cuise
            Osc("Quotidien", "Assis sur un bloc, s'ennuie", "30 40 30 60 20 70 80 -80 74 -76 22", "34 46 32 62 22 72 80 -80 74 -76 22", 2.2, 3, "assise");
            Osc("Quotidien", "Assis sur un bloc, le menton dans la main", "20 10 60 130 20 70 80 -80 74 -76 22", "22 14 62 132 20 70 80 -80 74 -76 22", 2.0, 3, "assise");
            Osc("Quotidien", "Assis sur un bloc, balance les pieds", "-6 0 -20 -10 -30 -10 70 -60 60 -90 18", "-6 2 -20 -10 -30 -10 60 -90 70 -60 18", 0.8, 6, "assise");

            // --- émotions
            Cles("Émotions", "Bondit comme un cabri", "0:" + S + ";150:" + Cr + ";350:-10 -10 150 20 -150 -20 40 -60 -30 -40 30 0 10;550:" + Cr + " 0 0 14;750:10 -10 -150 -20 150 20 -30 -40 40 -60 30 0 4;950:" + Cr + ";1150:" + S);
            Cles("Émotions", "Tombe à genoux, désespéré", "0:" + S + ";400:-10 -30 150 20 -150 -20 6 0 -6 0;800:0 -20 160 10 -160 -10 0 -95 0 -95;1800:10 30 20 10 -20 10 0 -95 0 -95;2300:" + Cr + ";2600:" + S);
            Osc("Émotions", "Méfiant, jette des coups d'œil", "10 -24 40 110 30 120 14 -20 -10 -20", "10 24 40 110 30 120 14 -20 -10 -20", 0.8, 4);
            Osc("Émotions", "Essuie une larme", "4 14 110 150 -8 12", "6 18 112 146 -8 12", 0.8, 4);
        }

        // ------------------------------------------------------------ onzième fournée : autour du repas, et d'autres

        static void Onzieme()
        {
            // --- déplacements
            Pas("Apporte un plat à bout de bras", 20, 28, 0, 0, -4, 0, 45, 1.1, 1);
            Pas("Pousse un chariot", 26, 34, 0, 0, 14, 0, 60, 0.9, 1);
            Pas("Marche sur les talons", 16, 6, 30, 10, -10, 0, 40, 0.8);
            Pas("Court après son chapeau", 44, 90, 0, 0, 30, 5, 250, 0.42, 1);
            PasAvec("S'en va à reculons en saluant", null, 150, 30, 22, 30, -55, 1.0);

            // --- gestes
            Osc("Gestes", "Chasse la fumée de la main", "-6 -6 100 60 -8 12", "-6 -6 110 20 -8 12", 0.2, 12);
            Osc("Gestes", "Renifle une bonne odeur", "6 -20 10 12 -10 12", "10 -30 10 12 -10 12", 0.5, 5);
            Osc("Gestes", "Fait signe que non, des deux mains", "0 0 80 40 70 50", "0 0 80 80 70 90", 0.3, 8);
            Osc("Gestes", "Se tourne les pouces", "0 10 40 100 34 106", "0 10 42 98 32 108", 0.25, 10);
            Cles("Gestes", "Salue le public", "0:" + S + ";400:30 20 100 0 -100 0 10 -6 -10 -4;1000:34 24 104 0 -104 0 10 -6 -10 -4;1400:" + S);
            Osc("Gestes", "Coup de coude complice", "-4 0 -30 100 -8 12", "-8 0 -50 90 -8 12", 0.3, 4);

            // --- quotidien : en cuisine et à table
            Cles("Quotidien", "Se brûle la langue", "0:" + S + ";400:0 8 60 125 -10 12 6 0 -6 0;650:0 12 66 134 -10 12 6 0 -6 0;800:-10 -14 100 30 90 40 8 -6 -8 -4;1000:-8 -10 110 60 100 70 8 -6 -8 -4;1200:-10 -14 100 30 90 40 8 -6 -8 -4;1600:" + S, "exclam");
            Osc("Quotidien", "Souffle sur sa soupe", "6 14 60 110 50 120", "8 18 60 110 50 120", 0.6, 5);
            Cles("Quotidien", "Met la table", "0:" + S + ";300:10 6 60 20 -10 12 10 -6 -8 -4;600:20 12 50 10 -10 12 16 -12 -10 -4 0 0 8;900:10 6 60 20 -10 12 10 -6 -8 -4;1200:20 12 50 10 -10 12 16 -12 -10 -4 0 0 -8;1500:" + S);
            Osc("Quotidien", "Épluche des légumes", "8 20 50 100 44 90", "8 20 56 90 44 90", 0.25, 12);
            Anim touille = Ajouter("Quotidien", "Touille la marmite", 0.9, 5, t => { double f = 2 * Math.PI * t; double[] p = L("10 14 50 60 -10 12"); p[I.Ep1] = 50 + 12 * Math.Cos(f); p[I.Co1] = 60 + 22 * Math.Sin(f); return p; });
            touille.Haut = true;
            Cles("Quotidien", "Ouvre un cadeau", "0:" + S + ";400:10 16 50 80 44 86 6 0 -6 0;700:10 16 70 60 20 110 6 0 -6 0;1000:10 16 50 80 44 86 6 0 -6 0;1300:-10 -14 150 20 -150 -20 8 -6 -8 -6 10;1700:" + S);
            Osc("Quotidien", "Zappe avec la télécommande", "-4 4 80 20 -8 12", "-4 4 80 40 -8 12", 0.5, 5, "telephone");
            Bruit(Osc("Quotidien", "Accroche un tableau", "-4 -14 160 20 100 60", "-4 -14 160 20 110 30", 0.4, 6), "coup", 0.5);
            Osc("Quotidien", "Souffle dans ses mains", "6 16 80 130 70 140", "8 20 82 132 72 142", 1.0, 4);
            Osc("Quotidien", "Assis sur un bloc, s'étire", "-10 -20 150 30 -150 -30 80 -80 74 -76 22", "-4 0 30 40 -30 20 80 -80 74 -76 22", 2.0, 3, "assise");
            Osc("Quotidien", "Assis sur un bloc, tape du pied", "10 6 40 110 30 120 80 -80 74 -76 22", "10 6 40 110 30 120 80 -80 82 -68 22", 0.3, 10, "assise");

            // --- émotions
            Cles("Émotions", "Affamé, se tient le ventre", "0:" + S + ";400:14 20 30 110 20 120 8 -6 -8 -4;1400:18 24 32 112 22 122 8 -8 -8 -6;1800:" + S);
            Osc("Émotions", "Repu, se tapote le ventre", "-12 -8 40 100 -20 10", "-12 -8 30 110 -20 10", 0.4, 6);
            Cles("Émotions", "Siffle d'admiration", "0:" + S + ";300:-10 -16 30 30 -30 20 8 0 -8 0;1200:-12 -20 34 26 -34 16 8 0 -8 0;1500:" + S, "note");
            Osc("Émotions", "Souffle sur les flammes, paniqué", "30 10 60 20 50 30 30 -40 -10 -20", "36 14 60 20 50 30 34 -46 -10 -24", 0.3, 10, "exclam");

            // --- sport
            Osc("Sport", "Cambre le dos", "-30 -20 -35 105 -45 112 8 0 -8 0", "4 4 -35 105 -45 112 8 0 -8 0", 1.4, 4);
            Osc("Sport", "Gardien sur sa ligne", "20 0 40 20 -40 -20 40 -60 -30 -50 0 0 6", "20 0 60 10 -60 -10 44 -66 -34 -56 0 0 -6", 0.5, 6);
            Cles("Sport", "Sort un carton rouge", "0:" + S + ";300:6 0 30 110 -10 12 6 0 -6 0;500:-4 -10 170 0 -10 12 6 0 -6 0;1300:-4 -10 170 0 -10 12 6 0 -6 0;1600:" + S, "exclam");
            Osc("Sport", "Échauffe ses poignets", "0 0 60 80 50 90", "0 0 64 70 46 100", 0.3, 8);

            // --- suites
            Suite("Combat", "Double uppercut", "Coup de pied retourné");
            Suite("Combat", "Frappe de la paume", "Coup de pied marteau");
            Suite("Combat", "Coup de genou sauté", "Coup de coude");
            Suite("Acrobaties", "Saut de biche", "Grand écart sauté");
            Suite("Acrobaties", "Salto vrillé", "Saut carpé");
            Suite("Acrobaties", "Deux roues enchaînées", "Salto arrière");

            // --- objets de Minecraft
            const string F = "Minecraft";
            const string mange1 = "0 8 60 125 -8 12 6 0 -6 0", mange2 = "0 14 70 140 -8 12 6 0 -6 0";
            Osc(F, "Croque une pomme dorée enchantée", "0 8 60 125 -8 12", "0 14 70 140 -8 12", 0.5, 6, "item:enchanted_golden_apple");
            Cles(F, "Mange un poisson-globe (mauvaise idée)", "0:" + S + ";400:" + mange1 + ";700:" + mange2 + ";1000:" + mange1 + ";1400:20 30 30 110 20 120 10 -10 -8 -8;2500:24 36 32 112 22 122 12 -14 -8 -10;3000:" + S, "item:pufferfish");
            Osc(F, "Agite un os", "0 -6 150 20 -8 12", "0 -6 150 -30 -8 12", 0.4, 6, "outil:bone");
            Osc(F, "S'éclaire à la bougie", "4 4 80 30 -8 12", "6 8 82 34 -8 12", 1.6, 3, "item:candle");
        }

        // ------------------------------------------------------------ douzième fournée : l'école, les jeux, les animaux, dehors

        static void Douzieme()
        {
            // --- à l'école
            Osc("Quotidien", "Écrit au tableau", "-4 -10 150 20 -8 12", "-4 -10 130 40 -8 12", 0.4, 8, "crayon");
            Osc("Quotidien", "Efface le tableau", "-4 -8 160 10 -8 12", "-4 -8 110 30 -8 12", 0.5, 6);
            Osc("Quotidien", "Fait tourner son stylo", "0 6 60 100 -8 12", "0 6 64 96 -8 12", 0.2, 12, "crayon");
            Osc("Quotidien", "Assis sur un bloc, s'endort", "30 50 30 60 20 70 80 -80 74 -76 22", "38 64 32 62 22 72 80 -80 74 -76 22", 2.6, 3, "assise");
            Pas("Cartable trop lourd", 20, 28, 6, 10, 24, 0, 35, 1.2);
            Pas("File à la récré", 50, 100, 60, 90, 20, 8, 300, 0.38);

            // --- les jeux vidéo
            Osc("Quotidien", "Manette en main", "10 14 50 80 44 86", "14 18 54 76 40 90", 0.3, 10);
            Cles("Émotions", "Rage quit", "0:" + S + ";400:10 14 50 80 44 86 6 0 -6 0;1200:12 16 52 78 42 88 6 0 -6 0;1400:-10 -10 160 20 150 30 8 -4 -8 -4;1600:30 10 60 0 50 10 20 -20 -14 -8;2000:-6 -14 -30 100 -35 105 6 0 -6 0;2600:" + S, "exclam");

            // --- les animaux
            Osc("Gestes", "Imite un singe", "20 0 60 150 -60 -150 30 -50 20 -44 4", "24 4 30 150 -30 -150 36 -60 26 -54", 0.3, 10);
            Osc("Gestes", "Imite un flamant rose", "0 -10 -35 105 -45 112 0 0 70 -140", "2 -12 -35 105 -45 112 0 0 72 -142", 1.8, 3);
            Pas("Marche du gorille", 24, 30, 30, 0, 40, 0, 45, 1.0);
            Anim kangourou = Ajouter("Déplacements", "Bonds de kangourou", 0.5, 1, t =>
            {
                double u = Math.Max(0, Math.Sin(2 * Math.PI * t));
                double[] p = L("20 -10 60 110 56 114 40 -70 36 -66");
                p[I.Air] = 26 * u; p[I.Ha1] = 40 - 26 * u; p[I.Ge1] = -70 + 56 * u; p[I.Ha2] = 36 - 26 * u; p[I.Ge2] = -66 + 56 * u;
                return p;
            });
            kangourou.Deplace = true; kangourou.Vitesse = 150;

            // --- dehors
            Osc("Quotidien", "Montre les étoiles, allongé", "0 10 150 0 28 -5 15 0 12 0 0 -75", "0 10 140 10 28 -5 15 0 12 0 0 -75", 1.6, 3);
            Cles("Quotidien", "Fait des ricochets", "0:" + S + ";350:20 6 -80 -10 -10 12 30 -40 -20 -16;520:24 8 60 0 -10 12 34 -46 -20 -12;900:10 0 100 10 -10 12 14 -10 -12 -8;1300:" + S);
            Cles("Quotidien", "Cueille un fruit", "0:" + S + ";400:-4 -14 172 4 -10 12 4 0 -4 0 6;900:-4 -16 176 0 -10 12 4 0 -4 0 8;1100:0 6 60 110 -10 12 6 0 -6 0;1600:" + S);
            Osc("Quotidien", "Souffle sur un pissenlit", "10 10 80 120 -8 12", "14 14 80 120 -8 12", 0.9, 3);

            // --- sport, émotions
            Cles("Sport", "Saut de précision", "0:" + S + ";250:30 10 -60 -10 -70 -10 60 -100 50 -92;450:-10 -10 150 10 140 15 70 -30 60 -24 36;650:30 10 80 10 70 15 86 -110 76 -104;1100:34 12 84 6 74 11 88 -114 78 -108;1400:" + S);
            Cles("Sport", "Yoga : salutation au soleil", "0:" + S + ";500:-6 -10 170 10 166 14 6 0 -6 0;1100:80 30 20 0 16 0 6 0 -6 0;1700:" + Planche + ";2300:0 -30 40 0 44 0 -10 0 -6 0 0 78;2900:80 30 20 0 16 0 6 0 -6 0;3500:-6 -10 170 10 166 14 6 0 -6 0;4000:" + S);
            Osc("Émotions", "Outré, les poings sur les hanches", "-8 -10 -35 105 -45 112 10 0 -10 0", "-4 -4 -35 105 -45 112 10 0 -10 0", 0.5, 5, "exclam");
            Osc("Émotions", "Ricane dans sa main", "10 16 100 150 -8 12", "14 20 102 148 -8 12", 0.2, 12);
        }

        // ------------------------------------------------------------ treizième fournée : au grand air

        static void Treizieme()
        {
            Cles("Sport", "Lance un boomerang", "0:" + S + ";250:-10 -6 -150 -20 -10 12 10 -8 -10 -4;400:14 5 100 5 -10 12 18 -14 -14 -4;1400:6 0 60 20 -10 12 8 -4 -8 -4;1600:-4 -8 150 20 -10 12 6 0 -6 0;1900:" + S);
            Osc("Sport", "Remonte un gros poisson", "-20 -6 60 90 50 100 30 -40 -20 -10", "-34 -10 80 60 70 70 40 -56 -22 -6", 0.5, 8);
            Cles("Émotions", "Plante son drapeau, conquérant", "0:" + S + ";300:-6 -10 160 10 150 20 6 0 -6 0;500:20 14 60 10 50 20 20 -24 -10 -10;1200:22 16 62 8 52 18 22 -26 -10 -12;1500:-8 -8 -35 105 -45 112 8 0 -8 0;2100:" + S);
            Cles("Émotions", "Saute dans les flaques", "0:" + S + ";150:" + Cr + ";350:-6 -8 150 20 -150 -20 30 -40 20 -30 26;500:" + Cr + ";650:-6 -8 150 20 -150 -20 30 -40 20 -30 20;800:" + Cr + ";1000:" + S);
            Osc("Émotions", "Suit un papillon des yeux", "-4 -16 120 30 -8 12", "4 -6 100 60 -8 12", 1.4, 3);
            Osc("Émotions", "Contemple l'horizon, assis", "-14 -10 -30 -10 -40 -10 86 -10 80 -6", "-16 -14 -30 -10 -40 -10 86 -10 80 -6", 3.0, 3);
            Osc("Gestes", "S'abrite sous ses mains", "10 14 150 100 140 110", "12 16 152 102 142 112", 0.6, 5);
            Osc("Quotidien", "Sieste adossé", "-30 10 30 40 -20 20 86 -10 80 -6", "-32 14 30 40 -20 20 86 -10 80 -6", 3.0, 3, "zzz");
            Osc("Quotidien", "Lance des graines aux oiseaux", "6 6 60 20 -8 12", "10 8 100 10 -8 12", 0.6, 6);
            Cles("Quotidien", "Empile des cailloux", "0:" + S + ";400:" + Cr + ";700:40 20 50 10 40 20 62 -112 52 -104;1000:" + Cr + ";1300:40 20 60 0 50 10 62 -112 52 -104;1600:" + Cr + ";2000:" + S);
        }

        // ------------------------------------------------------------ quatorzième fournée : les métiers

        static void Quatorzieme()
        {
            Osc("Quotidien", "Pompier à la lance", "-10 0 80 20 60 60 20 -24 -16 -10 0 0 -2", "-14 0 84 16 64 56 22 -28 -16 -12 0 0 2", 0.3, 10);
            Cles("Gestes", "Fait la circulation", "0:" + S + ";300:0 0 90 0 -10 12 6 0 -6 0;900:0 0 90 0 -10 12 6 0 -6 0;1100:0 0 90 0 -90 -90 6 0 -6 0;1300:0 0 90 0 -120 -40 6 0 -6 0;1500:0 0 90 0 -90 -90 6 0 -6 0;1700:0 0 90 0 -120 -40 6 0 -6 0;2100:" + S);
            PasAvec("Serveur pressé", null, 120, 100, 30, 44, 150, 0.5);
            Osc("Quotidien", "Peint un tableau", "-4 4 90 20 -30 100", "-4 0 100 40 -30 100", 0.6, 6, "crayon");
            Osc("Quotidien", "Photographe à genoux", "30 -10 80 120 70 130 62 -112 52 -104", "32 -12 82 122 72 132 62 -112 52 -104", 1.2, 3);
            Osc("Quotidien", "Pétrit la pâte", "24 16 50 30 44 36 10 -8 -8 -6", "30 20 60 10 54 16 12 -10 -8 -8", 0.5, 8);
            Cles("Quotidien", "Monte un mur de briques", "0:" + S + ";300:40 20 50 10 40 20 40 -70 20 -50;600:10 0 80 30 70 40 10 -8 -8 -4;800:10 2 84 20 74 30 10 -8 -8 -4;1000:10 0 80 30 70 40 10 -8 -8 -4;1300:" + S);
            Cles("Quotidien", "Goûte et approuve", "0:" + S + ";400:0 8 60 125 -10 12 6 0 -6 0;900:0 12 64 130 -10 12 6 0 -6 0;1200:-6 -8 120 60 -10 12 6 0 -6 0;1700:-6 -8 124 80 -10 12 6 0 -6 0;2000:" + S);
            Osc("Quotidien", "Taille une haie", "0 -6 110 20 100 30", "0 -6 100 50 90 60", 0.3, 10);
            Pas("Marche sur la Lune", 26, 40, 20, 20, 0, 22, 45, 1.6);
            Pas("Marche avec des palmes", 14, 70, 10, 10, -6, 0, 30, 0.9);
            PasAvec("Détective à la loupe", null, 70, 60, 14, 24, 24, 1.3, 26, 20);
            Fixe("Émotions", "Pose de super-héros", "-8 -12 -35 105 -45 112 12 0 -12 0", 4);
        }

        // ------------------------------------------------------------ quinzième fournée : l'écran, les jeux de la récré

        static void Quinzieme()
        {
            Osc("Quotidien", "Nettoie l'écran de l'intérieur", "-4 -8 150 20 -8 12", "-4 -8 110 60 -8 12", 0.3, 10);
            Bruit(Osc("Gestes", "Toque à l'écran", "6 0 90 60 -8 12", "6 0 96 20 -8 12", 0.25, 8), "coup", 0.25);
            Cles("Quotidien", "Range ses icônes", "0:" + S + ";300:10 6 100 10 -10 12 10 -6 -8 -4;600:10 6 60 40 -10 12 10 -6 -8 -4 0 0 8;900:10 6 100 10 -10 12 10 -6 -8 -4;1200:10 6 60 40 -10 12 10 -6 -8 -4 0 0 -8;1500:" + S);
            Osc("Quotidien", "Attend que ça charge", "-4 6 -35 105 -45 112 6 0 -6 0", "-4 10 -35 105 -45 112 6 0 14 -10", 0.5, 6);
            Cles("Émotions", "Écran bleu : panique", "0:" + S + ";200:-10 -16 150 30 -150 -30 10 -10 -10 -10 8;600:-8 -10 140 40 -140 -40 8 -6 -8 -6;900:10 20 100 150 96 154 6 0 -6 0;1700:12 24 102 152 98 156 6 0 -6 0;2100:" + S, "exclam");
            Osc("Gestes", "Fait défiler la page", "0 4 90 30 -8 12", "0 8 60 20 -8 12", 0.4, 8);
            Cles("Gestes", "Copier-coller", "0:" + S + ";300:6 4 60 20 -10 12 8 -4 -8 -4;500:6 4 60 60 -10 12 8 -4 -8 -4;800:-4 0 120 60 -10 12 6 0 -6 0;1100:6 4 100 10 -10 12 8 -4 -8 -4;1400:" + S);
            Osc("Gestes", "Dirige une chorale", "0 -6 120 40 -120 -40", "0 -2 90 60 -90 -60", 0.6, 8, "note");
            Osc("Gestes", "Beatbox", "0 0 100 150 -8 12 8 -6 -8 -6", "4 6 100 150 -8 12 10 -12 -6 -10", 0.25, 12, "note");
            Osc("Quotidien", "Assis sur un bloc, joue de la batterie", "6 6 70 60 50 100 80 -80 74 -76 22", "6 6 50 100 70 60 80 -80 74 -76 22", 0.25, 16, "assise");
            Cles("Combat", "Casse une planche", "0:" + G + ";300:-10 -8 160 20 55 110 14 -15 -14 -10;450:30 14 40 0 50 115 30 -44 -14 -20;700:30 14 40 0 50 115 30 -44 -14 -20;1000:" + G);
            Cles("Quotidien", "Joue à la marelle", "0:" + S + ";150:" + Cr + ";300:0 0 20 20 -20 20 4 -30 30 -100 16;450:0 0 20 20 -20 20 4 -10 30 -100;600:0 0 20 20 -20 20 4 -30 30 -100 16;750:0 0 30 20 -30 20 20 -20 -20 -20;900:" + S);
            Osc("Quotidien", "Compte pour cache-cache", "20 30 110 150 100 156 6 0 -6 0", "22 34 112 152 102 158 6 0 -6 0", 0.8, 5);
            Osc("Quotidien", "Joue aux billes", "40 20 50 20 30 30 62 -112 52 -104", "40 20 60 0 30 30 62 -112 52 -104", 0.5, 5);
            Osc("Quotidien", "Fait voler un cerf-volant", "-10 -20 150 20 140 30 10 -6 -10 -6 0 0 4", "-14 -24 160 10 150 20 12 -10 -10 -8 0 0 -4", 0.9, 5);
            Osc("Quotidien", "Souffle des bulles", "0 -6 100 140 -8 12", "0 -10 104 120 -8 12", 1.0, 4);
        }

        // ------------------------------------------------------------ seizième fournée : sports d'équipe, orchestre, personnages, petites bêtes

        static void Seizieme()
        {
            // --- sports d'équipe et de combat
            Bruit(Cles("Sport", "Dunk", "0:" + S + ";200:" + Cr + ";450:-6 -12 172 6 -20 20 20 -30 -10 -40 56;600:14 10 120 30 -20 20 30 -50 0 -40 50;800:" + Cr + ";1000:" + S), "coup", 0.6);
            Cles("Sport", "Essai de rugby", "0:" + S + ";200:30 10 60 20 50 30 40 -50 -20 -20;420:0 0 165 20 170 10 -15 0 -12 0 30 58;650:" + Ventre + ";1300:" + Ventre + ";1600:" + Cr + ";1850:" + S);
            Osc("Sport", "Mêlée de rugby", "55 -30 70 20 60 30 50 -60 -30 -20", "58 -32 74 16 64 26 58 -72 -36 -28", 0.5, 8);
            Bruit(Cles("Sport", "Tir de hockey", "0:" + S + ";300:24 12 -30 20 -50 30 24 -34 -20 -12;480:34 10 70 10 50 20 44 -54 -30 -6 0 0 6;800:30 8 100 0 80 10 40 -40 -30 -8 0 0 6;1100:" + S), "swish", 0.4);
            const string sumo = "10 0 40 70 -40 -70 50 -70 -50 -70";
            Bruit(Cles("Sport", "Sumo : frappe le sol", "0:" + S + ";300:" + sumo + ";700:-10 0 40 70 -40 -70 100 -30 -44 -60;900:" + sumo + ";1300:" + sumo + ";1700:30 0 40 70 -40 -70 44 -60 -100 -30;1900:" + sumo + ";2300:" + S), "coup", 0.39);
            Cles("Combat", "Prise de judo", "0:" + G + ";250:10 0 80 30 70 40 20 -20 -20 -10;500:50 20 60 60 40 80 40 -60 -30 -10 0 0 4;750:74 30 30 20 20 30 50 -70 -20 -10;1050:" + G);
            Bruit(Cles("Sport", "Tacle glissé", "0:" + S + ";200:20 10 20 40 -20 40 30 -40 -20 -20;450:-50 -10 -30 20 -60 20 84 -6 30 -100 0 0 14;850:-54 -10 -30 20 -60 20 88 -4 34 -104 0 0 20;1150:" + Cr + " 0 0 10;1400:" + S), "glisse", 0.3);
            Ralenti("Dunk", "Essai de rugby", "Tacle glissé", "Roulade d'esquive", "Flip arrière groupé", "Saut de main", "Saut écart");
            foreach (string[] serie in new[]
            {
                new[] { "Dribble", "Dunk" }, new[] { "Dribble", "Tir au panier" }, new[] { "Dribble du pied", "Tir au but" }, new[] { "Tacle glissé", "Dribble du pied" },
                new[] { "Service de tennis", "Revers de tennis" }, new[] { "Swing de golf", "Putt de golf" }, new[] { "Manchette de volley", "Smash de volley" }, new[] { "Mêlée de rugby", "Essai de rugby" },
            })
                Suite("Sport", serie);

            // --- personnages
            PasAvec("Vampire drapé dans sa cape", null, 110, 140, 26, 30, 70, 0.8, 8);
            Pas("Chevalier en armure", 20, 20, 16, 4, 0, 2, 40, 1.1);
            PasAvec("Chercheur de trésor, pelle sur l'épaule", null, 70, 150, 24, 34, 60, 1.0, 4);
            Osc("Quotidien", "Compte son trésor", "30 20 50 40 30 60 62 -112 52 -104", "30 24 30 60 50 40 62 -112 52 -104", 0.5, 6);
            Bruit(Cles("Gestes", "Lance un sort", "0:" + S + ";300:-10 -10 165 20 -30 40 6 0 -6 0;550:-12 -12 170 -10 -30 40 6 0 -6 0;750:12 4 92 0 -30 40 14 -14 -12 -8;1200:12 4 96 4 -30 40 14 -14 -12 -8;1500:" + S), "energie", 0.5);

            // --- petites bêtes
            Bruit(Cles("Émotions", "Chasse un moustique", "0:" + S + ";250:-4 -14 150 20 140 30 6 0 -6 0;350:-4 -14 146 40 144 44 6 0 -6 0;600:10 10 60 30 50 40 10 -8 -8 -4;700:10 10 56 50 54 54 10 -8 -8 -4;1000:-6 -6 110 110 -10 12 6 0 -6 0;1150:-6 -2 112 130 -10 12 6 0 -6 0;1500:" + S), "pop", 0.23);
            Anim abeille = Pas("Poursuivi par une abeille", 50, 100, 0, 0, 16, 6, 280, 0.36);
            Func<double, double[]> pasAbeille = abeille.Pose;
            abeille.Pose = t => { double[] p = pasAbeille(t); double w = Math.Sin(4 * Math.PI * t); p[I.Ep1] = 160 + 20 * w; p[I.Co1] = 40 + 30 * w; p[I.Ep2] = 150 - 20 * w; p[I.Co2] = 50 - 30 * w; return p; };
            Bruit(Cles("Émotions", "Voit une araignée", "0:" + S + ";150:-20 -20 120 40 -120 -40 20 -30 -20 -30 16 0 -8;450:-14 -10 100 60 -100 -60 14 -20 -14 -20 0 0 -8;900:-10 -6 60 120 50 130 12 -20 -6 -14 0 0 -8;1200:0 10 10 12 -10 12 80 -90 -6 0 0 0 -4;1350:10 14 10 12 -10 12 20 -10 -6 0;1700:" + S, "exclam"), "coup", 0.79);

            // --- dehors
            Osc("Quotidien", "Pellette la neige", "34 14 40 20 30 30 34 -44 -10 -10", "-8 -6 120 40 110 50 10 -6 -8 -4", 0.9, 5);
            Osc("Quotidien", "Ratisse les feuilles", "14 10 70 20 50 60 16 -12 -14 -8", "20 12 40 50 30 90 22 -22 -14 -10", 0.7, 6);
            Fixe("Quotidien", "Bain de soleil", "0 10 150 140 154 136 15 0 40 -70 0 -75", 4);
            Osc("Quotidien", "Arrose le gazon au jet", "-6 0 80 10 70 20 10 -6 -10 -6 0 0 4", "-6 0 100 10 90 20 10 -6 -10 -6 0 0 -4", 0.8, 5);
            Osc("Quotidien", "Gonfle un ballon", "0 -4 100 140 96 144 6 0 -6 0", "-8 -14 104 136 100 140 6 0 -6 0", 1.0, 4);

            // --- l'orchestre
            Osc("Gestes", "Joue de la harpe", "6 4 100 40 80 60", "6 6 80 60 100 40", 0.6, 6, "note");
            Osc("Gestes", "Joue du saxophone", "10 6 60 100 40 80 8 -6 -8 -4", "-6 -10 64 104 44 84 6 0 -6 0", 1.0, 5, "note");
            Bruit(Osc("Gestes", "Joue des cymbales", "0 -6 150 10 30 10", "0 0 90 30 86 34", 0.6, 6), "coup", 0.5);
            Osc("Gestes", "Joue du xylophone", "10 10 70 40 50 60", "10 10 50 60 70 40", 0.2, 14, "note");
            Osc("Gestes", "Joue de la contrebasse", "4 6 115 95 60 30", "4 8 118 100 70 50", 0.5, 8, "note");
            Osc("Gestes", "Joue du triangle", "0 -4 110 60 80 60", "0 -4 110 60 90 30", 0.5, 6, "note");

            // --- fêtes, cuisine, sieste
            Bruit(Cles("Quotidien", "Allume un pétard", "0:" + S + ";300:" + Cr + ";700:" + Cr + ";900:-10 0 20 20 -20 20 -20 -10 20 -30 0 0 -8;1100:-8 12 130 135 -130 -135 10 -8 -10 -8 0 0 -14;1500:-8 12 130 135 -130 -135 10 -8 -10 -8 0 0 -14;1600:-12 14 134 139 -134 -139 14 -16 -12 -14 8 0 -14;1900:-6 6 60 60 -60 -60 8 -4 -8 -4 0 0 -8;2300:" + S, "exclam"), "pop", 0.68);
            Osc("Quotidien", "Fouette des œufs", "14 12 50 60 60 30 8 -4 -8 -4", "14 12 50 60 66 50 8 -4 -8 -4", 0.15, 20);
            Osc("Émotions", "Ronfle debout", "6 24 10 12 -10 12 6 0 -6 0", "10 32 10 12 -10 12 8 -4 -6 0", 1.6, 4);
            Cles("Émotions", "Ola en solo", "0:" + Cr + ";350:-4 -12 172 4 -172 -4 6 0 -6 0 8;650:" + Cr + ";1000:-4 -12 172 4 -172 -4 6 0 -6 0 12;1300:" + Cr + ";1600:" + S);
        }

        // ------------------------------------------------------------ dix-septième fournée : en route, à table, au cirque, les métiers

        static void DixSeptieme()
        {
            // --- en route
            const string assis = " 90 -90 84 -88";      // assis sur un siège invisible
            Osc("Quotidien", "Conduit une voiture", "-6 0 80 30 70 44" + assis, "-6 0 70 44 80 30" + assis, 0.8, 6);
            Osc("Quotidien", "Fait de la moto", "24 -14 70 20 64 26 80 -100 74 -96", "26 -16 72 26 66 20 82 -102 76 -98", 0.3, 12);
            Anim trottinette = Pas("File en trottinette", 30, 20, 0, 0, 8, 0, 200, 0.7, 1);
            Func<double, double[]> pasTrottinette = trottinette.Pose;
            trottinette.Pose = t => { double[] p = pasTrottinette(t); p[I.Ha1] = 8; p[I.Ge1] = -12; return p; };      // un pied reste sur la planche, l'autre pousse
            Cles("Émotions", "Rate son train", "0:" + S + ";200:14 0 100 0 -40 60 40 -60 -30 -10 0 0 8;500:16 0 110 0 -40 60 -30 -10 40 -60 0 0 16;900:6 -6 120 0 -10 12 10 -6 -8 -4 0 0 18;1500:12 24 10 10 -10 10 8 -6 -8 -6 0 0 18;2100:12 26 10 10 -10 10 8 -6 -8 -6 0 0 10;2400:" + S);
            PasAvec("Tire sa valise à roulettes", null, -40, 10, 22, 30, 60, 1.0, 4);
            Cles("Sport", "Descend en luge", "0:-30 10 40 20 30 30 80 -30 74 -26;400:-34 12 44 16 34 26 84 -34 78 -30;800:-30 10 40 20 30 30 80 -30 74 -26;1200:-34 12 44 16 34 26 84 -34 78 -30;1600:-30 10 40 20 30 30 80 -30 74 -26;2000:-34 12 44 16 34 26 84 -34 78 -30;2400:-30 10 40 20 30 30 80 -30 74 -26", null, 170);
            Pas("Poursuit les mouettes", 44, 90, 0, 0, 12, 6, 220, 0.4, 3);

            // --- à table
            Osc("Quotidien", "Mange une part de pizza", "0 8 110 130 -8 12", "0 -10 120 110 -8 12", 0.9, 4);
            Osc("Quotidien", "Croque dans un burger", "0 6 100 140 96 144", "4 12 104 146 100 150", 0.6, 6);
            Osc("Quotidien", "Lèche une glace", "0 4 100 130 -8 12", "0 10 104 138 -8 12", 0.5, 6);
            Osc("Quotidien", "Aspire des spaghettis", "6 14 100 140 60 60", "4 4 104 146 60 60", 0.5, 6);
            Bruit(Cles("Quotidien", "Fait une bulle de chewing-gum", "0:" + S + ";600:-4 -10 10 12 -10 12 6 0 -6 0;1400:-8 -16 10 12 -10 12 6 0 -6 0;1500:-14 -6 100 60 -100 -60 10 -8 -10 -8;1900:0 6 110 140 -8 12 6 0 -6 0;2300:" + S), "pop", 0.62);
            const string feu1 = "-10 -10 110 120 -110 -120 10 -10 -10 -10 6", feu2 = "-10 -10 110 150 -110 -150 10 -10 -10 -10";
            Cles("Émotions", "Croque un piment", "0:" + S + ";300:0 8 100 140 -10 12 6 0 -6 0;700:0 8 100 140 -10 12 6 0 -6 0;900:" + feu1 + ";1050:" + feu2 + ";1200:" + feu1 + ";1350:" + feu2 + ";1500:" + feu1 + ";1650:" + feu2 + ";2000:" + S, "exclam");
            Bruit(Cles("Quotidien", "Ouvre une canette", "0:" + S + ";300:6 10 60 80 50 90 6 0 -6 0;500:6 10 60 80 60 60 6 0 -6 0;700:-8 -6 60 80 50 90 6 0 -6 0;1000:-10 -24 70 135 -10 12 6 0 -6 0;1600:-12 -28 74 140 -10 12 6 0 -6 0;1900:" + S), "pop", 0.26);

            // --- au cirque
            Bruit(Osc("Quotidien", "Dompteur de lions", "-6 0 150 30 90 0 14 -10 -12 -8", "6 0 60 10 94 4 18 -16 -12 -8", 0.6, 6), "swish", 0.4);
            Cles("Émotions", "Tarte à la crème en pleine figure", "0:" + S + ";300:-20 -20 60 60 -60 -60 10 -6 -10 -6 0 0 -6;700:-22 -24 60 60 -60 -60 10 -6 -10 -6 0 0 -6;900:0 0 120 140 -120 -140 6 0 -6 0;1300:0 4 100 150 -100 -150 6 0 -6 0;1700:-6 -8 150 20 -150 -20 6 0 -6 0 6;2100:" + S);
            const string canon = "0 0 172 5 176 0 4 0 -4 0";      // tendu comme un boulet
            Bruit(Cles("Acrobaties", "Homme-canon", "0:" + Cr + ";300:" + Boule + ";500:" + canon + " 70 60;800:" + canon + " 96 90;1100:" + canon + " 60 120;1350:" + Boule + " 20 270;1550:" + Cr + " 0 360;1800:" + S + " 0 360"), "energie", 0.2);
            Osc("Acrobaties", "Trapéziste", "-20 0 170 0 174 0 30 -10 24 -10 30 -20", "20 0 170 0 174 0 -30 -10 -36 -10 30 20", 1.2, 4);
            Bruit(Cles("Quotidien", "Cracheur de feu", "0:" + S + ";300:-6 -14 70 135 -10 12 6 0 -6 0;700:-16 -24 70 135 -10 12 6 0 -6 0;900:16 6 100 60 -30 20 14 -12 -12 -6;1500:18 8 104 56 -30 20 14 -12 -12 -6;1800:" + S), "energie", 0.5);
            Osc("Sport", "Monocycle", "0 0 90 0 -90 0 60 -90 20 -30 14 0 4", "6 0 80 10 -100 -10 20 -30 60 -90 14 0 -4", 0.5, 10);
            Bruit(Cles("Acrobaties", "Fusée : décollage", "0:" + S + ";300:" + Cr + ";500:24 5 170 0 174 0 64 -116 54 -108;700:22 5 172 0 176 0 62 -112 52 -104;900:0 0 176 0 178 0 2 0 -2 0 70;1300:0 0 176 0 178 0 2 0 -2 0 98;1700:0 0 150 20 -150 -20 10 -10 -10 -10 50;1900:" + Cr + ";2100:" + S), "energie", 0.38);
            Cles("Acrobaties", "Saut en parachute", "0:" + S + ";200:" + Cr + ";450:0 0 120 20 -120 -20 -30 -30 -60 -30 70 80;900:0 0 120 20 -120 -20 -30 -30 -60 -30 90 80;1200:0 -6 160 20 -160 -20 10 -10 -10 -10 80;2000:0 -6 160 20 -160 -20 10 -10 -10 -10 20;2300:" + Cr + ";2500:" + S);
            Ralenti("Homme-canon", "Fusée : décollage", "Saut en parachute");
            foreach (string[] numero in new[] { new[] { "Funambule", "Salue le public" }, new[] { "Jongle", "Salue le public" }, new[] { "Homme-canon", "Salue le public" }, new[] { "Tour de magie", "Salue le public" }, new[] { "Claquettes", "Salue le public" } })
                Suite("Acrobaties", numero);

            // --- danses et jeux
            Fixe("Danses", "Ballet : arabesque", "30 -30 100 0 -100 0 0 0 -90 0", 3);
            Cles("Danses", "Ballet : entrechat", "0:" + S + ";150:10 4 20 20 -20 20 30 -50 24 -46;350:0 -6 60 60 -60 -60 10 0 -10 0 40;450:0 -6 60 60 -60 -60 -10 0 10 0 46;550:0 -6 60 60 -60 -60 10 0 -10 0 44;650:0 -6 60 60 -60 -60 -10 0 10 0 36;800:10 4 20 20 -20 20 30 -50 24 -46;1000:" + S, "note");
            Osc("Danses", "Pas de salsa", "0 0 60 90 40 100 14 -14 -4 -4 0 0 5", "0 0 40 100 60 90 -4 -4 14 -14 0 0 -5", 0.5, 10, "note");
            Cles("Danses", "Tango : trois pas et un renversé", "0:" + S + ";300:0 0 90 20 60 80 20 -10 -10 -4 0 0 6;600:0 0 90 20 60 80 -10 -4 20 -10 0 0 12;900:0 0 90 20 60 80 20 -10 -10 -4 0 0 18;1300:-30 -20 110 10 60 80 30 -40 -30 -4 0 0 18;1800:-34 -24 114 6 60 80 32 -44 -32 -4 0 0 18;2200:" + S, "note");
            Osc("Combat", "Capoeira : ginga", "14 0 100 60 -40 40 50 -60 -40 -10 0 0 6", "14 0 -40 40 100 60 -40 -10 50 -60 0 0 -6", 0.9, 6);
            Fixe("Émotions", "T-pose", "0 0 90 0 -90 0 4 0 -4 0", 4);
            Cles("Quotidien", "Joue aux échecs", "0:" + S + ";400:10 16 70 140 -10 12 6 0 -6 0;1400:12 20 72 144 -10 12 6 0 -6 0;1700:10 8 70 20 -10 12 8 -4 -8 -4;1900:10 8 60 30 -10 12 8 -4 -8 -4;2200:" + S, "question");
            Osc("Quotidien", "Distribue les cartes", "6 6 60 60 40 80", "6 6 96 10 40 80", 0.3, 10);
            Osc("Quotidien", "Joue au baby-foot", "10 8 60 40 50 60 8 -4 -8 -4 0 0 3", "10 8 50 60 60 40 8 -4 -8 -4 0 0 -3", 0.2, 14);
            Osc("Quotidien", "Joue au flipper", "8 6 50 50 46 54 8 -4 -8 -4 0 0 2", "8 6 50 70 46 34 8 -4 -8 -4 0 0 -2", 0.18, 16);
            Osc("Émotions", "Chanteur d'opéra", "-8 -14 100 20 -30 40 6 0 -6 0", "-14 -26 130 10 -60 30 8 -4 -8 -4", 1.4, 3, "note");
            Bruit(Cles("Émotions", "Eurêka !", "0:" + S + ";500:6 16 70 140 -10 12 6 0 -6 0;1300:8 20 72 144 -10 12 6 0 -6 0;1500:-8 -14 170 0 -10 12 6 0 -6 0 14;1800:-8 -14 174 6 -10 12 6 0 -6 0;2200:" + S, "exclam"), "tada", 0.66);

            // --- sciences et métiers
            Osc("Quotidien", "Regarde au microscope", "40 30 60 80 30 40 10 -8 -8 -4", "42 34 64 84 34 50 10 -8 -8 -4", 1.2, 4);
            Osc("Quotidien", "Observe au télescope", "-10 -24 120 110 100 60", "-12 -28 122 112 104 64", 1.6, 3);
            Osc("Quotidien", "Prend son pouls", "0 10 60 100 50 110", "0 12 62 102 52 112", 1.0, 4);
            Osc("Quotidien", "Se met de la crème solaire", "0 6 120 150 40 60", "0 10 60 110 110 150", 1.0, 4);
            Osc("Quotidien", "Docteur au stéthoscope", "10 10 90 20 60 120", "12 12 94 30 62 124", 1.0, 4);
            Osc("Quotidien", "Boulanger : enfourne le pain", "20 6 60 20 50 30 20 -20 -14 -8", "10 2 96 0 86 10 30 -30 -20 -6 0 0 6", 0.9, 5);
            Osc("Quotidien", "Coiffeur aux ciseaux", "0 -4 130 60 110 90", "0 -4 126 80 114 70", 0.3, 10);
            Osc("Quotidien", "Plombier sous l'évier", "0 10 100 30 110 20 15 0 40 -70 0 -75", "0 10 110 20 100 30 15 0 40 -70 0 -75", 0.4, 10);
            Osc("Quotidien", "Mécanicien : serre un boulon", "20 10 70 30 60 40 16 -12 -14 -8", "24 12 60 70 50 80 18 -16 -14 -8", 0.5, 8);
            Osc("Quotidien", "Caissier : scanne les articles", "6 6 50 60 80 20", "6 6 80 20 50 60", 0.5, 8);
            Cles("Quotidien", "Ferre un gros poisson", "0:-6 0 70 30 60 40 10 -6 -10 -6;600:-6 0 72 34 62 44 10 -6 -10 -6;800:10 6 80 20 70 30 20 -20 -14 -8 0 0 6;1000:-24 -10 110 90 100 100 30 -40 -20 -6 0 0 -4;1300:-30 -14 120 100 110 110 34 -46 -22 -6 0 0 -6;1700:-10 -10 150 30 140 40 8 -4 -8 -4;2100:" + S);
            Osc("Quotidien", "Perce un mur à la perceuse", "6 0 92 6 80 40 14 -10 -12 -6", "7 1 93 7 81 41 15 -11 -12 -7", 0.06, 40);
            Osc("Quotidien", "Visse au tournevis", "6 4 90 30 -8 12", "6 4 90 60 -8 12", 0.3, 10);
            PasAvec("Facteur en tournée", null, 60, 90, 24, 34, 80, 0.8, 4);
        }

        // ------------------------------------------------------------ dix-huitième fournée : des idées de mouvements vues dans des dessins animés de stickmen
        // (parkour, physique, jeux d'arcade, cuisine, concert, combat). Seulement les mouvements, refaits ici à notre façon.

        static void DixHuitieme()
        {
            // --- parkour
            Bruit(Cles("Sport", "Glisse sous une barre basse", "0:" + S + ";200:14 0 -40 20 60 30 40 -60 -30 -10;380:-55 -8 -60 10 -50 10 82 -4 30 -70 0 0 8;800:-60 -8 -64 10 -54 10 86 -4 34 -74 0 0 14;1050:" + Cr + " 0 0 8;1300:" + S), "glisse", 0.3);
            const string unPied = " 18 -26 64 -104";      // posé sur un seul pied, l'autre genou levé
            Cles("Acrobaties", "Saut de précision sur un bloc", "0:" + S + ";200:" + Cr + ";420:-4 -6 150 20 -150 -20 30 -40 20 -60 44;640:10 4 100 0 -100 0" + unPied + ";760:14 6 160 0 -40 0" + unPied + ";880:6 2 40 0 -160 0" + unPied + ";1000:14 6 160 0 -40 0" + unPied + ";1150:6 2 90 0 -90 0 10 -10 30 -40;1500:" + S);
            Osc("Acrobaties", "Sautille de piquet en piquet", "0 -4 90 10 -90 -10 20 -30 -14 -20 14", "0 -4 96 0 -84 0 -6 -20 24 -34 0", 0.45, 8);
            Cles("Acrobaties", "Grimpe des marches quatre à quatre", "0:" + S + ";200:20 0 -40 30 60 30 70 -90 -20 -10 10;400:20 0 60 30 -40 30 -20 -10 70 -90 22;600:20 0 -40 30 60 30 70 -90 -20 -10 34;800:20 0 60 30 -40 30 -20 -10 70 -90 46;1000:-6 -14 175 5 -20 20 6 0 -6 0 46;1400:-6 -14 175 5 -20 20 6 0 -6 0 40;1700:" + S);
            Cles("Acrobaties", "Saute de rondin en rondin", "0:" + S + ";150:" + Cr + ";350:-4 -6 120 20 -120 -20 30 -40 20 -50 30;550:10 4 100 0 -100 0 20 -30 10 -20;700:14 6 140 0 -60 0 20 -30 10 -20;850:" + Cr + ";1050:-4 -6 120 20 -120 -20 30 -40 20 -50 30;1250:10 4 100 0 -100 0 20 -30 10 -20;1400:6 2 60 0 -140 0 20 -30 10 -20;1700:" + S);

            // --- la physique s'en mêle
            Osc("Acrobaties", "Se balance au bout d'une corde", "0 0 176 0 178 0 10 -20 4 -20 40 -25", "0 0 176 0 178 0 -10 -10 -16 -10 40 25", 1.6, 4);
            Osc("Acrobaties", "À califourchon sur une fusée", "0 0 150 30 70 20 80 -100 76 -96 30", "4 4 170 60 74 24 84 -104 80 -100 38", 0.6, 8);
            Cles("Quotidien", "Lâche une pomme et la regarde tomber", "0:" + S + ";400:0 0 90 0 -10 12 6 0 -6 0;900:0 6 90 0 -10 12 6 0 -6 0;1000:0 20 80 30 -10 12 6 0 -6 0;1500:4 34 30 40 -10 12 6 0 -6 0;2000:2 10 10 12 -10 12 6 0 -6 0;2300:-4 -6 60 140 -10 12 6 0 -6 0;2700:" + S, "question");
            Bruit(Cles("Émotions", "Esquive un doigt géant", "0:" + S + ";300:-6 -24 30 20 -30 20 6 0 -6 0;700:-8 -28 30 20 -30 20 6 0 -6 0;850:30 10 100 60 -100 -60 60 -100 20 -60 0 0 -18;1050:" + Boule + " 0 -90 -30;1300:" + Cr + " 0 -360 -30;1500:-6 -10 160 100 -10 12 6 0 -6 0 0 -360 -24;1800:-6 -10 170 120 -10 12 6 0 -6 0 0 -360 -12;2200:" + S + " 0 -360", "exclam"), "coup", 0.42);
            Osc("Émotions", "Médite en lévitation", "0 6 40 40 30 50 70 -150 60 -140 14", "0 2 42 40 32 50 70 -150 60 -140 24", 2.2, 3);

            // --- jeux, cuisine, scène
            Cles("Quotidien", "Fait ses achats chez le marchand", "0:" + S + ";400:6 4 92 0 -10 12 6 0 -6 0;800:6 4 100 10 -10 12 6 0 -6 0;1200:6 10 60 110 50 120 6 0 -6 0;1600:6 12 62 114 54 112 6 0 -6 0;2000:6 4 70 20 -10 12 8 -4 -8 -4;2400:" + S);
            Osc("Quotidien", "Joue sur une borne d'arcade", "10 6 70 40 60 70 8 -4 -8 -4", "12 8 70 60 64 60 14 -10 -8 -4 4", 0.25, 16);
            Cles("Quotidien", "Empile des crêpes", "0:" + S + ";300:20 10 70 10 60 20 10 -10 -10 -6;500:14 6 80 0 70 10 10 -8 -8 -4;800:6 0 100 0 90 10 8 -4 -8 -4;1100:0 -8 130 0 120 10 6 0 -6 0;1400:-4 -16 160 0 150 10 6 0 -6 0 6;1800:" + S);
            Osc("Quotidien", "Mange assis à table", "6 8 60 125 50 60 80 -80 74 -76 22", "6 12 70 140 50 60 80 -80 74 -76 22", 0.6, 6, "assise");
            Osc("Quotidien", "Verse du sirop", "4 10 100 40 80 20", "6 14 110 80 84 40", 1.0, 4);
            Cles("Quotidien", "Ouvre un coffre et fouille dedans", "0:" + S + ";300:40 20 60 20 50 30 40 -60 -20 -20;500:30 10 120 20 50 30 30 -40 -20 -20;800:50 30 40 40 30 50 40 -60 -20 -20;1000:52 32 30 60 36 40 40 -60 -20 -20;1200:50 30 40 40 30 50 40 -60 -20 -20;1400:52 32 30 60 36 40 40 -60 -20 -20;1700:-6 -14 172 0 -150 -20 6 0 -6 0 8;2100:" + S, "exclam");
            Anim pizza = Pas("Porte une pizza géante au-dessus de la tête", 18, 26, 0, 0, -4, 0, 50, 1.0);
            Func<double, double[]> pasPizza = pizza.Pose;
            pizza.Pose = t => { double[] p = pasPizza(t); p[I.Ep1] = 165; p[I.Co1] = 30; p[I.Ep2] = 160; p[I.Co2] = 36; return p; };
            Osc("Quotidien", "Tapote des blocs à deux baguettes", "30 10 60 30 40 60 62 -112 52 -104", "30 10 40 60 60 30 62 -112 52 -104", 0.2, 14, "note");
            Osc("Émotions", "Trac sur scène", "10 14 70 140 -30 20 10 -14 -10 -14", "11 15 72 142 -32 22 4 -8 -4 -8", 0.1, 30);
            const string touche = " 0 -4 30 60 -30 60 ";
            Cles("Danses", "Joue du piano géant avec les pieds", "0:" + S + ";250:" + touche + "50 -60 -6 0 6 0 -20;500:" + touche + "6 0 -6 0 0 0 -20;750:" + touche + "-6 0 50 -60 6 0 0;1000:" + touche + "6 0 -6 0 0 0 0;1250:" + touche + "50 -60 -6 0 6 0 20;1500:" + touche + "6 0 -6 0 0 0 20;1750:" + touche + "-6 0 50 -60 6 0 10;2000:" + S, "note");

            // --- combat
            const string arme = "-6 0 40 120 55 110 14 -15 -14 -10", jette = "14 0 100 0 55 110 22 -22 -20 -6 0 0 4";
            Bruit(Cles("Combat", "Lance trois shurikens d'affilée", "0:" + G + ";150:" + arme + ";250:" + jette + ";400:" + arme + ";500:" + jette + ";650:" + arme + ";750:" + jette + ";1100:" + G), "swish", 0.2);
            PasAvec("Charge, l'épée levée", "epee", 160, 20, 46, 100, 260, 0.4, 16);

            // --- objets de Minecraft
            const string F = "Minecraft";
            Osc(F, "Propose un lingot d'or", "6 6 92 0 -8 12", "6 10 88 6 -8 12", 0.9, 4, "item:gold_ingot");
            Bruit(Osc(F, "Creuse sous ses pieds à la pioche", "40 20 170 20 -10 12 62 -112 52 -104", "60 30 40 40 -10 12 62 -112 52 -104", 0.5, 8, "outil:iron_pickaxe"), "coup", 0.45);
            Osc(F, "Brandit son épée de diamant vers le ciel", "-8 -16 178 0 -30 40 10 -10 -10 -10", "-10 -20 176 6 -30 40 10 -10 -10 -10", 0.9, 4, "outil:diamond_sword");

            Osc("Quotidien", "Lit à plat ventre, les pieds en l'air", "0 -10 165 60 170 60 -15 -100 -12 -60 0 75", "0 -10 165 60 170 60 -15 -60 -12 -100 0 75", 1.0, 5);

            Ralenti("Glisse sous une barre basse", "Saut de précision sur un bloc", "Esquive un doigt géant");
            foreach (string[] serie in new[]
            {
                new[] { "Grimpe des marches quatre à quatre", "Saut de précision sur un bloc" }, new[] { "Sautille de piquet en piquet", "Saut de précision sur un bloc" },
                new[] { "Glisse sous une barre basse", "Saut de précision sur un bloc" }, new[] { "Trac sur scène", "Salue le public" },
                new[] { "Ouvre un coffre et fouille dedans", "Danse de la joie" }, new[] { "Empile des crêpes", "Mange assis à table" },
            })
                Suite(serie[0] == "Trac sur scène" || serie[0] == "Empile des crêpes" ? "Quotidien" : serie[0] == "Ouvre un coffre et fouille dedans" ? "Émotions" : "Acrobaties", serie);
        }

        // ------------------------------------------------------------ dix-neuvième fournée : d'autres idées vues dans des dessins animés de stickmen
        // (bâtons magiques, pluie de flèches, usine, grotte sombre, code). Seulement les mouvements, refaits ici à notre façon.

        static void DixNeuvieme()
        {
            Cles("Combat", "Esquive une pluie de flèches", "0:" + G + ";150:-20 -10 60 100 50 110 30 -40 -20 -10 0 0 -10;300:" + G + ";450:20 10 60 100 50 110 40 -60 -10 -20 0 0 10;600:" + G + ";750:" + Cr
                + ";950:" + G + ";1100:-30 -16 60 100 50 110 20 -30 -30 -20 6 0 -6;1300:" + G);
            Cles("Acrobaties", "Escalade en plantant son épée", "0:" + S + ";300:-4 -6 160 10 40 60 40 -80 -10 -10;600:-4 -6 150 40 60 40 60 -100 10 -40 16;900:-4 -6 165 10 40 60 40 -80 -10 -10 26;1200:-4 -6 150 40 60 40 60 -100 10 -40 40;1500:-6 -10 175 0 -150 -20 6 0 -6 0 40;1900:" + S, "epee");
            Osc("Émotions", "Se recueille, tête baissée", "6 30 30 60 26 64 6 0 -6 0", "6 32 31 62 27 66 6 0 -6 0", 2.0, 3);
            Osc("Gestes", "Fait tournoyer son bâton au-dessus de la tête", "-6 -14 178 0 -10 12 8 0 -8 0", "-8 -18 176 8 -10 12 8 0 -8 0", 0.8, 4, "baton");
            const string vise = "10 0 92 0 88 4 20 -20 -14 -8", recul = "-6 -4 100 0 96 4 14 -10 -20 -6 0 0 -6";
            Bruit(Cles("Combat", "Tire un rayon des deux mains", "0:" + S + ";300:" + vise + ";500:14 2 94 0 90 4 22 -24 -16 -8;700:" + recul + ";1000:" + vise + ";1200:" + recul + ";1500:" + S, "rayon"), "energie", 0.45);
            Pas("Défile au pas cadencé, comme à l'usine", 26, 20, 26, 10, 0, 0, 50, 0.8, robot: true);
            const string prend = "20 10 40 20 30 30 10 -8 -8 -4", pose = "6 0 90 20 80 30 8 -4 -8 -4 0 0 2", attend = "6 4 60 40 50 50 8 -4 -8 -4";
            Cles("Quotidien", "Travaille à la chaîne", "0:" + attend + ";250:" + prend + ";500:" + pose + ";750:" + attend + ";1000:" + prend + ";1250:" + pose + ";1500:" + attend + ";1750:" + prend + ";2000:" + pose + ";2250:" + attend);
            const string fige = " 0 40 60 -30 30 40 -60 -10 -4";
            Cles("Émotions", "Se fige pour ne pas faire de bruit", "0:" + S + ";300:6" + fige + ";1500:6 -10 40 60 -30 30 40 -60 -10 -4;2500:6 10 40 60 -30 30 40 -60 -10 -4;3200:6" + fige + ";3600:" + S);
            Osc("Émotions", "Jette un œil au coin", "-4 0 10 12 -10 12 6 0 -6 0", "30 -20 60 120 20 40 10 -6 -6 0", 1.4, 3);
            Cles("Acrobaties", "Glisse sur le dos dans une pente", "0:" + S + ";250:" + Cr + ";500:0 10 150 20 140 30 15 0 12 0 0 -70 6;1200:0 10 160 10 150 20 15 0 12 0 0 -70 14;1500:" + Cr + " 0 0 8;1800:" + S);
            Osc("Quotidien", "Code sur son ordinateur portable", "6 10 60 80 50 90 6 0 -6 0", "6 12 62 76 52 94 6 0 -6 0", 0.16, 18, "laptop");
            const string envol = "-4 -6 140 10 -140 -10 30 -40 20 -50", pied = "10 4 60 30 -60 -30 40 -60 30 -50";
            Cles("Acrobaties", "Saute de barre en barre d'un diagramme", "0:" + S + ";150:" + Cr + ";350:" + envol + " 46;500:" + pied + " 30;650:" + Cr + " 30;850:" + envol + " 70;1000:" + pied + " 54;1150:" + Cr + " 54;1350:" + envol + " 40;1500:" + pied + " 20;1650:" + Cr + " 20;1900:" + S);
            Osc("Quotidien", "Lit un vieux grimoire à genoux", "20 20 60 100 50 110 70 -110 -10 -80", "20 24 62 104 52 114 70 -110 -10 -80", 1.6, 3, "livre");
            Cles("Émotions", "Fait un vœu à une étoile filante", "0:" + S + ";300:-4 -24 10 12 -10 12 6 0 -6 0;700:-4 -24 150 0 -10 12 6 0 -6 0;1200:-4 -24 150 0 -10 12 6 0 -6 0;1500:4 10 70 120 66 124 6 0 -6 0;2500:4 14 72 124 68 128 6 0 -6 0;2900:" + S, "coeur");
            Osc("Combat", "Fait le guet, l'épée à la main", "10 -10 60 100 50 30 14 -15 -14 -10", "10 10 60 100 50 30 14 -15 -14 -10", 1.6, 3, "epee");

            Ralenti("Esquive une pluie de flèches", "Glisse sur le dos dans une pente");
            foreach (string[] serie in new[]
            {
                new[] { "Escalade en plantant son épée", "Fait tournoyer son bâton au-dessus de la tête" }, new[] { "Se fige pour ne pas faire de bruit", "Sursaute de peur" },
                new[] { "Code sur son ordinateur portable", "Eurêka !" }, new[] { "Jette un œil au coin", "Esquive une pluie de flèches" },
            })
                Suite(serie[0].StartsWith("Code") ? "Quotidien" : serie[0].StartsWith("Escalade") ? "Acrobaties" : "Émotions", serie);
        }

        // ------------------------------------------------------------ vingtième fournée : fêtes d'hiver, jeux du parc, salle de sport, gags, danses du monde

        static void Vingtieme()
        {
            // --- fêtes d'hiver
            Cles("Quotidien", "Décore le sapin", "0:" + S + ";300:0 -6 120 30 -10 12 6 0 -6 0;600:4 0 100 20 -10 12 8 -4 -8 -4;900:-4 -12 150 20 -10 12 6 0 -6 0;1200:24 12 70 20 -10 12 20 -30 -10 -10;1500:-6 -16 170 10 -10 12 6 0 -6 0 8;1900:" + S);
            Osc("Quotidien", "Accroche une guirlande", "-4 -14 150 20 150 40 6 0 -6 0 0 0 -6", "-4 -14 160 10 140 50 6 0 -6 0 0 0 6", 1.2, 4);
            Osc("Quotidien", "Emballe un cadeau", "30 20 60 60 50 80 20 -20 -14 -8", "30 20 50 80 60 60 20 -20 -14 -8", 0.5, 8);
            PasAvec("Tire un traîneau dans la neige", null, -30, 20, 30, 40, 55, 1.1, 22);
            Cles("Quotidien", "Boit un chocolat chaud", "0:" + S + ";300:0 10 60 120 56 124 6 0 -6 0;900:0 10 62 124 58 128 6 0 -6 0;1200:-6 -10 70 135 66 138 6 0 -6 0;1800:-8 -14 72 138 68 140 6 0 -6 0;2200:" + S);
            Osc("Émotions", "Attrape des flocons avec la langue", "-10 -30 30 20 -30 20 6 0 -6 0", "-12 -34 34 24 -34 24 10 -10 -10 -10 8", 0.5, 8);
            Cles("Quotidien", "Met son écharpe", "0:" + S + ";300:0 4 120 140 -10 12 6 0 -6 0;600:0 4 100 150 -100 -150 6 0 -6 0;900:0 4 130 120 -130 -120 6 0 -6 0;1200:0 4 100 150 -100 -150 6 0 -6 0;1500:" + S);
            Cles("Quotidien", "Enfile ses bottes", "0:" + S + ";300:30 20 40 30 30 40 10 0 70 -100;800:34 22 30 50 20 60 10 0 76 -110;1100:" + S + ";1400:30 20 40 30 30 40 70 -100 -10 0;1900:34 22 30 50 20 60 76 -110 -10 0;2200:" + S);
            Osc("Quotidien", "Fait rouler une grosse boule de neige", "40 10 60 20 50 30 40 -60 -20 -10", "40 10 60 20 50 30 -20 -10 40 -60", 0.6, 8);
            Cles("Émotions", "Compte à rebours du Nouvel An", "0:" + S + ";400:0 0 110 100 -10 12 6 0 -6 0;800:0 0 110 70 -10 12 6 0 -6 0;1200:0 0 110 40 -10 12 6 0 -6 0;1600:" + Cr + ";1850:-4 -14 172 4 -172 -4 6 0 -6 0 50;2200:" + Cr + ";2500:" + S, "exclam");
            Osc("Gestes", "Souffle dans un sifflet de fête", "0 -6 100 140 -8 12", "0 -10 104 136 -8 12", 0.5, 6);
            PasAvec("Porte une hotte pleine de cadeaux", null, 160, 150, 20, 30, 45, 1.2, 12);
            Osc("Émotions", "Chante des chants de fêtes", "0 -6 60 110 56 114 6 0 -6 0 0 0 -4", "0 -10 60 110 56 114 6 0 -6 0 0 0 4", 1.2, 4, "note");

            // --- jeux du parc
            Osc("Quotidien", "Se balance sur une balançoire", "0 0 160 10 156 14 80 -100 76 -96 30 -20", "0 0 160 10 156 14 90 -20 86 -16 30 25", 1.4, 4);
            Cles("Acrobaties", "Descend le toboggan", "0:" + S + ";300:" + Cr + ";500:-20 0 150 20 140 30 80 -10 76 -6 40 0 -10;1000:-20 0 160 10 150 20 84 -6 80 -4 10 0 10;1300:" + Cr + " 0 0 6;1600:" + S);
            Osc("Sport", "Saute à l'élastique", "0 0 30 20 -30 20 30 -10 -30 -10 10", "0 0 30 20 -30 20 -10 -40 10 -40 4", 0.4, 10);
            Osc("Gestes", "Joue au diabolo", "0 -6 100 40 80 60", "0 -6 80 60 100 40", 0.25, 12);
            Cles("Gestes", "Joue au bilboquet", "0:" + S + ";200:0 4 60 40 -10 12 6 0 -6 0;350:-4 -20 120 10 -10 12 6 0 -6 0;800:-4 -24 100 30 -10 12 6 0 -6 0;1000:0 4 70 30 -10 12 6 0 -6 0;1300:" + S);
            Osc("Quotidien", "Fait un puzzle à genoux", "30 20 60 40 50 50 70 -110 -10 -80", "30 24 70 30 40 60 70 -110 -10 -80", 0.8, 5);
            Osc("Quotidien", "Dessine à la craie par terre", "40 30 40 10 30 30 62 -112 52 -104", "40 30 30 20 20 40 62 -112 52 -104", 0.4, 10, "crayon");
            Bruit(Osc("Quotidien", "Plante sa tente", "40 20 160 30 30 40 62 -112 52 -104", "50 26 40 20 30 40 62 -112 52 -104", 0.5, 8), "coup", 0.45);
            Osc("Quotidien", "Fait griller une guimauve", "20 10 90 10 80 14 50 -80 30 -60", "20 12 92 14 82 18 50 -80 30 -60", 1.2, 4);
            Osc("Sport", "Rame sur un radeau", "10 0 60 30 40 60 10 -6 -10 -6 0 0 -3", "14 0 20 60 0 80 10 -6 -10 -6 0 0 3", 0.8, 6);
            Osc("Quotidien", "Se balance dans un hamac", "0 10 150 140 154 136 15 0 12 0 20 -83", "0 10 150 140 154 136 15 0 12 0 20 -67", 2.0, 4);

            // --- salle de sport
            Osc("Sport", "Crunchs", "0 10 150 140 154 136 50 -100 46 -104 0 -75", "30 0 150 140 154 136 50 -100 46 -104 0 -75", 0.8, 8);
            Osc("Sport", "Planche, une jambe en l'air puis l'autre", "0 -10 62 0 64 0 -26 0 2 0 0 62", "0 -10 62 0 64 0 0 0 -24 0 0 62", 0.9, 8);
            Osc("Sport", "Balance un kettlebell", "50 20 30 10 26 14 30 -40 24 -36", "-6 -10 96 0 92 4 8 -4 6 -4", 0.7, 8);
            Osc("Sport", "Cordes ondulatoires", "20 6 60 30 40 50 40 -60 30 -50", "20 6 40 50 60 30 40 -60 30 -50", 0.15, 20);
            Cles("Sport", "Saut à la perche", "0:" + S + ";200:20 0 60 30 50 40 40 -60 -20 -10;500:30 10 120 10 110 20 20 -20 -30 -10 20;800:0 0 170 0 166 0 20 -20 -10 -10 70 120;1100:" + Boule + " 60 200;1400:" + Cr + " 0 360;1700:" + S + " 0 360");
            Cles("Acrobaties", "Plongeon du haut du plongeoir", "0:" + S + ";200:-4 -10 170 0 -170 0 6 0 -6 0;400:" + Cr + ";600:-4 -10 175 0 175 0 4 0 -4 0 50;900:-4 -10 175 0 175 0 4 0 -4 0 70 120;1200:-4 -10 175 0 175 0 4 0 -4 0 30 180;1500:" + Cr + " 0 360;1800:" + S + " 0 360");
            Cles("Sport", "Snowboard : un saut", "0:30 -10 -30 60 -34 60 50 -90 46 -86;300:40 -6 -30 60 -34 60 70 -120 66 -116;550:20 -10 60 100 -30 60 80 -110 76 -106 50 20;800:30 -10 -30 60 -34 60 60 -100 56 -96 20;1000:40 -6 -30 60 -34 60 70 -120 66 -116;1300:30 -10 -30 60 -34 60 50 -90 46 -86", "planche");

            // --- gags
            Bruit(Cles("Émotions", "Marche sur un râteau", "0:" + S + ";300:6 0 20 20 -20 20 40 -40 -10 -4;450:-30 -30 60 60 -60 -60 40 -40 -10 -4 0 0 -4;700:" + Dos + ";1400:" + Dos + ";1800:" + Cr + ";2100:" + S, "exclam"), "coup", 0.2);
            Bruit(Cles("Émotions", "Glisse sur une peau de banane", "0:" + S + ";250:6 0 30 20 -30 20 50 -20 -20 -10;450:-30 -20 120 40 -120 -40 90 0 40 -30 30;700:" + Dos + ";1500:" + Dos + ";1900:" + Cr + ";2200:" + S), "glisse", 0.12);
            Bruit(Cles("Émotions", "Se prend une porte en pleine figure", "0:" + S + ";300:10 0 30 20 -30 20 30 -40 -14 -6;500:-24 -30 40 80 -40 -80 10 -10 -10 -10 0 0 -10;900:-10 -10 100 150 -100 -150 10 -10 -10 -10 0 0 -10;1400:-6 0 100 150 -10 12 6 0 -6 0 0 0 -6;1800:" + S, "exclam"), "coup", 0.25);
            Osc("Émotions", "Tourne de l'œil, tout étourdi", "6 10 30 40 -30 40 10 -6 -10 -6 0 6", "-6 -10 -30 40 30 40 -10 -6 10 -6 0 -6", 0.6, 6, "question");

            // --- danses du monde et figures
            Osc("Danses", "Danse irlandaise", "0 0 -2 0 2 0 70 -20 -6 0 6", "0 0 -2 0 2 0 -6 0 70 -20 6", 0.3, 12);
            Osc("Danses", "Danse country, pouces dans la ceinture", "0 0 -35 105 -45 112 30 -20 -6 0 0 0 -4", "0 0 -35 105 -45 112 -6 0 30 -20 0 0 4", 0.5, 8, "note");
            Osc("Danses", "Danse façon Bollywood", "0 -6 160 30 -30 100 10 -10 -6 0", "0 -6 140 60 -30 100 -6 0 10 -10", 0.4, 10, "note");
            Osc("Danses", "Danse du ventre", "0 0 100 40 -100 -40 10 -6 -10 -6 0 0 -5", "0 0 110 30 -110 -30 10 -6 -10 -6 0 0 5", 0.4, 10);
            Osc("Danses", "Poses de mains façon voguing", "0 -6 120 150 -120 -150", "0 -6 160 40 -100 -120", 0.5, 8);
            Ajouter("Acrobaties", "Coupole de breakdance", 0.8, 6, t =>
            {
                double[] p = L("0 0 120 30 -120 -30 80 0 -80 0 10");
                p[I.Rot] = 360 * t;
                return p;
            });
            Cles("Acrobaties", "S'envole comme un super-héros", "0:" + S + ";300:" + Cr + ";600:-6 -10 178 0 -40 30 6 0 -20 -20 40;1100:-6 -10 178 0 -40 30 6 0 -20 -20 100;1700:-6 -10 178 0 -40 30 6 0 -20 -20 100;2100:" + Cr + ";2400:-8 -12 -35 105 -45 112 12 0 -12 0");

            Ralenti("Saut à la perche", "Plongeon du haut du plongeoir", "Glisse sur une peau de banane", "Marche sur un râteau");
            foreach (string[] serie in new[]
            {
                new[] { "Décore le sapin", "Compte à rebours du Nouvel An" }, new[] { "Emballe un cadeau", "Ouvre un cadeau" }, new[] { "Met son écharpe", "Enfile ses bottes" },
                new[] { "Fait rouler une grosse boule de neige", "Lance une boule de neige" }, new[] { "Saut à la perche", "Danse de la joie" }, new[] { "Glisse sur une peau de banane", "Tourne de l'œil, tout étourdi" },
            })
                Suite(serie[0] == "Saut à la perche" ? "Sport" : serie[0].StartsWith("Glisse") ? "Émotions" : "Quotidien", serie);
        }

        // ------------------------------------------------------------ vingt et unième fournée : animaux, cinéma et mime, gym, maison, gags de dessin animé, danses

        static void VingtEtUnieme()
        {
            // --- il imite les animaux
            PasAvec("Marche de l'éléphant, un bras en guise de trompe", null, 30, -14, 16, 20, 26, 1.6, 44, -16);
            Pas("Marche du T-rex aux petits bras", 34, 40, 0, 0, 30, 4, 62, 0.9, 5);
            Pas("Court comme une autruche", 50, 90, 0, 0, 38, 8, 190, 0.42, 2);
            Osc("Gestes", "Imite un lapin", "10 0 168 -8 174 -4 44 -84 34 -74", "0 -6 168 -24 174 -20 8 -8 -8 -8 18", 0.5, 8);
            Osc("Gestes", "Claque des mâchoires comme un crocodile", "20 -10 130 0 60 0 20 -20 -14 -10", "20 -10 98 0 90 0 20 -20 -14 -10", 0.5, 8);
            Osc("Gestes", "Imite un papillon", "0 -8 140 10 -140 -10 6 0 -6 0 14", "0 -4 50 10 -50 -10 10 -14 -10 -14 4", 0.5, 8);
            Osc("Gestes", "Picore comme une poule", "10 0 -35 105 -45 112 10 -10 -10 -10", "84 10 -35 125 -45 130 14 -20 -10 -14", 0.35, 8);
            Osc("Quotidien", "Fait sa toilette comme un chat", "20 24 70 120 10 10 120 -135 112 -128", "24 34 86 138 10 10 120 -135 112 -128", 0.6, 6);
            Osc("Quotidien", "Se gratte le dos contre un arbre, comme un ours", "-8 -10 60 90 -60 -90 24 -40 18 -34", "-8 -10 60 90 -60 -90 62 -100 56 -94", 0.5, 8);
            Osc("Émotions", "Tortue sur le dos, n'arrive plus à se relever", "0 20 130 20 60 20 110 -30 70 -60 0 -90", "0 20 60 20 130 20 70 -60 110 -30 0 -90", 0.5, 8);
            Osc("Émotions", "Frétille comme un poisson hors de l'eau", "-16 -20 -20 -10 -30 -10 -30 -30 -24 -30 0 84", "16 20 10 10 0 10 40 -20 34 -20 12 78", 0.28, 10);
            const string aileH = " 150 10 -150 -10 ", aileB = " 30 10 -30 -10 ";
            Cles("Émotions", "Bat des ailes mais ne décolle pas", "0:" + S + ";250:0 -14" + aileH + "20 -30 10 -24;380:0 -8" + aileB + "8 -4 -8 -4;510:0 -14" + aileH + "20 -30 10 -24;640:0 -8" + aileB + "8 -4 -8 -4;770:0 -14" + aileH + "20 -30 10 -24;900:0 -8" + aileB
                + "6 0 -6 0 16;1030:0 -14" + aileH + "20 -30 10 -24;1160:0 -8" + aileB + "6 0 -6 0 20;1350:" + Cr + ";1700:16 30 6 6 -6 6 8 -4 -8 -4;2300:16 32 6 6 -6 6 8 -4 -8 -4;2600:" + S);

            // --- cinéma, mime et spectacle
            Bruit(Cles("Gestes", "Clap de cinéma", "0:" + S + ";300:0 -4 140 0 80 10 8 -2 -8 -2;700:0 -4 142 0 80 10 8 -2 -8 -2;800:4 4 88 0 80 10 8 -2 -8 -2;1200:4 4 88 0 80 10 8 -2 -8 -2;1500:" + S, "exclam"), "coup", 0.53);
            Ajouter("Gestes", "Tourne la manivelle d'une vieille caméra", 0.7, 8, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("10 6 60 40 84 30 14 -10 -10 -4");
                p[I.Ep1] = 52 + 16 * Math.Sin(f); p[I.Co1] = 46 + 26 * Math.Cos(f);
                return p;
            });
            Osc("Quotidien", "Mange du pop-corn devant un film", "4 4 40 80 50 70 80 -80 74 -76 22", "0 0 66 138 50 70 80 -80 74 -76 22", 0.8, 6, "assise");
            const string fauteuil = " 80 -80 74 -76 22";
            Cles("Émotions", "Regarde un film d'horreur entre ses doigts", "0:4 6 40 60 30 70" + fauteuil + ";700:8 4 44 60 34 70" + fauteuil + ";950:-10 -6 84 130 80 134" + fauteuil + ";1500:-10 -6 84 130 80 134" + fauteuil + ";1750:4 -4 76 104 80 134" + fauteuil
                + ";2200:4 -4 76 104 80 134" + fauteuil + ";2350:-20 -14 120 60 110 70 96 -60 90 -56 34;2600:-10 -6 84 130 80 134" + fauteuil + ";3100:4 6 40 60 30 70" + fauteuil, "assise");
            Osc("Gestes", "Fait parler une marionnette au bout de son bras", "0 -8 80 100 -30 100", "0 10 76 88 -30 100", 0.45, 10);
            Cles("Gestes", "Sort un lapin de son chapeau", "0:" + S + ";300:6 12 40 60 60 50 6 0 -6 0;600:14 20 50 10 60 50 8 -4 -8 -4;900:14 24 46 0 60 50 8 -4 -8 -4;1200:-4 -14 165 0 60 50 6 0 -6 0;1900:-4 -14 160 8 60 50 6 0 -6 0;2300:" + S, "exclam");
            Osc("Gestes", "Hypnotise avec un pendule", "6 4 104 -84 -10 12", "6 -2 104 -124 -10 12", 0.9, 6);
            Cles("Gestes", "Mime : enfermé dans une boîte", "0:" + S + ";300:4 0 80 20 76 24 8 -4 -8 -4;700:4 0 100 10 96 14 8 -4 -8 -4;1000:-4 -20 160 20 156 24 6 0 -6 0;1400:-2 -20 150 40 146 44 14 -20 -4 -14;1700:-6 4 -70 -30 -76 -26 6 0 -6 0;2100:-8 4 -90 -20 -96 -16 6 0 -6 0;2500:20 0 84 10 80 14 34 -30 -30 -6;2900:" + S);
            Cles("Gestes", "Mime : descend un escalier", "0:" + S + ";250:0 10 40 20 -20 20 40 -50 -6 -6;500:4 10 40 20 20 20 24 -40 10 -36;750:4 10 20 20 40 20 10 -46 56 -80;1000:8 10 40 20 20 20 44 -76 34 -72;1250:8 10 40 20 20 20 76 -110 30 -80;1500:14 10 40 20 20 20 62 -112 52 -104;2100:14 -10 40 20 20 20 62 -112 52 -104;2500:" + S);
            Cles("Émotions", "Reçoit un trophée et remercie son public", "0:" + S + ";300:6 4 70 20 60 30 8 -4 -8 -4;700:0 8 70 110 66 114 6 0 -6 0;1000:-6 -14 174 0 170 4 6 0 -6 0 10;1700:-6 -14 174 0 170 4 6 0 -6 0;2100:0 4 60 120 -30 20 6 0 -6 0;2500:36 20 50 120 -40 10 6 0 -6 0;2900:" + S, "coeur");
            Osc("Gestes", "Fait tourner un ballon sur son doigt", "-2 -16 160 16 -35 105", "0 -18 164 8 -35 105", 0.9, 5);

            // --- gymnastique et sport
            Osc("Sport", "Barres parallèles", "8 0 -4 0 4 0 78 0 74 0 44 -10", "4 0 4 0 -4 0 -40 0 -44 0 44 14", 1.0, 6);
            Cles("Sport", "Anneaux : la croix de fer", "0:" + S + ";250:" + Cr + ";500:0 -8 172 0 -172 0 4 0 -4 0 40;900:0 0 92 0 -92 0 4 0 -4 0 60;2000:0 0 92 0 -92 0 2 0 -2 0 60;2400:0 -8 172 0 -172 0 4 0 -4 0 40;2700:" + Cr + ";3000:" + S);
            Ajouter("Sport", "Cheval d'arçons", 0.8, 8, t =>
            {
                double f = 2 * Math.PI * t, si = Math.Sin(f), co = Math.Cos(f);
                double[] p = L("6 0 24 0 -24 0 0 0 0 0 34");
                p[I.Ha1] = 62 * si + 8; p[I.Ha2] = 62 * si - 4; p[I.Rot] = -14 * si; p[I.Ep1] = 24 - 20 * si; p[I.Ep2] = -24 - 20 * si; p[I.Air] = 34 + 5 * co;
                return p;
            });
            Ajouter("Sport", "Gymnastique : le ruban", 0.8, 6, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("4 -8 120 0 -100 -10 70 -60 -4 0");
                p[I.Ep1] = 120 + 46 * Math.Sin(f); p[I.Co1] = 40 * Math.Cos(f); p[I.Torse] += 6 * Math.Sin(f); p[I.Air] = 3 + 3 * Math.Sin(2 * f);
                return p;
            });
            Bruit(Cles("Sport", "Lancer de marteau", "0:" + S + ";250:20 0 60 0 56 4 34 -50 10 -40;500:0 0 -80 0 -84 4 20 -30 -10 -30;750:16 0 90 0 86 4 30 -50 -10 -30;1000:0 0 -80 0 -84 4 20 -30 -10 -30;1250:16 0 90 0 86 4 34 -50 -20 -20;1450:-20 -20 170 0 166 4 20 -10 -30 -10 4;1900:-20 -20 170 0 166 4 20 -10 -30 -10;2300:" + S), "lance", 0.6);
            Ajouter("Sport", "Patinage artistique : pirouette", 0.36, 14, t =>
            {
                double k = Math.Cos(2 * Math.PI * t);
                double[] p = L("0 -8 180 0 180 0 0 0 0 0");
                p[I.Ep1] = 180 - 34 * k; p[I.Co1] = 40 * k; p[I.Ep2] = 180 + 34 * k; p[I.Co2] = -40 * k;
                p[I.Ha1] = 58 * k; p[I.Ge1] = -96 * Math.Abs(k); p[I.Ha2] = -2 * k;
                return p;
            });
            Osc("Sport", "Bobsleigh dans les virages", "-20 20 60 50 50 60 96 -20 90 -16 0 -8 -4", "-26 24 60 50 50 60 96 -20 90 -16 4 10 4", 0.7, 6);
            Osc("Sport", "Ski nautique", "-24 4 84 0 80 4 44 -44 34 -34 2", "-30 8 90 0 86 4 60 -70 50 -60 10", 0.7, 7, "planche");
            Osc("Sport", "Planche à voile", "-20 0 112 0 104 6 20 -20 -14 -10", "-38 6 124 0 116 6 30 -20 -2 -10", 1.4, 4, "planche");
            Osc("Sport", "Planche latérale, un bras vers le ciel", "0 0 62 0 -118 0 0 0 4 0 0 62", "0 4 62 0 -114 0 0 0 4 0 0 60", 1.6, 3);
            Bruit(Cles("Sport", "Pompes claquées", "0:" + S + ";250:" + Cr + ";500:" + Planche + ";750:0 -10 25 135 27 135 0 0 2 0 0 80;900:0 -10 60 60 60 64 0 0 2 0 26 60;1050:0 -10 62 0 64 0 0 0 2 0 8 62;1300:0 -10 25 135 27 135 0 0 2 0 0 80;1450:0 -10 60 60 60 64 0 0 2 0 26 60;1600:0 -10 62 0 64 0 0 0 2 0 8 62;1850:" + Planche + ";2100:" + Cr + ";2400:" + S), "pop", 0.37);
            Cles("Sport", "Muscle-up à la barre", "0:" + S + ";250:" + Cr + ";500:0 -8 176 0 172 4 6 0 -6 0 30;800:6 -8 176 0 172 4 20 -10 10 -10 30;1050:14 -6 110 110 106 114 60 -60 50 -54 52;1300:30 -4 -10 70 -14 74 30 -30 20 -24 74;1550:0 -4 4 0 0 4 4 0 -4 0 84;2100:0 -4 4 0 0 4 4 0 -4 0 84;2400:0 -8 176 0 172 4 6 0 -6 0 30;2650:" + Cr + ";2950:" + S);
            Bruit(Cles("Sport", "Handball : tir en suspension", "0:" + S + ";200:14 0 40 60 -40 40 40 -60 -20 -20;400:-12 -6 -150 -30 80 20 60 -100 -10 -10 40;650:-16 -8 -160 -40 90 10 50 -90 -20 -30 58;800:16 4 100 0 -30 30 20 -30 -20 -40 50;1050:" + Cr + ";1300:" + S), "lance", 0.56);
            Bruit(Cles("Sport", "Cricket : à la batte", "0:" + S + ";300:20 4 -40 -30 -20 -50 24 -30 -14 -10;600:22 4 -60 -40 -40 -60 24 -30 -14 -10;780:10 0 60 0 56 4 34 -30 -24 -10;950:-6 -14 150 40 146 44 24 -20 -24 -10;1400:-6 -14 150 40 146 44 24 -20 -24 -10;1700:" + S, "club"), "coup", 0.45);
            Pas("File en rollers, les bras en balancier", 30, 24, 0, 0, 14, 0, 140, 1.0, 6);

            // --- à la maison
            Osc("Quotidien", "Prend sa douche en chantant", "0 -14 130 110 60 130", "0 -4 150 90 50 120", 0.5, 8, "note");
            Osc("Quotidien", "Se sèche les cheveux", "0 12 124 96 -10 12", "0 -12 146 80 -10 12", 0.5, 8);
            Osc("Quotidien", "Se rase devant la glace", "4 -14 86 128 -10 12", "4 -6 70 146 -10 12", 0.7, 6);
            Osc("Quotidien", "Se lave les mains", "14 16 54 34 42 54", "14 16 40 54 56 36", 0.25, 12);
            Cles("Quotidien", "Fait son lit", "0:" + S + ";250:20 6 40 20 36 24 14 -10 -10 -6;500:-8 -10 160 0 156 4 8 -4 -8 -4;750:30 10 70 0 66 4 20 -20 -10 -10;1000:-8 -10 160 0 156 4 8 -4 -8 -4;1250:46 10 60 10 56 14 30 -40 -10 -10;1600:50 10 90 10 30 20 30 -40 -10 -10;1950:50 10 40 20 84 10 30 -40 -10 -10;2400:" + S);
            Bruit(Cles("Quotidien", "Éteint son réveil d'un coup de poing", "0:" + S + ";350:" + Dos + ";1300:" + Dos + ";1500:20 20 120 20 28 -5 15 0 12 0 0 -75;1650:0 10 -100 0 28 -5 15 0 12 0 0 -75;2000:0 10 -100 0 28 -5 15 0 12 0 0 -75;2400:" + Dos + ";3200:" + Dos + ";3600:" + Cr + ";3900:" + S), "coup", 0.42);
            Bruit(Cles("Quotidien", "Ouvre un bocal récalcitrant", "0:" + S + ";300:10 14 50 80 46 84 8 -4 -8 -4;550:24 20 56 76 40 92 24 -30 -8 -14;800:10 14 50 80 46 84 8 -4 -8 -4;1050:28 22 58 74 38 94 30 -40 -10 -20;1300:10 14 50 80 46 84 8 -4 -8 -4;1600:34 24 60 72 36 96 40 -56 -10 -30;1750:-24 -20 130 20 -110 -20 20 -10 -20 -30 8 0 -8;2000:-10 -8 100 30 -80 -20 10 -10 -14 -10 0 0 -8;2500:" + S, "exclam"), "pop", 0.66);
            Cles("Quotidien", "Cherche ses lunettes… elles étaient sur sa tête", "0:" + S + ";300:20 -20 60 100 -10 12 10 -8 -8 -2;700:20 24 60 100 -10 12 10 -8 -8 -2;1000:6 10 10 50 -10 50 6 0 -6 0;1300:6 10 -10 50 10 50 6 0 -6 0;1700:60 10 40 20 -30 20 20 -24 -10 -10;2100:0 -6 140 100 -10 12 6 0 -6 0;2600:0 -6 146 94 -10 12 6 0 -6 0;3000:10 24 100 130 -10 12 6 0 -6 0;3600:" + S, "question");
            Cles("Quotidien", "Se pèse et n'en croit pas ses yeux", "0:" + S + ";250:6 10 20 20 -20 20 50 -60 -6 -4;500:4 30 10 12 -10 12 4 0 -4 0 8;1200:10 40 10 12 -10 12 4 0 -4 0 8;1350:-16 -14 130 110 120 120 10 -10 -10 -10 16;1600:0 30 110 130 106 134 6 0 -6 0 8;2200:0 30 110 130 106 134 6 0 -6 0 8;2600:" + S, "exclam");
            Osc("Quotidien", "Tricote", "10 18 46 74 40 84 80 -80 74 -76 22", "10 20 54 62 34 92 80 -80 74 -76 22", 0.35, 12, "assise");
            Osc("Quotidien", "Fait ses devoirs, la tête dans la main", "24 14 60 124 46 44 80 -80 74 -76 22", "26 18 60 126 54 36 80 -80 74 -76 22", 0.6, 8, "assise");
            Cles("Quotidien", "Colle une affiche et la lisse", "0:" + S + ";300:-4 -14 160 10 156 14 6 0 -6 0 6;700:-4 -14 160 10 156 14 6 0 -6 0 6;1000:0 -6 130 10 120 20 6 0 -6 0;1300:6 0 90 10 84 20 10 -8 -8 -4;1600:20 4 60 10 54 20 30 -40 10 -30;1900:-10 -4 -35 105 -45 112 6 0 -6 0 0 0 -6;2500:-10 -4 -35 105 -45 112 6 0 -6 0 0 0 -6;2800:" + S);
            Bruit(Cles("Émotions", "Appuie sur le gros bouton rouge", "0:" + S + ";300:6 14 60 110 -30 100 6 0 -6 0;800:6 16 64 112 -30 100 6 0 -6 0;1100:0 -20 10 12 -10 12 6 0 -6 0;1300:0 20 10 12 -10 12 6 0 -6 0;1600:-6 -10 150 20 -10 12 6 0 -6 0;1750:30 14 50 0 -30 20 30 -40 -14 -10;2000:30 14 50 0 -30 20 30 -40 -14 -10;2200:-20 -20 120 40 -120 -40 20 -30 -20 -30 14 0 -10;2500:" + S, "exclam"), "coup", 0.7);
            PasAvec("Porte un vase sur sa tête", null, 168, 24, 16, 18, 38, 1.2, 0);
            Osc("Quotidien", "Retourne les brochettes au barbecue", "10 14 70 30 -30 100", "10 14 80 -10 -30 100", 0.6, 7);
            Osc("Quotidien", "Râpe du fromage", "12 16 74 20 50 60", "12 16 46 54 50 60", 0.28, 12);
            Ajouter("Quotidien", "Regarde tourner la machine à laver", 1.1, 6, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("26 0 50 90 40 100 62 -112 52 -104");
                p[I.Tete] = 4 + 22 * Math.Sin(f); p[I.Torse] += 4 * Math.Cos(f);
                return p;
            });

            // --- émotions
            Cles("Émotions", "Se pince pour y croire", "0:" + S + ";300:0 -10 70 40 10 12 6 0 -6 0;600:4 14 70 40 60 80 6 0 -6 0;750:-12 -16 100 60 60 80 10 -10 -10 -10 8;1000:0 10 70 40 60 80 6 0 -6 0;1300:" + Cr + ";1500:-4 -14 172 4 -172 -4 6 0 -6 0 30;1800:" + Cr + ";2100:" + S);
            Cles("Émotions", "Compte jusqu'à dix pour se calmer", "0:10 6 20 50 -20 50 8 -4 -8 -4;300:10 6 24 54 -24 54 8 -4 -8 -4;900:-8 -14 40 90 -30 90 6 0 -6 0;1500:8 8 30 20 -30 20 8 -4 -8 -4;2100:-8 -14 40 90 -30 90 6 0 -6 0;2700:8 8 30 20 -30 20 8 -4 -8 -4;3200:" + S);
            Cles("Émotions", "Jette l'éponge", "0:" + S + ";300:-10 -10 -140 -20 20 20 10 -8 -10 -4;500:30 14 50 0 -30 20 24 -24 -18 -10;900:20 24 10 10 -6 10 10 -10 -8 -6;1500:-6 -14 -110 -20 -120 -10 6 0 -6 0;2000:" + S);
            Bruit(Cles("Émotions", "Tape du poing sur la table", "0:" + S + ";250:-6 -6 150 50 -20 20 8 -4 -8 -4;400:24 4 60 20 -30 30 20 -24 -14 -8;650:-2 -6 140 60 -20 20 8 -4 -8 -4;800:26 4 60 20 -30 30 20 -24 -14 -8;1300:26 0 60 20 -30 30 20 -24 -14 -8;1600:" + S, "exclam"), "coup", 0.24);
            Bruit(Cles("Émotions", "Saute dans des bras… qui ne sont pas là", "0:" + S + ";250:" + Cr + ";450:10 -10 100 20 94 24 60 -60 50 -50 44;700:30 0 110 40 106 44 40 -60 20 -60 30 40;950:" + Ventre + ";1700:" + Ventre + ";2000:0 -30 60 10 100 100 -15 0 -12 0 0 75;2400:" + Cr + ";2700:" + S), "coup", 0.34);
            Osc("Émotions", "Assis, serre ses genoux contre lui", "20 30 46 34 42 38 136 -142 130 -138", "24 38 48 36 44 40 136 -142 130 -138 0 0 1", 1.8, 3);
            Cles("Émotions", "Fait semblant de dormir", "0:" + S + ";350:" + Dos + ";1200:" + Dos + ";1400:20 30 25 5 28 -5 15 0 12 0 0 -75;1800:20 30 25 5 28 -5 15 0 12 0 0 -75;1900:" + Dos + ";2700:" + Dos + ";2900:16 -10 25 5 28 -5 15 0 12 0 0 -75;3300:16 -10 25 5 28 -5 15 0 12 0 0 -75;3400:" + Dos + ";4000:" + Dos + ";4400:" + Cr + ";4700:" + S);
            Cles("Émotions", "Pris de vertige", "0:" + S + ";400:34 20 -30 -10 -40 -10 10 -10 -10 -4;800:36 24 -30 -10 -40 -10 10 -10 -10 -4;950:-24 -10 110 20 -110 -20 30 -30 -10 -30 0 0 -10;1200:-10 10 80 40 -80 -40 20 -30 -10 -30 0 0 -12;1600:6 20 100 140 -20 20 14 -20 -6 -14 0 0 -12;2100:0 10 100 140 -20 20 14 -20 -6 -14 0 0 -8;2500:" + S);
            Osc("Émotions", "Trop de café : tremble de partout", "4 -4 60 90 -50 60 10 -14 -8 -10 0 0 -1.5", "8 4 68 80 -42 70 14 -20 -4 -16 3 0 1.5", 0.11, 24);

            // --- combat
            Bruit(Cles("Combat", "Dégaine son sabre et le rengaine", "0:" + S + ";300:20 4 -30 40 -20 60 30 -40 -24 -14;900:22 4 -30 40 -20 60 30 -40 -24 -14;1020:10 0 110 0 -50 20 36 -40 -30 -8 0 0 8;1500:10 0 112 0 -50 20 36 -40 -30 -8 0 0 8;1900:10 10 60 60 -20 60 20 -20 -14 -8 0 0 4;2200:8 10 -30 40 -20 60 10 -10 -8 -4;2600:" + S, "epee"), "swish", 0.36);
            Bruit(Cles("Combat", "Lance son bouclier et le rattrape", "0:" + G + ";250:20 10 -50 60 40 60 30 -40 -20 -14;420:6 0 100 0 -40 30 30 -30 -24 -10 0 0 6;900:6 0 96 0 -40 30 30 -30 -24 -10 0 0 6;1050:-14 -4 80 60 -30 30 10 -14 -20 -10 0 0 -6;1400:" + G), "swish", 0.24);
            Osc("Combat", "Esquive à la cape, comme un torero", "-8 -6 84 0 80 6 6 0 -6 0 0 0 -6", "10 10 120 0 116 6 10 -8 -10 -4 0 0 8", 1.0, 5);
            Bruit(Cles("Combat", "Double coup de pied en tournant", "0:" + G + ";200:" + Cr + ";400:-30 0 60 60 -60 -40 104 -4 -20 -50 34 -10;580:10 0 -40 40 70 60 -10 -80 10 -70 46;760:-34 0 60 60 -60 -40 -20 -50 108 -4 36 -12;1000:" + Cr + ";1250:" + G), "coup", 0.32);
            Bruit(Cles("Combat", "Fait claquer un fouet", "0:" + S + ";300:-10 0 -140 -30 -30 100 10 -8 -14 -6;480:14 4 110 0 -30 100 26 -26 -18 -8;600:18 4 80 20 -30 100 26 -26 -18 -8;850:-6 0 160 60 -30 100 10 -8 -14 -6;1030:14 4 110 0 -30 100 26 -26 -18 -8;1400:" + S), "coup", 0.35);
            Bruit(Cles("Combat", "Fait tourner sa fronde et tire", "0:" + S + ";250:0 -6 180 10 60 30 10 -8 -10 -4;500:0 -6 360 10 60 30 10 -8 -10 -4;700:0 -6 540 10 60 30 10 -8 -10 -4;880:0 -6 720 10 60 30 10 -8 -10 -4;1060:0 -6 900 10 60 30 10 -8 -10 -4;1150:16 0 820 0 -20 30 24 -24 -18 -8;1600:16 0 820 0 -20 30 24 -24 -18 -8;1900:0 0 730 12 -10 12 6 0 -6 0"), "lance", 0.58);
            Osc("Combat", "Parade à genoux, l'épée au-dessus de la tête", "4 -10 130 50 60 60 80 -90 -10 -90", "8 -4 124 62 60 60 80 -90 -10 -90", 0.4, 8, "epee");
            Bruit(Cles("Combat", "Salto et coup de talon", "0:" + G + ";200:" + Cr + ";400:" + Boule + " 50 60;600:" + Boule + " 76 200;780:10 0 60 40 -60 -40 100 -6 40 -90 46 340;950:30 10 40 40 -60 -20 60 -40 -20 -70 0 360;1250:" + Cr + " 0 360;1500:" + G + " 0 360"), "coup", 0.62);

            // --- gags de dessin animé
            const string court1 = "14 0 50 60 -50 60 56 -60 -34 -50 60", court2 = "14 0 -50 60 50 60 -34 -50 56 -60 60";
            Bruit(Cles("Émotions", "Court dans le vide, regarde en bas… et tombe", "0:" + S + ";200:" + Cr + ";400:" + court1 + ";500:" + court2 + ";600:" + court1 + ";700:" + court2 + ";800:" + court1 + ";900:" + court2 + ";1050:0 0 10 12 -10 12 6 0 -6 0 60;1350:6 40 10 12 -10 12 6 0 -6 0 60;1800:0 -6 10 12 -10 12 6 0 -6 0 60;2000:0 -6 150 20 -10 12 6 0 -6 0 60;2400:0 -6 150 -10 -10 12 6 0 -6 0 60;2550:-4 -20 174 0 -174 0 6 0 -6 0 10;2700:" + Ventre + ";3500:" + Ventre + ";3800:" + Cr + ";4100:" + S, "exclam"), "coup", 0.65);
            Bruit(Cles("Acrobaties", "Rebondit comme une balle", "0:" + S + ";200:" + Boule + ";450:" + Boule + " 80 120;700:" + Boule + " 0 240;920:" + Boule + " 54 360;1140:" + Boule + " 0 480;1300:" + Boule + " 28 560;1460:" + Boule + " 0 640;1580:" + Boule + " 10 690;1700:" + Cr + " 0 720;2000:" + S + " 0 720"), "saut", 0.1);
            const string tire1 = "40 20 40 10 36 14 60 -50 -20 -20", tire2 = "10 -10 60 20 56 24 90 -90 -10 -24";
            Bruit(Cles("Émotions", "Le pied collé au sol", "0:" + S + ";250:14 30 10 12 -10 12 24 -10 -14 -10;600:" + tire1 + ";850:" + tire2 + ";1100:" + tire1 + ";1350:" + tire2 + ";1600:" + tire1 + ";1850:" + tire2 + ";1980:-30 -20 130 20 -130 -20 100 -10 40 -30 24 -30;2200:" + Dos + ";2900:" + Dos + ";3200:" + Cr + ";3500:" + S, "exclam"), "pop", 0.55);
            Osc("Émotions", "S'accroche à un poteau en pleine tempête", "0 -10 176 0 170 4 8 -10 -4 -14 34 66", "0 10 172 4 176 0 -6 -14 8 -10 46 86", 0.3, 12);
            PasAvec("Se fait tirer par son chien", null, 96, 0, 30, 40, 120, 0.5, -20, 10);
            Osc("Quotidien", "Coincé dans un pull trop petit", "10 10 170 60 160 90 6 0 -6 0 0 0 -5", "-10 -10 150 90 176 50 10 -10 -10 -10 0 0 5", 0.4, 8);

            // --- danses
            const string bec1 = "0 0 70 120 66 124 8 -6 -8 -6", bec2 = "0 0 70 96 66 148 8 -6 -8 -6", aile1 = "0 0 70 140 -70 -140 14 -24 -4 -18", aile2 = "0 0 20 140 -20 -140 14 -24 -4 -18", queue1 = "20 -10 -35 105 -45 112 44 -70 34 -64 0 0 -6", queue2 = "20 -10 -35 105 -45 112 44 -70 34 -64 0 0 6";
            Cles("Danses", "La danse des canards", "0:" + bec1 + ";150:" + bec2 + ";300:" + bec1 + ";450:" + bec2 + ";600:" + bec1 + ";800:" + aile1 + ";950:" + aile2 + ";1100:" + aile1 + ";1250:" + aile2 + ";1450:" + queue1 + ";1600:" + queue2 + ";1750:" + queue1 + ";1900:" + queue2
                + ";2100:0 0 45 75 78 45 6 0 -6 0;2250:0 0 60 62 62 58 6 0 -6 0;2400:0 0 45 75 78 45 6 0 -6 0;2550:0 0 60 62 62 58 6 0 -6 0;2800:" + bec1, "note").Tours = 2;
            Osc("Danses", "Lindy hop", "14 -6 60 40 -40 30 60 -20 -10 -24 4", "20 -6 -30 40 60 40 -10 -30 50 -70 0", 0.4, 12, "note");
            Cles("Danses", "Cha-cha-cha", "0:0 0 60 80 50 90 10 -8 -8 -4;250:-4 0 70 70 40 100 34 -10 -10 -14 0 0 8;500:0 0 50 90 60 80 8 -10 -8 -6;625:0 0 60 80 50 90 20 -30 -6 -4 0 0 -4;750:0 0 50 90 60 80 4 -4 14 -30 0 0 -8;1000:4 0 40 100 70 70 -10 -14 30 -10 0 0 -12;1250:0 0 60 80 50 90 10 -8 -8 -4 0 0 -4;1375:0 0 50 90 60 80 -6 -4 20 -30;1500:0 0 60 80 50 90 10 -8 -8 -4").Tours = 4;
            Osc("Danses", "Samba du carnaval", "-6 -6 120 60 -60 -80 14 -30 -8 -4 4 0 -5", "-6 6 60 80 -120 -60 -4 -4 18 -30 4 0 5", 0.28, 16, "note");
            Osc("Danses", "Polka", "0 0 -35 105 110 40 60 -80 -8 -6 12 0 -8", "0 0 -35 105 120 30 -8 -6 60 -80 12 0 8", 0.5, 10);
            Cles("Danses", "Paso doble", "0:-14 -10 150 40 -40 100 4 0 -4 0;300:-14 -10 150 40 -40 100 50 -70 -4 0;450:-16 -10 160 30 -40 100 10 0 -10 0;900:-16 -10 160 30 -40 100 10 0 -10 0;1150:-10 0 90 10 -90 -10 30 -40 -30 -6 0 0 8;1450:-10 0 90 10 -90 -10 30 -40 -30 -6 0 0 8;1700:-14 -10 -40 100 150 40 4 0 -4 0;2100:-14 -10 150 40 -40 100 4 0 -4 0").Tours = 2;
            Cles("Danses", "Menuet", "0:0 -4 80 20 -35 105 4 0 -4 0;400:0 -4 84 24 -35 105 30 -6 -4 0 3;800:0 -4 80 20 -35 105 4 0 -4 0;1200:0 -4 84 24 -35 105 -4 0 30 -6 3;1600:0 -4 80 20 -35 105 4 0 -4 0;2000:24 20 60 10 -60 -10 30 -40 -10 -20;2500:24 20 60 10 -60 -10 30 -40 -10 -20;2900:0 -4 80 20 -35 105 4 0 -4 0");
            Osc("Danses", "Toprock de breakdance", "10 0 100 20 -90 -20 46 -30 -14 -10 3", "-6 0 60 110 50 120 -8 -10 12 -20", 0.45, 12);
            Ajouter("Danses", "Six-step au sol", 1.1, 6, t =>
            {
                double f = 2 * Math.PI * t, si = Math.Sin(f), co = Math.Cos(f);
                double[] p = L("-50 20 -50 0 -20 0 60 -60 60 -60");
                p[I.Ha1] = 84 + 22 * si; p[I.Ge1] = -50 - 46 * co; p[I.Ha2] = 84 - 22 * si; p[I.Ge2] = -50 + 46 * co;
                p[I.Torse] = -46 + 8 * si; p[I.X] = 6 * si; p[I.Ep2] = -20 + 60 * Math.Max(0, si);
                return p;
            });
            Cles("Danses", "Locking", "0:0 0 -35 105 -45 112 10 -8 -8 -4;150:0 -8 95 0 -45 112 10 -8 -8 -4;500:0 -8 95 0 -45 112 10 -8 -8 -4;650:20 10 60 90 -60 -90 30 -50 10 -40;1000:20 10 60 90 -60 -90 30 -50 10 -40;1150:-6 -10 150 40 -150 -40 6 0 -6 0;1500:-6 -10 150 40 -150 -40 6 0 -6 0;1650:14 0 80 120 76 124 60 -50 -10 -20 6;1900:0 0 -35 105 -45 112 10 -8 -8 -4").Tours = 3;
            Osc("Danses", "Jerk", "16 14 110 60 40 60 24 -40 10 -34", "-10 -16 40 60 110 60 14 -24 4 -20 0 0 -3", 0.32, 14, "note");
            Osc("Danses", "Danse de la pluie autour du feu", "40 10 70 30 -60 -30 60 -90 -10 -20 8", "-10 -20 160 10 -150 -10 -10 -20 50 -80 8", 0.6, 9);
            Osc("Danses", "Danse du pingouin", "0 0 24 30 -24 -30 8 0 -8 0 0 -9 -5", "0 0 24 30 -24 -30 8 0 -8 0 0 9 5", 0.4, 12, "note");

            // --- encore un peu de fêtes
            Osc("Émotions", "Rit comme le Père Noël", "-16 -10 40 80 -30 100 12 -8 -12 -8", "-4 6 44 76 -26 104 14 -16 -10 -14 0 0 2", 0.4, 9);
            Bruit(Cles("Acrobaties", "Descend par la cheminée", "0:" + S + ";250:" + Cr + ";500:0 0 172 0 -172 0 4 0 -4 0 110;700:0 0 176 0 -176 0 10 -20 -10 -20 96;850:0 10 172 10 -172 -10 -4 -10 4 -10 84;1000:0 -10 176 0 -176 0 10 -20 -10 -20 70;1150:0 10 172 10 -172 -10 -4 -10 4 -10 58;1400:0 0 176 0 -176 0 4 0 -4 0 44;1600:" + Cr + ";1900:" + Cr + ";2150:0 10 50 80 -40 -60 6 0 -6 0;2300:0 10 30 60 -50 -80 6 0 -6 0;2450:0 10 50 80 -40 -60 6 0 -6 0;2700:" + S), "coup", 0.59);
            Cles("Quotidien", "Suspend sa chaussette à la cheminée", "0:" + S + ";300:30 20 50 10 20 20 14 -16 -10 -8;700:-4 -14 150 10 140 20 6 0 -6 0;1100:-4 -14 154 4 136 26 6 0 -6 0 5;1500:-8 -8 -35 105 -45 112 6 0 -6 0 0 0 -5;2100:-8 -8 60 120 -45 112 6 0 -6 0 0 0 -5;2500:" + S, "coeur");

            Ralenti("Pompes claquées", "Muscle-up à la barre", "Handball : tir en suspension", "Double coup de pied en tournant", "Salto et coup de talon", "Rebondit comme une balle", "Dégaine son sabre et le rengaine");
            foreach (string[] serie in new[]
            {
                new[] { "Sport", "Muscle-up à la barre", "Montre ses muscles" }, new[] { "Sport", "Anneaux : la croix de fer", "Salue le public" }, new[] { "Sport", "Lancer de marteau", "Reçoit un trophée et remercie son public" },
                new[] { "Combat", "Dégaine son sabre et le rengaine", "Salut martial" }, new[] { "Combat", "Salto et coup de talon", "Double coup de pied en tournant" },
                new[] { "Émotions", "Appuie sur le gros bouton rouge", "Panique, court sur place" }, new[] { "Émotions", "Se pince pour y croire", "Danse de la joie" }, new[] { "Émotions", "Tape du poing sur la table", "Compte jusqu'à dix pour se calmer" },
                new[] { "Quotidien", "Éteint son réveil d'un coup de poing", "S'étire au réveil" }, new[] { "Quotidien", "Prend sa douche en chantant", "Se sèche les cheveux" }, new[] { "Quotidien", "Suspend sa chaussette à la cheminée", "Fait semblant de dormir" },
                new[] { "Danses", "Toprock de breakdance", "Six-step au sol" }, new[] { "Danses", "Toprock de breakdance", "Six-step au sol", "Coupole de breakdance" },
                new[] { "Acrobaties", "Descend par la cheminée", "Rit comme le Père Noël" },
            })
            {
                var noms = new string[serie.Length - 1];
                Array.Copy(serie, 1, noms, 0, noms.Length);
                Suite(serie[0], noms);
            }
        }
        // ------------------------------------------------------------ vingt-deuxième fournée : aventure, ferme et bureau, yoga, catch, danses

        static void VingtDeuxieme()
        {
            const string st = " 6 0 -6 0", bloc = " 80 -80 74 -76 22", hanches = " -35 105 -45 112 ";

            // --- en chemin
            Pas("Avance dans la neige profonde", 30, 110, 24, 20, 14, 0, 26, 1.6, 0, 20, 20);
            Pas("Traverse une rivière, les bras levés", 18, 30, 0, 0, 6, 0, 30, 1.5, 3, 10);
            PasAvec("Avance dans une tempête de sable", null, 118, 112, 22, 40, 34, 1.2, 30, 14);
            PasAvec("Court sous la pluie, une main sur la tête", null, 165, 110, 42, 90, 210, 0.45, 14);
            Pas("Pousse une brouette", 24, 36, 0, 0, 24, 0, 55, 0.9, 1);
            PasAvec("Porte un tronc sur l'épaule", null, 130, 120, 18, 26, 36, 1.2, 14);
            PasAvec("Traîne à reculons un sac trop lourd", null, 60, 6, 20, 40, -26, 1.1, 34);
            Pas("Marche sur une poutre, un pied devant l'autre", 16, 20, 0, 0, 0, 0, 30, 1.3, 6);
            PasAvec("Défile avec un drapeau", null, 110, 50, 34, 40, 60, 0.9, -4);
            Pas("Marche du coq", 34, 90, 0, 0, -10, 2, 55, 0.8, 2);
            PasAvec("Course à la cuillère, sans faire tomber l'œuf", null, 84, 6, 20, 46, 110, 0.4, 6, 12);
            Anim tapis = Osc("Déplacements", "Vole sur un tapis volant", "6 -6 60 20 -30 -20 100 -130 94 -126 40", "10 -8 64 24 -36 -20 100 -130 94 -126 52", 1.4, 1);
            tapis.Deplace = true; tapis.Vitesse = 130;
            Anim tyro = Osc("Déplacements", "Descend en tyrolienne", "-6 -6 176 0 172 4 40 -60 30 -50 54 -12", "-6 -4 178 0 174 4 60 -80 50 -70 50 -20", 0.8, 1);
            tyro.Deplace = true; tyro.Vitesse = 240;
            Anim chaise = Osc("Déplacements", "Roule sur sa chaise de bureau", "-14 -6 150 20 -150 -20 92 -20 86 -16 22", "-18 -10 160 10 -160 -10 100 -10 94 -6 22", 0.7, 1, "assise");
            chaise.Deplace = true; chaise.Vitesse = 170;
            Anim sacs = Ajouter("Déplacements", "Course en sac", 0.6, 1, t =>
            {
                double u = Math.Max(0, Math.Sin(2 * Math.PI * t)), d = Math.Max(0, -Math.Sin(2 * Math.PI * t));
                double[] p = L("10 0 10 60 6 64 10 -20 6 -20");
                p[I.Air] = 22 * u; p[I.Ha1] += 34 * d; p[I.Ge1] -= 60 * d; p[I.Ha2] += 34 * d; p[I.Ge2] -= 60 * d; p[I.Torse] += 10 * d;
                return p;
            });
            sacs.Deplace = true; sacs.Vitesse = 90; sacs.Son = "saut";
            Anim airs = Ajouter("Déplacements", "Nage dans les airs", 1.1, 1, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("0 -20 90 20 90 20 0 -10 0 -10 46 74");
                p[I.Ep1] = 110 + 66 * Math.Cos(f); p[I.Ep2] = 106 + 66 * Math.Cos(f); p[I.Co1] = p[I.Co2] = 30 - 30 * Math.Cos(f);
                p[I.Ha1] = 16 * Math.Sin(3 * f); p[I.Ha2] = -16 * Math.Sin(3 * f); p[I.Air] = 46 + 6 * Math.Sin(f);
                return p;
            });
            airs.Deplace = true; airs.Vitesse = 80;

            // --- gestes
            Osc("Gestes", "Se lisse la moustache", "0 -4 76 130 -35 105", "0 -8 84 112 -35 105", 0.7, 5);
            Osc("Gestes", "Remonte ses lunettes", "6 12 88 136 -10 12", "2 2 96 130 -10 12", 0.8, 3);
            Osc("Gestes", "Ajuste son nœud papillon", "0 -10 62 122 -20 -120", "0 -6 66 114 -24 -114", 0.35, 8);
            Osc("Gestes", "Hoche la tête, casque sur les oreilles", "2 12 120 130 -120 -130", "2 -8 120 130 -120 -130", 0.45, 10, "note");
            Osc("Gestes", "Joue du piano debout", "12 10 66 36 54 40", "12 14 54 44 66 34", 0.22, 16, "note");
            Osc("Gestes", "Joue du banjo", "-4 10 36 96 84 70", "-4 2 30 108 88 66", 0.2, 16, "note");
            Osc("Gestes", "Joue de l'harmonica", "0 -6 74 132 70 136", "0 4 80 126 76 130", 0.5, 8, "note");
            Osc("Gestes", "Agite un mouchoir sur le quai", "-2 -6 150 10 -10 12", "-2 -6 130 60 -10 12", 0.45, 8, "coeur");
            Osc("Gestes", "Fait des ombres chinoises", "0 0 92 20 88 -10", "0 4 88 -10 92 20", 0.5, 8);
            Osc("Gestes", "Lit un parchemin à voix haute", "-6 -6 110 10 50 20", "-6 -2 108 14 52 18", 0.8, 6);
            Osc("Gestes", "Jette une pièce dans un puits", "10 20 60 60 -10 12", "14 26 84 10 -10 12", 0.9, 2);
            Osc("Gestes", "Moud du café", "10 14 56 50 30 60", "10 14 70 70 30 60", 0.35, 10);
            Osc("Gestes", "Essore une éponge", "10 16 60 40 50 50", "14 20 54 54 60 34", 0.4, 8);
            Osc("Gestes", "Appelle son chien", "6 4 30 40 -10 40", "16 10 44 20 10 30", 0.35, 8);
            Osc("Gestes", "Dirige un avion sur la piste", "0 0 160 10 -160 -10", "0 0 90 80 -90 -80", 0.7, 6);
            Osc("Gestes", "Se caresse la barbe, soupçonneux", "4 10 60 126 30 100", "4 14 54 118 30 100", 1.0, 4, "question");
            Osc("Gestes", "Fait tourner ses clés autour du doigt", "0 4 70 60 -35 105", "0 6 74 72 -35 105", 0.3, 10);
            Osc("Gestes", "Tape un code secret", "8 10 84 30 -10 12", "8 12 84 14 -10 12", 0.22, 10);

            // --- à la ferme, au bureau, à la maison
            Osc("Quotidien", "Trait une vache", "30 10 60 30 40 50" + bloc, "30 12 40 50 60 30" + bloc, 0.45, 12, "assise");
            Osc("Quotidien", "Bêche et retourne la terre", "40 14 40 20 20 40 40 -60 -14 -10", "10 0 70 40 50 60 20 -20 -10 -6", 0.9, 6);
            Osc("Quotidien", "Charge du foin à la fourche", "34 10 40 10 20 30 34 -50 -20 -10", "-10 -10 130 20 110 30 10 -10 -14 -8", 1.0, 5);
            Osc("Quotidien", "Tire l'eau du puits", "20 6 100 20 60 60 20 -24 -14 -8", "26 10 60 60 100 20 20 -24 -14 -8", 0.6, 8);
            Bruit(Osc("Quotidien", "Bat un tapis", "-6 0 150 30 -35 105 8 0 -10 0", "18 6 80 0 -35 105 20 -20 -14 -6", 0.4, 8, "raquette"), "coup", 0.5);
            Bruit(Osc("Quotidien", "Tamponne des papiers à toute vitesse", "16 14 70 60 60 20" + bloc, "20 18 50 30 60 20" + bloc, 0.25, 16, "assise"), "coup", 0.5);
            Osc("Quotidien", "Berce un bébé", "2 16 56 84 44 92 8 0 -8 0 0 0 -4", "2 18 60 80 48 88 8 0 -8 0 0 0 4", 1.6, 4, "coeur");
            Osc("Quotidien", "Somnole debout dans le métro", "6 30 170 10 -6 10 8 -4 -8 -4 0 0 -5", "-4 34 164 16 -6 10 8 -4 -8 -4 0 0 5", 1.6, 4);
            Cles("Quotidien", "Pousse une porte… il fallait tirer", "0:" + S + ";250:20 0 84 4 80 8 34 -34 -30 -6;600:26 4 88 2 84 4 40 -44 -34 -6;900:20 0 84 4 80 8 34 -34 -30 -6;1200:28 6 88 2 84 4 42 -46 -34 -6;1500:4 -6 20 12 -10 12" + st + ";1900:4 16 20 12 -10 12" + st
                + ";2200:6 0 80 20 -10 12 10 -8 -8 -4;2450:-12 -4 50 90 -10 12 4 -8 -16 -10;2800:4 26 84 132 -10 12" + st + ";3400:" + S, "question");
            Cles("Quotidien", "Monte un meuble en kit… il reste une vis", "0:" + S + ";300:30 20 60 40 50 50 70 -110 -10 -80;550:30 24 50 60 60 30 70 -110 -10 -80;800:30 20 60 40 50 50 70 -110 -10 -80;1050:30 24 50 60 60 30 70 -110 -10 -80;1400:-8 -8" + hanches + "6 0 -6 0;1900:40 30 40 10 -30 20 40 -50 -10 -10;2300:0 10 80 70 -10 12"
                + st + ";2900:0 14 84 66 -10 12" + st + ";3200:0 -6 40 84 -40 -84" + st + ";3700:0 4 36 80 -36 -80" + st + ";4000:" + S, "question");
            Bruit(Cles("Quotidien", "Arrose son cactus et se pique", "0:" + S + ";300:14 14 80 20 -10 12 10 -6 -8 -4;900:16 18 70 -10 -10 12 10 -6 -8 -4;1300:20 20 -10 12 70 10 14 -10 -8 -4;1450:-18 -16 60 60 100 60 20 -20 -20 -20 12 0 -8;1700:4 14 60 110 70 100 40 -70 -6 -10 0 0 -8;1900:4 14 62 108 72 98 -6 -10 40 -70 4 0 -6;2100:4 14 60 110 70 100 40 -70 -6 -10 0 0 -4;2500:" + S, "exclam"), "pop", 0.55);
            Cles("Quotidien", "Teste l'eau du bout du pied", "0:" + S + ";300:-8 20 60 20 -60 -20 40 -20 -4 -4;700:-8 24 60 20 -60 -20 46 -6 -4 -4;850:-20 -10 120 40 -120 -40 50 -90 -8 -14 8 0 -6;1200:10 20 60 100 50 110 10 -16 -6 -14;1700:12 22 64 104 54 114 12 -18 -8 -16;2100:" + S);
            Cles("Quotidien", "S'assoit sur la peinture fraîche", "0:" + S + ";300:10 6 40 20 30 30 50 -60 44 -56;550:6 6 40 60 30 70 86 -90 80 -86;1200:0 -6 20 40 -20 40 86 -90 80 -86;1500:20 30 20 40 -20 40 86 -90 80 -86;1700:-14 -14 120 60 -120 -60 30 -30 20 -40 40;2000:20 -30 -60 -30 -70 -20 14 -14 -10 -14;2600:24 -34 -66 -30 -76 -20 14 -14 -10 -14;3000:" + S, "exclam");
            Cles("Quotidien", "Passe la poussière sous le tapis", "0:" + S + ";250:14 10 50 30 30 50 16 -14 -12 -8;500:16 12 40 20 20 40 16 -14 -12 -8;750:14 10 50 30 30 50 16 -14 -12 -8;1100:60 10 60 0 20 20 40 -60 -10 -20;1500:60 -20 60 0 20 20 40 -60 -10 -20;1800:10 -20 -30 -60 -35 -55" + st + ";2100:0 20 -30 -60 -35 -55" + st + ";2500:0 -14 60 120 -35 -55" + st + ";2900:" + S, "note");
            Cles("Quotidien", "Plie son bulletin et le glisse dans l'urne", "0:" + S + ";300:6 16 50 90 40 96" + st + ";600:6 18 60 70 30 104" + st + ";900:6 16 50 90 40 96" + st + ";1300:20 20 84 -20 -10 12 14 -10 -10 -6;1700:22 22 78 -30 -10 12 14 -10 -10 -6;2100:-4 -8 95 135 -4 4" + st + ";2600:" + S);
            Cles("Quotidien", "Copie sur son voisin", "0:24 30 50 50 40 60" + bloc + ";500:24 30 46 56 40 60" + bloc + ";800:30 -10 50 50 40 60" + bloc + ";1300:36 -20 50 50 40 60" + bloc + ";1500:20 30 50 50 40 60" + bloc + ";1900:20 -20 60 120 40 60" + bloc + ";2400:24 30 46 56 40 60" + bloc + ";2800:24 30 50 50 40 60" + bloc, "assise");
            Osc("Quotidien", "Mange des nouilles instantanées", "16 20 66 120 50 70" + bloc, "22 26 56 92 50 70" + bloc, 0.4, 10, "assise");
            Osc("Quotidien", "Cire le parquet en glissant sur des chiffons", "10 0 30 30 -30 30 30 -10 -20 -10 0 0 -9", "10 0 -30 30 30 30 -20 -10 30 -10 0 0 9", 0.8, 8, "note");
            Osc("Quotidien", "Souffle sur les braises", "50 10 40 40 30 50 62 -112 52 -104", "58 -4 44 36 34 46 62 -112 52 -104", 0.7, 6);

            // --- yoga et sport
            Cles("Sport", "Yoga : la pince", "0:" + S + ";500:-4 -8 176 0 172 4 4 0 -4 0;1200:110 10 70 0 66 4 4 0 -4 0;2400:116 14 74 0 70 4 4 0 -4 0;3000:-4 -8 176 0 172 4 4 0 -4 0;3500:" + S);
            Cles("Sport", "Yoga : le triangle", "0:" + S + ";500:0 0 92 0 -92 0 34 0 -34 0;1100:70 -50 20 0 -164 0 34 0 -34 0;2300:72 -54 18 0 -162 0 34 0 -34 0;2900:0 0 92 0 -92 0 34 0 -34 0;3400:" + S);
            Osc("Sport", "Yoga : le bateau", "-34 10 78 0 74 4 130 -10 126 -6", "-30 12 82 0 78 4 126 -6 122 -2", 2.0, 3);
            Cles("Sport", "Yoga : le guerrier sur une jambe", "0:" + S + ";600:20 0 120 0 116 4 10 -6 -30 0;1200:84 -50 170 0 166 4 0 -2 -88 0;2600:86 -54 172 0 168 4 0 -4 -90 0;3200:20 0 120 0 116 4 10 -6 -30 0;3600:" + S);
            Osc("Sport", "Frappe dans un sac de boxe", "14 0 92 0 60 110 22 -24 -18 -10 0 0 3", "8 0 64 106 96 0 18 -20 -22 -8", 0.3, 14);
            Osc("Sport", "Poire de vitesse", "4 -8 112 64 96 100 10 -8 -12 -6", "4 -8 96 100 112 64 10 -8 -12 -6", 0.14, 24);
            Bruit(Cles("Sport", "Saute à l'élastique du haut d'un pont", "0:" + S + " 100;300:-4 -10 92 0 -92 0 4 0 -4 0 100;600:-4 -10 100 0 -100 0 4 0 -4 0 108 60;900:0 -10 178 0 -178 0 3 0 -3 0 50 170;1150:0 -10 178 0 -178 0 3 0 -3 0 6 180;1450:0 -10 120 0 -120 0 10 -20 -10 -20 70 180;1750:0 -10 178 0 -178 0 3 0 -3 0 16 180;2050:0 -10 130 0 -130 0 10 -20 -10 -20 48 180;2350:0 -10 170 0 -170 0 3 0 -3 0 26 180;2700:0 -10 150 20 -150 -20 3 0 -3 0 34 180;3000:" + Boule + " 10 290;3250:" + Cr + " 0 360;3550:" + S + " 0 360"), "swish", 0.2);
            Cles("Sport", "Corde à grimper", "0:0 -14 176 0 130 60 20 -40 10 -40 10;350:0 -14 130 60 176 0 60 -100 50 -100 22;700:0 -14 176 0 130 60 20 -40 10 -40 34;1050:0 -14 130 60 176 0 60 -100 50 -100 46;1400:0 -14 176 0 130 60 20 -40 10 -40 58;2000:0 14 176 0 172 4 20 -30 10 -30 30;2400:0 -14 176 0 130 60 20 -40 10 -40 10");
            Bruit(Cles("Sport", "Kendo : frappe droite", "0:" + S + ";300:0 -4 70 40 60 50 14 -8 -14 -6;600:-4 -8 168 30 160 40 10 -8 -20 -10;780:14 0 92 0 84 8 36 -38 -30 -8 0 0 10;1100:14 0 92 0 84 8 36 -38 -30 -8 0 0 10;1500:0 -4 70 40 60 50 14 -8 -14 -6;1900:" + S, "club"), "coup", 0.4);
            Osc("Sport", "Jongle du genou", "-6 10 40 20 -40 20 84 -90 -6 -4", "-2 4 30 20 -30 20 10 -14 -6 -8", 0.5, 10);
            Cles("Sport", "Départ plongé", "0:" + S + ";300:80 10 60 0 56 4 40 -60 -10 -40;800:80 10 60 0 56 4 40 -60 -10 -40;1000:10 -10 172 0 168 4 4 -4 -8 -4 34 50;1250:0 -4 176 0 172 4 0 0 -4 0 26 88;1500:" + Ventre + ";1900:" + Ventre + ";2200:" + Cr + ";2500:" + S);
            Osc("Sport", "Vélo d'appartement à fond", "34 -10 66 10 60 16 96 -90 20 -60 24", "34 -6 66 10 60 16 20 -60 96 -90 24", 0.28, 16);

            // --- émotions
            Bruit(Cles("Émotions", "Mort de rire, frappe le sol du poing", "0:" + S + ";300:30 20 40 60 30 70 10 -14 -10 -14;700:60 20 40 10 20 60 62 -112 52 -104;850:56 10 110 40 20 60 62 -112 52 -104;1000:60 20 40 10 20 60 62 -112 52 -104;1150:56 10 110 40 20 60 62 -112 52 -104;1300:60 20 40 10 20 60 62 -112 52 -104;1450:56 10 110 40 20 60 62 -112 52 -104;1600:60 20 40 10 20 60 62 -112 52 -104;2200:" + S), "coup", 0.32);
            Osc("Émotions", "Danse sur sa chaise", "-8 -10 150 40 -60 -80" + bloc + " 0 -3", "8 10 60 80 -150 -40" + bloc + " 0 3", 0.5, 10, "assise");
            Cles("Émotions", "Se cache sous un carton et jette un œil", "0:" + S + ";300:" + Cr + ";600:50 30 120 90 110 100 70 -124 62 -118;1300:50 30 120 90 110 100 70 -124 62 -118;1600:20 -20 110 80 100 90 66 -116 58 -110;2100:20 20 110 80 100 90 66 -116 58 -110;2300:50 30 120 90 110 100 70 -124 62 -118;2900:50 30 120 90 110 100 70 -124 62 -118;3300:" + S);
            Cles("Émotions", "Avale de travers", "0:" + S + ";250:0 -8 66 132 -10 12" + st + ";450:24 20 60 110 50 120 10 -10 -10 -8;600:4 0 60 110 50 120 8 -4 -8 -4;750:28 22 60 110 50 120 12 -12 -10 -10;900:4 0 60 110 50 120 8 -4 -8 -4;1050:30 24 60 110 50 120 14 -14 -12 -12;1400:-6 -14 40 70 -40 -70" + st + ";1900:" + S, "exclam");
            Cles("Émotions", "Bombe le torse puis se dégonfle", "0:" + S + ";300:-14 -12" + hanches + "8 0 -8 0 4;1300:-18 -16" + hanches + "8 0 -8 0 4;1600:20 30 10 10 -6 10 14 -24 4 -24;2200:26 36 12 8 -4 8 18 -30 8 -30;2700:" + S);
            Cles("Émotions", "Salue quelqu'un… qui ne le saluait pas", "0:" + S + ";250:-4 -8 175 -20 -10 12" + st + ";450:-4 -8 150 40 -10 12" + st + ";650:-4 -8 175 -20 -10 12" + st + ";850:-4 -8 150 40 -10 12" + st + ";1300:0 4 150 40 -10 12" + st + ";1600:4 14 150 130 -10 12" + st + ";1800:4 16 150 110 -10 12" + st + ";2000:4 14 150 130 -10 12" + st + ";2400:6 24 10 12 -10 12" + st + ";3000:" + S);
            Cles("Émotions", "Entend un bruit et fait le mort", "0:" + S + ";200:4 -20 110 130 -10 12" + st + ";700:4 16 110 130 -10 12" + st + ";850:-16 -10 172 0 -172 0 4 0 -4 0;1050:" + Dos + ";2600:" + Dos + ";2800:14 -20 25 5 28 -5 15 0 12 0 0 -75;3200:14 20 25 5 28 -5 15 0 12 0 0 -75;3500:" + Cr + ";3800:" + S, "exclam");
            Osc("Émotions", "Se cogne le front contre un mur, de dépit", "20 20 60 60 54 64 16 -10 -14 -6", "-4 -6 80 40 74 44 10 -8 -12 -6", 0.6, 6);
            Osc("Émotions", "Trépigne devant un cadeau", "10 0 60 100 50 110 40 -70 -8 -6 4", "10 4 66 110 56 120 -8 -6 40 -70 4", 0.22, 16, "coeur");
            Osc("Émotions", "Nostalgique, regarde une photo", "4 24 60 100 -35 105 8 0 -8 0", "6 28 62 102 -35 105 8 0 -8 0", 2.0, 3, "coeur");
            Cles("Émotions", "Pique du nez dans sa soupe", "0:10 10 60 60 50 70" + bloc + ";800:20 30 60 60 50 70" + bloc + ";1000:8 6 60 60 50 70" + bloc + ";1900:26 36 60 60 50 70" + bloc + ";2100:64 20 50 60 40 70" + bloc + ";2900:66 20 50 60 40 70" + bloc + ";3100:-10 -10 120 40 110 50" + bloc + ";3400:4 4 100 140 94 144" + bloc + ";3800:10 10 60 60 50 70" + bloc, "assise");

            // --- combat : catch, arts martiaux
            Bruit(Cles("Combat", "Corde à linge, façon catch", "0:" + G + ";250:20 0 -60 0 40 60 34 -40 -24 -14;450:10 0 92 0 -40 40 40 -30 -34 -10 0 0 14;700:4 0 100 0 -40 40 30 -24 -28 -10 0 0 14;1100:" + G), "coup", 0.4);
            Bruit(Cles("Combat", "Saute du haut des cordes, coude en avant", "0:" + S + ";250:" + Cr + ";500:-6 -10 170 20 -170 -20 10 -10 -10 -10 80;800:40 10 120 130 -60 -20 20 -20 -10 -30 70 40;1050:0 10 60 130 -40 -20 -10 0 -14 -10 6 76;1200:" + Ventre + ";1700:" + Ventre + ";2000:" + Cr + ";2300:" + S), "coup", 0.48);
            Bruit(Cles("Combat", "Suplex", "0:" + G + ";300:40 10 70 60 60 70 40 -60 30 -50;600:-10 -10 120 30 110 40 30 -40 20 -30;850:-60 -30 170 0 166 4 30 -60 20 -56;1100:" + Dos + ";1600:" + Dos + ";1900:" + Cr + ";2200:" + G), "coup", 0.5);
            Osc("Combat", "Garde de la mante religieuse", "14 -6 96 60 80 90 50 -70 -20 -20", "18 -4 104 40 72 110 54 -76 -22 -22", 0.9, 5);
            Cles("Combat", "Style du singe ivre", "0:" + S + ";300:-20 10 60 90 -30 60 20 -30 -10 -20 0 0 -8;600:24 -10 100 20 -60 20 30 -50 -20 -20 0 0 8;850:-26 14 -40 40 80 80 10 -30 20 -40 0 0 -10;1100:30 0 94 0 -50 30 40 -50 -26 -10 0 0 10;1350:10 10 40 120 -30 60 14 -30 -10 -20;1650:-14 -16 70 130 -30 60 14 -20 -10 -20;2100:" + S);
            Bruit(Cles("Combat", "Balayage tournant au ras du sol", "0:" + G + ";200:" + Cr + ";400:40 -20 60 0 -60 0 100 -10 60 -124;550:30 -20 -60 0 60 0 -60 -10 70 -124;700:40 -20 60 0 -60 0 100 -10 60 -124;900:" + Cr + ";1200:" + G), "swish", 0.25);
            Bruit(Cles("Combat", "Coup de boule sauté", "0:" + G + ";200:" + Cr + ";400:-24 -20 -40 40 -50 40 10 -40 -10 -50 40;550:34 24 -60 20 -70 20 -10 -30 -30 -40 44 0 14;800:" + Cr + ";1050:" + G), "coup", 0.5);
            Bruit(Cles("Combat", "Hache à deux mains, de haut en bas", "0:" + G + ";350:-16 -10 170 20 162 28 14 -10 -16 -10;550:-18 -12 174 20 166 28 14 -10 -16 -10;720:44 6 50 0 42 8 40 -60 -24 -14;1100:44 6 50 0 42 8 40 -60 -24 -14;1500:" + G, "marteau"), "coup", 0.48);
            Osc("Combat", "Encaisse et fait signe de continuer", "-12 -8 86 10 -35 105 14 -8 -16 -8 0 0 -3", "-8 -4 86 100 -35 105 14 -8 -16 -8", 0.5, 6);
            Bruit(Cles("Combat", "Vague d'énergie en plein saut", "0:" + G + ";200:" + Cr + ";450:-10 -6 -30 70 -20 80 30 -60 10 -60 60;700:-12 -6 -34 72 -24 82 34 -64 14 -64 66;850:16 4 60 0 54 6 10 -40 -10 -50 60 0 -6;1200:14 4 60 0 54 6 10 -40 -10 -50 44 0 -8;1450:" + Cr + ";1700:" + G, "rayon"), "energie", 0.48);

            // --- acrobaties
            Bruit(Cles("Acrobaties", "Salto contre un mur", "0:" + S + ";200:20 0 50 60 -50 60 50 -60 -30 -40;400:-10 -10 90 20 80 30 90 -60 20 -40 30;600:-30 -20 150 0 146 4 80 -40 84 -50 60 -40;800:" + Boule + " 72 -180;980:" + Boule + " 44 -290;1150:" + Cr + " 0 -360;1450:" + S + " 0 -360"), "saut", 0.22);
            Ajouter("Acrobaties", "Flair de breakdance", 0.8, 8, t =>
            {
                double f = 2 * Math.PI * t, si = Math.Sin(f), co = Math.Cos(f);
                // appuyé sur une main puis sur l'autre, le bassin en l'air, les jambes grandes ouvertes qui balaient devant lui
                double[] p = L("-62 20 0 0 0 0 100 0 100 0 1");
                p[I.Torse] = -62 + 10 * co; p[I.Ep1] = -6 - 80 * Math.Max(0, si); p[I.Ep2] = -10 - 80 * Math.Max(0, -si); p[I.Ha1] = 98 + 52 * co; p[I.Ha2] = 98 - 52 * co; p[I.Ge1] = -8 * Math.Abs(si); p[I.Ge2] = -8 * Math.Abs(si);
                return p;
            });
            Ajouter("Acrobaties", "Toupie sur le dos", 0.45, 10, t =>
            {
                double k = Math.Cos(2 * Math.PI * t);
                double[] p = L("0 24 60 110 56 114 130 -130 126 -126 0 -90");
                p[I.Ha1] = 110 + 24 * k; p[I.Ge1] = -90 - 40 * Math.Abs(k); p[I.Ha2] = 110 - 24 * k; p[I.Ge2] = -90 - 40 * Math.Abs(k); p[I.X] = 4 * k;
                return p;
            });
            Cles("Acrobaties", "Poirier sur les avant-bras", "0:" + S + ";300:80 10 150 0 145 0 30 -40 -30 0 0 40;650:0 20 120 90 116 94 4 0 -4 0 0 180;1200:0 20 120 90 116 94 70 -90 -20 0 0 180;1700:0 20 120 90 116 94 4 0 -4 0 0 180;2100:80 10 150 0 145 0 30 -40 -30 0 0 40;2400:" + S);
            Bruit(Cles("Acrobaties", "Vrille à l'horizontale", "0:" + S + ";200:" + Cr + ";420:0 -8 170 0 -170 0 4 0 -4 0 50 60;560:0 -8 60 100 50 110 4 0 -4 0 72 88;700:0 -8 -60 -100 -50 -110 -4 0 4 0 74 92;840:0 -8 60 100 50 110 4 0 -4 0 66 96;1000:" + Boule + " 40 220;1180:" + Cr + " 0 360;1480:" + S + " 0 360"), "swish", 0.24);
            Cles("Acrobaties", "Grand écart en l'air, puis au sol", "0:" + S + ";200:" + Cr + ";450:-4 -10 120 0 -120 0 88 0 -84 0 62;650:-4 -10 120 0 -120 0 86 0 -82 0 50;900:0 -6 92 0 -92 0 86 0 -86 0;1700:0 -6 150 0 -150 0 86 0 -86 0;2000:20 0 30 10 -30 10 50 -60 -50 -20;2400:" + S);
            Cles("Acrobaties", "Passe-muraille", "0:" + S + ";200:24 0 50 60 -50 60 50 -60 -30 -40;400:10 -10 150 10 146 14 80 -80 10 -40 26;650:0 -10 120 60 116 64 60 -90 40 -90 56;900:40 0 20 10 10 20 90 -70 84 -80 60;1100:10 0 40 20 -20 20 60 -40 30 -60 36;1300:" + Cr + ";1600:" + S);
            Cles("Acrobaties", "Chandelle et retombe debout", "0:" + S + ";300:" + Cr + ";600:" + Boule + " 0 -60;900:10 40 30 90 34 86 4 0 -4 0 0 -170;1700:10 40 30 90 34 86 4 0 -4 0 0 -172;1950:" + Boule + " 0 -70;2200:" + Cr + ";2500:-6 -12 165 10 -165 -10 8 0 -8 0 14;2800:" + S);

            // --- danses
            Osc("Danses", "Rock'n'roll, jeu de jambes", "6 -4 60 60 -40 60 60 -90 -8 -10 6 0 -4", "6 4 -40 60 60 60 -8 -10 60 -10 6 0 4", 0.36, 14, "note");
            Osc("Danses", "Tarentelle", "0 -4 150 60 -40 100 70 -100 -8 -6 10", "0 4 160 30 -40 100 -8 -6 50 -70 10", 0.34, 14, "note");
            Cles("Danses", "Twist jusqu'au sol", "0:0 0 80 60 20 90 14 -24 4 -24;250:0 0 20 90 80 60 4 -24 14 -24;500:6 0 80 60 20 90 40 -70 30 -66;750:6 0 20 90 80 60 30 -66 40 -70;1000:10 0 80 60 20 90 66 -116 58 -110;1250:10 0 20 90 80 60 58 -110 66 -116;1500:10 0 80 60 20 90 66 -116 58 -110;1750:6 0 20 90 80 60 30 -66 40 -70;2000:0 0 80 60 20 90 14 -24 4 -24", "note").Tours = 2;
            Osc("Danses", "Danse du lion", "20 -10 150 20 146 24 60 -80 -20 -20 6", "-4 -16 110 60 106 64 -10 -30 40 -60", 0.6, 9);
            Osc("Danses", "Merengue", "0 0 60 90 -30 100 24 -44 -4 -2 0 0 -5", "0 0 66 84 -30 100 -4 -2 24 -44 0 0 5", 0.4, 14);
            Cles("Danses", "Bachata", "0:0 0 60 90 50 96" + st + ";250:0 0 60 90 50 96 20 -20 -10 -4 0 0 6;500:0 0 60 90 50 96 6 -4 -6 -4 0 0 12;750:-4 -6 60 90 50 96 40 -60 -4 0 0 0 14;1000:0 0 60 90 50 96 -10 -4 20 -20 0 0 6;1250:0 0 60 90 50 96 6 -4 -6 -4;1500:-4 -6 60 90 50 96 -4 0 40 -60 0 0 -2;1750:0 0 60 90 50 96" + st, "note").Tours = 4;
            Osc("Danses", "Boogie-woogie", "14 -4 70 70 60 80 40 -60 -14 -30 2", "20 -8 50 90 80 60 -14 -30 40 -60 2", 0.28, 16, "note");
            Osc("Danses", "Tecktonik", "0 0 150 100 60 120 20 -30 -10 -10 0 0 -3", "0 0 60 120 150 100 -10 -10 20 -30 0 0 3", 0.24, 18);
            Osc("Danses", "Krump", "-10 -16 110 80 -110 -80 50 -70 -20 -20 6", "24 10 50 60 -50 -60 -14 -30 30 -50", 0.4, 12);
            Cles("Danses", "Popping, une onde dans tout le corps", "0:0 0 92 0 -92 0" + st + ";200:0 0 92 -40 -92 0" + st + ";400:0 0 70 40 -92 0" + st + ";600:10 -10 92 0 -92 0 10 -14 -2 -14;800:-8 10 92 0 -92 0 14 -20 2 -20;1000:0 0 92 0 -70 -40" + st + ";1200:0 0 92 0 -92 40" + st + ";1400:0 0 92 0 -92 0" + st).Tours = 3;
            Osc("Danses", "Danse des épaules", "0 6 -24 80 -50 110 10 -6 -10 -6", "0 -6 -50 110 -24 80 10 -10 -10 -10", 0.3, 14);
            Osc("Danses", "Zumba", "-4 0 150 20 -150 -20 40 -60 -20 -10 4 0 -8", "10 0 40 70 -40 -70 -20 -10 40 -60 4 0 8", 0.5, 12, "note");
            Cles("Danses", "Le robot qui s'éteint", "0:0 0 90 90 10 0" + st + ";300:0 0 90 90 10 0" + st + ";400:0 0 10 0 90 90" + st + ";800:0 20 10 0 90 90" + st + ";900:0 -20 90 90 10 0" + st + ";1300:10 -20 90 90 10 0" + st + ";1500:30 10 60 40 30 10" + st + ";2100:70 30 30 0 26 4 6 -6 -6 -6;3000:72 34 26 0 22 4 6 -6 -6 -6;3300:0 0 90 90 90 90" + st + ";3500:0 0 90 90 10 0" + st);

            Ralenti("Salto contre un mur", "Vrille à l'horizontale", "Suplex", "Coup de boule sauté", "Vague d'énergie en plein saut", "Grand écart en l'air, puis au sol", "Passe-muraille");
        }

        // ------------------------------------------------------------ vingt-troisième fournée : aventures, déguisements et accidents

        // Retouche une animation déjà construite : les bras d'une marche, le balancement d'un corps…
        static Anim Avec(Anim a, Action<double, double[]> retouche)
        {
            Func<double, double[]> pose = a.Pose;
            a.Pose = t => { double[] p = pose(t); retouche(t, p); return p; };
            return a;
        }

        // Un déplacement fait de deux poses entre lesquelles il oscille.
        static Anim Route(string nom, double vitesse, double periode, string a, string b, string objet = null)
        {
            Anim x = Osc("Déplacements", nom, a, b, periode, 1, objet);
            x.Deplace = true; x.Vitesse = vitesse;
            return x;
        }

        // Le bras qui trace un rond dans l'air : épaule et coude, pour que la pointe du crayon suive un cercle.
        public static double[] BrasCercle(double t)
        {
            const double bras = 19, reste = 33, rayon = 15;
            double x = 29 + rayon * Math.Sin(2 * Math.PI * t), y = -20 - rayon * Math.Cos(2 * Math.PI * t), d = Math.Sqrt(x * x + y * y);
            double a = Math.Atan2(x, y) - Math.Acos(Math.Max(-1, Math.Min(1, (bras * bras + d * d - reste * reste) / (2 * bras * d))));
            double b = Math.Atan2(x - bras * Math.Sin(a), y - bras * Math.Cos(a));
            while (b < a) b += 2 * Math.PI;
            return new[] { a * 180 / Math.PI, (b - a) * 180 / Math.PI };
        }

        static void VingtTroisieme()
        {
            const string st = " 6 0 -6 0", gen = " 80 -90 -10 -90", asol = " 90 0 84 0";

            // --- en chemin
            Avec(Pas("Pose un pont de blocs à reculons", 12, 14, 0, 0, 46, 0, -34, 0.8, 0, 84, 58), (t, p) => { p[I.Ep1] = 34 + 16 * Math.Sin(4 * Math.PI * t); p[I.Co1] = 10; p[I.Ep2] = -50; p[I.Co2] = 30; p[I.Tete] = 12; }).Objet = "pont";
            Route("Se balance de bambou en bambou", 150, 0.9, "-8 -8 156 0 60 60 10 -30 -20 -30 46 -24", "8 -8 206 0 -50 20 60 -40 30 -50 40 26");
            Pas("Court sur l'eau", 42, 110, 60, 40, 16, 5, 270, 0.26).Objet = "eclabousses";
            Route("Glisse sur une planche volante", 230, 1.2, "18 -6 60 14 -80 -6 44 -70 6 -56 40 -4", "24 -10 80 4 -60 -12 54 -86 14 -72 52 6", "planchevolante");
            Route("Pilote une moto volante", 290, 0.5, "42 -24 84 6 78 12 96 -110 90 -104 34 -2", "44 -26 84 6 78 12 96 -110 90 -104 38 2", "motovolante");
            Anim zigzag = Ajouter("Déplacements", "File en zigzag dans les airs", 1.0, 1, t =>
            {
                double[] p = L("0 -14 176 0 172 4 2 0 -4 0");
                p[I.Air] = 60 + 36 * Math.Sin(2 * Math.PI * t); p[I.Rot] = 88 - 40 * Math.Tanh(3 * Math.Cos(2 * Math.PI * t));
                return p;
            });
            zigzag.Deplace = true; zigzag.Vitesse = 260;
            Pas("Pousse un gros rocher rond", 32, 46, 0, 0, 30, 0, 27, 1.3, 1).Objet = "rocher";
            PasAvec("S'enfuit avec le gâteau", "gateau", 72, 40, 46, 95, 235, 0.42, -6);
            PasAvec("Apporte un gâteau en cachette", "gateau", 70, 44, 26, 50, 38, 1.2, 20);
            Pas("Défile, la couronne sur la tête", 26, 20, 0, 0, -6, 0, 50, 1.1, 4).Objet = "couronne";
            Route("Vole, la cape au vent", 270, 0.9, "0 -22 178 0 -10 8 4 -4 -6 -10 58 80", "0 -18 174 4 -14 10 -4 -12 4 -4 66 84", "cape");
            Route("Rampe sur les coudes, façon commando", 34, 1.0, "-6 -28 114 60 84 84 36 -70 -6 -4 0 82", "-6 -28 84 84 114 60 -6 -4 36 -70 0 82");
            PasAvec("Porte la flamme des Jeux", "torche", 152, 8, 36, 80, 150, 0.55, 4);
            Pas("Homme d'affaires pressé, mallette à la main", 32, 46, 24, 10, 6, 0, 110, 0.62).Objet = "mallette";
            Pas("Chef de chantier en tournée", 22, 30, 0, 0, -4, 0, 45, 1.1, 4).Objet = "casque";
            Anim plates = Ajouter("Déplacements", "Saute de plateforme en plateforme", 0.75, 1, t =>
            {
                double u = 4 * t * (1 - t), k = Lisse(u * 1.4);
                double[] p = Mix(L("20 0 -50 20 -60 20 50 -96 40 -90"), L("2 -6 130 20 -90 -20 64 -50 -40 -30"), k);
                p[I.Air] = 54 * u;
                return p;
            });
            plates.Deplace = true; plates.Vitesse = 190; plates.Son = "saut";
            Pas("Marche au fond de l'eau", 26, 30, 0, 0, 12, 12, 24, 1.9, 7).Objet = "bulles";
            PasAvec("Boitille, une main sur les côtes", null, -60, 100, 16, 20, 28, 1.2, 22, 12);
            Avec(Pas("Recule, les mains en l'air", 16, 26, 0, 0, -6, 0, -36, 1.0), (t, p) => { double w = 3 * Math.Sin(8 * Math.PI * t); p[I.Ep1] = 156 + w; p[I.Co1] = 18; p[I.Ep2] = -156 + w; p[I.Co2] = -18; });
            PasAvec("Traîne son épée derrière lui", "epee", -34, 0, 16, 22, 36, 1.3, 16, 18);
            PasAvec("Mange un steak en courant", "item:cooked_beef", 66, 132, 40, 88, 190, 0.46, 10);
            PasAvec("Charge, la pioche levée", "piochelevee", 150, 16, 46, 96, 240, 0.42, 16);
            PasAvec("Avance derrière son bouclier", "bouclier", 74, 36, 16, 24, 30, 1.1, 14, 6);
            PasAvec("Porte un seau plein à ras bord", "seau", 14, 4, 12, 16, 26, 1.3, -6, 8);
            Avec(Pas("Se faufile le long d'une corniche", 20, 12, 0, 0, -5, 0, 32, 1.3), (t, p) => { p[I.Ep1] = 84 + 6 * Math.Sin(2 * Math.PI * t); p[I.Co1] = 0; p[I.Ep2] = -84 + 6 * Math.Sin(2 * Math.PI * t); p[I.Co2] = 0; p[I.Tete] = 14 * Math.Sin(2 * Math.PI * t); });
            Anim barreaux = Ajouter("Déplacements", "Avance suspendu à des barreaux", 1.0, 1, t =>
            {
                double s = Math.Sin(2 * Math.PI * t);
                double[] p = L("0 -10 180 0 180 0 10 -30 -10 -30 44");
                p[I.Ep1] = 180 + 34 * s; p[I.Ep2] = 180 - 34 * s; p[I.Co1] = 20 * Math.Max(0, s); p[I.Co2] = 20 * Math.Max(0, -s);
                p[I.Torse] = 8 * Math.Cos(4 * Math.PI * t); p[I.Ha1] = 14 + 18 * s; p[I.Ha2] = -6 - 18 * s;
                return p;
            });
            barreaux.Deplace = true; barreaux.Vitesse = 62;
            Route("Court à quatre pattes comme un loup", 260, 0.42, "0 -40 150 -10 140 0 -30 -10 -40 -10 12 74", "20 -40 40 0 30 10 90 -60 80 -60 4 70");
            Route("Plane, accroché à son parapluie", 90, 1.8, "-4 -6 168 6 10 20 10 -20 -6 -30 50 -8", "6 -6 176 4 -10 20 24 -30 6 -40 66 8", "parapluie");
            Route("Vole en jetpack", 210, 0.6, "8 -12 30 40 24 46 -6 -20 -16 -30 58 22", "10 -12 34 44 28 50 -10 -26 -12 -36 64 26", "jetpack");

            // --- gestes
            Osc("Gestes", "Salue, la couronne sur la tête", "0 -4 150 50 -35 105", "0 -4 150 20 -35 105", 0.7, 5, "couronne");
            Osc("Gestes", "Baisse ses lunettes de soleil", "0 -2 88 136 -35 105", "8 14 78 126 -35 105", 1.4, 3, "lunettes");
            Osc("Gestes", "Goûte la sauce, toque sur la tête", "0 4 60 90 30 70", "0 -6 66 130 30 70", 1.1, 4, "toque");
            Osc("Gestes", "Fait tourner une pâte à pizza", "0 -12 130 40 126 44", "0 -24 166 6 162 10", 0.7, 6, "pizzaiolo");
            Osc("Gestes", "Noue son bandeau de ninja", "0 8 140 110 -140 -110", "0 12 150 90 -150 -90", 0.4, 6, "bandeau");
            Osc("Gestes", "Montre une affiche", "0 -4 84 20 80 26", "0 0 92 8 88 14", 0.9, 4, "affiche");
            Osc("Gestes", "Compare ce qu'il a dans chaque main", "4 16 76 50 -46 -40", "-4 -24 46 40 -76 -50", 1.4, 4, "deuxchoix");
            Osc("Gestes", "Fait des grimaces, les mains aux oreilles", "10 4 130 112 -130 -112", "14 -6 138 96 -138 -96", 0.3, 9);
            Osc("Gestes", "Pilote un drone et le suit des yeux", "-2 -26 44 88 38 94", "4 -14 48 82 42 88", 1.3, 5, "drone");
            Anim cercle = Ajouter("Gestes", "Trace un grand cercle dans l'air", 1.6, 3, t =>
            {
                double[] p = L("0 -8 100 10 -10 12"), bras = BrasCercle(t);
                p[I.Ep1] = bras[0]; p[I.Co1] = bras[1]; p[I.Tete] = -6 - 8 * Math.Cos(2 * Math.PI * t);
                return p;
            });
            cercle.Haut = true; cercle.Objet = "cercle";
            Osc("Gestes", "Gomme une erreur", "8 4 88 14 -10 12", "8 8 96 -8 -10 12", 0.18, 14, "crayon");
            Osc("Gestes", "Compte les jours sur le mur", "6 -2 120 10 -10 12", "6 4 92 14 -10 12", 0.5, 8, "crayon");
            Osc("Gestes", "Présente son exposé, baguette à la main", "0 -4 108 6 -35 105", "4 4 84 10 -35 105", 1.1, 4, "outil:stick");
            Osc("Gestes", "Boit une limonade à la paille", "6 16 56 120 -10 12", "10 22 58 118 -10 12", 0.9, 4, "verre");
            Osc("Gestes", "Lève son verre à la santé de tous", "-4 -8 130 20 -35 105", "-6 -12 146 10 -35 105", 0.9, 3, "verre");
            Osc("Gestes", "Encaisse, les bras croisés devant lui", "-4 4 96 96 90 100", "-8 8 104 84 98 90", 0.5, 5);
            Osc("Gestes", "Regarde ses mains, étonné", "6 22 56 70 40 84", "2 14 64 58 48 72", 1.4, 3, "question");
            Osc("Gestes", "Signe des autographes", "6 14 62 60 44 90", "6 16 72 44 44 90", 0.25, 12, "crayon");
            Osc("Gestes", "Se filme en parlant", "0 -4 100 16 40 40", "2 2 104 10 60 90", 0.8, 6, "telephone");
            Osc("Gestes", "Zoome avec deux doigts", "6 10 70 60 60 72", "6 10 84 36 50 92", 0.6, 5, "zoom");
            Osc("Gestes", "Donne ses ordres sur le chantier", "0 -6 100 90 -35 105", "4 0 92 6 -35 105", 0.5, 5, "casque");
            Osc("Gestes", "Écoute à travers une porte", "16 6 110 110 60 30", "20 12 114 108 60 30", 1.6, 3);
            Osc("Gestes", "Ajuste sa cape", "0 -8 90 130 -90 -130", "-6 -14 70 140 -70 -140", 0.8, 4, "cape");
            Osc("Gestes", "Secoue une bombe de peinture", "0 4 80 90 -10 12", "0 4 96 70 -10 12", 0.16, 16, "bombe");
            Osc("Gestes", "Fait signe de couper la caméra", "0 0 124 100 -10 12", "0 0 104 120 -10 12", 0.3, 8);
            Osc("Gestes", "Trie son inventaire", "4 -2 110 20 80 50", "4 4 80 50 110 20", 0.5, 8);

            // --- le quotidien d'un stickman
            const string gateau = "62 14 22 0 -20 30 70 -110 20 -90";      // penché sur le bouton posé devant lui
            Bruit(Cles("Quotidien", "Appuie sur un bouton et s'envole de joie", "0:" + S + ";300:40 10 60 30 -20 30 40 -70 10 -50;480:" + gateau + ";620:" + gateau + ";850:-10 -20 160 10 -160 -10 10 -20 -10 -30 40;1250:-4 -14 170 0 -170 0 20 -40 -6 -20 90;1750:6 -10 120 20 -120 -20 -6 -20 20 -40 98;2100:-4 -14 170 0 -170 0 20 -40 -6 -20 86;2400:6 5 120 40 -120 -40 20 -30 -15 -40 34;2650:" + Cr + ";2950:" + S, "bouton"), "pop", 0.16);
            Cles("Quotidien", "Résiste à l'envie d'appuyer sur le bouton", "0:" + S + ";400:40 10 44 20 -20 30 40 -60 0 -30;800:46 14 36 10 -20 30 44 -66 4 -36;1100:-10 -10 60 110 64 100 6 0 -6 0;1450:-14 10 50 110 56 104 6 0 -6 0;1850:44 12 44 10 56 60 44 -66 0 -34;2000:48 14 36 6 56 50 46 -70 2 -38;2150:44 12 44 10 56 60 44 -66 0 -34;2450:-14 -20 35 115 45 105 8 0 -10 0;3100:-14 -20 35 115 45 105 8 0 -10 0;3400:" + S, "bouton");
            Cles("Quotidien", "Rampe jusqu'au bouton rouge", "0:" + S + ";300:" + Cr + ";650:0 -24 150 10 100 60 -10 -40 20 -20 0 80;1000:0 -24 100 60 150 10 20 -20 -10 -40 0 80;1350:0 -24 150 10 100 60 -10 -40 20 -20 0 80;1750:-10 -30 126 0 90 80 -10 -6 0 -10 0 80;2000:-10 -30 102 0 90 80 -10 -6 0 -10 0 80;2500:-10 -30 102 0 90 80 -10 -6 0 -10 0 80;2900:" + Cr + ";3200:" + S, "bouton");
            Osc("Quotidien", "Affalé sur sa chaise, le nez sur son téléphone", "-34 44 40 90 30 100 64 -40 58 -36 22", "-36 48 42 88 32 98 64 -42 58 -38 22", 2.4, 3, "assise");
            Osc("Quotidien", "Se prélasse, un genou levé", "-42 20 -40 0 -46 0 88 0 120 -110", "-46 14 -38 0 -44 0 88 0 116 -106", 2.0, 4);
            Osc("Quotidien", "Pique-nique sur l'herbe", "-10 8 62 128 -34 0" + asol, "-6 16 72 140 -34 0" + asol, 0.8, 8, "item:bread");
            Osc("Quotidien", "Assemble sa vidéo, clip par clip", "10 6 84 20 40 60 12 -8 -10 -6", "4 -4 40 60 120 10 8 -4 -8 -4", 0.7, 8, "montage");
            Bruit(Cles("Quotidien", "Regarde le compteur de vues grimper", "0:6 20 60 80 -10 12" + st + ";600:6 22 62 78 -10 12" + st + ";900:0 4 72 66 60 100" + st + ";1300:-8 -8 84 60 130 60" + st + ";1500:" + Cr + ";1750:-6 -14 160 10 -160 -10 8 -20 -8 -30 46;2000:" + Cr + ";2250:-6 -14 160 10 -160 -10 8 -20 -8 -30 50;2500:" + Cr + ";2800:" + S, "vues"), "tada", 0.55);
            Cles("Quotidien", "Lit un commentaire gentil", "0:" + S + ";300:6 22 60 90 -10 12" + st + ";1100:6 26 62 88 -10 12" + st + ";1400:-6 -14 60 90 -20 150" + st + ";2100:-8 -16 60 88 -24 154 8 0 -8 0 4;2500:" + S, "gentil");
            Cles("Quotidien", "Lit un commentaire méchant", "0:" + S + ";300:6 22 60 90 -10 12" + st + ";1100:6 26 62 88 -10 12" + st + ";1300:-6 -10 64 84 -10 12" + st + ";1800:24 34 30 40 -6 10 10 -16 0 -16;2600:28 38 26 36 -6 10 12 -20 2 -20;3000:" + S, "mechant");
            Bruit(Cles("Quotidien", "Jette un gros sac à la poubelle", "0:" + S + ";300:50 14 20 10 10 20 40 -60 10 -40;650:10 4 40 60 30 70 12 -10 -10 -8;950:-14 -10 -40 60 -50 70 14 -10 -16 -8;1150:24 4 110 0 104 6 34 -30 -24 -8;1400:22 4 100 0 94 6 34 -30 -24 -8;1650:0 10 56 80 40 90" + st + ";1800:0 10 40 90 56 80" + st + ";1950:0 10 56 80 40 90" + st + ";2250:" + S, "sac"), "coup", 0.55);
            Osc("Quotidien", "Fouille dans la corbeille", "64 10 40 20 10 60 24 -30 -12 -10", "70 20 10 60 44 10 24 -30 -12 -10", 0.4, 10, "corbeille");
            Ajouter("Quotidien", "Mélange la pâte à gâteau", 0.7, 10, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("14 12 50 50 34 70 10 -6 -10 -6");
                p[I.Ep1] += 14 * Math.Cos(f); p[I.Co1] += 14 * Math.Sin(f); p[I.Torse] += 2 * Math.Sin(f);
                return p;
            }).Objet = "cuistot";
            Cles("Quotidien", "Remplit son verre au robinet", "0:" + S + ";300:20 14 78 10 70 40 12 -8 -10 -6;1300:20 18 76 10 70 40 12 -8 -10 -6;1600:0 0 60 90 -10 12" + st + ";1900:-8 -18 72 128 -10 12" + st + ";2500:-12 -26 78 130 -10 12" + st + ";2800:2 0 50 60 -10 12" + st + ";3200:" + S, "robinet");
            const string k1 = "20 16 64 30 50 46" + gen, k2 = "24 18 56 34 62 30" + gen;
            Bruit(Cles("Quotidien", "Bâtit un château de cartes… qui s'écroule", "0:" + S + ";350:" + k1 + ";700:" + k2 + ";1050:" + k1 + ";1400:" + k2 + ";1750:" + k1 + ";2100:" + k2 + ";2450:10 6 70 10 66 14" + gen + ";2850:8 4 70 8 66 12" + gen + ";3050:-14 -20 120 40 -120 -40" + gen + ";3500:22 30 130 135 -130 -135" + gen + ";4000:24 34 130 137 -130 -137" + gen + ";4400:" + S, "cartes"), "aie", 0.67);
            Osc("Quotidien", "Marteau-piqueur", "12 16 56 20 52 26 20 -18 -18 -14", "12 18 52 28 48 34 20 -20 -18 -16 2", 0.09, 30, "piqueur");
            Osc("Quotidien", "Donne à manger à un animal", "16 14 70 20 -20 40" + gen, "22 18 62 26 -20 40" + gen, 1.0, 5, "mouton");
            Osc("Quotidien", "Caresse un chat", "24 20 40 20 -20 40" + gen, "24 24 58 4 -20 40" + gen, 0.8, 6, "chat");
            Ajouter("Quotidien", "Grimpe à l'échelle et redescend", 5.0, 1, t =>
            {
                double h = t < 0.42 ? Lisse(t / 0.42) : t < 0.58 ? 1 : Lisse((1 - t) / 0.42);
                double f = 2 * Math.PI * 4 * h, s = Math.Sin(f), bout = t > 0.44 && t < 0.56 ? 1 : 0;
                double[] p = L("6 -10 130 10 110 30 40 -60 20 -40 0 0 -2");
                p[I.Ep1] = 128 + 30 * s; p[I.Co1] = 14; p[I.Ep2] = 128 - 30 * s; p[I.Co2] = 14;
                p[I.Ha1] = 34 + 30 * s; p[I.Ge1] = -50 - 30 * s; p[I.Ha2] = 34 - 30 * s; p[I.Ge2] = -50 + 30 * s;
                p[I.Air] = 72 * h;
                if (bout > 0) { double w = Math.Sin(2 * Math.PI * (t - 0.44) / 0.12); p[I.Ep2] = -130 + 20 * w; p[I.Co2] = -20; p[I.Tete] = -20; }      // tout en haut, il fait coucou
                return p;
            }).Objet = "echelle";
            Bruit(Cles("Quotidien", "Le téléphone sonne en pleine sieste", "0:" + Dos + ";700:" + Dos + ";850:10 -20 30 5 30 -5 24 -10 20 -10 0 -72;1050:" + Dos + ";1300:-10 0 60 60 -30 -8" + asol + ";1600:-8 6 78 138 -30 -8" + asol + ";2600:-4 16 76 140 -30 -8" + asol + ";2900:-14 -10 110 20 -30 -8" + asol + ";3200:0 10 25 5 28 -5 15 0 12 0 0 -60;3500:" + Dos, "exclam"), "note", 0.2);
            Bruit(Cles("Quotidien", "Saute pour attraper un biscuit trop haut", "0:" + S + ";300:-2 -20 172 0 -10 12 3 0 -3 0 6;700:-4 -24 178 0 -30 30 3 0 -3 0 8;900:" + Cr + ";1100:-4 -20 178 0 -40 20 6 -20 -10 -40 34;1300:" + Cr + ";1550:-4 -20 178 0 -40 20 6 -20 -10 -40 56;1800:" + Cr + ";2100:0 4 60 124 -10 12" + st + ";2300:0 10 64 136 -10 12" + st + ";2500:0 4 60 124 -10 12" + st + ";2800:" + S, "etagere"), "saut", 0.5);
            Cles("Quotidien", "Cherche son meilleur profil", "0:-4 -6 115 14 -35 105 10 0 -8 0;500:-4 -6 115 14 -35 105 10 0 -8 0;750:10 16 110 10 60 120 14 -20 -10 -6;1250:10 16 110 10 60 120 14 -20 -10 -6;1500:-14 -20 120 6 -150 -40 20 -10 -10 -10;2000:-14 -20 120 6 -150 -40 20 -10 -10 -10;2250:4 -14 118 8 -35 105 40 -70 -4 0;2750:4 -14 118 8 -35 105 40 -70 -4 0;3000:-4 -6 115 14 -35 105 10 0 -8 0", "telephone");
            Bruit(Osc("Quotidien", "Tire la corde de la cloche", "-4 -20 176 0 168 10 8 0 -8 0", "26 14 70 50 60 60 40 -66 24 -60", 0.9, 6, "cloche"), "note", 0.5);
            Bruit(Cles("Quotidien", "Secoue une fiole, qui explose", "0:" + S + ";300:0 10 70 90 -10 12" + st + ";420:0 10 84 70 -10 12" + st + ";540:0 10 70 90 -10 12" + st + ";660:0 10 84 70 -10 12" + st + ";780:0 10 70 90 -10 12" + st + ";900:0 10 84 70 -10 12" + st + ";1100:0 18 70 90 -10 12" + st + ";1250:-26 -30 130 20 -130 -20 20 -20 -24 -10 10 0 -14;1500:-20 -20 110 40 -110 -40 16 -10 -20 -8 0 0 -14;1900:30 24 60 110 50 120 14 -14 -12 -12 0 0 -8;2050:14 10 60 110 50 120 10 -8 -10 -8 0 0 -6;2200:32 26 60 110 50 120 14 -14 -12 -12;2700:" + S, "fiole"), "coup", 0.44);
            Cles("Quotidien", "Tend une émeraude et attend son échange", "0:" + S + ";300:6 4 88 4 -10 12 8 0 -8 0;1200:8 10 86 4 -10 12 8 0 -8 0;1500:-4 -10 60 60 -35 105 8 0 -8 0;1750:-4 -10 60 60 -35 105 26 -4 -8 0;1900:-4 -10 60 60 -35 105 8 0 -8 0;2050:-4 -10 60 60 -35 105 26 -4 -8 0;2300:6 4 88 4 80 10 8 0 -8 0;2900:-6 -14 150 20 -150 -20 8 0 -8 0 10;3300:" + S, "item:emerald");
            Bruit(Osc("Quotidien", "Frappe un bloc musical", "16 4 100 40 -20 40" + gen, "20 12 66 6 -20 40" + gen, 0.6, 8, "blocmusical"), "note", 0.5);

            // --- émotions
            Osc("Émotions", "Voit double, tend la main dans le vide", "-8 -12 94 6 -20 30 12 -8 -10 -6 0 0 -5", "10 12 84 20 -30 20 10 -6 -12 -8 0 0 5", 1.2, 4, "question");
            Cles("Émotions", "Se relève, retombe, et se relève encore", "0:" + Ventre + ";400:" + Ventre + ";800:" + Planche + ";1000:" + Planche + ";1200:" + Ventre + ";1700:" + Ventre + ";2100:" + Planche + ";2500:30 14 40 20 60 60" + gen + ";2900:44 14 30 10 40 60 40 -60 0 -40;3300:20 10 10 20 -10 20 14 -14 -8 -10;3700:-4 -12 170 0 -35 60 8 0 -8 0;4200:-4 -14 174 0 -35 60 8 0 -8 0;4600:" + S);
            Osc("Émotions", "Rit sur le dos en battant des pieds", "0 -6 60 110 56 114 110 -40 60 -90 0 -82", "4 4 66 104 62 108 60 -90 110 -40 0 -78", 0.24, 14);
            Cles("Émotions", "Reste bouche bée, puis applaudit", "0:" + S + ";200:-12 -14 30 10 -30 10" + st + ";1200:-14 -18 30 10 -30 10" + st + ";1400:0 -4 60 60 66 54" + st + ";1520:0 -4 80 30 50 80" + st + ";1640:0 -4 60 60 66 54" + st + ";1760:0 -4 80 30 50 80" + st + ";1880:0 -6 60 60 66 54" + st + ";2000:0 -6 80 30 50 80" + st + ";2120:0 -6 60 60 66 54" + st + ";2240:0 -6 80 30 50 80" + st + ";2600:" + S);
            Cles("Émotions", "Trahi, recule la main sur le cœur", "0:" + S + ";200:-14 -14 -20 150 -40 20 10 -10 -20 -10;700:-10 -10 -22 152 -50 20 -20 -10 20 -20 0 0 -14;1200:-12 -4 -22 152 -50 20 20 -20 -20 -10 0 0 -26;1900:14 26 -16 152 -20 20 8 -8 -8 -8 0 0 -28;2700:16 30 -16 152 -20 20 8 -10 -8 -10 0 0 -28;3100:6 10 30 60 -10 20 20 -20 -14 -6 0 0 -14;3500:" + S);
            Cles("Émotions", "Se réveille sans se souvenir de rien", "0:" + Dos + ";600:" + Dos + ";1000:-10 10 -30 -8 -40 -8" + asol + ";1400:-10 -30 -30 -8 -40 -8" + asol + ";1800:-10 26 -30 -8 -40 -8" + asol + ";2200:0 24 60 70 50 80" + asol + ";2800:0 26 62 60 48 90" + asol + ";3200:0 10 150 115 -40 -8" + asol + ";3800:0 -6 150 125 -40 -8" + asol + ";4200:" + Cr + ";4500:" + S, "question");
            Bruit(Cles("Émotions", "Découvre ses pouvoirs", "0:" + S + ";300:6 22 56 70 46 80" + st + ";900:4 24 66 56 56 66" + st + ";1300:10 10 40 100 30 110 14 -20 -8 -20;1700:12 14 36 106 26 116 16 -24 -10 -24;1900:-10 -20 120 20 -120 -20 14 -10 -14 -10 16;2500:-12 -24 130 14 -130 -14 12 -14 -12 -14 24;2900:-4 -6 60 40 -60 -40 10 -10 -10 -10;3300:" + S, "aura"), "energie", 0.55);
            Osc("Émotions", "Trépigne sur la ligne de départ", "40 -20 60 60 -50 60 40 -60 -24 -20", "44 -26 50 70 -60 50 44 -70 -20 -30 3", 0.2, 16, "exclam");
            Osc("Émotions", "Fait ses adieux, la main contre la vitre", "8 10 96 20 -10 12", "10 20 98 24 -10 12", 2.0, 3);
            Cles("Émotions", "Reprend courage et serre le poing", "0:22 34 10 10 -6 10 10 -10 -4 -10;800:24 36 10 10 -6 10 10 -12 -4 -12;1300:-8 -16 20 30 -20 30" + st + ";1900:-12 -20 20 30 -20 30" + st + ";2200:4 0 70 110 -20 60 12 -8 -10 -6;2900:4 -4 74 114 -24 64 12 -8 -10 -6;3300:" + S);
            Osc("Émotions", "Jaloux, tape du pied et détourne la tête", "-6 -22 35 115 45 105 24 -4 -6 0", "-8 -26 37 115 47 105 6 0 -6 0", 0.5, 7);
            Bruit(Cles("Émotions", "Coup de foudre", "0:" + S + ";200:-10 -10 30 20 -30 20" + st + ";600:-4 0 -22 152 -20 20" + st + ";800:-8 -4 6 126 -20 20" + st + ";1000:-4 0 -22 152 -20 20" + st + ";1200:-8 -4 6 126 -20 20" + st + ";1600:-6 -14 -20 150 -28 158 3 -4 -3 -4 14;2100:0 10 -12 144 -20 150 10 -20 -4 -30 26 0 8;2600:-6 -14 -20 150 -28 158 -4 -30 10 -20 24 0 -8;3100:0 0 -20 150 -28 158 8 -10 -8 -10 8;3400:" + S, "coeur"), "note", 0.1);
            Cles("Émotions", "Pleure de joie", "0:" + S + ";250:-6 -14 160 -10 -160 10 8 0 -8 0 6;600:-6 -16 164 -6 -164 6 8 0 -8 0;1000:14 22 96 140 -20 20 8 -4 -8 -4;1300:16 26 104 132 -20 20 8 -4 -8 -4;1600:14 22 96 140 -20 20 8 -4 -8 -4;1900:-8 -14 160 -10 -160 10 8 0 -8 0 6;2300:-8 -16 164 -6 -164 6 8 0 -8 0;2700:" + S, "larmes");
            Cles("Émotions", "Sent qu'on l'observe", "0:" + S + ";150:-4 -8 20 30 -24 30 8 -8 -8 -8;700:-4 -8 20 30 -24 30 8 -8 -8 -8;1000:4 -28 20 30 -24 30 12 -10 -6 -8;1700:4 -28 20 30 -24 30 12 -10 -6 -8;2000:-8 24 20 30 -24 30 6 -8 -12 -10;2700:-8 24 20 30 -24 30 6 -8 -12 -10;3000:0 -6 40 84 -40 -84" + st + ";3500:0 4 36 80 -36 -80" + st + ";3800:" + S, "question");
            Cles("Émotions", "Reçoit une mauvaise nouvelle au téléphone", "0:" + S + ";300:0 6 76 140 -10 12" + st + ";1000:0 10 76 140 -35 105" + st + ";1200:-10 -10 76 140 -20 20" + st + ";1900:-8 -4 76 140 -20 20" + st + ";2400:14 30 20 20 -6 10 8 -10 -8 -10;2900:22 34 10 10 -2 10 5 -95 -5 -90;3700:26 38 10 8 -2 8 5 -95 -5 -90;4100:" + Cr + ";4400:" + S, "telephone");
            Bruit(Cles("Émotions", "Danse seul… puis voit qu'on le regarde", "0:-6 -10 150 60 -30 100 20 -20 -10 -10;250:6 -10 -30 100 150 -60 -10 -10 20 -20 4;500:-6 -10 150 60 -30 100 20 -20 -10 -10;750:6 -10 -30 100 150 -60 -10 -10 20 -20 4;1000:-6 -10 150 60 -30 100 20 -20 -10 -10;1250:6 -10 -30 100 150 -60 -10 -10 20 -20 4;1400:0 -20 -30 100 150 -60 -6 -6 14 -10;2100:0 -20 -30 100 150 -60 -6 -6 14 -10;2500:0 14 10 12 -10 12" + st + ";2800:0 14 60 120 -10 12" + st + ";3100:0 -16 -30 -50 -35 -45" + st + ";3700:-4 -24 -30 -50 -35 -45" + st + ";4000:" + S, "note"), "note", 0.1);
        }

        static void VingtTroisiemeSuite()
        {
            const string st = " 6 0 -6 0";

            // --- combat
            Bruit(Cles("Combat", "Attrape au lasso et tire", "0:" + G + ";200:-4 -10 170 10 40 90 14 -10 -14 -8;340:-4 -14 200 10 40 90 14 -10 -14 -8;480:-4 -10 160 10 40 90 14 -10 -14 -8;620:-4 -14 200 10 40 90 14 -10 -14 -8;820:20 4 96 0 40 60 34 -36 -24 -10;1150:18 4 94 0 60 30 32 -34 -24 -10;1400:-20 -4 60 90 50 100 10 -30 -30 -20;1600:-10 -2 80 40 70 50 14 -30 -28 -18;1800:-24 -6 56 96 46 106 8 -34 -32 -24;2150:" + G, "lasso"), "swish", 0.38);
            Bruit(Cles("Combat", "Épée : bloque et repousse", "0:" + G + ";200:-6 0 100 60 96 64 12 -16 -20 -14;600:-10 4 96 66 92 70 10 -20 -24 -18 0 0 -6;800:24 0 92 4 88 8 36 -38 -28 -8 0 0 10;1100:24 0 92 4 88 8 36 -38 -28 -8 0 0 10;1500:" + G, "epee"), "coup", 0.14);
            Cles("Combat", "Épée : ruée en avant", "0:" + G + ";250:34 -6 -60 -10 50 100 50 -70 -10 -40;300:34 -6 -60 -10 50 100 50 -70 -10 -40;450:40 0 94 0 -40 20 60 -50 -44 -4 0 0 50;750:36 0 92 0 -40 20 56 -48 -42 -4 0 0 50;1050:4 0 60 60 40 90 14 -20 -14 -14 0 0 26;1400:" + G, "epee");
            Bruit(Cles("Combat", "Épée : salto et frappe plongeante", "0:" + G + ";200:" + Cr + ";400:" + Boule + " 60 120;600:" + Boule + " 84 270;780:30 10 170 10 166 14 40 -60 10 -60 60 360;930:44 6 50 0 46 4 60 -80 -10 -50 0 360;1250:44 6 50 0 46 4 60 -80 -10 -50 0 360;1550:" + G + " 0 360", "epee"), "coup", 0.58);
            Cles("Combat", "Épée : dévie une volée de flèches", "0:" + G + ";130:-4 0 150 30 50 110 14 -15 -14 -10;260:8 4 50 -10 50 110 18 -20 -16 -10;390:-6 -6 120 40 50 110 12 -14 -16 -10;520:4 0 80 -30 50 110 16 -16 -14 -10;650:-8 -8 170 20 50 110 12 -14 -16 -12;780:10 6 40 0 50 110 20 -24 -16 -10;910:-4 0 130 40 50 110 14 -15 -14 -10;1040:6 0 70 -20 50 110 16 -18 -14 -10;1400:" + G, "parefleches");
            Cles("Combat", "Épée : moulinet, puis dans le dos", "0:" + G + ";200:0 0 90 0 -10 12 8 0 -8 0;350:0 0 180 0 -10 12 8 0 -8 0;500:0 0 270 0 -10 12 8 0 -8 0;650:0 0 360 0 -10 12 8 0 -8 0;800:0 0 450 0 -10 12 8 0 -8 0;1000:-4 -4 540 60 -10 12 8 0 -8 0;1250:-4 -6 540 130 -10 12 8 0 -8 0;1700:-4 -8 540 132 -35 105 8 0 -8 0;2000:-4 -8 540 132 -35 105 8 0 -8 0", "epee");
            Bruit(Cles("Combat", "Grappin : se propulse et frappe", "0:" + G + ";200:-4 -10 140 0 -20 40 14 -10 -14 -8;500:-4 -12 146 0 -20 40 14 -14 -14 -12;700:10 -10 150 0 -40 20 10 -40 -10 -60 60 20;950:0 -20 60 110 50 110 86 0 -10 -70 70 -20 30;1100:0 -10 60 110 50 110 70 -30 0 -80 40 -10 30;1250:" + Cr + " 0 0 20;1600:" + G, "grappin"), "swish", 0.12);
            Bruit(Cles("Combat", "Coup de pied plongeant", "0:" + G + ";200:" + Cr + ";450:0 -10 60 80 -60 40 60 -110 40 -100 88;650:-24 10 -50 30 40 90 44 0 70 -120 60 0 8;850:-24 10 -50 30 40 90 44 0 70 -120 6 0 24;1000:" + Cr + " 0 0 14;1300:" + G), "coup", 0.65);
            Cles("Combat", "Ruée, puis déluge de coups", "0:" + G + ";180:34 -10 -50 60 -60 70 50 -70 -30 -30;340:20 0 92 0 60 110 40 -40 -34 -8 0 0 34;440:20 0 60 110 92 0 40 -40 -34 -8 0 0 34;540:20 0 92 0 60 110 40 -40 -34 -8 0 0 36;640:20 0 60 110 92 0 40 -40 -34 -8 0 0 36;740:20 0 92 0 60 110 40 -40 -34 -8 0 0 38;840:20 0 60 110 92 0 40 -40 -34 -8 0 0 38;980:8 0 -60 60 60 110 20 -30 -20 -20 0 0 34;1120:30 6 96 0 40 110 46 -46 -36 -6 0 0 42;1400:20 4 90 0 40 110 36 -36 -30 -6 0 0 34;1750:" + G);
            Bruit(Cles("Combat", "Frappe le sol des deux poings", "0:" + G + ";250:-14 -16 170 20 166 24 10 -8 -14 -10;420:-10 -14 174 10 170 14 20 -40 0 -40 40;640:56 10 40 0 36 4 66 -112 50 -100;1100:56 10 40 0 36 4 66 -112 50 -100;1500:" + G, "onde"), "coup", 0.42);
            Osc("Combat", "Se protège dans un champ de force", "12 10 110 60 104 66 24 -36 -16 -24", "16 14 106 66 100 72 28 -44 -12 -30", 0.5, 8, "champ");
            Osc("Combat", "Tire sur ses chaînes", "34 6 -60 0 -70 0 40 -44 -30 -10 0 0 6", "16 0 -74 10 -84 10 30 -36 -24 -14", 0.8, 7, "enchaine");
            Bruit(Cles("Combat", "Brise ses chaînes", "0:" + S + ";300:30 6 -60 0 -70 0 40 -44 -30 -10 0 0 4;600:20 4 -70 10 -80 10 34 -40 -26 -14;900:36 10 -60 0 -70 0 42 -48 -30 -10 0 0 6;1200:40 14 -56 0 -66 0 44 -52 -30 -10 0 0 8;1400:-12 -24 120 30 -120 -30 16 -8 -18 -8;2000:-16 -30 130 20 -130 -20 18 -8 -20 -8;2500:" + S, "chaines"), "coup", 0.55);
            Cles("Combat", "Se dégage d'une prise", "0:-10 -10 50 110 46 114 10 -10 -14 -10;150:-4 -6 50 110 46 114 14 -10 -10 -10 0 0 4;300:-12 -10 50 110 46 114 8 -10 -16 -10 0 0 -4;450:-4 -6 50 110 46 114 14 -10 -10 -10 0 0 4;600:24 20 60 100 56 104 24 -36 -10 -24;780:-20 -20 -70 -20 60 100 10 -10 -20 -14;950:20 0 -20 40 90 0 30 -36 -24 -10 0 0 8;1300:" + G);
            Bruit(Cles("Combat", "Dessine une créature et la lance à l'attaque", "0:" + S + ";250:0 -4 60 30 -10 12 8 0 -8 0;450:0 -10 110 40 -10 12 8 0 -8 0;650:-2 -18 170 10 -10 12 8 0 -8 0;850:-4 -14 200 -20 -10 12 8 0 -8 0;1050:0 -4 130 -40 -10 12 8 0 -8 0;1250:2 4 70 0 -10 12 8 0 -8 0;1450:-8 -8 -50 60 40 60 12 -10 -14 -8;1650:24 0 94 0 -50 20 38 -38 -28 -8 0 0 8;2300:24 -2 96 0 -50 20 38 -38 -28 -8 0 0 8;2700:" + S, "creature"), "energie", 0.6);
            Cles("Combat", "Trois coups en plein vol", "0:" + G + ";200:" + Cr + ";400:0 -6 60 100 55 110 60 -100 40 -90 66;520:10 0 92 0 55 110 60 -100 30 -80 76;640:10 0 55 110 92 0 30 -80 60 -100 78;760:-10 -6 60 100 40 90 86 0 30 -110 70;900:6 0 60 80 50 80 40 -60 10 -50 40;1080:" + Cr + ";1350:" + G);
            Bruit(Cles("Combat", "Lance : charge et double estoc", "0:" + G + ";250:-6 -4 20 60 -60 120 14 -20 -20 -16;420:26 0 62 0 -20 110 40 -42 -32 -8 0 0 14;600:6 0 20 60 -60 120 20 -26 -20 -14 0 0 6;760:30 0 64 0 -16 106 44 -46 -34 -8 0 0 18;1050:28 0 62 0 -18 108 42 -44 -32 -8 0 0 16;1400:" + G, "baton2"), "swish", 0.26);
            Bruit(Cles("Combat", "Claque des mains, onde de choc", "0:" + G + ";300:-12 -14 92 0 -92 0 16 -10 -16 -10;450:-14 -16 100 0 -100 0 16 -12 -16 -12;580:10 4 84 4 80 8 22 -24 -18 -12;950:10 6 84 4 80 8 22 -24 -18 -12;1350:" + G, "onde"), "coup", 0.43);
            Cles("Combat", "Pare en reculant", "0:" + G + ";180:-6 2 110 70 60 90 -14 -20 20 -16 0 0 -10;340:" + G + " 0 0 -16;520:-6 2 60 90 110 70 -14 -20 20 -16 0 0 -26;680:" + G + " 0 0 -30;860:-8 0 110 70 60 90 -14 -20 20 -16 0 0 -36;1060:14 0 92 0 50 110 30 -30 -26 -8 0 0 -20;1400:" + G);
            Bruit(Cles("Combat", "Glisse sous le coup, puis uppercut", "0:" + G + ";200:" + Cr + ";420:-50 30 -40 0 -50 0 88 0 60 -110 0 0 22;700:-50 30 -40 0 -50 0 88 0 60 -110 0 0 40;900:" + Cr + " 0 0 36;1080:-8 -12 172 8 40 110 14 -10 -18 -20 18 0 34;1300:-4 -8 170 8 40 110 14 -10 -18 -20 0 0 24;1650:" + G), "swish", 0.2);

            // --- acrobaties
            Bruit(Cles("Acrobaties", "Tourne en boule sur place, puis jaillit", "0:" + S + ";200:" + Cr + ";400:" + Boule + " 0 120;1300:" + Boule + " 2 1260;1560:" + Boule + " 74 1500;1800:-4 -10 150 20 -150 -20 20 -30 -10 -30 60 1800;2050:" + Cr + " 0 1800;2350:" + S + " 0 1800"), "grandsaut", 0.55);
            Bruit(Cles("Acrobaties", "Rebondit de mur en mur", "0:" + S + ";200:20 0 50 60 -50 60 50 -60 -30 -40;400:10 -10 110 20 100 30 60 -60 80 -70 24 -10 40;580:0 -14 150 10 -60 20 20 -40 -30 -20 52 0 4;780:-10 -10 -110 -20 -100 -30 -60 -20 -70 -20 70 10 -40;980:0 -14 160 10 -160 -10 20 -40 -10 -30 100 0 0;1250:6 5 120 40 -120 -40 20 -30 -15 -40 40;1430:" + Cr + ";1730:" + S), "saut", 0.22);
            Cles("Acrobaties", "Se hisse sur un bloc à la force des bras", "0:" + S + ";300:20 10 80 10 76 14 20 -20 -10 -10 0 0 10;600:30 0 60 10 56 10 10 -40 -10 -60 18 0 18;900:50 0 20 0 16 0 20 -60 -10 -40 40 0 30;1200:30 10 10 20 0 30 80 -110 20 -90 48 0 48;1550:-6 -12 160 -10 -160 10 8 0 -8 0 48 0 54;2200:-8 -16 164 -6 -164 6 8 0 -8 0 48 0 54;2400:" + Cr + " 48 0 48;2650:-6 -10 120 20 -120 -20 30 -50 10 -40 58 0 20;2900:" + Cr + ";3200:" + S, "rebord");
            Bruit(Cles("Émotions", "Monte sur la plus haute marche du podium", "0:" + S + ";200:" + Cr + ";450:-4 -10 150 20 -150 -20 40 -60 10 -50 72 0 26;700:" + Cr + " 48 0 54;950:-6 -15 160 -10 -160 10 8 0 -8 0 48 0 54;1400:-10 -20 166 -4 -166 4 8 0 -8 0 52 0 54;1900:40 20 60 110 -35 105 8 0 -8 0 48 0 54;2300:-6 -15 160 -10 -160 10 8 0 -8 0 48 0 54;2600:" + Cr + " 48 0 54;2850:-6 -10 120 20 -120 -20 30 -50 10 -40 60 0 24;3100:" + Cr + ";3400:" + S, "vainqueur"), "tada", 0.26);
            Bruit(Cles("Acrobaties", "Saut, rebond en l'air et salto", "0:" + S + ";180:" + Cr + ";400:-4 -10 150 20 -160 -10 30 -50 -10 -30 56;540:16 0 -20 20 -30 20 56 -100 46 -94 46;760:" + Boule + " 92 150;960:" + Boule + " 80 290;1180:" + Cr + " 0 360;1480:" + S + " 0 360"), "grandsaut", 0.36);
            Cles("Acrobaties", "Marche au plafond", "0:" + S + ";200:" + Cr + ";450:" + Boule + " 50 110;750:0 0 170 0 -170 0 26 -6 -26 -30 60 180;1100:0 0 -170 10 170 10 -26 -30 26 -6 60 180;1450:0 0 170 0 -170 0 26 -6 -26 -30 60 180;1800:0 0 -170 10 170 10 -26 -30 26 -6 60 180;2150:0 0 170 0 -170 0 10 -6 -10 -10 60 180;2400:" + Boule + " 60 280;2650:" + Cr + " 0 360;2950:" + S + " 0 360");
            // un looping : les pieds suivent un cercle ; la hauteur est celle de la hanche, sur un cercle plus petit
            Ajouter("Acrobaties", "Court dans un looping", 1.7, 1, t =>
            {
                double a = 2 * Math.PI * t, f = 2 * Math.PI * 6 * t, s = Math.Sin(f), c = Math.Cos(f);
                const double grand = 80, hanche = 38;
                double[] p = L("12 -6 0 0 0 0 0 0 0 0");
                p[I.Ep1] = -50 * s; p[I.Co1] = 80; p[I.Ep2] = 50 * s; p[I.Co2] = 80;
                p[I.Ha1] = 44 * s; p[I.Ha2] = -44 * s; p[I.Ge1] = -10 - 80 * Math.Max(0, c); p[I.Ge2] = -10 - 80 * Math.Max(0, -c);
                p[I.Rot] = -360 * t;
                Dessin.Os o = Dessin.Calculer(p, false);
                p[I.X] = (grand - hanche) * Math.Sin(a);
                p[I.Air] = Math.Max(0, grand - (grand - hanche) * Math.Cos(a) + o.Hanche.Y);
                return p;
            });
            Cles("Acrobaties", "Vol plané, puis roulade", "0:" + S + ";200:" + Cr + ";450:-6 -20 92 0 -92 0 -6 0 -14 0 70 60;850:-6 -20 96 0 -96 0 -10 0 -10 0 56 76;1050:20 10 150 10 146 14 30 -30 20 -20 14 110;1220:" + Boule + " 0 200;1400:" + Boule + " 0 300;1560:" + Cr + " 0 360;1860:" + S + " 0 360");
            Bruit(Cles("Acrobaties", "Chute libre, puis se réceptionne", "0:" + S + ";200:" + Cr + ";550:-4 -10 170 0 -170 0 4 0 -4 0 120;900:0 -20 100 40 -100 -40 20 -60 10 -70 150 84;1150:0 -24 120 20 -80 -60 0 -70 30 -50 148 88;1400:0 -20 80 60 -120 -20 30 -50 0 -70 146 84;1650:0 -24 120 20 -80 -60 0 -70 30 -50 140 88;1950:" + Boule + " 70 220;2200:" + Cr + " 0 360;2500:" + S + " 0 360"), "atterrit", 0.87);
            Bruit(Cles("Acrobaties", "Atterrit en héros et relève la tête", "0:" + S + ";200:" + Cr + ";500:-4 -10 170 0 -60 20 10 -20 -10 -40 100;800:6 5 140 20 -120 -40 20 -30 -15 -40 40;920:32 14 20 0 -105 -15 70 -120 -10 -100;1600:34 18 20 0 -105 -15 70 -120 -10 -100;1900:32 -34 20 0 -105 -15 70 -120 -10 -100;2500:32 -36 20 0 -105 -15 70 -120 -10 -100;2900:" + S), "atterrit", 0.31);
            Osc("Acrobaties", "Passe d'une main sur l'autre, tête en bas", "0 10 180 0 100 10 30 -40 -20 -10 0 172", "0 10 100 10 180 0 -20 -10 30 -40 0 188", 0.7, 6);

            // --- sport
            Func<double, double[]> course = Course.Pose;
            Ajouter("Sport", "Court sur un tapis de course", 0.46, 16, t => course(t)).Objet = "tapis";
            Anim culbute = Cles(null, "Culbute", "0:30 -10 120 20 -60 20 60 -40 -50 -30 0 0 -20;250:-30 -20 130 0 -130 0 60 -10 20 -20 14 -30 -50;450:" + Dos + " -74;1300:" + Dos + " -74;1700:-10 0 -30 -8 -40 -8 90 0 84 0 0 0 -60;2100:" + Cr + " 0 0 -40;2500:" + S);
            Bruit(Ajouter("Sport", "Tapis de course : trop vite, il est éjecté", 5.0, 1, t =>
            {
                if (t >= 0.5) return culbute.Pose((t - 0.5) / 0.5);
                double u = t / 0.5, tours = 2 + 7 * u * u * u + 3 * u;      // il accélère, s'affole, et recule peu à peu
                double[] p = course(tours - Math.Floor(tours));
                p[I.X] = 10 * u - 30 * u * u; p[I.Torse] += 14 * u;
                if (u > 0.7) { p[I.Ep1] = 120 + 40 * Math.Sin(40 * u); p[I.Ep2] = -120 + 40 * Math.Sin(40 * u + 2); }
                return p;
            }), "glisse", 0.5);
            Trouver("Tapis de course : trop vite, il est éjecté").Objet = "tapis";
            Bruit(Cles("Sport", "Franchit la ligne d'arrivée", "0:24 0 60 80 -50 60 60 -70 -40 -20 4;150:24 0 -50 60 60 80 -40 -20 60 -70 4;300:24 0 60 80 -50 60 60 -70 -40 -20 4;450:24 0 -50 60 60 80 -40 -20 60 -70 4;600:-16 -24 150 0 -150 0 50 -40 -30 -20 6;900:-18 -28 156 0 -156 0 20 -20 -20 -20;1500:-8 -16 160 -10 -160 10 8 0 -8 0;1900:46 16 28 0 22 0 14 -12 -4 -12;2300:50 18 28 0 22 0 14 -14 -4 -14;2700:46 16 28 0 22 0 14 -12 -4 -12;3100:" + S, "arrivee"), "tada", 0.2);
            Osc("Sport", "Escalade la glace au piolet", "4 -12 160 10 100 60 70 -90 10 -20 16", "4 -16 100 60 160 10 20 -30 70 -90 30", 0.8, 6, "piolet");
            Cles("Sport", "Échauffement de ninja", "0:" + S + ";300:0 0 60 110 60 110" + st + ";600:20 16 60 110 60 110" + st + ";900:0 -4 60 110 60 110" + st + ";1150:14 0 90 0 -90 0 60 -90 -40 -4;1700:14 0 92 0 -92 0 62 -94 -42 -4;1950:0 0 60 100 55 110 14 -14 -14 -10;2150:-24 -6 60 90 40 80 110 0 -8 -10;2450:-24 -6 60 90 40 80 112 0 -8 -10;2700:0 0 60 100 55 110 14 -14 -14 -10;2950:0 0 60 110 60 110" + st + ";3300:" + S, "bandeau");
            Osc("Sport", "Posture de la grue, bandeau au vent", "0 -4 120 20 -120 -20 90 -100 0 0", "4 -8 134 -10 -134 10 96 -108 0 -4", 1.6, 4, "bandeau");

            // --- danses
            Ajouter("Danses", "Danse du bonhomme gonflable", 1.0, 8, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("0 0 150 0 -150 0 6 0 -6 0");
                p[I.Torse] = 26 * Math.Sin(f); p[I.Tete] = 30 * Math.Sin(f - 0.9); p[I.Ep1] = 140 + 40 * Math.Sin(2 * f); p[I.Co1] = 50 * Math.Sin(2 * f - 1.1);
                p[I.Ep2] = -140 + 40 * Math.Sin(2 * f + 1.4); p[I.Co2] = 50 * Math.Sin(2 * f + 0.3); p[I.Ha1] = 6 - 8 * Math.Sin(f); p[I.Ha2] = -6 - 8 * Math.Sin(f); p[I.Ge1] = p[I.Ge2] = -10 * Math.Abs(Math.Sin(f));
                return p;
            }).Objet = "ventilo";
            Osc("Danses", "Danse de l'épouvantail", "0 14 90 -80 -90 80 10 -14 -10 -14", "0 -14 90 -50 -90 50 20 -34 -4 -6", 0.6, 10, "chapeau");
            Bruit(Osc("Danses", "Danse des mineurs", "-6 -8 150 40 -35 105 40 -60 -8 -6", "14 10 50 10 -35 105 -8 -6 40 -60", 0.5, 12, "pioche"), "coup", 0.5);
            Osc("Danses", "Danse du roi", "-8 -10 60 80 -35 105 40 -50 -8 -4 0 0 -5", "8 -10 -35 105 60 80 -8 -4 40 -50 0 0 5", 0.6, 10, "couronne");
            Osc("Danses", "Danse du cuisinier", "0 -8 150 30 60 90 30 -40 -10 -8 4", "0 8 60 90 150 30 -10 -8 30 -40 4", 0.45, 12, "toque");
            Osc("Danses", "Danse du héros, cape au vent", "-6 -14 176 0 -35 105 24 -30 -10 -6", "10 -6 92 0 -35 105 -8 -4 30 -36 6", 0.5, 10, "cape");
            Cles("Danses", "Solo sous un projecteur", "0:0 0 30 30 -30 30" + st + ";500:-10 -20 140 10 -60 10 20 -10 -14 -4;1000:20 10 60 -10 -140 -10 60 -70 -30 -6;1500:-6 -10 120 20 -120 -20 90 -110 0 -4;2000:0 -14 176 0 -176 0 2 0 -2 0 20;2300:20 10 -60 0 -80 0 50 -80 -20 -40;2800:-16 -24 150 0 -40 10 20 -10 -20 -6;3400:60 20 -30 0 -40 0 10 0 -20 -10;4000:0 0 30 30 -30 30" + st, "projecteur");
            Cles("Danses", "Shim sham", "0:0 0 40 60 -30 60" + st + ";200:0 0 60 50 -50 50 30 -4 -6 -10 0 0 4;400:0 0 40 60 -30 60" + st + ";600:0 0 -30 60 60 50 -6 -10 30 -4 0 0 -4;800:0 0 40 60 -30 60" + st + ";950:8 0 60 80 60 80 34 -60 -8 -10;1100:0 0 40 60 -30 60 -10 -20 14 -6;1250:8 0 60 80 60 80 -8 -10 34 -60;1400:0 -8 150 10 -150 -10 10 0 -10 0 8;1600:0 0 40 60 -30 60" + st, "note");
            Cles("Danses", "Hustle", "0:-6 -12 -35 105 150 -10 20 -10 -10 -4;300:8 6 -35 105 30 -20 -8 -4 24 -14;600:-6 -12 -35 105 150 -10 20 -10 -10 -4;900:8 6 -35 105 30 -20 -8 -4 24 -14;1200:-6 -12 150 -10 -35 105 -10 -4 20 -10;1500:8 6 30 -20 -35 105 24 -14 -8 -4;1800:-6 -12 150 -10 -35 105 -10 -4 20 -10;2100:8 6 30 -20 -35 105 24 -14 -8 -4;2400:-6 -12 -35 105 150 -10 20 -10 -10 -4", "note");
            Osc("Danses", "Danse du crabe", "20 0 110 80 -110 -80 80 -110 20 -100 0 0 -9", "20 0 130 50 -130 -50 20 -100 80 -110 0 0 9", 0.5, 12, "pinces");

            Ralenti("Épée : salto et frappe plongeante", "Épée : ruée en avant", "Coup de pied plongeant", "Trois coups en plein vol", "Frappe le sol des deux poings", "Brise ses chaînes", "Grappin : se propulse et frappe", "Glisse sous le coup, puis uppercut",
                "Rebondit de mur en mur", "Saut, rebond en l'air et salto", "Court dans un looping", "Vol plané, puis roulade", "Atterrit en héros et relève la tête", "Tourne en boule sur place, puis jaillit");
        }

        // ------------------------------------------------------------ vingt-quatrième fournée : d'après une soixantaine de vidéos courtes
        // (les mouvements seulement ; les accessoires sont dans Accessoires.Suite)

        static void VingtQuatrieme()
        {
            // --- en chemin
            Pas("Avance caché sous un carton", 16, 12, 0, 0, 34, 0, 30, 0.8, 5, 92, 56).Objet = "cachette";
            Pas("Avance à couvert derrière un buisson", 15, 12, 0, 0, 40, 0, 26, 0.9, 1, 92, 56).Objet = "buisson";
            Pas("Avance, un ballon en équilibre sur la tête", 18, 24, 0, 0, -2, 0, 36, 1.2, 6).Objet = "ballontete";
            Avec(Pas("Avance, une tour de blocs sur la tête", 14, 18, 0, 0, 0, 0, 28, 1.4, 6), (t, p) => p[I.Tete] = 0).Objet = "blocstete";
            Anim bonds = Ajouter("Déplacements", "Bondit de gros ballon en gros ballon", 0.85, 1, t =>
            {
                double u = 4 * t * (1 - t);
                double[] p = Mix(L("20 0 -50 20 -60 20 56 -104 46 -98"), L("-2 -8 130 20 -120 -20 40 -60 -20 -50"), Lisse(u * 1.5));
                p[I.Air] = 34 + 62 * u;
                return p;
            });
            bonds.Deplace = true; bonds.Vitesse = 140 / 0.85; bonds.Son = "saut"; bonds.Objet = "grosballon";
            Avec(Pas("Avance en équilibre sur une boule de cirque", 14, 24, 0, 0, 3, 0, 44, 0.9, 6), (t, p) => p[I.Air] += 55).Objet = "boulecirque";
            Route("Vole à tire-d'aile", 200, 0.6, "6 -18 60 40 -40 -30 4 -6 -8 -12 52 68", "-2 -14 80 30 -60 -20 10 -10 -2 -6 70 64", "ailes");
            Route("Plane, les ailes déployées", 150, 2.0, "2 -20 100 0 -100 0 2 0 -4 0 70 74", "-2 -16 92 0 -92 0 4 -4 -2 0 84 70", "ailes");
            Route("Vole à cheval sur un balai", 230, 1.1, "30 -16 70 10 60 20 40 -70 20 -60 56 0", "34 -20 70 10 60 20 44 -74 24 -64 70 -4", "balaivolant");
            Route("Voyage à dos d'abeille", 150, 0.5, "10 -6 60 30 50 40 60 -70 50 -66 56 4", "14 -8 64 26 54 36 60 -70 50 -66 64 -2", "abeille");
            Route("S'envole au bout d'un bouquet de ballons", 45, 2.4, "0 -12 176 4 30 20 12 -14 -8 -20 46 5", "0 -16 180 0 40 30 -4 -20 10 -14 62 -5", "ballons");
            Route("Voyage accroché à trois poules", 60, 0.8, "0 -14 176 4 20 20 24 -40 -10 -30 40 6", "0 -18 180 0 -30 -20 -10 -30 24 -40 54 -4", "poules");
            PasAvec("Se promène avec un ballon au bout d'un fil", "ballonfil", 60, 34, 20, 26, 48, 1.1, 0, -6);
            PasAvec("Promenade élégante, la canne à la main", "cannemarche", 34, 6, 22, 24, 46, 1.1, -4, -4);
            Avec(PasAvec("Avance courbé sur sa canne", "cannemarche", 52, 4, 10, 14, 18, 1.6, 36, 6), (t, p) => { p[I.Ep2] = -34; p[I.Co2] = -40; p[I.Tete] += 2 * Math.Sin(16 * Math.PI * t); });
            Avec(PasAvec("Emporte un grand tableau sans un bruit", "tableau", 62, 44, 18, 62, 34, 1.4, 14, -10), (t, p) => { p[I.Ep2] = 50; p[I.Co2] = 54; });
            Avec(PasAvec("Porte une pile de livres qui vacille", "pilelivres", 40, 54, 12, 16, 28, 1.3, -8, -8), (t, p) => { p[I.Ep2] = 34; p[I.Co2] = 60; });
            Route("Chevauche un cochon", 95, 0.5, "4 -6 60 20 50 30 56 -60 48 -56 9", "10 -8 64 14 54 24 56 -60 48 -56 16", "cochon");
            Avec(Pas("Avance sur des échasses", 18, 12, 0, 0, 0, 0, 46, 1.3), (t, p) => { double s = Math.Sin(2 * Math.PI * t); p[I.Air] += 39; p[I.Ep1] = 22 + 12 * s; p[I.Co1] = 50; p[I.Ep2] = 14 - 12 * s; p[I.Co2] = 50; }).Objet = "echasses";
            PasAvec("Avance à la lampe torche", "lampe", 78, 8, 20, 26, 34, 1.2, 8, 2);
            Route("Rampe, la lampe torche au poing", 28, 1.2, "-6 -28 158 18 84 84 36 -70 -6 -4 0 82", "-6 -28 164 12 114 60 -6 -4 36 -70 0 82", "lampe");
            Route("Voyage dans une bulle", 36, 2.6, "-6 -10 110 20 -100 -20 30 -50 10 -40 26 -4", "4 -6 130 10 -120 -10 40 -60 0 -30 44 6", "bulle");
            Anim gambade = Ajouter("Déplacements", "Gambade comme un enfant", 0.72, 1, t =>
            {
                double f = 2 * Math.PI * t, s = Math.Sin(f), u = Math.Max(0, s), d = Math.Max(0, -s);
                double[] p = L("4 -6 0 20 0 20 0 0 0 0");
                p[I.Ha1] = -22 + 92 * u; p[I.Ge1] = -12 - 88 * u; p[I.Ha2] = -22 + 92 * d; p[I.Ge2] = -12 - 88 * d;
                p[I.Air] = 20 * Math.Abs(s); p[I.Tete] += 8 * Math.Cos(f); p[I.Ep1] = 100 * d - 60 * u; p[I.Ep2] = 100 * u - 60 * d;
                return p;
            });
            gambade.Deplace = true; gambade.Vitesse = 125;
            Avec(Pas("Se pavane à grands coups de bras", 30, 34, 70, 24, -10, 4, 74, 0.95), (t, p) => p[I.Tete] = -4 + 10 * Math.Sin(4 * Math.PI * t));
            Avec(Pas("Marche plié en deux, les bras ballants", 15, 18, 0, 0, 64, 0, 22, 1.6), (t, p) => { double s = Math.Sin(2 * Math.PI * t); p[I.Ep1] = 6 + 14 * s; p[I.Co1] = 4; p[I.Ep2] = 2 - 14 * s; p[I.Co2] = 4; p[I.Tete] = 34; });
            Pas("Rase le sol à pas de géant", 42, 34, 30, 50, 48, 0, 52, 1.5, 0, 58, 34);
            Pas("Marche comme sur des ressorts", 24, 26, 34, 40, 0, 18, 84, 0.72);
            Avec(PasAvec("Avance prudemment, l'épée sur l'épaule", "epee", 58, 150, 18, 22, 34, 1.3, 8, 0), (t, p) => p[I.Tete] = 14 * Math.Sin(2 * Math.PI * t));
            Avec(Pas("Défile en jouant de la cornemuse", 24, 64, 0, 0, -4, 0, 50, 0.95), (t, p) => { double w = 3 * Math.Sin(4 * Math.PI * t); p[I.Ep1] = 60 + w; p[I.Co1] = 90; p[I.Ep2] = 34 - w; p[I.Co2] = 102; p[I.Tete] = 4; }).Objet = "cornemuse";
            Avec(Pas("Marche en musique, casque sur les oreilles", 24, 34, 26, 40, 2, 4, 58, 0.9), (t, p) => { p[I.Tete] = 14 * Math.Sin(4 * Math.PI * t); p[I.Torse] += 4 * Math.Cos(4 * Math.PI * t); }).Objet = "casqueaudio";
            Pas("File si vite qu'il laisse des images derrière lui", 50, 104, 60, 90, 22, 9, 320, 0.4).Objet = "trainee";
            Route("Glisse en laissant des images derrière lui", 260, 1.0, "34 -14 -60 -10 -70 -10 50 -70 -40 -10", "38 -18 -66 -10 -76 -10 54 -74 -36 -14", "trainee");
            Avec(PasAvec("Apporte un poussin sur la pointe des pieds", "poussin", 46, 62, 14, 40, 30, 1.2, 12, 12), (t, p) => { p[I.Ep2] = 38; p[I.Co2] = 70; });
            Avec(Pas("Perdu, se retourne à chaque pas", 18, 22, 0, 0, 8, 0, 28, 1.5), (t, p) => { double w = Math.Tanh(3 * Math.Sin(2 * Math.PI * t)); p[I.Tete] = 4 - 26 * w; p[I.Torse] = 6 - 6 * w; p[I.Ep1] = 40 + 20 * w; p[I.Co1] = 60; p[I.Ep2] = -30 + 20 * w; p[I.Co2] = -40; });

            // --- un trait, un rond : de quoi s'amuser
            Bruit(Cles("Quotidien", "Pince une corde tendue et la fait vibrer", "0:" + S + ";480:8 4 27 80 -10 12 6 0 -6 0;896:14 2 92 6 -10 12 6 0 -6 0;1000:14 2 92 6 -10 12 6 0 -6 0;1230:-6 -4 34 117 -30 30 12 -6 -14 -6;1300:-8 -6 98 112 -30 30 12 -6 -14 -6;1520:-10 10 150 128 -150 -128 14 -8 -14 -8;1720:-6 14 150 128 -150 -128 12 -10 -12 -8;1920:-10 10 150 128 -150 -128 14 -8 -14 -8;2120:-6 14 150 128 -150 -128 12 -10 -12 -8;2500:-8 10 150 128 -150 -128 6 0 -6 0;3200:" + S, "cordevibre"), "note", 0.4);
            Bruit(Cles("Quotidien", "S'amuse avec un cercle : volant, ballon, cerceau", "0:" + S + ";450:-6 -22 128 24 -20 20 6 0 -6 0;1000:-4 -14 103 6 -20 20 6 0 -6 0;1250:2 2 53 60 31 86 6 0 -6 0;1512:4 2 61 39 14 104 6 0 -6 0;1780:6 8 71 61 9 78 6 0 -6 0;2050:2 -4 60 6 56 96 6 0 -6 0;2320:6 8 71 61 9 78 6 0 -6 0"
                + ";2592:10 8 44 30 -40 20 12 -12 -14 -8;2700:12 10 44 6 -40 20 14 -16 -14 -10;2950:8 4 47 37 -40 20 12 -12 -14 -8;3200:12 10 44 6 -40 20 14 -16 -14 -10;3450:8 4 47 37 -40 20 12 -12 -14 -8;3700:12 10 44 6 -40 20 14 -16 -14 -10;3950:8 4 47 37 -40 20 12 -12 -14 -8"
                + ";4176:6 6 49 20 16 65 12 -12 -14 -8;4600:4 0 43 61 17 93 6 0 -6 0;4850:18 8 35 6 11 31 30 -50 10 -40;4968:6 -6 47 75 28 100 14 -20 -4 -18;5120:-6 -20 168 0 164 4 4 -4 -8 -4;5600:-4 -20 150 0 -150 0 6 0 -6 0;6192:0 0 110 40 -110 -40 6 0 -6 0"
                + ";6330:-8 4 110 40 -110 -40 14 -8 0 -4;6470:8 -4 110 40 -110 -40 0 -4 -14 -8;6610:-8 4 110 40 -110 -40 14 -8 0 -4;6750:8 -4 110 40 -110 -40 0 -4 -14 -8;6890:-8 4 110 40 -110 -40 14 -8 0 -4;7200:" + S, "rond"), "pop", 0.14);
            Osc("Danses", "Danse avec un zigzag en accordéon", "-4 -8 96 6 -44 -88 30 -36 -8 -4 0 0 -4", "8 8 -40 104 0 -65 -8 -4 30 -36 0 0 4", 0.7, 10, "zigzag");
            Bruit(Osc("Acrobaties", "Rebondit sur un ressort géant", "18 4 -40 30 -50 30 56 -104 46 -98 12", "-4 -14 150 20 -150 -20 10 -8 -10 -8 100", 0.95, 8, "ressort"), "saut", 0.03);
            Cles("Émotions", "Essaie toutes les têtes : content, triste, fâché, étonné", "0:" + S + ";420:0 10 130 120 -130 -120 6 0 -6 0;620:-4 -10 150 20 -150 -20 8 0 -8 0;900:" + Cr + ";1150:-6 -14 164 6 -164 -6 10 -10 -14 -20 34;1400:" + Cr + ";1650:-4 -8 150 20 -150 -20 8 0 -8 0;1890:0 10 130 120 -130 -120 6 0 -6 0"
                + ";2200:24 34 6 4 -4 6 10 -12 -4 -12;2600:28 40 4 4 -2 4 10 -14 -4 -14;3000:26 36 6 4 -4 6 10 -12 -4 -12;3360:4 14 130 120 -130 -120 6 0 -6 0;3600:12 4 50 100 -50 -100 14 -10 -14 -10;3800:12 6 60 100 -40 -100 44 -66 -12 -8;3950:14 6 50 100 -50 -100 14 -10 -14 -10;4200:12 6 60 100 -40 -100 44 -66 -12 -8;4350:14 6 50 100 -50 -100 14 -10 -14 -10;4830:0 10 130 120 -130 -120 6 0 -6 0"
                + ";5080:-16 -14 130 108 -130 -108 16 -10 -18 -8 0 0 -8;5800:-14 -12 130 110 -130 -110 16 -10 -18 -8 0 0 -8;6090:0 10 130 120 -130 -120 6 0 -6 0;6350:-4 -6 100 60 -35 105 6 0 -6 0;6720:-4 -6 104 56 -35 105 6 0 -6 0;7000:" + S, "visages");
            Cles("Gestes", "Se dessine une moustache", "0:" + S + ";300:4 0 60 60 -10 12 6 0 -6 0;560:0 -6 100 100 -10 12 6 0 -6 0;720:2 -4 96 108 -10 12 6 0 -6 0;880:0 -6 102 98 -10 12 6 0 -6 0;1040:2 -4 96 108 -10 12 6 0 -6 0;1300:0 -6 100 100 -10 12 6 0 -6 0;1500:0 0 30 30 -10 12 6 0 -6 0;1800:-8 -12 94 112 -35 105 14 -4 -14 -4;2050:-8 -12 86 104 -35 105 14 -4 -14 -4;2300:-8 -12 96 114 -35 105 14 -4 -14 -4;2800:" + S, "moustache");
            Cles("Émotions", "Découvre qu'il a des doigts", "0:" + S + ";400:4 16 44 104 11 131 6 0 -6 0;900:4 18 57 93 11 123 6 0 -6 0;1200:4 12 30 111 57 113 6 0 -6 0;1500:4 18 57 93 11 123 6 0 -6 0;1800:4 12 30 111 57 113 6 0 -6 0;2100:4 18 63 91 28 126 6 0 -6 0;2400:" + Cr + ";2650:-6 -16 160 10 -160 -10 10 -20 -14 -30 30;2900:" + Cr + ";3150:-4 -10 150 20 -150 -20 8 0 -8 0;3600:" + S, "doigts");

            // --- sur scène et à la fête
            Osc("Quotidien", "Fait tourner une assiette au bout d'une baguette", "-4 -22 138 6 -60 -20 8 -4 -8 -4 0 0 -3", "4 -20 145 6 -70 -10 8 -4 -8 -4 0 0 3", 0.8, 8, "assiette");
            Anim bouteille = Cles("Quotidien", "Fait atterrir une bouteille debout", "0:4 4 31 36 -10 12 6 0 -6 0;260:12 8 -8 42 -10 12 14 -14 -10 -8;504:-2 -6 90 6 -20 20 8 -4 -8 -4;800:6 10 60 40 -30 30 14 -14 -10 -8;1176:20 16 30 60 -40 40 30 -40 -14 -14;1420:24 18 30 64 -40 44 32 -44 -14 -16;1650:-10 -18 164 6 -164 -6 14 -20 -14 -30 28;1900:-8 -14 150 30 -150 -30 10 -10 -12 -10;2120:-10 -18 164 6 -164 -6 14 -20 -14 -30 22;2380:-6 -10 120 60 -35 105 6 0 -6 0;2800:" + S, "bouteille");
            bouteille.Bruits = new[] { "lance", "pop", "tada" }; bouteille.BruitsA = new[] { 0.18, 0.42, 0.56 };
            Osc("Gestes", "Joue de la cornemuse", "-4 2 67 69 39 90", "-6 6 75 63 37 83", 0.8, 8, "cornemuse");
            Osc("Danses", "Secoue ses maracas", "-4 -8 123 6 28 72 30 -40 -8 -4 0 0 -3", "6 4 22 88 117 94 -8 -4 30 -40 0 0 3", 0.4, 14, "maracas");
            Osc("Gestes", "Prend des notes, l'air sévère", "8 16 61 47 23 92", "8 18 75 6 23 92", 0.3, 12, "blocnotes");
            Bruit(Cles("Gestes", "Donne la note maximale", "0:" + S + ";350:6 14 18 55 7 63 6 0 -6 0;800:8 18 12 70 1 76 6 0 -6 0;1150:-6 -14 146 6 153 6 10 -8 -10 -6;1400:-4 -10 140 7 123 54 10 -10 -10 -8;1650:-8 -16 145 6 151 6 10 -8 -10 -6;1900:-4 -10 140 7 123 54 10 -10 -10 -8;2300:-8 -16 145 6 151 6 10 -8 -10 -6;3000:" + S, "note10"), "tada", 0.38);
            Osc("Émotions", "Fait de grands signes depuis son île déserte", "-4 -14 138 6 -127 -46 10 -10 -12 -10 14", "4 -10 69 61 -80 -37 10 -10 -12 -10 25", 0.6, 9, "ile");
            Osc("Quotidien", "S'ennuie sur son île déserte", "14 26 41 132 -40 -10 90 0 84 0 14", "18 34 27 136 -40 -10 90 0 84 0 14", 2.4, 3, "ile");
            Cles("Quotidien", "Fait tourner un globe et y pose le doigt", "0:" + S + ";300:10 8 82 37 -10 12 6 0 -6 0 0 0 4;456:20 6 57 6 -10 12 6 0 -6 0 0 0 6;750:6 6 50 70 -35 105 6 0 -6 0;1200:8 8 60 64 -35 105 6 0 -6 0;1700:10 6 50 70 130 104 6 0 -6 0;2050:14 8 32 97 130 104 12 -8 -10 -6;2356:18 10 38 38 130 104 14 -10 -10 -6;2750:18 12 38 38 -35 105 14 -10 -10 -6;3050:" + Cr + ";3280:-6 -14 160 10 -160 -10 10 -20 -14 -30 24;3800:" + S, "globe");
            Osc("Quotidien", "Lit l'avenir dans une boule de cristal", "16 12 62 37 27 71 8 -6 -10 -4", "20 16 26 75 58 52 8 -6 -10 -4", 1.4, 5, "cristal");
            Ajouter("Sport", "Attrape une pluie de blocs dans un coffre", 1.3, 6, t =>
            {
                double choc = Math.Pow(Math.Abs(Math.Cos(2 * Math.PI * t)), 6), s = Math.Sin(2 * Math.PI * t);
                double[] p = Mix(L("0 -16 166 6 -166 -6 10 -10 -14 -10"), L("10 -6 150 24 -150 -24 34 -62 20 -56"), choc);
                p[I.X] = 5 * Math.Cos(2 * Math.PI * t); p[I.Torse] += 3 * s;
                return p;
            }).Objet = "attrapeblocs";
            Cles("Émotions", "Son parapluie se retourne dans le vent", "0:4 4 44 104 -10 12 6 0 -6 0;500:6 4 49 104 -10 20 10 -8 -10 -6;850:12 8 43 115 -10 20 16 -14 -14 -8;1152:-10 -16 120 6 -60 -20 20 -10 -20 -10;1350:-20 -8 129 6 -80 -10 24 -20 -20 -14 0 0 -10;1600:-14 -10 112 6 109 6 20 -16 -20 -12 0 0 -14;1900:-20 -6 125 6 122 6 24 -20 -20 -14 0 0 -18;2200:0 8 91 6 58 52 14 -12 -14 -8 0 0 -10;2500:4 16 19 97 -35 105 6 0 -6 0;2900:8 24 0 101 -10 8 6 0 -6 0;3400:4 4 44 104 -10 12 6 0 -6 0", "parapluieretourne");
            Osc("Gestes", "S'évente avec un éventail", "-2 -8 60 99 -35 105", "-2 -4 57 78 -35 105", 0.35, 12, "eventail");
            Cles("Danses", "Danse de l'éventail", "0:0 0 43 73 -35 105 6 0 -6 0;400:-8 -10 141 6 -60 -20 20 -10 -10 -4;800:10 6 62 6 -80 -10 30 -36 -20 -8;1200:-6 -12 123 51 -110 -30 -10 -20 14 -4;1600:6 4 88 40 -35 105 60 -90 -6 -6;2000:-6 -10 143 6 -60 -20 -8 -4 24 -14;2400:16 10 56 6 -90 -10 34 -44 -26 -10;2800:0 0 43 73 -35 105 6 0 -6 0", "eventail");
            Cles("Émotions", "Offre un bouquet, un genou à terre", "0:" + S + ";300:0 4 -7 82 -30 -50 6 0 -6 0;700:10 10 -4 84 -30 -50 30 -40 -14 -20;1050:2 -8 79 29 -30 -50 80 -90 -10 -90;1500:0 -12 97 6 -34 -50 80 -90 -10 -90;2000:2 -8 79 29 -30 -50 80 -90 -10 -90;2500:0 -12 97 6 -34 -50 80 -90 -10 -90;3000:10 4 7 85 -10 12 30 -40 -14 -20;3400:" + S, "bouquet");
            Bruit(Cles("Quotidien", "Fait sortir un bouquet de sa manche", "0:" + S + ";300:0 -4 84 32 -84 -32 6 0 -6 0;650:2 4 53 60 -63 -42 6 0 -6 0;900:4 8 22 99 -4 104 6 0 -6 0;1080:4 8 27 92 11 100 6 0 -6 0;1300:-8 -12 113 6 -40 -20 14 -6 -14 -6;1800:-6 -10 108 6 -50 -20 14 -6 -14 -6;2200:40 18 -28 130 -40 -30 10 -8 -10 -8;2600:40 18 -28 130 -40 -30 10 -8 -10 -8;3000:" + S, "bouquetmanche"), "pop", 0.43);
            Osc("Quotidien", "Charme un serpent en jouant de la flûte", "4 6 45 88 24 118 90 0 84 0", "10 10 34 95 10 122 90 0 84 0", 1.1, 7, "serpent");
            Anim roue = Cles("Quotidien", "Tente sa chance à la grande roue", "0:" + S + ";300:10 -10 122 6 -20 20 14 -10 -10 -4 0 0 4;528:24 4 26 23 -30 30 30 -36 -18 -10 0 0 6;850:2 -2 19 111 4 122 6 0 -6 0;1250:6 4 19 122 3 134 14 -14 -6 -10;1650:0 -4 23 107 8 118 -4 -8 12 -6;2050:8 6 16 127 0 138 14 -14 -6 -10;2450:0 -4 23 107 8 118 -4 -8 12 -6;2900:18 -4 25 129 -5 146 24 -26 -14 -10;3200:" + Cr + ";3430:-6 -14 164 6 -164 -6 14 -30 -14 -40 44;3700:" + Cr + ";3950:-8 -12 158 10 -158 -10 10 -8 -10 -6;4400:" + S, "rouechance");
            roue.Bruits = new[] { "swish", "tada" }; roue.BruitsA = new[] { 0.12, 0.74 };
            Anim cloche = Cles("Sport", "Frappe de toutes ses forces et fait sonner la cloche", "0:" + S + ";350:-4 -4 100 40 90 50 10 -8 -12 -8;750:-14 -14 176 10 172 14 14 -12 -18 -10;900:-12 -12 170 6 166 10 14 -14 -16 -10 6;1040:40 8 28 6 -4 55 34 -46 -14 -20;1350:40 -6 28 6 -4 55 34 -46 -14 -20;1560:4 -24 26 62 40 40 10 -8 -10 -6;2000:-6 -20 150 14 -150 -14 10 -10 -14 -20 16;2250:-4 -12 140 40 -35 105 6 0 -6 0;2900:-4 -10 120 90 -120 -90 6 0 -6 0;3400:" + S, "jeuforce");
            cloche.Bruits = new[] { "coup", "note" }; cloche.BruitsA = new[] { 0.3, 0.44 };
            Osc("Quotidien", "Épie, caché sous un carton", "36 8 40 70 30 80 62 -112 52 -104", "30 16 40 70 30 80 62 -112 52 -104", 1.3, 4, "cachette");

            // --- à la maison
            Osc("Quotidien", "Fait la sieste, un livre sur la figure", "0 10 25 5 28 -5 15 0 12 0 0 -75", "3 10 27 5 30 -5 15 0 12 0 0 -75", 2.6, 4, "livrefigure");
            Osc("Quotidien", "Compte les moutons", "0 14 100 6 28 -5 15 0 12 0 0 -75", "0 14 116 2 28 -5 15 0 12 0 0 -75", 1.3, 8, "moutonscomptes");
            Osc("Émotions", "Tremble sous sa couverture", "10 4 50 100 40 110 90 0 84 0", "13 8 50 104 40 114 90 0 84 0", 0.16, 24, "couverture");
            Cles("Quotidien", "Insomnie : se couche, se relève, se recouche", "0:" + Dos + " 0;700:" + Dos + " 0;1000:-12 -16 -30 -8 -40 -8 90 0 84 0 0 0 -10;1500:-6 10 150 115 -40 -8 90 0 84 0 0 0 -10;1900:" + Dos + " 0;2500:4 10 25 5 28 -5 15 0 12 0 0 -80;2800:-12 -16 -30 -8 -40 -8 90 0 84 0 0 0 -10;3100:10 26 130 120 -130 -120 90 0 84 0 0 0 -10;3500:" + Dos + " 0;4200:" + Dos + " 0");
            Osc("Quotidien", "Affalé dans le canapé", "-20 14 20 40 -40 30 78 -70 60 -66", "-22 18 22 42 -40 30 78 -70 60 -66", 2.4, 4, "canape");
            Cles("Quotidien", "Change dix fois de position dans le canapé", "0:-10 4 30 60 20 70 80 -80 74 -76;500:-20 10 150 130 -40 30 80 -80 74 -76;1000:-20 10 150 130 -40 30 104 -70 98 -66;1500:30 30 60 110 50 110 80 -80 74 -76;2000:-4 -20 -40 -20 -50 -20 110 -120 74 -76;2500:-26 20 20 40 -40 30 70 -50 56 -46;3000:-26 20 130 120 -40 30 70 -50 56 -46;3600:-10 4 30 60 20 70 80 -80 74 -76", "canape");
            Cles("Quotidien", "S'endort dans le canapé et se réveille en sursaut", "0:-10 4 30 60 20 70 80 -80 74 -76;600:-8 24 20 50 10 60 80 -80 74 -76;1200:-4 40 14 40 4 50 80 -80 74 -76;1700:-6 34 14 40 4 50 80 -80 74 -76;2300:-2 44 14 40 4 50 80 -80 74 -76;2700:-4 40 14 40 4 50 80 -80 74 -76;2850:-24 -20 130 30 -130 -30 92 -60 84 -56 6;3200:-12 -6 60 60 -60 -40 80 -80 74 -76;3800:-10 4 30 60 20 70 80 -80 74 -76", "canape");
            Anim gobelet = Cles("Quotidien", "Joue le rythme du gobelet", "0:16 12 -30 115 -39 107 80 -90 -10 -90;90:16 12 -10 108 -57 123 80 -90 -10 -90;200:16 14 -29 109 -35 112 80 -90 -10 -90;310:16 12 -10 108 -57 123 80 -90 -10 -90;410:16 14 -29 109 -35 112 80 -90 -10 -90;560:50 -4 -8 76 -49 94 80 -90 -10 -90;680:52 -2 3 40 -53 106 80 -90 -10 -90;780:50 -4 -35 106 0 43 80 -90 -10 -90;880:52 -2 3 40 -53 106 80 -90 -10 -90;1020:18 12 -27 109 -39 114 80 -90 -10 -90;1180:52 -2 14 10 -57 97 80 -90 -10 -90;1300:40 -6 -4 95 -46 91 80 -90 -10 -90;1440:54 -2 14 6 -57 93 80 -90 -10 -90"
                + ";1620:18 12 -27 109 -39 114 80 -90 -10 -90;1900:54 -2 14 6 -57 93 80 -90 -10 -90;2050:24 8 -14 104 -20 84 80 -90 -10 -90;2180:40 0 -2 75 -42 91 80 -90 -10 -90;2360:54 -2 14 6 -57 93 80 -90 -10 -90;2600:16 12 -30 115 -39 107 80 -90 -10 -90", "gobelet");
            gobelet.Tours = 3; gobelet.Bruits = new[] { "coup", "coup", "pop", "pop", "pop", "coup" }; gobelet.BruitsA = new[] { 0.08, 0.16, 0.26, 0.3, 0.34, 0.91 };
            Cles("Quotidien", "Pose un pot de fleurs avec soin", "0:-4 6 41 33 26 51 6 0 -6 0;500:-4 10 46 18 28 41 6 0 -6 0;1000:10 14 42 6 29 20 40 -56 4 -40;1450:52 8 0 47 -8 50 80 -90 -10 -90;1800:54 8 21 6 5 23 80 -90 -10 -90;2200:20 14 25 71 -6 89 80 -90 -10 -90;2500:26 18 26 68 -30 110 80 -90 -10 -90;2900:4 10 3 74 -13 82 80 -90 -10 -90;3400:20 10 40 40 -20 30 40 -60 10 -50;3800:" + S, "potfleur");
            Cles("Émotions", "Nourrit un lapin… puis beaucoup trop de lapins", "0:" + S + ";350:30 10 50 20 -20 20 62 -112 52 -104;700:34 14 24 6 -20 20 62 -112 52 -104;1100:30 10 -5 67 -20 20 62 -112 52 -104;1400:34 14 23 6 -20 20 62 -112 52 -104;1900:30 6 5 50 -20 20 62 -112 52 -104;2300:34 14 23 6 -20 20 62 -112 52 -104;2900:24 -10 -1 82 -30 20 62 -112 52 -104;3400:-10 -12 110 40 -110 -40 14 -14 -14 -12;3800:-14 -8 150 128 -150 -128 14 -10 -16 -10 0 0 -4;4300:-10 10 150 128 -150 -128 10 -14 -12 -10;5000:" + S, "lapins");
            Bruit(Cles("Quotidien", "Écrase un bloc sous la presse", "0:" + S + ";400:8 4 20 53 -10 12 6 0 -6 0;800:12 6 17 60 -10 12 14 -10 -10 -6;1120:28 4 43 16 -10 12 34 -36 -22 -10 0 0 18;1500:8 -6 -35 105 -45 112 6 0 -6 0;2000:12 -2 -35 105 -45 112 6 0 -6 0;2500:8 4 -35 105 -45 112 6 0 -6 0;3000:30 10 60 40 -35 105 24 -30 -14 -10;3400:30 14 50 60 50 100 24 -30 -14 -10;4000:" + S, "presse"), "coup", 0.56);
            Bruit(Cles("Émotions", "Rate son omelette", "0:4 10 13 79 11 123 6 0 -6 0;420:6 14 15 77 93 6 6 0 -6 0;700:8 14 11 82 82 6 6 0 -6 0;1000:8 14 11 82 88 6 6 0 -6 0;1400:4 10 14 85 -35 105 6 0 -6 0;1700:0 -8 32 77 -35 105 6 0 -6 0;1950:2 10 17 74 -35 105 6 0 -6 0;2500:4 -20 13 79 -35 105 6 0 -6 0;2900:-14 -14 59 36 120 110 14 -10 -16 -8 0 0 -6;3200:-18 -10 63 19 124 100 16 -12 -18 -8 0 0 -10;3500:-14 -14 59 36 120 110 14 -10 -16 -8 0 0 -6;4200:4 30 8 74 -35 105 6 0 -6 0;4600:4 10 13 79 11 123 6 0 -6 0", "poele"), "pop", 0.26);
            Anim popups = Cles("Combat", "Écrase des fenêtres pub au marteau géant", "0:" + G + ";400:-14 -14 176 10 172 14 14 -12 -18 -10;620:-14 -14 180 6 176 10 14 -12 -18 -10;760:26 6 29 78 4 104 30 -36 -16 -14;1000:26 6 29 78 4 104 30 -36 -16 -14;1450:-14 -16 180 6 176 10 14 -12 -18 -10;1660:-14 -16 180 6 176 10 14 -12 -18 -10;1824:18 2 66 62 45 100 26 -28 -16 -12;2100:18 2 66 62 45 100 26 -28 -16 -12;2500:-14 -14 180 6 176 10 14 -12 -18 -10;2720:-14 -14 180 6 176 10 14 -12 -18 -10;2888:34 8 11 76 -12 93 34 -42 -16 -16;3250:34 8 11 76 -12 93 34 -42 -16 -16;3600:-6 -10 -35 105 -45 112 12 -6 -14 -6;3800:" + G, "popups");
            popups.Bruits = new[] { "pop", "coup", "pop", "coup", "pop", "coup" }; popups.BruitsA = new[] { 0.03, 0.2, 0.31, 0.48, 0.59, 0.76 };
        }


        static void VingtQuatriemeAccidents()
        {
            // --- les bêtes
            Bruit(Cles("Émotions", "Sort d'un œuf géant", "0:20 10 50 120 40 120 62 -112 52 -104 0 0 -14;600:23 14 50 120 40 120 62 -112 52 -104 0 0 -14;1000:18 8 50 120 40 120 62 -112 52 -104 0 0 -14;1400:23 14 50 120 40 120 62 -112 52 -104 0 0 -14;1710:23 14 50 120 40 120 62 -112 52 -104 0 0 -14;1900:-8 -16 164 4 -164 -4 10 -20 -14 -24 14;2200:-4 -10 154 20 -154 -20 8 -4 -8 -4;2450:-10 -20 130 100 -130 -100 10 -6 -10 -6;2800:4 16 40 90 30 100 6 0 -6 0;3100:0 -10 100 20 -100 -20 10 -8 -10 -8;3400:4 10 40 60 -30 -40 6 0 -6 0;3800:" + S, "oeufgeant"), "pop", 0.45);
            Cles("Émotions", "Colle l'oreille à un œuf géant", "0:" + S + ";450:20 6 25 61 -20 20 20 -20 -14 -10;800:38 10 -3 58 -30 20 34 -44 -16 -18 0 0 4;1350:40 14 -3 54 -30 20 34 -44 -16 -18 0 0 4;1480:-18 -20 110 40 -110 -40 14 -14 -18 -12 6 0 -18;1800:-10 -10 100 60 -90 -50 14 -10 -18 -10 0 0 -20;2150:10 8 50 60 30 80 14 -14 -10 -10 0 0 -12;2550:38 10 -3 58 -30 20 34 -44 -16 -18 0 0 4;3150:40 14 -3 54 -30 20 34 -44 -16 -18 0 0 4;3400:0 -14 160 10 -160 -10 12 -20 -14 -26 22 0 -6;3650:" + Cr + ";4000:" + S, "oeuf");
            Osc("Émotions", "Tient un poussin au creux de ses mains", "8 22 0 101 -19 111", "12 28 3 112 -19 124", 1.6, 4, "poussin");
            Osc("Émotions", "Caresse un renard endormi", "40 14 2 95 -20 30 80 -90 -10 -90", "42 18 38 24 -20 30 80 -90 -10 -90", 1.2, 6, "renard");
            Cles("Émotions", "Demande la patte à son chien", "0:" + S + ";450:24 8 60 30 -10 20 30 -40 -10 -30;800:30 6 23 89 -20 30 80 -90 -10 -90;1092:30 8 32 39 -20 30 80 -90 -10 -90;1512:30 10 49 6 -20 30 80 -90 -10 -90;1800:30 8 44 25 -20 30 80 -90 -10 -90;2050:30 10 48 6 -20 30 80 -90 -10 -90;2300:30 8 44 25 -20 30 80 -90 -10 -90;2550:30 10 48 6 -20 30 80 -90 -10 -90;3108:30 10 49 6 -20 30 80 -90 -10 -90;3500:20 -4 110 30 -110 -30 80 -90 -10 -90;3900:20 6 40 40 -20 30 30 -40 -14 -30;4200:" + S, "chien");
            Osc("Émotions", "Gratouille son chien", "34 14 49 71 18 63 80 -90 -10 -90", "36 18 27 90 34 60 80 -90 -10 -90", 0.3, 14, "chien");

            // --- les portes
            Bruit(Cles("Combat", "Enfonce la porte d'un coup de pied", "0:" + S + ";300:-4 0 60 100 55 110 -10 -10 14 -14 0 0 -6;650:-14 4 50 100 60 110 80 -110 -4 -8;850:-20 8 40 90 -40 40 92 -96 -4 -6 0 0 4;940:-26 10 -30 30 60 80 94 -2 -2 -4 0 0 14;1150:-24 10 -30 30 60 80 90 -6 -2 -4 0 0 14;1450:10 0 60 90 50 100 30 -30 -24 -10 0 0 8;1900:-6 -10 -35 105 -45 112 10 -6 -12 -6;2300:-6 -12 -35 105 -45 112 10 -6 -12 -6;2700:" + S, "portepied"), "coup", 0.35);
            Anim epaule = Cles("Combat", "Enfonce la porte à l'épaule", "0:" + S + " 0 0 -30;300:10 4 40 110 -40 30 14 -14 -20 -14 0 0 -34;600:24 10 30 120 -40 40 50 -60 -30 -10 0 0 -10;760:28 12 30 124 -40 40 34 -36 -34 -4 0 0 34;900:-8 -4 40 100 60 60 14 -20 -14 -14 0 0 18;1250:6 6 34 110 60 70 14 -14 -20 -14 0 0 -20;1450:30 12 30 124 -50 40 56 -70 -34 -10 0 0 14;1530:34 12 30 124 -50 40 40 -40 -40 -4 0 0 40;1750:50 -10 120 20 110 30 60 -60 -10 -40 0 0 44;2050:62 -20 110 10 100 20 80 -90 -10 -90 0 0 34;2400:20 0 -35 105 60 70 80 -90 -10 -90 0 0 26;3000:" + S, "porteepaule");
            epaule.Bruits = new[] { "coup", "coup" }; epaule.BruitsA = new[] { 0.25, 0.5 };
            Anim appui = Cles("Émotions", "S'appuie contre une porte… qui s'ouvre", "0:" + S + ";400:-4 -10 82 51 -35 105 6 0 -6 0;800:-2 -14 125 6 -35 105 -10 0 4 -30 0 10 18;1500:-4 -10 124 6 -35 105 -10 0 4 -30 0 10 18;1620:16 -20 150 10 -60 -20 -20 -10 20 -50 2 24 20;1820:0 -30 168 10 160 10 -10 -10 -20 -20 0 70 26;2000:0 -20 168 16 164 10 -15 0 -12 0 0 76 26;2500:0 -20 168 16 164 10 -15 0 -12 0 0 76 26;2850:" + Cr + " 0 0 12;3400:" + S, "portedos");
            appui.Bruits = new[] { "pop", "atterrit" }; appui.BruitsA = new[] { 0.46, 0.55 };

            // --- pas de chance
            Anim automate = Cles("Quotidien", "Le distributeur reste coincé", "0:4 4 28 77 -10 12 6 0 -6 0;300:8 0 94 6 -10 12 6 0 -6 0;690:8 0 91 6 -10 12 6 0 -6 0;1000:0 4 -35 105 -45 112 6 0 -6 0;1450:0 8 -35 105 -45 112 24 -30 -6 0;1600:0 8 -35 105 -45 112 6 0 -6 0;1800:0 8 -35 105 -45 112 24 -30 -6 0;1950:10 0 83 47 41 50 20 -20 -20 -8 0 0 4;2100:4 0 99 6 66 6 16 -20 -20 -12 0 0 -4;2250:14 0 77 66 32 68 24 -20 -20 -8 0 0 6;2400:4 0 99 6 66 6 16 -20 -20 -12 0 0 -4;2600:14 0 77 66 32 68 24 -20 -20 -8 0 0 6;2850:-6 -6 60 60 -40 -30 12 -8 -12 -8 0 0 -6"
                + ";3150:46 10 18 23 -20 20 50 -90 10 -60;3500:50 10 26 6 -20 20 50 -90 10 -60;3900:-6 -14 150 20 -35 105 6 0 -6 0;4300:-14 -20 85 69 -35 105 10 -6 -10 -4;4700:-16 -22 96 57 -35 105 10 -6 -10 -4;5000:" + S, "distributeur");
            automate.Bruits = new[] { "pop", "coup", "coup", "pop" }; automate.BruitsA = new[] { 0.13, 0.45, 0.52, 0.67 };
            Bruit(Cles("Émotions", "Une enclume sur la tête", "0:" + S + ";300:0 -6 -35 105 -10 12 24 -30 -8 -2;550:0 -26 100 60 -10 12 6 0 -6 0;700:30 20 -40 -10 -50 -10 84 -140 78 -134;850:26 16 -40 -20 -50 -20 80 -134 74 -128;1200:8 6 20 20 -20 -10 30 -50 -10 -40;1450:-4 -8 10 10 -10 -10 12 -10 -14 -10 0 0 -4;1650:6 10 14 10 -14 -10 14 -10 -10 -10 0 0 4;1850:-4 -8 10 10 -10 -10 12 -10 -14 -10 0 0 -4;1950:0 0 130 60 -130 -60 6 0 -6 0;2080:-8 -10 160 10 -160 -10 6 0 -6 0;2300:10 6 -40 -20 -60 -20 14 -14 -10 -10;2700:8 20 120 130 -10 12 6 0 -6 0;3000:8 24 124 120 -10 12 6 0 -6 0;3400:" + S, "enclume"), "coup", 0.21);
            Cles("Gestes", "A une idée et l'attrape au vol", "0:" + S + ";300:4 10 55 125 20 95 6 0 -6 0;700:4 14 55 127 20 95 6 0 -6 0;800:-6 -10 170 10 -10 12 6 0 -6 0;1100:-6 -12 174 4 -10 12 6 0 -6 0;1400:-4 -20 135 66 -10 12 2 0 -2 0 6;1568:-4 -18 118 87 -10 12 2 0 -2 0 10;1750:4 10 34 95 -5 93 6 0 -6 0;2200:4 14 36 85 2 80 6 0 -6 0;2500:-6 -10 117 20 -35 105 6 0 -6 0;2900:" + S, "ampoule");
            Cles("Émotions", "Une idée… qui s'éteint aussitôt", "0:" + S + ";300:4 10 55 125 20 95 6 0 -6 0;760:4 14 55 127 20 95 6 0 -6 0;870:-6 -10 170 10 -10 12 6 0 -6 0 4;1300:-6 -12 172 6 -10 12 6 0 -6 0;1500:-2 -20 150 30 -10 12 6 0 -6 0;1750:0 -22 120 60 -10 12 6 0 -6 0;2100:20 30 6 4 -6 4 10 -10 -4 -10;2700:24 36 4 4 -8 4 10 -12 -4 -12;3200:" + S, "ampouleeteinte");
            Anim tunnel = Cles("Émotions", "Fonce dans le tunnel qu'il vient de peindre", "0:" + S + ";250:36 6 12 44 -10 12 20 -26 -12 -10 0 0 4;500:8 0 56 32 -10 12 6 0 -6 0;750:4 -10 119 6 -10 12 6 0 -6 0;1000:10 -6 107 20 -10 12 6 0 -6 0 0 0 4;1300:14 0 52 47 -10 12 6 0 -6 0 0 0 4;1600:36 6 16 39 -10 12 20 -26 -12 -10 0 0 4;1900:-6 -10 -35 105 -45 112 10 -6 -10 -6 0 0 -10;2200:8 -4 60 90 -40 70 14 -20 -14 -20 0 0 -56;2400:24 0 -50 60 60 80 -40 -20 60 -70 4 0 -44;2560:24 0 60 80 -50 60 60 -70 -40 -20 4 0 -8;2680:14 -10 100 40 96 46 30 -30 -30 -6 0 0 28;2800:-26 -20 130 20 -110 -20 40 -20 -10 -20 10 -20 8;2960:" + Dos + " 0;3500:" + Dos + " 0;3850:10 20 130 120 -30 -8 90 0 84 0;4300:" + Cr + ";4600:" + S, "tunnel");
            tunnel.Bruits = new[] { "coup", "atterrit" }; tunnel.BruitsA = new[] { 0.58, 0.645 };
            Anim bocal = Cles("Émotions", "La main coincée dans un bocal à biscuits", "0:" + S + ";350:6 10 35 54 -10 12 6 0 -6 0;700:6 -4 62 65 -20 99 6 0 -6 0;900:-6 8 55 65 79 6 14 -10 -14 -8;1100:6 -4 50 54 -28 116 6 0 -6 0;1300:-6 8 63 65 67 36 14 -10 -14 -8;1600:60 0 -4 37 -25 69 40 -56 -10 -24;1800:52 2 -16 71 -30 85 34 -50 -10 -24;2000:62 0 -2 30 -25 65 40 -56 -10 -24;2350:-10 -10 93 6 71 31 20 -20 -20 -10;2600:-16 -6 95 6 89 6 24 -20 -24 -10 0 0 -6;2664:-24 -14 120 30 -100 -30 40 -30 -10 -30 8 -10 -14;2850:-40 10 -50 -10 -60 -10 90 0 84 0 0 0 -20;3200:-10 14 76 6 -50 -10 90 0 84 0 0 0 -20;3600:" + S, "bocal");
            bocal.Bruits = new[] { "pop", "atterrit" }; bocal.BruitsA = new[] { 0.74, 0.8 };
            Bruit(Cles("Émotions", "On lui retire sa chaise au dernier moment", "0:" + S + ";250:30 -4 -20 20 -30 10 60 -70 50 -62;400:24 -6 -20 20 -30 10 70 -84 62 -78;520:-10 -20 110 30 -110 -30 84 -50 76 -46;640:-16 -10 -40 -10 -50 -10 90 0 84 0;760:-10 -4 -40 -10 -50 -10 94 -10 88 -10 5;880:-14 -6 -40 -10 -50 -10 90 0 84 0;1300:-8 -20 -40 -10 100 110 90 0 84 0;1700:-4 14 -40 -10 -60 60 90 0 84 0;2100:" + Cr + ";2400:10 10 -40 40 -50 30 6 0 -6 0;2900:" + S, "chaisederobe"), "atterrit", 0.22);
            Cles("Émotions", "Court après un billet au bout d'un fil", "0:" + S + ";300:24 14 16 38 -30 20 30 -40 -14 -20 0 0 4;560:56 8 14 6 -40 20 60 -110 36 -90 0 0 10;700:40 -10 24 6 -40 20 44 -70 0 -40 0 0 8;1000:30 10 60 40 -40 30 40 -60 -20 -30 0 0 20;1330:56 8 12 6 -40 20 60 -110 36 -90 0 0 34;1500:40 -10 24 6 -40 20 44 -70 0 -40 0 0 32;1800:20 -4 60 90 -50 70 50 -70 -30 -20 2 0 44;2060:30 -30 160 10 150 14 -30 -10 10 -40 14 46 52;2280:0 -30 168 10 160 10 -15 0 -12 0 0 76 56;2700:0 -10 168 10 160 10 -15 -90 -12 -60 0 76 56;3000:" + Cr + " 0 0 40;3300:-4 10 -35 105 -45 112 6 0 -6 0 0 0 20;3700:" + S, "billet");
            Bruit(Cles("Émotions", "Ouvre une boîte à surprise", "0:" + S + ";350:30 10 50 20 -20 20 80 -90 -10 -90;500:50 4 18 25 -20 20 80 -90 -10 -90 0 0 12;700:48 4 43 6 -20 20 80 -90 -10 -90 0 0 12;900:52 4 30 6 -20 20 80 -90 -10 -90 0 0 12;1100:48 4 43 6 -20 20 80 -90 -10 -90 0 0 12;1300:52 4 20 18 -20 20 80 -90 -10 -90 0 0 12;1500:48 4 43 6 -20 20 80 -90 -10 -90 0 0 12;1700:52 4 27 6 -20 20 80 -90 -10 -90 0 0 12;1920:48 4 37 6 -20 20 80 -90 -10 -90 0 0 12;2100:-30 -20 130 20 -130 -20 50 -30 10 -40 14 -10 -16;2350:-30 10 -40 -10 -50 -10 90 0 84 0 0 0 -30;2800:-14 20 60 120 -50 -10 90 0 84 0 0 0 -30;3050:-18 -10 60 120 -50 -10 90 0 84 0 0 0 -30;3500:" + S, "boitesurprise"), "pop", 0.58);
            Bruit(Cles("Émotions", "Se fait mordre par un coffre", "0:" + S + ";500:10 8 60 20 -10 20 6 0 -6 0;1000:40 8 15 27 -20 30 34 -50 -10 -30 0 0 8;1320:44 10 23 6 -20 30 34 -50 -10 -30 0 0 10;1750:30 6 19 64 -20 30 34 -50 -10 -30 0 0 12;2050:46 14 23 6 -20 30 34 -50 -10 -30 0 0 12;2180:48 12 22 6 -20 30 34 -50 -10 -30 0 0 12;2300:40 -20 24 6 -110 -30 44 -50 -26 -16 0 0 12;2500:24 -14 37 6 -74 -70 38 -34 -34 -10 0 0 4;2700:40 -20 24 6 -110 -30 44 -50 -26 -16 0 0 12;2900:22 -14 39 6 35 6 38 -34 -34 -10 0 0 4;3100:40 -20 24 6 -19 74 44 -50 -26 -16 0 0 12;3300:22 -14 39 6 35 6 38 -34 -34 -10 0 0 4;3600:40 -20 24 6 -19 74 44 -50 -26 -16 0 0 12;3860:-24 -14 110 40 100 50 40 -40 -20 -20 8 -10 -14;4100:10 20 50 110 40 100 14 -10 -14 -10 0 0 -18;4500:12 24 54 106 44 96 14 -10 -14 -10 0 0 -18;4900:" + S, "coffremordeur"), "coup", 0.43);
            Bruit(Cles("Acrobaties", "Plonge dans un tout petit seau", "0:" + S + " 0 0 -50;250:" + Cr + " 0 0 -50;520:-4 -10 168 4 -168 -4 4 -20 -6 -24 96 0 -10;760:0 0 174 0 176 0 2 0 -2 0 130 90 30;980:0 0 176 0 178 0 2 0 -2 0 60 176 46;1080:0 0 30 100 -30 -100 8 0 -8 0 0 180 46;1300:0 0 40 80 -40 -80 40 -50 -20 -40 0 180 46;1500:0 0 40 80 -40 -80 -20 -40 40 -50 0 180 46;1700:0 0 40 80 -40 -80 40 -50 -20 -40 0 180 46;1900:0 0 40 80 -40 -80 -20 -40 40 -50 0 180 46;2150:0 0 60 40 -60 -40 10 -10 0 -20 0 210 30;2400:10 10 -40 -10 -50 -10 90 0 84 0 0 360 -10;2800:-6 14 130 120 -50 -10 90 0 84 0 0 360 -10;3300:" + Cr + " 0 360;3700:" + S + " 0 360", "petitseau"), "atterrit", 0.29);

            // --- ce qu'il ressent
            Osc("Émotions", "Fulmine, la fumée aux oreilles", "14 6 40 100 -40 -100 14 -10 -14 -10", "10 10 48 104 -48 -104 14 -12 -14 -12", 0.14, 26, "fumee");
            Osc("Émotions", "Pleure comme une fontaine", "-6 -20 60 130 -60 -130 8 -4 -8 -4", "2 -8 64 126 -64 -126 10 -10 -10 -10", 0.36, 14, "fontaine");
            Cles("Émotions", "Le cœur brisé", "0:" + S + ";350:-4 -14 9 125 -8 134 6 0 -6 0;800:-6 -18 13 112 -2 121 6 0 -6 0 4;1200:-4 -14 9 125 -8 134 6 0 -6 0;1500:-10 -20 100 50 -90 -50 12 -8 -14 -8;1750:4 10 40 60 -20 20 6 0 -6 0;2200:24 30 4 6 -6 6 14 -20 -4 -20;2600:34 34 10 6 -4 8 80 -90 -10 -90;3300:38 38 130 110 -4 8 80 -90 -10 -90;3700:38 40 130 110 -4 8 80 -90 -10 -90;4300:" + S, "coeurbrise");
            Cles("Émotions", "Fait sa déclaration, la rose aux dents", "0:" + S + ";300:-8 -10 -35 105 -45 112 14 -6 -14 -6;700:-8 -14 -35 105 -45 112 14 -6 -14 -6;1000:6 -6 100 20 -60 -20 30 -30 -24 -10;1400:4 -14 96 10 -80 -10 80 -90 -10 -90;2000:8 -18 100 4 -84 -6 80 -90 -10 -90;2400:4 -14 7 137 -80 -10 80 -90 -10 -90;2900:8 -18 100 4 -84 -6 80 -90 -10 -90;3300:0 -6 60 40 -40 -20 30 -30 -20 -10;3700:" + S, "rose");
            Cles("Émotions", "Tend un chèque-cadeau… et le garde", "0:" + S + ";350:8 4 57 42 -10 12 6 0 -6 0;700:10 2 66 25 -10 12 6 0 -6 0;1000:10 2 66 25 -10 12 6 0 -6 0;1150:-8 -10 64 109 -35 105 6 0 -6 0;1600:-10 -14 79 89 -35 105 6 0 -6 0;1900:-6 -8 44 85 -35 105 6 0 -6 0;2300:-10 -14 79 89 -35 105 6 0 -6 0;2800:" + S, "item:paper");
            Cles("Émotions", "Tout mou, il s'effondre peu à peu", "0:" + S + ";400:10 24 4 6 -4 6 14 -20 -4 -20;700:-10 -10 -10 10 -20 8 20 -30 4 -30 0 0 -2;1000:24 34 14 6 4 8 40 -70 24 -64;1350:10 -20 10 10 -6 6 60 -110 50 -104;1700:36 30 20 10 10 10 80 -90 -10 -90;2000:20 40 -10 14 -20 10 84 -60 70 -50;2400:" + Dos + " 0;2700:" + Dos + " 0;3600:" + Dos + " 0");
        }


        static void VingtQuatriemeSuite()
        {
            // --- combat
            Bruit(Cles("Combat", "Allume son sabre lumineux", "0:" + S + ";350:20 14 -12 76 -20 20 14 -14 -14 -10;780:20 12 -3 61 -20 20 14 -14 -14 -10;1040:16 4 9 66 -20 20 18 -18 -16 -10;1350:0 -6 68 92 46 114 16 -16 -18 -12;1600:-8 -8 150 30 -40 60 20 -20 -20 -14;1850:18 4 100 0 -60 20 30 -36 -26 -8;2200:8 0 16 110 -8 122 14 -15 -14 -10;2700:8 2 16 110 -8 122 14 -15 -14 -10;3000:" + S, "sabreallume"), "energie", 0.3);
            Osc("Combat", "Monte la garde, le sabre lumineux levé", "6 0 38 123 3 134 14 -15 -14 -10", "10 4 22 125 -10 128 14 -15 -14 -10", 1.5, 4, "sabrelaser");
            Bruit(Cles("Combat", "Sabre lumineux : trois coups enchaînés", "0:" + G + ";200:-14 -8 170 20 40 100 14 -10 -20 -14;360:20 4 70 0 -30 60 34 -40 -26 -8 0 0 10;560:14 6 10 -30 40 90 30 -34 -24 -10 0 0 12;740:-6 -8 140 10 -50 40 20 -20 -26 -14 0 0 14;940:-10 -10 196 30 40 100 14 -14 -20 -14 0 0 14;1100:26 6 84 0 80 6 44 -54 -30 -8 0 0 26;1500:24 4 82 0 78 6 42 -52 -30 -8 0 0 24;1900:" + G, "sabrelaser"), "swish", 0.17);
            Cles("Combat", "Sabre lumineux : grand moulinet des deux côtés", "0:" + G + ";200:0 0 90 0 -40 40 14 -15 -14 -10;340:6 2 0 0 -40 40 18 -18 -14 -10;480:0 0 -90 0 40 60 14 -15 -14 -10;620:-6 -4 -180 0 40 60 14 -15 -14 -10;760:0 0 -270 0 -40 40 14 -15 -14 -10;900:6 2 -360 0 -40 40 18 -18 -14 -10;1040:0 0 -450 0 40 60 14 -15 -14 -10;1180:-6 -4 -540 0 40 60 14 -15 -14 -10;1320:0 0 -630 0 -40 40 14 -15 -14 -10;1600:14 2 -624 0 -60 20 28 -32 -24 -8 0 0 8;2100:12 2 -624 0 -60 20 28 -32 -24 -8 0 0 8;2500:8 0 -650 100 55 110 14 -15 -14 -10", "sabrelaser");
            Bruit(Cles("Combat", "Sabre lumineux : dévie trois tirs", "0:" + G + ";350:2 -2 73 57 42 91 14 -15 -14 -10;480:-6 -6 104 6 73 56 10 -10 -18 -12 0 0 -3;700:4 0 56 78 26 102 14 -15 -14 -10;950:10 4 34 67 13 78 20 -24 -14 -10;1100:4 2 59 6 49 6 12 -14 -18 -12 0 0 -5;1350:2 -2 59 72 33 98 14 -15 -14 -10;1650:-6 -8 112 6 73 76 14 -15 -14 -10;1780:-10 -10 110 6 104 11 8 -8 -20 -14 0 0 -7;2100:4 0 48 88 22 109 14 -15 -14 -10;2500:" + G, "cible"), "swish", 0.19);
            Bruit(Cles("Combat", "Sabre lumineux : salto et frappe plongeante", "0:" + G + ";200:" + Cr + ";400:" + Boule + " 60 120;600:" + Boule + " 84 270;780:30 10 170 10 166 14 40 -60 10 -60 60 360;930:44 6 50 0 46 4 60 -80 -10 -50 0 360;1300:44 6 50 0 46 4 60 -80 -10 -50 0 360;1650:" + G + " 0 360", "sabrelaser"), "swish", 0.5);
            Cles("Combat", "Deux épées : tourbillon", "0:" + G + ";180:0 0 90 0 -90 0 10 -10 -10 -10;300:4 2 0 0 -180 0 14 -14 -14 -10;420:0 0 -90 0 -270 0 10 -10 -10 -10;540:-4 -2 -180 0 -360 0 14 -14 -14 -10;660:0 0 -270 0 -450 0 10 -10 -10 -10;780:4 2 -360 0 -540 0 14 -14 -14 -10;900:0 0 -450 0 -630 0 10 -10 -10 -10;1020:-4 -2 -540 0 -720 0 14 -14 -14 -10;1200:24 4 -626 0 -640 0 38 -44 -30 -8 0 0 14;1650:22 4 -626 0 -640 0 36 -42 -30 -8 0 0 14;2050:8 0 -650 100 -665 110 14 -15 -14 -10", "deuxepees");
            Bruit(Cles("Combat", "Deux épées : ciseaux", "0:" + G + ";250:-12 -10 150 10 -120 -10 14 -10 -18 -12;500:-14 -12 156 6 -126 -6 14 -10 -18 -12;660:24 4 70 4 108 0 36 -42 -28 -8 0 0 12;1000:24 4 72 2 106 0 36 -42 -28 -8 0 0 12;1250:8 0 40 40 130 20 18 -18 -18 -10 0 0 6;1400:20 2 110 0 66 4 32 -36 -26 -8 0 0 12;1700:" + G, "deuxepees"), "swish", 0.35);
            Osc("Combat", "Deux épées : garde croisée", "8 0 66 50 100 14 14 -15 -14 -10", "12 4 62 56 96 20 18 -20 -14 -14", 1.3, 4, "deuxepees");
            Anim fruits = Cles("Combat", "Tranche des fruits au vol", "0:" + G + ";420:-12 -20 176 10 40 60 14 -10 -18 -12;600:10 -12 110 0 -30 50 24 -24 -22 -8 0 0 4;780:22 10 40 -10 -40 40 34 -40 -24 -10 0 0 8;1100:12 -16 20 -20 40 60 20 -20 -20 -10 0 0 4;1280:-4 -20 130 0 -40 40 14 -10 -20 -12;1460:-12 -22 190 10 40 60 14 -10 -20 -14;1780:-10 -22 180 10 40 60 14 -10 -20 -12 6;1960:8 -14 112 0 -40 40 24 -24 -22 -8 8;2140:22 8 36 0 -50 40 34 -40 -24 -10 0 0 8;2600:" + G, "fruits");
            fruits.Bruits = new[] { "swish", "swish", "swish" }; fruits.BruitsA = new[] { 0.21, 0.47, 0.73 };
            Bruit(Cles("Combat", "Fend une pastèque, les yeux bandés", "0:" + S + ";350:4 0 80 10 -60 -20 12 -10 -12 -8;700:6 -4 96 10 -80 -10 -8 -10 14 -8;1050:4 2 84 20 -40 -20 12 -10 -12 -8;1300:-12 -10 176 10 170 14 14 -10 -18 -12;1500:-14 -12 182 10 176 14 14 -10 -18 -12;1610:26 8 64 0 60 4 38 -46 -26 -10 0 0 4;2000:26 8 62 0 58 4 38 -46 -26 -10 0 0 4;2350:-4 -10 63 118 48 136 6 0 -6 0;2700:-8 -14 160 0 -40 20 6 0 -6 0;3000:" + S, "pasteque"), "coup", 0.53);
            Cles("Combat", "Fait tournoyer une fourchette géante", "0:" + G + ";150:0 0 90 0 -30 60 14 -15 -14 -10;300:0 0 180 0 -30 60 14 -15 -14 -10;450:0 0 270 0 -30 60 14 -15 -14 -10;600:0 0 360 0 -30 60 14 -15 -14 -10;750:0 0 450 0 -30 60 14 -15 -14 -10;900:0 0 540 0 -30 60 14 -15 -14 -10;1050:0 0 630 0 -30 60 14 -15 -14 -10;1250:-12 -6 400 60 50 100 14 -20 -22 -16;1450:26 2 452 0 60 40 42 -46 -32 -8 0 0 14;1900:24 2 452 0 60 40 40 -44 -32 -8 0 0 14;2300:8 0 430 100 55 110 14 -15 -14 -10", "fourchette");
            Bruit(Cles("Combat", "Attaque à la fourchette géante", "0:" + G + ";300:-10 -4 20 70 -30 110 14 -20 -22 -16;480:28 0 64 26 10 90 44 -48 -32 -8 0 0 16;700:6 0 30 60 -20 110 20 -26 -20 -14 0 0 6;880:30 0 64 26 10 90 46 -50 -34 -8 0 0 20;1250:28 0 64 26 10 90 44 -48 -32 -8 0 0 18;1700:" + G, "fourchette"), "swish", 0.26);
            Bruit(Cles("Combat", "Pare et assomme à la cuillère géante", "0:" + G + ";300:-6 0 120 30 60 80 12 -16 -20 -14;650:-8 2 124 30 64 80 10 -18 -22 -16 0 0 -5;1000:-14 -8 180 14 60 100 14 -10 -20 -14;1180:26 6 66 4 -20 60 36 -44 -28 -8 0 0 12;1550:26 6 66 4 -20 60 36 -44 -28 -8 0 0 12;1950:" + G, "cuillere"), "coup", 0.6);
            Cles("Combat", "Cow-boy : dégaine son pistolet à eau", "0:0 10 -35 105 -10 12 14 0 -14 0;500:4 14 16 20 -24 30 16 -4 -16 -4;840:8 4 20 21 -40 30 18 -10 -18 -8;1000:-4 0 89 6 -50 30 18 -10 -18 -8;1260:-6 -2 92 6 -50 30 18 -10 -18 -8;2550:-4 -2 89 6 -50 30 18 -10 -18 -8;2800:-6 -10 77 92 -35 105 6 0 -6 0;3150:-6 -8 71 97 -35 105 6 0 -6 0;3500:0 10 -35 105 -10 12 14 0 -14 0", "cowboy");
            Bruit(Cles("Combat", "Arbalète : vise, tire et recharge", "0:" + G + ";400:6 8 37 93 62 53 14 -15 -14 -10;1000:8 10 36 99 63 55 14 -15 -14 -10;1134:-6 2 68 53 93 6 12 -14 -18 -12 0 0 -4;1400:6 6 33 91 52 64 14 -15 -14 -10;1750:26 16 -18 61 -48 85 30 -50 -6 -40;2100:24 14 -13 64 -86 123 30 -50 -6 -40;2450:8 8 34 98 58 61 14 -15 -14 -10;2700:" + G, "arbalete"), "swish", 0.42);
            Bruit(Cles("Combat", "Pousse un cri qui fait trembler l'air", "0:" + G + ";400:-16 -14 40 110 -40 -110 14 -14 -18 -14;700:-20 -18 40 114 -40 -114 14 -16 -20 -16;860:24 -24 -50 20 -60 20 34 -40 -24 -12;1400:26 -26 -54 22 -64 22 34 -40 -24 -12;1900:24 -24 -50 20 -60 20 34 -40 -24 -12;2350:26 -26 -54 22 -64 22 34 -40 -24 -12;2600:20 14 40 20 30 20 34 -50 10 -44;3000:" + G, "cri"), "energie", 0.27);
            Bruit(Cles("Combat", "Encaisse un rayon à pleines mains", "0:" + G + ";300:4 0 71 64 40 75 20 -20 -20 -10;450:-8 6 100 6 80 6 8 -20 -30 -14 0 0 -6;900:18 8 71 68 38 81 34 -50 -34 -10 0 0 -18;1400:20 10 67 76 34 86 36 -54 -34 -10 0 0 -28;1900:22 8 60 97 21 107 36 -54 -36 -8 0 0 -24;2300:26 4 85 61 47 88 44 -54 -38 -6 0 0 -2;2450:-6 -14 150 10 -60 -20 20 -14 -20 -10 0 0 4;2900:-6 -12 -35 105 -45 112 6 0 -6 0;3300:" + S, "rayonrecu"), "coup", 0.14);
            Bruit(Cles("Combat", "Soulève des blocs par la pensée et les lance", "0:" + S + ";300:20 14 30 20 -30 -20 24 -34 -14 -20;600:10 6 60 20 -60 -20 20 -24 -16 -16;1200:-8 -14 120 20 -120 -20 16 -12 -18 -12;1600:-10 -18 128 24 -128 -24 16 -14 -18 -14 3;1950:-10 -16 150 30 -60 -60 14 -14 -22 -16;2100:24 2 92 0 -50 20 40 -44 -30 -8 0 0 12;2600:22 2 90 0 -50 20 38 -42 -30 -8 0 0 12;3200:" + S, "levite"), "energie", 0.1);
            Anim punch = Cles("Combat", "Le punching-ball finit par se venger", "0:" + G + ";280:-4 0 50 120 60 100 12 -14 -16 -12;380:20 2 88 21 50 110 30 -30 -26 -8 0 0 4;560:" + G + ";800:-4 0 50 120 60 100 12 -14 -16 -12;900:20 2 83 24 50 110 30 -30 -26 -8 0 0 4;1080:" + G + ";1320:-8 -4 40 120 60 100 12 -14 -20 -14;1420:26 2 78 51 50 110 36 -40 -30 -8 0 0 8;1620:-4 -10 -35 105 -45 112 6 0 -6 0;1920:-4 -12 -35 105 -45 112 6 0 -6 0;2180:-30 -30 110 20 -110 -20 30 -20 -10 -20 10 0 -18;2400:-40 10 -50 -10 -60 -10 90 0 84 0 0 0 -34;2750:0 24 130 120 -50 -10 90 0 84 0 0 0 -34;3000:" + S, "punchball");
            punch.Bruits = new[] { "coup", "coup", "coup", "aie" }; punch.BruitsA = new[] { 0.13, 0.31, 0.49, 0.73 };
            Bruit(Cles("Combat", "Attrape une flèche au vol", "0:" + S + ";500:-2 -4 20 30 -20 20 10 -8 -10 -8;820:0 -4 81 46 -20 20 12 -12 -14 -10;884:-8 -6 91 6 -30 20 12 -12 -18 -12 0 0 -2;1100:-10 -6 91 6 -30 20 12 -12 -18 -12 0 0 -4;1500:4 14 31 94 -35 105 6 0 -6 0;2000:4 16 31 94 -35 105 6 0 -6 0;2300:-4 -10 97 66 -35 105 6 0 -6 0;2600:" + S, "flecheattrapee"), "attrape", 0.34);
            Bruit(Cles("Combat", "Pulvérise un bloc d'un coup de poing", "0:" + G + ";500:-12 -4 -30 100 60 90 10 -20 -24 -18 0 0 -6;1100:-14 -6 -36 106 64 90 10 -22 -24 -20 0 0 -8;1288:24 2 66 70 40 100 38 -42 -30 -8 0 0 12;1650:22 2 64 70 40 100 36 -40 -30 -8 0 0 12;2100:-4 -8 100 110 -35 105 6 0 -6 0;2400:-4 -6 104 118 -35 105 6 0 -6 0;2800:" + S, "blocbrise"), "coup", 0.46);
            Bruit(Cles("Combat", "Pulvérise un bloc d'un coup de pied circulaire", "0:" + G + ";400:-4 0 60 100 50 110 -20 -10 10 -20;900:-10 0 50 100 60 110 -24 -30 4 -14 0 0 4;1100:-20 4 40 80 -40 60 60 -90 -2 -6 0 0 10;1200:-30 10 -20 40 60 70 98 -2 -4 -6 0 0 16;1500:-26 10 -20 40 60 70 92 -10 -4 -6 0 0 16;1800:" + G + " 0 0 8;2200:-4 -10 -35 105 -45 112 6 0 -6 0;2600:" + S, "blocbrise"), "coup", 0.46);
            Bruit(Cles("Combat", "Casse un bloc d'un coup de tête… et voit trente-six chandelles", "0:" + S + ";400:-10 -20 -35 105 -45 112 14 -10 -14 -10 0 0 -6;900:-16 -30 -40 20 -50 20 16 -14 -18 -14 0 0 -6;1196:30 24 -50 10 -60 10 34 -40 -26 -8 0 0 20;1400:-14 -20 60 40 -60 -40 14 -10 -18 -10 0 0 6;1650:8 14 20 20 -30 10 18 -18 -6 -10 0 0 4;1900:-8 -10 10 20 -10 20 8 -10 -16 -10 0 0 2;2200:10 24 130 120 -10 20 6 0 -6 0;2600:" + S, "blocbrise"), "coup", 0.46);
            Bruit(Cles("Combat", "Lance une volée de cartes", "0:" + S + ";350:-4 4 -3 115 18 80 6 0 -6 0;600:-10 0 55 168 50 80 10 -14 -20 -14;800:16 2 96 6 -30 30 28 -28 -24 -8;960:2 0 15 141 -20 40 18 -18 -18 -10;1120:18 2 80 6 -30 30 30 -30 -24 -8;1300:2 0 74 136 -20 40 18 -18 -18 -10;1460:18 0 113 6 -30 30 30 -30 -24 -8;1900:14 0 105 6 -30 30 26 -26 -22 -8;2400:" + S, "cartesvolees"), "swish", 0.32);
            Bruit(Cles("Combat", "Se rue en laissant trois images derrière lui", "0:" + G + " 0 0 -30;260:34 -10 -50 60 -60 70 50 -70 -30 -30 0 0 -30;420:38 -6 92 0 -50 40 60 -56 -44 -4 0 0 20;560:20 0 60 100 92 0 40 -44 -34 -8 0 0 30;680:24 0 92 0 50 100 44 -48 -34 -8 0 0 34;840:-20 4 40 90 60 100 92 -4 -10 -8 0 0 34;1100:-10 -4 60 90 50 100 30 -50 -14 -12 0 0 26;1500:" + G, "trainee"), "swish", 0.2);
            Cles("Combat", "Pose de transformation", "0:" + S + ";300:30 14 60 100 50 110 62 -112 52 -104;650:-4 -8 -90 0 90 0 30 -30 -30 -30;1000:-4 -8 -180 0 0 0 30 -30 -30 -30;1350:0 -10 -270 0 -90 0 30 -30 -30 -30;1700:8 0 -240 -90 -60 90 30 -30 -30 -30;1950:-14 -24 -210 0 -150 0 16 -10 -18 -10 26;2250:-10 -20 -206 -4 -154 4 18 -14 -18 -14;2900:-10 -20 -206 -4 -154 4 18 -14 -18 -14;3300:0 0 -350 12 -10 12 6 0 -6 0", "aura");

            // --- acrobaties
            Bruit(Cles("Acrobaties", "Plonge à travers un cerceau de feu", "0:" + S + " 0 0 -60;250:" + Cr + " 0 0 -60;480:-10 -20 150 10 140 20 -20 -20 20 -60 34 40 -10;680:0 -20 170 4 166 8 -8 -4 -4 -4 62 82 40;880:0 -16 170 4 166 8 -8 -4 -4 -4 58 98 80;1060:20 10 150 10 146 14 30 -30 20 -20 10 130 106;1220:" + Boule + " 0 210 112;1400:" + Boule + " 0 310 116;1560:" + Cr + " 0 360 112;1900:-6 -15 160 -10 -160 10 8 0 -8 0 0 360 100;2400:-6 -15 160 -10 -160 10 8 0 -8 0 0 360 80;3000:" + S + " 0 360", "cerceaufeu"), "grandsaut", 0.12);
            Bruit(Cles("Acrobaties", "Décolle d'une bascule", "0:" + S + ";190:4 4 40 30 -40 30 50 -60 -10 -20 9 0 14;380:0 -20 60 30 -40 -20 8 -4 -8 -4 4 0 26;640:14 4 40 60 -40 60 34 -50 24 -46 2 0 26;740:-4 -10 150 20 -150 -20 10 -10 -14 -14 50 0 24;980:" + Boule + " 120 -140 14;1200:" + Boule + " 128 -280 2;1420:-6 -10 140 20 -140 -20 14 -20 -14 -30 70 -360 -8;1620:" + Cr + " 0 -360 -16;1900:-6 -15 160 -10 -160 10 8 0 -8 0 0 -360 -16;2400:-6 -15 160 -10 -160 10 8 0 -8 0 0 -360 -12;2900:" + S + " 0 -360 0", "bascule"), "grandsaut", 0.23);
            Bruit(Cles("Sport", "Kickflip", "0:10 0 70 10 -70 -10 30 -30 -24 -20 12;350:34 4 40 20 -60 10 70 -112 44 -96 12;520:-4 -8 130 10 -110 -10 16 -14 -20 -30 40;720:6 -4 100 10 -100 -10 70 -100 40 -84 74;900:8 -4 90 10 -90 -10 60 -80 30 -70 66;1080:20 0 70 10 -80 -10 44 -60 -10 -40 20;1180:34 4 60 20 -70 10 66 -104 34 -84 12;1500:10 0 70 10 -70 -10 30 -30 -24 -20 12", "skateflip", 150), "saut", 0.3);
            Bruit(Cles("Sport", "Retourné acrobatique", "0:" + S + ";500:4 -10 40 40 -40 30 14 -14 -10 -10;900:" + Cr + ";1120:-14 -10 120 10 -120 -10 30 -60 -10 -30 40 -20;1300:-10 10 100 10 -110 -10 70 -40 20 -80 84 -70;1395:-10 20 90 10 -110 -10 96 -4 10 -60 92 -100;1560:-6 20 90 10 -120 -10 60 -40 60 -10 74 -110;1800:" + Dos + " 0;2300:" + Dos + " 0;2550:-14 -16 150 10 -150 -10 90 0 84 0 0 0 -6;2900:" + Cr + ";3100:" + S, "ballonretourne"), "coup", 0.45);
            Osc("Acrobaties", "Jongle avec trois épées", "-4 -22 83 51 32 158 12 -8 -12 -8", "0 -24 36 93 92 123 8 -4 -8 -4", 0.45, 14, "jongleepees");
            Ajouter("Acrobaties", "Fait tournoyer des bolas de feu", 0.8, 10, t =>
            {
                double f = 2 * Math.PI * t, s = Math.Sin(f), c = Math.Cos(f);
                double[] p = L("0 -6 92 0 -92 0 14 -8 -14 -8");
                p[I.Torse] = 5 * s; p[I.Ep1] = 92 + 12 * s; p[I.Ep2] = -92 + 12 * s; p[I.Co1] = 10 * c; p[I.Co2] = 10 * c; p[I.Ge1] = -8 - 10 * Math.Abs(c); p[I.Ge2] = -8 - 10 * Math.Abs(s);
                return p;
            }).Objet = "bolas";
            Bruit(Cles("Acrobaties", "Salto par-dessus un ennemi, image par image", "0:" + S + " 0 0 -40;220:" + Cr + " 0 0 -40;420:-4 -10 150 20 -160 -10 30 -50 -10 -30 60 60 -24;620:" + Boule + " 100 180 0;820:" + Boule + " 90 290 26;1020:6 5 120 40 -120 -40 20 -30 -15 -40 30 360 46;1180:" + Cr + " 0 360 50;1500:8 0 -70 -10 -60 -10 14 -15 -14 -10 0 360 40;2000:" + S + " 0 360", "trainee"), "grandsaut", 0.12);

            // --- sport
            Osc("Sport", "Fait des pompes, un bloc sur le dos", "0 -14 62 0 64 0 0 0 2 0 0 62", "0 -10 20 92 22 94 0 0 2 0 0 78", 1.4, 5, "blocdos");
            Cles("Sport", "Soulève un bloc d'obsidienne", "0:" + S + " 0 0 4;350:40 10 60 10 56 14 50 -80 20 -70 0 0 4;640:56 16 4 6 -2 6 62 -112 52 -104 0 0 4;900:40 4 -10 97 -22 99 44 -76 10 -64 0 0 4;1200:-6 -6 47 93 35 109 20 -30 -14 -20 0 0 4;1450:10 -4 14 124 -2 134 34 -54 -6 -44 0 0 4;1700:-4 -10 176 0 172 4 16 -14 -16 -12 0 0 4;2000:2 -8 178 0 174 4 14 -16 -18 -12 0 0 6;2300:-4 -10 176 0 172 4 18 -14 -14 -14 0 0 2;2560:8 -6 160 0 156 4 24 -26 -20 -10 0 0 6;2800:24 10 60 10 50 20 30 -34 -20 -10 0 0 2;3200:" + S, "grosbloc");
            Ajouter("Sport", "Court dans une roue de hamster", 0.42, 18, t => { double[] p = (double[])Course.Pose(t).Clone(); p[I.Air] += 2; p[I.X] = 0; return p; }).Objet = "rouehamster";
            Ajouter("Sport", "Remonte un escalator à contresens", 0.5, 14, t =>
            {
                double f = 2 * Math.PI * t, s = Math.Sin(f), c = Math.Cos(f);
                double[] p = L("22 -8 0 80 0 80 0 0 0 0");
                p[I.Ha1] = 34 + 34 * s; p[I.Ha2] = 34 - 34 * s; p[I.Ge1] = -44 - 44 * Math.Max(0, c); p[I.Ge2] = -44 - 44 * Math.Max(0, -c); p[I.Ep1] = -44 * s; p[I.Ep2] = 44 * s; p[I.Air] = 34 + 4 * Math.Abs(s);
                return p;
            }).Objet = "escalator";
            Osc("Danses", "Danse du poteau de corner", "-6 -10 150 20 -35 105 30 -50 -10 -6 2", "8 8 60 60 -35 105 -10 -6 34 -56 2", 0.5, 12, "poteaucorner");

            // --- danses
            Ajouter("Danses", "Marionnette au bout de ses ficelles", 1.6, 6, t =>
            {
                double f = 2 * Math.PI * t, s = Math.Sin(f), c = Math.Cos(f), u = Math.Max(0, s), d = Math.Max(0, -s);
                double[] p = L("0 0 0 0 0 0 0 0 0 0");
                p[I.Torse] = 4 * s; p[I.Tete] = 10 * Math.Sin(f + 0.8); p[I.Ep1] = 60 + 46 * u; p[I.Co1] = -50 + 40 * Math.Sin(f + 1); p[I.Ep2] = -60 - 46 * d; p[I.Co2] = 50 + 40 * Math.Sin(f + 1);
                p[I.Ha1] = 10 + 62 * u; p[I.Ge1] = -20 - 64 * u; p[I.Ha2] = 6 + 62 * d; p[I.Ge2] = -20 - 64 * d; p[I.Air] = 7 + 5 * Math.Abs(s);
                return p;
            }).Objet = "ficelles";
            Cles("Danses", "Enflamme la piste de danse", "0:0 0 40 60 -40 60 6 0 -6 0;250:-6 -14 160 0 -35 105 30 -10 -14 -4;500:10 8 30 -20 -35 105 -10 -6 30 -20;750:-6 -14 160 0 -35 105 30 -10 -14 -4;1000:10 8 30 -20 -35 105 -10 -6 30 -20;1250:0 0 92 0 -92 0 60 -90 -10 -10;1500:0 0 92 0 -92 0 -10 -10 60 -90;1750:26 10 60 80 50 90 62 -112 52 -104;2000:-8 -16 168 0 -168 0 14 -20 -14 -20 30;2250:26 10 60 80 50 90 62 -112 52 -104;2500:-4 -10 100 90 -100 -90 20 -10 -20 -10;2750:4 10 60 110 -60 -110 20 -10 -20 -10;3000:0 0 40 60 -40 60 6 0 -6 0", "piste");
            Osc("Danses", "Disco sur une piste lumineuse", "-8 -14 162 0 -35 105 34 -20 -10 -6 0 0 -4", "12 10 26 -20 -35 105 -8 -6 30 -24 0 0 4", 0.5, 14, "piste");
            Osc("Danses", "Pas de côté sur une piste lumineuse", "-4 -6 100 60 -60 -60 40 -40 -20 -6 0 0 -10", "-4 6 60 60 -100 -60 20 -6 -40 -40 0 0 10", 0.6, 12, "piste");
            Osc("Danses", "Se laisse porter par la musique, casque sur les oreilles", "-4 -14 103 73 -79 153 24 -24 -10 -6 0 0 -3", "6 16 51 122 -55 132 -6 -6 20 -20 0 0 3", 0.6, 12, "casqueaudio");
            Cles("Danses", "Tango, la rose aux dents", "0:0 -6 92 4 -60 -30 6 0 -6 0;400:8 -6 94 0 -64 -30 44 -40 -30 -4 0 0 10;800:0 -8 92 4 -60 -30 6 0 -6 0 0 0 16;1200:8 -6 94 0 -64 -30 44 -40 -30 -4 0 0 26;1500:0 -10 92 4 -60 -30 70 -110 -4 -4 0 0 26;1800:-30 -24 120 10 -70 -20 40 -20 -10 -30 0 0 22;2300:-34 -28 124 10 -74 -20 40 -20 -10 -34 0 0 22;2700:0 -8 -92 -4 92 4 6 0 -6 0 0 0 14;3100:-8 -4 -94 0 94 0 -30 -10 40 -30 0 0 4;3500:0 -6 92 4 -60 -30 6 0 -6 0", "rose");
            Osc("Danses", "Danse country, chapeau de cow-boy", "-8 -10 -20 60 -26 64 54 -30 -8 -8 0 0 -3", "4 8 -20 60 -26 64 -10 -10 30 -60 0 0 3", 0.5, 14, "chapeaucowboy");
            Cles("Quotidien", "Salue du bout de son chapeau de cow-boy", "0:" + S + ";400:0 -4 94 94 -35 105 6 0 -6 0;750:0 -10 100 88 -35 105 6 0 -6 0;1200:14 20 69 92 -35 105 6 0 -6 0;1650:0 -4 94 94 -35 105 6 0 -6 0;2000:0 10 -14 44 -20 48 14 0 -14 0;2700:" + S, "chapeaucowboy");
            Osc("Quotidien", "Assis dans le noir, balaie avec sa lampe torche", "0 -14 70 10 -40 -10 90 0 84 0", "10 14 104 4 -40 -10 90 0 84 0", 2.2, 4, "lampe");

            Ralenti("Plonge à travers un cerceau de feu", "Retourné acrobatique", "Tranche des fruits au vol", "Deux épées : tourbillon", "Sabre lumineux : salto et frappe plongeante", "Sabre lumineux : dévie trois tirs", "Attrape une flèche au vol", "Enfonce la porte d'un coup de pied",
                "Pulvérise un bloc d'un coup de poing", "Décolle d'une bascule", "Plonge dans un tout petit seau", "Kickflip", "Se rue en laissant trois images derrière lui", "Salto par-dessus un ennemi, image par image");
        }


        // À deux : l'autre est en face, à la distance indiquée ; ce qui se touche est visé au même endroit des deux côtés.
        static void VingtQuatriemeDuos()
        {
            const string secret = "0:" + S + ";280:-2 -8 124 6 -35 105 6 0 -6 0;420:-2 -8 124 6 -35 105 6 0 -6 0;680:14 6 31 6 -35 105 6 0 -6 0;820:14 6 31 6 -35 105 6 0 -6 0;1080:10 0 70 130 -35 105 20 -20 -16 -8 0 0 6;1240:10 0 70 130 -35 105 20 -20 -16 -8 0 0 6;1480:4 -10 -35 105 -45 112 10 -10 -50 -70;1640:4 -10 -35 105 -45 112 -50 -70 10 -10;1800:" + Cr + ";2020:-6 -14 150 20 -150 -20 60 -110 50 -100 46;2240:" + Cr + ";2440:-10 -8 50 110 -60 -100 16 -10 -16 -10 10 0 10;2640:-18 -8 35 115 45 105 24 -10 -16 -6 0 0 -2;3300:-18 -12 35 115 45 105 24 -10 -16 -6 0 0 -2;3600:2 0 52 77 -35 105 6 0 -6 0;3780:2 0 52 77 -35 105 6 0 -6 0;4200:" + S;
            Deux("Poignée de main secrète, niveau 100", 62, "Niveau 100 ?", "Niveau 100 !", "La classe.", "On l'a bien répétée !", secret, secret, "pop@0.07 pop@0.17 coup@0.26 saut@0.45 coup@0.58 pop@0.87");

            Duo table = Deux("Bras de fer sur une table", 88, "Prêt à perdre ?", "Jamais de la vie !", "Et voilà !", "On refait, j'ai glissé !",
                "0:" + S + ";450:14 4 82 41 -35 105 80 -90 -10 -90;700:16 4 78 50 -35 105 80 -90 -10 -90;950:18 8 86 29 -35 105 80 -90 -10 -90;1200:14 -4 61 75 -35 105 80 -90 -10 -90;1500:10 -10 44 88 -35 105 80 -90 -10 -90;1750:12 -8 50 84 -35 105 80 -90 -10 -90;2050:20 6 76 54 -35 105 80 -90 -10 -90;2300:26 10 88 17 -35 105 80 -90 -10 -90;2480:32 14 78 6 -35 105 80 -90 -10 -90;2700:32 10 78 6 -35 105 80 -90 -10 -90;3000:-6 -16 160 10 -160 -10 80 -90 -10 -90;3300:" + Cr + ";3500:-6 -14 164 6 -164 -6 10 -20 -14 -30 26;3700:" + Cr + ";4000:" + S,
                "0:" + S + ";450:14 4 82 41 -35 105 80 -90 -10 -90;700:16 4 78 50 -35 105 80 -90 -10 -90;950:12 0 68 62 -35 105 80 -90 -10 -90;1200:20 8 83 33 -35 105 80 -90 -10 -90;1500:24 10 90 6 -35 105 80 -90 -10 -90;1750:22 8 91 8 -35 105 80 -90 -10 -90;2050:14 -2 73 57 -35 105 80 -90 -10 -90;2300:8 -12 51 82 -35 105 80 -90 -10 -90;2480:20 -20 -6 123 -35 105 80 -90 -10 -90;2700:20 -10 -6 123 -35 105 80 -90 -10 -90;3000:24 34 20 10 -35 105 80 -90 -10 -90;3500:10 14 130 120 -35 105 80 -90 -10 -90;4000:" + S, "coup@0.62 saut@0.84");
            table.A.Objet = "tablebras"; table.Hasard = true;

            Duo sabres = Deux("Duel de sabres lumineux", 150, "Voyons ce que tu vaux", "Approche !", "Tu as fait des progrès", "La prochaine fois…",
                "0:" + S + ";300:0 -6 102 92 -35 105 6 0 -6 0;600:8 0 30 114 -4 126 14 -15 -14 -10;820:-12 -8 170 20 160 24 14 -10 -20 -14;960:20 2 87 68 64 104 34 -38 -26 -8 0 0 16;1160:-8 0 60 60 50 70 10 -16 -20 -14 0 0 4;1320:22 8 15 79 -3 86 34 -42 -26 -8 0 0 18;1520:-6 -4 130 40 120 46 12 -14 -20 -12 0 0 8;1680:24 4 64 105 41 133 40 -44 -30 -8 0 0 24;1950:28 6 71 109 50 137 44 -50 -34 -6 0 0 28;2250:22 2 69 93 45 122 36 -42 -34 -10 0 0 18;2500:30 8 75 109 57 138 46 -52 -36 -6 0 0 30;2750:20 4 94 0 -40 30 40 -44 -30 -8 0 0 30;3200:4 4 84 4 -35 105 14 -10 -14 -8 0 0 22;3700:" + S,
                "0:" + S + ";300:0 -6 102 92 -35 105 6 0 -6 0;600:8 0 30 114 -4 126 14 -15 -14 -10;820:-12 -8 170 20 160 24 14 -10 -20 -14;960:20 2 87 68 64 104 34 -38 -26 -8 0 0 16;1160:-8 0 60 60 50 70 10 -16 -20 -14 0 0 4;1320:22 8 15 79 -3 86 34 -42 -26 -8 0 0 18;1520:-6 -4 130 40 120 46 12 -14 -20 -12 0 0 8;1680:22 2 65 88 41 116 36 -42 -34 -10 0 0 16;1950:18 0 66 79 40 108 34 -40 -36 -12 0 0 12;2250:28 6 77 104 59 134 44 -50 -34 -6 0 0 24;2500:16 -4 67 74 42 103 34 -40 -36 -12 0 0 10;2750:-14 -10 110 40 -90 -30 80 -90 -10 -90 0 0 -6;3200:4 14 60 80 -35 105 80 -90 -10 -90 0 0 -6;3700:" + S, "energie@0.08 coup@0.26 coup@0.36 coup@0.45 swish@0.74");
            sabres.A.Objet = "sabrelaser"; sabres.B.Objet = "sabrerouge";

            Duo pluie = Deux("Un parapluie pour deux", 70, "Viens t'abriter !", "Brrr, je suis trempé !", "Il y a de la place", "Tu me sauves !",
                "0:4 4 46 110 -10 12 6 0 -6 0;600:4 8 51 106 -10 12 6 0 -6 0;1000:10 0 69 100 -10 12 20 -20 -14 -8 0 0 8;1500:8 -4 71 100 -10 12 10 -8 -12 -8 0 0 12;2200:6 4 72 96 -10 12 10 -8 -12 -8 0 0 12;2700:8 -6 74 98 -10 12 10 -8 -12 -8 0 0 12;3200:6 4 72 96 -10 12 10 -8 -12 -8 0 0 12;3800:4 4 46 110 -10 12 6 0 -6 0",
                "0:" + S + ";250:22 24 150 130 146 134 20 -30 4 -26;450:24 26 150 126 146 130 22 -32 2 -24;650:22 24 150 130 146 134 20 -30 4 -26;850:24 26 150 126 146 130 22 -32 2 -24;1150:10 0 60 110 50 118 30 -40 -20 -16 0 0 8;1500:0 -10 60 110 50 118 6 0 -6 0 0 0 16;2000:2 -4 50 112 40 118 6 0 -6 0 0 0 16;2500:0 -12 110 70 -35 105 6 0 -6 0 0 0 16;3200:0 -8 35 115 45 105 6 0 -6 0 0 0 16;3800:" + S, null);
            pluie.A.Objet = "parapluie";

            Duo far = Deux("Duel de cow-boys au pistolet à eau", 190, "Cette ville est trop petite…", "…pour nous deux.", "Touché !", "Je suis trempé !",
                "0:0 10 -35 105 -10 12 14 0 -14 0;500:4 14 16 20 -24 30 16 -4 -16 -4;840:8 4 20 21 -40 30 18 -10 -18 -8;1000:-4 0 89 6 -50 30 18 -10 -18 -8;1260:-6 -2 92 6 -50 30 18 -10 -18 -8;2550:-4 -2 89 6 -50 30 18 -10 -18 -8;2800:-6 -10 77 92 -35 105 6 0 -6 0;3150:-6 -8 71 97 -35 105 6 0 -6 0;3500:0 10 -35 105 -10 12 14 0 -14 0",
                "0:0 10 -35 105 -10 12 14 0 -14 0;500:4 14 16 20 -24 30 16 -4 -16 -4;900:8 4 20 21 -40 30 18 -10 -18 -8;1100:-4 0 89 6 -50 30 18 -10 -18 -8;1400:-10 -10 110 10 -70 20 20 -10 -20 -8;1650:-16 -14 130 20 -110 -20 14 -14 -24 -14 0 0 -4;1850:-10 -16 150 10 -60 -60 20 -24 -14 -20 0 0 -4;2150:-24 -20 160 10 -120 -20 40 -40 10 -50 4 -24 -8;2350:" + Dos + " -14;2900:" + Dos + " -14;3200:-10 14 60 110 -50 -10 90 0 84 0;3500:0 10 -35 105 -10 12 14 0 -14 0", "swish@0.36 atterrit@0.67");
            far.A.Objet = far.B.Objet = "cowboy";

            Duo lecon = Deux("Leçon de musique", 112, "Et un, deux, trois…", "LAAAA !", "On va… beaucoup répéter.", "J'étais bon, hein ?",
                "0:" + S + ";250:-2 -8 130 30 -35 105 6 0 -6 0;450:6 4 80 20 -35 105 6 0 -6 0;650:-2 -8 130 30 -35 105 6 0 -6 0;850:6 4 80 20 -35 105 6 0 -6 0;1050:-2 -8 130 30 -35 105 6 0 -6 0;1200:6 4 80 20 -35 105 6 0 -6 0;1400:-14 -10 150 128 -150 -128 14 -10 -16 -8 0 0 -6;1700:10 24 150 128 -150 -128 20 -30 -4 -24 0 0 -6;2000:-8 14 150 128 -150 -128 14 -14 -14 -10 0 0 -8;2300:10 24 150 128 -150 -128 20 -30 -4 -24 0 0 -6;2600:0 10 150 128 -150 -128 6 0 -6 0 0 0 -6;2900:4 26 130 120 -35 105 6 0 -6 0;3400:" + S,
                "0:" + S + ";300:-4 -6 -35 105 -45 112 6 0 -6 0;1100:-10 -16 -35 105 -45 112 10 -6 -12 -6;1350:-16 -30 130 -10 -130 10 14 -6 -16 -6;1600:-10 -24 120 10 -120 -10 14 -10 -16 -10;1850:-18 -32 136 -10 -136 10 14 -6 -16 -6 4;2100:-10 -24 120 10 -120 -10 14 -10 -16 -10;2350:-18 -32 140 -10 -140 10 14 -6 -16 -6 4;2650:-4 -10 -35 105 -45 112 6 0 -6 0;2900:40 18 40 80 -40 -30 10 -8 -10 -8;3150:40 18 40 80 -40 -30 10 -8 -10 -8;3400:" + S, "note@0.1 note@0.22 note@0.34 note@0.42 note@0.58 note@0.7");
            lecon.A.Objet = "outil:stick"; lecon.B.Objet = "note";

            Duo couverts = Deux("Fourchette contre cuillère", 156, "La fourchette, c'est mieux !", "La cuillère, voyons !", "Bon, les deux se valent", "Et les baguettes ?",
                "0:" + G + ";300:-10 -6 170 10 50 100 14 -10 -20 -14;480:22 4 80 20 -20 70 34 -40 -26 -8 0 0 10;800:22 6 82 20 -20 70 34 -40 -26 -8 0 0 12;1050:-6 0 30 60 -20 110 12 -20 -22 -16 0 0 2;1230:28 0 64 26 10 90 44 -48 -32 -8 0 0 14;1480:-4 0 120 30 60 80 12 -16 -20 -14 0 0 4;1700:6 2 90 30 50 90 18 -20 -20 -12 0 0 12;2000:14 4 90 24 50 90 26 -30 -24 -10 0 0 16;2300:-4 -6 110 50 -35 105 6 0 -6 0;2700:0 6 100 70 -35 105 6 0 -6 0;3100:" + S,
                "0:" + G + ";300:-8 0 110 40 60 90 10 -16 -20 -14;480:-4 0 116 30 60 84 12 -18 -22 -14 0 0 -4;800:6 2 112 30 60 84 20 -24 -24 -12 0 0 2;1050:-12 -6 170 10 50 100 14 -10 -20 -14;1230:-18 -4 110 60 60 100 10 -20 -26 -20 0 0 -10;1480:24 4 76 20 -20 70 36 -42 -28 -8 0 0 12;1700:6 2 90 30 50 90 18 -20 -20 -12 0 0 12;2000:14 4 90 24 50 90 26 -30 -24 -10 0 0 16;2300:-4 -6 110 50 -35 105 6 0 -6 0;2700:0 6 100 70 -35 105 6 0 -6 0;3100:" + S, "coup@0.15 swish@0.39 coup@0.47 coup@0.6");
            couverts.A.Objet = "fourchette"; couverts.B.Objet = "cuillere";

            Duo ping = Deux("Partie de ping-pong", 140, "À toi de servir !", "Attention, ça va vite !", "Point pour moi !", "Elle était dehors !",
                "0:12 0 26 116 -30 60 24 -28 -18 -10;250:4 0 -16 117 -30 60 18 -24 -16 -12;950:2 0 -39 140 -30 60 16 -22 -18 -14;1200:12 0 26 116 -30 60 24 -28 -18 -10;1500:4 0 -16 117 -30 60 18 -24 -16 -12;2150:2 0 -40 123 -30 60 16 -22 -18 -14;2400:14 2 25 120 -30 60 26 -30 -18 -10;2700:4 0 -16 117 -30 60 18 -24 -16 -12;3350:2 -4 54 168 -30 60 16 -22 -18 -14;3600:16 4 25 125 -30 60 28 -32 -20 -10;3900:4 0 -10 112 -30 60 18 -24 -16 -12;4400:" + Cr + ";4620:-6 -14 164 6 -160 -10 10 -20 -14 -30 28;4850:" + Cr + ";5100:" + S,
                "0:4 0 -16 117 -30 60 18 -24 -16 -12;350:2 0 -39 140 -30 60 16 -22 -18 -14;600:12 0 26 116 -30 60 24 -28 -18 -10;900:4 0 -16 117 -30 60 18 -24 -16 -12;1550:2 0 -40 123 -30 60 16 -22 -18 -14;1800:14 2 25 120 -30 60 26 -30 -18 -10;2100:4 0 -16 117 -30 60 18 -24 -16 -12;2750:2 -4 54 168 -30 60 16 -22 -18 -14;3000:14 2 25 120 -30 60 26 -30 -18 -10;3300:4 0 -16 117 -30 60 18 -24 -16 -12;4000:2 0 -39 140 -30 60 16 -22 -18 -14;4350:26 6 84 94 -50 20 40 -46 -30 -8 0 0 8;4650:6 24 14 10 -10 10 6 0 -6 0;5100:" + S, "pop@0.01 pop@0.12 pop@0.235 pop@0.35 pop@0.47 pop@0.585 pop@0.705 pop@0.82");
            ping.A.Objet = "pingpong"; ping.B.Objet = "raquetteping"; ping.A.Duree = ping.B.Duree;

            Duo tell = Deux("La flèche et la pomme", 160, "Surtout, ne bouge pas !", "Je ne bouge pas, je tremble…", "Dans le mille !", "Je suis vivant !",
                "0:" + S + ";350:-2 0 77 41 48 96 14 -15 -14 -10;720:-4 0 96 6 47 143 14 -15 -14 -10;1250:-6 2 97 6 57 148 14 -15 -14 -10;1840:-6 2 97 6 57 148 14 -15 -14 -10;1960:-4 0 97 6 -70 -20 14 -15 -14 -10;2600:0 -10 86 58 -35 105 6 0 -6 0;3100:-4 -8 120 60 -35 105 6 0 -6 0;3600:" + S,
                "0:" + S + ";500:0 0 10 4 -10 -4 4 -4 0 -6;700:0 0 14 4 -14 -4 6 -8 2 -10;900:0 0 10 4 -10 -4 4 -4 0 -6;1100:0 0 14 4 -14 -4 6 -8 2 -10;1300:0 0 130 120 -130 -120 4 -4 0 -6;1500:0 0 130 120 -130 -120 6 -10 2 -12;1700:0 0 130 120 -130 -120 4 -4 0 -6;1900:0 0 130 120 -130 -120 6 -10 2 -12;2160:0 0 130 120 -130 -120 10 -20 6 -22;2500:4 10 60 60 -40 -40 6 0 -6 0;2800:0 -20 120 130 -120 -130 6 0 -6 0;3050:" + Cr + ";3250:-6 -14 164 6 -164 -6 10 -20 -14 -30 28;3420:" + Cr + ";3600:" + S, "swish@0.52 pop@0.61");
            tell.A.Objet = "arcpomme"; tell.B.Objet = "pommetete";

            Duo dessin = Deux("Dessine-moi un visage", 62, "Bouge plus, j'y suis presque", "Je peux regarder ?", "Chef-d'œuvre !", "C'est moi, ça ?!",
                "0:" + S + ";350:10 0 93 47 -35 105 14 -14 -10 -6 0 0 8;650:12 0 119 6 -35 105 14 -14 -10 -6 0 0 8;850:12 4 79 64 -35 105 14 -14 -10 -6 0 0 8;1050:12 0 115 6 -35 105 14 -14 -10 -6 0 0 8;1250:12 4 74 68 -35 105 14 -14 -10 -6 0 0 8;1480:12 0 95 41 -35 105 14 -14 -10 -6 0 0 8;1750:-8 -8 48 96 -35 105 6 0 -6 0;2300:-10 -10 35 115 45 105 10 -4 -12 -4;2900:-10 -10 35 115 45 105 10 -4 -12 -4;3400:" + S,
                "0:" + S + ";350:0 0 -10 8 -10 8 6 0 -6 0;1500:0 0 -10 8 -10 8 6 0 -6 0;1900:6 14 39 116 3 141 6 0 -6 0;2200:0 -6 130 100 -130 -100 6 0 -6 0;2450:" + Cr + ";2680:-6 -14 164 6 -164 -6 10 -20 -14 -30 34;2900:" + Cr + ";3100:-4 -8 150 20 -150 -20 6 0 -6 0;3400:" + S, "pop@0.42 saut@0.74");
            dessin.A.Objet = "crayon"; dessin.B.Objet = "visagedessine";

            Duo cadre = Deux("Un peu à gauche… non, à droite", 170, "Ça pèse une tonne !", "Un peu à gauche… Stop !", "Ouf.", "Finalement, c'était mieux avant",
                "0:4 0 41 57 27 55 6 0 -6 0;500:-6 -6 100 6 64 53 10 -10 -12 -8;900:-6 -6 100 6 65 53 -4 -8 14 -14 0 0 -14;1300:-6 -6 103 6 68 53 10 -10 -12 -8 0 0 -20;1800:-6 -6 101 6 75 37 24 -20 -14 -10 0 0 -2;2200:-6 -6 103 6 68 53 10 -10 -12 -8 0 0 14;2650:-6 -6 103 6 68 52 -4 -8 14 -14 0 0 4;3100:-6 -8 105 6 72 51 10 -10 -12 -8 0 0 4;3500:20 24 6 86 -2 70 20 -30 4 -26;4100:4 0 41 57 27 55 6 0 -6 0",
                "0:-4 10 -35 105 -45 112 6 0 -6 0;500:-6 -6 76 105 -35 105 6 0 -6 0;900:-4 -6 96 4 -35 105 6 0 -6 0;1050:-4 -6 70 60 -35 105 6 0 -6 0;1250:-4 -6 96 4 -35 105 6 0 -6 0;1450:0 -8 130 20 -130 -20 6 0 -6 0;1750:-4 -6 -96 -4 -35 105 6 0 -6 0;1950:-4 -6 -70 -60 -35 105 6 0 -6 0;2150:-4 -6 -96 -4 -35 105 6 0 -6 0;2400:0 -8 130 20 -130 -20 6 0 -6 0;2800:-8 -4 78 100 -35 105 12 -4 -12 -4;3150:-6 -8 100 64 -35 105 6 0 -6 0;3600:4 12 55 125 20 95 6 0 -6 0;4100:-4 10 -35 105 -45 112 6 0 -6 0", null);
            cadre.A.Objet = "tableau";

            const string grimace = "0:" + S + ";350:0 10 130 120 -130 -120 6 0 -6 0;560:-4 -10 150 20 -150 -20 8 0 -8 0;900:-6 -14 164 6 -164 -6 8 -4 -8 -4 12;1250:0 10 130 120 -130 -120 6 0 -6 0;1600:26 36 6 4 -4 6 10 -12 -4 -12;2200:28 40 4 4 -2 4 10 -14 -4 -14;2450:4 14 130 120 -130 -120 6 0 -6 0;2800:14 4 50 100 -50 -100 14 -10 -14 -10 0 0 6;3350:16 8 60 100 -60 -100 18 -16 -14 -10 0 0 8;3550:0 10 130 120 -130 -120 6 0 -6 0;3800:-16 -14 130 108 -130 -108 16 -10 -18 -8 0 0 -8;4250:-14 -12 130 110 -130 -110 16 -10 -18 -8 0 0 -8;4500:0 10 130 120 -130 -120 6 0 -6 0;4750:-8 -20 50 110 40 118 6 0 -6 0;5200:" + S;
            Duo grimaces = Deux("Concours de grimaces", 104, "Le premier qui rit a perdu", "Facile !", "Ha ha ha !", "J'ai gagné !", grimace, grimace, "pop@0.07 pop@0.27 pop@0.48 pop@0.69");
            grimaces.A.Objet = grimaces.B.Objet = "visages";

            Duo farce = Deux("La chaise qui s'en va", 104, "Je t'en prie, assieds-toi", "Oh, merci !", "Hé hé hé…", "Très drôle.",
                "0:" + S + ";200:-4 -6 80 10 -35 105 6 0 -6 0;330:-12 0 40 60 -50 -20 -20 -50 -4 -8;470:-20 6 40 60 -70 -20 74 -10 -6 -8 0 0 6;650:-14 4 40 60 -60 -20 50 -30 -6 -8 0 0 4;1000:14 20 50 110 40 118 6 0 -6 0;1250:10 8 50 110 40 118 6 0 -6 0;1500:14 20 50 110 40 118 6 0 -6 0;1750:10 8 50 110 40 118 6 0 -6 0;2100:4 10 78 8 -35 105 14 -14 -10 -8;2900:" + S,
                "0:" + S + ";250:30 -4 -20 20 -30 10 60 -70 50 -62;400:24 -6 -20 20 -30 10 70 -84 62 -78;520:-10 -20 110 30 -110 -30 84 -50 76 -46;640:-16 -10 -40 -10 -50 -10 90 0 84 0;760:-10 -4 -40 -10 -50 -10 94 -10 88 -10 5;880:-14 -6 -40 -10 -50 -10 90 0 84 0;1300:-4 -4 35 115 45 105 90 0 84 0;2000:-4 8 35 115 45 105 90 0 84 0;2400:" + Cr + ";2900:" + S, "coup@0.16 atterrit@0.22");
            farce.B.Objet = "chaisederobe";

            Duo fil = Deux("Le billet au bout du fil", 172, "Hi hi… regarde-le", "Oh ! Un billet !", "Ça marche à tous les coups", "C'était un piège ?!",
                "0:" + S + ";350:34 -10 -50 65 40 80 62 -112 52 -104;560:34 -10 -36 61 40 80 62 -112 52 -104;660:26 -14 -63 52 40 80 62 -112 52 -104 0 0 -4;1200:34 -10 -41 57 40 80 62 -112 52 -104;1440:34 -10 -36 61 40 80 62 -112 52 -104;1540:26 -14 -63 52 40 80 62 -112 52 -104 0 0 -4;2000:34 -10 -41 57 40 80 62 -112 52 -104;2260:34 -10 -36 61 40 80 62 -112 52 -104;2360:24 -14 -69 63 40 80 62 -112 52 -104 0 0 -6;2800:14 20 50 110 40 118 6 0 -6 0;3050:10 8 50 110 40 118 6 0 -6 0;3300:14 20 50 110 40 118 6 0 -6 0;3700:" + S,
                "0:" + S + ";300:24 14 16 38 -30 20 30 -40 -14 -20 0 0 4;560:56 8 14 6 -40 20 60 -110 36 -90 0 0 10;700:40 -10 24 6 -40 20 44 -70 0 -40 0 0 8;1000:30 10 60 40 -40 30 40 -60 -20 -30 0 0 20;1330:56 8 12 6 -40 20 60 -110 36 -90 0 0 34;1500:40 -10 24 6 -40 20 44 -70 0 -40 0 0 32;1800:20 -4 60 90 -50 70 50 -70 -30 -20 2 0 44;2060:30 -30 160 10 150 14 -30 -10 10 -40 14 46 52;2280:0 -30 168 10 160 10 -15 0 -12 0 0 76 56;2700:0 -10 168 10 160 10 -15 -90 -12 -60 0 76 56;3000:" + Cr + " 0 0 40;3300:-4 10 -35 105 -45 112 6 0 -6 0 0 0 20;3700:" + S, "swish@0.17 swish@0.4 atterrit@0.61");
            fil.B.Objet = "billet";

            Duo fete = Deux("Accordéon et maracas", 130, "Musique !", "¡Olé!", "Encore une ?", "Encore dix !",
                "0:" + S + ";350:-4 -8 97 6 -53 -69 30 -36 -8 -4;700:8 8 -29 100 12 -76 -8 -4 30 -36;1050:-4 -8 97 6 -53 -69 30 -36 -8 -4;1400:8 8 -29 100 12 -76 -8 -4 30 -36;1750:-4 -8 97 6 -53 -69 30 -36 -8 -4;2100:8 8 -29 100 12 -76 -8 -4 30 -36;2450:-4 -8 97 6 -53 -69 30 -36 -8 -4;2800:-10 -18 120 6 -104 -55 20 -10 -20 -10;3200:8 8 -29 98 11 -74 6 0 -6 0;3600:" + S,
                "0:" + S + ";350:-4 -8 103 65 2 106 30 -40 -8 -4 0 0 6;550:6 4 31 75 113 90 -8 -4 30 -40 0 0 6;750:-4 -8 113 31 19 85 30 -40 -8 -4 0 0 6;950:6 4 31 75 113 90 -8 -4 30 -40 0 0 6;1150:-4 -8 113 31 19 85 30 -40 -8 -4;1400:20 10 60 60 50 80 62 -112 52 -104;1650:-6 -14 160 10 -160 -10 60 -100 50 -96 26;1900:20 10 60 60 50 80 62 -112 52 -104;2150:-4 -8 113 31 19 85 30 -40 -8 -4;2350:6 4 31 75 113 90 -8 -4 30 -40;2550:-4 -8 113 31 19 85 30 -40 -8 -4;2800:-10 -18 160 10 -160 -10 20 -10 -20 -10;3200:40 20 60 60 -60 -60 10 -8 -10 -8;3600:" + S, "note@0.1 note@0.2 note@0.3 saut@0.43 note@0.6 note@0.7");
            fete.A.Objet = "zigzag"; fete.B.Objet = "maracas";
        }


        // Les gags de dessin animé, et de quoi se servir des derniers accessoires.
        static void VingtQuatriemeGags()
        {
            Func<double, double[]> course = Course.Pose;
            Bruit(Ajouter("Émotions", "Mouline sur place, puis démarre en trombe", 3.0, 1, t =>
            {
                if (t < 0.2) { double k = Lisse(t / 0.2); return Mix(L(S), L("-20 -6 60 110 -60 60 80 -110 -6 -10 0 0 -10"), k); }
                if (t < 0.62) { double u = (t - 0.2) / 0.42 * 7, w = u - Math.Floor(u); double[] p = (double[])course(w).Clone(); p[I.Torse] = -14; p[I.X] = -10; p[I.Air] = 12; return p; }      // les jambes tournent, il n'avance pas
                if (t < 0.78) { double u = (t - 0.62) / 0.16, w = u * 2 % 1; double[] p = (double[])course(w).Clone(); p[I.X] = -10 + 72 * u; p[I.Torse] = 34; return p; }
                double[] fin = Mix(L("-26 -10 60 60 -70 -30 60 -20 20 -40 0 0 62"), L(S + " 0 0 0"), Lisse((t - 0.82) / 0.18));
                return fin;
            }), "swish", 0.62);
            Trouver("Mouline sur place, puis démarre en trombe").Objet = "trainee";
            Cles("Émotions", "Figé en plein saut, il fait coucou puis retombe", "0:" + S + ";220:" + Cr + ";480:-4 -10 150 20 -160 -10 30 -50 -10 -30 74;1500:-4 -10 150 20 -160 -10 30 -50 -10 -30 74;1650:-4 -20 150 60 -160 -10 30 -50 -10 -30 74;1800:-4 -20 150 10 -160 -10 30 -50 -10 -30 74;1950:-4 -20 150 60 -160 -10 30 -50 -10 -30 74;2100:-4 -20 150 10 -160 -10 30 -50 -10 -30 74;2250:-4 -10 150 20 -160 -10 30 -50 -10 -30 74;2450:6 5 120 40 -120 -40 20 -30 -15 -40 26;2560:" + Cr + ";2900:" + S);
            Bruit(Cles("Combat", "Surgit d'un mur de neige et tire", "0:" + Cr + ";500:40 14 -64 84 -61 67 62 -112 52 -104;750:40 14 -45 73 -61 67 62 -112 52 -104;1050:-10 -10 160 30 -40 40 14 -14 -18 -14;1300:-14 -14 170 30 -40 40 14 -14 -18 -14;1470:18 2 106 6 -50 30 28 -32 -24 -8;1700:16 -4 74 53 -50 30 28 -32 -24 -8;2000:" + Cr + ";2500:36 -10 40 80 30 90 62 -112 52 -104;3000:" + Cr + ";3500:" + Cr, "murneige"), "lance", 0.42);
            Bruit(Cles("Combat", "Barre la route de son bâton", "0:" + G + ";300:-6 -10 150 20 40 90 14 -10 -14 -8;600:-10 -16 168 10 160 14 14 -10 -18 -10 6;780:14 4 64 10 60 6 34 -40 -24 -10;1050:0 -8 70 4 -70 -10 26 -20 -26 -10;1900:-2 -10 72 4 -72 -10 26 -20 -26 -10;2500:" + G, "baton2"), "coup", 0.31);
            Anim bouton = Ajouter("Émotions", "Martèle un bouton, de plus en plus vite", 4.2, 1, t =>
            {
                if (t < 0.1) return Mix(L(S), L("44 10 60 10 -30 60 46 -66 0 -34"), Lisse(t / 0.1));
                if (t > 0.86) return Mix(L("-10 -16 150 20 -150 -20 12 -8 -14 -8"), L(S), Lisse((t - 0.93) / 0.07));
                double u = (t - 0.1) / 0.76, w = Math.Cos(2 * Math.PI * (2 * u + 17 * u * u * u)), g = (1 - w) / 2;      // deux coups tranquilles, puis la mitraillette
                return Mix(L("38 6 78 10 -30 60 44 -62 0 -32"), L("50 14 34 8 -40 70 48 -72 2 -40"), g);
            });
            bouton.Objet = "bouton"; bouton.Bruits = new[] { "pop", "pop", "pop", "pop" }; bouton.BruitsA = new[] { 0.28, 0.5, 0.62, 0.7 };
            Cles("Émotions", "Chante un chant de marin en se balançant", "0:-10 -6 50 100 -40 -10 90 0 84 0;500:8 10 60 90 -40 -10 90 0 84 0;1000:-12 -10 50 100 -40 -10 90 0 84 0;1500:8 10 60 90 -40 -10 90 0 84 0;2000:-14 -24 150 20 -40 -10 90 0 84 0;2500:8 10 60 90 -40 -10 90 0 84 0;3000:-10 -6 50 100 -40 -10 90 0 84 0", "note").Tours = 2;
            Bruit(Cles("Quotidien", "Lance une pièce par-dessus son épaule et fait un vœu", "0:" + S + ";350:4 14 21 109 -10 12 6 0 -6 0;800:4 16 26 102 -10 12 6 0 -6 0;1050:-6 -10 114 76 -10 12 6 0 -6 0;1200:-10 -16 190 40 -10 12 6 0 -6 0;1500:0 10 60 120 50 126 6 0 -6 0;2300:0 14 60 124 50 130 6 0 -6 0;2700:-4 -10 76 109 -35 105 6 0 -6 0;3100:" + S, "item:gold_nugget"), "lance", 0.38);
            Cles("Acrobaties", "Esquive des poutres, en équilibre sur une jambe", "0:" + S + ";450:40 -20 120 0 -100 0 -60 -10 0 -4;800:78 -40 96 0 -96 0 -84 0 4 -8;1300:80 -44 100 0 -92 0 -86 0 6 -12;1700:40 -20 120 0 -100 0 -60 -10 0 -4;2000:0 -6 90 0 -90 0 80 -90 0 -4;2350:-40 20 60 0 -120 0 74 0 -2 -10;2850:-42 24 64 0 -116 0 78 0 -2 -12;3200:0 -6 90 0 -90 0 80 -90 0 -4;3600:" + S);
            Cles("Acrobaties", "Descend en douceur, accroché à trois poules", "0:0 -12 176 4 40 20 20 -30 -10 -30 88 0;500:0 -16 178 2 -60 -20 -20 -30 24 -40 74 4;1000:0 -12 176 4 60 20 24 -30 -14 -30 58 -4;1500:0 -16 178 2 -60 -20 -20 -30 24 -40 42 4;2000:0 -12 176 4 60 20 24 -30 -14 -30 24 -4;2400:0 -16 178 2 -20 -10 10 -10 -10 -10 6 2;2600:20 4 170 4 -30 20 40 -70 30 -64;3000:-4 -14 168 8 -35 105 6 0 -6 0;3600:-4 -14 168 8 -35 105 6 0 -6 0", "poules");
            Cles("Danses", "Danse de la cornemuse", "0:-4 2 60 90 34 102 6 0 -6 0;300:-4 2 64 86 30 106 60 -90 -4 -4 8;600:-4 2 60 90 34 102 6 0 -6 0;900:-4 2 64 86 30 106 -4 -4 60 -90 8;1200:-4 2 60 90 34 102 50 -4 -10 -6 6;1500:-4 2 64 86 30 106 6 0 -6 0;1800:-4 2 60 90 34 102 -10 -6 50 -4 6;2100:-4 2 64 86 30 106 20 -30 -20 -30;2400:-4 2 60 90 34 102 6 0 -6 0", "cornemuse").Tours = 3;
            Osc("Danses", "Danse des deux épées", "-6 -10 160 10 -70 -10 34 -40 -10 -6 0 0 -4", "6 6 70 10 -160 -10 -10 -6 34 -40 0 0 4", 0.6, 12, "deuxepees");
            Osc("Danses", "Danse des ailes", "-4 -12 120 20 -120 -20 10 -10 -10 -10 14", "14 8 50 10 -50 -10 34 -50 20 -44 0", 0.8, 10, "ailes");
            Cles("Danses", "Danse au sabre lumineux", "0:0 0 90 0 -60 20 6 0 -6 0;300:-6 -8 170 0 -90 0 30 -40 -10 -4;600:10 6 60 -20 60 90 40 -50 -24 -10;900:0 -6 -60 -10 90 0 -10 -8 24 -24;1200:-8 -10 -170 0 150 0 14 -10 -14 -10 10;1500:20 8 -290 0 -60 30 50 -70 -20 -20;1800:-4 -8 -200 0 -100 0 -10 -4 60 -90;2100:0 -10 -190 10 -35 105 6 0 -6 0;2500:0 0 -270 0 -60 20 6 0 -6 0", "sabrelaser");
            Osc("Sport", "Travaille son direct, gants aux poings", "14 0 92 6 50 110 26 -28 -22 -8 0 0 2", "-4 0 50 120 91 6 14 -18 -18 -12", 0.34, 16, "gants");
            Cles("Sport", "Saute à la perche par-dessus une fenêtre invisible", "0:" + S + " 0 0 -60;200:20 0 -1 158 1 -136 50 -60 -40 -10 0 0 -50;450:24 0 43 150 -26 -132 -40 -20 60 -70 2 0 -34;650:10 -10 160 0 150 10 30 -60 -20 -20 10 0 -14;900:-20 10 150 10 140 10 100 -40 90 -50 70 -70 4;1150:0 10 170 0 160 0 10 -10 0 -10 120 -170 20;1400:10 -10 100 20 -100 -20 20 -40 -10 -40 110 -290 40;1700:6 5 150 20 -150 -20 20 -30 -15 -40 50 -360 50;1900:" + Cr + " 0 -360 50;2200:-6 -15 160 -10 -160 10 8 0 -8 0 0 -360 40;2800:" + S + " 0 -360", "baton2");
            Cles("Quotidien", "Lit son parchemin et le laisse s'enrouler", "0:" + S + ";350:4 14 71 79 23 48 6 0 -6 0;900:4 20 71 79 26 37 6 0 -6 0;1500:4 28 71 79 33 18 6 0 -6 0;1750:-8 -10 33 84 28 78 6 0 -6 0;2100:-10 10 55 125 20 95 6 0 -6 0;2700:" + S, "item:paper");
            Osc("Émotions", "Se bouche les oreilles de toutes ses forces", "14 24 150 128 -150 -128 20 -30 -4 -24", "20 30 152 130 -152 -130 24 -36 0 -30", 0.3, 14, "note");
            Osc("Gestes", "Joue aux maracas, tranquille", "0 -6 52 85 9 78", "2 -2 31 61 24 121", 0.4, 12, "maracas");
            Osc("Gestes", "Éclaire le plafond avec sa lampe", "-6 -24 130 4 -35 105", "-6 -28 158 0 -35 105", 1.6, 4, "lampe");
            Osc("Gestes", "Tient un ballon au bout d'un fil", "0 -14 22 106 -10 12", "0 -18 35 101 -10 12", 1.8, 4, "ballonfil");
            Osc("Gestes", "Écoute sa chanson préférée, casque sur les oreilles", "-2 -12 150 128 -150 -128", "8 18 150 124 -150 -124", 0.55, 10, "casqueaudio");
            Ralenti("Figé en plein saut, il fait coucou puis retombe", "Saute à la perche par-dessus une fenêtre invisible", "Surgit d'un mur de neige et tire", "Sabre lumineux : trois coups enchaînés");
        }

        // ------------------------------------------------------------ vingt-cinquième fournée : voyages, métiers, contes, jeux vidéo, cirque, gags du quotidien
        // (les accessoires sont dans Accessoires.Suite)

        const double tour = 2 * Math.PI;

        // De combien le point le plus bas du corps est sous les hanches.
        static double Dessous(double[] p)
        {
            Func<double, double> C = a => Math.Cos(a * Math.PI / 180);
            double rot = p[I.Rot], dos = rot + p[I.Torse], cou = -38 * C(dos), bas = Math.Max(0, cou - 14 * C(dos + p[I.Tete]) + 13);
            foreach (int i in new[] { I.Ep1, I.Ep2 }) { double a = p[i] - rot, y = cou + 19 * C(a); bas = Math.Max(bas, Math.Max(y, y + 19 * C(a + p[i == I.Ep1 ? I.Co1 : I.Co2]))); }
            foreach (int i in new[] { I.Ha1, I.Ha2 }) { double a = p[i] - rot, y = 22 * C(a); bas = Math.Max(bas, Math.Max(y, y + 22 * C(a + p[i == I.Ha1 ? I.Ge1 : I.Ge2]))); }
            return bas;
        }

        // Met les hanches à une place donnée (d'habitude, c'est le point le plus bas qui est posé par terre) : balançoires, roues, barre fixe.
        static double[] Hanche(double[] p, double x, double hauteur)
        {
            p[I.X] = x;
            p[I.Air] = hauteur - Dessous(p);
            return p;
        }

        // Plusieurs bruits : "coup@0.2 pop@0.45"
        static Anim Bruite(Anim a, string bruits)
        {
            string[] m = bruits.Split(' ');
            a.Bruits = new string[m.Length]; a.BruitsA = new double[m.Length];
            for (int i = 0; i < m.Length; i++) { string[] b = m[i].Split('@'); a.Bruits[i] = b[0]; a.BruitsA[i] = double.Parse(b[1], CultureInfo.InvariantCulture); }
            return a;
        }

        static void VingtCinquieme()
        {
            // --- en chemin
            Route("Voyage en montgolfière", 38, 3.0, "-2 -6 62 30 -120 -24 26 -60 14 -62 30", "2 -10 56 34 -150 -20 26 -60 14 -62 40", "montgolfiere");
            Route("Vole en deltaplane", 170, 2.2, "0 -24 82 10 74 10 4 -6 -4 -10 96 74", "-2 -20 82 10 74 10 8 -10 -8 -8 112 68", "deltaplane");
            Anim pogo = Ajouter("Déplacements", "Rebondit sur un bâton sauteur", 0.62, 1, t =>
            {
                double u = 4 * t * (1 - t);
                double[] p = Mix(L("8 -4 -28 102 -22 94 40 -72 32 -62"), L("0 -8 -14 94 -8 84 10 -14 2 -10"), Lisse(u * 1.4));
                p[I.Air] = 9 + 52 * u;
                return p;
            });
            pogo.Deplace = true; pogo.Vitesse = 100; pogo.Son = "saut"; pogo.Objet = "pogo";
            Route("File en gyropode", 120, 1.4, "8 -8 7 52 22 32 4 -6 -4 -8 19", "4 -6 20 35 40 6 8 -16 0 -18 19", "gyropode");
            Route("Fonce en kart", 260, 0.5, "12 4 8 40 28 6 78 -14 72 -10 13", "16 2 -2 50 23 6 78 -14 72 -10 15", "kart");
            Route("Conduit un petit train à vapeur", 90, 0.9, "4 -6 84 83 -26 96 6 0 -6 0 14", "-2 -2 116 45 -5 67 6 0 -6 0 16", "locomotive");
            Route("Dévale l'allée dans un caddie", 240, 0.7, "-10 -10 150 20 -150 -20 84 -58 76 -52 22", "-4 -16 165 10 -165 -10 80 -54 72 -48 25", "caddie");
            Route("Flotte dans sa bouée canard", 40, 1.6, "-6 -8 70 30 -60 -30 84 4 78 8 6", "-2 -12 40 50 -30 -50 78 8 84 4 9", "bouee");
            Anim pneu = Ajouter("Déplacements", "Roule, coincé dans un pneu", 1.3, 1, t =>
            {
                double[] p = L("0 0 120 40 -120 -40 60 -60 -60 -60");
                p[I.Ge1] = -42; p[I.Ha1] = 62; p[I.Ha2] = -30; p[I.Ge2] = -28;
                p[I.Rot] = 360 * t;
                return Hanche(p, -16 * Math.Sin(tour * t), 58 - 16 * Math.Cos(tour * t));
            });
            pneu.Deplace = true; pneu.Vitesse = tour * 58 / 1.3; pneu.Objet = "pneu";
            Anim cyr = Ajouter("Déplacements", "Avance en roulant dans une roue Cyr", 1.7, 1, t =>
            {
                double[] p = L("0 0 132 10 -132 -10 30 0 -30 0");
                p[I.Rot] = 360 * t;
                return Hanche(p, -16 * Math.Sin(tour * t), 62 - 16 * Math.Cos(tour * t));
            });
            cyr.Deplace = true; cyr.Vitesse = tour * 62 / 1.7; cyr.Objet = "rouecyr";
            Anim berce = Ajouter("Acrobaties", "Roue Cyr : se balance d'un bord à l'autre", 2.6, 3, t =>
            {
                double w = 70 * Math.Sin(tour * t);
                double[] p = L("0 0 132 10 -132 -10 30 0 -30 0");
                p[I.Rot] = w;
                return Hanche(p, w * Math.PI / 180 * 62 - 16 * Math.Sin(w * Math.PI / 180), 62 - 16 * Math.Cos(w * Math.PI / 180));
            });
            berce.Objet = "rouecyr";
            Avec(Pas("Se traîne dans le désert, assoiffé", 12, 22, 0, 0, 32, 0, 15, 1.9, 6), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 16 + 10 * s; p[I.Co1] = 6; p[I.Ep2] = 8 - 10 * s; p[I.Co2] = 6; p[I.Tete] = 14 + 8 * s; }).Objet = "desert";
            Avec(Pas("Marche, un petit nuage de pluie juste au-dessus de lui", 14, 18, 8, 6, 14, 0, 26, 1.4), (t, p) => p[I.Tete] = 24).Objet = "nuagepluie";
            Avec(Pas("Avance, les pieds pris dans la colle", 26, 74, 40, 30, 14, 2, 12, 2.0), (t, p) => p[I.Tete] = 16 + 6 * Math.Sin(2 * tour * t)).Objet = "colle";
            Avec(Pas("Fuit devant un énorme rocher", 44, 78, 0, 0, 16, 8, 230, 0.5), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 152 + 22 * s; p[I.Co1] = 24; p[I.Ep2] = -152 + 22 * s; p[I.Co2] = -24; p[I.Tete] = -14; }).Objet = "rocherderriere";
            Anim nenuphars = Ajouter("Déplacements", "Saute de nénuphar en nénuphar", 0.8, 1, t =>
            {
                double u = 4 * t * (1 - t);
                double[] p = Mix(L("24 -4 -40 20 -50 20 58 -106 48 -100"), L("4 -8 120 20 -110 -20 44 -50 -24 -40"), Lisse(u * 1.5));
                p[I.Air] = 6 + 58 * u;
                return p;
            });
            nenuphars.Deplace = true; nenuphars.Vitesse = 125; nenuphars.Son = "saut"; nenuphars.Objet = "nenuphars";
            Anim touches = Ajouter("Déplacements", "Bondit de touche en touche sur un clavier géant", 0.55, 1, t =>
            {
                double u = 4 * t * (1 - t);
                double[] p = Mix(L("20 -4 -30 20 -40 20 50 -92 42 -86"), L("0 -8 110 30 -100 -30 40 -60 -14 -40"), Lisse(u * 1.5));
                p[I.Air] = 6 + 44 * u;
                return p;
            });
            touches.Deplace = true; touches.Vitesse = 160; touches.Son = "pop"; touches.Objet = "clavier";
            Route("Voyage à dos de dinosaure", 90, 0.8, "0 -4 62 36 52 36 50 -60 44 -56 28", "8 -10 56 40 46 40 50 -60 44 -56 34", "dinosaure");
            Route("Voyage à dos de tortue, sans se presser", 14, 1.8, "8 4 62 112 40 30 64 -54 56 -50 5", "10 12 62 114 40 30 64 -54 56 -50 6", "tortue");
            Anim ballonSauteur = Ajouter("Déplacements", "Rebondit sur un ballon sauteur", 0.6, 1, t =>
            {
                double u = 4 * t * (1 - t);
                double[] p = Mix(L("10 -4 26 0 20 4 72 -84 62 -80"), L("-2 -10 28 0 22 4 64 -70 54 -66"), Lisse(u * 1.4));
                p[I.Air] = 15 + 46 * u;
                return p;
            });
            ballonSauteur.Deplace = true; ballonSauteur.Vitesse = 110; ballonSauteur.Son = "rebond"; ballonSauteur.Objet = "ballonsauteur";
            Avec(Pas("Traîne un boulet au pied", 16, 22, 10, 8, 18, 0, 18, 1.8), (t, p) => p[I.Tete] = 12 + 5 * Math.Sin(tour * t)).Objet = "boulet";
            Route("Surfe sur une souris d'ordinateur", 150, 1.4, "10 -4 70 20 -80 -20 34 -40 -26 -30 17", "-4 -2 100 10 -60 -30 22 -52 -34 -14 17", "sourisordi");
            Avec(PasAvec("Pousse la tondeuse à travers le jardin", "tondeuse", 44, 10, 18, 22, 43, 1.0, 12, -4), (t, p) => { p[I.Ep2] = 38; p[I.Co2] = 14; });
            Avec(PasAvec("Se fraie un chemin à la machette", "machette", 100, 20, 16, 20, 30, 1.4, 8), (t, p) => { p[I.Ep1] = 104 + 54 * Math.Cos(2 * tour * t); p[I.Co1] = 18; p[I.Ep2] = 60; p[I.Co2] = 40; });
            Avec(PasAvec("Porte toutes les courses en un seul voyage", "sacs", 8, 4, 12, 16, 22, 1.1, 8), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 20 + 4 * s; p[I.Co1] = 2; p[I.Ep2] = -12 - 4 * s; p[I.Co2] = 2; p[I.Torse] = 6 + 6 * s; p[I.Tete] = -14; });
            Avec(Pas("Momie : avance en perdant ses bandelettes", 12, 8, 0, 0, 4, 0, 20, 1.5), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 94 + 5 * s; p[I.Co1] = 4; p[I.Ep2] = 84 - 5 * s; p[I.Co2] = 6; p[I.Tete] = 6 + 7 * s; }).Objet = "bandelettes";
            Avec(Pas("Fait le fantôme sous un drap", 14, 18, 0, 0, 4, 3, 40, 1.0), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 112 + 12 * s; p[I.Co1] = -14; p[I.Ep2] = 96 - 12 * s; p[I.Co2] = -14; }).Objet = "drap";
            Anim murets = Cles("Déplacements", "Parkour : passe muret après muret", "0:12 -4 -40 60 60 70 -30 -50 50 -50;150:16 -6 70 60 -30 60 44 -70 -34 -20 6;300:34 -20 64 0 56 0 60 -90 40 -100 26;425:34 -14 14 4 6 6 92 -56 84 -48 44;560:12 -6 -60 -10 -70 -10 74 -34 44 -60 30;700:22 0 30 50 -60 30 40 -30 -20 -50 4;850:12 -4 -40 60 60 70 -30 -50 50 -50", "murets", 260);
            murets.Deplace = true; murets.Tours = 1; murets.Son = "saut";
            Anim lianes = Ajouter("Déplacements", "Se balance de liane en liane", 1.15, 1, t =>
            {
                double w = -36 * Math.Cos(Math.PI * t), u = Math.Sin(Math.PI * t);
                double[] p = L("0 -14 180 0 180 0 46 -70 34 -64");
                p[I.Ep2] = 180 - 120 * u; p[I.Ha1] = 46 - 30 * u; p[I.Ge1] = -70 + 56 * u; p[I.Ha2] = 34 - 44 * u; p[I.Ge2] = -64 + 44 * u;
                p[I.Rot] = -w * Math.Sin(Math.PI * t);      // droit au moment de changer de liane : la boucle ne saute pas
                return Hanche(p, 242 * (0.5 - t) + 206 * Math.Sin(w * Math.PI / 180), 330 - 206 * Math.Cos(w * Math.PI / 180));
            });
            lianes.Deplace = true; lianes.Vitesse = 242 / 1.15; lianes.Son = "swish"; lianes.Objet = "liane";
            Route("Glisse le long d'un arc-en-ciel", 190, 1.2, "-10 -6 90 10 -70 -20 30 -40 10 -26 92", "-16 -2 70 20 -90 -10 36 -50 16 -34 100", "arcenciel");
            Route("Chevauche une étoile filante", 320, 0.8, "16 -10 60 20 50 26 60 -80 50 -76 90", "22 -14 56 20 46 26 60 -80 50 -76 104", "etoilefilante");
            Avec(PasAvec("Suit des empreintes à la loupe", "loupe", 44, 10, 12, 16, 28, 2.0, 46, -8), (t, p) => { p[I.Ep2] = -35; p[I.Co2] = 105; });
            Avec(Pas("Un petit fantôme le suit partout", 16, 22, 12, 10, 0, 0, 34, 1.2), (t, p) => p[I.Tete] = -4 + 4 * Math.Sin(tour * t)).Objet = "fantomesuiveur";
            Route("Voyage debout sur un aspirateur robot", 36, 1.8, "-2 -6 54 108 48 116 6 0 -6 0 12", "2 -8 54 108 48 116 6 0 -6 0 12", "robotmenage");
            Avec(Pas("Traverse un pont de singe qui tangue", 14, 20, 0, 0, 6, 0, 40, 1.0), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 78 + 12 * s; p[I.Co1] = 10; p[I.Ep2] = -78 + 12 * s; p[I.Co2] = -10; p[I.Torse] = 4 + 8 * s; p[I.Tete] = 10; p[I.Air] += 2; }).Objet = "pontdebois";
            PasAvec("Se promène avec son perroquet sur le poing", "perroquet", 46, 44, 18, 22, 36, 1.2, 0, -4);
            Anim lune = Ajouter("Déplacements", "Grands bonds lents en scaphandre", 1.8, 1, t =>
            {
                double u = 4 * t * (1 - t), s = Math.Sin(tour * t);
                double[] p = Mix(L("18 -6 30 40 -20 40 34 -62 20 -54"), L("2 -8 80 30 -70 -30 40 -50 -20 -40"), Lisse(u * 1.3));
                p[I.Air] = 44 * u; p[I.Tete] += 4 * s;
                return p;
            });
            lune.Deplace = true; lune.Vitesse = 62; lune.Objet = "scaphandre";
            Route("Flotte dans l'espace au bout de son câble", 16, 4.0, "10 -10 100 20 -70 -30 30 -50 -20 -30 90 -14", "-6 0 130 10 -100 -20 10 -30 20 -60 116 16", "cableespace");
            Avec(Pas("Traverse le fil, une ombrelle à la main", 14, 18, 0, 0, 0, 0, 28, 1.5), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 128 + 5 * s; p[I.Co1] = 30; p[I.Ep2] = -88 + 14 * s; p[I.Co2] = -8; p[I.Torse] = 6 * s; p[I.Tete] = -4 * s; p[I.Air] += 34; }).Objet = "filombrelle";

            // --- métiers
            Bruite(Cles("Quotidien", "Juge : trois coups de maillet, silence !", "0:" + S + ";300:2 -6 128 41 -35 105 6 0 -6 0;420:6 4 39 54 -35 105 6 0 -6 0;620:0 -6 137 27 -35 105 6 0 -6 0;740:6 4 39 54 -35 105 6 0 -6 0;940:-2 -8 150 6 -35 105 6 0 -6 0;1060:10 6 33 59 -35 105 6 0 -6 0;1500:10 6 33 59 -35 105 6 0 -6 0;1900:4 -6 96 4 -35 105 6 0 -6 0;2600:4 -6 96 4 -35 105 6 0 -6 0;3000:" + S, "maillet"), "coup@0.14 coup@0.247 coup@0.353");
            Cles("Quotidien", "Maître d'école : écrit la leçon à la craie", "0:" + S + ";360:4 -14 138 24 -35 105 6 0 -6 0 0 0 21;750:4 -14 145 19 -35 105 20 -10 -16 -12 0 0 53;1150:4 -14 142 22 -35 105 12 0 -12 0 0 0 83;1512:6 -8 67 93 -35 105 6 0 -6 0 0 0 14;1900:6 -8 73 82 -35 105 20 -10 -16 -12 0 0 42;2304:6 -8 69 85 -35 105 6 0 -6 0 0 0 73;2750:0 -4 94 6 -35 105 6 0 -6 0;3200:0 -8 98 4 -35 105 6 0 -6 0;3600:" + S, "tableaunoir");
            Bruit(Cles("Quotidien", "Lève le doigt, il connaît la réponse", "0:18 4 60 6 22 67 70 -70 64 -66 0 0 -4;600:20 8 51 22 18 74 70 -70 64 -66 0 0 -4;900:0 -10 172 4 60 6 70 -70 64 -66 0 0 -4;1150:-2 -16 176 0 60 6 76 -76 70 -72 3 0 -4;1400:0 -10 168 8 60 6 70 -70 64 -66 0 0 -4;1650:-2 -16 176 0 60 6 76 -76 70 -72 3 0 -4;1900:0 -10 168 8 60 6 70 -70 64 -66 0 0 -4;2200:4 -14 178 0 56 6 76 -76 70 -72 4 0 -4;2700:0 -8 172 4 60 6 70 -70 64 -66 0 0 -4;3100:18 4 60 6 22 67 70 -70 64 -66 0 0 -4", "pupitre"), "pop", 0.3);
            Cles("Quotidien", "S'endort en classe, la joue sur le pupitre", "0:18 4 60 6 22 67 70 -70 64 -66 0 0 -4;700:14 -6 41 80 32 51 70 -70 64 -66 0 0 -4;1300:22 20 32 102 21 72 70 -70 64 -66 0 0 -4;1500:12 -2 44 73 37 42 70 -70 64 -66 0 0 -4;2300:40 30 43 57 24 86 70 -70 64 -66 0 0 -4;2800:50 20 39 78 19 110 70 -70 64 -66 0 0 -4;3600:48 22 40 73 19 106 70 -70 64 -66 0 0 -4;4400:50 20 39 78 19 110 70 -70 64 -66 0 0 -4;4620:-12 -8 120 20 -110 -20 80 -60 70 -56 6 0 -8;5300:18 4 60 6 22 67 70 -70 64 -66 0 0 -4", "pupitresieste");
            Bruit(Cles("Quotidien", "Archéologue : dégage un os au pinceau", "0:" + S + ";450:50 4 -6 67 -18 38 80 -90 -10 -90;650:50 2 41 6 -18 38 80 -90 -10 -90;850:50 4 0 62 -18 38 80 -90 -10 -90;1050:50 2 43 6 -18 38 80 -90 -10 -90;1250:50 4 0 62 -18 38 80 -90 -10 -90;1450:50 2 43 6 -18 38 80 -90 -10 -90;1650:50 4 0 62 -18 38 80 -90 -10 -90;1850:50 2 43 6 -18 38 80 -90 -10 -90;2100:52 6 12 45 -8 50 80 -90 -10 -90;2500:54 8 34 6 24 6 80 -90 -10 -90;2880:20 -4 30 83 6 77 80 -90 -10 -90;3200:-6 -14 168 8 -150 -10 80 -90 -10 -90;3600:-6 -14 174 4 -150 -10 80 -90 -10 -90;4000:" + S, "osancien"), "tada", 0.78);
            Bruite(Cles("Quotidien", "Sculpte sa propre statue", "0:" + S + ";250:0 -4 128 49 -35 105 14 -15 -14 -10;450:10 0 48 67 -35 105 14 -15 -14 -10;700:0 -4 128 49 -35 105 14 -15 -14 -10;900:10 0 54 68 -35 105 14 -15 -14 -10;1150:14 0 65 135 -35 105 14 -15 -14 -10;1350:24 4 32 47 -35 105 14 -15 -14 -10;1600:14 0 72 130 -35 105 14 -15 -14 -10;1800:22 4 35 53 -35 105 14 -15 -14 -10;2050:0 -8 148 21 -35 105 14 -15 -14 -10;2300:8 -4 69 59 -35 105 14 -15 -14 -10;2750:-6 -6 60 60 -35 105 6 0 -6 0 0 0 -16;3200:0 -6 90 90 -90 -90 6 0 -6 0 0 0 -16;3800:0 -6 90 96 -90 -96 6 0 -6 0 0 0 -16;4400:" + S, "statuepierre"), "coup@0.1 coup@0.205 coup@0.307 coup@0.41 coup@0.52 tada@0.64");
            Osc("Quotidien", "Forgeron : bat le fer rouge", "0 -4 129 41 16 45 14 -15 -14 -10", "14 8 55 6 -8 75 14 -15 -14 -10", 0.8, 8, "forge").Son = "coup";
            Cles("Quotidien", "Présente la météo", "0:" + S + ";400:0 -8 120 6 -35 105 6 0 -6 0;900:2 -10 123 6 -35 105 6 0 -6 0;1250:6 -4 92 60 -35 105 16 -6 -12 -8 0 0 36;1700:6 -4 83 57 -35 105 6 0 -6 0 0 0 36;2000:8 -2 74 73 -35 105 6 0 -6 0 0 0 36;2400:0 -8 60 70 -60 -70 6 0 -6 0;2900:0 -8 62 74 -62 -74 6 0 -6 0;3300:" + S, "cartemeteo");
            Anim couteau = Ajouter("Quotidien", "Coupe des légumes à toute vitesse", 2.6, 2, t => Mix(L("12 12 34 91 44 43 6 0 -6 0"), L("12 12 22 70 44 43 6 0 -6 0"), (1 - Math.Cos(13 * tour * t)) / 2));
            couteau.Objet = "legumes"; couteau.Son = "coup";

            // --- à la maison
            Bruite(Cles("Quotidien", "Sort un plat brûlant du four", "0:" + S + ";420:30 0 45 6 -35 105 14 -15 -14 -10;714:40 -4 7 37 -35 105 14 -15 -14 -10;860:50 -4 37 6 26 6 14 -15 -14 -10;1200:10 -6 41 48 14 82 14 -15 -14 -10;1500:4 -8 41 53 14 86 14 -15 -14 -10;1650:0 -14 72 51 40 29 14 -15 -14 -10 0 0 -4;1800:2 -10 17 69 49 105 14 -15 -14 -10 0 0 4;1950:0 -14 72 51 40 29 14 -15 -14 -10 0 0 -4;2100:2 -10 17 69 49 105 14 -15 -14 -10 0 0 4;2250:0 -14 72 51 40 29 14 -15 -14 -10 0 0 -4;2400:2 -10 11 77 47 112 14 -15 -14 -10 0 0 6;2650:0 -14 62 74 15 72 14 -15 -14 -10 0 0 2;3108:26 4 53 54 33 83 14 -15 -14 -10;3300:4 4 64 127 69 137 6 0 -6 0;3700:6 6 73 126 80 134 6 0 -6 0;4200:" + S, "fourbrulant"), "pop@0.2 aie@0.36 coup@0.74");
            Bruite(Cles("Quotidien", "Grille-pain : une tartine dans la main, l'autre au vol avec les dents", "0:" + S + ";450:12 6 5 73 -35 105 6 0 -6 0;900:18 10 11 69 -35 105 6 0 -6 0;1088:-12 -10 130 20 -130 -20 10 -14 -14 -10 8;1400:-6 -18 150 10 -140 -10 6 0 -6 0;1856:0 -18 140 6 -35 105 6 0 -6 0;2176:-10 -18 130 6 -35 105 6 0 -6 0;2700:2 -4 89 80 -35 105 6 0 -6 0;3200:" + S, "grillepain"), "lance@0.34 lance@0.44 attrape@0.58 pop@0.68");
            Bruite(Cles("Quotidien", "Ketchup : rien, rien… puis tout d'un coup", "0:" + S + ";350:14 4 81 41 -35 105 6 0 -6 0;550:12 2 116 6 -35 105 6 0 -6 0;700:16 6 80 38 -35 105 6 0 -6 0;850:12 2 116 6 -35 105 6 0 -6 0;1000:16 6 80 38 -35 105 6 0 -6 0;1400:10 18 87 60 -35 105 6 0 -6 0;1750:10 18 87 60 -35 105 6 0 -6 0;2000:14 4 87 37 104 69 6 0 -6 0;2150:16 6 80 38 118 6 6 0 -6 0;2300:14 4 87 37 104 69 6 0 -6 0;2450:16 6 80 38 118 6 6 0 -6 0;2560:12 2 95 32 122 58 6 0 -6 0;2680:18 8 80 32 114 10 6 0 -6 0;2800:-16 -10 60 40 -60 -40 10 -14 -14 -10;3200:-2 14 50 60 -50 -60 6 0 -6 0;3500:-2 14 50 60 -50 -60 6 0 -6 0;3800:" + S, "ketchup"), "coup@0.57 coup@0.65 glisse@0.71");
            Bruite(Cles("Quotidien", "Secoue une canette avant de l'ouvrir : mauvaise idée", "0:" + S + ";250:2 -4 73 73 -35 105 6 0 -6 0;380:4 -2 26 68 -35 105 6 0 -6 0;510:2 -4 73 73 -35 105 6 0 -6 0;640:4 -2 26 68 -35 105 6 0 -6 0;770:2 -4 73 73 -35 105 6 0 -6 0;900:4 -2 26 68 -35 105 6 0 -6 0;1160:4 6 31 94 -35 105 6 0 -6 0;1360:4 8 31 94 61 85 6 0 -6 0;1500:-14 -14 83 6 -120 -20 10 -14 -14 -10;1750:-12 -18 80 6 -130 -20 10 -14 -14 -10;2000:-14 -14 83 6 -120 -20 10 -14 -14 -10;2250:-12 -18 80 6 -130 -20 10 -14 -14 -10;2700:0 10 19 91 -30 -10 6 0 -6 0;2950:4 18 10 8 -12 -8 6 0 -6 0;3400:" + S, "canettefolle"), "pop@0.4 swish@0.44");
            Bruite(Cles("Quotidien", "Range un livre, toute l'étagère s'écroule", "0:" + S + ";400:2 -14 137 6 -35 105 4 0 -4 0 7 0 20;648:2 -14 137 6 -35 105 4 0 -4 0 7 0 20;1000:0 -8 -35 105 -45 112 6 0 -6 0 0 0 4;1650:0 -8 -35 105 -45 112 6 0 -6 0 0 0 4;1830:-6 -22 60 40 -60 -40 6 0 -6 0 0 0 2;2016:12 20 150 128 -150 -128 62 -112 52 -104;2600:10 26 150 128 -150 -128 62 -112 52 -104;3000:2 -6 60 70 -60 -70 6 0 -6 0;3300:2 -6 60 70 -60 -70 6 0 -6 0;3600:" + S, "etageretombe"), "coup@0.5 coup@0.57 coup@0.6");
            Bruite(Cles("Quotidien", "Accroche un cadre : jamais droit", "0:" + S + ";500:-4 4 -35 105 -45 112 6 0 -6 0 0 0 -12;920:6 -10 78 72 -35 105 6 0 -6 0 0 0 10;1288:6 -10 107 45 -35 105 6 0 -6 0 0 0 10;1700:-4 8 65 129 -35 105 6 0 -6 0 0 0 -14;2116:6 -10 107 45 -35 105 6 0 -6 0 0 0 10;2484:6 -10 81 70 -35 105 6 0 -6 0 0 0 10;2850:-6 10 66 131 -35 105 6 0 -6 0 0 0 -14;3220:6 -10 81 70 -35 105 6 0 -6 0 0 0 10;3496:6 -10 92 59 -35 105 6 0 -6 0 0 0 10;3800:-4 -8 -35 105 -45 112 6 0 -6 0 0 0 -12;3980:-10 -4 70 50 -70 -50 6 0 -6 0 0 0 -12;4250:6 24 95 113 -35 105 6 0 -6 0 0 0 -8;4700:" + S, "cadretravers"), "pop@0.2 pop@0.46 pop@0.7 coup@0.9");
            Bruite(Cles("Quotidien", "Fait signe au bus, qui passe sans s'arrêter", "0:" + S + ";500:0 -6 -35 105 -45 112 6 0 -6 0;1000:2 -8 150 20 -35 105 6 0 -6 0;1200:2 -8 165 -10 -35 105 6 0 -6 0;1400:2 -8 150 20 -35 105 6 0 -6 0;1600:2 -8 165 -10 -35 105 6 0 -6 0;1900:-8 -8 130 20 -60 -30 6 0 -6 0;2350:-6 -4 60 60 -50 -60 6 0 -6 0;2600:20 10 85 166 -35 105 6 0 -6 0;2750:28 14 91 172 -35 105 6 0 -6 0;2900:20 10 85 166 -35 105 6 0 -6 0;3050:28 14 91 172 -35 105 6 0 -6 0;3400:4 -10 168 10 -30 10 14 -12 -10 -8;3550:4 -10 150 30 -30 10 14 -12 -10 -8;3700:4 -10 168 10 -30 10 14 -12 -10 -8;4200:" + S, "busquifile"), "swish@0.45");
            Bruite(Cles("Quotidien", "Fait taire son réveil d'un coup de pantoufle", "0:" + Dos + ";560:" + Dos + ";680:10 -10 40 20 60 30 20 -20 16 -20 0 -50;950:10 8 150 128 -150 -128 90 0 84 0;1150:14 10 150 128 -150 -128 90 0 84 0;1300:-14 0 -25 -6 -45 112 90 0 84 0;1500:-18 -4 -170 -20 60 10 90 0 84 0;1764:22 0 84 0 -30 10 90 0 84 0;2000:22 0 70 0 -30 10 90 0 84 0;2300:0 -6 60 110 50 120 90 0 84 0;2700:-20 0 -40 10 -50 10 90 0 84 0;3100:" + Dos + ";3600:" + Dos, "reveilpantoufle"), "note@0.17 note@0.22 note@0.27 note@0.32 lance@0.48 coup@0.55");
            Osc("Quotidien", "Suit un match de tennis des yeux", "5 16 -35 105 -45 112 6 0 -6 0", "-6 -18 -35 105 -45 112 6 0 -6 0", 2.2, 4, "balletennis");
            Cles("Quotidien", "Se mesure contre le mur, sur la pointe des pieds", "0:" + S + ";450:0 0 10 4 -10 4 2 0 -2 0;900:0 0 135 74 -10 4 2 0 -2 0;1300:0 -4 125 92 -10 4 0 0 0 0 10;1900:0 -4 125 92 -10 4 0 0 0 0 10;2250:0 -14 165 10 -165 -10 10 -14 -10 -14 16;2600:" + Cr + ";2900:2 -10 165 10 -165 -10 6 0 -6 0;3400:" + S, "toise");
            Bruite(Cles("Quotidien", "Gonfle une bulle énorme, elle lui éclate au visage", "0:" + S + ";300:0 6 -35 105 -45 112 6 0 -6 0;900:-4 -2 -35 105 -45 112 6 0 -6 0;1700:-10 -4 -60 50 -70 50 6 0 -6 0;2180:-14 -2 -70 40 -80 40 6 0 -6 0;2260:-18 -20 110 20 -120 -20 10 -14 -14 -10;2500:4 14 60 60 -60 -60 6 0 -6 0;2800:4 10 80 122 -30 10 6 0 -6 0;3100:" + S, "bullegum"), "pop@0.74");
            Bruite(Cles("Quotidien", "Lâche un ballon mal noué et s'envole avec", "0:" + S + ";250:4 -4 69 112 63 116 6 0 -6 0;700:-4 -8 71 95 65 98 6 0 -6 0;1100:-8 -12 86 61 80 66 6 0 -6 0;1224:-6 -10 102 6 81 46 6 0 -6 0;1480:0 -10 110 0 -40 -20 20 -40 -10 -30 66 46 54;1760:0 -10 110 0 -40 -20 10 -30 20 -50 130 -20 16;2040:0 -10 110 0 -40 -20 20 -40 -10 -30 80 -60 -56;2340:0 -10 110 0 -40 -20 10 -30 20 -50 140 30 6;2640:0 -10 120 0 -60 -20 20 -40 -10 -30 60 80 20;2860:" + Ventre + ";3200:" + Ventre + ";3500:" + Cr + ";3800:" + S, "ballonfou"), "lance@0.33 swish@0.42 atterrit@0.75");
        }


        // Espace, pirates et contes ; jeux vidéo et ordinateur ; dehors.
        static void VingtCinquiemeContes()
        {
            const double tour = 2 * Math.PI;
            Bruite(Cles("Quotidien", "Enlevé par une soucoupe volante… qui le repose", "0:" + S + ";600:-8 -20 40 40 -40 -40 6 0 -6 0;960:-8 -24 50 40 -50 -40 6 0 -6 0;1250:-4 -20 70 30 -70 -30 6 0 -6 0;1700:0 -14 90 20 -90 -20 10 -20 -6 -16 20 6;2300:0 -10 110 10 -110 -10 16 -24 -12 -20 70 12;2900:0 -10 124 10 -124 -10 20 -30 -16 -26 108 -14;3500:0 -10 112 14 -112 -14 14 -24 -16 -30 116 14;4100:0 -6 100 10 -100 -10 14 -24 -10 -20 70 -8;4650:0 0 70 20 -70 -20 10 -20 -6 -16 14;4900:" + Cr + ";5200:-6 -20 50 60 -50 -60 6 0 -6 0;5600:-4 -20 50 64 -50 -64 6 0 -6 0;6000:" + S, "soucoupe"), "energie@0.17 energie@0.5 atterrit@0.81");
            Bruite(Cles("Quotidien", "Plante son drapeau sur la Lune", "0:" + S + ";400:6 -4 33 101 -35 105 62 -112 52 -104;800:0 -8 52 41 -35 105 20 -30 -10 -20 30;1180:10 -4 72 64 -35 105 62 -112 52 -104 0 0 4;1512:16 4 46 23 28 91 14 -15 -14 -10 0 0 4;1850:16 4 52 6 25 88 14 -15 -14 -10 0 0 4;2300:-2 -8 119 64 -10 12 6 0 -6 0;3300:-2 -8 119 64 -10 12 6 0 -6 0;3700:0 -4 60 20 -20 10 6 0 -6 0;4200:" + S, "drapeaulune"), "atterrit@0.28 coup@0.36 tada@0.56");
            Osc("Quotidien", "Tient la barre dans la tempête", "14 -6 89 66 -9 88 18 -22 -24 -8 0 4", "10 -10 46 117 38 6 8 -10 -14 -18 0 0", 2.4, 4, "barrenavire").Son = "glisse";
            Cles("Quotidien", "Son perroquet répète tout ce qu'il dit", "0:" + S + ";350:0 -4 49 62 -10 12 6 0 -6 0;700:2 -2 46 70 40 90 6 0 -6 0;900:2 -2 45 70 50 70 6 0 -6 0;1100:2 -2 46 70 40 90 6 0 -6 0;1500:-2 8 57 47 -45 112 6 0 -6 0;2100:-2 8 58 48 -45 112 6 0 -6 0;2350:4 -4 41 76 50 90 6 0 -6 0;2550:4 -4 42 77 60 60 6 0 -6 0;2750:4 -4 41 76 50 90 6 0 -6 0;3200:-4 12 63 36 -45 112 6 0 -6 0;3900:-4 12 64 38 -45 112 6 0 -6 0;4400:" + S, "perroquet");
            Bruite(Cles("Quotidien", "Déterre un coffre au trésor", "0:34 4 8 62 -42 168 40 -60 -10 -40;220:45 8 30 6 -57 148 50 -80 -10 -50;450:2 -6 72 6 -12 112 14 -15 -14 -10;693:34 4 8 62 -42 168 40 -60 -10 -40;910:45 8 30 6 -57 148 50 -80 -10 -50;1140:2 -6 72 6 -12 112 14 -15 -14 -10;1386:34 4 8 62 -42 168 40 -60 -10 -40;1600:45 8 30 6 -57 148 50 -80 -10 -50;1830:2 -6 72 6 -12 112 14 -15 -14 -10;2080:40 6 7 59 -64 165 40 -60 -10 -40;2280:45 8 -1 75 -58 173 50 -80 -10 -50;2480:-12 -6 60 50 -70 -30 10 -14 -14 -10;2850:4 14 60 70 50 80 6 0 -6 0;3330:40 6 30 27 -8 80 40 -60 -10 -40;3600:20 4 62 6 19 68 14 -15 -14 -10;3850:-8 -14 165 10 -165 -10 10 -20 -14 -20 22;4150:" + Cr + ";4400:-8 -14 165 10 -165 -10 10 -20 -14 -20 18;4700:" + Cr + ";5200:" + S, "coffretresor"), "coup@0.04 coup@0.175 coup@0.31 tada@0.66");
            Bruite(Cles("Quotidien", "Arrache l'épée du rocher", "0:" + S + ";400:12 2 44 50 45 36 14 -15 -14 -10 0 0 10;650:4 -4 72 6 67 6 20 -26 -20 -10 0 0 8;1000:-2 -10 74 6 69 6 26 -36 -24 -10 0 0 10;1300:12 2 44 50 45 36 14 -15 -14 -10 0 0 10;1600:-4 8 -35 105 -45 112 6 0 -6 0 0 0 -4;1900:14 2 34 72 31 64 74 -62 -14 -8 0 0 12;2250:-4 -10 61 32 56 30 80 -50 -20 -8 0 0 18;2600:6 -2 44 54 43 43 74 -62 -16 -8 0 0 14;2950:-8 -12 74 18 66 23 82 -46 -24 -8 0 0 20;3150:-24 -14 120 20 100 20 40 -30 -30 -20 6 -10;3450:-6 -14 168 4 -40 -10 14 -15 -14 -10;4400:-4 -14 174 2 -35 105 14 -15 -14 -10;5000:" + S, "epeerocher"), "coup@0.13 coup@0.38 tada@0.63");
            Avec(Bruite(Cles("Quotidien", "Remue son chaudron… qui déborde", "0:" + S + ";350:12 8 78 47 -35 105 6 0 -6 0;3000:14 10 75 56 -35 105 6 0 -6 0;3250:-10 -10 110 30 -110 -30 10 -14 -14 -10 0 0 -8;3700:-12 -8 90 40 -100 -30 10 -14 -14 -10 0 0 -16;4100:2 10 150 128 -150 -128 6 0 -6 0 0 0 -10;4500:2 14 150 128 -150 -128 6 0 -6 0 0 0 -6;5000:" + S, "chaudron"), "glisse@0.66 aie@0.7"), (t, p) => { if (t > 0.08 && t < 0.6) { p[I.Ep1] += 12 * Math.Cos(12 * tour * t); p[I.Co1] += 12 * Math.Sin(12 * tour * t); } });
            Fixe("Quotidien", "Trône, le menton dans la main", "6 6 80 114 -35 127 66 -64 60 -62 4 0 -4", 3, "trone");
            Bruite(Cles("Quotidien", "Un bébé dragon lui éternue dessus", "0:" + S + ";450:36 4 25 44 -35 105 14 -15 -14 -10;700:38 4 24 60 -35 105 14 -15 -14 -10;900:36 4 25 44 -35 105 14 -15 -14 -10;1150:30 0 19 64 -35 105 14 -15 -14 -10;1500:2 -6 60 70 -35 105 14 -15 -14 -10 0 0 -4;1780:-4 -6 60 60 50 70 14 -15 -14 -10 0 0 -8;1900:-18 -4 100 60 90 70 12 -14 -20 -14 0 0 -10;2350:-14 -2 100 60 90 70 12 -14 -20 -14 0 0 -12;2700:0 6 10 4 -10 4 6 0 -6 0 0 0 -8;3400:0 8 10 4 -10 4 6 0 -6 0 0 0 -4;3600:16 10 44 160 -35 105 6 0 -6 0;3800:8 8 43 150 -35 105 6 0 -6 0;4000:16 10 44 160 -35 105 6 0 -6 0;4500:" + S, "dragonneau"), "energie@0.43");
            Bruite(Cles("Quotidien", "Un coup de baguette, et pouf : un gâteau à trois étages", "0:" + S + ";300:0 -6 84 81 -35 105 6 0 -6 0;500:2 -4 77 55 -35 105 6 0 -6 0;680:2 -4 31 86 -35 105 6 0 -6 0;860:0 -6 65 101 -35 105 6 0 -6 0;1040:2 -4 80 48 -35 105 6 0 -6 0;1220:2 -4 31 86 -35 105 6 0 -6 0;1450:-6 -12 150 24 -35 105 6 0 -6 0;1700:14 2 84 0 -35 105 14 -15 -14 -10;2150:12 0 88 0 -35 105 14 -15 -14 -10;2500:-4 -12 160 14 -160 -14 6 0 -6 0;2900:-4 -12 160 14 -160 -14 6 0 -6 0;3400:" + S, "baguettemagique"), "swish@0.2 energie@0.5 tada@0.58");
            Osc("Danses", "Danse des citrouilles", "-6 8 120 40 -60 -40 8 -10 34 -60 8", "6 -8 60 40 -120 -40 -34 -20 -8 -10 0", 0.7, 10, "citrouilletete");
            Cles("Quotidien", "Une citrouille coincée sur la tête, tire pour l'enlever", "0:" + S + ";400:0 0 84 111 -201 116 6 0 -6 0;800:6 10 118 79 -185 55 62 -112 52 -104;1100:-4 -14 63 124 -183 134 6 0 -6 0 8;1400:6 10 118 79 -185 55 62 -112 52 -104;1700:-4 -14 63 124 -183 134 6 0 -6 0 8;2100:-14 -20 96 95 -191 114 40 -30 -30 -40;2500:0 14 -10 12 -45 112 6 0 -6 0;3200:0 14 -10 12 -45 112 6 0 -6 0;3600:" + S, "citrouilletete");
            Avec(Bruite(Cles("Quotidien", "Allume un feu en frottant un bâton", "0:" + S + ";400:50 4 45 68 35 73 80 -90 -10 -90;2900:52 6 37 65 29 67 80 -90 -10 -90;3150:-6 -8 120 30 -120 -30 80 -90 -10 -90;3500:-8 -14 168 10 -168 -10 80 -90 -10 -90;3900:14 -4 62 6 40 39 80 -90 -10 -90;4600:12 -2 65 6 45 36 80 -90 -10 -90;5000:" + S, "feubois"), "energie@0.64"), (t, p) => { if (t > 0.1 && t < 0.56) { double w = Math.Sin(34 * tour * t); p[I.Ep1] += 5 * w; p[I.Ep2] -= 5 * w; } });
            Bruite(Cles("Quotidien", "Peint un bison sur la paroi… et il s'en va", "0:" + S + ";416:4 -4 74 53 -35 105 6 0 -6 0 0 0 14;830:0 -10 134 6 -35 105 6 0 -6 0 0 0 40;1248:0 -12 154 6 -35 105 14 -8 -14 -8 0 0 74;1820:4 -4 74 53 -35 105 6 0 -6 0 0 0 98;2236:20 2 25 59 -35 105 14 -15 -14 -10 0 0 88;2756:14 0 38 78 -35 105 6 0 -6 0 0 0 56;3328:12 0 47 75 -35 105 6 0 -6 0 0 0 26;3700:-4 2 -35 105 -45 112 6 0 -6 0;3950:-4 2 -35 105 -45 112 6 0 -6 0;4150:-14 -10 110 40 -110 -40 10 -14 -14 -10;4600:16 -4 94 4 -60 -30 14 -15 -14 -10;5000:4 10 30 20 -30 -20 6 0 -6 0;5400:" + S, "grotte"), "aie@0.76 glisse@0.8");

            // --- jeux vidéo, ordinateur
            const string frappe = "0 -12 178 0 -40 -20 10 -20 -20 -40 46";
            Bruite(Cles("Quotidien", "Saute sous un bloc à pièces", "0:" + S + ";200:" + Cr + ";432:" + frappe + ";680:" + Cr + ";860:" + S + ";1000:" + Cr + ";1232:" + frappe + ";1480:" + Cr + ";1660:" + S + ";1800:" + Cr + ";2032:" + frappe + ";2280:" + Cr + ";2500:-4 -14 160 14 -160 -14 6 0 -6 0;2900:-4 -14 164 14 -164 -14 6 0 -6 0;3200:" + S, "blocpieces"), "pop@0.135 pop@0.385 tada@0.635");
            Bruite(Cles("Quotidien", "Monte de niveau", "0:" + S + ";250:-4 0 -35 105 60 110 14 -15 -14 -10;450:12 2 92 0 40 110 14 -15 -14 -10;680:-4 0 40 110 -35 105 14 -15 -14 -10;900:12 2 40 110 92 0 14 -15 -14 -10;1120:-4 0 -35 105 60 110 14 -15 -14 -10;1350:14 2 94 0 40 110 20 -20 -20 -8;1620:" + Cr + ";1850:0 -14 120 10 -120 -10 10 -10 -10 -10 34;2150:-4 -16 150 10 -150 -10 14 -10 -14 -10 50;2500:-4 -16 160 10 -160 -10 14 -10 -14 -10 46;2850:" + Cr + ";3100:0 -8 -35 105 -45 112 6 0 -6 0;3500:0 -8 -35 105 -45 112 6 0 -6 0;3800:" + S, "niveau"), "coup@0.12 coup@0.24 coup@0.35 tada@0.48");
            const string joue1 = "6 -14 30 6 24 6 84 -60 60 -90", joue2 = "16 -16 15 35 7 36 84 -60 60 -90";
            Bruite(Cles("Quotidien", "Vient à bout du boss final, la manette en main", "0:" + joue1 + ";300:" + joue2 + ";600:" + joue1 + " 0 -8;900:" + joue2 + " 0 8;1200:" + joue1 + ";1500:" + joue2 + " 0 6;1750:" + joue1 + " 0 -6;2000:" + joue2 + " 0 10;2350:" + joue2 + ";2600:" + Cr + ";2850:-6 -14 165 10 -165 -10 10 -20 -14 -20 34;3150:" + Cr + ";3350:-6 -14 165 10 -165 -10 10 -20 -14 -20 26;3650:" + Cr + ";3900:10 10 -5 94 -16 97 6 0 -6 0;4200:" + S, "bossgagne"), "tada@0.57");
            Bruite(Cles("Quotidien", "Perd contre le boss final, si près du but", "0:" + joue1 + ";300:" + joue2 + ";600:" + joue1 + " 0 -8;900:" + joue2 + " 0 8;1200:" + joue1 + ";1500:" + joue2 + " 0 6;1750:" + joue1 + " 0 -6;2000:" + joue2 + " 0 10;2350:" + joue2 + ";2560:-10 -10 150 128 -150 -128 90 0 84 0;2900:24 20 150 128 -150 -128 90 0 84 0;3300:-20 -4 150 128 -150 -128 90 0 84 0;3600:" + Dos + ";4300:" + Dos + ";4700:" + Cr + ";5000:" + S, "bossperdu"), "aie@0.5 coup@0.53");
            Bruite(Cles("Quotidien", "Batterie à plat, il se recharge", "0:" + S + ";400:0 -4 60 60 -40 20 6 0 -6 0;800:10 10 30 20 -20 10 6 0 -6 0;1250:26 20 24 4 16 4 10 -20 -8 -20;1700:50 30 50 2 44 2 30 -50 10 -44;2900:52 34 52 2 46 2 30 -50 10 -44;3200:36 10 40 4 30 4 20 -36 4 -30;3500:20 0 26 10 10 10 12 -20 0 -18;3900:0 -8 50 100 50 -100 6 0 -6 0;4350:-4 -14 90 90 -90 -90 6 0 -6 0;4650:" + Cr + ";4850:-6 -14 165 10 -165 -10 10 -20 -14 -20 34;5150:" + Cr + ";5500:" + S, "batterieplate"), "pop@0.1 pop@0.2 pop@0.32 energie@0.56 tada@0.86");
            Avec(Bruite(Cles("Quotidien", "Pousse la barre de chargement jusqu'à 100 %", "0:" + S + ";300:0 -4 20 40 -20 30 24 -16 -24 -16 6 0 -30;600:6 -4 40 40 30 40 -20 -20 20 -30 10 0 -60;854:44 -14 10 65 29 6 40 -60 -24 -10 12 0 -70;2280:44 -14 10 65 29 6 40 -60 -24 -10 12 0 0;3782:44 -14 13 61 30 6 40 -60 -24 -10 12 0 70;4000:50 -20 15 68 34 6 50 -80 -34 -10 12 0 66;4300:44 -14 13 61 30 6 40 -60 -24 -10 12 0 70;4560:0 8 39 135 -35 105 6 0 -6 0 12 0 68;4800:-16 -4 -35 105 -45 112 -30 -50 6 -10 12 -6 62;5040:-22 6 60 20 -70 -20 92 -4 -8 -14 12 -10 68;5250:-4 -14 160 14 -160 -14 6 0 -6 0 12 0 56;5600:-4 -14 164 14 -164 -14 6 0 -6 0 8 0 30;6100:" + S, "chargement"), "aie@0.66 coup@0.83 tada@0.86"), (t, p) => { if (t > 0.14 && t < 0.61) { double s = Math.Sin(9 * tour * t); p[I.Ha1] = 18 + 30 * s; p[I.Ge1] = -34 - 24 * Math.Max(0, Math.Cos(9 * tour * t)); p[I.Ha2] = 18 - 30 * s; p[I.Ge2] = -34 - 24 * Math.Max(0, -Math.Cos(9 * tour * t)); } });
            Cles("Quotidien", "Efface un gribouillis avec une gomme géante", "0:" + S + ";300:0 -8 108 15 -35 105 6 0 -6 0;588:0 -8 115 6 -35 105 6 0 -6 0 0 0 12;900:10 0 31 70 -35 105 14 -15 -14 -10 0 0 18;1200:0 -10 117 10 -35 105 6 0 -6 0 0 0 28;1500:10 0 28 75 -35 105 14 -15 -14 -10 0 0 34;1800:0 -10 117 10 -35 105 6 0 -6 0 0 0 43;2100:10 0 28 75 -35 105 14 -15 -14 -10 0 0 48;2400:0 -10 117 10 -35 105 6 0 -6 0 0 0 57;2700:10 0 28 75 -35 105 14 -15 -14 -10 0 0 62;3000:0 -10 105 28 -35 105 6 0 -6 0 0 0 72;3300:10 0 29 78 -35 105 14 -15 -14 -10 0 0 76;3600:0 -8 68 92 -35 105 16 -14 -16 -14 0 0 36;3900:-2 -8 -35 105 -45 112 6 0 -6 0;4400:-2 -8 -35 105 -45 112 6 0 -6 0;4700:" + S, "gommegeante").Son = "glisse";
            Bruite(Cles("Quotidien", "Dessine une porte, l'ouvre… et la referme vite", "0:" + S + ";336:50 10 5 24 -35 105 62 -112 52 -104 0 0 12;680:10 -6 27 69 -35 105 6 0 -6 0 0 0 22;1028:0 -14 134 20 -35 105 6 0 -6 0 0 0 36;1322:0 -14 134 20 -35 105 6 0 -6 0 0 0 82;1700:14 0 19 58 -35 105 14 -15 -14 -10 0 0 70;2016:50 10 5 24 -35 105 62 -112 52 -104 0 0 62;2300:6 0 34 31 -35 105 6 0 -6 0 0 0 30;2500:8 0 38 26 -35 105 6 0 -6 0 0 0 30;2800:2 -4 90 0 -35 105 6 0 -6 0 0 0 16;3050:24 -8 -35 105 -45 112 14 -15 -14 -10 0 0 14;3450:26 -8 -35 105 -45 112 14 -15 -14 -10 0 0 16;3680:-14 -12 130 20 -130 -20 10 -14 -14 -10 0 0 4;3930:16 -4 30 102 70 99 14 -15 -14 -10 0 0 20;4080:30 2 28 133 88 111 20 -36 -38 -8 0 0 28;4480:30 4 20 133 81 116 20 -36 -38 -8 0 0 28;4900:0 8 106 100 -35 105 6 0 -6 0 0 0 10;5200:2 10 102 109 -35 105 6 0 -6 0 0 0 4;5600:" + S, "portedessinee"), "glisse@0.45 aie@0.64 coup@0.71");
            Bruite(Cles("Quotidien", "Jette un dossier dans la corbeille : panier !", "0:" + S + ";400:4 8 39 104 -35 105 6 0 -6 0;800:14 6 16 134 -9 151 62 -112 52 -104;1050:0 -10 153 6 -35 105 6 0 -6 0;1320:16 -8 111 6 -35 105 10 -20 -10 -30 16;1560:16 -4 96 50 -35 105 62 -112 52 -104;1900:4 -8 100 40 -35 105 6 0 -6 0;2100:-4 -14 60 140 -60 -140 14 -15 -14 -10;2300:-2 0 40 110 -40 -110 14 -15 -14 -10 0 0 2;2500:-4 -14 60 140 -60 -140 14 -15 -14 -10;3000:" + S, "iconecorbeille"), "lance@0.44 pop@0.64 tada@0.7");

            // --- dehors
            Anim tornade = Ajouter("Quotidien", "Emporté par une tornade", 1.5, 4, t =>
            {
                double a = tour * t;
                double[] p = L("0 0 120 20 -110 -20 30 -40 -30 -40");
                p[I.Ep1] += 24 * Math.Sin(2 * a); p[I.Ep2] += 24 * Math.Cos(2 * a); p[I.Ha1] += 20 * Math.Cos(2 * a); p[I.Ha2] += 20 * Math.Sin(2 * a);
                p[I.Rot] = 360 * t;
                return Hanche(p, 22 * Math.Sin(a), 128 + 26 * Math.Sin(2 * a));
            });
            tornade.Objet = "tornade"; tornade.Son = "swish";
            Bruite(Cles("Quotidien", "Secoue le pommier : une pomme sur la tête, puis toutes les autres", "0:" + S + ";350:10 0 22 83 20 61 14 -15 -14 -10 0 0 48;560:2 -4 56 33 58 6 14 -15 -14 -10 0 0 44;770:14 2 1 103 0 80 14 -15 -14 -10 0 0 52;980:2 -4 56 33 58 6 14 -15 -14 -10 0 0 44;1190:14 2 1 103 0 80 14 -15 -14 -10 0 0 52;1400:2 -4 56 33 58 6 14 -15 -14 -10 0 0 44;1610:14 2 1 103 0 80 14 -15 -14 -10 0 0 52;1950:-4 -14 -35 105 -45 112 6 0 -6 0 0 0 36;2300:-4 -10 -35 105 -45 112 6 0 -6 0 0 0 36;2420:16 24 150 128 -150 -128 62 -112 52 -104 0 0 34;2800:4 14 118 107 -35 105 6 0 -6 0 0 0 32;3200:-8 -4 60 60 -60 -30 6 0 -6 0 0 0 20;3400:20 2 17 109 100 0 14 -15 -14 -10 0 0 30;3700:-14 -8 -35 105 -45 112 6 0 -6 0 0 0 10;3950:-14 -10 130 30 -130 -30 10 -14 -14 -10;4300:0 12 60 70 -60 -70 6 0 -6 0;4700:" + S, "pommier"), "aie@0.5 coup@0.72 coup@0.86 coup@0.9");
            Bruite(Cles("Quotidien", "Souffle la poussière d'un vieux livre et éternue", "0:" + S + ";400:6 8 19 104 -1 107 6 0 -6 0;800:-6 -6 40 71 23 79 6 0 -6 0;1026:12 6 19 114 -3 118 6 0 -6 0;1350:14 4 17 119 -7 123 6 0 -6 0;1700:0 0 32 85 14 90 6 0 -6 0;1950:-8 -12 44 64 27 74 6 0 -6 0;2200:-14 -20 54 56 35 70 6 0 -6 0;2356:34 10 70 20 60 20 10 -24 -20 -14;2550:40 14 60 30 50 30 14 -30 -24 -14;2900:6 4 69 135 -35 105 6 0 -6 0;3300:2 4 57 133 -35 105 6 0 -6 0;3800:" + S, "vieuxlivre"), "swish@0.27 aie@0.62 coup@0.75");
            Bruite(Cles("Quotidien", "Un geyser le soulève", "0:" + S + ";400:14 24 30 20 -30 -20 14 -15 -14 -10;700:10 20 60 30 -60 -30 10 -20 -10 -20 4;950:0 -10 130 10 -130 -10 10 -30 -14 -36 110;1300:0 -4 100 10 -110 -10 20 -40 -10 -30 128 8;1650:0 -4 110 10 -100 -10 10 -30 -20 -40 112 -8;2000:0 -4 100 10 -110 -10 20 -40 -10 -30 130 8;2350:0 -4 110 10 -100 -10 10 -30 -20 -40 114 -8;2700:0 -4 100 10 -110 -10 20 -40 -10 -30 126 6;3050:0 0 90 20 -90 -20 14 -30 -10 -30 60;3300:" + Cr + ";3600:0 4 60 70 -60 -70 6 0 -6 0;4000:" + S, "geyser"), "energie@0.2 glisse@0.5 atterrit@0.82");
            Osc("Danses", "Chante sous la pluie, accroché au réverbère", "0 -14 130 10 -77 -56 30 -50 4 -2 0 12 0", "0 -6 100 20 -63 -38 10 -20 -10 -4 0 28 -6", 2.2, 4, "reverbere").Son = "note";
            Cles("Quotidien", "Surveille un grand sablier, puis le retourne", "0:" + S + ";500:4 4 -35 105 -45 112 6 0 -6 0;1000:24 -4 -14 105 -35 105 14 -15 -14 -10;1500:26 -4 -17 103 -35 105 14 -15 -14 -10;1900:4 -6 -35 105 -45 112 6 0 -6 0;2100:4 -6 -35 105 -45 112 18 -16 -6 0;2300:4 -6 -35 105 -45 112 6 0 -6 0;2500:4 -6 -35 105 -45 112 18 -16 -6 0;2700:4 -6 -35 105 -45 112 6 0 -6 0;3200:-4 8 48 136 -35 105 6 0 -6 0;3900:-4 10 48 136 -35 105 6 0 -6 0;4250:14 0 59 61 51 6 14 -15 -14 -10 0 0 12;4600:20 4 25 59 53 96 14 -15 -14 -10 0 0 20;4900:-4 -6 60 20 -40 -20 6 0 -6 0;5200:" + S, "sablier");
        }


        // Amène une main à un point (repère des accessoires : x vers l'avant, y négatif vers le haut) ; sens = -1 pour plier le coude de l'autre côté.
        static void Vise(double[] p, bool une, double x, double y, int sens = 1)
        {
            double dos = (p[I.Rot] + p[I.Torse]) * Math.PI / 180, h = Dessous(p) + p[I.Air];
            double dx = x - p[I.X] - 38 * Math.Sin(dos), dy = y + h + 38 * Math.Cos(dos), d = Math.Min(37.9, Math.Sqrt(dx * dx + dy * dy));
            double co = 2 * Math.Acos(d / 38) * 180 / Math.PI;
            p[une ? I.Ep1 : I.Ep2] = Math.Atan2(dx, dy) * 180 / Math.PI - sens * co / 2 + p[I.Rot];
            p[une ? I.Co1 : I.Co2] = sens * co;
        }

        // Combat, cirque et gymnastique, danses.
        static void VingtCinquiemeCirque()
        {
            const double tour = 2 * Math.PI;
            // --- combat
            Osc("Combat", "Épée et bouclier : en garde", "8 -4 30 104 18 81 14 -15 -14 -10", "14 -2 44 100 15 79 22 -30 -20 -16", 1.0, 6, "lameetbouclier");
            Bruite(Cles("Combat", "Épée et bouclier : pare et riposte", "0:8 -4 30 104 18 81 14 -15 -14 -10;250:2 -8 20 110 63 71 14 -15 -14 -10;420:-8 -6 10 110 73 43 10 -16 -24 -14 0 0 -8;700:8 0 -30 80 29 84 14 -15 -14 -10;900:24 4 94 0 -20 60 40 -44 -32 -8 0 0 14;1150:20 2 96 0 -20 60 38 -42 -30 -8 0 0 12;1400:2 -8 150 30 27 81 14 -15 -14 -10;1620:24 8 60 10 -99 152 36 -42 -28 -8 0 0 12;1850:4 -4 -50 -10 29 78 14 -15 -14 -10;2060:14 -4 110 10 -58 147 36 -42 -28 -8 0 0 12;2400:8 -4 30 104 18 81 14 -15 -14 -10", "lameetbouclier"), "coup@0.16 swish@0.37 swish@0.65 swish@0.84");
            Bruite(Cles("Combat", "Charge derrière son bouclier et renverse tout", "0:8 -4 30 104 18 81 14 -15 -14 -10;300:20 -4 -30 60 94 14 62 -112 52 -104 0 0 -16;520:34 -10 -50 50 46 112 50 -50 -40 -20 0 0 10;700:36 -10 -56 50 48 115 -30 -20 50 -60 0 0 36;860:30 -8 -50 50 57 101 44 -40 -40 -10 0 0 50;1200:24 -6 -40 60 37 107 40 -40 -36 -10 0 0 46;1600:8 -4 30 104 18 81 14 -15 -14 -10 0 0 16;2000:8 -4 30 104 18 81 14 -15 -14 -10", "lameetbouclier"), "coup@0.42");
            Anim faux = Ajouter("Combat", "Fait tournoyer sa faux", 0.9, 5, t =>
            {
                double a = tour * t, x = 25 + 4 * Math.Sin(a), y = -78 + 4 * Math.Cos(a);
                double[] p = L("6 -6 0 0 0 0 16 -18 -18 -10"); p[I.Torse] += 5 * Math.Sin(a);
                Vise(p, true, x + 10 * Math.Cos(a), y + 10 * Math.Sin(a)); Vise(p, false, x - 10 * Math.Cos(a), y - 10 * Math.Sin(a));
                return p;
            });
            faux.Objet = "faux"; faux.Son = "swish";
            Bruite(Cles("Combat", "Grand coup de faux au ras du sol", "0:6 -4 55 105 -31 100 14 -15 -14 -10;350:-8 4 -186 107 8 138 10 -20 -20 -14;560:-12 6 -166 111 -34 154 8 -22 -22 -16;760:30 -4 32 50 -38 117 44 -50 -34 -8;900:34 -6 35 12 -48 99 46 -54 -34 -8;1200:28 -4 31 30 -49 110 42 -48 -32 -8;1550:0 -6 88 57 -14 114 14 -15 -14 -10;1900:6 -4 55 105 -31 100 14 -15 -14 -10", "faux"), "swish@0.36");
            Bruite(Cles("Combat", "Tire à la sarbacane en plein dans le mille", "0:" + S + ";400:4 -2 81 65 65 109 14 -15 -14 -10;900:-6 -4 88 71 78 107 14 -15 -14 -10;1300:-10 -4 90 73 82 107 14 -15 -14 -10;1540:8 -2 78 70 62 112 14 -15 -14 -10;1900:6 -2 78 69 62 111 14 -15 -14 -10;2200:0 -10 10 10 -35 105 6 0 -6 0;2450:-2 -12 60 140 -35 105 6 0 -6 0;2600:-2 -12 90 120 -35 105 6 0 -6 0;3000:" + S, "sarbacane"), "swish@0.52 coup@0.59");
            Bruite(Cles("Combat", "Arme la catapulte et tire", "0:4 -6 27 92 11 100 6 0 -6 0;500:8 -4 25 94 9 102 20 -30 -16 -20;1000:34 6 22 47 4 62 62 -112 52 -104 0 0 4;1380:60 8 5 32 -3 29 62 -112 52 -104 0 0 8;1650:10 0 40 60 50 60 14 -15 -14 -10 0 0 -2;2100:34 4 22 17 6 28 62 -112 52 -104 0 0 26;2350:30 0 14 46 -1 56 62 -112 52 -104 0 0 22;2470:60 4 -7 44 -21 51 62 -112 52 -104 0 0 30;2650:4 -14 60 60 -60 -30 14 -15 -14 -10 0 0 14;2950:0 -12 115 94 -35 105 14 -15 -14 -10 0 0 6;3500:0 -12 110 88 -35 105 14 -15 -14 -10 0 0 2;3750:-4 -12 160 14 -160 -14 6 0 -6 0;4100:" + S, "catapulte"), "coup@0.33 lance@0.6 coup@0.78");
            Bruite(Cles("Combat", "Casse une pile de planches du tranchant de la main", "0:" + S + ";400:10 10 37 72 -35 105 14 -15 -14 -10 0 0 8;750:0 0 150 30 -35 105 14 -15 -14 -10 0 0 4;1050:12 10 40 69 -35 105 14 -15 -14 -10 0 0 8;1500:-10 -6 168 10 -40 80 14 -15 -14 -10 0 0 2;1780:-12 -8 174 8 -40 90 14 -15 -14 -10 0 0 0;1960:50 4 29 52 -60 60 14 -15 -14 -10 0 0 14;2300:50 4 31 43 -60 60 14 -15 -14 -10 0 0 14;2700:4 -6 30 100 -30 -100 14 -15 -14 -10 0 0 4;3000:0 14 -4 130 -18 128 6 0 -6 0;3400:" + S, "pileplanches"), "swish@0.54 coup@0.575 coup@0.63");
            Bruite(Cles("Combat", "Arrête une épée volante entre ses paumes", "0:" + S + ";500:8 -4 50 70 40 80 14 -15 -14 -10;850:4 -8 60 80 50 90 14 -15 -14 -10;1080:-4 -8 107 6 91 34 16 -20 -24 -14;1300:-8 -8 105 6 103 6 12 -22 -26 -16 0 0 -4;2100:-6 -8 105 6 103 6 14 -22 -26 -16 0 0 -4;2376:-12 -4 123 6 103 40 14 -15 -14 -10 0 0 -4;2560:18 2 84 10 70 10 14 -15 -14 -10 0 0 6;2900:4 -8 -35 105 -45 112 6 0 -6 0;3300:4 -8 -35 105 -45 112 6 0 -6 0;3600:" + S, "lamepaumes"), "swish@0.22 coup@0.3 lance@0.68");
            Avec(Bruite(Cles("Combat", "Frappe le gong… et vibre avec lui", "0:" + S + ";500:-6 -4 -60 -20 -35 105 14 -15 -14 -10;850:-10 -2 -80 -30 -35 105 14 -15 -14 -10;1080:14 0 56 60 -35 105 14 -15 -14 -10;1300:6 -2 62 65 -35 105 6 0 -6 0;2000:0 0 20 10 -20 -10 6 0 -6 0;2900:0 0 20 10 -20 -10 6 0 -6 0;3200:0 14 150 128 -150 -128 6 0 -6 0;3600:" + S, "gonggeant"), "coup@0.3 note@0.31"), (t, p) => { if (t > 0.31 && t < 0.86) { double k = 1 - (t - 0.31) / 0.55, w = Math.Sin(70 * tour * t); p[I.X] += 5 * k * w; p[I.Tete] += 12 * k * w; p[I.Ep1] += 16 * k * w; p[I.Ep2] -= 16 * k * w; } });
            Osc("Combat", "S'entraîne au mannequin de bois", "8 -2 74 57 14 93 14 -15 -14 -10", "6 -2 23 107 65 45 14 -15 -14 -10", 0.4, 14, "mannequinbois").Son = "coup";
            Bruite(Cles("Combat", "Mannequin de bois : enchaînement jusqu'au coup de pied", "0:" + G + ";200:8 -2 74 57 10 104 14 -15 -14 -10;350:8 -2 21 112 61 55 14 -15 -14 -10;500:10 -2 47 56 1 115 14 -15 -14 -10;650:8 -2 25 113 74 57 14 -15 -14 -10;820:14 0 54 72 -4 144 14 -15 -14 -10;1020:-4 0 50 100 40 110 60 -100 -10 -8;1180:-20 10 30 100 20 100 94 -6 -6 -6;1400:-8 0 50 100 40 110 60 -90 -10 -8;1700:" + G, "mannequinbois"), "coup@0.12 coup@0.21 coup@0.3 coup@0.38 coup@0.48 coup@0.69");
            Bruite(Cles("Combat", "Coude, genou, paume : trois coups de près", "0:" + G + ";200:-4 0 10 130 55 110 14 -15 -14 -10;340:22 4 92 140 -20 90 30 -34 -28 -8 0 0 8;560:4 0 70 100 55 110 -10 -60 -8 -6 0 0 10;700:-12 4 60 110 50 110 104 -120 -6 -6 4 0 16;920:4 0 -20 110 55 110 14 -15 -14 -10 0 0 10;1080:20 2 92 4 -20 80 34 -38 -30 -8 0 0 14;1400:16 2 88 8 -10 90 30 -34 -28 -8 0 0 10;1800:" + G), "coup@0.19 coup@0.39 coup@0.6");
            Cles("Combat", "Salut d'art martial, le poing dans la paume", "0:" + S + ";400:0 0 27 99 18 104 2 0 -2 0;800:0 0 27 99 18 104 2 0 -2 0;1200:30 10 5 110 -3 112 2 0 -2 0;1600:32 10 3 108 -5 109 2 0 -2 0;2100:0 0 27 99 18 104 2 0 -2 0;2600:" + S);
            Osc("Combat", "Garde du serpent", "14 -8 115 35 30 140 60 -86 -14 -60", "20 -12 101 46 18 140 64 -94 -10 -66", 1.6, 4);
            Osc("Combat", "Garde de l'aigle, les bras déployés", "6 -8 120 30 -120 -30 80 -110 -4 -6 0", "10 -6 104 40 -104 -40 88 -118 -4 -10 0", 1.8, 4);
            Bruite(Cles("Combat", "Coup de pied circulaire, puis revers du talon", "0:" + G + ";220:-6 2 50 110 -30 90 70 -110 -10 -6;380:-26 14 30 90 -50 60 98 -4 -8 -4;560:-4 0 60 100 50 110 60 -100 -10 -8;700:8 -4 60 100 50 110 -10 -12 14 -15;880:-20 10 40 90 -60 40 -8 -6 84 -60;1040:-28 16 30 80 -70 30 -8 -4 112 -4;1260:-4 0 60 100 50 110 -10 -8 60 -90;1600:" + G), "swish@0.2 swish@0.61");
            Bruite(Cles("Combat", "Esquive trois coups sans bouger les pieds", "0:" + G + ";200:-24 10 60 110 50 115 14 -15 -14 -10;420:" + G + ";600:34 -18 60 110 50 115 24 -40 -24 -30;820:" + G + ";1000:-30 14 70 100 60 110 20 -30 -14 -20;1250:" + G + ";1450:0 -8 90 110 -35 105 14 -15 -14 -10;1800:" + G), "swish@0.1 swish@0.33 swish@0.55");

            // --- cirque et gymnastique
            Anim trapeze = Ajouter("Acrobaties", "Se balance au trapèze", 2.6, 3, t =>
            {
                double w = 36 * Math.Sin(tour * t), v = Math.Cos(tour * t);
                double[] p = L("0 -10 180 0 180 0 10 -10 -4 -10");
                p[I.Ha1] = 10 + 34 * v; p[I.Ge1] = -10 - 24 * Math.Max(0, -v); p[I.Ha2] = -2 + 30 * v; p[I.Ge2] = -8 - 24 * Math.Max(0, -v);
                p[I.Rot] = -w;
                return Hanche(p, 206 * Math.Sin(w * Math.PI / 180), 330 - 206 * Math.Cos(w * Math.PI / 180));
            });
            trapeze.Objet = "trapeze"; trapeze.Son = "swish";
            Anim soleil = Ajouter("Acrobaties", "Barre fixe : le grand soleil", 1.7, 4, t =>
            {
                double a = tour * t + 0.45 * Math.Sin(tour * t);
                double[] p = L("0 0 180 0 180 0 0 0 0 0");
                p[I.Ha1] = 8 * Math.Sin(a); p[I.Ha2] = 8 * Math.Sin(a) - 4; p[I.Rot] = -a * 180 / Math.PI;
                return Hanche(p, 76 * Math.Sin(a), 150 - 76 * Math.Cos(a));
            });
            soleil.Objet = "barrefixe"; soleil.Son = "swish";
            Anim tractions = Ajouter("Acrobaties", "Barre fixe : tractions, le menton au-dessus", 1.8, 4, t =>
            {
                double u = (1 - Math.Cos(tour * t)) / 2;
                double[] p = L("0 -8 180 0 180 0 4 -20 -4 -24");
                p[I.Ge1] = -20 - 40 * u; p[I.Ge2] = -24 - 40 * u;
                Hanche(p, -6 * u, 75 + 33 * u); Vise(p, true, 1, -150); Vise(p, false, -1, -150);
                if (p[I.Ep1] < 0) p[I.Ep1] += 360; if (p[I.Ep2] < 0) p[I.Ep2] += 360;
                return p;
            });
            tractions.Objet = "barrefixe";
            Osc("Acrobaties", "En équilibre sur une pile de chaises", "-5 4 96 10 -84 -10 4 -8 -4 -4 102", "6 -4 84 -10 -100 10 8 -14 -2 -8 102", 1.6, 5, "chaisespile");
            Osc("Acrobaties", "Poirier tout en haut d'une pile de chaises", "0 0 178 0 182 0 14 -6 -10 -8 102 180", "2 -4 182 0 178 0 -12 -10 18 -20 102 180", 2.0, 4, "chaisespile");
            Anim bascule = Ajouter("Quotidien", "Se balance sur un cheval à bascule", 1.4, 6, t =>
            {
                double w = 9.7 * Math.Sin(tour * t);
                double[] p = L("6 -6 54 20 48 24 46 -64 38 -60");
                p[I.Rot] = w; p[I.Torse] = 6 + 5 * Math.Sin(tour * t);
                return Hanche(p, 0, 60);
            });
            bascule.Objet = "chevalbascule";
            Bruite(Cles("Acrobaties", "Roulade, appui renversé, et retour debout", "0:" + S + ";300:" + Cr + ";520:40 30 100 20 96 20 100 -130 90 -124 4 120;740:0 0 178 0 182 0 4 0 -4 0 0 180;1150:0 0 180 0 180 0 30 -4 -30 -4 0 180;1500:0 0 178 0 182 0 4 0 -4 0 0 180;1760:30 30 110 20 106 20 100 -130 90 -124 4 280;1980:24 5 60 25 50 25 62 -112 52 -104 0 360;2300:0 -10 165 10 -165 -10 6 0 -6 0 0 360;2700:0 0 10 12 -10 12 6 0 -6 0 0 360"), "swish@0.16 atterrit@0.72");
            Bruite(Cles("Acrobaties", "Se relève d'un seul coup de reins", "0:" + Dos + ";500:" + Dos + ";800:30 20 150 -30 146 -30 130 -60 124 -60 4 -100;980:34 20 160 -20 156 -20 140 -80 134 -80 8 -112;1140:-14 -10 150 10 140 10 20 -30 10 -30 34 -50;1320:-10 -6 130 10 120 10 30 -60 20 -56 16 -14;1480:" + Cr + ";1900:" + G + ";2400:" + S), "saut@0.44 atterrit@0.6");
            Bruite(Cles("Acrobaties", "Saute et touche ses pointes de pied", "0:" + S + ";260:" + Cr + ";560:20 4 86 0 82 0 84 0 -84 0 56;700:24 4 88 0 84 0 88 0 -88 0 66;860:16 0 86 0 82 0 70 -6 -70 -6 48;1080:" + Cr + ";1500:" + S), "saut@0.2 atterrit@0.7");
            Bruite(Cles("Acrobaties", "Deux tours en l'air, genoux serrés, puis la pose", "0:" + S + ";260:" + Cr + ";520:0 -6 170 0 -170 0 4 0 -4 0 50;700:" + Boule + " 108 -220;880:" + Boule + " 118 -470;1060:" + Boule + " 70 -680;1240:24 5 -30 25 -40 25 62 -112 52 -104 0 -720;1600:0 -12 150 0 -150 0 6 0 -6 0 0 -720;2200:0 0 10 12 -10 12 6 0 -6 0 0 -720"), "grandsaut@0.2 atterrit@0.56 tada@0.68");

            // --- danses
            Osc("Danses", "Danse à la canne et au chapeau claque", "-4 -6 70 40 -35 105 30 -54 -4 -2 6 0 -8", "4 4 100 30 -35 105 -4 -2 34 -60 6 0 8", 0.8, 10, "cannechapeau").Son = "coup";
            Osc("Danses", "Danse des foulards", "-6 8 150 20 -90 -40 20 -30 -10 -6", "8 -8 80 50 -160 -20 -10 -6 24 -34", 1.4, 6, "foulards");
            Anim valse = Ajouter("Danses", "Valse avec son balai", 1.8, 6, t =>
            {
                double a = tour * t, s = Math.Sin(a), u = Math.Abs(Math.Sin(1.5 * a));
                double[] p = L("-4 -10 0 0 0 0 8 -6 -8 -6");
                p[I.X] = 20 * s; p[I.Torse] = -4 + 7 * Math.Cos(a); p[I.Ha1] = 10 + 18 * Math.Cos(a); p[I.Ha2] = -10 - 18 * Math.Cos(a); p[I.Ge1] = -6 - 16 * u; p[I.Ge2] = -6 - 16 * u; p[I.Air] = 5 * u;
                Vise(p, true, p[I.X] + 27, -82 - p[I.Air]); Vise(p, false, p[I.X] + 24, -66 - p[I.Air]);
                return p;
            });
            valse.Objet = "balaivalse"; valse.Son = "note";
            Osc("Danses", "Danse au tambourin", "-6 -8 94 50 71 109 24 -40 -8 -4 6", "6 6 44 73 19 122 -8 -4 28 -46 0", 0.56, 12, "tambourinmain").Son = "pop";
            Osc("Danses", "Danse au boa de plumes", "-8 10 70 60 -30 -60 10 -10 -20 -30 0 0 -7", "8 -10 30 60 -70 -60 20 -30 -10 -10 0 0 7", 1.0, 8, "boaplumes");
            Osc("Danses", "Rumba : le déhanché lent", "-7 9 70 60 -40 -40 16 -20 -12 -2 0 0 -8", "7 -9 50 80 -70 -20 12 -2 -16 -20 0 0 8", 1.6, 5);
            Anim foxtrot = Ajouter("Danses", "Foxtrot : lent, lent, vite, vite", 2.4, 4, t =>
            {
                double k = t < 0.333 ? 3 * t : t < 0.667 ? 3 * t - 1 : (6 * t) % 1, c = t < 0.333 ? 1 : t < 0.667 ? -1 : t < 0.833 ? 1 : -1, u = Math.Sin(Math.PI * k);
                double[] p = L("0 -6 78 50 -70 -30 6 0 -6 0");
                p[I.Ha1] = 6 + (c > 0 ? 28 : -14) * u; p[I.Ge1] = -(c > 0 ? 14 : 4) * u; p[I.Ha2] = -6 + (c > 0 ? -14 : 28) * u; p[I.Ge2] = -(c > 0 ? 4 : 14) * u;
                p[I.X] = 18 * Math.Sin(tour * t); p[I.Torse] = 3 * Math.Sin(tour * t); p[I.Air] = 3 * u;
                return p;
            });
            Osc("Danses", "Jive : coups de pied et rebonds", "-4 4 50 100 -20 -90 62 -20 -6 -14 10", "4 -4 20 90 -50 -100 -6 -14 62 -20 4", 0.52, 14);
            Osc("Danses", "Mambo, un pas devant, un pas derrière", "6 -4 60 90 40 100 30 -30 -14 -4 0 0 10", "-6 6 40 100 60 90 10 -8 -34 -28 0 0 -10", 0.8, 10);
            Osc("Danses", "Zouk, tout en rondeur", "-6 10 64 80 54 90 14 -26 -14 -10 0 0 -6", "8 -8 56 90 64 80 10 -10 -10 -30 0 0 6", 1.1, 8);
            Cles("Danses", "Madison : la danse en ligne", "0:" + S + ";300:2 0 40 80 -40 -80 24 -20 -10 -4 0 0 8;600:0 0 30 60 -30 -60 2 0 -2 0 0 0 16;900:2 0 40 80 -40 -80 -10 -4 24 -20 0 0 8;1200:0 0 30 60 -30 -60 2 0 -2 0;1500:-2 -4 20 120 -20 -120 40 -70 -4 -2;1800:0 -4 -32 141 -43 139 2 0 -2 0;2100:-2 -4 20 120 -20 -120 -4 -2 40 -70;2400:0 -4 -32 141 -43 139 2 0 -2 0;2700:4 6 60 60 -60 -60 10 -30 -20 -30 0 0 -8;3000:0 -8 120 30 -120 -30 6 0 -6 0 8;3300:" + S).Tours = 3;
            Osc("Danses", "Gigue, les bras le long du corps", "0 -8 4 2 -4 -2 46 -86 -4 -2 12", "0 -8 4 2 -4 -2 -4 -2 46 -86 12", 0.4, 18);
            Osc("Danses", "Bourrée, les bras levés", "0 -8 150 30 -150 -30 34 -50 -6 -4 8 0 -6", "0 -8 160 10 -160 -10 -6 -4 34 -50 8 0 6", 0.6, 12);
            Osc("Danses", "Danse du scarabée, sur le dos", "4 10 120 -30 60 30 110 -80 70 -60 0 -84", "4 10 60 30 120 -30 70 -60 110 -80 0 -96", 0.6, 12);
            Osc("Danses", "Glisse des épaules, les pouces en l'air", "-4 8 60 110 30 100 8 -6 -8 -6 0 0 -6", "4 -8 30 100 60 110 8 -6 -8 -6 0 0 6", 0.7, 10);
        }


        // Gags du quotidien, petits gestes, émotions, et les ralentis de la fournée.
        static void VingtCinquiemeGags()
        {
            const double tour = 2 * Math.PI;
            Bruite(Cles("Quotidien", "Marche pieds nus sur une brique de jouet", "0:" + S + ";420:2 0 20 20 -20 20 24 -16 -14 -8 0 0 8;840:2 0 -20 20 20 20 -14 -8 24 -16 0 0 20;1260:4 0 20 20 -20 20 22 -10 -16 -8 2 0 34;1420:-10 -16 130 20 -130 -20 84 -100 -4 -4 30 0 28;1680:24 10 -25 104 -35 103 88 -112 -4 -20 0 0 24;1880:22 8 -14 91 -24 91 88 -112 -2 -8 14 0 18;2080:24 10 -13 96 -24 97 88 -112 -4 -20 0 0 12;2280:22 8 -8 86 -18 87 88 -112 -2 -8 14 0 6;2480:24 10 -13 96 -24 97 88 -112 -4 -20 0 0 0;2680:22 8 -3 88 -14 91 88 -112 -2 -8 10 0 -4;2880:24 10 -13 96 -24 97 88 -112 -4 -20 0 0 -6;3200:6 6 -35 105 -45 112 6 0 -6 0 0 0 -4;3450:12 10 110 80 -45 112 14 -15 -14 -10;3600:12 10 100 60 -45 112 14 -15 -14 -10;3750:12 10 110 80 -45 112 14 -15 -14 -10;4200:" + S, "briquejouet"), "aie@0.32");
            Bruite(Cles("Quotidien", "Tire sur un fil : tout le pull se défait", "0:" + S + ";350:8 26 -38 115 -35 105 6 0 -6 0;700:6 22 -9 103 -35 105 6 0 -6 0;950:-4 4 74 6 -35 105 6 0 -6 0;1250:6 20 -9 97 -35 105 6 0 -6 0;1500:-4 4 74 6 -35 105 6 0 -6 0;1800:6 20 -9 97 -35 105 6 0 -6 0;2050:-6 4 80 6 22 74 6 0 -6 0;2350:6 18 -3 91 44 53 6 0 -6 0;2600:-6 4 80 6 22 74 6 0 -6 0;2900:6 18 -3 91 44 53 6 0 -6 0;3150:-6 0 82 6 22 74 6 0 -6 0;3500:4 26 20 10 -20 -10 6 0 -6 0;3850:12 20 -67 134 -53 89 10 -16 -2 -14;4400:12 22 -67 134 -53 89 10 -16 -2 -14;4800:" + S, "pulldefait"), "glisse@0.2 glisse@0.32 glisse@0.44 glisse@0.56 aie@0.76");
            Bruite(Cles("Quotidien", "La chaise longue se referme sur lui", "0:" + S + ";350:24 4 2 44 -31 6 14 -15 -14 -10;728:26 4 8 6 -28 6 14 -15 -14 -10;1144:10 -4 36 39 -67 6 62 -112 52 -104;1450:0 -8 -35 105 -45 112 6 0 -6 0;1800:-4 10 140 60 150 50 94 -30 86 -26 17 -38;2300:-4 12 148 110 156 104 94 -26 88 -22 17 -40;2760:-4 12 148 110 156 104 94 -26 88 -22 17 -40;2950:20 20 130 10 110 10 130 -30 110 -40 0 -50;3150:20 20 110 20 130 0 110 -50 130 -20 0 -50;3350:20 20 130 10 110 10 130 -30 110 -40 0 -50;3550:20 20 110 20 130 0 110 -50 130 -20 0 -50;3900:20 10 50 40 -20 30 62 -112 52 -104 0 0 4;4250:6 10 -35 105 -45 112 6 0 -6 0;4500:-12 4 60 40 -60 -20 70 -20 -10 -8;4750:6 10 -35 105 -45 112 6 0 -6 0;5200:" + S, "chaiselongue"), "pop@0.18 coup@0.565 aie@0.6 coup@0.86");
            Bruite(Cles("Quotidien", "S'assoit sur un cactus", "0:" + S + ";450:-10 -16 165 20 -165 -20 6 0 -6 0;800:0 0 60 40 -40 30 6 0 -6 0 0 0 2;1152:22 -10 50 30 40 30 82 -96 76 -92 12 0 2;1300:-20 -26 160 10 -160 -10 14 -20 -30 -20 72 0 8;1560:" + Cr + " 0 0 14;1800:24 -20 -44 -24 -52 -20 14 -20 -10 -20 30 0 16;2020:20 -10 -44 -24 -52 -20 62 -112 52 -104 0 0 16;2260:24 -20 -44 -24 -52 -20 14 -20 -10 -20 26 0 14;2480:20 -10 -44 -24 -52 -20 14 -15 -14 -10 0 0 12;2900:18 -16 -44 -24 -52 -20 14 -15 -14 -10 0 0 10;3300:" + S, "cactuspot"), "aie@0.38 atterrit@0.48");
            Bruite(Cles("Quotidien", "Le nez sur son téléphone, percute un panneau", "0:6 18 18 114 -10 12 6 0 -6 0;280:6 18 22 115 -10 12 24 -16 -14 -8 0 0 8;560:6 18 22 115 -10 12 -14 -8 24 -16 0 0 17;840:6 18 22 115 -10 12 24 -16 -14 -8 0 0 24;1120:6 18 22 115 -10 12 -14 -8 24 -16 0 0 30;1440:10 6 11 131 -10 12 20 -10 -14 -8 0 0 34;1580:-26 -20 110 20 -110 -20 24 -20 -20 -20 4 -10 16;1860:-24 -14 60 10 -60 -10 80 -20 60 -20 4 -40 6;2100:6 14 -24 -20 -34 -20 90 0 84 0;2700:2 -8 -24 -20 -34 -20 90 0 84 0;3250:6 14 80 127 -34 -20 90 0 84 0;3600:" + Cr + ";3900:0 10 94 114 -35 105 6 0 -6 0;4300:" + S, "panneaurue"), "coup@0.34 atterrit@0.48");
            Bruite(Cles("Quotidien", "Le chargeur est trop court", "0:" + S + ";450:2 10 -35 105 12 106 6 0 -6 0;850:10 0 -35 105 27 70 14 -15 -14 -10 0 0 10;1200:30 -8 -35 105 22 88 34 -34 -42 -10 0 0 14;1500:8 4 -35 105 5 90 14 -15 -14 -10 0 0 8;1800:36 -10 -35 105 23 99 48 -44 -48 -8 0 0 18;2000:38 -10 -35 105 26 100 50 -46 -48 -8 0 0 20;2200:36 -10 -35 105 23 99 48 -44 -48 -8 0 0 18;2450:-18 0 57 67 44 86 44 -34 -22 -40 0 0 22;2700:-24 0 66 66 53 87 48 -36 -22 -44 0 0 26;3024:40 -20 130 10 110 10 -30 -20 -50 -20 8 40 20;3260:" + Ventre + ";3650:" + Ventre + ";3900:" + Cr + ";4150:4 16 60 70 -60 -70 6 0 -6 0;4600:" + S, "cabletropcourt"), "glisse@0.28 glisse@0.42 swish@0.66 atterrit@0.71");
            Bruite(Cles("Quotidien", "Un pigeon s'installe sur sa tête", "0:" + S + ";1200:0 0 10 4 -10 4 2 0 -2 0;1700:0 0 50 40 -50 -40 2 0 -2 0;2100:0 0 143 29 -50 -40 2 0 -2 0;2300:0 4 60 60 -50 -40 2 0 -2 0;2800:0 0 50 64 -50 -64 2 0 -2 0;3300:0 0 60 10 50 14 2 0 -2 0;3500:0 0 23 97 15 101 2 0 -2 0;3650:0 0 60 10 50 14 2 0 -2 0;3800:0 0 23 97 15 101 2 0 -2 0;4100:-6 -16 60 40 -60 -40 6 0 -6 0;4600:4 10 -35 105 -45 112 6 0 -6 0;5000:" + S, "pigeontete"), "pop@0.24 coup@0.7 coup@0.76");
            Bruite(Cles("Quotidien", "Casse la piñata, les yeux bandés", "0:" + S + ";350:0 0 110 20 -50 -20 14 -15 -14 -10;650:-8 0 170 10 -60 -20 14 -15 -14 -10;880:22 4 60 0 -70 -20 34 -34 -30 -8 0 0 8;1150:0 0 110 10 -70 -20 14 -15 -14 -10 0 0 4;1450:-8 0 -150 -10 -40 -20 14 -15 -14 -10 0 0 -6;1700:20 4 84 0 -80 -20 34 -34 -30 -8 0 0 2;2050:4 0 120 20 -50 -20 14 -15 -14 -10;2300:-10 -6 172 10 -60 -20 14 -30 -20 -30 8;2480:10 -8 128 0 -70 -20 20 -30 -30 -20 14 0 10;2700:6 -10 120 0 -60 -20 14 -15 -14 -10 0 0 10;2950:0 -8 98 117 -35 105 6 0 -6 0 0 0 6;3250:-6 -18 150 14 -150 -14 6 0 -6 0;3600:-6 -18 160 10 -160 -10 6 0 -6 0 6;3800:-6 -18 150 14 -150 -14 6 0 -6 0;4200:" + S, "pinata"), "swish@0.2 swish@0.39 coup@0.59 tada@0.66");
            Bruite(Cles("Quotidien", "Magicien : scie une boîte en deux", "0:" + S + ";400:0 -8 100 0 -100 0 6 0 -6 0 0 0 10;800:8 4 80 82 -35 105 6 0 -6 0 0 0 44;1000:14 6 46 105 -35 105 6 0 -6 0 0 0 46;1200:8 4 84 84 -35 105 6 0 -6 0 0 0 44;1400:14 6 46 105 -35 105 6 0 -6 0 0 0 46;1600:8 4 84 84 -35 105 6 0 -6 0 0 0 44;1800:14 6 46 105 -35 105 6 0 -6 0 0 0 46;2000:8 4 84 84 -35 105 6 0 -6 0 0 0 44;2200:14 6 40 106 -35 105 6 0 -6 0 0 0 46;2400:8 4 78 89 -35 105 6 0 -6 0 0 0 44;2650:16 6 34 111 -35 105 6 0 -6 0 0 0 46;2976:0 -8 60 40 -60 -40 6 0 -6 0 0 0 40;3300:0 -12 130 0 -110 0 6 0 -6 0 0 0 38;3800:0 -12 134 0 -114 0 6 0 -6 0 0 0 38;4200:0 -6 70 30 -60 -20 6 0 -6 0 0 0 34;4550:34 12 -13 101 -50 -20 6 0 -6 0 0 0 14;4900:" + S, "boitesciee"), "glisse@0.2 glisse@0.28 glisse@0.36 glisse@0.44 tada@0.64 pop@0.9");
            Bruite(Cles("Quotidien", "Jette un œil entre les rideaux, puis salue le public", "0:" + S + ";520:" + S + ";760:6 -4 64 107 -10 12 6 0 -6 0;950:6 -4 101 68 -10 12 6 0 -6 0;1140:6 -4 64 107 -10 12 6 0 -6 0;1330:6 -4 101 68 -10 12 6 0 -6 0;1600:-8 -6 60 60 -40 -20 6 0 -6 0;2000:" + S + ";2500:0 -8 -35 105 -45 112 6 0 -6 0;2900:0 -14 150 6 -150 -6 6 0 -6 0;3250:44 16 30 10 -60 -20 6 0 -6 0;3600:46 16 30 10 -60 -20 6 0 -6 0;3900:0 -14 150 6 -150 -6 6 0 -6 0;4250:0 -8 65 131 -50 -20 6 0 -6 0;4450:4 -6 110 10 -50 -20 6 0 -6 0;4800:0 -8 -35 105 -45 112 6 0 -6 0;5300:" + S, "rideaux"), "tada@0.52");
            Bruite(Cles("Quotidien", "Reçoit son diplôme et lance sa toque", "0:" + S + ";350:8 4 84 4 -10 12 6 0 -6 0;500:8 4 78 12 -10 12 6 0 -6 0;650:8 4 84 4 -10 12 6 0 -6 0;800:8 4 78 12 -10 12 6 0 -6 0;1200:0 -10 -35 105 150 10 6 0 -6 0;1600:0 -10 -35 105 156 6 6 0 -6 0;1900:4 4 163 6 40 80 62 -112 52 -104;2116:-6 -16 172 4 -60 -30 10 -20 -10 -20 12;2400:-6 -24 60 40 -60 -40 6 0 -6 0;3200:-6 -24 70 40 -70 -40 6 0 -6 0;3588:10 8 40 60 -40 -60 62 -112 52 -104;3900:-4 -12 160 12 -160 -12 10 -20 -14 -20 16;4150:" + Cr + ";4600:" + S, "diplomeremise"), "pop@0.1 lance@0.46 tada@0.79");
            Bruite(Cles("Quotidien", "Magicien : fait sortir des colombes de sa manche", "0:" + S + ";400:34 12 -29 98 -50 -20 6 0 -6 0;750:0 -6 7 105 -40 70 6 0 -6 0;988:0 -10 125 6 -35 105 6 0 -6 0;1200:0 -8 12 120 -35 105 6 0 -6 0;1440:0 -10 127 6 -35 105 6 0 -6 0;1660:0 -8 12 120 -35 105 6 0 -6 0;1900:0 -12 134 6 -35 105 6 0 -6 0;2120:0 -8 12 120 -35 105 6 0 -6 0;2360:0 -12 127 6 -35 105 6 0 -6 0;2700:-4 -20 150 10 -150 -10 6 0 -6 0;3200:-4 -20 154 10 -154 -10 6 0 -6 0;3500:30 10 -24 104 -50 -20 6 0 -6 0;3900:" + S, "colombes"), "pop@0.25 pop@0.37 pop@0.49 pop@0.6 tada@0.7");
            Bruite(Cles("Quotidien", "Fait la course contre un escargot… et perd", "0:" + S + ";350:50 -20 60 4 50 4 60 -90 -20 -40;600:50 -24 60 4 50 4 60 -90 -20 -40;850:20 -6 60 80 -50 60 50 -60 -40 -50 6 0 20;1080:20 -6 -50 60 60 80 -40 -50 50 -60 6 0 44;1350:-6 -8 40 50 -40 -50 6 0 -6 0 0 0 52;1800:-14 -16 92 144 -35 105 6 0 -6 0 0 0 50;2000:4 6 -35 105 -45 112 6 0 -6 0 0 0 48;2300:-12 -20 160 20 -160 -20 6 0 -6 0 0 0 42;2700:-10 6 -24 -10 -34 -10 90 0 84 0 0 0 36;2950:0 10 150 120 156 112 40 -70 12 0 0 -75 34;5900:0 10 150 120 156 112 40 -70 12 0 0 -75 34;6150:-6 -14 130 20 -130 -20 90 0 84 0 0 0 30;6400:20 -6 60 80 -50 60 50 -60 -40 -50 6 0 34;6600:20 -6 -50 60 60 80 -40 -50 50 -60 6 0 46;6850:10 26 150 128 -150 -128 14 -15 -14 -10 0 0 48;7150:10 26 150 128 -150 -128 14 -15 -14 -10 0 0 40;7600:" + S, "escargotcourse"), "swish@0.11 aie@0.81");
            Cles("Quotidien", "Rêve d'un burger, le ventre qui gargouille", "0:" + S + ";450:-4 -16 -11 86 -20 20 6 0 -6 0;700:-2 -14 -5 99 -20 20 6 0 -6 0;950:-4 -16 -11 86 -20 20 6 0 -6 0;1200:-2 -14 -5 99 -20 20 6 0 -6 0;1600:4 -20 41 149 -20 20 6 0 -6 0;2100:6 -22 43 152 -20 20 6 0 -6 0;2400:-4 -16 -11 86 -20 20 6 0 -6 0;2700:-2 -14 -5 99 -20 20 6 0 -6 0;3000:-4 -16 -11 86 -20 20 6 0 -6 0;3500:" + S, "reveburger");
            Bruite(Cles("Quotidien", "L'imprimante refuse… puis imprime tout d'un coup", "0:" + S + ";350:10 4 33 60 -35 105 14 -15 -14 -10 0 0 18;550:6 4 22 95 -35 105 14 -15 -14 -10 0 0 16;1300:-2 8 -35 105 -45 112 6 0 -6 0 0 0 12;1500:-2 8 -35 105 -45 112 18 -18 -8 -2 0 0 12;1700:-2 8 -35 105 -45 112 6 0 -6 0 0 0 12;1850:14 8 25 74 -35 105 14 -15 -14 -10 0 0 20;2000:8 0 78 102 79 113 14 -15 -14 -10 0 0 16;2116:30 4 6 111 -6 123 14 -15 -14 -10 0 0 24;2300:8 0 78 102 79 113 14 -15 -14 -10 0 0 16;2430:30 4 6 111 -6 123 14 -15 -14 -10 0 0 24;2620:-16 -10 120 20 110 20 10 -14 -14 -10 0 0 6;3000:10 20 150 128 -150 -128 62 -112 52 -104 0 0 2;3500:10 20 150 128 -150 -128 62 -112 52 -104;3900:0 14 60 70 -60 -70 6 0 -6 0;4300:0 14 64 74 -64 -74 6 0 -6 0;4700:" + S, "imprimantefolle"), "pop@0.09 coup@0.45 coup@0.515 swish@0.57");
            Cles("Quotidien", "Retrouve la pièce qui manquait, sous son pied", "0:40 16 -3 63 -35 105 14 -15 -14 -10;500:44 -10 -10 61 -35 105 14 -15 -14 -10 0 0 6;1000:42 24 -5 53 -35 105 14 -15 -14 -10 0 0 -4;1500:8 10 69 147 -35 105 6 0 -6 0;2000:10 24 74 148 -35 105 60 -84 -4 -4;2400:46 10 -23 54 -35 105 60 -84 -4 -10;2800:0 -12 160 10 -35 105 6 0 -6 0;3300:0 -12 164 6 -35 105 6 0 -6 0;3700:" + S);

            // --- petits gestes
            Cles("Gestes", "Chuchote un secret derrière sa main", "0:" + S + ";350:-4 -10 -35 105 -45 112 10 -8 -10 -4;700:20 4 90 137 -35 105 14 -15 -14 -10 0 0 6;950:22 8 83 141 -35 105 14 -15 -14 -10 0 0 6;1200:20 4 90 137 -35 105 14 -15 -14 -10 0 0 6;1450:22 8 83 141 -35 105 14 -15 -14 -10 0 0 6;1700:20 4 90 137 -35 105 14 -15 -14 -10 0 0 6;2100:0 -6 39 141 -35 105 6 0 -6 0;2400:0 -6 39 141 -35 105 6 0 -6 0;2800:" + S);
            Cles("Gestes", "Fait signe : on s'appelle !", "0:" + S + ";300:2 -8 120 130 -10 12 6 0 -6 0;480:2 4 126 124 -10 12 6 0 -6 0;660:2 -8 120 130 -10 12 6 0 -6 0;840:2 4 126 124 -10 12 6 0 -6 0;1200:2 -4 94 4 -10 12 6 0 -6 0;1500:2 -4 90 10 -10 12 6 0 -6 0;1900:" + S);
            Cles("Gestes", "Deux claques sur les joues pour se réveiller", "0:4 20 14 8 -14 -8 6 0 -6 0;400:0 0 60 60 -60 -60 6 0 -6 0;520:0 -6 70 144 -70 -144 6 0 -6 0;720:0 0 60 70 -60 -70 6 0 -6 0;840:0 -6 70 144 -70 -144 6 0 -6 0;1150:-6 -10 40 110 -40 -110 14 -15 -14 -10;1500:-6 -10 40 110 -40 -110 14 -15 -14 -10;1900:" + S);
            Cles("Gestes", "Croise les doigts et serre les dents", "0:" + S + ";350:4 8 60 120 50 126 8 -10 -4 -8;800:4 12 64 122 54 128 8 -16 -4 -14;1200:4 8 60 120 50 126 8 -10 -4 -8;1600:6 14 66 124 56 130 10 -18 -4 -16;2100:4 8 60 120 50 126 8 -10 -4 -8;2600:" + S);
            Cles("Gestes", "Grand comme ça… non, encore plus grand", "0:" + S + ";350:4 4 8 92 -4 104 6 0 -6 0;700:4 4 14 85 -10 109 6 0 -6 0;1100:0 -6 70 30 -60 -30 6 0 -6 0;1500:0 -6 74 26 -64 -26 6 0 -6 0;1900:-4 -14 96 0 -96 0 6 0 -6 0;2400:-6 -18 120 0 -120 0 14 -8 -14 -8;2900:-6 -18 124 0 -124 0 14 -8 -14 -8;3300:" + S);
            Cles("Gestes", "S'incline, un bras replié, façon majordome", "0:" + S + ";350:0 0 -9 95 -35 105 2 0 -2 0;800:34 8 -26 90 -35 105 2 0 -4 0;1400:36 8 -26 89 -35 105 2 0 -4 0;1900:0 -4 -9 95 -35 105 2 0 -2 0;2300:0 -4 96 4 -35 105 2 0 -2 0;2700:0 -4 96 4 -35 105 2 0 -2 0;3100:" + S);
            Osc("Gestes", "Fait signe de ralentir, des deux mains", "4 2 60 68 47 88", "6 8 45 32 29 52", 0.9, 4);
            Cles("Gestes", "Remonte ses manches, prêt à s'y mettre", "0:" + S + ";300:4 14 26 68 -22 100 6 0 -6 0;600:2 10 38 56 23 91 6 0 -6 0;900:4 14 -22 100 26 68 6 0 -6 0;1200:2 10 23 91 38 56 6 0 -6 0;1550:0 -6 24 97 15 101 6 0 -6 0;1700:0 -6 24 83 17 114 6 0 -6 0;1850:0 -6 24 97 15 101 6 0 -6 0;2200:-4 -8 -35 105 -45 112 14 -8 -14 -4;2700:" + S);
            Cles("Gestes", "Souffle sur ses doigts, fier de son coup", "0:" + S + ";300:0 -6 90 0 -35 105 6 0 -6 0;600:0 -6 94 10 -35 105 6 0 -6 0;900:2 4 63 118 -35 105 6 0 -6 0;1250:8 2 64 117 -35 105 6 0 -6 0;1600:-2 -8 50 115 -35 105 6 0 -6 0;2000:-4 -8 -35 105 -45 112 6 0 -6 0;2500:" + S);
            Cles("Gestes", "Montre la sortie, sans discussion", "0:" + S + ";300:0 -4 -35 105 -45 112 6 0 -6 0;650:-4 -8 -96 -4 -45 112 6 0 -6 0;900:-4 -8 -90 -10 -45 112 20 -18 -8 -2;1100:-4 -8 -96 -4 -45 112 6 0 -6 0;1300:-4 -8 -90 -10 -45 112 20 -18 -8 -2;1500:-4 -8 -96 -4 -45 112 6 0 -6 0;2000:-4 -8 -96 -4 -45 112 6 0 -6 0;2400:" + S);
            Cles("Gestes", "Mime : tire une corde invisible", "0:14 0 71 26 26 94 30 -34 -28 -10;400:-14 0 74 13 29 80 34 -20 -20 -30 0 0 -6;700:6 0 11 110 83 6 30 -34 -24 -14;1100:-14 0 35 71 78 6 34 -20 -20 -30 0 0 -8;1400:14 0 71 26 26 94 30 -34 -28 -10").Tours = 2;
            Cles("Gestes", "Mime : soulève un poids énorme… d'un seul doigt", "0:" + S + ";400:40 0 1 36 -15 48 62 -112 52 -104;900:42 -10 3 28 -13 41 62 -112 52 -104;1300:38 4 -1 43 -16 55 62 -112 52 -104;1700:4 10 69 137 -35 105 6 0 -6 0;2100:34 -6 -10 69 -35 105 62 -112 52 -104;2500:0 -12 172 4 -35 105 6 0 -6 0;3100:0 -12 174 2 -35 105 6 0 -6 0;3500:" + S);
            Osc("Gestes", "Imite un hibou, les mains en lunettes", "0 -8 82 88 76 100", "2 10 65 98 58 108", 1.1, 4);
            Osc("Gestes", "Imite un dinosaure aux petits bras", "16 -14 50 110 40 120 30 -40 -6 -10 4 0 -4", "20 -6 60 100 46 116 -6 -10 30 -40 0 0 4", 0.7, 7);
            Osc("Gestes", "Fait le roi de la jungle, les poings sur le torse", "-6 -16 70 130 -35 105 14 -15 -14 -10", "-4 -14 -35 105 70 130 14 -15 -14 -10", 0.36, 8).Son = "coup";
            Cles("Gestes", "Se présente, la main sur la poitrine, puis tend la main", "0:" + S + ";350:0 -4 -18 128 -10 12 6 0 -6 0;900:0 -4 -18 128 -10 12 6 0 -6 0;1250:8 2 84 4 -10 12 14 -10 -8 -4;1700:8 2 80 10 -10 12 14 -10 -8 -4;2200:" + S);
            Cles("Gestes", "Jongle avec trois choses invisibles… et en perd une", "0:0 -10 32 77 15 76 6 0 -6 0;250:0 -14 58 91 26 44 6 0 -6 0;500:0 -10 31 42 47 108 6 0 -6 0;750:0 -14 58 91 26 44 6 0 -6 0;1000:0 -10 31 42 47 108 6 0 -6 0;1250:0 -16 58 91 26 44 6 0 -6 0;1500:-4 -20 121 6 17 74 6 0 -6 0;1750:20 -10 96 58 -13 77 30 -30 -24 -14 0 0 4;2000:38 20 -10 66 -16 53 14 -15 -14 -10 0 0 6;2500:10 24 40 60 -40 -60 6 0 -6 0;3000:" + S);

            // --- émotions
            Cles("Émotions", "Se retient de rire, puis éclate", "0:" + S + ";350:6 10 66 130 -44 110 6 0 -6 0;600:8 16 59 135 -48 111 6 0 -6 0;850:6 10 66 130 -44 110 6 0 -6 0;1100:9 18 59 134 -50 111 6 0 -6 0;1350:6 10 66 130 -44 110 6 0 -6 0;1600:-14 -20 60 50 -10 88 6 0 -6 0;1800:30 14 -38 99 -48 101 14 -15 -14 -10;2000:-12 -18 60 50 -14 90 6 0 -6 0;2200:30 14 -38 99 -48 101 14 -15 -14 -10;2400:-12 -18 60 50 -14 90 6 0 -6 0;2650:34 16 -37 97 -47 98 14 -15 -14 -10;3000:" + S);
            Anim crise = Ajouter("Émotions", "Pique une crise, à plat ventre par terre", 0.5, 8, t =>
            {
                double s = Math.Sin(tour * t);
                double[] p = L("-14 -10 165 20 170 10 -6 0 -6 0 0 78");
                p[I.Ep1] = 190 + 26 * s; p[I.Co1] = -30 + 20 * s; p[I.Ep2] = 190 - 26 * s; p[I.Co2] = -30 - 20 * s; p[I.Ge1] = -40 - 40 * s; p[I.Ge2] = -40 + 40 * s; p[I.Tete] = -14 + 8 * Math.Sin(2 * tour * t);
                return p;
            });
            crise.Son = "coup";
            Cles("Émotions", "Tombe amoureux, le cœur qui bat la chamade", "0:" + S + ";350:0 -10 -15 132 -26 132 6 0 -6 0;600:-4 -14 20 102 12 106 6 0 -6 0;800:0 -10 -15 132 -26 132 6 0 -6 0;1000:-4 -14 26 94 17 99 6 0 -6 0;1200:0 -10 -15 132 -26 132 6 0 -6 0;1600:-6 8 41 122 32 130 10 -30 -2 -20;2100:6 10 37 147 25 155 -2 -20 10 -30;2600:-6 8 41 122 32 130 10 -30 -2 -20;3000:" + S, "coeur");
            Cles("Émotions", "Se fige de peur, puis recule sur la pointe des pieds", "0:" + S + ";250:-8 -8 60 80 -50 -70 4 0 -4 0;900:-8 -8 60 80 -50 -70 4 0 -4 0;1200:-6 -6 50 90 40 96 14 -30 -24 -8 4 0 -6;1500:-6 -6 50 90 40 96 -24 -8 14 -30 4 0 -14;1800:-6 -6 50 90 40 96 14 -30 -24 -8 4 0 -22;2100:-6 -6 50 90 40 96 -24 -8 14 -30 4 0 -28;2450:10 -6 50 110 40 116 14 -15 -14 -10 0 0 -24;2900:" + S);
            Cles("Émotions", "Se vexe, le menton levé, et tape du pied", "0:" + S + ";350:-4 -18 54 108 48 116 6 0 -6 0;700:-4 -18 54 108 48 116 24 -30 -6 0;800:-4 -18 54 108 48 116 6 0 -6 0;1050:-4 -18 54 108 48 116 24 -30 -6 0;1150:-4 -18 54 108 48 116 6 0 -6 0;1600:-8 -20 54 108 48 116 6 0 -6 0;2100:-8 -20 54 108 48 116 6 0 -6 0;2600:" + S);
            Cles("Émotions", "Applaudit, ému aux larmes", "0:0 8 29 89 21 94 6 0 -6 0;150:0 8 54 47 10 70 6 0 -6 0;300:0 8 29 89 21 94 6 0 -6 0;450:0 8 54 47 10 70 6 0 -6 0;600:0 8 29 89 21 94 6 0 -6 0;750:0 8 54 47 10 70 6 0 -6 0;1000:4 14 87 117 -35 105 6 0 -6 0;1500:6 18 93 122 -35 105 6 0 -6 0;1850:0 8 29 89 21 94 6 0 -6 0;2000:0 8 54 47 10 70 6 0 -6 0;2150:0 8 29 89 21 94 6 0 -6 0;2300:0 8 54 47 10 70 6 0 -6 0;2500:0 8 29 89 21 94 6 0 -6 0");
            Cles("Émotions", "Reçoit un compliment et ne sait plus où se mettre", "0:" + S + ";400:4 14 -20 60 -30 60 10 -10 -2 0;800:-4 16 140 130 -30 60 16 -30 -2 0;1200:6 18 146 124 -30 60 -2 0 14 -30;1600:-4 16 140 130 -30 60 16 -30 -2 0;2000:8 20 130 120 -130 -120 6 0 -6 0;2500:6 18 130 120 -130 -120 6 0 -6 0;3000:" + S);
            Cles("Émotions", "Se donne du courage, trois coups sur la poitrine", "0:" + S + ";300:-4 -6 60 60 -10 12 14 -15 -14 -10;420:2 -2 -23 132 -10 12 14 -15 -14 -10;620:-4 -6 60 60 -10 12 14 -15 -14 -10;740:2 -2 -23 132 -10 12 14 -15 -14 -10;940:-4 -6 60 60 -10 12 14 -15 -14 -10;1060:2 -2 -23 132 -10 12 14 -15 -14 -10;1450:-6 -14 160 20 -35 105 14 -15 -14 -10;1900:-6 -14 164 16 -35 105 14 -15 -14 -10;2300:" + S);

            // --- déplacements et sport, sans rien dans les mains
            Anim parquet = Osc("Déplacements", "Glisse en chaussettes sur le parquet", "10 -6 70 20 -60 -20 34 -30 -24 -6", "4 -4 -50 -20 80 20 -20 -8 30 -34", 1.6, 1);
            parquet.Deplace = true; parquet.Vitesse = 130;
            Avec(Pas("Marche en recopiant une fresque, de profil", 22, 26, 0, 0, 0, 0, 36, 1.1), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 92; p[I.Co1] = 88 + 8 * s; p[I.Ep2] = -92; p[I.Co2] = 88 - 8 * s; p[I.Tete] = 0; });
            Avec(Pas("Sautille, tout content, d'un pied sur l'autre", 24, 70, 0, 0, -2, 16, 70, 0.8), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 60 + 60 * s; p[I.Co1] = 40; p[I.Ep2] = 60 - 60 * s; p[I.Co2] = 40; p[I.Tete] = -8 + 8 * s; });
            Avec(Pas("Avance à pas de géant sur la pointe des pieds", 34, 60, 0, 0, 14, 6, 44, 1.5), (t, p) => { double s = Math.Sin(tour * t); p[I.Ep1] = 70 + 10 * s; p[I.Co1] = 90; p[I.Ep2] = 60 - 10 * s; p[I.Co2] = 96; p[I.Tete] = -10; });
            Bruite(Cles("Sport", "Pétanque : tire et fait un carreau", "0:" + S + ";350:10 4 29 78 -35 105 10 -10 -10 -6;800:30 -10 40 20 -35 105 62 -112 52 -104;1150:34 -12 -70 -10 -35 105 62 -112 52 -104;1400:10 -10 110 10 -35 105 14 -12 -20 -14;1900:8 -8 100 20 -35 105 14 -12 -20 -14;2300:-4 -14 60 140 -35 105 14 -15 -14 -10;2500:0 0 40 110 -35 105 14 -15 -14 -10;2700:-4 -14 60 140 -35 105 14 -15 -14 -10;3200:" + S, "boulepetanque"), "lance@0.43 coup@0.66");
            Osc("Sport", "Aérobic : deux pas, deux claps", "-4 -4 120 30 -120 -30 30 -50 -6 -4 6 0 -10", "4 -4 -25 139 -36 138 -6 -4 30 -50 6 0 10", 0.6, 12);
            Cles("Sport", "Saut à ski : l'élan, l'envol, la réception en télémark", "0:" + S + ";300:40 -20 -50 -10 -56 -10 74 -110 66 -104;900:44 -24 -54 -8 -60 -8 78 -116 70 -110;1150:20 -10 -30 -6 -36 -6 30 -20 24 -18 30 20;1500:10 -20 -14 -4 -20 -4 14 -4 8 -4 80 56;2100:10 -20 -14 -4 -20 -4 14 -4 8 -4 88 60;2500:10 -10 60 10 -60 -10 20 -20 -10 -20 34 10;2750:4 -4 84 4 -84 -4 60 -80 -30 -70;3200:0 -8 84 4 -84 -4 50 -66 -24 -50;3700:" + S).Son = "swish";
            Bruite(Cles("Sport", "Course de relais : reçoit le témoin et file", "0:20 -6 -35 105 40 80 40 -50 -30 -30;250:24 -14 -60 0 30 80 50 -60 -30 -40 4 0 10;500:24 -14 -66 0 -30 70 -30 -40 50 -60 4 0 18;750:22 -6 50 80 -50 60 60 -80 -40 -50 6 0 28;950:22 -6 -50 60 50 80 -40 -50 60 -80 6 0 34;1150:22 -6 50 80 -50 60 60 -80 -40 -50 6 0 34;1350:16 -6 -50 60 50 80 -40 -50 60 -80 6 0 24;1700:-6 -14 165 10 -165 -10 14 -14 -14 -14 0 0 8;2100:-6 -14 165 10 -165 -10 6 0 -6 0;2500:" + S), "pop@0.2");

            Ralenti("Parkour : passe muret après muret", "Barre fixe : le grand soleil", "Se balance au trapèze", "Saute et touche ses pointes de pied", "Deux tours en l'air, genoux serrés, puis la pose", "Se relève d'un seul coup de reins", "Coup de pied circulaire, puis revers du talon", "Esquive trois coups sans bouger les pieds", "Arrête une épée volante entre ses paumes", "Grand coup de faux au ras du sol", "Épée et bouclier : pare et riposte", "Casse une pile de planches du tranchant de la main", "Coude, genou, paume : trois coups de près", "Saute sous un bloc à pièces", "Saute de nénuphar en nénuphar", "Se balance de liane en liane");
        }


        // À deux : l'autre est en face, à la distance indiquée ; ce qui se touche est visé au même endroit des deux côtés.
        static void VingtCinquiemeDuos()
        {
            const string bas = "8 -4 -9 78 -18 78 84 -100 76 -96 0 0 4", haut = "-6 -10 21 44 10 51 34 -30 24 -24 24 0 4", assis = "6 -4 26 40 20 46 70 -70 64 -66";
            Duo planche = Deux("Balançoire à bascule", 150, "Plus haut !", "Youhou !", "Salut !", "Aïe, mes fesses !",
                "0:" + bas + ";500:" + haut + ";1000:" + bas + ";1500:" + haut + ";2000:" + bas + ";2500:" + haut + ";3000:" + bas + ";3500:" + haut + ";3950:" + bas + ";4130:20 0 40 20 30 20 50 -60 30 -50 0 0 -6;4400:-4 -8 150 20 -35 105 6 0 -6 0 0 0 -12;4600:-4 -8 165 -10 -35 105 6 0 -6 0 0 0 -12;4800:-4 -8 150 20 -35 105 6 0 -6 0 0 0 -12;5200:" + S,
                "0:" + haut + ";500:" + bas + ";1000:" + haut + ";1500:" + bas + ";2000:" + haut + ";2500:" + bas + ";3000:" + haut + ";3500:" + bas + ";3950:" + haut + ";4130:-10 -10 130 20 -130 -20 60 -40 50 -40 8 0 4;4260:10 10 60 20 -60 -20 90 0 84 0 0 0 2;4420:-4 -10 100 20 -100 -20 90 0 84 0 5 0 2;4560:10 16 -20 10 -30 10 90 0 84 0;4900:20 10 -40 -20 -50 -20 14 -15 -14 -10;5200:" + S, "pop@0.1 pop@0.29 pop@0.48 pop@0.67 coup@0.82");
            planche.A.Objet = "basculeduo"; planche.Hasard = true;

            string scieA = "", scieB = "";
            for (int i = 0; i <= 8; i++)
            {
                double y = -62 + 3.6 * i; double[] avance = L("24 0 0 0 0 0 20 -24 -20 -10"), recule = L("-4 -6 0 0 0 0 10 -16 -20 -14");
                foreach (double[] p in new[] { avance, recule }) { if (p == avance) p[I.Torse] += 1.4 * i; Vise(p, true, p == avance ? 42 : 22, y); Vise(p, false, p == avance ? 38 : 18, y + 1); }
                Func<double[], string> ecris = p => { var v = new List<string>(); foreach (int k in new[] { I.Torse, I.Tete, I.Ep1, I.Co1, I.Ep2, I.Co2, I.Ha1, I.Ge1, I.Ha2, I.Ge2 }) v.Add(p[k].ToString("0.#", CultureInfo.InvariantCulture)); return (400 * i) + ":" + string.Join(" ", v) + ";"; };
                scieA += ecris(i % 2 == 0 ? avance : recule); scieB += ecris(i % 2 == 0 ? recule : avance);
            }
            Duo tronc = Deux("Scient un tronc à deux", 150, "Tire !", "Pousse !", "Et voilà le travail", "J'ai des ampoules…",
                scieA + "3560:-4 -12 150 20 -150 -20 6 0 -6 0;3900:-2 -8 -35 105 -45 112 6 0 -6 0;4300:" + S, scieB + "3560:-4 -12 150 20 -150 -20 6 0 -6 0;3900:6 20 8 105 -7 113 6 0 -6 0;4300:" + S, "glisse@0.05 glisse@0.23 glisse@0.42 glisse@0.6 coup@0.83");
            tronc.A.Objet = "sciedeux";

            const string tient = "0 0 38 68 24 83 6 0 -6 0", jette = "-4 -6 100 6 79 43 14 -15 -14 -10", guette = "4 -6 48 79 35 95 14 -15 -14 -10", recoit = "-6 -2 45 57 30 75 10 -14 -14 -10";
            Duo patate = Deux("Patate chaude : la bombe", 130, "Tiens, cadeau !", "Garde-la, j'insiste !", "Ha ha ha !", "…",
                "0:" + tient + ";300:6 4 15 78 3 86 14 -15 -14 -10;416:" + jette + ";728:" + guette + ";1350:" + guette + ";1456:" + recoit + ";1700:6 4 15 78 3 86 14 -15 -14 -10;1820:" + jette + ";2080:" + guette + ";2560:" + guette + ";2652:" + recoit + ";2820:6 4 15 78 3 86 14 -15 -14 -10;2912:" + jette + ";3120:" + guette + ";3500:" + guette + ";3588:" + recoit + ";3700:6 4 15 78 3 86 14 -15 -14 -10;3796:" + jette + ";3950:-14 -8 150 128 -150 -128 14 -15 -14 -10 0 0 -8;4350:10 16 150 128 -150 -128 62 -112 52 -104 0 0 -10;4700:-12 -16 60 50 -14 90 6 0 -6 0;4850:20 12 -22 96 -34 101 14 -15 -14 -10;5000:-12 -16 60 50 -14 90 6 0 -6 0;5400:" + S,
                "0:" + guette + ";620:" + guette + ";728:" + recoit + ";1030:6 4 15 78 3 86 14 -15 -14 -10;1144:" + jette + ";1456:" + guette + ";1980:" + guette + ";2080:" + recoit + ";2290:6 4 15 78 3 86 14 -15 -14 -10;2392:" + jette + ";2652:" + guette + ";3030:" + guette + ";3120:" + recoit + ";3290:6 4 15 78 3 86 14 -15 -14 -10;3380:" + jette + ";3588:" + guette + ";3900:" + guette + ";4004:" + recoit + ";4264:-4 4 42 68 28 84 6 0 -6 0;4420:-14 -10 110 20 -110 -20 10 -14 -14 -10 6 0 -6;4700:0 4 10 4 -10 -4 6 0 -6 0;5000:0 8 10 4 -10 -4 6 0 -6 0;5400:" + S, "lance@0.08 lance@0.21 lance@0.34 lance@0.44 lance@0.54 lance@0.63 lance@0.7 coup@0.79");
            patate.A.Objet = "bombepatate"; patate.B.Objet = "suiebombe"; patate.Hasard = true;

            const string jongle1 = "0 -12 54 65 23 54 6 0 -6 0", jongle2 = "0 -12 31 42 61 53 6 0 -6 0";
            string jonglage = ""; for (int i = 0; i <= 10; i++) jonglage += (400 * i) + ":" + (i % 2 == 0 ? jongle1 : jongle2) + ";";
            Duo balles = Deux("Jonglent à deux avec cinq balles", 120, "Prêt ? Hop !", "Ne regarde pas ailleurs !", "C'était toi !", "Non, toi !",
                jonglage + "4230:24 6 30 55 17 67 14 -15 -14 -10;4500:34 20 30 6 24 6 14 -15 -14 -10;4800:0 -4 94 4 -35 105 6 0 -6 0;5200:" + S, jonglage + "4230:24 6 30 55 17 67 14 -15 -14 -10;4500:34 20 30 6 24 6 14 -15 -14 -10;4800:-4 -8 60 70 -60 -70 6 0 -6 0;5200:" + S, "pop@0.08 pop@0.23 pop@0.39 pop@0.54 pop@0.69 rebond@0.89");
            balles.A.Objet = "jongleduo";

            Duo boites = Deux("Téléphone à deux boîtes de conserve", 170, "Allô ? Tu m'entends ?", "Très bien, tu es en face de moi.", "À vous !", "Terminé !",
                "0:" + S + ";400:4 6 56 131 -35 105 6 0 -6 0;800:8 2 63 133 -35 105 6 0 -6 0;1200:4 6 56 131 -35 105 6 0 -6 0;1600:8 2 63 133 -35 105 6 0 -6 0;2000:4 6 56 131 -35 105 6 0 -6 0;2300:0 4 103 110 -35 105 6 0 -6 0;2900:2 10 106 112 -35 105 6 0 -6 0;3500:0 4 103 110 -35 105 6 0 -6 0;4000:0 -6 103 110 -35 105 6 0 -6 0;4500:" + S,
                "0:" + S + ";400:0 4 103 110 -35 105 6 0 -6 0;1000:2 10 106 112 -35 105 6 0 -6 0;1600:0 4 103 110 -35 105 6 0 -6 0;2000:2 10 106 112 -35 105 6 0 -6 0;2300:4 6 56 131 -35 105 6 0 -6 0;2700:8 2 63 133 60 50 6 0 -6 0;3100:4 6 56 131 50 70 6 0 -6 0;3500:8 2 63 133 60 50 6 0 -6 0;3900:4 6 56 131 -35 105 6 0 -6 0;4500:" + S, "note@0.1 note@0.55");
            boites.A.Objet = "boitestel"; boites.B.Objet = "boitetel";

            Duo sauts = Deux("À celui qui saute le plus haut", 110, "Regarde ça !", "Facile. Regarde plutôt.", "Égalité ?", "Égalité.",
                "0:" + S + ";250:" + Cr + ";480:0 -10 140 10 -140 -10 10 -20 -14 -20 22;720:" + Cr + ";1000:0 -6 -35 105 -45 112 6 0 -6 0;1500:0 -16 -35 105 -45 112 6 0 -6 0;1800:" + Cr + ";2080:0 -12 160 10 -160 -10 20 -40 -10 -40 54;2380:" + Cr + ";2650:0 -6 -35 105 -45 112 6 0 -6 0;3200:-4 -24 -35 105 -45 112 6 0 -6 0;3500:" + Cr + ";3800:0 -14 172 4 -172 -4 14 -20 -14 -20 92;4150:" + Cr + ";4500:0 -2 107 6 -35 105 6 0 -6 0;4650:0 -2 112 6 -35 105 12 -10 -10 -6 0 0 14;5000:" + S,
                "0:0 -6 -35 105 -45 112 6 0 -6 0;900:0 -14 -35 105 -45 112 6 0 -6 0;1050:" + Cr + ";1300:0 -10 150 10 -150 -10 14 -30 -14 -30 38;1570:" + Cr + ";1800:0 -6 -35 105 -45 112 6 0 -6 0;2300:0 -20 -35 105 -45 112 6 0 -6 0;2550:" + Cr + ";2850:0 -12 168 6 -168 -6 24 -50 -10 -50 74;3200:" + Cr + ";3500:" + Cr + ";3800:0 -14 172 4 -172 -4 14 -20 -14 -20 92;4150:" + Cr + ";4500:0 -2 107 6 -35 105 6 0 -6 0;4650:0 -2 112 6 -35 105 12 -10 -10 -6 0 0 14;5000:" + S, "saut@0.06 saut@0.22 saut@0.37 saut@0.52 grandsaut@0.71 coup@0.93");

            Duo canape = Deux("Déménagent un canapé", 156, "On le lève à trois !", "Tu as dit trois ?", "Mon pied !!", "On fait une pause ?",
                "0:20 0 16 39 1 50 14 -15 -14 -10;500:4 -6 50 6 25 39 14 -15 -14 -10;1000:-6 -10 75 26 49 70 14 -15 -14 -10;1500:0 -8 52 39 29 71 14 -15 -14 -10;2000:24 4 4 72 -12 80 62 -112 52 -104;2500:8 0 40 6 32 6 14 -15 -14 -10;3000:-4 -8 63 37 40 73 14 -15 -14 -10;3500:2 -6 52 6 32 29 14 -15 -14 -10;3900:4 -2 48 6 31 23 14 -15 -14 -10;4080:-14 -18 130 20 -130 -20 60 -80 -6 -4 10 0 -8;4350:26 12 20 70 7 79 84 -110 -4 -20 0 0 -8;4600:24 10 32 45 19 58 84 -110 -2 -8 12 0 -10;4850:26 12 13 78 1 85 84 -110 -4 -20 0 0 -8;5100:24 10 11 74 0 80 84 -110 -2 -8 12 0 -6;5500:" + S,
                "0:20 0 16 39 1 50 14 -15 -14 -10;500:4 -6 50 6 25 39 14 -15 -14 -10;1000:24 4 6 63 -10 71 62 -112 52 -104;1500:10 0 35 6 27 6 14 -15 -14 -10;2000:-6 -10 73 25 46 69 14 -15 -14 -10;2500:0 -8 55 22 28 60 14 -15 -14 -10;3000:22 2 6 73 -10 83 62 -112 52 -104;3500:2 -6 52 6 32 29 14 -15 -14 -10;3900:4 -2 51 9 22 50 14 -15 -14 -10;4080:30 10 27 6 18 6 14 -15 -14 -10;4350:-4 -8 60 60 -60 -60 6 0 -6 0;4800:0 8 150 128 -150 -128 6 0 -6 0;5200:4 10 -35 105 -45 112 6 0 -6 0;5500:" + S, "glisse@0.15 glisse@0.35 coup@0.735 aie@0.76");
            canape.A.Objet = "canapeporte"; canape.Hasard = false;

            Duo dentiste = Deux("Chez le dentiste", 78, "Ça ne fera presque pas mal", "Presque ?!", "Et voilà la coupable !", "Ch'était la mauvaije…",
                "0:" + S + ";500:14 4 41 80 -35 105 6 0 -6 0 0 0 8;900:18 6 44 84 -35 105 6 0 -6 0 0 0 16;1150:-8 0 85 6 63 42 24 -30 -20 -20 0 0 10;1400:14 4 45 81 32 97 14 -15 -14 -10 0 0 16;1650:-14 0 88 6 86 6 34 -40 -20 -24 0 0 8;1900:14 4 45 81 32 97 14 -15 -14 -10 0 0 16;2150:-18 0 91 6 88 6 60 -50 -16 -20 0 0 10;2450:-20 0 91 6 89 6 64 -54 -16 -20 0 0 8;2560:-26 -10 130 20 100 20 30 -30 -30 -30 6 -8 -4;2850:-6 -14 150 20 -35 105 14 -15 -14 -10;3400:-4 -14 154 16 -35 105 14 -15 -14 -10;3700:0 -4 60 40 -35 105 6 0 -6 0;4200:" + S,
                "0:-14 -16 20 40 10 46 70 -70 64 -66 0 0 -2;700:-16 -18 30 40 20 46 70 -70 64 -66 0 0 -2;950:-16 -20 110 20 -60 -20 80 -60 74 -56 0 0 -2;1150:-6 -22 120 30 100 30 84 -40 78 -36 0 0 2;1400:-16 -20 110 20 90 20 70 -70 64 -66 0 0 -2;1650:-4 -22 120 30 100 30 84 -40 78 -36 0 0 2;1900:-16 -20 110 20 90 20 70 -70 64 -66 0 0 -2;2150:-2 -22 120 30 100 30 84 -40 78 -36 0 0 4;2450:0 -24 120 30 100 30 84 -40 78 -36 0 0 4;2600:-20 -24 60 20 40 20 100 -30 90 -30 4 0 -4;2900:-8 6 43 124 34 132 70 -70 64 -66 0 0 -2;3600:-6 14 34 130 24 137 70 -70 64 -66 0 0 -2;3900:" + Cr + ";4200:" + S, "glisse@0.27 glisse@0.39 glisse@0.51 pop@0.6 tada@0.68");
            dentiste.A.Objet = "pincedent"; dentiste.B.Objet = "fauteuil";

            const string vise = "8 -2 60 71 -35 105 14 -15 -14 -10", pousse = "16 0 54 97 -50 -20 24 -30 -26 -8 0 0 4", subit = "-6 -4 91 6 -60 -20 10 -16 -24 -14 0 0 -4";
            Duo sorciers = Deux("Duel de sorciers", 190, "En garde, sorcier !", "Ma baguette a des pouvoirs…", "Leçon terminée", "J'ai les cheveux qui fument",
                "0:" + S + ";350:0 -6 122 46 -35 105 14 -15 -14 -10;700:" + vise + ";1000:" + subit + ";1450:" + pousse + ";1900:" + subit + ";2350:" + pousse + ";2800:" + subit + ";3050:24 2 64 124 -70 -20 40 -46 -32 -8 0 0 12;3500:24 2 64 124 -70 -20 40 -46 -32 -8 0 0 12;3800:0 -6 63 108 -35 105 6 0 -6 0;4200:0 -6 63 108 -35 105 6 0 -6 0;4700:" + S,
                "0:" + S + ";350:0 -6 122 46 -35 105 14 -15 -14 -10;700:" + vise + ";1000:" + pousse + ";1450:" + subit + ";1900:" + pousse + ";2350:" + subit + ";2800:" + pousse + ";3050:-14 -8 95 6 -80 -20 6 -20 -30 -20 0 0 -6;3290:-30 -20 130 20 -130 -20 40 -40 10 -40 14 -20 -14;3560:" + Dos + " -20;4000:" + Dos + " -20;4250:-10 14 60 110 -50 -10 90 0 84 0 0 0 -10;4700:" + S, "energie@0.2 energie@0.4 coup@0.68");
            sorciers.A.Objet = "sortvert"; sorciers.B.Objet = "sortrouge"; sorciers.Hasard = true;

            Duo tartes = Deux("Bataille de tartes à la crème", 140, "Tu as quelque chose sur le visage…", "Où ça ?", "Mmh, à la vanille", "Délicieuse, cette défaite",
                "0:" + S + ";350:-8 4 -40 -60 -35 105 14 -15 -14 -10;700:-12 2 -60 -70 -35 105 14 -15 -14 -10;960:14 0 110 34 -35 105 30 -34 -28 -8 0 0 8;1200:10 0 80 10 -35 105 14 -15 -14 -10;1550:-12 -16 60 50 -14 90 6 0 -6 0;1700:18 12 -26 102 -38 108 14 -15 -14 -10;1850:-12 -16 60 50 -14 90 6 0 -6 0;2100:0 4 -35 105 -45 112 6 0 -6 0;2650:-4 -4 -35 105 -45 112 6 0 -6 0;2790:-20 -22 100 20 -110 -20 10 -20 -20 -14 0 0 -6;3150:0 4 20 10 -20 -10 6 0 -6 0;3450:4 6 71 123 -35 105 6 0 -6 0;3700:4 -2 64 127 -35 105 6 0 -6 0;4000:4 6 71 123 -35 105 6 0 -6 0;4400:0 -10 94 4 -35 105 6 0 -6 0;4800:" + S,
                "0:0 4 -35 105 -45 112 6 0 -6 0;1300:0 4 -35 105 -45 112 6 0 -6 0;1400:-20 -22 100 20 -110 -20 10 -20 -20 -14 0 0 -6;1750:0 4 20 10 -20 -10 6 0 -6 0;1950:-8 4 -40 -60 -35 105 14 -15 -14 -10;2250:-12 2 -60 -70 -35 105 14 -15 -14 -10;2400:14 0 110 34 -35 105 30 -34 -28 -8 0 0 8;2650:10 0 80 10 -35 105 14 -15 -14 -10;3000:-4 -14 160 14 -160 -14 6 0 -6 0;3350:-4 -14 164 10 -164 -10 6 0 -6 0;3700:4 6 71 123 -35 105 6 0 -6 0;4000:4 -2 64 127 -35 105 6 0 -6 0;4400:0 -10 94 4 -35 105 6 0 -6 0;4800:" + S, "lance@0.2 coup@0.29 lance@0.5 coup@0.58");
            tartes.A.Objet = "tarteun"; tartes.B.Objet = "tartedeux";

            Duo porte = Deux("Porté de danse", 62, "Je suis prêt !", "J'arrive !", "Léger comme une plume", "Encore !",
                "0:" + S + ";700:6 -6 70 20 60 20 14 -15 -14 -10;1300:12 -8 80 20 70 20 62 -112 52 -104;1620:6 -10 130 10 126 10 14 -15 -14 -10;1900:0 -14 176 2 172 4 6 0 -6 0;2300:0 -12 180 0 174 4 14 -12 -14 -8;2700:0 -14 174 4 178 0 -6 -4 14 -12;3100:0 -12 180 0 174 4 14 -12 -14 -8;3500:0 -14 176 2 172 4 6 0 -6 0;3800:10 -10 120 10 116 10 14 -15 -14 -10;4150:0 -6 80 10 -60 -20 6 0 -6 0;4600:-4 -14 150 10 -150 -10 6 0 -6 0;5200:" + S,
                "0:" + S + ";350:0 -4 20 40 -20 30 24 -16 -24 -16 2 0 -18;700:6 -6 -50 60 40 70 -30 -20 30 -30 2 0 -34;1000:18 -6 50 80 -50 60 50 -70 -30 -50 6 0 -12;1250:18 -6 -50 60 50 80 -30 -50 50 -70 6 0 8;1430:" + Cr + " 0 0 16;1640:10 -10 130 10 -130 -10 20 -30 -20 -20 64 40 40;1900:-6 -20 100 0 -100 0 4 -4 -8 -4 109 82 60;2300:-8 -22 104 0 -104 0 6 -4 -20 -4 109 82 60;2700:-8 -22 96 0 -96 0 -14 -4 10 -60 109 82 60;3100:-8 -22 104 0 -104 0 6 -4 -20 -4 109 82 60;3500:-6 -20 100 0 -100 0 4 -4 -8 -4 107 80 60;3800:4 -10 120 10 -120 -10 20 -40 -10 -30 56 30 40;4050:" + Cr + " 0 0 22;4350:0 -10 120 10 -120 -10 14 -10 -14 -8 0 0 10;4600:-4 -14 150 10 -150 -10 6 0 -6 0;5200:" + S, "saut@0.28 tada@0.4 atterrit@0.78");
            porte.Hasard = false;

            const string leve = "-2 -20 127 34 117 69 10 -14 -10 -12 5", attend2 = "2 -18 79 83 69 108 6 0 -6 0";
            Duo plage = Deux("Ballon de plage", 150, "Ne le fais pas tomber !", "Je l'ai, je l'ai…", "Un point pour moi", "Je l'avais presque !",
                "0:4 -4 22 99 8 111 6 0 -6 0;300:8 0 6 95 -7 102 14 -15 -14 -10;480:" + leve + ";900:" + attend2 + ";1650:" + attend2 + ";1824:" + leve + ";2300:" + attend2 + ";3000:" + attend2 + ";3168:" + leve + ";3600:" + attend2 + ";4000:-4 -14 160 14 -160 -14 6 0 -6 0;4300:" + Cr + ";4480:-4 -14 160 14 -160 -14 10 -20 -14 -20 22;4700:" + Cr + ";5000:" + S,
                "0:" + attend2 + ";980:" + attend2 + ";1152:" + leve + ";1600:" + attend2 + ";2320:" + attend2 + ";2496:" + leve + ";2950:" + attend2 + ";3500:-6 -24 150 20 140 20 6 0 -6 0;3840:8 24 110 40 -110 -40 14 -15 -14 -10;4100:26 30 -2 110 -23 120 62 -112 52 -104;4500:4 20 10 6 -10 -6 6 0 -6 0;5000:" + S, "pop@0.1 pop@0.23 pop@0.365 pop@0.5 pop@0.635 coup@0.77 rebond@0.84");
            plage.A.Objet = "ballonplage";

            Duo photo = Deux("Séance photo", 130, "Magnifique ! Encore !", "Mon meilleur profil ?", "Elles sont toutes floues.", "J'étais parfait, non ?",
                "0:" + S + ";400:4 2 71 117 71 136 14 -15 -14 -10;864:4 2 71 117 71 136 14 -15 -14 -10;1200:10 0 60 40 -35 105 14 -15 -14 -10;1500:30 -10 69 119 69 139 62 -112 52 -104;1824:30 -10 69 119 69 139 62 -112 52 -104;2300:4 -2 83 108 84 126 24 -14 -24 -8;2784:4 -2 83 108 84 126 24 -14 -24 -8;3300:24 -14 24 94 5 112 80 -90 -10 -90;3744:24 -14 24 94 5 112 80 -90 -10 -90;4100:4 16 21 109 -35 105 6 0 -6 0;4500:4 18 21 109 -35 105 6 0 -6 0;4900:" + S,
                "0:" + S + ";500:-8 -10 160 120 -45 112 14 -8 -14 -4;950:-8 -10 160 120 -45 112 14 -8 -14 -4;1450:0 -8 90 90 -90 -90 6 0 -6 0;1900:0 -8 90 96 -90 -96 6 0 -6 0;2350:-20 -20 120 0 -60 -10 70 -20 -4 -4;2850:-20 -20 124 0 -60 -10 74 -20 -4 -4;3300:10 -10 34 150 -45 112 60 -84 -4 -10;3800:10 -10 34 150 -45 112 60 -84 -4 -10;4200:0 -8 -35 105 -45 112 6 0 -6 0;4900:" + S, "pop@0.176 pop@0.372 pop@0.568 pop@0.764");
            photo.A.Objet = "appareilphoto";

            Duo muscles = Deux("Concours de muscles", 104, "Regarde-moi ces bras !", "Amateur.", "On va dire match nul", "Aïe, une crampe…",
                "0:" + S + ";400:0 -6 90 90 -90 -90 6 0 -6 0;900:0 -6 90 98 -90 -98 6 0 -6 0;1300:0 -6 -35 105 -45 112 6 0 -6 0;1900:0 -12 -35 105 -45 112 6 0 -6 0;2300:16 -8 30 50 -30 -50 14 -15 -14 -10;2800:18 -10 24 60 -24 -60 14 -15 -14 -10;3200:0 -6 -35 105 -45 112 6 0 -6 0;3700:0 -14 -35 105 -45 112 6 0 -6 0;4100:-4 -10 110 80 -110 -80 14 -15 -14 -10;4500:-4 -10 110 90 -110 -90 14 -15 -14 -10;5000:0 6 60 70 -60 -70 6 0 -6 0;5500:" + S,
                "0:0 -6 -35 105 -45 112 6 0 -6 0;1100:0 -14 -35 105 -45 112 6 0 -6 0;1400:-6 -8 96 110 -45 112 14 -15 -14 -10;1900:-6 -8 96 120 -45 112 14 -15 -14 -10;2300:0 -6 -35 105 -45 112 6 0 -6 0;3000:0 -14 -35 105 -45 112 6 0 -6 0;3250:0 -8 168 60 -168 -60 14 -15 -14 -10;3750:0 -8 170 80 -170 -80 14 -15 -14 -10;4100:-4 -10 110 80 -110 -80 14 -15 -14 -10;4500:-4 -10 110 90 -110 -90 14 -15 -14 -10;4700:24 20 120 100 -88 112 14 -20 -14 -20;5100:26 24 110 110 -92 111 14 -20 -14 -20;5500:" + S, "pop@0.08 pop@0.26 pop@0.42 pop@0.6 aie@0.86");
            muscles.Hasard = true;

            Duo tribunal = Deux("Au tribunal", 150, "Accusé, levez-vous !", "Je suis debout, monsieur le juge", "Acquitté !", "Merci ! Je rends le gâteau",
                "0:" + S + ";300:2 -6 128 41 -35 105 6 0 -6 0;420:6 4 39 54 -35 105 6 0 -6 0;620:0 -6 137 27 -35 105 6 0 -6 0;740:6 4 39 54 -35 105 6 0 -6 0;1100:8 2 96 4 -35 105 6 0 -6 0;1600:8 2 96 4 -35 105 6 0 -6 0;2000:4 6 49 140 -35 105 6 0 -6 0;3000:4 10 49 140 -35 105 6 0 -6 0;3300:-2 -8 150 6 -35 105 6 0 -6 0;3430:10 6 33 59 -35 105 6 0 -6 0;3800:2 -6 150 10 -35 105 6 0 -6 0;4400:2 -6 150 10 -35 105 6 0 -6 0;5000:" + S,
                "0:" + S + ";500:0 -8 -35 105 -45 112 6 0 -6 0;1200:-8 -10 60 60 -60 -60 6 0 -6 0;1700:-4 -6 -6 125 -10 12 6 0 -6 0;2100:8 -6 60 70 50 76 14 -15 -14 -10;2400:4 -10 90 40 80 46 14 -15 -14 -10;2700:8 -6 60 70 50 76 14 -15 -14 -10;3000:20 -14 84 102 78 113 80 -90 -10 -90;3400:20 -14 84 102 78 113 80 -90 -10 -90;3650:" + Cr + ";3850:-6 -14 165 10 -165 -10 10 -20 -14 -20 34;4100:" + Cr + ";4300:-6 -14 165 10 -165 -10 10 -20 -14 -20 26;4550:" + Cr + ";5000:" + S, "coup@0.084 coup@0.148 coup@0.686 tada@0.76");
            tribunal.A.Objet = "maillet";

            Duo garde = Deux("Le garde qui ne bouge jamais", 96, "…", "Il paraît qu'il ne bouge jamais", "BOUH !", "Aaaah !",
                "0:0 -2 10 0 -4 0 2 0 -2 0;3600:0 -2 10 0 -4 0 2 0 -2 0;3760:30 -10 140 30 130 34 40 -46 -30 -8 0 0 12;4150:28 -10 146 24 136 28 40 -46 -30 -8 0 0 12;4450:0 -2 10 0 -4 0 2 0 -2 0;5200:0 -2 10 0 -4 0 2 0 -2 0",
                "0:" + S + ";450:8 6 -226 163 -35 105 6 0 -6 0 0 0 12;900:20 -10 96 0 -35 105 14 -15 -14 -10 0 0 18;1100:20 -10 100 -10 -35 105 14 -15 -14 -10 0 0 18;1300:20 -10 96 0 -35 105 14 -15 -14 -10 0 0 18;1600:10 10 130 120 -130 -120 14 -15 -14 -10 0 0 20;1900:-4 -10 150 20 -150 -20 8 0 -8 0 0 0 16;2200:10 10 130 120 -130 -120 14 -15 -14 -10 0 0 20;2600:0 -10 150 128 -150 -128 6 0 -6 0 0 0 18;2800:0 -10 130 100 -130 -100 6 0 -6 0 0 0 18;3000:0 -10 150 128 -150 -128 6 0 -6 0 0 0 18;3400:14 -4 -35 105 -45 112 14 -15 -14 -10 0 0 18;3780:-20 -20 150 10 -150 -10 20 -30 -20 -30 20 0 4;4050:" + Dos + ";4500:" + Dos + ";4750:" + Cr + ";5200:" + S, "pop@0.2 pop@0.34 pop@0.5 coup@0.72");
            garde.A.Objet = "bonnetgarde"; garde.Hasard = false;

            Duo pois = Deux("Au restaurant : un petit pois", 134, "La spécialité du chef !", "Enfin, je meurs de faim !", "Bon appétit !", "…C'est l'entrée ?",
                "0:0 -8 69 85 -45 112 6 0 -6 0;600:0 -8 67 80 -45 112 6 0 -6 0;1300:6 0 43 73 -45 112 6 0 -6 0 0 0 6;1600:20 4 26 51 -45 112 14 -15 -14 -10 0 0 18;2400:0 -6 -35 105 -45 112 6 0 -6 0;2700:16 2 35 66 -45 112 14 -15 -14 -10 0 0 16;3000:18 2 36 72 -45 112 14 -15 -14 -10 0 0 16;3450:0 -10 122 6 -90 -10 6 0 -6 0 0 0 6;4200:0 -10 122 6 -94 -4 6 0 -6 0 0 0 6;4700:24 8 0 80 -60 -10 6 0 -6 0;5200:34 10 -15 84 -60 -10 6 0 -6 0;5700:0 -8 69 85 -45 112 6 0 -6 0;6000:" + S,
                "0:" + assis + ";600:0 -10 38 68 24 83 70 -70 64 -66;900:0 -10 49 76 22 62 70 -70 64 -66;1200:0 -10 37 39 40 93 70 -70 64 -66;1500:0 -10 49 76 22 62 70 -70 64 -66;2200:14 -4 20 86 7 96 70 -70 64 -66;3000:14 -4 20 86 7 96 70 -70 64 -66;3400:30 -6 6 110 -16 123 70 -70 64 -66 0 0 2;4200:44 2 -2 123 -26 135 70 -70 64 -66 0 0 2;4600:44 6 -2 123 -26 135 70 -70 64 -66 0 0 2;5000:-4 10 60 70 -60 -70 70 -70 64 -66;5600:-4 12 60 74 -60 -74 70 -70 64 -66;6000:" + S, "coup@0.3 tada@0.56");
            pois.A.Objet = "petitpois"; pois.B.Objet = "chaisesimple";
        }

        // ------------------------------------------------------------ vingt-sixième fournée : instruments, gourmandises, petits objets, fête foraine, bricolage, gags, duos
        // (les accessoires sont dans Accessoires.Suite3)

        static void VingtSixieme()
        {
            // --- des gestes du haut du corps : ils se font aussi assis, à genoux, en tailleur, sur une jambe, sur une chaise ou dans le bain
            const string F = "Gestes", Q = "Quotidien";
            Osc(F, "Joue du ukulélé", "4 4 -17 114 47 66", "4 6 -11 83 45 65", 0.4, 8, "ukulele");
            Osc(F, "Joue des castagnettes", "0 -6 120 68 -212 90", "0 -4 106 80 -212 103", 0.3, 10, "castagnettes");
            Osc(F, "Tape sur des bongos", "12 10 6 52 -28 111", "12 10 -3 93 -17 73", 0.3, 10, "bongos");
            Osc(F, "Joue de la flûte de pan", "0 2 50 144 57 135", "0 4 52 128 59 119", 0.8, 5, "flutepan");
            Osc(F, "Joue du kazoo", "-2 -4 56 131 -35 105", "2 2 54 140 -35 105", 0.5, 6, "kazoo");
            Osc(F, "Joue de la clarinette", "4 8 -10 129 3 73", "6 12 -13 128 3 70", 0.9, 4, "clarinette");
            Osc(F, "Joue du tuba", "-6 -4 1 112 -11 80", "-8 -8 4 106 -7 73", 0.7, 5, "tuba");
            Osc(Q, "Croque un épi de maïs", "2 4 56 115 67 148", "2 4 57 133 98 155", 0.5, 6, "mais");
            Osc(Q, "Mange une barbe à papa", "0 0 35 101 -35 105", "6 12 32 136 -35 105", 1.0, 4, "barbeapapa");
            Osc(Q, "Épluche une orange", "6 14 -3 97 -15 101", "6 14 27 86 -15 101", 0.7, 5, "orange");
            Osc(Q, "Sirote un thé, le petit doigt levé", "0 0 13 111 -2 102", "-4 -6 52 132 6 94", 1.6, 3, "tasse");
            Osc(Q, "Mange des nouilles aux baguettes", "6 14 -1 121 -20 123", "2 4 48 136 -9 121", 0.9, 5, "bolnouilles");
            Osc(Q, "Trempe un biscuit dans son lait", "8 12 -7 95 -11 87", "0 0 53 137 5 70", 1.4, 3, "biscuitlait");
            Osc(Q, "Casse un œuf dans un bol", "10 14 -10 93 -16 78", "8 12 -8 121 -12 75", 0.8, 4, "oeufbol");
            Osc(Q, "Sale son plat avec panache", "-4 -4 110 49 -35 105", "-4 -2 93 63 -35 105", 0.5, 6, "sel");
            Osc(Q, "Croque une pomme d'amour", "0 0 36 109 -35 105", "4 8 49 140 -35 105", 1.2, 3, "pommedamour");
            Osc(Q, "Aspire un milkshake trop épais", "4 8 9 145 -35 105", "8 14 1 149 -35 105", 1.2, 3, "milkshake");
            Osc(Q, "Lit une lettre et sourit", "0 10 55 99 15 101", "-2 4 64 87 25 96", 1.6, 3, "lettre");
            Osc(Q, "Résout un cube casse-tête", "6 16 2 111 -25 133", "6 16 -3 97 -18 141", 0.4, 8, "cubecasse");
            Osc(Q, "Plie un oiseau en papier", "8 16 -6 107 -26 115", "8 16 -8 121 -19 105", 0.6, 6, "origami");
            Osc(Q, "Taille un crayon", "6 14 4 96 -15 108", "6 14 6 85 -15 108", 0.3, 10, "taillecrayon");
            Osc(Q, "Compte ses pièces d'or", "8 16 -7 95 -18 98", "8 16 6 77 -18 98", 0.5, 6, "piecesor");
            Osc(Q, "Enfile une aiguille", "-2 -2 64 103 63 116", "-2 -2 63 110 63 116", 0.9, 4, "aiguille");
            Osc(Q, "Remonte sa montre à gousset", "4 14 -3 109 -11 104", "4 14 -1 101 -11 104", 0.3, 8, "gousset");
            Osc(Q, "Mélange les cartes en cascade", "6 14 3 85 -34 112", "6 14 -7 113 -20 123", 0.6, 5, "cascade");
            Osc(Q, "Secoue des dés dans ses mains", "4 8 6 120 -4 123", "4 6 2 98 -5 99", 0.25, 10, "des");
            Osc(Q, "Enchaîne les réussites au bilboquet", "0 4 19 91 -35 105", "0 -4 39 93 -35 105", 0.9, 4, "bilboquet");
            Osc(Q, "Écrit à la plume sur un parchemin", "8 18 5 89 -6 89", "8 18 14 76 -6 89", 0.4, 8, "plumeoie");
            Osc(F, "Commissaire-priseur : « Adjugé ! »", "0 0 66 93 23 54", "6 6 9 78 10 72", 0.8, 3, "marteaujuge");
            Osc(F, "Fait les cornes du rock", "-4 -10 160 20 -35 105", "4 14 150 30 -35 105", 0.5, 6);
            Osc(F, "Applaudit comme un phoque", "4 -14 40 0 24 0", "4 -18 26 0 42 0", 0.3, 10);
            Osc(F, "Imite les pinces d'un crabe", "0 0 120 60 -120 -60", "0 0 124 40 -124 -40", 0.4, 8);
            Osc(F, "Fait la trompe d'un éléphant", "6 6 150 -140 -35 105", "6 6 150 -105 -35 105", 0.9, 4);
            Osc(F, "Tient une lanterne en papier", "0 -6 49 75 -35 105", "0 -2 48 69 -35 105", 2.0, 3, "lanternepapier");
            Osc(Q, "Allume une bougie avec une allumette", "8 14 6 77 -12 112", "8 14 0 124 -12 112", 1.4, 3, "allumette");
            Osc(F, "Agite le drapeau à damier", "-4 -8 160 10 -35 105", "-4 -6 130 30 -35 105", 0.5, 6, "damier");
            Osc(F, "Agite un drapeau blanc", "4 12 150 20 -8 12", "4 14 120 40 -8 12", 0.8, 4, "drapeaublanc");
            Osc(F, "Fait disparaître une pièce", "4 10 5 107 -7 119", "4 10 43 88 -23 107", 1.0, 4, "piecemagie");
            Osc(Q, "Écosse des petits pois", "8 18 -7 101 -19 105", "8 18 -4 93 -19 105", 0.4, 8, "pois");
            Osc(Q, "Tape un message à toute vitesse", "6 18 -2 102 -15 113", "6 18 -3 97 -13 118", 0.2, 12, "telephone");
            Osc(Q, "Fait tourner une toupie à doigt", "0 8 24 97 -35 105", "0 10 22 96 -35 105", 0.3, 10, "spinner");
            Osc(Q, "Tire sur un élastique… qui lui claque les doigts", "4 10 17 93 -20 129", "4 10 41 57 -46 141", 0.9, 4, "elastique");
            Osc(Q, "Se bat avec un emballage en plastique", "10 14 -10 111 -23 120", "14 18 -7 97 -47 126", 0.5, 6, "emballage");
            Osc(F, "Agite un bâton de pluie", "0 0 49 75 -15 107", "0 0 15 76 32 116", 1.4, 3, "batonpluie");
            Osc(F, "Joue des palmas, comme au flamenco", "-4 -8 88 93 82 104", "-4 -6 82 92 88 93", 0.3, 10);
            Osc(F, "Fait un nœud avec ses doigts", "6 16 2 111 -18 128", "6 16 -7 113 -8 127", 0.5, 6);
        }

        static void VingtSixiemeFete()
        {
            const string Q = "Quotidien";
            // --- à la fête foraine
            Route("Conduit une auto-tamponneuse", 80, 0.5, "-2 -4 27 55 14 66 70 -70 64 -66", "4 0 19 54 8 62 70 -70 64 -66 3", "autotamponneuse");
            Osc(Q, "Monte sur un cheval de bois", "0 -4 66 106 51 125 60 -60 54 -56 6", "-2 -8 67 101 52 121 60 -60 54 -56 34", 2.0, 3, "chevalbois");
            Bruite(Cles(Q, "Renverse le chamboule-tout", "0:" + S + ";300:-6 -8 -201 121 24 97 6 0 -6 0;520:10 4 85 35 -35 141 30 -20 -10 -6;700:14 6 29 83 -57 137 30 -20 -10 -6;1200:-6 -10 -35 105 -45 112 6 0 -6 0;1600:-4 -16 172 6 -172 -6 6 0 -6 0;2200:" + S, "chambouletout"), "lance@0.24 coup@0.36 tada@0.6");
            Bruite(Cles(Q, "Pêche un canard en plastique", "0:6 10 49 75 32 91 6 0 -6 0;800:8 12 48 71 31 86 6 0 -6 0;1600:6 10 49 75 32 91 6 0 -6 0;2000:10 16 45 64 29 78 6 0 -6 0;2400:-6 -10 101 68 88 95 6 0 -6 0;3000:-4 -8 108 58 -35 105 6 0 -6 0;3600:" + S, "pechecanard"), "pop@0.66 tada@0.8");
            Avec(Pas("Repart avec une peluche géante dans les bras", 14, 18, 0, 0, -4, 0, 32, 1.2), (t, p) => { p[I.Ep1] = 80; p[I.Co1] = 40; p[I.Ep2] = 70; p[I.Co2] = 50; p[I.Tete] = -10; }).Objet = "peluchegeante";
            Bruite(Cles(Q, "Lance des anneaux sur les bouteilles", "0:" + S + ";400:4 2 26 102 -35 105 6 0 -6 0;700:0 -2 27 116 -35 105 6 0 -6 0;900:6 4 64 53 -35 105 6 0 -6 0;1300:4 2 26 102 -35 105 6 0 -6 0;1600:0 -2 27 116 -35 105 6 0 -6 0;1800:6 4 64 53 -35 105 6 0 -6 0;2300:-4 -12 172 4 -35 105 6 0 -6 0;2800:" + S, "anneauxbouteilles"), "lance@0.32 rebond@0.44 lance@0.64 tada@0.78");
            Bruite(Cles(Q, "Lâche une lanterne céleste", "0:" + S + ";500:0 0 61 96 51 113 6 0 -6 0;1200:0 -10 101 69 94 89 6 0 -6 0;1800:-4 -20 121 45 113 70 6 0 -6 0;2200:-6 -30 160 10 -160 -10 6 0 -6 0;3200:-6 -36 150 30 -35 105 6 0 -6 0;4000:-4 -40 -35 105 -45 112 6 0 -6 0;4600:" + S, "lanterneciel"), "pop@0.2");

            // --- bricolage et maison
            Bruite(Cles(Q, "Pose du papier peint… qui se recolle sur lui", "0:" + S + ";500:-8 -14 115 53 101 83 6 0 -6 0;1200:-6 -10 81 77 59 103 6 0 -6 0;1700:-8 -14 115 53 101 83 6 0 -6 0;2100:-2 6 100 78 83 108 6 0 -6 0;2500:-10 10 150 40 -150 -40 6 0 -6 0;3200:6 12 130 60 -130 -60 10 -8 -10 -8;3800:0 10 120 100 -120 -100 6 0 -6 0;4400:" + S, "papierpeint"), "glisse@0.5 pop@0.86");
            Osc(Q, "Ponce une planche", "36 16 -3 82 -22 103 6 0 -6 0", "36 16 31 40 8 77 6 0 -6 0", 0.5, 8, "poncage");
            Osc(Q, "Débouche l'évier à la ventouse", "20 16 13 49 -3 73 6 0 -6 0", "28 20 1 47 -15 68 20 -30 -10 -24", 0.6, 7, "ventouse");
            Bruite(Cles(Q, "Fait pousser un tournesol plus grand que lui", "0:" + S + ";400:14 16 22 89 -35 105 6 0 -6 0;1600:14 18 19 81 -35 105 6 0 -6 0;2200:-6 -20 -35 105 -45 112 6 0 -6 0;3000:-10 -34 -35 105 -45 112 6 0 -6 0;3600:-8 -30 150 30 -150 -30 6 0 -6 0;4200:" + S, "tournesol"), "pop@0.5 tada@0.84");
            Osc(Q, "Modèle un vase au tour de potier", "20 20 13 86 -12 105 80 -80 74 -76 8", "22 24 15 103 -11 124 80 -80 74 -76 8", 0.9, 5, "tourpotier");

            // --- sport
            Bruite(Cles("Sport", "Saut en hauteur, le dos au-dessus de la barre", "0:" + S + ";350:10 0 -30 40 30 40 40 -60 -20 -20;600:-20 -10 160 10 -160 -10 30 -40 -10 -30 40 -30;850:-10 -40 170 0 -170 0 40 -100 40 -100 70 -100;1150:0 10 25 5 28 -5 15 0 12 0 14 -75;1600:0 10 25 5 28 -5 15 0 12 0 14 -75;1900:22 5 -30 25 -40 25 62 -112 52 -104 14;2300:" + S, "barresaut"), "saut@0.22 rebond@0.5 tada@0.75");
            Bruite(Cles("Sport", "Le trou en un, puis la danse de la victoire", "0:" + S + ";400:20 20 -24 102 -33 100 10 -10 -10 -6;900:18 18 -105 113 -100 97 10 -10 -10 -6;1150:22 24 -8 86 -18 87 10 -10 -10 -6;1400:10 10 60 57 45 78 10 -10 -10 -6;2000:0 -10 67 53 53 76 6 0 -6 0;2400:-6 -16 -35 105 -45 112 6 0 -6 0;2700:-6 -10 150 20 40 100 30 -50 -10 0 10;2900:6 -10 40 100 150 20 -10 0 30 -50 10;3100:-6 -10 150 20 40 100 30 -50 -10 0 10;3300:6 -10 40 100 150 20 -10 0 30 -50 10;3700:" + S, "trouenun"), "coup@0.31 pop@0.55 tada@0.62");
            Bruite(Cles("Sport", "Bowling : la boule lui reste collée aux doigts", "0:" + S + ";400:4 0 -5 99 -15 120 6 0 -6 0;900:10 6 -82 57 -35 142 20 -20 -20 -10;1300:30 20 13 37 -66 141 70 -90 -20 -10;1500:40 24 -3 54 -96 122 70 -90 -30 -10 0 0 10;1700:0 0 165 20 170 10 -15 0 -12 0 0 75 40;2300:0 0 165 20 170 10 -15 0 -12 0 0 75 70;2800:22 5 -64 107 -66 95 62 -112 52 -104 0 0 30;3300:0 -6 -26 102 -35 105 6 0 -6 0 0 0 10;3800:" + S, "bowlingcolle"), "swish@0.35 glisse@0.45");
            Avec(Pas("Patinage de vitesse", 30, 40, 0, 0, 40, 0, 200, 0.8, 0, 50), (t, p) => { double s = Math.Sin(2 * Math.PI * t); p[I.Ep1] = -60; p[I.Co1] = -60; p[I.Ep2] = 60 * s; p[I.Co2] = 20; p[I.Tete] = -24; });

            // --- les petits malheurs de tous les jours
            Bruite(Cles(Q, "Tire une porte marquée « Poussez »", "0:" + S + ";400:0 0 37 64 -35 105 6 0 -6 0;700:-14 -6 42 62 -35 105 20 -10 -20 -10;1000:0 0 37 64 -35 105 6 0 -6 0;1300:-14 -6 42 62 -35 105 20 -10 -20 -10;1600:0 0 37 64 -35 105 6 0 -6 0;1900:-18 -10 45 60 -60 20 20 -10 -30 -10;2400:0 14 150 130 -35 105 6 0 -6 0;3000:0 16 150 115 -35 105 6 0 -6 0;3400:10 4 43 61 -35 105 6 0 -6 0;3700:16 6 53 52 32 81 20 -10 -20 -10;4300:" + S, "portepousser"), "coup@0.16 coup@0.3 coup@0.44 pop@0.86");
            Bruite(Cles(Q, "Glisse sur une savonnette", "0:" + S + ";300:4 0 30 10 -30 10 30 -10 -20 -10;600:-4 0 -30 10 30 10 -20 -10 30 -10;800:-30 -20 150 20 -150 -20 90 0 40 -20 30 -40;1000:-20 -10 170 0 -170 0 100 0 80 0 40 -80;1200:0 10 25 5 28 -5 15 0 12 0 0 -75;1800:0 10 25 5 28 -5 15 0 12 0 0 -75;2200:" + Cr + ";2700:" + S, "savonnette"), "glisse@0.3 coup@0.44");
            Bruite(Cles("Émotions", "Éternue si fort qu'il recule de trois pas", "0:" + S + ";500:-10 -20 40 120 -10 12 6 0 -6 0;900:-16 -28 40 125 -10 12 6 0 -6 0;1200:-20 -34 40 130 -10 12 6 0 -6 0 4;1350:30 26 60 60 -60 -60 10 -10 -10 -10;1650:-10 -8 120 40 -120 -40 20 -30 -20 -10 6 0 -24;1950:-14 -10 120 40 -120 -40 -10 -20 30 -40 0 0 -40;2250:-10 -6 120 40 -120 -40 20 -30 -20 -10 4 0 -56;2900:" + S + " 0 0 -56;3400:0 0 10 12 -10 12 20 -10 -20 -10 0 0 -28;3900:" + S, "atchoum"), "coup@0.35");
            Bruite(Cles(Q, "Court après son bus… qui repart sans lui", "0:" + S + ";300:20 0 90 60 -60 30 50 -80 -30 -40;600:20 0 -60 30 90 60 -30 -40 50 -80;900:20 0 90 60 -60 30 50 -80 -30 -40;1200:20 0 -60 30 90 60 -30 -40 50 -80;1500:20 0 90 60 -60 30 50 -80 -30 -40;1800:10 -10 91 48 -35 105 6 0 -6 0;2400:6 -10 81 55 -35 105 6 0 -6 0;2900:30 30 20 10 -20 10 10 -10 -10 -10;3600:30 34 16 8 -16 8 10 -10 -10 -10;4100:" + S, "busdepart"), "pop@0.36");
            Bruite(Cles(Q, "Gonfle un matelas à la bouche, puis s'écroule dessus", "0:" + S + ";400:" + Cr + ";800:30 30 14 125 -10 115 62 -112 52 -104;1400:30 24 14 125 -10 115 62 -112 52 -104;2000:34 34 13 134 -17 124 62 -112 52 -104;2600:30 22 14 125 -10 115 62 -112 52 -104;3200:40 40 17 145 -25 137 62 -112 52 -104;3700:0 0 165 20 170 10 -15 0 -12 0 12 75 40;4700:0 0 165 20 170 10 -15 0 -12 0 12 75 40;5200:" + Cr + ";5700:" + S, "matelas"), "rebond@0.66");
            Bruite(Cles(Q, "S'assoit sur sa valise pour la fermer", "0:" + S + ";500:10 10 20 30 -10 30 80 -80 74 -76 30;900:10 10 20 30 -10 30 80 -80 74 -76 22;1300:10 10 20 30 -10 30 80 -80 74 -76 30;1700:10 10 20 30 -10 30 80 -80 74 -76 22;2100:40 30 19 18 14 15 80 -80 74 -76 22;2900:40 30 -42 43 -28 6 80 -80 74 -76 22;3300:-6 -10 150 30 -35 105 80 -80 74 -76 22;3700:-10 -24 120 40 -120 -40 80 -80 74 -76 26;4300:" + S, "valisepleine"), "rebond@0.17 rebond@0.35 glisse@0.55 pop@0.84");
            Bruite(Cles(Q, "Ouvre un paquet de chips… qui explose", "0:" + S + ";500:10 10 0 114 -20 130 6 0 -6 0;900:14 14 -5 108 -48 138 6 0 -6 0;1200:16 16 2 96 -70 136 6 0 -6 0;1350:-16 -20 130 60 -130 -60 10 -10 -10 -10;1700:-10 -14 120 40 -120 -40 6 0 -6 0;2400:50 30 -18 61 -35 105 40 -60 -20 -30;2900:0 4 53 137 -35 105 6 0 -6 0;3400:" + S, "chips"), "pop@0.38");
            Bruite(Cles(Q, "Se cogne le petit orteil contre la commode", "0:" + S + ";300:4 0 30 10 -30 10 30 -10 -20 -10;600:-4 0 -30 10 30 10 -20 -10 30 -10;800:4 4 30 10 -30 10 34 -6 -20 -10;950:-10 -20 140 40 -140 -40 60 -90 -4 -6 4;1300:20 20 -19 72 -24 67 100 -130 -4 -6 10;1600:20 20 -23 82 -29 77 100 -130 -4 -6 2;1900:20 20 -19 72 -24 67 100 -130 -4 -6 10;2200:20 20 -23 82 -29 77 100 -130 -4 -6 2;2600:0 -10 30 40 -30 40 30 -60 -6 -4;3200:" + S, "commode"), "coup@0.27 aie@0.3");
            Bruite(Cles(Q, "Sa tartine tombe côté confiture", "0:" + S + ";400:8 14 2 105 -13 106 6 0 -6 0;800:8 14 12 88 -13 106 6 0 -6 0;1200:8 14 -4 111 -13 106 6 0 -6 0;1500:4 4 26 102 -35 105 6 0 -6 0;1700:20 30 2 118 -35 105 6 0 -6 0;2300:30 40 -60 128 -10 12 6 0 -6 0;2900:0 10 125 140 -125 -140 6 0 -6 0;3500:" + S, "tartine"), "glisse@0.5 coup@0.62");
            Bruite(Cles(Q, "Marche sur une petite brique de jeu et sautille de douleur", "0:" + S + ";300:4 0 30 10 -30 10 30 -10 -20 -10;600:-4 0 -30 10 30 10 -20 -10 30 -10;750:4 0 30 10 -30 10 16 0 -20 -10;900:-20 -30 160 20 -160 -20 60 -100 -6 -4 16;1150:-10 -20 150 40 -150 -40 70 -110 -6 -4 4;1400:-20 -30 160 20 -160 -20 60 -100 -6 -4 18;1650:-10 -20 150 40 -150 -40 70 -110 -6 -4 4;1900:-20 -30 160 20 -160 -20 60 -100 -6 -4 18;2300:20 20 -30 105 -39 102 100 -130 -4 -6;2800:" + S, "brique"), "aie@0.3 rebond@0.5 rebond@0.68");
            Bruite(Cles(Q, "Ouvre une boisson pétillante… qui l'arrose", "0:" + S + ";400:4 6 14 104 -35 105 6 0 -6 0;600:4 6 21 57 -35 105 6 0 -6 0;800:4 6 41 111 -35 105 6 0 -6 0;1000:4 6 21 57 -35 105 6 0 -6 0;1200:4 6 41 111 -35 105 6 0 -6 0;1500:6 10 14 111 7 127 6 0 -6 0;1700:-20 -30 72 45 120 40 -10 0 -20 0;2400:-24 -34 76 40 120 60 -10 0 -20 0;2800:0 10 7 105 120 140 6 0 -6 0;3400:4 14 125 140 -125 -140 6 0 -6 0;3900:" + S, "soda"), "pop@0.4 glisse@0.45");

            // --- comme les animaux
            Osc("Gestes", "Imite un paon qui fait la roue", "-10 -10 160 20 -160 -20 6 0 -6 0", "-12 -14 170 10 -170 -10 6 0 -6 0", 0.4, 6, "plumespaon");
            Avec(Pas("Marche comme un héron, à grands pas lents", 30, 100, 0, 0, 10, 0, 40, 1.8), (t, p) => { p[I.Ep1] = -40; p[I.Co1] = -60; p[I.Ep2] = -44; p[I.Co2] = -56; p[I.Tete] = 10 * Math.Sin(4 * Math.PI * t); });
            Osc("Danses", "Ondule comme un poulpe", "0 -6 120 -60 -120 60 20 -30 -20 -30", "0 6 60 60 -60 -60 12 -10 -12 -10", 1.0, 4);

            // --- en route
            Route("Livre des pizzas en scooter", 150, 0.6, "4 -4 16 91 3 101 60 -50 54 -46 4", "6 -2 13 86 0 94 60 -50 54 -46 6", "scooterpizza");
            Route("Pilote une soucoupe volante", 110, 1.2, "0 -4 16 63 5 70 6 0 -6 0 40", "4 0 11 70 0 76 6 0 -6 0 52", "soucoupepilote");
        }

        // À deux (vingt-sixième fournée) : l'autre est en face ; ce qui se touche est visé au même endroit des deux côtés.
        static void VingtSixiemeDuos()
        {
            Duo polochons = Deux("Bataille de polochons", 76, "Bataille de polochons !", "Tu vas voir !", "J'ai des plumes partout", "Revanche demain ?",
                "0:" + S + ";300:-6 -10 150 20 -35 105 6 0 -6 0;600:20 6 106 32 -35 105 30 -30 -20 -10 0 0 10;900:" + S + ";1300:" + G + ";1500:-20 -20 120 40 -120 -40 10 -10 -10 -10 0 0 -6;1800:" + S + ";2050:-6 -10 150 20 -35 105 6 0 -6 0;2300:20 6 106 32 -35 105 30 -30 -20 -10 0 0 10;2600:" + S + ";3000:" + G + ";3150:-24 -24 130 40 -130 -40 10 -10 -10 -10 0 0 -8;3400:0 10 25 5 28 -5 15 0 12 0 0 -75 -20;3900:0 10 25 5 28 -5 15 0 12 0 0 -75 -20;4300:" + Cr + ";4800:" + S,
                "0:" + S + ";300:" + G + ";600:-20 -20 120 40 -120 -40 10 -10 -10 -10 0 0 -6;900:" + S + ";1250:-6 -10 150 20 -35 105 6 0 -6 0;1500:20 6 106 32 -35 105 30 -30 -20 -10 0 0 10;1800:" + S + ";2100:" + G + ";2300:-20 -20 120 40 -120 -40 10 -10 -10 -10 0 0 -6;2600:" + S + ";2900:-8 -14 160 20 -35 105 6 0 -6 0;3150:26 10 85 76 -35 105 40 -40 -20 -10 0 0 16;3500:4 10 -35 105 -45 112 6 0 -6 0;3900:-4 -16 -35 105 -45 112 6 0 -6 0;4300:0 4 -35 105 -45 112 6 0 -6 0;4800:" + S, "swish@0.12 coup@0.13 swish@0.3 coup@0.31 swish@0.47 coup@0.48 swish@0.64 coup@0.66 rebond@0.71");
            polochons.A.Objet = "oreillerplumes"; polochons.B.Objet = "oreiller"; polochons.Hasard = true;

            Duo badminton = Deux("Échange de badminton", 160, "À toi !", "Facile !", "Smash !", "Il était dehors !",
                "0:" + G + ";300:-6 -10 160 -20 -35 105 6 0 -6 0;500:10 0 120 30 -35 105 6 0 -6 0;800:" + G + ";2300:-6 -10 160 -20 -35 105 6 0 -6 0;2500:10 0 120 30 -35 105 6 0 -6 0;2800:" + G + ";4000:-10 -14 170 -30 -35 105 10 -14 -14 -10 16;4300:24 6 110 20 -35 105 20 -20 -10 -10 4;4700:" + G + ";5000:-6 -12 172 4 -172 -4 6 0 -6 0;5400:" + S,
                "0:" + G + ";1300:-6 -10 160 -20 -35 105 6 0 -6 0;1500:10 0 120 30 -35 105 6 0 -6 0;1800:" + G + ";3300:-6 -10 160 -20 -35 105 6 0 -6 0;3500:10 0 120 30 -35 105 6 0 -6 0;3800:" + G + ";4400:24 10 130 30 -40 -10 60 -80 -10 -10;4700:30 30 60 40 -60 -40 60 -80 -10 -10;5100:0 20 -35 105 -45 112 6 0 -6 0;5400:" + S, "swish@0.09 swish@0.28 swish@0.46 swish@0.65 coup@0.8 rebond@0.87 tada@0.93");
            badminton.A.Objet = "badmintonduo"; badminton.B.Objet = "raquette"; badminton.Hasard = true;

            Duo tope = Deux("Se tapent dans la main… et se ratent", 70, "Tope là !", "Euh… là ?", "Enfin !", "On s'entraîne demain ?",
                "0:" + S + ";400:-4 -8 150 20 -35 105 6 0 -6 0;700:10 -4 114 62 -35 105 6 0 -6 0 0 0 10;1100:" + S + ";1500:0 10 -35 105 -45 112 6 0 -6 0;1800:-4 -6 39 61 -35 105 6 0 -6 0;2100:10 4 25 122 -35 105 6 0 -6 0 0 0 10;2500:" + S + ";2900:-4 -8 150 20 -35 105 6 0 -6 0;3200:10 -4 130 6 -35 105 6 0 -6 0;3500:-6 -14 -35 105 -45 112 6 0 -6 0;4000:" + S,
                "0:" + S + ";400:-4 -6 39 61 -35 105 6 0 -6 0;700:10 4 25 122 -35 105 6 0 -6 0 0 0 10;1100:" + S + ";1500:0 10 -35 105 -45 112 6 0 -6 0;1800:-4 -8 150 20 -35 105 6 0 -6 0;2100:10 -4 114 62 -35 105 6 0 -6 0 0 0 10;2500:" + S + ";2900:-4 -8 150 20 -35 105 6 0 -6 0;3200:10 -4 130 6 -35 105 6 0 -6 0;3500:-6 -14 -35 105 -45 112 6 0 -6 0;4000:" + S, "swish@0.17 swish@0.52 pop@0.8 tada@0.85");

            const string serre1 = "0 0 41 26 -35 105 6 0 -6 0", serre2 = "0 4 37 64 -35 105 6 0 -6 0";
            string serre = "0:" + S + ";";
            for (int i = 0; i <= 12; i++) serre += (400 + 250 * i) + ":" + (i % 2 == 0 ? serre1 : serre2) + ";";
            Deux("Se serrent la main… beaucoup trop longtemps", 60, "Enchanté !", "Enchanté !", "…", "Bon. Au revoir.",
                serre + "3800:0 -10 36 47 -35 105 6 0 -6 0;4300:0 10 36 47 -35 105 6 0 -6 0;4700:-4 -6 60 30 -35 105 6 0 -6 0;5000:0 0 30 20 -35 105 6 0 -6 0;5400:" + S,
                serre + "3800:0 10 36 47 -35 105 6 0 -6 0;4300:0 -10 36 47 -35 105 6 0 -6 0;4700:-4 -6 60 30 -35 105 6 0 -6 0;5000:0 0 30 20 -35 105 6 0 -6 0;5400:" + S, "pop@0.08 note@0.5");

            Duo pizza = Deux("Se disputent la dernière part de pizza", 90, "C'est la mienne !", "Non, la mienne !", "Moitié-moitié ?", "Ça me va.",
                "0:" + S + ";400:10 10 65 6 61 6 6 0 -6 0;800:-4 0 47 36 31 56 30 -10 10 -6 0 0 4;1300:-8 -4 55 27 36 52 34 -10 14 -6;1800:-4 0 47 36 31 56 30 -10 10 -6 0 0 3;2300:-10 -6 58 20 38 49 36 -10 16 -6;2600:-12 -10 54 22 35 48 38 -10 18 -6;2700:-30 -20 140 40 -140 -40 30 -10 -30 -10 0 0 -8;3100:" + S + ";3500:0 0 53 137 -35 105 6 0 -6 0;4000:4 6 51 145 -35 105 6 0 -6 0;4400:" + S,
                "0:" + S + ";400:10 10 65 6 61 6 6 0 -6 0;800:-4 0 47 36 31 56 30 -10 10 -6 0 0 4;1300:-8 -4 55 27 36 52 34 -10 14 -6;1800:-4 0 47 36 31 56 30 -10 10 -6 0 0 3;2300:-10 -6 58 20 38 49 36 -10 16 -6;2600:-12 -10 54 22 35 48 38 -10 18 -6;2700:-30 -20 140 40 -140 -40 30 -10 -30 -10 0 0 -14;3100:" + S + ";3500:0 0 53 137 -35 105 6 0 -6 0;4000:4 6 51 145 -35 105 6 0 -6 0;4400:" + S, "glisse@0.2 glisse@0.4 pop@0.61 tada@0.8");
            pizza.A.Objet = "pizzaduo"; pizza.B.Objet = "pizzamoitie";


            Duo frisbee = Deux("Se lancent un frisbee", 150, "Attrape !", "Envoie !", "Encore une ?", "Bien rattrapé !",
                "0:" + S + ";400:-6 -4 -114 151 -35 105 6 0 -6 0;700:10 4 60 57 -35 105 6 0 -6 0;1000:" + S + ";2400:" + S + ";2700:-10 -14 106 6 -35 105 6 0 -6 0 14;2900:-10 -14 88 6 -35 105 6 0 -6 0 30;3200:-4 -8 82 59 -35 105 6 0 -6 0 6;3500:" + S + ";3800:-6 -10 -35 105 -45 112 6 0 -6 0;4300:0 0 150 20 -10 12 6 0 -6 0;4800:" + S,
                "0:" + S + ";1400:-4 -4 93 6 -35 105 6 0 -6 0;1700:0 0 79 35 -35 105 6 0 -6 0;2000:-6 -4 -114 151 -35 105 6 0 -6 0;2300:10 4 60 57 -35 105 6 0 -6 0;2600:" + S + ";3100:0 -10 150 30 -150 -30 6 0 -6 0;3600:" + S + ";4800:" + S, "swish@0.15 pop@0.35 swish@0.48 pop@0.6 tada@0.75");
            frisbee.A.Objet = "frisbeeduo"; frisbee.B.Objet = "frisbeemain"; frisbee.Hasard = true;

            Deux("Guerre des chatouilles", 44, "Guili-guili !", "Non, pas les chatouilles !", "Je suis le roi des chatouilles !", "J'en peux plus !",
                "0:" + S + ";300:10 6 14 86 2 82 6 0 -6 0;600:14 8 18 71 8 64 6 0 -6 0;900:10 6 14 86 2 82 6 0 -6 0;1200:14 8 18 71 8 64 6 0 -6 0;1500:" + S + ";1800:-14 -16 60 100 -60 -100 20 -30 -20 -30;2100:-8 -10 50 110 -50 -110 -10 -20 30 -40 0 0 -6;2400:-14 -16 60 100 -60 -100 20 -30 -20 -30;2700:-8 -10 50 110 -50 -110 -10 -20 30 -40 0 0 -6;3000:10 6 14 86 2 82 6 0 -6 0;3300:14 8 18 71 8 64 6 0 -6 0;3600:-6 -14 -35 105 -45 112 6 0 -6 0;4400:" + S,
                "0:" + S + ";300:-14 -16 60 100 -60 -100 20 -30 -20 -30;600:-8 -10 50 110 -50 -110 -10 -20 30 -40 0 0 -6;900:-14 -16 60 100 -60 -100 20 -30 -20 -30;1200:-8 -10 50 110 -50 -110 -10 -20 30 -40 0 0 -6;1500:" + S + ";1800:10 6 14 86 2 82 6 0 -6 0;2100:14 8 18 71 8 64 6 0 -6 0;2400:10 6 14 86 2 82 6 0 -6 0;2700:14 8 18 71 8 64 6 0 -6 0;3000:-14 -16 60 100 -60 -100 20 -30 -20 -30;3300:-8 -10 50 110 -50 -110 -10 -20 30 -40 0 0 -6;3600:-6 -14 -35 105 -45 112 6 0 -6 0;4400:" + S, "pop@0.1 pop@0.24 pop@0.45 pop@0.59 tada@0.82");

            // un, deux, trois, soleil : il avance quand l'autre a les yeux cachés, se fige… et retourne au départ, pris à bouger
            Deux("Un, deux, trois, soleil !", 150, "Un, deux, trois… soleil !", "Je ne bouge plus !", "Je t'ai vu bouger !", "Même pas vrai !",
                "0:" + S + ";300:0 -6 130 120 -130 -120 6 0 -6 0;1700:0 -6 130 120 -130 -120 6 0 -6 0;1900:0 2 30 20 -30 20 6 0 -6 0;2800:0 2 30 20 -30 20 6 0 -6 0;3000:0 -6 130 120 -130 -120 6 0 -6 0;4400:0 -6 130 120 -130 -120 6 0 -6 0;4600:0 2 30 20 -30 20 6 0 -6 0;5000:0 2 30 20 -30 20 6 0 -6 0;5200:6 -4 75 59 -35 105 6 0 -6 0;5900:6 -4 75 59 -35 105 6 0 -6 0;6200:0 4 -35 105 -45 112 6 0 -6 0;6700:" + S,
                "0:" + S + ";300:" + S + ";550:4 0 30 10 -30 10 24 -10 -20 -10 0 0 10;800:4 0 -30 10 30 10 -20 -10 24 -10 0 0 20;1050:4 0 30 10 -30 10 24 -10 -20 -10 0 0 30;1300:4 0 -30 10 30 10 -20 -10 24 -10 0 0 40;1600:" + S + " 0 0 40;1900:6 -6 160 20 -30 40 50 -90 -4 0 0 0 40;2800:6 -6 160 20 -30 40 50 -90 -4 0 0 0 40;3000:" + S + " 0 0 40;3250:4 0 30 10 -30 10 24 -10 -20 -10 0 0 50;3500:4 0 -30 10 30 10 -20 -10 24 -10 0 0 60;3750:4 0 30 10 -30 10 24 -10 -20 -10 0 0 70;4000:4 0 -30 10 30 10 -20 -10 24 -10 0 0 80;4400:" + S + " 0 0 80;4600:-6 4 -150 20 120 60 -4 0 60 -100 0 0 80;4800:4 -4 -140 30 130 50 -4 0 70 -90 0 0 80;5000:-8 6 -150 20 120 60 -4 0 60 -100 0 0 80;5200:0 10 40 110 -40 -110 6 0 -6 0 0 0 80;5600:4 10 30 10 -30 10 24 -10 -20 -10 0 0 64;5900:4 10 -30 10 30 10 -20 -10 24 -10 0 0 44;6200:4 10 30 10 -30 10 24 -10 -20 -10 0 0 24;6500:4 10 -30 10 30 10 -20 -10 24 -10 0 0 6;6700:" + S, "note@0.05 pop@0.28 note@0.45 pop@0.69 tada@0.78");
        }

        // Vingt-septième fournée : rien que des mouvements uniques (aucune combinaison, aucun geste « haut du corps » multiplié par les postures)
        static void VingtSeptieme()
        {
            const string Da = "Danses", Co = "Combat", Ac = "Acrobaties";
            // --- danses
            Osc(Da, "Fait le floss", "-8 0 30 0 40 0 8 0 -4 0 0 0 4", "8 0 -30 0 -40 0 4 0 -8 0 0 0 -4", 0.42, 8);
            Cles(Da, "Fait la chenille par terre", "0:" + S + ";350:" + Cr + ";650:" + Planche + ";950:-20 -24 150 -50 150 -50 -10 0 -10 0 0 84;1250:30 10 110 10 110 10 30 -50 30 -50 0 62 2;1550:-20 -24 150 -50 150 -50 -10 0 -10 0 0 84 4;1850:30 10 110 10 110 10 30 -50 30 -50 0 62 4;2150:-20 -24 150 -50 150 -50 -10 0 -10 0 0 84 2;2500:" + Planche + ";2900:" + Cr + ";3300:" + S);
            Osc(Da, "Danse la lambada", "-8 -6 160 30 -160 -30 24 -26 -2 -8 0 0 -4", "8 4 150 10 -150 -10 -2 -8 24 -26 0 0 4", 0.8, 5);
            Osc(Da, "Danse le reggae", "6 8 60 70 -30 50 14 -20 -4 -10", "-2 -4 20 30 -50 80 4 -4 -10 -12", 0.6, 7);
            Cles(Da, "Danse la gavotte", "0:" + S + ";300:0 -6 40 70 -40 70 40 0 -6 0 6;600:0 -2 40 70 -40 70 6 0 -6 0;900:0 -6 40 70 -40 70 6 0 -40 0 6;1200:0 -2 40 70 -40 70 6 0 -6 0;1600:12 14 70 80 -30 30 20 -20 -10 -10;2000:0 -2 40 70 -40 70 6 0 -6 0;2300:" + S);
            Cles(Da, "Danse le waacking, les bras en fouet", "0:" + S + ";150:0 -4 175 -60 -35 105 6 0 -6 0;300:0 0 110 90 -35 105 6 0 -6 0;450:0 -4 175 -60 -35 105 6 0 -6 0;600:0 0 -35 105 -175 60 6 0 -6 0;750:0 0 -35 105 -110 -90 6 0 -6 0;900:0 -4 -35 105 -175 60 6 0 -6 0;1100:-4 -10 170 10 -170 -10 6 0 -6 0;1300:6 6 120 -100 -120 100 20 0 -20 0;1500:0 -6 175 -60 -175 60 20 0 -20 0;1700:0 0 40 120 -40 -120 6 0 -6 0;1900:" + S);
            Cles(Da, "Danse la farandole, en tenant des mains invisibles", "0:0 0 80 10 -60 0 6 0 -6 0;300:0 -4 80 10 -60 0 40 -30 -6 0 6 0 6;600:0 0 80 10 -60 0 6 0 -20 -10 0 0 12;900:0 -4 80 10 -60 0 40 -30 -6 0 6 0 18;1200:0 0 80 10 -60 0 6 0 -20 -10 0 0 24;1500:0 -4 80 10 -60 0 -6 0 30 -30 6 0 18;1800:0 0 80 10 -60 0 20 -10 -6 0 0 0 12;2100:0 -4 80 10 -60 0 -6 0 30 -30 6 0 6;2400:0 0 80 10 -60 0 6 0 -6 0");
            Osc(Da, "Danse la java, joue contre joue", "4 6 60 70 100 40 12 -8 -4 0 0 0 4", "-2 -2 60 70 100 40 2 0 -12 -8 0 0 -4", 0.8, 5);
            Cles(Da, "Danse la mazurka, en claquant des talons", "0:" + S + ";300:0 -6 -35 105 -150 -20 6 0 -6 0;500:-4 -10 -35 105 -150 -20 20 -40 14 -40 18;700:0 -6 -35 105 -150 -20 6 0 -6 0;1000:4 0 -35 105 -150 -20 40 -20 -6 0;1300:0 -6 -35 105 -150 -20 6 0 -6 0;1500:-4 -10 -35 105 -150 -20 20 -40 14 -40 18;1700:0 -6 -35 105 -150 -20 6 0 -6 0;2000:" + S);
            Cles(Da, "Danse le quadrille, en saluant ses partenaires", "0:" + S + ";400:0 0 40 30 -40 30 30 0 -6 0 0 0 8;800:0 0 40 30 -40 30 6 0 -6 0 0 0 16;1200:24 20 60 40 -60 40 20 -20 -10 -6 0 0 16;1600:0 0 40 30 -40 30 -20 0 6 0 0 0 8;2000:0 0 40 30 -40 30 6 0 -6 0;2400:24 20 60 40 -60 40 20 -20 -10 -6;2800:" + S);
            Cles(Da, "Danse le fandango, les bras en couronne", "0:" + S + ";300:-4 -8 160 -60 -160 60 6 0 -6 0;500:-4 -8 160 -60 -160 60 40 -60 -6 0;700:-4 -8 160 -60 -160 60 6 0 -6 0;900:-4 -8 160 -60 -160 60 -6 0 40 -60;1100:-4 -8 160 -60 -160 60 6 0 -6 0;1300:-2 -6 -160 60 160 -60 6 0 -6 0;1500:-4 -8 160 -60 -160 60 6 0 -6 0;1700:-2 -6 -160 60 160 -60 20 -30 -10 0 4;1900:-4 -8 160 -60 -160 60 6 0 -6 0;2300:" + S);
            Osc(Da, "Danse la sardane, les mains levées", "0 -4 130 -20 -130 20 20 0 -6 0", "0 -4 130 -20 -130 20 -6 0 20 0", 0.9, 5);
            Cles(Da, "Danse la polonaise, à pas solennels", "0:" + S + ";500:4 -4 120 0 -35 105 30 -40 -10 -10 0 0 6;900:0 -8 120 0 -35 105 6 0 -6 0 4 0 10;1400:4 -4 120 0 -35 105 -10 -10 30 -40 0 0 16;1800:0 -8 120 0 -35 105 6 0 -6 0 4 0 20;2300:4 -4 120 0 -35 105 30 -40 -10 -10 0 0 14;2700:0 -8 120 0 -35 105 6 0 -6 0 4 0 8;3200:" + S);
            Osc(Da, "Danse la cumbia, une main au-dessus de la tête", "0 -6 175 0 -35 105 20 -20 -6 0 0 0 -4", "0 -6 175 0 -35 105 6 0 20 -20 0 0 4", 0.7, 6);
            Osc(Da, "Danse le dougie, penché en arrière", "-12 -10 30 20 -40 30 16 -20 -4 -6 0 0 -2", "-16 -14 -20 30 20 20 4 -6 16 -20 0 0 2", 0.55, 7);
            Cles(Da, "Danse le jitterbug, en lançant les jambes", "0:" + S + ";200:0 0 80 60 -60 60 70 0 -6 0 4;400:0 0 40 60 -40 60 6 0 -6 0;600:0 0 -60 60 80 60 -6 0 70 0 4;800:0 0 40 60 -40 60 6 0 -6 0;1000:-6 -8 150 20 -150 -20 40 -60 30 -50 20;1300:0 0 40 60 -40 60 6 0 -6 0;1500:0 0 80 60 -60 60 70 0 -6 0 4;1700:" + S);
            Cles(Da, "Danse le kathak, en tournoyant", "0:" + S + ";300:0 -4 90 0 -90 0 6 0 -6 0;500:0 -4 90 0 -90 0 20 -30 -6 0;650:0 -4 90 0 -90 0 6 0 -6 0;800:0 -4 -90 0 90 0 6 0 -6 0;950:0 -4 90 0 -90 0 6 0 -6 0;1100:0 -4 -90 0 90 0 6 0 -6 0;1250:0 -4 90 0 -90 0 6 0 -6 0;1400:0 -4 -90 0 90 0 6 0 -6 0;1700:0 -8 160 40 -40 100 6 0 -20 -10;2000:0 -8 160 40 -40 100 6 0 -20 -10;2300:" + S);
            Cles(Da, "Danse la hora, les bras sur des épaules invisibles", "0:" + S + ";300:0 0 90 40 -90 -40 30 0 -6 0 0 0 4;600:0 0 90 40 -90 -40 -6 0 -20 0 0 0 8;900:0 0 90 40 -90 -40 40 -40 -6 0 6 0 8;1200:0 0 90 40 -90 -40 -6 0 30 0 0 0 4;1500:0 0 90 40 -90 -40 6 0 -6 0;1800:0 0 90 40 -90 -40 -6 0 40 -40 6;2100:" + S);
            Osc(Da, "Danse la house, le torse qui ondule", "12 10 30 50 -20 50 16 -24 -4 -8 0 0 2", "-6 -6 10 30 -30 30 4 -4 -16 -20 2 0 -2", 0.4, 10);
            Osc(Da, "Danse du cygne, sur la pointe des pieds", "0 -6 100 -30 -100 30 4 0 -4 0 3", "0 -4 80 30 -80 -30 -4 0 4 0 4", 1.2, 4);
            Osc(Da, "Danse le bhangra, les épaules qui sautent", "0 -6 160 -30 -160 30 60 -80 -6 0 6", "0 -2 140 -10 -140 10 6 0 -6 0", 0.5, 8);
            Cles(Da, "Danse comme un pantin désarticulé", "0:" + S + ";250:10 20 40 -60 -30 90 30 -40 -10 0;500:-10 -20 -40 80 50 -70 -10 0 30 -50 2;750:14 30 120 -100 -20 -10 10 -20 0 -30;1000:-6 -24 -20 -10 130 90 0 -30 20 -10 4;1250:20 10 60 120 -60 -120 40 -70 30 -60;1500:-10 20 30 -80 -40 80 -10 0 30 -50 2;1800:" + S);
            Osc(Da, "Danse le mashed potato", "6 4 40 60 -40 60 20 -30 -6 0", "6 4 -10 60 10 60 -6 0 20 -30", 0.36, 10);
            Osc(Da, "Danse le pony, en sautillant d'un pied sur l'autre", "4 0 50 80 40 90 50 -70 -6 0 4", "4 0 40 90 50 80 -6 0 50 -70 2", 0.4, 10);
            Osc(Da, "Danse le watusi, les bras en vagues", "0 -4 130 40 -40 60 14 -20 -4 -8", "0 -4 40 60 -130 -40 -4 -8 14 -20", 0.6, 7);
            Bruite(Cles(Da, "Danse le hand jive, en frappant ses mains", "0:6 6 30 60 -30 60 20 -30 -10 -10;200:6 10 18 14 2 36 20 -30 -10 -10;400:6 6 9 108 4 114 20 -30 -10 -10;600:6 6 -9 101 11 120 20 -30 -10 -10;800:6 6 11 120 -9 101 20 -30 -10 -10;1000:6 6 65 94 -80 108 20 -30 -10 -10;1200:6 6 -80 108 65 94 20 -30 -10 -10;1400:6 10 18 14 2 36 20 -30 -10 -10;1600:6 6 30 60 -30 60 20 -30 -10 -10"), "pop@0.12 pop@0.25 pop@0.87");

            // --- combat
            Cles(Co, "Coup de pied du scorpion", "0:" + G + ";300:20 10 70 100 55 110 14 -15 -14 -10;550:40 20 100 20 80 30 10 0 -150 -100;800:30 10 100 20 80 30 10 0 -170 -80;1100:20 10 70 100 55 110 14 -15 -40 -60;1500:" + G);
            Bruite(Cles(Co, "Arrête un coup de poing avec deux doigts", "0:" + S + ";400:0 -6 81 63 -35 105 6 0 -6 0;900:-2 -10 96 35 -35 105 6 0 -6 0;1100:-6 -12 86 41 -35 105 6 0 -6 0 0 0 -2;1500:0 -6 81 63 -35 105 6 0 -6 0;2000:-4 -14 87 47 -35 105 6 0 -6 0;2400:0 0 56 129 -35 105 6 0 -6 0;2800:" + S), "coup@0.38");
            Bruite(Cles(Co, "Coup de poing en tire-bouchon", "0:" + G + ";300:-10 -4 -40 120 55 110 20 -20 -14 -10 0 0 -4;450:-14 -6 -60 140 55 110 20 -20 -14 -10 0 0 -6;650:20 0 92 0 40 120 40 -40 -20 0 0 0 10;900:20 0 92 0 40 120 40 -40 -20 0 0 0 10;1300:" + G), "swish@0.4 coup@0.5");
            Bruite(Cles(Co, "Mousquetaire : salue du chapeau, puis se met en garde", "0:" + S + ";400:0 -6 15 136 126 91 6 0 -6 0;800:30 30 -39 92 -120 -20 30 -20 -10 0;1300:30 30 -39 92 -60 30 30 -20 -10 0;1700:0 -4 15 136 126 91 6 0 -6 0;2100:10 0 90 0 -150 -60 50 -50 -30 0 0 0 4;2500:30 0 90 0 -160 -40 80 -80 -50 0 0 0 30;2800:10 0 90 0 -150 -60 50 -50 -30 0 0 0 4;3200:" + S, "mousquetaire"), "swish@0.25 swish@0.75");
            Bruite(Cles(Co, "Viking : brandit sa hache et pousse un cri", "0:" + S + ";400:0 0 60 60 -20 40 20 0 -20 0;800:-10 -20 170 -20 -150 -30 20 0 -20 0;1100:-14 -30 175 -10 -160 -40 24 0 -24 0 4;1500:-10 -20 170 -20 -150 -30 20 0 -20 0;1800:-14 -30 175 -10 -160 -40 24 0 -24 0 4;2200:10 0 120 40 -40 60 30 -30 -10 0;2600:" + S, "viking"), "energie@0.3 energie@0.6");
            Bruite(Cles(Co, "Gladiateur : glaive et bouclier, salue la foule", "0:" + G + ";400:10 0 90 0 60 100 30 -30 -10 0;700:14 0 100 -10 60 100 40 -40 -16 0 0 0 10;1000:10 0 90 0 60 100 30 -30 -10 0;1400:-6 -16 175 0 50 100 6 0 -6 0;2000:-6 -16 175 0 50 100 6 0 -6 0;2400:" + G, "gladiateur"), "swish@0.25 tada@0.6");
            Bruite(Cles(Co, "Samouraï : tranche une pomme lancée en l'air", "0:" + S + ";400:0 0 -5 60 7 105 6 0 -6 0;700:0 -20 -5 60 150 0 6 0 -6 0;1000:0 -30 -33 94 60 20 20 -20 -10 0;1300:10 -24 170 -40 160 -30 30 -30 -10 0;1500:30 10 70 10 60 20 60 -60 -30 0 0 0 10;1900:30 10 70 10 60 20 60 -60 -30 0 0 0 10;2300:0 0 -5 60 -22 87 6 0 -6 0;2700:" + S, "samourai"), "lance@0.2 swish@0.52 coup@0.56");
            Osc(Co, "Jeu de jambes de boxeur", "8 0 70 100 55 110 24 -20 -14 -10 4 0 4", "8 0 70 100 55 110 4 -10 -24 -20 0 0 -4", 0.36, 10);
            Bruite(Cles(Co, "Capoeira : la meia-lua", "0:20 0 60 60 -60 60 40 -60 -30 0;400:20 0 -60 60 60 60 -30 0 40 -60;800:40 20 60 20 30 30 30 -30 -10 0;1100:50 30 70 10 40 20 10 0 130 0;1400:50 30 70 10 40 20 10 0 70 0;1700:20 0 60 60 -60 60 40 -60 -30 0"), "swish@0.6");

            // --- acrobaties
            Cles(Ac, "Souplesse arrière", "0:" + S + ";300:-6 -10 170 0 -170 0 6 0 -6 0;700:-40 -30 210 0 -140 0 10 0 -10 0;1100:-5 -25 265 0 -100 0 -60 -30 -65 -25 0 -90;1450:0 0 180 0 -180 0 40 0 -40 0 0 -180;1800:0 -20 90 0 -270 0 60 0 -60 0 0 -270;2150:0 -10 150 0 -210 0 20 0 -60 0 0 -330;2450:0 0 170 0 -170 0 6 0 -6 0 0 -360;2750:" + S + " 0 -360");
            Cles(Ac, "Souplesse avant", "0:" + S + ";300:-6 -10 170 0 175 0 6 0 -6 0;700:0 20 90 0 95 0 60 0 -30 0 0 90;1050:0 0 180 0 185 0 40 0 -40 0 0 180;1400:-5 -25 270 0 275 0 70 0 -60 -30 0 270;1750:0 -10 210 0 215 0 60 0 -20 0 0 330;2050:0 0 180 0 185 0 6 0 -6 0 0 360;2350:" + S + " 0 360");
            Bruite(Cles(Ac, "Capoeira : le macaco", "0:" + Cr + ";300:-45 -10 -20 0 120 40 70 -110 60 -100;600:-20 -20 -65 0 170 0 -40 -40 -60 -20 0 -60;900:0 0 -180 0 120 0 40 0 -20 -30 0 -180;1200:-20 -10 -270 0 70 0 135 -45 130 -50 0 -270;1500:22 5 -390 25 -40 25 62 -112 52 -104 0 -360;1800:0 0 -350 12 -370 12 6 0 -6 0 0 -360"), "swish@0.4 atterrit@0.82");
            Bruite(Cles(Ac, "Drapeau humain sur un poteau", "0:" + S + ";500:0 -6 117 41 19 91 6 0 -6 0;900:10 -6 109 55 15 89 60 -100 50 -100 22 0 -6;1300:0 -10 211 99 41 123 0 0 4 0 87 90 -18;2800:0 -10 213 93 38 128 4 0 8 0 86 88 -18;3200:10 -6 109 55 15 89 60 -100 50 -100 22 0 -6;3600:0 -6 117 41 19 91 6 0 -6 0;4000:" + S, "poteau"), "energie@0.3 atterrit@0.85");
            Cles(Ac, "Crocodile : en équilibre sur les coudes", "0:" + S + ";400:" + Cr + ";800:" + Planche + ";1200:0 -10 24 60 28 56 0 0 2 0 0 84;2600:0 -14 24 60 28 56 0 0 2 0 0 86;3000:" + Planche + ";3400:" + Cr + ";3800:" + S);
            Bruite(Cles(Ac, "Esquive des lasers comme un espion", "0:" + S + ";400:10 0 40 60 -40 60 30 -40 -20 -10 0 0 6;800:-30 -20 30 30 -30 30 70 -110 50 -100 0 -20 12;1200:-40 -30 30 30 -30 30 80 -120 60 -110 0 -30 20;1600:10 0 60 60 -60 60 30 -30 -10 0 0 0 26;2000:0 -10 170 0 -170 0 60 -100 50 -100 30 0 34;2400:10 0 60 60 -60 60 30 -30 -10 0 0 0 40;2800:-6 -6 150 40 -150 -40 90 0 -90 0 0 0 46;3200:-10 -16 170 10 -40 60 6 0 -6 0 0 0 46;3600:0 0 57 135 -35 105 6 0 -6 0 0 0 30;4000:0 0 10 12 -10 12 6 0 -6 0 0 0 14;4400:" + S, "lasers"), "glisse@0.2 saut@0.45 tada@0.72");
            Cles(Ac, "Contorsionniste : se plie en deux vers l'arrière", "0:" + S + ";400:-10 -20 170 0 -170 0 6 0 -6 0;900:-60 -40 170 0 -170 0 20 0 -20 0;1400:-110 -50 170 0 170 0 30 0 -10 0 0 -30;2600:-120 -60 170 0 170 0 30 0 -10 0 0 -30;3100:-60 -40 170 0 -170 0 20 0 -20 0;3600:" + S);
            Bruite(Cles(Ac, "Salto arrière… et rate la réception", "0:" + S + ";200:" + Cr + ";400:-10 -20 170 0 -170 0 10 0 -10 0 30;600:" + Boule + " 70 -120;800:" + Boule + " 60 -250;1000:0 10 80 40 60 40 90 0 84 0 0 -360;1300:0 20 80 40 60 40 90 0 84 0 0 -360;1600:6 30 30 20 -20 20 90 0 84 0 0 -360;2100:" + Cr + " 0 -360;2500:" + S + " 0 -360"), "saut@0.1 aie@0.42");
        }

        static void VingtSeptiemeSport()
        {
            const string Sp = "Sport";
            Bruite(Cles(Sp, "Patinage : triple axel", "0:" + S + ";400:10 0 60 20 -60 20 30 -10 -30 0 0 0 6;700:20 0 90 0 -90 0 60 -60 -20 0 0 0 12;900:0 -6 30 120 20 120 10 0 -10 0 30 0 16;1000:0 -6 -30 120 -20 120 -10 0 10 0 44 0 18;1100:0 -6 30 120 20 120 10 0 -10 0 50 0 20;1200:0 -6 -30 120 -20 120 -10 0 10 0 44 0 22;1300:0 -6 30 120 20 120 10 0 -10 0 30 0 24;1500:-6 -10 120 0 -120 0 10 0 -70 0 0 0 26;2000:-6 -14 120 0 -120 0 10 0 -70 0 0 0 26;2400:0 0 40 30 -40 30 20 0 -20 0 0 0 14;2800:" + S), "saut@0.27 atterrit@0.53 tada@0.6");
            Bruite(Cles(Sp, "Squash : frappe la balle contre le mur", "0:" + G + ";300:10 0 -60 60 40 60 40 -40 -20 0;500:20 0 100 -20 40 60 60 -60 -30 0 0 0 10;800:" + G + ";1100:10 0 160 -120 40 60 -20 0 30 -30 0 0 -6;1300:20 0 70 10 30 40 -30 0 60 -60 0 0 -10;1600:" + G + ";1900:10 0 -60 60 40 60 40 -40 -20 0;2100:20 0 100 -20 40 60 60 -60 -30 0 0 0 10;2500:" + G, "raquette"), "coup@0.2 rebond@0.3 coup@0.52 rebond@0.62 coup@0.84");
            Bruite(Cles(Sp, "Pelote basque : lance la balle à la chistera", "0:" + S + ";400:10 0 -60 20 40 40 30 -30 -10 0;800:6 0 -120 40 40 40 40 -40 -20 0 0 0 -6;1100:20 0 60 -20 30 40 60 -60 -30 0 0 0 10;1300:30 10 120 -40 20 40 60 -60 -30 0 0 0 14;1800:0 -10 60 30 -30 40 6 0 -6 0 0 0 6;2200:" + S, "chistera"), "swish@0.55 rebond@0.8");
            Bruite(Cles(Sp, "Football américain : la passe du quarterback", "0:" + S + ";300:10 0 -12 126 -10 112 30 -30 -10 0;600:0 0 -3 131 2 112 -10 0 30 -30 0 0 -8;900:0 0 -3 131 2 112 30 -30 -10 0 0 0 -16;1200:-10 -10 -120 60 60 40 20 -20 -30 0 0 0 -16;1450:20 0 150 -20 40 40 50 -50 -20 0 0 0 -8;1800:10 -14 150 -20 40 40 30 -20 -10 0 0 0 -8;2300:0 -6 -35 105 -45 112 6 0 -6 0 0 0 -4;2700:" + S, "ovale"), "swish@0.53");
            Bruite(Cles(Sp, "Football américain : touchdown, il écrase le ballon au sol", "0:" + S + ";300:10 0 -24 115 30 0 50 -60 -20 0 0 0 6;600:10 0 -24 115 -30 0 -20 0 50 -60 0 0 12;900:10 0 -24 115 30 0 50 -60 -20 0 0 0 18;1200:30 10 150 0 -30 0 40 -40 -20 0 0 0 20;1400:40 20 60 0 -30 0 50 -60 -30 0 0 0 20;1700:-6 -10 170 10 -170 -10 30 -50 20 -40 20 0 16;2100:0 -4 -35 105 -45 112 30 -30 -10 0 0 0 10;2400:0 -4 -35 105 -45 112 -10 0 30 -30 0 0 6;2800:" + S, "ovaletouchdown"), "coup@0.5 rebond@0.56 tada@0.6");
            Cles(Sp, "Natation synchronisée : la jambe hors de l'eau", "0:" + S + ";500:20 0 170 0 -170 0 30 -40 -10 0;900:0 0 180 20 180 20 60 -100 40 -100 0 180;1400:0 0 180 20 180 20 0 0 40 -100 0 180;2800:0 0 180 20 180 20 0 0 40 -100 0 180;3100:0 0 180 20 180 20 -40 -60 40 -100 0 180;3600:0 0 180 20 180 20 0 0 0 0 0 180;4000:0 0 180 20 180 20 60 -100 40 -100 0 180;4500:20 0 170 0 -170 0 30 -40 -10 0;5000:" + S, "piscine");
            Bruite(Cles(Sp, "Jeux écossais : lance un tronc d'arbre", "0:" + S + ";400:" + Cr + ";800:10 -10 -36 113 -43 102 30 -40 -10 -10;1200:0 -20 -11 145 -33 137 20 -20 -10 0 0 0 0;1500:0 -20 -11 145 -33 137 -10 0 30 -30 0 0 8;1800:0 -20 -11 145 -33 137 30 -30 -10 0 0 0 16;2100:20 -10 -61 130 -61 116 40 -60 -10 -10 0 0 20;2400:-10 -30 165 -10 155 -10 20 0 -20 0 4 0 22;3000:-4 -16 170 10 -170 -10 6 0 -6 0 0 0 22;3500:0 0 -35 105 -45 112 6 0 -6 0 0 0 10;3900:" + S, "troncecossais"), "energie@0.2 swish@0.62 coup@0.75 tada@0.8");
            Bruite(Cles(Sp, "Water-polo : tire au but en jaillissant de l'eau", "0:0 0 60 40 -60 40 30 -40 -20 -40;400:0 0 70 30 -50 40 -20 -40 30 -40;800:0 0 60 40 -60 40 30 -40 -20 -40;1100:-10 -10 -150 40 60 30 40 -60 30 -60 10;1400:20 0 150 -20 60 30 30 -40 20 -40 16 0 6;1800:0 0 60 40 -60 40 30 -40 -20 -40 0 0 2;2200:0 0 60 40 -60 40 30 -40 -20 -40", "waterpolo"), "lance@0.6 tada@0.75");
            Bruite(Cles(Sp, "Tennis : monte au filet et fait une volée", "0:" + G + ";300:10 0 70 20 40 40 40 -40 -10 0 0 0 10;600:10 0 70 20 40 40 -10 0 40 -40 0 0 20;900:10 0 70 20 40 40 40 -40 -10 0 0 0 30;1100:20 0 100 -10 40 40 60 -70 -40 0 0 0 36;1500:10 0 70 20 40 40 20 -20 -10 0 0 0 30;2000:0 0 30 30 -30 30 6 0 -6 0 0 0 14;2400:" + G, "raquette"), "coup@0.47 tada@0.6");
            Bruite(Cles(Sp, "Escrime : attaque en flèche", "0:10 0 90 0 -150 -60 50 -50 -30 0;500:20 0 92 0 -150 -60 70 -70 -40 0 0 0 6;700:30 0 92 0 -150 -40 20 0 60 -40 10 0 20;900:30 0 92 0 -150 -40 70 -60 -20 0 4 0 36;1100:24 0 92 0 -150 -40 -20 0 50 -40 0 0 46;1500:10 -10 150 -20 -40 60 6 0 -6 0 0 0 44;2000:10 0 90 0 -150 -60 50 -50 -30 0 0 0 22;2500:10 0 90 0 -150 -60 50 -50 -30 0", "epee"), "swish@0.3 coup@0.42 tada@0.6");
            Bruite(Cles(Sp, "Mord sa médaille d'or", "0:" + S + ";400:-4 -14 160 10 -160 -10 6 0 -6 0;900:-4 -14 160 10 -160 -10 6 0 -6 0;1300:0 0 -5 117 -35 105 6 0 -6 0;1700:0 6 50 144 -35 105 6 0 -6 0;2300:0 8 55 142 -35 105 6 0 -6 0;2700:0 -6 23 123 -35 105 6 0 -6 0;3200:" + S, "medaille"), "tada@0.1 coup@0.53");
            Bruite(Cles(Sp, "Golf : rate la balle trois fois", "0:20 10 -25 53 -27 64 20 -10 -20 -10;500:20 0 -120 60 -110 60 20 -10 -20 -10;800:30 20 -10 23 -17 43 20 -10 -20 -10;1000:10 -10 140 -60 130 -50 20 -10 -20 -10;1400:20 10 -25 53 -27 64 20 -10 -20 -10;1800:20 0 -120 60 -110 60 20 -10 -20 -10;2100:30 20 -10 23 -17 43 20 -10 -20 -10;2300:10 -10 140 -60 130 -50 20 -10 -20 -10;2700:20 30 -25 53 -27 64 20 -10 -20 -10;3100:20 0 -120 60 -110 60 20 -10 -20 -10;3400:30 20 -10 23 -17 43 20 -10 -20 -10;3600:10 -10 140 -60 130 -50 20 -10 -20 -10;4000:0 -10 -42 63 -35 105 6 0 -6 0;4400:20 10 -25 53 -27 64 20 -10 -20 -10", "golfrate"), "swish@0.22 swish@0.5 swish@0.8");
            Bruite(Cles(Sp, "Une crampe en plein jogging", "0:" + S + ";250:4 0 -30 80 40 80 30 -40 -10 -10 2;500:4 0 40 80 -30 80 -10 -10 30 -40 2;750:4 0 -30 80 40 80 30 -40 -10 -10 2;1000:4 0 40 80 -30 80 -10 -10 30 -40 2;1200:10 10 60 80 -40 80 70 -90 -6 0 4;1500:45 20 -49 66 -57 73 70 -90 -6 0;1800:45 26 -21 15 -35 34 70 -90 -6 0 6;2100:45 20 -49 66 -57 73 70 -90 -6 0;2400:45 26 -21 15 -35 34 70 -90 -6 0 6;2800:30 10 -38 72 -47 81 40 -40 -6 0;3300:10 0 -35 105 -45 112 40 -30 -30 0;3700:" + S), "aie@0.33");
            Bruite(Cles(Sp, "Saut à la perche… la perche se casse", "0:0 0 22 68 -18 128 6 0 -6 0;300:10 0 -11 106 -66 147 40 -40 -20 0 0 0 8;600:10 0 -11 106 -66 147 -20 0 40 -40 0 0 16;900:10 0 -11 106 -66 147 40 -40 -20 0 0 0 24;1100:-10 -10 49 118 8 133 20 -20 -40 -30 14 0 26;1300:-10 -10 26 121 -8 123 60 -60 40 -60 30 0 28;1500:0 20 150 40 -150 -40 70 -90 50 -80 10 0 30;1700:0 30 60 40 -60 40 90 0 84 0 0 0 30;2200:0 30 60 40 -60 40 90 0 84 0 0 0 30;2600:20 0 -38 80 -59 96 30 -40 -10 0 0 0 26;3200:0 -10 -35 105 -45 112 6 0 -6 0 0 0 12;3600:0 0 22 68 -18 128 6 0 -6 0", "perchecassee"), "coup@0.38 aie@0.46");
            Bruite(Cles(Sp, "Gardien de hockey : arrêt en grand écart", "0:20 0 60 60 40 40 40 -60 -30 -40;500:20 0 60 60 40 40 30 -50 -20 -30 0 0 4;900:20 0 60 60 40 40 40 -60 -30 -40;1200:10 -10 150 -40 30 20 90 0 -90 0;1700:10 -10 150 -40 30 20 90 0 -90 0;2100:20 0 60 60 40 40 40 -60 -30 -40;2500:-6 -10 150 0 -35 105 30 -40 -10 0 4;2900:20 0 60 60 40 40 40 -60 -30 -40"), "coup@0.42 tada@0.75");
            Bruite(Cles(Sp, "Supporter : fait tourner son écharpe en chantant", "0:" + S + ";300:-4 -10 170 -30 -170 30 6 0 -6 0;500:-4 -14 160 -60 -160 60 6 0 -6 0 4;700:-4 -10 170 -30 -170 30 6 0 -6 0;900:-4 -14 160 -60 -160 60 6 0 -6 0 4;1100:-4 -10 170 -30 -170 30 6 0 -6 0;1300:-4 -14 160 -60 -160 60 6 0 -6 0 4;1600:0 -10 102 61 88 95 6 0 -6 0;1900:0 -10 102 61 88 95 6 0 -6 0 6;2200:0 -10 102 61 88 95 6 0 -6 0;2500:" + S, "echarpefoot"), "note@0.2 note@0.5 tada@0.75");
            Bruite(Cles(Sp, "Joue à l'élastique entre deux chaises", "0:" + S + ";300:0 -4 -35 105 -45 112 30 -40 20 -40 14 0 4;500:0 0 -35 105 -45 112 14 0 -10 0 0 0 10;700:0 -4 -35 105 -45 112 30 -40 20 -40 14 0 4;900:0 0 -35 105 -45 112 -10 0 14 0 0 0 -2;1100:0 -4 -35 105 -45 112 30 -40 20 -40 18 0 4;1300:0 0 -35 105 -45 112 20 0 -20 0 0 0 4;1500:0 -4 -35 105 -45 112 30 -40 20 -40 18 0 4;1700:0 0 -35 105 -45 112 6 0 -6 0 0 0 4;2000:-4 -10 170 10 -170 -10 6 0 -6 0 0 0 2;2400:" + S, "elastiquechaises"), "rebond@0.15 rebond@0.32 rebond@0.48 rebond@0.65 tada@0.8");
            Osc(Sp, "Sprint en danseuse sur un vélo imaginaire", "30 10 10 146 -6 151 60 -90 -10 -30 4", "30 10 20 146 5 152 -10 -30 60 -90 4", 0.4, 10);
            Bruite(Cles(Sp, "Gymnaste : salue le jury après sa figure", "0:" + S + ";300:" + Cr + ";600:-6 -6 170 0 -170 0 20 -10 -20 0 20;900:" + Cr + ";1200:-10 -16 155 10 -155 -10 20 0 -10 0;2000:-10 -16 155 10 -155 -10 20 0 -10 0;2400:-4 -6 120 0 -120 0 20 0 -10 0;2800:" + S), "saut@0.2 atterrit@0.32 tada@0.42");
        }

        static void VingtSeptiemeVie()
        {
            const string Q = "Quotidien", E = "Émotions";
            Cles(Q, "Coupe des oignons et pleure", "0:" + S + ";400:10 6 28 49 9 68 6 0 -6 0;600:10 6 28 33 9 68 6 0 -6 0;800:10 6 28 49 9 68 6 0 -6 0;1000:10 6 28 33 9 68 6 0 -6 0;1200:10 10 28 49 9 68 6 0 -6 0;1600:0 20 68 136 70 149 6 0 -6 0;2000:0 24 68 136 70 149 6 0 -6 0;2400:10 6 28 49 9 68 6 0 -6 0;2600:10 6 28 33 9 68 6 0 -6 0;3000:" + S, "oignons");
            Bruite(Cles(Q, "Fait le ménage au plumeau", "0:" + S + ";300:-6 -16 128 43 -35 105 6 0 -6 0;500:-6 -16 119 24 -35 105 6 0 -6 0;700:-6 -16 128 43 -35 105 6 0 -6 0;900:-6 -16 119 24 -35 105 6 0 -6 0;1200:40 10 -9 87 -35 105 6 0 -6 0;1400:40 10 31 25 -35 105 6 0 -6 0;1600:40 10 -9 87 -35 105 6 0 -6 0;2000:-10 -20 65 117 59 132 6 0 -6 0;2200:10 10 76 140 83 151 6 0 -6 0 0 0 -4;2600:" + S, "plumeau"), "pop@0.82");
            Bruite(Cles(Q, "Range un placard qui déborde", "0:" + S + ";400:10 0 35 104 8 75 6 0 -6 0;900:20 0 35 133 -18 117 30 -30 -20 0 0 0 4;1300:30 10 40 150 -38 138 40 -40 -30 0 0 0 6;1700:-10 -20 150 20 -150 -20 -20 0 20 -20 0 0 -6;2200:" + Cr + ";2700:" + Cr + ";3100:" + S, "placard"), "coup@0.55 glisse@0.6");
            Bruite(Cles(Q, "Plie un drap-housse… sans y arriver", "0:" + S + ";400:0 -10 90 75 -228 121 6 0 -6 0;900:0 -6 45 115 72 166 6 0 -6 0;1300:10 0 -27 135 -33 144 6 0 -6 0;1700:0 -10 116 21 -223 126 6 0 -6 0;2100:-10 -20 160 30 -160 -30 6 0 -6 0;2500:20 30 -62 132 -73 138 6 0 -6 0;3000:20 30 -62 132 -73 138 6 0 -6 0;3400:" + S, "draphousse"), "glisse@0.5");
            Bruite(Cles(Q, "Tire la nappe sans faire tomber la vaisselle", "0:" + S + ";400:10 10 14 49 4 66 6 0 -6 0;900:14 14 4 64 -4 78 30 -30 -10 0;1100:-20 -10 -18 111 -24 121 -20 0 40 -40 0 0 -10;1500:-20 -10 -32 119 -39 128 -20 0 40 -40 0 0 -10;1900:0 -10 160 10 -160 -10 6 0 -6 0 0 0 -4;2400:" + S, "nappe"), "swish@0.45 tada@0.75");
            Bruite(Cles(Q, "Fait un bonhomme de neige", "0:" + S + ";400:60 10 -32 76 -40 77 40 -60 -10 -20;800:60 10 -32 76 -40 77 40 -60 -10 -20 0 0 4;1200:60 10 -32 76 -40 77 40 -60 -10 -20;1600:20 0 6 84 -6 96 20 -20 -10 0;2000:60 10 -40 94 -49 95 40 -60 -10 -20;2400:10 -6 44 88 31 103 6 0 -6 0;2800:0 0 86 58 -35 105 6 0 -6 0;3200:-6 -10 -35 105 -45 112 6 0 -6 0;3700:" + S, "bonhommeneige"), "pop@0.76 tada@0.86");
            Bruite(Cles(Q, "Fait l'ange dans la neige", "0:" + S + ";400:-20 -10 170 0 -170 0 6 0 -6 0;800:" + Dos + ";1200:0 10 160 0 160 0 40 0 -20 0 0 -75;1600:" + Dos + ";2000:0 10 160 0 160 0 40 0 -20 0 0 -75;2400:" + Dos + ";2800:" + Cr + ";3200:" + S, "neigesol"), "glisse@0.2");
            Bruite(Cles(Q, "Glisse sur le verglas", "0:" + S + ";400:0 0 40 20 -40 20 20 0 -20 0 0 0 6;700:-10 -20 160 60 -40 120 60 0 -40 0 0 0 10;900:10 10 -40 120 160 60 -30 0 50 0 0 0 8;1100:-14 -20 150 40 -150 -40 70 0 -60 0 0 0 10;1300:0 10 80 40 60 40 90 0 84 0 0 0 12;1800:0 20 80 40 60 40 90 0 84 0 0 0 12;2200:" + Cr + " 0 0 8;2700:20 10 60 40 -60 40 20 0 -20 0 0 0 4;3100:" + S, "verglas"), "glisse@0.25 aie@0.42");
            Bruite(Cles(Q, "Grimpe à un cocotier", "0:" + S + ";400:0 -10 88 89 27 116 6 0 -6 0;800:10 -10 147 17 76 113 60 -100 50 -100 10;1200:10 -10 147 17 76 113 60 -100 50 -100 30;1600:10 -10 147 17 76 113 60 -100 50 -100 50;2000:10 -10 147 17 76 113 60 -100 50 -100 70;2400:10 -30 150 6 76 113 60 -100 50 -100 70;2800:10 -10 147 17 76 113 60 -100 50 -100 70;3400:10 -10 147 17 76 113 60 -100 50 -100 10;3800:0 20 102 119 112 114 6 0 -6 0;4200:" + S, "cocotier"), "coup@0.9");
            Bruite(Cles(Q, "Saute dans un tas de feuilles", "0:" + S + ";300:10 0 -40 60 40 60 30 -40 -20 0 0 0 4;600:10 0 40 60 -40 60 -20 0 30 -40 0 0 10;900:" + Cr + " 0 0 16;1100:-10 -10 160 20 -160 -20 40 -60 30 -50 40 0 34;1300:-6 -10 160 20 -160 -20 60 -100 50 -100 10 0 50;1500:" + Cr + " 0 0 54;1900:-10 -20 150 40 -150 -40 70 -90 60 -80 0 0 54;2400:0 10 -35 105 -45 112 6 0 -6 0 0 0 40;2900:0 0 10 12 -10 12 30 0 -20 0 0 0 20;3400:" + S, "tasfeuilles"), "saut@0.3 glisse@0.43 tada@0.6");
            Bruite(Cles(Q, "Fait un discours, la main sur le cœur", "0:" + S + ";400:10 0 31 111 33 119 6 0 -6 0;900:0 -10 140 30 39 93 6 0 -6 0;1300:0 0 70 70 39 93 6 0 -6 0;1700:0 -10 175 0 39 93 6 0 -6 0;2100:0 4 -35 125 39 93 6 0 -6 0;2800:0 4 -35 125 39 93 6 0 -6 0;3200:-6 -14 160 10 -160 -10 6 0 -6 0;3700:20 20 60 40 -40 40 6 0 -6 0;4100:" + S, "lutrin"), "tada@0.78");
            Bruite(Cles(Q, "Coupe le ruban d'une inauguration", "0:" + S + ";400:0 0 10 89 -35 105 6 0 -6 0 0 0 10;900:10 0 -11 99 -35 105 6 0 -6 0 0 0 14;1300:10 4 2 82 -35 105 6 0 -6 0 0 0 14;1500:10 4 9 68 -35 105 6 0 -6 0 0 0 14;1900:-6 -10 160 10 -160 -10 6 0 -6 0 0 0 12;2300:0 0 -4 130 -15 132 6 0 -6 0 0 0 8;2600:0 0 -18 128 -4 130 6 0 -6 0 0 0 4;3000:" + S, "ruban"), "coup@0.5 tada@0.6");
            Bruite(Cles(Q, "Démineur : fil rouge ou fil bleu ?", "0:" + S + ";400:" + Cr + ";800:30 10 0 36 -22 61 80 -90 -10 -90;1300:30 10 -11 45 -22 61 80 -90 -10 -90;1700:30 10 14 18 -22 61 80 -90 -10 -90;2100:30 10 -11 45 -22 61 80 -90 -10 -90;2500:30 20 -182 158 -22 61 80 -90 -10 -90;3000:30 10 6 29 -22 61 80 -90 -10 -90;3200:30 14 6 29 -22 61 80 -90 -10 -90;3600:0 -10 126 78 18 56 80 -90 -10 -90;4100:-6 -16 160 10 -160 -10 6 0 -6 0;4600:" + S, "deminage"), "pop@0.7 tada@0.8");
            Bruite(Cles(Q, "Mange un hot-dog… la saucisse s'échappe", "0:" + S + ";400:0 0 26 130 -35 105 6 0 -6 0;800:0 6 53 137 -35 105 6 0 -6 0;1100:0 -20 23 123 -35 105 6 0 -6 0;1400:-6 -30 90 74 102 92 6 0 -6 0;1800:0 -10 61 96 63 108 6 0 -6 0 0 0 6;2200:0 0 36 123 41 128 6 0 -6 0 0 0 4;2600:0 6 53 137 -35 105 6 0 -6 0;3000:" + S, "hotdog"), "pop@0.36 attrape@0.6");
            Bruite(Cles(Q, "Mange un sandwich géant", "0:" + S + ";400:0 0 22 115 1 111 6 0 -6 0;900:0 -10 76 111 48 132 6 0 -6 0;1300:0 10 19 130 -8 127 6 0 -6 0;1700:10 -16 42 142 -4 150 6 0 -6 0;2100:0 4 39 135 2 141 6 0 -6 0;2500:0 4 31 136 -5 139 6 0 -6 0;3000:0 0 22 115 1 111 6 0 -6 0;3400:" + S, "sandwich"), "coup@0.6");
            Cles(Q, "Boit à la gourde en pleine randonnée", "0:" + S + ";400:10 10 -84 110 -35 105 6 0 -6 0;800:0 -6 39 141 -35 105 6 0 -6 0;1200:-10 -40 78 108 -35 105 6 0 -6 0;1900:-10 -40 78 108 -35 105 6 0 -6 0;2300:-10 -40 103 65 -35 105 6 0 -6 0;2700:0 -10 72 90 -35 105 6 0 -6 0;3000:0 0 57 111 -35 105 6 0 -6 0;3400:" + S, "gourde");
            Bruite(Cles(Q, "Boit à une fontaine… qui l'arrose", "0:" + S + ";500:30 10 -39 129 -53 127 6 0 -6 0;900:40 20 -66 150 -83 143 20 -20 -20 0;1100:-20 -30 150 40 -150 -40 -20 0 20 -20 0 0 -10;1500:0 10 72 140 92 140 6 0 -6 0 0 0 -8;1900:0 -10 63 145 85 146 6 0 -6 0 0 0 -4;2400:" + S, "fontaineeau"), "glisse@0.42 aie@0.46");
            Bruite(Cles(Q, "Allume un feu avec deux silex", "0:" + S + ";400:" + Cr + ";800:30 10 -29 101 -45 120 80 -90 -10 -90;1000:30 10 -39 130 -35 104 80 -90 -10 -90;1200:30 10 -29 101 -45 120 80 -90 -10 -90;1400:30 10 -39 130 -35 104 80 -90 -10 -90;1600:30 10 -29 101 -45 120 80 -90 -10 -90;1800:30 10 -39 130 -35 104 80 -90 -10 -90;2200:50 30 -112 139 -124 138 80 -90 -10 -90;2600:20 10 6 77 -6 89 80 -90 -10 -90;3200:20 10 6 77 -6 89 80 -90 -10 -90;3600:" + S, "silex"), "pop@0.3 pop@0.4 pop@0.5 tada@0.62");
            Bruite(Cles(Q, "Attrape des papillons au filet", "0:" + S + ";400:0 -10 82 95 -35 105 6 0 -6 0;700:10 -10 150 -40 -35 105 6 0 -6 0;900:20 0 60 0 -35 105 40 -40 -20 0 0 0 8;1300:0 -10 82 95 -35 105 6 0 -6 0 0 0 4;1600:10 -10 150 -40 -35 105 6 0 -6 0 0 0 4;1800:20 0 60 0 -35 105 40 -40 -20 0 0 0 10;2200:10 10 -12 125 -24 140 6 0 -6 0 0 0 6;2600:-6 -20 61 96 64 107 6 0 -6 0 0 0 4;3000:0 -24 -35 105 -45 112 6 0 -6 0;3500:" + S, "filetpapillon"), "swish@0.24 swish@0.5 tada@0.62");
            Bruite(Cles(Q, "Mesure avec un mètre ruban… qui se rembobine", "0:" + S + ";400:0 0 -11 122 -2 121 6 0 -6 0;900:0 0 67 9 -23 137 6 0 -6 0;1300:10 0 44 29 -45 142 6 0 -6 0 0 0 6;1700:10 0 44 29 -45 142 6 0 -6 0 0 0 6;1900:0 -10 27 116 -15 132 6 0 -6 0 0 0 2;2200:-6 -14 87 58 -2 121 6 0 -6 0;2500:-6 -14 64 88 -2 121 6 0 -6 0;2900:" + S, "metre"), "glisse@0.62 aie@0.66");
            Cles(Q, "Lève la main en classe, très impatient", "0:" + S + ";300:0 -10 178 0 -10 12 6 0 -6 0;500:0 -10 175 -20 -10 12 6 0 -6 0 4;700:0 -10 178 0 -10 12 6 0 -6 0;900:0 -10 175 -20 -10 12 6 0 -6 0 4;1100:0 -10 178 20 -10 12 6 0 -6 0;1300:0 -10 175 -20 -10 12 6 0 -6 0 6;1500:0 -10 178 0 -10 12 6 0 -6 0;1800:10 10 10 12 -10 12 6 0 -6 0;2400:20 30 10 12 -10 12 6 0 -6 0;2800:" + S);
            Bruite(Cles(Q, "Tape à la machine à écrire… et ramène le chariot", "0:10 6 21 109 11 123 80 -80 74 -76;150:10 8 14 104 11 123 80 -80 74 -76;300:10 6 21 109 3 117 80 -80 74 -76;450:10 8 14 104 11 123 80 -80 74 -76;600:10 6 21 109 3 117 80 -80 74 -76;750:10 8 14 104 11 123 80 -80 74 -76;1000:10 6 62 57 11 123 80 -80 74 -76;1200:10 6 23 139 11 123 80 -80 74 -76;1400:10 6 21 109 11 123 80 -80 74 -76;1550:10 8 14 104 11 123 80 -80 74 -76;1700:10 6 21 109 3 117 80 -80 74 -76;1850:10 8 14 104 11 123 80 -80 74 -76;2100:10 6 62 57 11 123 80 -80 74 -76;2300:10 6 23 139 11 123 80 -80 74 -76;2600:10 6 21 109 11 123 80 -80 74 -76", "machineecrire"), "pop@0.1 pop@0.2 pop@0.3 tada@0.4 glisse@0.46 pop@0.65 pop@0.75 tada@0.81 glisse@0.88");
            Bruite(Cles(Q, "Démêle une guirlande lumineuse", "0:" + S + ";400:0 0 19 91 -75 150 6 0 -6 0;800:0 -10 70 70 -155 149 6 0 -6 0;1200:10 10 -16 97 -61 119 6 0 -6 0;1600:-10 -20 112 16 118 121 6 0 -6 0;2000:0 0 40 71 -119 146 6 0 -6 0;2400:10 20 -36 139 -55 144 6 0 -6 0;2900:-6 -10 160 10 -160 -10 6 0 -6 0;3300:" + S, "guirlande"), "glisse@0.3 tada@0.88");
            Bruite(Cles(Q, "Cherche la télécommande partout… il l'avait dans la main", "0:" + S + ";400:40 20 9 34 -35 105 6 0 -6 0;800:60 30 0 28 -35 105 30 -40 -20 -10;1200:" + Cr + ";1600:20 20 -3 112 -39 135 62 -112 52 -104;2000:0 -10 57 111 -35 105 6 0 -6 0;2400:0 0 -112 105 -35 105 6 0 -6 0;2800:0 20 19 130 -35 105 6 0 -6 0;3200:0 -10 19 130 -160 -20 6 0 -6 0;3600:" + S, "telecommande"), "tada@0.8");
            Bruite(Cles(Q, "Se cogne contre une porte vitrée", "0:" + S + ";300:0 0 30 20 -30 20 20 0 -20 0 0 0 4;600:0 0 -30 20 30 20 -20 0 20 0 0 0 8;800:-10 -20 20 20 -20 20 6 0 -6 0 0 0 9;1000:-20 -30 40 60 -40 60 -20 0 20 0 0 0 0;1300:10 10 71 136 -35 105 6 0 -6 0 0 0 -2;1800:10 10 60 135 -35 105 6 0 -6 0 0 0 -2;2200:0 0 39 93 -35 105 6 0 -6 0 0 0 4;2600:" + S, "portevitree"), "coup@0.3 aie@0.33");
            Bruite(Cles(Q, "Attrape un coup de soleil", "0:" + S + ";400:" + Cr + ";800:" + Dos + ";1800:0 10 25 5 28 -5 15 0 12 0 0 -75;2200:" + Cr + ";2600:" + S + ";3000:0 0 -26 132 -20 20 6 0 -6 0;3400:-4 -14 -16 126 -20 20 6 0 -6 0;3800:0 0 30 0 -30 0 20 0 -20 0 0 0 4;4200:0 0 -30 0 30 0 -20 0 20 0 0 0 2;4600:" + S, "coupdesoleil"), "aie@0.62 aie@0.72");
            Bruite(Cles(Q, "Croque un citron", "0:" + S + ";400:0 0 48 138 -35 105 6 0 -6 0;700:0 6 53 137 -35 105 6 0 -6 0;900:-10 -20 27 81 -35 105 6 0 -6 0;1000:10 20 -15 121 -35 105 6 0 -6 0 2;1100:-10 -20 27 81 -35 105 6 0 -6 0;1200:10 20 -15 121 -35 105 6 0 -6 0 2;1300:-10 -20 27 81 -35 105 6 0 -6 0;1700:0 30 8 106 -35 105 20 -20 -10 0;2100:0 -10 7 105 -35 105 6 0 -6 0;2500:" + S, "citron"), "coup@0.28");
            Bruite(Cles(Q, "Mange sa glace trop vite : le cerveau gelé", "0:" + S + ";300:0 0 39 141 -35 105 6 0 -6 0;500:0 6 53 137 -35 105 6 0 -6 0;700:0 0 39 141 -35 105 6 0 -6 0;900:0 6 53 137 -35 105 6 0 -6 0;1100:0 0 39 141 -35 105 6 0 -6 0;1300:0 6 53 137 -35 105 6 0 -6 0;1600:0 -10 39 141 -35 105 6 0 -6 0;1800:10 20 -232 106 -221 104 6 0 -6 0;2100:10 30 -234 112 -223 110 20 -20 -10 0 4;2400:10 20 -231 105 -220 103 -10 0 20 -20;2800:0 0 27 116 -35 105 6 0 -6 0;3200:" + S, "cornet"), "aie@0.56");
            Bruite(Cles(Q, "Malade, il grelotte avec un thermomètre dans la bouche", "0:" + S + ";400:10 10 15 100 10 105 20 -10 -10 0;500:12 12 15 100 10 105 20 -10 -10 0;600:10 10 15 100 10 105 20 -10 -10 0;700:12 12 15 100 10 105 20 -10 -10 0;800:10 10 15 100 10 105 20 -10 -10 0;1200:20 20 15 100 10 105 30 -30 -20 -10;1500:-10 -20 58 121 -35 105 6 0 -6 0;1700:20 20 -185 171 -35 105 6 0 -6 0;2000:10 10 15 100 10 105 20 -10 -10 0;2100:12 12 15 100 10 105 20 -10 -10 0;2200:10 10 15 100 10 105 20 -10 -10 0;2600:" + S, "thermometre"), "pop@0.64");
            Bruite(Cles(Q, "Se laisse tomber en arrière… personne ne le rattrape", "0:" + S + ";500:0 -10 15 100 10 105 6 0 -6 0;900:0 -10 15 100 10 105 6 0 -6 0;1100:0 -10 15 100 10 105 6 0 -6 0 0 -20;1300:0 -10 15 100 10 105 6 0 -6 0 0 -50;1450:0 0 15 100 10 105 6 0 -6 0 0 -80;1800:" + Dos + ";2200:" + Dos + ";2600:" + Cr + ";3000:10 10 -71 75 -35 105 6 0 -6 0;3500:0 0 -90 142 -143 116 6 0 -6 0;3900:" + S), "coup@0.38 aie@0.42");
            Bruite(Cles(Q, "Ramasse des champignons dans son panier", "0:" + S + ";400:60 20 -21 51 -133 136 62 -112 52 -104;800:20 0 -57 150 -68 118 6 0 -6 0;1200:20 0 30 20 -95 107 20 0 -20 0 0 0 12;1500:60 20 -21 51 -133 136 62 -112 52 -104 0 0 12;1900:20 0 -57 150 -68 118 6 0 -6 0 0 0 12;2300:20 0 30 20 -73 126 20 0 -20 0 0 0 20;2600:60 20 -21 51 -133 136 62 -112 52 -104 0 0 20;3000:0 -10 57 111 -8 89 6 0 -6 0 0 0 20;3500:0 0 30 20 -9 97 20 0 -20 0 0 0 10;3900:" + S, "panierchampi"), "pop@0.12 pop@0.4 pop@0.68 tada@0.8");

            // --- émotions
            Cles(E, "A honte et se cache derrière ses mains", "0:" + S + ";400:10 20 74 148 75 157 6 0 -6 0;800:20 30 90 162 -250 168 30 -30 -10 -10;1600:20 30 90 162 -250 168 30 -30 -10 -10;1900:20 20 90 162 -15 138 30 -30 -10 -10;2200:20 30 90 162 -250 168 30 -30 -10 -10;2800:10 20 74 148 75 157 6 0 -6 0;3200:" + S);
            Cles(E, "Déçu, les épaules qui tombent", "0:" + S + ";400:-4 -14 30 110 26 114 6 0 -6 0;900:-4 -14 30 110 26 114 6 0 -6 0 4;1300:20 30 0 0 0 0 6 0 -6 0;2000:24 34 0 0 0 0 10 0 -10 0;2400:20 30 0 0 0 0 30 0 -6 0;2600:20 30 0 0 0 0 6 0 -6 0;3000:" + S);
            Cles(E, "Sanglote, inconsolable", "0:" + S + ";400:20 30 -251 166 -214 168 6 0 -6 0;600:22 32 -201 173 -160 167 6 0 -6 0 2;800:20 30 -251 166 -214 168 6 0 -6 0;1000:22 32 -201 173 -160 167 6 0 -6 0 2;1200:20 30 -251 166 -214 168 6 0 -6 0;1600:10 10 63 140 -83 90 6 0 -6 0;2000:20 30 -251 166 -214 168 6 0 -6 0;2200:22 32 -201 173 -160 167 6 0 -6 0 2;2400:20 30 -251 166 -214 168 6 0 -6 0;2800:" + S, "pleurs");
            Cles(E, "Rougit jusqu'aux oreilles", "0:" + S + ";500:0 10 57 135 72 140 6 0 -6 0;900:0 14 57 135 72 140 10 -10 -10 0;1300:0 10 57 135 72 140 -10 0 10 -10;1700:0 14 57 135 72 140 10 -10 -10 0;2100:10 20 -40 60 -50 70 30 0 -6 0;2600:10 20 -40 60 -50 70 30 0 -6 0;3000:" + S, "joues");
            Cles(E, "Perplexe, pèse le pour et le contre", "0:" + S + ";400:0 0 24 83 13 98 6 0 -6 0;800:0 10 22 62 26 108 6 0 -6 0;1200:0 -10 36 93 9 78 6 0 -6 0;1600:0 10 22 62 26 108 6 0 -6 0;2000:0 -10 36 93 9 78 6 0 -6 0;2400:0 0 39 141 -35 105 6 0 -6 0;3000:" + S);
            Cles(E, "Fait ses excuses, tête baissée", "0:" + S + ";400:10 30 -40 60 -50 70 6 0 -6 0;900:10 34 -40 60 -50 70 20 0 -6 0;1200:10 34 -40 60 -50 70 10 -10 -6 0;1500:10 34 -40 60 -50 70 20 0 -6 0;1800:10 34 -40 60 -50 70 10 -10 -6 0;2200:0 10 -40 60 -50 70 6 0 -6 0;2600:20 30 30 110 26 114 6 0 -6 0;3000:" + S);
            Cles(E, "Fait les cent pas, angoissé", "0:" + S + ";300:10 20 -40 60 -50 70 30 0 -10 0 0 0 6;600:10 20 -40 60 -50 70 -10 0 30 0 0 0 14;900:10 20 -40 60 -50 70 30 0 -10 0 0 0 22;1200:10 20 -40 60 -50 70 -10 0 30 0 0 0 30;1600:0 -10 33 130 -35 105 6 0 -6 0 0 0 32;2000:10 20 -40 60 -50 70 30 0 -10 0 0 0 24;2300:10 20 -40 60 -50 70 -10 0 30 0 0 0 16;2600:10 20 -40 60 -50 70 30 0 -10 0 0 0 8;2900:10 20 -40 60 -50 70 -10 0 30 0 0 0 2;3300:" + S);
            Bruite(Cles(E, "Sursaute devant sa propre ombre", "0:" + S + ";400:0 0 30 20 -30 20 20 0 -20 0 0 0 4;800:0 20 30 20 -30 20 -20 0 20 0 0 0 8;1200:0 30 20 20 -20 20 6 0 -6 0 0 0 8;1400:-20 -20 150 60 -150 -60 40 -60 30 -50 30 0 0;1700:10 10 80 145 81 153 30 -40 -10 -10;2200:0 30 -5 117 -15 132 6 0 -6 0;2600:0 0 39 141 -35 105 6 0 -6 0;3000:" + S, "ombreportee"), "saut@0.47 tada@0.86");
        }

        static void VingtSeptiemeBetes()
        {
            const string Ge = "Gestes";
            Cles(Ge, "Fait des signaux de sémaphore", "0:" + S + ";400:0 0 180 0 -10 12 6 0 -6 0;800:0 0 90 0 -90 0 6 0 -6 0;1200:0 0 135 0 -45 0 6 0 -6 0;1600:0 0 45 0 -135 0 6 0 -6 0;2000:0 0 180 0 -180 0 6 0 -6 0;2400:0 0 90 0 -10 12 6 0 -6 0;2800:0 0 135 0 -135 0 6 0 -6 0;3200:" + S, "semaphore");
            Bruite(Cles(Ge, "Fait le clown : trébuche et se relève d'un bond", "0:" + S + ";300:0 0 61 96 70 104 6 0 -6 0;600:0 -6 80 77 56 117 6 0 -6 0;900:20 0 40 30 -40 30 30 0 -60 -40 0 0 6;1100:0 0 165 20 170 10 -15 0 -12 0 0 75 10;1500:0 0 165 20 170 10 -15 0 -12 0 0 75 10;1700:-10 -20 160 20 -160 -20 40 -60 30 -50 30 0 6;2000:20 20 70 40 -60 40 20 -20 -10 0;2400:0 0 79 121 -35 105 6 0 -6 0;2800:" + S, "nezclown"), "coup@0.36 saut@0.6 pop@0.86");
            Bruite(Cles(Ge, "Présente le spectacle, comme Monsieur Loyal", "0:" + S + ";400:0 -10 150 20 -35 105 6 0 -6 0;900:0 -6 120 0 -120 0 6 0 -6 0;1400:30 30 60 40 -100 -20 20 -20 -10 0;1900:0 -10 160 10 -60 30 6 0 -6 0;2400:0 -10 70 70 -35 105 6 0 -6 0;2900:" + S, "cannechapeau"), "tada@0.65");
            Bruite(Cles(Ge, "Télépathie : se concentre, les doigts sur les tempes", "0:" + S + ";400:0 0 102 119 113 122 6 0 -6 0;800:2 10 100 123 112 126 6 0 -6 0;1200:3 16 97 125 109 128 10 -10 -10 0;1400:3 18 94 128 107 132 10 -10 -10 0 1;1600:3 16 97 125 109 128 10 -10 -10 0;1800:3 18 94 128 107 132 10 -10 -10 0 1;2200:-6 -10 140 0 -140 0 6 0 -6 0;2700:" + S, "telepathie"), "energie@0.5 pop@0.82");
            Cles(Ge, "Prête serment, une main levée", "0:" + S + ";500:0 -4 -35 125 178 0 6 0 -6 0;1500:0 -6 -35 125 178 0 6 0 -6 0;2000:0 0 -35 125 178 0 6 0 -6 0;2400:" + S);
            Bruite(Cles(Ge, "Touche du bois… sur sa propre tête", "0:" + S + ";400:0 20 30 40 -30 40 6 0 -6 0;800:0 -10 -40 40 40 40 6 0 -6 0;1200:0 0 19 130 -35 105 6 0 -6 0;1600:0 10 134 45 -35 105 6 0 -6 0;1750:0 12 131 83 -35 105 6 0 -6 0;1900:0 10 134 45 -35 105 6 0 -6 0;2050:0 12 131 83 -35 105 6 0 -6 0;2500:0 -6 -35 105 -45 112 6 0 -6 0;2900:" + S), "coup@0.6 coup@0.7");
            Cles(Ge, "Tire la langue en se moquant", "0:" + S + ";400:0 0 102 128 -237 129 6 0 -6 0;600:0 4 107 121 -235 122 6 0 -6 0;800:0 0 102 128 -237 129 6 0 -6 0;1000:0 4 107 121 -235 122 6 0 -6 0;1200:0 0 103 127 -237 129 10 -10 -10 0;1600:0 -10 97 134 -240 136 6 0 -6 0 2;2000:0 0 102 128 -237 129 6 0 -6 0;2400:" + S, "langue");
            Cles(Ge, "Imite une girafe qui mange en haut d'un arbre", "0:" + S + ";400:0 -20 178 0 -35 105 6 0 -6 0 4;800:0 -20 178 30 -35 105 6 0 -6 0 6;1100:0 -20 178 -10 -35 105 6 0 -6 0 6;1400:0 -20 178 30 -35 105 6 0 -6 0 6;1700:0 -20 178 -10 -35 105 6 0 -6 0 6;2100:0 -10 160 60 -35 105 6 0 -6 0 2;2500:" + S);
            Cles(Ge, "Imite une chauve-souris, enveloppée dans ses ailes", "0:" + S + ";400:0 -10 120 -20 -120 20 6 0 -6 0;700:0 -10 160 -40 -160 40 6 0 -6 0 4;1000:0 -10 120 -20 -120 20 6 0 -6 0;1300:0 -10 160 -40 -160 40 6 0 -6 0 4;1700:10 20 2 157 -173 140 6 0 -6 0;2600:10 20 2 157 -173 140 6 0 -6 0;3000:" + S, "cape");
            Bruite(Cles(Ge, "Imite un dauphin qui saute hors de l'eau", "0:" + S + ";300:22 5 170 0 170 0 62 -112 52 -104;500:0 0 175 0 175 0 0 0 0 0 30 30;700:0 0 175 0 175 0 0 0 0 0 44 90;900:0 0 175 0 175 0 10 0 -10 0 34 150;1100:0 0 175 0 175 0 10 0 -10 0 10 200;1300:" + Boule + " 0 270;1500:" + Boule + " 0 330;1700:" + Cr + " 0 360;2000:" + S + " 0 360", "vagues"), "saut@0.15 glisse@0.55");
            Cles(Ge, "Prend le soleil comme un lézard", "0:" + S + ";400:" + Cr + ";800:" + Ventre + ";1200:-20 -20 130 -40 140 -40 -5 0 -3 0 0 75;1500:" + Ventre + ";1800:-20 -20 130 -40 140 -40 -5 0 -3 0 0 75;2100:" + Ventre + ";2500:-20 -30 130 -40 140 -40 -5 0 -3 0 0 75;3000:-20 -30 130 -40 140 -40 -5 0 -3 0 0 75;3400:" + Cr + ";3800:" + S);
            Cles(Ge, "Grignote une noisette comme un écureuil", "0:" + S + ";400:" + Cr + ";700:20 0 56 145 50 153 62 -112 52 -104;850:20 4 51 147 43 155 62 -112 52 -104;1000:20 0 56 145 50 153 62 -112 52 -104;1150:20 4 51 147 43 155 62 -112 52 -104;1300:20 0 56 145 50 153 62 -112 52 -104;1500:20 -20 56 145 50 153 62 -112 52 -104;1700:20 20 56 145 50 153 62 -112 52 -104;1900:20 0 56 145 50 153 62 -112 52 -104;2050:20 4 51 147 43 155 62 -112 52 -104;2200:20 0 56 145 50 153 62 -112 52 -104;2600:" + Cr + ";3000:" + S, "noisette");
            Cles(Ge, "Imite un paresseux, au ralenti", "0:" + S + ";1500:0 -20 156 17 -35 105 6 0 -6 0;3000:0 -24 135 55 139 74 6 0 -6 0 4;4500:0 -20 131 83 129 66 6 0 -6 0 6;6000:10 10 134 78 -214 69 30 -40 -10 0;7500:" + S, "branche");
            Cles(Ge, "Fait un câlin à un arbre comme un koala", "0:" + S + ";500:0 -6 56 117 1 111 6 0 -6 0;900:10 -6 84 113 6 137 60 -100 50 -100 14;1600:10 0 84 113 6 137 60 -100 50 -100 14;2200:10 10 84 113 6 137 60 -100 50 -100 14;3000:10 10 84 113 6 137 60 -100 50 -100 14;3400:0 -6 56 117 1 111 6 0 -6 0;3800:" + S, "troncarbre");
            Bruite(Cles(Ge, "Charge comme un taureau", "0:" + S + ";400:20 20 -229 114 -220 105 6 0 -6 0;700:20 20 -229 114 -220 105 6 0 -40 -20;900:20 20 -229 114 -220 105 6 0 -10 0;1100:20 20 -229 114 -220 105 6 0 -40 -20;1300:20 20 -229 114 -220 105 6 0 -10 0;1600:40 30 86 117 95 115 40 -40 -30 0 0 0 12;1800:40 30 86 117 95 115 -30 0 40 -40 0 0 30;2000:40 30 86 117 95 115 40 -40 -30 0 0 0 46;2400:0 0 -35 105 -45 112 6 0 -6 0 0 0 40;3000:0 0 10 12 -10 12 30 0 -20 0 0 0 20;3500:" + S), "glisse@0.2 glisse@0.3 swish@0.5");
            Cles(Ge, "Butine comme un colibri", "0:" + S + ";150:0 -10 120 -20 -120 20 6 0 -6 0 4;300:0 -10 60 20 -60 -20 6 0 -6 0 8;450:0 -10 120 -20 -120 20 6 0 -6 0 4;600:0 -10 60 20 -60 -20 6 0 -6 0 8;750:10 10 120 -20 -120 20 6 0 -6 0 4;900:10 10 60 20 -60 -20 6 0 -6 0 8;1050:10 10 120 -20 -120 20 6 0 -6 0 4;1200:10 10 60 20 -60 -20 6 0 -6 0 8;1350:0 -10 120 -20 -120 20 6 0 -6 0 4;1500:0 -10 60 20 -60 -20 6 0 -6 0 8;1800:" + S, "fleurtige");
            Bruite(Cles(Ge, "Picore un tronc comme un pic-vert", "0:" + S + ";300:4 20 -40 60 -50 70 6 0 -6 0;400:8 34 -40 60 -50 70 6 0 -6 0;500:4 20 -40 60 -50 70 6 0 -6 0;600:8 34 -40 60 -50 70 6 0 -6 0;700:4 20 -40 60 -50 70 6 0 -6 0;800:8 34 -40 60 -50 70 6 0 -6 0;900:4 20 -40 60 -50 70 6 0 -6 0;1000:8 34 -40 60 -50 70 6 0 -6 0;1400:-10 -20 -40 60 -50 70 6 0 -6 0;1600:10 20 -40 60 -50 70 6 0 -6 0;1800:-10 -10 40 60 -40 60 6 0 -6 0;2200:" + S, "troncpic"), "coup@0.18 coup@0.27 coup@0.36 coup@0.45");
            Bruite(Cles(Ge, "Glougloute comme un dindon", "0:" + S + ";300:-10 -10 -40 100 -50 100 6 0 -6 0;500:-10 20 -40 100 -50 100 20 0 -6 0 0 0 4;700:-10 -10 -40 100 -50 100 6 0 -6 0 0 0 4;900:-10 20 -40 100 -50 100 -6 0 20 0 0 0 8;1100:-10 -10 -40 100 -50 100 6 0 -6 0 0 0 8;1300:-10 20 -40 100 -50 100 20 0 -6 0 0 0 6;1500:-10 -10 -40 100 -50 100 6 0 -6 0 0 0 4;1800:" + S), "pop@0.3 pop@0.5 pop@0.7");
            Cles(Ge, "Renifle partout comme une souris", "0:" + S + ";400:" + Cr + ";600:20 10 -12 149 -29 150 62 -112 52 -104;700:20 0 -12 149 -29 150 62 -112 52 -104;800:20 10 -12 149 -29 150 62 -112 52 -104;900:20 0 -33 159 -55 157 62 -112 52 -104 0 0 4;1100:20 10 -33 159 -55 157 62 -112 52 -104 0 0 8;1200:20 0 -33 159 -55 157 62 -112 52 -104 0 0 8;1300:20 10 -33 159 -55 157 62 -112 52 -104 0 0 8;1600:20 -10 -12 149 -29 150 62 -112 52 -104 0 0 4;1900:20 10 -12 149 -29 150 62 -112 52 -104;2300:" + Cr + ";2700:" + S);
            Cles(Ge, "Nage comme un requin, la main en aileron", "0:" + S + ";400:20 0 140 55 50 40 30 -40 -10 0;800:20 0 140 55 -40 40 -10 0 30 -40 0 0 8;1200:20 0 140 55 50 40 30 -40 -10 0 0 0 16;1600:20 0 140 55 -40 40 -10 0 30 -40 0 0 24;2000:20 0 140 55 50 40 30 -40 -10 0 0 0 16;2400:20 0 140 55 -40 40 -10 0 30 -40 0 0 8;2800:" + S);
            Bruite(Cles(Ge, "Souffle comme une baleine", "0:" + S + ";400:10 0 120 20 -120 -20 20 -10 -10 0;800:10 0 60 40 -60 -40 20 -10 -10 0;1200:-10 -20 170 0 -170 0 6 0 -6 0;1600:-10 -20 170 0 -170 0 6 0 -6 0 4;2400:-10 -20 170 0 -170 0 6 0 -6 0;2800:" + S, "jetbaleine"), "glisse@0.5");
            Cles(Ge, "Mange du bambou comme un panda", "0:" + S + ";400:" + Cr + ";800:0 0 44 139 -1 132 90 0 84 0;1000:0 6 56 142 -1 140 90 0 84 0;1200:0 0 44 139 -1 132 90 0 84 0;1400:0 6 56 142 -1 140 90 0 84 0;1700:0 10 60 30 50 30 90 0 84 0 0 -40;2000:0 0 44 139 -1 132 90 0 84 0;2400:" + Cr + ";2800:" + S, "bambou");
            Bruite(Cles(Ge, "Imite une otarie, un ballon en équilibre sur le nez", "0:" + S + ";400:-6 -40 30 -20 -30 20 6 0 -6 0;700:-6 -44 34 -24 -34 24 6 0 -6 0 2;1000:-6 -40 30 -20 -30 20 6 0 -6 0;1300:-6 -44 34 -24 -34 24 6 0 -6 0 2;1600:-10 -50 20 -10 -20 10 6 0 -6 0 4;2000:-6 -40 30 -20 -30 20 6 0 -6 0;2400:0 -40 70 40 60 50 6 0 -6 0;2550:0 -40 60 60 50 70 6 0 -6 0;2700:0 -40 70 40 60 50 6 0 -6 0;2850:0 -40 60 60 50 70 6 0 -6 0;3200:30 30 30 -20 -30 20 6 0 -6 0;3600:" + S, "ballonnez"), "rebond@0.44 rebond@0.56 pop@0.7 pop@0.79 tada@0.88");
            Bruite(Cles(Ge, "Ronge un tronc comme un castor", "0:" + S + ";400:" + Cr + ";700:20 10 -3 112 -11 88 62 -112 52 -104;800:20 16 -3 112 -11 88 62 -112 52 -104;900:20 10 -3 112 -11 88 62 -112 52 -104;1000:20 16 -3 112 -11 88 62 -112 52 -104;1100:20 10 -3 112 -11 88 62 -112 52 -104;1200:20 16 -3 112 -11 88 62 -112 52 -104;1300:20 10 -3 112 -11 88 62 -112 52 -104;1600:0 -10 -14 114 -22 113 62 -112 52 -104;2000:20 10 -3 112 -11 88 62 -112 52 -104;2100:20 16 -3 112 -11 88 62 -112 52 -104;2200:20 10 -3 112 -11 88 62 -112 52 -104;2600:" + Cr + ";3000:" + S, "troncronge"), "coup@0.25 coup@0.33 coup@0.4");
            Cles(Ge, "Se met en boule comme un hérisson", "0:" + S + ";400:" + Cr + ";800:" + Boule + ";1400:" + Boule + " 0 40;1800:" + Boule + " 0 0;2200:20 10 -34 102 -37 97 62 -112 52 -104;2500:" + Boule + ";2900:" + Cr + ";3300:" + S, "piquants");
            Osc(Ge, "Flotte comme une méduse", "0 0 150 40 -150 -40 10 -20 -10 -20 30", "0 0 60 -20 -60 20 0 -6 0 -6 10", 2.0, 3);
            Bruite(Cles(Ge, "Fait l'hélicoptère avec les bras… et décolle", "0:" + S + ";300:0 -10 170 -80 -170 80 6 0 -6 0;450:0 -10 170 80 -170 -80 6 0 -6 0;600:0 -10 170 -80 -170 80 6 0 -6 0;750:0 -10 170 80 -170 -80 6 0 -6 0 4;900:0 -10 170 -80 -170 80 6 0 -6 0 10;1050:0 -10 170 80 -170 -80 6 0 -6 0 18;1200:0 -10 170 -80 -170 80 6 0 -6 0 24;1350:0 -10 170 80 -170 -80 6 0 -6 0 26;1500:0 -10 170 -80 -170 80 6 0 -6 0 20;1650:0 -10 170 80 -170 -80 6 0 -6 0 10;1800:0 -10 170 -80 -170 80 6 0 -6 0 2;2100:" + S), "swish@0.2 swish@0.4 swish@0.6 atterrit@0.85");

            // --- déplacements, eux aussi uniques
            Avec(Pas("Marche courbaturé, une main dans le dos", 14, 16, 10, 10, 22, 1, 22, 0.9), (t, p) => { p[I.Ep1] = -60; p[I.Co1] = 77; p[I.Tete] = -14; });
            Route("Avance comme une chenille arpenteuse", 14, 1.4, "0 -10 62 0 64 0 0 0 2 0 0 62", "0 0 180 0 180 0 125 0 125 0 0 125");
            Avec(Pas("Porte une miette énorme, comme une fourmi", 16, 20, 0, 0, 2, 2, 26, 0.7), (t, p) => { p[I.Ep1] = 170; p[I.Co1] = 10; p[I.Ep2] = -170; p[I.Co2] = -10; }).Objet = "miette";
            Avec(Pas("Fait un tour d'honneur en saluant la foule", 26, 34, 0, 0, 6, 3, 70, 0.6), (t, p) => { p[I.Ep1] = 160; p[I.Co1] = 20 * Math.Sin(4 * Math.PI * t); p[I.Tete] = -10; });
            Route("Fait du paddle debout", 22, 1.2, "10 0 29 78 92 74 20 -20 -10 0", "16 0 -53 67 -168 154 20 -20 -10 0", "paddle");
            Route("Skeleton : file à plat ventre sur sa luge", 90, 0.5, "0 -20 -10 10 -12 10 -10 0 -8 0 6 88", "0 -22 -10 10 -12 10 -10 0 -8 0 6 90", "skeleton");
            Avec(Pas("Marche dans des chaussures de clown", 30, 40, 20, 30, 0, 4, 34, 0.9), (t, p) => { p[I.Tete] = -6; }).Objet = "chaussuresclown";
            Avec(Pas("Marche avec des raquettes à neige", 26, 30, 16, 20, 8, 2, 30, 1.0), (t, p) => { p[I.Ha1] += 6; p[I.Ha2] -= 6; }).Objet = "raquettesneige";
            Avec(Pas("Randonne avec un énorme sac à dos", 18, 24, 0, 0, 16, 1, 26, 0.9), (t, p) => { p[I.Ep1] = 40; p[I.Co1] = 110; p[I.Ep2] = 36; p[I.Co2] = 114; }).Objet = "sacados";
        }

        static void VingtSeptiemeDuos()
        {
            // la pyramide : B grimpe sur les épaules de A (il se tient au-dessus de lui : X = distance, Air = hauteur du cou de A)
            Deux("Pyramide humaine", 60, "Monte, je te tiens !", "J'arrive !", "Tu pèses une tonne !", "Quelle vue de là-haut !",
                "0:" + S + ";500:0 0 30 20 -30 20 80 -90 -10 -90;2000:0 0 30 20 -30 20 80 -90 -10 -90;2300:0 0 86 146 106 148 80 -90 -10 -90;3300:0 0 86 146 106 148 80 -90 -10 -90;3800:0 0 85 146 106 149 6 0 -6 0;5000:0 0 85 146 106 149 6 0 -6 0;5400:0 0 86 146 106 148 80 -90 -10 -90;5800:0 0 30 20 -30 20 80 -90 -10 -90;6200:-4 -10 150 20 -150 -20 6 0 -6 0;6600:" + S,
                "0:" + S + ";400:0 0 10 12 -10 12 30 0 -20 0 0 0 14;800:0 0 10 12 -10 12 -20 0 30 0 0 0 26;1200:" + Cr + " 0 0 30;1600:-10 -10 160 20 -160 -20 40 -60 30 -50 76 0 50;2000:0 0 160 10 -160 -10 6 0 -6 0 63 0 60;3300:0 0 10 12 -10 12 6 0 -6 0 63 0 60;3800:0 0 10 12 -10 12 6 0 -6 0 82 0 60;4200:-6 -14 155 10 -155 -10 6 0 -6 0 82 0 60;5000:-6 -14 155 10 -155 -10 6 0 -6 0 82 0 60;5400:0 0 10 12 -10 12 6 0 -6 0 63 0 60;5800:-10 -10 150 20 -150 -20 40 -60 30 -50 40 0 40;6100:" + Cr + " 0 0 24;6400:0 0 10 12 -10 12 30 0 -20 0 0 0 10;6600:" + S, "saut@0.21 atterrit@0.3 tada@0.64 saut@0.85 atterrit@0.92");

            Duo sumo = Deux("Combat de sumo", 84, "En garde, gros bras !", "Je ne bougerai pas d'un pouce !", "Hors du cercle !", "La prochaine fois…",
                "0:" + S + ";400:0 0 60 40 -60 40 100 -20 -6 0;700:20 10 70 60 -60 60 40 -60 -30 -30;1100:0 0 60 40 -60 40 -6 0 100 -20;1400:20 10 70 60 -60 60 40 -60 -30 -30;1900:40 20 60 30 50 40 60 -90 -20 -40;2400:40 20 60 30 50 40 60 -90 -20 -40;2700:25 -10 52 65 37 65 40 -40 -40 0 0 0 8;3100:25 -10 52 65 37 65 40 -40 -40 0 0 0 8;3500:25 -10 57 66 39 70 50 -40 -40 0 0 0 16;3900:25 -10 49 63 36 61 30 -20 -50 0 0 0 26;4400:-6 -14 155 10 -155 -10 6 0 -6 0 0 0 26;4900:0 0 10 12 -10 12 30 0 -20 0 0 0 12;5400:" + S,
                "0:" + S + ";400:0 0 60 40 -60 40 100 -20 -6 0;700:20 10 70 60 -60 60 40 -60 -30 -30;1100:0 0 60 40 -60 40 -6 0 100 -20;1400:20 10 70 60 -60 60 40 -60 -30 -30;1900:40 20 60 30 50 40 60 -90 -20 -40;2400:40 20 60 30 50 40 60 -90 -20 -40;2700:25 -10 52 65 37 65 40 -40 -40 0 0 0 8;3100:25 -10 52 65 37 65 40 -40 -40 0 0 0 8;3500:20 -10 59 41 48 36 30 -30 -30 0 0 0 0;3900:-20 -20 150 40 -150 -40 20 -20 -20 -10 0 0 -12;4200:0 10 25 5 28 -5 15 0 12 0 0 -75 -24;4600:" + Cr + " 0 0 -16;5000:-4 -10 -12 93 -35 105 6 0 -6 0 0 0 -6;5400:" + S, "coup@0.13 coup@0.26 coup@0.5 glisse@0.65 rebond@0.77 tada@0.81");
            sumo.A.Objet = "sumoarene"; sumo.B.Objet = "sumo"; sumo.Hasard = true;

            Duo volley = Deux("Passes de volley", 140, "Manchette !", "Belle passe !", "Je l'avais presque !", "Point pour moi !",
                "0:" + S + ";200:10 0 3 72 -4 86 20 -30 -20 -30;400:0 -10 30 74 26 86 10 -10 -10 -10;800:10 0 40 60 30 60 20 -30 -20 -30;2600:10 0 40 60 30 60 20 -30 -20 -30;2800:-6 -20 126 47 133 47 20 -30 -20 -30;3000:-10 -20 123 42 129 46 6 0 -6 0 4;3600:10 0 40 60 30 60 20 -30 -20 -30;3900:0 0 120 0 115 0 -20 0 -30 0 20 60 20;4200:" + Ventre + " 26;4500:" + Cr + " 0 0 12;4800:" + S,
                "0:" + S + ";600:10 0 40 60 30 60 20 -30 -20 -30;1400:10 0 3 72 -4 86 20 -30 -20 -30;1600:0 -10 30 74 26 86 10 -10 -10 -10;2000:10 0 40 60 30 60 20 -30 -20 -30;3600:" + Cr + ";3900:-10 -20 170 -30 -35 105 10 -14 -14 -10 30;4050:20 6 110 20 -35 105 20 -20 -10 -10 26;4400:-6 -12 155 10 -155 -10 6 0 -6 0;4800:" + S, "pop@0.08 pop@0.33 pop@0.58 coup@0.83 rebond@0.9 rebond@0.95");
            volley.A.Objet = "volleyduo"; volley.Hasard = true;

            Deux("Se racontent une blague", 70, "Tu connais celle du stickman ?", "Non, raconte !", "Elle est bonne, hein ?", "J'ai mal au ventre de rire !",
                "0:" + S + ";400:0 0 37 64 -35 105 6 0 -6 0;700:0 -6 81 46 -35 105 6 0 -6 0;1000:0 0 120 30 -120 -30 6 0 -6 0;1300:0 -6 99 45 23 54 6 0 -6 0;1600:0 0 150 20 -150 -20 6 0 -6 0 2;1900:0 0 37 64 -35 105 6 0 -6 0;2200:0 -10 99 28 -35 105 6 0 -6 0;2600:0 0 30 20 -30 20 6 0 -6 0;3000:-6 -10 -35 105 -45 112 6 0 -6 0;4600:-6 -10 -35 105 -45 112 6 0 -6 0;5000:0 10 -35 105 -45 112 10 -10 -10 0;5600:" + S,
                "0:" + S + ";2600:0 0 57 135 -35 105 6 0 -6 0;2900:10 20 74 148 -14 169 6 0 -6 0;3200:30 20 -75 128 -56 91 20 -20 -10 0;3400:40 30 -71 102 -63 83 20 -20 -10 0;3600:" + Dos + ";3800:0 10 25 5 28 -5 60 -40 50 -30 0 -75;4000:" + Dos + ";4200:0 10 25 5 28 -5 60 -40 50 -30 0 -75;4400:" + Dos + ";4800:" + Cr + ";5200:0 0 57 135 -214 135 6 0 -6 0;5600:" + S, "pop@0.5 rebond@0.65 rebond@0.72 tada@0.85");

            Deux("Courbettes de plus en plus basses", 70, "Après vous !", "Non, après vous !", "Bon… ensemble ?", "Ensemble !",
                "0:" + S + ";300:15 10 10 12 -10 12 6 0 -6 0;700:" + S + ";1500:40 20 10 12 -10 12 6 0 -6 0;1900:" + S + ";2700:70 20 10 12 -10 12 6 0 -6 0;3100:" + S + ";3900:" + Cr + ";4200:60 30 10 12 -10 12 0 -90 -4 -86;4600:" + Ventre + ";5600:" + Ventre + ";6000:" + Cr + ";6400:-4 -10 -35 105 -45 112 6 0 -6 0;6800:" + S,
                "0:" + S + ";900:25 10 10 12 -10 12 6 0 -6 0;1300:" + S + ";2100:55 20 10 12 -10 12 6 0 -6 0;2500:" + S + ";3300:90 20 10 12 -10 12 6 0 -6 0;3700:" + S + ";4200:" + Cr + ";4500:60 30 10 12 -10 12 0 -90 -4 -86;4900:" + Ventre + ";5600:" + Ventre + ";6000:" + Cr + ";6400:-4 -10 -35 105 -45 112 6 0 -6 0;6800:" + S, "pop@0.05 pop@0.14 pop@0.23 coup@0.68 tada@0.92");

            Duo cache = Deux("Cache-cache", 120, "Je compte jusqu'à dix !", "Tu ne me trouveras jamais !", "Trouvé !", "Mon buisson était trop petit…",
                "0:" + S + ";300:0 10 130 120 -130 -120 6 0 -6 0;2400:0 10 130 120 -130 -120 6 0 -6 0;2700:0 -6 -35 105 -45 112 6 0 -6 0;3000:0 0 70 70 -35 105 6 0 -6 0;3300:0 0 10 12 -10 12 30 0 -20 0 0 0 12;3600:0 0 10 12 -10 12 -20 0 30 0 0 0 24;3900:0 -10 76 106 -35 105 6 0 -6 0 0 0 30;4300:0 20 76 106 -35 105 6 0 -6 0 0 0 30;4700:20 20 -6 143 -35 105 20 -20 -10 0 0 0 34;5000:0 0 57 75 -35 105 6 0 -6 0 0 0 34;5500:-6 -14 150 20 -150 -20 6 0 -6 0 0 0 20;6000:" + S,
                "0:" + S + ";400:0 0 10 12 -10 12 30 0 -20 0 0 0 10;700:0 0 10 12 -10 12 -20 0 30 0 0 0 20;1000:0 0 10 12 -10 12 30 0 -20 0 0 0 30;1300:" + Cr + " 0 0 34;1500:30 -10 30 25 -40 25 62 -112 52 -104 0 0 34;4900:30 -10 30 25 -40 25 62 -112 52 -104 0 0 34;5100:-10 -14 160 20 -160 -20 6 0 -6 0 10 0 34;5500:0 0 10 12 -10 12 6 0 -6 0 0 0 20;6000:" + S, "pop@0.06 glisse@0.2 tada@0.84 pop@0.85");
            cache.B.Objet = "grandbuisson";

            Duo tango = Deux("Tango à deux", 60, "M'accordez-vous ce tango ?", "Avec plaisir !", "Olé !", "Quel danseur !",
                "0:" + S + ";300:0 -10 70 70 23 54 6 0 -6 0;800:0 -10 76 66 22 63 40 0 -20 0 0 0 10;1300:0 -10 71 69 23 55 -10 0 40 -10 0 0 20;1800:0 -10 76 66 22 63 40 0 -20 0 0 0 30;2100:0 -16 70 70 23 54 6 0 -6 0 0 0 30;2600:0 -10 76 66 22 63 -20 0 30 0 0 0 20;3100:0 -10 76 66 22 63 30 0 -20 0 0 0 10;3600:0 -10 76 66 22 63 -20 0 30 0 0 0 0;4000:0 -16 70 70 23 54 6 0 -6 0;4400:30 10 27 120 13 87 50 -40 -30 0 0 0 20;5300:30 10 27 120 13 87 50 -40 -30 0 0 0 20;5700:0 0 70 70 23 54 6 0 -6 0;6000:" + S,
                "0:" + S + ";300:0 -10 70 70 23 54 6 0 -6 0;800:0 -10 76 66 22 63 -20 0 30 0 0 0 -10;1300:0 -10 71 69 23 55 30 0 -10 0 0 0 -20;1800:0 -10 76 66 22 63 -20 0 30 0 0 0 -30;2100:0 -16 70 70 23 54 6 0 -6 0 0 0 -30;2600:0 -10 76 66 22 63 30 0 -20 0 0 0 -20;3100:0 -10 76 66 22 63 -20 0 30 0 0 0 -10;3600:0 -10 76 66 22 63 30 0 -20 0 0 0 0;4000:0 -16 70 70 23 54 6 0 -6 0;4400:-40 -20 66 53 160 20 40 -60 -10 0 0 -10 10;5300:-40 -20 66 53 160 20 40 -60 -10 0 0 -10 10;5700:0 0 70 70 23 54 6 0 -6 0;6000:" + S, "note@0.05 note@0.3 note@0.55 tada@0.75");
            tango.A.Objet = "rosebouche";

            Duo piece = Deux("Pile ou face", 80, "Pile ou face ?", "Face !", "Pile ! J'ai gagné !", "Deux sur trois ?",
                "0:" + S + ";300:0 0 22 74 -35 105 6 0 -6 0;800:0 0 22 74 -35 105 6 0 -6 0;1000:0 -10 37 82 -35 105 6 0 -6 0;1300:0 -20 22 74 -35 105 6 0 -6 0;1800:0 -20 22 74 -35 105 6 0 -6 0;2100:0 0 22 74 9 84 6 0 -6 0;2400:0 0 22 74 17 87 6 0 -6 0;2800:10 10 20 78 10 97 6 0 -6 0;3300:10 10 20 78 10 97 6 0 -6 0;3700:-6 -14 150 20 -150 -20 6 0 -6 0 4;4100:-6 -14 160 20 -160 -20 6 0 -6 0;4600:0 0 -35 105 -45 112 6 0 -6 0;5000:" + S,
                "0:" + S + ";500:0 -10 57 135 -35 105 6 0 -6 0;900:0 -10 160 20 -35 105 6 0 -6 0;1300:0 -20 57 135 -35 105 6 0 -6 0;1800:0 -20 57 135 -35 105 6 0 -6 0;2200:10 10 -35 105 -45 112 6 0 -6 0;2800:20 20 10 12 -10 12 6 0 -6 0;3300:20 20 10 12 -10 12 6 0 -6 0;3700:20 30 15 100 10 105 6 0 -6 0;4600:20 30 15 100 10 105 6 0 -6 0;5000:" + S, "pop@0.2 glisse@0.3 coup@0.42 tada@0.56");
            piece.A.Objet = "pieceduo";

            Duo reveil = Deux("Réveille un ami qui dort debout", 60, "Hé ho ? Tu dors ?", "Zzz…", "Bien dormi ?", "Je ne dormais pas !",
                "0:" + S + ";400:0 0 49 75 -35 105 6 0 -6 0;800:0 0 96 20 -35 105 6 0 -6 0 0 0 6;1000:0 0 96 20 -35 105 6 0 -6 0 0 0 6;1200:0 0 75 67 -35 105 6 0 -6 0 0 0 6;1400:0 0 96 20 -35 105 6 0 -6 0 0 0 6;1600:0 0 75 67 -35 105 6 0 -6 0 0 0 6;2000:0 10 45 101 -35 105 6 0 -6 0 0 0 6;2300:10 0 64 90 -35 105 6 0 -6 0 0 0 10;2500:10 0 64 90 -35 105 6 0 -6 0 0 0 10;2900:0 -10 -35 105 -45 112 6 0 -6 0 0 0 6;3300:10 0 76 140 74 148 6 0 -6 0 0 0 10;3500:14 -6 94 144 99 151 6 0 -6 0 0 0 12;3900:14 -6 94 144 99 151 6 0 -6 0 0 0 12;4300:0 10 -35 105 -45 112 6 0 -6 0 0 0 6;4800:-6 -10 61 53 -35 105 6 0 -6 0;5200:" + S,
                "0:" + S + ";300:0 30 10 0 -10 0 6 0 -6 0;1000:2 34 10 0 -10 0 6 0 -6 0;1700:0 30 10 0 -10 0 6 0 -6 0;2400:2 34 10 0 -10 0 6 0 -6 0;3100:0 30 10 0 -10 0 6 0 -6 0;3500:0 30 10 0 -10 0 6 0 -6 0;3700:-20 -20 150 40 -150 -40 20 -20 -20 -10 20;3900:-20 -20 150 40 -150 -40 20 -20 -20 -10 6 0 -6;4200:0 10 25 5 28 -5 15 0 12 0 0 -75 -16;4700:" + Cr + " 0 0 -10;5200:" + S, "pop@0.46 pop@0.48 energie@0.65 saut@0.71 rebond@0.8");
            reveil.A.Objet = "criondes"; reveil.B.Objet = "dortdebout";

            Duo echecs = Deux("Partie d'échecs", 70, "À toi de jouer.", "Hmm… laisse-moi réfléchir.", "Mauvais perdant !", "C'était un accident !",
                "0:" + S + ";300:" + Cr + ";600:10 0 -17 103 -22 100 80 -80 74 -76;1000:15 10 17 102 -33 108 80 -80 74 -76;1300:15 10 28 87 -33 108 80 -80 74 -76;1600:10 0 -17 103 -22 100 80 -80 74 -76;2400:10 0 51 159 -22 100 80 -80 74 -76;3000:10 0 51 159 -22 100 80 -80 74 -76;3400:15 10 23 95 -33 108 80 -80 74 -76;3700:10 0 -17 103 -22 100 80 -80 74 -76;4400:-10 -20 150 40 -150 -40 80 -80 74 -76;4900:-10 -20 150 40 -150 -40 80 -80 74 -76;5300:10 10 -17 103 -22 100 80 -80 74 -76;5700:" + Cr + ";6000:" + S,
                "0:" + S + ";300:" + Cr + ";600:10 0 -17 103 -22 100 80 -80 74 -76;1600:10 0 -17 103 -22 100 80 -80 74 -76;2000:15 10 23 95 -33 108 80 -80 74 -76;2300:10 0 -17 103 -22 100 80 -80 74 -76;3700:10 0 -17 103 -22 100 80 -80 74 -76;3900:10 10 51 159 -22 100 80 -80 74 -76;4100:20 20 14 90 8 97 80 -80 74 -76;4300:-10 -20 160 0 150 20 80 -80 74 -76;4800:0 0 15 100 10 105 80 -80 74 -76;5300:0 0 15 100 10 105 80 -80 74 -76;5700:" + Cr + ";6000:" + S, "pop@0.22 pop@0.36 pop@0.57 coup@0.7 glisse@0.72 rebond@0.8 rebond@0.84");
            echecs.A.Objet = "echiquierduo"; echecs.B.Objet = "chaisesimple";

            // le marionnettiste, debout sur un tabouret, tient la croix ; les fils descendent jusqu'aux mains et à la tête de B
            Duo pantin = Deux("Le marionnettiste et sa marionnette", 44, "Et maintenant, le spectacle !", "…", "Reviens, petite marionnette !", "Je suis libre !",
                "0:" + S + ";300:" + Cr + ";550:-10 -10 160 20 -160 -20 30 -50 20 -40 50;800:0 0 117 41 107 61 6 0 -6 0 40;1300:0 0 117 41 107 61 6 0 -6 0 40;1600:0 0 120 49 105 52 6 0 -6 0 40;1900:0 0 131 14 100 76 6 0 -6 0 40;2200:0 0 120 49 105 52 6 0 -6 0 40;2500:0 0 131 14 100 76 6 0 -6 0 40;2900:0 0 135 11 118 46 6 0 -6 0 40;3400:10 10 96 89 90 100 6 0 -6 0 40;3900:0 0 117 41 107 61 6 0 -6 0 40;4800:0 10 117 41 107 61 6 0 -6 0 40;5100:-10 -20 150 40 -150 -40 6 0 -6 0 40;5500:" + Cr + " 40;5800:-10 -10 150 20 -150 -20 30 -50 20 -40 10 0 -10;6000:" + S,
                "0:" + S + ";800:20 40 10 10 -10 10 20 -40 -20 -30;1300:0 0 100 -20 -100 20 6 0 -6 0 4;1600:0 10 160 0 10 12 6 0 -6 0;1900:0 -10 10 12 -160 0 6 0 -6 0;2200:0 10 160 0 10 12 80 -60 -6 0;2500:0 -10 10 12 -160 0 -6 0 80 -60;2900:0 0 150 10 -150 -10 6 0 -6 0 12;3400:50 30 60 20 -60 20 6 0 -6 0;3900:0 0 100 -20 -100 20 6 0 -6 0;4300:0 0 150 40 -150 -40 6 0 -6 0;4500:-10 -20 160 60 -160 -60 20 -20 -20 -10 10;4800:0 0 10 12 -10 12 30 0 -20 0 0 0 -10;5200:-6 -14 155 10 -155 -10 6 0 -6 0 0 0 -20;5600:-6 -14 155 10 -155 -10 6 0 -6 0 4 0 -20;6000:" + S, "saut@0.08 pop@0.27 pop@0.32 pop@0.37 pop@0.42 saut@0.48 coup@0.74 tada@0.86");
            pantin.A.Objet = "marionnettiste"; pantin.B.Objet = "marionnettefils";
        }

        // ------------------------------------------------------------ combinaisons : démarches x bras, postures x gestes, sauts x bras, enchaînements

        static double Lisse(double u) { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); }

        static Action<double, double, double, double[]> Allure(double A, double K, double flex, double assise, double penche, double rebond, double roulis)
        {
            return (f, s, c, p) =>
            {
                p[I.Ha1] = A * s + assise; p[I.Ha2] = -A * s + assise;
                p[I.Ge1] = -(flex + K * Math.Max(0, c)); p[I.Ge2] = -(flex + K * Math.Max(0, -c));
                p[I.Torse] = penche + roulis * s; p[I.Tete] = -penche * 0.4; p[I.Air] = rebond * Math.Abs(s);
                p[I.Ep1] = -20 * s; p[I.Co1] = 14; p[I.Ep2] = 20 * s; p[I.Co2] = 14;
            };
        }

        static void Combinaisons()
        {
            // --- quatorze démarches, vingt-quatre façons de tenir ses bras
            var nomsAllures = new[] { "Marche chaloupée", "Pas glissés", "Grandes foulées", "Petits sauts", "Pas lourds", "Trottinement", "Marche en canard", "Galop", "Marche raide", "Course légère", "Grand trot", "À petits pas", "À reculons", "Pas de velours", "Marche sautée", "Marche en fentes", "Gambade", "Pas sur ressorts", "Pas de géant au ras du sol", "Marche de zombie", "Course de dessin animé", "Pas de cow-boy", "Pas d'astronaute", "Pas de pingouin", "Marche de robot", "Démarche de super-héros", "Pas de sumo", "Marche de somnambule" };
            var vitesses = new double[] { 55, 60, 130, 100, 40, 130, 34, 170, 55, 220, 110, 40, -55, 45, 105, 62, 125, 84, 52, 36, 230, 55, 70, 30, 45, 80, 32, 28 };
            var periodes = new[] { 1.1, 1.0, 0.9, 0.55, 1.3, 0.42, 0.7, 0.5, 0.9, 0.46, 0.6, 0.32, 0.95, 1.2, 0.8, 1.4, 0.72, 0.72, 1.5, 1.7, 0.32, 1.25, 1.6, 0.42, 1.0, 0.95, 1.4, 1.5 };
            var allures = new[]
            {
                Allure(24, 34, 0, 0, -2, 0, 9), Allure(28, 5, 4, 0, 6, 0, 2), Allure(44, 40, 0, 0, 6, 3, 2), Allure(26, 70, 0, 0, 2, 17, 2), Allure(22, 50, 6, 4, 12, 0, 6), Allure(22, 62, 4, 2, 8, 3, 1), Allure(16, 12, 92, 56, 14, 0, 6),
                // galop : les deux jambes partent presque ensemble ; grand trot : les genoux montent haut
                (f, s, c, p) => { double r = Math.Sin(f - 0.9); p[I.Ha1] = 36 * s; p[I.Ha2] = 36 * r; p[I.Ge1] = -10 - 44 * Math.Max(0, c); p[I.Ge2] = -10 - 44 * Math.Max(0, Math.Cos(f - 0.9)); p[I.Air] = 14 * Math.Max(0, Math.Sin(f + 0.6)); p[I.Torse] = 10; p[I.Ep1] = 60; p[I.Co1] = 40; p[I.Ep2] = 54; p[I.Co2] = 46; },
                Allure(28, 0, 0, 0, 0, 0, 1), Allure(40, 90, 4, 2, 12, 8, 2),
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = -8 + 74 * u; p[I.Ge1] = -6 - 90 * u; p[I.Ha2] = -8 + 74 * d; p[I.Ge2] = -6 - 90 * d; p[I.Air] = 6 * Math.Abs(s); p[I.Torse] = -4; p[I.Ep1] = 30 * d - 20 * u; p[I.Co1] = 70; p[I.Ep2] = 30 * u - 20 * d; p[I.Co2] = 70; },
                Allure(10, 22, 4, 2, 4, 0, 1), Allure(22, 30, 4, 0, -4, 0, 2), Allure(24, 60, 30, 22, 20, 0, 3),
                // marche sautée : un petit saut sur chaque appui ; fentes : il descend, le genou arrière près du sol, puis se relève et change de jambe
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = -14 + 78 * u; p[I.Ge1] = -8 - 84 * u; p[I.Ha2] = -14 + 78 * d; p[I.Ge2] = -8 - 84 * d; p[I.Air] = 15 * Math.Abs(s); p[I.Torse] = 4; p[I.Ep1] = 44 * d - 24 * u; p[I.Co1] = 40; p[I.Ep2] = 44 * u - 24 * d; p[I.Co2] = 40; },
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 74 * u - 14 * d; p[I.Ge1] = -8 - 78 * u - 84 * d; p[I.Ha2] = 74 * d - 14 * u; p[I.Ge2] = -8 - 78 * d - 84 * u; p[I.Torse] = 5; p[I.Ep1] = 40 * d - 30 * u; p[I.Co1] = 60; p[I.Ep2] = 40 * u - 30 * d; p[I.Co2] = 60; },
                // gambade : un grand bond sur chaque jambe ; ressorts : il rebondit à chaque pas ; au ras du sol : de longs pas, les genoux pliés
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = -22 + 92 * u; p[I.Ge1] = -12 - 88 * u; p[I.Ha2] = -22 + 92 * d; p[I.Ge2] = -12 - 88 * d; p[I.Air] = 20 * Math.Abs(s); p[I.Torse] = 4; p[I.Tete] = -4 + 8 * c; p[I.Ep1] = 100 * d - 60 * u; p[I.Co1] = 20; p[I.Ep2] = 100 * u - 60 * d; p[I.Co2] = 20; },
                Allure(24, 26, 0, 0, 0, 18, 2), Allure(42, 34, 58, 34, 30, 0, 2),
                // zombie : une jambe avance, l'autre traîne, raide ; dessin animé : les jambes font la roue, le corps penché ; cow-boy : genoux un peu pliés, il se balance
                (f, s, c, p) => { p[I.Ha1] = 2 + 26 * s; p[I.Ge1] = -(4 + 30 * Math.Max(0, c)); p[I.Ha2] = -4 - 18 * s; p[I.Ge2] = -2; p[I.Torse] = 12 + 4 * s; p[I.Tete] = 16 - 6 * c; p[I.Air] = 2 * Math.Abs(s); p[I.Ep1] = 82 + 6 * s; p[I.Co1] = 8; p[I.Ep2] = 78 - 6 * s; p[I.Co2] = 12; },
                (f, s, c, p) => { p[I.Ha1] = 20 + 62 * s; p[I.Ge1] = -(30 + 70 * Math.Max(0, c)); p[I.Ha2] = 20 - 62 * s; p[I.Ge2] = -(30 + 70 * Math.Max(0, -c)); p[I.Torse] = 24; p[I.Tete] = -14; p[I.Air] = 14 + 6 * Math.Abs(c); p[I.Ep1] = -50 * s; p[I.Co1] = 80; p[I.Ep2] = 50 * s; p[I.Co2] = 80; },
                Allure(24, 22, 14, 0, -6, 3, 6),
                // astronaute : de lents bonds, comme sur la Lune ; pingouin : de tout petits pas raides, il se dandine ; robot : des pas saccadés ; super-héros : le torse bombé, de grands pas assurés
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = -10 + 52 * u; p[I.Ge1] = -10 - 36 * u; p[I.Ha2] = -10 + 52 * d; p[I.Ge2] = -10 - 36 * d; p[I.Air] = 26 * Math.Abs(s); p[I.Torse] = 6; p[I.Tete] = -4; p[I.Ep1] = 20 + 36 * d; p[I.Co1] = 30; p[I.Ep2] = 20 + 36 * u; p[I.Co2] = 30; },
                (f, s, c, p) => { p[I.Ha1] = 9 * s; p[I.Ha2] = -9 * s; p[I.Ge1] = -4 * Math.Max(0, c); p[I.Ge2] = -4 * Math.Max(0, -c); p[I.Torse] = -2 + 8 * s; p[I.Tete] = -4 * s; p[I.Air] = 2 * Math.Abs(s); p[I.Ep1] = 24; p[I.Co1] = -10; p[I.Ep2] = -24; p[I.Co2] = 10; },
                (f, s, c, p) => { double w = Math.Tanh(4 * s), k = Math.Tanh(4 * c); p[I.Ha1] = 24 * w; p[I.Ha2] = -24 * w; p[I.Ge1] = -4 - 16 * Math.Max(0, k); p[I.Ge2] = -4 - 16 * Math.Max(0, -k); p[I.Tete] = 5 * Math.Tanh(4 * Math.Sin(2 * f)); p[I.Ep1] = -30 * w; p[I.Co1] = 90; p[I.Ep2] = 30 * w; p[I.Co2] = 90; },
                (f, s, c, p) => { p[I.Ha1] = 34 * s; p[I.Ha2] = -34 * s; p[I.Ge1] = -(4 + 30 * Math.Max(0, c)); p[I.Ge2] = -(4 + 30 * Math.Max(0, -c)); p[I.Torse] = -7; p[I.Tete] = -6; p[I.Air] = 2 * Math.Abs(s); p[I.Ep1] = -26 * s; p[I.Co1] = 16; p[I.Ep2] = 26 * s; p[I.Co2] = 16; },
                // sumo : de lourds pas écartés, les genoux pliés ; somnambule : de petits pas lents, la tête renversée en arrière
                Allure(26, 30, 30, 10, -2, 0, 3),
                (f, s, c, p) => { p[I.Ha1] = 14 * s; p[I.Ha2] = -14 * s; p[I.Ge1] = -(2 + 10 * Math.Max(0, c)); p[I.Ge2] = -(2 + 10 * Math.Max(0, -c)); p[I.Torse] = -5; p[I.Tete] = -16 + 4 * Math.Sin(2 * f); p[I.Ep1] = 90; p[I.Co1] = 0; p[I.Ep2] = 86; p[I.Co2] = 4; },
            };
            var nomsPort = new[] { "bras croisés", "mains sur les hanches", "mains dans le dos", "bras ballants", "en applaudissant", "poings en l'air", "bras en avion", "en saluant", "en haussant les épaules", "mains sur la tête", "en se grattant la tête", "coucou des deux mains",
                "en boxant", "bras en moulin", "en jouant du tambour", "une main en visière", "le doigt pointé devant", "bras en V", "mains dans les poches", "en se frottant les mains", "en claquant des doigts", "en battant des ailes", "en chantant", "en réfléchissant",
                "en tirant une corde", "en faisant tournoyer un lasso", "en portant un carton", "en nageant le crawl",
                "couronne sur la tête", "cape au vent", "lunettes de soleil", "bandeau de ninja", "casque de chantier", "toque de chef", "mallette à la main", "jetpack au dos",
                "mains sur les oreilles", "en s'éventant", "en secouant des maracas",
                "le nez sur son téléphone", "avec un ballon au bout d'un fil", "sous son parapluie",
                "un seau à la main", "une torche à la main", "l'épée à la main", "en croquant une pomme" };
            var costumes = new Dictionary<string, string> { { "couronne sur la tête", "couronne" }, { "cape au vent", "cape" }, { "lunettes de soleil", "lunettes" }, { "bandeau de ninja", "bandeau" }, { "casque de chantier", "casque" }, { "toque de chef", "toque" }, { "mallette à la main", "mallette" }, { "jetpack au dos", "jetpack" } };
            var port = new Action<double, double, double, double[]>[]
            {
                (f, s, c, p) => { p[I.Ep1] = 35; p[I.Co1] = 115; p[I.Ep2] = 45; p[I.Co2] = 105; },
                (f, s, c, p) => { p[I.Ep1] = -35; p[I.Co1] = 105; p[I.Ep2] = -45; p[I.Co2] = 112; },
                (f, s, c, p) => { p[I.Ep1] = -30; p[I.Co1] = -60; p[I.Ep2] = -35; p[I.Co2] = -55; p[I.Tete] += 4; },
                (f, s, c, p) => { p[I.Ep1] = 8 + 8 * Math.Sin(f + 0.8); p[I.Co1] = 4; p[I.Ep2] = 6 + 8 * Math.Sin(f + 1.6); p[I.Co2] = 4; p[I.Torse] += 10; p[I.Tete] += 24; },
                (f, s, c, p) => { double w = Math.Sin(4 * f); p[I.Ep1] = 52 + 8 * w; p[I.Co1] = 68 - 8 * w; p[I.Ep2] = 70 - 8 * w; p[I.Co2] = 50 + 8 * w; },
                (f, s, c, p) => { p[I.Ep1] = 160 + 16 * Math.Sin(2 * f); p[I.Co1] = 24; p[I.Ep2] = 160 - 16 * Math.Sin(2 * f); p[I.Co2] = 24; p[I.Tete] -= 6; },
                (f, s, c, p) => { p[I.Ep1] = 90 + 14 * s; p[I.Co1] = 0; p[I.Ep2] = -90 + 14 * s; p[I.Co2] = 0; p[I.Torse] += 5 * s; },
                (f, s, c, p) => { p[I.Ep1] = 150; p[I.Co1] = 45 + 28 * Math.Sin(2 * f); },
                (f, s, c, p) => { double w = Math.Sin(2 * f); p[I.Ep1] = 28 + 10 * w; p[I.Co1] = 60 + 24 * w; p[I.Ep2] = -24 - 10 * w; p[I.Co2] = -60 - 24 * w; p[I.Tete] += 6 * w; },
                (f, s, c, p) => { p[I.Ep1] = 150; p[I.Co1] = 130; p[I.Ep2] = 146; p[I.Co2] = 134; },
                (f, s, c, p) => { p[I.Ep1] = 150; p[I.Co1] = 115 + 10 * Math.Sin(5 * f); p[I.Tete] += 8; },
                (f, s, c, p) => { double w = Math.Sin(3 * f); p[I.Ep1] = 150; p[I.Co1] = 24 + 24 * w; p[I.Ep2] = -150; p[I.Co2] = -24 - 24 * w; },
                (f, s, c, p) => { p[I.Ep1] = 78; p[I.Co1] = 100 - 96 * Math.Max(0, Math.Sin(2 * f)); p[I.Ep2] = 68; p[I.Co2] = 104 - 98 * Math.Max(0, -Math.Sin(2 * f)); },
                (f, s, c, p) => { p[I.Ep1] = f * 57.2958; p[I.Co1] = 8; p[I.Ep2] = f * 57.2958 + 180; p[I.Co2] = 8; },
                (f, s, c, p) => { double w = Math.Sin(4 * f); p[I.Ep1] = 60; p[I.Co1] = 34 + 26 * w; p[I.Ep2] = 54; p[I.Co2] = 40 - 26 * w; },
                (f, s, c, p) => { p[I.Ep1] = 112; p[I.Co1] = 122; p[I.Tete] += 10 * Math.Sin(f); },
                (f, s, c, p) => { p[I.Ep1] = 92 + 4 * s; p[I.Co1] = 0; },
                (f, s, c, p) => { p[I.Ep1] = 152 + 6 * s; p[I.Co1] = 0; p[I.Ep2] = -152 + 6 * s; p[I.Co2] = 0; p[I.Tete] -= 8; },
                (f, s, c, p) => { p[I.Ep1] = -14 + 4 * s; p[I.Co1] = 44; p[I.Ep2] = -20 - 4 * s; p[I.Co2] = 48; },
                (f, s, c, p) => { double w = Math.Sin(4 * f); p[I.Ep1] = 56 + 5 * w; p[I.Co1] = 68 - 5 * w; p[I.Ep2] = 60 - 5 * w; p[I.Co2] = 66 + 5 * w; },
                (f, s, c, p) => { double w = Math.Sin(2 * f); p[I.Ep1] = 50 + 10 * w; p[I.Co1] = 86 + 14 * w; p[I.Ep2] = -40 + 10 * w; p[I.Co2] = 90 - 14 * w; p[I.Tete] += 7 * w; },
                (f, s, c, p) => { double w = Math.Sin(2 * f); p[I.Ep1] = 92 + 40 * w; p[I.Co1] = 12 * w; p[I.Ep2] = -92 - 40 * w; p[I.Co2] = -12 * w; },
                (f, s, c, p) => { p[I.Ep1] = 70 + 14 * s; p[I.Co1] = 40; p[I.Ep2] = -50 + 14 * s; p[I.Co2] = -20; p[I.Tete] -= 12; },
                (f, s, c, p) => { p[I.Ep1] = 55; p[I.Co1] = 126; p[I.Ep2] = 22; p[I.Co2] = 95; p[I.Tete] += 10; },
                // tirer une corde : les mains se relaient ; lasso ; carton ; crawl
                (f, s, c, p) => { double w = Math.Sin(2 * f); p[I.Ep1] = 64 + 24 * w; p[I.Co1] = 40 - 34 * w; p[I.Ep2] = 64 - 24 * w; p[I.Co2] = 40 + 34 * w; },
                (f, s, c, p) => { p[I.Ep1] = 176 + 22 * Math.Cos(3 * f); p[I.Co1] = 22 * Math.Sin(3 * f); p[I.Ep2] = -35; p[I.Co2] = 105; },
                (f, s, c, p) => { p[I.Ep1] = 46 + 3 * Math.Sin(2 * f); p[I.Co1] = 50; p[I.Ep2] = 34 + 3 * Math.Sin(2 * f); p[I.Co2] = 60; p[I.Torse] -= 4; },
                (f, s, c, p) => { p[I.Ep1] = -f * 57.2958; p[I.Co1] = 14; p[I.Ep2] = 180 - f * 57.2958; p[I.Co2] = 14; p[I.Torse] += 10; },
                // les costumes : couronne (bras royaux), cape (poings sur les hanches), lunettes, bandeau (bras en arrière), casque, toque (il touille), mallette, jetpack (mains sur les manettes)
                (f, s, c, p) => { p[I.Ep1] = 140; p[I.Co1] = 40 + 16 * Math.Sin(2 * f); p[I.Ep2] = -35; p[I.Co2] = 105; p[I.Tete] -= 4; },
                (f, s, c, p) => { p[I.Ep1] = -35; p[I.Co1] = 105; p[I.Ep2] = -45; p[I.Co2] = 112; p[I.Torse] -= 4; },
                (f, s, c, p) => { p[I.Ep1] = -26 * s; p[I.Co1] = 22; p[I.Ep2] = -20; p[I.Co2] = 48; p[I.Tete] += 8 * Math.Sin(2 * f); },
                (f, s, c, p) => { p[I.Ep1] = -70 + 4 * s; p[I.Co1] = -10; p[I.Ep2] = -62 - 4 * s; p[I.Co2] = -10; p[I.Torse] += 12; },
                (f, s, c, p) => { double w = Math.Sin(2 * f); p[I.Ep1] = 96 + 8 * w; p[I.Co1] = 4; p[I.Ep2] = -35; p[I.Co2] = 105; },
                (f, s, c, p) => { p[I.Ep1] = 46 + 12 * Math.Cos(3 * f); p[I.Co1] = 50 + 12 * Math.Sin(3 * f); p[I.Ep2] = 30; p[I.Co2] = 74; },
                (f, s, c, p) => { p[I.Ep1] = 10 + 8 * s; p[I.Co1] = 2; p[I.Ep2] = 30 * s; p[I.Co2] = 20; },
                (f, s, c, p) => { p[I.Ep1] = 24; p[I.Co1] = 62; p[I.Ep2] = 18; p[I.Co2] = 66; p[I.Air] += 4 + 4 * Math.Abs(s); },
                // il se bouche les oreilles ; il s'évente ; les maracas
                (f, s, c, p) => { p[I.Ep1] = 150; p[I.Co1] = 128; p[I.Ep2] = -150; p[I.Co2] = -128; p[I.Tete] += 8 * Math.Sin(2 * f); },
                (f, s, c, p) => { p[I.Ep1] = 66 + 5 * Math.Sin(4 * f); p[I.Co1] = 108 + 10 * Math.Sin(4 * f); p[I.Ep2] = -35; p[I.Co2] = 105; p[I.Tete] -= 5; },
                (f, s, c, p) => { double w = Math.Sin(4 * f); p[I.Ep1] = 78 + 22 * w; p[I.Co1] = 66; p[I.Ep2] = 60 - 22 * w; p[I.Co2] = 74; p[I.Tete] += 6 * w; },
                // le téléphone ; le ballon au bout d'un fil ; le parapluie (une seule main : l'autre bras reste celui de la démarche)
                (f, s, c, p) => { p[I.Ep1] = 55; p[I.Co1] = 115; p[I.Tete] += 20; },
                (f, s, c, p) => { p[I.Ep1] = 60; p[I.Co1] = 34; p[I.Tete] -= 6; },
                (f, s, c, p) => { p[I.Ep1] = 60; p[I.Co1] = 110; },
                // un seau qui pend ; une torche levée devant lui ; l'épée pointée vers le sol, devant ; il croque une pomme
                (f, s, c, p) => { p[I.Ep1] = 8 + 4 * s; p[I.Co1] = 4; p[I.Torse] -= 2; },
                (f, s, c, p) => { p[I.Ep1] = 110 + 4 * s; p[I.Co1] = -24; p[I.Tete] -= 4; },
                (f, s, c, p) => { p[I.Ep1] = 24 + 4 * s; p[I.Co1] = 34; },
                (f, s, c, p) => { p[I.Ep1] = 32; p[I.Co1] = 140 + 8 * Math.Max(0, Math.Sin(2 * f)); p[I.Tete] -= 4; },
            };
            for (int i = 0; i < allures.Length; i++)
                for (int j = 0; j < port.Length; j++)
                {
                    var g = allures[i];
                    var b = port[j];
                    Anim a = Ajouter("Déplacements", nomsAllures[i] + " + " + nomsPort[j], periodes[i], 1, t =>
                    {
                        double f = 2 * Math.PI * t, s = Math.Sin(f), c = Math.Cos(f);
                        var p = new double[I.N];
                        g(f, s, c, p);
                        b(f, s, c, p);
                        return p;
                    });
                    a.Deplace = true;
                    a.Vitesse = vitesses[i];
                    a.Objet = nomsPort[j] == "en chantant" ? "note" : nomsPort[j] == "en réfléchissant" ? "question" : nomsPort[j] == "en faisant tournoyer un lasso" ? "lassotourne" : nomsPort[j] == "en portant un carton" ? "carton" : nomsPort[j] == "en s'éventant" ? "eventail" : nomsPort[j] == "en secouant des maracas" ? "maracas" : nomsPort[j] == "le nez sur son téléphone" ? "telephone" : nomsPort[j] == "avec un ballon au bout d'un fil" ? "ballonfil" : nomsPort[j] == "sous son parapluie" ? "parapluie" : nomsPort[j] == "un seau à la main" ? "seau" : nomsPort[j] == "une torche à la main" ? "torche" : nomsPort[j] == "l'épée à la main" ? "epee" : nomsPort[j] == "en croquant une pomme" ? "pomme" : null;
                    string costume;
                    if (costumes.TryGetValue(nomsPort[j], out costume)) { a.Objet = costume; a.Costume = true; }
                }

            // --- les gestes du haut du corps, mais assis, à genoux ou accroupi
            string[] debout = { "contrebasse", "douche", "haie", "Accroche", "télescope", "taxi", "à une porte", "écran", "page", "tableau", "S'abrite", "barbecue", "rase devant", "avion", "puits", "debout", "quai", "Dab", "travers une porte", "sur le mur", "Ajuste sa cape", "contre la vitre" };
            var postures = new[] { "Assis sur un bloc", "Assis par terre", "Un genou à terre", "Accroupi", "À genoux", "En tailleur", "Sur une jambe", "Assis sur une chaise", "Dans son bain" };
            var basCorps = new[] { L("2 0 0 0 0 0 80 -80 74 -76 22"), L("-8 0 0 0 0 0 90 0 84 0"), L("2 0 0 0 0 0 80 -90 -10 -90"), L("14 0 0 0 0 0 62 -112 52 -104"),
                L("0 0 0 0 0 0 5 -95 -5 -90"), L("-4 0 0 0 0 0 88 -158 82 -152"), L("2 0 0 0 0 0 40 -120 -2 0"), L("2 0 0 0 0 0 86 -86 80 -82"), L("-14 0 0 0 0 0 86 -4 80 -2 10") };
            var sieges = new[] { "assise", null, null, null, null, null, null, "chaise", "baignoire" };      // ce sur quoi il est assis remplace l'accessoire du geste
            var gestes = new List<Anim>();
            foreach (Anim a in Toutes)
                if (a.Haut && a.Special == null && !a.SurFenetre && a.Famille != "Minecraft" && a.Nom.IndexOf("(autre", StringComparison.Ordinal) < 0 && !Array.Exists(debout, m => a.Nom.IndexOf(m, StringComparison.OrdinalIgnoreCase) >= 0)) gestes.Add(a);
            for (int i = 0; i < postures.Length; i++)
                foreach (Anim geste in gestes)
                {
                    if (sieges[i] != null && geste.Objet != null) continue;      // le siège est déjà l'accessoire
                    double[] corps = basCorps[i];
                    Func<double, double[]> haut = geste.Pose;
                    Anim a = Ajouter("Gestes", postures[i] + " + " + geste.Nom, geste.Duree, geste.Tours, t =>
                    {
                        double[] p = (double[])corps.Clone(), h = haut(t);
                        p[I.Torse] += h[I.Torse]; p[I.Tete] = h[I.Tete];
                        p[I.Ep1] = h[I.Ep1]; p[I.Co1] = h[I.Co1]; p[I.Ep2] = h[I.Ep2]; p[I.Co2] = h[I.Co2];
                        return p;
                    });
                    a.Objet = sieges[i] ?? geste.Objet;
                    if (i >= 7) a.Costume = true;      // sans sa chaise ou sa baignoire (web, téléphone), il flotterait
                }

            // --- des sauts : onze façons de placer ses jambes, dix de placer ses bras
            var nomsSauts = new[] { "Saut jambes groupées", "Saut en grand écart", "Saut jambes tendues devant", "Saut genou levé", "Saut talons aux fesses", "Saut jambes en étoile", "Saut en flèche", "Saut du cerf", "Saut cosaque", "Saut en ciseaux", "Saut en courant", "Saut assis", "Saut en arabesque" };
            var jambesSauts = new[] { "0 0 0 0 0 0 100 -120 94 -116", "0 0 0 0 0 0 84 0 -84 0", "34 0 0 0 0 0 94 -4 88 -4", "0 0 0 0 0 0 92 -110 -10 -10", "-8 0 0 0 0 0 -10 -120 -16 -116", "0 0 0 0 0 0 36 0 -36 0", "-6 0 0 0 0 0 2 0 -2 0", "0 0 0 0 0 0 92 -110 -64 -40", "-10 0 0 0 0 0 86 0 80 -116", "0 0 0 0 0 0 50 -6 -40 -10", "8 0 0 0 0 0 56 -60 -30 -60", "0 0 0 0 0 0 90 -92 86 -88", "26 0 0 0 0 0 4 0 -86 0" };
            var nomsBrasSauts = new[] { "bras en V", "poing levé", "bras en croix", "pose de super-héros", "mains sur les hanches", "bras croisés", "bras en moulin", "bras en arrière", "bras tendus devant", "mains au-dessus de la tête", "bras en W", "bras de sprinteur" };
            var brasSauts = new[] { new double[] { 152, 0, -152, 0 }, new double[] { 178, 0, -36, 60 }, new double[] { 92, 0, -92, 0 }, new double[] { 176, 0, -34, 100 }, new double[] { -35, 105, -45, 112 }, new double[] { 35, 115, 45, 105 }, null, new double[] { -84, 0, -78, 0 }, new double[] { 92, 0, 86, 4 }, new double[] { 160, 40, 154, 46 }, new double[] { 100, 70, -100, -70 }, new double[] { 50, 70, -50, 70 } };
            double[] accroupi = L(Cr), debouts = L(S);
            for (int i = 0; i < nomsSauts.Length; i++)
                for (int j = 0; j < nomsBrasSauts.Length; j++)
                {
                    double[] vol = L(jambesSauts[i]), bras = brasSauts[j];
                    if (bras != null) { vol[I.Ep1] = bras[0]; vol[I.Co1] = bras[1]; vol[I.Ep2] = bras[2]; vol[I.Co2] = bras[3]; }
                    bool ciseaux = i == 9 || i == 10;                             // les jambes changent de place en plein vol
                    double hauteur = 58 + 4 * (i % 4);
                    Anim a = Ajouter("Acrobaties", nomsSauts[i] + " + " + nomsBrasSauts[j], 1.15, 1, t =>
                    {
                        if (t < 0.2) return Mix(debouts, accroupi, Lisse(t / 0.2));
                        if (t > 0.86) return Mix(accroupi, debouts, Lisse((t - 0.86) / 0.14));
                        double u = (t - 0.2) / 0.66, k = u < 0.28 ? Lisse(u / 0.28) : u > 0.74 ? Lisse((1 - u) / 0.26) : 1;
                        double[] v = (double[])vol.Clone();
                        if (ciseaux) { double w = Math.Cos(3 * Math.PI * u); v[I.Ha1] = 50 * w; v[I.Ha2] = -50 * w; }
                        double[] p = Mix(accroupi, v, k);
                        // moulin : deux tours complets entre l'élan et la réception
                        if (bras == null) { p[I.Ep1] = accroupi[I.Ep1] + 720 * u; p[I.Ep2] = accroupi[I.Ep2] + 720 * u; p[I.Co1] = p[I.Co2] = 25 - 15 * k; }
                        p[I.Air] = hauteur * 4 * u * (1 - u);
                        return p;
                    });
                    Bruit(a, "saut", 0.2);
                }

            // --- enchaînements : trois coups, trois figures, une esquive puis la riposte
            string[] coups = { "Coup de poing", "Crochet", "Uppercut", "Coup de coude", "Coup de pied", "Coup de pied haut", "Coup de genou", "Coup de pied arrière", "Balayage", "Coup de tête", "Frappe de la paume", "Coup de pied sauté" };
            string[] figures = { "Salto avant", "Salto arrière", "Roue", "Saut de mains", "Flip-flap", "Saut carpé", "Saut en étoile", "Roulade avant", "Saut groupé", "Salto vrillé", "Saut de biche" };
            string[] parades = { "Esquive basse", "Esquive arrière", "Esquive en pivotant", "Roulade d'esquive", "Blocage et contre", "Esquive en se penchant en arrière" };
            string[] ripostes = { "Coup de poing", "Crochet", "Uppercut", "Coup de coude", "Coup de pied", "Coup de pied haut", "Coup de genou", "Coup de pied arrière", "Balayage", "Coup de tête", "Coup de pied sauté", "Coup de pied retourné", "Uppercut sauté", "Frappe de la paume", "Double poing", "Coup de genou sauté", "Coup de pied marteau", "Coup de pied bas" };
            var deja = new HashSet<string>();
            foreach (Anim a in Toutes) deja.Add(a.Nom);
            Action<string, string[]> enchaine = (famille, serie) => { if (deja.Add(string.Join(" + ", serie))) Suite(famille, serie); };
            for (int i = 0; i < coups.Length; i++)
                for (int j = i + 1; j < coups.Length; j++)
                    for (int k = j + 1; k < coups.Length; k++) enchaine("Combat", new[] { coups[i], coups[j], coups[k] });
            for (int i = 0; i < figures.Length; i++)
                for (int j = i + 1; j < figures.Length; j++)
                    for (int k = j + 1; k < figures.Length; k++) enchaine("Acrobaties", new[] { figures[i], figures[j], figures[k] });
            foreach (string parade in parades)
                foreach (string riposte in ripostes) enchaine("Combat", new[] { parade, riposte });
        }

        // ------------------------------------------------------------ sixième fournée

        static void Sixieme()
        {
            // --- gestes
            Osc("Gestes", "Pouces en l'air des deux mains", "0 -6 95 20 -95 -20", "0 -8 102 28 -102 -28", 0.5, 5);
            Osc("Gestes", "Fait le signe du cœur avec les doigts", "0 4 110 130 -110 -130", "0 6 114 134 -114 -134", 0.8, 4, "coeur");
            Osc("Gestes", "Se cache les yeux", "0 10 125 140 -125 -140", "0 12 127 142 -127 -142", 1.2, 3);
            Osc("Gestes", "Joue du tambour", "8 6 60 60 55 110", "8 8 55 110 60 60", 0.3, 10);
            Osc("Gestes", "Lance des confettis", "0 -8 160 20 -160 -20", "0 -4 100 60 -100 -60", 0.5, 5, "note");
            Osc("Gestes", "Fait l'avion", "0 0 90 0 -90 0", "8 0 104 0 -76 0", 1.0, 4);
            Osc("Gestes", "Compte jusqu'à trois", "0 0 110 100 -8 12", "0 -2 120 60 -8 12", 0.6, 3);
            Osc("Gestes", "Fait un cadre avec ses mains", "4 -4 100 110 95 115", "4 -6 108 104 103 109", 1.2, 3);
            Osc("Gestes", "Moulinet du poignet", "0 0 80 70 -8 12", "0 0 84 110 -8 12", 0.22, 12);
            Osc("Gestes", "Lève les bras au ciel", "-4 -14 172 4 -172 -4", "-6 -18 176 -4 -176 4", 0.9, 3);
            Osc("Gestes", "Désigne quelqu'un du doigt", "6 0 92 0 -8 12", "8 2 96 4 -8 12", 0.5, 4);
            Osc("Gestes", "Balaye de la main", "0 0 110 20 -8 12", "0 0 60 40 -8 12", 0.5, 4);

            // --- combat
            Cles("Combat", "Enchaînement gauche-droite-uppercut", "0:" + G + ";140:16 0 90 0 50 115 22 -20 -20 -6 0 0 6;280:" + G + ";420:14 0 55 110 88 0 22 -20 -20 -6 0 0 6;560:" + G
                + ";720:20 6 30 100 55 110 30 -40 -18 -20;860:-8 -12 170 10 55 110 16 -10 -16 -6 10;1100:" + G);
            Cles("Combat", "Roulade d'esquive", "0:" + G + ";200:" + Cr + ";420:" + Boule + " 0 120;640:" + Boule + " 0 240;860:" + Cr + " 0 360;1050:" + G + " 0 360");
            Osc("Combat", "Moulinets de poings", "10 0 70 80 60 100 16 -18 -18 -10", "10 0 60 100 70 80 16 -18 -18 -10", 0.18, 16);
            Cles("Combat", "Charge de l'épaule", "0:" + G + ";200:30 10 20 100 30 90 40 -50 -20 -10;380:36 12 10 110 20 100 30 -20 -40 -5 0 0 18;600:20 6 30 90 40 80 20 -20 -20 -10 0 0 10;850:" + G);
            Cles("Combat", "Salut du combattant", "0:" + S + ";300:0 0 60 110 60 110 6 0 -6 0;700:25 20 60 110 60 110 6 0 -6 0;1200:25 20 60 110 60 110 6 0 -6 0;1600:" + S);
            Osc("Combat", "Shadow-boxing en sautillant", "10 0 92 0 55 115 16 -18 -18 -10 5", "10 0 60 110 88 0 -18 -10 16 -18", 0.28, 14);

            // --- acrobaties
            Cles("Acrobaties", "Flip arrière groupé", "0:" + S + ";200:" + Cr + ";400:" + Boule + " 60 -120;600:" + Boule + " 70 -240;800:" + Cr + " 10 -360;1000:" + S + " 0 -360");
            Cles("Acrobaties", "Saut de l'ange", "0:" + S + ";200:" + Cr + ";450:-10 -20 100 0 -100 0 -10 0 -20 0 56 20;700:-6 -14 100 0 -100 0 -6 0 -14 0 40 10;900:" + Cr + ";1100:" + S);
            Cles("Acrobaties", "Saut groupé-tendu", "0:" + S + ";180:" + Cr + ";380:" + Boule + " 50;560:0 -6 170 0 -170 0 4 0 -4 0 46;760:" + Cr + ";950:" + S);
            Fixe("Acrobaties", "Planche faciale", "0 -20 70 0 74 0 0 0 -4 0 30 88", 3);
            Cles("Acrobaties", "Saut de main", "0:" + S + ";200:30 10 150 0 160 0 30 -30 -20 0;450:0 0 180 0 176 0 20 0 -30 0 0 180;700:-20 0 150 0 160 0 40 -40 10 -20 0 290;900:" + Cr + " 0 360;1100:" + S + " 0 360");

            // --- sport
            Osc("Sport", "Saute à la corde invisible", "0 0 30 60 -30 -60 6 -10 -6 -10 12", "0 0 34 66 -34 -66 6 0 -6 0", 0.32, 12);
            Osc("Sport", "Fait du vélo sur le dos", "0 10 25 5 28 -5 110 -100 60 -20 0 -75", "0 10 25 5 28 -5 60 -20 110 -100 0 -75", 0.5, 8);
            Osc("Sport", "Moulin à vent, mains aux pieds", "70 20 160 0 20 0 30 0 -30 0", "70 20 20 0 160 0 30 0 -30 0", 0.9, 6);
            Osc("Sport", "Étire ses quadriceps", "0 0 -30 -20 60 20 6 0 -20 -130", "2 0 -32 -22 62 22 6 0 -24 -134", 1.4, 3);
            Cles("Sport", "Départ de sprint", "0:" + S + ";400:60 30 30 0 20 0 80 -110 30 -80;1100:60 30 30 0 20 0 80 -110 30 -80;1300:40 10 -40 90 80 80 90 -60 -30 -20 0 0 10;1600:" + S);
            Osc("Sport", "Lancers francs", "0 -6 150 60 140 70 12 -20 -10 -20", "-4 -12 170 10 165 15 6 0 -6 0 8", 1.1, 4, "ballontir");

            // --- quotidien
            Osc("Quotidien", "Se brosse les dents", "0 4 95 150 -8 12 6 0 -6 0", "0 6 99 146 -8 12 6 0 -6 0", 0.2, 14);
            Osc("Quotidien", "Passe l'aspirateur", "16 10 60 20 50 30 20 -16 -16 -10", "10 8 80 10 70 20 14 -10 -20 -14", 0.9, 5);
            Osc("Quotidien", "Repasse une chemise", "20 12 70 10 30 60 10 -8 -10 -6", "20 12 50 30 30 60 10 -8 -10 -6", 0.7, 6);
            Osc("Quotidien", "Fait la vaisselle", "14 14 55 60 50 65 8 -4 -8 -4", "14 16 60 54 46 71 8 -4 -8 -4", 0.4, 8);
            Osc("Quotidien", "Attend le bus", "-2 0 10 12 -10 12 6 0 -6 0", "-2 14 60 110 -10 12 8 -4 -4 0", 2.4, 2);
            Osc("Quotidien", "Fait des pompes de canard", "30 10 -30 -100 -35 -105 80 -120 70 -112", "34 12 -20 -110 -25 -115 84 -124 74 -116", 0.4, 8);
            Cles("Quotidien", "S'étire au réveil", "0:" + S + ";500:-10 -20 170 10 -170 -10 6 0 -6 0 4;1300:-14 -26 176 -6 -176 6 6 0 -6 0 6;1900:6 10 30 40 -30 40 6 0 -6 0;2300:" + S);

            // --- émotions
            Cles("Émotions", "Explose de rire, plié en deux", "0:" + S + ";250:40 30 40 100 45 105 20 -30 -10 -20;450:46 34 44 104 49 109 24 -36 -12 -24;650:40 30 40 100 45 105 20 -30 -10 -20;850:46 34 44 104 49 109 24 -36 -12 -24;1200:-10 -20 30 60 -30 60 6 0 -6 0;1600:" + S);
            Osc("Émotions", "Boude, bras croisés", "-6 16 40 120 45 115 6 0 -6 0", "-8 20 42 122 47 117 6 0 -6 0", 1.6, 3);
            Cles("Émotions", "Sursaute de peur", "0:" + S + ";120:-20 -20 120 40 -120 -40 20 -30 -20 -30 14;400:-14 -10 100 60 -100 -60 14 -20 -14 -20;900:" + S, "exclam");
            Osc("Émotions", "Rêvasse, la tête dans les nuages", "-4 -24 -30 -100 -35 -105 8 0 -8 0", "-6 -30 -32 -102 -37 -107 8 -4 -4 0", 2.6, 3, "note");
            Cles("Émotions", "Danse de la joie", "0:" + S + ";200:-6 -10 150 20 40 100 30 -50 -10 0 10;400:6 -10 40 100 150 20 -10 0 30 -50 10;600:-6 -10 150 20 40 100 30 -50 -10 0 10;800:6 -10 40 100 150 20 -10 0 30 -50 10;1000:" + S);
            Osc("Émotions", "Hésite, se balance d'un pied sur l'autre", "-4 6 20 100 -10 12 10 -10 -4 0", "4 6 20 100 -10 12 4 0 -10 -10", 0.9, 5, "question");
            Cles("Émotions", "Fond en larmes", "0:" + S + ";400:20 30 130 135 -130 -135 10 -8 -10 -8;700:24 34 134 139 -134 -139 12 -12 -12 -12;1000:20 30 130 135 -130 -135 10 -8 -10 -8;1300:24 34 134 139 -134 -139 12 -12 -12 -12;1800:" + S);
        }

        // ------------------------------------------------------------ cinquième fournée

        static void Cinquieme()
        {
            // --- déplacements
            Pas("Sprint à fond", 55, 110, 60, 95, 24, 8, 340, 0.36);
            Pas("Marche décontractée", 22, 34, 34, 10, -4, 0, 60, 1.05);
            Pas("Marche pressée, penché en avant", 30, 48, 30, 40, 14, 0, 110, 0.7);
            Pas("Trottine sur la pointe", 20, 50, 14, 70, 2, 6, 90, 0.4);
            Pas("Grandes enjambées", 48, 60, 36, 10, 6, 2, 130, 0.95);
            Pas("Pas de parade", 40, 10, 45, 0, 0, 0, 80, 0.8);
            Pas("Jogging tranquille", 36, 80, 34, 90, 8, 5, 170, 0.52);
            Pas("Marche lourde", 24, 44, 10, 10, 10, 3, 45, 1.2);
            Pas("Course paniquée", 50, 100, 70, 40, 20, 6, 300, 0.34);

            // --- gestes
            Osc("Gestes", "V de la victoire", "0 -6 150 10 -8 12", "0 -8 155 18 -8 12", 0.6, 4);
            Osc("Gestes", "Se gratte le menton", "4 10 70 140 -8 12", "4 12 72 144 -8 12", 0.5, 5);
            Osc("Gestes", "Claque des doigts", "0 0 95 60 -8 12", "0 2 95 72 -8 12", 0.35, 6);
            Osc("Gestes", "Fait signe d'approcher", "0 0 90 20 -8 12", "0 0 90 110 -8 12", 0.5, 5);
            Osc("Gestes", "Fait signe de partir", "0 0 100 60 -8 12", "0 0 70 10 -8 12", 0.5, 5);
            Osc("Gestes", "Demande la parole", "0 -4 172 0 -8 12", "0 -6 176 6 -8 12", 0.8, 3);
            Osc("Gestes", "Se tape le front", "0 6 110 150 -8 12", "0 10 100 140 -8 12", 0.5, 3);
            Osc("Gestes", "Se recoiffe", "0 8 140 130 -8 12", "0 4 150 120 -8 12", 0.5, 5);
            Osc("Gestes", "S'évente de la main", "0 -4 85 120 -8 12", "0 -4 85 150 -8 12", 0.25, 10);
            Osc("Gestes", "Compte sur ses doigts", "6 14 60 110 50 120", "6 16 62 114 54 112", 0.45, 6);
            Osc("Gestes", "Applaudit lentement", "0 0 60 75 60 75", "0 0 48 95 48 95", 0.7, 5);
            Osc("Gestes", "Tape du poing dans sa main", "6 6 70 70 55 90", "6 8 58 92 55 90", 0.4, 6);

            // --- combat
            Cles("Combat", "Uppercut sauté", "0:" + G + ";180:" + Cr + ";360:-6 -12 175 5 55 110 20 -30 -10 -40 38;560:-4 -8 160 20 55 110 30 -50 0 -40 20;760:" + Cr + ";950:" + G);
            Cles("Combat", "Balayette", "0:" + G + ";200:" + Cr + ";420:30 10 40 60 -60 20 100 -150 80 -10 0 0 6;600:30 10 40 60 -60 20 100 -150 60 -10 0 0 6;800:" + Cr + ";1000:" + G);
            Osc("Combat", "Double coup de poing", "8 0 60 110 55 115 14 -15 -14 -10", "18 0 92 0 88 0 22 -22 -20 -6 0 0 6", 0.45, 5);
            Osc("Combat", "Garde basse, feintes", "14 4 40 80 30 90 18 -22 -16 -14", "6 0 50 70 40 80 12 -16 -20 -18 0 0 5", 0.4, 8);
            Cles("Combat", "Parade haute puis basse", "0:" + G + ";200:-4 -6 140 90 130 100 14 -15 -14 -10;450:-4 -6 140 90 130 100 14 -15 -14 -10;650:16 8 30 60 20 70 20 -26 -16 -14;900:16 8 30 60 20 70 20 -26 -16 -14;1100:" + G);

            // --- acrobaties
            Fixe("Acrobaties", "Équerre", "0 -5 20 0 25 0 95 0 90 0 14", 3);
            Cles("Acrobaties", "Saut écart", "0:" + S + ";180:" + Cr + ";420:0 -10 100 0 -100 0 80 0 -80 0 46;600:0 -10 100 0 -100 0 80 0 -80 0 40;800:" + Cr + ";1000:" + S);
            Cles("Acrobaties", "Saut carpé jambes écartées", "0:" + S + ";180:" + Cr + ";420:40 10 80 0 70 0 110 0 60 0 50;620:" + Cr + ";820:" + S);
            Cles("Acrobaties", "Pont arrière", "0:" + S + ";400:-40 -30 170 0 -175 0 10 -20 -5 -25;900:-95 -40 185 0 190 0 30 -70 20 -65 6;1500:-95 -40 185 0 190 0 30 -70 20 -65 6;1900:-40 -30 170 0 -175 0 10 -20 -5 -25;2300:" + S);

            // --- sport
            Cles("Sport", "Squats sautés", "0:" + S + ";250:" + Cr + ";450:-2 -8 160 5 -160 -5 6 0 -6 0 34;650:" + Cr + ";900:" + Cr + ";1100:-2 -8 160 5 -160 -5 6 0 -6 0 40;1300:" + Cr + ";1550:" + S);
            Osc("Sport", "Fentes latérales", "8 0 60 80 55 85 55 -70 -40 0", "8 0 60 80 55 85 40 0 -55 -70", 1.2, 5);
            Osc("Sport", "Montées de genoux", "0 0 -30 90 40 90 95 -100 0 -5", "0 0 40 90 -30 90 0 -5 95 -100", 0.4, 10);
            Osc("Sport", "Talons-fesses", "6 0 30 90 -20 90 10 -130 -6 -5", "6 0 -20 90 30 90 -6 -5 10 -130", 0.36, 10);
            Fixe("Sport", "Gainage sur un bras", "0 -10 62 0 242 0 0 0 2 0 0 62", 3);
            Osc("Sport", "Boxe à vide", "10 0 92 0 55 115 16 -18 -18 -10", "10 0 60 110 88 0 16 -18 -18 -10", 0.3, 12);
            Osc("Sport", "Pompes sur un bras", "0 -10 62 0 -20 100 0 0 2 0 0 62", "0 -8 100 -80 -20 100 0 0 2 0 0 72", 1.1, 5);

            // --- quotidien
            Osc("Quotidien", "Frissonne de froid", "8 10 40 130 45 125 8 -6 -8 -4", "9 11 43 127 42 128 9 -7 -7 -5", 0.09, 30);
            Fixe("Quotidien", "Fait la statue", "-4 -10 120 60 -60 -30 20 -30 -10 0", 4);
            Osc("Quotidien", "Fait les poussières", "6 -10 150 20 -10 12 8 0 -8 0", "6 -14 165 -10 -10 12 8 0 -8 0", 0.4, 8);
            Osc("Quotidien", "Porte un carton lourd", "-8 0 50 60 45 65 14 -20 -10 -16", "-10 2 52 62 47 67 16 -24 -12 -18", 0.9, 4);
            Osc("Quotidien", "Se chauffe les mains", "10 10 70 40 65 45 10 -10 -10 -8", "10 12 72 46 63 39 10 -10 -10 -8", 0.5, 6);

            // --- émotions
            Cles("Émotions", "Saute de joie, bras en V", "0:" + S + ";160:" + Cr + ";380:-4 -14 155 0 -155 0 10 -10 -10 -10 42;560:" + Cr + ";740:-4 -14 155 0 -155 0 10 -10 -10 -10 48;920:" + Cr + ";1100:" + S);
            Osc("Émotions", "Se prend la tête à deux mains", "10 20 140 130 -140 -130 8 -4 -8 -4", "14 26 144 134 -144 -134 10 -8 -10 -8", 0.9, 4);
            Osc("Émotions", "Timide, se tortille", "-4 14 -20 -30 -25 -35 6 0 -4 -14", "4 18 -22 -32 -27 -37 4 -14 -6 0", 0.8, 5);
            Osc("Émotions", "Tremble de peur", "-14 -6 60 120 50 130 12 -20 -6 -14", "-15 -5 62 122 52 128 13 -22 -5 -16", 0.08, 34);
            Osc("Émotions", "Applaudit en sautillant", "0 -6 70 70 70 70 8 -10 -8 -10 6", "0 -8 55 95 55 95 6 0 -6 0", 0.3, 10);
            Cles("Émotions", "Soupir de soulagement", "0:" + S + ";400:-8 -16 20 20 -20 20 6 0 -6 0;900:10 18 10 10 -10 10 8 -6 -8 -6;1500:10 18 10 10 -10 10 8 -6 -8 -6;1900:" + S);
        }

        // ------------------------------------------------------------ quatrième fournée

        static void Quatrieme()
        {
            // --- gestes
            Osc("Gestes", "Coucou des deux mains", "0 -5 150 30 -150 -30", "0 -5 150 80 -150 -80", 0.4, 6);
            Osc("Gestes", "Jumelles", "6 -8 110 140 100 150", "8 -4 112 142 102 152", 1.4, 3);
            Osc("Gestes", "Chut !", "4 0 95 150 -8 12", "4 2 97 152 -8 12", 1.0, 3);
            Osc("Gestes", "Montre ses biceps", "-4 -8 100 110 -100 -110", "-4 -10 108 125 -108 -125", 0.6, 5);
            Osc("Gestes", "Pouce en l'air", "0 -6 95 20 -8 12", "0 -6 100 28 -8 12", 0.5, 5);
            Osc("Gestes", "Non du doigt", "0 0 80 80 -8 12", "0 0 80 110 -8 12", 0.3, 8);
            Osc("Gestes", "Mains en porte-voix", "6 -12 105 150 95 155", "8 -14 107 152 97 157", 0.8, 4);
            Osc("Gestes", "Hausse les épaules deux fois", "0 0 30 100 -30 -100", "0 -8 55 95 -55 -95", 0.5, 4);

            // --- corps entier
            Osc("Quotidien", "Bras croisés, tape du pied", "-4 0 40 120 45 115 6 0 -6 0", "-4 0 40 120 45 115 6 0 10 -12", 0.4, 8);
            Osc("Quotidien", "Tape sur un clavier debout", "10 12 60 80 55 85 6 0 -6 0", "10 14 64 76 51 89 6 0 -6 0", 0.16, 16);
            Osc("Quotidien", "Arrose des fleurs", "8 10 70 30 -10 12 8 -4 -8 -2", "10 12 60 45 -10 12 8 -4 -8 -2", 1.0, 4);
            Cles("Émotions", "Révérence profonde", "0:" + S + ";400:55 30 -40 -10 100 20 20 -10 -20 -5;1100:55 30 -40 -10 100 20 20 -10 -20 -5;1500:" + S);
            Cles("Émotions", "Tombe à la renverse de surprise", "0:" + S + ";150:-20 -25 120 30 -120 -30 10 -5 -10 -5;400:" + Dos + ";1400:" + Dos + ";1800:" + Cr + ";2100:" + S, "exclam");
            Osc("Émotions", "Trépigne d'impatience", "0 0 30 100 -30 -100 6 0 20 -45", "0 0 30 100 -30 -100 20 -45 -6 0", 0.25, 10);
            Osc("Émotions", "Fier comme un coq", "-10 -15 -30 -100 -35 -105 8 0 -8 0", "-12 -18 -32 -102 -37 -107 8 0 -8 0", 1.2, 3);
            Osc("Sport", "Touche ses orteils", "0 0 170 5 -170 -5 4 0 -4 0", "95 30 20 0 25 0 4 0 -4 0", 1.6, 4);
            Osc("Sport", "Chaise invisible", "0 0 90 0 85 0 90 -90 84 -88", "2 0 92 0 87 0 92 -92 86 -90", 0.8, 6);
            Osc("Sport", "Étirement latéral", "-25 -10 170 -30 -20 -20 10 0 -10 0", "25 10 -170 30 20 20 10 0 -10 0", 2.0, 3);
            Ajouter("Sport", "Grands moulinets des bras", 1.0, 5, t =>
            {
                double[] p = L(S);
                p[I.Ep1] = 360 * t; p[I.Co1] = 0; p[I.Ep2] = 360 * t + 180; p[I.Co2] = 0;
                return p;
            });
            Cles("Acrobaties", "Bonds de grenouille, de plus en plus haut", "0:" + Cr + ";180:30 -20 60 20 50 25 100 -140 95 -135;400:0 -10 160 10 150 15 20 -10 -20 -10 55;620:" + Cr
                + ";800:30 -20 60 20 50 25 100 -140 95 -135;1020:0 -10 160 10 150 15 20 -10 -20 -10 70;1240:" + Cr + ";1500:" + S);
            Osc("Danses", "Twist des genoux", "0 0 60 90 -60 -90 20 -40 -5 -40", "0 0 -60 -90 60 90 -5 -40 20 -40", 0.6, 8);
            Osc("Danses", "Arroseur automatique", "-6 -10 100 150 90 0 14 -20 -8 -14", "-6 10 100 150 40 0 -8 -14 14 -20", 0.5, 8);
        }

        // ------------------------------------------------------------ à deux
        // Les distances sont calculées pour que les mains se rejoignent à mi-chemin (bras de 19 + 19).

        static void ADeux()
        {
            const string bras2 = " -15 20 ", debout = " 8 -4 -8 -2";

            // bonjour : chacun fait signe de la main
            const string signe1 = "-2 -5 155 -30 -10 12 6 0 -6 0", signe2 = "-2 -5 160 25 -10 12 6 0 -6 0";
            Deux("Bonjour", 95, "Salut !", "Hé, salut !", null, null,
                "0:" + S + ";250:" + signe1 + ";450:" + signe2 + ";650:" + signe1 + ";850:" + signe2 + ";1050:" + signe1 + ";1400:" + S,
                "0:" + S + ";200:" + S + ";450:" + signe2 + ";650:" + signe1 + ";850:" + signe2 + ";1050:" + signe1 + ";1250:" + signe2 + ";1400:" + S, null);

            // check : poing contre poing
            const string armeP = "4 0 40 110" + bras2 + "12 -8 -10 -4", poing = "8 0 90 0 -20 25 16 -12 -14 -4";
            string check = "0:" + S + ";300:" + armeP + ";480:" + poing + ";700:" + poing + ";900:0 -6 60 90" + bras2 + debout + ";1200:" + S;
            Deux("Check", 86, "Check !", "Check !", null, null, check, check, "coup@0.4");

            // tope-là : les mains claquent en l'air
            const string armeT = "-4 -8 170 20" + bras2 + debout, tope = "4 -5 137 0 -20 25 12 -8 -10 -4";
            string topeLa = "0:" + S + ";280:" + armeT + ";430:" + tope + ";600:" + tope + ";850:0 0 100 30 -10 12 6 0 -6 0;1100:" + S;
            Deux("Tope-là", 60, "Tope là !", "Yeah !", null, null, topeLa, topeLa, "pop@0.39");

            // poignée de main : trois secousses
            const string tend = "6 4 60 20 -12 14 10 -4 -8 -2", secoueH = "6 4 64 34 -12 14 10 -4 -8 -2", secoueB = "6 4 56 8 -12 14 10 -4 -8 -2";
            string serre = "0:" + S + ";350:" + tend + ";500:" + secoueH + ";650:" + secoueB + ";800:" + secoueH + ";950:" + secoueB + ";1100:" + tend + ";1400:" + S;
            Deux("Poignée de main", 76, "Enchanté !", "Ça va ?", null, null, serre, serre, null);

            // check complet : en haut, en bas, puis le poing
            const string haut = "2 -4 145 -35" + bras2 + debout, bas = "2 6 40 30" + bras2 + "10 -6 -8 -2", cogne = "2 0 125 -70" + bras2 + "10 -6 -8 -2";
            string complet = "0:" + S + ";250:0 -5 165 10" + bras2 + debout + ";400:" + haut + ";520:" + haut + ";700:" + bas + ";820:" + bas
                + ";1000:2 0 60 100" + bras2 + debout + ";1150:" + cogne + ";1300:" + cogne + ";1500:-8 -8 110 60 -40 40 6 0 -8 -4;1800:" + S;
            Deux("Check complet", 62, "Yo !", "Yo !", null, "Trop stylé !", complet, complet, "pop@0.22 pop@0.39 coup@0.64");

            // câlin
            const string ouvre = "-4 -6 100 10 -100 -10 8 -2 -8 -2", serre1 = "10 12 75 60 85 40 12 -6 -6 -2", serre2 = "12 14 78 64 88 44 12 -6 -6 -2";
            string calin = "0:" + S + ";300:" + ouvre + ";600:" + serre1 + ";900:" + serre2 + ";1200:" + serre1 + ";1500:" + serre2 + ";1800:" + ouvre + ";2100:" + S;
            Deux("Câlin", 46, "Câlin !", "♥", null, null, calin, calin, null);

            // pierre-feuille-ciseaux : trois secousses du poing, on montre, l'un gagne et l'autre non
            const string pfcH = "4 6 55 60 -12 14" + debout, pfcB = "4 8 45 45 -12 14" + debout, montre = "6 4 70 15 -12 14 10 -4 -8 -2";
            string compte = "0:" + S + ";250:" + pfcH + ";400:" + pfcB + ";550:" + pfcH + ";700:" + pfcB + ";850:" + pfcH + ";1000:" + pfcB + ";1150:" + montre + ";1500:" + montre;
            Duo pfc = Deux("Pierre-feuille-ciseaux", 96, "Pierre, feuille, ciseaux !", "…ciseaux !", "Gagné !", "Oh non…",
                compte + ";1800:-6 -12 165 10 -165 -10 8 0 -8 0 10;2100:-6 -14 160 -10 -160 10 8 -10 -8 -10;2400:-6 -12 165 10 -165 -10 8 0 -8 0 8;2700:" + S,
                compte + ";1800:14 28 20 150 -10 12 6 0 -6 0;2400:16 32 22 152 -10 12 6 -4 -6 -4;2700:" + S, null);
            pfc.Hasard = true;

            // duel amical : un coup de poing esquivé, un coup de pied paré, puis on se salue
            const string pare = "6 4 40 50 30 60 14 -15 -14 -10", salue = "22 10 5 5 -5 5 4 0 -4 0";
            Deux("Duel amical", 74, "En garde !", "Viens !", "Bien joué !", "Bien joué !",
                "0:" + S + ";300:" + G + ";450:16 0 90 0 50 115 24 -22 -22 -6 0 0 8;650:" + G + ";1000:" + pare + ";1250:" + pare + ";1500:" + G + ";1800:" + S + ";2100:" + salue + ";2500:" + S,
                "0:" + S + ";300:" + G + ";450:-22 -10 60 95 50 105 22 -18 -6 -6 0 0 -8;650:" + G + ";850:-6 0 70 100 55 110 60 -90 -10 -12;1000:-12 0 70 100 55 110 95 -5 -12 -14 0 0 4;1250:" + G + ";1500:" + G + ";1800:" + S + ";2100:" + salue + ";2500:" + S,
                "swish@0.18 coup@0.4");

            // coude contre coude
            const string coude = "6 0 80 120" + bras2 + "12 -8 -10 -4";
            string coudes = "0:" + S + ";300:0 0 30 130" + bras2 + debout + ";480:" + coude + ";700:" + coude + ";950:" + S;
            Deux("Coude contre coude", 50, "Coude !", "Coude !", null, null, coudes, coudes, "coup@0.5");

            // double tope : les deux mains, deux fois
            const string armes2 = "-4 -8 170 20 160 25" + debout, topes2 = "4 -5 137 0 131 4 12 -8 -10 -4", entre2 = "0 -4 110 40 100 45" + debout;
            string double2 = "0:" + S + ";250:" + armes2 + ";400:" + topes2 + ";520:" + entre2 + ";660:" + topes2 + ";820:" + topes2 + ";1050:" + S;
            Deux("Double tope", 60, "Des deux mains !", "Allez !", null, "Encore !", double2, double2, "pop@0.38 pop@0.63");

            // révérence : chacun s'incline, très poli
            const string incline = "35 25 -30 -10 100 20 14 -8 -14 -4";
            string reverence = "0:" + S + ";400:" + incline + ";1000:" + incline + ";1400:" + S;
            Deux("Révérence", 110, "Après vous.", "Mais non, après vous !", null, null, reverence, reverence, null);

            // tchin : les verres se cognent, puis chacun boit
            const string leveV = "4 -4 105 0" + bras2 + "10 -6 -8 -2", boitV = "-6 -16 70 110" + bras2 + debout;
            string tchin = "0:" + S + ";300:0 0 60 60" + bras2 + debout + ";500:" + leveV + ";700:" + leveV + ";1000:" + boitV + ";1600:" + boitV + ";1900:" + S;
            Deux("Tchin !", 80, "Santé !", "Tchin !", null, "Ahh…", tchin, tchin, "note@0.27");

            // check du pied : les semelles se touchent deux fois
            const string pied = "-6 0 20 20 -30 30 55 -5 -4 -4", repli = "-2 0 20 20 -30 30 40 -70 -4 -4";
            string duPied = "0:" + S + ";250:" + repli + ";400:" + pied + ";520:" + repli + ";660:" + pied + ";800:" + repli + ";1050:" + S;
            Deux("Check du pied", 70, "Du pied !", "Du pied !", null, null, duPied, duPied, "coup@0.38 coup@0.63");

            // garde-à-vous : chacun salue, raide comme un piquet
            const string fixe = "-2 -4 6 6 -6 6 2 0 -2 0", saluer = "-2 -4 110 100 -6 6 2 0 -2 0";
            string garde = "0:" + S + ";250:" + fixe + ";500:" + saluer + ";1300:" + saluer + ";1550:" + fixe + ";1800:" + S;
            Deux("Garde-à-vous", 100, "Garde à vous !", "Chef, oui chef !", "Repos.", null, garde, garde, null);

            // la ola : l'un lève les bras, l'autre suit, et ça repart
            const string olaH = "-6 -10 165 10 -165 -10 8 0 -8 0 6", olaB = "14 10 30 10 -30 -10 30 -50 -20 -40";
            Deux("La ola", 110, "Olaaa !", "Olaaa !", null, null,
                "0:" + S + ";250:" + olaB + ";500:" + olaH + ";800:" + olaB + ";1100:" + olaH + ";1400:" + olaB + ";1700:" + S,
                "0:" + S + ";450:" + olaB + ";700:" + olaH + ";1000:" + olaB + ";1300:" + olaH + ";1550:" + olaB + ";1700:" + S, null);

            // « trop lent ! » : il tend la main pour un tope-là, puis la retire au dernier moment
            const string lisse = "-4 -6 160 130" + bras2 + debout;      // la main passe dans les cheveux
            Deux("Trop lent !", 60, "Tope là !", "Yeah !", "Trop lent !", "Hé !",
                "0:" + S + ";280:" + armeT + ";400:" + armeT + ";520:" + lisse + ";1100:-4 -6 150 140" + bras2 + debout + ";1500:" + S,
                "0:" + S + ";280:" + armeT + ";430:" + tope + ";560:20 14 100 10 -20 25 20 -16 -14 -6 0 0 6;900:14 20 20 10 -15 20 10 -6 -8 -4;1500:" + S, "swish@0.3");

            // concours de pompes : face à face, et c'est le hasard qui désigne le vainqueur
            const string pompeB = "0 -10 25 135 27 135 0 0 2 0 0 80";
            string pompes = "0:" + S + ";350:" + Cr + ";650:" + Planche + ";900:" + pompeB + ";1150:" + Planche + ";1400:" + pompeB + ";1650:" + Planche + ";1900:" + pompeB + ";2150:" + Planche;
            Duo concours = Deux("Concours de pompes", 150, "Concours de pompes !", "Tu vas perdre !", "Gagné !", "Je suis mort…",
                pompes + ";2400:" + pompeB + ";2650:" + Planche + ";2950:" + Cr + ";3200:-6 -12 165 10 -165 -10 8 0 -8 0 10;3500:" + S,
                pompes + ";2450:" + pompeB + ";2800:" + Ventre + ";3200:" + Ventre + ";3350:" + Cr + ";3500:" + S, null);
            concours.Hasard = true;

            // applaudissements : ils se félicitent
            const string clap1 = "2 0 45 75 78 45 6 0 -6 0", clap2 = "2 0 60 62 62 58 6 0 -6 0";
            string bravo = "0:" + S + ";250:" + clap1 + ";400:" + clap2 + ";550:" + clap1 + ";700:" + clap2 + ";850:" + clap1 + ";1000:" + clap2 + ";1150:" + clap1 + ";1300:" + clap2 + ";1600:" + S;
            Deux("Applaudissements", 90, "Bravo !", "Bravo à toi !", null, null, bravo, bravo, "pop@0.25 pop@0.44 pop@0.63 pop@0.81");

            // bras de fer debout : paume contre paume, on pousse, et le hasard désigne le plus fort
            const string pousse = "20 0 85 0 80 4 30 -30 -30 -6", pousseFort = "28 2 88 0 84 2 40 -40 -34 -4";
            string lutte = "0:" + S + ";350:" + pousse + ";700:" + pousseFort + ";1000:" + pousse + ";1300:" + pousseFort + ";1600:" + pousse;
            Duo fer = Deux("Bras de fer", 100, "On pousse !", "Tu ne passeras pas !", "Trop fort !", "Hé, doucement !",
                lutte + ";1900:" + pousseFort + " 0 0 12;2300:-6 -12 165 10 -165 -10 8 0 -8 0 8;2700:" + S,
                lutte + ";1900:-24 -10 100 30 90 40 -20 -10 20 -30 0 0 -14;2300:-10 0 60 40 50 50 -10 -10 14 -20 0 0 -8;2700:" + S, null);
            fer.Hasard = true;

            // coup d'épaule sauté : ils se cognent en l'air, comme après un but
            string epaule = "0:" + S + ";250:" + Cr + ";450:-10 0 -30 20 -40 20 20 -30 -10 -30 26 0 14;650:" + Cr + ";900:" + S;
            Deux("Coup d'épaule sauté", 60, "Ouais !", "Ouais !", null, null, epaule, epaule, "coup@0.5");

            // tape-mains : dans ses mains, puis dans celle de l'autre, une main après l'autre
            const string paume1 = "4 -5 137 0 -20 25 12 -8 -10 -4", paume2 = "4 -5 -20 25 137 0 12 -8 -10 -4";
            string tapes = "0:" + S + ";250:" + clap2 + ";400:" + paume1 + ";550:" + clap2 + ";700:" + paume2 + ";850:" + clap2 + ";1000:" + paume1 + ";1150:" + clap2 + ";1300:" + paume2 + ";1600:" + S;
            Deux("Tape-mains", 60, "Un, deux, trois…", "…soleil !", null, "Encore !", tapes, tapes, "pop@0.25 pop@0.44 pop@0.63 pop@0.81");

            // dispute et réconciliation : ils s'accusent du doigt, boudent, puis finissent dans les bras l'un de l'autre
            const string accuse1 = "10 -6 95 0 -30 100 8 -4 -8 -2 0 0 -20", accuse2 = "14 -4 100 20 -30 100 8 -4 -8 -2 0 0 -20", boudeur = "-4 14 40 110 30 120 6 0 -6 0 0 0 -20";
            string dispute = "0:" + S + ";300:" + accuse1 + ";500:" + accuse2 + ";700:" + accuse1 + ";900:" + accuse2 + ";1200:" + boudeur + ";1900:" + boudeur
                + ";2200:" + ouvre + ";2500:" + serre1 + ";2900:" + serre2 + ";3200:" + ouvre + ";3500:" + S;
            Deux("Dispute et réconciliation", 46, "C'est ta faute !", "Non, la tienne !", "Pardon…", "Moi aussi…", dispute, dispute, null);

            // un cadeau : l'un le tend, l'autre n'en revient pas
            Deux("Un cadeau", 76, "Tiens, c'est pour toi !", "Pour moi ?", null, "Merci !!",
                "0:" + S + ";400:6 4 70 10 -12 14 10 -4 -8 -2;1300:6 4 70 10 -12 14 10 -4 -8 -2;1700:" + S + ";2000:" + S,
                "0:" + S + ";500:6 4 60 20 50 30 10 -4 -8 -2;1300:6 4 60 20 50 30 10 -4 -8 -2;1600:-6 -10 150 20 -150 -20 8 -8 -8 -8 12;2000:" + S, null);

            // un secret : il se penche à l'oreille de l'autre, qui n'en croit pas ses oreilles
            Deux("Un secret", 50, "Psst…", "Quoi ?", null, "Nooon ?!",
                "0:" + S + ";400:24 10 100 130 -12 14 14 -8 -10 -4 0 0 14;1400:26 12 102 132 -12 14 14 -8 -10 -4 0 0 14;1800:" + S + ";2200:" + S,
                "0:" + S + ";400:6 -10 10 12 -10 12 6 0 -6 0;1400:8 -14 10 12 -10 12 6 0 -6 0;1600:-10 -16 140 120 130 130 8 -4 -8 -4;2200:" + S, null);

            // selfie à deux : l'un tend le bras bien haut, l'autre se glisse dans le cadre
            Deux("Selfie à deux", 54, "Selfie !", "Cheese !", null, "Elle est bien !",
                "0:" + S + ";300:6 4 60 60 -12 14 8 -4 -8 -2;550:8 -6 130 20 -12 14 10 -6 -8 -2;1500:10 -8 134 16 -12 14 10 -6 -8 -2;1800:" + S,
                "0:" + S + ";400:" + S + ";650:14 -4 150 20 -12 14 12 -8 -8 -2;1500:16 -6 154 26 -12 14 12 -8 -8 -2;1800:" + S, "pop@0.6");

            // le miroir : l'un invente des gestes, l'autre les refait en même temps
            const string miroir = ";300:0 0 150 10 -10 12 6 0 -6 0;700:0 0 150 10 150 10 6 0 -6 0;1100:0 0 90 0 150 10 6 0 -6 0;1500:20 10 90 0 90 0 20 -30 -10 -20;1900:-4 -8 170 0 170 0 6 0 -6 0 8;2300:";
            Deux("Le miroir", 80, "Fais comme moi !", "Comme ça ?", "Parfait !", null, "0:" + S + miroir + S, "0:" + S + miroir + S, null);

            // bataille de pouces : les mains se tiennent, les pouces se cherchent, l'un des deux gagne
            string pouces = "0:" + S + ";300:" + tend + ";450:" + secoueH + ";560:" + secoueB + ";670:" + secoueH + ";780:" + secoueB + ";890:" + secoueH + ";1000:" + secoueB + ";1150:" + tend + ";1400:" + tend;
            Duo bataille = Deux("Bataille de pouces", 76, "Bataille de pouces !", "Je vais gagner !", "Gagné !", "Revanche !",
                pouces + ";1700:-6 -12 165 10 -165 -10 8 0 -8 0 10;2000:-6 -14 160 -10 -160 10 8 -10 -8 -10;2300:" + S,
                pouces + ";1700:14 28 20 150 -10 12 6 0 -6 0;2300:" + S, null);
            bataille.Hasard = true;

            // courte échelle : l'un croise les mains, l'autre y prend appui et s'envole
            Deux("Courte échelle", 44, "Vas-y, monte !", "Hop !", null, "Merci !",
                "0:" + S + ";300:30 10 50 60 40 70 62 -112 52 -104;1100:30 10 50 60 40 70 62 -112 52 -104;1250:10 -10 150 20 140 30 20 -30 -10 -20;1600:-4 -10 160 10 -160 -10 6 0 -6 0;2000:" + S,
                "0:" + S + ";400:" + S + ";600:10 0 40 30 -40 30 70 -90 -10 0 6;900:6 0 80 20 70 30 40 -60 -10 -10 20;1150:" + Cr + " 24;1350:-6 -14 172 0 -172 0 6 0 -6 0 70;1600:-6 -12 160 20 -160 -20 10 -10 -10 -10 40;1800:" + Cr + ";2000:" + S, "saut@0.62 atterrit@0.88");

            // duel au ralenti : un coup de poing tout lent, une esquive en arrière comme au cinéma, puis on se salue
            Deux("Duel au ralenti", 74, "Au ralenti…", "Façon film !", "Trop classe.", null,
                "0:" + S + ";300:" + G + ";800:16 0 70 50 55 110 22 -22 -20 -6 0 0 6;1800:16 0 92 0 55 110 24 -22 -22 -6 0 0 10;2200:" + G + ";2600:" + S + ";2900:22 10 5 5 -5 5 4 0 -4 0;3300:" + S,
                "0:" + S + ";300:" + G + ";1000:" + G + ";1800:-40 -30 100 40 -100 -40 60 -100 20 -60;2200:" + G + ";2600:" + S + ";2900:22 10 5 5 -5 5 4 0 -4 0;3300:" + S, "swish@0.5");

            // passe le relais : l'un tend le bâton, l'autre le prend et le brandit
            Deux("Passe le relais", 76, "Tiens, à toi !", "Merci !", null, "Je suis prêt !",
                "0:" + S + ";300:6 4 70 10 -12 14 10 -4 -8 -2;1000:6 4 70 10 -12 14 10 -4 -8 -2;1300:" + S + ";1800:" + S,
                "0:" + S + ";500:6 4 60 20 -12 14 10 -4 -8 -2;1000:6 4 66 14 -12 14 10 -4 -8 -2;1300:-6 -16 178 0 -10 12 8 0 -8 0 8;1800:" + S, null);

            // peur dans le noir : ils se figent, tendent l'oreille… et sursautent ensemble
            const string figes = "6 0 40 60 -30 30 40 -60 -10 -4", sursaut = "-20 -20 120 40 -120 -40 20 -30 -20 -30 16";
            Deux("Peur dans le noir", 70, "Chut… t'as entendu ?", "Non…", "AAAH !", "AAAH !",
                "0:" + S + ";300:" + figes + ";1600:6 -10 40 60 -30 30 40 -60 -10 -4;1800:" + sursaut + ";2100:-14 -10 100 60 -100 -60 14 -20 -14 -20;2500:" + S,
                "0:" + S + ";400:" + S + ";600:" + figes + ";1600:6 10 40 60 -30 30 40 -60 -10 -4;1800:" + sursaut + ";2100:-14 -10 100 60 -100 -60 14 -20 -14 -20;2500:" + S, "coup@0.72");

            // saute-mouton : l'un se fait tout petit, l'autre saute par-dessus, puis revient d'un bond en arrière
            const string mouton = "30 20 40 60 40 60 62 -112 52 -104", bond = "-4 -10 100 20 100 30 60 -100 20 -60";
            Deux("Saute-mouton", 60, "Saute-mouton !", "Vas-y !", "Encore !", null,
                "0:" + S + ";200:" + Cr + ";450:" + bond + " 46 0 40;700:" + Cr + " 0 0 90;1000:" + S + " 0 0 90;1300:" + Cr + " 0 0 90;1550:" + bond + " 46 0 50;1800:" + Cr + ";2100:" + S,
                "0:" + S + ";200:" + mouton + ";1900:" + mouton + ";2100:" + S, "saut@0.2 saut@0.72");

            // bataille de boules de neige : chacun lance, chacun en prend une
            const string arme = "-10 0 -150 -20 30 20 10 -8 -10 -4", lance = "14 5 100 5 -20 30 18 -14 -14 -4", touche = "-20 -20 60 60 -60 -60 10 -10 -10 -10";
            Deux("Bataille de boules de neige", 110, "Prends ça !", "Hé !", "Ha ha !", "Je t'aurai !",
                "0:" + S + ";200:" + arme + ";350:" + lance + ";600:" + S + ";900:" + S + ";1100:" + touche + ";1400:" + S + ";1700:" + S,
                "0:" + S + ";400:" + S + ";550:" + touche + ";800:" + S + ";900:" + arme + ";1050:" + lance + ";1300:" + S + ";1700:" + S, "lance@0.2 coup@0.32 lance@0.62 coup@0.65");

            // tir à la corde : chacun tire à son tour, puis le hasard désigne celui qui s'étale
            const string tireC = "-24 4 84 10 76 20 34 -30 -10 -30", cede = "14 -4 92 0 86 6 30 -30 -24 -10 0 0 10";
            string corde = "0:" + S + ";300:" + tireC;
            Duo tir = Deux("Tir à la corde", 120, "Je tire !", "Moi aussi !", "Gagné !", "Aïe…",
                corde + ";650:" + cede + ";1000:" + tireC + ";1350:" + cede + ";1700:" + tireC + " 0 0 -8;2000:-34 0 84 20 76 30 40 -40 -20 -40 0 0 -12;2400:-6 -12 165 10 -165 -10 8 0 -8 0 10;2800:-6 -14 160 -10 -160 10 8 -10 -8 -10;3200:" + S,
                corde + " 0 0 10;650:" + tireC + ";1000:" + cede + ";1350:" + tireC + ";1700:" + cede + ";1950:34 -10 130 0 126 4 20 -40 -40 -20 0 0 16;2200:" + Ventre + ";2800:" + Ventre + ";3000:" + Cr + ";3200:" + S, "swish@0.1 swish@0.31 coup@0.69");
            tir.Hasard = true;

            // la bise : une joue, puis l'autre, comme en France
            const string bise1 = "14 -14 60 20 -20 20 12 -8 -10 -4 0 0 12", bise2 = "16 8 60 24 -20 20 12 -8 -10 -4 0 0 12", recule = "2 0 56 24 -16 16 8 -4 -8 -2";
            string bises = "0:" + S + ";350:" + bise1 + ";600:" + bise1 + ";800:" + recule + ";1050:" + bise2 + ";1300:" + bise2 + ";1500:" + recule + ";1800:" + S;
            Deux("La bise", 80, "Smack !", "Smack !", "Ça va ?", "Et toi ?", bises, bises, "pop@0.24 pop@0.63");

            // chat ! : l'un touche l'autre et s'écarte d'un bond, l'autre sursaute et le rattrape
            const string touchéA = "20 4 92 0 -40 20 30 -30 -24 -8 0 0 12", bondA = "-16 -8 120 30 -120 -30 -20 -50 30 -60 24 0 -22", nargue = "-4 -4 120 30 -120 -30 10 -8 -10 -8 0 0 -22";
            Deux("Chat !", 84, "Chat !", "Hé !", "C'est toi le chat !", "Touché !",
                "0:" + S + ";250:" + touchéA + ";350:" + touchéA + ";560:" + bondA + ";760:" + nargue + ";900:-4 4 100 60 -100 -60 10 -8 -10 -8 0 0 -22;1040:" + nargue + ";1400:" + S + " 0 0 -10;1620:" + S + " 0 0 -6;1740:-14 -10 60 60 -60 -60 10 -14 -10 -14 0 0 -12;2200:" + S,
                "0:" + S + ";300:" + S + ";430:-10 -12 60 60 -60 -60 10 -14 -10 -14 0 0 -6;700:" + S + ";1200:10 0 40 60 -40 50 30 -40 -20 -16;1620:24 4 92 0 -40 20 36 -36 -28 -8 0 0 22;1740:24 4 92 0 -40 20 36 -36 -28 -8 0 0 22;2200:" + S, "pop@0.13 saut@0.2 pop@0.73");

            // la valse : un pas chacun son tour, sans se lâcher, et une révérence pour finir
            const string tenue = "84 10 66 34 ", avance = " 0 0 10", recul = " 0 0 -10";
            Deux("Valse à deux", 68, "Vous dansez ?", "Avec plaisir", "Et un, deux, trois…", "Et un, deux, trois…",
                "0:" + S + ";300:2 -4 " + tenue + "6 0 -6 0;600:6 -6 " + tenue + "30 -24 -18 -8" + avance + ";900:0 -4 " + tenue + "4 -4 -4 -4 4 0 10" + ";1200:-4 -2 " + tenue + "14 -8 -28 -20" + recul + ";1500:0 -4 " + tenue + "4 -4 -4 -4 4 0 -10"
                    + ";1800:6 -6 " + tenue + "30 -24 -18 -8" + avance + ";2100:0 -4 " + tenue + "4 -4 -4 -4 4 0 10" + ";2400:0 -4 " + tenue + "6 0 -6 0;2800:40 10 40 80 -40 -20 14 -10 -14 -14 0 0 -20;3100:40 10 40 80 -40 -20 14 -10 -14 -14 0 0 -20;3500:" + S,
                "0:" + S + ";300:2 -4 " + tenue + "6 0 -6 0;600:-4 -2 " + tenue + "14 -8 -28 -20" + recul + ";900:0 -4 " + tenue + "4 -4 -4 -4 4 0 -10" + ";1200:6 -6 " + tenue + "30 -24 -18 -8" + avance + ";1500:0 -4 " + tenue + "4 -4 -4 -4 4 0 10"
                    + ";1800:-4 -2 " + tenue + "14 -8 -28 -20" + recul + ";2100:0 -4 " + tenue + "4 -4 -4 -4 4 0 -10" + ";2400:0 -4 " + tenue + "6 0 -6 0;2800:40 10 -40 -20 40 80 14 -10 -14 -14 0 0 -20;3100:40 10 -40 -20 40 80 14 -10 -14 -14 0 0 -20;3500:" + S, "note@0.1 note@0.35 note@0.6");

            // l'un frappe dans le vide, l'autre passe dessous et remonte en uppercut
            Deux("Esquive et contre", 88, "Prends ça !", "Raté !", "Aïe…", "Trop facile",
                "0:" + G + ";250:-10 -4 -30 90 60 100 14 -14 -20 -10;420:18 2 94 0 40 100 36 -36 -28 -8 0 0 14;700:18 2 94 0 40 100 36 -36 -28 -8 0 0 14;860:-26 -30 130 20 -120 -20 20 -10 -10 -20 26 0 -6;1060:" + Dos + ";1900:" + Dos + ";2200:" + Cr + ";2500:" + G,
                "0:" + G + ";300:" + G + ";440:44 -20 70 110 60 120 66 -110 40 -100;700:44 -20 30 90 60 120 66 -110 40 -100;840:-8 -14 168 14 40 110 14 -10 -20 -14 12 0 10;1060:-4 -8 168 14 40 110 10 -8 -14 -8 0 0 8;1500:-4 -6 -35 105 -45 112 8 0 -8 0;2100:-4 -6 -35 105 -45 112 8 0 -8 0;2500:" + G, "swish@0.15 coup@0.33 atterrit@0.43");

            // l'un est par terre, l'autre lui tend la main et le relève
            Deux("Un coup de main", 92, "Allez, debout !", "Merci, l'ami", "De rien", "Ça va mieux",
                "0:" + S + ";400:30 10 74 4 -20 30 30 -36 -24 -10 0 0 10;900:34 12 70 4 -20 30 34 -42 -26 -12 0 0 12;1200:-14 -4 80 10 -40 40 30 -40 -20 -24 0 0 2;1500:0 -4 84 8 -16 16 8 -4 -8 -2;1800:4 -2 96 20 -16 16 8 -4 -8 -2;2300:" + S,
                "0:-30 10 -40 -10 -44 -6 80 -90 60 -70;400:-28 -10 -40 -10 -44 -6 80 -90 60 -70;650:-6 -6 110 4 -44 -6 80 -96 60 -80;900:10 -6 112 4 -44 -6 84 -110 66 -100;1200:34 -6 96 4 -30 20 70 -116 50 -100 0 0 6;1500:0 0 84 8 -16 16 10 -8 -8 -6;1800:4 4 76 30 -16 16 8 -4 -8 -2;2300:" + S, "pop@0.39 swish@0.5");

            // battle : l'un danse pendant que l'autre juge, les bras croisés, puis ils échangent
            const string juge = "-6 -4 35 115 45 105 8 0 -8 0", juge2 = "-6 10 35 115 45 105 8 0 -8 0";
            string[] passe = { "-4 -8 160 10 -60 -60 40 -60 -14 -10 4", "10 6 -60 -60 160 10 -14 -10 40 -60 4", "24 -10 92 0 -92 0 60 -100 50 -96", "-8 -14 92 0 -92 0 20 -10 -20 -10 22", "0 0 152 0 -152 0 34 0 -34 0" };
            Deux("Battle de danse", 130, "Regarde ça !", "À mon tour !", "Pas mal…", "Respect !",
                "0:" + S + ";250:" + passe[0] + ";500:" + passe[1] + ";750:" + passe[2] + ";1000:" + passe[3] + ";1250:" + passe[4] + ";1600:" + juge + ";1850:" + juge2 + ";2100:" + juge + ";2350:" + juge2 + ";2600:" + juge + ";3000:20 10 92 0 -20 20 20 -20 -14 -8 0 0 18;3300:" + S,
                "0:" + S + ";250:" + juge + ";500:" + juge2 + ";750:" + juge + ";1000:" + juge2 + ";1300:" + juge + ";1600:" + passe[1] + ";1850:" + passe[0] + ";2100:" + passe[3] + ";2350:" + passe[2] + ";2600:" + passe[4] + ";3000:20 10 92 0 -20 20 20 -20 -14 -8 0 0 18;3300:" + S, "saut@0.28 saut@0.62 coup@0.91");

            // l'un dirige, l'autre joue du violon ; à la fin, il salue
            Deux("Chef d'orchestre et violoniste", 110, "Un, deux, trois…", "♪ ♫", "Bravo !", "Merci !",
                "0:" + S + ";250:-4 -8 150 30 -150 -30 8 0 -8 0;500:4 0 60 50 -60 -50 8 0 -8 0;750:-4 -8 150 30 -150 -30 8 0 -8 0;1000:6 4 60 50 -60 -50 8 0 -8 0;1250:0 -10 170 20 -100 -60 8 0 -8 0;1500:8 6 50 60 -60 -50 8 0 -8 0;1800:0 0 60 60 66 54 6 0 -6 0;1950:0 0 80 30 50 80 6 0 -6 0;2100:0 0 60 60 66 54 6 0 -6 0;2250:0 0 80 30 50 80 6 0 -6 0;2600:" + S,
                "0:" + S + ";250:-6 20 96 20 60 110 8 0 -8 0;500:-6 20 96 20 84 60 8 0 -8 0;750:-2 20 96 20 60 110 8 0 -8 0;1000:-6 20 96 20 84 60 8 0 -8 0;1250:-10 20 96 20 60 110 8 0 -8 0;1500:-6 20 96 20 84 60 8 0 -8 0;1800:50 20 40 80 -40 -20 10 -6 -10 -8;2150:50 20 40 80 -40 -20 10 -6 -10 -8;2600:" + S, "note@0.1 note@0.28 note@0.46 pop@0.75 pop@0.87");
            Duo pique = Deux("Pique-nique à deux", 120, "J'ai apporté à manger !", "Miam !", "C'était bon !", "On remet ça ?",
                "0:" + S + ";300:" + Cr + ";600:-8 4 40 40 -34 0 90 0 84 0;1000:0 10 88 0 -34 0 90 0 84 0;1400:-8 8 62 128 -34 0 90 0 84 0;1700:-6 16 72 140 -34 0 90 0 84 0;2000:-8 8 62 128 -34 0 90 0 84 0;2300:-6 16 72 140 -34 0 90 0 84 0;2700:-14 -16 60 70 -34 0 90 0 84 0;3100:" + Cr + ";3400:" + S,
                "0:" + S + ";300:" + Cr + ";600:-8 4 40 40 -34 0 90 0 84 0;1100:0 10 86 0 -34 0 90 0 84 0;1600:-6 16 72 140 -34 0 90 0 84 0;1900:-8 8 62 128 -34 0 90 0 84 0;2200:-6 16 72 140 -34 0 90 0 84 0;2700:-16 -16 60 100 50 110 90 0 84 0;3100:" + Cr + ";3400:" + S, "pop@0.3");
            pique.A.Objet = "item:bread"; pique.B.Objet = "pomme";
            Deux("Réveille-toi !", 58, "Oh non !", null, "Ouf, tu es là !", "Que s'est-il passé ?",
                "0:" + S + ";300:-10 -10 110 130 -110 -130 8 0 -8 0;600:34 14 50 20 46 24 80 -90 -10 -90 0 0 6;900:44 18 40 0 36 4 80 -90 -10 -90 0 0 6;1100:34 14 46 14 42 18 80 -90 -10 -90 0 0 6;1300:44 18 40 0 36 4 80 -90 -10 -90 0 0 6;1500:34 14 46 14 42 18 80 -90 -10 -90 0 0 6;1700:44 18 40 0 36 4 80 -90 -10 -90 0 0 6;2000:20 20 50 40 46 44 80 -90 -10 -90 0 0 4;2500:-10 -16 140 20 -140 -20 80 -90 -10 -90;3000:0 0 84 10 -20 20 10 -10 -10 -8;3500:" + S,
                "0:-16 -10 172 0 -172 0 4 0 -4 0;250:" + Dos + ";900:" + Dos + ";1000:0 -8 25 5 28 -5 15 0 12 0 4 -75;1150:" + Dos + ";1400:0 -8 25 5 28 -5 15 0 12 0 4 -75;1550:" + Dos + ";1800:0 -8 25 5 28 -5 15 0 12 0 4 -75;1950:" + Dos + ";2400:-10 -10 -30 -8 -40 -8 90 0 84 0;2800:0 16 150 115 -40 -8 90 0 84 0;3200:" + Cr + ";3500:" + S, "coup@0.26 coup@0.37 coup@0.49 tada@0.7");
            Duo duel = Deux("Duel à l'épée", 150, "En garde !", "Quand tu veux !", "Bien joué !", "Beau combat !",
                "0:" + G + ";250:-10 -5 160 30 55 110 14 -15 -14 -10;400:22 5 110 0 50 115 24 -22 -22 -6 0 0 20;600:" + G + ";800:-10 4 70 70 50 110 10 -20 -24 -18 0 0 -6;1000:" + G + ";1200:-12 -8 170 10 60 100 20 -20 -14 -14;1350:24 4 60 60 50 100 30 -30 -24 -8 0 0 8;1700:26 6 62 58 60 60 32 -32 -26 -8 0 0 12;2100:14 4 56 64 60 60 26 -28 -24 -8 0 0 2;2400:-8 -4 130 40 50 90 10 -20 -24 -16 0 0 -8;2800:0 -8 172 0 -20 20 8 0 -8 0;3200:" + S,
                "0:" + G + ";250:-6 0 90 60 50 110 12 -16 -20 -14;400:-10 4 70 70 50 110 10 -20 -24 -18 0 0 -6;600:-10 -5 160 30 55 110 14 -15 -14 -10;800:22 5 110 0 50 115 24 -22 -22 -6 0 0 20;1000:" + G + ";1200:-12 -8 170 10 60 100 20 -20 -14 -14;1350:24 4 60 60 50 100 30 -30 -24 -8 0 0 8;1700:14 4 56 64 60 60 26 -28 -24 -8 0 0 2;2100:26 6 62 58 60 60 32 -32 -26 -8 0 0 12;2400:-8 -4 130 40 50 90 10 -20 -24 -16 0 0 -8;2800:0 -8 172 0 -20 20 8 0 -8 0;3200:" + S, "coup@0.125 coup@0.25 coup@0.42");
            duel.A.Objet = duel.B.Objet = "epee";
            Duo sacre = Deux("Le couronnement", 70, "Un genou à terre !", null, "Vive le roi !", "Merci, mon peuple !",
                "0:" + S + ";400:-6 -10 150 20 146 24 8 0 -8 0;900:-6 -10 150 20 146 24 8 0 -8 0;1400:14 16 84 10 80 14 10 -6 -10 -6 0 0 4;1700:16 18 80 10 76 14 10 -6 -10 -6 0 0 4;2000:0 0 40 60 30 70 8 0 -8 0;2400:60 20 -10 5 -15 5 6 0 -6 0;2900:60 20 -10 5 -15 5 6 0 -6 0;3300:" + S,
                "0:" + S + ";400:10 10 20 60 -10 30 80 -90 -10 -90;900:20 26 40 70 -10 30 80 -90 -10 -90;1700:20 26 40 70 -10 30 80 -90 -10 -90;2000:4 -6 40 70 -10 30 80 -90 -10 -90;2400:-6 -10 -35 105 -45 112 8 0 -8 0;2900:-6 -10 150 40 -45 112 8 0 -8 0;3300:" + S, "tada@0.55");
            sacre.B.Objet = "sacre";
            Duo hypnose = Deux("Séance d'hypnose", 84, "Regarde ma main…", "Pff, ça ne marchera pas.", "Réveille-toi !", "Hein ? Quoi ?",
                "0:" + S + ";300:6 4 84 60 -35 105 8 0 -8 0;600:6 4 92 30 -35 105 8 0 -8 0;900:6 4 84 60 -35 105 8 0 -8 0;1200:6 4 92 30 -35 105 8 0 -8 0;1500:6 4 84 60 -35 105 8 0 -8 0;1900:0 -4 100 20 94 26 8 0 -8 0;2500:0 -4 110 10 104 16 8 0 -8 0;2900:0 0 70 100 66 104 8 0 -8 0;3000:0 0 78 88 74 92 8 0 -8 0;3400:" + S,
                "0:" + S + ";300:0 -6 35 115 45 105 6 0 -6 0;700:0 6 35 115 45 105 6 0 -6 0;1000:4 10 10 12 -10 12 8 -4 -4 -2 0 0 3;1300:-2 16 10 12 -10 12 4 -2 -8 -4 0 0 -3;1600:4 24 10 12 -10 12 8 -4 -4 -2 0 0 3;2000:10 34 88 -6 84 -6 8 -10 -2 -10;2500:12 36 90 -6 86 -6 10 -12 -2 -12;3000:-16 -16 110 50 -110 -50 16 -10 -16 -10 10;3400:" + S, "note@0.1 note@0.28 pop@0.87");
            hypnose.A.Objet = "pendule";
            Duo boxe = Deux("Cours de boxe", 78, "Allez, frappe !", "C'est parti !", "Bien, encore !", "Je suis une machine !",
                "0:" + S + ";250:0 0 100 40 94 46 12 -12 -14 -10;500:-6 2 104 50 90 40 10 -14 -16 -12 0 0 -2;700:0 0 100 40 94 46 12 -12 -14 -10;900:-6 2 94 40 104 56 10 -14 -16 -12 0 0 -3;1100:0 0 100 40 94 46 12 -12 -14 -10;1300:-6 2 104 50 90 40 10 -14 -16 -12 0 0 -4;1500:0 0 100 40 94 46 12 -12 -14 -10;1800:-16 -6 130 40 124 46 8 -20 -22 -16 0 0 -10;2200:-4 0 100 40 94 46 12 -12 -14 -10 0 0 -6;2600:0 -6 120 20 -35 105 8 0 -8 0;3000:" + S,
                "0:" + S + ";250:" + G + ";500:16 0 90 0 50 115 22 -20 -20 -6 0 0 6;700:" + G + ";900:14 0 55 110 88 0 22 -20 -20 -6 0 0 6;1100:" + G + ";1300:16 0 90 0 50 115 22 -20 -20 -6 0 0 6;1500:20 6 30 100 55 110 30 -40 -18 -20;1800:-8 -12 168 10 55 110 16 -10 -16 -6 10 0 4;2200:" + G + ";2600:-6 -15 160 -10 -160 10 8 0 -8 0 6;3000:" + S, "coup@0.17 coup@0.3 coup@0.43 coup@0.6");
            boxe.A.Objet = boxe.B.Objet = "gants";
            VingtQuatriemeDuos();
            VingtCinquiemeDuos();
            VingtSixiemeDuos();
            VingtSeptiemeDuos();
            Duos29();
            // danse à deux : la même danse, face à face (sur le tempo s'il y a de la musique)
            Duos.Add(new Duo { Nom = "Danse à deux", Distance = 85, DitA = "On danse ?", DitB = "Carrément !" });
        }

        static Duo Deux(string nom, double distance, string ditA, string ditB, string finA, string finB, string a, string b, string bruits)
        {
            var d = new Duo { Nom = nom, Distance = distance, DitA = ditA, DitB = ditB, FinA = finA, FinB = finB, A = Cles(null, nom, a), B = Cles(null, nom, b) };
            if (bruits != null)
            {
                string[] morceaux = bruits.Split(' ');
                d.A.Bruits = new string[morceaux.Length];
                d.A.BruitsA = new double[morceaux.Length];
                for (int i = 0; i < morceaux.Length; i++)
                {
                    string[] m = morceaux[i].Split('@');
                    d.A.Bruits[i] = m[0];
                    d.A.BruitsA[i] = double.Parse(m[1], CultureInfo.InvariantCulture);
                }
            }
            Duos.Add(d);
            return d;
        }

        // ------------------------------------------------------------ troisième fournée

        static void Troisieme()
        {
            // --- déplacements
            Pas("Course au ralenti", 45, 95, 50, 90, 16, 5, 60, 1.7);
            Pas("Titube", 16, 20, 0, 0, 6, 0, 30, 1.5, 7);
            Pas("Course en arrière", 38, 70, 40, 85, -8, 4, -150, 0.5);
            Pas("Shuffle", 20, 45, 25, 80, 4, 4, 100, 0.35);
            Anim cloche = Ajouter("Déplacements", "À cloche-pied", 0.5, 1, t =>
            {
                double u = Math.Max(0, Math.Sin(2 * Math.PI * t));
                double[] p = L("4 0 40 80 -40 80 4 -30 30 -100");
                p[I.Air] = 16 * u; p[I.Ge1] = -30 + 26 * u; p[I.Ha1] = 12 - 8 * u;
                return p;
            });
            cloche.Deplace = true; cloche.Vitesse = 70;
            Anim genoux = Ajouter("Déplacements", "Marche sur les genoux", 0.9, 1, t =>
            {
                double s = Math.Sin(2 * Math.PI * t);
                double[] p = L("0 0 0 20 0 20 0 -95 0 -95");
                p[I.Ha1] = 16 * s; p[I.Ha2] = -16 * s; p[I.Ep1] = -20 * s; p[I.Ep2] = 20 * s; p[I.Torse] = 3 * s;
                return p;
            });
            genoux.Deplace = true; genoux.Vitesse = 26;
            Anim boite = Ajouter("Déplacements", "Boitille", 1.1, 1, t =>
            {
                double f = 2 * Math.PI * t, s = Math.Sin(f), c = Math.Cos(f);
                double[] p = L("8 5 0 20 0 20 0 0 0 0");
                p[I.Ha1] = 24 * s; p[I.Ge1] = -40 * Math.Max(0, c); p[I.Ha2] = -10 * s; p[I.Torse] = 8 + 9 * Math.Max(0, -s); p[I.Ep1] = -14 * s; p[I.Ep2] = 30 + 10 * s; p[I.Co2] = 70;
                return p;
            });
            boite.Deplace = true; boite.Vitesse = 30;
            Anim ours = Ajouter("Déplacements", "À quatre pattes", 0.8, 1, t =>
            {
                double s = Math.Sin(2 * Math.PI * t);
                double[] p = L("0 -30 0 0 0 0 0 0 0 0 0 55");
                p[I.Ep1] = 55 + 22 * s; p[I.Ep2] = 55 - 22 * s; p[I.Ha1] = 40 - 24 * s; p[I.Ge1] = -40 - 20 * Math.Max(0, s); p[I.Ha2] = 40 + 24 * s; p[I.Ge2] = -40 - 20 * Math.Max(0, -s);
                return p;
            });
            ours.Deplace = true; ours.Vitesse = 60;
            Anim plane = Ajouter("Déplacements", "Vole comme un super-héros", 1.2, 1, t =>
            {
                double s = Math.Sin(2 * Math.PI * t);
                double[] p = L("0 -30 172 0 10 5 -8 0 -4 -10 70 80");
                p[I.Air] = 70 + 6 * s; p[I.Rot] = 80 + 3 * s; p[I.Ha2] = -4 + 5 * s;
                return p;
            });
            plane.Deplace = true; plane.Vitesse = 210; plane.Son = "lance";

            // --- combat
            const string F = "Combat";
            Coup("Coup de tête", "-15 -20 60 100 50 105 10 -15 -16 -10", "35 25 40 60 30 70 30 -30 -24 -8 0 0 10");
            Cles(F, "Coup de pied en vrille", "0:" + G + ";140:-6 0 60 95 45 105 30 -40 -8 -12 6 90;260:-20 0 55 100 30 110 100 -4 -10 -10 32 200;380:-10 0 60 95 45 105 60 -60 -8 -12 14 320;500:" + G + " 0 360");
            Cles(F, "Coup de pied en ciseaux", "0:" + G + ";140:" + Cr + ";280:-15 0 60 95 45 105 110 -4 -30 -70 40;400:-15 0 60 95 45 105 -20 -70 115 -4 46;540:-5 0 60 95 45 105 40 -50 20 -45 18;660:" + Cr + ";820:" + G);
            double[] g = L(G), pied = L("-16 0 55 100 30 110 92 -4 -8 -10"), piedHaut = L("-30 -5 40 100 20 110 132 -4 -10 -8"), piedBas = L("-4 0 60 95 45 105 52 -2 -8 -12");
            ClesP(F, "Pluie de coups de pied", new[] { 0, 0.14, 0.26, 0.38, 0.5, 0.62, 0.74, 0.86, 1.1 }, new[] { g, piedBas, g, pied, g, piedHaut, pied, piedHaut, g });
            Cles(F, "Poing du dragon", "0:" + G + ";180:22 5 10 95 55 110 62 -112 52 -104;340:-8 -15 150 30 50 115 20 -30 -10 -60 55;500:-10 -18 170 10 50 115 10 -10 -14 -40 82;680:0 0 100 40 50 100 30 -50 20 -45 30;800:" + Cr + ";1000:" + G);
            Cles(F, "Marteau géant", "0:" + G + ";300:-15 -10 170 10 175 5 14 -10 -16 -6;430:45 15 40 0 45 0 60 -95 30 -70;900:45 15 40 0 45 0 60 -95 30 -70;1200:" + G, "marteau");
            Cles(F, "Lancer de javelot", "0:" + S + ";300:-15 -5 -110 20 70 10 -20 -10 22 -15;430:20 5 100 0 -40 30 28 -26 -24 -6 0 0 10;800:22 6 60 5 -40 30 28 -26 -24 -6 0 0 10;1100:" + S, "javelot");
            Ajouter(F, "Nunchaku", 0.6, 6, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L(G);
                p[I.Ep1] = 60 + 50 * Math.Sin(f); p[I.Co1] = 60 + 40 * Math.Cos(2 * f);
                return p;
            }).Objet = "baton";
            Osc(F, "Esquives de boxeur", "20 5 75 100 60 108 30 -40 -6 -30 0 0 -8", "20 5 75 100 60 108 10 -35 -26 -40 0 0 8", 0.5, 6);
            Cles(F, "Épée : parade et riposte", "0:6 0 40 80 -20 60 14 -15 -14 -10;200:0 0 70 110 -20 60 14 -15 -14 -10;450:-4 0 76 112 -22 60 12 -18 -16 -12;560:14 0 92 0 -50 30 34 -30 -28 -4 0 0 14;700:14 0 92 0 -50 30 34 -30 -28 -4 0 0 14;950:6 0 40 80 -20 60 14 -15 -14 -10", "epee");
            Cles(F, "Charge", "0:" + G + ";150:30 0 -60 20 -70 20 40 -60 -30 -20;300:30 0 -60 20 -70 20 -30 -20 40 -60;450:30 0 -60 20 -70 20 40 -60 -30 -20;600:16 0 90 0 50 115 24 -22 -22 -6;780:16 0 90 0 50 115 24 -22 -22 -6;1000:" + G, null, 250);

            // --- acrobaties
            const string A = "Acrobaties";
            Cles(A, "Triple salto", "0:" + S + ";180:" + Cr + ";330:-5 -10 160 10 -170 -10 8 -5 -4 -5 55 20;520:" + Boule + " 130 280;720:" + Boule + " 155 560;920:" + Boule + " 130 840;1090:5 0 80 20 70 25 40 -40 25 -35 40 1050;1200:" + Cr + " 0 1080;1420:" + S + " 0 1080", null, 80);
            Cles(A, "Salto tendu", "0:" + S + ";150:" + Cr + ";280:-5 -10 172 5 -172 -5 5 0 -5 0 40 30;440:0 0 175 0 -175 0 3 0 -3 0 86 150;600:0 0 175 0 -175 0 3 0 -3 0 80 270;720:5 0 80 20 70 25 30 -30 20 -25 26 345;820:" + Cr + " 0 360;1020:" + S + " 0 360", null, 70);
            Cles(A, "Roue sans les mains", "0:-4 -8 60 20 -60 -20 20 0 -20 0;220:0 0 40 60 -40 -60 35 0 -35 0 30 90;440:0 0 40 60 -40 -60 35 0 -35 0 48 180;660:0 0 40 60 -40 -60 35 0 -35 0 30 270;860:-4 -8 60 20 -60 -20 20 -10 -20 -10 0 360;1050:" + S + " 0 360", null, 130);
            Cles(A, "Rondade flip", "0:-4 -8 170 0 190 0 20 0 -20 0;220:0 0 170 0 190 0 35 0 -35 0 0 90;440:0 0 170 0 190 0 35 0 -35 0 0 180;660:0 0 170 0 190 0 20 -20 -20 -20 0 290;800:" + Cr + " 0 360;950:-15 -20 170 0 -175 0 8 -5 -4 -5 30 335;1100:" + Boule + " 74 210;1250:" + Boule + " 66 80;1380:5 0 80 20 70 25 40 -40 25 -35 20 10;1480:" + Cr + ";1680:" + S, null, 70);
            Cles(A, "Équilibre sur la tête", "0:" + S + ";300:80 10 150 0 145 0 30 -40 -30 0 0 40;650:0 0 150 100 155 95 4 0 -4 0 0 180;1300:0 0 150 100 155 95 50 0 -50 0 0 180;1950:0 0 150 100 155 95 4 0 -4 0 0 180;2300:80 10 150 0 145 0 30 -40 -30 0 0 40;2600:" + S);
            Cles(A, "Grand jeté", "0:" + S + ";160:10 0 -40 20 60 20 40 -60 -30 -20;320:0 -10 150 0 -150 0 85 0 -85 0 44;500:0 -10 150 0 -150 0 85 0 -85 0 56;660:8 0 60 30 50 30 40 -50 -20 -40 18;780:" + Cr + ";960:" + S, null, 190);
            Ajouter("Danses", "Vague du corps", 1.1, 5, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L(S);
                p[I.Torse] = 14 * Math.Sin(f); p[I.Tete] = 10 * Math.Sin(f - 1); p[I.Ha1] = 6 + 6 * Math.Sin(f + 1); p[I.Ha2] = -6 + 6 * Math.Sin(f + 1);
                p[I.Ge1] = p[I.Ge2] = -14 * (1 + Math.Sin(f + 2)); p[I.Ep1] = 20 + 20 * Math.Sin(f - 2); p[I.Ep2] = -20 + 20 * Math.Sin(f - 2);
                return p;
            }).Objet = "note";

            // --- sport
            const string P = "Sport";
            Osc(P, "Tractions", "0 -10 178 0 180 0 2 -10 -2 -30 30", "0 -10 70 110 72 108 10 -30 6 -50 56", 1.6, 5, "barre");
            Ajouter(P, "Mountain climbers", 0.5, 8, t =>
            {
                double s = Math.Sin(2 * Math.PI * t);
                double[] p = L(Planche);
                p[I.Ha1] = 70 * Math.Max(0, s); p[I.Ge1] = -90 * Math.Max(0, s); p[I.Ha2] = 2 + 70 * Math.Max(0, -s); p[I.Ge2] = -90 * Math.Max(0, -s);
                return p;
            });
            Cles(P, "Haltérophilie", "0:" + S + ";300:40 -10 20 0 22 0 70 -115 60 -108;700:10 -5 60 130 62 130 30 -50 20 -45;1000:0 -8 178 0 180 0 8 0 -8 0;1800:0 -8 178 0 180 0 10 -4 -10 -4;2100:30 0 20 0 22 0 50 -80 40 -75;2400:" + S, "haltere");
            Osc(P, "Fentes sautées", "5 0 -35 105 -45 112 70 -85 -40 -75", "5 0 -35 105 -45 112 -40 -75 70 -85 14", 0.8, 6);
            Cles(P, "Kata de karaté", "0:" + G + ";350:16 0 90 0 50 115 24 -22 -22 -6 0 0 8;700:6 0 110 80 100 85 14 -15 -14 -10;1050:20 10 50 60 40 70 25 -40 -10 -35;1400:-16 0 55 100 30 110 92 -4 -8 -10;1750:" + G + ";2100:45 15 60 80 55 85 6 0 -6 0;2600:" + S);
            Cles(P, "Tai-chi", "0:" + S + ";900:4 0 70 20 30 60 20 -30 -14 -24;1800:8 0 100 10 -40 40 34 -40 -20 -16 0 0 6;2700:0 0 40 70 80 20 14 -30 -20 -30 0 0 -4;3600:-4 0 -30 40 110 10 -10 -20 26 -36 0 0 -8;4500:" + S);
            Ajouter(P, "Rameur", 1.4, 5, t =>
            {
                double c = Math.Cos(2 * Math.PI * t), d = (1 + c) / 2;
                double[] p = L("0 0 0 0 0 0 0 0 0 0");
                p[I.Ha1] = 95 + 20 * d; p[I.Ge1] = -10 - 70 * d; p[I.Ha2] = 92 + 20 * d; p[I.Ge2] = -8 - 70 * d;
                p[I.Torse] = -22 + 34 * d; p[I.Ep1] = 78 - 30 * (1 - d); p[I.Co1] = 4 + 80 * (1 - d); p[I.Ep2] = 74 - 30 * (1 - d); p[I.Co2] = 6 + 80 * (1 - d);
                return p;
            });
            Cles(P, "Smash de volley", "0:" + S + ";200:" + Cr + ";400:-12 -15 -60 60 150 10 10 -30 -10 -50 46;520:14 0 110 0 60 40 20 -20 -10 -40 52;700:20 5 40 10 30 30 30 -50 20 -45 20;820:" + Cr + ";1000:" + S, "ballontir");
            Osc(P, "Jongle avec un ballon", "-4 8 20 30 -30 30 30 -20 -6 -4", "-4 8 20 30 -30 30 72 -62 -6 -4", 0.5, 10, "ballonjongle");
            Ajouter(P, "Hula hoop", 0.6, 8, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("0 0 120 60 -120 -60 8 -8 -8 -8");
                p[I.X] = 6 * Math.Sin(f); p[I.Torse] = -4 * Math.Sin(f);
                return p;
            }).Objet = "cerceau";
            Osc(P, "Ski (schuss)", "40 -25 -40 100 -45 100 70 -110 64 -104", "44 -22 -36 104 -41 104 76 -118 70 -112", 0.9, 4, "planche");

            // --- vie quotidienne
            const string Q = "Quotidien";
            Osc(Q, "Fait ses lacets", "55 25 30 20 35 15 80 -120 -10 -100", "57 27 34 16 31 19 80 -120 -10 -100", 0.4, 8);
            Osc(Q, "Balaie", "20 10 40 10 30 110 12 -10 -10 -6", "22 12 15 15 26 112 14 -12 -8 -8", 0.8, 6, "balai");
            Osc(Q, "Parapluie", "0 0 60 110 -8 12 6 0 -6 0", "0 2 61 110 -8 12 6 0 -6 0", 1.6, 3, "parapluie");
            Osc(Q, "Joue de la guitare", "-6 0 -10 80 -50 -70 10 -8 -8 -4", "-6 4 -10 118 -50 -66 10 -10 -8 -6", 0.3, 12, "guitare").Son = "note";
            Osc(Q, "Chante au micro", "-8 -15 70 130 -40 20 8 0 -8 0", "-14 -24 72 132 -60 10 10 -6 -8 -4", 0.8, 5, "micro");
            Osc(Q, "DJ", "10 10 100 130 60 30 10 -8 -8 -8", "12 14 100 132 72 10 12 -12 -8 -10", 0.4, 10, "note");
            Osc(Q, "Joue à la console", "5 20 55 60 60 55 90 0 84 0", "7 22 58 57 57 58 90 0 84 0", 0.25, 14, "telephone");
            Osc(Q, "Lit le journal assis", "-8 20 50 80 55 75 90 0 84 0", "-8 23 51 80 56 75 90 0 84 0", 1.8, 3, "livre");
            Osc(Q, "A le hoquet", S, "-4 -10 12 14 -12 14 6 0 -6 0 7", 0.9, 5).Son = "pop";
            Autre(Osc("Gestes", "Mange", "4 8 40 60 -8 12", "6 14 75 135 -8 12", 0.6, 5));
            Autre(Osc("Gestes", "Tousse", "20 20 80 130 -8 12", "10 10 80 125 -8 12", 0.3, 5));
            Osc("Gestes", "Se frotte les yeux", "8 20 85 140 90 135", "8 22 88 138 87 137", 0.3, 6);
            Autre(Osc("Gestes", "Fait du stop", "0 0 70 30 -8 12", "0 0 76 18 -8 12", 0.8, 3));
            Osc("Gestes", "Prend une photo", "6 10 80 110 75 115", "6 12 81 110 76 115", 1.2, 2, "telephone").Son = "pop";
            Autre(Osc("Gestes", "Ouf !", "0 -5 120 120 -8 12", "0 -5 126 100 -8 12", 0.6, 2));
            Autre(Osc("Gestes", "Se gratte la nuque", "6 10 165 110 -8 12", "6 10 165 126 -8 12", 0.3, 5));
            Osc("Gestes", "Câlin", "-4 -5 80 -10 -80 10", "6 5 60 80 55 85", 1.0, 2, "coeur");
            Osc("Gestes", "Se ronge les ongles", "10 15 85 135 20 95", "10 17 87 133 20 95", 0.15, 12);
            Anim peche = Osc("Fenêtres", "Pêche depuis le bord", "-8 5 60 30 50 40 22 -4 4 -32 -44", "-10 2 64 34 54 44 20 -6 6 -30 -44", 2.0, 5, "canne");
            peche.SurFenetre = true;

            // --- émotions
            const string E = "Émotions";
            Osc(E, "Fou rire", "0 0 60 60 70 50 60 -80 20 -20 0 -75", "5 5 70 50 60 60 20 -20 60 -80 0 -68", 0.3, 10);
            Osc(E, "Caprice", "0 -10 150 60 170 10 -15 -60 -12 0 0 75", "0 -8 170 10 150 60 -15 0 -12 -60 0 75", 0.25, 10, "exclam");
            Osc(E, "Choqué", "-10 -15 150 100 -150 -100 8 0 -8 0", "-12 -18 152 104 -152 -104 10 -4 -10 -4", 0.5, 4, "exclam");
            Osc(E, "Supplie", "20 -20 75 60 80 55 5 -95 -5 -90", "24 -24 78 58 83 53 5 -95 -5 -90", 0.5, 5);
            Osc(E, "Triomphe à genoux", "-20 -25 165 -5 -165 5 10 -100 0 -95", "-23 -28 168 -2 -168 2 10 -100 0 -95", 0.7, 4);
            Cles(E, "Dépité", "0:" + S + ";300:0 -6 35 80 25 85 6 0 -6 0;700:0 4 15 30 5 35 6 0 -6 0;1100:18 30 5 5 -5 5 6 -5 -6 -5;2000:20 34 5 5 -5 5 6 -6 -6 -6;2400:" + S);
            Osc(E, "Shoote dans un caillou", "8 20 -30 -40 -35 -45 6 0 -6 0", "8 22 -30 -40 -35 -45 40 -10 -6 0", 0.9, 3);
            Osc(E, "Surexcité", "0 -10 150 40 -150 -40 10 -20 -10 -20 0 0 -8", "0 -12 160 20 -160 -20 20 -40 -20 -40 30 0 8", 0.35, 8, "note");
        }

        // ------------------------------------------------------------ deuxième fournée : fenêtres, pouvoirs, numéros

        static void Nouveautes()
        {
            // sur une fenêtre : les jambes pendent dans le vide (hauteur négative = sous la ligne du sol)
            Anim bord = Osc("Fenêtres", "Assis au bord, balance les jambes", "-8 0 -25 -10 -35 -10 22 -4 4 -32 -44", "-8 3 -25 -10 -35 -10 4 -32 22 -4 -44", 1.0, 8);
            bord.SurFenetre = true;
            Anim reve = Osc("Fenêtres", "Assis au bord, rêvasse", "-14 -18 -30 -12 -40 -12 14 -8 8 -14 -44", "-16 -22 -30 -12 -40 -12 12 -10 10 -12 -44", 2.4, 4, "note");
            reve.SurFenetre = true;
            Anim guette = Osc("Fenêtres", "Regarde en bas", "55 25 30 5 20 10 75 -120 60 -110", "62 30 34 5 24 10 78 -124 62 -112", 1.6, 3);
            guette.SurFenetre = true;
            Anim allonge = Osc("Fenêtres", "Allongé au bord, un bras dans le vide", "0 5 -72 0 28 -5 15 0 12 0 -36 -75", "0 8 -58 0 28 -5 15 0 12 0 -34 -75", 2.2, 4);
            allonge.SurFenetre = true;
            Anim funambule = Pas("Funambule", 18, 22, 0, 0, 0, 0, 30, 1.3, 6);
            funambule.Famille = "Fenêtres";
            if (!Familles.Contains("Fenêtres")) Familles.Add("Fenêtres");

            // d'autres façons d'avancer
            Anim rampe = Ajouter("Déplacements", "Rampe", 1.1, 1, t =>
            {
                double s = Math.Sin(2 * Math.PI * t);
                double[] p = L("0 -25 0 0 0 0 0 0 0 0 0 78");
                p[I.Ep1] = 150 + 30 * s; p[I.Co1] = 40 - 30 * s; p[I.Ep2] = 150 - 30 * s; p[I.Co2] = 40 + 30 * s;
                p[I.Ha1] = -10 + 30 * Math.Max(0, s); p[I.Ge1] = -70 * Math.Max(0, s); p[I.Ha2] = -10 + 30 * Math.Max(0, -s); p[I.Ge2] = -70 * Math.Max(0, -s);
                return p;
            });
            rampe.Deplace = true; rampe.Vitesse = 28;
            Anim roule = Ajouter("Déplacements", "Roule en boule", 0.55, 1, t => { double[] p = L(Boule); p[I.Rot] = 360 * t; return p; });
            roule.Deplace = true; roule.Vitesse = 170; roule.Son = "swish";
            Anim grenouille = Ajouter("Déplacements", "Sauts de grenouille", 0.8, 1, t =>
            {
                double u = Math.Max(0, Math.Sin(2 * Math.PI * t));
                double[] p = L(Cr);
                p[I.Air] = 34 * u; p[I.Ha1] = 62 - 40 * u; p[I.Ge1] = -112 + 90 * u; p[I.Ha2] = 52 - 60 * u; p[I.Ge2] = -104 + 80 * u; p[I.Ep1] = -30 + 150 * u; p[I.Ep2] = -40 + 150 * u;
                return p;
            });
            grenouille.Deplace = true; grenouille.Vitesse = 95; grenouille.Son = "saut";
            Anim patine = Pas("Patinage", 34, 12, 40, 10, 14, 0, 150, 1.5);
            patine.Objet = "planche";

            // pouvoirs et armes
            const string F = "Combat";
            Cles(F, "Rayon d'énergie", "0:" + G + ";400:-12 0 -35 70 -25 80 20 -30 -18 -25;800:-14 0 -38 72 -28 82 22 -34 -18 -28;900:18 0 92 2 86 6 28 -26 -26 -6 0 0 10;1700:20 0 93 2 87 6 30 -28 -26 -6 0 0 8;2000:" + G, "rayon");
            Cles(F, "Tir à l'arc", "0:" + S + ";300:-4 0 20 120 92 2 14 -6 -16 -4;700:-8 0 -30 150 92 2 16 -8 -16 -4;800:-6 0 10 100 92 2 16 -8 -16 -4;1200:-6 0 10 100 92 2 16 -8 -16 -4;1500:" + S, "arc");
            Cles(F, "Lance un shuriken", "0:" + G + ";200:-10 -5 -100 70 60 60 -10 -12 16 -10;320:16 0 95 5 -40 40 28 -24 -22 -6 0 0 8;700:16 0 60 10 -40 40 28 -24 -22 -6 0 0 8;950:" + G, "shuriken");
            Osc(F, "Bouclier", "8 0 75 95 -20 60 20 -22 -16 -14", "10 2 78 92 -22 62 22 -26 -16 -16", 0.7, 4, "bouclier");
            Ajouter(F, "Toupie de combat", 0.45, 5, t => { double[] p = L("0 0 90 0 -90 0 60 -30 -20 -10"); p[I.Ep1] = 90 + 360 * t; p[I.Ep2] = -90 + 360 * t; p[I.Air] = 6; return p; }).Objet = "baton";

            // numéros
            const string A = "Acrobaties";
            Cles(A, "Double saut", "0:" + S + ";150:" + Cr + ";300:-4 -10 172 5 -172 -5 5 0 -5 0 34;440:" + Boule + " 42;560:-4 -10 150 20 -150 -20 20 -40 -10 -30 60;700:-4 -10 172 5 -172 -5 5 0 -5 0 92;860:8 0 60 30 50 30 30 -50 20 -45 50;1000:" + Cr + ";1200:" + S);
            Ajouter(A, "Moulin à vent", 0.7, 5, t => { double[] p = L("0 0 140 20 -140 -20 50 -10 -50 -10"); p[I.Rot] = 360 * t; return p; }).Son = "swish";
            Ajouter(A, "Le ver", 1.0, 4, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("0 0 150 60 152 58 -15 0 -12 0 0 78");
                p[I.Torse] = -18 * Math.Sin(f); p[I.Ha1] = -15 + 22 * Math.Sin(f + 1.5); p[I.Ha2] = -12 + 22 * Math.Sin(f + 1.5); p[I.Air] = 5 * Math.Max(0, Math.Sin(f + 0.8));
                return p;
            }).Vitesse = 30;
            Cles(A, "Glissade sur les genoux", "0:" + S + ";200:10 0 60 30 50 30 40 -60 20 -50;420:-25 -20 160 -10 -160 10 10 -100 0 -95;1100:-28 -22 165 -6 -165 6 10 -100 0 -95;1500:" + S, "note", 190);
            Ajouter("Quotidien", "Jongle", 0.6, 8, t =>
            {
                double s = Math.Sin(2 * Math.PI * t);
                double[] p = L("0 -12 0 0 0 0 8 0 -8 0");
                p[I.Ep1] = 40 + 12 * s; p[I.Co1] = 80 - 14 * s; p[I.Ep2] = 30 - 12 * s; p[I.Co2] = 85 + 14 * s;
                return p;
            }).Objet = "jongle";
            Osc("Quotidien", "Joue au yo-yo", "4 12 70 20 -10 12 8 0 -8 0", "4 14 60 40 -10 12 8 0 -8 0", 0.7, 8, "yoyo");
            Osc("Quotidien", "Prend un selfie", "-4 -8 115 15 -35 105 10 0 -8 0", "-6 -10 118 12 -35 105 14 -6 -8 0", 1.0, 3, "telephone");
            Osc("Émotions", "Cœur avec les bras", "0 -8 160 70 -160 -70 8 0 -8 0", "0 -10 163 74 -163 -74 8 0 -8 0 3", 0.8, 4, "coeur");
            Cles("Émotions", "Saute de joie en tournant", "0:" + S + ";150:" + Cr + ";300:-4 -10 172 5 -172 -5 5 0 -5 0 30;430:" + Boule + " 52 180;560:-4 -10 172 5 -172 -5 5 0 -5 0 30 345;680:" + Cr + " 0 360;850:-6 -15 160 -10 -160 10 8 0 -8 0 0 360;1300:-8 -18 165 -5 -165 5 8 0 -8 0 0 360;1500:" + S + " 0 360", "note");
        }

        // Les bruitages : attribués d'après la famille et le nom, pour ne pas les répéter sur 300 lignes.
        static void Sonoriser()
        {
            foreach (Anim a in Toutes)
            {
                if (a.Son != null) continue;
                string n = a.Nom;
                switch (a.Famille)
                {
                    case "Combat":
                        if (n.StartsWith("Épée") || n.StartsWith("Bâton") || n.StartsWith("Lance") || n.StartsWith("Toupie")) Bruit(a, "swish", 0.3);
                        else if (n.Contains("énergie") || n.StartsWith("Onde") || n.StartsWith("Rayon")) Bruit(a, "energie", 0.05);
                        else if (n.StartsWith("Tir")) Bruit(a, "swish", 0.5);
                        else if (!n.StartsWith("Garde") && !n.StartsWith("Sautille") && !n.StartsWith("Provocation") && !n.StartsWith("Salut") && !n.StartsWith("Esquive") && !n.StartsWith("Bouclier")) Bruit(a, "coup", 0.4);
                        break;
                    case "Acrobaties":
                        if (n.StartsWith("Roulade") || n.StartsWith("Roue") || n.StartsWith("Toupie")) Bruit(a, "swish", 0.2);
                        else if (n.StartsWith("Sa") || n.StartsWith("Double") || n.StartsWith("Flip") || n.StartsWith("Kip") || n.StartsWith("Plongeon")) Bruit(a, "saut", 0.15);
                        break;
                    case "Émotions":
                        if (n.StartsWith("Victoire") || n.StartsWith("Joie") || n.StartsWith("Danse") || n.StartsWith("Saute")) Bruit(a, "tada", 0.1);
                        else if (n.StartsWith("Surprise")) Bruit(a, "pop", 0.05);
                        break;
                    case "Quotidien":
                        if (n.StartsWith("Glisse") || n.StartsWith("Trébuche")) Bruit(a, "glisse", 0.05);
                        else if (n.StartsWith("Éternue")) Bruit(a, "coup", 0.45);
                        else if (n.StartsWith("Siffle")) Bruit(a, "note", 0.1);
                        break;
                    case "Sport":
                        if (n.StartsWith("Tir") || n.StartsWith("Lancer") || n.StartsWith("Bowling") || n.StartsWith("Swing") || n.StartsWith("Service")) Bruit(a, "swish", 0.35);
                        else if (n.StartsWith("Burpee")) Bruit(a, "saut", 0.7);
                        break;
                    case "Gestes":
                        if (n.StartsWith("Yes") || n.StartsWith("Idée")) Bruit(a, "note", 0.1);
                        break;
                }
            }
        }

        static void Bruit(Anim a, string son, double quand)
        {
            a.Son = son;
            a.SonA = quand;
        }

        // ------------------------------------------------------------ attentes (entre deux actions)

        static void Attentes()
        {
            Repos.Add(Ajouter(null, "Debout", 3.2, 1, t =>
            {
                double[] p = L(S);
                double r = Math.Sin(2 * Math.PI * t) * R.D("respiration") / 100;
                p[I.Torse] += 1.5 * r; p[I.Ep1] += 2 * r; p[I.Ep2] -= 2 * r; p[I.Co1] += 2 * r; p[I.Tete] -= r;
                return p;
            }));
            Repos.Add(Ajouter(null, "Décontracté", 4.0, 1, t =>
            {
                double[] p = L("-2 0 4 8 -14 16 10 -6 -8 0");
                double r = Math.Sin(2 * Math.PI * t) * R.D("respiration") / 100;
                p[I.Torse] += 2 * r; p[I.Ha1] += 2 * r; p[I.Ge1] -= 3 * Math.Abs(r);
                return p;
            }));
            Repos.Add(Ajouter(null, "Poids sur une jambe", 4.4, 1, t =>
            {
                double[] p = L("3 2 -30 100 -12 14 2 0 -14 -12");
                p[I.Torse] += 1.5 * Math.Sin(2 * Math.PI * t) * R.D("respiration") / 100;
                return p;
            }));
        }

        // ------------------------------------------------------------ déplacements

        // A = écart des jambes, K = levée du genou, B = balancier des bras, C = pli du coude.
        static Anim Pas(string nom, double A, double K, double B, double C, double penche, double rebond, double v, double T,
            int bras = 0, double flex = 0, double assise = 0, bool robot = false)
        {
            Anim a = Ajouter("Déplacements", nom, T, 1, t =>
            {
                if (robot) t = Math.Floor(t * 8) / 8;
                double f = 2 * Math.PI * t, s = Math.Sin(f), c = Math.Cos(f);
                var p = new double[I.N];
                p[I.Ha1] = A * s + assise; p[I.Ha2] = -A * s + assise;
                p[I.Ge1] = -(flex + K * Math.Max(0, c)); p[I.Ge2] = -(flex + K * Math.Max(0, -c));
                p[I.Torse] = penche + 2 * Math.Sin(2 * f); p[I.Tete] = -penche * 0.4;
                p[I.Air] = rebond * Math.Abs(s);
                switch (bras)
                {
                    case 0: p[I.Ep1] = -B * s; p[I.Ep2] = B * s; p[I.Co1] = C + 8 * Math.Max(0, -s); p[I.Co2] = C + 8 * Math.Max(0, s); break;
                    case 1: p[I.Ep1] = 88 + 4 * s; p[I.Ep2] = 82 - 4 * s; p[I.Co1] = 5; p[I.Co2] = 8; break;                 // bras tendus devant
                    case 2: p[I.Ep1] = -75; p[I.Ep2] = -68; p[I.Co1] = -8; p[I.Co2] = -8; break;                             // bras en arrière
                    case 3: p[I.Ep1] = 165 + 15 * Math.Sin(3 * f); p[I.Ep2] = -165 + 15 * Math.Sin(3 * f + 2); p[I.Co1] = 15; p[I.Co2] = -15; break;
                    case 4: p[I.Ep1] = -35; p[I.Co1] = 105; p[I.Ep2] = -45; p[I.Co2] = 112; break;                           // mains sur les hanches
                    case 5: p[I.Ep1] = 50; p[I.Co1] = 110; p[I.Ep2] = 40; p[I.Co2] = 118; break;                             // mains repliées
                    case 6: p[I.Ep1] = 90 + 14 * Math.Sin(2 * f); p[I.Ep2] = -90 + 14 * Math.Sin(2 * f); p[I.Torse] += 4 * Math.Sin(2 * f); break;   // bras en balancier
                    case 7: p[I.Ep1] = 30 + 40 * Math.Sin(f + 1); p[I.Ep2] = -30 + 40 * Math.Sin(f + 2.5); p[I.Co1] = 20; p[I.Co2] = 20; p[I.Torse] += 14 * s; p[I.Tete] = 10 * Math.Sin(f + 0.8); break;   // titube
                }
                return p;
            });
            a.Deplace = true;
            a.Vitesse = v;
            return a;
        }

        static void Deplacements()
        {
            Marche = Pas("Marche", 26, 40, 24, 15, 4, 0, 70, 0.9);
            Pas("Marche lente", 16, 26, 12, 10, 2, 0, 35, 1.4);
            Pas("Marche rapide", 32, 50, 40, 60, 8, 0, 120, 0.6);
            Pas("Petit trot", 32, 70, 30, 85, 10, 4, 150, 0.55);
            Course = Pas("Course", 45, 95, 50, 90, 16, 7, 240, 0.45);
            Pas("Sprint", 55, 110, 65, 95, 24, 10, 360, 0.36);
            Pas("Pas de loup", 30, 60, 10, 70, 22, 0, 40, 1.3, 0, 25, 20);
            Pas("Marche militaire", 40, 12, 55, 5, 0, 0, 80, 0.8);
            Pas("Genoux hauts", 42, 110, 40, 90, -4, 3, 60, 0.6);
            Pas("Zombie", 14, 15, 0, 0, 12, 0, 25, 1.6, 1);
            Pas("Course ninja", 50, 100, 0, 0, 40, 5, 320, 0.4, 2);
            Pas("Marche accroupie", 22, 30, 10, 60, 30, 0, 45, 0.9, 0, 70, 45);
            Pas("Moonwalk", 22, 8, 10, 10, -4, 0, -60, 1.0);
            Pas("Marche arrière", 20, 30, 15, 15, -3, 0, -45, 1.0);
            Pas("Sautille", 30, 80, 35, 60, 4, 14, 110, 0.6);
            Pas("Démarche cool", 22, 30, 32, 20, -6, 2, 55, 1.1);
            Pas("Sur la pointe des pieds", 14, 30, 0, 0, 0, 3, 45, 0.5, 5);
            Pas("Fuite paniquée", 45, 90, 0, 0, 12, 6, 260, 0.4, 3);
            Pas("Mains sur les hanches (marche)", 24, 35, 0, 0, -3, 0, 60, 1.0, 4);
            Pas("Robot", 24, 40, 30, 80, 0, 0, 50, 1.0, 0, 0, 0, true);
            Pas("Pas de géant", 50, 30, 45, 10, 6, 2, 110, 1.2);
            Pas("Petits pas pressés", 12, 25, 20, 80, 6, 1, 90, 0.3);
        }

        // ------------------------------------------------------------ danses : un mouvement de bras x un mouvement de jambes

        static void Danses()
        {
            var nomsBras = new[] { "Poings en l'air", "Disco", "Vague", "Mains en l'air", "Moulinets", "Déhanché", "Tape des mains", "Boxe",
                "Twist des bras", "Robot", "Guitare", "Lasso", "Égyptien", "Poulet", "Dab", "Rouleau",
                "Floss", "YMCA", "Essuie-glaces", "Pom-pom",
                "Macarena", "Hélicoptère", "Cadres", "Brasse", "Fièvre du samedi soir", "Tape des cuisses", "Maracas", "Bras qui se balancent",
                "Manivelle", "Papillon", "Clap haut-bas", "Roulé d'épaules", "Pointe gauche-droite", "Vague à deux bras",
                "Pluie", "Pêche à la ligne", "Caddie", "Pousse le plafond", "Poing qui pompe", "Bisous", "Batterie", "Mains sur la tête",
                "Ciseaux", "Balancier", "Chef d'orchestre", "Thriller", "Tire la corde", "Soleil", "Pagaie", "Confettis", "Vitres", "Cloche", "Tambourin", "Bras en croix", "Petit chien", "Lancer franc", "Coucou-caché", "Semeur", "Archer", "Marionnette", "Biceps", "Trompette", "Joystick", "Pizzaiolo", "Pistolets", "Électrique", "Grelots", "Bonhomme de neige", "Crawl", "Au téléphone", "Ange de neige", "Kung-fu", "Vampire", "Jongleur", "Balai", "Garde-à-vous", "Selfie", "Plongeur", "Ballerine", "Contrôleur aérien", "Pianiste", "Épouvantail", "Chenille", "Chevalier", "Accordéon", "Éventail", "Bolas", "Platines", "Volant", "Cœur avec les mains", "Aviron", "Mains de jazz",
                "Gorille", "Fouet", "Pompe à vélo", "Mains de hula", "Tricot", "Arc-en-ciel", "Shimmy", "Bouquet final", "Palmas", "Moulin à poivre" };
            // les quatre temps de la macarena : bras tendus, mains aux épaules, mains sur la tête, mains aux hanches
            var macarena = new[] { new double[] { 90, 0, 86, 0 }, new double[] { 70, 150, 66, 150 }, new double[] { 150, 110, 146, 110 }, new double[] { 30, 100, -30, -100 } };
            // les quatre lettres de YMCA : (épaule1, coude1, épaule2, coude2)
            var lettres = new[] { new double[] { 150, 0, -150, 0 }, new double[] { 120, 120, -120, -120 }, new double[] { 150, 50, 40, -40 }, new double[] { 172, 25, -172, -25 } };
            var bras = new Action<double, double, double, double[]>[]
            {
                (f, s, c, p) => { p[I.Ep1] = 125 + 45 * s; p[I.Co1] = 35; p[I.Ep2] = 125 - 45 * s; p[I.Co2] = 35; },
                (f, s, c, p) => { p[I.Ep1] = 85 + 70 * s; p[I.Co1] = 8; p[I.Ep2] = -25 - 10 * s; p[I.Co2] = 100; p[I.Tete] -= 8 * s; },
                (f, s, c, p) => { p[I.Ep1] = 90 + 35 * s; p[I.Co1] = 30 * Math.Sin(f - 1); p[I.Ep2] = -90 - 35 * s; p[I.Co2] = -30 * Math.Sin(f + 2.1); },
                (f, s, c, p) => { p[I.Ep1] = 165 + 14 * s; p[I.Co1] = 12; p[I.Ep2] = -165 + 14 * s; p[I.Co2] = -12; },
                (f, s, c, p) => { p[I.Ep1] = f * 57.2958; p[I.Co1] = 15; p[I.Ep2] = f * 57.2958 + 180; p[I.Co2] = 15; },
                (f, s, c, p) => { p[I.Ep1] = -35; p[I.Co1] = 105; p[I.Ep2] = -45; p[I.Co2] = 112; p[I.Torse] += 6 * s; },
                (f, s, c, p) => { p[I.Ep1] = 155 + 18 * c; p[I.Co1] = 18; p[I.Ep2] = 205 - 18 * c; p[I.Co2] = -18; },
                (f, s, c, p) => { p[I.Ep1] = 75; p[I.Co1] = 95 - 90 * Math.Max(0, s); p[I.Ep2] = 65; p[I.Co2] = 100 - 95 * Math.Max(0, -s); },
                (f, s, c, p) => { p[I.Ep1] = 45 + 35 * s; p[I.Co1] = 85; p[I.Ep2] = 45 - 35 * s; p[I.Co2] = 85; },
                (f, s, c, p) => { double q = Math.Round(s); p[I.Ep1] = 90 * Math.Max(0, q); p[I.Co1] = 90; p[I.Ep2] = 90 * Math.Max(0, -q); p[I.Co2] = 90; },
                (f, s, c, p) => { p[I.Ep1] = 35; p[I.Co1] = 75 + 25 * Math.Sin(4 * f); p[I.Ep2] = 105; p[I.Co2] = 75; p[I.Torse] -= 8; p[I.Tete] += 10 * Math.Sin(2 * f); },
                (f, s, c, p) => { p[I.Ep1] = 165 + 18 * s; p[I.Co1] = 45 + 40 * c; p[I.Ep2] = -30; p[I.Co2] = 100; },
                (f, s, c, p) => { p[I.Ep1] = 92 + 6 * s; p[I.Co1] = 88; p[I.Ep2] = -92 + 6 * s; p[I.Co2] = 88; p[I.Tete] += 6 * s; },
                (f, s, c, p) => { p[I.Ep1] = 35 + 40 * Math.Abs(s); p[I.Co1] = 140; p[I.Ep2] = -35 - 40 * Math.Abs(s); p[I.Co2] = -140; },
                (f, s, c, p) => { double w = (1 + Math.Tanh(4 * s)) / 2; p[I.Ep1] = 118 + 14 * w; p[I.Co1] = 150 - 150 * w; p[I.Ep2] = 132 - 14 * w; p[I.Co2] = 150 * w; p[I.Tete] += 26; p[I.Torse] += 16; },
                (f, s, c, p) => { p[I.Ep1] = 70 + 15 * Math.Sin(2 * f); p[I.Co1] = 95 + 15 * Math.Cos(2 * f); p[I.Ep2] = 70 - 15 * Math.Sin(2 * f); p[I.Co2] = 95 - 15 * Math.Cos(2 * f); },
                (f, s, c, p) => { double w = Math.Sin(2 * f); p[I.Ep1] = 40 * w; p[I.Co1] = 8; p[I.Ep2] = 40 * w - 12; p[I.Co2] = 8; p[I.X] -= 5 * w; },
                (f, s, c, p) =>
                {
                    double t = f / (2 * Math.PI) * 4, k = Math.Max(0, (t - Math.Floor(t) - 0.7) / 0.3);
                    double[] a = lettres[(int)Math.Floor(t) % 4], b = lettres[((int)Math.Floor(t) + 1) % 4];
                    k = k * k * (3 - 2 * k);
                    p[I.Ep1] = a[0] + (b[0] - a[0]) * k; p[I.Co1] = a[1] + (b[1] - a[1]) * k; p[I.Ep2] = a[2] + (b[2] - a[2]) * k; p[I.Co2] = a[3] + (b[3] - a[3]) * k;
                },
                (f, s, c, p) => { p[I.Ep1] = 90; p[I.Co1] = 90 + 35 * s; p[I.Ep2] = 80; p[I.Co2] = 90 + 35 * s; },
                (f, s, c, p) => { double w = (1 + Math.Tanh(4 * s)) / 2; p[I.Ep1] = -35 + 205 * w; p[I.Co1] = 105 - 105 * w; p[I.Ep2] = 170 - 215 * w; p[I.Co2] = 105 * w; },
                (f, s, c, p) =>
                {
                    double t = f / (2 * Math.PI) * 4, k = Math.Max(0, (t - Math.Floor(t) - 0.6) / 0.4);
                    double[] a = macarena[(int)Math.Floor(t) % 4], b = macarena[((int)Math.Floor(t) + 1) % 4];
                    k = k * k * (3 - 2 * k);
                    p[I.Ep1] = a[0] + (b[0] - a[0]) * k; p[I.Co1] = a[1] + (b[1] - a[1]) * k; p[I.Ep2] = a[2] + (b[2] - a[2]) * k; p[I.Co2] = a[3] + (b[3] - a[3]) * k;
                },
                (f, s, c, p) => { p[I.Ep1] = 165; p[I.Co1] = 70 * s; p[I.Ep2] = -20; p[I.Co2] = 20; p[I.Tete] -= 10; },
                (f, s, c, p) => { p[I.Ep1] = 120 + 30 * s; p[I.Co1] = 100; p[I.Ep2] = 120 - 30 * s; p[I.Co2] = 100; },
                (f, s, c, p) => { p[I.Ep1] = 90 + 60 * c; p[I.Co1] = 60 - 60 * c; p[I.Ep2] = 86 + 60 * c; p[I.Co2] = 64 - 60 * c; p[I.Torse] += 6 * c; },
                (f, s, c, p) => { double w = (1 + s) / 2; p[I.Ep1] = 30 + 125 * w; p[I.Co1] = 10; p[I.Ep2] = -30 - 20 * s; p[I.Co2] = 100; p[I.Torse] -= 6 * s; },
                (f, s, c, p) => { p[I.Ep1] = 40 + 60 * Math.Max(0, s); p[I.Co1] = 70 - 40 * Math.Max(0, s); p[I.Ep2] = 40 + 60 * Math.Max(0, -s); p[I.Co2] = 70 - 40 * Math.Max(0, -s); },
                (f, s, c, p) => { p[I.Ep1] = 80; p[I.Co1] = 100 + 30 * Math.Sin(4 * f); p[I.Ep2] = 70; p[I.Co2] = 100 - 30 * Math.Sin(4 * f); },
                (f, s, c, p) => { p[I.Ep1] = 150 + 25 * s; p[I.Co1] = -20 * s; p[I.Ep2] = 150 - 25 * s; p[I.Co2] = 20 * s; p[I.Tete] += 8 * s; },
                (f, s, c, p) => { p[I.Ep1] = 80 + 25 * c; p[I.Co1] = 60 + 30 * s; p[I.Ep2] = 80 - 25 * c; p[I.Co2] = 60 - 30 * s; },
                (f, s, c, p) => { p[I.Ep1] = f * 57.2958; p[I.Co1] = 20; p[I.Ep2] = f * 57.2958 + 8; p[I.Co2] = 20; p[I.Torse] += 6 * s; },
                (f, s, c, p) => { p[I.Ep1] = 95 + 75 * s; p[I.Co1] = 15; p[I.Ep2] = 99 + 75 * s; p[I.Co2] = 15; },
                (f, s, c, p) => { p[I.Ep1] = 10 + 22 * s; p[I.Co1] = 30 + 22 * c; p[I.Ep2] = -10 + 22 * c; p[I.Co2] = 30 + 22 * s; p[I.Torse] += 8 * s; p[I.Tete] -= 8 * s; },
                (f, s, c, p) => { p[I.Ep1] = 90 + 62 * Math.Max(0, s); p[I.Co1] = 0; p[I.Ep2] = -90 - 62 * Math.Max(0, -s); p[I.Co2] = 0; p[I.Tete] += 10 * s; },
                (f, s, c, p) => { p[I.Ep1] = 100 + 40 * s; p[I.Co1] = 30 * Math.Sin(f - 1.2); p[I.Ep2] = 100 + 40 * Math.Sin(f - 0.6); p[I.Co2] = 30 * Math.Sin(f - 1.8); },
                // pluie : les mains descendent en frétillant ; pêche : il lance la ligne et mouline ; caddie : il pousse et attrape sur l'étagère
                (f, s, c, p) => { double d = (1 - c) / 2; p[I.Ep1] = 170 - 90 * d; p[I.Co1] = 10 + 12 * Math.Sin(6 * f); p[I.Ep2] = 166 - 90 * d; p[I.Co2] = 14 - 12 * Math.Sin(6 * f); },
                (f, s, c, p) => { p[I.Ep1] = 40 + 120 * Math.Max(0, s); p[I.Co1] = 20; p[I.Ep2] = 60; p[I.Co2] = 100 + 30 * Math.Sin(4 * f); },
                (f, s, c, p) => { p[I.Ep1] = 78; p[I.Co1] = 12; p[I.Ep2] = 78 + 80 * Math.Max(0, s); p[I.Co2] = 12 + 30 * Math.Max(0, -s); },
                (f, s, c, p) => { double d = Math.Abs(s); p[I.Ep1] = 140 + 20 * d; p[I.Co1] = 70 - 60 * d; p[I.Ep2] = 136 + 20 * d; p[I.Co2] = 74 - 60 * d; },
                (f, s, c, p) => { double d = Math.Abs(s); p[I.Ep1] = 120 + 40 * d; p[I.Co1] = 90 - 80 * d; p[I.Ep2] = -20; p[I.Co2] = 30; },
                (f, s, c, p) => { p[I.Ep1] = 100; p[I.Co1] = 150 - 140 * Math.Max(0, s); p[I.Ep2] = 96; p[I.Co2] = 150 - 140 * Math.Max(0, -s); },
                (f, s, c, p) => { double w = Math.Sin(2 * f); p[I.Ep1] = 70; p[I.Co1] = 60 + 50 * Math.Max(0, w); p[I.Ep2] = 60; p[I.Co2] = 60 + 50 * Math.Max(0, -w); p[I.Tete] += 6 * w; },
                (f, s, c, p) => { p[I.Ep1] = 150 + 12 * s; p[I.Co1] = 130; p[I.Ep2] = 146 - 12 * s; p[I.Co2] = 134; p[I.Torse] += 5 * s; },
                (f, s, c, p) => { p[I.Ep1] = 90 + 34 * s; p[I.Co1] = 0; p[I.Ep2] = 90 - 34 * s; p[I.Co2] = 0; },
                (f, s, c, p) => { p[I.Ep1] = 75 * s; p[I.Co1] = 12; p[I.Ep2] = -75 * s; p[I.Co2] = 12; },
                (f, s, c, p) => { p[I.Ep1] = 110 + 30 * s; p[I.Co1] = 40 + 30 * c; p[I.Ep2] = 110 - 30 * s; p[I.Co2] = 40 - 30 * c; p[I.Tete] -= 6; },
                (f, s, c, p) => { double w = Math.Tanh(4 * s); p[I.Ep1] = 95 * w; p[I.Co1] = 60 * w; p[I.Ep2] = 80 * w; p[I.Co2] = 70 * w; p[I.Tete] += 10 * w; },
                // il tire une corde vers le bas, une main après l'autre ; soleil : les deux bras tournent en sens inverse
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ep1] = 150 - 80 * u; p[I.Co1] = 20 + 60 * u; p[I.Ep2] = 146 - 80 * d; p[I.Co2] = 24 + 60 * d; },
                (f, s, c, p) => { p[I.Ep1] = f * 57.2958; p[I.Co1] = 6; p[I.Ep2] = -f * 57.2958; p[I.Co2] = -6; },
                // pagaie : les deux mains plongent d'un côté puis de l'autre ; confettis : il lance tout en l'air, encore et encore
                (f, s, c, p) => { p[I.Ep1] = 60 + 50 * s; p[I.Co1] = 30 + 20 * c; p[I.Ep2] = 40 + 50 * s; p[I.Co2] = 50 + 20 * c; p[I.Torse] += 6 * s; },
                (f, s, c, p) => { double d = Math.Abs(s); p[I.Ep1] = 60 + 110 * d; p[I.Co1] = 80 - 70 * d; p[I.Ep2] = 56 + 110 * d; p[I.Co2] = 84 - 70 * d; p[I.Tete] -= 12 * d; },
                // vitres : les deux mains font des ronds devant lui ; cloche : il tire sur la corde à deux mains, de tout son corps
                (f, s, c, p) => { p[I.Ep1] = 100 + 25 * c; p[I.Co1] = 30 + 25 * s; p[I.Ep2] = 100 - 25 * c; p[I.Co2] = 30 - 25 * s; },
                (f, s, c, p) => { p[I.Ep1] = 165 + 20 * s; p[I.Co1] = 20; p[I.Ep2] = 161 + 20 * s; p[I.Co2] = 24; p[I.Torse] += 7 * s; },
                // tambourin : une main le secoue au-dessus de la tête ; bras en croix : il se balance, les bras grands ouverts
                (f, s, c, p) => { double w = Math.Sin(4 * f); p[I.Ep1] = 150 + 10 * w; p[I.Co1] = 40 + 30 * w; p[I.Ep2] = -20; p[I.Co2] = 30; p[I.Torse] += 4 * s; },
                (f, s, c, p) => { p[I.Ep1] = 95 + 20 * s; p[I.Co1] = 0; p[I.Ep2] = -95 + 20 * s; p[I.Co2] = 0; p[I.Torse] += 8 * s; },
                // petit chien : il nage comme un chiot ; lancer franc : un bras arme et tire, encore et encore
                (f, s, c, p) => { p[I.Ep1] = 70 + 20 * s; p[I.Co1] = 60 + 30 * c; p[I.Ep2] = 70 - 20 * s; p[I.Co2] = 60 - 30 * c; },
                (f, s, c, p) => { double u = Math.Max(0, s); p[I.Ep1] = 100 + 60 * u; p[I.Co1] = 100 - 90 * u; p[I.Ep2] = 60; p[I.Co2] = 100; p[I.Tete] -= 10 * u; },
                // coucou-caché : les mains devant le visage, puis grandes ouvertes ; semeur : une poignée devant, une poignée derrière
                (f, s, c, p) => { double d = Math.Abs(s); p[I.Ep1] = 120 - 40 * d; p[I.Co1] = 150 - 110 * d; p[I.Ep2] = 116 - 40 * d; p[I.Co2] = 154 - 110 * d; },
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ep1] = 40 + 100 * u; p[I.Co1] = 60 - 50 * u; p[I.Ep2] = -30 - 80 * d; p[I.Co2] = 20 - 40 * d; },
                // archer : un bras tendu, l'autre bande la corde puis lâche ; marionnette : les coudes montent, les avant-bras pendent
                (f, s, c, p) => { double u = Math.Max(0, s); p[I.Ep1] = 95; p[I.Co1] = 0; p[I.Ep2] = 88 - 10 * u; p[I.Co2] = 40 + 110 * u; p[I.Tete] -= 6 * u; },
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ep1] = 70 + 70 * u; p[I.Co1] = -90 + 30 * u; p[I.Ep2] = 70 + 70 * d; p[I.Co2] = -90 + 30 * d; p[I.Tete] += 8 * s; },
                // biceps : il gonfle un bras puis l'autre ; trompette : les mains devant la bouche, les doigts pianotent
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ep1] = 95; p[I.Co1] = 50 + 80 * u; p[I.Ep2] = -95; p[I.Co2] = -50 - 80 * d; p[I.Tete] += 10 * s; },
                (f, s, c, p) => { double w = Math.Sin(4 * f); p[I.Ep1] = 104; p[I.Co1] = 122 + 14 * w; p[I.Ep2] = 98; p[I.Co2] = 112 - 14 * w; p[I.Tete] -= 8 + 6 * s; p[I.Torse] -= 4 * s; },
                // joystick : une main remue la manette, l'autre tape les boutons ; pizzaiolo : la pâte tourne au-dessus de sa tête
                (f, s, c, p) => { double w = Math.Sin(4 * f); p[I.Ep1] = 70 + 8 * w; p[I.Co1] = 60 + 10 * c; p[I.Ep2] = 64; p[I.Co2] = 70 + 30 * Math.Max(0, Math.Sin(6 * f)); p[I.Torse] += 6 * s; },
                (f, s, c, p) => { p[I.Ep1] = 160 + 15 * s; p[I.Co1] = 40 + 30 * c; p[I.Ep2] = -30; p[I.Co2] = 100; p[I.Tete] -= 12; },
                // pistolets : les doigts pointés devant puis en l'air, tour à tour ; électrique : les bras tressautent comme sous le courant
                (f, s, c, p) => { p[I.Ep1] = 90 + 50 * Math.Max(0, s); p[I.Co1] = 10; p[I.Ep2] = 90 + 50 * Math.Max(0, -s); p[I.Co2] = 10; p[I.Tete] += 4 * s; },
                (f, s, c, p) => { p[I.Ep1] = 120 + 25 * Math.Sin(13 * f); p[I.Co1] = 20 + 20 * Math.Sin(17 * f); p[I.Ep2] = -120 + 25 * Math.Sin(11 * f + 1); p[I.Co2] = -20 + 20 * Math.Sin(19 * f + 2); p[I.Tete] += 6 * Math.Sin(23 * f); },
                // grelots : les deux mains les secouent près de la tête ; bonhomme de neige : les bras raides comme deux branches
                (f, s, c, p) => { double w = Math.Sin(8 * f); p[I.Ep1] = 140 + 10 * w; p[I.Co1] = 60 + 12 * w; p[I.Ep2] = 136 - 10 * w; p[I.Co2] = 64 - 12 * w; p[I.Tete] += 5 * s; },
                (f, s, c, p) => { p[I.Ep1] = 100 + 12 * s; p[I.Co1] = -20; p[I.Ep2] = -100 + 12 * s; p[I.Co2] = 20; p[I.Torse] += 4 * s; },
                // crawl : les bras tournent vers l'avant, l'un après l'autre ; au téléphone : une main à l'oreille, l'autre bat la mesure
                (f, s, c, p) => { p[I.Ep1] = -f * 57.2958; p[I.Co1] = -12; p[I.Ep2] = -f * 57.2958 + 180; p[I.Co2] = -12; p[I.Torse] += 14; p[I.Tete] -= 10; },
                (f, s, c, p) => { p[I.Ep1] = 104; p[I.Co1] = 136; p[I.Ep2] = 30 + 40 * s; p[I.Co2] = 50 + 20 * c; p[I.Tete] += 8 + 5 * s; },
                // ange de neige : les deux bras montent et descendent bien à plat ; kung-fu : les mains fendent l'air, l'une en haut, l'autre en bas
                (f, s, c, p) => { p[I.Ep1] = 92 + 66 * s; p[I.Co1] = 4; p[I.Ep2] = -92 - 66 * s; p[I.Co2] = -4; },
                (f, s, c, p) => { double w = Math.Tanh(3 * s); p[I.Ep1] = 92 + 58 * w; p[I.Co1] = 30 - 26 * w; p[I.Ep2] = 88 - 58 * w; p[I.Co2] = 30 + 26 * w; p[I.Tete] -= 4 * w; },
                // vampire : la cape devant le visage ; jongleur : les mains montent tour à tour ; balai : les deux mains sur le manche
                (f, s, c, p) => { p[I.Ep1] = 96 + 8 * s; p[I.Co1] = 108 + 8 * s; p[I.Ep2] = -64 - 22 * c; p[I.Co2] = -16; p[I.Tete] += 8 * s; },
                (f, s, c, p) => { double u = Math.Max(0, Math.Sin(2 * f)), d = Math.Max(0, -Math.Sin(2 * f)); p[I.Ep1] = 40 + 30 * u; p[I.Co1] = 60 + 20 * u; p[I.Ep2] = 30 + 30 * d; p[I.Co2] = 70 + 20 * d; p[I.Tete] -= 14; },
                (f, s, c, p) => { p[I.Ep1] = 52 + 26 * s; p[I.Co1] = 36; p[I.Ep2] = 18 + 26 * s; p[I.Co2] = 58; p[I.Torse] += 12; },
                // garde-à-vous : il salue, puis claque les bras le long du corps ; selfie : un bras tendu, l'autre fait le V
                (f, s, c, p) => { double w = (1 + Math.Tanh(5 * s)) / 2; p[I.Ep1] = 6 + 90 * w; p[I.Co1] = 4 + 130 * w; p[I.Ep2] = -4; p[I.Co2] = 4; },
                (f, s, c, p) => { p[I.Ep1] = 116 + 8 * s; p[I.Co1] = 12; p[I.Ep2] = -130 + 10 * Math.Sin(2 * f); p[I.Co2] = -40; p[I.Tete] += 10 * s; },
                // plongeur : une main se pince le nez, l'autre ondule en l'air ; ballerine : les bras s'arrondissent au-dessus de la tête
                (f, s, c, p) => { p[I.Ep1] = 78; p[I.Co1] = 134; p[I.Ep2] = 166 + 12 * Math.Sin(2 * f); p[I.Co2] = 16 * Math.Sin(2 * f - 1); p[I.Torse] += 8 * s; },
                (f, s, c, p) => { p[I.Ep1] = 118 + 30 * s; p[I.Co1] = 46; p[I.Ep2] = -118 - 30 * s; p[I.Co2] = -46; p[I.Tete] -= 4; },
                // contrôleur aérien : les bras tendus changent de signal d'un coup ; pianiste : les doigts courent sur le clavier
                (f, s, c, p) => { double w = Math.Tanh(5 * s), v = Math.Tanh(5 * c); p[I.Ep1] = 130 + 42 * w; p[I.Co1] = 0; p[I.Ep2] = -130 + 42 * v; p[I.Co2] = 0; },
                (f, s, c, p) => { double w = Math.Sin(6 * f); p[I.Ep1] = 62 + 8 * s; p[I.Co1] = 40 + 13 * w; p[I.Ep2] = 54 + 8 * s; p[I.Co2] = 46 - 13 * w; p[I.Tete] += 8 * Math.Sin(2 * f); },
                // épouvantail : les avant-bras pendent et ballottent ; chenille : les mains sur les épaules de devant ; chevalier : il brandit puis abat une épée imaginaire
                (f, s, c, p) => { p[I.Ep1] = 92 + 6 * s; p[I.Co1] = -74 + 34 * Math.Sin(2 * f); p[I.Ep2] = -92 + 6 * s; p[I.Co2] = 74 + 34 * Math.Sin(2 * f + 0.8); p[I.Tete] += 14 * s; },
                (f, s, c, p) => { p[I.Ep1] = 84 + 5 * Math.Sin(2 * f); p[I.Co1] = 10; p[I.Ep2] = 78 + 5 * Math.Sin(2 * f); p[I.Co2] = 14; p[I.Tete] += 10 * s; },
                (f, s, c, p) => { double u = (1 + Math.Tanh(4 * s)) / 2; p[I.Ep1] = 60 + 110 * u; p[I.Co1] = 6 + 20 * u; p[I.Ep2] = 50 + 40 * u; p[I.Co2] = 90; p[I.Torse] += 8 - 14 * u; },
                // accordéon : les mains s'écartent et se rejoignent ; éventail ; bolas : les bras écartés, les poignets tournent ; platines : une main sur l'oreille, l'autre fait tourner le disque
                (f, s, c, p) => { double u = (1 + s) / 2; p[I.Ep1] = 34 + 54 * u; p[I.Co1] = 60 - 44 * u; p[I.Ep2] = -34 - 54 * u; p[I.Co2] = -60 + 44 * u; p[I.Tete] += 8 * c; },
                (f, s, c, p) => { p[I.Ep1] = 70 + 70 * Math.Max(0, s); p[I.Co1] = 108 - 90 * Math.Max(0, s) + 8 * Math.Sin(5 * f); p[I.Ep2] = -35; p[I.Co2] = 105; p[I.Tete] -= 6 * s; },
                (f, s, c, p) => { p[I.Ep1] = 92 + 12 * s; p[I.Co1] = 14 * c; p[I.Ep2] = -92 + 12 * s; p[I.Co2] = 14 * c; p[I.Torse] += 5 * s; },
                (f, s, c, p) => { p[I.Ep1] = 56 + 14 * Math.Sin(3 * f); p[I.Co1] = 34 - 16 * Math.Sin(3 * f); p[I.Ep2] = 150; p[I.Co2] = 128; p[I.Tete] += 10 * Math.Sin(2 * f); p[I.Torse] += 6; },
                // volant : les mains tournent un grand volant ; cœur : les mains se rejoignent au-dessus de la tête ; aviron : il tire sur les rames ; mains de jazz : bras ouverts, les mains tremblent
                (f, s, c, p) => { p[I.Ep1] = 74 + 22 * s; p[I.Co1] = 30 - 10 * s; p[I.Ep2] = 74 - 22 * s; p[I.Co2] = 30 + 10 * s; p[I.Torse] += 4 * s; p[I.Tete] += 5 * s; },
                (f, s, c, p) => { double u = Math.Max(0, s); p[I.Ep1] = 158 + 4 * u; p[I.Co1] = 40 + 6 * u; p[I.Ep2] = 154 + 4 * u; p[I.Co2] = 46 + 6 * u; p[I.Tete] -= 6 + 4 * c; },
                (f, s, c, p) => { double u = (1 + s) / 2; p[I.Ep1] = 96 - 70 * u; p[I.Co1] = 4 + 106 * u; p[I.Ep2] = 92 - 70 * u; p[I.Co2] = 8 + 106 * u; p[I.Torse] += 14 - 22 * u; },
                (f, s, c, p) => { double w = Math.Sin(7 * f); p[I.Ep1] = 118 + 6 * w; p[I.Co1] = -14 + 10 * w; p[I.Ep2] = -118 - 6 * w; p[I.Co2] = 14 - 10 * w; p[I.Tete] += 6 * s; p[I.Torse] -= 3; },
                // gorille : les poings tambourinent sur la poitrine ; fouet : une main tient le bol, l'autre bat ; pompe à vélo : les deux mains poussent vers le bas ; hula : les bras ondulent ensemble
                (f, s, c, p) => { double w = Math.Sin(2 * f), u = Math.Max(0, w), d = Math.Max(0, -w); p[I.Ep1] = 72; p[I.Co1] = -90 - 35 * u; p[I.Ep2] = 66; p[I.Co2] = -84 - 35 * d; p[I.Torse] += 10; p[I.Tete] -= 8 + 4 * s; },
                (f, s, c, p) => { double w = 4 * f; p[I.Ep1] = 52 + 9 * Math.Cos(w); p[I.Co1] = 44 + 12 * Math.Sin(w); p[I.Ep2] = 40; p[I.Co2] = 52; p[I.Tete] += 10; p[I.Torse] += 4 * s; },
                (f, s, c, p) => { double u = (1 + s) / 2; p[I.Ep1] = 44 - 32 * u; p[I.Co1] = 64 - 54 * u; p[I.Ep2] = 48 - 32 * u; p[I.Co2] = 60 - 54 * u; p[I.Torse] += 4 + 18 * u; p[I.Tete] += 8 * u; },
                (f, s, c, p) => { double w = Math.Sin(3 * f); p[I.Ep1] = 72 + 40 * s; p[I.Co1] = 18 * w; p[I.Ep2] = 58 + 40 * s; p[I.Co2] = -18 * w; p[I.Tete] -= 6 * s; p[I.Torse] -= 3 * s; },
                // tricot : les aiguilles s'entrechoquent devant la poitrine ; arc-en-ciel : un bras trace un grand arc par-dessus sa tête ; shimmy : les épaules tremblent ; bouquet final : les mains jaillissent vers le ciel et s'ouvrent
                (f, s, c, p) => { double w = Math.Sin(6 * f); p[I.Ep1] = 38 + 6 * w; p[I.Co1] = 74 - 8 * w; p[I.Ep2] = 34 - 6 * w; p[I.Co2] = 78 + 8 * w; p[I.Tete] += 12; },
                (f, s, c, p) => { p[I.Ep1] = 180 + 76 * s; p[I.Co1] = 6; p[I.Ep2] = -30 - 16 * s; p[I.Co2] = 40; p[I.Tete] -= 8 * s; p[I.Torse] -= 4 * s; },
                (f, s, c, p) => { double w = Math.Sin(10 * f); p[I.Ep1] = 34 + 8 * w; p[I.Co1] = 76; p[I.Ep2] = -34 - 8 * w; p[I.Co2] = -76; p[I.Torse] += 4 * w; p[I.Tete] -= 3 * w; },
                (f, s, c, p) => { double u = (1 + Math.Tanh(4 * s)) / 2; p[I.Ep1] = 48 + 110 * u; p[I.Co1] = 74 - 64 * u; p[I.Ep2] = 44 + 140 * u; p[I.Co2] = 78 - 90 * u; p[I.Tete] -= 12 * u; },
                // palmas : les mains frappent haut, près du visage, comme au flamenco ; moulin à poivre : une main au-dessus de l'autre, elles tournent en sens contraire
                (f, s, c, p) => { double w = Math.Sin(4 * f); p[I.Ep1] = 118 + 6 * w; p[I.Co1] = 70 - 14 * w; p[I.Ep2] = 112 - 6 * w; p[I.Co2] = 76 + 14 * w; p[I.Tete] -= 6 + 4 * s; },
                (f, s, c, p) => { double w = Math.Sin(6 * f); p[I.Ep1] = 60 + 4 * w; p[I.Co1] = 50 + 16 * w; p[I.Ep2] = 50 - 4 * w; p[I.Co2] = 40 - 16 * w; p[I.Tete] += 8; p[I.Torse] += 3 * s; },
            };
            var nomsJambes = new[] { "rebond", "pas chassés", "coups de pied", "twist", "course sur place", "sauts", "squats", "talons", "genoux", "charleston", "accroupi", "fentes", "pointes", "ruades", "sautillés", "glissés", "marche", "écarts", "grands battements", "piétinements", "sur un pied", "pas de patineur", "cha-cha", "pas de bourrée", "grands pliés", "ciseaux", "talon-pointe", "kangourou", "pas du crabe", "kick-ball-change", "talons aux fesses", "pas balancés", "sauts en grand écart", "ronds de hanches", "moonwalk", "gigue", "pas de tango", "salsa", "claquettes", "jambe en caoutchouc", "sirtaki" };
            var tempos = new[] { 0.7, 0.9, 0.8, 0.8, 0.6, 0.7, 1.1, 0.8, 0.7, 0.8, 0.8, 1.0, 0.7, 0.7, 0.6, 0.9, 0.8, 0.6, 0.9, 0.5, 0.6, 0.8, 1.0, 0.8, 1.2, 0.8, 0.9, 0.7, 0.6, 0.9, 0.7, 1.1, 0.8, 1.0, 1.0, 0.7, 1.2, 0.8, 0.6, 0.8, 0.9 };
            var jambes = new Action<double, double, double, double[]>[]
            {
                (f, s, c, p) => { double d = Math.Abs(s); p[I.Ha1] = 8 + 14 * d; p[I.Ge1] = -28 * d; p[I.Ha2] = -8 + 14 * d; p[I.Ge2] = -28 * d; },
                (f, s, c, p) => { p[I.X] = 14 * s; p[I.Ha1] = 10 + 8 * s; p[I.Ha2] = -10 + 8 * s; p[I.Ge1] = p[I.Ge2] = -(6 + 14 * Math.Abs(c)); },
                (f, s, c, p) => { p[I.Ha1] = 8 + 62 * Math.Max(0, s); p[I.Ge1] = -8; p[I.Ha2] = -8 + 62 * Math.Max(0, -s); p[I.Ge2] = -8; p[I.Air] = 4 * Math.Abs(s); p[I.Torse] = -6 * Math.Abs(s); },
                (f, s, c, p) => { p[I.Ha1] = 24 + 12 * s; p[I.Ha2] = 4 + 12 * s; p[I.Ge1] = p[I.Ge2] = -32; p[I.Torse] = -8 * s; },
                (f, s, c, p) => { p[I.Ha1] = 38 * s; p[I.Ge1] = -(10 + 70 * Math.Max(0, c)); p[I.Ha2] = -38 * s; p[I.Ge2] = -(10 + 70 * Math.Max(0, -c)); p[I.Air] = 3 * Math.Abs(s); },
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Air] = 26 * u * u; p[I.Ha1] = 8 + 10 * u + 17 * d; p[I.Ha2] = -8 - 10 * u + 17 * d; p[I.Ge1] = p[I.Ge2] = -34 * d; },
                (f, s, c, p) => { double d = (1 - c) / 2; p[I.Ha1] = 8 + 62 * d; p[I.Ge1] = -112 * d; p[I.Ha2] = -4 + 56 * d; p[I.Ge2] = -104 * d; p[I.Torse] = 22 * d; },
                (f, s, c, p) => { p[I.Ha1] = 6 + 28 * Math.Max(0, s); p[I.Ge1] = -10 * Math.Max(0, -s); p[I.Ha2] = -6 + 34 * Math.Max(0, -s); p[I.Ge2] = -10 * Math.Max(0, s); },
                // genoux levés tour à tour ; charleston : la même jambe devant puis derrière ; accroupi : les coups de pied du kazatchok
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 8 + 78 * u; p[I.Ge1] = -8 - 92 * u; p[I.Ha2] = -8 + 86 * d; p[I.Ge2] = -8 - 92 * d; p[I.Air] = 3 * Math.Abs(s); },
                (f, s, c, p) => { p[I.Ha1] = 46 * s; p[I.Ge1] = -6 - 44 * Math.Max(0, -s); p[I.Ha2] = -6; p[I.Ge2] = -10 - 12 * Math.Abs(s); p[I.Torse] = -4 * s; },
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 62 + 33 * u; p[I.Ge1] = -128 + 123 * u; p[I.Ha2] = 58 + 37 * d; p[I.Ge2] = -124 + 119 * d; p[I.Torse] = -6; },
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 8 + 40 * u - 30 * d; p[I.Ge1] = -60 * u - 10 * d; p[I.Ha2] = -8 - 30 * u + 40 * d; p[I.Ge2] = -10 * u - 60 * d; },
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 6 + 34 * u; p[I.Ge1] = -4; p[I.Ha2] = -6 - 30 * d; p[I.Ge2] = -22 * d; },      // pointes : un pied devant, l'autre derrière
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 6 - 36 * u; p[I.Ge1] = -72 * u; p[I.Ha2] = -6 - 30 * d; p[I.Ge2] = -72 * d; p[I.Torse] = 6; },      // ruades : les talons partent en arrière
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 6 + 50 * u; p[I.Ge1] = -60 * u; p[I.Ha2] = -6 + 50 * d; p[I.Ge2] = -60 * d; p[I.Air] = 10 * Math.Abs(s); },      // sautillés
                (f, s, c, p) => { p[I.X] = 10 * c; p[I.Ha1] = 18 * s; p[I.Ha2] = -18 * s; p[I.Ge1] = -24 * Math.Max(0, c); p[I.Ge2] = -24 * Math.Max(0, -c); },      // glissés
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 6 + 40 * u; p[I.Ge1] = -50 * u; p[I.Ha2] = -6 + 40 * d; p[I.Ge2] = -50 * d; },      // marche sur place
                (f, s, c, p) => { double d = (1 - c) / 2; p[I.Ha1] = 6 + 34 * d; p[I.Ha2] = -6 - 34 * d; p[I.Ge1] = p[I.Ge2] = -4; p[I.Air] = 8 * Math.Abs(s); },      // écarts : les pieds s'ouvrent et se referment en sautant
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 8 + 104 * u; p[I.Ge1] = -8; p[I.Ha2] = -8 + 104 * d; p[I.Ge2] = -8; p[I.Air] = 5 * Math.Abs(s); p[I.Torse] = -10 * Math.Abs(s); },      // grands battements : la jambe monte plus haut que la taille
                (f, s, c, p) => { double w = Math.Sin(2 * f), u = Math.Max(0, w), d = Math.Max(0, -w); p[I.Ha1] = 6 + 18 * u; p[I.Ge1] = -30 * u; p[I.Ha2] = -6 + 18 * d; p[I.Ge2] = -30 * d; },      // piétinements : deux petits pas par temps
                (f, s, c, p) => { p[I.Ha1] = 60; p[I.Ge1] = -90; p[I.Ha2] = -6; p[I.Ge2] = -10 * (1 + s); p[I.Air] = 10 * Math.Max(0, Math.Sin(2 * f)); },      // sur un pied : il sautille, l'autre genou levé
                (f, s, c, p) => { p[I.X] = 16 * s; p[I.Ha1] = 6 + 30 * Math.Max(0, s); p[I.Ge1] = -10; p[I.Ha2] = -6 - 30 * Math.Max(0, -s); p[I.Ge2] = -10; p[I.Torse] = 10; },      // pas de patineur : il glisse d'un côté, puis de l'autre
                (f, s, c, p) => { double w = Math.Sin(3 * f), u = Math.Max(0, w), d = Math.Max(0, -w); p[I.X] = 13 * s; p[I.Ha1] = 8 + 22 * u; p[I.Ge1] = -6 - 30 * u; p[I.Ha2] = -8 + 22 * d; p[I.Ge2] = -6 - 30 * d; },      // cha-cha : trois petits pas d'un côté, trois de l'autre
                (f, s, c, p) => { p[I.X] = 8 * c; p[I.Ha1] = 26 * s; p[I.Ha2] = -26 * s; p[I.Ge1] = -16 - 20 * Math.Max(0, c); p[I.Ge2] = -16 - 20 * Math.Max(0, -c); p[I.Air] = 5 * Math.Abs(s); },      // pas de bourrée : les pieds se croisent, vite et bas
                (f, s, c, p) => { double d = (1 - c) / 2; p[I.Ha1] = 10 + 54 * d; p[I.Ge1] = -6 - 84 * d; p[I.Ha2] = -10 - 12 * d; p[I.Ge2] = -6 - 70 * d; p[I.Torse] = -3; },      // grands pliés : il descend bien droit
                (f, s, c, p) => { p[I.Ha1] = 34 * c; p[I.Ha2] = -34 * c; p[I.Ge1] = p[I.Ge2] = -4; p[I.Air] = 14 * Math.Abs(s); },      // ciseaux : les jambes changent de place à chaque saut
                (f, s, c, p) => { double w = Math.Sin(2 * f), u = Math.Max(0, w), d = Math.Max(0, -w); bool un = s >= 0; p[un ? I.Ha1 : I.Ha2] = 36 * u - 22 * d; p[un ? I.Ge1 : I.Ge2] = -58 * d; p[un ? I.Ha2 : I.Ha1] = -4; p[un ? I.Ge2 : I.Ge1] = -8 * Math.Abs(w); },      // talon-pointe : devant, derrière, puis l'autre pied
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Air] = 36 * u; p[I.Ha1] = 10 + 40 * d + 30 * u; p[I.Ha2] = 2 + 40 * d + 30 * u; p[I.Ge1] = p[I.Ge2] = -12 - 72 * d - 40 * u; p[I.Torse] = 12; },      // kangourou : de grands bonds à pieds joints
                (f, s, c, p) => { p[I.X] = 12 * s; p[I.Ha1] = 58 + 16 * c; p[I.Ge1] = -92 - 14 * c; p[I.Ha2] = 2 - 16 * c; p[I.Ge2] = -76 + 14 * c; p[I.Torse] = 12; },      // pas du crabe : accroupi, il glisse d'un côté à l'autre
                (f, s, c, p) => { double k = Math.Max(0, s), b = Math.Max(0, Math.Sin(2 * f + 2.2)) * Math.Max(0, -s); p[I.Ha1] = 4 + 52 * k - 20 * b; p[I.Ge1] = -6 - 24 * b; p[I.Ha2] = -6 + 22 * b; p[I.Ge2] = -8 - 30 * b; p[I.Air] = 5 * b; p[I.Torse] = -6 * k; },      // kick-ball-change : un coup de pied, puis deux appuis rapides
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 4 - 8 * u; p[I.Ge1] = -6 - 116 * u; p[I.Ha2] = -4 - 8 * d; p[I.Ge2] = -6 - 116 * d; p[I.Air] = 6 * Math.Abs(s); p[I.Torse] = 5; },      // talons aux fesses
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.X] = 12 * s; p[I.Ha1] = 16 + 14 * d; p[I.Ge1] = -10 - 34 * d; p[I.Ha2] = -16 + 18 * u; p[I.Ge2] = -10 - 34 * u; p[I.Torse] = -7 * s; },      // pas balancés : le poids passe d'une jambe à l'autre
                (f, s, c, p) => { double u = Math.Max(0, s); p[I.Ha1] = 6 + 46 * u; p[I.Ge1] = -6 - 10 * u; p[I.Ha2] = -6 - 40 * u; p[I.Ge2] = -6 - 8 * u; p[I.Air] = 30 * u; p[I.Torse] = 3 - 4 * u; },      // sauts en grand écart : en l'air, une jambe devant, l'autre derrière
                (f, s, c, p) => { p[I.X] = 8 * s; p[I.Ha1] = 16 + 8 * c; p[I.Ge1] = -26 + 6 * s; p[I.Ha2] = 8 - 8 * c; p[I.Ge2] = -26 - 6 * s; p[I.Torse] = -7 * c; p[I.Tete] = 5 * c; },      // ronds de hanches : genoux pliés, le bassin tourne
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = -10 * c + 8 * u; p[I.Ge1] = -36 * u; p[I.Ha2] = 10 * c + 8 * d; p[I.Ge2] = -36 * d; p[I.Torse] = 4; p[I.Tete] = -3; },      // moonwalk : un pied glisse en arrière, l'autre lève le talon, puis ils échangent
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.Ha1] = 6 + 44 * u - 6 * d; p[I.Ge1] = -8 - 56 * d; p[I.Ha2] = -6 + 44 * d - 6 * u; p[I.Ge2] = -8 - 56 * u; p[I.Air] = 9 * Math.Abs(Math.Sin(2 * f)); p[I.Torse] = -3; },      // gigue : un pied pointe devant, l'autre talon remonte derrière, en sautillant
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.X] = 12 * s; p[I.Ha1] = 8 + 36 * u - 14 * d; p[I.Ge1] = -12 - 6 * u; p[I.Ha2] = -8 - 26 * u + 10 * d; p[I.Ge2] = -14 - 20 * d; p[I.Torse] = -4 * s; p[I.Tete] = -8; },      // pas de tango : un long pas glissé devant, puis en arrière
                (f, s, c, p) => { double w = Math.Sin(2 * f), u = Math.Max(0, s), d = Math.Max(0, -s); p[I.X] = 5 * s; p[I.Ha1] = 6 + 24 * u; p[I.Ge1] = -8 - 18 * u; p[I.Ha2] = -6 - 22 * d; p[I.Ge2] = -8 - 14 * d; p[I.Torse] = 4 * w; p[I.Tete] = -3 * w; },      // salsa : un pas devant, un pas derrière, les hanches suivent
                (f, s, c, p) => { double w = Math.Sin(4 * f), u = Math.Max(0, w), d = Math.Max(0, -w), g = Math.Min(1, 3 * Math.Abs(s)); bool un = s >= 0; p[un ? I.Ha1 : I.Ha2] = -6 + g * (18 + 20 * u - 6 * d); p[un ? I.Ge1 : I.Ge2] = -16 - g * (2 + 22 * u); p[un ? I.Ha2 : I.Ha1] = -6; p[un ? I.Ge2 : I.Ge1] = -16; p[I.Air] = 2 * u * g; p[I.Torse] = 3; },      // claquettes : la pointe puis le talon frappent vite, un pied puis l'autre
                (f, s, c, p) => { double w = Math.Sin(8 * f); p[I.Ha1] = 30 + 16 * w; p[I.Ge1] = -40 - 26 * w; p[I.Ha2] = -4; p[I.Ge2] = -10; p[I.Torse] = -4; p[I.Tete] = 3 * w; },      // jambe en caoutchouc : debout sur une jambe, l'autre genou tremble
                (f, s, c, p) => { double u = Math.Max(0, s), d = Math.Max(0, -s); p[I.X] = 10 * s; p[I.Ha1] = 6 + 50 * u * u - 8 * d; p[I.Ge1] = -8 - 10 * u; p[I.Ha2] = -6 + 8 * u - 10 * d; p[I.Ge2] = -10 - 30 * d; p[I.Air] = 6 * u * u; p[I.Torse] = -4 * u; },      // sirtaki : des pas croisés de côté, puis un petit coup de pied
            };
            for (int i = 0; i < bras.Length; i++)
                for (int j = 0; j < jambes.Length; j++)
                {
                    var b = bras[i];
                    var g = jambes[j];
                    Anim a = Ajouter("Danses", nomsBras[i] + " + " + nomsJambes[j], tempos[j], 6, t =>
                    {
                        double f = 2 * Math.PI * t, s = Math.Sin(f), c = Math.Cos(f);
                        var p = new double[I.N];
                        g(f, s, c, p);
                        b(f, s, c, p);
                        return p;
                    });
                    a.Objet = nomsBras[i] == "Cœur avec les mains" ? "coeur" : nomsBras[i] == "Accordéon" ? "zigzag" : nomsBras[i] == "Éventail" ? "eventail" : nomsBras[i] == "Bolas" ? "bolas" : nomsBras[i] == "Chevalier" ? "epee" : nomsBras[i] == "Épouvantail" ? "chapeau" : (i + j) % 5 == 0 ? "note" : null;
                    if (i == 1 && j == 1) Danse = a;
                }
        }

        // ------------------------------------------------------------ gestes (haut du corps)

        static void Gestes()
        {
            const string F = "Gestes";
            Salut = Osc(F, "Salut", "0 -5 150 30 -8 12", "0 -5 150 80 -8 12", 0.5, 4);
            Autre(Salut);
            Autre(Osc(F, "Grand salut", "-4 -8 175 -20 -10 12", "-4 -8 150 40 -10 12", 0.6, 4));
            Autre(Osc(F, "Salut timide", "4 10 70 110 -5 10", "4 10 70 140 -5 10", 0.4, 4));
            Osc(F, "Coucou à deux mains", "0 -6 150 30 160 -30", "0 -6 150 75 160 -75", 0.5, 4);
            Autre(Osc(F, "Pointe devant", "4 0 90 0 -10 12", "6 0 93 4 -10 12", 0.8, 2));
            Autre(Osc(F, "Pointe en haut", "-6 -20 165 0 -10 12", "-6 -22 169 3 -10 12", 0.8, 2));
            Autre(Osc(F, "Pointe derrière", "-4 0 -95 0 10 12", "-4 0 -91 -4 10 12", 0.8, 2));
            Autre(Osc(F, "Poing levé", "0 -8 178 0 -10 15", "0 -8 168 22 -10 15", 0.4, 3));
            Osc(F, "Applaudit", "2 0 45 75 78 45", "2 0 60 62 62 58", 0.3, 6);
            Osc(F, "Se frotte les mains", "8 6 55 70 60 66", "8 6 60 66 55 70", 0.25, 6);
            Osc(F, "Bras croisés", "-2 0 35 115 45 105", "-2 2 36 116 44 104", 1.5, 2);
            Osc(F, "Mains sur les hanches", "-3 -3 -35 105 -45 112", "-3 -5 -36 107 -44 110", 1.5, 2);
            Autre(Osc(F, "Regarde au loin", "6 -6 110 125 -12 14", "8 -6 112 123 -12 14", 1.2, 2));
            Autre(Osc(F, "Facepalm", "8 22 80 135 -8 12", "8 26 80 137 -8 12", 1.2, 2));
            Osc(F, "Hausse les épaules", "0 -6 35 80 25 85", "0 4 15 30 5 35", 0.5, 3);
            Autre(Osc(F, "Viens ici", "2 0 85 20 -8 12", "2 0 85 120 -8 12", 0.5, 3));
            Autre(Osc(F, "Stop", "-3 0 88 8 -8 12", "-3 0 91 5 -8 12", 1.0, 2));
            Autre(Osc(F, "Salut militaire", "0 -2 95 135 -4 4", "0 -2 96 136 -4 4", 1.5, 1));
            Autre(Osc(F, "Envoie un bisou", "4 5 70 140 -8 12", "0 -5 95 10 -8 12", 0.9, 2, "coeur"));
            Autre(Osc(F, "Dab", "20 30 130 -5 120 150", "22 32 132 -5 122 150", 1.0, 2));
            Autre(Osc(F, "Coup de chapeau", "6 10 120 120 -8 12", "0 0 130 60 -8 12", 0.7, 2));
            Autre(Osc(F, "Fait non du doigt", "0 0 80 95 -8 12", "0 0 80 75 -8 12", 0.3, 5));
            Osc(F, "Montre ses muscles", "-4 -5 95 100 -95 -100", "-4 -5 100 115 -100 -115", 0.6, 3);
            Autre(Osc(F, "Se gratte la tête", "4 8 150 105 -8 12", "4 8 150 125 -8 12", 0.25, 6));
            Autre(Osc(F, "Réfléchit", "6 10 55 125 20 95", "6 14 55 127 20 95", 1.5, 2, "question"));
            Autre(Osc(F, "Bâille", "-8 -15 100 130 -8 12", "-10 -20 100 132 -8 12", 1.4, 1));
            Osc(F, "S'étire", "-10 -15 170 15 -170 -15", "-14 -20 178 5 -178 -5", 1.2, 2);
            Autre(Osc(F, "Regarde sa montre", "6 20 60 85 -8 12", "6 22 60 87 -8 12", 1.3, 1));
            Autre(Osc(F, "Téléphone", "0 -5 110 140 -8 12", "0 -3 110 142 -8 12", 1.5, 2, "telephone"));
            Autre(Osc(F, "Yes !", "0 -5 40 130 -8 12", "-4 -8 60 150 -8 12", 0.35, 3));
            Osc(F, "Hoche la tête", "0 14 10 12 -10 12", "0 -8 10 12 -10 12", 0.4, 4);
            Osc(F, "Mains dans le dos", "-3 -3 -30 -60 -35 -55", "-3 -6 -31 -60 -36 -55", 1.6, 2);
            Autre(Osc(F, "Boit", "0 0 60 120 -8 12", "-10 -25 75 135 -8 12", 1.2, 2));
            Autre(Osc(F, "Lit", "8 22 45 95 50 90", "8 24 46 96 51 89", 1.6, 3, "livre"));
            Autre(Osc(F, "Idée !", "0 -10 165 0 -8 12", "0 -12 168 2 -8 12", 0.7, 2, "exclam"));
        }

        // ------------------------------------------------------------ combat

        static Anim Coup(string nom, string arme, string frappe, string objet = null)
        {
            return Cles("Combat", nom, "0:" + G + ";130:" + arme + ";220:" + frappe + ";300:" + frappe + ";520:" + G, objet);
        }

        static void Combat()
        {
            const string F = "Combat";
            const string armePoing = "4 0 -15 120 55 110 10 -18 -16 -12";
            const string armePied = "-6 0 60 95 45 105 75 -115 -8 -12";
            Poing = Coup("Coup de poing", armePoing, "16 0 90 0 50 115 24 -22 -22 -6 0 0 8");
            Autre(Poing);
            PoingHaut = Coup("Coup de poing haut", armePoing, "8 -8 122 0 50 115 22 -18 -20 -6 0 0 6");
            Autre(PoingHaut);
            Autre(Coup("Coup de poing bas", armePoing, "26 6 62 0 50 115 30 -32 -22 -10 0 0 8"));
            Autre(Coup("Crochet", "0 0 -40 60 55 110 10 -18 -16 -12", "14 0 85 65 50 115 22 -20 -20 -6 0 0 6"));
            Autre(Coup("Uppercut", "22 5 10 95 55 110 30 -45 -10 -30", "-6 -12 140 45 50 115 14 -8 -14 -4 6 0 4"));
            Autre(Coup("Coup de coude", armePoing, "12 0 80 150 50 115 20 -20 -18 -6 0 0 8"));
            Coup("Double poing", "-4 0 -20 115 -25 118 10 -18 -16 -12", "20 0 92 0 88 4 26 -24 -24 -6 0 0 10");
            PiedMoyen = Coup("Coup de pied", armePied, "-16 0 55 100 30 110 92 -4 -8 -10");
            Autre(PiedMoyen, " (autre jambe)");
            Autre(Coup("Coup de pied haut", armePied, "-30 -5 40 100 20 110 132 -4 -10 -8"), " (autre jambe)");
            PiedBas = Coup("Coup de pied bas", armePied, "-4 0 60 95 45 105 52 -2 -8 -12");
            Autre(PiedBas, " (autre jambe)");
            Autre(Coup("Coup de genou", armePied, "10 0 80 95 70 100 95 -125 -6 -6 2"), " (autre jambe)");
            Autre(Coup("Coup de pied arrière", "25 0 60 95 50 100 40 -110 -6 -12", "48 -10 70 80 60 90 -78 -2 -4 -14"), " (autre jambe)");
            Coup("Balayage", Cr, "20 0 20 20 -60 -10 85 -6 70 -125");
            Cles(F, "Coup de pied sauté", "0:" + G + ";130:" + Cr + ";280:-25 -5 40 100 20 110 120 -4 20 -90 38;420:-10 0 60 95 45 105 60 -60 10 -50 20;560:" + Cr + ";720:" + G);
            Osc(F, "Garde haute", "6 0 110 80 100 85 14 -15 -14 -10", "8 2 112 78 102 83 14 -18 -14 -12", 0.6, 3);
            Osc(F, "Garde basse", "20 10 50 60 40 70 25 -40 -10 -35", "22 12 52 58 42 68 27 -44 -8 -38", 0.6, 3);
            Osc(F, "Sautille en garde", "8 0 70 100 55 110 14 -15 -14 -10", "8 0 72 98 57 108 14 -22 -14 -18 6", 0.3, 8);
            Cles(F, "Esquive arrière", "0:" + G + ";140:-28 -10 20 60 10 70 20 -8 -14 -30 0 0 -8;320:-28 -10 20 60 10 70 20 -8 -14 -30 0 0 -8;520:" + G);
            Cles(F, "Esquive basse", "0:" + G + ";140:30 10 80 110 70 115 70 -118 55 -108;340:30 10 80 110 70 115 70 -118 55 -108;540:" + G);

            // enchaînements : les coups ci-dessus mis bout à bout
            double[] g = L(G), jab = L("16 0 90 0 50 115 24 -22 -22 -6 0 0 8"), croise = Echange(jab), haut = L("8 -8 122 0 50 115 22 -18 -20 -6 0 0 6"),
                pied = L("-16 0 55 100 30 110 92 -4 -8 -10"), piedHaut = L("-30 -5 40 100 20 110 132 -4 -10 -8"), upper = L("-6 -12 140 45 50 115 14 -8 -14 -4 6 0 4");
            ClesP(F, "Enchaînement de 2 coups", new[] { 0, 0.15, 0.3, 0.45, 0.6, 0.85 }, new[] { g, jab, g, croise, croise, g });
            ClesP(F, "Enchaînement de 3 coups", new[] { 0, 0.15, 0.3, 0.45, 0.6, 0.8, 0.95, 1.2 }, new[] { g, jab, g, croise, g, pied, pied, g });
            ClesP(F, "Enchaînement de 5 coups", new[] { 0, 0.14, 0.28, 0.42, 0.56, 0.72, 0.88, 1.04, 1.2, 1.4, 1.55, 1.85 },
                new[] { g, jab, g, croise, g, haut, g, upper, g, piedHaut, piedHaut, g });
            ClesP(F, "Rafale de coups de poing", new[] { 0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 1.0 }, new[] { g, jab, croise, jab, croise, jab, croise, jab, croise, g });

            // épée
            const string gardeEpee = "6 0 40 80 -20 60 14 -15 -14 -10";
            Fixe(F, "Garde à l'épée", gardeEpee, 2, "epee");
            Cles(F, "Épée : taille haute", "0:" + gardeEpee + ";160:-8 -5 160 20 -30 50 10 -12 -16 -8;260:22 5 35 5 -40 40 26 -24 -22 -6 0 0 8;360:22 5 35 5 -40 40 26 -24 -22 -6 0 0 8;600:" + gardeEpee, "epee");
            Cles(F, "Épée : taille montante", "0:" + gardeEpee + ";160:18 5 -30 10 -30 50 20 -25 -16 -10;260:-6 -8 150 10 -40 40 16 -10 -18 -4 0 0 6;360:-6 -8 150 10 -40 40 16 -10 -18 -4 0 0 6;600:" + gardeEpee, "epee");
            Cles(F, "Épée : estoc", "0:" + gardeEpee + ";150:4 0 10 100 -30 50 10 -15 -16 -10;240:14 0 92 0 -50 30 34 -30 -28 -4 0 0 14;340:14 0 92 0 -50 30 34 -30 -28 -4 0 0 14;580:" + gardeEpee, "epee");
            Ajouter(F, "Épée : moulinet", 0.6, 4, t => { double[] p = L(gardeEpee); p[I.Ep1] = 40 + 360 * t; p[I.Co1] = 10; return p; }).Objet = "epee";
            Osc(F, "Épée : parade", "0 0 70 110 -20 60 14 -15 -14 -10", "-4 0 76 112 -22 60 12 -18 -16 -12", 0.5, 3, "epee");
            Cles(F, "Épée : double taille", "0:" + gardeEpee + ";140:-8 -5 160 20 -30 50 10 -12 -16 -8;230:22 5 35 5 -40 40 26 -24 -22 -6 0 0 8;360:18 5 -30 10 -30 50 20 -25 -16 -10;450:-6 -8 150 10 -40 40 16 -10 -18 -4 0 0 6;560:-6 -8 150 10 -40 40 16 -10 -18 -4;800:" + gardeEpee, "epee");

            // bâton et pouvoirs
            Ajouter(F, "Bâton : tourbillon", 0.7, 5, t => L("-4 -8 150 30 170 -10 16 -12 -16 -8")).Objet = "baton";
            Cles(F, "Bâton : frappe au sol", "0:" + G + ";200:-10 -10 165 10 170 5 14 -10 -16 -6;330:40 15 40 5 45 0 60 -95 30 -70;480:40 15 40 5 45 0 60 -95 30 -70;760:" + G, "baton2");
            Cles(F, "Boule d'énergie", "0:" + G + ";450:-12 0 -35 70 -25 80 20 -30 -18 -25;900:-14 0 -38 72 -28 82 22 -34 -18 -28;1020:18 0 92 2 86 6 28 -26 -26 -6 0 0 10;1500:18 0 92 2 86 6 28 -26 -26 -6 0 0 10;1800:" + G, "boule");
            Cles(F, "Onde de choc", "0:" + S + ";160:" + Cr + ";400:-10 -10 170 10 160 20 30 -60 10 -50 60;600:40 20 30 0 80 60 80 -120 60 -110;1100:40 20 30 0 80 60 80 -120 60 -110;1400:" + S, "onde");
            Osc(F, "Concentre son énergie", "0 -10 -20 100 -30 105 16 -22 -16 -22", "-3 -14 -24 104 -34 108 18 -26 -18 -26", 0.2, 14, "aura");
            Osc(F, "Provocation", "4 0 85 30 55 110 14 -15 -14 -10", "4 0 85 120 55 110 14 -15 -14 -10", 0.45, 4);
            Cles(F, "Salut martial", "0:" + S + ";300:45 15 60 80 55 85 6 0 -6 0;900:45 15 60 80 55 85 6 0 -6 0;1200:" + S);
        }

        // ------------------------------------------------------------ acrobaties

        static void Acrobaties()
        {
            const string F = "Acrobaties";
            const string haut = "-4 -10 172 5 -172 -5 5 0 -5 0";
            Cles(F, "Saut", "0:" + S + ";160:" + Cr + ";300:" + haut + " 30;430:" + haut + " 48;560:8 0 60 30 50 30 30 -50 20 -45 22;700:" + Cr + ";900:" + S);
            Cles(F, "Grand saut", "0:" + S + ";200:" + Cr + ";380:" + haut + " 60;560:" + haut + " 95;740:8 0 60 30 50 30 30 -50 20 -45 50;900:" + Cr + ";1150:" + S);
            Cles(F, "Saut groupé", "0:" + S + ";160:" + Cr + ";300:" + haut + " 30;440:" + Boule + " 58;580:8 0 60 30 50 30 30 -50 20 -45 24;700:" + Cr + ";900:" + S);
            Cles(F, "Saut en étoile", "0:" + S + ";160:" + Cr + ";300:" + haut + " 28;440:0 -5 150 0 -150 0 45 0 -45 0 52;580:8 0 60 30 50 30 30 -50 20 -45 22;700:" + Cr + ";900:" + S);
            Cles(F, "Saut carpé", "0:" + S + ";160:" + Cr + ";300:" + haut + " 30;440:60 10 80 0 78 0 95 0 90 0 55;580:8 0 60 30 50 30 30 -50 20 -45 22;700:" + Cr + ";900:" + S);
            Cles(F, "Salto avant", "0:" + S + ";140:" + Cr + ";260:-5 -10 160 10 -170 -10 8 -5 -4 -5 30 20;400:" + Boule + " 78 150;540:" + Boule + " 72 285;660:5 0 80 20 70 25 40 -40 25 -35 22 350;760:" + Cr + " 0 360;950:" + S + " 0 360", null, 60);
            Cles(F, "Salto arrière", "0:" + S + ";140:" + Cr + ";260:-15 -20 170 0 -175 0 8 -5 -4 -5 30 -25;400:" + Boule + " 78 -150;540:" + Boule + " 72 -285;660:5 0 80 20 70 25 40 -40 25 -35 22 -350;760:" + Cr + " 0 -360;950:" + S + " 0 -360", null, -50);
            Cles(F, "Double salto avant", "0:" + S + ";160:" + Cr + ";300:-5 -10 160 10 -170 -10 8 -5 -4 -5 45 20;460:" + Boule + " 115 200;620:" + Boule + " 125 400;780:" + Boule + " 95 600;900:5 0 80 20 70 25 40 -40 25 -35 30 705;1000:" + Cr + " 0 720;1200:" + S + " 0 720", null, 70);
            Cles(F, "Double salto arrière", "0:" + S + ";160:" + Cr + ";300:-15 -20 170 0 -175 0 8 -5 -4 -5 45 -25;460:" + Boule + " 115 -200;620:" + Boule + " 125 -400;780:" + Boule + " 95 -600;900:5 0 80 20 70 25 40 -40 25 -35 30 -705;1000:" + Cr + " 0 -720;1200:" + S + " 0 -720", null, -60);
            const string etoile = "0 0 170 0 190 0 35 0 -35 0";
            Cles(F, "Roue", "0:-4 -8 170 0 190 0 20 0 -20 0;250:" + etoile + " 0 90;500:" + etoile + " 0 180;750:" + etoile + " 0 270;1000:-4 -8 170 0 190 0 20 0 -20 0 0 360;1200:" + S + " 0 360", null, 110);
            Cles(F, "Roue arrière", "0:-4 -8 170 0 190 0 20 0 -20 0;250:" + etoile + " 0 -90;500:" + etoile + " 0 -180;750:" + etoile + " 0 -270;1000:-4 -8 170 0 190 0 20 0 -20 0 0 -360;1200:" + S + " 0 -360", null, -110);
            const string poirier = "0 0 180 0 178 0 4 0 -4 0 0 180";
            Cles(F, "Poirier", "0:" + S + ";300:80 10 150 0 145 0 30 -40 -30 0 0 40;600:" + poirier + ";1200:0 5 180 0 178 0 14 -10 -14 -10 0 176;1800:" + poirier + ";2100:80 10 150 0 145 0 30 -40 -30 0 0 40;2400:" + S);
            Anim mains = Ajouter(F, "Marche sur les mains", 0.8, 6, t =>
            {
                double s = Math.Sin(2 * Math.PI * t);
                double[] p = L(poirier);
                p[I.Ep1] = 180 + 18 * s; p[I.Ep2] = 180 - 18 * s; p[I.Ha1] = 10 + 14 * s; p[I.Ha2] = -10 - 14 * s; p[I.Ge1] = -12; p[I.Ge2] = -12;
                return p;
            });
            mains.Vitesse = 40;
            Cles(F, "Équilibre sur une main", "0:" + S + ";300:80 10 150 0 145 0 30 -40 -30 0 0 40;600:" + poirier + ";900:0 0 180 0 100 20 20 -30 -25 0 0 180;1900:0 0 180 0 104 22 24 -34 -28 0 0 178;2200:" + poirier + ";2500:80 10 150 0 145 0 30 -40 -30 0 0 40;2800:" + S);
            Cles(F, "Roulade avant", "0:" + S + ";150:" + Cr + ";300:60 40 60 80 55 85 100 -130 95 -125 0 90;450:" + Boule + " 0 180;600:" + Boule + " 0 270;750:" + Cr + " 0 360;950:" + S + " 0 360", null, 110);
            Cles(F, "Roulade arrière", "0:" + S + ";150:" + Cr + ";300:" + Boule + " 0 -90;450:" + Boule + " 0 -180;600:" + Boule + " 0 -270;750:" + Cr + " 0 -360;950:" + S + " 0 -360", null, -110);
            Cles(F, "Saut de mains", "0:" + S + ";150:10 0 170 0 172 0 30 -30 -20 -10;300:0 0 180 0 178 0 30 0 -30 0 0 120;450:" + poirier + ";600:-20 -10 180 0 178 0 20 -10 -10 -10 30 270;750:" + Cr + " 0 360;950:" + S + " 0 360", null, 100);
            Cles(F, "Flip-flap", "0:" + S + ";150:-10 -10 170 0 -170 0 30 -50 20 -45;300:-20 -20 180 0 178 0 20 -10 -10 -10 30 -90;450:0 0 180 0 178 0 4 0 -4 0 0 -180;600:30 10 180 0 178 0 60 0 55 0 25 -270;750:" + Cr + " 0 -360;900:" + S + " 0 -360", null, -90);
            Cles(F, "Kip-up", "0:" + S + ";300:-10 0 -30 -8 -40 -8 120 -60 112 -52;600:" + Dos + ";900:" + Dos + ";1100:0 0 20 10 25 5 100 0 96 0 0 -100;1250:-10 0 -40 20 -50 20 60 -40 50 -35 40 -30;1380:" + Cr + " 10;1480:" + Cr + ";1700:" + S);
            Cles(F, "Grand écart", "0:" + S + ";500:0 0 170 0 -170 0 90 0 -90 0;1700:0 -4 175 0 -175 0 90 0 -90 0;2200:" + S);
            Osc(F, "Toupie sur la tête", "0 0 120 40 -120 -40 40 -20 -40 -20 0 180", "0 0 120 40 -120 -40 -40 -20 40 -20 0 180", 0.4, 8);
            Fixe(F, "Freeze de breakdance", "0 0 160 60 30 100 100 -60 60 -120 0 150", 2);
            Cles(F, "Saut en longueur", "0:" + S + ";160:" + Cr + ";300:10 -5 150 10 -120 -10 60 -40 -30 -20 35;480:30 0 100 10 90 10 95 -20 85 -15 42;640:30 5 60 20 50 20 80 -70 70 -65 12;760:" + Cr + ";960:" + S, null, 220);
            Cles(F, "Plongeon roulé", "0:" + S + ";150:" + Cr + ";300:0 -10 170 0 175 0 -10 0 -16 0 40 70;450:60 40 60 80 55 85 100 -130 95 -125 10 180;600:" + Boule + " 0 270;750:" + Cr + " 0 360;950:" + S + " 0 360", null, 170);
        }

        // ------------------------------------------------------------ sport

        static void Sport()
        {
            const string F = "Sport";
            Osc(F, "Pompes", Planche, "0 -10 25 135 27 135 0 0 2 0 0 80", 1.0, 6);
            Osc(F, "Abdos", "0 0 150 100 150 100 75 -120 70 -115 0 -75", "15 0 100 140 100 140 120 -60 115 -55", 1.4, 5);
            Osc(F, "Squats", "0 0 80 10 80 10 6 0 -6 0", "30 -15 85 5 85 5 75 -120 65 -112", 1.2, 5);
            Autre(Osc(F, "Fentes", S, "5 0 -35 105 -45 112 70 -85 -40 -75", 1.3, 4), " (autre jambe)");
            Osc(F, "Jumping jacks", "0 0 10 5 -10 5 4 0 -4 0", "0 0 170 0 -170 0 25 0 -25 0 10", 0.6, 8);
            Osc(F, "Touche ses pieds", "-5 -10 175 0 -175 0 4 0 -4 0", "95 15 20 0 15 0 4 0 -4 0", 1.8, 3);
            Fixe(F, "Planche", Planche, 3);
            Fixe(F, "Yoga : l'arbre", "0 0 175 8 -175 -8 0 0 55 -135", 3);
            Fixe(F, "Yoga : le guerrier", "0 0 90 0 -90 0 55 -75 -45 0", 3);
            Fixe(F, "Yoga : chien tête en bas", "0 15 180 0 178 0 90 0 86 0 0 120", 3);
            Fixe(F, "Yoga : le cobra", "-50 -10 75 0 78 0 -15 0 -12 0 0 75", 3);
            Fixe(F, "Yoga : la chandelle", "0 30 -150 20 -155 20 0 0 4 0 0 -170", 3);
            Osc(F, "Haltères", "0 0 10 10 8 10 8 0 -8 0", "0 0 20 140 18 140 8 0 -8 0", 1.0, 6, "haltere");
            Osc(F, "Développé au-dessus de la tête", "0 0 60 130 62 130 10 -10 -10 -10", "0 -8 178 0 180 0 8 0 -8 0", 1.1, 5, "haltere");
            Osc(F, "Corde à sauter", "0 0 20 60 -20 -60 6 -5 -6 -5", "0 0 22 62 -22 -62 8 -22 -8 -22 12", 0.4, 12, "corde");
            Cles(F, "Burpee", "0:" + S + ";200:" + Cr + ";400:" + Planche + ";600:0 -10 25 135 27 135 0 0 2 0 0 80;800:" + Planche + ";1000:" + Cr + ";1150:-4 -10 172 5 -172 -5 5 0 -5 0 30;1320:" + Cr + ";1500:" + S);
            Cles(F, "Tir au but", "0:" + S + ";250:-8 0 60 20 -60 10 -50 -80 8 -10;380:-18 0 -40 20 80 10 82 -4 -6 -12 0 0 6;520:-18 0 -40 20 80 10 82 -4 -6 -12 0 0 6;800:" + S, "ballonpied");
            Osc(F, "Dribble", "14 12 30 40 -20 60 16 -22 -12 -20", "16 14 20 10 -20 60 18 -26 -12 -24", 0.4, 10, "ballonmain");
            Cles(F, "Tir au panier", "0:14 12 30 40 -20 60 16 -22 -12 -20;250:20 5 60 110 55 115 50 -90 40 -85;450:-6 -15 165 10 150 30 6 0 -6 0 35;600:-6 -15 170 -30 150 30 6 0 -6 0 30;800:" + Cr + ";1000:" + S, "ballontir");
            Cles(F, "Swing de golf", "0:20 15 35 5 40 0 14 -15 -14 -15;400:15 5 -120 -30 -110 -40 16 -18 -12 -14;560:22 15 35 5 40 0 16 -16 -14 -14;720:-8 -10 150 30 145 35 10 -8 -18 -20;1100:-8 -12 152 32 147 37 10 -8 -18 -20;1400:" + S, "club");
            Cles(F, "Service de tennis", "0:" + S + ";300:-6 -15 -60 80 165 5 10 -12 -10 -12;500:-10 -20 150 60 120 20 12 -20 -10 -20 8;600:25 5 60 0 -30 40 26 -26 -20 -8 0 0 8;800:25 5 30 5 -30 40 26 -26 -20 -8;1100:" + S, "raquette");
            Cles(F, "Lancer", "0:" + S + ";250:-12 -5 -120 60 70 20 -20 -10 20 -15;400:20 5 100 5 -40 30 28 -26 -24 -6 0 0 10;550:25 8 50 5 -40 30 28 -26 -24 -6 0 0 10;850:" + S, "ballontir");
            Cles(F, "Bowling", "0:" + S + ";300:15 5 -70 5 40 30 30 -30 -30 -10;500:35 10 50 0 -50 20 60 -85 -50 -30 0 0 10;750:35 10 110 0 -50 20 60 -85 -50 -30 0 0 10;1100:" + S, "ballonroule");
            Ajouter(F, "Nage", 1.0, 5, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("0 -15 0 10 0 10 0 0 0 0 26 80");
                p[I.Ep1] = 360 * t + 80; p[I.Ep2] = 360 * t + 260; p[I.Ha1] = 12 * Math.Sin(3 * f); p[I.Ha2] = -12 * Math.Sin(3 * f);
                p[I.Air] = 26 + 3 * Math.Sin(f);
                return p;
            });
            Ajouter(F, "Pédale", 0.7, 6, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("-20 5 -30 -8 -40 -8 0 0 0 0");
                p[I.Ha1] = 105 + 28 * Math.Sin(f); p[I.Ge1] = -70 - 40 * Math.Cos(f); p[I.Ha2] = 105 - 28 * Math.Sin(f); p[I.Ge2] = -70 + 40 * Math.Cos(f);
                return p;
            });
            Ajouter(F, "Grimpe", 0.9, 5, t =>
            {
                double s = Math.Sin(2 * Math.PI * t);
                double[] p = L("4 -12 0 0 0 0 0 0 0 0");
                p[I.Ep1] = 150 + 25 * s; p[I.Co1] = 30 - 25 * s; p[I.Ep2] = 150 - 25 * s; p[I.Co2] = 30 + 25 * s;
                p[I.Ha1] = 45 - 40 * s; p[I.Ge1] = -70 + 55 * s; p[I.Ha2] = 45 + 40 * s; p[I.Ge2] = -70 - 55 * s;
                p[I.Air] = 14 + 3 * Math.Abs(s);
                return p;
            });
            Osc(F, "Skateboard", "18 0 40 10 -60 -10 40 -70 20 -60", "22 4 55 15 -45 -5 46 -80 24 -68", 0.9, 4, "planche");
            Osc(F, "Surf", "14 -5 80 5 -85 -5 50 -80 -10 -45", "20 0 70 10 -95 0 56 -90 -6 -52", 1.1, 4, "planche");
        }

        // ------------------------------------------------------------ vie quotidienne

        static void Quotidien()
        {
            const string F = "Quotidien";
            Osc(F, "S'assoit", "-10 0 -30 -8 -40 -8 120 -60 112 -52", "-12 4 -30 -8 -40 -8 120 -60 112 -52", 2, 3);
            Osc(F, "Assis jambes tendues", "-15 0 -35 -5 -45 -5 90 0 84 0", "-15 5 -35 -5 -45 -5 90 0 84 0", 2, 3);
            Osc(F, "Assis, balance les pieds", "-10 0 -30 -8 -40 -8 100 -20 96 -70", "-10 2 -30 -8 -40 -8 96 -70 100 -20", 0.8, 6);
            Osc(F, "Méditation", "0 0 60 60 55 65 100 -160 95 -155 12", "0 2 60 60 55 65 100 -160 95 -155 20", 2.4, 4, "aura");
            Fixe(F, "À genoux", "0 0 5 10 -5 10 5 -95 -5 -90", 2);
            Dort = Osc(F, "Dort", Dos, "3 12 25 5 28 -5 15 0 12 0 0 -75", 3, 4, "zzz");
            Osc(F, "Sieste sur le ventre", Ventre, "0 3 165 20 170 10 -15 0 -12 0 0 73", 3, 4, "zzz");
            Osc(F, "Allongé, bras sous la tête", "0 -10 -150 120 -145 125 15 0 60 -100 0 -75", "2 -8 -150 120 -145 125 15 0 64 -104 0 -75", 2.5, 3);
            Osc(F, "Tape au clavier", "5 15 55 45 60 40 90 0 84 0", "5 15 58 42 57 43 90 0 84 0", 0.2, 16, "laptop");
            Ajouter(F, "Dessine", 2.0, 3, t =>
            {
                double f = 2 * Math.PI * t;
                double[] p = L("4 -5 0 0 -10 12 8 0 -8 0");
                p[I.Ep1] = 95 + 28 * Math.Sin(f); p[I.Co1] = 25 + 25 * Math.Cos(2 * f);
                return p;
            }).Objet = "crayon";
            Cles(F, "Éternue", "0:" + S + ";500:-15 -25 60 100 -8 12 6 0 -6 0;650:35 40 70 120 -8 20 14 -18 -4 -14;900:30 30 70 120 -8 20 12 -14 -4 -10;1300:" + S, "exclam");
            Osc(F, "Frissonne", "10 10 40 115 50 105 12 -15 -2 -15", "12 12 44 112 46 108 14 -18 0 -18", 0.12, 16);
            Osc(F, "Rit", "-12 -20 -30 100 -40 108 6 0 -6 0", "8 5 -30 100 -40 108 8 -10 -4 -10", 0.25, 8);
            Osc(F, "Soupire", S, "10 20 5 5 -5 5 6 0 -6 0", 1.6, 2);
            Osc(F, "Tape du pied", "0 0 35 115 45 105 6 0 -6 0", "0 0 35 115 45 105 24 -4 -6 0", 0.35, 8);
            Osc(F, "Siffle", "-4 -10 -30 -40 -35 -45 6 0 -6 0", "-4 -4 -30 -40 -35 -45 6 0 -6 0", 0.6, 5, "note");
            Cles(F, "S'incline", "0:" + S + ";350:70 20 -10 5 -15 5 6 0 -6 0;900:70 20 -10 5 -15 5 6 0 -6 0;1300:" + S);
            Cles(F, "Ramasse quelque chose", "0:" + S + ";350:60 20 40 0 10 10 60 -100 40 -90;700:62 22 44 0 10 10 62 -104 40 -92;1100:" + S);
            Osc(F, "Reprend son souffle", "45 15 28 0 22 0 14 -12 -4 -12", "50 18 28 0 22 0 14 -14 -4 -14", 0.5, 6);
            Osc(F, "Se balance", "-6 0 10 12 -10 12 10 0 -2 0", "6 0 10 12 -10 12 2 0 -10 0", 1.2, 4);
            Osc(F, "Sur la pointe des pieds", S, "-2 -8 4 8 -4 8 3 0 -3 0 6", 0.9, 4);
            Osc(F, "Regarde ses pieds", "14 30 10 12 -10 12 6 0 -6 0", "16 34 10 12 -10 12 12 -4 -6 0", 1.2, 3);
            Osc(F, "Regarde le ciel", "-10 -30 -30 -50 -35 -45 6 0 -6 0", "-12 -34 -30 -50 -35 -45 6 0 -6 0", 1.6, 3);
            Cles(F, "Trébuche", "0:" + S + ";150:25 10 80 20 60 30 40 -60 -30 -10 0 0 6;300:45 15 110 10 100 20 60 -20 -50 -30 0 20 12;480:20 5 40 40 -60 20 30 -50 -10 -30 0 0 16;800:" + S);
            Cles(F, "Glisse et tombe", "0:" + S + ";150:-20 -10 120 20 -100 -20 70 -10 10 -30 6 -20;350:" + Dos + ";1200:" + Dos + ";1500:-10 0 -30 -8 -40 -8 120 -60 112 -52;1800:" + Cr + ";2100:" + S, "exclam");
            Osc(F, "Fait la planche contre un mur", "-14 -6 -30 -30 -35 -25 24 0 14 0", "-16 -4 -30 -30 -35 -25 24 0 14 0", 2, 3);
        }

        // ------------------------------------------------------------ émotions

        static void Emotions()
        {
            const string F = "Émotions";
            Osc(F, "Joie", "0 -10 170 10 -170 -10 6 -5 -6 -5", "0 -15 175 0 -175 0 15 -30 -15 -30 28", 0.45, 5, "note");
            Osc(F, "Victoire", "-6 -15 160 -10 -160 10 8 0 -8 0", "-8 -18 165 -5 -165 5 8 0 -8 0 4", 0.6, 3);
            Fixe(F, "Fier", "-10 -12 -35 105 -45 112 8 0 -8 0", 3);
            Osc(F, "Colère", "8 5 -15 30 -25 30 6 0 -6 0", "10 8 -10 40 -20 40 40 -70 -6 0", 0.3, 6, "exclam");
            Osc(F, "Rage", "-5 -15 150 60 -150 -60 8 -5 -8 -5", "-5 -15 160 30 -160 -30 8 -14 -8 -14 6", 0.2, 8, "exclam");
            Osc(F, "Peur", "25 20 80 130 85 125 30 -50 20 -45", "27 22 84 127 81 128 32 -54 22 -48", 0.1, 20);
            Cles(F, "Surprise", "0:" + S + ";120:-15 -15 120 40 -120 -40 20 -10 -20 -10 14 0 -10;400:-12 -12 110 50 -110 -50 16 -8 -16 -8 0 0 -10;800:" + S, "exclam");
            Osc(F, "Tristesse", "18 30 5 5 -5 5 6 -5 -6 -5", "20 34 5 5 -5 5 6 -6 -6 -6", 1.5, 2);
            Osc(F, "Pleure", "25 35 95 140 100 135 6 -5 -6 -5", "28 38 95 142 100 137 6 -8 -6 -8", 0.5, 6);
            Osc(F, "Désespoir", "25 30 10 5 0 5 5 -95 -5 -90", "28 34 10 5 0 5 5 -95 -5 -90", 1.4, 3);
            Osc(F, "Amour", "0 5 50 120 55 115 6 0 -6 0", "-3 0 50 122 55 117 6 0 -6 0 3", 0.8, 4, "coeur");
            Osc(F, "Confusion", "4 8 150 105 -30 100 6 0 -6 0", "4 -6 150 125 -30 100 6 0 -6 0", 0.9, 3, "question");
            Osc(F, "Timide", "5 15 -30 -50 -35 -45 6 0 20 -40", "5 18 -30 -50 -35 -45 6 0 8 -30", 0.6, 4);
            Fixe(F, "Boude", "-5 -15 35 115 45 105 6 0 -6 0", 3);
            Osc(F, "Impatient", "0 0 -35 105 -45 112 6 0 -6 0", "0 4 -35 105 -45 112 22 -4 -6 0", 0.3, 8);
            Osc(F, "Danse de la victoire", "-6 -10 150 60 -30 100 20 -20 -10 -10", "6 -10 -30 100 150 -60 -10 -10 20 -20 4", 0.5, 6, "note");
            Osc(F, "Ennui", "10 22 60 120 -10 12 10 -4 -8 0", "12 26 60 122 -10 12 10 -4 -8 0", 2.0, 2);
        }
    }
}
