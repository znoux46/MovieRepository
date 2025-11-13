'use client'

import { Movie } from '@/lib/api'
import MovieCard from './MovieCard'
import { motion } from 'framer-motion'
import { useEffect, useRef } from 'react'
import { Loader2 } from 'lucide-react'

interface MovieListProps {
  movies: Movie[]
  hasNextPage: boolean
  isFetchingNextPage: boolean
  onLoadMore: () => void
}

export default function MovieList({ movies, hasNextPage, isFetchingNextPage, onLoadMore }: MovieListProps) {
  const loadMoreRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    if (!hasNextPage || isFetchingNextPage) return

    const observer = new IntersectionObserver(
      (entries) => {
        if (entries[0].isIntersecting && hasNextPage && !isFetchingNextPage) {
          onLoadMore()
        }
      },
      { threshold: 0.1 }
    )

    const currentRef = loadMoreRef.current
    if (currentRef) {
      observer.observe(currentRef)
    }

    return () => {
      if (currentRef) {
        observer.unobserve(currentRef)
      }
    }
  }, [hasNextPage, isFetchingNextPage, onLoadMore])

  return (
    <motion.div
      initial={{ opacity: 0 }}
      animate={{ opacity: 1 }}
      transition={{ duration: 0.3 }}
      className="max-w-2xl mx-auto"
    >
      <div className="bg-white rounded-2xl border border-gray-200 overflow-hidden">
        {movies.map((movie, index) => (
          <MovieCard key={movie.id} movie={movie} index={index} />
        ))}
      </div>

      {/* Infinite scroll trigger */}
      {hasNextPage && (
        <div ref={loadMoreRef} className="flex justify-center py-8">
          {isFetchingNextPage && (
            <div className="flex items-center gap-2 text-gray-500">
              <Loader2 className="h-5 w-5 animate-spin" />
              <span>Loading more movies...</span>
            </div>
          )}
        </div>
      )}

      {!hasNextPage && movies.length > 0 && (
        <div className="text-center py-8 text-gray-500 text-sm">
          No more movies to load
        </div>
      )}
    </motion.div>
  )
}




