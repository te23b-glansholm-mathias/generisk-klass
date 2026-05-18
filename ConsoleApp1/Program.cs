using System.Numerics;
using Raylib_cs;

// class used for board and pieces
public class Matrix<T>(int width, int height)
{
    private readonly T[,] objects = new T[width, height]; //2d array

    public readonly int Width = width;
    public readonly int Height = height;

    //so I don't have to write T.objects
    public T this[int x, int y]
    {
        get => objects[x, y];
        set => objects[x, y] = value;
    }
}

public class Program
{
    //both system.drawing and raylib have Color 
    static readonly System.Drawing.Point boardDimensions = new(8, 8);
    static int tileSize;
    static Vector2 selected; //selected tile position
    static List<Vector2> highlights = new();

    public static void Main()
    {
        Raylib.InitWindow(800, 800, "Chess");
        Raylib.SetTargetFPS(60);
        tileSize = Math.Min(Raylib.GetScreenWidth() / boardDimensions.X, Raylib.GetScreenHeight() / boardDimensions.Y); //makes it so the tiles fill the screen 

        Matrix<Square> chessboard = new(boardDimensions.X, boardDimensions.Y);
        Matrix<Piece> chessPieces = new(chessboard.Width, chessboard.Height); //same grid size as chessboard
        selected = new Vector2(-1, -1);

        //create chessboard
        for (int x = 0; x < chessboard.Width; x++)
        {
            for (int y = 0; y < chessboard.Height; y++)
            {
                chessboard[x, y] = new Square { Color = (x + y) % 2 == 0 ? Color.Beige : Color.Brown }; //if the sum of x pos and y pos is even
            }
        }

        CreateBoard(chessPieces);

        while (!Raylib.WindowShouldClose())
        {
            HandleInput(chessPieces);

            if (Raylib.IsKeyPressed(KeyboardKey.R))
            {
                CreateBoard(chessPieces);
                selected = new Vector2(-1, -1);
            }

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.White);

            DrawBoard(chessboard);
            UpdateHighlights(chessPieces);
            DrawHighlights();
            DrawSelection(); //draw the selection box
            DrawPieces(chessPieces);

            Raylib.EndDrawing();
        }
    }

    static void HandleInput(Matrix<Piece> pieces)
    {
        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return; //if you are pressing the button

        Vector2 mousePosition = Raylib.GetMousePosition();

        //gets tile pressed on
        int x = (int)(mousePosition.X / tileSize);
        int y = (int)(mousePosition.Y / tileSize);
        Vector2 clicked = new(x, y);

        //if nothing is selected and piece on tile exist
        if (selected == new Vector2(-1, -1))
        {
            if (pieces[x, y] != null) selected = clicked;
            return;
        }

        //deselect if you click the same tile
        if (selected == clicked)
        {
            selected = new Vector2(-1, -1);
            return;
        }

        // move piece
        Piece piece = pieces[(int)selected.X, (int)selected.Y];

        if (piece.IsValidMove(selected, clicked, pieces))
        {
            pieces[x, y] = piece;
            pieces[(int)selected.X, (int)selected.Y] = null;
        }

        selected = new Vector2(-1, -1);
    }

    static void CreateBoard(Matrix<Piece> pieces)
    {
        //clear board
        for (int x = 0; x < pieces.Width; x++)
        {
            for (int y = 0; y < pieces.Height; y++)
            {
                pieces[x, y] = null;
            }
        }

        //create pieces
        pieces[0, 7] = new Piece { Type = "R", Color = Color.White };
        pieces[1, 7] = new Piece { Type = "N", Color = Color.White };
        pieces[2, 7] = new Piece { Type = "B", Color = Color.White };
        pieces[3, 7] = new Piece { Type = "Q", Color = Color.White };
        pieces[4, 7] = new Piece { Type = "K", Color = Color.White };
        pieces[5, 7] = new Piece { Type = "B", Color = Color.White };
        pieces[6, 7] = new Piece { Type = "N", Color = Color.White };
        pieces[7, 7] = new Piece { Type = "R", Color = Color.White };
        for (int x = 0; x < MathF.Min(pieces.Width, 8); x++) pieces[x, 6] = new Piece { Type = "P", Color = Color.White };

        pieces[0, 0] = new Piece { Type = "R", Color = Color.Black };
        pieces[1, 0] = new Piece { Type = "N", Color = Color.Black };
        pieces[2, 0] = new Piece { Type = "B", Color = Color.Black };
        pieces[3, 0] = new Piece { Type = "Q", Color = Color.Black };
        pieces[4, 0] = new Piece { Type = "K", Color = Color.Black };
        pieces[5, 0] = new Piece { Type = "B", Color = Color.Black };
        pieces[6, 0] = new Piece { Type = "N", Color = Color.Black };
        pieces[7, 0] = new Piece { Type = "R", Color = Color.Black };
        for (int x = 0; x < MathF.Min(pieces.Width, 8); x++) pieces[x, 1] = new Piece { Type = "P", Color = Color.Black };
    }

    static void DrawBoard(Matrix<Square> board)
    {
        //draw the board
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                Square square = board[x, y];

                Raylib.DrawRectangle(x * tileSize, y * tileSize, tileSize, tileSize, square.Color);
            }
        }
    }

    static void DrawSelection()
    {
        Raylib.DrawRectangleLinesEx(new Rectangle((int)selected.X * tileSize, (int)selected.Y * tileSize, tileSize, tileSize), tileSize / 10, Color.White);
    }

    static void DrawPieces(Matrix<Piece> board)
    {
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                Piece piece = board[x, y];
                if (piece == null) continue;

                string text = piece.Type;
                int fontSize = (int)(tileSize * 0.75f);

                int textWidth = Raylib.MeasureText(text, fontSize);

                int posX = x * tileSize + (tileSize - textWidth) / 2;
                int posY = y * tileSize + (tileSize - fontSize) / 2;

                Raylib.DrawText(text, posX, posY, fontSize, piece.Color);
            }
        }
    }

    static void DrawHighlights()
    {
        foreach (Vector2 higlight in highlights)
        {
            Raylib.DrawRectangle((int)higlight.X * tileSize, (int)higlight.Y * tileSize, tileSize, tileSize, new Color(0, 255, 0, 80));
        }
    }

    static void UpdateHighlights(Matrix<Piece> board)
    {
        highlights.Clear();

        if (selected == new Vector2(-1, -1)) return;

        Piece piece = board[(int)selected.X, (int)selected.Y];

        //go through every tile
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                Vector2 target = new(x, y);

                if (piece.IsValidMove(selected, target, board)) highlights.Add(target);
            }
        }
    }
}

