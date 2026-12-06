
undefined8 FUN_180199ee0(longlong param_1,longlong param_2,longlong param_3,int param_4)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined4 uVar4;
  
  uVar4 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"MutableRepeatedMessage",
                  "Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"MutableRepeatedMessage",
                  "Field is singular; the method requires a repeated field.",uVar4);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"MutableRepeatedMessage",10);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar2 = FUN_1801dfa70(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4
                         );
    return uVar2;
  }
  cVar1 = FUN_180191e60(param_3);
  if (cVar1 == '\0') {
    lVar3 = FUN_180194e30(param_1,param_2,param_3);
  }
  else {
    uVar2 = FUN_180194e30(param_1,param_2,param_3);
    lVar3 = FUN_1801ab400(uVar2);
  }
  return *(undefined8 *)(*(longlong *)(lVar3 + 0x10) + 8 + (longlong)param_4 * 8);
}

