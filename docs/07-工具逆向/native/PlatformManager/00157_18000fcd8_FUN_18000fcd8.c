
undefined8 FUN_18000fcd8(int *param_1,uint param_2)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  undefined4 *puVar5;
  undefined4 *puVar6;
  
  if (0 < (int)param_2) {
    if ((param_1[1] < (int)(*param_1 + param_2)) && (uVar3 = FUN_18000f0e4(), (int)uVar3 != 0)) {
      return uVar3;
    }
    *param_1 = *param_1 + param_2;
    iVar1 = *param_1;
    puVar5 = (undefined4 *)(*(longlong *)(param_1 + 4) + -4 + (longlong)iVar1 * 4);
    puVar6 = (undefined4 *)
             (*(longlong *)(param_1 + 4) + -4 + ((longlong)iVar1 - (longlong)(int)param_2) * 4);
    if ((int)param_2 <= iVar1 + -1) {
      uVar4 = (ulonglong)(((iVar1 + -1) - param_2) + 1);
      do {
        uVar2 = *puVar6;
        puVar6 = puVar6 + -1;
        *puVar5 = uVar2;
        puVar5 = puVar5 + -1;
        uVar4 = uVar4 - 1;
      } while (uVar4 != 0);
    }
    if (0 < (int)param_2) {
      func_0x000180746610(*(undefined8 *)(param_1 + 4),0,(ulonglong)param_2 << 2);
    }
  }
  return 0;
}

