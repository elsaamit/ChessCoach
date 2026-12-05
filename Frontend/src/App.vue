<template>
    <v-app>
        <v-container>
            <h1 class="title">Chess Coach</h1>
            <span class ="input-section">
              <label for="pgn-file">Choose a PGN file:</label>
              <input
                id="pgn-file"
                type="file"
                accept=".pgn"
                @change="file = $event.target.files[0]"
                class="button"
              />
              <p v-if="inputError">{{ inputError }}</p>
            </span>
            
            <div class="section">
                <v-btn @click="analyzeGame"
                :disabled="!file || loading"
                :loading="loading"
                class="button analyze-button">
                Analyze Game
                </v-btn>
            </div>

            <div v-if="analysis" class="analysis-section">
                <h2>Blunder Analysis</h2>
                <p class="section-subtitle">Major errors in your game</p>

                <div class="filters">
                  <div class="filter-group">
                    <label for="error-filter">Error Type</label>
                    <select id="error-filter" v-model="selectedType">
                      <option value="All">All Errors</option>
                      <option value="Captured Piece">Captured Piece</option>
                      <option value="Missed Capture">Missed Capture</option>
                      <option value="Tactical">Tactical</option>
                    </select>
                  </div>

                  <div class="filter-group">
                    <label for="player-filter">Player</label>
                    <select id="player-filter" v-model="selectedPlayer">
                      <option value="All">Both Players</option>
                      <option value="White">White</option>
                      <option value="Black">Black</option>
                    </select>
                  </div>
                </div>

                <div v-if="filteredBlunders.length === 0" class="empty-state">
                    <p> No blunders found.</p>
                </div>

                <div v-else class="table-container">
                    <table class="blunder-table">
                        <thead>
                            <tr>
                                <th>Move Number</th>
                                <th>Player</th>
                                <th>Blunder Type</th>
                                <th>Piece Involved</th>
                                <th>Move</th>
                                <th>Best Move</th>
                            </tr>
                        </thead>

                        <tbody>
                            <tr v-for="(blunder, index) in filteredBlunders" :key="index" @click="displayBoard(blunder)">
                                <td class="move-number">{{ blunder.moveNumber }}</td>
                                <td>{{ blunder.player }}</td>
                                <td>{{ blunder.blunderType }}</td>
                                <td>
                                    <img
                                        v-if="blunder.capturedPiece || blunder.missedPiece"
                                        :src="getPieceIcon(blunder.capturedPiece || blunder.missedPiece)"
                                        class="piece-icon"
                                        alt="Chess piece"
                                    />
                                    <span v-else><img :src="getPieceIcon('Board')"/></span>
                                    </td>
                                <td class="played-move">{{ blunder.move }}</td>
                                <td class="played-move">{{ blunder.bestMove }}</td>
                            </tr>
                        </tbody>
                    </table>
                </div>          
            </div>

            <!-- Board Popup -->
            <div v-if="showBoardPopup" class="modal-overlay" @click="closeBoardPopup">
              <div class="board-modal" @click.stop>
                <div class="modal-header">
                  <h2>Board Analysis</h2>
                  <button class="close-button" @click="closeBoardPopup">×</button>
                </div>

                <div class="boards-container">
                  <div class="board-display">
                    <h3>Before {{ selectedMove }}</h3>
                    <pre>{{ beforeBoard }}</pre>
                  </div>

                  <div class="board-display">
                    <h3>After {{ selectedMove }}</h3>
                    <pre>{{ afterBoard }}</pre>
                  </div>
                </div>
              </div>
            </div>

    </v-container>
  </v-app>
</template>

<script>
import axios from 'axios'

export default 
{
    name: 'App',

    data() {
        return {
            file: null,
            loading: false,
            inputError: '',
            analysis: null,
            selectedType: 'All',
            selectedPlayer: 'All',
            displayError: '',
            beforeBoard: '',
            afterBoard: '',
            showBoardPopup: false,
            selectedMove: null,
        }
    },

    computed : {
      filteredBlunders() {
        if(!this.analysis) {
          return [];
        }

        return this.analysis.blunders.filter(blunder => {
          const blunderType = this.selectedType === "All" || blunder.blunderType === this.selectedType;
          const player = this.selectedPlayer === "All" || blunder.player === this.selectedPlayer;

          return (blunderType && player)
        });
      }
    },

    methods: {

        async analyzeGame() {
            if(!this.file) {
                this.inputError = "Please upload a pgn file."
                return
            }

            const formData = new FormData()
            formData.append('file', this.file)
            this.loading = true
            this.inputError = ''

            try {
            const response = await axios.post('http://127.0.0.1:5053/api/Chess/analyze?depth=2', formData)

            this.analysis = response.data
            this.capturedPieceBlunders = response.data.capturedPieceBlunders
            this.missedCaptureBlunders = response.data.missedCaptureBlunders
            this.tacticalBlunders = response.data.tacticalBlunders

            console.log(response.data)
            } catch (inputError) {
                console.error(inputError)
                this.inputError = "Unable to analyze. Please ensure the correct file is uploaded."
            } finally {
                this.loading = false;
            }
        },

        getPieceIcon(piece){
            const icons = {
                "Pawn": "/public/assets/pawn.svg",
                "Knight": "/public/assets/knight.svg",
                "Bishop": "/public/assets/bishop.svg",
                "Rook": "/public/assets/rook.svg",
                "Queen": "/public/assets/queen.svg",
                "King": "/public/assets/king.svg",
                "Board": "/public/assets/board.svg"
            };
        return icons[piece] || "";
        },

        async displayBoard(blunder){
          this.selectedMove = blunder.move
          const fenBefore = blunder.fenBefore
          const fenAfter = blunder.fenAfter
          
          try{
            const beforeResult = await axios.get('http://127.0.0.1:5053/api/Chess/display', {params: {fen: fenBefore}});
            if(beforeResult){
              this.beforeBoard = beforeResult.data;
            }
            const afterResult = await axios.get('http://127.0.0.1:5053/api/Chess/display', {params: {fen: fenAfter}});
            if(afterResult){
              this.afterBoard = afterResult.data;
            }

            if(this.beforeBoard && this.afterBoard) {
              this.showBoardPopup = true;
            }

          } catch (displayError){
              console.error(displayError)
              this.displayError = 'Unable to obtain board display.'
          }
        },

        closeBoardPopup() {
          this.showBoardPopup = false;
        }
    }
}

