# Blog API

# Contracts

## PostRequest

```
Author: string
Content: string
Description: string?
Tags: IReadOnlyList<string>
Title: string
```

## PostResponse

```
Author: string
Content: string
Description: string?
Id: int
Published: DateOnly
Tags: IReadOnlyList<string>
Title: string
```

# Endpoints

## Get post

Retrieves an post given an ID.

### Request

```http
GET /posts/1 HTTP/1.1
Accept: application/json
Host: localhost
```

### Response - 200 OK

```http
HTTP/1.1 200 OK
Content-Type: application/json
```

```json
{
  "author": "Rafael Negron",
  "content": "This is sample content",
  "description": "This is a sample description",
  "id": 1,
  "published": "2026-12-27",
  "tags": ["general"],
  "title": "This is a sample title"
}
```

### Response - 404 Not Found

```http
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
```

```json
{
  "detail": "Post 4 cannot be found",
  "instance": "/posts/4",
  "status": 404,
  "title": "Post not found",
  "type": "http://localhost/problems/post-not-found"
}
```

## Create post

Creates a new post.

### Request

```http
POST /posts HTTP/1.1
Accept: application/json
Content-Type: application/json
Host: localhost
```

```json
{
  "author": "Rafael Negron",
  "content": "This is sample content",
  "description": "This is a sample description",
  "tags": ["general"],
  "title": "This is a sample title"
}
```

### Response - 201 Created

```http
HTTP/1.1 201 Created
Content-Type: application/json
Location: /posts/1
```

```json
{
  "author": "Rafael Negron",
  "content": "This is sample content",
  "description": "This is a sample description",
  "id": 1,
  "published": "2026-12-27",
  "tags": ["general"],
  "title": "This is a sample title"
}
```
