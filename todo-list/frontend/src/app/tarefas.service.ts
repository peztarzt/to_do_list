import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class TarefasService {

  private api = 'http://localhost:5000/api/tarefas';

  constructor(private http: HttpClient) {}

  listar() {
    return this.http.get<any[]>(this.api);
  }

  adicionar(nome: string) {
    return this.http.post(this.api, nome);
  }

  concluir(id: number) {
    return this.http.put(`${this.api}/${id}/concluir`, {});
  }

  excluir(id: number) {
    return this.http.delete(`${this.api}/${id}`);
  }
}
