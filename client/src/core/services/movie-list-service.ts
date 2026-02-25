import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { environment } from '../../environments/environment';
import { Movie, MovieParams } from '../../types/movie-list';
import { PaginationResult } from '../../types/pagination';
import { tap } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class MovieListService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;
  movies = signal<Movie | null> (null);

  getMovies(movieParams: MovieParams) {
    let params = new HttpParams();

    params = params.append('pageNumber', movieParams.pageNumber);
    if(movieParams.moviefilter) params = params.append('moviefilter', movieParams.moviefilter)
    console.log('Movie filter by: ', movieParams.moviefilter)

    return this.http.get<Movie>(this.baseUrl + 'movie', {params}).pipe(
      tap(() => {
        localStorage.setItem('filters',JSON.stringify(movieParams))
      })
    )
  }
}
