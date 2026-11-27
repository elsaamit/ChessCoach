using ChessCoach.API.Models;

namespace ChessCoach.API.Models;

public class AnalysisModel
{
    public List<MoveModel> Blunders { get; set; } = new();
    public List<MoveModel> CapturedPieceBlunders {get; set;} = new();
    public List<MoveModel> MissedCaptureBlunders { get; set; } = new();
    public List<MoveModel> TacticalBlunders { get; set; } = new();
}