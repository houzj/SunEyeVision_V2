
void FUN_180594360(longlong param_1)

{
  if (*(longlong *)(param_1 + 0x90) != 0) {
    UnmapViewOfFile();
    *(undefined8 *)(param_1 + 0x90) = 0;
  }
  if (*(longlong *)(param_1 + 0x88) != 0) {
    CloseHandle();
    *(undefined8 *)(param_1 + 0x88) = 0;
  }
  if (*(longlong *)(param_1 + 0xc0) != 0) {
    UnmapViewOfFile();
    *(undefined8 *)(param_1 + 0xc0) = 0;
  }
  if (*(longlong *)(param_1 + 0xb8) != 0) {
    CloseHandle();
    *(undefined8 *)(param_1 + 0xb8) = 0;
  }
  return;
}

