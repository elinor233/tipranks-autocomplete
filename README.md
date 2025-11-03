# TipRanks Autocomplete

A simple autocomplete system built as part of the TipRanks take-home technical exam.  
The project includes a **.NET 8 Web API (backend)** and a **React app (frontend)**.

#How to Run Locally

#Backend (ASP.NET Core 8)

1. Open the solution file **TipRanksAutocomplete.sln** in Visual Studio or VS Code.  
2. Set **TipRanksAutocomplete** as the startup project.  
3. Run the project — it will start at:  https://localhost:7043
4. You can test it directly in your browser or Postman: GET https://localhost:7043/api/autocomplete?query=a

#Frontend (React)

1. Navigate to the frontend folder: cd autocomplete-frontend
2. Install dependencies: npm install
3. Start the development server: npm start
4. Open your browser at: http://localhost:3000

#Features

Real-time autocomplete as the user types
Grouped results by Stocks and Experts
Highlighted matching terms
Error message display for invalid or empty responses
Clean, minimal, and accessible UI

#Design Notes

Data is loaded from two JSON files: stocks.json and experts.json.
API returns up to 10 results, sorted by relevance.
Unified response model: 
{ "status": 200, "message": "Success", "data": [...] }
