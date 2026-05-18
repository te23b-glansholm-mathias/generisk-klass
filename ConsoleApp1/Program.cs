using System.Numerics;
using Raylib_cs;

// class for board and pieces
public class Matrix<T>(int width, int height)
{
    private readonly T[,] objects = new T[width, height]; //2d array

    public int Width = width;
    public int Height = height;

    //so I don't have to write T.objects
    public T this[int x, int y]
    {
        get => objects[x, y];
        set => objects[x, y] = value;
    }
}

public class Program
{
    static readonly int tileSize = 100; //size for each tile
    static Vector2 selected; //selected tile position

    public static void Main()
    {
        Raylib.InitWindow(800, 800, "Chess");
        Raylib.SetTargetFPS(60);

        Matrix<Square> chessboard = new(8, 8);
        Matrix<Piece> chessPieces = new(chessboard.Width, chessboard.Height); //same grid size as chessboard
        selected = new Vector2(-1, -1);

        //create chessboard
        for (int x = 0; x < chessboard.Width; x++)
        {
            for (int y = 0; y < chessboard.Height; y++)
            {
                chessboard[x, y] = new Square { Size = tileSize, Color = (x + y) % 2 == 0 ? Color.Beige : Color.Brown }; //if the sum of x pos and y pos is even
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
            DrawSelection(); //draw the selection box
            DrawPieces(chessPieces);

            Raylib.EndDrawing();
        }
    }

    static void HandleInput(Matrix<Piece> pieces)
    {
        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return; //if you are pressing the button

        Vector2 mousePosition = Raylib.GetMousePosition();

        int x = (int)(mousePosition.X / tileSize);
        int y = (int)(mousePosition.Y / tileSize);

        if (x < 0 || x >= 8 || y < 0 || y >= 8) //if you clicked outside of the board
        {
            selected = new Vector2(-1, -1);
            return;
        }

        Vector2 clicked = new(x, y);

        //if nothing is selected and piece exist
        if (selected.X == -1)
        {
            if (pieces[x, y] != null) selected = clicked;
            return;
        }

        //deselect if same tile
        if (selected == clicked)
        {
            selected = new Vector2(-1, -1);
            return;
        }

        // move piece
        pieces[x, y] = pieces[(int)selected.X, (int)selected.Y];
        pieces[(int)selected.X, (int)selected.Y] = null;

        selected = new Vector2(-1, -1);
    }

    static void CreateBoard(Matrix<Piece> pieces)
    {
        //clear board
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                pieces[x, y] = null;
            }
        }

        pieces[0, 7] = new Piece { Type = "R", Color = Color.White };
        pieces[1, 7] = new Piece { Type = "N", Color = Color.White };
        pieces[2, 7] = new Piece { Type = "B", Color = Color.White };
        pieces[3, 7] = new Piece { Type = "Q", Color = Color.White };
        pieces[4, 7] = new Piece { Type = "K", Color = Color.White };
        pieces[5, 7] = new Piece { Type = "B", Color = Color.White };
        pieces[6, 7] = new Piece { Type = "N", Color = Color.White };
        pieces[7, 7] = new Piece { Type = "R", Color = Color.White };
        for (int x = 0; x < 8; x++) pieces[x, 6] = new Piece { Type = "P", Color = Color.White };

        pieces[0, 0] = new Piece { Type = "R", Color = Color.Black };
        pieces[1, 0] = new Piece { Type = "N", Color = Color.Black };
        pieces[2, 0] = new Piece { Type = "B", Color = Color.Black };
        pieces[3, 0] = new Piece { Type = "Q", Color = Color.Black };
        pieces[4, 0] = new Piece { Type = "K", Color = Color.Black };
        pieces[5, 0] = new Piece { Type = "B", Color = Color.Black };
        pieces[6, 0] = new Piece { Type = "N", Color = Color.Black };
        pieces[7, 0] = new Piece { Type = "R", Color = Color.Black };
        for (int x = 0; x < 8; x++) pieces[x, 1] = new Piece { Type = "P", Color = Color.Black };
    }

    static void DrawBoard(Matrix<Square> board)
    {
        //draw the board
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                Square square = board[x, y];

                Raylib.DrawRectangle(x * square.Size, y * square.Size, square.Size, square.Size, square.Color);
            }
        }
    }

    static void DrawSelection()
    {
        Raylib.DrawRectangleLinesEx(new Rectangle((int)selected.X * tileSize, (int)selected.Y * tileSize, tileSize, tileSize), 5, Color.White);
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
                int fontSize = 30;

                int textWidth = Raylib.MeasureText(text, fontSize);

                int posX = x * tileSize + (tileSize - textWidth) / 2;
                int posY = y * tileSize + (tileSize - fontSize) / 2;

                Raylib.DrawText(
                    text,
                    posX,
                    posY,
                    fontSize,
                    piece.Color
                );
            }
        }
    }
}

public class Square
{
    public Color Color;
    public int Size;
}

public class Piece
{
    public Color Color;
    public string Type;
}