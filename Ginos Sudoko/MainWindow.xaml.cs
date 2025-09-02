using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ginos_Sudoko
{
    public partial class MainWindow : Window
    {
        private TextBox[,] cells = new TextBox[9, 9];
        private int[,] solution = new int[9, 9];
        private int[,] puzzle = new int[9, 9];
        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
            InitializeBoard();
            GenerateNewPuzzle();
        }

        private void InitializeBoard()
        {
            SudokuGrid.Children.Clear();
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    TextBox tb = new TextBox
                    {
                        FontSize = 20,
                        TextAlignment = TextAlignment.Center,
                        BorderBrush = Brushes.Black,
                        BorderThickness = GetBorderThickness(row, col),
                        MaxLength = 1,
                        VerticalContentAlignment = VerticalAlignment.Center
                    };

                    tb.PreviewTextInput += (s, e) =>
                    {
                      
                        if (!char.IsDigit(e.Text, 0) || e.Text == "0")
                            e.Handled = true;
                    };

                    
                    tb.KeyDown += (s, e) =>
                    {
                        if (e.Key == Key.Back || e.Key == Key.Delete)
                        {
                            var textBox = s as TextBox;
                            if (!textBox.IsReadOnly)
                                textBox.Text = "";
                        }
                    };

                    cells[row, col] = tb;
                    SudokuGrid.Children.Add(tb);
                }
            }
        }

        private Thickness GetBorderThickness(int row, int col)
        {
            
            double left = col % 3 == 0 ? 3 : 1;
            double top = row % 3 == 0 ? 3 : 1;
            double right = col == 8 || col % 3 == 2 ? 3 : 1;
            double bottom = row == 8 || row % 3 == 2 ? 3 : 1;

            return new Thickness(left, top, right, bottom);
        }

        private void GenerateNewPuzzle()
        {
            
            Array.Clear(solution, 0, solution.Length);
            Array.Clear(puzzle, 0, puzzle.Length);

            
            if (SolveSudoku(solution))
            {
               
                Array.Copy(solution, puzzle, solution.Length);

              
                RemoveNumbers();

                
                DisplayPuzzle();
            }
        }

        private bool SolveSudoku(int[,] grid)
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (grid[row, col] == 0)
                    {
                       
                        var numbers = Enumerable.Range(1, 9).OrderBy(x => random.Next()).ToArray();

                        foreach (int num in numbers)
                        {
                            if (IsValidPlacement(grid, row, col, num))
                            {
                                grid[row, col] = num;

                                if (SolveSudoku(grid))
                                    return true;

                                grid[row, col] = 0;
                            }
                        }
                        return false;
                    }
                }
            }
            return true;
        }

        private bool IsValidPlacement(int[,] grid, int row, int col, int num)
        {
            
            for (int x = 0; x < 9; x++)
                if (grid[row, x] == num)
                    return false;

            
            for (int x = 0; x < 9; x++)
                if (grid[x, col] == num)
                    return false;

           
            int startRow = row - row % 3;
            int startCol = col - col % 3;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (grid[i + startRow, j + startCol] == num)
                        return false;

            return true;
        }

        private void RemoveNumbers()
        {
            
            int numbersToRemove = random.Next(45, 56);

            for (int i = 0; i < numbersToRemove; i++)
            {
                int row, col;
                do
                {
                    row = random.Next(9);
                    col = random.Next(9);
                } while (puzzle[row, col] == 0);

                puzzle[row, col] = 0;
            }
        }

        private void DisplayPuzzle()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    var cell = cells[row, col];

                    if (puzzle[row, col] != 0)
                    {
                       
                        cell.Text = puzzle[row, col].ToString();
                        cell.IsReadOnly = true;
                        cell.Background = Brushes.LightGray;
                        cell.FontWeight = FontWeights.Bold;
                        cell.Foreground = Brushes.Black;
                    }
                    else
                    {
                        
                        cell.Text = "";
                        cell.IsReadOnly = false;
                        cell.Background = Brushes.White;
                        cell.FontWeight = FontWeights.Normal;
                        cell.Foreground = Brushes.Blue;
                    }
                }
            }
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            GenerateNewPuzzle();
        }

        private void Hint_Click(object sender, RoutedEventArgs e)
        {
            
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    var cell = cells[row, col];
                    if (!cell.IsReadOnly && string.IsNullOrEmpty(cell.Text))
                    {
                        cell.Text = solution[row, col].ToString();
                        cell.Background = Brushes.LightYellow;
                        cell.IsReadOnly = true;
                        cell.FontWeight = FontWeights.Bold;
                        return;
                    }
                }
            }

            MessageBox.Show("No more hints available!", "Hint", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            bool hasErrors = false;
            bool isComplete = true;
            int correctCount = 0;

            
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    var cell = cells[row, col];
                    if (!cell.IsReadOnly || cell.Background == Brushes.LightYellow)
                    {
                        if (cell.Background == Brushes.LightYellow)
                            continue; 
                        cell.Background = Brushes.White;
                    }
                }
            }

            
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    var cell = cells[row, col];

                    if (string.IsNullOrEmpty(cell.Text))
                    {
                        isComplete = false;
                    }
                    else if (int.TryParse(cell.Text, out int value))
                    {
                        if (value == solution[row, col])
                        {
                            correctCount++;
                            if (!cell.IsReadOnly && cell.Background != Brushes.LightYellow)
                            {
                                cell.Background = Brushes.LightGreen;
                            }
                        }
                        else
                        {
                            hasErrors = true;
                            if (!cell.IsReadOnly)
                            {
                                cell.Background = Brushes.LightCoral;
                            }
                        }
                    }
                }
            }

            
            if (isComplete && !hasErrors)
            {
                MessageBox.Show("🎉 Congratulations! You solved the puzzle perfectly!",
                    "Puzzle Solved!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (hasErrors)
            {
                MessageBox.Show($"Found some errors (highlighted in red). You have {correctCount}/81 correct numbers. Keep going!",
                    "Errors Found", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show($"Good progress! {correctCount}/81 numbers correct. No errors found so far.",
                    "Keep Going!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

      
        private void Solve_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("This will solve the entire puzzle. Are you sure?",
                "Solve Puzzle", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                for (int row = 0; row < 9; row++)
                {
                    for (int col = 0; col < 9; col++)
                    {
                        cells[row, col].Text = solution[row, col].ToString();
                        if (!cells[row, col].IsReadOnly)
                        {
                            cells[row, col].Background = Brushes.LightBlue;
                            cells[row, col].IsReadOnly = true;
                        }
                    }
                }
                MessageBox.Show("Puzzle solved!", "Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}