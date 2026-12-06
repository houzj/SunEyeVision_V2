
void FUN_180196dc0(longlong param_1,longlong param_2,longlong param_3,undefined8 param_4)

{
  int *piVar1;
  undefined4 uVar2;
  
  uVar2 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"AddUInt64",
                  "Field does not match message type.");
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"AddUInt64",
                  "Field is singular; the method requires a repeated field.");
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 4) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"AddUInt64",4);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_1801dd220(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                  *(undefined1 *)(param_3 + 0x3c),
                  *(undefined1 *)(*(longlong *)(param_3 + 0x78) + 0x50),param_4,param_3,uVar2);
    return;
  }
  piVar1 = (int *)FUN_180194e30(param_1,param_2,param_3);
  if (*piVar1 == piVar1[1]) {
    FUN_18016b890(piVar1,piVar1[1] + 1);
  }
  *(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + (longlong)*piVar1 * 8) = param_4;
  *piVar1 = *piVar1 + 1;
  return;
}

