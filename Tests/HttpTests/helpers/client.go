package helpers

import (
	"bytes"
	"encoding/json"
	"net/http"
	"strings"
	"testing"
	"time"
)

type LoginResponse struct {
	AccessToken string          `json:"accessToken"`
	ExpiresAt   time.Time       `json:"expiresAt"`
	User        json.RawMessage `json:"user"`
}

func CreateLoginPost(
	t *testing.T,
	baseURL string,
	email string,
	password string,
) *http.Response {
	t.Helper()

	payload := map[string]string{
		"email":    email,
		"password": password,
	}

	body, err := json.Marshal(payload)
	if err != nil {
		t.Fatal(err)
	}

	req, err := http.NewRequest(
		http.MethodPost,
		strings.TrimRight(baseURL, "/")+"/api/auth/login",
		bytes.NewBuffer(body),
	)
	if err != nil {
		t.Fatal(err)
	}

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

func GetAccessToken(
	t *testing.T,
	config Config,
) string {
	t.Helper()

	res := CreateLoginPost(
		t,
		config.BaseURL,
		config.TestEmail,
		config.TestPassword,
	)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		t.Fatalf(
			"Expected %d, got %d",
			http.StatusOK,
			res.StatusCode,
		)
	}

	var loginResponse LoginResponse

	if err := json.NewDecoder(res.Body).Decode(&loginResponse); err != nil {
		t.Fatalf("Invalid response JSON: %v", err)
	}

	return loginResponse.AccessToken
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

func CreateThirdpartyPost(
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
