package httptests

import (
	"encoding/json"
	"fmt"
	"net/http"
	"strings"
	"testing"
	"time"
	"yucahead/HttpTests/helpers"
)

//roles
//arranges

func assignRolePost(
	t *testing.T,
	accessToken string,
	baseURL string,
	thirdpartyId int,
	role string,
) *http.Response {
	t.Helper()

	endpoint := fmt.Sprintf(
		"%s/api/thirdparty/%d/roles/%s/assign",
		strings.TrimRight(baseURL, "/"),
		thirdpartyId,
		role,
	)

	req, err := http.NewRequest(http.MethodPost, endpoint, nil)
	if err != nil {
		t.Fatal(err)
	}

	req.Header.Set("Authorization", "Bearer "+accessToken)

	client := &http.Client{
		Timeout: 10 * time.Second,
	}

	res, err := client.Do(req)
	if err != nil {
		t.Fatal(err)
	}

	return res
}

func createThirdpartyForRole(
	t *testing.T,
	token string,
	baseURL string,
	isCustomer bool,
	code *string,
) int {
	t.Helper()

	request := ThirdpartyRequest{
		Name:       "Test " + t.Name(),
		IsCustomer: isCustomer,
		IsSupplier: !isCustomer,
		Code:       code,
	}

	res := createThirdpartyPost(t, token, baseURL, request)
	defer res.Body.Close()

	if res.StatusCode != http.StatusOK {
		t.Fatalf("Could not create test thirdparty: %s", res.Status)
	}

	var tp ThirdpartyDto

	if err := json.NewDecoder(res.Body).Decode(&tp); err != nil {
		t.Fatalf("Invalid thirdparty response JSON: %v", err)
	}

	return tp.Id
}

//tests

func TestAssignCustomer_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := helpers.GetAccessToken(t, config)

	// Create a thirdparty that is not yet a customer.
	id := createThirdpartyForRole(t, token, config.BaseURL, false, nil)

	res := assignRolePost(
		t,
		token,
		config.BaseURL,
		id,
		"customer",
	)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNoContent {
		helpers.ReadPlainTextResponse(*res, t)
		t.Log(res)
		t.Errorf(
			"Expected: 204 NO CONTENT, Gotten: %v",
			res.Status,
		)
	}
}

func TestAssignCustomer_NotFound(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := helpers.GetAccessToken(t, config)

	res := assignRolePost(
		t,
		token,
		config.BaseURL,
		0,
		"customer",
	)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNotFound {
		t.Errorf(
			"Expected: 404 NOT FOUND, Gotten: %v",
			res.Status,
		)
	}
}

func TestAssignSupplier_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := helpers.GetAccessToken(t, config)

	// Create a thirdparty that is not yet a supplier.
	id := createThirdpartyForRole(t, token, config.BaseURL, true, nil)

	res := assignRolePost(
		t,
		token,
		config.BaseURL,
		id,
		"supplier",
	)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNoContent {
		t.Errorf(
			"Expected: 204 NO CONTENT, Gotten: %v",
			res.Status,
		)
	}
}

func TestAssignSupplier_NotFound(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := helpers.GetAccessToken(t, config)

	res := assignRolePost(
		t,
		token,
		config.BaseURL,
		0,
		"supplier",
	)
	defer res.Body.Close()

	if res.StatusCode != http.StatusNotFound {
		t.Errorf(
			"Expected: 404 NOT FOUND, Gotten: %v",
			res.Status,
		)
	}
}

func TestAssignCustomer_BadRequest_Repeated(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := helpers.GetAccessToken(t, config)

	// Create a thirdparty that is not yet a customer.
	id := createThirdpartyForRole(t, token, config.BaseURL, true, nil)

	res := assignRolePost(
		t,
		token,
		config.BaseURL,
		id,
		"customer",
	)

	defer res.Body.Close()

	if res.StatusCode != http.StatusBadRequest {
		helpers.ReadPlainTextResponse(*res, t)
		t.Log(res)
		t.Errorf(
			"Expected: 400 BAD REQUEST, Gotten: %v",
			res.Status,
		)
	}
}

func TestAssignSupplier_BadRequest_Repeated(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := helpers.GetAccessToken(t, config)

	// Create a thirdparty that is not yet a customer.
	id := createThirdpartyForRole(t, token, config.BaseURL, false, nil)

	res := assignRolePost(
		t,
		token,
		config.BaseURL,
		id,
		"supplier",
	)

	defer res.Body.Close()

	if res.StatusCode != http.StatusBadRequest {
		helpers.ReadPlainTextResponse(*res, t)
		t.Log(res)
		t.Errorf(
			"Expected: 400 BAD REQUEST, Gotten: %v",
			res.Status,
		)
	}
}
