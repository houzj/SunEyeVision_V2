
int FUN_18015e540(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  int local_res20 [2];
  
  local_res20[0] = 0;
  iVar1 = FUN_180160130(param_1,param_2,local_res20);
  lVar8 = (longlong)local_res20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180160130(param_1,param_2,local_res20);
  }
  lVar2 = (longlong)local_res20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180160130(param_1,param_2,local_res20);
  }
  lVar3 = (longlong)local_res20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180160130(param_1,param_2,local_res20);
  }
  lVar4 = (longlong)local_res20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180160130(param_1,param_2,local_res20);
  }
  lVar5 = (longlong)local_res20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180160130(param_1,param_2,local_res20);
  }
  lVar6 = (longlong)local_res20[0];
  if (iVar1 == 0) {
    iVar1 = FUN_180160130(param_1,param_2,local_res20);
  }
  lVar7 = (longlong)local_res20[0];
  if ((iVar1 == 0) && (iVar1 = FUN_180160130(param_1,param_2,local_res20), iVar1 == 0)) {
    *param_3 = ((longlong)local_res20[0] << 0x38) +
               lVar8 + lVar2 * 0x100 + lVar3 * 0x10000 + lVar4 * 0x1000000 + (lVar5 << 0x20) +
               (lVar6 << 0x28) + (lVar7 << 0x30);
    return 0;
  }
  *param_3 = 0;
  return iVar1;
}

