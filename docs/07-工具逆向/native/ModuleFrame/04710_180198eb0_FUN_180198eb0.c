
undefined8 FUN_180198eb0(longlong param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"GetStringReference",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"GetStringReference",
                  "Field is repeated; the method requires a singular field.",uVar3);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 9) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"GetStringReference",9);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar1 = FUN_1801de330(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                          *(undefined8 *)(param_3 + 0x88));
    return uVar1;
  }
  puVar2 = (undefined8 *)FUN_180194b60(param_1,param_2,param_3);
  return *puVar2;
}

