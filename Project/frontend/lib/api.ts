import axios from 'axios'

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5033/api'

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
})

// Add request interceptor for debugging
api.interceptors.request.use(
  (config) => {
    console.log(`[API Request] ${config.method?.toUpperCase()} ${config.url}`)
    return config
  },
  (error) => {
    console.error('[API Request Error]', error)
    return Promise.reject(error)
  }
)

// Add response interceptor for debugging
api.interceptors.response.use(
  (response) => {
    console.log(`[API Response] ${response.status} ${response.config.url}`)
    return response
  },
  (error) => {
    console.error('[API Response Error]', {
      message: error.message,
      status: error.response?.status,
      data: error.response?.data,
      url: error.config?.url,
      baseURL: error.config?.baseURL,
    })
    
    // Better error message for network errors
    if (!error.response) {
      const networkError = new Error(
        error.code === 'ECONNREFUSED' 
          ? 'Cannot connect to server. Please check if the backend is running.'
          : error.message === 'Network Error'
          ? `Network Error: Cannot reach ${error.config?.baseURL || API_BASE_URL}. Please check CORS configuration.`
          : error.message
      )
      return Promise.reject(networkError)
    }
    
    return Promise.reject(error)
  }
)

export interface Movie {
  id: string
  name: string
  description: string
  imageUrl?: string
  genre?: string
  rating?: number
  createdAt: string
  updatedAt: string
}

export interface CreateMovieDto {
  name: string
  description: string
  imageUrl?: string
  genre?: string
  rating?: number
}

export interface UpdateMovieDto {
  name: string
  description: string
  imageUrl?: string
  genre?: string
  rating?: number
}

export interface MovieQuery {
  search?: string
  genre?: string
  sortBy?: string
  sortOrder?: 'asc' | 'desc'
  page?: number
  pageSize?: number
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
  hasPreviousPage: boolean
  hasNextPage: boolean
}

export const movieApi = {
  getAll: async (query?: MovieQuery): Promise<PagedResult<Movie>> => {
    const response = await api.get<PagedResult<Movie>>('/movies', { params: query })
    return response.data
  },

  getById: async (id: string): Promise<Movie> => {
    const response = await api.get<Movie>(`/movies/${id}`)
    return response.data
  },

  create: async (data: CreateMovieDto): Promise<Movie> => {
    const response = await api.post<Movie>('/movies', data)
    return response.data
  },

  update: async (id: string, data: UpdateMovieDto): Promise<Movie> => {
    const response = await api.put<Movie>(`/movies/${id}`, data)
    return response.data
  },

  delete: async (id: string): Promise<void> => {
    await api.delete(`/movies/${id}`)
  },

  uploadImage: async (file: File): Promise<string> => {
    const formData = new FormData()
    formData.append('file', file)
    const response = await api.post<{ imageUrl: string; message: string }>('/upload/image', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    })
    return response.data.imageUrl
  },
}

export default api




