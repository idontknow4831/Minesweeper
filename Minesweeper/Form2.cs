using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Minesweeper
{
    public partial class Form2 : Form
    {
        private int gridSize;
        private int numberOfMines;
        private bool[,] isMine;
        private Button[,] buttons;
        private bool[,] revealed;
        private int[,] flagState;
        private bool firstClick = true;

        //инициализација на големина и мини/бомби од форум1

        public Form2(int size, int mines)
        {
            InitializeComponent();
            gridSize = size;
            numberOfMines = mines;
        }

        //формирање на мрежата

        private void Form2_Load(object sender, EventArgs e)
        {
            buttons = new Button[gridSize, gridSize];
            revealed = new bool[gridSize, gridSize];
            flagState = new int[gridSize, gridSize];

            //големина на екранот на целата мрежа и големина на копчињата на мрежата

            int boardArea = 600;
            int buttonSize = boardArea / gridSize;

            //создавање на мрежа од копчиња

            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    Button buttonA = new Button();
                    buttonA.Size = new Size(buttonSize, buttonSize);
                    buttonA.Location = new Point(col * buttonSize, row * buttonSize);
                    buttonA.Tag = (row, col);
                    buttonA.MouseDown += buttonA_MouseDown;
                    buttonA.Font = new Font("Arial", buttonSize / 3, FontStyle.Bold);

                    //прикажи ги копчињата на екран

                    this.Controls.Add(buttonA);

                    //зачување на позиции на копчињата

                    buttons[row, col] = buttonA;
                }
            }

            //поставање на големината на форумот

            this.ClientSize = new Size(boardArea, boardArea);
        }

        //поставање на мини/бомби

        private void placeMines(int safeRow, int safeCol)
        {

            //креирање на мрежа со сето false

            isMine = new bool[gridSize, gridSize];

            Random randomNum = new Random();
            int minesPlaced = 0;

            //ставање на мини/бомби на случањи места

            while (minesPlaced < numberOfMines)
            {
                int row = randomNum.Next(gridSize);
                int col = randomNum.Next(gridSize);

                //безбедната зона е секугаш првото копче претиснето и 8 копчиња околу него
                //безбедна зона во која неможе да има мини/бомби

                bool insideSafeZone = row >= safeRow - 1 && row <= safeRow + 1 &&
                                      col >= safeCol - 1 && col <= safeCol + 1;

                //ако цлучајно избереното копче не е во безбедна зона
                //или на копче кое веке има мина/бомба, стави мина/бомба

                if (!insideSafeZone && !isMine[row, col])
                {
                    isMine[row, col] = true;
                    minesPlaced++;
                }
            }
        }

        //како реагира копчето според дале се користи десен или лев клик

        private void buttonA_MouseDown(object sender, MouseEventArgs e)
        {

            //претиснато копче

            Button clicked = (Button)sender;
            var (row, col) = ((int, int))clicked.Tag;

            //проверка дали со глувчето го претиснавме десен или лев клик

            if (e.Button == MouseButtons.Left)
            {
                revealButtonSquare(clicked, row, col);
            }
            else if (e.Button == MouseButtons.Right)
            {
                toggleFlag(clicked, row, col);
            }
        }

        //освен ако е прв клик или ако копчето е откриено веке
        //смени во празно ако 0, смени во знаме(flag) ако 1, смени во ? ако 2

        private void toggleFlag(Button buttonA, int row, int col)
        {
            if (firstClick)
                return;

            if (revealed[row, col])
                return;

            flagState[row, col] = (flagState[row, col] + 1);

            if (flagState[row, col] == 3)
            {
                flagState[row, col] = 0;
            }

            switch (flagState[row, col])
            {
                case 0:
                    buttonA.Text = "";
                    break;
                case 1:
                    buttonA.Text = "F";
                    break;
                case 2:
                    buttonA.Text = "?";
                    break;
            }

            //проверка дали е завршена играта

            checkWinCondition();
        }

        //откирвање на копче

        private void revealButtonSquare(Button buttonA, int row, int col)
        {

            //првиот клик ја означува безбедната зона и ги поставува мините/бомбите

            if (firstClick)
            {
                placeMines(row, col);
                firstClick = false;
            }

            //ако откриено или означено со F или ?, излези од овој дел

            if (revealed[row, col])
                return;

            if (flagState[row, col] != 0)
                return;

            //означи како откриено

            revealed[row, col] = true;

            //ако мина/бомба, откри ја целат мрежа

            if (isMine[row, col])
            {
                revealAllButtonSquares();
                MessageBox.Show("You lose!");
                return;
            }

            //ако 0 е откриено, се откиват сите соседи
            //и ако соседот е 0 сите соседи на соседот се откиват

            int adjacentMines = countAdjacentMines(row, col);
            buttonA.Text = adjacentMines.ToString();

            if (adjacentMines == 0)
            {
                for (int r = row - 1; r <= row + 1; r++)
                {
                    for (int c = col - 1; c <= col + 1; c++)
                    {

                        //прескокни ја средината на 3x3
                        //прескокни ако е надвор од мрежата

                        if (r == row && c == col)
                            continue;

                        if (r < 0 || r >= gridSize || c < 0 || c >= gridSize)
                            continue;

                        //рекурзија на секое откриено копче

                        revealButtonSquare(buttons[r, c], r, c);
                    }
                }
            }

            //проверка дали е завршена играта

            checkWinCondition();
        }

        //бројач на соседни мини/бомби во 3x3 простор

        private int countAdjacentMines(int row, int col)
        {
            int count = 0;

            for (int r = row - 1; r <= row + 1; r++)
            {
                for (int c = col - 1; c <= col + 1; c++)
                {
                    if (r == row && c == col)
                        continue;

                    if (r < 0 || r >= gridSize || c < 0 || c >= gridSize)
                        continue;

                    if (isMine[r, c])
                        count++;
                }
            }

            return count;
        }

        //откриј ги сите копчиња

        private void revealAllButtonSquares()
        {
            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    Button buttonA = buttons[row, col];

                    if (isMine[row, col])
                    {
                        buttonA.Text = "X";
                    }
                    else
                    {
                        int adjacentMines = countAdjacentMines(row, col);
                        buttonA.Text = adjacentMines.ToString();
                    }

                    buttonA.Enabled = false;
                }
            }
        }

        //условот за победа на играта

        private void checkWinCondition()
        {
            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {

                    //ако е мина/бомба провери дали има знаме(F)

                    if (isMine[row, col])
                    {
                        if (flagState[row, col] != 1)
                            return;
                    }

                    //ако не е мина/бомба провери дали е откриено

                    else
                    {
                        if (!revealed[row, col])
                            return;
                    }
                }
            }
            MessageBox.Show("You win!");
        }
    }
}
