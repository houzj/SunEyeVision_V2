
void FUN_1806e7c80(longlong param_1,longlong param_2,longlong param_3,longlong param_4)

{
  undefined4 uVar1;
  int *piVar2;
  
  if (*(longlong *)(param_4 + 0x18) != *(longlong *)(param_3 + 0x70)) {
    FUN_1806ebe30(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768e38);
  }
  uVar1 = *(undefined4 *)(param_4 + 0x10);
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_18072ee90(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),
                  *(undefined1 *)(*(longlong *)(param_3 + 0x78) + 0x50),uVar1,param_3,0);
    return;
  }
  piVar2 = (int *)func_0x0001806e6830();
  if (*piVar2 == piVar2[1]) {
    FUN_180578ca0(piVar2,piVar2[1] + 1);
  }
  *(undefined4 *)(*(longlong *)(piVar2 + 2) + 8 + (longlong)*piVar2 * 4) = uVar1;
  *piVar2 = *piVar2 + 1;
  return;
}

