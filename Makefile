CC = gcc
CFLAGS = -fPIC -shared
TARGET = bin/Debug/net10.0/libmy_lib.so
TEST_TARGET = tests/bin/Debug/net10.0/libmy_lib.so
SRC = native/my_lib.c native/system_api.c

all: $(TARGET) $(TEST_TARGET)

$(TARGET): $(SRC)
	mkdir -p bin/Debug/net10.0
	$(CC) $(CFLAGS) -o $(TARGET) $(SRC)

$(TEST_TARGET): $(TARGET)
	mkdir -p tests/bin/Debug/net10.0
	cp $(TARGET) $(TEST_TARGET)

clean:
	rm -f $(TARGET) $(TEST_TARGET)
