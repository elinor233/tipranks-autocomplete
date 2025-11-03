import React, { useState, useEffect } from "react";
import "../App.css";

function AutocompleteSearch() {
  const [query, setQuery] = useState("");
  const [results, setResults] = useState([]);

  useEffect(() => {
    if (query.trim() === "") {
      setResults([]);
      return;
    }

    fetch(`https://localhost:7043/api/autocomplete?query=${encodeURIComponent(query)}`)
      .then((res) => res.json())
      .then((response) => {
        if (response.status === 200 && Array.isArray(response.data)) {
          setResults(response.data);
        } else {
          setResults([]);
          if (response.message) {
            alert(response.message);
          } else {
            alert("An unknown error occurred.");
          }
        }
      })
      .catch((err) => {
        console.error("Error:", err);
        alert("Failed to connect to the server.");
        setResults([]);
      });
  }, [query]);

  const highlight = (text) => {
    const parts = text.split(new RegExp(`(${query})`, "gi"));
    return parts.map((part, i) =>
      part.toLowerCase() === query.toLowerCase() ? <b key={i}>{part}</b> : part
    );
  };

  const stocks = results.filter((r) => r.type?.toLowerCase() === "stock");
  const experts = results.filter((r) => r.type?.toLowerCase() === "expert");

  return (
    <div className="autocomplete-container">
    <h1 className="autocomplete-title">TipRanks Autocomplete Search</h1>
      <p className="autocomplete-subtitle">
        Start typing to search across <b>stocks</b> and <b>experts</b>
      </p>
      
      <input
        className="autocomplete-input"
        type="text"
        value={query}
        onChange={(e) => setQuery(e.target.value)}
        placeholder="Search..."
      />

      {results.length > 0 && (
        <div className="autocomplete-results">
          {stocks.length > 0 && (
            <div className="autocomplete-group">
              <h3>Stocks</h3>
              {stocks.map((item, i) => (
                <div key={i} className="autocomplete-item">
                  {highlight(item.name)}{" "}
                  {item.ticker && <span className="ticker">({highlight(item.ticker)})</span>}
                </div>
              ))}
            </div>
          )}

          {experts.length > 0 && (
            <div className="autocomplete-group">
              <h3>Experts</h3>
              {experts.map((item, i) => (
                <div key={i} className="autocomplete-item">
                  {highlight(item.name)}{" "}
                  {item.expertType && <span className="ticker">({item.expertType})</span>}
                </div>
              ))}
            </div>
          )}
        </div>
      )}
    </div>
  );
}

export default AutocompleteSearch;
