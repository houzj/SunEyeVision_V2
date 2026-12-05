
void FUN_180025e70(undefined8 param_1,longlong param_2,ulonglong param_3)

{
  int iVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  if (param_3 <= *(ulonglong *)(param_2 + 0x10)) {
    *(ulonglong *)(param_2 + 0x10) = *(ulonglong *)(param_2 + 0x10) + 1;
  }
  iVar1 = *(int *)(*(longlong *)(param_2 + 8) + 0x44);
  if ((iVar1 != -1) && (param_3 <= (ulonglong)(longlong)iVar1)) {
    *(int *)(*(longlong *)(param_2 + 8) + 0x44) = iVar1 + 1;
  }
  iVar1 = *(int *)(*(longlong *)(param_2 + 8) + 0x48);
  if ((iVar1 != -1) && (param_3 <= (ulonglong)(longlong)iVar1)) {
    *(int *)(*(longlong *)(param_2 + 8) + 0x48) = iVar1 + 1;
  }
  iVar1 = *(int *)(*(longlong *)(param_2 + 8) + 0x4c);
  if ((iVar1 != -1) && (param_3 <= (ulonglong)(longlong)iVar1)) {
    *(int *)(*(longlong *)(param_2 + 8) + 0x4c) = iVar1 + 1;
  }
  uVar2 = 0;
  uVar3 = *(longlong *)(param_2 + 0x20) - *(longlong *)(param_2 + 0x18) >> 3;
  if (uVar3 != 0) {
    do {
      FUN_180025e70(param_1,*(undefined8 *)(*(longlong *)(param_2 + 0x18) + uVar2 * 8),param_3);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar3);
  }
  return;
}

