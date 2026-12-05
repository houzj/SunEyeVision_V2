
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b4e70(longlong *param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  longlong *plVar3;
  undefined1 auStack_68 [32];
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined *puStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  puStack_30 = &UNK_1805b4e7f;
  (**(code **)(*param_1 + 0x50))();
  if (param_1[0x26] != 0) {
    puStack_30 = &UNK_1805b4e91;
    CloseHandle();
    param_1[0x26] = 0;
  }
  if (param_1[0x28] != 0) {
    puStack_30 = &UNK_1805b4eae;
    CloseHandle();
    param_1[0x28] = 0;
  }
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  FUN_180577de0(param_1 + 0x2a,&UNK_1807c90ad,0);
  FUN_180577de0(param_1 + 2,&UNK_1807c90ad,0);
  FUN_180577de0(param_1 + 6,&UNK_1807c90ad,0);
  FUN_180577de0(param_1 + 0xb,&UNK_1807c90ad,0);
  FUN_180577de0(param_1 + 0x52,&UNK_1807c90ad,0);
  plVar3 = param_1 + 0x39;
  param_1[0x3b] = 0;
  if (7 < (ulonglong)param_1[0x3c]) {
    plVar3 = (longlong *)*plVar3;
  }
  *(undefined2 *)plVar3 = 0;
  uStack_28 = 0xf;
  puStack_30 = (undefined *)0x0;
  uStack_40 = 0;
  if (param_1 + 0x30 != (longlong *)&uStack_40) {
    FUN_18059f840(param_1 + 0x30,&uStack_40);
    lVar1 = param_1[0x32];
    param_1[0x32] = (longlong)puStack_30;
    uVar2 = param_1[0x33];
    param_1[0x33] = uStack_28;
    puStack_30 = (undefined *)lVar1;
    uStack_28 = uVar2;
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  uStack_28 = 0xf;
  puStack_30 = (undefined *)0x0;
  uStack_40 = 0;
  if (param_1 + 0x3d != (longlong *)&uStack_40) {
    FUN_18059f840(param_1 + 0x3d,&uStack_40);
    lVar1 = param_1[0x3f];
    param_1[0x3f] = (longlong)puStack_30;
    uVar2 = param_1[0x40];
    param_1[0x40] = uStack_28;
    puStack_30 = (undefined *)lVar1;
    uStack_28 = uVar2;
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  uStack_28 = 0xf;
  puStack_30 = (undefined *)0x0;
  uStack_40 = 0;
  if (param_1 + 0x34 != (longlong *)&uStack_40) {
    FUN_18059f840(param_1 + 0x34,&uStack_40);
    lVar1 = param_1[0x36];
    param_1[0x36] = (longlong)puStack_30;
    uVar2 = param_1[0x37];
    param_1[0x37] = uStack_28;
    puStack_30 = (undefined *)lVar1;
    uStack_28 = uVar2;
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_68);
  return;
}

