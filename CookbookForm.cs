// Using built-in libraries for Windows Forms and the tools within the app, including labels, buttons, images, list boxes, message boxes, and picture boxes 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// Name of my project where all my forms and code is stored
namespace WindowsFormsApp2
{
    // Represents an additional form in my project 
    public partial class CookbookForm : Form
    {
        // Array that stores all recipes
        Recipe[] recipeArray;
        // Array that stores all instructions for each recipe
        string[][] instructionsArray;
        // Keeps track of which recipe is currently displayed
        int currentIndex = 0;
        // Displays the recipe image
        PictureBox pictureBoxRecipe;
        // Displays the recipe text; both ingredients and instructions
        Label lblRecipeText;
        // Button to move forward through the cookbook
        Button btnNext;
        // Button to move backward through the cookbook 
        Button btnPrevious;
        // Button to close the cookbook
        Button btnClose;

        // Runs when the form is created
        public CookbookForm(Recipe[] recipes, string[][] instructions)
        {
            // If recipes array is empty, stop running and display error
            if (recipes == null || instructions == null)
                throw new ArgumentNullException("Recipe or instruction array is null.");

            // If the number of recipes does not match the number of instructions, stop running and display error
            if (recipes.Length != instructions.Length)
                throw new Exception("Recipe array and instruction array must match.");

            // Passing in array into the class variable 
            this.recipeArray = recipes;
            // Passing in array into the class variable 
            this.instructionsArray = instructions;
            // Builds and designs the form manually 
            InitializeCookbookForm();
            // Displays the first recipe when the form opens
            DisplayRecipe(currentIndex);
            
        }

        // Method that builds the entire cookbook form window manually 
        private void InitializeCookbookForm()
        {
            // Form settings
            this.Text = "Hello Kitty Cookbook"; // Sets the title for my Recipe Card at the top of the window
            this.ClientSize = new Size(480, 650); // Sets the size (width, height) of the area where the title will be displayed 
            this.StartPosition = FormStartPosition.CenterScreen; // Sets the title to appear in the center of the screen 
            this.BackColor = Color.Thistle; // Sets the background color of the form
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // Prevents the resizing of the form
            this.MaximizeBox = false; // Removes the maximize button 

            // Label for recipe text
            lblRecipeText = new Label(); // Creates new label for my recipe 
            lblRecipeText.AutoSize = false; // Turns off automatic resizing so I can control it manually
            lblRecipeText.Size = new Size(440, 420); // Sets the size (width, height) of the label 
            lblRecipeText.Location = new Point(20, 20); // Sets the position of where the label appears (x-left, y-top)
            lblRecipeText.Font = new Font("Arial", 10, FontStyle.Regular); // Sets the font style of the text 
            this.Controls.Add(lblRecipeText); // Adds the label to the form 

            // Picture Box
            pictureBoxRecipe = new PictureBox(); // Creates a picture box to dipslay the recipe image 
            pictureBoxRecipe.Size = new Size(330, 290); // Sets the size of the image box
            pictureBoxRecipe.Location = new Point(20, 350); // Sets the position of where the image appears from (x-left, y-top)
            pictureBoxRecipe.SizeMode = PictureBoxSizeMode.StretchImage; // Stretches the image to fit to the picutre box
            pictureBoxRecipe.BorderStyle = (BorderStyle)FormBorderStyle.FixedSingle; // Adds a border
            this.Controls.Add(pictureBoxRecipe); // Adds the picture box to the form 

            // Previous Button 
            btnPrevious = new Button(); // Creates the button 
            btnPrevious.Text = "Previous"; // Sets the text for the button 
            btnPrevious.Size = new Size(100, 40); // Sets the size of the button (width, height)
            btnPrevious.Location = new Point(365, 460); // Sets the position of where the button appears from (x-left, y-top)
            btnPrevious.Click += BtnPrevious_Click; // Method that runs when the button is clicked
            this.Controls.Add(btnPrevious); // Adds the button to the form

            // Next Button
            btnNext = new Button(); // Creates the button 
            btnNext.Text = "Next"; // Sets the text for the button 
            btnNext.Size = new Size(100, 40); // Sets the size of the button (width, height)
            btnNext.Location = new Point(365, 520); // Sets the position of where the button appears from (x-left, y-top)
            btnNext.Click += BtnNext_Click; // Method that runs when the button is clicked
            this.Controls.Add(btnNext); // Adds the button to the form

            // Close Button
            btnClose = new Button(); // Creates the button 
            btnClose.Text = "Close"; // Sets the text for the button 
            btnClose.Size = new Size(100, 40); // Sets the size of the button (width, height)
            btnClose.Location = new Point(365, 580); // Sets the position of where the button appears from (x-left, y-top)
            btnClose.Click += BtnClose_Click; // Method that runs when the button is clicked
            this.Controls.Add(btnClose); // Adds the button to the form
        }

