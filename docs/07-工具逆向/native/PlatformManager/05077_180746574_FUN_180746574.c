
undefined4 FUN_180746574(longlong param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  uint uVar1;
  longlong lVar2;
  undefined4 uVar3;
  uint uVar4;
  
  lVar2 = *(longlong *)(param_4 + 0x38);
  FUN_180746510(param_2,param_4,lVar2 + 4);
  uVar1 = *(uint *)(lVar2 + 4);
  uVar3 = 1;
  uVar4 = uVar1 & 2;
  if ((*(uint *)(param_1 + 4) & 0x66) == 0) {
    uVar4 = uVar1 & 1;
  }
  if (uVar4 != 0) {
    uVar3 = func_0x0001807464e8(param_1,param_2,param_3,param_4);
  }
  return uVar3;
}

