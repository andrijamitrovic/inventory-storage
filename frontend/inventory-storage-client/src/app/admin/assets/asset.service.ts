import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { AssetItem, CreateAssetItemRequest } from './asset.models';

@Injectable({
  providedIn: 'root'
})
export class AssetService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl}/admin/assets`;

  getAssets(): Observable<AssetItem[]> {
    return this.http.get<AssetItem[]>(this.apiUrl);
  }

  createAsset(request: CreateAssetItemRequest): Observable<AssetItem> {
    return this.http.post<AssetItem>(this.apiUrl, request);
  }
}