        // Runs when the Next button is clicked 
        private void BtnNext_Click(object sender, EventArgs e)
        {
            // Move forward to the next recipe
            currentIndex++;
            // After all recipes have been passed, Loop back to the first recipe
            if (currentIndex >= recipeArray.Length) 
                currentIndex = 0;
            // Shows the recipe 
            DisplayRecipe(currentIndex);
        }

        // Runs when the Previous button is clicked
        private void BtnPrevious_Click(object sender, EventArgs e)
        {
            // Move backward to the previous recipe
            currentIndex--;
            // Loops back to the last recipe 
            if (currentIndex < 0)
                currentIndex = recipeArray.Length -1;
            // Shows the recipe
            DisplayRecipe(currentIndex);
        }
        // Runs when the Close button is clicked
        private void BtnClose_Click(object sender, EventArgs e)
        {
            // Closes the cookbook window
            this.Close();
        }

        // Method that displays a recipe based on it's index; position
        private void DisplayRecipe(int index)
        {
            // Tries to run the code safely but if an error happens, catch will handle it
            try
            {
                // Ensures the index is valid
                if (index < 0 || index >= recipeArray.Length)
                    throw new IndexOutOfRangeException();

                // Gets the recipe from the array
                Recipe recipe = recipeArray[index];

                // Displays the recipe image
                pictureBoxRecipe.Image = recipe.Image;


                // Builds the Cookbook style recipe text; the title, line separators, recipe name, recipe ingredients, and insturctions
                StringBuilder sb = new StringBuilder(); // Builds the text for the recipe line by line
                sb.AppendLine("*********************************************************************************");
                sb.AppendLine("                                Hello Kitty Cookbook   ");
                sb.AppendLine("==================================================\n");
                sb.AppendLine("Recipe: " + recipe.Name); // Adds the Recipe section heading 
                sb.AppendLine(" --------------------------------------------------------------------------------\n");
                sb.AppendLine("Ingredients: "); // Adds the Ingredients section heading 
                foreach (string ing in recipe.Ingredients) // Loops throught each ingredient in the recipe 
                {
                    sb.AppendLine("  . " + ing); // Adds a bullet point to each ingredient 
                }
                sb.AppendLine("\n\nInstructions: \n"); // Adds the Instructions section heading 
                foreach (string step in instructionsArray[index]) // Loops throught each instruction in the recipe 
                {
                    sb.AppendLine("  - " + step); // Adds a bullet point to each ingredient 
                }
                sb.AppendLine(" --------------------------------------------------------------------------------\n");
                sb.AppendLine("       Have Fun Cooking!           \n");

                lblRecipeText.Text = sb.ToString(); // Adds all the text inside the label 
            }
            // Runs if any error occurs inside the try block and stores it in ex to show details of the error
            catch (Exception ex)
            {
                // Error message displayed if something goes wrong 
                MessageBox.Show("Error displaying recipe: \n" + ex.Message);
            }
        }
        
    }
}
