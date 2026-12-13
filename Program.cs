using System;
using Raylib_cs;
using System.Numerics;

namespace Chess;

internal class Program
{
    // piece types and struct
    
    enum pieceType
    {
        pawn = 1, bishop = 2, knight = 3, rook = 4, queen = 5, king = 6,
    }
    
    struct piece
    {
        public int type;
        public bool isWhite;
        public piece(int type, bool isWhite)
        {
            this.isWhite = isWhite; this.type = type;
        }
    }

    static void Main(string[] args)
    {
        int windowWidth = 800, windowHeight = 800;

        // initialize board array
        piece[,] board = new piece[8, 8];
        
        // setting up pawn locations
        
        for (int i = 0; i < 16; i++)
        {
            if (i < 8)
            {
                board[i, 6] = new piece((int)pieceType.pawn, true);
            }
            else
            {
                board[i - 8, 1] = new piece((int)pieceType.pawn, false);
            }
        }

        // locations of other pieces

		#region white
		board[0, 7] = new piece((int)pieceType.rook, true);
		board[1, 7] = new piece((int)pieceType.knight, true);
		board[2, 7] = new piece((int)pieceType.bishop, true);
		board[3, 7] = new piece((int)pieceType.king, true);
		board[4, 7] = new piece((int)pieceType.queen, true);
		board[5, 7] = new piece((int)pieceType.bishop, true);
		board[6, 7] = new piece((int)pieceType.knight, true);
		board[7, 7] = new piece((int)pieceType.rook, true);
		#endregion

		#region black
		board[0, 0] = new piece((int)pieceType.rook, false);
		board[1, 0] = new piece((int)pieceType.knight, false);
		board[2, 0] = new piece((int)pieceType.bishop, false);
		board[3, 0] = new piece((int)pieceType.queen, false);
		board[4, 0] = new piece((int)pieceType.king, false);
		board[5, 0] = new piece((int)pieceType.bishop, false);
		board[6, 0] = new piece((int)pieceType.knight, false);
		board[7, 0] = new piece((int)pieceType.rook, false);
		#endregion

        Raylib.InitWindow(windowWidth, windowHeight, "Chess");
        
        // load textures into ram
        
        List<Texture2D> textureList = new List<Texture2D>();
        string[] textures = {
            "assets/pawn_white.png",
            "assets/bishop_white.png",
            "assets/knight_white.png",
            "assets/rook_white.png",
            "assets/queen_white.png",
            "assets/king_white.png",

            "assets/pawn_black.png",
            "assets/bishop_black.png",
            "assets/knight_black.png",
            "assets/rook_black.png",
            "assets/queen_black.png",
            "assets/king_black.png",
        };

        foreach (string i in textures)
        {
            textureList.Add(Raylib.LoadTexture(i));
        }

        // initialize game loop
        while (!Raylib.WindowShouldClose())
        {
            Render();
        }

        Raylib.CloseWindow();
    }

    // render board and pieces

    static void Render()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.White);

        
        int rowSize = 8, colSize = 8;
        int squareSize = 100;

        // tile colors
        Color lightSquare = new(0, 100, 0, 255);
        Color darkSquare = new(0, 0, 0, 200);
        Color hoverTint = new(255, 255, 0, 140);

        // tints tile color when mouse is hovered over it
        
        Vector2 mousePos = Raylib.GetMousePosition();
        int hoveredCol = (int)(mousePos.X / squareSize);
        int hoveredRow = (int)(mousePos.Y / squareSize);

        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            if (hoveredCol is >= 0 and < 8 && hoveredRow is >= 0 and < 8)
            {
                char file = (char)('a' + hoveredCol);
                int rank = 8 - hoveredRow;
            }
        }

        // board rendering
        
        for (int i = 0; i < rowSize; i++)
        {
            for (int j = 0; j < colSize; j++)
            {
                bool isLight = (i + j) % 2 == 0;
                Color squareColor = isLight ? lightSquare : darkSquare;

                int x = j * squareSize;
                int y = i * squareSize;

                Raylib.DrawRectangle(x, y, squareSize, squareSize, squareColor);

                if (i == hoveredRow && j == hoveredCol)
                {
                    Raylib.DrawRectangle(x, y, squareSize, squareSize, hoverTint);
                }

                //piece currentPiece = board[j, i];

                // if (currentPiece.type != 0)
                // {
                //     Raylib_cs source = new Rectangle(0, 0, textureList[0].Width, textureList[0].Height);
                //     Raylib_cs dest = new Rectangle(x, y, squareSize, squareSize);
                                    
                //     Raylib.DrawTexturePro(textureList[0], source, dest, Vector2.Zero, 0f, Color.White);                   
                // }
            }
        }

        

        Raylib.EndDrawing();

    }
}
