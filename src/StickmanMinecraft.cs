// Vingt-huitième fournée : des créatures et des blocs de Minecraft. Les créatures sont dessinées par le programme, en gros
// pixels, de notre main (aucune texture d'entité du jeu) ; les blocs et les objets prennent les textures du jeu installé
// s'il y est, sinon des dessins de repli. Tout se passe dans un grand décor posé autour de lui, que les clics traversent.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MascotteStickman
{
    // une créature, en coordonnées du décor : X au milieu des pieds, le sol tout en bas du décor
    sealed class Bete
    {
        public string Sorte, Dit, Tenu;
        public double X, Vise = double.NaN, Vitesse = 40, Pas, Rouge, Mort = -1, Gonfle, Taille = 1, Haut, Vy, Alpha = 1, Pose, FinDit, Maison, Echange = -1;
        public int Face = 1, Teinte = 0xF2F2F2;
        public bool Tondu, Collier, Assis, Colere, Selle, Suit, Monte, Sautille, Erre, Fleur;
        public Action Arrive;
    }

    sealed class Grain { public string Sorte; public double X, Y, Vx, Vy, Age, Vie = 1, Taille = 1, Pesant, Butee = double.NaN; public int Teinte; }
    sealed class Cube { public string Tex; public int Repli; public double X, Y, Cote, Depuis; public int Fissure = -1; public Action<DrawingContext, Rect, Cube> Peint; }
    sealed class Butin { public string Item; public double X, Y, Vx, Vy, Age; public bool Pris; }

    static partial class Biblio
    {
        public static Anim MFrappe, MPioche, MCoupBas, MGarde, MBouclier, MTire, MTend, MAccroupi, MMange, MBoit, MMonte, MSautSur, MDescend, MPeur, MLevier,
            MRegarde, MPlante, MTape, MLeve, MCitrouille, MChevauche, MMangeBas, MCouche;

        static void Minecraft28()
        {
            MFrappe = Cles(null, "Coup d'épée", "0:" + G + ";150:-10 -5 160 30 55 110 14 -15 -14 -10;300:22 5 40 0 50 115 24 -22 -22 -6 0 0 8;500:" + G, "epeediamant");
            MFrappe.Bruits = new[] { "swish", "swish", "swish", "swish" }; MFrappe.BruitsA = new[] { 0.3, 1.3, 2.3, 3.3 };
            MPioche = Cles(null, "Coup de pioche", "0:" + G + ";180:-12 -6 165 25 55 110 14 -15 -14 -10;360:32 18 62 0 50 115 30 -40 -22 -6 0 0 6;540:" + G, "piochemain");
            MPioche.Bruits = Enumerable.Repeat("coup", 8).ToArray(); MPioche.BruitsA = Enumerable.Range(0, 8).Select(i => i + 0.66).ToArray();
            MCoupBas = Cles(null, "Coup d'épée vers le bas", "0:" + G + ";150:-20 -10 170 20 55 110 20 -30 -14 -10;320:40 30 70 10 50 115 50 -80 -10 -20 0 0 10;520:" + G, "epeediamant");
            MCoupBas.Bruits = new[] { "swish", "swish", "swish" }; MCoupBas.BruitsA = new[] { 0.3, 1.3, 2.3 };
            MGarde = Cles(null, "En garde, l'épée prête", "0:" + G + ";800:10 2 72 98 57 108 14 -15 -14 -10;1600:" + G, "epeediamant");
            MBouclier = Cles(null, "Derrière son bouclier", "0:" + S + ";250:10 4 80 70 -20 40 24 -40 -20 -20;1000:12 6 82 68 -20 40 24 -40 -20 -20;1600:10 4 80 70 -20 40 24 -40 -20 -20", "bouclier");
            MTire = Cles(null, "Tire une flèche", "0:" + S + ";300:0 -4 60 120 90 0 14 -10 -14 -6;900:0 -4 58 124 90 0 14 -10 -14 -6;1000:0 -4 70 40 90 0 14 -10 -14 -6;1400:" + S, "arc");
            MTend = Cles(null, "Tend quelque chose", "0:" + S + ";300:15 10 80 10 -10 12 8 -4 -8 0;1300:15 12 82 8 -10 12 8 -4 -8 0;1600:" + S);
            MAccroupi = Cles(null, "Accroupi, la main tendue", "0:" + S + ";300:30 20 70 20 -30 30 62 -112 52 -104;2400:32 22 72 18 -30 30 62 -112 52 -104;2700:" + S);
            const string bouche = "0 10 40 140 -10 12 6 0 -6 0", machoire = "0 6 40 120 -10 12 6 0 -6 0";
            MMange = Cles(null, "Mange", "0:" + S + ";250:" + bouche + ";450:" + machoire + ";650:" + bouche + ";850:" + machoire + ";1050:" + bouche + ";1400:" + S);
            MMange.Bruits = new[] { "pop", "pop" }; MMange.BruitsA = new[] { 0.3, 0.6 };
            MBoit = Cles(null, "Boit", "0:" + S + ";300:-10 -25 60 140 -10 12 6 0 -6 0;1300:-12 -30 64 140 -10 12 6 0 -6 0;1600:" + S);
            const string assis = "-4 0 75 -10 45 40 80 -85 74 -80 40";
            MMonte = Cles(null, "Assis sur sa monture", "0:" + assis + ";500:-2 2 77 -12 47 38 80 -85 74 -80 42;1000:" + assis);
            MChevauche = Cles(null, "Chevauche", "0:" + assis + ";250:-2 2 77 -12 47 38 80 -85 74 -80 44;500:" + assis, null, 105);
            MChevauche.Deplace = true;
            MSautSur = Cles(null, "Saute sur sa monture", "0:" + S + ";150:" + Cr + ";400:-4 -10 150 20 20 30 30 -50 -10 -30 76;650:" + assis);
            MDescend = Cles(null, "Descend de sa monture", "0:" + assis + ";250:-4 -10 150 20 -20 30 30 -50 -10 -30 70;500:" + Cr + ";800:" + S);
            MPeur = Cles(null, "Recule de peur", "0:" + S + ";150:-20 -20 120 40 -120 -40 20 -30 -20 -30 10 0 -12;500:-14 -10 100 60 -100 -60 14 -20 -14 -20 0 0 -20;900:" + S);
            MLevier = Cles(null, "Actionne un levier", "0:" + S + ";250:30 20 60 40 -20 30 40 -60 30 -50;450:32 22 95 5 -20 30 40 -60 30 -50;700:" + S);
            MRegarde = Cles(null, "Regarde ce qui arrive", "0:" + S + ";800:0 -4 14 10 -10 14 6 0 -6 0;1600:" + S);
            MPlante = Cles(null, "Plante des graines", "0:" + S + ";300:" + Cr + ";500:40 30 30 10 -30 30 62 -112 52 -104;700:" + Cr + ";900:40 30 30 10 -30 30 62 -112 52 -104;1100:" + Cr + ";1400:" + S);
            MTape = Cles(null, "Tape sur un bloc", "0:" + S + ";120:10 0 60 100 -10 12 10 -6 -8 0;260:14 4 95 5 -10 12 12 -8 -8 0;400:" + S);
            MLeve = Cles(null, "Brandit sa trouvaille", "0:" + S + ";300:-4 -14 170 0 -10 12 8 0 -8 0;1400:-4 -16 172 0 -10 12 8 0 -8 0;1700:" + S);
            MCitrouille = Cles(null, "Met une citrouille sur sa tête", "0:" + S + ";400:0 0 165 50 -165 -50 6 0 -6 0;700:" + S + ";1900:0 -6 10 12 -10 12 6 0 -6 0;2400:" + S, "citrouilletete");
            MMangeBas = Cles(null, "Mange accroupi", "0:" + Cr + ";200:30 20 60 130 -30 30 62 -112 52 -104;400:30 26 60 120 -30 30 62 -112 52 -104;600:" + Cr);
            MCouche = Cles(null, "Couché, blessé", "0:" + S + ";300:-20 -10 100 20 -100 -20 20 -20 -10 -20;700:" + Dos + ";2600:" + Dos);

            const string F = "Minecraft";
            // des objets du jeu en main (leur texture si le jeu est installé, sinon un dessin de repli)
            Cles(F, "Croque une pomme dorée qui brille", "0:" + S + ";300:0 12 38 142 -10 12 6 0 -6 0;500:0 4 38 118 -10 12 6 0 -6 0;700:0 12 38 142 -10 12 6 0 -6 0;900:0 4 38 118 -10 12 6 0 -6 0;1200:-6 -10 30 60 -30 40 6 0 -6 0;1600:" + S, "item:golden_apple");
            Cles(F, "Lève un totem d'immortalité vers le ciel", "0:" + S + ";300:20 10 60 60 -20 20 30 -50 24 -44;700:-6 -20 175 0 -20 20 8 0 -8 0 6;1500:-6 -22 178 0 -20 20 8 0 -8 0 6;1900:" + S, "item:totem_of_undying");
            Cles(F, "Feuillette un livre enchanté", "0:" + S + ";300:6 28 40 60 40 30 6 0 -6 0;700:6 30 40 60 60 70 6 0 -6 0;1100:6 28 40 60 30 20 6 0 -6 0;1500:6 30 40 60 60 70 6 0 -6 0;1900:6 28 40 60 30 20 6 0 -6 0;2300:" + S, "item:enchanted_book");
            Cles(F, "Fait scintiller un diamant au soleil", "0:" + S + ";300:-4 -20 150 20 -10 12 6 0 -6 0;600:-4 -22 156 0 -10 12 6 0 -6 0;900:-4 -20 150 20 -10 12 6 0 -6 0;1200:-4 -22 156 0 -10 12 6 0 -6 0;1500:" + S, "item:diamond");
            Cles(F, "Fait sauter une émeraude dans sa main", "0:" + S + ";200:4 14 50 50 -10 12 6 0 -6 0;350:4 8 50 80 -10 12 6 0 -6 0;500:4 14 50 50 -10 12 6 0 -6 0;650:4 8 50 80 -10 12 6 0 -6 0;800:4 14 50 50 -10 12 6 0 -6 0;950:4 8 50 80 -10 12 6 0 -6 0;1200:" + S, "item:emerald");
            Cles(F, "Boit un seau de lait d'un trait", "0:" + S + ";300:-6 -10 60 120 -10 12 6 0 -6 0;600:-14 -35 100 110 -20 20 10 -6 -6 0;1400:-16 -40 110 105 -20 20 10 -6 -6 0;1700:6 10 40 30 -10 12 6 0 -6 0;2000:" + S, "item:milk_bucket");
            Cles(F, "Agite une carotte au bout d'un bâton", "0:" + S + ";250:4 6 95 0 -10 12 6 0 -6 0;500:4 6 115 0 -10 12 6 0 -6 0;750:4 6 95 0 -10 12 6 0 -6 0;1000:4 6 115 0 -10 12 6 0 -6 0;1300:" + S, "item:carrot_on_a_stick");
            Cles(F, "Fait semblant de lancer un os", "0:" + S + ";300:-10 -5 150 40 -40 20 10 -10 -20 -10;500:-14 -8 170 30 -50 20 10 -10 -20 -10;650:20 10 80 0 -30 20 20 -30 -10 0;900:14 6 80 0 -30 20 20 -30 -10 0;1200:0 -6 -30 20 -10 12 6 0 -6 0;1900:0 -10 -30 20 -10 12 6 0 -6 0;2200:" + S, "item:bone");
            Cles(F, "Dévore une tranche de pastèque", "0:" + S + ";250:0 4 40 135 -10 12 6 0 -6 0;400:4 14 34 135 -10 12 6 0 -6 0;550:0 4 46 135 -10 12 6 0 -6 0;700:4 14 34 135 -10 12 6 0 -6 0;850:0 4 46 135 -10 12 6 0 -6 0;1000:4 14 34 135 -10 12 6 0 -6 0;1300:" + S, "item:melon_slice");
            Anim cloche = Cles(F, "Sonne la cloche du village", "0:" + S + ";200:-2 -6 140 20 -10 12 6 0 -6 0;300:-2 -6 160 0 -10 12 6 0 -6 0;400:-2 -6 140 20 -10 12 6 0 -6 0;500:-2 -6 160 0 -10 12 6 0 -6 0;600:-2 -6 140 20 -10 12 6 0 -6 0;700:-2 -6 160 0 -10 12 6 0 -6 0;800:-2 -6 140 20 -10 12 6 0 -6 0;1100:" + S, "item:bell"); cloche.Bruits = new[] { "note", "note", "note" }; cloche.BruitsA = new[] { 0.25, 0.45, 0.65 };
            Cles(F, "Jongle avec des boules de slime", "0:" + S + ";200:0 -12 110 50 40 90 6 0 -6 0;400:0 -12 50 90 100 50 6 0 -6 0;600:0 -12 110 50 40 90 6 0 -6 0;800:0 -12 50 90 100 50 6 0 -6 0;1000:0 -12 110 50 40 90 6 0 -6 0;1200:" + S, "item:slime_ball");
            Cles(F, "Éclaire le chemin avec une lanterne", "0:" + S + ";400:12 14 100 20 -10 12 6 0 -6 0;1000:14 18 105 15 -10 12 6 0 -6 0;1400:10 8 95 25 -10 12 6 0 -6 0;2000:14 18 105 15 -10 12 6 0 -6 0;2400:" + S, "item:lantern");
            Cles(F, "Souffle dans une corne de chèvre", "0:" + S + ";300:-8 -20 60 120 -10 12 10 -6 -6 0;600:-16 -30 70 115 -40 30 14 -10 -6 0;1600:-18 -32 72 113 -40 30 14 -10 -6 0;1900:" + S, "item:goat_horn");
            Cles(F, "Mange une soupe de champignons", "0:" + S + ";300:10 20 50 50 40 120 6 0 -6 0;500:10 10 50 50 30 150 6 0 -6 0;700:10 20 50 50 40 120 6 0 -6 0;900:10 10 50 50 30 150 6 0 -6 0;1100:10 20 50 50 40 120 6 0 -6 0;1400:" + S, "item:mushroom_stew");
            Cles(F, "Admire une étoile du Nether", "0:" + S + ";400:-4 -8 90 60 -20 20 6 0 -6 0;1200:-6 -12 95 55 -40 20 6 0 -6 0;2000:-4 -8 90 60 -20 20 6 0 -6 0;2400:" + S, "item:nether_star");
            Cles(F, "Déplie une carte au trésor", "0:" + S + ";300:6 26 45 60 40 60 6 0 -6 0;1200:8 28 45 60 40 60 6 0 -6 0;1500:-4 -4 45 60 90 0 10 -10 -6 0;2300:-4 -4 45 60 92 0 10 -10 -6 0;2600:" + S, "item:filled_map");
            Cles(F, "Chatouille avec une plume", "0:" + S + ";200:16 14 70 20 -10 12 10 -10 -6 0;300:16 4 76 10 -10 12 10 -10 -6 0;400:16 14 70 20 -10 12 10 -10 -6 0;500:16 4 76 10 -10 12 10 -10 -6 0;600:16 14 70 20 -10 12 10 -10 -6 0;700:16 4 76 10 -10 12 10 -10 -6 0;900:" + S, "item:feather");
            Cles(F, "Secoue une fiole d'expérience", "0:" + S + ";300:0 -10 60 150 -10 12 6 0 -6 0;400:0 -14 66 140 -10 12 6 0 -6 0;500:0 -10 60 150 -10 12 6 0 -6 0;600:0 -14 66 140 -10 12 6 0 -6 0;700:0 -10 60 150 -10 12 6 0 -6 0;800:0 -14 66 140 -10 12 6 0 -6 0;1100:" + S, "item:experience_bottle");
            Cles(F, "Grignote des baies lumineuses, accroupi", "0:" + Cr + ";200:30 20 60 130 -30 30 62 -112 52 -104;350:30 26 60 120 -30 30 62 -112 52 -104;500:30 20 60 130 -30 30 62 -112 52 -104;650:30 26 60 120 -30 30 62 -112 52 -104;900:" + Cr, "item:glow_berries");
            Cles(F, "Fait tournoyer un trident", "0:" + S + ";200:-4 -6 150 0 -10 12 6 0 -6 0;400:-4 -6 170 30 -10 12 6 0 -6 0;600:-4 -6 150 60 -10 12 6 0 -6 0;800:-4 -6 130 30 -10 12 6 0 -6 0;1000:-4 -6 150 0 -10 12 6 0 -6 0;1200:-4 -6 170 30 -10 12 6 0 -6 0;1400:" + S, "item:trident");
            Cles(F, "Brandit un cœur de la mer", "0:" + S + ";300:20 10 60 60 40 60 30 -50 24 -44;600:-4 -16 165 10 165 10 8 0 -8 0 10;1400:-4 -18 168 10 168 10 8 0 -8 0 10;1700:" + S, "item:heart_of_the_sea");
            Cles(F, "Mange une patate brûlante", "0:" + S + ";250:0 10 40 140 -10 12 6 0 -6 0;500:0 6 40 120 -10 12 6 0 -6 0;700:-6 -10 40 60 60 120 6 0 -6 0 8;850:-6 -10 40 60 80 100 6 0 -6 0;1000:-6 -10 40 60 60 120 6 0 -6 0 8;1150:-6 -10 40 60 80 100 6 0 -6 0;1500:" + S, "item:baked_potato");
            Cles(F, "Promène un ami invisible en laisse", "0:" + S + ";300:-14 -6 80 0 -20 20 20 -20 -24 -10;700:-18 -8 85 0 -30 20 30 -30 -30 -16;1100:-14 -6 80 0 -20 20 20 -20 -24 -10;1500:-18 -8 85 0 -30 20 30 -30 -30 -16;1900:" + S, "item:lead");
            Cles(F, "Écrit un nom sur une étiquette", "0:" + S + ";300:10 24 50 50 40 70 6 0 -6 0;450:10 24 50 50 44 66 6 0 -6 0;600:10 24 50 50 38 74 6 0 -6 0;750:10 24 50 50 44 66 6 0 -6 0;900:10 24 50 50 38 74 6 0 -6 0;1200:-2 -6 70 40 -10 12 6 0 -6 0;1700:" + S, "item:name_tag");

            // les scènes : créatures (case « Créatures de Minecraft ») et blocs
            Scene(F, "Un creeper s'approche", "mob:creeper", Oreilles.Pose, 0.8, null);
            Scene(F, "Combat contre un zombie", "mob:zombie", MFrappe.Pose, 0.5, "epeediamant");
            Scene(F, "Duel contre un squelette", "mob:squelette", MBouclier.Pose, 1.6, "bouclier");
            Scene(F, "Regarde un enderman dans les yeux", "mob:enderman", MPeur.Pose, 0.9, null);
            Scene(F, "Une araignée lui saute dessus", "mob:araignee", MCoupBas.Pose, 0.52, "epeediamant");
            Scene(F, "Coupe un slime en morceaux", "mob:slime", MFrappe.Pose, 0.5, "epeediamant");
            Scene(F, "Balade à dos de cochon", "mob:cochon", MMonte.Pose, 1, null);
            Scene(F, "Trait une vache qui passe", "mob:vache", MAccroupi.Pose, 2.7, null);
            Scene(F, "Tond un mouton", "mob:mouton", MAccroupi.Pose, 2.7, null);
            Scene(F, "Nourrit des poules", "mob:poules", MAccroupi.Pose, 2.7, null);
            Scene(F, "Apprivoise un loup", "mob:loup", MTend.Pose, 1.6, null);
            Scene(F, "Échange avec un villageois", "mob:villageois", MTend.Pose, 1.6, null);
            Scene(F, "Un golem de fer lui offre une fleur", "mob:golem", MTend.Pose, 1.6, null);
            Scene(F, "Mine un minerai", "mc:minerai", MPioche.Pose, 0.54, "pioche");
            Scene(F, "Cuit un steak au four", "mc:four", MMange.Pose, 1.4, null);
            Scene(F, "Ouvre un coffre au trésor", "mc:coffre", MAccroupi.Pose, 2.7, null);
            Scene(F, "Dort jusqu'au matin", "mc:lit", Trouver("Dort dans un lit").Pose, 1.6, "lit");
            Scene(F, "Fait pousser du blé", "mc:ble", MPlante.Pose, 1.4, null);
            Scene(F, "Met un disque dans le jukebox", "mc:jukebox", Danse.Pose, 0.9, null);
            Scene(F, "Reçoit une enclume sur la tête", "mc:enclume", Sursaut.Pose, 0.9, null);
            Scene(F, "Dévore un gâteau, part après part", "mc:gateau", MMangeBas.Pose, 0.6, null);
            Scene(F, "Joue du bloc musical", "mc:notes", MTape.Pose, 0.4, null);
            Scene(F, "Tire à l'arc sur une cible", "mc:cible", MTire.Pose, 1.4, "arc");
            Scene(F, "Allume une lampe de redstone", "mc:redstone", MLevier.Pose, 0.7, null);
            Scene(F, "Ramasse de l'expérience", "mc:xp", MLeve.Pose, 1.7, null);
            Scene(F, "Fabrique une pioche sur l'établi", "mc:etabli", MLeve.Pose, 1.7, "pioche");
            Scene(F, "Sauvé par un totem", "mc:totem", MCouche.Pose, 2.6, null);
            Scene(F, "Sculpte une citrouille", "mc:citrouille", MCitrouille.Pose, 2.4, "citrouilletete");
            Scene(F, "Fait un tour en wagonnet", "mc:wagonnet", Trouver("Roule en wagonnet").Pose, 0.5, "wagon");

            // des commandes de plus pour le bâton du jaune
            foreach (string[] c in new[] { new[] { "/summon : un creeper", "creeper" }, new[] { "/summon : un villageois", "villageois" },
                new[] { "/xp : 30 niveaux d'expérience", "xp" }, new[] { "/summon : un golem de fer", "golem" } })
                Scene("Commandes", c[0], "cmd:" + c[1], TientBaton.Pose, 1.1, "commande");
        }
    }

    sealed partial class Bonhomme
    {
        readonly List<Bete> betes = new List<Bete>();
        readonly List<Grain> grains = new List<Grain>();
        readonly List<Cube> cubes = new List<Cube>();
        readonly List<Butin> butins = new List<Butin>();
        double mcL = 1100, mcH = 380, mcFin, mcDernier, mcNuit, mcXp, mcNiveau;
        string mcTenu;
        bool mcActif;
        double U { get { return 3 * s; } }                                   // un pixel de texture à l'écran : un bloc en fait 16
        double Ici { get { return decor != null ? ancre.X - decor.Left : mcL / 2; } }      // lui, dans le décor
        double Cote16 { get { return 16 * U; } }

        // ------------------------------------------------------------ la scène : un grand décor autour de lui
        void McPlanter(double secondes, double largeur = 1100, double hauteur = 380)
        {
            RangerScene();
            McOublier();
            mcL = largeur * s; mcH = hauteur * s;
            Planter(ancre.X - mcL / 2, ancre.Y - mcH, mcL, mcH, secondes / Rythme, true, PeindreMc);
            mcFin = temps + secondes / Rythme;
            mcDernier = temps; mcActif = true;
            Tr("mc", secondes);
        }

        void McOublier() { betes.Clear(); grains.Clear(); cubes.Clear(); butins.Clear(); mcNuit = 0; mcTenu = null; mcActif = false; mcXp = -1; }

        Bete Faire(string sorte, double x, int face)
        {
            var b = new Bete { Sorte = sorte, X = x, Face = face, Maison = x };
            betes.Add(b);
            return b;
        }

        void Vers(Bete b, double x, double vitesse, Action arrive) { b.Vise = x; b.Vitesse = vitesse; b.Arrive = arrive; }
        void Parle(Bete b, string texte, double secondes) { b.Dit = texte; b.FinDit = temps + secondes / Rythme; }

        // touché : rouge, repoussé d'un pas ; la dernière fois, il tombe et disparaît en fumée
        void Toucher(Bete b, int sens, bool tue, double garde = 56)
        {
            if (b == null || b.Mort >= 0) return;
            b.Rouge = 0.35; b.X += sens * 16 * s;
            Sons.Jouer("coup", "sonsAnimations");
            if (tue) { b.Mort = 0; b.Vise = double.NaN; b.Arrive = null; }
            else if (!b.Sautille) { b.Vise = Ici + sens * garde * s; b.Arrive = null; }
        }

        void Fumee(double x, double y, int n, int teinte = 0xE8E8E8)
        {
            for (int i = 0; i < n; i++)
                grains.Add(new Grain { Sorte = "fumee", X = x + (Alea(i, n) - 0.5) * 30 * s, Y = y + (Alea(n, i) - 0.5) * 20 * s, Vx = (Alea(i, 3) - 0.5) * 60 * s, Vy = -(20 + 40 * Alea(i, 4)) * s, Vie = 0.8 + 0.4 * Alea(i, 5), Taille = 5 + 5 * Alea(i, 6), Teinte = teinte });
        }

        void Semer(string sorte, double x, double y, int n, int teinte, double vitesse = 60, double vie = 1.2)
        {
            for (int i = 0; i < n; i++)
            {
                double a = Alea(i, (int)(temps * 10)) * 2 * Math.PI;
                grains.Add(new Grain { Sorte = sorte, X = x, Y = y, Vx = Math.Cos(a) * vitesse * s, Vy = Math.Sin(a) * vitesse * s - 30 * s, Vie = vie * (0.7 + 0.5 * Alea(i, 9)), Teinte = teinte, Taille = 1 });
            }
        }

        void Exploser(double x, double y)
        {
            Sons.Jouer("coup", "sonsAnimations"); Sons.Jouer("grandsaut", "sonsAnimations");
            grains.Add(new Grain { Sorte = "flash", X = x, Y = y, Vie = 0.45, Teinte = 0xFFE08A });
            Fumee(x, y, 16, 0xD0D0D0);
            for (int i = 0; i < 12; i++) grains.Add(new Grain { Sorte = "eclat", X = x, Y = y, Vx = (Alea(i, 1) - 0.5) * 520 * s, Vy = -(150 + 260 * Alea(i, 2)) * s, Pesant = 1, Vie = 1.4, Teinte = i % 2 == 0 ? 0x5DA643 : 0x7A5A3A, Taille = 1 });
        }

        void Lacher(string item, double x, double y)
        {
            butins.Add(new Butin { Item = item, X = x, Y = y, Vx = (Alea(butins.Count, 3) - 0.5) * 90 * s, Vy = -220 * s });
            Sons.Jouer("pop", "sonsAnimations");
        }

        void Prendre() { foreach (Butin b in butins) b.Pris = true; if (butins.Count > 0) Sons.Jouer("attrape", "sonsAnimations"); }

        Cube Poser(string tex, int repli, double gauche, double bas, double cote = 0, Action<DrawingContext, Rect, Cube> peint = null)
        {
            var c = new Cube { Tex = tex, Repli = repli, X = gauche, Y = bas, Cote = cote > 0 ? cote : Cote16, Peint = peint, Depuis = temps };
            cubes.Add(c);
            return c;
        }
        // un bloc juste devant lui (côté où il regarde), posé au sol
        Cube Devant(string tex, int repli, double ecart = 24, Action<DrawingContext, Rect, Cube> peint = null)
        {
            double c = Cote16, g = face > 0 ? Ici + ecart * s : Ici - ecart * s - c;
            Sons.Jouer("pop", "sonsAnimations");
            return Poser(tex, repli, g, mcH, c, peint);
        }
        Point Centre(Cube c) { return new Point(c.X + c.Cote / 2, c.Y - c.Cote / 2); }

        // ------------------------------------------------------------ chaque image : les créatures bougent, les grains volent
        void McAvancer()
        {
            double dt = Math.Min(0.05, Math.Max(0, temps - mcDernier)) * Rythme;
            mcDernier = temps;
            if (!mcActif) return;
            if (scene != "decor" || decor == null || !decor.Montre) { McOublier(); return; }
            double ici = Ici;
            foreach (Bete b in betes.ToArray())
            {
                if (b.Rouge > 0) b.Rouge -= dt;
                if (b.Alpha < 1 && b.Mort < 0) b.Alpha = Math.Min(1, b.Alpha + dt * 3);
                if (b.Gonfle > 0) b.Gonfle = Math.Min(1, b.Gonfle + dt / 1.5);
                if (b.Mort >= 0)
                {
                    double avant = b.Mort;
                    b.Mort += dt;
                    if (avant < 0.75 && b.Mort >= 0.75) Fumee(b.X, mcH - 20 * s, 8);
                    if (b.Mort > 1.2) betes.Remove(b);
                    continue;
                }
                if (b.Monte) { double d0 = ici - b.X; b.X = ici; b.Face = face; b.Pas += Math.Abs(d0) / (5 * s); continue; }
                if (b.Suit) b.Vise = ici - face * 52 * s;
                bool enLair = b.Haut > 0 || b.Vy > 0;
                if (enLair)
                {
                    b.Vy -= 900 * s * dt; b.Haut += b.Vy * dt;
                    if (b.Haut <= 0) { b.Haut = 0; b.Vy = 0; b.Pose = 0; if (b.Sautille) Sons.Jouer("rebond", "sonsAnimations"); }
                }
                else b.Pose += dt;
                if (b.Erre && double.IsNaN(b.Vise) && b.Pose > 0.8 + 1.5 * Alea((int)b.Maison, (int)(temps * 2)))
                    b.Vise = b.Maison + (Alea((int)(temps * 3), (int)b.Maison) - 0.5) * 90 * s;
                if (!double.IsNaN(b.Vise))
                {
                    double d = b.Vise - b.X;
                    if (b.Sautille && !enLair)                    // le slime avance par bonds : arrivé, ou un nouveau bond
                    {
                        if (Math.Abs(d) <= 1.5 * s) Arriver(b);
                        else if (b.Pose > 0.35) { b.Vy = (240 + 60 * b.Taille) * s; b.Haut = 0.01; b.Face = Math.Sign(d); }
                    }
                    else
                    {
                        double pas = b.Vitesse * s * dt;
                        if (Math.Abs(d) > Math.Max(0.5, pas)) { b.X += Math.Sign(d) * pas; b.Face = Math.Sign(d); b.Pas += pas / (5 * s); }
                        else { b.X = b.Vise; if (!b.Sautille) Arriver(b); }
                    }
                }
            }
            for (int i = grains.Count - 1; i >= 0; i--)
            {
                Grain g = grains[i];
                g.Age += dt;
                if (g.Age > g.Vie) { grains.RemoveAt(i); continue; }
                if (g.Sorte == "xp")                               // les orbes filent vers lui
                {
                    var vers = new Vector(ici - g.X, mcH - 50 * s - g.Y);
                    if (vers.Length < 10 * s) { grains.RemoveAt(i); mcXp = Math.Min(1, mcXp + 0.07); Sons.Jouer("pop", "sonsAnimations"); continue; }
                    vers.Normalize();
                    g.Vx += (vers.X * 520 * s - g.Vx) * Math.Min(1, dt * 3); g.Vy += (vers.Y * 520 * s - g.Vy) * Math.Min(1, dt * 3);
                }
                g.Vy += g.Pesant * 900 * s * dt;
                double ancien = g.X;
                g.X += g.Vx * dt; g.Y += g.Vy * dt;
                if (!double.IsNaN(g.Butee) && (g.X - g.Butee) * (ancien - g.Butee) <= 0)      // la flèche heurte son but
                {
                    g.X = g.Butee; g.Butee = double.NaN;
                    if (g.Sorte == "fleche") { g.Vx = -Math.Sign(g.Vx) * 70 * s; g.Vy = -120 * s; g.Pesant = 1; g.Vie = g.Age + 0.9; Sons.Jouer("attrape", "sonsAnimations"); }
                    else { g.Vx = 0; g.Vy = 0; g.Vie = g.Age + 2.5; Sons.Jouer("coup", "sonsAnimations"); Semer("etincelle", g.X, g.Y, 8, 0xFF3020, 90, 0.6); }
                }
                if (g.Pesant > 0 && g.Y > mcH - 2 * s) { g.Y = mcH - 2 * s; g.Vy = -g.Vy * 0.3; g.Vx *= 0.6; }
            }
            foreach (Butin p in butins)
            {
                p.Age += dt;
                if (p.Pris) { double k = Math.Min(1, dt * 9); p.X += (ici - p.X) * k; p.Y += (mcH - 62 * s - p.Y) * k; continue; }
                p.Vy += 900 * s * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt;
                if (p.Y > mcH - 9 * s) { p.Y = mcH - 9 * s; p.Vy = -p.Vy * 0.35; p.Vx *= 0.5; }
            }
            butins.RemoveAll(p => p.Pris && Math.Abs(p.X - ici) < 8 * s && Math.Abs(p.Y - (mcH - 62 * s)) < 8 * s);
        }

        void Arriver(Bete b)
        {
            if (!b.Suit) { b.Vise = double.NaN; b.Pose = 0; }
            Action a = b.Arrive; b.Arrive = null;
            if (a != null) a();
        }

        // ------------------------------------------------------------ le dessin du décor
        void PeindreMc(DrawingContext dc, double l, double h)
        {
            dc.PushOpacity(Borne((mcFin - temps) / 0.5));         // tout s'efface doucement à la fin
            PeindreMc2(dc, l, h);
            dc.Pop();
        }
        void PeindreMc2(DrawingContext dc, double l, double h)
        {
            if (mcNuit > 0)                                       // la nuit tombe autour de lui (un halo sombre qui s'efface sur les bords)
            {
                double n = Borne(mcNuit);
                var nuit = new RadialGradientBrush();
                nuit.GradientStops.Add(new GradientStop(Rvb(0x0A1030, 0.78 * n), 0.45));
                nuit.GradientStops.Add(new GradientStop(Rvb(0x0A1030, 0), 1));
                dc.DrawRectangle(nuit, null, new Rect(0, 0, l, h));
                for (int i = 0; i < 14; i++)
                    if ((int)(temps * 2 + i) % 7 != 0) dc.DrawEllipse(Pc(0xFFFFFF, 0.8 * n), null, new Point(l * (0.2 + 0.6 * Alea(i, 1)), h * (0.05 + 0.4 * Alea(i, 2))), 1.4 * s, 1.4 * s);
                dc.DrawRectangle(Pc(0xF4F4E8, n), null, new Rect(l * 0.68, h * 0.08, 16 * s, 16 * s));      // la lune carrée
            }
            if (mcNuit < 0)                                       // le soleil se lève
            {
                double n = Borne(-mcNuit);
                var aube = new RadialGradientBrush();
                aube.GradientStops.Add(new GradientStop(Rvb(0xFFB060, 0.4 * n), 0.3));
                aube.GradientStops.Add(new GradientStop(Rvb(0xFFB060, 0), 1));
                dc.DrawRectangle(aube, null, new Rect(0, 0, l, h));
                dc.DrawRectangle(Pc(0xFFE45C, n), null, new Rect(l * 0.25, h * (0.35 - 0.2 * n), 20 * s, 20 * s));
            }
            foreach (Cube c in cubes) PeindreCube(dc, c);
            foreach (Bete b in betes) PeindreBete(dc, b);
            foreach (Butin p in butins) Article(dc, p.Item, new Rect(p.X - 9 * s, p.Y - 9 * s - 3 * s * Math.Sin(p.Age * 4), 18 * s, 18 * s));
            foreach (Grain g in grains) PeindreGrain(dc, g);
        }

        void PeindreCube(DrawingContext dc, Cube c)
        {
            var r = new Rect(c.X, c.Y - c.Cote, c.Cote, c.Cote);
            double apparu = Borne((temps - c.Depuis) * Rythme / 0.15);       // il apparaît d'un petit « pop »
            if (apparu < 1) { dc.PushTransform(new ScaleTransform(apparu, apparu, r.X + r.Width / 2, r.Bottom)); }
            if (c.Peint != null) c.Peint(dc, r, c); else Texture(dc, c.Tex, c.Repli, r);
            if (c.Fissure >= 0)
            {
                BitmapSource f = Textures.Lire("block/destroy_stage_" + Math.Min(9, c.Fissure));
                if (f != null) dc.DrawImage(f, r);
                else
                {
                    Pen fente = Pl(0x101010, 0.8, 1.6 * s);
                    for (int i = 0; i <= c.Fissure; i++)
                    {
                        Point p = new Point(r.X + r.Width * Alea(i, 1), r.Y + r.Height * Alea(i, 2));
                        dc.DrawLine(fente, p, new Point(p.X + (Alea(i, 3) - 0.5) * r.Width * 0.5, p.Y + (Alea(i, 4) - 0.5) * r.Height * 0.5));
                    }
                }
            }
            if (apparu < 1) dc.Pop();
        }

        // une texture du jeu (« block/… » ou « item/… »), sinon un carré de la couleur de repli, en gros grain
        void Texture(DrawingContext dc, string tex, int repli, Rect r)
        {
            BitmapSource b = tex != null ? Textures.Lire(tex) : null;
            if (b != null) { dc.DrawImage(b, r); return; }
            dc.DrawImage(Peau("repli" + repli.ToString("X6"), Plein(8, 8, 'x'), x => repli), r);
            dc.DrawRectangle(null, Pl(0x000000, 0.25, 1), r);
        }

        void PeindreGrain(DrawingContext dc, Grain g)
        {
            double f = 1 - g.Age / g.Vie;
            switch (g.Sorte)
            {
                case "fumee":
                    {
                        double r = (g.Taille + g.Age * 16) * s;
                        dc.DrawRectangle(Pc(g.Teinte, 0.75 * f), null, new Rect(g.X - r / 2, g.Y - r / 2, r, r));
                        break;
                    }
                case "flash":
                    {
                        double r = (20 + 180 * g.Age / g.Vie) * s;
                        dc.DrawEllipse(Pc(g.Teinte, 0.8 * f), null, new Point(g.X, g.Y), r, r);
                        dc.DrawEllipse(Pc(0xFFFFFF, 0.9 * f), null, new Point(g.X, g.Y), r * 0.4, r * 0.4);
                        break;
                    }
                case "eclat": dc.DrawRectangle(Pc(g.Teinte, f), null, new Rect(g.X - 3 * s, g.Y - 3 * s, 6 * s, 6 * s)); break;
                case "coeur": Pixels(dc, coeur7, g.X - 7 * s, g.Y - 6 * s - g.Age * 30 * s, 2 * s, 0xE8283C, f); break;
                case "rate": Pixels(dc, coeur7, g.X - 7 * s, g.Y - 6 * s - g.Age * 30 * s, 2 * s, 0x5A5A5A, f); break;
                case "note":
                    {
                        double x = g.X + 10 * s * Math.Sin(g.Age * 5), y = g.Y - g.Age * 60 * s;
                        dc.DrawEllipse(Pc(g.Teinte, f), null, new Point(x, y), 4 * s, 3 * s);
                        dc.DrawLine(Pl(g.Teinte, f, 1.6 * s), new Point(x + 3.5 * s, y), new Point(x + 3.5 * s, y - 13 * s));
                        dc.DrawLine(Pl(g.Teinte, f, 1.6 * s), new Point(x + 3.5 * s, y - 13 * s), new Point(x + 8 * s, y - 9 * s));
                        break;
                    }
                case "xp":
                    {
                        double r = 4.5 * s * (1 + 0.15 * Math.Sin(g.Age * 12));
                        dc.DrawEllipse(Pc(0xC8FF50, 0.35 * f + 0.2), null, new Point(g.X, g.Y), r * 1.8, r * 1.8);
                        dc.DrawEllipse(Pc(0xB4F03C), Pl(0x4E7A10, 1, 1), new Point(g.X, g.Y), r, r);
                        break;
                    }
                case "etincelle": dc.DrawRectangle(Pc(g.Teinte, f), null, new Rect(g.X - 1.5 * s, g.Y - 1.5 * s, 3 * s, 3 * s)); break;
                case "violet": dc.DrawRectangle(Pc((int)(g.Age * 10) % 2 == 0 ? 0xC040FF : 0x7020C0, f), null, new Rect(g.X - 2 * s, g.Y - 2 * s - g.Age * 20 * s, 4 * s, 4 * s)); break;
                case "vert": dc.DrawRectangle(Pc(0x3CE05A, f), null, new Rect(g.X - 2 * s, g.Y - 2 * s - g.Age * 24 * s, 4 * s, 4 * s)); break;
                case "lait": dc.DrawEllipse(Pc(0xFFFFFF, f), null, new Point(g.X, g.Y), 1.8 * s, 2.4 * s); break;
                case "glyphe":
                    {
                        FormattedText t = Dessin.Texte(((char)(0x16A0 + (int)(Alea(g.Teinte, 1) * 40))).ToString(), 10 * s, Pc(0xE8E0FF, f));
                        dc.DrawText(t, new Point(g.X, g.Y));
                        break;
                    }
                case "zzz":
                    dc.DrawText(Dessin.Texte("Z", (9 + g.Age * 6) * s, Pc(0xFFFFFF, f), true), new Point(g.X + g.Age * 14 * s, g.Y - g.Age * 30 * s));
                    break;
                case "fleche": case "planter":
                    {
                        double a = Math.Atan2(g.Vy, g.Vx);
                        Vector v = new Vector(Math.Cos(a), Math.Sin(a)) * 13 * s;
                        dc.DrawLine(Pl(0x8B5A2B, f, 1.6 * s), new Point(g.X - v.X, g.Y - v.Y), new Point(g.X + v.X, g.Y + v.Y));
                        dc.DrawLine(Pl(0xC8C8C8, f, 2.6 * s), new Point(g.X + v.X * 0.7, g.Y + v.Y * 0.7), new Point(g.X + v.X, g.Y + v.Y));
                        dc.DrawLine(Pl(0xF0F0F0, f, 2.4 * s), new Point(g.X - v.X, g.Y - v.Y), new Point(g.X - v.X * 0.75, g.Y - v.Y * 0.75));
                        break;
                    }
                default: PeindreGrain29(dc, g, f); break;
            }
        }

        static readonly string[] coeur7 = { ".XX.XX.", "XXXXXXX", "XXXXXXX", ".XXXXX.", "..XXX..", "...X..." };
        static void Pixels(DrawingContext dc, string[] motif, double x, double y, double u, int teinte, double alpha)
        {
            Brush b = Pc(teinte, alpha);
            for (int j = 0; j < motif.Length; j++)
                for (int i = 0; i < motif[j].Length; i++)
                    if (motif[j][i] != '.') dc.DrawRectangle(b, null, new Rect(x + i * u, y + j * u, u + 0.3, u + 0.3));
        }

        // un objet du jeu, posé ou tenu : sa texture, sinon un petit dessin de repli de la bonne couleur
        static readonly Dictionary<string, int> teintesObjets = new Dictionary<string, int>
        {
            { "diamond", 0x5DECF5 }, { "emerald", 0x2ECC5A }, { "lapis_lazuli", 0x2A50C8 }, { "redstone", 0xE0201C }, { "coal", 0x2A2A2A },
            { "raw_iron", 0xD8AF93 }, { "raw_gold", 0xE8B830 }, { "gold_ingot", 0xF8D040 }, { "iron_ingot", 0xD8D8D8 }, { "beef", 0xD84C4C },
            { "cooked_beef", 0x8A5030 }, { "bucket", 0xB8B8B8 }, { "milk_bucket", 0xF4F4F4 }, { "shears", 0xC8C8C8 }, { "bone", 0xF0EEE0 },
            { "wheat_seeds", 0x4CA830 }, { "wheat", 0xD8B84A }, { "bread", 0xB07A3A }, { "string", 0xF4F4F4 }, { "egg", 0xF0E2C0 },
            { "rotten_flesh", 0x9A6A42 }, { "arrow", 0x8B5A2B }, { "music_disc_cat", 0x202020 }, { "golden_apple", 0xF8D040 }, { "enchanted_book", 0x8040C0 },
            { "carrot_on_a_stick", 0xF08A20 }, { "bone_meal", 0xF4F4F4 }, { "torch", 0xFFB030 },
            { "paper", 0xF4F4F4 }, { "writable_book", 0x8A5A2B }, { "spyglass", 0xC8A050 }, { "snowball", 0xF8F8FF }, { "slime_ball", 0x7CCB5A },
            { "pumpkin_pie", 0xE8A040 }, { "pufferfish", 0xF0D040 }, { "nether_star", 0xF8F8F0 }, { "nautilus_shell", 0xE8D8C0 }, { "mushroom_stew", 0xB08060 },
            { "rabbit_stew", 0xB07A3A }, { "suspicious_stew", 0xB07A3A }, { "melon_slice", 0xE04040 }, { "lava_bucket", 0xF06010 }, { "honey_bottle", 0xF0A020 },
            { "golden_carrot", 0xF8D040 }, { "gold_nugget", 0xF8D040 }, { "goat_horn", 0xD8C8A0 }, { "flint_and_steel", 0x808080 }, { "filled_map", 0xE8DCA8 },
            { "feather", 0xF4F4F4 }, { "ender_eye", 0x3CB878 }, { "ender_pearl", 0x2A8A70 }, { "enchanted_golden_apple", 0xF8D040 }, { "cookie", 0xC08040 },
            { "candle", 0xE8D8B0 }, { "cake", 0xF4F0E8 }, { "bell", 0xF8D040 }, { "apple", 0xD82020 }, { "lantern", 0x505050 }, { "experience_bottle", 0x80E060 },
            { "potion", 0xC040FF }, { "glass_bottle", 0xD8F0FF }, { "glow_berries", 0xF8B030 }, { "trident", 0x5AA898 }, { "heart_of_the_sea", 0x3070C8 },
            { "baked_potato", 0xD8A040 }, { "lead", 0xB08A50 }, { "name_tag", 0xE8DCA8 }, { "tropical_fish_bucket", 0xF08A20 }, { "poppy", 0xD82020 }, { "stick", 0x8B5A2B }, { "diamond_pickaxe", 0x5DECF5 }, { "totem_of_undying", 0xF0C040 },
        };
        void Article(DrawingContext dc, string item, Rect r) { Article(dc, item, r, s); }
        public static void Article(DrawingContext dc, string item, Rect r, double s)
        {
            if (item == null) return;
            if (item.StartsWith("laine:"))                         // un bloc de laine, de la couleur du mouton
            {
                int t = int.Parse(item.Substring(6), System.Globalization.NumberStyles.HexNumber);
                dc.DrawImage(Peau("laine" + item, Plein(8, 8, 'x'), x => t), new Rect(r.X + r.Width * 0.15, r.Y + r.Height * 0.15, r.Width * 0.7, r.Height * 0.7));
                return;
            }
            if (item.StartsWith("block:"))                         // un bloc entier, en petit
            {
                BitmapSource bloc = Textures.Lire("block/" + item.Substring(6)); var p = new Rect(r.X + r.Width * 0.12, r.Y + r.Height * 0.12, r.Width * 0.76, r.Height * 0.76);
                if (bloc != null) dc.DrawImage(bloc, p); else dc.DrawRectangle(Pc(item == "block:oak_log" ? 0x6B5233 : 0x7CB04C), Pl(0x000000, 0.4, 1), p);
                return;
            }
            BitmapSource b = Textures.Lire("item/" + item);
            if (b != null) { dc.DrawImage(b, r); return; }
            int c;
            if (!teintesObjets.TryGetValue(item, out c)) c = 0xC0C0C0;
            Point m = new Point(r.X + r.Width / 2, r.Y + r.Height / 2);
            switch (item)
            {
                case "egg": dc.DrawEllipse(Pc(c), Pl(0x9A8A6A, 1, 1), m, r.Width * 0.28, r.Height * 0.36); return;
                case "music_disc_cat": dc.DrawEllipse(Pc(c), null, m, r.Width * 0.42, r.Width * 0.42); dc.DrawEllipse(Pc(0x5CC040), null, m, r.Width * 0.14, r.Width * 0.14); return;
                case "poppy":
                    dc.DrawLine(Pl(0x3C8A2E, 1, 1.6 * s), new Point(m.X, m.Y), new Point(m.X, r.Bottom));
                    foreach (double a in new[] { 0.0, 1.57, 3.14, 4.71 }) dc.DrawEllipse(Pc(c), null, new Point(m.X + Math.Cos(a) * 3 * s, m.Y - 3 * s + Math.Sin(a) * 3 * s), 3 * s, 3 * s);
                    dc.DrawEllipse(Pc(0x202020), null, new Point(m.X, m.Y - 3 * s), 1.5 * s, 1.5 * s);
                    return;
                case "torch":
                    dc.DrawLine(Pl(0x8B5A2B, 1, 3 * s), new Point(m.X, r.Bottom - r.Height * 0.1), new Point(m.X, r.Y + r.Height * 0.4));
                    dc.DrawEllipse(Pc(0xFFB030, 0.35), null, new Point(m.X, r.Y + r.Height * 0.3), 6 * s, 6 * s);
                    dc.DrawRectangle(Pc(c), null, new Rect(m.X - 2 * s, r.Y + r.Height * 0.2, 4 * s, 5 * s));
                    dc.DrawRectangle(Pc(0xFFF0A0), null, new Rect(m.X - 1 * s, r.Y + r.Height * 0.25, 2 * s, 2.5 * s));
                    return;
                case "bone": case "stick": case "arrow": case "carrot_on_a_stick":
                    dc.DrawLine(Pl(item == "bone" ? c : 0x8B5A2B, 1, 2.6 * s), new Point(r.X + r.Width * 0.2, r.Bottom - r.Height * 0.2), new Point(r.Right - r.Width * 0.2, r.Y + r.Height * 0.2));
                    if (item == "carrot_on_a_stick") dc.DrawEllipse(Pc(c), null, new Point(r.Right - r.Width * 0.15, r.Y + r.Height * 0.45), 2.5 * s, 4 * s);
                    if (item == "bone") foreach (Point p in new[] { new Point(r.X + r.Width * 0.2, r.Bottom - r.Height * 0.2), new Point(r.Right - r.Width * 0.2, r.Y + r.Height * 0.2) }) dc.DrawEllipse(Pc(c), null, p, 2.4 * s, 2.4 * s);
                    return;
            }
            dc.DrawRoundedRectangle(Pc(c), Pl(0x000000, 0.45, 1), new Rect(r.X + r.Width * 0.2, r.Y + r.Height * 0.2, r.Width * 0.6, r.Height * 0.6), 2 * s, 2 * s);
            dc.DrawRectangle(Pc(0xFFFFFF, 0.5), null, new Rect(r.X + r.Width * 0.3, r.Y + r.Height * 0.28, r.Width * 0.15, r.Height * 0.12));
        }

        // ------------------------------------------------------------ les créatures, en gros pixels
        static readonly Dictionary<string, BitmapSource> peaux = new Dictionary<string, BitmapSource>();
        // Une petite image en gros pixels : un motif (une lettre par pixel, '.' transparent), la couleur de chaque lettre, et un
        // léger grain de lumière pixel par pixel, comme les textures du jeu.
        static BitmapSource Peau(string cle, string[] motif, Func<char, int> couleur)
        {
            BitmapSource b;
            if (peaux.TryGetValue(cle, out b)) return b;
            int w = motif[0].Length, h = motif.Length;
            var px = new int[w * h];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    char c = motif[j][i];
                    if (c == '.') continue;
                    int v = couleur(c);
                    double k = 0.9 + 0.2 * Alea(i * 7 + cle.Length, j * 13 + c);
                    int r = Math.Min(255, (int)(((v >> 16) & 255) * k)), g = Math.Min(255, (int)(((v >> 8) & 255) * k)), bl = Math.Min(255, (int)((v & 255) * k));
                    px[j * w + i] = unchecked((int)0xFF000000) | r << 16 | g << 8 | bl;
                }
            b = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, px, w * 4);
            b.Freeze();
            peaux[cle] = b;
            return b;
        }
        static string[] Plein(int w, int h, char c) { return Enumerable.Repeat(new string(c, w), h).ToArray(); }
        static string[] Bas(int w, int h, char c, int n, char d) { return Enumerable.Range(0, h).Select(j => new string(j >= h - n ? d : c, w)).ToArray(); }

        static readonly Dictionary<char, int> couleurs = new Dictionary<char, int>
        {
            { 'g', 0x5FBF4A }, { 'G', 0x8CD86E }, { 'k', 0x1A1A1A }, { 'd', 0x3E8A30 },                       // creeper
            { 'y', 0x2E5A24 }, { 'z', 0x55963F }, { 'c', 0x2B9C9C }, { 'b', 0x3B4C9E }, { 'n', 0x4A4A4A },    // zombie
            { 'o', 0xD3D3D3 }, { 'K', 0x555555 },                                                               // squelette
            { 'e', 0x161616 }, { 'p', 0xCC5CFF }, { 'q', 0xF2C4FF },                                            // enderman
            { 'a', 0x3A2E28 }, { 'r', 0xD41C1C }, { 'A', 0x2A201C },                                            // araignée
            { 'P', 0xF0A5A2 }, { 'w', 0xF4F4F4 }, { 'N', 0xF7C1BE }, { 'm', 0x9A5450 }, { 'h', 0xC98583 },    // cochon
            { 'C', 0x3E2C22 }, { 'E', 0x0E0E0E }, { 'u', 0xB7A48E }, { 'U', 0x5A4A3C }, { 'H', 0x2A2A2A }, { 'i', 0xF0B8C0 },     // vache
            { 'f', 0xD9C3B0 }, { 's', 0xE7A9A9 },                                                               // mouton
            { 'Y', 0xF2A93B }, { 'R', 0xD22B2B }, { 'W', 0xD8D8D8 },                                            // poule
            { 'l', 0xD6D6D6 }, { 'L', 0xA8A8A8 }, { 't', 0xBFB4A8 },                                            // loup
            { 'v', 0xBD8B6A }, { 'B', 0x4E3424 }, { 'V', 0x2F8F3A }, { 'x', 0xA47454 }, { 'j', 0x5E4632 }, { 'J', 0x4A3626 },     // villageois
            { 'I', 0xD9D2C6 }, { 'T', 0x8A8278 }, { 'F', 0x5B8C34 }, { 'Q', 0x9E2222 },                        // golem
        };
        static int Couleur(char c) { int v; return couleurs.TryGetValue(c, out v) ? v : 0xFF00FF; }
        static BitmapSource M(string cle, string[] motif) { return Peau(cle, motif, Couleur); }

        static readonly string[] tCreeper = { "gGgggGgg", "ggggGggg", "gkkggkkg", "gkkGgkkg", "gggkkggg", "ggkkkkgG", "ggkkkkgg", "Ggkggkgg" };
        static readonly string[] tZombie = { "yyyyyyyy", "yzyyzyyz", "zzzzzzzz", "zkkzzkkz", "zzzzzzzz", "zzzkkzzz", "zzkzzkzz", "zzzzzzzz" };
        static readonly string[] tSquelette = { "oooooooo", "oooooooo", "okkooKKo", "okkookko", "oooKoooo", "oKKKKKKo", "oooooooo", "oooooooo" };
        static readonly string[] cSquelette = { "oooo", "o.oo", "oooo", "o.oo", "oooo", "o.oo", "oooo", ".oo.", ".oo.", ".oo.", "oooo", "oooo" };
        static readonly string[] tEnderman = { "eeeeeeee", "eeeeeeee", "eeeeeeee", "eeeeeeee", "pqpeepqp", "eeeeeeee", "eeeeeeee", "eeeeeeee" };
        static readonly string[] tAraignee = { "aaaaaaaa", "aAaaaaAa", "arraarra", "aaaaaaaa", "aaraaraa", "aaaaaaaa", "aAaaaaAa", "aaaaaaaa" };
        static readonly string[] vSlime = { "........", "........", ".kk..kk.", ".kk..kk.", "........", "....k...", "........", "........" };
        static readonly string[] tCochon = { "PPPPPPPP", "PPPPPPPP", "PkwPPwkP", "PPPPPPPP", "PPNNNNPP", "PPmNNmPP", "PPNNNNPP", "PPPPPPPP" };
        static readonly string[] tVache = { "CCCCCCCC", "CCCwwCCC", "CECwwCEC", "CCwwwwCC", "CuuuuuuC", "CuUuuUuC", "CuuuuuuC", "CCCCCCCC" };
        static readonly string[] cVache = { "CCCCwwwwCCCCCCwwCC", "CCCwwwwwwCCCCwwwwC", "CCwwwwwwwCCCCwwwCC", "CCCwwwwwCCCwwwCCCC", "CCCCwwwCCCwwwwwCCC",
                                            "wwCCCCCCCCwwwwCCCw", "wwwCCCCCCCCwwCCCww", "wwwwCCCwwCCCCCCCww", "CwwwCCwwwwCCCCCCCC", "CCCCCCCwwwCCCCCCCC" };
        static readonly string[] tMouton = { "ffffff", "ffffff", "wkffkw", "ffffff", "ffssff", "ffffff" };
        static readonly string[] tPoule = { "wwww", "kwwk", "wYYw", "wYYw", "wRRw", "wwww" };
        static readonly string[] tLoup = { "llllll", "lkllkl", "llllll", "ltttlt", "ltkktl", "ltttll" };
        static readonly string[] tVillageois = { "vvvvvvvv", "vvvvvvvv", "vvvvvvvv", "vBBBBBBv", "vwVvvVwv", "vvvxxvvv", "vvvxxvvv", "vvvxxvvv", "vvvvvvvv", "vvvvvvvv" };
        static readonly string[] tGolem = { "IIIIIIII", "IIIIIIII", "ITTTTTTI", "IkQIIQkI", "IIITTIII", "IIITTIII", "IIITTIII", "IIITTIII", "IIIIIIII", "IIIIIIII" };
        static readonly string[] cGolem = { "IIIIIIII", "IFIIIIII", "IFFIIIFI", "IIFIIIFI", "IIIIIIII", "IIIIIFII", "IIIIIFFI", "IFIIIIII", "IFFIIIII", "IIIIIIII", "IIIIIIII", "IIIIIIII" };

        bool mcRougit;
        // un morceau de créature, en pixels de texture (le pinceau est déjà à l'échelle) ; rougi s'il vient d'être touché
        void Morceau(DrawingContext dc, BitmapSource img, double x, double y, double w, double h)
        {
            dc.DrawImage(img, new Rect(x, y, w, h));
            if (mcRougit) dc.DrawRectangle(Pc(0xFF2020, 0.45), null, new Rect(x, y, w, h));
        }
        void Membre(DrawingContext dc, BitmapSource img, double hx, double hy, double w, double h, double angle)
        {
            dc.PushTransform(new RotateTransform(angle, hx, hy));
            Morceau(dc, img, hx - w / 2, hy, w, h);
            dc.Pop();
        }

        void PeindreBete(DrawingContext dc, Bete b)
        {
            double mort = b.Mort < 0 ? 0 : b.Mort;
            double alpha = b.Alpha * (mort > 0.6 ? Borne(1 - (mort - 0.6) / 0.5) : 1);
            if (alpha <= 0.01) return;
            double k = U * b.Taille, gonfle = 1 + 0.16 * b.Gonfle;
            dc.PushOpacity(alpha);
            dc.PushTransform(new TranslateTransform(b.X, mcH - b.Haut));
            dc.PushTransform(new RotateTransform(-90 * b.Face * Doux(mort / 0.35)));
            dc.PushTransform(new ScaleTransform(b.Face * k * gonfle, k * gonfle));
            mcRougit = b.Rouge > 0 || (b.Gonfle > 0 && (int)(temps * 9) % 2 == 0);
            double bal = 26 * Math.Sin(b.Pas), t = temps * Rythme;
            switch (b.Sorte)
            {
                case "creeper":
                    {
                        BitmapSource jambe = M("cjambe", Bas(4, 6, 'g', 1, 'd')), corps = M("ccorps", Plein(4, 12, 'g'));
                        Membre(dc, jambe, -2, -6, 4, 6, bal); Membre(dc, jambe, 2, -6, 4, 6, -bal);
                        Morceau(dc, corps, -2, -18, 4, 12);
                        Morceau(dc, M("ctete", tCreeper), -4, -26, 8, 8);
                        if (b.Gonfle > 0 && (int)(temps * 9) % 2 == 0) dc.DrawRectangle(Pc(0xFFFFFF, 0.55), null, new Rect(-4, -26, 8, 26));
                        break;
                    }
                case "zombie": case "squelette":
                    {
                        bool z = b.Sorte == "zombie";
                        BitmapSource jambe = z ? M("zjambe", Bas(4, 12, 'b', 2, 'n')) : M("sos", Plein(2, 12, 'o')), bras = z ? M("zbras", Enumerable.Range(0, 12).Select(j => j < 4 ? "cccc" : "zzzz").ToArray()) : M("sos", Plein(2, 12, 'o'));
                        double lj = z ? 4 : 2, ab = z ? -90 + 4 * Math.Sin(t * 3) : -90;
                        Membre(dc, bras, 0, -22, lj, 12, ab + 6);
                        Membre(dc, jambe, 0, -12, lj, 12, bal); Membre(dc, jambe, 0, -12, lj, 12, -bal);
                        Morceau(dc, z ? M("zcorps", Plein(4, 12, 'c')) : M("scorps", cSquelette), -2, -24, 4, 12);
                        Membre(dc, bras, 0, -22, lj, 12, ab);
                        if (!z)                                  // l'arc, tenu à bout de bras
                        {
                            var arc = new StreamGeometry();
                            using (StreamGeometryContext g = arc.Open()) { g.BeginFigure(new Point(12, -30), false, false); g.QuadraticBezierTo(new Point(16, -22), new Point(12, -14), true, false); }
                            dc.DrawGeometry(null, Pl(0x7A4A20, 1, 1.2), arc);
                            dc.DrawLine(Pl(0xDDDDDD, 1, 0.4), new Point(12, -30), new Point(12, -14));
                        }
                        Morceau(dc, M(z ? "ztete" : "stete", z ? tZombie : tSquelette), -4, -32, 8, 8);
                        break;
                    }
                case "enderman":
                    {
                        BitmapSource membre = M("emembre", Plein(2, 30, 'e'));
                        double tremble = b.Colere ? 0.6 * Math.Sin(temps * 60) : 0;
                        dc.PushTransform(new TranslateTransform(tremble, 0));
                        Membre(dc, membre, 0, -41, 2, 30, -bal * 0.4 + 4);
                        Membre(dc, membre, 0, -30, 2, 30, bal * 0.6); Membre(dc, membre, 0, -30, 2, 30, -bal * 0.6);
                        Morceau(dc, M("ecorps", Plein(4, 12, 'e')), -2, -42, 4, 12);
                        Membre(dc, membre, 0, -41, 2, 30, bal * 0.4 - 4);
                        double bouche = b.Colere ? 2 : 0;
                        if (b.Colere) dc.DrawRectangle(Pc(0x300010), null, new Rect(-4, -44, 8, 2.2));
                        Morceau(dc, M("etete", tEnderman), -4, -50 - bouche, 8, 8);
                        dc.Pop();
                        break;
                    }
                case "araignee":
                    {
                        Pen patte = Pl(0x2A201C, 1, 1.4), loin = Pl(0x18120F, 1, 1.4);
                        for (int passe = 0; passe < 2; passe++)
                            for (int i = 0; i < 4; i++)
                            {
                                double base0 = -9 + i * 3.4, ecart = (i - 1.5) * 5, leve = Math.Max(0, Math.Sin(b.Pas * 1.6 + i * 1.7 + passe * 3.14)) * 2.5;
                                Point attache = new Point(base0, -7), genou = new Point(base0 + ecart * 0.9, -13), pied = new Point(base0 + ecart * 1.8 + 2 * Math.Sin(b.Pas * 1.6 + i), -leve);
                                dc.DrawLine(passe == 0 ? loin : patte, attache, genou); dc.DrawLine(passe == 0 ? loin : patte, genou, pied);
                                if (passe == 0 && i == 3) { Morceau(dc, M("acorps", Bas(10, 8, 'a', 2, 'A')), -13, -12, 10, 8); }
                            }
                        Morceau(dc, M("atete", tAraignee), -3, -11, 8, 8);
                        break;
                    }
                case "slime":
                    {
                        double ecrase = b.Haut <= 0 && b.Pose < 0.15 ? 1 - b.Pose / 0.15 : 0;
                        dc.PushTransform(new ScaleTransform(1 + 0.22 * ecrase, 1 - 0.26 * ecrase));
                        dc.DrawRectangle(Pc(0x7CCB5A, 0.72), Pl(0x3C8A2E, 0.8, 0.5), new Rect(-4, -8, 8, 8));
                        dc.DrawRectangle(Pc(0x4E9A38, 0.55), null, new Rect(-3, -7, 6, 6));
                        dc.DrawImage(M("sface", vSlime), new Rect(-4, -8, 8, 8));
                        if (mcRougit) dc.DrawRectangle(Pc(0xFF2020, 0.4), null, new Rect(-4, -8, 8, 8));
                        dc.DrawRectangle(Pc(0xFFFFFF, 0.45), null, new Rect(-3.4, -7.4, 1.6, 1.2));
                        dc.Pop();
                        break;
                    }
                case "cochon":
                    {
                        BitmapSource jambe = M("pjambe", Bas(4, 6, 'P', 1, 'h'));
                        Membre(dc, jambe, -5, -6, 4, 6, bal); Membre(dc, jambe, 5, -6, 4, 6, -bal);
                        Morceau(dc, M("pcorps", Plein(16, 8, 'P')), -8, -14, 16, 8);
                        if (b.Selle) { dc.DrawRectangle(Pc(0x6B4423), null, new Rect(-4, -15.5, 8, 2.5)); dc.DrawLine(Pl(0x3A3A3A, 1, 0.6), new Point(0, -13), new Point(0, -8)); }
                        Morceau(dc, M("ptete", tCochon), 6, -16, 8, 8);
                        break;
                    }
                case "vache":
                    {
                        BitmapSource jambe = M("vjambe", Enumerable.Range(0, 12).Select(j => j < 8 ? "CCCC" : j < 11 ? "wwww" : "HHHH").ToArray());
                        Membre(dc, jambe, -6, -12, 4, 12, bal * 0.7); Membre(dc, jambe, 6, -12, 4, 12, -bal * 0.7);
                        Morceau(dc, M("vcorps", cVache), -9, -22, 18, 10);
                        dc.DrawRectangle(Pc(0xF0B8C0), null, new Rect(-6, -12.6, 4, 2));
                        dc.DrawRectangle(Pc(0xD8D2C0), null, new Rect(7, -27.5, 1.6, 1.6)); dc.DrawRectangle(Pc(0xD8D2C0), null, new Rect(13.4, -27.5, 1.6, 1.6));
                        Morceau(dc, M("vtete", tVache), 7, -26, 8, 8);
                        break;
                    }
                case "mouton":
                    {
                        string laine = "m" + b.Teinte.ToString("X6");
                        Func<char, int> c = x => x == 'w' ? b.Teinte : Couleur(x);
                        BitmapSource jambe = Peau(laine + "j" + (b.Tondu ? "t" : ""), Enumerable.Range(0, 12).Select(j => j < 4 && !b.Tondu ? "wwww" : "ffff").ToArray(), c);
                        Membre(dc, jambe, -5, -12, 4, 12, bal * 0.7); Membre(dc, jambe, 5, -12, 4, 12, -bal * 0.7);
                        if (b.Tondu) Morceau(dc, M("mpeau", Plein(14, 7, 'f')), -7, -19, 14, 7);
                        else Morceau(dc, Peau(laine + "c", Plein(16, 10, 'w'), c), -8, -22, 16, 10);
                        double baisse = b.Pose > 1 && !b.Tondu && double.IsNaN(b.Vise) ? 3 * Math.Max(0, Math.Sin(t * 2)) : 0;
                        Morceau(dc, M("mtete", tMouton), 7, -25 + baisse, 6, 6);
                        if (!b.Tondu) dc.DrawImage(Peau(laine + "b", Plein(6, 2, 'w'), c), new Rect(7, -26 + baisse, 6, 2));
                        break;
                    }
                case "poule":
                    {
                        Pen patte = Pl(0xF2A93B, 1, 0.7);
                        dc.DrawLine(patte, new Point(-1, -5), new Point(-1 + 1.2 * Math.Sin(b.Pas), 0)); dc.DrawLine(patte, new Point(1, -5), new Point(1 - 1.2 * Math.Sin(b.Pas), 0));
                        Morceau(dc, M("pcorps2", Plein(6, 6, 'w')), -3, -11, 6, 6);
                        dc.DrawRectangle(Pc(0xD8D8D8), null, new Rect(-1.5, -10, 2.5, 3.5));
                        dc.DrawRectangle(Pc(0xF4F4F4), null, new Rect(-4.5, -12.5, 2, 3));
                        double picore = double.IsNaN(b.Vise) && b.Pose > 0.5 ? 3 * Math.Max(0, Math.Sin(t * 7 + b.Maison)) : 0;
                        Morceau(dc, M("ptete2", tPoule), 1.5, -16 + picore, 4, 6);
                        break;
                    }
                case "loup":
                    {
                        BitmapSource jambe = M("ljambe", Plein(2, 8, 'l')), queue = M("lqueue", Bas(2, 8, 'l', 2, 'L'));
                        if (b.Assis)
                        {
                            Membre(dc, queue, -5, -3, 2, 8, 80);
                            dc.PushTransform(new RotateTransform(-32, -5, -4));
                            Morceau(dc, M("lcorps", Bas(10, 6, 'l', 0, 'l')), -5, -10, 10, 6);
                            dc.Pop();
                            Membre(dc, jambe, 3, -8, 2, 8, 0);
                            if (b.Collier) dc.DrawRectangle(Pc(0xD02020), null, new Rect(3.5, -15, 2, 5));
                            Morceau(dc, M("ltete", tLoup), 3, -21, 6, 6);
                            dc.DrawRectangle(Pc(0xD6D6D6), null, new Rect(3.5, -22.5, 1.8, 1.8)); dc.DrawRectangle(Pc(0xD6D6D6), null, new Rect(6.7, -22.5, 1.8, 1.8));
                            break;
                        }
                        Membre(dc, queue, -5, -13, 2, 8, 125 + 15 * Math.Sin(t * (b.Collier ? 14 : 3)));
                        Membre(dc, jambe, -4, -8, 2, 8, bal); Membre(dc, jambe, 4, -8, 2, 8, -bal);
                        Morceau(dc, M("lcorps", Bas(10, 6, 'l', 0, 'l')), -5, -14, 10, 6);
                        dc.DrawRectangle(Pc(0xB8B8B8), null, new Rect(-5, -14, 10, 1.2));
                        if (b.Collier) dc.DrawRectangle(Pc(0xD02020), null, new Rect(4, -15, 2, 6));
                        Morceau(dc, M("ltete", tLoup), 5, -19, 6, 6);
                        dc.DrawRectangle(Pc(0xD6D6D6), null, new Rect(5.5, -20.5, 1.8, 1.8)); dc.DrawRectangle(Pc(0xD6D6D6), null, new Rect(8.7, -20.5, 1.8, 1.8));
                        break;
                    }
                case "villageois":
                    {
                        BitmapSource jambe = M("vijambe", Plein(4, 12, 'J'));
                        Membre(dc, jambe, 0, -12, 4, 12, bal * 0.6); Membre(dc, jambe, 0, -12, 4, 12, -bal * 0.6);
                        Morceau(dc, M("virobe", Bas(6, 18, 'j', 2, 'J')), -3, -30, 6, 18);
                        Morceau(dc, M("vibras", Plein(5, 4, 'j')), 2, -26, 5, 4);
                        dc.DrawRectangle(Pc(0xBD8B6A), null, new Rect(6, -25.5, 2, 3));
                        Morceau(dc, M("vitete", tVillageois), -4, -40, 8, 10);
                        break;
                    }
                case "golem":
                    {
                        BitmapSource jambe = M("gjambe", Plein(4, 13, 'I')), bras = M("gbras", Plein(4, 26, 'I'));
                        double tend = b.Fleur ? -55 : bal * 0.3;
                        Membre(dc, jambe, -3, -13, 4, 13, bal * 0.5); Membre(dc, jambe, 3, -13, 4, 13, -bal * 0.5);
                        Membre(dc, bras, -1, -28, 4, 26, -bal * 0.3);
                        Morceau(dc, M("gcorps", cGolem), -4, -29, 8, 12);
                        Morceau(dc, M("gtete", tGolem), -4, -39, 8, 10);
                        Membre(dc, bras, 1, -28, 4, 26, tend);
                        if (b.Fleur)
                        {
                            Point main = new Point(1 + Math.Sin(-tend * Math.PI / 180) * 26, -28 + Math.Cos(tend * Math.PI / 180) * 26);
                            dc.DrawLine(Pl(0x3C8A2E, 1, 0.6), main, new Point(main.X, main.Y - 5));
                            dc.DrawRectangle(Pc(0xD82020), null, new Rect(main.X - 1.5, main.Y - 7.5, 3, 3));
                        }
                        break;
                    }
                default: PeindreBete29(dc, b, bal, t); break;
            }
            PeindreTenu(dc, b);
            mcRougit = false;
            dc.Pop(); dc.Pop(); dc.Pop();
            dc.Pop();
            if (b.Echange >= 0) PeindreEchange(dc, b);
            if (b.Dit != null && temps < b.FinDit)
            {
                FormattedText texte = Dessin.Texte(Langue.T(b.Dit), 11 * s, Pc(0x303030), true);
                double haut = b.Sorte == "ghast" ? 226 : b.Sorte == "cheval" ? 118 : b.Sorte == "sorciere" ? 156 : b.Sorte == "chat" ? 52 : b.Sorte == "enderman" ? 162 : b.Sorte == "golem" ? 132 : b.Sorte == "zombie" || b.Sorte == "squelette" || b.Sorte == "villageois" ? 110 : b.Sorte == "poule" ? 56 : b.Sorte == "vache" ? 92 : 80;
                double x = b.X - texte.Width / 2 - 6 * s, y = mcH - b.Haut - haut * s * b.Taille - texte.Height - 6 * s;
                dc.DrawRoundedRectangle(Pc(0xFAF9F5, 0.95), Pl(0xD8D4C8, 1, 1), new Rect(x, y, texte.Width + 12 * s, texte.Height + 4 * s), 6 * s, 6 * s);
                dc.DrawText(texte, new Point(x + 6 * s, y + 2 * s));
            }
        }

        // la fenêtre d'échange du villageois : une émeraude contre un objet
        string mcOffre = "enchanted_book";
        void PeindreEchange(DrawingContext dc, Bete b)
        {
            double f = Borne((temps - b.Echange) * Rythme / 0.3), l = 92 * s * f, h = 30 * s;
            if (l < 4) return;
            var r = new Rect(b.X - l / 2, mcH - 160 * s, l, h);
            dc.DrawRectangle(Pc(0xC6C6C6), Pl(0x373737, 1, 2 * s), r);
            if (f < 1) return;
            foreach (double x in new[] { r.X + 6 * s, r.Right - 26 * s }) dc.DrawRectangle(Pc(0x8B8B8B), Pl(0x373737, 1, 1), new Rect(x, r.Y + 5 * s, 20 * s, 20 * s));
            Article(dc, "emerald", new Rect(r.X + 7 * s, r.Y + 6 * s, 18 * s, 18 * s));
            Article(dc, mcOffre, new Rect(r.Right - 25 * s, r.Y + 6 * s, 18 * s, 18 * s));
            var fleche = new StreamGeometry();
            using (StreamGeometryContext g = fleche.Open())
            {
                double cx = r.X + r.Width / 2, cy = r.Y + h / 2;
                g.BeginFigure(new Point(cx - 12 * s, cy - 3 * s), true, true);
                g.LineTo(new Point(cx + 4 * s, cy - 3 * s), true, false); g.LineTo(new Point(cx + 4 * s, cy - 8 * s), true, false); g.LineTo(new Point(cx + 13 * s, cy), true, false);
                g.LineTo(new Point(cx + 4 * s, cy + 8 * s), true, false); g.LineTo(new Point(cx + 4 * s, cy + 3 * s), true, false); g.LineTo(new Point(cx - 12 * s, cy + 3 * s), true, false);
            }
            dc.DrawGeometry(Pc(0xFFFFFF), Pl(0x373737, 1, 1), fleche);
        }

        // ------------------------------------------------------------ par-dessus lui (dans sa fenêtre)
        void McDessous(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, double t, double ox, double oy) { }
        bool McTracer(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Color couleur, Pen contour, Pen trait, Brush plein, double t, double ox, double oy) { return false; }

        void McDessus(DrawingContext dc, Dessin.Os o, Func<Point, Point> e, Color couleur, Pen contour, Pen trait, Brush plein, double t, double ox, double oy)
        {
            if (mcTenu != null)                                   // ce qu'il tient en main
            {
                Point m = e(o.M1);
                Article(dc, mcTenu, new Rect(m.X - 10 * s, m.Y - 14 * s, 20 * s, 20 * s));
            }
            if (mcXp >= 0)                                        // la barre d'expérience et son niveau, au-dessus de sa tête
            {
                double l = 120 * s, y = Math.Max(30 * s, e(o.Tete).Y - o.Rayon * s - 88 * s), x = ox - l / 2;
                dc.DrawRectangle(Pc(0x202020, 0.85), null, new Rect(x - 1.5 * s, y - 1.5 * s, l + 3 * s, 8 * s));
                dc.DrawRectangle(Pc(0x80FF20), null, new Rect(x, y, l * Borne(mcXp), 5 * s));
                FormattedText n = Dessin.Texte(((int)mcNiveau).ToString(), 13 * s, Pc(0x80FF20), true);
                dc.DrawText(Dessin.Texte(((int)mcNiveau).ToString(), 13 * s, Pc(0x103000), true), new Point(ox - n.Width / 2 + 1.2 * s, y - n.Height - 1 * s + 1.2 * s));
                dc.DrawText(n, new Point(ox - n.Width / 2, y - n.Height - 1 * s));
            }
            switch (tr)
            {
                case "enclume":                                   // elle tombe du ciel… droit sur sa tête
                    {
                        Point tete = e(o.Tete);
                        double sommet = tete.Y - o.Rayon * s, y = -40 * s + (sommet + 40 * s) * Borne(t / 0.55);
                        Enclume(dc, new Rect(tete.X - 24 * s, y - 30 * s, 48 * s, 30 * s));
                        break;
                    }
                case "ecrase":
                    if (t < 1.2) { Point tete = e(o.Tete); Enclume(dc, new Rect(tete.X - 24 * s, tete.Y - o.Rayon * s - 30 * s, 48 * s, 30 * s)); }
                    break;
                case "sable":                                     // le sable lui tombe dessus, bloc après bloc
                    {
                        double c = Cote16, x = e(o.Hanche).X - c / 2;
                        for (int i = 0; i < 3; i++)
                        {
                            double depart = i * 0.45, u = Borne((t - depart) / 0.35), creuse = Borne((t - 3.6 - (2 - i) * 0.35) / 0.25);
                            if (t < depart || creuse >= 1) continue;
                            double y = -c + (oy - c * (i + 1) + c) * u;
                            dc.PushOpacity(1 - creuse);
                            Texture(dc, "block/sand", 0xDBCF9A, new Rect(x, y, c, c));
                            dc.Pop();
                        }
                        break;
                    }
                case "totem":
                    {
                        double u = Borne(t / 0.4), tourne = Math.Cos(t * 7), taille = 70 * s * (0.4 + 0.6 * u) * (t > 1.8 ? Borne(1 - (t - 1.8) / 0.5) : 1);
                        Point c = new Point(ox, oy - 150 * s);
                        dc.PushTransform(new ScaleTransform(tourne, 1, c.X, c.Y));
                        Article(dc, "totem_of_undying", new Rect(c.X - taille / 2, c.Y - taille / 2, taille, taille));
                        dc.Pop();
                        for (int i = 0; i < 14; i++)
                        {
                            double a = t * 4 + i * 0.45, r = (30 + 40 * Alea(i, 1)) * s, hy = oy - (20 + ((t * 80 + i * 13) % 140)) * s;
                            dc.DrawRectangle(Pc(i % 2 == 0 ? 0x5CF06A : 0xF8E050, Borne(1.4 - t / 2)), null, new Rect(ox + Math.Cos(a) * r, hy, 4 * s, 4 * s));
                        }
                        break;
                    }
            }
        }

        void Enclume(DrawingContext dc, Rect r)
        {
            BitmapSource haut = Textures.Lire("block/anvil_top"), cote = Textures.Lire("block/anvil");
            Brush fer = cote != null ? (Brush)new ImageBrush(cote) { TileMode = TileMode.Tile, Viewport = new Rect(0, 0, 16 * U, 16 * U), ViewportUnits = BrushMappingMode.Absolute } : Pc(0x48484C);
            var forme = new StreamGeometry();
            using (StreamGeometryContext g = forme.Open())
            {
                double x = r.X, y = r.Y, w = r.Width, h = r.Height;
                g.BeginFigure(new Point(x, y), true, true);
                g.LineTo(new Point(x + w, y), true, false); g.LineTo(new Point(x + w, y + h * 0.3), true, false); g.LineTo(new Point(x + w * 0.7, y + h * 0.4), true, false);
                g.LineTo(new Point(x + w * 0.7, y + h * 0.75), true, false); g.LineTo(new Point(x + w * 0.85, y + h), true, false); g.LineTo(new Point(x + w * 0.15, y + h), true, false);
                g.LineTo(new Point(x + w * 0.3, y + h * 0.75), true, false); g.LineTo(new Point(x + w * 0.3, y + h * 0.4), true, false); g.LineTo(new Point(x, y + h * 0.3), true, false);
            }
            dc.DrawGeometry(fer, Pl(0x202024, 1, 1.4 * s), forme);
            if (haut == null) dc.DrawRectangle(Pc(0x70707A), null, new Rect(r.X + 2 * s, r.Y + 1.5 * s, r.Width - 4 * s, 3 * s));
        }

        // ------------------------------------------------------------ l'aiguillage
        void McScene(string special)
        {
            bool bete = special.StartsWith("mob:");
            if (!bete && !special.StartsWith("mc:")) { Repos(); return; }
            if (bete && !R.O("creatures")) { Dire("Les créatures sont désactivées (clic droit pour les remettre)", 3.5); Repos(); return; }
            if (DescendreDAbord(() => McScene(special))) return;
            switch (special)
            {
                case "mob:creeper": Creeper(); break;
                case "mob:zombie": Zombie(); break;
                case "mob:squelette": Squelette(); break;
                case "mob:enderman": Enderman(); break;
                case "mob:araignee": Araignee(); break;
                case "mob:slime": Slime(); break;
                case "mob:cochon": Cochon(); break;
                case "mob:vache": Vache(); break;
                case "mob:mouton": Mouton(); break;
                case "mob:poules": Poules(); break;
                case "mob:loup": Loup(); break;
                case "mob:villageois": Villageois(); break;
                case "mob:golem": Golem(); break;
                case "mc:minerai": Minerai(); break;
                case "mc:four": Four(); break;
                case "mc:coffre": Coffre(); break;
                case "mc:lit": Lit(); break;
                case "mc:ble": Ble(); break;
                case "mc:jukebox": Jukebox(); break;
                case "mc:enclume": EnclumeSurLaTete(); break;
                case "mc:gateau": Gateau(); break;
                case "mc:notes": BlocMusical(); break;
                case "mc:cible": Cible(); break;
                case "mc:redstone": Redstone(); break;
                case "mc:xp": Experience(); break;
                case "mc:etabli": Etabli(); break;
                case "mc:totem": Totem(); break;
                case "mc:citrouille": Citrouille(); break;
                case "mc:wagonnet": Wagonnet(); break;
                default: if (!McScene29(special)) Repos(); break;
            }
        }

        // les commandes du bâton qui appellent ces scènes
        bool McCommande(string nom)
        {
            string texte, scene;
            switch (nom)
            {
                case "creeper": texte = "/summon minecraft:creeper ~5 ~ ~"; scene = "mob:creeper"; break;
                case "villageois": texte = "/summon minecraft:villager ~3 ~ ~"; scene = "mob:villageois"; break;
                case "golem": texte = "/summon minecraft:iron_golem ~4 ~ ~"; scene = "mob:golem"; break;
                case "xp": texte = "/xp add @s 30 levels"; scene = "mc:xp"; break;
                default: return false;
            }
            if (scene.StartsWith("mob:") && !R.O("creatures")) { Dire("Les créatures sont désactivées (clic droit pour les remettre)", 3.5); Repos(); return true; }
            Ordonner(texte, () => McScene(scene));
            return true;
        }

        // ------------------------------------------------------------ les créatures
        void Creeper()
        {
            McPlanter(14);
            int sens = CoteLibre(); face = sens;
            Bete c = Faire("creeper", Ici + sens * 380 * s, -sens);
            Dire("Tiens, quelqu'un arrive…", 2.5);
            Jouer(Biblio.MRegarde, double.MaxValue);
            Vers(c, Ici + sens * 64 * s, 80, () =>
            {
                c.Gonfle = 0.001;
                Sons.Jouer("glisse", "sonsAnimations");
                Parle(c, "Tssssss…", 1.5);
                Dire("Un creeper ! Sauve qui peut !", 2);
                AllerVers(ancre.X - sens * 230 * s, Biblio.Course, () => { face = sens; Jouer(Biblio.Oreilles, 30); });
                Plus(1.5, () =>
                {
                    Exploser(c.X, mcH - 30 * s);
                    betes.Remove(c);
                    Jouer(Ou("Tombe à la renverse de surprise", Biblio.Sursaut), 1, () => { Dire("Ouf… il ne m'a pas eu !", 2.5); Repos(); });
                });
            });
        }

        void Zombie()
        {
            McPlanter(10);
            int sens = CoteLibre(); face = sens;
            Bete z = Faire("zombie", Ici + sens * 300 * s, -sens);
            Parle(z, "Grrrr…", 3);
            Dire("Un zombie ! En garde !", 2.5);
            Jouer(Biblio.MGarde, double.MaxValue);
            Vers(z, Ici + sens * 56 * s, 62, () =>
            {
                Jouer(Biblio.MFrappe, 3, () => { Dire("Beurk, de la chair putréfiée…", 2.5); Prendre(); Repos(); });
                for (int i = 0; i < 3; i++) { bool fin = i == 2; Plus(0.3 + 0.5 * i, () => Toucher(z, sens, fin)); }
                Plus(1.7, () => Lacher("rotten_flesh", z.X, mcH - 40 * s));
            });
        }

        void Squelette()
        {
            McPlanter(12, 1200);
            int sens = CoteLibre(); face = sens;
            Bete q = Faire("squelette", Ici + sens * 420 * s, -sens);
            Dire("Un squelette ! Mon bouclier, vite !", 2.5);
            Jouer(Biblio.MBouclier, double.MaxValue);
            Vers(q, Ici + sens * 250 * s, 80, () =>
            {
                for (int i = 0; i < 3; i++)
                    Plus(0.3 + i * 0.9, () =>
                    {
                        Sons.Jouer("lance", "sonsAnimations");
                        grains.Add(new Grain { Sorte = "fleche", X = q.X - sens * 14 * s, Y = mcH - 68 * s, Vx = -sens * 520 * s, Vie = 3, Butee = Ici + sens * 20 * s });
                    });
                Plus(3.3, () =>
                {
                    Dire("À mon tour !", 1.5);
                    AllerVers(decor.Left + q.X - sens * 58 * s, Biblio.Course, () =>
                    {
                        face = sens;
                        Jouer(Biblio.MFrappe, 2, () => { Dire("Un os ! Ça plaira à un loup.", 2.5); Prendre(); Repos(); });
                        Plus(0.3, () => Toucher(q, sens, false, 58));
                        Plus(0.8, () => { Toucher(q, sens, true); Lacher("bone", q.X, mcH - 50 * s); Lacher("arrow", q.X, mcH - 50 * s); });
                    });
                });
            });
        }

        void Enderman()
        {
            McPlanter(11);
            int sens = CoteLibre(); face = sens;
            Bete e = Faire("enderman", Ici + sens * 170 * s, -sens);
            e.Alpha = 0;
            Teleporte(e.X);
            Dire("Un enderman… surtout, ne pas le regarder…", 3);
            Jouer(Biblio.MRegarde, 2, () => Jouer(Biblio.LeveLesYeux, 1, () =>
            {
                e.Colere = true;
                Sons.Jouer("energie", "sonsAnimations");
                Dire("Oups… je l'ai regardé !", 2);
                Plus(0.7, () => { Teleporte(e.X); e.X = Ici + sens * 50 * s; Teleporte(e.X); Sons.Jouer("energie", "sonsAnimations"); });
                Jouer(Biblio.MPeur, 1, () =>
                {
                    Dire("Vite, ma citrouille !", 2);
                    Jouer(Biblio.MCitrouille, 1, () => { Dire("Ouf, la citrouille, ça marche !", 2.5); Repos(); });
                    Plus(0.8, () => e.Colere = false);
                    Plus(1.6, () => { Teleporte(e.X); betes.Remove(e); Sons.Jouer("energie", "sonsAnimations"); });
                });
            }));
        }

        void Teleporte(double x) { for (int i = 0; i < 18; i++) grains.Add(new Grain { Sorte = "violet", X = x + (Alea(i, 7) - 0.5) * 30 * s, Y = mcH - (10 + 140 * Alea(i, 8)) * s, Vie = 0.9 + 0.5 * Alea(i, 9) }); }

        void Araignee()
        {
            McPlanter(9);
            int sens = CoteLibre(); face = sens;
            Bete a = Faire("araignee", Ici + sens * 420 * s, -sens);
            Dire("Une araignée !", 2);
            Jouer(Biblio.MGarde, double.MaxValue);
            Vers(a, Ici + sens * 110 * s, 150, () =>
            {
                a.Vy = 300 * s; a.Haut = 0.01;                    // elle bondit sur lui…
                Vers(a, Ici + sens * 48 * s, 160, null);
                Jouer(Ou("Esquive arrière", Biblio.MPeur), 1, () =>
                {
                    face = sens;
                    Jouer(Biblio.MCoupBas, 2, () => { Dire("Et une toile en moins !", 2.5); Prendre(); Repos(); });
                    Plus(0.32, () => Toucher(a, sens, false, 48));
                    Plus(0.84, () => { Toucher(a, sens, true); Lacher("string", a.X, mcH - 20 * s); });
                });
            });
        }

        void Slime()
        {
            McPlanter(11);
            int sens = CoteLibre(); face = sens;
            Bete m = Faire("slime", Ici + sens * 380 * s, -sens);
            m.Taille = 2; m.Sautille = true;
            Dire("Un gros slime !", 2);
            Jouer(Biblio.MGarde, double.MaxValue);
            Vers(m, Ici + sens * 76 * s, 130, () =>
            {
                Jouer(Biblio.MFrappe, 1, () =>
                {
                    Dire("Il se divise !", 2);
                    Jouer(Biblio.MFrappe, 1, () =>
                    {
                        Dire("Trop mignons… Allez, filez !", 3);
                        foreach (Bete p in betes.Where(x => x.Sorte == "slime")) { p.Vise = p.X + sens * 600 * s; p.Vitesse = 140; p.Arrive = null; }
                        Jouer(Ou("Danse de la joie", Biblio.Danse), 1);
                    });
                    Plus(0.3, () => { foreach (Bete p in betes.Where(x => x.Sorte == "slime" && x.Taille > 0.7).ToList()) Diviser(p, sens); });
                });
                Plus(0.3, () => Diviser(m, sens));
            });
        }

        void Diviser(Bete m, int sens)
        {
            Toucher(m, sens, false);
            betes.Remove(m);
            for (int i = 0; i < 2; i++)
            {
                Bete p = Faire("slime", m.X + (i == 0 ? -10 : 14) * s, -sens);
                p.Taille = m.Taille / 2; p.Sautille = true; p.Vy = 220 * s; p.Haut = 0.01; p.Rouge = 0.2;
                p.Vise = p.X + (i == 0 ? -1 : 1) * 30 * s + sens * 20 * s; p.Vitesse = 120;
            }
            Sons.Jouer("pop", "sonsAnimations");
        }

        void Cochon()
        {
            McPlanter(16, 1300);
            int sens = CoteLibre(); face = sens;
            Bete p = Faire("cochon", Ici + sens * 320 * s, -sens);
            Parle(p, "Groin !", 2);
            Dire("Un cochon ! J'ai une selle…", 2.5);
            Jouer(Biblio.MRegarde, double.MaxValue);
            Vers(p, Ici, 70, () =>
            {
                p.Selle = true; p.Face = -sens;
                Sons.Jouer("pop", "sonsAnimations");
                face = -sens;
                Jouer(Biblio.MSautSur, 1, () =>
                {
                    p.Monte = true; mcTenu = "carrot_on_a_stick";
                    Dire("Hue, cochon !", 2);
                    AllerVers(ancre.X - sens * 300 * s, Biblio.MChevauche, () => AllerVers(ancre.X + sens * 160 * s, Biblio.MChevauche, () =>
                    {
                        Jouer(Biblio.MDescend, 1, () =>
                        {
                            p.Monte = false; mcTenu = null;
                            Parle(p, "Groin !", 1.5);
                            Vers(p, p.X + sens * 500 * s, 70, null);
                            Dire("Quelle balade !", 2.5);
                            Repos();
                        });
                    }));
                });
            });
        }

        void Vache()
        {
            McPlanter(12);
            int sens = CoteLibre(); face = sens;
            Bete v = Faire("vache", Ici + sens * 330 * s, -sens);
            Parle(v, "Meuh !", 2);
            Jouer(Biblio.MRegarde, double.MaxValue);
            Vers(v, Ici + sens * 44 * s, 70, () =>
            {
                v.Face = -sens;
                mcTenu = "bucket";
                Dire("Un peu de lait, s'il te plaît…", 2.2);
                Jouer(Biblio.MAccroupi, 1, () =>
                {
                    mcTenu = "milk_bucket";
                    Jouer(Biblio.MBoit, 1, () =>
                    {
                        mcTenu = null;
                        Dire("Du bon lait frais !", 2.5);
                        Parle(v, "Meuh !", 1.5);
                        Vers(v, v.X + sens * 500 * s, 60, null);
                        Repos();
                    });
                });
                for (int i = 0; i < 6; i++) Plus(0.6 + i * 0.3, () => grains.Add(new Grain { Sorte = "lait", X = v.X - v.Face * 4 * U, Y = mcH - 12 * U, Pesant = 0.6, Vie = 0.5 }));
            });
        }

        void Mouton()
        {
            McPlanter(14);
            int sens = CoteLibre(); face = sens;
            int[] laines = { 0xF2F2F2, 0xF2F2F2, 0xF2F2F2, 0xF2F2F2, 0x1E1E22, 0x8A8A8A, 0xF29EB4, 0x8A5A32, 0x6AA8E8 };
            Bete m = Faire("mouton", Ici + sens * 320 * s, -sens);
            m.Teinte = laines[hasard.Next(laines.Length)];
            Parle(m, "Bêêê !", 2);
            Jouer(Biblio.MRegarde, double.MaxValue);
            Vers(m, Ici + sens * 46 * s, 60, () =>
            {
                m.Face = -sens; mcTenu = "shears";
                Dire("Une petite coupe ?", 2);
                Jouer(Biblio.MAccroupi, 1, () =>
                {
                    mcTenu = null;
                    Dire("De la laine toute douce !", 2.5);
                    Prendre();
                    Jouer(Biblio.MRegarde, 2, () =>
                    {
                        m.Tondu = false; Sons.Jouer("pop", "sonsAnimations");
                        Dire("Elle a déjà repoussé !", 2.5);
                        Vers(m, m.X + sens * 500 * s, 50, null);
                        Jouer(Ou("Tombe à la renverse de surprise", Biblio.Sursaut), 1);
                    });
                });
                for (int i = 0; i < 3; i++) Plus(0.5 + i * 0.5, () => Sons.Jouer("swish", "sonsAnimations"));
                Plus(1.4, () =>
                {
                    m.Tondu = true; Parle(m, "Bêêê ?", 1.5);
                    string laine = "laine:" + m.Teinte.ToString("X6");
                    for (int i = 0; i < 3; i++) Lacher(laine, m.X, mcH - 50 * s);
                });
            });
        }

        void Poules()
        {
            McPlanter(13);
            int sens = CoteLibre(); face = sens;
            var poules = new List<Bete>();
            for (int i = 0; i < 3; i++)
            {
                Bete p = Faire("poule", Ici + sens * (300 + 40 * i) * s, -sens);
                poules.Add(p);
                double but = Ici + sens * (50 + 26 * i) * s;
                Bete moi = p;
                Vers(p, but, 75, () => { moi.Maison = moi.X; moi.Erre = true; });
            }
            Dire("Petit, petit, petit !", 2.5);
            mcTenu = "wheat_seeds";
            Jouer(Biblio.MRegarde, 2, () => Jouer(Biblio.MAccroupi, 1, () =>
            {
                mcTenu = null;
                Bete mere = poules[0];
                Lacher("egg", mere.X, mcH - 20 * s);
                Dire("Un œuf !", 2);
                Jouer(Biblio.MRegarde, 2, () =>
                {
                    Butin oeuf = butins.FirstOrDefault(b => b.Item == "egg");
                    double x = oeuf != null ? oeuf.X : mere.X;
                    butins.Remove(oeuf);
                    Bete poussin = Faire("poule", x, -sens);
                    poussin.Taille = 0.55; poussin.Maison = x; poussin.Erre = true;
                    Sons.Jouer("pop", "sonsAnimations");
                    Fumee(x, mcH - 8 * s, 3, 0xF4F4F4);
                    Dire("Un poussin !", 2.5);
                    Jouer(Ou("Saute de joie, bras en V", Biblio.SautPoing), 1);
                });
            }));
            Plus(3.8, () => { foreach (Bete p in poules.Take(2)) grains.Add(new Grain { Sorte = "coeur", X = p.X, Y = mcH - 40 * s, Vie = 1.4 }); });
        }

        void Loup()
        {
            McPlanter(16, 1300);
            int sens = CoteLibre(); face = sens;
            Bete w = Faire("loup", Ici + sens * 360 * s, -sens);
            Dire("Un loup… gentil, le loup…", 2.5);
            mcTenu = "bone";
            Jouer(Biblio.MRegarde, double.MaxValue);
            Vers(w, Ici + sens * 60 * s, 100, () =>
            {
                w.Assis = true;
                Jouer(Biblio.MTend, 1, () =>
                {
                    grains.Add(new Grain { Sorte = "rate", X = w.X, Y = mcH - 40 * s, Vie = 1.2 });
                    Dire("Raté… encore un os !", 2);
                    Jouer(Biblio.MTend, 1, () =>
                    {
                        mcTenu = null;
                        w.Collier = true; w.Assis = false;
                        for (int i = 0; i < 3; i++) grains.Add(new Grain { Sorte = "coeur", X = w.X + (i - 1) * 10 * s, Y = mcH - (40 + 8 * i) * s, Vie = 1.5 });
                        Sons.Jouer("tada", "sonsAnimations");
                        Dire("Mon nouveau compagnon !", 2.5);
                        w.Suit = true; w.Vitesse = 110;
                        AllerVers(ancre.X - sens * 260 * s, Biblio.Marche, () =>
                        {
                            w.Suit = false; w.Assis = true;
                            face = sens;
                            Jouer(Ou("Danse de la joie", Biblio.Danse), 1);
                        });
                    });
                });
            });
        }

        void Villageois()
        {
            McPlanter(14);
            int sens = CoteLibre(); face = sens;
            Bete v = Faire("villageois", Ici + sens * 320 * s, -sens);
            string[] offres = { "enchanted_book", "bread", "golden_apple" };
            mcOffre = offres[hasard.Next(offres.Length)];
            Parle(v, "Hrmm ?", 2);
            Jouer(Biblio.MRegarde, double.MaxValue);
            Vers(v, Ici + sens * 62 * s, 60, () =>
            {
                mcTenu = "emerald";
                Dire("Une émeraude contre ça ?", 2.5);
                v.Echange = temps;
                Jouer(Biblio.MTend, 1, () =>
                {
                    mcTenu = null; v.Echange = -1;
                    Parle(v, "Hrmm !", 1.5);
                    for (int i = 0; i < 6; i++) grains.Add(new Grain { Sorte = "vert", X = v.X + (Alea(i, 2) - 0.5) * 30 * s, Y = mcH - (90 + 30 * Alea(i, 3)) * s, Vie = 1.2 });
                    Lacher(mcOffre, v.X, mcH - 60 * s);
                    Plus(0.6, Prendre);
                    Plus(1.0, () => mcTenu = mcOffre);
                    Jouer(Biblio.MRegarde, 1, () => Jouer(Biblio.MLeve, 1, () =>
                    {
                        mcTenu = null;
                        Dire("Bonne affaire !", 2.5);
                        Vers(v, v.X + sens * 500 * s, 60, null);
                        Repos();
                    }));
                });
            });
        }

        void Golem()
        {
            McPlanter(15);
            int sens = CoteLibre(); face = sens;
            Bete g = Faire("golem", Ici + sens * 300 * s, -sens);
            Dire("Un golem de fer ! Il est énorme…", 2.5);
            Jouer(Biblio.MPeur, 1, () => Jouer(Biblio.MRegarde, double.MaxValue));
            Vers(g, Ici + sens * 70 * s, 50, () =>
            {
                g.Fleur = true;
                Jouer(Biblio.MTend, 1, () =>
                {
                    g.Fleur = false; mcTenu = "poppy";
                    for (int i = 0; i < 3; i++) grains.Add(new Grain { Sorte = "coeur", X = g.X + (i - 1) * 12 * s, Y = mcH - (120 + 8 * i) * s, Vie = 1.6 });
                    Sons.Jouer("tada", "sonsAnimations");
                    Dire("Une fleur ! Merci, gros golem !", 2.5);
                    Jouer(Biblio.MLeve, 1, () => { mcTenu = null; Vers(g, g.X + sens * 500 * s, 45, null); Repos(); });
                });
            });
        }

        // ------------------------------------------------------------ les blocs
        static readonly string[] orePixels = { "xxxxxxxx", "xooxxxxx", "xooxxoxx", "xxxxxoox", "xxoxxxxx", "xooxxxox", "xxxxxoox", "xxxxxxxx" };
        void Minerai()
        {
            McPlanter(8);
            string[][] minerais =
            {
                new[] { "diamond_ore", "diamond", "5DECF5", "Des diamants !" }, new[] { "iron_ore", "raw_iron", "D8AF93", "Du fer !" },
                new[] { "gold_ore", "raw_gold", "F8D040", "De l'or !" }, new[] { "emerald_ore", "emerald", "2ECC5A", "Une émeraude !" },
                new[] { "redstone_ore", "redstone", "E0201C", "De la redstone !" }, new[] { "lapis_ore", "lapis_lazuli", "2A50C8", "Du lapis !" },
                new[] { "coal_ore", "coal", "2A2A2A", "Du charbon…" },
            };
            string[] m = minerais[hasard.Next(minerais.Length)];
            int teinte = int.Parse(m[2], System.Globalization.NumberStyles.HexNumber);
            Cube bloc = Devant("block/" + m[0], 0x8A8A8A, 22, (dc, r, c) =>
            {
                BitmapSource tex = Textures.Lire("block/" + m[0]);
                if (tex != null) dc.DrawImage(tex, r); else dc.DrawImage(Peau("ore" + m[2], orePixels, x => x == 'x' ? 0x8A8A8A : teinte), r);
            });
            Dire("Voyons ce qu'il y a là-dedans…", 2);
            Anim pioche = Biblio.MPioche;
            Jouer(pioche, Cycles(pioche, 2.7), () => Jouer(Biblio.MRegarde, 1, () =>
            {
                Prendre();
                Dire(m[3], 2.5);
                Jouer(Ou("Saute de joie, bras en V", Biblio.SautPoing), 1);
            }));
            for (int i = 0; i < 10; i++) { int k = i; Plus(0.27 * (i + 1), () => bloc.Fissure = k); }
            Plus(2.75, () =>
            {
                cubes.Remove(bloc);
                Point c = Centre(bloc);
                for (int i = 0; i < 10; i++) grains.Add(new Grain { Sorte = "eclat", X = c.X, Y = c.Y, Vx = (Alea(i, 5) - 0.5) * 240 * s, Vy = -(100 + 140 * Alea(i, 6)) * s, Pesant = 1, Vie = 0.9, Teinte = i % 3 == 0 ? teinte : 0x8A8A8A });
                Lacher(m[1], c.X, c.Y);
            });
        }

        void Four()
        {
            McPlanter(11);
            bool allume = false;
            Cube four = Devant("block/furnace_front", 0x7A7A7A, 22, (dc, r, c) =>
            {
                BitmapSource tex = Textures.Lire(allume ? "block/furnace_front_on" : "block/furnace_front");
                if (tex != null) dc.DrawImage(tex, r);
                else
                {
                    dc.DrawImage(Peau("repli7A7A7A", Plein(8, 8, 'x'), x => 0x7A7A7A), r);
                    dc.DrawRectangle(Pc(allume ? 0xFF9A20 : 0x202020), null, new Rect(r.X + r.Width * 0.25, r.Y + r.Height * 0.55, r.Width * 0.5, r.Height * 0.25));
                }
                if (allume) dc.DrawEllipse(Pc(0xFFA030, 0.18 + 0.06 * Math.Sin(temps * 9)), null, new Point(r.X + r.Width / 2, r.Y + r.Height * 0.68), r.Width * 0.6, r.Height * 0.4);
            });
            mcTenu = "beef";
            Dire("Un steak cru… au four !", 2.5);
            Jouer(Biblio.MTend, 1, () =>
            {
                mcTenu = null; allume = true;
                Sons.Jouer("energie", "sonsAnimations");
                for (int i = 0; i < 10; i++) { int k = i; Plus(i * 0.3, () => { Point c = Centre(four); grains.Add(new Grain { Sorte = "fumee", X = c.X + (Alea(k, 1) - 0.5) * 20 * s, Y = four.Y - four.Cote, Vy = -40 * s, Vie = 1, Taille = 4, Teinte = 0xB8B8B8 }); }); }
                Jouer(Biblio.MRegarde, 2, () =>
                {
                    allume = false;
                    Point c = Centre(four);
                    Lacher("cooked_beef", c.X, c.Y);
                    Plus(0.6, Prendre);
                    Plus(1.0, () => mcTenu = "cooked_beef");
                    Jouer(Biblio.MRegarde, 1, () => Jouer(Biblio.MMange, 1, () => { mcTenu = null; Dire("Miam, un bon steak !", 2.5); Repos(); }));
                });
            });
        }

        void Coffre()
        {
            McPlanter(8);
            double ouvert = -1;
            Devant(null, 0, 26, (dc, r, c) =>
            {
                double k = ouvert < 0 ? 0 : Doux((temps - ouvert) * Rythme / 0.5);
                var caisse = new Rect(r.X + r.Width * 0.06, r.Y + r.Height * 0.38, r.Width * 0.88, r.Height * 0.62);
                if (k > 0)                                       // la lumière du trésor
                {
                    var lueur = new RadialGradientBrush(Rvb(0xFFE070, 0.75 * k), Rvb(0xFFE070, 0));
                    dc.DrawEllipse(lueur, null, new Point(r.X + r.Width / 2, caisse.Y), r.Width * 1.1, r.Height * 0.9);
                }
                dc.DrawRectangle(Pc(0x9A6A30), Pl(0x3A2610, 1, 2 * s), caisse);
                dc.DrawLine(Pl(0x5A3A18, 1, 1.5 * s), new Point(caisse.X, caisse.Y + caisse.Height * 0.45), new Point(caisse.Right, caisse.Y + caisse.Height * 0.45));
                dc.PushTransform(new RotateTransform(-105 * k * face, face > 0 ? caisse.X : caisse.Right, caisse.Y));
                var couvercle = new Rect(caisse.X, caisse.Y - r.Height * 0.24, caisse.Width, r.Height * 0.24);
                dc.DrawRectangle(Pc(0xA87438), Pl(0x3A2610, 1, 2 * s), couvercle);
                dc.DrawRectangle(Pc(0xC8C8C8), Pl(0x404040, 1, 1), new Rect(couvercle.X + couvercle.Width / 2 - 3 * s, couvercle.Bottom - 4 * s, 6 * s, 7 * s));
                dc.Pop();
            });
            Dire("Un coffre !", 2);
            Jouer(Biblio.MAccroupi, 1, () =>
            {
                Dire("Un trésor !", 2.5);
                Plus(1.2, Prendre);
                Jouer(Ou("Saute de joie, bras en V", Biblio.SautPoing), 1, () => Jouer(Ou("Danse de la joie", Biblio.Danse), 1));
            });
            Plus(0.9, () =>
            {
                ouvert = temps;
                Sons.Jouer("tada", "sonsAnimations");
                string[] tresors = { "gold_ingot", "diamond", "golden_apple", "emerald", "enchanted_book", "iron_ingot" };
                Cube c = cubes[0];
                for (int i = 0; i < 3; i++) { string t = tresors[hasard.Next(tresors.Length)]; Plus(0.3 + i * 0.25, () => Lacher(t, Centre(c).X, c.Y - c.Cote)); }
                for (int i = 0; i < 8; i++) grains.Add(new Grain { Sorte = "etincelle", X = Centre(c).X, Y = c.Y - c.Cote * 0.7, Vx = (Alea(i, 1) - 0.5) * 120 * s, Vy = -(80 + 80 * Alea(i, 2)) * s, Vie = 1, Teinte = 0xFFE860 });
            });
        }

        void Lit()
        {
            McPlanter(10);
            Anim dodo = Ou("Dort dans un lit", Biblio.MCouche);
            Dire("Bonne nuit !", 2);
            mcNuit = 0.0001;
            Jouer(dodo, Cycles(dodo, 6.4), () =>
            {
                Dire("Bien dormi !", 2.5);
                Jouer(Ou("Révérence profonde", Biblio.Admire), 1, Repos);
            });
            for (int i = 0; i < 30; i++) { double k = i / 30.0; Plus(k * 1.5, () => mcNuit = Math.Max(0.001, k)); }
            for (int i = 0; i < 6; i++) Plus(1.6 + i * 0.6, () => grains.Add(new Grain { Sorte = "zzz", X = Ici + face * 34 * s, Y = mcH - 40 * s, Vie = 1.5 }));
            for (int i = 0; i < 30; i++) { double k = i / 30.0; Plus(5.2 + k * 1.2, () => mcNuit = -(1 - k) - 0.0001); }
            Plus(7.4, () => mcNuit = 0);
        }

        void Ble()
        {
            McPlanter(12);
            var champ = new List<Cube>();
            int stade = -1;
            for (int i = 0; i < 3; i++)
            {
                double c = Cote16, g = face > 0 ? Ici + 20 * s + i * c : Ici - 20 * s - (i + 1) * c;
                champ.Add(Poser("block/farmland", 0x6A4628, g, mcH, c, (dc, r, cube) =>
                {
                    var terre = new Rect(r.X, r.Bottom - r.Height * 15 / 16, r.Width, r.Height * 15 / 16);
                    BitmapSource tex = Textures.Lire("block/farmland_moist") ?? Textures.Lire("block/dirt");
                    if (tex != null) dc.DrawImage(tex, terre); else dc.DrawImage(Peau("repli6A4628", Plein(8, 8, 'x'), x => 0x5A3A20), terre);
                    if (stade < 0) return;
                    var plante = new Rect(r.X, terre.Y - r.Height, r.Width, r.Height);
                    BitmapSource ble = Textures.Lire("block/wheat_stage" + stade);
                    if (ble != null) dc.DrawImage(ble, plante);
                    else
                        for (int j = 0; j < 5; j++)
                        {
                            double x = plante.X + plante.Width * (0.15 + 0.17 * j), hauteur = plante.Height * (0.15 + 0.11 * stade);
                            dc.DrawLine(Pl(stade == 7 ? 0xD8B84A : 0x5CA838, 1, 2 * s), new Point(x, terre.Y), new Point(x, terre.Y - hauteur));
                        }
                }));
            }
            mcTenu = "wheat_seeds";
            Dire("Je plante du blé…", 2);
            Jouer(Biblio.MPlante, 1, () =>
            {
                mcTenu = "bone_meal";
                stade = 0;
                Dire("Un peu de poudre d'os…", 2);
                for (int k = 1; k <= 7; k++) { int n = k; Plus(n * 0.4, () => { stade = n; foreach (Cube c in champ) Semer("vert", Centre(c).X, c.Y - c.Cote * 0.6, 2, 0, 30, 0.6); }); }
                Jouer(Biblio.MRegarde, 2, () =>
                {
                    mcTenu = null;
                    Jouer(Biblio.MPlante, 1, () =>
                    {
                        Prendre();
                        Plus(0.8, () => mcTenu = "bread");
                        Dire("Et hop, du pain !", 2.5);
                        Jouer(Biblio.MRegarde, 1, () => Jouer(Biblio.MMange, 1, () => { mcTenu = null; Repos(); }));
                    });
                    Plus(0.6, () => { stade = 0; foreach (Cube c in champ) Lacher("wheat", Centre(c).X, c.Y - c.Cote); });
                });
            });
        }

        void Jukebox()
        {
            McPlanter(12);
            bool joue = false;
            Cube boite = Devant("block/jukebox_side", 0x6A4430, 24, (dc, r, c) =>
            {
                BitmapSource tex = Textures.Lire("block/jukebox_side");
                if (tex != null) dc.DrawImage(tex, r); else { dc.DrawImage(Peau("repli6A4430", Plein(8, 8, 'x'), x => 0x6A4430), r); dc.DrawRectangle(Pc(0x2A1A10), null, new Rect(r.X, r.Y, r.Width, r.Height * 0.12)); }
            });
            mcTenu = "music_disc_cat";
            Dire("Un peu de musique !", 2);
            Jouer(Biblio.MTend, 1, () =>
            {
                mcTenu = null; joue = true;
                int[] teintes = { 0x5CE15C, 0xFFD54F, 0xFF6FA8, 0x5CC8FF, 0xC07CFF, 0xFF8A3C };
                for (int i = 0; i < 18; i++) { int k = i; Plus(i * 0.4, () => { if (!joue) return; Point c = Centre(boite); grains.Add(new Grain { Sorte = "note", X = c.X, Y = boite.Y - boite.Cote, Vie = 1.6, Teinte = teintes[k % teintes.Length] }); if (k % 2 == 0) Sons.Jouer("note", "sonsAnimations"); }); }
                Anim danse = UneDanse();
                Jouer(danse, Cycles(danse, 7), () =>
                {
                    joue = false;
                    Point c = Centre(boite);
                    Lacher("music_disc_cat", c.X, c.Y - boite.Cote / 2);
                    Dire("Quelle musique !", 2.5);
                    Plus(0.8, Prendre);
                    Jouer(Ou("Révérence profonde", Biblio.Admire), 1);
                });
            });
        }

        void EnclumeSurLaTete()
        {
            McPlanter(8);
            Dire("Hein ? Qu'est-ce que…", 1.5);
            Jouer(Biblio.LeveLesYeux, 1, () =>
            {
                Tr("enclume", 0.56);
                Plus(0.55, () =>
                {
                    Sons.Jouer("coup", "sonsAnimations"); Sons.Jouer("atterrit", "sonsAnimations");
                    Tr("ecrase", 2.4);
                    Plus(1.2, () =>
                    {
                        double c = Cote16, g = face > 0 ? Ici + 16 * s : Ici - 16 * s - c;
                        Poser(null, 0, g, mcH, c, (dc, r, cube) => Enclume(dc, new Rect(r.X, r.Bottom - r.Height * 0.62, r.Width, r.Height * 0.62)));
                        Fumee(Ici + face * 30 * s, mcH - 6 * s, 4);
                    });
                    Plus(2.4, () =>
                    {
                        Tr("etoiles", 2.6);
                        Dire("Aïe… qui a lancé ça ?", 2.5);
                        Anim etourdi = Ou("Tourne de l'œil, tout étourdi", Biblio.Sursaut);
                        Jouer(etourdi, Cycles(etourdi, 2.6));
                    });
                });
                Jouer(Biblio.MRegarde, 2);
            });
        }

        void Gateau()
        {
            McPlanter(9);
            int parts = 0;
            Devant("block/cake_side", 0xF4F0E8, 18, (dc, r, c) =>
            {
                double reste = (14 - 2 * parts) / 16.0, haut = r.Height * 0.5;
                var gateau = new Rect(r.X + r.Width / 16, r.Bottom - haut, r.Width * reste, haut);
                if (face < 0) gateau.X = r.Right - r.Width / 16 - gateau.Width;
                BitmapSource cote = Textures.Lire("block/cake_side");
                if (cote != null) dc.DrawImage(cote, new Rect(gateau.X, r.Y, gateau.Width, r.Height)); // la texture : la moitié basse est le gâteau
                else
                {
                    dc.DrawRectangle(Pc(0xC07840), null, gateau);
                    dc.DrawRectangle(Pc(0xF8F8F8), null, new Rect(gateau.X, gateau.Y, gateau.Width, haut * 0.35));
                    for (int i = 0; i < 3; i++) dc.DrawRectangle(Pc(0xE02020), null, new Rect(gateau.X + gateau.Width * (0.2 + 0.3 * i), gateau.Y - 2 * s, 3 * s, 3 * s));
                }
            });
            Dire("Un gâteau ! Miam !", 2);
            Jouer(Biblio.MMangeBas, 2, () => { parts = 1; Coeur(); Jouer(Biblio.MMangeBas, 2, () => { parts = 2; Coeur(); Jouer(Biblio.MMangeBas, 2, () =>
            {
                parts = 3; Coeur();
                Dire("Délicieux ! J'en garde pour plus tard.", 2.5);
                Jouer(Ou("Danse de la joie", Biblio.Danse), 2);
            }); }); });
        }
        void Coeur() { grains.Add(new Grain { Sorte = "coeur", X = Ici, Y = mcH - 90 * s, Vie = 1.2 }); Sons.Jouer("pop", "sonsAnimations"); }

        void BlocMusical()
        {
            McPlanter(7);
            Cube bloc = Devant("block/note_block", 0x6A4430, 20);
            Dire("Do, ré, mi…", 2);
            int[] teintes = { 0x5CE15C, 0xB4E040, 0xFFD54F, 0xFF8A3C, 0xFF5C8A, 0xC07CFF, 0x5CC8FF };
            Jouer(Biblio.MTape, 7, () => { Dire("Je suis un musicien !", 2.5); Jouer(Ou("Révérence profonde", Biblio.Admire), 1); });
            for (int i = 0; i < 7; i++) { int k = i; Plus(0.24 + i * 0.4, () => { Point c = Centre(bloc); grains.Add(new Grain { Sorte = "note", X = c.X, Y = bloc.Y - bloc.Cote, Vie = 1.4, Teinte = teintes[k] }); Sons.Jouer("note", "sonsAnimations"); }); }
        }

        void Cible()
        {
            McPlanter(7);
            double c = Cote16, x = face > 0 ? Ici + 230 * s : Ici - 230 * s - c;
            Cube cible = Poser("block/target_side", 0xE8E0D0, x, mcH, c, (dc, r, cube) =>
            {
                BitmapSource tex = Textures.Lire("block/target_side");
                if (tex != null) { dc.DrawImage(tex, r); return; }
                dc.DrawRectangle(Pc(0xEDE6D6), null, r);
                foreach (double k in new[] { 0.42, 0.26, 0.1 }) dc.DrawEllipse(Pc(k > 0.3 ? 0xD02020 : k > 0.2 ? 0xEDE6D6 : 0xD02020), null, new Point(r.X + r.Width / 2, r.Y + r.Height / 2), r.Width * k, r.Height * k);
            });
            Sons.Jouer("pop", "sonsAnimations");
            Dire("Une cible ! Visons le milieu…", 2.5);
            Jouer(Biblio.MTire, 2, () => { Dire("Dans le mille !", 2.5); Jouer(Ou("Saute de joie, bras en V", Biblio.SautPoing), 1); });
            for (int i = 0; i < 2; i++)
            {
                int k = i;
                Plus(1.0 + i * 1.4, () =>
                {
                    Sons.Jouer("lance", "sonsAnimations");
                    double x0 = Ici + face * 26 * s, y0 = mcH - 66 * s, vx = face * 620 * s;
                    double bx = face > 0 ? cible.X + 3 * s : cible.X + cible.Cote - 3 * s, by = mcH - cible.Cote * (k == 0 ? 0.56 : 0.42);
                    grains.Add(new Grain { Sorte = "planter", X = x0, Y = y0, Vx = vx, Vy = (by - y0) / Math.Max(0.05, Math.Abs(bx - x0) / Math.Abs(vx)), Vie = 4.5, Butee = bx });
                });
            }
        }

        void Redstone()
        {
            McPlanter(10);
            double c = Cote16, allume = -1, eteint = -1;
            Func<double> courant = () => allume < 0 ? 0 : Borne((temps - allume) * Rythme / 0.5) * (eteint > allume ? 1 - Borne((temps - eteint) * Rythme / 0.2) : 1);
            double g0 = face > 0 ? Ici + 18 * s : Ici - 18 * s - c;
            Poser(null, 0, g0, mcH, c, (dc, r, cube) =>             // le levier, sur une dalle de pierre
            {
                dc.DrawRectangle(Pc(0x8A8A8A), Pl(0x505050, 1, 1), new Rect(r.X + r.Width * 0.3, r.Bottom - r.Height * 0.2, r.Width * 0.4, r.Height * 0.2));
                double a = (courant() > 0.5 ? 40 : -40) * face * Math.PI / 180;
                var pied = new Point(r.X + r.Width / 2, r.Bottom - r.Height * 0.2);
                dc.DrawLine(Pl(0x8B5A2B, 1, 3.5 * s), pied, new Point(pied.X + Math.Sin(a) * r.Height * 0.5, pied.Y - Math.Cos(a) * r.Height * 0.5));
            });
            for (int i = 1; i <= 3; i++)
            {
                int k = i;
                double g = face > 0 ? g0 + i * c : g0 - i * c;
                Poser(null, 0, g, mcH, c, (dc, r, cube) =>
                {
                    double p = courant(), pas = Borne(p * 4 - k + 1);
                    dc.DrawRectangle(Pc(pas > 0.5 ? 0xFF2A1A : 0x6A0A0A), null, new Rect(r.X, r.Bottom - 3 * s, r.Width, 3 * s));
                    if (pas > 0.5) dc.DrawRectangle(Pc(0xFF4020, 0.25), null, new Rect(r.X, r.Bottom - 9 * s, r.Width, 9 * s));
                });
            }
            double gl = face > 0 ? g0 + 4 * c : g0 - 4 * c;
            Poser("block/redstone_lamp", 0x8A5A2A, gl, mcH, c, (dc, r, cube) =>
            {
                bool on = courant() > 0.95;
                BitmapSource tex = Textures.Lire(on ? "block/redstone_lamp_on" : "block/redstone_lamp");
                if (tex != null) dc.DrawImage(tex, r); else { dc.DrawRectangle(Pc(on ? 0xF8C860 : 0x6A4420), Pl(0x3A2410, 1, 1.5 * s), r); }
                if (on) dc.DrawEllipse(new RadialGradientBrush(Rvb(0xFFE890, 0.55), Rvb(0xFFE890, 0)), null, new Point(r.X + r.Width / 2, r.Y + r.Height / 2), r.Width * 1.2, r.Height * 1.2);
            });
            Dire("Un circuit de redstone…", 2);
            Jouer(Biblio.MLevier, 1, () =>
            {
                Dire("Lumière !", 1.5);
                Jouer(Biblio.MRegarde, 1, () => Jouer(Biblio.MLevier, 1, () => Jouer(Biblio.MRegarde, 1, () => Jouer(Biblio.MLevier, 1, () =>
                {
                    Dire("Je suis un ingénieur de la redstone !", 2.5);
                    Jouer(Ou("Révérence profonde", Biblio.Admire), 1);
                }))));
                Plus(1.95, () => { eteint = temps; Sons.Jouer("coup", "sonsAnimations"); });
                Plus(3.7, () => { allume = temps; eteint = -1; Sons.Jouer("coup", "sonsAnimations"); });
            });
            Plus(0.35, () => { allume = temps; Sons.Jouer("coup", "sonsAnimations"); });
        }

        void Experience()
        {
            McPlanter(10);
            mcXp = 0; mcNiveau = 27;
            Dire("De l'expérience !", 2);
            for (int i = 0; i < 16; i++)
            {
                double a = Math.PI * (1.1 + 0.8 * Alea(i, 1)), d = (150 + 130 * Alea(i, 2)) * s;
                double x = Ici + Math.Cos(a) * d, y = mcH - 20 * s + Math.Sin(a) * d * 0.5;
                int k = i;
                Plus(i * 0.15, () => grains.Add(new Grain { Sorte = "xp", X = x, Y = Math.Min(mcH - 8 * s, y), Vx = (Alea(k, 3) - 0.5) * 200 * s, Vy = -160 * s, Vie = 6 }));
            }
            for (int i = 1; i <= 3; i++) { int n = i; Plus(1.2 * i, () => { mcNiveau = 27 + n; mcXp = 0.05; Sons.Jouer("note", "sonsAnimations"); }); }
            Jouer(Biblio.MRegarde, 3, () =>
            {
                Sons.Jouer("tada", "sonsAnimations");
                mcXp = 1; mcNiveau = 30;
                Dire("Niveau 30 ! Je vais pouvoir enchanter.", 3);
                Jouer(Biblio.MLeve, 1, () => Jouer(Ou("Danse de la joie", Biblio.Danse), 1, () => { mcXp = -1; Repos(); }));
            });
        }

        void Etabli()
        {
            McPlanter(8);
            int poses = 0; bool fini = false;
            Cube table = Devant("block/crafting_table_front", 0x9A6A3A, 22);
            Poser(null, 0, table.X + table.Cote / 2 - 60 * s, table.Y - table.Cote - 34 * s, 0.01, (dc, r, c) =>     // la grille de fabrication
            {
                double u = 24 * s, x0 = table.X + table.Cote / 2 + face * 40 * s - 63 * s, y0 = mcH - 280 * s;
                dc.DrawRectangle(Pc(0xC6C6C6), Pl(0x373737, 1, 2 * s), new Rect(x0 - 6 * s, y0 - 6 * s, 3 * u + 54 * s, 3 * u + 12 * s));
                string[] grille = { "diamond", "diamond", "diamond", null, "stick", null, null, "stick", null };
                for (int i = 0; i < 9; i++)
                {
                    var r2 = new Rect(x0 + i % 3 * u, y0 + i / 3 * u, u - 2 * s, u - 2 * s);
                    dc.DrawRectangle(Pc(0x8B8B8B), Pl(0x373737, 1, 1), r2);
                    int ordre = Array.IndexOf(new[] { 0, 1, 2, 4, 7 }, i);
                    if (grille[i] != null && ordre >= 0 && ordre < poses) Article(dc, grille[i], new Rect(r2.X + 2 * s, r2.Y + 2 * s, u - 6 * s, u - 6 * s));
                }
                var res = new Rect(x0 + 3 * u + 18 * s, y0 + u - 4 * s, u + 4 * s, u + 4 * s);
                dc.DrawRectangle(Pc(0x8B8B8B), Pl(0x373737, 1, 1), res);
                if (poses >= 5 && !fini) Article(dc, "diamond_pickaxe", new Rect(res.X + 3 * s, res.Y + 3 * s, u - 2 * s, u - 2 * s));
            });
            Dire("Trois diamants, deux bâtons…", 2.5);
            for (int i = 1; i <= 5; i++) { int n = i; Plus(0.3 + 0.45 * n, () => { poses = n; Sons.Jouer("pop", "sonsAnimations"); }); }
            Jouer(Biblio.MTend, 2, () =>
            {
                fini = true;
                cubes.RemoveAt(cubes.Count - 1);
                Sons.Jouer("tada", "sonsAnimations");
                Dire("Une pioche en diamant !", 2.5);
                var leve = Faite("Brandit sa pioche", Biblio.MLeve.Duree, x => Biblio.MLeve.Pose(x / Biblio.MLeve.Duree));
                leve.Objet = "piochemain";
                Jouer(leve, 1, () => Jouer(Ou("Saute de joie, bras en V", Biblio.SautPoing), 1));
            });
        }

        void Totem()
        {
            McPlanter(9);
            int sens = CoteLibre(); face = sens;
            Dire("Quelle belle journée…", 2);
            Jouer(Biblio.MRegarde, double.MaxValue);
            Plus(1.0, () =>
            {
                Sons.Jouer("lance", "sonsAnimations");
                grains.Add(new Grain { Sorte = "fleche", X = Ici + sens * 520 * s, Y = mcH - 70 * s, Vx = -sens * 700 * s, Vie = 2, Butee = Ici + sens * 4 * s });
            });
            Plus(1.75, () =>
            {
                Sons.Jouer("aie", "sonsAnimations");
                Dire("Aïe !", 1.2);
                Jouer(Biblio.MCouche, 1, () =>
                {
                    Tr("totem", 2.4);
                    Sons.Jouer("tada", "sonsAnimations");
                    Plus(0.5, () => Dire("Sauvé par le totem !", 2.5));
                    Jouer(Biblio.SeReleve, 1, () => Jouer(Ou("Saute de joie, bras en V", Biblio.SautPoing), 1));
                });
            });
        }

        void Citrouille()
        {
            McPlanter(9);
            int etat = 0;
            Devant("block/pumpkin_side", 0xE38A1D, 20, (dc, r, c) =>
            {
                string[] noms = { "block/pumpkin_side", "block/carved_pumpkin", "block/jack_o_lantern" };
                BitmapSource tex = Textures.Lire(noms[etat]);
                if (tex != null) dc.DrawImage(tex, r);
                else
                {
                    dc.DrawRectangle(Pc(0xE38A1D), Pl(0x8A4A0A, 1, 1.5 * s), r);
                    for (int i = 1; i < 4; i++) dc.DrawLine(Pl(0xB86A10, 1, 1.5 * s), new Point(r.X + r.Width * i / 4, r.Y), new Point(r.X + r.Width * i / 4, r.Bottom));
                    if (etat > 0)
                    {
                        Brush trou = Pc(etat == 2 ? 0xFFE060 : 0x3A1A00);
                        dc.DrawRectangle(trou, null, new Rect(r.X + r.Width * 0.2, r.Y + r.Height * 0.25, r.Width * 0.18, r.Height * 0.18));
                        dc.DrawRectangle(trou, null, new Rect(r.Right - r.Width * 0.38, r.Y + r.Height * 0.25, r.Width * 0.18, r.Height * 0.18));
                        dc.DrawRectangle(trou, null, new Rect(r.X + r.Width * 0.25, r.Y + r.Height * 0.6, r.Width * 0.5, r.Height * 0.14));
                    }
                }
                if (etat == 2) dc.DrawEllipse(new RadialGradientBrush(Rvb(0xFFC040, 0.5), Rvb(0xFFC040, 0)), null, new Point(r.X + r.Width / 2, r.Y + r.Height / 2), r.Width, r.Height);
            });
            mcTenu = "shears";
            Dire("Je sculpte une citrouille…", 2);
            Jouer(Biblio.MAccroupi, 1, () =>
            {
                etat = 1; mcTenu = "torch";
                Dire("Et une torche dedans !", 2);
                Jouer(Biblio.MTend, 1, () =>
                {
                    etat = 2; mcTenu = null;
                    Sons.Jouer("tada", "sonsAnimations");
                    Dire("Joyeux Halloween !", 2.5);
                    Jouer(Biblio.MCitrouille, 1);
                });
            });
            for (int i = 0; i < 4; i++) Plus(0.5 + i * 0.45, () => Sons.Jouer("swish", "sonsAnimations"));
        }

        void Wagonnet()
        {
            McPlanter(9, 1400, 300);
            for (double x = 0; x < mcL; x += Cote16)
                Poser("block/rail", 0x8A8A8A, x, mcH, Cote16, (dc, r, c) =>
                {
                    var rail = new Rect(r.X, r.Bottom - r.Height * 0.18, r.Width, r.Height * 0.18);
                    for (int i = 0; i < 4; i++) dc.DrawRectangle(Pc(0x7A5A3A), null, new Rect(r.X + r.Width * (0.05 + 0.25 * i), rail.Y + rail.Height * 0.3, r.Width * 0.12, rail.Height * 0.7));
                    dc.DrawRectangle(Pc(0xA8A8A8), null, new Rect(r.X, rail.Y, r.Width, rail.Height * 0.3));
                });
            Anim wagon = Biblio.Trouver("Roule en wagonnet");
            int sens = CoteLibre();
            Dire("En voiture !", 2);
            Jouer(Biblio.SautPoing, 1, () =>
            {
                if (wagon == null || !wagon.Deplace) { Repos(); return; }
                Sons.Jouer("glisse", "sonsAnimations");
                AllerVers(ancre.X + sens * 280 * s, wagon, () => AllerVers(ancre.X - sens * 280 * s, wagon, () =>
                {
                    Dire("Tchou tchou ! Quel voyage !", 2.5);
                    Jouer(Biblio.SautPoing, 1);
                }));
            });
        }
    }
}
