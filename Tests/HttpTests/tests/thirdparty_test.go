package httptests

import (
	"encoding/json"
	"testing"
	"yucahead/HttpTests/helpers"
)

type ThirdpartyDto struct {
	Id   int
	Name string
	RUC  string
}

func TestCreate_Ok(t *testing.T) {
	config := helpers.LoadConfig(t)
	token := helpers.GetAccessToken(t, config)

	request := helpers.ThirdpartyRequest{Name: "Bane the NOT-Banner", IsSupplier: true}

	res := helpers.CreateThirdpartyPost(t, token, config.BaseURL, request)
	defer res.Body.Close()

	var tpRes ThirdpartyDto

	if err := json.NewDecoder(res.Body).Decode(&tpRes); err != nil {
		t.Log(res)
		t.Fatalf("Invalid response JSON: %v", err)
	}

	if res.StatusCode != 200 {
		t.Log(res)
		t.Errorf("Response expected: 200 OK, Gotten: %s", res.Status)
	}
}
