
undefined8 FUN_1806ae0f0(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  longlong lVar3;
  
  *(int *)(param_1 + 8) = *(int *)(param_1 + 8) + -1;
  if (*(longlong *)(param_2 + 0x28) != 0) {
    if (*(char *)(param_1 + 0xc) == '\0') {
      FUN_1806abf40();
    }
    else {
      *(undefined1 *)(param_1 + 0xc) = 0;
    }
    uVar1 = (*(longlong **)(param_1 + 0x10))[1];
    uVar2 = **(longlong **)(param_1 + 0x10) + 2;
    if (uVar1 < uVar2) {
      FUN_1806ab9e0(param_1 + 0x10,uVar1 + uVar2);
    }
    memmove((longlong)*(longlong **)(param_1 + 0x10) + **(longlong **)(param_1 + 0x10) + 0x10,
            &UNK_1807ecac4);
    **(ulonglong **)(param_1 + 0x10) = uVar2;
    *(undefined1 *)(*(longlong *)(param_1 + 0x10) + 0x10 + uVar2) = 0;
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (*(char *)(*(longlong *)(param_2 + 0x38) + 0x10 + lVar3) != '\0');
    FUN_1806abb70(param_1 + 0x10);
    uVar1 = (*(longlong **)(param_1 + 0x10))[1];
    uVar2 = **(longlong **)(param_1 + 0x10) + 1;
    if (uVar1 < uVar2) {
      FUN_1806ab9e0(param_1 + 0x10,uVar1 + uVar2);
    }
    memmove((longlong)*(longlong **)(param_1 + 0x10) + **(longlong **)(param_1 + 0x10) + 0x10,
            &UNK_1807ec9f8,1);
    **(ulonglong **)(param_1 + 0x10) = uVar2;
    *(undefined1 *)(*(longlong *)(param_1 + 0x10) + 0x10 + uVar2) = 0;
    FUN_1806abb70(param_1 + 0x10,*(undefined8 **)(param_1 + 0x20) + 2,
                  **(undefined8 **)(param_1 + 0x20));
  }
  return 1;
}

