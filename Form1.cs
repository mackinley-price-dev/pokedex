using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Cache;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pokedex
{
    public partial class Form1 : Form
    {
        /// Call API for all pokemon 
        const string AllPokemonURL = "https://pokeapi.co/api/v2/pokemon?limit=99999";
        ///Call API for single pokemon 
        const string PokemonURL = "https://pokeapi.co/api/v2/pokemon/"; // add pokemon id after 
        /// <summary>
        /// Send an htpp request to the api 
        /// </summary>
        /// <param name="url"> API URL </param>
        /// <returns>JSON string</returns>
        string HttpRequest(string url)
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response = client.GetAsync(url).Result;
            return response.Content.ReadAsStringAsync().Result;
        }
        /// <summary>
        /// Get all pokemon IDs and name and update the GUI 
        /// </summary>
        void LoadAllPokemon()
        {
            string jsonString = HttpRequest(AllPokemonURL);
            AllPokemon pokemon = JsonSerializer.Deserialize<AllPokemon>(jsonString);
            //Update the spinner maximum value
            idUpDown.Maximum = pokemon.Count;
            //Update the combo box with the pokemon names 
            foreach(NameList name in pokemon.Names)
            {
                nameBox.Items.Add(name.Name);
            }

            //select the first pokemon 
            nameBox.SelectedIndex = 0; 
                
        }
        public Form1()
        {
            InitializeComponent();
            LoadAllPokemon();
        }
        /// <summary>
        /// Sync the value of the combo box to match the value of the spinner 
        /// </summary>
        private void IdValueChanged(object sender, EventArgs e)
        {
            nameBox.SelectedIndex = (int)idUpDown.Value-1; 
        }

        private void NameIndexChanged(object sender, EventArgs e)
        {
            idUpDown.Value = nameBox.SelectedIndex + 1;
        }

        private void OnChooseClick(object sender, EventArgs e)
        {
            string jsonString = HttpRequest(PokemonURL + nameBox.SelectedItem);
            Pokemon pokemon = new Pokemon(jsonString);
            titleLabel.Text = $"{pokemon.id} - {pokemon.name}";
            pokemonPicture.ImageLocation = pokemon.pictureURL;
        }

        void UpdateIdName()
        {
            titleLabel.Text = $"{idUpDown.Value} - {nameBox.Text}";
        }
    }
}
