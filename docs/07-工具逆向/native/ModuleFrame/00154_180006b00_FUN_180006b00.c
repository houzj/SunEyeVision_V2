
void FUN_180006b00(longlong *param_1)

{
  int iVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong lVar4;
  
  piVar2 = (int *)param_1[2];
  if ((piVar2 != (int *)0x0) && (*param_1 == 0)) {
    iVar1 = *piVar2;
    lVar4 = 0;
    if (0 < (longlong)iVar1) {
      do {
        puVar3 = *(undefined8 **)(piVar2 + lVar4 * 2 + 2);
        if (puVar3 != (undefined8 *)0x0) {
          (**(code **)*puVar3)(puVar3,1);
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

