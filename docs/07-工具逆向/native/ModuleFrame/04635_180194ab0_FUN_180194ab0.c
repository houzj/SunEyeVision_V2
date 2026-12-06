
void FUN_180194ab0(longlong *param_1)

{
  int iVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong lVar4;
  
  piVar2 = (int *)param_1[2];
  lVar4 = 0;
  if ((piVar2 != (int *)0x0) && (*param_1 == 0)) {
    iVar1 = *piVar2;
    if (0 < (longlong)iVar1) {
      do {
        puVar3 = *(undefined8 **)(piVar2 + lVar4 * 2 + 2);
        if (puVar3 != (undefined8 *)0x0) {
          if (0xf < (ulonglong)puVar3[3]) {
            operator_delete((void *)*puVar3);
          }
          puVar3[3] = 0xf;
          puVar3[2] = 0;
          *(undefined1 *)puVar3 = 0;
          operator_delete(puVar3);
        }
        lVar4 = lVar4 + 1;
      } while (lVar4 < iVar1);
    }
    operator_delete__((void *)param_1[2]);
    param_1[2] = 0;
    return;
  }
  param_1[2] = 0;
  return;
}

