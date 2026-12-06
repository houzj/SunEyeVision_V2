
bool FUN_1805fbd10(int *param_1,int *param_2)

{
  int iVar1;
  int iVar2;
  ushort uVar3;
  ushort uVar4;
  
  uVar4 = *(ushort *)((longlong)param_1 + 0xe) & 0x1000;
  if (uVar4 == 0) {
    iVar2 = *param_1;
  }
  else {
    iVar2 = 0xd - *(char *)((longlong)param_1 + 0xd);
  }
  uVar3 = *(ushort *)((longlong)param_2 + 0xe) & 0x1000;
  if (uVar3 == 0) {
    iVar1 = *param_2;
  }
  else {
    iVar1 = 0xd - *(char *)((longlong)param_2 + 0xd);
  }
  if (iVar2 != iVar1) {
    return false;
  }
  if (uVar4 == 0) {
    param_1 = (int *)(*(ulonglong *)(param_1 + 2) & 0xffffffffffff);
  }
  if (uVar3 == 0) {
    param_2 = (int *)(*(ulonglong *)(param_2 + 2) & 0xffffffffffff);
  }
  if (param_1 == param_2) {
    return true;
  }
  iVar2 = func_0x00018074660a(param_1,param_2,iVar2);
  return iVar2 == 0;
}

