package product_tests

import (
	"bytes"
	"encoding/json"
	"fmt"
	"net/http"
	"strings"
	"testing"
	"time"
	"yucahead/HttpTests/helpers"
)

type UnitOfMeasureDto struct {
	Id           int
	Name         string
	Abreviattion string
}

type UnitOfMeasureRequest struct {
	Name         string  `json:"name"`
	Abbreviation *string `json:"abbreviation"`
}

// Arranges

func createUMPost(
	t *testing.T,
	token string,
	baseURL string,
	request UnitOfMeasureRequest,
) *http.Response {
	t.Helper()

	body, err := json.Marshal(request)
	if err != nil {
		t.Fatal(err)
	}

	req, err := http.NewRequest(
		http.MethodPost,
		strings.TrimRight(baseURL, "/")+"/api/unitOfMeasure/create",
		bytes.NewBuffer(body),
	)
	if err != nil {
		t.Fatal(err)
	}

	req.Header.Set("Authorization", "Bearer "+token)
	req.Header.Set("Content-Type", "application/json")

	client := &http.Client{Timeout: 10 * time.Second}

	res, err := client.Do(req)
	if err != nil {
		t.Fatal(err)
	}

	return res
}

func getUM(
	t *testing.T,
	token string,
	baseURL string,
	id int,
) *http.Response {
	t.Helper()

	endpoint := fmt.Sprintf(
		"%s/api/unitOfMeasure/%d",
		strings.TrimRight(baseURL, "/"),
		id,
	)

	req, err := http.NewRequest(http.MethodGet, endpoint, nil)
	if err != nil {
		t.Fatal(err)
	}

	req.Header.Set("Authorization", "Bearer "+token)

	client := &http.Client{Timeout: 10 * time.Second}

	res, err := client.Do(req)
	if err != nil {
		t.Fatal(err)
	}

	return res
}

func getUMs(
	t *testing.T,
	token string,
	baseURL string,
) *http.Response {
	t.Helper()

	req, err := http.NewRequest(
		http.MethodGet,
		strings.TrimRight(baseURL, "/")+"/api/unitOfMeasure",
		nil,
	)
	if err != nil {
		t.Fatal(err)
	}

	req.Header.Set("Authorization", "Bearer "+token)

	client := &http.Client{Timeout: 10 * time.Second}

	res, err := client.Do(req)
	if err != nil {
		t.Fatal(err)
	}

	return res
}
func createUMForTest(
	t *testing.T,
	token string,
	baseURL string,
) int {
	t.Helper()

	abbreviation := fmt.Sprintf("T%04d", time.Now().UnixNano()%10000)

	request := UnitOfMeasureRequest{
		Name:         "Test " + t.Name(),
		Abbreviation: &abbreviation,
	}

	var res *http.Response
	var count = 0

	for true {
		res = createUMPost(t, token, baseURL, request)

		if count == 100 {
			t.Fatalf("Response was 409 Conflict %d times", count)
		}

		if res.StatusCode == http.StatusConflict {
			request.Name = fmt.Sprintf("%s-%d", request.Name, count)
			abbreviation = fmt.Sprintf("T%04d", time.Now().UnixNano()%10000)
			continue
		}

		break
	}

	if count > 0 {
		t.Logf("http status was 409 CONFLICT %d times", count)
	}

	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		helpers.ReadPlainTextResponse(*res, t)
		t.Fatalf("Could not create test unit of measure: %s", res.Status)
	}

	var id int

	if err := json.NewDecoder(res.Body).Decode(&id); err != nil {
		t.Fatalf("Invalid unit of measure response JSON: %v", err)
	}

	return id
}

// Tests

func TestCreateUM_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	abbreviation := fmt.Sprintf("T%d", time.Now().UnixNano()%10000)
	t.Log(abbreviation)
	request := UnitOfMeasureRequest{
		Name:         "Test " + t.Name(),
		Abbreviation: &abbreviation,
	}

	res := createUMPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	if res.StatusCode == http.StatusConflict {
		t.Skip("Unit of measure was probably made for same test previously")
	}

	if res.StatusCode != http.StatusOK {
		helpers.ReadPlainTextResponse(*res, t)
		t.Fatalf("Expected: 200 OK, Gotten: %s", res.Status)
	}

	var um int

	if err := json.NewDecoder(res.Body).Decode(&um); err != nil {
		t.Fatalf("Invalid response JSON: %v", err)
	}
}

func TestGetUM_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	id := createUMForTest(t, token, config.BaseURL)

	res := getUM(t, token, config.BaseURL, id)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		t.Errorf("Expected: 200 OK, Gotten: %s", res.Status)
	}
}

func TestGetUM_NotFound(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	res := getUM(t, token, config.BaseURL, -1)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNotFound {
		t.Errorf("Expected: 404 NOT FOUND, Gotten: %s", res.Status)
	}
}

func TestGetUMs_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	res := getUMs(t, token, config.BaseURL)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		t.Errorf("Expected: 200 OK, Gotten: %s", res.Status)
	}

	var ums []UnitOfMeasureDto

	if err := json.NewDecoder(res.Body).Decode(&ums); err != nil {
		t.Fatalf("Invalid response JSON: %v", err)
	}
}
