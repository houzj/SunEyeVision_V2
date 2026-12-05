
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d3230(longlong param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4,
                  undefined8 param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined1 auStack_78 [32];
  ulonglong local_58;
  undefined8 *local_48;
  undefined8 local_40;
  undefined8 local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (*(char *)(param_1 + 5) == '\0') {
    local_40 = *(undefined8 *)(param_1 + 0x18);
    puVar4 = *(undefined8 **)(param_1 + 0x20);
    cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
    local_48 = puVar4;
    puVar2 = (undefined8 *)puVar4[1];
    while (cVar1 == '\0') {
      if ((ulonglong)puVar2[4] < param_4) {
        puVar3 = (undefined8 *)puVar2[2];
        puVar2 = local_48;
      }
      else {
        puVar3 = (undefined8 *)*puVar2;
      }
      local_48 = puVar2;
      puVar2 = puVar3;
      cVar1 = *(char *)((longlong)puVar3 + 0x19);
    }
    if ((local_48 == puVar4) || (param_4 < (ulonglong)local_48[4])) {
      local_48 = puVar4;
    }
    if (local_48 == puVar4) {
      puVar4 = &local_40;
    }
    else {
      puVar4 = local_48 + 5;
    }
    local_58 = param_4;
    puVar2 = (undefined8 *)
             (**(code **)(*(longlong *)*puVar4 + 0x58))
                       ((longlong *)*puVar4,local_30,param_2,param_3);
    puVar4 = puVar2 + 2;
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    FUN_1801d24c0(param_5,puVar2,*puVar4);
  }
  else {
    puVar2 = (undefined8 *)FUN_1801afc70(local_30,*(undefined4 *)(param_4 + 0x38));
    puVar4 = puVar2 + 2;
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    FUN_1801d24c0(param_5,puVar2,*puVar4);
  }
  if (0xf < local_18) {
    operator_delete(local_30[0]);
  }
  return;
}

