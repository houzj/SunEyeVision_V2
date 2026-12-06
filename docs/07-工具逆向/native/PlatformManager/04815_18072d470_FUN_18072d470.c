
ulonglong FUN_18072d470(longlong *param_1)

{
  int iVar1;
  ulonglong uVar2;
  
  uVar2 = 0;
  iVar1 = 0;
  if (*(char *)((longlong)param_1 + 9) == '\0') {
    if (*(int *)(&UNK_180762cf0 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 9) {
      iVar1 = func_0x0001806ef6c0(*param_1);
      uVar2 = (ulonglong)(iVar1 + 0x20);
    }
    else if (*(int *)(&UNK_180762cf0 + (ulonglong)*(byte *)(param_1 + 1) * 4) == 10) {
      if ((*(byte *)((longlong)param_1 + 10) & 0xf0) == 0) {
        uVar2 = (**(code **)(*(longlong *)*param_1 + 0x98))();
        return uVar2;
      }
      uVar2 = (**(code **)(*(longlong *)*param_1 + 0x50))();
      return uVar2;
    }
  }
  else {
    switch(*(undefined4 *)(&UNK_180762cf0 + (ulonglong)*(byte *)(param_1 + 1) * 4)) {
    case 1:
    case 3:
    case 6:
    case 8:
      if (*(longlong *)(*param_1 + 8) != 0) {
        iVar1 = *(int *)(*param_1 + 4) * 4 + 8;
      }
      return (ulonglong)(iVar1 + 0x10);
    case 2:
    case 4:
    case 5:
      if (*(longlong *)(*param_1 + 8) != 0) {
        iVar1 = *(int *)(*param_1 + 4) * 8 + 8;
      }
      return (ulonglong)(iVar1 + 0x10);
    case 7:
      if (*(longlong *)(*param_1 + 8) != 0) {
        iVar1 = *(int *)(*param_1 + 4) + 8;
      }
      return (ulonglong)(iVar1 + 0x10);
    case 9:
      iVar1 = FUN_1806e6da0(*param_1);
      return (ulonglong)(iVar1 + 0x18);
    case 10:
      iVar1 = FUN_1806f90e0(*param_1);
      return (ulonglong)(iVar1 + 0x18);
    }
  }
  return uVar2;
}

