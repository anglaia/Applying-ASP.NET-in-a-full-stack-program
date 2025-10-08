import { api } from '../services/api';
import { initialBlogs } from '../data/initial-blogs';

const INIT_KEY = 'blog_init_v1';
let isInitializing = false; 

export const initializeBlogs = async () => {
  
  if (isInitializing) {
    console.log('Initialization already in progress...');
    return;
  }

  try {
    isInitializing = true; 

    // Check if there are any existing posts
    const existingPosts = await api.getAllPosts();
    
    // Only skip initialization if we have existing posts and the init flag is set
    if (existingPosts.length > 0 && localStorage.getItem(INIT_KEY)) {
      console.log('Blog system already initialized with current version');
      isInitializing = false; 
      return;
    }

    console.log('Starting fresh blog initialization...');
    
    // Delete all existing posts
    await api.deleteAllPosts();
    console.log('Cleared existing posts');

    // Add the first 5 initial posts
    console.log('Adding initial blog posts...');
    const firstFivePosts = initialBlogs.slice(0, 5);
    
    for (const post of firstFivePosts) {
      await api.createPost(post.title, post.content, post.author);
    }

    // Mark this version as initialized
    localStorage.setItem(INIT_KEY, 'true');
    console.log('Blog initialization completed successfully');
    
  } catch (error) {
    console.error('Error during blog initialization:', error);
    // If initialization fails, clear the flag to allow retry next time
    localStorage.removeItem(INIT_KEY);
  } finally {
    isInitializing = false; 
  }
}; 