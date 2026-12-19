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
                default: return false;
            }
            return true;
        }
    }
}
