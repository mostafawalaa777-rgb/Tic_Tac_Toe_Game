using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_ToeGame.Properties;

namespace Tic_Tac_ToeGame
{
    public partial class Form1 : Form
    {
        stGameStatues  GameStatues;
        enPlayer PlayerTurn = enPlayer.Player1;
       enum  enWinner
       {
            Player1,
            Player2,
            Draw,
            GameInProgress
        }
       enum enPlayer
       {
            Player1,
            Player2
       }


       struct stGameStatues
        {
            public bool GameOver ;
            public enWinner Winner;
            public short PlayCount;

        }

        public bool CheckValues(Button btn1, Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.Orange;
                btn2.BackColor = Color.Orange;
                btn3.BackColor = Color.Orange;

                if (btn1.Tag.ToString() == "X")
                {
                    GameStatues.Winner = enWinner.Player1;
                    GameStatues.GameOver = true;
                    EndGame();
                    return true;

                }
                else
                {
                    GameStatues.Winner = enWinner.Player2;
                    GameStatues.GameOver = true;
                    EndGame();
                    return true;
                }
            }
                GameStatues.GameOver = false;
                return false;
        }
        void EndGame ()
        {
            lblTurn.Text = "Game over";
            switch (GameStatues.Winner)
            {
                case enWinner.Player1:
                    lblWinner.Text = "Plater 1";
                    break;

                case enWinner.Player2:
                    lblWinner.Text = "Player 2";
                    break;

                default :
                    lblWinner.Text = "Draw";
                    break;


            }
        }

        public void CheckWinner()
        {
            if(CheckValues (button1,button2, button3)) return;
            if (CheckValues(button1, button4, button7)) return;
            if (CheckValues(button4, button5, button6)) return;
            if (CheckValues(button7, button8, button9)) return;
            if (CheckValues(button2, button5, button8)) return;
            if (CheckValues(button3, button6, button9)) return;
            if (CheckValues(button1, button5, button9)) return;
            if (CheckValues(button3, button5, button7)) return;
        }

        public void ChangeImage(Button btn)
        {
            if(btn.Tag.ToString() == "?" && !GameStatues.GameOver)
            {
                switch(PlayerTurn)
                {
                    case  enPlayer.Player1:
                        {
                            btn.Image = Resources.X;
                            PlayerTurn = enPlayer.Player2;
                            lblTurn.Text = "Player2";
                            GameStatues.PlayCount++;
                            btn.Tag = "X";
                            CheckWinner();
                            break;
                        }
                    case enPlayer.Player2:
                        {
                            btn.Image = Resources.O;
                            PlayerTurn = enPlayer.Player1;
                            lblTurn.Text = "Player1 ";
                            GameStatues.PlayCount++; 
                            btn.Tag = "O";
                            CheckWinner();
                            break;
                        }

                }
            }

            else 
            {
                MessageBox.Show("Wrong Choice", "Worng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if(GameStatues.PlayCount == 9 && !GameStatues.GameOver)
            {
                GameStatues.GameOver = true;
                GameStatues.Winner = enWinner.Draw;
                EndGame();

                //MessageBox.Show("Game Over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangeImage(button1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChangeImage(button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ChangeImage(button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ChangeImage(button4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ChangeImage(button5);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ChangeImage(button6);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ChangeImage(button7);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ChangeImage(button8);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ChangeImage(button9);
        }

        private void RestButton(Button btn)
        {
            btn.Image = Resources.question_mark_96;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;
        }
        private void RestartGame()
        {
            RestButton(button1);
            RestButton(button2);
            RestButton(button3);
            RestButton(button4);
            RestButton(button5);
            RestButton(button6);
            RestButton(button7);
            RestButton(button8);
            RestButton(button9);
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color color = Color.White;
            Pen whitePen = new Pen(color);
            whitePen.Width = 10;


            whitePen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            whitePen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(whitePen, 750, 280, 300, 280);
            e.Graphics.DrawLine(whitePen, 300, 420, 750, 420);

            //draw Vertical lines
            e.Graphics.DrawLine(whitePen, 440, 155, 440, 550);
            e.Graphics.DrawLine(whitePen, 610, 155, 610, 550);


        }
    }
}