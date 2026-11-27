<template>
    <v-app>
        <v-container>
            <h1>Chess Coach</h1>
            <div class="upload-section">
              <label for="pgn-file">Choose a PGN file:</label>
              <input
                id="pgn-file"
                type="file"
                accept=".pgn"
                @change="file = $event.target.files[0]"
              />
              <p v-if="file">Selected: {{ file.name }}</p>
            </div>

            <v-btn @click="analyzeGame"
             :disabled="!file || loading"
             :loading="loading">
             Analyze Game
            </v-btn>

            <div v-if="analysis">
                <h2>Analysis Results</h2>
                  <pre>{{ JSON.stringify(analysis, null, 2) }}</pre>
            </div>

            <p v-if="error">{{ error }}</p>
    </v-container>
  </v-app>
</template>

<script>
import axios from 'axios'

export default 
{
    name: 'UploadView',

    data() {
        return {
            file: null,
            analysis: null,
            loading: false,
            error: ''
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
            console.log(response.data)
            } catch (error) {
                console.error(error)
                this.error = 'Unable to analyze. Please try again later.'
            } finally {
                this.loading = false;
            }
        }
    }
}
</script>

<style>

.upload-section {
  display: flex;
  flex-direction: column;
  gap: 10px;
  margin: 20px 0;
}

.upload-section input {
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 6px;
}
</style>