
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

bool FUN_180183f80(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  bool bVar6;
  undefined1 auStack_98 [32];
  undefined8 *local_78;
  undefined8 *puStack_70;
  undefined8 local_68;
  undefined8 local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_78 = (undefined8 *)0x0;
  puStack_70 = (undefined8 *)0x0;
  local_68 = 0;
  cVar4 = FUN_180187cd0(0,param_2,&local_78);
  if (cVar4 != '\0') {
    uVar5 = FUN_180168420(local_58,&local_78,&DAT_18022902c);
    FUN_18001f7a0(param_3,uVar5,0,0xffffffffffffffff);
    if (0xf < local_40) {
      operator_delete(local_58[0]);
    }
  }
  puVar3 = puStack_70;
  puVar2 = local_78;
  bVar6 = local_78 != puStack_70;
  puVar1 = local_78;
  if (local_78 != (undefined8 *)0x0) {
    for (; puVar1 != puVar3; puVar1 = puVar1 + 4) {
      if (0xf < (ulonglong)puVar1[3]) {
        operator_delete((void *)*puVar1);
      }
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    operator_delete(puVar2);
  }
  return bVar6;
}

