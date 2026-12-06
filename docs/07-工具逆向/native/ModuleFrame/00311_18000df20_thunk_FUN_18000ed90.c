
void thunk_FUN_18000ed90(longlong param_1,longlong param_2)

{
  int iVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  iVar1 = *(int *)(param_2 + 8);
  if (iVar1 != 0) {
    lVar2 = *(longlong *)(param_2 + 0x10);
    uVar3 = FUN_1801a3d40(param_1,iVar1);
    FUN_18000f250(param_1,uVar3,lVar2 + 8,iVar1,**(int **)(param_1 + 0x10) - *(int *)(param_1 + 8));
    *(int *)(param_1 + 8) = *(int *)(param_1 + 8) + iVar1;
    if (**(int **)(param_1 + 0x10) < *(int *)(param_1 + 8)) {
      **(int **)(param_1 + 0x10) = *(int *)(param_1 + 8);
    }
  }
  return;
}

