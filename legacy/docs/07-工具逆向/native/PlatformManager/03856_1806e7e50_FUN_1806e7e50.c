
void FUN_1806e7e50(longlong param_1,longlong param_2,longlong param_3,undefined4 param_4)

{
  int *piVar1;
  
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_18072ee90(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),
                  *(undefined1 *)(*(longlong *)(param_3 + 0x78) + 0x50),param_4,param_3,0);
    return;
  }
  piVar1 = (int *)func_0x0001806e6830();
  if (*piVar1 == piVar1[1]) {
    FUN_180578ca0(piVar1,piVar1[1] + 1);
  }
  *(undefined4 *)(*(longlong *)(piVar1 + 2) + 8 + (longlong)*piVar1 * 4) = param_4;
  *piVar1 = *piVar1 + 1;
  return;
}

