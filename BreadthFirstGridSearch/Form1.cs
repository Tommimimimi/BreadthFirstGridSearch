namespace BreadthFirstGridSearch
{
    public partial class Form1 : Form
    {
        int[,] maze;
        int mazeX;
        int mazeY;
        Random rnd = new Random();

        int cellsize = 30;

        int enemyX;
        int enemyY;
        int enemySpeed;
        Rectangle enemy;

        int playerX;
        int playerY;
        int playerSpeed;

        enum Direction { Left, Right, Up, Down, None }
        Direction currentDirection = Direction.Right;
        Direction nextDirection = Direction.Right;
        Rectangle player;

        // Added this field to persist enemy's next target cell between ticks
        private Point enemyTargetPosition;

        public Form1()
        {
            InitializeComponent();

            mazeX = rnd.Next(11, 14);
            mazeY = rnd.Next(16, 20);
            mazeX = mazeX * 2 + 1;
            mazeY = mazeY * 2 + 1;

            maze = new int[mazeX, mazeY];
            CreateMaze();

            ClientSize = new Size(mazeY * cellsize, mazeX * cellsize);

            playerX = cellsize;
            playerY = cellsize;
            playerSpeed = cellsize / 6;
            player = new Rectangle(playerX, playerY, cellsize, cellsize);

            enemyX = (mazeY - 2) * cellsize;
            enemyY = (mazeX - 2) * cellsize;
            enemySpeed = cellsize / 8;
            enemy = new Rectangle(enemyX, enemyY, cellsize, cellsize);

            enemyTargetPosition = new Point(enemy.X, enemy.Y);

            timer1.Interval = 16;

            this.DoubleBuffered = true;
        }

        private void setMazeValOne()
        {
            for (int i = 0; i < mazeX; i++)
            {
                for (int j = 0; j < mazeY; j++)
                {
                    maze[i, j] = 1;
                }
            }
        }

        private void mazePathing(int row, int col)
        {
            maze[row, col] = 0;

            List<Direction> directions = new List<Direction>
            {
                Direction.Up, Direction.Down, Direction.Left, Direction.Right
            };

            for (int i = 0; i < directions.Count; i++)
            {
                int swapIndex = rnd.Next(i, directions.Count);
                var temp = directions[i];
                directions[i] = directions[swapIndex];
                directions[swapIndex] = temp;
            }

            foreach (var direction in directions)
            {
                int newRow = row;
                int newCol = col;

                switch (direction)
                {
                    case Direction.Up:
                        newRow = row - 2;
                        break;
                    case Direction.Down:
                        newRow = row + 2;
                        break;
                    case Direction.Left:
                        newCol = col - 2;
                        break;
                    case Direction.Right:
                        newCol = col + 2;
                        break;
                }
                if (newRow > 0 && newRow < mazeX && newCol > 0 && newCol < mazeY
                    && maze[newRow, newCol] == 1)
                {
                    maze[(row + newRow) / 2, (col + newCol) / 2] = 0;
                    mazePathing(newRow, newCol);
                }
            }
        }
        private bool IsValidMove(int newX, int newY)
        {
            Rectangle newRect = new Rectangle(newX, newY, player.Width, player.Height);

            for (int row = 0; row < mazeX; row++)
            {
                for (int col = 0; col < mazeY; col++)
                {
                    if (maze[row, col] == 1)
                    {
                        Rectangle mazeWall = new Rectangle(col * cellsize, row * cellsize, cellsize, cellsize);
                        if (newRect.IntersectsWith(mazeWall))
                        {
                            return false;
                        }
                    }
                }
            }
            if (newX < 0 || newY < 0 || newX + player.Width > ClientSize.Width || newY + player.Height > ClientSize.Height)
                return false;
            return true;
        }
        private void MovePlayer()
        {
            //movement attempt variables
            int tryX = playerX;
            int tryY = playerY;

            switch (nextDirection)
            {
                //up and down
                case Direction.Up:
                    tryY -= playerSpeed;
                    break;
                case Direction.Down:
                    tryY += playerSpeed;
                    break;
                //left and right
                case Direction.Left:
                    tryX -= playerSpeed;
                    break;
                case Direction.Right:
                    tryX += playerSpeed;
                    break;
            }

            //checks if the new x or y is valid then sets
            //the players new coordinates and direction
            if (IsValidMove(tryX, tryY))
            {
                playerX = tryX;
                playerY = tryY;
                currentDirection = nextDirection;
            }
            else
            {
                //reset test variables if they were invalid
                tryX = playerX;
                tryY = playerY;
                //continue going in the current direction 
                switch (currentDirection)
                {
                    case Direction.Up:
                        tryY -= playerSpeed;
                        break;
                    case Direction.Down:
                        tryY += playerSpeed;
                        break;
                    case Direction.Left:
                        tryX -= playerSpeed;
                        break;
                    case Direction.Right:
                        tryX += playerSpeed;
                        break;
                }
                //checking for collision on current direction
                if (IsValidMove(tryX, tryY))
                {
                    playerX = tryX;
                    playerY = tryY;
                }
            }
            //paint new player rectangle
            player = new Rectangle(playerX, playerY, cellsize, cellsize);
            //force refresh
            Invalidate();
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                //movement up, down, left, right respectively
                case Keys.W:
                    nextDirection = Direction.Up;
                    break;
                case Keys.S:
                    nextDirection = Direction.Down;
                    break;
                case Keys.A:
                    nextDirection = Direction.Left;
                    break;
                case Keys.D:
                    nextDirection = Direction.Right;
                    break;
            }
        }


        private void deadEndRemove()
        {
            for (int row = 1; row < mazeX - 1; row++)
            {
                for (int col = 1; col < mazeY - 1; col++)
                {
                    int walls = 0;
                    Direction? oppositeOpenCell = null;

                    if (maze[row - 1, col] == 1) { walls++; }
                    else { oppositeOpenCell = Direction.Down; }

                    if (maze[row + 1, col] == 1) { walls++; }
                    else { oppositeOpenCell = Direction.Up; }

                    if (maze[row, col - 1] == 1) { walls++; }
                    else { oppositeOpenCell = Direction.Right; }

                    if (maze[row, col + 1] == 1) { walls++; }
                    else { oppositeOpenCell = Direction.Left; }

                    if (walls == 3)
                    {
                        switch (oppositeOpenCell)
                        {
                            case Direction.Left:
                                maze[row, col - 1] = 0;
                                break;
                            case Direction.Right:
                                maze[row, col + 1] = 0;
                                break;
                            case Direction.Up:
                                maze[row - 1, col] = 0;
                                break;
                            case Direction.Down:
                                maze[row + 1, col] = 0;
                                break;
                        }
                    }
                }
            }
        }
        private void boundaryReadd()
        {
            for (int i = 0; i < mazeX; i++)
            {
                maze[i, 0] = 1;
            }
            for (int col = 0; col < mazeY; col++)
            {
                maze[mazeX - 1, col] = 1;
            }
            for (int i = 0; i < mazeY; i++)
            {
                maze[0, i] = 1;
            }
            for (int row = 0; row < mazeX; row++)
            {
                maze[row, mazeY - 1] = 1;
            }
        }

        private void CreateMaze()
        {
            setMazeValOne();
            mazePathing(1, 1);
            deadEndRemove();
            boundaryReadd();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            for (int row = 0; row < mazeX; row++)
            {
                for (int col = 0; col < mazeY; col++)
                {
                    if (maze[row, col] == 1)
                        g.FillRectangle(Brushes.Blue, col * cellsize, row * cellsize, cellsize, cellsize);
                    else
                        g.FillRectangle(Brushes.Black, col * cellsize, row * cellsize, cellsize, cellsize);
                }
            }
            g.FillRectangle(Brushes.Yellow, player);
            g.FillRectangle(Brushes.Red, enemy);
        }

        private Point GetNextMoveBFS(Point start, Point end)
        {
            //stores visited cells as booleans in a 2 dimensional array
            //visited cells marked true
            bool[,] visitedCells = new bool[mazeX, mazeY];

            //does the same but stores parent points
            //helps reconstruct paths
            Point[,] origin = new Point[mazeX, mazeY];

            //the queue for the travel of the fastest path
            Queue<Point> queue = new Queue<Point>();


            //queues the start point then marks it as visited
            queue.Enqueue(start);
            visitedCells[start.Y, start.X] = true;

            //defines the different directions using points, which
            //i can then use to add to the current position to check
            Point[] directions = { new Point(0, -1), new Point(0, 1), new Point(-1, 0), new Point(1, 0) };

            //loops until all directions are explored
            while (queue.Count > 0)
            {
                //dequeue current point then check if the current point has reached the end
                Point current = queue.Dequeue();

                if (current == end)
                {
                    //backtrack to find first step then
                    //follows the origin chain using this
                    Point step = end;
                    while (origin[step.Y, step.X] != start)
                    {
                        step = origin[step.Y, step.X];
                    }
                    //returns first move
                    return step;
                }
                //goes through each direction
                foreach (Point p in directions)
                {
                    //create test values using each points X and Y value(0, 1, -1)
                    int newX = current.X + p.X;
                    int newY = current.Y + p.Y;

                    //checks that the cell is not visited and is not a wall
                    if (!visitedCells[newY, newX] && maze[newY, newX] == 0)
                    {
                        //marks cell as visited
                        visitedCells[newY, newX] = true;
                        //store current point as origin
                        origin[newY, newX] = current;
                        //creates new point for exploration
                        queue.Enqueue(new Point(newX, newY));
                    }
                }
            }
            //if path not found returns back to the start (no move)
            return start;
        }
        private int Distance(int a, int b)
        {
            //returns distance between greatest point and lowest point ensuring that
            //a positive value should be returned(due to neither coordinates being negative)
            if (a > b)
            {
                return a - b;
            }
            else
            {
                return b - a;
            }
        }

        private int MoveTowards(int current, int target, int speed)
        {
            //checks if current is more left/above target
            if (current < target)
            {
                int next = current + speed;

                if (next > target) { return target; }
                else { return next; }
            }

            //checks if current is more right/below target
            else if (current > target)
            {
                int next = current - speed;

                if (next < target) { return target; }
                else { return next; }
            }
            //otherwise the current position = target thus will remain
            else
            {
                return current;
            }
        }
        private void ResetGame()
        {
            //generate maze
            CreateMaze();

            //reset positions
            playerX = cellsize;
            playerY = cellsize;
            player = new Rectangle(playerX, playerY, cellsize, cellsize);
            currentDirection = Direction.Right;
            nextDirection = Direction.Right;

            //reset enemy position
            enemyX = (mazeY - 2) * cellsize;
            enemyY = (mazeX - 2) * cellsize;
            enemy = new Rectangle(enemyX, enemyY, cellsize, cellsize);

            //reset target position for enemy
            enemyTargetPosition = new Point(enemy.X, enemy.Y);
        }

        private void moveEnemy()
        {
            //calculate how far away enemy is in both X and Y coordinates
            if (Distance(enemy.X, enemyTargetPosition.X) < enemySpeed && Distance(enemy.Y, enemyTargetPosition.Y) < enemySpeed)
            {
                //creates points for both enemy and player
                Point enemyCell = new Point(enemy.X / cellsize, enemy.Y / cellsize);
                Point playerCell = new Point(player.X / cellsize, player.Y / cellsize);

                //creates point for enemy to move to using current fastest path
                Point nextCell = GetNextMoveBFS(enemyCell, playerCell);

                //sets target as the new cell, makes sure they can only move on snaps
                enemyTargetPosition = new Point(nextCell.X * cellsize, nextCell.Y * cellsize);
            }
            else
            {
                //if nothings changes enemy continues moving towards player
                enemy.X = MoveTowards(enemy.X, enemyTargetPosition.X, enemySpeed);
                enemy.Y = MoveTowards(enemy.Y, enemyTargetPosition.Y, enemySpeed);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            MovePlayer();
            moveEnemy();

            if (player.IntersectsWith(enemy))
            {
                ResetGame();
            }

            Invalidate();
        }

    }
}
