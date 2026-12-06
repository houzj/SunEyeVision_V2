
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180590250(undefined4 param_1,undefined1 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong *in_RCX;
  undefined *puVar6;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined1 uStack_3c;
  undefined2 uStack_3b;
  undefined1 uStack_39;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined1 uStack_2c;
  undefined2 uStack_2b;
  undefined1 uStack_29;
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_34 = 0;
  uStack_30 = 0;
  uStack_2c = 0;
  uStack_2b = 0;
  uStack_29 = 0;
  uStack_38 = 0;
  if (&stack0x00000000 != (undefined1 *)0x38) {
    param_1 = 0xdabd8f1f;
    uStack_38 = 0xdabd8f1f;
    uStack_34 = 0xcc1671b3;
    uStack_30 = 0x52530baf;
    uStack_2c = 0x9f;
    uStack_2b = 0x30d2;
    uStack_29 = 0xdc;
  }
  lVar4 = CONCAT44(uStack_34,uStack_38) - *in_RCX;
  if (lVar4 == 0) {
    lVar4 = CONCAT17(uStack_29,CONCAT25(uStack_2b,CONCAT14(uStack_2c,uStack_30))) - in_RCX[1];
  }
  uStack_48 = 0;
  uStack_44 = 0;
  uStack_40 = 0;
  uStack_3c = 0;
  uStack_3b = 0;
  uStack_39 = 0;
  if (&stack0x00000000 != (undefined1 *)0x48) {
    uStack_39 = 0xdc;
    param_1 = 0xdabd8f1f;
    uStack_48 = 0xdabd8f1f;
    uStack_44 = 0xcc1671b3;
    uStack_40 = 0x52530baf;
    uStack_3c = 0x9f;
    uStack_3b = 0x30d2;
  }
  iVar3 = FUN_1805909a0(param_1,&uStack_48);
  if (iVar3 == -0x1ffff8e0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_58 = 0x3a;
      FUN_18057a4b0(uVar5,4,&UNK_1807cb030,&UNK_1807cb060);
    }
    goto code_r0x0001805904a8;
  }
  lVar1 = CONCAT17(uStack_39,CONCAT25(uStack_3b,CONCAT14(uStack_3c,uStack_40)));
  if ((CONCAT44(uStack_34,uStack_38) == CONCAT44(uStack_44,uStack_48)) &&
     (CONCAT17(uStack_29,CONCAT25(uStack_2b,CONCAT14(uStack_2c,uStack_30))) == lVar1)) {
    if (lVar4 == 0) {
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_58 = 0x43;
        FUN_18057a4b0(uVar5,2,&UNK_1807cb0b0,&UNK_1807cb060);
      }
      *param_2 = 0;
      *param_3 = 0;
      param_3[1] = 0;
      goto code_r0x0001805904a8;
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805904a8;
    uVar5 = FUN_18057a310();
    uStack_58 = 0x4a;
    puVar6 = &UNK_1807cb080;
code_r0x00018059048f:
    FUN_18057a4b0(uVar5,4,puVar6,&UNK_1807cb060);
  }
  else {
    if (lVar4 != 0) {
      if ((*in_RCX != CONCAT44(uStack_44,uStack_48)) || (in_RCX[1] != lVar1)) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 == '\0') goto code_r0x0001805904a8;
        uVar5 = FUN_18057a310();
        uStack_58 = 0x5c;
        puVar6 = &UNK_1807cb0e0;
        goto code_r0x00018059048f;
      }
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_58 = 0x61;
        puVar6 = &UNK_1807cb168;
        goto code_r0x00018059041b;
      }
    }
    else {
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_58 = 0x52;
        puVar6 = &UNK_1807cb110;
code_r0x00018059041b:
        FUN_18057a4b0(uVar5,2,puVar6,&UNK_1807cb060);
      }
    }
    *param_2 = 1;
    *(undefined4 *)param_3 = uStack_48;
    *(undefined4 *)((longlong)param_3 + 4) = uStack_44;
    *(undefined4 *)(param_3 + 1) = uStack_40;
    *(uint *)((longlong)param_3 + 0xc) = CONCAT13(uStack_39,CONCAT21(uStack_3b,uStack_3c));
  }
code_r0x0001805904a8:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
  return;
}

