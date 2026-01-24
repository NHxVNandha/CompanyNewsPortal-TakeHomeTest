import React, { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";

const NewsDetail = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const [news, setNews] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch(`https://localhost:44357/api/news/${id}`)
      .then((res) => {
        if (!res.ok) throw new Error("Gagal mengambil detail berita.");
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
  }, [id]);

  if (loading) {
    return (
      <div className="loading-container">
        <span className="loader"></span>
      </div>
    );
  }

  if (error || !news) {
    return (
      <div className="error-message">
        <p><strong>Error:</strong> {error || "Berita tidak ditemukan."}</p>
        <button onClick={() => navigate("/")} className="back-button">Kembali ke Daftar</button>
      </div>
    );
  }

  return (
    <div className="news-wrapper">
      <button onClick={() => navigate("/")} className="back-link">
        <svg width="20" height="20" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
          <path d="M19 12H5M12 19l-7-7 7-7"></path>
        </svg>
        Kembali ke Berita
      </button>

      <article className="news-detail-content">
        <header className="detail-header">
          <div className="news-card-date">
            <svg width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24" style={{ marginRight: '8px' }}>
              <rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect>
              <line x1="16" y1="2" x2="16" y2="6"></line>
              <line x1="8" y1="2" x2="8" y2="6"></line>
              <line x1="3" y1="10" x2="21" y2="10"></line>
            </svg>
            {new Date(news.publishDate).toLocaleDateString("id-ID", {
              day: "2-digit",
              month: "long",
              year: "numeric",
            })}
          </div>
          <h1>{news.title}</h1>
        </header>

        <div className="detail-body">
          <p className="summary-lead">{news.summary}</p>
          {/* Karena biasanya Umbraco mengirimkan Rich Text (HTML), kita gunakan dangerouslySetInnerHTML jika ada field content */}
          {news.content ? (
             <div className="rich-text" dangerouslySetInnerHTML={{ __html: news.content }} />
          ) : (
            <p>Konten lengkap berita akan ditampilkan di sini. Saat ini hanya tersedia ringkasan.</p>
          )}
        </div>
      </article>
    </div>
  );
};

export default NewsDetail;
