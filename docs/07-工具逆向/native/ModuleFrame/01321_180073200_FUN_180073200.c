
ulonglong FUN_180073200(uint *param_1,uint *param_2)

{
  int iVar1;
  ulonglong in_RAX;
  undefined4 extraout_var;
  uint uVar2;
  uint uVar3;
  ushort uVar4;
  ushort uVar5;
  
  uVar5 = *(ushort *)((longlong)param_1 + 0xe) & 0x1000;
  if (uVar5 == 0) {
    uVar3 = *param_1;
  }
  else {
    in_RAX = (ulonglong)(uint)(int)*(char *)((longlong)param_1 + 0xd);
    uVar3 = 0xd - (int)*(char *)((longlong)param_1 + 0xd);
  }
  uVar4 = *(ushort *)((longlong)param_2 + 0xe) & 0x1000;
  if (uVar4 == 0) {
    uVar2 = *param_2;
  }
  else {
    in_RAX = (ulonglong)(uint)(int)*(char *)((longlong)param_2 + 0xd);
    uVar2 = 0xd - (int)*(char *)((longlong)param_2 + 0xd);
  }
  if (uVar3 != uVar2) {
    return in_RAX & 0xffffffffffffff00;
  }
  if (uVar5 == 0) {
    param_1 = (uint *)(*(ulonglong *)(param_1 + 2) & 0xffffffffffff);
  }
  if (uVar4 == 0) {
    param_2 = (uint *)(*(ulonglong *)(param_2 + 2) & 0xffffffffffff);
  }
  if (param_1 == param_2) {
    return 0xffffffffff01;
  }
  iVar1 = memcmp(param_1,param_2,(ulonglong)uVar3);
  return CONCAT71((int7)(CONCAT44(extraout_var,iVar1) >> 8),iVar1 == 0);
}

