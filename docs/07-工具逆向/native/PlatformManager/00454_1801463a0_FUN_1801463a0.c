
void FUN_1801463a0(longlong param_1)

{
  int *piVar1;
  
  piVar1 = *(int **)(param_1 + 8);
  piVar1[0xb0] = 0;
  if ((*piVar1 == 1) || (*piVar1 == 4)) {
    *(int **)(*(longlong *)(piVar1 + 0x98) + 8) = piVar1;
    FUN_180149de4(*(undefined8 *)(piVar1 + 0x98),FUN_180147e80);
  }
  else if (*piVar1 == 3) {
    func_0x00018074608e(piVar1);
  }
  return;
}

