
void FUN_1801961b0(longlong param_1,longlong param_2,longlong param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 local_38;
  
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"AddAllocatedMessage",
                  "Field does not match message type.");
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"AddAllocatedMessage",
                  "Field is singular; the method requires a repeated field.");
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"AddAllocatedMessage",10);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_1801da1e0(*(int *)(param_1 + 0x34) + param_2,param_3,param_4);
    return;
  }
  cVar1 = FUN_180191e60(param_3);
  if (cVar1 == '\0') {
    uVar2 = FUN_180194e30(param_1,param_2,param_3);
  }
  else {
    uVar2 = FUN_180194e30(param_1,param_2,param_3);
    uVar2 = FUN_1801ab400(uVar2);
  }
  FUN_180194840(uVar2,param_4,local_38);
  return;
}

