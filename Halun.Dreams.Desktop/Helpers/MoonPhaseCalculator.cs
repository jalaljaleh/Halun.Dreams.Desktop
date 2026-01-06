using System;

namespace Halun.Dreams
{
    /// <summary>
    /// Computes true lunar phase using ecliptic longitudes with improved perturbations.
    /// Accuracy: ~few minutes (enhanced astronomical grade for UI)
    /// </summary>
    public static class MoonPhaseCalculator
    {
        private const double Deg2Rad = Math.PI / 180.0;
        private const double Rad2Deg = 180.0 / Math.PI;

        /// <summary>
        /// Returns lunar phase ∈ [0..1]
        /// 0 = New Moon
        /// 0.5 = Full Moon
        /// </summary>
        public static double GetPhase(DateTime utc)
        {
            double jd = JulianDay(utc);
            double T = (jd - 2451545.0) / 36525.0;
            double sunLon = SunEclipticLongitude(T);
            double moonLon = MoonEclipticLongitude(T);
            double phaseAngle = NormalizeAngle(moonLon - sunLon);
            return phaseAngle / 360.0;
        }

        #region Core Astronomy
        private static double JulianDay(DateTime utc)
        {
            utc = utc.ToUniversalTime();
            int Y = utc.Year;
            int M = utc.Month;
            double D = utc.Day
                       + utc.Hour / 24.0
                       + utc.Minute / 1440.0
                       + utc.Second / 86400.0;
            if (M <= 2)
            {
                Y--;
                M += 12;
            }
            int A = Y / 100;
            int B = 2 - A + A / 4;
            return Math.Floor(365.25 * (Y + 4716))
                 + Math.Floor(30.6001 * (M + 1))
                 + D + B - 1524.5;
        }

        private static double SunEclipticLongitude(double T)
        {
            double L0 = NormalizeAngle(
                280.46646 +
                36000.76983 * T +
                0.0003032 * T * T);
            double M = NormalizeAngle(
                357.52911 +
                35999.05029 * T -
                0.0001537 * T * T);
            double C =
                (1.914602 - 0.004817 * T - 0.000014 * T * T) * Math.Sin(M * Deg2Rad)
              + (0.019993 - 0.000101 * T) * Math.Sin(2 * M * Deg2Rad)
              + 0.000289 * Math.Sin(3 * M * Deg2Rad);
            return NormalizeAngle(L0 + C);
        }

        private static double MoonEclipticLongitude(double T)
        {
            double L0 = NormalizeAngle(
                218.3164477 +
                481267.88123421 * T -
                0.0015786 * T * T +
                T * T * T / 538841.0 -
                T * T * T * T / 65194000.0);

            double M = NormalizeAngle(
                357.5291092 +
                35999.0502909 * T -
                0.0001536 * T * T +
                T * T * T / 24490000.0);

            double M1 = NormalizeAngle(
                134.9633964 +
                477198.8675055 * T +
                0.0087414 * T * T +
                T * T * T / 69699.0 -
                T * T * T * T / 14712000.0);

            double D = NormalizeAngle(
                297.8501921 +
                445267.1114034 * T -
                0.0018819 * T * T +
                T * T * T / 545868.0 -
                T * T * T * T / 113065000.0);

            double F = NormalizeAngle(
                93.2720950 +
                483202.0175233 * T -
                0.0036539 * T * T -
                T * T * T / 3526000.0 +
                T * T * T * T / 863310000.0);

            // Main terms with improved coefficients
            return NormalizeAngle(
                L0
                + 6.288715 * Math.Sin(M1 * Deg2Rad)
                + 1.274018 * Math.Sin((2 * D - M1) * Deg2Rad)
                + 0.658309 * Math.Sin(2 * D * Deg2Rad)
                + 0.213616 * Math.Sin(2 * M1 * Deg2Rad)
                - 0.185596 * Math.Sin(M * Deg2Rad)
                - 0.114336 * Math.Sin(2 * F * Deg2Rad)
                + 0.058793 * Math.Sin((2 * D - 2 * M1) * Deg2Rad)
                + 0.057212 * Math.Sin((2 * D - M - M1) * Deg2Rad)
                + 0.053320 * Math.Sin((2 * D + M1) * Deg2Rad)
                + 0.045874 * Math.Sin((2 * D - M) * Deg2Rad)
                + 0.041024 * Math.Sin((M1 - M) * Deg2Rad)
                - 0.034718 * Math.Sin(D * Deg2Rad)
                + 0.030465 * Math.Sin((M + M1) * Deg2Rad)
                - 0.015326 * Math.Sin((2 * D - 2 * F) * Deg2Rad)
                // Additional smaller terms for higher accuracy
                - 0.012528 * Math.Sin((2 * F + M1) * Deg2Rad)
                - 0.010980 * Math.Sin((2 * F - M1) * Deg2Rad)
                + 0.010674 * Math.Sin((4 * D - M1) * Deg2Rad)
                + 0.010034 * Math.Sin(3 * M1 * Deg2Rad)
                + 0.008548 * Math.Sin((4 * D - 2 * M1) * Deg2Rad)
                - 0.007910 * Math.Sin((M - M1 + 2 * D) * Deg2Rad)
                - 0.006783 * Math.Sin((2 * D + M) * Deg2Rad)
                + 0.005162 * Math.Sin((M1 - D) * Deg2Rad));
        }
        #endregion

        private static double NormalizeAngle(double deg)
        {
            deg %= 360.0;
            if (deg < 0) deg += 360.0;
            return deg;
        }
    }
}