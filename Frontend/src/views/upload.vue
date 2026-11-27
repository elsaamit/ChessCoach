<template>
    <v-app>
        <h1>Chess Coach</h1>
        <v-input loading> Paste your pgn here </v-input>
        <button @click="AnalyzeGame(pgn)">Analyze</button>
    </v-app>
</template>

<script>
import { createApp } from 'vue'
import { createVuetify } from 'vuetify'

createApp();

function AnalyzeGame(pgn){
    
}

</script>

<style>
</style>