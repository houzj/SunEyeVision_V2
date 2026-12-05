
void FUN_180028020(longlong param_1)

{
  longlong lVar1;
  longlong lVar2;
  
  if (*(char *)(param_1 + 0x70) != '\0') {
    if (*(longlong *)(param_1 + 0x60) != 0) {
      lVar1 = -1;
      do {
        lVar1 = lVar1 + 1;
      } while (*(short *)(*(longlong *)(param_1 + 0x60) + lVar1 * 2) != 0);
      *(longlong *)(param_1 + 0x28) = lVar1 * 2 + 0x10;
      return;
    }
    *(undefined8 *)(param_1 + 0x28) = 0x10;
    return;
  }
  if (*(longlong *)(param_1 + 0x68) != 0) {
    lVar1 = -1;
    do {
      lVar2 = lVar1;
      lVar1 = lVar2 + 1;
    } while (*(char *)(*(longlong *)(param_1 + 0x68) + lVar1) != '\0');
    *(longlong *)(param_1 + 0x28) = lVar2 + 0x11;
    return;
  }
  *(undefined8 *)(param_1 + 0x28) = 0x10;
  return;
}

