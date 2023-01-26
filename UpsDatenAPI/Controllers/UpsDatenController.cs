using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Data;

namespace UpsDatenAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UpsDatenController : ControllerBase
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

                using (var command = new MySqlCommand("SELECT * FROM TrackingInformationen WHERE id >= '133344' ORDER BY id DESC", connection))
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

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Create([FromBody] UPSAuftrag upsauftrag)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var command = new MySqlCommand("INSERT INTO TrackingInformationen (A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,AA,AB,AC,AD,AE,AF,AG,AH,AI,AJ,AK,AL,AM,trackingid,hinterlegt,status,entgegengenommen,datum) values (@A,@B,@C,@D,@E,@F,@G,@H,@I,@J,@K,@L,@M,@N,@O,@P,@Q,@R,@S,@T,@U,@V,@W,@X,@Y,@Z,@AA,@AB,@AC,@AD,@AE,@AF,@AG,@AH,@AI,@AJ,@AK,@AL,@AM,@trackingid,@hinterlegt,@status,@entgegengenommen,@datum) on duplicate key update A = @A,B = @B,C = @C,D =@D,E = @E,F =@F,G = @G,H = @H,I = @I,J = @J,K = @K,L = @L,M = @M,N = @N,O = @O,P = @P,Q = @Q,R = @R,S = @S ,T = @T,U = @U,V = @V,W =@W,X = @X,Y = @Y,Z = @Z,AA = @AA,AB = @AB,AC = @AC,AD = @AD,AE = @AE,AF = @AF,AG = @AG,AH = @AH,AI = @AI,AJ = @AJ,AK = @AK,AL = @AL,AM = @AM,trackingid = @trackingid,hinterlegt = @hinterlegt,status = @status,entgegengenommen = @entgegengenommen,datum = @datum", connection))
                {
                    command.Parameters.AddWithValue("@A", upsauftrag.A);
                    command.Parameters.AddWithValue("@B", upsauftrag.B);
                    command.Parameters.AddWithValue("@C", upsauftrag.C);
                    command.Parameters.AddWithValue("@D", upsauftrag.D);
                    command.Parameters.AddWithValue("@E", upsauftrag.E);
                    command.Parameters.AddWithValue("@F", upsauftrag.F);
                    command.Parameters.AddWithValue("@G", upsauftrag.G);
                    command.Parameters.AddWithValue("@H", upsauftrag.H);
                    command.Parameters.AddWithValue("@I", upsauftrag.I);
                    command.Parameters.AddWithValue("@J", upsauftrag.J);
                    command.Parameters.AddWithValue("@K", upsauftrag.K);
                    command.Parameters.AddWithValue("@L", upsauftrag.L);
                    command.Parameters.AddWithValue("@M", upsauftrag.M);
                    command.Parameters.AddWithValue("@N", upsauftrag.N);
                    command.Parameters.AddWithValue("@O", upsauftrag.O);
                    command.Parameters.AddWithValue("@P", upsauftrag.P);
                    command.Parameters.AddWithValue("@Q", upsauftrag.Q);
                    command.Parameters.AddWithValue("@R", upsauftrag.R);
                    command.Parameters.AddWithValue("@S", upsauftrag.S);
                    command.Parameters.AddWithValue("@T", upsauftrag.T);
                    command.Parameters.AddWithValue("@U", upsauftrag.U);
                    command.Parameters.AddWithValue("@V", upsauftrag.V);
                    command.Parameters.AddWithValue("@W", upsauftrag.W);
                    command.Parameters.AddWithValue("@X", upsauftrag.X);
                    command.Parameters.AddWithValue("@Y", upsauftrag.Y);
                    command.Parameters.AddWithValue("@Z", upsauftrag.Z);
                    command.Parameters.AddWithValue("@AA", upsauftrag.AA);
                    command.Parameters.AddWithValue("@AB", upsauftrag.AB);
                    command.Parameters.AddWithValue("@AC", upsauftrag.AC);
                    command.Parameters.AddWithValue("@AD", upsauftrag.AD);
                    command.Parameters.AddWithValue("@AE", upsauftrag.AE);
                    command.Parameters.AddWithValue("@AF", upsauftrag.AF);
                    command.Parameters.AddWithValue("@AG", upsauftrag.AG);
                    command.Parameters.AddWithValue("@AH", upsauftrag.AH);
                    command.Parameters.AddWithValue("@AI", upsauftrag.AI);
                    command.Parameters.AddWithValue("@AJ", upsauftrag.AJ);
                    command.Parameters.AddWithValue("@AK", upsauftrag.AK);
                    command.Parameters.AddWithValue("@AL", upsauftrag.AL);
                    command.Parameters.AddWithValue("@AM", upsauftrag.AM);
                    command.Parameters.AddWithValue("@trackingid", upsauftrag.TrackingId);
                    command.Parameters.AddWithValue("@hinterlegt", upsauftrag.Hinterlegt);
                    command.Parameters.AddWithValue("@status", upsauftrag.Status);
                    command.Parameters.AddWithValue("@entgegengenommen", upsauftrag.Entgegengenommen);
                    command.Parameters.AddWithValue("@datum", upsauftrag.Datum);
                    await command.ExecuteNonQueryAsync();
                }
                return Ok();
            }
        }

        [HttpPut]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> UpdateCustomer([FromBody] UPSAuftrag upsauftrag)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var command = new MySqlCommand("UPDATE TrackingInformationen SET hinterlegt = @hinterlegt, status = @status, entgegengenommen = @entgegengenommen, datum = @datum WHERE trackingid = @trackingid", connection))
                {
                    command.Parameters.AddWithValue("@trackingid", upsauftrag.TrackingId);
                    command.Parameters.AddWithValue("@hinterlegt", upsauftrag.Hinterlegt);
                    command.Parameters.AddWithValue("@status", upsauftrag.Status);
                    command.Parameters.AddWithValue("@entgegengenommen", upsauftrag.Entgegengenommen);
                    command.Parameters.AddWithValue("@datum", upsauftrag.Datum);
                    await command.ExecuteNonQueryAsync();
                }
            }
            return Ok();
        }

    }
}

