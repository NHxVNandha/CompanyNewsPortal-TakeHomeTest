import React, { useEffect, useState } from "react";
import "../index.css"; // pastikan path sesuai

const NewsList = () => {
  const [news, setNews] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch("https://localhost:44357/api/news") // ganti sesuai URL API
      .then((res) => {
        if (!res.ok) throw new Error("Network response not ok");
        return res.json();
      })
      .then((data) => {
        setNews(data);
        setLoading(false);
      })
      .catch((err) => {
        console.error(err);
        setError(err.message);
        setLoading(false);
      });
  }, []);

  if (loading) return <p className="loading">Loading news...</p>;
  if (error) return <p className="error">Error: {error}</p>;

  return (
    <div className="news-wrapper">
      <h1>Company News Portal</h1>
      <div className="news-grid">
        {news.map((item) => (
          <article key={item.id} className="news-card">
            <h3>{item.title}</h3>
            <small>
              {new Date(item.publishDate).toLocaleDateString("id-ID", {
                day: "2-digit",
                month: "short",
                year: "numeric",
              })}
            </small>
            <p>{item.summary}</p>
          </article>
        ))}
      </div>
    </div>
  );
};

export default NewsList;
