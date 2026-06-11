import { Component, inject, OnInit, signal } from '@angular/core';
import { Paginator } from '../../../shared/paginator/paginator';
import { ActivatedRoute } from '@angular/router';
import { MovieListService } from '../../../core/services/movie-list-service';
import { Movie, MovieParams } from '../../../types/movie-list';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-movie-popular',
  imports: [Paginator],
  templateUrl: './movie-popular.html',
  styleUrl: './movie-popular.css',
})
export class MoviePopular implements OnInit {
  private route = inject(ActivatedRoute);
  private movieListService = inject(MovieListService);
  protected paginatedMovies = signal<Movie | null>(null);
  protected movieParams = new MovieParams();
  protected imageUrl = environment.tmdbImageUrl;

  constructor() {
    const movieFilters = localStorage.getItem('movieFilters');
    if(movieFilters) {
      this.movieParams = JSON.parse(movieFilters);
    }    
  }

  ngOnInit(): void {    
    this.loadMovies();
  }

  loadMovies() {
    this.movieParams.MovieFilter = 'popular';
    this.movieListService.getMovies(this.movieParams).subscribe({
      next: result => {
        this.paginatedMovies.set(result);
      }
    })
  }

  onPageChange(event: {pageNumber: number, pageSize: number}) {
    this.movieParams.PageNumber = event.pageNumber;
    this.loadMovies();
  }

}
