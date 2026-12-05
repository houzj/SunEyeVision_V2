
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18016a730(undefined8 param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined1 auStack_88 [32];
  undefined8 *local_68;
  undefined8 *puStack_60;
  undefined8 local_58;
  undefined4 local_50;
  undefined8 local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_50 = 0;
  local_68 = (undefined8 *)0x0;
  puStack_60 = (undefined8 *)0x0;
  local_58 = 0;
  local_28 = 0xf;
  local_30 = 0;
  local_40 = 0;
  FUN_180006300(&local_40,&DAT_18021cf35,0);
  FUN_1801a3010(param_1,&local_40,&local_68);
  if (0xf < local_28) {
    operator_delete((void *)CONCAT71(uStack_3f,local_40));
  }
  FUN_180168420(param_2,&local_68,&DAT_18022902c);
  puVar2 = puStack_60;
  puVar1 = local_68;
  if (local_68 != (undefined8 *)0x0) {
    for (; puVar1 != puVar2; puVar1 = puVar1 + 4) {
      if (0xf < (ulonglong)puVar1[3]) {
        operator_delete((void *)*puVar1);
      }
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    operator_delete(local_68);
  }
  return param_2;
}

