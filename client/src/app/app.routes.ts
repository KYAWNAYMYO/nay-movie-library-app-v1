import { Routes } from '@angular/router';
import { Home } from '../features/home/home';
import { MovieList } from '../features/movies/movie-list/movie-list';
import { NotFound } from '../shared/errors/not-found/not-found';
import { MoviePopular } from '../features/movies/movie-popular/movie-popular';
import { MovieToprated } from '../features/movies/movie-toprated/movie-toprated';
import { MovieUpcoming } from '../features/movies/movie-upcoming/movie-upcoming';
import { authGuard } from '../core/guards/auth-guard';
import { MemberList } from '../features/members/member-list/member-list';


export const routes: Routes = [
    { path: '', component: Home },
    { 
        path:'', 
        runGuardsAndResolvers: 'always',
        canActivate: [authGuard],
        children: [
            { path:'members', component: MemberList}
        ]
    },
    { path: '', component: MovieList},
    { path: 'popular', component: MoviePopular },
    { path: 'toprated', component: MovieToprated },
    { path: 'upcoming', component: MovieUpcoming },
    // {
    //     path: '', 
    //     children: [
    //         { path: 'popular', component: MovieList },
    //     ]
    // }
    { path: '**', component: NotFound },
];
