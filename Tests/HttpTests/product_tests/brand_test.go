package product_tests

import (
	"encoding/json"
	"fmt"
	"net/http"
	"net/url"
	"strings"
	"testing"
	"time"
	"yucahead/HttpTests/helpers"
)

// Arranges
type BrandDto struct {
	Id   int
	Name string
}

func createBrandPost(
	t *testing.T,
	token string,
	baseURL string,
	name string,
) *http.Response {
	t.Helper()

	endpoint := fmt.Sprintf(
		"%s/api/brand/create?name=%s",
		strings.TrimRight(baseURL, "/"),
		url.QueryEscape(name),
	)

	req, err := http.NewRequest(http.MethodPost, endpoint, nil)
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

func getBrand(
	t *testing.T,
	token string,
	baseURL string,
	id int,
) *http.Response {
	t.Helper()

	endpoint := fmt.Sprintf(
		"%s/api/brand/%d",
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

func getBrands(
	t *testing.T,
	token string,
	baseURL string,
) *http.Response {
	t.Helper()

	req, err := http.NewRequest(
		http.MethodGet,
		strings.TrimRight(baseURL, "/")+"/api/brand",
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

func createBrandForTest(
	t *testing.T,
	token string,
	baseURL string,
) int {
	t.Helper()

	name := fmt.Sprintf("Test %s %d", t.Name(), time.Now().UnixNano())

	res := createBrandPost(t, token, baseURL, name)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		helpers.ReadPlainTextResponse(*res, t)
		t.Fatalf("Could not create test brand: %s", res.Status)
	}

	var id int

	if err := json.NewDecoder(res.Body).Decode(&id); err != nil {
		t.Fatalf("Invalid brand response JSON: %v", err)
	}

	return id
}

// Tests

func TestCreateBrand_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	name := fmt.Sprintf("Test %s %d", t.Name(), time.Now().UnixNano())

	res := createBrandPost(t, token, config.BaseURL, name)
	defer res.Body.Close()

	if res.StatusCode == http.StatusConflict {
		t.Skip("Brand was probably made for same test previously")
	}

	if res.StatusCode != http.StatusOK {
		helpers.ReadPlainTextResponse(*res, t)
		t.Fatalf("Expected: 200 OK, Gotten: %s", res.Status)
	}

	var brand int

	if err := json.NewDecoder(res.Body).Decode(&brand); err != nil {
		t.Fatalf("Invalid response JSON: %v", err)
	}
}

func TestCreateBrand_Conflict_Repeated(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	name := fmt.Sprintf("Test %s %d", t.Name(), time.Now().UnixNano())

	first := createBrandPost(t, token, config.BaseURL, name)
	defer first.Body.Close()

	if first.StatusCode != http.StatusOK {
		t.Fatalf("Could not create initial brand: %s", first.Status)
	}

	res := createBrandPost(t, token, config.BaseURL, name)
	defer res.Body.Close()

	if res.StatusCode != http.StatusConflict {
		helpers.ReadPlainTextResponse(*res, t)
		t.Errorf("Expected: 409 CONFLICT, Gotten: %s", res.Status)
	}
}

func TestGetBrand_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	id := createBrandForTest(t, token, config.BaseURL)

	res := getBrand(t, token, config.BaseURL, id)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		t.Errorf("Expected: 200 OK, Gotten: %s", res.Status)
	}
}

func TestGetBrand_NotFound(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	res := getBrand(t, token, config.BaseURL, -1)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNotFound {
		t.Errorf("Expected: 404 NOT FOUND, Gotten: %s", res.Status)
	}
}

func TestGetBrands_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	res := getBrands(t, token, config.BaseURL)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		t.Errorf("Expected: 200 OK, Gotten: %s", res.Status)
	}

	var brands []BrandDto

	if err := json.NewDecoder(res.Body).Decode(&brands); err != nil {
		t.Fatalf("Invalid response JSON: %v", err)
	}
}
