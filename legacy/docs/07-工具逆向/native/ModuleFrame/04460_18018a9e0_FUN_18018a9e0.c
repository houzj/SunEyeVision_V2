
void FUN_18018a9e0(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  longlong lVar3;
  char *pcVar4;
  longlong lVar5;
  undefined8 uVar6;
  
  if ((*(char *)(*(longlong *)(param_2 + 0x78) + 0x51) != '\0') && (*(int *)(param_2 + 0x3c) != 0xb)
     ) {
    FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,2,
                  "[lazy = true] can only be specified for submessage fields.");
  }
  if ((*(char *)(*(longlong *)(param_2 + 0x78) + 0x50) != '\0') &&
     ((*(int *)(param_2 + 0x40) != 3 || (*(int *)(param_2 + 0x3c) - 9U < 4)))) {
    FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,2,
                  "[packed = true] can only be specified for repeated primitive fields.");
  }
  if (*(longlong *)(param_2 + 0x50) != 0) {
    lVar1 = *(longlong *)(*(longlong *)(param_2 + 0x50) + 0x20);
    lVar3 = FUN_1801c6f30();
    if ((lVar1 != lVar3) &&
       (*(char *)(*(longlong *)(*(longlong *)(param_2 + 0x50) + 0x20) + 0x48) != '\0')) {
      if (*(char *)(param_2 + 0x44) == '\0') {
        pcVar4 = "MessageSets cannot have fields, only extensions.";
        uVar6 = 0;
      }
      else {
        if ((*(int *)(param_2 + 0x40) == 1) && (*(int *)(param_2 + 0x3c) == 0xb))
        goto LAB_18018aace;
        pcVar4 = "Extensions of MessageSets must be optional messages.";
        uVar6 = 2;
      }
      FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,uVar6,pcVar4);
    }
  }
LAB_18018aace:
  lVar1 = *(longlong *)(param_2 + 0x30);
  if (lVar1 != 0) {
    lVar3 = *(longlong *)(lVar1 + 0x90);
    lVar5 = FUN_1801c6f00();
    if (((lVar3 != lVar5) && (*(int *)(*(longlong *)(lVar1 + 0x90) + 0x44) == 3)) &&
       (*(longlong *)(param_2 + 0x50) != 0)) {
      lVar1 = *(longlong *)(*(longlong *)(param_2 + 0x50) + 0x10);
      if (lVar1 != 0) {
        lVar3 = *(longlong *)(lVar1 + 0x90);
        lVar5 = FUN_1801c6f00();
        if ((lVar3 != lVar5) && (*(int *)(*(longlong *)(lVar1 + 0x90) + 0x44) == 3))
        goto LAB_18018ab46;
      }
      FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,3,
                    "Extensions to non-lite types can only be declared in non-lite files.  Note that you cannot extend a non-lite type to contain a lite type, but the reverse is allowed."
                   );
    }
  }
LAB_18018ab46:
  if ((*(int *)(param_2 + 0x3c) == 0xb) &&
     (*(char *)(*(longlong *)(*(longlong *)(param_2 + 0x68) + 0x20) + 0x4b) != '\0')) {
    cVar2 = FUN_18018aee0(param_1,param_2,param_3);
    if (cVar2 == '\0') {
      FUN_1801765a0(param_1,*(undefined8 *)(param_2 + 8),param_3,9,
                    "map_entry should not be set explicitly. Use map<KeyType, ValueType> instead.");
    }
  }
  return;
}

