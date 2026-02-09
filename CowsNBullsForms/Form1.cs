namespace CowsNBullsForms
{
    public partial class Form1 : Form
    {
        int cowbullNum = 0;
        Random rng = new Random();
        public Form1()
        {
            InitializeComponent();
        }
        //
        // a 4 digit number is generated (Cow Bull Num)
        // can't start with 0 and has no repeating digits
        // the user enters a number
        // same rules apply to user number
        // compare user number with Cow Bull Num
        // if they are the same it's a win
        // if not,
        // if a digit is present and in the correct position that's a bull
        // if a digit is present and not in the correct position that's a cow
        // CBN = 1234,  user = 4256
        // 4 is in the number but not in the same place 1 cow
        // 2 is in the number and in the same place 1 bull
        // 5 and 6 not in the number
        // 4213
        // 3 cows and 1 bull
        // you need to show how many cows and bulls there are by using the pictureboxes
        // 1 cow and 1 bull are demonstrated in the btnCheck_Click

        private void btnCheck_Click(object sender, EventArgs e)
        {
            
            pictureBox1.Image = Image.FromFile("bulls.gif");
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
          
            PictureBox[] pictures = { pictureBox1, pictureBox2, pictureBox3, pictureBox4 };
            pictures[1].Image = Image.FromFile("cow.gif");
            pictures[1].SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void setCowBullNum()
        {
            cowbullNum = rng.Next(1000,10000);
        }
        private bool checkNum(int num)
        {
            // valid if no repeats, 4 digits and first digit is not 0
            if(num.ToString().Length != 4)
            {
                return false; 
            }

            return true;
        }
        private bool noRepeats(int num)
        {

            // invalid if any of the digits are repeated


            return true;
        }
        private int numCows(int num)
        {
            // cows are present in a different location
            return 0;
        }
        private int numBulls(int num)
        {
            // bulls are present in the same location
            return 0;
        }
            
    }
}
