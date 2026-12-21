package thirdparty_tests

import (
	"fmt"
	"net/http"
	"os"
	"testing"
	"yucahead/HttpTests/helpers"
)

var (
	client *http.Client
	token  string
)

func TestMain(m *testing.M) {
	client = &http.Client{}

	var err error

	token, err = helpers.GetAccessToken()

	if err != nil {
		fmt.Println("Error authenticating:", err)
		os.Exit(1)
	}

	os.Exit(m.Run())
}
