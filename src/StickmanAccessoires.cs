// Accessoires de mise en scène : ce qui rend une animation lisible d'un coup d'œil (une couronne, une toque, un
// robinet, une poubelle, un chat, un drone…). Tout est dessiné ici, trait par trait, dans le repère du stickman :
// les pieds à y = 0, l'avant vers les x positifs ; `e` passe de ce repère à l'écran, `s` est l'échelle.
// Les objets de tous les jours (épée, balle, guitare…) et ceux du jeu restent dans Dessin.Objet (Stickman.cs).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace MascotteStickman
{
    static partial class Accessoires
    {
        // Sur le web et sur le téléphone, ces accessoires n'existent pas : on y garde le signe ou l'outil le plus proche.
        static readonly Dictionary<string, string> proches = new Dictionary<string, string>
        {
            { "chat", "coeur" }, { "larmes", "coeur" }, { "cloche", "note" }, { "blocmusical", "note" }, { "projecteur", "note" }, { "chapeau", "note" }, { "arrivee", "note" },
            { "parefleches", "epee" }, { "deuxchoix", "question" },
            { "sabrelaser", "epee" }, { "sabreallume", "epee" }, { "sabrerouge", "epee" }, { "cible", "epee" }, { "deuxepees", "epee" }, { "fruits", "epee" }, { "pasteque", "epee" }, { "fourchette", "baton" }, { "cuillere", "baton" }, { "jeuforce", "club" }, { "popups", "club" },
            { "cornemuse", "note" }, { "maracas", "note" }, { "zigzag", "note" }, { "cordevibre", "note" }, { "serpent", "note" }, { "casqueaudio", "note" }, { "piste", "note" },
            { "poussin", "coeur" }, { "renard", "coeur" }, { "chien", "coeur" }, { "bouquet", "coeur" }, { "bouquetmanche", "coeur" }, { "rose", "coeur" }, { "visages", "question" }, { "lapins", "exclam" }, { "livrefigure", "zzz" }, { "moutonscomptes", "zzz" },
            { "lameetbouclier", "epee" }, { "epeerocher", "epee" }, { "lamepaumes", "epee" }, { "machette", "epee" }, { "faux", "baton" }, { "maillet", "baton" }, { "sarbacane", "baton" }, { "cannechapeau", "baton" }, { "balaivalse", "baton" },
            { "balletennis", "raquette" }, { "foulards", "note" }, { "tambourinmain", "note" }, { "boaplumes", "note" }, { "reverbere", "note" }, { "pupitresieste", "zzz" }, { "chaiselongue", "zzz" },
            { "ukulele", "guitare" }, { "castagnettes", "note" }, { "bongos", "note" }, { "flutepan", "note" }, { "kazoo", "note" }, { "clarinette", "note" }, { "tuba", "note" },
            { "batonpluie", "note" }, { "cascade", "note" }, { "bilboquet", "note" }, { "lanternepapier", "note" }, { "spinner", "note" }, { "chevalbois", "note" }, { "scooterpizza", "note" },
            { "mais", "coeur" }, { "barbeapapa", "coeur" }, { "orange", "coeur" }, { "tasse", "coeur" }, { "bolnouilles", "coeur" }, { "biscuitlait", "coeur" }, { "oeufbol", "coeur" },
            { "sel", "coeur" }, { "pommedamour", "coeur" }, { "milkshake", "coeur" }, { "lettre", "coeur" }, { "origami", "coeur" }, { "piecesor", "coeur" }, { "allumette", "coeur" },
            { "pois", "coeur" }, { "pechecanard", "coeur" }, { "peluchegeante", "coeur" }, { "lanterneciel", "coeur" }, { "tournesol", "coeur" }, { "tourpotier", "coeur" }, { "plumespaon", "coeur" },
            { "pizzaduo", "coeur" }, { "pizzamoitie", "coeur" }, { "cubecasse", "question" }, { "taillecrayon", "question" }, { "aiguille", "question" }, { "gousset", "question" },
            { "des", "question" }, { "piecemagie", "question" }, { "portepousser", "question" }, { "soucoupepilote", "question" }, { "marteaujuge", "exclam" }, { "damier", "exclam" },
            { "drapeaublanc", "exclam" }, { "elastique", "exclam" }, { "emballage", "exclam" }, { "autotamponneuse", "exclam" }, { "chambouletout", "exclam" }, { "anneauxbouteilles", "exclam" },
            { "papierpeint", "exclam" }, { "poncage", "exclam" }, { "barresaut", "exclam" }, { "bowlingcolle", "exclam" }, { "savonnette", "exclam" }, { "atchoum", "exclam" },
            { "busdepart", "exclam" }, { "valisepleine", "exclam" }, { "chips", "exclam" }, { "commode", "exclam" }, { "tartine", "exclam" }, { "brique", "exclam" }, { "soda", "exclam" },
            { "badmintonduo", "exclam" }, { "frisbeeduo", "exclam" }, { "frisbeemain", "exclam" }, { "plumeoie", "livre" }, { "ventouse", "baton" }, { "trouenun", "baton" }, { "matelas", "zzz" },
            { "oreillerplumes", "zzz" }, { "oreiller", "zzz" },
            { "mousquetaire", "epee" }, { "viking", "epee" }, { "gladiateur", "epee" }, { "samourai", "epee" }, { "golfrate", "baton" }, { "poteau", "baton" }, { "troncecossais", "baton" },
            { "perchecassee", "baton" }, { "plumeau", "baton" }, { "filetpapillon", "baton" }, { "bambou", "baton" }, { "paddle", "baton" }, { "echarpefoot", "note" }, { "marionnettefils", "note" },
            { "joues", "coeur" }, { "fleurtige", "coeur" }, { "rosebouche", "coeur" }, { "telepathie", "question" }, { "grandbuisson", "question" }, { "pieceduo", "question" },
            { "echiquierduo", "question" }, { "dortdebout", "zzz" }, { "telecommande", "telephone" }, { "machineecrire", "livre" }, { "pleurs", "exclam" }, { "lutrin", "exclam" },
            { "lasers", "exclam" }, { "chistera", "exclam" }, { "ovale", "exclam" }, { "ovaletouchdown", "exclam" }, { "piscine", "exclam" }, { "waterpolo", "exclam" }, { "medaille", "exclam" },
            { "elastiquechaises", "exclam" }, { "oignons", "exclam" }, { "placard", "exclam" }, { "draphousse", "exclam" }, { "nappe", "exclam" }, { "bonhommeneige", "exclam" },
            { "neigesol", "exclam" }, { "verglas", "exclam" }, { "cocotier", "exclam" }, { "tasfeuilles", "exclam" }, { "ruban", "exclam" }, { "deminage", "exclam" }, { "hotdog", "exclam" },
            { "sandwich", "exclam" }, { "gourde", "exclam" }, { "fontaineeau", "exclam" }, { "silex", "exclam" }, { "metre", "exclam" }, { "guirlande", "exclam" }, { "portevitree", "exclam" },
            { "coupdesoleil", "exclam" }, { "citron", "exclam" }, { "cornet", "exclam" }, { "thermometre", "exclam" }, { "panierchampi", "exclam" }, { "ombreportee", "exclam" },
            { "semaphore", "exclam" }, { "nezclown", "exclam" }, { "langue", "exclam" }, { "vagues", "exclam" }, { "noisette", "exclam" }, { "branche", "exclam" }, { "troncarbre", "exclam" },
            { "troncpic", "exclam" }, { "jetbaleine", "exclam" }, { "ballonnez", "exclam" }, { "troncronge", "exclam" }, { "piquants", "exclam" }, { "miette", "exclam" }, { "skeleton", "exclam" },
            { "chaussuresclown", "exclam" }, { "raquettesneige", "exclam" }, { "sacados", "exclam" }, { "sumoarene", "exclam" }, { "sumo", "exclam" }, { "volleyduo", "exclam" },
            { "criondes", "exclam" }, { "marionnettiste", "exclam" },
            { "lune29", "coeur" }, { "sapin29", "coeur" }, { "guimauve29", "coeur" }, { "galette29", "coeur" }, { "arrosoir29", "coeur" }, { "plat29", "coeur" },
            { "coquillage29", "coeur" }, { "soleil29", "coeur" }, { "feuxartifice29", "coeur" }, { "halo29", "coeur" }, { "flocons29", "coeur" }, { "cierge29", "coeur" },
            { "harmonica29", "note" }, { "confetti29", "note" }, { "cornebrume29", "note" }, { "serpentins29", "note" }, { "robe29", "note" }, { "banderole29", "note" },
            { "cafe29", "exclam" }, { "tirelire29", "exclam" }, { "eruption29", "exclam" }, { "chaussettes29", "exclam" }, { "pull29", "exclam" }, { "jetdeau29", "exclam" },
            { "boue29", "exclam" }, { "chrono29", "exclam" }, { "photocopieur29", "exclam" }, { "seaupluie29", "exclam" }, { "pileassiettes29", "exclam" },
            { "casserole29", "exclam" }, { "penalty29", "exclam" }, { "bouchon29", "exclam" }, { "vapeur29", "exclam" }, { "tonneau29", "exclam" }, { "sacrevient29", "exclam" },
            { "interrupteur29", "exclam" }, { "pistoleau29", "exclam" }, { "horlogerie29", "exclam" }, { "taupiniere29", "exclam" }, { "faucon29", "exclam" },
            { "babyfoot29", "exclam" }, { "carteroute29", "question" }, { "montre29", "question" }, { "coffrefort29", "question" }, { "essaichapeaux29", "question" },
            { "baguettesourcier29", "question" }, { "couette29", "zzz" }, { "barque29", "zzz" }, { "balancoire29", "zzz" }, { "majorette29", "baton" }, { "lanceronde29", "baton" },
            { "canne29", "baton" }, { "parapluieferme29", "baton" }, { "marteaureflexe29", "baton" }, { "souffleverre29", "baton" }, { "bougietranchee29", "epee" },
            { "comptes29", "livre" }, { "morse29", "telephone" },
        };

        public static string Proche(string objet)
        {
            string p;
            return objet != null && proches.TryGetValue(objet, out p) ? p : objet;
        }

        static Color Teinte(int rvb, double opacite = 1)
        {
            return Color.FromArgb((byte)Math.Max(0, Math.Min(255, 255 * opacite)), (byte)(rvb >> 16), (byte)(rvb >> 8), (byte)rvb);
        }

        static Brush Pinceau(int rvb, double opacite = 1) { return new SolidColorBrush(Teinte(rvb, opacite)); }
        static Point Milieu(Point a, Point b) { return new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2); }

        // Un polygone plein, avec ou sans bord.
        static void Forme(DrawingContext dc, Color fond, Pen bord, params Point[] points)
        {
            var g = new StreamGeometry();
            using (StreamGeometryContext c = g.Open()) { c.BeginFigure(points[0], true, true); c.PolyLineTo(points.Skip(1).ToList(), true, true); }
            g.Freeze();
            dc.DrawGeometry(new SolidColorBrush(fond), bord, g);
        }

        static void Poubelle(DrawingContext dc, Func<Point, Point> e, double x, double hauteur, double epaisseur)
        {
            Pen bord = Dessin.Plume(Teinte(0x37474F), Math.Max(1.5, epaisseur * 0.35));
            Forme(dc, Teinte(0x78909C), bord, e(new Point(x - 19, -hauteur)), e(new Point(x + 19, -hauteur)), e(new Point(x + 15, 0)), e(new Point(x - 15, 0)));
            for (int i = -1; i <= 1; i++) dc.DrawLine(bord, e(new Point(x + 9 * i, -hauteur + 7)), e(new Point(x + 7.5 * i, -6)));
            dc.DrawLine(Dessin.Plume(Teinte(0x90A4AE), Math.Max(2.5, epaisseur * 0.6)), e(new Point(x - 21, -hauteur)), e(new Point(x + 21, -hauteur)));
        }

        // Une pluie de confettis ; k va de 0 (le premier part d'en haut) à 1 (le dernier est au sol).
        static void Confettis(DrawingContext dc, Func<Point, Point> e, double s, double k)
        {
            int[] teintes = { 0xFF5252, 0xFFD740, 0x40C4FF, 0x69F0AE, 0xE040FB };
            if (k <= 0) return;
            for (int i = 0; i < 22; i++)
            {
                double chute = k * 1.5 - i * 7 % 22 / 22.0 * 0.5;
                if (chute <= 0 || chute >= 1) continue;
                Point c = e(new Point(-84 + i * 13 % 22 * 8 + 8 * Math.Sin(9 * chute + i), -205 + 205 * chute));
                dc.PushTransform(new RotateTransform(700 * chute + 40 * i, c.X, c.Y));
                dc.DrawRectangle(Pinceau(teintes[i % teintes.Length]), null, new Rect(c.X - 3 * s, c.Y - 1.8 * s, 6 * s, 3.6 * s));
                dc.Pop();
            }
        }

        // Dessine l'accessoire s'il est d'ici ; faux sinon (Dessin.Objet s'en charge alors).
        public static bool Dessiner(DrawingContext dc, string objet, Dessin.Os o, Func<Point, Point> e, double s, double phase, Color couleur, double epaisseur)
        {
            Pen gris = Dessin.Plume(Color.FromRgb(0xE8, 0xE8, 0xEE), Math.Max(2, epaisseur * 0.6));
            Pen fin = Dessin.Plume(Color.FromRgb(0xE8, 0xE8, 0xEE), Math.Max(1.5, epaisseur * 0.35));
            Brush clair = new SolidColorBrush(Color.FromRgb(0xF4, 0xF4, 0xF8)), teinte = new SolidColorBrush(couleur);
            Vector avantBras = o.M1 - o.C1;
            if (avantBras.Length > 0.01) avantBras.Normalize();
            double f = 2 * Math.PI * phase;
            Action<string> aussi = autre => Dessin.Objet(dc, autre, o, e, s, phase, couleur, epaisseur);      // un accessoire qui en complète un autre
            switch (objet)
            {
                // --- ce qu'il porte sur la tête : l'accessoire suit l'axe du cou
                case "couronne": case "sacre": case "casque": case "piqueur": case "toque": case "bandeau": case "lunettes":
                    {
                        if (objet == "sacre" && phase < 0.5) break;      // le couronnement : elle n'est sur sa tête qu'une fois posée
                        Vector haut = o.Tete - o.Cou;
                        if (haut.Length < 0.01) haut = new Vector(0, -1);
                        haut.Normalize();
                        Vector avant = new Vector(-haut.Y, haut.X);
                        double r = o.Rayon;
                        Func<double, double, Point> q = (a, h) => e(o.Tete + avant * (a * r) + haut * (h * r));
                        Pen bord = Dessin.Plume(Color.FromArgb(150, 20, 20, 30), Math.Max(1, epaisseur * 0.18));
                        if (objet == "couronne" || objet == "sacre")
                            Forme(dc, Color.FromRgb(0xFF, 0xCC, 0x33), bord, q(-0.85, 0.75), q(-1.02, 1.75), q(-0.45, 1.25), q(0, 1.95), q(0.45, 1.25), q(1.02, 1.75), q(0.85, 0.75));
                        else if (objet == "casque" || objet == "piqueur")
                        {
                            var bombe = new List<Point>();
                            for (int i = 0; i <= 12; i++) { double a = Math.PI * i / 12; bombe.Add(q(1.18 * Math.Cos(a), 0.3 + 1.05 * Math.Sin(a))); }
                            Forme(dc, Color.FromRgb(0xFF, 0xC1, 0x07), bord, bombe.ToArray());
                            dc.DrawLine(Dessin.Plume(Color.FromRgb(0xE0, 0x9C, 0x00), Math.Max(2, epaisseur * 0.5)), q(-1.2, 0.3), q(1.7, 0.3));
                            if (objet == "piqueur")          // l'outil : deux poignées sous les mains, le corps, la pointe dans le sol
                            {
                                Point m = new Point((o.M1.X + o.M2.X) / 2, Math.Max(o.M1.Y, o.M2.Y));
                                dc.DrawLine(Dessin.Plume(Color.FromRgb(0x3A, 0x3F, 0x4B), 5 * s), e(m + new Vector(-12, 0)), e(m + new Vector(12, 0)));
                                dc.DrawLine(Dessin.Plume(Color.FromRgb(0xFF, 0x8F, 0x00), 11 * s), e(m + new Vector(0, 8)), e(new Point(m.X, -24)));
                                dc.DrawLine(gris, e(new Point(m.X, -18)), e(new Point(m.X, 0)));
                                for (int i = 0; i < 3; i++) dc.DrawEllipse(gris.Brush, null, e(new Point(m.X - 12 + 12 * i + 5 * Math.Sin(f + i), -4 - 9 * Math.Abs(Math.Sin(f + 2 * i)))), 2 * s, 2 * s);
                            }
                        }
                        else if (objet == "toque")
                        {
                            Brush blanc = new SolidColorBrush(Color.FromRgb(0xFA, 0xFA, 0xFC));
                            foreach (double x in new[] { -0.65, 0.65, 0.0 }) dc.DrawEllipse(blanc, bord, q(x, 1.75), 0.62 * r * s, 0.55 * r * s);
                            Forme(dc, Color.FromRgb(0xFA, 0xFA, 0xFC), bord, q(-0.8, 0.65), q(-0.75, 1.6), q(0.75, 1.6), q(0.8, 0.65));
                        }
                        else if (objet == "bandeau")
                        {
                            Pen ruban = Dessin.Plume(Color.FromRgb(0xE5, 0x39, 0x35), Math.Max(2.5, epaisseur * 0.6)), noeud = Dessin.Plume(Color.FromRgb(0xE5, 0x39, 0x35), Math.Max(2, epaisseur * 0.4));
                            dc.DrawLine(ruban, q(-0.98, 0.3), q(0.98, 0.3));
                            dc.DrawLine(noeud, q(-1, 0.3), q(-2.1, 0.25 + 0.3 * Math.Sin(f)));
                            dc.DrawLine(noeud, q(-1, 0.3), q(-1.9, -0.25 + 0.3 * Math.Sin(f + 1)));
                        }
                        else
                        {
                            Brush noir = new SolidColorBrush(Color.FromRgb(0x18, 0x18, 0x20));
                            dc.DrawLine(Dessin.Plume(Color.FromRgb(0x18, 0x18, 0x20), Math.Max(2, epaisseur * 0.35)), q(-0.9, 0.2), q(1.05, 0.2));
                            dc.DrawEllipse(noir, fin, q(0.2, 0.08), 0.36 * r * s, 0.3 * r * s);
                            dc.DrawEllipse(noir, fin, q(0.88, 0.08), 0.3 * r * s, 0.3 * r * s);
                        }
                        break;
                    }
                case "cape": case "jetpack":
                    {
                        Vector bas = o.Hanche - o.Cou;
                        double torse = Math.Max(1, bas.Length);
                        bas.Normalize();
                        Vector arriere = new Vector(-bas.Y, bas.X);      // le dos, quel que soit le sens du corps
                        if (objet == "cape")
                            Forme(dc, Color.FromRgb(0xC6, 0x28, 0x28), null, e(o.Cou - arriere * 3), e(o.Cou + arriere * 6), e(o.Cou + bas * torse * 0.7 + arriere * (14 + 4 * Math.Sin(f + 0.8))),
                                e(o.Cou + bas * torse * 1.45 + arriere * (20 + 8 * Math.Sin(f))), e(o.Cou + bas * torse * 1.35 + arriere * (4 + 5 * Math.Sin(f + 1.2))), e(o.Cou + bas * torse * 0.6 + arriere * 1));
                        else
                        {
                            Point h = o.Cou + arriere * 9 + bas * 6, b = h + bas * 20;
                            double flamme = 16 + 8 * Math.Abs(Math.Sin(3 * f));
                            Forme(dc, Color.FromArgb(230, 0xFF, 0x8F, 0x00), null, e(b + arriere * 5), e(b + bas * flamme), e(b - arriere * 5));
                            Forme(dc, Color.FromArgb(240, 0xFF, 0xEB, 0x3B), null, e(b + arriere * 3), e(b + bas * flamme * 0.55), e(b - arriere * 3));
                            dc.DrawLine(Dessin.Plume(Color.FromRgb(0x9E, 0xA7, 0xB3), 11 * s), e(h), e(b));
                        }
                        break;
                    }
                case "mallette":
                    dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromRgb(0x8D, 0x5A, 0x2B)), fin, new Rect(e(o.M1 + new Vector(-13, 4)), e(o.M1 + new Vector(13, 21))), 2 * s, 2 * s);
                    dc.DrawLine(fin, e(o.M1 + new Vector(-4, 3)), e(o.M1 + new Vector(4, 3)));
                    break;
                case "affiche":
                    {
                        Point m = new Point((o.M1.X + o.M2.X) / 2 + 2, (o.M1.Y + o.M2.Y) / 2);
                        dc.DrawRectangle(clair, Dessin.Plume(Color.FromRgb(0x60, 0x60, 0x70), Math.Max(1, epaisseur * 0.2)), new Rect(e(m + new Vector(-13, -19)), e(m + new Vector(13, 17))));
                        dc.DrawEllipse(null, Dessin.Plume(couleur, Math.Max(1.5, epaisseur * 0.35)), e(m + new Vector(0, -7)), 6 * s, 6 * s);
                        dc.DrawLine(Dessin.Plume(couleur, Math.Max(1.5, epaisseur * 0.35)), e(m + new Vector(-8, 7)), e(m + new Vector(8, 7)));
                        break;
                    }
                case "verre":
                    Forme(dc, Color.FromArgb(210, 0x9B, 0xD8, 0xFF), fin, e(o.M1 + new Vector(-4, -11)), e(o.M1 + new Vector(6, -11)), e(o.M1 + new Vector(5, 3)), e(o.M1 + new Vector(-3, 3)));
                    break;
                // --- ce qui est posé devant lui
                case "bouton":
                    {
                        bool appuye = Math.Abs(o.M1.X - 48) < 16 && o.M1.Y > -24;
                        dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(0xE5, 0x39, 0x35)), Dessin.Plume(Color.FromRgb(0x8E, 0x1B, 0x1B), Math.Max(1, epaisseur * 0.2)), e(new Point(48, -8)), 12 * s, (appuye ? 3 : 8) * s);
                        dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0x3A, 0x3F, 0x4B)), fin, new Rect(e(new Point(30, -8)), e(new Point(66, 0))));
                        break;
                    }
                case "bombe":
                    dc.DrawLine(Dessin.Plume(couleur, 8 * s), e(o.M1 + new Vector(1, -10)), e(o.M1 + new Vector(1, 3)));
                    dc.DrawLine(gris, e(o.M1 + new Vector(1, -16)), e(o.M1 + new Vector(1, -15)));
                    break;
                case "drone":
                    {
                        Point c = new Point(74 + 26 * Math.Cos(f), -112 - 12 * Math.Cos(f)), m = new Point((o.M1.X + o.M2.X) / 2, (o.M1.Y + o.M2.Y) / 2);
                        double pale = 9 * Math.Abs(Math.Cos(17 * f)) + 2;
                        dc.DrawLine(gris, e(c + new Vector(-13, 0)), e(c + new Vector(13, 0)));
                        dc.DrawRectangle(teinte, null, new Rect(e(c + new Vector(-5, -3)), e(c + new Vector(5, 5))));
                        foreach (int cote in new[] { -13, 13 }) dc.DrawLine(fin, e(c + new Vector(cote - pale, -5)), e(c + new Vector(cote + pale, -5)));
                        dc.DrawRectangle(clair, fin, new Rect(e(m + new Vector(-6, -4)), e(m + new Vector(6, 3))));
                        break;
                    }
                case "lasso":
                    {
                        // il tourne au-dessus de la tête, file devant lui, puis la corde reste tendue
                        Pen corde = Dessin.Plume(Color.FromRgb(0xC8, 0x9B, 0x5A), Math.Max(2, epaisseur * 0.4));
                        double k = Math.Max(0, Math.Min(1, (phase - 0.34) / 0.1));
                        Point boucle = k <= 0 ? o.M1 + new Vector(10 * Math.Cos(40 * phase), -12) : new Point(o.M1.X + (128 - o.M1.X) * k, o.M1.Y + (-46 - o.M1.Y) * k);
                        if (phase > 0.94) break;
                        dc.DrawLine(corde, e(o.M1), e(boucle));
                        dc.DrawEllipse(null, corde, e(boucle), (k <= 0 ? 24 : 24 - 12 * k) * s, (k <= 0 ? 7 : 7 + 7 * k) * s);
                        break;
                    }
                case "grappin":
                    if (phase > 0.1 && phase < 0.5)
                    {
                        double k = Math.Min(1, (phase - 0.1) / 0.14);
                        Point cible = new Point(110, -230), bout = o.M1 + (cible - o.M1) * k;
                        dc.DrawLine(fin, e(o.M1), e(bout));
                        dc.DrawEllipse(clair, null, e(bout), 4 * s, 4 * s);
                    }
                    break;
                case "rebord":
                    Dessin.Bloc(dc, Blocs.Planches, 30, 0, e, couleur);
                    break;
                case "podium":
                    Dessin.Bloc(dc, Blocs.Or, 30, 0, e, couleur);
                    dc.DrawText(Dessin.Texte("1", 24 * s, clair, true), e(new Point(54, -40)) - new Vector(7 * s, 0));
                    break;
                case "echelle":
                    {
                        Pen bois = Dessin.Plume(Color.FromRgb(0xA5, 0x6F, 0x38), Math.Max(2.5, epaisseur * 0.5));
                        dc.DrawLine(bois, e(new Point(16, 0)), e(new Point(16, -176)));
                        dc.DrawLine(bois, e(new Point(38, 0)), e(new Point(38, -176)));
                        for (int i = 1; i <= 10; i++) dc.DrawLine(bois, e(new Point(16, -17 * i)), e(new Point(38, -17 * i)));
                        break;
                    }
                case "rocher":
                    {
                        Point c = new Point(66, -34);
                        dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(0x8A, 0x8F, 0x99)), Dessin.Plume(Color.FromRgb(0x55, 0x5A, 0x64), Math.Max(2, epaisseur * 0.4)), e(c), 33 * s, 33 * s);
                        for (int i = 0; i < 6; i++)                  // six marques identiques : un sixième de tour par cycle, et la boucle se raccorde
                        {
                            double a = Math.PI / 3 * (i + phase);
                            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(0x6E, 0x73, 0x7D)), null, e(c + new Vector(Math.Cos(a), Math.Sin(a)) * 20), 5 * s, 4 * s);
                        }
                        break;
                    }
                case "cartes":
                    {
                        // trois étages, carte après carte ; aux deux tiers de l'animation, tout s'écroule
                        Pen carte = Dessin.Plume(Color.FromRgb(0xF4, 0xF4, 0xF8), Math.Max(2, epaisseur * 0.35)), dosCarte = Dessin.Plume(Color.FromRgb(0xE5, 0x39, 0x35), Math.Max(2, epaisseur * 0.35));
                        double chute = Math.Max(0, Math.Min(1, (phase - 0.655) / 0.05));
                        int n = (int)Math.Min(6, phase / 0.58 * 7);
                        double[] bx = { 34, 50, 66, 42, 58, 50 }, by = { 0, 0, 0, 15, 15, 30 };
                        for (int i = 0; i < n; i++)
                        {
                            double x = bx[i] + chute * (i * 37 % 23 - 11), y = by[i] * (1 - chute), h = 14 * (1 - chute);
                            dc.DrawLine(carte, e(new Point(x - 6 - 5 * chute, -y - 1)), e(new Point(x, -y - h - 1)));
                            dc.DrawLine(dosCarte, e(new Point(x + 6 + 5 * chute, -y - 1)), e(new Point(x, -y - h - 1)));
                        }
                        break;
                    }
                case "tapis":
                    {
                        Pen noir = Dessin.Plume(Color.FromRgb(0x3A, 0x3F, 0x4B), Math.Max(4, epaisseur));
                        dc.DrawLine(noir, e(new Point(-46, 3)), e(new Point(50, 3)));
                        for (int i = 0; i < 4; i++) { double x = 46 - 24 * ((i + 2 * phase) % 4); dc.DrawLine(fin, e(new Point(x, 3)), e(new Point(x - 8, 3))); }
                        dc.DrawLine(gris, e(new Point(50, 2)), e(new Point(58, -62)));
                        dc.DrawLine(gris, e(new Point(58, -62)), e(new Point(44, -66)));
                        break;
                    }
                case "chaines": case "enchaine":
                    {
                        double k = objet == "enchaine" ? 0 : Math.Max(0, phase - 0.56);                 // brisées : les maillons retombent derrière lui
                        bool brise = k > 0;
                        Pen maillon = Dessin.Plume(Color.FromRgb(0xB0, 0xB6, 0xC2), Math.Max(2.5, epaisseur * 0.45));
                        maillon.DashStyle = new DashStyle(new double[] { 1.2, 1.6 }, 0);
                        if (!brise) { dc.DrawLine(maillon, e(new Point(-92, -2)), e(o.M1)); dc.DrawLine(maillon, e(new Point(-92, -70)), e(o.M2)); }
                        else if (k < 0.3) { dc.DrawLine(maillon, e(new Point(-92, -2)), e(new Point(-60 - 40 * k, -2))); dc.DrawLine(maillon, e(new Point(-92, -70 + 200 * k)), e(new Point(-70, -30 + 90 * k))); }
                        break;
                    }
                case "planchevolante":
                    {
                        double y = Math.Max(o.P1.Y, o.P2.Y) + 2;
                        Point a = new Point(Math.Min(o.P1.X, o.P2.X) - 16, y), b = new Point(Math.Max(o.P1.X, o.P2.X) + 16, y);
                        for (int i = 0; i < 3; i++) { double k = (phase * 2 + i / 3.0) % 1; dc.DrawLine(Dessin.Plume(Color.FromArgb((byte)(190 * (1 - k)), couleur.R, couleur.G, couleur.B), epaisseur * 0.5), e(new Point(a.X - 8 - 30 * k, y)), e(new Point(a.X - 18 - 34 * k, y))); }
                        dc.DrawLine(gris, e(a), e(b));
                        break;
                    }
                case "motovolante":
                    {
                        Point h = o.Hanche;
                        for (int i = 0; i < 3; i++) { double k = (phase * 2 + i / 3.0) % 1; dc.DrawLine(Dessin.Plume(Color.FromArgb((byte)(200 * (1 - k)), 0x4D, 0xD0, 0xE1), epaisseur * 0.5), e(h + new Vector(-46 - 26 * k, 10)), e(h + new Vector(-58 - 30 * k, 10))); }
                        Forme(dc, Color.FromRgb(0xDD, 0xE2, 0xEA), Dessin.Plume(Color.FromRgb(0x5A, 0x63, 0x73), Math.Max(1, epaisseur * 0.25)), e(h + new Vector(-44, 3)), e(h + new Vector(-30, 16)), e(h + new Vector(34, 18)), e(h + new Vector(70, 4)), e(h + new Vector(38, -4)), e(h + new Vector(16, 5)));
                        dc.DrawLine(Dessin.Plume(Color.FromRgb(0x4D, 0xD0, 0xE1), Math.Max(2, epaisseur * 0.4)), e(h + new Vector(-26, 11)), e(h + new Vector(32, 12)));
                        break;
                    }
                // --- la cuisine et la maison
                case "pizzaiolo":
                    {
                        aussi("toque");
                        double k = (1 - Math.Cos(f)) / 2;        // les mains montent, la pâte s'envole
                        Point c = Milieu(o.M1, o.M2) + new Vector(0, -6 - 34 * k * k);
                        dc.DrawEllipse(Pinceau(0xF3D9A4), Dessin.Plume(Teinte(0xC99A5B), Math.Max(1, epaisseur * 0.25)), e(c), (20 + 6 * k) * s, (3.5 + 3 * Math.Abs(Math.Sin(2 * f))) * s);
                        break;
                    }
                case "cuistot":
                    {
                        aussi("toque");
                        Point c = o.M2 + new Vector(8, -3);
                        dc.DrawLine(gris, e(o.M1 + new Vector(0, -5)), e(new Point(c.X + (o.M1.X - c.X) * 0.5, c.Y + 6)));
                        var bol = new List<Point>();
                        for (int i = 0; i <= 10; i++) bol.Add(e(c + new Vector(17 * Math.Cos(Math.PI * i / 10), 14 * Math.Sin(Math.PI * i / 10))));
                        Forme(dc, Teinte(0x64B5F6), Dessin.Plume(Teinte(0x1E6BB8), Math.Max(1, epaisseur * 0.25)), bol.ToArray());
                        break;
                    }
                case "robinet":
                    {
                        Pen tuyau = Dessin.Plume(Teinte(0xB0B8C4), Math.Max(3, epaisseur * 0.9));
                        if (phase > 0.1 && phase < 0.42) dc.DrawLine(Dessin.Plume(Teinte(0x64B5F6, 0.8), Math.Max(2.5, epaisseur * 0.6)), e(new Point(52, -96)), e(new Point(52, -76)));
                        dc.DrawLine(tuyau, e(new Point(78, 0)), e(new Point(78, -108)));
                        dc.DrawLine(tuyau, e(new Point(78, -108)), e(new Point(52, -108)));
                        dc.DrawLine(tuyau, e(new Point(52, -108)), e(new Point(52, -100)));
                        dc.DrawLine(fin, e(new Point(64, -110)), e(new Point(64, -117)));
                        dc.DrawLine(tuyau, e(new Point(58, -117)), e(new Point(70, -117)));
                        Dessiner(dc, "verre", o, e, s, phase, couleur, epaisseur);
                        break;
                    }
                case "sac":
                    {
                        // ramassé, balancé, lancé : il décrit sa courbe et tombe dans la poubelle, qui tremble
                        double k = (phase - 0.505) / 0.15;
                        Point sac = phase < 0.13 ? new Point(46, -14) : k < 0 ? o.M1 + new Vector(2, 13) : new Point(50 + 64 * k, -80 + 48 * k - 100 * k * (1 - k));
                        if (k < 1)
                        {
                            dc.DrawLine(gris, e(sac + new Vector(-4, -15)), e(sac + new Vector(4, -15)));
                            dc.DrawEllipse(Pinceau(0x2E7D5B), Dessin.Plume(Teinte(0x1B4D38), Math.Max(1, epaisseur * 0.3)), e(sac), 12 * s, 13 * s);
                        }
                        Poubelle(dc, e, 116 + (k > 1 && k < 2 ? 3 * Math.Sin(20 * k) * (2 - k) : 0), 42, epaisseur);
                        break;
                    }
                case "corbeille":
                    for (int i = 0; i < 3; i++)                  // les papiers volent derrière lui
                    {
                        double k = (phase + i / 3.0) % 1;
                        dc.DrawEllipse(clair, null, e(new Point(58 - 104 * k, -44 - 190 * k * (1 - k) + 40 * k)), 4 * s, 3.5 * s);
                    }
                    Poubelle(dc, e, 62, 40, epaisseur);
                    break;
                case "etagere":
                    {
                        // le biscuit attend sur l'étagère jusqu'au dernier saut, puis passe dans sa main, puis dans son ventre
                        Pen planche = Dessin.Plume(Teinte(0xA5703A), Math.Max(3, epaisseur));
                        dc.DrawLine(planche, e(new Point(4, -165)), e(new Point(64, -165)));
                        dc.DrawLine(fin, e(new Point(56, -163)), e(new Point(64, -150)));
                        if (phase > 0.9) break;
                        Point c = phase < 0.55 ? new Point(9, -175) : o.M1 + new Vector(3, -4);
                        if (!Dessin.Icone(dc, Textures.Lire("item/cookie"), c, 20, 0, e, s))
                        {
                            dc.DrawEllipse(Pinceau(0xD39A52), Dessin.Plume(Teinte(0x8A5A28), Math.Max(1, epaisseur * 0.25)), e(c), 7 * s, 7 * s);
                            foreach (Vector v in new[] { new Vector(-3, -2), new Vector(2, -3), new Vector(1, 3) }) dc.DrawEllipse(Pinceau(0x5D3A1A), null, e(c + v), 1.4 * s, 1.4 * s);
                        }
                        break;
                    }
                case "fiole":
                    {
                        if (phase < 0.44) { aussi("potion"); break; }
                        double k = (phase - 0.44) / 0.2;
                        Point c = new Point(26, -94);
                        if (k < 1) dc.DrawEllipse(null, Dessin.Plume(Teinte(0xFF5CC0, 1 - k), epaisseur * 0.8), e(c), (8 + 44 * k) * s, (8 + 44 * k) * s);
                        for (int i = 0; i < 6; i++)                  // la fumée monte et se dissipe
                        {
                            double m = (phase - 0.44) / 0.5, a = i * 1.05;
                            if (m < 1) dc.DrawEllipse(Pinceau(0xB9B9C6, 0.6 * (1 - m)), null, e(c + new Vector((10 + 22 * m) * Math.Cos(a), (10 + 16 * m) * Math.Sin(a) - 46 * m)), (6 + 9 * m) * s, (6 + 9 * m) * s);
                        }
                        break;
                    }
                case "gateau":
                    if (!Dessin.Icone(dc, Textures.Lire("item/cake"), o.M1 + new Vector(3, -8), 28, 0, e, s))
                    {
                        Point c = o.M1 + new Vector(2, -3);
                        dc.DrawRectangle(Pinceau(0xB9794A), null, new Rect(e(c + new Vector(-11, -9)), e(c + new Vector(11, 1))));
                        dc.DrawRectangle(clair, null, new Rect(e(c + new Vector(-11, -13)), e(c + new Vector(11, -7))));
                        for (int i = -1; i <= 1; i++) dc.DrawEllipse(Pinceau(0xE53935), null, e(c + new Vector(7 * i, -14)), 2.2 * s, 2.2 * s);
                    }
                    break;
                case "piochelevee": case "piolet":
                    if (!Dessin.Outil(dc, objet == "piolet" ? "item/iron_pickaxe" : "item/diamond_pickaxe", o, avantBras, 44, e, s))
                    {
                        Point bout = o.M1 + avantBras * 28;
                        Vector travers = new Vector(-avantBras.Y, avantBras.X);
                        Pen tete = Dessin.Plume(Teinte(objet == "piolet" ? 0xD8DCE4 : 0x4AEDD9), Math.Max(2.5, epaisseur * 0.75));
                        dc.DrawLine(Dessin.Plume(Teinte(0x8B5A2B), Math.Max(2, epaisseur * 0.6)), e(o.M1 - avantBras * 4), e(bout));
                        dc.DrawLine(tete, e(bout - travers * 13 - avantBras * 5), e(bout));
                        dc.DrawLine(tete, e(bout), e(bout + travers * 13 - avantBras * 5));
                    }
                    break;
                // --- les bêtes
                case "chat":
                    {
                        aussi("coeur");
                        Brush poil = Pinceau(0x9C7B62);
                        Pen patte = Dessin.Plume(Teinte(0x9C7B62), 5 * s), trait = Dessin.Plume(Teinte(0x2A1D14), Math.Max(1, epaisseur * 0.22));
                        dc.DrawLine(patte, e(new Point(40, -6)), e(new Point(30 + 4 * Math.Sin(f), -26)));
                        dc.DrawEllipse(poil, null, e(new Point(54, -17)), 15 * s, 16 * s);
                        dc.DrawLine(patte, e(new Point(62, -12)), e(new Point(64, -2)));
                        dc.DrawEllipse(poil, null, e(new Point(71, -36)), 10 * s, 9 * s);
                        Forme(dc, Teinte(0x9C7B62), null, e(new Point(62, -40)), e(new Point(63, -53)), e(new Point(70, -44)));
                        Forme(dc, Teinte(0x9C7B62), null, e(new Point(72, -44)), e(new Point(79, -53)), e(new Point(80, -40)));
                        dc.DrawLine(trait, e(new Point(70, -37)), e(new Point(74, -36)));                  // il ferme les yeux de plaisir
                        dc.DrawLine(trait, e(new Point(80, -33)), e(new Point(90, -35)));
                        dc.DrawLine(trait, e(new Point(80, -31)), e(new Point(89, -29)));
                        break;
                    }
                case "mouton":
                    {
                        Pen patte = Dessin.Plume(Teinte(0x3A3A44), 4 * s);
                        foreach (double x in new[] { 92.0, 99, 116, 123 }) dc.DrawLine(patte, e(new Point(x, -24)), e(new Point(x, -2)));
                        foreach (Point c in new[] { new Point(92, -38), new Point(106, -44), new Point(120, -38), new Point(106, -32) }) dc.DrawEllipse(clair, null, e(c), 13 * s, 12 * s);
                        Point tete = new Point(78, -51 + 2.5 * Math.Sin(2 * f));      // il mâche
                        dc.DrawEllipse(Pinceau(0x3A3A44), null, e(tete), 9 * s, 8 * s);
                        dc.DrawEllipse(clair, null, e(tete + new Vector(7, -7)), 7 * s, 6 * s);
                        dc.DrawEllipse(clair, null, e(tete + new Vector(-3, -2)), 1.6 * s, 1.6 * s);
                        aussi("item:wheat");
                        break;
                    }
                // --- la musique et la danse
                case "cloche":
                    {
                        aussi("note");
                        Point p = new Point(25, -232);
                        double a = 0.35 * Math.Sin(f);
                        Func<double, double, Point> q = (x, y) => new Point(p.X + x * Math.Cos(a) - y * Math.Sin(a), p.Y + x * Math.Sin(a) + y * Math.Cos(a));
                        Pen corde = Dessin.Plume(Teinte(0xC89B5A), Math.Max(1.5, epaisseur * 0.35));
                        dc.DrawLine(corde, e(q(0, 24)), e(o.M1));
                        dc.DrawLine(corde, e(o.M1), e(o.M1 + new Vector(0, 18)));
                        dc.DrawEllipse(Pinceau(0x8A6414), null, e(q(0, 30)), 4 * s, 4 * s);
                        Forme(dc, Teinte(0xF2C230), Dessin.Plume(Teinte(0xA87B12), Math.Max(1, epaisseur * 0.3)), e(q(-5, 0)), e(q(5, 0)), e(q(10, 16)), e(q(17, 27)), e(q(-17, 27)), e(q(-10, 16)));
                        break;
                    }
                case "blocmusical":
                    aussi("note");
                    if (Dessin.Icone(dc, Textures.Lire("block/note_block"), new Point(54, -24), 48, 0, e, s)) break;
                    Dessin.Bloc(dc, Blocs.Planches, 30, 0, e, couleur);
                    dc.DrawText(Dessin.Texte("♪", 26 * s, Pinceau(0x3A2A20), true), e(new Point(54, -42)) - new Vector(7 * s, 0));
                    break;
                case "projecteur":
                    Forme(dc, Teinte(0xFFF3B0, 0.16), null, e(new Point(-12, -290)), e(new Point(12, -290)), e(new Point(74, 0)), e(new Point(-74, 0)));
                    dc.DrawEllipse(Pinceau(0xFFF3B0, 0.16), null, e(new Point(0, 0)), 74 * s, 7 * s);
                    aussi("note");
                    break;
                case "chapeau":                                      // le chapeau de paille de l'épouvantail
                    {
                        aussi("note");
                        Vector haut = o.Tete - o.Cou;
                        if (haut.Length < 0.01) haut = new Vector(0, -1);
                        haut.Normalize();
                        Vector avant = new Vector(-haut.Y, haut.X);
                        Func<double, double, Point> q = (x, h) => e(o.Tete + avant * (x * o.Rayon) + haut * (h * o.Rayon));
                        Pen bord = Dessin.Plume(Teinte(0x9A7420), Math.Max(1, epaisseur * 0.25));
                        Forme(dc, Teinte(0xE2BC58), bord, q(-1.8, 0.45), q(-0.75, 0.85), q(-0.35, 2.1), q(0.35, 2.1), q(0.75, 0.85), q(1.8, 0.45));
                        dc.DrawLine(Dessin.Plume(Teinte(0xB3402E), Math.Max(2, epaisseur * 0.45)), q(-0.75, 0.95), q(0.75, 0.95));
                        break;
                    }
                case "ventilo":                                      // le bonhomme gonflable tient sur sa soufflerie
                    for (int i = 0; i < 4; i++)
                    {
                        double k = (3 * phase + i / 4.0) % 1;
                        dc.DrawLine(Dessin.Plume(Teinte(0xE8E8EE, 0.5 * (1 - k)), epaisseur * 0.3), e(new Point(-15 + 10 * i, -14 - 26 * k)), e(new Point(-15 + 10 * i, -22 - 26 * k)));
                    }
                    dc.DrawRoundedRectangle(Pinceau(0x455A64), fin, new Rect(e(new Point(-18, -11)), e(new Point(18, 0))), 3 * s, 3 * s);
                    break;
                case "pinces":                                       // les pinces du crabe, au bout des deux bras
                    foreach (Point[] b in new[] { new[] { o.C1, o.M1 }, new[] { o.C2, o.M2 } })
                    {
                        double a = Math.Atan2(b[1].Y - b[0].Y, b[1].X - b[0].X), ouvre = 0.28 + 0.26 * Math.Sin(2 * f);
                        Pen pince = Dessin.Plume(Teinte(0xE5533A), Math.Max(3, epaisseur * 0.9));
                        foreach (int cote in new[] { -1, 1 })
                        {
                            Point coude = b[1] + new Vector(Math.Cos(a + cote * (ouvre + 0.5)), Math.Sin(a + cote * (ouvre + 0.5))) * 8;
                            dc.DrawLine(pince, e(b[1]), e(coude));
                            dc.DrawLine(pince, e(coude), e(coude + new Vector(Math.Cos(a + cote * (ouvre - 0.5)), Math.Sin(a + cote * (ouvre - 0.5))) * 8));
                        }
                    }
                    break;
                // --- les écrans
                case "vues":                                         // le compteur s'emballe au-dessus du téléphone
                    {
                        aussi("telephone");
                        bool fou = phase > 0.46;
                        var texte = Dessin.Texte(phase < 0.2 ? "10" : phase < 0.32 ? "1K" : fou ? "1M" : "100K", (fou ? 26 : 13 + 14 * phase) * s, fou ? Pinceau(0xFFD740) : clair, true);
                        dc.DrawText(texte, e(fou ? new Point(o.Tete.X + 34, o.Tete.Y - 34) : o.M1 + new Vector(14, -34)) - new Vector(texte.Width / 2, 0));
                        break;
                    }
                case "gentil":
                    aussi("telephone");
                    if (phase > 0.5) aussi("coeur");
                    break;
                case "mechant":
                    {
                        aussi("telephone");
                        double k = Math.Max(0, Math.Min(1, (phase - 0.45) / 0.12));      // un petit nuage vient pleuvoir sur lui, et sur lui seul
                        if (k <= 0) break;
                        Point c = o.Tete + new Vector(0, -38);
                        for (int i = 0; i < 5; i++)
                        {
                            double m = (6 * phase + i * 0.37) % 1;
                            dc.DrawLine(Dessin.Plume(Teinte(0x64B5F6, k * (1 - m)), Math.Max(1.5, epaisseur * 0.35)), e(c + new Vector(-16 + 8 * i, 8 + 34 * m)), e(c + new Vector(-17 + 8 * i, 14 + 34 * m)));
                        }
                        foreach (Vector v in new[] { new Vector(-12, 2), new Vector(0, -4), new Vector(12, 2), new Vector(0, 4) }) dc.DrawEllipse(Pinceau(0x78808C, k), null, e(c + v), 12 * s, 8 * s);
                        break;
                    }
                case "montage":
                    {
                        // l'écran de montage flotte devant lui ; un clip passe d'une main à l'autre
                        dc.DrawRoundedRectangle(Pinceau(0x20242C, 0.75), fin, new Rect(e(new Point(46, -132)), e(new Point(122, -52))), 3 * s, 3 * s);
                        Forme(dc, Teinte(0xF4F4F8), null, e(new Point(78, -118)), e(new Point(78, -98)), e(new Point(94, -108)));
                        int[] clips = { 0xFF5252, 0x40C4FF, 0x69F0AE, 0xFFD740 };
                        for (int i = 0; i < 4; i++)
                            if (i != 1) dc.DrawRectangle(Pinceau(clips[i]), null, new Rect(e(new Point(52 + 17 * i, -74)), e(new Point(67 + 17 * i, -62))));
                        double k = (1 - Math.Cos(f)) / 2;
                        Point c = new Point(48 + 30 * (1 - k), -76 - 34 * k);
                        dc.DrawRectangle(Pinceau(clips[1]), fin, new Rect(e(c + new Vector(-7, -6)), e(c + new Vector(8, 6))));
                        break;
                    }
                case "zoom":
                    {
                        double k = (1 - Math.Cos(f)) / 2, l = 15 + 13 * k;
                        Point c = new Point(88, -96);
                        dc.DrawRectangle(Pinceau(0x81D4FA), gris, new Rect(e(c + new Vector(-l, -l * 0.8)), e(c + new Vector(l, l * 0.8))));
                        dc.DrawEllipse(Pinceau(0xFFD740), null, e(c + new Vector(-l * 0.45, -l * 0.35)), l * 0.18 * s, l * 0.18 * s);
                        Forme(dc, Teinte(0x43A047), null, e(c + new Vector(-l * 0.6, l * 0.72)), e(c + new Vector(l * 0.15, -l * 0.3)), e(c + new Vector(l * 0.9, l * 0.72)));
                        break;
                    }
                // --- les dessins de son crayon
                case "cercle":
                    {
                        // la pointe du crayon laisse une trace : on refait le chemin du bras jusqu'ici
                        aussi("crayon");
                        Pen trace = Dessin.Plume(Teinte(0xFFD54F), Math.Max(2, epaisseur * 0.45));
                        double bras = (o.C1 - o.Cou).Length, reste = (o.M1 - o.C1).Length + 14;
                        Point avant = new Point();
                        for (int i = 0; i <= 32 * phase; i++)
                        {
                            double[] angles = Biblio.BrasCercle(i / 32.0);
                            double a = angles[0] * Math.PI / 180, b = a + angles[1] * Math.PI / 180;
                            Point ici = o.Cou + new Vector(Math.Sin(a), Math.Cos(a)) * bras + new Vector(Math.Sin(b), Math.Cos(b)) * reste;
                            if (i > 0) dc.DrawLine(trace, e(avant), e(ici));
                            avant = ici;
                        }
                        break;
                    }
                case "creature":
                    {
                        // elle naît trait après trait, ouvre les yeux, puis fonce en montrant les dents
                        aussi("crayon");
                        double nait = Math.Min(1, phase / 0.46), part = Math.Max(0, (phase - 0.6) / 0.34);
                        if (part >= 1) break;
                        Pen trace = Dessin.Plume(Teinte(0xFFD54F, 1 - part * part), Math.Max(2.5, epaisseur * 0.6));
                        Point c = new Point(92 + 52 * part, -74 + 5 * Math.Sin(4 * f));
                        Func<int, Point> contour = i =>
                        {
                            double a = Math.PI / 2 + 2 * Math.PI * i / 20, r = i % 20 == 8 || i % 20 == 12 ? 33 : 19;      // deux cornes
                            return e(c + new Vector(r * Math.Cos(a), r * Math.Sin(a)));
                        };
                        for (int i = 0; i < 20 * nait; i++) dc.DrawLine(trace, contour(i), contour(i + 1));
                        if (phase < 0.4) break;
                        dc.DrawLine(trace, e(c + new Vector(-9, -7)), e(c + new Vector(-3, -4)));
                        dc.DrawLine(trace, e(c + new Vector(9, -7)), e(c + new Vector(3, -4)));
                        double gueule = part > 0 ? 4 + 4 * Math.Abs(Math.Sin(5 * f)) : 2;
                        for (int i = 0; i < 4; i++) dc.DrawLine(trace, e(c + new Vector(-10 + 5 * i, i % 2 == 0 ? 5 : 5 + gueule)), e(c + new Vector(-5 + 5 * i, i % 2 == 0 ? 5 + gueule : 5)));
                        break;
                    }
                // --- le combat
                case "champ":
                    {
                        double k = 0.5 + 0.5 * Math.Sin(2 * f);
                        dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(38, couleur.R, couleur.G, couleur.B)), Dessin.Plume(Color.FromArgb((byte)(120 + 110 * k), couleur.R, couleur.G, couleur.B), epaisseur * 0.5), e(new Point(8, -52)), 66 * s, 64 * s);
                        double choc = 2 * phase % 1;                  // les coups qui frappent le dôme
                        double angle = phase < 0.5 ? -0.5 : 0.15;
                        Point c = new Point(8 + 66 * Math.Cos(angle), -52 + 64 * Math.Sin(angle));
                        for (int i = -1; i <= 1; i++)
                        {
                            Vector d = new Vector(Math.Cos(angle + 0.7 * i), Math.Sin(angle + 0.7 * i));
                            dc.DrawLine(Dessin.Plume(Teinte(0xF4F4F8, 1 - choc), epaisseur * 0.4), e(c + d * (4 + 14 * choc)), e(c + d * (9 + 20 * choc)));
                        }
                        break;
                    }
                case "parefleches":
                    {
                        aussi("epee");
                        double[] hx = { 8, 45, 25, 54, -8, 46, 19, 56 }, hy = { -130, -40, -125, -50, -140, -34, -135, -46 };
                        for (int i = 0; i < 8; i++)
                        {
                            double choc = 0.0929 * (i + 1), vient = (phase - choc + 0.13) / 0.13, part = (phase - choc) / 0.11;
                            if (vient < 0 || part > 1) continue;
                            Point pointe = vient < 1 ? new Point(168 + (hx[i] - 168) * vient, hy[i]) : new Point(hx[i] + 50 * part, hy[i] - 56 * part + 70 * part * part);
                            double a = vient < 1 ? 0 : 7 * part;
                            Vector axe = new Vector(Math.Cos(a), Math.Sin(a)), travers = new Vector(-axe.Y, axe.X);
                            Pen hampe = Dessin.Plume(Teinte(0xC89B5A, vient < 1 ? 1 : 1 - part), Math.Max(2, epaisseur * 0.4)), fer = Dessin.Plume(Teinte(0xE8E8EE, vient < 1 ? 1 : 1 - part), Math.Max(2, epaisseur * 0.45));
                            dc.DrawLine(hampe, e(pointe), e(pointe + axe * 26));
                            foreach (int c in new[] { -1, 1 })
                            {
                                dc.DrawLine(fer, e(pointe), e(pointe + axe * 6 + travers * (4 * c)));
                                dc.DrawLine(fer, e(pointe + axe * 22), e(pointe + axe * 28 + travers * (4 * c)));
                            }
                        }
                        break;
                    }
                case "gants":
                    foreach (Point m in new[] { o.M1, o.M2 }) dc.DrawEllipse(Pinceau(0xE53935), Dessin.Plume(Teinte(0x8E1B1B), Math.Max(1, epaisseur * 0.25)), e(m), 7 * s, 7 * s);
                    break;
                // --- sur son chemin
                case "pont":
                    for (int i = 0; i < 4; i++)                  // il recule d'un bloc par cycle : chaque bloc posé s'éloigne devant lui
                    {
                        double x = 12 + 27.2 * (i + phase), force = 1 - (i + phase) / 4;
                        dc.DrawRectangle(Pinceau(0xB8945F, force), Dessin.Plume(Teinte(0x7E6237, force), Math.Max(1, epaisseur * 0.25)), new Rect(e(new Point(x, -11)), e(new Point(x + 26, 0))));
                    }
                    break;
                case "eclabousses":
                    for (int i = 0; i < 8; i++)
                    {
                        double k = (2 * phase + i % 4 / 4.0) % 1, x = (i < 4 ? -6 - 46 * k : 10 + 16 * k) + 5 * Math.Sin(3 * i);
                        dc.DrawEllipse(Pinceau(0x64B5F6, 0.9 * (1 - k)), null, e(new Point(x, -(14 + 4 * (i % 3)) * 4 * k * (1 - k))), 2.6 * s, 2.6 * s);
                    }
                    dc.DrawLine(Dessin.Plume(Teinte(0x64B5F6, 0.6), Math.Max(2, epaisseur * 0.5)), e(new Point(-40, 0)), e(new Point(34, 0)));
                    break;
                case "bulles":
                    for (int i = 0; i < 4; i++)
                    {
                        double k = (phase + i / 4.0) % 1;
                        dc.DrawEllipse(null, Dessin.Plume(Teinte(0x90CAF9, 1 - k), Math.Max(1.2, epaisseur * 0.25)), e(o.Tete + new Vector(13 + 5 * Math.Sin(7 * k + i), -8 - 62 * k)), (2 + 3.5 * k) * s, (2 + 3.5 * k) * s);
                    }
                    break;
                case "carton":
                    {
                        Point c = Milieu(o.M1, o.M2) + new Vector(4, -10);
                        dc.DrawRectangle(Pinceau(0xC49A6C), Dessin.Plume(Teinte(0x8A6238), Math.Max(1, epaisseur * 0.3)), new Rect(e(c + new Vector(-15, -13)), e(c + new Vector(15, 12))));
                        dc.DrawRectangle(Pinceau(0xE8D2A8), null, new Rect(e(c + new Vector(-3, -13)), e(c + new Vector(3, -3))));
                        break;
                    }
                case "lassotourne":
                    {
                        Pen corde = Dessin.Plume(Teinte(0xC89B5A), Math.Max(2, epaisseur * 0.4));
                        Point c = o.M1 + new Vector(9 * Math.Cos(3 * f), -13);
                        dc.DrawLine(corde, e(o.M1), e(c));
                        dc.DrawEllipse(null, corde, e(c), 25 * s, 7 * s);
                        break;
                    }
                // --- ce qu'il ressent, ce qu'il choisit, ce qu'il gagne
                case "larmes":
                    if (phase > 0.33 && phase < 0.68)
                        for (int i = 0; i < 4; i++)
                        {
                            double k = (7 * phase + i / 4.0) % 1;
                            dc.DrawEllipse(Pinceau(0x64B5F6, 1 - 0.7 * k), null, e(o.Tete + new Vector(10 + 5 * k + i % 2 * 4, 2 + 34 * k)), 2.2 * s, 3.2 * s);
                        }
                    else aussi("coeur");
                    break;
                case "deuxchoix":
                    aussi("question");
                    if (!Dessin.Icone(dc, Textures.Lire("item/apple"), o.M1 + new Vector(2, -8), 22, 0, e, s)) dc.DrawEllipse(Pinceau(0xE53935), null, e(o.M1 + new Vector(2, -7)), 6 * s, 6 * s);
                    if (!Dessin.Icone(dc, Textures.Lire("item/cookie"), o.M2 + new Vector(2, -8), 22, 0, e, s)) dc.DrawEllipse(Pinceau(0xD39A52), null, e(o.M2 + new Vector(2, -7)), 6 * s, 6 * s);
                    break;
                case "arrivee":
                    aussi("note");
                    Confettis(dc, e, s, (phase - 0.18) / 0.8);
                    break;
                case "vainqueur":
                    Dessiner(dc, "podium", o, e, s, phase, couleur, epaisseur);
                    Confettis(dc, e, s, (phase - 0.26) / 0.7);
                    break;
                case "pendule":                                      // l'hypnotiseur balance sa montre, puis la range
                    if (phase < 0.56)
                    {
                        double a = 0.6 * Math.Sin(2 * Math.PI * phase / 0.176);
                        Point bout = o.M1 + new Vector(26 * Math.Sin(a), 26 * Math.Cos(a));
                        dc.DrawLine(fin, e(o.M1), e(bout));
                        dc.DrawEllipse(Pinceau(0xFFD740), Dessin.Plume(Teinte(0xA87B12), Math.Max(1, epaisseur * 0.25)), e(bout), 5 * s, 5 * s);
                    }
                    break;
                default: return Suite(dc, objet, o, e, s, phase, couleur, epaisseur);
            }
            return true;
        }

        // ------------------------------------------------------------ vingt-quatrième fournée

        delegate void Polygone(int teinte, params double[] xy);

        // Un visage dans le rond de la tête : 0 neutre, 1 joie, 2 tristesse, 3 colère, 4 surprise.
        static void Visage(DrawingContext dc, Func<double, double, Point> q, double r, int humeur, double epaisseur)
        {
            Pen t = Dessin.Plume(Teinte(0x2A2A33), Math.Max(1.4, epaisseur * 0.28));
            dc.DrawEllipse(Pinceau(0xFDFDFD), null, q(0, 0), 0.86 * r, 0.86 * r);
            foreach (double a in new[] { -0.05, 0.5 })
            {
                if (humeur == 1) { dc.DrawLine(t, q(a - 0.15, 0.12), q(a, 0.32)); dc.DrawLine(t, q(a, 0.32), q(a + 0.15, 0.12)); }
                else dc.DrawEllipse(t.Brush, null, q(a, 0.16), (humeur == 4 ? 0.17 : 0.1) * r, (humeur == 4 ? 0.22 : 0.12) * r);
            }
            if (humeur == 3) { dc.DrawLine(t, q(-0.3, 0.58), q(0.12, 0.36)); dc.DrawLine(t, q(0.72, 0.58), q(0.34, 0.36)); }
            if (humeur == 2) { dc.DrawLine(t, q(-0.26, 0.4), q(0.08, 0.56)); dc.DrawLine(t, q(0.7, 0.4), q(0.36, 0.56)); }
            if (humeur == 4) { dc.DrawEllipse(t.Brush, null, q(0.22, -0.36), 0.15 * r, 0.2 * r); return; }
            double creux = humeur == 1 ? 0.3 : humeur == 2 ? -0.22 : humeur == 3 ? -0.1 : 0.08;
            for (int i = 0; i < 6; i++)
            {
                double a = -1 + i / 3.0, b = a + 1 / 3.0;
                dc.DrawLine(t, q(0.22 + 0.36 * a, -0.36 - creux * (1 - a * a) + creux * 0.4), q(0.22 + 0.36 * b, -0.36 - creux * (1 - b * b) + creux * 0.4));
            }
        }

        // Les accessoires de cette fournée, écrits en nombres pour rester courts : T trait, D ovale, R rectangle, P polygone.
        static bool Suite(DrawingContext dc, string objet, Dessin.Os o, Func<Point, Point> e, double s, double phase, Color couleur, double epaisseur)
        {
            double f = 2 * Math.PI * phase;
            Pen bord = Dessin.Plume(Color.FromArgb(150, 20, 20, 30), Math.Max(1, epaisseur * 0.18));
            Vector av = o.M1 - o.C1, av2 = o.M2 - o.C2, haut = o.Tete - o.Cou, dos = o.Cou - o.Hanche;
            if (av.Length > 0.01) av.Normalize();
            if (av2.Length > 0.01) av2.Normalize();
            if (haut.Length > 0.01) haut.Normalize();
            if (dos.Length > 0.01) dos.Normalize();
            Vector n = new Vector(-av.Y, av.X), avant = new Vector(-haut.Y, haut.X);
            Point m = Milieu(o.M1, o.M2), tete = o.Tete;
            double r = o.Rayon;
            double sens = e(new Point(1, 0)).X < e(new Point(0, 0)).X ? -1 : 1;      // tourné vers la gauche : ce qui se lit ne doit pas être à l'envers
            Func<double, double, Point> q = (a, h) => e(tete + avant * (a * r) + haut * (h * r));
            Action<string> aussi = autre => Dessin.Objet(dc, autre, o, e, s, phase, couleur, epaisseur);
            Action<int, double, double, double, double, double> T = (c, g, x1, y1, x2, y2) => dc.DrawLine(Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(new Point(x1, y1)), e(new Point(x2, y2)));
            Action<int, double, Point, Point> V = (c, g, a, b) => dc.DrawLine(Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(a), e(b));
            Action<int, double, double, double, double, double> D = (c, op, x, y, rx, ry) => dc.DrawEllipse(Pinceau(c, op), null, e(new Point(x, y)), Math.Abs(rx) * s, Math.Abs(ry) * s);
            Action<int, double, double, double, double> R = (c, x, y, w, h) => dc.DrawRectangle(Pinceau(c), bord, new Rect(e(new Point(x, y)), e(new Point(x + w, y + h))));
            Polygone P = (c, xy) => { var pts = new Point[xy.Length / 2]; for (int i = 0; i < pts.Length; i++) pts[i] = e(new Point(xy[2 * i], xy[2 * i + 1])); Forme(dc, Teinte(c), bord, pts); };
            Action<int, double, double, double> Dome = (c, x, rx, ry) =>
            {
                var pts = new Point[17];
                for (int i = 0; i < 17; i++) pts[i] = e(new Point(x - rx * Math.Cos(Math.PI * i / 16), -ry * Math.Sin(Math.PI * i / 16)));
                Forme(dc, Teinte(c), bord, pts);
            };
            Func<double, double> K = u => { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); };
            int[] gaies = { 0xE53935, 0xFFB300, 0x43A047, 0x1E88E5, 0x8E24AA };
            switch (objet)
            {
                // --- en chemin
                case "cachette":                                     // un carton retourné : on ne voit que ses pieds et ses yeux
                    R(0xC49A6C, -28, -89, 90, 79); T(0x8A6238, 2, -28, -66, 62, -66); R(0x2A1D14, 34, -56, 22, 8);
                    D(0xFFFFFF, 1, 41, -52, 2.6, 2.6); D(0xFFFFFF, 1, 50, -52, 2.6, 2.6);
                    break;
                case "ballontete":
                    D(0xE53935, 1, tete.X + 2.5 * Math.Sin(f), tete.Y - r - 12, 12, 12); D(0xFFFFFF, 0.5, tete.X - 4 + 2.5 * Math.Sin(f), tete.Y - r - 16, 3, 3);
                    break;
                case "grosballon":                                   // ils restent en place pendant qu'il avance
                    foreach (double x in new[] { -140 * phase, 140 * (1 - phase) })
                    {
                        double k = Math.Max(0, 1 - Math.Abs(x) / 24);
                        D(0xE53935, 1, x, -20 + 3 * k, 22 + 3 * k, 20 - 3 * k); D(0xFFFFFF, 0.4, x - 8, -28 + 5 * k, 6, 4);
                    }
                    break;
                case "boulecirque":
                    D(0x1E88E5, 1, 0, -28, 28, 28);
                    for (int i = 0; i < 3; i++) { double a = f + i * Math.PI / 3; T(0xFFD740, 3.5, -25 * Math.Cos(a), -28 - 25 * Math.Sin(a), 25 * Math.Cos(a), -28 + 25 * Math.Sin(a)); }
                    break;
                case "ailes":
                    {
                        Vector d = new Vector(dos.Y, -dos.X);
                        Point b = o.Cou - dos * 8;
                        double w = 0.55 * Math.Sin(f);
                        foreach (double k in new[] { 0.35, 0.0 })
                        {
                            Vector h = d * Math.Cos(w + k) - dos * Math.Sin(w + k), l = d * Math.Cos(w + k + 0.9) - dos * Math.Sin(w + k + 0.9);
                            Forme(dc, Teinte(k > 0 ? 0xCFD8DC : 0xF7F9FB), bord, e(b), e(b + h * 30 + dos * 5), e(b + h * 52), e(b + h * 36 + l * 14), e(b + h * 20 + l * 25), e(b + l * 24), e(b - dos * 12));
                        }
                        break;
                    }
                case "balaivolant":
                    {
                        Point h = o.Hanche + new Vector(0, 3);
                        Vector a = o.M1 - h;
                        if (a.Length > 0.01) a.Normalize();
                        Vector c = new Vector(-a.Y, a.X);
                        Point b = h - a * 30;
                        V(0x8D5A2B, 4.5, o.M1 + a * 15, b);
                        Forme(dc, Teinte(0xE0A84E), bord, e(b + c * 3), e(b - c * 3), e(b - a * 28 - c * (10 + Math.Sin(f))), e(b - a * 28 + c * (10 + Math.Sin(f))));
                        break;
                    }
                case "abeille":
                    {
                        double x = o.Hanche.X + 4, y = o.Hanche.Y + 15, w = 4 * Math.Sin(4 * f);
                        D(0xE1F5FE, 0.75, x - 20, y - 28, 9, 17 + w); D(0xE1F5FE, 0.6, x - 34, y - 22, 8, 14 - w);
                        P(0x2A1D14, x - 32, y - 4, x - 46, y + 2, x - 32, y + 6);
                        D(0xFFC107, 1, x, y, 34, 18); T(0x2A1D14, 6, x - 16, y - 13, x - 16, y + 13); T(0x2A1D14, 6, x, y - 15, x, y + 15);
                        D(0xFFC107, 1, x + 34, y - 4, 12, 12); D(0x2A1D14, 1, x + 39, y - 6, 2.4, 3.2); T(0x2A1D14, 2, x + 38, y - 14, x + 47, y - 25); T(0x2A1D14, 2, x + 33, y - 15, x + 38, y - 28);
                        break;
                    }
                case "ballons": case "ballonfil":
                    {
                        double[] dx = { -27, -9, 11, 28, 1 }, dy = { -46, -62, -64, -47, -42 };
                        int combien = objet == "ballons" ? 5 : 1;
                        for (int i = 0; i < combien; i++)
                        {
                            double x = o.M1.X + (combien == 1 ? -8 : dx[i]) + 4 * Math.Sin(f + i), y = o.M1.Y + (combien == 1 ? -56 : dy[i]);
                            T(0xBDBDBD, 1.2, o.M1.X, o.M1.Y, x, y + 14); D(gaies[i], 1, x, y, 12, 14.5); D(0xFFFFFF, 0.45, x - 4, y - 5, 2.5, 4);
                        }
                        break;
                    }
                case "cannemarche":
                    T(0x8D5A2B, 4, o.M1.X, o.M1.Y - 2, o.M1.X + 3, Math.Max(-2, o.M1.Y)); T(0x8D5A2B, 4, o.M1.X, o.M1.Y - 2, o.M1.X - 8, o.M1.Y - 4);
                    break;
                case "tableau":
                    {
                        double x = m.X + 8, y = m.Y - 4;
                        R(0xC9A227, x - 26, y - 20, 52, 40); R(0x81D4FA, x - 21, y - 15, 42, 30); D(0xFFEB3B, 1, x + 11, y - 7, 4.5, 4.5);
                        P(0x66BB6A, x - 21, y + 15, x - 21, y + 4, x - 6, y - 4, x + 8, y + 5, x + 21, y + 1, x + 21, y + 15);
                        break;
                    }
                case "escalator":                                    // les marches descendent, il monte : il reste sur place
                    for (int i = 0; i < 10; i++)
                    {
                        double x = -84 + 24 * i - 48 * phase % 24, y = -40 - x * 16 / 24;
                        if (y > -8 || x > 116) continue;
                        R(0x90A4AE, x, y, 24, Math.Min(22, -y)); T(0xFFD54F, 1.6, x + 1, y, x + 23, y);
                    }
                    T(0x37474F, 5, -56, -52, 116, -167);
                    break;
                case "buisson":
                    D(0x2E7D32, 1, 64, -15, 17, 15); D(0x388E3C, 1, 28, -15, 17, 15); D(0x43A047, 1, 46, -24, 21, 22); D(0x43A047, 1, 44, -9, 24, 9);
                    D(0xE53935, 1, 38, -26, 2.2, 2.2); D(0xE53935, 1, 54, -17, 2.2, 2.2); D(0xE53935, 1, 50, -34, 2.2, 2.2);
                    break;
                case "cochon":
                    {
                        double x = o.Hanche.X + 4, y = o.Hanche.Y + 2;
                        for (int i = 0; i < 4; i++) T(0xD9868F, 7, x - 22 + 14 * i, y + 20, x - 22 + 14 * i + 9 * Math.Sin(f + 1.7 * i), Math.Min(-3, -3 - 5 * Math.Sin(f + 1.7 * i)));
                        R(0xF4A6AD, x - 30, y, 60, 26); R(0xF4A6AD, x + 25, y - 9, 25, 24); R(0xE27D88, x + 49, y + 1, 6, 9); R(0x2A1D14, x + 40, y - 2, 3, 4);
                        break;
                    }
                case "echasses":
                    foreach (Point[] k in new[] { new[] { o.M2, o.P2 }, new[] { o.M1, o.P1 } })
                    {
                        Vector d = k[1] - k[0];
                        if (d.Length > 0.01) d.Normalize();
                        V(0xC08A4A, 4, k[0] - d * 6, k[1] + d * 40); T(0x8A5A2B, 5, k[1].X - 3, k[1].Y + 2, k[1].X + 8, k[1].Y + 2);
                    }
                    break;
                case "lampe":
                    {
                        Point b = o.M1 + av * 7;
                        Forme(dc, Teinte(0xFFF59D, 0.38), null, e(b + n * 4), e(b - n * 4), e(b + av * 96 - n * 32), e(b + av * 96 + n * 32));
                        V(0x455A64, 7, o.M1 - av * 4, b);
                        break;
                    }
                case "bulle":
                    {
                        Point c = Milieu(o.Cou, o.Hanche) + new Vector(0, 2);
                        dc.DrawEllipse(Pinceau(0xB3E5FC, 0.22), Dessin.Plume(Teinte(0x81D4FA, 0.9), Math.Max(1.5, 2 * s)), e(c), (64 + 2 * Math.Sin(f)) * s, (64 - 2 * Math.Sin(f)) * s);
                        D(0xFFFFFF, 0.65, c.X - 30, c.Y - 36, 6, 10);
                        break;
                    }
                case "pilelivres":
                    for (int i = 0; i < 9; i++) { double x = m.X + 5 + 0.42 * i * i * Math.Sin(f), y = m.Y - 6.8 * i; R(gaies[(i * 3 + 1) % 5], x - 14 + i % 3, y - 6, 26, 6); }
                    break;

                // --- un trait, un rond : de quoi s'amuser
                case "zigzag":
                    {
                        Vector d = o.M2 - o.M1, c = new Vector(-d.Y, d.X);
                        if (c.Length > 0.01) c.Normalize();
                        Point a = o.M1;
                        for (int i = 1; i <= 12; i++) { Point b = o.M1 + d * (i / 12.0) + c * (i == 12 ? 0 : i % 2 == 0 ? 9 : -9); V(0xFFD54F, 3, a, b); a = b; }
                        aussi("note");
                        break;
                    }
                case "ressort":
                    {
                        double y = Math.Max(o.P1.Y, o.P2.Y);
                        Point a = new Point(0, -1);
                        for (int i = 1; i <= 9; i++) { Point b = new Point(i == 9 ? 0 : i % 2 == 0 ? 11 : -11, -1 + (y + 1) * i / 9.0); V(0xB0BEC5, 3.5, a, b); a = b; }
                        T(0x78909C, 5, -13, y + 1, 13, y + 1);
                        break;
                    }
                case "cordevibre":
                    if (phase > 0.28 && phase < 0.4) { T(0x40C4FF, 2.5, 48, 0, o.M1.X, o.M1.Y); T(0x40C4FF, 2.5, o.M1.X, o.M1.Y, 48, -190); break; }
                    {
                        double ampleur = phase < 0.4 ? 0 : 17 * Math.Exp(-5 * (phase - 0.4));
                        Point a = new Point(48, 0);
                        for (int i = 1; i <= 38; i++) { Point b = new Point(48 + ampleur * Math.Sin(Math.PI * i * 4 / 38) * Math.Cos(70 * phase), -5 * i); V(0x40C4FF, 2.5, a, b); a = b; }
                        if (phase > 0.4 && phase < 0.8) aussi("note");
                        break;
                    }
                case "rond":                                         // il l'attrape, conduit, dribble, le lance, et finit dans le cerceau
                    {
                        Pen trait = Dessin.Plume(Teinte(0xFFD54F), Math.Max(2, 3 * s));
                        Point c;
                        double rx = 13, ry = 13;
                        if (phase < 0.14) { double k = K(phase / 0.14); c = new Point(52 + (o.M1.X - 52) * k, -215 + (o.M1.Y + 215) * k); }
                        else if (phase < 0.21) c = o.M1;
                        else if (phase < 0.36)
                        {
                            c = m;
                            double a = Math.Atan2(o.M1.Y - o.M2.Y, 14);
                            for (int i = 0; i < 3; i++) V(0xFFD54F, 2.5, c, c + new Vector(Math.Cos(a + 2.1 * i), Math.Sin(a + 2.1 * i)) * 13);
                        }
                        else if (phase < 0.58) { double k = Math.Abs(Math.Cos((phase - 0.36) * 7200 / 500 * Math.PI)); c = new Point(o.M1.X + 4, -13 + (Math.Min(o.M1.Y + 15, -20) + 13) * k); }
                        else if (phase < 0.69) c = m;
                        else if (phase < 0.86) { double k = (phase - 0.69) / 0.17; c = new Point(m.X * (1 - k), -150 - 100 * 4 * k * (1 - k) * 0.9 + 106 * k * k); rx = 13 + 13 * k; ry = 13 - 7 * k; }
                        else { c = o.Hanche + new Vector(4 * Math.Cos(5 * f), -2); rx = 26; ry = 6; }
                        dc.DrawEllipse(null, trait, e(c), rx * s, ry * s);
                        break;
                    }
                case "visages":
                    Visage(dc, q, r * s, phase < 0.06 ? 0 : phase < 0.27 ? 1 : phase < 0.48 ? 2 : phase < 0.69 ? 3 : phase < 0.87 ? 4 : 1, epaisseur);
                    break;
                case "moustache":
                    if (phase < 0.5) aussi("crayon");
                    if (phase > 0.3) foreach (double a in new[] { 0.12, 0.72 }) dc.DrawEllipse(Pinceau(0x6D3F1F), Dessin.Plume(Teinte(0xFFE0B2), Math.Max(1, epaisseur * 0.16)), q(a, -0.32), 0.42 * r * s, 0.22 * r * s);
                    break;
                case "doigts":
                    foreach (bool droite in new[] { false, true })
                        for (int j = -2; j <= 2; j++)
                        {
                            Vector d = droite ? av : av2;
                            double a = Math.Atan2(d.Y, d.X) + j * 0.42 + 0.12 * Math.Sin(2 * f + j);
                            Point main = droite ? o.M1 : o.M2;
                            dc.DrawLine(Dessin.Plume(couleur, Math.Max(1.4, epaisseur * 0.4)), e(main), e(main + new Vector(Math.Cos(a), Math.Sin(a)) * (j == -2 ? 7 : 10)));
                        }
                    break;

                // --- sur scène et à la fête
                case "assiette":
                    {
                        double x = o.M1.X + 2 * Math.Sin(f), y = o.M1.Y - 44;
                        T(0xC08A4A, 2.5, o.M1.X, o.M1.Y, x, y);
                        dc.PushTransform(new RotateTransform(9 * Math.Sin(2 * f), e(new Point(x, y)).X, e(new Point(x, y)).Y));
                        D(0xECEFF1, 1, x, y - 2, 21, 5); D(0x64B5F6, 1, x, y - 3, 11, 2.4);
                        dc.Pop();
                        break;
                    }
                case "bouteille":                                    // lancée, elle tourne, et retombe debout
                    {
                        double k = (phase - 0.18) / 0.24, a = 0, x, y;
                        if (k < 0) { x = o.M1.X; y = o.M1.Y + 5; }
                        else if (k < 1) { x = 40 + 26 * k; y = -84 * (1 - k) - 13 * k - 330 * k * (1 - k); a = 2 * Math.PI * k; }
                        else { x = 66; y = -13; a = 0.3 * Math.Sin(80 * phase) * Math.Exp(-18 * (phase - 0.42)); }
                        Vector u = new Vector(Math.Sin(a), -Math.Cos(a));
                        Point c = new Point(x, y);
                        V(0x4FC3F7, 10, c - u * 8, c + u * 5); V(0xB3E5FC, 5, c + u * 8, c + u * 12); V(0x1565C0, 5.5, c + u * 14, c + u * 15);
                        break;
                    }
                case "cornemuse":
                    aussi("note");
                    T(0x3E2723, 3, m.X - 10, m.Y - 6, m.X - 28, m.Y - 46); T(0x3E2723, 3, m.X - 6, m.Y - 8, m.X - 17, m.Y - 52); T(0x3E2723, 3, m.X - 2, m.Y - 8, m.X - 6, m.Y - 48);
                    D(0xF5F5F5, 1, m.X - 28, m.Y - 46, 3, 3); D(0xF5F5F5, 1, m.X - 17, m.Y - 52, 3, 3); D(0xF5F5F5, 1, m.X - 6, m.Y - 48, 3, 3);
                    D(0xC62828, 1, m.X - 3, m.Y, 16 + Math.Sin(f), 11 + Math.Sin(f)); T(0xFFD54F, 1.5, m.X - 14, m.Y - 4, m.X + 9, m.Y + 4); T(0x2E7D32, 1.5, m.X - 12, m.Y + 5, m.X + 7, m.Y - 6);
                    T(0x3E2723, 2.5, m.X + 4, m.Y - 7, tete.X + 10, tete.Y + 6); T(0x3E2723, 3.5, m.X + 8, m.Y + 6, m.X + 16, m.Y + 30);
                    break;
                case "maracas":
                    aussi("note");
                    foreach (bool droite in new[] { false, true })
                    {
                        Point main = droite ? o.M1 : o.M2;
                        Vector d = droite ? av : av2;
                        V(0x8D5A2B, 3.5, main, main + d * 8); Point b = main + d * 15; D(droite ? 0xE53935 : 0x43A047, 1, b.X, b.Y, 7.5, 8); D(0xFFD54F, 1, b.X, b.Y, 7.5, 2);
                    }
                    break;
                case "blocnotes":
                    R(0x8D6E63, o.M2.X - 4, o.M2.Y - 20, 26, 32); R(0xFAFAFA, o.M2.X - 1, o.M2.Y - 15, 20, 24);
                    for (int i = 0; i < 4; i++) T(0x90A4AE, 1.2, o.M2.X + 2, o.M2.Y - 11 + 5 * i, o.M2.X + 15 - 3 * (i % 2), o.M2.Y - 11 + 5 * i);
                    T(0x1E88E5, 2.6, o.M1.X + 4, o.M1.Y - 8, o.M1.X - 4, o.M1.Y + 6);
                    break;
                case "note10":
                    T(0x8D5A2B, 4, m.X, m.Y + 6, m.X, m.Y - 10); R(0xFAFAFA, m.X - 22, m.Y - 38, 44, 30); T(0xE53935, 4, m.X - 10 * sens, m.Y - 31, m.X - 10 * sens, m.Y - 15);
                    dc.DrawEllipse(null, Dessin.Plume(Teinte(0xE53935), Math.Max(2, 4 * s)), e(new Point(m.X + 6 * sens, m.Y - 23)), 6 * s, 8 * s);
                    break;
                case "ile":
                    foreach (double x in new[] { -104.0, 78 }) T(0x4FC3F7, 3, x, -2 + Math.Sin(f), x + 26, -2 - Math.Sin(f));
                    T(0x8D5A2B, 6, -46, -8, -53, -58); T(0x8D5A2B, 6, -53, -58, -46, -104);
                    foreach (Point b in new[] { new Point(-86, -96), new Point(-74, -124), new Point(-42, -132), new Point(-14, -118), new Point(-8, -92) }) T(0x43A047, 6, -46, -105, b.X, b.Y + 2 * Math.Sin(f));
                    D(0x6D4C41, 1, -50, -99, 4, 4); D(0x6D4C41, 1, -42, -98, 4, 4); Dome(0xFFE082, 0, 76, 15);
                    break;
                case "globe":
                    {
                        double k = Math.Max(0, Math.Min(1, (phase - 0.12) / 0.5)), tour = 15 * (1 - (1 - k) * (1 - k));
                        T(0x8D5A2B, 5, 60, 0, 60, -34); T(0x8D5A2B, 6, 47, -2, 73, -2); D(0x1E88E5, 1, 60, -56, 21, 21);
                        for (int i = 0; i < 4; i++) { double a = tour + i * Math.PI / 2, v = Math.Sin(a); if (v > 0.05) D(0x66BB6A, 1, 60 + 16 * Math.Cos(a), -56 + (i % 2 == 0 ? -6 : 6), 6.5 * v, 7); }
                        T(0xFFD54F, 2.5, 60, -35, 60, -33); D(0xFFD54F, 1, 60, -78, 2.5, 2.5);
                        break;
                    }
                case "cristal":
                    P(0x6A1B9A, 30, -36, 76, -36, 82, 0, 24, 0); R(0xFFD54F, 45, -40, 16, 5); D(0xB388FF, 0.35, 53, -52, 20 + 2 * Math.Sin(2 * f), 20 + 2 * Math.Sin(2 * f)); D(0x9575CD, 0.95, 53, -52, 13, 13); D(0xFFFFFF, 0.75, 48, -57, 3, 4);
                    for (int i = 0; i < 3; i++) D(0xFFF59D, 1, 53 + 7 * Math.Cos(f + 2.1 * i), -52 + 6 * Math.Sin(2 * f + 2.1 * i), 1.6, 1.6);
                    break;
                case "attrapeblocs":
                    for (int j = 0; j < 2; j++)
                    {
                        double k = (phase + 0.5 * j) % 1, y = -290 + (m.Y - 18 + 290) * k * k;
                        R(gaies[j * 3], j == 0 ? -22 : 6, y - 16, 16, 16);
                    }
                    P(0x8D5A2B, m.X - 21, m.Y - 24, m.X - 17, m.Y - 1, m.X + 17, m.Y - 1, m.X + 21, m.Y - 24); T(0xFFD54F, 2.5, m.X - 18, m.Y - 9, m.X + 18, m.Y - 9);
                    break;
                case "parapluieretourne":
                    {
                        bool retourne = phase > 0.36;
                        double a = retourne ? 0.3 * Math.Sin(26 * phase) : 0;
                        Vector u = new Vector(Math.Sin(a), -Math.Cos(a)), c = new Vector(-u.Y, u.X);
                        Point h = o.M1 + u * 46;
                        V(0x455A64, 3, o.M1 - u * 4, h + u * 5);
                        if (!retourne) Forme(dc, Teinte(0xE53935), bord, e(h + u * 2), e(h + c * 16 - u * 4), e(h + c * 36 - u * 20), e(h + c * 12 - u * 15), e(h - c * 12 - u * 15), e(h - c * 36 - u * 20), e(h - c * 16 - u * 4));
                        else Forme(dc, Teinte(0xE53935), bord, e(h - u * 4), e(h + c * 14 + u * 4), e(h + c * 30 + u * 24), e(h + c * 10 + u * 12), e(h - c * 10 + u * 12), e(h - c * 30 + u * 24), e(h - c * 14 + u * 4));
                        break;
                    }
                case "eventail":
                    {
                        var pts = new List<Point> { e(o.M1) };
                        double a0 = Math.Atan2(av.Y, av.X);
                        for (int i = -4; i <= 4; i++) pts.Add(e(o.M1 + new Vector(Math.Cos(a0 + 0.24 * i), Math.Sin(a0 + 0.24 * i)) * 24));
                        Forme(dc, Teinte(0xEC407A), bord, pts.ToArray());
                        for (int i = -3; i <= 3; i += 2) V(0xFCE4EC, 1.3, o.M1, o.M1 + new Vector(Math.Cos(a0 + 0.24 * i), Math.Sin(a0 + 0.24 * i)) * 22);
                        break;
                    }
                case "bouquet": case "bouquetmanche":
                    if (objet == "bouquetmanche" && phase < 0.45) break;
                    for (int i = 0; i < 5; i++) { double x = o.M1.X - 10 + 5 * i, y = o.M1.Y - 17 - 5 * Math.Sin(Math.PI * i / 4); T(0x43A047, 2.2, o.M1.X, o.M1.Y + 5, x, y); D(gaies[(i * 2) % 5], 1, x, y, 5, 5); D(0xFFF59D, 1, x, y, 1.8, 1.8); }
                    if (objet == "bouquet") aussi("coeur");
                    break;
                case "serpent":
                    {
                        aussi("note");
                        T(0xC08A4A, 3.5, tete.X + 10, tete.Y + 5, o.M1.X + 5, o.M1.Y + 3);
                        Point a = new Point(74, -14);
                        for (int i = 1; i <= 14; i++) { Point b = new Point(74 + (3 + 0.8 * i) * Math.Sin(f + 0.5 * i), -14 - 5 * i); V(0x66BB6A, 6.5, a, b); a = b; }
                        D(0x66BB6A, 1, a.X - 2, a.Y - 3, 6.5, 5); T(0xE53935, 1.4, a.X - 8, a.Y - 2, a.X - 14, a.Y - 1); D(0x1B1B1B, 1, a.X - 4, a.Y - 4.5, 1.2, 1.2);
                        P(0xC49A6C, 58, -24, 90, -24, 85, 0, 63, 0); T(0x8A6238, 2, 60, -15, 88, -15);
                        break;
                    }
                case "rouechance":
                    {
                        double k = Math.Max(0, Math.Min(1, (phase - 0.12) / 0.6)), tour = 17 * (1 - Math.Pow(1 - k, 2.4));
                        T(0x8D5A2B, 7, 84, 0, 84, -74);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = tour + i * Math.PI / 4, b = a + Math.PI / 4, c = a + Math.PI / 8;
                            P(i == 7 ? 0xFDD835 : gaies[i % 5], 84, -78, 84 + 38 * Math.Cos(a), -78 + 38 * Math.Sin(a), 84 + 39.5 * Math.Cos(c), -78 + 39.5 * Math.Sin(c), 84 + 38 * Math.Cos(b), -78 + 38 * Math.Sin(b));
                        }
                        D(0xFAFAFA, 1, 84, -78, 5, 5); P(0x263238, 78, -126, 90, -126, 84, -113); Confettis(dc, e, s, (phase - 0.74) / 0.5);
                        break;
                    }
                case "jeuforce":                                     // il frappe, le palet monte, la cloche sonne
                    {
                        double k = (phase - 0.3) / 0.14, h = k < 0 ? 0 : k < 1 ? 1 - (1 - k) * (1 - k) : Math.Max(0, 1 - 3 * (phase - 0.5));
                        if (phase < 0.62) aussi("marteau");
                        T(0x8D5A2B, 13, 92, 0, 92, -186);
                        for (int i = 1; i < 6; i++) T(0xFFF3E0, 1.6, 87, -31 * i, 97, -31 * i);
                        R(0x455A64, 56, -8, 30, 8); D(0xFFC107, 1, 92, -202, 11, 11); R(0xE53935, 85, -12 - 174 * h, 14, 8);
                        if (phase > 0.43 && phase < 0.62) { aussi("note"); foreach (double a in new[] { -2.6, -2.1, -1.0, -0.5 }) T(0xFFEB3B, 2.5, 92 + 15 * Math.Cos(a), -202 + 15 * Math.Sin(a), 92 + 24 * Math.Cos(a), -202 + 24 * Math.Sin(a)); }
                        break;
                    }

                // --- les bêtes
                case "oeufgeant":                                    // il est dedans ; la coquille se fend, puis s'ouvre
                    if (phase < 0.45)
                    {
                        double x = phase > 0.16 ? 2.5 * Math.Sin(90 * phase) : 0;
                        dc.DrawEllipse(Pinceau(0xFFF3DC), bord, e(new Point(x, -56)), 42 * s, 57 * s); D(0xE6CFA5, 1, x - 16, -84, 4, 5); D(0xE6CFA5, 1, x + 14, -40, 5, 4); D(0xE6CFA5, 1, x + 16, -90, 3, 3);
                        int fentes = (int)(12 * (phase - 0.24) / 0.2);
                        for (int i = 0; i < Math.Min(8, fentes); i++) T(0x6D4C41, 2.2, x - 40 + 10 * i, -58 + (i % 2 == 0 ? 5 : -5), x - 30 + 10 * i, -58 + (i % 2 == 0 ? -5 : 5));
                    }
                    else
                    {
                        double k = (phase - 0.45) / 0.22;
                        if (k < 1) { double y = -62 - 130 * k + 40 * k * k; P(0xFFF3DC, -40 - 50 * k, y, -30 - 50 * k, y - 34, -10 - 50 * k, y - 50, 10 - 50 * k, y - 50, 30 - 50 * k, y - 34, 40 - 50 * k, y, 24 - 50 * k, y - 8, 8 - 50 * k, y + 3, -8 - 50 * k, y - 8, -24 - 50 * k, y + 3); }
                        P(0xFFF3DC, -41, -44, -27, -33, -14, -44, 0, -33, 14, -44, 27, -33, 41, -44, 36, -20, 22, -4, 8, 0, -8, 0, -22, -4, -36, -20);
                    }
                    break;
                case "oeuf":
                    {
                        Point pied = e(new Point(74, 0));
                        dc.PushTransform(new RotateTransform(phase > 0.35 && phase < 0.5 || phase > 0.8 ? 6 * Math.Sin(70 * phase) : 0, pied.X, pied.Y));
                        dc.DrawEllipse(Pinceau(0xFFF3DC), bord, e(new Point(74, -46)), 34 * s, 46 * s); D(0xE6CFA5, 1, 62, -64, 4, 5); D(0xE6CFA5, 1, 86, -36, 5, 4); D(0xE6CFA5, 1, 82, -74, 3, 3);
                        dc.Pop();
                        break;
                    }
                case "poussin":
                    {
                        double x = m.X + 5, y = m.Y - 6;
                        aussi("coeur");
                        D(0xFFD54F, 1, x, y, 9, 8); D(0xFFD54F, 1, x + 7, y - 9 + Math.Sin(2 * f), 6, 6); P(0xFB8C00, x + 12, y - 11, x + 18, y - 8.5, x + 12, y - 6.5); D(0x2A1D14, 1, x + 8.5, y - 10, 1.4, 1.4);
                        break;
                    }
                case "renard":
                    {
                        aussi("coeur");
                        double w = 7 * Math.Sin(f);
                        T(0xF57C00, 11, 100, -9, 116, -22 - w); D(0xFFFFFF, 1, 118, -26 - w, 6, 6); D(0xF57C00, 1, 78, -14, 27, 14); T(0x4E342E, 5, 62, -5, 48, -3);
                        D(0xF57C00, 1, 50, -18, 12, 10); P(0xFFFFFF, 43, -17, 31, -10, 45, -8); D(0x2A1D14, 1, 32, -10.5, 2, 2); P(0xF57C00, 46, -25, 46, -38, 54, -27); P(0xF57C00, 54, -26, 60, -37, 61, -22); T(0x2A1D14, 1.6, 43, -19, 48, -19);
                        break;
                    }
                case "chien":                                        // assis ; il lève la patte, et sa queue bat
                    {
                        double k = K((phase - 0.26) / 0.1) - K((phase - 0.74) / 0.1), w = 8 * Math.Sin(3 * f);
                        if (phase > 0.4) aussi("coeur");
                        T(0xA1887F, 6, 92, -8, 106, -24 - w); D(0xA1887F, 1, 82, -19, 16, 18); D(0xA1887F, 1, 76, -32, 12, 17); T(0xA1887F, 6, 74, -24, 72, -3);
                        V(0x8D6E63, 6, new Point(72, -30), new Point(66 + (o.M1.X + 4 - 66) * k, -3 + (o.M1.Y + 3) * k));
                        D(0xA1887F, 1, 70, -55, 13, 12); D(0xD7CCC8, 1, 60, -51, 7.5, 5.5); D(0x2A1D14, 1, 54, -53, 2.6, 2.2); D(0x2A1D14, 1, 66, -58, 1.8, 1.8); P(0x6D4C41, 74, -66, 84, -62, 82, -44, 75, -52);
                        break;
                    }

                // --- des accidents
                case "portepied": case "porteepaule": case "portedos":
                    {
                        double debut = objet == "portepied" ? 0.35 : objet == "porteepaule" ? 0.5 : 0.46, k = K((phase - debut) / 0.07), w = 40 * (1 - 0.84 * k);
                        if (objet == "porteepaule" && phase > 0.22 && phase < 0.3) w -= 2 + 2 * Math.Sin(120 * phase);
                        R(0x3E2723, 62, -118, 42, 118); R(0xA1764A, 103 - w, -116, w, 116);
                        if (k < 0.5) { R(0x8A6238, 70, -106, 26, 40); R(0x8A6238, 70, -50, 26, 40); D(0xFFD54F, 1, 69, -58, 2.8, 2.8); }
                        T(0x6D4C41, 6, 60, 0, 60, -121); T(0x6D4C41, 6, 60, -121, 106, -121); T(0x6D4C41, 6, 106, 0, 106, -121);
                        break;
                    }
                case "distributeur":
                    {
                        double j = phase > 0.42 && phase < 0.6 ? 2.5 * Math.Sin(110 * phase) : 0;
                        R(0xC62828, 48 + j, -114, 48, 114); R(0x263238, 53 + j, -106, 26, 66); R(0x90A4AE, 83 + j, -92, 9, 16); R(0x212121, 55 + j, -28, 32, 14);
                        for (int i = 0; i < 9; i++) T(gaies[(i * 2) % 5], 5, 58 + i % 3 * 8 + j, -98 + i / 3 * 20, 58 + i % 3 * 8 + j, -92 + i / 3 * 20);
                        if (phase < 0.15) D(0xFFD54F, 1, o.M1.X + 3, o.M1.Y, 4, 4);
                        else if (phase > 0.67 && phase < 0.78) T(0x4FC3F7, 8, 66, -20, 76, -20);
                        else if (phase >= 0.78) V(0x4FC3F7, 9, o.M1 + new Vector(3, -7), o.M1 + new Vector(3, 3));
                        break;
                    }
                case "enclume":
                    {
                        double k = (phase - 0.2) / 0.07, x = tete.X, y = Math.Min(tete.Y - r, o.Hanche.Y - 5);
                        if (k < 0) break;
                        if (k < 1) y = -300 + (y + 300) * k * k;
                        else if (phase > 0.64) { double c = Math.Min(1, (phase - 0.64) / 0.1); x = x - (x + 74) * c; y = y * (1 - c * c); }
                        P(0x546E7A, x - 22, y - 24, x + 28, y - 24, x + 15, y - 15, x + 7, y - 13, x + 8, y - 6, x + 15, y, x - 15, y, x - 8, y - 6, x - 7, y - 13, x - 17, y - 15);
                        if (k >= 1 && phase < 0.64) for (int i = 0; i < 3; i++) D(0xFFD740, 1, tete.X + 20 * Math.Cos(4 * f + 2.1 * i), y - 34 + 5 * Math.Sin(4 * f + 2.1 * i), 3, 3);
                        break;
                    }
                case "ampoule": case "ampouleeteinte":
                    {
                        bool prise = objet == "ampoule" && phase > 0.56, morte = objet == "ampouleeteinte" && (phase > 0.6 || phase > 0.48 && Math.Sin(150 * phase) > 0);
                        if (phase < 0.27 || objet == "ampouleeteinte" && phase > 0.8) break;
                        double x = prise ? o.M1.X : tete.X, y = prise ? o.M1.Y - 15 : tete.Y - r - 24;
                        if (!morte) { D(0xFFF59D, 0.4, x, y, 20, 20); for (int i = 0; i < 7; i++) { double a = Math.PI * (1 + i / 6.0); T(0xFFEB3B, 2, x + 15 * Math.Cos(a), y + 15 * Math.Sin(a), x + 22 * Math.Cos(a), y + 22 * Math.Sin(a)); } }
                        D(morte ? 0x90A4AE : 0xFFEE58, 1, x, y, 9, 10); R(0x78909C, x - 4.5, y + 8, 9, 6);
                        break;
                    }
                case "tunnel":                                       // il le peint… puis fonce dedans
                    if (phase < 0.42) aussi("crayon");
                    {
                        double k = K((phase - 0.05) / 0.34);
                        if (k > 0.02) { Dome(0x9E9EA8, 84, 34, 117 * k); Dome(0x16161C, 84, 29, 111 * k); if (k > 0.9) { T(0x424250, 3, 70, -2, 82, -40); T(0x424250, 3, 98, -2, 86, -40); } }
                        if (phase > 0.64 && phase < 0.92) for (int i = 0; i < 3; i++) D(0xFFD740, 1, tete.X + 19 * Math.Cos(4 * f + 2.1 * i), tete.Y - 21 + 5 * Math.Sin(4 * f + 2.1 * i), 3, 3);
                        break;
                    }
                case "bocal":                                        // la main coincée dans le bocal à biscuits
                    {
                        Point b = o.M1 + av * 18;
                        Vector u = av;
                        if (phase > 0.74) { double k = Math.Min(1, (phase - 0.74) / 0.16), a = 7 * k; b = new Point(46 + 60 * k, -80 * (1 - k) - 12 - 160 * k * (1 - k)); u = new Vector(Math.Cos(a), Math.Sin(a)); }
                        Vector c = new Vector(-u.Y, u.X);
                        D(0xC68642, 1, b.X + u.X * 5, b.Y + u.Y * 5, 5, 5); D(0xC68642, 1, b.X + u.X * 3 + c.X * 6, b.Y + u.Y * 3 + c.Y * 6, 4.5, 4.5);
                        Forme(dc, Teinte(0xB3E5FC, 0.55), bord, e(b - u * 17 + c * 8), e(b - u * 11 + c * 12), e(b + u * 13 + c * 12), e(b + u * 13 - c * 12), e(b - u * 11 - c * 12), e(b - u * 17 - c * 8));
                        break;
                    }
                case "chaisederobe":
                    {
                        double x = -2 - 62 * K((phase - 0.15) / 0.09);
                        T(0xA1764A, 4.5, x - 13, -25, x - 13, 0); T(0xA1764A, 4.5, x + 12, -25, x + 12, 0); T(0xC08A4A, 5.5, x - 15, -25, x + 14, -25); T(0xC08A4A, 4.5, x - 14, -25, x - 17, -64);
                        break;
                    }
                case "billet":                                       // quelqu'un tire sur le fil
                    {
                        double x = 58 + 24 * K((phase - 0.17) / 0.04) + 24 * K((phase - 0.4) / 0.04) + 30 * K((phase - 0.62) / 0.05);
                        T(0xBDBDBD, 1.2, x + 10, -3, 168, -26); R(0x66BB6A, x - 10, -7, 20, 7); D(0xE8F5E9, 1, x, -3.5, 2.4, 2.4);
                        break;
                    }
                case "boitesurprise":
                    {
                        R(0x8E24AA, 38, -28, 28, 28); D(0xFFD54F, 1, 52, -14, 6, 6);
                        if (phase < 0.58) { T(0xB0BEC5, 3, 66, -14, 66 + 8 * Math.Cos(14 * f), -14 + 8 * Math.Sin(14 * f)); T(0x6A1B9A, 4, 37, -29, 67, -29); break; }
                        double h = 56 + 22 * Math.Exp(-9 * (phase - 0.58)) * Math.Cos(60 * (phase - 0.58)), x = 4 * Math.Sin(30 * phase);
                        T(0x6A1B9A, 4, 66, -29, 78, -50);
                        Point a = new Point(52, -28);
                        for (int i = 1; i <= 8; i++) { Point b = new Point(52 + x * i / 8 + (i == 8 ? 0 : i % 2 == 0 ? 8 : -8), -28 - h * i / 8); V(0xB0BEC5, 3, a, b); a = b; }
                        D(0xFFE0B2, 1, a.X, a.Y - 10, 12, 12); D(0xE53935, 1, a.X - 3, a.Y - 9, 3.5, 3.5); D(0x2A1D14, 1, a.X - 6, a.Y - 14, 1.6, 2); D(0x2A1D14, 1, a.X + 3, a.Y - 14, 1.6, 2); P(0x1E88E5, a.X - 9, a.Y - 19, a.X + 9, a.Y - 19, a.X, a.Y - 36);
                        break;
                    }
                case "coffremordeur":                                // il s'ouvre… et il a des dents
                    {
                        double a = phase < 0.3 ? 0 : phase < 0.48 ? 62 * K((phase - 0.3) / 0.12) : phase < 0.52 ? 62 * (1 - (phase - 0.48) / 0.04) : phase < 0.88 ? 36 * Math.Abs(Math.Sin(42 * phase)) : 0;
                        double c = Math.Cos(a * Math.PI / 180), d = Math.Sin(a * Math.PI / 180), x = phase > 0.5 && phase < 0.88 ? 3 * Math.Sin(60 * phase) : 0;
                        Func<double, double, Point> couvercle = (l, h) => new Point(96 + x - l * c - h * d, -24 - l * d - h * c);      // l : le long du couvercle depuis la charnière, h : au-dessus
                        R(0x8D5A2B, 54 + x, -24, 42, 24); T(0x5D4037, 2, 54 + x, -12, 96 + x, -12);
                        Forme(dc, Teinte(0xA1764A), bord, e(couvercle(0, 0)), e(couvercle(42, 0)), e(couvercle(42, 10)), e(couvercle(0, 10)));
                        if (phase > 0.45 && a > 4)
                        {
                            T(0xE53935, 6, 60 + x, -25, 46 + x, -20);
                            for (int i = 0; i < 5; i++) { P(0xFFFFFF, 56 + 8 * i + x, -24, 63 + 8 * i + x, -24, 59.5 + 8 * i + x, -32); Forme(dc, Teinte(0xFFFFFF), bord, e(couvercle(3 + 8 * i, 0)), e(couvercle(10 + 8 * i, 0)), e(couvercle(6.5 + 8 * i, -8))); }
                        }
                        Point serrure = couvercle(40, 2);
                        D(0xFFD54F, 1, serrure.X, serrure.Y, 3.5, 3.5);
                        break;
                    }
                case "petitseau":
                    P(0x78909C, 28, -30, 64, -30, 58, 0, 34, 0); T(0x4FC3F7, 3, 30, -29, 62, -29); T(0x546E7A, 2, 30, -20, 62, -20);
                    if (phase > 0.36 && phase < 0.52) for (int i = 0; i < 8; i++) { double k = (phase - 0.36) / 0.16, a = (i - 3.5) * 0.36; D(0x4FC3F7, 1 - 0.6 * k, 46 + 70 * k * Math.Sin(a), -30 - 90 * k * Math.Cos(a) + 90 * k * k, 3.4, 3.8); }
                    break;

                // --- au lit
                case "livrefigure":
                    aussi("zzz");
                    P(0xC62828, tete.X - 18, tete.Y - 8, tete.X, tete.Y - 21, tete.X + 18, tete.Y - 8, tete.X + 15, tete.Y - 3, tete.X, tete.Y - 14, tete.X - 15, tete.Y - 3);
                    break;
                case "moutonscomptes":
                    {
                        D(0x37474F, 0.92, tete.X + 12, tete.Y - 26, 4, 4); D(0x37474F, 0.92, tete.X + 24, tete.Y - 42, 6, 6); D(0x37474F, 0.92, 20, -118, 72, 36);
                        foreach (double x in new[] { 12.0, 20, 28 }) T(0xC08A4A, 3, x, -94, x, -112);
                        T(0xC08A4A, 2.5, 7, -106, 33, -106);
                        double sx = -36 + 112 * phase, sy = -101 - 112 * phase * (1 - phase);
                        foreach (double x in new[] { -5.0, 4 }) T(0x90A4AE, 2, sx + x, sy + 4, sx + x + 2 * Math.Cos(f), sy + 11);
                        D(0xFAFAFA, 1, sx, sy, 11, 8); D(0x90A4AE, 1, sx + 11, sy - 4, 5, 4.2);
                        break;
                    }
                case "couverture":
                    {
                        double h = o.Hanche.X;
                        P(0x5C6BC0, h - 26, 0, h - 24, -30, tete.X - 18, tete.Y - 4, tete.X - 8, tete.Y - 17, tete.X + 8, tete.Y - 17, tete.X + 19, tete.Y - 4, h + 38, -26, h + 56, 0);
                        for (int i = 0; i < 5; i++) D(0x9FA8DA, 1, h - 14 + 14 * i, -12 - 13 * (i % 2), 2.6, 2.6);
                        D(0xFFFFFF, 1, tete.X + 2, tete.Y, 4, 5); D(0xFFFFFF, 1, tete.X + 12, tete.Y, 4, 5); D(0x1B1B1B, 1, tete.X + 3.5, tete.Y, 1.7, 2); D(0x1B1B1B, 1, tete.X + 13.5, tete.Y, 1.7, 2);
                        break;
                    }

                // --- le combat
                case "sabrelaser": case "sabreallume": case "sabrerouge":
                    {
                        double l = objet == "sabreallume" ? 46 * K((phase - 0.3) / 0.1) : 46;
                        int c = objet == "sabrerouge" ? 0xFF5252 : 0x40C4FF;
                        Point b = o.M1 + av * 7;
                        if (l > 1) { dc.DrawLine(Dessin.Plume(Teinte(c, 0.4), 11 * s), e(b), e(b + av * l)); V(c, 6, b, b + av * l); V(0xFFFFFF, 2.8, b, b + av * l); }
                        V(0x90A4AE, 5.5, o.M1 - av * 4, b);
                        break;
                    }
                case "deuxepees":
                    foreach (bool droite in new[] { false, true })
                    {
                        Point main = droite ? o.M1 : o.M2;
                        Vector d = droite ? av : av2, c = new Vector(-d.Y, d.X);
                        V(0xECEFF1, 3.2, main + d * 5, main + d * 38); V(0xFFC107, 3, main + d * 6 - c * 6, main + d * 6 + c * 6);
                    }
                    break;
                case "fruits":
                    aussi("epee");
                    for (int i = 0; i < 3; i++)
                    {
                        double k = (phase - new[] { 0.06, 0.32, 0.58 }[i]) / 0.34, x = 62 + 12 * i, y = -300 * 2.2 * k * (1 - k);
                        int peau = new[] { 0x2E7D32, 0xFB8C00, 0x8E24AA }[i], chair = new[] { 0xEF5350, 0xFFCC80, 0xE1BEE7 }[i];
                        if (k <= 0 || k >= 1) continue;
                        if (k < 0.5) { D(peau, 1, x, y, 12, 12); D(0xFFFFFF, 0.35, x - 4, y - 4, 3, 3); continue; }
                        double ecart = 34 * (k - 0.5);
                        D(peau, 1, x - ecart - 4, y, 7, 12); D(chair, 1, x - ecart - 2, y, 5, 10); D(peau, 1, x + ecart + 4, y, 7, 12); D(chair, 1, x + ecart + 2, y, 5, 10);
                    }
                    break;
                case "pasteque":
                    aussi("epee"); aussi("bandeau"); T(0x8D5A2B, 7, 72, 0, 72, -56);
                    if (phase < 0.53) { D(0x2E7D32, 1, 72, -74, 19, 18); foreach (double x in new[] { -9.0, 0, 9 }) T(0x1B5E20, 2, 72 + x, -90 + Math.Abs(x) * 0.4, 72 + x, -58 - Math.Abs(x) * 0.4); }
                    else
                    {
                        double k = Math.Min(1, (phase - 0.53) / 0.14);
                        foreach (double c in new[] { -1.0, 1 }) { double x = 72 + c * (9 + 22 * k), y = -74 + 62 * k * k; D(0x2E7D32, 1, x, y, 11, 18 - 5 * k); D(0xEF5350, 1, x - 2 * c, y, 8, 15 - 5 * k); for (int i = -1; i < 2; i++) D(0x1B1B1B, 1, x - 2 * c, y + 6 * i, 1.2, 1.6); }
                    }
                    break;
                case "fourchette": case "cuillere":
                    V(0xB0BEC5, 5, o.M1 - av * 36, o.M1 + av * 36);
                    if (objet == "fourchette")
                    {
                        Point b = o.M1 + av * 38;
                        V(0xB0BEC5, 5, b - n * 10, b + n * 10);
                        for (int i = -1; i <= 1; i++) V(0xB0BEC5, 3.6, b + n * (10 * i), b + n * (10 * i) + av * 22);
                    }
                    else
                    {
                        var pts = new Point[14];
                        Point b = o.M1 + av * 50;
                        for (int i = 0; i < 14; i++) { double a = 2 * Math.PI * i / 14; pts[i] = e(b + av * (17 * Math.Cos(a)) + n * (12 * Math.Sin(a))); }
                        Forme(dc, Teinte(0xB0BEC5), bord, pts); D(0xECEFF1, 0.9, b.X, b.Y, 6, 6);
                    }
                    break;
                case "cowboy": case "chapeaucowboy":
                    Forme(dc, Teinte(0x8D5A2B), bord, q(-0.85, 0.6), q(-0.75, 1.75), q(-0.1, 1.5), q(0.55, 1.75), q(0.85, 0.6));
                    dc.DrawLine(Dessin.Plume(Teinte(0x6D4120), Math.Max(3, 5 * s)), q(-1.75, 0.75), q(-0.9, 0.55)); dc.DrawLine(Dessin.Plume(Teinte(0x6D4120), Math.Max(3, 5 * s)), q(-0.9, 0.55), q(0.95, 0.55)); dc.DrawLine(Dessin.Plume(Teinte(0x6D4120), Math.Max(3, 5 * s)), q(0.95, 0.55), q(1.8, 0.75));
                    if (objet == "chapeaucowboy" || phase < 0.24) break;
                    V(0x26C6DA, 6.5, o.M1 - av * 2, o.M1 + av * 13); V(0xFF7043, 5, o.M1, o.M1 + new Vector(-3, 8)); V(0xFF7043, 4, o.M1 + av * 13, o.M1 + av * 15);
                    if (phase > 0.36 && phase < 0.74) for (int i = 0; i < 9; i++) { double k = (7 * phase + i / 9.0) % 1; Point b = o.M1 + av * (16 + 92 * k) + new Vector(0, 26 * k * k); D(0x4FC3F7, 1 - 0.4 * k, b.X, b.Y, 3.4, 2.8); }
                    break;
                case "arbalete":
                    {
                        Point b = o.M1 + av * 16, vol = o.M1 + av * (4 + (phase < 0.42 ? 0 : 1300 * (phase - 0.42)));
                        V(0x6D4C41, 5.5, o.M1 - av * 18, b); V(0x8D5A2B, 4, b, b + n * 17 - av * 9); V(0x8D5A2B, 4, b, b - n * 17 - av * 9);
                        Point cran = phase < 0.42 || phase > 0.85 ? o.M1 - av * 2 : b - av * 9;
                        V(0xECEFF1, 1.3, b + n * 17 - av * 9, cran); V(0xECEFF1, 1.3, b - n * 17 - av * 9, cran);
                        if (vol.X < 165 && phase < 0.85 || phase > 0.9) { if (phase > 0.9) vol = o.M1 + av * 4; V(0xC08A4A, 2.6, vol, vol + av * 22); V(0xB0BEC5, 4, vol + av * 22, vol + av * 26); }
                        break;
                    }
                case "cri":
                    if (phase > 0.26 && phase < 0.86)
                        for (int i = 0; i < 4; i++)
                        {
                            double k = (5 * (phase - 0.26) + i / 4.0) % 1;
                            var pts = new Point[9];
                            for (int j = 0; j < 9; j++) { double a = (j - 4) * 0.15; pts[j] = e(tete + new Vector(Math.Cos(a), Math.Sin(a)) * (20 + 92 * k)); }
                            for (int j = 0; j < 8; j++) dc.DrawLine(Dessin.Plume(Teinte(0x4DD0E1, 1 - k), Math.Max(2, 4 * s)), pts[j], pts[j + 1]);
                        }
                    break;
                case "rayonrecu":
                    if (phase > 0.14 && phase < 0.725)
                    {
                        double x = Math.Max(o.M1.X, o.M2.X) + 5, w = 3 * Math.Sin(60 * phase);
                        dc.DrawLine(Dessin.Plume(Teinte(0xFF5252, 0.45), (20 + w) * s), e(new Point(x + 8, m.Y)), e(new Point(168, m.Y)));
                        T(0xFFCDD2, 9, x + 6, m.Y, 168, m.Y); D(0xFF8A80, 0.85, x, m.Y, 9 + w, 20 + w);
                        for (int i = 0; i < 6; i++) { double a = 1.3 + 0.75 * i, k = (9 * phase + i / 6.0) % 1; T(0xFFEB3B, 2, x + (12 + 14 * k) * Math.Cos(a) * 0.7, m.Y + (14 + 22 * k) * Math.Sin(a), x + (18 + 18 * k) * Math.Cos(a) * 0.7, m.Y + (20 + 26 * k) * Math.Sin(a)); }
                    }
                    break;
                case "levite":                                       // trois blocs décollent, tournent autour de lui, puis partent devant
                    for (int i = 0; i < 3; i++)
                    {
                        double k = K((phase - 0.08 - 0.05 * i) / 0.3), v = Math.Max(0, (phase - 0.62 - 0.05 * i) / 0.16), x = -62 + 62 * i + 190 * v * v, y = -9 - (128 + 16 * (i % 2)) * k + (k > 0 ? 4 * Math.Sin(3 * f + 2 * i) * k : 0) + 46 * v;
                        if (x > 160) continue;
                        R(0x8D6E63, x - 10, y - 10, 20, 20); R(0x66BB6A, x - 10, y - 10, 20, 6);
                    }
                    break;
                case "punchball":                                    // trois coups, trois retours… et le dernier est pour lui
                    {
                        double a = 0;
                        foreach (double h in new[] { 0.13, 0.31, 0.49 }) if (phase > h && phase < h + 0.17) a = 0.95 * Math.Sin(Math.PI * (phase - h) / 0.17);
                        if (phase > 0.66 && phase < 0.86) a = -0.92 * Math.Sin(Math.PI * (phase - 0.66) / 0.2);
                        double x = 66 + 78 * Math.Sin(a), y = -78 * Math.Cos(a);
                        Dome(0x455A64, 66, 18, 9); T(0xB0BEC5, 4, 66, -7, x, y); D(0xE53935, 1, x, y - 4, 13, 15); D(0xFFFFFF, 0.4, x - 4, y - 9, 3, 4);
                        break;
                    }
                case "flecheattrapee":
                    {
                        double x = phase < 0.34 ? 190 - (190 - 40) * phase / 0.34 : o.M1.X, y = phase < 0.34 ? -84 : o.M1.Y;
                        T(0xC08A4A, 2.8, x - 8, y, x + 26, y); P(0xB0BEC5, x - 18, y, x - 8, y - 4.5, x - 8, y + 4.5); T(0xECEFF1, 2, x + 22, y, x + 29, y - 5); T(0xECEFF1, 2, x + 22, y, x + 29, y + 5);
                        break;
                    }
                case "fumee":
                    for (int i = 0; i < 8; i++)
                    {
                        double c = i % 2 == 0 ? -1 : 1, k = (2 * phase + i / 8.0) % 1;
                        D(0xECEFF1, 0.9 * (1 - k), tete.X + c * (r + 4 + 26 * k), tete.Y - 6 - 22 * k, 4 + 6 * k, 4 + 5 * k);
                    }
                    break;
                case "blocbrise":
                    T(0x8D5A2B, 8, 68, 0, 68, -62);
                    if (phase < 0.46) { R(0x90A4AE, 53, -94, 30, 30); T(0x607D8B, 2, 58, -86, 66, -78); T(0x607D8B, 2, 72, -72, 79, -84); }
                    else if (phase < 0.86) for (int i = 0; i < 9; i++) { double k = (phase - 0.46) / 0.4, a = i * 0.7 - 2.6; R(0x90A4AE, 66 + 96 * k * Math.Cos(a) + 24 * k, -80 + 74 * k * Math.Sin(a) + 90 * k * k, 9 - i % 3, 9 - i % 3); }
                    break;
                case "cartesvolees":
                    for (int i = 0; i < 5; i++)
                    {
                        double k = (phase - 0.3 - 0.07 * i) / 0.3;
                        if (k < 0 || k > 1) continue;
                        Point c = e(new Point(40 + 124 * k, -84 + (i - 2) * 17 * k));
                        dc.PushTransform(new RotateTransform(900 * k, c.X, c.Y)); dc.DrawRectangle(Pinceau(0xFAFAFA), bord, new Rect(c.X - 5 * s, c.Y - 7 * s, 10 * s, 14 * s)); dc.DrawEllipse(Pinceau(i % 2 == 0 ? 0xE53935 : 0x1B1B1B), null, c, 2.2 * s, 2.2 * s); dc.Pop();
                    }
                    break;

                // --- le sport et les acrobaties
                case "cerceaufeu":
                    {
                        T(0x607D8B, 4, 66, 0, 66, -38); dc.DrawEllipse(null, Dessin.Plume(Teinte(0xBF360C), Math.Max(2, 4 * s)), e(new Point(66, -80)), 15 * s, 43 * s);
                        for (int i = 0; i < 16; i++) { double a = 2 * Math.PI * i / 16, w = 2 * Math.Sin(5 * f + 2.4 * i); D(i % 2 == 0 ? 0xFF7043 : 0xFFCA28, 0.92, 66 + 15 * Math.Cos(a), -84 - 43 * Math.Sin(a) - w, 4.4, 7 + w); }
                        break;
                    }
                case "blocdos":
                    {
                        Point c = Milieu(o.Cou, o.Hanche);
                        R(0x90A4AE, c.X - 15, c.Y - 32, 30, 28); T(0x607D8B, 2, c.X - 8, c.Y - 24, c.X + 2, c.Y - 18); T(0x607D8B, 2, c.X + 3, c.Y - 12, c.X + 9, c.Y - 20);
                        break;
                    }
                case "grosbloc":
                    {
                        double pris = K((phase - 0.19) / 0.06) * (1 - K((phase - 0.8) / 0.08)), x = 50 + (m.X + 2 - 50) * pris, y = -27 + (m.Y - 28 + 27) * (phase < 0.8 ? pris : 1 - Math.Pow(Math.Min(1, (phase - 0.8) / 0.08), 2));
                        R(0x3B2E58, x - 27, y - 27, 54, 54);
                        for (int i = 0; i < 6; i++) D(0x7E57C2, 0.8, x - 18 + 7 * i, y - 16 + i * 17 % 34, 3.4, 2.4);
                        break;
                    }
                case "bascule":                                      // l'enclume tombe d'un côté, il s'envole de l'autre
                    {
                        double k = K((phase - 0.22) / 0.05), chute = (phase - 0.1) / 0.14;
                        P(0x607D8B, 66, 0, 88, 0, 77, -17); T(0xC08A4A, 5, 18, -3 - 28 * k, 136, -31 + 28 * k);
                        if (chute > 0) R(0x455A64, 112, (chute < 1 ? -300 + 242 * chute * chute : -58 + 26 * k), 24, 24);
                        break;
                    }
                case "skateflip":
                    {
                        double h = Math.Max(0, -Math.Max(o.P1.Y, o.P2.Y) - 9), y = -8 - 0.7 * h, tour = h > 5 ? Math.Sin(60 * phase) : 0;
                        if (h <= 5) foreach (double x in new[] { -15.0, 15 }) D(0xFAFAFA, 1, o.Hanche.X + x, -4, 4, 4);
                        P(tour < 0 ? 0xE53935 : 0x455A64, o.Hanche.X - 27, y - 4 - 2 * Math.Abs(tour), o.Hanche.X - 20, y - 1 - 5 * Math.Abs(tour), o.Hanche.X + 20, y - 1 - 5 * Math.Abs(tour), o.Hanche.X + 27, y - 4 - 2 * Math.Abs(tour), o.Hanche.X + 20, y + 3 + 4 * Math.Abs(tour), o.Hanche.X - 20, y + 3 + 4 * Math.Abs(tour));
                        break;
                    }
                case "ballonretourne":
                    {
                        Point b;
                        if (phase < 0.45) { double k = phase / 0.45; b = new Point(165 - 150 * k, -120 - 46 * Math.Sin(Math.PI * k * 0.5)); }
                        else { double k = (phase - 0.45) / 0.2; b = new Point(15 - 190 * k, -166 + 40 * k * k); }
                        if (b.X > -168) { dc.DrawEllipse(Pinceau(0xFAFAFA), bord, e(b), 10 * s, 10 * s); D(0x212121, 1, b.X, b.Y, 3.4, 3.4); for (int i = 0; i < 5; i++) D(0x212121, 1, b.X + 8 * Math.Cos(3 * f + 1.26 * i), b.Y + 8 * Math.Sin(3 * f + 1.26 * i), 1.8, 1.8); }
                        break;
                    }
                case "poteaucorner":
                    {
                        double a = 16 * Math.Sin(2 * f);
                        T(0xECEFF1, 4, 56, 0, 56 + a * 0.4, -50); T(0xECEFF1, 4, 56 + a * 0.4, -50, 56 + a, -96); P(0xE53935, 56 + a, -96, 86 + a, -87, 56 + a * 0.8, -76);
                        break;
                    }
                case "rouehamster":
                    {
                        T(0x78909C, 5, 0, -66, -38, 0); T(0x78909C, 5, 0, -66, 38, 0);
                        dc.DrawEllipse(null, Dessin.Plume(Teinte(0xB0BEC5), Math.Max(2, 4.5 * s)), e(new Point(0, -66)), 66 * s, 64 * s);
                        for (int i = 0; i < 12; i++) { double a = f / 2 + Math.PI * i / 6; T(0x90A4AE, 4, 58 * Math.Cos(a), -66 + 56 * Math.Sin(a), 66 * Math.Cos(a), -66 + 64 * Math.Sin(a)); }
                        break;
                    }
                case "jongleepees":
                    for (int j = 0; j < 3; j++)
                    {
                        double k = (phase + j / 3.0) % 1, a = 4 * Math.PI * k;
                        Point c = new Point(16 + 30 * Math.Cos(2 * Math.PI * k), -128 - 62 * Math.Max(0, Math.Sin(2 * Math.PI * k)) + 16 * Math.Max(0, -Math.Sin(2 * Math.PI * k)));
                        Vector u = new Vector(Math.Cos(a), Math.Sin(a));
                        V(0xECEFF1, 3.4, c, c + u * 24); V(0xFFC107, 4.5, c - u * 8, c);
                    }
                    break;
                case "bolas":
                    foreach (bool droite in new[] { false, true })
                    {
                        Point main = droite ? o.M1 : o.M2;
                        for (int i = 7; i >= 0; i--) { double a = (droite ? 1 : -1) * (f - 0.2 * i) + (droite ? 0 : Math.PI); Point b = main + new Vector(Math.Cos(a), Math.Sin(a)) * 32; if (i == 0) V(0x757575, 1.5, main, b); D(i == 0 ? 0xFFEB3B : 0xFF7043, 1 - 0.12 * i, b.X, b.Y, 7.5 - 0.7 * i, 7.5 - 0.7 * i); }
                    }
                    break;

                // --- la danse
                case "ficelles":
                    {
                        double y = -206 + 4 * Math.Sin(f);
                        foreach (Point[] k in new[] { new[] { new Point(-26, y), o.M2 }, new[] { new Point(0, y), new Point(tete.X, tete.Y - r) }, new[] { new Point(26, y), o.M1 }, new[] { new Point(13, y), o.G1 }, new[] { new Point(-13, y), o.G2 } }) V(0xBDBDBD, 1.2, k[0], k[1]);
                        T(0x8D5A2B, 5.5, -34, y, 34, y); T(0x8D5A2B, 5.5, 0, y - 8, 0, y + 8);
                        break;
                    }
                case "piste":
                    for (int i = 0; i < 7; i++)
                    {
                        int c = gaies[(i * 2 + (int)(4 * phase) * 3) % 5];
                        double x = -84 + 24 * i;
                        if ((i + (int)(4 * phase)) % 3 == 0) dc.DrawRectangle(Pinceau(c, 0.16), null, new Rect(e(new Point(x, -118)), e(new Point(x + 22, 0))));
                        R(c, x, 0, 22, 6);
                    }
                    break;

                // --- ce qu'il ressent
                case "fontaine":
                    foreach (double c in new[] { -1.0, 1 })
                        for (int i = 0; i < 9; i++) { double k = (2 * phase + i / 9.0) % 1; D(0x4FC3F7, 0.95, tete.X + c * (9 + 36 * k), tete.Y - 4 - 62 * k + 150 * k * k, 3, 3.8); }
                    D(0x4FC3F7, 0.6, 0, -1, 48 + 4 * Math.Sin(f), 4);
                    break;
                case "rose":
                    dc.DrawLine(Dessin.Plume(Teinte(0x43A047), Math.Max(1.6, 2.6 * s)), q(0.35, -0.42), q(1.75, -0.25)); dc.DrawEllipse(Pinceau(0xE53935), bord, q(2.05, -0.2), 5.5 * s, 5 * s); dc.DrawEllipse(Pinceau(0xFF8A80), null, q(2.05, -0.14), 2 * s, 2 * s);
                    break;
                case "coeurbrise":
                    {
                        double k = Math.Max(0, (phase - 0.42) / 0.4), x = tete.X + 4, y = tete.Y - r - 24, g = 1.5 + (phase < 0.3 ? 0.14 * Math.Sin(8 * f) : 0);
                        if (k > 1) break;
                        foreach (double c in new[] { -1.0, 1 })
                        {
                            double dx = x + c * (16 * k + (phase > 0.3 ? 1.5 : 0)), dy = y + 70 * k * k;
                            Forme(dc, Teinte(0xE53935, 1 - 0.7 * k), phase < 0.3 ? null : bord, e(new Point(dx, dy + 10 * g)), e(new Point(dx + c * 10 * g, dy - 1 * g)), e(new Point(dx + c * 9 * g, dy - 7 * g)), e(new Point(dx + c * 5 * g, dy - 9 * g)), e(new Point(dx, dy - 5 * g)), e(new Point(dx + 2.5 * g, dy)), e(new Point(dx - 1.5 * g, dy + 4 * g)));
                        }
                        break;
                    }

                // --- à deux : l'autre est en face, à la distance du duo
                case "tablebras":
                    R(0x8D5A2B, 24, -46, 40, 6); T(0x6D4C41, 5, 30, -40, 30, 0); T(0x6D4C41, 5, 58, -40, 58, 0);
                    break;
                case "pingpong": case "raquetteping":
                    {
                        Point b = o.M1 + av * 10;
                        V(0x8D5A2B, 4, o.M1, o.M1 + av * 5); D(0xE53935, 1, b.X, b.Y, 8.5, 8.5);
                        if (objet != "pingpong") break;
                        double u = phase * 8 % 2, k = u < 1 ? u : 2 - u, x = 34 + 72 * k;      // quatre échanges ; la balle rebondit une fois de chaque côté
                        R(0x2E7D32, 26, -42, 88, 5); T(0x455A64, 4, 36, -37, 36, 0); T(0x455A64, 4, 104, -37, 104, 0); T(0xFAFAFA, 2, 70, -42, 70, -52);
                        if (phase < 0.9) D(0xFFFFFF, 1, x, -47 - 30 * Math.Abs(Math.Cos(Math.PI * (u < 1 ? u : u - 1) * 1.35)), 4, 4);
                        break;
                    }
                case "arcpomme":
                    {
                        Point b = o.M1;
                        Vector u = new Vector(1, -0.14), c = new Vector(0.14, 1);
                        V(0x8D5A2B, 4, b + c * 26 - u * 8, b + c * 13 + u * 3); V(0x8D5A2B, 4, b + c * 13 + u * 3, b - c * 13 + u * 3); V(0x8D5A2B, 4, b - c * 13 + u * 3, b - c * 26 - u * 8);
                        bool tendu = phase > 0.2 && phase < 0.52;
                        Point corde = tendu ? o.M2 : b - u * 8;
                        V(0xECEFF1, 1.3, b + c * 26 - u * 8, corde); V(0xECEFF1, 1.3, b - c * 26 - u * 8, corde);
                        if (tendu) { V(0xC08A4A, 2.6, corde, b + u * 10); V(0xB0BEC5, 4, b + u * 10, b + u * 15); }
                        else if (phase >= 0.52 && phase < 0.6) { double k = (phase - 0.52) / 0.08, x = b.X + 10 + (150 - b.X - 20) * k; T(0xC08A4A, 2.6, x - 14, -84 - 32 * k + 2, x + 14, -84 - 32 * k - 2); }
                        break;
                    }
                case "pommetete":
                    {
                        double k = Math.Max(0, (phase - 0.6) / 0.2), x = tete.X - 110 * k, y = tete.Y - r - 8 + 110 * k * k;
                        if (k > 1) break;
                        D(0xE53935, 1, x, y, 8, 7.5); T(0x6D4C41, 2, x, y - 7, x + 2, y - 12); D(0x66BB6A, 1, x + 5, y - 11, 4, 2);
                        if (k > 0) T(0xC08A4A, 2.6, x - 20, y, x + 20, y);
                        break;
                    }

                // --- et encore quelques décors
                case "gobelet":                                      // le rythme du gobelet : il le soulève, le retourne, le repose
                    {
                        bool tenu = phase > 0.455 && phase < 0.56 || phase > 0.73 && phase < 0.91;
                        double a = phase > 0.75 && phase < 0.91 ? Math.PI * (K((phase - 0.75) / 0.04) - K((phase - 0.86) / 0.04)) : 0;
                        Point c = tenu ? new Point(o.M1.X + 3, Math.Min(o.M1.Y + 1, -7)) : new Point(44, -7);
                        Vector u = new Vector(Math.Sin(a), -Math.Cos(a)), w = new Vector(-u.Y, u.X);
                        Forme(dc, Teinte(0xE53935), bord, e(c - w * 7 - u * 7), e(c + w * 7 - u * 7), e(c + w * 5 + u * 7), e(c - w * 5 + u * 7));
                        V(0xFFCDD2, 1.6, c - w * 6.4 - u * 2, c + w * 6.4 - u * 2);
                        break;
                    }
                case "murneige":                                     // il se cache derrière, puis surgit et lance
                    {
                        if (phase > 0.16 && phase < 0.42) D(0xFFFFFF, 1, o.M1.X + 2, o.M1.Y - 3, 5.5, 5.5);
                        else if (phase >= 0.42 && phase < 0.62) { double k = (phase - 0.42) / 0.2; D(0xFFFFFF, 1, 44 + 124 * k, -92 - 60 * k * (1 - k) + 22 * k * k, 5.5, 5.5); }
                        for (int j = 0; j < 3; j++)
                            for (int i = 0; i < 3; i++) R(j % 2 == 0 ? 0xF4FAFF : 0xE3F0FA, 30 + 18 * i - (j % 2 == 0 ? 0 : 6), -16 * (j + 1), 18, 16);
                        break;
                    }
                case "potfleur":
                    {
                        double k = K((phase - 0.46) / 0.08), x = m.X + 2 + (46 - m.X - 2) * k, y = m.Y - 1 + (0 - m.Y + 1) * k;
                        foreach (double c in new[] { -9.0, 0, 9 }) { double h = y - 34 - (c == 0 ? 10 : 0); T(0x8D5A2B, 2, x, y - 14, x + c, h); D(0xF8BBD0, 1, x + c, h, 6, 6); D(0xF48FB1, 1, x + c, h, 2.2, 2.2); }
                        P(0xBF6B3F, x - 12, y - 16, x + 12, y - 16, x + 8, y, x - 8, y); T(0xD98A5B, 3.5, x - 13, y - 16, x + 13, y - 16);
                        break;
                    }
                case "lapins":                                       // un lapin, puis deux, puis beaucoup trop
                    {
                        double[] places = { 48, 84, -58, 118, -92, 66, -124, 146 };
                        int combien = 1 + (int)(8 * Math.Max(0, phase - 0.16) / 0.6);
                        for (int i = 0; i < Math.Min(combien, places.Length); i++)
                        {
                            double x = places[i], c = x > 0 ? -1 : 1, y = -9 - 11 * Math.Abs(Math.Sin(5 * f + 1.3 * i));
                            int poil = i % 3 == 0 ? 0xF5F5F5 : i % 3 == 1 ? 0xBCAAA4 : 0xD7CCC8;
                            D(poil, 1, x, y, 11, 8.5); D(0xFFFFFF, 1, x - c * 11, y - 1, 3.6, 3.6); D(poil, 1, x + c * 9, y - 8, 6.5, 6);
                            T(poil, 4, x + c * 7, y - 13, x + c * 4, y - 25); T(poil, 4, x + c * 10, y - 13, x + c * 10, y - 26); D(0x1B1B1B, 1, x + c * 11, y - 9, 1.3, 1.3);
                        }
                        if (phase > 0.7) aussi("exclam");
                        break;
                    }
                case "presse":                                       // il baisse le levier : la presse descend, et le bloc devient une galette
                    {
                        double bas = 106 * (K((phase - 0.3) / 0.26) - K((phase - 0.76) / 0.2)), dessous = -126 + bas, h = phase < 0.56 ? Math.Min(30, -14 - dessous) : 6, a = -0.6 + 1.5 * K((phase - 0.2) / 0.08);
                        R(0x546E7A, 66, -14, 70, 14); R(0x78909C, 124, -140, 12, 126); R(0x78909C, 66, -150, 70, 12);
                        R(0x8D6E63, 92 - (30 - h) * 0.7, -14 - h, 22 + (30 - h) * 1.4, h); if (h > 12) R(0x66BB6A, 92, -14 - h, 22, 7);
                        T(0xB0BEC5, 9, 103, -138, 103, dessous - 9); R(0x37474F, 78, dessous - 9, 50, 9);
                        T(0x455A64, 6, 46, 0, 46, -34); T(0xE0E0E0, 4, 46, -34, 46 + 26 * Math.Sin(a), -34 - 26 * Math.Cos(a)); D(0xE53935, 1, 46 + 26 * Math.Sin(a), -34 - 26 * Math.Cos(a), 5.5, 5.5);
                        break;
                    }
                case "trainee":                                      // les images qu'il laisse derrière lui
                    for (int i = 3; i > 0; i--)
                    {
                        var recul = new Vector(-21 * i, 0);
                        dc.PushOpacity(0.46 - 0.12 * i);
                        Dessin.Tracer(dc, o, p0 => e(p0 + recul), s, null, Dessin.Plume(couleur, epaisseur), new SolidColorBrush(couleur));
                        dc.Pop();
                    }
                    break;
                case "casqueaudio":
                    {
                        aussi("note");
                        Pen arceau = Dessin.Plume(Teinte(0x37474F), Math.Max(2, 4 * s));
                        for (int i = 0; i < 8; i++) { double a = Math.PI * i / 8, b = Math.PI * (i + 1) / 8; dc.DrawLine(arceau, q(1.16 * Math.Cos(a), 1.16 * Math.Sin(a)), q(1.16 * Math.Cos(b), 1.16 * Math.Sin(b))); }
                        foreach (double c in new[] { -1.12, 1.12 }) dc.DrawEllipse(Pinceau(0xE53935), bord, q(c, -0.1), 4.6 * s, 7 * s);
                        break;
                    }
                case "canape":
                    R(0x5E35B1, -50, -64, 18, 58); R(0x7E57C2, -34, -23, 52, 17); T(0x3E2723, 4.5, -42, -5, -42, 0); T(0x3E2723, 4.5, 12, -5, 12, 0); D(0x9575CD, 1, -41, -64, 9, 5);
                    break;
                case "poules":
                    for (int i = 0; i < 3; i++)
                    {
                        double x = o.M1.X + new[] { -27, 1, 28 }[i] + 2 * Math.Sin(f + i), y = o.M1.Y + new[] { -34, -54, -32 }[i] + 2.5 * Math.Sin(4 * f + i), w = 11 * Math.Sin(4 * f + i);
                        T(0xBDBDBD, 1.2, o.M1.X, o.M1.Y, x, y + 8); D(0xFAFAFA, 1, x, y, 11.5, 9); D(0xFAFAFA, 1, x + 11, y - 9, 6, 6); P(0xFFB300, x + 16, y - 11, x + 22, y - 8.5, x + 16, y - 6);
                        D(0xE53935, 1, x + 10, y - 16, 3.4, 2.8); D(0x1B1B1B, 1, x + 12.5, y - 10, 1.2, 1.2); T(0xB0BEC5, 5, x - 1, y - 2, x - 11, y - 3 - w);
                    }
                    break;
                case "popups":                                       // trois fenêtres pub surgissent ; trois coups de marteau
                    aussi("marteau");
                    for (int i = 0; i < 3; i++)
                    {
                        double t0 = 0.02 + 0.28 * i, coup = 0.2 + 0.28 * i, x = new[] { 84, 92, 82 }[i], y = new[] { -62, -84, -52 }[i], k = K((phase - t0) / 0.05);
                        if (phase < t0 || phase > coup + 0.14) continue;
                        if (phase < coup) { R(0xFAFAFA, x - 27 * k, y - 20 * k, 54 * k, 40 * k); if (k > 0.9) { R(gaies[(2 * i) % 5], x - 27, y - 20, 54, 9); T(0xFFFFFF, 1.6, x + 19, y - 18, x + 24, y - 13); T(0xFFFFFF, 1.6, x + 24, y - 18, x + 19, y - 13); R(gaies[(2 * i + 3) % 5], x - 18, y - 4, 36, 14); } continue; }
                        double u = (phase - coup) / 0.14;
                        for (int j = 0; j < 8; j++) { double a = 0.8 * j, px = x + (14 + 46 * u) * Math.Cos(a), py = y + (10 + 34 * u) * Math.Sin(a) + 60 * u * u; P(j % 3 == 0 ? gaies[(2 * i) % 5] : 0xFAFAFA, px - 6, py + 4, px + 6, py + 3, px + 1, py - 7); }
                    }
                    break;
                case "poele":                                        // un œuf dans la poêle ; puis l'omelette brûle
                    {
                        Point b = o.M1 + av * 26;
                        V(0x37474F, 4.5, o.M1 - av * 3, b);
                        D(0x263238, 1, b.X + 8, b.Y + 1, 17, 5);
                        if (phase > 0.1 && phase < 0.26) D(0xFFF3DC, 1, o.M2.X + 3, o.M2.Y, 5, 6.5);
                        if (phase > 0.28) { bool brule = phase > 0.66; D(brule ? 0x3E2723 : 0xFFFFFF, 1, b.X + 8, b.Y - 2, 12, 3.2); D(brule ? 0x4E342E : 0xFFB300, 1, b.X + 8, b.Y - 4, 5, 3.4); }
                        if (phase > 0.62 && phase < 0.92) for (int i = 0; i < 5; i++) { double k = (4 * phase + i / 5.0) % 1; D(i % 2 == 0 ? 0xFF7043 : 0xFFCA28, 0.95 * (1 - k), b.X + 8 + 5 * Math.Sin(3 * i + 9 * k), b.Y - 6 - 24 * k, 5.5 * (1.1 - k), 8 * (1.1 - k)); }
                        if (phase > 0.64) for (int i = 0; i < 4; i++) { double k = (2 * phase + i / 4.0) % 1; D(0x78909C, 0.55 * (1 - k), b.X + 8 + 10 * Math.Sin(4 * k + i), b.Y - 26 - 52 * k, 6 + 9 * k, 6 + 8 * k); }
                        break;
                    }
                case "blocstete":
                    for (int i = 0; i < 4; i++)
                    {
                        double x = tete.X + 0.9 * (i + 1) * (i + 1) * Math.Sin(f), y = tete.Y - r - 1 - 16 * i;
                        R(i == 3 ? 0x66BB6A : i == 1 ? 0x90A4AE : i == 2 ? 0xC49A6C : 0x8D6E63, x - 8, y - 16, 16, 16);
                    }
                    break;
                case "visagedessine":                                // l'autre lui dessine un visage
                    if (phase > 0.42) Visage(dc, q, r * s, phase < 0.56 ? 0 : 1, epaisseur);
                    break;
                case "cible":                                        // trois tirs dévient sur la lame
                    for (int i = 0; i < 3; i++)
                    {
                        double k = (phase - 0.08 - 0.27 * i) / 0.22;
                        if (k < 0 || k > 1) continue;
                        double sx = 46, sy = new[] { -100, -64, -108 }[i], x = k < 0.5 ? 168 - (168 - sx) * 2 * k : sx + 120 * (2 * k - 1), y = k < 0.5 ? -84 + (sy + 84) * 2 * k : sy + new[] { -90, 50, -60 }[i] * (2 * k - 1);
                        double dx = k < 0.5 ? 12 : -10, dy = k < 0.5 ? 0 : -new[] { -8, 5, -6 }[i];
                        T(0xFF5252, 4.5, x - dx, y - dy, x + dx, y + dy); T(0xFFEBEE, 1.8, x - dx, y - dy, x + dx, y + dy);
                        if (Math.Abs(k - 0.5) < 0.1) D(0xFFFFFF, 0.8, sx, sy, 9, 9);
                    }
                    aussi("sabrelaser");
                    break;
                default: return Suite2(dc, objet, o, e, s, phase, couleur, epaisseur);
            }
            return true;
        }

        // vingt-cinquième fournée
        static bool Suite2(DrawingContext dc, string objet, Dessin.Os o, Func<Point, Point> e, double s, double phase, Color couleur, double epaisseur)
        {
            double f = 2 * Math.PI * phase;
            Pen bord = Dessin.Plume(Color.FromArgb(150, 20, 20, 30), Math.Max(1, epaisseur * 0.18));
            Vector av = o.M1 - o.C1, av2 = o.M2 - o.C2, haut = o.Tete - o.Cou, dos = o.Cou - o.Hanche;
            if (av.Length > 0.01) av.Normalize();
            if (av2.Length > 0.01) av2.Normalize();
            if (haut.Length > 0.01) haut.Normalize();
            if (dos.Length > 0.01) dos.Normalize();
            Vector n = new Vector(-av.Y, av.X), avant = new Vector(-haut.Y, haut.X);
            Point m = Milieu(o.M1, o.M2), tete = o.Tete;
            double r = o.Rayon;
            double sens = e(new Point(1, 0)).X < e(new Point(0, 0)).X ? -1 : 1;      // tourné vers la gauche : ce qui se lit ne doit pas être à l'envers
            Func<double, double, Point> q = (a, h) => e(tete + avant * (a * r) + haut * (h * r));
            Action<string> aussi = autre => Dessin.Objet(dc, autre, o, e, s, phase, couleur, epaisseur);
            Action<int, double, double, double, double, double> T = (c, g, x1, y1, x2, y2) => dc.DrawLine(Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(new Point(x1, y1)), e(new Point(x2, y2)));
            Action<int, double, Point, Point> V = (c, g, a, b) => dc.DrawLine(Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(a), e(b));
            Action<int, double, double, double, double, double> D = (c, op, x, y, rx, ry) => dc.DrawEllipse(Pinceau(c, op), null, e(new Point(x, y)), Math.Abs(rx) * s, Math.Abs(ry) * s);
            Action<int, double, double, double, double> R = (c, x, y, w, h) => dc.DrawRectangle(Pinceau(c), bord, new Rect(e(new Point(x, y)), e(new Point(x + w, y + h))));
            Polygone P = (c, xy) => { var pts = new Point[xy.Length / 2]; for (int i = 0; i < pts.Length; i++) pts[i] = e(new Point(xy[2 * i], xy[2 * i + 1])); Forme(dc, Teinte(c), bord, pts); };
            Action<int, double, double, double> Dome = (c, x, rx, ry) =>
            {
                var pts = new Point[17];
                for (int i = 0; i < 17; i++) pts[i] = e(new Point(x - rx * Math.Cos(Math.PI * i / 16), -ry * Math.Sin(Math.PI * i / 16)));
                Forme(dc, Teinte(c), bord, pts);
            };
            Func<double, double> K = u => { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); };
            int[] gaies = { 0xE53935, 0xFFB300, 0x43A047, 0x1E88E5, 0x8E24AA };
            Action<int, double, double, double, double> Anneau = (c, g, x, y, rr) => dc.DrawEllipse(null, Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(new Point(x, y)), rr * s, rr * s);
            Func<string, double, int, FormattedText> Ecrit = (texte, taille, c) => new FormattedText(texte, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), taille, Pinceau(c));
            switch (objet)
            {
                // ------------------------------------------------ vingt-cinquième fournée : en chemin
                case "montgolfiere":
                    {
                        double x = o.Hanche.X, y = o.Hanche.Y;
                        D(0xE53935, 1, x, y - 152, 50, 54); D(0xFFB300, 1, x, y - 152, 33, 54); D(0xE53935, 1, x, y - 152, 14, 54);
                        T(0x8D6E63, 1.8, x - 32, y - 112, x - 21, y - 8); T(0x8D6E63, 1.8, x + 32, y - 112, x + 21, y - 8);
                        P(0xFFB300, x - 5, y - 86, x + 5, y - 86, x, y - 101 - 4 * Math.Sin(8 * f)); R(0xA1662F, x - 24, y - 8, 48, 46); T(0x7A4A20, 2, x - 24, y + 6, x + 24, y + 6); T(0x7A4A20, 2, x - 24, y + 21, x + 24, y + 21);
                        break;
                    }
                case "deltaplane":
                    {
                        double x = o.Cou.X - 4, y = o.Cou.Y - 30;
                        V(0xB0BEC5, 2, new Point(x + 8, y + 2), o.M1); V(0xB0BEC5, 2, new Point(x - 14, y + 2), o.M1); V(0xB0BEC5, 2, new Point(x - 16, y + 2), o.Hanche);
                        P(0xFF7043, x + 60, y + 9, x - 50, y - 12, x - 42, y + 3); P(0xFFCC80, x + 60, y + 9, x - 42, y + 3, x - 30, y + 10);
                        break;
                    }
                case "pogo":
                    {
                        double x = o.Hanche.X + 9, pied = Math.Max(o.P1.Y, o.P2.Y), bas = Math.Min(0, pied + 24);
                        T(0x90A4AE, 4, x, pied, x + 3, o.Cou.Y + 22); T(0xE53935, 5, x - 5, o.Cou.Y + 22, x + 15, o.Cou.Y + 20); T(0x546E7A, 5, x - 10, pied + 1, x + 9, pied + 1);
                        for (int i = 0; i < 5; i++) T(0xFFB300, 2.6, x + (i % 2 == 0 ? -5 : 5), pied + (bas - pied) * i / 5, x + (i % 2 == 0 ? 5 : -5), pied + (bas - pied) * (i + 1) / 5);
                        break;
                    }
                case "gyropode":
                    T(0x607D8B, 4, 12, -15, 26, -68); T(0x37474F, 5, 18, -69, 33, -69); R(0x455A64, -14, -19, 32, 6); D(0x263238, 1, 2, -13, 13, 13); D(0xB0BEC5, 1, 2, -13, 7, 7);
                    for (int i = 0; i < 3; i++) { double a = 2 * f + Math.PI * i / 3; T(0x263238, 1.8, 2 - 7 * Math.Cos(a), -13 - 7 * Math.Sin(a), 2 + 7 * Math.Cos(a), -13 + 7 * Math.Sin(a)); }
                    break;
                case "kart":
                    P(0xE53935, -36, -6, -36, -22, -18, -28, 2, -14, 42, -19, 68, -10, 68, -5, -36, -5); T(0x263238, 3, 24, -17, 29, -34); D(0xFFFFFF, 1, -22, -17, 5.5, 5.5);
                    foreach (double x in new[] { -20.0, 48 })
                    {
                        D(0x263238, 1, x, -9, 10, 10); D(0xB0BEC5, 1, x, -9, 4.5, 4.5); T(0x263238, 1.6, x - 4 * Math.Cos(3 * f), -9 - 4 * Math.Sin(3 * f), x + 4 * Math.Cos(3 * f), -9 + 4 * Math.Sin(3 * f));
                    }
                    for (int i = 0; i < 4; i++) { double k = (2 * phase + i / 4.0) % 1; D(0xCFD8DC, 0.6 * (1 - k), -44 - 56 * k, -13 - 12 * k, 4 + 6 * k, 4 + 5 * k); }
                    break;
                case "locomotive":
                    {
                        R(0xB71C1C, -34, -146, 56, 7); T(0x5D4037, 3, -30, -140, -30, -40); T(0x5D4037, 3, 16, -140, 16, -40);
                        R(0x2E7D32, -30, -44, 46, 30); R(0x388E3C, 16, -50, 54, 34); R(0x37474F, 50, -68, 11, 18); R(0x37474F, 46, -73, 19, 6); D(0xFFEE58, 1, 72, -38, 4, 5); R(0x5D4037, -34, -17, 110, 6);
                        double c = 6 * Math.Cos(2 * f), b = 6 * Math.Sin(2 * f);
                        foreach (double x in new[] { -18.0, 10, 38, 62 }) { D(0xB71C1C, 1, x, -9, 9, 9); D(0xFFCDD2, 1, x, -9, 3, 3); }
                        T(0xCFD8DC, 3, -18 + c, -9 + b, 38 + c, -9 + b);
                        for (int i = 0; i < 5; i++) { double k = (phase + i / 5.0) % 1; D(0xECEFF1, 0.8 * (1 - k), 55 - 80 * k, -80 - 50 * k, 6 + 11 * k, 6 + 10 * k); }
                        break;
                    }
                case "caddie":
                    for (int i = 0; i <= 6; i++) { double k = i / 6.0; T(0xB0BEC5, 1.8, -36 + 76 * k, -60 + 8 * k, -26 + 56 * k, -20); }
                    for (int i = 0; i < 4; i++) { double k = i / 3.0; T(0xB0BEC5, i % 3 == 0 ? 3 : 1.8, -36 + 10 * k, -60 + 40 * k, 40 - 10 * k, -52 + 32 * k); }
                    T(0xE53935, 5, -48, -66, -36, -60); T(0x90A4AE, 3, -24, -20, -22, -9); T(0x90A4AE, 3, 28, -20, 30, -9); D(0x263238, 1, -22, -5, 5, 5); D(0x263238, 1, 30, -5, 5, 5);
                    break;
                case "bouee":
                    {
                        double x = o.Hanche.X, y = o.Hanche.Y;
                        D(0x29B6F6, 0.5, x, -4, 120, 8); D(0xFFD54F, 1, x, y + 1, 33, 11); D(0xFFB300, 0.6, x, y - 3, 20, 4); T(0xFFD54F, 10, x + 28, y - 2, x + 35, y - 16); D(0xFFD54F, 1, x + 37, y - 21, 11, 10);
                        P(0xFB8C00, x + 46, y - 24, x + 59, y - 20, x + 46, y - 16); D(0x2A2A33, 1, x + 40, y - 24, 1.9, 1.9);
                        for (int i = 0; i < 5; i++) D(0xE1F5FE, 0.8, x - 96 + 48 * i + 8 * Math.Sin(f), -5, 10, 1.6);
                        break;
                    }
                case "pneu":
                    {
                        Point c = o.Hanche + dos * 16;
                        Anneau(0x37474F, 13, c.X, c.Y, 52); Anneau(0x90A4AE, 2.4, c.X, c.Y, 44);
                        for (int i = 0; i < 12; i++) { double a = f + Math.PI * i / 6; T(0x1B2428, 3, c.X + 53 * Math.Cos(a), c.Y + 53 * Math.Sin(a), c.X + 59 * Math.Cos(a), c.Y + 59 * Math.Sin(a)); }
                        break;
                    }
                case "rouecyr":
                    { Point c = o.Hanche + dos * 16; Anneau(0xCFD8DC, 5, c.X, c.Y, 60); Anneau(0xFFFFFF, 1.4, c.X, c.Y, 61); break; }
                case "desert":
                    D(0xFFB300, 0.95, 74, -232, 19, 19);
                    for (int i = 0; i < 8; i++) { double a = (i + phase) * Math.PI / 4; T(0xFFCA28, 3, 74 + 25 * Math.Cos(a), -232 + 25 * Math.Sin(a), 74 + 34 * Math.Cos(a), -232 + 34 * Math.Sin(a)); }
                    for (int i = 0; i < 3; i++) { double k = (2 * phase + i / 3.0) % 1; D(0x4FC3F7, 1 - k, tete.X - 12 - 8 * k, tete.Y - 8 + 44 * k * k, 2.6, 3.6); }
                    break;
                case "nuagepluie":
                    {
                        double x = tete.X, y = tete.Y - 70;
                        for (int i = 0; i < 10; i++) { double k = (3 * phase + i * 0.37) % 1, a = y + 8 + (-y - 18) * k; T(0x4FC3F7, 2.2, x - 34 + 7.6 * i, a, x - 36 + 7.6 * i, a + 8); }
                        D(0x78909C, 1, x - 22, y, 21, 14); D(0x78909C, 1, x + 23, y, 20, 13); D(0x90A4AE, 1, x, y - 8, 24, 18);
                        break;
                    }
                case "colle":
                    D(0x9CCC65, 1, 0, -1, 78, 4.5);
                    foreach (Point p in new[] { o.P1, o.P2 })
                        if (p.Y < -4) for (int j = -1; j <= 1; j++) T(0x9CCC65, Math.Max(1.2, 4 + p.Y * 0.08), p.X + 3 * j, p.Y, p.X + 9 * j - 6, -2);
                    break;
                case "rocherderriere":
                    D(0x8D6E63, 1, -108, -50, 50, 50);
                    for (int i = 0; i < 6; i++) { double a = f + i * 1.05, d = 18 + 16 * (i % 2); D(0x6D4C41, 1, -108 + d * Math.Cos(a), -50 + d * Math.Sin(a), 9 - i % 3, 7); }
                    for (int i = 0; i < 5; i++) { double k = (2 * phase + i / 5.0) % 1; D(0xBCAAA4, 0.7 * (1 - k), -70 - 70 * k, -4 - 16 * k, 5 + 6 * k, 4 + 5 * k); }
                    break;
                case "nenuphars":
                    D(0x29B6F6, 0.35, 0, 1, 168, 6);
                    for (int k = -1; k <= 2; k++)
                    {
                        double x = 100 * (k - phase);
                        if (Math.Abs(x) > 142) continue;
                        D(0x43A047, 1, x, -2, 27, 5); T(0x2E7D32, 1.6, x, -2, x + 20, -4);
                    }
                    break;
                case "clavier":
                    for (int k = -3; k <= 5; k++)
                    {
                        double x = 44 * k - 88 * phase;
                        if (Math.Abs(x) > 148) continue;
                        double h = (k == 0 && phase < 0.16) || (k == 2 && phase > 0.92) ? 5 : 11;
                        R(0xECEFF1, x - 20, -h, 40, h); T(0x90A4AE, 2, x - 9, -h + 3.5, x + 9, -h + 3.5);
                    }
                    break;
                case "dinosaure":
                    {
                        double y = o.Hanche.Y + 20, w = 9 * Math.Sin(f);
                        P(0x7CB342, -36, y - 10, -112, y + 10 + w, -36, y + 12);
                        T(0x558B2F, 10, 22, y + 8, 22 + w, -3); T(0x558B2F, 10, -30, y + 8, -30 - w, -3); T(0x689F38, 10, 30, y + 8, 30 - w, -3); T(0x689F38, 10, -22, y + 8, -22 + w, -3);
                        D(0x7CB342, 1, -4, y, 46, 20); T(0x7CB342, 15, 30, y - 4, 62, y - 50 + 0.3 * w); D(0x7CB342, 1, 71, y - 54 + 0.3 * w, 16, 10); D(0xFFFFFF, 1, 72, y - 58 + 0.3 * w, 3.6, 3.6); D(0x2A2A33, 1, 73, y - 58 + 0.3 * w, 1.7, 1.7);
                        for (int i = 0; i < 4; i++) D(0x558B2F, 0.8, -32 + 16 * i, y + 2 - 5 * (i % 2), 4, 3);
                        break;
                    }
                case "tortue":
                    {
                        double w = 5 * Math.Sin(f);
                        T(0x8BC34A, 9, -24, -10, -24 + w, -3); T(0x8BC34A, 9, 22, -10, 22 - w, -3); T(0x8BC34A, 9, 30, -12, 46 + 0.5 * w, -20); D(0x8BC34A, 1, 51 + 0.5 * w, -22, 10, 8); D(0x2A2A33, 1, 54 + 0.5 * w, -24, 1.8, 1.8); P(0x8BC34A, -36, -8, -48, -4, -36, -3);
                        D(0x5D8A3A, 1, 0, -16, 38, 18); D(0x33691E, 0.75, -15, -19, 9, 7); D(0x33691E, 0.75, 8, -21, 9, 7); D(0x33691E, 0.75, 24, -14, 6, 5);
                        break;
                    }
                case "ballonsauteur":
                    {
                        double x = o.Hanche.X + 2, y = Math.Min(-19, o.Hanche.Y + 25);
                        T(0xD84315, 5, x + 12, y - 22, x + 18, y - 36); D(0xFF7043, 1, x, y, 27, Math.Min(27, -y)); D(0xFFFFFF, 0.45, x - 9, y - 11, 6, 5);
                        break;
                    }
                case "boulet":
                    for (int i = 1; i < 7; i++) D(0x90A4AE, 1, o.P2.X + (-62 - o.P2.X) * i / 7, o.P2.Y + (-11 - o.P2.Y) * i / 7 + 4 * Math.Sin(Math.PI * i / 7), 2.6, 2.2);
                    D(0x37474F, 1, -70, -12, 12, 12); D(0x90A4AE, 0.7, -74, -17, 3, 3);
                    break;
                case "sourisordi":
                    Dome(0xECEFF1, 0, 44, 17); T(0x90A4AE, 2, 12, -16, 12, -5); D(0x546E7A, 1, 24, -13, 5, 3);
                    for (int i = 0; i < 7; i++) T(0x90A4AE, 2.6, -42 - 16 * i, -5 - 4 * Math.Sin(f + i) * Math.Min(1, i), -58 - 16 * i, -5 - 4 * Math.Sin(f + i + 1));
                    break;
                case "tondeuse":
                    V(0x90A4AE, 3.5, o.M1, new Point(54, -16)); P(0xE53935, 36, -8, 41, -24, 68, -24, 80, -8); R(0x37474F, 47, -32, 14, 8); D(0x263238, 1, 43, -6, 6, 6); D(0x263238, 1, 73, -6, 6, 6);
                    for (int i = 0; i < 8; i++) { double x = 90 + (8 * i - 43 * phase + 640) % 64; T(0x43A047, 2.4, x, 0, x + 2, -12 - 3 * (i % 3)); }
                    for (int i = 0; i < 6; i++) { double k = (3 * phase + i / 6.0) % 1, x = 34 - 46 * k, y = -8 - 40 * k + 44 * k * k; T(0x66BB6A, 2, x, y, x - 4, y - 4); }
                    break;
                case "machette":
                    for (int i = 0; i < 4; i++)
                    {
                        double x = 52 + (42 * i - 42 * phase + 168) % 168;
                        if (x > 150) continue;
                        T(0x2E7D32, 5, x, -230, x + 6 * Math.Sin(i + f), -74 - 12 * (i % 2)); D(0x43A047, 1, x + 5, -96 - 12 * (i % 2), 9, 4); D(0x43A047, 1, x - 6, -130, 9, 4);
                    }
                    for (int i = 0; i < 4; i++) { double k = (2 * phase + i / 4.0) % 1; D(0x66BB6A, 1 - k, 54 - 8 * i, -86 + 80 * k, 6, 3); }
                    V(0xCFD8DC, 5.5, o.M1, o.M1 + av * 36); V(0x5D4037, 6, o.M1 - av * 5, o.M1 + av * 5);
                    break;
                case "sacs":
                    foreach (Point p in new[] { o.M2, o.M1 })
                    {
                        T(0xE6C08A, 5, p.X + 3, p.Y + 12, p.X + 11, p.Y - 10); T(0x66BB6A, 4, p.X - 5, p.Y + 12, p.X - 8, p.Y - 5);
                        T(0x8D6E63, 2, p.X - 8, p.Y + 10, p.X, p.Y); T(0x8D6E63, 2, p.X + 8, p.Y + 10, p.X, p.Y); P(p == o.M1 ? 0xD7A86E : 0xC49A6C, p.X - 13, p.Y + 8, p.X + 13, p.Y + 8, p.X + 11, p.Y + 36, p.X - 11, p.Y + 36);
                    }
                    break;
                case "bandelettes":
                    {
                        Vector fw = new Vector(-dos.Y, dos.X);
                        for (int i = 0; i < 4; i++) dc.DrawLine(Dessin.Plume(Teinte(0xF5F0E1), Math.Max(1.4, 4 * s)), q(-0.85 + 0.1 * i, -0.6 + 0.42 * i), q(0.85 - 0.05 * i, -0.45 + 0.4 * i));
                        for (int i = 0; i < 6; i++) { Point p = o.Hanche + dos * (4 + 6 * i); V(0xF5F0E1, 3.2, p - fw * 5 + dos * 2, p + fw * 5); }
                        foreach (Point p in new[] { o.M1, o.Hanche })
                            for (int j = 0; j < 6; j++) T(0xF5F0E1, 3.4, p.X - 10 * j, p.Y + 5 * j * 0.6 + 4 * Math.Sin(2 * f + j) * Math.Min(1, j), p.X - 10 * (j + 1), p.Y + 5 * (j + 1) * 0.6 + 4 * Math.Sin(2 * f + j + 1));
                        break;
                    }
                case "drap":
                    {
                        double x = o.Hanche.X, bas = Math.Min(-3, Math.Max(o.P1.Y, o.P2.Y) - 1);
                        var xy = new List<double> { x - 30, bas, tete.X - 18, tete.Y + 2 };
                        for (int i = 0; i <= 8; i++) { double a = Math.PI * i / 8; xy.Add(tete.X - 18 * Math.Cos(a)); xy.Add(tete.Y - 18 * Math.Sin(a)); }
                        xy.Add(x + 30); xy.Add(bas);
                        for (int i = 1; i < 10; i++) { xy.Add(x + 30 - 6 * i); xy.Add(bas - 5 * Math.Abs(Math.Sin(i * 1.57 + f))); }
                        P(0xF5F5F5, xy.ToArray()); D(0x1B1B22, 1, tete.X + 3, tete.Y, 3.2, 5); D(0x1B1B22, 1, tete.X + 12, tete.Y, 3, 5); D(0x1B1B22, 1, tete.X + 8, tete.Y + 11, 3, 2.4);
                        break;
                    }
                case "murets":
                    for (int k = 0; k < 2; k++)
                    {
                        double x = 221 * (0.5 + k - phase);
                        if (Math.Abs(x) > 150) continue;
                        R(0xA1887F, x - 10, -42, 20, 42); T(0x6D4C41, 1.6, x - 10, -28, x + 10, -28); T(0x6D4C41, 1.6, x - 10, -14, x + 10, -14); T(0x6D4C41, 1.6, x, -42, x, -28); T(0x6D4C41, 1.6, x - 4, -14, x - 4, 0);
                    }
                    break;

                // --- métiers, maison, école
                case "maillet":
                    {
                        R(0x6D4C41, 30, -50, 64, 8); T(0x5D4037, 5, 38, -42, 38, 0); T(0x5D4037, 5, 86, -42, 86, 0); R(0xA1887F, 44, -55, 20, 5);
                        Point t = o.M1 + av * 20; V(0xA1662F, 4, o.M1 - av * 4, t); V(0x5D4037, 11, t - n * 9, t + n * 9);
                        break;
                    }
                case "tableaunoir":
                    R(0x2E5D4B, 34, -150, 80, 82); T(0x8D6E63, 4, 34, -150, 114, -150); T(0x8D6E63, 4, 34, -68, 114, -68); T(0x8D6E63, 4, 34, -150, 34, -68); T(0x8D6E63, 4, 114, -150, 114, -68); T(0x8D6E63, 4, 44, -68, 40, 0); T(0x8D6E63, 4, 104, -68, 108, 0);
                    for (int i = 0; i < 2; i++)
                    {
                        double k = (phase - 0.1 - 0.32 * i) / 0.22;
                        for (int j = 0; j < 16 && j / 16.0 < k; j++) { double x = 42 + 3.8 * j, y = -114 + 22 * i; T(0xFFFFFF, 2.2, x, y - (j % 2 == 0 ? 5 : 0), x + 3.8, y - (j % 2 == 0 ? 0 : 5)); }
                    }
                    if (phase < 0.68) D(0xFFFFFF, 1, o.M1.X + 2, o.M1.Y - 2, 2.8, 2.8);
                    break;
                case "pupitre": case "pupitresieste":
                    T(0x8D6E63, 4, -18, -30, 12, -30); T(0x8D6E63, 4, -18, -30, -22, -66); T(0x8D6E63, 4, -15, -30, -17, 0); T(0x8D6E63, 4, 9, -30, 11, 0);
                    T(0xA1662F, 6, 22, -46, 78, -46); T(0x607D8B, 4, 30, -44, 26, 0); T(0x607D8B, 4, 70, -44, 74, 0); R(0xFFFFFF, 54, -52, 20, 4);
                    if (objet == "pupitresieste" && phase > 0.5 && phase < 0.84) aussi("zzz");
                    break;
                case "osancien":
                    {
                        double k = K((phase - 0.08) / 0.56);
                        D(0xD7B98A, 1, 58, 0, 40, 6);
                        if (phase < 0.72)
                        {
                            T(0xFFF8E1, 6, 58 - 16 * k, -5, 58 + 16 * k, -5); if (k > 0.8) { D(0xFFF8E1, 1, 41, -7, 4.5, 4); D(0xFFF8E1, 1, 75, -7, 4.5, 4); }
                            V(0xA1662F, 3, o.M1, o.M1 + av * 10); V(0x5D4037, 6, o.M1 + av * 10, o.M1 + av * 15);
                            for (int i = 0; i < 4; i++) { double u = (8 * phase + i / 4.0) % 1; D(0xD7B98A, 0.8 * (1 - u), 58 + 24 * u, -6 - 14 * u, 3 + 3 * u, 2 + 2 * u); }
                        }
                        else { V(0xFFF8E1, 6, o.M1 - n * 17, o.M1 + n * 17); foreach (double c in new[] { -19.0, 19 }) { Point p = o.M1 + n * c; D(0xFFF8E1, 1, p.X - 3, p.Y, 4.5, 4.5); D(0xFFF8E1, 1, p.X + 3, p.Y, 4.5, 4.5); } }
                        break;
                    }
                case "statuepierre":
                    R(0x90A4AE, 46, -5, 44, 5);
                    if (phase < 0.62)
                    {
                        double u = phase / 0.62;
                        P(0xB0BEC5, 48 + 6 * u, -5, 50 + 8 * u, -104, 86 - 8 * u, -108, 88 - 6 * u, -5);
                        for (int i = 0; i < 6; i++) { double k = (7 * phase + i / 6.0) % 1; D(0xCFD8DC, 1 - k, 48 - 24 * k, -50 - 10 * i + 50 * k * k, 3, 2.4); }
                        Point t = o.M1 + av * 14; V(0x8D6E63, 3.5, o.M1, t); V(0x607D8B, 9, t - n * 6, t + n * 6);
                    }
                    else
                    {
                        T(0xB0BEC5, 6, 68, -49, 59, -5); T(0xB0BEC5, 6, 68, -49, 77, -5); T(0xB0BEC5, 6, 68, -49, 68, -86); T(0xB0BEC5, 6, 49, -86, 87, -86); T(0xB0BEC5, 6, 49, -86, 49, -104); T(0xB0BEC5, 6, 87, -86, 87, -104); D(0xB0BEC5, 1, 68, -100, 12, 12);
                    }
                    break;
                case "forge":
                    {
                        P(0x546E7A, 36, -38, 88, -38, 80, -30, 68, -26, 72, 0, 48, 0, 52, -26, 40, -30); T(0xFF7043, 5.5, 40, -41, 76, -41); V(0x90A4AE, 3, o.M2, new Point(44, -41));
                        Point t = o.M1 + av * 16; V(0x8D6E63, 4, o.M1 - av * 3, t); V(0x455A64, 11, t - n * 7, t + n * 7);
                        double u = (phase - 0.5) / 0.35;
                        if (u > 0 && u < 1) for (int i = 0; i < 9; i++) { double a = 0.35 * i; D(0xFFCA28, 1 - u, 62 + 46 * u * Math.Cos(a), -42 - 44 * u * Math.Sin(a) + 40 * u * u, 2.2, 2.2); }
                        break;
                    }
                case "cartemeteo":
                    R(0xE3F2FD, 36, -158, 108, 90); P(0xA5D6A7, 48, -80, 60, -122, 84, -146, 114, -132, 132, -98, 108, -78, 76, -74); D(0xFFB300, 1, 60, -136, 9, 9);
                    for (int i = 0; i < 8; i++) { double a = (i + 2 * phase) * Math.PI / 4; T(0xFFB300, 1.8, 60 + 11 * Math.Cos(a), -136 + 11 * Math.Sin(a), 60 + 15 * Math.Cos(a), -136 + 15 * Math.Sin(a)); }
                    D(0x90A4AE, 1, 100, -114, 10, 7); D(0x90A4AE, 1, 112, -112, 9, 6); D(0xB0BEC5, 1, 106, -118, 9, 7); P(0xFFB300, 104, -106, 98, -94, 104, -94, 100, -84, 112, -98, 105, -98, 110, -106);
                    V(0x8D6E63, 3, o.M1, o.M1 + av * 22);
                    break;
                case "fourbrulant":
                    {
                        double k = K((phase - 0.1) / 0.07) * (1 - K((phase - 0.34) / 0.06)), saut = phase > 0.36 && phase < 0.7 ? 20 * Math.Abs(Math.Sin(22 * phase)) : 0;
                        R(0x78909C, 46, -66, 56, 66); R(k > 0.3 ? 0xFF7043 : 0x37474F, 53, -48, 42, 32); P(0x546E7A, 52, -15, 96, -15, 96 - 26 * k, -50 + 36 * k + 2, 52 - 26 * k, -50 + 36 * k + 2);
                        D(0xECEFF1, 1, 58, -58, 3, 3); D(0xECEFF1, 1, 70, -58, 3, 3); D(0xE53935, 1, 88, -58, 3, 3);
                        double x = phase < 0.2 ? -999 : phase < 0.74 ? m.X + 4 : 74, y = phase < 0.74 ? m.Y - 4 - saut : -66;
                        if (x > -900) { R(0x8D5A34, x - 15, y - 11, 30, 11); R(0xF8BBD0, x - 15, y - 16, 30, 6); for (int i = 0; i < 3; i++) { double u = (3 * phase + i / 3.0) % 1; D(0xECEFF1, 0.6 * (1 - u), x - 8 + 8 * i, y - 20 - 18 * u, 3 + 2 * u, 3 + 3 * u); } }
                        break;
                    }
                case "legumes":
                    {
                        R(0xA1662F, 26, -52, 86, 6); T(0x8D6E63, 4, 34, -46, 34, 0); T(0x8D6E63, 4, 104, -46, 104, 0); R(0xE6C08A, 34, -56, 44, 4); T(0xFB8C00, 8, 40, -60, 44 + 26 * (1 - phase), -60);
                        D(0x4FC3F7, 1, 95, -60, 13, 8); for (int i = 0; i < 12 * phase; i++) D(0xFFA726, 1, 87 + 4 * (i % 5), -65 - 3 * (i / 5), 3.4, 2.4);
                        double k = (8 * phase) % 1; D(0xFFA726, 1, 58 + 34 * k, -64 - 60 * k * (1 - k), 3.6, 2.4);
                        T(0xECEFF1, 5, o.M1.X + 2, o.M1.Y + 2, o.M1.X + 20, o.M1.Y + 6); V(0x5D4037, 5, o.M1 - av * 3, new Point(o.M1.X + 3, o.M1.Y + 2));
                        break;
                    }
                case "grillepain":
                    R(0xA1662F, 36, -52, 70, 6); T(0x8D6E63, 4, 44, -46, 44, 0); T(0x8D6E63, 4, 98, -46, 98, 0); R(0xB0BEC5, 52, -75, 38, 23); T(0x37474F, 3, 58, -75, 84, -75); D(0xE53935, 1, 84, -60, 2.6, 2.6);
                    for (int i = 0; i < 2; i++)
                    {
                        double u = (phase - 0.34 - 0.1 * i) / 0.24; Point but = i == 0 ? o.M1 : tete + avant * 15 - haut * 3;
                        double x = u <= 0 ? 64 + 12 * i : u >= 1 ? but.X + 4 : 64 + 12 * i + (but.X + 4 - 64 - 12 * i) * u, y = u <= 0 ? -78 : u >= 1 ? but.Y : -78 + (but.Y + 78) * u - 330 * u * (1 - u);
                        R(0xC98A4B, x - 7, y - 7, 14, 14); R(0xF2C98A, x - 5, y - 5, 10, 10);
                    }
                    break;
                case "ketchup":
                    {
                        T(0xA1662F, 6, 32, -46, 96, -46); T(0x8D6E63, 4, 40, -44, 40, 0); T(0x8D6E63, 4, 88, -44, 88, 0); D(0xFFFFFF, 1, 64, -49, 26, 4); T(0xE6B36A, 10, 48, -55, 80, -55); T(0xB5432A, 5, 45, -59, 83, -59);
                        double k = K((phase - 0.7) / 0.05); Vector bas = new Vector(0.45, 0.89);
                        if (phase < 0.78) { V(0xE53935, 12, o.M1, o.M1 + bas * 18); V(0xFFFFFF, 5, o.M1 + bas * 22, o.M1 + bas * 28); }
                        if (k > 0) { D(0xE53935, 1, 62, -56, 36 * k, 13 * k); for (int i = 0; i < 5; i++) D(0xE53935, 1, 34 + 14 * i, -50 + (14 + 8 * (i % 3)) * k, 4, 7 * k); dc.DrawEllipse(Pinceau(0xE53935), null, q(0.5, 0.2), 6 * s, 5 * s); dc.DrawEllipse(Pinceau(0xE53935), null, q(0.1, -0.4), 4 * s, 4 * s); }
                        break;
                    }
                case "canettefolle":
                    if (phase < 0.84) { R(0x1E88E5, o.M1.X - 5, o.M1.Y - 15, 11, 18); R(0xCFD8DC, o.M1.X - 5, o.M1.Y - 17, 11, 3); }
                    if (phase > 0.4 && phase < 0.8)
                        for (int i = 0; i < 18; i++) { double k = (5 * phase + i / 18.0) % 1, a = -0.9 + 0.09 * i; D(0x8D5A34, 0.9 * (1 - k), o.M1.X + 70 * k * Math.Sin(a), o.M1.Y - 18 - 120 * k + 100 * k * k, 3, 3); D(0xFFE0B2, 0.9 * (1 - k), o.M1.X + 50 * k * Math.Sin(a + 0.1), o.M1.Y - 18 - 90 * k + 80 * k * k, 2.4, 2.4); }
                    break;
                case "etageretombe":
                    {
                        double k = K((phase - 0.5) / 0.05), c = K((phase - 0.56) / 0.05);
                        T(0x8D6E63, 6, 38, -114 + 111 * c, 116, -114 + 46 * k + 65 * c);
                        if (c < 1) T(0x90A4AE, 3, 46, -110 + 108 * c, 46, -98 + 96 * c);
                        for (int i = 0; i < 6; i++)
                        {
                            double u = K((phase - 0.52 - 0.012 * i) / 0.1), h = 18 + 4 * (i % 3), l = 10 + 12 * u;
                            if (i == 0 && phase < 0.18) { R(gaies[0], o.M1.X - 3, o.M1.Y - 16, 10, 18); continue; }
                            R(gaies[i % 5], 44 + 11 * i + 5 * u * (i - 2), -117 - h + (117 + h - (6 + 4 * (i % 2))) * u, l, h + (6 - h) * u);
                        }
                        break;
                    }
                case "cadretravers":
                    {
                        double[] t = { 0, 0.2, 0.28, 0.46, 0.54, 0.7, 0.76, 1 }, v = { 17, 17, -13, -13, 9, 9, 0, 0 };
                        double a = 0; for (int i = 0; i < 7; i++) if (phase >= t[i]) a = v[i] + (v[i + 1] - v[i]) * K((phase - t[i]) / (t[i + 1] - t[i]));
                        double y = -128 + 92 * K((phase - 0.86) / 0.05), c = Math.Cos(a * Math.PI / 180), b = Math.Sin(a * Math.PI / 180);
                        Func<double, double, double> X = (x, h) => 64 + x * c - h * b, Y = (x, h) => y + x * b + h * c;
                        D(0x90A4AE, 1, 64, -128, 2.6, 2.6); T(0x90A4AE, 1.6, 64, y, X(-22, 10), Y(-22, 10)); T(0x90A4AE, 1.6, 64, y, X(22, 10), Y(22, 10));
                        P(0xC9A227, X(-24, 8), Y(-24, 8), X(24, 8), Y(24, 8), X(24, 42), Y(24, 42), X(-24, 42), Y(-24, 42)); P(0x81D4FA, X(-19, 13), Y(-19, 13), X(19, 13), Y(19, 13), X(19, 37), Y(19, 37), X(-19, 37), Y(-19, 37)); P(0x66BB6A, X(-19, 37), Y(-19, 37), X(-6, 22), Y(-6, 22), X(19, 37), Y(19, 37));
                        break;
                    }
                case "busquifile":
                    {
                        T(0x90A4AE, 4, -44, 0, -44, -116); D(0x1E88E5, 1, -44, -126, 15, 15); R(0xFFFFFF, -51, -132, 14, 9);
                        double u = (phase - 0.42) / 0.15;
                        if (u > 0 && u < 1)
                        {
                            double x = 290 - 580 * u;
                            R(0xE53935, x - 112, -122, 224, 102); for (int i = 0; i < 5; i++) R(0xB3E5FC, x - 100 + 42 * i, -110, 32, 34); T(0xFFFFFF, 4, x - 112, -60, x + 112, -60); D(0x263238, 1, x - 70, -15, 15, 15); D(0x263238, 1, x + 70, -15, 15, 15);
                        }
                        for (int i = 0; i < 5; i++) { double k = (phase - 0.5 - 0.02 * i) / 0.22; if (k > 0 && k < 1) D(0xCFD8DC, 0.7 * (1 - k), 60 - 30 * i - 40 * k, -10 - 26 * k, 8 + 12 * k, 6 + 9 * k); }
                        break;
                    }
                case "reveilpantoufle":
                    {
                        bool sonne = phase > 0.16 && phase < 0.55; double dx = sonne ? 3 * Math.Sin(80 * f) : 0, u = (phase - 0.49) / 0.06, c = K((phase - 0.55) / 0.08);
                        D(0xECEFF1, 1, -70, -5, 22, 7); R(0x8D6E63, 94, -32, 42, 32); T(0x5D4037, 2, 94, -18, 136, -18);
                        double x = 114 + dx + 26 * c, y = -44 + 34 * c; D(0xE53935, 1, x, y, 11.5, 11.5); D(0xFFFFFF, 1, x, y, 8, 8); T(0x2A2A33, 1.8, x, y, x + 4, y - 4); T(0x2A2A33, 1.8, x, y, x, y + 5); D(0xFFB300, 1, x - 7, y - 11, 4, 4); D(0xFFB300, 1, x + 7, y - 11, 4, 4);
                        if (sonne) for (int i = 0; i < 2; i++) { double k = (12 * phase + i * 0.5) % 1; Anneau(0xFFEE58, 2, 114, -46, 14 + 16 * k); }
                        Point p = phase < 0.36 ? new Point(-28, -4) : u < 0 ? o.M1 : u < 1 ? new Point(o.M1.X + (112 - o.M1.X) * u, o.M1.Y + (-46 - o.M1.Y) * u - 40 * u * (1 - u)) : new Point(112 + 26 * c, -46 + 42 * c); D(0x42A5F5, 1, p.X, p.Y, 11, 4.5); D(0x90CAF9, 1, p.X + 4, p.Y - 3, 5, 4);
                        break;
                    }
                case "balletennis":
                    D(0xDCE775, 1, 150 * Math.Cos(f), -132 - 50 * Math.Abs(Math.Sin(f)), 6.5, 6.5); for (int i = 1; i < 4; i++) D(0xDCE775, 0.4 - 0.1 * i, 150 * Math.Cos(f - 0.1 * i), -132 - 50 * Math.Abs(Math.Sin(f - 0.1 * i)), 5.5, 5.5);
                    break;
                case "toise":
                    R(0xE6C08A, -27, -140, 10, 140); for (int i = 1; i < 14; i++) T(0x5D4037, 1.6, -27, -10 * i, i % 5 == 0 ? -18 : -22, -10 * i); T(0xE53935, 4, -30, tete.Y - 15, 18, tete.Y - 15);
                    break;
                case "bullegum":
                    {
                        double g = phase < 0.74 ? 3 + 31 * K((phase - 0.06) / 0.5) : 0, u = (phase - 0.74) / 0.16; Point c = tete + avant * (r - 1 + g) - haut * 4;
                        if (g > 0) { D(0xF48FB1, 0.88, c.X, c.Y, g, g); D(0xFFFFFF, 0.6, c.X - 0.35 * g, c.Y - 0.4 * g, 0.2 * g, 0.16 * g); }
                        if (u > 0) { dc.DrawEllipse(Pinceau(0xF48FB1), null, q(0.5, -0.2), 8 * s, 7 * s); if (u < 1) for (int i = 0; i < 9; i++) D(0xF48FB1, 1 - u, tete.X + 18 + (14 + 40 * u) * Math.Cos(i * 0.7), tete.Y + (14 + 40 * u) * Math.Sin(i * 0.7), 4, 3); }
                        break;
                    }
                case "ballonfou":
                    {
                        double g = phase < 0.36 ? 4 + 26 * K(phase / 0.34) : Math.Max(3, 30 * (1 - (phase - 0.36) / 0.42)); Point c = phase < 0.36 ? tete + avant * (r + g) : o.M1 + av * g;
                        D(0xE53935, 0.95, c.X, c.Y, g, 0.92 * g); D(0xFFFFFF, 0.5, c.X - 0.3 * g, c.Y - 0.4 * g, 0.2 * g, 0.15 * g);
                        if (phase > 0.36 && phase < 0.78) for (int i = 0; i < 6; i++) { double k = (12 * phase + i / 6.0) % 1; D(0xECEFF1, 0.7 * (1 - k), o.M1.X - av.X * 40 * k + 5 * Math.Sin(i * 2), o.M1.Y - av.Y * 40 * k + 5 * Math.Cos(i * 2), 2 + 4 * k, 2 + 4 * k); }
                        break;
                    }
                // --- espace, pirates, contes
                case "soucoupe":
                    {
                        double x = phase < 0.16 ? 230 * (1 - K(phase / 0.16)) : phase > 0.86 ? -240 * K((phase - 0.86) / 0.14) : 0, y = -264 + 3 * Math.Sin(6 * f), k = K((phase - 0.16) / 0.06) * (1 - K((phase - 0.8) / 0.05));
                        if (k > 0) Forme(dc, Teinte(0xFFF59D, 0.5 * k), null, e(new Point(x - 18, y + 8)), e(new Point(x + 18, y + 8)), e(new Point(x + 50, 0)), e(new Point(x - 50, 0)));
                        D(0x80DEEA, 0.95, x, y - 8, 20, 16); D(0x546E7A, 1, x, y + 3, 30, 9); D(0x90A4AE, 1, x, y, 50, 10);
                        for (int i = 0; i < 5; i++) D(gaies[(i + (int)(30 * phase)) % 5], 1, x - 34 + 17 * i, y + 2, 3.4, 3.4);
                        break;
                    }
                case "scaphandre":
                    {
                        Vector d = new Vector(dos.Y, -dos.X); Point h = o.Cou - dos * 4, b = o.Cou - dos * 31;
                        Forme(dc, Teinte(0xCFD8DC), bord, e(h + d * 3), e(h + d * 17), e(b + d * 17), e(b + d * 3)); V(0xE53935, 2.5, h + d * 10 - dos * 4, b + d * 10 + dos * 14);
                        D(0xB3E5FC, 0.35, tete.X, tete.Y, r + 8, r + 8); Anneau(0xECEFF1, 3.4, tete.X, tete.Y, r + 8); D(0xFFFFFF, 0.8, tete.X + 9, tete.Y - 11, 3, 4.5);
                        break;
                    }
                case "cableespace":
                    {
                        aussi("scaphandre");
                        for (int i = 0; i < 9; i++) D(0xFFF59D, 0.5 + 0.5 * Math.Sin(f + i * 1.9), -140 + 35 * i, -70 - (i * 67) % 190, 2, 2);
                        Point a = o.Cou - dos * 20 + new Vector(dos.Y, -dos.X) * 12;
                        for (int i = 0; i < 14; i++) { double u = i / 14.0, w = (i + 1) / 14.0; T(0xECEFF1, 2.6, a.X + (-166 - a.X) * u, a.Y + (-30 - a.Y) * u + 13 * Math.Sin(9 * u - f) * Math.Sin(Math.PI * u), a.X + (-166 - a.X) * w, a.Y + (-30 - a.Y) * w + 13 * Math.Sin(9 * w - f) * Math.Sin(Math.PI * w)); }
                        break;
                    }
                case "drapeaulune":
                    {
                        D(0xCFD8DC, 1, 0, 3, 150, 7); D(0x90A4AE, 1, -76, 0, 17, 3); D(0x90A4AE, 1, 96, 1, 12, 2.4);
                        for (int i = 0; i < 8; i++) D(0xFFF59D, 0.5 + 0.5 * Math.Sin(2 * f + i * 2.1), -130 + 37 * i, -150 - (i * 53) % 120, 2, 2);
                        Point p = phase < 0.36 ? o.M1 + new Vector(0, 46) : new Point(48, 2); double u = phase < 0.36 ? 14 : 22;
                        T(0xECEFF1, 3, p.X, p.Y, p.X, p.Y - 118);
                        Forme(dc, couleur, bord, e(new Point(p.X + 1, p.Y - 117)), e(new Point(p.X + 1 + u, p.Y - 119 + 2 * Math.Sin(3 * f))), e(new Point(p.X + 1 + 2.1 * u, p.Y - 116 - 2 * Math.Sin(3 * f))), e(new Point(p.X + 1 + 2.1 * u, p.Y - 90 - 2 * Math.Sin(3 * f))), e(new Point(p.X + 1 + u, p.Y - 93 + 2 * Math.Sin(3 * f))), e(new Point(p.X + 1, p.Y - 91)));
                        aussi("scaphandre");
                        break;
                    }
                case "barrenavire":
                    {
                        double w = 0.8 * Math.Sin(f);
                        T(0x5D4037, 8, 46, -44, 46, 0); Anneau(0xA1662F, 5, 46, -70, 19); D(0xFFB300, 1, 46, -70, 5, 5);
                        for (int i = 0; i < 8; i++) { double a = w + i * Math.PI / 4; T(0x8D6E63, 3.4, 46 + 5 * Math.Cos(a), -70 + 5 * Math.Sin(a), 46 + 28 * Math.Cos(a), -70 + 28 * Math.Sin(a)); }
                        for (int i = 0; i < 12; i++) { double k = (3 * phase + i * 0.39) % 1; T(0x81D4FA, 2, 130 - 25 * i - 60 * k, -250 + 250 * k, 122 - 25 * i - 60 * k, -232 + 250 * k); }
                        for (int i = 0; i < 4; i++) { double x = -135 + 90 * i + 14 * Math.Sin(f + i); P(0x1E88E5, x - 48, 4, x - 14, -11 - 4 * Math.Sin(2 * f + i), x + 6, -15 - 4 * Math.Sin(2 * f + i), x + 48, 4); D(0xFFFFFF, 0.9, x + 2, -14 - 4 * Math.Sin(2 * f + i), 7, 2.4); }
                        break;
                    }
                case "perroquet":
                    {
                        double x = o.M1.X, y = o.M1.Y, h = phase % 0.25 < 0.12 ? 2 : 0;
                        T(0x1E88E5, 5, x - 4, y - 6, x - 12, y + 14); D(0xE53935, 1, x, y - 12, 8, 12); D(0xFFB300, 1, x - 4, y - 12, 4, 8); D(0xE53935, 1, x + 3, y - 26, 7, 7); D(0xFFFFFF, 1, x + 5, y - 28, 2.6, 2.6); D(0x1B1B22, 1, x + 5.5, y - 28, 1.2, 1.2);
                        P(0x37474F, x + 8, y - 29, x + 16, y - 25 - h, x + 8, y - 25); P(0x37474F, x + 8, y - 24 + h, x + 13, y - 23 + 2 * h, x + 8, y - 22 + h);
                        break;
                    }
                case "coffretresor":
                    {
                        double k = K((phase - 0.46) / 0.1), v = K((phase - 0.64) / 0.07), u = Math.Min(1, phase / 0.44);
                        D(0x8D6E63, 1, 108, -2, 10 + 16 * u, 3 + 10 * u);
                        if (phase < 0.47)
                        {
                            Vector g = o.M1 - o.M2; if (g.Length > 0.1) g.Normalize(); Vector l = new Vector(-g.Y, g.X); Point b = o.M1 + g * 20;
                            V(0x8D6E63, 3.6, o.M2 - g * 8, b); Forme(dc, Teinte(0x90A4AE), bord, e(b - l * 6), e(b + l * 6), e(b + l * 5 + g * 11), e(b + g * 17), e(b - l * 5 + g * 11));
                            double w = (phase * 7.5) % 1; if (w > 0.55) for (int i = 0; i < 5; i++) D(0x8D6E63, 2.2 * (1 - w), 62 + 70 * (w - 0.55) + 6 * i, -20 - 120 * (w - 0.55) * (1.1 - w) * 4 - 5 * (i % 3), 3, 2.4);
                        }
                        if (k > 0)
                        {
                            if (v > 0) { D(0xFFF59D, 0.55 * v, 62, -36, 40, 34); }
                            R(0x8D5A2B, 42, -25 * k, 40, 25 * k); T(0xFFB300, 3, 42, -13 * k, 82, -13 * k); R(0xFFCA28, 58, -18 * k, 7, 9 * k);
                            P(0x6D4C41, 42 + 40 * v, -25 * k, 82, -25 * k, 82 + 12 * v, -36 * k - 14 * v, 48 + 36 * v, -36 * k - 22 * v);
                            if (v > 0.3) for (int i = 0; i < 9; i++) D(i % 4 == 1 ? 0xE91E63 : 0xFFCA28, 1, 46 + 4 * i, -27 - 4 * (i % 3) * v, 4.4, 3.4);
                        }
                        break;
                    }
                case "epeerocher":
                    {
                        if (phase < 0.62) { double w = phase > 0.12 && phase < 0.6 ? 1.2 * Math.Sin(60 * f) : 0; T(0xCFD8DC, 6, 54 + w, -62, 54, -16); T(0xFFB300, 4, 44 + w, -60, 64 + w, -60); T(0x5D4037, 4.5, 54 + w, -60, 54 + w, -74); D(0xE53935, 1, 54 + w, -76, 3, 3); }
                        P(0x78909C, 20, 0, 27, -17, 41, -27, 58, -29, 76, -20, 88, 0); T(0x546E7A, 2, 41, -27, 47, -12); T(0x546E7A, 2, 70, -22, 66, -8);
                        if (phase >= 0.62)
                        {
                            for (int i = 0; i < 12; i++) { double a = (i + 4 * phase) * Math.PI / 6; Point c = o.M1 + av * 30; T(0xFFF176, 2.6, c.X + 30 * Math.Cos(a), c.Y + 30 * Math.Sin(a), c.X + 46 * Math.Cos(a), c.Y + 46 * Math.Sin(a)); }
                            V(0xCFD8DC, 6, o.M1 + av * 8, o.M1 + av * 52); V(0x5D4037, 4.5, o.M1 - av * 6, o.M1 + av * 7); V(0xFFB300, 4, o.M1 + av * 8 - n * 10, o.M1 + av * 8 + n * 10);
                        }
                        break;
                    }
                case "chaudron":
                    {
                        for (int i = 0; i < 4; i++) P(i % 2 == 0 ? 0xFF7043 : 0xFFB300, 38 + 12 * i, 0, 44 + 12 * i, -13 - 4 * Math.Sin(9 * f + i), 50 + 12 * i, 0);
                        if (phase < 0.72) V(0xA1662F, 4, o.M1 - av * 5, new Point(62 + 11 * Math.Cos(12 * f), -50));
                        D(0x37474F, 1, 62, -31, 33, 25); D(0x263238, 1, 62, -52, 28, 6); D(0x7CB342, 1, 62, -53, 24, 4.4);
                        for (int i = 0; i < 6; i++) { double k = (5 * phase + i / 6.0) % 1; D(0xAED581, 0.95 * (1 - k), 46 + 6.4 * i, -54 - 30 * k, 3 + 3 * k, 3 + 3 * k); }
                        double v = K((phase - 0.66) / 0.1);
                        if (v > 0)
                        {
                            D(0x7CB342, 1, 62, -54 - 8 * v, 30 * v, 11 * v); foreach (double x in new[] { 33.0, 45, 60, 78, 92 }) T(0x7CB342, 9, x, -50, x + (x - 62) * 0.08, -50 + (44 + x % 7) * v); D(0x7CB342, 1, 60, -1, 66 * v, 5 * v);
                            for (int i = 0; i < 5; i++) { double k = (6 * phase + i / 5.0) % 1; D(0xDCEDC8, 0.8 * (1 - k), 40 + 12 * i, -66 - 60 * k, 5 + 5 * k, 5 + 5 * k); }
                        }
                        break;
                    }
                case "trone":
                    P(0xFFB300, -27, -34, -30, -132, -22, -122, -16, -138, -10, -122, -3, -132, -7, -34); R(0xC62828, -24, -116, 14, 80); R(0xFFB300, -27, -35, 47, 6); R(0xC62828, -20, -39, 38, 5);
                    T(0xFFB300, 5, -24, -32, -24, 0); T(0xFFB300, 5, 16, -32, 16, 0); T(0xFFB300, 5, -20, -57, 16, -57); T(0xFFB300, 4, 14, -56, 14, -34); D(0xFFB300, 1, 18, -58, 4.5, 4.5); aussi("couronne");
                    break;
                case "dragonneau":
                    {
                        double g = K((phase - 0.26) / 0.14) * (1 - K((phase - 0.42) / 0.03)), w = 7 * Math.Sin(6 * f), x = 72 + 5 * g, y = -44 - 7 * g;
                        P(0x66BB6A, 104, -24, 138, -10, 146, -18, 140, -4, 100, -10); P(0xA5D6A7, 92, -30, 112, -60 - w, 122, -40 - w, 104, -24); D(0x43A047, 1, 92, -20, 19, 15); D(0xFFF59D, 1, 86, -17, 10, 10); T(0x43A047, 6, 84, -8, 82, -2); T(0x43A047, 6, 100, -8, 102, -2);
                        T(0x43A047, 9, 84, -28, x + 2, y + 2); D(0x43A047, 1, x, y, 12, 10); D(0x43A047, 1, x - 10, y + 3, 7, 5.5); D(0xFFFFFF, 1, x - 2, y - 4, 4, g > 0.5 ? 1 : 4); D(0x1B1B22, 1, x - 3, y - 4, 1.8, g > 0.5 ? 0.6 : 2); T(0x2E7D32, 3, x + 5, y - 8, x + 10, y - 16);
                        double u = (phase - 0.43) / 0.13;
                        if (u > 0 && u < 1) for (int i = 0; i < 12; i++) { double k = (u * 2 + i / 12.0) % 1; D(i % 3 == 0 ? 0xFFEE58 : i % 3 == 1 ? 0xFF7043 : 0xFFB300, 1 - 0.6 * k, x - 16 - 62 * k, y + 3 - 44 * k + 10 * Math.Sin(i * 2.4) * k, 4 + 11 * k, 4 + 9 * k); }
                        if (phase > 0.5) { D(0x2A2A33, 0.55, tete.X, tete.Y, r + 1, r + 1); for (int i = 0; i < 4; i++) { double k = (3 * phase + i / 4.0) % 1; D(0x90A4AE, 0.7 * (1 - k), tete.X - 6 + 4 * i + 5 * Math.Sin(6 * k + i), tete.Y - r - 4 - 40 * k, 3 + 6 * k, 3 + 6 * k); } }
                        break;
                    }
                case "baguettemagique":
                    {
                        Point b = o.M1 + av * 22; V(0x3E2723, 3.6, o.M1 - av * 3, b);
                        if (phase < 0.52) for (int i = 0; i < 7; i++) { double k = (6 * phase + i / 7.0) % 1; D(gaies[i % 5], 1 - k, b.X + 16 * k * Math.Cos(i * 2.2), b.Y + 16 * k * Math.Sin(i * 2.2) + 14 * k * k, 3 - 2 * k, 3 - 2 * k); }
                        D(0xFFF59D, 1, b.X, b.Y, 4, 4); double v = K((phase - 0.5) / 0.06), u = (phase - 0.46) / 0.22;
                        if (v > 0)
                        {
                            for (int i = 0; i < 3; i++) { double l = 33 - 9 * i, y = -23 * v * i; R(i % 2 == 0 ? 0xF8BBD0 : 0xFFF8E1, 92 - l, y - 23 * v, 2 * l, 23 * v); T(0xFFFFFF, 4, 92 - l, y - 22 * v, 92 + l, y - 22 * v); for (int j = 0; j < 4 - i; j++) D(gaies[(i + j) % 5], 1, 92 - l + 9 + (2 * l - 18) * j / Math.Max(1, 3 - i), y - 11 * v, 2.6, 2.6); }
                            if (v > 0.9) { D(0xE53935, 1, 92, -74, 5, 5); T(0x43A047, 1.8, 92, -78, 97, -86); }
                        }
                        if (u > 0 && u < 1) for (int i = 0; i < 9; i++) D(0xECEFF1, 1 - u, 92 + (18 + 44 * u) * Math.Cos(i * 0.7), -36 + (16 + 40 * u) * Math.Sin(i * 0.7), 10 + 8 * u, 9 + 8 * u);
                        break;
                    }
                case "citrouilletete":
                    dc.DrawEllipse(Pinceau(0xEF6C00), bord, e(tete), 20 * s, 17 * s); D(0xFB8C00, 1, tete.X, tete.Y, 13, 17); D(0xFFA726, 1, tete.X, tete.Y, 5, 17); dc.DrawLine(Dessin.Plume(Teinte(0x558B2F), Math.Max(2, 5 * s)), q(0, 1.2), q(0.35, 1.75));
                    Forme(dc, Teinte(0xFFEE58), null, q(0.02, 0.1), q(0.42, 0.1), q(0.24, 0.55)); Forme(dc, Teinte(0xFFEE58), null, q(0.72, 0.1), q(1.12, 0.1), q(0.9, 0.55)); Forme(dc, Teinte(0xFFEE58), null, q(-0.1, -0.25), q(0.2, -0.4), q(0.4, -0.25), q(0.6, -0.4), q(0.8, -0.25), q(1.15, -0.3), q(0.75, -0.8), q(0.3, -0.8));
                    break;
                case "feubois":
                    {
                        D(0xA1887F, 1, 62, -1, 26, 3.5); R(0x8D6E63, 46, -6, 30, 5);
                        if (phase < 0.66) T(0xA1662F, 4, 61, -5, m.X, Math.Min(m.Y - 20, -34)); else { T(0xA1662F, 4, 50, -3, 78, -8); T(0x8D6E63, 4, 50, -8, 78, -2); }
                        double g = K((phase - 0.64) / 0.12);
                        if (phase > 0.28) for (int i = 0; i < 5; i++) { double k = (4 * phase + i / 5.0) % 1; D(0x90A4AE, 0.6 * (1 - k) * Math.Min(1, (phase - 0.28) * 4), 63 + 8 * Math.Sin(5 * k + i), -10 - 60 * k - 34 * g, 3 + 7 * k, 3 + 7 * k); }
                        if (g > 0) for (int i = 0; i < 3; i++) { double h = (44 - 13 * i) * g * (1 + 0.14 * Math.Sin(22 * f + i)), l = 14 - 4 * i; P(new[] { 0xFF7043, 0xFFB300, 0xFFEE58 }[i], 64 - l, -5, 64 - 0.6 * l, -5 - 0.45 * h, 64 + 3 * Math.Sin(15 * f), -5 - h, 64 + 0.7 * l, -5 - 0.5 * h, 64 + l, -5); }
                        break;
                    }
                case "grotte":
                    {
                        P(0x8D7B68, 38, 0, 34, -120, 48, -164, 92, -172, 160, -160, 160, 0); D(0x7A6A58, 1, 64, -150, 14, 6); D(0x7A6A58, 1, 130, -18, 18, 8);
                        double[] b = { 54, -86, 52, -98, 60, -106, 58, -114, 66, -108, 76, -116, 92, -122, 106, -112, 124, -108, 136, -100, 140, -84, 138, -70, 136, -56, 130, -56, 130, -74, 116, -80, 98, -78, 92, -72, 90, -56, 84, -56, 82, -74, 70, -78, 62, -78, 54, -86 };
                        int nb = b.Length / 2 - 1; double g = 150 * K((phase - 0.78) / 0.2), w = phase > 0.78 ? 4 * Math.Abs(Math.Sin(14 * f)) : 0;
                        for (int i = 0; i < nb && i < nb * (phase - 0.08) / 0.56; i++) if (b[2 * i + 2] + g < 159) T(0x5D2E17, 4.4, b[2 * i] + g, b[2 * i + 1] - w, b[2 * i + 2] + g, b[2 * i + 3] - w);
                        if (phase > 0.66 && 60 + g < 158) D(phase > 0.74 ? 0xFFFFFF : 0x5D2E17, 1, 60 + g, -96 - w, 2.4, 2.4);
                        break;
                    }

                // --- jeux vidéo, ordinateur
                case "blocpieces":
                    {
                        double h = 0;
                        for (int i = 0; i < 3; i++)
                        {
                            double u = (phase - new[] { 0.135, 0.385, 0.635 }[i]) / 0.15;
                            if (u > 0 && u < 0.5) h = 9 * Math.Sin(2 * Math.PI * u);
                            if (u > 0 && u < 1) for (int j = 0; j <= 5 * (i / 2); j++) D(0xFFCA28, 1, 7 * (j - 2.5 * (i / 2)) * (1 + 2 * u), -196 - 62 * Math.Sin(Math.PI * u) + 8 * (j % 2), Math.Max(1.4, 6 * Math.Abs(Math.Cos(9 * u + j))), 6.5);
                        }
                        R(phase < 0.64 ? 0xFFB300 : 0x8D6E63, -15, -196 - h, 30, 30); foreach (double x in new[] { -11.0, 11 }) foreach (double y in new[] { -192.0, -170 }) D(0x5D4037, 1, x, y - h, 1.8, 1.8);
                        if (phase < 0.64) P(0xFFF8E1, 0, -190 - h, 3, -183.5 - h, 9, -183 - h, 4.6, -178.6 - h, 6, -172 - h, 0, -175.6 - h, -6, -172 - h, -4.6, -178.6 - h, -9, -183 - h, -3, -183.5 - h);
                        break;
                    }
                case "niveau":
                    {
                        double k = phase < 0.5 ? new[] { 0.2, 0.45, 0.7, 1, 1 }[Math.Min(4, (int)(phase / 0.125))] : 0.06, x = tete.X, y = -164;
                        R(0x263238, x - 46, y, 92, 11); if (k > 0) R(0x7CB342, x - 44, y + 2, 88 * k, 7); D(0x1E88E5, 1, x - 50, y + 5, 12, 12); Anneau(0xFFFFFF, 2, x - 50, y + 5, 12);
                        T(0xFFFFFF, 2.6, x - 50, y, x - 50, y + 10); if (phase > 0.5) { T(0xFFFFFF, 2.6, x - 55, y + 5, x - 45, y + 5); }
                        if (phase > 0.5)
                        {
                            double u = (phase - 0.5) / 0.3; if (u < 1) for (int i = 0; i < 3; i++) Anneau(0xFFEE58, 3 * (1 - u) + 0.6, o.Hanche.X, o.Hanche.Y - 20, 30 + 90 * u + 14 * i);
                            for (int i = 0; i < 10; i++) { double w = (3 * phase + i / 10.0) % 1; T(0xFFF176, 2.4, o.Hanche.X - 45 + 10 * i, -10 - 130 * w, o.Hanche.X - 45 + 10 * i, -24 - 130 * w); }
                            P(0xFFB300, x + 64, y - 12, x + 78, y + 4, x + 69, y + 4, x + 69, y + 18, x + 59, y + 18, x + 59, y + 4, x + 50, y + 4);
                        }
                        break;
                    }
                case "bossgagne": case "bossperdu":
                    {
                        bool gagne = objet == "bossgagne"; double fin = 0.56, k = gagne ? 1 - Math.Min(1, phase / fin) : 1 - 0.8 * Math.Min(1, phase / fin);
                        R(0x5D4037, 82, -36, 64, 36); R(0x1B1B22, 76, -104, 74, 60); T(0x37474F, 6, 113, -44, 113, -36); R(phase < fin ? 0x283593 : gagne ? 0x43A047 : 0xB71C1C, 81, -99, 64, 50);
                        if (phase < fin)
                        {
                            double w = 5 * Math.Sin(9 * f); D(0xE53935, 1, 124, -74 + 0.6 * w, 13, 13); P(0xE53935, 114, -84 + 0.6 * w, 116, -94 + 0.6 * w, 121, -86 + 0.6 * w); P(0xE53935, 134, -84 + 0.6 * w, 132, -94 + 0.6 * w, 127, -86 + 0.6 * w); D(0xFFEE58, 1, 119, -76 + 0.6 * w, 2.6, 2.6); D(0xFFEE58, 1, 128, -76 + 0.6 * w, 2.6, 2.6);
                            D(0x81D4FA, 1, 93 + w, -62, 4, 4); T(0x81D4FA, 3, 93 + w, -58, 93 + w, -52); D(0xFFEE58, 1, 96 + (40 * phase * 10) % 24, -64, 2, 2); T(0x263238, 4, 86, -95, 140, -95); if (k > 0.03) T(0xE53935, 4, 86, -95, 86 + 54 * k, -95);
                        }
                        else if (gagne) { P(0xFFEE58, 113, -94, 118, -80, 133, -79, 121, -70, 125, -56, 113, -64, 101, -56, 105, -70, 93, -79, 108, -80); }
                        else { T(0xFFFFFF, 6, 99, -90, 127, -58); T(0xFFFFFF, 6, 127, -90, 99, -58); }
                        Point g = gagne || phase < fin + 0.04 ? m : new Point(m.X + 10 + 26 * Math.Min(1, (phase - fin - 0.04) / 0.07), Math.Min(-5, m.Y + (phase - fin - 0.04) / 0.07 * 40));
                        D(0x455A64, 1, g.X, g.Y, 12, 6); D(0x455A64, 1, g.X - 10, g.Y + 4, 5, 6); D(0x455A64, 1, g.X + 10, g.Y + 4, 5, 6); D(0xE53935, 1, g.X + 6, g.Y - 1, 2, 2); D(0x66BB6A, 1, g.X - 6, g.Y - 1, 2, 2);
                        break;
                    }
                case "batterieplate":
                    {
                        double x = tete.X + 4, y = tete.Y - 42; int nb = phase < 0.1 ? 3 : phase < 0.2 ? 2 : phase < 0.32 ? 1 : phase < 0.6 ? 0 : Math.Min(4, 1 + (int)((phase - 0.6) / 0.05));
                        if (nb > 0 || (int)(phase * 60) % 2 == 0)
                        {
                            R(0x263238, x - 21, y - 9, 40, 18); R(0x263238, x + 19, y - 4, 4, 8);
                            for (int i = 0; i < nb; i++) R(nb == 1 ? 0xE53935 : nb == 2 ? 0xFFB300 : 0x66BB6A, x - 18 + 9 * i, y - 6, 7, 12); if (nb == 0) T(0xE53935, 3, x - 12, y + 5, x + 10, y - 5);
                        }
                        double u = K((phase - 0.48) / 0.08);
                        if (u > 0 && phase < 0.86)
                        {
                            Point b = new Point(-170 + (o.Hanche.X - 12 + 170) * u, o.Hanche.Y - 6); for (int i = 0; i < 8; i++) T(0x607D8B, 3, -172 + (b.X + 172) * i / 8, b.Y + 22 * Math.Sin(Math.PI * i / 8), -172 + (b.X + 172) * (i + 1) / 8, b.Y + 22 * Math.Sin(Math.PI * (i + 1) / 8));
                            R(0x37474F, b.X - 8, b.Y - 5, 11, 10); T(0xFFB300, 2, b.X + 3, b.Y - 2.5, b.X + 9, b.Y - 2.5); T(0xFFB300, 2, b.X + 3, b.Y + 2.5, b.X + 9, b.Y + 2.5);
                            if (u >= 1) for (int i = 0; i < 4; i++) { double a = 30 * phase + i * 1.6; T(0xFFEE58, 2.4, b.X + 8 + 8 * Math.Cos(a), b.Y + 8 * Math.Sin(a), b.X + 8 + 17 * Math.Cos(a + 0.3), b.Y + 17 * Math.Sin(a + 0.3)); }
                        }
                        break;
                    }
                case "chargement":
                    {
                        // le bloc avance devant ses mains : de x = -22 (à 14 % de l'animation) à x = 120 (à 62 %) ; à 85 %, un coup de pied le casse
                        double u = Math.Max(0, Math.Min(1, (phase - 0.14) / 0.48)), b = -22 + 142 * u; bool fini = phase > 0.85; int c = fini ? 100 : 24 + (int)(75 * u);
                        R(0x37474F, -68, -13, 214, 13); R(fini ? 0x43A047 : 0x1E88E5, -66, -11, fini ? 210 : b + 66, 9);
                        for (int i = 0; i < 3 && !fini; i++) { double k = (2 * phase + i / 3.0) % 1, x = -66 + (b + 66) * k; if (x < b - 10) T(0xBBDEFB, 2.6, x, -3, x + 8, -10); }
                        if (!fini) R(0x90CAF9, b, -62, 22, 49);
                        else { double k = K((phase - 0.85) / 0.13); if (k < 1) for (int i = 0; i < 5; i++) { double a = 0.5 + 0.55 * i, x = 131 + 64 * k * Math.Cos(a), y = -38 - 70 * k * Math.Sin(a) + 80 * k * k; R(0x90CAF9, x - 5, y - 5, 10, 10); } }
                        var ft = Ecrit(c + " %", 15 * s, fini ? 0x43A047 : 0xECEFF1); Point p = e(new Point(b + 11, -80)); dc.DrawText(ft, new Point(p.X - ft.Width / 2, p.Y - ft.Height / 2));
                        break;
                    }
                case "gommegeante":
                    {
                        for (int i = 0; i < 13; i++) if (phase < 0.14 + 0.052 * i) { double x = 46 + 5.2 * i, y = -84 + 22 * Math.Sin(i * 2.3); T(0xE53935, 4, x, y, x + 5.2, -84 + 22 * Math.Sin((i + 1) * 2.3)); T(0x1E88E5, 3, x, y + 12 * Math.Cos(i * 1.7), x + 5.2, y - 12 * Math.Cos(i * 1.9)); }
                        Vector h = new Vector(0.3, -0.95), l = new Vector(0.95, 0.3); Point c = o.M1 + l * 5; Forme(dc, Teinte(0xF48FB1), bord, e(c - h * 15 - l * 8), e(c - h * 15 + l * 8), e(c + h * 2 + l * 8), e(c + h * 2 - l * 8)); Forme(dc, Teinte(0x42A5F5), bord, e(c + h * 2 - l * 8), e(c + h * 2 + l * 8), e(c + h * 15 + l * 8), e(c + h * 15 - l * 8));
                        if (phase < 0.84) for (int i = 0; i < 6; i++) { double k = (7 * phase + i / 6.0) % 1; D(0xF48FB1, 1 - 0.5 * k, c.X - 8 + 3 * i, c.Y + 16 + (-20 - c.Y) * k * k, 2.4, 1.8); }
                        break;
                    }
                case "portedessinee":
                    {
                        double[] b = { 58, 0, 58, -112, 106, -112, 106, 0 }; double l = 272 * Math.Min(1, Math.Max(0, (phase - 0.06) / 0.3)), v = K((phase - 0.44) / 0.07) * (1 - K((phase - 0.7) / 0.025)), dx = phase > 0.72 && phase < 0.8 ? 2 * Math.Sin(90 * f) : 0;
                        if (v > 0)
                        {
                            R(0x14141C, 58, -112, 48, 112); if (phase > 0.52) { double cl = (phase * 20) % 1 < 0.12 ? 0.6 : 4.4; foreach (double x in new[] { 74.0, 90 }) { D(0xFFEE58, 1, x, -80, 5, cl); D(0x14141C, 1, x - 1.4, -80, 1.8, cl * 0.6); } if (phase > 0.6) for (int i = 0; i < 4; i++) P(0xFFFFFF, 69 + 7 * i, -62, 76 + 7 * i, -62, 72.5 + 7 * i, -54); }
                            P(0xECEFF1, 106, -112, 106 + 40 * v, -120, 106 + 40 * v, 5, 106, 0);
                        }
                        for (int i = 0; i < 3 && l > 0; i++) { double g = i == 1 ? 48 : 112, k = Math.Min(1, l / g); T(0xFFFFFF, 4.4, b[2 * i] + dx, b[2 * i + 1], b[2 * i] + dx + (b[2 * i + 2] - b[2 * i]) * k, b[2 * i + 1] + (b[2 * i + 3] - b[2 * i + 1]) * k); T(0x90A4AE, 1.6, b[2 * i] + dx, b[2 * i + 1], b[2 * i] + dx + (b[2 * i + 2] - b[2 * i]) * k, b[2 * i + 1] + (b[2 * i + 3] - b[2 * i + 1]) * k); l -= g; }
                        if (phase > 0.4 && v < 0.1) { D(0xFFFFFF, 1, 66 + dx, -54, 3.6, 3.6); D(0x90A4AE, 1, 66 + dx, -54, 2, 2); }
                        if (phase < 0.42) V(0xFFFFFF, 4, o.M1, o.M1 + av * 8);
                        break;
                    }
                case "iconecorbeille":
                    {
                        double u = (phase - 0.44) / 0.2, w = phase > 0.64 && phase < 0.74 ? 3 * Math.Sin(60 * f) * (0.74 - phase) * 10 : 0; Point p = u < 0 ? o.M1 + av * 7 : new Point(52 + 68 * Math.Min(1, u), -118 + 78 * Math.Min(1, u) * Math.Min(1, u) - 130 * Math.Min(1, u) * (1 - Math.Min(1, u)));
                        if (u < 1) { double a = Math.Max(0, u) * 6, c = Math.Cos(a), g = Math.Sin(a); Func<double, double, double> X = (x, y) => p.X + x * c - y * g, Y = (x, y) => p.Y + x * g + y * c; P(0xFFB300, X(-15, -11), Y(-15, -11), X(-4, -11), Y(-4, -11), X(-1, -7), Y(-1, -7), X(15, -7), Y(15, -7), X(15, 11), Y(15, 11), X(-15, 11), Y(-15, 11)); P(0xFFCA28, X(-15, -3), Y(-15, -3), X(15, -3), Y(15, -3), X(15, 11), Y(15, 11), X(-15, 11), Y(-15, 11)); }
                        P(0xB0BEC5, 104 + w, -44, 138 + w, -44, 133, 0, 109, 0); foreach (double x in new[] { 113.0, 121, 129 }) T(0x78909C, 2, x + w, -38, x, -6); T(0x78909C, 5, 101 + w, -45, 141 + w, -45);
                        if (phase > 0.66) { double k = K((phase - 0.66) / 0.06); T(0x66BB6A, 6, 110, -76, 118, -66); T(0x66BB6A, 6, 118, -66, 118 + 18 * k, -66 - 24 * k); }
                        break;
                    }

                // --- dehors
                case "tornade":
                    for (int i = 0; i < 12; i++)
                    {
                        double y = -5 - 23 * i, x = 10 * Math.Sin(2 * f + i * 0.55), l = 16 + 8.5 * i; D(0x90A4AE, 0.28, x, y, l, 11); double a = 4 * f + i; T(0xECEFF1, 2.2, x + l * Math.Cos(a), y + 4 * Math.Sin(a), x + l * Math.Cos(a + 0.7), y + 4 * Math.Sin(a + 0.7));
                        if (i % 3 == 1) R(new[] { 0x8D6E63, 0x66BB6A, 0xFFB300, 0x42A5F5 }[i / 3], x + l * Math.Cos(a + 2) - 4, y - 4, 8, 7);
                    }
                    break;
                case "arcenciel":
                    for (int j = 0; j < 6; j++)
                        for (int i = -8; i < 8; i++) { double x = 20 * i, w = 20 * (i + 1), y = Math.Max(o.P1.Y, o.P2.Y) + 5 + 6 * j; T(new[] { 0xE53935, 0xFB8C00, 0xFFEE58, 0x43A047, 0x1E88E5, 0x8E24AA }[j], 6.6, x, y + x * x / 330, w, y + w * w / 330); }
                    for (int i = 0; i < 6; i++) { double k = (phase + i / 6.0) % 1; D(0xFFFFFF, 1 - k, -20 - 130 * k, Math.Max(o.P1.Y, o.P2.Y) - 4 - 18 * k * (i % 3) + 20 * k, 3.4 * (1 - k) + 1, 3.4 * (1 - k) + 1); }
                    break;
                case "etoilefilante":
                    {
                        double x = o.Hanche.X + 3, y = o.Hanche.Y + 15; P(0xFFF59D, x, y - 15, -166, y + 34, x, y + 15); P(0xFFB300, x, y - 8, -130, y + 22, x, y + 9); var xy = new double[20];
                        for (int i = 0; i < 10; i++) { double a = Math.PI * i / 5 - Math.PI / 2 + 0.25, l = i % 2 == 0 ? 27 : 12; xy[2 * i] = x + l * Math.Cos(a); xy[2 * i + 1] = y + l * Math.Sin(a); }
                        P(0xFFEB3B, xy); D(0x1B1B22, 1, x + 4, y - 3, 1.8, 2.6); D(0x1B1B22, 1, x + 11, y - 1, 1.8, 2.6);
                        for (int i = 0; i < 8; i++) { double k = (2 * phase + i / 8.0) % 1; D(0xFFF176, 1 - k, x - 24 - 130 * k, y + 10 + 24 * k + 16 * Math.Sin(i * 2.4), 3, 3); }
                        break;
                    }
                case "pommier":
                    {
                        double w = phase > 0.08 && phase < 0.42 ? 3 * Math.Sin(34 * f) : phase > 0.7 && phase < 0.82 ? 3 * Math.Sin(50 * f) : 0;
                        P(0x795548, 84, 0, 88, -92, 106, -92, 112, 0); D(0x388E3C, 1, 62 + w, -142, 30, 26); D(0x388E3C, 1, 132 + w, -142, 30, 26); D(0x43A047, 1, 97 + w, -158, 46, 34); D(0x43A047, 1, 97 + w, -128, 44, 22);
                        for (int i = 0; i < 7; i++)
                        {
                            double x = new[] { 46.0, 70, 92, 118, 140, 84, 108 }[i] + w, y = new[] { -132.0, -154, -124, -150, -134, -172, -138 }[i], d = i == 0 ? 0.46 : 0.8 + 0.012 * i, u = (phase - d) / 0.1;
                            if (u <= 0) D(0xE53935, 1, x, y, 6, 6);
                            else if (i == 0) { double v = Math.Min(1, (phase - 0.46) / 0.045), z = Math.Max(0, Math.Min(1, (phase - 0.505) / 0.1)); D(0xE53935, 1, 46 - 4 * v - 34 * z, (-132 + 22 * v * v) * (1 - z) - 6 * z - 60 * z * (1 - z), 6, 6); }
                            else D(0xE53935, 1, x - 60 * Math.Min(1, u) * (i % 2), Math.Min(-6 - 5 * (i % 3), y + 170 * u * u), 6, 6);
                        }
                        break;
                    }
                case "vieuxlivre":
                    {
                        double u = (phase - 0.62) / 0.16, x = u < 0 ? m.X + 4 : m.X + 4 + 130 * Math.Min(1, u), y = u < 0 ? m.Y - 8 : Math.Min(-6, m.Y - 8 - 60 * u + 150 * u * u);
                        R(0x6D4C41, x - 14, y - 18, 28, 24); R(0xFFB300, x - 8, y - 12, 16, 4); T(0x3E2723, 2, x - 10, y - 18, x - 10, y + 6); if (phase < 0.3) D(0xBCAAA4, 0.9, x, y - 19, 15, 3.4);
                        double v = (phase - 0.27) / 0.36;
                        if (v > 0 && v < 1) for (int i = 0; i < 14; i++) { double a = i * 0.9, d = 10 + 34 * Math.Min(1, 2 * v); Point c = v < 0.5 ? new Point(x + 14 + 22 * v, y - 24) : new Point(x + 25 + (tete.X + 14 - x - 25) * (2 * v - 1), y - 24 + (tete.Y - y + 24) * (2 * v - 1)); D(0xBCAAA4, 0.55 * (1 - 0.6 * v), c.X + 0.6 * d * Math.Cos(a) * (i % 3 + 1) / 3, c.Y + 0.5 * d * Math.Sin(a) * (i % 4 + 1) / 4, 7, 6); }
                        if (u > 0 && u < 0.7) for (int i = 0; i < 9; i++) D(0xB3E5FC, 1 - u, tete.X + 18 + (20 + 9 * i) * u * 2, tete.Y + 4 + (i - 4) * 8 * u, 2.4, 2);
                        break;
                    }
                case "liane":
                    for (int k = -1; k <= 1; k++)
                    {
                        double x = 242 * (0.5 - phase + k); if (x < -240 || x > 240) continue;
                        Point a = new Point(x, -330), b = k == 0 ? o.M1 : new Point(x + 5 * Math.Sin(f), -150); V(0x558B2F, 4, a, b); for (int i = 1; i < 6; i++) { double u = i / 6.0; D(0x7CB342, 1, a.X + (b.X - a.X) * u + (i % 2 == 0 ? 6 : -6), a.Y + (b.Y - a.Y) * u, 6, 3); }
                        if (k == 0) V(0x558B2F, 4, b, b + (b - a) * 0.12);
                    }
                    break;
                case "geyser":
                    {
                        double h = Math.Max(o.P1.Y, o.P2.Y); P(0x8D6E63, -44, 0, -20, -12, 20, -12, 44, 0); P(0x29B6F6, -13, -9, -20, h + 6, 20, h + 6, 13, -9); P(0xB3E5FC, -4, -9, -7, h + 6, 6, h + 6, 3, -9);
                        for (int i = 0; i < 10; i++) { double k = (3 * phase + i / 10.0) % 1, c = i % 2 == 0 ? 1 : -1; D(0xB3E5FC, 0.95 * (1 - 0.6 * k), c * (14 + 52 * k), h + 2 - 34 * k + (30 - h) * 0.9 * k * k, 6 - 2 * k, 6 - 2 * k); }
                        D(0xFFFFFF, 0.9, 0, h + 4, 28 + 3 * Math.Sin(3 * f), 7);
                        break;
                    }
                case "loupe":
                    {
                        for (int i = 0; i < 6; i++) { double x = -130 + (56 * i - 56 * phase + 336) % 336; if (x < 140) { D(0x8D6E63, 0.9, x, -1 - 2 * (i % 2), 7, 2.2); D(0x8D6E63, 0.9, x + 10, -1 - 2 * (i % 2), 3, 1.8); } }
                        Point c = o.M1 + av * 20; V(0x5D4037, 4.5, o.M1 - av * 3, o.M1 + av * 10); D(0xB3E5FC, 0.45, c.X, c.Y, 11, 11); Anneau(0xFFB300, 3, c.X, c.Y, 11); D(0xFFFFFF, 0.9, c.X - 4, c.Y - 4, 2.4, 2.4);
                        break;
                    }

                // --- combat
                case "lameetbouclier":
                    V(0xCFD8DC, 5.5, o.M1 + av * 6, o.M1 + av * 48); V(0x5D4037, 4.5, o.M1 - av * 5, o.M1 + av * 6); V(0xFFB300, 4, o.M1 + av * 7 - n * 8, o.M1 + av * 7 + n * 8);
                    D(0x8D6E63, 1, o.M2.X + 3, o.M2.Y, 12, 24); D(0xE53935, 1, o.M2.X + 4, o.M2.Y, 9.4, 20); D(0xFFB300, 1, o.M2.X + 5, o.M2.Y, 4, 7);
                    break;
                case "faux":
                    {
                        Vector g = o.M1 - o.M2; if (g.Length > 0.1) g.Normalize(); else g = av; Vector l = new Vector(-g.Y, g.X); Point b = o.M1 + g * 40;
                        V(0x5D4037, 4.4, o.M2 - g * 26, b); Forme(dc, Teinte(0xCFD8DC), bord, e(b + g * 4), e(b + l * 15 + g * 3), e(b + l * 31 - g * 4), e(b + l * 43 - g * 18), e(b + l * 27 - g * 11), e(b + l * 13 - g * 6), e(b - g * 6)); V(0x37474F, 6, b - g * 7, b + g * 5);
                        break;
                    }
                case "sarbacane":
                    {
                        Point b = tete + avant * (r - 1) - haut * 4; Vector d = o.M1 - b; if (d.Length > 0.1) d.Normalize(); Point fin = b + d * 58;
                        foreach (double k in new[] { 22.0, 15, 8 }) D(k == 15 ? 0xFFFFFF : 0xE53935, 1, 140, -92, 0.36 * k, k); T(0x8D6E63, 4, 140, -70, 140, 0); V(0xA1662F, 5.5, b, fin); V(0x5D4037, 6.5, fin - d * 6, fin);
                        double u = (phase - 0.52) / 0.07; if (u > 0) { Point p = new Point(fin.X + (136 - fin.X) * Math.Min(1, u), (u < 1 ? fin.Y : -92) + (u < 1 ? (-92 - fin.Y) * u : 0)); T(0x37474F, 2.4, p.X - 12, p.Y, p.X, p.Y); P(0x43A047, p.X - 18, p.Y - 4, p.X - 10, p.Y, p.X - 18, p.Y + 4); }
                        break;
                    }
                case "catapulte":
                    {
                        double v = K((phase - 0.6) / 0.035), a = (200 - 122 * v) * Math.PI / 180; Point c = new Point(108, -26), b = new Point(c.X + 58 * Math.Cos(a), c.Y - 58 * Math.Sin(a));
                        T(0x6D4C41, 5, 92, -8, 108, -46); T(0x6D4C41, 5, 124, -8, 108, -46); V(0xA1662F, 5.5, c, b); D(0x5D4037, 1, b.X, b.Y, 9, 4.4); R(0x8D6E63, 66, -14, 80, 8); D(0x5D4037, 1, 80, -7, 7, 7); D(0x5D4037, 1, 132, -7, 7, 7);
                        if (phase < 0.56) T(0xE6C08A, 2.4, b.X, b.Y + 2, 72, -12);
                        double u = (phase - 0.625) / 0.12; Point p = phase < 0.34 ? m + new Vector(0, -7) : u < 0 ? b + new Vector(0, -9) : new Point(b.X + 200 * u, b.Y - 120 * u + 60 * u * u); if (u < 1) D(0x78909C, 1, p.X, p.Y, 11, 11);
                        break;
                    }
                case "pileplanches":
                    {
                        double u = Math.Max(0, (phase - 0.56) / 0.1);
                        foreach (double x in new[] { 38.0, 92 }) { R(0x90A4AE, x, -30, 12, 30); T(0x78909C, 1.6, x, -15, x + 12, -15); }
                        for (int i = 0; i < 6; i++)
                        {
                            double y = -34 - 6.4 * i, w = Math.Min(1, Math.Max(0, u - 0.06 * (5 - i))), g = y + (-6 - 5 * (i / 2) - y) * w * w;
                            if (w <= 0) T(i % 2 == 0 ? 0xD7A86E : 0xC49A6C, 6, 36, y, 106, y); else { T(0xD7A86E, 6, 40 - 14 * w * (i % 3), g - 4 * (1 - w), 68 - 6 * w, g + 8 * (w < 1 ? w : 0.3)); T(0xC49A6C, 6, 74 + 6 * w, g + 8 * (w < 1 ? w : 0.3), 102 + 14 * w * (i % 3), g - 4 * (1 - w)); }
                        }
                        if (u > 0 && u < 2) for (int i = 0; i < 8; i++) D(0xE6C08A, 1 - u / 2, 71 + 34 * u * Math.Cos(i * 0.8), -50 - 34 * u * Math.Sin(i * 0.8), 3, 2.4);
                        break;
                    }
                case "lamepaumes":
                    {
                        double u = K((phase - 0.2) / 0.1), v = K((phase - 0.66) / 0.1), w = phase > 0.3 && phase < 0.62 ? 1.4 * Math.Sin(60 * f) : 0; Vector d = new Vector(0.82, -0.57); Point b = new Point(m.X + 190 * (1 - u) + w, m.Y - 130 * (1 - u));
                        if (v > 0) { double a = -0.6 - 9 * v; b = new Point(m.X + 4 + 150 * v, m.Y - 70 * v + 60 * v * v); d = new Vector(Math.Cos(a), Math.Sin(a)); }
                        if (v < 0.98) { V(0xECEFF1, 6, b - d * 14, b + d * 40); V(0x3E2723, 5, b + d * 42, b + d * 58); V(0xFFB300, 4.5, b + d * 41 - new Vector(-d.Y, d.X) * 8, b + d * 41 + new Vector(-d.Y, d.X) * 8); }
                        if (phase > 0.29 && phase < 0.36) for (int i = 0; i < 7; i++) T(0xFFEE58, 2.6, m.X + 10 * Math.Cos(i * 0.9), m.Y + 10 * Math.Sin(i * 0.9), m.X + 24 * Math.Cos(i * 0.9), m.Y + 24 * Math.Sin(i * 0.9));
                        break;
                    }
                case "gonggeant":
                    {
                        double u = Math.Max(0, (phase - 0.3) / 0.6), w = phase > 0.3 ? 5 * Math.Sin(70 * f) * Math.Max(0, 1 - u) : 0;
                        T(0x8D3B2B, 6, 62, 0, 62, -128); T(0x8D3B2B, 6, 136, 0, 136, -128); T(0x8D3B2B, 7, 52, -128, 146, -128); T(0xE6C08A, 2, 86, -126, 88 + w, -100); T(0xE6C08A, 2, 112, -126, 110 + w, -100);
                        D(0xFFA000, 1, 99 + w, -72, 33, 33); D(0xFFCA28, 1, 99 + w, -72, 25, 25); D(0xFFA000, 1, 99 + w, -72, 9, 9);
                        if (phase < 0.4) { Point b = o.M1 + av * 26; V(0x5D4037, 4, o.M1 - av * 4, b); D(0xECEFF1, 1, b.X, b.Y, 8, 8); }
                        if (u > 0 && u < 1) for (int i = 0; i < 4; i++) { double k = (4 * u + i / 4.0) % 1; Anneau(0xFFE082, Math.Max(0.6, 3.4 * (1 - k) * (1 - u)), 99, -72, 36 + 90 * k); }
                        break;
                    }
                case "mannequinbois":
                    {
                        double w = 2 * Math.Max(0, Math.Cos(2 * f)); T(0x8D6E63, 20, 64 + w, -106, 64, -6); T(0x5D4037, 4, 44, -1, 84, -1); foreach (double y in new[] { -92.0, -78 }) T(0xC49A6C, 6, 64 + w, y, 38 + w, y + (y < -80 ? -6 : 4)); T(0xC49A6C, 6, 64 + w, -56, 40 + w, -54); T(0xC49A6C, 6, 64, -36, 44, -28); T(0xC49A6C, 6, 44, -28, 42, -8);
                        T(0x5D4037, 2, 55 + w, -66, 73 + w, -66); T(0x5D4037, 2, 55, -46, 73, -46);
                        break;
                    }

                // --- cirque, gymnastique, danse
                case "trapeze":
                    { Vector g = new Point(0, -330) - o.M1; if (g.Length > 1) g.Normalize(); Vector l = new Vector(-g.Y, g.X) * 13; Point h = new Point(0, -330); V(0xECEFF1, 2.2, o.M1 - l, h - l); V(0xECEFF1, 2.2, o.M1 + l, h + l); V(0x8D6E63, 5.5, o.M1 - l * 1.25, o.M1 + l * 1.25); break; }
                case "barrefixe":
                    T(0x78909C, 6, -34, -1, 34, -1); T(0xB0BEC5, 5, 0, 0, 0, -150); T(0x90A4AE, 2, -30, 0, 0, -70); T(0x90A4AE, 2, 30, 0, 0, -70); D(0xECEFF1, 1, 0, -150, 5, 5); D(0x546E7A, 1, 0, -150, 2.4, 2.4);
                    break;
                case "chaisespile":
                    for (int i = 0; i < 3; i++)
                    {
                        double x = 2.6 * i * Math.Sin(f), y = -34 * i, c = i == 1 ? -1 : 1; int t = new[] { 0xE53935, 0x1E88E5, 0xFFB300 }[i];
                        T(t, 5, x - 17, y - 33, x + 17, y - 33); T(t, 4, x - 15, y - 33, x - 18, y - 1); T(t, 4, x + 15, y - 33, x + 18, y - 1); T(t, 4, x - 17 * c, y - 33, x - 21 * c, y - 66); T(t, 4, x - 19 * c, y - 52, x - 19 * c - 1, y - 60);
                    }
                    break;
                case "filombrelle":
                    {
                        double y = Math.Max(o.P1.Y, o.P2.Y); T(0xE6C08A, 3, -170, y - 12, 0, y + 1); T(0xE6C08A, 3, 0, y + 1, 170, y - 12); Point h = o.M1 + new Vector(0, -38); V(0x5D4037, 2.6, o.M1 + new Vector(0, 5), h);
                        for (int i = 0; i < 6; i++) { double a = Math.PI * i / 6, b = Math.PI * (i + 1) / 6; P(i % 2 == 0 ? 0xF06292 : 0xFFFFFF, h.X, h.Y - 17, h.X - 30 * Math.Cos(a), h.Y - 17 * Math.Sin(a) + 2, h.X - 30 * Math.Cos(b), h.Y - 17 * Math.Sin(b) + 2, h.X - 5 * Math.Cos(b), h.Y + 1, h.X - 5 * Math.Cos(a), h.Y + 1); }
                        break;
                    }
                case "cannechapeau":
                    {
                        Vector d = new Vector(Math.Sin(f), -Math.Cos(f)); V(0x1B1B22, 4, o.M1 - d * 24, o.M1 + d * 24); V(0xFFFFFF, 4.4, o.M1 + d * 19, o.M1 + d * 25); V(0xFFFFFF, 4.4, o.M1 - d * 19, o.M1 - d * 25);
                        Forme(dc, Teinte(0x263238), bord, q(-0.85, 0.72), q(0.95, 0.72), q(0.85, 2.1), q(-0.75, 2.1)); Forme(dc, Teinte(0xE53935), null, q(-0.83, 0.78), q(0.93, 0.78), q(0.91, 1.08), q(-0.8, 1.08)); dc.DrawLine(Dessin.Plume(Teinte(0x263238), Math.Max(2, 4 * s)), q(-1.5, 0.7), q(1.6, 0.7));
                        break;
                    }
                case "reverbere":
                    for (int i = 0; i < 22; i++) { double k = (3 * phase + i * 0.31) % 1; T(0x81D4FA, 1.8, -160 + 15 * i, -250 + 248 * k, -163 + 15 * i, -238 + 248 * k); }
                    D(0xFFF59D, 0.28, -26, -196, 46, 42); T(0x455A64, 6, -26, 0, -26, -176); T(0x455A64, 10, -26, 0, -26, -12); P(0xFFEE58, -36, -210, -16, -210, -19, -180, -33, -180); P(0x37474F, -40, -210, -12, -210, -26, -224); for (int i = 0; i < 4; i++) D(0x4FC3F7, 0.6, -110 + 72 * i, 0, 18 + 3 * Math.Sin(3 * f + i), 2);
                    break;
                case "foulards":
                    foreach (Point p in new[] { o.M1, o.M2 })
                    {
                        int t = p == o.M1 ? 0xEC407A : 0x7E57C2; double c = p.X >= o.Cou.X ? -1 : 1; Point a = p;
                        for (int i = 1; i <= 10; i++) { Point b = new Point(p.X + c * 5.5 * i, p.Y + 3.4 * i + (2 + 0.9 * i) * Math.Sin(2 * f - 0.6 * i)); V(t, 7.5 - 0.4 * i, a, b); a = b; }
                    }
                    break;
                case "balaivalse":
                    {
                        Vector d = new Vector(0.16 * Math.Sin(f), -1); Point a = m - d * 46, b = m + d * 26; V(0xA1662F, 4.4, a, b); P(0xFFCA28, b.X - 6, b.Y, b.X + 6, b.Y, b.X + 12, b.Y - 25, b.X - 12, b.Y - 25); T(0xE53935, 3, b.X - 8, b.Y - 5, b.X + 8, b.Y - 5);
                        P(0xEC407A, b.X, b.Y + 4, b.X - 9, b.Y - 1, b.X - 9, b.Y + 9); P(0xEC407A, b.X, b.Y + 4, b.X + 9, b.Y - 1, b.X + 9, b.Y + 9); D(0x1B1B22, 1, b.X - 5, b.Y - 13, 1.7, 2.2); D(0x1B1B22, 1, b.X + 3, b.Y - 13, 1.7, 2.2);
                        break;
                    }
                case "tambourinmain":
                    {
                        Point c = o.M1 + av * 10; D(0xFFF3E0, 1, c.X, c.Y, 14, 14); Anneau(0xE53935, 4, c.X, c.Y, 14); for (int i = 0; i < 6; i++) { double a = i * Math.PI / 3 + 0.4 * Math.Sin(4 * f); D(0xFFCA28, 1, c.X + 14 * Math.Cos(a), c.Y + 14 * Math.Sin(a), 3.2, 3.2); }
                        break;
                    }
                case "boaplumes":
                    {
                        Point h = o.Cou + dos * 3; Point[] b = { o.M1 + new Vector(0, 26), o.M1, new Point((o.M1.X + h.X) / 2, (o.M1.Y + h.Y) / 2 + 9), h, new Point((o.M2.X + h.X) / 2, (o.M2.Y + h.Y) / 2 + 9), o.M2, o.M2 + new Vector(0, 26) };
                        for (int i = 0; i < 6; i++) for (int j = 0; j < 5; j++) { double u = j / 5.0; D((i + j) % 2 == 0 ? 0xEC407A : 0xF48FB1, 1, b[i].X + (b[i + 1].X - b[i].X) * u + 1.5 * Math.Sin(2 * f + i + j), b[i].Y + (b[i + 1].Y - b[i].Y) * u, 5.4, 5.4); }
                        break;
                    }

                // --- gags du quotidien
                case "briquejouet":
                    R(0xE53935, 36, -7, 20, 7); R(0xE53935, 38, -10, 5, 3); R(0xE53935, 48, -10, 5, 3); if (phase < 0.5) { R(0x1E88E5, 80, -7, 12, 7); R(0x1E88E5, 83, -10, 5, 3); R(0xFFB300, -60, -7, 20, 7); R(0xFFB300, -58, -10, 5, 3); R(0xFFB300, -48, -10, 5, 3); } else { R(0x1E88E5, 80, -7, 12, 7); R(0x1E88E5, 83, -10, 5, 3); R(0xFFB300, -60, -7, 20, 7); R(0xFFB300, -58, -10, 5, 3); R(0xFFB300, -48, -10, 5, 3); }
                    if (phase > 0.3 && phase < 0.42) for (int i = 0; i < 7; i++) { double a = Math.PI * (1 + i / 6.0), k = (phase - 0.3) / 0.12; T(0xFFEE58, 3, 46 + (10 + 14 * k) * Math.Cos(a), -8 + (10 + 14 * k) * Math.Sin(a), 46 + (18 + 20 * k) * Math.Cos(a), -8 + (18 + 20 * k) * Math.Sin(a)); }
                    break;
                case "pulldefait":
                    {
                        Vector l = new Vector(-dos.Y, dos.X); double k = K((phase - 0.16) / 0.6); int nb = 9, reste = (int)Math.Ceiling(nb * (1 - k));
                        for (int i = 0; i < reste; i++) { Point p = o.Cou - dos * (2 + 3.9 * i); V(i % 3 == 1 ? 0xFFFFFF : 0x1E88E5, 4.6, p - l * 9, p + l * 9); }
                        Point a = o.Cou - dos * (2 + 3.9 * Math.Max(0, reste - 1)) + l * 9; if (reste > 0) { for (int i = 0; i < 6; i++) { double u = i / 6.0, w = (i + 1) / 6.0; T(0x1E88E5, 2.2, a.X + (o.M1.X - a.X) * u, a.Y + (o.M1.Y - a.Y) * u + 8 * Math.Sin(Math.PI * u), a.X + (o.M1.X - a.X) * w, a.Y + (o.M1.Y - a.Y) * w + 8 * Math.Sin(Math.PI * w)); } }
                        for (int i = 0; i < 12 * k; i++) D(i % 3 == 1 ? 0xECEFF1 : 0x1E88E5, 1, 58 + 24 * Math.Sin(i * 1.9) * Math.Min(1, k * 1.5), -3 - 2.2 * (i % 5), 9, 2.6);
                        break;
                    }
                case "chaiselongue":
                    {
                        double v = K((phase - 0.14) / 0.08), w = K((phase - 0.56) / 0.04);
                        if (w < 1) { double h = 1 - 0.8 * w; T(0xA1662F, 4.4, -44 * v - 4, -44 * h, 26 * v + 4, -2); T(0xA1662F, 4.4, -30 * v - 2, 0, 36 * v + 6, -32 * h); T(0xFFB300, 7, -42 * v - 4, -42 * h, -6, -15 * h); T(0x29B6F6, 7, -6, -15 * h, 34 * v + 6, -31 * h); }
                        else { double j = phase < 0.78 ? 2 * Math.Sin(40 * f) : 0; T(0xA1662F, 4.4, -52, -10 + j, 30, -20 - j); T(0xA1662F, 4.4, -46, -24 - j, 40, -8 + j); T(0xFFB300, 8, -48, -18 + j, -4, -17); T(0x29B6F6, 8, -4, -17, 36, -13 - j); }
                        break;
                    }
                case "cactuspot":
                    R(0xBF6B3F, -26, -10, 20, 10); D(0x43A047, 1, -16, -22, 9, 15); D(0x43A047, 1, -28, -23, 5, 4); D(0x43A047, 1, -30, -28, 4, 7); for (int i = 0; i < 6; i++) T(0xF1F8E9, 1.4, -22 + 4 * (i % 4), -14 - 4 * i, -25 + 6 * (i % 4), -17 - 4 * i); D(0xEC407A, 1, -16, -38, 4, 3.4);
                    if (phase > 0.36) for (int i = 0; i < 5; i++) { Point p = o.Hanche - dos * 1 + new Vector(dos.Y, -dos.X) * (3 + i % 2); V(0x2E7D32, 1.8, p + dos * (3 * i - 6), p + dos * (3 * i - 5) + new Vector(dos.Y, -dos.X) * 9); }
                    break;
                case "panneaurue":
                    {
                        double w = phase > 0.4 && phase < 0.62 ? 5 * Math.Sin(60 * f) * (0.62 - phase) / 0.22 : 0; T(0x90A4AE, 5, 62, 0, 62 + w, -112); P(0xFFB300, 62 + w, -158, 86 + w, -134, 62 + w, -110, 38 + w, -134); P(0xFFEE58, 62 + w, -151, 79 + w, -134, 62 + w, -117, 45 + w, -134); T(0x263238, 4.4, 62 + w, -145, 62 + w, -131); D(0x263238, 1, 62 + w, -124, 2.6, 2.6);
                        if (phase < 0.41) { R(0x263238, o.M1.X - 2, o.M1.Y - 12, 7, 13); D(0x81D4FA, 0.8, o.M1.X - 1, o.M1.Y - 6, 3, 5); } else if (phase < 0.92) { R(0x263238, 34, -4, 14, 4); for (int i = 0; i < 4; i++) { double a = 5 * f + i * Math.PI / 2; D(0xFFEE58, 1, tete.X + 21 * Math.Cos(a), tete.Y - 13 + 6 * Math.Sin(a), 3.6, 3.6); } }
                        break;
                    }
                case "cabletropcourt":
                    {
                        R(0xECEFF1, -150, -70, 12, 18); Point a = new Point(-138, -61), b = phase < 0.72 ? o.M2 : new Point(-138 + 26 * Math.Abs(Math.Sin(20 * phase)) * Math.Max(0, 1 - 6 * (phase - 0.72)), -16); double l = (b - a).Length, mou = Math.Max(0, 118 - l) * 0.55;
                        for (int i = 0; i < 10; i++) { double u = i / 10.0, w = (i + 1) / 10.0; T(0xFFFFFF, 2.8, a.X + (b.X - a.X) * u, a.Y + (b.Y - a.Y) * u + mou * Math.Sin(Math.PI * u), a.X + (b.X - a.X) * w, a.Y + (b.Y - a.Y) * w + mou * Math.Sin(Math.PI * w)); } T(0xCFD8DC, 5, b.X, b.Y, b.X + 7, b.Y);
                        R(0x263238, 78, -62, 10, 18); R(0xE53935, 81, -50, 4, 3); R(0x8D6E63, 62, -44, 46, 5); T(0x8D6E63, 4, 70, -39, 70, 0); T(0x8D6E63, 4, 100, -39, 100, 0); if ((int)(phase * 24) % 2 == 0) T(0xE53935, 3, 83, -78, 83, -70);
                        break;
                    }
                case "pigeontete":
                    {
                        double u = K((phase - 0.06) / 0.18), v = K((phase - 0.8) / 0.18); Point h = tete + haut * r; double x = h.X + 170 * (1 - u) - 200 * v, y = h.Y - 110 * (1 - u) - 120 * v, w = (u < 1 || v > 0) ? 12 * Math.Sin(14 * f) : 0, c = v > 0 ? -1 : u < 1 ? -1 : 1, t = u >= 1 && v <= 0 ? 2 * Math.Max(0, Math.Sin(7 * f)) : 0;
                        P(0x78909C, x - 8 * c, y - 8, x - 20 * c, y - 6, x - 9 * c, y - 3); D(0x90A4AE, 1, x, y - 8, 11, 7.5); if (w != 0) P(0xB0BEC5, x - 5, y - 11, x + 6, y - 11, x - 2 * c, y - 14 - 1.6 * w); else D(0x78909C, 1, x - 2, y - 8, 6, 4);
                        D(0x607D8B, 1, x + (9 + t) * c, y - 16 + t, 5.6, 5.6); P(0xFFB300, x + (14 + t) * c, y - 17 + t, x + (20 + t) * c, y - 15 + t, x + (14 + t) * c, y - 13 + t); D(0xFF7043, 1, x + (10 + t) * c, y - 17 + t, 1.6, 1.6); if (u >= 1 && v <= 0) { T(0xFF7043, 1.8, x - 3, y - 2, x - 3, y + 2); T(0xFF7043, 1.8, x + 3, y - 2, x + 3, y + 2); }
                        break;
                    }
                case "pinata":
                    {
                        double w = phase < 0.62 ? 7 * Math.Sin(3 * f) : 5 * Math.Sin(5 * f), u = (phase - 0.62) / 0.2; T(0xE6C08A, 2.2, 74, -296, 74 + w, -178);
                        if (phase < 0.62) { for (int i = 0; i < 5; i++) R(gaies[i], 50 + w + 10 * i, -178, 10, 30); R(gaies[0], 54 + w, -148, 7, 16); R(gaies[3], 84 + w, -148, 7, 16); R(gaies[2], 94 + w, -198, 15, 24); P(gaies[1], 96 + w, -198, 100 + w, -210, 104 + w, -198); D(0xFFFFFF, 1, 104 + w, -190, 3, 3); D(0x1B1B22, 1, 105 + w, -190, 1.4, 1.4); }
                        else
                        {
                            R(gaies[0], 62 + w, -180, 10, 16); R(gaies[1], 74 + w, -180, 8, 12);
                            for (int i = 0; i < 18; i++) { double x = 74 + (i - 9) * 9 * Math.Min(1, 1.2 * u), y = Math.Min(-4 - 4 * (i % 3), -165 - 60 * u * (1 + i % 3) * 0.5 + 190 * u * u); D(gaies[i % 5], 1, x, y, 4.6, 3.4); T(gaies[i % 5], 2.4, x - 7, y, x + 7, y); }
                        }
                        if (phase < 0.72) { dc.DrawLine(Dessin.Plume(Teinte(0xFFFFFF), Math.Max(2.4, 6 * s)), q(-0.9, 0.2), q(0.95, 0.2)); dc.DrawLine(Dessin.Plume(Teinte(0xFFFFFF), Math.Max(1.4, 3 * s)), q(-0.9, 0.2), q(-1.6, -0.2)); }
                        V(0xA1662F, 5, o.M1 - av * 5, o.M1 + av * 44);
                        break;
                    }
                case "boitesciee":
                    {
                        double v = 24 * K((phase - 0.64) / 0.08) * (1 - K((phase - 0.86) / 0.06)), w = phase < 0.6 ? 0.5 * Math.Sin(10 * f) : 0;
                        foreach (double x in new[] { 30.0, 72, 96 + v, 138 + v }) T(0x8D6E63, 4, x, -34, x, 0);
                        Forme(dc, couleur, null, e(new Point(26, -52)), e(new Point(10, -56)), e(new Point(10, -50)), e(new Point(26, -46))); Forme(dc, couleur, null, e(new Point(10, -62)), e(new Point(15, -62)), e(new Point(15, -46)), e(new Point(10, -46)));
                        dc.DrawEllipse(Pinceau(0xFFFFFF), new Pen(new SolidColorBrush(couleur), Math.Max(2, epaisseur)), e(new Point(154 + v, -52 + w)), 11 * s, 11 * s); D(0x1B1B22, 1, 151 + v, -55 + w, 1.6, 2.4); D(0x1B1B22, 1, 158 + v, -55 + w, 1.6, 2.4); T(0x1B1B22, 1.8, 150 + v, -47 + w, 159 + v, -47 + w);
                        R(0x5E35B1, 24, -68, 59, 34); R(0x5E35B1, 85 + v, -68, 58, 34); foreach (double x in new[] { 38.0, 66, 100 + v, 128 + v }) D(0xFFEE58, 1, x, -51, 4, 4);
                        if (phase < 0.62) { P(0xCFD8DC, o.M1.X - 4, o.M1.Y + 2, o.M1.X + 5, o.M1.Y + 2, 87, -40 - 12 * Math.Max(0, 1 - phase / 0.5), 81, -40 - 12 * Math.Max(0, 1 - phase / 0.5)); D(0x8D6E63, 1, o.M1.X, o.M1.Y - 2, 8, 5); }
                        break;
                    }
                case "rideaux":
                    {
                        double w = 15 * K((phase - 0.1) / 0.05) * (1 - K((phase - 0.32) / 0.05)) + 112 * K((phase - 0.46) / 0.1) * (1 - K((phase - 0.9) / 0.08));
                        foreach (double c in new[] { -1.0, 1 }) for (int i = 0; i < 6; i++) { double a = c * (w + (160 - w) * i / 6), b = c * (w + (160 - w) * (i + 1) / 6); P(i % 2 == 0 ? 0xC62828 : 0xB71C1C, a, -206, b, -206, b, -1 - 3 * (i % 2), a, -1 - 3 * ((i + 1) % 2)); }
                        R(0x8E1C1C, -160, -222, 320, 20); for (int i = 0; i < 10; i++) D(0xFFCA28, 1, -144 + 32 * i, -202, 4, 5);
                        break;
                    }
                case "diplomeremise":
                    {
                        double u = (phase - 0.46) / 0.32; V(0xFFF8E1, 8, o.M2 - new Vector(8, 10), o.M2 + new Vector(8, -(-10))); V(0xE53935, 3.4, o.M2 - new Vector(3, -3), o.M2 + new Vector(3, -3));
                        if (u <= 0 || u >= 1) { Forme(dc, Teinte(0x263238), bord, q(-0.7, 0.55), q(0.85, 0.55), q(0.85, 1.05), q(-0.7, 1.05)); Forme(dc, Teinte(0x37474F), bord, q(-1.5, 1.05), q(0.05, 1.45), q(1.6, 1.05), q(0.05, 0.75)); dc.DrawLine(Dessin.Plume(Teinte(0xFFCA28), Math.Max(1.4, 2.6 * s)), q(0.05, 1.1), q(1.35, 0.9)); dc.DrawLine(Dessin.Plume(Teinte(0xFFCA28), Math.Max(1.4, 2.6 * s)), q(1.35, 0.9), q(1.4, 0.25)); }
                        else { double x = tete.X + 10 * Math.Sin(4 * u), y = -128 - 118 * Math.Sin(Math.PI * u), a = 11 * u, c = Math.Cos(a), g = Math.Sin(a); Func<double, double, Point> X = (p, h) => e(new Point(x + p * c - h * g, y + p * g + h * c)); Forme(dc, Teinte(0x37474F), bord, X(-20, 0), X(0, -6), X(20, 0), X(0, 6)); Forme(dc, Teinte(0x263238), bord, X(-9, 3), X(9, 3), X(9, 10), X(-9, 10)); dc.DrawLine(Dessin.Plume(Teinte(0xFFCA28), Math.Max(1.4, 2.6 * s)), X(0, 0), X(17, 12)); }
                        if (u > 0) for (int i = 0; i < 16; i++) { double k = (1.3 * u + i / 16.0) % 1; R(gaies[i % 5], -150 + 20 * i + 8 * Math.Sin(6 * k + i), -270 + 262 * k, 5, 4); }
                        break;
                    }
                case "colombes":
                    for (int i = 0; i < 4; i++)
                    {
                        double u = (phase - 0.26 - 0.12 * i) / 0.34; if (u <= 0 || u >= 1) continue; double a = new[] { 0.5, 1.2, 2.0, 0.85 }[i], d = 12 + 215 * u, x = 40 + d * Math.Cos(a), y = -122 - d * Math.Sin(a) * 0.75 + 5 * Math.Sin(20 * u), c = Math.Cos(a) >= 0 ? 1 : -1, w = 12 * Math.Sin(34 * u);
                        P(0xECEFF1, x - 7 * c, y, x - 18 * c, y - 3, x - 17 * c, y + 4); D(0xFFFFFF, 1, x, y, 10, 5.6); D(0xFFFFFF, 1, x + 10 * c, y - 4, 4.6, 4.6); P(0xFFB300, x + 14 * c, y - 5, x + 19 * c, y - 3, x + 14 * c, y - 2); D(0x1B1B22, 1, x + 11 * c, y - 5, 1.1, 1.1); P(0xECEFF1, x - 5, y - 2, x + 5, y - 2, x - 3 * c, y - 4 - w);
                    }
                    break;
                case "escargotcourse":
                    {
                        double x = -128 + 262 * phase, w = 2 * Math.Sin(16 * f); for (int i = 0; i < 8; i++) R(i % 2 == 0 ? 0x1B1B22 : 0xFFFFFF, 118, -8 * (i + 1) + 8, 7, 0.01 + 8 - 0.02); T(0x90A4AE, 3, 122, 0, 122, -96); for (int i = 0; i < 6; i++) R(i % 2 == 0 ? 0x1B1B22 : 0xFFFFFF, 122 + 8 * (i % 3), -96 + 8 * (i / 3), 8, 8);
                        T(0xE6C08A, 7, x - 17 - w, -3, x + 15 + w, -3); T(0xE6C08A, 6, x + 14 + w, -4, x + 20 + w, -13); T(0xE6C08A, 1.8, x + 20 + w, -14, x + 18 + w, -23); T(0xE6C08A, 1.8, x + 21 + w, -14, x + 25 + w, -22); D(0x1B1B22, 1, x + 18 + w, -23, 1.7, 1.7); D(0x1B1B22, 1, x + 25 + w, -22, 1.7, 1.7); D(0x8D6E63, 1, x - 3, -14, 12, 11); Anneau(0x5D4037, 2, x - 3, -13, 7); Anneau(0x5D4037, 2, x - 2, -13, 3);
                        if (phase > 0.4 && phase < 0.82) aussi("zzz");
                        break;
                    }
                case "fantomesuiveur":
                    {
                        double x = -70 + 5 * Math.Sin(f), y = -84 + 6 * Math.Sin(2 * f); var xy = new List<double>(); for (int i = 0; i <= 8; i++) { double a = Math.PI * i / 8; xy.Add(x - 17 * Math.Cos(a)); xy.Add(y - 17 * Math.Sin(a)); }
                        for (int i = 0; i <= 6; i++) { xy.Add(x + 17 - 5.7 * i); xy.Add(y + 30 + (i % 2 == 0 ? 5 : -3) + 2 * Math.Sin(2 * f + i)); } P(0xF5F5F5, xy.ToArray()); D(0x1B1B22, 1, x + 3, y - 2, 2.8, 4); D(0x1B1B22, 1, x + 11, y - 2, 2.8, 4); D(0xF48FB1, 1, x + 8, y + 8, 4.4, 3.4); T(0xF5F5F5, 6, x + 15, y + 12, x + 27, y + 6 + 4 * Math.Sin(2 * f)); T(0xF5F5F5, 6, x - 12, y + 14, x - 21, y + 8 - 4 * Math.Sin(2 * f));
                        break;
                    }
                case "robotmenage":
                    R(0x37474F, -30, -12, 60, 9); D(0x263238, 1, 0, -12, 30, 4); D(phase % 0.5 < 0.25 ? 0x66BB6A : 0x2E7D32, 1, 22, -13, 3, 2); D(0x1B1B22, 1, -18, -2.5, 4, 2.5); D(0x1B1B22, 1, 18, -2.5, 4, 2.5); for (int i = 0; i < 5; i++) { double k = (2 * phase + i / 5.0) % 1; D(0xBCAAA4, 0.9 * k, 34 + 60 * (1 - k), -2 - 3 * (i % 2), 3, 2); }
                    break;
                case "reveburger":
                    {
                        double y = -184 + 2 * Math.Sin(f), x = 62; D(0xFFFFFF, 1, tete.X + 17, tete.Y - 17, 3.4, 3.4); D(0xFFFFFF, 1, tete.X + 27, tete.Y - 31, 5.4, 5); foreach (double c in new[] { -32.0, 0, 32 }) { D(0xFFFFFF, 1, x + c, y - 16, 23, 20); D(0xFFFFFF, 1, x + c, y + 14, 23, 18); }
                        D(0xD7934A, 1, x, y - 10, 25, 13); T(0x66BB6A, 5.5, x - 25, y - 1, x + 25, y - 1); T(0xE53935, 4, x - 22, y + 4, x + 22, y + 4); T(0x5D4037, 8, x - 22, y + 10, x + 22, y + 10); T(0xFFCA28, 3, x - 23, y + 15, x + 23, y + 15); T(0xD7934A, 9, x - 20, y + 20, x + 20, y + 20); for (int i = 0; i < 5; i++) D(0xFFF8E1, 1, x - 14 + 7 * i, y - 14 - 3 * (i % 2), 1.6, 1.2);
                        for (int i = 0; i < 2; i++) { double k = (2 * phase + i * 0.5) % 1; D(0x81D4FA, 1 - k, tete.X + 14, tete.Y + 8 + 34 * k, 2.2, 3); }
                        break;
                    }
                case "chevalbascule":
                    {
                        double a = 0.17 * Math.Sin(f), c = Math.Cos(a), g = Math.Sin(a); Func<double, double, Point> X = (x, y) => e(new Point(x * c - (y + 90) * g + 90 * g * 0.35, -90 + x * g + (y + 90) * c));
                        Action<int, double, double, double, double, double> B = (t, l, x1, y1, x2, y2) => dc.DrawLine(Dessin.Plume(Teinte(t), Math.Max(1.1, l * s)), X(x1, y1), X(x2, y2));
                        for (int i = -4; i < 4; i++) B(0x8D6E63, 5, 13 * i, -3 - 0.9 * i * i, 13 * (i + 1), -3 - 0.9 * (i + 1) * (i + 1)); B(0xC98A4B, 7, -20, -34, -30, -9); B(0xC98A4B, 7, 20, -34, 30, -9); B(0xC98A4B, 22, -22, -42, 22, -42); B(0xC98A4B, 13, 22, -46, 38, -78); B(0xC98A4B, 13, 38, -78, 54, -70); B(0x5D4037, 6, 25, -56, 35, -88); B(0x5D4037, 5, -32, -46, -44, -26); B(0xE53935, 7, -9, -54, 10, -54); B(0x1B1B22, 3.4, 42, -79, 42.5, -79);
                        break;
                    }
                case "sablier":
                    {
                        double k = Math.Min(1, phase / 0.78), v = K((phase - 0.84) / 0.1), a = Math.PI * v, c = Math.Cos(a), g = Math.Sin(a); Func<double, double, Point> X = (x, y) => e(new Point(82 + x * c - (y + 50) * g, -50 + x * g + (y + 50) * c));
                        Forme(dc, Teinte(0xB3E5FC, 0.55), bord, X(-24, -92), X(24, -92), X(3, -50), X(24, -8), X(-24, -8), X(-3, -50)); if (k < 1) { double l = 22 * (1 - k); Forme(dc, Teinte(0xFFCA28), null, X(-l, -50 - 1.9 * l), X(l, -50 - 1.9 * l), X(0, -50)); Forme(dc, Teinte(0xFFCA28), null, X(-1.2, -50), X(1.2, -50), X(1.2, -9), X(-1.2, -9)); } Forme(dc, Teinte(0xFFCA28), null, X(-23 * Math.Min(1, 3 * k), -8), X(23 * Math.Min(1, 3 * k), -8), X(4, -8 - 32 * k), X(-4, -8 - 32 * k));
                        Forme(dc, Teinte(0x8D5A2B), bord, X(-29, -100), X(29, -100), X(29, -91), X(-29, -91)); Forme(dc, Teinte(0x8D5A2B), bord, X(-29, -9), X(29, -9), X(29, 0), X(-29, 0));
                        break;
                    }
                case "imprimantefolle":
                    {
                        double w = phase > 0.46 && phase < 0.56 ? 4 * Math.Sin(60 * f) : phase > 0.1 && phase < 0.4 ? 1.2 * Math.Sin(50 * f) : 0, u = (phase - 0.56) / 0.36; R(0x8D6E63, 48, -34, 88, 5); T(0x8D6E63, 4, 56, -29, 56, 0); T(0x8D6E63, 4, 128, -29, 128, 0);
                        R(0xFFFFFF, 76 + w, -82, 30, 22); R(0xCFD8DC, 58 + w, -64, 68, 30); R(0x546E7A, 64 + w, -50, 44, 6); D(phase < 0.56 ? 0xE53935 : 0x66BB6A, 1, 118 + w, -57, 3, 3); R(0xFFFFFF, 50 + w, -49, 26, 4);
                        if (u > 0) for (int i = 0; i < 14; i++) { double k = u * 1.9 - i * 0.07; if (k <= 0) continue; k = Math.Min(1, k); double x = 62 - (40 + 12 * i) * k, y = Math.Min(-2 - (i % 4), -50 - 150 * k * (0.5 + 0.12 * (i % 5)) + 230 * k * k), b = k < 1 ? 5 * Math.Sin(12 * k + i) : 0; P(0xFFFFFF, x - 9, y - b, x + 9, y + b, x + 9, y + b + 5, x - 9, y - b + 5); }
                        break;
                    }
                case "pontdebois":
                    {
                        for (int i = -4; i <= 5; i++) { double x = 40 * i - 40 * phase; if (Math.Abs(x) > 168) continue; double y = -10 + 8 * Math.Cos(x / 60) + 3 * Math.Sin(2 * f + i); R(0xA1662F, x - 15, y, 30, 5); T(0xE6C08A, 2, x, y, x, y - 44); }
                        for (int i = -8; i < 8; i++) T(0xE6C08A, 2.6, 21 * i, -54 + 8 * Math.Cos(21 * i / 60.0) + 2 * Math.Sin(2 * f + i), 21 * (i + 1), -54 + 8 * Math.Cos(21 * (i + 1) / 60.0) + 2 * Math.Sin(2 * f + i + 1));
                        break;
                    }

                // --- à deux : dessinés par l'un des deux (l'autre est à la distance de la scène, face à lui)
                case "basculeduo":
                    {
                        double k = K((phase - 0.775) / 0.04), a = (o.Hanche.Y + 3) * (1 - k) - 61 * k, b = -82 - a; P(0x78909C, 75, -41, 56, 0, 94, 0); T(0xE53935, 7, 2, a, 75, (a + b) / 2); T(0xFFB300, 7, 75, (a + b) / 2, 148, b);
                        T(0x546E7A, 3.4, 20, a + (b - a) * 20 / 148, 21, a + (b - a) * 20 / 148 - 17); T(0x546E7A, 3.4, 130, a + (b - a) * 130 / 148, 129, a + (b - a) * 130 / 148 - 17); D(0x37474F, 1, 75, -41, 4, 4);
                        break;
                    }
                case "sciedeux":
                    {
                        double u = K((phase - 0.8) / 0.07); T(0x8D6E63, 5, 56, 0, 92, -30); T(0x8D6E63, 5, 94, 0, 58, -30);
                        foreach (double c in new[] { -1.0, 1 })
                        {
                            var xy = new double[26]; for (int i = 0; i <= 12; i++) { double a = Math.PI * i / 12 - Math.PI / 2; xy[2 * i] = 75 + c * (18 * Math.Cos(a) + 1 + 24 * u); xy[2 * i + 1] = -45 + 18 * Math.Sin(a) + 27 * u; }
                            P(0x8D6E63, xy); D(0xE6C08A, 1, 75 + c * (8 + 24 * u), -45 + 27 * u, 6, 13); T(0xC49A6C, 1.6, 75 + c * (8 + 24 * u), -53 + 27 * u, 75 + c * (8 + 24 * u), -37 + 27 * u);
                        }
                        if (phase < 0.84) { double y = o.M1.Y + 2; P(0xCFD8DC, o.M1.X + 5, y - 5, o.M1.X + 81, y - 5, o.M1.X + 81, y + 3, o.M1.X + 5, y + 3); for (int i = 0; i < 12; i++) P(0x90A4AE, o.M1.X + 8 + 6 * i, y + 3, o.M1.X + 14 + 6 * i, y + 3, o.M1.X + 11 + 6 * i, y + 7); T(0x5D4037, 5, o.M1.X + 3, y - 9, o.M1.X + 3, y + 5); T(0x5D4037, 5, o.M1.X + 83, y - 9, o.M1.X + 83, y + 5); }
                        if (phase < 0.8) for (int i = 0; i < 6; i++) { double k = (12 * phase + i / 6.0) % 1; D(0xE6C08A, 1 - k, 75 + (i % 2 == 0 ? 1 : -1) * (4 + 14 * k), -34 + 34 * k, 2.2, 1.8); }
                        break;
                    }
                case "bombepatate":
                    {
                        double[] t0 = { 0.08, 0.22, 0.35, 0.46, 0.56, 0.65, 0.73 }, t1 = { 0.14, 0.28, 0.40, 0.51, 0.60, 0.69, 0.77 }; bool chezlui = false; double x = 0, y = 0; bool vol = false;
                        for (int i = 0; i < 7; i++) { if (phase >= t1[i]) { chezlui = i % 2 == 0; vol = false; } else if (phase > t0[i]) { double u = (phase - t0[i]) / (t1[i] - t0[i]), a = i % 2 == 0 ? 32 : 98, b = i % 2 == 0 ? 98 : 32; x = a + (b - a) * u; y = -78 - 130 * u * (1 - u); vol = true; } }
                        if (!vol) { x = chezlui ? 98 : m.X + 3; y = chezlui ? -78 : m.Y - 8; }
                        if (phase < 0.82) { D(0x263238, 1, x, y, 11, 11); D(0xFFFFFF, 0.6, x - 4, y - 4, 3, 2.4); T(0xE6C08A, 2.4, x + 6, y - 9, x + 10, y - 17); for (int i = 0; i < 5; i++) { double a = 90 * phase + i * 1.26; T(i % 2 == 0 ? 0xFFEE58 : 0xFF7043, 2, x + 10, y - 17, x + 10 + (5 + 6 * phase) * Math.Cos(a), y - 17 + (5 + 6 * phase) * Math.Sin(a)); } }
                        else { double u = (phase - 0.82) / 0.1; if (u < 1) { D(0xFFEE58, 1 - u, 100, -78, 24 + 56 * u, 24 + 56 * u); D(0xFF7043, 1 - u, 100, -78, 14 + 40 * u, 14 + 40 * u); for (int i = 0; i < 10; i++) D(0x90A4AE, 0.8 * (1 - u), 100 + (26 + 64 * u) * Math.Cos(i * 0.63), -78 + (26 + 64 * u) * Math.Sin(i * 0.63), 9, 9); } }
                        break;
                    }
                case "suiebombe":
                    if (phase > 0.83) { D(0x1B1B22, 0.6, tete.X, tete.Y, r + 1, r + 1); for (int i = 0; i < 5; i++) { double k = (5 * phase + i / 5.0) % 1; D(0x78909C, 0.7 * (1 - k), tete.X - 8 + 4 * i + 5 * Math.Sin(6 * k + i), tete.Y - r - 4 - 44 * k, 3 + 6 * k, 3 + 6 * k); } foreach (double c in new[] { -1.0, -0.4, 0.3, 0.9 }) dc.DrawLine(Dessin.Plume(Teinte(0x1B1B22), Math.Max(1.4, 2.6 * s)), q(0.5 * c, 0.85), q(1.1 * c, 1.6)); }
                    break;
                case "jongleduo":
                    for (int i = 0; i < 5; i++)
                    {
                        double u = (6 * phase + i / 5.0) % 1, v = u < 0.5 ? 2 * u : 2 * u - 1, x = u < 0.5 ? 32 + 56 * v : 88 - 56 * v, y = -72 - (u < 0.5 ? 300 : 130) * v * (1 - v), k = K((phase - 0.88 - 0.01 * i) / 0.05); D(gaies[i], 1, x + (60 + 14 * (i - 2) - x) * k, y * (1 - k) - 6 * k, 6.5, 6.5); D(0xFFFFFF, 0.5, x + (60 + 14 * (i - 2) - x) * k - 2, y * (1 - k) - 6 * k - 2.4, 1.8, 1.8);
                    }
                    break;
                case "boitestel": case "boitetel":
                    {
                        if (objet == "boitestel") for (int i = 0; i < 12; i++) { double u = i / 12.0, w = (i + 1) / 12.0, v = 2.4 * Math.Sin(24 * f); T(0xECEFF1, 2, o.M1.X + 8 + (148 - o.M1.X) * u, o.M1.Y + (-95 - o.M1.Y) * u + (9 + v) * Math.Sin(Math.PI * u), o.M1.X + 8 + (148 - o.M1.X) * w, o.M1.Y + (-95 - o.M1.Y) * w + (9 + v) * Math.Sin(Math.PI * w)); }
                        R(0xB0BEC5, o.M1.X - 4, o.M1.Y - 8, 14, 15); R(0xE53935, o.M1.X - 1, o.M1.Y - 8, 8, 15);
                        break;
                    }
                case "canapeporte":
                    {
                        double u = K((phase - 0.755) / 0.03), a = o.M1.Y * (1 - u) - 26 * u, b = -116 - o.M1.Y; b = b * (1 - u) - 26 * u; double w = (b - a) / 88; Func<double, double, Point> X = (x, y) => e(new Point(34 + x - y * w, a + y + x * w));
                        Forme(dc, Teinte(0x8E24AA), bord, X(4, -32), X(84, -32), X(84, 4), X(4, 4)); Forme(dc, Teinte(0xAB47BC), bord, X(8, -8), X(43, -8), X(43, 6), X(8, 6)); Forme(dc, Teinte(0xAB47BC), bord, X(45, -8), X(80, -8), X(80, 6), X(45, 6)); Forme(dc, Teinte(0x7B1FA2), bord, X(-3, -18), X(8, -18), X(8, 16), X(-3, 16)); Forme(dc, Teinte(0x7B1FA2), bord, X(80, -18), X(91, -18), X(91, 16), X(80, 16)); Forme(dc, Teinte(0x8E24AA), bord, X(8, 6), X(80, 6), X(80, 16), X(8, 16));
                        foreach (double x in new[] { 3.0, 85 }) dc.DrawLine(Dessin.Plume(Teinte(0x5D4037), Math.Max(2, 5 * s)), X(x, 16), X(x, 24));
                        break;
                    }
                case "pincedent":
                    {
                        Point t = o.M1 + av * 15; V(0x90A4AE, 3, o.M1 - n * 3, t + n * 2); V(0x90A4AE, 3, o.M1 + n * 3, t - n * 2);
                        if (phase > 0.6) { D(0xFFFFFF, 1, t.X + 3, t.Y - 2, 5.5, 5); T(0xFFFFFF, 3.4, t.X + 1, t.Y + 1, t.X, t.Y + 8); T(0xFFFFFF, 3.4, t.X + 5.5, t.Y + 1, t.X + 7, t.Y + 8); if (phase < 0.74) for (int i = 0; i < 6; i++) { double a = i * 1.05; T(0xFFEE58, 2.4, t.X + 3 + 13 * Math.Cos(a), t.Y + 13 * Math.Sin(a), t.X + 3 + 22 * Math.Cos(a), t.Y + 22 * Math.Sin(a)); } }
                        break;
                    }
                case "fauteuil":
                    T(0x00897B, 9, -14, -32, 16, -32); T(0x00897B, 9, -16, -34, -27, -78); T(0x26A69A, 9, -28, -84, -31, -96); T(0x90A4AE, 6, 0, -28, 0, -4); T(0x90A4AE, 6, -18, -2, 18, -2); T(0x00897B, 6, 16, -30, 36, -12);
                    break;
                case "chaisesimple":
                    T(0x8D6E63, 5, -19, -30, 13, -30); T(0x8D6E63, 4, -19, -30, -23, -68); T(0x8D6E63, 4, -16, -30, -18, 0); T(0x8D6E63, 4, 10, -30, 12, 0);
                    break;
                case "sortvert": case "sortrouge":
                    {
                        bool un = objet == "sortvert"; int t = un ? 0x66BB6A : 0xEF5350; Point b = o.M1 + av * 22; V(0x3E2723, 3.6, o.M1 - av * 3, b); double u = (phase - 0.2) / 0.06, c = phase < 0.62 ? 95 + 26 * Math.Sin(16 * phase) * Math.Min(1, (phase - 0.2) / 0.1) : 95 + 26 * Math.Sin(9.92) + (150 - 95 - 26 * Math.Sin(9.92)) * K((phase - 0.62) / 0.06), x = un ? c : 190 - c;
                        if (phase > 0.2 && phase < 0.72)
                        {
                            double l = b.X + (x - b.X) * Math.Min(1, Math.Max(0, u)); if (l > b.X) { for (int g = 0; g < 2; g++) { Point p = b; for (int i = 1; i <= 9; i++) { double v = i / 9.0; Point w = new Point(b.X + (l - b.X) * v, b.Y + (-84 - b.Y) * v + (i < 9 ? (g == 0 ? 7 : 2) * Math.Sin(i * 2.3 + 60 * f) : 0)); V(g == 0 ? t : 0xFFFFFF, g == 0 ? 5.5 : 2.4, p, w); p = w; } } }
                            if (u > 1) { double z = 11 + 3 * Math.Sin(50 * f); D(0xFFEE58, 0.75, x, -84, z + 5, z + 5); D(0xFFFFFF, 1, x, -84, z * 0.6, z * 0.6); for (int i = 0; i < 7; i++) { double a = i * 0.9 + 20 * f; T(i % 2 == 0 ? 0x66BB6A : 0xEF5350, 2.4, x + (z + 4) * Math.Cos(a), -84 + (z + 4) * Math.Sin(a), x + (z + 14) * Math.Cos(a), -84 + (z + 14) * Math.Sin(a)); } }
                        }
                        else if (phase <= 0.2) for (int i = 0; i < 5; i++) { double k = (12 * phase + i / 5.0) % 1; D(t, 1 - k, b.X + 16 * k * Math.Cos(i * 1.3), b.Y + 16 * k * Math.Sin(i * 1.3), 3, 3); }
                        if (!un && phase > 0.68 && phase < 0.8) { double k = (phase - 0.68) / 0.12; D(0xC8E6C9, 0.9 * (1 - k), 14, -78, 20 + 60 * k, 20 + 60 * k); for (int i = 0; i < 9; i++) D(0x66BB6A, 1 - k, 14 + (20 + 70 * k) * Math.Cos(i * 0.7), -78 + (20 + 70 * k) * Math.Sin(i * 0.7), 5, 5); }
                        break;
                    }
                case "tarteun": case "tartedeux":
                    {
                        double lance = objet == "tarteun" ? 0.2 : 0.5, recu = objet == "tarteun" ? 0.58 : 0.28, u = (phase - lance) / 0.08; Point p = u < 0 ? o.M1 + new Vector(3, -6) : new Point(46 + 86 * u, -104 - 40 * u * (1 - u) + 8 * u);
                        if (u < 1 && phase > lance - 0.16) { double a = Math.Max(0, u) * 5.6; Vector d = new Vector(Math.Cos(a), Math.Sin(a)), h = new Vector(d.Y, -d.X); V(0xD7934A, 5.5, p - d * 12, p + d * 12); for (int i = -2; i <= 2; i++) { Point c = p + d * (4.4 * i) + h * (4 + (2 - Math.Abs(i)) * 2); D(0xFFF8E1, 1, c.X, c.Y, 5, 4.4); } Point z = p + h * 12; D(0xE53935, 1, z.X, z.Y, 2.8, 2.8); }
                        if (phase > recu)
                        {
                            for (int i = 0; i < 7; i++) dc.DrawEllipse(Pinceau(0xFFF8E1), null, q(0.55 + 0.5 * Math.Cos(i * 0.9), -0.05 + 0.7 * Math.Sin(i * 0.9)), 6.4 * s, 6 * s); dc.DrawEllipse(Pinceau(0xFFF8E1), null, q(0.6, 0), 9 * s, 10 * s); dc.DrawEllipse(Pinceau(0x1B1B22), null, q(0.35, 0.2), 2 * s, 2.4 * s); dc.DrawEllipse(Pinceau(0x1B1B22), null, q(0.95, 0.2), 2 * s, 2.4 * s);
                            double v = (phase - recu) / 0.1; if (v < 1) for (int i = 0; i < 9; i++) D(0xFFF8E1, 1 - v, tete.X + (14 + 40 * v) * Math.Cos(i * 0.7), tete.Y + (14 + 34 * v) * Math.Sin(i * 0.7) + 24 * v * v, 4.4, 4); else { double k = (3 * phase) % 1; D(0xFFF8E1, 1 - k, tete.X + 12, tete.Y + 12 + 40 * k * k, 3.4, 4.4); }
                        }
                        break;
                    }
                case "ballonplage":
                    {
                        double[] t = { 0, 0.1, 0.24, 0.38, 0.52, 0.66, 0.8, 0.87, 1 }, x = { 24, 18, 132, 18, 132, 18, 146, 92, 84 }, y = { -86, -132, -132, -132, -132, -132, -120, -13, -13 }, h = { 10, 70, 88, 70, 100, 110, 34, 10, 0 }; double px = 0, py = 0, rot = 14 * phase;
                        for (int i = 0; i < 8; i++) if (phase >= t[i]) { double u = Math.Min(1, (phase - t[i]) / (t[i + 1] - t[i])); px = x[i] + (x[i + 1] - x[i]) * u; py = y[i] + (y[i + 1] - y[i]) * u - 4 * h[i] * u * (1 - u); if (i == 1) py = y[i] - 4 * 70 * u * (1 - u); }
                        py = Math.Max(py, -276); for (int i = 0; i < 6; i++) { double a = rot + i * Math.PI / 3, b = a + Math.PI / 3; P(new[] { 0xE53935, 0xFFFFFF, 0x1E88E5, 0xFFFFFF, 0xFFB300, 0xFFFFFF }[i], px, py, px + 13 * Math.Cos(a), py + 13 * Math.Sin(a), px + 15 * Math.Cos((a + b) / 2), py + 15 * Math.Sin((a + b) / 2), px + 13 * Math.Cos(b), py + 13 * Math.Sin(b)); }
                        break;
                    }
                case "appareilphoto":
                    {
                        R(0x263238, o.M1.X - 9, o.M1.Y - 8, 18, 13); D(0x546E7A, 1, o.M1.X + 11, o.M1.Y - 1, 4, 5.4); D(0x81D4FA, 1, o.M1.X + 13, o.M1.Y - 1, 2, 3.4); R(0x455A64, o.M1.X - 4, o.M1.Y - 12, 8, 4);
                        foreach (double t in new[] { 0.18, 0.38, 0.58, 0.78 }) { double u = (phase - t) / 0.045; if (u < 0 || u > 1) continue; D(0xFFFFFF, 0.85 * (1 - u), o.M1.X + 8, o.M1.Y - 12, 18 + 34 * u, 18 + 34 * u); for (int i = 0; i < 8; i++) T(0xFFF59D, 3 * (1 - u) + 0.6, o.M1.X + 8 + 14 * Math.Cos(i * 0.785), o.M1.Y - 12 + 14 * Math.Sin(i * 0.785), o.M1.X + 8 + (26 + 22 * u) * Math.Cos(i * 0.785), o.M1.Y - 12 + (26 + 22 * u) * Math.Sin(i * 0.785)); }
                        break;
                    }
                case "bonnetgarde":
                    Forme(dc, Teinte(0x1B1B22), bord, q(-1.0, 0.35), q(-1.15, 1.3), q(-0.9, 2.3), q(-0.3, 2.75), q(0.4, 2.75), q(1.0, 2.3), q(1.2, 1.3), q(1.05, 0.35)); dc.DrawLine(Dessin.Plume(Teinte(0xFFCA28), Math.Max(1.4, 2.4 * s)), q(-0.9, 0.3), q(-0.4, -0.9)); dc.DrawLine(Dessin.Plume(Teinte(0xFFCA28), Math.Max(1.4, 2.4 * s)), q(1.0, 0.3), q(0.5, -0.9));
                    { Vector l = new Vector(-dos.Y, dos.X); for (int i = 0; i < 8; i++) { Point p = o.Cou - dos * (3 + 4 * i); V(0xD32F2F, 4.6, p - l * 7.5, p + l * 7.5); } V(0xFFFFFF, 3.4, o.Cou - dos * 34 - l * 8, o.Cou - dos * 34 + l * 8); for (int i = 0; i < 4; i++) { Point p = o.Cou - dos * (6 + 7 * i) + l * 2; D(0xFFCA28, 1, p.X, p.Y, 1.8, 1.8); } }
                    break;
                case "petitpois":
                    {
                        R(0xFFFFFF, 48, -50, 58, 7); P(0xECEFF1, 48, -43, 106, -43, 102, -32, 94, -42, 86, -32, 77, -42, 68, -32, 60, -42, 52, -32); T(0x8D6E63, 5, 77, -34, 77, 0); T(0x8D6E63, 5, 62, -1, 92, -1);
                        double u = K((phase - 0.27) / 0.06), v = K((phase - 0.5) / 0.08); Point p = phase < 0.27 ? o.M1 + new Vector(6, -5) : new Point((o.M1.X + 6) * (1 - u) + 77 * u, (o.M1.Y - 5) * (1 - u) - 53 * u);
                        D(0xCFD8DC, 1, p.X, p.Y, 19, 3.4); if (v > 0) D(0x66BB6A, 1, 77, -57, 3, 3); Point c = phase < 0.5 ? new Point(p.X, p.Y - 2) : new Point(77 + (o.M1.X - 77) * v, -55 + (o.M1.Y + 16 + 55) * v);
                        var xy = new double[26]; for (int i = 0; i <= 12; i++) { xy[2 * i] = c.X - 16 * Math.Cos(Math.PI * i / 12); xy[2 * i + 1] = c.Y - 17 * Math.Sin(Math.PI * i / 12); } P(0x90A4AE, xy); D(0xFFCA28, 1, c.X, c.Y - 19, 3, 3);
                        if (v >= 1 && phase < 0.78) for (int i = 0; i < 7; i++) { double a = Math.PI * (1 + i / 6.0); T(0xFFF176, 2, 77 + 8 * Math.Cos(a), -57 + 8 * Math.Sin(a), 77 + 15 * Math.Cos(a), -57 + 15 * Math.Sin(a)); }
                        break;
                    }
                case "boulepetanque":                                // un carreau : sa boule prend la place de l'autre, qui file plus loin
                    {
                        double k = (phase - 0.43) / 0.23, u = (phase - 0.66) / 0.18;
                        D(0xD7B98A, 1, 142, -3, 3, 3);
                        if (u < 1) { double x = 118 + 90 * Math.Max(0, u), y = -7 - 26 * Math.Sin(Math.PI * Math.Max(0, Math.Min(1, u))); D(0x546E7A, 1, x, y, 7, 7); D(0xB0BEC5, 0.6, x - 2, y - 2, 2.2, 2.2); }
                        Point b = k < 0 ? o.M1 + new Vector(0, 5) : k < 1 ? new Point(41 + 77 * k, -97 + 90 * k - 50 * Math.Sin(Math.PI * k)) : new Point(118, -7);
                        D(0x90A4AE, 1, b.X, b.Y, 7, 7); D(0xECEFF1, 0.7, b.X - 2, b.Y - 2, 2.2, 2.2);
                        break;
                    }
                default: return Suite3(dc, objet, o, e, s, phase, couleur, epaisseur);
            }
            return true;
        }

        // vingt-sixième fournée
        static bool Suite3(DrawingContext dc, string objet, Dessin.Os o, Func<Point, Point> e, double s, double phase, Color couleur, double epaisseur)
        {
            double f = 2 * Math.PI * phase;
            Pen bord = Dessin.Plume(Color.FromArgb(150, 20, 20, 30), Math.Max(1, epaisseur * 0.18));
            Vector av = o.M1 - o.C1, av2 = o.M2 - o.C2, haut = o.Tete - o.Cou, dos = o.Cou - o.Hanche;
            if (av.Length > 0.01) av.Normalize();
            if (av2.Length > 0.01) av2.Normalize();
            if (haut.Length > 0.01) haut.Normalize();
            if (dos.Length > 0.01) dos.Normalize();
            Vector n = new Vector(-av.Y, av.X), avant = new Vector(-haut.Y, haut.X);
            Point m = Milieu(o.M1, o.M2), tete = o.Tete;
            double r = o.Rayon;
            double sens = e(new Point(1, 0)).X < e(new Point(0, 0)).X ? -1 : 1;      // tourné vers la gauche : ce qui se lit ne doit pas être à l'envers
            Func<double, double, Point> q = (a, h) => e(tete + avant * (a * r) + haut * (h * r));
            Action<string> aussi = autre => Dessin.Objet(dc, autre, o, e, s, phase, couleur, epaisseur);
            Action<int, double, double, double, double, double> T = (c, g, x1, y1, x2, y2) => dc.DrawLine(Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(new Point(x1, y1)), e(new Point(x2, y2)));
            Action<int, double, Point, Point> V = (c, g, a, b) => dc.DrawLine(Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(a), e(b));
            Action<int, double, double, double, double, double> D = (c, op, x, y, rx, ry) => dc.DrawEllipse(Pinceau(c, op), null, e(new Point(x, y)), Math.Abs(rx) * s, Math.Abs(ry) * s);
            Action<int, double, double, double, double> R = (c, x, y, w, h) => dc.DrawRectangle(Pinceau(c), bord, new Rect(e(new Point(x, y)), e(new Point(x + w, y + h))));
            Polygone P = (c, xy) => { var pts = new Point[xy.Length / 2]; for (int i = 0; i < pts.Length; i++) pts[i] = e(new Point(xy[2 * i], xy[2 * i + 1])); Forme(dc, Teinte(c), bord, pts); };
            Action<int, double, double, double> Dome = (c, x, rx, ry) =>
            {
                var pts = new Point[17];
                for (int i = 0; i < 17; i++) pts[i] = e(new Point(x - rx * Math.Cos(Math.PI * i / 16), -ry * Math.Sin(Math.PI * i / 16)));
                Forme(dc, Teinte(c), bord, pts);
            };
            Func<double, double> K = u => { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); };
            int[] gaies = { 0xE53935, 0xFFB300, 0x43A047, 0x1E88E5, 0x8E24AA };
            Action<int, double, double, double, double> Anneau = (c, g, x, y, rr) => dc.DrawEllipse(null, Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(new Point(x, y)), rr * s, rr * s);
            Func<string, double, int, FormattedText> Ecrit = (texte, taille, c) => new FormattedText(texte, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), taille, Pinceau(c));
            Point bouche = tete + avant * (0.6 * r) - haut * (0.4 * r);      // la bouche, à peu près
            Func<Point, double, double, Point> Pt = (p, dx, dy) => new Point(p.X + dx, p.Y + dy);
            switch (objet)
            {
                // ------------------------------------------------ vingt-sixième fournée : instruments
                case "ukulele":
                    {
                        Point b = Pt(o.M2, -20, 12); Vector u = o.M2 - b; if (u.Length > 0.01) u.Normalize();
                        D(0xC68642, 1, b.X - u.X * 3, b.Y - u.Y * 3, 9, 8); D(0xC68642, 1, b.X + u.X * 6, b.Y + u.Y * 6, 7, 6.5); D(0x4E342E, 1, b.X + u.X * 2, b.Y + u.Y * 2, 2.6, 2.6);
                        V(0x6D4C41, 3.4, b + u * 9, o.M2 + u * 7); V(0x3E2723, 4.5, o.M2 + u * 6, o.M2 + u * 11); V(0xFFF8E1, 0.8, b - u * 7, o.M2 + u * 6);
                        aussi("note");
                        break;
                    }
                case "castagnettes":
                    foreach (Point p in new[] { o.M1, o.M2 })
                    {
                        double g = 1.2 + 1.6 * Math.Max(0, Math.Sin(20 * f));
                        D(0x4E342E, 1, p.X + 1, p.Y - 2 - g, 5, 3); D(0x6D4C41, 1, p.X + 1, p.Y - 2 + g, 5, 3);
                    }
                    aussi("note");
                    break;
                case "bongos":
                    {
                        double y = Math.Max(o.M1.Y, o.M2.Y) + 3, x0 = o.Hanche.X;
                        foreach (double x in new[] { x0 + 30, x0 + 15 })
                        {
                            double w = x > x0 + 20 ? 7 : 9;
                            P(0xA1662F, x - w, y, x + w, y, x + w - 3, y + 20, x - w + 3, y + 20); D(0xFFE0B2, 1, x, y, w, 2.2); T(0x5D4037, 1.6, x - w + 1, y + 6, x + w - 1, y + 6);
                        }
                        if (y + 20 < 0) { T(0x546E7A, 2, x0 + 22, y + 20, x0 + 12, 0); T(0x546E7A, 2, x0 + 22, y + 20, x0 + 32, 0); }
                        aussi("note");
                        break;
                    }
                case "flutepan":
                    for (int i = 0; i < 7; i++) T(0xC8A165, 2.5, m.X - 7 + 2.9 * i, m.Y - 6, m.X - 7 + 2.9 * i, m.Y + 16 - 1.8 * i);
                    T(0x6D4C41, 1.6, m.X - 8.5, m.Y + 1, m.X + 11, m.Y + 1);
                    aussi("note");
                    break;
                case "kazoo":
                    {
                        Point b = Pt(bouche, 1, 1);
                        V(0xE53935, 4.5, b, Pt(b, 11, 1)); V(0xB71C1C, 2.5, Pt(b, 5, -2), Pt(b, 5, -5)); D(0xFFCDD2, 1, b.X + 5, b.Y - 5.5, 2.2, 1);
                        aussi("note");
                        break;
                    }
                case "clarinette":
                    {
                        Vector u = o.M2 - o.M1; if (u.Length > 0.01) u.Normalize();
                        Point a = bouche, b = o.M2 + u * 12;
                        V(0x212121, 4.5, a, b); P(0x212121, b.X - u.Y * 2.5, b.Y + u.X * 2.5, b.X + u.Y * 2.5, b.Y - u.X * 2.5, b.X + u.X * 7 + u.Y * 6, b.Y + u.Y * 7 - u.X * 6, b.X + u.X * 7 - u.Y * 6, b.Y + u.Y * 7 + u.X * 6);
                        for (int i = 1; i < 6; i++) { Point k = a + (b - a) * (i / 6.0); D(0xB0BEC5, 1, k.X, k.Y, 1.3, 1.3); }
                        aussi("note");
                        break;
                    }
                case "tuba":
                    {
                        double x = m.X + 4, y = m.Y + 2;
                        D(0xF9A825, 1, x, y, 12, 15); D(0xFFE082, 1, x, y, 7, 10); D(0xF9A825, 1, x, y, 4, 6);
                        P(0xF9A825, x + 2, y - 12, x + 10, y - 12, x + 22, y - 44, x - 6, y - 44); D(0xFFF59D, 1, x + 8, y - 44, 14, 3.5); D(0xE65100, 1, x + 8, y - 44, 10, 2);
                        V(0xF9A825, 2.4, Pt(o.M1, -2, -4), bouche);
                        aussi("note");
                        break;
                    }
                // ------------------------------------------------ gourmandises
                case "mais":
                    {
                        double x = m.X, y = m.Y - 2;
                        D(0xFBC02D, 1, x, y, 11, 4.2);
                        for (int i = -4; i <= 4; i++) { D(0xFFEE58, 1, x + 2.2 * i, y - 1.6, 1, 1); D(0xFFEE58, 1, x + 2.2 * i + 1.1, y + 1.2, 1, 1); }
                        P(0x7CB342, x - 10, y - 3, x - 17, y - 5, x - 15, y + 1, x - 10, y + 3); P(0x7CB342, x + 10, y - 3, x + 17, y - 5, x + 15, y + 1, x + 10, y + 3);
                        break;
                    }
                case "barbeapapa":
                    {
                        double k = 1 - 0.45 * phase; Point b = Pt(o.M1, 2, -22);
                        V(0xFAFAFA, 2, Pt(o.M1, 0, 4), Pt(o.M1, 1.5, -12));
                        for (int i = 0; i < 6; i++) { double a = i * 1.05; D(i % 2 == 0 ? 0xF48FB1 : 0xF8BBD0, 0.95, b.X + 6 * k * Math.Cos(a), b.Y + 6 * k * Math.Sin(a), 7 * k, 6 * k); }
                        break;
                    }
                case "orange":
                    {
                        Point b = Pt(o.M2, 2, -5), c = Pt(b, 5, -4);
                        D(0xFB8C00, 1, b.X, b.Y, 7, 7); D(0xFFB74D, 1, b.X - 2, b.Y - 2, 2, 2);
                        for (int i = 0; i < 4; i++) { Point a = c + (o.M1 - c) * (i / 4.0), d = c + (o.M1 - c) * ((i + 1) / 4.0); V(0xFFA726, 2.2, Pt(a, 0, 2 * Math.Sin(i * 2 + f * 5)), Pt(d, 0, 2 * Math.Sin(i * 2 + 2 + f * 5))); }
                        break;
                    }
                case "tasse":
                    {
                        Point b = o.M1;
                        P(0xFFFFFF, b.X - 3, b.Y - 7, b.X + 6, b.Y - 7, b.X + 5, b.Y, b.X - 2, b.Y); Anneau(0xFFFFFF, 1.4, b.X - 4, b.Y - 4, 2.2); D(0x8D6E63, 1, b.X + 1.5, b.Y - 6.5, 4, 0.9);
                        D(0xFFFFFF, 1, o.M2.X + 2, o.M2.Y - 1, 9, 2);
                        dc.DrawLine(Dessin.Plume(couleur, Math.Max(1.1, 2.4 * s)), e(Pt(b, -2, -3)), e(Pt(b, -7, -9)));
                        for (int i = 0; i < 2; i++) { double k = (phase * 3 + i * 0.5) % 1; V(0xECEFF1, 1.2, Pt(b, 1 + 2 * i + 2 * Math.Sin(k * 9), -10 - 10 * k), Pt(b, 1 + 2 * i + 2 * Math.Sin(k * 9 + 1), -14 - 10 * k)); }
                        break;
                    }
                case "bolnouilles":
                    {
                        Point b = Pt(o.M2, 2, -6), c = o.M1, t = c + av * 14;
                        var pts = new double[18];
                        for (int i = 0; i <= 8; i++) { pts[2 * i] = b.X - 10 * Math.Cos(Math.PI * i / 8); pts[2 * i + 1] = b.Y + 7 * Math.Sin(Math.PI * i / 8); }
                        P(0xE53935, pts); D(0xFFE082, 1, b.X, b.Y, 9, 1.6); T(0xFFFFFF, 1.4, b.X - 6, b.Y + 3, b.X + 6, b.Y + 3);
                        V(0x8D6E63, 1.5, c - av * 3, c + av * 15); V(0x8D6E63, 1.5, Pt(c, 1.5, 0) - av * 3, Pt(c, 1.5, 0) + av * 14);
                        for (int i = 0; i < 3; i++) V(0xFFE082, 1.3, Pt(t, i - 1, 0), Pt(b, 2 * i - 2, -1));
                        break;
                    }
                case "biscuitlait":
                    {
                        Point b = o.M2;
                        R(0xE3F2FD, b.X - 1, b.Y - 15, 9, 15); R(0xFFFFFF, b.X - 0.5, b.Y - 10, 8, 9.5);
                        V(0xC68642, 4.5, o.M1, o.M1 + av * (10 * (1 - 0.6 * phase)));
                        break;
                    }
                case "oeufbol":
                    {
                        Point b = Pt(o.M2, 2, -6);
                        var pts = new double[18];
                        for (int i = 0; i <= 8; i++) { pts[2 * i] = b.X - 11 * Math.Cos(Math.PI * i / 8); pts[2 * i + 1] = b.Y + 8 * Math.Sin(Math.PI * i / 8); }
                        P(0x90CAF9, pts); D(0xFFF9C4, 1, b.X, b.Y, 10, 1.6);
                        double k = (4 * phase) % 1;
                        if (k < 0.55) D(0xFFF8E1, 1, o.M1.X + 2, o.M1.Y - 3, 3.4, 4.4);
                        else
                        {
                            double u = K((k - 0.55) / 0.3);
                            D(0xFFF8E1, 1, o.M1.X - 1, o.M1.Y - 3, 2.4, 3.4); D(0xFFF8E1, 1, o.M1.X + 5, o.M1.Y - 3, 2.4, 3.4);
                            D(0xFFB300, 1, o.M1.X + 2 + (b.X - o.M1.X - 2) * u, o.M1.Y + (b.Y - o.M1.Y) * u, 2.2, 2.2);
                        }
                        for (int i = 0; i < (int)(4 * phase); i++) D(0xFFB300, 1, b.X - 4 + 3 * i, b.Y + 0.5, 1.8, 1);
                        break;
                    }
                case "sel":
                    {
                        Point b = o.M1;
                        R(0xFAFAFA, b.X - 2.5, b.Y, 5, 9); R(0x90A4AE, b.X - 2.5, b.Y + 9, 5, 2);
                        for (int i = 0; i < 9; i++) { double k = (phase * 6 + i / 9.0) % 1; D(0xFFFFFF, 1 - 0.6 * k, b.X + 2 * Math.Sin(i * 1.7) + 6 * k, b.Y + 13 + 48 * k, 1.1, 1.1); }
                        break;
                    }
                case "pommedamour":
                    {
                        Point b = Pt(o.M1, 1, -14);
                        V(0xD7A15A, 1.8, Pt(o.M1, 0, 4), Pt(b, 0, 4));
                        D(0xC62828, 1, b.X, b.Y, 6.5, 6.5); D(0xFFCDD2, 0.8, b.X - 2.5, b.Y - 2.5, 1.6, 1.6);
                        if (phase > 0.5) D(0xFFF8E1, 1, b.X + 5, b.Y - 3, 2.6, 2.6);
                        break;
                    }
                case "milkshake":
                    {
                        Point b = o.M1;
                        P(0xF8BBD0, b.X - 4, b.Y - 14, b.X + 5, b.Y - 14, b.X + 3.5, b.Y + 2, b.X - 2.5, b.Y + 2); D(0xFFFFFF, 1, b.X + 0.5, b.Y - 14.5, 5, 2.4); D(0xD50000, 1, b.X + 2, b.Y - 17.5, 1.6, 1.6);
                        V(0x1E88E5, 1.6, Pt(b, 0, -14), Pt(bouche, 1, 0));
                        D(0x81D4FA, 1, tete.X - 11, tete.Y - 4 + 8 * ((phase * 3) % 1), 1.5, 2.4);
                        break;
                    }
                // ------------------------------------------------ petits objets
                case "lettre":
                    {
                        double x = Math.Min(o.M1.X, o.M2.X) + 1, y1 = Math.Min(o.M1.Y, o.M2.Y) - 3, y2 = Math.Max(o.M1.Y, o.M2.Y) + 3;
                        R(0xFFFDE7, x, y1, 12, y2 - y1);
                        for (int i = 1; i < 5; i++) T(0x90A4AE, 1, x + 2, y1 + (y2 - y1) * i / 5, x + 10 - 3 * (i % 2), y1 + (y2 - y1) * i / 5);
                        if (phase > 0.3) aussi("coeur");
                        break;
                    }
                case "cubecasse":
                    {
                        double x = m.X - 6, y = m.Y - 6; bool fini = phase > 0.85; int rang = (int)(phase * 16);
                        int[] six = { 0xE53935, 0xFFB300, 0x43A047, 0x1E88E5, 0xFFFFFF, 0xFB8C00 };
                        for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) R(fini ? 0x43A047 : six[(i * 3 + j * 5 + rang * (j == 1 ? 1 : 0) + rang / 2 * (i == 0 ? 1 : 0)) % 6], x + 4 * i, y + 4 * j, 4, 4);
                        if (fini) aussi("exclam");
                        break;
                    }
                case "origami":
                    {
                        double x = m.X + 2, y = m.Y - 6;
                        if (phase < 0.45) P(0xFFFFFF, x, y - 7 + 4 * phase, x + 7, y, x, y + 7 - 4 * phase, x - 7, y);
                        else
                        {
                            double v = K((phase - 0.85) / 0.15), w = 5 * Math.Sin(f * 8) * (v > 0 ? 1 : 0.3); x += 30 * v; y -= 90 * v;
                            P(0xFFFFFF, x - 8, y, x + 8, y - 2, x, y + 3); P(0xE3F2FD, x - 2, y - 1, x + 3, y - 1, x - 4, y - 9 - w); P(0xFFFFFF, x + 7, y - 2, x + 11, y - 6, x + 9, y - 1);
                        }
                        break;
                    }
                case "taillecrayon":
                    {
                        Point b = o.M2;
                        V(0xFFC107, 3.2, Pt(b, 2, -1), Pt(o.M1, 8, -1)); V(0xFFE0B2, 3.2, Pt(b, -1, -1), Pt(b, 2, -1)); R(0x1E88E5, b.X - 3, b.Y - 4, 6, 6);
                        for (int i = 0; i < 4; i++) { double k = (phase * 5 + i / 4.0) % 1; D(0xD7A15A, 1 - k, b.X - 1 + 3 * Math.Sin(i * 2.3 + k * 6), b.Y + 3 + 30 * k, 1.6, 1); }
                        break;
                    }
                case "piecesor":
                    {
                        int nb = 1 + (int)(7 * phase);
                        for (int i = 0; i < nb; i++) { D(0xF9A825, 1, o.M2.X + 3, o.M2.Y - 1.5 - 2 * i, 5, 1.6); D(0xFFD54F, 1, o.M2.X + 3, o.M2.Y - 2 - 2 * i, 4, 1); }
                        D(0xFFD54F, 1, o.M1.X + 1, o.M1.Y - 2, 2.6, 2.6);
                        if (Math.Sin(9 * f) > 0.5) { T(0xFFF59D, 1, o.M2.X + 9, o.M2.Y - 20, o.M2.X + 9, o.M2.Y - 26); T(0xFFF59D, 1, o.M2.X + 6, o.M2.Y - 23, o.M2.X + 12, o.M2.Y - 23); }
                        break;
                    }
                case "aiguille":
                    {
                        Point b = o.M2; bool passe = phase > 0.8;
                        V(0xB0BEC5, 1.2, Pt(b, 0, 1), Pt(b, 0, -11)); Anneau(0xB0BEC5, 0.8, b.X, b.Y - 10, 1.2);
                        Point c = passe ? Pt(b, 4, -10) : Pt(o.M1, -1, -1);
                        V(0xE53935, 1, c, Pt(o.M1, 3, 8)); V(0xE53935, 1, Pt(o.M1, 3, 8), Pt(o.M1, 6, 16));
                        if (passe) V(0xE53935, 1, Pt(b, -4, -10), c);
                        break;
                    }
                case "gousset":
                    {
                        Point b = Pt(o.M2, 2, -4), h = Pt(o.Hanche, 5, -3), mi = Pt(Milieu(b, h), 0, 6);
                        D(0xF9A825, 1, b.X, b.Y, 5.5, 5.5); D(0xFFFDE7, 1, b.X, b.Y, 4.2, 4.2); D(0xF9A825, 1, b.X, b.Y - 6.5, 1.4, 1.4);
                        V(0x37474F, 0.9, b, Pt(b, 3.2 * Math.Sin(f * 12), -3.2 * Math.Cos(f * 12))); V(0x37474F, 1.1, b, Pt(b, 2.2 * Math.Sin(f), -2.2 * Math.Cos(f)));
                        V(0xF9A825, 1, Pt(b, 0, 5), mi); V(0xF9A825, 1, mi, h);
                        break;
                    }
                case "cascade":
                    R(0x1565C0, o.M1.X - 2, o.M1.Y - 6, 6, 8); R(0x1565C0, o.M2.X - 4, o.M2.Y - 6, 6, 8);
                    for (int i = 0; i < 6; i++)
                    {
                        double k = (phase * 10 + i / 6.0) % 1; Point a = o.M1 + (o.M2 - o.M1) * k;
                        R(i % 2 == 0 ? 0xFFFFFF : 0x1565C0, a.X - 2.5, a.Y - 6 - 9 * Math.Sin(Math.PI * k), 5, 7);
                    }
                    break;
                case "des":
                    {
                        double k = K((phase - 0.85) / 0.12);
                        for (int i = 0; i < 2; i++)
                        {
                            double x, y;
                            if (k <= 0) { x = m.X - 2 + 5 * i + 1.5 * Math.Sin(60 * phase + i); y = m.Y - 5 + 1.5 * Math.Cos(50 * phase + i); }
                            else { x = m.X + 4 + 7 * i + 46 * k; y = m.Y - 5 + (-2.6 - m.Y + 5) * k - 18 * Math.Sin(Math.PI * k); }
                            R(0xFFFFFF, x - 2.5, y - 2.5, 5, 5);
                            if (k >= 1) for (int j = 0; j < 3; j++) { D(0x212121, 1, x - 1.2, y - 1.5 + 1.5 * j, 0.55, 0.55); D(0x212121, 1, x + 1.2, y - 1.5 + 1.5 * j, 0.55, 0.55); }
                            else D(0x212121, 1, x, y, 0.7, 0.7);
                        }
                        break;
                    }
                case "bilboquet":
                    {
                        Point b = o.M1, c; double k = (4 * phase) % 1;
                        V(0x8D6E63, 2.4, Pt(b, 0, 5), Pt(b, 0, -5)); P(0xA1662F, b.X - 4, b.Y - 9, b.X + 4, b.Y - 9, b.X + 2, b.Y - 5, b.X - 2, b.Y - 5);
                        if (k < 0.35) { double a = 0.4 * Math.Sin(2 * Math.PI * k / 0.35); c = Pt(b, 16 * Math.Sin(a), 3 + 16 * Math.Cos(a)); }
                        else if (k < 0.6) { double u = K((k - 0.35) / 0.25), a = Math.PI * u, l = 16 - 2.5 * u; c = Pt(b, l * Math.Sin(a), 3 + l * Math.Cos(a)); }
                        else if (k < 0.9) c = Pt(b, 0, -10.5);
                        else { double u = (k - 0.9) / 0.1, a = Math.PI * (1 - u), l = 13.5 + 2.5 * u; c = Pt(b, -l * Math.Sin(a), 3 + l * Math.Cos(a)); }
                        V(0xECEFF1, 0.7, Pt(b, 0, 3), c); D(0xE53935, 1, c.X, c.Y, 3.4, 3.4);
                        break;
                    }
                case "plumeoie":
                    {
                        Point b = o.M2, c = o.M1;
                        P(0xF5E6C8, b.X - 2, b.Y + 2, b.X + 22, b.Y - 2, b.X + 23, b.Y - 16, b.X - 1, b.Y - 12);
                        for (int i = 0; i < (int)(phase * 6); i++) T(0x5D4037, 0.9, b.X + 2, b.Y - 10 + 2.2 * i, b.X + 18 - 4 * (i % 2), b.Y - 13 + 2.2 * i);
                        V(0x37474F, 1.2, Pt(c, 1, 2), c); P(0xFFFFFF, c.X, c.Y, c.X - 3, c.Y - 8, c.X - 9, c.Y - 18, c.X - 4, c.Y - 9);
                        break;
                    }
                case "marteaujuge":
                    {
                        Point c = o.M1 + av * 10;
                        V(0x6D4C41, 2.4, o.M1 - av * 2, c); V(0x4E342E, 6, c - n * 5, c + n * 5); R(0x4E342E, o.M2.X - 6, o.M2.Y - 3, 14, 4);
                        if (Math.Cos(3 * f) < -0.9) aussi("exclam");
                        break;
                    }
                case "lanternepapier":
                    {
                        Point b = Pt(o.M1, 18, -16), c = Pt(b, 2 * Math.Sin(3 * f), 10);
                        V(0x6D4C41, 2, o.M1, b); V(0x37474F, 0.8, b, Pt(c, 0, -8));
                        D(0xFFEB3B, 0.14, c.X, c.Y, 13, 13); D(0xE53935, 1, c.X, c.Y, 7, 9);
                        for (int i = -1; i <= 1; i++) T(0xB71C1C, 0.8, c.X + 4 * i, c.Y - 8.5, c.X + 4 * i, c.Y + 8.5);
                        R(0x212121, c.X - 3, c.Y - 10, 6, 2); R(0x212121, c.X - 3, c.Y + 8.5, 6, 2); V(0xFFB300, 1, Pt(c, 0, 10.5), Pt(c, 0, 15));
                        break;
                    }
                case "allumette":
                    {
                        Point b = o.M2, w = Pt(b, 0, -12), c = o.M1, t = Pt(c, -5, -5);
                        D(0xB0BEC5, 1, b.X, b.Y + 1, 7, 2); R(0xFFF8E1, b.X - 2.5, b.Y - 11, 5, 11); V(0x212121, 0.9, Pt(w, 0, 1), w);
                        V(0xFFE0B2, 1.6, c, t); D(0xC62828, 1, t.X, t.Y, 1.3, 1.3);
                        if (phase > 0.03) D(0xFFB300, 1, t.X - 0.5, t.Y - 2.5, 1.6, 2.8 + 0.4 * Math.Sin(30 * f));
                        if (phase > 0.17) { D(0xFFF59D, 0.25, w.X, w.Y - 3, 9, 9); D(0xFFB300, 1, w.X, w.Y - 3.2, 1.8, 3.4 + 0.5 * Math.Sin(25 * f)); }
                        break;
                    }
                case "damier": case "drapeaublanc":
                    {
                        bool blanc = objet == "drapeaublanc"; int na = blanc ? 1 : 4, nb = blanc ? 1 : 3;
                        Point h = o.M1 + av * (blanc ? 20 : 28); Vector u = -n; double L = blanc ? 20 : 27, H = blanc ? 13 : 18;
                        V(0x8D6E63, 2, o.M1 - av * 3, h);
                        if (!blanc)      // un fond blanc bordé de blanc : les cases noires se voient même sur un bureau sombre
                        {
                            var fond = new Point[4];
                            for (int c = 0; c < 4; c++) { double aa = c == 1 || c == 2 ? L : 0, bb = c >= 2 ? H : 0; fond[c] = e(h + u * aa - av * bb + av * (2.5 * Math.Sin(f * 8 - aa * 0.3))); }
                            Forme(dc, Teinte(0xFAFAFA), Dessin.Plume(Teinte(0xFAFAFA), Math.Max(1.2, 1.6 * s)), fond);
                        }
                        for (int i = 0; i < na; i++) for (int j = 0; j < nb; j++)
                        {
                            var coins = new Point[4];
                            for (int c = 0; c < 4; c++)
                            {
                                double aa = L * (i + (c == 1 || c == 2 ? 1 : 0)) / na, bb = H * (j + (c >= 2 ? 1 : 0)) / nb;
                                coins[c] = e(h + u * aa - av * bb + av * (2.5 * Math.Sin(f * 8 - aa * 0.3)));
                            }
                            if (blanc || (i + j) % 2 == 0) Forme(dc, Teinte(blanc ? 0xFAFAFA : 0x212121), blanc ? bord : null, coins);
                        }
                        break;
                    }
                case "piecemagie":
                    {
                        double k = (4 * phase) % 1;
                        if (k < 0.3) D(0xFFD54F, 1, o.M1.X + 1, o.M1.Y - 3, 2.8, 2.8);
                        else if (k < 0.75) { double u = (k - 0.3) / 0.45; for (int i = 0; i < 4; i++) { double a = i * 1.57 + u * 3; T(0xFFF59D, 1, m.X + 6 * u * Math.Cos(a), m.Y - 4 + 6 * u * Math.Sin(a), m.X + 9 * u * Math.Cos(a), m.Y - 4 + 9 * u * Math.Sin(a)); } }
                        else D(0xFFD54F, 1, o.M2.X + 1, o.M2.Y - 3, 2.8, 2.8);
                        break;
                    }
                case "pois":
                    {
                        double x = m.X + 14;
                        D(0x7CB342, 1, m.X + 1, m.Y - 3, 9, 3.2); D(0x558B2F, 1, m.X + 1, m.Y - 3, 7, 1.4);
                        P(0xFFFFFF, x - 12, -9, x + 12, -9, x + 9, -1, x - 9, -1); D(0xFFFFFF, 1, x, -9, 12, 1.6);
                        for (int i = 0; i < 5; i++) D(0x8BC34A, 1, x - 6 + 3 * i, -9.5, 1.6, 1.6);
                        for (int i = 0; i < 3; i++) { double k = (phase * 8 + i / 3.0) % 1; D(0x8BC34A, 1, m.X + 1 + (x - m.X - 1) * k, m.Y - 2 + (-10 - m.Y + 2) * k * k, 1.6, 1.6); }
                        break;
                    }
                case "spinner":
                    {
                        Point c = Pt(o.M1, 1, -5); var lobes = new double[6];
                        for (int i = 0; i < 3; i++) { double a = 22 * f + 2.094 * i; lobes[2 * i] = c.X + 5 * Math.Cos(a); lobes[2 * i + 1] = c.Y + 5 * Math.Sin(a); }
                        P(0x1976D2, lobes);
                        for (int i = 0; i < 3; i++) { D(0x1E88E5, 1, lobes[2 * i], lobes[2 * i + 1], 3, 3); D(0x0D47A1, 1, lobes[2 * i], lobes[2 * i + 1], 1.2, 1.2); }
                        D(0x90A4AE, 1, c.X, c.Y, 2.4, 2.4);
                        break;
                    }
                case "elastique":
                    {
                        double k = (4 * phase) % 1;
                        if (k < 0.78) { V(0xD84315, 1.2, Pt(o.M1, 0, -1.5), Pt(o.M2, 0, -1.5)); V(0xD84315, 1.2, Pt(o.M1, 0, 1.5), Pt(o.M2, 0, 1.5)); }
                        else
                        {
                            Anneau(0xD84315, 1.2, o.M2.X, o.M2.Y, 2.5);
                            for (int i = 0; i < 6; i++) { double a = i * 1.047; T(0xFFEB3B, 1.3, o.M2.X + 4 * Math.Cos(a), o.M2.Y + 4 * Math.Sin(a), o.M2.X + 8 * Math.Cos(a), o.M2.Y + 8 * Math.Sin(a)); }
                        }
                        break;
                    }
                case "emballage":
                    {
                        Point c = Pt(m, 1, -4); double w = Math.Abs(o.M1.X - o.M2.X) / 2 + 2;
                        P(0x1565C0, c.X - w, c.Y - 8, c.X + w, c.Y - 8, c.X + w, c.Y + 8, c.X - w, c.Y + 8);
                        D(0xE1F5FE, 0.6, c.X, c.Y, Math.Max(3, w - 3), 6); D(0xFFB300, 1, c.X, c.Y, 2.4, 3.6);
                        if (Math.Sin(12 * f) > 0.7) aussi("exclam");
                        break;
                    }
                case "batonpluie":
                    {
                        Vector u = o.M1 - o.M2; Point a = o.M1 + u * 0.35, b = o.M2 - u * 0.35;
                        V(0xA1662F, 5, a, b);
                        for (int i = 1; i < 6; i++) { Point c = b + (a - b) * (i / 6.0); D(0x6D4C41, 1, c.X, c.Y, 1.4, 1.4); }
                        for (int i = 0; i < 6; i++) { double k = (phase * 2 + i / 6.0) % 1, x = -40 + 17 * i + 6 * Math.Sin(i * 3.1); T(0x4FC3F7, 1.2, x, -150 + 130 * k, x - 1, -144 + 130 * k); }
                        break;
                    }
                // ------------------------------------------------ des sièges pour les postures
                case "chaise":
                    {
                        double x = o.Hanche.X, y = o.Hanche.Y + 4;
                        R(0xBF8A5A, x - 16, y - 46, 5, 30); T(0xA1662F, 3, x - 13, y - 16, x - 13, 0); T(0xA1662F, 3, x + 16, y + 4, x + 16, 0);
                        R(0xD7A15A, x - 16, y, 35, 4.5);
                        break;
                    }
                case "baignoire":
                    {
                        double x = o.Hanche.X;
                        P(0xFAFAFA, x - 34, -40, x + 62, -40, x + 58, -16, x + 48, -8, x - 20, -8, x - 30, -16);
                        D(0xFFB300, 1, x - 18, -4, 4, 4); D(0xFFB300, 1, x + 46, -4, 4, 4); R(0xECEFF1, x - 36, -42, 100, 4);
                        T(0x90A4AE, 2.5, x + 60, -42, x + 60, -56); T(0x90A4AE, 2.5, x + 60, -56, x + 52, -56);
                        for (int i = 0; i < 10; i++) D(0xFFFFFF, 0.95, x - 30 + 10 * i, -43 - 2 * Math.Sin(f * 3 + i), 4 + i % 3, 3.5 + i % 2);
                        D(0xFFEB3B, 1, x + 40, -48, 4, 3); D(0xFFEB3B, 1, x + 43, -52, 2.4, 2.4); D(0xFB8C00, 1, x + 46, -52, 1.4, 0.8);
                        break;
                    }
                // ------------------------------------------------ à la fête foraine
                case "autotamponneuse":
                    T(0x9E9E9E, 2, -30, -30, -30, -150);
                    for (int i = 0; i < 4; i++) if (Math.Sin(14 * f + i) > 0) T(0xFFEB3B, 1.2, -30, -150, -30 + 7 * Math.Cos(i * 1.57 + 9 * f), -150 + 7 * Math.Sin(i * 1.57 + 9 * f));
                    P(0x1E88E5, -40, -6, -40, -28, -26, -33, 22, -27, 44, -22, 50, -6); R(0x37474F, -46, -11, 100, 8);
                    T(0x212121, 2.5, 34, -26, m.X, m.Y); V(0x212121, 3.4, Pt(m, -1.5, -6), Pt(m, 1.5, 6)); D(0xFFEB3B, 1, 46, -16, 2.6, 2.6);
                    break;
                case "chevalbois":
                    {
                        double x = o.Hanche.X + 6, y = o.Hanche.Y + 9;
                        T(0xFBC02D, 3, x + 14, -250, x + 14, 0);
                        T(0xFFFFFF, 3.4, x + 14, y + 5, x + 24, y + 18); T(0xFFFFFF, 3.4, x - 14, y + 5, x - 26, y + 15);
                        D(0xFFFFFF, 1, x, y, 24, 9); P(0xFFFFFF, x + 14, y - 6, x + 26, y - 26, x + 34, y - 20, x + 22, y + 2);
                        D(0xFFFFFF, 1, x + 33, y - 23, 9, 5); D(0x212121, 1, x + 32, y - 25, 1.2, 1.2);
                        T(0xE57373, 3, x + 16, y - 8, x + 26, y - 28); T(0xE57373, 3, x - 22, y - 3, x - 34, y + 10); D(0xE53935, 1, x - 3, y - 8, 9, 3);
                        break;
                    }
                case "chambouletout":
                    {
                        R(0x8D6E63, 86, -48, 46, 5); T(0x6D4C41, 3, 92, -43, 92, 0); T(0x6D4C41, 3, 126, -43, 126, 0);
                        double t = Math.Max(0, phase - 0.36) * 2.2;
                        int[] cl = { 0xE53935, 0xFFB300, 0x1E88E5, 0x43A047, 0x8E24AA, 0xFB8C00 };
                        double[] cx = { 91, 100, 109, 95.5, 104.5, 100 }, cy = { -59, -59, -59, -70, -70, -81 };
                        for (int i = 0; i < 6; i++)
                        {
                            double vx = 30 + 14 * (i % 3) + 8 * i, vy = 30 + (cy[i] < -60 ? 20 : 0) + 12 * (i % 2);
                            double x = cx[i] + vx * (1 - Math.Exp(-2 * t)) / 2, y = Math.Min(-11, cy[i] - vy * t + 160 * t * t);
                            R(cl[i], x - 4, y, 8, 11); T(0xECEFF1, 1, x - 4, y + 3, x + 4, y + 3);
                        }
                        if (phase < 0.236) D(0x7CB342, 1, o.M1.X + 1, o.M1.Y - 2, 4.5, 4.5);
                        else if (phase < 0.36) { double u = (phase - 0.236) / 0.124; D(0x7CB342, 1, 44 + 54 * u, -90 + 18 * u - 14 * Math.Sin(Math.PI * u), 4.5, 4.5); }
                        else { double u = Math.Min(1, (phase - 0.36) / 0.2); D(0x7CB342, 1, 98 + 30 * u, -72 + 67.5 * u * u, 4.5, 4.5); }
                        break;
                    }
                case "pechecanard":
                    {
                        Action<double, double> Canard = (cx, cy) => { D(0xFFEB3B, 1, cx, cy, 5, 3.4); D(0xFFEB3B, 1, cx + 4, cy - 4, 2.6, 2.6); D(0xFB8C00, 1, cx + 7, cy - 4, 1.6, 0.9); D(0x212121, 1, cx + 4.6, cy - 4.6, 0.6, 0.6); };
                        R(0x1565C0, 48, -36, 96, 4); R(0x4FC3F7, 50, -42, 92, 6); T(0x0D47A1, 3, 52, -32, 52, 0); T(0x0D47A1, 3, 140, -32, 140, 0);
                        for (int i = 0; i < 4; i++) Canard(54 + (phase * 160 + 23 * i) % 84, -44);
                        Point bout = Pt(o.M1, 32, 8); bool pris = phase > 0.62; Point crochet = pris ? Pt(bout, 0, 18) : new Point(bout.X, -46);
                        V(0x8D6E63, 2, o.M1 - av * 4, bout); V(0x37474F, 0.8, bout, crochet);
                        if (pris) Canard(crochet.X - 3, crochet.Y + 5);
                        break;
                    }
                case "peluchegeante":
                    {
                        double x = o.Cou.X + 16, y = o.Cou.Y + 24;
                        D(0x8D6E63, 1, x - 6, y + 22, 6, 5); D(0x8D6E63, 1, x + 8, y + 22, 6, 5);
                        D(0xA1887F, 1, x, y, 15, 19); D(0xD7CCC8, 1, x + 2, y + 3, 8, 10);
                        D(0xA1887F, 1, x - 9, y - 30, 4.5, 4.5); D(0xA1887F, 1, x + 11, y - 30, 4.5, 4.5);
                        D(0xA1887F, 1, x + 1, y - 21, 12, 11); D(0xD7CCC8, 1, x + 6, y - 18, 5, 4);
                        D(0x3E2723, 1, x + 8, y - 19, 1.6, 1.3); D(0x3E2723, 1, x - 1, y - 24, 1.3, 1.3); D(0x3E2723, 1, x + 7, y - 24, 1.3, 1.3);
                        P(0xE53935, x - 6, y - 10, x + 8, y - 6, x + 8, y - 12, x - 6, y - 6);
                        break;
                    }
                case "anneauxbouteilles":
                    {
                        R(0x8D6E63, 92, -40, 56, 5); T(0x6D4C41, 3, 96, -35, 96, 0); T(0x6D4C41, 3, 144, -35, 144, 0);
                        for (int i = 0; i < 4; i++) { R(0x2E7D32, 97 + 12 * i, -58, 6, 18); T(0x1B5E20, 2.4, 100 + 12 * i, -58, 100 + 12 * i, -66); }
                        Action<Point> Rond = p => dc.DrawEllipse(null, Dessin.Plume(Teinte(0xE53935), Math.Max(1.1, 1.8 * s)), e(p), 5.5 * s, 2 * s);
                        if (phase < 0.32) Rond(Pt(o.M1, 1, 0));
                        else if (phase < 0.44) { double u = (phase - 0.32) / 0.12; Rond(new Point(40 + 72 * u, -82 + 16 * u - 24 * Math.Sin(Math.PI * u))); }
                        else { double u = Math.Min(1, (phase - 0.44) / 0.12); Rond(new Point(112 - 30 * u, -66 + 64 * u * u - 10 * Math.Sin(Math.PI * u))); }
                        if (phase < 0.64) { if (phase > 0.4) Rond(Pt(o.M1, 1, 0)); }
                        else if (phase < 0.78) { double u = (phase - 0.64) / 0.14; Rond(new Point(40 + 84 * u, -82 + 20 * u - 26 * Math.Sin(Math.PI * u))); }
                        else Rond(new Point(124, -62));
                        break;
                    }
                case "lanterneciel":
                    {
                        Point c = Pt(m, 1, -16);
                        if (phase >= 0.48) { double u = (phase - 0.48) / 0.52; c = new Point(16 + 26 * u + 4 * Math.Sin(9 * u), -126 - 170 * u); }
                        D(0xFFB300, 0.25, c.X, c.Y, 18, 20);
                        P(0xFFCC80, c.X - 8, c.Y + 9, c.X + 8, c.Y + 9, c.X + 11, c.Y - 11, c.X - 11, c.Y - 11); D(0xFFF3E0, 1, c.X, c.Y - 11, 11, 2);
                        if (phase > 0.2) D(0xFF6F00, 1, c.X, c.Y + 9, 2, 3 + 0.5 * Math.Sin(30 * f));
                        break;
                    }
                // ------------------------------------------------ bricolage et maison
                case "papierpeint":
                    if (phase < 0.57)
                    {
                        double u = K((phase - 0.48) / 0.09), y0 = -150 + 90 * u;
                        P(0xFFE0B2, 24, y0, 48, y0 + 6 * u, 48, -26, 24, -26);
                        for (int i = 0; i < 8; i++) D(0xFF8A65, 1, 30 + 10 * (i % 2), y0 + 8 + i * (-34 - y0) / 8.0, 2.2, 2.2);
                        if (phase < 0.48) R(0x8D6E63, o.M1.X - 1, o.M1.Y - 6, 4, 12);
                    }
                    else if (phase < 0.88)
                    {
                        P(0xFFE0B2, tete.X - 18, tete.Y - 18, tete.X + 20, tete.Y - 18, o.Hanche.X + 22, o.Hanche.Y + 8, o.Hanche.X - 20, o.Hanche.Y + 8);
                        for (int i = 0; i < 6; i++) { Point a = tete + (o.Hanche - tete) * (i / 6.0); D(0xFF8A65, 1, a.X - 8 + 14 * (i % 2), a.Y - 10, 2.2, 2.2); }
                    }
                    else { D(0xFFE0B2, 1, -30, -6, 12, 6); D(0xFF8A65, 1, -32, -7, 2, 2); }
                    break;
                case "poncage":
                    R(0xD7A15A, 22, -48, 60, 5);
                    foreach (double x in new[] { 30.0, 74 }) { T(0x6D4C41, 2.6, x, -43, x - 6, 0); T(0x6D4C41, 2.6, x, -43, x + 6, 0); }
                    R(0xEF6C00, m.X - 6, -54, 12, 6);
                    for (int i = 0; i < 4; i++) { double k = (phase * 4 + i / 4.0) % 1; D(0xFFE0B2, 0.7 * (1 - k), m.X - 8 + 16 * (i % 2) + 6 * k * (i % 2 == 0 ? -1 : 1), -52 - 10 * k, 1.5 + 2 * k, 1.5 + 2 * k); }
                    break;
                case "ventouse":
                    {
                        P(0xECEFF1, 26, -42, 64, -42, 60, -26, 30, -26); R(0xECEFF1, 41, -26, 8, 26); R(0x90A4AE, 58, -50, 3, 8); T(0x90A4AE, 2.5, 59.5, -50, 52, -50);
                        Point c = new Point(m.X + 2, Math.Min(-38, m.Y + 12));
                        V(0xA1662F, 2.6, Pt(c, 0, -4), Pt(o.M1, 0, -6)); P(0xC62828, c.X - 6, c.Y + 1, c.X - 4, c.Y - 4, c.X + 4, c.Y - 4, c.X + 6, c.Y + 1);
                        if (Math.Sin(14 * f) > 0.3) for (int i = 0; i < 3; i++) D(0xE1F5FE, 0.8, c.X - 8 + 8 * i, c.Y - 6 - 3 * i, 1.6, 1.6);
                        break;
                    }
                case "tournesol":
                    {
                        double x = 44, H = 18 + 196 * K((phase - 0.12) / 0.62), hx = x + 3 * Math.Sin(f), rr = 4 + 8 * K((phase - 0.2) / 0.5);
                        P(0xD84315, x - 9, -16, x + 9, -16, x + 6, 0, x - 6, 0); T(0x558B2F, 3, x, -16, hx, -H);
                        if (H > 50) { P(0x7CB342, x, -H * 0.4, x + 14, -H * 0.4 - 8, x + 4, -H * 0.4 + 2); P(0x7CB342, x, -H * 0.6, x - 14, -H * 0.6 - 6, x - 4, -H * 0.6 + 3); }
                        for (int i = 0; i < 12; i++) { double a = i * Math.PI / 6; D(0xFFD600, 1, hx + rr * 1.5 * Math.Cos(a), -H + rr * 1.5 * Math.Sin(a), rr * 0.6, rr * 0.6); }
                        D(0x6D4C41, 1, hx, -H, rr, rr);
                        if (phase < 0.4)
                        {
                            Point c = o.M1; R(0x43A047, c.X - 6, c.Y - 2, 9, 8); V(0x43A047, 2, Pt(c, 3, 0), Pt(c, 12, -6));
                            for (int i = 0; i < 4; i++) { double k = (phase * 10 + i / 4.0) % 1; D(0x4FC3F7, 1, c.X + 12 + (x - c.X - 12) * k, c.Y - 6 + (-18 - c.Y + 6) * k, 1, 1.6); }
                        }
                        break;
                    }
                case "tourpotier":
                    {
                        double hx = o.Hanche.X, hy = o.Hanche.Y, x = 34, h = 10 + 14 * K(phase / 0.8);
                        R(0x8D6E63, hx - 12, hy + 3, 18, 4); T(0x6D4C41, 3, hx - 3, hy + 7, hx - 3, 0);
                        R(0x546E7A, 26, -36, 16, 36); R(0x78909C, 16, -40, 36, 4);
                        P(0xBF7B52, x - 7, -40, x + 7, -40, x + 9, -40 - h * 0.5, x + 4, -40 - h, x - 4, -40 - h, x - 9, -40 - h * 0.5);
                        for (int i = 0; i < 3; i++) { double k = (phase * 6 + i / 3.0) % 1; T(0x8D5A3B, 1, x - 8 + 16 * k, -42 - h * 0.25, x - 8 + 16 * k, -40 - h * 0.75); }
                        break;
                    }
                // ------------------------------------------------ sport
                case "barresaut":
                    R(0x1E88E5, -64, -14, 110, 14); T(0x1565C0, 1.5, -64, -7, 46, -7);
                    T(0xECEFF1, 2.5, -40, 0, -40, -84); T(0xECEFF1, 2.5, 40, 0, 40, -84); T(0xFFB300, 2.5, -40, -72, 40, -72);
                    break;
                case "trouenun":
                    {
                        T(0xECEFF1, 1.6, 150, 0, 150, -44); P(0xE53935, 150, -44, 150, -34, 162, -39); D(0x1B5E20, 1, 150, -1, 6, 1.6);
                        Vector u = o.M1 - o.Cou; if (u.Length > 0.01) u.Normalize();
                        Point h = o.M1 + u * 54;
                        if (phase < 0.6) { V(0x9E9E9E, 2, o.M1, h); V(0x424242, 4, Pt(h, -2, 0), Pt(h, 5, 0)); }
                        else T(0x9E9E9E, 2, 10, -1, 60, -1);
                        if (phase < 0.31) { D(0xFFFFFF, 1, 58, -3.6, 2.6, 2.6); T(0xFFFFFF, 1.4, 58, -1, 58, 0); }
                        else if (phase < 0.55) { double k = (phase - 0.31) / 0.24; D(0xFFFFFF, 1, 58 + 92 * k, -3.6 - 150 * Math.Sin(Math.PI * k), 2.6, 2.6); }
                        break;
                    }
                case "bowlingcolle":
                    {
                        D(0x283593, 1, o.M1.X + 2, o.M1.Y + 4, 8, 8); D(0x0D1442, 1, o.M1.X, o.M1.Y + 1, 1.2, 1.2); D(0x0D1442, 1, o.M1.X + 3, o.M1.Y + 1, 1.2, 1.2);
                        double u = K((phase - 0.6) / 0.12);
                        for (int i = 0; i < 3; i++)
                        {
                            double x = 130 + 9 * i, a = u * (1.3 + 0.2 * i);
                            Point b = new Point(x, 0), t = new Point(x + 22 * Math.Sin(a), -22 * Math.Cos(a)), c = b + (t - b) * 0.6;
                            V(0xFFFFFF, 6, b, t); D(0xFFFFFF, 1, t.X, t.Y, 3, 3); V(0xE53935, 1.5, Pt(c, -2.5, 0), Pt(c, 2.5, 0));
                        }
                        break;
                    }
                // ------------------------------------------------ les petits malheurs de tous les jours
                case "portepousser":
                    {
                        double u = K((phase - 0.8) / 0.12), w = 30 - 22 * u;
                        R(0x37474F, 34, -132, 32, 132); P(0x8D6E63, 66 - w, -132 + 6 * u, 66, -132, 66, 0, 66 - w, -6 * u); R(0x6D4C41, 31, -135, 38, 3);
                        if (u < 0.5) { D(0xFFC107, 1, 38, -70, 2.2, 2.2); R(0xFAFAFA, 42, -100, 18, 12); P(0x1E88E5, 45, -96, 52, -96, 52, -99, 57, -94, 52, -89, 52, -92, 45, -92); }
                        break;
                    }
                case "savonnette":
                    {
                        double k = Math.Max(0, (phase - 0.3) / 0.25), x = 24 + 140 * Math.Min(1, k);
                        if (k < 1) { D(0xF8BBD0, 1, x, -2.5, 6, 2.5); D(0xFFFFFF, 0.8, x - 2, -3.5, 2, 0.8); }
                        if (phase > 0.28 && phase < 0.7) for (int i = 0; i < 4; i++) { double v = (phase * 3 + i / 4.0) % 1; Anneau(0xB3E5FC, 0.8, 20 + 14 * i, -8 - 30 * v, 2 + 2 * v); }
                        break;
                    }
                case "atchoum":
                    {
                        double u = (phase - 0.34) / 0.2;
                        if (u > 0 && u < 1)
                        {
                            Point c = tete + avant * (r * (1.8 + 2.5 * u));
                            for (int i = 0; i < 8; i++) { double a = -0.6 + 0.17 * i; D(0xE0F7FA, 0.8 * (1 - u), c.X + 12 * u * Math.Cos(a), c.Y + 12 * u * Math.Sin(a), 2 + 3 * u, 2 + 3 * u); }
                        }
                        break;
                    }
                case "busdepart":
                    {
                        double x = 64 + 300 * Math.Pow(K((phase - 0.36) / 0.5), 1.6), d = K((phase - 0.3) / 0.06);
                        if (x < 240)
                        {
                            R(0xFBC02D, x, -104, 150, 86); R(0xF57F17, x, -30, 150, 6);
                            for (int i = 0; i < 4; i++) R(0xB3E5FC, x + 30 + 30 * i, -94, 22, 24);
                            R(0x37474F, x + 4, -94, 20, 76); if (d > 0) R(0xF9A825, x + 4, -94, 20 * d + 0.1, 76);
                            foreach (double w in new[] { 30.0, 120 }) { D(0x263238, 1, x + w, -13, 13, 13); D(0x90A4AE, 1, x + w, -13, 5, 5); }
                            if (phase > 0.36) for (int i = 0; i < 3; i++) { double k = (phase * 4 + i / 3.0) % 1; D(0xB0BEC5, 0.6 * (1 - k), x - 6 - 30 * k, -16 - 10 * k, 4 + 6 * k, 4 + 6 * k); }
                        }
                        break;
                    }
                case "matelas":
                    {
                        double h = 2 + 12 * K((phase - 0.15) / 0.5), v = (phase - 0.64) / 0.08;
                        if (v > 0 && v < 1) h *= 1 - 0.3 * Math.Sin(Math.PI * v);
                        P(0x29B6F6, 22, -1, 24, -h, 120, -h, 122, -1); for (int i = 1; i < 6; i++) T(0x0288D1, 1, 24 + 16 * i, -1, 24 + 16 * i, -h + 1);
                        if (phase < 0.64) V(0x0288D1, 1.6, new Point(24, -h / 2), m);
                        break;
                    }
                case "valisepleine":
                    {
                        bool ouverte = phase > 0.84; double x = o.Hanche.X, y = ouverte ? -30 : Math.Min(-30, o.Hanche.Y + 4), zx = x + 44 - 30 * K((phase - 0.49) / 0.18);
                        R(0x6D4C41, x - 30, y, 74, -y); D(0x6D4C41, 1, x + 7, y + 1, 37, 4); T(0x4E342E, 2, x - 26, y + 10, x + 40, y + 10);
                        if (!ouverte)
                        {
                            for (int i = 0; i < 4; i++) if (x - 22 + 16 * i > zx || phase < 0.49) R(gaies[i], x - 22 + 16 * i, y - 4, 7, 4);
                            T(0xB0BEC5, 1.4, zx, y + 2, x + 44, y + 2); R(0xB0BEC5, zx - 2, y, 4, 5);
                        }
                        else
                        {
                            double k = (phase - 0.84) / 0.16;
                            P(0x5D4037, x - 30, y, x - 28, y - 70, x - 22, y - 70, x - 24, y);
                            for (int i = 0; i < 5; i++) R(gaies[i], x - 20 + 14 * i + 30 * k * (i - 2) / 2, y - 10 - 90 * k + 80 * k * k, 7, 4);
                        }
                        break;
                    }
                case "chips":
                    {
                        if (phase < 0.39) { P(0xE53935, o.M1.X, o.M1.Y - 9, o.M2.X, o.M2.Y - 9, o.M2.X, o.M2.Y + 7, o.M1.X, o.M1.Y + 7); D(0xFFEB3B, 1, m.X, m.Y - 1, 3, 3); }
                        else
                        {
                            R(0xE53935, o.M1.X - 2, o.M1.Y - 6, 4, 10); R(0xE53935, o.M2.X - 2, o.M2.Y - 6, 4, 10);
                            double t = (phase - 0.39) * 5.5;
                            for (int i = 0; i < 12; i++)
                            {
                                double a = -Math.PI / 2 + (i - 5.5) * 0.28, v = 50 + 9 * (i % 4);
                                D(0xFFCA28, 1, 24 + v * Math.Cos(a) * Math.Min(t, 1.2), Math.Min(-1.5, -70 + v * Math.Sin(a) * t + 70 * t * t), 3, 1.6);
                            }
                        }
                        if (phase > 0.7 && phase < 0.86) D(0xFFCA28, 1, o.M1.X + 1, o.M1.Y - 2, 3, 1.6);
                        break;
                    }
                case "commode":
                    {
                        R(0x8D6E63, 30, -50, 44, 50); for (int i = 1; i < 3; i++) T(0x5D4037, 1.5, 32, -50 + 16.6 * i, 72, -50 + 16.6 * i);
                        for (int i = 0; i < 3; i++) D(0xFFD54F, 1, 52, -42 + 16.6 * i, 1.8, 1.8);
                        double u = (phase - 0.29) / 0.12;
                        if (u > 0 && u < 1) for (int i = 0; i < 6; i++) { double a = i * 1.047; T(0xFFEB3B, 1.5, 28 + 4 * Math.Cos(a), -5 + 4 * Math.Sin(a), 28 + (5 + 6 * u) * Math.Cos(a), -5 + (5 + 6 * u) * Math.Sin(a)); }
                        if (phase > 0.3 && phase < 0.75) aussi("exclam");
                        break;
                    }
                case "tartine":
                    {
                        Action<Point, double> Pain = (p, ang) =>
                        {
                            double co = Math.Cos(ang), si = Math.Sin(ang);
                            Func<double, double, Point> Xy = (dx, dy) => e(new Point(p.X + dx * co - dy * si, p.Y + dx * si + dy * co));
                            Forme(dc, Teinte(0xD7A15A), bord, Xy(-6, -1.5), Xy(6, -1.5), Xy(6, 1.5), Xy(-6, 1.5));
                            Forme(dc, Teinte(0xC62828), null, Xy(-5.5, -1.5), Xy(5.5, -1.5), Xy(5.5, -3), Xy(-5.5, -3));
                        };
                        if (phase < 0.34) { Pain(Pt(o.M2, 2, -2), 0); V(0x9E9E9E, 1.5, o.M1, o.M1 + av * 9); }
                        else if (phase < 0.45) Pain(Pt(o.M1, 2, -2), 0);
                        else { double k = K((phase - 0.45) / 0.17); Pain(new Point(o.M1.X + 4 + (34 - o.M1.X - 4) * k, -68 + 65 * k * k), Math.PI * k); }
                        break;
                    }
                case "brique":
                    {
                        R(0xE53935, 6, -6, 11, 6); R(0xE53935, 7.5, -8, 3, 2); R(0xE53935, 12.5, -8, 3, 2);
                        double u = (phase - 0.27) / 0.12;
                        if (u > 0 && u < 1) for (int i = 0; i < 6; i++) { double a = i * 1.047; T(0xFFEB3B, 1.5, 12 + 4 * Math.Cos(a), -10 + 4 * Math.Sin(a), 12 + (5 + 6 * u) * Math.Cos(a), -10 + (5 + 6 * u) * Math.Sin(a)); }
                        if (phase > 0.3 && phase < 0.8) aussi("exclam");
                        break;
                    }
                case "soda":
                    {
                        Point c = o.M1; double u = (phase - 0.4) / 0.22;
                        R(0xC62828, c.X - 2.5, c.Y - 9, 5, 10); R(0xB0BEC5, c.X - 2.5, c.Y - 10, 5, 1.5);
                        if (u > 0 && u < 1) for (int i = 0; i < 10; i++) { double k = (u * 2 + i / 10.0) % 1; Point p = Pt(c, 0, -10) + (tete - Pt(c, 0, -10)) * k; D(0xFFF8E1, 0.9, p.X + 3 * Math.Sin(i * 2.1), p.Y - 10 * Math.Sin(Math.PI * k), 2.4, 2.4); }
                        if (phase > 0.62) for (int i = 0; i < 3; i++) { double k = (phase * 5 + i / 3.0) % 1; D(0xFFF8E1, 0.9, tete.X - 8 + 8 * i, tete.Y + 4 + 26 * k, 1.4, 2.2); }
                        break;
                    }
                case "plumespaon":
                    {
                        Point c = Pt(o.Hanche, -8, -6); double l = 62 + 5 * Math.Sin(8 * f);
                        for (int i = 0; i <= 10; i++)
                        {
                            double a = (-110 + 12 * i) * Math.PI / 180; Point t = Pt(c, l * Math.Sin(a), -l * Math.Cos(a));
                            V(0x2E7D32, 1.4, c, t); D(0x00897B, 1, t.X, t.Y, 6, 6); D(0x1565C0, 1, t.X, t.Y, 3.4, 3.4); D(0xFFB300, 1, t.X, t.Y, 1.4, 1.4);
                        }
                        break;
                    }
                // ------------------------------------------------ en route
                case "scooterpizza":
                    {
                        double hx = o.Hanche.X, hy = o.Hanche.Y;
                        foreach (double x in new[] { -26.0, 40 }) { D(0x263238, 1, x, -9, 9, 9); D(0xB0BEC5, 1, x, -9, 3.5, 3.5); T(0x263238, 1.4, x - 5 * Math.Cos(4 * f), -9 - 5 * Math.Sin(4 * f), x + 5 * Math.Cos(4 * f), -9 + 5 * Math.Sin(4 * f)); }
                        P(0xE53935, -34, -12, 34, -12, 38, -20, 24, -18, -4, -18, -14, hy + 8, -34, hy + 6);
                        R(0x212121, hx - 20, hy + 2, 26, 6); T(0xB71C1C, 3.5, 36, -14, m.X + 3, m.Y + 2); T(0x212121, 3, m.X - 3, m.Y, m.X + 6, m.Y - 2);
                        R(0xFAFAFA, -44, hy - 6, 22, 7); R(0xFAFAFA, -44, hy - 13, 22, 7); T(0xE53935, 1.4, -40, hy - 9.5, -26, hy - 9.5);
                        for (int i = 0; i < 3; i++) { double k = (phase * 5 + i / 3.0) % 1; D(0xB0BEC5, 0.5 * (1 - k), -36 - 30 * k, -12 - 4 * k, 3 + 5 * k, 3 + 5 * k); }
                        break;
                    }
                case "soucoupepilote":
                    {
                        double y = Math.Max(o.P1.Y, o.P2.Y) + 3, x = o.Hanche.X;
                        if (y < -10) Forme(dc, Teinte(0xFFF59D, 0.25), null, e(new Point(x - 22, y + 6)), e(new Point(x + 22, y + 6)), e(new Point(x + 40, 0)), e(new Point(x - 40, 0)));
                        D(0xB3E5FC, 0.35, x, y - 56, 28, 58); D(0x78909C, 1, x, y + 3, 50, 9); D(0xB0BEC5, 1, x, y, 44, 5);
                        for (int i = 0; i < 6; i++) D(Math.Sin(10 * f + i) > 0 ? 0xFFEB3B : 0xE53935, 1, x - 37 + 15 * i, y + 4, 2.4, 2.4);
                        break;
                    }
                // ------------------------------------------------ à deux
                case "oreillerplumes": case "oreiller":
                    {
                        Point c = o.M1 + av * 9;
                        Forme(dc, Teinte(0xFAFAFA), bord, e(c + av * 9 + n * 6), e(c + av * 9 - n * 6), e(c - av * 9 - n * 6), e(c - av * 9 + n * 6));
                        if (objet == "oreillerplumes")
                        {
                            double[] coups = { 0.13, 0.31, 0.48, 0.66 };
                            for (int j = 0; j < 4; j++)
                            {
                                double k = (phase - coups[j]) / 0.3, x0 = j % 2 == 0 ? 60 : 18;
                                if (k > 0 && k < 1) for (int i = 0; i < 5; i++) D(0xFFFFFF, 0.9 * (1 - k), x0 + 10 * Math.Sin(i * 2.3 + k * 6) + 6 * i - 12, -96 + 50 * k + 6 * Math.Cos(i * 1.7), 2.6, 1.2);
                            }
                        }
                        break;
                    }
                case "badmintonduo":
                    {
                        aussi("raquette");
                        T(0xECEFF1, 2, 80, 0, 80, -88); R(0xFAFAFA, 78.5, -88, 3, 22);
                        double[] tk = { 0.09, 0.28, 0.46, 0.65, 0.80, 0.87 };
                        Point[] pk = { new Point(30, -104), new Point(130, -104), new Point(30, -104), new Point(130, -104), new Point(30, -112), new Point(150, -2) };
                        Point v;
                        if (phase < tk[0]) v = Pt(o.M2, 2, -4);
                        else if (phase >= tk[5]) v = pk[5];
                        else
                        {
                            int j = 0; while (phase >= tk[j + 1]) j++;
                            double k = (phase - tk[j]) / (tk[j + 1] - tk[j]);
                            v = pk[j] + (pk[j + 1] - pk[j]) * k + new Vector(0, -(j == 4 ? 0 : 70) * Math.Sin(Math.PI * k));
                        }
                        D(0xFFFFFF, 1, v.X, v.Y, 2, 2); P(0xFAFAFA, v.X - 1, v.Y - 2, v.X - 1, v.Y + 2, v.X - 7, v.Y + 4, v.X - 7, v.Y - 4);
                        break;
                    }
                case "frisbeeduo": case "frisbeemain":
                    {
                        Point v = Pt(o.M1, 2, -1); bool vu = true;
                        if (objet == "frisbeemain") vu = phase >= 0.354 && phase < 0.479;
                        else if (phase >= 0.146 && phase < 0.354) { double k = (phase - 0.146) / 0.208; v = new Point(42 + 72 * k, -81 - 6 * k - 26 * Math.Sin(Math.PI * k)); }
                        else if (phase >= 0.354 && phase < 0.479) vu = false;
                        else if (phase >= 0.479 && phase < 0.604) { double k = (phase - 0.479) / 0.125; v = new Point(108 - 74 * k, -81 - 62 * k - 20 * Math.Sin(Math.PI * k)); }
                        if (vu) { D(0xFF5722, 1, v.X, v.Y, 8, 2.2); D(0xFF8A65, 1, v.X, v.Y - 0.8, 5, 1); }
                        break;
                    }
                case "pizzaduo": case "pizzamoitie":
                    {
                        Point c = o.M1; double l = phase < 0.61 ? 12 : 10;
                        if (objet == "pizzaduo") P(0xFFCA28, c.X, c.Y - 5, c.X + l, c.Y - 1, c.X + l, c.Y + 1, c.X, c.Y + 5);
                        else { P(0xFFCA28, c.X, c.Y - 5, c.X + l, c.Y - 4, c.X + l, c.Y + 4, c.X, c.Y + 5); T(0xD84315, 3, c.X, c.Y - 5, c.X, c.Y + 5); }
                        D(0xC62828, 1, c.X + 4, c.Y - 1.5, 1.6, 1.6); D(0xC62828, 1, c.X + 7, c.Y + 1.5, 1.4, 1.4);
                        if (phase < 0.61 && 45 - c.X - l > 0.5) for (int i = -1; i <= 1; i++) T(0xFFE082, 1, c.X + l, c.Y + 1.5 * i, 45, c.Y + 1.5 * i + Math.Sin(f * 6 + i));
                        break;
                    }
                default: return Suite4(dc, objet, o, e, s, phase, couleur, epaisseur);
            }
            return true;
        }

        // vingt-septième fournée
        static bool Suite4(DrawingContext dc, string objet, Dessin.Os o, Func<Point, Point> e, double s, double phase, Color couleur, double epaisseur)
        {
            double f = 2 * Math.PI * phase;
            Pen bord = Dessin.Plume(Color.FromArgb(150, 20, 20, 30), Math.Max(1, epaisseur * 0.18));
            Vector av = o.M1 - o.C1, av2 = o.M2 - o.C2, haut = o.Tete - o.Cou, dos = o.Cou - o.Hanche;
            if (av.Length > 0.01) av.Normalize();
            if (av2.Length > 0.01) av2.Normalize();
            if (haut.Length > 0.01) haut.Normalize();
            if (dos.Length > 0.01) dos.Normalize();
            Vector n = new Vector(-av.Y, av.X), avant = new Vector(-haut.Y, haut.X);
            Point m = Milieu(o.M1, o.M2), tete = o.Tete;
            double r = o.Rayon;
            double sens = e(new Point(1, 0)).X < e(new Point(0, 0)).X ? -1 : 1;      // tourné vers la gauche : ce qui se lit ne doit pas être à l'envers
            Func<double, double, Point> q = (a, h) => e(tete + avant * (a * r) + haut * (h * r));
            Action<string> aussi = autre => Dessin.Objet(dc, autre, o, e, s, phase, couleur, epaisseur);
            Action<int, double, double, double, double, double> T = (c, g, x1, y1, x2, y2) => dc.DrawLine(Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(new Point(x1, y1)), e(new Point(x2, y2)));
            Action<int, double, Point, Point> V = (c, g, a, b) => dc.DrawLine(Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(a), e(b));
            Action<int, double, double, double, double, double> D = (c, op, x, y, rx, ry) => dc.DrawEllipse(Pinceau(c, op), null, e(new Point(x, y)), Math.Abs(rx) * s, Math.Abs(ry) * s);
            Action<int, double, double, double, double> R = (c, x, y, w, h) => dc.DrawRectangle(Pinceau(c), bord, new Rect(e(new Point(x, y)), e(new Point(x + w, y + h))));
            Polygone P = (c, xy) => { var pts = new Point[xy.Length / 2]; for (int i = 0; i < pts.Length; i++) pts[i] = e(new Point(xy[2 * i], xy[2 * i + 1])); Forme(dc, Teinte(c), bord, pts); };
            Action<int, double, double, double> Dome = (c, x, rx, ry) =>
            {
                var pts = new Point[17];
                for (int i = 0; i < 17; i++) pts[i] = e(new Point(x - rx * Math.Cos(Math.PI * i / 16), -ry * Math.Sin(Math.PI * i / 16)));
                Forme(dc, Teinte(c), bord, pts);
            };
            Func<double, double> K = u => { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); };
            int[] gaies = { 0xE53935, 0xFFB300, 0x43A047, 0x1E88E5, 0x8E24AA };
            Action<int, double, double, double, double> Anneau = (c, g, x, y, rr) => dc.DrawEllipse(null, Dessin.Plume(Teinte(c), Math.Max(1.1, g * s)), e(new Point(x, y)), rr * s, rr * s);
            Func<string, double, int, FormattedText> Ecrit = (texte, taille, c) => new FormattedText(texte, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), taille, Pinceau(c));
            Point bouche = tete + avant * (0.6 * r) - haut * (0.4 * r);      // la bouche, à peu près
            Func<Point, double, double, Point> Pt = (p, dx, dy) => new Point(p.X + dx, p.Y + dy);
            Action<int, Point, Vector, double, double> Ovale = (c, p, u, a, b) =>
            {
                if (u.Length < 0.01) u = new Vector(1, 0); else u.Normalize();
                Vector w = new Vector(-u.Y, u.X); var pts = new Point[16];
                for (int i = 0; i < 16; i++) { double t = 2 * Math.PI * i / 16; pts[i] = e(p + u * (a * Math.Cos(t)) + w * (b * Math.Sin(t))); }
                Forme(dc, Teinte(c), bord, pts);
            };
            Func<Point, Point, double, Point> Vers = (a, b, k) => new Point(a.X + (b.X - a.X) * k, a.Y + (b.Y - a.Y) * k);
            Func<Point, Point, double, double, Point> Cloche = (a, b, h, k) => new Point(a.X + (b.X - a.X) * k, a.Y + (b.Y - a.Y) * k - 4 * h * k * (1 - k));
            Action<double, double> Chaise = (x, d) =>
            {
                T(0x8D6E63, 5, x, -30, x + 32 * d, -30); T(0x8D6E63, 4, x, -30, x - 4 * d, -68);
                T(0x8D6E63, 4, x + 3 * d, -30, x + 1 * d, 0); T(0x8D6E63, 4, x + 29 * d, -30, x + 31 * d, 0);
            };
            Action<Point, double, int, double> Etoile = (c, rr, coul, g) => { for (int i = 0; i < 4; i++) { double a = i * Math.PI / 4; T(coul, g, c.X - rr * Math.Cos(a), c.Y - rr * Math.Sin(a), c.X + rr * Math.Cos(a), c.Y + rr * Math.Sin(a)); } };
            switch (objet)
            {
                // ------------------------------------------------ vingt-septième fournée : combat, acrobaties
                case "mousquetaire":
                    {
                        Point b = o.M1 + av * 40; V(0xCFD8DC, 2.2, o.M1 - av * 3, b); V(0xFFC107, 3, o.M1 + n * 5, o.M1 - n * 5);
                        Point c = phase > 0.13 && phase < 0.53 ? Pt(o.M2, 2, -6) : tete + haut * (r * 0.95);
                        T(0x3E2723, 3.6, c.X - 15, c.Y, c.X + 15, c.Y); D(0x4E342E, 1, c.X, c.Y - 5, 9, 6);
                        P(0xFFFFFF, c.X - 2, c.Y - 9, c.X - 24, c.Y - 22 + 3 * Math.Sin(3 * f), c.X - 12, c.Y - 6);
                        break;
                    }
                case "viking":
                    {
                        Point b = o.M1 + av * 32; V(0x6D4C41, 3.4, o.M1 - av * 8, b + av * 4);
                        Forme(dc, Teinte(0xB0BEC5), bord, e(b - av * 7), e(b - av * 9 + n * 13), e(b + av * 4 + n * 15), e(b + av * 4));
                        var pts = new Point[9];
                        for (int i = 0; i < 9; i++) { double a = Math.PI * i / 8; pts[i] = e(tete + avant * (-Math.Cos(a) * r * 1.12) + haut * (Math.Sin(a) * r * 1.05 + r * 0.1)); }
                        Forme(dc, Teinte(0x90A4AE), bord, pts);
                        foreach (double c in new[] { -1.0, 1.0 })
                            Forme(dc, Teinte(0xFFF8E1), bord, e(tete + avant * (c * r * 0.55) + haut * (r * 0.3)), e(tete + avant * (c * r * 1.15) + haut * (r * 0.2)), e(tete + avant * (c * r * 1.75) + haut * (r * 1.55)), e(tete + avant * (c * r * 0.95) + haut * (r * 0.95)));
                        break;
                    }
                case "gladiateur":
                    {
                        Point b = o.M1 + av * 22; V(0xCFD8DC, 4, o.M1, b); V(0xCFD8DC, 2, b, b + av * 5); V(0x8D6E63, 3.4, o.M1 - av * 6, o.M1); V(0xFFC107, 2.6, o.M1 + n * 5, o.M1 - n * 5);
                        D(0xB71C1C, 1, o.M2.X, o.M2.Y, 13, 13); Anneau(0xFFC107, 2.2, o.M2.X, o.M2.Y, 13); D(0xFFC107, 1, o.M2.X, o.M2.Y, 3.4, 3.4);
                        var pts = new Point[9];
                        for (int i = 0; i < 9; i++) { double a = Math.PI * i / 8; pts[i] = e(tete + avant * (-Math.Cos(a) * r * 1.1) + haut * (Math.Sin(a) * r * 1.02 + r * 0.05)); }
                        Forme(dc, Teinte(0xFFB300), bord, pts);
                        Forme(dc, Teinte(0xD32F2F), bord, e(tete + avant * (-r * 0.9) + haut * (r * 0.95)), e(tete + avant * (-r * 0.5) + haut * (r * 1.7)), e(tete + avant * (r * 0.5) + haut * (r * 1.75)), e(tete + avant * (r * 0.7) + haut * (r * 1.0)));
                        break;
                    }
                case "samourai":
                    {
                        V(0x212121, 3.6, o.M1 - av * 8, o.M1 + av * 4); V(0xFFC107, 4, o.M1 + av * 4 + n * 3, o.M1 + av * 4 - n * 3); V(0xECEFF1, 2.4, o.M1 + av * 4, o.M1 + av * 46);
                        if (phase < 0.26) D(0xE53935, 1, o.M2.X + 2, o.M2.Y - 4, 4.5, 4.5);
                        else if (phase < 0.52)
                        {
                            double k = (phase - 0.26) / 0.26;
                            D(0xE53935, 1, 19 + 17 * k, -115 + 15 * k - 230 * k * (1 - k), 4.5, 4.5); T(0x5D4037, 1.2, 19 + 17 * k, -119 + 15 * k - 230 * k * (1 - k), 20 + 17 * k, -122 + 15 * k - 230 * k * (1 - k));
                        }
                        else
                        {
                            double k = Math.Min(1, (phase - 0.52) / 0.16), y = -100 + 96 * k * k;
                            foreach (double c in new[] { -1.0, 1.0 }) { double x = 36 + c * (2 + 7 * k); D(0xE53935, 1, x, y, 3, 4.5); D(0xFFF9C4, 1, x - c * 1.6, y, 1.3, 4); }
                            if (phase < 0.6) T(0xFFFFFF, 1.6, 22, -128, 50, -74);
                        }
                        break;
                    }
                case "poteau":
                    T(0x78909C, 5, 24, 0, 24, -150); T(0x546E7A, 10, 24, 0, 24, -5); D(0x546E7A, 1, 24, -151, 3.5, 2.5);
                    break;
                case "lasers":
                    foreach (double[] l in new[] { new double[] { 10, -66, 30 }, new double[] { 28, -16, 44 }, new double[] { 38, -80, 58 } })
                    {
                        double c = 0.6 + 0.4 * Math.Sin(9 * f + l[0]);
                        dc.DrawLine(Dessin.Plume(Color.FromArgb((byte)(90 * c), 0xFF, 0x52, 0x52), 6 * s), e(new Point(l[0], l[1])), e(new Point(l[2], l[1])));
                        T(0xFF1744, 1.6, l[0], l[1], l[2], l[1]); D(0x37474F, 1, l[0], l[1], 2.2, 2.2); D(0x37474F, 1, l[2], l[1], 2.2, 2.2);
                    }
                    break;

                // ------------------------------------------------ vingt-septième fournée : sport
                case "chistera":
                    {
                        Vector w = new Vector(av.Y, -av.X);
                        Point p1 = o.M1 + av * 10 + w * 3, p2 = o.M1 + av * 20 + w * 8, p3 = o.M1 + av * 27 + w * 15;
                        V(0xA1887F, 5, o.M1, p1); V(0xA1887F, 5, p1, p2); V(0xA1887F, 4, p2, p3); V(0x6D4C41, 1.2, p1, p2);
                        if (phase < 0.55) D(0xF5F5F5, 1, p2.X - w.X * 3, p2.Y - w.Y * 3, 3.2, 3.2);
                        else
                        {
                            double k = (phase - 0.55) / 0.45, x = 30 + 260 * k, y = k < 0.55 ? -120 + 220 * k : 1 - 60 * Math.Sin(Math.PI * (k - 0.55) / 0.45);
                            D(0xF5F5F5, 1, x, Math.Min(-3, y), 3.2, 3.2);
                        }
                        break;
                    }
                case "ovale":
                    {
                        Point c; Vector u;
                        if (phase < 0.53) { c = Pt(o.M1, av.X * 4, av.Y * 4 - 2); u = av; }
                        else { double k = (phase - 0.53) / 0.47; c = new Point(30 + 330 * k, -106 - 160 * k + 260 * k * k); u = new Vector(1, -0.6 + 1.2 * k); }
                        Ovale(0x8D4E2A, c, u, 8, 5);
                        if (u.Length > 0.01) u.Normalize(); V(0xFFFFFF, 1.3, c - u * 3, c + u * 3);
                        break;
                    }
                case "ovaletouchdown":
                    if (phase < 0.5) Ovale(0x8D4E2A, Pt(o.M1, av.X * 4, av.Y * 4 - 2), av, 8, 5);
                    else
                    {
                        double k = (phase - 0.5) / 0.5, h = 34 * Math.Abs(Math.Sin(3 * Math.PI * k)) * (1 - k);
                        Ovale(0x8D4E2A, new Point(56 + 40 * k, -5 - h), new Vector(Math.Cos(12 * k), Math.Sin(12 * k)), 8, 5);
                    }
                    break;
                case "piscine": case "waterpolo":
                    {
                        double y = objet == "piscine" ? -78 : -48;
                        Forme(dc, Teinte(0x29B6F6, 0.38), null, e(new Point(-80, y)), e(new Point(80, y)), e(new Point(80, 0)), e(new Point(-80, 0)));
                        for (int i = 0; i < 16; i++) T(0xE1F5FE, 1.4, -80 + 10 * i, y + 1.5 * Math.Sin(2 * f + i), -75 + 10 * i, y + 1.5 * Math.Sin(2 * f + i + 1));
                        if (objet == "waterpolo")
                        {
                            Point c = phase < 0.55 ? Pt(o.M1, av.X * 5, av.Y * 5) : new Point(30 + 300 * (phase - 0.55), -140 + 120 * (phase - 0.55));
                            D(0xFFEB3B, 1, c.X, c.Y, 5, 5); T(0x1E88E5, 1.2, c.X - 5, c.Y, c.X + 5, c.Y); T(0x1E88E5, 1.2, c.X, c.Y - 5, c.X, c.Y + 5);
                        }
                        break;
                    }
                case "troncecossais":
                    {
                        Point a, b;
                        if (phase < 0.62) { a = Pt(m, 0, 8); b = Pt(m, 4, -104); }
                        else if (phase < 0.7)
                        {
                            double k = K((phase - 0.62) / 0.08), al = Math.PI * k; Point c = new Point(25 + 15 * k, -177 + 117 * k); Vector d = new Vector(Math.Sin(al), -Math.Cos(al));
                            a = c - d * 56; b = c + d * 56;
                        }
                        else if (phase < 0.75) { double th = Math.PI / 2 * K((phase - 0.7) / 0.05); b = new Point(40, -4); a = b + new Vector(Math.Sin(th), -Math.Cos(th)) * 112; }
                        else { b = new Point(40, -4); a = new Point(152, -4 - 3 * Math.Abs(Math.Sin(30 * (phase - 0.75))) * Math.Max(0, 1 - (phase - 0.75) * 10)); }
                        V(0x5D4037, 9, a, b); V(0x8D6E63, 5, a, b); D(0xA1887F, 1, a.X, a.Y, 4.5, 4.5);
                        break;
                    }
                case "medaille":
                    {
                        Point c = phase > 0.37 && phase < 0.85 ? Pt(o.M1, 3, -1) : Vers(o.Cou, o.Hanche, 0.42) + avant * 3;
                        V(0x1E88E5, 2.4, Pt(o.Cou, -3, 1), c); V(0xE53935, 2.4, Pt(o.Cou, 3, 1), c);
                        D(0xFFC107, 1, c.X, c.Y + 4, 5.5, 5.5); Anneau(0xFF8F00, 1.3, c.X, c.Y + 4, 5.5);
                        break;
                    }
                case "perchecassee":
                    {
                        Vector u = o.M1 - o.M2; if (u.Length > 0.01) u.Normalize(); else u = new Vector(1, 0);
                        Point bout = new Point(74, -2), h = o.M1.Y < o.M2.Y ? o.M1 : o.M2;
                        if (phase < 0.31) V(0xFFB300, 3.4, o.M2 - u * 10, o.M1 + u * 44);
                        else if (phase < 0.38) { Point mil = Vers(h, bout, 0.5) + new Vector(14, -6); V(0xFFB300, 3.4, h, mil); V(0xFFB300, 3.4, mil, bout); }
                        else
                        {
                            Vector v = bout - h; if (v.Length > 0.01) v.Normalize(); V(0xFFB300, 3.4, h, h + v * 22);
                            double k = K((phase - 0.38) / 0.1); V(0xFFB300, 3.4, bout, Vers(new Point(60, -60), new Point(118, -3), k));
                            if (phase < 0.46) for (int i = 0; i < 5; i++) T(0xFFE082, 1.4, 60, -60, 60 + 10 * Math.Cos(i * 1.3), -60 + 10 * Math.Sin(i * 1.3));
                        }
                        break;
                    }
                case "echarpefoot":
                    if (phase < 0.62)
                    {
                        Point a = o.M1;
                        for (int i = 1; i <= 8; i++) { double an = 14 * f - 0.25 * i; Point b = Pt(o.M1, 4.5 * i * Math.Cos(an), 4.5 * i * Math.Sin(an) * 0.6); V(i % 2 == 0 ? 0xE53935 : 0xFFFFFF, 5.5, a, b); a = b; }
                    }
                    else
                    {
                        Point a = o.M2;
                        for (int i = 1; i <= 8; i++) { Point b = Vers(o.M2, o.M1, i / 8.0); b.Y += 2 * Math.Sin(Math.PI * i / 8.0); V(i % 2 == 0 ? 0xE53935 : 0xFFFFFF, 6, a, b); a = b; }
                        V(0xE53935, 2, o.M2, Pt(o.M2, -2, 10)); V(0xE53935, 2, o.M1, Pt(o.M1, 2, 10));
                    }
                    break;
                case "elastiquechaises":
                    {
                        Chaise(-26, -1); Chaise(46, 1);
                        var pts = new List<Point> { new Point(-24, -14), new Point(44, -14) };
                        foreach (Point p in new[] { o.P1, o.P2 }) if (p.Y > -16 && p.X > -20 && p.X < 40) pts.Add(new Point(p.X, Math.Max(-14, p.Y - 1)));
                        pts.Sort((a, b) => a.X.CompareTo(b.X));
                        for (int i = 1; i < pts.Count; i++) V(0xF06292, 1.6, pts[i - 1], pts[i]);
                        break;
                    }

                // ------------------------------------------------ vingt-septième fournée : vie quotidienne
                case "oignons":
                    {
                        T(0x8D6E63, 4, 16, -52, 60, -52); T(0x6D4C41, 3.5, 20, -52, 20, 0); T(0x6D4C41, 3.5, 56, -52, 56, 0);
                        R(0xD7A86E, 22, -57, 26, 4);
                        int coupes = (int)Math.Min(6, phase * 18);
                        for (int i = 0; i < coupes; i++) D(0xF3E5F5, 1, 38 - 2.6 * i, -59.5, 1.3, 2.2);
                        D(0xCE93D8, 1, 43, -61.5, 4.5, 4);
                        V(0xCFD8DC, 2.6, o.M1, o.M1 + av * 11); V(0x5D4037, 3.2, o.M1 - av * 5, o.M1);
                        if (phase > 0.25) aussi("pleurs");
                        break;
                    }
                case "plumeau":
                    {
                        Point b = o.M1 + av * 16; V(0x8D6E63, 2.4, o.M1 - av * 3, b);
                        for (int i = 0; i < 9; i++) { double a = -0.9 + 0.22 * i; Vector d = av * Math.Cos(a) + n * Math.Sin(a); V(i % 3 == 0 ? 0xFFB300 : (i % 3 == 1 ? 0xE65100 : 0x4E342E), 3, b, b + d * (11 + 2 * Math.Sin(6 * f + i))); }
                        if (phase > 0.78 && phase < 0.9) { double k = (phase - 0.78) / 0.12; Point c = tete + avant * (r * (1.6 + 2 * k)); for (int i = 0; i < 6; i++) D(0xBDBDBD, 0.8 * (1 - k), c.X + 10 * k * Math.Cos(i), c.Y + 10 * k * Math.Sin(i), 2 + 2 * k, 2 + 2 * k); }
                        break;
                    }
                case "placard":
                    {
                        R(0x8D6E63, 36, -112, 34, 112); R(0x4E342E, 39, -108, 28, 104); T(0x8D6E63, 2, 39, -74, 67, -74); T(0x8D6E63, 2, 39, -40, 67, -40);
                        if (phase < 0.55) { R(0xA1887F, 37, -110, 32, 108); D(0xFFC107, 1, 40, -56, 1.6, 1.6); }
                        else
                        {
                            P(0xA1887F, 36, -110, 24, -104, 24, -6, 36, 0);
                            double k = K((phase - 0.55) / 0.15);
                            double[,] b = { { 44, -90, 6, -6 }, { 56, -70, 24, -5 }, { 48, -40, -10, -4 }, { 60, -95, 14, -14 }, { 52, -20, 34, -4 } };
                            for (int i = 0; i < 5; i++)
                            {
                                double x = b[i, 0] + (b[i, 2] - b[i, 0]) * k, y = b[i, 1] + (b[i, 3] - b[i, 1]) * k - 30 * Math.Sin(Math.PI * k);
                                if (i == 0) R(0xFFCC80, x - 6, y - 6, 12, 10);
                                else if (i == 1) D(0xE53935, 1, x, y, 5, 5);
                                else if (i == 2) R(0x90CAF9, x - 8, y - 4, 16, 6);
                                else if (i == 3) D(0x7E57C2, 1, x, y, 7, 4);
                                else R(0xA5D6A7, x - 5, y - 8, 10, 10);
                            }
                        }
                        break;
                    }
                case "draphousse":
                    {
                        double w = Math.Sin(3 * f), z = Math.Cos(5 * f);
                        Point c = Pt(m, 0, 12);
                        Forme(dc, Teinte(0xE1F5FE), bord, e(o.M2), e(Pt(m, 2 * z, -5 + 3 * w)), e(o.M1), e(Pt(c, 16, 1 + 3 * z)), e(Pt(c, 10, 15 + 4 * w)), e(Pt(c, -2, 11 + 2 * z)), e(Pt(c, -8, 19 + 3 * z)), e(Pt(c, -16, 4 - 2 * w)));
                        V(0x81D4FA, 1.3, Pt(c, -9, 2), Pt(c, 3, 8 + 2 * w)); V(0x81D4FA, 1.3, Pt(c, 4, -2), Pt(c, 11, 9)); V(0x81D4FA, 1.3, Pt(c, -4, 12), Pt(c, -9, 16));
                        break;
                    }
                case "nappe":
                    {
                        T(0x6D4C41, 4, 26, -52, 76, -52); T(0x5D4037, 3.5, 30, -52, 30, 0); T(0x5D4037, 3.5, 72, -52, 72, 0);
                        double tr = phase > 0.45 && phase < 0.62 ? 12 * Math.Sin(60 * f) * (0.62 - phase) : 0;
                        if (phase < 0.45) Forme(dc, Teinte(0xEF5350), bord, e(new Point(24, -55)), e(new Point(78, -55)), e(new Point(78, -40)), e(new Point(75, -53)), e(new Point(27, -53)), e(new Point(24, -40)));
                        else { double v = Math.Sin(4 * f); Forme(dc, Teinte(0xEF5350), bord, e(o.M1), e(Pt(o.M1, -14, 6 + 3 * v)), e(Pt(o.M1, -24 + 4 * v, 30)), e(Pt(o.M1, -6, 36)), e(Pt(o.M1, 4, 20))); }
                        D(0xFFFFFF, 1, 42 + tr, -56.5, 7, 1.6); D(0xFFFFFF, 1, 62 + tr, -56.5, 7, 1.6); R(0xB3E5FC, 49 + tr, -66, 5, 9);
                        P(0x81C784, 68, -55, 74, -55, 72, -66, 70, -66); D(0xE91E63, 1, 71, -70, 3, 3);
                        break;
                    }
                case "bonhommeneige":
                    {
                        double x = 50, r1 = 4 + 12 * K((phase - 0.08) / 0.27);
                        D(0xFAFAFA, 1, x, -r1, r1, r1); Anneau(0xB0BEC5, 1, x, -r1, r1);
                        if (phase > 0.43) { double r2 = 4 + 7 * K((phase - 0.43) / 0.12); D(0xFAFAFA, 1, x, -30 - r2, r2, r2); Anneau(0xB0BEC5, 1, x, -30 - r2, r2); }
                        if (phase > 0.6) { double r3 = 3 + 5 * K((phase - 0.6) / 0.1); D(0xFAFAFA, 1, x, -50 - r3, r3, r3); Anneau(0xB0BEC5, 1, x, -50 - r3, r3); }
                        if (phase > 0.72) { D(0x212121, 1, x - 3, -60, 1, 1); D(0x212121, 1, x - 3, -56, 1, 1); P(0xFF9800, x - 6, -58.5, x - 15, -57, x - 6, -56); D(0x212121, 1, x - 4, -44, 1, 1); D(0x212121, 1, x - 4, -38, 1, 1); }
                        if (phase > 0.78) { T(0x6D4C41, 1.6, x - 8, -42, x - 20, -50); T(0x6D4C41, 1.6, x + 8, -42, x + 20, -52); }
                        if (phase > 0.84) { R(0x212121, x - 6, -75, 12, 10); T(0x212121, 2.4, x - 9, -65, x + 9, -65); }
                        break;
                    }
                case "neigesol":
                    {
                        Forme(dc, Teinte(0xFAFAFA), bord, e(new Point(-70, 0)), e(new Point(-60, -4)), e(new Point(40, -4)), e(new Point(50, 0)));
                        if (phase > 0.25) D(0xB3E5FC, 0.7 * Math.Min(1, (phase - 0.25) / 0.2), -26, -5, 26, 3);
                        for (int i = 0; i < 10; i++) { double y = -150 + ((phase * 1.5 + i * 0.37) % 1) * 146; D(0xFFFFFF, 0.95, -60 + 13 * i + 4 * Math.Sin(3 * f + i), y, 1.6, 1.6); Anneau(0xB0BEC5, 0.6, -60 + 13 * i + 4 * Math.Sin(3 * f + i), y, 1.6); }
                        break;
                    }
                case "verglas":
                    Forme(dc, Teinte(0xB3E5FC, 0.85), bord, e(new Point(-14, 0)), e(new Point(-8, -3)), e(new Point(48, -3)), e(new Point(56, 0)));
                    T(0xFFFFFF, 1.4, 0, -1.5, 10, -1.5); T(0xFFFFFF, 1.4, 22, -1.5, 30, -1.5);
                    break;
                case "cocotier":
                    {
                        for (int i = 0; i < 10; i++) { double y0 = -20 * i, y1 = -20 * (i + 1); T(i % 2 == 0 ? 0x8D6E63 : 0x795548, 7, 24 + Math.Max(0, -y0 - 150) * 0.5, y0, 24 + Math.Max(0, -y1 - 150) * 0.5, y1); }
                        Point h = new Point(49, -200);
                        for (int i = 0; i < 6; i++) { double a = -2.9 + 0.95 * i; Point b = Pt(h, 34 * Math.Cos(a), 4 + 18 * Math.Sin(a) + 12); Point mi = Pt(Vers(h, b, 0.5), 0, -7); V(0x43A047, 4, h, mi); V(0x43A047, 4, mi, b); }
                        Point c = Pt(h, -4, 7);
                        if (phase > 0.84) c = phase < 0.9 ? Vers(c, Pt(tete, 0, -r - 4), (phase - 0.84) / 0.06 * ((phase - 0.84) / 0.06)) : Cloche(Pt(tete, 0, -r - 4), new Point(40, -5), 14, K((phase - 0.9) / 0.1));
                        D(0x5D4037, 1, c.X, c.Y, 5, 5); D(0x5D4037, 1, h.X + 5, h.Y + 8, 4.5, 4.5);
                        if (phase > 0.9 && phase < 0.98) Etoile(Pt(tete, 0, -r - 6), 6, 0xFFEB3B, 1.4);
                        break;
                    }
                case "tasfeuilles":
                    {
                        double ap = phase > 0.42 ? K((phase - 0.42) / 0.2) : 0;
                        int[] c = { 0xD84315, 0xF9A825, 0xEF6C00, 0x8D6E63 };
                        Dome(0xE65100, 57, 19, 14 - 6 * ap);
                        for (int i = 0; i < 12; i++) D(c[i % 4], 1, 42 + 3 * i, -3 - (8 - 6 * ap) * Math.Sin(Math.PI * i / 11.0) - (i % 3), 3.2, 2);
                        if (phase > 0.42 && phase < 0.9)
                            for (int i = 0; i < 14; i++)
                            {
                                double k = (phase - 0.42) / 0.48, a = -Math.PI / 2 + (i - 6.5) * 0.18, v = 120 + 12 * (i % 4);
                                D(c[i % 4], 1, 54 + Math.Cos(a) * v * k * 0.6 + 4 * Math.Sin(9 * f + i), Math.Min(-2, -10 + Math.Sin(a) * v * k + 160 * k * k), 3, 1.8);
                            }
                        break;
                    }
                case "ruban":
                    {
                        foreach (double x in new[] { 30.0, 66.0 }) { T(0xFFC107, 3, x, 0, x, -62); D(0xFFC107, 1, x, -63, 2.6, 2.6); T(0x5D4037, 6, x - 5, -1, x + 5, -1); }
                        if (phase < 0.5) { T(0xE53935, 3, 30, -60, 66, -60); P(0xE53935, 48, -60, 42, -65, 42, -55); P(0xE53935, 48, -60, 54, -65, 54, -55); }
                        else { double k = K((phase - 0.5) / 0.12); T(0xE53935, 3, 30, -60, 32 + 14 * (1 - k), -60 + 16 * k); T(0xE53935, 3, 66, -60, 64 - 14 * (1 - k), -60 + 16 * k); }
                        Point b = o.M1 + av * 7;
                        V(0x90A4AE, 1.8, o.M1, b + n * 2.5); V(0x90A4AE, 1.8, o.M1, b - n * 2.5);
                        Anneau(0xE53935, 1.4, o.M1.X - av.X * 3 + n.X * 2, o.M1.Y - av.Y * 3 + n.Y * 2, 2.2); Anneau(0xE53935, 1.4, o.M1.X - av.X * 3 - n.X * 2, o.M1.Y - av.Y * 3 - n.Y * 2, 2.2);
                        break;
                    }
                case "deminage":
                    {
                        R(0x455A64, 24, -20, 24, 20); R(0x263238, 29, -17, 14, 7);
                        bool coupe = phase > 0.7;
                        var ft = Ecrit(coupe ? "OK" : "0:0" + Math.Max(1, 9 - (int)(phase * 12)), 6.5 * s, coupe ? 0x69F0AE : 0xFF1744); Point p = e(new Point(36, -13.5)); dc.DrawText(ft, new Point(p.X - ft.Width / 2, p.Y - ft.Height / 2));
                        T(0xE53935, 1.8, 27, -20, 33, -28); T(0xE53935, 1.8, 33, -28, 40, -20);
                        if (!coupe) { T(0x1E88E5, 1.8, 30, -20, 37, -30); T(0x1E88E5, 1.8, 37, -30, 45, -20); }
                        else { T(0x1E88E5, 1.8, 30, -20, 34, -27); T(0x1E88E5, 1.8, 40, -26, 45, -20); }
                        V(0x546E7A, 2, o.M1, o.M1 + av * 7 + n * 1.5); V(0x546E7A, 2, o.M1, o.M1 + av * 7 - n * 1.5);
                        break;
                    }
                case "hotdog":
                    {
                        Point b = Pt(o.M1, av.X * 4, av.Y * 4), c = b;
                        Ovale(0xE0A060, b, n, 9, 4);
                        if (phase > 0.36 && phase < 0.6) { double k = (phase - 0.36) / 0.24; c = Cloche(b, o.M2, 30, k); }
                        Ovale(0xC62828, c, n, 10, 2.2);
                        if (phase < 0.36 || phase > 0.6) T(0xFFEB3B, 1.2, c.X - 5, c.Y - 2.5, c.X + 5, c.Y - 2.5);
                        break;
                    }
                case "sandwich":
                    {
                        Point c = Pt(m, 6, 0); double w = phase > 0.6 ? 26 : 32, x = c.X - 16;
                        R(0xE0A060, x, c.Y - 11, w, 6); R(0x66BB6A, x - 1, c.Y - 5, w + 2, 3); R(0xE53935, x + 1, c.Y - 2, w - 2, 3); R(0xFFD54F, x, c.Y + 1, w, 3); R(0xE0A060, x, c.Y + 4, w, 6);
                        if (phase > 0.6) { D(0xE0A060, 1, x + w, c.Y - 6, 2, 2); D(0xE0A060, 1, x + w, c.Y + 6, 2, 2); }
                        break;
                    }
                case "gourde":
                    { Point c = Pt(o.M1, av.X * 3, av.Y * 3); D(0x2E7D32, 1, c.X, c.Y, 5.5, 7); D(0x1B5E20, 1, c.X, c.Y, 3, 4.5); V(0x9E9E9E, 2.4, Pt(c, 0, -7), Pt(c, 0, -10)); break; }
                case "fontaineeau":
                    {
                        T(0x90A4AE, 6, 34, 0, 34, -50); D(0xB0BEC5, 1, 34, -52, 10, 3); D(0x4FC3F7, 1, 34, -53, 8, 1.6);
                        if (phase > 0.42 && phase < 0.5)
                        {
                            Point b = Pt(bouche, 2, 0), a = new Point(34, -56);
                            for (int i = 0; i < 6; i++) V(0x4FC3F7, 2.6, Cloche(a, b, 7, i / 6.0), Cloche(a, b, 7, (i + 1) / 6.0));
                            for (int i = 0; i < 6; i++) D(0x81D4FA, 1, b.X + 4 * Math.Cos(i * 1.1), b.Y + 4 * Math.Sin(i * 1.1), 1.4, 1.4);
                        }
                        else if (phase <= 0.42) { T(0x4FC3F7, 2, 34, -56, 32, -62); T(0x4FC3F7, 2, 32, -62, 30, -57); }
                        if (phase > 0.5 && phase < 0.8) for (int i = 0; i < 3; i++) { double k = (5 * phase + i / 3.0) % 1; D(0x4FC3F7, 1 - k, tete.X + 5 - 4 * i, tete.Y + r + 18 * k, 1.5, 2.2); }
                        break;
                    }
                case "silex":
                    {
                        P(0x9E9E9E, o.M1.X - 3, o.M1.Y - 2, o.M1.X + 3, o.M1.Y - 3, o.M1.X + 4, o.M1.Y + 2, o.M1.X - 2, o.M1.Y + 3);
                        P(0x757575, o.M2.X - 3, o.M2.Y - 3, o.M2.X + 3, o.M2.Y - 2, o.M2.X + 3, o.M2.Y + 3, o.M2.X - 3, o.M2.Y + 2);
                        T(0x6D4C41, 2.4, 26, -2, 42, -6); T(0x6D4C41, 2.4, 28, -6, 44, -2); T(0x8D6E63, 2.4, 30, -3, 40, -4);
                        foreach (double t in new[] { 0.3, 0.4, 0.5 })
                            if (phase > t && phase < t + 0.05) for (int i = 0; i < 6; i++) { double a = i * 1.05 + t * 10, k = (phase - t) / 0.05; D(0xFFEB3B, 1 - k, m.X + 10 * k * Math.Cos(a), m.Y + 10 * k * Math.Sin(a) + 20 * k, 1.4, 1.4); }
                        if (phase > 0.6) { double h = 12 * K((phase - 0.6) / 0.1) * (0.85 + 0.15 * Math.Sin(14 * f)); P(0xFF6F00, 28, -4, 34, -4 - h * 1.4, 40, -4); P(0xFFCA28, 31, -4, 34, -4 - h * 0.8, 37, -4); }
                        break;
                    }
                case "filetpapillon":
                    {
                        Point b = o.M1 + av * 30; V(0x8D6E63, 2.2, o.M1 - av * 4, b);
                        Point c = b + av * 6; Anneau(0x90A4AE, 1.4, c.X, c.Y, 6);
                        Forme(dc, Teinte(0xFFFFFF, 0.55), Dessin.Plume(Teinte(0xB0BEC5), Math.Max(1, 0.8 * s)), e(c + n * 6), e(c - n * 6), e(c + av * 16));
                        Point pap;
                        if (phase < 0.5) pap = new Point(40 + 20 * Math.Sin(3 * f), -100 + 16 * Math.Sin(5 * f));
                        else if (phase < 0.62) pap = c + av * 8;
                        else if (phase < 0.85) pap = Cloche(c + av * 8, Pt(tete, r * 1.1, -2), 20, K((phase - 0.62) / 0.23));
                        else pap = Pt(tete, r * 1.05, -2);
                        double ail = 3 + 3 * Math.Abs(Math.Sin(12 * f));
                        D(0xAB47BC, 1, pap.X - 2.5, pap.Y - ail * 0.6, 3, ail); D(0xFFB300, 1, pap.X + 2.5, pap.Y - ail * 0.6, 3, ail); T(0x212121, 1.4, pap.X, pap.Y - 3, pap.X, pap.Y + 3);
                        break;
                    }
                case "metre":
                    {
                        Point a = o.M2, b = phase < 0.62 ? o.M1 : (phase < 0.66 ? Vers(o.M1, o.M2, (phase - 0.62) / 0.04) : o.M2);
                        V(0xFFEB3B, 2.6, a, b);
                        Vector u = b - a; double l = u.Length;
                        if (l > 1) { u.Normalize(); for (double d = 6; d < l; d += 6) V(0x212121, 0.9, a + u * d, a + u * d + new Vector(-u.Y, u.X) * 2); }
                        R(0xFFC107, a.X - 5, a.Y - 5, 10, 10); D(0x212121, 1, a.X, a.Y, 2, 2);
                        break;
                    }
                case "machineecrire":
                    {
                        T(0x6D4C41, 4, 16, -52, 58, -52); T(0x5D4037, 3.5, 20, -52, 20, 0); T(0x5D4037, 3.5, 54, -52, 54, 0);
                        aussi("chaisesimple");
                        double ch = phase < 0.4 ? -10 * (phase / 0.4) : (phase < 0.46 ? -10 + 10 * (phase - 0.4) / 0.06 : (phase < 0.81 ? -10 * (phase - 0.46) / 0.35 : (phase < 0.88 ? -10 + 10 * (phase - 0.81) / 0.07 : 0)));
                        R(0x2E7D32, 22, -64, 26, 10); R(0x1B5E20, 22, -60, 26, 3);
                        R(0x424242, 20 + ch, -70, 30, 5); R(0xFFFFFF, 26 + ch, -86, 16, 16);
                        for (int i = 0; i < Math.Min(5, (int)(phase * 8)); i++) T(0x9E9E9E, 0.9, 28 + ch, -83 + 2.6 * i, 40 + ch, -83 + 2.6 * i);
                        break;
                    }
                case "guirlande":
                    {
                        Point a = o.M2;
                        if (phase < 0.8)
                            for (int i = 1; i <= 14; i++)
                            {
                                Point b = Vers(o.M2, o.M1, i / 14.0); b.X += 9 * Math.Sin(i * 2.1 + f); b.Y += 9 * Math.Cos(i * 1.7 + 2 * f);
                                V(0x2E7D32, 1.4, a, b); if (i % 2 == 0) D(gaies[i / 2 % 5], 1, b.X, b.Y, 2, 2); a = b;
                            }
                        else
                            for (int i = 1; i <= 10; i++)
                            {
                                Point b = Vers(o.M2, o.M1, i / 10.0); b.Y += 10 * Math.Sin(Math.PI * i / 10.0);
                                V(0x2E7D32, 1.4, a, b); D(gaies[i % 5], Math.Sin(10 * f + i) > 0 ? 1 : 0.4, b.X, b.Y + 2, 2.2, 2.6); a = b;
                            }
                        break;
                    }
                case "telecommande":
                    { Point a = o.M1 - av * 2, b = o.M1 + av * 10; V(0x263238, 5, a, b); D(0xE53935, 1, b.X - av.X * 2, b.Y - av.Y * 2, 1.2, 1.2); D(0x90A4AE, 1, a.X + av.X * 6, a.Y + av.Y * 6, 1, 1); break; }
                case "portevitree":
                    {
                        Forme(dc, Teinte(0xB3E5FC, 0.3), Dessin.Plume(Teinte(0x90A4AE), Math.Max(1, 1.6 * s)), e(new Point(22, 0)), e(new Point(22, -124)), e(new Point(28, -124)), e(new Point(28, 0)));
                        T(0xFFFFFF, 1.2, 24, -100, 26, -110);
                        if (phase > 0.3) for (int i = 0; i < 6; i++) T(0xECEFF1, 1, 23, -96, 23 + 3 * Math.Cos(i * 1.05), -96 + 7 * Math.Sin(i * 1.05));
                        if (phase > 0.3 && phase < 0.75) for (int i = 0; i < 3; i++) { double a = 4 * f + i * 2.1; Etoile(Pt(tete, 9 * Math.Cos(a), -r - 4 + 3 * Math.Sin(a)), 2.4, 0xFFEB3B, 1.2); }
                        break;
                    }
                case "coupdesoleil":
                    {
                        double k = phase < 0.3 ? 0 : 0.55 * K((phase - 0.3) / 0.25);
                        if (k > 0)
                        {
                            Pen p = Dessin.Plume(Teinte(0xFF5252, k), Math.Max(2, epaisseur * 0.9));
                            dc.DrawLine(p, e(o.Hanche), e(o.Cou)); dc.DrawLine(p, e(o.Cou), e(o.C1)); dc.DrawLine(p, e(o.C1), e(o.M1)); dc.DrawLine(p, e(o.Cou), e(o.C2)); dc.DrawLine(p, e(o.C2), e(o.M2));
                            dc.DrawLine(p, e(o.Hanche), e(o.G1)); dc.DrawLine(p, e(o.G1), e(o.P1)); dc.DrawLine(p, e(o.Hanche), e(o.G2)); dc.DrawLine(p, e(o.G2), e(o.P2));
                            dc.DrawEllipse(Pinceau(0xFF5252, k * 0.8), null, e(tete), r * s * 0.92, r * s * 0.92);
                        }
                        if (phase < 0.42) { D(0xFFEB3B, 1, -70, -150, 12, 12); for (int i = 0; i < 8; i++) T(0xFFC107, 1.6, -70 + 15 * Math.Cos(i * 0.785), -150 + 15 * Math.Sin(i * 0.785), -70 + 20 * Math.Cos(i * 0.785), -150 + 20 * Math.Sin(i * 0.785)); }
                        break;
                    }
                case "citron":
                    {
                        Point c = Pt(o.M1, av.X * 4, av.Y * 4); Ovale(0xFFEB3B, c, av, 6, 4.5); D(0xFFF59D, 1, c.X, c.Y, 3.4, 2.6);
                        if (phase > 0.25 && phase < 0.45) for (int i = 0; i < 3; i++) D(0xFFF176, 1, c.X + 5 + 3 * i, c.Y - 4 - ((phase * 7 + i * 0.3) % 1) * 8, 1.2, 1.2);
                        break;
                    }
                case "cornet":
                    {
                        Point c = o.M1; double sc = 1 - 0.7 * K(phase / 0.55);
                        D(0xF8BBD0, 1, c.X, c.Y - 6 - 2 * sc, 5 * sc, 4.5 * sc); D(0xFFF9C4, 1, c.X, c.Y - 3, 5, 3);
                        P(0xD7A86E, c.X - 5, c.Y - 2, c.X + 5, c.Y - 2, c.X, c.Y + 11);
                        if (phase > 0.55 && phase < 0.8) for (int i = 0; i < 3; i++) Etoile(Pt(tete, -8 + 8 * i, -r - 8), 3.5, 0x4FC3F7, 1.3);
                        break;
                    }
                case "thermometre":
                    {
                        Point a = Pt(bouche, 1, 0), b = a + avant * 13 - haut * 3;
                        V(0xECEFF1, 2.4, a, b); D(0xE53935, 1, b.X, b.Y, 2, 2);
                        if (phase > 0.6 && phase < 0.72) { double k = (phase - 0.6) / 0.12; Point c = tete + avant * (r * (1.6 + 2.5 * k)); for (int i = 0; i < 7; i++) { double an = -0.6 + 0.2 * i; D(0xE0F7FA, 0.9 * (1 - k), c.X + 12 * k * Math.Cos(an), c.Y + 12 * k * Math.Sin(an), 2 + 2 * k, 2 + 2 * k); } }
                        break;
                    }
                case "panierchampi":
                    {
                        Point c = Pt(o.M2, 0, 7);
                        double[] x = { 36, 48, 56 }, t = { 0.12, 0.4, 0.68 };
                        int dans = 0;
                        for (int i = 0; i < 3; i++)
                            if (phase < t[i]) { T(0xFFF8E1, 2.6, x[i], 0, x[i], -5); D(0xD32F2F, 1, x[i], -6, 5, 3.4); D(0xFFFFFF, 1, x[i] - 2, -7, 0.9, 0.9); }
                            else dans++;
                        for (int i = 0; i < dans; i++) D(0xD32F2F, 1, c.X - 5 + 5 * i, c.Y - 5, 3.5, 2.6);
                        P(0x8D6E63, c.X - 9, c.Y - 4, c.X + 9, c.Y - 4, c.X + 7, c.Y + 6, c.X - 7, c.Y + 6);
                        V(0x6D4C41, 1.6, Pt(c, -8, -4), Pt(o.M2, 0, -1)); V(0x6D4C41, 1.6, Pt(c, 8, -4), Pt(o.M2, 0, -1));
                        break;
                    }
                case "joues":
                    {
                        double k = 0.35 + 0.55 * K(phase / 0.3);
                        Point c = tete + avant * (0.45 * r) - haut * (0.3 * r);
                        dc.DrawEllipse(Pinceau(0xFF8A80, 0.3 * k), null, e(tete), r * s * 0.95, r * s * 0.95);
                        D(0xF06292, k, c.X, c.Y, 0.32 * r, 0.22 * r);
                        break;
                    }
                case "ombreportee":
                    {
                        Func<Point, Point> w = p => e(new Point(p.X * 1.25 - 46, p.Y * 1.25));
                        Pen p2 = Dessin.Plume(Color.FromArgb(70, 0, 0, 0), Math.Max(2, epaisseur * 1.2));
                        dc.DrawLine(p2, w(o.Hanche), w(o.Cou)); dc.DrawLine(p2, w(o.Cou), w(o.C1)); dc.DrawLine(p2, w(o.C1), w(o.M1)); dc.DrawLine(p2, w(o.Cou), w(o.C2)); dc.DrawLine(p2, w(o.C2), w(o.M2));
                        dc.DrawLine(p2, w(o.Hanche), w(o.G1)); dc.DrawLine(p2, w(o.G1), w(o.P1)); dc.DrawLine(p2, w(o.Hanche), w(o.G2)); dc.DrawLine(p2, w(o.G2), w(o.P2));
                        dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(70, 0, 0, 0)), null, w(tete), r * s * 1.25, r * s * 1.25);
                        break;
                    }

                case "golfrate":
                    aussi("club");
                    T(0xFFC107, 1.4, 42, -2.5, 42, 0); D(0xFFFFFF, 1, 42, -5, 2.6, 2.6); Anneau(0x9E9E9E, 0.8, 42, -5, 2.6);
                    break;
                case "pleurs":
                    for (int i = 0; i < 6; i++)
                    {
                        double k = (5 * phase + i / 6.0) % 1;
                        Point p = tete + avant * (r * (0.5 + 0.3 * k + (i % 2) * 0.12)) - haut * (r * 0.05) + new Vector(0, 6 + 30 * k * k);
                        dc.DrawEllipse(Pinceau(0x64B5F6, 1 - 0.7 * k), null, e(p), 2 * s, 3 * s);
                    }
                    V(0x90CAF9, 1.2, tete + avant * (r * 0.45) - haut * (r * 0.05), tete + avant * (r * 0.55) - haut * (r * 0.75));
                    break;
                case "lutrin":
                    P(0x6D4C41, 22, 0, 46, 0, 42, -6, 26, -6); T(0x5D4037, 5, 34, -6, 34, -54);
                    P(0x8D6E63, 18, -52, 44, -60, 46, -54, 20, -46); R(0xFFFFFF, 24, -58, 12, 4);
                    T(0x424242, 1.6, 42, -58, 30, -78); D(0x212121, 1, 30, -80, 2.6, 3.4);
                    break;

                // ------------------------------------------------ vingt-septième fournée : gestes, bêtes, déplacements
                case "semaphore":
                    for (int i = 0; i < 2; i++)
                    {
                        Point h = i == 0 ? o.M1 : o.M2; Vector u = i == 0 ? av : av2, w = new Vector(-u.Y, u.X);
                        Point b = h + u * 12; V(0x5D4037, 1.8, h - u * 2, b);
                        Forme(dc, Teinte(0xE53935), bord, e(b), e(b + w * 10), e(b - u * 10 + w * 10)); Forme(dc, Teinte(0xFFEB3B), bord, e(b), e(b - u * 10), e(b - u * 10 + w * 10));
                    }
                    break;
                case "nezclown":
                    { Point c = tete + avant * r - haut * (r * 0.05); D(0xE53935, 1, c.X, c.Y, 3.6, 3.6); D(0xFFFFFF, 0.8, c.X - 1, c.Y - 1.2, 1, 1); break; }
                case "telepathie":
                    if (phase > 0.25 && phase < 0.8)
                        for (int i = 0; i < 3; i++) { double k = (2.5 * phase + i / 3.0) % 1; dc.DrawEllipse(null, Dessin.Plume(Teinte(0xBA68C8, 1 - k), Math.Max(1, 1.6 * s)), e(tete), (r + 4 + 22 * k) * s, (r + 4 + 22 * k) * s); }
                    break;
                case "langue":
                    { Point c = Pt(bouche, 1, 1); P(0xF06292, c.X - 1, c.Y - 2, c.X + 6 + Math.Sin(12 * f), c.Y + 1, c.X + 5, c.Y + 5, c.X - 1, c.Y + 2); break; }
                case "vagues":
                    {
                        for (int i = 0; i < 14; i++) { double x = -70 + 11 * i, y = -3 - 2 * Math.Sin(3 * f + i); P(0x4FC3F7, x, 0, x + 5.5, y - 4, x + 11, 0); }
                        if (phase > 0.5 && phase < 0.72) { double k = (phase - 0.5) / 0.22; for (int i = 0; i < 7; i++) { double a = Math.PI * (0.15 + 0.7 * i / 6.0); D(0x81D4FA, 1 - k, o.Cou.X + 30 * k * Math.Cos(a) * (i % 2 == 0 ? 1 : -1), -30 * k * Math.Sin(a) + 40 * k * k, 2.4, 2.4); } }
                        break;
                    }
                case "noisette":
                    { Point c = Pt(m, 3, -2); D(0x8D6E63, 1, c.X, c.Y, 3.4, 4); D(0x5D4037, 1, c.X, c.Y - 3.4, 3.2, 1.4); break; }
                case "branche":
                    T(0x6D4C41, 5, -40, -118, 60, -122); T(0x6D4C41, 3, 30, -121, 44, -132); for (int i = 0; i < 5; i++) D(0x66BB6A, 1, -30 + 20 * i, -126 - 3 * (i % 2), 6, 3.5);
                    break;
                case "troncarbre":
                    R(0x795548, 20, -160, 12, 160); T(0x5D4037, 1.2, 24, -40, 25, -60); T(0x5D4037, 1.2, 28, -90, 27, -110); D(0x43A047, 1, 26, -170, 26, 18); D(0x66BB6A, 1, 14, -160, 14, 10); D(0x66BB6A, 1, 40, -162, 14, 10);
                    break;
                case "troncpic":
                    R(0x6D4C41, 27, -170, 12, 170); for (int i = 0; i < Math.Min(4, (int)(phase * 9)); i++) D(0x3E2723, 1, 28, -94 + 3 * i, 1.4, 1.2); D(0x388E3C, 1, 33, -178, 22, 14);
                    break;
                case "fleurtige":
                    T(0x43A047, 2.2, 36, 0, 34, -88); P(0x66BB6A, 35, -40, 44, -46, 36, -36);
                    for (int i = 0; i < 5; i++) { double a = i * 1.2566; D(0xEC407A, 1, 34 + 5 * Math.Cos(a), -92 + 5 * Math.Sin(a), 3.4, 3.4); }
                    D(0xFFEB3B, 1, 34, -92, 2.4, 2.4);
                    break;
                case "jetbaleine":
                    if (phase > 0.42 && phase < 0.86)
                    {
                        double k = Math.Min(1, (phase - 0.42) / 0.08), h = 46 * k * (1 - Math.Max(0, (phase - 0.78) / 0.08));
                        Point b = tete + haut * r;
                        for (int i = -2; i <= 2; i++) V(0x4FC3F7, 2.4, b, Pt(b, 7 * i * k, -h + Math.Abs(i) * 6));
                        for (int i = 0; i < 6; i++) D(0x81D4FA, 1, b.X + 12 * Math.Cos(i * 1.05 + 4 * f) * k, b.Y - h + 4 * Math.Sin(i * 1.05), 1.8, 1.8);
                    }
                    break;
                case "bambou":
                    {
                        Vector u = o.M1 - o.M2; if (u.Length < 0.01) u = new Vector(0, -1); u.Normalize();
                        Point a = o.M2 - u * 6, b = o.M1 + u * 12; V(0x9CCC65, 3.4, a, b);
                        for (int i = 1; i < 4; i++) V(0x558B2F, 3.8, Vers(a, b, i / 4.0) - u * 0.6, Vers(a, b, i / 4.0) + u * 0.6);
                        V(0x7CB342, 1.6, b, b + new Vector(6, -4));
                        break;
                    }
                case "ballonnez":
                    {
                        double saut = phase > 0.44 && phase < 0.56 ? 34 * Math.Sin(Math.PI * (phase - 0.44) / 0.12) : 0;
                        Point c = tete + avant * (r * 0.95) + new Vector(0, -7 - saut);
                        D(0xE53935, 1, c.X, c.Y, 7, 7); D(0xFFFFFF, 1, c.X, c.Y, 7, 2.4); D(0x1E88E5, 1, c.X, c.Y, 2.4, 7);
                        break;
                    }
                case "troncronge":
                    {
                        double k = Math.Min(1, phase / 0.75);
                        R(0x795548, 32, -150, 14, 150);
                        Forme(dc, Teinte(0xFFE0B2), null, e(new Point(32, -72)), e(new Point(32 + 8 * k, -66)), e(new Point(32, -60)));
                        if (phase > 0.2 && phase < 0.8) for (int i = 0; i < 4; i++) { double u = (4 * phase + i / 4.0) % 1; D(0xFFCC80, 1 - u, 30 - 14 * u, -66 + 40 * u * u - 6 * u, 1.6, 1.2); }
                        D(0x43A047, 1, 39, -158, 20, 14);
                        break;
                    }
                case "piquants":
                    if ((phase > 0.24 && phase < 0.62) || (phase > 0.76 && phase < 0.86))
                    {
                        Point c = Vers(o.Hanche, o.Cou, 0.5);
                        for (int i = 0; i < 14; i++) { Vector d = new Vector(Math.Cos(Math.PI * (0.9 + 1.2 * i / 13.0)), Math.Sin(Math.PI * (0.9 + 1.2 * i / 13.0))); V(0x5D4037, 2, c + d * 16, c + d * 25); }
                    }
                    break;
                case "miette":
                    { Point c = Pt(m, 0, -9); P(0xD7A86E, c.X - 14, c.Y + 6, c.X - 10, c.Y - 8, c.X + 2, c.Y - 12, c.X + 14, c.Y - 4, c.X + 12, c.Y + 7); D(0xA1887F, 1, c.X - 4, c.Y - 2, 1.4, 1.4); D(0xA1887F, 1, c.X + 5, c.Y + 1, 1.4, 1.4); break; }
                case "paddle":
                    {
                        double y = Math.Max(o.P1.Y, o.P2.Y) + 1;
                        P(0xFFB300, -34, y, 40, y, 46, y + 2, -38, y + 3);
                        Vector u = o.M1 - o.M2; if (u.Length < 0.01) u = new Vector(0, 1); u.Normalize();
                        Point b = o.M1 + u * 64; V(0x37474F, 2.4, o.M2 - u * 4, b); Ovale(0x263238, b, u, 6, 2.6);
                        for (int i = 0; i < 12; i++) T(0x4FC3F7, 2, -70 + 13 * i, y + 4 + Math.Sin(2 * f + i), -63 + 13 * i, y + 4 + Math.Sin(2 * f + i + 1));
                        break;
                    }
                case "skeleton":
                    P(0x546E7A, -30, -9, 44, -9, 48, -5, -30, -5); T(0x90A4AE, 1.6, -26, -3, 42, -3); T(0x90A4AE, 1.6, 42, -3, 48, -6);
                    break;
                case "chaussuresclown":
                    foreach (Point p in new[] { o.P1, o.P2 }) { D(0xE53935, 1, p.X + 7, p.Y - 2, 11, 4.2); D(0xFFFFFF, 0.7, p.X + 11, p.Y - 4, 3, 1.2); }
                    break;
                case "raquettesneige":
                    foreach (Point p in new[] { o.P1, o.P2 }) { Ovale(0x8D6E63, Pt(p, 3, -1), new Vector(1, 0), 12, 2.4); T(0x5D4037, 0.9, p.X - 7, p.Y - 1, p.X + 13, p.Y - 1); }
                    break;
                case "sacados":
                    {
                        Vector bas = o.Hanche - o.Cou; double l = Math.Max(1, bas.Length); bas.Normalize(); Vector ar = new Vector(-bas.Y, bas.X);
                        Point h = o.Cou + bas * (l * 0.1) + ar * 4;
                        Forme(dc, Teinte(0x2E7D32), bord, e(h), e(h + ar * 24), e(h + ar * 26 + bas * (l * 0.95)), e(h + bas * (l * 0.9)));
                        Forme(dc, Teinte(0x1B5E20), bord, e(h + ar * 6 + bas * (l * 0.55)), e(h + ar * 22 + bas * (l * 0.55)), e(h + ar * 23 + bas * (l * 0.85)), e(h + ar * 6 + bas * (l * 0.85)));
                        Point z = h + ar * 13 - bas * 6; D(0x8D6E63, 1, z.X, z.Y, 12, 5);
                        break;
                    }

                // ------------------------------------------------ vingt-septième fournée : duos
                case "sumoarene": case "sumo":
                    {
                        if (objet == "sumoarene") { D(0xD7CCC8, 0.9, 42, 0, 74, 4); dc.DrawEllipse(null, Dessin.Plume(Teinte(0xFFF8E1), Math.Max(1.2, 2 * s)), e(new Point(42, 0)), 66 * s, 3 * s); }
                        Vector bas = o.Hanche - o.Cou; if (bas.Length > 0.01) bas.Normalize(); Vector w = new Vector(-bas.Y, bas.X);
                        Forme(dc, Teinte(objet == "sumo" ? 0x1565C0 : 0x6A1B9A), bord, e(o.Hanche - w * 7 - bas * 4), e(o.Hanche + w * 7 - bas * 4), e(o.Hanche + w * 6 + bas * 3), e(o.Hanche - w * 6 + bas * 3));
                        break;
                    }
                case "volleyduo":
                    {
                        Point c;
                        if (phase < 0.08) c = new Point(28, -64);
                        else if (phase < 0.33) c = Cloche(new Point(28, -70), new Point(112, -70), 90, (phase - 0.08) / 0.25);
                        else if (phase < 0.58) c = Cloche(new Point(112, -70), new Point(12, -118), 70, (phase - 0.33) / 0.25);
                        else if (phase < 0.83) c = Cloche(new Point(12, -118), new Point(126, -150), 50, (phase - 0.58) / 0.25);
                        else if (phase < 0.9) c = Vers(new Point(126, -150), new Point(40, -5), (phase - 0.83) / 0.07);
                        else { double k = (phase - 0.9) / 0.1; c = new Point(40 - 90 * k, -5 - 26 * Math.Abs(Math.Sin(2 * Math.PI * k)) * (1 - k)); }
                        D(0xFFFFFF, 1, c.X, c.Y, 5.5, 5.5); Anneau(0x1E88E5, 1.2, c.X, c.Y, 5.5); T(0xFFC107, 1.2, c.X - 5, c.Y, c.X + 5, c.Y);
                        break;
                    }
                case "grandbuisson":
                    D(0x2E7D32, 1, 30, -24, 20, 24); D(0x2E7D32, 1, 62, -24, 20, 24); D(0x388E3C, 1, 46, -44, 28, 34); D(0x43A047, 1, 36, -66, 16, 16); D(0x43A047, 1, 56, -68, 16, 16); D(0x43A047, 1, 46, -10, 30, 10);
                    D(0xE53935, 1, 40, -50, 2.2, 2.2); D(0xE53935, 1, 56, -36, 2.2, 2.2); D(0xE53935, 1, 50, -70, 2.2, 2.2);
                    break;
                case "rosebouche":
                    {
                        Point a = Pt(bouche, 0, 1), b = a + avant * 12 - haut * 2;
                        V(0x388E3C, 1.8, a - avant * 3, b); Point fe = a + avant * 6; P(0x43A047, fe.X, fe.Y, fe.X + 3, fe.Y - 4, fe.X + 4, fe.Y);
                        D(0xD81B60, 1, b.X + 1, b.Y, 3.4, 3); D(0xAD1457, 1, b.X + 1, b.Y, 1.6, 1.4);
                        break;
                    }
                case "pieceduo":
                    {
                        Point c; double w = 4;
                        if (phase < 0.2) c = Pt(o.M1, 1, -2);
                        else if (phase < 0.42) { double k = (phase - 0.2) / 0.22; c = Cloche(Pt(o.M1, 1, -2), Pt(o.M2, 0, -3), 70, k); w = 4 * Math.Abs(Math.Cos(30 * k)); }
                        else c = Pt(o.M2, 0, -3);
                        w = Math.Max(0.8, w);
                        D(0xFFC107, 1, c.X, c.Y, w, 4); dc.DrawEllipse(null, Dessin.Plume(Teinte(0xFF8F00), Math.Max(1, 0.9 * s)), e(c), w * s, 4 * s);
                        if (phase > 0.5 && phase < 0.7) Etoile(Pt(c, 0, -10), 5, 0xFFD54F, 1.4);
                        break;
                    }
                case "criondes":
                    if (phase > 0.62 && phase < 0.76)
                        for (int i = 0; i < 3; i++)
                        {
                            double k = ((phase - 0.62) * 6 + i / 3.0) % 1; Point c = Pt(bouche, 6 + 26 * k, 0); Pen p = Dessin.Plume(Teinte(0xFF7043, 1 - k), Math.Max(1.2, 2 * s));
                            dc.DrawLine(p, e(Pt(c, -2, -6 - 6 * k)), e(Pt(c, 2, 0))); dc.DrawLine(p, e(Pt(c, 2, 0)), e(Pt(c, -2, 6 + 6 * k)));
                        }
                    break;
                case "dortdebout":
                    if (phase < 0.68)
                        for (int i = 0; i < 3; i++)
                        {
                            double k = (1.5 * phase + i / 3.0) % 1; var ft = Ecrit("z", (7 + 6 * k) * s, 0x7986CB);
                            Point p = e(Pt(tete, 6 + 14 * k, -r - 6 - 22 * k)); dc.DrawText(ft, new Point(p.X - ft.Width / 2, p.Y - ft.Height / 2));
                        }
                    break;
                case "echiquierduo":
                    {
                        aussi("chaisesimple");
                        T(0x6D4C41, 4, 20, -50, 50, -50); T(0x5D4037, 3.5, 35, -50, 35, 0); T(0x5D4037, 6, 28, 0, 42, 0);
                        if (phase < 0.7)
                        {
                            R(0xECEFF1, 22, -54, 26, 3); for (int i = 0; i < 4; i++) R(0x37474F, 22 + 6.5 * i, -54, 3.25, 3);
                            double[] px = { 24, 28, 42, 46 }; int[] pc = { 0xFAFAFA, 0xFAFAFA, 0x212121, 0x212121 };
                            if (phase > 0.22) px[1] = 33; if (phase > 0.36) px[2] = 37; if (phase > 0.57) px[0] = 30;
                            for (int i = 0; i < 4; i++) { P(pc[i], px[i] - 2, -54, px[i] + 2, -54, px[i] + 1, -60, px[i] - 1, -60); D(pc[i], 1, px[i], -61, 1.8, 1.8); }
                        }
                        else
                        {
                            double k = Math.Min(1, (phase - 0.7) / 0.14), a = 7 * k;
                            Point c = Cloche(new Point(35, -54), new Point(12, -3), 60, k); Vector u = new Vector(Math.Cos(a), Math.Sin(a)), w = new Vector(-u.Y, u.X);
                            Forme(dc, Teinte(0xECEFF1), bord, e(c - u * 13 - w * 1.5), e(c + u * 13 - w * 1.5), e(c + u * 13 + w * 1.5), e(c - u * 13 + w * 1.5));
                            for (int i = 0; i < 4; i++) { Point p = Cloche(new Point(24 + 7 * i, -60), new Point(-20 + 16 * i, -3), 40 + 15 * i, k); D(i < 2 ? 0xFAFAFA : 0x212121, 1, p.X, p.Y, 2, 3); }
                        }
                        break;
                    }
                case "marionnettiste":
                    T(0x8D6E63, 4, -10, -40, 10, -40); T(0x6D4C41, 3, -8, -40, -11, 0); T(0x6D4C41, 3, 8, -40, 11, 0); T(0x6D4C41, 2, -9, -18, 9, -18);
                    T(0x5D4037, 3, m.X - 9, m.Y, m.X + 9, m.Y); T(0x5D4037, 3, m.X, m.Y - 6, m.X, m.Y + 6);
                    break;
                case "marionnettefils":
                    {
                        Pen fil = Dessin.Plume(Color.FromArgb(210, 0x75, 0x75, 0x75), Math.Max(1, 0.8 * s));
                        Point b1 = new Point(12, -148), b2 = new Point(28, -148), b0 = new Point(20, -148);
                        if (phase < 0.74) { dc.DrawLine(fil, e(b1), e(o.M2)); dc.DrawLine(fil, e(b2), e(o.M1)); dc.DrawLine(fil, e(b0), e(tete + haut * r)); }
                        else { double v = Math.Sin(8 * f); foreach (Point b in new[] { b0, b1, b2 }) dc.DrawLine(fil, e(b), e(Pt(b, 3 * v, 26))); }
                        break;
                    }
                default: return Suite5(dc, objet, o, e, s, phase, couleur, epaisseur);
            }
            return true;
        }
    }
}
