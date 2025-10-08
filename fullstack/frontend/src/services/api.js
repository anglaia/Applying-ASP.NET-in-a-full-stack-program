import axios from 'axios';

const API_BASE_URL = 'http://localhost:5253/api';

export const api = {
  // Get all blog posts
  getAllPosts: async () => {
    const response = await axios.get(`${API_BASE_URL}/blog`);
    return response.data;
  },

  // Get a single blog post
  getPost: async (id) => {
    const response = await axios.get(`${API_BASE_URL}/blog/${id}`);
    return response.data;
  },

  // Create a blog post
  createPost: async (title, content, author) => {
    const response = await axios.post(`${API_BASE_URL}/blog?title=${encodeURIComponent(title)}&content=${encodeURIComponent(content)}&author=${encodeURIComponent(author)}`);
    return response.data;
  },

  // Update a blog post
  updatePost: async (id, title, content, author) => {
    await axios.put(`${API_BASE_URL}/blog/${id}?title=${encodeURIComponent(title)}&content=${encodeURIComponent(content)}&author=${encodeURIComponent(author)}`);
  },

  // Delete a blog post
  deletePost: async (id) => {
    await axios.delete(`${API_BASE_URL}/blog/${id}`);
  },

  // Delete all blog posts
  deleteAllPosts: async () => {
    const posts = await api.getAllPosts();
    await Promise.all(posts.map(post => api.deletePost(post.id)));
  }
}; 