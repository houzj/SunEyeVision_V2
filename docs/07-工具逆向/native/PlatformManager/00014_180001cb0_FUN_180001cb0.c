
void FUN_180001cb0(double param_1)

{
  longlong lVar1;
  
  lVar1 = FUN_180001128();
  if (lVar1 != 0) {
    *(double *)(lVar1 + 0x30) = param_1;
    *(undefined4 *)(lVar1 + 0x18) = 3;
    *(int *)(lVar1 + 0x28) = (int)param_1;
  }
  return;
}

