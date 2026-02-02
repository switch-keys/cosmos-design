using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hd.server.Core.Models.NatalModel;
using SwissEphNet;

namespace hd.server.Core.Services;
public class EphemerisService
{
    public static List<PlanetPosition> ListPlanetPositions(DateTime date, double latitude, double longitude) {
        // Create Swiss Ephemeris instance
        using SwissEph swe = new SwissEph();
        swe.swe_set_topo(longitude, latitude, 0.0);

        // Convert the date and time to Julian Date
        double julianDay = swe.swe_julday(date.Year, date.Month, date.Day, date.Hour + date.Minute / 60.0, SwissEph.SE_GREG_CAL);

        // Calculate Local Sidereal Time
        double siderealTime = swe.swe_sidtime(julianDay) + (longitude / 15.0);
        if (siderealTime < 0) siderealTime += 24.0;
        if (siderealTime >= 24.0) siderealTime -= 24.0;
        Console.WriteLine($"Local Sidereal Time: {siderealTime:F2} hours");

        var planets = Planet.ListAll();
        var positions = new List<PlanetPosition>();

        foreach (var planet in planets)
        {
            double[] xx = new double[6];
            string serr = string.Empty;

            // Calculate the geocentric ecliptic position of each planet
            int result = swe.swe_calc_ut(julianDay, planet.SwissEphCode, SwissEph.SEFLG_SWIEPH | SwissEph.SEFLG_SPEED | SwissEph.SEFLG_TOPOCTR, xx, ref serr);
            if (result < 0)
            {
                Console.WriteLine($"Error calculating {planet.Name}: {serr}");
                continue;
            }

            //// Extract right ascension and declination
            //double ra = xx[0]; // Right Ascension
            //double dec = xx[1]; // Declination

            //// Convert to local horizon coordinates
            //double[] azAlt = EquatorialToHorizontal(ra, dec, siderealTime, latitude);

            //// Output the results with geographic adjustment
            //Console.WriteLine($"{planet.Name}: Azimuth = {azAlt[0]:F2} degrees, Altitude = {azAlt[1]:F2} degrees");

            //// Adjust perceived ecliptic longitude based on local horizon coordinates
            //double localLongitude = AdjustEclipticLongitude(ra, dec, longitude, latitude);
            //Console.WriteLine($"{planet.Name} perceived longitude: {localLongitude:F2} degrees");

            positions.Add(new PlanetPosition(planet, xx[0], xx[3]));
        }
        return positions;
    }

    // Method to convert equatorial coordinates to horizontal coordinates
    private static double[] EquatorialToHorizontal(double ra, double dec, double lst, double latitude)
    {
        // Convert RA from hours to degrees
        ra *= 15;

        // Hour angle in degrees
        double ha = lst * 15 - ra;
        if (ha < 0) ha += 360;

        // Convert degrees to radians
        double haRad = ha * Math.PI / 180;
        double decRad = dec * Math.PI / 180;
        double latRad = latitude * Math.PI / 180;

        // Calculate azimuth and altitude
        double sinAlt = Math.Sin(decRad) * Math.Sin(latRad) + Math.Cos(decRad) * Math.Cos(latRad) * Math.Cos(haRad);
        double alt = Math.Asin(sinAlt);

        double cosAz = (Math.Sin(decRad) - Math.Sin(alt) * Math.Sin(latRad)) / (Math.Cos(alt) * Math.Cos(latRad));
        double az = Math.Acos(cosAz);

        // Convert radians to degrees
        alt = alt * 180 / Math.PI;
        az = az * 180 / Math.PI;

        // Adjust azimuth angle
        if (Math.Sin(haRad) > 0)
        {
            az = 360 - az;
        }

        return [az, alt];
    }

    // Method to adjust ecliptic longitude based on local horizon coordinates
    private static double AdjustEclipticLongitude(double ra, double dec, double longitude, double latitude)
    {
        // Convert RA and Dec to radians
        double raRad = ra * Math.PI / 12; // Convert hours to radians
        double decRad = dec * Math.PI / 180;

        // Convert geographic coordinates to radians
        double latRad = latitude * Math.PI / 180;
        double lonRad = longitude * Math.PI / 180;

        // Calculate the hour angle
        double hourAngle = lonRad - raRad;

        // Adjusted longitude
        double adjustedLongitude = Math.Atan2(Math.Sin(hourAngle), Math.Cos(hourAngle) * Math.Sin(latRad) - Math.Tan(decRad) * Math.Cos(latRad));

        // Convert to degrees
        adjustedLongitude = adjustedLongitude * 180 / Math.PI;
        if (adjustedLongitude < 0)
        {
            adjustedLongitude += 360;
        }

        return adjustedLongitude;
    }
}
