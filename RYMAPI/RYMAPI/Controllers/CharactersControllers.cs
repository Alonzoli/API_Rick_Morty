using Newtonsoft.Json;
using RYMAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RYMAPI.Controllers
{
    internal class CharactersControllers
    {
        private HttpClient client;

        public CharactersControllers()

        {
            client = new HttpClient();
        }

        public async Task<Characters> GetAllCharacters()

        {
            try
            {
                Characters Characters = new Characters();
                HttpResponseMessage response = await client.GetAsync("https://rickandmortyapi.com/api/character");
                
                response.EnsureSuccessStatusCode();
                
                string responseJson = await response.Content.ReadAsStringAsync();

                Characters = JsonConvert.DeserializeObject<Characters>(responseJson);

                return Characters;

            }
            catch (Exception)
            {

                return null;
            }
        
        
        }
    }

}
