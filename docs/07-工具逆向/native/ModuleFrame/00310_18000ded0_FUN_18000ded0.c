
void FUN_18000ded0(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  
  lVar4 = 0;
  iVar1 = *(int *)(param_1 + 8);
  if (0 < iVar1) {
    lVar2 = *(longlong *)(param_1 + 0x10);
    do {
      puVar3 = *(undefined8 **)(lVar2 + 8 + lVar4 * 8);
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      lVar4 = lVar4 + 1;
      *(undefined1 *)puVar3 = 0;
    } while (lVar4 < iVar1);
    *(undefined4 *)(param_1 + 8) = 0;
  }
  return;
}

