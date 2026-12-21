package thirdparty_tests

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
		"%s/api/thirdparty/%d/%s/assign",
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

// Assign a supplier the customer role.
func TestAssignCustomer_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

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

// When tries to apply a role into a non-existing thirdparty role.
func TestAssignCustomer_NotFound(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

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

// Assign a customer the supplier role.
func TestAssignSupplier_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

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

// When tries to apply a role to a non-existing thirdparty role.
func TestAssignSupplier_NotFound(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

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

// When tries to assign a customer same role.
func TestAssignCustomer_Conflict_Repeated(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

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

	if res.StatusCode != http.StatusConflict {
		helpers.ReadPlainTextResponse(*res, t)
		t.Log(res)
		t.Errorf(
			"Expected: 407 CONFLICT, Gotten: %v",
			res.Status,
		)
	}
}

// When tries to assign a supplier same role.
func TestAssignSupplier_Conflict_Repeated(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := token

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

	if res.StatusCode != http.StatusConflict {
		helpers.ReadPlainTextResponse(*res, t)
		t.Log(res)
		t.Errorf(
			"Expected: 407 CONFLICT, Gotten: %v",
			res.Status,
		)
	}
}
