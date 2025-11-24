import { Component, OnInit } from '@angular/core';
import { TarefasService } from './tarefas.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {

  tarefas: any[] = [];
  novaTarefa = '';

  constructor(private api: TarefasService) {}

  ngOnInit() {
    this.carregar();
  }

  carregar() {
    this.api.listar().subscribe(x => this.tarefas = x);
  }

  adicionar() {
    if (!this.novaTarefa.trim()) return;

    this.api.adicionar(this.novaTarefa).subscribe(() => {
      this.novaTarefa = '';
      this.carregar();
    });
  }

  concluir(id: number) {
    this.api.concluir(id).subscribe(() => this.carregar());
  }

  excluir(id: number) {
    this.api.excluir(id).subscribe(() => this.carregar());
  }
}
