
undefined1 FUN_1800216d0(longlong param_1,ulonglong param_2,ulonglong param_3)

{
  char cVar1;
  undefined1 uVar2;
  void *pvVar3;
  void *pvVar4;
  
  if ((((*(byte *)(param_1 + 0x18) & 2) != 0) && (param_2 < *(ulonglong *)(param_1 + 0x140))) &&
     (param_3 < *(ulonglong *)(param_1 + 0x140))) {
    if (param_2 != param_3) {
      pvVar3 = operator_new(*(__uint64 *)(param_1 + 0x138));
      cVar1 = FUN_1800214a0(param_1,param_2,pvVar3);
      uVar2 = 0;
      if (cVar1 != '\0') {
        pvVar4 = operator_new(*(__uint64 *)(param_1 + 0x138));
        cVar1 = FUN_1800214a0(param_1,param_3,pvVar4);
        if (((cVar1 == '\0') || (cVar1 = FUN_180021560(param_1,param_2,pvVar4), cVar1 == '\0')) ||
           (cVar1 = FUN_180021560(param_1,param_3,pvVar3), cVar1 == '\0')) {
          uVar2 = 0;
        }
        else {
          operator_delete__(pvVar3);
          operator_delete__(pvVar4);
          uVar2 = 1;
        }
      }
      return uVar2;
    }
    return 1;
  }
  return 0;
}

