
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180724b90(undefined8 param_1,undefined1 *param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 *param_5)

{
  longlong *plVar1;
  undefined8 uVar2;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined *puStack_a0;
  undefined8 uStack_98;
  longlong *plStack_70;
  longlong lStack_68;
  undefined *puStack_40;
  undefined8 uStack_38;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  uStack_a8 = 0;
  if (*(char *)((longlong)param_5 + 0x44) == '\0') {
    if (*(int *)((longlong)param_5 + 0x3c) == 10) {
      uVar2 = *(undefined8 *)param_5[0xd];
    }
    else {
      uVar2 = *param_5;
    }
    *(undefined8 *)(param_2 + 0x10) = 0;
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *param_2 = 0;
    FUN_180577f30(param_2,uVar2,0,0xffffffffffffffff);
  }
  else if ((((*(char *)(*(longlong *)(param_5[10] + 0x20) + 0x48) == '\0') ||
            (*(int *)((longlong)param_5 + 0x3c) != 0xb)) || (*(int *)(param_5 + 8) != 1)) ||
          (param_5[0xc] != param_5[0xd])) {
    uStack_38 = 1;
    puStack_40 = &UNK_180765904;
    plVar1 = (longlong *)param_5[1];
    plStack_70 = plVar1;
    if (0xf < (ulonglong)plVar1[3]) {
      plStack_70 = (longlong *)*plVar1;
    }
    lStack_68 = plVar1[2];
    uStack_98 = 1;
    puStack_a0 = &UNK_1807699c8;
    FUN_180701950(param_2,&puStack_a0,&plStack_70,&puStack_40);
  }
  else {
    uStack_98 = 1;
    puStack_a0 = &UNK_180765904;
    plVar1 = *(longlong **)(param_5[0xd] + 8);
    plStack_70 = plVar1;
    if (0xf < (ulonglong)plVar1[3]) {
      plStack_70 = (longlong *)*plVar1;
    }
    lStack_68 = plVar1[2];
    puStack_40 = &UNK_1807699c8;
    uStack_38 = 1;
    FUN_180701950(param_2,&puStack_40,&plStack_70,&puStack_a0);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_c8);
  return;
}

