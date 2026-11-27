using Chess;
using ChessCoach.API.Services;
using ChessCoach.API.Models;

string testPgn = """
[Event "Play vs Coach"]
[Site "Chess.com"]
[Date "2026.11.27"]
[Round "-"]
[White "elsa_mit"]
[Black "Coach-Levy"]
[Result "1-0"]
[CurrentPosition "1R2k3/2Q5/R7/8/5pp1/7p/5PPP/6K1 b - - 15 60"]
[Timezone "UTC"]
[ECO "C41"]
[ECOUrl "https://www.chess.com/openings/Philidor-Defense"]
[UTCDate "2026.11.27"]
[UTCTime "12:29:26"]
[WhiteElo "800"]
[BlackElo "400"]
[TimeControl "?"]
[Termination "Elsa Mitchell won by checkmate"]
[StartTime "12:29:26"]
[EndDate "2026.11.27"]
[EndTime "12:45:03"]
[Link "https://www.chess.com/analysis/collection/games-to-review-2wEc2vLeA/4qUvHJ2LXY/analysis"]
[WhiteUrl "https://www.chess.com/bundles/web/images/noavatar_l.84a92436.gif"]
[WhiteCountry "2"]
[WhiteTitle ""]
[BlackUrl "https://images.chesscomfiles.com/uploads/v1/user/450885288.1fc74571.50x50o.eef95889d4cb.png"]
[BlackCountry "2"]
[BlackTitle ""]

1. e4 d6 2. Nf3 e5 3. Nc3 c6 4. Bc4 g5 $2 5. O-O $9 Be7 $9 6. d4 $1 Bg4 $2 7. dxe5 b5 $6
8. Bd3 $4 Kf8 $4 9. exd6 Qxd6 10. e5 f5 $2 11. exd6 Bf6 12. Nd5 f4 13. Nxf6 Bxf3 14.
Qxf3 Nxf6 15. Re1 h5 16. Re7 Nbd7 17. Re2 Rc8 18. c4 Rg8 19. cxb5 Nc5 20. Bc4
cxb5 21. Bxg8 Nb7 $2 22. Be6 Rxc1+ 23. Rxc1 Nxd6 24. Qa8+ Kg7 25. Rc7+ Kg6 26.
Qe8+ Ndxe8 27. Rxa7 b4 28. Bc4 Ng7 29. a3 Ne6 $2 30. Bxe6 Ng4 31. axb4 h4 $2 32. b5
$9 Kh5 33. Rh7+ Kg6 34. Rf7 Ne5 35. Rxe5 Kh6 36. Bf5 g4 37. Re6+ Kh5 38. Rh7+ $9
Kg5 39. Rg6+ Kxf5 40. Rgg7 Kf6 41. b6 h3 42. b7 Ke6 43. b8=Q Kf5 44. Qb5+ Ke4
45. Re7+ Kd4 46. Qe5+ Kc4 47. Rd7 Kb4 48. Qd4+ Kb3 49. Rb7+ Ka2 50. Qa4+ Kb1 51.
Qd1+ Ka2 52. Ra7+ Kxb2 53. Rhb7+ Kc3 54. Qb3+ Kd4 55. Rb4+ Kc5 56. Qc4+ Kd6 57.
Ra6+ Kd7 58. Rb7+ Kd8 59. Qc7+ Ke8 60. Rb8# 1-0
""";

ParseService ps = new ParseService();
StockfishService sfs = new StockfishService();
GameAnalysisService gs = new GameAnalysisService(sfs, ps);

var positions = ps.Parse(testPgn);
var blunders = await gs.FindAllBlunders(positions, 10);
var captured = gs.FindCapturedPieceBlunders(blunders);
var missed = gs.FindMissedCaptureBlunders(blunders);
var tactical = gs.FindTacticalBlunders(blunders, captured, missed);
foreach(var c in captured){
    Console.WriteLine($"{c.Player} {c.CapturedPiece} was captured");
}
foreach(var m in missed){
    Console.WriteLine($"{m.Player} missed capturing a {m.MissedPiece}");
}
foreach(var t in tactical){
    Console.WriteLine($"{t.Player} made a tactical error");
}
