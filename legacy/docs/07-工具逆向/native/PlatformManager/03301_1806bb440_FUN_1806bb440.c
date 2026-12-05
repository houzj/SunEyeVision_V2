
void FUN_1806bb440(undefined8 param_1,undefined8 param_2)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  
  lVar3 = FUN_1806fcda0(param_2);
  iVar1 = *(int *)(lVar3 + 8);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(lVar3 + 0x10);
    lVar4 = 0;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar4 * 8) + 0x30))();
      lVar4 = lVar4 + 1;
    } while (lVar4 < iVar1);
    *(undefined4 *)(lVar3 + 8) = 0;
  }
  return;
}