public class Square
{
    public Color Color;
}

public class Piece
{
    public Color Color;
    public string Type;

    public bool IsValidMove(Vector2 start, Vector2 goal, Matrix<Piece> board)
    {
        Piece target = board[(int)goal.X, (int)goal.Y];

        //if it is a valid target
        if (target != null && target.Color.Equals(Color)) return false;

        return Type switch
        {
            "P" => PawnMove(start, goal, board),
            "R" => RookMove(start, goal, board),
            "N" => KnightMove(start, goal),
            "B" => BishopMove(start, goal, board),
            "Q" => QueenMove(start, goal, board),
            "K" => KingMove(start, goal),
            _ => false, //default slop
        };
    }

    //piece moves
    bool PawnMove(Vector2 fromPosition, Vector2 toPosition, Matrix<Piece> board)
    {
        int moveDirection = Color.Equals(Color.White) ? -1 : 1;

        //difference
        int deltaX = (int)toPosition.X - (int)fromPosition.X;
        int deltaY = (int)toPosition.Y - (int)fromPosition.Y;

        //if one step in movedirection is valid
        if (deltaX == 0 && board[(int)toPosition.X, (int)toPosition.Y] == null)
        {
            if (deltaY == moveDirection) return true;
        }

        //capture diagonal
        if (Math.Abs(deltaX) == 1 && deltaY == moveDirection && board[(int)toPosition.X, (int)toPosition.Y] != null)
        {
            return true;
        }

        return false;
    }

    bool RookMove(Vector2 fromPosition, Vector2 toPosition, Matrix<Piece> board)
    {
        int deltaX = (int)toPosition.X - (int)fromPosition.X;
        int deltaY = (int)toPosition.Y - (int)fromPosition.Y;

        //move straight
        if (deltaX != 0 && deltaY != 0) return false;

        //get direction
        int stepX = Math.Sign(deltaX);
        int stepY = Math.Sign(deltaY);

        int currentX = (int)fromPosition.X + stepX;
        int currentY = (int)fromPosition.Y + stepY;

        //so it can not jump over pieces
        while (currentX != (int)toPosition.X || currentY != (int)toPosition.Y)
        {
            if (board[currentX, currentY] != null) return false;

            //move
            currentX += stepX;
            currentY += stepY;
        }

        return true;
    }

    bool BishopMove(Vector2 fromPosition, Vector2 toPosition, Matrix<Piece> board)
    {
        int deltaX = (int)toPosition.X - (int)fromPosition.X;
        int deltaY = (int)toPosition.Y - (int)fromPosition.Y;

        //only diagonally
        if (Math.Abs(deltaX) != Math.Abs(deltaY)) return false;

        int stepX = Math.Sign(deltaX);
        int stepY = Math.Sign(deltaY);

        int currentX = (int)fromPosition.X + stepX;
        int currentY = (int)fromPosition.Y + stepY;

        //same thing as rook just diagonal
        while (currentX != (int)toPosition.X || currentY != (int)toPosition.Y)
        {
            if (board[currentX, currentY] != null) return false;

            currentX += stepX;
            currentY += stepY;
        }

        return true;
    }

    bool QueenMove(Vector2 fromPosition, Vector2 toPosition, Matrix<Piece> board)
    {
        //since its just these 2 combined
        return RookMove(fromPosition, toPosition, board) || BishopMove(fromPosition, toPosition, board);
    }

    bool KnightMove(Vector2 fromPosition, Vector2 toPosition)
    {
        int deltaX = Math.Abs((int)toPosition.X - (int)fromPosition.X);
        int deltaY = Math.Abs((int)toPosition.Y - (int)fromPosition.Y);

        return (deltaX == 2 && deltaY == 1) || (deltaX == 1 && deltaY == 2);
    }

    bool KingMove(Vector2 fromPosition, Vector2 toPosition)
    {
        int deltaX = Math.Abs((int)toPosition.X - (int)fromPosition.X);
        int deltaY = Math.Abs((int)toPosition.Y - (int)fromPosition.Y);

        //one step
        return deltaX <= 1 && deltaY <= 1;
    }
}