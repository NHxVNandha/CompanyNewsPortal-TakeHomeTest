import React, { useEffect, useState } from "react";
import { Link } from "react-router-dom";

const NewsList = () => {
  const [news, setNews] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch("https://localhost:44357/api/news")
      .then((res) => {
        if (!res.ok) throw new Error("Gagal mengambil data berita.");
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

  if (loading) {
    return (
      <div className="loading-container">
        <span className="loader"></span>
      </div>
    );
  }

  if (error) {
    return (
      <div className="error-message">
        <p><strong>Error:</strong> {error}</p>
      </div>
    );
  }

  return (
    <div className="news-wrapper">
      <header className="header-section">
        <h1>Company Insights</h1>
        <p>Stay updated with the latest news, announcements, and stories from our company.</p>
      </header>

      <div className="news-grid">
        {news.length > 0 ? (
          news.map((item) => (
            <article key={item.id} className="news-card">
              <div className="news-card-date">
                <svg width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24" style={{ marginRight: '8px' }}>
                  <rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect>
                  <line x1="16" y1="2" x2="16" y2="6"></line>
                  <line x1="8" y1="2" x2="8" y2="6"></line>
                  <line x1="3" y1="10" x2="21" y2="10"></line>
                </svg>
                {new Date(item.publishDate).toLocaleDateString("id-ID", {
                  day: "2-digit",
                  month: "long",
                  year: "numeric",
                })}
              </div>
              <h3>{item.title}</h3>
              <p>{item.summary}</p>
              <Link to={`/news/${item.id}`} className="news-card-footer" style={{ textDecoration: 'none' }}>
                <span>Baca Selengkapnya</span>
                <svg width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
                  <path d="M5 12h14M12 5l7 7-7 7"></path>
                </svg>
              </Link>
            </article>
          ))
        ) : (
          <p style={{ gridColumn: '1/-1', textAlign: 'center', color: '#64748b' }}>Belum ada berita yang tersedia.</p>
        )}
      </div>
    </div>
  );
};

export default NewsList;