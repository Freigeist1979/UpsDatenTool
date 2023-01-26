using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Data;

namespace UpsDatenAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UPSDatenAllController : ControllerBase
    {
        private readonly string _connectionString = "Server=sqldw.cv3hazgbsyhk.eu-central-1.rds.amazonaws.com;Port=3306;Database=UPSDaten;Uid=upsdaten;Pwd=pRyrzpjzIAj4VVgA13AX;";

        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> GetAllUPSDaten()
        {
            List<UPSAuftrag> UPSAuftraege = new List<UPSAuftrag>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var command = new MySqlCommand("SELECT * FROM TrackingInformationen ORDER BY id DESC", connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            UPSAuftraege.Add(new UPSAuftrag
                            {
                                id = reader.GetInt32("id"),
                                A = reader.GetString("A"),
                                B = reader.GetString("B"),
                                C = reader.GetString("C"),
                                D = reader.GetString("D"),
                                E = reader.GetString("E"),
                                F = reader.GetString("F"),
                                G = reader.GetString("G"),
                                H = reader.GetString("H"),
                                I = reader.GetString("I"),
                                J = reader.GetString("J"),
                                K = reader.GetString("K"),
                                L = reader.GetString("L"),
                                M = reader.GetString("M"),
                                N = reader.GetString("N"),
                                O = reader.GetString("O"),
                                P = reader.GetString("P"),
                                Q = reader.GetString("Q"),
                                R = reader.GetString("R"),
                                S = reader.GetString("S"),
                                T = reader.GetString("T"),
                                U = reader.GetString("U"),
                                V = reader.GetString("V"),
                                W = reader.GetString("W"),
                                X = reader.GetString("X"),
                                Y = reader.GetString("Y"),
                                Z = reader.GetString("Z"),
                                AA = reader.GetString("AA"),
                                AB = reader.GetString("AB"),
                                AC = reader.GetString("AC"),
                                AD = reader.GetString("AD"),
                                AE = reader.GetString("AE"),
                                AF = reader.GetString("AF"),
                                AG = reader.GetString("AG"),
                                AH = reader.GetString("AH"),
                                AI = reader.GetString("AI"),
                                AJ = reader.GetString("AJ"),
                                AK = reader.GetString("AK"),
                                AL = reader.GetString("AL"),
                                AM = reader.GetString("AM"),
                                TrackingId = reader.GetString("trackingid"),
                                Hinterlegt = reader.GetString("hinterlegt"),
                                Status = reader.GetString("status"),
                                Entgegengenommen = reader.GetString("datum")
                            });
                        }
                    }
                }
            }
            return Ok(UPSAuftraege);
        }
    }
}
