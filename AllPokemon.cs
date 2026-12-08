using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Pokedex
{
    public class AllPokemon
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("results")]
        public NameList[] Names { get; set; }
    }

    public class NameList
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
