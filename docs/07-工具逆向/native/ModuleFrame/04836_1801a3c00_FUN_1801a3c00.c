
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_1801a3c00(undefined1 *param_1,undefined8 param_2,undefined8 *param_3,int param_4)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 local_50;
  undefined1 *local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_50 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_58 = 0;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  local_48 = param_1;
  FUN_180006470(param_1,param_2,0,0xffffffffffffffff);
  local_58 = 1;
  if (*(char *)((longlong)param_3 + 0x44) == '\0') {
    FUN_18001f7a0(param_1,*param_3,0,0xffffffffffffffff);
  }
  else {
    FUN_18001f5e0(param_1,&DAT_18021d244,1);
    FUN_18001f7a0(param_1,param_3[1],0,0xffffffffffffffff);
    FUN_18001f5e0(param_1,&DAT_18020ca90,1);
  }
  if (param_4 != -1) {
    FUN_18001f5e0(param_1,&DAT_18022ed60,1);
    uVar1 = FUN_1801afc70(local_40,param_4);
    FUN_18001f7a0(param_1,uVar1,0,0xffffffffffffffff);
    if (0xf < local_28) {
      operator_delete(local_40[0]);
    }
    FUN_18001f5e0(param_1,&DAT_18020cb94,1);
  }
  FUN_18001f5e0(param_1,&DAT_18021dc78,1);
  return param_1;
}

