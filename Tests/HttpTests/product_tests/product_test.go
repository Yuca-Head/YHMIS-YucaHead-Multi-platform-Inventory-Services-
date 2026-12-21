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

type ProductRequest struct {
	Name            string  `json:"name"`
	SKU             string  `json:"sku"`
	Description     *string `json:"description"`
	CategoryId      int     `json:"categoryId"`
	BrandId         *int    `json:"brandId"`
	UnitOfMeasureId int     `json:"unitOfMeasureId"`
}

type ProductDto struct {
	Id            int
	Name          string
	SKU           string
	Description   string
	CategoryDto   CategoryDto
	BrandDto      BrandDto
	UnitOfMeasure UnitOfMeasureDto
}

// Arranges

func createProductPost(
	t *testing.T,
	token string,
	baseURL string,
	request ProductRequest,
) *http.Response {
	t.Helper()

	body, err := json.Marshal(request)
	if err != nil {
		t.Fatal(err)
	}

	req, err := http.NewRequest(
		http.MethodPost,
		strings.TrimRight(baseURL, "/")+"/api/products/create",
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

func getProduct(
	t *testing.T,
	token string,
	baseURL string,
	id int,
) *http.Response {
	t.Helper()

	endpoint := fmt.Sprintf(
		"%s/api/products/%d",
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

func createProductForTest(
	t *testing.T,
	token string,
	baseURL string,
) int {
	t.Helper()

	categoryId := createCategoryForTest(t, token, baseURL)
	brandId := createBrandForTest(t, token, baseURL)
	umId := createUMForTest(t, token, baseURL)

	description := "Product created for HTTP testing"

	request := ProductRequest{
		Name:            "Test " + t.Name(),
		SKU:             fmt.Sprintf("T%d", time.Now().UnixNano()%10000000),
		Description:     &description,
		CategoryId:      categoryId,
		BrandId:         &brandId,
		UnitOfMeasureId: umId,
	}

	res := createProductPost(t, token, baseURL, request)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		helpers.ReadPlainTextResponse(*res, t)
		t.Fatalf("Could not create test product: %s", res.Status)
	}

	var id int

	if err := json.NewDecoder(res.Body).Decode(&id); err != nil {
		t.Fatalf("Invalid product response JSON: %v", err)
	}

	return id
}

// Tests
// Creates a product.
func TestCreateProduct_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	categoryId := createCategoryForTest(t, token, config.BaseURL)
	brandId := createBrandForTest(t, token, config.BaseURL)
	umId := createUMForTest(t, token, config.BaseURL)

	description := "Product created for HTTP testing"

	request := ProductRequest{
		Name:            "Test " + t.Name(),
		SKU:             fmt.Sprintf("T%d", time.Now().UnixNano()%10000000), //Must be 8
		Description:     &description,
		CategoryId:      categoryId,
		BrandId:         &brandId,
		UnitOfMeasureId: umId,
	}

	res := createProductPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	if res.StatusCode == http.StatusConflict {
		t.Skip("Product was probably made for same test previously")
	}

	if res.StatusCode != http.StatusOK {
		helpers.ReadPlainTextResponse(*res, t)
		t.Fatalf("Expected: 200 OK, Gotten: %s", res.Status)
	}

	var product int

	if err := json.NewDecoder(res.Body).Decode(&product); err != nil {
		t.Fatalf("Invalid response JSON: %v", err)
	}
}

// Tries to create a product when a category does not exist.
func TestCreateProduct_NotFound_Category(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	umId := createUMForTest(t, token, config.BaseURL)

	request := ProductRequest{
		Name:            "Test Product",
		SKU:             fmt.Sprintf("T%d", time.Now().UnixNano()%10000000),
		CategoryId:      0,
		UnitOfMeasureId: umId,
	}

	res := createProductPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNotFound {
		helpers.ReadPlainTextResponse(*res, t)
		t.Errorf("Expected: 404 NOT FOUND, Gotten: %s", res.Status)
	}
}

// Tries to create a product when Unit of measure does not exist.
// Is needed that default value exists in db (Unit).
func TestCreateProduct_NotFound_UnitOfMeasure(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	categoryId := createCategoryForTest(t, token, config.BaseURL)

	request := ProductRequest{
		Name:            "Test Product",
		SKU:             fmt.Sprintf("T%d", time.Now().UnixNano()%10000000),
		CategoryId:      categoryId,
		UnitOfMeasureId: -1,
	}

	res := createProductPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNotFound {
		helpers.ReadPlainTextResponse(*res, t)
		t.Errorf("Expected: 404 NOT FOUND, Gotten: %s", res.Status)
	}
}

// Tries to create a product when a brand does not exist.
func TestCreateProduct_NotFound_Brand(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	categoryId := createCategoryForTest(t, token, config.BaseURL)
	umId := createUMForTest(t, token, config.BaseURL)

	invalidBrandId := -1

	request := ProductRequest{
		Name:            "Test Product",
		SKU:             fmt.Sprintf("T%d", time.Now().UnixNano()%10000000),
		CategoryId:      categoryId,
		BrandId:         &invalidBrandId,
		UnitOfMeasureId: umId,
	}

	res := createProductPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNotFound {
		helpers.ReadPlainTextResponse(*res, t)
		t.Errorf("Expected: 404 NOT FOUND, Gotten: %s", res.Status)
	}
}

// Gets a product and map it.
func TestGetProduct_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	id := createProductForTest(t, token, config.BaseURL)

	res := getProduct(t, token, config.BaseURL, id)
	defer res.Body.Close()

	if res.StatusCode == http.StatusConflict {
		t.Skip("Unit of measure probably exists")
	}

	if res.StatusCode != http.StatusOK {
		t.Errorf("Expected: 200 OK, Gotten: %s", res.Status)
	}

	var product ProductDto

	if err := json.NewDecoder(res.Body).Decode(&product); err != nil {
		t.Fatalf("Invalid response JSON: %v", err)
	}
}

// Tries to get a product when it does not exist.
func TestGetProduct_NotFound(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

	res := getProduct(t, token, config.BaseURL, 2147483647-10) //Max number to avoid existing values
	defer res.Body.Close()

	if res.StatusCode != http.StatusNotFound {
		t.Errorf("Expected: 404 NOT FOUND, Gotten: %s", res.Status)
	}
}
