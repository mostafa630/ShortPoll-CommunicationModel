# 🧠 Short Polling Demo

A simple .NET  project demonstrating the **short polling model** for client–server communication.

---

## 📦 Project Structure
ShortPollingModel/  
│  
├── Server/ → Minimal API backend simulating job creation & progress updates  
└── Client/ → Console app that acts as a short-polling client  


---

## ⚙️ How It Works

1. **Client** sends a `POST /start-job` request to the server.  
   The server creates a new job with a unique `jobId` and starts updating its progress in memory (0 → 100% every 3 seconds).

2. The **Client** then polls `GET /job-status/{jobId}` every few seconds to check progress.

3. When the job reaches `100%`, the client prints `🎉 Done!` and stops polling.

---

## 🧰 Tech Stack

- **.NET 9
- **Minimal API** (for backend)
- **HttpClient** (for client polling)
- **ConcurrentDictionary** (for thread-safe in-memory job storage)

---

## 🚀 How to Run

### 1️⃣ Run the Server
```bash
cd Server
dotnet run
```
### 2️⃣ Run the Client
```bash
cd Client
dotnet run
```

## 🚀 Example

Start Server and Run  3 Clients and See the Progess Increasing with a Time: 
<img width="1915" height="1024" alt="image" src="https://github.com/user-attachments/assets/ac0eb286-f122-4722-a633-e5f0af8d3bc6" />

After some time Jobs done : 
<img width="1901" height="1029" alt="image" src="https://github.com/user-attachments/assets/6c214ab3-e6e0-4546-a76e-92cd7b344b16" />






