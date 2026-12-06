
void FUN_1806e7b70(longlong param_1,longlong param_2,longlong param_3,undefined8 param_4)

{
  int *piVar1;
  undefined4 uVar2;
  
  uVar2 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768c70,&UNK_180768940);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768c70,&UNK_1807689c8);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 5) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768c70,5);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_18072ec70(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),
                  *(undefined1 *)(*(longlong *)(param_3 + 0x78) + 0x50),param_4,param_3,uVar2);
    return;
  }
  piVar1 = (int *)func_0x0001806e6830(param_1,param_2,param_3);
  if (*piVar1 == piVar1[1]) {
    FUN_1806bd2f0(piVar1,piVar1[1] + 1);
  }
  *(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + (longlong)*piVar1 * 8) = param_4;
  *piVar1 = *piVar1 + 1;
  return;
}

