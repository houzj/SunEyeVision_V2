
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18014fab0(longlong param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined2 local_38;
  undefined2 uStack_36;
  undefined8 local_30;
  undefined8 uStack_28;
  undefined8 local_20;
  undefined4 local_14;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  puVar1 = *(undefined8 **)(param_1 + 0x10);
  if (puVar1 == (undefined8 *)0x0) {
    uStack_28 = (undefined4 *)0xffffffff00000000;
    local_20._2_2_ = (undefined2)((uint)(undefined4)local_20 >> 0x10);
    local_30 = CONCAT26((short)((ulonglong)local_30 >> 0x30),0x2000000000);
  }
  else {
    local_30 = *puVar1;
    uStack_28 = (undefined4 *)puVar1[1];
    local_20._2_2_ = (undefined2)((uint)*(undefined4 *)(puVar1 + 2) >> 0x10);
  }
  local_48 = (undefined4)local_30;
  uStack_44 = local_30._4_4_;
  uStack_40 = (undefined4)uStack_28;
  uStack_3c = uStack_28._4_4_;
  _local_38 = CONCAT22(local_20._2_2_,0x7808);
  local_14 = 0;
  local_30 = param_1;
  uStack_28 = &local_48;
  local_20 = param_2;
  FUN_18014d780(0x78,&local_30);
  return;
}

