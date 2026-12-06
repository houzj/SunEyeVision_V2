
undefined8 FUN_180150794(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  uint uVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 uVar5;
  
  uVar1 = *(uint *)(param_1 + 0x38);
  lVar3 = *(longlong *)(param_1 + 0x10);
  if ((uVar1 >> 0x18 & 1) == 0) {
    FUN_180148670(lVar3,0x12);
    uVar5 = 0xffffffff;
  }
  else {
    *(uint *)(param_1 + 0x38) = uVar1 | 0x100;
    iVar2 = *(int *)(param_1 + 100);
    *(int *)(param_1 + 100) = iVar2 + 1;
    if (((iVar2 == 0) && ((uVar1 & 0x40) == 0)) &&
       (*(uint *)(param_1 + 0x38) = uVar1 | 0x140, (uVar1 & 0x20) != 0)) {
      *(int *)(lVar3 + 0x10) = *(int *)(lVar3 + 0x10) + 1;
    }
    *(undefined8 *)(param_1 + 0x50) = param_3;
    *(undefined8 *)(param_1 + 0x48) = param_2;
    if ((*(uint *)(param_1 + 0x38) & 0x20000) == 0) {
      if (*(char *)(param_1 + 0x109) == '\0') {
        func_0x00018014ffa0(lVar3);
      }
      else {
        *(undefined8 *)(param_1 + 0x88) = 0;
        lVar4 = *(longlong *)(param_1 + 0x10);
        lVar3 = param_1 + 0x68;
        *(undefined8 *)(param_1 + 0xb0) = 0;
        if (*(longlong *)(lVar4 + 0x50) == 0) {
          *(longlong *)(param_1 + 0xb0) = lVar3;
        }
        else {
          *(undefined8 *)(param_1 + 0xb0) = *(undefined8 *)(*(longlong *)(lVar4 + 0x50) + 0x48);
          *(longlong *)(*(longlong *)(lVar4 + 0x50) + 0x48) = lVar3;
        }
        *(longlong *)(lVar4 + 0x50) = lVar3;
      }
    }
    uVar5 = 0;
  }
  return uVar5;
}

