package httptests

import (
	"bytes"
	"encoding/json"
	"net/http"
	"strings"
	"testing"
	"time"
	"yucahead/HttpTests/helpers"
)

type ThirdpartyDto struct {
	Id   int
	Name string
	RUC  string
}

type ThirdpartyRequest struct {
	Name       string  `json:"name"`
	RUC        *string `json:"ruc"`
	Code       *string `json:"code"`
	IsCustomer bool    `json:"isCustomer"`
	IsSupplier bool    `json:"isSupplier"`
}

type ThirdpartyResponse struct {
	Id   int
	Name string
	RUC  string
}

func __CreateThirdpartyPost__(
	t *testing.T,
	accessToken string,
	baseUrl string,
	request ThirdpartyRequest,
) *http.Response {
	t.Helper()

	body, err := json.Marshal(request)

	if err != nil {
		t.Fatal(err)
	}

	req, err := http.NewRequest(
		http.MethodPost,
		strings.TrimRight(baseUrl, "/")+"/api/thirdparty/create",
		bytes.NewBuffer(body),
	)

	if err != nil {
		t.Fatal(err)
	}

	req.Header.Set("Authorization", "Bearer "+accessToken)
	req.Header.Set("Content-Type", "application/json")

	client := &http.Client{
		Timeout: 10 * time.Second,
	}

	res, err := client.Do(req)
	if err != nil {
		t.Fatal(err)
	}

	return res
}

func TestCreate_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := helpers.GetAccessToken(t, config)

	request := ThirdpartyRequest{Name: "Bane the NOT-Banner", IsSupplier: true}

	res := __CreateThirdpartyPost__(t, token, config.BaseURL, request)
	defer res.Body.Close()

	var tpRes ThirdpartyDto

	if err := json.NewDecoder(res.Body).Decode(&tpRes); err != nil {
		t.Log(res)
		t.Fatalf("Invalid response JSON: %v", err)
	}

	if res.StatusCode != 200 {
		t.Log(res)
		t.Errorf("Response expected: 200 OK, Gotten: %s", res.Status)
	}
}

/*
func TestCreate_Error(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := helpers.GetAccessToken(t, config)

	request := ThirdpartyRequest{}

}
*/
