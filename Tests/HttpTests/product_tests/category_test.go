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

type CategoryDto struct {
	Id   int
	Name string
}

// Arranges

func createCategoryPost(
	t *testing.T,
	token string,
	baseURL string,
	name string,
) *http.Response {
	t.Helper()

	endpoint := fmt.Sprintf(
		"%s/api/category/create?name=%s",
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

func getCategory(
	t *testing.T,
	token string,
	baseURL string,
	id int,
) *http.Response {
	t.Helper()

	endpoint := fmt.Sprintf(
		"%s/api/category/%d",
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

func getCategoryPage(
	t *testing.T,
	token string,
	baseURL string,
	cursor int,
	pageSize int,
) *http.Response {
	t.Helper()

	endpoint := fmt.Sprintf(
		"%s/api/category/page/%d/%d",
		strings.TrimRight(baseURL, "/"),
		cursor,
		pageSize,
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

func createCategoryForTest(
	t *testing.T,
	token string,
	baseURL string,
) int {
	t.Helper()

	name := fmt.Sprintf("Test %s %d", t.Name(), time.Now().UnixNano())

	res := createCategoryPost(t, token, baseURL, name)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		helpers.ReadPlainTextResponse(*res, t)
		t.Fatalf("Could not create test category: %s", res.Status)
	}

	var id int

	if err := json.NewDecoder(res.Body).Decode(&id); err != nil {
		t.Fatalf("Invalid category response JSON: %v", err)
	}

	return id
}

// Tests

func TestCreateCategory_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	name := fmt.Sprintf("Test %s %d", t.Name(), time.Now().UnixNano())

	res := createCategoryPost(t, token, config.BaseURL, name)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		helpers.ReadPlainTextResponse(*res, t)
		t.Fatalf("Expected: 200 OK, Gotten: %s", res.Status)
	}

	var category int

	if err := json.NewDecoder(res.Body).Decode(&category); err != nil {
		t.Fatalf("Invalid response JSON: %v", err)
	}
}

func TestCreateCategory_Conflict_Repeated(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	name := fmt.Sprintf("Test %s %d", t.Name(), time.Now().UnixNano())

	first := createCategoryPost(t, token, config.BaseURL, name)
	defer first.Body.Close()

	if first.StatusCode != http.StatusOK {
		t.Fatalf("Could not create initial category: %s", first.Status)
	}

	res := createCategoryPost(t, token, config.BaseURL, name)
	defer res.Body.Close()

	if res.StatusCode != http.StatusConflict {
		helpers.ReadPlainTextResponse(*res, t)
		t.Errorf("Expected: 409 CONFLICT, Gotten: %s", res.Status)
	}
}

func TestGetCategory_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	id := createCategoryForTest(t, token, config.BaseURL)

	res := getCategory(t, token, config.BaseURL, id)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		t.Errorf("Expected: 200 OK, Gotten: %s", res.Status)
	}
}

func TestGetCategory_NotFound(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	res := getCategory(t, token, config.BaseURL, 0)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNotFound {
		t.Errorf("Expected: 404 NOT FOUND, Gotten: %s", res.Status)
	}
}

func TestGetCategoryPage_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	res := getCategoryPage(t, token, config.BaseURL, 0, 10)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		t.Errorf("Expected: 200 OK, Gotten: %s", res.Status)
	}
}
