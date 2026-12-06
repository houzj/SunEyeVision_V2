
void FUN_1805fe1a0(longlong param_1)

{
  DeleteCriticalSection(param_1 + 0x7f978);
  if (*(longlong *)(param_1 + 0x7f938) != 0) {
    WaitForSingleObject(*(longlong *)(param_1 + 0x7f938),0xffffffff);
    CloseHandle(*(undefined8 *)(param_1 + 0x7f938));
    *(undefined8 *)(param_1 + 0x7f938) = 0;
  }
  DeleteCriticalSection(param_1 + 0x7d0c8);
  DeleteCriticalSection(param_1 + 0x58);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 0x30));
  }
  *(undefined8 *)(param_1 + 0x48) = 0xf;
  *(undefined8 *)(param_1 + 0x40) = 0;
  *(undefined1 *)(param_1 + 0x30) = 0;
  if (7 < *(ulonglong *)(param_1 + 0x20)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 8));
  }
  *(undefined8 *)(param_1 + 0x20) = 7;
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined2 *)(param_1 + 8) = 0;
  return;
}

