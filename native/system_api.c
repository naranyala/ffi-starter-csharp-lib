#include "system_api.h"
#include <unistd.h>
#include <sys/statvfs.h>
#include <limits.h>
#include <string.h>

EXPORT int get_current_user_id() {
    return getuid();
}

EXPORT int get_cpu_count() {
    return sysconf(_SC_NPROCESSORS_ONLN);
}

EXPORT long get_disk_free_space(const char* path) {
    struct statvfs stat;
    if (statvfs(path, &stat) == 0) {
        return (long)stat.f_bsize * stat.f_bavail;
    }
    return -1;
}

EXPORT void get_hostname(char* buffer, int max_len) {
    if (gethostname(buffer, max_len) != 0) {
        strncpy(buffer, "unknown", max_len);
    }
}
