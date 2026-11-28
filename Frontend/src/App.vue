<template>
    <v-app>
        <v-container>
            <h1 class="title">Chess Coach</h1>
            <div class="section">
              <label for="pgn-file">Choose a PGN file:</label>
              <input
                id="pgn-file"
                type="file"
                accept=".pgn"
                @change="file = $event.target.files[0]"
                class="button"
              />
              <p v-if="file">Selected: {{ file.name }}</p>
              <p v-if="error">{{ error }}</p>
            </div>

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
                <div v-if="analysis.blunders.length === 0" class="empty-state">
                    <p>Nice game! No blunders found.</p>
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
                            </tr>
                        </thead>

                        <tbody>
                            <tr v-for="(blunder, index) in analysis.blunders" :key="index">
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
                            </tr>
                        </tbody>
                    </table>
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
            error: '',
            analysis: null,
            capturedPieceBlunders: null,
            missedCaptureBlunders: null,
            tacticalBlunders: null
        }
    },

    methods: {

        async analyzeGame() {
            if(!this.file) {
                this.error = "Please upload a pgn file."
                return
            }

            const formData = new FormData()
            formData.append('file', this.file)
            this.loading = true
            this.error = ''

            try {
            const response = await axios.post('http://127.0.0.1:5053/api/Chess/analyze?depth=2', formData)

            this.analysis = response.data
            this.capturedPieceBlunders = response.data.capturedPieceBlunders
            this.missedCaptureBlunders = response.data.missedCaptureBlunders
            this.tacticalBlunders = response.data.tacticalBlunders

            console.log(response.data)
            } catch (error) {
                console.error(error)
                this.error = 'Unable to analyze. Please try again later.'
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
                "Board": "/public/assets/board.svg"
            };
        return icons[piece] || "";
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


</style>