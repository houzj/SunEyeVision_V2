
longlong FUN_180198080(longlong param_1,longlong param_2,longlong param_3,longlong param_4)

{
  longlong lVar1;
  longlong *plVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"GetMessage",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"GetMessage",
                  "Field is repeated; the method requires a singular field.",uVar3);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"GetMessage",10);
  }
  if (param_4 == 0) {
    param_4 = *(longlong *)(param_1 + 0x50);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    lVar1 = FUN_1801da660(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),
                          *(undefined8 *)(param_3 + 0x68),param_4);
    return lVar1;
  }
  plVar2 = (longlong *)FUN_180194b60(param_1,param_2,param_3);
  lVar1 = *plVar2;
  if (lVar1 == 0) {
    plVar2 = (longlong *)FUN_1801949f0(param_1,param_3);
    lVar1 = *plVar2;
  }
  return lVar1;
}

