package thirdparty_tests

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
	RUC  *string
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

//Arranges

func createThirdpartyPost(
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

//tests

// Create a thirdparty with both existing roles (customer and supplier).
func TestCreate_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	request := ThirdpartyRequest{Name: "Bane the NOT-Banner", IsSupplier: true, IsCustomer: false}

	res := createThirdpartyPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	var tpRes ThirdpartyDto

	if res.StatusCode != 200 {
		t.Log(res)
		t.Fatalf("Response expected: 200 OK, Gotten: %s", res.Status)
	}

	if err := json.NewDecoder(res.Body).Decode(&tpRes); err != nil {
		t.Log(res)
		t.Fatalf("Invalid response JSON: %v", err)
	}

}

// Creates a thirdparty with both roles with a custom code.
// If code already exists (for previous tests) test is skipped.
func TestCreate_Ok_WithInsertedCode(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	code := "THIS-is:My{code}"

	request := ThirdpartyRequest{Name: "Super-Test-TP", IsSupplier: true, IsCustomer: true, Code: &code}

	res := createThirdpartyPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	var tpRes ThirdpartyDto

	if res.StatusCode == http.StatusConflict {
		t.Skip("Seems like code already exists...")
	}

	if res.StatusCode != http.StatusBadRequest {
		t.Log(res)
		t.Fatalf("Response expected: 200 OK, Gotten: %s", res.Status)
	}
	if err := json.NewDecoder(res.Body).Decode(&tpRes); err != nil {
		t.Log(res)
		t.Fatalf("Invalid response JSON: %v", err)
	}

}

// Tries to create a thirdparty with a custom code that does not have the expected format.
func TestCreate_BadRequest_InvalidCode(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	code := "tin"

	request := ThirdpartyRequest{Name: "Notta baby...Yet?", IsSupplier: true, IsCustomer: true, Code: &code}

	res := createThirdpartyPost(t, token, config.BaseURL, request)
	defer res.Body.Close()
	if res.StatusCode != 400 {

		t.Log(res)
		t.Errorf("Response expected: 400 OK, Gotten: %s", res.Status)
	}
}

// Tries to create a thirdparty with no name.
func TestCreate_BadRequest_EmptyName(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	request := ThirdpartyRequest{Name: "", IsSupplier: true, IsCustomer: true}

	res := createThirdpartyPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	if res.StatusCode != 400 {
		t.Log(res)
		t.Errorf("Expected: 400 BAD REQUEST, Gotten: %v", res.Status)
	}
}

// Tries to create a thirdparty with no role.
func TestCreate_BadRequest_NoRole(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	request := ThirdpartyRequest{Name: "YucaMan"}

	res := createThirdpartyPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	if res.StatusCode != 400 {
		t.Log(res)
		t.Errorf("Expected: 400 BAD REQUEST, Gotten: %v", res.Status)
	}
}
