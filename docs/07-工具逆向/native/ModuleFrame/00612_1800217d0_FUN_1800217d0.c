
undefined8 FUN_1800217d0(longlong param_1,ulonglong param_2,ulonglong param_3)

{
  ulonglong uVar1;
  char cVar2;
  
  if ((((*(byte *)(param_1 + 0x18) & 2) != 0) && (param_2 < *(ulonglong *)(param_1 + 0x140))) &&
     (param_3 < *(ulonglong *)(param_1 + 0x140))) {
    if (param_2 < param_3) {
      do {
        uVar1 = param_2 + 1;
        cVar2 = FUN_1800216d0(param_1,param_2,uVar1);
        if (cVar2 == '\0') {
          return 0;
        }
        param_2 = uVar1;
      } while (uVar1 != param_3);
    }
    else if (param_2 != param_3) {
      do {
        uVar1 = param_2 - 1;
        cVar2 = FUN_1800216d0(param_1,param_2,uVar1);
        if (cVar2 == '\0') {
          return 0;
        }
        param_2 = uVar1;
      } while (uVar1 != param_3);
      return 1;
    }
    return 1;
  }
  return 0;
}

