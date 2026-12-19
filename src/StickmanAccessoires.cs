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
    static class Accessoires
    {
        // Sur le web et sur le téléphone, ces accessoires n'existent pas : on y garde le signe ou l'outil le plus proche.
        static readonly Dictionary<string, string> proches = new Dictionary<string, string>
        {
            { "chat", "coeur" }, { "larmes", "coeur" }, { "cloche", "note" }, { "blocmusical", "note" }, { "projecteur", "note" }, { "chapeau", "note" }, { "arrivee", "note" },
            { "parefleches", "epee" }, { "deuxchoix", "question" },
            { "sabrelaser", "epee" }, { "sabreallume", "epee" }, { "sabrerouge", "epee" }, { "cible", "epee" }, { "deuxepees", "epee" }, { "fruits", "epee" }, { "pasteque", "epee" }, { "fourchette", "baton" }, { "cuillere", "baton" }, { "jeuforce", "club" }, { "popups", "club" },
            { "cornemuse", "note" }, { "maracas", "note" }, { "zigzag", "note" }, { "cordevibre", "note" }, { "serpent", "note" }, { "casqueaudio", "note" }, { "piste", "note" },
            { "poussin", "coeur" }, { "renard", "coeur" }, { "chien", "coeur" }, { "bouquet", "coeur" }, { "bouquetmanche", "coeur" }, { "rose", "coeur" }, { "visages", "question" }, { "lapins", "exclam" }, { "livrefigure", "zzz" }, { "moutonscomptes", "zzz" },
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
                default: return false;
            }
            return true;
        }
    }
}
