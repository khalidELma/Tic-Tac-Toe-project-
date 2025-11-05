using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Tic_Tac_Toe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bool Xo_bool=false;

        enum enPlayre { Playre1,Playre2 };

        enPlayre PlayerTurn = enPlayre.Playre1;
        

        enum enWinner { P1, P2,Draw,GameInprogress };

        struct stGameStatus
        {
           public enWinner enWinner;
           public bool GameOver;
           public  short count;
            
          

        }

        stGameStatus GameStatus;
        
        void EndGame()
        {
            player.Text = "Game Over";
            switch (GameStatus.enWinner)
            {

                case enWinner.P1:
                    winner_text.Text = "Player 1";
                    break;

                case enWinner.P2:
                    winner_text.Text = "Player 2";
                    break;

                default:
                    winner_text.Text = "Draw";
                    break;
            }
            MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        bool checkButton(Button b1, Button b2, Button b3)
        {

            if (b1.Tag.ToString() != "?" && b1.Tag.ToString() == b2.Tag.ToString() && b2.Tag.ToString() == b3.Tag.ToString())
            {

                b1.BackColor = Color.Green;
                b2.BackColor = Color.Green;
                b3.BackColor = Color.Green;

                if(b1.Tag.ToString() == "X")
                {

                    
                    GameStatus.enWinner = enWinner.P1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
                else if(b1.Tag.ToString() == "O")
                {
                    
                    GameStatus.enWinner= enWinner.P2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
                return true;
            }
            GameStatus.GameOver= false;
            return false;
        }
        void checkwinner()
        {
            if (checkButton(button2, button3, button4)) return;
            if (checkButton(button5, button6, button7)) return;
            if (checkButton(button8, button9, button10)) return;

            if (checkButton(button2, button5, button8)) return;
            if (checkButton(button3, button6, button9)) return;
            if (checkButton(button4, button7, button10)) return;

            if (checkButton(button2, button6, button10)) return;
            if (checkButton(button8, button6, button4)) return;

        }

        bool StopGame(bool IsGameOver)
        {
            if (IsGameOver) {
                MessageBox.Show("GameOver", "Restart Game ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                RestartGame();
                return true;
            }

            return false;
        }
        void changeImege(Button btn)
        {

            if (btn.Tag.ToString() == "?")
            {
                switch (PlayerTurn)
                {
                    case enPlayre.Playre1:
                        if (StopGame(GameStatus.GameOver)) return;
                        btn.BackgroundImage = Properties.Resources.X;
                        btn.Tag = "X";
                        PlayerTurn= enPlayre.Playre2;
                        checkwinner();
                        
                        GameStatus.count++;
                        
                        break;
                    case enPlayre.Playre2:
                        if (StopGame(GameStatus.GameOver)) return;
                        btn.BackgroundImage = Properties.Resources.O;
                        btn.Tag="O";
                        PlayerTurn = enPlayre.Playre1;
                        checkwinner();
                        
                        GameStatus.count++;
                        break;

                }

                if(GameStatus.count == 9)
                {
                    GameStatus.GameOver = true;
                    GameStatus.enWinner = enWinner.Draw;
                    checkwinner();
                }
            }

        }
        
    

        void RestButton(Button btn)
        {
            btn.BackgroundImage = Properties.Resources.question_mark_96;
            btn.BackColor = Color.Black;
            btn.Tag = "?";


        }
       
        void RestartGame()
        {
            RestButton(button2);
            RestButton(button3);
            RestButton(button4);
            RestButton(button5);
            RestButton(button6);
            RestButton(button7);
            RestButton(button8);
            RestButton(button9);
            RestButton(button10);

            PlayerTurn=enPlayre.Playre1;
            GameStatus.count = 0;
            GameStatus.GameOver = false;
            GameStatus.enWinner=enWinner.GameInprogress;

            winner_text.Text = "In peogress";


        }

        
        private void Form1_Load(object sender, EventArgs e)
                {

                }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color black = Color.White;
            Pen pen = new Pen(black);
            pen.Width = 5;
            pen.StartCap=System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(pen, 410, 100, 410, 450);
            e.Graphics.DrawLine(pen, 600, 100, 600, 450);
            e.Graphics.DrawLine(pen, 250, 200, 750, 200); 
            e.Graphics.DrawLine(pen, 250, 325, 750, 325);

        }

       

        private void button_Click(object sender, EventArgs e)
        {
            changeImege((Button)sender);
        }

        
       

        private void button1_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            RestartGame();
        }
    }
}
