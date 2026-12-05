
undefined8 FUN_180199420(longlong param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"HasField","Field does not match message type."
                  ,0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"HasField",
                  "Field is repeated; the method requires a singular field.",uVar3);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar1 = FUN_1801deff0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38));
    return uVar1;
  }
  lVar2 = *(longlong *)(param_3 + 0x58);
  if (lVar2 != 0) {
    lVar2 = lVar2 - *(longlong *)(*(longlong *)(lVar2 + 0x10) + 0x40);
    return CONCAT71((int7)((ulonglong)(lVar2 * 0x2aaaaaaaaaaaaaab) >> 8),
                    *(int *)(*(int *)(param_1 + 0x2c) + param_2 + (longlong)(int)(lVar2 / 0x30) * 4)
                    == *(int *)(param_3 + 0x38));
  }
  uVar1 = FUN_180199130(param_1,param_2,param_3);
  return uVar1;
}

