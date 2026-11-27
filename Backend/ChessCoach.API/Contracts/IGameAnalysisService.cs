using ChessCoach.API.Models;

namespace ChessCoach.API.Contracts;

public interface IGameAnalysisService
{
    List<MoveModel> FindCapturedPieceBlunders(List<MoveModel> blunders);
    List<MoveModel> FindMissedCaptureBlunders(List<MoveModel> blunders);
    List<MoveModel> FindTacticalBlunders(List<MoveModel> blunders, List<MoveModel> captured, List<MoveModel> missedMaterial);

}