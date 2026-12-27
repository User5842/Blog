# Blog API

# Contracts

## PostResponse

```
Author: string
Content: string
Description: string?
Id: int
Published: DateOnly
Tags: IList<string>
Title: string
```

# Endpoints

## Get article

Retrieves an article given an ID.

### Request

```http
GET /posts/1 HTTP/1.1
Accept: application/json
Host: localhost
```

### Response

```http
HTTP /1.1 200 OK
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
