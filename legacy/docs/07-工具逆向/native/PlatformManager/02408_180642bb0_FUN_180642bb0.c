
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180642bb0(longlong param_1,longlong *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined1 *puVar2;
  undefined1 auStack_a8 [32];
  longlong lStack_88;
  longlong lStack_80;
  longlong lStack_78;
  longlong lStack_70;
  undefined1 *puStack_68;
  undefined4 uStack_60;
  undefined8 uStack_58;
  undefined1 auStack_50 [24];
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 *puStack_28;
  ulonglong uStack_20;
  
  uStack_30 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uStack_60 = 0;
  uStack_58 = *(undefined8 *)(param_1 + 0x30);
  puStack_68 = *(undefined1 **)(param_1 + 0x28);
  lStack_80 = param_1 + 0x88;
  lStack_88 = param_1 + 0x78;
  puStack_28 = param_3;
  FUN_1806480f0(&lStack_78,param_3,&puStack_68,&uStack_58);
  LOCK();
  *(undefined4 *)(lStack_78 + 0x40) = *(undefined4 *)(param_1 + 0x40);
  UNLOCK();
  LOCK();
  *(undefined4 *)(lStack_78 + 0x44) = *(undefined4 *)(param_1 + 0x44);
  UNLOCK();
  puStack_68 = auStack_50;
  uStack_38 = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x60);
  if (puVar1 == (undefined8 *)0x0) {
    uStack_38 = 0;
  }
  else {
    if (puVar1 == (undefined8 *)(param_1 + 0x48)) {
      puVar2 = auStack_50;
    }
    else {
      puVar2 = (undefined1 *)0x0;
    }
    uStack_38 = (**(code **)*puVar1)(puVar1,puVar2);
  }
  FUN_1806413b0(lStack_78,auStack_50);
  *param_2 = lStack_78;
  param_2[1] = lStack_70;
  lStack_78 = 0;
  lStack_70 = 0;
  if (0xf < (ulonglong)param_3[3]) {
    __3_YAXPEAX_Z(*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

