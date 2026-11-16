using Chess;
using ChessCoach.API.Services;

string testPgn = """
[Event "Casual Game"]
[White "Alice"]
[Black "Bob"]
[Result "1-0"]

1. e4 e5
2. Nf3 Nc6
3. Bb5 a6
""";

ParseService p = new ParseService();

p.Parse(testPgn);
