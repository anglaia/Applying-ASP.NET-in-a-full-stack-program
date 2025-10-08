import { useState, useEffect } from 'react'
import { Container, Button, Box } from '@mui/material'
import { BlogList } from './components/BlogList'
import { BlogForm } from './components/BlogForm'
import { initializeBlogs } from './utils/blogInitializer'
import './App.css'

function App() {
  const [showForm, setShowForm] = useState(false)
  const [editingPost, setEditingPost] = useState(null)
  const [key, setKey] = useState(0) // 用于强制重新渲染BlogList

  useEffect(() => {
    const initialize = async () => {
      await initializeBlogs();
      setKey(prev => prev + 1); // 触发BlogList重新渲染
    };
    initialize();
  }, []);

  const handleEdit = (post) => {
    setEditingPost(post)
    setShowForm(true)
  }

  const handleFormSubmit = () => {
    setShowForm(false)
    setEditingPost(null)
    setKey(prev => prev + 1); // 提交后重新加载列表
  }

  const handleFormCancel = () => {
    setShowForm(false)
    setEditingPost(null)
  }

  return (
    <Container maxWidth="lg">
      <Box sx={{ my: 4 }}>
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <h1>Blog Management System</h1>
          {!showForm && (
            <Button
              variant="contained"
              color="primary"
              onClick={() => setShowForm(true)}
            >
              Create New Post
            </Button>
          )}
        </Box>

        {showForm ? (
          <BlogForm
            post={editingPost}
            onSubmit={handleFormSubmit}
            onCancel={handleFormCancel}
          />
        ) : (
          <BlogList key={key} onEdit={handleEdit} />
        )}
      </Box>
    </Container>
  )
}

export default App
