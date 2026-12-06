
void FUN_1801e7a90(undefined8 *param_1)

{
  int *piVar1;
  int iVar2;
  DWORD DVar3;
  
  piVar1 = (int *)*param_1;
  iVar2 = FUN_1801e4bd0(piVar1 + 2);
  if (iVar2 == 0) {
    DVar3 = WaitForSingleObject(*(HANDLE *)(piVar1 + 4),0);
    if (DVar3 == 0) {
      *(undefined4 *)param_1[1] = 0;
    }
    else {
      *piVar1 = *piVar1 + 1;
    }
    FUN_1801e51b0(piVar1 + 2);
  }
  return;
}

