
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064ba50(longlong param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined2 uStack_38;
  undefined2 uStack_36;
  undefined8 uStack_30;
  undefined8 uStack_28;
  undefined8 uStack_20;
  undefined4 uStack_14;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  puVar1 = *(undefined8 **)(param_1 + 0x10);
  if (puVar1 == (undefined8 *)0x0) {
    uStack_28 = (undefined4 *)0xffffffff00000000;
    uStack_20._2_2_ = (undefined2)((uint)(undefined4)uStack_20 >> 0x10);
    uStack_30 = CONCAT26((short)((ulonglong)uStack_30 >> 0x30),0x2000000000);
  }
  else {
    uStack_30 = *puVar1;
    uStack_28 = (undefined4 *)puVar1[1];
    uStack_20._2_2_ = (undefined2)((uint)*(undefined4 *)(puVar1 + 2) >> 0x10);
  }
  uStack_48 = (undefined4)uStack_30;
  uStack_44 = uStack_30._4_4_;
  uStack_40 = (undefined4)uStack_28;
  uStack_3c = uStack_28._4_4_;
  _uStack_38 = CONCAT22(uStack_20._2_2_,0x7808);
  uStack_14 = 0;
  uStack_30 = param_1;
  uStack_28 = &uStack_48;
  uStack_20 = param_2;
  func_0x00018064d120(0x78,&uStack_30);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