</script>

<style>

.section {
  display: flex;
  flex-direction: column;
  gap: 10px;
  margin: 20px 0;
  max-width: 100%;
  align-items: center;
}

.section input {
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 6px;
  align-items:center;
  margin: 10px;
}

.title {
    text-align:center;
}

.button {
    text-align:center;
    background-color:gray;
    color: white;
    margin: 0px;
    padding: 10px;
    align-content: center;
    border: 1px solid #ccc;
    border-radius: 6px;
}

.analyze-button {
    background-color:rgb(32, 115, 115);
    cursor: pointer;
}

.analyze-button:hover{
    background-color: rgb(81, 169, 169); ;
}


.analysis-section {
  margin-top: 40px;
  color: #f1f1f1;
}

.analysis-section h2, .section-subtitle {
  text-align: center;
}

.analysis-section h2 {
  font-size: 24px;
  margin-bottom: 6px;
}

.input-section {
  display: grid;
  grid-template-columns: 1fr auto 1fr;
  align-items: center;
  justify-content: center;
  gap: 20px;
}

.input-section label {
  justify-self: end;
  margin-right: 10px;
}

.input-section input {
  justify-self: start;
}

.input-section p {
  color: rgb(236, 136, 136)
}

.section-subtitle {
  color: #999;
  margin-bottom: 20px;
  font-size: 14px;
}

.table-container {
  overflow-x: auto;
  border: 1px solid #333;
  border-radius: 10px;
  margin: 0 auto;
  max-width: 1200px;
}

.blunder-table {
  width: 100%;
  table-layout: fixed;
  border-collapse: collapse;
  text-align: left;
  background-color: #1e1e1e;
}

.blunder-table th {
  background-color: #292929;
  color: #aaa;
  font-size: 12px;
  text-transform: uppercase;
  letter-spacing: 0.8px;
  padding: 14px 18px;
}

.blunder-table td {
  padding: 14px 18px;
  border-top: 1px solid #333;
  font-size: 14px;
}

.blunder-table tbody tr:hover {
  background-color: #303030;
  cursor: pointer;
}

.move-number {
  color: #aaa;
  font-weight: 600;
}

.played-move {
  font-family: monospace;
  font-size: 15px !important;
  font-weight: bold;
}

.empty-state {
  padding: 24px;
  background-color: #1e1e1e;
  border: 1px solid #333;
  border-radius: 10px;
  color: #aaa;
  text-align: center;
}

.piece-icon {
  width: 32px;
  height: 32px;
  object-fit: contain;
  vertical-align: middle;
  filter: brightness(0) invert(1);
}

.filters {
  display: flex;
  justify-content: center;
  gap: 20px;
  margin: 25px auto;
  flex-wrap: wrap;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.filter-group label {
  color: #aaa;
  font-size: 12px;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.filter-group select {
  background-color: #292929;
  color: #f1f1f1;
  border: 1px solid #444;
  border-radius: 6px;
  padding: 10px 14px;
  min-width: 180px;
  cursor: pointer;
}

.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(0, 0, 0, 0.8);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 1000;
}

.board-modal {
  background: #222;
  color: white;
  padding: 25px;
  border-radius: 12px;
  width: 90%;
  max-width: 850px;
  border: 1px solid #444;
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.modal-header h2 {
  margin: 0;
}

.close-button {
  background: none;
  border: none;
  color: white;
  font-size: 28px;
  cursor: pointer;
}

.boards-container {
  display: flex;
  justify-content: space-around;
  gap: 30px;
  flex-wrap: wrap;
}

.board-display {
  text-align: center;
}

.board-display pre {
  font-family: monospace;
  font-size: 14px;
  line-height: 1.4;
  background: #333;
  padding: 15px;
  border-radius: 8px;
  overflow-x: auto;
}


</style>