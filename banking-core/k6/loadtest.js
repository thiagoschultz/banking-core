import http from 'k6/http';

export default function () {

    http.post(
        "http://localhost:8080/api/payments",
        JSON.stringify({
            amount: 100
        })
    );

}