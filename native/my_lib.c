#include "my_lib.h"
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>
#include <sys/sysinfo.h>

int add(int a, int b) {
    return a + b;
}

void hello() {
    printf("Hello from C library!\n");
}

void print_message(const char* msg) {
    if (msg == NULL) {
        printf("C received NULL message\n");
        return;
    }
    printf("C received: %s\n", msg);
}

void move_point(Point* p, int dx, int dy) {
    if (p == NULL) return;
    p->x += dx;
    p->y += dy;
}

Data* create_data(int id, float value) {
    Data* d = (Data*)malloc(sizeof(Data));
    if (d) {
        d->id = id;
        d->value = value;
    }
    return d;
}

void destroy_data(Data* d) {
    free(d);
}

int get_process_id() {
    return (int)getpid();
}

long get_system_uptime() {
    struct sysinfo info;
    if (sysinfo(&info) == 0) {
        return info.uptime;
    }
    return -1;
}

long get_total_ram() {
    struct sysinfo info;
    if (sysinfo(&info) == 0) {
        return (long)info.totalram * info.mem_unit;
    }
    return -1;
}

long get_free_ram() {
    struct sysinfo info;
    if (sysinfo(&info) == 0) {
        return (long)info.freeram * info.mem_unit;
    }
    return -1;
}
