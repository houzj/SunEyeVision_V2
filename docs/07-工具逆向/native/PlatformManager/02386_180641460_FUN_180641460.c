
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180641460(longlong param_1,longlong *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined1 *puVar2;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined1 *puStack_70;
  undefined8 uStack_68;
  undefined1 auStack_60 [24];
  undefined8 uStack_48;
  undefined8 uStack_40;
  longlong *plStack_38;
  undefined8 *puStack_30;
  ulonglong uStack_28;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_78 = 0;
  uStack_68 = *(undefined8 *)(param_1 + 0x30);
  puStack_70 = *(undefined1 **)(param_1 + 0x28);
  plStack_38 = param_2;
  puStack_30 = param_3;
  FUN_180647e60(param_2,param_3,&puStack_70,&uStack_68);
  uStack_78 = 1;
  LOCK();
  *(undefined4 *)(*param_2 + 0x40) = *(undefined4 *)(param_1 + 0x40);
  UNLOCK();
  LOCK();
  *(undefined4 *)(*param_2 + 0x44) = *(undefined4 *)(param_1 + 0x44);
  UNLOCK();
  puStack_70 = auStack_60;
  uStack_48 = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x60);
  if (puVar1 == (undefined8 *)0x0) {
    uStack_48 = 0;
  }
  else {
    if (puVar1 == (undefined8 *)(param_1 + 0x48)) {
      puVar2 = auStack_60;
    }
    else {
      puVar2 = (undefined1 *)0x0;
    }
    uStack_48 = (**(code **)*puVar1)(puVar1,puVar2);
  }
  FUN_1806413b0(*param_2,auStack_60);
  if (0xf < (ulonglong)param_3[3]) {
    __3_YAXPEAX_Z(*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_98);
  return;
}

