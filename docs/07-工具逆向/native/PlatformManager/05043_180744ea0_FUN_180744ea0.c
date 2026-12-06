
void FUN_180744ea0(undefined8 *param_1)

{
  int *piVar1;
  int iVar2;
  
  piVar1 = (int *)*param_1;
  iVar2 = FUN_180742200(piVar1 + 2);
  if (iVar2 == 0) {
    iVar2 = WaitForSingleObject(*(undefined8 *)(piVar1 + 4),0);
    if (iVar2 == 0) {
      *(undefined4 *)param_1[1] = 0;
    }
    else {
      *piVar1 = *piVar1 + 1;
    }
    FUN_1807427e0(piVar1 + 2);
  }
  return;
}

