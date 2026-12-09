# Omega-Race

This is a repository for a multiplayer version I made of the game Omega Race. I implementing a client-server networking system that enabled two separate game instances to communicate and exchange real-time gameplay data. The code in this repository is currently from the client-side, but the server-side will be uploaded soon. 

The biggest challenge was maintaining synchronization between the two games, as player, bullet, and bomb positions and states constantly changed, requiring data to be updated in real-time. To combat this issue I applied networking techniques, such as client-side prediction with the goal of reducing latency and keeping gameplay states consistent between clients.


**Key Implementations:**

* **Client-Server Architecture:** Developed separate C# client and server components to manage network connections and coordinate communication between game instances.

* **Real-Time Network Communication:** Used the Lidgren networking library to send and receive gameplay messages, configure connections, and support reliable, ordered message delivery where appropriate.

* **Gameplay Synchronization:** Addressed synchronization challenges involving player movement, bullets, and bombs to keep gameplay states consistent across connected instances.

* **Data Serialization:** Implemented serialization and deserialization to package gameplay data for transmission and reconstruct it upon receipt.

* **Multiplayer Networking Techniques:** Explored client-side prediction, server-based synchronization approaches, and other techniques, such as Red Dead Redemption to reduce latency and to improve synchronization
