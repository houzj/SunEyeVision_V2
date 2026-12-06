
undefined8 FUN_18073b7d0(longlong param_1,longlong param_2,uint param_3)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  uint uVar4;
  
  lVar1 = *(longlong *)(param_1 + 0x28);
  if (*(longlong *)(lVar1 + 0x40) == 0) {
    lVar3 = (**(code **)(param_1 + 0x30))
                      (*(undefined8 *)(param_1 + 0x40),
                       1 << ((byte)*(undefined4 *)(lVar1 + 0x30) & 0x1f),1);
    *(longlong *)(lVar1 + 0x40) = lVar3;
    if (lVar3 == 0) {
      return 1;
    }
  }
  if (*(int *)(lVar1 + 0x34) == 0) {
    *(undefined8 *)(lVar1 + 0x38) = 0;
    *(int *)(lVar1 + 0x34) = 1 << ((byte)*(undefined4 *)(lVar1 + 0x30) & 0x1f);
  }
  uVar4 = *(uint *)(lVar1 + 0x34);
  if (param_3 < uVar4) {
    uVar4 = uVar4 - *(int *)(lVar1 + 0x3c);
    if (param_3 < uVar4) {
      uVar4 = param_3;
    }
    func_0x000180746604((ulonglong)*(uint *)(lVar1 + 0x3c) + *(longlong *)(lVar1 + 0x40),
                        param_2 - (ulonglong)param_3,uVar4);
    param_3 = param_3 - uVar4;
    if (param_3 == 0) {
      *(int *)(lVar1 + 0x3c) = *(int *)(lVar1 + 0x3c) + uVar4;
      iVar2 = *(int *)(lVar1 + 0x3c);
      if (*(int *)(lVar1 + 0x3c) == *(int *)(lVar1 + 0x34)) {
        iVar2 = 0;
      }
      *(int *)(lVar1 + 0x3c) = iVar2;
      if (*(uint *)(lVar1 + 0x34) <= *(uint *)(lVar1 + 0x38)) {
        return 0;
      }
      iVar2 = *(uint *)(lVar1 + 0x38) + uVar4;
    }
    else {
      func_0x000180746604(*(undefined8 *)(lVar1 + 0x40),param_2 - (ulonglong)param_3);
      iVar2 = *(int *)(lVar1 + 0x34);
      *(uint *)(lVar1 + 0x3c) = param_3;
    }
  }
  else {
    func_0x000180746604(*(undefined8 *)(lVar1 + 0x40),param_2 - (ulonglong)uVar4,uVar4);
    iVar2 = *(int *)(lVar1 + 0x34);
    *(undefined4 *)(lVar1 + 0x3c) = 0;
  }
  *(int *)(lVar1 + 0x38) = iVar2;
  return 0;
}

