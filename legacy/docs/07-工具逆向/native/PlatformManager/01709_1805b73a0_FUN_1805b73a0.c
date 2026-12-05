
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b73a0(longlong param_1)

{
  undefined8 uVar1;
  ulonglong uVar2;
  undefined8 *puVar3;
  undefined1 auStack_68 [32];
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  FUN_180577de0(param_1 + 0x150,&UNK_1807c90ad,0);
  FUN_180577de0(param_1 + 0x10,&UNK_1807c90ad,0);
  FUN_180577de0(param_1 + 0x30,&UNK_1807c90ad,0);
  FUN_180577de0(param_1 + 0x58,&UNK_1807c90ad,0);
  FUN_180577de0(param_1 + 0x290,&UNK_1807c90ad,0);
  puVar3 = (undefined8 *)(param_1 + 0x1c8);
  *(undefined8 *)(param_1 + 0x1d8) = 0;
  if (7 < *(ulonglong *)(param_1 + 0x1e0)) {
    puVar3 = (undefined8 *)*puVar3;
  }
  *(undefined2 *)puVar3 = 0;
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  if ((undefined1 *)(param_1 + 0x180) != &uStack_40) {
    FUN_18059f840((undefined1 *)(param_1 + 0x180),&uStack_40);
    uVar1 = *(undefined8 *)(param_1 + 400);
    *(undefined8 *)(param_1 + 400) = uStack_30;
    uVar2 = *(ulonglong *)(param_1 + 0x198);
    *(ulonglong *)(param_1 + 0x198) = uStack_28;
    uStack_30 = uVar1;
    uStack_28 = uVar2;
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  if ((undefined1 *)(param_1 + 0x1e8) != &uStack_40) {
    FUN_18059f840((undefined1 *)(param_1 + 0x1e8),&uStack_40);
    uVar1 = *(undefined8 *)(param_1 + 0x1f8);
    *(undefined8 *)(param_1 + 0x1f8) = uStack_30;
    uVar2 = *(ulonglong *)(param_1 + 0x200);
    *(ulonglong *)(param_1 + 0x200) = uStack_28;
    uStack_30 = uVar1;
    uStack_28 = uVar2;
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  if ((undefined1 *)(param_1 + 0x1a0) != &uStack_40) {
    FUN_18059f840((undefined1 *)(param_1 + 0x1a0),&uStack_40);
    uVar1 = *(undefined8 *)(param_1 + 0x1b0);
    *(undefined8 *)(param_1 + 0x1b0) = uStack_30;
    uVar2 = *(ulonglong *)(param_1 + 0x1b8);
    *(ulonglong *)(param_1 + 0x1b8) = uStack_28;
    uStack_30 = uVar1;
    uStack_28 = uVar2;
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_68);
  return;
}

