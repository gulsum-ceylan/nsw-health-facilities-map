using HealthMap.Api.Entities;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace HealthMap.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        //If table has data, do not  add data
         if (await db.Facilities.AnyAsync()) return;

          // SRID 4326 = GPS 
         var geometryFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);

        Point Location(double latitude, double longitude) =>
        geometryFactory.CreatePoint(new Coordinate(longitude, latitude));

        
        db.Facilities.AddRange(
            new Facility { Name = "Royal Prince Alfred Hospital", Type = "Hospital", District = "Sydney LHD", Address = "Missenden Rd, Camperdown NSW 2050", Location = Location(-33.8893, 151.1830) },
            new Facility { Name = "Concord Repatriation General Hospital", Type = "Hospital", District = "Sydney LHD", Address = "Hospital Rd, Concord NSW 2139", Location = Location(-33.8395, 151.0940) },
            new Facility { Name = "St Vincent's Hospital Sydney", Type = "Hospital", District = "St Vincent's Health Network", Address = "390 Victoria St, Darlinghurst NSW 2010", Location = Location(-33.8807, 151.2210) },
            new Facility { Name = "Royal North Shore Hospital", Type = "Hospital", District = "Northern Sydney LHD", Address = "Reserve Rd, St Leonards NSW 2065", Location = Location(-33.8212, 151.1916) },
            new Facility { Name = "Westmead Hospital", Type = "Hospital", District = "Western Sydney LHD", Address = "Hawkesbury Rd, Westmead NSW 2145", Location = Location(-33.8020, 150.9877) },
            new Facility { Name = "Blacktown Hospital", Type = "Hospital", District = "Western Sydney LHD", Address = "Blacktown Rd, Blacktown NSW 2148", Location = Location(-33.7700, 150.9180) },
            new Facility { Name = "Liverpool Hospital", Type = "Hospital", District = "South Western Sydney LHD", Address = "Elizabeth St, Liverpool NSW 2170", Location = Location(-33.9216, 150.9330) },
            new Facility { Name = "Prince of Wales Hospital", Type = "Hospital", District = "South Eastern Sydney LHD", Address = "Barker St, Randwick NSW 2031", Location = Location(-33.9190, 151.2390) },
            new Facility { Name = "St George Hospital", Type = "Hospital", District = "South Eastern Sydney LHD", Address = "Gray St, Kogarah NSW 2217", Location = Location(-33.9676, 151.1336) },
            new Facility { Name = "Nepean Hospital", Type = "Hospital", District = "Nepean Blue Mountains LHD", Address = "Derby St, Kingswood NSW 2747", Location = Location(-33.7606, 150.7125) },
            new Facility { Name = "John Hunter Hospital", Type = "Hospital", District = "Hunter New England LHD", Address = "Lookout Rd, New Lambton Heights NSW 2305", Location = Location(-32.9220, 151.6930) },
            new Facility { Name = "Wollongong Hospital", Type = "Hospital", District = "Illawarra Shoalhaven LHD", Address = "Loftus St, Wollongong NSW 2500", Location = Location(-34.4250, 150.8850) }
        );
        await db.SaveChangesAsync();
    }
}