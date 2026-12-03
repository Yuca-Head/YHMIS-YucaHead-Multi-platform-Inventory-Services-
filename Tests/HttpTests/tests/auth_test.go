package httptests

import (
	"encoding/json"
	"net/http"
	"testing"
	"time"
	"yucahead/HttpTests/helpers"
)

type LoginResponse struct {
	AccessToken string          `json:"accessToken"`
	ExpiresAt   time.Time       `json:"expiresAt"`
	User        json.RawMessage `json:"user"`
}

// Expected Response: Ok
func TestLogin_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)

	res := helpers.CreateLoginPost(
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

	if loginResponse.AccessToken == "" {
		t.Error("Expected an access token")
	}

	if loginResponse.ExpiresAt.IsZero() {
		t.Error("Expected an expiration date")
	}

	if len(loginResponse.User) == 0 ||
		string(loginResponse.User) == "null" {
		t.Error("Expected user information")
	}
}
func TestLogin_NotFound(t *testing.T) {
	config := helpers.LoadConfig(t)
	res := helpers.CreateLoginPost(t, config.BaseURL, "JohnDoe@veryhotmail.net", "any")

	defer res.Body.Close()

	if res.StatusCode != 404 {
		t.Errorf("Status code expected: 404 NOT FOUND, gotten: %v", res.Status)
	}

}

func TestLogin_BadRequest_Password(t *testing.T) {
	config := helpers.LoadConfig(t)
	res := helpers.CreateLoginPost(t, config.BaseURL, config.TestEmail, "Hell2You")

	defer res.Body.Close()

	if res.StatusCode != 400 {
		t.Errorf("Status code expected: 400 BAD REQUEST, gotten: %v", res.Status)
	}
}

func TestLogin_Unauthorized(t *testing.T) {
	config := helpers.LoadConfig(t)

	res := helpers.CreateLoginPost(t, config.BaseURL, config.TestEmailDeactivated, config.TestPassword)

	if res.StatusCode != 401 {
		t.Errorf("Status code expected: 401 UNAUTHORIZED gotten: %v", res.Status)
	}
}

/*
GoodTest (it worked)
func TestCreatingUser(t *testing.T) {

	email := os.Getenv("YHMIS_TEST_EMAIL")
	password := os.Getenv("YHMIS_TEST_PASSWORD")

	res := *CreateLoginPost(email, password, t)
	defer res.Body.Close()

	// Assert: verify HTTP status
	if res.StatusCode != http.StatusOK {
		t.Fatalf("Expected status %d, got %d",
			http.StatusOK, res.StatusCode)
	}

	// Assert: verify response body
	var loginResponse LoginResponse

	Login_JsonDecode(res, &loginResponse, t)

	token := loginResponse.AccessToken

	payload := map[string]string{
		"Email":    "############",
		"Password": "###########",
	}

	body, err := json.Marshal(payload)
	if err != nil {
		t.Fatal(err)
	}

	req, err := http.NewRequest(http.MethodPost, BaseURL+"/api/auth/users/create", bytes.NewBuffer(body))

	if err != nil {
		log.Fatal(err)
	}
	req.Header.Set("Content-Type", "application/json")
	req.Header.Set("Authorization", "Bearer "+token)

	client := &http.Client{
		Timeout: 10 * time.Second,
	}
	resp, err := client.Do(req)

	if err != nil {
		return
	}

	if resp.StatusCode != 200 {
		log.Printf("Expected code: 200, gotten: %v", resp)
	}

	defer resp.Body.Close()
}
*/
