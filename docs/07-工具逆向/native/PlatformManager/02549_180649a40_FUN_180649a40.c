
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180649a40(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined1 auStack_58 [32];
  undefined8 *puStack_38;
  undefined8 uStack_30;
  undefined8 *puStack_28;
  ulonglong uStack_20;
  
  uStack_30 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  *param_1 = &UNK_1807e4608;
  puStack_38 = param_1;
  puStack_28 = param_2;
  FUN_180581460(param_1 + 1);
  param_1[5] = 0;
  param_1[6] = 0;
  param_1[7] = 0;
  FUN_18064c860(param_1 + 5,param_3,param_4);
  LOCK();
  *(undefined4 *)(param_1 + 8) = 2;
  UNLOCK();
  LOCK();
  *(undefined4 *)((longlong)param_1 + 0x44) = 6;
  UNLOCK();
  param_1[0xc] = 0;
  if (0xf < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_58);
  return;
}

