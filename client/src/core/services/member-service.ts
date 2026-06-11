import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { environment } from '../../environments/environment';
import { Member, MemberParams } from '../../types/member';
import { PaginationResult } from '../../types/pagination';
import { tap } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class MemberService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;
  editMode = signal(false); // toggle false or true to work on Member edit components
  member = signal<Member | null>(null);

    getMembers(memberParams: MemberParams) {
    let params = new HttpParams();

    params = params.append('pageNumber', memberParams.pageNumber);
    params = params.append('pageSize', memberParams.pageSize);
    if(memberParams.minAge) params = params.append('minAge', memberParams.minAge);
    if(memberParams.maxAge) params = params.append('maxAge', memberParams.maxAge);
    params = params.append('orderBy', memberParams.orderBy);
    if(memberParams.gender) params = params.append('gender', memberParams.gender);
    
    return this.http.get<PaginationResult<Member>>(this.baseUrl + 'member', {params}).pipe(
      tap(() => {
        localStorage.setItem('filters',JSON.stringify(memberParams))
      })
    );
  }

  getMember(id: string) {
    return this.http.get<Member>(this.baseUrl + 'members/' + id).pipe(
      tap(member => {
        this.member.set(member);
      })
    )
  }
}
