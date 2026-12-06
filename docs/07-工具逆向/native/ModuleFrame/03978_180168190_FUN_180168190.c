
void FUN_180168190(longlong *param_1,undefined8 param_2)

{
  int iVar1;
  int *piVar2;
  
  if (*param_1 == 0) {
    piVar2 = (int *)param_1[2];
    if (piVar2 != (int *)0x0) {
      iVar1 = *piVar2;
      if (iVar1 < *(int *)((longlong)param_1 + 0xc)) {
        if ((int)param_1[1] < iVar1) {
          *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2) =
               *(undefined8 *)(piVar2 + (longlong)(int)param_1[1] * 2 + 2);
        }
        *(undefined8 *)(piVar2 + (longlong)(int)param_1[1] * 2 + 2) = param_2;
        *(int *)(param_1 + 1) = (int)param_1[1] + 1;
        *(int *)param_1[2] = *(int *)param_1[2] + 1;
        return;
      }
    }
  }
  else {
    FUN_180168560();
  }
  FUN_180168710(param_1,param_2);
  return;
}

