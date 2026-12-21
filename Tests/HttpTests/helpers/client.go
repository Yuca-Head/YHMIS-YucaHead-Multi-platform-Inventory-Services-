package helpers

import (
	"bytes"
	"encoding/json"
	"fmt"
	"io"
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

func GetAccessToken() (string, error) {

	config := LoadConfig(nil)

	payload := map[string]string{
		"email":    config.TestEmail,
		"password": config.TestPassword,
	}

	body, err := json.Marshal(payload)
	if err != nil {
		return "", err
	}

	req, err := http.NewRequest(
		http.MethodPost,
		strings.TrimRight(config.BaseURL, "/")+"/api/auth/login",
		bytes.NewBuffer(body),
	)

	if err != nil {
		return "", err
	}

	req.Header.Set("Content-Type", "application/json")

	client := &http.Client{
		Timeout: 10 * time.Second,
	}

	res, err := client.Do(req)
	if err != nil {
		return "", err
	}

	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		return "", fmt.Errorf("Expected %d, got %d",
			http.StatusOK,
			res.StatusCode)
	}

	var loginResponse LoginResponse

	if err := json.NewDecoder(res.Body).Decode(&loginResponse); err != nil {
		return "", err
	}

	return loginResponse.AccessToken, nil
}

func ReadPlainTextResponse(res http.Response, t *testing.T) {

	t.Helper()
	body, err := io.ReadAll(res.Body)
	if err != nil {
		t.Fatalf("Cannot read response body: %v", err)
	}

	t.Log(string(body))
}
