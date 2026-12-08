using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Pokedex
{
    public class Pokemon
    {
        public int id;
        public string name;

        public string pictureURL; 

        /// <summary>
        /// Constructor 
        /// </summary>
        public Pokemon(string jsonString)
        {
            JsonNode jsonNode = JsonNode.Parse(jsonString);

            //get the data 
            name = jsonNode["name"].Deserialize<string>();
            id = jsonNode["id"].Deserialize<int>();
            pictureURL = jsonNode["sprites"]["other"]["official-artwork"]["front_default"].Deserialize<string>();
        }

    }
}
