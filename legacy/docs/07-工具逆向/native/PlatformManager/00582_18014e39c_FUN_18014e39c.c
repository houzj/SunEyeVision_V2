
undefined8 FUN_18014e39c(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  int *piVar1;
  uint uVar2;
  int iVar3;
  longlong lVar4;
  undefined4 uVar5;
  longlong lVar6;
  
  *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x100;
  lVar4 = *(longlong *)(param_1 + 0x10);
  uVar2 = *(uint *)(param_1 + 0x38);
  *(undefined8 *)(param_1 + 0x48) = param_2;
  iVar3 = *(int *)(param_1 + 100);
  *(undefined8 *)(param_1 + 0x50) = param_3;
  *(int *)(param_1 + 100) = iVar3 + 1;
  if (((iVar3 == 0) && ((uVar2 & 0x40) == 0)) &&
     (*(uint *)(param_1 + 0x38) = uVar2 | 0x40, (uVar2 & 0x20) != 0)) {
    piVar1 = (int *)(lVar4 + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  if ((*(uint *)(param_1 + 0x38) & 0x20000) == 0) {
    if (((*(uint *)(param_1 + 0x38) & 0x100000) != 0) && (*(longlong *)(param_1 + 0xb8) == 0)) {
      lVar6 = CreateEventA(0,0,0,0);
      *(longlong *)(param_1 + 0xb8) = lVar6;
      if (lVar6 == 0) {
        uVar5 = GetLastError();
        FUN_180149034(uVar5,&UNK_1807c48f0);
      }
    }
    FUN_18014de18(lVar4,param_1);
  }
  return 0;
}

