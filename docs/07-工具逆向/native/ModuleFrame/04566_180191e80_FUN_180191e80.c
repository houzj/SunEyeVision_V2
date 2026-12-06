
ulonglong FUN_180191e80(longlong param_1)

{
  char cVar1;
  longlong lVar2;
  uint uVar3;
  ulonglong in_RAX;
  
  if ((*(int *)(param_1 + 0x40) != 3) ||
     (uVar3 = *(int *)(param_1 + 0x3c) - 9, in_RAX = (ulonglong)uVar3, uVar3 < 4)) {
    return in_RAX & 0xffffffffffffff00;
  }
  if (*(int *)(*(longlong *)(param_1 + 0x30) + 0x7c) == 2) {
    if (*(longlong *)(param_1 + 0x78) == 0) {
      return 0;
    }
    cVar1 = *(char *)(*(longlong *)(param_1 + 0x78) + 0x50);
  }
  else {
    lVar2 = *(longlong *)(param_1 + 0x78);
    if (lVar2 == 0) {
      return 1;
    }
    if ((*(uint *)(lVar2 + 0x28) >> 1 & 1) == 0) {
      return 1;
    }
    cVar1 = *(char *)(lVar2 + 0x50);
  }
  if (cVar1 == '\0') {
    return 0;
  }
  return 1;
}

