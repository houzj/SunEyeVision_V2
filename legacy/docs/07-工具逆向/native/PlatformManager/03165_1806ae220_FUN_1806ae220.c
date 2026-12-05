
undefined8 FUN_1806ae220(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  longlong lVar4;
  undefined8 *puStackX_10;
  
  if (*(char *)(param_2 + 0x50) == '\0') {
    if (*(char *)(param_1 + 0xc) == '\0') {
      FUN_1806abf40();
      puStackX_10 = (undefined8 *)0x180879250;
      FUN_1806ac080(param_2 + 0x38,&puStackX_10);
      puVar2 = puStackX_10;
      FUN_1806abb70(param_1 + 0x10,puStackX_10 + 2,*puStackX_10);
      FUN_1806abb70(param_1 + 0x10,*(undefined8 **)(param_1 + 0x20) + 2,
                    **(undefined8 **)(param_1 + 0x20));
    }
    else {
      puStackX_10 = (undefined8 *)0x180879250;
      FUN_1806ac080(param_2 + 0x38,&puStackX_10,param_3,param_4,0xfffffffffffffffe);
      puVar2 = puStackX_10;
      FUN_1806abb70(param_1 + 0x10,puStackX_10 + 2,*puStackX_10);
    }
    if (puVar2 != (undefined8 *)0x180879250) {
      ___V_YAXPEAX_Z(puVar2);
    }
  }
  else {
    FUN_1806abf40();
    uVar3 = **(longlong **)(param_1 + 0x10) + 9;
    uVar1 = (*(longlong **)(param_1 + 0x10))[1];
    if (uVar1 < uVar3) {
      FUN_1806ab9e0(param_1 + 0x10,uVar1 + uVar3);
    }
    memmove((longlong)*(longlong **)(param_1 + 0x10) + **(longlong **)(param_1 + 0x10) + 0x10,
            &UNK_1807ecac8);
    **(ulonglong **)(param_1 + 0x10) = uVar3;
    *(undefined1 *)(*(longlong *)(param_1 + 0x10) + 0x10 + uVar3) = 0;
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (*(char *)(*(longlong *)(param_2 + 0x38) + 0x10 + lVar4) != '\0');
    FUN_1806abb70(param_1 + 0x10);
    uVar3 = **(longlong **)(param_1 + 0x10) + 3;
    uVar1 = (*(longlong **)(param_1 + 0x10))[1];
    if (uVar1 < uVar3) {
      FUN_1806ab9e0(param_1 + 0x10,uVar1 + uVar3);
    }
    memmove((longlong)*(longlong **)(param_1 + 0x10) + **(longlong **)(param_1 + 0x10) + 0x10,
            &UNK_1807ecab8,3);
    **(ulonglong **)(param_1 + 0x10) = uVar3;
    *(undefined1 *)(*(longlong *)(param_1 + 0x10) + 0x10 + uVar3) = 0;
    FUN_1806abb70(param_1 + 0x10,*(undefined8 **)(param_1 + 0x20) + 2,
                  **(undefined8 **)(param_1 + 0x20));
  }
  return 1;
}

