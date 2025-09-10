# Checkpoint 004 - Biblioteca (ASP.NET Core + MongoDB)

## Requisitos atendidos
- Banco de dados MongoDB com uma única coleção `books`.
- Modelos: `Book` com objeto `Author` embutido (embedding).
- Contexto: cliente MongoDB configurado.
- Controladores: API CRUD implementada.
- Modelagem de dados: Author embutido no documento Book (não existe coleção separada de autores).

## Como rodar (modo rápido)
Pré-requisitos:
- .NET SDK 7+ (ou versão compatível)

- Alunos: Leonardo Cadena de Souza - RM557528
Projeto: Checkpoint 004 - Biblioteca
Forma de entrega: Individual
Data: 2025-09-09

### Como usar - Swagger
Get
- retorna
- [
  {
    "id": "string",
    "title": "string",
    "isbn": "string",
    "year": 0,
    "publisher": "string",
    "author": {
      "name": "string",
      "biography": "string",
      "birthDate": "2025-09-10T00:31:56.936Z"
    }
  }
]


- POST criar:


POST https://localhost:5001/api/books
 -H "Content-Type: application/json" -d '{
"title":"Exemplo",
"isbn":"1234567890",
"year":2024,
"publisher":"Editora X",
"author": {
"name":"Autor Nome",
"biography":"Biografia pequena"
}
}' -k


- PUT atualizar pelo {id}:

POST https://localhost:5001/api/books
 -H "Content-Type: application/json" -d '{
"title":"Exemplo",
"isbn":"1234567890",
"year":2024,
"publisher":"Editora X",
"author": {
"name":"Autor Nome",
"biography":"Biografia pequena"
}
}' -k


- DELETE:


DELETE https://localhost:5001/api/books/{id}
 -k
