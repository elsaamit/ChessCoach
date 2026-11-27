namespace ChessCoach.API.Models;

public class MaterialModel
{
    public int WhiteMaterial { get; set; }
    public int BlackMaterial { get; set; }

    public Dictionary<char, int> WhitePieces { get; set; } = new();
    public Dictionary<char, int> BlackPieces { get; set; } = new();

    public int MaterialBalance => WhiteMaterial - BlackMaterial;
}