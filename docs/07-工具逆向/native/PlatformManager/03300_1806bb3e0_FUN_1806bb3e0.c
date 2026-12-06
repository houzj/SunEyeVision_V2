
void FUN_1806bb3e0(undefined8 param_1,longlong param_2)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  
  iVar1 = *(int *)(param_2 + 8);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_2 + 0x10);
    lVar3 = 0;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar3 * 8) + 0x30))();
      lVar3 = lVar3 + 1;
    } while (lVar3 < iVar1);
    *(undefined4 *)(param_2 + 8) = 0;
  }
  return;
}

