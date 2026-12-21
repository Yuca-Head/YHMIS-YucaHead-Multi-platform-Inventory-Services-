package helpers

import (
	"errors"
	"os"
	"testing"

	"github.com/joho/godotenv"
)

type Config struct {
	BaseURL                 string
	TestEmail               string
	TestPassword            string
	TestEmailDeactivated    string
	TestPasswordDeactivated string
}

func LoadConfig(t *testing.T) Config {

	if t != nil {
		t.Helper()
	} else {
		t = &testing.T{}
	}

	err := godotenv.Load()

	if err != nil && !errors.Is(err, os.ErrNotExist) {
		t.Fatalf("Could not load .env: %v", err)
	}

	config := Config{
		BaseURL:                 os.Getenv("YHMIS_BASE_URL"),
		TestEmail:               os.Getenv("YHMIS_TEST_EMAIL"),
		TestPassword:            os.Getenv("YHMIS_TEST_PASSWORD"),
		TestEmailDeactivated:    os.Getenv("YHMIS_TEST_EMAIL_DEACTIVATED"),
		TestPasswordDeactivated: os.Getenv("YHMIS_TEST_PASSWORD_DEACTIVATED"),
	}

	if config.BaseURL == "" {
		t.Fatal("YHMIS_BASE_URL is required")
	}

	return config
}
