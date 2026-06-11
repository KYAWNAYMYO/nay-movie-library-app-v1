import { Component, OnInit, inject, signal } from '@angular/core';
import { MovieListService } from '../../../core/services/movie-list-service';
import { Movie, MovieParams } from '../../../types/movie-list';
import { environment } from '../../../environments/environment';
import { Paginator } from '../../../shared/paginator/paginator';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-movie-list',
  imports: [Paginator],
  templateUrl: './movie-list.html',
  styleUrl: './movie-list.css',
})
export class MovieList implements OnInit {
  private route = inject(ActivatedRoute);
  private movieListService = inject(MovieListService);
  protected paginatedMovies = signal<Movie | null>(null);
  protected movieParams = new MovieParams();
  protected imageUrl = environment.tmdbImageUrl;
  private discoveredBy = signal<string | null>(null);

  constructor() {
/*     this.route.paramMap.subscribe(params => {
      this.discoveredBy.set(params.get('discoveredBy'));
    }) */

    const movieFilters = localStorage.getItem('movieFilters');
    if(movieFilters) {
      this.movieParams = JSON.parse(movieFilters);
    }
  }

  ngOnInit(): void {
    //console.log('discoveredBy: ', this.discoveredBy);
    this.loadMovies();
  }

  loadMovies() {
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
