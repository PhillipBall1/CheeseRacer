# CheeseRacer
This was a for-fun project to see what developing a steam game would entail. I learned a lot about the steam publishing process and what it takes to make a refined game. The technical level of the programming is not too intense, as it is a simple block running game, but some aspects were challenging to program. To highlight some of these challenges, I believe that the music interaction with the game was especially interesting to code as the game picks up lower spikes in decibels as bass kicks and changes the color of the blocks in the game, giving an interactive feel when playing. Another challenge was the leaderboard, as competition in games is always fun, the leaderboard stands to show who the best in the world is.

### Features
- Leaderboard: Using Steam API alongside AWS Lambda and MongoDB, the players' scores are stored securely in a database that is displayed on the UI for everyone to see.
- Stages: Each stage in the game represents a new challenge, as each stage is consistent in rising speed, the blocks change and become harder to dodge.
- Cosmetics: There are plenty of different ways a user can customize their playable character; this is also a good spot for monetization prospects.
- Combo: When the player reaches a 2x combo, the game blocks will all change to the same color and start interacting with the music.
- Interactive Music: When the game detects a heightened normalized bass level, the blocks in the game change color during a full combo mode.
- Language Support: (Not shipped yet) Using Google Translate API, the game can detect every text object in the game and translate it in real time. 

### Tech Stack
- Language: C#
- Framework: Unity
- Storage: AWS Lambda / MongoDB
- Publishing: Steam
