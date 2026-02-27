// Using built-in libraries for Windows Forms and the tools within the app, including labels, buttons, text boxes, lists, images, message boxes, links, etc
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// Name of my project where all my forms and code is stored
namespace WindowsFormsApp2
{
    // Represents the GUI's Main/starting window of my project
    public partial class frmRecipe : Form
    {
        // Variable that stores my recipe information 
        private Recipe recipe;
        // Variable for ok button
        private Button btnOk;

        private SoundPlayer typingSound = new SoundPlayer("typing.wav");

        // Runs when the form is created, contains what the recipe is, it's properties, the stored ingredients and the image location 
        public frmRecipe(Recipe recipeObj)
        {
            // Checks to see if the recipe object is empty
            if (recipeObj == null)
            {
                // Shows error message to the user
                MessageBox.Show("Recipe object is null!");
                // Closes the window
                this.Close();
                // Stops building the form object
                return;
            }

            // Saves the recipe that was passed into the form; name, ingredients and image
            recipe = recipeObj;

            // Sets up all the buttons, labels, and controls
            InitializeComponent();
            // Customizes the form and fills with all the recipe information
            SetupForm();
            // Creates the picturebox object
            PictureBox pictureBox = new PictureBox();
        }

        // Setups how the form is structured 
        private void SetupForm()
        {
            // Form settings
            this.Text = "Hello Kitty Cookbook"; // Sets the title for my Recipe Card at the top of the window
            this.ClientSize = new Size(500, 605); // Sets the size of the area where the title will be displayed 
            this.StartPosition = FormStartPosition.CenterScreen; // Sets the title to appear in the center of the screen 

            // Label for recipe text
            lblRecipeText.AutoSize = false; // Turns off automatic resizing so I can control it manually
            lblRecipeText.Size = new Size(440, 380); // Sets the width and height of the label 
            lblRecipeText.Location = new Point(20, 20); // Sets the position of where the label appears (left, top)
            lblRecipeText.Font = new Font("Arial", 10, FontStyle.Regular); // Sets the font style of the text 
            lblRecipeText.Text = ""; // Clears any text that was already inside the label 
            this.Controls.Add(lblRecipeText); // Adds the lable to the form 

            // Picture Box
            pictureBoxRecipe = new PictureBox(); // Creates a picture box to dipslay the recipe image 
            pictureBoxRecipe.Image = recipe.Image; // Sets the picutre box image to the corresponding recipe's image
            pictureBoxRecipe.Size = new Size(350, 300); // Sets the size of the image box
            pictureBoxRecipe.Location = new Point(50, 350); // Sets the position of where the image appears from 
            pictureBoxRecipe.SizeMode = PictureBoxSizeMode.StretchImage; // Stretches the image to fit to the picutre box
            this.Controls.Add(pictureBoxRecipe); // Adds the picture box to the form 

            // Builds the Cookbook style recipe text; the title, line separators, recipe name, recipe ingredients, and insturctions
            StringBuilder sb = new StringBuilder(); // Builds the text for the recipe line by line
            sb.AppendLine("*********************************************************************************");
            sb.AppendLine("                                Hello Kitty Cookbook   ");
            sb.AppendLine("==================================================\n");
            sb.AppendLine("Recipe: " + recipe.Name); // Adds the Recipe section heading 
            sb.AppendLine(" --------------------------------------------------------------------------------\n");
            sb.AppendLine("Ingredients: "); // Adds the Ingredients section heading 
            foreach (var ing in recipe.Ingredients) // Loops throught each ingredient in the recipe 
            {
                sb.AppendLine("  . " + ing); // Adds a bullet point to each ingredient 
            }
            sb.AppendLine("\n\nInstructions: \n"); // Adds the Instructions section heading 
            sb.AppendLine(" 1. Gather all ingredients.");
            sb.AppendLine(" 2. Mix ingredients using your favorite method.");
            sb.AppendLine(" 3. Enjoy your delicious " + recipe.Name + "! \n");
            sb.AppendLine("***********************************************************************************\n");
            sb.AppendLine("       Have Fun Cooking!           ");

            lblRecipeText.Text = sb.ToString(); // Adds all the text into the label to display to the user
        }
        // Button created to exit the recipe card 
        private void btnOk_Click(object sender, EventArgs e)
        {
            // Closes the form 
            this.Close();   
        }

        // Sets up controls on the form
        private void InitializeComponent()
        {
            // Used to load my images from resources
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRecipe));
            // Creates the button object 
            this.btnOk = new System.Windows.Forms.Button();
            // Creates the label object 
            this.lblRecipeText = new System.Windows.Forms.Label();
            // Creates the picture box object
            this.pictureBoxRecipe = new System.Windows.Forms.PictureBox();
            // Process to create the form; add controls, set sizing and positions, and change property values
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRecipe)).BeginInit();
            // Stops the form from manipulating the controls while it's being configured 
            this.SuspendLayout();
            
            // Sets where the buttons position on the form 
            this.btnOk.Location = new System.Drawing.Point(412, 560);
            // Name property for button 
            this.btnOk.Name = "btnOk";
            // Sets the size of the button 
            this.btnOk.Size = new System.Drawing.Size(70, 30);
            // Sets the tab order control to third when the user presses the tab key
            this.btnOk.TabIndex = 2;
            // Sets the text displayed on the button 
            this.btnOk.Text = "Ok";
            // Sets the back color for button 
            this.btnOk.UseVisualStyleBackColor = true;
            // Links the assocaited method to the button click 
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            
            // Allows the label to shrink or grow
            this.lblRecipeText.AutoSize = true;
            //  Sets the x-left and y-top position points of the label on the form 
            this.lblRecipeText.Location = new System.Drawing.Point(20, 20);
            // Sets the name of label 
            this.lblRecipeText.Name = "lblRecipeText";
            // Sets the size of the label (width, height)
            this.lblRecipeText.Size = new System.Drawing.Size(0, 16);
            // Sets the tab order of the label control to second when the user presses the tab key
            this.lblRecipeText.TabIndex = 1;
            
            // Sets the x-left and y-top position points of the picture box on the form 
            this.pictureBoxRecipe.Location = new System.Drawing.Point(52, 590);
            // Sets the name of the picture box 
            this.pictureBoxRecipe.Name = "pictureBoxRecipe";
            // Sets the size of the picture box (width, height)
            this.pictureBoxRecipe.Size = new System.Drawing.Size(400, 200);
            // Sets the tab order control to first when the user presses the tab key
            this.pictureBoxRecipe.TabIndex = 0;
            // Prevents the user from using the picture box as a selection when tabbing
            this.pictureBoxRecipe.TabStop = false;
            
            // Sets the background color of the form  
            this.BackColor = System.Drawing.Color.Thistle;
            // Sets the window size of the form 
            this.ClientSize = new System.Drawing.Size(1099, 1411);
            // Adds the picture box to the form 
            this.Controls.Add(this.pictureBoxRecipe);
            // Adds the recipe text label to the form 
            this.Controls.Add(this.lblRecipeText);
            // Adds the ok button to the form 
            this.Controls.Add(this.btnOk);
            // Makes the border of the button 3D style 
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            // Sets the hello kitty window icon 
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            // Name value of the form 
            this.Name = "frmRecipe";
            // Process that tells the picutre box it's done setting up and is ready to display the image
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRecipe)).EndInit();
            // Tells the from to continue arranging the controls again
            this.ResumeLayout(false);
            // Ensures all the controls are arranged properly and display correctly; sizing, positioning & alingment
            this.PerformLayout();

        }
    }
}
