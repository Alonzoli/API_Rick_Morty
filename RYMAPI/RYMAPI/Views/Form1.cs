using RYMAPI.Controllers;
using RYMAPI.Models;

namespace RYMAPI
{
    public partial class Form1 : Form
    {
        private CharactersControllers CharactersControllers;
       private Characters Characters;

        public Form1()
        {
            InitializeComponent();
            CharactersControllers = new CharactersControllers();
            Characters = new Characters();  
            
        }

        private async void GetCharactes()
        { 
        
        Characters =  await CharactersControllers.GetAllCharacters(); 

            if (Characters != null)
            {
                foreach (var character in Characters?.results!)
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(dgvCharacters);


                    row.Cells[0].Value = character.name;
                    row.Cells[1].Value = character.gender;
                    row.Cells[2].Value = character.species;
                    row.Cells[3].Value = character.origin.name;
                   
                    dgvCharacters.Rows.Add(row);

                }
            }
            else
            {
                MessageBox.Show("no existe la peticion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetCharactes();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
