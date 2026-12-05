
void FUN_1806f5540(longlong param_1,int param_2,int param_3)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  if (*(int **)(param_1 + 0x10) != (int *)0x0) {
    param_2 = param_2 + param_3;
    if (param_2 < **(int **)(param_1 + 0x10)) {
      lVar3 = (longlong)param_2 * 8;
      do {
        lVar1 = (longlong)param_3 * -8 + lVar3;
        param_2 = param_2 + 1;
        lVar2 = lVar3 + 8;
        lVar3 = lVar3 + 8;
        *(undefined8 *)(lVar1 + 8 + *(longlong *)(param_1 + 0x10)) =
             *(undefined8 *)(lVar2 + *(longlong *)(param_1 + 0x10));
      } while (param_2 < **(int **)(param_1 + 0x10));
    }
    *(int *)(param_1 + 8) = *(int *)(param_1 + 8) - param_3;
    **(int **)(param_1 + 0x10) = **(int **)(param_1 + 0x10) - param_3;
  }
  return;
}

