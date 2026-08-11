# Tetiko Cities API

Cities API is a REST API for testing calls to a server from the frontend. The project was inspired by a simmilar service employed by IT Högskolans education but built completly independantly from that.

A student can call the REST api on Tetikos network and can practive the most common HTTP request methods such as `GET`, `POST`, `DELETE`, `PUT` & `PATCH`.

## Techstack

The project was build using .Net9.0 and is deployed on Tetikos server using Docker.

The datahandeling is done using Entity Framework Core and the Database is SQlite3 for ease of use.

## Features

Call the REST API with following methods:

- `GET`: Returns City data.
- `POST`: Adds new city data.
- `DELETE`: Deletes city data.
- `PUT`: Edit city data.
- `PATCH`: Change any data in a city object.

The Database is seeded with a initial set of cities from Cities.json. And once every hour the list of cities is reset back to its default state to allow the students to safely delete and update their cities however they want.
So no information gets lost even if a student choses to delete the entire list of cities.

## Endpoints

Below is a list of the different endpoints and their expected data and what they return.
The server is only reachable through the Tetiko Hisingen network and is currently avalible on the following URL's:
- `http://cities.tetiko/api/cities` API
- `http://docs.cities.tetiko/` Documentation (swagger)

Feel free to try these endpoints in Postman etc before you use it in your app.

- `Get All Cities`
  Method: `GET`
  Endpoint: `http://cities.tetiko:5050/api/cities`
  Returns: `[
    {
        "id": 1,
        "name": "Stockholm",
        "population": 975551
    },
    {
        "id": 2,
        "name": "Göteborg",
        "population": 583056
    },
    {
        "id": 3,
        "name": "Malmö",
        "population": 347949
    },
    {
        "id": 4,
        "name": "Uppsala",
        "population": 233839
    },
    {
        "id": 5,
        "name": "Västerås",
        "population": 158010
    },
    {
        "id": 6,
        "name": "Arboga",
        "population": 2000
    },
    {
        "id": 9,
        "name": "Majorna",
        "population": 1337
    }
]`

